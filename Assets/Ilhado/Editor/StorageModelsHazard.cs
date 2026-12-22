using UnityEngine;
using static Ilhado.EditorTools.StorageShapes;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class StorageModels
    {
        static void Trefoil(MeshKit kit, Vector3 center, Quaternion facing, float radius, S swatch)
        {
            for (int i = 0; i < 3; i++)
            {
                float middle = 90f + i * 120f;
                for (int s = 0; s < 3; s++)
                {
                    Vector3 a = Polar(middle - 30f + s * 20f);
                    Vector3 b = Polar(middle - 10f + s * 20f);
                    kit.QuadFacing(center + facing * (a * radius), center + facing * (b * radius), center + facing * (b * radius * 0.32f), center + facing * (a * radius * 0.32f), facing * Vector3.forward, swatch);
                }
            }
            for (int s = 0; s < 6; s++) kit.TriangleFacing(center, center + facing * (Polar(s * 60f) * radius * 0.2f), center + facing * (Polar(s * 60f + 60f) * radius * 0.2f), facing * Vector3.forward, swatch);
        }

        static Vector3 Polar(float degrees) => new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), 0f);

        public static StorageModel Hazmat()
        {
            var model = new StorageModel(1.06f, 0.52f, 0.62f);
            MeshKit kit = model.body;
            const float body = 0.36f;
            kit.Tub(V(0f, 0.03f, 0f), V(1f, body - 0.03f, 0.56f), 0.05f, 0.03f, S.HazmatSuit, S.Rubber);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.34f, 0.02f, 0f), V(0.12f, 0.04f, 0.5f), 0.01f, S.Rubber);
                for (int i = 0; i < 5; i++) kit.Block(V(-0.4f + i * 0.2f, 0.18f, s * 0.283f), V(0.045f, 0.24f, 0.028f), 0.01f, S.Rubber);
                kit.Block(V(s * 0.503f, 0.18f, 0f), V(0.026f, 0.24f, 0.3f), 0.01f, S.Rubber);
                kit.Pull(V(s * 0.518f, 0.24f, 0f), Vector3.forward, Vector3.right * s, 0.2f, 0.015f, S.MetalDark);
                kit.Block(V(s * 0.26f, body - 0.05f, 0.302f), V(0.09f, 0.1f, 0.03f), 0.01f, S.MetalLight);
            }
            kit.Block(V(0f, 0.17f, 0.299f), V(0.21f, 0.2f, 0.012f), 0.004f, S.Black);
            Trefoil(kit, V(0f, 0.17f, 0.3125f), Quaternion.identity, 0.085f, S.Hazard);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -0.28f), V(-104f, 0f, 0f));
            lid.kit.Block(V(0f, 0.07f, 0.28f), V(1.02f, 0.13f, 0.58f), 0.045f, S.HazmatSuit);
            lid.kit.Box(V(0f, -0.004f, 0.28f), V(0.84f, 0.026f, 0.4f), S.Rubber);
            for (int i = 0; i < 4; i++) lid.kit.Block(V(-0.36f + i * 0.24f, 0.135f, 0.28f), V(0.05f, 0.026f, 0.5f), 0.01f, S.Rubber);
            for (int s = -1; s <= 1; s += 2) lid.kit.Block(V(s * 0.26f, 0.035f, 0.578f), V(0.085f, 0.07f, 0.026f), 0.01f, S.MetalPlate);
            Trefoil(lid.kit, V(0f, 0.1425f, 0.28f), Quaternion.Euler(-90f, 0f, 0f), 0.09f, S.Black);
            model.fill.Block(V(0f, 0.2f, 0f), V(0.88f, 0.12f, 0.44f), 0.01f, S.ClothBlack);
            for (int i = 0; i < 4; i++)
            {
                model.fill.Rod(V(-0.34f + i * 0.1f, 0.262f, -0.12f), V(-0.34f + i * 0.1f, 0.34f, -0.12f), 0.03f, 8, S.Glass);
                model.fill.Rod(V(-0.34f + i * 0.1f, 0.34f, -0.12f), V(-0.34f + i * 0.1f, 0.365f, -0.12f), 0.018f, 8, S.MetalLight);
            }
            model.fill.Block(V(0.06f, 0.285f, 0.1f), V(0.62f, 0.05f, 0.1f), 0.015f, S.MetalPlateDark);
            model.fill.Block(V(0.24f, 0.25f, 0.17f), V(0.08f, 0.04f, 0.1f), 0.01f, S.MetalPlateDark);
            model.fill.Carton(V(0.27f, 0.262f, -0.11f), V(0.22f, 0.09f, 0.16f), 6f, S.ClothOlive, S.Hazard);
            return model;
        }

        public static StorageModel Containment()
        {
            var model = new StorageModel(1.5f, 1.06f, 0.96f);
            MeshKit kit = model.body;
            const float body = 0.74f;
            kit.Block(V(0f, 0.05f, 0f), V(1.5f, 0.1f, 0.96f), 0.025f, S.MetalDark);
            kit.Tub(V(0f, 0.09f, 0f), V(1.36f, body - 0.09f, 0.82f), 0.1f, 0.05f, S.LeadGray, S.MetalDark);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int t = -1; t <= 1; t += 2)
                {
                    kit.Prism(V(s * 0.66f, 0.1f, t * 0.39f), 0.085f, 0.075f, body - 0.08f, 8, S.Hazard);
                    kit.Prism(V(s * 0.66f, body + 0.02f, t * 0.39f), 0.095f, 0.06f, 0.06f, 8, S.MetalDark);
                }
                kit.Block(V(0f, 0.44f, s * 0.418f), V(1.02f, 0.07f, 0.03f), 0.01f, S.MetalPlateDark);
                kit.Block(V(s * 0.69f, 0.44f, 0f), V(0.03f, 0.07f, 0.52f), 0.01f, S.MetalPlateDark);
                kit.Rod(V(s * 0.72f, 0.3f, -0.2f), V(s * 0.72f, 0.3f, 0.2f), 0.028f, 8, S.MetalLight);
                model.glow.Block(V(s * 0.43f, 0.24f, 0.413f), V(0.2f, 0.035f, 0.014f), 0.005f, S.ToxicGlow);
                model.glow.Block(V(s * 0.43f, 0.62f, 0.413f), V(0.2f, 0.035f, 0.014f), 0.005f, S.ToxicGlow);
            }
            kit.matrix = Matrix4x4.TRS(V(0f, 0.43f, 0.385f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(Vector3.zero, 0.235f, 0.215f, 0.075f, 14, S.MetalPlate);
            for (int i = 0; i < 8; i++) kit.Prism(new Vector3(Mathf.Cos(i * 0.7854f) * 0.2f, 0.062f, Mathf.Sin(i * 0.7854f) * 0.2f), 0.018f, 0.014f, 0.028f, 6, S.MetalDark);
            kit.matrix = Matrix4x4.identity;
            model.glow.matrix = Matrix4x4.TRS(V(0f, 0.43f, 0.455f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            model.glow.Prism(Vector3.zero, 0.16f, 0.15f, 0.014f, 14, S.ToxicLight);
            model.glow.matrix = Matrix4x4.identity;
            for (int s = -1; s <= 1; s += 2)
            {
                StorageModel.Part half = model.Slide(s < 0 ? "TampaE" : "TampaD", V(s * 0.31f, body, 0f), V(s * 0.46f, 0.05f, 0f), 0.12f, 1f);
                half.kit.Block(V(0f, 0.1f, 0f), V(0.6f, 0.17f, 0.72f), 0.05f, S.LeadGray);
                half.kit.Block(V(-s * 0.285f, 0.1f, 0f), V(0.045f, 0.186f, 0.735f), 0.012f, S.Hazard);
                half.kit.Block(V(s * 0.06f, 0.195f, 0f), V(0.32f, 0.04f, 0.44f), 0.014f, S.MetalPlateDark);
                Trefoil(half.kit, V(s * 0.06f, 0.2225f, 0f), Quaternion.Euler(-90f, 0f, 0f), 0.13f, S.Hazard);
            }
            model.fill.Block(V(0f, 0.42f, 0f), V(1.18f, 0.16f, 0.62f), 0.02f, S.Black);
            model.fill.Block(V(-0.12f, 0.55f, 0.12f), V(0.78f, 0.08f, 0.12f), 0.02f, S.MetalPlate);
            model.fill.Rod(V(-0.5f, 0.56f, 0.12f), V(0.42f, 0.56f, 0.12f), 0.03f, 8, S.MetalDark);
            model.fill.Block(V(0.16f, 0.51f, 0.2f), V(0.1f, 0.06f, 0.12f), 0.012f, S.CharLeatherDark);
            for (int i = 0; i < 4; i++)
            {
                model.fill.Rod(V(-0.42f + i * 0.16f, 0.5f, -0.16f), V(-0.42f + i * 0.16f, 0.62f, -0.16f), 0.045f, 8, S.ToxicLight);
                model.fill.Rod(V(-0.42f + i * 0.16f, 0.62f, -0.16f), V(-0.42f + i * 0.16f, 0.65f, -0.16f), 0.05f, 8, S.MetalLight);
            }
            model.fill.Carton(V(0.4f, 0.5f, -0.14f), V(0.26f, 0.12f, 0.2f), 9f, S.HazmatSuit, S.Black);
            return model;
        }
    }
}
