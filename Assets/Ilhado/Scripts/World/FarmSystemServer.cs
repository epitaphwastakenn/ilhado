using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class FarmSystem
    {
        const float tickStep = 1f;
        const float idleDays = 1.2f;
        const float fieldShare = 0.34f;
        const float fieldReach = 0.95f;
        const float machineShare = 0.14f;
        const int bale = 20;

        sealed class Plot
        {
            public float growth;
            public float water;
            public float idle;
        }

        readonly List<Plot> plots = new List<Plot>();
        readonly Dictionary<string, float> hopper = new Dictionary<string, float>();
        readonly Dictionary<ulong, float> lastCut = new Dictionary<ulong, float>();
        VehicleHarvester hopperOwner;
        double lastClock = -1d;
        float nextTick;
        float nextFlush;
        float bedCheck;
        int roofTurn;
        ushort lastId;

        public static double worldClock => Game.world != null ? Game.world.day.Value + Game.world.cycleTime / (double)Mathf.Max(1f, Game.world.cycleLength) : 0d;

        void StartServer()
        {
            plots.Clear();
            lastClock = -1d;
            bedCheck = Time.time + 4f;
            if (Game.save == null) return;
            Game.save.capturing += Capture;
            Game.save.restored += Restore;
        }

        void StopServer()
        {
            plots.Clear();
            hopper.Clear();
            if (Game.save == null) return;
            Game.save.capturing -= Capture;
            Game.save.restored -= Restore;
        }

        void Capture(WorldSave save)
        {
            save.crops = new List<CropSave>(tiles.Count);
            for (int i = 0; i < tiles.Count && i < plots.Count; i++)
            {
                FarmTileState tile = tiles[i];
                CropPlant plant = tile.plant;
                save.crops.Add(new CropSave { spot = tile.spot, tilt = tile.tilt, yaw = tile.yaw, crop = plant != null ? plant.id : string.Empty, growth = plots[i].growth, water = plots[i].water, rich = tile.Has(FarmMark.Rich), bed = tile.Has(FarmMark.Bed), bites = tile.bites });
            }
        }

        void Restore(WorldSave save)
        {
            if (!IsServer || save.crops == null) return;
            tiles.Clear();
            plots.Clear();
            for (int i = 0; i < save.crops.Count && i < mostTiles; i++)
            {
                CropSave kept = save.crops[i];
                if (kept == null) continue;
                int crop = IndexOf(kept.crop);
                var tile = new FarmTileState { id = NextId(), spot = kept.spot, yaw = kept.yaw, crop = (byte)crop, bites = (byte)Mathf.Clamp(kept.bites, 0, FarmRules.mostBites) };
                tile.Lean(kept.tilt);
                tile.Mark(FarmMark.Rich, kept.rich);
                tile.Mark(FarmMark.Bed, kept.bed);
                tile.Mark(FarmMark.Wet, kept.water > 0f);
                float growth = crop > 0 ? Mathf.Clamp01(kept.growth) : 0f;
                tile.grown = Percent(growth);
                tiles.Add(tile);
                plots.Add(new Plot { growth = growth, water = Mathf.Clamp01(kept.water) });
            }
            bedCheck = Time.time + 12f;
            stale = true;
        }

        static int IndexOf(string id)
        {
            for (int i = 0; i < CropBook.all.Count; i++) if (CropBook.all[i].id == id) return i + 1;
            return 0;
        }

        static byte Percent(float growth) => growth >= 1f ? (byte)100 : (byte)(Mathf.FloorToInt(Mathf.Clamp01(growth) * 25f) * 4);

        ushort NextId()
        {
            do lastId = lastId == ushort.MaxValue ? (ushort)1 : (ushort)(lastId + 1);
            while (Slot(lastId) >= 0);
            return lastId;
        }

        int Slot(ushort id)
        {
            for (int i = 0; i < tiles.Count; i++) if (tiles[i].id == id) return i;
            return -1;
        }

        static WeatherKind Sky()
        {
            WeatherSystem weather = WeatherSystem.instance;
            return weather != null && weather.isLive ? weather.now.Value.kind : WeatherKind.Clear;
        }

        void ServerTick()
        {
            if (plots.Count != tiles.Count) return;
            FlushHopper();
            if (Time.time < nextTick) return;
            nextTick = Time.time + tickStep;
            double clock = worldClock;
            float days = lastClock < 0d ? 0f : Mathf.Clamp((float)(clock - lastClock), 0f, 3f);
            lastClock = clock;
            if (Time.time >= bedCheck)
            {
                bedCheck = Time.time + 3f;
                MatchBeds();
            }
            if (tiles.Count == 0) return;
            WeatherKind sky = Sky();
            bool rain = sky == WeatherKind.Rain || sky == WeatherKind.Storm;
            bool frost = sky == WeatherKind.Snow || sky == WeatherKind.Blizzard;
            bool scorch = sky == WeatherKind.Heat || sky == WeatherKind.Sandstorm;
            int map = mapIndex;
            int looked = Mathf.Min(tiles.Count, 1 + tiles.Count / 20);
            for (int i = 0; i < looked; i++)
            {
                roofTurn = (roofTurn + 1) % tiles.Count;
                if (!Inspect(roofTurn)) return;
            }
            for (int i = tiles.Count - 1; i >= 0; i--)
            {
                FarmTileState tile = tiles[i];
                Plot plot = plots[i];
                CropPlant plant = tile.plant;
                bool roofed = tile.Has(FarmMark.Roofed);
                if (plant == null)
                {
                    plot.idle += days;
                    if (!tile.Has(FarmMark.Bed) && plot.idle > idleDays)
                    {
                        Drop(i);
                        continue;
                    }
                }
                else plot.idle = 0f;
                float thirst = plant != null ? plant.thirst : 0.5f;
                bool wasWet = plot.water > 0f;
                float wetShare = days <= 0f ? 0f : Mathf.Clamp01(plot.water * thirst / days);
                if (rain && !roofed)
                {
                    plot.water = 1f;
                    wetShare = 1f;
                }
                else plot.water = Mathf.Max(0f, plot.water - days / Mathf.Max(0.05f, thirst) * (scorch && !roofed ? 1.6f : 1f));
                tile.Mark(FarmMark.Wet, plot.water > 0f);
                tile.Mark(FarmMark.Slow, plant != null && !roofed && (frost && plant.climate != CropClimate.Cold || scorch && !wasWet && plant.climate != CropClimate.Dry));
                if (plant != null && plot.growth < 1f && days > 0f)
                {
                    float wet = FarmRules.Pace(plant, map, tile.marks | FarmMark.Wet);
                    float dry = FarmRules.Pace(plant, map, tile.marks & ~FarmMark.Wet);
                    plot.growth = Mathf.Min(1f, plot.growth + days * Mathf.Lerp(dry, wet, wetShare));
                }
                tile.grown = plant != null ? Percent(plot.growth) : (byte)0;
                if (!tile.Equals(tiles[i])) tiles[i] = tile;
            }
            ServerPests();
        }

        bool Inspect(int index)
        {
            FarmTileState tile = tiles[index];
            if (!tile.Has(FarmMark.Bed) && FarmGround.Covered(tile.spot, tile.rotation))
            {
                Drop(index);
                return false;
            }
            bool roofed = FarmGround.Roofed(tile.spot) && Game.terrain != null && !Game.terrain.hasCeiling;
            if (roofed == tile.Has(FarmMark.Roofed)) return true;
            tile.Mark(FarmMark.Roofed, roofed);
            tiles[index] = tile;
            return true;
        }

        void Drop(int index)
        {
            tiles.RemoveAt(index);
            plots.RemoveAt(index);
        }

        void MatchBeds()
        {
            for (int i = tiles.Count - 1; i >= 0; i--)
            {
                if (tiles[i].Has(FarmMark.Bed) && !BedAt(tiles[i].spot)) Drop(i);
            }
            for (int b = 0; b < CropBed.all.Count; b++)
            {
                CropBed bed = CropBed.all[b];
                if (bed == null || !bed.isPlaced) continue;
                for (int k = 0; k < bed.count && tiles.Count < mostTiles; k++)
                {
                    Vector3 spot = bed.Spot(k);
                    if (HasTile(spot)) continue;
                    var tile = new FarmTileState { id = NextId(), spot = spot, yaw = bed.transform.eulerAngles.y };
                    tile.Mark(FarmMark.Bed, true);
                    tiles.Add(tile);
                    plots.Add(new Plot());
                }
            }
        }

        static bool BedAt(Vector3 spot)
        {
            for (int b = 0; b < CropBed.all.Count; b++)
            {
                CropBed bed = CropBed.all[b];
                if (bed == null || !bed.isPlaced || (bed.transform.position - spot).sqrMagnitude > 64f) continue;
                for (int k = 0; k < bed.count; k++) if ((bed.Spot(k) - spot).sqrMagnitude < 0.09f) return true;
            }
            return false;
        }

        bool HasTile(Vector3 spot)
        {
            for (int i = 0; i < tiles.Count; i++) if ((tiles[i].spot - spot).sqrMagnitude < 0.09f) return true;
            return false;
        }

        static bool Near(PlayerAgent player, Vector3 spot) => player != null && player.isAlive && player.inventory != null && (player.transform.position - spot).sqrMagnitude < FarmRules.serverReach * FarmRules.serverReach;

        [Rpc(SendTo.Server)]
        public void TillRpc(Vector3 aim, float yaw, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (!float.IsFinite(aim.x + aim.y + aim.z + yaw) || !Near(player, aim) || !FarmRules.IsHoe(player.inventory.heldItem)) return;
            if (tiles.Count >= mostTiles)
            {
                player.inventory.ServerNotify("Este mundo já tem roça demais.", true);
                return;
            }
            if (stale) Refresh();
            if (!Seek(aim, yaw, out Vector3 place, out float turn, out Vector2 tilt, out _)) return;
            var tile = new FarmTileState { id = NextId(), spot = place, yaw = turn };
            tile.Lean(tilt);
            tiles.Add(tile);
            plots.Add(new Plot());
            FxRpc(FarmFx.Till, place, rpcParams.Receive.SenderClientId);
        }

        [Rpc(SendTo.Server)]
        public void UprootRpc(ushort id, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            int slot = Slot(id);
            if (slot < 0 || !Near(player, tiles[slot].spot) || !FarmRules.IsHoe(player.inventory.heldItem)) return;
            FarmTileState tile = tiles[slot];
            if (tile.plant == null) return;
            FxRpc(FarmFx.Cut, tile.spot, rpcParams.Receive.SenderClientId);
            Empty(slot);
        }

        void Empty(int slot)
        {
            FarmTileState tile = tiles[slot];
            tile.crop = 0;
            tile.grown = 0;
            tile.bites = 0;
            tile.Mark(FarmMark.Rich, false);
            tile.Mark(FarmMark.Slow, false);
            plots[slot].growth = 0f;
            plots[slot].idle = 0f;
            tiles[slot] = tile;
        }

        [Rpc(SendTo.Server)]
        public void PlantRpc(ushort id, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            int slot = Slot(id);
            if (slot < 0 || !Near(player, tiles[slot].spot) || tiles[slot].crop != 0) return;
            CropPlant plant = FarmRules.SeedOf(player.inventory.heldItem);
            if (plant == null || !Plant(slot, plant, player)) return;
            FxRpc(FarmFx.Plant, tiles[slot].spot, rpcParams.Receive.SenderClientId);
        }

        bool Plant(int slot, CropPlant plant, PlayerAgent player)
        {
            FarmTileState tile = tiles[slot];
            if (!CropBook.GrowsIn(plant, mapIndex, tile.Has(FarmMark.Roofed)))
            {
                player.inventory.ServerNotify(plant.name + " não pega neste clima. Plante num canteiro com telhado.", true);
                return false;
            }
            if (stale) Refresh();
            if (plant.tree && TreeNear(tile.spot, tile.id))
            {
                player.inventory.ServerNotify("Árvore precisa de espaço: deixe um quadrado livre entre elas.", true);
                return false;
            }
            if (!player.inventory.ServerConsume(Game.items.IndexOf(plant.seed), 1)) return false;
            tile.crop = (byte)IndexOf(plant.id);
            tile.grown = 0;
            tile.bites = 0;
            plots[slot].growth = 0f;
            plots[slot].idle = 0f;
            tiles[slot] = tile;
            stale = true;
            return true;
        }

        [Rpc(SendTo.Server)]
        public void WaterRpc(Vector3 spot, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (!Near(player, spot) || !FarmRules.IsCan(player.inventory.heldItem)) return;
            ItemStack can = player.inventory.heldStack;
            if (FarmRules.CanLeft(can) <= 0) return;
            bool used = false;
            for (int i = 0; i < tiles.Count; i++)
            {
                FarmTileState tile = tiles[i];
                if ((tile.spot - spot).sqrMagnitude > FarmRules.waterRadius * FarmRules.waterRadius) continue;
                plots[i].water = 1f;
                used = true;
                if (tile.Has(FarmMark.Wet)) continue;
                tile.Mark(FarmMark.Wet, true);
                tiles[i] = tile;
            }
            if (!used) return;
            player.inventory.ServerSetHeldData((ushort)(can.data + 1));
            FxRpc(FarmFx.Water, spot, rpcParams.Receive.SenderClientId);
        }

        [Rpc(SendTo.Server)]
        public void FillCanRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || player.inventory == null || !FarmRules.IsCan(player.inventory.heldItem) || player.inventory.heldStack.data == 0 || !FarmGround.WaterAt(player)) return;
            player.inventory.ServerSetHeldData(0);
            FxRpc(FarmFx.Fill, player.transform.position + player.transform.forward, rpcParams.Receive.SenderClientId);
        }

        [Rpc(SendTo.Server)]
        public void EnrichRpc(ushort id, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            int slot = Slot(id);
            if (slot < 0 || !Near(player, tiles[slot].spot) || !FarmRules.IsManure(player.inventory.heldItem) || tiles[slot].Has(FarmMark.Rich)) return;
            if (!player.inventory.ServerConsume(Game.items.IndexOf(FarmRules.manure), 1)) return;
            FarmTileState tile = tiles[slot];
            tile.Mark(FarmMark.Rich, true);
            tiles[slot] = tile;
            FxRpc(FarmFx.Plant, tile.spot, rpcParams.Receive.SenderClientId);
        }

        [Rpc(SendTo.Server)]
        public void HarvestRpc(ushort id, bool again, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            int slot = Slot(id);
            if (slot < 0 || !Near(player, tiles[slot].spot) || !tiles[slot].ripe) return;
            FarmTileState tile = tiles[slot];
            CropPlant plant = tile.plant;
            Vector3 above = tile.spot + Vector3.up * 0.7f;
            ResourceSystem.GiveShown(player, plant.id, Yield(tile, plant), above);
            if (!plant.regrows || Random.value < 0.25f) ResourceSystem.GiveShown(player, plant.seed, Random.Range(plant.seeds.x, plant.seeds.y + 1), above + Vector3.up * 0.25f);
            int straw = Straw(plant);
            if (straw > 0) ResourceSystem.GiveShown(player, CropBook.hay, straw, above + Vector3.up * 0.5f);
            FxRpc(FarmFx.Harvest, tile.spot, ulong.MaxValue);
            Regrow(slot, plant);
            if (again && !plant.regrows) Plant(slot, plant, player);
        }

        [Rpc(SendTo.Server)]
        public void ReplantRpc(ushort id, string seed, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            int slot = Slot(id);
            CropPlant plant = CropBook.FromSeed(seed);
            if (slot < 0 || plant == null || !Near(player, tiles[slot].spot) || tiles[slot].crop != 0) return;
            if (Plant(slot, plant, player)) FxRpc(FarmFx.Plant, tiles[slot].spot, rpcParams.Receive.SenderClientId);
        }

        static int Yield(in FarmTileState tile, CropPlant plant) => Mathf.Max(1, Random.Range(plant.yield.x, plant.yield.y + 1) + (tile.Has(FarmMark.Rich) ? 1 : 0) + (FarmGround.PieceNear(tile.spot, "colmeia", 12f) ? 1 : 0) - tile.bites);

        static int Straw(CropPlant plant) => plant.id == CropBook.wheat ? Random.Range(1, 3) : plant.id == CropBook.corn || plant.id == CropBook.rice ? Random.Range(0, 2) : 0;

        void Regrow(int slot, CropPlant plant)
        {
            if (!plant.regrows)
            {
                Empty(slot);
                return;
            }
            FarmTileState tile = tiles[slot];
            float growth = Mathf.Clamp(1f - plant.again / plant.days, 0.56f, 0.96f);
            plots[slot].growth = growth;
            tile.grown = Percent(growth);
            tile.bites = 0;
            tile.Mark(FarmMark.Rich, false);
            tiles[slot] = tile;
        }

        void ServerReapTile(ushort id, VehicleHarvester machine)
        {
            int slot = Slot(id);
            if (slot < 0 || !tiles[slot].ripe) return;
            FarmTileState tile = tiles[slot];
            CropPlant plant = tile.plant;
            Load(machine, plant.id, Yield(tile, plant));
            if (!plant.regrows) Load(machine, plant.seed, plant.seeds.x);
            int straw = Straw(plant);
            if (straw > 0) Load(machine, CropBook.hay, straw);
            FxRpc(FarmFx.Cut, tile.spot, ulong.MaxValue);
            Regrow(slot, plant);
            stale = true;
        }

        public static void ReapField(VehicleHarvester machine)
        {
            FarmSystem system = instance;
            for (int i = 0; i < CropField.taken.Length; i++)
            {
                int count = CropField.taken[i];
                CropField.taken[i] = 0;
                if (count == 0 || system == null || !system.IsServer) continue;
                string id = CropField.ItemOf((CropKind)i);
                system.Load(machine, id, count * machineShare);
                if (id == CropBook.wheat) system.Load(machine, CropBook.hay, count * machineShare * 0.4f);
            }
        }

        void Load(VehicleHarvester machine, string id, float amount)
        {
            hopperOwner = machine;
            hopper.TryGetValue(id, out float held);
            hopper[id] = held + amount;
        }

        void FlushHopper()
        {
            if (hopper.Count == 0 || Time.time < nextFlush) return;
            nextFlush = Time.time + 1.5f;
            PlayerAgent driver = hopperOwner != null ? hopperOwner.driver : null;
            bool parked = driver == null;
            foreach (string id in new List<string>(hopper.Keys))
            {
                int whole = Mathf.FloorToInt(hopper[id]);
                if (whole < (parked ? 1 : bale / 4)) continue;
                hopper[id] -= whole;
                if (hopper[id] < 0.05f || parked) hopper.Remove(id);
                if (driver != null) ResourceSystem.GiveShown(driver, id, whole, hopperOwner.transform.position + Vector3.up * 3f);
                else if (hopperOwner != null) WorldItem.ServerSpawn(Game.items.Create(id, whole), hopperOwner.transform.position - hopperOwner.transform.forward * 5f + Vector3.up);
            }
        }

        [Rpc(SendTo.Server)]
        public void PickFieldRpc(Vector3 spot, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Game.FindPlayer(sender);
            if (!float.IsFinite(spot.x + spot.y + spot.z) || !Near(player, spot)) return;
            if (lastCut.TryGetValue(sender, out float when) && Time.time - when < 0.25f) return;
            lastCut[sender] = Time.time;
            System.Array.Clear(CropField.taken, 0, CropField.taken.Length);
            int cut = CropField.Pick(spot, fieldReach);
            if (cut == 0) return;
            for (int i = 0; i < CropField.taken.Length; i++)
            {
                int count = CropField.taken[i];
                CropField.taken[i] = 0;
                if (count == 0) continue;
                CropPlant plant = CropBook.Find(CropField.ItemOf((CropKind)i));
                if (plant == null) continue;
                ResourceSystem.GiveShown(player, plant.id, Mathf.Max(1, Mathf.RoundToInt(count * fieldShare)), spot + Vector3.up * 0.7f);
                if (Random.value < 0.4f) ResourceSystem.GiveShown(player, plant.seed, 1, spot + Vector3.up);
                if (plant.id == CropBook.wheat && Random.value < 0.35f) ResourceSystem.GiveShown(player, CropBook.hay, 1, spot + Vector3.up * 1.2f);
            }
            FieldCutRpc(spot);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void FieldCutRpc(Vector3 spot)
        {
            if (!IsServer)
            {
                CropField.Pick(spot, fieldReach);
                System.Array.Clear(CropField.taken, 0, CropField.taken.Length);
            }
            ShowFx(FarmFx.Harvest, spot);
        }

        public static void ServerWildSeed(PlayerAgent player, Vector3 point)
        {
            if (Random.value > 0.5f) return;
            CropPlant plant = WildPlant(mapIndex);
            if (plant != null) ResourceSystem.GiveShown(player, plant.seed, 1, point);
        }

        static CropPlant WildPlant(int map)
        {
            float total = 0f;
            CropPlant chosen = null;
            for (int i = 0; i < CropBook.all.Count; i++)
            {
                CropPlant plant = CropBook.all[i];
                if (!CropBook.GrowsIn(plant, map, false)) continue;
                float weight = (plant.map == map ? 3f : 1f) * (plant.tree ? 0.35f : 1f) * (map == CropBook.caveMap && plant.map != map ? 0.4f : 1f);
                total += weight;
                if (Random.value * total < weight) chosen = plant;
            }
            return chosen;
        }

        public bool ServerPut(Vector3 spot, float yaw, string crop, float growth, float water)
        {
            if (!IsServer || tiles.Count >= mostTiles) return false;
            if (!FarmGround.Check(spot, yaw, out Vector3 place, out Vector2 tilt, out _) || HasTile(place)) return false;
            var tile = new FarmTileState { id = NextId(), spot = place, yaw = yaw, crop = (byte)IndexOf(crop), grown = Percent(growth) };
            tile.Lean(tilt);
            tile.Mark(FarmMark.Wet, water > 0f);
            tiles.Add(tile);
            plots.Add(new Plot { growth = growth, water = water });
            return true;
        }

        public void WaterAll()
        {
            for (int i = 0; IsServer && i < plots.Count; i++) plots[i].water = 1f;
        }

        public void ServerFill(ushort id, string crop, float growth)
        {
            int slot = Slot(id);
            if (!IsServer || slot < 0) return;
            FarmTileState tile = tiles[slot];
            tile.crop = (byte)IndexOf(crop);
            tile.grown = Percent(growth);
            tile.bites = 0;
            plots[slot].growth = growth;
            tiles[slot] = tile;
            stale = true;
        }
    }
}
