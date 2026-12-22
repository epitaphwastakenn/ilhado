using System;
using UnityEngine;

namespace Ilhado
{
    public static class CaveShapes
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static void Drip(ItemFrame f, ReadOnlySpan<Vector2> profile, float wander, Swatch swatch, int seed)
        {
            const int sides = 7;
            Swatch dark = PoiTones.Dark(swatch);
            Swatch light = PoiTones.Light(swatch);
            Vector3 At(Vector2 level, int k, int i)
            {
                float angle = i * Mathf.PI * 2f / sides + k * 0.16f;
                float rough = 0.88f + PoiGoods.Pick(seed, k * 9 + i) * 0.26f;
                float driftX = (PoiGoods.Pick(seed, 90 + k) - 0.5f) * wander;
                float driftZ = (PoiGoods.Pick(seed, 110 + k) - 0.5f) * wander;
                return V(Mathf.Cos(angle) * level.x * rough + driftX, level.y, Mathf.Sin(angle) * level.x * rough + driftZ);
            }
            for (int k = 0; k + 1 < profile.Length; k++)
            {
                Vector3 inside = f.At(V(0f, (profile[k].y + profile[k + 1].y) * 0.5f, 0f));
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    Vector3 a = At(profile[k], k, i);
                    Vector3 b = At(profile[k], k, j);
                    Vector3 c = At(profile[k + 1], k + 1, j);
                    Vector3 d = At(profile[k + 1], k + 1, i);
                    f.b.kit.QuadAround(f.At(a), f.At(b), f.At(c), f.At(d), inside, k == 0 ? dark : k + 2 >= profile.Length ? light : swatch);
                }
            }
        }

        public static void Spire(ItemFrame f, float height, float radius, Swatch swatch, int seed) => Drip(f, stackalloc Vector2[] { new Vector2(radius * 1.12f, -0.3f), new Vector2(radius * 0.96f, height * 0.08f), new Vector2(radius * 0.62f, height * 0.3f), new Vector2(radius * 0.46f, height * 0.5f), new Vector2(radius * 0.26f, height * 0.76f), new Vector2(radius * 0.05f, height) }, radius * 0.16f, swatch, seed);

        public static void Icicle(ItemFrame f, float length, float radius, Swatch swatch, int seed) => Drip(f, stackalloc Vector2[] { new Vector2(radius * 0.04f, 0f), new Vector2(radius * 0.22f, length * 0.2f), new Vector2(radius * 0.4f, length * 0.44f), new Vector2(radius * 0.62f, length * 0.66f), new Vector2(radius * 1.05f, length) }, radius * 0.12f, swatch, seed);

        public static void Vine(ItemFrame f, float length, int seed)
        {
            int joints = Mathf.Max(3, Mathf.CeilToInt(length / 0.28f));
            Vector3 previous = Vector3.zero;
            for (int i = 1; i <= joints; i++)
            {
                float down = length * i / joints;
                float sway = 0.05f * Mathf.Sin(down * 2.6f + PoiGoods.Pick(seed, 3) * 6f);
                Vector3 next = V(sway, -down, 0.04f * Mathf.Cos(down * 2.1f + PoiGoods.Pick(seed, 4) * 6f));
                f.Pipe(Mathf.Lerp(0.024f, 0.012f, i / (float)joints), 4, i % 3 == 0 ? Swatch.JungleLeafDark : Swatch.RootDark, false, stackalloc Vector3[] { previous, next });
                for (int k = 0; k < 2; k++)
                {
                    float roll = PoiGoods.Pick(seed, i * 5 + k);
                    float angle = roll * 360f + i * 137f + k * 170f;
                    float size = Mathf.Lerp(0.13f, 0.24f, PoiGoods.Pick(seed, i * 7 + k + 40)) * Mathf.Lerp(1f, 0.6f, i / (float)joints);
                    Leaf(f, Vector3.Lerp(previous, next, 0.3f + 0.4f * k), Quaternion.Euler(28f + roll * 34f, angle, 0f), size, roll < 0.4f ? Swatch.JungleLeafDark : roll < 0.8f ? Swatch.JungleLeafLight : Swatch.FernGreen);
                }
                previous = next;
            }
        }

        static void Leaf(ItemFrame f, Vector3 stem, Quaternion turn, float size, Swatch swatch)
        {
            Vector3 root = f.At(stem);
            Vector3 left = f.At(stem + turn * V(-size * 0.42f, 0.02f, size * 0.55f));
            Vector3 right = f.At(stem + turn * V(size * 0.42f, 0.02f, size * 0.55f));
            Vector3 tip = f.At(stem + turn * V(0f, -size * 0.12f, size * 1.25f));
            Vector3 rib = f.At(stem + turn * V(0f, -0.02f, size * 0.6f));
            f.b.kit.Triangle(root, left, rib, swatch);
            f.b.kit.Triangle(left, tip, rib, swatch);
            f.b.kit.Triangle(root, rib, right, swatch);
            f.b.kit.Triangle(rib, tip, right, swatch);
            Swatch under = PoiTones.Dark(swatch);
            f.b.kit.Triangle(root, rib, left, under);
            f.b.kit.Triangle(left, rib, tip, under);
            f.b.kit.Triangle(root, right, rib, under);
            f.b.kit.Triangle(rib, right, tip, under);
        }

        public static void Mushroom(
            ItemFrame solid,
            ItemFrame light,
            float height,
            float stem,
            float cap,
            Swatch glow,
            int seed)
        {
            solid.Lathe(Vector3.zero, 7, stackalloc Spin[]
            {
                new Spin(stem * 1.5f, -0.1f, Swatch.MushroomCream),
                new Spin(stem * 1.15f, height * 0.1f, Swatch.MushroomCream),
                new Spin(stem * 0.82f, height * 0.44f, Swatch.Paper),
                new Spin(stem * 0.8f, height * 0.7f, Swatch.Paper),
                new Spin(stem * 1.55f, height * 0.66f, Swatch.MushroomCream),
                new Spin(stem * 0.86f, height * 0.77f, Swatch.White),
                new Spin(stem * 0.95f, height * 0.93f, Swatch.Paper),
                new Spin(cap * 0.9f, height + cap * 0.02f, Swatch.AdobeDark)
            });
            Quaternion lean = Quaternion.Euler((PoiGoods.Pick(seed & 1023, 1) - 0.5f) * 14f, 0f, (PoiGoods.Pick(seed & 1023, 2) - 0.5f) * 14f);
            Vector3 crown = V(0f, height, 0f);
            Swatch bright = glow == Swatch.Goo ? Swatch.SlimeLight : Swatch.White;
            light.Lathe(crown, lean, 9, stackalloc Spin[] { new Spin(cap * 0.86f, -cap * 0.04f, PoiTones.Dark(glow)), new Spin(cap, cap * 0.05f, glow), new Spin(cap * 0.92f, cap * 0.2f, glow), new Spin(cap * 0.64f, cap * 0.38f, glow), new Spin(cap * 0.3f, cap * 0.46f, PoiTones.Light(glow)), new Spin(0f, cap * 0.48f, PoiTones.Light(glow)) });
            int spots = height > 0.4f ? 6 : 3;
            for (int i = 0; i < spots; i++)
            {
                float angle = i * 2.4f + PoiGoods.Pick(seed & 1023, 5) * 6f;
                float ring = i == 0 ? 0.12f : i % 2 == 0 ? 0.74f : 0.46f;
                float lift = ring < 0.2f ? 0.47f : ring < 0.6f ? 0.42f : 0.3f;
                float size = cap * (0.13f - i * 0.01f);
                light.Ball(crown + lean * (V(Mathf.Cos(angle) * ring, lift, Mathf.Sin(angle) * ring) * cap), V(size, size * 0.6f, size), 0, bright);
            }
        }

        public static void Backpack(ItemFrame f, Swatch quilt)
        {
            const Swatch cloth = Swatch.ClothKhaki;
            Swatch dark = PoiTones.Dark(cloth);
            f.Loft(Vector3.zero, Quaternion.identity, dark, cloth, PoiShapes.capHigh, stackalloc Hoop[] { new Hoop(0f, 0.15f, 0.1f, 0.04f, dark), new Hoop(0.06f, 0.18f, 0.125f, 0.05f, cloth, dark), new Hoop(0.32f, 0.175f, 0.12f, 0.05f, cloth, dark), new Hoop(0.42f, 0.14f, 0.1f, 0.045f, PoiTones.Light(cloth), cloth) });
            f.Block(V(0f, 0.37f, 0.03f), PoiShapes.Pitch(12f), V(0.34f, 0.1f, 0.27f), 0.03f, Swatch.Leather);
            f.Block(V(0f, 0.16f, 0.13f), V(0.23f, 0.17f, 0.07f), 0.02f, dark);
            for (int side = -1; side <= 1; side += 2)
            {
                f.Box(V(side * 0.07f, 0.25f, 0.165f), V(0.025f, 0.19f, 0.014f), Swatch.CharLeatherDark);
                f.Box(V(side * 0.07f, 0.2f, 0.174f), V(0.036f, 0.03f, 0.012f), Swatch.Brass);
                f.Pipe(0.016f, 4, Swatch.CharLeatherDark, false, stackalloc Vector3[] { V(side * 0.09f, 0.38f, -0.09f), V(side * 0.11f, 0.28f, -0.17f), V(side * 0.12f, 0.08f, -0.12f) });
            }
            f.Pipe(0.055f, 7, quilt, true, stackalloc Vector3[] { V(-0.2f, 0.48f, 0f), V(0.2f, 0.48f, 0f) });
            for (int side = -1; side <= 1; side += 2) f.Drum(V(side * 0.11f - 0.012f, 0.48f, 0f), PoiShapes.toRight, 0.059f, 0.024f, 7, 0f, Swatch.CharLeatherDark);
        }

        public static void MinerTools(ItemFrame f, Vector3 along)
        {
            f.Posed("picareta", along * 0.1f + V(0f, 0.52f, 0.5f), Quaternion.Euler(-16f, 12f, 0f), 1f, PoiGoods.hideNone);
            PoiProps.Lantern(f, along * 0.92f + V(0.05f, 0.62f, 0.1f));
            f.Posed("martelo", along * 0.32f + V(-0.04f, 1.24f, 0.12f), Quaternion.Euler(90f, 30f, 0f), 1f, PoiGoods.hideNone);
            f.Upright("corda", along * 0.62f + V(0f, 1.22f, -0.12f), 20f, 0.9f, PoiGoods.hideUnder);
            f.Sub(along * 1.5f + V(0f, 0f, 0.36f)).Lathe(Vector3.zero, 9, stackalloc Spin[] { new Spin(0.13f, 0f, Swatch.MetalDark), new Spin(0.19f, 0.26f, Swatch.MetalPlateDark), new Spin(0.205f, 0.28f, Swatch.MetalPlate), new Spin(0.18f, 0.28f, Swatch.MetalDark), new Spin(0.16f, 0.2f, Swatch.Soot), new Spin(0f, 0.24f, Swatch.Soot) });
            for (int i = 0; i < 6; i++) f.Lump(along * 1.5f + V(Mathf.Cos(i * 1.05f) * 0.08f, 0.26f + (i % 2) * 0.03f, 0.36f + Mathf.Sin(i * 1.05f) * 0.08f), Quaternion.Euler(i * 40f, i * 70f, 0f), V(0.07f, 0.055f, 0.06f), 0, 0.2f, i + 3, i % 3 == 0 ? Swatch.Rust : i % 3 == 1 ? Swatch.MetalLight : Swatch.MetalDark);
        }

        public static void Ore(ItemFrame f, bool metal, int seed)
        {
            f.Mottled(V(0f, 0.08f, 0f), Quaternion.Euler(0f, 0f, seed % 40), V(0.19f, 0.14f, 0.17f), 1, 0.16f, seed, metal ? Swatch.MetalDark : Swatch.Rust, metal ? Swatch.MetalPlateDark : Swatch.Clay, Swatch.Soot);
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 1.7f + seed % 6;
                f.Ball(V(Mathf.Cos(angle) * 0.13f, 0.12f + (i % 2) * 0.06f, Mathf.Sin(angle) * 0.12f), V(0.045f, 0.04f, 0.045f), 0, metal ? Swatch.MetalLight : Swatch.ClothOrange);
            }
        }

        public static void Prop(ItemFrame f, float height, float toward)
        {
            f.Stand(V(0f, -0.2f, 0f), V(0.3f, height + 0.2f, 0.3f), 0.04f, Swatch.WoodDark);
            f.Block(V(0f, 0.02f, 0f), V(0.46f, 0.2f, 0.46f), 0.04f, Swatch.StoneBlockDark);
            f.Leg(V(0f, height - 0.95f, toward * 0.12f), V(0f, height - 0.05f, toward * 0.84f), 0.15f, 0.15f, Swatch.WoodDark);
            f.Block(V(0f, height - 0.06f, 0f), V(0.37f, 0.12f, 0.42f), 0.03f, Swatch.WoodLight);
            for (int side = -1; side <= 1; side += 2)
            {
                f.Box(V(side * 0.158f, height - 0.2f, 0f), V(0.018f, 0.5f, 0.12f), Swatch.MetalDark);
                for (int k = 0; k < 2; k++) f.Bolt(V(side * 0.166f, height - 0.34f + k * 0.22f, 0f), PoiShapes.Yaw(side * 90f) * PoiShapes.toFront, 0.026f, 0.018f, Swatch.MetalLight);
            }
        }

        public static void Lintel(ItemFrame f, float width)
        {
            f.Block(V(0f, 0.14f, 0f), V(0.34f, 0.32f, width + 0.5f), 0.045f, Swatch.WoodLight);
            for (int side = -1; side <= 1; side += 2)
            {
                f.Block(V(0f, 0.14f, side * (width * 0.5f + 0.02f)), V(0.37f, 0.35f, 0.07f), 0.012f, Swatch.MetalDark);
                f.Block(V(side * 0.12f, 0.36f, 0f), V(0.2f, 0.1f, width * 0.94f), 0.02f, side > 0 ? Swatch.PlankDark : Swatch.WoodDark);
            }
        }

        public static void TorchPole(ItemFrame f, float height, int seed)
        {
            f.Timber(V(0f, -0.25f, 0f), V(0f, height - 0.02f, 0f), 0.072f, 0.055f, 7, Swatch.WoodDark, seed);
            for (int i = 0; i < 2; i++) f.Lathe(V(0f, height - 0.38f + i * 0.07f, 0f), 7, stackalloc Spin[] { new Spin(0.06f, 0f, Swatch.Leather), new Spin(0.075f, 0.012f, Swatch.Rope), new Spin(0.075f, 0.045f, Swatch.Rope), new Spin(0.06f, 0.056f, Swatch.Leather) });
            f.Lathe(V(0f, height - 0.09f, 0f), 8, stackalloc Spin[] { new Spin(0.06f, 0f, Swatch.MetalDark), new Spin(0.09f, 0.05f, Swatch.MetalPlateDark), new Spin(0.12f, 0.13f, Swatch.MetalDark), new Spin(0.13f, 0.17f, Swatch.MetalPlate), new Spin(0.105f, 0.17f, Swatch.MetalDark), new Spin(0.09f, 0.1f, Swatch.Soot), new Spin(0f, 0.12f, Swatch.Soot) });
            for (int i = 0; i < 4; i++) f.Pipe(0.01f, 4, Swatch.MetalPlateDark, true, stackalloc Vector3[] { PoiShapes.Yaw(i * 90f + 30f) * V(0f, height - 0.02f, 0.1f), PoiShapes.Yaw(i * 90f + 30f) * V(0f, height + 0.12f, 0.155f), PoiShapes.Yaw(i * 90f + 30f) * V(0f, height + 0.24f, 0.15f) });
        }
    }
}
