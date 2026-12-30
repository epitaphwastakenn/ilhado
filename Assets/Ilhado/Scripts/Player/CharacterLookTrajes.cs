using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterLook
    {
        public const int firstCast = 6;

        public const int arcaneLume = 6;
        public const int arcaneLumeDeep = 7;
        public const int mineLamp = 8;
        public const int arcaneLining = 9;
        public const int mineGray = 10;
        public const int mineGrayDark = 11;

        static readonly Color32[] castColors =
        {
            new Color32(110, 236, 250, 255),
            new Color32(46, 150, 214, 255),
            new Color32(255, 206, 120, 255),
            new Color32(20, 24, 46, 255),
            new Color32(92, 96, 104, 255),
            new Color32(62, 65, 72, 255)
        };
    }
}
