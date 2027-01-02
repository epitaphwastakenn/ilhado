using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class SeaBuilder
    {
        const string prefabs = "Assets/Resources/Mar";
        const string meshes = AssetPaths.meshes + "/Mar";

        [MenuItem("Ilhado/Construir Vida do Mar")]
        public static void Run()
        {
            WaterVfx.BuildSea(prefabs);
            Bird("gaivota", "Gaivota", 1f);
            Bird("albatroz", "Albatroz", 1.55f);
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Vida do mar: aves e efeitos prontos.");
        }

        static void Bird(string id, string prefabName, float size)
        {
            BlenderModel model = BlenderModel.Load("FAUNA/" + id);
            var lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            GameObject root = BuildKit.NewObject(prefabName);
            var made = new Dictionary<string, Transform>();
            foreach (BlenderPart part in model.parts)
            {
                var child = new GameObject(part.name);
                bool nested = made.TryGetValue(part.parent, out Transform parent);
                child.transform.SetParent(nested ? parent : root.transform, false);
                child.transform.localPosition = nested ? part.pivot - model.Part(part.parent).pivot : part.pivot;
                made[part.name] = child.transform;
                if (part.points.Length == 0) continue;
                child.AddComponent<MeshFilter>().sharedMesh = BuildKit.SaveAsset(part.ToMesh(prefabName + part.name), meshes + "/" + prefabName + part.name + ".asset");
                child.AddComponent<MeshRenderer>().sharedMaterial = lit;
            }
            root.transform.localScale = Vector3.one * size;
            var bird = root.AddComponent<SeaBird>();
            bird.body = made["corpo"];
            bird.feet = made["pes"];
            bird.folded = made["dobra"];
            bird.wings = new[] { made["asaE"], made["asaD"] };
            bird.tips = new[] { made["pontaE"], made["pontaD"] };
            bird.glides = id == "albatroz";
            BuildKit.SavePrefab(root, prefabs + "/" + prefabName + ".prefab");
        }
    }
}
