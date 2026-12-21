using UnityEngine;

namespace Ilhado
{
    public static partial class PoiFurniture
    {
        public static void KitchenCounter(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float length,
            Swatch body,
            Swatch top)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const float depth = 0.62f;
            const float height = 0.9f;
            const float slab = 0.05f;
            Swatch field = PoiTones.Dark(body);
            using (b.Group("Bancada", PartRole.Furniture))
            {
                using (f.Piece(body))
                {
                    f.Box(V(0f, 0.05f, -0.03f), V(length - 0.04f, 0.1f, depth - 0.12f), Swatch.RootDark);
                    f.Faces(V(0f, 0.475f, -0.02f), V(length, 0.75f, depth - 0.04f), body, PoiBuild.faceAll & ~PoiBuild.faceTop & ~PoiBuild.faceBack);
                    int doors = Mathf.Max(1, Mathf.RoundToInt(length / 0.5f));
                    float space = length / doors;
                    for (int i = 0; i < doors; i++)
                    {
                        float x = -length * 0.5f + (i + 0.5f) * space;
                        float hinge = i % 2 == 0 ? 1f : -1f;
                        f.Panel(V(x, 0.36f, depth * 0.5f - 0.03f), V(space - 0.035f, 0.47f, 0.03f), 0.05f, 0.013f, body, field);
                        f.Panel(V(x, 0.72f, depth * 0.5f - 0.03f), V(space - 0.035f, 0.17f, 0.03f), 0.022f, 0.008f, body, body);
                        f.Handle(V(x + hinge * space * 0.32f, 0.5f, depth * 0.5f - 0.016f), 0.12f, true, 0.028f, 0.009f, Swatch.MetalLight);
                        f.Handle(V(x, 0.72f, depth * 0.5f - 0.016f), 0.14f, false, 0.028f, 0.009f, Swatch.MetalLight);
                    }
                    CounterTop(f, length, depth, height, slab, top);
                }
                if (length > 1.3f)
                {
                    using (b.Group("Torneira", PartRole.Decor, b.host)) Faucet(f, length * 0.18f, height, depth);
                }
                using (b.Role(PartRole.Decor))
                {
                    if (length > 1.6f && f.Fits(V(-length * 0.5f + 0.24f, height + 0.2f, -0.08f), 0.13f)) f.Pot(V(-length * 0.5f + 0.24f, height, -0.08f), 0.11f, 0.13f, PoiGoods.Choose(seed, 1, Swatch.ClothRed, Swatch.MetalLight, Swatch.ClothNavy, Swatch.PaintGreen));
                    if (length > 1.0f)
                    {
                        float x = length * 0.5f - 0.3f;
                        using (f.Piece(Swatch.WoodLight))
                        {
                            f.Block(V(x, height + 0.015f, 0.06f), PoiShapes.Yaw(4f), V(0.34f, 0.03f, 0.23f), 0.008f, Swatch.PlankLight);
                            f.Loaf(V(x - 0.03f, height + 0.03f, 0.05f), 8f, 0.2f, Swatch.WoodLight);
                        }
                        using (f.Fine()) f.Item("faca", V(x + 0.12f, height + 0.032f, 0.07f), -12f, 0.9f, PoiGoods.hideUnder);
                        if (f.Fits(V(x + 0.1f, height + 0.16f, -0.2f), 0.11f))
                        {
                            f.Jar(V(x + 0.15f, height, -0.2f), 0.042f, 0.15f, Swatch.Hay, Swatch.WoodDark);
                            f.Jar(V(x + 0.06f, height, -0.21f), 0.036f, 0.12f, Swatch.BarkDark, Swatch.WoodDark);
                        }
                    }
                }
                f.Solid(V(0f, height * 0.5f, 0f), V(length, height, depth));
                float lootLeft = -length * 0.5f + (length > 1.6f ? 0.44f : 0.08f);
                float lootRight = length > 1.3f ? length * 0.18f - 0.31f : length * 0.5f - 0.52f;
                f.LootTop(V((lootLeft + lootRight) * 0.5f, height, 0.02f), (lootRight - lootLeft) * 0.5f, 0.26f);
            }
        }

