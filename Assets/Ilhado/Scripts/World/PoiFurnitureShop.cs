using UnityEngine;

namespace Ilhado
{
    public static partial class PoiFurniture
    {
        public static void Stool(PoiBuild b, Vector3 position, Swatch seat)
        {
            var f = new ItemFrame(b, position, 0f);
            using (b.Group("Banqueta", PartRole.Furniture))
            {
                using (f.Round(Swatch.MetalDark))
                {
                    f.Lathe(Vector3.zero, 10, stackalloc Spin[]
                    {
                        new Spin(0f, 0f, Swatch.MetalDark),
                        new Spin(0.17f, 0f, Swatch.MetalDark),
                        new Spin(0.17f, 0.034f, Swatch.MetalPlateDark),
                        new Spin(0.09f, 0.05f, Swatch.MetalLight),
                        new Spin(0.034f, 0.08f, Swatch.MetalPlateDark),
                        new Spin(0.026f, 0.34f, Swatch.MetalPlate),
                        new Spin(0.038f, 0.36f, Swatch.MetalLight),
                        new Spin(0.038f, 0.62f, Swatch.MetalPlateDark),
                        new Spin(0.13f, 0.68f, Swatch.MetalDark)
                    });
                    f.Lathe(V(0f, 0.67f, 0f), 10, stackalloc Spin[]
                    {
                        new Spin(0.165f, 0f, Swatch.MetalPlate),
                        new Spin(0.175f, 0.016f, Swatch.MetalPlate),
                        new Spin(0.175f, 0.034f, Swatch.MetalLight),
                        new Spin(0.18f, 0.05f, PoiTones.Dark(seat)),
                        new Spin(0.17f, 0.088f, seat),
                        new Spin(0.12f, 0.11f, PoiTones.Light(seat)),
                        new Spin(0f, 0.114f, seat)
                    });
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI * 0.25f;
                        float c = (i + 1) * Mathf.PI * 0.25f;
                        f.Leg(V(Mathf.Cos(a) * 0.14f, 0.27f, Mathf.Sin(a) * 0.14f), V(Mathf.Cos(c) * 0.14f, 0.27f, Mathf.Sin(c) * 0.14f), new Vector2(0.018f, 0.018f), new Vector2(0.018f, 0.018f), Swatch.MetalPlate, PoiShapes.capNone);
                    }
                    for (int i = 0; i < 2; i++) f.Box(V(0f, 0.27f, 0f), PoiShapes.Yaw(i * 90f), V(0.27f, 0.014f, 0.014f), Swatch.MetalLight);
                }
                b.Collide(position + Vector3.up * 0.39f, new Vector3(0.34f, 0.78f, 0.34f));
            }
        }

        public static void ShopCounter(PoiBuild b, Vector3 position, float yaw, float length, Swatch accent) => ShopCounter(b, position, yaw, length, accent, ShelfTheme.Market);

