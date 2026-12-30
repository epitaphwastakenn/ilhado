using UnityEngine;

namespace Ilhado
{
    public struct LookRegion
    {
        public int x;
        public int y;
        public int width;
        public int height;
        public float low;
        public float high;
        public float girth;
        public float focus;
        public float share;

        public LookRegion(
            int x,
            int y,
            int width,
            int height,
            float low,
            float high,
            float girth
        )
        {
            focus = 0f;
            share = 0f;
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
            this.low = low;
            this.high = high;
            this.girth = girth;
        }

        public LookRegion Focused(float around, float width)
        {
            LookRegion copy = this;
            copy.focus = around;
            copy.share = width;
            return copy;
        }

        public float Across(float around)
        {
            if (focus <= 0f) return 0.5f + around;
            float distance = Mathf.Abs(around);
            float spread = distance <= focus ? distance / focus * share : share + (distance - focus) / (0.5f - focus) * (0.5f - share);
            return around < 0f ? 0.5f - spread : 0.5f + spread;
        }
    }

    public static partial class CharacterLook
    {
        public const int size = 16;
        public const int slotCount = size * size;
        public const int atlasWidth = 1024;
        public const int atlasHeight = 768;
        public const int paletteX = 896;
        public const int paletteY = 384;
        public const int paletteSize = 128;
        public const int margin = 4;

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
        public const int irisLeft = 34;
        public const int irisRim = 35;
        public const int irisRimLeft = 36;
        public const int browShade = 37;
        public const int jewel = 38;
        public const int jewelShade = 39;
        public const int lipLow = 40;
        public const int fabric = 41;
        public const int fabricTrim = 42;
        public const int fabricShade = 43;
        public const int sock = 44;
        public const int sockTrim = 45;
        public const int skinDeep = 46;
        public const int skinLight = 47;
        public const int eyelid = 48;
        public const int eyelidEdge = 49;
        public const int lash = 50;
        public const int mouthLine = 51;
        public const int hairDeep = 52;
        public const int noseSkin = 53;
        public const int nail = 54;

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

        public const int firstExtra = 160;
        public const int eyeShade = 160;
        public const int ruby = 161;
        public const int emerald = 162;
        public const int pearl = 163;
        public const int clownNose = 164;
        public const int gauze = 165;
        public const int gauzeShade = 166;
        public const int pencil = 167;
        public const int pencilWood = 168;
        public const int petal = 169;
        public const int petalShade = 170;
        public const int leaf = 171;
        public const int beadA = 172;
        public const int beadB = 173;
        public const int beadC = 174;
        public const int beadD = 175;
        public const int watchFace = 176;
        public const int watchCase = 177;
        public const int feather = 178;
        public const int featherTip = 179;
        public const int shell = 180;
        public const int shellShade = 181;
        public const int coral = 182;
        public const int grassStalk = 183;
        public const int cord = 184;
        public const int plastic = 185;
        public const int plasticShade = 186;
        public const int heart = 187;
        public const int starEye = 188;
        public const int terry = 189;
        public const int terryShade = 190;
        public const int gumDark = 191;
        public const int strapWeb = 192;
        public const int visor = 193;
        public const int visorShine = 194;
        public const int visorEdge = 195;
        public const int crackOne = 196;
        public const int crackTwo = 197;
        public const int crackThree = 198;
        public const int filterBand = 199;

        public const int firstGear = 200;

        public const int mapped = 1000;
        public const int headSkin = 1000;
        public const int torsoSkin = 1001;
        public const int armRightSkin = 1002;
        public const int armLeftSkin = 1003;
        public const int legRightSkin = 1004;
        public const int legLeftSkin = 1005;
        public const int strandDeep = 1006;
        public const int strandShade = 1007;
        public const int strand = 1008;
        public const int strandLight = 1009;
        public const int whiskerShade = 1010;
        public const int whisker = 1011;
        public const int viewArmRight = 1012;
        public const int viewArmLeft = 1013;
        public const int ghost = -1;

        public const int headGroup = 0;
        public const int torsoGroup = 1;
        public const int armRightGroup = 2;
        public const int armLeftGroup = 3;
        public const int legRightGroup = 4;
        public const int legLeftGroup = 5;
        public const int hairGroup = 6;
        public const int beardGroup = 7;
        public const int viewRightGroup = 8;
        public const int viewLeftGroup = 9;

        public static readonly Vector3 viewElbow = new Vector3(0.16f, -0.26f, -1f);
        public static readonly Vector3 viewWrist = new Vector3(0.006f, -0.008f, -0.036f);

