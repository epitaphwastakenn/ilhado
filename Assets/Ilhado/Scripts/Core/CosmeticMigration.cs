using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CosmeticMigration
    {
        const int specialHairs = 10;

        static readonly CosmeticSlot[] cloth = { CosmeticSlot.Top, CosmeticSlot.Jacket, CosmeticSlot.Pants, CosmeticSlot.Shoes };

        static readonly byte[][] sets =
        {
            new byte[] { 0, 0, 0, 0 },
            new byte[] { 1, 0, 1, 1 },
            new byte[] { 2, 0, 2, 2 },
            new byte[] { 3, 0, 3, 3 },
            new byte[] { 0, 1, 4, 4 },
            new byte[] { 4, 0, 5, 5 },
            new byte[] { 5, 2, 6, 6 },
            new byte[] { 0, 3, 7, 7 },
            new byte[] { 6, 0, 8, 0 },
            new byte[] { 7, 4, 9, 8 },
            new byte[] { 8, 5, 10, 9 }
        };

        public static void Apply(ref CharacterProfile profile)
        {
            const int firstNew = (int)Trait.CosmeticJacket;
            const int hairSwitch = 2;
            const int oldSwitches = 29;
            bool hairOn = (profile[Trait.CosmeticsOff] & hairSwitch) == 0;
            for (int i = firstNew; i < CharacterTraits.count; i++) profile[(Trait)i] = 0;
            profile[Trait.CosmeticsOff] &= oldSwitches;
            int outfit = profile[Trait.CosmeticTop];
            bool outfitOn = !Cosmetics.IsOff(profile, CosmeticSlot.Top);
            byte[] set = sets[outfit < sets.Length ? outfit : 0];
            for (int i = 0; i < cloth.Length; i++)
            {
                profile[Cosmetics.TraitOf(cloth[i])] = set[i];
                profile = Cosmetics.Switched(profile, cloth[i], outfitOn || set[i] == 0);
            }
            int hair = profile[Trait.CosmeticHair];
            if (hair > 0 && hair <= specialHairs && hairOn) profile[Trait.Hair] = (byte)(CharacterTraits.plainHairs - 1 + hair);
            profile[Trait.CosmeticHair] = 0;
        }
    }
}
