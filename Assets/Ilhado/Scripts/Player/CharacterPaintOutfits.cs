namespace Ilhado
{
    public static partial class CharacterPaint
    {
        readonly struct Cover
        {
            public readonly int part;
            public readonly float low;
            public readonly float high;
            public readonly int slot;

            public Cover(int part, float low, float high, int slot)
            {
                this.part = part;
                this.low = low;
                this.high = high;
                this.slot = slot;
            }
        }

        const int torso = 0;
        const int arm = 1;
        const int leg = 2;

        static readonly Cover[][] outfitCovers =
        {
            new Cover[0],
            new[] { new Cover(torso, 0f, 2f, CharacterLook.outfitMint), new Cover(arm, 0.02f, 2f, CharacterLook.outfitMint), new Cover(leg, -1f, 2f, CharacterLook.outfitMint) },
            new[] { new Cover(torso, 0f, 2f, CharacterLook.outfitCaramel), new Cover(arm, 0.02f, 2f, CharacterLook.outfitCaramel), new Cover(leg, -1f, 2f, CharacterLook.outfitCaramel) },
            new[] { new Cover(torso, 0f, 0.955f, CharacterLook.outfitNavyDeep), new Cover(torso, 0.955f, 2f, CharacterLook.outfitSuit), new Cover(arm, 0.02f, 2f, CharacterLook.outfitSuit), new Cover(leg, -1f, 0.42f, CharacterLook.white), new Cover(leg, 0.352f, 0.366f, CharacterLook.outfitNavy), new Cover(leg, 0.326f, 0.34f, CharacterLook.outfitNavy), new Cover(leg, 0.535f, 2f, CharacterLook.outfitNavyDeep) },
            new[] { new Cover(torso, 0f, 2f, CharacterLook.outfitPlum), new Cover(arm, 0.1f, 2f, CharacterLook.outfitPlum), new Cover(leg, -1f, 0.2f, CharacterLook.white), new Cover(leg, 0.2f, 2f, CharacterLook.outfitPlum) },
            new[] { new Cover(torso, 0f, 2f, CharacterLook.outfitInk), new Cover(arm, 0.02f, 2f, CharacterLook.outfitInk), new Cover(arm, -1f, 0.02f, CharacterLook.outfitInkSoft), new Cover(leg, -1f, 2f, CharacterLook.outfitInk) },
            new[] { new Cover(torso, 0f, 0.93f, CharacterLook.outfitInkSoft), new Cover(torso, 0.93f, 2f, CharacterLook.outfitInk), new Cover(arm, -1f, 0.02f, CharacterLook.outfitInkSoft), new Cover(arm, 0.02f, 2f, CharacterLook.outfitInk), new Cover(leg, -1f, 2f, CharacterLook.outfitInkSoft) },
            new[] { new Cover(torso, 0f, 0.9f, CharacterLook.outfitNavy), new Cover(torso, 0.9f, 2f, CharacterLook.outfitSuit), new Cover(arm, -1f, 0.02f, CharacterLook.white), new Cover(arm, 0.02f, 2f, CharacterLook.outfitSuit), new Cover(leg, -1f, 0.36f, CharacterLook.outfitInk), new Cover(leg, 0.36f, 2f, CharacterLook.outfitNavy) },
            new[] { new Cover(torso, 0f, 2f, CharacterLook.outfitLeafDeep), new Cover(arm, 0.02f, 2f, CharacterLook.outfitLeafDeep), new Cover(leg, -1f, 2f, CharacterLook.outfitLeafDeep) },
            new[] { new Cover(torso, 0f, 2f, CharacterLook.outfitSteelDeep), new Cover(arm, 0.02f, 2f, CharacterLook.outfitSteelDeep), new Cover(arm, -1f, 0.02f, CharacterLook.outfitSteelDeep), new Cover(leg, -1f, 2f, CharacterLook.outfitSteelDeep) },
            new[] { new Cover(torso, 0f, 2f, CharacterLook.outfitSuitShade), new Cover(arm, 0.02f, 2f, CharacterLook.outfitSuitShade), new Cover(arm, -1f, 0.02f, CharacterLook.outfitSuitShade), new Cover(leg, -1f, 2f, CharacterLook.outfitSuitShade) }
        };

        static void CoverWithOutfit(int outfit, int part)
        {
            if (outfit <= 0 || outfit >= outfitCovers.Length) return;
            canvas.ClearClip();
            if (part != torso) canvas.Flood(slots[CharacterLook.skin]);
            foreach (Cover cover in outfitCovers[outfit])
            {
                if (cover.part == part) canvas.Flood(slots[cover.slot], cover.low, cover.high);
            }
        }
    }
}
