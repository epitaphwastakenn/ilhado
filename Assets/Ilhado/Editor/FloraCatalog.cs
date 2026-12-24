using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed partial class WorldPropFactory
    {
        sealed class PineColors
        {
            public FloraPaint needles;
            public FloraPaint snow;
            public FloraPaint under;
            public FloraBark bark;
        }

        const float assumedLodBias = 2f;
        const float assumedViewSpan = 1.678f;
        const float farHandover = 210f;
        const float bushReach = 170f;

        void BuildFlora(WorldProps props)
        {
            IslandTrees(props);
            TundraTrees(props);
            DesertPlants(props);
            Undergrowth(props);
            Stones(props);
        }

        void IslandTrees(WorldProps props)
        {
            var leaves = new ClumpStyle { jitter = 0.16f, flatten = 0.4f, paint = FloraSmith.Foliage(Swatch.LeafLight, Swatch.LeafMid, Swatch.LeafDark, 0.4f) };
            var deepLeaves = new ClumpStyle { jitter = 0.17f, flatten = 0.42f, paint = FloraSmith.Foliage(Swatch.LeafMid, Swatch.LeafDark, Swatch.JungleLeafDark, 0.4f) };
            var jungle = new ClumpStyle { jitter = 0.18f, flatten = 0.5f, paint = FloraSmith.Foliage(Swatch.JungleLeafLight, Swatch.LeafDark, Swatch.JungleLeafDark, 0.4f) };
            var pink = new ClumpStyle { jitter = 0.17f, flatten = 0.4f, paint = Blossom(Swatch.BlossomPink, Swatch.BlossomPinkDark) };
            var yellow = new ClumpStyle { jitter = 0.17f, flatten = 0.4f, paint = Blossom(Swatch.BlossomYellow, Swatch.BlossomYellowDark) };
            var bark = new FloraBark(Swatch.BarkDark, 0.2f);
            var oldBark = new FloraBark(Swatch.BarkDark, 0.24f, FootMoss(2.6f, 0.62f));
            var paleBark = new FloraBark(Swatch.BarkGray, 0.19f);
            var kapokBark = new FloraBark(Swatch.BarkGray, 0.2f, FootMoss(1.9f, 0.55f));
            props.sapling = Tree("Muda Tropical", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 11, height = 2.2f, radius = 0.08f, lean = 0.08f, branches = 2, branchLow = 0.55f, branchHigh = 0.85f, lift = 0.55f, reach = 0.65f, clump = 0.62f, flatness = 0.9f, topClump = 1.15f, leaves = leaves, bark = bark }), 40f, leafBurst);
            props.tree = Tree("Arvore", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 13, height = 3.7f, radius = 0.24f, flare = 0.25f, branches = 4, branchLow = 0.55f, lift = 0.45f, reach = 1.9f, clump = 1.35f, flatness = 0.82f, fillers = 2, leaves = leaves, bark = bark }), 100f, leafBurst);
            props.roundTree = Tree("Arvore Frondosa", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 17, height = 3.2f, radius = 0.28f, flare = 0.3f, branches = 5, branchLow = 0.6f, lift = 0.3f, reach = 2.5f, clump = 1.45f, flatness = 0.72f, fillers = 3, leaves = deepLeaves, bark = bark }), 110f, leafBurst);
            props.tallTree = Tree("Arvore Alta", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 19, height = 6.6f, radius = 0.36f, flare = 0.4f, branches = 7, branchLow = 0.48f, lift = 0.48f, reach = 2.5f, taper = 0.45f, clump = 1.75f, flatness = 0.86f, fillers = 4, topClump = 1.2f, leaves = leaves, bark = bark }), 150f, leafBurst);
            props.giantTree = Tree("Arvore Antiga", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 23, height = 13.5f, radius = 0.85f, flare = 0.55f, lobes = 5, roots = 6, split = 0.38f, branches = 4, lift = 0.55f, reach = 5.4f, clump = 2.6f, flatness = 0.78f, fillers = 4, topClump = 1.2f, leaves = deepLeaves, bark = oldBark }), 300f, leafBurst);
            props.kapok = Tree("Sumauma", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 29, height = 15f, radius = 0.74f, flare = 1.2f, lobes = 5, branches = 7, branchLow = 0.8f, branchHigh = 0.97f, lift = 0.24f, reach = 4.8f, clump = 2.4f, flatness = 0.58f, fillers = 5, topClump = 1.15f, leaves = jungle, bark = kapokBark }), 260f, leafBurst);
            props.ipePink = Tree("Ipe Rosa", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 31, height = 3.9f, radius = 0.22f, flare = 0.2f, lean = 0.14f, branches = 4, lift = 0.5f, reach = 2.1f, clump = 1.25f, flatness = 0.8f, fillers = 2, leaves = pink, bark = paleBark }), 100f, leafBurst);
            props.ipeYellow = Tree("Ipe Amarelo", s => FloraModels.LeafTree(s, new LeafTreeShape { seed = 37, height = 4.2f, radius = 0.23f, flare = 0.2f, lean = 0.1f, branches = 5, lift = 0.55f, reach = 1.9f, clump = 1.2f, flatness = 0.85f, fillers = 2, leaves = yellow, bark = paleBark }), 100f, leafBurst);
            var palmLeaf = new FrondStyle { width = 0.66f, droop = 0.8f, fold = 0.3f, front = Swatch.PalmLeaf, back = Swatch.LeafMid };
            props.palm = Tree("Palmeira", s => FloraModels.Palm(s, new PalmShape { seed = 41, height = 6.6f, curve = 1.2f, fronds = 12, frondLength = 4.1f, young = 4, leaf = palmLeaf }), 80f, palmBurst);
            props.palmCurved = Tree("Palmeira Curva", s => FloraModels.Palm(s, new PalmShape { seed = 43, height = 6.2f, curve = 2.5f, fronds = 13, frondLength = 4.2f, droop = 1.1f, young = 4, leaf = palmLeaf }), 80f, palmBurst);
            props.palmLeaning = Tree("Palmeira Torta", s => FloraModels.Palm(s, new PalmShape { seed = 47, height = 7.6f, curve = 1.7f, wave = 0.9f, fronds = 12, frondLength = 4.3f, young = 4, fruits = 5, leaf = palmLeaf }), 90f, palmBurst);
        }

        void TundraTrees(WorldProps props)
        {
            FloraPaint needles = FloraSmith.Foliage(Swatch.PineLight, Swatch.PineMid, Swatch.PineDark, 0.3f);
            FloraPaint under = FloraSmith.Solid(Swatch.PineDark);
            var pineBark = new FloraBark(Swatch.BarkDark, 0.23f);
            var green = new PineColors { needles = needles, under = under, bark = pineBark };
            var white = new PineColors { needles = needles, snow = FloraSmith.Solid(Swatch.Snow), under = under, bark = pineBark };
            props.pineSapling = Tree("Pinheiro Jovem", s => FloraModels.Pine(s, PineShapeOf(51, 2.7f, 0.07f, false, green)), 40f, needleBurst);
            props.pine = Tree("Pinheiro", s => FloraModels.Pine(s, PineShapeOf(53, 7.2f, 0.2f, false, green)), 100f, needleBurst);
            props.tallPine = Tree("Pinheiro Alto", s => FloraModels.Pine(s, PineShapeOf(55, 12f, 0.3f, false, green)), 150f, needleBurst);
            props.giantPine = Tree("Pinheiro Antigo", s => FloraModels.Pine(s, PineShapeOf(57, 17f, 0.55f, true, green)), 280f, needleBurst);
            props.snowySapling = Tree("Pinheiro Jovem Nevado", s => FloraModels.Pine(s, PineShapeOf(59, 2.7f, 0.07f, false, white)), 40f, snowBurst);
            props.snowyPine = Tree("Pinheiro Nevado", s => FloraModels.Pine(s, PineShapeOf(61, 7.2f, 0.2f, false, white)), 100f, snowBurst);
            props.snowyTallPine = Tree("Pinheiro Alto Nevado", s => FloraModels.Pine(s, PineShapeOf(63, 12f, 0.3f, false, white)), 150f, snowBurst);
            props.snowyGiantPine = Tree("Pinheiro Antigo Nevado", s => FloraModels.Pine(s, PineShapeOf(65, 17f, 0.55f, true, white)), 280f, snowBurst);
            var birchLeaves = new ClumpStyle { jitter = 0.24f, flatten = 0.35f, paint = FloraSmith.Foliage(Swatch.BirchLeaf, Swatch.LeafMid, Swatch.LeafDark, 0.45f) };
            var goldLeaves = new ClumpStyle { jitter = 0.24f, flatten = 0.35f, paint = FloraSmith.Foliage(Swatch.BirchLeafGold, Swatch.BlossomYellowDark, Swatch.BarkLight, 0.45f) };
            props.birch = Tree("Betula", s => FloraModels.Birch(s, new BirchShape { seed = 71, height = 8.6f, radius = 0.16f, branches = 5, reach = 1.5f, clump = 1.1f, leaves = birchLeaves }), 90f, leafBurst);
            props.goldenBirch = Tree("Betula Dourada", s => FloraModels.Birch(s, new BirchShape { seed = 73, height = 7.9f, radius = 0.15f, branches = 4, reach = 1.4f, clump = 1.05f, lean = 0.08f, leaves = goldLeaves }), 90f, leafBurst);
            props.snag = Tree("Pinheiro Morto", s => FloraModels.Snag(s, 77, 8.5f, 0.3f, new FloraBark(Swatch.BarkGray, 0.22f, FloraCoat.Lying(Swatch.Snow, 0.25f, 0.8f, 1f, 0.06f))), 60f, snowBurst);
            props.deadSnowy = Tree("Arvore Seca Nevada", s => FloraModels.DeadTree(s, new DeadShape { seed = 79, height = 5.8f, radius = 0.32f, branches = 6, reach = 2.3f, bark = new FloraBark(Swatch.DeadWood, 0.22f, FloraCoat.Lying(Swatch.Snow, 0.2f, 0.8f, 1f, 0.06f)) }), 80f, snowBurst);
        }

        static PineShape PineShapeOf(int seed, float height, float radius, bool giant, PineColors colors)
        {
            float scale = height / 7.2f;
            return new PineShape
            {
                seed = seed,
                height = height,
                radius = radius,
                flare = giant ? 0.5f : height > 10f ? 0.22f : 0f,
                baseTier = giant ? 3.2f : Mathf.Max(0.35f, 1f * scale),
                spread = giant ? 3.7f : height > 10f ? 2.5f : height < 4f ? 1f : 2.15f,
                topSpread = height > 10f ? 0.22f : 0.3f,
                tiers = giant ? 8 : height > 10f ? 7 : height < 4f ? 3 : 5,
                droop = giant ? 0.6f : height < 4f ? 0.18f : 0.38f,
                overlap = height > 10f ? 2f : 2.2f,
                irregular = giant ? 1f : 0.25f,
                points = height < 4f ? 7 : 9,
                needles = colors.needles,
                snow = colors.snow,
                under = colors.under,
                bark = colors.bark
            };
        }

        void DesertPlants(WorldProps props)
        {
            var dateLeaf = new FrondStyle { width = 0.48f, droop = 0.62f, fold = 0.38f, front = Swatch.LeafMid, back = Swatch.LeafDark };
            var deadLeaf = new FrondStyle { width = 0.3f, droop = 0.1f, fold = 0.3f, front = Swatch.DryBush, back = Swatch.DeadWood };
            props.datePalm = Tree("Tamareira", s => FloraModels.Palm(s, new PalmShape { seed = 81, height = 7.2f, curve = 0.45f, radius = 0.3f, fronds = 16, frondLength = 3.3f, droop = 0.8f, young = 5, dead = 9, fruits = 3, dates = true, fruit = Swatch.ClothOrange, head = Swatch.DeadWood, ringA = Swatch.BarkDark, ringB = Swatch.BarkLight, leaf = dateLeaf, deadLeaf = deadLeaf }), 90f, palmBurst);
            var dryBark = new FloraBark(Swatch.DeadWood, 0.24f);
            props.deadTree = Tree("Arvore Seca", s => FloraModels.DeadTree(s, new DeadShape { seed = 83, height = 4.4f, radius = 0.24f, branches = 4, reach = 1.6f, lean = 0.12f, bark = dryBark }), 70f, dustBurst);
            props.bigDeadTree = Tree("Arvore Seca Grande", s => FloraModels.DeadTree(s, new DeadShape { seed = 85, height = 6.9f, radius = 0.4f, branches = 6, reach = 2.5f, lean = 0.16f, bark = dryBark }), 120f, dustBurst);
            props.joshua = Tree("Arvore de Josue", s => FloraModels.Joshua(s, 87, 1.4f, 0.18f, 2), 80f, dustBurst);
            props.bigJoshua = Tree("Arvore de Josue Grande", s => FloraModels.Joshua(s, 89, 2.1f, 0.25f, 3), 120f, dustBurst);
            props.acacia = Tree("Acacia", s => FloraModels.Acacia(s, 91, 6.4f, 4.3f), 110f, leafBurst);
            props.saguaro = Cactus("Cacto", s => FloraModels.Saguaro(s, 93, 4.4f, 0.32f, 3, true), true);
            props.saguaroMedium = Cactus("Cacto Medio", s => FloraModels.Saguaro(s, 95, 3.3f, 0.28f, 1, false), true);
            props.saguaroYoung = Cactus("Cacto Jovem", s => FloraModels.Saguaro(s, 97, 1.7f, 0.24f, 0, false), false);
            props.barrel = Cactus("Cacto Barril", s => FloraModels.Barrel(s, 99, 0.36f, Swatch.BlossomYellow), false);
            var fruitSpots = new List<Vector3>();
            props.pricklyPear = Cactus("Palma", s =>
            {
                fruitSpots.Clear();
                FloraModels.PricklyPear(s, 101, 2, fruitSpots);
                var fruit = new ClumpStyle { jitter = 0.1f, flatten = 0f, paint = FloraSmith.Solid(Swatch.CactusFlower) };
                for (int i = 0; i < fruitSpots.Count; i++) s.Clump(fruitSpots[i], new Vector3(0.06f, 0.075f, 0.06f), fruit, 300 + i);
            }, false);
            props.fruitCactus = FruitCactus();
        }

        void Undergrowth(WorldProps props)
        {
            var bushLeaves = new ClumpStyle { jitter = 0.2f, flatten = 0.55f, paint = FloraSmith.Foliage(Swatch.BushGreen, Swatch.LeafMid, Swatch.LeafDark, 0.45f) };
            var snowyLeaves = new ClumpStyle { jitter = 0.2f, flatten = 0.55f, paint = FloraSmith.Foliage(Swatch.PineMid, Swatch.PineDark, Swatch.PineDark, 0.4f), coat = FloraCoat.Lying(Swatch.Snow, 0.2f, 0.85f, 1f, 0.06f) };
            props.bush = Plant("Arbusto", s => FloraModels.Bush(s, 111, 0.62f, bushLeaves), true, false);
            props.bushLarge = Plant("Arbusto Grande", s => FloraModels.Bush(s, 113, 1.05f, bushLeaves), true, false);
            props.snowyBush = Plant("Arbusto Nevado", s => FloraModels.Bush(s, 115, 0.8f, snowyLeaves), true, false);
            props.fern = Plant("Samambaia", s => FloraModels.Fern(s, 117, 0.9f, Swatch.FernGreen, Swatch.LeafDark), false, true);
            props.fernLarge = Plant("Samambaia Grande", s => FloraModels.Fern(s, 119, 1.45f, Swatch.FernGreen, Swatch.JungleLeafDark), false, true);
            props.groundCover = Plant("Folhagem", s => FloraModels.GroundCover(s, 125, 0.55f, Swatch.LeafDark, Swatch.JungleLeafDark), false, true);
            props.twigs = Plant("Galhos", s => FloraModels.Twigs(s, 127, 1.1f, Swatch.DeadWood, Swatch.BarkDark), false, true);
            props.mushrooms = Plant("Cogumelos", s => FloraModels.Mushrooms(s, 121, 3, Swatch.MushroomRed, Swatch.MushroomCream), false, false);
            props.brownMushrooms = Plant("Cogumelos Marrons", s => FloraModels.Mushrooms(s, 123, 4, Swatch.BarkLight, Swatch.PlankLight), false, false);
            var mossy = new FloraBark(Swatch.BarkDark, 0.22f, FloraCoat.Lying(Swatch.MossGreen, -0.1f, 0.9f, 0.8f, 0.09f));
            var snowyBark = new FloraBark(Swatch.BarkDark, 0.22f, FloraCoat.Lying(Swatch.Snow, 0.2f, 0.95f, 0.75f, 0.07f));
            var dryBark = new FloraBark(Swatch.DeadWood, 0.24f);
            props.log = Log("Tronco Caido", s => FloraModels.Log(s, 131, 4.4f, 0.36f, mossy), 4.4f, 0.36f);
            props.snowyLog = Log("Tronco Caido Nevado", s => FloraModels.Log(s, 133, 4.6f, 0.34f, snowyBark, true), 4.6f, 0.34f);
            props.dryLog = Log("Tronco Seco", s => FloraModels.Log(s, 135, 3.6f, 0.28f, dryBark), 3.6f, 0.28f);
            props.stump = Stump("Toco", s => FloraModels.Stump(s, 141, 0.42f, 0.55f, mossy), 0.42f, 0.55f);
            props.snowyStump = Stump("Toco Nevado", s => FloraModels.Stump(s, 143, 0.38f, 0.5f, snowyBark, true), 0.38f, 0.5f);
            props.dryStump = Stump("Toco Seco", s => FloraModels.Stump(s, 145, 0.32f, 0.45f, dryBark), 0.32f, 0.45f);
            props.berryBush = BerryBush("Arbusto de Frutinhas", false);
            props.snowyBerryBush = BerryBush("Arbusto Nevado de Frutinhas", true);
        }

        void Stones(WorldProps props)
        {
            FloraPaint grayRock = FloraSmith.Foliage(Swatch.RockLight, Swatch.RockMid, Swatch.RockDark, 0.35f);
            FloraCoat rockMoss = FloraCoat.Lying(Swatch.MossGreen, 0.25f, 1f, 0.7f, 0.09f);
            FloraCoat rockSnow = FloraCoat.Lying(Swatch.Snow, 0.35f, 0.95f, 1f, 0.05f);
            FloraPaint tundraRock = FloraSmith.Foliage(Swatch.TundraRock, Swatch.TundraRock, Swatch.RockDark, 0.35f);
            FloraPaint desertRock = FloraSmith.Foliage(Swatch.Sandstone, Swatch.SandstoneDark, Swatch.Clay, 0.35f);
            FloraPaint islandMetal = FloraSmith.Foliage(Swatch.RockMid, Swatch.RockMid, Swatch.RockDark, 0.3f);
            FloraPaint tundraMetal = FloraSmith.Foliage(Swatch.TundraRock, Swatch.TundraRock, Swatch.RockDark, 0.3f);
            FloraPaint desertMetal = FloraSmith.Foliage(Swatch.SandstoneDark, Swatch.SandstoneDark, Swatch.Clay, 0.3f);
            var stone = new NodeSpec { kind = ResourceKind.Stone, maxHealth = 120f, itemId = "pedra", yieldPerHit = 5, hitVfx = rockChips, depleteVfx = dustBurst, vfxHeight = 0.5f };
            var metal = new NodeSpec { kind = ResourceKind.Metal, maxHealth = 150f, itemId = "metal", yieldPerHit = 3, hitVfx = sparks, depleteVfx = dustBurst, vfxHeight = 0.6f };
            props.rockIsland = Stone("Pedra", s => FloraModels.Rock(s, new RockShape { seed = 201, size = 0.78f, stretch = 1.15f, height = 0.72f, chunks = 1, paint = grayRock, coat = rockMoss }), stone);
            props.slabIsland = Stone("Pedra Achatada", s => FloraModels.Rock(s, new RockShape { seed = 203, size = 0.8f, stretch = 1.45f, height = 0.5f, chunks = 2, slab = true, paint = grayRock, coat = rockMoss }), stone);
            props.rockTundra = Stone("Pedra da Tundra", s => FloraModels.Rock(s, new RockShape { seed = 205, size = 0.8f, stretch = 1.2f, height = 0.75f, chunks = 1, paint = tundraRock, coat = rockSnow }), stone);
            props.slabTundra = Stone("Pedra Achatada da Tundra", s => FloraModels.Rock(s, new RockShape { seed = 207, size = 0.82f, stretch = 1.4f, height = 0.52f, chunks = 2, slab = true, paint = tundraRock, coat = rockSnow }), stone);
            props.rockDesert = Stone("Pedra do Deserto", s => FloraModels.Rock(s, new RockShape { seed = 209, size = 0.8f, stretch = 1.2f, height = 0.7f, chunks = 1, paint = desertRock }), stone);
            props.slabDesert = Stone("Pedra Achatada do Deserto", s => FloraModels.Rock(s, new RockShape { seed = 211, size = 0.85f, stretch = 1.5f, height = 0.46f, chunks = 2, slab = true, paint = desertRock }), stone);
            props.metalIsland = Stone("Rocha com Metal", s => MetalRock(s, 213, islandMetal, null), metal);
            props.metalTundra = Stone("Rocha com Metal da Tundra", s => MetalRock(s, 215, tundraMetal, rockSnow), metal);
            props.metalDesert = Stone("Rocha com Metal do Deserto", s => MetalRock(s, 217, desertMetal, null), metal);
            props.boulderIsland = Stone("Rochedo", s => FloraModels.Rock(s, new RockShape { seed = 221, size = 2.1f, stretch = 1.15f, height = 0.78f, chunks = 3, jitter = 0.2f, paint = grayRock, coat = rockMoss }), null);
            props.tallBoulderIsland = Stone("Rochedo Alto", s => FloraModels.Rock(s, new RockShape { seed = 223, size = 1.55f, stretch = 1.05f, height = 1.35f, chunks = 2, jitter = 0.24f, paint = grayRock, coat = rockMoss }), null);
            props.boulderTundra = Stone("Rochedo Nevado", s => FloraModels.Rock(s, new RockShape { seed = 225, size = 2.1f, stretch = 1.2f, height = 0.8f, chunks = 3, jitter = 0.26f, paint = tundraRock, coat = rockSnow }), null);
            props.tallBoulderTundra = Stone("Rochedo Alto Nevado", s => FloraModels.Rock(s, new RockShape { seed = 227, size = 1.6f, stretch = 1f, height = 1.4f, chunks = 2, jitter = 0.28f, paint = tundraRock, coat = rockSnow }), null);
            props.boulderDesert = Stone("Pilar de Arenito", s => FloraModels.Hoodoo(s, 229, 4.6f), null);
            props.mesaRock = Stone("Rochedo de Arenito", s => FloraModels.Rock(s, new RockShape { seed = 231, size = 2.2f, stretch = 1.3f, height = 0.7f, chunks = 2, jitter = 0.16f, slab = true, paint = desertRock }), null);
        }

        static void MetalRock(FloraSmith s, int seed, FloraPaint paint, FloraCoat coat)
        {
            FloraModels.Rock(s, new RockShape { seed = seed, size = 0.95f, stretch = 1.1f, height = 0.78f, chunks = 1, paint = paint, coat = coat });
            FloraModels.Ore(s, seed + 1, new Vector3(0f, 0.95f * 0.78f * 0.55f, 0f), new Vector3(0.95f * 1.1f, 0.95f * 0.78f, 0.95f), s.high ? 8 : 5);
        }

        static FloraCoat FootMoss(float height, float share)
        {
            return new FloraCoat { swatch = Swatch.MossGreen, soft = 0.1f, weight = (point, normal) => Mathf.Max(0.8f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.1f, 0.9f, normal.y)), share * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(height, 0f, point.y))) };
        }

        static FloraPaint Blossom(Swatch light, Swatch dark)
        {
            return (normal, along, speckle) => normal.y + (speckle - 0.5f) * 0.5f > -0.12f ? light : dark;
        }

        (FloraSmith high, FloraSmith low) Model(string name, System.Action<FloraSmith> model)
        {
            int salt = WorldNoise.StableHash(name);
            var high = new FloraSmith(true, salt);
            model(high);
            var low = new FloraSmith(false, salt);
            model(low);
            return (high, low);
        }

        Mesh FarMesh(string name, System.Action<FloraSmith> model)
        {
            var far = new FloraSmith(WorldNoise.StableHash(name));
            model(far);
            return BuildKit.SaveMesh(far.kit, meshFolder + "/" + name + " Longe.asset");
        }

        Mesh BurntMesh(string name, System.Action<FloraSmith> model, bool far)
        {
            int salt = WorldNoise.StableHash(name);
            FloraSmith smith = far ? new FloraSmith(salt) : new FloraSmith(true, salt);
            smith.charred = true;
            model(smith);
            return BuildKit.SaveMesh(smith.ToMesh(name), meshFolder + "/" + name + (far ? " Queimada Longe.asset" : " Queimada.asset"));
        }

        static float CullFraction(float size, float distance) => assumedLodBias * size / (assumedViewSpan * distance);

        GameObject LodObject(string name, FloraSmith high, FloraSmith low, float nearDistance, float cullFraction, Material skin = null)
        {
            if (skin == null) skin = lit;
            Mesh nearMesh = BuildKit.SaveMesh(high.ToMesh(name), meshFolder + "/" + name + ".asset");
            Mesh farMesh = BuildKit.SaveMesh(low.ToMesh(name), meshFolder + "/" + name + " LOD1.asset");
            GameObject root = BuildKit.NewObject(name, null, Layers.world);
            MeshRenderer near = BuildKit.AddMesh(root, nearMesh, skin, true);
            GameObject farObject = BuildKit.NewObject("LOD1", root.transform, Layers.world);
            MeshRenderer far = BuildKit.AddMesh(farObject, farMesh, skin, false);
            far.receiveShadows = true;
            Bounds bounds = nearMesh.bounds;
            float size = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            float nearFraction = Mathf.Max(cullFraction * 1.5f, assumedLodBias * size / (assumedViewSpan * nearDistance));
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(nearFraction, new Renderer[] { near }), new LOD(cullFraction, new Renderer[] { far }) });
            group.RecalculateBounds();
            return root;
        }

        static void AddStem(GameObject root, FloraSmith smith)
        {
            Vector3 top = smith.stemTop.y > 0.1f ? smith.stemTop : Vector3.up * Mathf.Max(0.5f, smith.top * 0.5f);
            float radius = smith.stemRadius > 0.01f ? smith.stemRadius : Mathf.Max(0.08f, smith.trunk * 0.6f);
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.direction = 1;
            capsule.radius = radius;
            capsule.height = top.y + radius * 2f;
            capsule.center = new Vector3(top.x * 0.5f, top.y * 0.5f, top.z * 0.5f);
        }

        FloraPrefab Tree(string name, System.Action<FloraSmith> model, float health, GameObject burst)
        {
            var (high, low) = Model(name, model);
            float size = Mathf.Max(high.top, high.crown * 2f);
            GameObject root = LodObject(name, high, low, 80f + size * 1.5f, CullFraction(size, farHandover), FireMaterials.tree);
            AddStem(root, high);
            float vfxHeight = Mathf.Clamp(high.top * 0.42f, 1.2f, 6f);
            ResourceNode node = AddNode(root, new NodeSpec { kind = ResourceKind.Wood, maxHealth = health, itemId = "madeira", yieldPerHit = 6, hitVfx = woodChips, depleteVfx = burst, vfxHeight = vfxHeight });
            node.burntMesh = BurntMesh(name, model, false);
            node.burntFarMesh = BurntMesh(name, model, true);
            if (name.StartsWith("Palmeira"))
            {
                node.bonusItemId = "coco";
                node.bonusChance = 0.4f;
            }
            return new FloraPrefab { prefab = Save(root), info = high.info, far = FarMesh(name, model) };
        }

        FloraPrefab Cactus(string name, System.Action<FloraSmith> model, bool tall)
        {
            var (high, low) = Model(name, model);
            float size = Mathf.Max(high.top, high.crown * 2f);
            GameObject root = LodObject(name, high, low, 70f + size * 1.5f, tall ? CullFraction(size, farHandover) : 0.016f);
            AddStem(root, high);
            return new FloraPrefab { prefab = Save(root), info = high.info, far = tall ? FarMesh(name, model) : null };
        }

        FloraPrefab Stone(string name, System.Action<FloraSmith> model, NodeSpec? spec)
        {
            var (high, low) = Model(name, model);
            float size = Mathf.Max(high.top, high.crown * 2f);
            GameObject root = LodObject(name, high, low, 30f + size * 6f, spec.HasValue ? 0.02f : 0.012f, high.isCoated ? FireMaterials.floraWood : null);
            Mesh nearMesh = root.GetComponent<MeshFilter>().sharedMesh;
            var meshCollider = root.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = nearMesh;
            meshCollider.convex = true;
            if (spec.HasValue) AddNode(root, spec.Value);
            FloraInfo info = high.info;
            info.trunk = HorizontalReach(nearMesh);
            return new FloraPrefab { prefab = Save(root), info = info };
        }

        static float HorizontalReach(Mesh mesh)
        {
            float reach = 0f;
            Vector3[] vertices = mesh.vertices;
            for (int i = 0; i < vertices.Length; i++) reach = Mathf.Max(reach, new Vector2(vertices[i].x, vertices[i].z).magnitude);
            return reach;
        }

        FloraPrefab Log(string name, System.Action<FloraSmith> model, float length, float radius)
        {
            var (high, low) = Model(name, model);
            GameObject root = LodObject(name, high, low, 45f, 0.02f);
            Repaint(root, FireMaterials.floraWood);
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.direction = 0;
            capsule.radius = radius;
            capsule.height = length;
            capsule.center = new Vector3(0f, radius * 0.6f, 0f);
            FloraInfo info = high.info;
            info.trunk = radius;
            info.crown = length * 0.5f;
            return new FloraPrefab { prefab = Save(root), info = info };
        }

        FloraPrefab Stump(string name, System.Action<FloraSmith> model, float radius, float height)
        {
            var (high, low) = Model(name, model);
            GameObject root = LodObject(name, high, low, 35f, 0.02f);
            Repaint(root, FireMaterials.floraWood);
            var capsule = root.AddComponent<CapsuleCollider>();
            capsule.direction = 1;
            capsule.radius = radius * 1.05f;
            capsule.height = height + 0.4f;
            capsule.center = new Vector3(0f, (height - 0.4f) * 0.5f, 0f);
            return new FloraPrefab { prefab = Save(root), info = high.info };
        }

        FloraPrefab Plant(string name, System.Action<FloraSmith> model, bool shadows, bool high)
        {
            var smith = new FloraSmith(high, WorldNoise.StableHash(name));
            model(smith);
            GameObject root = Repaint(SaveProp(name, smith.ToMesh(name), shadows), FireMaterials.flora);
            return new FloraPrefab { prefab = Save(root), info = smith.info };
        }

        FloraPrefab BerryBush(string name, bool snowy)
        {
            var center = new Vector3(0f, 0.5f, 0f);
            var radii = new Vector3(0.68f, 0.52f, 0.64f);
            var smith = new FloraSmith(true, WorldNoise.StableHash(name));
            FloraPaint leaves = FloraSmith.Foliage(Swatch.BushGreen, Swatch.BushGreen, Swatch.LeafDark, 0.45f);
            var style = new ClumpStyle { jitter = 0.16f, flatten = 0.5f, paint = leaves, coat = snowy ? FloraCoat.Lying(Swatch.Snow, 0.15f, 0.8f, 1f, 0.06f) : null };
            smith.Clump(center, radii, style, 3);
            smith.Clump(new Vector3(0.36f, 0.36f, 0.24f), new Vector3(0.44f, 0.36f, 0.4f), style, 8);
            smith.Clump(new Vector3(-0.34f, 0.34f, -0.22f), new Vector3(0.42f, 0.34f, 0.38f), style, 13);
            smith.Clump(new Vector3(-0.1f, 0.3f, 0.4f), new Vector3(0.36f, 0.3f, 0.34f), style, 17);
            Mesh bodyMesh = BuildKit.SaveMesh(smith.ToMesh(name), meshFolder + "/" + name + ".asset");
            GameObject root = BuildKit.NewObject(name, null, Layers.world);
            MeshRenderer body = BuildKit.AddMesh(root, bodyMesh, smith.isCoated ? FireMaterials.floraWood : lit, true);
            var berryKit = new MeshKit();
            const int berryCount = 11;
            for (int i = 0; i < berryCount; i++)
            {
                float angle = i * goldenAngle;
                float y = Mathf.Lerp(0.78f, -0.05f, (i + 0.5f) / berryCount);
                float ring = Mathf.Sqrt(1f - y * y);
                var direction = new Vector3(Mathf.Cos(angle) * ring, y, Mathf.Sin(angle) * ring);
                berryKit.Blob(center + Vector3.Scale(direction, radii) * 1.06f, Vector3.one * 0.1f, 0, 0.12f, 40 + i, Swatch.Berry);
            }
            Mesh berryMesh = BuildKit.SaveMesh(berryKit, meshFolder + "/" + name + " Frutinhas.asset");
            GameObject berries = BuildKit.NewObject("Frutinhas", root.transform, Layers.world);
            MeshRenderer berryRenderer = BuildKit.AddMesh(berries, berryMesh, lit, false);
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(CullFraction(1.9f, bushReach), new Renderer[] { body, berryRenderer }) });
            group.RecalculateBounds();
            AddInteraction(root, center, 1f);
            AddNode(root, new NodeSpec { kind = ResourceKind.Berry, maxHealth = 30f, itemId = "frutinhas", yieldPerHit = 3, hitVfx = null, depleteVfx = berryBurst, vfxHeight = 0.6f });
            root.GetComponent<ResourceNode>().berries = berries.transform;
            return new FloraPrefab { prefab = Save(root), info = smith.info };
        }

        FloraPrefab FruitCactus()
        {
            const string name = "Cacto com Frutos";
            var spots = new List<Vector3>();
            var smith = new FloraSmith(true, WorldNoise.StableHash(name));
            FloraModels.PricklyPear(smith, 103, 2, spots);
            Mesh bodyMesh = BuildKit.SaveMesh(smith.kit, meshFolder + "/" + name + ".asset");
            GameObject root = BuildKit.NewObject(name, null, Layers.world);
            MeshRenderer body = BuildKit.AddMesh(root, bodyMesh, lit, true);
            var fruitKit = new MeshKit();
            for (int i = 0; i < spots.Count; i++) fruitKit.Blob(spots[i], new Vector3(0.075f, 0.095f, 0.075f), 0, 0.1f, 50 + i, Swatch.ClothPink);
            Mesh fruitMesh = BuildKit.SaveMesh(fruitKit, meshFolder + "/Frutos do Cacto.asset");
            GameObject fruits = BuildKit.NewObject("Frutinhas", root.transform, Layers.world);
            MeshRenderer fruitRenderer = BuildKit.AddMesh(fruits, fruitMesh, lit, false);
            var sphere = root.AddComponent<SphereCollider>();
            sphere.center = new Vector3(0f, 0.55f, 0f);
            sphere.radius = 0.55f;
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(CullFraction(1.9f, bushReach), new Renderer[] { body, fruitRenderer }) });
            group.RecalculateBounds();
            AddInteraction(root, new Vector3(0f, 0.7f, 0f), 1.15f);
            AddNode(root, new NodeSpec { kind = ResourceKind.Berry, maxHealth = 30f, itemId = "frutinhas", yieldPerHit = 3, hitVfx = null, depleteVfx = berryBurst, vfxHeight = 0.9f });
            root.GetComponent<ResourceNode>().berries = fruits.transform;
            return new FloraPrefab { prefab = Save(root), info = smith.info };
        }
    }
}
