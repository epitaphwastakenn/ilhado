using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct CharacterWear
    {
        public int shirt;
        public int pants;
        public int vest;
        public int backpack;
        public int hat;
        public int glasses;
        public int mask;
        public int maskWear;
        public int shoes;
        public int cosmeticTop;
        public int cosmeticJacket;
        public int cosmeticPants;
        public int cosmeticShoes;
        public byte hairRule;
        public float tuckTop;
        public Color shirtTint;
        public Color pantsTint;
        public Color jacketTint;
        public Color shoesTint;
        public Color vestTint;
        public Color backpackTint;
        public Color hatTint;
        public Color glassesTint;
        public Color maskTint;

        public static CharacterWear None()
        {
            return new CharacterWear { shirt = -1, pants = -1, vest = -1, backpack = -1, hat = -1, glasses = -1, mask = -1, shoes = -1, shirtTint = Color.white, pantsTint = Color.white, vestTint = Color.white, backpackTint = Color.white, hatTint = Color.white, glassesTint = Color.white, maskTint = Color.white };
        }
    }

    [NoAutoStaticsCleanup]
    public static partial class CharacterPaint
    {
        const float beltTop = 0.955f;
        const float beltLow = 0.925f;
        const float chinLine = 1.399f;
        const float shortsHem = 0.53f;
        const float shortSleeve = 0.338f;
        const float viewSleeve = 0.165f;

        [ThreadStatic] static InkCanvas threadCanvas;
        [ThreadStatic] static Color32[] threadSlots;

        static InkCanvas canvas => threadCanvas ?? (threadCanvas = new InkCanvas());
        static Color32[] slots => threadSlots ?? (threadSlots = new Color32[CharacterLook.slotCount]);

        public static void Paint(Color32[] pixels, int width, int height, in CharacterProfile profile, in CharacterWear worn)
        {
            CharacterWear wear = CharacterCover.Over(profile, worn);
            FillSlots(slots, profile, wear);
            CharacterLook.PaintPalette(pixels, width, height, slots);
            PaintStrands(pixels, width, height, profile);
            canvas.Begin(pixels, width, height, CharacterLook.headRegion);
            PaintHead(profile);
            canvas.Begin(pixels, width, height, CharacterLook.torsoRegion);
            PaintTorso(profile, wear);
            canvas.Begin(pixels, width, height, CharacterLook.armRightRegion);
            PaintArm(profile, wear, true, shortSleeve);
            canvas.Begin(pixels, width, height, CharacterLook.armLeftRegion);
            PaintArm(profile, wear, false, shortSleeve);
            canvas.Begin(pixels, width, height, CharacterLook.legRightRegion);
            PaintLeg(profile, wear, true);
            canvas.Begin(pixels, width, height, CharacterLook.legLeftRegion);
            PaintLeg(profile, wear, false);
        }

        public static void PaintView(Color32[] pixels, int width, int height, in CharacterProfile profile, in CharacterWear worn)
        {
            CharacterWear wear = CharacterCover.Over(profile, worn);
            FillSlots(slots, profile, wear);
            CharacterLook.PaintPalette(pixels, width, height, slots);
            CharacterWear bare = wear;
            if (CharacterGarments.ShowsWrist(bare.shirt)) bare.shirt = -1;
            canvas.Begin(pixels, width, height, CharacterLook.viewRightRegion);
            PaintArm(profile, bare, true, viewSleeve);
            canvas.Begin(pixels, width, height, CharacterLook.viewLeftRegion);
            PaintArm(profile, bare, false, viewSleeve);
        }

        public static void FillSlots(Color32[] colors, in CharacterProfile profile, in CharacterWear wear)
        {
            CharacterLook.FillFixed(colors);
            Color skin = profile.skin;
            Color hair = profile.hair;
            Color brow = profile.brows;
            colors[CharacterLook.skin] = skin;
            colors[CharacterLook.skinShade] = CharacterLook.Shade(skin, 0.84f);
            colors[CharacterLook.skinDeep] = CharacterLook.Shade(skin, 0.62f);
            colors[CharacterLook.skinLight] = CharacterLook.Tint(skin, 0.28f);
            colors[CharacterLook.nail] = Color.Lerp(skin, new Color(1f, 0.84f, 0.8f), 0.3f);
            colors[CharacterLook.lip] = CharacterLook.Shade(skin, 0.78f);
            colors[CharacterLook.noseSkin] = NoseColor(profile, skin);
            colors[CharacterLook.iris] = profile.eyes;
            colors[CharacterLook.irisLeft] = profile.eyesLeft;
            colors[CharacterLook.irisRim] = CharacterLook.Shade(profile.eyes, 0.6f);
            colors[CharacterLook.irisRimLeft] = CharacterLook.Shade(profile.eyesLeft, 0.6f);
            colors[CharacterLook.hair] = hair;
            colors[CharacterLook.hairShade] = CharacterLook.Shade(hair, 0.74f);
            colors[CharacterLook.hairDeep] = CharacterLook.Shade(hair, 0.55f);
            colors[CharacterLook.brow] = CharacterLook.Shade(brow, 0.82f);
            colors[CharacterLook.browShade] = CharacterLook.Shade(brow, 0.62f);
            Color metal = profile.ColorOf(Trait.Metal);
            colors[CharacterLook.jewel] = metal;
            colors[CharacterLook.jewelShade] = CharacterLook.Shade(metal, 0.66f);
            Lips(colors, profile, skin);
            Color lid = LidColor(profile, skin);
            colors[CharacterLook.eyelid] = lid;
            colors[CharacterLook.eyelidEdge] = CharacterLook.Shade(lid, 0.66f);
            colors[CharacterLook.lash] = Color.Lerp(CharacterLook.Shade(brow, 0.35f), Color.black, 0.45f);
            Color fabric = profile.ColorOf(Trait.UnderwearColor);
            Color detail = profile.ColorOf(Trait.PatternColor);
            colors[CharacterLook.fabric] = fabric;
            colors[CharacterLook.fabricShade] = CharacterLook.Shade(fabric, 0.76f);
            colors[CharacterLook.fabricTrim] = detail;
            Color sock = profile.ColorOf(Trait.SocksColor);
            colors[CharacterLook.sock] = sock;
            colors[CharacterLook.sockTrim] = SockTrim(sock);
            if (wear.cosmeticTop > 0) Dyed(colors, CharacterLook.shirt, CosmeticSlot.Top, wear.cosmeticTop, wear.shirtTint);
            else Tinted(colors, CharacterLook.shirt, CharacterLook.shirtTrim, CharacterLook.shirtDark, wear.shirtTint);
            if (wear.cosmeticPants > 0) Dyed(colors, CharacterLook.pants, CosmeticSlot.Pants, wear.cosmeticPants, wear.pantsTint);
            else Tinted(colors, CharacterLook.pants, CharacterLook.pantsTrim, CharacterLook.pantsDark, wear.pantsTint);
            Dyed(colors, CharacterLook.jacket, CosmeticSlot.Jacket, wear.cosmeticJacket, wear.jacketTint);
            Dyed(colors, CharacterLook.shoes, CosmeticSlot.Shoes, wear.cosmeticShoes, wear.shoesTint);
            HairTips(colors, profile);
            Tinted(colors, CharacterLook.vest, CharacterLook.vestTrim, -1, wear.vestTint);
            Tinted(colors, CharacterLook.backpack, CharacterLook.backpackTrim, -1, wear.backpackTint);
            Tinted(colors, CharacterLook.hat, CharacterLook.hatTrim, -1, wear.hatTint);
            Tinted(colors, CharacterLook.glasses, CharacterLook.glassesTrim, -1, wear.glassesTint);
            Tinted(colors, CharacterLook.mask, CharacterLook.maskTrim, -1, wear.maskTint);
            Cracks(colors, wear.maskWear);
        }

        static void Tinted(Color32[] colors, int main, int trim, int dark, Color color)
        {
            colors[main] = color;
            colors[trim] = CharacterLook.Shade(color, 0.76f);
            if (dark >= 0) colors[dark] = CharacterLook.Shade(color, 0.58f);
        }

        static void Dyed(Color32[] colors, int main, CosmeticSlot slot, int variant, Color color)
        {
            colors[main] = color;
            colors[main + 1] = CosmeticTints.Trim(slot, variant, color);
            colors[main + 2] = CosmeticTints.Dark(slot, variant, color);
        }

        static void HairTips(Color32[] colors, in CharacterProfile profile)
        {
            const int tips = 1;
            const int fade = 2;
            const int rainbow = 9;
            int pattern = profile[Trait.Streaks];
            Color streak = profile.ColorOf(Trait.StreakColor);
            Color tip = pattern == tips || pattern == fade ? streak : profile.hair;
            colors[CharacterLook.flameLight] = CharacterLook.Tint(tip, 0.3f);
            colors[CharacterLook.flameTip] = CharacterLook.Tint(tip, 0.6f);
            if (pattern == 0 || pattern == rainbow) return;
            colors[CharacterLook.cherryDeep] = CharacterLook.Shade(streak, 0.55f);
            colors[CharacterLook.cherryShade] = CharacterLook.Shade(streak, 0.76f);
            colors[CharacterLook.cherry] = streak;
            colors[CharacterLook.cherryLight] = CharacterLook.Tint(streak, 0.16f);
        }

        static void Cracks(Color32[] colors, int stage)
        {
            Color broken = CharacterLook.Tint(colors[CharacterLook.visorShine], 0.55f);
            colors[CharacterLook.crackOne] = stage >= 1 ? broken : (Color)colors[CharacterLook.visor];
            colors[CharacterLook.crackTwo] = stage >= 2 ? broken : (Color)colors[CharacterLook.visor];
            colors[CharacterLook.crackThree] = stage >= 3 ? broken : (Color)colors[CharacterLook.visor];
        }

        static Color SockTrim(Color sock) => sock.grayscale > 0.55f ? CharacterLook.Shade(sock, 0.62f) : CharacterLook.Tint(sock, 0.55f);

        static void Lips(Color32[] colors, in CharacterProfile profile, Color skin)
        {
            int tone = profile[Trait.Lips];
            Color natural = Color.Lerp(CharacterLook.Shade(skin, 0.74f), new Color(0.72f, 0.26f, 0.26f), 0.3f);
            Color lips = tone > 0 ? profile.ColorOf(Trait.Lips) : natural;
            int paint = profile[Trait.FacePaint];
            if (tone == 0 && paint == 13) lips = new Color(0.12f, 0.1f, 0.13f);
            if (tone == 0 && (paint == 5 || paint == 14)) lips = new Color(0.82f, 0.1f, 0.12f);
            colors[CharacterLook.mouthLine] = tone > 0 ? CharacterLook.Shade(lips, 0.82f) : Palette.ColorOf(Swatch.CharMouth);
            colors[CharacterLook.lipLow] = lips;
            if (tone > 0) colors[CharacterLook.lip] = lips;
        }

        static void PaintStrands(Color32[] pixels, int width, int height, in CharacterProfile profile)
        {
            LookRegion region = CharacterLook.hairRegion;
            float scale = width / (float)CharacterLook.atlasWidth;
            int left = Mathf.RoundToInt(region.x * scale);
            int bottom = Mathf.RoundToInt(region.y * scale);
            int across = Mathf.RoundToInt(region.width * scale);
            int band = Mathf.RoundToInt(32 * scale);
            Color hair = profile.hair;
            Color streak = profile.ColorOf(Trait.StreakColor);
            const int splitHair = 40;
            const int half = 5;
            int pattern = profile[Trait.Streaks];
            if (pattern == half && profile[Trait.Hair] == splitHair) pattern = 0;
            for (int row = 0; row < band; row++)
            {
                float tip = Mathf.Clamp01(((row + 0.5f) / band * 32f - CharacterLook.margin) / (32f - CharacterLook.margin * 2f));
                for (int column = 0; column < across; column++)
                {
                    float around = ((column + 0.5f) / across * region.width - CharacterLook.margin) / (region.width - CharacterLook.margin * 2f) - 0.5f;
                    Color color = StrandColor(pattern, around, tip, hair, streak);
                    int start = left + column;
                    pixels[(bottom + row) * width + start] = CharacterLook.Shade(color, 0.66f);
                    pixels[(bottom + band + row) * width + start] = CharacterLook.Shade(color, 0.86f);
                    pixels[(bottom + band * 2 + row) * width + start] = color;
                    pixels[(bottom + band * 3 + row) * width + start] = CharacterLook.Tint(color, 0.09f);
                }
            }
            region = CharacterLook.beardRegion;
            bottom = Mathf.RoundToInt(region.y * scale);
            Color32 whisker = profile.beardColor;
            Color32 whiskerShade = CharacterLook.Shade(profile.beardColor, 0.76f);
            for (int row = 0; row < band; row++)
            {
                for (int column = 0; column < across; column++)
                {
                    pixels[(bottom + row) * width + left + column] = whiskerShade;
                    pixels[(bottom + band + row) * width + left + column] = whisker;
                }
            }
        }

        static Color StrandColor(int pattern, float around, float tip, Color hair, Color streak)
        {
            float amount;
            switch (pattern)
            {
                case 1:
                    amount = tip > 0.7f + 0.05f * Mathf.Sin(around * 70f) ? 1f : 0f;
                    break;
                case 2:
                    amount = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.95f, tip));
                    break;
                case 3:
                    amount = Mathf.Repeat(around * 13f + 0.2f, 1f) < 0.34f ? 1f : 0f;
                    break;
                case 4:
                    amount = Mathf.Abs(around + 0.075f) < 0.042f ? 1f : 0f;
                    break;
                case 5:
                    amount = around > 0f ? 1f : 0f;
                    break;
                case 6:
                    amount = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.42f, tip));
                    break;
                case 7:
                    amount = Mathf.Repeat(tip * 3.2f, 1f) > 0.52f ? 1f : 0f;
                    break;
                case 8:
                    amount = Mathf.Abs(Mathf.Abs(around) - 0.25f) < 0.075f ? 1f : 0f;
                    break;
                case 9:
                    return Color.HSVToRGB(Mathf.Repeat(around * 1.6f + tip * 0.3f, 1f), 0.72f, 0.96f);
                default:
                    return hair;
            }
            return Color.Lerp(hair, streak, amount);
        }

        static void PaintHead(in CharacterProfile profile)
        {
            Color skin = profile.skin;
            canvas.Flood(skin);
            canvas.Clip(chinLine, 2f);
            PaintMarks(profile, skin);
            PaintScalp(profile);
            PaintStubble(profile);
            PaintCheeks(profile, skin);
            PaintFreckles(profile, skin);
            PaintScars(profile, skin);
            PaintFace(profile, skin);
            PaintEyeMakeup(profile);
            canvas.ClearClip();
        }

        static void PaintTorso(in CharacterProfile profile, in CharacterWear wear)
        {
            Color skin = profile.skin;
            canvas.Flood(skin);
            if (CharacterGarments.ShowsChest(wear.shirt))
            {
                PaintBodyMarks(profile, 8009, 0.98f, 1.34f);
                PaintBuild(profile, skin);
                PaintTorsoHair(profile);
                PaintChestTattoo(profile);
                PaintBackTattoo(profile);
                PaintTop(profile);
            }
            if (wear.pants < 0 && wear.cosmeticPants == 0) PaintBriefs(profile, skin);
            canvas.ClearClip();
            if (wear.pants >= 0) canvas.Flood(wear.pantsTint, 0f, beltTop);
            PaintPantsCloth(wear);
            PaintShirtCloth(wear);
            CoverTorso(wear);
        }

        static void PaintArm(in CharacterProfile profile, in CharacterWear wear, bool right, float sleeve)
        {
            Color skin = profile.skin;
            canvas.Flood(skin);
            if (CharacterGarments.BareWrists(wear))
            {
                PaintBodyMarks(profile, right ? 8101 : 8207, 0.02f, 0.46f);
                PaintArmHair(profile);
                int design = profile[right ? Trait.TattooArmRight : Trait.TattooArmLeft];
                bool wraps = design == 2 || design == 3 || design == 7 || design == 9 || design == 11 || design == 12 || design == 13;
                canvas.slide = wraps ? 0f : right ? 0.034f : -0.034f;
                PaintArmTattoo(profile, right);
                canvas.slide = 0f;
            }
            if (wear.shirt >= 0) PaintSleeveCloth(wear, sleeve == viewSleeve);
            CoatArm(wear, sleeve == viewSleeve);
            CoverArm(wear, sleeve == viewSleeve);
        }

        static void PaintLeg(in CharacterProfile profile, in CharacterWear wear, bool right)
        {
            Color skin = profile.skin;
            canvas.Flood(skin);
            if (CharacterGarments.ShowsLegs(wear.pants))
            {
                PaintBodyMarks(profile, right ? 8301 : 8403, 0.14f, 0.6f);
                PaintLegHair(profile);
            }
            PaintSock(profile, right);
            if (wear.pants < 0 && wear.cosmeticPants == 0) PaintLegWear(profile, skin, right);
            canvas.ClearClip();
            PaintLegCloth(wear);
            CoverLeg(wear);
        }
    }
}
