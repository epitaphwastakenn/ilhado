using UnityEngine;
using static Ilhado.EditorTools.StorageShapes;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class StorageModels
    {
        static void Feet(MeshKit kit, float x, float z, float width, float height, S swatch)
        {
            for (int i = 0; i < 4; i++) kit.Block(V(i % 2 == 0 ? -x : x, height * 0.5f, i < 2 ? -z : z), V(width, height, width), 0.01f, swatch);
        }

        static void Hinges(MeshKit kit, float x, float z, float low, float high, S swatch)
        {
            for (int i = 0; i < 2; i++) kit.Rod(V(x, (i == 0 ? low : high) - 0.045f, z), V(x, (i == 0 ? low : high) + 0.045f, z), 0.014f, 6, swatch);
        }

        static void PanelDoor(
            MeshKit kit,
            Vector3 center,
            Vector3 size,
            float rim,
            S frame,
            S panel,
            int panels)
        {
            float half = size.z * 0.5f;
            for (int s = -1; s <= 1; s += 2) kit.Block(center + V(s * (size.x - rim) * 0.5f, 0f, 0f), V(rim, size.y, size.z), 0.007f, frame);
            float pitch = (size.y - rim) / panels;
            for (int i = 0; i <= panels; i++) kit.Block(center + V(0f, -size.y * 0.5f + rim * 0.5f + pitch * i, 0f), V(size.x - rim * 1.7f, rim, size.z - 0.003f), 0.007f, frame);
            for (int i = 0; i < panels; i++)
            {
                Vector3 middle = center + V(0f, -size.y * 0.5f + rim * 0.5f + pitch * (i + 0.5f), 0f);
                kit.Box(middle, V(size.x - rim * 1.8f, pitch - rim * 0.8f, size.z * 0.4f), panel);
                kit.Block(middle + V(0f, 0f, half * 0.45f), V(size.x - rim * 2.9f, pitch - rim * 1.9f, half * 0.6f), 0.008f, panel);
            }
        }

        public static StorageModel Medical()
        {
            var model = new StorageModel(0.9f, 0.76f, 0.5f);
            MeshKit kit = model.body;
            Feet(kit, 0.38f, 0.18f, 0.055f, 0.08f, S.MetalLight);
            kit.Cabinet(V(0f, 0.07f, -0.015f), V(0.88f, 0.64f, 0.44f), 0.03f, 0.01f, S.ClothWhite, S.PlasterMint);
            kit.Block(V(0f, 0.725f, -0.01f), V(0.9f, 0.04f, 0.48f), 0.014f, S.LeafDark);
            kit.Box(V(0f, 0.4f, -0.02f), V(0.8f, 0.018f, 0.38f), S.MetalPlate);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Studs(V(s * 0.441f, 0.2f, -0.05f), V(s * 0.441f, 0.6f, -0.05f), Vector3.right * s, 2, 0.012f, S.MetalPlate);
                StorageModel.Part door = model.Hinge(s < 0 ? "PortaEsquerda" : "PortaDireita", V(s * 0.43f, 0.39f, 0.205f), V(0f, s * 118f, 0f), s < 0 ? 0f : 0.15f, s < 0 ? 0.85f : 1f);
                float x = -s * 0.2135f;
                PanelDoor(door.kit, V(x, 0f, 0.014f), V(0.42f, 0.6f, 0.03f), 0.055f, S.ClothWhite, S.Marble, 1);
                door.kit.Block(V(x, 0.06f, 0.034f), V(0.085f, 0.25f, 0.014f), 0.004f, S.Red);
                door.kit.Block(V(x, 0.06f, 0.035f), V(0.25f, 0.085f, 0.014f), 0.004f, S.Red);
                door.kit.Box(V(x, -0.18f, 0.033f), V(0.27f, 0.05f, 0.01f), S.LeafDark);
                door.kit.Pull(V(-s * 0.39f, -0.02f, 0.028f), Vector3.up, Vector3.forward, 0.16f, 0.01f, S.MetalLight);
                Hinges(kit, s * 0.438f, 0.215f, 0.2f, 0.6f, S.MetalLight);
            }
            for (int i = 0; i < 5; i++) model.fill.Bottle(V(-0.34f + i * 0.085f, 0.41f, 0.03f - i % 2 * 0.1f), 0.032f, 0.16f + i % 3 * 0.03f, i % 2 == 0 ? S.ScorpionAmber : S.PlasterSky, S.ClothWhite);
            model.fill.Carton(V(0.17f, 0.41f, 0f), V(0.17f, 0.11f, 0.12f), 6f, S.ClothWhite, S.Red);
            model.fill.Carton(V(0.32f, 0.41f, -0.02f), V(0.1f, 0.16f, 0.1f), -8f, S.PlasterSky, S.ClothBlue);
            model.fill.Fold(V(-0.24f, 0.1f, 0f), V(0.26f, 0.15f, 0.2f), S.ClothWhite, S.PlasterMint, S.ClothWhite);
            for (int i = 0; i < 3; i++) model.fill.Rod(V(0f + i * 0.09f, 0.14f, 0.02f), V(0.075f + i * 0.09f, 0.14f, 0.02f), 0.04f, 9, S.ClothWhite);
            model.fill.Carton(V(0.32f, 0.1f, 0f), V(0.14f, 0.14f, 0.2f), 0f, S.Red, S.ClothWhite);
            return model;
        }

        public static StorageModel Police()
        {
            var model = new StorageModel(0.94f, 1.88f, 0.52f);
            MeshKit kit = model.body;
            kit.Block(V(0f, 0.04f, -0.01f), V(0.9f, 0.08f, 0.44f), 0.01f, S.MetalDark);
            for (int s = -1; s <= 1; s += 2)
            {
                float middle = s * 0.2325f;
                kit.Cabinet(V(middle, 0.07f, -0.02f), V(0.464f, 1.79f, 0.46f), 0.024f, 0.008f, S.ClothNavy, S.MetalPlateDark);
                kit.Box(V(middle, 1.5f, -0.02f), V(0.42f, 0.016f, 0.4f), S.MetalPlate);
                kit.Box(V(middle, 0.42f, -0.02f), V(0.42f, 0.016f, 0.4f), S.MetalPlate);
                StorageModel.Part door = model.Hinge(s < 0 ? "PortaEsquerda" : "PortaDireita", V(s * 0.455f, 0.965f, 0.212f), V(0f, s * 112f, 0f), s < 0 ? 0f : 0.2f, s < 0 ? 0.8f : 1f);
                float x = -s * 0.2225f;
                door.kit.Block(V(x, 0f, 0.014f), V(0.44f, 1.75f, 0.03f), 0.01f, S.Denim);
                door.kit.Block(V(x, 0f, 0.026f), V(0.36f, 1.64f, 0.016f), 0.006f, S.RoofBlue);
                for (int i = 0; i < 4; i++)
                {
                    door.kit.Block(V(x, 0.66f - i * 0.05f, 0.035f), Quaternion.Euler(28f, 0f, 0f), V(0.24f, 0.026f, 0.012f), 0.003f, S.ClothNavy);
                    door.kit.Block(V(x, -0.56f - i * 0.05f, 0.035f), Quaternion.Euler(28f, 0f, 0f), V(0.24f, 0.026f, 0.012f), 0.003f, S.ClothNavy);
                }
                door.kit.Block(V(x, 0.38f, 0.037f), V(0.16f, 0.07f, 0.01f), 0.003f, S.Paper);
                for (int i = 0; i < 2; i++) door.kit.Box(V(x - 0.03f + i * 0.045f, 0.38f, 0.045f), V(i == 0 ? 0.03f : 0.014f, 0.045f, 0.006f), S.Black);
                Badge(door.kit, V(x, 0.18f, 0.036f), 0.085f);
                door.kit.Block(V(-s * 0.37f, -0.05f, 0.036f), V(0.05f, 0.2f, 0.016f), 0.006f, S.MetalPlate);
                door.kit.Block(V(-s * 0.37f, -0.02f, 0.056f), V(0.026f, 0.12f, 0.028f), 0.007f, S.MetalDark);
                Hinges(kit, s * 0.462f, 0.222f, 0.4f, 1.55f, S.MetalDark);
                model.fill.Rod(V(middle - 0.19f, 1.4f, -0.04f), V(middle + 0.19f, 1.4f, -0.04f), 0.01f, 6, S.MetalLight);
            }
            Garment(model.fill, V(-0.3f, 1.39f, -0.04f), 0.3f, 0.62f, S.ClothNavy, S.ClothBlack);
            Garment(model.fill, V(-0.16f, 1.39f, -0.04f), 0.3f, 0.6f, S.RoofBlue, S.ClothNavy);
            model.fill.Block(V(0.23f, 1.12f, -0.04f), V(0.3f, 0.42f, 0.16f), 0.05f, S.ClothBlack);
            for (int i = 0; i < 3; i++) model.fill.Block(V(0.14f + i * 0.09f, 1.02f, 0.05f), V(0.075f, 0.13f, 0.05f), 0.014f, S.MetalDark);
            model.fill.Box(V(0.23f, 1.2f, 0.044f), V(0.2f, 0.05f, 0.01f), S.Paper);
            model.fill.Prism(V(-0.23f, 1.51f, -0.02f), 0.12f, 0.13f, 0.06f, 10, S.ClothNavy);
            model.fill.Prism(V(-0.23f, 1.57f, -0.02f), 0.13f, 0.15f, 0.035f, 10, S.ClothNavy);
            model.fill.Block(V(-0.23f, 1.525f, 0.1f), V(0.18f, 0.014f, 0.1f), 0.005f, S.Black);
            for (int i = 0; i < 3; i++) model.fill.Carton(V(0.12f + i * 0.11f, 1.51f, 0f), V(0.095f, 0.09f + i % 2 * 0.07f, 0.16f), 0f, i == 1 ? S.ClothNavy : S.LogEnd, S.Hazard);
            for (int s = -1; s <= 1; s += 2) model.fill.Block(V(-0.23f + s * 0.07f, 0.17f, 0.02f), V(0.1f, 0.15f, 0.25f), 0.03f, S.Black);
            model.fill.Block(V(0.23f, 0.19f, 0f), V(0.34f, 0.18f, 0.26f), 0.03f, S.MetalPlateDark);
            model.fill.Pull(V(0.23f, 0.28f, 0f), Vector3.right, Vector3.up, 0.16f, 0.012f, S.MetalLight);
            model.fill.Carton(V(-0.23f, 0.43f, 0f), V(0.3f, 0.12f, 0.24f), 4f, S.ClothKhaki, S.ClothNavy);
            model.fill.Carton(V(0.23f, 0.43f, 0f), V(0.26f, 0.17f, 0.24f), -5f, S.LogEnd, S.Red);
            return model;
        }

        static void Badge(MeshKit kit, Vector3 center, float radius)
        {
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                Vector3 tip = center + V(Mathf.Sin(a), Mathf.Cos(a), 0f) * radius;
                Vector3 left = center + V(Mathf.Sin(a - 0.52f), Mathf.Cos(a - 0.52f), 0f) * (radius * 0.58f);
                Vector3 right = center + V(Mathf.Sin(a + 0.52f), Mathf.Cos(a + 0.52f), 0f) * (radius * 0.58f);
                Vector3 peak = center + V(0f, 0f, 0.014f);
                kit.TriangleFacing(tip, left, peak, Vector3.forward, S.Gold);
                kit.TriangleFacing(tip, right, peak, Vector3.forward, S.Coin);
            }
            kit.Rod(center + V(0f, 0f, 0.008f), center + V(0f, 0f, 0.02f), radius * 0.36f, 8, S.ClothNavy);
        }

        static void Garment(MeshKit kit, Vector3 hook, float width, float length, S cloth, S trim)
        {
            kit.Rod(hook, hook + V(0f, -0.05f, 0f), 0.008f, 5, S.MetalLight);
            kit.Rod(hook + V(0f, -0.05f, -0.1f), hook + V(0f, -0.05f, 0.1f), 0.01f, 5, S.WoodDark);
            Vector3 center = hook + V(0f, -0.06f - length * 0.5f, 0f);
            kit.Block(center, V(0.085f, length, width * 0.7f), 0.024f, cloth);
            for (int s = -1; s <= 1; s += 2) kit.Block(center + V(0f, length * 0.12f, s * width * 0.4f), Quaternion.Euler(s * -9f, 0f, 0f), V(0.07f, length * 0.72f, 0.07f), 0.02f, cloth);
            kit.Block(center + V(0f, length * 0.5f - 0.018f, 0f), V(0.1f, 0.05f, width * 0.3f), 0.012f, trim);
            kit.Block(center + V(0f, -length * 0.5f + 0.01f, 0f), V(0.1f, 0.03f, width * 0.75f), 0.008f, trim);
        }

        public static StorageModel Tools()
        {
            var model = new StorageModel(0.92f, 0.78f, 0.52f);
            MeshKit kit = model.body;
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -0.36f : 0.36f;
                float z = i < 2 ? -0.16f : 0.16f;
                kit.Rod(V(x - 0.022f, 0.045f, z), V(x + 0.022f, 0.045f, z), 0.045f, 9, S.Rubber);
                kit.Rod(V(x - 0.026f, 0.045f, z), V(x + 0.026f, 0.045f, z), 0.02f, 7, S.MetalLight);
                kit.Block(V(x, 0.09f, z), V(0.07f, 0.03f, 0.07f), 0.008f, S.MetalDark);
            }
            kit.Cabinet(V(0f, 0.1f, -0.01f), V(0.86f, 0.52f, 0.46f), 0.03f, 0.012f, S.HullRed, S.MetalDark);
            kit.Tub(V(0f, 0.61f, -0.01f), V(0.86f, 0.09f, 0.46f), 0.025f, 0.008f, S.HullRed, S.MetalDark);
            for (int s = -1; s <= 1; s += 2) kit.Pull(V(s * 0.428f, 0.52f, 0f), Vector3.forward, Vector3.right * s, 0.28f, 0.013f, S.MetalPlate);
            float[] heights = { 0.19f, 0.15f, 0.1f };
            float bottom = 0.133f;
            for (int i = 0; i < 3; i++)
            {
                float height = heights[i];
                StorageModel.Part drawer = model.Slide("Gaveta" + i, V(0f, bottom + height * 0.5f, 0f), V(0f, 0f, 0.28f - i * 0.09f), i * 0.12f, 0.7f + i * 0.15f);
                drawer.kit.Block(V(0f, 0f, 0.225f), V(0.79f, height - 0.012f, 0.026f), 0.009f, S.Red);
                drawer.kit.Block(V(0f, height * 0.22f, 0.245f), V(0.7f, 0.022f, 0.024f), 0.007f, S.MetalPlate);
                drawer.kit.Tub(V(0f, -height * 0.5f + 0.012f, 0f), V(0.77f, height * 0.7f, 0.42f), 0.014f, 0f, S.MetalLight, S.ClothBlack);
                for (int k = 0; k < 6; k++) drawer.fill.Rod(V(-0.31f + k * 0.12f, height * 0.12f, 0.03f), V(-0.29f + k * 0.12f, height * 0.12f, 0.19f), 0.013f + k % 2 * 0.006f, 6, k % 3 == 0 ? S.Hazard : S.MetalPlate);
                bottom += height + 0.006f;
            }
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, 0.7f, -0.235f), V(-104f, 0f, 0f));
            lid.kit.Block(V(0f, 0.036f, 0.226f), V(0.88f, 0.07f, 0.475f), 0.022f, S.HullRed);
            lid.kit.Box(V(0f, -0.003f, 0.226f), V(0.8f, 0.004f, 0.4f), S.MetalDark);
            for (int i = 0; i < 3; i++) lid.kit.Block(V(-0.25f + i * 0.25f, 0.072f, 0.226f), V(0.15f, 0.012f, 0.36f), 0.005f, S.TimberRed);
            for (int s = -1; s <= 1; s += 2) lid.kit.Block(V(s * 0.24f, 0.005f, 0.47f), V(0.08f, 0.08f, 0.022f), 0.007f, S.MetalPlate);
            Wrench(model.fill, V(-0.2f, 0.665f, 0.02f), 72f, 0.3f);
            Wrench(model.fill, V(-0.12f, 0.668f, -0.08f), 100f, 0.24f);
            model.fill.Rod(V(0.08f, 0.67f, -0.07f), V(0.22f, 0.67f, -0.05f), 0.022f, 7, S.Hazard);
            model.fill.Rod(V(0.22f, 0.67f, -0.05f), V(0.36f, 0.67f, -0.03f), 0.008f, 6, S.MetalPlate);
            model.fill.Rod(V(0.06f, 0.668f, 0.09f), V(0.32f, 0.668f, 0.06f), 0.015f, 6, S.WoodLight);
            model.fill.Block(V(0.33f, 0.678f, 0.06f), Quaternion.Euler(0f, 7f, 0f), V(0.05f, 0.05f, 0.13f), 0.01f, S.MetalLight);
            return model;
        }

        static void Wrench(MeshKit kit, Vector3 center, float yaw, float length)
        {
            Matrix4x4 frame = kit.matrix;
            kit.matrix = frame * Matrix4x4.TRS(center, Quaternion.Euler(0f, yaw, 0f), Vector3.one);
            kit.Block(Vector3.zero, V(0.028f, 0.014f, length * 0.76f), 0.004f, S.MetalPlate);
            for (int s = -1; s <= 1; s += 2) kit.Block(V(s * 0.02f, 0f, length * 0.43f), Quaternion.Euler(0f, s * 16f, 0f), V(0.018f, 0.018f, length * 0.2f), 0.004f, S.MetalPlate);
            kit.Prism(V(0f, -0.009f, -length * 0.42f), 0.032f, 0.032f, 0.018f, 6, S.MetalPlate);
            kit.matrix = frame;
        }

        public static StorageModel Fridge()
        {
            var model = new StorageModel(0.8f, 1.78f, 0.64f);
            MeshKit kit = model.body;
            Feet(kit, 0.32f, 0.2f, 0.06f, 0.05f, S.MetalDark);
            kit.Block(V(0f, 0.07f, -0.01f), V(0.74f, 0.06f, 0.5f), 0.01f, S.MetalLight);
            kit.Cabinet(V(0f, 0.09f, -0.03f), V(0.8f, 1.68f, 0.56f), 0.055f, 0.03f, S.PlasterMint, S.ClothWhite);
            kit.Block(V(0f, 1.26f, -0.03f), V(0.7f, 0.05f, 0.5f), 0.006f, S.ClothWhite);
            for (int i = 0; i < 2; i++) kit.Box(V(0f, 0.55f + i * 0.34f, -0.05f), V(0.7f, 0.014f, 0.44f), S.PlasterSky);
            for (int i = 0; i < 7; i++) kit.Box(V(0f, 0.4f + i * 0.17f, -0.312f), V(0.6f, 0.02f, 0.012f), S.MetalDark);
            for (int i = 0; i < 2; i++)
            {
                bool top = i == 1;
                float low = top ? 1.28f : 0.12f;
                float high = top ? 1.755f : 1.265f;
                float height = high - low;
                StorageModel.Part door = model.Hinge(top ? "Congelador" : "Porta", V(0.395f, (low + high) * 0.5f, 0.252f), V(0f, top ? 104f : 122f, 0f), top ? 0.25f : 0f, 1f);
                door.kit.Block(V(-0.395f, 0f, 0.036f), V(0.79f, height, 0.07f), 0.03f, S.PlasterMint);
                door.kit.Box(V(-0.395f, 0f, 0f), V(0.68f, height - 0.09f, 0.008f), S.ClothWhite);
                float grip = top ? -0.04f : height * 0.24f;
                door.kit.Block(V(-0.7f, grip, 0.092f), V(0.035f, top ? 0.2f : 0.3f, 0.028f), 0.01f, S.MetalPlate);
                for (int s = -1; s <= 1; s += 2) door.kit.Block(V(-0.7f, grip + s * (top ? 0.08f : 0.13f), 0.076f), V(0.035f, 0.035f, 0.03f), 0.006f, S.MetalPlate);
                Hinges(kit, 0.402f, 0.262f, low + 0.07f, high - 0.07f, S.MetalLight);
                if (top)
                {
                    door.kit.Block(V(-0.3f, 0.12f, 0.073f), V(0.2f, 0.045f, 0.01f), 0.004f, S.MetalPlate);
                    continue;
                }
                door.kit.Block(V(-0.5f, 0.1f, 0.074f), Quaternion.Euler(0f, 0f, 6f), V(0.13f, 0.17f, 0.006f), 0.001f, S.Paper);
                door.kit.Block(V(-0.5f, 0.17f, 0.082f), V(0.03f, 0.03f, 0.012f), 0.004f, S.Red);
                door.kit.Block(V(-0.3f, 0.2f, 0.075f), V(0.05f, 0.05f, 0.012f), 0.005f, S.Hazard);
                door.kit.Block(V(-0.24f, 0.05f, 0.075f), V(0.045f, 0.045f, 0.012f), 0.005f, S.ClothBlue);
                for (int k = 0; k < 2; k++)
                {
                    door.kit.Block(V(-0.395f, -0.35f + k * 0.4f, -0.045f), V(0.62f, 0.07f, 0.09f), 0.01f, S.PlasterSky);
                    for (int m = 0; m < 4; m++) door.fill.Bottle(V(-0.6f + m * 0.135f, -0.37f + k * 0.4f, -0.045f), 0.035f, 0.2f + m % 2 * 0.05f, m % 2 == 0 ? S.LeafDark : S.ScorpionAmber, m == 1 ? S.Red : S.Hazard);
                }
            }
            model.fill.Block(V(-0.18f, 0.96f, -0.05f), V(0.24f, 0.08f, 0.2f), 0.02f, S.Meat);
            model.fill.Block(V(-0.18f, 0.915f, -0.05f), V(0.28f, 0.02f, 0.24f), 0.005f, S.ClothWhite);
            model.fill.Block(V(0.14f, 0.98f, -0.04f), V(0.1f, 0.18f, 0.1f), 0.006f, S.ClothWhite);
            model.fill.Block(V(0.14f, 1.085f, -0.04f), Quaternion.Euler(0f, 0f, 45f), V(0.07f, 0.07f, 0.09f), 0.004f, S.ClothBlue);
            model.fill.Bottle(V(0.27f, 0.9f, -0.02f), 0.04f, 0.27f, S.PlasterSky, S.ClothBlue);
            for (int i = 0; i < 4; i++) model.fill.Can(V(-0.27f + i * 0.095f, 0.56f, i % 2 * -0.09f), 0.036f, 0.13f, i % 2 == 0 ? S.Red : S.LeafMid);
            model.fill.Blob(V(0.2f, 0.63f, -0.04f), V(0.09f, 0.075f, 0.09f), 1, 0.08f, 8, S.CropGreen);
            model.fill.Block(V(-0.17f, 0.24f, -0.03f), V(0.32f, 0.19f, 0.32f), 0.02f, S.PlasterSky);
            for (int i = 0; i < 4; i++) model.fill.Blob(V(-0.27f + i * 0.07f, 0.35f, 0.02f + i % 2 * 0.05f), Vector3.one * 0.045f, 1, 0f, 4, i % 2 == 0 ? S.Red : S.Hazard);
            model.fill.Block(V(0.19f, 0.22f, -0.03f), V(0.28f, 0.14f, 0.3f), 0.03f, S.ScorpionAmber);
            return model;
        }

        public static StorageModel Kitchen()
        {
            var model = new StorageModel(0.94f, 0.78f, 0.58f);
            MeshKit kit = model.body;
            kit.Block(V(0f, 0.045f, -0.03f), V(0.84f, 0.09f, 0.42f), 0.006f, S.WoodDark);
            kit.Cabinet(V(0f, 0.08f, -0.02f), V(0.9f, 0.63f, 0.5f), 0.032f, 0.008f, S.PlasterCream, S.PlankLight);
            kit.Block(V(0f, 0.735f, -0.005f), V(0.94f, 0.05f, 0.57f), 0.014f, S.Marble);
            kit.Block(V(0f, 0.762f, -0.265f), V(0.94f, 0.03f, 0.03f), 0.006f, S.FloorTile);
            kit.Box(V(0f, 0.38f, -0.03f), V(0.84f, 0.02f, 0.42f), S.PlankLight);
            for (int s = -1; s <= 1; s += 2)
            {
                StorageModel.Part door = model.Hinge(s < 0 ? "PortaEsquerda" : "PortaDireita", V(s * 0.44f, 0.395f, 0.232f), V(0f, s * 116f, 0f), s < 0 ? 0f : 0.18f, s < 0 ? 0.82f : 1f);
                float x = -s * 0.2185f;
                PanelDoor(door.kit, V(x, 0f, 0.014f), V(0.43f, 0.59f, 0.03f), 0.065f, S.PlasterCream, S.PlasterOchre, 1);
                door.kit.Rod(V(-s * 0.395f, 0.14f, 0.028f), V(-s * 0.395f, 0.14f, 0.06f), 0.02f, 8, S.Brass);
                Hinges(kit, s * 0.446f, 0.24f, 0.2f, 0.6f, S.BrassDark);
            }
            for (int i = 0; i < 5; i++) model.fill.Prism(V(-0.25f, 0.392f + i * 0.02f, -0.02f), 0.11f, 0.13f, 0.018f, 10, i % 2 == 0 ? S.ClothWhite : S.PlasterSky);
            for (int i = 0; i < 4; i++) model.fill.Can(V(0f + i * 0.1f, 0.391f, i % 2 * -0.1f + 0.03f), 0.042f, 0.12f, i == 0 ? S.Red : i == 1 ? S.LeafDark : i == 2 ? S.Hazard : S.ClothBlue);
            model.fill.Prism(V(-0.2f, 0.113f, 0f), 0.14f, 0.15f, 0.15f, 10, S.MetalPlate);
            model.fill.Prism(V(-0.2f, 0.263f, 0f), 0.155f, 0.13f, 0.025f, 10, S.MetalLight);
            model.fill.Prism(V(-0.2f, 0.288f, 0f), 0.024f, 0.028f, 0.025f, 7, S.Black);
            model.fill.Sack(V(0.13f, 0.113f, 0f), 0.11f, S.Canvas);
            model.fill.Carton(V(0.32f, 0.113f, 0f), V(0.1f, 0.21f, 0.15f), 5f, S.Hazard, S.Red);
            return model;
        }

        public static StorageModel Wardrobe()
        {
            var model = new StorageModel(0.94f, 1.98f, 0.6f);
            MeshKit kit = model.body;
            Feet(kit, 0.39f, 0.2f, 0.085f, 0.09f, S.WoodDark);
            kit.Cabinet(V(0f, 0.08f, -0.02f), V(0.9f, 1.82f, 0.5f), 0.036f, 0.008f, S.WoodLight, S.PlankDark);
            kit.Block(V(0f, 1.925f, -0.005f), V(0.94f, 0.05f, 0.57f), 0.016f, S.WoodDark);
            kit.Block(V(0f, 1.962f, -0.015f), V(0.88f, 0.034f, 0.52f), 0.012f, S.WoodLight);
            kit.Block(V(0f, 0.085f, 0f), V(0.93f, 0.045f, 0.55f), 0.012f, S.WoodDark);
            kit.Block(V(0f, 0.41f, -0.02f), V(0.84f, 0.03f, 0.46f), 0.004f, S.WoodLight);
            for (int s = -1; s <= 1; s += 2)
            {
                StorageModel.Part door = model.Hinge(s < 0 ? "PortaEsquerda" : "PortaDireita", V(s * 0.44f, 1.16f, 0.232f), V(0f, s * 112f, 0f), s < 0 ? 0f : 0.2f, s < 0 ? 0.8f : 1f);
                float x = -s * 0.2185f;
                PanelDoor(door.kit, V(x, 0f, 0.016f), V(0.43f, 1.44f, 0.034f), 0.07f, S.WoodLight, S.PlankLight, 2);
                door.kit.Pull(V(-s * 0.395f, -0.02f, 0.032f), Vector3.up, Vector3.forward, 0.15f, 0.011f, S.Brass);
                Hinges(kit, s * 0.446f, 0.242f, 0.65f, 1.65f, S.BrassDark);
            }
            StorageModel.Part drawer = model.Slide("Gaveta", V(0f, 0.265f, 0f), V(0f, 0f, 0.2f), 0.35f, 1f);
            drawer.kit.Block(V(0f, 0f, 0.247f), V(0.83f, 0.25f, 0.032f), 0.01f, S.WoodLight);
            drawer.kit.Block(V(0f, 0f, 0.262f), V(0.7f, 0.15f, 0.014f), 0.006f, S.PlankLight);
            drawer.kit.Tub(V(0f, -0.11f, 0f), V(0.8f, 0.17f, 0.45f), 0.016f, 0f, S.PlankDark, S.PlankDark);
            for (int s = -1; s <= 1; s += 2) drawer.kit.Rod(V(s * 0.2f, 0f, 0.262f), V(s * 0.2f, 0f, 0.295f), 0.02f, 8, S.Brass);
            drawer.fill.Fold(V(-0.2f, -0.09f, 0.02f), V(0.32f, 0.13f, 0.32f), S.Denim, S.ClothBlue, S.ClothGray);
            drawer.fill.Fold(V(0.19f, -0.09f, 0.02f), V(0.3f, 0.12f, 0.3f), S.ClothWhite, S.ClothYellow);
            kit.Rod(V(-0.42f, 1.72f, -0.03f), V(0.42f, 1.72f, -0.03f), 0.013f, 7, S.MetalPlate);
            S[] cloths = { S.ClothRed, S.Denim, S.ClothGreen, S.ClothWhite, S.ClothBrown, S.ClothYellow };
            for (int i = 0; i < 6; i++) Garment(model.fill, V(-0.31f + i * 0.122f, 1.71f, -0.03f), 0.34f, i % 3 == 1 ? 0.86f : 0.7f, cloths[i], i % 2 == 0 ? S.ClothBlack : S.Leather);
            for (int s = -1; s <= 1; s += 2) model.fill.Block(V(0.22f + s * 0.06f, 0.465f, 0.04f), V(0.09f, 0.08f, 0.24f), 0.024f, S.Leather);
            model.fill.Carton(V(-0.2f, 0.425f, 0f), V(0.32f, 0.15f, 0.24f), 4f, S.LogEnd, S.ClothRed);
            return model;
        }

        public static StorageModel Dresser()
        {
            var model = new StorageModel(0.94f, 0.78f, 0.52f);
            MeshKit kit = model.body;
            Feet(kit, 0.39f, 0.17f, 0.07f, 0.09f, S.WoodDark);
            kit.Cabinet(V(0f, 0.08f, -0.02f), V(0.9f, 0.65f, 0.45f), 0.03f, 0.008f, S.RoofShingle, S.WoodDark);
            kit.Block(V(0f, 0.75f, -0.005f), V(0.94f, 0.045f, 0.51f), 0.014f, S.WoodDark);
            for (int row = 0; row < 3; row++)
            {
                for (int s = -1; s <= (row == 2 ? 1 : -1); s += 2)
                {
                    float width = row == 2 ? 0.405f : 0.825f;
                    float x = row == 2 ? s * 0.21f : 0f;
                    float slide = row == 0 ? 0.28f : row == 1 ? 0.17f : s < 0 ? 0.1f : 0.04f;
                    StorageModel.Part drawer = model.Slide("Gaveta" + row + (s < 0 ? "A" : "B"), V(x, 0.215f + row * 0.198f, 0f), V(0f, 0f, slide), row * 0.15f, 0.65f + row * 0.17f);
                    drawer.kit.Block(V(0f, 0f, 0.212f), V(width, 0.186f, 0.03f), 0.01f, S.LogLight);
                    drawer.kit.Block(V(0f, 0f, 0.226f), V(width - 0.09f, 0.1f, 0.014f), 0.006f, S.PlankLight);
                    drawer.kit.Tub(V(0f, -0.08f, -0.01f), V(width - 0.03f, 0.13f, 0.41f), 0.014f, 0f, S.PlankDark, S.PlankDark);
                    for (int k = -1; k <= (row == 2 ? -1 : 1); k += 2)
                    {
                        float knob = row == 2 ? 0f : k * 0.22f;
                        drawer.kit.Rod(V(knob, 0f, 0.226f), V(knob, 0f, 0.262f), 0.02f, 8, S.Brass);
                    }
                    drawer.fill.Fold(V(row == 2 ? 0f : -0.2f, -0.065f, 0.01f), V(0.33f, 0.1f, 0.3f), s < 0 ? S.ClothRed : S.ClothGreen, s < 0 ? S.ClothWhite : S.Denim);
                    if (row < 2) drawer.fill.Fold(V(0.19f, -0.065f, 0.01f), V(0.32f, 0.1f, 0.3f), S.ClothKhaki, S.ClothBlue);
                }
            }
            return model;
        }
    }
}
