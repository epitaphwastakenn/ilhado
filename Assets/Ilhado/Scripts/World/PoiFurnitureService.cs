using UnityEngine;

namespace Ilhado
{
    public static partial class PoiFurniture
    {
        static readonly string[] rackGuns = { "fuzil_m4", "escopeta_pump", "rifle_caca", "fuzil_ak", "carabina_sks", "rifle_patrulha", "carabina_9mm" };

        public static void HospitalBed(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            using (b.Group("Maca", PartRole.Furniture))
            {
                using (f.Piece(Swatch.MetalLight))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            f.Lathe(V(sx * 0.36f - 0.022f, 0.065f, sz * 0.82f), PoiShapes.toRight, 9, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.MetalLight), new Spin(0.062f, 0.004f, Swatch.ClothBlack), new Spin(0.062f, 0.04f, Swatch.ClothBlack), new Spin(0.03f, 0.044f, Swatch.ClothBlack), new Spin(0f, 0.044f, Swatch.MetalLight) });
                            f.Leg(V(sx * 0.36f, 0.09f, sz * 0.82f), V(sx * 0.36f, 0.2f, sz * 0.8f), 0.05f, 0.04f, Swatch.MetalPlateDark);
                        }
                        f.Block(V(sx * 0.36f, 0.21f, 0f), V(0.05f, 0.05f, 1.72f), 0.01f, Swatch.MetalPlateDark);
                        f.Leg(V(sx * 0.32f, 0.22f, -0.5f), V(sx * 0.32f, 0.54f, 0.34f), 0.036f, 0.036f, Swatch.MetalPlate);
                        f.Leg(V(sx * 0.3f, 0.22f, 0.5f), V(sx * 0.3f, 0.54f, -0.34f), 0.036f, 0.036f, Swatch.MetalLight);
                    }
                    f.Block(V(0f, 0.56f, 0f), V(0.88f, 0.07f, 1.9f), 0.014f, Swatch.MetalPlate);
                    for (int end = -1; end <= 1; end += 2)
                    {
                        float top = end < 0 ? 1.0f : 0.92f;
                        f.Shape(V(0f, 0f, end * 0.965f), Quaternion.identity, 0.045f, 0.012f, Swatch.White, Swatch.PlasterSky, Swatch.White, stackalloc Vector2[] { new Vector2(-0.45f, 0.5f), new Vector2(0.45f, 0.5f), new Vector2(0.45f, top - 0.09f), new Vector2(0.38f, top - 0.02f), new Vector2(0.26f, top), new Vector2(-0.26f, top), new Vector2(-0.38f, top - 0.02f), new Vector2(-0.45f, top - 0.09f) });
                    }
                    f.Block(V(0f, 0.72f, 0.99f), V(0.24f, 0.2f, 0.018f), 0.005f, Swatch.ClothBlack);
                    f.Card(V(0f, 0.71f, 1.003f), 0.19f, 0.16f, Swatch.White);
                    f.Card(V(-0.01f, 0.74f, 1.007f), 0.13f, 0.014f, Swatch.ClothRed);
                    f.Card(V(-0.01f, 0.7f, 1.007f), 0.13f, 0.01f, Swatch.MetalDark);
                    f.Card(V(-0.01f, 0.67f, 1.007f), 0.13f, 0.01f, Swatch.MetalDark);
                    f.Block(V(0f, 0.805f, 1.004f), V(0.07f, 0.03f, 0.012f), 0.004f, Swatch.MetalPlate);
                }
                using (f.Piece(Swatch.White))
                {
                    f.Cushion(V(0f, 0.675f, 0.27f), V(0.82f, 0.16f, 1.32f), 0.045f, Swatch.White, Swatch.White, Swatch.FloorTile);
                    ItemFrame back = f.Sub(V(0f, 0.62f, -0.33f), PoiShapes.Pitch(19f));
                    back.Block(V(0f, 0f, -0.31f), V(0.8f, 0.035f, 0.64f), 0.008f, Swatch.MetalPlateDark);
                    back.Cushion(V(0f, 0.085f, -0.31f), V(0.82f, 0.13f, 0.66f), 0.045f, Swatch.White, Swatch.White, Swatch.FloorTile);
                    back.Cushion(V(0f, 0.18f, -0.44f), PoiShapes.Pitch(5f), V(0.54f, 0.11f, 0.33f), 0.05f, Swatch.White, Swatch.White, Swatch.FloorTile);
                    for (int side = -1; side <= 1; side += 2) f.Leg(V(side * 0.3f, 0.58f, -0.62f), V(side * 0.3f, 0.75f, -0.72f), 0.03f, 0.03f, Swatch.MetalPlate);
                    f.Block(V(0f, 0.69f, 0.5f), V(0.86f, 0.22f, 0.86f), 0.04f, Swatch.PlasterSky);
                    f.Stripe(V(0f, 0.6925f, 0.12f), V(0.868f, 0.226f, 0.16f), 0.04f, Swatch.White);
                }
                using (f.Piece(Swatch.MetalLight))
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Pipe(0.014f, 5, Swatch.MetalPlate, false, stackalloc Vector3[] { V(side * 0.46f, 0.58f, -0.4f), V(side * 0.465f, 0.84f, -0.36f), V(side * 0.465f, 0.84f, 0.42f), V(side * 0.46f, 0.58f, 0.46f) });
                        for (int k = 0; k < 3; k++) f.Pipe(0.009f, 4, Swatch.MetalPlate, false, stackalloc Vector3[] { V(side * 0.462f, 0.6f, -0.16f + k * 0.2f), V(side * 0.465f, 0.84f, -0.16f + k * 0.2f) });
                    }
                }
                f.Solid(V(0f, 0.45f, 0f), V(0.96f, 0.9f, 2f));
                f.LootShelf(V(0f, 0.805f, 0.52f), 0.34f, 0.28f);
            }
        }

        public static void IvStand(PoiBuild b, Vector3 position)
        {
            var f = new ItemFrame(b, position, 0f);
            using (b.Group("Soro", PartRole.Decor))
            {
                using (f.Piece(Swatch.MetalLight))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float angle = i * Mathf.PI * 0.4f;
                        Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                        f.Leg(outward * 0.21f + V(0f, 0.07f, 0f), V(0f, 0.12f, 0f), 0.022f, 0.034f, Swatch.MetalLight);
                        f.Ball(outward * 0.2f + V(0f, 0.032f, 0f), Vector3.one * 0.032f, 0, Swatch.ClothBlack);
                    }
                    f.Pipe(0.018f, 6, Swatch.MetalPlate, false, stackalloc Vector3[] { V(0f, 0.08f, 0f), V(0f, 1.0f, 0f) });
                    f.Drum(V(0f, 0.96f, 0f), 0.028f, 0.07f, 6, 0.01f, Swatch.ClothBlack);
                    f.Pipe(0.011f, 5, Swatch.MetalPlate, false, stackalloc Vector3[] { V(0f, 1.0f, 0f), V(0f, 1.72f, 0f) });
                    f.Pipe(0.009f, 4, Swatch.MetalPlate, true, stackalloc Vector3[] { V(-0.17f, 1.68f, 0f), V(-0.15f, 1.65f, 0f), V(0f, 1.72f, 0f), V(0.15f, 1.65f, 0f), V(0.17f, 1.68f, 0f) });
                    f.Loft(V(0.155f, 1.38f, 0f), Quaternion.identity, Swatch.IceDark, Swatch.Glass, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.018f, 0.012f, 0.006f, Swatch.IceDark), new Hoop(0.04f, 0.058f, 0.026f, 0.012f, Swatch.IceDark), new Hoop(0.13f, 0.06f, 0.026f, 0.012f, Swatch.Ice), new Hoop(0.22f, 0.058f, 0.016f, 0.008f, Swatch.Glass), new Hoop(0.255f, 0.026f, 0.006f, 0.002f, Swatch.White) });
                    f.Card(V(0.155f, 1.5f, 0.031f), 0.064f, 0.06f, Swatch.White);
                    f.Card(V(0.155f, 1.51f, 0.035f), 0.04f, 0.012f, Swatch.ClothBlue);
                    f.Drum(V(0.155f, 1.3f, 0f), 0.012f, 0.06f, 5, 0.002f, Swatch.Glass);
                    f.Pipe(0.005f, 4, Swatch.PlasterSky, false, stackalloc Vector3[] { V(0.155f, 1.3f, 0f), V(0.12f, 1.0f, 0.03f), V(-0.02f, 0.86f, 0.06f), V(-0.19f, 0.88f, 0.1f) });
                }
            }
        }

        public static void Desk(PoiBuild b, Vector3 position, float yaw, bool computer)
        {
            var f = new ItemFrame(b, new ItemFrame(b, position, yaw).At(V(0f, 0f, -0.3f)), yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch wood = Swatch.WoodLight;
            const Swatch dark = Swatch.WoodDark;
            using (b.Group("Escrivaninha", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Block(V(0f, 0.74f, 0f), V(1.4f, 0.05f, 0.7f), 0.016f, wood);
                    f.Block(V(0.48f, 0.38f, 0f), V(0.4f, 0.67f, 0.62f), 0.012f, dark);
                    f.Box(V(0.48f, 0.03f, -0.01f), V(0.36f, 0.06f, 0.56f), Swatch.RootDark);
                    for (int k = 0; k < 3; k++)
                    {
                        float y = 0.17f + k * 0.215f;
                        f.Panel(V(0.48f, y, 0.316f), V(0.36f, 0.195f, 0.032f), 0.022f, 0.008f, wood, PoiTones.Light(wood));
                        f.Handle(V(0.48f, y, 0.324f), 0.12f, false, 0.024f, 0.008f, Swatch.Brass);
                    }
                    for (int sz = -1; sz <= 1; sz += 2) f.Leg(V(-0.65f, 0f, sz * 0.29f), V(-0.63f, 0.715f, sz * 0.28f), 0.045f, 0.07f, dark);
                    f.Box(V(-0.63f, 0.66f, 0f), V(0.04f, 0.1f, 0.52f), dark);
                    f.Box(V(-0.17f, 0.42f, -0.31f), V(0.94f, 0.56f, 0.03f), dark);
                    f.Panel(V(-0.17f, 0.42f, -0.285f), V(0.86f, 0.46f, 0.02f), 0.05f, 0.008f, dark, wood);
                }
                using (b.Role(PartRole.Decor))
                {
                    if (computer) Computer(f, V(-0.17f, 0.765f, -0.1f));
                    else
                    {
                        Swatch cover = b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen);
                        using (f.Fine())
                        {
                            f.Block(V(-0.2f, 0.7685f, 0.1f), V(0.44f, 0.008f, 0.3f), 0.002f, Swatch.PaintGreen);
                            Book(f, V(-0.3f, 0.765f, -0.16f), 10f, V(0.26f, 0.04f, 0.19f), cover);
                            Book(f, V(-0.29f, 0.811f, -0.16f), -9f, V(0.22f, 0.03f, 0.16f), PoiTones.Dark(cover));
                            f.Box(V(-0.2f, 0.7755f, 0.1f), PoiShapes.Yaw(-7f), V(0.17f, 0.006f, 0.23f), Swatch.White);
                            for (int k = 0; k < 5; k++) f.Box(V(-0.2f, 0.7805f, 0.18f - k * 0.034f), PoiShapes.Yaw(-7f), V(0.12f, 0.005f, 0.01f), Swatch.MetalLight);
                            f.Pipe(0.005f, 4, Swatch.ClothBlue, true, stackalloc Vector3[] { V(-0.08f, 0.78f, 0.16f), V(-0.02f, 0.78f, 0.04f) });
                        }
                    }
                    using (f.Fine())
                    {
                        DeskLamp(f, V(-0.6f, 0.765f, -0.2f), PoiGoods.Choose(seed, 1, Swatch.PaintGreen, Swatch.ClothRed, Swatch.MetalDark, Swatch.Brass));
                        f.Mug(V(-0.56f, 0.765f, 0.14f), 0.034f, 0.08f, PoiGoods.Choose(seed, 2, Swatch.White, Swatch.ClothBlue, Swatch.ClothYellow), 160f);
                    }
                }
                f.Solid(V(0f, 0.38f, 0f), V(1.4f, 0.76f, 0.7f));
                f.LootTop(V(0.37f, 0.765f, 0.02f), 0.24f, 0.3f);
            }
            OfficeChair(b, f.At(V(-0.1f, 0f, 0.62f)), yaw + 180f);
        }

        static void Computer(ItemFrame f, Vector3 foot)
        {
            const Swatch shell = Swatch.PlasterCream;
            Swatch dark = PoiTones.Dark(shell);
            using (f.Sub(foot).Piece(shell))
            {
                f.Block(foot + V(0f, 0.045f, -0.02f), V(0.46f, 0.09f, 0.36f), 0.012f, shell);
                f.Card(foot + V(0.12f, 0.05f, 0.1645f), 0.14f, 0.02f, Swatch.ClothBlack);
                f.Card(foot + V(-0.17f, 0.05f, 0.1645f), 0.018f, 0.018f, Swatch.LeafLight);
                f.Drum(foot + V(0f, 0.09f, -0.02f), 0.1f, 0.026f, 8, 0.008f, dark);
                f.Loft(foot + V(0f, 0.28f, -0.17f), PoiShapes.toFront, shell, shell, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.12f, 0.1f, 0.03f, dark), new Hoop(0.12f, 0.17f, 0.14f, 0.04f, dark), new Hoop(0.15f, 0.215f, 0.172f, 0.03f, dark, shell), new Hoop(0.3f, 0.22f, 0.176f, 0.03f, shell, PoiTones.Light(shell)), new Hoop(0.318f, 0.205f, 0.162f, 0.03f, PoiTones.Light(shell)) });
                f.Loft(foot + V(0f, 0.285f, 0.146f), PoiShapes.toFront, dark, Swatch.CharLens, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.18f, 0.135f, 0.02f, dark), new Hoop(0.008f, 0.176f, 0.13f, 0.02f, dark), new Hoop(0.002f, 0.16f, 0.115f, 0.03f, Swatch.ClothBlack), new Hoop(0.01f, 0.11f, 0.075f, 0.03f, Swatch.CharLens) });
                for (int k = 0; k < 4; k++) f.Card(foot + V(-0.05f + (k & 1) * 0.012f, 0.345f - k * 0.03f, 0.1605f), 0.1f - k * 0.016f, 0.01f, Swatch.LeafLight);
                f.Card(foot + V(0.16f, 0.137f, 0.148f), 0.02f, 0.012f, Swatch.LeafLight);
                f.Loft(foot + V(0f, 0f, 0.27f), Quaternion.identity, shell, dark, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.2f, 0.075f, 0.01f, dark), new Hoop(0.022f, 0.2f, 0.075f, 0.01f, shell), new Hoop(0.03f, 0.19f, 0.066f, 0.01f, PoiTones.Light(shell)) });
                for (int row = 0; row < 4; row++) f.Box(foot + V(row == 0 ? 0f : -0.02f, 0.034f, 0.317f - row * 0.031f), V(row == 0 ? 0.18f : 0.33f, 0.012f, 0.022f), row == 0 ? Swatch.White : Swatch.PlasterWhite);
                f.Block(foot + V(0.27f, 0.015f, 0.27f), V(0.055f, 0.03f, 0.085f), 0.012f, shell);
                f.Pipe(0.004f, 3, Swatch.MetalLight, false, stackalloc Vector3[] { foot + V(0.27f, 0.01f, 0.23f), foot + V(0.28f, 0.006f, 0.12f), foot + V(0.23f, 0.02f, 0.04f) });
            }
        }

        static void DeskLamp(ItemFrame f, Vector3 foot, Swatch paint)
        {
            using (f.Sub(foot).Piece(paint))
            {
                f.Drum(foot, 0.07f, 0.024f, 9, 0.008f, PoiTones.Dark(paint));
                f.Pipe(0.008f, 5, Swatch.Brass, false, stackalloc Vector3[] { foot + V(0f, 0.02f, 0f), foot + V(-0.03f, 0.2f, -0.03f), foot + V(0.05f, 0.34f, 0.04f) });
                f.Ball(foot + V(-0.03f, 0.2f, -0.03f), Vector3.one * 0.015f, 0, Swatch.BrassDark);
                f.Lathe(foot + V(0.05f, 0.36f, 0.04f), PoiShapes.Yaw(50f) * PoiShapes.Pitch(142f), 9, stackalloc Spin[] { new Spin(0f, 0f, paint), new Spin(0.026f, 0.004f, PoiTones.Light(paint)), new Spin(0.032f, 0.03f, paint), new Spin(0.075f, 0.1f, paint), new Spin(0.068f, 0.098f, PoiTones.Dark(paint)), new Spin(0.026f, 0.05f, Swatch.PlasterCream), new Spin(0f, 0.09f, Swatch.Flash) });
            }
        }

        public static void OfficeChair(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch cloth = PoiGoods.Choose(seed, 1, Swatch.ClothNavy, Swatch.ClothBlack, Swatch.TimberRedDark, Swatch.PaintGreen);
            using (b.Group("CadeiraEscritorio", PartRole.Furniture))
            {
                using (f.Piece(cloth))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        float angle = i * Mathf.PI * 0.4f + 0.3f;
                        Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                        f.Leg(outward * 0.235f + V(0f, 0.085f, 0f), V(0f, 0.115f, 0f), 0.03f, 0.05f, Swatch.MetalPlateDark);
                        f.Lathe(outward * 0.225f + V(0f, 0.03f, 0f) - V(-outward.z, 0f, outward.x) * 0.016f, Quaternion.FromToRotation(Vector3.up, V(-outward.z, 0f, outward.x)), 7, stackalloc Spin[] { new Spin(0f, 0f, Swatch.ClothBlack), new Spin(0.03f, 0f, Swatch.ClothBlack), new Spin(0.03f, 0.032f, Swatch.Rubber), new Spin(0f, 0.032f, Swatch.ClothBlack) });
                    }
                    f.Lathe(V(0f, 0.09f, 0f), 7, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.MetalDark), new Spin(0.04f, 0.05f, Swatch.MetalPlateDark), new Spin(0.03f, 0.06f, Swatch.ClothBlack), new Spin(0.03f, 0.2f, Swatch.ClothBlack), new Spin(0.02f, 0.2f, Swatch.MetalPlate), new Spin(0.02f, 0.32f, Swatch.MetalPlate) });
                    f.Block(V(0f, 0.415f, 0f), V(0.24f, 0.034f, 0.26f), 0.01f, Swatch.ClothBlack);
                    f.Cushion(V(0f, 0.475f, 0.01f), V(0.46f, 0.1f, 0.45f), 0.045f, cloth);
                    f.Leg(V(0f, 0.43f, -0.1f), V(0f, 0.46f, -0.23f), new Vector2(0.06f, 0.02f), new Vector2(0.06f, 0.02f), Swatch.ClothBlack, PoiShapes.capBoth);
                    f.Leg(V(0f, 0.44f, -0.225f), V(0f, 0.75f, -0.235f), new Vector2(0.06f, 0.02f), new Vector2(0.05f, 0.02f), Swatch.ClothBlack, PoiShapes.capBoth);
                    f.Cushion(V(0f, 0.79f, -0.195f), PoiShapes.Pitch(-84f), V(0.42f, 0.075f, 0.46f), 0.036f, cloth);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Pipe(0.013f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { V(side * 0.12f, 0.42f, 0.02f), V(side * 0.235f, 0.43f, 0.02f), V(side * 0.24f, 0.62f, 0.01f) });
                        f.Block(V(side * 0.24f, 0.635f, 0.01f), V(0.05f, 0.03f, 0.24f), 0.012f, Swatch.ClothBlack);
                    }
                }
                f.Solid(V(0f, 0.5f, 0f), V(0.5f, 1.0f, 0.5f));
            }
        }

        public static void FilingCabinet(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch paint = PoiGoods.Choose(seed, 1, Swatch.MetalLight, Swatch.MetalLight, Swatch.RoofGreen, Swatch.ClothKhaki);
            using (b.Group("Arquivo", PartRole.Furniture))
            {
                using (f.Piece(paint))
                {
                    f.Box(V(0f, 0.025f, -0.01f), V(0.44f, 0.05f, 0.52f), Swatch.MetalDark);
                    f.Block(V(0f, 0.675f, -0.02f), V(0.5f, 1.25f, 0.55f), 0.012f, paint);
                    for (int k = 0; k < 4; k++)
                    {
                        float y = 0.21f + k * 0.31f;
                        bool ajar = k == 2 && PoiGoods.Pick(seed, 2) < 0.4f;
                        float z = 0.262f + (ajar ? 0.03f : 0f);
                        f.Panel(V(0f, y, z), V(0.455f, 0.29f, 0.03f), 0.018f, 0.006f, paint, PoiTones.Light(paint));
                        f.Block(V(0f, y + 0.055f, z + 0.02f), V(0.13f, 0.045f, 0.012f), 0.004f, Swatch.MetalPlate);
                        f.Card(V(0f, y + 0.055f, z + 0.0305f), 0.105f, 0.028f, Swatch.Paper);
                        f.Shape(V(0f, y - 0.03f, z + 0.024f), PoiShapes.Yaw(-90f), 0.15f, 0.004f, Swatch.MetalDark, stackalloc Vector2[] { new Vector2(-0.018f, 0.018f), new Vector2(0.016f, 0.018f), new Vector2(0.02f, 0.006f), new Vector2(0.008f, -0.016f), new Vector2(-0.018f, -0.01f) });
                    }
                    f.Lathe(V(0.19f, 1.245f, 0.25f), PoiShapes.toFront, 6, stackalloc Spin[] { new Spin(0.016f, 0f, Swatch.MetalPlate), new Spin(0.014f, 0.016f, Swatch.RockLight), new Spin(0f, 0.016f, Swatch.MetalDark) });
                }
                f.Solid(V(0f, 0.65f, 0f), V(0.5f, 1.3f, 0.6f));
                f.LootTop(V(0f, 1.3f, 0f), 0.2f, 0.24f);
            }
        }

        public static void Locker(PoiBuild b, Vector3 position, float yaw, Swatch paint)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(paint);
            using (b.Group("Armario", PartRole.Furniture))
            {
                using (f.Piece(paint))
                {
                    for (int sx = -1; sx <= 1; sx += 2) f.Box(V(sx * 0.21f, 0.05f, 0f), V(0.05f, 0.1f, 0.42f), Swatch.MetalDark);
                    f.Block(V(0f, 0.96f, -0.015f), V(0.5f, 1.74f, 0.45f), 0.012f, paint);
                    f.Loft(V(0f, 1.83f, -0.015f), Quaternion.identity, paint, paint, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.25f, 0.225f, 0f, paint), new Hoop(0.02f, 0.25f, 0.225f, 0f, paint), new Hoop(0.07f, 0.24f, 0.12f, 0f, PoiTones.Light(paint), paint, 0f, -0.09f) });
                    f.Block(V(0f, 0.96f, 0.222f), V(0.44f, 1.66f, 0.034f), 0.008f, paint, PoiTones.Light(paint), dark);
                    f.Louvres(V(0f, 1.6f, 0.252f), Quaternion.identity, new Vector2(0.27f, 0.17f), 5, 0.018f, paint, Swatch.Black);
                    f.Louvres(V(0f, 0.3f, 0.252f), Quaternion.identity, new Vector2(0.27f, 0.13f), 4, 0.018f, paint, Swatch.Black);
                    f.Block(V(0.15f, 1.0f, 0.246f), V(0.06f, 0.2f, 0.02f), 0.006f, Swatch.MetalPlateDark);
                    f.Leg(V(0.15f, 1.05f, 0.262f), V(0.15f, 0.95f, 0.272f), new Vector2(0.022f, 0.014f), new Vector2(0.03f, 0.014f), Swatch.MetalPlate, PoiShapes.capBoth);
                    f.Block(V(-0.05f, 1.36f, 0.242f), V(0.13f, 0.07f, 0.008f), 0.003f, Swatch.White);
                    int digits = 1 + Mathf.FloorToInt(PoiGoods.Pick(seed, 1) * 3f);
                    for (int i = 0; i < digits; i++) f.Card(V(-0.05f + (i - (digits - 1) * 0.5f) * 0.03f, 1.36f, 0.2505f), 0.014f, 0.042f, Swatch.ClothBlack);
                    if (PoiGoods.Pick(seed, 2) < 0.6f)
                    {
                        f.Block(V(0.15f, 0.865f, 0.27f), V(0.045f, 0.045f, 0.02f), 0.006f, Swatch.Brass);
                        f.Pipe(0.005f, 4, Swatch.MetalPlate, false, stackalloc Vector3[] { V(0.135f, 0.885f, 0.27f), V(0.138f, 0.915f, 0.268f), V(0.162f, 0.915f, 0.268f), V(0.165f, 0.885f, 0.27f) });
                    }
                    for (int k = 0; k < 3; k++) f.Box(V(-0.226f, 0.36f + k * 0.6f, 0.236f), V(0.014f, 0.08f, 0.018f), Swatch.MetalPlate);
                }
                f.Solid(V(0f, 0.95f, 0f), V(0.5f, 1.9f, 0.5f));
            }
        }

        public static void Footlocker(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch paint = Swatch.ClothOlive;
            using (b.Group("Bau", PartRole.Furniture))
            {
                using (f.Piece(paint))
                {
                    f.Block(V(0f, 0.13f, 0f), V(0.79f, 0.24f, 0.43f), 0.012f, paint);
                    f.Box(V(0f, 0.255f, 0f), V(0.77f, 0.02f, 0.41f), Swatch.Black);
                    f.Block(V(0f, 0.325f, 0f), V(0.8f, 0.12f, 0.44f), 0.018f, paint);
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            f.Block(V(sx * 0.375f, 0.045f, sz * 0.195f), V(0.08f, 0.08f, 0.08f), 0.014f, Swatch.MetalPlateDark);
                            f.Block(V(sx * 0.38f, 0.345f, sz * 0.2f), V(0.075f, 0.084f, 0.075f), 0.018f, Swatch.MetalPlateDark);
                        }
                        f.Block(V(sx * 0.2f, 0.26f, 0.224f), V(0.05f, 0.1f, 0.016f), 0.005f, Swatch.MetalPlate);
                        f.Box(V(sx * 0.2f, 0.27f, 0.235f), V(0.026f, 0.05f, 0.012f), Swatch.MetalDark);
                        f.Handle(V(sx * 0.4f, 0.17f, 0f), PoiShapes.Yaw(sx * 90f), 0.15f, false, 0.018f, 0.01f, Swatch.MetalDark);
                    }
                    f.Card(V(0f, 0.13f, 0.2195f), 0.26f, 0.07f, Swatch.ClothKhaki);
                    for (int k = 0; k < 5; k++) f.Card(V(-0.09f + k * 0.045f, 0.13f, 0.2235f), 0.022f, 0.036f, Swatch.ClothBlack);
                    f.Box(V(0f, 0.38f, 0f), V(0.034f, 0.014f, 0.445f), Swatch.TundraMoss);
                }
                f.Solid(V(0f, 0.2f, 0f), V(0.84f, 0.4f, 0.48f));
                f.LootTop(V(0f, 0.385f, 0f), 0.34f, 0.18f);
            }
        }

        public static void WeaponRack(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch frame = Swatch.MetalPlateDark;
            using (b.Group("Armeiro", PartRole.Furniture))
            {
                using (f.Piece(frame))
                {
                    f.Block(V(0f, 0.08f, 0.02f), V(1.2f, 0.16f, 0.29f), 0.014f, Swatch.MetalDark);
                    f.Box(V(0f, 0.91f, -0.14f), V(1.14f, 1.5f, 0.03f), Swatch.WoodDark);
                    for (int i = 0; i < 5; i++) f.Box(V(-0.456f + i * 0.228f, 0.93f, -0.122f), V(0.216f, 1.5f, 0.012f), (i & 1) == 0 ? Swatch.WoodLight : Swatch.PlankDark);
                    for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.575f, 0.92f, -0.06f), V(0.05f, 1.54f, 0.17f), 0.012f, frame);
                    f.Block(V(0f, 1.67f, -0.05f), V(1.2f, 0.06f, 0.2f), 0.014f, frame);
                    f.Block(V(0f, 0.24f, 0.0f), V(1.1f, 0.04f, 0.22f), 0.01f, Swatch.WoodDark);
                    f.Box(V(0f, 0.28f, 0.1f), V(1.1f, 0.06f, 0.02f), Swatch.WoodLight);
                    f.Block(V(0f, 1.3f, -0.075f), V(1.1f, 0.05f, 0.08f), 0.01f, Swatch.WoodDark);
                    for (int i = 0; i <= 4; i++) f.Block(V(-0.52f + i * 0.26f, 1.3f, -0.02f), V(0.045f, 0.05f, 0.05f), 0.01f, Swatch.WoodLight);
                    f.Pipe(0.014f, 6, Swatch.MetalPlate, true, stackalloc Vector3[] { V(-0.57f, 0.86f, 0.075f), V(0.57f, 0.86f, 0.075f) });
                    for (int side = -1; side <= 1; side += 2) f.Block(V(side * 0.57f, 0.86f, 0.05f), V(0.05f, 0.08f, 0.07f), 0.01f, Swatch.MetalPlateDark);
                    f.Block(V(0.5f, 0.8f, 0.09f), V(0.06f, 0.055f, 0.03f), 0.008f, Swatch.Brass);
                    f.Pipe(0.007f, 4, Swatch.MetalPlate, false, stackalloc Vector3[] { V(0.483f, 0.825f, 0.09f), V(0.485f, 0.88f, 0.088f), V(0.515f, 0.88f, 0.088f), V(0.517f, 0.825f, 0.09f) });
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        int first = Mathf.FloorToInt(PoiGoods.Pick(seed, 1) * rackGuns.Length);
                        for (int i = 0; i < 4; i++)
                        {
                            string gun = rackGuns[(first + i * (1 + (seed & 1))) % rackGuns.Length];
                            float x = -0.39f + i * 0.26f;
                            float length = PoiGoods.LengthOf(gun);
                            if (length <= 0f || PoiGoods.Pick(seed, i + 20) < 0.12f) continue;
                            f.Hang(gun, V(x, 0.265f + length * 0.5f, 0.0f), true, 1.5f, 1f);
                        }
                        for (int i = 0; i < 3; i++) AmmoBox(f, V(-0.36f + i * 0.36f, 1.7f, -0.05f), PoiGoods.Choose(seed, i + 40, Swatch.ClothOlive, Swatch.ClothKhaki, Swatch.PaintGreen));
                    }
                }
                f.Solid(V(0f, 0.85f, -0.02f), V(1.2f, 1.7f, 0.32f));
            }
        }

        public static void AmmoBox(ItemFrame f, Vector3 foot, Swatch paint)
        {
            using (f.Sub(foot).Piece(paint))
            {
                f.Block(foot + V(0f, 0.065f, 0f), V(0.24f, 0.13f, 0.12f), 0.008f, paint);
                f.Block(foot + V(0f, 0.14f, 0f), V(0.25f, 0.028f, 0.13f), 0.008f, PoiTones.Dark(paint));
                f.Handle(foot + V(0f, 0.152f, 0f), PoiShapes.toBack, 0.12f, false, 0.026f, 0.007f, Swatch.MetalDark);
                f.Card(foot + V(0f, 0.065f, 0.0645f), 0.13f, 0.045f, Swatch.ClothYellow);
                f.Card(foot + V(0f, 0.065f, 0.0685f), 0.09f, 0.012f, Swatch.ClothBlack);
            }
        }

        public static void MedicineCabinet(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch shell = Swatch.White;
            using (b.Group("ArmarioRemedio", PartRole.Furniture))
            {
                using (f.Piece(shell))
                {
                    f.Box(V(0f, 0.04f, -0.01f), V(0.84f, 0.08f, 0.3f), Swatch.MetalDark);
                    f.Block(V(0f, 0.34f, -0.01f), V(0.9f, 0.54f, 0.36f), 0.014f, shell);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * 0.435f, 1.24f, -0.01f), V(0.03f, 1.28f, 0.36f), 0.008f, shell);
                        f.Panel(V(side * 0.215f, 0.34f, 0.172f), V(0.4f, 0.47f, 0.028f), 0.045f, 0.01f, shell, Swatch.PlasterSky);
                        f.Handle(V(side * 0.045f, 0.42f, 0.186f), 0.11f, true, 0.024f, 0.008f, Swatch.MetalPlate);
                        for (int end = 0; end < 2; end++) f.Block(V(side * 0.215f, end == 0 ? 0.65f : 1.81f, 0.176f), V(0.41f, 0.045f, 0.026f), 0.006f, Swatch.MetalPlate);
                        for (int end = -1; end <= 1; end += 2) f.Block(V(side * 0.215f + end * 0.186f, 1.23f, 0.176f), V(0.038f, 1.2f, 0.026f), 0.006f, Swatch.MetalPlate);
                        f.Handle(V(side * 0.03f, 1.2f, 0.188f), 0.12f, true, 0.02f, 0.007f, Swatch.MetalDark);
                    }
                    f.Box(V(0f, 1.24f, -0.176f), V(0.86f, 1.26f, 0.02f), Swatch.PlasterSky);
                    f.Block(V(0f, 1.87f, 0f), V(0.9f, 0.06f, 0.39f), 0.016f, shell);
                    for (int k = 0; k < 4; k++) f.Box(V(0f, 0.63f + k * 0.29f, -0.02f), V(0.85f, 0.016f, 0.3f), Swatch.Glass);
                    f.Lathe(V(0f, 1.74f, 0.19f), PoiShapes.toFront, 12, stackalloc Spin[] { new Spin(0.085f, 0f, Swatch.ClothRed), new Spin(0.082f, 0.012f, Swatch.White), new Spin(0f, 0.012f, Swatch.White) });
                    f.Card(V(0f, 1.74f, 0.2065f), 0.105f, 0.034f, Swatch.Red);
                    f.Card(V(0f, 1.74f, 0.2065f), 0.034f, 0.105f, Swatch.Red);
                }
                for (int side = -1; side <= 1; side += 2) b.Glass(f.At(V(side * 0.215f, 1.23f, 0.18f)), f.rotation, V(0.34f, 1.12f, 0.02f), Swatch.Glass);
                using (b.Role(PartRole.Decor))
                {
                    for (int k = 0; k < 4; k++) PoiGoods.Fill(f, V(0f, 0.64f + k * 0.29f, -0.02f), 0.82f, 0.26f, 0.27f, ShelfTheme.Pharmacy, seed + k * 311);
                }
                f.Solid(V(0f, 0.95f, 0f), V(0.9f, 1.9f, 0.4f));
            }
        }

        public static void Curtain(PoiBuild b, Vector3 position, float yaw, float length)
        {
            var f = new ItemFrame(b, position, yaw - 90f);
            using (b.Group("Cortina", PartRole.Furniture))
            {
                using (f.Piece(Swatch.PlasterSky))
                {
                    f.Pipe(0.016f, 6, Swatch.MetalPlate, true, stackalloc Vector3[] { V(-length * 0.5f, 2.0f, 0f), V(length * 0.5f, 2.0f, 0f) });
                    f.Pipe(0.018f, 6, Swatch.MetalPlate, false, stackalloc Vector3[] { V(length * 0.5f - 0.015f, 0f, 0f), V(length * 0.5f - 0.015f, 2.0f, 0f) });
                    f.Drum(V(length * 0.5f - 0.015f, 0f, 0f), 0.05f, 0.034f, 8, 0.01f, Swatch.MetalDark);
                    int rings = Mathf.RoundToInt(length / 0.2f);
                    for (int i = 0; i < rings; i++) f.Box(V(-length * 0.5f + (i + 0.5f) * length / rings, 1.975f, 0f), V(0.012f, 0.06f, 0.04f), Swatch.MetalLight);
                    f.Drape(V(-length * 0.5f + 0.05f, 1.95f, 0f), V(length * 0.5f - 0.05f, 1.95f, 0f), 1.62f, rings, 0.045f, 0.06f, Swatch.PlasterSky, Swatch.YetiSkin);
                }
            }
        }

        static void Bars(ItemFrame f, float from, float to, float height)
        {
            const Swatch steel = Swatch.MetalPlateDark;
            float middle = (from + to) * 0.5f;
            float width = to - from;
            using (f.Sub(V(middle, 0f, 0f)).Piece(steel))
            {
                f.Block(V(middle, height, 0f), V(width, 0.09f, 0.09f), 0.012f, steel);
                f.Block(V(middle, 0.045f, 0f), V(width, 0.09f, 0.09f), 0.012f, steel);
                for (int side = -1; side <= 1; side += 2) f.Block(V(middle + side * (width * 0.5f - 0.03f), height * 0.5f, 0f), V(0.06f, height - 0.04f, 0.07f), 0.01f, steel);
                for (float x = from + 0.14f; x < to - 0.08f; x += 0.16f) f.Pipe(0.019f, 5, Swatch.MetalLight, false, stackalloc Vector3[] { V(x, 0.08f, 0f), V(x, height - 0.04f, 0f) });
                for (int k = 0; k < 2; k++) f.Box(V(middle, 0.72f + k * 0.72f, 0f), V(width - 0.04f, 0.05f, 0.048f), steel);
            }
        }

        public static void CellBars(PoiBuild b, Vector3 position, float yaw, float length, float door)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch steel = Swatch.MetalPlateDark;
            const float height = 2.05f;
            using (b.Group("Grade", PartRole.Furniture))
            {
                float doorStart = length * 0.5f - door - 0.2f;
                if (door > 0f)
                {
                    Bars(f, -length * 0.5f, doorStart, height);
                    Bars(f, doorStart + door, length * 0.5f, height);
                    using (f.Sub(V(doorStart + door * 0.5f, height, 0f)).Piece(steel)) f.Block(V(doorStart + door * 0.5f, height, 0f), V(door + 0.02f, 0.09f, 0.09f), 0.012f, steel);
                    using (f.Sub(V(doorStart + door * 0.5f, 0f, 0f)).Piece(steel)) f.Block(V(doorStart + door * 0.5f, 0.017f, 0f), V(door, 0.034f, 0.08f), 0.012f, Swatch.MetalLight);
                }
                else Bars(f, -length * 0.5f, length * 0.5f, height);
                if (door > 0f)
                {
                    float slidFrom = Mathf.Max(-length * 0.5f + 0.02f, doorStart - door);
                    float slid = (slidFrom + doorStart) * 0.5f;
                    float slidWidth = doorStart - slidFrom;
                    using (f.Piece(steel))
                    {
                        f.Block(V(slid, 0.05f, 0.095f), V(slidWidth, 0.07f, 0.045f), 0.008f, steel);
                        f.Block(V(slid, height - 0.05f, 0.095f), V(slidWidth, 0.07f, 0.045f), 0.008f, steel);
                        for (int side = 0; side < 2; side++) f.Block(V(side == 0 ? slidFrom + 0.025f : doorStart - 0.025f, height * 0.5f, 0.095f), V(0.05f, height - 0.1f, 0.045f), 0.008f, steel);
                        for (float x = slidFrom + 0.12f; x < doorStart - 0.08f; x += 0.16f) f.Pipe(0.017f, 5, Swatch.MetalLight, false, stackalloc Vector3[] { V(x, 0.08f, 0.095f), V(x, height - 0.08f, 0.095f) });
                        f.Block(V(doorStart - 0.09f, 1.05f, 0.1f), V(0.17f, 0.24f, 0.06f), 0.012f, Swatch.MetalLight);
                        f.Lathe(V(doorStart - 0.09f, 1.08f, 0.128f), PoiShapes.toFront, 7, stackalloc Spin[] { new Spin(0.026f, 0f, Swatch.Brass), new Spin(0.022f, 0.01f, Swatch.Brass), new Spin(0f, 0.01f, Swatch.Black) });
                        for (int k = 0; k < 2; k++) f.Lathe(V(slidFrom + 0.16f + k * (slidWidth - 0.32f), height + 0.03f, 0.075f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.042f, 0f, Swatch.MetalLight), new Spin(0.042f, 0.034f, Swatch.MetalPlate), new Spin(0f, 0.036f, Swatch.MetalDark) });
                    }
                    f.Solid(V((-length * 0.5f + doorStart) * 0.5f, height * 0.5f, 0f), V(doorStart + length * 0.5f, height, 0.1f));
                    f.Solid(V((doorStart + door + length * 0.5f) * 0.5f, height * 0.5f, 0f), V(length * 0.5f - doorStart - door, height, 0.1f));
                }
                else
                {
                    f.Solid(V(0f, height * 0.5f, 0f), V(length, height, 0.1f));
                }
            }
        }
    }
}
