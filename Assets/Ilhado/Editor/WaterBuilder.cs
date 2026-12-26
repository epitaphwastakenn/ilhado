using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class WaterBuilder
    {
        const int ringCells = 96;
        const int ringCount = 8;
        const float finestCell = 0.5f;
        const string sandMaterialPath = AssetPaths.materials + "/AreiaMolhada.mat";
        const string murkMaterialPath = AssetPaths.materials + "/Submerso.mat";

        public static Material CreateSurface() => NewMaterial("Ilhado/Water", "Water");

        public static void BuildPrefab()
        {
            TunePipeline();
            GameObject root = BuildKit.NewObject("Agua");
            var system = root.AddComponent<WaterSystem>();
            system.looks = new[] { IslandLook(), TundraLook(), DesertLook(), CavernLook() };
            system.foamTexture = WaterTextures.Foam();
            system.rippleTexture = WaterTextures.Ripples();
            system.sandMaterial = BuildKit.SaveAsset(NewMaterial("Ilhado/WaterSand", "AreiaMolhada"), sandMaterialPath);
            system.surface = Plain(root, SaveRaw(RingMesh(), WorldPropBuilder.meshFolder + "/Agua.asset"), BuildKit.Load<Material>(AssetPaths.waterMaterial));
            GameObject murk = BuildKit.NewObject("Submerso", root.transform);
            Material murkMaterial = BuildKit.SaveAsset(NewMaterial("Ilhado/WaterMurk", "Submerso"), murkMaterialPath);
            system.murk = Plain(murk, SaveRaw(ScreenMesh(), WorldPropBuilder.meshFolder + "/Submerso.asset"), murkMaterial);
            WaterVfx.Configure(root);
            SeaLifeBuilder.Configure(root);
            BuildKit.SavePrefab(root, WorldPropBuilder.waterPrefabPath);
        }

        static MeshRenderer Plain(GameObject target, Mesh mesh, Material material)
        {
            MeshRenderer renderer = BuildKit.AddMesh(target, mesh, material, false);
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            return renderer;
        }

        static Material NewMaterial(string shaderName, string materialName)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado (necessário para {materialName}.mat).");
            return new Material(shader) { name = materialName, renderQueue = -1 };
        }

        static void TunePipeline()
        {
            Object asset = AssetDatabase.LoadMainAssetAtPath(AssetPaths.pipelineAsset);
            if (asset == null) return;
            var serialized = new SerializedObject(asset);
            serialized.FindProperty("m_RequireDepthTexture").boolValue = true;
            serialized.FindProperty("m_RequireOpaqueTexture").boolValue = true;
            serialized.FindProperty("m_OpaqueDownsampling").intValue = 0;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        static Mesh SaveRaw(Mesh mesh, string path)
        {
            BuildKit.EnsureParentFolder(path);
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }
            EditorUtility.CopySerialized(mesh, existing);
            existing.name = System.IO.Path.GetFileNameWithoutExtension(path);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
            return existing;
        }

        static Mesh ScreenMesh()
        {
            var mesh = new Mesh { name = "Submerso" };
            mesh.SetVertices(new List<Vector3> { Vector3.zero, new Vector3(0f, 2f, 0f), new Vector3(2f, 0f, 0f) });
            mesh.SetIndices(new[] { 0, 1, 2 }, MeshTopology.Triangles, 0, true);
            return mesh;
        }

        static Mesh RingMesh()
        {
            var vertices = new List<Vector3>();
            var sides = new List<Vector2>();
            var indices = new List<int>();
            const int half = ringCells / 2;
            for (int ring = 0; ring < ringCount; ring++)
            {
                float cell = finestCell * (1 << ring);
                int first = vertices.Count;
                for (int j = -half; j <= half; j++)
                {
                    for (int i = -half; i <= half; i++)
                    {
                        vertices.Add(new Vector3(i * cell, 0f, j * cell));
                        bool stitch = ring < ringCount - 1;
                        bool acrossX = stitch && Mathf.Abs(j) == half && (i & 1) != 0;
                        bool acrossZ = stitch && Mathf.Abs(i) == half && (j & 1) != 0;
                        sides.Add(new Vector2(acrossX ? cell : 0f, acrossZ ? cell : 0f));
                    }
                }
                for (int j = 0; j < ringCells; j++)
                {
                    for (int i = 0; i < ringCells; i++)
                    {
                        const int quarter = ringCells / 4;
                        if (ring > 0 && i >= quarter && i < quarter * 3 && j >= quarter && j < quarter * 3) continue;
                        int a = first + j * (ringCells + 1) + i;
                        int b = a + 1;
                        int d = a + ringCells + 1;
                        int c = d + 1;
                        indices.AddRange(new[] { a, d, c, a, c, b });
                    }
                }
            }
            var mesh = new Mesh { name = "Agua", indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, sides);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
            return mesh;
        }

        static WaterSwell[] Swell(float scale, float heading)
        {
            return new[] { new WaterSwell(27f, heading + 20f, 0.17f * scale), new WaterSwell(16f, heading - 25f, 0.1f * scale), new WaterSwell(9.5f, heading + 62f, 0.055f * scale), new WaterSwell(6.1f, heading - 68f, 0.032f * scale) };
        }

        static WaterLook CavernLook()
        {
            return new WaterLook
            {
                biome = Biome.Cavern,
                shallow = new Vector4(0.03f, 0.36f, 0.42f, 0.3f),
                deep = new Vector4(0.004f, 0.05f, 0.14f, 0f),
                absorb = new Vector4(0.5f, 0.085f, 0.05f, 0.16f),
                murk = new Vector4(0.012f, 0.2f, 0.32f, 0f),
                murkShape = new Vector4(0.05f, 0.04f, 0.6f, 2.8f),
                freshShallow = new Vector4(0.03f, 0.34f, 0.42f, 0f),
                freshDeep = new Vector4(0.005f, 0.06f, 0.16f, 0f),
                freshMurk = new Vector4(0.012f, 0.19f, 0.3f, 0f),
                foam = new Vector4(0.7f, 0.95f, 1f, 0.7f),
                shine = new Vector4(1.4f, 0.6f, 0.7f, 1f),
                swell = Swell(0.25f, 10f)
            };
        }

        static WaterLook IslandLook()
        {
            return new WaterLook
            {
                biome = Biome.Island,
                shallow = new Vector4(0.02f, 0.33f, 0.35f, 0.34f),
                deep = new Vector4(0.004f, 0.066f, 0.15f, 0f),
                absorb = new Vector4(0.62f, 0.1f, 0.055f, 0.21f),
                murk = new Vector4(0.014f, 0.205f, 0.345f, 0f),
                murkShape = new Vector4(0.066f, 0.05f, 0.6f, 2.6f),
                freshShallow = new Vector4(0.024f, 0.215f, 0.19f, 0f),
                freshDeep = new Vector4(0.008f, 0.07f, 0.085f, 0f),
                freshMurk = new Vector4(0.022f, 0.165f, 0.165f, 0f),
                foam = new Vector4(0.93f, 0.97f, 1f, 0.95f),
                shine = new Vector4(1.6f, 0.55f, 0.66f, 1f),
                swell = Swell(1f, 25f)
            };
        }

        static WaterLook TundraLook()
        {
            return new WaterLook
            {
                biome = Biome.Tundra,
                shallow = new Vector4(0.035f, 0.17f, 0.215f, 0.32f),
                deep = new Vector4(0.006f, 0.034f, 0.064f, 0f),
                absorb = new Vector4(0.55f, 0.17f, 0.11f, 0.26f),
                murk = new Vector4(0.026f, 0.135f, 0.205f, 0f),
                murkShape = new Vector4(0.078f, 0.06f, 0.55f, 2.2f),
                freshShallow = new Vector4(0.035f, 0.15f, 0.185f, 0f),
                freshDeep = new Vector4(0.006f, 0.032f, 0.055f, 0f),
                freshMurk = new Vector4(0.026f, 0.12f, 0.175f, 0f),
                foam = new Vector4(0.94f, 0.97f, 1f, 0.94f),
                shine = new Vector4(1.3f, 0.45f, 0.68f, 1f),
                ice = 1f,
                surfPeriod = 5f,
                surfHeight = 0.5f,
                runUp = 0.22f,
                swell = Swell(0.85f, -40f)
            };
        }

        static WaterLook DesertLook()
        {
            return new WaterLook
            {
                biome = Biome.Desert,
                shallow = new Vector4(0.022f, 0.33f, 0.285f, 0.3f),
                deep = new Vector4(0.004f, 0.088f, 0.13f, 0f),
                absorb = new Vector4(0.5f, 0.085f, 0.066f, 0.18f),
                murk = new Vector4(0.016f, 0.24f, 0.27f, 0f),
                murkShape = new Vector4(0.066f, 0.05f, 0.6f, 2.6f),
                freshShallow = new Vector4(0.024f, 0.29f, 0.235f, 0f),
                freshDeep = new Vector4(0.006f, 0.095f, 0.1f, 0f),
                freshMurk = new Vector4(0.02f, 0.21f, 0.19f, 0f),
                foam = new Vector4(0.97f, 0.97f, 0.95f, 0.94f),
                shine = new Vector4(1.6f, 0.55f, 0.64f, 1f),
                surfHeight = 0.62f,
                runUp = 0.28f,
                swell = Swell(0.8f, 70f)
            };
        }
    }
}
