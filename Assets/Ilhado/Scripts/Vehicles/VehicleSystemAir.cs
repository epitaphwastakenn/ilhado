using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleSystem
    {
        const string gunshipKey = "ar-heli_militar";
        const string craneKey = "ar-heli_carga";
        const string jetKey = "ar-caca";
        const float stripLength = 84f;
        const float stripStep = 5f;

        static readonly List<Obstacle> stripObstacles = new List<Obstacle>();

        static Swatch ArmyPaint(Biome biome) => biome == Biome.Desert ? Swatch.ClothKhaki : biome == Biome.Tundra ? Swatch.ClothWhite : Swatch.ClothOlive;

        static Swatch LoudPaint(Biome biome) => biome == Biome.Desert ? Swatch.ClothYellow : biome == Biome.Tundra ? Swatch.ClothRed : Swatch.ClothOrange;

        static Swatch JetPaint(Biome biome, string jet) => biome == Biome.Desert ? Swatch.ClothKhaki : biome == Biome.Tundra ? Swatch.ClothWhite : jet == "f16" ? Swatch.MetalPlate : Swatch.RockLight;

        void StationHelicopter(IReadOnlyList<VehicleSpot> spots, int world)
        {
            Biome biome = Game.terrain.biome;
            bool gunship = Roll(world, 47) < 0.5f;
            for (int turn = 0; turn < 2; turn++, gunship = !gunship)
            {
                if (gunship && FreePad(spots, out VehicleSpot free) && Station("heli_militar", gunshipKey, free.position, free.rotation, ArmyPaint(biome), free.seed)) return;
                if (!gunship && NearBase(1, out Vector3 clear) && Station("heli_carga", craneKey, clear, Quaternion.Euler(0f, Roll(world, 91) * 360f, 0f), LoudPaint(biome), world)) return;
            }
        }

        void StationJet(int world)
        {
            string jet = Roll(world, 92) < 0.5f ? "f16" : "f18";
            if (FindStrip(out Vector3 start, out float yaw)) Station(jet, jetKey, start, Quaternion.Euler(0f, yaw, 0f), JetPaint(Game.terrain.biome, jet), world);
        }

        void CollectStationed(IReadOnlyList<VehicleSpot> spots, List<VehicleSave> saved)
        {
            if (Game.terrain == null) return;
            Biome biome = Game.terrain.biome;
            if (Keep(gunshipKey, saved, ArmyPaint(biome)) && FreePad(spots, out VehicleSpot free)) Rehome(gunshipKey, free.position, free.rotation);
            if (Keep(craneKey, saved, LoudPaint(biome)) && NearBase(1, out Vector3 clear)) Rehome(craneKey, clear, Quaternion.Euler(0f, Roll(Game.terrain.seed & 0x7fffffff, 91) * 360f, 0f));
            if (Keep(jetKey, saved, JetPaint(biome, Roll(Game.terrain.seed & 0x7fffffff, 92) < 0.5f ? "f16" : "f18")) && FindStrip(out Vector3 start, out float yaw)) Rehome(jetKey, start, Quaternion.Euler(0f, yaw, 0f));
        }

        void Rehome(string key, Vector3 position, Quaternion rotation)
        {
            Entry entry = FindEntry(key);
            if (entry == null) return;
            entry.spot.position = position;
            entry.spot.rotation = rotation;
        }

        bool Keep(string key, List<VehicleSave> saved, Swatch paint)
        {
            for (int i = 0; saved != null && i < saved.Count; i++)
            {
                if (saved[i].spot != key) continue;
                if (PrefabOf(saved[i].kind) != null) entries.Add(new Entry { kind = saved[i].kind, spot = new VehicleSpot { kind = saved[i].kind, key = key, position = saved[i].position, rotation = saved[i].rotation, paint = paint, seed = saved[i].position.GetHashCode() & 0x7fffffff, poi = -1 } });
                return true;
            }
            return false;
        }

        bool Station(string kind, string key, Vector3 position, Quaternion rotation, Swatch paint, int seed)
        {
            if (PrefabOf(kind) == null) return false;
            return Place(new Entry { kind = kind, spot = new VehicleSpot { kind = kind, key = key, position = position, rotation = rotation, paint = paint, seed = seed & 0x7fffffff, poi = -1 } });
        }

        bool FreePad(IReadOnlyList<VehicleSpot> spots, out VehicleSpot free)
        {
            free = default;
            for (int i = 0; i < spots.Count; i++)
            {
                if (spots[i].kind != "helicoptero" || FindEntry(spots[i].key) != null || !PadClear(spots[i])) continue;
                free = spots[i];
                return true;
            }
            return false;
        }

        bool NearBase(int which, out Vector3 found)
        {
            found = Vector3.zero;
            Vehicle crane = PrefabOf("heli_carga");
            IReadOnlyList<PoiInfo> places = Game.pois.pois;
            for (int turn = 0; turn < 2; turn++)
            {
                int seen = 0;
                for (int i = 0; i < places.Count; i++)
                {
                    if (places[i].kind != PoiKind.Military) continue;
                    if (seen++ != (turn == 0 ? which : 1 - which)) continue;
                    for (int k = 0; k < 48; k++)
                    {
                        float angle = k * 2.39996f;
                        float distance = places[i].radius + 16f + k * 1.7f;
                        var point = new Vector3(places[i].position.x + Mathf.Cos(angle) * distance, 0f, places[i].position.z + Mathf.Sin(angle) * distance);
                        if (Game.pois.IsInsidePoi(point, 8f) || Game.terrain.IsCaveFootprint(point.x, point.z) || !VehicleHeli.PadClear(point, crane)) continue;
                        found = new Vector3(point.x, Game.terrain.GetHeight(point.x, point.z) + 0.05f, point.z);
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool FindStrip(out Vector3 start, out float yaw)
        {
            start = Vector3.zero;
            yaw = 0f;
            IReadOnlyList<PoiInfo> places = Game.pois.pois;
            float best = float.MaxValue;
            for (int i = 0; i < places.Count; i++)
            {
                if (places[i].kind != PoiKind.Military) continue;
                for (int ring = 0; ring < 11; ring++)
                {
                    float distance = places[i].radius + 20f + ring * 24f;
                    for (int k = 0; k < 20; k++)
                    {
                        float angle = (k + ring * 0.37f) * Mathf.PI * 0.1f;
                        var middle = new Vector2(places[i].position.x + Mathf.Cos(angle) * distance, places[i].position.z + Mathf.Sin(angle) * distance);
                        for (int turn = 0; turn < 12; turn++)
                        {
                            float score = Judge(middle, turn * 15f) + ring * 0.35f;
                            if (score >= best) continue;
                            best = score;
                            yaw = turn * 15f;
                            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                            Vector3 low = new Vector3(middle.x, 0f, middle.y) - way * (stripLength * 0.5f - 6f);
                            start = new Vector3(low.x, Game.terrain.GetHeight(low.x, low.z) + 0.05f, low.z);
                        }
                    }
                }
            }
            return best < float.MaxValue;
        }

        static float Judge(Vector2 middle, float yaw)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 side = new Vector3(way.z, 0f, -way.x);
            float last = 0f;
            float lastRise = 0f;
            float rough = 0f;
            int steps = Mathf.RoundToInt(stripLength / stripStep);
            for (int i = 0; i <= steps; i++)
            {
                Vector3 spot = new Vector3(middle.x, 0f, middle.y) + way * ((i - steps * 0.5f) * stripStep);
                float height = terrain.GetHeight(spot.x, spot.z);
                if (height < terrain.seaLevel + 0.7f || terrain.IsCaveFootprint(spot.x, spot.z)) return float.MaxValue;
                float left = terrain.GetHeight(spot.x - side.x * 5f, spot.z - side.z * 5f);
                float right = terrain.GetHeight(spot.x + side.x * 5f, spot.z + side.z * 5f);
                if (Mathf.Abs(left - right) > 1.5f || Mathf.Abs(left + right - height * 2f) > 1.2f) return float.MaxValue;
                float rise = i > 0 ? height - last : 0f;
                if (Mathf.Abs(rise) > 0.75f || i > 1 && Mathf.Abs(rise - lastRise) > 0.5f) return float.MaxValue;
                rough += Mathf.Abs(rise) + Mathf.Abs(rise - lastRise);
                last = height;
                lastRise = rise;
            }
            for (int i = 0; i <= steps; i += 2)
            {
                Vector3 spot = new Vector3(middle.x, 0f, middle.y) + way * ((i - steps * 0.5f) * stripStep);
                if (Game.pois.IsInsidePoi(spot, 3f)) return float.MaxValue;
                terrain.QueryObstacles(spot, 5.4f, stripObstacles);
                bool blocked = stripObstacles.Count > 0;
                stripObstacles.Clear();
                if (blocked || Game.building != null && Game.building.IsBuiltNear(spot, 8f)) return float.MaxValue;
            }
            return rough;
        }
    }
}
