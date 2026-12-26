using UnityEngine;

namespace Ilhado
{
    public static class PoiRelics
    {
        static readonly string[] eyeOfTime = { "................", "..gggggggggggg..", ".gg..........gg.", "gg...bbbbbb...gg", "g...bbbkkbbb...g", "gg...bbbbbb...gg", ".gg.........ggg.", "...ggggggggg....", "....g...g.......", "...gg....g......", "...g......ggg...", "................" };

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Swatch RockTone(Biome biome) => biome == Biome.Tundra ? Swatch.TundraRock : biome == Biome.Desert ? Swatch.SandstoneDark : Swatch.RockMid;

        public static void Rock(ItemFrame f, Vector3 center, Vector3 radii, int seed)
        {
            Swatch main = RockTone(f.b.biome);
            Swatch top = f.b.biome == Biome.Tundra ? Swatch.Snow : f.b.biome == Biome.Desert ? Swatch.PaleRock : Swatch.RockLight;
            Swatch low = f.b.biome == Biome.Tundra ? Swatch.SlateRock : f.b.biome == Biome.Desert ? Swatch.RedRockDark : Swatch.RockDark;
            f.Mottled(center, Quaternion.Euler(0f, seed % 360, 0f), radii, radii.x > 0.7f ? 2 : 1, 0.13f, seed, main, top, low);
        }

        public static void Goo(ItemFrame f, float rx, float rz, Swatch goo, int seed)
        {
            bool ice = goo == Swatch.Ice;
            Swatch dark = ice ? Swatch.IceDark : Swatch.SlimeDark;
            Swatch light = ice ? Swatch.White : Swatch.SlimeLight;
            using (f.Piece(goo))
            {
                const int points = 16;
                System.Span<float> reach = stackalloc float[points];
                for (int i = 0; i < points; i++) reach[i] = 0.78f + PoiGoods.Pick(seed, i) * 0.34f;
                System.Span<float> rings = stackalloc float[] { 1f, 0.97f, 0.86f, 0.6f, 0.3f };
                System.Span<float> levels = stackalloc float[] { -0.09f, 0.045f, 0.085f, 0.07f, 0.06f };
                Vector3 Spot(float angle, float r, float y) => V(Mathf.Cos(angle) * rx * r, y, Mathf.Sin(angle) * rz * r);
                for (int k = 0; k < rings.Length; k++)
                {
                    for (int i = 0; i < points; i++)
                    {
                        int j = (i + 1) % points;
                        float a = i * Mathf.PI * 2f / points;
                        float c = (i + 1) * Mathf.PI * 2f / points;
                        Vector3 p = f.At(Spot(a, reach[i] * rings[k], levels[k]));
                        Vector3 q = f.At(Spot(c, reach[j] * rings[k], levels[k]));
                        if (k == rings.Length - 1)
                        {
                            f.b.kit.TriangleFacing(p, q, f.At(V(0f, 0.062f, 0f)), Vector3.up, goo);
                            continue;
                        }
                        Vector3 s = f.At(Spot(c, reach[j] * rings[k + 1], levels[k + 1]));
                        Vector3 t = f.At(Spot(a, reach[i] * rings[k + 1], levels[k + 1]));
                        f.b.kit.QuadFacing(p, q, s, t, Vector3.up, k == 0 ? dark : k == 1 ? light : (i + k) % 5 == 0 ? light : goo);
                    }
                }
                for (int i = 0; i < 7; i++)
                {
                    float angle = PoiGoods.Pick(seed, 30 + i) * 6.28f;
                    float ring = 0.15f + PoiGoods.Pick(seed, 40 + i) * 0.5f;
                    float size = 0.05f + PoiGoods.Pick(seed, 50 + i) * 0.09f;
                    Vector3 spot = Spot(angle, ring, 0.06f);
                    f.Ball(spot, V(size, size * 0.8f, size), 1, i % 3 == 0 ? light : goo);
                    f.Ball(spot + V(-size * 0.4f, size * 0.52f, size * 0.36f), Vector3.one * (size * 0.24f), 0, Swatch.White);
                }
            }
        }

        public static void Egg(ItemFrame f, Swatch shell, int seed)
        {
            bool ice = shell == Swatch.IceDark;
            Swatch goo = ice ? Swatch.Ice : Swatch.Goo;
            Swatch dark = ice ? Swatch.GlacierBlue : Swatch.SlimeDark;
            using (f.Piece(shell))
            {
                f.Lathe(V(0f, -0.06f, 0f), 9, stackalloc Spin[] { new Spin(0.46f, 0f, dark), new Spin(0.42f, 0.1f, goo), new Spin(0.3f, 0.17f, goo), new Spin(0.2f, 0.16f, dark) });
                for (int i = 0; i < 3; i++)
                {
                    float angle = i * 2.2f + PoiGoods.Pick(seed, i);
                    float size = i == 0 ? 1f : 0.44f + PoiGoods.Pick(seed, i + 5) * 0.16f;
                    Vector3 spot = i == 0 ? V(0f, 0.02f, 0f) : V(Mathf.Cos(angle) * 0.35f, 0f, Mathf.Sin(angle) * 0.35f);
                    Quaternion lean = Quaternion.Euler(Mathf.Sin(angle) * (i == 0 ? 4f : 15f), 0f, -Mathf.Cos(angle) * (i == 0 ? 4f : 15f));
                    f.Lathe(spot, lean, 10, stackalloc Spin[] { new Spin(0.13f * size, 0f, dark), new Spin(0.24f * size, 0.1f * size, dark), new Spin(0.29f * size, 0.26f * size, shell), new Spin(0.27f * size, 0.42f * size, shell), new Spin(0.2f * size, 0.58f * size, PoiTones.Light(shell)), new Spin(0.1f * size, 0.69f * size, PoiTones.Light(shell)), new Spin(0f, 0.73f * size, Swatch.White) });
                    for (int k = 0; k < 6; k++)
                    {
                        float turn = k * 1.05f + i;
                        float y = (0.2f + (k % 3) * 0.13f) * size;
                        float r = (k % 3 == 2 ? 0.235f : 0.283f) * size;
                        f.Ball(spot + lean * V(Mathf.Cos(turn) * r, y, Mathf.Sin(turn) * r), V(0.045f, 0.05f, 0.045f) * size, 0, k % 2 == 0 ? dark : goo);
                    }
                }
            }
        }

        public static void Burrow(ItemFrame f, Swatch dirt, int seed)
        {
            Swatch dark = PoiTones.Dark(dirt);
            Swatch light = PoiTones.Light(dirt);
            using (f.Piece(dirt))
            {
                f.Mottled(V(0f, -0.15f, 0f), Quaternion.Euler(0f, seed % 90, 0f), V(1.3f, 0.66f, 1.3f), 2, 0.09f, seed, dirt, light, dark);
                Quaternion turn = Quaternion.FromToRotation(Vector3.up, V(0.62f, 0.7f, 0.62f).normalized);
                Vector3 mouth = V(0.5f, 0.26f, 0.5f);
                f.Lathe(mouth, turn, 11, stackalloc Spin[] { new Spin(0.62f, -0.12f, dark), new Spin(0.56f, 0.08f, dirt), new Spin(0.46f, 0.15f, light), new Spin(0.38f, 0.1f, dark), new Spin(0.33f, -0.04f, Swatch.RootDark), new Spin(0.24f, -0.16f, Swatch.Black), new Spin(0f, -0.2f, Swatch.Black) });
                for (int i = 0; i < 9; i++)
                {
                    float angle = PoiGoods.Pick(seed, i) * 6.28f;
                    float ring = 0.95f + PoiGoods.Pick(seed, i + 20) * 0.4f;
                    float size = 0.06f + PoiGoods.Pick(seed, i + 40) * 0.09f;
                    Vector3 spot = f.At(V(Mathf.Cos(angle) * ring, 0f, Mathf.Sin(angle) * ring));
                    spot.y = f.b.GroundAt(spot.x, spot.z) + size * 0.4f;
                    new ItemFrame(f.b, spot, f.rotation).Lump(Vector3.zero, Quaternion.Euler(i * 40f, i * 70f, 0f), V(size, size * 0.7f, size * 0.9f), 0, 0.2f, seed + i, i % 3 == 0 ? RockTone(f.b.biome) : i % 3 == 1 ? light : dark);
                }
                for (int i = 0; i < 3; i++)
                {
                    Vector3 spot = f.At(V(0.9f + i * 0.16f, 0f, 0.42f + i * 0.3f));
                    spot.y = f.b.GroundAt(spot.x, spot.z) + 0.035f;
                    Bone(new ItemFrame(f.b, spot, f.rotation * Quaternion.Euler(0f, i * 63f + seed % 40, 0f)), 0.34f, 0.6f);
                }
            }
        }

        public static void Bone(ItemFrame f, float length, float thick)
        {
            float half = length * 0.5f;
            using (f.Piece(Swatch.Bone))
            {
                f.Lathe(V(0f, 0f, -half * 0.86f), PoiShapes.toFront, 6, stackalloc Spin[] { new Spin(0.05f * thick, 0f, Swatch.Bone), new Spin(0.034f * thick, half * 0.36f, Swatch.Bone), new Spin(0.03f * thick, half * 0.86f, PoiTones.Light(Swatch.Bone)), new Spin(0.036f * thick, half * 1.36f, Swatch.Bone), new Spin(0.052f * thick, half * 1.72f, Swatch.Bone) });
                for (int end = -1; end <= 1; end += 2)
                {
                    for (int side = -1; side <= 1; side += 2) f.Ball(V(side * 0.042f * thick, 0f, end * half * 0.92f), V(0.058f, 0.052f, 0.07f) * thick, 1, side > 0 ? Swatch.Bone : Swatch.MummyCloth);
                }
            }
        }

        public static void Remains(ItemFrame f, float length, int seed)
        {
            if (PoiGoods.Pick(seed, 1) < 0.62f)
            {
                Bone(f.Sub(V(0f, 0.045f, 0f), PoiShapes.Pitch(2f)), length, 1.35f);
                if (PoiGoods.Pick(seed, 2) < 0.5f) Bone(f.Sub(V(0.14f, 0.04f, 0.08f), PoiShapes.Yaw(52f)), length * 0.62f, 1f);
                return;
            }
            using (f.Piece(Swatch.Bone))
            {
                f.Pipe(0.03f, 5, Swatch.MummyCloth, true, stackalloc Vector3[] { V(0f, 0.05f, -length * 0.5f), V(0f, 0.09f, 0f), V(0f, 0.05f, length * 0.5f) });
                for (int i = 0; i < 4; i++)
                {
                    float z = (i - 1.5f) * length * 0.24f;
                    float size = 1f - Mathf.Abs(i - 1.2f) * 0.18f;
                    for (int side = -1; side <= 1; side += 2) f.Pipe(0.019f, 5, i % 2 == 0 ? Swatch.Bone : Swatch.MummyCloth, true, stackalloc Vector3[] { V(0f, 0.08f, z), V(side * 0.13f * size, 0.2f * size, z + 0.02f), V(side * 0.24f * size, 0.17f * size, z + 0.04f), V(side * 0.29f * size, -0.02f, z + 0.03f) });
                }
            }
        }

