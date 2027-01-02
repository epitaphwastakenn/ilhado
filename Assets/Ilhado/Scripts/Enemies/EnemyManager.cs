using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-50)]
    public class EnemyManager : MonoBehaviour
    {
        public const float shotRange = 45f;
        public const float shotRangeMuffled = 15f;
        public const float zoneClearance = 25f;
        const float roamerStep = 14f;

        public float cellSize = 4f;
        public float roamerInterval = 35f;
        public float roamerFirstDelay = 12f;
        public int roamerCap = 20;
        public int roamerGroupMin = 2;
        public int roamerGroupMax = 4;
        public float roamerMinDistance = 55f;
        public float roamerMaxDistance = 75f;
        public float roamerHealthMultiplier = 1.25f;

        struct Guest
        {
            public Enemy enemy;
            public float until;
        }

        readonly List<Enemy> enemies = new List<Enemy>(128);
        readonly HashSet<Enemy> registered = new HashSet<Enemy>();
        readonly Dictionary<long, List<Enemy>> cells = new Dictionary<long, List<Enemy>>(512);
        readonly List<long> usedCells = new List<long>(128);
        readonly List<Enemy> nearestBuffer = new List<Enemy>(64);
        readonly List<Enemy> killBuffer = new List<Enemy>(64);
        readonly List<Enemy> roamers = new List<Enemy>(32);
        readonly List<PlayerAgent> preyBuffer = new List<PlayerAgent>(8);
        readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
        readonly List<Guest> guests = new List<Guest>(16);
        readonly List<PlayerTrace> traces = new List<PlayerTrace>(8);
        GameDatabase prefabSource;
        string lastRoamerId;
        int cellFrame = -1;
        int alive;
        float inverseCell = 0.25f;
        float roamerTimer;
        bool wasNight;

        public IReadOnlyList<Enemy> active => enemies;
        public int aliveCount
        {
            get
            {
                EnsureCells();
                return alive;
            }
        }
        public int roamerCount => roamers.Count;
        public EnemyNav nav { get; } = new EnemyNav();
        public event System.Action<Enemy, Vector3, Vector3> enemyShot;

        void Awake()
        {
            Game.enemies = this;
            if (GetComponent<AnimalSystem>() == null) gameObject.AddComponent<AnimalSystem>();
            if (GetComponent<SeaSystem>() == null) gameObject.AddComponent<SeaSystem>();
        }

        void OnEnable()
        {
            GameEvents.sessionEnded += OnSessionEnded;
        }

        void OnDisable()
        {
            GameEvents.sessionEnded -= OnSessionEnded;
        }

        void OnDestroy()
        {
            if (Game.enemies == this) Game.enemies = null;
            nav.Clear();
        }

        void OnSessionEnded()
        {
            roamers.Clear();
            guests.Clear();
            lastRoamerId = null;
            killBuffer.Clear();
            roamerTimer = 0f;
            wasNight = false;
            traces.Clear();
            nav.Clear();
            PoliceWatch.ResetSession();
        }

        void Update()
        {
            FamilyDelivery.Tick();
            if (!Game.isServer) return;
            TickTraces(Time.deltaTime);
            nav.Tick(Time.deltaTime);
            PoliceWatch.Tick();
            FamilyHunt.Tick(Time.deltaTime);
            TickRoamers(Time.deltaTime);
            TickGuests();
        }

        public Enemy ServerSpawnGuest(string enemyId, Vector3 position, PlayerAgent prey, float seconds, bool exact = false)
        {
            Enemy enemy = ServerSpawn(enemyId, position, 1f, exact);
            if (enemy == null) return null;
            if (prey != null)
            {
                enemy.ServerMakeRoamer(prey);
                enemy.ServerAlert(prey);
            }
            guests.Add(new Guest { enemy = enemy, until = Time.time + seconds });
            return enemy;
        }

        public int ServerSpawnPack(string enemyId, PlayerAgent prey, Vector3 origin, float distance, int count)
        {
            if (!Game.isServer || prey == null) return 0;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return 0;
            Vector3 away = origin - prey.transform.position;
            float bearing = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            for (int attempt = 0; attempt < 12; attempt++)
            {
                Vector3 spot = origin + Quaternion.Euler(0f, bearing + Random.Range(-20f, 20f) * (attempt + 1) * 0.5f, 0f) * Vector3.forward * distance;
                if (!terrain.IsLand(spot.x, spot.z) || terrain.IsCaveFootprint(spot.x, spot.z) || NearAnyPlayer(spot, distance * 0.7f)) continue;
                if (Game.pois != null && Game.pois.IsSafeZone(spot) || Deadzone.Contains(spot, zoneClearance + 2.5f)) continue;
                int spawned = 0;
                for (int i = 0; i < count; i++)
                {
                    Vector2 offset = Random.insideUnitCircle * 2.5f;
                    if (ServerSpawnGuest(enemyId, spot + new Vector3(offset.x, 0f, offset.y), prey, 75f) != null) spawned++;
                }
                return spawned;
            }
            return 0;
        }

        public int ServerRally(Vector3 origin, int count)
        {
            MapDefinition map = Game.world != null ? Game.world.map : null;
            if (!Game.isServer || map == null || map.roamerEnemies == null || map.roamerEnemies.Length == 0) return 0;
            PlayerAgent prey = null;
            float nearest = 280f * 280f;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || Deadzone.Contains(player.transform.position, 0f) || Game.pois != null && Game.pois.IsSafeZone(player.transform.position)) continue;
                float distance = (player.transform.position - origin).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                prey = player;
            }
            if (prey == null) return 0;
            NightSpawn pick = NightRoster.Pick(map, Mathf.Max(1, Game.world.day.Value), null, roamers);
            return ServerSpawnPack(pick != null ? pick.enemyId : map.roamerEnemies[Random.Range(0, map.roamerEnemies.Length)], prey, origin, 16f, count);
        }

        void TickGuests()
        {
            for (int i = guests.Count - 1; i >= 0; i--)
            {
                Enemy enemy = guests[i].enemy;
                if (enemy == null || !enemy.IsSpawned || !enemy.isAlive || enemy.isDismissed)
                {
                    guests.RemoveAt(i);
                    continue;
                }
                if (Time.time < guests[i].until || enemy.target != null) continue;
                enemy.ServerDismiss();
                guests.RemoveAt(i);
            }
        }

        void TickTraces(float dt)
        {
            for (int i = traces.Count - 1; i >= 0; i--)
            {
                if (traces[i].player == null || !traces[i].player.IsSpawned) traces.RemoveAt(i);
            }
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) TraceOf(players[i])?.Tick(dt);
        }

        public PlayerTrace TraceOf(PlayerAgent player)
        {
            if (player == null) return null;
            for (int i = 0; i < traces.Count; i++)
            {
                if (traces[i].player == player) return traces[i];
            }
            if (!player.IsSpawned) return null;
            var trace = new PlayerTrace(player);
            traces.Add(trace);
            return trace;
        }

        public void ReportShot(Vector3 origin, AttackerKind kind, ulong shooterId, float loudness = 1f, bool flash = true)
        {
            if (!Game.isServer) return;
            AnimalSystem.ReportShot(origin, loudness);
            bool fromPlayer = kind == AttackerKind.Player;
            if (fromPlayer && loudness >= 0.5f && flash) TraceOf(Game.FindPlayer(shooterId))?.MarkShot();
            if (fromPlayer) MafiaRules.ReportShot(origin, Game.FindPlayer(shooterId), loudness);
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                if (enemy == null || !enemy.isAlive || !enemy.isAwake || kind == AttackerKind.Enemy && !enemy.isPolice) continue;
                if (!fromPlayer && enemy.NetworkObjectId == shooterId) continue;
                if ((enemy.transform.position - origin).sqrMagnitude > shotRange * shotRange * loudness * loudness) continue;
                enemy.HearShot(origin, Muffled(enemy.center, origin), loudness);
            }
        }

        public static bool Muffled(Vector3 ear, Vector3 origin)
        {
            const int mask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
            if (!Physics.Linecast(ear, origin, mask, QueryTriggerInteraction.Ignore)) return false;
            return Physics.Linecast(ear + Vector3.up * 3f, origin + Vector3.up * 3f, mask, QueryTriggerInteraction.Ignore) || Physics.Linecast(origin, origin + Vector3.up * 3f, mask, QueryTriggerInteraction.Ignore) || Physics.Linecast(ear, ear + Vector3.up * 3f, mask, QueryTriggerInteraction.Ignore);
        }

        public void ReportEnemyShot(Enemy shooter, Vector3 muzzle, Vector3 aim) => enemyShot?.Invoke(shooter, muzzle, aim);

        public void Register(Enemy enemy)
        {
            if (enemy == null || enemy.isAnimal || !registered.Add(enemy)) return;
            enemies.Add(enemy);
            cellFrame = -1;
        }

        public void Unregister(Enemy enemy)
        {
            if (enemy == null || !registered.Remove(enemy)) return;
            enemies.Remove(enemy);
            roamers.Remove(enemy);
            cellFrame = -1;
        }

        public Enemy Find(ulong networkObjectId)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                if (enemy != null && enemy.IsSpawned && enemy.NetworkObjectId == networkObjectId) return enemy;
            }
            return null;
        }

        public void QueryRadius(Vector3 center, float radius, List<Enemy> results)
        {
            if (results == null) return;
            results.Clear();
            if (radius <= 0f) return;
            EnsureCells();
            float sqr = radius * radius;
            int minX = Mathf.FloorToInt((center.x - radius) * inverseCell);
            int maxX = Mathf.FloorToInt((center.x + radius) * inverseCell);
            int minZ = Mathf.FloorToInt((center.z - radius) * inverseCell);
            int maxZ = Mathf.FloorToInt((center.z + radius) * inverseCell);
            long cellCount = (long)(maxX - minX + 1) * (maxZ - minZ + 1);
            if (cellCount > enemies.Count + 16)
            {
                for (int i = 0; i < enemies.Count; i++) TryAdd(enemies[i], center, sqr, results);
                return;
            }
            for (int x = minX; x <= maxX; x++)
            {
                for (int z = minZ; z <= maxZ; z++)
                {
                    if (!cells.TryGetValue(Key(x, z), out List<Enemy> cell)) continue;
                    for (int i = 0; i < cell.Count; i++) TryAdd(cell[i], center, sqr, results);
                }
            }
        }

        public Enemy FindNearest(Vector3 position, float maxDistance, ICollection<Enemy> exclude)
        {
            if (maxDistance <= 0f) return null;
            QueryRadius(position, maxDistance, nearestBuffer);
            Enemy best = null;
            float bestSqr = maxDistance * maxDistance;
            for (int i = 0; i < nearestBuffer.Count; i++)
            {
                Enemy enemy = nearestBuffer[i];
                if (enemy.isBystander || exclude != null && exclude.Contains(enemy)) continue;
                float sqr = (enemy.center - position).sqrMagnitude;
                if (sqr > bestSqr) continue;
                bestSqr = sqr;
                best = enemy;
            }
            nearestBuffer.Clear();
            return best;
        }

        public GameObject PrefabFor(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId)) return null;
            GameDatabase data = Game.data;
            if (data != prefabSource || prefabs.Count == 0) BuildPrefabMap(data);
            return prefabs.TryGetValue(enemyId, out GameObject prefab) ? prefab : null;
        }

        public Enemy ServerSpawn(string enemyId, Vector3 position, float healthMultiplier, bool exact = false)
        {
            if (!Game.isServer) return null;
            GameObject prefab = PrefabFor(enemyId);
            if (prefab == null)
            {
                Debug.LogWarning("[Inimigos] Prefab de inimigo não encontrado: " + enemyId);
                return null;
            }
            Vector3 spot = exact ? position + Vector3.up * 0.05f : GroundAt(position);
            GameObject instance = Instantiate(prefab, spot, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            Enemy enemy = instance.GetComponent<Enemy>();
            NetworkObject networkObject = instance.GetComponent<NetworkObject>();
            if (enemy == null || networkObject == null)
            {
                Destroy(instance);
                return null;
            }
            enemy.ServerPrepare(healthMultiplier, spot);
            networkObject.Spawn(true);
            return enemy;
        }

        public Enemy ServerSpawnChampion(string enemyId, Vector3 position, PlayerAgent prey, int fighters = 1)
        {
            if (!Game.isServer) return null;
            GameObject prefab = PrefabFor(enemyId);
            if (prefab == null) return null;
            Vector3 spot = GroundAt(position);
            Vector3 way = prey != null ? prey.transform.position - spot : Vector3.forward;
            GameObject instance = Instantiate(prefab, spot, Quaternion.Euler(0f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f));
            Enemy enemy = instance.GetComponent<Enemy>();
            NetworkObject networkObject = instance.GetComponent<NetworkObject>();
            if (enemy == null || networkObject == null)
            {
                Destroy(instance);
                return null;
            }
            enemy.ServerPrepare(Enemy.ChampionHealth(enemy.maxHealth, fighters) / Mathf.Max(1f, enemy.maxHealth), spot);
            enemy.ServerMakeChampion();
            networkObject.Spawn(true);
            if (prey == null) return enemy;
            enemy.ServerHunt(prey);
            enemy.ServerAlert(prey);
            return enemy;
        }

        public void ServerKillAll(Vector3 center, float radius)
        {
            if (!Game.isServer) return;
            killBuffer.Clear();
            float sqr = radius * radius;
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                if (enemy != null && enemy.isAlive && (enemy.transform.position - center).sqrMagnitude <= sqr) killBuffer.Add(enemy);
            }
            for (int i = 0; i < killBuffer.Count; i++)
            {
                if (killBuffer[i] != null) killBuffer[i].ServerKill();
            }
            killBuffer.Clear();
            cellFrame = -1;
            EnsureCells();
        }

        public static Vector3 GroundAt(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            float ground = position.y;
            if (terrain != null && terrain.isGenerated) ground = Mathf.Max(terrain.GetHeight(position.x, position.z), terrain.WaterLevelAt(position.x, position.z) - 0.6f);
            if (terrain != null && terrain.hasCeiling && position.y > ground + 2.5f && Physics.Raycast(position + Vector3.up * 1.2f, Vector3.down, out RaycastHit floor, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return floor.point + Vector3.up * 0.05f;
            var top = new Vector3(position.x, ground + 2.5f, position.z);
            if (Physics.Raycast(top, Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) ground = hit.point.y;
            return new Vector3(position.x, ground + 0.05f, position.z);
        }

        void TickRoamers(float dt)
        {
            WorldState world = Game.world;
            for (int i = roamers.Count - 1; i >= 0; i--)
            {
                Enemy roamer = roamers[i];
                if (roamer == null || !roamer.IsSpawned || !roamer.isAlive) roamers.RemoveAt(i);
            }
            if (world == null || !world.IsSpawned || !Game.worldReady)
            {
                wasNight = false;
                return;
            }
            bool night = world.isNight;
            if (night != wasNight)
            {
                wasNight = night;
                if (night) roamerTimer = roamerFirstDelay;
                else DismissRoamers();
            }
            if (!night) return;
            roamerTimer -= dt;
            if (roamerTimer > 0f) return;
            roamerTimer = BossDirector.unrest ? roamerInterval * 0.6f : roamerInterval;
            SpawnRoamerGroup(world.map);
        }

        void DismissRoamers()
        {
            for (int i = 0; i < roamers.Count; i++)
            {
                if (roamers[i] != null) roamers[i].ServerDismiss();
            }
        }

        void SpawnRoamerGroup(MapDefinition map)
        {
            if (map == null || map.roamerEnemies == null || map.roamerEnemies.Length == 0) return;
            int room = roamerCap - roamers.Count;
            if (room <= 0) return;
            PlayerAgent prey = PickPrey();
            if (prey == null || !FindRoamerSpot(prey.transform.position, out Vector3 spot)) return;
            int day = Game.world != null ? Mathf.Max(1, Game.world.day.Value) : 1;
            NightSpawn pick = NightRoster.Pick(map, day, lastRoamerId, roamers);
            string enemyId = pick != null ? pick.enemyId : map.roamerEnemies[Random.Range(0, map.roamerEnemies.Length)];
            int size = Mathf.Min(room, pick != null ? NightRoster.GroupSize(pick, day, roamers) : Random.Range(roamerGroupMin, roamerGroupMax + 1));
            lastRoamerId = enemyId;
            SpawnRoamers(enemyId, size, spot, prey);
            if (day < NightRoster.mixedFromDay || room <= size || Random.value > NightRoster.mixedChance) return;
            NightSpawn extra = NightRoster.Pick(map, day, enemyId, roamers);
            if (extra != null) SpawnRoamers(extra.enemyId, Mathf.Min(room - size, Mathf.Max(1, extra.groupMin / 2)), spot, prey);
        }

        void SpawnRoamers(string enemyId, int size, Vector3 spot, PlayerAgent prey)
        {
            for (int i = 0; i < size; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 3.5f;
                Enemy enemy = ServerSpawn(enemyId, spot + new Vector3(offset.x, 0f, offset.y), roamerHealthMultiplier);
                if (enemy == null) continue;
                enemy.ServerMakeRoamer(prey);
                roamers.Add(enemy);
            }
        }

        PlayerAgent PickPrey()
        {
            preyBuffer.Clear();
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || !player.isIdentified) continue;
                if (Deadzone.Contains(player.transform.position, 0f) || Game.pois != null && Game.pois.IsSafeZone(player.transform.position)) continue;
                if (BossBase.IsFighting(player)) continue;
                preyBuffer.Add(player);
            }
            PlayerAgent prey = preyBuffer.Count > 0 ? preyBuffer[Random.Range(0, preyBuffer.Count)] : null;
            preyBuffer.Clear();
            return prey;
        }

        bool FindRoamerSpot(Vector3 around, out Vector3 spot)
        {
            spot = around;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            float keepAway = roamerMinDistance * 0.7f;
            int attempts = terrain.hasCeiling ? 32 : 20;
            bool found = false;
            for (int attempt = 0; attempt < attempts; attempt++)
            {
                if (!terrain.TrySpawnPoint(around, roamerMinDistance, roamerMaxDistance, out Vector3 point)) continue;
                if (terrain.hasCeiling && Mathf.Abs(point.y - around.y) > roamerStep) continue;
                if (!terrain.IsLand(point.x, point.z)) continue;
                if (Game.pois != null && Game.pois.IsSafeZone(point) || Deadzone.Contains(point, zoneClearance + 3.5f)) continue;
                if (NearAnyPlayer(point, keepAway) || Game.building != null && Game.building.IsBuiltNear(point, 6f)) continue;
                spot = point;
                if (!SeenByAnyone(point)) return true;
                found = true;
            }
            return found;
        }

        static bool SeenByAnyone(Vector3 point)
        {
            Vector3 chest = point + Vector3.up * 1.2f;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 eye = player.transform.position + Vector3.up * 1.6f;
                Vector3 toward = chest - eye;
                if (Vector3.Dot(toward.normalized, player.transform.forward) < 0.45f) continue;
                if (!Physics.Linecast(eye, chest, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        static bool NearAnyPlayer(Vector3 point, float range)
        {
            float sqr = range * range;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.isAlive && (player.transform.position - point).sqrMagnitude < sqr) return true;
            }
            return false;
        }

        void BuildPrefabMap(GameDatabase data)
        {
            prefabs.Clear();
            prefabSource = data;
            if (data == null || data.enemyPrefabs == null) return;
            foreach (GameObject prefab in data.enemyPrefabs)
            {
                if (prefab == null) continue;
                Enemy enemy = prefab.GetComponent<Enemy>();
                if (enemy == null || string.IsNullOrEmpty(enemy.enemyId) || prefabs.ContainsKey(enemy.enemyId)) continue;
                prefabs.Add(enemy.enemyId, prefab);
            }
            CavernStandIns.Fill(prefabs);
        }

        void EnsureCells()
        {
            int frame = Time.frameCount;
            if (cellFrame == frame) return;
            cellFrame = frame;
            for (int i = 0; i < usedCells.Count; i++) cells[usedCells[i]].Clear();
            usedCells.Clear();
            inverseCell = 1f / Mathf.Max(0.5f, cellSize);
            alive = 0;
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = enemies[i];
                if (enemy == null)
                {
                    enemies.RemoveAt(i);
                    registered.Remove(enemy);
                    continue;
                }
                if (!enemy.isAlive) continue;
                alive++;
                Vector3 position = enemy.body.position;
                long key = Key(Mathf.FloorToInt(position.x * inverseCell), Mathf.FloorToInt(position.z * inverseCell));
                if (!cells.TryGetValue(key, out List<Enemy> cell))
                {
                    cell = new List<Enemy>(8);
                    cells[key] = cell;
                }
                if (cell.Count == 0) usedCells.Add(key);
                cell.Add(enemy);
            }
        }

        static void TryAdd(Enemy enemy, Vector3 center, float sqr, List<Enemy> results)
        {
            if (enemy == null || !enemy.isAlive) return;
            Vector3 offset = enemy.body.position - center;
            if (offset.x * offset.x + offset.z * offset.z <= sqr) results.Add(enemy);
        }

        static long Key(int x, int z) => ((long)x << 32) | (uint)z;
    }
}
