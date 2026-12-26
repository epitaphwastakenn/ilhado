using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CharacterSilhouette
    {
        public const byte masculine = 0;
        public const byte feminine = 1;
        public const byte neutral = 2;

        const byte sportTop = 1;
        const byte suspenders = 5;
        const byte curvy = 6;
        const byte softEyes = 19;
        const byte softBrows = 14;
        const byte softMouth = 16;

        static readonly byte[] sparseHairs = { 0, 6, 7, 23, 29 };
        static readonly byte[] fullHairs = { 3, 4, 9, 12, 15, 16, 19, 21, 28 };

        internal static TraitOptions Options() => new TraitOptions("Silhueta", new[] { "Masculina", "Feminina", "Neutra" });

        public static bool IsFeminine(in CharacterProfile profile) => profile[Trait.Silhouette] == feminine;

        public static bool NeedsTop(in CharacterProfile profile) => (IsFeminine(profile) || profile[Trait.Silhouette] == neutral && profile[Trait.Body] == curvy) && (profile[Trait.Top] == 0 || profile[Trait.Top] == suspenders);

        public static CharacterProfile Suited(CharacterProfile profile, int before)
        {
            bool soft = IsFeminine(profile);
            if (soft == (before == feminine)) return profile;
            Swap(ref profile, Trait.Eyes, softEyes, soft);
            Swap(ref profile, Trait.Brows, softBrows, soft);
            Swap(ref profile, Trait.Mouth, softMouth, soft);
            return profile;
        }

        static void Swap(ref CharacterProfile profile, Trait trait, byte option, bool soft)
        {
            if (profile[trait] == (soft ? (byte)0 : option)) profile[trait] = soft ? option : (byte)0;
        }

        public static void Draw(ref CharacterProfile profile, System.Random random)
        {
            double roll = random.NextDouble();
            profile[Trait.Silhouette] = roll < 0.42 ? masculine : roll < 0.84 ? feminine : neutral;
            if (profile[Trait.Silhouette] != feminine) return;
            profile[Trait.Beard] = 0;
            profile[Trait.BodyHair] = 0;
            profile[Trait.FaceShape] = SoftFace(profile[Trait.FaceShape]);
            profile[Trait.Body] = Pick(random, 0, 0, 1, 1, 2, 2, 3, 4, 5, 6, 6);
            profile[Trait.Eyes] = Pick(random, 1, 2, 3, 7, 7, 10, 11, 13, 19, 19, 19);
            profile[Trait.Brows] = Pick(random, 1, 4, 4, 8, 14, 14, 14);
            profile[Trait.Nose] = Pick(random, 0, 0, 3, 3, 6, 9);
            profile[Trait.Mouth] = Pick(random, 0, 3, 3, 4, 10, 11, 16, 16, 16);
            profile[Trait.Hair] = Pick(random, 3, 4, 9, 12, 13, 14, 15, 16, 18, 19, 20, 21, 22, 27, 28, 33, 34, 36, 37, 41);
            profile[Trait.Lips] = Pick(random, 0, 0, 0, 1, 1, 2, 4, 7);
            profile[Trait.EyeMakeup] = Pick(random, 0, 0, 0, 0, 1, 2, 3, 5);
            profile[Trait.Top] = Pick(random, 1, 1, 2, 3, 6);
            profile[Trait.Pose] = Pick(random, 0, 0, 1, 3, 4, 8, 12, 12, 12);
            profile[Trait.Voice] = Pick(random, 0, 4, 4, 4, 5);
        }

        public static CharacterProfile Varied(CharacterProfile profile, int seed)
        {
            uint roll = (uint)seed * 2654435761u >> 24;
            if (roll >= 104u) return profile;
            profile[Trait.Silhouette] = roll < 72u ? feminine : neutral;
            if (roll >= 72u) return profile;
            profile[Trait.Beard] = 0;
            profile[Trait.BodyHair] = 0;
            profile[Trait.FaceShape] = SoftFace(profile[Trait.FaceShape]);
            if (System.Array.IndexOf(sparseHairs, profile[Trait.Hair]) >= 0) profile[Trait.Hair] = fullHairs[roll % (uint)fullHairs.Length];
            return profile;
        }

        static byte SoftFace(byte shape) => shape == 2 || shape == 6 || shape == 9 ? (byte)4 : shape;

        static byte Pick(System.Random random, params byte[] options) => options[random.Next(options.Length)];

        static float Eased(float value, float share, float scale) => (1f + (value - 1f) * share) * scale;

        public static BodyShape Shape(in BodyShape b, int build, int silhouette)
        {
            switch (silhouette)
            {
                case feminine:
                    return new BodyShape
                    {
                        shoulder = b.shoulder * 0.75f - 0.037f,
                        chestWide = b.chestWide * 0.7f - 0.125f,
                        waistWide = b.waistWide * 0.85f - 0.185f,
                        hipWide = b.hipWide * 0.85f + 0.055f,
                        chestFront = b.chestFront * 0.5f - 0.004f,
                        bellyFront = b.bellyFront * 0.75f - 0.012f,
                        backOut = b.backOut * 0.5f - 0.016f,
                        hipBack = b.hipBack * 0.8f + 0.013f,
                        upperArm = Eased(b.upperArm, 0.75f, 0.8f),
                        lowerArm = Eased(b.lowerArm, 0.75f, 0.83f),
                        thigh = Eased(b.thigh, 0.9f, 1.02f),
                        calf = Eased(b.calf, 0.85f, 0.87f),
                        neck = Eased(b.neck, 0.5f, 0.82f),
                        legOut = b.legOut * 0.7f + 0.004f,
                        bust = Bust(build)
                    };
                case neutral:
                    return new BodyShape
                    {
                        shoulder = b.shoulder * 0.85f - 0.015f,
                        chestWide = b.chestWide * 0.82f - 0.052f,
                        waistWide = b.waistWide * 0.88f - 0.07f,
                        hipWide = b.hipWide * 0.9f + 0.022f,
                        chestFront = b.chestFront * 0.75f - 0.003f,
                        bellyFront = b.bellyFront * 0.9f - 0.006f,
                        backOut = b.backOut * 0.75f - 0.007f,
                        hipBack = b.hipBack * 0.9f + 0.005f,
                        upperArm = Eased(b.upperArm, 0.85f, 0.92f),
                        lowerArm = Eased(b.lowerArm, 0.85f, 0.93f),
                        thigh = Eased(b.thigh, 0.92f, 1.01f),
                        calf = Eased(b.calf, 0.9f, 0.94f),
                        neck = Eased(b.neck, 0.75f, 0.92f),
                        legOut = b.legOut * 0.85f + 0.002f,
                        pecs = b.pecs * 0.4f,
                        bust = b.bust
                    };
                default: return b;
            }
        }

        static float Bust(int build)
        {
            switch (build)
            {
                case 1: return 0.023f;
                case 4: return 0.037f;
                case 5: return 0.034f;
                case 6: return 0.036f;
                default: return 0.03f;
            }
        }

        public static void Soften(ref FaceShape face, int silhouette)
        {
            if (silhouette == masculine) return;
            float share = silhouette == feminine ? 1f : 0.45f;
            face.jaw = face.jaw * (1f - 0.25f * share) - 0.075f * share;
            face.cheek = face.cheek * (1f - 0.2f * share) - 0.015f * share;
            face.temple -= 0.005f * share;
            face.chinDown = face.chinDown * (1f - 0.3f * share) + 0.004f * share;
            face.chinForward *= 1f - 0.4f * share;
            face.bones *= 1f - 0.5f * share;
            face.soft = 0.016f * share;
        }
    }
}
