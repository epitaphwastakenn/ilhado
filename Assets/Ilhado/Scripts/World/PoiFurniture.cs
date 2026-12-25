using UnityEngine;

namespace Ilhado
{
    public static partial class PoiFurniture
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Bed(PoiBuild b, Vector3 position, float yaw, float width, Swatch blanket, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            float post = width * 0.5f - 0.005f;
            float half = width * 0.5f - 0.05f;
            Swatch dark = PoiTones.Dark(wood);
            using (b.Group("Cama", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    Bedding(f, width, blanket, seed);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Stand(V(side * post, 0f, -1.0f), V(0.09f, 0.84f, 0.09f), 0.014f, wood);
                        f.Lathe(V(side * post, 0.84f, -1.0f), 8, stackalloc Spin[] { new Spin(0.026f, 0f, dark), new Spin(0.045f, 0.03f, dark), new Spin(0.036f, 0.062f, wood), new Spin(0f, 0.078f, PoiTones.Light(wood)) });
                        f.Stand(V(side * post, 0f, 0.99f), V(0.085f, 0.56f, 0.085f), 0.014f, wood);
                        f.Lathe(V(side * post, 0.56f, 0.99f), 8, stackalloc Spin[] { new Spin(0.024f, 0f, dark), new Spin(0.042f, 0.028f, dark), new Spin(0.032f, 0.056f, wood), new Spin(0f, 0.07f, PoiTones.Light(wood)) });
                        f.Block(V(side * (width * 0.5f - 0.025f), 0.26f, 0f), V(0.045f, 0.18f, 1.92f), 0.01f, wood);
                    }
                    f.Shape(V(0f, 0f, -1.0f), Quaternion.identity, 0.045f, 0.012f, wood, stackalloc Vector2[] { new Vector2(-half, 0.24f), new Vector2(half, 0.24f), new Vector2(half, 0.74f), new Vector2(half * 0.74f, 0.83f), new Vector2(half * 0.34f, 0.905f), new Vector2(-half * 0.34f, 0.905f), new Vector2(-half * 0.74f, 0.83f), new Vector2(-half, 0.74f) });
                    int panels = width > 1.2f ? 3 : 2;
                    float panel = half * 1.72f / panels;
                    for (int i = 0; i < panels; i++) f.Panel(V((i - (panels - 1) * 0.5f) * panel, 0.7f, -0.968f), V(panel - 0.03f, 0.2f, 0.026f), 0.028f, 0.012f, dark, wood);
                    f.Block(V(0f, 0.33f, 0.99f), V(half * 2f, 0.32f, 0.04f), 0.01f, wood);
                    f.Block(V(0f, 0.51f, 0.99f), V(half * 2f, 0.05f, 0.06f), 0.014f, dark);
                }
                f.Solid(V(0f, 0.35f, 0f), V(width + 0.08f, 0.7f, 2.08f));
                f.LootShelf(V(0f, 0.585f, 0.35f), width * 0.5f - 0.1f, 0.5f);
            }
        }

        static void Bedding(ItemFrame f, float width, Swatch blanket, int seed)
        {
            f.Cushion(V(0f, 0.42f, 0f), V(width - 0.1f, 0.2f, 1.9f), 0.05f, Swatch.PlasterWhite);
            f.Block(V(0f, 0.435f, 0.3f), V(width - 0.03f, 0.29f, 1.28f), 0.05f, blanket);
            f.Stripe(V(0f, 0.437f, 0.58f), V(width - 0.02f, 0.296f, 0.1f), 0.05f, PoiTones.Light(blanket));
            f.Stripe(V(0f, 0.437f, 0.72f), V(width - 0.02f, 0.296f, 0.045f), 0.05f, PoiTones.Dark(blanket));
            f.Block(V(0f, 0.447f, -0.29f), Quaternion.identity, V(width - 0.015f, 0.276f, 0.17f), 0.045f, Swatch.White, Swatch.White, Swatch.FloorTile);
            int pillows = width > 1.2f ? 2 : 1;
            for (int i = 0; i < pillows; i++)
            {
                float x = pillows == 1 ? 0f : (i == 0 ? -1f : 1f) * width * 0.24f;
                f.Cushion(V(x, 0.6f, -0.72f), PoiShapes.Pitch(14f) * PoiShapes.Yaw(i * 5f - 3f), V(Mathf.Min(0.6f, width * 0.45f), 0.14f, 0.36f), 0.066f, Swatch.White, Swatch.White, Swatch.FloorTile);
            }
            if (pillows == 2 && PoiGoods.Pick(seed, 1) < 0.6f) f.Cushion(V(0f, 0.69f, -0.53f), PoiShapes.Pitch(48f), V(0.38f, 0.12f, 0.32f), 0.056f, PoiTones.Light(blanket), Swatch.White, blanket);
        }

        public static void BunkBed(PoiBuild b, Vector3 position, float yaw, Swatch blanket)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch steel = Swatch.MetalPlateDark;
            using (b.Group("Beliche", PartRole.Furniture))
            {
                using (f.Piece(steel))
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        float z = sz * 0.965f;
                        f.Pipe(0.03f, 6, steel, false, stackalloc Vector3[] { V(-0.455f, 0f, z), V(-0.455f, 1.46f, z), V(-0.41f, 1.555f, z), V(-0.31f, 1.575f, z), V(0.31f, 1.575f, z), V(0.41f, 1.555f, z), V(0.455f, 1.46f, z), V(0.455f, 0f, z) });
                        for (int sx = -1; sx <= 1; sx += 2) f.Drum(V(sx * 0.455f, 0f, z), 0.04f, 0.05f, 6, 0.01f, Swatch.ClothBlack);
                        for (int k = 0; k < 2; k++) f.Pipe(0.018f, 5, steel, false, stackalloc Vector3[] { V(-0.455f, 0.72f + k * 0.74f, z), V(0.455f, 0.72f + k * 0.74f, z) });
                    }
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Pipe(0.02f, 5, steel, false, stackalloc Vector3[] { V(side * 0.455f, 1.2f, -0.62f), V(side * 0.455f, 1.4f, -0.56f), V(side * 0.455f, 1.4f, 0.3f), V(side * 0.455f, 1.2f, 0.36f) });
                        f.Pipe(0.018f, 5, steel, false, stackalloc Vector3[] { V(side * 0.15f, 0.32f, 0.985f), V(side * 0.15f, 1.56f, 0.985f) });
                    }
                    for (int k = 0; k < 4; k++) f.Pipe(0.016f, 5, Swatch.MetalLight, false, stackalloc Vector3[] { V(-0.15f, 0.46f + k * 0.27f, 0.99f), V(0.15f, 0.46f + k * 0.27f, 0.99f) });
                }
                for (int level = 0; level < 2; level++)
                {
                    float y = level == 0 ? 0.3f : 1.18f;
                    using (f.Piece(blanket))
                    {
                        for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.425f, y, 0f), V(0.04f, 0.075f, 1.88f), 0.01f, steel);
                        f.Block(V(0f, y + 0.005f, 0f), V(0.82f, 0.03f, 1.86f), 0.006f, Swatch.MetalLight);
                        f.Cushion(V(0f, y + 0.12f, 0f), V(0.82f, 0.17f, 1.82f), 0.045f, Swatch.ClothWhite);
                        for (int k = 0; k < 3; k++) f.Box(V(-0.24f + k * 0.24f, y + 0.12f, -0.56f), V(0.05f, 0.178f, 0.62f), Swatch.YetiSkin);
                        f.Block(V(0f, y + 0.145f, 0.26f), V(0.85f, 0.2f, 1.3f), 0.04f, blanket);
                        f.Block(V(0f, y + 0.146f, -0.34f), Quaternion.identity, V(0.862f, 0.206f, 0.14f), 0.036f, Swatch.White, Swatch.White, Swatch.FloorTile);
                        f.Stripe(V(0f, y + 0.148f, 0.62f), V(0.86f, 0.204f, 0.06f), 0.04f, PoiTones.Dark(blanket));
                        f.Cushion(V(0f, y + 0.26f, -0.7f), PoiShapes.Pitch(8f), V(0.52f, 0.11f, 0.3f), 0.05f, Swatch.White, Swatch.White, Swatch.FloorTile);
                    }
                }
                f.Solid(V(0f, 0.8f, 0f), V(1f, 1.6f, 2.02f));
                f.LootShelf(V(0f, 0.545f, 0.3f), 0.36f, 0.5f);
            }
        }

        public static void Nightstand(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(wood);
            using (b.Group("Criado", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Leg(V(sx * 0.185f, 0f, sz * 0.155f), V(sx * 0.18f, 0.14f, sz * 0.15f), 0.036f, 0.05f, dark);
                    }
                    f.Block(V(0f, 0.33f, -0.012f), V(0.42f, 0.4f, 0.35f), 0.012f, wood);
                    f.Block(V(0f, 0.545f, 0f), V(0.44f, 0.03f, 0.4f), 0.01f, dark);
                    f.Panel(V(0f, 0.455f, 0.176f), V(0.37f, 0.12f, 0.028f), 0.018f, 0.007f, wood, dark);
                    f.Panel(V(0f, 0.26f, 0.176f), V(0.37f, 0.23f, 0.028f), 0.036f, 0.011f, wood, dark);
                    f.Ball(V(0f, 0.455f, 0.2f), Vector3.one * 0.017f, 0, Swatch.Brass);
                    f.Ball(V(-0.145f, 0.28f, 0.2f), Vector3.one * 0.017f, 0, Swatch.Brass);
                }
                using (b.Role(PartRole.Decor))
                {
                    TableLamp(f, V(-0.09f, 0.56f, -0.05f), PoiGoods.Choose(seed, 1, Swatch.ClothNavy, Swatch.Clay, Swatch.PlasterWhite, Swatch.PaintGreen, Swatch.Brass));
                    using (f.Fine())
                    {
                        if (PoiGoods.Pick(seed, 2) < 0.5f) f.Mug(V(0.12f, 0.56f, 0.08f), 0.034f, 0.075f, PoiGoods.Choose(seed, 3, Swatch.White, Swatch.ClothRed, Swatch.ClothYellow), 30f);
                        else AlarmClock(f, V(0.12f, 0.56f, 0.07f), PoiGoods.Choose(seed, 3, Swatch.ClothRed, Swatch.PlasterMint, Swatch.ClothYellow));
                    }
                }
                f.Solid(V(0f, 0.28f, 0f), V(0.44f, 0.56f, 0.4f));
            }
        }

        static void TableLamp(ItemFrame f, Vector3 foot, Swatch china)
        {
            using (f.Sub(foot).Round(china))
            {
                f.Lathe(foot, 8, stackalloc Spin[]
                {
                    new Spin(0.055f, 0f, PoiTones.Dark(china)),
                    new Spin(0.056f, 0.016f, PoiTones.Dark(china)),
                    new Spin(0.032f, 0.03f, china),
                    new Spin(0.058f, 0.08f, china),
                    new Spin(0.05f, 0.125f, PoiTones.Light(china)),
                    new Spin(0.02f, 0.158f, china),
                    new Spin(0.012f, 0.165f, Swatch.Brass),
                    new Spin(0.012f, 0.215f, Swatch.Brass)
                });
                f.Lathe(foot + V(0f, 0.175f, 0f), 10, stackalloc Spin[]
                {
                    new Spin(0.112f, 0.004f, Swatch.Canvas),
                    new Spin(0.13f, 0f, Swatch.Rope),
                    new Spin(0.128f, 0.012f, Swatch.Rope),
                    new Spin(0.082f, 0.138f, Swatch.Canvas),
                    new Spin(0.08f, 0.15f, Swatch.Rope),
                    new Spin(0.066f, 0.15f, Swatch.Rope),
                    new Spin(0.06f, 0.1f, Swatch.Paper),
                    new Spin(0f, 0.1f, Swatch.Flash)
                });
            }
        }

        static void AlarmClock(ItemFrame f, Vector3 foot, Swatch paint)
        {
            using (f.Sub(foot).Piece(paint))
            {
                f.Lathe(foot + V(0f, 0.052f, -0.018f), PoiShapes.toFront, 10, stackalloc Spin[] { new Spin(0f, 0f, paint), new Spin(0.04f, 0f, PoiTones.Dark(paint)), new Spin(0.044f, 0.034f, paint), new Spin(0.036f, 0.038f, PoiTones.Light(paint)), new Spin(0.034f, 0.034f, Swatch.White), new Spin(0f, 0.034f, Swatch.White) });
                f.Box(foot + V(0f, 0.062f, 0.021f), V(0.005f, 0.022f, 0.005f), Swatch.Black);
                f.Box(foot + V(0.008f, 0.052f, 0.021f), V(0.018f, 0.005f, 0.005f), Swatch.Black);
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Ball(foot + V(side * 0.024f, 0.098f, 0f), V(0.018f, 0.012f, 0.014f), 0, Swatch.Brass);
                    f.Leg(foot + V(side * 0.032f, 0f, 0f), foot + V(side * 0.022f, 0.02f, 0f), 0.008f, 0.01f, Swatch.MetalDark);
                }
            }
        }

        public static void Wardrobe(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch dark = PoiTones.Dark(wood);
            using (b.Group("Guarda-roupa", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Lathe(V(sx * 0.43f, 0f, sz * 0.2f), 8, stackalloc Spin[] { new Spin(0.026f, 0f, dark), new Spin(0.042f, 0.03f, dark), new Spin(0.034f, 0.07f, dark) });
                    }
                    f.Block(V(0f, 0.13f, 0f), V(1.0f, 0.13f, 0.56f), 0.016f, dark);
                    f.Block(V(0f, 0.99f, -0.018f), V(0.96f, 1.62f, 0.5f), 0.014f, wood);
                    f.Block(V(0f, 1.825f, 0f), V(1.02f, 0.07f, 0.56f), 0.02f, dark);
                    f.Loft(V(0f, 1.86f, 0f), Quaternion.identity, dark, wood, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.49f, 0.27f, 0f, wood), new Hoop(0.04f, 0.52f, 0.295f, 0.01f, wood), new Hoop(0.075f, 0.525f, 0.3f, 0.01f, PoiTones.Light(wood)), new Hoop(0.095f, 0.5f, 0.28f, 0.01f, PoiTones.Light(wood)) });
                    f.Box(V(0f, 1.0f, 0.236f), V(0.02f, 1.54f, 0.02f), Swatch.RootDark);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Panel(V(side * 0.235f, 1.24f, 0.25f), V(0.44f, 1.0f, 0.036f), 0.062f, 0.016f, wood, dark);
                        f.Panel(V(side * 0.235f, 0.45f, 0.25f), V(0.44f, 0.5f, 0.036f), 0.062f, 0.016f, wood, dark);
                        f.Shape(V(side * 0.235f, 1.3f, 0.256f), Quaternion.identity, 0.02f, 0.006f, wood, stackalloc Vector2[] { new Vector2(0f, -0.3f), new Vector2(0.09f, 0f), new Vector2(0f, 0.3f), new Vector2(-0.09f, 0f) });
                        f.Handle(V(side * 0.045f, 1.0f, 0.268f), 0.17f, true, 0.03f, 0.011f, Swatch.Brass);
                        for (int k = 0; k < 3; k++) f.Box(V(side * 0.462f, 0.3f + k * 0.66f, 0.262f), V(0.016f, 0.07f, 0.02f), Swatch.Brass);
                    }
                }
                f.Solid(V(0f, 0.96f, 0f), V(1.0f, 1.92f, 0.58f));
            }
        }

        public static void Dresser(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch vase = b.Pick(Swatch.ClothBlue, Swatch.Clay, Swatch.Glass);
            Swatch cover = b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(wood);
            using (b.Group("Comoda", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2) f.Leg(V(sx * 0.44f, 0f, sz * 0.18f), V(sx * 0.43f, 0.105f, sz * 0.165f), 0.04f, 0.056f, dark);
                    }
                    f.Block(V(0f, 0.45f, -0.015f), V(0.96f, 0.7f, 0.43f), 0.014f, wood);
                    f.Block(V(0f, 0.82f, 0f), V(1.0f, 0.04f, 0.5f), 0.014f, dark);
                    f.Box(V(0f, 0.115f, 0.19f), V(0.86f, 0.05f, 0.03f), dark);
                    for (int row = 0; row < 3; row++)
                    {
                        float y = 0.22f + row * 0.225f;
                        int split = row == 2 ? 2 : 1;
                        for (int i = 0; i < split; i++)
                        {
                            float w = split == 2 ? 0.44f : 0.9f;
                            float x = split == 2 ? (i - 0.5f) * 0.46f : 0f;
                            f.Panel(V(x, y, 0.212f), V(w, 0.2f, 0.032f), 0.022f, 0.008f, wood, PoiTones.Light(wood));
                            int knobs = split == 2 ? 1 : 2;
                            for (int k = 0; k < knobs; k++) f.Lathe(V(knobs == 1 ? x : (k - 0.5f) * 0.52f, y, 0.22f), PoiShapes.toFront, 6, stackalloc Spin[] { new Spin(0.008f, 0f, Swatch.BrassDark), new Spin(0.02f, 0.016f, Swatch.Brass), new Spin(0.014f, 0.028f, Swatch.Gold), new Spin(0f, 0.03f, Swatch.Gold) });
                        }
                    }
                }
                using (b.Role(PartRole.Decor))
                {
                    if (f.Fits(V(0.34f, 1.22f, -0.08f), 0.12f)) Flowers(f, V(0.34f, 0.84f, -0.08f), vase, seed);
                    using (f.Fine())
                    {
                        Book(f, V(-0.3f, 0.84f, -0.06f), 14f, V(0.24f, 0.035f, 0.17f), cover);
                        Book(f, V(-0.29f, 0.881f, -0.055f), -8f, V(0.21f, 0.03f, 0.15f), PoiTones.Light(cover));
                        if (f.Fits(V(-0.33f, 0.99f, 0.13f), 0.07f)) PhotoFrame(f, V(-0.33f, 0.84f, 0.13f), 24f, seed);
                    }
                }
                f.Solid(V(0f, 0.42f, 0f), V(1.0f, 0.84f, 0.5f));
                f.LootTop(V(0.07f, 0.84f, 0.02f), 0.13f, 0.2f);
            }
        }

        static void Flowers(ItemFrame f, Vector3 foot, Swatch vase, int seed)
        {
            using (f.Sub(foot).Piece(vase))
            {
                f.Lathe(foot, 8, stackalloc Spin[]
                {
                    new Spin(0.036f, 0f, PoiTones.Dark(vase)),
                    new Spin(0.056f, 0.05f, vase),
                    new Spin(0.05f, 0.11f, vase),
                    new Spin(0.026f, 0.16f, PoiTones.Light(vase)),
                    new Spin(0.04f, 0.19f, PoiTones.Light(vase)),
                    new Spin(0.028f, 0.185f, PoiTones.Dark(vase)),
                    new Spin(0f, 0.17f, Swatch.RootDark)
                });
                Swatch bloom = PoiGoods.Choose(seed, 11, Swatch.ClothRed, Swatch.ClothYellow, Swatch.BlossomPink, Swatch.White, Swatch.LichPurple);
                for (int i = 0; i < 5; i++)
                {
                    float angle = i * 1.26f + PoiGoods.Pick(seed, 20 + i) * 0.6f;
                    float reach = i == 0 ? 0.01f : 0.075f;
                    Vector3 head = foot + V(Mathf.Cos(angle) * reach, 0.33f - (i == 0 ? 0f : 0.05f * PoiGoods.Pick(seed, 30 + i) + 0.02f), Mathf.Sin(angle) * reach);
                    f.Leg(foot + V(0f, 0.17f, 0f), head, new Vector2(0.008f, 0.008f), new Vector2(0.006f, 0.006f), Swatch.LeafDark, PoiShapes.capNone);
                    f.Ball(head, V(0.034f, 0.026f, 0.034f), 0, bloom);
                    f.Ball(head + V(0f, 0.02f, 0f), Vector3.one * 0.013f, 0, bloom == Swatch.ClothYellow ? Swatch.BrassDark : Swatch.ClothYellow);
                }
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * 1.57f + 0.5f;
                    var outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    f.Leaf(foot + V(0f, 0.18f, 0f), foot + outward * 0.06f + V(0f, 0.24f, 0f), foot + outward * 0.12f + V(0f, 0.22f, 0f), 0.05f, Swatch.LeafMid, Swatch.LeafDark);
                }
            }
        }

        static void Book(ItemFrame f, Vector3 foot, float yaw, Vector3 size, Swatch cover)
        {
            Quaternion turn = PoiShapes.Yaw(yaw);
            using (f.Sub(foot, turn).Piece(cover))
            {
                f.Box(foot + V(0f, size.y * 0.52f, 0f), turn, V(size.x * 0.96f, size.y * 0.7f, size.z * 0.94f), Swatch.Paper);
                f.Box(foot + V(0f, size.y * 0.13f, 0f), turn, V(size.x, size.y * 0.2f, size.z), cover);
                f.Box(foot + V(0f, size.y * 0.9f, 0f), turn, V(size.x, size.y * 0.2f, size.z), cover);
                f.Box(foot + turn * V(-size.x * 0.5f, size.y * 0.5f, 0f), turn, V(0.012f, size.y + 0.004f, size.z + 0.004f), PoiTones.Dark(cover));
                f.Card(foot + turn * V(size.x * 0.05f, size.y + 0.004f, 0f), turn * PoiShapes.toBack, size.x * 0.5f, size.z * 0.3f, PoiTones.Light(cover));
            }
        }

        static void PhotoFrame(ItemFrame f, Vector3 foot, float yaw, int seed)
        {
            ItemFrame g = f.Sub(foot, PoiShapes.Yaw(yaw) * PoiShapes.Pitch(-14f));
            using (g.Piece(Swatch.WoodDark))
            {
                g.Panel(V(0f, 0.07f, 0f), V(0.11f, 0.14f, 0.014f), 0.012f, 0.004f, PoiGoods.Choose(seed, 40, Swatch.WoodDark, Swatch.Brass, Swatch.White), Swatch.PlasterSky);
                g.Card(V(0f, 0.045f, 0.0075f), 0.05f, 0.045f, PoiGoods.Choose(seed, 41, Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow));
                g.Card(V(0f, 0.083f, 0.0075f), 0.028f, 0.032f, Swatch.PlasterPeach);
            }
        }

        public static void Chest(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch wood = Swatch.WoodLight;
            const Swatch iron = Swatch.MetalDark;
            using (b.Group("Bau", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Block(V(0f, 0.035f, 0f), V(0.92f, 0.07f, 0.52f), 0.014f, Swatch.WoodDark);
                    for (int i = 0; i < 3; i++) f.Block(V(0f, 0.12f + i * 0.095f, 0f), V(0.88f, 0.092f, 0.47f), 0.01f, i == 1 ? Swatch.PlankDark : wood);
                    f.Loft(V(0f, 0.36f, 0f), Quaternion.identity, Swatch.RootDark, wood, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.455f, 0.25f, 0f, wood), new Hoop(0.05f, 0.455f, 0.25f, 0f, Swatch.WoodDark), new Hoop(0.1f, 0.455f, 0.21f, 0f, wood), new Hoop(0.13f, 0.455f, 0.13f, 0f, PoiTones.Light(wood)) });
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float x = side * 0.3f;
                        f.Loft(V(x, 0.36f, 0f), Quaternion.identity, iron, iron, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.032f, 0.262f, 0f, iron), new Hoop(0.054f, 0.032f, 0.262f, 0f, iron), new Hoop(0.108f, 0.032f, 0.22f, 0f, Swatch.MetalPlateDark), new Hoop(0.14f, 0.032f, 0.135f, 0f, Swatch.MetalPlateDark) });
                        f.Box(V(x, 0.2f, 0.242f), V(0.064f, 0.3f, 0.02f), iron);
                        for (int k = 0; k < 3; k++) f.Bolt(V(x, 0.09f + k * 0.1f, 0.252f), PoiShapes.toFront, 0.012f, 0.008f, Swatch.MetalLight);
                        f.Handle(V(side * 0.44f, 0.22f, 0f), PoiShapes.Yaw(side * 90f), 0.17f, false, 0.03f, 0.012f, Swatch.Rope);
                    }
                    f.Shape(V(0f, 0.335f, 0.25f), Quaternion.identity, 0.03f, 0.006f, Swatch.Brass, stackalloc Vector2[] { new Vector2(-0.05f, 0.05f), new Vector2(0.05f, 0.05f), new Vector2(0.05f, -0.03f), new Vector2(0f, -0.075f), new Vector2(-0.05f, -0.03f) });
                    f.Box(V(0f, 0.325f, 0.268f), V(0.014f, 0.034f, 0.006f), Swatch.Black);
                }
                f.Solid(V(0f, 0.25f, 0f), V(0.94f, 0.5f, 0.6f));
                f.LootTop(V(0f, 0.5f, 0f), 0.26f, 0.22f);
            }
        }

        public static void Cot(PoiBuild b, Vector3 position, float yaw) => Cot(b, position, yaw, false);

        public static void Cot(PoiBuild b, Vector3 position, float yaw, bool cell)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Catre", PartRole.Furniture))
            {
                using (f.Piece(cell ? Swatch.MetalPlateDark : Swatch.WoodLight))
                {
                    if (cell)
                    {
                        f.Block(V(0f, 0.4f, 0f), V(0.78f, 0.07f, 1.88f), 0.014f, Swatch.MetalPlateDark);
                        for (int sx = -1; sx <= 1; sx += 2)
                        {
                            for (int sz = -1; sz <= 1; sz += 2)
                            {
                                f.Leg(V(sx * 0.35f, 0f, sz * 0.86f), V(sx * 0.35f, 0.38f, sz * 0.86f), 0.05f, 0.05f, Swatch.MetalPlateDark);
                                f.Block(V(sx * 0.35f, 0.02f, sz * 0.86f), V(0.09f, 0.035f, 0.09f), 0.008f, Swatch.MetalDark);
                            }
                        }
                    }
                    else
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            f.Pipe(0.026f, 6, Swatch.WoodLight, true, stackalloc Vector3[] { V(side * 0.36f, 0.42f, -0.94f), V(side * 0.36f, 0.42f, 0.94f) });
                            for (int k = -1; k <= 1; k++) f.Leg(V(side * 0.33f, 0.022f, k * 0.76f + side * 0.02f), V(-side * 0.33f, 0.41f, k * 0.76f + side * 0.02f), 0.04f, 0.036f, Swatch.WoodDark);
                        }
                        f.Loft(V(0f, 0.41f, 0f), Quaternion.identity, Swatch.CharCanvas, Swatch.ClothOlive, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.35f, 0.9f, 0f, Swatch.ClothOlive), new Hoop(0.045f, 0.385f, 0.9f, 0f, Swatch.ClothOlive), new Hoop(0.058f, 0.35f, 0.9f, 0f, Swatch.TundraMoss) });
                    }
                    f.Cushion(V(0f, 0.495f, 0.04f), V(0.7f, 0.12f, 1.72f), 0.036f, cell ? Swatch.ClothGray : Swatch.ClothWhite);
                    if (cell)
                    {
                        for (int k = 0; k < 6; k++) f.Stripe(V(0f, 0.496f, -0.66f + k * 0.28f), V(0.71f, 0.125f, 0.05f), 0.036f, Swatch.MetalLight);
                    }
                    else
                    {
                        f.Block(V(0f, 0.484f, 0.3f), V(0.73f, 0.158f, 1.14f), 0.034f, Swatch.ClothRed);
                        f.Stripe(V(0f, 0.485f, 0.62f), V(0.74f, 0.163f, 0.08f), 0.034f, Swatch.PlasterCream);
                    }
                    f.Cushion(V(0f, 0.575f, -0.62f), PoiShapes.Pitch(8f), V(0.5f, 0.1f, 0.3f), 0.046f, Swatch.White, Swatch.White, Swatch.FloorTile);
                }
                f.Solid(V(0f, 0.28f, 0f), V(0.8f, 0.56f, 1.9f));
                f.LootTop(V(0f, 0.56f, 0.2f), 0.3f, 0.5f);
            }
        }

        public static void Shelf(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float width,
            float height,
            float depth,
            Swatch wood,
            bool goods) => Shelf(b, position, yaw, width, height, depth, wood, goods, wood == Swatch.MetalLight ? ShelfTheme.Market : ShelfTheme.Pantry);

        public static void Shelf(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float width,
            float height,
            float depth,
            Swatch wood,
            bool goods,
            ShelfTheme theme)
        {
            var f = new ItemFrame(b, position, yaw);
            bool metal = wood == Swatch.MetalLight;
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(wood);
            Swatch light = PoiTones.Light(wood);
            using (b.Group("Estante", PartRole.Furniture))
            {
                int levels = Mathf.Max(2, Mathf.RoundToInt(height / 0.42f));
                int openLevel = 1 + Mathf.Abs(PoiLoot.Hash(b.World(position))) % 2;
                float spacing = (height - 0.08f) / levels;
                using (f.Piece(wood))
                {
                    if (metal)
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            f.Block(V(side * (width * 0.5f - 0.02f), height * 0.5f, -depth * 0.5f + 0.035f), V(0.04f, height, 0.07f), 0.008f, wood);
                            f.Block(V(side * (width * 0.5f - 0.02f), 0.05f, 0.035f), V(0.036f, 0.1f, depth - 0.074f), 0.008f, dark);
                        }
                        f.Box(V(0f, height * 0.5f, -depth * 0.5f + 0.024f), V(width - 0.08f, height - 0.04f, 0.02f), Swatch.MetalPlate);
                        for (int k = 0; k < levels; k++) f.Box(V(0f, 0.04f + (k + 0.62f) * spacing, -depth * 0.5f + 0.037f), V(width - 0.1f, 0.012f, 0.008f), dark);
                        f.Block(V(0f, height - 0.08f, 0f), V(width, 0.15f, 0.05f), 0.012f, Accent(theme));
                        f.Box(V(0f, height - 0.08f, 0.028f), V(width * 0.6f, 0.04f, 0.008f), Swatch.White);
                    }
                    else
                    {
                        for (int side = -1; side <= 1; side += 2) f.Block(V(side * (width * 0.5f - 0.025f), (height - 0.043f) * 0.5f, 0f), V(0.05f, height - 0.043f, depth), 0.01f, wood);
                        int planks = Mathf.Max(3, Mathf.RoundToInt(width / 0.24f));
                        float plank = (width - 0.1f) / planks;
                        for (int i = 0; i < planks; i++) f.Faces(V(-width * 0.5f + 0.05f + (i + 0.5f) * plank, height * 0.5f - 0.025f, -depth * 0.5f + 0.018f + (i & 1) * 0.006f), V(plank, height - 0.06f, 0.03f), (i & 1) == 0 ? dark : PoiTones.Dark(dark), PoiBuild.faceAll & ~PoiBuild.faceBottom);
                        f.Block(V(0f, height - 0.02f, 0f), V(width, 0.045f, depth), 0.012f, light);
                        f.Box(V(0f, 0.02f, depth * 0.5f - 0.03f), V(width - 0.1f, 0.04f, 0.025f), dark);
                    }
                    for (int k = 0; k < levels; k++)
                    {
                        float y = 0.04f + k * spacing;
                        f.Box(V(0f, y, 0.015f), V(width - (metal ? 0.08f : 0.1f), 0.04f, depth - 0.03f), metal ? Swatch.MetalPlate : wood);
                        if (!metal)
                        {
                            f.Box(V(0f, y, depth * 0.5f + 0.003f), V(width - 0.1f, 0.03f, 0.012f), light);
                            continue;
                        }
                        f.Box(V(0f, y, depth * 0.5f + 0.004f), V(width - 0.08f, 0.045f, 0.014f), Swatch.ClothWhite);
                        for (int i = 0; i < 4; i++) f.Card(V((i - 1.5f) * width * 0.23f, y, depth * 0.5f + 0.0155f), 0.07f, 0.03f, PoiGoods.Choose(seed, k * 5 + i, Swatch.ClothYellow, Swatch.ClothYellow, Swatch.ClothRed));
                    }
                }
                for (int k = 0; k < levels; k++)
                {
                    if (!goods) break;
                    float y = 0.04f + k * spacing;
                    bool open = k == openLevel;
                    using (b.Role(PartRole.Decor)) Goods(b, f, V(0f, y + 0.02f, 0.02f), width - 0.16f, depth - 0.1f, spacing - (metal && k == levels - 1 ? 0.2f : 0.08f), open, theme, seed + k * 977);
                    if (open) f.LootShelf(V(0f, y + 0.02f, 0.03f), width * 0.5f - 0.1f, depth * 0.5f - 0.06f);
                }
                f.Solid(V(0f, height * 0.5f, 0f), V(width, height, depth));
            }
        }

        static Swatch Accent(ShelfTheme theme)
        {
            switch (theme)
            {
                case ShelfTheme.Clothing: return Swatch.ClothNavy;
                case ShelfTheme.Tools: return Swatch.ClothOrange;
                case ShelfTheme.Pharmacy: return Swatch.ClothGreen;
                case ShelfTheme.Storage: return Swatch.MetalPlateDark;
                default: return Swatch.ClothRed;
            }
        }

        static void Goods(
            PoiBuild b,
            ItemFrame f,
            Vector3 shelf,
            float width,
            float depth,
            float clearance,
            bool empty,
            ShelfTheme theme,
            int seed)
        {
            RollGoods(b, width);
            if (!empty) PoiGoods.Fill(f, shelf, width, depth, clearance, theme, seed);
        }

        static void RollGoods(PoiBuild b, float width)
        {
            float cursor = -width * 0.5f;
            int guard = 0;
            while (cursor < width * 0.5f - 0.06f && guard++ < 40)
            {
                float w = b.Range(0.07f, 0.2f);
                if (cursor + w > width * 0.5f) break;
                b.Skip(1);
                if (b.Chance(0.25f))
                {
                    cursor += w + 0.03f;
                    continue;
                }
                b.Skip(b.Chance(0.4f) ? 1 : 2);
                cursor += w + 0.015f;
            }
        }

        public static void RollShelf(PoiBuild b, float width, float height)
        {
            int levels = Mathf.Max(2, Mathf.RoundToInt(height / 0.42f));
            for (int k = 0; k < levels; k++) RollGoods(b, width - 0.16f);
        }

        public static void RollBooks(PoiBuild b, float width, float height)
        {
            int levels = Mathf.Max(2, Mathf.RoundToInt(height / 0.38f));
            for (int k = 0; k < levels; k++)
            {
                float cursor = -width * 0.5f + 0.06f;
                while (cursor < width * 0.5f - 0.1f)
                {
                    float w = b.Range(0.035f, 0.07f);
                    b.Range(0.18f, 0.27f);
                    if (b.Chance(0.12f))
                    {
                        cursor += 0.08f;
                        continue;
                    }
                    PoiStyles.Fabric(b);
                    cursor += w;
                }
            }
        }

        public static void Books(PoiBuild b, Vector3 position, float yaw, float width, float height)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch wood = Swatch.WoodDark;
            const float depth = 0.34f;
            using (b.Group("Livros", PartRole.Furniture))
            {
                int levels = Mathf.Max(2, Mathf.RoundToInt(height / 0.38f));
                float spacing = (height - 0.06f) / levels;
                using (f.Piece(wood))
                {
                    for (int side = -1; side <= 1; side += 2) f.Block(V(side * (width * 0.5f - 0.025f), (height - 0.05f) * 0.5f, 0f), V(0.05f, height - 0.05f, depth), 0.01f, wood);
                    f.Box(V(0f, height * 0.5f - 0.02f, -depth * 0.5f + 0.018f), V(width - 0.1f, height - 0.07f, 0.03f), Swatch.RootDark);
                    f.Block(V(0f, height - 0.025f, 0.005f), V(width, 0.05f, depth + 0.01f), 0.014f, Swatch.BarkLight);
                    f.Box(V(0f, 0.045f, depth * 0.5f - 0.03f), V(width - 0.1f, 0.05f, 0.025f), Swatch.RootDark);
                    for (int k = 0; k < levels; k++)
                    {
                        float y = 0.03f + k * spacing;
                        f.Box(V(0f, y, 0.015f), V(width - 0.1f, 0.04f, depth - 0.03f), wood);
                        f.Box(V(0f, y, depth * 0.5f + 0.003f), V(width - 0.1f, 0.03f, 0.012f), Swatch.BarkLight);
                    }
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        for (int k = 0; k < levels; k++)
                        {
                            float y = 0.03f + k * spacing;
                            float cursor = -width * 0.5f + 0.06f;
                            int index = 0;
                            while (cursor < width * 0.5f - 0.1f)
                            {
                                float w = b.Range(0.035f, 0.07f);
                                float h = Mathf.Min(spacing - 0.06f, b.Range(0.18f, 0.27f));
                                index++;
                                if (b.Chance(0.12f))
                                {
                                    Trinket(f, V(cursor + 0.04f, y + 0.02f, 0.05f), seed + k * 31 + index);
                                    cursor += 0.08f;
                                    continue;
                                }
                                Spine(f, V(cursor + w * 0.5f, y + 0.02f, 0f), w - 0.004f, h, depth * 0.7f, PoiStyles.Fabric(b), PoiGoods.Pick(seed, k * 31 + index));
                                cursor += w;
                            }
                        }
                    }
                }
                f.Solid(V(0f, height * 0.5f, 0f), V(width, height, depth));
            }
        }

        static void Spine(
            ItemFrame f,
            Vector3 foot,
            float width,
            float height,
            float depth,
            Swatch cover,
            float roll)
        {
            using (f.Sub(foot).Piece(cover))
            {
                float push = (roll - 0.5f) * 0.024f;
                f.Faces(foot + V(0f, height * 0.5f, push), V(width, height, depth), cover, PoiBuild.faceFront | PoiBuild.faceLeft | PoiBuild.faceRight | PoiBuild.faceTop);
                f.Card(foot + V(0f, height + 0.004f, push - 0.006f), PoiShapes.toBack, width * 0.72f, depth * 0.94f, Swatch.Paper);
                float front = depth * 0.5f + push + 0.004f;
                if (roll < 0.55f) f.Card(foot + V(0f, height * 0.72f, front), width * 0.98f, height * 0.09f, roll < 0.3f ? Swatch.Brass : Swatch.Paper);
                if (roll > 0.35f) f.Card(foot + V(0f, height * 0.2f, front), width * 0.98f, height * 0.05f, PoiTones.Light(cover));
            }
        }

        static void Trinket(ItemFrame f, Vector3 foot, int seed)
        {
            int kind = Mathf.FloorToInt(PoiGoods.Pick(seed, 3) * 5f);
            using (f.Sub(foot).Piece(Swatch.Brass))
            {
                switch (kind)
                {
                    case 0:
                        f.Lathe(foot, 8, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.WoodLight), new Spin(0.026f, 0.014f, Swatch.WoodLight), new Spin(0.007f, 0.02f, Swatch.Brass), new Spin(0.007f, 0.05f, Swatch.Brass) });
                        f.Ball(foot + V(0f, 0.09f, 0f), Vector3.one * 0.042f, 1, Swatch.ClothBlue);
                        f.Ball(foot + V(0.012f, 0.1f, 0.026f), V(0.02f, 0.024f, 0.018f), 0, Swatch.LeafLight);
                        f.Ball(foot + V(-0.02f, 0.078f, 0.024f), V(0.016f, 0.014f, 0.016f), 0, Swatch.LeafLight);
                        break;
                    case 1:
                        f.Lathe(foot, 6, stackalloc Spin[] { new Spin(0.032f, 0f, Swatch.WoodDark), new Spin(0.032f, 0.012f, Swatch.WoodDark), new Spin(0.026f, 0.014f, Swatch.Glass), new Spin(0.006f, 0.06f, Swatch.Hay), new Spin(0.026f, 0.106f, Swatch.Glass), new Spin(0.032f, 0.108f, Swatch.WoodDark), new Spin(0.032f, 0.12f, Swatch.WoodDark), new Spin(0f, 0.12f, Swatch.WoodDark) });
                        break;
                    case 2:
                        f.Lathe(foot, 6, stackalloc Spin[] { new Spin(0.024f, 0f, Swatch.Clay), new Spin(0.034f, 0.05f, Swatch.Clay), new Spin(0.026f, 0.05f, Swatch.Soil), new Spin(0f, 0.046f, Swatch.Soil) });
                        f.Ball(foot + V(0f, 0.08f, 0f), V(0.03f, 0.036f, 0.03f), 1, Swatch.Cactus);
                        f.Ball(foot + V(0f, 0.118f, 0f), Vector3.one * 0.01f, 0, Swatch.CactusFlower);
                        break;
                    case 3:
                        f.Lathe(foot, 8, stackalloc Spin[] { new Spin(0.026f, 0f, Swatch.WoodDark), new Spin(0.024f, 0.022f, Swatch.WoodDark), new Spin(0.008f, 0.03f, Swatch.Brass), new Spin(0.012f, 0.06f, Swatch.Gold), new Spin(0.034f, 0.09f, Swatch.Gold), new Spin(0.036f, 0.13f, Swatch.Gold), new Spin(0.028f, 0.13f, Swatch.Flash), new Spin(0f, 0.1f, Swatch.Brass) });
                        break;
                    default:
                        f.Ball(foot + V(0f, 0.04f, 0f), V(0.034f, 0.036f, 0.04f), 1, Swatch.Bone);
                        f.Box(foot + V(0f, 0.012f, 0.022f), V(0.036f, 0.022f, 0.024f), Swatch.Bone);
                        for (int side = -1; side <= 1; side += 2) f.Box(foot + V(side * 0.014f, 0.042f, 0.034f), V(0.013f, 0.014f, 0.012f), Swatch.Black);
                        break;
                }
            }
        }
    }
}
