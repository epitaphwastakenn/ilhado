using UnityEngine;

namespace Ilhado
{
    public static partial class PoiStructures
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void FishRack(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.4f, 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Varal", PartRole.Prop))
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    for (int lean = -1; lean <= 1; lean += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Timber(V(end * 1.3f, -0.1f, lean * 0.45f), V(end * 1.3f, 1.94f, lean * -0.03f), 0.05f, 0.042f, 7, Swatch.WoodDark, seed + end * 3 + lean);
                    }
                    f.Timber(V(end * 1.3f, 0.62f, -0.36f), V(end * 1.3f, 0.62f, 0.36f), 0.034f, 0.032f, 6, Swatch.BarkLight, seed + end);
                    f.Block(V(end * 1.3f, 1.78f, 0f), V(0.14f, 0.15f, 0.15f), 0.045f, Swatch.Rope);
                }
                f.Timber(V(-1.48f, 1.8f, 0f), V(1.48f, 1.81f, 0f), 0.042f, 0.038f, 7, Swatch.WoodLight, seed + 11);
                f.Timber(V(-1.42f, 1.1f, 0.28f), V(1.42f, 1.11f, 0.28f), 0.034f, 0.03f, 7, Swatch.WoodLight, seed + 12);
                using (b.Role(PartRole.Decor))
                {
                    float length = PoiGoods.LengthOf("peixe");
                    for (int i = 0; i < 7; i++)
                    {
                        float x = -1.05f + i * 0.35f;
                        float scale = Mathf.Min(1.15f, 0.44f / Mathf.Max(0.05f, length)) * (0.86f + PoiGoods.Pick(seed, i) * 0.24f);
                        float hang = 1.62f - length * scale * 0.5f;
                        f.Pipe(0.008f, 4, Swatch.Rope, false, stackalloc Vector3[] { V(x, 1.83f, 0.03f), V(x, 1.85f, 0f), V(x, 1.8f, -0.035f), V(x, 1.72f, 0f), V(x, 1.6f, 0f) });
                        f.Sub(V(x, hang, 0f), PoiShapes.Yaw((PoiGoods.Pick(seed, i + 9) - 0.5f) * 44f)).Hang("peixe", Vector3.zero, i % 2 == 0, 0f, scale);
                        if (i % 2 == 1) continue;
                        float small = scale * 0.66f;
                        f.Pipe(0.006f, 4, Swatch.Rope, false, stackalloc Vector3[] { V(x, 1.13f, 0.28f), V(x, 0.97f, 0.28f) });
                        f.Sub(V(x, 0.98f - length * small * 0.5f, 0.28f), PoiShapes.Yaw((PoiGoods.Pick(seed, i + 19) - 0.5f) * 40f)).Hang("peixe", Vector3.zero, false, 0f, small);
                    }
                }
                f.Solid(new Vector3(0f, 0.9f, 0f), new Vector3(2.9f, 1.8f, 0.9f));
            }
            b.Obstacle(position, 1.2f);
        }

        public static void MarketStall(PoiBuild b, Vector3 position, float yaw, Swatch cloth, int goods)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.3f, 0.9f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch shade = PoiTones.Dark(cloth);
            using (b.Group("Barraca", PartRole.Prop))
            {
                using (f.Piece(Swatch.WoodLight))
                {
                    for (int i = 0; i < 8; i++) f.Box(V(-1.0f + i * 0.2857f, 0.46f, 0.68f - (i & 1) * 0.008f), V(0.28f, 0.84f, 0.05f), (i & 1) == 0 ? Swatch.WoodLight : Swatch.PlankLight);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int i = 0; i < 3; i++) f.Box(V(side * (1.12f - (i & 1) * 0.008f), 0.46f, 0.12f + i * 0.23f), V(0.05f, 0.84f, 0.224f), (i & 1) == 0 ? Swatch.PlankLight : Swatch.WoodLight);
                        f.Stand(V(side * 1.08f, 0f, 0.05f), V(0.09f, 0.9f, 0.09f), 0.012f, Swatch.WoodDark);
                    }
                    f.Box(V(0f, 0.4f, 0.34f), V(2.2f, 0.035f, 0.64f), Swatch.PlankDark);
                    for (int i = 0; i < 4; i++) f.Block(V(0f, 0.92f, 0.06f + i * 0.2f), V(2.4f - (i & 1) * 0.03f, 0.05f, 0.194f), 0.01f, (i & 1) == 0 ? Swatch.WoodDark : Swatch.BarkLight);
                    for (int i = 0; i < 3; i++) f.Cardboard(V(-0.74f + i * 0.62f, 0.418f, 0.3f), V(0.46f, 0.3f, 0.38f), i * 6f - 5f, i == 1 ? Swatch.PlankLight : Swatch.AdobeLight);
                }
                using (f.Piece(cloth))
                {
                    f.Drape(V(-1.13f, 0.93f, 0.735f), V(1.13f, 0.93f, 0.735f), 0.62f, 9, 0.035f, 0f, cloth, shade);
                    for (int i = 0; i < 9; i++) f.Shape(V(-1.0f + i * 0.25f, 0.95f, 0.782f), Quaternion.identity, 0.02f, 0f, i % 2 == 0 ? Swatch.White : cloth, stackalloc Vector2[] { new Vector2(-0.125f, 0f), new Vector2(-0.125f, -0.11f), new Vector2(0f, -0.19f), new Vector2(0.125f, -0.11f), new Vector2(0.125f, 0f) });
                }
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        float height = sz > 0 ? 2.1f : 2.5f;
                        using (b.Role(PartRole.Embedded)) f.Stand(V(sx * 1.18f, -0.2f, sz * 0.78f), V(0.085f, height + 0.2f, 0.085f), 0.012f, Swatch.WoodDark);
                        f.Ball(V(sx * 1.18f, height + 0.03f, sz * 0.78f), Vector3.one * 0.05f, 0, Swatch.Brass);
                    }
                    f.Leg(V(sx * 1.18f, 1.72f, 0.76f), V(sx * 1.18f, 2.14f, 0.34f), 0.05f, 0.05f, Swatch.WoodDark);
                    f.Bar(V(sx * 1.18f, 2.42f, -0.8f), V(sx * 1.18f, 2.06f, 0.8f), 0.06f, 0.07f, 0.01f, Swatch.WoodDark);
                }
                using (f.Piece(cloth))
                {
                    const int stripes = 6;
                    const float stripe = 2.7f / stripes;
                    for (int i = 0; i < stripes; i++)
                    {
                        float left = -1.35f + i * stripe;
                        Swatch tone = i % 2 == 0 ? cloth : Swatch.White;
                        f.Sheet(2, 4, V(0f, 1f, 0f), tone, PoiTones.Dark(tone), tone, (u, v) =>
                        {
                            float x = left + u * stripe;
                            float across = (x + 1.35f) / 2.7f;
                            float sag = Mathf.Sin(Mathf.PI * v) * (0.03f + 0.05f * Mathf.Sin(Mathf.PI * across));
                            return V(x, Mathf.Lerp(2.54f, 2.1f, v) - sag, Mathf.Lerp(-0.98f, 0.98f, v));
                        });
                        Swatch other = i % 2 == 0 ? Swatch.White : cloth;
                        for (int k = 0; k < 2; k++) f.Shape(V(left + (k + 0.5f) * stripe * 0.5f, 2.1f, 1.0f), PoiShapes.Pitch(-6f), 0.022f, 0f, k == 0 ? tone : other, stackalloc Vector2[] { new Vector2(-stripe * 0.25f, 0.01f), new Vector2(-stripe * 0.25f, -0.16f), new Vector2(-stripe * 0.13f, -0.24f), new Vector2(stripe * 0.13f, -0.24f), new Vector2(stripe * 0.25f, -0.16f), new Vector2(stripe * 0.25f, 0.01f) });
                    }
                }
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Vector3 basket = V(-0.75f + i * 0.75f, 0.945f, 0.36f);
                        Swatch fruit = goods == 1 ? b.Pick(Swatch.MetalLight, Swatch.ClothOrange, Swatch.MetalPlate) : b.Pick(Swatch.ClothOrange, Swatch.Berry, Swatch.LeafLight, Swatch.ClothYellow, Swatch.Red);
                        b.Skip(4);
                        if (goods == 1) FishBox(f, basket, seed + i * 31);
                        else ProduceBox(f, basket, fruit, seed + i * 31);
                    }
                    ItemFrame g = f.Sub(V(0.98f, 0.945f, 0.62f), PoiShapes.Yaw(-14f) * PoiShapes.Pitch(-12f));
                    using (g.Piece(Swatch.WoodDark))
                    {
                        g.Panel(V(0f, 0.11f, 0f), V(0.2f, 0.22f, 0.02f), 0.014f, 0.005f, Swatch.WoodDark, Swatch.ClothBlack);
                        for (int k = 0; k < 3; k++) g.Card(V(-0.02f + k * 0.012f, 0.16f - k * 0.045f, 0.0085f), 0.11f - k * 0.02f, 0.014f, k == 1 ? Swatch.ClothYellow : Swatch.White);
                    }
                }
                f.Solid(new Vector3(0f, 0.47f, 0.36f), new Vector3(2.4f, 0.94f, 0.8f));
                for (int side = -1; side <= 1; side += 2) f.LootTop(new Vector3(side * 0.375f, 0.945f, 0.36f), 0.1f, 0.32f);
            }
            b.Obstacle(position, 1.2f);
        }

        static void ProduceBox(ItemFrame f, Vector3 foot, Swatch fruit, int seed)
        {
            ItemFrame g = f.Sub(foot + V(0f, 0.02f, 0f), PoiShapes.Pitch(9f));
            using (g.Piece(Swatch.LogEnd))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        g.Box(V(0f, 0.045f + k * 0.075f, side * 0.255f), V(0.5f, 0.06f, 0.016f), k == 0 ? Swatch.LogEnd : Swatch.PlankLight);
                        g.Box(V(side * 0.245f, 0.045f + k * 0.075f, 0f), V(0.016f, 0.06f, 0.5f), k == 0 ? Swatch.PlankLight : Swatch.LogEnd);
                    }
                    for (int end = -1; end <= 1; end += 2) g.Box(V(side * 0.228f, 0.08f, end * 0.238f), V(0.03f, 0.17f, 0.03f), Swatch.WoodLight);
                }
                g.Box(V(0f, 0.012f, 0f), V(0.48f, 0.02f, 0.5f), Swatch.WoodDark);
                g.Box(V(0f, 0.07f, 0f), V(0.46f, 0.1f, 0.48f), Swatch.RootDark);
                if (fruit == Swatch.ClothYellow)
                {
                    for (int i = 0; i < 4; i++) Bananas(g, V((i & 1) * 0.2f - 0.1f, 0.13f + (i > 1 ? 0.03f : 0f), (i >> 1) * 0.2f - 0.1f), i * 40f + 20f);
                    return;
                }
                for (int row = 0; row < 4; row++)
                {
                    for (int k = 0; k < 4; k++)
                    {
                        float lift = 0.135f + ((row == 0 || row == 3) || (k == 0 || k == 3) ? 0f : 0.045f) + PoiGoods.Pick(seed, row * 5 + k) * 0.012f;
                        Swatch tone = PoiGoods.Pick(seed, row * 5 + k + 40) < 0.2f ? PoiTones.Light(fruit) : fruit;
                        g.Fruit(V((k - 1.5f) * 0.108f, lift, (row - 1.5f) * 0.112f), 0.054f, tone, (row + k) % 3 == 0);
                    }
                }
            }
        }

        static void Bananas(ItemFrame g, Vector3 foot, float yaw)
        {
            for (int i = 0; i < 4; i++)
            {
                Quaternion turn = PoiShapes.Yaw(yaw + (i - 1.5f) * 17f);
                g.Pipe(0.02f, 5, i % 2 == 0 ? Swatch.ClothYellow : Swatch.BlossomYellow, true, stackalloc Vector3[] { foot + V(0f, 0.035f, 0f), foot + turn * V(0f, 0.05f, 0.06f), foot + turn * V(0f, 0.03f, 0.12f), foot + turn * V(0f, -0.005f, 0.155f) });
            }
            g.Box(foot + V(0f, 0.045f, -0.01f), PoiShapes.Yaw(yaw), V(0.045f, 0.03f, 0.045f), Swatch.BarkDark);
        }

        static void FishBox(ItemFrame f, Vector3 foot, int seed)
        {
            ItemFrame g = f.Sub(foot + V(0f, 0.02f, 0f), PoiShapes.Pitch(9f));
            using (g.Piece(Swatch.ClothBlue))
            {
                g.Loft(Vector3.zero, Quaternion.identity, Swatch.ClothNavy, Swatch.Ice, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.22f, 0.24f, 0.02f, Swatch.ClothNavy), new Hoop(0.12f, 0.25f, 0.27f, 0.02f, Swatch.ClothBlue), new Hoop(0.15f, 0.262f, 0.282f, 0.02f, Swatch.RoofBlue), new Hoop(0.152f, 0.235f, 0.255f, 0.02f, Swatch.ClothNavy), new Hoop(0.11f, 0.228f, 0.248f, 0.02f, Swatch.IceDark) });
                for (int i = 0; i < 12; i++) g.Box(V((PoiGoods.Pick(seed, i) - 0.5f) * 0.38f, 0.115f, (PoiGoods.Pick(seed, i + 20) - 0.5f) * 0.42f), Quaternion.Euler(i * 37f, i * 61f, 0f), Vector3.one * (0.035f + PoiGoods.Pick(seed, i + 40) * 0.02f), i % 2 == 0 ? Swatch.White : Swatch.Ice);
            }
            float length = PoiGoods.LengthOf("peixe");
            float scale = 0.44f / Mathf.Max(0.1f, length);
            for (int i = 0; i < 3; i++) g.Sub(V((i - 1) * 0.13f, 0.155f + (i & 1) * 0.012f, 0f), PoiShapes.Yaw(i % 2 == 0 ? 4f : 176f)).Item("peixe", V(0f, 0f, 0f), 90f, scale, PoiGoods.hideUnder);
        }

        public static void FuelCanopy(PoiBuild b, Vector3 center, float yaw, float width, float depth, GameObject lamp) => FuelCanopy(b, center, yaw, width, depth, lamp, 0f);

        public static void FuelCanopy(
            PoiBuild b,
            Vector3 center,
            float yaw,
            float width,
            float depth,
            GameObject lamp,
            float baseLift)
        {
            float lowest = PoiProps.Lowest(b, center, yaw, width * 0.5f, depth * 0.5f) + baseLift;
            var f = new ItemFrame(b, new Vector3(center.x, lowest, center.z), yaw);
            const float height = 4.4f;
            using (b.Group("Cobertura", PartRole.Structure, true))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        Vector3 pillar = V(sx * (width * 0.5f - 0.8f), 0f, sz * (depth * 0.5f - 0.9f));
                        using (b.Role(PartRole.Embedded))
                        {
                            f.Loft(pillar + V(0f, -0.2f, 0f), Quaternion.identity, Swatch.MetalPlateDark, Swatch.MetalLight, PoiShapes.capNone, stackalloc Hoop[]
                            {
                                new Hoop(0f, 0.24f, 0.24f, 0.05f, Swatch.ConcreteDark),
                                new Hoop(0.34f, 0.24f, 0.24f, 0.05f, Swatch.ConcreteDark, Swatch.StoneDust),
                                new Hoop(0.36f, 0.165f, 0.165f, 0.04f, Swatch.StoneDust),
                                new Hoop(0.36f, 0.16f, 0.16f, 0.04f, Swatch.ClothYellow),
                                new Hoop(0.62f, 0.16f, 0.16f, 0.04f, Swatch.ClothYellow),
                                new Hoop(0.62f, 0.158f, 0.158f, 0.04f, Swatch.ClothBlack),
                                new Hoop(0.88f, 0.158f, 0.158f, 0.04f, Swatch.ClothBlack),
                                new Hoop(0.88f, 0.16f, 0.16f, 0.04f, Swatch.ClothYellow),
                                new Hoop(1.14f, 0.16f, 0.16f, 0.04f, Swatch.ClothYellow),
                                new Hoop(1.14f, 0.15f, 0.15f, 0.04f, Swatch.White),
                                new Hoop(height - 0.12f, 0.15f, 0.15f, 0.04f, Swatch.White, Swatch.MetalLight),
                                new Hoop(height - 0.1f, 0.22f, 0.22f, 0.05f, Swatch.ClothRed),
                                new Hoop(height + 0.2f, 0.3f, 0.3f, 0.06f, Swatch.ClothRed)
                            });
                        }
                        f.Solid(pillar + Vector3.up * height * 0.5f, new Vector3(0.3f, height, 0.3f));
                    }
                }
                using (f.Piece(Swatch.White))
                {
                    f.Loft(V(0f, height, 0f), Quaternion.identity, Swatch.FloorTile, Swatch.MetalPlate, PoiShapes.capBoth, stackalloc Hoop[]
                    {
                        new Hoop(0f, width * 0.5f - 0.06f, depth * 0.5f - 0.06f, 0.05f, Swatch.White),
                        new Hoop(0.07f, width * 0.5f, depth * 0.5f, 0.07f, Swatch.White),
                        new Hoop(0.14f, width * 0.5f, depth * 0.5f, 0.07f, Swatch.White),
                        new Hoop(0.14f, width * 0.5f + 0.03f, depth * 0.5f + 0.03f, 0.08f, Swatch.TimberRed),
                        new Hoop(0.38f, width * 0.5f + 0.03f, depth * 0.5f + 0.03f, 0.08f, Swatch.ClothRed, Swatch.MushroomRed),
                        new Hoop(0.38f, width * 0.5f, depth * 0.5f, 0.07f, Swatch.TimberRed),
                        new Hoop(0.5f, width * 0.5f, depth * 0.5f, 0.07f, Swatch.White),
                        new Hoop(0.505f, width * 0.5f - 0.12f, depth * 0.5f - 0.12f, 0.05f, Swatch.White),
                        new Hoop(0.44f, width * 0.5f - 0.14f, depth * 0.5f - 0.14f, 0.05f, Swatch.MetalPlateDark)
                    });
                    int panels = Mathf.RoundToInt(width / 1.4f);
                    for (int i = 1; i < panels; i++) f.Box(V((i - panels * 0.5f) * width / panels, height - 0.004f, 0f), V(0.03f, 0.016f, depth - 0.3f), Swatch.MetalLight);
                    int rows = Mathf.RoundToInt(depth / 1.4f);
                    for (int i = 1; i < rows; i++) f.Box(V(0f, height - 0.003f, (i - rows * 0.5f) * depth / rows), V(width - 0.3f, 0.014f, 0.03f), Swatch.MetalLight);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Quaternion turn = PoiShapes.Yaw(side > 0 ? 0f : 180f);
                        Emblem(f, turn * V(0f, height + 0.26f, depth * 0.5f + 0.032f), turn, 0.34f);
                        for (int k = -1; k <= 1; k += 2) f.Box(turn * V(k * width * 0.29f, height + 0.26f, depth * 0.5f + 0.034f), turn, V(width * 0.24f, 0.06f, 0.012f), Swatch.White);
                    }
                }
                for (int i = 0; i < 3; i++)
                {
                    Vector3 spot = V(-width * 0.3f + i * width * 0.3f, height - 0.02f, 0f);
                    using (f.Piece(Swatch.MetalPlate))
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            f.Box(spot + V(0f, -0.008f, side * 0.18f), V(0.92f, 0.06f, 0.05f), Swatch.MetalPlate);
                            f.Box(spot + V(side * 0.435f, -0.008f, 0f), V(0.05f, 0.06f, 0.32f), Swatch.MetalPlate);
                        }
                    }
                    f.Glow(spot, V(0.8f, 0.04f, 0.3f), Swatch.Flash);
                }
                f.Solid(new Vector3(0f, height + 0.25f, 0f), new Vector3(width, 0.5f, depth));
                using (b.Role(PartRole.Floor))
                {
                    f.Loft(Vector3.zero, Quaternion.identity, Swatch.ConcreteDark, Swatch.Concrete, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.7f, depth * 0.5f - 1.0f, 0.12f, Swatch.ClothYellow), new Hoop(0.12f, 0.7f, depth * 0.5f - 1.0f, 0.12f, Swatch.ClothYellow), new Hoop(0.18f, 0.66f, depth * 0.5f - 1.04f, 0.12f, Swatch.StoneDust) });
                }
                for (int end = -1; end <= 1; end += 2)
                {
                    f.Pipe(0.045f, 7, Swatch.ClothYellow, false, stackalloc Vector3[] { V(-0.36f, 0.16f, end * (depth * 0.5f - 1.36f)), V(-0.36f, 0.78f, end * (depth * 0.5f - 1.36f)), V(-0.26f, 0.88f, end * (depth * 0.5f - 1.36f)), V(0.26f, 0.88f, end * (depth * 0.5f - 1.36f)), V(0.36f, 0.78f, end * (depth * 0.5f - 1.36f)), V(0.36f, 0.16f, end * (depth * 0.5f - 1.36f)) });
                    for (int side = -1; side <= 1; side += 2) f.Drum(V(side * 0.36f, 0.42f, end * (depth * 0.5f - 1.36f)), 0.05f, 0.14f, 7, 0f, Swatch.ClothBlack);
                }
                for (int side = -1; side <= 1; side += 2) Pump(b, f.At(new Vector3(0f, 0.18f, side * 1.3f)), yaw + (side > 0 ? 0f : 180f));
            }
            if (lamp != null) b.Place(lamp, f.At(new Vector3(0f, height - 0.1f, 0f)), yaw);
            b.Obstacle(f.origin, 1.2f);
            b.Mark(f.origin, width, depth, yaw - b.yaw, Swatch.ClothRed);
        }

        static void Emblem(ItemFrame f, Vector3 center, Quaternion turn, float radius)
        {
            f.Lathe(center, turn * PoiShapes.toFront, 12, stackalloc Spin[] { new Spin(radius, 0f, Swatch.White), new Spin(radius * 0.97f, 0.03f, Swatch.White), new Spin(radius * 0.84f, 0.03f, Swatch.ClothYellow), new Spin(0f, 0.03f, Swatch.ClothYellow) });
            f.Shape(center + turn * V(0f, -radius * 0.05f, 0.036f), turn, 0.016f, 0f, Swatch.ClothRed, stackalloc Vector2[] { new Vector2(0f, -radius * 0.56f), new Vector2(radius * 0.34f, -radius * 0.36f), new Vector2(radius * 0.4f, -radius * 0.06f), new Vector2(radius * 0.22f, radius * 0.22f), new Vector2(0f, radius * 0.66f), new Vector2(-radius * 0.22f, radius * 0.22f), new Vector2(-radius * 0.4f, -radius * 0.06f), new Vector2(-radius * 0.34f, -radius * 0.36f) });
        }

        public static void Pump(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch paint = Swatch.ClothRed;
            using (b.Group("Bomba", PartRole.Prop))
            {
                using (f.Piece(paint))
                {
                    f.Loft(Vector3.zero, Quaternion.identity, Swatch.MetalDark, paint, PoiShapes.capHigh, stackalloc Hoop[]
                    {
                        new Hoop(0f, 0.33f, 0.25f, 0.05f, Swatch.MetalDark),
                        new Hoop(0.12f, 0.33f, 0.25f, 0.05f, Swatch.MetalPlateDark),
                        new Hoop(0.12f, 0.3f, 0.22f, 0.05f, Swatch.TimberRed),
                        new Hoop(0.5f, 0.3f, 0.22f, 0.05f, paint, Swatch.MushroomRed),
                        new Hoop(0.52f, 0.308f, 0.228f, 0.05f, Swatch.White),
                        new Hoop(0.9f, 0.308f, 0.228f, 0.05f, Swatch.White, Swatch.MetalLight),
                        new Hoop(0.92f, 0.3f, 0.22f, 0.05f, paint),
                        new Hoop(1.38f, 0.3f, 0.22f, 0.05f, paint, Swatch.MushroomRed),
                        new Hoop(1.41f, 0.335f, 0.255f, 0.06f, Swatch.White),
                        new Hoop(1.54f, 0.335f, 0.255f, 0.06f, Swatch.White),
                        new Hoop(1.57f, 0.3f, 0.22f, 0.06f, Swatch.White)
                    });
                    for (int face = -1; face <= 1; face += 2)
                    {
                        ItemFrame g = f.Sub(Vector3.zero, PoiShapes.Yaw(face > 0 ? 0f : 180f));
                        g.Block(V(0f, 1.17f, 0.224f), V(0.46f, 0.34f, 0.03f), 0.012f, Swatch.MetalPlate);
                        g.Card(V(0f, 1.235f, 0.2435f), 0.38f, 0.12f, Swatch.ClothBlack);
                        for (int k = 0; k < 4; k++) g.Card(V(-0.12f + k * 0.08f, 1.235f, 0.2475f), 0.045f, 0.07f, Swatch.LeafLight);
                        for (int k = 0; k < 3; k++) g.Box(V(-0.12f + k * 0.12f, 1.095f, 0.243f), V(0.085f, 0.07f, 0.016f), k == 0 ? Swatch.ClothYellow : k == 1 ? Swatch.ClothGreen : Swatch.ClothBlue);
                        g.Panel(V(0f, 0.3f, 0.218f), V(0.46f, 0.28f, 0.02f), 0.018f, 0.007f, Swatch.TimberRed, paint);
                        Emblem(g, V(0f, 0.71f, 0.226f), Quaternion.identity, 0.12f);
                    }
                    f.Block(V(0.315f, 0.98f, 0.02f), V(0.06f, 0.34f, 0.2f), 0.012f, Swatch.MetalDark);
                    f.Leg(V(0.36f, 0.86f, 0.02f), V(0.365f, 1.06f, 0.03f), new Vector2(0.036f, 0.07f), new Vector2(0.036f, 0.06f), Swatch.ClothBlack, PoiShapes.capBoth);
                    f.Leg(V(0.362f, 1.05f, 0.03f), V(0.36f, 1.1f, 0.16f), 0.036f, 0.03f, Swatch.ClothGreen);
                    f.Pipe(0.014f, 5, Swatch.MetalLight, true, stackalloc Vector3[] { V(0.36f, 1.1f, 0.14f), V(0.358f, 1.1f, 0.2f), V(0.355f, 1.05f, 0.235f) });
                    f.Pipe(0.02f, 6, Swatch.ClothBlack, false, stackalloc Vector3[] { V(0.36f, 0.88f, 0.02f), V(0.38f, 0.6f, 0.04f), V(0.4f, 0.28f, 0.08f), V(0.39f, 0.18f, 0.0f), V(0.37f, 0.26f, -0.1f), V(0.345f, 0.7f, -0.14f), V(0.33f, 1.24f, -0.12f), V(0.29f, 1.3f, -0.12f) });
                }
                f.Solid(new Vector3(0f, 0.75f, 0f), new Vector3(0.66f, 1.5f, 0.5f));
            }
            if (b.owner != null && b.poiIndex >= 0 && !PoiBuild.recordAll) b.owner.AddFuelPump(b.root, b.World(position + Vector3.up * 0.8f), b.rotation * PoiShapes.Yaw(yaw), new Vector3(0.8f, 1.65f, 0.64f));
        }

        public static void Silo(PoiBuild b, Vector3 position, float radius, float height, Swatch body)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            foot.y = PoiProps.Lowest(b, position, 0f, radius, radius) - 0.2f;
            var f = new ItemFrame(b, foot, 0f);
            const int sides = 18;
            Swatch dark = PoiTones.Dark(body);
            Swatch light = PoiTones.Light(body);
            using (b.Group("Silo", PartRole.Structure))
            {
                using (b.Role(PartRole.Foundation)) f.Lathe(Vector3.zero, sides, stackalloc Spin[] { new Spin(radius + 0.24f, 0f, Swatch.ConcreteDark), new Spin(radius + 0.24f, 0.42f, Swatch.ConcreteDark), new Spin(radius + 0.18f, 0.48f, Swatch.StoneDust), new Spin(radius - 0.1f, 0.48f, Swatch.StoneDust) });
                using (b.Piece(PartShape.Prism, foot, Quaternion.identity, body))
                {
                    int rings = Mathf.Max(8, Mathf.RoundToInt((height - 0.44f) / 0.2f));
                    float step = (height - 0.44f) / rings;
                    System.Span<Spin> profile = stackalloc Spin[rings + 1];
                    int bands = Mathf.Max(3, Mathf.RoundToInt(height / 1.2f));
                    for (int i = 0; i <= rings; i++)
                    {
                        float y = 0.44f + i * step;
                        int band = Mathf.FloorToInt((y + 0.01f) / (height / bands));
                        profile[i] = new Spin(radius + (i % 2 == 0 ? 0f : 0.045f), y, band % 3 == 1 ? dark : i % 2 == 0 ? body : light);
                    }
                    f.Lathe(Vector3.zero, sides, profile);
                    for (int i = 0; i < sides; i += 3)
                    {
                        float angle = (i + 0.5f) * Mathf.PI * 2f / sides;
                        Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                        f.Leg(outward * (radius + 0.03f) + V(0f, 0.46f, 0f), outward * (radius + 0.03f) + V(0f, height, 0f), new Vector2(0.09f, 0.09f), new Vector2(0.09f, 0.09f), Swatch.MetalPlateDark, PoiShapes.capNone);
                    }
                }
                using (b.Piece(PartShape.Prism, foot + Vector3.up * height, Quaternion.identity, Swatch.MetalLight))
                {
                    float peak = radius * 0.72f;
                    f.Staves(V(0f, height, 0f), Quaternion.identity, sides, Swatch.MetalLight, Swatch.MetalPlate, stackalloc Spin[] { new Spin(radius - 0.05f, -0.02f, Swatch.MetalDark), new Spin(radius + 0.16f, -0.05f, Swatch.MetalDark), new Spin(radius + 0.17f, 0f, Swatch.MetalLight), new Spin(radius * 0.62f, peak * 0.46f, Swatch.MetalLight), new Spin(radius * 0.24f, peak, Swatch.MetalLight), new Spin(radius * 0.24f, peak + 0.03f, Swatch.MetalPlateDark) });
                    for (int i = 0; i < sides; i += 2)
                    {
                        float angle = (i + 0.5f) * Mathf.PI * 2f / sides;
                        Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                        f.Pipe(0.03f, 4, Swatch.MetalPlateDark, false, stackalloc Vector3[] { outward * (radius + 0.17f) + V(0f, height + 0.02f, 0f), outward * (radius * 0.24f) + V(0f, height + peak + 0.02f, 0f) });
                    }
                    f.Lathe(V(0f, height + peak, 0f), 10, stackalloc Spin[] { new Spin(radius * 0.2f, 0f, Swatch.MetalPlateDark), new Spin(radius * 0.2f, 0.22f, Swatch.MetalPlate), new Spin(radius * 0.3f, 0.24f, Swatch.MetalDark), new Spin(radius * 0.3f, 0.29f, Swatch.MetalLight), new Spin(0.06f, 0.44f, Swatch.MetalLight), new Spin(0f, 0.45f, Swatch.MetalPlate) });
                }
                using (f.Piece(Swatch.MetalDark))
                {
                    float z = -radius - 0.2f;
                    for (int side = -1; side <= 1; side += 2) f.Pipe(0.026f, 5, Swatch.MetalDark, false, stackalloc Vector3[] { V(side * 0.22f, 0.4f, z), V(side * 0.22f, height + 0.5f, z), V(side * 0.22f, height + 0.62f, z + 0.12f), V(side * 0.22f, height + 0.5f, z + 0.5f) });
                    for (float y = 0.7f; y < height + 0.4f; y += 0.35f) f.Pipe(0.016f, 4, Swatch.MetalPlate, false, stackalloc Vector3[] { V(-0.22f, y, z), V(0.22f, y, z) });
                    for (int k = 0; k < 4; k++)
                    {
                        float y = 0.8f + k * (height - 1.2f) / 3f;
                        for (int side = -1; side <= 1; side += 2) f.Box(V(side * 0.22f, y, z + 0.12f), V(0.04f, 0.04f, 0.24f), Swatch.MetalDark);
                    }
                    int hoops = Mathf.FloorToInt((height - 2.2f) / 0.8f);
                    for (int k = 0; k <= hoops; k++)
                    {
                        float y = 2.3f + k * 0.8f;
                        f.Pipe(0.016f, 4, Swatch.ClothYellow, false, stackalloc Vector3[] { V(-0.22f, y, z), V(-0.32f, y, z - 0.24f), V(-0.2f, y, z - 0.5f), V(0.2f, y, z - 0.5f), V(0.32f, y, z - 0.24f), V(0.22f, y, z) });
                    }
                    for (int k = -1; k <= 1; k++) f.Pipe(0.012f, 4, Swatch.ClothYellow, false, stackalloc Vector3[] { V(k * 0.2f, 2.3f, z - 0.5f + Mathf.Abs(k) * 0.02f), V(k * 0.2f, 2.3f + hoops * 0.8f, z - 0.5f + Mathf.Abs(k) * 0.02f) });
                }
                using (f.Piece(Swatch.MetalPlateDark))
                {
                    f.Block(V(0f, 1.32f, radius + 0.03f), V(0.98f, 1.76f, 0.16f), 0.02f, Swatch.MetalPlateDark);
                    f.Panel(V(0f, 1.32f, radius + 0.12f), V(0.82f, 1.6f, 0.05f), 0.07f, 0.02f, Swatch.ClothRed, Swatch.TimberRed);
                    f.Lathe(V(0.24f, 1.32f, radius + 0.13f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.02f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.06f, Swatch.MetalDark), new Spin(0.1f, 0.065f, Swatch.MetalLight), new Spin(0.1f, 0.085f, Swatch.MetalLight), new Spin(0.06f, 0.085f, Swatch.MetalPlateDark), new Spin(0f, 0.08f, Swatch.MetalPlateDark) });
                    for (int k = -1; k <= 1; k += 2) f.Block(V(-0.38f, 1.32f + k * 0.5f, radius + 0.15f), V(0.12f, 0.09f, 0.05f), 0.01f, Swatch.MetalDark);
                }
                b.Collide(foot + Vector3.up * height * 0.5f, new Vector3(radius * 1.8f, height, radius * 1.8f));
            }
            b.Obstacle(foot, radius + 0.2f);
            b.MarkRound(foot, radius, body);
        }

        public static void PerimeterWall(
            PoiBuild b,
            Vector3 from,
            Vector3 to,
            float height,
            Swatch wall,
            Swatch top,
            bool merlons)
        {
            Vector3 delta = to - from;
            delta.y = 0f;
            float length = delta.magnitude;
            if (length < 0.5f) return;
            Vector3 direction = delta / length;
            Quaternion facing = Quaternion.LookRotation(direction);
            int segments = Mathf.Max(1, Mathf.CeilToInt(length / 3f));
            float segment = length / segments;
            const float thickness = 0.5f;
            using (b.Group("Muro", PartRole.Structure, true))
            {
                for (int i = 0; i < segments; i++)
                {
                    Vector3 a = from + direction * (i * segment);
                    Vector3 c = from + direction * ((i + 1) * segment);
                    a.y = 0f;
                    c.y = 0f;
                    Vector3 middle = (a + c) * 0.5f;
                    float ga = b.GroundAt(a.x, a.z);
                    float gc = b.GroundAt(c.x, c.z);
                    float gm = b.GroundAt(middle.x, middle.z);
                    float low = Mathf.Min(ga, Mathf.Min(gc, gm)) - 0.3f;
                    float crest = Mathf.Max(ga, gc) + height;
                    int seed = PoiGoods.Seed(b, middle);
                    using (b.Role(PartRole.Embedded))
                    {
                        var f = new ItemFrame(b, new Vector3(middle.x, low, middle.z), facing);
                        using (f.Piece(wall))
                        {
                            if (merlons) Rampart(f, thickness, crest - low, segment, wall, top, seed);
                            else ConcretePanel(f, thickness, crest - low, segment, wall, top, seed);
                        }
                    }
                    var g = new ItemFrame(b, new Vector3(a.x, low, a.z), facing);
                    using (g.Piece(top))
                    {
                        float tall = crest + 0.2f - low;
                        g.Stand(Vector3.zero, V(thickness + 0.17f, tall, 0.34f), 0.025f, top);
                        g.Loft(V(0f, tall, 0f), Quaternion.identity, top, PoiTones.Light(top), PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, thickness * 0.5f + 0.11f, 0.21f, 0.025f, top), new Hoop(0.07f, thickness * 0.5f + 0.11f, 0.21f, 0.025f, PoiTones.Light(top)), new Hoop(0.13f, thickness * 0.5f - 0.08f, 0.06f, 0.02f, PoiTones.Light(top)) });
                        g.Stand(Vector3.zero, V(thickness + 0.24f, 0.62f, 0.44f), 0.03f, PoiTones.Dark(top));
                    }
                    b.CollideRotated(new Vector3(middle.x, (low + crest) * 0.5f, middle.z), facing, new Vector3(thickness, crest - low, segment));
                    if (merlons)
                    {
                        for (float d = 0.4f; d < segment - 0.3f; d += 1.0f)
                        {
                            Vector3 merlon = a + direction * d;
                            var m = new ItemFrame(b, new Vector3(merlon.x, crest + 0.1f, merlon.z), facing);
                            Swatch tone = PoiGoods.Pick(seed, Mathf.RoundToInt(d * 10f)) < 0.3f ? PoiTones.Dark(wall) : wall;
                            m.Loft(Vector3.zero, Quaternion.identity, top, PoiTones.Light(wall), PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, thickness * 0.5f, 0.28f, 0.03f, tone), new Hoop(0.44f, thickness * 0.5f, 0.27f, 0.03f, tone), new Hoop(0.46f, thickness * 0.5f + 0.05f, 0.31f, 0.03f, top), new Hoop(0.54f, thickness * 0.5f + 0.05f, 0.31f, 0.03f, PoiTones.Light(top)), new Hoop(0.68f, 0.08f, 0.1f, 0.02f, PoiTones.Light(wall)) });
                        }
                        continue;
                    }
                    BarbedWire(b, new Vector3(a.x, crest + 0.1f, a.z), new Vector3(c.x, crest + 0.1f, c.z), facing, i == segments - 1);
                }
                b.ObstacleLine(from, to, 0.6f);
            }
        }

        static void ConcretePanel(
            ItemFrame f,
            float thickness,
            float height,
            float length,
            Swatch wall,
            Swatch top,
            int seed)
        {
            Swatch light = PoiTones.Light(wall);
            float half = length * 0.5f + 0.005f;
            f.Loft(Vector3.zero, Quaternion.identity, top, light, PoiShapes.capNone, stackalloc Hoop[]
            {
                new Hoop(0f, thickness * 0.5f + 0.08f, half, 0f, top),
                new Hoop(0.72f, thickness * 0.5f + 0.08f, half, 0f, top),
                new Hoop(0.8f, thickness * 0.5f, half, 0f, light),
                new Hoop(height, thickness * 0.5f, half, 0f, wall),
                new Hoop(height, thickness * 0.5f + 0.06f, half, 0f, top),
                new Hoop(height + 0.09f, thickness * 0.5f + 0.06f, half, 0f, top)
            });
            f.Loft(V(0f, height + 0.09f, 0f), Quaternion.identity, top, light, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, thickness * 0.5f + 0.06f, half, 0f, light), new Hoop(0.07f, 0.03f, half, 0f, light) });
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * (thickness * 0.5f);
                Quaternion turn = PoiShapes.Yaw(side * 90f);
                float inner = length - 0.62f;
                f.Box(V(x + side * 0.012f, 1.0f, 0f), turn, V(inner, 0.06f, 0.03f), light);
                f.Box(V(x + side * 0.012f, height - 0.3f, 0f), turn, V(inner, 0.06f, 0.03f), light);
                for (int end = -1; end <= 1; end += 2) f.Box(V(x + side * 0.012f, (height + 0.7f) * 0.5f, end * inner * 0.5f), turn, V(0.06f, height - 1.24f, 0.03f), light);
                f.Box(V(x + side * 0.009f, (height + 0.7f) * 0.5f, 0f), turn, V(0.03f, height - 1.36f, 0.024f), top);
                for (int k = 0; k < 4; k++) f.Card(V(x + side * 0.004f, 1.24f + (k >> 1) * (height - 1.8f), ((k & 1) * 2 - 1) * inner * 0.25f), turn, 0.05f, 0.05f, PoiTones.Dark(top));
                if (PoiGoods.Pick(seed, side + 4) < 0.35f)
                {
                    float z = (PoiGoods.Pick(seed, side + 6) - 0.5f) * inner * 0.7f;
                    float y = height - 0.4f;
                    for (int k = 0; k < 3; k++) f.Card(V(x + side * 0.0045f, y - 0.12f - k * 0.1f, z + k * 0.05f), turn, 0.05f + k * 0.012f, 0.26f + k * 0.13f, top);
                }
            }
        }

        static void Rampart(
            ItemFrame f,
            float thickness,
            float height,
            float length,
            Swatch wall,
            Swatch top,
            int seed)
        {
            Swatch dark = PoiTones.Dark(wall);
            Swatch light = PoiTones.Light(wall);
            f.Faces(V(0f, height * 0.5f, 0f), V(thickness - 0.05f, height, length + 0.01f), PoiTones.Dark(top), PoiBuild.faceAll & ~PoiBuild.faceBottom);
            int courses = Mathf.Max(4, Mathf.RoundToInt(height / 0.52f));
            float course = height / courses;
            for (int k = 0; k < courses; k++)
            {
                int stones = 3 + (k & 1);
                float at = -length * 0.5f;
                for (int i = 0; i < stones; i++)
                {
                    float share = i == stones - 1 ? length * 0.5f - at : length / stones * (0.82f + PoiGoods.Pick(seed, k * 7 + i) * 0.36f);
                    float tone = PoiGoods.Pick(seed, k * 7 + i + 50);
                    float grow = (PoiGoods.Pick(seed, k * 7 + i + 90) - 0.5f) * 0.03f + (k == 0 ? 0.12f : 0f);
                    PoiProps.Stone(f, V(0f, (k + 0.5f) * course, at + share * 0.5f), V(thickness + grow, course - 0.016f, share - 0.018f), tone < 0.24f ? dark : tone > 0.84f ? light : wall, PoiShapes.capNone);
                    at += share;
                }
            }
            f.Loft(V(0f, height, 0f), Quaternion.identity, top, light, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, thickness * 0.5f + 0.09f, length * 0.5f + 0.01f, 0f, top), new Hoop(0.08f, thickness * 0.5f + 0.09f, length * 0.5f + 0.01f, 0f, light), new Hoop(0.11f, thickness * 0.5f + 0.05f, length * 0.5f + 0.01f, 0f, light) });
        }

        static void BarbedWire(PoiBuild b, Vector3 a, Vector3 c, Quaternion facing, bool last)
        {
            var f = new ItemFrame(b, Vector3.zero, Quaternion.identity);
            Vector3 side = facing * Vector3.right;
            for (int end = 0; end < (last ? 2 : 1); end++)
            {
                Vector3 root = Vector3.Lerp(a, c, end == 0 ? 0.035f : 0.965f);
                using (b.Piece(PartShape.Box, root + Vector3.up * 0.4f, facing, Swatch.MetalDark))
                {
                    f.Leg(root, root + Vector3.up * 0.42f, 0.055f, 0.05f, Swatch.MetalDark);
                    for (int s = -1; s <= 1; s += 2) f.Leg(root + Vector3.up * 0.38f, root + side * (s * 0.26f) + Vector3.up * 0.78f, 0.045f, 0.035f, Swatch.MetalPlateDark);
                }
            }
            using (b.Piece(PartShape.Box, (a + c) * 0.5f + Vector3.up * 0.6f, facing, Swatch.MetalPlate))
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        Vector3 lift = side * (s * (0.13f + k * 0.12f)) + Vector3.up * (0.58f + k * 0.18f);
                        f.Pipe(0.011f, 3, Swatch.MetalPlate, false, stackalloc Vector3[] { a + lift, c + lift });
                    }
                }
            }
            using (b.Fine((a + c) * 0.5f))
            {
                using (b.Piece(PartShape.Box, (a + c) * 0.5f + Vector3.up * 0.6f, facing, Swatch.MetalLight))
                {
                    const int turns = 7;
                    const int steps = turns * 7;
                    System.Span<Vector3> coil = stackalloc Vector3[steps + 1];
                    for (int i = 0; i <= steps; i++)
                    {
                        float angle = i * Mathf.PI * 2f / 7f;
                        coil[i] = Vector3.Lerp(a, c, i / (float)steps) + side * (Mathf.Cos(angle) * 0.2f) + Vector3.up * (0.68f + Mathf.Sin(angle) * 0.2f);
                    }
                    f.Pipe(0.01f, 3, Swatch.MetalLight, false, coil);
                    for (int i = 2; i < steps; i += 3) f.Box(coil[i], facing * Quaternion.Euler(i * 50f, i * 35f, 0f), V(0.06f, 0.012f, 0.012f), Swatch.MetalPlate);
                }
            }
        }

        public static void GuardBooth(PoiBuild b, Vector3 position, float yaw, Swatch wall, Swatch roof)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.1f, 1.1f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch dark = PoiTones.Dark(wall);
            Swatch light = PoiTones.Light(wall);
            using (b.Group("Guarita", PartRole.Structure))
            {
                using (b.Role(PartRole.Foundation)) f.Block(V(0f, 0.08f, 0f), V(2.2f, 0.26f, 2.2f), 0.03f, Swatch.ConcreteDark);
                using (f.Piece(wall))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Block(V(sx * 0.98f, 1.35f, sz * 0.98f), V(0.2f, 2.3f, 0.2f), 0.02f, dark);
                    }
                }
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = PoiShapes.Yaw(face * 90f);
                    if (face == 2)
                    {
                        using (f.Piece(wall))
                        {
                            f.Box(turn * V(0.5f, 1.35f, 0.98f), turn, V(0.76f, 2.3f, 0.14f), wall);
                            f.Panel(turn * V(0.5f, 1.78f, 1.04f), turn, V(0.6f, 1.1f, 0.04f), 0.05f, 0.014f, light, wall);
                            f.Panel(turn * V(0.5f, 0.76f, 1.04f), turn, V(0.6f, 0.76f, 0.04f), 0.05f, 0.014f, light, wall);
                            f.Block(turn * V(0.09f, 1.35f, 0.98f), turn, V(0.06f, 2.3f, 0.2f), 0.012f, Swatch.MetalPlateDark);
                            f.Box(turn * V(-0.38f, 2.45f, 0.98f), turn, V(0.98f, 0.1f, 0.13f), dark);
                        }
                        f.Solid(turn * new Vector3(0.55f, 1.35f, 0.98f), turn, new Vector3(0.86f, 2.3f, 0.14f));
                        continue;
                    }
                    using (f.Piece(wall))
                    {
                        f.Box(turn * V(0f, 0.7f, 0.98f), turn, V(1.76f, 1.0f, 0.14f), wall);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            f.Panel(turn * V(side * 0.43f, 0.7f, 1.04f), turn, V(0.8f, 0.78f, 0.04f), 0.06f, 0.014f, light, wall);
                            f.Block(turn * V(side * 0.86f, 1.6f, 0.98f), turn, V(0.06f, 0.82f, 0.12f), 0.01f, Swatch.MetalPlateDark);
                        }
                        f.Block(turn * V(0f, 1.2f, 1.0f), turn, V(1.8f, 0.06f, 0.24f), 0.014f, Swatch.MetalPlate);
                        f.Block(turn * V(0f, 1.98f, 0.98f), turn, V(1.78f, 0.05f, 0.12f), 0.01f, Swatch.MetalPlateDark);
                        f.Block(turn * V(0f, 1.6f, 0.98f), turn, V(0.045f, 0.76f, 0.1f), 0.01f, Swatch.MetalPlateDark);
                        f.Box(turn * V(0f, 2.35f, 0.98f), turn, V(1.76f, 0.3f, 0.14f), wall);
                        if (face == 0) f.Box(turn * V(0f, 2.32f, 1.056f), turn, V(1.2f, 0.16f, 0.02f), Swatch.ClothRed);
                        if (face == 0) f.Box(turn * V(0f, 2.32f, 1.066f), turn, V(0.9f, 0.05f, 0.012f), Swatch.White);
                    }
                    b.Glass(f.At(turn * new Vector3(0f, 1.6f, 0.98f)), f.rotation * turn, new Vector3(1.76f, 0.8f, 0.04f), Swatch.Glass);
                    b.Barrier(f.At(turn * new Vector3(0f, 1.6f, 0.98f)), f.rotation * turn, new Vector3(1.96f, 0.8f, 0.08f));
                    f.Solid(turn * new Vector3(0f, 0.7f, 0.98f), turn, new Vector3(1.96f, 1.0f, 0.14f));
                    f.Solid(turn * new Vector3(0f, 2.35f, 0.98f), turn, new Vector3(1.96f, 0.3f, 0.14f));
                }
                using (f.Piece(roof))
                {
                    f.Loft(V(0f, 2.5f, 0f), Quaternion.identity, Swatch.MetalLight, roof, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 1.28f, 1.28f, 0.03f, roof), new Hoop(0.03f, 1.3f, 1.3f, 0.04f, PoiTones.Light(roof)), new Hoop(0.2f, 1.3f, 1.3f, 0.04f, roof, PoiTones.Light(roof)), new Hoop(0.23f, 1.24f, 1.24f, 0.03f, PoiTones.Light(roof)), new Hoop(0.23f, 1.14f, 1.14f, 0.03f, roof), new Hoop(0.2f, 1.12f, 1.12f, 0.03f, PoiTones.Dark(roof)) });
                    f.Block(V(-0.5f, 2.84f, -0.4f), V(0.5f, 0.28f, 0.46f), 0.02f, Swatch.MetalLight);
                    f.Louvres(V(-0.5f, 2.84f, -0.168f), Quaternion.identity, new Vector2(0.4f, 0.18f), 4, 0.02f, Swatch.MetalPlate, Swatch.MetalDark);
                    f.Pipe(0.014f, 4, Swatch.MetalDark, true, stackalloc Vector3[] { V(0.8f, 2.7f, -0.8f), V(0.8f, 4.1f, -0.8f) });
                    f.Lathe(V(0f, 2.73f, 0.86f), 8, stackalloc Spin[] { new Spin(0.1f, 0f, Swatch.MetalDark), new Spin(0.1f, 0.05f, Swatch.MetalDark), new Spin(0.075f, 0.05f, Swatch.ClothOrange), new Spin(0.07f, 0.17f, Swatch.ClothOrange), new Spin(0.03f, 0.2f, Swatch.Fire), new Spin(0f, 0.2f, Swatch.Fire) });
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        f.Block(V(-0.5f, 1.31f, 0.98f), V(0.24f, 0.15f, 0.12f), 0.012f, Swatch.ClothBlack);
                        f.Card(V(-0.53f, 1.33f, 0.9135f), PoiShapes.Yaw(180f), 0.12f, 0.06f, Swatch.MetalLight);
                        f.Pipe(0.005f, 4, Swatch.MetalPlate, true, stackalloc Vector3[] { V(-0.41f, 1.38f, 0.98f), V(-0.38f, 1.66f, 0.98f) });
                        f.Mug(V(0.44f, 1.232f, 0.98f), 0.034f, 0.08f, Swatch.ClothRed, 200f);
                    }
                }
                f.Solid(new Vector3(0f, 2.6f, 0f), new Vector3(2.6f, 0.2f, 2.6f));
                f.Solid(new Vector3(0f, 0.08f, 0f), new Vector3(2.2f, 0.26f, 2.2f));
            }
            b.Obstacle(f.origin, 1.2f);
        }

        public static void Barrier(PoiBuild b, Vector3 position, float yaw, float length)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Cancela", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (f.Piece(Swatch.ClothYellow))
                    {
                        f.Block(V(0f, 0.0f, 0f), V(0.5f, 0.2f, 0.5f), 0.025f, Swatch.ConcreteDark);
                        f.Loft(V(0f, 0.08f, 0f), Quaternion.identity, Swatch.MetalDark, Swatch.ClothYellow, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.17f, 0.17f, 0.025f, Swatch.ClothYellow), new Hoop(0.2f, 0.17f, 0.17f, 0.025f, Swatch.ClothYellow, Swatch.Gold), new Hoop(0.2f, 0.172f, 0.172f, 0.025f, Swatch.ClothBlack), new Hoop(0.34f, 0.172f, 0.172f, 0.025f, Swatch.ClothBlack), new Hoop(0.34f, 0.17f, 0.17f, 0.025f, Swatch.ClothYellow), new Hoop(1.02f, 0.17f, 0.17f, 0.025f, Swatch.ClothYellow, Swatch.Gold), new Hoop(1.06f, 0.14f, 0.14f, 0.025f, Swatch.Gold) });
                        f.Panel(V(0f, 0.72f, 0.172f), V(0.24f, 0.34f, 0.02f), 0.022f, 0.006f, Swatch.ClothYellow, Swatch.BrassDark);
                        f.Lathe(V(0f, 1.14f, 0f), 8, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.ClothBlack), new Spin(0.05f, 0.03f, Swatch.ClothBlack), new Spin(0.042f, 0.03f, Swatch.ClothRed), new Spin(0.036f, 0.1f, Swatch.MushroomRed), new Spin(0f, 0.12f, Swatch.MushroomRed) });
                    }
                }
                using (f.Piece(Swatch.White))
                {
                    int stripes = Mathf.Max(3, Mathf.RoundToInt(length / 0.5f));
                    for (int i = 0; i < stripes; i++)
                    {
                        float thick = Mathf.Lerp(0.13f, 0.085f, (i + 0.5f) / stripes);
                        f.Block(V(0.16f + (i + 0.5f) * length / stripes, 1.0f, 0.215f), V(length / stripes - 0.002f, thick, 0.05f), 0.01f, i % 2 == 0 ? Swatch.ClothRed : Swatch.White);
                        if (i % 2 == 1) f.Card(V(0.16f + (i + 0.5f) * length / stripes, 1.0f, 0.2445f), 0.05f, 0.05f, Swatch.ClothRed);
                    }
                    f.Lathe(V(0f, 1.0f, 0.16f), PoiShapes.toFront, 9, stackalloc Spin[] { new Spin(0.12f, 0f, Swatch.MetalDark), new Spin(0.12f, 0.09f, Swatch.MetalPlateDark), new Spin(0.05f, 0.1f, Swatch.MetalLight), new Spin(0f, 0.11f, Swatch.MetalLight) });
                    f.Block(V(-0.24f, 1.0f, 0.215f), V(0.36f, 0.2f, 0.09f), 0.02f, Swatch.MetalDark);
                    f.Block(V(0.06f, 1.0f, 0.215f), V(0.3f, 0.14f, 0.06f), 0.012f, Swatch.MetalPlateDark);
                }
                using (b.Role(PartRole.Embedded))
                {
                    float x = length + 0.05f;
                    Vector3 end = f.At(V(x, 0f, 0.215f));
                    float drop = b.GroundAt(end.x, end.z) - foot.y;
                    using (f.Piece(Swatch.MetalPlateDark))
                    {
                        f.Pipe(0.035f, 6, Swatch.MetalPlateDark, false, stackalloc Vector3[] { V(x, drop - 0.15f, 0.215f), V(x, 0.86f, 0.215f) });
                        for (int side = -1; side <= 1; side += 2) f.Leg(V(x, 0.86f, 0.215f), V(x, 1.04f, 0.215f + side * 0.09f), 0.04f, 0.03f, Swatch.MetalPlateDark);
                    }
                }
            }
        }

        public static void RadarDish(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            using (b.Group("Radar", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Block(V(0f, 0.14f, 0f), V(1.4f, 0.48f, 1.4f), 0.035f, Swatch.ConcreteDark);
                    f.Block(V(0f, 0.42f, 0f), V(0.9f, 0.14f, 0.9f), 0.025f, Swatch.MetalPlateDark);
                }
                f.Lathe(V(0f, 0.48f, 0f), 10, stackalloc Spin[] { new Spin(0.34f, 0f, Swatch.MetalDark), new Spin(0.32f, 0.1f, Swatch.MetalPlateDark), new Spin(0.22f, 0.16f, Swatch.MetalPlate), new Spin(0.18f, 1.7f, Swatch.MetalPlate), new Spin(0.28f, 1.74f, Swatch.MetalDark), new Spin(0.28f, 1.94f, Swatch.MetalPlateDark), new Spin(0.2f, 2.0f, Swatch.MetalDark), new Spin(0.2f, 2.1f, Swatch.MetalDark), new Spin(0f, 2.1f, Swatch.MetalPlate) });
                using (f.Piece(Swatch.MetalPlateDark))
                {
                    f.Block(V(0f, 2.62f, -0.02f), V(0.62f, 0.14f, 0.42f), 0.02f, Swatch.MetalPlateDark);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Shape(V(side * 0.28f, 2.68f, -0.02f), PoiShapes.Yaw(90f), 0.07f, 0.012f, Swatch.MetalPlateDark, stackalloc Vector2[] { new Vector2(-0.2f, 0f), new Vector2(0.2f, 0f), new Vector2(0.1f, 0.44f), new Vector2(-0.1f, 0.44f) });
                        f.Lathe(V(side * 0.3f, 3.03f, -0.02f), PoiShapes.Yaw(side * 90f) * PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.09f, 0f, Swatch.MetalDark), new Spin(0.09f, 0.06f, Swatch.MetalLight), new Spin(0f, 0.065f, Swatch.MetalPlate) });
                    }
                    f.Block(V(0.42f, 1.2f, 0f), V(0.3f, 0.5f, 0.36f), 0.02f, Swatch.ClothOlive);
                    f.Card(V(0.5745f, 1.26f, 0f), PoiShapes.Yaw(90f), 0.2f, 0.14f, Swatch.ClothYellow);
                    f.Pipe(0.022f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { V(0.42f, 1.46f, 0f), V(0.44f, 1.9f, -0.12f), V(0.3f, 2.4f, -0.2f), V(0.1f, 2.72f, -0.24f) });
                    f.Pipe(0.022f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { V(0.42f, 0.98f, 0f), V(0.5f, 0.7f, 0.1f), V(0.52f, 0.36f, 0.3f) });
                }
                Quaternion tilt = PoiShapes.Pitch(-35f);
                ItemFrame g = f.Sub(V(0f, 3.03f, 0.02f), tilt);
                using (g.Piece(Swatch.White))
                {
                    const int sides = 16;
                    g.Staves(V(0f, 0f, 0.06f), PoiShapes.toFront, sides, Swatch.White, Swatch.PlasterWhite, stackalloc Spin[] { new Spin(0.2f, 0f, Swatch.MetalPlateDark), new Spin(0.62f, 0.07f, Swatch.MetalPlate), new Spin(1.04f, 0.22f, Swatch.MetalPlate), new Spin(1.32f, 0.4f, Swatch.MetalPlate), new Spin(1.35f, 0.43f, Swatch.ClothRed), new Spin(1.33f, 0.47f, Swatch.ClothRed), new Spin(1.28f, 0.45f, Swatch.ClothRed), new Spin(1.0f, 0.28f, Swatch.White), new Spin(0.6f, 0.13f, Swatch.White), new Spin(0.2f, 0.07f, Swatch.White), new Spin(0f, 0.065f, Swatch.MetalLight) });
                    for (int i = 0; i < 8; i++)
                    {
                        Quaternion spin = PoiShapes.Roll(i * 45f + 11.25f);
                        g.Pipe(0.026f, 4, Swatch.MetalPlateDark, false, stackalloc Vector3[] { spin * V(0.18f, 0f, 0.02f), spin * V(0.62f, 0f, 0.1f), spin * V(1.04f, 0f, 0.25f), spin * V(1.3f, 0f, 0.42f) });
                    }
                    for (int i = 0; i < 3; i++) g.Pipe(0.018f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { PoiShapes.Roll(i * 120f + 30f) * V(0.98f, 0f, 0.35f), PoiShapes.Roll(i * 120f + 30f) * V(0.05f, 0f, 1.14f) });
                    g.Lathe(V(0f, 0f, 0.92f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.11f, 0f, Swatch.MetalDark), new Spin(0.07f, 0.12f, Swatch.ClothRed), new Spin(0.07f, 0.28f, Swatch.MetalLight), new Spin(0f, 0.3f, Swatch.MetalLight) });
                    g.Block(V(0f, 0f, -0.05f), V(0.5f, 0.3f, 0.16f), 0.02f, Swatch.MetalDark);
                }
                f.Solid(new Vector3(0f, 1.5f, 0f), new Vector3(0.6f, 3f, 0.6f));
            }
            b.Obstacle(foot, 0.9f);
        }

        public static void Generator(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 1.1f, 0.65f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            using (b.Group("Gerador", PartRole.Prop))
            {
                GeneratorBody(f);
                f.Solid(new Vector3(0f, 0.7f, 0f), new Vector3(2.0f, 1.4f, 1.1f));
            }
            b.Obstacle(f.origin, 1.1f);
        }

        public static void GeneratorBody(ItemFrame f)
        {
            const Swatch paint = Swatch.ClothYellow;
            const Swatch shade = Swatch.BrassDark;
            using (f.b.Role(PartRole.Embedded)) f.Block(V(0f, 0.05f, 0f), V(2.2f, 0.2f, 1.3f), 0.025f, Swatch.ConcreteDark);
            using (f.Piece(paint))
            {
                for (int side = -1; side <= 1; side += 2) f.Block(V(0f, 0.2f, side * 0.42f), V(2.08f, 0.12f, 0.12f), 0.014f, Swatch.MetalDark);
                f.Loft(V(0f, 0.25f, 0f), Quaternion.identity, Swatch.MetalDark, paint, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 1.0f, 0.55f, 0.05f, Swatch.ClothBlack), new Hoop(0.14f, 1.0f, 0.55f, 0.05f, Swatch.ClothBlack), new Hoop(0.14f, 0.99f, 0.54f, 0.05f, shade), new Hoop(0.2f, 0.99f, 0.54f, 0.05f, paint, Swatch.Gold), new Hoop(0.98f, 0.99f, 0.54f, 0.05f, paint, Swatch.Gold), new Hoop(1.1f, 0.88f, 0.44f, 0.05f, Swatch.Gold) });
                for (int k = 0; k < 2; k++) f.Louvres(V(-0.22f + k * 0.56f, 0.84f, 0.548f), Quaternion.identity, new Vector2(0.46f, 0.62f), 7, 0.028f, paint, Swatch.Black);
                f.Louvres(V(0.994f, 0.82f, 0f), PoiShapes.Yaw(90f), new Vector2(0.72f, 0.62f), 7, 0.03f, shade, Swatch.Black);
                for (int k = 0; k < 2; k++)
                {
                    f.Panel(V(-0.25f + k * 0.62f, 0.83f, -0.545f), PoiShapes.Yaw(180f), V(0.56f, 0.72f, 0.03f), 0.03f, 0.01f, paint, shade);
                    f.Handle(V(-0.05f + k * 0.22f, 0.83f, -0.552f), PoiShapes.Yaw(180f), 0.14f, true, 0.03f, 0.01f, Swatch.MetalDark);
                }
                f.Block(V(-0.76f, 0.95f, 0.54f), V(0.36f, 0.42f, 0.06f), 0.014f, Swatch.MetalPlateDark);
                f.Card(V(-0.76f, 1.04f, 0.5745f), 0.26f, 0.13f, Swatch.ClothBlack);
                for (int k = 0; k < 2; k++)
                {
                    f.Lathe(V(-0.82f + k * 0.12f, 1.04f, 0.572f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.048f, 0f, Swatch.MetalLight), new Spin(0.044f, 0.014f, Swatch.White), new Spin(0f, 0.014f, Swatch.White) });
                    f.Box(V(-0.815f + k * 0.12f, 1.052f, 0.588f), PoiShapes.Roll(k * 60f - 30f), V(0.008f, 0.04f, 0.006f), Swatch.Red);
                }
                for (int k = 0; k < 3; k++) f.Lathe(V(-0.85f + k * 0.09f, 0.86f, 0.57f), PoiShapes.toFront, 6, stackalloc Spin[] { new Spin(0.026f, 0f, Swatch.ClothBlack), new Spin(0.022f, 0.022f, k == 0 ? Swatch.Red : k == 1 ? Swatch.LeafLight : Swatch.ClothYellow), new Spin(0f, 0.026f, k == 0 ? Swatch.Red : k == 1 ? Swatch.LeafLight : Swatch.ClothYellow) });
                for (int k = 0; k < 5; k++) f.Box(V(-0.84f + k * 0.42f, 0.32f, 0.548f), PoiShapes.Roll(32f), V(0.09f, 0.11f, 0.014f), Swatch.ClothYellow);
                for (int sx = -1; sx <= 1; sx += 2) f.Handle(V(sx * 0.6f, 1.35f, 0f), PoiShapes.toBack, 0.24f, false, 0.07f, 0.018f, Swatch.MetalDark);
                f.Lathe(V(0.7f, 1.33f, -0.25f), 8, stackalloc Spin[] { new Spin(0.13f, 0f, Swatch.MetalDark), new Spin(0.13f, 0.03f, Swatch.MetalPlateDark), new Spin(0.075f, 0.04f, Swatch.MetalDark), new Spin(0.075f, 0.16f, Swatch.MetalDark), new Spin(0.13f, 0.2f, Swatch.Rust), new Spin(0.13f, 0.42f, Swatch.Rust), new Spin(0.075f, 0.46f, Swatch.MetalDark), new Spin(0.075f, 0.62f, Swatch.MetalPlateDark), new Spin(0.06f, 0.62f, Swatch.MetalDark), new Spin(0f, 0.58f, Swatch.Soot) });
                f.Leg(V(0.62f, 1.96f, -0.25f), V(0.76f, 2.08f, -0.25f), new Vector2(0.02f, 0.18f), new Vector2(0.02f, 0.16f), Swatch.MetalPlateDark, PoiShapes.capBoth);
                f.Lathe(V(-0.2f, 1.34f, 0.14f), 8, stackalloc Spin[] { new Spin(0.08f, 0f, Swatch.MetalPlateDark), new Spin(0.075f, 0.04f, Swatch.ClothRed), new Spin(0.06f, 0.07f, Swatch.ClothRed), new Spin(0f, 0.075f, Swatch.MushroomRed) });
                f.Pipe(0.028f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { V(-0.98f, 0.5f, 0.2f), V(-1.1f, 0.46f, 0.22f), V(-1.16f, 0.2f, 0.26f), V(-1.2f, 0.02f, 0.3f), V(-1.24f, -0.12f, 0.34f) });
            }
        }

        public static void FuelTank(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.8f, 2.0f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch dark = PoiTones.Dark(paint);
            using (b.Group("Tanque", PartRole.Prop))
            {
                for (int end = -1; end <= 1; end += 2)
                {
                    using (b.Role(PartRole.Embedded)) f.Shape(V(0f, 0f, end * 1.3f), Quaternion.identity, 0.32f, 0.02f, Swatch.ConcreteDark, stackalloc Vector2[] { new Vector2(-0.78f, -0.1f), new Vector2(0.78f, -0.1f), new Vector2(0.72f, 0.72f), new Vector2(0.62f, 0.76f), new Vector2(0.36f, 0.54f), new Vector2(0f, 0.46f), new Vector2(-0.36f, 0.54f), new Vector2(-0.62f, 0.76f), new Vector2(-0.72f, 0.72f) });
                }
                using (f.Piece(paint))
                {
                    f.Lathe(V(0f, 1.25f, -2.02f), PoiShapes.toFront, 14, stackalloc Spin[]
                    {
                        new Spin(0f, 0f, dark),
                        new Spin(0.3f, 0.02f, dark),
                        new Spin(0.6f, 0.1f, dark),
                        new Spin(0.76f, 0.26f, dark),
                        new Spin(0.78f, 0.34f, paint),
                        new Spin(0.78f, 1.0f, paint),
                        new Spin(0.782f, 1.0f, Swatch.White),
                        new Spin(0.782f, 1.18f, Swatch.White),
                        new Spin(0.78f, 1.18f, paint),
                        new Spin(0.78f, 2.86f, paint),
                        new Spin(0.782f, 2.86f, Swatch.White),
                        new Spin(0.782f, 3.04f, Swatch.White),
                        new Spin(0.78f, 3.04f, paint),
                        new Spin(0.78f, 3.7f, paint),
                        new Spin(0.76f, 3.78f, dark),
                        new Spin(0.6f, 3.94f, dark),
                        new Spin(0.3f, 4.02f, dark),
                        new Spin(0f, 4.04f, dark)
                    });
                    for (int k = -1; k <= 1; k += 2) f.Lathe(V(0f, 1.25f, k * 1.3f - 0.05f), PoiShapes.toFront, 14, stackalloc Spin[] { new Spin(0.77f, 0f, Swatch.MetalDark), new Spin(0.805f, 0f, Swatch.MetalDark), new Spin(0.805f, 0.1f, Swatch.MetalPlateDark), new Spin(0.77f, 0.1f, Swatch.MetalDark) });
                    f.Lathe(V(0f, 1.96f, 0.6f), 10, stackalloc Spin[] { new Spin(0.24f, 0f, dark), new Spin(0.24f, 0.13f, paint), new Spin(0.29f, 0.14f, Swatch.MetalPlateDark), new Spin(0.29f, 0.19f, Swatch.MetalPlateDark), new Spin(0.1f, 0.21f, Swatch.MetalPlate), new Spin(0.05f, 0.22f, Swatch.ClothRed), new Spin(0.05f, 0.28f, Swatch.ClothRed), new Spin(0f, 0.28f, Swatch.ClothRed) });
                    f.Pipe(0.03f, 5, Swatch.MetalLight, false, stackalloc Vector3[] { V(0f, 1.98f, -0.5f), V(0f, 2.24f, -0.5f), V(0.1f, 2.32f, -0.5f), V(0.2f, 2.24f, -0.5f) });
                    for (int side = -1; side <= 1; side += 2) f.Pipe(0.02f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { V(-0.84f, 0.05f, 0.42f + side * 0.17f), V(-0.82f, 1.3f, 0.42f + side * 0.17f), V(-0.5f, 1.98f, 0.42f + side * 0.17f), V(-0.3f, 2.04f, 0.42f + side * 0.17f) });
                    for (int k = 0; k < 5; k++) f.Pipe(0.014f, 4, Swatch.MetalPlate, false, stackalloc Vector3[] { V(-0.838f + k * 0.004f, 0.3f + k * 0.26f, 0.25f), V(-0.838f + k * 0.004f, 0.3f + k * 0.26f, 0.59f) });
                    f.Shape(V(0f, 1.3f, 2.0f), PoiShapes.Roll(45f), 0.03f, 0.004f, Swatch.ClothOrange, stackalloc Vector2[] { new Vector2(-0.17f, -0.17f), new Vector2(0.17f, -0.17f), new Vector2(0.17f, 0.17f), new Vector2(-0.17f, 0.17f) });
                    f.Shape(V(0f, 1.28f, 2.02f), Quaternion.identity, 0.02f, 0f, Swatch.Black, stackalloc Vector2[] { new Vector2(0f, -0.1f), new Vector2(0.07f, -0.04f), new Vector2(0.05f, 0.04f), new Vector2(0f, 0.14f), new Vector2(-0.05f, 0.04f), new Vector2(-0.07f, -0.04f) });
                    f.Pipe(0.045f, 6, Swatch.MetalPlateDark, false, stackalloc Vector3[] { V(0.42f, 0.66f, 1.72f), V(0.44f, 0.46f, 1.92f), V(0.44f, 0.4f, 2.12f), V(0.44f, 0.24f, 2.18f) });
                    f.Lathe(V(0.44f, 0.47f, 2.02f), 8, stackalloc Spin[] { new Spin(0.02f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.1f, Swatch.MetalDark), new Spin(0.09f, 0.1f, Swatch.ClothRed), new Spin(0.09f, 0.12f, Swatch.ClothRed), new Spin(0f, 0.12f, Swatch.TimberRed) });
                }
                f.Solid(new Vector3(0f, 1.1f, 0f), new Vector3(1.6f, 2.2f, 4.0f));
            }
            b.Obstacle(f.origin, 1.6f);
        }

        public static void SawBench(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.6f, 2.0f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Serra", PartRole.Prop))
            {
                for (int k = 0; k < 3; k++)
                {
                    float z = -1.6f + k * 1.6f;
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Leg(V(sx * 0.56f, -0.06f, z), V(sx * 0.48f, 0.88f, z), 0.12f, 0.12f, Swatch.WoodDark);
                    }
                    f.Block(V(0f, 0.34f, z), V(1.0f, 0.1f, 0.07f), 0.012f, Swatch.BarkLight);
                }
                using (f.Piece(Swatch.PlankDark))
                {
                    for (int i = 0; i < 5; i++) f.Block(V(-0.48f + i * 0.24f, 0.92f, 0f), V(0.234f, 0.1f, 3.8f - (i & 1) * 0.03f), 0.012f, (i & 1) == 0 ? Swatch.PlankDark : Swatch.WoodLight);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        f.Block(V(sx * 0.53f, 0.82f, 0f), V(0.06f, 0.14f, 3.6f), 0.012f, Swatch.WoodDark);
                        f.Block(V(sx * 0.4f, 0.995f, 0f), V(0.07f, 0.05f, 3.6f), 0.01f, Swatch.MetalPlateDark);
                        f.Block(V(sx * 0.4f, 1.03f, 0f), V(0.028f, 0.03f, 3.6f), 0.006f, Swatch.MetalLight);
                    }
                }
                using (f.Piece(Swatch.MetalLight))
                {
                    const int teeth = 20;
                    System.Span<Vector2> blade = stackalloc Vector2[teeth * 2];
                    for (int i = 0; i < teeth; i++)
                    {
                        float a0 = i * Mathf.PI * 2f / teeth;
                        float a1 = (i + 0.24f) * Mathf.PI * 2f / teeth;
                        blade[i * 2] = new Vector2(Mathf.Cos(a0) * 0.47f, Mathf.Sin(a0) * 0.47f);
                        blade[i * 2 + 1] = new Vector2(Mathf.Cos(a1) * 0.53f, Mathf.Sin(a1) * 0.53f);
                    }
                    f.Shape(V(0f, 0.98f, 0.4f), PoiShapes.Yaw(90f), 0.022f, 0f, Swatch.MetalLight, blade);
                    for (int side = -1; side <= 1; side += 2) f.Lathe(V(side * 0.011f, 0.98f, 0.4f), PoiShapes.Yaw(side * 90f) * PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.17f, 0f, Swatch.MetalPlateDark), new Spin(0.15f, 0.018f, Swatch.MetalPlateDark), new Spin(0.05f, 0.02f, Swatch.MetalDark), new Spin(0.05f, 0.06f, Swatch.MetalDark), new Spin(0f, 0.06f, Swatch.MetalLight) });
                    f.Pipe(0.026f, 5, Swatch.ClothRed, false, stackalloc Vector3[] { V(-0.36f, 0.98f, 1.02f), V(-0.36f, 1.5f, 1.0f), V(-0.1f, 1.62f, 0.9f), V(0f, 1.62f, 0.78f) });
                    f.Shape(V(0f, 0.98f, 0.4f), PoiShapes.Yaw(-90f), 0.09f, 0.012f, Swatch.ClothRed, stackalloc Vector2[] { new Vector2(0.6f, 0.06f), new Vector2(0.52f, 0.36f), new Vector2(0.3f, 0.58f), new Vector2(0f, 0.66f), new Vector2(0f, 0.57f), new Vector2(0.24f, 0.5f), new Vector2(0.42f, 0.32f), new Vector2(0.5f, 0.06f) });
                }
                using (f.Piece(Swatch.ClothRed))
                {
                    f.Block(V(0.42f, 0.5f, 0.4f), V(0.5f, 0.42f, 0.56f), 0.03f, Swatch.ClothRed);
                    f.Louvres(V(0.674f, 0.5f, 0.4f), PoiShapes.Yaw(90f), new Vector2(0.38f, 0.26f), 4, 0.02f, Swatch.TimberRed, Swatch.Black);
                    f.Lathe(V(0.42f, 0.5f, 0.68f), PoiShapes.toFront, 9, stackalloc Spin[] { new Spin(0.13f, 0f, Swatch.MetalDark), new Spin(0.13f, 0.06f, Swatch.MetalPlateDark), new Spin(0.05f, 0.065f, Swatch.MetalLight), new Spin(0f, 0.07f, Swatch.MetalLight) });
                    f.Block(V(0.21f, 0.74f, 0.4f), PoiShapes.Roll(36f), V(0.12f, 0.6f, 0.16f), 0.02f, Swatch.MetalDark);
                    f.Leg(V(0.42f, 0.0f, 0.4f), V(0.42f, 0.3f, 0.4f), 0.2f, 0.24f, Swatch.MetalDark);
                }
                f.Timber(V(0f, 1.27f, -1.78f), V(0f, 1.27f, -0.14f), 0.235f, 0.22f, 9, Swatch.BarkDark, seed);
                for (int k = 0; k < 2; k++) f.Block(V(0f, 1.035f, -1.5f + k * 1.0f), V(0.7f, 0.08f, 0.16f), 0.012f, Swatch.MetalDark);
                using (b.Role(PartRole.Decor))
                {
                    for (int k = 0; k < 2; k++) f.Block(V(-0.04f + k * 0.03f, 1.065f + k * 0.046f, 1.42f), PoiShapes.Yaw(k * 5f - 2f), V(0.34f, 0.044f, 0.8f), 0.006f, k == 0 ? Swatch.LogEnd : Swatch.PlankLight);
                    using (b.Role(PartRole.Ground)) f.Mottled(V(-0.1f, 0.02f, 0.62f), Quaternion.identity, V(0.36f, 0.16f, 0.4f), 1, 0.12f, seed + 2, Swatch.LogEnd, Swatch.Hay, Swatch.PlankLight);
                    for (int i = 0; i < 9; i++) f.Box(V((PoiGoods.Pick(seed, i) - 0.5f) * 0.6f, 0.978f, 0.7f + PoiGoods.Pick(seed, i + 20) * 0.9f), PoiShapes.Yaw(i * 50f), V(0.07f, 0.016f, 0.03f), i % 2 == 0 ? Swatch.LogEnd : Swatch.Hay);
                }
                f.Solid(new Vector3(0f, 0.6f, 0f), new Vector3(1.2f, 1.2f, 3.8f));
            }
            b.Obstacle(position, 1.2f);
        }

        public static void LogStack(PoiBuild b, Vector3 position, float yaw, float length, int levels)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, levels * 0.3f + 0.3f, length * 0.5f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Toras", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = -1; k <= 1; k += 2)
                    {
                        using (b.Role(PartRole.Embedded)) f.Leg(V(side * (levels * 0.29f + 0.22f), -0.1f, k * length * 0.32f), V(side * (levels * 0.29f + 0.27f), 0.78f, k * length * 0.32f), 0.12f, 0.1f, Swatch.WoodDark);
                    }
                }
                for (int k = -1; k <= 1; k += 2) f.Block(V(0f, 0.02f, k * length * 0.3f), V(levels * 0.58f + 0.4f, 0.1f, 0.16f), 0.014f, Swatch.WoodDark);
                for (int level = 0; level < levels; level++)
                {
                    int count = levels - level + 1;
                    for (int i = 0; i < count; i++)
                    {
                        int roll = level * 9 + i;
                        float x = (i - (count - 1) * 0.5f) * 0.56f;
                        float y = 0.29f + level * 0.46f;
                        float shift = (PoiGoods.Pick(seed, roll) - 0.5f) * 0.22f;
                        float radius = 0.245f + PoiGoods.Pick(seed, roll + 30) * 0.03f;
                        bool flip = PoiGoods.Pick(seed, roll + 60) < 0.5f;
                        Vector3 near = V(x, y, -length * 0.5f + shift);
                        Vector3 far = V(x, y, length * 0.5f + shift);
                        f.Timber(flip ? far : near, flip ? near : far, radius, radius * 0.9f, 9, (i + level) % 2 == 0 ? Swatch.BarkDark : Swatch.BarkLight, seed + roll);
                    }
                }
                f.Solid(new Vector3(0f, levels * 0.25f, 0f), new Vector3((levels + 1) * 0.56f, levels * 0.5f, length));
            }
            b.Obstacle(position, length * 0.4f);
        }

        public static void LumberStack(PoiBuild b, Vector3 position, float yaw)
        {
            float lowest = PoiProps.Lowest(b, position, yaw, 0.7f, 1.6f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Tabuas", PartRole.Prop))
            {
                for (int k = -1; k <= 1; k++)
                {
                    using (b.Role(PartRole.Embedded)) f.Block(V(0f, 0.04f, k * 1.3f), V(1.34f, 0.14f, 0.16f), 0.016f, Swatch.WoodDark);
                }
                using (f.Piece(Swatch.PlankLight))
                {
                    for (int level = 0; level < 5; level++)
                    {
                        float y = 0.145f + level * 0.14f;
                        for (int i = 0; i < 5; i++)
                        {
                            float roll = PoiGoods.Pick(seed, level * 7 + i);
                            Swatch tone = roll < 0.3f ? Swatch.LogEnd : roll < 0.75f ? Swatch.PlankLight : Swatch.WoodLight;
                            f.Block(V(-0.5f + i * 0.25f + (roll - 0.5f) * 0.02f, y + (level == 4 ? (i & 1) * 0.004f : 0f), (PoiGoods.Pick(seed, level * 7 + i + 40) - 0.5f) * 0.14f), PoiShapes.Yaw(level == 4 ? (roll - 0.5f) * 3f : 0f), V(0.226f, 0.07f, 3.0f - PoiGoods.Pick(seed, level * 7 + i + 80) * 0.12f), 0.01f, tone);
                        }
                        if (level == 4) continue;
                        for (int k = -1; k <= 1; k++) f.Box(V(0f, y + 0.07f, k * 1.3f), V(1.3f, 0.07f, 0.06f), Swatch.WoodDark);
                    }
                    for (int k = -1; k <= 1; k += 2)
                    {
                        f.Box(V(0f, 0.749f, k * 0.72f), V(1.27f, 0.012f, 0.05f), Swatch.ClothBlue);
                        for (int side = -1; side <= 1; side += 2) f.Box(V(side * 0.637f, 0.4f, k * 0.72f), V(0.012f, 0.71f, 0.05f), Swatch.ClothBlue);
                    }
                }
                f.Solid(new Vector3(0f, 0.45f, 0f), new Vector3(1.3f, 0.9f, 3.0f));
            }
            b.Obstacle(position, 1.2f);
        }

        public static void WaterTower(PoiBuild b, Vector3 position, float height)
        {
            Vector3 foot = PoiProps.Settle(b, position);
            foot.y = PoiProps.Lowest(b, position, 0f, 1.4f, 1.4f);
            float sink = PoiDecor.RawLowest(b, position, 0f, 1.4f, 1.4f) < foot.y - 0.05f ? 0f : 0.2f;
            var f = new ItemFrame(b, foot, 0f);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Caixa d'agua", PartRole.Structure))
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        using (b.Role(PartRole.Embedded))
                        {
                            f.Stand(V(sx * 1.2f, -sink, sz * 1.2f), V(0.24f, height + sink, 0.24f), 0.025f, Swatch.WoodDark);
                            f.Block(V(sx * 1.2f, 0.06f, sz * 1.2f), V(0.38f, 0.32f, 0.38f), 0.03f, Swatch.ConcreteDark);
                        }
                        for (int k = 0; k < 2; k++) f.Bolt(V(sx * 1.2f + (k == 0 ? sx * 0.12f : 0f), height * 0.5f, sz * 1.2f + (k == 1 ? sz * 0.12f : 0f)), k == 0 ? PoiShapes.Yaw(sx * 90f) * PoiShapes.toFront : PoiShapes.Yaw(sz > 0 ? 0f : 180f) * PoiShapes.toFront, 0.034f, 0.024f, Swatch.MetalDark);
                    }
                }
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = PoiShapes.Yaw(face * 90f);
                    f.Leg(turn * V(-1.2f, 0.4f, 1.335f), turn * V(1.2f, height - 0.5f, 1.335f), new Vector2(0.13f, 0.05f), new Vector2(0.13f, 0.05f), Swatch.WoodDark, PoiShapes.capBoth);
                    f.Leg(turn * V(1.2f, 0.4f, 1.285f), turn * V(-1.2f, height - 0.5f, 1.285f), new Vector2(0.13f, 0.05f), new Vector2(0.13f, 0.05f), Swatch.BarkLight, PoiShapes.capBoth);
                    f.Block(turn * V(0f, height * 0.5f, 1.2f), turn, V(2.3f, 0.12f, 0.08f), 0.014f, Swatch.WoodDark);
                    f.Block(turn * V(0f, height - 0.1f, 1.2f), turn, V(2.72f, 0.18f, 0.12f), 0.018f, Swatch.WoodDark);
                }
                using (f.Piece(Swatch.WoodDark))
                {
                    for (int i = 0; i < 11; i++) f.Block(V((i - 5) * 0.31f, height + 0.05f, 0f), V(0.3f, 0.1f, 3.4f - (i & 1) * 0.05f), 0.014f, (i & 1) == 0 ? Swatch.PlankDark : Swatch.WoodLight);
                }
                using (b.Piece(PartShape.Prism, foot + Vector3.up * height, Quaternion.identity, Swatch.PlankLight))
                {
                    const Swatch hoop = Swatch.MetalDark;
                    f.Staves(V(0f, height + 0.1f, 0f), Quaternion.identity, 22, Swatch.PlankLight, Swatch.PlankDark, stackalloc Spin[]
                    {
                        new Spin(1.5f, 0f, Swatch.RootDark),
                        new Spin(1.56f, 0.04f, Swatch.PlankLight),
                        new Spin(1.565f, 0.3f, Swatch.PlankLight),
                        new Spin(1.6f, 0.3f, hoop),
                        new Spin(1.6f, 0.38f, hoop),
                        new Spin(1.57f, 0.38f, hoop),
                        new Spin(1.575f, 1.0f, Swatch.PlankLight),
                        new Spin(1.61f, 1.0f, hoop),
                        new Spin(1.61f, 1.08f, hoop),
                        new Spin(1.575f, 1.08f, hoop),
                        new Spin(1.565f, 1.76f, Swatch.PlankLight),
                        new Spin(1.6f, 1.76f, hoop),
                        new Spin(1.6f, 1.84f, hoop),
                        new Spin(1.56f, 1.84f, hoop),
                        new Spin(1.55f, 2.42f, Swatch.PlankLight),
                        new Spin(1.4f, 2.42f, Swatch.LogEnd)
                    });
                    for (int k = 0; k < 3; k++) f.Block(V(0f, height + 0.44f + k * 0.72f, 1.6f), V(0.16f, 0.13f, 0.07f), 0.014f, Swatch.MetalPlateDark);
                }
                f.Canopy(V(0f, height + 2.48f, 0f), 11, 1.86f, 0.12f, 1.12f, 0.12f, 4, Swatch.RoofShingle, Swatch.RoofShingleDark, Swatch.WoodDark);
                f.Lathe(V(0f, height + 3.56f, 0f), 7, stackalloc Spin[] { new Spin(0.16f, 0f, Swatch.WoodDark), new Spin(0.12f, 0.1f, Swatch.WoodDark), new Spin(0.03f, 0.14f, Swatch.MetalDark), new Spin(0.02f, 0.5f, Swatch.MetalDark), new Spin(0f, 0.52f, Swatch.MetalPlate) });
                f.Pipe(0.075f, 7, Swatch.MetalPlateDark, false, stackalloc Vector3[] { V(0f, height + 0.05f, 0f), V(0f, 0.5f, 0f), V(0f, 0.34f, 0.12f), V(0f, 0.32f, 0.7f) });
                f.Lathe(V(0f, 0.4f, 0.5f), 8, stackalloc Spin[] { new Spin(0.02f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.12f, Swatch.MetalDark), new Spin(0.12f, 0.12f, Swatch.ClothRed), new Spin(0.12f, 0.15f, Swatch.ClothRed), new Spin(0f, 0.15f, Swatch.TimberRed) });
                using (f.Piece(Swatch.MetalDark))
                {
                    for (int side = -1; side <= 1; side += 2) f.Leg(V(1.46f, 0f, side * 0.2f), V(1.74f, height + 2.7f, side * 0.2f), 0.05f, 0.05f, Swatch.WoodLight);
                    int rungs = Mathf.FloorToInt((height + 2.4f) / 0.36f);
                    for (int k = 0; k < rungs; k++)
                    {
                        float t = (0.3f + k * 0.36f) / (height + 2.7f);
                        f.Box(V(Mathf.Lerp(1.46f, 1.74f, t), 0.3f + k * 0.36f, 0f), V(0.034f, 0.034f, 0.42f), Swatch.WoodLight);
                    }
                }
                b.Collide(foot + Vector3.up * (height + 1.3f), new Vector3(3.2f, 2.6f, 3.2f));
                b.Collide(foot + Vector3.up * (height * 0.5f), new Vector3(2.6f, height, 2.6f));
            }
            b.Obstacle(foot, 1.6f);
            b.MarkRound(foot, 1.8f, Swatch.PlankLight);
        }
    }
}
