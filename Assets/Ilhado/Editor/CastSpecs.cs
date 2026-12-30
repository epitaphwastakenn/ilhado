using System.Collections.Generic;

namespace Ilhado.EditorTools
{
    public static class CastSpecs
    {
        public static List<ItemSpec> All()
        {
            return new List<ItemSpec>
            {
                Clothes("capuz_arcanista", "Capuz do Arcanista", Rarity.Epic, "Fundo o bastante para esconder o rosto e a opinião. O bordado acende sozinho, geralmente quando você queria sumir.").Stack(1, 780).Wear(ClothingSlot.Hat, 0, 0, 4f).Boost(StatId.MagicEnergyPercent, 20f).Look(Swatch.CastleRoofDark, CharacterHeadgear.firstCastHat).View(16f, -28f),
                Clothes("manto_arcanista", "Manto do Arcanista", Rarity.Epic, "As runas aumentam o estrago, a barra varre o chão. A Cidadela caiu, mas ninguém pode dizer que foi por falta de elegância.").Stack(1, 1150).Wear(ClothingSlot.Shirt, 3, 3, 5f).Boost(StatId.MagicDamagePercent, 15f).Look(Swatch.CastleRoofDark, CharacterGarments.arcanistShirt).View(8f, -24f),
                Clothes("cinto_arcanista", "Cinto de Frascos", Rarity.Rare, "Três frascos, um livrinho e um cristal na corrente. O rótulo pede para agitar antes de usar. Não agite.").Stack(1, 560).Wear(ClothingSlot.Vest, 4, 2, 10f).Boost(StatId.MagicRegenPercent, 30f).Look(Swatch.Leather, CharacterGarments.arcanistVest).View(14f, -24f),
                Clothes("calca_arcanista", "Calça do Arcanista", Rarity.Rare, "Bota alta, fio dourado e runa na costura. Feita para subir torre, não para fugir dela.").Stack(1, 420).Wear(ClothingSlot.Pants, 3, 3, 3f).Boost(StatId.MagicEnergyPercent, 10f).Look(Swatch.CastleRoofDark, CharacterGarments.arcanistPants).View(8f, -24f),
                Clothes("capacete_artilheiro", "Capacete da Meridiano", Rarity.Rare, "A lanterna funciona, os óculos também. A Meridiano só não garante a parte entre os dois.").Stack(1, 480).Wear(ClothingSlot.Hat, 0, 0, 12f).Boost(StatId.SpreadReductionPercent, 10f).Look(Swatch.BruteDark, CharacterHeadgear.firstCastHat + 1).View(24f, -30f),
                Clothes("camisa_artilheiro", "Camisa da Meridiano", Rarity.Rare, "Ombro reforçado para aguentar coice de arma e de chefe. Lavar em separado, a pólvora solta tinta.").Stack(1, 460).Wear(ClothingSlot.Shirt, 4, 3, 4f).Boost(StatId.RecoilReductionPercent, 10f).Look(Swatch.BruteDark, CharacterGarments.gunnerShirt).View(8f, -24f),
                Clothes("cartucheira_artilheiro", "Cartucheira Cruzada", Rarity.Epic, "Tudo à mão: cartucho no peito, pente no cinto e pressa no resto. Sente-se com cuidado.").Stack(1, 980).Wear(ClothingSlot.Vest, 5, 3, 16f).Boost(StatId.ReloadSpeedPercent, 15f).Look(Swatch.Leather, CharacterGarments.gunnerVest).View(8f, -24f),
                Clothes("calca_artilheiro", "Calça da Meridiano", Rarity.Rare, "Bolso para tudo e coldre para o resto. O joelho é de couro porque o serviço nunca é em pé.").Stack(1, 440).Wear(ClothingSlot.Pants, 5, 3, 4f).Boost(StatId.ReloadSpeedPercent, 7f).Look(Swatch.SteelGrayDark, CharacterGarments.gunnerPants).View(8f, -24f)
            };
        }

        static ItemSpec Clothes(string id, string name, Rarity rarity, string description) => ItemSpecs.Spec(id, name, ItemCategory.Clothing, rarity, description).Size(2, 2);
    }
}
