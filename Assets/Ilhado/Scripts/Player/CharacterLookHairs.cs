using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterLook
    {
        public const int firstSpecialHair = 236;
        const int specialHairLimit = 20;

        public const int emberDeep = 236;
        public const int ember = 237;
        public const int flame = 238;
        public const int flameLight = 239;
        public const int flameTip = 240;
        public const int silverDeep = 241;
        public const int silverShade = 242;
        public const int silver = 243;
        public const int silverLight = 244;
        public const int cherryDeep = 245;
        public const int cherryShade = 246;
        public const int cherry = 247;
        public const int cherryLight = 248;
        public const int bowRose = 249;
        public const int bowRoseShade = 250;
        public const int bowRed = 251;
        public const int bowRedShade = 252;
        public const int satin = 253;
        public const int satinShade = 254;
        public const int bowSkyShade = 255;

        static readonly Color32[] specialHairColors =
        {
            new Color32(112, 20, 26, 255),
            new Color32(206, 42, 28, 255),
            new Color32(244, 108, 26, 255),
            new Color32(255, 178, 46, 255),
            new Color32(255, 232, 136, 255),
            new Color32(72, 70, 96, 255),
            new Color32(128, 132, 160, 255),
            new Color32(184, 190, 210, 255),
            new Color32(222, 228, 242, 255),
            new Color32(110, 18, 58, 255),
            new Color32(164, 28, 82, 255),
            new Color32(222, 52, 112, 255),
            new Color32(255, 118, 160, 255),
            new Color32(250, 156, 196, 255),
            new Color32(214, 104, 154, 255),
            new Color32(216, 44, 58, 255),
            new Color32(150, 24, 42, 255),
            new Color32(58, 54, 72, 255),
            new Color32(34, 32, 44, 255),
            new Color32(36, 98, 176, 255)
        };
    }
}
