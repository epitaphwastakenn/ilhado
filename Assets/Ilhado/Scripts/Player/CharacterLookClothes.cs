using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterLook
    {
        public const int firstCloth = 100;
        const int clothLimit = 28;

        public const int stitching = 100;
        public const int silkTie = 101;
        public const int plainShirt = 102;
        public const int gearCoyote = 103;
        public const int reflective = 104;
        public const int fleece = 105;
        public const int combatDark = 106;
        public const int combatPlate = 107;
        public const int coatLining = 108;
        public const int polishedShoe = 109;
        public const int polishedSole = 110;
        public const int stripeRust = 111;
        public const int stripeStraw = 112;
        public const int stripeTeal = 113;

        static readonly Color32[] clothColors =
        {
            new Color32(222, 158, 78, 255),
            new Color32(158, 36, 46, 255),
            new Color32(240, 240, 234, 255),
            new Color32(150, 128, 92, 255),
            new Color32(222, 232, 214, 255),
            new Color32(232, 216, 186, 255),
            new Color32(48, 52, 54, 255),
            new Color32(74, 80, 80, 255),
            new Color32(132, 40, 52, 255),
            new Color32(40, 34, 36, 255),
            new Color32(86, 62, 46, 255),
            new Color32(196, 78, 48, 255),
            new Color32(236, 196, 104, 255),
            new Color32(44, 124, 126, 255)
        };
    }
}
