using UnityEngine;

namespace Ilhado
{
    public static partial class PoiFurniture
    {
        static readonly string[][] paintings =
        {
            new[]
            {
                "yyyyyyyyyyyyyyyy",
                "yyyyyyoooooyyyyy",
                "ooooooowwooooooo",
                "oooooowwwwoooooo",
                "rrrrrrwwwwrrrrrr",
                "rrrrrrrwwrrrrrrr",
                "nnnnnnnnnnnnnnnn",
                "nbbnnnwwwnnnbbnn",
                "nnnnbbnwnnbbnnnn",
                "nnnnnnnnnnnnnnnn"
            },
            new[]
            {
                "ssssssssssssssss",
                "sswwssssssssssss",
                "swwwwsssswssssss",
                "sssssssswwwsswws",
                "sssssssgkkkgssss",
                "sswsssgkkkkkgsss",
                "sgkgsgkkkkkkkgss",
                "gkkkgglllllllggg",
                "llllllllllllllll",
                "ffflllffffllllff"
            },
            new[]
            {
                "cccccccccccccccc",
                "ccccccrrccyycccc",
                "cccccrrrryyyyccc",
                "ccccccrrlcyycccc",
                "cccccclflflccccc",
                "ccccccclllcccccc",
                "cccccckkkkkccccc",
                "ccccccnnnnnccccc",
                "ccccccknnnkccccc",
                "dddddddddddddddd"
            },
            new[]
            {
                "ssssssssssssssss",
                "ssssssssrsssssss",
                "sssssssrwsssyyss",
                "ssssssrwwssssyss",
                "sssssrwwwsssssss",
                "ssssrrwwwwssssss",
                "ssssssdsssssssss",
                "bbbbddddddddbbbb",
                "nbnbbddddddbbnbn",
                "nnnnnnnnnnnnnnnn"
            },
            new[]
            {
                "cccccccccccccccc",
                "ccccccddddcccccc",
                "cccccddddddccccc",
                "cccccdppppdccccc",
                "cccccpkppkpccccc",
                "ccccccpppppccccc",
                "ccccccprrppccccc",
                "cccccccppccccccc",
                "ccccnnnppnnncccc",
                "cccnnnnwwnnnnccc"
            },
            new[]
            {
                "nnnnnnnnnnnnnnnn",
                "nnwnnnnnnnnnwnnn",
                "nnnnnnyynnnnnnnn",
                "nwnnnyyyynnnnwnn",
                "nnnnnyyyynnnnnnn",
                "nnnnnnyynnnwnnnn",
                "kknnnnnnnnnnnkkn",
                "kkkknnkkkknnkkkk",
                "ffffffffffffffff",
                "ffffffffffffffff"
            }
        };

        static Swatch PaintingTone(char tone)
        {
            switch (tone)
            {
                case 'y': return Swatch.ClothYellow;
                case 'o': return Swatch.ClothOrange;
                case 'r': return Swatch.ClothRed;
                case 'w': return Swatch.White;
                case 'n': return Swatch.ClothNavy;
                case 'b': return Swatch.ClothBlue;
                case 's': return Swatch.PlasterSky;
                case 'g': return Swatch.RockMid;
                case 'k': return Swatch.RockDark;
                case 'l': return Swatch.LeafLight;
                case 'f': return Swatch.LeafDark;
                case 'd': return Swatch.WoodDark;
                case 'p': return Swatch.PlasterPeach;
                default: return Swatch.PlasterCream;
            }
        }

