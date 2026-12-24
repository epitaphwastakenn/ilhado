using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class FireView : MonoBehaviour
    {
        struct Glow
        {
            public int id;
            public Vector3 position;
            public float strength;
            public float range;
            public float weight;
        }

        struct Hearth
        {
            public Vector3 position;
            public float radius;
            public float begin;
            public float seconds;
        }

        sealed class Lamp
        {
            public Light light;
            public LampShade shade;
            public int id = int.MinValue;
            public Vector3 position;
            public float strength;
            public float goal;
            public float range;
        }

        public ParticleSystem tall;
        public ParticleSystem wide;
        public ParticleSystem smoke;
        public ParticleSystem embers;
        public ParticleSystem ash;
        public ParticleSystem haze;
        public Light[] lights = new Light[0];
        public AudioSource[] voices = new AudioSource[0];
        public float flameReach = 130f;
        public float smokeReach = 420f;
        public float hazeReach = 34f;
        public float leanest = 0.45f;
        public Color lightColor = new Color(1f, 0.56f, 0.22f, 1f);

        const double stockBudget = 0.001;

        static readonly Color airborne = new Color(1f, 1f, 0f, 1f);

        readonly List<Glow> glows = new List<Glow>(64);
        readonly List<Hearth> hearths = new List<Hearth>(8);
        readonly Dictionary<int, ResourceNode> shown = new Dictionary<int, ResourceNode>();
        readonly HashSet<int> listed = new HashSet<int>();
        readonly List<int> dropped = new List<int>();
        Lamp[] lamps = new Lamp[0];
        FireSystem system;
        Vector3 eye;
        Vector3 wind;
        float lampTimer;
        float ease = 1f;
        bool stocked;

        public int flameCount => tall != null && wide != null ? tall.particleCount + wide.particleCount : 0;
        public int smokeCount => smoke != null ? smoke.particleCount : 0;
        public int litLamps
        {
            get
            {
                int count = 0;
                for (int i = 0; i < lamps.Length; i++)
                {
                    if (lamps[i].light.enabled) count++;
                }
                return count;
            }
        }

        public static FireView current { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => current = null;

        public void Begin(FireSystem owner)
        {
            Unbind();
            current = this;
            system = owner;
            lamps = new Lamp[lights.Length];
            for (int i = 0; i < lights.Length; i++)
            {
                lamps[i] = new Lamp { light = lights[i], shade = LampShade.Of(lights[i]) };
                lamps[i].shade.wild = true;
                lights[i].enabled = false;
            }
            shown.Clear();
            BeginGround();
            BeginVoices();
            system.grounds.OnListChanged += OnGrounds;
            groundsDirty = true;
            StartCoroutine(Warm());
            StartCoroutine(Stock());
        }

        IEnumerator Stock()
        {
            if (stocked) yield break;
            stocked = true;
            while (!Game.worldReady || Game.localPlayer == null) yield return null;
            yield return null;
            var shelf = new List<GameObject>(200);
            ListStock(shelf);
            var held = new List<GameObject>(24);
            double begun = Time.realtimeSinceStartupAsDouble;
            for (int i = 0; i < shelf.Count; i++)
            {
                if (i > 0 && shelf[i] != shelf[i - 1]) Shelve(held);
                GameObject spare = Pools.Spawn(shelf[i], transform.position, Quaternion.identity);
                spare.SetActive(false);
                spare.GetComponent<PoolMember>().generation++;
                held.Add(spare);
                if (Time.realtimeSinceStartupAsDouble - begun < stockBudget) continue;
                yield return null;
                begun = Time.realtimeSinceStartupAsDouble;
            }
            Shelve(held);
        }

        static void Shelve(List<GameObject> held)
        {
            for (int i = 0; i < held.Count; i++) Pools.Despawn(held[i]);
            held.Clear();
        }

        static void Want(List<GameObject> shelf, GameObject prefab, int amount)
        {
            if (prefab == null) return;
            for (int i = 0; i < amount; i++) shelf.Add(prefab);
        }

        static void ListStock(List<GameObject> shelf)
        {
            CombatLibrary shots = CombatLibrary.instance;
            if (shots != null)
            {
                Want(shelf, shots.tracer != null ? shots.tracer.gameObject : null, 24);
                Want(shelf, shots.muzzleFlashView, 2);
                Want(shelf, shots.muzzleFlashWorld, 6);
                Want(shelf, shots.shellEject, 4);
                Want(shelf, shots.impactDirt, 5);
                Want(shelf, shots.impactWood, 3);
                Want(shelf, shots.impactMetal, 3);
                Want(shelf, shots.impactFlesh, 4);
                Want(shelf, shots.sparks, 4);
                Want(shelf, shots.splash, 2);
            }
            ShotFxLibrary marks = ShotFxLibrary.instance;
            if (marks != null)
            {
                Want(shelf, marks.impactStone, 4);
                Want(shelf, marks.impactSand, 3);
                Want(shelf, marks.impactSnow, 3);
                Want(shelf, marks.impactCreature, 6);
                Want(shelf, marks.flashWorldShotgun, 3);
                Want(shelf, marks.flashWorldBrake, 3);
                Want(shelf, marks.shellWorld, 8);
                Want(shelf, marks.shellWorldHull, 3);
                Want(shelf, marks.bulletHole, 16);
            }
            FireLibrary blasts = FireLibrary.instance;
            if (blasts != null)
            {
                Want(shelf, blasts.blastSmall, 2);
                Want(shelf, blasts.blastLarge, 2);
                Want(shelf, blasts.scorch, 4);
            }
            BossFx boss = BossFx.instance;
            if (boss == null) return;
            Want(shelf, boss.telegraphCircle, 8);
            Want(shelf, boss.telegraphLine, 4);
            Want(shelf, boss.telegraphCone, 2);
            Want(shelf, boss.hazard, 4);
            Want(shelf, boss.shockwave, 3);
            Want(shelf, boss.orb, 8);
            Want(shelf, boss.orbPop, 4);
            Want(shelf, boss.hit, 4);
            Want(shelf, boss.dust, 4);
        }

        void Unbind()
        {
            if (system == null) return;
            system.grounds.OnListChanged -= OnGrounds;
            system = null;
        }

        void OnDestroy()
        {
            Unbind();
            EndGround();
            if (close != null) Destroy(close.gameObject);
            if (current == this) current = null;
        }

        void Update()
        {
            if (system == null || !system.IsSpawned || !Game.worldReady) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            float now = system.clock;
            wind = FireWind.At(now);
            eye = EyePosition();
            float frame = Time.smoothDeltaTime;
            float fullest = GraphicsOptions.effectScale;
            ease = Mathf.Clamp(Mathf.MoveTowards(ease, frame > 0.022f ? 0.45f : frame < 0.0165f ? 1f : ease, dt * 0.35f), leanest * fullest, fullest);
            glows.Clear();
            UpdateGround(now);
            EmitGrounds(now, dt);
            EmitTrees(now, dt);
            EmitBodies(now, dt);
            UpdateSelf(dt);
            EmitHearths(dt);
            UpdateLamps(dt);
            UpdateVoices(dt);
        }

        void LateUpdate()
        {
            FireWind.Upload();
            FxLights.Upload();
        }

        static Vector3 EyePosition()
        {
            PlayerAgent player = Game.localPlayer;
            if (player != null && player.cameraRig != null && player.cameraRig.worldCamera != null) return player.cameraRig.worldCamera.transform.position;
            return player != null ? player.transform.position : Vector3.zero;
        }

        static int Count(float expected)
        {
            int whole = Mathf.FloorToInt(expected);
            return Random.value < expected - whole ? whole + 1 : whole;
        }

        float Detail(float distance, float reach) => distance > reach ? 0f : (Mathf.Clamp01(1.15f - distance / (reach * 0.75f)) * 0.8f + 0.2f) * ease;

        void Flame(Vector3 position, float width, float life, bool low, float push, bool rooted = false, Vector3 drift = default)
        {
            var emit = new ParticleSystem.EmitParams { position = position, startLifetime = life, applyShapeToPosition = false };
            emit.velocity = new Vector3(wind.x * 0.18f, push, wind.z * 0.18f) + drift;
            emit.startSize3D = low ? new Vector3(width * 1.9f, width * 0.95f, width) : new Vector3(width, width * 2f, width);
            emit.startColor = rooted ? Color.white : airborne;
            (low ? wide : tall).Emit(emit, 1);
        }

        void Smoke(Vector3 position, float size, float life, float rise, float shade, float cover)
        {
            var emit = new ParticleSystem.EmitParams { position = position, startLifetime = life, startSize = size, applyShapeToPosition = false };
            emit.velocity = new Vector3(wind.x * Random.Range(0.5f, 0.95f), rise, wind.z * Random.Range(0.5f, 0.95f));
            emit.rotation = Random.Range(0f, 360f);
            emit.startColor = new Color(shade, shade * 0.97f, shade * 0.94f, cover);
            smoke.Emit(emit, 1);
        }

        void Haze(Vector3 position, float size)
        {
            var emit = new ParticleSystem.EmitParams { position = position, startLifetime = Random.Range(1.1f, 1.7f), startSize = size, applyShapeToPosition = false };
            emit.velocity = new Vector3(wind.x * 0.3f, Random.Range(0.6f, 1.2f), wind.z * 0.3f);
            haze.Emit(emit, 1);
        }

        void Ember(Vector3 position, float rise)
        {
            var emit = new ParticleSystem.EmitParams { position = position, startLifetime = Random.Range(1.2f, 3.6f), startSize = Random.Range(0.04f, 0.1f), applyShapeToPosition = false };
            emit.velocity = new Vector3(wind.x * Random.Range(0.4f, 1.2f), rise, wind.z * Random.Range(0.4f, 1.2f)) + Random.insideUnitSphere * 0.7f;
            embers.Emit(emit, 1);
        }

        void EmitGrounds(float now, float dt)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < system.grounds.Count; i++)
            {
                GroundBurn burn = system.grounds[i];
                float flames = BurnTiming.Flames(burn.kind);
                float age = now - burn.time;
                if (age < 0f || age > flames + 22f || burn.kind == BurnKind.Melt) continue;
                float dx = burn.x - eye.x;
                float dz = burn.z - eye.z;
                float distance = Mathf.Sqrt(dx * dx + dz * dz);
                if (distance > smokeReach) continue;
                float height = terrain.SurfaceHeight(burn.x, burn.z);
                if (age > flames)
                {
                    Smoulder(new Vector3(burn.x, height, burn.z), burn.radius, 1f - (age - flames) / 22f, distance, dt);
                    continue;
                }
                float strength = Mathf.Min(Mathf.Clamp01(age / 0.7f), Mathf.Clamp01((flames - age) / 3f));
                float radius = burn.radius * BurnTiming.Growth(burn.kind, age);
                EmitGroundFire(new Vector3(burn.x, height, burn.z), radius, strength, distance, age / flames, dt);
                glows.Add(new Glow { id = Mathf.RoundToInt(burn.x * 8f) * 4099 + Mathf.RoundToInt(burn.z * 8f), position = new Vector3(burn.x, height + 0.9f, burn.z), strength = 3.2f * strength * Mathf.Clamp(burn.radius, 0.6f, 2.2f), range = 7f + burn.radius * 2.2f });
            }
        }

        public void Blaze(Vector3 position, float radius, float seconds)
        {
            if (hearths.Count < 24) hearths.Add(new Hearth { position = position, radius = radius, begin = Time.time, seconds = seconds });
        }

        void EmitHearths(float dt)
        {
            for (int i = hearths.Count - 1; i >= 0; i--)
            {
                Hearth hearth = hearths[i];
                float age = Time.time - hearth.begin;
                if (age > hearth.seconds)
                {
                    hearths.RemoveAt(i);
                    continue;
                }
                float strength = Mathf.Min(Mathf.Clamp01(age / 0.4f), Mathf.Clamp01((hearth.seconds - age) / 1.2f));
                EmitGroundFire(hearth.position, hearth.radius, strength, Vector3.Distance(eye, hearth.position), 0.3f, dt);
                glows.Add(new Glow { id = 1700000000 + Mathf.RoundToInt(hearth.position.x * 8f) * 4099 + Mathf.RoundToInt(hearth.position.z * 8f), position = hearth.position + Vector3.up, strength = 4f * strength * Mathf.Clamp(hearth.radius, 0.6f, 2.4f), range = 8f + hearth.radius * 2.2f });
            }
        }

        void EmitGroundFire(Vector3 center, float radius, float strength, float distance, float progress, float dt)
        {
            TerrainGenerator terrain = Game.terrain;
            float detail = Detail(distance, flameReach);
            if (detail > 0f)
            {
                float grow = 1f + (1f - detail) * 0.8f;
                int flames = Count((3.2f + radius * 4.6f) * strength * detail * dt);
                for (int k = 0; k < flames; k++)
                {
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float share = Mathf.Lerp(Mathf.Sqrt(Random.value), Random.Range(0.72f, 1f), Mathf.Clamp01(progress * 2.2f));
                    float x = center.x + Mathf.Cos(angle) * radius * share;
                    float z = center.z + Mathf.Sin(angle) * radius * share;
                    float y = terrain.SurfaceHeight(x, z);
                    if (Mathf.Abs(y - center.y) > 2.5f) continue;
                    bool low = Random.value < 0.55f;
                    float width = (low ? Random.Range(0.95f, 1.65f) : Random.Range(0.7f, 1.3f)) * (0.5f + strength * 0.5f) * (0.75f + radius * 0.2f) * grow;
                    Flame(new Vector3(x, y - 0.06f, z), width, Random.Range(0.8f, 1.5f), low, Random.Range(0.05f, 0.35f), true);
                }
                if (distance < hazeReach && Count(0.5f * strength * dt) > 0) Haze(center + Vector3.up * (1.4f + radius * 0.3f), 1.6f + radius);
                int sparks = Count(1.5f * strength * detail * dt);
                for (int k = 0; k < sparks; k++) Ember(center + Random.insideUnitSphere * radius * 0.7f + Vector3.up * 0.5f, Random.Range(0.8f, 2.2f));
            }
            int puffs = Count(0.62f * strength * ease * Mathf.Lerp(1f, 0.5f, distance / smokeReach) * dt);
            for (int k = 0; k < puffs; k++) Smoke(center + new Vector3(Random.Range(-0.5f, 0.5f) * radius, 1.7f, Random.Range(-0.5f, 0.5f) * radius), Random.Range(3f, 5.2f), Random.Range(4.5f, 7.5f), Random.Range(1.1f, 1.9f), Random.Range(0.24f, 0.38f), 0.46f);
        }

        void Smoulder(Vector3 center, float radius, float strength, float distance, float dt)
        {
            if (strength <= 0f || distance > flameReach) return;
            int puffs = Count(0.2f * strength * dt * radius);
            float body = Mathf.Clamp(radius * 0.6f, 1.1f, 2.8f);
            for (int k = 0; k < puffs; k++) Smoke(center + new Vector3(Random.Range(-0.6f, 0.6f) * radius, 0.3f + body * 0.4f, Random.Range(-0.6f, 0.6f) * radius), body * Random.Range(0.75f, 1.35f), Random.Range(3f, 5f) + body, Random.Range(0.4f, 0.9f) + body * 0.3f, Random.Range(0.36f, 0.52f), 0.34f + body * 0.07f);
            int sparks = Count(0.3f * strength * dt * radius);
            for (int k = 0; k < sparks; k++) Ember(center + Random.insideUnitSphere * radius * 0.6f + Vector3.up * 0.15f, Random.Range(0.3f, 0.9f));
        }

        static float BurnOf(float progress) => Mathf.Clamp01((progress - 0.08f) / 0.84f);

        void EmitTrees(float now, float dt)
        {
            listed.Clear();
            for (int i = 0; i < system.trees.Count; i++)
            {
                TreeBurn burn = system.trees[i];
                if (!system.plants.TryGet(burn.nodeId, out BurnPlant plant) || plant.node == null) continue;
                listed.Add(burn.nodeId);
                shown[burn.nodeId] = plant.node;
                float seconds = FireSystem.BurnSeconds(plant.node);
                float age = now - burn.time;
                float progress = age / seconds;
                plant.node.ShowBurn(BurnOf(progress));
                if (progress < 0f || age > seconds + 26f || (plant.node.isDepleted && plant.node.kind != ResourceKind.Berry)) continue;
                float distance = Vector3.Distance(eye, plant.position + Vector3.up * (plant.height * 0.5f));
                if (distance > smokeReach) continue;
                if (progress > 1f)
                {
                    SmokeTrunk(plant, 1f - (age - seconds) / 26f, distance, dt);
                    continue;
                }
                float strength = Mathf.Min(Mathf.Clamp01(age / 1.8f), Mathf.Clamp01((seconds - age) / (seconds * 0.24f)));
                EmitTreeFire(plant, progress, strength, distance, dt);
                Vector3 facing = eye - plant.position;
                facing.y = 0f;
                Vector3 lamp = plant.position + Vector3.up * Mathf.Min(plant.height * 0.4f, 3.4f) + facing.normalized * Mathf.Min(1.2f + plant.crown * 0.35f, 2.8f);
                glows.Add(new Glow { id = 1000000000 + burn.nodeId, position = lamp, strength = (7f + plant.crown * 2.4f) * strength, range = 14f + plant.crown * 2.8f });
            }
            dropped.Clear();
            foreach (KeyValuePair<int, ResourceNode> pair in shown)
            {
                if (!listed.Contains(pair.Key)) dropped.Add(pair.Key);
            }
            for (int i = 0; i < dropped.Count; i++)
            {
                if (shown[dropped[i]] != null) shown[dropped[i]].ClearBurn(true);
                shown.Remove(dropped[i]);
            }
        }

        static float Share(BurnPlant plant, PlantSkin skin, float level)
        {
            if (skin == null) return level;
            Vector3[] points = skin.points;
            float height = plant.position.y + plant.height * level;
            int low = 0;
            int high = points.Length;
            while (low < high)
            {
                int middle = (low + high) / 2;
                if (plant.place.MultiplyPoint3x4(points[middle]).y < height) low = middle + 1;
                else high = middle;
            }
            return low / (float)points.Length;
        }

        static Vector3 Spot(BurnPlant plant, PlantSkin skin, float low, float high) => Spot(plant, skin, low, high, out Vector3 _);

        static Vector3 Spot(BurnPlant plant, PlantSkin skin, float low, float high, out Vector3 outward)
        {
            outward = Vector3.up;
            if (skin == null) return plant.position + Random.insideUnitSphere * plant.crown * 0.6f + Vector3.up * (plant.height * Random.Range(low, high));
            int count = skin.points.Length;
            int from = Mathf.Clamp(Mathf.FloorToInt(low * count), 0, count - 1);
            int to = Mathf.Clamp(Mathf.CeilToInt(high * count), from + 1, count);
            int index = Random.Range(from, to);
            outward = plant.place.MultiplyVector(skin.normals[index]).normalized;
            return plant.place.MultiplyPoint3x4(skin.points[index]);
        }

        void EmitTreeFire(BurnPlant plant, float progress, float strength, float distance, float dt)
        {
            bool bush = plant.node.kind == ResourceKind.Berry;
            float detail = Detail(distance, flameReach * 1.4f);
            float climb = bush ? 1f : Mathf.Clamp01(progress / 0.26f);
            float crownShare = bush ? 1f : Mathf.Clamp01((progress - 0.05f) / 0.15f);
            float body = Mathf.Clamp(plant.crown, 0.8f, 5.5f);
            float big = Mathf.InverseLerp(0.8f, 5f, body);
            float line = bush ? 0f : Mathf.Clamp01((BurnOf(progress) * 1.92f - 0.8f) / 0.9f);
            float low = bush ? 0.12f : Mathf.Clamp(Share(plant, plant.skin, line - 0.05f), 0.1f, 0.9f);
            float high = Mathf.Max(low + 0.08f, Mathf.Lerp(0.3f, 1f, climb));
            float leafless = bush ? 0f : Mathf.InverseLerp(0.8f, 0.98f, line);
            float bare = plant.bones != null ? Share(plant, plant.bones, line) : 0f;
            if (detail > 0f)
            {
                float grow = 1f + (1f - detail) * 0.8f;
                int flames = Count((bush ? 9f : 12f + body * 11f) * strength * detail * dt);
                for (int k = 0; k < flames; k++)
                {
                    bool crown = Random.value < crownShare * Mathf.Lerp(0.82f, 0f, leafless);
                    bool branch = !crown && bare > 0.05f;
                    float top = crown && !bush && Random.value < 0.5f ? Mathf.Min(high, low + 0.25f) : high;
                    Vector3 outward;
                    Vector3 spot = crown ? Spot(plant, plant.skin, low, top, out outward) : branch ? Spot(plant, plant.bones, 0f, bare, out outward) : Spot(plant, plant.skin, 0f, bush ? 0.5f : 0.16f, out outward);
                    if (crown && Vector3.Dot(outward, eye - spot) < 0f) spot = Spot(plant, plant.skin, low, top, out outward);
                    float width = crown ? Mathf.Lerp(1f, 3f, big) * (Random.value < 0.35f ? Random.Range(0.4f, 0.65f) : Random.Range(0.75f, 1.25f)) : Mathf.Lerp(0.55f, branch ? 1f : 1.25f, big) * Random.Range(0.65f, 1.2f);
                    spot += outward * (0.1f + width * 0.16f) + (eye - spot).normalized * Mathf.Min(0.9f, width * 0.3f);
                    Flame(spot - Vector3.up * (width * 0.3f), width * (0.55f + 0.45f * strength) * grow, Random.Range(0.75f, 1.4f), crown && Random.value < 0.12f, Random.Range(0.3f, 1.3f));
                }
                if (distance < hazeReach && Count(1.1f * strength * dt) > 0) Haze(Spot(plant, plant.skin, 0.3f, 1f) + Vector3.up * (1f + big * 2f), 2f + big * 3f);
                int sparks = Count((5f + body * 2.2f) * strength * detail * dt);
                for (int k = 0; k < sparks; k++) Ember(Random.value < bare ? Spot(plant, plant.bones, 0.1f, 1f) : Spot(plant, plant.skin, low, 1f), Random.Range(1.2f, 3.8f));
                int leaves = bush ? 0 : Count(2.6f * crownShare * (1f - leafless) * strength * detail * body * dt);
                for (int k = 0; k < leaves; k++) Falling(Spot(plant, plant.skin, low, high));
            }
            float size = bush ? 2.4f : Mathf.Lerp(3f, 7.2f, big);
            int puffs = Count((bush ? 1.1f : 2.6f + big * 1.6f) * strength * ease * Mathf.Lerp(1f, 0.6f, distance / smokeReach) * dt);
            for (int k = 0; k < puffs; k++)
            {
                Vector3 spot = Spot(plant, plant.skin, bush ? 0.4f : Mathf.Max(low, Mathf.Lerp(0.05f, 0.45f, crownShare)), 1f);
                spot = Vector3.Lerp(spot, new Vector3(plant.position.x, spot.y, plant.position.z), 0.4f) + Vector3.up * (size * 0.3f);
                Smoke(spot, size * Random.Range(0.8f, 1.3f), Random.Range(6f, 10f), Random.Range(2f, 3.1f), Random.Range(0.13f, 0.24f), 0.66f);
            }
        }

        void Falling(Vector3 position)
        {
            var emit = new ParticleSystem.EmitParams { position = position, startLifetime = Random.Range(1.6f, 3.4f), startSize = Random.Range(0.07f, 0.15f), applyShapeToPosition = false };
            emit.velocity = new Vector3(wind.x * Random.Range(0.3f, 0.9f), Random.Range(-0.6f, 0.4f), wind.z * Random.Range(0.3f, 0.9f)) + Random.insideUnitSphere * 0.5f;
            ash.Emit(emit, 1);
        }

        void SmokeTrunk(BurnPlant plant, float strength, float distance, float dt)
        {
            if (strength <= 0f || distance > flameReach * 1.4f || plant.node.kind == ResourceKind.Berry) return;
            int puffs = Count(0.7f * strength * dt);
            for (int k = 0; k < puffs; k++) Smoke(plant.position + Vector3.up * (plant.height * Random.Range(0.25f, 0.85f)), Random.Range(1.2f, 2.2f), Random.Range(3.5f, 6f), Random.Range(0.6f, 1.3f), Random.Range(0.38f, 0.52f), 0.4f);
            int sparks = Count(1.8f * strength * dt);
            for (int k = 0; k < sparks; k++) Ember(Spot(plant, plant.bones ?? plant.skin, 0f, 1f), Random.Range(0.1f, 0.8f));
            if (strength < 0.35f || distance > flameReach) return;
            int licks = Count(2.2f * (strength - 0.35f) * dt * Mathf.Clamp(plant.crown, 1f, 4f));
            for (int k = 0; k < licks; k++) Flame(Spot(plant, plant.bones ?? plant.skin, 0f, 0.9f), Random.Range(0.3f, 0.6f), Random.Range(0.5f, 1f), false, Random.Range(0.1f, 0.4f));
        }

        void UpdateLamps(float dt)
        {
            lampTimer -= dt;
            if (lampTimer <= 0f)
            {
                lampTimer = 0.18f;
                AssignLamps();
            }
            float time = Time.time;
            for (int i = 0; i < lamps.Length; i++)
            {
                Lamp lamp = lamps[i];
                lamp.strength = Mathf.MoveTowards(lamp.strength, lamp.goal, dt * (3f + Mathf.Max(lamp.goal, lamp.strength) * 3.2f));
                bool on = lamp.strength > 0.05f;
                if (lamp.light.enabled != on) lamp.light.enabled = on;
                if (!on)
                {
                    if (lamp.goal <= 0f) lamp.id = int.MinValue;
                    continue;
                }
                float flicker = 0.74f + 0.3f * Mathf.PerlinNoise(time * 5.3f, i * 7.7f) + 0.2f * Mathf.PerlinNoise(time * 13.7f, i * 3.1f + 40f);
                Vector3 sway = new Vector3(Mathf.PerlinNoise(time * 3.1f, i * 5.3f) - 0.5f, Mathf.PerlinNoise(time * 2.7f, i * 9.1f + 11f) - 0.5f, Mathf.PerlinNoise(time * 3.7f, i * 2.3f + 23f) - 0.5f) * 0.7f;
                lamp.light.transform.position = lamp.position + sway;
                lamp.shade.Shine(lamp.strength * flicker, lamp.range);
                FxLights.Submit(lamp.position + sway, lamp.range * 1.5f, lightColor, lamp.strength * flicker * 2f);
            }
        }

        void AssignLamps()
        {
            for (int i = 0; i < glows.Count; i++)
            {
                Glow glow = glows[i];
                float distance = Vector3.Distance(glow.position, eye);
                glow.weight = glow.strength * glow.range / (10f + distance * distance * 0.25f);
                for (int k = 0; k < lamps.Length; k++)
                {
                    if (lamps[k].id == glow.id) glow.weight *= 1.6f;
                }
                glows[i] = glow;
            }
            glows.Sort((a, b) => b.weight.CompareTo(a.weight));
            int chosen = 0;
            for (int i = 0; i < glows.Count && chosen < lamps.Length; i++)
            {
                bool crowded = false;
                for (int k = 0; k < chosen && !crowded; k++)
                {
                    if ((glows[k].position - glows[i].position).sqrMagnitude >= 16f) continue;
                    Glow merged = glows[k];
                    merged.strength = Mathf.Min(26f, merged.strength + glows[i].strength * 0.28f);
                    glows[k] = merged;
                    crowded = true;
                }
                if (crowded) continue;
                (glows[chosen], glows[i]) = (glows[i], glows[chosen]);
                chosen++;
            }
            for (int k = 0; k < lamps.Length; k++)
            {
                bool kept = false;
                for (int i = 0; i < chosen && !kept; i++) kept = lamps[k].id == glows[i].id;
                if (!kept) lamps[k].goal = 0f;
            }
            for (int i = 0; i < chosen; i++) Give(glows[i]);
        }

        void Give(Glow glow)
        {
            Lamp free = null;
            for (int k = 0; k < lamps.Length; k++)
            {
                if (lamps[k].id == glow.id)
                {
                    free = lamps[k];
                    break;
                }
                if (free == null && lamps[k].id == int.MinValue) free = lamps[k];
            }
            if (free == null) return;
            if (free.id != glow.id) free.position = glow.position;
            free.id = glow.id;
            free.position = Vector3.Lerp(free.position, glow.position, 0.4f);
            free.goal = glow.strength;
            free.range = glow.range;
        }
    }
}