        public static readonly LookRegion headRegion = new LookRegion(0, 0, 512, 384, 1.36f, 1.86f, 1.6f).Focused(0.1588f, 0.375f);
        public static readonly LookRegion torsoRegion = new LookRegion(512, 0, 512, 384, 0.7f, 1.4f, 1.3f);
        public static readonly LookRegion armRightRegion = new LookRegion(0, 384, 224, 384, -0.17f, 0.55f, 0.44f);
        public static readonly LookRegion armLeftRegion = new LookRegion(224, 384, 224, 384, -0.17f, 0.55f, 0.44f);
        public static readonly LookRegion legRightRegion = new LookRegion(448, 384, 224, 384, -0.2f, 0.76f, 0.62f);
        public static readonly LookRegion legLeftRegion = new LookRegion(672, 384, 224, 384, -0.2f, 0.76f, 0.62f);
        public static readonly LookRegion hairRegion = new LookRegion(896, 512, 128, 128, 0f, 1f, 1f);
        public static readonly LookRegion beardRegion = new LookRegion(896, 640, 128, 64, 0f, 1f, 1f);
        public static readonly LookRegion viewRightRegion = new LookRegion(0, 0, 448, 768, -0.17f, 0.9f, 0.44f);
        public static readonly LookRegion viewLeftRegion = new LookRegion(448, 0, 448, 768, -0.17f, 0.9f, 0.44f);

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

        static readonly Swatch[] gearSwatches =
        {
            Swatch.HullRed,
            Swatch.Velvet,
            Swatch.Soot,
            Swatch.BrassDark,
            Swatch.Brass,
            Swatch.Coin,
            Swatch.WoodDark,
            Swatch.WolfGray,
            Swatch.WolfDark,
            Swatch.WormSkin,
            Swatch.LogLight,
            Swatch.Rope,
            Swatch.TimberRed,
            Swatch.TimberRedDark,
            Swatch.BlossomYellow,
            Swatch.BlossomYellowDark,
            Swatch.Stained,
            Swatch.Fire,
            Swatch.Flash,
            Swatch.ClothWhite,
            Swatch.ClothBlack,
            Swatch.ClothBrown,
            Swatch.ClothYellow,
            Swatch.Denim,
            Swatch.Canvas,
            Swatch.RootDark,
            Swatch.Sandstone,
            Swatch.SandstoneDark,
            Swatch.RedRock,
            Swatch.RedRockDark,
            Swatch.Hay,
            Swatch.HayDark,
            Swatch.PlasterCream,
            Swatch.Crystal,
            Swatch.SlateDark,
            Swatch.BasaltDark
        };

        static readonly Color32[] extraColors =
        {
            new Color32(214, 216, 222, 255),
            new Color32(214, 34, 52, 255),
            new Color32(38, 168, 96, 255),
            new Color32(246, 238, 228, 255),
            new Color32(230, 42, 40, 255),
            new Color32(238, 230, 212, 255),
            new Color32(206, 192, 166, 255),
            new Color32(248, 196, 44, 255),
            new Color32(226, 184, 132, 255),
            new Color32(246, 112, 160, 255),
            new Color32(208, 62, 118, 255),
            new Color32(74, 146, 62, 255),
            new Color32(232, 70, 62, 255),
            new Color32(250, 206, 66, 255),
            new Color32(70, 162, 224, 255),
            new Color32(94, 186, 98, 255),
            new Color32(232, 240, 236, 255),
            new Color32(54, 58, 68, 255),
            new Color32(240, 244, 248, 255),
            new Color32(62, 150, 190, 255),
            new Color32(244, 222, 200, 255),
            new Color32(222, 160, 140, 255),
            new Color32(250, 128, 104, 255),
            new Color32(176, 190, 84, 255),
            new Color32(110, 78, 52, 255),
            new Color32(240, 92, 40, 255),
            new Color32(188, 58, 24, 255),
            new Color32(232, 48, 92, 255),
            new Color32(255, 226, 92, 255),
            new Color32(232, 236, 242, 255),
            new Color32(196, 204, 218, 255),
            new Color32(150, 52, 70, 255),
            new Color32(74, 76, 86, 255),
            new Color32(58, 84, 88, 255),
            new Color32(128, 166, 164, 255),
            new Color32(34, 48, 54, 255),
            new Color32(58, 84, 88, 255),
            new Color32(58, 84, 88, 255),
            new Color32(58, 84, 88, 255),
            new Color32(232, 158, 46, 255)
        };

