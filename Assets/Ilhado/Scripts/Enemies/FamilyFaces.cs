namespace Ilhado
{
    public static class FamilyFaces
    {
        static readonly byte[] skins = { 0, 1, 2, 3, 4, 9, 10, 11, 12, 5 };
        static readonly byte[] darkHairs = { 0, 1, 5, 8, 9, 14, 16 };
        static readonly byte[] slickHairs = { 1, 6, 22, 23, 24 };

        static byte Pick(System.Random random, params byte[] options) => options[random.Next(options.Length)];

        public static void Paint(HenchmanRole role, ref CharacterProfile profile, System.Random random)
        {
            profile[Trait.Silhouette] = CharacterSilhouette.masculine;
            profile[Trait.Skin] = Pick(random, skins);
            profile[Trait.HairColor] = Pick(random, darkHairs);
            profile[Trait.Hair] = Pick(random, slickHairs);
            profile[Trait.EyeColor] = Pick(random, 0, 1, 2, 3, 6, 7);
            profile[Trait.EyeColorLeft] = 0;
            profile[Trait.BeardColor] = profile[Trait.BrowColor] = profile[Trait.Streaks] = 0;
            profile[Trait.EyeMakeup] = profile[Trait.Lips] = profile[Trait.Blush] = profile[Trait.Freckles] = profile[Trait.FacePaint] = profile[Trait.Mark] = profile[Trait.Piercing] = profile[Trait.Earrings] = 0;
            profile[Trait.Ears] = Pick(random, 0, 0, 2, 3);
            profile[Trait.Mouth] = Pick(random, 0, 2, 4, 4);
            profile[Trait.CosmeticTop] = profile[Trait.CosmeticHair] = profile[Trait.CosmeticHat] = profile[Trait.CosmeticBack] = profile[Trait.CosmeticWaist] = profile[Trait.CosmeticJacket] = profile[Trait.CosmeticPants] = profile[Trait.CosmeticShoes] = profile[Trait.CosmeticChest] = 0;
            profile[Trait.HatEffect] = profile[Trait.BackEffect] = profile[Trait.WaistEffect] = profile[Trait.ChestEffect] = 0;
            switch (role)
            {
                case HenchmanRole.Rusher:
                    profile[Trait.Body] = Pick(random, 2, 3);
                    profile[Trait.Height] = Pick(random, 0, 2);
                    profile[Trait.FaceShape] = Pick(random, 2, 9);
                    profile[Trait.Nose] = 7;
                    profile[Trait.Eyes] = 5;
                    profile[Trait.Brows] = Pick(random, 2, 7);
                    profile[Trait.Mouth] = Pick(random, 2, 2, 8);
                    profile[Trait.Beard] = Pick(random, 3, 6, 8);
                    profile[Trait.Scar] = Pick(random, 1, 2, 0);
                    profile[Trait.TattooArmRight] = Pick(random, 1, 2, 3);
                    profile[Trait.TattooArmLeft] = Pick(random, 0, 1, 2);
                    profile[Trait.InkColor] = 0;
                    profile[Trait.Pose] = 9;
                    break;
                case HenchmanRole.Heavy:
                    profile[Trait.Body] = 5;
                    profile[Trait.Height] = 0;
                    profile[Trait.FaceShape] = Pick(random, 2, 6);
                    profile[Trait.Nose] = Pick(random, 1, 7);
                    profile[Trait.Eyes] = Pick(random, 8, 9);
                    profile[Trait.Brows] = Pick(random, 3, 5);
                    profile[Trait.Mouth] = 0;
                    profile[Trait.Beard] = Pick(random, 3, 6, 9);
                    profile[Trait.Scar] = 0;
                    profile[Trait.Pose] = 5;
                    break;
                case HenchmanRole.Sniper:
                    profile[Trait.Body] = Pick(random, 0, 1);
                    profile[Trait.Height] = Pick(random, 0, 3);
                    profile[Trait.FaceShape] = Pick(random, 3, 9);
                    profile[Trait.Nose] = Pick(random, 4, 2);
                    profile[Trait.Eyes] = 3;
                    profile[Trait.Brows] = Pick(random, 8, 10);
                    profile[Trait.Beard] = Pick(random, 0, 3, 4);
                    profile[Trait.Scar] = Pick(random, 0, 1);
                    break;
                default:
                    profile[Trait.Body] = Pick(random, 0, 1, 2);
                    profile[Trait.Height] = Pick(random, 0, 3);
                    profile[Trait.FaceShape] = Pick(random, 0, 3, 6);
                    profile[Trait.Nose] = Pick(random, 2, 4, 6);
                    profile[Trait.Eyes] = Pick(random, 4, 5, 2);
                    profile[Trait.Brows] = Pick(random, 0, 8, 10);
                    profile[Trait.Beard] = Pick(random, 0, 1, 7, 3);
                    profile[Trait.Scar] = 0;
                    profile[Trait.Pose] = Pick(random, 1, 2, 5);
                    break;
            }
        }
    }
}
