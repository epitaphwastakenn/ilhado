using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    public enum BodyArea : byte
    {
        Torso,
        Arm,
        Leg
    }

    public readonly struct BodyBand
    {
        public readonly BodyArea area;
        public readonly float low;
        public readonly float high;
        public readonly int slot;

        public BodyBand(BodyArea area, float low, float high, int slot)
        {
            this.area = area;
            this.low = low;
            this.high = high;
            this.slot = slot;
        }
    }

    public sealed class ClothFit
    {
        public float sleeve;
        public float low = 0.86f;
        public float front = 1.3f;
        public float back = 1.32f;
        public float cut;
        public float cutFront;
        public bool keepSleeves;
        public bool plates;
        public float armFrom = 0.07f;
        public bool openNeck;
        public float leg = 0.12f;
        public bool loose;
        public bool highWaist;
        public bool coversBoots;
        public bool bareFoot;
        public float lift = 0.012f;
        public int glove = -1;
        public int sleeveSlot = -1;
        public BodyBand[] bands = new BodyBand[0];
    }

    [NoAutoStaticsCleanup]
    public static class CosmeticFits
    {
        public const float noSleeve = 9f;
        const float neverHides = 0f;
        const float covered = 1.33f;
        const float robeBack = 1.32f;
        const float underSleeveless = 1.2f;

        static readonly ClothFit plain = new ClothFit();
        static readonly ClothFit openJacket = new ClothFit { cut = covered, openNeck = true, front = neverHides, low = 0.87f, lift = 0f };
        static readonly ClothFit trousers = new ClothFit { leg = 0.15f };

        static readonly ClothFit[] tops =
        {
            plain,
            new ClothFit { low = 0.8f },
            new ClothFit { low = 0.8f },
            new ClothFit { low = 0.86f },
            new ClothFit { low = 0.85f, glove = CharacterLook.outfitInkSoft },
            new ClothFit { low = 0.8f, glove = CharacterLook.outfitInkSoft },
            new ClothFit { low = 0.84f },
            new ClothFit { low = 0.86f, glove = CharacterLook.leatherDark },
            new ClothFit { low = 0.836f, glove = CharacterLook.outfitSuitShade },
            new ClothFit { sleeve = 0.287f, low = 0.858f, front = 1.325f, back = 1.325f, openNeck = true },
            new ClothFit { sleeve = 0.318f, low = 0.866f, front = 1.325f, back = 1.325f, openNeck = true },
            new ClothFit { sleeve = 0.305f, low = 0.856f, front = 1.325f, back = 1.325f, openNeck = true },
            new ClothFit { sleeve = noSleeve, low = 0.85f, front = 1.09f, back = 1.09f, openNeck = true },
            new ClothFit { low = 0.842f, front = 1.236f, back = 1.321f },
            new ClothFit { sleeve = 0.308f, low = 0.858f, front = 1.279f, back = 1.325f, openNeck = true },
            new ClothFit { low = 0.86f, front = 1.325f, back = 1.325f },
            new ClothFit { low = 0.862f, front = 1.323f, back = 1.323f, lift = 0.016f },
            new ClothFit { low = 0.866f, front = 1.323f, back = 1.323f, lift = 0.018f },
            new ClothFit { sleeve = 0.357f, low = 1.078f, front = 1.325f, back = 1.325f, openNeck = true },
            new ClothFit { sleeve = 0.295f, low = 0.852f, front = 1.171f, back = 1.321f, openNeck = true },
            new ClothFit { sleeve = 0.334f, low = 0.866f, front = 1.261f, back = 1.321f, openNeck = true },
            new ClothFit { low = 0.852f, front = 1.273f, back = 1.307f },
            new ClothFit { low = 0.856f, front = 1.153f, back = 1.323f, openNeck = true },
            new ClothFit { low = 0.866f, front = 1.08f, back = 1.315f, sleeveSlot = CharacterLook.outfitSuit },
            new ClothFit { sleeve = 0.305f, low = 0.858f, front = 1.325f, back = 1.325f, openNeck = true }
        };

        static readonly ClothFit[] jackets =
        {
            plain,
            new ClothFit { cut = robeBack, cutFront = 1.1f, keepSleeves = true, armFrom = 0.17f, front = 1.06f, low = 0.795f, lift = 0.006f },
            new ClothFit { cut = robeBack, front = neverHides, low = 0.18f, lift = 0f, glove = CharacterLook.outfitInkSoft },
            new ClothFit { cut = robeBack, cutFront = robeBack, low = 0.765f, lift = 0f, glove = CharacterLook.white },
            new ClothFit { cut = underSleeveless, cutFront = underSleeveless, plates = true, front = 1.16f, back = 1.16f, low = 0.785f, lift = 0.01f, glove = CharacterLook.outfitSteelDeep },
            new ClothFit { cut = robeBack, cutFront = robeBack, low = 0.862f, lift = 0.014f, glove = CharacterLook.outfitSuitShade },
            openJacket,
            openJacket,
            openJacket,
            openJacket,
            new ClothFit { cut = covered, openNeck = true, front = neverHides, low = 0.87f, lift = 0.018f },
            new ClothFit { cut = covered, cutFront = covered, low = 0.87f, lift = 0f },
            new ClothFit { cut = covered, openNeck = true, front = neverHides, low = 0.83f, lift = 0f },
            new ClothFit { cut = covered, openNeck = true, front = neverHides, low = 0.5f, lift = 0f },
            new ClothFit { cut = underSleeveless, sleeve = noSleeve, openNeck = true, front = neverHides, back = neverHides, low = 0.87f, lift = 0f },
            new ClothFit { cut = covered, openNeck = true, front = neverHides, low = 0.795f, lift = 0f },
            new ClothFit { cut = covered, cutFront = covered, low = 0.55f, lift = 0.004f },
            new ClothFit { cut = covered, cutFront = covered, low = 0.78f, lift = 0f },
            new ClothFit { cut = covered, openNeck = true, front = neverHides, low = 0.58f, lift = 0.012f }
        };

        static readonly ClothFit[] pants =
        {
            trousers,
            trousers,
            trousers,
            new ClothFit { leg = 0.585f, loose = true, highWaist = true },
            new ClothFit { leg = 0.56f, loose = true, highWaist = true },
            trousers,
            trousers,
            trousers,
            trousers,
            new ClothFit { leg = 0.15f, coversBoots = true },
            trousers,
            new ClothFit { leg = 0.17f },
            new ClothFit { leg = 0.18f },
            new ClothFit { leg = 0.13f },
            new ClothFit { leg = 0.53f, loose = true },
            new ClothFit { leg = 0.13f },
            new ClothFit { leg = 0.16f },
            new ClothFit { leg = 0.34f, highWaist = true },
            new ClothFit { leg = 0.17f },
            new ClothFit { leg = 0.64f, loose = true },
            new ClothFit { leg = 0.5f, loose = true }
        };

        static readonly ClothFit[] shoes =
        {
            plain,
            plain,
            plain,
            new ClothFit { bands = new[] { new BodyBand(BodyArea.Leg, -1f, 0.28f, CharacterLook.white) } },
            new ClothFit { bands = new[] { new BodyBand(BodyArea.Leg, -1f, 0.2f, CharacterLook.white) } },
            plain,
            plain,
            plain,
            plain,
            plain,
            plain,
            plain,
            plain,
            plain,
            plain,
            plain,
            plain
        };

        public static ClothFit Top(int variant) => At(tops, variant);

        public static ClothFit Jacket(int variant) => At(jackets, variant);

        public static ClothFit Pants(int variant) => At(pants, variant);

        public static ClothFit Shoes(int variant) => At(shoes, variant);

        static ClothFit At(ClothFit[] table, int variant) => variant >= 0 && variant < table.Length ? table[variant] : table[0];
    }
}
