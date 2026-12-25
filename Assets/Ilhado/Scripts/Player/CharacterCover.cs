using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public sealed class OutfitFit
    {
        public int shirt = 1;
        public int pants = 0;
        public bool bulky = true;
        public byte hairRule = CosmeticHats.keepsHair;
        public Color top = Color.white;
        public Color bottom = Color.white;
    }

    [NoAutoStaticsCleanup]
    public static partial class CharacterCover
    {
        static readonly OutfitFit plainFit = new OutfitFit();

        static OutfitFit FitOf(int outfit) => outfit < outfitFits.Length && outfitFits[outfit] != null ? outfitFits[outfit] : plainFit;

        public static CharacterWear Over(in CharacterProfile profile, CharacterWear wear)
        {
            if (!Cosmetics.Any(profile)) return wear;
            int outfit = Cosmetics.Worn(profile, CosmeticSlot.Outfit);
            if (outfit > 0 && CharacterLibrary.Has(CharacterPartGroup.CosmeticOutfit, outfit)) Dress(ref wear, outfit);
            int hair = Cosmetics.Worn(profile, CosmeticSlot.Hair);
            if (hair > 0 && CharacterLibrary.Has(CharacterPartGroup.CosmeticHair, hair)) wear.specialHair = hair;
            int hat = Cosmetics.Worn(profile, CosmeticSlot.Hat);
            if (CosmeticLibrary.Has(CosmeticSlot.Hat, hat))
            {
                wear.hat = -1;
                if (hat < CosmeticHats.hairRules.Length && CosmeticHats.hairRules[hat] > wear.hairRule) wear.hairRule = CosmeticHats.hairRules[hat];
            }
            int back = Cosmetics.Worn(profile, CosmeticSlot.Back);
            if (!CosmeticLibrary.Has(CosmeticSlot.Back, back)) return wear;
            wear.backpack = -1;
            wear.tuckTop = CosmeticLibrary.BackTop(back);
            return wear;
        }

        public static CharacterProfile Scalp(CharacterProfile profile, in CharacterWear wear)
        {
            const byte shortHair = 1;
            if (wear.specialHair > 0) profile[Trait.Hair] = shortHair;
            return profile;
        }

        static void Dress(ref CharacterWear wear, int outfit)
        {
            OutfitFit fit = FitOf(outfit);
            wear.outfit = outfit;
            wear.bulky = fit.bulky;
            wear.shirt = fit.shirt;
            wear.pants = fit.pants;
            wear.vest = -1;
            wear.shirtTint = fit.top;
            wear.pantsTint = fit.bottom;
            wear.hairRule = fit.hairRule;
        }
    }
}
