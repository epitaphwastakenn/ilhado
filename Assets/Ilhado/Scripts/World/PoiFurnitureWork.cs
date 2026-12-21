using UnityEngine;

namespace Ilhado
{
    public static partial class PoiFurniture
    {
        public static void PalletRack(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            const float depth = 1.0f;
            const float height = 2.6f;
            using (b.Group("Porta-palete", PartRole.Furniture))
            {
                using (f.Piece(Swatch.ClothBlue))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        float x = sx * (length * 0.5f - 0.05f);
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            float z = sz * (depth * 0.5f - 0.05f);
                            f.Block(V(x, height * 0.5f, z), V(0.08f, height, 0.08f), 0.012f, Swatch.ClothBlue);
                            f.Block(V(x, 0.0175f, z), V(0.14f, 0.035f, 0.14f), 0.008f, Swatch.MetalDark);
                            for (int k = 0; k < 9; k++) f.Card(V(x, 0.3f + k * 0.26f, z + 0.0445f), 0.022f, 0.06f, Swatch.ClothNavy);
                        }
                        for (int k = 0; k < 4; k++)
                        {
                            float low = 0.14f + k * 0.6f;
                            f.Leg(V(x, low, (k & 1) == 0 ? -0.42f : 0.42f), V(x, low + 0.54f, (k & 1) == 0 ? 0.42f : -0.42f), new Vector2(0.03f, 0.03f), new Vector2(0.03f, 0.03f), Swatch.RoofBlue, PoiShapes.capNone);
                        }
                    }
                }
                for (int level = 0; level < 3; level++)
                {
                    float y = 0.12f + level * 0.98f;
                    using (f.Piece(Swatch.ClothOrange))
                    {
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            f.Block(V(0f, y, sz * (depth * 0.5f - 0.05f)), V(length - 0.16f, 0.1f, 0.055f), 0.01f, Swatch.ClothOrange);
                            for (int sx = -1; sx <= 1; sx += 2)
                            {
                                f.Block(V(sx * (length * 0.5f - 0.05f), y, sz * (depth * 0.5f - 0.05f)), V(0.1f, 0.16f, 0.1f), 0.012f, Swatch.BruteDark);
                                if (sz > 0) f.Bolt(V(sx * (length * 0.5f - 0.05f), y + 0.03f, sz * depth * 0.5f), PoiShapes.toFront, 0.014f, 0.012f, Swatch.MetalPlate);
                            }
                        }
                        if (level == 1) f.Card(V(0f, y, depth * 0.5f - 0.018f), 0.3f, 0.055f, Swatch.ClothYellow);
                    }
                    Pallet(b, f, V(0f, y + 0.05f, 0f), length - 0.3f, level);
                }
                f.Solid(V(0f, height * 0.5f, 0f), V(length, height, depth));
            }
        }

        static void Pallet(PoiBuild b, ItemFrame f, Vector3 bottom, float length, int salt)
        {
            using (f.Piece(Swatch.PlankLight))
            {
                int slats = Mathf.Max(5, Mathf.RoundToInt(length / 0.17f));
                float slat = length / slats;
                for (int i = 0; i < slats; i++) f.Box(bottom + V(-length * 0.5f + (i + 0.5f) * slat, 0.108f, 0f), V(slat - 0.022f, 0.024f, 0.86f), (i * 5 + salt) % 3 == 0 ? Swatch.PlankDark : Swatch.PlankLight);
                for (int k = -1; k <= 1; k++)
                {
                    f.Box(bottom + V(0f, 0.084f, k * 0.38f), V(length, 0.024f, 0.09f), Swatch.LogLight);
                    f.Box(bottom + V(0f, 0.017f, k * 0.38f), V(length, 0.034f, 0.09f), Swatch.PlankDark);
                    int blocks = Mathf.Max(3, Mathf.RoundToInt(length / 0.8f) + 1);
                    for (int i = 0; i < blocks; i++) f.Box(bottom + V(-length * 0.5f + 0.05f + i * (length - 0.1f) / (blocks - 1), 0.053f, k * 0.38f), V(0.1f, 0.04f, 0.086f), Swatch.PlankDark);
                }
            }
            int seed = PoiGoods.Seed(b, f.At(bottom)) + salt * 97;
            int stacks = Mathf.Max(1, Mathf.RoundToInt(length / 0.6f));
            float spacing = length / stacks;
            using (b.Role(PartRole.Decor))
            {
                for (int i = 0; i < stacks; i++)
                {
                    if (b.Chance(0.2f)) continue;
                    float h = b.Range(0.3f, 0.7f);
                    Swatch paper = b.Pick(Swatch.Canvas, Swatch.PlankLight, Swatch.ClothKhaki);
                    Load(f, bottom + V(-length * 0.5f + (i + 0.5f) * spacing, 0.12f, 0f), spacing - 0.05f, h, paper == Swatch.Canvas ? Swatch.AdobeLight : paper, seed + i * 41);
                }
            }
        }

        static void Load(ItemFrame f, Vector3 foot, float width, float height, Swatch paper, int seed)
        {
            float kind = PoiGoods.Pick(seed, 1);
            if (kind < 0.16f && height < 0.55f)
            {
                using (f.Fine())
                {
                    int bags = height > 0.42f ? 3 : 2;
                    for (int i = 0; i < bags; i++) f.Cushion(foot + V((i & 1) * 0.02f - 0.01f, 0.07f + i * 0.125f, 0f), PoiShapes.Yaw(i * 3f - 3f), V(width * 0.98f, 0.15f, 0.7f), 0.068f, Swatch.Canvas, Swatch.Paper, Swatch.Rope);
                    f.Card(foot + V(0f, 0.07f + (bags - 1) * 0.125f, 0.3505f), width * 0.5f, 0.06f, PoiGoods.Choose(seed, 2, Swatch.ClothBlue, Swatch.ClothRed, Swatch.PaintGreen));
                }
                return;
            }
            if (kind < 0.3f)
            {
                float size = Mathf.Min(width, Mathf.Min(height, 0.52f));
                PoiProps.WoodCrate(f.b, f.At(foot + V(0f, size * 0.5f, 0.06f)), f.rotation, size, Swatch.PlankLight);
                return;
            }
            int layers = height > 0.46f ? 2 : 1;
            float layer = height / layers;
            for (int i = 0; i < layers; i++)
            {
                bool split = PoiGoods.Pick(seed, 4 + i) < 0.4f;
                if (!split)
                {
                    f.Cardboard(foot + V(0f, i * layer, 0f), V(width * (1f - i * 0.08f), layer - 0.006f, 0.72f - i * 0.05f), (PoiGoods.Pick(seed, 8 + i) - 0.5f) * 5f, paper);
                    continue;
                }
                for (int side = -1; side <= 1; side += 2) f.Cardboard(foot + V(side * width * 0.25f, i * layer, 0.02f), V(width * 0.48f, layer - 0.006f - (side > 0 ? 0.03f : 0f), 0.68f), 0f, side > 0 ? paper : PoiTones.Light(paper));
            }
        }

        public static void PalletStack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Palete", PartRole.Furniture))
            {
                Pallet(b, f, Vector3.zero, 1.2f, 5);
                f.Solid(V(0f, 0.45f, 0f), V(1.2f, 0.9f, 0.9f));
            }
        }

        public static void Workbench(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch dark = Swatch.WoodDark;
            using (b.Group("Bancada", PartRole.Furniture))
            {
                using (f.Piece(Swatch.WoodLight))
                {
                    for (int i = 0; i < 4; i++) f.Block(V((i & 1) * 0.012f - 0.006f, 0.86f, -0.2625f + i * 0.175f), V(length - 0.012f, 0.08f, 0.172f), 0.01f, (i & 1) == 0 ? Swatch.WoodLight : Swatch.PlankLight);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        float x = sx * (length * 0.5f - 0.1f);
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            f.Stand(V(x, 0f, sz * 0.27f), V(0.1f, 0.82f, 0.1f), 0.012f, dark);
                            f.Bolt(V(x, 0.74f, sz * 0.27f + 0.05f), PoiShapes.toFront, 0.014f, 0.01f, Swatch.MetalPlate);
                        }
                        f.Box(V(x, 0.74f, 0f), V(0.05f, 0.12f, 0.46f), dark);
                        f.Box(V(x, 0.2f, 0f), V(0.05f, 0.08f, 0.46f), dark);
                        f.Leg(V(x - sx * 0.04f, 0.46f, -0.3f), V(x - sx * 0.32f, 0.78f, -0.3f), 0.05f, 0.05f, dark);
                    }
                    f.Box(V(0f, 0.74f, 0.29f), V(length - 0.28f, 0.12f, 0.03f), Swatch.PlankDark);
                    f.Panel(V(-0.12f, 0.745f, 0.31f), V(0.44f, 0.1f, 0.03f), 0.014f, 0.005f, Swatch.WoodLight, Swatch.PlankLight);
                    f.Handle(V(-0.12f, 0.745f, 0.32f), 0.14f, false, 0.026f, 0.009f, Swatch.MetalDark);
                    for (int i = 0; i < 3; i++) f.Block(V(0f, 0.245f, -0.18f + i * 0.18f), V(length - 0.16f, 0.03f, 0.172f), 0.006f, (i & 1) == 0 ? Swatch.PlankDark : Swatch.WoodLight);
                }
                Vise(f, V(length * 0.5f - 0.2f, 0.9f, 0.28f));
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        f.Item("martelo", V(-0.1f, 0.9f, 0.1f), 68f, 1f, PoiGoods.hideUnder);
                        f.Block(V(0.05f, 0.915f, -0.16f), PoiShapes.Yaw(9f), V(0.5f, 0.03f, 0.13f), 0.005f, Swatch.LogEnd);
                        HandSaw(f, V(0.05f, 0.938f, -0.15f), 186f);
                        f.Toolbox(V(-0.36f, 0.26f, 0.05f), 0.4f, 0.27f, PoiGoods.Choose(seed, 1, Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen));
                        for (int i = 0; i < 3; i++) f.PaintCan(V(0.12f + i * 0.17f, 0.26f, 0.02f + (i & 1) * 0.08f), 0.074f, 0.17f, PoiGoods.Choose(seed, 4 + i, Swatch.ClothRed, Swatch.White, Swatch.ClothBlue, Swatch.ClothYellow));
                        for (int i = 0; i < 6; i++) f.Box(V(0.12f + PoiGoods.Pick(seed, 20 + i) * 0.16f, 0.903f, 0.08f + PoiGoods.Pick(seed, 30 + i) * 0.2f), PoiShapes.Yaw(PoiGoods.Pick(seed, 40 + i) * 180f), V(0.05f, 0.006f, 0.008f), Swatch.MetalPlate);
                    }
                }
                f.Solid(V(0f, 0.45f, 0f), V(length, 0.9f, 0.7f));
                f.LootTop(V(-length * 0.5f + 0.27f, 0.9f, 0f), 0.2f, 0.28f);
                f.LootTop(V(length * 0.5f - 0.36f, 0.9f, -0.02f), 0.13f, 0.22f);
            }
        }

        static void Vise(ItemFrame f, Vector3 foot)
        {
            const Swatch paint = Swatch.ClothBlue;
            using (f.Sub(foot).Piece(paint))
            {
                f.Drum(foot, 0.07f, 0.026f, 8, 0.008f, Swatch.MetalDark);
                f.Block(foot + V(0f, 0.045f, 0f), V(0.08f, 0.05f, 0.15f), 0.012f, paint);
                f.Block(foot + V(0f, 0.095f, -0.02f), V(0.15f, 0.07f, 0.045f), 0.01f, paint);
                f.Block(foot + V(0f, 0.095f, 0.065f), V(0.15f, 0.07f, 0.04f), 0.01f, paint);
                f.Box(foot + V(0f, 0.115f, 0.006f), V(0.13f, 0.04f, 0.012f), Swatch.MetalPlate);
                f.Box(foot + V(0f, 0.115f, 0.042f), V(0.13f, 0.04f, 0.012f), Swatch.MetalPlate);
                f.Pipe(0.014f, 6, Swatch.MetalPlate, true, stackalloc Vector3[] { foot + V(0f, 0.07f, 0.03f), foot + V(0f, 0.07f, 0.115f) });
                f.Pipe(0.006f, 5, Swatch.MetalLight, true, stackalloc Vector3[] { foot + V(-0.06f, 0.05f, 0.108f), foot + V(0.06f, 0.09f, 0.108f) });
            }
        }

        static void HandSaw(ItemFrame f, Vector3 foot, float yaw)
        {
            ItemFrame g = f.Sub(foot, PoiShapes.Yaw(yaw) * PoiShapes.toBack);
            using (g.Piece(Swatch.MetalPlate))
            {
                g.Shape(V(0.05f, 0f, 0f), Quaternion.identity, 0.006f, 0f, Swatch.MetalPlate, stackalloc Vector2[] { new Vector2(-0.24f, -0.02f), new Vector2(0.14f, -0.055f), new Vector2(0.14f, 0.05f), new Vector2(-0.24f, 0.022f) });
                g.Shape(V(0.21f, 0f, 0.002f), Quaternion.identity, 0.022f, 0.005f, Swatch.WoodDark, stackalloc Vector2[] { new Vector2(-0.04f, -0.055f), new Vector2(0.05f, -0.07f), new Vector2(0.065f, -0.04f), new Vector2(0.03f, 0f), new Vector2(0.06f, 0.05f), new Vector2(0.035f, 0.07f), new Vector2(-0.04f, 0.05f) });
            }
        }

        public static void ToolRack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            float m = PoiGoods.Pick(seed, 1) < 0.5f ? 1f : -1f;
            using (b.Group("Ferramentas", PartRole.Furniture))
            {
                using (f.Piece(Swatch.PlankLight))
                {
                    for (int i = 0; i < 5; i++) f.Block(V(0f, 0.84f + i * 0.18f, -0.0655f), V(1.12f - (i & 1) * 0.02f, 0.174f, 0.022f), 0.005f, (i & 1) == 0 ? Swatch.PlankLight : Swatch.LogLight);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * 0.565f, 1.2f, -0.057f), V(0.07f, 0.94f, 0.046f), 0.01f, Swatch.WoodDark);
                        f.Block(V(0f, 1.2f + side * 0.445f, -0.057f), V(1.06f, 0.06f, 0.046f), 0.01f, Swatch.WoodDark);
                        for (int k = -1; k <= 1; k++) f.Bolt(V(side * 0.565f, 1.2f + k * 0.4f, -0.034f), PoiShapes.toFront, 0.012f, 0.008f, Swatch.MetalPlate);
                    }
                    Peg(f, V(-0.345f * m, 1.46f, -0.05f));
                    Peg(f, V(-0.225f * m, 1.46f, -0.05f));
                    Peg(f, V(0.0f * m, 1.44f, -0.05f));
                    Peg(f, V(0.1f * m, 1.44f, -0.05f));
                    Peg(f, V(0.2f * m, 1.51f, -0.05f));
                    Peg(f, V(0.32f * m, 1.45f, -0.05f));
                    Peg(f, V(0.4f * m, 1.45f, -0.05f));
                    Peg(f, V(0.495f * m, 1.53f, -0.05f));
                    Peg(f, V(0.37f * m, 1.02f, -0.05f));
                }
                using (b.Role(PartRole.Decor))
                {
                    f.Hang("picareta", V(-0.285f * m, 1.24f, -0.02f), true, 0f, 0.98f);
                    f.Hang("machado", V(0.05f * m, 1.22f, -0.02f), true, 0f, 0.98f);
                    f.Hang("facao", V(0.2f * m, 1.26f, -0.024f), false, 0f, 0.95f);
                    f.Hang("martelo", V(0.36f * m, 1.38f, -0.02f), true, 0f, 1.02f);
                    f.Hang("faca", V(0.495f * m, 1.41f, -0.024f), false, 0f, 0.96f);
                    f.Posed("corda", V(0.37f * m, 0.93f, -0.012f), PoiShapes.toFront, 0.9f, PoiGoods.hideBack);
                }
                f.Solid(V(0f, 1.2f, -0.04f), V(1.2f, 0.9f, 0.1f));
            }
        }

        static void Peg(ItemFrame f, Vector3 foot) => f.Pipe(0.009f, 5, Swatch.MetalDark, true, stackalloc Vector3[] { foot, foot + V(0f, 0.004f, 0.062f), foot + V(0f, 0.026f, 0.072f) });

        public static void HayBales(PoiBuild b, Vector3 position, float yaw, int levels)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Feno", PartRole.Furniture))
            {
                for (int level = 0; level < levels; level++)
                {
                    int count = Mathf.Max(1, 2 - level);
                    for (int i = 0; i < count; i++) Bale(f, V((i - (count - 1) * 0.5f) * 1.12f, level * 0.48f, 0f), level == 0 ? 0f : 5f, seed + level * 13 + i * 7);
                }
                f.Solid(V(0f, levels * 0.24f, 0f), V(2.24f, levels * 0.48f, 0.6f));
                if (levels == 1) f.LootTop(V(0f, 0.48f, 0f), 0.95f, 0.22f);
            }
        }

        public static void Bale(ItemFrame f, Vector3 foot, float yaw, int seed)
        {
            ItemFrame g = f.Sub(foot, PoiShapes.Yaw(yaw));
            using (g.Piece(Swatch.Hay))
            {
                const int flakes = 6;
                for (int i = 0; i < flakes; i++)
                {
                    float grow = (PoiGoods.Pick(seed, i) - 0.5f) * 0.026f;
                    Swatch tone = i % 3 == 1 ? Swatch.HayDark : Swatch.Hay;
                    g.Block(V(-0.45f + i * 0.18f, 0.238f, 0f), V(0.184f, 0.47f + grow * 0.4f, 0.55f + grow), 0.018f, tone, Swatch.Hay, Swatch.HayDark);
                    for (int k = 0; k < 4; k++)
                    {
                        float y = 0.07f + k * 0.105f + PoiGoods.Pick(seed, i * 9 + k) * 0.05f;
                        float wide = 0.05f + PoiGoods.Pick(seed, i * 9 + k + 40) * 0.08f;
                        float slant = (PoiGoods.Pick(seed, i * 9 + k + 70) - 0.5f) * 26f;
                        Swatch straw = k % 2 == 0 ? Swatch.DuneLight : Swatch.BrassDark;
                        float face = 0.275f + grow * 0.5f + 0.004f;
                        g.Card(V(-0.45f + i * 0.18f, y, face), PoiShapes.Roll(slant), wide, 0.009f, straw);
                        g.Card(V(-0.45f + i * 0.18f, y, -face), PoiShapes.Yaw(180f) * PoiShapes.Roll(slant), wide, 0.009f, straw);
                    }
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    g.Block(V(side * 0.27f, 0.24f, 0f), V(0.022f, 0.49f, 0.58f), 0.006f, Swatch.Leather);
                    for (int k = 0; k < 14; k++)
                    {
                        float y = 0.05f + PoiGoods.Pick(seed, k * 3 + side) * 0.38f;
                        float z = (PoiGoods.Pick(seed, k * 3 + side + 100) - 0.5f) * 0.42f;
                        g.Card(V(side * 0.5465f, y, z), PoiShapes.Yaw(side * 90f) * PoiShapes.Roll(PoiGoods.Pick(seed, k + 130) * 180f), 0.04f, 0.026f, k % 3 == 0 ? Swatch.DuneLight : k % 3 == 1 ? Swatch.BrassDark : Swatch.HayDark);
                    }
                }
                for (int i = 0; i < 12; i++)
                {
                    float x = (PoiGoods.Pick(seed, 20 + i) - 0.5f) * 1.0f;
                    bool top = i % 3 == 0;
                    float face = i % 2 == 0 ? 1f : -1f;
                    Vector3 root = top ? V(x, 0.47f, (PoiGoods.Pick(seed, 40 + i) - 0.5f) * 0.4f) : V(x, 0.06f + PoiGoods.Pick(seed, 40 + i) * 0.34f, face * 0.27f);
                    Vector3 lean = top ? V(0.05f, 0.016f, 0.02f) : V((PoiGoods.Pick(seed, 60 + i) - 0.5f) * 0.08f, -0.03f, face * 0.03f);
                    g.Leg(root, root + lean, new Vector2(0.012f, 0.006f), new Vector2(0.005f, 0.003f), i % 2 == 0 ? Swatch.DuneLight : Swatch.Hay, PoiShapes.capNone);
                }
            }
        }

        public static void StallFence(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Baia", PartRole.Furniture))
            {
                using (f.Piece(Swatch.WoodDark))
                {
                    for (int i = 0; i < 2; i++)
                    {
                        float z = i == 0 ? -length * 0.5f + 0.06f : length * 0.5f - 0.06f;
                        f.Stand(V(0f, 0f, z), V(0.12f, 1.26f, 0.12f), 0.014f, Swatch.WoodDark);
                        f.Block(V(0f, 1.28f, z), V(0.15f, 0.04f, 0.15f), 0.012f, Swatch.BarkLight);
                    }
                    for (int k = 0; k < 3; k++) f.Block(V(0f, 0.3f + k * 0.4f, 0f), V(0.05f, 0.16f, length - 0.12f), 0.01f, k == 1 ? Swatch.LogLight : Swatch.PlankLight);
                    f.Leg(V(0.034f, 0.26f, -length * 0.5f + 0.2f), V(0.034f, 1.14f, length * 0.5f - 0.2f), 0.09f, 0.09f, Swatch.LogLight);
                }
                f.Solid(V(0f, 0.65f, 0f), V(0.12f, 1.3f, length));
            }
        }

        public static void Trough(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch wood = Swatch.WoodDark;
            using (b.Group("Cocho", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int k = 0; k < 2; k++) f.Block(V(0f, 0.19f + k * 0.175f, side * (0.165f + k * 0.032f)), PoiShapes.Pitch(side * 11f), V(length - 0.05f, 0.18f, 0.045f), 0.01f, k == 0 ? wood : Swatch.BarkLight);
                        float x = side * (length * 0.5f - 0.05f);
                        f.Shape(V(x, 0f, 0f), PoiShapes.Yaw(90f), 0.06f, 0.01f, Swatch.BarkLight, stackalloc Vector2[] { new Vector2(-0.23f, 0f), new Vector2(-0.14f, 0f), new Vector2(-0.12f, 0.07f), new Vector2(0.12f, 0.07f), new Vector2(0.14f, 0f), new Vector2(0.23f, 0f), new Vector2(0.24f, 0.46f), new Vector2(-0.24f, 0.46f) });
                        for (int face = -1; face <= 1; face += 2) f.Box(V(side * length * 0.24f, 0.278f, face * 0.2075f), PoiShapes.Pitch(face * 11f), V(0.05f, 0.35f, 0.012f), Swatch.MetalDark);
                    }
                    f.Box(V(0f, 0.1f, 0f), V(length - 0.1f, 0.04f, 0.3f), Swatch.RootDark);
                    f.Card(V(0f, 0.385f, 0f), PoiShapes.toBack, length - 0.16f, 0.37f, Swatch.WaterShallow);
                    f.Card(V(-length * 0.16f, 0.389f, 0.05f), PoiShapes.toBack * PoiShapes.Roll(12f), length * 0.3f, 0.018f, Swatch.Glass);
                    f.Card(V(length * 0.2f, 0.389f, -0.07f), PoiShapes.toBack * PoiShapes.Roll(-9f), length * 0.22f, 0.014f, Swatch.Glass);
                }
                f.Solid(V(0f, 0.25f, 0f), V(length, 0.5f, 0.5f));
            }
        }

        public static void NetPile(PoiBuild b, Vector3 position)
        {
            int seed = PoiGoods.Seed(b, position);
            var f = new ItemFrame(b, position, PoiGoods.Pick(seed, 1) * 90f);
            b.Skip(3);
            using (b.Group("Rede", PartRole.Decor))
            {
                using (f.Piece(Swatch.PaintGreen))
                {
                    for (int i = 0; i < 9; i++)
                    {
                        float angle = i * 2.4f;
                        float ring = i < 6 ? 0.27f : 0.1f;
                        float lift = i < 6 ? 0.055f : 0.16f;
                        Vector3 center = V(Mathf.Cos(angle) * ring * 1.15f, lift, Mathf.Sin(angle) * ring * 0.85f);
                        f.Lump(center, Quaternion.Euler(0f, 90f - angle * Mathf.Rad2Deg + (PoiGoods.Pick(seed, i) - 0.5f) * 50f, 0f), V(0.25f, 0.085f, 0.14f), 1, 0.2f, seed + i, i % 3 == 0 ? Swatch.PineMid : i % 3 == 1 ? Swatch.PaintGreen : Swatch.PineLight);
                    }
                    for (int i = -3; i <= 3; i++)
                    {
                        Strand(f, i * 0.135f, true);
                        Strand(f, i * 0.135f, false);
                    }
                    const int floats = 9;
                    System.Span<Vector3> rope = stackalloc Vector3[floats + 2];
                    for (int i = 0; i < rope.Length; i++)
                    {
                        float t = i / (rope.Length - 1f);
                        float x = Mathf.Lerp(-0.62f, 0.6f, t);
                        float z = 0.2f + Mathf.Sin(t * 6.2f + 0.4f) * 0.16f;
                        rope[i] = V(x, Mound(x, z) + 0.062f, z);
                    }
                    f.Pipe(0.012f, 4, Swatch.Rope, true, rope);
                    for (int i = 1; i <= floats; i++)
                    {
                        Quaternion turn = Quaternion.FromToRotation(Vector3.up, (rope[i + 1] - rope[i - 1]).normalized);
                        Swatch paint = i % 3 == 1 ? Swatch.White : Swatch.ClothOrange;
                        f.Lathe(rope[i] - turn * V(0f, 0.045f, 0f), turn, 6, stackalloc Spin[] { new Spin(0.012f, 0f, paint), new Spin(0.036f, 0.018f, PoiTones.Dark(paint)), new Spin(0.036f, 0.072f, paint), new Spin(0.012f, 0.09f, paint) });
                    }
                    for (int i = 0; i < 6; i++)
                    {
                        float angle = i * 1.05f + 0.3f;
                        f.Ball(V(Mathf.Cos(angle) * 0.6f, 0.026f, Mathf.Sin(angle) * 0.5f), V(0.03f, 0.022f, 0.03f), 0, Swatch.MetalPlateDark);
                    }
                }
            }
        }

        static float Mound(float x, float z)
        {
            float t = 1f - (x * x / 0.3f + z * z / 0.17f);
            return t > 0f ? 0.03f + 0.2f * Mathf.Sqrt(t) : 0f;
        }

        static void Strand(ItemFrame f, float at, bool alongX)
        {
            const int steps = 8;
            System.Span<Vector3> points = stackalloc Vector3[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float t = -0.5f + i / (float)steps;
                float bend = Mathf.Sin(i * 1.7f + at * 9f) * 0.03f;
                float x = alongX ? t * 1.22f : at * 1.2f + bend;
                float z = alongX ? at * 0.95f + bend : t * 1.02f;
                points[i] = V(x, Mound(x, z) + 0.018f, z);
            }
            f.Pipe(0.008f, 3, Swatch.LeafLight, false, points);
        }

        public static void RodRack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Varas", PartRole.Furniture))
            {
                using (f.Piece(Swatch.WoodDark))
                {
                    f.Block(V(0f, 0.08f, -0.03f), V(1.0f, 0.16f, 0.22f), 0.016f, Swatch.WoodDark);
                    f.Block(V(0f, 0.167f, -0.03f), V(0.94f, 0.02f, 0.17f), 0.005f, Swatch.WoodLight);
                    for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.44f, 0.84f, -0.115f), V(0.07f, 1.4f, 0.04f), 0.01f, Swatch.WoodDark);
                    f.Block(V(0f, 1.5f, -0.095f), V(1.0f, 0.1f, 0.05f), 0.012f, Swatch.WoodLight);
                    f.Block(V(0f, 0.86f, -0.115f), V(0.86f, 0.08f, 0.034f), 0.01f, Swatch.WoodLight);
                    for (int i = 0; i < 5; i++) f.Block(V(-0.44f + i * 0.22f, 1.5f, -0.05f), V(0.05f, 0.06f, 0.06f), 0.01f, Swatch.WoodDark);
                }
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -0.33f + i * 0.22f;
                        FishingRod(f, V(x, 0.177f, 0f), V(x + 0.03f, 2.1f, -0.09f), PoiGoods.Choose(seed, i, Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen, Swatch.ClothBlack));
                    }
                }
                f.Solid(V(0f, 1.0f, -0.03f), V(1.0f, 2.0f, 0.22f));
            }
        }

        public static void FishingRod(ItemFrame f, Vector3 foot, Vector3 tip, Swatch paint)
        {
            using (f.Sub(foot).Piece(paint))
            {
                Vector3 along = tip - foot;
                Vector3 at = foot + along * 0.16f;
                Quaternion turn = Quaternion.FromToRotation(Vector3.up, along.normalized);
                f.Lathe(foot, turn, 6, stackalloc Spin[] { new Spin(0.017f, 0f, Swatch.ClothBlack), new Spin(0.02f, 0.02f, Swatch.ClothBlack), new Spin(0.016f, 0.03f, Swatch.LogEnd), new Spin(0.016f, along.magnitude * 0.13f, Swatch.LogEnd), new Spin(0.012f, along.magnitude * 0.135f, Swatch.ClothBlack), new Spin(0.012f, along.magnitude * 0.2f, Swatch.ClothBlack), new Spin(0.015f, along.magnitude * 0.205f, Swatch.LogEnd), new Spin(0.013f, along.magnitude * 0.25f, Swatch.LogEnd), new Spin(0.009f, along.magnitude * 0.255f, paint), new Spin(0.003f, along.magnitude, paint) });
                f.Leg(at, at + V(0f, 0f, 0.05f), 0.012f, 0.012f, Swatch.MetalDark);
                f.Lathe(at + V(-0.02f, 0f, 0.066f), PoiShapes.toRight, 9, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalPlate), new Spin(0.034f, 0f, Swatch.MetalPlate), new Spin(0.034f, 0.008f, Swatch.MetalPlate), new Spin(0.022f, 0.009f, Swatch.White), new Spin(0.022f, 0.031f, Swatch.White), new Spin(0.034f, 0.032f, Swatch.MetalPlate), new Spin(0.034f, 0.04f, Swatch.MetalLight), new Spin(0f, 0.04f, Swatch.MetalLight) });
                f.Leg(at + V(0.02f, 0f, 0.066f), at + V(0.05f, 0.012f, 0.08f), 0.007f, 0.007f, Swatch.MetalDark);
                f.Ball(at + V(0.052f, 0.012f, 0.081f), Vector3.one * 0.01f, 0, Swatch.ClothBlack);
                for (int k = 0; k < 4; k++) f.Box(foot + along * (0.4f + k * 0.18f) + V(0f, 0f, 0.012f), V(0.012f, 0.014f, 0.018f), Swatch.MetalPlate);
                f.Pipe(0.0025f, 3, Swatch.White, false, stackalloc Vector3[] { at + V(0f, 0.01f, 0.066f), foot + along * 0.4f + V(0f, 0f, 0.02f), foot + along * 0.94f + V(0f, 0f, 0.02f) });
            }
        }

        public static void Barrel(PoiBuild b, Vector3 position, Swatch paint)
        {
            var f = new ItemFrame(b, position, PoiGoods.Pick(PoiGoods.Seed(b, position), 1) * 360f);
            using (b.Group("Barril", PartRole.Prop))
            {
                using (b.Piece(PartShape.Prism, position, Quaternion.identity, paint))
                {
                    if (paint == Swatch.WoodDark) Cask(f, Swatch.WoodLight, Swatch.PlankDark);
                    else SteelDrum(f, paint, PoiGoods.Seed(b, position));
                }
                b.Collide(position + Vector3.up * 0.46f, new Vector3(0.6f, 0.92f, 0.6f));
            }
        }

        public static void Cask(ItemFrame f, Swatch stave, Swatch other)
        {
            const Swatch hoop = Swatch.MetalDark;
            f.Staves(Vector3.zero, Quaternion.identity, 14, stave, other, stackalloc Spin[]
            {
                new Spin(0.275f, 0f, Swatch.RootDark),
                new Spin(0.292f, 0.05f, stave),
                new Spin(0.302f, 0.05f, hoop),
                new Spin(0.314f, 0.12f, hoop),
                new Spin(0.304f, 0.12f, hoop),
                new Spin(0.336f, 0.28f, stave),
                new Spin(0.345f, 0.28f, hoop),
                new Spin(0.352f, 0.35f, hoop),
                new Spin(0.343f, 0.35f, hoop),
                new Spin(0.346f, 0.45f, stave),
                new Spin(0.343f, 0.56f, stave),
                new Spin(0.352f, 0.56f, hoop),
                new Spin(0.345f, 0.63f, hoop),
                new Spin(0.336f, 0.63f, hoop),
                new Spin(0.304f, 0.79f, stave),
                new Spin(0.314f, 0.79f, hoop),
                new Spin(0.302f, 0.86f, hoop),
                new Spin(0.292f, 0.86f, hoop),
                new Spin(0.28f, 0.91f, stave),
                new Spin(0.255f, 0.91f, Swatch.LogEnd),
                new Spin(0.252f, 0.878f, Swatch.RootDark),
                new Spin(0f, 0.878f, Swatch.WoodDark)
            });
            for (int i = -1; i <= 1; i++) f.Box(V(i * 0.14f, 0.879f, 0f), V(0.012f, 0.008f, 0.42f), Swatch.RootDark);
            f.Lathe(V(0.07f, 0.878f, 0.1f), 6, stackalloc Spin[] { new Spin(0.032f, 0f, Swatch.LogEnd), new Spin(0.026f, 0.022f, Swatch.LogEnd), new Spin(0f, 0.022f, Swatch.LogEnd) });
        }

        static void SteelDrum(ItemFrame f, Swatch paint, int seed)
        {
            bool rusty = paint == Swatch.Rust;
            Swatch other = rusty ? Swatch.DesertVarnish : paint;
            Swatch band = rusty ? Swatch.Clay : PoiGoods.Pick(seed, 5) < 0.5f ? Swatch.White : Swatch.ClothYellow;
            Swatch dark = PoiTones.Dark(paint);
            f.Staves(Vector3.zero, Quaternion.identity, 14, paint, other, stackalloc Spin[]
            {
                new Spin(0.3f, 0f, Swatch.MetalDark),
                new Spin(0.312f, 0.02f, Swatch.MetalDark),
                new Spin(0.3f, 0.045f, dark),
                new Spin(0.3f, 0.285f, paint),
                new Spin(0.318f, 0.305f, PoiTones.Light(paint)),
                new Spin(0.3f, 0.325f, dark),
                new Spin(0.3f, 0.37f, paint),
                new Spin(0.302f, 0.37f, band),
                new Spin(0.302f, 0.52f, band),
                new Spin(0.3f, 0.52f, band),
                new Spin(0.3f, 0.575f, paint),
                new Spin(0.318f, 0.595f, PoiTones.Light(paint)),
                new Spin(0.3f, 0.615f, dark),
                new Spin(0.3f, 0.865f, paint),
                new Spin(0.314f, 0.88f, Swatch.MetalLight),
                new Spin(0.308f, 0.91f, Swatch.MetalLight),
                new Spin(0.288f, 0.91f, Swatch.MetalPlate),
                new Spin(0.284f, 0.882f, Swatch.MetalDark),
                new Spin(0f, 0.882f, dark)
            });
            f.Lathe(V(0.16f, 0.882f, 0.08f), 7, stackalloc Spin[] { new Spin(0.04f, 0f, Swatch.MetalPlate), new Spin(0.034f, 0.016f, Swatch.MetalLight), new Spin(0f, 0.016f, Swatch.MetalDark) });
            f.Lathe(V(-0.17f, 0.882f, -0.09f), 7, stackalloc Spin[] { new Spin(0.024f, 0f, Swatch.MetalPlate), new Spin(0.02f, 0.014f, Swatch.MetalLight), new Spin(0f, 0.014f, Swatch.MetalDark) });
            Swatch mark = band == Swatch.ClothYellow ? Swatch.Black : paint == Swatch.ClothRed ? Swatch.ClothRed : Swatch.MetalDark;
            f.Card(V(0f, 0.445f, 0.306f), PoiShapes.Roll(45f), 0.08f, 0.08f, mark);
            f.Card(V(0f, 0.452f, 0.31f), 0.012f, 0.034f, band);
            f.Card(V(0f, 0.424f, 0.31f), 0.012f, 0.012f, band);
        }

        public static void Sack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            b.Skip(1);
            using (b.Group("Saco", PartRole.Prop)) SackAt(f, Vector3.zero, 1f, PoiGoods.Seed(b, position));
        }

        public static void SackAt(ItemFrame f, Vector3 foot, float scale, int seed)
        {
            Swatch cloth = PoiGoods.Choose(seed, 1, Swatch.Canvas, Swatch.Rope, Swatch.AdobeLight);
            Swatch dark = PoiTones.Dark(cloth);
            Swatch light = PoiTones.Light(cloth);
            bool open = PoiGoods.Pick(seed, 3) < 0.5f;
            ItemFrame g = f.Sub(foot);
            using (g.Piece(cloth))
            {
                float s = scale;
                if (!open)
                {
                    g.Loft(Vector3.zero, Quaternion.identity, dark, dark, PoiShapes.capHigh, stackalloc Hoop[]
                    {
                        new Hoop(0f, 0.18f * s, 0.12f * s, 0.035f * s, dark),
                        new Hoop(0.05f * s, 0.225f * s, 0.16f * s, 0.06f * s, dark),
                        new Hoop(0.17f * s, 0.24f * s, 0.175f * s, 0.065f * s, cloth, dark),
                        new Hoop(0.33f * s, 0.215f * s, 0.15f * s, 0.055f * s, cloth, light, 0.006f * s, 0f),
                        new Hoop(0.43f * s, 0.15f * s, 0.1f * s, 0.04f * s, cloth, light, 0.016f * s, 0f),
                        new Hoop(0.485f * s, 0.062f * s, 0.05f * s, 0.02f * s, light, cloth, 0.02f * s, 0f),
                        new Hoop(0.49f * s, 0.07f * s, 0.058f * s, 0.024f * s, Swatch.Leather, Swatch.Leather, 0.02f * s, 0f),
                        new Hoop(0.515f * s, 0.07f * s, 0.058f * s, 0.024f * s, Swatch.Leather, Swatch.Leather, 0.02f * s, 0f),
                        new Hoop(0.52f * s, 0.06f * s, 0.046f * s, 0.02f * s, dark, dark, 0.02f * s, 0f),
                        new Hoop(0.6f * s, 0.125f * s, 0.07f * s, 0.03f * s, light, cloth, 0.03f * s, 0f),
                        new Hoop(0.59f * s, 0.09f * s, 0.035f * s, 0.016f * s, dark, dark, 0.03f * s, 0f)
                    });
                }
                else
                {
                    g.Loft(Vector3.zero, Quaternion.identity, dark, Swatch.RootDark, PoiShapes.capHigh, stackalloc Hoop[]
                    {
                        new Hoop(0f, 0.175f * s, 0.125f * s, 0.035f * s, dark),
                        new Hoop(0.05f * s, 0.22f * s, 0.165f * s, 0.06f * s, dark),
                        new Hoop(0.2f * s, 0.23f * s, 0.175f * s, 0.065f * s, cloth, dark),
                        new Hoop(0.36f * s, 0.2f * s, 0.15f * s, 0.055f * s, cloth, light),
                        new Hoop(0.365f * s, 0.225f * s, 0.175f * s, 0.06f * s, dark),
                        new Hoop(0.42f * s, 0.228f * s, 0.178f * s, 0.06f * s, light, cloth),
                        new Hoop(0.44f * s, 0.2f * s, 0.15f * s, 0.055f * s, light),
                        new Hoop(0.38f * s, 0.18f * s, 0.132f * s, 0.05f * s, dark)
                    });
                    Contents(g, 0.4f * s, s, seed);
                }
                g.Card(V(0f, 0.2f, 0.1765f) * s, 0.2f * s, 0.13f * s, light);
                g.Card(V(0f, 0.225f, 0.1805f) * s, 0.13f * s, 0.026f * s, PoiGoods.Choose(seed, 2, Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen));
                g.Card(V(0f, 0.18f, 0.1805f) * s, 0.09f * s, 0.018f * s, Swatch.MetalDark);
            }
        }

        static void Contents(ItemFrame g, float y, float s, int seed)
        {
            int kind = Mathf.FloorToInt(PoiGoods.Pick(seed, 5) * 3f);
            if (kind == 0)
            {
                g.Loft(V(0f, y - 0.03f * s, 0f), Quaternion.identity, Swatch.HayDark, Swatch.Hay, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.185f * s, 0.137f * s, 0.05f * s, Swatch.HayDark), new Hoop(0.045f * s, 0.18f * s, 0.132f * s, 0.05f * s, Swatch.HayDark), new Hoop(0.085f * s, 0.11f * s, 0.08f * s, 0.035f * s, Swatch.Hay), new Hoop(0.105f * s, 0.035f * s, 0.026f * s, 0.01f * s, Swatch.DuneLight) });
                return;
            }
            g.Loft(V(0f, y - 0.03f * s, 0f), Quaternion.identity, Swatch.Soil, Swatch.Soil, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.185f * s, 0.137f * s, 0.05f * s, Swatch.Soil), new Hoop(0.03f * s, 0.18f * s, 0.132f * s, 0.05f * s, Swatch.Soil) });
            for (int i = 0; i < 11; i++)
            {
                float angle = i * 2.4f;
                float ring = Mathf.Sqrt(i / 11f);
                Swatch tone = kind == 1 ? (i % 3 == 0 ? Swatch.WoodLight : Swatch.LogEnd) : (i % 3 == 0 ? Swatch.ClothOrange : Swatch.BruteLight);
                g.Lump(V(Mathf.Cos(angle) * ring * 0.14f * s, y + (0.05f - ring * 0.035f) * s, Mathf.Sin(angle) * ring * 0.1f * s), Quaternion.Euler(i * 40f, i * 71f, 0f), V(0.05f, 0.036f, 0.04f) * s, 1, 0.1f, i + 3, tone);
            }
        }
    }
}
