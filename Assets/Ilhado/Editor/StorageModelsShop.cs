using UnityEngine;
using static Ilhado.EditorTools.StorageShapes;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class StorageModels
    {
        public static StorageModel Market()
        {
            var model = new StorageModel(0.88f, 0.52f, 0.6f);
            MeshKit kit = model.body;
            const float height = 0.5f;
            kit.Tub(V(0f, 0f, 0f), V(0.86f, height, 0.58f), 0.02f, 0.006f, S.LogEnd, S.RoofShingle);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Box(V(0f, height * 0.5f, s * 0.2905f), V(0.09f, height - 0.02f, 0.012f), S.Hay);
                kit.Box(V(s * 0.4305f, height - 0.14f, 0f), V(0.012f, 0.05f, 0.15f), S.RoofShingleDark);
                for (int i = 0; i < 2; i++)
                {
                    Vector3 mark = V(-s * 0.31f + i * 0.09f, 0.33f, s * 0.2915f);
                    kit.Box(mark + V(0f, -0.03f, 0f), V(0.022f, 0.08f, 0.011f), S.LeafDark);
                    kit.Box(mark + V(-0.012f, 0.014f, 0f), Quaternion.Euler(0f, 0f, 45f), V(0.055f, 0.02f, 0.011f), S.LeafDark);
                    kit.Box(mark + V(0.012f, 0.014f, 0f), Quaternion.Euler(0f, 0f, -45f), V(0.055f, 0.02f, 0.011f), S.LeafDark);
                }
                kit.Box(V(s * 0.24f, 0.15f, s * 0.2915f), V(0.26f, 0.13f, 0.011f), S.Paper);
                for (int i = 0; i < 6; i++) kit.Box(V(s * 0.24f - 0.09f + i * 0.034f, 0.135f, s * 0.2975f), V(0.012f + i % 3 * 0.006f, 0.07f, 0.01f), S.Black);
                kit.Box(V(s * 0.24f, 0.195f, s * 0.2975f), V(0.2f, 0.016f, 0.01f), S.LeafDark);
                StorageModel.Part side = model.Hinge(s < 0 ? "AbaEsquerda" : "AbaDireita", V(s * 0.42f, height, 0f), V(0f, 0f, -s * 128f), 0.3f, 1f);
                side.kit.Box(V(-s * 0.14f, 0.004f, 0f), V(0.28f, 0.01f, 0.555f), S.PlankLight);
                StorageModel.Part flap = model.Hinge(s < 0 ? "AbaTras" : "AbaFrente", V(0f, height, s * 0.285f), V(s * 126f, 0f, 0f), 0f, 0.7f);
                flap.kit.Box(V(0f, 0.013f, -s * 0.1415f), V(0.855f, 0.01f, 0.28f), S.LogEnd);
                flap.kit.Box(V(0f, 0.0195f, -s * 0.1415f), V(0.84f, 0.01f, 0.04f), S.Hay);
            }
            for (int i = 0; i < 6; i++) model.fill.Can(V(-0.33f + i % 3 * 0.11f, 0.3f, -0.12f + i / 3 * 0.12f), 0.05f, 0.14f, i % 3 == 0 ? S.Red : i % 3 == 1 ? S.LeafDark : S.ClothBlue);
            for (int i = 0; i < 3; i++) model.fill.Carton(V(0.07f + i * 0.075f, 0.26f, -0.12f), V(0.06f, 0.22f, 0.16f), 0f, i == 1 ? S.ClothRed : S.Hazard, i == 1 ? S.Hazard : S.ClothBrown);
            for (int i = 0; i < 4; i++) model.fill.Bottle(V(0.05f + i * 0.09f, 0.24f, 0.1f), 0.038f, 0.25f, i % 2 == 0 ? S.PlasterSky : S.LeafMid, i % 2 == 0 ? S.ClothBlue : S.Red);
            model.fill.Fold(V(-0.22f, 0.26f, 0.13f), V(0.3f, 0.09f, 0.18f), S.Paper, S.Canvas);
            model.fill.Box(V(0f, 0.22f, 0f), V(0.8f, 0.09f, 0.52f), S.RoofShingleDark);
            return model;
        }

        public static StorageModel Register()
        {
            var model = new StorageModel(0.94f, 1.16f, 0.6f);
            MeshKit kit = model.body;
            kit.Block(V(0f, 0.035f, -0.02f), V(0.86f, 0.07f, 0.48f), 0.006f, S.MetalDark);
            kit.Cabinet(V(0f, 0.06f, -0.01f), V(0.9f, 0.72f, 0.52f), 0.03f, 0.01f, S.PlankLight, S.WoodDark);
            kit.Block(V(0f, 0.8f, 0f), V(0.94f, 0.05f, 0.59f), 0.016f, S.ClothWhite);
            kit.Box(V(0f, 0.38f, -0.02f), V(0.84f, 0.02f, 0.46f), S.WoodLight);
            for (int s = -1; s <= 1; s += 2)
            {
                StorageModel.Part door = model.Hinge(s < 0 ? "PortaEsquerda" : "PortaDireita", V(s * 0.44f, 0.42f, 0.252f), V(0f, s * 114f, 0f), s < 0 ? 0.1f : 0.25f, 1f);
                float x = -s * 0.2185f;
                PanelDoor(door.kit, V(x, 0f, 0.014f), V(0.43f, 0.66f, 0.03f), 0.06f, S.WoodLight, S.TimberRed, 1);
                door.kit.Pull(V(-s * 0.39f, 0.08f, 0.028f), Vector3.up, Vector3.forward, 0.13f, 0.01f, S.MetalPlate);
            }
            kit.Block(V(0.12f, 0.845f, 0f), V(0.48f, 0.04f, 0.42f), 0.01f, S.MetalDark);
            kit.Cabinet(V(0.12f, 0.86f, 0f), V(0.46f, 0.1f, 0.4f), 0.014f, 0.006f, S.MetalPlateDark, S.Black);
            kit.Block(V(0.12f, 1.0f, -0.08f), V(0.42f, 0.09f, 0.22f), 0.02f, S.MetalPlateDark);
            kit.Block(V(0.12f, 0.985f, 0.09f), Quaternion.Euler(20f, 0f, 0f), V(0.41f, 0.035f, 0.2f), 0.01f, S.MetalLight);
            for (int i = 0; i < 15; i++) kit.Block(V(0.004f + i % 5 * 0.058f, 1.024f - i / 5 * 0.0182f, 0.045f + i / 5 * 0.05f), Quaternion.Euler(20f, 0f, 0f), V(0.044f, 0.02f, 0.036f), 0.005f, i % 5 == 4 ? i / 5 == 0 ? S.Red : S.LeafMid : S.ClothWhite);
            kit.Rod(V(0.12f, 1.03f, -0.12f), V(0.12f, 1.09f, -0.12f), 0.02f, 7, S.MetalDark);
            kit.Block(V(0.12f, 1.115f, -0.11f), Quaternion.Euler(-12f, 0f, 0f), V(0.27f, 0.09f, 0.05f), 0.012f, S.MetalDark);
            model.glow.Box(V(0.12f, 1.12f, -0.083f), Quaternion.Euler(-12f, 0f, 0f), V(0.22f, 0.05f, 0.006f), S.LeafMid);
            kit.Block(V(-0.27f, 0.85f, 0.02f), V(0.2f, 0.05f, 0.25f), 0.012f, S.MetalLight);
            kit.Block(V(-0.27f, 0.885f, 0.02f), V(0.24f, 0.022f, 0.28f), 0.008f, S.MetalPlate);
            StorageModel.Part till = model.Slide("Dinheiro", V(0.12f, 0.91f, 0f), V(0f, 0f, 0.2f), 0f, 0.6f);
            till.kit.Block(V(0f, 0f, 0.2f), V(0.43f, 0.075f, 0.024f), 0.007f, S.MetalLight);
            till.kit.Tub(V(0f, -0.034f, 0f), V(0.41f, 0.05f, 0.37f), 0.012f, 0f, S.MetalDark, S.Black);
            for (int i = 0; i < 4; i++)
            {
                if (i < 3) till.kit.Box(V(-0.1f + i * 0.1f, -0.01f, 0f), V(0.008f, 0.04f, 0.35f), S.MetalPlate);
                till.fill.Block(V(-0.15f + i * 0.1f, -0.01f, -0.03f), V(0.075f, 0.022f, 0.17f), 0.003f, i % 2 == 0 ? S.LeafMid : S.PlasterSky);
                till.fill.Prism(V(-0.15f + i * 0.1f, -0.02f, 0.11f), 0.034f, 0.03f, 0.03f, 8, i % 2 == 0 ? S.Coin : S.MetalPlate);
            }
            for (int i = 0; i < 4; i++) model.fill.Can(V(-0.33f + i * 0.11f, 0.391f, i % 2 * -0.1f), 0.045f, 0.13f, i % 2 == 0 ? S.Red : S.ClothBlue);
            model.fill.Carton(V(0.25f, 0.391f, 0f), V(0.24f, 0.18f, 0.2f), 8f, S.LogEnd, S.LeafDark);
            model.fill.Fold(V(-0.22f, 0.092f, 0f), V(0.3f, 0.14f, 0.28f), S.Paper, S.Canvas, S.Paper);
            model.fill.Carton(V(0.2f, 0.092f, 0f), V(0.32f, 0.2f, 0.28f), -4f, S.ClothKhaki, S.ClothBlue);
            return model;
        }

        public static StorageModel Office()
        {
            var model = new StorageModel(0.92f, 0.78f, 0.54f);
            MeshKit kit = model.body;
            kit.Block(V(0f, 0.03f, -0.01f), V(0.84f, 0.06f, 0.44f), 0.006f, S.MetalDark);
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * 0.2275f;
                kit.Cabinet(V(x, 0.05f, -0.02f), V(0.452f, 0.72f, 0.48f), 0.024f, 0.012f, S.MetalPlate, S.MetalDark);
                for (int row = 0; row < 3; row++)
                {
                    float slide = row == 0 ? s < 0 ? 0.3f : 0.06f : row == 1 ? s < 0 ? 0.08f : 0.24f : s < 0 ? 0.04f : 0.12f;
                    StorageModel.Part drawer = model.Slide("Gaveta" + row + (s < 0 ? "A" : "B"), V(x, 0.188f + row * 0.223f, 0f), V(0f, 0f, slide), row * 0.12f, 0.7f + row * 0.15f);
                    drawer.kit.Block(V(0f, 0f, 0.226f), V(0.405f, 0.21f, 0.03f), 0.012f, S.MechaGray);
                    drawer.kit.Block(V(0f, 0.045f, 0.244f), V(0.15f, 0.055f, 0.01f), 0.004f, S.MetalLight);
                    drawer.kit.Box(V(0f, 0.045f, 0.251f), V(0.12f, 0.034f, 0.008f), S.Paper);
                    drawer.kit.Block(V(0f, -0.035f, 0.25f), V(0.16f, 0.024f, 0.026f), 0.008f, S.MetalPlate);
                    drawer.kit.Tub(V(0f, -0.09f, -0.01f), V(0.385f, 0.14f, 0.43f), 0.014f, 0f, S.MetalLight, S.MetalDark);
                    for (int i = 0; i < 7; i++) drawer.fill.Box(V(0f, -0.006f + i % 3 * 0.008f, -0.16f + i * 0.052f), Quaternion.Euler(-7f, 0f, 0f), V(0.33f, 0.15f, 0.01f + i % 2 * 0.012f), i % 3 == 0 ? S.ClothKhaki : i % 3 == 1 ? S.Paper : S.RoofBlue);
                }
            }
            return model;
        }

        public static StorageModel Cooler()
        {
            var model = new StorageModel(0.9f, 0.52f, 0.54f);
            MeshKit kit = model.body;
            const float body = 0.42f;
            kit.Tub(V(0f, 0.02f, 0f), V(0.84f, body - 0.02f, 0.5f), 0.055f, 0.026f, S.ClothBlue, S.ClothWhite);
            kit.Block(V(0f, 0.035f, 0f), V(0.86f, 0.07f, 0.52f), 0.02f, S.ClothNavy);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.425f, 0.3f, 0f), V(0.03f, 0.07f, 0.24f), 0.012f, S.ClothWhite);
                kit.Block(V(s * 0.2f, 0.2f, 0.25f), V(0.03f, 0.2f, 0.022f), 0.008f, S.ClothNavy);
            }
            kit.Block(V(0f, 0.22f, 0.252f), V(0.26f, 0.12f, 0.01f), 0.004f, S.ClothWhite);
            Fish(kit, V(0.01f, 0.22f, 0.258f), Quaternion.Euler(90f, 0f, 0f), 0.75f, S.ClothBlue, S.ClothBlue);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -0.245f), V(-108f, 0f, 0f));
            lid.kit.Block(V(0f, 0.044f, 0.245f), V(0.88f, 0.08f, 0.53f), 0.028f, S.ClothWhite);
            lid.kit.Block(V(0f, 0.084f, 0.245f), V(0.66f, 0.014f, 0.32f), 0.006f, S.ClothBlue);
            lid.kit.Block(V(0f, 0.01f, 0.51f), V(0.12f, 0.1f, 0.024f), 0.01f, S.ClothNavy);
            for (int i = 0; i < 24; i++) model.fill.Block(V(-0.33f + i % 8 * 0.094f, 0.29f + i % 5 * 0.008f, -0.13f + i / 8 * 0.13f), Quaternion.Euler(i * 31f, i * 47f, i * 19f), Vector3.one * 0.085f, 0.014f, i % 3 == 0 ? S.ClothWhite : S.Ice);
            model.fill.Box(V(0f, 0.24f, 0f), V(0.72f, 0.09f, 0.38f), S.Ice);
            Fish(model.fill, V(-0.14f, 0.365f, 0.04f), Quaternion.Euler(0f, 18f, 0f), 1.5f, S.WolfGray, S.SlateDark);
            Fish(model.fill, V(-0.1f, 0.37f, -0.09f), Quaternion.Euler(0f, -8f, 0f), 1.35f, S.ClothOrange, S.RoofTile);
            for (int i = 0; i < 2; i++) model.fill.Bottle(V(0.22f + i * 0.1f, 0.18f, 0.03f - i * 0.1f), 0.036f, 0.22f, i == 0 ? S.LeafDark : S.ScorpionAmber, S.Hazard);
            return model;
        }

        static void Fish(MeshKit kit, Vector3 center, Quaternion rotation, float scale, S body, S fin)
        {
            Matrix4x4 frame = kit.matrix;
            kit.matrix = frame * Matrix4x4.TRS(center, rotation, Vector3.one * scale);
            kit.Blob(Vector3.zero, V(0.085f, 0.022f, 0.034f), 1, 0f, 3, body);
            kit.Box(V(-0.1f, 0f, 0.018f), Quaternion.Euler(0f, 32f, 0f), V(0.055f, 0.01f, 0.022f), fin);
            kit.Box(V(-0.1f, 0f, -0.018f), Quaternion.Euler(0f, -32f, 0f), V(0.055f, 0.01f, 0.022f), fin);
            kit.Box(V(0.055f, 0.017f, 0.006f), V(0.012f, 0.012f, 0.012f), S.Black);
            kit.matrix = frame;
        }
    }
}
