using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SeaSystem : MonoBehaviour
    {
        const float budget = 14f;
        const float beat = 1.5f;
        const float seaSight = 60f;
        const float rareShare = 0.45f;
        const float guardRest = 300f;
        public const string guardPost = "mar_cacador";

        static readonly string[] guards = { "tubarao_tigre", null, "tubarao_martelo", "enguia_lume" };
        static readonly string[] stars = { "baleia_jubarte", "orca", "jamanta", "enguia_lume" };
        static SeaPod claiming;

        public static SeaSystem instance { get; private set; }

        readonly List<SeaPod> pods = new List<SeaPod>();
        readonly List<AnimalKind> choices = new List<AnimalKind>();
        float timer;
        float nextSpawn;
        int momentDay = -1;
        readonly Dictionary<Vector3, float> posted = new Dictionary<Vector3, float>();

        public IReadOnlyList<SeaPod> groups => pods;
        public static bool paused { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            claiming = null;
            instance = null;
            paused = false;
        }

        void Awake()
        {
            instance = this;
            paused = false;
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) gameObject.AddComponent<SeaBirds>();
        }

        public static SeaPod Claim(SeaAnimal animal)
        {
            SeaPod pod = claiming;
            if (pod == null)
            {
                pod = new SeaPod { home = animal.position, born = Time.time };
                if (instance != null) instance.pods.Add(pod);
            }
            pod.members.Add(animal);
            return pod;
        }

        void Update()
        {
            if (!Game.isServer || !Game.worldReady || Game.world == null || Game.enemies == null || !SeaRoom.isReady)
            {
                if (!Game.isOnline && pods.Count > 0) pods.Clear();
                return;
            }
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = beat;
            Prune();
            if (paused) return;
            Guard();
            Moment();
            if (Time.time < nextSpawn) return;
            float used = Weight();
            nextSpawn = Time.time + (used < budget * 0.5f ? 3f : 14f);
            if (used < budget - 1f) Populate(budget - used);
        }

        void Prune()
        {
            for (int i = pods.Count - 1; i >= 0; i--)
            {
                SeaPod pod = pods[i];
                float nearest = float.MaxValue;
                float size = 1f;
                for (int m = pod.members.Count - 1; m >= 0; m--)
                {
                    SeaAnimal animal = pod.members[m];
                    if (animal == null)
                    {
                        pod.members.RemoveAt(m);
                        continue;
                    }
                    size = animal.kind.length;
                    nearest = Mathf.Min(nearest, Nearest(animal.position, out _));
                }
                if (pod.members.Count == 0)
                {
                    pods.RemoveAt(i);
                    continue;
                }
                bool quits = pod.members[0].manner is SharkManner shark && shark.isLeaving;
                if (!pod.leaving && !pod.guards && Time.time - pod.born > (pod.rare ? 200f : 420f) && size < 30f)
                {
                    pod.leaving = true;
                    Nearest(pod.members[0].position, out PlayerAgent player);
                    if (player != null) pod.home = player.transform.position;
                }
                float limit = (pod.leaving || quits ? 62f : 118f) + size * (size > 5f ? 7f : 2f);
                if (nearest < limit) continue;
                Remove(pod);
                pods.RemoveAt(i);
            }
        }

        static void Remove(SeaPod pod)
        {
            for (int m = pod.members.Count - 1; m >= 0; m--)
            {
                SeaAnimal animal = pod.members[m];
                if (animal != null && animal.IsSpawned) animal.NetworkObject.Despawn(true);
            }
        }

        public void Clear()
        {
            for (int i = 0; i < pods.Count; i++) Remove(pods[i]);
            pods.Clear();
        }

        static float Nearest(Vector3 position, out PlayerAgent nearest)
        {
            nearest = null;
            float best = float.MaxValue;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned) continue;
                float gap = (player.transform.position - position).magnitude;
                if (gap >= best) continue;
                best = gap;
                nearest = player;
            }
            return best;
        }

        static float Weight(AnimalKind kind) => kind.length > 10f ? 2f : kind.length < 0.5f ? 0.34f : 1f;

        float Weight()
        {
            float sum = 0f;
            for (int i = 0; i < pods.Count; i++)
            {
                if (pods[i].members.Count > 0) sum += pods[i].members.Count * Weight(pods[i].members[0].kind);
            }
            return sum;
        }

        static int Map() => Game.world.map != null ? (int)Game.world.map.biome : 0;

        static bool SeesSea(PlayerAgent player) => player != null && player.IsSpawned && player.isAlive && WaterSurface.map.Sample(player.transform.position.x, player.transform.position.z).shore > -seaSight;

        PlayerAgent Watcher(float closest)
        {
            int count = Game.players.Count;
            int first = count > 0 ? Random.Range(0, count) : 0;
            for (int i = 0; i < count; i++)
            {
                PlayerAgent player = Game.players[(first + i) % count];
                if (SeesSea(player) && WaterSurface.map.Sample(player.transform.position.x, player.transform.position.z).shore > -closest) return player;
            }
            return null;
        }

        int Pods(string id)
        {
            int count = 0;
            for (int i = 0; i < pods.Count; i++) if (pods[i].members.Count > 0 && pods[i].members[0].kind.id == id) count++;
            return count;
        }

        void Populate(float room)
        {
            PlayerAgent player = Watcher(seaSight);
            if (player == null) return;
            int map = Map();
            bool night = Game.world.isNight;
            choices.Clear();
            float total = 0f;
            for (int i = 0; i < AnimalBook.all.Count; i++)
            {
                AnimalKind kind = AnimalBook.all[i];
                if (!AnimalRoster.IsSea(kind) || !AnimalBook.LivesIn(kind, map) || !AnimalRoster.IsActive(kind, night)) continue;
                if (Pods(kind.id) >= (kind.home == AnimalHome.Shallows ? 2 : 1) || Weight(kind) * kind.herd.x > room) continue;
                choices.Add(kind);
                total += Chance(kind, night);
            }
            float roll = Random.value * total;
            for (int i = 0; i < choices.Count; i++)
            {
                roll -= Chance(choices[i], night);
                if (roll > 0f) continue;
                int most = Mathf.Min(Mathf.Min(choices[i].herd.y, 6), Mathf.FloorToInt(room / Weight(choices[i])));
                Spawn(choices[i], player.transform.position, Random.Range(Mathf.Min(choices[i].herd.x, most), most + 1), false);
                return;
            }
        }

        static float Chance(AnimalKind kind, bool night)
        {
            if (kind.temper == AnimalTemper.Hunter) return kind.share * (night ? 1.4f : 0.8f);
            return kind.share * (kind.id == "agua_viva" && night ? 1.6f : 1f);
        }

        static Vector2 Depths(AnimalKind kind)
        {
            if (kind.id == "polvo") return new Vector2(3f, 15f);
            switch (kind.home)
            {
                case AnimalHome.Shallows: return new Vector2(Mathf.Max(1.5f, kind.height + 0.8f), 6.5f);
                case AnimalHome.Deep: return new Vector2(Mathf.Max(4.5f, kind.height * 1.9f + 1f), 500f);
                default: return new Vector2(Mathf.Max(3f, kind.height + 1.8f), 500f);
            }
        }

        public SeaPod Spawn(AnimalKind kind, Vector3 around, int count, bool rare)
        {
            Vector2 depths = Depths(kind);
            float big = kind.length > 5f ? 26f : 0f;
            float near = rare ? 42f : 40f + big;
            float far = rare ? 72f : 78f + big * 1.6f;
            Vector3 best = Vector3.zero;
            float deepest = 0f;
            for (int i = 0; i < (big > 0f ? 5 : 1); i++)
            {
                if (!SeaRoom.FindWater(around, near, far, depths.x, depths.y, out Vector3 spot)) continue;
                if (!rare && Nearest(new Vector3(spot.x, around.y, spot.z), out _) < near * 0.85f) continue;
                float depth = SeaRoom.Depth(spot);
                if (depth <= deepest) continue;
                deepest = depth;
                best = spot;
            }
            return deepest > 0f ? Place(kind, best, count, rare) : null;
        }

        public SeaPod Place(AnimalKind kind, Vector3 spot, int count, bool rare)
        {
            if (Game.enemies.PrefabFor(kind.id) == null) return null;
            var pod = new SeaPod { home = spot, rare = rare, born = Time.time };
            claiming = pod;
            try
            {
                for (int i = 0; i < count; i++)
                {
                    Vector2 offset = i == 0 ? Vector2.zero : Random.insideUnitCircle.normalized * (kind.length * (0.8f + i * 0.45f) + 0.5f);
                    var point = new Vector3(spot.x + offset.x, 0f, spot.z + offset.y);
                    if (!SeaRoom.Wet(point, kind.height + 0.4f)) point = spot;
                    float low = SeaRoom.Floor(point.x, point.z) + 0.2f;
                    float high = SeaRoom.Level(point.x, point.z) - kind.height - 0.5f;
                    if (kind.id != "polvo" && kind.home != AnimalHome.Shallows) low = Mathf.Max(low, high - SeaManner.DepthFor(kind));
                    point.y = kind.home == AnimalHome.Shallows ? low : Mathf.Lerp(low, Mathf.Max(low, high), 0.35f);
                    Game.enemies.ServerSpawn(kind.id, point, 1f, true);
                }
            }
            finally
            {
                claiming = null;
            }
            if (pod.members.Count == 0) return null;
            pods.Add(pod);
            return pod;
        }

        void Guard()
        {
            string id = guards[Mathf.Clamp(Map(), 0, guards.Length - 1)];
            if (id == null) return;
            for (int i = 0; i < AbismoPlaces.posts.Count; i++)
            {
                AbismoPost post = AbismoPlaces.posts[i];
                if (post.enemyId != guardPost || posted.TryGetValue(post.position, out float until) && Time.time < until) continue;
                float gap = Nearest(post.position, out _);
                if (gap > 95f || gap < 32f || !SeaRoom.Wet(post.position, 3f)) continue;
                SeaPod pod = Place(AnimalBook.Find(id), post.position, 1, false);
                if (pod == null) continue;
                pod.guards = true;
                posted[post.position] = Time.time + guardRest;
                return;
            }
        }

        void Moment()
        {
            WorldState world = Game.world;
            int day = world.day.Value;
            float clock = world.cycleTime / Mathf.Max(1f, world.dayLength.Value);
            bool cave = Map() == 3;
            bool sunset = cave || clock > 0.84f && clock < 0.97f;
            if (!sunset || momentDay == day) return;
            PlayerAgent player = Watcher(28f);
            if (player == null) return;
            momentDay = day;
            if (Random.value < rareShare) ServerMoment(player);
        }

        public SeaPod ServerMoment(PlayerAgent player)
        {
            AnimalKind kind = AnimalBook.Find(stars[Mathf.Clamp(Map(), 0, stars.Length - 1)]);
            if (kind == null) return null;
            for (int i = pods.Count - 1; i >= 0 && Weight() > budget - 3f; i--)
            {
                if (pods[i].members.Count == 0 || Nearest(pods[i].members[0].position, out _) < 45f) continue;
                Remove(pods[i]);
                pods.RemoveAt(i);
            }
            return Spawn(kind, player.transform.position, Mathf.Max(1, Mathf.Min(3, kind.herd.y)), true);
        }
    }
}
