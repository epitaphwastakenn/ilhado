using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class PoiDeadZone
    {
        public const string coreTable = "crate_core";
        public const string caseTable = "crate_deadzone";
        const float baseGap = 60f;
        const float tightGap = 26f;
        const float sleeperGap = 25f;

        public static void Build(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            b.Frame(site.info.position, site.yaw);
            b.MarkRound(Vector3.zero, 5f, Swatch.Poison);
            DeadzoneLibrary library = DeadzoneLibrary.instance;
            GameObject prefab = library != null ? library.SetFor(b.biome) : null;
            GameObject instance = b.Place(prefab, Vector3.zero, 0f);
            DeadzoneSet set = instance != null ? instance.GetComponent<DeadzoneSet>() : null;
            Deadzone.set = set;
            if (set == null) return;
            for (int i = 0; i < set.earth.Length; i++) b.terrain.DressEarth(set.earth[i]);
            for (int i = 0; i < set.crates.Length; i++)
            {
                DeadzoneSet.Spot spot = set.crates[i];
                owner.AddCrateSpot(b.poiIndex, b.World(spot.position), b.yaw + CrateYaw(set, spot), false, spot.kind == "nucleo" ? coreTable : caseTable);
            }
            for (int i = 0; i < set.rooms.Length; i++)
            {
                DeadzoneSet.Spot room = set.rooms[i];
                owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = LootTag.Deadzone, center = b.World(room.position), yaw = b.yaw + room.yaw, half = new Vector2(room.size.x * 0.5f, room.size.z * 0.5f), spots = Mathf.RoundToInt(room.size.y) });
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
            owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = LootTag.Deadzone, center = site.info.position, yaw = site.yaw, half = new Vector2(site.info.radius * 0.86f, site.info.radius * 0.86f), spots = 14, outdoor = true });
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
