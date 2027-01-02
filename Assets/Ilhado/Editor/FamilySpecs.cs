using System.Collections.Generic;

namespace Ilhado.EditorTools
{
    public static class FamilySpecs
    {
        static readonly string[] ids = { MafiaRules.hatId, MafiaRules.shirtId, MafiaRules.coatId, MafiaRules.pantsId };

        public static List<ItemSpec> All()
        {
            return new List<ItemSpec>
            {
                Clothes(MafiaRules.hatId, "Chapéu Bellacorte", Rarity.Rare, "Feltro bom, fita vinho e uma pena de alguém que devia dinheiro. 6% de proteção. A aba esconde o olhar, que é a parte que assusta.").Stack(1, 520).Wear(ClothingSlot.Hat, 0, 0, 6f).Look(Swatch.RoofSlateDark, CharacterHeadgear.familyHat).View(20f, -28f),
                Clothes(MafiaRules.shirtId, "Camisa com Colete", Rarity.Rare, "Colete de risca de giz, gravata e relógio de bolso. 6% de proteção. O relógio atrasa, mas ninguém nunca teve coragem de avisar.").Stack(1, 480).Wear(ClothingSlot.Shirt, 4, 2, 6f).Look(Swatch.RoofSlateDark, CharacterGarments.familyShirt).View(8f, -24f),
                Clothes(MafiaRules.coatId, "Sobretudo da Família", Rarity.Epic, "Gola de veludo, forro vinho e bolso fundo o bastante para o que não se mostra. 22% de proteção. O alfaiate jura que o forro é só forro.").Stack(1, 1400).Wear(ClothingSlot.Vest, 5, 3, 22f).Look(Swatch.BirchMark, CharacterGarments.familyCoat).View(8f, -24f),
                Clothes(MafiaRules.pantsId, "Calça Risca de Giz", Rarity.Rare, "Vinco que corta papel e sapato de duas cores. 5% de proteção. Correr na neve com ele é pecado, mas a Família perdoa.").Stack(1, 440).Wear(ClothingSlot.Pants, 4, 2, 5f).Look(Swatch.RoofSlateDark, CharacterGarments.familyPants).View(8f, -24f)
            };
        }

        public static void Run()
        {
            PlayerCharacterBuilder.RefreshLibrary();
            ItemBuilder.RunOnly(ids);
            CharacterGearModels.SaveIconMeshes();
            ItemDatabaseBuilder.Run();
            IconBuilder.Run(ids);
            LootBuilder.Run();
        }

        static ItemSpec Clothes(string id, string name, Rarity rarity, string description) => ItemSpecs.Spec(id, name, ItemCategory.Clothing, rarity, description).Size(2, 2);
    }

    public static partial class LootBuilder
    {
        static void FamilyWardrobe(Draft t, string map, string kind)
        {
            if (map != "tundra" || kind != "crate_clothing") return;
            Add(t, MafiaRules.pantsId, 1, 1, 0.5f);
            Add(t, MafiaRules.shirtId, 1, 1, 0.4f);
            Add(t, MafiaRules.hatId, 1, 1, 0.4f);
        }
    }
}
