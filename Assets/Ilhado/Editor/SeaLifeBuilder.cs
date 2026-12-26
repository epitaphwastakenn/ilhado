using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class SeaLifeBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Mar";
        static readonly Vector2 anyDepth = new Vector2(1.2f, 14f);
        static readonly Vector2 midDepth = new Vector2(1.7f, 14f);
        static readonly Vector2 sandDepth = new Vector2(0.7f, 14f);

        sealed class Paint
        {
            public Material rigid;
            public Material soft;
            public Material fan;
            public Material fish;
        }

        public static void Configure(GameObject water)
        {
            var paint = new Paint { rigid = Style("CoralMar", 0f, 0f, 0.15f), soft = Style("PlantaMar", 0.36f, 0f, 0.62f), fan = Style("LequeMar", 0.1f, 0f, 0.3f), fish = Style("PeixeMar", 0f, 1f, 0.1f) };
            var island = new SeaLifeSet { biome = Biome.Island, plants = IslandPlants(paint), fish = IslandFish(paint) };
            var tundra = new SeaLifeSet { biome = Biome.Tundra, plants = TundraPlants(paint), fish = TundraFish(paint) };
            var desert = new SeaLifeSet { biome = Biome.Desert, plants = DesertPlants(paint), fish = DesertFish(paint) };
            water.AddComponent<SeaLife>().sets = new[] { island, tundra, desert, CavernLife() };
        }

        static Material Style(string name, float sway, float swim, float lift)
        {
            Shader shader = Shader.Find("Ilhado/SeaLife");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/SeaLife\" não encontrado.");
            var material = new Material(shader) { name = name, enableInstancing = true };
            material.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(AssetPaths.paletteTexture));
            material.SetFloat("_Sway", sway);
            material.SetFloat("_Swim", swim);
            material.SetFloat("_Lift", lift);
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/" + name + ".mat");
        }

        static Mesh Keep(string name, MeshKit kit) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static SeaPlantKind Plant(
            string name,
            MeshKit kit,
            Material material,
            SeaHabitat habitat,
            float share,
            Vector2 depth,
            float small,
            float big
        )
        {
            Mesh mesh = Keep(name, kit);
            return new SeaPlantKind { name = name, mesh = mesh, material = material, habitat = habitat, share = share, depth = depth, scale = new Vector2(small, big), tall = mesh.bounds.max.y, tilt = material.GetFloat("_Sway") > 0f ? 0.25f : 0.8f };
        }

        static SeaPlantKind Fresh(SeaPlantKind kind)
        {
            kind.fresh = true;
            return kind;
        }

        static SeaFishKind Shoal(
            string name,
            MeshKit kit,
            Material material,
            float share,
            int few,
            int many,
            Vector2 size,
            float spread,
            float speed,
            float shallow
        )
        {
            return new SeaFishKind { name = name, mesh = Keep(name, kit), material = material, share = share, count = new Vector2Int(few, many), size = size, spread = spread, speed = speed, depth = new Vector2(shallow, 14f) };
        }

        static SeaFishKind Fresh(SeaFishKind kind)
        {
            kind.fresh = true;
            return kind;
        }

        static SeaPlantKind[] IslandPlants(Paint p)
        {
            return new[]
            {
                Plant("CapimMarA", SeaLifeModels.Meadow(3, 5, 6, 0.62f, Swatch.JungleLeafDark, Swatch.GrassDark, Swatch.GrassLight), p.soft, SeaHabitat.Meadow, 3f, anyDepth, 0.75f, 1.35f),
                Plant("CapimMarB", SeaLifeModels.Meadow(8, 4, 6, 0.95f, Swatch.JungleLeafDark, Swatch.JungleLeafLight, Swatch.OasisGrass), p.soft, SeaHabitat.Meadow, 1.6f, midDepth, 0.8f, 1.3f),
                Plant("AlgaLonga", SeaLifeModels.Kelp(2, 1.9f, 8, 0.3f, Swatch.ClothOlive, Swatch.PalmLeaf, Swatch.JoshuaLeaf), p.soft, SeaHabitat.Meadow, 0.7f, new Vector2(2.6f, 14f), 0.7f, 1.35f),
                Plant("CoralChifreRosa", SeaLifeModels.Staghorn(4, Swatch.BlossomPink, Swatch.CharBlush), p.rigid, SeaHabitat.Reef, 1.5f, midDepth, 0.9f, 1.7f),
                Plant("CoralChifreLaranja", SeaLifeModels.Staghorn(9, Swatch.ClothOrange, Swatch.HotSpark), p.rigid, SeaHabitat.Reef, 1.2f, midDepth, 0.9f, 1.6f),
                Plant("CoralMesa", SeaLifeModels.Table(5, Swatch.HayDark, Swatch.PlasterCream, Swatch.Cinder), p.rigid, SeaHabitat.Reef, 0.8f, midDepth, 0.8f, 1.5f),
                Plant("CoralCerebro", SeaLifeModels.Brain(6, Swatch.MeadowGrass, Swatch.OasisGrass), p.rigid, SeaHabitat.Reef, 0.9f, anyDepth, 0.6f, 1.5f),
                Plant("LequeRoxo", SeaLifeModels.Fan(7, Swatch.BossDark, Swatch.BossLight, Swatch.FleaDark), p.fan, SeaHabitat.Reef, 0.9f, midDepth, 0.8f, 1.6f),
                Plant("EsponjaTubo", SeaLifeModels.Tubes(3, Swatch.BlossomYellow, Swatch.PlasterCream, Swatch.BlossomYellowDark), p.rigid, SeaHabitat.Reef, 0.8f, midDepth, 0.9f, 1.5f),
                Plant("AnemonaMar", SeaLifeModels.Anemone(5, Swatch.BlossomPinkDark, Swatch.CactusFlower, Swatch.MushroomCream), p.soft, SeaHabitat.Reef, 0.6f, anyDepth, 0.9f, 1.4f),
                Plant("PedraMar", SeaLifeModels.Stone(3, Swatch.RockMid, Swatch.RockDark, Swatch.MossGreen), p.rigid, SeaHabitat.Reef, 0.7f, anyDepth, 0.7f, 1.6f),
                Plant("EstrelaMar", SeaLifeModels.Starfish(2, Swatch.ClothOrange, Swatch.CrabRed), p.rigid, SeaHabitat.Sand, 1f, sandDepth, 0.8f, 1.4f),
                Plant("Vieira", SeaLifeModels.Scallop(Swatch.PlasterPink, Swatch.PlasterCream), p.rigid, SeaHabitat.Sand, 1f, sandDepth, 0.8f, 1.3f),
                Plant("Concha", SeaLifeModels.Conch(Swatch.PlasterCream, Swatch.PlasterPeach, Swatch.BlossomPink), p.rigid, SeaHabitat.Sand, 0.8f, sandDepth, 0.9f, 1.6f),
                Plant("TufoSolto", SeaLifeModels.Seagrass(14, 5, 0.42f, Swatch.JungleLeafDark, Swatch.GrassDark, Swatch.GrassMid), p.soft, SeaHabitat.Sand, 1.3f, anyDepth, 0.7f, 1.2f),
                Fresh(Plant("ErvaLago", SeaLifeModels.Weed(3, 0.8f, Swatch.JungleLeafDark, Swatch.LeafDark, Swatch.LeafLight), p.soft, SeaHabitat.Meadow, 1.4f, anyDepth, 0.7f, 1.4f)),
                Fresh(Plant("FitaLago", SeaLifeModels.Meadow(21, 3, 6, 1f, Swatch.LeafDark, Swatch.FernGreen, Swatch.OasisGrass), p.soft, SeaHabitat.Meadow, 1.2f, anyDepth, 0.6f, 1.2f)),
                Fresh(Plant("PedraLago", SeaLifeModels.Stone(8, Swatch.MossRock, Swatch.RockDark, Swatch.MossGreen), p.rigid, SeaHabitat.Reef, 1f, anyDepth, 0.6f, 1.4f)),
                Fresh(Plant("ErvaLagoBaixa", SeaLifeModels.Weed(9, 0.45f, Swatch.JungleLeafDark, Swatch.FernGreen, Swatch.GrassLight), p.soft, SeaHabitat.Reef, 1f, anyDepth, 0.7f, 1.3f)),
                Fresh(Plant("SeixosLago", SeaLifeModels.Pebbles(4, Swatch.PaleRock, Swatch.RockMid, Swatch.MossRock), p.rigid, SeaHabitat.Sand, 1.6f, sandDepth, 0.8f, 1.5f))
            };
        }

        static SeaPlantKind[] TundraPlants(Paint p)
        {
            return new[]
            {
                Plant("LaminariaAlta", SeaLifeModels.Kelp(5, 2.8f, 10, 0.42f, Swatch.TreantBark, Swatch.PineMid, Swatch.ClothOlive), p.soft, SeaHabitat.Meadow, 1.5f, new Vector2(2.4f, 14f), 0.7f, 1.4f),
                Plant("LaminariaBaixa", SeaLifeModels.Meadow(6, 3, 6, 0.9f, Swatch.PineDark, Swatch.PineMid, Swatch.TundraMoss), p.soft, SeaHabitat.Meadow, 1.6f, anyDepth, 0.7f, 1.4f),
                Plant("AlgaVermelha", SeaLifeModels.Weed(12, 0.5f, Swatch.TimberRedDark, Swatch.TimberRed, Swatch.CrabRed), p.soft, SeaHabitat.Meadow, 0.7f, anyDepth, 0.7f, 1.3f),
                Plant("AnemonaBranca", SeaLifeModels.Anemone(8, Swatch.PlasterPeach, Swatch.Snow, Swatch.White), p.soft, SeaHabitat.Reef, 1.4f, anyDepth, 1f, 1.9f),
                Plant("AnemonaRubra", SeaLifeModels.Anemone(13, Swatch.Velvet, Swatch.ClothRed, Swatch.CharBlush), p.soft, SeaHabitat.Reef, 0.9f, anyDepth, 0.9f, 1.6f),
                Plant("CoralMole", SeaLifeModels.Fingers(4, Swatch.PlasterPeach, Swatch.PlasterCream), p.rigid, SeaHabitat.Reef, 1.2f, midDepth, 0.9f, 1.7f),
                Plant("OuricoRoxo", SeaLifeModels.Urchin(3, Swatch.LichPurple, Swatch.FleaDark), p.rigid, SeaHabitat.Reef, 1.1f, anyDepth, 0.9f, 1.5f),
                Plant("PedraFria", SeaLifeModels.Stone(12, Swatch.TundraRock, Swatch.SlateDark, Swatch.TundraMoss), p.rigid, SeaHabitat.Reef, 1.3f, anyDepth, 0.7f, 1.8f),
                Plant("EstrelaRoxa", SeaLifeModels.Starfish(6, Swatch.FleaLight, Swatch.FleaDark), p.rigid, SeaHabitat.Sand, 1f, sandDepth, 0.9f, 1.6f),
                Plant("SeixosMar", SeaLifeModels.Pebbles(9, Swatch.SnowShadow, Swatch.TundraRock, Swatch.SlateRock), p.rigid, SeaHabitat.Sand, 1.6f, sandDepth, 0.9f, 1.7f),
                Plant("VieiraFria", SeaLifeModels.Scallop(Swatch.SnowShadow, Swatch.PlasterSky), p.rigid, SeaHabitat.Sand, 0.7f, sandDepth, 0.8f, 1.3f),
                Fresh(Plant("MusgoLago", SeaLifeModels.Weed(15, 0.4f, Swatch.PineDark, Swatch.PineMid, Swatch.PineLight), p.soft, SeaHabitat.Meadow, 1f, anyDepth, 0.7f, 1.3f)),
                Fresh(Plant("SeixosFrios", SeaLifeModels.Pebbles(15, Swatch.SnowShadow, Swatch.TundraRock, Swatch.SlateRock), p.rigid, SeaHabitat.Sand, 1f, sandDepth, 0.9f, 1.6f))
            };
        }

        static SeaPlantKind[] DesertPlants(Paint p)
        {
            return new[]
            {
                Plant("CapimSeco", SeaLifeModels.Meadow(31, 5, 6, 0.52f, Swatch.CactusDark, Swatch.Cactus, Swatch.JoshuaLeaf), p.soft, SeaHabitat.Meadow, 2.2f, anyDepth, 0.7f, 1.25f),
                Plant("AlgaDourada", SeaLifeModels.Kelp(11, 1.5f, 7, 0.26f, Swatch.HayDark, Swatch.DryBush, Swatch.Hay), p.soft, SeaHabitat.Meadow, 0.9f, new Vector2(2.2f, 14f), 0.7f, 1.3f),
                Plant("CoralFogo", SeaLifeModels.Staghorn(17, Swatch.CrabRed, Swatch.Fire), p.rigid, SeaHabitat.Reef, 1.8f, midDepth, 0.9f, 1.8f),
                Plant("CoralMesaOcre", SeaLifeModels.Table(12, Swatch.PlasterOchre, Swatch.PlasterCream, Swatch.RedRock), p.rigid, SeaHabitat.Reef, 1.2f, midDepth, 0.9f, 1.7f),
                Plant("LequeVermelho", SeaLifeModels.Fan(19, Swatch.CrabRed, Swatch.CharTongue, Swatch.Velvet), p.fan, SeaHabitat.Reef, 1.2f, midDepth, 0.9f, 1.8f),
                Plant("CoralCerebroRosa", SeaLifeModels.Brain(16, Swatch.PlasterPink, Swatch.WormSkin), p.rigid, SeaHabitat.Reef, 0.8f, anyDepth, 0.6f, 1.4f),
                Plant("EsponjaAzul", SeaLifeModels.Tubes(9, Swatch.PlasterSky, Swatch.White, Swatch.RoofBlue), p.rigid, SeaHabitat.Reef, 0.8f, midDepth, 0.9f, 1.5f),
                Plant("AnemonaSol", SeaLifeModels.Anemone(21, Swatch.ClothOrange, Swatch.BlossomYellow, Swatch.PlasterCream), p.soft, SeaHabitat.Reef, 0.6f, anyDepth, 0.9f, 1.4f),
                Plant("PedraVermelha", SeaLifeModels.Stone(18, Swatch.RedRock, Swatch.RedRockDark, Swatch.DryBush), p.rigid, SeaHabitat.Reef, 0.8f, anyDepth, 0.7f, 1.7f),
                Plant("EstrelaAzul", SeaLifeModels.Starfish(11, Swatch.RoofBlue, Swatch.ClothBlue), p.rigid, SeaHabitat.Sand, 1f, sandDepth, 0.8f, 1.4f),
                Plant("ConchaClara", SeaLifeModels.Conch(Swatch.Marble, Swatch.PlasterOchre, Swatch.PlasterPeach), p.rigid, SeaHabitat.Sand, 1.1f, sandDepth, 0.9f, 1.8f),
                Plant("VieiraOcre", SeaLifeModels.Scallop(Swatch.PlasterOchre, Swatch.PlasterCream), p.rigid, SeaHabitat.Sand, 0.9f, sandDepth, 0.8f, 1.3f),
                Fresh(Plant("ErvaOasis", SeaLifeModels.Weed(25, 0.7f, Swatch.CactusDark, Swatch.Cactus, Swatch.OasisGrass), p.soft, SeaHabitat.Meadow, 1.3f, anyDepth, 0.7f, 1.4f)),
                Fresh(Plant("FitaOasis", SeaLifeModels.Meadow(27, 3, 6, 0.9f, Swatch.CactusDark, Swatch.OasisGrass, Swatch.JoshuaLeaf), p.soft, SeaHabitat.Meadow, 1.2f, anyDepth, 0.6f, 1.2f)),
                Fresh(Plant("ErvaOasisBaixa", SeaLifeModels.Weed(29, 0.42f, Swatch.CactusDark, Swatch.PaintGreen, Swatch.OasisGrass), p.soft, SeaHabitat.Reef, 1f, anyDepth, 0.7f, 1.3f)),
                Fresh(Plant("SeixosOasis", SeaLifeModels.Pebbles(27, Swatch.DuneLight, Swatch.PaleRock, Swatch.Sandstone), p.rigid, SeaHabitat.Sand, 1.4f, sandDepth, 0.8f, 1.5f))
            };
        }

        public static MeshKit Tang() => SeaLifeModels.Fish(0.33f, 0.085f, (s, part) => part == 2 ? Swatch.BlossomYellow : s == 0 ? Swatch.BlossomYellowDark : Swatch.Hazard, Swatch.BlossomYellowDark, Swatch.White);
        public static MeshKit Damsel() => SeaLifeModels.Fish(0.25f, 0.095f, (s, part) => part == 0 ? Swatch.ClothBlue : part == 1 ? Swatch.SlimeLight : Swatch.Goo, Swatch.SlimeDark, Swatch.BlossomYellow);
        public static MeshKit Clown() => SeaLifeModels.Fish(0.24f, 0.115f, (s, part) => s == 1 || s == 3 ? Swatch.White : part == 2 ? Swatch.Fire : Swatch.ClothOrange, Swatch.ClothOrange, Swatch.ClothOrange);
        public static MeshKit Herring() => SeaLifeModels.Fish(0.165f, 0.07f, (s, part) => part == 0 ? Swatch.ClothNavy : part == 1 ? Swatch.SnowShadow : Swatch.White, Swatch.MetalPlate, Swatch.MetalPlate);
        public static MeshKit Cod() => SeaLifeModels.Fish(0.21f, 0.12f, (s, part) => part == 0 ? Swatch.ClothOlive : part == 1 ? (s % 2 == 0 ? Swatch.TundraMoss : Swatch.ClothKhaki) : Swatch.PlasterCream, Swatch.ClothOlive, Swatch.ClothOlive);
        public static MeshKit Anthias() => SeaLifeModels.Fish(0.23f, 0.09f, (s, part) => part == 0 ? Swatch.CrabRed : part == 1 ? Swatch.ClothOrange : Swatch.PlasterPink, Swatch.BlossomPink, Swatch.BlossomPink);
        public static MeshKit Parrot() => SeaLifeModels.Fish(0.27f, 0.13f, (s, part) => s == 0 ? Swatch.BlossomPink : part == 0 ? Swatch.RoofGreen : part == 1 ? (s == 2 ? Swatch.PlasterMint : Swatch.Crystal) : Swatch.PlasterPink, Swatch.BlossomPink, Swatch.BlossomYellow);
        public static MeshKit Minnow() => SeaLifeModels.Fish(0.19f, 0.075f, (s, part) => part == 0 ? Swatch.MossRock : part == 1 ? Swatch.PlasterMint : Swatch.White, Swatch.ClothKhaki, Swatch.ClothOrange);
        public static MeshKit Carp() => SeaLifeModels.Fish(0.24f, 0.14f, (s, part) => part == 0 ? Swatch.ClothOrange : part == 1 ? (s == 2 ? Swatch.White : Swatch.Fire) : Swatch.PlasterCream, Swatch.ClothOrange, Swatch.Fire);

        static SeaFishKind[] IslandFish(Paint p)
        {
            return new[]
            {
                Shoal("PeixeAmarelo", Tang(), p.fish, 1.2f, 7, 13, new Vector2(0.24f, 0.34f), 1.1f, 0.85f, 2f),
                Shoal("PeixeAzul", Damsel(), p.fish, 1.3f, 12, 22, new Vector2(0.17f, 0.24f), 1.3f, 1f, 1.8f),
                Shoal("PeixeListrado", Clown(), p.fish, 0.8f, 5, 9, new Vector2(0.18f, 0.26f), 0.8f, 0.7f, 1.8f),
                Fresh(Shoal("Lambari", Minnow(), p.fish, 1.4f, 10, 18, new Vector2(0.13f, 0.18f), 1f, 0.8f, 1.5f)),
                Fresh(Shoal("Carpa", Carp(), p.fish, 0.7f, 3, 5, new Vector2(0.38f, 0.52f), 1.2f, 0.5f, 1.7f))
            };
        }

        static SeaFishKind[] TundraFish(Paint p)
        {
            return new[]
            {
                Shoal("Arenque", Herring(), p.fish, 1.7f, 16, 28, new Vector2(0.22f, 0.3f), 1.5f, 1.3f, 2f),
                Shoal("Bacalhau", Cod(), p.fish, 0.8f, 3, 6, new Vector2(0.5f, 0.72f), 1.5f, 0.6f, 2.4f)
            };
        }

        static SeaFishKind[] DesertFish(Paint p)
        {
            return new[]
            {
                Shoal("PeixeCoral", Anthias(), p.fish, 1.4f, 12, 22, new Vector2(0.17f, 0.25f), 1.3f, 0.95f, 1.8f),
                Shoal("PeixePapagaio", Parrot(), p.fish, 0.9f, 3, 7, new Vector2(0.4f, 0.55f), 1.4f, 0.65f, 2.2f),
                Fresh(Shoal("LambariOasis", Minnow(), p.fish, 1f, 9, 16, new Vector2(0.13f, 0.18f), 1f, 0.8f, 1.5f))
            };
        }
    }
}
