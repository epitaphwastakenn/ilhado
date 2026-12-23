using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class PoiDeadZone
    {
        public const string coreTable = "crate_core";
        public const string caseTable = "crate_deadzone";
        public const string districtTable = "crate_district";
        const float baseGap = 60f;
        const float tightGap = 26f;
        const float sleeperGap = 25f;
        const float annexBaseGap = 34f;
        const float annexAltarGap = 40f;

        public static void Build(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            DeadzoneLibrary library = DeadzoneLibrary.instance;
            if (site.layout == TerrainGenerator.annexLayout)
            {
                GameObject[] districts = library != null ? library.PlacesFor(b.biome).districts : null;
                if (districts == null || site.theme < 0 || site.theme >= districts.Length) return;
                Furnish(b, owner, districts[site.theme], site.info.position, site.yaw, site.info.radius + 16f);
                return;
            }
            b.Frame(site.info.position, site.yaw);
            b.MarkRound(Vector3.zero, 5f, Swatch.Poison);
            GameObject prefab = library != null ? library.SetFor(b.biome) : null;
            Furnish(b, owner, prefab, site.info.position, site.yaw, DeadzoneGround.radius);
            bool wide = Deadzone.wide;
            owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = LootTag.Deadzone, center = site.info.position, yaw = site.yaw, half = new Vector2(DeadzoneGround.radius * 0.86f, DeadzoneGround.radius * 0.86f), spots = 14, outdoor = true });
            if (!wide) return;
            IReadOnlyList<DeadzoneDistrict> places = b.terrain.deadzoneDistricts;
            for (int i = 0; i < places.Count; i++) Furnish(b, owner, places[i].prefab, places[i].position, places[i].yaw, places[i].flat + 6f);
            DeadzoneLitter.Scatter(b, site, library.PlacesFor(b.biome));
            b.Frame(site.info.position, site.yaw);
        }

        static void Furnish(PoiBuild b, PoiGenerator owner, GameObject prefab, Vector3 position, float yaw, float reach)
        {
            b.Frame(position, yaw);
            GameObject instance = b.Place(prefab, Vector3.zero, 0f);
            DeadzoneSet set = instance != null ? instance.GetComponent<DeadzoneSet>() : null;
            if (set == null) return;
            Deadzone.Adopt(set, position, yaw, reach);
            DeadzoneAtmosphere.Join(set);
            for (int i = 0; i < set.earth.Length; i++) b.terrain.DressEarth(set.earth[i]);
            for (int i = 0; i < set.crates.Length; i++)
            {
                DeadzoneSet.Spot spot = set.crates[i];
                owner.AddCrateSpot(b.poiIndex, b.World(spot.position), b.yaw + CrateYaw(set, spot), false, spot.kind == "nucleo" ? coreTable : set.flat > 0f && set.danger < 2 ? districtTable : caseTable);
            }
            for (int i = 0; i < set.rooms.Length; i++)
            {
                DeadzoneSet.Spot room = set.rooms[i];
                owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = RoomTag(room.kind), center = b.World(room.position), yaw = b.yaw + room.yaw, half = new Vector2(room.size.x * 0.5f, room.size.z * 0.5f), spots = Mathf.RoundToInt(room.size.y) });
            }
            for (int i = 0; i < set.tops.Length; i++)
            {
                DeadzoneSet.Spot top = set.tops[i];
                owner.AddLootTop(new PoiLootTop { poiIndex = b.poiIndex, center = b.World(top.position), yaw = b.yaw + top.yaw, half = new Vector2(top.size.x * 0.5f, top.size.z * 0.5f) });
            }
            for (int i = 0; i < set.solids.Length; i++) b.Obstacle(set.solids[i].position, set.solids[i].size.x);
            for (int i = 0; i < set.marks.Length; i++)
            {
                DeadzoneSet.Spot mark = set.marks[i];
                if (!System.Enum.TryParse(mark.kind, out Swatch swatch)) swatch = Swatch.ConcreteDark;
                if (mark.size.y > 0f) b.MarkRound(mark.position, mark.size.x * 0.5f, swatch);
                else b.Mark(mark.position, mark.size.x, mark.size.z, mark.yaw, swatch);
            }
        }

        static LootTag RoomTag(string kind) => !string.IsNullOrEmpty(kind) && System.Enum.TryParse(kind, out LootTag tag) ? tag : LootTag.Deadzone;

        public static int FreeAnnexes(IReadOnlyList<DeadzoneDistrict> spots, WorldSave save)
        {
            int mask = 0;
            AltarSaveList altars = save != null && !string.IsNullOrEmpty(save.altarState) ? JsonUtility.FromJson<AltarSaveList>(save.altarState) : null;
            for (int i = 0; i < spots.Count && i < 31; i++)
            {
                if (save == null || IsClear(spots[i], save) && !HasAltar(spots[i], altars)) mask |= 1 << i;
            }
            return mask;
        }

        public static int PlanMark(IReadOnlyList<DeadzoneDistrict> spots)
        {
            int mark = 17;
            for (int i = 0; i < spots.Count; i++) mark = WorldNoise.Combine(WorldNoise.Combine(mark, spots[i].host * 7919 + Mathf.RoundToInt(spots[i].flat * 10f)), Mathf.RoundToInt(spots[i].position.x) * 4099 + Mathf.RoundToInt(spots[i].position.z));
            return mark;
        }

        static bool HasAltar(DeadzoneDistrict spot, AltarSaveList list)
        {
            for (int i = 0; list != null && list.altars != null && i < list.altars.Count; i++)
            {
                if (Near(list.altars[i].position, spot.position, spot.flat + annexAltarGap)) return true;
            }
            return false;
        }

        static bool IsClear(DeadzoneDistrict spot, WorldSave save)
        {
            for (int i = 0; i < save.structures.Count; i++)
            {
                if (Near(save.structures[i].position, spot.position, spot.flat + annexBaseGap)) return false;
            }
            for (int i = 0; i < save.players.Count; i++)
            {
                if (Near(save.players[i].position, spot.position, spot.flat + sleeperGap)) return false;
            }
            for (int i = 0; i < save.vehicles.Count; i++)
            {
                if (Near(save.vehicles[i].position, spot.position, spot.flat + 6f)) return false;
            }
            for (int i = 0; i < save.bags.Count; i++)
            {
                if (Near(save.bags[i].position, spot.position, spot.flat + 6f)) return false;
            }
            return true;
        }

        static float CrateYaw(DeadzoneSet set, DeadzoneSet.Spot spot)
        {
            Vector3 toward = Vector3.zero;
            float nearest = 12f;
            for (int i = 0; i < set.rooms.Length; i++)
            {
                Vector3 offset = set.rooms[i].position - spot.position;
                if (Mathf.Abs(offset.y) > 2.5f) continue;
                offset.y = 0f;
                if (offset.magnitude >= nearest) continue;
                nearest = offset.magnitude;
                toward = offset;
            }
            bool outward = Vector3.Dot(Quaternion.Euler(0f, spot.yaw, 0f) * Vector3.forward, toward) < 0f;
            return outward ? spot.yaw : spot.yaw + 180f;
        }

        public static int FreeSlot(IReadOnlyList<Vector3> spots, WorldSave save)
        {
            int slot = FreeSlot(spots, save, baseGap);
            return slot >= 0 ? slot : FreeSlot(spots, save, tightGap);
        }

        static int FreeSlot(IReadOnlyList<Vector3> spots, WorldSave save, float gap)
        {
            for (int i = 0; i < spots.Count; i++)
            {
                if (save == null || IsFree(spots[i], save, gap)) return i;
            }
            return -2;
        }

        static bool IsFree(Vector3 spot, WorldSave save, float gap)
        {
            float reach = DeadzoneGround.radius + gap;
            for (int i = 0; i < save.structures.Count; i++)
            {
                if (Near(save.structures[i].position, spot, reach)) return false;
            }
            for (int i = 0; i < save.players.Count; i++)
            {
                if (Near(save.players[i].position, spot, DeadzoneGround.radius + sleeperGap)) return false;
            }
            return true;
        }

        static bool Near(Vector3 point, Vector3 spot, float reach)
        {
            float x = point.x - spot.x;
            float z = point.z - spot.z;
            return x * x + z * z < reach * reach;
        }
    }
}