        public static void Sofa(PoiBuild b, Vector3 position, float yaw, float width, Swatch fabric)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(fabric);
            Swatch light = PoiTones.Light(fabric);
            using (b.Group("Sofa", PartRole.Furniture))
            {
                using (f.Piece(fabric))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Leg(V(sx * (width * 0.5f - 0.1f), 0f, sz * 0.32f), V(sx * (width * 0.5f - 0.11f), 0.1f, sz * 0.31f), 0.034f, 0.055f, Swatch.WoodDark);
                    }
                    f.Block(V(0f, 0.235f, 0f), V(width - 0.06f, 0.29f, 0.8f), 0.03f, dark);
                    float inner = width - 0.4f;
                    int cushions = width > 1.4f ? 2 : 1;
                    float cushion = inner / cushions;
                    for (int i = 0; i < cushions; i++)
                    {
                        float x = -inner * 0.5f + (i + 0.5f) * cushion;
                        f.Cushion(V(x, 0.46f, 0.1f), V(cushion - 0.012f, 0.18f, 0.62f), 0.055f, fabric, light, dark);
                        f.Cushion(V(x, 0.69f, -0.2f), PoiShapes.Pitch(-10f), V(cushion - 0.02f, 0.4f, 0.17f), 0.062f, fabric, light, dark);
                    }
                    f.Loft(V(0f, 0.36f, -0.34f), Quaternion.identity, dark, dark, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, inner * 0.5f + 0.04f, 0.07f, 0.02f, dark), new Hoop(0.42f, inner * 0.5f + 0.04f, 0.07f, 0.03f, dark), new Hoop(0.47f, inner * 0.5f + 0.01f, 0.05f, 0.03f, fabric), new Hoop(0.49f, inner * 0.5f - 0.02f, 0.02f, 0.01f, fabric) });
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = side * (width * 0.5f - 0.1f);
                        f.Loft(V(x, 0.1f, 0f), Quaternion.identity, dark, fabric, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.08f, 0.4f, 0.03f, dark), new Hoop(0.36f, 0.08f, 0.41f, 0.03f, fabric, dark), new Hoop(0.42f, 0.1f, 0.42f, 0.04f, fabric), new Hoop(0.5f, 0.1f, 0.42f, 0.045f, fabric, light), new Hoop(0.54f, 0.07f, 0.39f, 0.04f, light) });
                    }
                }
                using (b.Role(PartRole.Decor))
                {
                    Swatch accent = PoiGoods.Choose(seed, 1, Swatch.PlasterCream, Swatch.ClothYellow, Swatch.ClothRed, Swatch.PlasterSky);
                    if (accent == fabric) accent = Swatch.PlasterCream;
                    int throws = width > 1.4f ? 2 : PoiGoods.Pick(seed, 2) < 0.5f ? 1 : 0;
                    for (int i = 0; i < throws; i++)
                    {
                        float x = width > 1.4f ? (i == 0 ? -1f : 1f) * (width * 0.5f - 0.38f) : 0.06f;
                        f.Cushion(V(x, 0.69f, -0.045f), PoiShapes.Yaw(i == 0 ? 14f : -12f) * PoiShapes.Pitch(-22f) * PoiShapes.Roll(i == 0 ? 8f : -6f), V(0.34f, 0.32f, 0.12f), 0.056f, i == 0 ? accent : light, Swatch.White, PoiTones.Dark(accent));
                    }
                }
                f.Solid(V(0f, 0.43f, 0f), V(width, 0.86f, 0.84f));
                f.LootShelf(V(0f, 0.54f, 0.1f), width * 0.5f - 0.22f, 0.26f);
            }
        }

        public static void CoffeeTable(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch cover = PoiStyles.Fabric(b);
            Swatch dark = PoiTones.Dark(wood);
            using (b.Group("Mesinha", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Block(V(0f, 0.4f, 0f), V(1.0f, 0.05f, 0.56f), 0.016f, wood);
                    for (int k = -1; k <= 1; k++) f.Block(V(0f, 0.4005f, k * 0.17f), V(0.9f, 0.055f, 0.012f), 0.002f, dark);
                    f.Block(V(0f, 0.345f, 0f), V(0.86f, 0.06f, 0.42f), 0.008f, dark);
                    f.Block(V(0f, 0.14f, 0f), V(0.82f, 0.026f, 0.4f), 0.006f, wood);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Leg(V(sx * 0.46f, 0f, sz * 0.24f), V(sx * 0.4f, 0.375f, sz * 0.18f), 0.034f, 0.055f, dark);
                    }
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        Book(f, V(0.2f, 0.4275f, 0.04f), 12f, V(0.25f, 0.03f, 0.18f), cover);
                        if (PoiGoods.Pick(seed, 1) < 0.5f) f.Mug(V(0.4f, 0.4265f, -0.14f), 0.036f, 0.075f, PoiGoods.Choose(seed, 2, Swatch.White, Swatch.ClothYellow, Swatch.ClothRed), 20f);
                        else Remote(f, V(0.4f, 0.4265f, 0.08f), -24f);
                        Book(f, V(-0.18f, 0.153f, 0f), -6f, V(0.27f, 0.024f, 0.2f), PoiTones.Dark(cover));
                        Book(f, V(-0.17f, 0.177f, 0.01f), 8f, V(0.24f, 0.024f, 0.19f), Swatch.PlasterSky);
                    }
                }
                f.Solid(V(0f, 0.21f, 0f), V(1.0f, 0.42f, 0.56f));
                f.LootTop(V(-0.24f, 0.426f, 0f), 0.22f, 0.24f);
            }
        }

        static void Remote(ItemFrame f, Vector3 foot, float yaw)
        {
            Quaternion turn = PoiShapes.Yaw(yaw);
            using (f.Sub(foot).Piece(Swatch.ClothBlack))
            {
                f.Block(foot + V(0f, 0.012f, 0f), turn, V(0.045f, 0.022f, 0.17f), 0.006f, Swatch.ClothBlack);
                f.Card(foot + turn * V(0f, 0.027f, 0.062f), turn * PoiShapes.toBack, 0.014f, 0.014f, Swatch.Red);
                for (int i = 0; i < 3; i++) f.Card(foot + turn * V(0f, 0.027f, 0.03f - i * 0.03f), turn * PoiShapes.toBack, 0.028f, 0.014f, Swatch.MetalLight);
            }
        }

        public static void TvStand(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch wood = Swatch.WoodDark;
            using (b.Group("Televisao", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Leg(V(sx * 0.5f, 0f, sz * 0.16f), V(sx * 0.47f, 0.12f, sz * 0.15f), 0.028f, 0.045f, Swatch.RootDark);
                    }
                    f.Block(V(0f, 0.13f, 0f), V(1.08f, 0.04f, 0.42f), 0.01f, wood);
                    f.Block(V(0f, 0.46f, 0f), V(1.1f, 0.04f, 0.44f), 0.012f, Swatch.WoodLight);
                    f.Box(V(0f, 0.295f, -0.18f), V(1.04f, 0.29f, 0.03f), Swatch.RootDark);
                    for (int k = 0; k < 4; k++) f.Box(V(-0.525f + k * 0.35f, 0.295f, 0f), V(0.03f, 0.29f, 0.4f), wood);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Panel(V(side * 0.35f, 0.295f, 0.188f), V(0.31f, 0.27f, 0.026f), 0.036f, 0.01f, Swatch.WoodLight, wood);
                        f.Ball(V(side * 0.235f, 0.3f, 0.208f), Vector3.one * 0.015f, 0, Swatch.Brass);
                    }
                    f.Box(V(0f, 0.29f, 0.01f), V(0.32f, 0.018f, 0.36f), Swatch.WoodLight);
                }
                using (f.Piece(Swatch.MetalPlateDark)) Television(f, V(0f, 0.48f, 0f));
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        f.Block(V(0f, 0.34f, 0.06f), V(0.28f, 0.07f, 0.22f), 0.008f, Swatch.ClothBlack);
                        f.Card(V(-0.04f, 0.345f, 0.1745f), 0.12f, 0.022f, Swatch.MetalLight);
                        f.Card(V(0.08f, 0.345f, 0.1745f), 0.05f, 0.014f, Swatch.Red);
                        for (int i = 0; i < 5; i++) f.Box(V(-0.1f + i * 0.036f, 0.21f, 0.04f), V(0.032f, 0.12f, 0.16f), i % 3 == 0 ? Swatch.ClothRed : i % 3 == 1 ? Swatch.ClothBlack : Swatch.ClothBlue);
                    }
                }
                f.Solid(V(0f, 0.5f, 0f), V(1.1f, 1.0f, 0.44f));
            }
        }

        static void Television(ItemFrame f, Vector3 foot)
        {
            const Swatch shell = Swatch.MetalPlateDark;
            f.Loft(foot + V(0f, 0.29f, -0.18f), PoiShapes.toFront, shell, shell, PoiShapes.capBoth, stackalloc Hoop[]
            {
                new Hoop(0f, 0.2f, 0.16f, 0.03f, shell),
                new Hoop(0.12f, 0.25f, 0.2f, 0.04f, Swatch.MetalDark),
                new Hoop(0.18f, 0.36f, 0.27f, 0.03f, Swatch.MetalDark, shell),
                new Hoop(0.33f, 0.37f, 0.275f, 0.03f, shell, Swatch.MetalLight),
                new Hoop(0.35f, 0.355f, 0.26f, 0.03f, Swatch.MetalLight)
            });
            f.Loft(foot + V(-0.06f, 0.3f, 0.155f), PoiShapes.toFront, shell, Swatch.CharLens, PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, 0.27f, 0.22f, 0.03f, Swatch.ClothBlack),
                new Hoop(0.03f, 0.265f, 0.215f, 0.03f, Swatch.ClothBlack),
                new Hoop(0.03f, 0.245f, 0.195f, 0.045f, Swatch.ClothBlack),
                new Hoop(0.024f, 0.235f, 0.185f, 0.05f, Swatch.Black),
                new Hoop(0.036f, 0.17f, 0.125f, 0.05f, Swatch.CharLens)
            });
            f.Card(foot + V(-0.17f, 0.4f, 0.193f), PoiShapes.Roll(32f), 0.018f, 0.1f, Swatch.RoofSlate);
            f.Card(foot + V(-0.135f, 0.41f, 0.193f), PoiShapes.Roll(32f), 0.009f, 0.075f, Swatch.RoofSlate);
            for (int k = 0; k < 2; k++) f.Lathe(foot + V(0.28f, 0.43f - k * 0.085f, 0.165f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.ClothBlack), new Spin(0.026f, 0.024f, Swatch.MetalPlate), new Spin(0f, 0.026f, Swatch.MetalLight) });
            for (int k = 0; k < 5; k++) f.Box(foot + V(0.28f, 0.255f - k * 0.026f, 0.172f), V(0.085f, 0.011f, 0.008f), Swatch.ClothBlack);
            f.Block(foot + V(0f, 0.008f, 0.02f), V(0.5f, 0.03f, 0.28f), 0.006f, Swatch.ClothBlack);
            f.Drum(foot + V(0f, 0.55f, -0.02f), 0.032f, 0.02f, 8, 0.006f, Swatch.ClothBlack);
            for (int side = -1; side <= 1; side += 2) f.Pipe(0.005f, 4, Swatch.MetalPlate, true, stackalloc Vector3[] { foot + V(side * 0.012f, 0.565f, -0.02f), foot + V(side * 0.2f, 0.86f, -0.05f) });
        }

        public static void Fireplace(PoiBuild b, Vector3 position, float yaw, Swatch stone)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const float depth = 0.55f;
            bool brick = stone == Swatch.Brick;
            Swatch joint = brick ? Swatch.RoofTileDark : Swatch.RockDark;
            using (b.Group("Lareira", PartRole.Furniture))
            {
                using (f.Piece(stone))
                {
                    int courses = brick ? 9 : 5;
                    float course = 1.06f / courses;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Box(V(side * 0.6f, 0.53f, -0.01f), V(0.29f, 1.06f, depth - 0.04f), joint);
                        for (int k = 0; k < courses; k++)
                        {
                            float y = (k + 0.5f) * course;
                            bool split = (k & 1) == 0;
                            Swatch tone = PoiGoods.Pick(seed, k * 2 + side) < 0.3f ? PoiTones.Light(stone) : PoiGoods.Pick(seed, k * 2 + side) > 0.78f ? PoiTones.Dark(stone) : stone;
                            if (split) f.Block(V(side * 0.6f, y, 0f), V(0.3f, course - 0.014f, depth), 0.01f, tone);
                            else
                            {
                                f.Block(V(side * 0.6f - 0.077f, y, 0f), V(0.146f, course - 0.014f, depth), 0.01f, tone);
                                f.Block(V(side * 0.6f + 0.077f, y, 0f), V(0.146f, course - 0.014f, depth), 0.01f, stone);
                            }
                        }
                    }
                    f.Box(V(0f, 0.95f, -0.01f), V(0.92f, 0.24f, depth - 0.04f), joint);
                    int wedges = 7;
                    for (int i = 0; i < wedges; i++)
                    {
                        float x = (i - 3) * 0.131f;
                        bool key = i == 3;
                        f.Block(V(x, key ? 0.945f : 0.935f, key ? 0.008f : 0f), PoiShapes.Roll((3 - i) * 4f), V(0.122f, key ? 0.27f : 0.24f, depth), 0.01f, key ? PoiTones.Light(stone) : (i & 1) == 0 ? stone : PoiTones.Dark(stone));
                    }
                    f.Box(V(0f, 0.42f, -0.2f), V(0.92f, 0.84f, 0.14f), Swatch.Soot);
                    f.Box(V(0f, 0.07f, 0.02f), V(0.92f, 0.1f, 0.48f), joint);
                    for (int i = 0; i < 4; i++) f.Block(V(-0.345f + i * 0.23f, 0.07f, 0.05f), V(0.216f, 0.13f, 0.47f), 0.012f, (i & 1) == 0 ? PoiTones.Dark(stone) : stone);
                    for (int side = -1; side <= 1; side += 2) f.Shape(V(side * 0.58f, 0.99f, 0.285f), PoiShapes.Yaw(90f), 0.12f, 0.01f, Swatch.WoodDark, stackalloc Vector2[] { new Vector2(0.03f, 0.1f), new Vector2(-0.04f, 0.1f), new Vector2(-0.035f, 0.05f), new Vector2(0f, -0.02f), new Vector2(0.03f, -0.07f) });
                    f.Block(V(0f, 1.13f, 0.03f), V(1.5f, 0.09f, depth + 0.07f), 0.022f, Swatch.WoodDark, Swatch.BarkLight, Swatch.RootDark);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Pipe(0.013f, 5, Swatch.MetalDark, false, stackalloc Vector3[] { V(side * 0.24f, 0.135f, -0.1f), V(side * 0.24f, 0.17f, -0.09f), V(side * 0.24f, 0.17f, 0.14f), V(side * 0.24f, 0.33f, 0.16f) });
                        f.Ball(V(side * 0.24f, 0.35f, 0.16f), Vector3.one * 0.024f, 0, Swatch.Brass);
                    }
                    f.Timber(V(-0.32f, 0.235f, -0.02f), V(0.32f, 0.225f, -0.05f), 0.062f, 0.058f, 7, Swatch.BarkDark, 3);
                    f.Timber(V(-0.28f, 0.235f, 0.09f), V(0.3f, 0.23f, 0.075f), 0.055f, 0.05f, 7, Swatch.BarkLight, 5);
                    f.Timber(V(-0.24f, 0.335f, -0.02f), V(0.26f, 0.325f, 0.05f), 0.052f, 0.048f, 7, Swatch.BarkDark, 8);
                }
                f.Glow(V(0f, 0.15f, 0.0f), V(0.56f, 0.03f, 0.26f), Swatch.Ember);
                using (b.Role(PartRole.Decor))
                {
                    Candle(f, V(-0.6f, 1.175f, 0.02f), 0.13f);
                    Candle(f, V(-0.51f, 1.175f, -0.03f), 0.09f);
                    MantelClock(f, V(0f, 1.175f, -0.04f));
                    ItemFrame g = f.Sub(V(0.5f, 1.175f, -0.1f), PoiShapes.Pitch(-9f) * PoiShapes.Yaw(-6f));
                    using (g.Piece(Swatch.WoodLight))
                    {
                        g.Panel(V(0f, 0.15f, 0f), V(0.36f, 0.29f, 0.03f), 0.034f, 0.008f, Swatch.Brass, Swatch.PlasterCream);
                        g.Mosaic(V(0f, 0.15f, 0.0115f), Quaternion.identity, new Vector2(0.27f, 0.2f), paintings[Mathf.FloorToInt(PoiGoods.Pick(seed, 50) * paintings.Length)], PaintingTone);
                    }
                }
                f.Solid(V(0f, 0.6f, 0f), V(1.5f, 1.2f, depth));
            }
        }

        static void Candle(ItemFrame f, Vector3 foot, float height)
        {
            using (f.Sub(foot).Round(Swatch.White))
            {
                f.Lathe(foot, 8, stackalloc Spin[] { new Spin(0.034f, 0f, Swatch.Brass), new Spin(0.042f, 0.012f, Swatch.Brass), new Spin(0.024f, 0.012f, Swatch.Gold), new Spin(0.024f, height, Swatch.White), new Spin(0.018f, height + 0.004f, Swatch.PlasterCream), new Spin(0f, height - 0.004f, Swatch.PlasterCream) });
                f.Box(foot + V(0f, height + 0.006f, 0f), V(0.004f, 0.018f, 0.004f), Swatch.Black);
            }
        }

        static void MantelClock(ItemFrame f, Vector3 foot)
        {
            using (f.Sub(foot).Piece(Swatch.WoodLight))
            {
                f.Shape(foot + V(0f, 0.02f, 0f), Quaternion.identity, 0.09f, 0.01f, Swatch.WoodLight, stackalloc Vector2[] { new Vector2(-0.14f, 0f), new Vector2(0.14f, 0f), new Vector2(0.13f, 0.045f), new Vector2(0.085f, 0.075f), new Vector2(0.075f, 0.14f), new Vector2(0.035f, 0.18f), new Vector2(-0.035f, 0.18f), new Vector2(-0.075f, 0.14f), new Vector2(-0.085f, 0.075f), new Vector2(-0.13f, 0.045f) });
                f.Block(foot + V(0f, 0.012f, 0f), V(0.3f, 0.024f, 0.11f), 0.006f, Swatch.WoodDark);
                f.Lathe(foot + V(0f, 0.115f, 0.04f), PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0.054f, 0f, Swatch.Brass), new Spin(0.05f, 0.012f, Swatch.Gold), new Spin(0.042f, 0.008f, Swatch.White), new Spin(0f, 0.008f, Swatch.White) });
                f.Box(foot + V(0f, 0.128f, 0.053f), V(0.006f, 0.03f, 0.005f), Swatch.Black);
                f.Box(foot + V(0.01f, 0.115f, 0.053f), V(0.022f, 0.006f, 0.005f), Swatch.Black);
            }
        }

        static readonly string[][] weaves =
        {
            new[]
            {
                "bbbbbbbbbbbbbbbbb",
                "blllllllllllllllb",
                "blffffffafffffflb",
                "blfaffffafffafflb",
                "blffaffalaffafflb",
                "blaafaalllaafaalb",
                "blffaffalaffafflb",
                "blfaffffafffafflb",
                "blffffffafffffflb",
                "blllllllllllllllb",
                "bbbbbbbbbbbbbbbbb"
            },
            new[]
            {
                "bbbbbbbbbbbbbbbbb",
                "bfffffffffffffffb",
                "bfllllllllllllfab",
                "baaaaaaaaaaaaaaab",
                "bfffffffffffffffb",
                "bflalalalalalalfb",
                "bfffffffffffffffb",
                "baaaaaaaaaaaaaaab",
                "bfllllllllllllfab",
                "bfffffffffffffffb",
                "bbbbbbbbbbbbbbbbb"
            },
            new[]
            {
                "bbbbbbbbbbbbbbbbb",
                "bafffffffffffffab",
                "bfafffffffffffafb",
                "bffllfffffffllffb",
                "bfllafffaffallffb",
                "bffffflalalfffffb",
                "bfllafffaffallffb",
                "bffllfffffffllffb",
                "bfafffffffffffafb",
                "bafffffffffffffab",
                "bbbbbbbbbbbbbbbbb"
            }
        };

        public static void Rug(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float width,
            float depth,
            Swatch field,
            Swatch border)
        {
            var f = new ItemFrame(b, position, yaw);
            const float height = 0.03f;
            f.LootRug(height, width * 0.5f, depth * 0.5f);
            int seed = PoiGoods.Seed(b, position);
            Swatch accent = border == Swatch.WoodDark ? Swatch.PlasterCream : border;
            Swatch light = PoiTones.Light(field);
            using (b.Group("Tapete", PartRole.Ground))
            {
                using (f.Piece(field))
                {
                    const float fringe = 0.05f;
                    float inside = width - fringe * 2f;
                    f.Faces(V(0f, height * 0.5f, 0f), V(inside, height, depth), PoiTones.Dark(border), PoiBuild.faceFront | PoiBuild.faceBack | PoiBuild.faceLeft | PoiBuild.faceRight);
                    string[] weave = weaves[Mathf.FloorToInt(PoiGoods.Pick(seed, 1) * weaves.Length)];
                    f.Mosaic(V(0f, height, 0f), PoiShapes.toBack, new Vector2(inside, depth), weave, tone => tone == 'b' ? border : tone == 'l' ? light : tone == 'a' ? accent : field);
                    int tufts = Mathf.Max(6, Mathf.RoundToInt(depth / 0.09f));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (int i = 0; i < tufts; i++) f.Box(V(side * (inside * 0.5f + fringe * 0.5f), 0.0172f, -depth * 0.5f + (i + 0.5f) * depth / tufts), V(fringe, 0.025f, depth / tufts * 0.5f), Swatch.Canvas);
                    }
                }
            }
        }

        public static void Plant(PoiBuild b, Vector3 position, float scale)
        {
            var f = new ItemFrame(b, position, 0f);
            int seed = PoiGoods.Seed(b, position);
            b.Skip(1);
            Swatch pot = PoiGoods.Choose(seed, 1, Swatch.Clay, Swatch.Clay, Swatch.PlasterWhite, Swatch.ClothNavy);
            using (b.Group("Planta", PartRole.Decor))
            {
                using (f.Piece(pot))
                {
                    f.Lathe(Vector3.zero, 10, stackalloc Spin[]
                    {
                        new Spin(0.16f * scale, 0f, PoiTones.Dark(pot)),
                        new Spin(0.18f * scale, 0.03f * scale, PoiTones.Dark(pot)),
                        new Spin(0.14f * scale, 0.03f * scale, PoiTones.Dark(pot)),
                        new Spin(0.19f * scale, 0.27f * scale, pot),
                        new Spin(0.215f * scale, 0.27f * scale, PoiTones.Dark(pot)),
                        new Spin(0.22f * scale, 0.33f * scale, PoiTones.Light(pot)),
                        new Spin(0.19f * scale, 0.33f * scale, PoiTones.Light(pot)),
                        new Spin(0.18f * scale, 0.29f * scale, PoiTones.Dark(pot)),
                        new Spin(0f, 0.3f * scale, Swatch.Soil)
                    });
                    int kind = Mathf.FloorToInt(PoiGoods.Pick(seed, 2) * 3f);
                    if (kind == 0) Broadleaf(f, scale, seed);
                    else if (kind == 1) Swords(f, scale, seed);
                    else Fronds(f, scale, seed);
                }
            }
        }

        static void Broadleaf(ItemFrame f, float scale, int seed)
        {
            for (int i = 0; i < 13; i++)
            {
                float angle = i * 2.4f + PoiGoods.Pick(seed, 60 + i) * 0.5f;
                float rise = (0.44f + (i % 5) * 0.1f + (i > 9 ? 0.12f : 0f)) * scale;
                float reach = (0.155f - (i > 9 ? 0.075f : 0f)) * scale;
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 root = V(0f, 0.3f * scale, 0f) + outward * 0.03f;
                Vector3 neck = outward * (reach * 0.42f) + V(0f, rise, 0f);
                f.Leg(root, neck, new Vector2(0.012f, 0.012f) * scale, new Vector2(0.008f, 0.008f) * scale, Swatch.LeafDark, PoiShapes.capNone);
                Swatch leaf = i % 3 == 0 ? Swatch.LeafLight : i % 3 == 1 ? Swatch.LeafMid : Swatch.JungleLeafLight;
                f.Leaf(neck, neck + outward * (reach * 0.55f) + V(0f, 0.05f * scale, 0f), neck + outward * (reach * 1.05f) - V(0f, 0.04f * scale, 0f), 0.16f * scale, leaf, Swatch.LeafDark);
            }
        }

        static void Swords(ItemFrame f, float scale, int seed)
        {
            for (int i = 0; i < 14; i++)
            {
                float angle = i * 2.4f;
                float ring = i < 5 ? 0.04f : 0.1f;
                float height = (i < 5 ? 0.66f : 0.42f) + PoiGoods.Pick(seed, 60 + i) * 0.16f;
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 root = outward * (ring * scale) + V(0f, 0.29f * scale, 0f);
                Vector3 tip = root + (outward * (0.05f + ring * 0.7f) + V(0f, height, 0f)) * scale;
                Vector3 middle = Vector3.Lerp(root, tip, 0.45f) - outward * 0.01f;
                Vector3 side = V(-outward.z, 0f, outward.x) * (0.034f * scale);
                Blade(f, root, middle, tip, side, i % 3 == 0 ? Swatch.LeafLight : Swatch.PineLight, Swatch.PineMid);
            }
        }

        static void Blade(
            ItemFrame f,
            Vector3 root,
            Vector3 middle,
            Vector3 tip,
            Vector3 side,
            Swatch light,
            Swatch dark)
        {
            PoiBuild b = f.b;
            Vector3 front = Vector3.Cross(tip - root, side);
            Vector3 ridge = front.normalized * (side.magnitude * 0.3f);
            b.kit.QuadFacing(f.At(root - side * 0.7f), f.At(root + ridge), f.At(middle + ridge), f.At(middle - side), f.rotation * front, light);
            b.kit.QuadFacing(f.At(root + side * 0.7f), f.At(root + ridge), f.At(middle + ridge), f.At(middle + side), f.rotation * front, dark);
            b.kit.TriangleFacing(f.At(middle - side), f.At(middle + ridge), f.At(tip), f.rotation * front, light);
            b.kit.TriangleFacing(f.At(middle + side), f.At(middle + ridge), f.At(tip), f.rotation * front, dark);
            b.kit.QuadFacing(f.At(root - side * 0.7f), f.At(root + side * 0.7f), f.At(middle + side), f.At(middle - side), f.rotation * -front, dark);
            b.kit.TriangleFacing(f.At(middle - side), f.At(middle + side), f.At(tip), f.rotation * -front, dark);
        }

        static void Fronds(ItemFrame f, float scale, int seed)
        {
            f.Lathe(V(0f, 0.28f * scale, 0f), 6, stackalloc Spin[] { new Spin(0.03f * scale, 0f, Swatch.BarkDark), new Spin(0.022f * scale, 0.26f * scale, Swatch.BarkLight), new Spin(0f, 0.27f * scale, Swatch.BarkDark) });
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 0.7f + PoiGoods.Pick(seed, 60 + i) * 0.3f;
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 root = V(0f, 0.54f * scale, 0f);
                float lift = i % 2 == 0 ? 0.24f : 0.12f;
                Vector3 middle = root + (outward * 0.115f + V(0f, lift, 0f)) * scale;
                Vector3 tip = root + (outward * 0.215f + V(0f, lift * 0.4f, 0f)) * scale;
                f.Leaf(root, middle, tip, 0.11f * scale, i % 2 == 0 ? Swatch.LeafLight : Swatch.PalmLeaf, Swatch.LeafDark);
            }
        }

        public static void FloorLamp(PoiBuild b, Vector3 position)
        {
            var f = new ItemFrame(b, position, 0f);
            using (b.Group("Luminaria", PartRole.Decor))
            {
                f.Lathe(Vector3.zero, 10, stackalloc Spin[]
                {
                    new Spin(0f, 0f, Swatch.BrassDark),
                    new Spin(0.17f, 0f, Swatch.BrassDark),
                    new Spin(0.17f, 0.034f, Swatch.BrassDark),
                    new Spin(0.08f, 0.056f, Swatch.Brass),
                    new Spin(0.022f, 0.075f, Swatch.BrassDark),
                    new Spin(0.016f, 0.68f, Swatch.Brass),
                    new Spin(0.032f, 0.7f, Swatch.Gold),
                    new Spin(0.032f, 0.73f, Swatch.Gold),
                    new Spin(0.016f, 0.75f, Swatch.BrassDark),
                    new Spin(0.014f, 1.42f, Swatch.Brass)
                });
                f.Lathe(V(0f, 1.36f, 0f), 12, stackalloc Spin[]
                {
                    new Spin(0f, 0.12f, Swatch.Flash),
                    new Spin(0.05f, 0.1f, Swatch.Flash),
                    new Spin(0.215f, 0.006f, Swatch.PlasterCream),
                    new Spin(0.24f, 0f, Swatch.Rope),
                    new Spin(0.238f, 0.022f, Swatch.Rope),
                    new Spin(0.15f, 0.26f, Swatch.Canvas),
                    new Spin(0.148f, 0.28f, Swatch.Rope),
                    new Spin(0.13f, 0.28f, Swatch.Rope),
                    new Spin(0.02f, 0.25f, Swatch.PlasterCream),
                    new Spin(0f, 0.3f, Swatch.Brass)
                });
                f.Box(V(0.1f, 1.3f, 0f), V(0.004f, 0.16f, 0.004f), Swatch.Brass);
                f.Ball(V(0.1f, 1.21f, 0f), Vector3.one * 0.011f, 0, Swatch.Gold);
            }
        }

        public static void Picture(PoiBuild b, Vector3 position, float yaw, float width, float height)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch mount = b.Pick(Swatch.PlasterSky, Swatch.LeafLight, Swatch.ClothYellow, Swatch.PlasterPink, Swatch.Stained);
            int seed = PoiGoods.Seed(b, position);
            Swatch frame = PoiGoods.Choose(seed, 1, Swatch.WoodDark, Swatch.WoodLight, Swatch.BrassDark, Swatch.White, Swatch.ClothBlack);
            using (b.Group("Quadro", PartRole.Decor))
            {
                using (f.Piece(frame))
                {
                    float rail = Mathf.Clamp(Mathf.Min(width, height) * 0.1f, 0.035f, 0.055f);
                    f.Panel(V(0f, 0f, 0.036f), V(width, height, 0.072f), rail, 0.016f, frame, mount == Swatch.Stained ? Swatch.PlasterWhite : PoiTones.Light(mount));
                    float x = width - rail * 2f - 0.11f;
                    float y = height - rail * 2f - 0.11f;
                    string[] art = paintings[Mathf.FloorToInt(PoiGoods.Pick(seed, 2) * paintings.Length)];
                    if (x > 0.1f && y > 0.08f) f.Mosaic(V(0f, 0f, 0.0605f), Quaternion.identity, new Vector2(x, y), art, PaintingTone);
                }
            }
        }
    }
}
