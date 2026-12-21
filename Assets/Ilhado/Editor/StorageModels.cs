using UnityEngine;
using static Ilhado.EditorTools.StorageShapes;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class StorageModels
    {
        static readonly S[] woods = { S.PlankLight, S.WoodLight, S.LogLight, S.PlankLight, S.LogLight, S.WoodLight };

        public static StorageModel WoodCrate(float width, float height, float depth, bool kept)
        {
            var model = new StorageModel(width, height, depth);
            MeshKit kit = model.body;
            float lidHeight = 0.075f;
            float body = height - lidHeight;
            float x = width * 0.5f - 0.03f;
            float z = depth * 0.5f - 0.035f;
            const float skid = 0.05f;
            for (int s = -1; s <= 1; s += 2) kit.Block(V(s * (x - 0.1f), skid * 0.5f, 0f), V(0.1f, skid, depth - 0.09f), 0.012f, S.WoodDark);
            kit.Box(V(0f, skid + 0.033f, 0f), V(width - 0.112f, 0.024f, depth - 0.112f), S.WoodDark);
            kit.Liner(V(0f, (skid + body) * 0.5f + 0.02f, 0f), V(width - 0.15f, body - skid - 0.03f, depth - 0.16f), Vector3.up, S.WoodDark);
            int rows = height > 0.6f ? 4 : 3;
            float row = (body - skid) / rows;
            for (int i = 0; i < rows; i++)
            {
                float y = skid + row * (i + 0.5f);
                for (int s = -1; s <= 1; s += 2)
                {
                    kit.Block(V(0f, y, s * (z - 0.022f)), Quaternion.Euler(0f, 0f, (i * 3 + s) % 2 * 0.5f), V(width - 0.09f, row - 0.014f, 0.035f), 0.01f, woods[(i * 2 + s + 1) % 6]);
                    kit.Block(V(s * (x - 0.022f), y, 0f), V(0.035f, row - 0.014f, depth - 0.1f), 0.01f, woods[(i * 2 + s + 2) % 6]);
                }
            }
            for (int i = 0; i < 4; i++)
            {
                float sx = i % 2 == 0 ? -1f : 1f;
                float sz = i < 2 ? -1f : 1f;
                kit.Block(V(sx * (x - 0.03f), body * 0.5f + 0.004f, sz * z), V(0.095f, body - 0.01f, 0.034f), 0.01f, S.WoodDark);
                kit.Block(V(sx * (x + 0.012f), body * 0.5f + 0.004f, sz * (z - 0.028f)), V(0.034f, body - 0.012f, 0.085f), 0.01f, S.WoodDark);
                Bracket(kit, V(sx * (x + 0.026f), skid + 0.045f, sz * (z + 0.014f)), sx, sz, kept ? S.MetalPlate : S.MetalPlateDark);
            }
            if (!kept)
            {
                float run = width - 0.24f;
                float rise = body - skid - 0.09f;
                kit.Block(V(0f, (body + skid) * 0.5f, z - 0.002f), Quaternion.Euler(0f, 0f, Mathf.Atan2(rise, run) * Mathf.Rad2Deg), V(Mathf.Sqrt(run * run + rise * rise) + 0.03f, 0.08f, 0.024f), 0.007f, S.WoodDark);
            }
            else
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    kit.Block(V(s * 0.26f, body * 0.5f, z + 0.002f), V(0.06f, body - 0.03f, 0.02f), 0.006f, S.MetalPlateDark);
                    kit.Studs(V(s * 0.26f, 0.12f, z + 0.012f), V(s * 0.26f, body - 0.1f, z + 0.012f), Vector3.forward, 3, 0.013f, S.MetalLight);
                }
                kit.Block(V(0f, body - 0.12f, z + 0.012f), V(0.15f, 0.17f, 0.03f), 0.012f, S.MetalPlate);
                kit.Prism(V(0f, body - 0.135f, z + 0.026f), 0.02f, 0.02f, 0.012f, 8, S.Black);
                kit.Box(V(0f, body - 0.15f, z + 0.028f), V(0.012f, 0.035f, 0.006f), S.Black);
            }
            for (int s = -1; s <= 1; s += 2) Rope(kit, V(s * (x + 0.03f), body * 0.66f, 0f), s, depth * 0.17f);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -z), V(-112f, 0f, 0f));
            int boards = depth > 0.7f ? 5 : 4;
            float board = (depth + 0.01f) / boards;
            for (int i = 0; i < boards; i++) lid.kit.Block(V(0f, 0.022f, z - depth * 0.5f - 0.005f + board * (i + 0.5f)), Quaternion.Euler(0f, (i % 3 - 1) * 0.25f, 0f), V(width + 0.012f - i % 2 * 0.012f, 0.038f, board - 0.012f), 0.01f, woods[(i + 1) % 6]);
            for (int s = -1; s <= 1; s += 2)
            {
                lid.kit.Block(V(s * width * 0.33f, 0.053f, z), V(0.085f, 0.03f, depth - 0.05f), 0.009f, S.WoodDark);
                lid.kit.Studs(V(s * width * 0.33f, 0.068f, z - depth * 0.36f), V(s * width * 0.33f, 0.068f, z + depth * 0.36f), Vector3.up, 4, 0.012f, S.MetalLight);
                kit.Rod(V(s * width * 0.33f - 0.06f, body, -z - 0.022f), V(s * width * 0.33f + 0.06f, body, -z - 0.022f), 0.016f, 6, S.MetalDark);
            }
            lid.kit.Block(V(0f, 0f, depth - 0.062f), V(0.085f, 0.1f, 0.022f), 0.007f, S.MetalPlateDark);
            Straw(model.fill, V(0f, body - 0.18f, 0f), width - 0.18f, depth - 0.18f);
            float top = body - 0.15f;
            model.fill.Sack(V(-width * 0.26f, top - 0.06f, -0.05f), 0.13f, S.Canvas);
            model.fill.Can(V(0.02f, top - 0.02f, 0.1f), 0.045f, 0.12f, S.ClothRed);
            model.fill.Can(V(0.12f, top - 0.03f, 0.06f), 0.045f, 0.12f, S.LeafDark);
            model.fill.Can(V(0.04f, top - 0.03f, -0.03f), 0.045f, 0.12f, S.Hazard);
            model.fill.Bottle(V(width * 0.36f, top - 0.06f, 0.08f), 0.04f, 0.23f, S.LeafDark, S.Hazard);
            model.fill.Carton(V(width * 0.24f, top - 0.05f, -0.12f), V(0.2f, 0.14f, 0.15f), 14f, S.LogEnd, S.ClothBlue);
            return model;
        }

        static void Bracket(MeshKit kit, Vector3 corner, float sx, float sz, S swatch)
        {
            kit.Block(corner + V(-sx * 0.05f, 0f, -sz * 0.002f), V(0.12f, 0.1f, 0.018f), 0.005f, swatch);
            kit.Block(corner + V(-sx * 0.002f, 0f, -sz * 0.05f), V(0.018f, 0.1f, 0.12f), 0.005f, swatch);
        }

        static void Rope(MeshKit kit, Vector3 center, float side, float half)
        {
            Vector3 a = center + V(0f, 0.03f, -half);
            Vector3 b = center + V(side * 0.03f, -0.05f, -half * 0.55f);
            Vector3 c = center + V(side * 0.03f, -0.05f, half * 0.55f);
            Vector3 d = center + V(0f, 0.03f, half);
            kit.Rod(a, b, 0.015f, 6, S.Rope);
            kit.Rod(b, c, 0.017f, 6, S.Rope);
            kit.Rod(c, d, 0.015f, 6, S.Rope);
            kit.Blob(a, Vector3.one * 0.026f, 0, 0f, 3, S.Rope);
            kit.Blob(d, Vector3.one * 0.026f, 0, 0f, 3, S.Rope);
        }

        static void Straw(MeshKit kit, Vector3 center, float width, float depth)
        {
            kit.Blob(center, V(width * 0.52f, 0.045f, depth * 0.52f), 1, 0.12f, 23, S.HayDark);
            for (int i = 0; i < 14; i++)
            {
                float a = i * 2.4f;
                float reach = 0.2f + i % 5 * 0.16f;
                kit.Box(center + V(Mathf.Cos(a) * width * 0.48f * reach, 0.04f, Mathf.Sin(a) * depth * 0.48f * reach), Quaternion.Euler(i * 37 % 24 - 12f, i * 71f, 0f), V(0.012f, 0.01f, 0.15f), S.Hay);
            }
        }

        public static StorageModel Military()
        {
            var model = new StorageModel(1.04f, 0.5f, 0.58f);
            MeshKit kit = model.body;
            const float body = 0.38f;
            kit.Tub(V(0f, 0.03f, 0f), V(1f, body - 0.03f, 0.54f), 0.04f, 0.02f, S.ClothOlive, S.Rubber);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.36f, 0.02f, 0f), V(0.12f, 0.04f, 0.5f), 0.01f, S.MetalDark);
                for (int i = 0; i < 4; i++) kit.Block(V(-0.345f + i * 0.23f, 0.19f, s * 0.272f), V(0.05f, 0.26f, 0.024f), 0.01f, S.MossRock);
                kit.Block(V(s * 0.503f, 0.19f, 0f), V(0.022f, 0.26f, 0.34f), 0.01f, S.MossRock);
                kit.Pull(V(s * 0.512f, 0.25f, 0f), Vector3.forward, Vector3.right * s, 0.22f, 0.014f, S.MetalDark);
                for (int t = -1; t <= 1; t += 2) kit.Block(V(s * 0.4905f, 0.1905f, t * 0.255f), V(0.05f, 0.345f, 0.055f), 0.014f, S.MetalDark);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(0f, body - 0.006f, s * 0.26f), V(1.02f, 0.028f, 0.05f), 0.008f, S.MetalDark);
                kit.Block(V(s * 0.488f, body - 0.007f, 0f), V(0.04f, 0.028f, 0.5f), 0.008f, S.MetalDark);
            }
            kit.Block(V(0f, 0.2f, 0.287f), V(0.3f, 0.11f, 0.008f), 0.002f, S.Hazard);
            for (int i = 0; i < 4; i++) kit.Box(V(-0.1f + i * 0.068f, 0.2f, 0.293f), Quaternion.Euler(0f, 0f, -32f), V(0.026f, 0.1f, 0.004f), S.Black);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -0.27f), V(-108f, 0f, 0f));
            lid.kit.Block(V(0f, 0.058f, 0.27f), V(1.02f, 0.095f, 0.56f), 0.026f, S.ClothOlive);
            lid.kit.Box(V(0f, 0.0055f, 0.27f), V(0.92f, 0.004f, 0.46f), S.Rubber);
            for (int s = -1; s <= 1; s += 2)
            {
                lid.kit.Block(V(s * 0.36f, 0.108f, 0.27f), V(0.1f, 0.022f, 0.46f), 0.009f, S.MossRock);
                lid.kit.Block(V(s * 0.3f, 0.03f, 0.556f), V(0.1f, 0.07f, 0.03f), 0.01f, S.MetalPlate);
                kit.Block(V(s * 0.3f, body - 0.045f, 0.288f), V(0.075f, 0.085f, 0.026f), 0.008f, S.MetalPlateDark);
            }
            Stencil(lid.kit, V(-0.13f, 0.1115f, 0.27f), 0.085f);
            for (int i = 0; i < 3; i++) lid.kit.Box(V(0.12f, 0.109f, 0.2f + i * 0.06f), V(0.2f - i * 0.045f, 0.005f, 0.026f), S.ClothWhite);
            model.fill.Block(V(0f, 0.2f, 0f), V(0.9f, 0.1f, 0.44f), 0.01f, S.ClothBlack);
            for (int i = 0; i < 3; i++)
            {
                model.fill.Block(V(-0.36f + i * 0.09f, 0.33f, 0.09f), Quaternion.Euler(0f, 0f, 0f), V(0.055f, 0.09f, 0.2f), 0.01f, S.MetalPlateDark);
                model.fill.Cone(V(-0.36f + i * 0.09f, 0.375f, 0.13f), V(-0.36f + i * 0.09f, 0.375f, 0.19f), 0.013f, 0.004f, 6, S.Brass);
            }
            model.fill.Carton(V(-0.27f, 0.3f, -0.12f), V(0.24f, 0.1f, 0.15f), 0f, S.PaintGreen, S.Hazard);
            model.fill.Carton(V(0.1f, 0.3f, 0.095f), V(0.22f, 0.08f, 0.2f), 8f, S.ClothKhaki, S.ClothRed);
            for (int i = 0; i < 2; i++)
            {
                model.fill.Blob(V(0.3f + i * 0.09f, 0.34f, 0.1f), V(0.04f, 0.05f, 0.04f), 1, 0f, 2, S.ClothOlive);
                model.fill.Prism(V(0.3f + i * 0.09f, 0.38f, 0.1f), 0.016f, 0.016f, 0.03f, 6, S.MetalLight);
            }
            model.fill.Fold(V(0.27f, 0.3f, -0.11f), V(0.26f, 0.09f, 0.18f), S.ClothOlive, S.ClothKhaki);
            return model;
        }

        static void Stencil(MeshKit kit, Vector3 center, float radius)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 0.4f;
                Vector3 tip = center + V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * radius;
                Vector3 left = center + V(Mathf.Sin(a - 0.63f), 0f, Mathf.Cos(a - 0.63f)) * (radius * 0.42f);
                Vector3 right = center + V(Mathf.Sin(a + 0.63f), 0f, Mathf.Cos(a + 0.63f)) * (radius * 0.42f);
                kit.TriangleFacing(tip, left, right, Vector3.up, S.ClothWhite);
                kit.TriangleFacing(center, left, right, Vector3.up, S.ClothWhite);
            }
        }

        public static StorageModel Old()
        {
            var model = new StorageModel(0.94f, 0.6f, 0.6f);
            MeshKit kit = model.body;
            const float body = 0.34f;
            kit.Tub(V(0f, 0.03f, 0f), V(0.88f, body - 0.03f, 0.54f), 0.045f, 0.012f, S.WoodDark, S.RootDark);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 2; i++) kit.Block(V(0f, 0.105f + i * 0.14f, s * 0.268f), V(0.85f, 0.125f, 0.022f), 0.008f, i == 0 ? S.RoofShingleDark : S.WoodDark);
                for (int t = -1; t <= 1; t++)
                {
                    kit.Block(V(t * 0.385f, 0.18f, s * 0.283f), V(0.075f, 0.33f, 0.022f), 0.006f, S.MetalPlateDark);
                    kit.Studs(V(t * 0.385f, 0.09f, s * 0.294f), V(t * 0.385f, 0.27f, s * 0.294f), Vector3.forward * s, 3, 0.014f, S.BrassDark);
                }
                kit.Block(V(s * 0.443f, 0.18f, 0f), V(0.022f, 0.29f, 0.52f), 0.006f, S.RoofShingleDark);
                kit.Pull(V(s * 0.455f, 0.24f, 0f), Vector3.forward, Vector3.right * s, 0.16f, 0.014f, S.Rust);
                for (int t = -1; t <= 1; t += 2) kit.Block(V(s * 0.4f, 0.025f, t * 0.235f), V(0.11f, 0.05f, 0.1f), 0.014f, S.MetalPlateDark);
            }
            kit.Block(V(0f, 0.25f, 0.292f), V(0.17f, 0.19f, 0.026f), 0.012f, S.BrassDark);
            kit.Box(V(0f, 0.24f, 0.306f), V(0.022f, 0.06f, 0.008f), S.Black);
            kit.Rod(V(0f, 0.262f, 0.3f), V(0f, 0.262f, 0.31f), 0.02f, 8, S.Black);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -0.27f), V(-110f, 0f, 0f));
            Barrel(lid.kit, V(0f, 0.012f, 0.27f), 0.88f, 0.275f, 0.23f, 7, S.WoodDark, S.RoofShingleDark, S.RootDark);
            for (int t = -1; t <= 1; t++) Band(lid.kit, V(t * 0.385f, 0.012f, 0.27f), 0.086f, 0.292f, 0.246f, 7, S.MetalPlateDark, S.BrassDark);
            lid.kit.Block(V(0f, 0.045f, 0.572f), V(0.11f, 0.13f, 0.024f), 0.01f, S.Brass);
            model.fill.Block(V(0f, 0.2f, 0f), V(0.76f, 0.1f, 0.42f), 0.03f, S.Velvet);
            model.fill.Blob(V(-0.17f, 0.25f, 0f), V(0.2f, 0.09f, 0.17f), 1, 0.12f, 31, S.Coin);
            for (int i = 0; i < 12; i++) model.fill.Rod(V(-0.32f + i * 0.055f, 0.27f + i * 5 % 3 * 0.018f, -0.13f + i * 7 % 6 * 0.05f), V(-0.315f + i * 0.055f, 0.28f + i * 5 % 3 * 0.018f, -0.126f + i * 7 % 6 * 0.05f), 0.03f, 8, i % 3 == 0 ? S.Gold : S.Coin);
            model.fill.Prism(V(0.2f, 0.25f, 0.02f), 0.05f, 0.02f, 0.03f, 8, S.Gold);
            model.fill.Prism(V(0.2f, 0.28f, 0.02f), 0.018f, 0.055f, 0.1f, 8, S.Gold);
            model.fill.Rod(V(0.06f, 0.29f, -0.14f), V(0.34f, 0.29f, -0.1f), 0.026f, 8, S.Paper);
            return model;
        }

        static void Barrel(
            MeshKit kit,
            Vector3 center,
            float width,
            float depth,
            float height,
            int staves,
            S first,
            S second,
            S inside)
        {
            for (int i = 0; i < staves; i++)
            {
                Vector3 a = Arc(center, depth, height, i / (float)staves);
                Vector3 b = Arc(center, depth, height, (i + 1f) / staves);
                Vector3 normal = ((a + b) * 0.5f - center).normalized;
                kit.Block((a + b) * 0.5f - normal * 0.018f, Quaternion.LookRotation(normal, Vector3.Cross(normal, Vector3.right)), V(width, (b - a).magnitude - 0.005f, 0.036f), 0.008f, i % 2 == 0 ? first : second);
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 end = V(s * (width * 0.5f - 0.02f), 0f, 0f);
                    kit.TriangleFacing(center + end, a + end - normal * 0.02f, b + end - normal * 0.02f, V(s, 0f, 0f), first);
                    kit.TriangleFacing(center + end * 0.97f, a + end * 0.97f - normal * 0.03f, b + end * 0.97f - normal * 0.03f, V(-s, 0f, 0f), inside);
                }
            }
        }

        static void Band(
            MeshKit kit,
            Vector3 center,
            float width,
            float depth,
            float height,
            int staves,
            S swatch,
            S stud)
        {
            for (int i = 0; i < staves; i++)
            {
                Vector3 a = Arc(center, depth, height, i / (float)staves);
                Vector3 b = Arc(center, depth, height, (i + 1f) / staves);
                Vector3 normal = ((a + b) * 0.5f - center).normalized;
                kit.Block((a + b) * 0.5f - normal * 0.008f, Quaternion.LookRotation(normal, Vector3.Cross(normal, Vector3.right)), V(width, (b - a).magnitude + 0.012f, 0.022f), 0.005f, swatch);
                if (i % 2 == 0) kit.Studs((a + b) * 0.5f, (a + b) * 0.5f, normal, 1, 0.014f, stud);
            }
        }

        static Vector3 Arc(Vector3 center, float depth, float height, float t) => center + V(0f, Mathf.Sin(t * Mathf.PI) * height, -Mathf.Cos(t * Mathf.PI) * depth);

        public static StorageModel Altar()
        {
            var model = new StorageModel(0.9f, 0.6f, 0.52f);
            MeshKit kit = model.body;
            const float body = 0.34f;
            kit.Block(V(0f, 0.03f, 0f), V(0.9f, 0.06f, 0.52f), 0.014f, S.BrassDark);
            kit.Tub(V(0f, 0.05f, 0f), V(0.82f, body - 0.05f, 0.44f), 0.04f, 0.014f, S.Velvet, S.Velvet);
            kit.Block(V(0f, body - 0.02f, 0.222f), V(0.84f, 0.04f, 0.02f), 0.007f, S.Gold);
            kit.Block(V(0f, body - 0.02f, -0.222f), V(0.84f, 0.04f, 0.02f), 0.007f, S.Gold);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.412f, body - 0.02f, 0f), V(0.02f, 0.04f, 0.45f), 0.007f, S.Gold);
                for (int t = -1; t <= 1; t += 2)
                {
                    kit.Prism(V(s * 0.4f, 0.06f, t * 0.21f), 0.036f, 0.03f, 0.24f, 8, S.Gold);
                    kit.Prism(V(s * 0.4f, 0.294f, t * 0.21f), 0.046f, 0.046f, 0.053f, 8, S.Brass);
                }
                kit.Block(V(s * 0.2f, 0.18f, 0.224f), V(0.2f, 0.16f, 0.014f), 0.006f, S.Gold);
                kit.Block(V(s * 0.2f, 0.18f, 0.229f), V(0.16f, 0.12f, 0.014f), 0.005f, S.Velvet);
                model.glow.Block(V(s * 0.2f, 0.18f, 0.238f), Quaternion.Euler(0f, 0f, 45f), V(0.055f, 0.055f, 0.02f), 0.012f, S.Crystal);
            }
            kit.Block(V(0f, 0.21f, 0.234f), V(0.11f, 0.15f, 0.03f), 0.012f, S.Brass);
            kit.Box(V(0f, 0.195f, 0.251f), V(0.018f, 0.05f, 0.006f), S.Black);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -0.22f), V(-106f, 0f, 0f));
            Barrel(lid.kit, V(0f, 0.004f, 0.22f), 0.82f, 0.225f, 0.2f, 7, S.Velvet, S.Velvet, S.Velvet);
            for (int t = -1; t <= 1; t++) Band(lid.kit, V(t * 0.37f, 0.004f, 0.22f), 0.06f, 0.24f, 0.216f, 7, S.Gold, S.Brass);
            lid.kit.Block(V(0f, 0.285f, 0.22f), V(0.035f, 0.13f, 0.03f), 0.007f, S.Gold);
            lid.kit.Block(V(0f, 0.3f, 0.22f), V(0.1f, 0.032f, 0.028f), 0.007f, S.Gold);
            model.fill.Block(V(0f, 0.2f, 0f), V(0.7f, 0.1f, 0.33f), 0.03f, S.ClothWhite);
            model.fill.Prism(V(-0.16f, 0.25f, 0f), 0.055f, 0.022f, 0.035f, 8, S.Gold);
            model.fill.Prism(V(-0.16f, 0.285f, 0f), 0.02f, 0.06f, 0.11f, 8, S.Gold);
            model.fill.Rod(V(0f, 0.28f, 0.06f), V(0.28f, 0.28f, 0.03f), 0.026f, 8, S.Paper);
            model.fill.Rod(V(0.02f, 0.28f, -0.05f), V(0.27f, 0.28f, -0.07f), 0.026f, 8, S.Paper);
            model.fill.Rod(V(0.14f, 0.28f, 0.046f), V(0.17f, 0.28f, 0.044f), 0.03f, 8, S.Red);
            return model;
        }

        public static StorageModel BossChest()
        {
            var model = new StorageModel(1.8f, 1.35f, 1.1f);
            MeshKit kit = model.body;
            const float body = 0.8f;
            kit.Block(V(0f, 0.06f, 0f), V(1.86f, 0.12f, 1.16f), 0.03f, S.BrassDark);
            kit.Tub(V(0f, 0.1f, 0f), V(1.74f, body - 0.1f, 1.04f), 0.08f, 0.03f, S.Velvet, S.Velvet);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(0f, body - 0.05f, s * 0.525f), V(1.8f, 0.1f, 0.05f), 0.018f, S.Gold);
                kit.Block(V(s * 0.875f, body - 0.05f, 0f), V(0.05f, 0.1f, 1.02f), 0.018f, S.Gold);
                for (int t = -1; t <= 1; t += 2)
                {
                    kit.Block(V(s * 0.84f, 0.4f, t * 0.49f), V(0.16f, 0.74f, 0.16f), 0.035f, S.Gold);
                    kit.Block(V(s * 0.84f, 0.06f, t * 0.5f), V(0.24f, 0.13f, 0.22f), 0.03f, S.Brass);
                    kit.Block(V(s * 0.3f, 0.42f, t * 0.53f), V(0.12f, 0.62f, 0.05f), 0.016f, S.Gold);
                    kit.Studs(V(s * 0.3f, 0.2f, t * 0.556f), V(s * 0.3f, 0.6f, t * 0.556f), Vector3.forward * t, 3, 0.03f, S.BrassDark);
                    kit.Studs(V(s * 0.84f, 0.22f, t * 0.571f), V(s * 0.84f, 0.62f, t * 0.571f), Vector3.forward * t, 3, 0.03f, S.BrassDark);
                }
                kit.Pull(V(s * 0.89f, 0.46f, 0f), Vector3.forward, Vector3.right * s, 0.42f, 0.03f, S.BrassDark);
            }
            kit.Block(V(0f, 0.55f, 0.565f), V(0.36f, 0.42f, 0.07f), 0.03f, S.Brass);
            kit.Block(V(0f, 0.53f, 0.6f), V(0.26f, 0.3f, 0.03f), 0.012f, S.Gold);
            kit.Rod(V(0f, 0.55f, 0.606f), V(0f, 0.55f, 0.622f), 0.045f, 8, S.Black);
            kit.Box(V(0f, 0.48f, 0.618f), V(0.045f, 0.12f, 0.008f), S.Black);
            StorageModel.Part lid = model.Hinge("Tampa", V(0f, body, -0.55f), V(-110f, 0f, 0f));
            Barrel(lid.kit, V(0f, 0.01f, 0.55f), 1.74f, 0.53f, 0.46f, 8, S.Velvet, S.TimberRedDark, S.Velvet);
            foreach (float x in new[] { -0.84f, -0.3f, 0.3f, 0.84f }) Band(lid.kit, V(x, 0.01f, 0.55f), 0.13f, 0.565f, 0.495f, 8, S.Gold, S.BrassDark);
            lid.kit.Block(V(0f, 0.04f, 1.12f), V(0.22f, 0.24f, 0.05f), 0.02f, S.Gold);
            model.fill.Block(V(0f, 0.5f, 0f), V(1.56f, 0.06f, 0.86f), 0.02f, S.BrassDark);
            model.fill.Blob(V(-0.2f, 0.56f, 0f), V(0.55f, 0.2f, 0.36f), 1, 0.1f, 41, S.Coin);
            model.fill.Blob(V(0.42f, 0.55f, 0.04f), V(0.36f, 0.14f, 0.32f), 1, 0.12f, 42, S.Gold);
            for (int i = 0; i < 26; i++)
            {
                Vector3 coin = V(-0.68f + i * 11 % 26 * 0.053f, 0.62f + i * 5 % 4 * 0.025f, -0.33f + i * 7 % 13 * 0.053f);
                model.fill.Rod(coin, coin + V(0.006f, 0.02f, i % 3 * 0.006f - 0.006f), 0.055f, 8, i % 3 == 0 ? S.Gold : S.Coin);
            }
            return model;
        }

        public static MeshKit BossGems(bool lid)
        {
            var kit = new MeshKit();
            if (lid)
            {
                foreach (float x in new[] { -0.57f, 0f, 0.57f }) kit.Block(V(x, x == 0f ? 0.475f : 0.44f, x == 0f ? 0.6f : 0.75f), Quaternion.Euler(x == 0f ? 0f : 24f, 45f, 0f), x == 0f ? V(0.2f, 0.12f, 0.2f) : V(0.13f, 0.09f, 0.13f), 0.04f, x == 0f ? S.Xp : S.Red);
                return kit;
            }
            kit.Block(V(0f, 0.68f, 0.622f), Quaternion.Euler(0f, 0f, 45f), V(0.11f, 0.11f, 0.05f), 0.024f, S.Red);
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(s * 0.57f, 0.42f, 0.53f), Quaternion.Euler(0f, 0f, 45f), V(0.15f, 0.15f, 0.06f), 0.028f, S.Magic);
                kit.Block(V(s * 0.45f, 0.72f, 0.1f), Quaternion.Euler(20f, 30f * s, 45f), V(0.11f, 0.11f, 0.11f), 0.035f, s < 0 ? S.Crystal : S.Red);
            }
            return kit;
        }
    }
}
