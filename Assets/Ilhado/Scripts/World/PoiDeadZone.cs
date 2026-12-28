using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class PoiDeadZone
    {
        public const string coreTable = "crate_core";
        public const string caseTable = "crate_deadzone";
        public const string districtTable = "crate_district";
        public const string secretTable = "crate_secreto_";
        const float baseGap = 60f;
        const float tightGap = 26f;
        const float sleeperGap = 25f;
        const float annexBaseGap = 34f;
        const float annexAltarGap = 40f;

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            DeadzoneLibrary library = DeadzoneLibrary.instance;
            if (site.layout == TerrainGenerator.annexLayout)
            {
                GameObject[] districts = library != null ? library.PlacesFor(b.biome).districts : null;
                if (districts == null || site.theme < 0 || site.theme >= districts.Length) yield break;
                Furnish(b, owner, districts[site.theme], site.info.position, site.yaw, site.info.radius + 16f);
                yield break;
            }
            b.Frame(site.info.position, site.yaw);
            b.MarkRound(Vector3.zero, 5f, Swatch.Poison);
            GameObject prefab = library != null ? library.SetFor(b.biome) : null;
            Furnish(b, owner, prefab, site.info.position, site.yaw, DeadzoneGround.radius);
            yield return LoadPause.slice;
            bool wide = Deadzone.wide;
            if (!wide) yield break;
            IReadOnlyList<DeadzoneDistrict> places = b.terrain.deadzoneDistricts;
            for (int i = 0; i < places.Count; i++)
            {
                Furnish(b, owner, places[i].prefab, places[i].position, places[i].yaw, places[i].flat + 6f);
                yield return LoadPause.slice;
            }
            yield return LoadPause.Run(DeadzoneLitter.Scatter(b, site, library.PlacesFor(b.biome)));
            b.Frame(site.info.position, site.yaw);
        }

        static void Furnish(PoiBuild b, PoiGenerator owner, GameObject prefab, Vector3 position, float yaw, float reach)
        {
            b.Frame(position, yaw);
            GameObject instance = b.Place(prefab, Vector3.zero, 0f);
            DeadzoneSet set = instance != null ? instance.GetComponent<DeadzoneSet>() : null;
            if (set == null) return;
            b.terrain.Hold(instance.GetComponent<DeadzoneAtmosphere>());
            Deadzone.Adopt(set, position, yaw, reach);
            DeadzoneAtmosphere.Join(set);
            for (int i = 0; i < set.earth.Length; i++) b.terrain.DressEarth(set.earth[i]);
            for (int i = 0; i < set.crates.Length; i++)
            {
                DeadzoneSet.Spot spot = set.crates[i];
                owner.AddCrateSpot(b.poiIndex, b.World(spot.position), b.yaw + spot.yaw, false, TableOf(set, spot));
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
            for (int i = 0; i < set.leaves.Length; i++) Hang(b, owner, set.leaves[i]);
            for (int i = 0; i < set.fires.Length; i++)
            {
                GameObject fire = b.Place(owner.campfirePrefab, set.fires[i].position, set.fires[i].yaw);
                if (fire != null && fire.TryGetComponent(out PoiLamp lamp)) lamp.Belong(11f, 0f);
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

        static string TableOf(DeadzoneSet set, DeadzoneSet.Spot spot)
        {
            if (spot.kind == "nucleo") return coreTable;
            if (spot.kind == "medica") return "crate_pharmacy";
            if (spot.kind.StartsWith("secreto")) return secretTable + (spot.kind.Length > 8 ? spot.kind.Substring(8) : set.ToneOf(spot.position));
            return set != Deadzone.set && set.danger < 2 ? districtTable : caseTable;
        }

        static void Hang(PoiBuild b, PoiGenerator owner, DeadzoneSet.Spot leaf)
        {
            Quaternion facing = Quaternion.Euler(0f, leaf.yaw, 0f);
            Vector3 outward = facing * Vector3.forward;
            Vector3 along = facing * Vector3.right;
            float width = leaf.size.x;
            float height = leaf.size.y;
            bool clean = leaf.kind == "limpa";
            bool metal = clean || leaf.kind == "metal";
            bool wide = width > 1.45f;
            int doorway = owner.AddDoorway(new PoiDoorway { poiIndex = b.poiIndex, position = b.World(leaf.position), rotation = Quaternion.LookRotation(b.WorldDirection(outward), Vector3.up), width = width, height = height, military = metal, interior = true, airtight = clean });
            float leafWidth = wide ? width * 0.5f - PoiDoors.gap * 1.5f : width - PoiDoors.gap * 2f;
            for (int side = 0; side < (wide ? 2 : 1); side++)
            {
                Vector3 toward = side == 0 ? along : -along;
                Vector3 hinge = leaf.position - toward * (width * 0.5f - PoiDoors.gap) + Vector3.up * PoiDoors.gap;
                owner.AddDoorLeaf(new PoiDoorLeaf { doorway = doorway, hinge = b.World(hinge), along = b.WorldDirection(toward), outward = b.WorldDirection(outward), width = leafWidth, height = height - PoiDoors.gap * 2f, swatch = clean ? Swatch.LabWhite : metal ? Swatch.MetalPlateDark : Swatch.WoodDark, metal = metal, seal = wide ? PoiDoors.gap * 1.5f : 0f, strip = wide && side == 0 });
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

        public static int FreeRamp(IReadOnlyList<int> lengths, WorldSave save)
        {
            if (save == null) return lengths[0];
            AltarSaveList altars = !string.IsNullOrEmpty(save.altarState) ? JsonUtility.FromJson<AltarSaveList>(save.altarState) : null;
            for (int i = 0; i < lengths.Count; i++)
            {
                if (IsRampFree(lengths[i], save, altars)) return lengths[i];
            }
            return -2;
        }

        static bool IsRampFree(int length, WorldSave save, AltarSaveList altars)
        {
            const float structureRoom = 3f;
            const float altarRoom = 9f;
            for (int i = 0; i < save.structures.Count; i++)
            {
                if (Game.terrain.RampTouches(length, save.structures[i].position.x, save.structures[i].position.z, structureRoom)) return false;
            }
            for (int i = 0; altars != null && altars.altars != null && i < altars.altars.Count; i++)
            {
                if (Game.terrain.RampTouches(length, altars.altars[i].position.x, altars.altars[i].position.z, altarRoom)) return false;
            }
            return true;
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

        public static float FaceOpen(Vector3 position, float yaw)
        {
            const float quarterCost = 1.2f;
            const float backShare = 0.25f;
            float best = yaw;
            float most = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                float turned = yaw + (i == 1 ? 180f : i == 2 ? 90f : i == 3 ? 270f : 0f);
                Quaternion facing = Quaternion.Euler(0f, turned, 0f);
                float score = Room(position, facing * Vector3.back, facing * Vector3.right) - Room(position, facing * Vector3.forward, facing * Vector3.right) * backShare - (i > 1 ? quarterCost : 0f);
                if (score <= most + 0.05f) continue;
                most = score;
                best = turned;
            }
            return best;
        }

        static float Room(Vector3 position, Vector3 way, Vector3 side)
        {
            const float reach = 2.4f;
            const float step = 1f;
            float room = reach;
            for (int s = -1; s <= 1; s++)
            {
                for (int h = 0; h < 2; h++)
                {
                    Vector3 from = position + side * (s * 0.4f) + Vector3.up * (h == 0 ? 0.35f : 0.95f);
                    if (Physics.Raycast(from, way, out RaycastHit hit, reach, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) room = Mathf.Min(room, hit.distance);
                }
            }
            bool floor = Physics.Raycast(position + way * step + Vector3.up * 0.6f, Vector3.down, 1.1f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            return floor || room < step ? room : 0.2f;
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
