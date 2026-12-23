using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class TornadoBuilder
    {
        const string prefabPath = AssetPaths.localPrefabs + "/Clima/Tornado.prefab";
        const string meshPath = AssetPaths.meshes + "/Clima/TornadoDestrocos.asset";
        const string screenPath = AssetPaths.meshes + "/Clima/TornadoTela.asset";
        const string materialFolder = AssetPaths.materials + "/Clima";
        const int pieceCount = 1150;

        enum Piece
        {
            Wood,
            Leaf,
            Rock,
            Sheet
        }

        sealed class Heap
        {
            public readonly List<Vector3> points = new List<Vector3>();
            public readonly List<Vector3> normals = new List<Vector3>();
            public readonly List<Vector4> seeds = new List<Vector4>();
            public readonly List<Vector4> kinds = new List<Vector4>();
            public readonly List<int> indices = new List<int>();
            public Vector4 seed;
            public Vector4 kind;

            public void Face(params Vector3[] corners)
            {
                Vector3 normal = Vector3.Cross(corners[1] - corners[0], corners[2] - corners[0]).normalized;
                int start = points.Count;
                for (int i = 0; i < corners.Length; i++)
                {
                    points.Add(corners[i]);
                    normals.Add(normal);
                    seeds.Add(seed);
                    kinds.Add(kind);
                }
                for (int i = 2; i < corners.Length; i++)
                {
                    indices.Add(start);
                    indices.Add(start + i - 1);
                    indices.Add(start + i);
                }
            }

            public void Hull(Vector3[] c)
            {
                Face(c[0], c[1], c[2], c[3]);
                Face(c[7], c[6], c[5], c[4]);
                Face(c[0], c[4], c[5], c[1]);
                Face(c[1], c[5], c[6], c[2]);
                Face(c[2], c[6], c[7], c[3]);
                Face(c[3], c[7], c[4], c[0]);
            }

            public void Box(Vector3 middle, Vector3 half, Quaternion turn, float taper = 1f, float shear = 0f)
            {
                var c = new Vector3[8];
                for (int i = 0; i < 8; i++)
                {
                    float top = i < 4 ? 1f : -1f;
                    float x = i % 4 == 0 || i % 4 == 3 ? -1f : 1f;
                    float z = i % 4 < 2 ? 1f : -1f;
                    float narrow = x > 0f ? taper : 1f;
                    c[i] = middle + turn * new Vector3(x * half.x + z * shear * half.x, top * half.y * narrow, z * half.z * narrow);
                }
                Hull(c);
            }
        }

        public static GameObject Build()
        {
            GameObject root = BuildKit.NewObject("Tornado");
            var view = root.AddComponent<TornadoView>();
            view.funnel = Layer(root, "Funil", Screen(), Create("Ilhado/Tornado", "TornadoFunil"), ShadowCastingMode.Off);
            view.debris = Layer(root, "Destrocos", Debris(), Create("Ilhado/TornadoDebris", "TornadoDestrocos"), ShadowCastingMode.Off);
            view.debris.receiveShadows = true;
            view.skins = new[]
            {
                new TornadoView.Skin { body = Tone(0.33f, 0.355f, 0.345f), dirt = Tone(0.4f, 0.345f, 0.265f), glow = Color.black, wood = Tone(0.46f, 0.32f, 0.2f), leaf = Tone(0.3f, 0.44f, 0.18f), rock = Tone(0.33f, 0.27f, 0.21f), sheet = Tone(0.6f, 0.62f, 0.64f) },
                new TornadoView.Skin { body = Tone(0.63f, 0.69f, 0.77f), dirt = Tone(0.85f, 0.9f, 0.96f), glow = Color.black, wood = Tone(0.36f, 0.27f, 0.21f), leaf = Tone(0.2f, 0.33f, 0.27f), rock = Tone(0.9f, 0.94f, 0.98f), sheet = Tone(0.68f, 0.82f, 0.92f) },
                new TornadoView.Skin { body = Tone(0.5f, 0.37f, 0.26f), dirt = Tone(0.62f, 0.46f, 0.31f), glow = new Color(1.5f, 0.4f, 0.06f, 1f), ember = 0.5f, wood = Tone(0.5f, 0.36f, 0.23f), leaf = Tone(0.55f, 0.5f, 0.24f), rock = Tone(0.72f, 0.44f, 0.27f), sheet = Tone(0.78f, 0.62f, 0.42f) }
            };
            return BuildKit.SavePrefab(root, prefabPath);
        }

        static Color Tone(float r, float g, float b) => new Color(r, g, b, 1f);

        static Material Create(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            return BuildKit.SaveAsset(new Material(shader) { name = name }, materialFolder + "/" + name + ".mat");
        }

        static MeshRenderer Layer(GameObject root, string name, Mesh mesh, Material material, ShadowCastingMode shadows)
        {
            GameObject go = BuildKit.NewObject(name, root.transform);
            MeshRenderer renderer = BuildKit.AddMesh(go, mesh, material, false);
            renderer.shadowCastingMode = shadows;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            renderer.enabled = false;
            return renderer;
        }

        static Mesh Screen()
        {
            var mesh = new Mesh { name = "TornadoTela" };
            mesh.SetVertices(new[] { new Vector3(0f, 0f, 0f), new Vector3(0f, 2f, 0f), new Vector3(2f, 0f, 0f) });
            mesh.SetTriangles(new[] { 0, 1, 2 }, 0);
            return BuildKit.SaveAsset(mesh, screenPath);
        }

        static float Next(System.Random random, float from = 0f, float to = 1f) => Mathf.Lerp(from, to, (float)random.NextDouble());

        static Mesh Debris()
        {
            var random = new System.Random(9127);
            var heap = new Heap();
            for (int k = 0; k < pieceCount; k++)
            {
                float roll = Next(random);
                Piece piece = roll < 0.34f ? Piece.Wood : roll < 0.62f ? Piece.Leaf : roll < 0.87f ? Piece.Rock : Piece.Sheet;
                float big = Mathf.Pow(Next(random), 5f);
                float size = Mathf.Lerp(0.75f, 2.6f, big);
                heap.seed = new Vector4(Next(random), Next(random), Next(random), Next(random));
                heap.kind = new Vector4((float)piece, size, Next(random, 0.05f, 0.9f), 0f);
                switch (piece)
                {
                    case Piece.Wood: Lumber(heap, random); break;
                    case Piece.Leaf: Sprig(heap, random); break;
                    case Piece.Rock: Clod(heap, random); break;
                    default: Plate(heap, random); break;
                }
            }
            var mesh = new Mesh { name = "TornadoDestrocos", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(heap.points);
            mesh.SetNormals(heap.normals);
            mesh.SetUVs(0, heap.seeds);
            mesh.SetUVs(1, heap.kinds);
            mesh.SetTriangles(heap.indices, 0);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 600f);
            return BuildKit.SaveAsset(mesh, meshPath);
        }

        static void Lumber(Heap heap, System.Random random)
        {
            float length = Next(random, 0.5f, 1.25f);
            heap.Box(Vector3.zero, new Vector3(length, Next(random, 0.025f, 0.05f), Next(random, 0.09f, 0.15f)), Quaternion.identity, Next(random, 0.55f, 1f), Next(random, -0.05f, 0.05f));
            if (Next(random) > 0.42f) return;
            float side = Next(random, -0.6f, 0.6f) * length;
            heap.Box(new Vector3(side, 0.07f, 0.12f), new Vector3(length * 0.42f, 0.03f, 0.08f), Quaternion.Euler(0f, Next(random, 55f, 115f), Next(random, -8f, 8f)), 0.8f);
        }

        static void Sprig(Heap heap, System.Random random)
        {
            int leaves = 2 + random.Next(4);
            for (int k = 0; k < leaves; k++)
            {
                Quaternion turn = Quaternion.Euler(Next(random, -50f, 50f), k * 360f / leaves + Next(random, -20f, 20f), Next(random, -30f, 30f));
                float length = Next(random, 0.22f, 0.5f);
                float width = length * Next(random, 0.26f, 0.4f);
                Vector3 stem = turn * new Vector3(0f, 0f, 0.03f);
                Vector3 tip = turn * new Vector3(0f, -length * 0.16f, length);
                Vector3 left = turn * new Vector3(-width, length * 0.07f, length * 0.5f);
                Vector3 right = turn * new Vector3(width, length * 0.07f, length * 0.5f);
                heap.Face(stem, left, tip, right);
                heap.Face(right, tip, left, stem);
            }
        }

        static void Clod(Heap heap, System.Random random)
        {
            float size = Next(random, 0.11f, 0.3f);
            var c = new Vector3[8];
            for (int i = 0; i < 8; i++)
            {
                float x = i % 4 == 0 || i % 4 == 3 ? -1f : 1f;
                float z = i % 4 < 2 ? 1f : -1f;
                c[i] = new Vector3(x * Next(random, 0.55f, 1.1f), (i < 4 ? 1f : -1f) * Next(random, 0.45f, 0.85f), z * Next(random, 0.55f, 1.1f)) * size;
            }
            heap.Hull(c);
        }

        static void Plate(Heap heap, System.Random random)
        {
            float width = Next(random, 0.3f, 0.62f);
            float length = Next(random, 0.5f, 0.95f);
            float bend = Next(random, 18f, 46f);
            const float thickness = 0.018f;
            Quaternion left = Quaternion.Euler(0f, 0f, bend);
            Quaternion right = Quaternion.Euler(0f, 0f, -bend);
            heap.Box(left * new Vector3(-width * 0.5f, 0f, 0f), new Vector3(width * 0.5f, thickness, length), left);
            heap.Box(right * new Vector3(width * 0.5f, 0f, 0f), new Vector3(width * 0.5f, thickness, length), right);
        }
    }
}
