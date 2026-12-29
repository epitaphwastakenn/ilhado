using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class ScatterRule
    {
        public string name;
        public GameObject prefab;
        public int count = 100;
        public ScatterZone zone;
        public float minHeight = 1.5f;
        public float maxHeight = 60f;
        public float maxSlope = 30f;
        public float minSpacing = 4f;
        public float minScale = 0.8f;
        public float maxScale = 1.3f;
        public bool alignToNormal;
        public bool randomYaw = true;
        public float obstacleRadius = 0.5f;
        public float poiClearance = 4f;
        public bool combine;
        public bool castShadows = true;
        public float clusterScale;
        public float clusterThreshold = 0.5f;
        public float sink = 0.05f;
        public ScatterVariant[] variants = new ScatterVariant[0];
        public float forestMin;
        public float forestMax = 1f;
        public float forestFade = 0.06f;
        public float edgeDensity = 1f;
        public float density = 1f;
        public float minSlope;
        public float crownSpacing;
        public float crownClearance = 0.5f;
        public float clearance = 0.15f;
        public float cullDistance;
        public float heightJitter;
        public float tilt;
        public int attempts = 30;
        public bool sway;
        public bool anchor;
        public Vector2 companion;
        public bool loose;
    }

    [Serializable]
    public class ScatterVariant
    {
        public GameObject prefab;
        public float weight = 1f;
        public float minScale = 1f;
        public float maxScale = 1f;
        public float trunkRadius;
        public float crownRadius;
        public float length;
        public float forestMin;
        public float forestMax = 1f;
        public Mesh farMesh;
    }

    [Serializable]
    public class PoiRule
    {
        public PoiKind kind;
        public int count = 1;
        public float minReach;
        public float maxReach = 0.9f;
        public float minSpacing = 40f;
        public string[] names = new string[0];
        public string[] layouts = new string[0];
        public float footprint;
        [NonSerialized] public bool fitted;
        [NonSerialized] public PoiRule spare;
        [NonSerialized] public PieceCatalog.Place wish;
    }

    [Serializable]
    public class DayNightColors
    {
        public Color daySun = new Color(1f, 0.95f, 0.85f);
        public Color horizonSun = new Color(1f, 0.64f, 0.42f);
        public Color nightSun = new Color(0.55f, 0.65f, 1f);
        public float daySunIntensity = 1.25f;
        public float nightSunIntensity = 0.35f;
        public float dayShadowStrength = 0.85f;
        public float nightShadowStrength = 0.55f;
        public Color dayAmbientSky = new Color(0.62f, 0.75f, 0.95f);
        public Color dayAmbientEquator = new Color(0.55f, 0.6f, 0.6f);
        public Color dayAmbientGround = new Color(0.35f, 0.33f, 0.3f);
        public Color nightAmbientSky = new Color(0.056f, 0.066f, 0.1f);
        public Color nightAmbientEquator = new Color(0.048f, 0.055f, 0.08f);
        public Color nightAmbientGround = new Color(0.03f, 0.034f, 0.045f);
        public Color dayFog = new Color(0.67f, 0.83f, 0.98f);
        public Color duskFog = new Color(0.96f, 0.68f, 0.52f);
        public Color nightFog = new Color(0.026f, 0.031f, 0.046f);
        public float dayFogDensity = 0.0042f;
        public float nightFogDensity = 0.009f;
        public Color daySkyTint = new Color(0.5f, 0.56f, 0.66f);
        public Color nightSkyTint = new Color(0.16f, 0.2f, 0.42f);
        public float daySkyExposure = 1.3f;
        public float nightSkyExposure = 0.14f;
        public float dayAtmosphere = 1f;
        public float nightAtmosphere = 0.45f;
        public Color daySkyGround = new Color(0.42f, 0.52f, 0.62f);
        public Color nightSkyGround = new Color(0.03f, 0.04f, 0.08f);
        public Color water = new Color(0.32f, 0.76f, 0.88f);
        public Color mapShallow = new Color32(120, 206, 220, 255);
        public Color mapDeep = new Color32(38, 98, 160, 255);
        public float sunAzimuth = -30f;
    }

    [CreateAssetMenu(menuName = "Ilhado/Map")]
    public class MapDefinition : ScriptableObject
    {
        public string id = "ilha";
        public string displayName = "Ilha";
        [TextArea] public string description;
        public Biome biome;
        public float size = 320f;
        public float islandRadius = 135f;
        public float boundaryRadius = 145f;
        public float maxHeight = 22f;
        public float seaLevel;
        public float dayLength = WorldConfig.defaultDayLength;
        public float nightLength = WorldConfig.defaultNightLength;
        public ScatterRule[] scatter = new ScatterRule[0];
        public PoiRule[] pois = new PoiRule[0];
        public string[] campEnemies = new string[0];
        public string[] militaryEnemies = new string[0];
        public string[] roamerEnemies = new string[0];
        public string[] campGuests = new string[0];
        public NightSpawn[] nightEnemies = new NightSpawn[0];
        public string[] bosses = new string[0];
        public string shopId;
        public DayNightColors colors = new DayNightColors();

        public float enemyCoins => id == CavernMap.id ? CavernMap.enemyCoins : 1f;

        public string LootTableFor(PoiKind kind) => id + "_" + KindKey(kind);

        public static string KindKey(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Town: return "town";
                case PoiKind.Cabin: return "cabin";
                case PoiKind.Airfield:
                case PoiKind.Military: return "military";
                case PoiKind.Camp: return "camp";
                case PoiKind.Trader: return "trader";
                case PoiKind.BossArena: return "bossarena";
                case PoiKind.Village: return "village";
                case PoiKind.Farm: return "farm";
                case PoiKind.FishingCamp: return "fishing";
                case PoiKind.SurvivorCamp: return "survivor";
                case PoiKind.Outpost: return "outpost";
                case PoiKind.GasStation: return "gasstation";
                case PoiKind.DeadZone: return "deadzone";
                case PoiKind.Castle: return "castle";
                default: return "landmark";
            }
        }
    }
}
