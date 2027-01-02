namespace Ilhado
{
    public struct ExtraFit
    {
        public int style;
        public float sleeve;
        public float front;
        public float back;
        public float leg;
        public float lift;
        public int glove;
        public bool cape;
        public ClothPattern pattern;
    }

    public static partial class CharacterGarments
    {
        public const int mailShirt = 12;
        public const int nadirShirt = 13;
        const int capeShift = 192;

        static readonly ExtraFit[] extraShirts =
        {
            new ExtraFit { style = mailShirt, front = 1.32f, back = 1.32f, lift = 0.011f, glove = CharacterLook.leatherDark, pattern = ClothPattern.Mail },
            new ExtraFit { style = nadirShirt, front = 1.32f, back = 1.32f, lift = 0.013f, glove = CharacterLook.outfitInk, cape = true },
            new ExtraFit { style = arcanistShirt, front = 1.32f, back = 1.32f, lift = 0.024f, glove = -1 },
            new ExtraFit { style = gunnerShirt, front = 1.32f, back = 1.32f, lift = 0.017f, glove = -1 },
            new ExtraFit { style = familyShirt, front = 1.35f, back = 1.35f, lift = 0.014f, glove = -1, pattern = ClothPattern.Pinstripe }
        };

        static readonly ExtraFit[] extraVests =
        {
            new ExtraFit { style = 6, lift = 0.022f },
            new ExtraFit { style = 7, lift = 0.026f },
            new ExtraFit { style = arcanistVest, lift = 0.007f },
            new ExtraFit { style = gunnerVest, lift = 0.013f },
            new ExtraFit { style = familyCoat, lift = 0.026f }
        };

        static readonly ExtraFit[] extraPants =
        {
            new ExtraFit { style = 9, leg = 0.16f },
            new ExtraFit { style = 10, leg = 0.16f },
            new ExtraFit { style = arcanistPants, leg = 0.14f },
            new ExtraFit { style = gunnerPants, leg = 0.14f },
            new ExtraFit { style = familyPants, leg = 0.12f }
        };

        static bool HasExtra(ExtraFit[] table, int style, out ExtraFit fit)
        {
            for (int i = 0; i < table.Length; i++)
            {
                fit = table[i];
                if (fit.style == style) return true;
            }
            fit = default;
            return false;
        }

        public static int CapePiece(int shirt) => HasExtra(extraShirts, shirt, out ExtraFit fit) && fit.cape ? shirt + capeShift : -1;
    }
}
