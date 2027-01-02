using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class FireSystem : NetworkBehaviour
    {
        sealed class Outbreak
        {
            public ulong attacker;
            public Vector3 origin;
            public float started;
            public int trees;
            public int grounds;
            public bool wild;
        }

        sealed class GroundState
        {
            public Outbreak outbreak;
            public int generation;
            public float nextSpread;
            public int attempts;
        }

        sealed class TreeState
        {
            public Outbreak outbreak;
            public BurnPlant plant;
            public int generation;
            public float seconds;
            public float gone;
            public float nextSpread;
            public bool dropped;
        }

        public const float treeGoneMin = 420f;
        public const float treeGoneMax = 640f;
        public const float bushGone = 210f;

        public int maxGrounds = 480;
        public int maxFlamingGrounds = 110;
        public int maxTrees = 150;
        public int maxBurningTrees = 24;
        public int outbreakGrounds = 70;
        public int outbreakTrees = 15;
        public int maxGeneration = 9;
        public float groundChance = 0.6f;
        public float treeChance = 0.34f;
        public float generationLoss = 0.86f;

        [NonSerialized] public NetworkList<GroundBurn> grounds = new NetworkList<GroundBurn>();
        [NonSerialized] public NetworkList<TreeBurn> trees = new NetworkList<TreeBurn>();
        [NonSerialized] public NetworkList<BodyBurn> bodies = new NetworkList<BodyBurn>();

        readonly List<GroundState> groundStates = new List<GroundState>();
        readonly List<TreeState> treeStates = new List<TreeState>();
        readonly List<BurnPlant> nearPlants = new List<BurnPlant>();
        readonly FireNodes nodes = new FireNodes();
        FireView view;
        bool ready;
        float spreadTimer;
        float cleanTimer;

        public static FireSystem instance { get; private set; }

        public FireNodes plants => nodes;
        public bool isReady => ready;
        public float clock => IsSpawned && NetworkManager != null ? (float)NetworkManager.ServerTime.Time : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            GameEvents.worldReady += OnWorldReady;
            if (IsServer)
            {
                Fire.igniteArea = ServerIgniteArea;
                Fire.igniteTarget = ServerIgniteTarget;
            }
            if (Game.worldReady) OnWorldReady();
        }

        public override void OnNetworkDespawn()
        {
            GameEvents.worldReady -= OnWorldReady;
            if (instance == this)
            {
                instance = null;
                Fire.igniteArea = null;
                Fire.igniteTarget = null;
            }
            ready = false;
            groundStates.Clear();
            treeStates.Clear();
            bodyStates.Clear();
            if (view != null) Destroy(view.gameObject);
            view = null;
        }

        void OnWorldReady()
        {
            nodes.Build(Game.terrain);
            ready = true;
            if (IsServer)
            {
                groundStates.Clear();
                treeStates.Clear();
                bodyStates.Clear();
                if (grounds.Count > 0) grounds.Clear();
                if (trees.Count > 0) trees.Clear();
                if (bodies.Count > 0) bodies.Clear();
            }
            if (!CombatLibrary.canRender) return;
            FireLibrary library = FireLibrary.instance;
            if (library == null || library.emitters == null) return;
            if (view == null) view = Instantiate(library.emitters).GetComponent<FireView>();
            if (view != null) view.Begin(this);
        }

        void Update()
        {
            if (!IsSpawned || !IsServer || !ready) return;
            float dt = Time.deltaTime;
            TickBodies(dt);
            spreadTimer -= dt;
            if (spreadTimer <= 0f)
            {
                spreadTimer = 0.2f;
                Spread(clock);
            }
            cleanTimer -= dt;
            if (cleanTimer > 0f) return;
            cleanTimer = 1.1f;
            Clean(clock);
        }

        public int FlamingGrounds(float now)
        {
            int count = 0;
            for (int i = 0; i < grounds.Count; i++)
            {
                GroundBurn burn = grounds[i];
                if (burn.flaming && now - burn.time < BurnTiming.Flames(burn.kind)) count++;
            }
            return count;
        }

        public int BurningTrees(float now)
        {
            int count = 0;
            for (int i = 0; i < treeStates.Count; i++)
            {
                if (now - trees[i].time < treeStates[i].seconds) count++;
            }
            return count;
        }

        Outbreak OutbreakFor(Vector3 position, ulong attacker, float now)
        {
            for (int i = groundStates.Count - 1; i >= 0 && i > groundStates.Count - 40; i--)
            {
                Outbreak known = groundStates[i].outbreak;
                if (known.attacker == attacker && now - known.started < 6f && (known.origin - position).sqrMagnitude < 100f) return known;
            }
            return new Outbreak { attacker = attacker, origin = position, started = now };
        }

        public void ServerIgniteArea(Vector3 position, float radius, ulong attacker)
        {
            if (!IsServer || !ready || float.IsNaN(position.x)) return;
            float now = clock;
            TerrainGenerator terrain = Game.terrain;
            Outbreak outbreak = OutbreakFor(position, attacker, now);
            float ground = terrain.SurfaceHeight(position.x, position.z);
            bool low = Mathf.Abs(position.y - ground) < 1.5f && ground > terrain.WaterLevelAt(position.x, position.z);
            bool small = radius < 1.3f;
            if (low && small && Random.value < 0.5f) TryGround(position, Random.Range(0.8f, 1.2f), 1, outbreak, now, false);
            if (low && !small)
            {
                TryGround(position, Mathf.Min(2.4f, radius * 0.7f), 0, outbreak, now, true);
                int ring = Mathf.Clamp(Mathf.RoundToInt(radius * 1.6f), 3, 9);
                float start = Random.Range(0f, 360f);
                for (int i = 0; i < ring; i++)
                {
                    Vector3 offset = Quaternion.Euler(0f, start + i * 360f / ring + Random.Range(-12f, 12f), 0f) * Vector3.forward * (radius * Random.Range(0.6f, 0.95f));
                    TryGround(position + offset, Random.Range(1.3f, 1.9f), 0, outbreak, now, true);
                }
            }
            nodes.Near(position, radius + 4f, nearPlants);
            for (int i = 0; i < nearPlants.Count; i++)
            {
                BurnPlant plant = nearPlants[i];
                float gap = Flat(plant.position - position) - Mathf.Min(plant.crown, 1.2f + plant.crown * 0.35f);
                if (gap > radius || position.y > plant.position.y + plant.height + 1f) continue;
                if (Random.value < (small ? 0.3f : 0.75f) * plant.appetite) TryTree(plant, 0, outbreak, now);
            }
            IgnitePieces(position, radius, attacker, small ? 0.25f : 0.6f);
        }

        static bool Sheltered(Vector3 position) => Game.pois != null && Game.pois.IsSafeZone(position);

        static float Flat(Vector3 offset) => Mathf.Sqrt(offset.x * offset.x + offset.z * offset.z);

        bool TryGround(Vector3 position, float radius, int generation, Outbreak outbreak, float now, bool forced)
        {
            if (outbreak.grounds >= outbreakGrounds || grounds.Count >= maxGrounds || Sheltered(position)) return false;
            TerrainGenerator terrain = Game.terrain;
            FuelKind fuel = terrain.FuelAt(position.x, position.z);
            if (fuel == FuelKind.None) return false;
            if (!forced && fuel != FuelKind.Grass) return false;
            int flaming = 0;
            for (int i = 0; i < grounds.Count; i++)
            {
                GroundBurn other = grounds[i];
                if (other.flaming && now - other.time < BurnTiming.Flames(other.kind)) flaming++;
                float dx = other.x - position.x;
                float dz = other.z - position.z;
                float gap = other.kind == BurnKind.Scorch || other.kind == BurnKind.Melt ? 0.4f : Mathf.Max(radius, other.radius) * 0.72f;
                if (dx * dx + dz * dz < gap * gap) return false;
            }
            if (flaming >= maxFlamingGrounds || !Exposed(terrain, position)) return false;
            BurnKind kind = fuel == FuelKind.Grass ? BurnKind.Grass : fuel == FuelKind.Snow ? BurnKind.Snow : BurnKind.Fuel;
            AddGround(position, radius, kind, now, new GroundState { outbreak = outbreak, generation = generation, nextSpread = now + Random.Range(1.5f, 2.8f) });
            outbreak.grounds++;
            return true;
        }

        void AddGround(Vector3 position, float radius, BurnKind kind, float now, GroundState state)
        {
            grounds.Add(new GroundBurn { x = position.x, z = position.z, time = now, size = GroundBurn.Size(radius), kind = kind });
            groundStates.Add(state);
        }

        static bool Exposed(TerrainGenerator terrain, Vector3 position)
        {
            float ground = terrain.SurfaceHeight(position.x, position.z);
            var top = new Vector3(position.x, ground + 1.1f, position.z);
            if (!Physics.Raycast(top, Vector3.down, out RaycastHit hit, 2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return true;
            return hit.point.y < ground + 0.16f;
        }

        bool TryTree(BurnPlant plant, int generation, Outbreak outbreak, float now)
        {
            if (plant.node == null || outbreak.trees >= outbreakTrees || trees.Count >= maxTrees || Sheltered(plant.position) || BurningTrees(now) >= maxBurningTrees) return false;
            int id = plant.node.nodeId;
            for (int i = 0; i < trees.Count; i++)
            {
                if (trees[i].nodeId == id) return false;
            }
            bool bush = plant.node.kind == ResourceKind.Berry;
            if (!bush && Game.resources != null && Game.resources.IsDepleted(id)) return false;
            var state = new TreeState { outbreak = outbreak, plant = plant, generation = generation, seconds = BurnSeconds(plant.node) };
            state.gone = now + (bush ? bushGone : Random.Range(treeGoneMin, treeGoneMax));
            state.nextSpread = now + Random.Range(2.5f, 4.5f);
            trees.Add(new TreeBurn { nodeId = id, time = now });
            treeStates.Add(state);
            if (!bush) outbreak.trees++;
            return true;
        }

        public bool ServerIgniteNode(ResourceNode node, bool wild = false)
        {
            if (!IsServer || !ready || node == null || !nodes.TryGet(node.nodeId, out BurnPlant plant)) return false;
            return TryTree(plant, 0, new Outbreak { attacker = DamageInfo.noClient, origin = plant.position, started = clock, wild = wild }, clock);
        }

        public static float BurnSeconds(ResourceNode node) => node.kind == ResourceKind.Berry ? 7f : Mathf.Clamp(13f + node.maxHealth * 0.05f, 14f, 28f);

        void Spread(float now)
        {
            Vector3 wind = FireWind.At(now);
            int limit = groundStates.Count;
            for (int i = 0; i < limit; i++)
            {
                GroundState state = groundStates[i];
                GroundBurn burn = grounds[i];
                if (!burn.flaming || now < state.nextSpread || state.attempts >= 5) continue;
                if (now - burn.time > BurnTiming.Flames(burn.kind)) continue;
                state.nextSpread = now + Random.Range(0.8f, 1.7f);
                state.attempts++;
                SpreadGround(burn, state, wind, now);
            }
            limit = treeStates.Count;
            for (int i = 0; i < limit; i++)
            {
                TreeState state = treeStates[i];
                if (now < state.nextSpread || now - trees[i].time > state.seconds) continue;
                state.nextSpread = now + Random.Range(1.1f, 2.1f);
                SpreadTree(state, wind, now);
            }
        }

        static float Lean(Vector3 direction, Vector3 wind)
        {
            float speed = wind.magnitude;
            if (speed < 0.01f) return 1f;
            return Mathf.Clamp(1f + Vector3.Dot(direction, wind / speed) * Mathf.Min(0.75f, speed * 0.35f), 0.25f, 1.75f);
        }

        void SpreadGround(GroundBurn burn, GroundState state, Vector3 wind, float now)
        {
            var origin = new Vector3(burn.x, 0f, burn.z);
            float fade = Mathf.Pow(generationLoss, state.generation);
            if (burn.kind == BurnKind.Grass && state.generation < maxGeneration)
            {
                Vector3 direction = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                if (Random.value < groundChance * fade * Weather.fireSpreadScale * Lean(direction, wind))
                {
                    Vector3 next = origin + direction * (burn.radius * Random.Range(0.95f, 1.5f)) + wind * 0.15f;
                    TryGround(next, Random.Range(1.25f, 2.1f), state.generation + 1, state.outbreak, now, false);
                }
            }
            nodes.Near(origin, burn.radius + 5f, nearPlants);
            for (int k = 0; k < nearPlants.Count; k++)
            {
                BurnPlant plant = nearPlants[k];
                float gap = Flat(plant.position - origin) - burn.radius - Mathf.Min(1.4f, plant.crown * 0.35f);
                if (gap > 0.6f) continue;
                if (Random.value < treeChance * fade * Weather.fireSpreadScale * plant.appetite) TryTree(plant, state.generation + 1, state.outbreak, now);
            }
            var at = new Vector3(burn.x, Game.terrain.SurfaceHeight(burn.x, burn.z), burn.z);
            if (!state.outbreak.wild) IgnitePieces(at, burn.radius, state.outbreak.attacker, 0.22f);
        }

        void SpreadTree(TreeState state, Vector3 wind, float now)
        {
            BurnPlant plant = state.plant;
            float fade = Mathf.Pow(generationLoss, state.generation);
            if (!state.dropped)
            {
                state.dropped = true;
                TryGround(plant.position, Mathf.Clamp(plant.crown * 0.7f, 1.2f, 2.6f), state.generation + 1, state.outbreak, now, false);
                if (Game.terrain.biome == Biome.Tundra) ServerMelt(plant.position, Mathf.Clamp(plant.crown * 1.25f + 0.8f, 2f, 5.5f), state.outbreak, now);
            }
            if (state.generation < maxGeneration)
            {
                SpreadCrown(state, wind, now, fade);
                if (Random.value < 0.16f * fade * Weather.fireSpreadScale)
                {
                    Vector3 landing = plant.position + wind.normalized * Random.Range(3f, 4f + plant.height * 0.6f);
                    landing += Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(0f, 2.5f);
                    TryGround(landing, Random.Range(0.8f, 1.3f), state.generation + 2, state.outbreak, now, false);
                }
            }
            if (!state.outbreak.wild) IgnitePieces(plant.position + Vector3.up, Mathf.Min(plant.crown, 3.2f), state.outbreak.attacker, 0.2f);
        }

        void SpreadCrown(TreeState state, Vector3 wind, float now, float fade)
        {
            BurnPlant plant = state.plant;
            nodes.Near(plant.position, plant.crown + 8f, nearPlants);
            for (int k = 0; k < nearPlants.Count; k++)
            {
                BurnPlant other = nearPlants[k];
                if (other.node == plant.node) continue;
                Vector3 offset = other.position - plant.position;
                float gap = Flat(offset) - plant.crown - other.crown;
                if (gap > 3.2f) continue;
                float near = 1f - Mathf.Clamp01(gap / 3.2f);
                offset.y = 0f;
                float chance = treeChance * 0.62f * fade * Weather.fireSpreadScale * (0.25f + 0.75f * near) * other.appetite * Lean(offset.normalized, wind);
                if (Random.value < chance) TryTree(other, state.generation + 1, state.outbreak, now);
            }
        }

        void ServerMelt(Vector3 position, float radius, Outbreak outbreak, float now)
        {
            if (grounds.Count >= maxGrounds || Game.terrain.FuelAt(position.x, position.z) != FuelKind.Snow) return;
            AddGround(position, radius, BurnKind.Melt, now, new GroundState { outbreak = outbreak, generation = maxGeneration, nextSpread = float.MaxValue });
        }

        void Clean(float now)
        {
            for (int i = grounds.Count - 1; i >= 0; i--)
            {
                GroundBurn burn = grounds[i];
                if (now - burn.time < BurnTiming.Gone(burn.kind)) continue;
                grounds.RemoveAt(i);
                groundStates.RemoveAt(i);
            }
            for (int i = trees.Count - 1; i >= 0; i--)
            {
                TreeState state = treeStates[i];
                bool felled = state.plant.node == null || (state.plant.node.kind == ResourceKind.Wood && Game.resources != null && Game.resources.IsDepleted(trees[i].nodeId));
                if (!felled && now < state.gone) continue;
                trees.RemoveAt(i);
                treeStates.RemoveAt(i);
            }
        }

        public static void ServerBlast(Vector3 center, float radius, float structureDamage, DamageInfo template)
        {
            bool heavy = structureDamage >= 500f || radius >= 6.5f;
            if (Game.projectiles != null) Game.projectiles.BroadcastExplosion(center, heavy ? -radius : radius);
            FireSystem system = instance;
            if (system != null && system.IsSpawned && system.IsServer) system.ServerScar(center, radius, heavy, template.fromPlayer ? template.attackerClientId : DamageInfo.noClient);
        }

        public static void ServerSmoulder(Vector3 center, float radius)
        {
            FireSystem system = instance;
            if (system != null && system.IsSpawned && system.IsServer) system.ServerScar(center, radius, radius >= 6.5f, DamageInfo.noClient);
        }

        public static void ServerBlaze(Vector3 position, float radius, float seconds)
        {
            FireSystem system = instance;
            if (system == null || !system.IsSpawned || !system.IsServer || !system.ready) return;
            system.BlazeRpc(position, radius, seconds);
            TerrainGenerator terrain = Game.terrain;
            bool low = Mathf.Abs(position.y - terrain.SurfaceHeight(position.x, position.z)) < 0.8f && terrain.FuelAt(position.x, position.z) != FuelKind.None;
            if (!low || system.grounds.Count >= system.maxGrounds) return;
            system.Forget(position, radius * 0.5f);
            system.AddGround(position, Mathf.Clamp(radius * 0.8f, 0.8f, 5f), BurnKind.Scorch, system.clock, new GroundState { outbreak = new Outbreak { attacker = DamageInfo.noClient, origin = position, started = system.clock }, generation = system.maxGeneration, nextSpread = float.MaxValue });
        }

        public static void ServerChar(Vector3 position, float radius)
        {
            FireSystem system = instance;
            if (system == null || !system.IsSpawned || !system.IsServer || !system.ready || system.grounds.Count >= system.maxGrounds) return;
            if (Game.terrain.FuelAt(position.x, position.z) == FuelKind.None) return;
            system.Forget(position, radius);
            system.AddGround(position, Mathf.Clamp(radius, 0.8f, 12f), BurnKind.Scorch, system.clock, new GroundState { outbreak = new Outbreak { attacker = DamageInfo.noClient, origin = position, started = system.clock }, generation = system.maxGeneration, nextSpread = float.MaxValue });
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BlazeRpc(Vector3 position, float radius, float seconds)
        {
            if (view != null) view.Blaze(position, radius, seconds);
        }

        void ServerScar(Vector3 center, float radius, bool heavy, ulong attacker)
        {
            if (!ready) return;
            TerrainGenerator terrain = Game.terrain;
            float ground = terrain.SurfaceHeight(center.x, center.z);
            float height = center.y - ground;
            if (height > radius * 0.6f || height < -1.5f || ground < terrain.WaterLevelAt(center.x, center.z) + 0.1f) return;
            float now = clock;
            var outbreak = new Outbreak { attacker = attacker, origin = center, started = now, trees = outbreakTrees / 2, grounds = outbreakGrounds / 2, wild = attacker == DamageInfo.noClient };
            if (grounds.Count < maxGrounds && Exposed(terrain, center) && terrain.FuelAt(center.x, center.z) != FuelKind.None)
            {
                Forget(center, radius * 0.3f);
                AddGround(center, Mathf.Clamp(radius * (heavy ? 0.62f : 0.46f), 1f, 6f), BurnKind.Scorch, now, new GroundState { outbreak = outbreak, generation = maxGeneration, nextSpread = float.MaxValue });
            }
            int sparks = heavy ? 6 : 3;
            for (int i = 0; i < sparks; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * (radius * Random.Range(0.35f, 0.85f));
                if (Random.value < 0.7f) TryGround(center + offset, Random.Range(0.9f, 1.5f), 3, outbreak, now, false);
            }
            nodes.Near(center, radius + 3f, nearPlants);
            for (int i = 0; i < nearPlants.Count; i++)
            {
                BurnPlant plant = nearPlants[i];
                if (Flat(plant.position - center) - plant.crown * 0.4f > radius * 0.75f) continue;
                if (Random.value < (heavy ? 0.7f : 0.4f) * plant.appetite) TryTree(plant, 3, outbreak, now);
            }
        }

        void Forget(Vector3 center, float radius)
        {
            for (int i = grounds.Count - 1; i >= 0; i--)
            {
                if (grounds[i].kind != BurnKind.Scorch) continue;
                float dx = grounds[i].x - center.x;
                float dz = grounds[i].z - center.z;
                if (dx * dx + dz * dz > radius * radius) continue;
                grounds.RemoveAt(i);
                groundStates.RemoveAt(i);
            }
        }

        public static bool Charred(int nodeId)
        {
            FireSystem system = instance;
            if (system == null || !system.IsSpawned) return false;
            for (int i = 0; i < system.trees.Count; i++)
            {
                if (system.trees[i].nodeId == nodeId) return true;
            }
            return false;
        }

        public void ServerExtinguishAll()
        {
            if (!IsServer) return;
            grounds.Clear();
            trees.Clear();
            bodies.Clear();
            groundStates.Clear();
            treeStates.Clear();
            bodyStates.Clear();
        }
    }
}
