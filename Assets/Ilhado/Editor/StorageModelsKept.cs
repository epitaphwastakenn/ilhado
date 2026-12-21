using UnityEngine;
using static Ilhado.EditorTools.StorageShapes;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class StorageModels
    {
        public static StorageModel MetalChest()
        {
            var model = new StorageModel(1.4f, 0.9f, 0.8f);
            MeshKit kit = model.body;
            const float body = 0.7f;
            kit.Tub(V(0f, 0.04f, 0f), V(1.32f, body - 0.04f, 0.72f), 0.05f, 0.018f, S.MetalPlate, S.MetalDark);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.5f, 0.025f, 0f), V(0.16f, 0.05f, 0.7f), 0.012f, S.MetalDark);
                for (int i = 0; i < 3; i++) kit.Block(V(-0.36f + i * 0.36f, 0.4f, s * 0.364f), V(0.26f, 0.42f, 0.022f), 0.01f, S.MetalPlateDark);
                kit.Block(V(s * 0.664f, 0.4f, 0f), V(0.022f, 0.42f, 0.46f), 0.01f, S.MetalPlateDark);
                kit.Pull(V(s * 0.672f, 0.5f, 0f), Vector3.forward, Vector3.right * s, 0.28f, 0.017f, S.MetalLight);
                for (int t = -1; t <= 1; t += 2)
                {
                    kit.Block(V(s * 0.65f, 0.36f, t * 0.35f), V(0.09f, 0.64f, 0.09f), 0.022f, S.MetalLight);
                    kit.Studs(V(s * 0.65f, 0.12f, t * 0.395f), V(s * 0.65f, 0.6f, t * 0.395f), Vector3.forward * t, 4, 0.014f, S.MetalDark);
                }
                kit.Block(V(0f, 0.115f, s * 0.362f), V(1.22f, 0.1f, 0.03f), 0.008f, S.MetalLight);
            }
            for (int i = 0; i < 9; i++) kit.Box(V(-0.5f + i * 0.125f, 0.115f, 0.378f), Quaternion.Euler(0f, 0f, -35f), V(0.05f, 0.09f, 0.004f), i % 2 == 0 ? S.Hazard : S.Black);
            kit.Liner(V(0f, 0.6f, 0f), V(1.25f, 0.24f, 0.65f), Vector3.up, S.MetalDark);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -0.36f), V(-106f, 0f, 0f));
            lid.kit.Block(V(0f, 0.09f, 0.36f), V(1.38f, 0.17f, 0.78f), 0.045f, S.MetalPlate);
            lid.kit.Box(V(0f, 0.002f, 0.36f), V(1.24f, 0.004f, 0.64f), S.MetalDark);
            for (int i = 0; i < 3; i++) lid.kit.Block(V(-0.36f + i * 0.36f, 0.176f, 0.36f), V(0.24f, 0.02f, 0.58f), 0.009f, S.MetalPlateDark);
            for (int s = -1; s <= 1; s += 2)
            {
                lid.kit.Block(V(s * 0.6f, 0.09f, 0.36f), V(0.09f, 0.19f, 0.8f), 0.04f, S.MetalLight);
                lid.kit.Block(V(s * 0.36f, 0.02f, 0.755f), V(0.11f, 0.12f, 0.03f), 0.01f, S.MetalLight);
                kit.Block(V(s * 0.36f, body - 0.1f, 0.383f), V(0.08f, 0.08f, 0.03f), 0.009f, S.MetalDark);
                kit.Rod(V(s * 0.36f - 0.09f, body, -0.385f), V(s * 0.36f + 0.09f, body, -0.385f), 0.02f, 7, S.MetalDark);
            }
            kit.Block(V(0f, body - 0.11f, 0.384f), V(0.16f, 0.17f, 0.035f), 0.012f, S.Brass);
            kit.Rod(V(0f, body - 0.1f, 0.398f), V(0f, body - 0.1f, 0.408f), 0.022f, 8, S.Black);
            kit.Box(V(0f, body - 0.13f, 0.404f), V(0.014f, 0.045f, 0.006f), S.Black);
            model.fill.Box(V(0f, 0.42f, 0f), V(1.2f, 0.05f, 0.6f), S.ClothBlack);
            model.fill.Carton(V(-0.42f, 0.44f, -0.06f), V(0.32f, 0.17f, 0.36f), 3f, S.PaintGreen, S.Hazard);
            model.fill.Block(V(-0.08f, 0.52f, -0.06f), V(0.28f, 0.16f, 0.26f), 0.03f, S.Red);
            model.fill.Pull(V(-0.08f, 0.6f, -0.06f), Vector3.right, Vector3.up, 0.16f, 0.012f, S.MetalPlate);
            for (int i = 0; i < 3; i++) model.fill.Rod(V(0.16f, 0.48f + i % 2 * 0.07f, -0.16f + i * 0.09f), V(0.56f, 0.48f + i % 2 * 0.07f, -0.16f + i * 0.09f), 0.036f, 8, i == 1 ? S.Rust : S.MetalPlate);
            for (int i = 0; i < 4; i++) model.fill.Can(V(-0.15f + i * 0.13f, 0.44f, 0.2f), 0.05f, 0.14f, i % 2 == 0 ? S.ClothOlive : S.ClothRed);
            return model;
        }

        public static StorageModel WoodCabinet()
        {
            var model = new StorageModel(1.3f, 2f, 0.66f);
            MeshKit kit = model.body;
            Feet(kit, 0.56f, 0.24f, 0.11f, 0.1f, S.WoodDark);
            kit.Cabinet(V(0f, 0.08f, -0.02f), V(1.24f, 1.84f, 0.56f), 0.045f, 0.01f, S.WoodLight, S.PlankDark);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.605f, 1f, 0.245f), V(0.09f, 1.86f, 0.07f), 0.014f, S.WoodDark);
                kit.Block(V(s * 0.605f, 1f, -0.29f), V(0.09f, 1.86f, 0.06f), 0.014f, S.WoodDark);
                for (int i = 0; i < 3; i++) kit.Block(V(s * 0.624f, 0.42f + i * 0.58f, -0.02f), V(0.03f, 0.07f, 0.46f), 0.009f, S.WoodDark);
            }
            for (int i = 0; i < 4; i++) kit.Block(V(-0.4875f + i * 0.325f, 1.945f, -0.01f), V(0.315f, 0.05f, 0.64f), 0.012f, woods[i + 1]);
            kit.Block(V(0f, 1.982f, 0.26f), V(1.3f, 0.03f, 0.05f), 0.008f, S.WoodDark);
            kit.Block(V(0f, 0.1f, 0.25f), V(1.2f, 0.07f, 0.05f), 0.012f, S.WoodDark);
            for (int i = 0; i < 3; i++) kit.Block(V(0f, 0.58f + i * 0.42f, -0.03f), V(1.15f, 0.035f, 0.48f), 0.006f, S.WoodLight);
            for (int s = -1; s <= 1; s += 2)
            {
                StorageModel.Part door = model.Hinge(s < 0 ? "PortaEsquerda" : "PortaDireita", V(s * 0.565f, 1.02f, 0.262f), V(0f, s * 116f, 0f), s < 0 ? 0f : 0.15f, s < 0 ? 0.85f : 1f);
                float x = -s * 0.281f;
                for (int i = 0; i < 4; i++) door.kit.Block(V(x + (i - 1.5f) * 0.139f, 0f, 0.016f), V(0.131f, 1.74f - i % 2 * 0.012f, 0.032f), 0.01f, woods[(i * 2 + s + 1) % 6]);
                for (int i = -1; i <= 1; i += 2)
                {
                    door.kit.Block(V(x, i * 0.66f, 0.042f), V(0.53f, 0.1f, 0.026f), 0.009f, S.WoodDark);
                    door.kit.Block(V(-s * 0.13f, i * 0.66f, 0.06f), V(0.24f, 0.05f, 0.012f), 0.004f, S.MetalPlateDark);
                    door.kit.Studs(V(-s * 0.05f, i * 0.66f, 0.066f), V(-s * 0.21f, i * 0.66f, 0.066f), Vector3.forward, 3, 0.012f, S.MetalLight);
                    kit.Rod(V(s * 0.572f, 1.02f + i * 0.66f - 0.06f, 0.29f), V(s * 0.572f, 1.02f + i * 0.66f + 0.06f, 0.29f), 0.018f, 6, S.MetalDark);
                }
                door.kit.Block(V(x, 0f, 0.041f), Quaternion.Euler(0f, 0f, s * 19.5f), V(0.09f, 1.3f, 0.024f), 0.008f, S.WoodDark);
                door.kit.Block(V(-s * 0.505f, 0f, 0.05f), V(0.06f, 0.2f, 0.016f), 0.006f, S.MetalPlateDark);
                door.kit.Pull(V(-s * 0.505f, 0f, 0.054f), Vector3.up, Vector3.forward, 0.14f, 0.013f, S.MetalPlate);
            }
            for (int i = 0; i < 3; i++) model.fill.Sack(V(-0.4f + i * 0.27f, 0.13f, -0.02f), 0.135f, i == 1 ? S.ClothKhaki : S.Canvas);
            model.fill.Carton(V(0.4f, 0.13f, -0.02f), V(0.3f, 0.3f, 0.34f), 3f, S.PlankLight, S.WoodDark);
            for (int i = 0; i < 5; i++) model.fill.Bottle(V(-0.47f + i * 0.1f, 0.6f, i % 2 * -0.1f + 0.02f), 0.042f, 0.25f, i % 3 == 0 ? S.LeafDark : i % 3 == 1 ? S.ScorpionAmber : S.PlasterSky, S.Leather);
            model.fill.Carton(V(0.17f, 0.6f, 0f), V(0.24f, 0.2f, 0.26f), -6f, S.LogEnd, S.ClothRed);
            for (int i = 0; i < 3; i++) model.fill.Can(V(0.36f + i % 2 * 0.11f, 0.6f, -0.1f + i * 0.09f), 0.05f, 0.15f, i == 0 ? S.ClothBlue : S.LeafDark);
            model.fill.Fold(V(-0.33f, 1.02f, 0f), V(0.36f, 0.2f, 0.32f), S.Denim, S.ClothRed, S.ClothKhaki, S.ClothGreen);
            model.fill.Rod(V(0f, 1.15f, -0.03f), V(0f, 1.15f, 0.05f), 0.13f, 12, S.Rope);
            model.fill.Rod(V(0f, 1.15f, 0.03f), V(0f, 1.15f, 0.054f), 0.06f, 10, S.PlankDark);
            model.fill.Carton(V(0.35f, 1.02f, 0f), V(0.34f, 0.16f, 0.3f), 5f, S.ClothOlive, S.Hazard);
            model.fill.Block(V(-0.3f, 1.55f, 0f), V(0.42f, 0.2f, 0.28f), 0.05f, S.Leather);
            model.fill.Pull(V(-0.3f, 1.65f, 0f), Vector3.right, Vector3.up, 0.18f, 0.014f, S.CharLeatherDark);
            model.fill.Carton(V(0.24f, 1.44f, 0f), V(0.36f, 0.24f, 0.32f), -4f, S.LogEnd, S.ClothBlue);
            return model;
        }

        public static StorageModel MetalCabinet()
        {
            var model = new StorageModel(1.4f, 2.05f, 0.68f);
            MeshKit kit = model.body;
            kit.Block(V(0f, 0.05f, -0.02f), V(1.26f, 0.1f, 0.54f), 0.012f, S.MetalDark);
            kit.Cabinet(V(0f, 0.09f, -0.02f), V(1.36f, 1.92f, 0.58f), 0.045f, 0.02f, S.MetalPlateDark, S.MetalDark);
            kit.Block(V(0f, 2.015f, -0.01f), V(1.4f, 0.07f, 0.64f), 0.024f, S.MetalLight);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.683f, 1.05f, -0.02f), V(0.022f, 1.5f, 0.38f), 0.009f, S.MetalLight);
                kit.Studs(V(s * 0.69f, 0.24f, 0.22f), V(s * 0.69f, 1.86f, 0.22f), Vector3.right * s, 6, 0.014f, S.MetalPlate);
            }
            for (int i = 0; i < 3; i++) kit.Block(V(0f, 0.6f + i * 0.45f, -0.03f), V(1.27f, 0.03f, 0.5f), 0.005f, S.MetalPlate);
            for (int s = -1; s <= 1; s += 2)
            {
                StorageModel.Part door = model.Hinge(s < 0 ? "PortaEsquerda" : "PortaDireita", V(s * 0.63f, 1.05f, 0.272f), V(0f, s * 114f, 0f), s < 0 ? 0.12f : 0.25f, s < 0 ? 0.9f : 1f);
                float x = -s * 0.314f;
                door.kit.Block(V(x, 0f, 0.018f), V(0.62f, 1.82f, 0.04f), 0.014f, S.MetalPlate);
                door.kit.Block(V(x, -0.32f, 0.036f), V(0.48f, 0.96f, 0.018f), 0.008f, S.MetalPlateDark);
                door.kit.Block(V(x, 0.5f, 0.036f), V(0.48f, 0.5f, 0.018f), 0.008f, S.MetalPlateDark);
                for (int i = 0; i < 5; i++) door.kit.Block(V(x, 0.66f - i * 0.075f, 0.048f), Quaternion.Euler(30f, 0f, 0f), V(0.36f, 0.036f, 0.014f), 0.004f, S.MetalLight);
                for (int i = 0; i < 6; i++) door.kit.Box(V(x - 0.2f + i * 0.08f, -0.86f, 0.0395f), Quaternion.Euler(0f, 0f, -35f), V(0.036f, 0.07f, 0.004f), i % 2 == 0 ? S.Hazard : S.Black);
                for (int i = -1; i <= 1; i++) kit.Rod(V(s * 0.638f, 1.05f + i * 0.68f - 0.07f, 0.3f), V(s * 0.638f, 1.05f + i * 0.68f + 0.07f, 0.3f), 0.02f, 7, S.MetalDark);
                if (s > 0) continue;
                door.kit.Block(V(0.57f, -0.02f, 0.05f), V(0.09f, 0.3f, 0.03f), 0.01f, S.MetalDark);
                StorageModel.Part lever = model.Hinge("Alavanca", V(0.57f, 0f, 0.068f), V(0f, 0f, 80f), 0f, 0.22f, door);
                lever.kit.Rod(V(0f, 0f, -0.01f), V(0f, 0f, 0.035f), 0.028f, 8, S.MetalLight);
                lever.kit.Block(V(0f, -0.085f, 0.03f), V(0.036f, 0.2f, 0.026f), 0.01f, S.Hazard);
            }
            for (int i = 0; i < 2; i++)
            {
                model.fill.Carton(V(-0.36f + i * 0.44f, 0.135f, -0.02f), V(0.4f, 0.28f, 0.36f), i * 5f - 2f, i == 0 ? S.PaintGreen : S.ClothOlive, S.Hazard);
                model.fill.Pull(V(-0.36f + i * 0.44f, 0.415f, -0.02f), Vector3.right, Vector3.up, 0.18f, 0.012f, S.MetalPlate);
            }
            for (int i = 0; i < 3; i++) model.fill.Rod(V(0.42f + i % 2 * 0.11f, 0.135f, -0.12f + i * 0.09f), V(0.42f + i % 2 * 0.11f, 0.47f, -0.12f + i * 0.09f), 0.045f, 9, i == 1 ? S.Red : S.MetalPlate);
            model.fill.Block(V(-0.36f, 0.72f, 0f), V(0.4f, 0.2f, 0.24f), 0.035f, S.Red);
            model.fill.Pull(V(-0.36f, 0.82f, 0f), Vector3.right, Vector3.up, 0.18f, 0.013f, S.MetalPlate);
            for (int i = 0; i < 5; i++) model.fill.Can(V(0f + i * 0.115f, 0.616f, i % 2 * -0.12f + 0.03f), 0.052f, 0.17f, i % 2 == 0 ? S.ClothBlue : S.Hazard);
            model.fill.Fold(V(-0.34f, 1.066f, 0f), V(0.4f, 0.2f, 0.34f), S.ClothOlive, S.ClothBlack, S.ClothKhaki);
            model.fill.Prism(V(0.06f, 1.066f, 0f), 0.14f, 0.13f, 0.07f, 10, S.ClothOlive);
            model.fill.Blob(V(0.06f, 1.14f, 0f), V(0.13f, 0.1f, 0.14f), 1, 0f, 6, S.ClothOlive);
            model.fill.Carton(V(0.4f, 1.066f, 0f), V(0.3f, 0.2f, 0.3f), 6f, S.LogEnd, S.Red);
            model.fill.Block(V(-0.3f, 1.62f, 0f), V(0.5f, 0.2f, 0.28f), 0.06f, S.ClothNavy);
            model.fill.Pull(V(-0.3f, 1.72f, 0f), Vector3.right, Vector3.up, 0.2f, 0.014f, S.ClothBlack);
            for (int i = 0; i < 3; i++) model.fill.Block(V(0.12f + i * 0.16f, 1.63f, -0.02f), V(0.12f, 0.22f, 0.24f), 0.016f, i == 1 ? S.MetalPlate : S.PaintGreen);
            return model;
        }

        public static StorageModel Safe()
        {
            var model = new StorageModel(0.94f, 1.1f, 0.84f);
            MeshKit kit = model.body;
            Feet(kit, 0.36f, 0.28f, 0.13f, 0.06f, S.MetalDark);
            kit.Cabinet(V(0f, 0.05f, -0.05f), V(0.92f, 1.04f, 0.7f), 0.085f, 0.034f, S.PaintGreen, S.MetalPlateDark);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.412f, 0.57f, 0.302f), V(0.075f, 0.99f, 0.03f), 0.01f, S.MetalPlate);
                kit.Block(V(0f, 0.57f + s * 0.462f, 0.302f), V(0.76f, 0.075f, 0.028f), 0.01f, S.MetalPlate);
                kit.Block(V(s * 0.462f, 0.57f, -0.05f), V(0.018f, 0.7f, 0.44f), 0.008f, S.LeafDark);
            }
            kit.Block(V(0f, 0.6f, -0.06f), V(0.74f, 0.025f, 0.54f), 0.004f, S.MetalPlate);
            StorageModel.Part door = model.Hinge("Porta", V(0.37f, 0.57f, 0.31f), V(0f, 118f, 0f), 0.35f, 1f);
            door.kit.Block(V(-0.37f, 0f, 0.022f), V(0.735f, 0.845f, 0.085f), 0.026f, S.PaintGreen);
            door.kit.Block(V(-0.37f, 0f, -0.045f), V(0.66f, 0.77f, 0.06f), 0.012f, S.MetalPlate);
            door.kit.Block(V(-0.37f, 0f, 0.058f), V(0.61f, 0.72f, 0.024f), 0.01f, S.LeafDark);
            for (int i = 0; i < 3; i++) door.kit.Rod(V(-0.69f, -0.26f + i * 0.26f, -0.045f), V(-0.735f, -0.26f + i * 0.26f, -0.045f), 0.026f, 8, S.MetalLight);
            for (int i = -1; i <= 1; i += 2) kit.Rod(V(0.395f, 0.57f + i * 0.28f - 0.08f, 0.352f), V(0.395f, 0.57f + i * 0.28f + 0.08f, 0.352f), 0.03f, 8, S.MetalLight);
            door.kit.Rod(V(-0.37f, 0.17f, 0.064f), V(-0.37f, 0.17f, 0.088f), 0.12f, 14, S.MetalPlateDark);
            door.kit.Block(V(-0.37f, -0.27f, 0.074f), V(0.26f, 0.09f, 0.012f), 0.005f, S.Brass);
            for (int i = 0; i < 3; i++) door.kit.Box(V(-0.44f + i * 0.07f, -0.27f, 0.082f), V(0.045f, 0.018f, 0.004f), S.BrassDark);
            StorageModel.Part dial = model.Hinge("Segredo", V(-0.37f, 0.17f, 0.088f), V(0f, 0f, -170f), 0f, 0.3f, door);
            dial.kit.Cone(Vector3.zero, V(0f, 0f, 0.028f), 0.092f, 0.08f, 14, S.MetalLight);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6f;
                dial.kit.Box(V(Mathf.Sin(a) * 0.066f, Mathf.Cos(a) * 0.066f, 0.029f), Quaternion.Euler(0f, 0f, -a * Mathf.Rad2Deg), V(0.007f, i % 3 == 0 ? 0.026f : 0.015f, 0.005f), i == 0 ? S.Red : S.White);
            }
            dial.kit.Cone(V(0f, 0f, 0.028f), V(0f, 0f, 0.062f), 0.04f, 0.034f, 10, S.MetalPlate);
            Wheel(model, door, V(-0.37f, -0.075f, 0.07f), 0.115f, S.MetalPlate, S.Brass);
            Gold(model.fill, 0.155f, 0.64f);
            return model;
        }

        static void Wheel(StorageModel model, StorageModel.Part door, Vector3 pivot, float radius, S metal, S grip)
        {
            StorageModel.Part wheel = model.Hinge("Volante", pivot, V(0f, 0f, 160f), 0.12f, 0.42f, door);
            wheel.kit.Rod(Vector3.zero, V(0f, 0f, 0.06f), radius * 0.24f, 9, metal);
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 0.4f;
                Vector3 tip = V(Mathf.Sin(a), Mathf.Cos(a), 0f) * radius + V(0f, 0f, 0.048f);
                wheel.kit.Rod(V(0f, 0f, 0.048f), tip, radius * 0.1f, 6, metal);
                wheel.kit.Blob(tip, Vector3.one * (radius * 0.2f), 1, 0f, 5, grip);
            }
        }

        static void Gold(MeshKit kit, float floor, float shelf)
        {
            for (int i = 0; i < 6; i++) kit.Block(V(-0.24f + i % 3 * 0.105f + i / 3 * 0.05f, floor + 0.035f + i / 3 * 0.06f, 0.02f), V(0.09f, 0.055f, 0.2f), 0.014f, i % 2 == 0 ? S.Gold : S.Coin);
            for (int i = 0; i < 3; i++) kit.Block(V(0.13f + i % 2 * 0.12f, floor + 0.03f + i / 2 * 0.05f, -0.02f), V(0.1f, 0.045f, 0.18f), 0.004f, S.LeafMid);
            kit.Carton(V(-0.14f, shelf - 0.02f, 0f), V(0.22f, 0.11f, 0.24f), 5f, S.ClothOlive, S.Hazard);
            kit.Fold(V(0.13f, shelf - 0.02f, 0f), V(0.22f, 0.07f, 0.26f), S.Paper, S.Canvas, S.Paper);
        }

        public static StorageModel HeavySafe()
        {
            var model = new StorageModel(0.92f, 0.96f, 0.86f);
            MeshKit kit = model.body;
            kit.Block(V(0f, 0.045f, -0.02f), V(0.92f, 0.09f, 0.78f), 0.024f, S.BasaltDark);
            kit.Cabinet(V(0f, 0.06f, -0.04f), V(0.84f, 0.86f, 0.7f), 0.13f, 0.03f, S.SlateDark, S.BrassDark);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int t = -1; t <= 1; t += 2)
                {
                    kit.Block(V(s * 0.4f, 0.49f + t * 0.4f, 0.27f), V(0.12f, 0.12f, 0.14f), 0.026f, S.MetalPlate);
                    kit.Block(V(s * 0.4f, 0.49f + t * 0.4f, -0.345f), V(0.12f, 0.12f, 0.12f), 0.026f, S.MetalPlate);
                }
                kit.Block(V(s * 0.425f, 0.49f, -0.04f), V(0.03f, 0.1f, 0.68f), 0.01f, S.MetalPlateDark);
                kit.Block(V(s * 0.355f, 0.49f, 0.312f), V(0.12f, 0.68f, 0.026f), 0.009f, S.MetalPlateDark);
                kit.Studs(V(s * 0.38f, 0.24f, 0.325f), V(s * 0.38f, 0.74f, 0.325f), Vector3.forward, 4, 0.017f, S.MetalLight);
                kit.Rod(V(0.315f, 0.49f + s * 0.2f - 0.08f, 0.36f), V(0.315f, 0.49f + s * 0.2f + 0.08f, 0.36f), 0.034f, 8, S.MetalLight);
            }
            StorageModel.Part door = model.Hinge("Porta", V(0.29f, 0.49f, 0.312f), V(0f, 112f, 0f), 0.4f, 1f);
            door.kit.Block(V(-0.29f, 0f, 0.026f), V(0.58f, 0.68f, 0.09f), 0.03f, S.SlateDark);
            door.kit.Block(V(-0.29f, 0f, -0.055f), V(0.54f, 0.56f, 0.09f), 0.016f, S.MetalPlate);
            door.kit.Block(V(-0.29f, 0f, 0.066f), V(0.49f, 0.59f, 0.022f), 0.01f, S.MetalPlateDark);
            for (int i = -1; i <= 1; i += 2)
            {
                door.kit.Block(V(-0.29f, i * 0.235f, 0.085f), V(0.52f, 0.06f, 0.026f), 0.01f, S.MetalLight);
                door.kit.Studs(V(-0.5f, i * 0.235f, 0.098f), V(-0.08f, i * 0.235f, 0.098f), Vector3.forward, 4, 0.015f, S.BrassDark);
                for (int k = 0; k < 2; k++) door.kit.Rod(V(-0.55f, i * (0.09f + k * 0.11f), -0.06f), V(-0.6f, i * (0.09f + k * 0.11f), -0.06f), 0.027f, 8, S.Brass);
            }
            kit.Block(V(0f, 0.09f, 0.345f), V(0.68f, 0.08f, 0.05f), 0.012f, S.MetalDark);
            for (int i = 0; i < 6; i++) kit.Box(V(-0.26f + i * 0.104f, 0.09f, 0.372f), Quaternion.Euler(0f, 0f, -35f), V(0.045f, 0.06f, 0.004f), i % 2 == 0 ? S.Hazard : S.Black);
            door.kit.Block(V(-0.46f, 0.02f, 0.09f), V(0.13f, 0.2f, 0.034f), 0.012f, S.MetalDark);
            for (int i = 0; i < 9; i++) door.kit.Block(V(-0.495f + i % 3 * 0.035f, 0.045f - i / 3 * 0.036f, 0.109f), V(0.026f, 0.026f, 0.012f), 0.003f, S.ClothWhite);
            door.kit.Box(V(-0.46f, 0.087f, 0.109f), V(0.095f, 0.03f, 0.004f), S.Black);
            door.kit.Box(V(-0.47f, 0.087f, 0.112f), V(0.05f, 0.014f, 0.003f), S.LeafLight);
            Wheel(model, door, V(-0.22f, 0f, 0.078f), 0.13f, S.MetalPlate, S.Red);
            model.fill.Box(V(0f, 0.49f, -0.04f), V(0.55f, 0.02f, 0.4f), S.MetalPlate);
            Gold(model.fill, 0.19f, 0.52f);
            return model;
        }
    }
}
