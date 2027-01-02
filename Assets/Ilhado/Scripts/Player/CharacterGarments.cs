using UnityEngine;

namespace Ilhado
{
    public enum ClothPattern : byte
    {
        Plain,
        Plaid,
        Floral,
        Camo,
        Tartan,
        Mail,
        Pinstripe
    }

    public struct BodyCover
    {
        public bool any;
        public bool hips;
        public float frontLow;
        public float frontHigh;
        public float backLow;
        public float backHigh;
        public float leg;
        public float arm;

        public void Chest(float low, float front, float back)
        {
            if (front > low)
            {
                frontLow = Mathf.Min(frontLow, low);
                frontHigh = Mathf.Max(frontHigh, front);
            }
            if (back <= low) return;
            backLow = Mathf.Min(backLow, low);
            backHigh = Mathf.Max(backHigh, back);
        }
    }

    public static partial class CharacterGarments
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
        public const int firstJacketView = 100;

        const float noSleeve = 9f;

        static readonly float[] sleeveEnds = { 0.32f, 0f, 0f, 0f, 0f, 0f, 0.293f, noSleeve, 0f, 0.263f, 0f, 0.32f };
        static readonly float[] frontCovers = { 1.325f, 1.32f, 1.32f, 1.33f, 1.3f, 1.25f, 1.18f, 1.13f, 1.3f, 1.31f, 1.32f, 0f };
        static readonly float[] backCovers = { 1.325f, 1.32f, 1.32f, 1.33f, 1.32f, 1.32f, 1.3f, 1.13f, 1.32f, 1.32f, 1.32f, 0f };
        static readonly float[] legCovers = { 0.12f, 0.6f, 0.22f, 0.22f, 0.15f, 0.12f, 0.22f, 0.14f, 9f };
        static readonly float[] shirtLifts = { 0.009f, 0.018f, 0.018f, 0.009f, 0.02f, 0.014f, 0.016f, 0.008f, 0.013f, 0.015f, 0.034f, 0.012f };
        static readonly float[] vestLifts = { 0.011f, 0.006f, 0.022f, 0f, 0f, 0.034f };
        static readonly ClothPattern[] shirtPatterns = { ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Camo, ClothPattern.Plain, ClothPattern.Plaid, ClothPattern.Floral, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain, ClothPattern.Plain };

        static float At(float[] table, int index) => table[Mathf.Clamp(index, 0, table.Length - 1)];

        public static float SleeveEnd(int shirt) => shirt < 0 ? noSleeve : HasExtra(extraShirts, shirt, out ExtraFit fit) ? fit.sleeve : At(sleeveEnds, shirt);

        public static bool ShowsWrist(int shirt) => SleeveEnd(shirt) > 0.1f;

        public static bool OpenNeck(int shirt) => shirt <= 0 || shirt == floralShirt || shirt == tankTop;

        public static bool ShowsChest(int shirt) => shirt < 0 || shirt == floralShirt || shirt == tankTop;

        public static bool ShowsLegs(int pants) => pants < 0 || pants == shorts || pants == kilt;

        public static bool BareFeet(int pants) => pants < 0 || pants == shorts;

        public static ClothPattern ShirtPattern(int shirt) => HasExtra(extraShirts, shirt, out ExtraFit fit) ? fit.pattern : shirt < 0 || shirt >= shirtPatterns.Length ? ClothPattern.Plain : shirtPatterns[shirt];

        public static ClothPattern PantsPattern(int pants) => pants == 3 ? ClothPattern.Camo : pants == kilt ? ClothPattern.Tartan : pants == familyPants ? ClothPattern.Pinstripe : ClothPattern.Plain;

        public static bool IsArmBone(int bone) => bone >= 6 && bone <= 11 || bone == 18 || bone == 19 || bone >= 22 && bone <= 31;

        public static int JacketView(int jacket) => firstJacketView + jacket;

        public static bool JacketSleeve(int jacket) => jacket > 0 && !CosmeticFits.Jacket(jacket).plates && CharacterLibrary.Has(CharacterPartGroup.ViewSleeveRight, JacketView(jacket));

        static bool TopSleeve(int top) => top > 0 && CharacterLibrary.Has(CharacterPartGroup.ViewSleeveRight, top);

        public static bool BareWrists(in CharacterWear wear) => !WearsCoat(wear) && ShowsWrist(wear.shirt) && !JacketSleeve(wear.cosmeticJacket) && !TopSleeve(wear.cosmeticTop);

        public static bool ShowsNeck(in CharacterWear wear)
        {
            if (wear.vest >= 0 || wear.cosmeticJacket > 0 && !CosmeticFits.Jacket(wear.cosmeticJacket).openNeck) return false;
            return wear.cosmeticTop > 0 ? CosmeticFits.Top(wear.cosmeticTop).openNeck : OpenNeck(wear.shirt);
        }

        public static int Glove(in CharacterWear wear)
        {
            int jacket = wear.cosmeticJacket > 0 ? CosmeticFits.Jacket(wear.cosmeticJacket).glove : -1;
            if (jacket < 0 && wear.cosmeticTop == 0 && HasExtra(extraShirts, wear.shirt, out ExtraFit fit)) return fit.glove;
            return jacket >= 0 || wear.cosmeticTop == 0 ? jacket : CosmeticFits.Top(wear.cosmeticTop).glove;
        }

        static bool HighWaist(in CharacterWear wear) => wear.cosmeticPants > 0 && CosmeticFits.Pants(wear.cosmeticPants).highWaist;

