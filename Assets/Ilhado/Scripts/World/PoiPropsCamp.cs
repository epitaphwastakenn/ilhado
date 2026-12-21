using UnityEngine;

namespace Ilhado
{
    public static partial class PoiProps
    {
        public static void Tent(PoiBuild b, Vector3 position, float yaw, float length, Swatch cloth)
        {
            const float halfWidth = 1.2f;
            const float height = 1.75f;
            float lowest = Lowest(b, position, yaw, halfWidth, length * 0.5f + 0.3f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch inside = PoiTones.Dark(cloth);
            Swatch hem = PoiTones.Dark(inside);
            Swatch light = PoiTones.Light(cloth);
            float half = length * 0.5f;
            using (b.Group("Barraca", PartRole.Prop))
            {
                using (f.Piece(cloth))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        int s = side;
                        f.Sheet(5, 4, V(0f, 0.5f, 0f), cloth, inside, hem, (u, v) =>
                        {
                            float ridge = Mathf.Sin(Mathf.PI * u) * 0.06f * (1f - v);
                            float belly = Mathf.Sin(Mathf.PI * v) * (0.05f + 0.06f * Mathf.Sin(Mathf.PI * u));
                            return V(s * (halfWidth * v - 0.825f * belly), height * (1f - v) - ridge - 0.566f * belly, Mathf.Lerp(-half, half, u));
                        });
                        f.Sheet(4, 3, V(s * 0.5f, 0.4f, half), inside, cloth, hem, (u, v) =>
                        {
                            float fold = Mathf.Sin(u * Mathf.PI * 2.4f) * 0.05f * v;
                            Vector3 edge = V(s * halfWidth * v, height * (1f - v), half);
                            Vector3 free = V(s * (halfWidth + 0.36f) * v, height * (1f - v), half + 0.5f * v);
                            return Vector3.Lerp(edge, free, u) + V(0f, 0f, fold);
                        });
                        for (int k = -1; k <= 1; k++) f.Leg(V(s * (halfWidth * 0.5f + 0.02f), height * 0.5f - 0.03f, k * half * 0.96f), V(s * 0.02f, height + 0.01f, k * half * 0.96f), new Vector2(0.012f, 0.05f), new Vector2(0.012f, 0.05f), light, PoiShapes.capNone);
                    }
                    f.Sheet(4, 3, V(0f, 0.5f, 0f), inside, inside, hem, (u, v) => V(Mathf.Lerp(-halfWidth, halfWidth, u) * v, height * (1f - v), -half - 0.02f - Mathf.Sin(Mathf.PI * v) * Mathf.Sin(Mathf.PI * u) * 0.06f));
                }
                f.Pipe(0.028f, 6, Swatch.WoodDark, true, stackalloc Vector3[] { V(0f, height + 0.02f, -half - 0.2f), V(0f, height + 0.02f, half + 0.2f) });
                for (int end = -1; end <= 1; end += 2)
                {
                    float z = end * (half + 0.09f);
                    for (int side = -1; side <= 1; side += 2) f.Pipe(0.026f, 6, Swatch.WoodLight, true, stackalloc Vector3[] { V(side * (halfWidth + 0.1f), -0.06f, z), V(-side * 0.14f, height + 0.24f, z + side * 0.025f) });
                    f.Block(V(0f, height + 0.03f, z), V(0.1f, 0.09f, 0.1f), 0.03f, Swatch.Rope);
                    Guy(f, V(0f, height + 0.02f, z), V(0f, -0.04f, end * (half + 1.0f)));
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = -1; k <= 1; k += 2) Guy(f, V(side * halfWidth * 0.62f, height * 0.36f, k * half * 0.5f), V(side * (halfWidth + 0.34f), -0.04f, k * half * 0.55f));
                }
                float sheet = Highest(b, position, yaw, halfWidth * 0.85f, half - 0.05f) - lowest + 0.1f;
                using (b.Role(PartRole.Ground)) f.Stand(V(0f, -0.12f, 0f), Quaternion.identity, V(halfWidth * 1.7f, sheet + 0.12f, length - 0.2f), 0.02f, hem, inside);
                Swatch bag = b.Pick(Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothOlive);
                using (b.Role(PartRole.Decor))
                {
                    SleepingBag(f, V(-0.35f, sheet, -0.02f), 0f, Mathf.Min(1.85f, length * 0.76f), bag);
                    using (f.Fine())
                    {
                        Lantern(f, V(0.46f, sheet, half * 0.45f));
                        f.Cushion(V(0.5f, sheet + 0.12f, -half * 0.42f), PoiShapes.Yaw(18f), V(0.36f, 0.24f, 0.3f), 0.09f, PoiTones.Dark(bag));
                        f.Block(V(0.5f, sheet + 0.15f, -half * 0.42f + 0.155f), PoiShapes.Yaw(18f), V(0.2f, 0.13f, 0.05f), 0.02f, bag);
                    }
                }
                f.Solid(new Vector3(-0.6f, 0.6f, 0f), new Vector3(0.2f, 1.2f, length));
                f.Solid(new Vector3(0.6f, 0.6f, 0f), new Vector3(0.2f, 1.2f, length));
                f.Solid(new Vector3(0f, 0.6f, -length * 0.5f), new Vector3(halfWidth * 1.6f, 1.2f, 0.1f));
            }
            b.ObstacleLine(f.At(new Vector3(0f, 0f, -length * 0.5f)), f.At(new Vector3(0f, 0f, length * 0.5f)), 1.1f);
        }

        static void Guy(ItemFrame f, Vector3 from, Vector3 peg)
        {
            f.Pipe(0.009f, 4, Swatch.Rope, false, stackalloc Vector3[] { from, Vector3.Lerp(from, peg, 0.5f) - V(0f, 0.02f, 0f), peg + V(0f, 0.08f, 0f) });
            Vector3 lean = (peg - from).normalized;
            using (f.b.Role(PartRole.Embedded)) f.Leg(peg - V(0f, 0.08f, 0f) - lean * 0.02f, peg + V(0f, 0.12f, 0f) + V(lean.x, 0f, lean.z) * 0.05f, 0.018f, 0.034f, Swatch.WoodLight);
        }

        public static void SleepingBag(ItemFrame f, Vector3 foot, float yaw, float length, Swatch cloth)
        {
            ItemFrame g = f.Sub(foot, PoiShapes.Yaw(yaw));
            Swatch light = PoiTones.Light(cloth);
            using (g.Piece(cloth))
            {
                g.Block(V(0f, 0.012f, 0f), V(0.68f, 0.024f, length * 1.04f), 0.008f, Swatch.ClothGray);
                int rolls = 7;
                for (int i = 0; i < rolls; i++)
                {
                    float t = i / (rolls - 1f);
                    float width = Mathf.Lerp(0.6f, 0.4f, t * t);
                    g.Cushion(V(0f, 0.075f, Mathf.Lerp(-length * 0.24f, length * 0.44f, t)), V(width, 0.12f, length * 0.125f), 0.036f, (i & 1) == 0 ? cloth : PoiTones.Dark(cloth));
                }
                g.Cushion(V(0f, 0.06f, -length * 0.38f), V(0.6f, 0.07f, length * 0.2f), 0.03f, light);
                g.Cushion(V(0f, 0.115f, -length * 0.39f), PoiShapes.Yaw(4f), V(0.42f, 0.09f, 0.26f), 0.04f, Swatch.White, Swatch.White, Swatch.FloorTile);
                g.Box(V(0.2f, 0.134f, length * 0.02f), V(0.018f, 0.012f, length * 0.56f), Swatch.MetalPlate);
            }
        }

        public static void Lantern(ItemFrame f, Vector3 foot)
        {
            using (f.Sub(foot).Round(Swatch.ClothRed))
            {
                f.Lathe(foot, 8, stackalloc Spin[] { new Spin(0.062f, 0f, Swatch.TimberRed), new Spin(0.066f, 0.04f, Swatch.ClothRed), new Spin(0.046f, 0.055f, Swatch.MushroomRed), new Spin(0.044f, 0.06f, Swatch.Glass), new Spin(0.052f, 0.1f, Swatch.Flash), new Spin(0.04f, 0.15f, Swatch.Glass), new Spin(0.055f, 0.152f, Swatch.ClothRed), new Spin(0.034f, 0.19f, Swatch.TimberRed), new Spin(0.02f, 0.2f, Swatch.MetalDark), new Spin(0f, 0.215f, Swatch.MetalDark) });
                f.Pipe(0.005f, 4, Swatch.MetalLight, false, stackalloc Vector3[] { foot + V(-0.062f, 0.1f, 0f), foot + V(-0.075f, 0.2f, 0f), foot + V(0f, 0.27f, 0f), foot + V(0.075f, 0.2f, 0f), foot + V(0.062f, 0.1f, 0f) });
            }
        }

        public static void BigTent(PoiBuild b, Vector3 position, float yaw, Swatch cloth)
        {
            const float width = 4.2f;
            const float length = 5.6f;
            const float wall = 1.5f;
            const float ridge = 2.9f;
            const float x = width * 0.5f;
            const float z = length * 0.5f;
            float lowest = Lowest(b, position, yaw, x, z);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            Swatch roof = PoiTones.Dark(cloth);
            Swatch inside = PoiTones.Dark(cloth);
            Swatch hem = PoiTones.Dark(roof);
            using (b.Group("Tenda", PartRole.Structure))
            {
                using (f.Piece(cloth))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        int s = side;
                        f.Sheet(10, 2, V(0f, 0.7f, 0f), cloth, inside, hem, (u, v) => V(s * (x + 0.012f - Mathf.Abs(Mathf.Sin(u * Mathf.PI * 5f)) * 0.05f * (0.4f + 0.6f * v)), wall * (1f - v), Mathf.Lerp(-z, z, u)));
                        f.Sheet(4, 2, V(s * 1.5f, 0.7f, 0f), cloth, inside, hem, (u, v) => V(s * Mathf.Lerp(1.04f, x, u), wall * (1f - v), z + 0.012f - Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2f)) * 0.04f * v));
                        for (int k = -1; k <= 1; k += 2) Window(f, V(s * (x + 0.03f), 0.92f, k * 1.25f), s, hem);
                        float run = x + 0.25f;
                        float rise = ridge - wall + 0.15f;
                        f.Sheet(6, 4, V(0f, 1.2f, 0f), roof, inside, hem, (u, v) =>
                        {
                            float sag = Mathf.Sin(Mathf.PI * v) * (0.04f + 0.05f * Mathf.Sin(Mathf.PI * u));
                            float dip = Mathf.Sin(Mathf.PI * u) * 0.06f * (1f - v);
                            return V(s * run * v, ridge + 0.05f - rise * v - sag - dip, Mathf.Lerp(-z - 0.16f, z + 0.16f, u));
                        });
                        f.Sheet(12, 1, V(0f, 1.2f, 0f), PoiTones.Light(roof), inside, PoiTones.Light(roof), (u, v) => V(s * (run + 0.01f), ridge + 0.05f - rise - v * (0.13f + 0.05f * Mathf.Abs(Mathf.Sin(u * Mathf.PI * 6f))), Mathf.Lerp(-z - 0.16f, z + 0.16f, u)));
                        FlapRoll(f, V(s * 1.02f, 0f, z + 0.04f), wall, cloth);
                    }
                    f.Sheet(10, 2, V(0f, 0.7f, 0f), cloth, inside, hem, (u, v) => V(Mathf.Lerp(-x, x, u), wall * (1f - v), -z - 0.012f + Mathf.Abs(Mathf.Sin(u * Mathf.PI * 5f)) * 0.04f * v));
                    for (int end = -1; end <= 1; end += 2)
                    {
                        int e = end;
                        f.Sheet(6, 3, V(0f, 1.6f, 0f), cloth, inside, cloth, (u, v) => V(Mathf.Lerp(-x, x, u) * v, ridge - 0.02f - (ridge - 0.02f - wall) * v, e * (z + 0.012f)));
                    }
                }
                for (int end = -1; end <= 1; end += 2)
                {
                    f.Pipe(0.045f, 7, Swatch.WoodDark, false, stackalloc Vector3[] { V(0f, 0f, end * (z - 0.1f)), V(0f, ridge - 0.04f, end * (z - 0.1f)) });
                    f.Pipe(0.03f, 6, Swatch.WoodLight, true, stackalloc Vector3[] { V(0f, ridge + 0.02f, end * (z + 0.1f)), V(0f, ridge + 0.34f, end * (z + 0.1f)) });
                    for (int side = -1; side <= 1; side += 2) f.Pipe(0.035f, 6, Swatch.WoodLight, true, stackalloc Vector3[] { V(side * (x + 0.05f), 0f, end * (z + 0.03f)), V(side * (x + 0.05f), wall + 0.08f, end * (z + 0.03f)) });
                }
                f.Pipe(0.04f, 6, Swatch.WoodDark, false, stackalloc Vector3[] { V(0f, ridge - 0.05f, -z), V(0f, ridge - 0.05f, z) });
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int k = -1; k <= 1; k++) Guy(f, V(side * (x + 0.24f), wall - 0.06f, k * (z - 0.05f)), V(side * (x + 0.56f), -0.04f, k * (z - 0.05f)));
                }
                using (b.Role(PartRole.Decor))
                {
                    f.Pipe(0.005f, 3, Swatch.Rope, false, stackalloc Vector3[] { V(0f, ridge - 0.08f, 0.2f), V(0f, 2.3f, 0.2f) });
                    Lantern(f, V(0f, 2.04f, 0.2f));
                }
                f.Solid(new Vector3(-width * 0.5f, 1f, 0f), new Vector3(0.1f, 2f, length));
                f.Solid(new Vector3(width * 0.5f, 1f, 0f), new Vector3(0.1f, 2f, length));
                f.Solid(new Vector3(0f, 1f, -length * 0.5f), new Vector3(width, 2f, 0.1f));
                f.Solid(new Vector3(-width * 0.3f - 0.32f, 1f, length * 0.5f), new Vector3(width * 0.4f - 0.64f + 0.2f, 2f, 0.1f));
                f.Solid(new Vector3(width * 0.3f + 0.32f, 1f, length * 0.5f), new Vector3(width * 0.4f - 0.64f + 0.2f, 2f, 0.1f));
            }
            b.ObstacleBox(f.origin, width, length);
        }

        static void Window(ItemFrame f, Vector3 center, int side, Swatch hem)
        {
            ItemFrame g = f.Sub(center, PoiShapes.Yaw(side * 90f));
            g.Card(V(0f, 0f, 0.004f), 0.72f, 0.44f, Swatch.ClothBlack);
            for (int k = 0; k < 4; k++) g.Box(V(-0.27f + k * 0.18f, 0f, 0.008f), V(0.012f, 0.44f, 0.006f), Swatch.MetalPlateDark);
            for (int k = 0; k < 2; k++) g.Box(V(0f, -0.08f + k * 0.16f, 0.008f), V(0.72f, 0.012f, 0.006f), Swatch.MetalPlateDark);
            for (int s = -1; s <= 1; s += 2)
            {
                g.Box(V(s * 0.375f, 0f, 0.008f), V(0.05f, 0.52f, 0.02f), hem);
                g.Box(V(0f, s * 0.24f, 0.008f), V(0.8f, 0.05f, 0.02f), hem);
                g.Box(V(s * 0.24f, 0.29f, 0.05f), V(0.03f, 0.16f, 0.13f), Swatch.Rope);
            }
            g.Pipe(0.055f, 7, PoiTones.Light(hem), true, stackalloc Vector3[] { V(-0.4f, 0.3f, 0.055f), V(0.4f, 0.3f, 0.055f) });
            Card2(g, V(0f, 0f, -0.075f));
        }

        static void Card2(ItemFrame g, Vector3 center)
        {
            g.Card(center, PoiShapes.Yaw(180f), 0.72f, 0.44f, Swatch.PlasterSky);
        }

        static void FlapRoll(ItemFrame f, Vector3 foot, float height, Swatch cloth)
        {
            Swatch dark = PoiTones.Dark(cloth);
            f.Loft(foot, Quaternion.identity, dark, cloth, PoiShapes.capBoth, stackalloc Hoop[]
            {
                new Hoop(0.03f, 0.1f, 0.09f, 0.04f, dark),
                new Hoop(0.3f, 0.12f, 0.1f, 0.045f, cloth, dark),
                new Hoop(0.66f, 0.07f, 0.065f, 0.03f, dark, cloth),
                new Hoop(0.7f, 0.075f, 0.07f, 0.03f, Swatch.Rope),
                new Hoop(0.75f, 0.075f, 0.07f, 0.03f, Swatch.Rope),
                new Hoop(0.79f, 0.07f, 0.065f, 0.03f, dark),
                new Hoop(1.1f, 0.115f, 0.095f, 0.04f, cloth, dark),
                new Hoop(height - 0.02f, 0.08f, 0.06f, 0.03f, dark, cloth)
            });
        }

        public static void LeanTo(PoiBuild b, Vector3 position, float yaw, Swatch cover)
        {
            float lowest = Lowest(b, position, yaw, 1.3f, 0.9f);
            var f = new ItemFrame(b, new Vector3(position.x, lowest, position.z), yaw);
            int seed = PoiGoods.Seed(b, position);
            using (b.Group("Abrigo", PartRole.Prop))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    using (b.Role(PartRole.Embedded))
                    {
                        f.Timber(V(side * 1.2f, -0.15f, 0.72f), V(side * 1.2f, 1.7f, 0.7f), 0.065f, 0.055f, 7, Swatch.BarkDark, seed + side);
                        f.Timber(V(side * 1.2f, -0.1f, 0.24f), V(side * 1.2f, 0.9f, 0.68f), 0.045f, 0.038f, 6, Swatch.BarkLight, seed + side + 4);
                    }
                    f.Block(V(side * 1.2f, 1.64f, 0.7f), V(0.16f, 0.17f, 0.16f), 0.05f, Swatch.Rope);
                }
                f.Timber(V(-1.4f, 1.65f, 0.7f), V(1.4f, 1.66f, 0.7f), 0.06f, 0.052f, 7, Swatch.BarkDark, seed + 9);
                using (b.Role(PartRole.Decor))
                {
                    for (int i = 0; i < 5; i++) f.Timber(V(-1.08f + i * 0.54f, 1.76f, 0.82f), V(-1.08f + i * 0.54f + (PoiGoods.Pick(seed, i) - 0.5f) * 0.08f, 0.0f, -0.82f), 0.036f, 0.03f, 6, Swatch.BarkLight, seed + i + 20);
                }
                using (f.Piece(cover))
                {
                    if (cover == Swatch.Tarp) TarpCover(f, cover);
                    else SlabCover(f, cover, seed, b.biome == Biome.Tundra);
                }
                Swatch blanket = b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOlive);
                using (b.Role(PartRole.Decor))
                {
                    f.Cushion(V(0f, 0.065f, 0.05f), V(0.94f, 0.13f, 1.94f), 0.05f, Swatch.HayDark, Swatch.Hay, Swatch.BrassDark);
                    SleepingBag(f, V(0f, 0.118f, 0.04f), 180f, 1.72f, blanket);
                    for (int i = 0; i < 10; i++)
                    {
                        float x = (PoiGoods.Pick(seed, 40 + i) - 0.5f) * 1.0f;
                        float z = (PoiGoods.Pick(seed, 60 + i) - 0.5f) * 1.9f;
                        f.Leg(V(Mathf.Sign(x) * 0.44f, 0.05f, z), V(Mathf.Sign(x) * (0.56f + PoiGoods.Pick(seed, i + 80) * 0.08f), 0.04f, z + 0.05f), new Vector2(0.02f, 0.01f), new Vector2(0.008f, 0.004f), i % 2 == 0 ? Swatch.Hay : Swatch.DuneLight, PoiShapes.capNone);
                    }
                }
                f.Solid(new Vector3(0f, 0.8f, -0.2f), new Vector3(2.5f, 1.6f, 0.2f));
            }
            b.Obstacle(position, 1.2f);
        }

        static void TarpCover(ItemFrame f, Swatch cover)
        {
            Swatch dark = PoiTones.Dark(cover);
            f.Sheet(6, 4, V(0f, 0.3f, 0.6f), cover, dark, dark, (u, v) =>
            {
                float sag = Mathf.Sin(Mathf.PI * v) * Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2f)) * 0.09f;
                return V(Mathf.Lerp(-1.27f, 1.27f, u), 1.78f * (1f - v) + 0.02f - sag * 0.7f, Mathf.Lerp(0.78f, -0.86f, v) + sag * 0.6f);
            });
            f.Sheet(6, 1, V(0f, 0.3f, 0f), PoiTones.Light(cover), dark, dark, (u, v) => V(Mathf.Lerp(-1.27f, 1.27f, u), 1.8f - v * (0.18f + Mathf.Abs(Mathf.Sin(u * Mathf.PI * 3f)) * 0.05f), 0.785f + v * 0.05f));
            for (int i = 0; i < 4; i++) f.Block(V(-1.2f + i * 0.8f, 1.7f, 0.72f), V(0.05f, 0.18f, 0.17f), 0.02f, Swatch.Rope);
            for (int side = -1; side <= 1; side += 2) Guy(f, V(side * 1.24f, 0.12f, -0.8f), V(side * 1.36f, -0.05f, -1.0f));
        }

        static void SlabCover(ItemFrame f, Swatch cover, int seed, bool snow)
        {
            Quaternion slope = Quaternion.Euler(-47.7f, 0f, 0f);
            bool leaves = cover == Swatch.LeafDark;
            for (int row = 0; row < 4; row++)
            {
                float t = 0.13f + row * 0.245f;
                Vector3 middle = V(0f, Mathf.Lerp(0f, 1.78f, t) + 0.05f + row * 0.012f, Mathf.Lerp(-0.86f, 0.78f, t) - 0.03f);
                int slabs = leaves ? 9 : 7;
                for (int i = 0; i < slabs; i++)
                {
                    float x = (i - (slabs - 1) * 0.5f) * 2.5f / slabs;
                    float jitter = (PoiGoods.Pick(seed, row * 11 + i) - 0.5f) * 0.09f;
                    if (leaves) f.Leaf(middle + V(x, 0.3f, 0.28f), middle + V(x + jitter, 0.03f, -0.01f), middle + V(x + jitter * 2f, -0.36f, -0.34f), 0.42f, (i + row) % 3 == 0 ? Swatch.LeafMid : cover, Swatch.PineDark);
                    else f.Block(middle + V(x, jitter * 0.7f, jitter * 0.7f), slope * PoiShapes.Roll((i & 1) * 2f - 1f), V(2.5f / slabs - 0.014f, 0.034f, 0.66f), 0.01f, (i + row) % 3 == 0 ? PoiTones.Light(cover) : (i + row) % 3 == 1 ? cover : PoiTones.Dark(cover));
                }
            }
            if (!snow) return;
            f.Cushion(V(0f, 1.36f, 0.33f), slope, V(2.36f, 0.12f, 0.98f), 0.055f, Swatch.Snow);
            f.Cushion(V(-0.42f, 0.62f, -0.36f), slope, V(1.3f, 0.09f, 0.62f), 0.044f, Swatch.Snow);
        }

        public static void Totem(PoiBuild b, Vector3 position, float yaw, Swatch first, Swatch second)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            Swatch firstDark = PoiTones.Dark(first);
            Swatch secondDark = PoiTones.Dark(second);
            Swatch accent = second == Swatch.Gold ? Swatch.ClothRed : Swatch.ClothYellow;
            using (b.Group("Totem", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Loft(V(0f, -0.1f, 0f), Quaternion.identity, firstDark, first, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.34f, 0.33f, 0.12f, firstDark), new Hoop(0.12f, 0.31f, 0.3f, 0.11f, firstDark), new Hoop(0.5f, 0.325f, 0.315f, 0.11f, first, firstDark), new Hoop(0.76f, 0.3f, 0.29f, 0.1f, first, PoiTones.Light(first)), new Hoop(0.8f, 0.33f, 0.32f, 0.11f, accent), new Hoop(0.84f, 0.33f, 0.32f, 0.11f, accent) });
                }
                using (f.Piece(first))
                {
                    Eyes(f, 0.52f, 0.31f, 0.13f, 0.062f, Swatch.White);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * 0.13f, 0.615f, 0.325f), PoiShapes.Roll(side * 14f), V(0.2f, 0.05f, 0.06f), 0.014f, firstDark);
                        f.Lathe(V(side * 0.29f, 0.66f, 0.04f), PoiShapes.Yaw(side * 60f) * PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.1f, 0f, firstDark), new Spin(0.09f, 0.05f, first), new Spin(0.055f, 0.03f, secondDark), new Spin(0f, 0.03f, secondDark) });
                    }
                    f.Loft(V(0f, 0.36f, 0.29f), PoiShapes.toFront, first, PoiTones.Light(first), PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.15f, 0.12f, 0.04f, first), new Hoop(0.09f, 0.12f, 0.1f, 0.04f, PoiTones.Light(first)), new Hoop(0.13f, 0.09f, 0.075f, 0.03f, PoiTones.Light(first)) });
                    f.Block(V(0f, 0.42f, 0.42f), V(0.1f, 0.055f, 0.05f), 0.018f, Swatch.Black);
                    f.Box(V(0f, 0.295f, 0.41f), V(0.17f, 0.05f, 0.034f), Swatch.TimberRedDark);
                    for (int i = 0; i < 4; i++) f.Leg(V(-0.06f + i * 0.04f, 0.322f, 0.43f), V(-0.06f + i * 0.04f, 0.282f, 0.432f), 0.032f, 0.008f, Swatch.White);
                }
                using (f.Piece(second))
                {
                    f.Loft(V(0f, 0.74f, 0f), Quaternion.identity, second, second, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.33f, 0.32f, 0.11f, second), new Hoop(0.06f, 0.345f, 0.335f, 0.12f, secondDark), new Hoop(0.56f, 0.335f, 0.325f, 0.12f, second, secondDark), new Hoop(0.64f, 0.3f, 0.29f, 0.1f, secondDark), new Hoop(0.68f, 0.32f, 0.31f, 0.11f, Swatch.White), new Hoop(0.72f, 0.32f, 0.31f, 0.11f, Swatch.White) });
                    Eyes(f, 1.2f, 0.335f, 0.15f, 0.08f, accent);
                    f.Loft(V(0f, 1.06f, 0.3f), PoiShapes.Pitch(100f), accent, accent, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, 0.1f, 0.09f, 0.03f, accent), new Hoop(0.16f, 0.075f, 0.06f, 0.025f, PoiTones.Light(accent), accent), new Hoop(0.27f, 0.012f, 0.012f, 0.004f, PoiTones.Dark(accent), accent, 0f, 0.05f) });
                    f.Box(V(0f, 0.935f, 0.345f), V(0.24f, 0.035f, 0.02f), Swatch.Black);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int k = 0; k < 3; k++) f.Box(V(side * 0.35f, 0.94f + k * 0.11f, 0.04f), PoiShapes.Pitch(24f), V(0.024f, 0.04f, 0.34f), k == 1 ? Swatch.White : Swatch.Black);
                    }
                }
                using (f.Piece(first))
                {
                    f.Loft(V(0f, 1.44f, 0f), Quaternion.identity, first, first, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.3f, 0.29f, 0.1f, first), new Hoop(0.08f, 0.31f, 0.3f, 0.11f, firstDark), new Hoop(0.52f, 0.29f, 0.28f, 0.1f, first, firstDark), new Hoop(0.6f, 0.26f, 0.25f, 0.09f, PoiTones.Light(first)) });
                    Eyes(f, 1.78f, 0.285f, 0.115f, 0.05f, Swatch.White);
                    f.Leg(V(0f, 1.62f, 0.33f), V(0f, 1.86f, 0.285f), new Vector2(0.1f, 0.09f), new Vector2(0.06f, 0.04f), PoiTones.Light(first), PoiShapes.capBoth);
                    f.Lathe(V(0f, 1.545f, 0.285f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.085f, 0f, secondDark), new Spin(0.08f, 0.035f, second), new Spin(0.05f, 0.02f, Swatch.Black), new Spin(0f, 0.02f, Swatch.Black) });
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int k = 0; k < 2; k++) f.Box(V(side * 0.19f, 1.64f - k * 0.05f, 0.298f), PoiShapes.Roll(side * -12f), V(0.13f, 0.024f, 0.02f), k == 0 ? second : Swatch.White);
                        Wing(f, side, first, second, accent);
                    }
                }
                using (f.Piece(second))
                {
                    f.Lathe(V(0f, 2.0f, 0f), 8, stackalloc Spin[] { new Spin(0.3f, 0f, accent), new Spin(0.31f, 0.02f, accent), new Spin(0.31f, 0.08f, accent), new Spin(0.27f, 0.09f, PoiTones.Dark(accent)), new Spin(0f, 0.09f, firstDark) });
                    for (int i = 0; i < 7; i++)
                    {
                        float lean = (i - 3) * 13f;
                        Swatch feather = i % 2 == 0 ? second : Swatch.White;
                        f.Shape(V(0f, 2.05f, -0.05f - Mathf.Abs(i - 3) * 0.012f), PoiShapes.Roll(-lean) * PoiShapes.Pitch(-6f), 0.024f, 0.006f, feather, stackalloc Vector2[] { new Vector2(-0.025f, 0f), new Vector2(0.025f, 0f), new Vector2(0.05f, 0.18f), new Vector2(0.03f, 0.27f), new Vector2(0f, 0.31f), new Vector2(-0.03f, 0.27f), new Vector2(-0.05f, 0.18f) });
                    }
                }
                f.Solid(new Vector3(0f, 1.1f, 0f), new Vector3(0.66f, 2.2f, 0.66f));
            }
            b.Obstacle(foot, 0.5f);
        }

        static void Eyes(ItemFrame f, float y, float z, float spread, float radius, Swatch iris)
        {
            for (int side = -1; side <= 1; side += 2) f.Lathe(V(side * spread, y, z - 0.012f), PoiShapes.toFront, 9, stackalloc Spin[] { new Spin(radius * 1.2f, 0f, Swatch.Black), new Spin(radius * 1.12f, 0.024f, Swatch.Black), new Spin(radius * 0.94f, 0.026f, iris), new Spin(radius * 0.5f, 0.032f, iris), new Spin(radius * 0.46f, 0.036f, Swatch.Black), new Spin(0f, 0.038f, Swatch.Black) });
        }

        static void Wing(ItemFrame f, int side, Swatch first, Swatch second, Swatch accent)
        {
            Quaternion turn = side > 0 ? Quaternion.identity : PoiShapes.Yaw(180f);
            for (int layer = 0; layer < 3; layer++)
            {
                float s = 1f - layer * 0.24f;
                Swatch tone = layer == 0 ? second : layer == 1 ? Swatch.White : accent;
                f.Shape(V(side * 0.24f, 1.92f, -0.04f), turn, 0.05f + layer * 0.03f, 0.008f, tone, stackalloc Vector2[] { new Vector2(0f, -0.12f * s), new Vector2(0.14f * s, -0.24f * s), new Vector2(0.24f * s, -0.17f * s), new Vector2(0.33f * s, -0.24f * s), new Vector2(0.42f * s, -0.13f * s), new Vector2(0.5f * s, -0.15f * s), new Vector2(0.54f * s, 0.04f * s), new Vector2(0.48f * s, 0.14f * s), new Vector2(0.26f * s, 0.12f * s), new Vector2(0f, 0.08f * s) });
            }
            f.Bolt(V(side * 0.3f, 1.93f, 0.02f), PoiShapes.toFront, 0.024f, 0.04f, first);
        }

        public static void Sandbags(PoiBuild b, Vector3 from, Vector3 to, int rows, Swatch swatch)
        {
            Vector3 delta = to - from;
            delta.y = 0f;
            float length = delta.magnitude;
            if (length < 0.3f) return;
            Vector3 direction = delta / length;
            Quaternion rotation = Quaternion.LookRotation(direction);
            int count = Mathf.Max(1, Mathf.RoundToInt(length / 0.62f));
            const float inset = 0.09f;
            float step = (length - inset * 2f) / count;
            int seed = PoiGoods.Seed(b, from);
            var f = new ItemFrame(b, Vector3.zero, Quaternion.identity);
            using (b.Group("Sacos", PartRole.Prop))
            {
                for (int row = 0; row < rows; row++)
                {
                    float offset = row % 2 == 0 ? 0f : step * 0.5f;
                    int inRow = row % 2 == 0 ? count : count - 1;
                    float taper = row * 0.05f;
                    for (int i = 0; i < inRow; i++)
                    {
                        Vector3 p = from + direction * (inset + offset + step * (i + 0.5f));
                        float ground = b.GroundAt(p.x, p.z);
                        Vector3 center = new Vector3(p.x, ground + 0.11f + row * 0.2f, p.z);
                        if (row == 0) center.y -= 0.03f;
                        float roll = PoiGoods.Pick(seed, row * 17 + i);
                        Swatch tone = roll < 0.34f ? PoiTones.Dark(swatch) : swatch;
                        Quaternion turn = rotation * Quaternion.Euler((PoiGoods.Pick(seed, row * 17 + i + 90) - 0.5f) * 5f, (roll - 0.5f) * 9f, 0f);
                        using (b.Piece(PartShape.Box, center, turn, tone))
                        {
                            f.Cushion(center, turn, V(0.4f - taper, 0.225f, step * 0.97f), 0.062f, tone, swatch, PoiTones.Dark(tone));
                            float end = i % 2 == 0 ? 1f : -1f;
                            f.Block(center + turn * V(0.05f, 0.02f, end * step * 0.47f), turn, V(0.13f, 0.05f, 0.05f), 0.018f, PoiTones.Dark(tone));
                        }
                    }
                }
                Vector3 middle = (from + to) * 0.5f;
                float g = b.GroundAt(middle.x, middle.z);
                b.CollideRotated(new Vector3(middle.x, g + rows * 0.105f, middle.z), rotation, new Vector3(0.5f, rows * 0.21f + 0.1f, length));
            }
            b.ObstacleLine(from, to, 0.35f);
        }

        public static void Flag(PoiBuild b, Vector3 position, float height, Swatch cloth)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, 0f);
            b.Skip(1);
            using (b.Group("Bandeira", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Lathe(V(0f, -0.1f, 0f), 8, stackalloc Spin[] { new Spin(0.34f, 0f, Swatch.ConcreteDark), new Spin(0.32f, 0.16f, Swatch.ConcreteDark), new Spin(0.24f, 0.2f, Swatch.StoneDust), new Spin(0.22f, 0.32f, Swatch.ConcreteDark), new Spin(0.12f, 0.36f, Swatch.StoneDust), new Spin(0.1f, 0.36f, Swatch.MetalLight), new Spin(0.085f, 0.5f, Swatch.MetalPlateDark) });
                f.Lathe(V(0f, 0.36f, 0f), 7, stackalloc Spin[] { new Spin(0.06f, 0f, Swatch.MetalPlate), new Spin(0.04f, height - 0.17f, Swatch.MetalPlate), new Spin(0.066f, height - 0.16f, Swatch.Brass), new Spin(0.066f, height - 0.12f, Swatch.Brass), new Spin(0.03f, height - 0.11f, Swatch.BrassDark) });
                f.Ball(V(0f, height + 0.3f, 0f), Vector3.one * 0.085f, 1, Swatch.Gold);
                f.Pipe(0.008f, 4, Swatch.White, false, stackalloc Vector3[] { V(0.075f, 1.2f, 0.02f), V(0.06f, height * 0.6f, 0.03f), V(0.055f, height + 0.1f, 0.02f) });
                f.Leg(V(0.05f, 1.12f, 0f), V(0.12f, 1.26f, 0f), 0.022f, 0.02f, Swatch.MetalLight);
                f.Leg(V(0.05f, 1.2f, 0f), V(0.12f, 1.08f, 0f), 0.022f, 0.02f, Swatch.MetalLight);
                Swatch other = cloth == Swatch.White || cloth == Swatch.ClothWhite ? Swatch.ClothRed : Swatch.White;
                Banner(f, V(0.05f, height - 0.12f, 0f), 1.5f, 0.93f, cloth, other);
                b.Collide(foot + Vector3.up * (height * 0.5f), new Vector3(0.14f, height, 0.14f));
            }
            b.Obstacle(foot, 0.35f);
        }

        static void Banner(ItemFrame f, Vector3 corner, float width, float drop, Swatch top, Swatch low)
        {
            Vector3 At(float u, float v)
            {
                float wave = Mathf.Sin(u * 8.4f - v * 0.9f) * 0.11f * Mathf.Sqrt(u);
                float sag = u * u * 0.1f + Mathf.Sin(u * 8.4f) * 0.018f * u;
                return corner + V(u * width * 0.97f, -v * drop - sag, wave);
            }
            const int columns = 10;
            const int rows = 6;
            MeshKit kit = f.b.kit;
            using (f.Piece(top))
            {
                for (int i = 0; i < columns; i++)
                {
                    for (int k = 0; k < rows; k++)
                    {
                        float u0 = i / (float)columns;
                        float u1 = (i + 1f) / columns;
                        float v0 = k / (float)rows;
                        float v1 = (k + 1f) / rows;
                        bool emblem = i >= 3 && i <= 5 && k >= 2 && k <= 3;
                        Swatch tone = emblem ? Swatch.ClothYellow : k < rows / 2 ? top : low;
                        Vector3 slope = At(u1, v0) - At(u0, v0);
                        if (!emblem && slope.z < -0.012f) tone = PoiTones.Dark(tone);
                        Vector3 a = f.At(At(u0, v0));
                        Vector3 c = f.At(At(u1, v0));
                        Vector3 d = f.At(At(u1, v1));
                        Vector3 e = f.At(At(u0, v1));
                        kit.QuadFacing(a, c, d, e, f.rotation * Vector3.forward, tone);
                        kit.QuadFacing(a, c, d, e, f.rotation * Vector3.back, tone);
                    }
                }
                for (int k = 0; k < 3; k++) f.Box(corner + V(-0.016f, -k * drop * 0.48f - 0.02f, 0f), V(0.05f, 0.026f, 0.026f), Swatch.Brass);
            }
        }

        public static void Snowman(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            b.Skip(3);
            using (b.Group("Boneco", PartRole.Prop))
            {
                using (b.Role(PartRole.Embedded)) f.Mottled(V(0f, 0.38f, 0f), Quaternion.identity, V(0.56f, 0.48f, 0.56f), 2, 0.02f, 4, Swatch.Snow, Swatch.White, Swatch.SnowShadow);
                f.Mottled(V(0f, 1.06f, 0f), Quaternion.identity, V(0.41f, 0.38f, 0.41f), 2, 0.02f, 7, Swatch.Snow, Swatch.White, Swatch.SnowShadow);
                f.Mottled(V(0f, 1.59f, 0f), Quaternion.identity, V(0.285f, 0.27f, 0.285f), 2, 0.015f, 9, Swatch.Snow, Swatch.White, Swatch.SnowShadow);
                using (f.Piece(Swatch.ClothRed))
                {
                    f.Lathe(V(0f, 1.61f, 0.25f), PoiShapes.Pitch(96f), 7, stackalloc Spin[] { new Spin(0.042f, 0f, Swatch.ClothOrange), new Spin(0.03f, 0.1f, Swatch.BruteDark), new Spin(0.026f, 0.11f, Swatch.ClothOrange), new Spin(0f, 0.26f, Swatch.Fire) });
                    for (int side = -1; side <= 1; side += 2) f.Ball(V(side * 0.1f, 1.7f, 0.245f), V(0.034f, 0.036f, 0.026f), 1, Swatch.Black);
                    for (int i = 0; i < 5; i++) f.Ball(V((i - 2) * 0.052f, 1.505f + Mathf.Abs(i - 2) * 0.018f, 0.262f - Mathf.Abs(i - 2) * 0.012f), Vector3.one * 0.017f, 0, Swatch.Black);
                    for (int i = 0; i < 3; i++) f.Ball(V(0f, 1.24f - i * 0.14f, 0.385f + (i == 1 ? 0.02f : 0f)), V(0.032f, 0.032f, 0.018f), 0, Swatch.ClothBlack);
                    f.Lathe(V(0f, 1.32f, 0f), 10, stackalloc Spin[] { new Spin(0.24f, 0f, Swatch.TimberRed), new Spin(0.315f, 0.03f, Swatch.ClothRed), new Spin(0.32f, 0.08f, Swatch.ClothRed), new Spin(0.25f, 0.115f, Swatch.MushroomRed) });
                    f.Block(V(0.15f, 1.17f, 0.33f), Quaternion.Euler(-8f, 14f, 6f), V(0.12f, 0.36f, 0.04f), 0.014f, Swatch.ClothRed);
                    for (int i = 0; i < 3; i++) f.Box(V(0.128f + i * 0.036f, 0.975f, 0.352f), Quaternion.Euler(-8f, 14f, 6f), V(0.02f, 0.05f, 0.02f), Swatch.White);
                    f.Block(V(0.146f, 1.08f, 0.345f), Quaternion.Euler(-8f, 14f, 6f), V(0.126f, 0.034f, 0.045f), 0.008f, Swatch.White);
                    ItemFrame g = f.Sub(V(0f, 1.79f, 0f), Quaternion.Euler(-5f, 0f, 5f));
                    g.Lathe(Vector3.zero, 10, stackalloc Spin[] { new Spin(0f, 0f, Swatch.Black), new Spin(0.24f, 0f, Swatch.Black), new Spin(0.25f, 0.024f, Swatch.ClothBlack), new Spin(0.165f, 0.036f, Swatch.MetalDark), new Spin(0.166f, 0.036f, Swatch.ClothRed), new Spin(0.164f, 0.095f, Swatch.ClothRed), new Spin(0.16f, 0.095f, Swatch.ClothBlack), new Spin(0.176f, 0.31f, Swatch.ClothBlack), new Spin(0.162f, 0.325f, Swatch.MetalDark), new Spin(0f, 0.32f, Swatch.ClothBlack) });
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Pipe(0.022f, 5, Swatch.BarkDark, true, stackalloc Vector3[] { V(side * 0.32f, 1.12f, 0f), V(side * 0.6f, 1.24f, 0.05f), V(side * 0.86f, 1.48f, 0.05f) });
                        f.Pipe(0.012f, 4, Swatch.BarkDark, true, stackalloc Vector3[] { V(side * 0.72f, 1.35f, 0.05f), V(side * 0.84f, 1.32f, 0.12f) });
                        f.Pipe(0.012f, 4, Swatch.BarkDark, true, stackalloc Vector3[] { V(side * 0.76f, 1.39f, 0.05f), V(side * 0.76f, 1.54f, 0.02f) });
                    }
                }
                b.Collide(foot + Vector3.up * 0.9f, new Vector3(0.8f, 1.8f, 0.8f));
            }
            b.Obstacle(foot, 0.6f);
        }

        public static void Igloo(PoiBuild b, Vector3 position, float yaw)
        {
            Vector3 foot = Settle(b, position);
            var f = new ItemFrame(b, foot, yaw);
            b.Skip(1);
            using (b.Group("Iglu", PartRole.Structure))
            {
                using (b.Role(PartRole.Embedded))
                {
                    f.Lump(V(0f, -0.1f, 0f), Quaternion.identity, V(1.98f, 1.68f, 1.98f), 2, 0f, 3, Swatch.SnowShadow);
                    using (f.Piece(Swatch.Snow))
                    {
                        int[] counts = { 15, 15, 14, 12, 9, 5 };
                        for (int ring = 0; ring < counts.Length; ring++)
                        {
                            float low = ring * 13.6f - 4f;
                            float high = low + 13.6f;
                            for (int i = 0; i < counts[ring]; i++)
                            {
                                float arc = 360f / counts[ring];
                                float start = (i + (ring & 1) * 0.5f) * arc;
                                float middle = Mathf.DeltaAngle(0f, start + arc * 0.5f - 90f);
                                if (ring < 3 && Mathf.Abs(middle) < 14f) continue;
                                float tone = WorldNoise.Hash01(ring, i, 5);
                                Brick(f, start, start + arc, low, high, tone < 0.2f ? Swatch.White : tone > 0.76f ? Swatch.SnowMid : Swatch.Snow);
                            }
                        }
                        f.Lathe(V(0f, 1.62f, 0f), 8, stackalloc Spin[] { new Spin(0.42f, 0f, Swatch.SnowShadow), new Spin(0.36f, 0.08f, Swatch.Snow), new Spin(0f, 0.13f, Swatch.White) });
                    }
                    using (f.Piece(Swatch.SnowShadow))
                    {
                        for (int row = 0; row < 3; row++)
                        {
                            for (int i = 0; i < 7; i++)
                            {
                                float a0 = i * 180f / 7f;
                                Arch(f, a0, a0 + 180f / 7f, 0.62f, 0.86f, 1.66f + row * 0.36f, 0.35f, (i + row) % 3 == 0 ? Swatch.White : (i + row) % 3 == 1 ? Swatch.Snow : Swatch.SnowMid);
                            }
                        }
                    }
                }
                using (f.Piece(Swatch.ClothBlack))
                {
                    System.Span<Vector2> door = stackalloc Vector2[9];
                    for (int i = 0; i < 9; i++) door[i] = new Vector2(Mathf.Cos(i * Mathf.PI / 8f) * 0.63f, Mathf.Sin(i * Mathf.PI / 8f) * 0.63f + 0.12f);
                    f.Shape(V(0f, 0f, 2.3f), Quaternion.identity, 0.04f, 0f, Swatch.CharLens, door);
                    f.Drape(V(-0.56f, 0.72f, 2.56f), V(0.02f, 0.76f, 2.56f), 0.68f, 3, 0.03f, 0.1f, Swatch.Leather, Swatch.CharLeatherDark);
                    f.Pipe(0.018f, 5, Swatch.Bone, true, stackalloc Vector3[] { V(-0.6f, 0.74f, 2.56f), V(0.6f, 0.76f, 2.56f) });
                }
                b.Collide(foot + Vector3.up * 0.8f, new Vector3(3.6f, 1.6f, 3.6f));
            }
            b.Obstacle(foot, 2.2f);
        }

        static Vector3 Dome(float around, float up, float radius)
        {
            float a = around * Mathf.Deg2Rad;
            float e = Mathf.Min(up, 89f) * Mathf.Deg2Rad;
            return V(Mathf.Cos(a) * Mathf.Cos(e) * 2.1f * radius, Mathf.Sin(e) * 1.8f * radius - 0.1f, Mathf.Sin(a) * Mathf.Cos(e) * 2.1f * radius);
        }

        static void Brick(ItemFrame f, float a0, float a1, float e0, float e1, Swatch swatch)
        {
            const float gap = 0.7f;
            MeshKit kit = f.b.kit;
            Vector3 center = f.At(V(0f, 0f, 0f));
            Vector3 p0 = f.At(Dome(a0 + gap, e0 + gap, 0.94f));
            Vector3 p1 = f.At(Dome(a1 - gap, e0 + gap, 0.94f));
            Vector3 p2 = f.At(Dome(a1 - gap, e1 - gap, 0.94f));
            Vector3 p3 = f.At(Dome(a0 + gap, e1 - gap, 0.94f));
            float inset = 1.8f;
            Vector3 q0 = f.At(Dome(a0 + gap + inset, e0 + gap + inset * 0.7f, 1f));
            Vector3 q1 = f.At(Dome(a1 - gap - inset, e0 + gap + inset * 0.7f, 1f));
            Vector3 q2 = f.At(Dome(a1 - gap - inset, e1 - gap - inset * 0.7f, 1f));
            Vector3 q3 = f.At(Dome(a0 + gap + inset, e1 - gap - inset * 0.7f, 1f));
            kit.QuadAround(q0, q1, q2, q3, center, swatch);
            kit.QuadAround(p0, p1, q1, q0, center, Swatch.SnowShadow);
            kit.QuadAround(p1, p2, q2, q1, center, Swatch.SnowMid);
            kit.QuadAround(p2, p3, q3, q2, center, Swatch.White);
            kit.QuadAround(p3, p0, q0, q3, center, Swatch.SnowMid);
        }

        static void Arch(
            ItemFrame f,
            float a0,
            float a1,
            float inner,
            float outer,
            float z,
            float depth,
            Swatch swatch)
        {
            Vector3 P(float angle, float radius, float along) => f.At(V(Mathf.Cos(angle * Mathf.Deg2Rad) * radius, Mathf.Sin(angle * Mathf.Deg2Rad) * radius + 0.08f, along));
            MeshKit kit = f.b.kit;
            float b0 = a0 + 0.9f;
            float b1 = a1 - 0.9f;
            float z0 = z + 0.012f;
            float z1 = z + depth - 0.012f;
            Vector3 center = f.At(V(0f, 0.08f, z + depth * 0.5f));
            Vector3 middle = (P(b0, (inner + outer) * 0.5f, z0) + P(b1, (inner + outer) * 0.5f, z1)) * 0.5f;
            kit.QuadAround(P(b0, outer, z0), P(b1, outer, z0), P(b1, outer, z1), P(b0, outer, z1), center, swatch);
            kit.QuadFacing(P(b0, inner, z0), P(b1, inner, z0), P(b1, inner, z1), P(b0, inner, z1), center - middle, Swatch.SnowShadow);
            kit.QuadFacing(P(b0, inner, z1), P(b1, inner, z1), P(b1, outer, z1), P(b0, outer, z1), f.rotation * Vector3.forward, PoiTones.Light(swatch));
            kit.QuadAround(P(b0, inner, z0), P(b0, outer, z0), P(b0, outer, z1), P(b0, inner, z1), middle, Swatch.SnowShadow);
            kit.QuadAround(P(b1, inner, z0), P(b1, outer, z0), P(b1, outer, z1), P(b1, inner, z1), middle, Swatch.SnowShadow);
        }
    }
}
