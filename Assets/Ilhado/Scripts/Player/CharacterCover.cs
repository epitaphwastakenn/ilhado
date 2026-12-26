using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CharacterCover
    {
        public static CharacterWear Over(in CharacterProfile profile, CharacterWear wear)
        {
            wear.shoes = wear.pants;
            if (!Cosmetics.Any(profile)) return wear;
            Dress(profile, ref wear);
            int hat = Cosmetics.Worn(profile, CosmeticSlot.Hat);
            if (CosmeticLibrary.Has(CosmeticSlot.Hat, hat))
            {
                wear.hat = -1;
                if (hat < CosmeticHats.hairRules.Length) wear.hairRule = CosmeticHats.hairRules[hat];
            }
            int back = Cosmetics.Worn(profile, CosmeticSlot.Back);
            if (!CosmeticLibrary.Has(CosmeticSlot.Back, back)) return wear;
            wear.backpack = -1;
            wear.tuckTop = CosmeticLibrary.BackTop(back);
            return wear;
        }

        public static CharacterPartGroup GroupOf(CosmeticSlot slot)
        {
            switch (slot)
            {
                case CosmeticSlot.Jacket: return CharacterPartGroup.CosmeticJacket;
                case CosmeticSlot.Pants: return CharacterPartGroup.CosmeticPants;
                case CosmeticSlot.Shoes: return CharacterPartGroup.CosmeticShoes;
                default: return CharacterPartGroup.CosmeticTop;
            }
        }

        static int Cloth(in CharacterProfile profile, CosmeticSlot slot)
        {
            int variant = Cosmetics.Worn(profile, slot);
            return variant > 0 && CharacterLibrary.Has(GroupOf(slot), variant) ? variant : 0;
        }

        static void Dress(in CharacterProfile profile, ref CharacterWear wear)
        {
            wear.cosmeticTop = Cloth(profile, CosmeticSlot.Top);
            wear.cosmeticJacket = Cloth(profile, CosmeticSlot.Jacket);
            wear.cosmeticPants = Cloth(profile, CosmeticSlot.Pants);
            wear.cosmeticShoes = Cloth(profile, CosmeticSlot.Shoes);
            if (wear.cosmeticTop > 0)
            {
                wear.shirt = -1;
                wear.vest = -1;
                wear.shirtTint = CosmeticTints.ColorOf(profile, CosmeticSlot.Top);
            }
            if (wear.cosmeticJacket > 0)
            {
                wear.vest = -1;
                wear.jacketTint = CosmeticTints.ColorOf(profile, CosmeticSlot.Jacket);
            }
            if (wear.cosmeticPants > 0)
            {
                wear.pants = -1;
                wear.pantsTint = CosmeticTints.ColorOf(profile, CosmeticSlot.Pants);
            }
            if (wear.cosmeticShoes == 0) return;
            wear.shoes = -1;
            wear.shoesTint = CosmeticTints.ColorOf(profile, CosmeticSlot.Shoes);
        }
    }
}
