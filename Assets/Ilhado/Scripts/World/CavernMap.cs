using UnityEngine;

namespace Ilhado
{
    public static class CavernMap
    {
        public const string id = "abismo";
        public const int index = 3;
        public const float enemyCoins = 0.5f;

        public static void Fill(MapDefinition map)
        {
            map.name = "Abismo";
            map.id = id;
            map.displayName = "Abismo";
            map.description = "Um mundo oco debaixo das ilhas. Um lago aceso, castelos em patamares de pedra, pontes sobre o vazio e cogumelos do tamanho de casas. A Meridiano desceu até aqui e não subiu mais.";
            map.biome = Biome.Cavern;
            map.size = 1440f;
            map.islandRadius = 620f;
            map.boundaryRadius = 644f;
            map.maxHeight = 100f;
            map.seaLevel = 0f;
            map.dayLength = WorldConfig.defaultDayLength;
            map.nightLength = WorldConfig.defaultNightLength;
            map.pois = PoiCatalog.For(Biome.Cavern);
            map.campEnemies = new[] { "morcego_lume", "cristalino", "cogumelao", "aranha_geodo" };
            map.militaryEnemies = new[] { "escavador" };
            map.roamerEnemies = new[] { "morcego_lume", "aranha_geodo" };
            map.campGuests = new[] { "aranha_geodo", "fungo_curandeiro", "fungo_curandeiro", "morcego_lume" };
            map.nightEnemies = new[]
            {
                new NightSpawn("morcego_lume", 1, 1f, 2, 4, 9),
                new NightSpawn("aranha_geodo", 1, 1f, 2, 3, 7),
                new NightSpawn("cristalino", 2, 0.8f, 1, 2, 4),
                new NightSpawn("fungo_curandeiro", 3, 0.6f, 1, 2, 3),
                new NightSpawn("lanceiro_oco", 4, 0.9f, 2, 3, 5),
                new NightSpawn("cogumelao", 5, 0.7f, 1, 1, 2),
                new NightSpawn("armadura_oca", 6, 0.8f, 1, 2, 4)
            };
            map.bosses = new[] { "rei_oco", "dragao_geodo", "medusa_lume", "fortaleza_viva" };
            map.shopId = "shop_abismo";
            map.colors = Colors();
        }

        public static DayNightColors Colors()
        {
            return new DayNightColors
            {
                daySun = new Color(0.62f, 0.9f, 0.95f),
                horizonSun = new Color(0.62f, 0.9f, 0.95f),
                nightSun = new Color(0.4f, 0.46f, 0.98f),
                daySunIntensity = 0.72f,
                nightSunIntensity = 0.2f,
                dayShadowStrength = 0.72f,
                nightShadowStrength = 0.6f,
                dayAmbientSky = new Color(0.27f, 0.42f, 0.5f),
                dayAmbientEquator = new Color(0.2f, 0.38f, 0.44f),
                dayAmbientGround = new Color(0.13f, 0.27f, 0.33f),
                nightAmbientSky = new Color(0.12f, 0.17f, 0.31f),
                nightAmbientEquator = new Color(0.1f, 0.15f, 0.28f),
                nightAmbientGround = new Color(0.07f, 0.11f, 0.22f),
                dayFog = new Color(0.075f, 0.2f, 0.25f),
                duskFog = new Color(0.075f, 0.16f, 0.23f),
                nightFog = new Color(0.07f, 0.11f, 0.2f),
                dayFogDensity = 0.0003f,
                nightFogDensity = 0.0003f,
                daySkyTint = new Color(0.1f, 0.2f, 0.24f),
                nightSkyTint = new Color(0.05f, 0.07f, 0.14f),
                daySkyExposure = 0.05f,
                nightSkyExposure = 0.02f,
                dayAtmosphere = 0.2f,
                nightAtmosphere = 0.2f,
                daySkyGround = new Color(0.05f, 0.1f, 0.12f),
                nightSkyGround = new Color(0.02f, 0.03f, 0.06f),
                water = new Color(0.2f, 0.62f, 0.76f),
                mapShallow = new Color32(74, 190, 214, 255),
                mapDeep = new Color32(14, 52, 98, 255),
                sunAzimuth = -30f
            };
        }

        public static void Ensure(GameDatabase data)
        {
            if (data == null || data.maps == null || data.maps.Length != index) return;
            var map = ScriptableObject.CreateInstance<MapDefinition>();
            Fill(map);
            map.shopId = data.maps[0].shopId;
            var all = new MapDefinition[index + 1];
            data.maps.CopyTo(all, 0);
            all[index] = map;
            data.maps = all;
            Debug.LogWarning("[Mundo] Abismo montado em tempo de execução: a build ainda não tem o mapa pronto.");
        }
    }
}
