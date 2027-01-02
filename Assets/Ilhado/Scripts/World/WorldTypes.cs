using UnityEngine;

namespace Ilhado
{
    public enum Biome
    {
        Island,
        Tundra,
        Desert,
        Cavern
    }

    public static class BiomeRules
    {
        public static bool Earthen(this Biome biome) => biome == Biome.Desert || biome == Biome.Cavern;
    }

    public enum PoiKind
    {
        Town,
        Cabin,
        Military,
        Camp,
        Trader,
        BossArena,
        Landmark,
        Village,
        Farm,
        FishingCamp,
        SurvivorCamp,
        Outpost,
        GasStation,
        DeadZone,
        Airfield,
        Castle
    }

    public enum ResourceKind
    {
        Wood,
        Stone,
        Metal,
        Berry
    }

    public enum ScatterZone
    {
        Anywhere,
        Beach,
        Inland,
        Highland,
        Lowland,
        Pondside,
        Lakeshore,
        Mountain,
        Coast,
        Grove,
        Geodes,
        LakeSide,
        Terraces,
        Wilds,
        Settled,
        Scorched,
        Afloat
    }

    public enum GroundStyle : byte
    {
        None,
        Road,
        Plaza,
        Concrete,
        Camp,
        Arena,
        Yard,
        DeadZone
    }

    public interface IWorldHeights
    {
        float seaLevel { get; }
        float beachHeight { get; }
        float islandRadius { get; }
        float boundaryRadius { get; }
        TerrainShape shape { get; }
        float GetHeight(float x, float z);
    }

    public struct TerrainShapeSettings
    {
        public Biome biome;
        public float islandRadius;
        public float boundaryRadius;
        public float maxHeight;
        public float seaLevel;
    }

    public struct PoiPlanSettings
    {
        public bool sounding;
        public CavernLots lots;
        public Biome biome;
        public int seed;
        public int mapHash;
        public int themeCount;
        public int generation;
    }

    public struct Obstacle
    {
        public Vector3 position;
        public float radius;
    }

    public struct PoiInfo
    {
        public int index;
        public PoiKind kind;
        public string name;
        public Vector3 position;
        public float radius;
    }

    public struct PoiCrateSpot
    {
        public int poiIndex;
        public Vector3 position;
        public float yaw;
        public bool military;
        public string table;
    }

    public struct PoiMapMark
    {
        public Vector2 center;
        public Vector2 halfSize;
        public float yaw;
        public Color32 color;
        public bool round;
    }

    public struct TerrainPatch
    {
        public Vector2 center;
        public float flatRadius;
        public float blend;
        public float height;
        public bool flatten;
        public float paintRadius;
        public GroundStyle style;
        public Vector2 seaward;
        public float quay;
        public float quayHalf;
        public float seabed;
        public Vector2 rise;
        public bool snow;
    }

    public struct TerrainPond
    {
        public Vector2 center;
        public float radius;
        public float level;
        public bool frozen;
    }

    public struct RoadSegment
    {
        public Vector2 start;
        public Vector2 end;
        public float width;
        public bool street;
    }
}
