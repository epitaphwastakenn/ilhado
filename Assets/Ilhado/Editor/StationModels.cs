using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class StationModels
    {
        static readonly Swatch[] planks = { Swatch.PlankLight, Swatch.WoodLight };

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static void Taper(MeshKit kit, Vector3 foot, Vector2 bottom, Vector2 top, float height, Swatch swatch)
        {
            Vector3 head = foot + Vector3.up * height;
            Vector3 middle = foot + Vector3.up * (height * 0.5f);
            var low = new[] { foot + V(-bottom.x, 0f, -bottom.y) * 0.5f, foot + V(bottom.x, 0f, -bottom.y) * 0.5f, foot + V(bottom.x, 0f, bottom.y) * 0.5f, foot + V(-bottom.x, 0f, bottom.y) * 0.5f };
            var high = new[] { head + V(-top.x, 0f, -top.y) * 0.5f, head + V(top.x, 0f, -top.y) * 0.5f, head + V(top.x, 0f, top.y) * 0.5f, head + V(-top.x, 0f, top.y) * 0.5f };
            kit.QuadAround(low[0], low[1], low[2], low[3], middle, swatch);
            kit.QuadAround(high[0], high[1], high[2], high[3], middle, swatch);
            for (int i = 0; i < 4; i++) kit.QuadAround(low[i], low[(i + 1) % 4], high[(i + 1) % 4], high[i], middle, swatch);
        }

        static void Tube(
            MeshKit kit,
            Vector3 from,
            Vector3 to,
            float startRadius,
            float endRadius,
            int sides,
            Swatch swatch)
        {
            Matrix4x4 frame = kit.matrix;
            Vector3 delta = to - from;
            kit.matrix = frame * Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, delta.normalized), Vector3.one);
            kit.Prism(Vector3.zero, startRadius, endRadius, delta.magnitude, sides, swatch);
            kit.matrix = frame;
        }

        static void Ring(MeshKit kit, Vector3 center, float radius, float thickness, int sides, Swatch swatch)
        {
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                float b = (i + 1) * Mathf.PI * 2f / sides;
                Tube(kit, center + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * radius, center + V(Mathf.Cos(b), Mathf.Sin(b), 0f) * radius, thickness, thickness, 5, swatch);
            }
        }

        static void Within(MeshKit kit, Vector3 position, Vector3 euler, float scale, System.Action draw)
        {
            Matrix4x4 frame = kit.matrix;
            kit.matrix = frame * Matrix4x4.TRS(position, Quaternion.Euler(euler), Vector3.one * scale);
            draw();
            kit.matrix = frame;
        }

        static void HandHammer(MeshKit kit)
        {
            Tube(kit, V(0f, -0.2f, 0f), V(0f, 0.12f, 0f), 0.017f, 0.014f, 6, Swatch.WoodLight);
            kit.Box(V(0f, 0.13f, 0f), V(0.09f, 0.055f, 0.05f), Swatch.MetalDark);
            kit.Box(V(0.065f, 0.13f, 0f), V(0.04f, 0.064f, 0.06f), Swatch.MetalLight);
            Taper(kit, V(-0.045f, 0.105f, 0f), new Vector2(0.03f, 0.05f), new Vector2(0.012f, 0.012f), 0.05f, Swatch.MetalLight);
            kit.Box(V(-0.07f, 0.142f, 0f), V(0.05f, 0.028f, 0.034f), Swatch.MetalLight);
        }

        static void Sledge(MeshKit kit)
        {
            Tube(kit, V(0f, 0f, 0f), V(0f, 0f, 0.36f), 0.02f, 0.017f, 6, Swatch.WoodLight);
            kit.Box(V(0f, 0.002f, 0.36f), V(0.17f, 0.07f, 0.075f), Swatch.MetalDark);
            kit.Box(V(0.092f, 0.002f, 0.36f), V(0.018f, 0.058f, 0.062f), Swatch.MetalLight);
            kit.Box(V(-0.092f, 0.002f, 0.36f), V(0.018f, 0.058f, 0.062f), Swatch.MetalLight);
        }

        static void HandSaw(MeshKit kit)
        {
            Vector3 interior = V(0f, 0f, 0f);
            Vector3 a = V(-0.27f, 0.02f, 0.005f), b = V(-0.27f, 0.055f, 0.005f), c = V(0.15f, 0.07f, 0.005f), d = V(0.15f, -0.06f, 0.005f);
            Vector3 back = V(0f, 0f, -0.01f);
            kit.QuadAround(a, b, c, d, interior, Swatch.MetalLight);
            kit.QuadAround(a + back, b + back, c + back, d + back, interior, Swatch.MetalLight);
            kit.QuadAround(a, b, b + back, a + back, interior, Swatch.MetalLight);
            kit.QuadAround(b, c, c + back, b + back, interior, Swatch.MetalLight);
            kit.QuadAround(a, d, d + back, a + back, interior, Swatch.MetalDark);
            kit.Box(V(0.18f, 0f, 0f), Quaternion.Euler(0f, 0f, 12f), V(0.085f, 0.15f, 0.03f), Swatch.WoodDark);
            kit.Box(V(0.185f, 0f, 0f), Quaternion.Euler(0f, 0f, 12f), V(0.036f, 0.075f, 0.034f), Swatch.PlankDark);
        }

        static void Wrench(MeshKit kit)
        {
            kit.Box(V(0f, 0f, 0f), V(0.03f, 0.24f, 0.014f), Swatch.MetalLight);
            for (int end = -1; end <= 1; end += 2)
            {
                kit.Box(V(0f, end * 0.125f, 0f), V(0.066f, 0.03f, 0.02f), Swatch.MetalLight);
                for (int side = -1; side <= 1; side += 2) kit.Box(V(side * 0.024f, end * 0.155f, 0f), V(0.02f, 0.034f, 0.02f), Swatch.MetalLight);
            }
        }

        public static void Workbench(MeshKit kit)
        {
            var random = new System.Random(3301);
            float Jitter(float amount) => ((float)random.NextDouble() * 2f - 1f) * amount;
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -0.83f : 0.83f;
                float z = i < 2 ? -0.3f : 0.3f;
                kit.Box(V(x, 0.42f, z), V(0.12f, 0.84f, 0.12f), Swatch.WoodDark);
                kit.Box(V(x, 0.03f, z), V(0.15f, 0.06f, 0.15f), Swatch.BarkDark);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(V(0f, 0.755f, side * 0.31f), V(1.54f, 0.13f, 0.05f), Swatch.PlankDark);
                kit.Box(V(side * 0.83f, 0.76f, 0f), V(0.05f, 0.12f, 0.48f), Swatch.PlankDark);
                kit.Box(V(side * 0.83f, 0.2f, 0f), V(0.06f, 0.08f, 0.48f), Swatch.WoodDark);
                Tube(kit, V(side * 0.77f, 0.42f, -0.31f), V(side * 0.5f, 0.7f, -0.31f), 0.028f, 0.028f, 4, Swatch.WoodDark);
            }
            for (int i = 0; i < 4; i++) kit.Box(V(Jitter(0.02f), 0.255f, -0.225f + i * 0.15f), V(1.72f, 0.03f, 0.135f), planks[(i + 1) % 2]);
            for (int i = 0; i < 4; i++)
            {
                float z = -0.315f + i * 0.21f;
                kit.Box(V(Jitter(0.018f), 0.88f + i % 2 * 0.004f, z), V(1.94f, 0.075f, 0.2f), planks[i % 2]);
                for (int side = -1; side <= 1; side += 2) kit.Prism(V(side * 0.86f, 0.915f + i % 2 * 0.004f, z), 0.018f, 0.014f, 0.01f, 6, Swatch.MetalDark);
            }
            for (int side = -1; side <= 1; side += 2) kit.Box(V(side * 0.86f, 1.25f, -0.422f), V(0.08f, 0.82f, 0.06f), Swatch.WoodDark);
            for (int i = 0; i < 3; i++) kit.Box(V(Jitter(0.015f), 1.06f + i * 0.205f, -0.385f), V(1.7f, 0.19f, 0.03f), i == 1 ? Swatch.WoodLight : Swatch.PlankLight);
            kit.Box(V(0f, 1.645f, -0.36f), V(1.9f, 0.045f, 0.17f), Swatch.PlankDark);
            BoardTools(kit);
            ShelfGoods(kit);
            BenchVise(kit);
            BenchTop(kit);
        }

        static void BoardTools(MeshKit kit)
        {
            for (int i = 0; i < 5; i++) kit.Box(V(-0.66f + i * 0.33f, 1.52f, -0.35f), V(0.016f, 0.016f, 0.05f), Swatch.MetalDark);
            Within(kit, V(-0.66f, 1.37f, -0.345f), V(0f, 0f, 0f), 1f, () => HandHammer(kit));
            Within(kit, V(-0.16f, 1.4f, -0.35f), V(0f, 0f, -4f), 1.05f, () => HandSaw(kit));
            Within(kit, V(0.33f, 1.36f, -0.35f), V(0f, 0f, 3f), 1f, () => Wrench(kit));
            Ring(kit, V(0.66f, 1.36f, -0.345f), 0.1f, 0.022f, 10, Swatch.ClothKhaki);
            Ring(kit, V(0.665f, 1.345f, -0.325f), 0.088f, 0.02f, 11, Swatch.Sandstone);
            kit.Box(V(0.66f, 1.45f, -0.33f), V(0.05f, 0.05f, 0.06f), Swatch.Leather);
            kit.Prism(V(-0.72f, 1.6675f, -0.36f), 0.05f, 0.05f, 0.12f, 8, Swatch.Rust);
            kit.Prism(V(-0.72f, 1.7875f, -0.36f), 0.054f, 0.054f, 0.014f, 8, Swatch.MetalLight);
            kit.Prism(V(-0.58f, 1.6675f, -0.35f), 0.042f, 0.042f, 0.1f, 8, Swatch.ClothGreen);
            kit.Prism(V(-0.58f, 1.7675f, -0.35f), 0.03f, 0.03f, 0.02f, 8, Swatch.WoodLight);
            kit.Box(V(0.52f, 1.712f, -0.36f), V(0.3f, 0.09f, 0.12f), Swatch.WoodLight);
            kit.Box(V(0.52f, 1.712f, -0.297f), V(0.1f, 0.04f, 0.008f), Swatch.Paper);
        }

        static void ShelfGoods(MeshKit kit)
        {
            for (int i = 0; i < 5; i++)
            {
                float z = i < 3 ? -0.16f + i * 0.15f : -0.085f + (i - 3) * 0.15f;
                float y = i < 3 ? 0.342f : 0.465f;
                float x = -0.38f + (i % 2) * 0.05f;
                Tube(kit, V(x - 0.34f, y, z), V(x + 0.34f, y, z), 0.07f, 0.07f, 7, i % 2 == 0 ? Swatch.BarkLight : Swatch.BarkDark);
                Tube(kit, V(x + 0.338f, y, z), V(x + 0.344f, y, z), 0.058f, 0.058f, 7, Swatch.LogEnd);
                Tube(kit, V(x - 0.338f, y, z), V(x - 0.344f, y, z), 0.058f, 0.058f, 7, Swatch.LogEnd);
            }
            kit.Box(V(0.46f, 0.36f, 0.06f), V(0.42f, 0.18f, 0.24f), Swatch.Red);
            kit.Box(V(0.46f, 0.465f, 0.06f), V(0.44f, 0.04f, 0.26f), Swatch.ClothRed);
            kit.Box(V(0.46f, 0.44f, 0.194f), V(0.07f, 0.05f, 0.014f), Swatch.MetalLight);
            for (int side = -1; side <= 1; side += 2) kit.Box(V(0.46f + side * 0.09f, 0.505f, 0.06f), V(0.018f, 0.05f, 0.02f), Swatch.MetalDark);
            kit.Box(V(0.46f, 0.535f, 0.06f), V(0.2f, 0.02f, 0.026f), Swatch.MetalDark);
        }

        static void BenchVise(MeshKit kit)
        {
            Within(kit, V(0.64f, 0.92f, 0.27f), Vector3.zero, 1.15f, () =>
            {
                kit.Prism(V(0f, 0f, 0f), 0.085f, 0.07f, 0.03f, 8, Swatch.MetalDark);
                kit.Box(V(0f, 0.055f, 0f), V(0.1f, 0.06f, 0.16f), Swatch.ClothBlue);
                kit.Box(V(0f, 0.115f, 0.035f), V(0.17f, 0.07f, 0.045f), Swatch.ClothBlue);
                kit.Box(V(0f, 0.115f, 0.13f), V(0.17f, 0.07f, 0.045f), Swatch.ClothBlue);
                kit.Box(V(0f, 0.135f, 0.062f), V(0.15f, 0.045f, 0.012f), Swatch.MetalLight);
                kit.Box(V(0f, 0.135f, 0.103f), V(0.15f, 0.045f, 0.012f), Swatch.MetalLight);
                Tube(kit, V(0f, 0.085f, 0.05f), V(0f, 0.085f, 0.21f), 0.018f, 0.018f, 6, Swatch.MetalLight);
                Tube(kit, V(-0.08f, 0.085f, 0.2f), V(0.08f, 0.085f, 0.2f), 0.009f, 0.009f, 5, Swatch.MetalDark);
                for (int side = -1; side <= 1; side += 2) kit.Box(V(side * 0.08f, 0.085f, 0.2f), V(0.02f, 0.026f, 0.026f), Swatch.MetalDark);
                kit.Box(V(-0.02f, 0.19f, 0.082f), Quaternion.Euler(0f, 0f, 6f), V(0.09f, 0.2f, 0.026f), Swatch.WoodLight);
            });
        }

        static void BenchTop(MeshKit kit)
        {
            kit.Box(V(-0.4f, 0.946f, 0.08f), Quaternion.Euler(0f, 14f, 0f), V(0.86f, 0.045f, 0.17f), Swatch.PlankLight);
            kit.Box(V(-0.2f, 0.95f, 0.03f), Quaternion.Euler(0f, 14f, 0f), V(0.012f, 0.042f, 0.176f), Swatch.WoodDark);
            Within(kit, V(-0.56f, 0.97f, 0.12f), V(0f, 14f, 0f), 1f, () =>
            {
                kit.Box(V(0f, 0.035f, 0f), V(0.26f, 0.06f, 0.075f), Swatch.WoodDark);
                kit.Box(V(0.02f, 0.07f, 0f), Quaternion.Euler(0f, 0f, -38f), V(0.018f, 0.11f, 0.055f), Swatch.MetalLight);
                kit.Prism(V(0.095f, 0.062f, 0f), 0.014f, 0.024f, 0.045f, 6, Swatch.WoodLight);
                kit.Box(V(-0.085f, 0.085f, 0f), Quaternion.Euler(0f, 0f, 18f), V(0.028f, 0.075f, 0.03f), Swatch.WoodLight);
            });
            kit.Box(V(0.17f, 0.926f, 0.14f), Quaternion.Euler(0f, -9f, 0f), V(0.36f, 0.01f, 0.27f), Swatch.ClothBlue);
            kit.Box(V(0.15f, 0.932f, 0.18f), Quaternion.Euler(0f, -9f, 0f), V(0.22f, 0.006f, 0.012f), Swatch.Paper);
            kit.Box(V(0.19f, 0.932f, 0.1f), Quaternion.Euler(0f, -9f, 0f), V(0.24f, 0.006f, 0.012f), Swatch.Paper);
            kit.Box(V(0.09f, 0.932f, 0.14f), Quaternion.Euler(0f, -9f, 0f), V(0.012f, 0.006f, 0.09f), Swatch.Paper);
            kit.Box(V(0.27f, 0.932f, 0.14f), Quaternion.Euler(0f, -9f, 0f), V(0.012f, 0.006f, 0.09f), Swatch.Paper);
            kit.Prism(V(0.36f, 0.92f, -0.2f), 0.06f, 0.066f, 0.085f, 9, Swatch.MetalPlateDark);
            kit.Prism(V(0.36f, 1.004f, -0.2f), 0.056f, 0.05f, 0.01f, 9, Swatch.Rust);
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 1.05f;
                Vector3 foot = V(0.36f + Mathf.Cos(angle) * 0.03f, 1.006f, -0.2f + Mathf.Sin(angle) * 0.03f);
                Tube(kit, foot, foot + V(Mathf.Cos(angle) * 0.02f, 0.05f, Mathf.Sin(angle) * 0.02f), 0.005f, 0.005f, 4, Swatch.MetalLight);
            }
            for (int i = 0; i < 7; i++)
            {
                float angle = i * 2.4f;
                kit.Box(V(-0.12f + Mathf.Cos(angle) * 0.07f * (1f + i * 0.12f), 0.93f, 0.27f + Mathf.Sin(angle) * 0.03f), Quaternion.Euler(20f, i * 51f, 12f), V(0.045f, 0.008f, 0.02f), Swatch.WoodLight);
            }
        }

        public static void WeaponBench(MeshKit kit)
        {
            for (int i = 0; i < 4; i++) kit.Box(V(i % 2 == 0 ? -0.94f : 0.94f, 0.44f, i < 2 ? -0.34f : 0.34f), V(0.07f, 0.88f, 0.07f), Swatch.MetalDark);
            kit.Box(V(0f, 0.905f, 0f), V(2f, 0.055f, 0.82f), Swatch.MetalPlateDark);
            kit.Box(V(0f, 0.895f, 0.413f), V(2.02f, 0.085f, 0.024f), Swatch.MetalDark);
            for (int side = -1; side <= 1; side += 2) kit.Box(V(side * 1.004f, 0.895f, 0f), V(0.024f, 0.085f, 0.8f), Swatch.MetalDark);
            kit.Box(V(-0.1f, 0.94f, 0.08f), V(1.06f, 0.016f, 0.5f), Swatch.ClothOlive);
            kit.Box(V(0.27f, 0.2f, 0f), V(1.28f, 0.035f, 0.7f), Swatch.MetalPlateDark);
            Drawers(kit);
            ToolPanel(kit);
            AmmoStorage(kit);
            Press(kit);
            MatParts(kit);
            BenchLamp(kit);
        }

        static void Drawers(MeshKit kit)
        {
            kit.Box(V(-0.63f, 0.49f, 0f), V(0.54f, 0.77f, 0.66f), Swatch.ClothOlive);
            for (int i = 0; i < 4; i++)
            {
                float height = i == 0 ? 0.22f : 0.145f;
                float y = i == 0 ? 0.235f : 0.275f + i * 0.165f;
                kit.Box(V(-0.63f, y, 0.336f), V(0.48f, height, 0.022f), Swatch.ClothGreen);
                kit.Box(V(-0.63f, y + 0.015f, 0.362f), V(0.18f, 0.022f, 0.03f), Swatch.MetalLight);
                kit.Box(V(-0.81f, y + 0.015f, 0.35f), V(0.06f, 0.05f, 0.008f), Swatch.Paper);
            }
        }

        static void ToolPanel(MeshKit kit)
        {
            for (int side = -1; side <= 1; side += 2) kit.Box(V(side * 0.95f, 1.3f, -0.39f), V(0.06f, 0.78f, 0.05f), Swatch.MetalDark);
            kit.Box(V(0f, 1.33f, -0.39f), V(1.86f, 0.62f, 0.024f), Swatch.MetalPlate);
            kit.Box(V(0f, 1.67f, -0.385f), V(1.96f, 0.05f, 0.06f), Swatch.MetalDark);
            kit.Box(V(0f, 1.005f, -0.385f), V(1.84f, 0.04f, 0.04f), Swatch.MetalDark);
            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 12; column++) kit.Box(V(-0.825f + column * 0.15f, 1.1f + row * 0.15f, -0.377f), V(0.018f, 0.018f, 0.006f), Swatch.MetalDark);
            }
            Within(kit, V(-0.3f, 1.43f, -0.33f), V(0f, 0f, 0f), 1f, () => WallRifle(kit));
            Within(kit, V(-0.62f, 1.16f, -0.335f), V(0f, 0f, 0f), 1f, () => WallPistol(kit));
            Within(kit, V(-0.12f, 1.17f, -0.345f), V(0f, 0f, 78f), 0.95f, () => Wrench(kit));
            Tube(kit, V(0.06f, 1.13f, -0.345f), V(0.06f, 1.22f, -0.345f), 0.018f, 0.016f, 6, Swatch.Red);
            Tube(kit, V(0.06f, 1.22f, -0.345f), V(0.06f, 1.3f, -0.345f), 0.006f, 0.006f, 5, Swatch.MetalLight);
            Tube(kit, V(0.14f, 1.13f, -0.345f), V(0.14f, 1.21f, -0.345f), 0.018f, 0.016f, 6, Swatch.MechaYellow);
            Tube(kit, V(0.14f, 1.21f, -0.345f), V(0.14f, 1.31f, -0.345f), 0.006f, 0.006f, 5, Swatch.MetalLight);
            kit.Box(V(0.72f, 1.42f, -0.368f), V(0.26f, 0.32f, 0.01f), Swatch.Paper);
            Target(kit, V(0.72f, 1.43f, -0.36f));
        }

        static void Target(MeshKit kit, Vector3 center)
        {
            Tube(kit, center, center + V(0f, 0f, 0.004f), 0.1f, 0.1f, 14, Swatch.Black);
            Tube(kit, center, center + V(0f, 0f, 0.008f), 0.068f, 0.068f, 14, Swatch.Paper);
            Tube(kit, center, center + V(0f, 0f, 0.012f), 0.036f, 0.036f, 12, Swatch.Red);
        }

        static void WallRifle(MeshKit kit)
        {
            Tube(kit, V(0.12f, 0.015f, 0f), V(0.6f, 0.015f, 0f), 0.013f, 0.011f, 6, Swatch.MetalDark);
            kit.Box(V(0.19f, -0.002f, 0f), V(0.3f, 0.05f, 0.044f), Swatch.WoodDark);
            kit.Box(V(-0.04f, 0.008f, 0f), V(0.24f, 0.066f, 0.04f), Swatch.MetalDark);
            Vector3 interior = V(-0.3f, -0.04f, 0f);
            Vector3 a = V(-0.16f, 0.035f, 0.02f), b = V(-0.16f, -0.025f, 0.02f), c = V(-0.46f, -0.105f, 0.02f), d = V(-0.46f, 0.015f, 0.02f);
            Vector3 back = V(0f, 0f, -0.04f);
            kit.QuadAround(a, b, c, d, interior, Swatch.WoodLight);
            kit.QuadAround(a + back, b + back, c + back, d + back, interior, Swatch.WoodLight);
            kit.QuadAround(a, d, d + back, a + back, interior, Swatch.WoodLight);
            kit.QuadAround(b, c, c + back, b + back, interior, Swatch.WoodDark);
            kit.Box(V(-0.468f, -0.045f, 0f), V(0.018f, 0.124f, 0.044f), Swatch.Rubber);
            kit.Box(V(-0.005f, -0.06f, 0f), Quaternion.Euler(0f, 0f, 8f), V(0.055f, 0.1f, 0.028f), Swatch.MetalPlateDark);
            kit.Box(V(-0.1f, -0.055f, 0f), Quaternion.Euler(0f, 0f, -20f), V(0.034f, 0.08f, 0.03f), Swatch.WoodDark);
            Tube(kit, V(-0.13f, 0.07f, 0f), V(0.08f, 0.07f, 0f), 0.019f, 0.024f, 7, Swatch.Black);
            for (int side = -1; side <= 1; side += 2) kit.Box(V(-0.03f + side * 0.055f, 0.048f, 0f), V(0.02f, 0.03f, 0.022f), Swatch.MetalLight);
            kit.Box(V(0.585f, 0.034f, 0f), V(0.012f, 0.026f, 0.008f), Swatch.MetalLight);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(V(side * 0.25f + 0.02f, -0.05f, -0.012f), V(0.022f, 0.03f, 0.07f), Swatch.MetalLight);
                kit.Box(V(side * 0.25f + 0.02f, -0.035f, 0.026f), V(0.022f, 0.05f, 0.01f), Swatch.MetalLight);
            }
        }

        static void WallPistol(MeshKit kit)
        {
            kit.Box(V(0f, 0.03f, 0f), V(0.2f, 0.042f, 0.032f), Swatch.MetalLight);
            kit.Box(V(-0.01f, 0.003f, 0f), V(0.17f, 0.02f, 0.03f), Swatch.MetalDark);
            kit.Box(V(-0.066f, -0.045f, 0f), Quaternion.Euler(0f, 0f, -14f), V(0.05f, 0.1f, 0.032f), Swatch.WoodDark);
            kit.Box(V(-0.01f, -0.022f, 0f), V(0.05f, 0.008f, 0.012f), Swatch.MetalDark);
            kit.Box(V(0.014f, -0.012f, 0f), V(0.008f, 0.026f, 0.012f), Swatch.MetalDark);
            kit.Box(V(0.09f, 0.056f, 0f), V(0.01f, 0.012f, 0.008f), Swatch.MetalDark);
            kit.Box(V(-0.09f, 0.056f, 0f), V(0.012f, 0.012f, 0.02f), Swatch.MetalDark);
        }

        static void AmmoStorage(MeshKit kit)
        {
            for (int i = 0; i < 2; i++)
            {
                Within(kit, V(0.02f + i * 0.33f, 0.2175f, 0.08f - i * 0.05f), V(0f, i * 9f - 4f, 0f), 1f, () =>
                {
                    kit.Box(V(0f, 0.12f, 0f), V(0.21f, 0.24f, 0.36f), Swatch.ClothOlive);
                    kit.Box(V(0f, 0.25f, 0f), V(0.225f, 0.03f, 0.375f), Swatch.MetalPlateDark);
                    kit.Box(V(0f, 0.12f, 0.182f), V(0.14f, 0.06f, 0.008f), Swatch.MechaYellow);
                    kit.Box(V(0f, 0.2f, 0.19f), V(0.05f, 0.09f, 0.016f), Swatch.MetalLight);
                    kit.Box(V(0f, 0.285f, 0f), V(0.03f, 0.016f, 0.17f), Swatch.MetalDark);
                    for (int side = -1; side <= 1; side += 2) kit.Box(V(0f, 0.272f, side * 0.08f), V(0.03f, 0.03f, 0.014f), Swatch.MetalDark);
                });
            }
            kit.Box(V(0.73f, 0.3f, 0.02f), V(0.26f, 0.16f, 0.42f), Swatch.PlankLight);
            kit.Box(V(0.73f, 0.3f, 0.02f), V(0.28f, 0.04f, 0.44f), Swatch.WoodDark);
            for (int i = 0; i < 6; i++) kit.Prism(V(0.67f + i % 2 * 0.11f, 0.38f, -0.1f + i / 2 * 0.12f), 0.035f, 0.035f, 0.06f, 7, i % 3 == 0 ? Swatch.ClothRed : Swatch.Red);
        }

        static void Press(MeshKit kit)
        {
            Within(kit, V(0.68f, 0.9325f, 0.12f), V(0f, -18f, 0f), 1.12f, () =>
            {
                kit.Box(V(0f, 0.012f, 0f), V(0.24f, 0.024f, 0.28f), Swatch.MetalDark);
                Taper(kit, V(0f, 0.022f, -0.07f), new Vector2(0.14f, 0.13f), new Vector2(0.09f, 0.09f), 0.12f, Swatch.Red);
                kit.Box(V(0f, 0.26f, -0.07f), V(0.08f, 0.26f, 0.08f), Swatch.Red);
                kit.Box(V(0f, 0.41f, -0.01f), V(0.11f, 0.075f, 0.22f), Swatch.Red);
                kit.Prism(V(0f, 0.33f, 0.05f), 0.028f, 0.032f, 0.045f, 8, Swatch.MetalLight);
                kit.Prism(V(0f, 0.445f, 0.05f), 0.032f, 0.026f, 0.03f, 8, Swatch.MetalLight);
                kit.Prism(V(0f, 0.022f, 0.05f), 0.02f, 0.02f, 0.15f, 8, Swatch.MetalLight);
                kit.Prism(V(0f, 0.17f, 0.05f), 0.045f, 0.045f, 0.018f, 8, Swatch.MetalDark);
                kit.Prism(V(0f, 0.187f, 0.05f), 0.015f, 0.015f, 0.055f, 7, Swatch.Gold);
                kit.Prism(V(0f, 0.241f, 0.05f), 0.013f, 0.003f, 0.032f, 7, Swatch.Rust);
                Tube(kit, V(0.05f, 0.1f, -0.03f), V(0.075f, 0.1f, 0.02f), 0.02f, 0.02f, 7, Swatch.MetalDark);
                Tube(kit, V(0.075f, 0.1f, 0.01f), V(0.15f, 0.42f, 0.13f), 0.011f, 0.009f, 6, Swatch.MetalLight);
                kit.Blob(V(0.155f, 0.44f, 0.137f), V(0.032f, 0.032f, 0.032f), 1, 0f, 3, Swatch.Black);
            });
        }

        static void MatParts(MeshKit kit)
        {
            for (int i = 0; i < 7; i++)
            {
                Vector3 foot = V(0.05f + i * 0.045f, 0.948f, 0.24f);
                kit.Prism(foot, 0.013f, 0.013f, 0.052f, 7, Swatch.Gold);
                if (i < 4) kit.Prism(foot + V(0f, 0.052f, 0f), 0.011f, 0.002f, 0.028f, 7, Swatch.Rust);
            }
            Within(kit, V(-0.42f, 0.948f, 0.17f), V(0f, 12f, 0f), 1f, () =>
            {
                Tube(kit, V(-0.06f, 0.024f, 0f), V(0.32f, 0.024f, 0f), 0.016f, 0.014f, 7, Swatch.MetalDark);
                kit.Box(V(-0.12f, 0.032f, 0f), V(0.17f, 0.056f, 0.042f), Swatch.MetalPlate);
                kit.Box(V(-0.12f, 0.061f, 0f), V(0.12f, 0.008f, 0.024f), Swatch.MetalDark);
                kit.Box(V(0.0f, 0.016f, 0.11f), Quaternion.Euler(0f, 20f, 0f), V(0.13f, 0.03f, 0.05f), Swatch.MetalPlateDark);
                Tube(kit, V(-0.18f, 0.009f, 0.1f), V(-0.09f, 0.009f, 0.13f), 0.009f, 0.009f, 5, Swatch.MetalLight);
            });
            Within(kit, V(-0.78f, 0.9325f, 0.02f), V(0f, 24f, 0f), 1f, () =>
            {
                kit.Box(V(0f, 0.03f, 0f), V(0.2f, 0.06f, 0.14f), Swatch.ClothKhaki);
                kit.Box(V(0f, 0.062f, 0f), V(0.18f, 0.006f, 0.12f), Swatch.Black);
                for (int i = 0; i < 12; i++) kit.Prism(V(-0.07f + i % 4 * 0.046f, 0.06f, -0.036f + i / 4 * 0.036f), 0.012f, 0.004f, 0.03f, 6, Swatch.Gold);
                kit.Box(V(0f, 0.075f, -0.1f), Quaternion.Euler(-70f, 0f, 0f), V(0.2f, 0.01f, 0.13f), Swatch.ClothKhaki);
            });
            kit.Prism(V(0.36f, 0.9325f, -0.22f), 0.06f, 0.06f, 0.13f, 9, Swatch.Black);
            kit.Prism(V(0.36f, 0.965f, -0.22f), 0.063f, 0.063f, 0.06f, 9, Swatch.ClothRed);
            kit.Prism(V(0.36f, 1.0625f, -0.22f), 0.035f, 0.032f, 0.03f, 9, Swatch.MetalLight);
            kit.Prism(V(0.2f, 0.9325f, -0.24f), 0.045f, 0.045f, 0.1f, 9, Swatch.ClothGreen);
            kit.Prism(V(0.2f, 1.0325f, -0.24f), 0.028f, 0.012f, 0.05f, 7, Swatch.MetalLight);
        }

        static void BenchLamp(MeshKit kit)
        {
            kit.Prism(V(-0.84f, 0.9325f, -0.27f), 0.075f, 0.06f, 0.028f, 9, Swatch.MetalDark);
            Tube(kit, V(-0.84f, 0.95f, -0.27f), V(-0.9f, 1.3f, -0.2f), 0.012f, 0.012f, 5, Swatch.MetalLight);
            Tube(kit, V(-0.9f, 1.3f, -0.2f), V(-0.66f, 1.52f, 0.02f), 0.012f, 0.012f, 5, Swatch.MetalLight);
            kit.Blob(V(-0.9f, 1.3f, -0.2f), V(0.024f, 0.024f, 0.024f), 0, 0f, 2, Swatch.MetalDark);
            Tube(kit, V(-0.67f, 1.535f, 0.01f), V(-0.6f, 1.42f, 0.07f), 0.035f, 0.1f, 9, Swatch.MechaYellow);
            Tube(kit, V(-0.602f, 1.423f, 0.068f), V(-0.594f, 1.409f, 0.075f), 0.078f, 0.05f, 9, Swatch.Flash);
        }

        public static void Anvil(MeshKit kit)
        {
            kit.Prism(V(0f, 0f, 0f), 0.4f, 0.35f, 0.42f, 11, Swatch.BarkDark);
            kit.Prism(V(0f, 0.415f, 0f), 0.325f, 0.315f, 0.013f, 11, Swatch.LogEnd);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.257f + 0.3f;
                Within(kit, V(Mathf.Cos(angle) * 0.37f, 0f, Mathf.Sin(angle) * 0.37f), V(0f, -angle * Mathf.Rad2Deg, 0f), 1f, () => Taper(kit, Vector3.zero, new Vector2(0.24f, 0.17f), new Vector2(0.05f, 0.08f), 0.17f, i % 2 == 0 ? Swatch.BarkLight : Swatch.BarkDark));
            }
            Band(kit, 0.31f, 0.045f);
            Within(kit, V(0f, 0.427f, 0f), V(0f, 0f, 0f), 1.28f, () => AnvilBody(kit));
            Within(kit, V(-0.24f, 0.865f, -0.075f), V(0f, 62f, 0f), 0.95f, () => Sledge(kit));
            kit.Box(V(0.1f, 0.857f, 0.03f), Quaternion.Euler(0f, 10f, 0f), V(0.24f, 0.026f, 0.045f), Swatch.MetalPlateDark);
            kit.Box(V(0.2f, 0.858f, 0.012f), Quaternion.Euler(0f, 10f, 0f), V(0.12f, 0.032f, 0.05f), Swatch.Fire);
            kit.Box(V(0.235f, 0.86f, 0.006f), Quaternion.Euler(0f, 10f, 0f), V(0.06f, 0.036f, 0.054f), Swatch.Flash);
            Bucket(kit);
            Tongs(kit);
        }

        static void Band(MeshKit kit, float y, float height)
        {
            float low = Mathf.Lerp(0.4f, 0.35f, y / 0.42f) + 0.012f;
            float high = Mathf.Lerp(0.4f, 0.35f, (y + height) / 0.42f) + 0.012f;
            kit.Prism(V(0f, y, 0f), low, high, height, 11, Swatch.MetalDark);
        }

        static void AnvilBody(MeshKit kit)
        {
            Taper(kit, V(0f, 0f, 0f), new Vector2(0.42f, 0.27f), new Vector2(0.4f, 0.25f), 0.035f, Swatch.MetalDark);
            Taper(kit, V(0f, 0.035f, 0f), new Vector2(0.36f, 0.22f), new Vector2(0.21f, 0.13f), 0.05f, Swatch.MetalPlateDark);
            Taper(kit, V(0f, 0.085f, 0f), new Vector2(0.2f, 0.12f), new Vector2(0.2f, 0.12f), 0.07f, Swatch.MetalPlateDark);
            Taper(kit, V(0f, 0.155f, 0f), new Vector2(0.2f, 0.12f), new Vector2(0.36f, 0.17f), 0.06f, Swatch.MetalPlateDark);
            kit.Box(V(-0.015f, 0.26f, 0f), V(0.43f, 0.09f, 0.18f), Swatch.MetalPlateDark);
            Vector3 interior = V(-0.28f, 0.27f, 0f);
            Vector3 a = V(-0.23f, 0.215f, 0.085f), b = V(-0.23f, 0.215f, -0.085f), c = V(-0.36f, 0.265f, -0.08f), d = V(-0.36f, 0.265f, 0.08f);
            Vector3 e = V(-0.23f, 0.305f, 0.085f), f = V(-0.23f, 0.305f, -0.085f), g = V(-0.36f, 0.305f, -0.08f), h = V(-0.36f, 0.305f, 0.08f);
            kit.QuadAround(a, b, c, d, interior, Swatch.MetalPlateDark);
            kit.QuadAround(c, d, h, g, interior, Swatch.MetalPlateDark);
            kit.QuadAround(a, d, h, e, interior, Swatch.MetalPlateDark);
            kit.QuadAround(b, c, g, f, interior, Swatch.MetalPlateDark);
            kit.QuadAround(e, f, g, h, interior, Swatch.MetalPlateDark);
            kit.Box(V(-0.08f, 0.315f, 0f), V(0.57f, 0.022f, 0.19f), Swatch.MetalLight);
            kit.Box(V(0.225f, 0.275f, 0f), V(0.07f, 0.07f, 0.16f), Swatch.MetalPlateDark);
            kit.Box(V(0.225f, 0.305f, 0f), V(0.066f, 0.014f, 0.15f), Swatch.MetalPlate);
            Tube(kit, V(0.25f, 0.262f, 0f), V(0.38f, 0.275f, 0f), 0.075f, 0.05f, 9, Swatch.MetalPlateDark);
            Tube(kit, V(0.38f, 0.275f, 0f), V(0.49f, 0.3f, 0f), 0.05f, 0.012f, 9, Swatch.MetalPlate);
            kit.Box(V(-0.31f, 0.327f, 0.02f), V(0.035f, 0.004f, 0.035f), Swatch.Black);
            kit.Prism(V(-0.25f, 0.325f, -0.045f), 0.014f, 0.014f, 0.004f, 7, Swatch.Black);
            for (int i = 0; i < 4; i++) kit.Prism(V(i % 2 == 0 ? -0.18f : 0.18f, 0.035f, i < 2 ? -0.105f : 0.105f), 0.018f, 0.014f, 0.016f, 6, Swatch.MetalLight);
        }

        static void Bucket(MeshKit kit)
        {
            Vector3 foot = V(-0.55f, 0f, 0.26f);
            const int staves = 10;
            for (int i = 0; i < staves; i++)
            {
                float angle = i * 360f / staves;
                Quaternion turn = Quaternion.Euler(0f, angle, 0f);
                kit.Box(foot + turn * V(0f, 0.15f, 0.158f), turn * Quaternion.Euler(5f, 0f, 0f), V(0.108f, 0.3f, 0.024f), planks[i % 2]);
            }
            kit.Prism(foot + V(0f, 0.01f, 0f), 0.14f, 0.14f, 0.02f, staves, Swatch.PlankDark);
            kit.Prism(foot + V(0f, 0.2f, 0f), 0.15f, 0.155f, 0.03f, staves, Swatch.WaterShallow);
            for (int level = 0; level < 2; level++)
            {
                float y = 0.06f + level * 0.16f;
                float radius = 0.163f + level * 0.014f;
                for (int i = 0; i < staves; i++)
                {
                    Quaternion turn = Quaternion.Euler(0f, i * 360f / staves, 0f);
                    kit.Box(foot + turn * V(0f, y, radius), turn, V(0.114f, 0.026f, 0.012f), Swatch.MetalDark);
                }
            }
        }

        static void Tongs(MeshKit kit)
        {
            Tube(kit, V(0.44f, 0.02f, 0.2f), V(0.33f, 0.55f, 0.12f), 0.011f, 0.011f, 5, Swatch.MetalDark);
            Tube(kit, V(0.47f, 0.02f, 0.15f), V(0.325f, 0.55f, 0.15f), 0.011f, 0.011f, 5, Swatch.MetalDark);
            Tube(kit, V(0.335f, 0.53f, 0.135f), V(0.345f, 0.64f, 0.115f), 0.013f, 0.01f, 5, Swatch.MetalLight);
            Tube(kit, V(0.33f, 0.53f, 0.135f), V(0.3f, 0.64f, 0.13f), 0.013f, 0.01f, 5, Swatch.MetalLight);
        }
    }
}
