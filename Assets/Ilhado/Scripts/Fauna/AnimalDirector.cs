using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public partial class AnimalSystem
    {
        struct Order
        {
            public string id;
            public Vector3 position;
            public AnimalHerd herd;
        }

        struct Grave
        {
            public string id;
            public Vector3 position;
            public float until;
        }

        public const int cap = 40;
        public const int landCap = 26;
        public const int perPlayer = 18;
        const float nearest = 48f;
        const float farthest = 112f;
        const float vanish = 138f;
        const float spawnStep = 0.12f;
        const int tries = 14;

        static readonly AnimalHome[] landHomes = { AnimalHome.Forest, AnimalHome.Field, AnimalHome.Beach, AnimalHome.Fresh, AnimalHome.Ice, AnimalHome.Mountain, AnimalHome.Dunes, AnimalHome.Cave, AnimalHome.Air, AnimalHome.Farm };

        readonly Queue<Order> orders = new Queue<Order>();
        readonly List<AnimalKind> candidates = new List<AnimalKind>(16);
        readonly List<float> weights = new List<float>(16);
        readonly List<AnimalKind> atHome = new List<AnimalKind>(16);
        readonly Dictionary<string, bool> known = new Dictionary<string, bool>();
        readonly List<Grave> graves = new List<Grave>(8);
        float directorTimer = 3f;
        float orderTimer;
        float sweepTimer;
        bool bank;

        public static bool directing { get; set; } = true;
        public static float worstSpawnMilliseconds { get; set; }
        public static int spawnCount { get; private set; }
        public static readonly List<string> slowSpawns = new List<string>();

        void ForgetDirector()
        {
            orders.Clear();
            graves.Clear();
            known.Clear();
            directorTimer = 3f;
        }

        void TickDirector(float dt)
        {
            sweepTimer -= dt;
            if (sweepTimer <= 0f)
            {
                sweepTimer = 1f;
                Sweep();
            }
            orderTimer -= dt;
            if (orders.Count > 0 && orderTimer <= 0f)
            {
                orderTimer = spawnStep;
                Order order = orders.Dequeue();
                long started = System.Diagnostics.Stopwatch.GetTimestamp();
                ServerSpawn(order.id, order.position, -1f, order.herd);
                float spent = (System.Diagnostics.Stopwatch.GetTimestamp() - started) * 1000f / System.Diagnostics.Stopwatch.Frequency;
                spawnCount++;
                if (spent > 8f) slowSpawns.Add(order.id + " " + spent.ToString("0"));
                worstSpawnMilliseconds = Mathf.Max(worstSpawnMilliseconds, spent);
            }
            if (!directing) return;
            directorTimer -= dt;
            if (directorTimer > 0f || orders.Count > 0) return;
            directorTimer = 1.3f;
            int living = CountLand();
            if (living >= landCap) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[(i + Time.frameCount) % Game.players.Count];
                if (player == null || !player.IsSpawned || !player.isAlive || !player.isIdentified) continue;
                int near = 0;
                for (int k = 0; k < animals.Count; k++) if (animals[k] != null && animals[k].isAlive && !AnimalRoster.IsSea(animals[k].kind) && (animals[k].transform.position - player.transform.position).sqrMagnitude < 125f * 125f) near++;
                if (near >= (Game.terrain.hasCeiling ? 11 : perPlayer)) continue;
                if (Populate(player, Mathf.Min(landCap - living, perPlayer + 4 - near))) return;
            }
        }

        static int CountLand()
        {
            int sum = 0;
            for (int i = 0; i < animals.Count; i++) if (animals[i] != null && animals[i].isAlive && !AnimalRoster.IsSea(animals[i].kind)) sum++;
            return sum;
        }

        void Sweep()
        {
            for (int i = graves.Count - 1; i >= 0; i--) if (Time.time > graves[i].until) graves.RemoveAt(i);
            for (int i = animals.Count - 1; i >= 0; i--)
            {
                AnimalBehaviour animal = animals[i];
                if (animal == null || !animal.IsSpawned || !animal.isAlive || !animal.isWild || animal.kept || AnimalRoster.IsSea(animal.kind)) continue;
                float gap = float.MaxValue;
                for (int k = 0; k < Game.players.Count; k++)
                {
                    PlayerAgent player = Game.players[k];
                    if (player != null && player.IsSpawned) gap = Mathf.Min(gap, (player.transform.position - animal.transform.position).magnitude);
                }
                if (gap > vanish) animal.NetworkObject.Despawn(true);
            }
        }

        public static void ServerBury(AnimalBehaviour animal)
        {
            if (instance != null && animal.isWild && animal.herd != null && animal.herd.members.Count <= 1) instance.graves.Add(new Grave { id = animal.kind.id, position = animal.herd.home, until = Time.time + 260f });
        }

        static Vector3 Around(Vector3 center)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float reach = Random.Range(nearest, farthest);
            return new Vector3(center.x + Mathf.Sin(angle) * reach, 0f, center.z + Mathf.Cos(angle) * reach);
        }

        bool Populate(PlayerAgent player, int room)
        {
            Vector3 center = player.transform.position;
            int map = Game.world != null ? Game.world.mapIndex.Value : 0;
            bank = !bank;
            for (int attempt = 0; attempt < (bank ? tries / 3 : tries); attempt++)
            {
                Vector3 spot = Around(center);
                for (int i = 0; bank && i < 24 && !HomeAt(spot.x, spot.z, AnimalHome.Fresh) && !HomeAt(spot.x, spot.z, AnimalHome.Beach); i++) spot = Around(center);
                AnimalKind kind = PickFor(map, ref spot);
                if (kind == null || !Hidden(spot, kind)) continue;
                int size = Mathf.Min(room, Random.Range(kind.herd.x, kind.herd.y + 1));
                if (size < Mathf.Min(kind.herd.x, 3)) continue;
                var herd = new AnimalHerd(spot);
                for (int i = 0; i < size; i++) orders.Enqueue(new Order { id = AnimalRoster.MemberOf(kind, i, size), position = Beside(spot, kind, i), herd = herd });
                return true;
            }
            return false;
        }

        bool Ready(string id)
        {
            if (!known.TryGetValue(id, out bool ready)) known[id] = ready = Exists(id);
            return ready;
        }

        AnimalKind PickFor(int map, ref Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            float ground = terrain.GetHeight(spot.x, spot.z);
            float water = terrain.WaterLevelAt(spot.x, spot.z);
            bool wet = ground < water - 1.4f;
            if (wet || spot.x * spot.x + spot.z * spot.z > terrain.boundaryRadius * terrain.boundaryRadius) return null;
            if (!wet && !IsFree(spot)) return null;
            bool night = Game.world != null && Game.world.isNight && !terrain.hasCeiling;
            candidates.Clear();
            weights.Clear();
            float total = 0f;
            foreach (AnimalHome home in landHomes)
            {
                atHome.Clear();
                AnimalBook.Collect(map, home, atHome);
                if (atHome.Count == 0 || !HomeAt(spot.x, spot.z, home)) continue;
                for (int i = 0; i < atHome.Count; i++)
                {
                    AnimalKind kind = atHome[i];
                    if (candidates.Contains(kind) || !Ready(kind.id)) continue;
                    float weight = kind.share * (kind.home == home ? 1f : 0.5f) * (AnimalRoster.IsActive(kind, night) ? 1f : 0.25f) / Mathf.Sqrt((kind.herd.x + kind.herd.y) * 0.5f);
                    if (home == AnimalHome.Farm) weight *= 0.8f;
                    int herds = HerdsOf(kind.id, spot, out float gap);
                    if (herds > 0) weight *= gap < 45f || herds > 1 ? 0f : 0.12f;
                    if (kind.temper == AnimalTemper.Hunter && HuntersNear(spot)) weight = 0f;
                    for (int k = 0; k < graves.Count; k++) if (graves[k].id == kind.id && (graves[k].position - spot).sqrMagnitude < 90f * 90f) weight = 0f;
                    if (weight <= 0f) continue;
                    candidates.Add(kind);
                    weights.Add(weight);
                    total += weight;
                }
            }
            if (total <= 0f) return null;
            float roll = Random.value * total;
            int pick = candidates.Count - 1;
            for (int i = 0; i < candidates.Count; i++)
            {
                roll -= weights[i];
                if (roll > 0f) continue;
                pick = i;
                break;
            }
            spot.y = wet ? Mathf.Max(ground + 0.5f, water - 2f - candidates[pick].height) : ground;
            return candidates[pick];
        }

        static bool HuntersNear(Vector3 spot)
        {
            for (int i = 0; i < animals.Count; i++) if (animals[i] != null && animals[i].kind != null && animals[i].kind.temper == AnimalTemper.Hunter && (animals[i].transform.position - spot).sqrMagnitude < 150f * 150f) return true;
            return false;
        }

        static int HerdsOf(string id, Vector3 spot, out float gap)
        {
            int count = 0;
            gap = float.MaxValue;
            for (int i = 0; i < animals.Count; i++)
            {
                AnimalBehaviour animal = animals[i];
                if (animal == null || animal.kind == null || animal.kind.id != id || animal.herd == null || animal.herd.leader != animal) continue;
                float away = (animal.transform.position - spot).magnitude;
                if (away > 190f) continue;
                count++;
                gap = Mathf.Min(gap, away);
            }
            return count;
        }

        static bool IsFree(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            if (!terrain.IsLand(spot.x, spot.z) || terrain.PaintAt(spot.x, spot.z) != GroundStyle.None) return false;
            var point = new Vector3(spot.x, terrain.GetHeight(spot.x, spot.z), spot.z);
            if (Game.pois != null && (Game.pois.IsSafeZone(point) || Game.pois.IsInsidePoi(point, 14f))) return false;
            if (Deadzone.Contains(point, 20f)) return false;
            return Game.building == null || !Game.building.IsBuiltNear(point, 24f);
        }

        static bool Hidden(Vector3 spot, AnimalKind kind)
        {
            Vector3 chest = spot + Vector3.up * Mathf.Max(0.6f, kind.height);
            if (kind.home == AnimalHome.Air) chest += Vector3.up * 24f;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned) continue;
                Vector3 offset = chest - player.transform.position;
                float distance = offset.magnitude;
                if (distance < nearest - 6f) return false;
                if (distance > 125f || kind.length < 0.8f && distance > 75f) continue;
                offset.y = 0f;
                if (Vector3.Angle(player.transform.forward, offset) > 75f) continue;
                if (!Physics.Linecast(player.transform.position + Vector3.up * 1.6f, chest, Layers.worldMask | Layers.defaultMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) return false;
            }
            return true;
        }
    }
}
