using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    public enum HairFit : byte
    {
        Loose,
        Flat,
        Flaps,
        Hidden
    }

    public readonly struct HatFit
    {
        public readonly HairFit hair;
        public readonly bool ears;
        public readonly bool closed;
        public readonly bool sealedFace;

        public HatFit(HairFit hair, bool ears = true, bool closed = false, bool sealedFace = false)
        {
            this.hair = hair;
            this.ears = ears;
            this.closed = closed;
            this.sealedFace = sealedFace;
        }
    }

    public readonly struct MaskFit
    {
        public readonly bool mouth;
        public readonly bool hood;
        public readonly bool shield;

        public MaskFit(bool mouth, bool hood = false, bool shield = false)
        {
            this.mouth = mouth;
            this.hood = hood;
            this.shield = shield;
        }
    }

    [NoAutoStaticsCleanup]
    public static partial class CharacterHeadgear
    {
        public const int extraPiece = 100;
        public const int firstPlainMask = 7;

        static readonly HatFit[] hats =
        {
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flaps, false),
            new HatFit(HairFit.Flaps, false),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Flat),
            new HatFit(HairFit.Hidden, false, true)
        };

        static readonly MaskFit[] masks = { new MaskFit(true, true), new MaskFit(false), new MaskFit(true, false, true) };
        static readonly float[] packTops = { 1.33f, 1.35f, 1.63f, 1.47f, 1.35f, 1.44f, 1.36f, 1.42f, 0f };

        public static int hatCount => hats.Length;
        public static int glassesCount => 4;
        public static int maskCount => firstPlainMask + masks.Length;
        public static int packCount => packTops.Length;

        public static HatFit Hat(int style) => style < 0 ? default : ExtraHat(style, out HatFit extra) ? extra : style < hats.Length ? hats[style] : new HatFit(HairFit.Flat);

        public static MaskFit Mask(int style) => style < 0 ? default : style < firstPlainMask || style >= maskCount ? new MaskFit(true) : masks[style - firstPlainMask];

        public static float PackTop(int style) => style < 0 ? 0f : packTops[style < packTops.Length ? style : packTops.Length - 1];
    }
}