        public static Vector2 Uv(int slot)
        {
            int clamped = Mathf.Clamp(slot, 0, slotCount - 1);
            const float cell = paletteSize / (float)size;
            return new Vector2((paletteX + (clamped % size + 0.5f) * cell) / atlasWidth, (paletteY + (clamped / size + 0.5f) * cell) / atlasHeight);
        }

        public static int GroupOf(int slot)
        {
            if (slot < strandDeep) return slot - mapped;
            if (slot <= strandLight) return hairGroup;
            if (slot <= whisker) return beardGroup;
            return slot == viewArmRight ? viewRightGroup : viewLeftGroup;
        }

        public static LookRegion RegionOf(int group)
        {
            switch (group)
            {
                case headGroup: return headRegion;
                case torsoGroup: return torsoRegion;
                case armRightGroup: return armRightRegion;
                case armLeftGroup: return armLeftRegion;
                case legRightGroup: return legRightRegion;
                case legLeftGroup: return legLeftRegion;
                case hairGroup: return hairRegion;
                case beardGroup: return beardRegion;
                case viewRightGroup: return viewRightRegion;
                default: return viewLeftRegion;
            }
        }

        public static Vector2 MappedUv(int slot, Vector2 coord)
        {
            LookRegion region = RegionOf(GroupOf(slot));
            if (slot >= strandDeep && slot <= whisker)
            {
                int band = slot <= strandLight ? slot - strandDeep : slot - whiskerShade;
                region.y += band * 32;
                region.height = 32;
            }
            float u = Mathf.Clamp(region.Across(coord.x), -0.02f, 1.02f);
            float v = Mathf.Clamp01((coord.y - region.low) / (region.high - region.low));
            return new Vector2((region.x + margin + u * (region.width - margin * 2)) / atlasWidth, (region.y + margin + v * (region.height - margin * 2)) / atlasHeight);
        }

        public static void FillFixed(Color32[] colors)
        {
            for (int i = 0; i < fixedSwatches.Length && firstFixed + i < colors.Length; i++) colors[firstFixed + i] = Palette.ColorOf(fixedSwatches[i]);
            for (int i = 0; i < extraColors.Length && firstExtra + i < colors.Length; i++) colors[firstExtra + i] = extraColors[i];
            for (int i = 0; i < gearSwatches.Length && firstGear + i < colors.Length; i++) colors[firstGear + i] = Palette.ColorOf(gearSwatches[i]);
            for (int i = 0; i < clothColors.Length && i < clothLimit; i++) colors[firstCloth + i] = clothColors[i];
            for (int i = 0; i < headgearColors.Length && i < headgearLimit; i++) colors[firstHeadgear + i] = headgearColors[i];
            for (int i = 0; i < castColors.Length; i++) colors[firstCast + i] = castColors[i];
            for (int i = 0; i < outfitColors.Length && i < outfitLimit; i++) colors[firstOutfit + i] = outfitColors[i];
            for (int i = 0; i < specialHairColors.Length && i < specialHairLimit; i++) colors[firstSpecialHair + i] = specialHairColors[i];
            for (int i = 0; i < armorSlots.Length; i++) colors[armorSlots[i]] = armorColors[i];
        }

        public static int SlotOf(Swatch swatch)
        {
            int index = System.Array.IndexOf(fixedSwatches, swatch);
            if (index >= 0) return firstFixed + index;
            index = System.Array.IndexOf(gearSwatches, swatch);
            return index >= 0 ? firstGear + index : -1;
        }

        public static void PaintPalette(Color32[] pixels, int width, int height, Color32[] slots)
        {
            int left = paletteX * width / atlasWidth;
            int bottom = paletteY * height / atlasHeight;
            int cell = paletteSize * width / atlasWidth / size;
            for (int slot = 0; slot < slotCount; slot++)
            {
                int x = left + slot % size * cell;
                int y = bottom + slot / size * cell;
                Color32 color = slots[slot];
                for (int row = y; row < y + cell; row++)
                {
                    int start = row * width + x;
                    for (int i = start; i < start + cell; i++) pixels[i] = color;
                }
            }
        }

        public static Color32 Shade(Color color, float amount)
        {
            return new Color(color.r * amount, color.g * amount, color.b * amount, 1f);
        }

        public static Color32 Tint(Color color, float amount)
        {
            return new Color(Mathf.Lerp(color.r, 1f, amount), Mathf.Lerp(color.g, 1f, amount), Mathf.Lerp(color.b, 1f, amount), 1f);
        }
    }
}
