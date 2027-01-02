using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [Serializable]
    public class BossDirectorSave
    {
        public int cycle;
        public int lastBossDay;
        public string activeBossId;
        public float activeHealth01;
        public float activeHealthMultiplier = 1f;
        public float activeDamageMultiplier = 1f;
        public Vector3 activeArena;
        public bool hasArena;
        public List<BossChestSave> chests = new List<BossChestSave>();
        public int drawFormat;
        public int bagRound;
        public List<string> bag = new List<string>();
        public string lastBossId;
        public string nextBossId;
        public int announcedDay;
        public int omen;
        public int domReadyDay;
    }

    [Serializable]
    public class BossChestSave
    {
        public Vector3 position;
        public float yaw;
        public string title;
        public InventorySave contents;
    }

    public partial class BossDirector : NetworkBehaviour
    {
        public GameObject[] bossPrefabs = new GameObject[0];
        public GameObject chestPrefab;
        public float announceHour = 17f;
        public float lateSpawnDelay = 12f;
        public float relicCheckInterval = 0.5f;
        public const string staffId = "cajado_julgamento";
        public float staffChance = 0.1f;
        const float treasureChance = 0.65f;
        static readonly string[] cavernTreasures = { "sabre_sineiro", "lamina_juramento", "foice_lume", "montante_geodo", "cajado_lume", "grimorio_queda", "cetro_vazio" };
        static readonly string[] cavernAmmo = { "virote_lume", "estilhaco_geodo" };
        static readonly string[] skyAmmo = { "municao_20mm", "bomba_aerea", "missil_tatico" };

        static bool underground => Game.terrain != null && Game.terrain.biome == Biome.Cavern;
        public int coinMin = 150;
        public int coinMax = 400;
        public int epicMods = 2;
        public int ammoStacks = 2;
        public float debugSpawnDistance = 34f;
        const float firstBossHealth = 0.5f;
        const float healthGrowth = 0.4f;
        public float healthPerPlayer = 0.3f;
        public float damagePerCycle = 0.12f;

        [NonSerialized] public NetworkVariable<NetworkObjectReference> activeBossRef = new NetworkVariable<NetworkObjectReference>(new NetworkObjectReference((NetworkObject)null));
        public NetworkVariable<int> cycle = new NetworkVariable<int>(0);
        public NetworkVariable<int> omen = new NetworkVariable<int>(0);

        readonly Dictionary<string, ushort> knownRelics = new Dictionary<string, ushort>();
        readonly List<string> staleNames = new List<string>();
        readonly List<ItemStack> lootBuffer = new List<ItemStack>(8);
        readonly List<ushort> pool = new List<ushort>(32);
        readonly List<BossChestSave> pendingChests = new List<BossChestSave>();

        readonly List<string> bag = new List<string>(8);
        int bagRound;
        bool bagReady;
        string lastBossId;
        string nextBossId;
        int lastBossDay;
        int announcedDay = -1;
        double scheduledSpawn = -1;
        float carrierTimer;
        BossDirectorSave pendingRestore;
        bool restoreChecked;
        bool subscribedSave;

        public int cycleIndex => cycle.Value;
        public IReadOnlyList<BossBase> bosses => BossBase.all;

        public BossBase activeBoss
        {
            get
            {
                IReadOnlyList<BossBase> list = BossBase.all;
                if (list.Count == 0) return null;
                ulong wanted = activeBossRef.Value.NetworkObjectId;
                BossBase fallback = null;
                for (int i = 0; i < list.Count; i++)
                {
                    BossBase boss = list[i];
                    if (boss == null || !boss.IsSpawned || !boss.isAlive || boss.isEvent) continue;
                    if (boss.NetworkObjectId == wanted) return boss;
                    if (fallback == null) fallback = boss;
                }
                return fallback;
            }
        }

        public override void OnNetworkSpawn()
        {
            Game.bosses = this;
            carrierTimer = 0f;
            omen.OnValueChanged += OnOmenChanged;
            if (omen.Value != 0) OnOmenChanged(0, omen.Value);
            if (!IsServer) return;
            DebugCheats.bossSpawnHandler = SpawnBossFor;
            restoreChecked = false;
            if (Game.save != null)
            {
                Game.save.capturing += OnCapturing;
                subscribedSave = true;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (Game.bosses == this) Game.bosses = null;
            omen.OnValueChanged -= OnOmenChanged;
            if (subscribedSave && Game.save != null) Game.save.capturing -= OnCapturing;
            subscribedSave = false;
            if (DebugCheats.bossSpawnHandler == (Action<PlayerAgent>)SpawnBossFor) DebugCheats.bossSpawnHandler = null;
            knownRelics.Clear();
            FortalezaRuina.Clear();
        }

        void Update()
        {
            if (!IsSpawned) return;
            ShowRuin();
            if (!IsServer) return;
            carrierTimer -= Time.deltaTime;
            if (carrierTimer <= 0f)
            {
                carrierTimer = Mathf.Max(0.1f, relicCheckInterval);
                TrackRelicPickups();
            }
            WorldState world = Game.world;
            if (world == null || !world.contentReady) return;
            if (!restoreChecked)
            {
                restoreChecked = true;
                LoadSavedState();
            }
            if (pendingRestore != null)
            {
                BossDirectorSave restore = pendingRestore;
                pendingRestore = null;
                SpawnRestored(restore);
            }
            if (pendingChests.Count > 0) RestoreChests();
            TickNews(world);
            TickSchedule(world);
            TickRuin(world);
            TickDom(world);
        }

        void LoadSavedState()
        {
            SaveSystem save = Game.save;
            WorldSave current = save != null ? save.current : null;
            if (current == null) return;
            RestoreState(current.bossState);
            if (current.bossCycle <= cycle.Value) return;
            cycle.Value = current.bossCycle;
            if (string.IsNullOrEmpty(nextBossId) && string.IsNullOrEmpty(lastBossId)) bagReady = false;
        }

        void TickSchedule(WorldState world)
        {
            int interval = Mathf.Max(1, world.bossIntervalDays.Value);
            int day = Mathf.Max(1, world.day.Value);
            bool bossDay = day % interval == 0;
            if (!bossDay || lastBossDay >= day)
            {
                scheduledSpawn = -1;
                if (omen.Value != 0) omen.Value = 0;
                return;
            }
            double now = Now();
            bool occupied = activeBoss != null;
            if (!world.isNight)
            {
                if (announcedDay != day && !occupied && world.hours >= announceHour) Announce(day);
                return;
            }
            if (announcedDay != day && !occupied)
            {
                Announce(day);
                scheduledSpawn = now + lateSpawnDelay;
                return;
            }
            if (scheduledSpawn > 0 && now < scheduledSpawn) return;
            scheduledSpawn = -1;
            lastBossDay = day;
            BossBase current = activeBoss;
            if (current != null)
            {
                if (Game.chat != null) Game.chat.ServerAnnounce(current.displayName + " continua à solta" + WhereText(current.transform.position) + ". Nenhum outro chefe desperta enquanto ele viver.");
                return;
            }
            SpawnNext(ArenaPosition(), true);
        }

        void Announce(int day)
        {
            announcedDay = day;
            int code = BossOmens.Encode(PrepareNext(), OmenLine());
            string line = BossOmens.TextOf(code);
            omen.Value = code;
            if (line != null && Game.chat != null) Game.chat.ServerAnnounce("“" + line + "”");
        }

        void OnOmenChanged(int previous, int current)
        {
            string line = BossOmens.TextOf(current);
            if (line == null) return;
            GameEvents.RaiseNightOmen(line);
            StirRuin(current);
            PlayerAgent local = Game.localPlayer;
            if (local != null && local.cameraRig != null) local.cameraRig.AddShake(0.18f);
        }

        public string PrepareNext()
        {
            MapDefinition map = Game.world != null ? Game.world.map : null;
            string[] bosses = map != null ? map.bosses : null;
            if (!string.IsNullOrEmpty(nextBossId) && Known(bosses, nextBossId)) return nextBossId;
            if (bosses == null || bosses.Length == 0) return null;
            int seed = WorldNoise.Combine(Game.world.seed.Value, WorldNoise.StableHash(map.id));
            if (!bagReady)
            {
                bagReady = true;
                BossBag.Resume(bag, bosses, seed, cycle.Value, out bagRound, out lastBossId);
            }
            bag.RemoveAll(id => !Known(bosses, id));
            if (bag.Count == 0)
            {
                bagRound++;
                BossBag.Fill(bag, bosses, seed, bagRound, lastBossId);
            }
            nextBossId = bag[0];
            bag.RemoveAt(0);
            return nextBossId;
        }

        static bool Known(string[] bosses, string bossId) => bosses != null && Array.IndexOf(bosses, bossId) >= 0;

        public void SpawnBossNow()
        {
            if (!IsServer || !IsSpawned) return;
            DismissActive();
            SpawnNext(ArenaPosition(), true);
        }

        void SpawnBossFor(PlayerAgent player)
        {
            if (!IsServer || !IsSpawned) return;
            DismissActive();
            Vector3 position = ArenaPosition();
            if (player != null)
            {
                Vector3 ahead = player.transform.forward;
                ahead.y = 0f;
                if (ahead.sqrMagnitude < 0.01f) ahead = Vector3.forward;
                position = player.transform.position + ahead.normalized * debugSpawnDistance;
                if (Game.terrain != null && Game.terrain.isGenerated)
                {
                    position = Game.terrain.ClampToBounds(position);
                    position.y = Game.terrain.GetHeight(position.x, position.z);
                }
            }
            if (SpawnNext(position, true) == null) GameEvents.Notify("Nenhum chefe disponível para invocar.", UiTheme.bad);
        }

        public BossBase ServerSpawnDebug(string bossId, Vector3 position) => ServerSpawnDebug(bossId, position, position);

        public BossBase ServerSpawnDebug(string bossId, Vector3 position, Vector3 arenaCenter)
        {
            if (!IsServer || !IsSpawned) return null;
            DismissActive();
            GameObject prefab = PrefabFor(bossId);
            if (prefab == null) return null;
            if (Game.terrain != null && Game.terrain.isGenerated) position = Game.terrain.ClampToBounds(position);
            return Spawn(prefab, position, arenaCenter, 1f, 1f, 1f, false);
        }

        void DismissActive()
        {
            IReadOnlyList<BossBase> list = BossBase.all;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (i >= list.Count) continue;
                BossBase boss = list[i];
                if (boss != null && boss.IsSpawned && boss.isAlive) boss.ServerVanish();
            }
        }

        public static float HealthOfBoss(int index) => index <= 0 ? firstBossHealth : 1f + healthGrowth * (index - 1);

        BossBase SpawnNext(Vector3 position, bool announce)
        {
            int index = cycle.Value;
            string bossId = PrepareNext();
            GameObject prefab = PrefabFor(bossId);
            if (prefab == null) return null;
            int alive = AlivePlayers();
            float healthMultiplier = HealthOfBoss(index) * (1f + healthPerPlayer * Mathf.Max(0, alive - 1));
            float damageMultiplier = 1f + damagePerCycle * index;
            BossBase boss = Spawn(prefab, position, position, healthMultiplier, damageMultiplier, 1f, false);
            if (boss == null) return null;
            boss.ServerSetMarching(true);
            cycle.Value = index + 1;
            lastBossId = bossId;
            nextBossId = null;
            omen.Value = 0;
            if (announce) AnnounceArrival(boss);
            return boss;
        }

        void SpawnRestored(BossDirectorSave restore)
        {
            if (restore == null || string.IsNullOrEmpty(restore.activeBossId) || activeBoss != null) return;
            GameObject prefab = PrefabFor(restore.activeBossId);
            if (prefab == null) return;
            Vector3 position = restore.hasArena ? restore.activeArena : ArenaPosition();
            BossBase boss = Spawn(prefab, position, position, restore.activeHealthMultiplier, restore.activeDamageMultiplier, restore.activeHealth01, false);
            if (boss == null) return;
            boss.ServerSetMarching(true);
            if (Game.chat != null) Game.chat.ServerAnnounce(boss.displayName + " continua à solta" + WhereText(position) + ".");
            ArrivedRpc(ItemText.Fixed64(boss.displayName), boss.transform.position);
        }

        void RestoreChests()
        {
            lootBuffer.Clear();
            GameObject prefab = ChestPrefab();
            for (int i = 0; i < pendingChests.Count; i++)
            {
                BossChestSave saved = pendingChests[i];
                BossChest chest = BossChest.ServerSpawn(prefab, saved.position, saved.yaw, saved.title, lootBuffer);
                if (chest != null)
                {
                    chest.ServerRestore(saved.contents);
                    chest.ServerMarkChanged();
                    continue;
                }
                var grid = new InventoryModel.Grid(Mathf.Max(1, saved.contents.width), Mathf.Max(1, saved.contents.height), Game.items);
                var leftovers = new List<ItemStack>();
                saved.contents.ToGrid(grid, Game.items, leftovers);
                leftovers.AddRange(grid.TakeAll());
                for (int k = 0; k < leftovers.Count; k++) WorldItem.ServerSpawn(leftovers[k], saved.position + Vector3.up * (0.5f + 0.3f * k));
            }
            pendingChests.Clear();
            lootBuffer.Clear();
        }

        BossBase Spawn(GameObject prefab, Vector3 position, Vector3 arenaCenter, float healthMultiplier, float damageMultiplier, float health01, bool isEvent)
        {
            Vector3 ground = BossWorld.ready ? new Vector3(position.x, BossWorld.TerrainHeight(position), position.z) : position;
            Vector3 home = BossWorld.ready ? new Vector3(arenaCenter.x, BossWorld.TerrainHeight(arenaCenter), arenaCenter.z) : arenaCenter;
            BossBase template = prefab.GetComponent<BossBase>();
            Quaternion rotation = Quaternion.Euler(0f, FacingYaw(ground), 0f);
            Vector3 spot = template != null ? template.FindStandSpot(ground, home, 26f, true, true, rotation * Vector3.forward) + Vector3.up * template.hoverHeight : ground;
            bool wakes = !isEvent && WakesRuin(template, ref spot, ref rotation);
            GameObject instance = Instantiate(prefab, spot, rotation);
            BossBase boss = instance.GetComponent<BossBase>();
            if (wakes) ((FortalezaViva)boss).startsAsRuin = true;
            NetworkObject networkObject = instance.GetComponent<NetworkObject>();
            if (boss == null || networkObject == null)
            {
                Destroy(instance);
                return null;
            }
            boss.ServerInit(Mathf.Max(0.1f, healthMultiplier), Mathf.Max(0.1f, damageMultiplier), home);
            boss.ServerSetHealth01(Mathf.Clamp(health01, 0.01f, 1f));
            if (isEvent) boss.ServerMarkEvent();
            try
            {
                networkObject.Spawn(true);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                if (instance != null) Destroy(instance);
                return null;
            }
            if (!isEvent) activeBossRef.Value = new NetworkObjectReference(networkObject);
            Debug.Log("[Chefes] " + boss.displayName + " surgiu (vida x" + healthMultiplier.ToString("0.00") + ", dano x" + damageMultiplier.ToString("0.00") + ").");
            return boss;
        }

        void AnnounceArrival(BossBase boss)
        {
            if (Game.chat != null) Game.chat.ServerAnnounce(boss.displayName + " despertou na Arena! Derrotem-no antes que ele saia caçando pelo mapa.");
            ArrivedRpc(ItemText.Fixed64(boss.displayName), boss.transform.position);
        }

        float FacingYaw(Vector3 position)
        {
            PlayerAgent nearest = null;
            float best = float.MaxValue;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                float distance = (player.transform.position - position).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                nearest = player;
            }
            if (nearest == null) return Random.Range(0f, 360f);
            Vector3 direction = nearest.transform.position - position;
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }

        GameObject PrefabFor(string bossId)
        {
            GameObject fallback = null;
            foreach (GameObject candidate in AllPrefabs())
            {
                if (candidate == null) continue;
                BossBase boss = candidate.GetComponent<BossBase>();
                if (boss == null) continue;
                if (fallback == null) fallback = candidate;
                if (!string.IsNullOrEmpty(bossId) && boss.bossId == bossId) return candidate;
            }
            string standIn = CavernStandIns.BossFor(bossId);
            if (standIn != null) return PrefabFor(standIn);
            if (fallback != null && !string.IsNullOrEmpty(bossId)) Debug.LogWarning("[Chefes] Prefab do chefe \"" + bossId + "\" não encontrado; usando " + fallback.name + ".");
            if (fallback == null) Debug.LogWarning("[Chefes] Nenhum prefab de chefe registrado.");
            return fallback;
        }

        IEnumerable<GameObject> AllPrefabs()
        {
            if (bossPrefabs != null)
            {
                for (int i = 0; i < bossPrefabs.Length; i++) yield return bossPrefabs[i];
            }
            if (Game.data != null && Game.data.bossPrefabs != null)
            {
                for (int i = 0; i < Game.data.bossPrefabs.Length; i++) yield return Game.data.bossPrefabs[i];
            }
            NetworkManager manager = NetworkManager;
            if (manager == null || manager.NetworkConfig == null || manager.NetworkConfig.Prefabs == null) yield break;
            IReadOnlyList<NetworkPrefab> registered = manager.NetworkConfig.Prefabs.Prefabs;
            for (int i = 0; registered != null && i < registered.Count; i++)
            {
                if (registered[i] != null) yield return registered[i].Prefab;
            }
        }

        GameObject ChestPrefab()
        {
            if (chestPrefab != null) return chestPrefab;
            NetworkManager manager = NetworkManager;
            if (manager == null || manager.NetworkConfig == null || manager.NetworkConfig.Prefabs == null) return null;
            IReadOnlyList<NetworkPrefab> registered = manager.NetworkConfig.Prefabs.Prefabs;
            for (int i = 0; registered != null && i < registered.Count; i++)
            {
                GameObject candidate = registered[i] != null ? registered[i].Prefab : null;
                if (candidate != null && candidate.TryGetComponent(out BossChest found) && !(found is TreasureChest)) return chestPrefab = candidate;
            }
            return null;
        }

        Vector3 ArenaPosition()
        {
            if (Game.pois != null) return Game.pois.bossArena;
            return Vector3.zero;
        }

        int AlivePlayers()
        {
            int count = 0;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] != null && players[i].isAlive) count++;
            }
            return Mathf.Max(1, count);
        }

        public void ServerOnBossKilled(BossBase boss, string killerName)
        {
            if (!IsServer || boss == null) return;
            string bossName = boss.displayName;
            bool credited = !string.IsNullOrEmpty(killerName);
            if (Game.chat != null)
            {
                Game.chat.ServerAnnounce(credited ? killerName + " derrotou " + bossName + "!" : bossName + " foi derrotado!");
                var entry = new KillFeedEntry { killer = ItemText.Fixed64(credited ? killerName : "Sobreviventes"), victim = ItemText.Fixed64(bossName), weaponItem = 0, headshot = false, killerKind = AttackerKind.Player };
                Game.chat.ServerKillFeed(entry);
            }
            if (activeBossRef.Value.NetworkObjectId == boss.NetworkObjectId) activeBossRef.Value = new NetworkObjectReference((NetworkObject)null);
            DefeatedRpc(ItemText.Fixed64(bossName), ItemText.Fixed64(credited ? killerName : string.Empty), boss.transform.position);
            SpawnChest(boss);
            Debug.Log("[Chefes] " + bossName + " derrotado por " + (credited ? killerName : "ninguém") + ".");
        }

        void SpawnChest(BossBase boss)
        {
            ItemDatabase items = Game.items;
            if (items == null) return;
            lootBuffer.Clear();
            string relicId = !string.IsNullOrEmpty(boss.relicItemId) ? boss.relicItemId : "reliquia_" + boss.bossId;
            ItemStack relic = items.Create(relicId, 1);
            if (!relic.isEmpty) lootBuffer.Add(relic);
            else Debug.LogWarning("[Chefes] Relíquia \"" + relicId + "\" não existe no banco de itens.");
            int coins = Random.Range(Mathf.Min(coinMin, coinMax), Mathf.Max(coinMin, coinMax) + 1);
            ItemStack coinStack = items.Create("coin", coins);
            if (!coinStack.isEmpty) lootBuffer.Add(coinStack);
            AddRandom(items, ItemCategory.Mod, Rarity.Epic, epicMods, false);
            AddRandom(items, ItemCategory.Ammo, Rarity.Relic, ammoStacks, true);
            AddStaff(items);
            if (underground && Random.value < treasureChance) lootBuffer.Add(items.Create(cavernTreasures[Random.Range(0, cavernTreasures.Length)], 1));
            if (lootBuffer.Count == 0) return;
            string title = !string.IsNullOrEmpty(boss.chestTitle) ? boss.chestTitle : "Baú do " + boss.displayName;
            Vector3 position = boss.ChestSpot();
            BossChest chest = BossChest.ServerSpawn(ChestPrefab(), position, boss.transform.eulerAngles.y + 180f, title, lootBuffer);
            if (chest == null)
            {
                for (int i = 0; i < lootBuffer.Count; i++)
                {
                    Vector2 scatter = Random.insideUnitCircle * 2f;
                    WorldItem.ServerSpawn(lootBuffer[i], position + new Vector3(scatter.x, 0.5f, scatter.y));
                }
            }
            lootBuffer.Clear();
        }

        void AddStaff(ItemDatabase items)
        {
            if (Random.value >= staffChance) return;
            ItemDefinition staff = items.Get(items.IndexOf(staffId));
            if (staff != null && staff.weapon != null) lootBuffer.Add(items.Create(staffId, 1, staff.weapon.magazineSize));
        }

        void AddRandom(ItemDatabase items, ItemCategory category, Rarity rarity, int amount, bool anyRarity)
        {
            if (amount <= 0) return;
            pool.Clear();
            for (int i = 1; i < items.count; i++)
            {
                ItemDefinition definition = items.Get(i);
                if (definition == null || definition.category != category) continue;
                if (!anyRarity && definition.rarity != rarity) continue;
                if (System.Array.IndexOf(underground ? skyAmmo : cavernAmmo, definition.id) >= 0) continue;
                pool.Add((ushort)i);
            }
            for (int n = 0; n < amount && pool.Count > 0; n++)
            {
                int pick = Random.Range(0, pool.Count);
                ushort index = pool[pick];
                pool.RemoveAt(pick);
                ItemDefinition definition = items.Get(index);
                int stack = definition != null ? Mathf.Max(1, definition.maxStack) : 1;
                lootBuffer.Add(new ItemStack(index, stack));
            }
            pool.Clear();
        }

        void TrackRelicPickups()
        {
            staleNames.Clear();
            foreach (string known in knownRelics.Keys) staleNames.Add(known);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || player.inventory == null) continue;
                string name = player.displayName;
                if (string.IsNullOrEmpty(name)) continue;
                staleNames.Remove(name);
                ushort relic = player.isAlive ? player.inventory.visuals.Value.relic : (ushort)0;
                knownRelics.TryGetValue(name, out ushort previous);
                if (relic == previous) continue;
                knownRelics[name] = relic;
                if (relic == 0) continue;
                ItemDefinition definition = Game.items != null ? Game.items.Get(relic) : null;
                string relicName = definition != null ? definition.displayName : "uma relíquia";
                if (Game.chat != null) Game.chat.ServerAnnounce(name + " carrega " + relicName + "!");
                RelicFxRpc(player.transform.position);
            }
            for (int i = 0; i < staleNames.Count; i++) knownRelics.Remove(staleNames[i]);
            staleNames.Clear();
        }

        void OnCapturing(WorldSave save)
        {
            if (save == null) return;
            save.bossCycle = cycle.Value;
            save.bossState = CaptureState();
        }

        public string CaptureState()
        {
            var state = new BossDirectorSave { cycle = cycle.Value, lastBossDay = lastBossDay, drawFormat = bagReady ? 1 : 0, bagRound = bagRound, lastBossId = lastBossId, nextBossId = nextBossId, announcedDay = Mathf.Max(0, announcedDay), omen = omen.Value, domReadyDay = domReadyDay };
            state.bag.AddRange(bag);
            BossBase boss = activeBoss;
            if (boss != null)
            {
                state.activeBossId = boss.bossId;
                state.activeHealth01 = boss.health01;
                state.activeHealthMultiplier = boss.healthMultiplier;
                state.activeDamageMultiplier = boss.damageScale;
                state.activeArena = boss.arena;
                state.hasArena = true;
            }
            else if (pendingRestore != null)
            {
                state.activeBossId = pendingRestore.activeBossId;
                state.activeHealth01 = pendingRestore.activeHealth01;
                state.activeHealthMultiplier = pendingRestore.activeHealthMultiplier;
                state.activeDamageMultiplier = pendingRestore.activeDamageMultiplier;
                state.activeArena = pendingRestore.activeArena;
                state.hasArena = pendingRestore.hasArena;
            }
            foreach (BossChest chest in FindObjectsByType<BossChest>())
            {
                if (chest == null || chest is TreasureChest || !chest.IsSpawned || chest.EnsureGrid().isEmpty) continue;
                state.chests.Add(new BossChestSave { position = chest.transform.position, yaw = chest.transform.eulerAngles.y, title = chest.title, contents = chest.ServerCapture() });
            }
            state.chests.AddRange(pendingChests);
            return JsonUtility.ToJson(state);
        }

        public void RestoreState(string json)
        {
            if (!IsServer || string.IsNullOrEmpty(json)) return;
            BossDirectorSave state;
            try
            {
                state = JsonUtility.FromJson<BossDirectorSave>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Chefes] Estado de chefe inválido no save: " + exception.Message);
                return;
            }
            if (state == null) return;
            cycle.Value = Mathf.Max(0, state.cycle);
            lastBossDay = Mathf.Max(0, state.lastBossDay);
            announcedDay = Mathf.Max(lastBossDay, state.announcedDay);
            bag.Clear();
            bagReady = state.drawFormat > 0;
            bagRound = Mathf.Max(0, state.bagRound);
            lastBossId = state.lastBossId;
            nextBossId = state.nextBossId;
            if (bagReady && state.bag != null) bag.AddRange(state.bag);
            omen.Value = Mathf.Max(0, state.omen);
            domReadyDay = Mathf.Max(0, state.domReadyDay);
            pendingChests.Clear();
            if (state.chests != null)
            {
                for (int i = 0; i < state.chests.Count; i++)
                {
                    BossChestSave saved = state.chests[i];
                    if (saved != null && saved.contents != null && !saved.contents.isEmpty) pendingChests.Add(saved);
                }
            }
            pendingRestore = !string.IsNullOrEmpty(state.activeBossId) && state.activeHealth01 > 0f ? state : null;
            if (pendingRestore == null) return;
            pendingRestore.activeHealthMultiplier = Mathf.Max(0.1f, pendingRestore.activeHealthMultiplier);
            pendingRestore.activeDamageMultiplier = Mathf.Max(0.1f, pendingRestore.activeDamageMultiplier);
        }

        double Now()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ArrivedRpc(FixedString64Bytes bossName, Vector3 position)
        {
            string name = bossName.ToString();
            GameEvents.RaiseBossAnnounced(name, position);
            BossFx.Sound(SfxId.BossRoar, position, 1f, 0.9f, 350f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void DefeatedRpc(FixedString64Bytes bossName, FixedString64Bytes killerName, Vector3 position)
        {
            GameEvents.RaiseBossDefeated(bossName.ToString(), killerName.ToString());
            Sfx.Play(SfxId.Victory, 0.9f, 1f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RelicFxRpc(Vector3 position)
        {
            BossFx.Sound(SfxId.RelicPickup, position, 0.9f, 1f, 400f);
        }
    }
}
