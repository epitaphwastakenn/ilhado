using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class SeaLifeBuilder
    {
        static SeaLifeSet CavernLife()
        {
            Material weed = Lit(Style("PlantaLume", 0.4f, 0f, 0.55f), 0.5f);
            Material gem = Lit(Style("CristalFundo", 0f, 0f, 0.1f), 0.85f);
            Material stone = Style("PedraFundo", 0f, 0f, 0.15f);
            Material lantern = Lit(Style("PeixeLume", 0f, 1f, 0.1f), 1.5f);
            Material blind = Lit(Style("PeixeCego", 0f, 1f, 0.15f), 0.16f);
            return new SeaLifeSet { biome = Biome.Cavern, plants = CavernPlants(weed, gem, stone), fish = CavernFish(lantern, blind) };
        }

        static Material Lit(Material material, float glow)
        {
            material.SetFloat("_Glow", glow);
            EditorUtility.SetDirty(material);
            return material;
        }

        static SeaPlantKind[] CavernPlants(Material weed, Material gem, Material stone)
        {
            return new[]
            {
                Fresh(Plant("FitaLume", SeaLifeModels.Meadow(41, 4, 6, 1.15f, Swatch.CavernMossDark, Swatch.CavernGrass, Swatch.LumeCyan), weed, SeaHabitat.Meadow, 2.4f, anyDepth, 0.7f, 1.6f)),
                Fresh(Plant("AlgaLume", SeaLifeModels.Kelp(43, 2.6f, 9, 0.34f, Swatch.DeepBlue, Swatch.LumeTeal, Swatch.LumeCyan), weed, SeaHabitat.Meadow, 1.2f, new Vector2(2.6f, 14f), 0.7f, 1.7f)),
                Fresh(Plant("ErvaFunda", SeaLifeModels.Weed(45, 0.7f, Swatch.CavernMossDark, Swatch.CavernMoss, Swatch.LumeTeal), weed, SeaHabitat.Meadow, 1.4f, anyDepth, 0.7f, 1.5f)),
                Fresh(Plant("DedosCristal", SeaLifeModels.Fingers(47, Swatch.LumeBlueDeep, Swatch.LumeCyan), gem, SeaHabitat.Reef, 1.4f, midDepth, 0.9f, 2.1f)),
                Fresh(Plant("ChifreCristal", SeaLifeModels.Staghorn(49, Swatch.GeodePurple, Swatch.LumeViolet), gem, SeaHabitat.Reef, 1.2f, midDepth, 0.9f, 2f)),
                Fresh(Plant("TubosLume", SeaLifeModels.Tubes(51, Swatch.CavernRockLight, Swatch.LumeWhite, Swatch.LumeCyan), gem, SeaHabitat.Reef, 0.9f, midDepth, 0.9f, 1.7f)),
                Fresh(Plant("AnemonaLume", SeaLifeModels.Anemone(53, Swatch.DeepBlue, Swatch.VeilBlue, Swatch.LumeWhite), weed, SeaHabitat.Reef, 1f, anyDepth, 1f, 1.9f)),
                Fresh(Plant("PedraFunda", SeaLifeModels.Stone(55, Swatch.CavernRock, Swatch.CavernRockDark, Swatch.CavernMossDark), stone, SeaHabitat.Reef, 1.3f, anyDepth, 0.7f, 2f)),
                Fresh(Plant("SeixosFundos", SeaLifeModels.Pebbles(57, Swatch.CavernRockLight, Swatch.CavernRock, Swatch.CavernRockDark), stone, SeaHabitat.Sand, 1.6f, sandDepth, 0.9f, 1.8f)),
                Fresh(Plant("LascasFundas", SeaLifeModels.Urchin(59, Swatch.LumeBlueDeep, Swatch.LumeCyan), gem, SeaHabitat.Sand, 0.7f, sandDepth, 0.6f, 1.2f)),
                Fresh(Plant("TufoFundo", SeaLifeModels.Seagrass(61, 5, 0.5f, Swatch.CavernMossDark, Swatch.CavernGrass, Swatch.LumeTeal), weed, SeaHabitat.Sand, 1.3f, anyDepth, 0.7f, 1.4f))
            };
        }

        static SeaFishKind[] CavernFish(Material lantern, Material blind)
        {
            return new[]
            {
                Fresh(Shoal("Lanterninha", LanternFish(), lantern, 1.7f, 16, 28, new Vector2(0.1f, 0.16f), 1.6f, 0.75f, 1.2f)),
                Fresh(Shoal("PeixeCego", BlindFish(), blind, 1.3f, 5, 9, new Vector2(0.3f, 0.44f), 1.5f, 0.45f, 1.6f)),
                Fresh(Shoal("BagrePalido", PaleCatfish(), blind, 0.6f, 1, 3, new Vector2(0.8f, 1.25f), 1.7f, 0.32f, 3f))
            };
        }

        static MeshKit LanternFish() => SeaLifeModels.Fish(0.17f, 0.07f, (s, part) => part == 2 ? Swatch.LumeWhite : part == 1 ? Swatch.LumeCyan : Swatch.LumeBlueDeep, Swatch.LumeBlue, Swatch.LumeCyan);

        static MeshKit BlindFish() => SeaLifeModels.Sightless(0.2f, 0.095f, (s, part) => part == 1 ? Swatch.LumeWhite : part == 2 ? Swatch.DeepPale : Swatch.AlienPale, Swatch.LumeCyan, Swatch.VeilBlue);

        static MeshKit PaleCatfish() => SeaLifeModels.Sightless(0.15f, 0.15f, (s, part) => part == 0 ? Swatch.DeepSkinDark : part == 1 ? Swatch.DeepSkin : Swatch.DeepPale, Swatch.DeepSkin, Swatch.LumeTeal);
    }
}
