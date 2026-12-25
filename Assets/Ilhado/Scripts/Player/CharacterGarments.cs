using UnityEngine;

namespace Ilhado
{
    public enum ClothPattern : byte
    {
        Plain,
        Plaid,
        Floral,
        Camo,
        Tartan
    }

    public static class CharacterGarments
    {
        public const int shirtCount = 12;
        public const int pantsCount = 9;
        public const int vestCount = 6;
        public const int covered = 64;
        public const int costume = 128;
        public const int floralShirt = 6;
        public const int tankTop = 7;
        public const int coverall = 9;
        public const int poncho = 11;
        public const int shorts = 1;
        public const int kilt = 8;
        public const float kiltLow = 0.525f;
        public const float kiltHem = 0.505f;
        public const float kiltScale = 0.5f;
        public const float kiltGirth = 0.72f;

        const float noSleeve = 9f;

        static readonly float[] sleeveEnds = { 0.32f, 0f, 0f, 0f, 0f, 0f, 0.293f, noSleeve, 0f, 0.263f, 0f, 0.32f };
        static readonly float[] frontCovers = { 1.325f, 1.32f, 1.32f, 1.33f, 1.3f, 1.25f, 1.18f, 1.13f, 1.3f, 1.31f, 1.32f, 0f };
        static readonly float[] backCovers = { 1.325f, 1.32f, 1.32f, 1.33f, 1.32f, 1.32f, 1.3f, 1.13f, 1.32f, 1.32f, 1.32f, 0f };
        static readonly float[] legCovers = { 0.12f, 0.6f, 0.22f, 0.22f, 0.15f, 0.12f, 0.22f, 0.14f, 9f };
        static readonly float[] shirtLifts = { 0.009f, 0.018f, 0.018f, 0.009f, 0.02f, 0.014f, 0.016f, 0.008f, 0.013f, 0.015f, 0.034f, 0.012f };
        static readonly float[] vestLifts = { 0.011f, 0.006f, 0.022f, 0f, 0f, 0.034f };
        static readonly ClothPattern[] shirtPatterns = { ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Camo, ClothPattern.Plain, ClothPattern.Plaid, ClothPattern.Floral, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain };

        static float At(float[] table, int index) => table[Mathf.Clamp(index, 0, table.Length - 1)];

        public static float SleeveEnd(int shirt) => shirt < 0 ? noSleeve : At(sleeveEnds, shirt);

        public static bool ShowsWrist(int shirt) => SleeveEnd(shirt) > 0.1f;

        public static bool OpenNeck(int shirt) => shirt <= 0 || shirt == floralShirt || shirt == tankTop;

        public static bool ShowsChest(int shirt) => shirt < 0 || shirt == floralShirt || shirt == tankTop;

        public static bool ShowsLegs(int pants) => pants < 0 || pants == shorts || pants == kilt;

        public static bool BareFeet(int pants) => pants < 0 || pants == shorts;

        public static ClothPattern ShirtPattern(int shirt) => shirt < 0 || shirt >= shirtPatterns.Length ? ClothPattern.Plain : shirtPatterns[shirt];

        public static ClothPattern PantsPattern(int pants) => pants == 3 ? ClothPattern.Camo : pants == kilt ? ClothPattern.Tartan : ClothPattern.Plain;

        public static bool IsCostume(in CharacterWear wear, bool geared) => geared && wear.vest < 0 && wear.shirt < 3 && wear.pants < 3;

        public static int ShirtPiece(in CharacterWear wear, bool geared)
        {
            if (wear.shirt < 0) return -1;
            if (IsCostume(wear, geared)) return wear.shirt + costume;
            return geared || wear.vest >= 0 || wear.shirt == poncho && (wear.backpack >= 0 || wear.tuckTop > 0f) ? wear.shirt + covered : wear.shirt;
        }

        public static int PantsPiece(in CharacterWear wear, bool geared)
        {
            if (wear.pants < 0) return -1;
            if (IsCostume(wear, geared)) return wear.pants + costume;
            return wear.shirt >= 0 && wear.shirt != coverall && wear.shirt != poncho ? wear.pants + covered : wear.pants;
        }

        public static float StrapLift(in CharacterWear wear) => wear.vest >= 0 ? At(vestLifts, wear.vest) : wear.shirt >= 0 ? At(shirtLifts, wear.shirt) : 0f;

        public static bool Hides(in CharacterWear wear, Vector2 uv, Vector3 point)
        {
            float x = uv.x * CharacterLook.atlasWidth;
            float y = uv.y * CharacterLook.atlasHeight;
            if (y < CharacterLook.torsoRegion.height)
            {
                if (x < CharacterLook.torsoRegion.x) return false;
                if (point.y < 0.95f) return wear.pants >= 0;
                if (wear.shirt < 0 || point.y < 1f) return false;
                bool front = point.z > 0f && Mathf.Abs(point.x) < 0.12f;
                return point.y < At(front ? frontCovers : backCovers, wear.shirt);
            }
            if (x >= CharacterLook.paletteX) return false;
            if (x >= CharacterLook.legRightRegion.x) return wear.pants >= 0 && Along(CharacterLook.legRightRegion, y) > At(legCovers, wear.pants);
            if (wear.shirt < 0 || wear.shirt == poncho) return false;
            float end = SleeveEnd(wear.shirt);
            return Along(CharacterLook.armRightRegion, y) > (end > 0f ? end + 0.09f : 0.05f);
        }

        static float Along(in LookRegion region, float y) => region.low + (y - region.y - CharacterLook.margin) / (region.height - CharacterLook.margin * 2f) * (region.high - region.low);
    }
}