        static void CounterTop(ItemFrame f, float length, float depth, float height, float slab, Swatch top)
        {
            float y = height - slab * 0.5f;
            if (length <= 1.3f)
            {
                f.Board(V(0f, y, 0f), V(length + 0.02f, slab, depth + 0.02f), 0.012f, top);
                return;
            }
            const float basin = 0.52f;
            float sink = length * 0.18f;
            float left = sink - basin * 0.5f;
            float right = sink + basin * 0.5f;
            float start = -length * 0.5f - 0.01f;
            float end = length * 0.5f + 0.01f;
            f.Board(V((start + left) * 0.5f, y, 0f), V(left - start, slab, depth + 0.02f), 0.012f, top);
            f.Board(V((right + end) * 0.5f, y, 0f), V(end - right, slab, depth + 0.02f), 0.012f, top);
            f.Board(V(sink, y, -depth * 0.5f + 0.07f), V(basin, slab, 0.16f), 0.004f, top);
            f.Board(V(sink, y, depth * 0.5f - 0.03f), V(basin, slab, 0.08f), 0.012f, top);
            f.Loft(V(sink, 0f, 0.0f), Quaternion.identity, Swatch.MetalLight, Swatch.MetalPlateDark, PoiShapes.capHigh, stackalloc Hoop[]
            {
                new Hoop(height + 0.001f, 0.27f, 0.185f, 0.05f, Swatch.MetalPlate, Swatch.MetalPlate, 0f, 0.025f),
                new Hoop(height + 0.007f, 0.262f, 0.177f, 0.05f, Swatch.MetalPlate, Swatch.MetalPlate, 0f, 0.025f),
                new Hoop(height + 0.007f, 0.245f, 0.16f, 0.05f, Swatch.RockLight, Swatch.RockLight, 0f, 0.025f),
                new Hoop(height - 0.12f, 0.215f, 0.13f, 0.05f, Swatch.MetalLight, Swatch.MetalPlate, 0f, 0.025f),
                new Hoop(height - 0.14f, 0.17f, 0.09f, 0.04f, Swatch.MetalPlateDark, Swatch.MetalLight, 0f, 0.025f)
            });
            f.Drum(V(sink, height - 0.14f, 0.025f), 0.024f, 0.006f, 8, 0.002f, Swatch.MetalDark);
        }

        static void Faucet(ItemFrame f, float sink, float height, float depth)
        {
            using (f.Sub(V(sink, height, -0.235f)).Piece(Swatch.MetalPlate))
            {
                f.Drum(V(sink, height, -depth * 0.5f + 0.075f), 0.034f, 0.024f, 8, 0.006f, Swatch.MetalPlate);
                f.Pipe(0.014f, 6, Swatch.MetalPlate, true, stackalloc Vector3[] { V(sink, height + 0.01f, -0.235f), V(sink, height + 0.17f, -0.235f), V(sink, height + 0.215f, -0.205f), V(sink, height + 0.22f, -0.14f), V(sink, height + 0.19f, -0.095f), V(sink, height + 0.15f, -0.09f) });
                for (int side = -1; side <= 1; side += 2)
                {
                    f.Drum(V(sink + side * 0.09f, height, -0.235f), 0.018f, 0.035f, 6, 0.005f, Swatch.MetalPlate);
                    f.Box(V(sink + side * 0.09f, height + 0.045f, -0.235f), PoiShapes.Yaw(side * 25f), V(0.07f, 0.014f, 0.016f), Swatch.MetalPlate);
                }
            }
        }