        public static void BeastSkull(ItemFrame f, float s)
        {
            Swatch light = PoiTones.Light(Swatch.Bone);
            using (f.Piece(Swatch.Bone))
            {
                f.Lump(V(0f, 0.25f, -0.08f) * s, Quaternion.identity, V(0.25f, 0.21f, 0.26f) * s, 1, 0.05f, 3, Swatch.Bone);
                f.Loft(V(0f, 0.19f, 0.08f) * s, PoiShapes.Pitch(98f), Swatch.Bone, Swatch.MummyCloth, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.17f * s, 0.13f * s, 0.05f * s, Swatch.Bone), new Hoop(0.16f * s, 0.13f * s, 0.1f * s, 0.04f * s, light, Swatch.Bone), new Hoop(0.32f * s, 0.105f * s, 0.075f * s, 0.03f * s, Swatch.Bone), new Hoop(0.36f * s, 0.07f * s, 0.05f * s, 0.02f * s, Swatch.MummyCloth) });
                f.Loft(V(0f, 0.045f, -0.08f) * s, PoiShapes.Pitch(90f), Swatch.MummyCloth, Swatch.MummyCloth, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.14f * s, 0.035f * s, 0.02f * s, Swatch.MummyCloth), new Hoop(0.34f * s, 0.1f * s, 0.035f * s, 0.02f * s, Swatch.MummyCloth), new Hoop(0.46f * s, 0.06f * s, 0.028f * s, 0.012f * s, Swatch.Bone) });
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Lathe(V(side * 0.115f, 0.27f, 0.11f) * s, PoiShapes.Yaw(side * 26f) * PoiShapes.toFront, 7, stackalloc Spin[] { new Spin(0.082f * s, 0f, light), new Spin(0.078f * s, 0.034f * s, light), new Spin(0.06f * s, 0.036f * s, Swatch.Black), new Spin(0f, 0.02f * s, Swatch.Black) });
                    f.Box(V(side * 0.034f, 0.2f, 0.425f) * s, PoiShapes.Roll(side * 14f), V(0.026f, 0.05f, 0.03f) * s, Swatch.Black);
                    f.Leg(V(side * 0.17f, 0.34f, -0.1f) * s, V(side * 0.36f, 0.43f, -0.13f) * s, 0.1f * s, 0.08f * s, Swatch.MummyCloth);
                    f.Leg(V(side * 0.36f, 0.43f, -0.13f) * s, V(side * 0.47f, 0.58f, -0.04f) * s, 0.08f * s, 0.055f * s, Swatch.AdobeDark);
                    f.Leg(V(side * 0.47f, 0.58f, -0.04f) * s, V(side * 0.46f, 0.73f, 0.1f) * s, 0.055f * s, 0.012f * s, Swatch.BarkDark);
                    for (int i = 0; i < 4; i++) f.Leg(V(side * (0.1f - i * 0.008f), 0.13f, 0.2f + i * 0.055f) * s, V(side * (0.098f - i * 0.008f), i == 2 ? 0.02f : 0.075f, 0.2f + i * 0.055f) * s, 0.036f * s, 0.01f * s, Swatch.White);
                }
            }
        }

        public static void Den(ItemFrame f, int seed)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Rock(f, V(side * 1.75f, 0.75f, 0f), V(1.35f, 1.6f, 1.45f), seed + side);
                Rock(f, V(side * 2.7f, 0.3f, 0.55f), V(0.85f, 0.8f, 0.9f), seed + side * 3 + 11);
                Rock(f, V(side * 2.35f, 0.25f, -0.95f), V(0.95f, 0.85f, 0.8f), seed + side * 5 + 21);
                Rock(f, V(side * 1.0f, 0.05f, 1.35f), V(0.42f, 0.34f, 0.4f), seed + side * 7 + 31);
            }
            Rock(f, V(0.1f, 2.4f, -0.05f), V(2.35f, 0.72f, 1.35f), seed + 41);
            Rock(f, V(-0.9f, 2.85f, 0.1f), V(0.95f, 0.5f, 0.85f), seed + 51);
            using (f.Piece(Swatch.Leather))
            {
                f.Lathe(V(0f, -0.06f, 0f), 11, stackalloc Spin[] { new Spin(0.82f, 0f, Swatch.HayDark), new Spin(0.74f, 0.13f, Swatch.HayDark), new Spin(0.5f, 0.17f, Swatch.Leather), new Spin(0f, 0.12f, Swatch.CharLeatherDark) });
                for (int i = 0; i < 16; i++)
                {
                    float angle = i * 0.42f;
                    PoiCrops.Straw(f, V(Mathf.Cos(angle) * 0.66f, 0.05f, Mathf.Sin(angle) * 0.66f), V(Mathf.Cos(angle + 0.8f) * 0.3f, 0.04f, Mathf.Sin(angle + 0.8f) * 0.3f), 0.05f, i % 2 == 0 ? Swatch.Hay : Swatch.HayDark);
                }
            }
            Bone(f.Sub(V(0.42f, 0.1f, 0.62f), Quaternion.Euler(4f, 40f, 0f)), 0.62f, 1.2f);
            Bone(f.Sub(V(-0.34f, 0.13f, 0.3f), Quaternion.Euler(-6f, -62f, 0f)), 0.5f, 1.1f);
            BeastSkull(f.Sub(V(0.62f, 0.02f, 1.7f), PoiShapes.Yaw(24f)), 0.7f);
        }

        public static void Tomb(ItemFrame f, int seed)
        {
            const Swatch stone = Swatch.Sandstone;
            const Swatch dark = Swatch.SandstoneDark;
            for (int side = -1; side <= 1; side += 2)
            {
                using (f.b.Role(PartRole.Embedded))
                {
                    using (f.Piece(stone))
                    {
                        for (int row = 0; row < 6; row++) PoiProps.Stone(f, V(side * (1.33f - row * 0.012f), 0.04f + row * 0.5f, 0f), V(0.74f - row * 0.018f, 0.486f, 0.76f - row * 0.018f), PoiGoods.Pick(seed, row + side * 9) < 0.3f ? dark : PoiGoods.Pick(seed, row + side * 9) > 0.8f ? PoiTones.Light(stone) : stone);
                        for (int row = 1; row < 5; row++) f.Mosaic(V(side * 1.31f, 0.04f + row * 0.5f, 0.3835f), Quaternion.identity, new Vector2(0.42f, 0.32f), row % 2 == 0 ? new[] { "b.g.r", "bbg.r", "..g.b", "r.ggb" } : new[] { "g..bb", "g.r.b", "ggr..", ".gr.b" }, Paint);
                    }
                }
            }
            using (f.Piece(dark))
            {
                f.Loft(V(0f, 2.8f, 0f), Quaternion.identity, dark, PoiTones.Light(stone), PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 1.62f, 0.42f, 0f, dark), new Hoop(0.05f, 1.66f, 0.45f, 0f, stone), new Hoop(0.34f, 1.66f, 0.45f, 0f, stone), new Hoop(0.5f, 1.8f, 0.55f, 0f, dark), new Hoop(0.56f, 1.8f, 0.55f, 0f, PoiTones.Light(stone)) });
                for (int i = 0; i < 9; i++) f.Box(V(-1.36f + i * 0.34f, 3.2f, 0.5f), PoiShapes.Pitch(-32f), V(0.15f, 0.2f, 0.03f), i % 2 == 0 ? Swatch.ClothBlue : Swatch.Gold);
                f.Lathe(V(0f, 3.01f, 0.452f), PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0.13f, 0f, Swatch.Gold), new Spin(0.12f, 0.04f, Swatch.Gold), new Spin(0.075f, 0.04f, Swatch.ClothRed), new Spin(0f, 0.055f, Swatch.ClothRed) });
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = 0; k < 3; k++) f.Shape(V(side * 0.12f, 3.05f - k * 0.05f, 0.47f - k * 0.006f), side > 0 ? Quaternion.identity : PoiShapes.Yaw(180f), 0.024f, 0f, k == 0 ? Swatch.Gold : k == 1 ? Swatch.ClothBlue : Swatch.Brass, stackalloc Vector2[] { new Vector2(0f, -0.03f), new Vector2(0.72f - k * 0.18f, -0.02f), new Vector2(0.8f - k * 0.18f, 0.03f), new Vector2(0.6f - k * 0.18f, 0.05f), new Vector2(0f, 0.04f) });
                }
            }
            using (f.Piece(dark))
            {
                f.Box(V(0f, 1.35f, -0.3f), V(1.96f, 2.94f, 0.08f), Swatch.RedRockDark);
                f.Block(V(0.1f, 1.28f, -0.2f), V(1.62f, 2.56f, 0.14f), 0.03f, stone);
                f.Box(V(-0.84f, 1.32f, -0.25f), V(0.22f, 2.7f, 0.05f), Swatch.Black);
                f.Mosaic(V(0.1f, 1.78f, -0.1255f), Quaternion.identity, new Vector2(1.04f, 0.72f), eyeOfTime, Paint);
                f.Mosaic(V(0.1f, 0.82f, -0.1255f), Quaternion.identity, new Vector2(1.12f, 0.6f), new[] { "b..r.bb.g..b..rr", "bb.r..b.gg.bb..r", "b.rr.bb..g.b..rr", "................", "g.bb..r.b.gg..b.", "gg.b.rr.bb.g.bb.", "g..bb.r..b.gg..b" }, Paint);
                f.Block(V(0f, 0.02f, 0.28f), V(1.94f, 0.16f, 0.5f), 0.03f, dark);
            }
            for (int side = -1; side <= 1; side += 2) Jackal(f.Sub(V(side * 1.32f, 0f, 0.72f)), 0.82f);
        }

        static Swatch Paint(char tone) => tone == 'g' ? Swatch.Gold : tone == 'b' ? Swatch.ClothBlue : tone == 'r' ? Swatch.TimberRed : tone == 'k' ? Swatch.Black : Swatch.SandstoneDark;

        static void Jackal(ItemFrame f, float s)
        {
            using (f.b.Role(PartRole.Embedded)) f.Block(V(0f, 0.1f, 0f) * s, V(0.5f, 0.34f, 0.7f) * s, 0.03f, Swatch.SandstoneDark);
            using (f.Piece(Swatch.ClothBlack))
            {
                f.Loft(V(0f, 0.27f, -0.08f) * s, PoiShapes.Pitch(8f), Swatch.ClothBlack, Swatch.MetalDark, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.15f * s, 0.25f * s, 0.05f * s, Swatch.ClothBlack), new Hoop(0.16f * s, 0.15f * s, 0.21f * s, 0.05f * s, Swatch.ClothBlack), new Hoop(0.46f * s, 0.11f * s, 0.12f * s, 0.04f * s, Swatch.ClothBlack, Swatch.MetalDark, 0f, 0.06f * s), new Hoop(0.62f * s, 0.08f * s, 0.08f * s, 0.03f * s, Swatch.MetalDark, Swatch.MetalDark, 0f, 0.09f * s) });
                f.Lathe(V(0f, 0.66f, 0.03f) * s, PoiShapes.Pitch(10f), 8, stackalloc Spin[] { new Spin(0.14f * s, 0f, Swatch.Gold), new Spin(0.13f * s, 0.07f * s, Swatch.Gold), new Spin(0.1f * s, 0.12f * s, Swatch.ClothBlue) });
                f.Lump(V(0f, 0.94f, 0.08f) * s, Quaternion.identity, V(0.1f, 0.1f, 0.13f) * s, 1, 0.03f, 5, Swatch.ClothBlack);
                f.Leg(V(0f, 0.93f, 0.16f) * s, V(0f, 0.88f, 0.4f) * s, 0.11f * s, 0.055f * s, Swatch.ClothBlack);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Leg(V(side * 0.055f, 1.0f, 0.04f) * s, V(side * 0.085f, 1.24f, 0.03f) * s, new Vector2(0.075f, 0.05f) * s, new Vector2(0.016f, 0.016f) * s, Swatch.ClothBlack, PoiShapes.capBoth);
                    f.Box(V(side * 0.06f, 0.965f, 0.19f) * s, V(0.03f, 0.022f, 0.034f) * s, Swatch.Gold);
                    f.Leg(V(side * 0.09f, 0.62f, 0.12f) * s, V(side * 0.09f, 0.3f, 0.2f) * s, 0.075f * s, 0.06f * s, Swatch.ClothBlack);
                    f.Block(V(side * 0.09f, 0.29f, 0.25f) * s, V(0.075f, 0.055f, 0.16f) * s, 0.014f * s, Swatch.Gold);
                }
            }
        }

        public static void Sarcophagus(ItemFrame f, float width, float height, float length)
        {
            const Swatch gold = Swatch.Gold;
            const Swatch blue = Swatch.ClothNavy;
            float hx = width * 0.5f;
            float hz = length * 0.5f;
            void Coffin(float low, float high, float grow, Swatch side, Swatch top)
            {
                f.Shape(V(0f, (low + high) * 0.5f, 0f), PoiShapes.toBack, high - low, 0.022f, side, side, top, stackalloc Vector2[]
                {
                    new Vector2(-hx * 0.5f, -hz) * grow, new Vector2(hx * 0.5f, -hz) * grow, new Vector2(hx * 0.62f, -hz * 0.8f) * grow, new Vector2(hx, hz * 0.32f) * grow,
                    new Vector2(hx * 0.94f, hz * 0.5f) * grow, new Vector2(hx * 0.56f, hz * 0.62f) * grow, new Vector2(hx * 0.52f, hz * 0.9f) * grow, new Vector2(hx * 0.3f, hz) * grow,
                    new Vector2(-hx * 0.3f, hz) * grow, new Vector2(-hx * 0.52f, hz * 0.9f) * grow, new Vector2(-hx * 0.56f, hz * 0.62f) * grow, new Vector2(-hx * 0.94f, hz * 0.5f) * grow,
                    new Vector2(-hx, hz * 0.32f) * grow, new Vector2(-hx * 0.62f, -hz * 0.8f) * grow
                });
            }
            using (f.Piece(gold))
            {
                f.Block(V(0f, 0.03f, 0f), V(width * 1.08f, 0.12f, length * 1.03f), 0.02f, Swatch.SandstoneDark);
                Coffin(0.08f, height * 0.52f, 0.95f, Swatch.TimberRedDark, Swatch.TimberRedDark);
                Coffin(height * 0.2f, height * 0.26f, 0.965f, gold, gold);
                Coffin(height * 0.52f, height * 0.6f, 1f, gold, Swatch.BrassDark);
                Coffin(height * 0.6f, height * 0.78f, 0.95f, gold, gold);
                Coffin(height * 0.78f, height * 0.84f, 0.84f, blue, blue);
                for (int i = 0; i < 6; i++)
                {
                    float z = -hz * 0.72f + i * hz * 0.19f;
                    float wide = Mathf.Lerp(hx * 0.95f, hx * 1.42f, i / 5f);
                    f.Box(V(0f, height * 0.845f, z), V(wide, 0.024f, hz * 0.075f), i % 2 == 0 ? gold : Swatch.ClothRed);
                }
                f.Lathe(V(0f, height * 0.78f, hz * 0.62f), 9, stackalloc Spin[] { new Spin(hx * 0.46f, 0f, gold), new Spin(hx * 0.45f, 0.06f, gold), new Spin(hx * 0.3f, 0.12f, gold), new Spin(0f, 0.135f, gold) });
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Leg(V(side * hx * 0.42f, height * 0.84f, hz * 0.78f), V(side * hx * 0.52f, height * 0.86f, hz * 0.26f), new Vector2(0.12f, 0.08f), new Vector2(0.14f, 0.06f), blue, PoiShapes.capBoth);
                    for (int k = 0; k < 3; k++) f.Box(V(side * hx * (0.44f + k * 0.03f), height * 0.892f, hz * (0.68f - k * 0.14f)), V(0.13f, 0.02f, 0.03f), gold);
                    f.Card(V(side * hx * 0.16f, height * 0.78f + 0.127f, hz * 0.68f), PoiShapes.toBack, 0.055f, 0.022f, Swatch.Black);
                    f.Leg(V(side * hx * 0.62f, height * 0.87f, hz * 0.2f), V(side * hx * -0.16f, height * 0.89f, hz * 0.36f), 0.07f, 0.05f, gold);
                }
                f.Leg(V(0f, height * 0.78f + 0.12f, hz * 0.56f), V(0f, height * 0.78f + 0.13f, hz * 0.4f), 0.05f, 0.03f, blue);
                f.Pipe(0.014f, 5, Swatch.ClothRed, true, stackalloc Vector3[] { V(0.06f, height * 0.92f, hz * 0.36f), V(0.2f, height * 0.92f, hz * 0.1f) });
            }
        }

        public static void TorchPost(ItemFrame f, int seed)
        {
            using (f.b.Role(PartRole.Embedded)) f.Timber(V(0f, -0.2f, 0f), V(0f, 1.98f, 0f), 0.075f, 0.06f, 7, Swatch.BarkDark, seed);
            for (int i = 0; i < 3; i++) f.Lathe(V(0f, 1.5f + i * 0.06f, 0f), 7, stackalloc Spin[] { new Spin(0.066f, 0f, Swatch.Leather), new Spin(0.08f, 0.012f, Swatch.Rope), new Spin(0.08f, 0.04f, Swatch.Rope), new Spin(0.064f, 0.052f, Swatch.Leather) });
            using (f.Piece(Swatch.MetalDark))
            {
                f.Lathe(V(0f, 1.95f, 0f), 8, stackalloc Spin[] { new Spin(0.07f, 0f, Swatch.MetalDark), new Spin(0.1f, 0.05f, Swatch.MetalPlateDark), new Spin(0.14f, 0.1f, Swatch.MetalDark), new Spin(0.12f, 0.1f, Swatch.Soot), new Spin(0f, 0.16f, Swatch.Soot) });
                for (int i = 0; i < 6; i++)
                {
                    Quaternion turn = PoiShapes.Yaw(i * 60f);
                    f.Pipe(0.012f, 4, Swatch.MetalPlateDark, true, stackalloc Vector3[] { turn * V(0f, 2.0f, 0.1f), turn * V(0f, 2.12f, 0.17f), turn * V(0f, 2.3f, 0.19f) });
                }
                f.Lathe(V(0f, 2.18f, 0f), 12, stackalloc Spin[] { new Spin(0.176f, 0f, Swatch.MetalDark), new Spin(0.19f, 0.004f, Swatch.MetalPlateDark), new Spin(0.19f, 0.03f, Swatch.MetalPlateDark), new Spin(0.176f, 0.034f, Swatch.MetalDark), new Spin(0.176f, 0f, Swatch.MetalDark) });
                for (int i = 0; i < 4; i++) f.Timber(V(Mathf.Cos(i * 1.57f) * 0.08f, 2.04f, Mathf.Sin(i * 1.57f) * 0.08f), V(Mathf.Cos(i * 1.57f + 1.2f) * 0.07f, 2.32f, Mathf.Sin(i * 1.57f + 1.2f) * 0.07f), 0.03f, 0.022f, 5, Swatch.Soot, seed + i);
            }
            f.b.Collide(f.origin + Vector3.up * 1.1f, new Vector3(0.2f, 2.2f, 0.2f));
        }

        public static void IceHole(ItemFrame f, int seed)
        {
            using (f.Piece(Swatch.SnowShadow))
            {
                f.Lathe(V(0f, -0.025f, 0f), 12, stackalloc Spin[] { new Spin(0.76f, -0.05f, Swatch.SnowMid), new Spin(0.68f, 0.11f, Swatch.Snow), new Spin(0.56f, 0.15f, Swatch.White), new Spin(0.46f, 0.13f, Swatch.Ice), new Spin(0.43f, 0.07f, Swatch.GlacierBlue), new Spin(0.36f, 0.072f, Swatch.WaterDeep), new Spin(0.24f, 0.072f, Swatch.WaterShallow), new Spin(0.2f, 0.078f, Swatch.Ice), new Spin(0.16f, 0.072f, Swatch.WaterDeep), new Spin(0f, 0.072f, Swatch.WaterDeep) });
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * 0.8f + PoiGoods.Pick(seed, i) * 0.5f;
                    float ring = 0.66f + PoiGoods.Pick(seed, i + 10) * 0.12f;
                    f.Lump(V(Mathf.Cos(angle) * ring, 0.09f, Mathf.Sin(angle) * ring), Quaternion.Euler(i * 30f, i * 50f, 0f), V(0.1f, 0.08f, 0.08f), 0, 0.2f, seed + i, i % 3 == 0 ? Swatch.Ice : i % 3 == 1 ? Swatch.White : Swatch.GlacierIce);
                }
            }
        }

        public static void IceSeat(ItemFrame f)
        {
            using (f.b.Role(PartRole.Embedded))
            {
                using (f.Piece(Swatch.WoodLight))
                {
                    f.Block(V(0f, 0.3f, 0f), V(0.4f, 0.05f, 0.34f), 0.012f, Swatch.WoodLight);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Leg(V(sx * 0.18f, -0.05f, sz * 0.15f), V(sx * 0.13f, 0.28f, sz * 0.1f), 0.04f, 0.05f, Swatch.WoodDark);
                    }
                    f.Cushion(V(0f, 0.345f, 0f), V(0.36f, 0.06f, 0.3f), 0.026f, Swatch.ClothRed);
                }
            }
            PoiFurniture.FishingRod(f, V(-0.12f, 0.36f, 0f), V(-0.7f, 1.16f, -0.1f), Swatch.ClothRed);
            f.Pipe(0.004f, 3, Swatch.White, false, stackalloc Vector3[] { V(-0.7f, 1.16f, -0.1f), V(-0.88f, 0.6f, -0.17f), V(-0.9f, 0.04f, -0.2f) });
            f.Ball(V(-0.9f, 0.05f, -0.2f), V(0.035f, 0.045f, 0.035f), 1, Swatch.ClothRed);
            PoiProps.Bucket(f, V(0.06f, 0f, 0.42f), 1.05f);
            f.Posed("peixe", V(0.06f, 0.25f, 0.42f), Quaternion.Euler(28f, 20f, 0f), 0.8f, PoiGoods.hideNone);
        }

        public static void Radome(ItemFrame f)
        {
            using (f.b.Role(PartRole.Embedded))
            {
                f.Lathe(V(0f, -0.2f, 0f), 12, stackalloc Spin[] { new Spin(1.9f, 0f, Swatch.ConcreteDark), new Spin(1.86f, 0.36f, Swatch.ConcreteDark), new Spin(1.76f, 0.42f, Swatch.StoneDust), new Spin(1.7f, 0.46f, Swatch.ConcreteDark), new Spin(1.7f, 1.1f, Swatch.Concrete), new Spin(1.82f, 1.14f, Swatch.MetalPlateDark), new Spin(1.82f, 1.3f, Swatch.MetalPlateDark), new Spin(1.7f, 1.34f, Swatch.MetalPlate) });
            }
            using (f.Piece(Swatch.ClothWhite))
            {
                int panel = 0;
                Vector3 dome = f.At(V(0f, 1.95f, 0f));
                f.b.kit.Blob(dome, V(1.86f, 1.76f, 1.86f), 2, 0f, 1, direction => panel++ % 5 == 0 ? Swatch.FloorTile : panel % 3 == 0 ? Swatch.PlasterWhite : Swatch.White);
                for (int i = 0; i < 10; i++)
                {
                    Quaternion turn = PoiShapes.Yaw(i * 36f);
                    f.Box(turn * V(0f, 1.24f, 1.79f), turn, V(0.1f, 0.24f, 0.12f), Swatch.MetalDark);
                }
                f.Lathe(V(0f, 3.66f, 0f), 7, stackalloc Spin[] { new Spin(0.2f, 0f, Swatch.MetalPlateDark), new Spin(0.18f, 0.1f, Swatch.MetalPlate), new Spin(0.08f, 0.12f, Swatch.MetalDark), new Spin(0.07f, 0.24f, Swatch.ClothRed), new Spin(0f, 0.3f, Swatch.MushroomRed) });
            }
            using (f.Piece(Swatch.MetalPlateDark))
            {
                f.Block(V(0f, 0.72f, 1.68f), V(0.96f, 1.16f, 0.2f), 0.02f, Swatch.MetalPlateDark);
                f.Panel(V(0f, 0.7f, 1.79f), V(0.8f, 1.06f, 0.05f), 0.08f, 0.016f, Swatch.ClothOlive, Swatch.TundraMoss);
                f.Handle(V(0.26f, 0.7f, 1.815f), 0.2f, true, 0.05f, 0.016f, Swatch.MetalLight);
                f.Card(V(0f, 0.98f, 1.8035f), 0.3f, 0.14f, Swatch.ClothYellow);
                f.Card(V(0f, 0.98f, 1.8075f), 0.22f, 0.02f, Swatch.ClothBlack);
                f.Block(V(-1.76f, 0.5f, 0.4f), PoiShapes.Yaw(-77f), V(0.5f, 0.66f, 0.26f), 0.02f, Swatch.MetalPlate);
                f.Pipe(0.03f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { V(-1.84f, 0.84f, 0.42f), V(-1.86f, 1.1f, 0.42f), V(-1.74f, 1.3f, 0.4f) });
            }
        }

        public static void Cannon(ItemFrame f)
        {
            const Swatch paint = Swatch.ClothKhaki;
            const Swatch steel = Swatch.MetalPlateDark;
            Swatch dark = PoiTones.Dark(paint);
            for (int side = -1; side <= 1; side += 2) PoiVehicles.SpokedWheel(f.b, f.At(V(side * 0.7f, 0.46f, 0.1f)), f.rotation * Vector3.right, 0.47f, Swatch.ClothBlack, paint);
            using (f.b.Role(PartRole.Embedded))
            {
                f.Drum(V(0f, -0.1f, 0.1f), 0.2f, 0.42f, 8, 0.03f, Swatch.MetalDark);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Leg(V(side * 0.7f, 0.0f, -1.5f), V(side * 0.16f, 0.46f, 0.0f), 0.12f, 0.14f, paint);
                    f.Leg(V(side * 0.72f, -0.12f, -1.56f), V(side * 0.7f, 0.2f, -1.44f), new Vector2(0.26f, 0.05f), new Vector2(0.18f, 0.05f), steel, PoiShapes.capBoth);
                }
            }
            using (f.Piece(paint))
            {
                f.Pipe(0.06f, 7, Swatch.MetalDark, false, stackalloc Vector3[] { V(-0.74f, 0.46f, 0.1f), V(0.74f, 0.46f, 0.1f) });
                f.Block(V(0f, 0.62f, 0.02f), V(0.44f, 0.36f, 0.6f), 0.04f, paint);
                for (int side = -1; side <= 1; side += 2) f.Shape(V(side * 0.2f, 0.74f, 0.02f), PoiShapes.Yaw(-90f), 0.06f, 0.012f, dark, stackalloc Vector2[] { new Vector2(-0.28f, 0f), new Vector2(0.24f, 0f), new Vector2(0.12f, 0.34f), new Vector2(-0.08f, 0.38f) });
                for (int side = -1; side <= 1; side += 2) f.Shape(V(side * 0.42f, 0.42f, 0.42f), PoiShapes.Pitch(-14f), 0.035f, 0.01f, paint, stackalloc Vector2[] { new Vector2(-0.28f, 0f), new Vector2(0.3f, 0f), new Vector2(0.34f, 0.5f), new Vector2(0.18f, 0.92f), new Vector2(-0.28f, 0.92f), new Vector2(-0.28f, 0.68f) });
                ItemFrame g = f.Sub(V(0f, 0.98f, 0.02f), PoiShapes.Pitch(-14f));
                g.Lathe(V(0f, 0f, -0.52f), PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0f, 0f, steel), new Spin(0.13f, 0f, steel), new Spin(0.15f, 0.04f, Swatch.MetalDark), new Spin(0.15f, 0.4f, Swatch.MetalDark), new Spin(0.12f, 0.44f, steel), new Spin(0.11f, 1.1f, paint), new Spin(0.095f, 1.12f, dark), new Spin(0.08f, 2.3f, paint), new Spin(0.13f, 2.32f, steel), new Spin(0.13f, 2.42f, steel), new Spin(0.09f, 2.44f, Swatch.MetalDark), new Spin(0.09f, 2.48f, Swatch.MetalDark), new Spin(0.13f, 2.5f, steel), new Spin(0.13f, 2.62f, steel), new Spin(0.075f, 2.62f, Swatch.MetalDark), new Spin(0.06f, 2.46f, Swatch.Black), new Spin(0f, 2.46f, Swatch.Black) });
                g.Lathe(V(0f, -0.17f, -0.1f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0f, 0f, steel), new Spin(0.055f, 0f, steel), new Spin(0.055f, 0.9f, Swatch.MetalLight), new Spin(0f, 0.9f, Swatch.MetalLight) });
                g.Block(V(0f, 0.02f, -0.46f), V(0.36f, 0.32f, 0.16f), 0.03f, steel);
                f.Lathe(V(-0.26f, 0.78f, -0.16f), PoiShapes.Yaw(-90f) * PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0.02f, 0f, Swatch.MetalDark), new Spin(0.02f, 0.12f, Swatch.MetalDark), new Spin(0.13f, 0.12f, Swatch.MetalLight), new Spin(0.13f, 0.145f, Swatch.MetalLight), new Spin(0.1f, 0.145f, Swatch.MetalDark), new Spin(0f, 0.14f, Swatch.MetalDark) });
            }
            for (int i = 0; i < 4; i++) f.Lathe(V(1.06f + (i % 2) * 0.16f, 0f, -0.62f - (i / 2) * 0.17f), 7, stackalloc Spin[] { new Spin(0.06f, 0f, Swatch.BrassDark), new Spin(0.06f, 0.36f, Swatch.Brass), new Spin(0.055f, 0.37f, Swatch.ClothRed), new Spin(0.05f, 0.44f, steel), new Spin(0.02f, 0.58f, steel), new Spin(0f, 0.6f, steel) });
        }

        public static void GateLeaf(ItemFrame f, Quaternion leaf, Vector3 center, int side)
        {
            bool wood = f.b.biome == Biome.Desert;
            Swatch frame = wood ? Swatch.WoodDark : Swatch.MetalPlateDark;
            ItemFrame g = f.Sub(center, leaf);
            using (g.Piece(wood ? Swatch.PlankDark : Swatch.MetalPlate))
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    g.Block(V(s * 1.45f, 0f, 0f), V(0.1f, 2.4f, 0.1f), 0.014f, frame);
                    g.Block(V(0f, s * 1.15f, 0f), V(2.9f, 0.1f, 0.1f), 0.014f, frame);
                }
                g.Block(V(0f, 0f, 0f), V(2.8f, 0.09f, 0.09f), 0.014f, frame);
                if (wood)
                {
                    for (int i = 0; i < 11; i++) g.Box(V((i - 5) * 0.255f, 0f, 0f), V(0.246f, 2.24f, 0.05f - (i & 1) * 0.008f), i % 3 == 0 ? Swatch.PlankLight : i % 3 == 1 ? Swatch.PlankDark : Swatch.WoodLight);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        g.Box(V(-side * -0.6f, k * 0.72f, 0f), V(1.7f, 0.1f, 0.075f), Swatch.MetalDark);
                        for (int i = 0; i < 5; i++) g.Bolt(V(side * (1.3f - i * 0.36f), k * 0.72f, 0.0375f), PoiShapes.toFront, 0.024f, 0.014f, Swatch.MetalLight);
                    }
                }
                else
                {
                    for (int i = 0; i < 14; i++) g.Box(V((i - 6.5f) * 0.2f, 0f, 0f), V(0.196f, 2.2f, (i & 1) == 0 ? 0.034f : 0.058f), (i & 1) == 0 ? Swatch.MetalPlate : Swatch.MetalLight);
                    g.Leg(V(-1.36f, -1.06f, 0.04f), V(1.36f, 1.06f, 0.04f), new Vector2(0.075f, 0.04f), new Vector2(0.075f, 0.04f), frame, PoiShapes.capNone);
                    g.Leg(V(-1.36f, -1.06f, -0.04f), V(1.36f, 1.06f, -0.04f), new Vector2(0.075f, 0.04f), new Vector2(0.075f, 0.04f), frame, PoiShapes.capNone);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Quaternion face = PoiShapes.Yaw(s > 0 ? 0f : 180f);
                        g.Block(V(0f, 0.6f, s * 0.045f), face, V(0.9f, 0.4f, 0.02f), 0.006f, Swatch.ClothRed);
                        g.Card(V(0f, 0.66f, s * 0.0595f), face, 0.72f, 0.07f, Swatch.White);
                        g.Card(V(0f, 0.53f, s * 0.0595f), face, 0.5f, 0.05f, Swatch.White);
                    }
                }
                g.Handle(V(-side * 1.28f, 0.1f, 0.04f), 0.3f, true, 0.07f, 0.02f, Swatch.MetalDark);
                for (int k = -1; k <= 1; k += 2) g.Drum(V(side * 1.5f, k * 0.86f - 0.1f, 0f), 0.05f, 0.2f, 7, 0.01f, Swatch.MetalDark);
            }
        }

        public static void GatePillar(ItemFrame f, float height, Swatch wall, Swatch top)
        {
            using (f.b.Role(PartRole.Embedded))
            {
                using (f.Piece(top))
                {
                    int rows = Mathf.Max(4, Mathf.RoundToInt((height + 0.6f) / 0.62f));
                    float row = (height + 0.6f) / rows;
                    f.Stand(V(0f, -0.3f, 0f), Quaternion.identity, V(0.86f, height + 0.88f, 0.86f), 0f, PoiTones.Dark(top), top);
                    for (int i = 0; i < rows; i++) f.Block(V(0f, (i + 0.5f) * row, 0f), V(0.92f, row - 0.02f, 0.92f), 0.03f, i % 2 == 0 ? top : wall);
                    f.Block(V(0f, 0.05f, 0f), V(1.12f, 0.5f, 1.12f), 0.035f, PoiTones.Dark(top));
                }
            }
            using (f.Piece(wall))
            {
                f.Loft(V(0f, height + 0.58f, 0f), Quaternion.identity, top, PoiTones.Light(wall), PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.5f, 0.5f, 0.03f, top), new Hoop(0.05f, 0.58f, 0.58f, 0.03f, wall), new Hoop(0.17f, 0.58f, 0.58f, 0.03f, wall, PoiTones.Light(wall)), new Hoop(0.34f, 0.2f, 0.2f, 0.02f, PoiTones.Light(wall)) });
                f.Lathe(V(0f, height + 0.9f, 0f), 8, stackalloc Spin[] { new Spin(0.12f, 0f, Swatch.MetalDark), new Spin(0.14f, 0.05f, Swatch.MetalDark), new Spin(0.11f, 0.07f, Swatch.Flash), new Spin(0.13f, 0.26f, Swatch.Flash), new Spin(0.16f, 0.28f, Swatch.MetalDark), new Spin(0.04f, 0.38f, Swatch.MetalPlateDark), new Spin(0f, 0.4f, Swatch.MetalDark) });
                for (int i = 0; i < 4; i++) f.Box(PoiShapes.Yaw(i * 90f + 45f) * V(0f, height + 1.06f, 0.135f), PoiShapes.Yaw(i * 90f + 45f), V(0.02f, 0.22f, 0.02f), Swatch.MetalDark);
            }
        }

        public static void Brazier(ItemFrame f, Swatch stone, int seed)
        {
            Swatch dark = PoiTones.Dark(stone);
            Swatch light = PoiTones.Light(stone);
            f.Lathe(V(0f, 0f, 0f), 10, stackalloc Spin[] { new Spin(0.56f, 0f, dark), new Spin(0.56f, 0.14f, stone), new Spin(0.5f, 0.18f, light), new Spin(0.36f, 0.24f, stone), new Spin(0.31f, 0.5f, stone), new Spin(0.33f, 0.74f, stone), new Spin(0.42f, 0.84f, light), new Spin(0.5f, 0.9f, stone), new Spin(0.5f, 1.02f, stone), new Spin(0.4f, 1.06f, dark), new Spin(0.36f, 1.1f, dark) });
            using (f.Piece(Swatch.MetalDark))
            {
                f.Staves(V(0f, 1.06f, 0f), Quaternion.identity, 12, Swatch.MetalDark, Swatch.MetalPlateDark, stackalloc Spin[] { new Spin(0.24f, 0f, Swatch.MetalDark), new Spin(0.5f, 0.12f, Swatch.MetalDark), new Spin(0.7f, 0.32f, Swatch.MetalDark), new Spin(0.77f, 0.42f, Swatch.MetalPlateDark), new Spin(0.77f, 0.47f, Swatch.MetalPlate), new Spin(0.69f, 0.47f, Swatch.MetalPlateDark), new Spin(0.6f, 0.3f, Swatch.Soot), new Spin(0f, 0.24f, Swatch.Soot) });
                for (int i = 0; i < 4; i++)
                {
                    Quaternion turn = PoiShapes.Yaw(i * 90f + 20f);
                    f.Pipe(0.026f, 5, Swatch.MetalPlateDark, true, stackalloc Vector3[] { turn * V(0f, 1.0f, 0.46f), turn * V(0f, 1.2f, 0.72f), turn * V(0f, 1.42f, 0.82f), turn * V(0f, 1.6f, 0.76f) });
                }
                for (int i = 0; i < 6; i++)
                {
                    float angle = i * 1.05f + PoiGoods.Pick(seed, i);
                    f.Timber(V(Mathf.Cos(angle) * 0.42f, 1.36f, Mathf.Sin(angle) * 0.42f), V(Mathf.Cos(angle + 2.6f) * 0.16f, 1.52f, Mathf.Sin(angle + 2.6f) * 0.16f), 0.055f, 0.045f, 6, i % 2 == 0 ? Swatch.Soot : Swatch.BarkDark, seed + i);
                }
            }
        }

        public static void MossStone(ItemFrame f, float height, bool broken, int seed)
        {
            const Swatch stone = Swatch.StoneBlock;
            const Swatch dark = Swatch.StoneBlockDark;
            bool cave = f.b.biome == Biome.Cavern;
            Swatch moss = cave ? Swatch.CavernMoss : Swatch.TreantMoss;
            Swatch damp = cave ? Swatch.CavernMossDark : Swatch.MossGreen;
            f.Block(V(0f, 0.1f, 0f), V(1.96f, 0.8f, 1.96f), 0.06f, dark);
            f.Block(V(0f, 0.58f, 0f), V(1.6f, 0.2f, 1.6f), 0.05f, stone);
            using (f.Piece(stone))
            {
                float top = height + 0.25f;
                int rows = Mathf.Max(2, Mathf.RoundToInt((top - 0.66f) / 0.98f));
                float row = (top - 0.66f) / rows;
                f.Stand(V(0f, 0.6f, 0f), Quaternion.identity, V(1.2f, top - 0.7f, 1.2f), 0f, Swatch.SlateDark, Swatch.SlateDark);
                for (int i = 0; i < rows; i++)
                {
                    float grow = (PoiGoods.Pick(seed, i) - 0.5f) * 0.07f;
                    float turn = (PoiGoods.Pick(seed, i + 20) - 0.5f) * 3f;
                    Swatch tone = PoiGoods.Pick(seed, i + 40) < 0.26f ? dark : PoiGoods.Pick(seed, i + 40) > 0.8f ? Swatch.RockLight : stone;
                    bool last = broken && i == rows - 1;
                    f.Block(V(0f, 0.66f + (i + 0.5f) * row, 0f), Quaternion.Euler(last ? 5f : 0f, turn, last ? -4f : 0f), V(1.3f + grow, row - 0.03f, 1.3f + grow), 0.05f, tone);
                    if (last || i % 2 == 1) continue;
                    for (int face = 0; face < 4; face++)
                    {
                        Quaternion facing = PoiShapes.Yaw(turn + face * 90f);
                        Rune(f, V(0f, 0.66f + (i + 0.5f) * row, 0f) + facing * V(0f, 0f, 0.65f + grow * 0.5f), facing, 0.17f, seed + i * 5 + face, dark);
                    }
                }
                if (broken)
                {
                    for (int i = 0; i < 4; i++) f.Lump(V((PoiGoods.Pick(seed, i + 60) - 0.5f) * 0.8f, top + 0.02f, (PoiGoods.Pick(seed, i + 70) - 0.5f) * 0.8f), Quaternion.Euler(i * 40f, i * 60f, 0f), V(0.3f, 0.2f, 0.26f), 0, 0.2f, seed + i, i % 2 == 0 ? stone : dark);
                }
            }
            using (f.b.Role(PartRole.Vegetation))
            {
                if (!broken)
                {
                    f.Cushion(V(0f, height + 0.3f, 0f), V(1.46f, 0.2f, 1.46f), 0.08f, moss, damp, cave ? Swatch.CavernMossDark : Swatch.LeafDark);
                    for (int i = 0; i < 7; i++)
                    {
                        Quaternion turn = PoiShapes.Yaw(i * 51f + seed % 30);
                        float drop = 0.4f + PoiGoods.Pick(seed, i + 80) * 0.9f;
                        float x = (PoiGoods.Pick(seed, i + 90) - 0.5f) * 0.9f;
                        Quaternion face = PoiShapes.Yaw((i % 4) * 90f);
                        f.Shape(V(0f, height + 0.3f, 0f) + face * V(x, 0f, 0.7f), face, 0.05f, 0f, i % 2 == 0 ? moss : damp, stackalloc Vector2[] { new Vector2(-0.16f, 0f), new Vector2(-0.12f, -drop * 0.6f), new Vector2(-0.02f, -drop), new Vector2(0.06f, -drop * 0.55f), new Vector2(0.17f, 0f) });
                    }
                }
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * 1.6f + PoiGoods.Pick(seed, i + 100);
                    PoiFlora.Tuft(f, V(Mathf.Cos(angle) * 1.1f, -0.02f, Mathf.Sin(angle) * 1.1f), 0.42f, 0.24f, cave ? Swatch.CavernGrassTip : Swatch.LeafLight, cave ? Swatch.CavernGrass : Swatch.LeafMid, seed + i);
                }
            }
        }

        public static void Rune(ItemFrame f, Vector3 center, Quaternion turn, float size, int seed, Swatch swatch)
        {
            int kind = Mathf.FloorToInt(PoiGoods.Pick(seed, 9) * 4f);
            void Mark(float x, float y, float w, float h, float roll) => f.Card(center + turn * (V(x, y, 0f) * size + V(0f, 0f, 0.0045f)), turn * PoiShapes.Roll(roll), w * size, h * size, swatch);
            switch (kind)
            {
                case 0:
                    Mark(0f, 0f, 0.26f, 2f, 0f);
                    Mark(0.42f, 0.5f, 1f, 0.24f, -32f);
                    Mark(0.42f, 0.0f, 1f, 0.24f, -32f);
                    break;
                case 1:
                    Mark(-0.5f, 0f, 0.26f, 2f, 0f);
                    Mark(0.5f, 0f, 0.26f, 2f, 0f);
                    Mark(0f, 0f, 1.2f, 0.26f, 28f);
                    break;
                case 2:
                    Mark(0f, 0f, 0.26f, 2f, 0f);
                    Mark(-0.32f, 0.62f, 0.9f, 0.24f, 42f);
                    Mark(0.32f, 0.62f, 0.9f, 0.24f, -42f);
                    break;
                default:
                    Mark(0f, 0.6f, 0.9f, 0.9f, 45f);
                    Mark(0f, 0.6f, 0.4f, 0.4f, 45f);
                    Mark(0f, -0.4f, 0.26f, 1.2f, 0f);
                    break;
            }
        }

        public static void IceSpire(ItemFrame f, float height, int seed)
        {
            Crystal(f, V(0f, -0.15f, 0f), Quaternion.Euler(0f, seed % 60, (PoiGoods.Pick(seed, 1) - 0.5f) * 5f), 1.0f, height + 0.15f, Swatch.Ice, Swatch.GlacierIce, Swatch.GlacierBlue);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.3f + PoiGoods.Pick(seed, i + 5);
                float size = i == 0 ? 0.55f : 0.32f + PoiGoods.Pick(seed, i + 15) * 0.2f;
                float reach = 0.62f + PoiGoods.Pick(seed, i + 25) * 0.25f;
                float tall = height * (i == 0 ? 0.55f : 0.2f + PoiGoods.Pick(seed, i + 35) * 0.2f);
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                using (f.b.Role(PartRole.Embedded)) Crystal(f, outward * reach - V(0f, 0.15f, 0f), Quaternion.Euler(outward.z * 13f, i * 40f, -outward.x * 13f), size, tall, Swatch.IceDark, Swatch.Ice, Swatch.GlacierBlue);
            }
            using (f.b.Role(PartRole.Ground)) f.Mottled(V(0f, 0.04f, 0f), Quaternion.identity, V(1.55f, 0.42f, 1.55f), 2, 0.09f, seed, Swatch.Snow, Swatch.White, Swatch.SnowShadow);
        }

        static void Crystal(
            ItemFrame f,
            Vector3 foot,
            Quaternion turn,
            float radius,
            float height,
            Swatch main,
            Swatch light,
            Swatch dark)
        {
            using (f.Sub(foot).Piece(main))
            {
                const int sides = 6;
                System.Span<float> levels = stackalloc float[] { 0f, 0.34f, 0.72f };
                System.Span<float> widths = stackalloc float[] { 0.92f, 1f, 0.68f };
                Vector3 At(int i, int k) => foot + turn * V(Mathf.Cos(i * Mathf.PI / 3f) * radius * widthOf(k), heightOf(k), Mathf.Sin(i * Mathf.PI / 3f) * radius * widthOf(k));
                float widthOf(int k) => k == 0 ? 0.92f : k == 1 ? 1f : 0.68f;
                float heightOf(int k) => height * (k == 0 ? 0f : k == 1 ? 0.34f : 0.72f);
                Vector3 inside = f.At(foot + turn * V(0f, height * 0.3f, 0f));
                Vector3 tip = f.At(foot + turn * V(radius * 0.14f, height, radius * 0.08f));
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    Swatch tone = i % 3 == 0 ? light : i % 3 == 1 ? main : dark;
                    for (int k = 0; k + 1 < levels.Length; k++) f.b.kit.QuadAround(f.At(At(i, k)), f.At(At(j, k)), f.At(At(j, k + 1)), f.At(At(i, k + 1)), inside, k == 0 ? tone : i % 3 == 0 ? Swatch.White : tone);
                    f.b.kit.TriangleAround(f.At(At(i, 2)), f.At(At(j, 2)), tip, inside, i % 2 == 0 ? Swatch.White : light);
                }
            }
        }

        public static void Obelisk(ItemFrame f, float height, bool broken, int seed)
        {
            const Swatch stone = Swatch.Sandstone;
            const Swatch dark = Swatch.SandstoneDark;
            Swatch light = PoiTones.Light(stone);
            f.Block(V(0f, 0.1f, 0f), V(2.0f, 0.8f, 2.0f), 0.05f, dark);
            f.Block(V(0f, 0.6f, 0f), V(1.62f, 0.22f, 1.62f), 0.045f, stone);
            const float low = 0.6364f;
            const float high = 0.3889f;
            float top = height + 0.5f;
            using (f.Piece(stone))
            {
                float Half(float y) => Mathf.Lerp(low, high, Mathf.Clamp01((y - 0.5f) / height));
                f.Loft(Vector3.zero, Quaternion.identity, dark, dark, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0.68f, Half(0.68f), Half(0.68f), 0.04f, stone, light), new Hoop(top * 0.34f, Half(top * 0.34f), Half(top * 0.34f), 0.04f, stone, light), new Hoop(top * 0.34f, Half(top * 0.34f) + 0.025f, Half(top * 0.34f) + 0.025f, 0.04f, dark), new Hoop(top * 0.34f + 0.16f, Half(top * 0.34f) + 0.02f, Half(top * 0.34f) + 0.02f, 0.04f, dark), new Hoop(top * 0.34f + 0.16f, Half(top * 0.36f), Half(top * 0.36f), 0.04f, stone, light), new Hoop(top, Half(top), Half(top), 0.04f, stone, light) });
                int marks = Mathf.Max(1, Mathf.FloorToInt((top - 1.4f) / 0.62f));
                for (int face = 0; face < 4; face++)
                {
                    Quaternion turn = PoiShapes.Yaw(face * 90f);
                    float slope = Mathf.Atan2(low - high, height) * Mathf.Rad2Deg;
                    for (int i = 0; i < marks; i++)
                    {
                        float y = 1.15f + i * 0.62f;
                        if (Mathf.Abs(y - top * 0.34f - 0.08f) < 0.32f) continue;
                        Quaternion facing = turn * PoiShapes.Pitch(-slope);
                        Rune(f, turn * V(0f, y, Half(y) + 0.001f), facing, 0.14f, seed + i * 7 + face, i % 3 == 0 ? Swatch.Gold : i % 3 == 1 ? Swatch.ClothBlue : Swatch.RedRockDark);
                    }
                }
            }
            if (!broken)
            {
                f.Loft(V(0f, top, 0f), Quaternion.identity, Swatch.BrassDark, Swatch.Gold, PoiShapes.capLow, stackalloc Hoop[] { new Hoop(0f, high + 0.05f, high + 0.05f, 0.02f, Swatch.BrassDark), new Hoop(0.09f, high + 0.05f, high + 0.05f, 0.02f, Swatch.Gold), new Hoop(0.98f, 0.012f, 0.012f, 0f, Swatch.Gold) });
                return;
            }
            for (int i = 0; i < 5; i++) f.Lump(V((PoiGoods.Pick(seed, i + 60) - 0.5f) * 0.6f, top + 0.03f, (PoiGoods.Pick(seed, i + 70) - 0.5f) * 0.6f), Quaternion.Euler(i * 40f, i * 60f, 0f), V(0.26f, 0.22f, 0.24f), 0, 0.2f, seed + i, i % 2 == 0 ? stone : dark);
        }

        public static void Fallen(ItemFrame f, float length, Swatch stone, int seed)
        {
            using (f.Piece(stone))
            {
                Swatch dark = PoiTones.Dark(stone);
                if (stone == Swatch.IceDark)
                {
                    f.Loft(V(0f, -length * 0.5f, 0f), Quaternion.identity, Swatch.GlacierBlue, Swatch.White, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.38f, 0.42f, 0.18f, Swatch.IceDark), new Hoop(length * 0.18f, 0.55f, 0.54f, 0.24f, Swatch.Ice, Swatch.GlacierIce), new Hoop(length * 0.6f, 0.53f, 0.55f, 0.24f, Swatch.IceDark, Swatch.Ice), new Hoop(length * 0.86f, 0.36f, 0.4f, 0.16f, Swatch.GlacierIce, Swatch.White), new Hoop(length, 0.12f, 0.14f, 0.05f, Swatch.White) });
                    return;
                }
                int rows = Mathf.Max(2, Mathf.RoundToInt(length / 0.95f));
                float row = length / rows;
                for (int i = 0; i < rows; i++)
                {
                    float roll = PoiGoods.Pick(seed, i);
                    f.Block(V((roll - 0.5f) * 0.08f, -length * 0.5f + (i + 0.5f) * row, (PoiGoods.Pick(seed, i + 9) - 0.5f) * 0.08f), Quaternion.Euler(0f, (roll - 0.5f) * 8f, i == rows - 1 ? 5f : 0f), V(1.1f, row - 0.025f, 1.1f), 0.05f, roll < 0.3f ? dark : roll > 0.8f ? PoiTones.Light(stone) : stone);
                }
                f.Lump(V(0f, length * 0.5f, 0f), Quaternion.identity, V(0.42f, 0.16f, 0.4f), 0, 0.2f, seed, dark);
                if (f.b.biome == Biome.Island) f.Lump(V(-0.5f, 0f, 0f), Quaternion.identity, V(0.12f, length * 0.32f, 0.4f), 1, 0.12f, seed + 3, Swatch.TreantMoss);
            }
        }

        public static void Dais(ItemFrame f, Swatch stone, Swatch dark, Swatch rune)
        {
            Swatch light = PoiTones.Light(stone);
            using (f.b.Piece(PartShape.Prism, f.origin, f.rotation, dark))
            {
                f.Lathe(V(0f, -0.2f, 0f), 24, stackalloc Spin[] { new Spin(7.42f, 0f, PoiTones.Dark(dark)), new Spin(7.3f, 0.22f, PoiTones.Dark(dark)), new Spin(4.1f, 0.52f, PoiTones.Dark(dark)), new Spin(4.1f, 0.6f, PoiTones.Dark(dark)) });
                for (int ring = 0; ring < 3; ring++)
                {
                    int slabs = 24 - ring * 4;
                    float outer = 7.36f - ring * 1.05f;
                    for (int i = 0; i < slabs; i++)
                    {
                        float arc = 360f / slabs;
                        float start = (i + ring * 0.5f) * arc;
                        int roll = (i * 7 + ring * 5) % 11;
                        f.Arc(Vector3.zero, start + 0.35f, start + arc - 0.35f, outer - 1.03f, outer, -0.15f, 0.4f + (roll == 3 ? 0.012f : 0f), 0.035f, roll < 3 ? stone : roll == 5 ? PoiTones.Dark(dark) : dark);
                    }
                }
            }
            using (f.b.Piece(PartShape.Prism, f.origin + Vector3.up * 0.4f, f.rotation, stone))
            {
                for (int ring = 0; ring < 3; ring++)
                {
                    int slabs = 16 - ring * 4;
                    float outer = 4.32f - ring * 1.34f;
                    for (int i = 0; i < slabs; i++)
                    {
                        float arc = 360f / slabs;
                        float start = (i + ring * 0.5f) * arc + 5.5f;
                        int roll = (i * 5 + ring * 3) % 9;
                        f.Arc(Vector3.zero, start + 0.5f, start + arc - 0.5f, Mathf.Max(0.02f, outer - 1.32f), outer, 0.3f, 0.8f, 0.035f, roll < 2 ? dark : roll == 4 ? light : stone);
                    }
                }
                for (int i = 0; i < 8; i++)
                {
                    Quaternion turn = PoiShapes.Yaw(i * 45f);
                    Rune(f, turn * V(0f, 0.802f, 3.66f), turn * PoiShapes.toBack, 0.24f, i * 13 + 5, rune);
                }
            }
        }

        public static void Shrine(ItemFrame f, Swatch stone, Swatch dark, Swatch rune)
        {
            Swatch light = PoiTones.Light(stone);
            using (f.Piece(dark))
            {
                f.Block(V(0f, 0.88f, 0f), V(2.56f, 0.18f, 1.6f), 0.035f, stone);
                f.Loft(V(0f, 0.96f, 0f), Quaternion.identity, dark, dark, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 1.12f, 0.64f, 0.05f, dark), new Hoop(0.1f, 1.02f, 0.54f, 0.05f, dark, stone), new Hoop(0.5f, 1.0f, 0.52f, 0.05f, dark, stone), new Hoop(0.6f, 1.14f, 0.64f, 0.05f, stone) });
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int end = -1; end <= 1; end += 2) f.Loft(V(side * 1.02f, 0.94f, end * 0.52f), Quaternion.identity, stone, light, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, 0.15f, 0.15f, 0.03f, stone), new Hoop(0.1f, 0.11f, 0.11f, 0.03f, light), new Hoop(0.46f, 0.1f, 0.1f, 0.03f, stone, light), new Hoop(0.6f, 0.15f, 0.15f, 0.03f, stone) });
                }
                f.Loft(V(0f, 1.54f, 0f), Quaternion.identity, stone, light, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 1.18f, 0.68f, 0.05f, stone), new Hoop(0.05f, 1.24f, 0.74f, 0.05f, light), new Hoop(0.22f, 1.24f, 0.74f, 0.05f, stone, light), new Hoop(0.26f, 1.2f, 0.7f, 0.05f, light) });
                for (int i = 0; i < 5; i++)
                {
                    for (int face = -1; face <= 1; face += 2) f.Panel(V((i - 2) * 0.36f, 1.3f, face * 0.546f), PoiShapes.Yaw(face > 0 ? 0f : 180f), V(0.3f, 0.34f, 0.03f), 0.03f, 0.01f, stone, dark);
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Lathe(V(side * 0.98f, 1.8f, 0.36f), 7, stackalloc Spin[] { new Spin(0.075f, 0f, Swatch.White), new Spin(0.06f, 0.03f, Swatch.White), new Spin(0.055f, 0.2f, Swatch.White), new Spin(0.03f, 0.21f, Swatch.PlasterCream), new Spin(0f, 0.19f, Swatch.PlasterCream) });
                    f.Lathe(V(side * 1.06f, 1.8f, 0.18f), 7, stackalloc Spin[] { new Spin(0.065f, 0f, Swatch.White), new Spin(0.05f, 0.03f, Swatch.White), new Spin(0.045f, 0.12f, Swatch.White), new Spin(0f, 0.11f, Swatch.PlasterCream) });
                }
            }
            BeastSkull(f.Sub(V(-0.92f, 1.8f, -0.32f), PoiShapes.Yaw(-24f)), 0.62f);
        }

        public static void Grave(ItemFrame f, int kind, Swatch stone, int seed)
        {
            Swatch dark = PoiTones.Dark(stone);
            Swatch light = PoiTones.Light(stone);
            float lean = (PoiGoods.Pick(seed, 1) - 0.5f) * 7f;
            ItemFrame g = f.Sub(V(0f, -0.1f, -0.55f), Quaternion.Euler(lean * 0.6f, 0f, lean));
            if (kind == 1)
            {
                bool wood = f.b.biome == Biome.Tundra;
                Swatch main = wood ? Swatch.WoodDark : Swatch.MetalDark;
                using (g.Piece(main))
                {
                    if (wood)
                    {
                        g.Timber(V(0f, 0f, 0f), V(0f, 1.12f, 0f), 0.05f, 0.046f, 6, Swatch.WoodDark, seed);
                        g.Timber(V(-0.27f, 0.84f, 0.02f), V(0.27f, 0.86f, 0.02f), 0.044f, 0.042f, 6, Swatch.BarkLight, seed + 1);
                        g.Block(V(0f, 0.85f, 0.02f), V(0.13f, 0.13f, 0.13f), 0.04f, Swatch.Rope);
                    }
                    else
                    {
                        g.Block(V(0f, 0.12f, 0f), V(0.4f, 0.2f, 0.26f), 0.03f, dark);
                        g.Shape(V(0f, 0.2f, 0f), Quaternion.identity, 0.06f, 0.014f, Swatch.MetalDark, stackalloc Vector2[] { new Vector2(-0.04f, 0f), new Vector2(0.04f, 0f), new Vector2(0.034f, 0.56f), new Vector2(0.2f, 0.56f), new Vector2(0.27f, 0.52f), new Vector2(0.27f, 0.68f), new Vector2(0.2f, 0.64f), new Vector2(0.034f, 0.64f), new Vector2(0.034f, 0.84f), new Vector2(0.075f, 0.92f), new Vector2(-0.075f, 0.92f), new Vector2(-0.034f, 0.84f), new Vector2(-0.034f, 0.64f), new Vector2(-0.2f, 0.64f), new Vector2(-0.27f, 0.68f), new Vector2(-0.27f, 0.52f), new Vector2(-0.2f, 0.56f), new Vector2(-0.034f, 0.56f) });
                        g.Lathe(V(0f, 0.8f, -0.025f), PoiShapes.toFront, 9, stackalloc Spin[] { new Spin(0.15f, 0f, Swatch.MetalPlateDark), new Spin(0.15f, 0.05f, Swatch.MetalPlateDark), new Spin(0.12f, 0.05f, Swatch.MetalDark), new Spin(0.12f, 0f, Swatch.MetalDark) });
                    }
                }
            }
            else
            {
                using (g.Piece(stone))
                {
                    g.Block(V(0f, 0.08f, 0.01f), V(kind == 0 ? 0.76f : 0.64f, 0.2f, 0.28f), 0.025f, dark);
                    if (kind == 0) g.Shape(V(0f, 0.16f, 0f), Quaternion.identity, 0.15f, 0.022f, stone, light, stone, stackalloc Vector2[] { new Vector2(-0.3f, 0f), new Vector2(0.3f, 0f), new Vector2(0.3f, 0.6f), new Vector2(0.26f, 0.64f), new Vector2(0.2f, 0.65f), new Vector2(0.15f, 0.77f), new Vector2(0.06f, 0.85f), new Vector2(-0.06f, 0.85f), new Vector2(-0.15f, 0.77f), new Vector2(-0.2f, 0.65f), new Vector2(-0.26f, 0.64f), new Vector2(-0.3f, 0.6f) });
                    else g.Shape(V(0f, 0.16f, 0f), Quaternion.identity, 0.16f, 0.022f, stone, light, stone, stackalloc Vector2[] { new Vector2(-0.25f, 0f), new Vector2(0.25f, 0f), new Vector2(0.25f, 0.42f), new Vector2(0.2f, 0.56f), new Vector2(0.1f, 0.64f), new Vector2(-0.1f, 0.64f), new Vector2(-0.2f, 0.56f), new Vector2(-0.25f, 0.42f) });
                    float z = kind == 0 ? 0.075f : 0.08f;
                    float y = kind == 0 ? 0.66f : 0.5f;
                    g.Card(V(0f, y + 0.02f, z + 0.0045f), 0.035f, 0.2f, dark);
                    g.Card(V(0f, y + 0.055f, z + 0.0065f), 0.13f, 0.035f, dark);
                    for (int i = 0; i < 3; i++) g.Card(V(0f, y - 0.14f - i * 0.065f, z + 0.0045f), (i == 2 ? 0.2f : 0.34f) * (kind == 0 ? 1f : 0.84f), 0.026f, dark);
                    if (PoiGoods.Pick(seed, 3) < 0.4f && f.b.biome == Biome.Island) g.Lump(V(kind == 0 ? -0.26f : 0.2f, 0.3f, 0.05f), Quaternion.identity, V(0.09f, 0.16f, 0.07f), 1, 0.15f, seed, Swatch.TreantMoss);
                }
            }
            Swatch soil = f.b.biome == Biome.Tundra ? Swatch.SnowShadow : f.b.biome == Biome.Desert ? Swatch.DesertSandDark : Swatch.Soil;
            Swatch crown = f.b.biome == Biome.Tundra ? Swatch.Snow : f.b.biome == Biome.Desert ? Swatch.DesertSand : Swatch.GrassDark;
            using (f.b.Role(PartRole.Ground))
            {
                using (f.Piece(soil))
                {
                    f.Loft(V(0f, -0.1f, 0.3f), Quaternion.identity, soil, crown, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.4f, 0.8f, 0.14f, soil), new Hoop(0.14f, 0.37f, 0.77f, 0.14f, soil), new Hoop(0.21f, 0.26f, 0.66f, 0.12f, crown, soil), new Hoop(0.24f, 0.12f, 0.48f, 0.06f, crown) });
                    for (int i = 0; i < 10; i++)
                    {
                        float angle = i * Mathf.PI * 0.2f;
                        f.Lump(V(Mathf.Cos(angle) * 0.41f, 0.02f, 0.3f + Mathf.Sin(angle) * 0.8f), Quaternion.Euler(0f, i * 40f, 0f), V(0.075f, 0.05f, 0.065f), 0, 0.16f, seed + i, i % 3 == 0 ? dark : stone);
                    }
                }
            }
        }

        public static void Bouquet(ItemFrame f, Vector3 foot, Swatch bloom, int seed)
        {
            using (f.Sub(foot).Piece(bloom))
            {
                f.Lathe(foot, 7, stackalloc Spin[] { new Spin(0.04f, 0f, Swatch.Clay), new Spin(0.06f, 0.07f, Swatch.Clay), new Spin(0.066f, 0.1f, Swatch.RoofTile), new Spin(0.045f, 0.1f, Swatch.Soil), new Spin(0f, 0.09f, Swatch.Soil) });
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * 1.7f;
                    PoiFlora.Flower(f, foot + V(Mathf.Cos(angle) * 0.02f, 0.08f, Mathf.Sin(angle) * 0.02f), 0.15f + i * 0.02f, 0.05f, bloom, seed + i);
                }
            }
        }

        public static void Colossus(ItemFrame f)
        {
            const Swatch stone = Swatch.Sandstone;
            const Swatch dark = Swatch.SandstoneDark;
            Swatch light = PoiTones.Light(stone);
            using (f.b.Role(PartRole.Embedded)) f.Block(V(0f, 0.36f, 0f), V(1.5f, 1.32f, 1.5f), 0.05f, dark);
            f.Mosaic(V(0f, 0.62f, 0.758f), Quaternion.identity, new Vector2(1.16f, 0.42f), new[] { "b..r.bb.g..b..rr", "bb.r..b.gg.bb..r", "b.rr.bb..g.b..rr" }, Paint);
            using (f.Piece(stone))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Block(V(side * 0.2f, 1.08f, 0.16f), V(0.28f, 0.16f, 0.56f), 0.04f, dark);
                    f.Loft(V(side * 0.2f, 1.1f, 0f), Quaternion.identity, stone, stone, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, 0.15f, 0.17f, 0.05f, stone), new Hoop(0.5f, 0.17f, 0.2f, 0.06f, stone, light), new Hoop(0.9f, 0.19f, 0.21f, 0.06f, stone, light) });
                    f.Leg(V(side * 0.42f, 2.82f, 0f), V(side * 0.46f, 2.2f, 0.06f), 0.22f, 0.18f, stone);
                    f.Leg(V(side * 0.46f, 2.24f, 0.06f), V(side * 0.12f, 2.44f, 0.32f), 0.17f, 0.14f, stone);
                    f.Lathe(V(side * 0.455f, 2.3f, 0.05f), 8, stackalloc Spin[] { new Spin(0.12f, 0f, Swatch.Gold), new Spin(0.135f, 0.02f, Swatch.Gold), new Spin(0.135f, 0.1f, Swatch.Gold), new Spin(0.12f, 0.12f, Swatch.BrassDark) });
                }
                f.Loft(V(0f, 1.7f, 0f), Quaternion.identity, dark, stone, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.42f, 0.28f, 0.08f, Swatch.ClothBlue), new Hoop(0.42f, 0.36f, 0.25f, 0.08f, Swatch.ClothNavy), new Hoop(0.42f, 0.38f, 0.27f, 0.08f, Swatch.Gold), new Hoop(0.5f, 0.38f, 0.27f, 0.08f, Swatch.Gold), new Hoop(0.5f, 0.34f, 0.24f, 0.08f, stone, light), new Hoop(1.0f, 0.46f, 0.28f, 0.1f, stone, light), new Hoop(1.2f, 0.42f, 0.25f, 0.1f, Swatch.Gold), new Hoop(1.3f, 0.2f, 0.18f, 0.06f, Swatch.ClothBlue) });
                f.Shape(V(0f, 1.74f, 0.29f), PoiShapes.Pitch(-3f), 0.05f, 0.012f, Swatch.Gold, stackalloc Vector2[] { new Vector2(-0.14f, 0.44f), new Vector2(-0.1f, 0f), new Vector2(0.1f, 0f), new Vector2(0.14f, 0.44f) });
                f.Loft(V(0f, 3.0f, 0.02f), Quaternion.identity, stone, stone, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.17f, 0.17f, 0.06f, stone), new Hoop(0.12f, 0.24f, 0.25f, 0.08f, stone, light), new Hoop(0.46f, 0.27f, 0.27f, 0.09f, stone, light), new Hoop(0.62f, 0.24f, 0.24f, 0.09f, stone) });
                f.Loft(V(0f, 2.86f, -0.06f), Quaternion.identity, Swatch.ClothBlue, Swatch.Gold, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.42f, 0.16f, 0.06f, Swatch.ClothBlue), new Hoop(0.12f, 0.43f, 0.18f, 0.06f, Swatch.Gold), new Hoop(0.24f, 0.42f, 0.2f, 0.06f, Swatch.ClothBlue), new Hoop(0.36f, 0.41f, 0.22f, 0.06f, Swatch.Gold), new Hoop(0.5f, 0.39f, 0.24f, 0.06f, Swatch.ClothBlue), new Hoop(0.66f, 0.35f, 0.28f, 0.08f, Swatch.Gold), new Hoop(0.84f, 0.26f, 0.24f, 0.08f, Swatch.ClothBlue), new Hoop(0.92f, 0.14f, 0.14f, 0.05f, Swatch.Gold) });
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Box(V(side * 0.1f, 3.36f, 0.292f), V(0.1f, 0.045f, 0.02f), Swatch.Black);
                    f.Box(V(side * 0.17f, 3.35f, 0.284f), PoiShapes.Roll(side * -10f), V(0.08f, 0.02f, 0.02f), Swatch.Black);
                }
                f.Leg(V(0f, 3.38f, 0.28f), V(0f, 3.27f, 0.34f), 0.05f, 0.07f, light);
                f.Box(V(0f, 3.2f, 0.288f), V(0.13f, 0.025f, 0.02f), dark);
                f.Leg(V(0f, 3.1f, 0.24f), V(0f, 2.84f, 0.32f), 0.075f, 0.1f, Swatch.Gold);
                f.Leg(V(0f, 3.62f, 0.22f), V(0f, 3.86f, 0.32f), 0.05f, 0.03f, Swatch.Gold);
                f.Ball(V(0f, 3.89f, 0.33f), V(0.05f, 0.045f, 0.06f), 0, Swatch.ClothRed);
                f.Leg(V(-0.1f, 2.46f, 0.36f), V(-0.36f, 3.1f, 0.34f), 0.045f, 0.045f, Swatch.Gold);
                f.Leg(V(0.1f, 2.46f, 0.36f), V(0.4f, 3.02f, 0.34f), 0.05f, 0.05f, Swatch.ClothBlue);
            }
        }

        public static void GoldHeap(ItemFrame f, Vector3 foot, float size, int seed)
        {
            using (f.Sub(foot).Piece(Swatch.Gold))
            {
                f.Mottled(foot + V(0f, -0.03f * size, 0f), PoiShapes.Yaw(PoiGoods.Pick(seed, 1) * 360f), V(0.44f, 0.27f, 0.4f) * size, 2, 0.09f, seed, Swatch.Gold, Swatch.Coin, Swatch.BrassDark);
                f.Mottled(foot + V(0.24f, -0.03f, 0.2f) * size, PoiShapes.Yaw(PoiGoods.Pick(seed, 2) * 360f), V(0.26f, 0.16f, 0.24f) * size, 1, 0.1f, seed + 3, Swatch.Gold, Swatch.Coin, Swatch.BrassDark);
                for (int i = 0; i < 38; i++)
                {
                    float angle = i * 2.4f + PoiGoods.Pick(seed, i + 90) * 0.4f;
                    float ring = Mathf.Sqrt((i + 0.6f) / 38f) * 1.16f;
                    bool loose = ring > 0.94f;
                    float slope = Mathf.Min(ring, 0.9f);
                    float y = loose ? 0.004f + (i & 1) * 0.012f : 0.255f * size * Mathf.Sqrt(1f - slope * slope) - 0.03f * size;
                    Vector3 normal = loose ? Vector3.up : V(Mathf.Cos(angle) * slope / 0.44f, Mathf.Sqrt(1f - slope * slope) / 0.27f, Mathf.Sin(angle) * slope / 0.4f).normalized;
                    Quaternion lie = Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler((PoiGoods.Pick(seed, i) - 0.5f) * (loose ? 0f : 34f), i * 47f, (PoiGoods.Pick(seed, i + 30) - 0.5f) * (loose ? 0f : 34f));
                    Coin(f, foot + V(Mathf.Cos(angle) * ring * 0.44f * size, y, Mathf.Sin(angle) * ring * 0.4f * size), lie, 0.05f, i);
                }
                for (int stack = 0; stack < 3; stack++)
                {
                    float angle = PoiGoods.Pick(seed, stack + 140) * 2f + stack * 2.1f;
                    Vector3 spot = foot + V(Mathf.Cos(angle) * 0.56f * size, 0f, Mathf.Sin(angle) * 0.52f * size);
                    int coins = 3 + Mathf.FloorToInt(PoiGoods.Pick(seed, stack + 150) * 5f);
                    for (int k = 0; k < coins; k++) Coin(f, spot + V((PoiGoods.Pick(seed, stack * 9 + k + 160) - 0.5f) * 0.014f, k * 0.017f, (PoiGoods.Pick(seed, stack * 9 + k + 190) - 0.5f) * 0.014f), PoiShapes.Yaw(k * 23f), 0.052f, k + stack);
                }
                f.Lathe(foot + V(0.12f, 0.2f, 0.06f) * size, Quaternion.Euler(34f, 0f, -26f), 9, stackalloc Spin[] { new Spin(0.06f, 0f, Swatch.BrassDark), new Spin(0.055f, 0.012f, Swatch.Coin), new Spin(0.016f, 0.03f, Swatch.Gold), new Spin(0.026f, 0.06f, Swatch.Coin), new Spin(0.015f, 0.09f, Swatch.Gold), new Spin(0.066f, 0.13f, Swatch.Gold), new Spin(0.08f, 0.17f, Swatch.ClothRed), new Spin(0.082f, 0.2f, Swatch.Coin), new Spin(0.086f, 0.235f, Swatch.Flash), new Spin(0.07f, 0.235f, Swatch.BrassDark), new Spin(0f, 0.14f, Swatch.Velvet) });
                Crown(f.Sub(foot + V(-0.13f, 0.215f, 0.04f) * size, Quaternion.Euler(-16f, 30f, 14f)));
                for (int i = 0; i < 7; i++)
                {
                    float angle = i * 0.9f + PoiGoods.Pick(seed, i + 60);
                    float ring = 0.34f + PoiGoods.Pick(seed, i + 70) * 0.5f;
                    Swatch gem = i % 4 == 0 ? Swatch.ClothRed : i % 4 == 1 ? Swatch.Crystal : i % 4 == 2 ? Swatch.LeafLight : Swatch.LichPurple;
                    Vector3 spot = foot + V(Mathf.Cos(angle) * ring * 0.44f * size, 0.27f * size * Mathf.Sqrt(1f - ring * ring) - 0.015f * size, Mathf.Sin(angle) * ring * 0.4f * size);
                    f.Lathe(spot, Quaternion.Euler(i * 23f, i * 61f, 20f), 6, stackalloc Spin[] { new Spin(0f, -0.03f, PoiTones.Dark(gem)), new Spin(0.036f, 0.008f, PoiTones.Dark(gem)), new Spin(0.036f, 0.016f, gem), new Spin(0.02f, 0.034f, PoiTones.Light(gem)), new Spin(0f, 0.034f, Swatch.White) });
                }
                f.Pipe(0.007f, 4, Swatch.White, true, stackalloc Vector3[] { foot + V(0.3f, 0.14f, -0.2f) * size, foot + V(0.36f, 0.1f, -0.26f) * size, foot + V(0.46f, 0.035f, -0.27f) * size, foot + V(0.53f, 0.012f, -0.2f) * size, foot + V(0.58f, 0.012f, -0.1f) * size });
            }
        }

        static void Coin(ItemFrame f, Vector3 foot, Quaternion turn, float radius, int index)
        {
            f.Lathe(foot, turn, 7, stackalloc Spin[] { new Spin(radius, 0f, Swatch.BrassDark), new Spin(radius, 0.013f, Swatch.Brass), new Spin(radius * 0.78f, 0.015f, index % 3 == 0 ? Swatch.Flash : Swatch.Coin), new Spin(0f, 0.013f, index % 2 == 0 ? Swatch.Gold : Swatch.Brass) });
        }

        static void Crown(ItemFrame f)
        {
            f.Lathe(Vector3.zero, 10, stackalloc Spin[] { new Spin(0.085f, 0f, Swatch.Brass), new Spin(0.095f, 0f, Swatch.BrassDark), new Spin(0.097f, 0.03f, Swatch.Coin), new Spin(0.092f, 0.036f, Swatch.Gold), new Spin(0.096f, 0.07f, Swatch.Gold), new Spin(0.086f, 0.07f, Swatch.Flash), new Spin(0.082f, 0.005f, Swatch.BrassDark) });
            for (int i = 0; i < 5; i++)
            {
                Quaternion turn = PoiShapes.Yaw(i * 72f);
                f.Leg(turn * V(0f, 0.062f, 0.091f), turn * V(0f, 0.135f, 0.102f), new Vector2(0.05f, 0.01f), new Vector2(0.012f, 0.008f), Swatch.Gold, PoiShapes.capBoth);
                f.Ball(turn * V(0f, 0.142f, 0.103f), Vector3.one * 0.013f, 0, Swatch.Flash);
                f.Ball(turn * V(0f, 0.018f, 0.097f), Vector3.one * 0.012f, 0, i % 2 == 0 ? Swatch.ClothRed : Swatch.ClothBlue);
            }
        }
    }
}
