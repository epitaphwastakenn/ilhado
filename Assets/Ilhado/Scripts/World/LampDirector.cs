using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [DefaultExecutionOrder(120)]
    [NoAutoStaticsCleanup]
    public class LampDirector : MonoBehaviour
    {
        const int pointCells = 6;
        const int spotCells = 4;
        const int smallCells = 1;
        const int wideAtlas = 4096;
        const int softBudget = 6;
        const float reachable = 110f;
        const float asleep = 170f;
        const float beaconReach = 420f;
        const float indoorShare = 0.5f;
        const float fortReach = 10f;
        const int fortWalls = 7;
        const float shadowMargin = 8f;
        const float closeBase = 10f;
        const float closePerLamp = 4f;
        const float closeBlend = 14f;
        const float fadeSeconds = 0.3f;
        const float sightInterval = 0.2f;
        const float sightReach = 26f;
        const float probeInterval = 5f;
        const float probeNear = 40f;
        const float probeDrift = 1.5f;
        const float probeTurn = 0.98f;
        const int beamRays = 5;
        const float reliefBias = 0.7f;
        const float snugBias = 1.5f;
        const float sealedBias = 0f;
        const float wallDepth = 0.24f;
        const float roofDepth = 0.13f;
        const float leafDepth = 0.03f;
        const float leastHalo = 0.3f;
        const float snugReach = 0.42f;
        const float sunnyBlend = 0.1f;
        const float coverSeconds = 0.55f;
        const float openRest = 0.9f;
        const float holdSeconds = 1.5f;
        const float sunnyGloom = 0.3f;
        const float beamBias = 0.15f;
        const float smallestHalo = 0.72f;
        const float loanReach = 5f;
        const float loanShare = 0.28f;
        const float loanLimit = 0.7f;
        const float bounceShare = 0.034f;
        const float bounceLimit = 0.055f;
        const int probesPerFrame = 2;
        const int sightsPerFrame = 6;
        const int weighsPerFrame = 4;
        const int sampleCount = 7;
        const float weighInterval = 0.15f;
        const float samplePause = 0.0166f;
        const float sampleReach = 60f;
        const float sampleTurn = 9f;
        const float dimmestHalo = 0.34f;
        const float haloPeak = 1.6f;
        const float haloFaint = 1f;
        const float haloFull = 3.2f;

        static readonly Vector3[] directions = BuildDirections();
        static readonly Vector2[] sampleSpots = { new Vector2(0.5f, 0.5f), new Vector2(0.18f, 0.52f), new Vector2(0.82f, 0.52f), new Vector2(0.5f, 0.16f), new Vector2(0.5f, 0.86f), new Vector2(0.27f, 0.25f), new Vector2(0.73f, 0.25f) };
        public static int haste = 1;

        static int budget = 6;
        static bool sharp;
        static LightShadows style = LightShadows.Hard;

        readonly Plane[] planes = new Plane[6];
        readonly List<LampShade> ranked = new List<LampShade>(64);
        readonly List<LampShade> dimmed = new List<LampShade>(8);
        readonly float[] distances = new float[26];
        readonly RaycastHit[] hits = new RaycastHit[24];
        readonly Vector3[] samplePoints = new Vector3[sampleCount];
        readonly Vector3[] sampleNormals = new Vector3[sampleCount];
        readonly bool[] sampled = new bool[sampleCount];
        Quaternion sampleTurned = Quaternion.identity;
        int sampleCursor;
        float sampleTimer;
        Vector3 eye;
        Camera viewModelCamera;
        Color bounce = Color.clear;
        int cursor;
        bool inside;
        float shadowEdge = 96f;

        public static LampDirector current { get; private set; }

        public int shadowedCount { get; private set; }
        public int visibleCount => ranked.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            current = null;
            budget = 6;
            sharp = false;
            style = LightShadows.Hard;
        }

        void Awake()
        {
            current = this;
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) enabled = false;
        }

        void OnEnable()
        {
            ReadBudget();
            GraphicsOptions.changed += ReadBudget;
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            RenderPipelineManager.endCameraRendering += OnEndCamera;
        }

        void OnDisable()
        {
            GraphicsOptions.changed -= ReadBudget;
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= OnEndCamera;
            Undim();
        }

        void OnDestroy()
        {
            if (current == this) current = null;
        }

        static void ReadBudget() => budget = GraphicsOptions.lampBudget;

        void Update() => PoiLamp.TickAll(Time.deltaTime);

        void LateUpdate()
        {
            Undim();
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : null;
            PlayerAgent player = Game.localPlayer;
            viewModelCamera = player != null && player.cameraRig != null ? player.cameraRig.viewModelCamera : null;
            if (view == null) return;
            Compose(view, Time.deltaTime);
            Reflect(Time.deltaTime);
        }

        public void Compose(Camera view, float dt)
        {
            eye = view.transform.position;
            UniversalRenderPipelineAsset pipeline = UniversalRenderPipeline.asset;
            sharp = pipeline != null && pipeline.additionalLightsShadowmapResolution >= wideAtlas;
            style = budget >= softBudget && pipeline != null && pipeline.supportsSoftShadows ? LightShadows.Soft : LightShadows.Hard;
            shadowEdge = pipeline != null ? pipeline.shadowDistance * (1f - pipeline.cascadeBorder) : 96f;
            inside = Game.dayNight != null && Mathf.Max(Game.dayNight.indoor, Game.dayNight.caveDarkness) > indoorShare;
            GeometryUtility.CalculateFrustumPlanes(view, planes);
            Sample(view, dt);
            FarLamps.Tick(this, view);
            Survey();
            Study();
            Choose();
            Settle(dt);
        }

        public void Forget()
        {
            for (int i = 0; i < LampShade.all.Count; i++) LampShade.all[i].seen = false;
            sampleTurned = new Quaternion(0f, 0f, 0f, 0f);
        }

        void Sample(Camera view, float dt)
        {
            Quaternion turn = view.transform.rotation;
            bool all = Quaternion.Angle(turn, sampleTurned) > sampleTurn;
            sampleTimer -= dt;
            if (!all && sampleTimer > 0f) return;
            sampleTimer = Mathf.Max(0f, sampleTimer + samplePause);
            if (all) sampleTurned = turn;
            for (int i = 0; i < (all ? sampleCount : 2); i++)
            {
                sampleCursor = (sampleCursor + 1) % sampleCount;
                Ray ray = view.ViewportPointToRay(sampleSpots[sampleCursor]);
                sampled[sampleCursor] = Physics.Raycast(ray, out RaycastHit hit, sampleReach, Layers.groundMask, QueryTriggerInteraction.Ignore);
                if (!sampled[sampleCursor]) continue;
                samplePoints[sampleCursor] = hit.point + hit.normal * 0.12f;
                sampleNormals[sampleCursor] = hit.normal;
            }
        }

        float Weigh(LampShade lamp)
        {
            float sum = 0f;
            float square = lamp.range * lamp.range;
            for (int i = 0; i < sampleCount; i++)
            {
                if (!sampled[i]) continue;
                Vector3 offset = lamp.position - samplePoints[i];
                float distance = offset.sqrMagnitude;
                if (distance >= square) continue;
                float share = 1f - distance / square;
                float facing = Mathf.Max(0.15f, Vector3.Dot(offset, sampleNormals[i]) / Mathf.Sqrt(Mathf.Max(0.0001f, distance)));
                float light = facing * share * share / (1f + distance * 0.25f);
                if (light > 0.01f && Sees(samplePoints[i], lamp.position, lamp.nearPlane + 0.2f)) sum += light;
            }
            return sum;
        }

        void Survey()
        {
            ranked.Clear();
            List<LampShade> lamps = LampShade.all;
            for (int i = 0; i < lamps.Count; i++)
            {
                LampShade lamp = lamps[i];
                lamp.wanted = false;
                if (!lamp.holding && lamp.distance > asleep && (i + Time.frameCount) % 8 != 0) continue;
                lamp.Learn();
                lamp.lit = lamp.isLit;
                if (!lamp.lit)
                {
                    lamp.seen = false;
                    Release(lamp);
                    continue;
                }
                lamp.position = lamp.target.transform.position;
                lamp.distance = Vector3.Distance(lamp.position, eye);
                if (lamp.probed && ((lamp.position - lamp.probePosition).sqrMagnitude > probeDrift * probeDrift || Turned(lamp))) lamp.probed = false;
                bool seen = lamp.distance < (lamp.beacon ? beaconReach : reachable) && InView(lamp.position, lamp.range);
                lamp.fresh = seen && !lamp.seen;
                lamp.seen = seen;
                float presence = FarLamps.PresenceOf(lamp);
                if (presence != lamp.presence && (Mathf.Abs(presence - lamp.presence) > 0.004f || presence == 0f || presence == 1f))
                {
                    lamp.presence = presence;
                    lamp.Apply();
                }
                if (seen && presence > 0f) ranked.Add(lamp);
            }
        }

        bool InView(Vector3 center, float radius)
        {
            for (int i = 0; i < planes.Length; i++)
            {
                if (planes[i].GetDistanceToPoint(center) < -radius) return false;
            }
            return true;
        }

        void Study()
        {
            float now = Time.time;
            int probes = probesPerFrame * haste;
            int sights = sightsPerFrame * haste;
            int weighs = weighsPerFrame * haste;
            for (int i = 0; i < ranked.Count; i++)
            {
                LampShade lamp = ranked[i];
                if (lamp.fresh || (now >= lamp.weighTime && weighs > 0))
                {
                    weighs--;
                    lamp.weighTime = now + weighInterval;
                    lamp.worth = Weigh(lamp);
                }
                if (!lamp.probed && probes > 0)
                {
                    probes--;
                    Probe(lamp);
                }
                if (now < lamp.sightTime && !lamp.fresh || lamp.distance > lamp.range + sightReach) continue;
                if (sights <= 0 && !lamp.fresh) continue;
                sights--;
                lamp.sightTime = now + sightInterval;
                lamp.sight = Sees(eye, lamp.position, lamp.nearPlane + 0.2f) ? 1f : 0f;
                lamp.wallRange = inside && lamp.open && lamp.sight < 0.5f && lamp.target.type == LightType.Point ? WallBefore(lamp) : lamp.range;
                if (lamp.fresh) lamp.eyeLight = lamp.sight;
            }
            List<LampShade> lamps = LampShade.all;
            for (int step = 0; step < 24 && probes > 0 && lamps.Count > 0; step++)
            {
                cursor = (cursor + 1) % lamps.Count;
                LampShade lamp = lamps[cursor];
                if (!lamp.lit || (lamp.probed && (lamp.distance > probeNear || now - lamp.probeTime < probeInterval))) continue;
                probes--;
                Probe(lamp);
            }
        }

        void Choose()
        {
            bool sunny = !inside && Game.dayNight != null && Game.dayNight.nightBlend < sunnyBlend && Weather.gloom < sunnyGloom;
            for (int i = 0; i < ranked.Count; i++)
            {
                LampShade lamp = ranked[i];
                float score = lamp.strength * (lamp.worth + 0.15f * lamp.range / (10f + lamp.distance * lamp.distance));
                if (lamp.open && !inside) score *= lamp.wild ? 0f : 0.5f;
                if (sunny && lamp.probed && !lamp.sheltered || lamp.distance + Mathf.Min(lamp.range, shadowMargin) > shadowEdge) score = 0f;
                if (lamp.beacon) score += 1000f;
                lamp.score = !lamp.holding ? score : Time.time - lamp.heldTime < holdSeconds ? score * 4f : score * 1.5f;
            }
            int cells = budget * pointCells;
            for (int k = 0; k < ranked.Count && cells > 0; k++)
            {
                int best = k;
                for (int i = k + 1; i < ranked.Count; i++)
                {
                    if (ranked[i].score > ranked[best].score) best = i;
                }
                (ranked[k], ranked[best]) = (ranked[best], ranked[k]);
                int cost = Cells(ranked[k]);
                if (cost > cells || ranked[k].score <= 0f) continue;
                ranked[k].wanted = true;
                cells -= cost;
            }
        }

        void Settle(float dt)
        {
            int used = 0;
            shadowedCount = 0;
            List<LampShade> lamps = LampShade.all;
            for (int i = 0; i < lamps.Count; i++)
            {
                LampShade lamp = lamps[i];
                if (!lamp.holding) continue;
                if (!lamp.wanted && (!lamp.seen || Mathf.Abs(lamp.spread - Rest(lamp)) < 0.02f && (Rest(lamp) < openRest || lamp.cover <= 0f))) Release(lamp);
                else used += Cells(lamp);
            }
            for (int i = 0; i < ranked.Count; i++)
            {
                LampShade lamp = ranked[i];
                if (!lamp.wanted || lamp.holding) continue;
                int cost = Cells(lamp);
                if (used + cost > budget * pointCells) continue;
                used += cost;
                Hold(lamp);
                lamp.heldTime = Time.time;
                lamp.cover = !lamp.fresh && Rest(lamp) >= openRest && lamp.spread >= openRest ? 0f : 1f;
                lamp.target.shadowStrength = lamp.cover;
            }
            Lend();
            for (int i = 0; i < lamps.Count; i++)
            {
                LampShade lamp = lamps[i];
                if (lamp.holding) shadowedCount++;
                if (!lamp.lit) continue;
                if (lamp.holding && lamp.target.shadows != style) lamp.target.shadows = style;
                bool full = lamp.holding && lamp.wanted;
                float cover = full || Rest(lamp) < openRest ? 1f : 0f;
                if (lamp.holding && cover != lamp.cover)
                {
                    lamp.cover = lamp.seen ? Mathf.MoveTowards(lamp.cover, cover, dt / coverSeconds) : cover;
                    lamp.target.shadowStrength = lamp.cover;
                }
                float goal = full ? 1f : Rest(lamp);
                float extra = full ? 1f + Mathf.Min(loanLimit, lamp.loan) : Halo(lamp, goal);
                bool instant = !lamp.seen || lamp.fresh;
                float spread = instant ? goal : Mathf.MoveTowards(lamp.spread, goal, dt / fadeSeconds);
                float gain = instant ? extra : Mathf.MoveTowards(lamp.gain, extra, dt / fadeSeconds);
                lamp.eyeLight = Mathf.MoveTowards(lamp.eyeLight, lamp.sight, dt * 6f);
                if (spread == lamp.spread && gain == lamp.gain) continue;
                lamp.spread = spread;
                lamp.gain = gain;
                lamp.Apply();
            }
        }

        static float Halo(LampShade lamp, float goal)
        {
            float plain = Mathf.Lerp(dimmestHalo, 1f, goal);
            if (lamp.beacon || lamp.open || lamp.target.type != LightType.Point) return plain;
            float soft = haloPeak * lamp.nearest * lamp.nearest / Mathf.Max(0.1f, lamp.strength);
            return Mathf.Lerp(Mathf.Min(plain, soft), plain, Mathf.InverseLerp(haloFaint, haloFull, lamp.range * goal));
        }

        void Lend()
        {
            for (int i = 0; i < ranked.Count; i++) ranked[i].loan = 0f;
            for (int i = 0; i < ranked.Count; i++)
            {
                LampShade lamp = ranked[i];
                if (lamp.holding && lamp.wanted || lamp.sight < 0.5f || lamp.open || Rest(lamp) > 0.9f) continue;
                LampShade nearest = null;
                float best = loanReach * loanReach;
                for (int k = 0; k < ranked.Count; k++)
                {
                    LampShade other = ranked[k];
                    if (!other.holding || !other.wanted || other.sight < 0.5f) continue;
                    float distance = (other.position - lamp.position).sqrMagnitude;
                    if (distance >= best) continue;
                    best = distance;
                    nearest = other;
                }
                if (nearest != null) nearest.loan += loanShare * lamp.strength / Mathf.Max(0.1f, nearest.strength);
            }
        }

        float Rest(LampShade lamp)
        {
            if (lamp.beacon) return 1f;
            if (lamp.open) return inside && lamp.sight < 0.5f ? Mathf.Clamp01(lamp.wallRange / Mathf.Max(0.1f, lamp.range)) : 1f;
            if (lamp.sheltered) return lamp.safeShare;
            return Mathf.Lerp(lamp.safeShare, 1f, (lamp.distance - closeBase - budget * closePerLamp) / closeBlend);
        }

        static int Cells(LampShade lamp) => lamp.beacon || lamp.small ? smallCells : lamp.target != null && lamp.target.type == LightType.Point ? pointCells : spotCells;

        static void Hold(LampShade lamp)
        {
            lamp.holding = true;
            UniversalAdditionalLightData data = lamp.target.GetUniversalAdditionalLightData();
            bool small = lamp.beacon || lamp.small || (lamp.target.type == LightType.Point && !sharp);
            int tier = small ? UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow : UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium;
            if (data.additionalLightsShadowResolutionTier != tier) data.additionalLightsShadowResolutionTier = tier;
            data.softShadowQuality = SoftShadowQuality.Low;
            data.usePipelineSettings = false;
            lamp.target.shadowBias = BiasOf(lamp);
            lamp.target.shadowNormalBias = lamp.target.type == LightType.Point ? 0f : 0.5f;
            lamp.target.shadowNearPlane = lamp.nearPlane;
            lamp.target.shadowStrength = 1f;
            lamp.target.shadows = style;
        }

        static float BiasOf(LampShade lamp) => lamp.target.type != LightType.Point ? beamBias : lamp.roomed ? sealedBias : lamp.snug ? snugBias : reliefBias;

        static void Release(LampShade lamp)
        {
            if (!lamp.holding) return;
            lamp.holding = false;
            if (lamp.target != null) lamp.target.shadows = LightShadows.None;
        }

        static bool Turned(LampShade lamp) => lamp.target.type == LightType.Spot && !lamp.beacon && Vector3.Dot(lamp.target.transform.forward, lamp.probeForward) < probeTurn;

        void ProbeBeam(LampShade lamp, float range, bool buried)
        {
            Transform beam = lamp.target.transform;
            float spread = lamp.target.spotAngle * 0.3f;
            int walls = 0;
            for (int i = 0; i < beamRays; i++)
            {
                Quaternion turn = i == 0 ? Quaternion.identity : Quaternion.Euler(0f, 0f, i * 90f) * Quaternion.Euler(0f, spread, 0f);
                distances[i] = float.MaxValue;
                if (!Obstacle(lamp, beam.rotation * turn * Vector3.forward, range, buried, false, out float distance, out _)) continue;
                distances[i] = distance;
                walls++;
            }
            System.Array.Sort(distances, 0, beamRays);
            lamp.open = walls == 0;
            lamp.sheltered = false;
            lamp.safeRange = walls == 0 ? range : Mathf.Clamp(distances[Mathf.Min(1, walls - 1)] + 0.4f, 1f, range);
        }

        internal void Inspect(LampShade lamp)
        {
            lamp.Learn();
            lamp.position = lamp.target.transform.position;
            Probe(lamp);
        }

        void Probe(LampShade lamp)
        {
            lamp.probed = true;
            lamp.probeTime = Time.time;
            lamp.probePosition = lamp.position;
            lamp.probeForward = lamp.target.transform.forward;
            float range = Mathf.Max(2f, lamp.reach);
            TerrainGenerator terrain = Game.terrain;
            bool buried = terrain != null && terrain.isGenerated && terrain.IsInsideCave(lamp.position);
            if (lamp.target.type == LightType.Spot && !lamp.beacon)
            {
                ProbeBeam(lamp, range, buried);
                return;
            }
            int walls = 0;
            int covers = 0;
            int above = 0;
            int around = 0;
            float reach = float.MaxValue;
            for (int i = 0; i < directions.Length; i++)
            {
                Vector3 direction = directions[i];
                distances[i] = float.MaxValue;
                bool up = direction.y > 0.6f;
                if (up) above++;
                if (!Obstacle(lamp, direction, up ? Mathf.Max(range, 12f) : range, buried, true, out float distance, out float depth)) continue;
                if (up) covers++;
                reach = Mathf.Min(reach, depth);
                if (distance > range) continue;
                if (direction.y == 0f && distance < fortReach) around++;
                distances[i] = distance;
                walls++;
            }
            System.Array.Sort(distances);
            lamp.sheltered = buried || covers * 2 > above || around >= fortWalls;
            lamp.roomed = lamp.sheltered && !buried;
            lamp.around = buried ? directions.Length : around;
            lamp.snug = distances[0] < snugReach;
            lamp.nearest = Mathf.Clamp(distances[0], 0.1f, range);
            if (lamp.holding) lamp.target.shadowBias = BiasOf(lamp);
            lamp.open = !buried && walls < 3;
            lamp.safeRange = walls < 3 ? range : Mathf.Clamp(distances[2], smallestHalo, range);
            if (lamp.roomed) lamp.safeRange = Mathf.Clamp(lamp.safeRange, Mathf.Min(leastHalo, range), Mathf.Max(leastHalo, reach));
        }

        bool Obstacle(LampShade lamp, Vector3 direction, float reach, bool buried, bool floors, out float distance, out float depth)
        {
            distance = float.MaxValue;
            depth = float.MaxValue;
            float solid = float.MaxValue;
            int count = Physics.RaycastNonAlloc(lamp.position, direction, hits, reach, Layers.groundMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= solid || (lamp.body != null && hits[i].collider.transform.IsChildOf(lamp.body))) continue;
                if (!floors && hits[i].normal.y > 0.7f || !buried && hits[i].normal.y > 0.35f && IsGround(hits[i].collider)) continue;
                if (hits[i].collider.GetComponentInParent<ResourceNode>() != null) continue;
                distance = Mathf.Min(distance, hits[i].distance);
                StructurePiece piece = hits[i].collider.GetComponentInParent<StructurePiece>();
                if (piece != null && (piece.kind == PieceKind.Placeable || piece.kind == PieceKind.Lock)) continue;
                solid = hits[i].distance;
                depth = hits[i].normal.y > 0.35f ? float.MaxValue : solid * -Vector3.Dot(direction, hits[i].normal) + DepthOf(hits[i], piece);
            }
            return distance < float.MaxValue;
        }

        static float DepthOf(RaycastHit hit, StructurePiece piece)
        {
            if (hit.normal.y < -0.35f) return roofDepth;
            if (piece == null || BuildText.IsWallLike(piece.kind)) return wallDepth;
            return piece.kind == PieceKind.Door ? leafDepth : float.MaxValue;
        }

        float WallBefore(LampShade lamp)
        {
            Vector3 offset = eye - lamp.position;
            float length = offset.magnitude;
            float nearest = lamp.range;
            if (length < 0.05f) return nearest;
            Vector3 direction = offset / length;
            int count = Physics.RaycastNonAlloc(lamp.position, direction, hits, length, Layers.groundMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                float depth = hits[i].distance * Mathf.Max(0.3f, -Vector3.Dot(direction, hits[i].normal));
                if (depth >= nearest || (lamp.body != null && hits[i].collider.transform.IsChildOf(lamp.body)) || hits[i].collider.GetComponentInParent<ResourceNode>() != null) continue;
                nearest = depth;
            }
            return Mathf.Max(smallestHalo, nearest);
        }

        static bool IsGround(Collider collider)
        {
            Vector3 size = collider.bounds.size;
            return size.x > 40f || size.z > 40f;
        }

        static bool Sees(Vector3 from, Vector3 to, float margin)
        {
            Vector3 offset = to - from;
            float length = offset.magnitude - margin;
            return length <= 0.05f || !Physics.Raycast(from, offset / (length + margin), length, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        void OnBeginCamera(ScriptableRenderContext context, Camera view)
        {
            Undim();
            if (view == null || view != viewModelCamera) return;
            for (int i = 0; i < ranked.Count; i++)
            {
                LampShade lamp = ranked[i];
                if (lamp.target == null || lamp.eyeLight > 0.98f || lamp.distance > lamp.range + 1f) continue;
                lamp.heldIntensity = lamp.target.intensity;
                lamp.target.intensity *= lamp.eyeLight;
                dimmed.Add(lamp);
            }
        }

        void OnEndCamera(ScriptableRenderContext context, Camera view) => Undim();

        void Undim()
        {
            for (int i = 0; i < dimmed.Count; i++)
            {
                if (dimmed[i] != null && dimmed[i].target != null) dimmed[i].target.intensity = dimmed[i].heldIntensity;
            }
            dimmed.Clear();
        }

        void Reflect(float dt)
        {
            DayNightCycle cycle = Game.dayNight;
            if (cycle == null || !cycle.isActiveAndEnabled) return;
            Color sum = Color.clear;
            float room = cycle.indoor * (1f - cycle.caveDarkness);
            for (int i = 0; i < ranked.Count && room > 0.01f; i++)
            {
                LampShade lamp = ranked[i];
                if (lamp.distance > lamp.range) continue;
                float falloff = 1f - lamp.distance * lamp.distance / (lamp.range * lamp.range);
                sum += lamp.target.color.linear * (lamp.strength * lamp.eyeLight * falloff * falloff / (1f + lamp.distance * 0.6f));
            }
            Color goal = sum * (bounceShare * room);
            float peak = Mathf.Max(goal.r, Mathf.Max(goal.g, goal.b));
            if (peak > bounceLimit) goal *= bounceLimit / peak;
            bounce = Color.Lerp(bounce, goal, 1f - Mathf.Exp(-5f * dt));
            if (bounce.r < 0.0005f) return;
            RenderSettings.ambientSkyColor = Raise(RenderSettings.ambientSkyColor, 0.8f);
            RenderSettings.ambientEquatorColor = Raise(RenderSettings.ambientEquatorColor, 1f);
            RenderSettings.ambientGroundColor = Raise(RenderSettings.ambientGroundColor, 0.9f);
        }

        Color Raise(Color ambient, float share)
        {
            Color raised = ambient.linear + bounce * share;
            raised.a = 1f;
            return raised.gamma;
        }

        static Vector3[] BuildDirections()
        {
            var list = new List<Vector3>(26);
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    for (int z = -1; z <= 1; z++)
                    {
                        if (x != 0 || y != 0 || z != 0) list.Add(new Vector3(x, y, z).normalized);
                    }
                }
            }
            return list.ToArray();
        }
    }
}