        public static void ShopCounter(PoiBuild b, Vector3 position, float yaw, float length, Swatch accent, ShelfTheme theme)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(accent);
            using (b.Group("Balcao", PartRole.Furniture))
            {
                using (f.Piece(accent))
                {
                    f.Box(V(0f, 0.05f, 0f), V(length - 0.06f, 0.1f, 0.5f), Swatch.RootDark);
                    f.Faces(V(0f, 0.53f, -0.01f), V(length, 0.88f, 0.54f), Swatch.WoodDark, PoiBuild.faceAll & ~PoiBuild.faceBottom & ~PoiBuild.faceTop);
                    int bays = Mathf.Max(2, Mathf.RoundToInt(length / 0.6f));
                    float bay = length / bays;
                    for (int i = 0; i < bays; i++) f.Panel(V(-length * 0.5f + (i + 0.5f) * bay, 0.55f, 0.275f), V(bay - 0.05f, 0.7f, 0.04f), 0.07f, 0.016f, accent, dark);
                    for (int i = 0; i <= bays; i++) f.Block(V(-length * 0.5f + 0.02f + i * (length - 0.04f) / bays, 0.53f, 0.282f), V(0.045f, 0.84f, 0.05f), 0.01f, Swatch.WoodLight);
                    f.Block(V(0f, 0.13f, 0.282f), V(length, 0.07f, 0.055f), 0.014f, Swatch.WoodLight);
                    f.Block(V(0f, 0.985f, 0.01f), V(length, 0.05f, 0.64f), 0.014f, Swatch.WoodLight);
                    f.Block(V(0f, 0.945f, 0.285f), V(length - 0.02f, 0.03f, 0.05f), 0.01f, Swatch.WoodDark);
                }
                CashRegister(f, V(length * 0.25f, 1.01f, -0.06f), seed);
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            Vector3 spot = V(-length * 0.3f + i * 0.16f, 1.01f, -0.16f);
                            switch (theme)
                            {
                                case ShelfTheme.Pharmacy:
                                    f.Upright(i == 1 ? "bandagem" : "analgesico", spot, 180f, 1.2f, PoiGoods.hideUnder);
                                    break;
                                case ShelfTheme.Tools:
                                    f.PaintCan(spot, 0.06f, 0.13f, PoiGoods.Choose(seed, i, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow, Swatch.ClothGreen));
                                    break;
                                case ShelfTheme.Clothing:
                                    if (i == 1) f.Upright("bone", spot, 200f, 1.1f, PoiGoods.hideUnder);
                                    else f.Folded(spot, new Vector2(0.15f, 0.2f), 2, seed + i * 11);
                                    break;
                                default:
                                    Sweets(f, spot, PoiGoods.Choose(seed, i, Swatch.ClothRed, Swatch.ClothYellow, Swatch.ClothPink, Swatch.LeafLight, Swatch.ClothOrange));
                                    break;
                            }
                        }
                        f.Lathe(V(length * 0.25f + 0.28f, 1.01f, 0.1f), 8, stackalloc Spin[] { new Spin(0.042f, 0f, Swatch.WoodDark), new Spin(0.042f, 0.012f, Swatch.WoodDark), new Spin(0.036f, 0.014f, Swatch.Gold), new Spin(0.03f, 0.034f, Swatch.Gold), new Spin(0.01f, 0.05f, Swatch.Flash), new Spin(0.006f, 0.062f, Swatch.Brass), new Spin(0f, 0.062f, Swatch.Brass) });
                    }
                }
                f.Solid(V(0f, 0.5f, 0f), V(length, 1.0f, 0.62f));
                f.LootTop(V(0.1f - length * 0.025f, 1.01f, 0f), length * 0.275f - 0.3f, 0.26f);
            }
        }

        static void Sweets(ItemFrame f, Vector3 foot, Swatch candy)
        {
            using (f.Sub(foot).Round(candy))
            {
                f.Lathe(foot, 8, stackalloc Spin[]
                {
                    new Spin(0.05f, 0f, Swatch.IceDark),
                    new Spin(0.06f, 0.02f, candy),
                    new Spin(0.062f, 0.11f, candy),
                    new Spin(0.05f, 0.15f, Swatch.Glass),
                    new Spin(0.042f, 0.16f, Swatch.Glass),
                    new Spin(0.05f, 0.162f, Swatch.ClothRed),
                    new Spin(0.05f, 0.19f, Swatch.ClothRed),
                    new Spin(0f, 0.196f, Swatch.MushroomRed)
                });
                for (int i = 0; i < 5; i++) f.Ball(foot + V(Mathf.Cos(i * 1.26f) * 0.035f, 0.112f, Mathf.Sin(i * 1.26f) * 0.035f), Vector3.one * 0.017f, 0, i % 2 == 0 ? PoiTones.Light(candy) : Swatch.White);
            }
        }

        static void CashRegister(ItemFrame f, Vector3 foot, int seed)
        {
            Swatch shell = PoiGoods.Choose(seed, 30, Swatch.MetalPlateDark, Swatch.PaintGreen, Swatch.TimberRed);
            using (f.Sub(foot).Piece(shell))
            {
                f.Block(foot + V(0f, 0.045f, 0.0f), V(0.38f, 0.09f, 0.34f), 0.014f, shell);
                f.Block(foot + V(0f, 0.045f, 0.166f), V(0.32f, 0.058f, 0.02f), 0.006f, PoiTones.Light(shell));
                f.Box(foot + V(0f, 0.045f, 0.182f), V(0.07f, 0.014f, 0.016f), Swatch.MetalPlate);
                f.Shape(foot + V(0f, 0.09f, 0f), PoiShapes.Yaw(-90f), 0.34f, 0.012f, shell, stackalloc Vector2[] { new Vector2(-0.15f, 0f), new Vector2(0.15f, 0f), new Vector2(0.15f, 0.045f), new Vector2(0.0f, 0.13f), new Vector2(-0.03f, 0.2f), new Vector2(-0.12f, 0.2f), new Vector2(-0.15f, 0.16f) });
                Quaternion slope = PoiShapes.Pitch(-60f);
                for (int row = 0; row < 4; row++)
                {
                    for (int k = 0; k < 5; k++) f.Box(foot + V(-0.11f + k * 0.055f, 0.142f + row * 0.021f, 0.134f - row * 0.036f), slope, V(0.036f, 0.026f, 0.02f), k == 4 ? Swatch.ClothRed : row == 0 ? Swatch.ClothYellow : Swatch.White);
                }
                f.Block(foot + V(0f, 0.31f, -0.075f), PoiShapes.Pitch(-8f), V(0.26f, 0.1f, 0.05f), 0.01f, shell);
                f.Card(foot + V(0f, 0.312f, -0.043f), PoiShapes.Pitch(-8f), 0.22f, 0.062f, Swatch.Black);
                f.Card(foot + V(0.03f, 0.314f, -0.0385f), PoiShapes.Pitch(-8f), 0.12f, 0.03f, Swatch.LeafLight);
                f.Pipe(0.01f, 5, Swatch.MetalPlate, false, stackalloc Vector3[] { foot + V(0.17f, 0.12f, 0.02f), foot + V(0.205f, 0.12f, 0.02f), foot + V(0.21f, 0.19f, 0.05f) });
                f.Ball(foot + V(0.21f, 0.205f, 0.055f), Vector3.one * 0.02f, 0, Swatch.ClothRed);
            }
        }

        public static void Cooler(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch shell = Swatch.PlasterWhite;
            using (b.Group("Freezer", PartRole.Furniture))
            {
                using (f.Piece(shell))
                {
                    f.Box(V(0f, 0.05f, -0.02f), V(0.84f, 0.1f, 0.58f), Swatch.ClothBlack);
                    for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.425f, 0.912f, -0.02f), V(0.05f, 1.7f, 0.62f), 0.012f, shell);
                    f.Box(V(0f, 0.94f, -0.315f), V(0.82f, 1.72f, 0.03f), Swatch.PlasterSky);
                    f.Box(V(0f, 0.13f, -0.02f), V(0.82f, 0.1f, 0.6f), shell);
                    f.Louvres(V(0f, 0.13f, 0.284f), Quaternion.identity, new Vector2(0.78f, 0.09f), 3, 0.02f, Swatch.MetalLight, Swatch.MetalDark);
                    f.Block(V(0f, 1.88f, 0f), V(0.9f, 0.23f, 0.68f), 0.02f, Swatch.ClothRed);
                    f.Card(V(0f, 1.88f, 0.344f), 0.78f, 0.15f, Swatch.White);
                    f.Mosaic(V(-0.18f, 1.88f, 0.348f), Quaternion.identity, new Vector2(0.32f, 0.11f), new[] { "  bb    bb  ", " bbbb  bbbb ", "bb  bbbb  bb", "b    bb    b" }, tone => Swatch.ClothBlue);
                    f.Ball(V(0.2f, 1.885f, 0.344f), V(0.055f, 0.055f, 0.01f), 1, Swatch.ClothYellow);
                    for (int k = 0; k < 4; k++) f.Box(V(0f, 0.2f + k * 0.39f, -0.03f), V(0.8f, 0.018f, 0.52f), Swatch.MetalPlate);
                    for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.415f, 0.97f, 0.305f), V(0.06f, 1.56f, 0.04f), 0.01f, Swatch.MetalLight);
                    for (int end = 0; end < 2; end++) f.Block(V(0f, end == 0 ? 0.215f : 1.725f, 0.305f), V(0.78f, 0.06f, 0.04f), 0.01f, Swatch.MetalLight);
                    f.Handle(V(-0.4f, 1.0f, 0.322f), 0.42f, true, 0.04f, 0.013f, Swatch.ClothBlack);
                }
                b.Glass(f.At(V(0f, 0.97f, 0.31f)), f.rotation, V(0.77f, 1.45f, 0.02f), Swatch.Glass);
                f.Glow(V(0f, 1.75f, 0.24f), V(0.76f, 0.016f, 0.03f), Swatch.White);
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        for (int k = 0; k < 4; k++)
                        {
                            float y = 0.21f + k * 0.39f;
                            bool water = (k & 1) == (seed & 1);
                            int rows = water ? 7 : 8;
                            for (int i = 0; i < rows; i++)
                            {
                                if (PoiGoods.Pick(seed, k * 20 + i) < 0.14f) continue;
                                float x = -0.34f + i * 0.68f / (rows - 1);
                                if (water) f.Upright("agua", V(x, y, 0.16f), 180f, 1.12f, PoiGoods.hideBoth);
                                else
                                {
                                    f.Upright("refrigerante", V(x, y, 0.16f), 180f, 1.14f, PoiGoods.hideBoth);
                                    if (PoiGoods.Pick(seed, k * 20 + i + 9) < 0.7f) f.Upright("refrigerante", V(x, y + 0.148f, 0.16f), 180f, 1.14f, PoiGoods.hideBoth);
                                }
                            }
                        }
                    }
                }
                f.Solid(V(0f, 1.0f, 0f), V(0.9f, 2.0f, 0.68f));
            }
        }

        public static void Gondola(PoiBuild b, Vector3 position, float yaw, float length) => Gondola(b, position, yaw, length, ShelfTheme.Market);

        public static void Gondola(PoiBuild b, Vector3 position, float yaw, float length, ShelfTheme theme)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch accent = Accent(theme);
            using (b.Group("Gondola", PartRole.Furniture))
            {
                using (f.Piece(Swatch.MetalLight))
                {
                    f.Block(V(0f, 0.07f, 0f), V(length, 0.14f, 0.8f), 0.02f, Swatch.MetalPlateDark);
                    f.Box(V(0f, 0.75f, 0f), V(length - 0.06f, 1.24f, 0.045f), Swatch.MetalPlate);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * (length * 0.5f - 0.03f), 0.74f, 0f), V(0.05f, 1.3f, 0.1f), 0.012f, Swatch.MetalLight);
                        for (int k = 0; k < 3; k++)
                        {
                            float y = 0.16f + k * 0.42f;
                            f.Box(V(0f, y, side * 0.21f), V(length - 0.04f, 0.03f, 0.36f), Swatch.MetalLight);
                            f.Box(V(0f, y - 0.004f, side * 0.396f), V(length - 0.04f, 0.044f, 0.016f), Swatch.White);
                            ItemFrame front = side > 0 ? f : f.Sub(Vector3.zero, PoiShapes.Yaw(180f));
                            for (int i = 0; i < 5; i++) front.Card(V((i - 2) * length * 0.19f, y - 0.004f, 0.4085f), 0.075f, 0.03f, PoiGoods.Choose(seed, k * 11 + i + side, accent, Swatch.ClothYellow, Swatch.ClothYellow));
                            for (int end = -1; end <= 1; end += 2)
                            {
                                if (k > 0) f.Shape(V(end * (length * 0.5f - 0.05f), y - 0.015f, side * 0.21f), PoiShapes.Yaw(side > 0 ? -90f : 90f), 0.014f, 0f, Swatch.MetalPlateDark, stackalloc Vector2[] { new Vector2(-0.18f, 0f), new Vector2(0.12f, 0f), new Vector2(-0.18f, -0.1f) });
                            }
                        }
                    }
                    f.Block(V(0f, 1.36f, 0f), V(length - 0.02f, 0.1f, 0.12f), 0.02f, accent);
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    ItemFrame front = side > 0 ? f : f.Sub(Vector3.zero, PoiShapes.Yaw(180f));
                    for (int k = 0; k < 3; k++)
                    {
                        float y = 0.16f + k * 0.42f;
                        bool open = k == (side < 0 ? 2 : 1);
                        using (b.Role(PartRole.Decor)) Goods(b, front, V(0f, y + 0.015f, 0.22f), length - 0.12f, 0.3f, 0.36f, open, theme, seed + k * 977 + side * 41);
                        if (open) f.LootShelf(V(0f, y + 0.015f, side * 0.22f), length * 0.5f - 0.1f, 0.15f);
                    }
                }
                f.Solid(V(0f, 0.7f, 0f), V(length, 1.4f, 0.8f));
            }
        }

        public static void BarSet(PoiBuild b, Vector3 position, float yaw, float length, int stools)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch wood = Swatch.WoodDark;
            using (b.Group("Prateleira", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Box(V(0f, 0.98f, -1.27f), V(length - 0.02f, 1.94f, 0.05f), Swatch.RootDark);
                    f.Block(V(0f, 0.44f, -1.02f), V(length, 0.86f, 0.5f), 0.014f, wood);
                    int bays = Mathf.Max(3, Mathf.RoundToInt(length / 0.7f));
                    float bay = length / bays;
                    for (int i = 0; i < bays; i++)
                    {
                        f.Panel(V(-length * 0.5f + (i + 0.5f) * bay, 0.44f, -0.765f), V(bay - 0.05f, 0.7f, 0.03f), 0.06f, 0.012f, Swatch.WoodLight, wood);
                        f.Ball(V(-length * 0.5f + (i + 0.5f) * bay + bay * 0.36f, 0.5f, -0.742f), Vector3.one * 0.016f, 0, Swatch.Brass);
                    }
                    f.Block(V(0f, 0.9f, -1.0f), V(length, 0.04f, 0.53f), 0.012f, Swatch.WoodLight);
                    f.Box(V(0f, 1.3f, -1.1f), V(length - 0.06f, 0.036f, 0.3f), Swatch.WoodLight);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * (length * 0.5f - 0.05f), 1.42f, -1.1f), V(0.09f, 1.02f, 0.34f), 0.016f, wood);
                        f.Block(V(side * length * 0.27f, 1.75f, -1.215f), V(0.06f, 0.44f, 0.06f), 0.014f, Swatch.Brass);
                    }
                    f.Block(V(0f, 1.95f, -1.08f), V(length, 0.1f, 0.42f), 0.03f, Swatch.WoodLight);
                    f.Box(V(0f, 1.66f, -1.235f), V(length * 0.52f, 0.05f, 0.03f), Swatch.Brass);
                    f.Box(V(0f, 1.87f, -1.235f), V(length * 0.52f, 0.05f, 0.03f), Swatch.Brass);
                    f.Card(V(0f, 1.6f, -1.24f), length * 0.52f, 0.5f, Swatch.Glass);
                    f.Card(V(-length * 0.1f, 1.6f, -1.235f), PoiShapes.Roll(28f), 0.05f, 0.42f, Swatch.White);
                    f.Card(V(-length * 0.05f, 1.6f, -1.235f), PoiShapes.Roll(28f), 0.02f, 0.4f, Swatch.White);
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            float y = k == 0 ? 0.92f : 1.32f;
                            float z = k == 0 ? -0.95f : -1.04f;
                            int index = 0;
                            for (float x = -length * 0.5f + 0.12f; x < length * 0.5f - 0.1f; x += 0.15f)
                            {
                                float height = b.Range(0.2f, 0.28f);
                                Swatch glass = b.Pick(Swatch.PaintGreen, Swatch.Clay, Swatch.Glass, Swatch.TimberRedDark);
                                index++;
                                if (PoiGoods.Pick(seed, k * 60 + index) < 0.12f) continue;
                                f.Bottle(V(x, y, z), 0.034f, height + 0.05f, glass, PoiGoods.Choose(seed, k * 60 + index + 7, Swatch.Paper, Swatch.PlasterCream, Swatch.ClothYellow, Swatch.ClothBlack), PoiGoods.Choose(seed, k * 60 + index + 3, Swatch.Gold, Swatch.ClothRed, Swatch.ClothBlack));
                            }
                        }
                    }
                }
                f.Solid(V(0f, 1.0f, -1.02f), V(length, 2.0f, 0.56f));
            }
            float counter = length - 1.0f;
            using (b.Group("Balcao", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Box(V(0.5f, 0.05f, 0.4f), V(counter - 0.04f, 0.1f, 0.42f), Swatch.RootDark);
                    f.Faces(V(0.5f, 0.54f, 0.41f), V(counter, 0.92f, 0.5f), wood, PoiBuild.faceAll & ~PoiBuild.faceTop & ~PoiBuild.faceBottom);
                    int panels = Mathf.Max(2, Mathf.RoundToInt(counter / 0.7f));
                    float panel = counter / panels;
                    for (int i = 0; i < panels; i++) f.Panel(V(0.5f - counter * 0.5f + (i + 0.5f) * panel, 0.56f, 0.672f), V(panel - 0.09f, 0.68f, 0.03f), 0.07f, 0.014f, Swatch.WoodLight, wood);
                    for (int i = 0; i <= panels; i++) f.Block(V(0.5f - counter * 0.5f + 0.025f + i * (counter - 0.05f) / panels, 0.54f, 0.675f), V(0.055f, 0.9f, 0.04f), 0.012f, Swatch.WoodLight);
                    f.Block(V(0.5f, 1.04f, 0.46f), V(counter + 0.08f, 0.08f, 0.66f), 0.024f, Swatch.WoodLight);
                    f.Block(V(0.5f, 0.985f, 0.68f), V(counter + 0.02f, 0.036f, 0.09f), 0.014f, wood);
                    f.Pipe(0.024f, 6, Swatch.Brass, true, stackalloc Vector3[] { V(0.5f - counter * 0.5f + 0.04f, 0.18f, 0.8f), V(0.5f + counter * 0.5f - 0.04f, 0.18f, 0.8f) });
                    for (int i = 0; i < 3; i++)
                    {
                        float x = 0.5f + (i - 1) * counter * 0.42f;
                        f.Leg(V(x, 0.2f, 0.68f), V(x, 0.18f, 0.8f), 0.022f, 0.022f, Swatch.BrassDark);
                    }
                }
                using (b.Role(PartRole.Decor)) BeerTap(f, V(0.5f + counter * 0.5f - 0.09f, 1.08f, 0.34f));
                f.Solid(V(0.5f, 0.54f, 0.46f), V(counter, 1.08f, 0.66f));
                f.LootTop(V(0.5f, 1.08f, 0.44f), counter * 0.5f - 0.2f, 0.24f);
            }
            for (int i = 0; i < stools; i++) Stool(b, f.At(V(0.5f - counter * 0.5f + 0.4f + i * (counter - 0.8f) / Mathf.Max(1, stools - 1), 0f, 1.08f)), Swatch.Leather);
        }

        static void BeerTap(ItemFrame f, Vector3 foot)
        {
            using (f.Sub(foot).Piece(Swatch.Brass))
            {
                f.Lathe(foot, 8, stackalloc Spin[] { new Spin(0.06f, 0f, Swatch.BrassDark), new Spin(0.054f, 0.02f, Swatch.Brass), new Spin(0.034f, 0.04f, Swatch.BrassDark), new Spin(0.034f, 0.24f, Swatch.Brass), new Spin(0.05f, 0.26f, Swatch.Gold), new Spin(0.05f, 0.31f, Swatch.Brass), new Spin(0f, 0.34f, Swatch.Gold) });
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Pipe(0.009f, 5, Swatch.Brass, true, stackalloc Vector3[] { foot + V(side * 0.026f, 0.285f, 0.03f), foot + V(side * 0.028f, 0.285f, 0.1f), foot + V(side * 0.028f, 0.24f, 0.115f) });
                    f.Leg(foot + V(side * 0.028f, 0.29f, 0.085f), foot + V(side * 0.034f, 0.4f, 0.1f), 0.014f, 0.026f, side > 0 ? Swatch.ClothRed : Swatch.PaintGreen);
                }
                f.Mug(foot + V(0f, 0f, 0.13f), 0.04f, 0.11f, Swatch.Hay, 200f);
            }
        }

        public static void Piano(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch wood = Swatch.WoodDark;
            const Swatch light = Swatch.BarkLight;
            using (b.Group("Piano", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Block(V(0f, 0.04f, -0.0525f), V(1.53f, 0.08f, 0.445f), 0.014f, Swatch.RootDark);
                    f.Block(V(0f, 0.64f, -0.17f), V(1.44f, 1.2f, 0.24f), 0.014f, wood);
                    f.Panel(V(0f, 0.36f, -0.035f), V(1.36f, 0.5f, 0.04f), 0.06f, 0.014f, wood, light);
                    for (int k = -1; k <= 1; k++) f.Panel(V(k * 0.44f, 1.03f, -0.035f), V(k == 0 ? 0.5f : 0.36f, 0.4f, 0.04f), 0.045f, 0.012f, wood, light);
                    f.Block(V(0f, 0.66f, 0.1f), V(1.46f, 0.07f, 0.28f), 0.014f, wood);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Shape(V(side * 0.72f, 0f, 0f), PoiShapes.Yaw(-90f), 0.06f, 0.012f, wood, stackalloc Vector2[] { new Vector2(-0.28f, 0.04f), new Vector2(-0.02f, 0.04f), new Vector2(0.02f, 0.5f), new Vector2(0.1f, 0.62f), new Vector2(0.25f, 0.64f), new Vector2(0.25f, 0.78f), new Vector2(0.18f, 0.83f), new Vector2(0.02f, 0.84f), new Vector2(-0.02f, 1.26f), new Vector2(-0.28f, 1.26f) });
                        TurnedLeg(f, V(side * 0.66f, 0f, 0.17f), 0.63f, wood);
                    }
                    f.Block(V(0f, 1.29f, -0.1f), V(1.56f, 0.05f, 0.38f), 0.018f, light);
                    f.Box(V(0f, 0.715f, 0.126f), V(1.34f, 0.04f, 0.172f), Swatch.RootDark);
                    const int keys = 24;
                    float key = 1.32f / keys;
                    for (int i = 0; i < keys; i++) f.Faces(V(-0.66f + (i + 0.5f) * key, 0.738f, 0.135f), V(key - 0.007f, 0.03f, 0.17f), Swatch.White, PoiBuild.faceTop | PoiBuild.faceFront);
                    for (int i = 0; i < keys - 1; i++)
                    {
                        int note = i % 7;
                        if (note == 2 || note == 6) continue;
                        f.Faces(V(-0.66f + (i + 1f) * key, 0.758f, 0.1f), V(key * 0.52f, 0.022f, 0.1f), Swatch.Black, PoiBuild.faceTop | PoiBuild.faceFront | PoiBuild.faceLeft | PoiBuild.faceRight);
                    }
                    for (int k = -1; k <= 1; k++) f.Leg(V(k * 0.07f, 0.06f, 0.1f), V(k * 0.07f, 0.035f, 0.2f), new Vector2(0.034f, 0.014f), new Vector2(0.04f, 0.014f), Swatch.Brass, PoiShapes.capBoth);
                }
                using (b.Role(PartRole.Decor))
                {
                    ItemFrame g = f.Sub(V(0f, 0.86f, 0.015f), PoiShapes.Pitch(-12f));
                    using (g.Piece(Swatch.Paper))
                    {
                        g.Block(V(0f, 0f, 0f), V(0.5f, 0.02f, 0.05f), 0.006f, light);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            g.Box(V(side * 0.095f, 0.125f, -0.006f), PoiShapes.Yaw(side * 8f), V(0.18f, 0.23f, 0.008f), Swatch.Paper);
                            for (int k = 0; k < 4; k++) g.Card(V(side * 0.095f, 0.2f - k * 0.045f, 0.0025f), PoiShapes.Yaw(side * 8f), 0.14f, 0.012f, Swatch.MetalDark);
                        }
                    }
                    Candle(f, V(-0.58f, 1.315f, -0.1f), 0.12f);
                    Flowers(f, V(0.54f, 1.315f, -0.12f), Swatch.Clay, PoiGoods.Seed(b, position));
                }
                f.Solid(V(0f, 0.67f, -0.02f), V(1.5f, 1.34f, 0.56f));
            }
        }

        public static void Pew(PoiBuild b, Vector3 position, float yaw, float length, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch dark = PoiTones.Dark(wood);
            using (b.Group("Banco", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = side * (length * 0.5f - 0.03f);
                        f.Shape(V(x, 0f, -0.04f), PoiShapes.Yaw(-90f), 0.06f, 0.012f, dark, stackalloc Vector2[] { new Vector2(-0.26f, 0f), new Vector2(0.26f, 0f), new Vector2(0.24f, 0.08f), new Vector2(0.21f, 0.12f), new Vector2(0.23f, 0.44f), new Vector2(0.26f, 0.56f), new Vector2(0.22f, 0.64f), new Vector2(0.04f, 0.66f), new Vector2(-0.1f, 0.78f), new Vector2(-0.15f, 0.95f), new Vector2(-0.24f, 0.95f), new Vector2(-0.22f, 0.5f), new Vector2(-0.21f, 0.12f), new Vector2(-0.24f, 0.08f) });
                        f.Lathe(V(x + side * 0.024f, 0.36f, -0.02f), PoiShapes.Yaw(side * 90f) * PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.07f, 0f, wood), new Spin(0.06f, 0.014f, PoiTones.Light(wood)), new Spin(0.03f, 0.006f, dark), new Spin(0f, 0.012f, wood) });
                    }
                    f.Block(V(0f, 0.45f, 0.03f), V(length - 0.1f, 0.045f, 0.42f), 0.014f, wood);
                    f.Box(V(0f, 0.37f, 0.19f), V(length - 0.1f, 0.12f, 0.024f), dark);
                    for (int k = 0; k < 3; k++) f.Block(V(0f, 0.585f + k * 0.13f, -0.167f - k * 0.018f), PoiShapes.Pitch(-8f), V(length - 0.1f, 0.12f, 0.03f), 0.008f, k == 1 ? dark : wood);
                    f.Block(V(0f, 0.955f, -0.225f), V(length - 0.1f, 0.04f, 0.08f), 0.012f, PoiTones.Light(wood));
                    f.Block(V(0f, 0.52f, -0.26f), V(length - 0.12f, 0.03f, 0.1f), 0.008f, dark);
                    f.Box(V(0f, 0.6f, -0.305f), V(length - 0.12f, 0.03f, 0.014f), dark);
                    f.Block(V(0f, 0.11f, -0.24f), V(length - 0.2f, 0.05f, 0.13f), 0.012f, wood);
                    f.Block(V(0f, 0.142f, -0.24f), V(length - 0.24f, 0.03f, 0.11f), 0.012f, Swatch.Velvet);
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        int seed = PoiGoods.Seed(b, position);
                        for (int i = 0; i < 3; i++)
                        {
                            if (PoiGoods.Pick(seed, i) < 0.35f) continue;
                            f.Box(V((i - 1) * length * 0.3f, 0.6f, -0.27f), V(0.1f, 0.14f, 0.035f), PoiGoods.Choose(seed, i + 9, Swatch.Velvet, Swatch.ClothNavy, Swatch.ClothBlack));
                        }
                    }
                }
                f.Solid(V(0f, 0.48f, -0.02f), V(length, 0.96f, 0.56f));
                f.LootShelf(V(0f, 0.475f, 0.05f), length * 0.5f - 0.2f, 0.18f);
            }
        }

        public static void Altar(PoiBuild b, Vector3 position, float yaw, Swatch stone)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch dark = PoiTones.Dark(stone);
            using (b.Group("Altar", PartRole.Furniture))
            {
                using (f.Piece(stone))
                {
                    f.Block(V(0f, 0.045f, 0f), V(1.82f, 0.15f, 0.86f), 0.025f, dark);
                    f.Block(V(0f, 0.5f, -0.02f), V(1.66f, 0.78f, 0.7f), 0.02f, stone);
                    f.Block(V(0f, 0.89f, 0f), V(1.76f, 0.06f, 0.8f), 0.02f, dark);
                    f.Block(V(0f, 0.96f, 0f), V(1.86f, 0.08f, 0.9f), 0.022f, Swatch.Marble);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Panel(V(side * 0.56f, 0.5f, 0.336f), V(0.44f, 0.62f, 0.03f), 0.05f, 0.018f, stone, dark);
                        f.Shape(V(side * 0.56f, 0.5f, 0.342f), Quaternion.identity, 0.02f, 0.006f, Swatch.Marble, stackalloc Vector2[] { new Vector2(-0.025f, -0.19f), new Vector2(0.025f, -0.19f), new Vector2(0.025f, 0.02f), new Vector2(0.1f, 0.02f), new Vector2(0.1f, 0.07f), new Vector2(0.025f, 0.07f), new Vector2(0.025f, 0.16f), new Vector2(-0.025f, 0.16f), new Vector2(-0.025f, 0.07f), new Vector2(-0.1f, 0.07f), new Vector2(-0.1f, 0.02f), new Vector2(-0.025f, 0.02f) });
                        f.Block(V(side * 0.8f, 0.5f, 0.31f), V(0.09f, 0.74f, 0.09f), 0.02f, Swatch.Marble);
                    }
                    f.Block(V(0f, 1.03f, -0.02f), V(1.04f, 0.06f, 0.72f), 0.014f, Swatch.Velvet);
                    f.Box(V(0f, 0.68f, 0.457f), V(0.6f, 0.66f, 0.016f), Swatch.Velvet);
                    f.Box(V(0f, 0.985f, 0.42f), V(0.6f, 0.06f, 0.09f), Swatch.Velvet);
                    for (int side = -1; side <= 1; side += 2) f.Box(V(side * 0.275f, 0.68f, 0.462f), V(0.03f, 0.66f, 0.016f), Swatch.Gold);
                    f.Box(V(0f, 0.365f, 0.462f), V(0.6f, 0.03f, 0.018f), Swatch.Gold);
                    for (int i = 0; i < 10; i++) f.Box(V(-0.27f + i * 0.06f, 0.33f, 0.46f), V(0.026f, 0.045f, 0.01f), Swatch.Brass);
                    f.Shape(V(0f, 0.68f, 0.47f), Quaternion.identity, 0.018f, 0.005f, Swatch.Gold, stackalloc Vector2[] { new Vector2(-0.035f, -0.2f), new Vector2(0.035f, -0.2f), new Vector2(0.022f, 0.01f), new Vector2(0.13f, 0.0f), new Vector2(0.13f, 0.07f), new Vector2(0.022f, 0.06f), new Vector2(0.035f, 0.19f), new Vector2(-0.035f, 0.19f), new Vector2(-0.022f, 0.06f), new Vector2(-0.13f, 0.07f), new Vector2(-0.13f, 0.0f), new Vector2(-0.022f, 0.01f) });
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 foot = V(side * 0.78f, 1.0f, 0f);
                    CandleStand(f, foot, 0.26f);
                    f.Glow(foot + V(0f, 0.47f, 0f), V(0.026f, 0.06f, 0.026f), Swatch.Fire);
                }
                f.Solid(V(0f, 0.5f, 0f), V(1.86f, 1.0f, 0.9f));
            }
        }

        public static void CandleStand(ItemFrame f, Vector3 foot, float height)
        {
            using (f.Sub(foot).Round(Swatch.Gold))
            {
                f.Lathe(foot, 8, stackalloc Spin[]
                {
                    new Spin(0.07f, 0f, Swatch.BrassDark),
                    new Spin(0.066f, 0.02f, Swatch.Brass),
                    new Spin(0.024f, 0.045f, Swatch.Gold),
                    new Spin(0.018f, height * 0.42f, Swatch.Brass),
                    new Spin(0.036f, height * 0.5f, Swatch.Gold),
                    new Spin(0.018f, height * 0.58f, Swatch.Brass),
                    new Spin(0.022f, height * 0.88f, Swatch.Gold),
                    new Spin(0.05f, height * 0.96f, Swatch.Gold),
                    new Spin(0.05f, height, Swatch.Brass),
                    new Spin(0.03f, height, Swatch.Gold),
                    new Spin(0.03f, height + 0.16f, Swatch.White),
                    new Spin(0.022f, height + 0.17f, Swatch.PlasterCream),
                    new Spin(0f, height + 0.16f, Swatch.PlasterCream)
                });
            }
        }

        public static void Lectern(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch wood = Swatch.WoodDark;
            using (b.Group("Atril", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Block(V(0f, 0.04f, 0f), V(0.5f, 0.08f, 0.4f), 0.02f, Swatch.RootDark);
                    f.Loft(V(0f, 0.08f, 0f), Quaternion.identity, wood, wood, PoiShapes.capHigh, stackalloc Hoop[]
                    {
                        new Hoop(0f, 0.18f, 0.14f, 0.05f, wood),
                        new Hoop(0.06f, 0.16f, 0.12f, 0.045f, Swatch.WoodLight),
                        new Hoop(0.1f, 0.09f, 0.08f, 0.03f, wood),
                        new Hoop(0.8f, 0.075f, 0.065f, 0.025f, wood, Swatch.BarkLight),
                        new Hoop(0.84f, 0.12f, 0.1f, 0.04f, Swatch.WoodLight),
                        new Hoop(0.96f, 0.2f, 0.13f, 0.05f, wood)
                    });
                    f.Shape(V(0f, 0.55f, 0.074f), Quaternion.identity, 0.02f, 0.005f, Swatch.Brass, stackalloc Vector2[] { new Vector2(-0.014f, -0.12f), new Vector2(0.014f, -0.12f), new Vector2(0.014f, 0.03f), new Vector2(0.05f, 0.03f), new Vector2(0.05f, 0.058f), new Vector2(0.014f, 0.058f), new Vector2(0.014f, 0.11f), new Vector2(-0.014f, 0.11f), new Vector2(-0.014f, 0.058f), new Vector2(-0.05f, 0.058f), new Vector2(-0.05f, 0.03f), new Vector2(-0.014f, 0.03f) });
                    ItemFrame g = f.Sub(V(0f, 1.12f, 0f), PoiShapes.Yaw(180f) * PoiShapes.Pitch(28f));
                    g.Block(V(0f, 0f, 0f), V(0.56f, 0.05f, 0.42f), 0.014f, Swatch.WoodLight);
                    g.Block(V(0f, 0.035f, 0.195f), V(0.5f, 0.05f, 0.03f), 0.01f, wood);
                    g.Block(V(0f, 0.034f, -0.01f), V(0.4f, 0.02f, 0.28f), 0.004f, Swatch.Velvet);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        g.Loft(V(side * 0.095f, 0.044f, -0.01f), Quaternion.identity, Swatch.Canvas, Swatch.Paper, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.092f, 0.125f, 0f, Swatch.Canvas), new Hoop(0.02f, 0.092f, 0.125f, 0f, Swatch.Canvas), new Hoop(0.03f, 0.07f, 0.122f, 0f, Swatch.Paper) });
                        for (int k = 0; k < 6; k++) g.Card(V(side * 0.095f, 0.0785f, -0.1f + k * 0.034f), PoiShapes.toBack, k == 0 && side < 0 ? 0.05f : 0.115f, 0.012f, k == 0 && side < 0 ? Swatch.ClothRed : Swatch.MetalLight);
                    }
                    g.Box(V(0.012f, 0.052f, 0.15f), V(0.018f, 0.006f, 0.12f), Swatch.ClothRed);
                }
                f.Solid(V(0f, 0.6f, 0f), V(0.56f, 1.2f, 0.42f));
            }
        }

        public static void WallCross(PoiBuild b, Vector3 position, float yaw, float size, Swatch swatch)
        {
            var f = new ItemFrame(b, position, yaw);
            float half = size * 0.5f;
            float bar = size * 0.18f;
            float reach = size * 0.3f;
            const float w = 0.07f;
            const float flare = 0.105f;
            using (b.Group("Cruz", PartRole.Decor))
            {
                using (f.Piece(swatch))
                {
                    f.Shape(V(0f, 0f, 0.045f), Quaternion.identity, 0.09f, 0.022f, swatch, stackalloc Vector2[]
                    {
                        new Vector2(-flare, -half), new Vector2(flare, -half), new Vector2(w, -half + 0.12f), new Vector2(w, bar - w),
                        new Vector2(reach - 0.1f, bar - w), new Vector2(reach, bar - flare), new Vector2(reach, bar + flare), new Vector2(reach - 0.1f, bar + w),
                        new Vector2(w, bar + w), new Vector2(w, half - 0.1f), new Vector2(flare, half), new Vector2(-flare, half),
                        new Vector2(-w, half - 0.1f), new Vector2(-w, bar + w), new Vector2(-reach + 0.1f, bar + w), new Vector2(-reach, bar + flare),
                        new Vector2(-reach, bar - flare), new Vector2(-reach + 0.1f, bar - w), new Vector2(-w, bar - w), new Vector2(-w, -half + 0.12f)
                    });
                    Swatch gem = swatch == Swatch.Gold ? Swatch.ClothRed : Swatch.Brass;
                    f.Lathe(V(0f, bar, 0.088f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.052f, 0f, PoiTones.Dark(swatch)), new Spin(0.046f, 0.014f, PoiTones.Light(swatch)), new Spin(0.03f, 0.014f, PoiTones.Dark(swatch)), new Spin(0.022f, 0.028f, gem), new Spin(0f, 0.032f, PoiTones.Light(gem)) });
                    for (int side = -1; side <= 1; side += 2) f.Box(V(0f, bar + side * (side > 0 ? (half - bar) * 0.55f : (half + bar) * 0.5f), 0.092f), V(0.034f, side > 0 ? 0.24f : 0.62f, 0.012f), PoiTones.Dark(swatch));
                    f.Box(V(0f, bar, 0.09f), V(reach * 1.7f, 0.034f, 0.01f), PoiTones.Dark(swatch));
                }
            }
        }
    }
}
