using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterPaint
    {
        const float shirtLow = 0.845f;
        const float pantsHigh = 0.985f;
        const float viewCloth = 0.115f;

        static void PaintShirtCloth(in CharacterWear wear)
        {
            if (wear.shirt < 0 || wear.shirt == CharacterGarments.tankTop) return;
            Color tint = wear.shirt == CharacterGarments.poncho ? (Color)slots[CharacterLook.plainShirt] : wear.shirtTint;
            ClothPattern pattern = CharacterGarments.ShirtPattern(wear.shirt);
            if (pattern == ClothPattern.Plain || pattern == ClothPattern.Camo)
            {
                canvas.Flood(tint, beltTop, 2f);
                return;
            }
            if (pattern == ClothPattern.Pinstripe)
            {
                DyePinstripe(tint, shirtLow, 2f);
                return;
            }
            Vector3 cloth = ClothWeave.Tone(tint);
            float girth = canvas.girth;
            if (pattern == ClothPattern.Floral) canvas.Dye((across, along, under) => Mathf.Abs(across) * girth < 0.062f * (1f - (1.366f - along) / 0.155f) - 0.003f ? under : ClothWeave.Color(ClothPattern.Floral, across * girth, along, cloth), shirtLow, 2f);
            else canvas.Dye((across, along, under) => ClothWeave.Color(pattern, across * girth, along, cloth), shirtLow, 2f);
        }

        static void PaintPantsCloth(in CharacterWear wear)
        {
            if (CharacterGarments.PantsPattern(wear.pants) == ClothPattern.Pinstripe) DyePinstripe(wear.pantsTint, 0f, pantsHigh);
            if (CharacterGarments.PantsPattern(wear.pants) != ClothPattern.Camo) return;
            Vector3 cloth = ClothWeave.Tone(wear.pantsTint);
            float girth = canvas.girth;
            canvas.Dye((across, along, under) => ClothWeave.Color(ClothPattern.Camo, across * girth, along, cloth), 0.74f, pantsHigh, true);
        }

        static void PaintSleeveCloth(in CharacterWear wear, bool view)
        {
            float end = CharacterGarments.SleeveEnd(wear.shirt);
            if (end > 1f) return;
            float from = wear.shirt == 0 ? shortSleeve : end > 0f ? end : view ? viewCloth : 0f;
            ClothPattern pattern = CharacterGarments.ShirtPattern(wear.shirt);
            if (pattern == ClothPattern.Plain)
            {
                canvas.Flood(wear.shirt == CharacterGarments.poncho ? (Color)slots[CharacterLook.plainShirt] : wear.shirtTint, view ? viewSleeve : from, 2f);
                return;
            }
            if (pattern == ClothPattern.Pinstripe)
            {
                canvas.Flood(slots[CharacterLook.outfitCream], from, 2f);
                return;
            }
            Vector3 cloth = ClothWeave.Tone(wear.shirtTint);
            float girth = canvas.girth;
            canvas.Dye((across, along, under) => ClothWeave.Color(pattern, across * girth, along, cloth), from, 2f, pattern == ClothPattern.Camo);
        }

        static void PaintLegCloth(in CharacterWear wear)
        {
            if (wear.pants < 0) return;
            Vector3 cloth = ClothWeave.Tone(wear.pantsTint);
            switch (CharacterGarments.PantsPattern(wear.pants))
            {
                case ClothPattern.Camo:
                    float girth = canvas.girth;
                    canvas.Dye((across, along, under) => ClothWeave.Color(ClothPattern.Camo, across * girth, along, cloth), 0.16f, 2f, true);
                    return;
                case ClothPattern.Tartan:
                    canvas.Dye((across, along, under) => ClothWeave.Color(ClothPattern.Tartan, across * CharacterGarments.kiltGirth, CharacterGarments.kiltHem + (along - CharacterGarments.kiltLow) / CharacterGarments.kiltScale, cloth), CharacterGarments.kiltLow - 0.004f, 2f);
                    return;
                case ClothPattern.Pinstripe:
                    DyePinstripe(wear.pantsTint, -1f, 2f);
                    return;
                default:
                    canvas.Flood(wear.pantsTint, wear.pants == CharacterGarments.shorts ? shortsHem : -1f, 2f);
                    return;
            }
        }
    }
}
