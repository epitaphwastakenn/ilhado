using UnityEngine;

namespace Ilhado
{
    public static partial class PoiLandmarks
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static void Boulder(ItemFrame f, float size, int seed)
        {
            PoiRelics.Rock(f, Vector3.zero, V(size * 1.02f, size * 0.86f, size * 0.98f), seed);
            for (int i = 0; i < 3; i++)
            {
                float angle = i * 2.2f + PoiGoods.Pick(seed, i) * 1.4f;
                float part = size * (0.3f + PoiGoods.Pick(seed, i + 5) * 0.16f);
                PoiRelics.Rock(f, V(Mathf.Cos(angle) * size * 0.88f, size * -0.2f, Mathf.Sin(angle) * size * 0.88f), V(part, part * 0.8f, part), seed + i * 9 + 4);
            }
        }

        static void Antenna(ItemFrame f)
        {
            using (f.b.Role(PartRole.Embedded)) f.Block(V(0f, 0.02f, 0f), V(0.9f, 0.4f, 0.9f), 0.03f, Swatch.ConcreteDark);
            f.Lathe(V(0f, 0.2f, 0f), 9, stackalloc Spin[] { new Spin(0.24f, 0f, Swatch.MetalDark), new Spin(0.22f, 0.06f, Swatch.MetalPlateDark), new Spin(0.13f, 0.12f, Swatch.MetalPlate), new Spin(0.11f, 1.8f, Swatch.MetalPlate), new Spin(0.18f, 1.84f, Swatch.MetalDark), new Spin(0.18f, 2.0f, Swatch.MetalPlateDark), new Spin(0f, 2.02f, Swatch.MetalDark) });
            for (int i = 0; i < 3; i++) f.Leg(PoiShapes.Yaw(i * 120f) * V(0f, 0.2f, 0.4f), PoiShapes.Yaw(i * 120f) * V(0f, 1.1f, 0.1f), 0.05f, 0.05f, Swatch.MetalDark);
            ItemFrame g = f.Sub(V(0f, 2.5f, 0.1f), PoiShapes.Pitch(-42f));
            using (g.Piece(Swatch.White))
            {
                g.Block(V(0f, 0f, -0.12f), V(0.34f, 0.3f, 0.3f), 0.03f, Swatch.MetalDark);
                g.Leg(V(0f, -0.06f, -0.2f), V(0f, -0.42f, -0.36f), 0.14f, 0.12f, Swatch.MetalPlateDark);
                g.Staves(V(0f, 0f, 0f), PoiShapes.toFront, 16, Swatch.White, Swatch.PlasterWhite, stackalloc Spin[] { new Spin(0.16f, 0f, Swatch.MetalPlate), new Spin(0.7f, 0.1f, Swatch.MetalPlate), new Spin(1.16f, 0.27f, Swatch.MetalPlate), new Spin(1.46f, 0.46f, Swatch.MetalPlate), new Spin(1.5f, 0.5f, Swatch.ClothRed), new Spin(1.45f, 0.53f, Swatch.ClothRed), new Spin(1.12f, 0.33f, Swatch.White), new Spin(0.68f, 0.16f, Swatch.White), new Spin(0.2f, 0.07f, Swatch.White), new Spin(0f, 0.06f, Swatch.MetalLight) });
                for (int i = 0; i < 3; i++) g.Pipe(0.022f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { PoiShapes.Roll(i * 120f + 30f) * V(1.18f, 0f, 0.4f), PoiShapes.Roll(i * 120f + 30f) * V(0.05f, 0f, 1.36f) });
                g.Lathe(V(0f, 0f, 1.16f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.13f, 0f, Swatch.MetalDark), new Spin(0.08f, 0.12f, Swatch.ClothRed), new Spin(0.08f, 0.3f, Swatch.MetalLight), new Spin(0f, 0.32f, Swatch.MetalLight) });
            }
            f.Pipe(0.02f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { V(0.1f, 2.3f, 0f), V(0.24f, 1.8f, -0.1f), V(0.16f, 1.0f, -0.08f), V(0.3f, 0.3f, -0.2f), V(0.6f, 0f, -0.4f) });
        }

        static void LighthouseTower(ItemFrame f, float height)
        {
            const int sides = 16;
            float Radius(float y) => Mathf.Lerp(2.6f, 1.7f, y / height);
            using (f.b.Piece(PartShape.Prism, f.origin, f.rotation, Swatch.ClothWhite))
            {
                for (int row = 0; row < 2; row++)
                {
                    for (int i = 0; i < sides; i++) f.Arc(Vector3.zero, (i + row * 0.5f) * 22.5f + 0.35f, (i + row * 0.5f + 1f) * 22.5f - 0.35f, 2.3f, 2.86f - row * 0.06f, row * 0.42f, row * 0.42f + 0.41f, 0.035f, (i * 5 + row * 3) % 7 < 2 ? Swatch.StoneBlockDark : (i + row) % 5 == 0 ? Swatch.RockLight : Swatch.StoneBlock);
                }
                const int bands = 6;
                float band = (height - 0.84f) / bands;
                for (int i = 0; i < bands; i++)
                {
                    float low = 0.84f + i * band;
                    float high = low + band;
                    Swatch main = i % 2 == 0 ? Swatch.ClothWhite : Swatch.ClothRed;
                    Swatch other = i % 2 == 0 ? Swatch.PlasterWhite : Swatch.MushroomRed;
                    f.Staves(Vector3.zero, Quaternion.identity, sides, main, other, stackalloc Spin[] { new Spin(Radius(low), low, main), new Spin(Radius(low + band * 0.5f), low + band * 0.5f, main), new Spin(Radius(high) + 0.005f, high - 0.12f, main), new Spin(Radius(high) + 0.07f, high - 0.1f, Swatch.StoneBlock), new Spin(Radius(high) + 0.07f, high - 0.01f, Swatch.RockLight), new Spin(Radius(high), high, Swatch.StoneBlock) });
                }
            }
            using (f.Piece(Swatch.WoodDark)) LighthouseDoor(f, Radius(1.2f) * 0.981f);
            for (int i = 1; i < 5; i++)
            {
                float y = 0.84f + (i + 0.5f) * (height - 0.84f) / 6f;
                Quaternion turn = PoiShapes.Yaw(i % 2 == 0 ? 90f : 0f);
                ItemFrame g = f.Sub(turn * V(0f, y, Radius(y) * 0.981f), turn);
                using (g.Piece(Swatch.StoneBlock))
                {
                    for (int side = -1; side <= 1; side += 2) g.Block(V(side * 0.32f, 0f, 0f), V(0.12f, 0.86f, 0.26f), 0.02f, Swatch.StoneBlock);
                    g.Block(V(0f, 0.48f, 0f), V(0.84f, 0.15f, 0.3f), 0.025f, Swatch.RockLight);
                    g.Block(V(0f, -0.48f, 0.03f), V(0.88f, 0.12f, 0.36f), 0.025f, Swatch.RockLight);
                    g.Box(V(0f, 0f, 0f), V(0.54f, 0.84f, 0.14f), Swatch.ClothNavy);
                    g.Card(V(-0.06f, 0.04f, 0.0745f), PoiShapes.Roll(24f), 0.08f, 0.6f, Swatch.RoofSlate);
                    g.Box(V(0f, 0f, 0.08f), V(0.04f, 0.82f, 0.03f), Swatch.White);
                    g.Box(V(0f, 0.04f, 0.082f), V(0.52f, 0.04f, 0.03f), Swatch.White);
                }
            }
            using (f.b.Piece(PartShape.Prism, f.At(V(0f, height, 0f)), f.rotation, Swatch.MetalDark))
            {
                f.Lathe(V(0f, height, 0f), 12, stackalloc Spin[] { new Spin(1.7f, -0.42f, Swatch.StoneBlockDark), new Spin(1.86f, -0.3f, Swatch.StoneBlock), new Spin(1.9f, -0.16f, Swatch.StoneBlock), new Spin(2.3f, -0.06f, Swatch.StoneBlockDark), new Spin(2.52f, 0f, Swatch.MetalPlateDark), new Spin(2.54f, 0.2f, Swatch.MetalPlateDark), new Spin(2.48f, 0.25f, Swatch.MetalPlate), new Spin(0f, 0.25f, Swatch.MetalPlateDark) });
                for (int i = 0; i < 12; i++)
                {
                    Quaternion turn = PoiShapes.Yaw(i * 30f + 15f);
                    f.Leg(turn * V(0f, height - 0.9f, 1.7f), turn * V(0f, height - 0.06f, 2.36f), new Vector2(0.09f, 0.12f), new Vector2(0.09f, 0.12f), Swatch.MetalDark, PoiShapes.capNone);
                }
            }
            using (f.b.Piece(PartShape.Prism, f.At(V(0f, height + 0.2f, 0f)), f.rotation, Swatch.MetalDark)) LanternRoom(f, height);
            f.Canopy(V(0f, height + 2.22f, 0f), 12, 1.66f, 0.16f, 1.3f, 0.12f, 4, Swatch.ClothRed, Swatch.TimberRed, Swatch.MetalDark);
            f.Lathe(V(0f, height + 3.46f, 0f), 9, stackalloc Spin[] { new Spin(0.2f, 0f, Swatch.MetalDark), new Spin(0.18f, 0.1f, Swatch.Brass), new Spin(0.08f, 0.16f, Swatch.BrassDark), new Spin(0.2f, 0.28f, Swatch.Gold), new Spin(0.22f, 0.38f, Swatch.Gold), new Spin(0.14f, 0.5f, Swatch.Brass), new Spin(0.03f, 0.56f, Swatch.BrassDark), new Spin(0.022f, 1.3f, Swatch.MetalDark), new Spin(0f, 1.32f, Swatch.MetalDark) });
        }

        static void LighthouseDoor(ItemFrame f, float z)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 5; i++) f.Block(V(side * 0.68f, 0.24f + i * 0.4f, z + 0.02f), V(i % 2 == 0 ? 0.32f : 0.24f, 0.39f, 0.36f), 0.03f, i % 2 == 0 ? Swatch.StoneBlock : Swatch.StoneBlockDark);
                f.Lathe(V(side * 1.02f, 1.86f, z + 0.12f), 7, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.05f, 0.02f, Swatch.MetalDark), new Spin(0.08f, 0.05f, Swatch.Flash), new Spin(0.1f, 0.22f, Swatch.Flash), new Spin(0.13f, 0.24f, Swatch.MetalDark), new Spin(0.03f, 0.34f, Swatch.MetalPlateDark), new Spin(0f, 0.36f, Swatch.MetalDark) });
                f.Pipe(0.016f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { V(side * 1.02f, 2.22f, z + 0.12f), V(side * 1.02f, 2.32f, z + 0.06f), V(side * 1.0f, 2.28f, z - 0.16f) });
            }
            const int wedges = 7;
            for (int i = 0; i < wedges; i++)
            {
                float angle = (i + 0.5f) * 180f / wedges;
                f.Block(V(Mathf.Cos(angle * Mathf.Deg2Rad) * 0.68f, 2.1f + Mathf.Sin(angle * Mathf.Deg2Rad) * 0.56f, z + 0.02f), PoiShapes.Roll(angle - 90f), V(0.31f, 0.27f, i == wedges / 2 ? 0.44f : 0.36f), 0.03f, i % 2 == 0 ? Swatch.StoneBlock : i == wedges / 2 ? Swatch.RockLight : Swatch.StoneBlockDark);
            }
            System.Span<Vector2> arch = stackalloc Vector2[9];
            arch[0] = new Vector2(-0.54f, 0.06f);
            arch[1] = new Vector2(0.54f, 0.06f);
            for (int i = 0; i < 7; i++) arch[2 + i] = new Vector2(Mathf.Cos(i * Mathf.PI / 6f) * 0.54f, 2.1f + Mathf.Sin(i * Mathf.PI / 6f) * 0.42f);
            f.Shape(V(0f, 0f, z + 0.02f), Quaternion.identity, 0.14f, 0f, Swatch.WoodDark, arch);
            for (int i = 0; i < 5; i++)
            {
                float rise = i == 2 ? 0.24f : Mathf.Abs(i - 2) == 1 ? 0.16f : 0f;
                f.Box(V((i - 2) * 0.212f, 1.16f + rise * 0.5f, z + 0.095f), V(0.204f, 2.16f + rise, 0.03f), i % 2 == 0 ? Swatch.ClothBlue : Swatch.RoofBlue);
            }
            for (int k = 0; k < 2; k++) f.Block(V(-0.1f, 0.56f + k * 1.2f, z + 0.118f), V(0.82f, 0.08f, 0.02f), 0.006f, Swatch.MetalDark);
            f.Handle(V(0.38f, 1.16f, z + 0.11f), 0.2f, true, 0.05f, 0.016f, Swatch.Brass);
            f.Block(V(0f, 0.09f, z + 0.42f), V(1.7f, 0.18f, 0.62f), 0.03f, Swatch.StoneBlockDark);
        }

        static void LanternRoom(ItemFrame f, float height)
        {
            const int posts = 16;
            for (int i = 0; i < posts; i++)
            {
                float angle = i * Mathf.PI * 2f / posts;
                float next = (i + 1) * Mathf.PI * 2f / posts;
                Vector3 a = V(Mathf.Sin(angle) * 2.36f, height, Mathf.Cos(angle) * 2.36f);
                Vector3 c = V(Mathf.Sin(next) * 2.36f, height, Mathf.Cos(next) * 2.36f);
                f.Lathe(a + V(0f, 0.24f, 0f), 6, stackalloc Spin[] { new Spin(0.055f, 0f, Swatch.MetalDark), new Spin(0.035f, 0.05f, Swatch.MetalPlateDark), new Spin(0.035f, 1.0f, Swatch.MetalPlateDark), new Spin(0.055f, 1.04f, Swatch.Brass), new Spin(0.03f, 1.12f, Swatch.Brass), new Spin(0f, 1.13f, Swatch.Gold) });
                for (int k = 0; k < 3; k++) f.Pipe(k == 2 ? 0.034f : 0.018f, 5, k == 2 ? Swatch.MetalDark : Swatch.MetalPlateDark, false, stackalloc Vector3[] { a + V(0f, 0.5f + k * 0.34f, 0f), c + V(0f, 0.5f + k * 0.34f, 0f) });
            }
            f.Lathe(V(0f, height + 0.24f, 0f), 12, stackalloc Spin[] { new Spin(1.3f, 0f, Swatch.TimberRed), new Spin(1.3f, 0.06f, Swatch.ClothRed), new Spin(1.27f, 0.1f, Swatch.ClothRed), new Spin(1.27f, 0.2f, Swatch.TimberRed), new Spin(1.2f, 0.2f, Swatch.TimberRed) });
            for (int i = 0; i < 12; i++)
            {
                Quaternion turn = PoiShapes.Yaw(i * 30f + 15f);
                f.Box(turn * V(0f, height + 1.25f, 1.25f), turn, V(0.07f, 2.02f, 0.09f), Swatch.ClothRed);
            }
            f.Lathe(V(0f, height + 0.24f, 0f), 9, stackalloc Spin[] { new Spin(0.34f, 0f, Swatch.MetalDark), new Spin(0.3f, 0.1f, Swatch.MetalPlateDark), new Spin(0.18f, 0.16f, Swatch.MetalDark), new Spin(0.18f, 0.44f, Swatch.Brass), new Spin(0.42f, 0.5f, Swatch.Brass), new Spin(0.44f, 0.56f, Swatch.Gold), new Spin(0f, 0.56f, Swatch.BrassDark) });
        }

        static void Capstone(ItemFrame f, float half, float height)
        {
            using (f.Piece(Swatch.Gold))
            {
                f.Loft(Vector3.zero, Quaternion.identity, Swatch.BrassDark, Swatch.Gold, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, half, half, 0f, Swatch.BrassDark), new Hoop(0.16f, half, half, 0f, Swatch.Gold), new Hoop(0.2f, half - 0.12f, half - 0.12f, 0f, Swatch.Gold), new Hoop(height * 0.52f, half * 0.46f, half * 0.46f, 0f, Swatch.Gold), new Hoop(height * 0.52f + 0.02f, half * 0.52f, half * 0.52f, 0f, Swatch.BrassDark), new Hoop(height * 0.52f + 0.1f, half * 0.5f, half * 0.5f, 0f, Swatch.Coin), new Hoop(height * 0.52f + 0.12f, half * 0.4f, half * 0.4f, 0f, Swatch.Gold), new Hoop(height, 0.01f, 0.01f, 0f, Swatch.Coin) });
                float slope = Mathf.Atan2(half * 0.54f, height * 0.42f) * Mathf.Rad2Deg;
                for (int i = 0; i < 4; i++)
                {
                    Quaternion turn = PoiShapes.Yaw(i * 90f);
                    f.Lathe(turn * V(0f, height * 0.34f, half * 0.7f), turn * PoiShapes.Pitch(90f - slope), 10, stackalloc Spin[] { new Spin(half * 0.2f, -0.03f, Swatch.BrassDark), new Spin(half * 0.2f, 0.05f, Swatch.BrassDark), new Spin(half * 0.13f, 0.05f, Swatch.ClothRed), new Spin(0f, 0.08f, Swatch.ClothRed) });
                }
            }
        }

        static void Portal(PoiBuild b, float baseHalf)
        {
            const Swatch stone = Swatch.SandstoneDark;
            Swatch light = PoiTones.Light(Swatch.Sandstone);
            for (int side = -1; side <= 1; side += 2)
            {
                b.Collide(new Vector3(baseHalf + 0.35f, 1.5f, side * 1.55f), new Vector3(0.8f, 3f, 0.7f));
                var f = new ItemFrame(b, new Vector3(baseHalf + 0.35f, 0f, side * 1.55f), 90f);
                using (f.Piece(stone))
                {
                    f.Block(V(0f, 0.18f, 0.03f), V(0.86f, 0.36f, 0.94f), 0.04f, PoiTones.Dark(stone));
                    f.Lathe(V(0f, 0.34f, 0.02f), 10, stackalloc Spin[] { new Spin(0.36f, 0f, stone), new Spin(0.38f, 0.1f, Swatch.Gold), new Spin(0.33f, 0.16f, Swatch.Sandstone), new Spin(0.31f, 0.9f, Swatch.Sandstone), new Spin(0.335f, 0.92f, Swatch.ClothBlue), new Spin(0.335f, 1.04f, Swatch.ClothBlue), new Spin(0.31f, 1.06f, Swatch.Sandstone), new Spin(0.29f, 1.8f, Swatch.Sandstone), new Spin(0.32f, 1.82f, Swatch.Gold), new Spin(0.32f, 1.9f, Swatch.Gold), new Spin(0.3f, 1.94f, Swatch.ClothBlue), new Spin(0.42f, 2.3f, Swatch.Sandstone), new Spin(0.44f, 2.44f, light), new Spin(0.36f, 2.48f, stone) });
                    f.Block(V(0f, 2.9f, 0f), V(0.8f, 0.24f, 0.84f), 0.03f, stone);
                }
            }
            b.Collide(new Vector3(baseHalf + 0.35f, 3.25f, 0f), new Vector3(0.9f, 0.5f, 3.9f));
            var g = new ItemFrame(b, new Vector3(baseHalf + 0.35f, 3f, 0f), 90f);
            using (g.Piece(stone))
            {
                g.Loft(Vector3.zero, Quaternion.identity, stone, light, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 1.95f, 0.45f, 0f, stone), new Hoop(0.06f, 1.98f, 0.45f, 0f, Swatch.Sandstone), new Hoop(0.44f, 1.98f, 0.45f, 0f, Swatch.Sandstone), new Hoop(0.62f, 2.14f, 0.58f, 0f, stone), new Hoop(0.7f, 2.14f, 0.58f, 0f, light) });
                for (int i = 0; i < 12; i++) g.Box(V((i - 5.5f) * 0.33f, 0.55f, 0.535f), PoiShapes.Pitch(-36f), V(0.14f, 0.2f, 0.03f), i % 2 == 0 ? Swatch.ClothBlue : Swatch.Gold);
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 0; k < 4; k++) PoiRelics.Rune(g, V(side * (1.35f + (k % 2) * 0.32f), 0.17f + (k / 2) * 0.17f, 0.452f), Quaternion.identity, 0.07f, k * 7 + side + 3, k % 2 == 0 ? Swatch.ClothBlue : Swatch.TimberRed);
                }
            }
        }

        static void Chamber(PoiBuild b)
        {
            var f = new ItemFrame(b, new Vector3(0f, 0.1f, 0f), 0f);
            using (b.Role(PartRole.Decor))
            {
                using (f.Fine())
                {
                    for (int side = 0; side < 3; side++)
                    {
                        Quaternion turn = PoiShapes.Yaw(side * 90f);
                        ItemFrame g = f.Sub(turn * V(0f, 0f, -2.995f), turn);
                        using (g.Piece(Swatch.SandstoneDark))
                        {
                            g.Box(V(0f, 0.12f, 0.02f), V(5.9f, 0.24f, 0.05f), Swatch.SandstoneDark);
                            g.Box(V(0f, 2.66f, 0.015f), V(5.9f, 0.1f, 0.04f), Swatch.ClothBlue);
                            g.Box(V(0f, 2.78f, 0.015f), V(5.9f, 0.08f, 0.04f), Swatch.Gold);
                            for (int i = 0; i < 9; i++)
                            {
                                PoiRelics.Rune(g, V((i - 4) * 0.62f, 1.72f, 0.005f), Quaternion.identity, 0.2f, side * 17 + i * 5 + 2, i % 3 == 0 ? Swatch.TimberRed : i % 3 == 1 ? Swatch.ClothBlue : Swatch.BrassDark);
                                PoiRelics.Rune(g, V((i - 4) * 0.62f, 1.06f, 0.005f), Quaternion.identity, 0.15f, side * 23 + i * 3 + 1, i % 2 == 0 ? Swatch.ClothBlue : Swatch.RedRockDark);
                            }
                        }
                    }
                    for (int side = -1; side <= 1; side += 2) f.Lathe(V(side * 2.55f, 0f, -2.55f), 10, stackalloc Spin[] { new Spin(0.12f, 0f, Swatch.RoofTileDark), new Spin(0.2f, 0.14f, Swatch.RoofTile), new Spin(0.24f, 0.34f, Swatch.RoofTile), new Spin(0.246f, 0.36f, Swatch.ClothBlue), new Spin(0.246f, 0.42f, Swatch.ClothBlue), new Spin(0.2f, 0.56f, Swatch.RoofTile), new Spin(0.09f, 0.68f, Swatch.Clay), new Spin(0.13f, 0.78f, Swatch.Gold), new Spin(0.09f, 0.78f, Swatch.RoofTileDark), new Spin(0f, 0.72f, Swatch.Black) });
                }
            }
        }

        static void Balustrade(ItemFrame f, float length)
        {
            int blocks = Mathf.Max(3, Mathf.RoundToInt(length / 1.1f));
            float piece = length / blocks;
            using (f.Piece(Swatch.SandstoneDark))
            {
                for (int i = 0; i < blocks; i++) f.Block(V(0f, -0.05f, (i - (blocks - 1) * 0.5f) * piece), V(0.34f, 0.52f, piece - 0.02f), 0.03f, i % 3 == 0 ? Swatch.Sandstone : Swatch.SandstoneDark);
                f.Block(V(0f, 0.25f, 0f), V(0.42f, 0.12f, length + 0.04f), 0.03f, PoiTones.Light(Swatch.Sandstone));
            }
        }

        static void Courses(ItemFrame f, float half, int level, Swatch swatch, bool corridor)
        {
            Swatch dark = PoiTones.Dark(swatch);
            Swatch light = PoiTones.Light(swatch);
            const float deep = 1.24f;
            for (int side = 0; side < 4; side++)
            {
                Quaternion turn = PoiShapes.Yaw(side * 90f);
                float run = half * 2f - deep * 2f + (side % 2 == 0 ? deep * 2f : 0f);
                int blocks = Mathf.Max(2, Mathf.RoundToInt(run / 1.9f) + (level & 1));
                float at = -run * 0.5f;
                using PoiBuild.PieceScope scope = f.Sub(turn * V(0f, 0.5f, half - deep * 0.5f), turn).Piece(swatch);
                for (int i = 0; i < blocks; i++)
                {
                    int roll = level * 71 + side * 29 + i;
                    float share = i == blocks - 1 ? run * 0.5f - at : run / blocks * (0.84f + PoiGoods.Pick(roll, 1) * 0.32f);
                    float left = at;
                    float right = at + share;
                    at = right;
                    Swatch tone = PoiGoods.Pick(roll, 2) < 0.2f ? dark : PoiGoods.Pick(roll, 2) > 0.84f ? light : swatch;
                    float push = PoiGoods.Pick(roll, 3) * 0.05f;
                    if (corridor && side == 1 && left < 1.12f && right > -1.12f)
                    {
                        if (left < -1.2f) Slab(f, turn, new Vector2(left, -1.1f), half, deep, push, tone);
                        if (right > 1.2f) Slab(f, turn, new Vector2(1.1f, right), half, deep, push, tone);
                        continue;
                    }
                    Slab(f, turn, new Vector2(left, right), half, deep, push, tone);
                }
            }
        }

        static void Slab(
            ItemFrame f,
            Quaternion turn,
            Vector2 span,
            float half,
            float deep,
            float push,
            Swatch tone) => f.Block(turn * V((span.x + span.y) * 0.5f, 0.5f, half - deep * 0.5f + push), turn, V(span.y - span.x - 0.025f, 1f, deep), 0.045f, tone);
    }
}