        public static bool SnugTop(in CharacterWear wear)
        {
            const int sailorTop = 3;
            const int pleatedSkirt = 3;
            return wear.cosmeticJacket > 0 || HighWaist(wear) && !(wear.cosmeticTop == sailorTop && wear.cosmeticPants == pleatedSkirt);
        }

        public static bool UnderHem(in CharacterWear wear)
        {
            if (wear.cosmeticJacket > 0 && CosmeticFits.Jacket(wear.cosmeticJacket).low < 0.9f) return true;
            if (wear.cosmeticTop > 0) return !SnugTop(wear) && CosmeticFits.Top(wear.cosmeticTop).low < 0.95f;
            return wear.shirt >= 0 && wear.shirt != coverall && wear.shirt != poncho;
        }

        public static bool IsCostume(in CharacterWear wear, bool geared) => geared && wear.cosmeticTop == 0 && wear.cosmeticJacket == 0 && wear.cosmeticPants == 0 && wear.vest < 0 && wear.shirt < 3 && wear.pants < 3;

        public static int ShirtPiece(in CharacterWear wear, bool geared)
        {
            if (wear.shirt < 0) return -1;
            if (IsCostume(wear, geared)) return wear.shirt + costume;
            return geared || wear.vest >= 0 || wear.cosmeticJacket > 0 || HighWaist(wear) || wear.shirt == poncho && (wear.backpack >= 0 || wear.tuckTop > 0f) ? wear.shirt + covered : wear.shirt;
        }

        public static int PantsPiece(in CharacterWear wear, bool geared)
        {
            if (wear.pants < 0) return -1;
            if (IsCostume(wear, geared)) return wear.pants + costume;
            return UnderHem(wear) ? wear.pants + covered : wear.pants;
        }

        public static float StrapLift(in CharacterWear wear)
        {
            if (wear.cosmeticJacket > 0) return CosmeticFits.Jacket(wear.cosmeticJacket).lift;
            return wear.cosmeticTop > 0 ? CosmeticFits.Top(wear.cosmeticTop).lift : RealLift(wear);
        }

        static float RealLift(in CharacterWear wear) => wear.vest >= 0 ? HasExtra(extraVests, wear.vest, out ExtraFit vest) ? vest.lift : At(vestLifts, wear.vest) : wear.shirt >= 0 ? HasExtra(extraShirts, wear.shirt, out ExtraFit shirt) ? shirt.lift : At(shirtLifts, wear.shirt) : 0f;

        static float Under(float end) => end > 1f ? noSleeve : end > 0.1f ? end + 0.09f : 0.05f;

        public static BodyCover Cover(in CharacterWear wear)
        {
            const float never = 9f;
            var cover = new BodyCover { hips = wear.pants >= 0, leg = wear.pants >= 0 ? HasExtra(extraPants, wear.pants, out ExtraFit legs) ? legs.leg : At(legCovers, wear.pants) : never, arm = never, frontLow = never, backLow = never };
            if (wear.shirt >= 0)
            {
                bool extra = HasExtra(extraShirts, wear.shirt, out ExtraFit fit);
                cover.Chest(1f, extra ? fit.front : At(frontCovers, wear.shirt), extra ? fit.back : At(backCovers, wear.shirt));
                if (wear.shirt != poncho) cover.arm = Under(SleeveEnd(wear.shirt));
            }
            if (WearsCoat(wear)) cover.arm = Under(0f);
            if (wear.cosmeticTop > 0)
            {
                ClothFit top = CosmeticFits.Top(wear.cosmeticTop);
                cover.Chest(Mathf.Max(1f, top.low + 0.06f), top.front, top.back);
                cover.arm = Under(TopSleeve(wear.cosmeticTop) ? 0f : top.sleeve);
            }
            if (wear.cosmeticJacket > 0)
            {
                ClothFit jacket = CosmeticFits.Jacket(wear.cosmeticJacket);
                cover.Chest(Mathf.Max(1f, jacket.low + 0.06f), jacket.front, jacket.back);
                if (JacketSleeve(wear.cosmeticJacket)) cover.arm = Mathf.Min(cover.arm, jacket.armFrom);
            }
            if (wear.cosmeticPants > 0)
            {
                ClothFit pants = CosmeticFits.Pants(wear.cosmeticPants);
                cover.hips = !pants.loose;
                cover.leg = pants.loose ? never : pants.leg + 0.08f;
            }
            cover.any = cover.hips || cover.leg < never || cover.arm < never || cover.frontLow < never || cover.backLow < never;
            return cover;
        }

        public static bool Hides(in BodyCover cover, Vector2 uv, Vector3 point)
        {
            float x = uv.x * CharacterLook.atlasWidth;
            float y = uv.y * CharacterLook.atlasHeight;
            if (y < CharacterLook.torsoRegion.height)
            {
                if (x < CharacterLook.torsoRegion.x) return false;
                if (point.y < 0.95f) return cover.hips;
                bool front = point.z > 0f && Mathf.Abs(point.x) < 0.12f;
                return front ? point.y >= cover.frontLow && point.y < cover.frontHigh : point.y >= cover.backLow && point.y < cover.backHigh;
            }
            if (x >= CharacterLook.paletteX) return false;
            if (x >= CharacterLook.legRightRegion.x) return Along(CharacterLook.legRightRegion, y) > cover.leg;
            return Along(CharacterLook.armRightRegion, y) > cover.arm;
        }

        static float Along(in LookRegion region, float y) => region.low + (y - region.y - CharacterLook.margin) / (region.height - CharacterLook.margin * 2f) * (region.high - region.low);
    }
}