        public static void Stove(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            const Swatch enamel = Swatch.PlasterWhite;
            using (b.Group("Fogao", PartRole.Furniture))
            {
                using (f.Piece(enamel))
                {
                    f.Box(V(0f, 0.04f, -0.02f), V(0.56f, 0.08f, 0.48f), Swatch.ClothBlack);
                    f.Block(V(0f, 0.47f, -0.01f), V(0.62f, 0.8f, 0.56f), 0.016f, enamel);
                    f.Block(V(0f, 0.885f, 0f), V(0.62f, 0.03f, 0.6f), 0.01f, Swatch.MetalLight);
                    f.Panel(V(0f, 0.43f, 0.28f), V(0.54f, 0.4f, 0.034f), 0.06f, 0.014f, enamel, Swatch.ClothBlack);
                    f.Card(V(-0.07f, 0.47f, 0.288f), PoiShapes.Roll(24f), 0.045f, 0.22f, Swatch.MetalDark);
                    f.Card(V(0.01f, 0.45f, 0.288f), PoiShapes.Roll(24f), 0.018f, 0.2f, Swatch.MetalDark);
                    f.Handle(V(0f, 0.665f, 0.29f), 0.46f, false, 0.045f, 0.014f, Swatch.MetalPlate);
                    f.Panel(V(0f, 0.14f, 0.28f), V(0.54f, 0.14f, 0.03f), 0.02f, 0.007f, enamel, enamel);
                    f.Box(V(0f, 0.18f, 0.3f), V(0.18f, 0.018f, 0.02f), Swatch.MetalPlate);
                    f.Block(V(0f, 0.785f, 0.272f), V(0.6f, 0.1f, 0.04f), 0.01f, Swatch.MetalPlate);
                    for (int i = 0; i < 5; i++)
                    {
                        float x = -0.22f + i * 0.11f;
                        f.Lathe(V(x, 0.785f, 0.29f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.028f, 0f, Swatch.MetalDark), new Spin(0.024f, 0.022f, Swatch.ClothBlack), new Spin(0f, 0.024f, Swatch.MetalDark) });
                        f.Box(V(x, 0.797f, 0.316f), V(0.006f, 0.02f, 0.006f), i == 2 ? Swatch.Red : Swatch.White);
                    }
                    for (int i = 0; i < 4; i++) Burner(f, V(i % 2 == 0 ? -0.15f : 0.15f, 0.9f, i < 2 ? -0.14f : 0.12f), i == 1 || i == 2 ? 0.085f : 0.07f);
                    f.Block(V(0f, 0.985f, -0.27f), V(0.62f, 0.17f, 0.05f), 0.014f, enamel);
                    f.Card(V(0f, 0.99f, -0.2405f), 0.16f, 0.075f, Swatch.ClothBlack);
                    f.Card(V(-0.02f, 0.99f, -0.2365f), 0.07f, 0.03f, Swatch.LeafLight);
                }
                using (b.Role(PartRole.Decor))
                {
                    using (f.Fine())
                    {
                        if (PoiGoods.Pick(seed, 1) < 0.6f) Kettle(f, V(-0.15f, 0.925f, -0.14f), PoiGoods.Choose(seed, 2, Swatch.ClothRed, Swatch.MetalLight, Swatch.ClothBlue));
                        else Pan(f, V(0.15f, 0.925f, 0.12f), 38f);
                    }
                }
                f.Solid(V(0f, 0.5f, 0f), V(0.62f, 1.0f, 0.6f));
            }
        }

        static void Burner(ItemFrame f, Vector3 foot, float radius)
        {
            f.Lathe(foot, 8, stackalloc Spin[] { new Spin(radius * 0.62f, 0f, Swatch.MetalDark), new Spin(radius * 0.56f, 0.012f, Swatch.MetalPlate), new Spin(radius * 0.34f, 0.013f, Swatch.ClothBlack), new Spin(radius * 0.3f, 0.02f, Swatch.ClothBlack), new Spin(0f, 0.02f, Swatch.MetalDark) });
            for (int k = 0; k < 4; k++)
            {
                Quaternion turn = PoiShapes.Yaw(k * 90f + 45f);
                f.Box(foot + turn * V(0f, 0.014f, radius * 0.72f), turn, V(0.012f, 0.022f, radius * 0.75f), Swatch.ClothBlack);
            }
        }

        static void Kettle(ItemFrame f, Vector3 foot, Swatch enamel)
        {
            using (f.Sub(foot).Piece(enamel))
            {
                f.Lathe(foot, 9, stackalloc Spin[] { new Spin(0.07f, 0f, PoiTones.Dark(enamel)), new Spin(0.085f, 0.03f, PoiTones.Dark(enamel)), new Spin(0.074f, 0.085f, enamel), new Spin(0.04f, 0.12f, PoiTones.Light(enamel)), new Spin(0.034f, 0.12f, Swatch.ClothBlack), new Spin(0.018f, 0.135f, Swatch.ClothBlack), new Spin(0.02f, 0.155f, Swatch.ClothBlack), new Spin(0f, 0.158f, Swatch.ClothBlack) });
                f.Leg(foot + V(0.065f, 0.045f, 0f), foot + V(0.135f, 0.115f, 0f), 0.034f, 0.018f, enamel);
                f.Pipe(0.009f, 5, Swatch.ClothBlack, false, stackalloc Vector3[] { foot + V(-0.064f, 0.095f, 0f), foot + V(-0.05f, 0.18f, 0f), foot + V(0.03f, 0.19f, 0f), foot + V(0.05f, 0.105f, 0f) });
            }
        }

        static void Pan(ItemFrame f, Vector3 foot, float yaw)
        {
            Quaternion turn = PoiShapes.Yaw(yaw);
            using (f.Sub(foot).Piece(Swatch.ClothBlack))
            {
                f.Lathe(foot, 10, stackalloc Spin[] { new Spin(0.08f, 0f, Swatch.ClothBlack), new Spin(0.105f, 0.035f, Swatch.ClothBlack), new Spin(0.098f, 0.036f, Swatch.MetalDark), new Spin(0.076f, 0.01f, Swatch.ClothBlack), new Spin(0f, 0.01f, Swatch.Rubber) });
                f.Box(foot + turn * V(0f, 0.03f, 0.18f), turn, V(0.022f, 0.012f, 0.16f), Swatch.WoodDark);
                f.Ball(foot + V(0.012f, 0.012f, 0f), V(0.046f, 0.006f, 0.04f), 0, Swatch.White);
                f.Ball(foot + V(0.016f, 0.018f, 0.004f), V(0.018f, 0.01f, 0.018f), 0, Swatch.ClothYellow);
            }
        }

        public static void WoodStove(PoiBuild b, Vector3 position, float yaw, float pipeTop, int attachTo)
        {
            var f = new ItemFrame(b, position, yaw);
            const Swatch iron = Swatch.ClothBlack;
            using (b.Group("Fogareiro", PartRole.Furniture))
            {
                using (f.Piece(iron))
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        for (int sz = -1; sz <= 1; sz += 2)
                        {
                            f.Leg(V(sx * 0.3f, 0f, sz * 0.235f), V(sx * 0.25f, 0.2f, sz * 0.19f), 0.05f, 0.09f, iron);
                            f.Block(V(sx * 0.305f, 0.018f, sz * 0.24f), V(0.08f, 0.035f, 0.08f), 0.01f, Swatch.MetalDark);
                        }
                    }
                    f.Loft(V(0f, 0.17f, 0f), Quaternion.identity, iron, iron, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.29f, 0.22f, 0.02f, iron), new Hoop(0.05f, 0.33f, 0.26f, 0.04f, iron), new Hoop(0.54f, 0.33f, 0.26f, 0.04f, iron, Swatch.MetalDark), new Hoop(0.58f, 0.3f, 0.23f, 0.03f, Swatch.MetalDark) });
                    f.Block(V(0f, 0.8f, 0f), V(0.72f, 0.07f, 0.58f), 0.02f, Swatch.MetalDark);
                    for (int k = 0; k < 2; k++) f.Lathe(V(k == 0 ? -0.18f : 0.18f, 0.835f, 0.1f), 10, stackalloc Spin[] { new Spin(0.105f, 0f, iron), new Spin(0.1f, 0.01f, Swatch.MetalPlateDark), new Spin(0.05f, 0.01f, Swatch.MetalDark), new Spin(0.048f, 0.005f, iron), new Spin(0f, 0.005f, Swatch.MetalDark) });
                    f.Panel(V(0f, 0.45f, 0.268f), V(0.42f, 0.34f, 0.034f), 0.05f, 0.012f, Swatch.MetalDark, iron);
                    for (int k = 0; k < 3; k++) f.Box(V(-0.09f + k * 0.09f, 0.45f, 0.298f), V(0.014f, 0.24f, 0.016f), Swatch.MetalDark);
                    f.Box(V(0f, 0.45f, 0.301f), V(0.32f, 0.014f, 0.016f), Swatch.MetalPlateDark);
                    f.Lathe(V(0.185f, 0.45f, 0.284f), PoiShapes.toFront, 6, stackalloc Spin[] { new Spin(0.01f, 0f, Swatch.Brass), new Spin(0.02f, 0.02f, Swatch.Brass), new Spin(0.012f, 0.036f, Swatch.Gold), new Spin(0f, 0.036f, Swatch.Gold) });
                    f.Block(V(0f, 0.225f, 0.29f), V(0.46f, 0.03f, 0.1f), 0.01f, Swatch.MetalDark);
                    f.Panel(V(0f, 0.7f, 0.264f), V(0.42f, 0.07f, 0.02f), 0.012f, 0.006f, Swatch.MetalDark, iron);
                }
                f.Glow(V(0f, 0.45f, 0.282f), V(0.3f, 0.22f, 0.008f), Swatch.Ember);
                using (b.Role(PartRole.Decor)) Kettle(f, V(0.18f, 0.846f, 0.1f), Swatch.ClothRed);
                f.Solid(V(0f, 0.42f, 0f), V(0.72f, 0.84f, 0.58f));
            }
            using (b.Group("Cano", PartRole.Structure, attachTo))
            {
                float rise = pipeTop - position.y;
                f.Lathe(V(0f, 0.835f, -0.1f), 8, stackalloc Spin[]
                {
                    new Spin(0.115f, 0f, Swatch.MetalDark),
                    new Spin(0.105f, 0.03f, Swatch.MetalPlateDark),
                    new Spin(0.08f, 0.05f, Swatch.MetalDark),
                    new Spin(0.08f, 0.55f, Swatch.MetalDark),
                    new Spin(0.09f, 0.55f, Swatch.MetalPlateDark),
                    new Spin(0.09f, 0.6f, Swatch.MetalPlateDark),
                    new Spin(0.08f, 0.6f, Swatch.MetalPlateDark),
                    new Spin(0.08f, rise - 0.835f, Swatch.MetalDark)
                });
                f.Lathe(V(0f, rise - 0.02f, -0.1f), 8, stackalloc Spin[] { new Spin(0f, 0f, Swatch.ClothBlack), new Spin(0.17f, 0f, Swatch.ClothBlack), new Spin(0.06f, 0.13f, Swatch.MetalPlateDark), new Spin(0f, 0.15f, Swatch.MetalPlateDark) });
            }
        }

        public static void Fridge(PoiBuild b, Vector3 position, float yaw)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch paint = PoiGoods.Choose(seed, 1, Swatch.PlasterWhite, Swatch.PlasterWhite, Swatch.PlasterSky, Swatch.PlasterMint, Swatch.PlasterCream);
            Swatch light = PoiTones.Light(paint);
            Swatch dark = PoiTones.Dark(paint);
            using (b.Group("Geladeira", PartRole.Furniture))
            {
                using (f.Piece(paint))
                {
                    f.Box(V(0f, 0.04f, -0.03f), V(0.62f, 0.08f, 0.54f), Swatch.ClothBlack);
                    f.Loft(V(0f, 0.07f, -0.035f), Quaternion.identity, dark, paint, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.33f, 0.28f, 0.03f, paint), new Hoop(0.03f, 0.345f, 0.29f, 0.05f, dark), new Hoop(1.66f, 0.345f, 0.29f, 0.05f, paint, light), new Hoop(1.73f, 0.315f, 0.265f, 0.05f, light), new Hoop(1.755f, 0.25f, 0.21f, 0.04f, light) });
                    FridgeDoor(f, 1.26f, 0.5f, paint, light, dark);
                    FridgeDoor(f, 0.12f, 1.1f, paint, light, dark);
                    f.Handle(V(-0.27f, 1.4f, 0.318f), 0.2f, true, 0.032f, 0.013f, Swatch.MetalPlate);
                    f.Handle(V(-0.27f, 1.02f, 0.318f), 0.26f, true, 0.032f, 0.013f, Swatch.MetalPlate);
                    f.Block(V(0.2f, 1.64f, 0.322f), V(0.13f, 0.03f, 0.016f), 0.005f, Swatch.MetalPlate);
                    int first = Mathf.FloorToInt(PoiGoods.Pick(seed, 9) * 5f);
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -0.1f + PoiGoods.Pick(seed, 10 + i) * 0.34f;
                        float y = 0.62f + i * 0.14f;
                        if (i < 2) f.Card(V(x, y - 0.04f, 0.33f), PoiShapes.Roll(PoiGoods.Pick(seed, 20 + i) * 16f - 8f), 0.1f, 0.12f, i == 0 ? Swatch.Paper : Swatch.PlasterCream);
                        f.Ball(V(x, y + 0.01f, 0.332f), V(0.018f, 0.018f, 0.01f), 0, Magnet((first + i) % 5));
                    }
                }
                f.Solid(V(0f, 0.92f, 0f), V(0.7f, 1.84f, 0.66f));
            }
        }

        static Swatch Magnet(int index) => index == 0 ? Swatch.ClothRed : index == 1 ? Swatch.ClothYellow : index == 2 ? Swatch.ClothBlue : index == 3 ? Swatch.ClothGreen : Swatch.ClothOrange;

        static void FridgeDoor(ItemFrame f, float low, float height, Swatch paint, Swatch light, Swatch dark)
        {
            f.Loft(V(0f, low + height * 0.5f, 0.255f), PoiShapes.toFront, dark, paint, PoiShapes.capBoth, stackalloc Hoop[]
            {
                new Hoop(0f, 0.33f, height * 0.5f - 0.006f, 0.02f, Swatch.ClothGray),
                new Hoop(0.012f, 0.342f, height * 0.5f, 0.05f, dark),
                new Hoop(0.045f, 0.342f, height * 0.5f, 0.05f, paint, light),
                new Hoop(0.07f, 0.312f, height * 0.5f - 0.03f, 0.05f, light, light)
            });
        }

        public static void Table(
            PoiBuild b,
            Vector3 position,
            float yaw,
            float width,
            float depth,
            Swatch wood,
            int chairs)
        {
            var f = new ItemFrame(b, position, yaw);
            int seed = PoiGoods.Seed(b, position);
            Swatch dark = PoiTones.Dark(wood);
            bool runner = PoiGoods.Pick(seed, 1) < 0.55f;
            using (b.Group("Mesa", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    int boards = Mathf.Max(3, Mathf.RoundToInt(depth / 0.2f));
                    float board = depth / boards;
                    for (int i = 0; i < boards; i++) f.Block(V(0f, 0.735f, -depth * 0.5f + (i + 0.5f) * board), V(width - 0.13f, 0.05f, board), 0.007f, (i & 1) == 0 ? wood : dark, PoiTones.Light(wood), dark);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Block(V(side * (width * 0.5f - 0.0325f), 0.735f, 0f), V(0.065f, 0.054f, depth), 0.01f, wood);
                        f.Box(V(0f, 0.65f, side * (depth * 0.5f - 0.09f)), V(width - 0.22f, 0.11f, 0.03f), dark);
                        f.Box(V(side * (width * 0.5f - 0.09f), 0.65f, 0f), V(0.03f, 0.11f, depth - 0.22f), dark);
                        for (int sz = -1; sz <= 1; sz += 2) TurnedLeg(f, V(side * (width * 0.5f - 0.09f), 0f, sz * (depth * 0.5f - 0.09f)), 0.71f, wood);
                    }
                    if (runner) Runner(f, 0.762f, depth, PoiGoods.Choose(seed, 2, Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen, Swatch.PlasterCream));
                }
                using (b.Role(PartRole.Decor))
                {
                    float lift = runner ? 0.768f : 0.761f;
                    if (b.Chance(0.6f))
                    {
                        Swatch bowl = b.Pick(Swatch.Clay, Swatch.PlasterWhite, Swatch.ClothBlue);
                        Bowl(f, V(0f, lift, 0f), bowl);
                        if (b.Chance(0.6f))
                        {
                            Swatch fruit = b.Pick(Swatch.Berry, Swatch.ClothOrange, Swatch.LeafLight);
                            b.Skip(1);
                            for (int i = 0; i < 4; i++)
                            {
                                float angle = i * 2.1f + 0.4f;
                                float reach = i == 3 ? 0f : 0.062f;
                                f.Fruit(V(Mathf.Cos(angle) * reach, lift + (i == 3 ? 0.115f : 0.068f), Mathf.Sin(angle) * reach), 0.044f, i == 1 ? PoiGoods.Choose(seed, 5, Swatch.ClothYellow, Swatch.Red, Swatch.LeafLight) : fruit, true);
                            }
                        }
                    }
                    else if (runner)
                    {
                        f.Lathe(V(0f, lift, 0f), 8, stackalloc Spin[] { new Spin(0.05f, 0f, Swatch.Brass), new Spin(0.044f, 0.012f, Swatch.Brass), new Spin(0.014f, 0.022f, Swatch.Brass), new Spin(0.012f, 0.08f, Swatch.Gold), new Spin(0.03f, 0.09f, Swatch.Gold), new Spin(0.018f, 0.09f, Swatch.White), new Spin(0.017f, 0.21f, Swatch.White), new Spin(0f, 0.215f, Swatch.White) });
                        f.Box(V(0f, lift + 0.222f, 0f), V(0.004f, 0.016f, 0.004f), Swatch.Black);
                    }
                }
                f.Solid(V(0f, 0.38f, 0f), V(width, 0.76f, depth));
                for (int side = -1; side <= 1; side += 2) f.LootTop(V(side * (width * 0.25f + 0.09f), 0.76f, 0f), width * 0.25f - 0.12f, depth * 0.5f - 0.08f);
            }
            for (int i = 0; i < chairs; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float x = chairs <= 2 ? 0f : (i < 2 ? -1f : 1f) * width * 0.24f;
                Chair(b, f.At(V(x, 0f, side * (depth * 0.5f + 0.24f))), yaw + (side < 0 ? 0f : 180f), wood);
            }
        }

        static void TurnedLeg(ItemFrame f, Vector3 foot, float height, Swatch wood)
        {
            Swatch dark = PoiTones.Dark(wood);
            f.Loft(foot, Quaternion.identity, dark, wood, PoiShapes.capNone, stackalloc Hoop[]
            {
                new Hoop(0f, 0.022f, 0.022f, 0.006f, dark),
                new Hoop(0.05f, 0.034f, 0.034f, 0.01f, dark),
                new Hoop(0.09f, 0.022f, 0.022f, 0.008f, dark),
                new Hoop(height * 0.42f, 0.034f, 0.034f, 0.012f, wood, PoiTones.Light(wood)),
                new Hoop(height * 0.66f, 0.026f, 0.026f, 0.008f, wood, PoiTones.Light(wood)),
                new Hoop(height * 0.7f, 0.04f, 0.04f, 0.004f, dark),
                new Hoop(height, 0.04f, 0.04f, 0.004f, wood, PoiTones.Light(wood))
            });
        }

        static void Runner(ItemFrame f, float y, float depth, Swatch cloth)
        {
            Swatch trim = cloth == Swatch.PlasterCream ? Swatch.ClothRed : Swatch.PlasterCream;
            f.Box(V(0f, y, 0f), V(0.34f, 0.008f, depth + 0.006f), cloth);
            for (int side = -1; side <= 1; side += 2)
            {
                f.Box(V(side * 0.135f, y + 0.001f, 0f), V(0.03f, 0.012f, depth + 0.008f), trim);
                f.Box(V(0f, y - 0.075f, side * (depth * 0.5f + 0.004f)), V(0.34f, 0.15f, 0.008f), cloth);
                f.Box(V(0f, y - 0.14f, side * (depth * 0.5f + 0.005f)), V(0.34f, 0.024f, 0.014f), trim);
            }
        }

        static void Bowl(ItemFrame f, Vector3 foot, Swatch china)
        {
            f.Lathe(foot, 10, stackalloc Spin[]
            {
                new Spin(0.06f, 0f, PoiTones.Dark(china)),
                new Spin(0.066f, 0.012f, PoiTones.Dark(china)),
                new Spin(0.13f, 0.05f, china),
                new Spin(0.155f, 0.092f, china),
                new Spin(0.143f, 0.094f, PoiTones.Light(china)),
                new Spin(0.115f, 0.05f, PoiTones.Dark(china)),
                new Spin(0f, 0.034f, PoiTones.Dark(china))
            });
        }

        public static void Chair(PoiBuild b, Vector3 position, float yaw, Swatch wood)
        {
            var f = new ItemFrame(b, position, yaw);
            Swatch dark = PoiTones.Dark(wood);
            int style = Mathf.Abs(Mathf.RoundToInt(b.World(position).y * 7f) + (int)wood) % 2;
            using (b.Group("Cadeira", PartRole.Furniture))
            {
                using (f.Piece(wood))
                {
                    f.Loft(V(0f, 0.43f, 0.005f), Quaternion.identity, dark, wood, PoiShapes.capBoth, stackalloc Hoop[] { new Hoop(0f, 0.18f, 0.17f, 0.02f, dark), new Hoop(0.014f, 0.208f, 0.195f, 0.04f, dark), new Hoop(0.034f, 0.21f, 0.197f, 0.04f, wood), new Hoop(0.045f, 0.19f, 0.178f, 0.04f, PoiTones.Light(wood)) });
                    for (int sx = -1; sx <= 1; sx += 2)
                    {
                        f.Leg(V(sx * 0.192f, 0f, 0.182f), V(sx * 0.165f, 0.435f, 0.15f), 0.03f, 0.044f, dark);
                        f.Leg(V(sx * 0.18f, 0f, -0.185f), V(sx * 0.17f, 0.45f, -0.165f), 0.032f, 0.042f, dark);
                        f.Leg(V(sx * 0.17f, 0.44f, -0.165f), V(sx * 0.182f, 0.94f, -0.186f), 0.042f, 0.03f, dark);
                        f.Leg(V(sx * 0.182f, 0.17f, 0.17f), V(sx * 0.175f, 0.17f, -0.175f), new Vector2(0.022f, 0.026f), new Vector2(0.022f, 0.026f), wood, PoiShapes.capNone);
                    }
                    f.Leg(V(-0.178f, 0.2f, 0f), V(0.178f, 0.2f, 0f), new Vector2(0.026f, 0.022f), new Vector2(0.026f, 0.022f), wood, PoiShapes.capNone);
                    f.Shape(V(0f, 0.9f, -0.183f), Quaternion.identity, 0.032f, 0.008f, wood, stackalloc Vector2[] { new Vector2(-0.205f, -0.04f), new Vector2(0.205f, -0.04f), new Vector2(0.2f, 0.03f), new Vector2(0.11f, 0.056f), new Vector2(-0.11f, 0.056f), new Vector2(-0.2f, 0.03f) });
                    if (style == 0)
                    {
                        for (int i = 0; i < 4; i++) f.Leg(V(-0.114f + i * 0.076f, 0.47f, -0.166f), V(-0.12f + i * 0.08f, 0.87f, -0.182f), new Vector2(0.02f, 0.02f), new Vector2(0.018f, 0.018f), wood, PoiShapes.capNone);
                    }
                    else
                    {
                        for (int i = 0; i < 2; i++) f.Block(V(0f, 0.6f + i * 0.13f, -0.172f - i * 0.005f), V(0.33f, 0.065f, 0.02f), 0.007f, wood);
                    }
                }
                f.Solid(V(0f, 0.48f, 0f), V(0.42f, 0.96f, 0.4f));
            }
        }
    }
}
