using UnityEngine;

namespace Ilhado
{
    public static class CharacterLook
    {
        public const int size = 16;
        public const int slotCount = size * size;

        public const int skin = 0;
        public const int skinShade = 1;
        public const int iris = 2;
        public const int hair = 3;
        public const int hairShade = 4;
        public const int brow = 5;
        public const int torso = 6;
        public const int upperArmTop = 7;
        public const int upperArmLow = 8;
        public const int forearm = 9;
        public const int waistBand = 10;
        public const int pelvis = 11;
        public const int thighTop = 12;
        public const int thighMid = 13;
        public const int legLow = 14;
        public const int shin = 15;
        public const int shirt = 16;
        public const int shirtTrim = 17;
        public const int shirtDark = 18;
        public const int pants = 19;
        public const int pantsTrim = 20;
        public const int pantsDark = 21;
        public const int vest = 22;
        public const int vestTrim = 23;
        public const int backpack = 24;
        public const int backpackTrim = 25;
        public const int hat = 26;
        public const int hatTrim = 27;
        public const int glasses = 28;
        public const int glassesTrim = 29;
        public const int mask = 30;
        public const int maskTrim = 31;
        public const int lip = 32;
        public const int sleeveCuff = 33;

        public const int firstFixed = 64;
        public const int white = 64;
        public const int black = 65;
        public const int eyeWhite = 66;
        public const int pupil = 67;
        public const int mouth = 68;
        public const int tongue = 69;
        public const int teeth = 70;
        public const int blush = 71;
        public const int leather = 72;
        public const int leatherDark = 73;
        public const int rubber = 74;
        public const int metalLight = 75;
        public const int metalDark = 76;
        public const int gold = 77;
        public const int lens = 78;
        public const int glass = 79;
        public const int paper = 80;
        public const int fur = 81;
        public const int tie = 82;
        public const int lace = 83;
        public const int sole = 84;
        public const int underwear = 85;
        public const int underwearBand = 86;
        public const int strap = 87;
        public const int canvas = 88;
        public const int red = 89;
        public const int star = 90;
        public const int brass = 91;
        public const int olive = 92;
        public const int khaki = 93;
        public const int navy = 94;
        public const int orange = 95;
        public const int snow = 96;
        public const int bone = 97;
        public const int furDark = 98;

        static readonly Swatch[] fixedSwatches =
        {
            Swatch.White,
            Swatch.Black,
            Swatch.EyeWhite,
            Swatch.EyeBlack,
            Swatch.CharMouth,
            Swatch.CharTongue,
            Swatch.CharTeeth,
            Swatch.CharBlush,
            Swatch.Leather,
            Swatch.CharLeatherDark,
            Swatch.Rubber,
            Swatch.MetalLight,
            Swatch.MetalDark,
            Swatch.Gold,
            Swatch.CharLens,
            Swatch.Glass,
            Swatch.Paper,
            Swatch.CharFur,
            Swatch.ClothRed,
            Swatch.CharLace,
            Swatch.CharSole,
            Swatch.CharUnderwear,
            Swatch.CharUnderwearBand,
            Swatch.CharStrap,
            Swatch.CharCanvas,
            Swatch.Red,
            Swatch.CharStar,
            Swatch.CharBrass,
            Swatch.ClothOlive,
            Swatch.ClothKhaki,
            Swatch.ClothNavy,
            Swatch.ClothOrange,
            Swatch.Snow,
            Swatch.Bone,
            Swatch.CharFurDark
        };

        public static Vector2 Uv(int slot)
        {
            int clamped = Mathf.Clamp(slot, 0, slotCount - 1);
            return new Vector2((clamped % size + 0.5f) / size, (clamped / size + 0.5f) / size);
        }

        public static void FillFixed(Color32[] colors)
        {
            for (int i = 0; i < fixedSwatches.Length && firstFixed + i < colors.Length; i++) colors[firstFixed + i] = Palette.ColorOf(fixedSwatches[i]);
        }

        public static Color32 Shade(Color color, float amount)
        {
            return new Color(color.r * amount, color.g * amount, color.b * amount, 1f);
        }
    }
}
