using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class WorldMapBuilder
    {
        public static MapDefinition[] Build(WorldProps props)
        {
            MapDefinition ilha = BuildKit.SaveAsset(Ilha(props), AssetPaths.mapIlha);
            MapDefinition tundra = BuildKit.SaveAsset(Tundra(props), AssetPaths.mapTundra);
            MapDefinition deserto = BuildKit.SaveAsset(Deserto(props), AssetPaths.mapDeserto);
            MapDefinition abismo = BuildKit.SaveAsset(Abismo(props), AssetPaths.mapAbismo);
            return new[] { ilha, tundra, deserto, abismo };
        }

        static MapDefinition Ilha(WorldProps props)
        {
            MapDefinition map = NewMap("ilha", "Ilha", Biome.Island, 135f);
            map.description = "Ilha tropical de praias brancas, colinas verdes e um rio que corta a mata. Vilas de pescadores, um farol antigo e a Base Naval guardada por piratas. Gosmas, pulgas e brutamontes vivem nos acampamentos.";
            map.scatter = new[]
            {
                Gentle(Forest("Floresta Antiga", 150, new Vector2(0.66f, 1f), 0.72f, Variant(props.giantTree, 1f, new Vector2(0.85f, 1.1f), everywhere), Variant(props.kapok, 0.8f, new Vector2(0.85f, 1.1f), new Vector2(0.74f, 1f)))),
                Forest("Floresta", 6200, new Vector2(0.47f, 1f), 0.56f, Variant(props.tree, 4f, new Vector2(0.95f, 1.35f), everywhere), Variant(props.roundTree, 3f, new Vector2(0.95f, 1.3f), everywhere), Variant(props.tallTree, 3.2f, new Vector2(0.9f, 1.25f), new Vector2(0.56f, 1f)), Variant(props.sapling, 1.6f, new Vector2(0.85f, 1.35f), everywhere), Variant(props.ipePink, 0.22f, new Vector2(0.9f, 1.2f), new Vector2(0f, 0.7f)), Variant(props.ipeYellow, 0.22f, new Vector2(0.9f, 1.2f), new Vector2(0f, 0.7f))),
                Sparse("Arvores Esparsas", 900, new Vector2(0.1f, 0.5f), 0.09f, Variant(props.tree, 3f, new Vector2(0.95f, 1.4f), everywhere), Variant(props.roundTree, 3f, new Vector2(1f, 1.4f), everywhere), Variant(props.ipePink, 0.75f, new Vector2(0.95f, 1.3f), everywhere), Variant(props.ipeYellow, 0.75f, new Vector2(0.95f, 1.3f), everywhere), Variant(props.sapling, 1.5f, new Vector2(0.9f, 1.3f), everywhere), Variant(props.tallTree, 1f, new Vector2(0.9f, 1.2f), everywhere)),
                Clustered(Palms("Palmeiras", 800, ScatterZone.Beach, Variant(props.palm, 3f, new Vector2(0.85f, 1.15f), everywhere), Variant(props.palmCurved, 2f, new Vector2(0.85f, 1.15f), everywhere), Variant(props.palmLeaning, 1.5f, new Vector2(0.85f, 1.15f), everywhere)), 0.02f, 0.38f),
                Clustered(Coastal(Palms("Palmeiras da Costa", 500, ScatterZone.Coast, Variant(props.palm, 3f, new Vector2(0.9f, 1.2f), everywhere), Variant(props.palmLeaning, 2f, new Vector2(0.9f, 1.2f), everywhere), Variant(props.palmCurved, 1f, new Vector2(0.9f, 1.15f), everywhere))), 0.017f, 0.45f),
                Palms("Palmeiras do Lago", 220, ScatterZone.Pondside, Variant(props.palm, 2f, new Vector2(0.8f, 1.1f), everywhere), Variant(props.palmCurved, 2f, new Vector2(0.8f, 1.1f), everywhere)),
                Rocks("Pedras", 760, 7f, Variant(props.rockIsland, 3f, new Vector2(0.7f, 1.6f), everywhere), Variant(props.slabIsland, 2f, new Vector2(0.8f, 1.5f), everywhere)),
                Rocks("Rochas com Metal", 280, 14f, Variant(props.metalIsland, 1f, new Vector2(0.85f, 1.3f), everywhere)),
                Bushes(props.berryBush, 460, new Vector2(0.15f, 0.8f)),
                Boulders("Rochedos", 240, 26f, 0f, Variant(props.boulderIsland, 2f, new Vector2(0.75f, 1.35f), everywhere), Variant(props.tallBoulderIsland, 1f, new Vector2(0.8f, 1.3f), everywhere)),
                Boulders("Rochedos da Encosta", 200, 18f, 16f, Variant(props.boulderIsland, 1.5f, new Vector2(0.7f, 1.5f), everywhere), Variant(props.tallBoulderIsland, 1f, new Vector2(0.8f, 1.4f), everywhere)),
                Debris("Troncos Caidos", 420, new Vector2(0.55f, 1f), Variant(props.log, 1f, new Vector2(0.8f, 1.25f), everywhere)),
                Debris("Tocos", 320, new Vector2(0.4f, 1f), Variant(props.stump, 1f, new Vector2(0.8f, 1.3f), everywhere)),
                Undergrowth(props.fern.prefab, 2800, new Vector2(0.5f, 1f), 0.5f, 120f, new Vector2(1f, 1.7f)),
                Undergrowth(props.fernLarge.prefab, 800, new Vector2(0.62f, 1f), 0.7f, 140f, new Vector2(1.1f, 1.8f)),
                Undergrowth(props.bush.prefab, 1300, new Vector2(0.32f, 1f), 0.75f, 220f, new Vector2(0.9f, 1.5f)),
                Undergrowth(props.bushLarge.prefab, 450, new Vector2(0.5f, 1f), 1.1f, 260f, new Vector2(0.9f, 1.4f)),
                Still(Undergrowth(props.mushrooms.prefab, 600, new Vector2(0.62f, 1f), 0.4f, 70f, new Vector2(0.9f, 1.6f))),
                Undergrowth(props.groundCover.prefab, 6000, new Vector2(0.45f, 1f), 0.35f, 90f, new Vector2(0.8f, 1.5f)),
                Meadow(props.grassIsland, 8000, new Vector2(0f, 0.72f), 140f),
                Meadow(props.tallGrass, 2500, new Vector2(0.05f, 0.5f), 150f),
                Flowers(props.flowers, 1200),
                Decor(props.driftwood, 40, ScatterZone.Beach, 12f, new Vector2(0.8f, 1.2f)),
                Decor(props.pebbles, 300, ScatterZone.Beach, 3f, new Vector2(0.7f, 1.3f))
            };
            map.pois = PoiCatalog.For(Biome.Island);
            map.campEnemies = new[] { "gosma", "pulga", "brutamonte" };
            map.militaryEnemies = new[] { "pirata" };
            map.roamerEnemies = new[] { "gosma", "pulga" };
            map.campGuests = new[] { "sapo_cuspidor", "coco_bomba", "caranguejo_escudeiro" };
            map.nightEnemies = new[]
            {
                new NightSpawn("gosma", 1, 1f, 2, 4, 10),
                new NightSpawn("pulga", 1, 1f, 2, 4, 10),
                new NightSpawn("sapo_cuspidor", 1, 0.8f, 1, 2, 4),
                new NightSpawn("coco_bomba", 2, 1f, 2, 3, 6),
                new NightSpawn("morcegao", 3, 1f, 2, 3, 6),
                new NightSpawn("caranguejo_escudeiro", 4, 0.9f, 1, 2, 4),
                new NightSpawn("brutamonte", 6, 0.6f, 1, 1, 2)
            };
            map.bosses = new[] { "rei_gosma", "caranguejo_colossal", "arvore_ancia", "galeao_maldito" };
            map.shopId = "shop_ilha";
            map.colors = IlhaColors();
            return map;
        }

        static MapDefinition Tundra(WorldProps props)
        {
            MapDefinition map = NewMap("tundra", "Tundra", Biome.Tundra, 145f);
            map.description = "Ilha gelada de pinheirais nevados, lagos congelados e montanhas rochosas. Uma velha estação polar e uma torre de rádio no topo do morro. Lobos, yetis e gosmas de gelo caçam na neve.";
            map.scatter = new[]
            {
                Gentle(Forest("Pinheiral Antigo", 170, new Vector2(0.68f, 1f), 0.7f, Variant(props.giantPine, 1f, new Vector2(0.85f, 1.1f), everywhere), Variant(props.snowyGiantPine, 1f, new Vector2(0.85f, 1.1f), everywhere))),
                Forest("Taiga", 4400, new Vector2(0.46f, 1f), 0.56f, Variant(props.pine, 4f, new Vector2(0.9f, 1.3f), everywhere), Variant(props.tallPine, 3.2f, new Vector2(0.9f, 1.25f), new Vector2(0.55f, 1f)), Variant(props.pineSapling, 1.6f, new Vector2(0.8f, 1.4f), everywhere), Variant(props.snowyPine, 2f, new Vector2(0.9f, 1.3f), everywhere), Variant(props.snowyTallPine, 1.4f, new Vector2(0.9f, 1.2f), new Vector2(0.55f, 1f)), Variant(props.snowySapling, 0.8f, new Vector2(0.8f, 1.4f), everywhere)),
                Highland(Forest("Taiga Nevada", 1800, new Vector2(0.42f, 1f), 0.58f, Variant(props.snowyPine, 4f, new Vector2(0.9f, 1.3f), everywhere), Variant(props.snowyTallPine, 3f, new Vector2(0.9f, 1.2f), new Vector2(0.52f, 1f)), Variant(props.snowySapling, 1.6f, new Vector2(0.8f, 1.4f), everywhere))),
                Clustered(Forest("Betulas", 900, new Vector2(0.28f, 0.8f), 0.62f, Variant(props.birch, 3f, new Vector2(0.9f, 1.25f), everywhere), Variant(props.goldenBirch, 2f, new Vector2(0.9f, 1.2f), everywhere)), 0.012f, 0.56f),
                Sparse("Pinheiros Esparsos", 700, new Vector2(0.08f, 0.46f), 0.08f, Variant(props.snowyPine, 3f, new Vector2(0.9f, 1.35f), everywhere), Variant(props.pine, 2f, new Vector2(0.9f, 1.35f), everywhere), Variant(props.snowySapling, 1.5f, new Vector2(0.8f, 1.3f), everywhere), Variant(props.snag, 0.8f, new Vector2(0.85f, 1.2f), everywhere), Variant(props.deadSnowy, 0.8f, new Vector2(0.85f, 1.25f), everywhere)),
                Shore(Sparse("Arvores Mortas do Lago", 140, new Vector2(0f, 1f), 0.25f, Variant(props.snag, 1f, new Vector2(0.85f, 1.2f), everywhere), Variant(props.deadSnowy, 1f, new Vector2(0.85f, 1.2f), everywhere))),
                Rocks("Pedras", 820, 7f, Variant(props.rockTundra, 3f, new Vector2(0.7f, 1.6f), everywhere), Variant(props.slabTundra, 2f, new Vector2(0.8f, 1.5f), everywhere)),
                Rocks("Rochas com Metal", 300, 14f, Variant(props.metalTundra, 1f, new Vector2(0.85f, 1.3f), everywhere)),
                Bushes(props.snowyBerryBush, 400, new Vector2(0.15f, 0.8f)),
                Boulders("Rochedos", 260, 26f, 0f, Variant(props.boulderTundra, 2f, new Vector2(0.75f, 1.35f), everywhere), Variant(props.tallBoulderTundra, 1f, new Vector2(0.8f, 1.3f), everywhere)),
                Boulders("Rochedos da Encosta", 220, 18f, 16f, Variant(props.boulderTundra, 1.5f, new Vector2(0.7f, 1.5f), everywhere), Variant(props.tallBoulderTundra, 1f, new Vector2(0.8f, 1.4f), everywhere)),
                Debris("Troncos Caidos", 340, new Vector2(0.55f, 1f), Variant(props.snowyLog, 1f, new Vector2(0.8f, 1.25f), everywhere)),
                Debris("Tocos", 280, new Vector2(0.4f, 1f), Variant(props.snowyStump, 1f, new Vector2(0.8f, 1.3f), everywhere)),
                Undergrowth(props.snowyBush.prefab, 1400, new Vector2(0.3f, 1f), 0.8f, 220f, new Vector2(0.85f, 1.45f)),
                Still(Undergrowth(props.brownMushrooms.prefab, 500, new Vector2(0.6f, 1f), 0.4f, 70f, new Vector2(0.9f, 1.6f))),
                Still(Undergrowth(props.twigs.prefab, 2500, new Vector2(0.45f, 1f), 0.3f, 80f, new Vector2(0.8f, 1.4f))),
                Lowland(Meadow(props.grassTundra, 6000, new Vector2(0f, 0.7f), 140f)),
                Decor(props.snowMound, 600, ScatterZone.Inland, 6f, new Vector2(0.7f, 1.7f)),
                Decor(props.iceChunk, 200, ScatterZone.Beach, 6f, new Vector2(0.7f, 1.5f)),
                Decor(props.driftwood, 30, ScatterZone.Beach, 14f, new Vector2(0.8f, 1.2f))
            };
            map.pois = PoiCatalog.For(Biome.Tundra);
            map.campEnemies = new[] { "lobo", "yeti_jovem", "gosma_gelo" };
            map.militaryEnemies = new[] { "cacador" };
            map.roamerEnemies = new[] { "lobo", "gosma_gelo" };
            map.campGuests = new[] { "duende_corneteiro", "aranha_gelo", "boneco_neve" };
            map.nightEnemies = new[]
            {
                new NightSpawn("lobo", 1, 1f, 2, 4, 10),
                new NightSpawn("gosma_gelo", 1, 1f, 2, 4, 10),
                new NightSpawn("boneco_neve", 1, 0.8f, 1, 2, 4),
                new NightSpawn("aranha_gelo", 2, 1f, 2, 3, 6),
                new NightSpawn("assombracao", 3, 1f, 1, 3, 5),
                new NightSpawn("duende_corneteiro", 4, 0.9f, 1, 1, 2),
                new NightSpawn("yeti_jovem", 6, 0.6f, 1, 1, 2)
            };
            map.bosses = new[] { "yeti_tita", "lobo_alfa", "golem_gelo", "cervo_boreal" };
            map.shopId = "shop_tundra";
            map.colors = TundraColors();
            return map;
        }

        static MapDefinition Deserto(WorldProps props)
        {
            MapDefinition map = NewMap("deserto", "Deserto", Biome.Desert, 115f);
            map.description = "Ilha árida de dunas douradas, mesas de arenito e cânions profundos, com oásis escondidos entre as pedras. Uma pirâmide misteriosa e o Forte Areia dos bandidos. Escorpiões, lagartos e múmias rondam as areias.";
            map.scatter = new[]
            {
                Palms("Tamareiras do Oasis", 300, ScatterZone.Pondside, Variant(props.datePalm, 2.5f, new Vector2(0.85f, 1.15f), everywhere), Variant(props.palm, 1f, new Vector2(0.85f, 1.1f), everywhere), Variant(props.palmCurved, 1f, new Vector2(0.85f, 1.1f), everywhere)),
                Shore(Sparse("Acacias do Oasis", 160, new Vector2(0f, 1f), 0.6f, Variant(props.acacia, 2f, new Vector2(0.85f, 1.2f), everywhere), Variant(props.datePalm, 1f, new Vector2(0.85f, 1.1f), everywhere))),
                Clustered(Palms("Palmeiras", 260, ScatterZone.Beach, Variant(props.palm, 2f, new Vector2(0.85f, 1.15f), everywhere), Variant(props.palmCurved, 2f, new Vector2(0.85f, 1.15f), everywhere), Variant(props.palmLeaning, 1f, new Vector2(0.85f, 1.15f), everywhere)), 0.02f, 0.45f),
                Forest("Bosque de Josue", 1100, new Vector2(0.5f, 1f), 0.95f, Variant(props.joshua, 3f, new Vector2(0.85f, 1.3f), everywhere), Variant(props.bigJoshua, 1.6f, new Vector2(0.85f, 1.25f), new Vector2(0.6f, 1f)), Variant(props.acacia, 0.4f, new Vector2(0.85f, 1.2f), new Vector2(0.7f, 1f))),
                Clustered(Sparse("Campo de Cactos", 1300, new Vector2(0.18f, 0.85f), 0.7f, Variant(props.saguaro, 2f, new Vector2(0.85f, 1.25f), everywhere), Variant(props.saguaroMedium, 3f, new Vector2(0.85f, 1.25f), everywhere), Variant(props.saguaroYoung, 2f, new Vector2(0.8f, 1.3f), everywhere)), 0.011f, 0.5f),
                Sparse("Arvores Secas", 480, new Vector2(0.08f, 0.55f), 0.16f, Variant(props.deadTree, 3f, new Vector2(0.85f, 1.3f), everywhere), Variant(props.bigDeadTree, 1.2f, new Vector2(0.85f, 1.2f), everywhere)),
                Clustered(Sparse("Cactos Pequenos", 900, new Vector2(0f, 1f), 0.4f, Variant(props.barrel, 2f, new Vector2(0.8f, 1.4f), everywhere), Variant(props.pricklyPear, 2f, new Vector2(0.8f, 1.3f), everywhere)), 0.016f, 0.5f),
                Bushes(props.fruitCactus, 320, new Vector2(0.1f, 0.85f)),
                Rocks("Pedras", 820, 7f, Variant(props.rockDesert, 3f, new Vector2(0.7f, 1.6f), everywhere), Variant(props.slabDesert, 2f, new Vector2(0.8f, 1.5f), everywhere)),
                Rocks("Rochas com Metal", 320, 14f, Variant(props.metalDesert, 1f, new Vector2(0.85f, 1.3f), everywhere)),
                Boulders("Pilares", 200, 30f, 0f, Variant(props.boulderDesert, 1f, new Vector2(0.8f, 1.3f), everywhere), Variant(props.mesaRock, 1.4f, new Vector2(0.75f, 1.35f), everywhere)),
                Boulders("Rochedos da Encosta", 240, 18f, 16f, Variant(props.mesaRock, 1f, new Vector2(0.7f, 1.4f), everywhere), Variant(props.boulderDesert, 0.5f, new Vector2(0.7f, 1.1f), everywhere)),
                Debris("Troncos Secos", 150, new Vector2(0f, 1f), Variant(props.dryLog, 1f, new Vector2(0.8f, 1.2f), everywhere)),
                Debris("Tocos Secos", 160, new Vector2(0f, 1f), Variant(props.dryStump, 1f, new Vector2(0.8f, 1.2f), everywhere)),
                Meadow(props.dryBush, 1600, new Vector2(0f, 1f), 220f),
                Meadow(props.grassDesert, 4000, new Vector2(0f, 1f), 140f),
                Decor(props.sandPebbles, 900, ScatterZone.Anywhere, 3f, new Vector2(0.7f, 1.4f)),
                Decor(props.grassIsland, 450, ScatterZone.Pondside, 1.2f, new Vector2(0.8f, 1.3f))
            };
            map.pois = PoiCatalog.For(Biome.Desert);
            map.campEnemies = new[] { "escorpiao", "lagarto", "mumia" };
            map.militaryEnemies = new[] { "bandido" };
            map.roamerEnemies = new[] { "escorpiao", "lagarto" };
            map.campGuests = new[] { "formiga_leao", "feneco_ladrao", "jarro_maldito" };
            map.nightEnemies = new[]
            {
                new NightSpawn("escorpiao", 1, 1f, 2, 3, 9),
                new NightSpawn("lagarto", 1, 1f, 2, 4, 10),
                new NightSpawn("escaravelho", 1, 0.9f, 4, 6, 12),
                new NightSpawn("feneco_ladrao", 2, 0.8f, 1, 2, 3),
                new NightSpawn("jarro_maldito", 3, 0.9f, 1, 2, 4),
                new NightSpawn("formiga_leao", 4, 0.9f, 1, 2, 4),
                new NightSpawn("mumia", 6, 0.6f, 1, 1, 2)
            };
            map.bosses = new[] { "escorpiao_imperador", "verme_areia", "mecha_bandido", "farao_lich" };
            map.shopId = "shop_deserto";
            map.colors = DesertColors();
            return map;
        }

        static MapDefinition Abismo(WorldProps props)
        {
            var map = ScriptableObject.CreateInstance<MapDefinition>();
            CavernMap.Fill(map);
            map.scatter = new[]
            {
                Clustered(Forest("Arvores Petrificadas", 700, new Vector2(0.34f, 1f), 0.9f, Variant(props.deadTree, 3f, new Vector2(0.9f, 1.5f), everywhere), Variant(props.bigDeadTree, 1.4f, new Vector2(0.9f, 1.4f), everywhere)), 0.011f, 0.46f),
                Sparse("Arvores Secas", 420, new Vector2(0f, 0.6f), 0.14f, Variant(props.deadTree, 2f, new Vector2(0.8f, 1.3f), everywhere), Variant(props.bigDeadTree, 1f, new Vector2(0.8f, 1.2f), everywhere)),
                Rocks("Pedras", 900, 7f, Variant(props.rockTundra, 3f, new Vector2(0.7f, 1.7f), everywhere), Variant(props.slabTundra, 2f, new Vector2(0.8f, 1.6f), everywhere)),
                Rocks("Rochas com Metal", 420, 13f, Variant(props.metalTundra, 1f, new Vector2(0.85f, 1.4f), everywhere)),
                Bushes(props.berryBush, 380, new Vector2(0.05f, 0.9f)),
                Boulders("Rochedos", 280, 24f, 0f, Variant(props.boulderTundra, 2f, new Vector2(0.8f, 1.6f), everywhere), Variant(props.tallBoulderTundra, 1.4f, new Vector2(0.9f, 1.6f), everywhere)),
                Boulders("Rochedos da Encosta", 260, 16f, 16f, Variant(props.boulderTundra, 1.5f, new Vector2(0.7f, 1.5f), everywhere), Variant(props.tallBoulderTundra, 1f, new Vector2(0.8f, 1.5f), everywhere)),
                Still(Undergrowth(props.mushrooms.prefab, 1800, new Vector2(0.3f, 1f), 0.4f, 90f, new Vector2(1.1f, 2.6f))),
                Still(Undergrowth(props.brownMushrooms.prefab, 900, new Vector2(0.1f, 1f), 0.4f, 90f, new Vector2(1f, 2.2f))),
                Decor(props.pebbles, 500, ScatterZone.Beach, 3f, new Vector2(0.7f, 1.4f))
            };
            foreach (ScatterRule rule in map.scatter) rule.maxHeight = Mathf.Max(rule.maxHeight, 140f);
            return map;
        }

        static MapDefinition NewMap(string id, string displayName, Biome biome, float maxHeight)
        {
            var map = ScriptableObject.CreateInstance<MapDefinition>();
            map.name = displayName;
            map.id = id;
            map.displayName = displayName;
            map.biome = biome;
            map.size = 1440f;
            map.islandRadius = 620f;
            map.boundaryRadius = 644f;
            map.maxHeight = maxHeight;
            map.seaLevel = 0f;
            map.dayLength = WorldConfig.defaultDayLength;
            map.nightLength = WorldConfig.defaultNightLength;
            return map;
        }

        static readonly Vector2 everywhere = new Vector2(0f, 1f);

        static ScatterVariant Variant(FloraPrefab flora, float weight, Vector2 scale, Vector2 window)
        {
            return new ScatterVariant { prefab = flora.prefab, weight = weight, minScale = scale.x, maxScale = scale.y, trunkRadius = flora.info.trunk, crownRadius = flora.info.crown, forestMin = window.x, forestMax = window.y, farMesh = flora.far };
        }

        static ScatterRule Forest(string name, int count, Vector2 window, float crownSpacing, params ScatterVariant[] variants)
        {
            return new ScatterRule
            {
                name = name,
                prefab = variants.Length > 0 ? variants[0].prefab : null,
                count = count,
                zone = ScatterZone.Inland,
                minHeight = 1.9f,
                maxHeight = 500f,
                maxSlope = 32f,
                minSpacing = 0f,
                variants = variants,
                forestMin = window.x,
                forestMax = window.y,
                forestFade = 0.05f,
                edgeDensity = 0.3f,
                crownSpacing = crownSpacing,
                crownClearance = 0.5f,
                poiClearance = 3f,
                heightJitter = 0.1f,
                tilt = 2.5f,
                sink = 0.05f,
                attempts = 40
            };
        }

        static ScatterRule Sparse(string name, int count, Vector2 window, float density, params ScatterVariant[] variants)
        {
            ScatterRule rule = Forest(name, count, window, 1.05f, variants);
            rule.density = density;
            rule.edgeDensity = 1f;
            rule.maxSlope = 28f;
            return rule;
        }

        static ScatterRule Palms(string name, int count, ScatterZone zone, params ScatterVariant[] variants)
        {
            ScatterRule rule = Forest(name, count, everywhere, 0.5f, variants);
            rule.zone = zone;
            rule.minHeight = zone == ScatterZone.Beach ? 0.35f : 0.2f;
            rule.maxHeight = zone == ScatterZone.Beach ? 2.8f : 14f;
            rule.maxSlope = 26f;
            rule.tilt = 4f;
            return rule;
        }

        static ScatterRule Rocks(string name, int count, float spacing, params ScatterVariant[] variants)
        {
            return new ScatterRule
            {
                name = name,
                prefab = variants.Length > 0 ? variants[0].prefab : null,
                count = count,
                zone = ScatterZone.Anywhere,
                minHeight = 0.5f,
                maxHeight = 500f,
                maxSlope = 44f,
                minSpacing = spacing,
                variants = variants,
                alignToNormal = true,
                poiClearance = 3f,
                sink = 0.08f
            };
        }

        static ScatterRule Boulders(string name, int count, float spacing, float minSlope, params ScatterVariant[] variants)
        {
            ScatterRule rule = Rocks(name, count, spacing, variants);
            rule.minHeight = 1f;
            rule.minSlope = minSlope;
            rule.maxSlope = minSlope > 0f ? 52f : 35f;
            rule.alignToNormal = minSlope > 0f;
            rule.poiClearance = 6f;
            rule.sink = 0.25f;
            return rule;
        }

        static ScatterRule Bushes(FloraPrefab bush, int count, Vector2 window)
        {
            return new ScatterRule
            {
                name = bush.prefab != null ? bush.prefab.name : "Arbusto",
                prefab = bush.prefab,
                count = count,
                zone = ScatterZone.Inland,
                minHeight = 1.8f,
                maxHeight = 400f,
                maxSlope = 26f,
                minSpacing = 9f,
                minScale = 0.85f,
                maxScale = 1.2f,
                obstacleRadius = 0.55f,
                clearance = 1f,
                forestMin = window.x,
                forestMax = window.y,
                poiClearance = 2f
            };
        }

        static ScatterRule Debris(string name, int count, Vector2 window, params ScatterVariant[] variants)
        {
            ScatterRule rule = Forest(name, count, window, 0f, variants);
            for (int i = 0; i < variants.Length; i++) variants[i].length = variants[i].crownRadius * 2f;
            for (int i = 0; i < variants.Length; i++) variants[i].crownRadius = 0f;
            rule.edgeDensity = 0.6f;
            rule.maxSlope = 26f;
            rule.alignToNormal = variants.Length > 0 && variants[0].length > 0f;
            rule.heightJitter = 0f;
            rule.tilt = 0f;
            rule.sink = 0.06f;
            return rule;
        }

        static ScatterRule Undergrowth(GameObject prefab, int count, Vector2 window, float clearance, float cull, Vector2 scale)
        {
            ScatterRule rule = Decor(prefab, count, ScatterZone.Inland, 0f, scale);
            rule.forestMin = window.x;
            rule.forestMax = window.y;
            rule.edgeDensity = 0.45f;
            rule.clearance = clearance;
            rule.cullDistance = cull;
            rule.maxSlope = 34f;
            rule.attempts = 24;
            rule.sway = true;
            return rule;
        }

        static ScatterRule Still(ScatterRule rule)
        {
            rule.sway = false;
            return rule;
        }

        static ScatterRule Meadow(GameObject prefab, int count, Vector2 window, float cull)
        {
            ScatterRule rule = Decor(prefab, count, ScatterZone.Inland, 0f, new Vector2(0.7f, 1.4f));
            rule.forestMin = window.x;
            rule.forestMax = window.y;
            rule.forestFade = 0.12f;
            rule.cullDistance = cull;
            rule.clearance = 0.3f;
            rule.attempts = 16;
            rule.sway = true;
            return rule;
        }

        static ScatterRule Gentle(ScatterRule rule)
        {
            rule.maxSlope = 20f;
            return rule;
        }

        static ScatterRule Coastal(ScatterRule rule)
        {
            rule.density = 0.4f;
            rule.minHeight = 0.6f;
            rule.maxHeight = 6f;
            return rule;
        }

        static ScatterRule Highland(ScatterRule rule)
        {
            rule.zone = ScatterZone.Highland;
            return rule;
        }

        static ScatterRule Lowland(ScatterRule rule)
        {
            rule.zone = ScatterZone.Lowland;
            return rule;
        }

        static ScatterRule Shore(ScatterRule rule)
        {
            rule.zone = ScatterZone.Lakeshore;
            rule.minHeight = 0.6f;
            return rule;
        }

        static ScatterRule Clustered(ScatterRule rule, float scale, float threshold)
        {
            rule.clusterScale = scale;
            rule.clusterThreshold = threshold;
            return rule;
        }

        static ScatterRule Decor(GameObject prefab, int count, ScatterZone zone, float spacing, Vector2 scale)
        {
            return new ScatterRule
            {
                name = prefab != null ? prefab.name : "Decoracao",
                prefab = prefab,
                count = count * 2,
                zone = zone,
                minHeight = zone == ScatterZone.Beach ? 0.15f : zone == ScatterZone.Pondside ? 0.15f : 1.6f,
                maxHeight = zone == ScatterZone.Beach ? 1.6f : 60f,
                maxSlope = 32f,
                minSpacing = spacing,
                minScale = scale.x,
                maxScale = scale.y,
                obstacleRadius = 0f,
                poiClearance = 1f,
                combine = true,
                castShadows = false,
                sink = 0.02f
            };
        }

        static ScatterRule Flowers(GameObject prefab, int count)
        {
            ScatterRule rule = Decor(prefab, count, ScatterZone.Inland, 2.5f, new Vector2(0.8f, 1.3f));
            rule.clusterScale = 0.05f;
            rule.clusterThreshold = 0.55f;
            rule.sway = true;
            return rule;
        }

        static PoiRule Poi(PoiKind kind, int count, Vector2 radius, float spacing, string[] names)
        {
            return new PoiRule { kind = kind, count = count, minReach = radius.x, maxReach = radius.y, minSpacing = spacing, names = names };
        }

        static DayNightColors IlhaColors()
        {
            return new DayNightColors { dayFogDensity = 0.0017f, nightFogDensity = 0.0045f, nightSunIntensity = 0.019f, nightSkyExposure = 0.055f };
        }

        static DayNightColors TundraColors()
        {
            return new DayNightColors
            {
                daySun = new Color(0.93f, 0.96f, 1f),
                horizonSun = new Color(1f, 0.72f, 0.56f),
                nightSun = new Color(0.5f, 0.62f, 0.96f),
                daySunIntensity = 1.12f,
                nightSunIntensity = 0.017f,
                dayAmbientSky = new Color(0.66f, 0.76f, 0.92f),
                dayAmbientEquator = new Color(0.6f, 0.66f, 0.74f),
                dayAmbientGround = new Color(0.5f, 0.53f, 0.58f),
                nightAmbientSky = new Color(0.03f, 0.035f, 0.053f),
                nightAmbientEquator = new Color(0.026f, 0.03f, 0.044f),
                nightAmbientGround = new Color(0.02f, 0.022f, 0.031f),
                dayFog = new Color(0.78f, 0.85f, 0.93f),
                duskFog = new Color(0.9f, 0.72f, 0.68f),
                nightFog = new Color(0.026f, 0.031f, 0.046f),
                dayFogDensity = 0.0018f,
                nightFogDensity = 0.0046f,
                daySkyTint = new Color(0.55f, 0.62f, 0.72f),
                nightSkyTint = new Color(0.14f, 0.19f, 0.4f),
                daySkyExposure = 1.15f,
                nightSkyExposure = 0.05f,
                daySkyGround = new Color(0.55f, 0.6f, 0.68f),
                water = new Color(0.24f, 0.48f, 0.6f),
                mapShallow = new Color32(130, 170, 196, 255),
                mapDeep = new Color32(34, 64, 104, 255),
                sunAzimuth = -40f
            };
        }

        static DayNightColors DesertColors()
        {
            return new DayNightColors
            {
                daySun = new Color(1f, 0.93f, 0.78f),
                horizonSun = new Color(1f, 0.55f, 0.3f),
                nightSun = new Color(0.6f, 0.62f, 0.92f),
                daySunIntensity = 1.4f,
                nightSunIntensity = 0.015f,
                dayAmbientSky = new Color(0.7f, 0.72f, 0.82f),
                dayAmbientEquator = new Color(0.68f, 0.6f, 0.5f),
                dayAmbientGround = new Color(0.5f, 0.4f, 0.3f),
                nightAmbientSky = new Color(0.038f, 0.04f, 0.06f),
                nightAmbientEquator = new Color(0.034f, 0.033f, 0.049f),
                nightAmbientGround = new Color(0.023f, 0.021f, 0.029f),
                dayFog = new Color(0.93f, 0.84f, 0.7f),
                duskFog = new Color(1f, 0.62f, 0.4f),
                nightFog = new Color(0.03f, 0.029f, 0.043f),
                dayFogDensity = 0.0015f,
                nightFogDensity = 0.0042f,
                daySkyTint = new Color(0.6f, 0.56f, 0.5f),
                nightSkyTint = new Color(0.18f, 0.17f, 0.38f),
                daySkyExposure = 1.35f,
                nightSkyExposure = 0.055f,
                dayAtmosphere = 1.2f,
                daySkyGround = new Color(0.62f, 0.52f, 0.42f),
                water = new Color(0.2f, 0.68f, 0.72f),
                mapShallow = new Color32(110, 214, 206, 255),
                mapDeep = new Color32(30, 104, 150, 255),
                sunAzimuth = -20f
            };
        }
    }
}
