using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum SeaZone : byte
    {
        Land,
        Fresh,
        Beach,
        Shelf,
        Reef,
        Kelp,
        Bank,
        Slope,
        Open,
        Trench
    }

    public enum SeaSpotKind : byte
    {
        Islet,
        Rocks,
        Reef,
        Kelp,
        Bank,
        Trench,
        Iceberg,
        Floe,
        Place
    }

    public struct SeaSpot
    {
        public SeaSpotKind kind;
        public Vector3 position;
        public float radius;
        public string name;
    }

    public struct SeaBerth
    {
        public Vector3 position;
        public Vector3 seaward;
        public Vector3 ashore;
        public float depth;
        public bool pier;
        public int poi;
    }

    [NoAutoStaticsCleanup]
    public static class SeaMap
    {
        public const float currentBand = 90f;
        public const float currentStrength = 7f;

        static readonly List<SeaSpot> noSpots = new List<SeaSpot>();
        static readonly List<SeaBerth> berthList = new List<SeaBerth>();
        static int berthsFor = -1;

        public static bool isReady => Game.terrain != null && Game.terrain.isGenerated && WaterSurface.isReady;
        public static bool isWide => Game.terrain != null && Game.terrain.hasOcean;
        public static float level => Game.terrain != null ? Game.terrain.seaLevel : 0f;
        public static float limit => Game.terrain != null ? Game.terrain.reachRadius : 644f;
        public static IReadOnlyList<SeaSpot> spots => Game.terrain != null && Game.terrain.ocean != null ? Game.terrain.ocean.spots : noSpots;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            berthList.Clear();
            berthsFor = -1;
        }

        public static float DepthAt(float x, float z) => Game.terrain != null ? Game.terrain.seaLevel - Game.terrain.GetHeight(x, z) : 0f;

        public static float DepthAt(Vector3 position) => DepthAt(position.x, position.z);

        public static float ShoreAt(Vector3 position) => WaterSurface.map != null ? WaterSurface.map.Sample(position.x, position.z).shore : 0f;

        public static bool IsFresh(Vector3 position) => WaterSurface.map != null && WaterSystem.FreshAt(WaterSurface.map.Sample(position.x, position.z).open) > 0.5f;

        public static SeaZone ZoneAt(Vector3 position)
        {
            float depth = DepthAt(position);
            if (depth <= 0f) return SeaZone.Land;
            if (IsFresh(position)) return SeaZone.Fresh;
            if (depth < 1.6f) return SeaZone.Beach;
            OceanShape ocean = Game.terrain.ocean;
            if (ocean != null && Game.terrain.InOcean(position.x, position.z)) return ocean.ZoneAt(position.x, position.z, depth);
            return depth < 12f ? SeaZone.Shelf : SeaZone.Slope;
        }

        public static Vector3 wind => FireWind.now;

        public static Vector3 CurrentAt(Vector3 position)
        {
            if (!isWide) return Vector3.zero;
            float away = new Vector2(position.x, position.z).magnitude;
            float push = Mathf.Clamp01((away - limit + currentBand) / currentBand);
            if (push <= 0f) return Vector3.zero;
            return new Vector3(-position.x, 0f, -position.z) / away * (push * push * currentStrength);
        }

        public static void Haze()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !isWide) return;
            Camera view = player.cameraRig != null ? player.cameraRig.worldCamera : null;
            Vector3 at = view != null ? view.transform.position : player.transform.position;
            float share = TerrainShape.SmoothStep01((new Vector2(at.x, at.z).magnitude - limit + 230f) / 200f) * Mathf.Clamp01(1.6f - at.y / 160f);
            if (share > 0f) RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, Mathf.Max(RenderSettings.fogDensity, 0.016f), share);
        }

        public static bool TryFind(System.Random random, float minDepth, float maxDepth, float minShore, out Vector3 point) => TryFind(random, Vector3.zero, limit - currentBand, minDepth, maxDepth, minShore, out point);

        public static bool TryFind(System.Random random, Vector3 near, float reach, float minDepth, float maxDepth, float minShore, out Vector3 point)
        {
            point = near;
            if (!isReady) return false;
            float edge = limit - (isWide ? currentBand : 12f);
            for (int attempt = 0; attempt < 90; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float away = Mathf.Sqrt((float)random.NextDouble()) * reach;
                var spot = new Vector3(near.x + Mathf.Cos(angle) * away, 0f, near.z + Mathf.Sin(angle) * away);
                if (spot.x * spot.x + spot.z * spot.z > edge * edge) continue;
                float depth = DepthAt(spot);
                if (depth < minDepth || depth > maxDepth || ShoreAt(spot) < minShore || IsFresh(spot)) continue;
                spot.y = level - depth;
                point = spot;
                return true;
            }
            return false;
        }

        public static IReadOnlyList<SeaBerth> berths
        {
            get
            {
                if (!isReady) return berthList;
                if (berthsFor == Game.terrain.generation) return berthList;
                berthsFor = Game.terrain.generation;
                berthList.Clear();
                if (Game.terrain.biome != Biome.Cavern) FindBerths();
                return berthList;
            }
        }

        static void FindBerths()
        {
            if (Game.pois != null)
            {
                foreach (PoiSite site in Game.pois.siteList)
                {
                    bool pier = site.water.sqrMagnitude > 0.5f && site.shore > 0f;
                    if (!pier && site.info.kind != PoiKind.FishingCamp) continue;
                    Vector3 middle = site.info.position;
                    if (pier) TryBerth(middle, new Vector3(site.water.x, 0f, site.water.y), site.shore + 60f, true, site.info.index);
                    else AroundBerth(middle, site.info.radius + 60f, site.info.index);
                }
            }
            for (int k = 0; k < 24 && berthList.Count < 6; k++)
            {
                float angle = k * 2.39996f;
                var outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                for (float away = 200f; away < Game.terrain.boundaryRadius - 30f; away += 4f)
                {
                    if (DepthAt(outward * away) < 0f || IsFresh(outward * away)) continue;
                    TryBerth(outward * (away - 4f), outward, 60f, false, -1);
                    break;
                }
            }
        }

        static void AroundBerth(Vector3 middle, float reach, int poi)
        {
            for (int k = 0; k < 16; k++)
            {
                float angle = k * Mathf.PI / 8f;
                if (TryBerth(middle, new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)), reach, true, poi)) return;
            }
        }

        static bool TryBerth(Vector3 from, Vector3 seaward, float reach, bool pier, int poi)
        {
            const float draught = 1.7f;
            Vector3 side = new Vector3(seaward.z, 0f, -seaward.x);
            Vector3 dry = from;
            for (float away = 0f; away <= reach; away += 2f)
            {
                Vector3 spot = from + seaward * away;
                float depth = DepthAt(spot);
                if (depth <= 0f) dry = spot;
                if (depth < draught) continue;
                if (IsFresh(spot) || DepthAt(spot + seaward * 12f) < draught || DepthAt(spot + side * 5f) < 1.1f || DepthAt(spot - side * 5f) < 1.1f) continue;
                spot.y = level;
                if (Physics.CheckBox(spot + Vector3.up * 0.9f, new Vector3(3f, 0.8f, 3f), Quaternion.LookRotation(seaward), Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                for (int i = 0; i < berthList.Count; i++) if ((berthList[i].position - spot).sqrMagnitude < 196f) return false;
                dry.y = Game.terrain.GetHeight(dry.x, dry.z);
                berthList.Add(new SeaBerth { position = spot, seaward = seaward, ashore = dry, depth = depth, pier = pier, poi = poi });
                return true;
            }
            return false;
        }
    }
}
