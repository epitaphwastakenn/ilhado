using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class BossBase
    {
        enum Fit : byte
        {
            Free,
            Crowded,
            Blocked
        }

        const float surfaceLift = 1.6f;
        const float climbSlope = 0.84f;
        const float scrambleSlope = 1.6f;
        const float fallGravity = 32f;
        const float crushInterval = 0.125f;
        const float fellInterval = 0.1f;
        const float pushMemory = 0.35f;
        const int sampleCount = 9;

        static readonly Collider[] bodyHits = new Collider[96];
        static readonly RaycastHit[] footHits = new RaycastHit[32];
        static readonly float[] levels = new float[sampleCount];
        static readonly float[] fronts = new float[3];
        static readonly Collider[] levelColliders = new Collider[sampleCount];

        public float stepHeight;
        public float crushPerSecond;

        protected bool burrowed;

        readonly List<StructurePiece> pushed = new List<StructurePiece>(8);
        readonly List<StructurePiece> crowd = new List<StructurePiece>(8);
        readonly List<StructurePiece> inside = new List<StructurePiece>(8);
        readonly List<StructurePiece> scratch = new List<StructurePiece>(8);
        readonly List<StructurePiece> supports = new List<StructurePiece>(4);
        readonly List<StructurePiece> rammed = new List<StructurePiece>(8);
        readonly List<StructurePiece> struckPieces = new List<StructurePiece>(16);

        Vector3 homeSpot;
        bool hasHome;
        Vector2 footCenter;
        Vector2 footHalf;
        bool footMeasured;
        Collider[] footParts;
        float growTimer;
        float airborneUntil = -1f;
        float fallSpeed;
        int movedFrame = -10;
        const float openArenaRadius = 48f;
        readonly List<Collider> wedges = new List<Collider>(8);
        float blockedTime;
        float squeeze = 1f;
        float chargeShare = 1f;
        int steerSide = 1;
        float settleTimer;
        float settleLevel;
        float crushTimer;
        float fellTimer;
        float lastPushTime = -10f;
        float nextCrushFx;
        float embeddedTime;
        Vector3 freeSpot;
        float freeLeft;

        protected virtual bool ownsHeight => false;
        protected virtual float bodyClearance => Mathf.Clamp(height * 0.12f, 0.9f, 1.6f);

        protected virtual bool ShapesFootprint(Collider part) => true;

        public float climbHeight => stepHeight > 0f ? stepHeight : Mathf.Clamp(height * 0.42f, 2.2f, 8.5f);
        public bool isAirborne => Time.time < airborneUntil;
        public bool standingOnTerrain => Feet() <= GroundHeight(transform.position) + 0.35f;
        public Vector3 homePoint => hasHome ? homeSpot : arena;
        public Vector2 footprintHalf
        {
            get
            {
                MeasureFootprint();
                return footHalf;
            }
        }

        bool worldAware => !burrowed && !ownsHeight && BossWorld.ready;
        float clearance => bodyClearance + hoverHeight;
        float bodyRadius => Mathf.Max(0.8f, radius * 0.62f);
        float bodyTop => Mathf.Clamp(height * 0.8f, 3f, 16f) + hoverHeight;
        float crushRate => crushPerSecond > 0f ? crushPerSecond : 110f + 32f * radius;
        float slamDamage => 220f + 60f * radius;
        float ClimbSpeed() => Mathf.Max(5f, moveSpeed * 1.6f);

        float Feet() => transform.position.y - hoverHeight;

        void MeasureFootprint()
        {
            if (footMeasured) return;
            footMeasured = true;
            footParts = GetComponentsInChildren<Collider>(true);
            ReadFootprint(false);
        }

        void GrowFootprint()
        {
            byte state = animState.Value;
            if (state != animIdle && state != animMove) return;
            if (isIntro || isAirborne || footParts == null || !growsFootprint) return;
            ReadFootprint(true);
        }

        void ReadFootprint(bool grow)
        {
            if (keeled)
            {
                footCenter = Vector2.zero;
                footHalf = keelHalf;
                return;
            }
            Collider[] parts = footParts;
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            Vector2 allMin = min;
            Vector2 allMax = max;
            Transform root = transform;
            for (int i = 0; i < parts.Length; i++)
            {
                Collider part = parts[i];
                if (part == null || part.isTrigger || !ShapesFootprint(part)) continue;
                Vector3 center;
                Vector3 extents;
                switch (part)
                {
                    case BoxCollider box:
                        center = box.center;
                        extents = box.size * 0.5f;
                        break;
                    case SphereCollider sphere:
                        center = sphere.center;
                        extents = Vector3.one * sphere.radius;
                        break;
                    case CapsuleCollider capsule:
                        center = capsule.center;
                        extents = Vector3.one * capsule.radius;
                        extents[capsule.direction] = Mathf.Max(capsule.radius, capsule.height * 0.5f);
                        break;
                    case MeshCollider mesh when mesh.sharedMesh != null:
                        center = mesh.sharedMesh.bounds.center;
                        extents = mesh.sharedMesh.bounds.extents;
                        break;
                    default:
                        continue;
                }
                var low = new Vector2(float.MaxValue, float.MaxValue);
                var high = new Vector2(float.MinValue, float.MinValue);
                float bottom = float.MaxValue;
                for (int corner = 0; corner < 8; corner++)
                {
                    var offset = new Vector3((corner & 1) == 0 ? -extents.x : extents.x, (corner & 2) == 0 ? -extents.y : extents.y, (corner & 4) == 0 ? -extents.z : extents.z);
                    Vector3 local = root.InverseTransformPoint(part.transform.TransformPoint(center + offset));
                    low = Vector2.Min(low, new Vector2(local.x, local.z));
                    high = Vector2.Max(high, new Vector2(local.x, local.z));
                    bottom = Mathf.Min(bottom, local.y);
                }
                allMin = Vector2.Min(allMin, low);
                allMax = Vector2.Max(allMax, high);
                if (bottom > Mathf.Max(height * 0.55f, 7.5f)) continue;
                min = Vector2.Min(min, low);
                max = Vector2.Max(max, high);
            }
            if (min.x > max.x)
            {
                min = allMin;
                max = allMax;
            }
            float limit = Mathf.Max(1f, radius * 2.8f);
            if (min.x > max.x)
            {
                if (grow) return;
                footCenter = Vector2.zero;
                footHalf = new Vector2(bodyRadius, bodyRadius);
                return;
            }
            const float margin = 0.35f;
            min = Vector2.Max(min - new Vector2(margin, margin), new Vector2(-limit, -limit));
            max = Vector2.Min(max + new Vector2(margin, margin), new Vector2(limit, limit));
            if (grow)
            {
                min = Vector2.Min(min, footCenter - footHalf);
                max = Vector2.Max(max, footCenter + footHalf);
            }
            footCenter = (min + max) * 0.5f;
            footHalf = Vector2.Max((max - min) * 0.5f, new Vector2(0.8f, 0.8f));
        }

        Vector3 FootPoint(Vector3 at, Quaternion yaw, float x, float z)
        {
            return at + yaw * new Vector3(footCenter.x + x, 0f, footCenter.y + z);
        }

        void MarkHome()
        {
            homeSpot = transform.position;
            hasHome = true;
            fallSpeed = 0f;
            settleTimer = 0f;
        }

        public void TurnTo(Quaternion rotation)
        {
            if (!IsServer || TurnBlocked(rotation)) return;
            transform.rotation = rotation;
        }

        bool TurnBlocked(Quaternion turned)
        {
            if (!worldAware || isAirborne) return false;
            Vector3 position = transform.position;
            float feet = Feet();
            Vector3 next = turned * Vector3.forward;
            if (Vector3.Angle(forward, next) < 0.5f) return false;
            if (Body(position, feet, next, false, scratch, 1f) != Fit.Blocked) return false;
            return Body(position, feet, forward, false, scratch, 1f) != Fit.Blocked;
        }

        void RecoverWorldState()
        {
            airborneUntil = -1f;
            if (!burrowed || ownsHeight) return;
            burrowed = false;
            SnapToSurface();
        }

        public bool PlaceAt(Vector3 position) => Advance(position, 0f);

        public bool ChargeTo(Vector3 position, float ramDamage) => Advance(position, Mathf.Max(0f, ramDamage));

        public void BeginCharge(float bodyShare = 1f)
        {
            rammed.Clear();
            chargeShare = bodyShare;
        }

        public float RamDamage(float multiplier) => (380f + 70f * radius) * Mathf.Max(0f, multiplier);

        public bool MoveTowards(Vector3 point, float speedMultiplier, float dt)
        {
            if (!IsServer) return false;
            if (keeled) return SailTowards(point, speedMultiplier, dt);
            Vector3 position = transform.position;
            Vector3 delta = point - position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (distance < 0.05f)
            {
                Settle(dt);
                return true;
            }
            Vector3 direction = delta / distance;
            float speed = moveSpeed * Mathf.Max(0f, speedMultiplier);
            if (!worldAware)
            {
                FaceDirection(direction, dt, 1f);
                float raw = Mathf.Min(distance, speed * Mathf.Clamp(Vector3.Dot(forward, direction), 0.3f, 1f) * dt);
                Vector3 target = position + direction * raw;
                if (ZoneBlocked(position, target)) return false;
                PlaceRaw(target);
                return distance - raw < 0.05f;
            }
            float look = Mathf.Max(0.45f, speed * dt * 1.5f);
            bool stubborn = ZoneForbidden(point, arena) || PlanarDistance(point, arena) > leashRange;
            Fit fit = Steer(position, direction, look, stubborn, out Vector3 chosen, out float level);
            FaceDirection(chosen, dt, 1f);
            if (fit != Fit.Free)
            {
                Hold(fit, dt);
                return false;
            }
            blockedTime = 0f;
            float alignment = Mathf.Clamp(Vector3.Dot(forward, chosen), 0.3f, 1f);
            float step = Mathf.Min(distance, speed * alignment * dt);
            Vector3 next = position + chosen * step;
            Commit(next, Follow(position + chosen * look, next, level), step, dt);
            return Vector3.Dot(chosen, direction) > 0.999f && distance - step < 0.05f;
        }

        bool Advance(Vector3 position, float ram)
        {
            if (!IsServer) return false;
            position = ClampToLeash(position);
            Vector3 here = transform.position;
            Vector3 delta = position - here;
            delta.y = 0f;
            float distance = delta.magnitude;
            float dt = Time.deltaTime;
            if (distance < 0.02f)
            {
                Settle(dt);
                return true;
            }
            if (!worldAware)
            {
                if (ZoneBlocked(here, position)) return false;
                PlaceRaw(position);
                return true;
            }
            Vector3 direction = delta / distance;
            float look = Mathf.Max(0.45f, distance * 1.25f);
            Vector3 facing = forward;
            Fit fit = TryStep(here, direction, facing, look, Feet(), false, out float level, crowd);
            if (fit == Fit.Crowded && ram > 0f && Ram(crowd, ram, direction)) fit = TryStep(here, direction, facing, look, Feet(), false, out level, crowd);
            if (fit == Fit.Blocked && ram > 0f && chargeShare < 1f && InArena(here))
            {
                squeeze = chargeShare;
                fit = TryStep(here, direction, facing, look, Feet(), false, out level, crowd);
                if (fit == Fit.Crowded && Ram(crowd, ram, direction)) fit = TryStep(here, direction, facing, look, Feet(), false, out level, crowd);
                squeeze = 1f;
            }
            if (fit != Fit.Free)
            {
                Hold(fit, dt);
                return false;
            }
            blockedTime = 0f;
            Commit(new Vector3(position.x, here.y, position.z), Follow(here + direction * look, position, level), distance, dt);
            return true;
        }

        float Follow(Vector3 probe, Vector3 next, float level)
        {
            float floor = GroundHeight(probe);
            return level <= floor + 0.05f ? GroundHeight(next) : level;
        }

        void PlaceRaw(Vector3 position)
        {
            position.y = GroundHeight(position) + hoverHeight;
            transform.position = position;
            movedFrame = Time.frameCount;
        }

        public void PlaceFree(Vector3 position)
        {
            if (!IsServer) return;
            Vector3 spot = FindStandSpot(ClampToLeash(position), arena, 18f, false, true);
            transform.position = spot + Vector3.up * hoverHeight;
            movedFrame = Time.frameCount;
            fallSpeed = 0f;
            settleTimer = 0f;
        }

        public void SnapToSurface()
        {
            if (!IsServer) return;
            Vector3 position = transform.position;
            float level = BossWorld.ready ? SupportAt(position, Mathf.Max(Feet(), GroundHeight(position))) : GroundHeight(position);
            transform.position = new Vector3(position.x, level + hoverHeight, position.z);
            fallSpeed = 0f;
            settleTimer = 0f;
        }

        Fit Steer(Vector3 position, Vector3 direction, float look, bool stubborn, out Vector3 chosen, out float level)
        {
            float feet = Feet();
            bool scramble = blockedTime > 2.5f;
            chosen = direction;
            Vector3 facing = forward;
            Fit fit = TryStep(position, direction, facing, look, feet, scramble, out level, crowd);
            if (fit != Fit.Blocked) return fit;
            if (stubborn && ZoneBlocked(position, position + direction * look)) return Fit.Blocked;
            int first = steerSide;
            for (int k = 1; k <= 4; k++)
            {
                float angle = 34f * k;
                for (int s = 0; s < 2; s++)
                {
                    int side = s == 0 ? first : -first;
                    Vector3 candidate = Quaternion.Euler(0f, angle * side, 0f) * direction;
                    if (TryStep(position, candidate, facing, look, feet, scramble, out float candidateLevel, null) != Fit.Free) continue;
                    steerSide = side;
                    chosen = candidate;
                    level = candidateLevel;
                    return Fit.Free;
                }
            }
            return Fit.Blocked;
        }

        Fit TryStep(Vector3 position, Vector3 direction, Vector3 facing, float look, float feet, bool scramble, out float level, List<StructurePiece> found)
        {
            Vector3 probe = position + direction * look;
            level = feet;
            if (ZoneBlocked(position, probe)) return Fit.Blocked;
            float reach = scramble ? climbHeight * 1.6f : climbHeight;
            Fit fit = Footing(probe, feet, reach, facing, direction, false, out level, found);
            if (fit == Fit.Blocked && CollectWedges(position, feet, facing, direction))
            {
                fit = Footing(probe, feet, reach, facing, direction, false, out level, found);
                wedges.Clear();
            }
            if (fit == Fit.Blocked) return fit;
            float floor = GroundHeight(probe);
            if (level <= floor + 0.05f && feet <= GroundHeight(position) + 0.5f && TooSteep(position, direction, scramble ? scrambleSlope : climbSlope)) return Fit.Blocked;
            return fit;
        }

        static bool InArena(Vector3 point) => Game.pois != null && PlanarDistance(point, Game.pois.bossArena) < openArenaRadius;

        bool CollectWedges(Vector3 at, float level, Vector3 facing, Vector3 heading)
        {
            wedges.Clear();
            bool open = InArena(at);
            float bottom = level + clearance;
            float top = Mathf.Max(bottom + 0.5f, level + bodyTop);
            Quaternion yaw = Yaw(facing);
            Vector3 middle = FootPoint(at, yaw, 0f, 0f);
            var half = new Vector3(footHalf.x, (top - bottom) * 0.5f, footHalf.y);
            int count = Physics.OverlapBoxNonAlloc(new Vector3(middle.x, (bottom + top) * 0.5f, middle.z), half, bodyHits, yaw, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!BossWorld.IsStatic(BossWorld.Classify(bodyHits[i]))) continue;
                if (open || Vector3.Dot(bodyHits[i].bounds.center - at, heading) < 0f) wedges.Add(bodyHits[i]);
            }
            return wedges.Count > 0;
        }

        bool TooSteep(Vector3 position, Vector3 direction, float limit)
        {
            MeasureFootprint();
            float run = Mathf.Max(1f, Mathf.Min(footHalf.x, footHalf.y) * 0.8f);
            float near = GroundHeight(position + direction * 0.3f);
            float far = GroundHeight(position + direction * (run + 0.3f));
            return (far - near) / run > limit;
        }

        void Hold(Fit fit, float dt)
        {
            if (fit == Fit.Crowded)
            {
                pushed.Clear();
                pushed.AddRange(crowd);
                lastPushTime = Time.time;
            }
            else
            {
                blockedTime += dt;
            }
            Settle(dt);
        }

        void Commit(Vector3 next, float level, float step, float dt)
        {
            float feet = Feet();
            float y = level;
            if (level > feet + 0.01f)
            {
                y = Mathf.MoveTowards(feet, level, ClimbSpeed() * dt);
                fallSpeed = 0f;
            }
            else if (level < feet - 0.01f)
            {
                float snap = Mathf.Max(0.3f, step * 1.6f);
                if (fallSpeed <= 0f && feet - level <= snap)
                {
                    y = level;
                }
                else
                {
                    fallSpeed += fallGravity * dt;
                    y = Mathf.Max(level, feet - fallSpeed * dt);
                    if (y <= level + 0.001f) Touchdown(new Vector3(next.x, level, next.z));
                }
            }
            else if (fallSpeed > 0f)
            {
                Touchdown(new Vector3(next.x, level, next.z));
            }
            transform.position = new Vector3(next.x, y + hoverHeight, next.z);
            if (step > 0f) movedFrame = Time.frameCount;
        }

        void Touchdown(Vector3 point)
        {
            float impact = fallSpeed;
            fallSpeed = 0f;
            settleTimer = 0f;
            if (impact < 7f) return;
            float strength = Mathf.Clamp01((impact - 5f) / 15f);
            ImpactWorld(point, radius * 0.9f, strength);
            PlaySharedFx(BossSharedFx.Dust, point, Mathf.Max(1.5f, radius * 0.45f));
            PlaySound(SfxId.BossSlam, point, 0.45f + 0.5f * strength, 1.2f);
            ShakePlayers(point, 30f + radius * 4f, 0.2f + 0.4f * strength);
        }

        void Settle(float dt)
        {
            if (!worldAware || isAirborne) return;
            settleTimer -= dt;
            float feet = Feet();
            Vector3 position = transform.position;
            if (settleTimer <= 0f || fallSpeed > 0f)
            {
                settleTimer = 0.1f;
                settleLevel = SupportAt(position, feet);
            }
            Commit(position, settleLevel, 0f, dt);
        }

        float SupportAt(Vector3 at, float feet)
        {
            float floor = GroundHeight(at);
            int count = SampleLevels(at, forward, Mathf.Max(feet, floor) + 0.3f);
            float best = floor;
            if (count >= 3) best = Mathf.Max(best, levels[2]);
            if (count >= 1 && levels[0] >= feet - 0.35f) best = Mathf.Max(best, levels[0]);
            supports.Clear();
            for (int i = 0; i < count; i++)
            {
                if (Mathf.Abs(levels[i] - best) > 0.3f) continue;
                if (BossWorld.Classify(levelColliders[i]) != BossSurface.Structure) continue;
                StructurePiece piece = BossWorld.PieceOf(levelColliders[i]);
                if (piece != null && piece.isAlive && !supports.Contains(piece)) supports.Add(piece);
            }
            return best;
        }

        int SampleLevels(Vector3 at, Vector3 facing, float top)
        {
            MeasureFootprint();
            int count = 0;
            Quaternion yaw = Yaw(facing);
            float hx = footHalf.x * 0.82f;
            float hz = footHalf.y * 0.82f;
            for (int i = 0; i < sampleCount; i++)
            {
                Vector3 sample;
                if (i == 0)
                {
                    sample = FootPoint(at, yaw, 0f, 0f);
                }
                else
                {
                    float angle = (i - 1) * Mathf.PI * 0.25f;
                    float cx = Mathf.Cos(angle);
                    float cz = Mathf.Sin(angle);
                    if ((i & 1) == 0)
                    {
                        cx = Mathf.Sign(cx);
                        cz = Mathf.Sign(cz);
                    }
                    sample = FootPoint(at, yaw, cx * hx, cz * hz);
                }
                float floor = GroundHeight(sample);
                if (top <= floor + 0.05f) continue;
                int hits = Physics.RaycastNonAlloc(new Vector3(sample.x, top + 0.05f, sample.z), Vector3.down, footHits, top - floor + 0.35f, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
                float best = floor + 0.05f;
                Collider holder = null;
                for (int h = 0; h < hits; h++)
                {
                    RaycastHit hit = footHits[h];
                    float y = hit.point.y;
                    if (y <= best || hit.normal.y < BossWorld.supportNormal) continue;
                    if (!BossWorld.IsSupport(BossWorld.Classify(hit.collider))) continue;
                    best = y;
                    holder = hit.collider;
                }
                if (holder == null) continue;
                int slot = count++;
                while (slot > 0 && levels[slot - 1] < best)
                {
                    levels[slot] = levels[slot - 1];
                    levelColliders[slot] = levelColliders[slot - 1];
                    slot--;
                }
                levels[slot] = best;
                levelColliders[slot] = holder;
            }
            return count;
        }

        Fit Footing(Vector3 at, float feet, float reach, Vector3 facing, Vector3 heading, bool strict, out float level, List<StructurePiece> found)
        {
            float floor = GroundHeight(at);
            float top = Mathf.Max(feet, floor) + reach;
            int count = SampleLevels(at, facing, top);
            float high = count >= 1 ? levels[0] : floor;
            float third = count >= 3 ? levels[2] : floor;
            float front = strict ? floor : FrontLevel(at, heading, top);
            level = floor;
            bool crowded = false;
            float crowdedLevel = floor;
            if (found != null) found.Clear();
            for (int pass = 0; pass < 4; pass++)
            {
                float candidate = pass == 0 ? third : pass == 1 ? floor : pass == 2 ? front : high;
                if (pass != 1 && candidate <= floor + 0.05f) continue;
                if (pass == 2 && Mathf.Abs(candidate - third) < 0.05f) continue;
                if (pass == 3 && (strict || Mathf.Abs(candidate - feet) > 0.6f || Mathf.Abs(candidate - third) < 0.05f || Mathf.Abs(candidate - front) < 0.05f)) continue;
                Fit fit = Body(at, candidate, facing, strict, scratch, 1f);
                if (fit == Fit.Free)
                {
                    level = candidate;
                    return Fit.Free;
                }
                if (fit != Fit.Crowded || crowded) continue;
                crowded = true;
                crowdedLevel = candidate;
                if (found != null) found.AddRange(scratch);
            }
            if (!crowded)
            {
                if (strict || feet <= floor + 0.5f || Body(at, floor, facing, false, scratch, 0.55f) != Fit.Free) return Fit.Blocked;
                level = floor;
                return Fit.Free;
            }
            level = crowdedLevel;
            return Fit.Crowded;
        }

        float FrontLevel(Vector3 at, Vector3 facing, float top)
        {
            facing.y = 0f;
            float floor = GroundHeight(at);
            if (facing.sqrMagnitude < 0.0001f) return floor;
            facing.Normalize();
            MeasureFootprint();
            Quaternion yaw = Yaw(facing);
            int count = 0;
            for (int i = 0; i < 3; i++)
            {
                Vector3 sample = FootPoint(at, yaw, (i - 1) * footHalf.x * 0.6f, footHalf.y + 0.9f);
                float ground = GroundHeight(sample);
                if (top <= ground + 0.05f) continue;
                int hits = Physics.RaycastNonAlloc(new Vector3(sample.x, top + 0.05f, sample.z), Vector3.down, footHits, top - ground + 0.35f, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
                float best = ground + 0.05f;
                bool found = false;
                for (int h = 0; h < hits; h++)
                {
                    RaycastHit hit = footHits[h];
                    if (hit.point.y <= best || hit.normal.y < BossWorld.supportNormal) continue;
                    if (!BossWorld.IsSupport(BossWorld.Classify(hit.collider))) continue;
                    best = hit.point.y;
                    found = true;
                }
                if (found) fronts[count++] = best;
            }
            if (count < 2) return floor;
            float a = fronts[0];
            float b = fronts[1];
            float second = count == 2 ? Mathf.Min(a, b) : Mathf.Max(Mathf.Min(a, b), Mathf.Min(Mathf.Max(a, b), fronts[2]));
            return Mathf.Max(floor, second);
        }

        Fit Body(Vector3 at, float level, Vector3 facing, bool strict, List<StructurePiece> found, float shrink)
        {
            if (found != null) found.Clear();
            MeasureFootprint();
            float bottom = level + (strict ? 0.3f + hoverHeight : clearance);
            float top = Mathf.Max(bottom + 0.5f, level + bodyTop);
            Quaternion yaw = Yaw(facing);
            Vector3 middle = FootPoint(at, yaw, 0f, 0f);
            var center = new Vector3(middle.x, (bottom + top) * 0.5f, middle.z);
            shrink *= squeeze;
            var half = new Vector3(footHalf.x * shrink, (top - bottom) * 0.5f, footHalf.y * shrink);
            int count = Physics.OverlapBoxNonAlloc(center, half, bodyHits, yaw, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
            bool crowded = false;
            for (int i = 0; i < count; i++)
            {
                BossSurface kind = BossWorld.Classify(bodyHits[i]);
                if (BossWorld.IsStatic(kind))
                {
                    if (wedges.Contains(bodyHits[i])) continue;
                    return Fit.Blocked;
                }
                if (kind != BossSurface.Structure) continue;
                StructurePiece piece = BossWorld.PieceOf(bodyHits[i]);
                if (piece == null || !piece.isAlive) continue;
                crowded = true;
                if (found != null && !found.Contains(piece)) found.Add(piece);
            }
            return crowded ? Fit.Crowded : Fit.Free;
        }

        static Quaternion Yaw(Vector3 facing)
        {
            facing.y = 0f;
            return facing.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(facing.normalized, Vector3.up) : Quaternion.identity;
        }

        bool ZoneBlocked(Vector3 from, Vector3 to)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated)
            {
                if (terrain.IsCaveFootprint(to.x, to.z) && !terrain.IsCaveFootprint(from.x, from.z)) return true;
                float limit = terrain.boundaryRadius - radius * 0.5f;
                float outer = to.x * to.x + to.z * to.z;
                if (outer > limit * limit && outer > from.x * from.x + from.z * from.z) return true;
            }
            Vector3 home = arena;
            float leash = Mathf.Max(5f, leashRange);
            float away = PlanarDistance(to, home);
            if (away > leash && away > PlanarDistance(from, home)) return true;
            PoiGenerator pois = Game.pois;
            if (pois == null) return false;
            IReadOnlyList<PoiInfo> list = pois.pois;
            for (int i = 0; i < list.Count; i++)
            {
                PoiInfo poi = list[i];
                if (!Forbids(poi, home)) continue;
                float keep = KeepRadius(poi, pois);
                float distance = PlanarDistance(to, poi.position);
                if (distance < keep && distance < PlanarDistance(from, poi.position) - 0.0005f) return true;
            }
            return false;
        }

        bool ZoneForbidden(Vector3 point, Vector3 home)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated)
            {
                if (terrain.IsCaveFootprint(point.x, point.z)) return true;
                float limit = terrain.boundaryRadius - radius * 0.5f;
                if (point.x * point.x + point.z * point.z > limit * limit) return true;
            }
            PoiGenerator pois = Game.pois;
            if (pois == null) return false;
            IReadOnlyList<PoiInfo> list = pois.pois;
            for (int i = 0; i < list.Count; i++)
            {
                PoiInfo poi = list[i];
                if (Forbids(poi, home) && PlanarDistance(point, poi.position) < KeepRadius(poi, pois)) return true;
            }
            return false;
        }

        static bool Forbids(PoiInfo poi, Vector3 home)
        {
            if (poi.kind == PoiKind.Trader) return true;
            if (poi.kind == PoiKind.BossArena) return false;
            return PlanarDistance(home, poi.position) >= poi.radius;
        }

        float KeepRadius(PoiInfo poi, PoiGenerator pois)
        {
            float keep = poi.radius + radius * 0.5f;
            if (poi.kind == PoiKind.Trader) keep = Mathf.Max(keep, pois.safeZoneRadius + radius + 2f);
            return keep;
        }

        Vector3 KeepOut(Vector3 point)
        {
            PoiGenerator pois = Game.pois;
            if (pois == null) return point;
            Vector3 home = arena;
            IReadOnlyList<PoiInfo> list = pois.pois;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    PoiInfo poi = list[i];
                    if (!Forbids(poi, home)) continue;
                    float keep = KeepRadius(poi, pois) + 0.5f;
                    Vector3 offset = point - poi.position;
                    offset.y = 0f;
                    if (offset.sqrMagnitude >= keep * keep) continue;
                    Vector3 away = offset.sqrMagnitude > 0.01f ? offset.normalized : (transform.position - poi.position).normalized;
                    away.y = 0f;
                    if (away.sqrMagnitude < 0.01f) away = forward;
                    Vector3 pushedOut = poi.position + away.normalized * keep;
                    point = new Vector3(pushedOut.x, point.y, pushedOut.z);
                }
            }
            return point;
        }

        public Vector3 FindStandSpot(Vector3 center, Vector3 home, float maxRadius, bool strict, bool allowElevated) => FindStandSpot(center, home, maxRadius, strict, allowElevated, forward);

        public Vector3 FindStandSpot(Vector3 center, Vector3 home, float maxRadius, bool strict, bool allowElevated, Vector3 facing)
        {
            if (TryStandSpot(center, home, maxRadius, strict, false, facing, out Vector3 spot)) return spot;
            if (allowElevated && TryStandSpot(center, home, maxRadius, strict, true, facing, out spot)) return spot;
            return new Vector3(center.x, GroundHeight(center), center.z);
        }

        bool TryStandSpot(Vector3 center, Vector3 home, float maxRadius, bool strict, bool allowElevated, Vector3 facing, out Vector3 spot)
        {
            spot = center;
            if (!BossWorld.ready) return true;
            TerrainGenerator terrain = Game.terrain;
            for (float ring = 0f; ring <= maxRadius + 0.01f; ring += 2.5f)
            {
                int count = ring < 0.1f ? 1 : Mathf.Clamp(Mathf.CeilToInt(ring * 2f), 6, 28);
                float offset = ring * 0.37f;
                for (int k = 0; k < count; k++)
                {
                    float angle = offset + k * Mathf.PI * 2f / count;
                    Vector3 point = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * ring;
                    if (ZoneForbidden(point, home)) continue;
                    if (strict && terrain.GetNormal(point.x, point.z).y < 0.86f) continue;
                    float floor = GroundHeight(point);
                    float reach = allowElevated ? climbHeight : 0.3f;
                    if (Footing(point, floor, reach, facing, facing, strict, out float level, null) != Fit.Free) continue;
                    if (!allowElevated && level > floor + 0.35f) continue;
                    spot = new Vector3(point.x, level, point.z);
                    return true;
                }
            }
            return false;
        }

        public Vector3 LandingSpot(Vector3 destination)
        {
            Vector3 point = ClampToLeash(destination);
            if (!BossWorld.ready) return Ground(point);
            point = KeepOut(point);
            Vector3 home = arena;
            if (ZoneForbidden(point, home)) return FindStandSpot(point, home, 18f, false, true);
            float floor = GroundHeight(point);
            Fit fit = Footing(point, floor, 80f, forward, forward, false, out float level, null);
            if (fit != Fit.Blocked) return new Vector3(point.x, level, point.z);
            return FindStandSpot(point, home, 18f, false, true);
        }

        public Vector3 OpenGround(Vector3 point, float columnHeight)
        {
            MeasureFootprint();
            return OpenGround(point, footHalf, footCenter, columnHeight);
        }

        public Vector3 OpenGround(Vector3 point, float clearRadius, float columnHeight) => OpenGround(point, new Vector2(clearRadius, clearRadius), Vector2.zero, columnHeight);

        Vector3 OpenGround(Vector3 point, Vector2 half, Vector2 shift, float columnHeight)
        {
            point = KeepOut(ClampToLeash(point));
            if (!BossWorld.ready) return Ground(point);
            Vector3 home = arena;
            for (float ring = 0f; ring <= 32.01f; ring += 2f)
            {
                int count = ring < 0.1f ? 1 : Mathf.Clamp(Mathf.CeilToInt(ring * 2f), 6, 24);
                float start = ring * 0.41f;
                for (int k = 0; k < count; k++)
                {
                    float angle = start + k * Mathf.PI * 2f / count;
                    Vector3 candidate = point + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * ring;
                    if (ZoneForbidden(candidate, home)) continue;
                    float floor = GroundHeight(candidate);
                    if (ColumnBlocked(candidate, floor, half, shift, columnHeight)) continue;
                    return new Vector3(candidate.x, floor, candidate.z);
                }
            }
            Vector3 fallback = homePoint;
            return new Vector3(fallback.x, GroundHeight(fallback), fallback.z);
        }

        bool ColumnBlocked(Vector3 point, float floor, Vector2 extents, Vector2 offset, float columnHeight)
        {
            float bottom = floor + 0.45f;
            float top = floor + Mathf.Max(1f, columnHeight);
            Quaternion yaw = Yaw(forward);
            Vector3 middle = point + yaw * new Vector3(offset.x, 0f, offset.y);
            var center = new Vector3(middle.x, (bottom + top) * 0.5f, middle.z);
            var half = new Vector3(extents.x, (top - bottom) * 0.5f, extents.y);
            int count = Physics.OverlapBoxNonAlloc(center, half, bodyHits, yaw, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (BossWorld.IsStatic(BossWorld.Classify(bodyHits[i]))) return true;
            }
            return false;
        }

        protected virtual Vector3 chestCenter => transform.position;

        public Vector3 ChestSpot()
        {
            Vector3 at = chestCenter;
            if (!BossWorld.ready) return at;
            Vector3 home = arena;
            for (float ring = 0f; ring <= 24.01f; ring += 2f)
            {
                int count = ring < 0.1f ? 1 : Mathf.Clamp(Mathf.CeilToInt(ring * 2f), 6, 24);
                for (int k = 0; k < count; k++)
                {
                    float angle = ring * 0.29f + k * Mathf.PI * 2f / count;
                    Vector3 point = at + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * ring;
                    if (ring > 0.1f && ZoneForbidden(point, home)) continue;
                    float floor = GroundHeight(point);
                    if (BossWorld.TryElevated(new Vector3(point.x, Mathf.Max(at.y, floor), point.z), 8f, floor + 0.25f, out _)) continue;
                    if (ChestBlocked(point, floor)) continue;
                    return new Vector3(point.x, floor, point.z);
                }
            }
            return at;
        }

        bool ChestBlocked(Vector3 point, float floor)
        {
            var center = new Vector3(point.x, floor + 1.05f, point.z);
            int count = Physics.OverlapBoxNonAlloc(center, new Vector3(1.1f, 0.8f, 1.1f), bodyHits, Quaternion.identity, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                BossSurface kind = BossWorld.Classify(bodyHits[i]);
                if (kind != BossSurface.Ignore && kind != BossSurface.Terrain) return true;
            }
            return false;
        }

        public IEnumerator Leap(Vector3 destination, float seconds, float arcHeight) => LeapTo(LandingSpot(destination), seconds, arcHeight);

        public IEnumerator LeapTo(Vector3 landing, float seconds, float arcHeight)
        {
            Vector3 start = transform.position;
            Vector3 end = landing + Vector3.up * hoverHeight;
            float arc = UnderRoof(start, end, ClearArc(start, end, arcHeight));
            float duration = Mathf.Max(0.05f, seconds);
            float timer = 0f;
            fallSpeed = 0f;
            airborneUntil = Time.time + duration + 0.5f;
            while (timer < duration && isAlive)
            {
                timer += Time.deltaTime;
                airborneUntil = Time.time + 0.5f;
                float t = Mathf.Clamp01(timer / duration);
                Vector3 position = Vector3.Lerp(start, end, t);
                position.y = Mathf.Lerp(start.y, end.y, t) + 4f * arc * t * (1f - t);
                transform.position = position;
                FaceDirection(end - start, Time.deltaTime, 2f);
                yield return null;
            }
            airborneUntil = -1f;
            if (!isAlive) yield break;
            transform.position = end;
            movedFrame = Time.frameCount;
            settleTimer = 0f;
            ImpactWorld(end - Vector3.up * hoverHeight, radius * 0.95f, 1f);
        }

        float UnderRoof(Vector3 start, Vector3 end, float arc)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.hasCeiling) return arc;
            for (int i = 1; i < 10; i++)
            {
                float t = i / 10f;
                Vector3 point = Vector3.Lerp(start, end, t);
                float room = terrain.CeilingAt(point.x, point.z) - point.y - height - 1.5f;
                arc = Mathf.Min(arc, Mathf.Max(1f, room / (4f * t * (1f - t))));
            }
            return arc;
        }

        float ClearArc(Vector3 start, Vector3 end, float arcHeight)
        {
            float arc = Mathf.Max(0f, arcHeight);
            if (!BossWorld.ready) return arc;
            float scan = Mathf.Max(start.y, end.y) + arcHeight + 40f;
            float spread = bodyRadius * 0.75f;
            for (int i = 1; i < 10; i++)
            {
                float t = i / 10f;
                Vector3 point = Vector3.Lerp(start, end, t);
                float top = float.MinValue;
                for (int k = 0; k < 5; k++)
                {
                    Vector3 sample = point;
                    if (k > 0)
                    {
                        float angle = (k - 1) * Mathf.PI * 0.5f;
                        sample += new Vector3(Mathf.Cos(angle) * spread, 0f, Mathf.Sin(angle) * spread);
                    }
                    top = Mathf.Max(top, BossWorld.ObstacleTop(sample, scan, GroundHeight(sample)));
                }
                float baseline = Mathf.Lerp(start.y, end.y, t) - hoverHeight;
                float need = top + 0.6f - baseline;
                if (need > 0f) arc = Mathf.Max(arc, need / (4f * t * (1f - t)));
            }
            return Mathf.Min(arc, arcHeight + 30f);
        }

        void WorldTick(float dt)
        {
            if (!worldAware) return;
            SlideFree(dt);
            bool moving = movedFrame >= Time.frameCount - 1;
            if (!isAirborne && !moving) Settle(dt);
            growTimer -= dt;
            if (growTimer <= 0f)
            {
                growTimer = 0.5f;
                GrowFootprint();
            }
            crushTimer -= dt;
            if (crushTimer <= 0f)
            {
                crushTimer = crushInterval;
                CrushTick();
            }
            fellTimer -= dt;
            if (fellTimer <= 0f)
            {
                fellTimer = fellInterval;
                if (isAirborne || movedFrame >= Time.frameCount - 15) FellTick();
            }
        }

        void CrushTick()
        {
            float now = Time.time;
            float amount = crushRate * crushInterval * damageScale;
            Vector3 contact = Vector3.zero;
            int damaged = 0;
            struckPieces.Clear();
            if (now - lastPushTime < pushMemory)
            {
                for (int i = 0; i < pushed.Count; i++) damaged += Crush(pushed[i], amount, ref contact);
            }
            if (!isAirborne)
            {
                Vector3 position = transform.position;
                SupportAt(position, Feet());
                Fit fit = Body(position, Feet(), forward, false, inside, 1f);
                embeddedTime = fit == Fit.Blocked && freeLeft <= 0f ? embeddedTime + crushInterval : 0f;
                if (embeddedTime > 1f) Unstick();
                for (int i = 0; i < inside.Count; i++) damaged += Crush(inside[i], amount, ref contact);
                if (hoverHeight < 0.05f)
                {
                    for (int i = 0; i < supports.Count; i++) damaged += Crush(supports[i], amount * 0.35f, ref contact);
                }
            }
            struckPieces.Clear();
            if (!isAirborne) CrushVehicles(transform.position + Vector3.up * 1.5f, new Vector3(footHalf.x, 2f, footHalf.y), amount);
            if (damaged == 0 || now < nextCrushFx) return;
            nextCrushFx = now + 0.55f;
            PlaySharedFx(BossSharedFx.Dust, contact, Mathf.Max(1.2f, radius * 0.3f));
            PlaySound(SfxId.HammerHit, contact, 0.85f, Random.Range(0.45f, 0.6f));
        }

        void Unstick()
        {
            embeddedTime = 0f;
            Vector3 position = transform.position;
            if (!TryStandSpot(position, arena, 16f, false, false, forward, out Vector3 spot) && !TryStandSpot(position, arena, 16f, false, true, forward, out spot)) return;
            freeSpot = spot + Vector3.up * hoverHeight;
            freeLeft = 2.5f;
            fallSpeed = 0f;
            settleTimer = 0f;
            blockedTime = 0f;
        }

        void SlideFree(float dt)
        {
            if (freeLeft <= 0f) return;
            freeLeft -= dt;
            if (isAirborne || keeled)
            {
                freeLeft = 0f;
                return;
            }
            Vector3 here = transform.position;
            var goal = new Vector3(freeSpot.x, here.y, freeSpot.z);
            Vector3 next = Vector3.MoveTowards(here, goal, Mathf.Max(moveSpeed * 1.3f, 7f) * dt);
            bool there = (goal - next).sqrMagnitude < 0.0001f;
            next.y = there ? freeSpot.y : Mathf.Max(GroundHeight(next) + hoverHeight, Mathf.MoveTowards(here.y, freeSpot.y, 6f * dt));
            transform.position = next;
            movedFrame = Time.frameCount;
            if (there) freeLeft = 0f;
        }

        int Crush(StructurePiece piece, float amount, ref Vector3 contact)
        {
            if (piece == null || !piece.isAlive || struckPieces.Contains(piece)) return 0;
            struckPieces.Add(piece);
            Vector3 point = piece.center;
            Vector3 push = point - transform.position;
            push.y = 0f;
            DamageInfo info = new DamageInfo(amount, point, push.sqrMagnitude > 0.0001f ? push.normalized : forward, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, NetworkObjectId, 0);
            if (!DamageSystem.Apply(piece, info)) return 0;
            contact = point;
            return 1;
        }

        bool Ram(List<StructurePiece> targets, float damage, Vector3 direction)
        {
            bool broke = false;
            Vector3 contact = Vector3.zero;
            struckPieces.Clear();
            for (int i = 0; i < targets.Count; i++)
            {
                StructurePiece piece = targets[i];
                if (piece == null || !piece.isAlive || rammed.Contains(piece)) continue;
                rammed.Add(piece);
                Crush(piece, damage * damageScale, ref contact);
                if (!piece.isAlive) broke = true;
            }
            struckPieces.Clear();
            if (contact != Vector3.zero)
            {
                PlaySharedFx(BossSharedFx.Dust, contact, Mathf.Max(1.5f, radius * 0.4f));
                ShakePlayers(contact, 35f, 0.3f);
            }
            if (broke) DamageSystem.SyncPhysics();
            return broke;
        }

        public void ImpactWorld(Vector3 point, float area, float strength)
        {
            if (!IsServer || !IsSpawned || strength <= 0f || !BossWorld.ready) return;
            float damage = slamDamage * strength * damageScale;
            float top = Mathf.Max(3f, bodyTop);
            var center = new Vector3(point.x, point.y + top * 0.5f - 0.6f, point.z);
            var half = new Vector3(area, top * 0.5f + 0.6f, area);
            int count = Physics.OverlapBoxNonAlloc(center, half, bodyHits, Yaw(forward), Layers.structureMask, QueryTriggerInteraction.Ignore);
            Vector3 contact = Vector3.zero;
            struckPieces.Clear();
            for (int i = 0; i < count; i++)
            {
                if (BossWorld.Classify(bodyHits[i]) != BossSurface.Structure || !DamageSystem.Exposed(point + Vector3.up * 1.2f, BossWorld.PieceOf(bodyHits[i]))) bodyHits[i] = null;
            }
            for (int i = 0; i < count; i++)
            {
                if (bodyHits[i] != null) Crush(BossWorld.PieceOf(bodyHits[i]), damage, ref contact);
            }
            struckPieces.Clear();
            CrushVehicles(center, half, damage);
            if (Game.resources != null) Game.resources.ServerFellRadius(point, area * 1.35f, 24);
        }

        public void FellAlong(Vector3 from, Vector3 to, float width)
        {
            if (!IsServer || Game.resources == null) return;
            float length = PlanarDistance(from, to);
            int steps = Mathf.Max(1, Mathf.CeilToInt(length / Mathf.Max(1f, width)));
            for (int i = 0; i <= steps; i++) Game.resources.ServerFellRadius(Vector3.Lerp(from, to, i / (float)steps), width, 12);
        }

        void FellTick()
        {
            ResourceSystem resources = Game.resources;
            if (resources == null) return;
            float feet = Feet();
            float bottom = feet + 0.15f;
            float top = feet + Mathf.Max(clearance + 2.5f, bodyTop * 0.6f);
            Vector3 position = transform.position;
            MeasureFootprint();
            Quaternion yaw = Yaw(forward);
            Vector3 middle = FootPoint(position, yaw, 0f, 0f);
            var center = new Vector3(middle.x, (bottom + top) * 0.5f, middle.z);
            var half = new Vector3(footHalf.x * 1.1f + 0.3f, (top - bottom) * 0.5f, footHalf.y * 1.1f + 0.3f);
            int count = Physics.OverlapBoxNonAlloc(center, half, bodyHits, yaw, Layers.worldMask, QueryTriggerInteraction.Ignore);
            Vector3 drift = new Vector3(velocity.x, 0f, velocity.z);
            drift = drift.sqrMagnitude > 0.25f ? drift.normalized * 0.6f : Vector3.zero;
            for (int i = 0; i < count; i++)
            {
                if (BossWorld.Classify(bodyHits[i]) != BossSurface.Tree) continue;
                ResourceNode node = BossWorld.NodeOf(bodyHits[i]);
                if (node == null || node.isDepleted) continue;
                Vector3 away = node.transform.position - position;
                away.y = 0f;
                away = away.sqrMagnitude > 0.01f ? away.normalized : forward;
                resources.ServerFell(node.nodeId, away + drift);
            }
        }

        public Vector3 BurrowStep(Vector3 from, Vector3 to)
        {
            if (ZoneBlocked(from, to)) return new Vector3(from.x, to.y, from.z);
            return to;
        }
    }
}
