using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum VehicleGroup : byte
    {
        Ground,
        Combine,
        Helicopter,
        Armor,
        WarHelicopter,
        Jet,
        Boat
    }

    public partial class VehicleSystem
    {
        public const int cityLeast = 2;
        public const int cityMost = 4;
        const int roadLeast = 2;
        const int roadMost = 4;
        const int tractorMost = 2;
        const int truckMost = 1;
        const float helicopterChance = 0.5f;
        const float armorChance = 0.5f;
        const float warHelicopterChance = 0.5f;
        const float jetChance = 0.3f;

        public static VehicleGroup GroupOf(string kind)
        {
            switch (kind)
            {
                case "colheitadeira": return VehicleGroup.Combine;
                case "helicoptero": return VehicleGroup.Helicopter;
                case "apc":
                case "tanque":
                case PoiVehicles.launcher: return VehicleGroup.Armor;
                case "heli_militar":
                case "heli_carga": return VehicleGroup.WarHelicopter;
                case "f16":
                case "f18":
                case "b2": return VehicleGroup.Jet;
                case BoatBook.any:
                case BoatBook.row:
                case BoatBook.speed:
                case BoatBook.sail:
                case BoatBook.trawler:
                case BoatBook.ski: return VehicleGroup.Boat;
                default: return VehicleGroup.Ground;
            }
        }

        public static int LimitOf(VehicleGroup group) => group == VehicleGroup.Ground ? 9 : group == VehicleGroup.Boat ? boatMost : 1;

        public int CountAlive(VehicleGroup group)
        {
            int count = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                Vehicle live = entries[i].live;
                if (live != null && live.isRunnable && GroupOf(entries[i].kind) == group) count++;
            }
            return count;
        }

        void Plan()
        {
            IReadOnlyList<VehicleSpot> spots = Game.pois.vehicleSpots;
            int world = Game.terrain != null ? Game.terrain.seed & 0x7fffffff : 0;
            var groups = new List<Entry>[7];
            for (int i = 0; i < groups.Length; i++) groups[i] = new List<Entry>();
            for (int i = 0; i < spots.Count; i++)
            {
                if (GroupOf(spots[i].kind) == VehicleGroup.Boat) continue;
                string kind = KindFor(spots[i]);
                if (PrefabOf(kind) == null) kind = PrefabOf(spots[i].kind) != null ? spots[i].kind : null;
                if (kind != null) groups[(int)GroupOf(kind)].Add(new Entry { spot = spots[i], kind = kind });
            }
            for (int i = 0; i < groups.Length; i++) Shuffle(groups[i], world);
            List<Entry> ground = groups[(int)VehicleGroup.Ground];
            PlaceCity(ground, cityLeast + Mathf.Min(cityMost - cityLeast, Mathf.FloorToInt(Roll(world, 41) * (cityMost - cityLeast + 1))));
            PlaceRoad(ground, roadLeast + Mathf.Min(roadMost - roadLeast, Mathf.FloorToInt(Roll(world, 42) * (roadMost - roadLeast + 1))));
            PlaceOne(groups[(int)VehicleGroup.Combine]);
            if (Roll(world, 43) < helicopterChance)
            {
                List<Entry> pads = groups[(int)VehicleGroup.Helicopter];
                pads.RemoveAll(entry => !PadClear(entry.spot));
                PlaceOne(pads);
            }
            if (Roll(world, 44) < armorChance) PlaceOne(groups[(int)VehicleGroup.Armor]);
            if (Roll(world, 45) < warHelicopterChance && !PlaceOne(groups[(int)VehicleGroup.WarHelicopter])) StationHelicopter(spots, world);
            if (!(Game.terrain != null && Game.terrain.hasCeiling) && Roll(world, 46) < jetChance && !PlaceOne(groups[(int)VehicleGroup.Jet])) StationJet(world);
        }

        static float Draw(Entry entry, int world) => Roll((entry.spot.seed & 0x7fffffff) % 9973 * 31 + world % 9973, 40);

        static void Shuffle(List<Entry> list, int world)
        {
            list.Sort((a, b) =>
            {
                int order = Draw(a, world).CompareTo(Draw(b, world));
                return order != 0 ? order : string.CompareOrdinal(a.spot.key, b.spot.key);
            });
        }

        static bool InCity(Entry entry)
        {
            IReadOnlyList<PoiInfo> places = Game.pois.pois;
            return entry.spot.poi >= 0 && entry.spot.poi < places.Count && places[entry.spot.poi].kind == PoiKind.Town;
        }

        void PlaceCity(List<Entry> list, int wanted)
        {
            for (int i = 0; i < list.Count && wanted > 0; i++)
            {
                if (InCity(list[i]) && Place(list[i])) wanted--;
            }
        }

        void PlaceRoad(List<Entry> list, int wanted)
        {
            var used = new HashSet<int>();
            int tractors = 0;
            int trucks = 0;
            for (int i = 0; i < list.Count && wanted > 0; i++)
            {
                Entry entry = list[i];
                bool tractor = entry.kind == "trator";
                bool truck = entry.kind == "caminhao";
                if (InCity(entry) || used.Contains(entry.spot.poi) || tractor && tractors >= tractorMost || truck && trucks >= truckMost || !Place(entry)) continue;
                used.Add(entry.spot.poi);
                if (tractor) tractors++;
                if (truck) trucks++;
                wanted--;
            }
        }

        bool PlaceOne(List<Entry> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (Place(list[i])) return true;
            }
            return false;
        }

        bool Place(Entry entry)
        {
            if (!SpawnFresh(entry)) return false;
            entries.Add(entry);
            Physics.SyncTransforms();
            return true;
        }

        void CollectSaved(List<VehicleSave> saved)
        {
            IReadOnlyList<VehicleSpot> spots = Game.pois.vehicleSpots;
            for (int i = 0; i < saved.Count; i++)
            {
                if (string.IsNullOrEmpty(saved[i].spot) || PrefabOf(saved[i].kind) == null || FindEntry(saved[i].spot) != null) continue;
                for (int k = 0; k < spots.Count; k++)
                {
                    if (spots[k].key != saved[i].spot) continue;
                    entries.Add(new Entry { spot = spots[k], kind = saved[i].kind });
                    break;
                }
            }
            CollectStationed(spots, saved);
            CollectBoats(saved);
        }
    }
}
