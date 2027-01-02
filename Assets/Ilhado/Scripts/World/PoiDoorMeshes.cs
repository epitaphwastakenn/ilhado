using UnityEngine;

namespace Ilhado
{
    public static class PoiDoorMeshes
    {
        const float half = PoiDoors.thickness * 0.5f;
        const float core = 0.013f;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Build(MeshKit kit, PoiDoorLeaf leaf)
        {
            if (leaf.shelf) Shelf(kit, leaf.width, leaf.height);
            else if (leaf.metal) Steel(kit, leaf.width, leaf.height, leaf.swatch);
            else if (leaf.swatch == Swatch.WoodDark || leaf.swatch == Swatch.WoodLight) Planks(kit, leaf.width, leaf.height, leaf.swatch);
            else Panelled(kit, leaf.width, leaf.height, leaf.swatch);
        }

        static readonly Swatch[] spines = { Swatch.ClothRed, Swatch.ClothNavy, Swatch.ClothGreen, Swatch.ClothBrown, Swatch.CastleBannerDark, Swatch.PlasterOchre, Swatch.PineDark, Swatch.TimberRedDark };

        static void Shelf(MeshKit kit, float width, float height)
        {
            const float depth = 0.13f;
            const float board = 0.035f;
            const int rows = 6;
            float bottom = -height * 0.5f;
            var dice = new System.Random(41);
            kit.Box(Vector3.zero, V(width - 0.02f, height - 0.02f, core * 2f), Swatch.RootDark);
            for (int side = -1; side <= 1; side += 2) kit.Box(V(side * (width - board) * 0.5f, 0f, 0f), V(board, height, depth * 2f), Swatch.WoodDark);
            for (int i = 0; i <= rows; i++)
            {
                float thick = i == 0 ? 0.1f : board;
                float y = bottom + (height - board) * i / rows + (i == 0 ? thick : board) * 0.5f;
                kit.Box(V(0f, y, 0f), V(width - board * 2f, thick, depth * 2f - 0.006f), Swatch.WoodDark);
            }
            float room = (height - board) / rows - board;
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < rows; i++)
                {
                    float floor = bottom + (height - board) * i / rows + (i == 0 ? 0.1f : board);
                    float x = -width * 0.5f + board + 0.012f;
                    float space = i == 0 ? room - 0.065f : room;
                    while (true)
                    {
                        float wide = 0.028f + (float)dice.NextDouble() * 0.032f;
                        if (x + wide > width * 0.5f - board - 0.01f) break;
                        float tall = space * (0.66f + (float)dice.NextDouble() * 0.24f);
                        float deep = 0.085f + (float)dice.NextDouble() * 0.02f;
                        Swatch cover = spines[dice.Next(spines.Length)];
                        kit.Box(V(x + wide * 0.5f, floor + tall * 0.5f, side * (core + deep * 0.5f)), V(wide - 0.003f, tall, deep), cover);
                        if (dice.Next(3) != 0) kit.Box(V(x + wide * 0.5f, floor + tall * 0.78f, side * (core + deep + 0.0015f)), V(wide - 0.004f, 0.022f, 0.003f), Swatch.AgedGold);
                        x += wide;
                    }
                }
            }
        }

        static void Panelled(MeshKit kit, float width, float height, Swatch swatch)
        {
            Swatch dark = PoiTones.Dark(swatch);
            float stile = Mathf.Min(0.115f, width * 0.17f);
            float inner = width - stile * 2f;
            float bottom = -height * 0.5f;
            bool single = width < 0.72f;
            const float mullion = 0.085f;
            System.Span<Vector2> rails = stackalloc Vector2[] { new Vector2(0f, 0.095f), new Vector2(0.4f, 0.46f), new Vector2(0.765f, 0.81f), new Vector2(0.945f, 1f) };
            kit.Box(Vector3.zero, V(width - 0.02f, height - 0.02f, core * 2f), dark);
            for (int side = -1; side <= 1; side += 2) kit.Box(V(side * (width - stile) * 0.5f, 0f, 0f), V(stile, height, half * 2f), swatch);
            for (int i = 0; i < rails.Length; i++) kit.Box(V(0f, bottom + (rails[i].x + rails[i].y) * 0.5f * height, 0f), V(inner, (rails[i].y - rails[i].x) * height, half * 2f), swatch);
            for (int i = 0; i < rails.Length - 1; i++)
            {
                float low = bottom + rails[i].y * height;
                float tall = (rails[i + 1].x - rails[i].y) * height;
                if (!single) kit.Box(V(0f, low + tall * 0.5f, 0f), V(mullion, tall, half * 2f), swatch);
                int columns = single ? 1 : 2;
                float wide = single ? inner : (inner - mullion) * 0.5f;
                for (int k = 0; k < columns; k++)
                {
                    float x = single ? 0f : (k * 2 - 1) * (wide + mullion) * 0.5f;
                    for (int side = -1; side <= 1; side += 2) Raised(kit, V(x, low + tall * 0.5f, 0f), wide - 0.024f, tall - 0.024f, side, swatch);
                }
            }
            Hinges(kit, width, height, Swatch.Brass);
            for (int side = -1; side <= 1; side += 2) Lever(kit, width, height, side, Swatch.Brass, Swatch.Gold);
        }

        static void Raised(MeshKit kit, Vector3 center, float width, float height, int side, Swatch swatch)
        {
            const float slope = 0.034f;
            float x = width * 0.5f;
            float y = height * 0.5f;
            float low = side * (core + 0.0005f);
            float high = side * (half - 0.004f);
            Vector3 a = center + V(-x, -y, low);
            Vector3 b = center + V(x, -y, low);
            Vector3 c = center + V(x, y, low);
            Vector3 d = center + V(-x, y, low);
            Vector3 e = center + V(-x + slope, -y + slope, high);
            Vector3 f = center + V(x - slope, -y + slope, high);
            Vector3 g = center + V(x - slope, y - slope, high);
            Vector3 h = center + V(-x + slope, y - slope, high);
            kit.QuadFacing(a, b, f, e, V(0f, -1f, side), PoiTones.Dark(swatch));
            kit.QuadFacing(d, c, g, h, V(0f, 1f, side), PoiTones.Light(swatch));
            kit.QuadFacing(a, d, h, e, V(-1f, 0f, side), swatch);
            kit.QuadFacing(b, c, g, f, V(1f, 0f, side), swatch);
            kit.QuadFacing(e, f, g, h, V(0f, 0f, side), swatch);
        }

        static void Planks(MeshKit kit, float width, float height, Swatch swatch)
        {
            Swatch dark = PoiTones.Dark(swatch);
            Swatch light = PoiTones.Light(swatch);
            const float face = 0.018f;
            int boards = Mathf.Max(3, Mathf.RoundToInt(width / 0.17f));
            float board = width / boards;
            kit.Box(Vector3.zero, V(width - 0.02f, height - 0.02f, 0.02f), dark);
            for (int i = 0; i < boards; i++) kit.Box(V((i + 0.5f - boards * 0.5f) * board, 0f, 0f), V(board - 0.009f, height, (face - (i & 1) * 0.0025f) * 2f), i % 3 == 1 ? light : i % 4 == 2 ? dark : swatch);
            for (int k = -1; k <= 1; k += 2)
            {
                float y = k * height * 0.33f;
                kit.Box(V(-width * 0.13f, y, face + 0.005f), V(width * 0.72f, 0.055f, 0.01f), Swatch.MetalDark);
                kit.Box(V(width * 0.24f, y, face + 0.005f), Quaternion.Euler(0f, 0f, 45f), V(0.075f, 0.075f, 0.01f), Swatch.MetalDark);
                for (int i = 0; i < 4; i++) kit.Box(V(-width * 0.42f + i * width * 0.19f, y, face + 0.013f), V(0.022f, 0.022f, 0.008f), Swatch.MetalLight);
                kit.Box(V(0f, y, -face - 0.009f), V(width - 0.05f, 0.13f, 0.018f), light);
                for (int i = 0; i < boards; i++) kit.Box(V((i + 0.5f - boards * 0.5f) * board, y, -face - 0.0205f), V(0.018f, 0.018f, 0.006f), Swatch.MetalDark);
            }
            float lean = Mathf.Atan2(height * 0.66f - 0.13f, width - 0.16f) * Mathf.Rad2Deg;
            float reach = Mathf.Sqrt((height * 0.66f - 0.13f) * (height * 0.66f - 0.13f) + (width - 0.16f) * (width - 0.16f)) - 0.07f;
            kit.Box(V(0f, 0f, -face - 0.0075f), Quaternion.Euler(0f, 0f, lean), V(reach, 0.1f, 0.015f), swatch);
            Hinges(kit, width, height, Swatch.MetalDark);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = width * 0.41f;
                float y = -height * 0.02f;
                kit.Box(V(x, y, side * (face + 0.004f)), V(0.055f, 0.27f, 0.008f), Swatch.MetalDark);
                for (int k = -1; k <= 1; k += 2) kit.Box(V(x, y + k * 0.09f, side * (face + 0.024f)), V(0.022f, 0.024f, 0.034f), Swatch.MetalPlateDark);
                kit.Box(V(x, y, side * (face + 0.044f)), V(0.026f, 0.216f, 0.016f), Swatch.MetalPlateDark);
            }
        }

        static void Steel(MeshKit kit, float width, float height, Swatch swatch)
        {
            Swatch light = PoiTones.Light(swatch);
            const float face = 0.019f;
            const float rim = 0.075f;
            const float pane = 0.24f;
            const float frame = 0.05f;
            bool narrow = width < 0.72f;
            float glass = Mathf.Min(0.34f, width - 0.34f);
            float top = height * 0.27f;
            float vent = width - 0.34f;
            float coreWidth = width - 0.01f;
            float coreHeight = height - 0.01f;
            float low = top - pane * 0.5f;
            float high = top + pane * 0.5f;
            float below = low + coreHeight * 0.5f;
            float above = coreHeight * 0.5f - high;
            float flank = (coreWidth - glass) * 0.5f;
            kit.Box(V(0f, low - below * 0.5f, 0f), V(coreWidth, below, face * 2f), swatch);
            kit.Box(V(0f, high + above * 0.5f, 0f), V(coreWidth, above, face * 2f), swatch);
            for (int k = -1; k <= 1; k += 2) kit.Box(V(k * (glass + flank) * 0.5f, top, 0f), V(flank, pane, face * 2f), swatch);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(V(side * (width - rim) * 0.5f, 0f, 0f), V(rim, height, half * 2f), light);
                kit.Box(V(0f, side * (height - rim) * 0.5f, 0f), V(width - rim * 2f, rim, half * 2f), light);
            }
            for (int k = -1; k <= 1; k += 2) kit.Box(V(k * glass * 0.18f, top, 0f), V(0.014f, pane, 0.012f), Swatch.MetalLight);
            kit.Box(V(0f, top, 0f), V(glass, 0.012f, 0.012f), Swatch.MetalLight);
            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * face;
                for (int k = -1; k <= 1; k += 2)
                {
                    kit.Box(V(0f, top + k * (pane + frame) * 0.5f, z), V(glass + frame * 2f, frame, 0.028f), Swatch.MetalDark);
                    kit.Box(V(k * (glass + frame) * 0.5f, top, z), V(frame, pane, 0.028f), Swatch.MetalDark);
                }
                kit.Box(V(0f, -height * 0.31f, z), V(vent + 0.06f, 0.3f, 0.012f), Swatch.Black);
                for (int k = 0; k < 5; k++) kit.Box(V(0f, -height * 0.31f - 0.112f + k * 0.056f, z + side * 0.0085f), Quaternion.Euler(side * 32f, 0f, 0f), V(vent + 0.05f, 0.05f, 0.008f), Swatch.MetalLight);
                for (int k = -1; k <= 1; k += 2)
                {
                    for (int i = -2; i <= 2; i++) kit.Box(V(k * (width - rim) * 0.5f, i * (height - 0.16f) * 0.25f, side * (half + 0.004f)), V(0.024f, 0.024f, 0.008f), Swatch.MetalDark);
                }
                float bar = -height * 0.03f;
                float span = narrow ? width - 0.2f : width - 0.24f;
                kit.Box(V(0f, bar, side * (half + 0.03f)), V(span, 0.055f, 0.024f), Swatch.MetalPlate);
                for (int k = -1; k <= 1; k += 2) kit.Box(V(k * (span * 0.5f - 0.02f), bar, side * (half + 0.018f)), V(0.07f, 0.1f, 0.052f), Swatch.ClothYellow);
            }
            Hinges(kit, width, height, Swatch.MetalDark);
        }

        static void Hinges(MeshKit kit, float width, float height, Swatch swatch)
        {
            for (int k = -1; k <= 1; k++) kit.Box(V(-width * 0.5f + 0.013f, k * height * 0.38f, 0f), V(0.03f, 0.1f, half * 2f + 0.01f), swatch);
        }

        static void Lever(
            MeshKit kit,
            float width,
            float height,
            int side,
            Swatch plate,
            Swatch grip)
        {
            float x = width * 0.41f;
            float y = -height * 0.02f;
            kit.Box(V(x, y, side * (half + 0.004f)), V(0.056f, 0.2f, 0.008f), plate);
            kit.Box(V(x, y + 0.035f, side * (half + 0.024f)), V(0.024f, 0.024f, 0.036f), grip);
            kit.Box(V(x - 0.045f, y + 0.035f, side * (half + 0.045f)), V(0.13f, 0.024f, 0.018f), grip);
            kit.Box(V(x, y - 0.045f, side * (half + 0.009f)), V(0.014f, 0.03f, 0.003f), Swatch.Black);
        }
    }
}
