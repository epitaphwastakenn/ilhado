using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static class SceneryBuilder
    {
        public const string libraryPath = AssetPaths.root + "/Resources/" + SceneryLibrary.resourcePath + ".asset";
        const string meshFolder = AssetPaths.meshes + "/Cenario";
        const string materialFolder = AssetPaths.materials + "/Fx";
        const string featureName = "Cenario";

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var library = ScriptableObject.CreateInstance<SceneryLibrary>();
            library.name = SceneryLibrary.resourcePath;
            library.clouds = Clouds();
            library.cloud = Create("Ilhado/Cloud", "Nuvem");
            library.tufts = Tufts();
            library.tuft = Create("Ilhado/Grass", "GramaViva");
            library.ground = Create("Ilhado/Ground", "ChaoVivo");
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
        }

        public static void RebuildLook()
        {
            SetupBuilder.Run();
            ArtBuilder.Run();
            FireBuilder.Run();
            Run();
            BuildTools.BuildWindows();
        }

        public static void AddFeature(string path)
        {
            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if (data == null) return;
            var feature = data.rendererFeatures.Find(found => found is SceneryFeature) as SceneryFeature;
            if (feature == null)
            {
                feature = ScriptableObject.CreateInstance<SceneryFeature>();
                feature.name = featureName;
                AssetDatabase.AddObjectToAsset(feature, data);
                AssetDatabase.SaveAssets();
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long id);
                var serialized = new SerializedObject(data);
                Append(serialized.FindProperty("m_RendererFeatures")).objectReferenceValue = feature;
                Append(serialized.FindProperty("m_RendererFeatureMap")).longValue = id;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            var defaults = ScriptableObject.CreateInstance<SceneryFeature>();
            defaults.name = featureName;
            EditorUtility.CopySerialized(defaults, feature);
            Object.DestroyImmediate(defaults);
            feature.shader = Shader.Find("Hidden/Ilhado/Scenery");
            feature.silhouette = Shader.Find("Hidden/Ilhado/Silhouette");
            if (feature.shader == null || feature.silhouette == null) Debug.LogError("[Builder] Shader do cenário não encontrado");
            EditorUtility.SetDirty(feature);
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
        }

        static SerializedProperty Append(SerializedProperty list)
        {
            list.arraySize++;
            return list.GetArrayElementAtIndex(list.arraySize - 1);
        }

        static Material Create(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            var material = new Material(shader) { name = name, enableInstancing = true };
            material.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(AssetPaths.paletteTexture));
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }

        static Mesh[] Clouds()
        {
            BlenderModel model = BlenderModel.Load("GRAFICOS/nuvens");
            var meshes = new Mesh[model.parts.Count];
            for (int i = 0; i < meshes.Length; i++) meshes[i] = BuildKit.SaveMesh(model.parts[i].ToMesh(model.parts[i].name), meshFolder + "/" + model.parts[i].name + ".asset");
            return meshes;
        }

        static Mesh[] Tufts() => new[] { Tuft("TufoFino", 7, 0.068f, 0.44f, 31, 0), Tuft("TufoCheio", 10, 0.078f, 0.66f, 47, 0), Tuft("TufoFlor", 5, 0.066f, 0.42f, 59, 2) };

        static Mesh Tuft(string name, int blades, float width, float spread, int seed, int flowers)
        {
            var random = new System.Random(seed);
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var indices = new List<int>();
            for (int i = 0; i < blades; i++)
            {
                float angle = (i + (float)random.NextDouble() * 0.7f) / blades * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                var side = new Vector3(-way.z, 0f, way.x);
                float out01 = i == 0 ? 0.12f : 0.4f + 0.6f * (float)random.NextDouble();
                float height = Mathf.Lerp(1f, 0.55f, out01) * (0.85f + 0.3f * (float)random.NextDouble());
                Vector3 foot = way * (spread * 0.42f * out01);
                Vector3 middle = foot + way * (spread * 0.16f * out01) + Vector3.up * (height * 0.55f);
                Vector3 tip = foot + way * (spread * 0.62f * out01) + Vector3.up * height;
                int first = points.Count;
                points.AddRange(new[] { foot - side * width, foot + side * width, middle + side * (width * 0.72f), middle - side * (width * 0.72f), tip });
                for (int k = 0; k < 5; k++)
                {
                    normals.Add(way);
                    uvs.Add(Vector2.zero);
                }
                indices.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3, first + 3, first + 2, first + 4 });
            }
            Swatch[] petals = { Swatch.ClothYellow, Swatch.White, Swatch.ClothPink };
            for (int i = 0; i < flowers; i++)
            {
                float angle = i * 2.4f + 0.6f;
                Vector3 head = new Vector3(Mathf.Cos(angle) * 0.2f, 0.98f + i * 0.2f, Mathf.Sin(angle) * 0.2f);
                int stem = points.Count;
                var beside = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * 0.035f;
                points.AddRange(new[] { new Vector3(head.x * 0.4f, 0f, head.z * 0.4f) - beside, new Vector3(head.x * 0.4f, 0f, head.z * 0.4f) + beside, head });
                for (int c = 0; c < 3; c++)
                {
                    normals.Add(Vector3.forward);
                    uvs.Add(Vector2.zero);
                }
                indices.AddRange(new[] { stem, stem + 1, stem + 2 });
                Vector2 uv = Palette.Uv(petals[(seed + i) % petals.Length]);
                for (int k = 0; k < 5; k++)
                {
                    float a = angle + k * Mathf.PI * 0.4f;
                    var petal = new Vector3(Mathf.Cos(a), 0.42f, Mathf.Sin(a)) * 0.13f;
                    var across = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.062f;
                    int first = points.Count;
                    points.AddRange(new[] { head, head + petal - across, head + petal + across });
                    for (int c = 0; c < 3; c++)
                    {
                        normals.Add(Vector3.up);
                        uvs.Add(uv);
                    }
                    indices.AddRange(new[] { first, first + 1, first + 2 });
                }
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/" + name + ".asset");
        }
    }
}
