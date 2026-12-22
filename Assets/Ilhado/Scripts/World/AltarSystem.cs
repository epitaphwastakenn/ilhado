using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [Serializable]
    public class AltarSave
    {
        public Vector3 position;
        public float yaw;
        public string enemyId;
        public int readyDay;
    }

    [Serializable]
    public class AltarSaveList
    {
        public List<AltarSave> altars = new List<AltarSave>();
    }

    [NoAutoStaticsCleanup]
    public class AltarSystem : NetworkBehaviour
    {
        sealed class Trial
        {
            public ChallengeAltar altar;
            public PlayerAgent caller;
            public readonly Enemy[] champions = new Enemy[3];
            public bool spawned;
            public bool bosses;
            public float at;
            public float lastSeen;
            public int slain;
        }

        public const int altarCount = 5;
        public const int cooldownDays = 2;
        public const float bossChance = 0.01f;
        const float spacing = 180f;
        const float abandonSeconds = 60f;
        const float abandonRange = 90f;

        static readonly string[] islandGuardians = { "gosma", "pulga", "brutamonte", "pirata", "sapo_cuspidor", "caranguejo_escudeiro", "morcegao" };
        static readonly string[] tundraGuardians = { "lobo", "yeti_jovem", "gosma_gelo", "cacador", "aranha_gelo", "assombracao" };
        static readonly string[] desertGuardians = { "escorpiao", "lagarto", "mumia", "bandido", "formiga_leao", "jarro_maldito" };

        public GameObject altarPrefab;
        public GameObject auraPrefab;

        [NonSerialized] public float forcedRoll = -1f;

        readonly List<Trial> trials = new List<Trial>();
        readonly List<Obstacle> obstacles = new List<Obstacle>();
        readonly List<StructurePiece> pieces = new List<StructurePiece>();
        bool placed;
        bool subscribed;
        float tick;

        public static AltarSystem instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static string[] GuardiansOf(Biome biome) => biome == Biome.Tundra ? tundraGuardians : biome == Biome.Desert ? desertGuardians : islandGuardians;

        public override void OnNetworkSpawn()
        {
            instance = this;
            if (!IsServer || Game.save == null) return;
            Game.save.capturing += OnCapturing;
            subscribed = true;
        }

        public override void OnNetworkDespawn()
        {
            if (instance == this) instance = null;
            if (subscribed && Game.save != null) Game.save.capturing -= OnCapturing;
            subscribed = false;
            trials.Clear();
            placed = false;
        }

        public void Adorn(Enemy champion)
        {
            if (auraPrefab == null || !BossFx.canRender || champion == null) return;
            GameObject aura = Instantiate(auraPrefab, champion.transform);
            aura.transform.localPosition = Vector3.zero;
            aura.transform.localScale = Vector3.one * Mathf.Clamp(champion.radius / Enemy.championSize * 1.6f, 0.6f, 1.6f);
        }

        void Update()
        {
            if (!IsSpawned || !IsServer) return;
            WorldState world = Game.world;
            if (world == null || !world.contentReady || !Game.worldReady) return;
            if (!placed)
            {
                placed = true;
                Place(world);
                return;
            }
            tick -= Time.deltaTime;
            if (tick > 0f) return;
            tick = 0.25f;
            for (int i = trials.Count - 1; i >= 0; i--) TickTrial(trials[i]);
            IReadOnlyList<ChallengeAltar> all = ChallengeAltar.all;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].phase == AltarState.Cooling && world.day.Value >= all[i].readyDay.Value) all[i].ServerEnter(AltarState.Idle);
            }
        }

        void Place(WorldState world)
        {
            if (altarPrefab == null || world.map == null) return;
            string[] guardians = GuardiansOf(world.map.biome);
            string json = Game.save != null && Game.save.current != null ? Game.save.current.altarState : null;
            AltarSaveList saved = null;
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    saved = JsonUtility.FromJson<AltarSaveList>(json);
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[Altares] Estado inválido no save: " + exception.Message);
                }
            }
            if (saved != null && saved.altars != null && saved.altars.Count > 0)
            {
                for (int i = 0; i < saved.altars.Count; i++)
                {
                    AltarSave entry = saved.altars[i];
                    Raise(entry.position, entry.yaw, Array.IndexOf(guardians, entry.enemyId) >= 0 ? entry.enemyId : guardians[i % guardians.Length], entry.readyDay);
                }
                return;
            }
            var random = new System.Random(WorldNoise.Combine(world.seed.Value, WorldNoise.StableHash("altares")));
            var order = new List<string>(guardians);
            for (int i = order.Count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (order[i], order[other]) = (order[other], order[i]);
            }
            var spots = new List<Vector3>();
            float limit = Game.terrain.islandRadius * 0.93f;
            for (int attempt = 0; attempt < 9000 && spots.Count < altarCount; attempt++)
            {
                double angle = random.NextDouble() * Math.PI * 2d;
                float distance = Mathf.Sqrt((float)random.NextDouble()) * limit;
                var spot = new Vector3((float)Math.Cos(angle) * distance, 0f, (float)Math.Sin(angle) * distance);
                float apart = attempt < 5000 ? spacing : 110f;
                float level = attempt < 2500 ? 0.45f : attempt < 6000 ? 0.8f : 1.3f;
                if (!Fits(ref spot, spots, apart, level)) continue;
                spots.Add(spot);
                Raise(spot, (float)random.NextDouble() * 360f, order[(spots.Count - 1) % order.Count], 0);
            }
            Debug.Log($"[Altares] {spots.Count} altares erguidos.");
        }

        bool Fits(ref Vector3 spot, List<Vector3> others, float apart, float level)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < others.Count; i++) if (BossBase.PlanarDistance(others[i], spot) < apart) return false;
            float height = terrain.GetHeight(spot.x, spot.z);
            if (height < terrain.seaLevel + 1.6f || Deadzone.Contains(spot, 40f)) return false;
            if (Game.pois != null && (Game.pois.IsInsidePoi(spot, 25f) || BossBase.PlanarDistance(Game.pois.bossArena, spot) < 110f)) return false;
            float low = height;
            float high = height;
            for (int ring = 0; ring < 2; ring++)
            {
                float radius = ring == 0 ? 5f : 9f;
                for (int i = 0; i < 12; i++)
                {
                    float x = spot.x + Mathf.Cos(i * Mathf.PI / 6f) * radius;
                    float z = spot.z + Mathf.Sin(i * Mathf.PI / 6f) * radius;
                    float at = terrain.GetHeight(x, z);
                    if (at < terrain.seaLevel + 0.8f || terrain.IsCaveFootprint(x, z) || terrain.PaintAt(x, z) != GroundStyle.None) return false;
                    if (ring == 0)
                    {
                        low = Mathf.Min(low, at);
                        high = Mathf.Max(high, at);
                    }
                    else if (Mathf.Abs(at - height) > level * 2.4f)
                    {
                        return false;
                    }
                }
            }
            if (high - low > level) return false;
            terrain.QueryObstacles(spot, 6f, obstacles);
            if (obstacles.Count > 0) return false;
            if (Game.building != null)
            {
                Game.building.QueryNearby(spot, 24f, pieces);
                bool taken = pieces.Count > 0;
                pieces.Clear();
                if (taken) return false;
            }
            spot.y = Mathf.Lerp(low, high, 0.75f);
            return true;
        }

        void Raise(Vector3 position, float yaw, string enemyId, int readyDay)
        {
            GameObject spawned = Instantiate(altarPrefab, position, Quaternion.Euler(0f, yaw, 0f));
            ChallengeAltar altar = spawned.GetComponent<ChallengeAltar>();
            altar.ServerSetup(enemyId, readyDay);
            spawned.GetComponent<NetworkObject>().Spawn(true);
            for (int i = 0; i < 3; i++) Game.terrain.AddObstacle(position + Quaternion.Euler(0f, yaw + i * 120f, 0f) * Vector3.forward * 3.85f, 1.1f);
            Game.terrain.AddObstacle(position, 1.2f);
        }

        void OnCapturing(WorldSave save)
        {
            if (save == null || !placed) return;
            var list = new AltarSaveList();
            IReadOnlyList<ChallengeAltar> all = ChallengeAltar.all;
            for (int i = 0; i < all.Count; i++)
            {
                ChallengeAltar altar = all[i];
                int day = altar.readyDay.Value;
                Trial trial = trials.Find(item => item.altar == altar);
                if (trial != null && trial.slain > 0) day = save.day + 1;
                list.altars.Add(new AltarSave { position = altar.transform.position, yaw = altar.transform.eulerAngles.y, enemyId = altar.guardianId, readyDay = day });
            }
            save.altarState = JsonUtility.ToJson(list);
        }

        public void ServerActivate(ChallengeAltar altar, PlayerAgent caller)
        {
            if (!IsServer || altar == null || altar.phase != AltarState.Idle) return;
            float roll = forcedRoll >= 0f ? forcedRoll : Random.value;
            bool bosses = roll < bossChance;
            altar.omen.Value = bosses;
            altar.alive.Value = 7;
            altar.ServerEnter(AltarState.Summoning);
            trials.Add(new Trial { altar = altar, caller = caller, bosses = bosses, at = Time.time + altar.summonTime, lastSeen = Time.time });
            if (Game.chat == null) return;
            string who = caller != null ? caller.displayName : "Alguém";
            Game.chat.ServerAnnounce(bosses ? who + " acordou o altar errado: TRÊS CHEFES atenderam ao chamado!" : who + " desafiou um altar: três inimigos gigantes (" + altar.guardianName + ").");
        }

        void TickTrial(Trial trial)
        {
            ChallengeAltar altar = trial.altar;
            if (altar == null || !altar.IsSpawned)
            {
                trials.Remove(trial);
                return;
            }
            if (!trial.spawned)
            {
                if (Time.time < trial.at) return;
                trial.spawned = true;
                trial.lastSeen = Time.time;
                PlayerAgent prey = trial.caller != null && trial.caller.IsSpawned && trial.caller.isAlive ? trial.caller : Nearest(altar.transform.position, 120f);
                if (trial.bosses && Game.bosses != null && Game.bosses.ServerSpawnEvent(altar.transform.position, prey) > 0)
                {
                    Finish(trial, cooldownDays);
                    return;
                }
                for (int i = 0; i < 3; i++) trial.champions[i] = Game.enemies.ServerSpawnChampion(altar.guardianId, altar.SpawnSpot(i), prey);
                altar.ServerEnter(AltarState.Active);
                return;
            }
            byte mask = 0;
            bool seen = Nearest(altar.transform.position, abandonRange) != null;
            for (int i = 0; i < 3; i++)
            {
                Enemy champion = trial.champions[i];
                if (champion == null || !champion.IsSpawned || !champion.isAlive) continue;
                mask |= (byte)(1 << i);
                seen |= Nearest(champion.transform.position, 60f) != null;
            }
            trial.slain = 3 - (mask & 1) - ((mask >> 1) & 1) - ((mask >> 2) & 1);
            if (altar.alive.Value != mask) altar.alive.Value = mask;
            if (mask == 0)
            {
                Finish(trial, cooldownDays);
                return;
            }
            if (seen)
            {
                trial.lastSeen = Time.time;
                return;
            }
            if (Time.time - trial.lastSeen < abandonSeconds) return;
            for (int i = 0; i < 3; i++) if (trial.champions[i] != null && trial.champions[i].IsSpawned) trial.champions[i].ServerVanish();
            if (trial.slain > 0)
            {
                Finish(trial, 1);
                return;
            }
            trials.Remove(trial);
            altar.ServerEnter(AltarState.Idle);
        }

        void Finish(Trial trial, int days)
        {
            trials.Remove(trial);
            trial.altar.readyDay.Value = Game.world.day.Value + days;
            trial.altar.ServerEnter(AltarState.Cooling);
        }

        static PlayerAgent Nearest(Vector3 position, float range)
        {
            PlayerAgent best = null;
            float limit = range * range;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive) continue;
                float distance = (player.transform.position - position).sqrMagnitude;
                if (distance >= limit) continue;
                limit = distance;
                best = player;
            }
            return best;
        }
    }
}
