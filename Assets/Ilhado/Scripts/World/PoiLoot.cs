using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct PoiLootTop
    {
        public int poiIndex;
        public Vector3 center;
        public float yaw;
        public Vector2 half;
        public bool embedded;
        public bool rug;
    }

    public static class PoiLoot
    {
        const float roomArea = 6.4f;
        const float hallArea = 11f;

        public static void LootTop(this ItemFrame f, Vector3 center, float halfX, float halfZ) => AddTop(f, center, halfX, halfZ, false, false);

        public static void LootShelf(this ItemFrame f, Vector3 center, float halfX, float halfZ) => AddTop(f, center, halfX, halfZ, true, false);

        public static void LootRug(this ItemFrame f, float height, float halfX, float halfZ) => AddTop(f, new Vector3(0f, height, 0f), halfX, halfZ, false, true);

        static void AddTop(ItemFrame f, Vector3 center, float halfX, float halfZ, bool embedded, bool rug)
        {
            PoiBuild b = f.b;
            if (b.owner == null || b.poiIndex < 0 || b.lootless || halfX < 0.08f || halfZ < 0.08f) return;
            b.owner.AddLootTop(new PoiLootTop { poiIndex = b.poiIndex, center = b.World(f.At(center)), yaw = b.yaw + f.rotation.eulerAngles.y, half = new Vector2(halfX, halfZ), embedded = embedded, rug = rug });
        }

        public static void Building(PoiBuild b, BuildingPlan plan, BuildingSpec spec)
        {
            if (b.owner == null || b.poiIndex < 0) return;
            for (int side = 0; side < 4; side++)
            {
                List<WallHole> holes = plan.Side(side);
                for (int i = 0; i < holes.Count; i++)
                {
                    if (!holes[i].isDoor) continue;
                    float along = holes[i].center;
                    float x = side == 2 ? -plan.innerX : side == 3 ? plan.innerX : along;
                    float z = side == 0 ? plan.innerZ : side == 1 ? -plan.innerZ : along;
                    b.owner.AddLootDoor(b.World(new Vector3(x, plan.floorY, z)));
                }
            }
            for (int p = 0; p < plan.partitions.Count; p++)
            {
                PartitionPlan partition = plan.partitions[p];
                for (int i = 0; i < partition.holes.Count; i++)
                {
                    float along = partition.holes[i].center;
                    b.owner.AddLootDoor(b.World(partition.alongX ? new Vector3(along, plan.floorY, partition.at) : new Vector3(partition.at, plan.floorY, along)));
                }
            }
            PoiKind poi = b.site != null ? b.site.info.kind : PoiKind.Landmark;
            for (int i = 0; i < plan.rooms.Count; i++) Room(b, plan.rooms[i], plan.floorY, spec, poi);
        }

        static void Room(PoiBuild b, RoomPlan room, float floorY, BuildingSpec spec, PoiKind poi)
        {
            if (room.kind == RoomKind.Vestibule || poi == PoiKind.Trader) return;
            float area = room.width * room.depth;
            bool hall = room.kind == RoomKind.Warehouse || room.kind == RoomKind.Barn || room.kind == RoomKind.Nave;
            int spots = Mathf.Clamp(Mathf.RoundToInt(area / (hall ? hallArea : roomArea)), 2, room.kind == RoomKind.Nave ? 5 : 10);
            if (room.kind == RoomKind.Armory) spots = 7;
            Vector3 center = b.World(new Vector3((room.x0 + room.x1) * 0.5f, floorY, (room.z0 + room.z1) * 0.5f));
            var half = new Vector2(room.width * 0.5f, room.depth * 0.5f);
            bool dwelling = spec.kind == BuildingKind.House || poi == PoiKind.Town || poi == PoiKind.Village && Mathf.Abs(Hash(b.origin)) % 3 != 0;
            if (room.kind == RoomKind.Studio && dwelling && !spec.military)
            {
                spots = Mathf.Max(3, spots);
                Add(b, LootTag.Bedroom, center, half, spots - spots / 3 * 2);
                Add(b, LootTag.Kitchen, center, half, spots / 3);
                Add(b, LootTag.Living, center, half, spots / 3);
                return;
            }
            Add(b, TagFor(b, room.kind, spec, poi), center, half, spots);
        }

        static void Add(PoiBuild b, LootTag tag, Vector3 center, Vector2 half, int spots)
        {
            b.owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = tag, center = center, yaw = b.yaw, half = half, spots = spots });
        }

        public static LootTag TagFor(PoiBuild b, RoomKind room, BuildingSpec spec, PoiKind poi)
        {
            if (spec.military) return room == RoomKind.Warehouse || room == RoomKind.Shed ? LootTag.Garage : LootTag.Military;
            switch (room)
            {
                case RoomKind.Kitchen: return LootTag.Kitchen;
                case RoomKind.Bedroom: return LootTag.Bedroom;
                case RoomKind.Living: return LootTag.Living;
                case RoomKind.Studio: return LootTag.Hunting;
                case RoomKind.Shop:
                case RoomKind.Storage: return spec.loot != LootTag.General ? spec.loot : spec.kind == BuildingKind.Station || spec.width > 12f ? LootTag.Market : ShopFallback(b);
                case RoomKind.Bar: return LootTag.Bar;
                case RoomKind.Nave: return LootTag.Church;
                case RoomKind.Lobby:
                case RoomKind.Corridor:
                case RoomKind.Lockers: return LootTag.Police;
                case RoomKind.Armory: return LootTag.Armory;
                case RoomKind.Garage: return LootTag.Garage;
                case RoomKind.Office: return spec.kind == BuildingKind.Police || spec.kind == BuildingKind.PoliceStation ? LootTag.Police : spec.kind == BuildingKind.Clinic ? LootTag.Pharmacy : LootTag.Office;
                case RoomKind.Cells: return LootTag.Police;
                case RoomKind.Ward: return LootTag.Pharmacy;
                case RoomKind.Barracks:
                case RoomKind.Command: return LootTag.Military;
                case RoomKind.Barn: return LootTag.Farm;
                case RoomKind.Warehouse: return LootTag.Garage;
                case RoomKind.Hut: return LootTag.Fishing;
                case RoomKind.Shed: return poi == PoiKind.Farm ? LootTag.Farm : poi == PoiKind.FishingCamp ? LootTag.Fishing : LootTag.Tools;
                default: return LootTag.General;
            }
        }

        static LootTag ShopFallback(PoiBuild b)
        {
            switch (Mathf.Abs(Hash(b.origin)) % 6)
            {
                case 0:
                case 1:
                case 2: return LootTag.Market;
                case 3: return LootTag.Clothing;
                case 4: return LootTag.Tools;
                default: return LootTag.Pharmacy;
            }
        }

        public static void Outdoor(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            LootTag tag = LootTag.Outdoor;
            int spots;
            switch (site.info.kind)
            {
                case PoiKind.Town:
                    spots = 42;
                    break;
                case PoiKind.Village:
                    spots = 18;
                    break;
                case PoiKind.Farm:
                    tag = LootTag.Farm;
                    spots = 9;
                    break;
                case PoiKind.Airfield:
                case PoiKind.Military:
                    tag = LootTag.Military;
                    spots = 12;
                    break;
                case PoiKind.BossArena:
                    tag = LootTag.Military;
                    spots = 5;
                    break;
                case PoiKind.Camp:
                    tag = LootTag.Camp;
                    spots = 9;
                    break;
                case PoiKind.SurvivorCamp:
                    tag = LootTag.Camp;
                    spots = 10;
                    break;
                case PoiKind.FishingCamp:
                    tag = LootTag.Fishing;
                    spots = 6;
                    break;
                case PoiKind.Outpost:
                    tag = site.layout == "mercado" ? LootTag.Market : site.layout == "torre" ? LootTag.Camp : LootTag.Tools;
                    spots = 9;
                    break;
                case PoiKind.GasStation:
                    tag = LootTag.Garage;
                    spots = 6;
                    break;
                case PoiKind.Trader: return;
                default:
                    spots = 5;
                    break;
            }
            float reach = Mathf.Max(6f, site.info.radius * 0.92f);
            owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = tag, center = site.info.position, yaw = site.yaw, half = new Vector2(reach, reach), spots = spots, outdoor = true });
        }

        public static void ThinCrates(List<PoiCrateSpot> crates, List<PoiSite> sites, int seed, List<PoiCrateSpot> removed)
        {
            removed.Clear();
            var ranked = new List<KeyValuePair<int, int>>(crates.Count);
            for (int i = 0; i < crates.Count; i++) ranked.Add(new KeyValuePair<int, int>(Rank(crates[i], seed), i));
            ranked.Sort((a, c) => a.Key != c.Key ? a.Key.CompareTo(c.Key) : a.Value.CompareTo(c.Value));
            var kept = new Dictionary<int, int>();
            var stay = new bool[crates.Count];
            for (int i = 0; i < ranked.Count; i++)
            {
                int index = ranked[i].Value;
                PoiCrateSpot crate = crates[index];
                if (crate.table != null || crate.poiIndex < 0 || crate.poiIndex >= sites.Count)
                {
                    stay[index] = true;
                    continue;
                }
                if (IsCave(crate, sites))
                {
                    stay[index] = Chance(crate.position, seed, 40);
                    continue;
                }
                kept.TryGetValue(crate.poiIndex, out int count);
                if (count >= Limit(sites[crate.poiIndex].info, seed)) continue;
                kept[crate.poiIndex] = count + 1;
                stay[index] = true;
            }
            int write = 0;
            for (int i = 0; i < stay.Length; i++)
            {
                if (stay[i]) crates[write++] = crates[i];
                else removed.Add(crates[i]);
            }
            crates.RemoveRange(write, crates.Count - write);
        }

        public static bool IsCave(PoiCrateSpot crate, IReadOnlyList<PoiSite> sites)
        {
            if (crate.poiIndex < 0 || crate.poiIndex >= sites.Count) return true;
            PoiInfo info = sites[crate.poiIndex].info;
            float dx = crate.position.x - info.position.x;
            float dz = crate.position.z - info.position.z;
            float reach = info.radius + 18f;
            return dx * dx + dz * dz > reach * reach;
        }

        static int Limit(PoiInfo info, int seed)
        {
            switch (info.kind)
            {
                case PoiKind.Airfield: return 5;
                case PoiKind.Military: return 3;
                case PoiKind.Town:
                case PoiKind.BossArena: return 2;
                case PoiKind.Village:
                case PoiKind.Farm:
                case PoiKind.Camp:
                case PoiKind.Outpost:
                case PoiKind.Landmark: return 1;
                case PoiKind.Trader: return 0;
                default: return Chance(info.position, seed, 35) ? 1 : 0;
            }
        }

        static int Rank(PoiCrateSpot crate, int seed) => (crate.military ? 0 : 1 << 24) + (int)((uint)WorldNoise.Combine(seed, Hash(crate.position)) % 1000003u);

        static bool Chance(Vector3 position, int seed, int percent) => (uint)WorldNoise.Combine(seed, Hash(position)) % 100u < percent;

        public static int Hash(Vector3 position) => WorldNoise.Combine(Mathf.RoundToInt(position.x * 2f), Mathf.RoundToInt(position.z * 2f));
    }
}
