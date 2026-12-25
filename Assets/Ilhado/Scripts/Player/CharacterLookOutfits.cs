using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterLook
    {
        public const int firstOutfit = 128;
        const int outfitLimit = 32;

        public const int outfitMint = firstOutfit + 0;
        public const int outfitMintDeep = firstOutfit + 1;
        public const int outfitCream = firstOutfit + 2;
        public const int outfitCoral = firstOutfit + 3;
        public const int outfitCaramel = firstOutfit + 4;
        public const int outfitCaramelDeep = firstOutfit + 5;
        public const int outfitPlush = firstOutfit + 6;
        public const int outfitRibbon = firstOutfit + 7;
        public const int outfitNavy = firstOutfit + 8;
        public const int outfitNavyDeep = firstOutfit + 9;
        public const int outfitPlum = firstOutfit + 10;
        public const int outfitPlumDeep = firstOutfit + 11;
        public const int outfitRose = firstOutfit + 12;
        public const int outfitRosePale = firstOutfit + 13;
        public const int outfitGold = firstOutfit + 14;
        public const int outfitGoldDeep = firstOutfit + 15;
        public const int outfitInk = firstOutfit + 16;
        public const int outfitInkSoft = firstOutfit + 17;
        public const int outfitInkLight = firstOutfit + 18;
        public const int outfitCrimson = firstOutfit + 19;
        public const int outfitCrimsonDeep = firstOutfit + 20;
        public const int outfitSteel = firstOutfit + 21;
        public const int outfitSteelDeep = firstOutfit + 22;
        public const int outfitSteelLight = firstOutfit + 23;
        public const int outfitRoyal = firstOutfit + 24;
        public const int outfitRoyalDeep = firstOutfit + 25;
        public const int outfitLeaf = firstOutfit + 26;
        public const int outfitLeafDeep = firstOutfit + 27;
        public const int outfitLeafDry = firstOutfit + 28;
        public const int outfitBurlap = firstOutfit + 29;
        public const int outfitSuit = firstOutfit + 30;
        public const int outfitSuitShade = firstOutfit + 31;

        static readonly Color32[] outfitColors =
        {
            new Color32(116, 196, 128, 255),
            new Color32(70, 148, 96, 255),
            new Color32(250, 236, 202, 255),
            new Color32(246, 124, 82, 255),
            new Color32(186, 122, 70, 255),
            new Color32(134, 82, 46, 255),
            new Color32(238, 206, 158, 255),
            new Color32(208, 46, 54, 255),
            new Color32(44, 58, 104, 255),
            new Color32(28, 36, 68, 255),
            new Color32(98, 52, 122, 255),
            new Color32(66, 34, 88, 255),
            new Color32(244, 142, 166, 255),
            new Color32(255, 216, 222, 255),
            new Color32(232, 178, 66, 255),
            new Color32(172, 118, 38, 255),
            new Color32(34, 36, 50, 255),
            new Color32(54, 58, 78, 255),
            new Color32(88, 94, 120, 255),
            new Color32(158, 26, 44, 255),
            new Color32(102, 16, 32, 255),
            new Color32(160, 171, 190, 255),
            new Color32(100, 110, 132, 255),
            new Color32(202, 212, 228, 255),
            new Color32(46, 92, 178, 255),
            new Color32(30, 58, 122, 255),
            new Color32(112, 146, 60, 255),
            new Color32(66, 96, 44, 255),
            new Color32(176, 148, 78, 255),
            new Color32(116, 96, 64, 255),
            new Color32(236, 238, 242, 255),
            new Color32(192, 200, 212, 255)
        };
    }
}
