using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class TreasureSystem
    {
        const string corpseId = "zumbi";
        const float attachmentChance = 0.2f;
        const float modChance = 0.12f;
        const float corpseSeconds = 90f;

        static readonly Vector2Int coins = new Vector2Int(65, 100);
        static readonly (string id, float weight)[] guns = { ("escopeta_pump", 2.4f), ("smg", 2.2f), ("rifle_patrulha", 2f), ("carabina_sks", 1.6f), ("rifle_caca", 1.4f), ("fuzil_ak", 0.5f), ("awp", 0.35f) };
        static readonly (string id, int low, int high, float weight)[] goods = { ("kit_medico", 1, 2, 3f), ("granada", 1, 3, 2.4f), ("colete_policia", 1, 1, 2f), ("capacete", 1, 1, 1.6f), ("mochila_militar", 1, 1, 1.4f), ("polvora", 8, 16, 2f), ("analgesico", 2, 3, 1.6f), ("oculos_aviador", 1, 1, 0.8f), ("facao", 1, 1, 1f) };
        static readonly string[] fittings = { "mira_holografica", "mira_2x", "luneta", "supressor", "freio_de_boca", "empunhadura_vertical", "empunhadura_angular" };
        static readonly string[] charms = { "mod_ricochete", "mod_perfurante", "mod_pente_sortudo", "mod_sorte", "mod_vampiro", "mod_coracao" };

        void ServerUpdate()
        {
            WorldState world = Game.world;
            if (world == null || !world.contentReady || !Belongs()) return;
            if (dice == null) dice = new System.Random(WorldNoise.Combine(world.seed.Value, Environment.TickCount));
            if (!restored)
            {
                restored = true;
                Restore();
            }
            TickAmbushes();
            tick -= Time.deltaTime;
            if (tick > 0f) return;
            tick = 0.5f;
            chests.RemoveAll(chest => chest == null || !chest.IsSpawned);
            if (!world.isNight && world.day.Value > tideDay) ServerTide(world.day.Value);
            ServerReadMaps();
            ServerWatchPits();
        }

        public void ServerTide(int day)
        {
            tideDay = day;
            if (bottles.Count >= bottleLimit) return;
            int washed = 0;
            string where = string.Empty;
            for (int i = 0; i < bottlesPerTide; i++)
            {
                taken.Clear();
                for (int b = 0; b < bottles.Count; b++) taken.Add(bottles[b].position);
                if (!TreasureSpots.FindBottle(dice, taken, out Vector3 spot, out float yaw)) break;
                bottles.Add(new TreasureBottleState { id = TakeId(), position = spot, yaw = yaw });
                washed++;
                string near = TreasureHint.Near(spot);
                if (near.Length > 0) where += (where.Length > 0 ? " e " : string.Empty) + near;
            }
            if (washed > 0 && Game.chat != null) Game.chat.ServerAnnounce((washed == 1 ? "A maré deixou uma garrafa na praia" : "A maré deixou garrafas na praia") + (where.Length > 0 ? ": " + where + "." : "."));
        }

        ushort TakeId()
        {
            ushort id = nextId;
            nextId = (ushort)(nextId >= ushort.MaxValue - 1 ? 1 : nextId + 1);
            return id;
        }

        void CollectTaken(ushort except)
        {
            taken.Clear();
            for (int i = 0; i < pits.Count; i++) if (pits[i].id != except) taken.Add(pits[i].position);
            for (int i = 0; i < chests.Count; i++) if (chests[i] != null) taken.Add(chests[i].transform.position);
        }

        float buryAgain;

        public ushort ServerBury(Vector3 from)
        {
            if (Time.time < buryAgain) return 0;
            CollectTaken(0);
            if (!TreasureSpots.FindPit(dice, from, taken, out Vector3 spot, out float yaw))
            {
                buryAgain = Time.time + 30f;
                Debug.LogWarning("[Tesouro] Nenhum lugar livre para enterrar.");
                return 0;
            }
            ushort id = TakeId();
            pits.Add(new TreasurePitState { id = id, position = spot, yaw = yaw });
            return id;
        }

        void ServerReadMaps()
        {
            ushort map = Game.items != null ? Game.items.IndexOf(itemId) : (ushort)0;
            if (map == 0) return;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || player.inventory == null || player.inventory.model == null) continue;
                foreach ((ItemLocation at, ItemStack stack) in Maps(player.inventory.model, map))
                {
                    if (stack.data == 0 || stack.data >= nextId)
                    {
                        ushort id = ServerBury(player.transform.position);
                        if (id != 0) player.inventory.model.TrySetData(at, id);
                        break;
                    }
                    if (IndexOf(stack.data) >= 0) continue;
                    player.inventory.model.Take(at, 1, out ItemStack faded);
                    player.inventory.ServerNotify("A tinta do mapa sumiu. Alguém já cavou esse tesouro.", true);
                    break;
                }
            }
        }

        void ServerWatchPits()
        {
            if (pits.Count == 0) return;
            checkedPit = (checkedPit + 1) % pits.Count;
            TreasurePitState pit = pits[checkedPit];
            if (pit.risen || TreasureSpots.PitFits(pit.position)) return;
            CollectTaken(pit.id);
            if (!TreasureSpots.FindPit(dice, pit.position, taken, out Vector3 spot, out float yaw)) return;
            progress.Remove(pit.id);
            pits[checkedPit] = new TreasurePitState { id = pit.id, position = spot, yaw = yaw };
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) if (players[i] != null && players[i].IsSpawned && players[i].inventory != null && Holds(players[i], pit.id)) players[i].inventory.ServerNotify("O X do seu mapa mudou de lugar. Construíram em cima do antigo.", false);
        }

        TreasureChest ServerSpawnChest(ushort id, Vector3 position, float yaw, bool old)
        {
            TreasureLibrary library = TreasureLibrary.instance;
            if (library == null || library.chest == null) return null;
            GameObject spawned = Instantiate(library.chest, position, Quaternion.Euler(0f, yaw, 0f));
            var chest = spawned.GetComponent<TreasureChest>();
            chest.pit = id;
            chest.old = old;
            chest.NetworkObject.Spawn(true);
            chests.Add(chest);
            return chest;
        }

        void ServerRaise(ushort id, Vector3 position, float yaw)
        {
            TreasureChest chest = ServerSpawnChest(id, position, yaw, false);
            if (chest != null) chest.Fill(RollLoot());
        }

        public static List<ItemStack> RollLoot()
        {
            var result = new List<ItemStack> { new ItemStack(Game.items.IndexOf("coin"), Random.Range(coins.x, coins.y + 1)) };
            var gunTable = ScriptableObject.CreateInstance<LootTable>();
            gunTable.rolls = Vector2Int.one;
            gunTable.entries = Array.ConvertAll(guns, gun => new LootEntry { item = Game.items.Find(gun.id), weight = gun.weight });
            gunTable.Roll(result, 0f);
            var goodTable = ScriptableObject.CreateInstance<LootTable>();
            goodTable.rolls = new Vector2Int(2, 3);
            goodTable.entries = Array.ConvertAll(goods, good => new LootEntry { item = Game.items.Find(good.id), min = good.low, max = good.high, weight = good.weight });
            goodTable.Roll(result, 0f);
            if (Random.value < attachmentChance) result.Add(Game.items.Create(fittings[Random.Range(0, fittings.Length)]));
            if (Random.value < modChance) result.Add(Game.items.Create(charms[Random.Range(0, charms.Length)]));
            Destroy(gunTable);
            Destroy(goodTable);
            result.RemoveAll(stack => stack.isEmpty);
            return result;
        }

        public void ServerOpened(TreasureChest chest, PlayerAgent player)
        {
            int index = IndexOf(chest.pit);
            if (index >= 0) pits.RemoveAt(index);
            ushort map = Game.items.IndexOf(itemId);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] == null || !players[i].IsSpawned || players[i].inventory == null) continue;
                foreach ((ItemLocation at, ItemStack stack) in Maps(players[i].inventory.model, map))
                {
                    if (stack.data != chest.pit) continue;
                    players[i].inventory.model.Take(at, 1, out ItemStack used);
                    break;
                }
            }
            bool night = Game.world != null && Game.world.isNight;
            float roll = forcedAmbush >= 0f ? forcedAmbush : Random.value;
            if (night || roll < 0.5f) ServerAmbush(chest.transform.position, player);
        }

        void ServerAmbush(Vector3 center, PlayerAgent prey)
        {
            var ambush = new Ambush { center = center, prey = prey, at = Time.time + 1.1f };
            int count = Random.Range(2, 4);
            float turn = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                for (int attempt = 0; attempt < 8; attempt++)
                {
                    Vector3 spot = center + Quaternion.Euler(0f, turn + i * 360f / count + attempt * 17f, 0f) * Vector3.forward * Random.Range(3.4f, 4.6f);
                    spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                    if (Mathf.Abs(spot.y - center.y) > 2.2f || prey != null && BossBase.PlanarDistance(spot, prey.transform.position) < 1.6f) continue;
                    ambush.spots.Add(spot);
                    UnearthRpc(spot);
                    break;
                }
            }
            ambushes.Add(ambush);
        }

        void TickAmbushes()
        {
            for (int i = ambushes.Count - 1; i >= 0; i--)
            {
                Ambush ambush = ambushes[i];
                if (Time.time < ambush.at) continue;
                ambushes.RemoveAt(i);
                if (Game.enemies == null) continue;
                for (int s = 0; s < ambush.spots.Count; s++)
                {
                    PlayerAgent prey = ambush.prey != null && ambush.prey.IsSpawned && ambush.prey.isAlive ? ambush.prey : null;
                    Enemy corpse = Game.enemies.ServerSpawnGuest(corpseId, ambush.spots[s], prey, corpseSeconds);
                    if (corpse != null && corpse.TryGetComponent(out EnemyBehaviourZombie zombie)) zombie.ServerUnearth();
                    UnearthRpc(ambush.spots[s]);
                }
            }
        }

        void Restore()
        {
            string json = Game.save != null && Game.save.current != null ? Game.save.current.treasureState : null;
            if (string.IsNullOrEmpty(json)) return;
            TreasureSave saved = null;
            try
            {
                saved = JsonUtility.FromJson<TreasureSave>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Tesouro] Estado inválido no save: " + exception.Message);
            }
            if (saved == null) return;
            nextId = (ushort)Mathf.Clamp(saved.nextId, 1, ushort.MaxValue - 1);
            tideDay = saved.tideDay;
            foreach (TreasureSpotSave bottle in saved.bottles) if (TreasureSpots.BottleFits(bottle.position)) bottles.Add(new TreasureBottleState { id = (ushort)bottle.id, position = bottle.position, yaw = bottle.yaw });
            foreach (TreasureSpotSave pit in saved.pits)
            {
                pits.Add(new TreasurePitState { id = (ushort)pit.id, position = pit.position, yaw = pit.yaw, dug = (byte)Mathf.Clamp(pit.dug, 0, 100), risen = pit.risen });
                if (!pit.risen && pit.dug > 0) progress[(ushort)pit.id] = pit.dug / 100f;
            }
            foreach (TreasureChestSave entry in saved.chests)
            {
                TreasureChest chest = ServerSpawnChest((ushort)entry.id, entry.position, entry.yaw, true);
                if (chest == null) continue;
                chest.ServerRestore(entry.items);
                chest.opened.Value = entry.opened;
            }
        }

        void OnCapturing(WorldSave save)
        {
            if (save == null || !restored) return;
            var state = new TreasureSave { nextId = nextId, tideDay = tideDay };
            for (int i = 0; i < bottles.Count; i++) state.bottles.Add(new TreasureSpotSave { id = bottles[i].id, position = bottles[i].position, yaw = bottles[i].yaw });
            for (int i = 0; i < pits.Count; i++) state.pits.Add(new TreasureSpotSave { id = pits[i].id, position = pits[i].position, yaw = pits[i].yaw, dug = pits[i].dug, risen = pits[i].risen });
            for (int i = 0; i < chests.Count; i++)
            {
                TreasureChest chest = chests[i];
                if (chest == null || !chest.IsSpawned || chest.opened.Value && chest.EnsureGrid().isEmpty) continue;
                state.chests.Add(new TreasureChestSave { id = chest.pit, position = chest.transform.position, yaw = chest.transform.eulerAngles.y, opened = chest.opened.Value, items = chest.ServerCapture() });
            }
            save.treasureState = JsonUtility.ToJson(state);
        }
    }
}
