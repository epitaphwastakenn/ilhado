using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterPaint
    {
        const float wristLine = 0.03f;
        const float gloveLine = 0.02f;
        const float edge = 0.04f;

        static void CoverTorso(in CharacterWear wear)
        {
            canvas.ClearClip();
            if (wear.cosmeticPants > 0) canvas.Flood(wear.pantsTint, 0f, beltTop);
            if (wear.cosmeticTop == 0) return;
            ClothFit top = CosmeticFits.Top(wear.cosmeticTop);
            canvas.Flood(wear.shirtTint, top.low + edge, Mathf.Min(top.front, top.back) - edge);
        }

        static void CoverArm(in CharacterWear wear, bool view)
        {
            canvas.ClearClip();
            if (wear.cosmeticTop > 0)
            {
                ClothFit top = CosmeticFits.Top(wear.cosmeticTop);
                Color32 dye = top.sleeveSlot >= 0 ? slots[top.sleeveSlot] : (Color32)wear.shirtTint;
                bool full = CharacterLibrary.Has(CharacterPartGroup.ViewSleeveRight, wear.cosmeticTop);
                if (full) canvas.Flood(dye, wristLine, 2f);
                else if (!view && top.sleeve > 0f && top.sleeve < 1f) canvas.Flood(dye, top.sleeve + edge, 2f);
            }
            if (CharacterGarments.JacketSleeve(wear.cosmeticJacket)) canvas.Flood(wear.jacketTint, CosmeticFits.Jacket(wear.cosmeticJacket).armFrom - edge, 2f);
            int glove = CharacterGarments.Glove(wear);
            if (glove >= 0) canvas.Flood(slots[glove], -1f, gloveLine);
        }

        static void CoverLeg(in CharacterWear wear)
        {
            canvas.ClearClip();
            if (wear.cosmeticShoes > 0)
            {
                foreach (BodyBand band in CosmeticFits.Shoes(wear.cosmeticShoes).bands) canvas.Flood(slots[band.slot], band.low, band.high);
            }
            if (wear.cosmeticPants > 0) canvas.Flood(wear.pantsTint, CosmeticFits.Pants(wear.cosmeticPants).leg, 2f);
        }
    }
}
