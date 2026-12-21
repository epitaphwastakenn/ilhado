using UnityEngine;

namespace Ilhado
{
    public static partial class PoiProps
    {
        public static void Well(PoiBuild b, Vector3 position, Swatch stone, Swatch roof, bool snow)
        {
            Vector3 foot = Settle(b, position);
            foot.y = Lowest(b, position, 0f, 1.0f, 1.0f);
            var f = new ItemFrame(b, foot, 0f);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(stone);
            using (b.Group("Poco", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (b.Piece(PartShape.Prism, foot, Quaternion.identity, stone))
                    {
                        f.Lathe(V(0f, -0.1f, 0f), 14, stackalloc Spin[] { new Spin(0.93f, 0f, PoiTones.Dark(dark)), new Spin(0.93f, 0.94f, PoiTones.Dark(dark)), new Spin(0.68f, 0.94f, dark), new Spin(0.66f, 0.42f, PoiTones.Dark(dark)), new Spin(0f, 0.42f, Swatch.WaterDeep) });
                        for (int row = 0; row < 4; row++)
                        {
                            const int stones = 11;
                            for (int i = 0; i < stones; i++)
                            {
                                float arc = 360f / stones;
                                float start = (i + (row & 1) * 0.5f) * arc + (PoiGoods.Pick(seed, row * 13 + i) - 0.5f) * 5f;
                                float tone = PoiGoods.Pick(seed, row * 13 + i + 60);
                                float grow = (PoiGoods.Pick(seed, row * 13 + i + 120) - 0.5f) * 0.05f;
                                f.Arc(Vector3.zero, start + 0.8f, start + arc - 0.8f, 0.72f, 0.985f + grow, -0.09f + row * 0.236f, 0.13f + row * 0.236f, 0.022f, tone < 0.3f ? dark : tone > 0.82f ? PoiTones.Light(stone) : stone);
                            }
                        }
                    }
                }
                using (b.Piece(PartShape.Prism, foot, Quaternion.identity, dark))
                {
                    for (int i = 0; i < 9; i++) f.Arc(Vector3.zero, i * 40f + 0.7f, (i + 1) * 40f - 0.7f, 0.63f, 1.04f, 0.84f, 0.94f, 0.02f, i % 3 == 0 ? stone : dark);
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Block(V(side * 0.9f, 1.705f, 0f), V(0.14f, 1.71f, 0.14f), 0.016f, Swatch.WoodDark);
                    f.Block(V(side * 0.9f, 0.975f, 0f), V(0.2f, 0.07f, 0.2f), 0.014f, Swatch.MetalDark);
                    for (int face = -1; face <= 1; face += 2)
                    {
                        f.Leg(V(side * 0.9f, 1.98f, face * 0.05f), V(side * 0.9f, 2.13f, face * 0.62f), 0.075f, 0.065f, Swatch.WoodDark);
                        f.Leg(V(side * 0.86f, 1.66f, 0f), V(side * 0.56f, 1.95f, 0f), 0.06f, 0.06f, Swatch.WoodDark);
                    }
                }
                f.Block(V(0f, 1.98f, 0f), V(1.92f, 0.12f, 0.12f), 0.014f, Swatch.WoodDark);
                using (f.Piece(Swatch.WoodLight))
                {
                    f.Lathe(V(-0.8f, 1.7f, 0f), PoiShapes.toRight, 8, stackalloc Spin[] { new Spin(0.075f, 0f, Swatch.WoodLight), new Spin(0.075f, 0.58f, Swatch.WoodLight), new Spin(0.1f, 0.6f, Swatch.Rope), new Spin(0.1f, 0.72f, Swatch.Rope), new Spin(0.085f, 0.74f, Swatch.HayDark), new Spin(0.1f, 0.76f, Swatch.Rope), new Spin(0.1f, 0.94f, Swatch.Rope), new Spin(0.075f, 0.96f, Swatch.WoodLight), new Spin(0.075f, 1.6f, Swatch.WoodLight) });
                    f.Pipe(0.022f, 6, Swatch.MetalDark, true, stackalloc Vector3[] { V(0.95f, 1.7f, 0f), V(1.08f, 1.7f, 0f), V(1.1f, 1.68f, 0.02f), V(1.1f, 1.5f, 0.16f), V(1.12f, 1.48f, 0.175f), V(1.3f, 1.48f, 0.175f) });
                    f.Drum(V(1.17f, 1.48f, 0.175f), PoiShapes.toRight, 0.034f, 0.15f, 7, 0.008f, Swatch.WoodLight);
                }
                using (f.Piece(Swatch.WoodDark))
                {
                    f.Pipe(0.014f, 5, Swatch.Rope, false, stackalloc Vector3[] { V(0f, 1.62f, 0.09f), V(0f, 1.34f, 0.03f), V(0f, 1.3f, 0f) });
                    Bucket(f, V(0f, 1.0f, 0f), 1f);
                }
                using (f.Piece(roof))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Quaternion tilt = Quaternion.Euler(side * 34f, 0f, 0f);
                        Vector3 board = V(0f, 2.3f, side * 0.48f);
                        const int planks = 8;
                        for (int i = 0; i < planks; i++)
                        {
                            float roll = PoiGoods.Pick(seed, 200 + i + side * 9);
                            Swatch tone = i % 2 == 0 ? roof : PoiTones.Dark(roof);
                            f.Block(board + tilt * V((i - (planks - 1) * 0.5f) * 0.288f, (i & 1) * 0.012f, side * (roll - 0.5f) * 0.06f), tilt, V(0.284f, 0.05f, 1.15f), 0.012f, tone);
                        }
                        for (int k = -1; k <= 1; k += 2) f.Block(board + tilt * V(0f, -0.045f, side * k * 0.34f), tilt, V(2.16f, 0.05f, 0.07f), 0.01f, Swatch.WoodDark);
                        for (int end = -1; end <= 1; end += 2) f.Block(V(end * 1.09f, 2.265f, side * 0.45f), tilt, V(0.05f, 0.09f, 1.1f), 0.01f, Swatch.WoodDark);
                    }
                    f.Shape(V(0f, 2.62f, 0f), PoiShapes.Yaw(90f), 2.4f, 0.01f, PoiTones.Dark(roof), stackalloc Vector2[] { new Vector2(-0.12f, -0.07f), new Vector2(0f, 0f), new Vector2(0.12f, -0.07f), new Vector2(0.13f, -0.03f), new Vector2(0f, 0.055f), new Vector2(-0.13f, -0.03f) });
                }
                if (snow)
                {
                    using (b.Role(PartRole.Decor))
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            Quaternion tilt = Quaternion.Euler(side * 34f, 0f, 0f);
                            f.Cushion(V(0f, 2.3f, side * 0.48f) + tilt * V(0f, 0.08f, side * -0.03f), tilt, V(2.2f, 0.13f, 0.98f), 0.06f, Swatch.Snow);
                        }
                    }
                }
                b.Collide(foot + Vector3.up * 0.47f, new Vector3(1.9f, 0.94f, 1.9f));
            }
            b.Obstacle(foot, 1.1f);
        }

        public static void Bucket(ItemFrame f, Vector3 foot, float scale)
        {
            using (f.Sub(foot).Round(Swatch.WoodDark))
            {
                float s = scale;
                f.Staves(foot, Quaternion.identity, 10, Swatch.WoodLight, Swatch.PlankDark, stackalloc Spin[] { new Spin(0.105f * s, 0f, Swatch.RootDark), new Spin(0.11f * s, 0.03f * s, Swatch.WoodLight), new Spin(0.118f * s, 0.03f * s, Swatch.MetalDark), new Spin(0.12f * s, 0.055f * s, Swatch.MetalDark), new Spin(0.115f * s, 0.055f * s, Swatch.MetalDark), new Spin(0.135f * s, 0.15f * s, Swatch.WoodLight), new Spin(0.142f * s, 0.15f * s, Swatch.MetalDark), new Spin(0.145f * s, 0.175f * s, Swatch.MetalDark), new Spin(0.139f * s, 0.175f * s, Swatch.MetalDark), new Spin(0.145f * s, 0.21f * s, Swatch.WoodLight), new Spin(0.125f * s, 0.21f * s, Swatch.LogEnd), new Spin(0.118f * s, 0.16f * s, Swatch.RootDark), new Spin(0f, 0.16f * s, Swatch.WaterDeep) });
                f.Pipe(0.008f * s, 4, Swatch.MetalDark, false, stackalloc Vector3[] { foot + V(-0.142f, 0.19f, 0f) * s, foot + V(-0.12f, 0.28f, 0f) * s, foot + V(0f, 0.33f, 0f) * s, foot + V(0.12f, 0.28f, 0f) * s, foot + V(0.142f, 0.19f, 0f) * s });
            }
        }

        public static void Fountain(PoiBuild b, Vector3 position)
        {
            Vector3 foot = Settle(b, position);
            foot.y = Lowest(b, position, 0f, 2.2f, 2.2f);
            var f = new ItemFrame(b, foot, 0f);
            b.Skip(1);
            const Swatch stone = Swatch.StoneBlock;
            const Swatch dark = Swatch.StoneBlockDark;
            using (b.Group("Chafariz", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (b.Piece(PartShape.Prism, foot, Quaternion.identity, stone))
                    {
                        f.Lathe(V(0f, -0.1f, 0f), 20, stackalloc Spin[] { new Spin(2.3f, 0f, Swatch.SlateDark), new Spin(2.3f, 0.2f, dark), new Spin(2.12f, 0.22f, dark), new Spin(2.1f, 0.7f, Swatch.SlateDark) });
                        for (int row = 0; row < 2; row++)
                        {
                            const int stones = 20;
                            for (int i = 0; i < stones; i++)
                            {
                                float arc = 360f / stones;
                                float start = (i + row * 0.5f) * arc;
                                f.Arc(Vector3.zero, start + 0.5f, start + arc - 0.5f, 1.9f, 2.19f, 0.1f + row * 0.24f, 0.33f + row * 0.24f, 0.02f, (i * 5 + row * 3) % 7 < 2 ? dark : (i + row) % 5 == 0 ? Swatch.RockLight : stone);
                            }
                        }
                    }
                }
                using (b.Piece(PartShape.Prism, foot, Quaternion.identity, dark))
                {
                    for (int i = 0; i < 12; i++) f.Arc(Vector3.zero, i * 30f + 0.4f, (i + 1) * 30f - 0.4f, 1.84f, 2.28f, 0.57f, 0.67f, 0.03f, i % 4 == 0 ? Swatch.RockLight : stone);
                }
                using (b.Role(PartRole.Floor)) f.Lathe(V(0f, -0.1f, 0f), 16, stackalloc Spin[] { new Spin(1.92f, 0f, dark), new Spin(1.92f, 0.22f, dark), new Spin(0f, 0.22f, dark) });
                using (b.Piece(PartShape.Prism, foot, Quaternion.identity, Swatch.WaterShallow))
                {
                    f.Lathe(V(0f, 0.12f, 0f), 18, stackalloc Spin[] { new Spin(1.9f, 0f, Swatch.WaterDeep), new Spin(1.9f, 0.3f, Swatch.WaterDeep), new Spin(1.78f, 0.3f, Swatch.WaterDeep), new Spin(1.5f, 0.3f, Swatch.WaterShallow), new Spin(1.44f, 0.306f, Swatch.IceDark), new Spin(1.38f, 0.3f, Swatch.IceDark), new Spin(1.08f, 0.3f, Swatch.WaterShallow), new Spin(1.03f, 0.308f, Swatch.Ice), new Spin(0.96f, 0.3f, Swatch.IceDark), new Spin(0f, 0.3f, Swatch.WaterShallow) });
                }
                f.Lathe(V(0f, 0.36f, 0f), 10, stackalloc Spin[]
                {
                    new Spin(0.52f, 0f, dark),
                    new Spin(0.52f, 0.16f, dark),
                    new Spin(0.44f, 0.2f, stone),
                    new Spin(0.28f, 0.28f, stone),
                    new Spin(0.24f, 0.5f, stone),
                    new Spin(0.32f, 0.66f, Swatch.RockLight),
                    new Spin(0.22f, 0.82f, stone),
                    new Spin(0.2f, 1.02f, stone),
                    new Spin(0.34f, 1.08f, dark),
                    new Spin(0.34f, 1.14f, stone),
                    new Spin(0.5f, 1.2f, dark),
                    new Spin(0.8f, 1.32f, stone),
                    new Spin(0.92f, 1.4f, stone),
                    new Spin(0.94f, 1.46f, Swatch.RockLight),
                    new Spin(0.84f, 1.46f, Swatch.RockLight),
                    new Spin(0.78f, 1.38f, dark),
                    new Spin(0.76f, 1.4f, Swatch.WaterDeep),
                    new Spin(0.6f, 1.4f, Swatch.WaterShallow),
                    new Spin(0.54f, 1.408f, Swatch.Ice),
                    new Spin(0.46f, 1.4f, Swatch.IceDark),
                    new Spin(0f, 1.4f, Swatch.WaterShallow)
                });
                f.Lathe(V(0f, 1.74f, 0f), 8, stackalloc Spin[] { new Spin(0.17f, 0f, dark), new Spin(0.15f, 0.08f, stone), new Spin(0.07f, 0.16f, stone), new Spin(0.1f, 0.3f, Swatch.RockLight), new Spin(0.06f, 0.38f, stone), new Spin(0.15f, 0.5f, stone), new Spin(0.16f, 0.58f, Swatch.RockLight), new Spin(0.09f, 0.68f, stone), new Spin(0.03f, 0.76f, dark), new Spin(0f, 0.76f, dark) });
                using (b.Role(PartRole.Decor))
                {
                    using (b.Piece(PartShape.Prism, foot, Quaternion.identity, Swatch.Ice))
                    {
                        for (int i = 0; i < 8; i++)
                        {
                            Quaternion turn = PoiShapes.Yaw(i * 45f + 22f);
                            Stream(f, turn, 0.9f, 1.8f, 1.12f, 0.42f, 0.055f);
                            if (i % 2 == 0) Stream(f, turn * PoiShapes.Yaw(20f), 0.02f, 2.46f, 0.52f, 1.76f, 0.036f);
                        }
                    }
                }
                b.Collide(foot + Vector3.up * 0.35f, new Vector3(4.4f, 0.7f, 4.4f));
            }
            b.Obstacle(foot, 2.3f);
        }

        static void Stream(
            ItemFrame f,
            Quaternion turn,
            float from,
            float top,
            float reach,
            float low,
            float width)
        {
            const int steps = 5;
            Vector3 last = turn * V(0f, top, from);
            bool jet = top > 2f;
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                float y = jet ? top + 0.42f * t - (0.42f + top - low) * t * t : Mathf.Lerp(top + 0.02f, low, t * t);
                Vector3 point = turn * V(0f, y, Mathf.Lerp(from, reach, jet ? t : Mathf.Sqrt(t)));
                float w = width * (1f - t * 0.3f);
                f.Leg(last, point, new Vector2(w, w * 0.6f), new Vector2(w * 0.94f, w * 0.56f), i % 2 == 0 ? Swatch.Ice : Swatch.Glass, PoiShapes.capNone);
                last = point;
            }
            f.Lathe(last, 6, stackalloc Spin[] { new Spin(width * 2.6f, -0.01f, Swatch.White), new Spin(width * 1.5f, 0.022f, Swatch.White), new Spin(0f, 0.012f, Swatch.Ice) });
        }

        public static void Outhouse(PoiBuild b, Vector3 position, float yaw, Swatch wall, Swatch roof)
        {
            float lowest = Lowest(b, position, yaw, 0.7f, 0.7f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch dark = PoiTones.Dark(wall);
            Swatch light = PoiTones.Light(wall);
            using (b.Group("Casinha", PartRole.Structure))
            {
                using (b.Role(PartRole.Foundation)) f.Block(V(0f, 0.05f, 0f), V(1.4f, 0.22f, 1.4f), 0.03f, Swatch.StoneBlockDark);
                using (f.Piece(wall))
                {
                    const int boards = 6;
                    for (int i = 0; i < boards; i++)
                    {
                        Swatch tone = i % 3 == 1 ? dark : i % 3 == 2 ? light : wall;
                        float x = (i - (boards - 1) * 0.5f) * 0.217f;
                        f.Box(V(x, 1.17f, -0.6f + (i & 1) * 0.008f), V(0.212f, 2.1f, 0.05f), tone);
                        float z = 0.015f + (i - (boards - 1) * 0.5f) * 0.205f;
                        float top = 2.345f + 0.2126f * (z - 0.05f);
                        for (int side = -1; side <= 1; side += 2) f.Box(V(side * (0.62f - (i & 1) * 0.008f), (0.15f + top) * 0.5f, z), V(0.05f, top - 0.15f, 0.2f), i % 3 == 0 ? light : i % 3 == 1 ? wall : dark);
                    }
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * 0.61f, 1.295f, 0.62f), V(0.12f, 2.28f, 0.12f), 0.012f, Swatch.WoodDark);
                        f.Block(V(side * 0.61f, 1.17f, -0.62f), V(0.1f, 2.06f, 0.1f), 0.012f, Swatch.WoodDark);
                    }
                    f.Block(V(0f, 2.31f, 0.62f), V(1.12f, 0.24f, 0.1f), 0.012f, Swatch.WoodDark);
                }
                using (f.Piece(Swatch.WoodLight))
                {
                    f.Box(V(0f, 1.17f, 0.6f), V(1.08f, 2.0f, 0.02f), Swatch.ClothBlack);
                    for (int i = 0; i < 5; i++) f.Box(V((i - 2) * 0.206f, 1.17f, 0.632f), V(0.2f, 1.96f, 0.04f), (i & 1) == 0 ? Swatch.PlankLight : Swatch.WoodLight);
                    for (int k = 0; k < 2; k++) f.Block(V(0f, 0.5f + k * 1.34f, 0.664f), V(0.98f, 0.13f, 0.034f), 0.008f, Swatch.WoodDark);
                    f.Leg(V(-0.42f, 0.58f, 0.662f), V(0.42f, 1.76f, 0.662f), new Vector2(0.11f, 0.03f), new Vector2(0.11f, 0.03f), Swatch.WoodDark, PoiShapes.capNone);
                    System.Span<Vector2> moon = stackalloc Vector2[14];
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = (60f + i * 240f / 7f) * Mathf.Deg2Rad;
                        moon[i] = new Vector2(Mathf.Cos(angle) * 0.11f, Mathf.Sin(angle) * 0.11f);
                    }
                    for (int i = 0; i < 6; i++)
                    {
                        float angle = (294f - (i + 0.5f) * 228f / 6f) * Mathf.Deg2Rad;
                        moon[8 + i] = new Vector2(0.055f + Mathf.Cos(angle) * 0.085f, Mathf.Sin(angle) * 0.085f);
                    }
                    f.Shape(V(0f, 2.02f, 0.655f), Quaternion.identity, 0.008f, 0f, Swatch.Black, moon);
                    for (int k = 0; k < 2; k++)
                    {
                        f.Block(V(-0.38f, 0.5f + k * 1.34f, 0.686f), V(0.26f, 0.05f, 0.012f), 0.004f, Swatch.MetalDark);
                        f.Drum(V(-0.525f, 0.45f + k * 1.34f, 0.68f), 0.02f, 0.1f, 6, 0.004f, Swatch.MetalDark);
                    }
                    f.Handle(V(0.41f, 1.15f, 0.652f), 0.18f, true, 0.045f, 0.014f, Swatch.MetalDark);
                }
                using (f.Piece(roof))
                {
                    Quaternion slope = Quaternion.Euler(-12f, 0f, 0f);
                    Vector3 plate = V(0f, 2.42f, 0.05f);
                    for (int row = 0; row < 5; row++)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            float x = (i - 2.5f + (row & 1) * 0.5f) * 0.27f;
                            float width = 0.262f;
                            if ((row & 1) == 1 && i == 5) continue;
                            f.Block(plate + slope * V(x, 0.018f - row * 0.004f, -0.68f + row * 0.34f), slope * PoiShapes.Pitch(3f), V(width, 0.045f, 0.4f), 0.01f, (i * 3 + row) % 4 == 0 ? PoiTones.Light(roof) : (i + row) % 3 == 0 ? PoiTones.Dark(roof) : roof);
                        }
                    }
                    for (int side = -1; side <= 1; side += 2) f.Block(plate + slope * V(side * 0.8f, 0f, 0f), slope, V(0.05f, 0.11f, 1.74f), 0.01f, Swatch.WoodDark);
                    f.Block(plate + slope * V(0f, -0.04f, 0f), slope, V(1.56f, 0.04f, 1.66f), 0.006f, Swatch.PlankDark);
                }
                f.Pipe(0.045f, 7, Swatch.MetalPlateDark, true, stackalloc Vector3[] { V(0.5f, 1.4f, -0.68f), V(0.5f, 2.72f, -0.68f) });
                f.Lathe(V(0.5f, 2.74f, -0.68f), 7, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.09f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.07f, Swatch.MetalPlate), new Spin(0f, 0.075f, Swatch.MetalPlate) });
                f.Block(V(0.5f, 1.9f, -0.655f), V(0.14f, 0.05f, 0.08f), 0.008f, Swatch.MetalDark);
                if (b.biome == Biome.Tundra)
                {
                    using (b.Role(PartRole.Decor)) f.Cushion(V(0f, 2.525f, 0.04f), Quaternion.Euler(-12f, 0f, 0f), V(1.5f, 0.15f, 1.56f), 0.07f, Swatch.Snow);
                }
                f.Solid(new Vector3(0f, 1.2f, 0f), new Vector3(1.3f, 2.4f, 1.3f));
            }
            b.Obstacle(position, 0.9f);
        }

        public static void TrashCan(PoiBuild b, Vector3 position)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, 0f);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Lixeira", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (b.Piece(PartShape.Prism, foot, Quaternion.identity, Swatch.PaintGreen))
                    {
                        f.Lathe(V(0f, -0.03f, 0f), 10, stackalloc Spin[] { new Spin(0.23f, 0f, Swatch.MetalDark), new Spin(0.24f, 0.07f, Swatch.MetalPlateDark), new Spin(0.2f, 0.09f, Swatch.MetalDark), new Spin(0.215f, 0.76f, Swatch.ClothBlack) });
                        const int slats = 12;
                        for (int i = 0; i < slats; i++)
                        {
                            Quaternion turn = PoiShapes.Yaw(i * 360f / slats);
                            f.Leg(turn * V(0f, 0.05f, 0.232f), turn * V(0f, 0.79f, 0.268f), new Vector2(0.094f, 0.024f), new Vector2(0.108f, 0.024f), i % 2 == 0 ? Swatch.PaintGreen : Swatch.RoofGreen, PoiShapes.capHigh);
                        }
                        for (int k = 0; k < 2; k++) f.Lathe(V(0f, 0.17f + k * 0.42f, 0f), 12, stackalloc Spin[] { new Spin(0.24f + k * 0.02f, 0f, Swatch.MetalDark), new Spin(0.266f + k * 0.022f, 0.004f, Swatch.MetalDark), new Spin(0.268f + k * 0.022f, 0.045f, Swatch.MetalPlateDark), new Spin(0.24f + k * 0.02f, 0.05f, Swatch.MetalDark) });
                    }
                }
                using (b.Piece(PartShape.Prism, foot, Quaternion.identity, Swatch.MetalDark))
                {
                    f.Lathe(V(0f, 0.77f, 0f), 12, stackalloc Spin[] { new Spin(0.27f, 0f, Swatch.MetalDark), new Spin(0.3f, 0.016f, Swatch.MetalDark), new Spin(0.3f, 0.056f, Swatch.MetalPlateDark), new Spin(0.275f, 0.08f, Swatch.MetalPlate), new Spin(0.215f, 0.08f, Swatch.MetalPlateDark), new Spin(0.2f, 0.0f, Swatch.ClothBlack), new Spin(0f, -0.02f, Swatch.ClothBlack) });
                    for (int i = 0; i < 5; i++)
                    {
                        float angle = i * 1.3f + PoiGoods.Pick(seed, i);
                        Vector3 spot = V(Mathf.Cos(angle) * 0.1f, 0.78f + PoiGoods.Pick(seed, i + 9) * 0.04f, Mathf.Sin(angle) * 0.1f);
                        if (i == 0) f.Bottle(spot - V(0f, 0.03f, 0f), 0.034f, 0.2f, Swatch.PaintGreen, Swatch.Paper, Swatch.Gold);
                        else f.Lump(spot, Quaternion.Euler(i * 50f, i * 30f, 0f), V(0.075f, 0.055f, 0.065f), 0, 0.2f, seed + i, i % 2 == 0 ? Swatch.Paper : i == 1 ? Swatch.LogEnd : Swatch.ClothBlue);
                    }
                }
                b.Collide(foot + Vector3.up * 0.42f, new Vector3(0.56f, 0.84f, 0.56f));
            }
        }

        public static void Mailbox(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            Swatch paint = b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.MetalLight);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Caixa de correio", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Stand(V(0f, -0.1f, 0f), V(0.1f, 1.13f, 0.1f), 0.014f, Swatch.WoodDark);
                    f.Lump(V(0f, 0.0f, 0f), Quaternion.identity, V(0.18f, 0.07f, 0.17f), 1, 0.15f, seed, b.biome == Biome.Desert ? Swatch.SandstoneDark : b.biome == Biome.Tundra ? Swatch.SnowMid : Swatch.Soil);
                }
                f.Block(V(0f, 1.04f, 0.05f), V(0.2f, 0.04f, 0.42f), 0.01f, Swatch.WoodLight);
                f.Leg(V(0f, 0.8f, 0.04f), V(0f, 1.03f, 0.2f), 0.05f, 0.05f, Swatch.WoodDark);
                using (f.Piece(paint))
                {
                    System.Span<Vector2> arch = stackalloc Vector2[9];
                    arch[0] = new Vector2(-0.12f, 0f);
                    arch[1] = new Vector2(0.12f, 0f);
                    for (int i = 0; i < 7; i++) arch[2 + i] = new Vector2(Mathf.Cos(i * Mathf.PI / 6f) * 0.12f, 0.12f + Mathf.Sin(i * Mathf.PI / 6f) * 0.12f);
                    f.Shape(V(0f, 1.06f, 0.04f), Quaternion.identity, 0.46f, 0.006f, paint, arch);
                    for (int i = 0; i < 9; i++) arch[i] = new Vector2(arch[i].x * 1.1f, arch[i].y * 1.05f - 0.004f);
                    f.Shape(V(0f, 1.06f, 0.28f), Quaternion.identity, 0.03f, 0.008f, PoiTones.Light(paint), arch);
                    f.Shape(V(0f, 1.06f, -0.185f), Quaternion.identity, 0.02f, 0.006f, PoiTones.Dark(paint), arch);
                    f.Handle(V(0f, 1.245f, 0.295f), 0.06f, false, 0.022f, 0.008f, Swatch.MetalPlate);
                    f.Card(V(0f, 1.15f, 0.299f), 0.11f, 0.05f, Swatch.White);
                    for (int i = 0; i < 2; i++) f.Card(V(-0.022f + i * 0.044f, 1.15f, 0.303f), 0.016f, 0.034f, Swatch.Black);
                    f.Bolt(V(0.122f, 1.17f, 0.14f), PoiShapes.Yaw(90f) * PoiShapes.toFront, 0.018f, 0.014f, Swatch.MetalPlate);
                    f.Box(V(0.139f, 1.27f, 0.14f), V(0.012f, 0.24f, 0.024f), Swatch.ClothRed);
                    f.Box(V(0.139f, 1.355f, 0.1f), V(0.013f, 0.075f, 0.1f), Swatch.ClothRed);
                    f.Card(V(0.128f, 1.13f, -0.02f), PoiShapes.Yaw(90f), 0.18f, 0.03f, paint == Swatch.MetalLight ? Swatch.ClothBlue : Swatch.White);
                }
            }
        }

        public static void Scarecrow(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch shirt = b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.Denim);
            Swatch other = b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.Denim);
            b.Skip(3);
            if (other == shirt) other = shirt == Swatch.ClothRed ? Swatch.Denim : Swatch.ClothRed;
            Swatch dark = PoiTones.Dark(shirt);
            using (b.Group("Espantalho", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Timber(V(0f, -0.2f, 0f), V(0f, 1.72f, 0f), 0.05f, 0.042f, 7, Swatch.WoodDark, seed);
                f.Timber(V(-0.86f, 1.44f, 0f), V(0.86f, 1.47f, 0f), 0.036f, 0.032f, 6, Swatch.WoodDark, seed + 1);
                using (f.Piece(shirt))
                {
                    f.Loft(V(0f, 0.92f, 0f), Quaternion.identity, dark, shirt, PoiShapes.capBoth, stackalloc Hoop[]
                    {
                        new Hoop(0f, 0.31f, 0.16f, 0.05f, dark),
                        new Hoop(0.05f, 0.29f, 0.15f, 0.05f, dark),
                        new Hoop(0.3f, 0.26f, 0.15f, 0.05f, shirt, dark),
                        new Hoop(0.52f, 0.29f, 0.15f, 0.05f, shirt, dark),
                        new Hoop(0.63f, 0.22f, 0.12f, 0.05f, shirt, PoiTones.Light(shirt)),
                        new Hoop(0.68f, 0.09f, 0.09f, 0.03f, PoiTones.Light(shirt))
                    });
                    for (int i = 0; i < 4; i++) f.Bolt(V(0f, 1.06f + i * 0.12f, 0.148f), PoiShapes.toFront, 0.018f, 0.012f, Swatch.White);
                    f.Card(V(0.15f, 1.12f, 0.158f), PoiShapes.Roll(12f), 0.13f, 0.12f, other);
                    for (int i = 0; i < 4; i++) f.Card(V(0.15f, 1.12f, 0.1615f) + PoiShapes.Roll(12f + i * 90f) * V(0f, 0.062f, 0f), PoiShapes.Roll(12f + i * 90f), 0.014f, 0.03f, Swatch.Canvas);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Quaternion turn = PoiShapes.Roll(side * -86f);
                        f.Loft(V(side * 0.2f, 1.45f, 0f), turn, shirt, dark, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.13f, 0.12f, 0.04f, shirt), new Hoop(0.14f, 0.12f, 0.1f, 0.036f, shirt, dark), new Hoop(0.4f, 0.13f, 0.1f, 0.036f, shirt, dark), new Hoop(0.44f, 0.12f, 0.095f, 0.034f, other), new Hoop(0.5f, 0.125f, 0.1f, 0.034f, other) });
                        for (int i = 0; i < 9; i++) PoiCrops.Straw(f, V(side * 0.69f, 1.47f, 0f), V(side * (0.14f + PoiGoods.Pick(seed, i) * 0.08f), (PoiGoods.Pick(seed, i + 20) - 0.72f) * 0.2f, (PoiGoods.Pick(seed, i + 40) - 0.5f) * 0.2f), 0.034f, i % 3 == 0 ? Swatch.DuneLight : i % 3 == 1 ? Swatch.Hay : Swatch.HayDark);
                        f.Loft(V(side * 0.14f, 0.98f, 0f), PoiShapes.Roll(180f - side * 5f), other, PoiTones.Dark(other), PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.15f, 0.13f, 0.04f, other), new Hoop(0.24f, 0.115f, 0.105f, 0.034f, other, PoiTones.Dark(other)), new Hoop(0.5f, 0.125f, 0.115f, 0.036f, other, PoiTones.Dark(other)), new Hoop(0.54f, 0.13f, 0.12f, 0.036f, PoiTones.Dark(other)) });
                        for (int i = 0; i < 7; i++) PoiCrops.Straw(f, V(side * 0.18f, 0.47f, 0f), V((PoiGoods.Pick(seed, i + 60) - 0.5f) * 0.2f, -0.12f - PoiGoods.Pick(seed, i + 70) * 0.08f, (PoiGoods.Pick(seed, i + 80) - 0.5f) * 0.2f), 0.034f, i % 2 == 0 ? Swatch.Hay : Swatch.HayDark);
                    }
                    f.Block(V(0f, 0.965f, 0f), V(0.62f, 0.05f, 0.32f), 0.02f, Swatch.Leather);
                    f.Block(V(0f, 0.965f, 0.162f), V(0.08f, 0.066f, 0.02f), 0.006f, Swatch.Brass);
                }
                using (f.Piece(Swatch.Rope))
                {
                    f.Lathe(V(0f, 1.56f, 0f), 9, stackalloc Spin[] { new Spin(0.13f, 0f, Swatch.AdobeDark), new Spin(0.085f, 0.055f, Swatch.Rope), new Spin(0.09f, 0.075f, Swatch.Leather), new Spin(0.09f, 0.1f, Swatch.Leather), new Spin(0.16f, 0.15f, Swatch.AdobeDark), new Spin(0.2f, 0.26f, Swatch.Rope), new Spin(0.19f, 0.36f, Swatch.Rope), new Spin(0.12f, 0.45f, Swatch.Canvas), new Spin(0f, 0.47f, Swatch.Canvas) });
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int k = -1; k <= 1; k += 2) f.Box(V(side * 0.072f, 1.845f, 0.182f), PoiShapes.Roll(k * 45f), V(0.075f, 0.016f, 0.016f), Swatch.Black);
                    }
                    f.Leg(V(0f, 1.79f, 0.17f), V(0f, 1.775f, 0.29f), 0.05f, 0.012f, Swatch.ClothOrange);
                    f.Box(V(0f, 1.722f, 0.17f), V(0.16f, 0.012f, 0.02f), Swatch.Black);
                    for (int i = 0; i < 5; i++) f.Box(V(-0.064f + i * 0.032f, 1.722f, 0.174f), V(0.01f, 0.036f, 0.018f), Swatch.Black);
                    ItemFrame g = f.Sub(V(0f, 1.95f, -0.01f), Quaternion.Euler(-6f, 0f, 5f));
                    g.Staves(Vector3.zero, Quaternion.identity, 12, Swatch.Hay, Swatch.HayDark, stackalloc Spin[] { new Spin(0.12f, 0.01f, Swatch.HayDark), new Spin(0.27f, -0.012f, Swatch.HayDark), new Spin(0.37f, -0.05f, Swatch.HayDark), new Spin(0.385f, -0.036f, Swatch.DuneLight), new Spin(0.28f, 0.022f, Swatch.Hay), new Spin(0.185f, 0.034f, Swatch.Hay), new Spin(0.188f, 0.034f, Swatch.ClothRed), new Spin(0.184f, 0.075f, Swatch.ClothRed), new Spin(0.18f, 0.075f, Swatch.ClothRed), new Spin(0.15f, 0.2f, Swatch.Hay), new Spin(0.1f, 0.235f, Swatch.Hay), new Spin(0f, 0.21f, Swatch.HayDark) });
                    for (int i = 0; i < 10; i++)
                    {
                        float angle = i * 0.63f;
                        PoiCrops.Straw(f, V(Mathf.Cos(angle) * 0.09f, 1.63f, Mathf.Sin(angle) * 0.09f), V(Mathf.Cos(angle) * 0.12f, -0.07f, Mathf.Sin(angle) * 0.12f), 0.03f, i % 2 == 0 ? Swatch.Hay : Swatch.DuneLight);
                    }
                }
                using (b.Role(PartRole.Decor)) Crow(f, V(-0.52f, 1.56f, 0f), 35f);
            }
            b.Obstacle(foot, 0.4f);
        }

        public static void Crow(ItemFrame f, Vector3 foot, float yaw)
        {
            ItemFrame g = f.Sub(foot, PoiShapes.Yaw(yaw));
            using (g.Piece(Swatch.ClothBlack))
            {
                g.Lump(V(0f, 0.1f, 0f), PoiShapes.Pitch(-28f), V(0.06f, 0.062f, 0.115f), 1, 0.05f, 3, Swatch.ClothBlack);
                g.Ball(V(0f, 0.2f, 0.08f), V(0.045f, 0.045f, 0.05f), 1, Swatch.ClothBlack);
                g.Leg(V(0f, 0.198f, 0.115f), V(0f, 0.185f, 0.19f), 0.03f, 0.008f, Swatch.ClothOrange);
                g.Leg(V(0f, 0.07f, -0.08f), V(0f, 0.01f, -0.24f), new Vector2(0.07f, 0.022f), new Vector2(0.09f, 0.012f), Swatch.MetalDark, PoiShapes.capBoth);
                for (int side = -1; side <= 1; side += 2)
                {
                    g.Box(V(side * 0.041f, 0.212f, 0.098f), V(0.012f, 0.014f, 0.014f), Swatch.White);
                    g.Leg(V(side * 0.056f, 0.13f, 0.05f), V(side * 0.05f, 0.05f, -0.15f), new Vector2(0.016f, 0.09f), new Vector2(0.012f, 0.03f), Swatch.MetalDark, PoiShapes.capBoth);
                    g.Leg(V(side * 0.025f, -0.02f, 0.01f), V(side * 0.025f, 0.05f, 0f), 0.012f, 0.012f, Swatch.ClothOrange);
                }
            }
        }

        public static void CropRows(PoiBuild b, Vector3 center, float yaw, float width, float depth, int crop)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            int rows = Mathf.Max(1, Mathf.FloorToInt(width / 1.1f));
            using (b.Group("Plantacao", PartRole.Vegetation))
            {
                for (int r = 0; r < rows; r++)
                {
                    float x = -width * 0.5f + (r + 0.5f) * width / rows;
                    PoiCrops.Ridge(b, center + rotation * new Vector3(x, 0f, 0f), rotation, depth, true, true);
                    int count = Mathf.Max(1, Mathf.FloorToInt(depth / 0.55f));
                    for (int i = 0; i < count; i++)
                    {
                        float z = -depth * 0.5f + (i + 0.5f) * depth / count;
                        Vector3 p = center + rotation * new Vector3(x, 0f, z);
                        p.y = b.GroundAt(p.x, p.z) + 0.14f;
                        var f = new ItemFrame(b, p, rotation);
                        int seed = PoiGoods.Seed(b, p);
                        using (f.Piece(Swatch.CropGreen))
                        {
                            if (crop == 1) PoiCrops.Corn(f, 1.55f, seed);
                            else if (crop == 2) PoiCrops.PumpkinVine(f, depth / count, seed, (i + r) % 2 == 0);
                            else PoiCrops.Cabbage(f, 1.05f, seed, b.biome == Biome.Tundra);
                        }
                        if (crop != 1) b.Skip(1);
                    }
                }
            }
        }

        public static void Haystack(PoiBuild b, Vector3 position)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, 0f);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Palheiro", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    using (b.Piece(PartShape.Prism, foot, Quaternion.identity, Swatch.Hay))
                    {
                        f.Staves(V(0f, -0.15f, 0f), Quaternion.identity, 13, Swatch.Hay, Swatch.HayDark, stackalloc Spin[]
                        {
                            new Spin(1.2f, 0f, Swatch.BrassDark),
                            new Spin(1.28f, 0.34f, Swatch.HayDark),
                            new Spin(1.25f, 0.72f, Swatch.Hay),
                            new Spin(1.15f, 0.76f, Swatch.BrassDark),
                            new Spin(1.17f, 1.12f, Swatch.Hay),
                            new Spin(1.04f, 1.3f, Swatch.Hay),
                            new Spin(0.96f, 1.32f, Swatch.BrassDark),
                            new Spin(0.86f, 1.68f, Swatch.Hay),
                            new Spin(0.7f, 1.72f, Swatch.BrassDark),
                            new Spin(0.54f, 2.06f, Swatch.Hay),
                            new Spin(0.36f, 2.1f, Swatch.BrassDark),
                            new Spin(0.12f, 2.44f, Swatch.Hay),
                            new Spin(0f, 2.46f, Swatch.Hay)
                        });
                        System.Span<float> skirts = stackalloc float[] { 0.62f, 1.14f, 1.55f, 1.92f };
                        System.Span<float> rings = stackalloc float[] { 1.24f, 1.05f, 0.84f, 0.52f };
                        for (int k = 0; k < 4; k++)
                        {
                            int straws = 22 - k * 4;
                            for (int i = 0; i < straws; i++)
                            {
                                float angle = (i + PoiGoods.Pick(seed, k * 30 + i) * 0.8f) * Mathf.PI * 2f / straws;
                                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                                float drop = 0.16f + PoiGoods.Pick(seed, k * 30 + i + 200) * 0.16f;
                                PoiCrops.Straw(f, outward * (rings[k] - 0.04f) + V(0f, skirts[k], 0f), outward * 0.09f - V(0f, drop, 0f), 0.09f, i % 3 == 0 ? Swatch.DuneLight : i % 3 == 1 ? Swatch.Hay : Swatch.HayDark);
                            }
                        }
                        for (int i = 0; i < 12; i++)
                        {
                            float angle = i * 0.55f;
                            Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                            PoiCrops.Straw(f, outward * 1.15f + V(0f, 0.04f, 0f), outward * (0.22f + PoiGoods.Pick(seed, i + 300) * 0.14f) + V(0f, -0.02f, 0.04f), 0.07f, i % 2 == 0 ? Swatch.HayDark : Swatch.Hay);
                        }
                    }
                }
                f.Timber(V(0f, 2.1f, 0f), V(0.03f, 2.72f, 0.01f), 0.04f, 0.03f, 6, Swatch.BarkLight, seed);
                using (b.Role(PartRole.Decor)) Pitchfork(f, V(1.42f, -0.02f, 0.62f), V(0.86f, 1.62f, 0.38f));
                b.Collide(foot + Vector3.up * 0.9f, new Vector3(2.0f, 1.8f, 2.0f));
            }
            b.Obstacle(foot, 1.3f);
        }

        public static void Sawdust(ItemFrame f, float rx, float height, float rz, int seed)
        {
            using (f.b.Role(PartRole.Embedded))
            {
                f.Mottled(V(0f, -0.05f, 0f), Quaternion.identity, V(rx, height * 0.6f + 0.03f, rz), 2, 0.1f, seed, Swatch.LogEnd, Swatch.Hay, Swatch.PlankLight);
                f.Mottled(V(-rx * 0.16f, -0.02f, rz * 0.08f), PoiShapes.Yaw(40f), V(rx * 0.56f, height + 0.02f, rz * 0.52f), 2, 0.08f, seed + 5, Swatch.LogEnd, Swatch.DuneLight, Swatch.PlankLight);
                f.Mottled(V(rx * 0.42f, -0.03f, -rz * 0.24f), PoiShapes.Yaw(80f), V(rx * 0.34f, height * 0.72f, rz * 0.36f), 1, 0.1f, seed + 9, Swatch.LogEnd, Swatch.DuneLight, Swatch.PlankLight);
            }
            using (f.Piece(Swatch.LogEnd))
            {
                for (int i = 0; i < 30; i++)
                {
                    float angle = i * 2.4f;
                    float ring = 0.72f + PoiGoods.Pick(seed, i) * 0.5f;
                    Vector3 spot = V(Mathf.Cos(angle) * rx * ring, ring > 0.94f ? 0.014f : 0.015f + height * 0.42f * (1f - ring), Mathf.Sin(angle) * rz * ring);
                    if (i % 3 == 2)
                    {
                        Quaternion curl = PoiShapes.Yaw(i * 57f);
                        f.Pipe(0.008f, 3, i % 2 == 0 ? Swatch.DuneLight : Swatch.PlankLight, false, stackalloc Vector3[] { spot + curl * V(-0.04f, 0f, 0f), spot + curl * V(-0.026f, 0.032f, 0f), spot + curl * V(0.006f, 0.04f, 0.01f), spot + curl * V(0.026f, 0.016f, 0.016f), spot + curl * V(0.01f, 0f, 0.02f) });
                        continue;
                    }
                    f.Box(spot, Quaternion.Euler(4f, i * 57f, PoiGoods.Pick(seed, i + 30) * 24f), V(0.05f + PoiGoods.Pick(seed, i + 60) * 0.05f, 0.014f, 0.03f), i % 2 == 0 ? Swatch.LogEnd : Swatch.WoodLight);
                }
            }
        }

        public static void TireStack(ItemFrame f, int count)
        {
            for (int i = 0; i < count; i++) Tire(f, V((i & 1) * 0.05f - 0.02f, i * 0.28f - 0.01f, i * 0.022f), Quaternion.identity, 0.42f, 0.28f);
            f.Lump(V(0f, count * 0.28f - 0.12f, 0f), Quaternion.identity, V(0.2f, 0.07f, 0.2f), 1, 0.14f, 4, f.b.biome == Biome.Tundra ? Swatch.Snow : f.b.biome == Biome.Desert ? Swatch.DesertSand : Swatch.LeafDark);
        }

        public static void Tire(ItemFrame f, Vector3 foot, Quaternion turn, float radius, float width)
        {
            using (f.Sub(foot, turn).Round(Swatch.Rubber))
            {
                f.Staves(foot, turn, 16, Swatch.Rubber, Swatch.ClothBlack, stackalloc Spin[] { new Spin(radius * 0.52f, width * 0.1f, Swatch.Black), new Spin(radius * 0.62f, 0f, Swatch.ClothBlack), new Spin(radius * 0.88f, 0f, Swatch.ClothBlack), new Spin(radius, width * 0.18f, Swatch.Rubber), new Spin(radius, width * 0.44f, Swatch.Rubber), new Spin(radius * 0.965f, width * 0.46f, Swatch.Black), new Spin(radius * 0.965f, width * 0.54f, Swatch.Black), new Spin(radius, width * 0.56f, Swatch.Rubber), new Spin(radius, width * 0.82f, Swatch.Rubber), new Spin(radius * 0.88f, width, Swatch.MetalDark), new Spin(radius * 0.62f, width, Swatch.ClothBlack), new Spin(radius * 0.52f, width * 0.9f, Swatch.Black), new Spin(radius * 0.5f, width * 0.5f, Swatch.Black), new Spin(0f, width * 0.5f, Swatch.Black) });
            }
        }

        public static void Pennant(ItemFrame f, int index)
        {
            using (f.b.Role(PartRole.Embedded)) f.Timber(V(0f, 0f, 0f), V(0f, 1.62f, 0f), 0.062f, 0.05f, 7, Swatch.WoodDark, index);
            using (f.Piece(Swatch.ClothGreen))
            {
                f.Lathe(V(0f, 1.6f, 0f), 7, stackalloc Spin[] { new Spin(0.055f, 0f, Swatch.WoodLight), new Spin(0.075f, 0.03f, Swatch.WoodLight), new Spin(0.05f, 0.08f, Swatch.Brass), new Spin(0f, 0.12f, Swatch.Gold) });
                for (int k = 0; k < 2; k++) f.Box(V(0.02f, 1.52f - k * 0.27f, 0f), V(0.14f, 0.03f, 0.13f), Swatch.Rope);
                f.Shape(V(0f, 1.4f, 0f), Quaternion.identity, 0.036f, 0.008f, Swatch.ClothGreen, stackalloc Vector2[] { new Vector2(0.05f, -0.17f), new Vector2(0.5f, -0.16f), new Vector2(0.4f, 0f), new Vector2(0.56f, 0.15f), new Vector2(0.05f, 0.15f) });
                f.Box(V(0.2f, 1.4f, 0f), V(0.05f, 0.17f, 0.046f), Swatch.White);
                f.Box(V(0.2f, 1.4f, 0f), V(0.17f, 0.05f, 0.046f), Swatch.White);
            }
        }

        public static void Pitchfork(ItemFrame f, Vector3 tines, Vector3 grip)
        {
            Vector3 along = (grip - tines).normalized;
            Quaternion turn = Quaternion.LookRotation(Vector3.Cross(Vector3.Cross(along, Vector3.up), along), along);
            ItemFrame g = f.Sub(tines, turn);
            float length = (grip - tines).magnitude;
            using (g.Piece(Swatch.WoodLight))
            {
                g.Pipe(0.018f, 6, Swatch.WoodLight, true, stackalloc Vector3[] { V(0f, 0.4f, 0f), V(0f, length, 0f) });
                g.Drum(V(0f, 0.34f, 0f), 0.024f, 0.14f, 6, 0.004f, Swatch.MetalDark);
                g.Box(V(0f, 0.34f, 0f), V(0.24f, 0.024f, 0.024f), Swatch.MetalPlateDark);
                for (int i = 0; i < 4; i++)
                {
                    float x = -0.108f + i * 0.072f;
                    g.Leg(V(x, 0f, 0.05f), V(x, 0.19f, 0.012f), 0.006f, 0.016f, Swatch.MetalPlate);
                    g.Leg(V(x, 0.19f, 0.012f), V(x, 0.34f, 0f), 0.016f, 0.018f, Swatch.MetalPlate);
                }
            }
        }
    }
}
