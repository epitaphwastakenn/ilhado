using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class FishingBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Pesca";

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            GameObject root = BuildKit.NewObject(FishingSystem.linePath, null, Layers.item);
            var line = root.AddComponent<FishingLine>();
            GameObject bobber = BuildKit.NewObject("Boia", root.transform, Layers.item);
            BuildKit.AddMesh(bobber, BuildKit.SaveMesh(BlenderModel.Load("PESCA/boia").Part("boia").ToMesh("Boia"), meshFolder + "/Boia.asset"), lit);
            line.bobber = bobber.transform;
            line.thread = Thread(root.transform);
            BuildKit.SavePrefab(root, AssetPaths.root + "/Resources/" + FishingSystem.linePath + ".prefab");
            AssetDatabase.SaveAssets();
        }

        public static void PoseIcon()
        {
            const float grown = 1.7f;
            BlenderPart rod = BlenderModel.Load("PESCA/vara_pesca").Part("vara");
            Quaternion tilt = Quaternion.Euler(0f, 0f, 5f);
            for (int i = 0; i < rod.points.Length; i++)
            {
                Vector3 point = rod.points[i];
                bool stick = point.y > FishingRod.bendFrom + 0.001f;
                float along = stick ? FishingRod.bendFrom * grown + (point.y - FishingRod.bendFrom) * 0.62f : point.y * grown;
                float wide = stick ? 3.4f : grown;
                rod.points[i] = tilt * new Vector3(along, -point.z * wide, -point.x * wide);
                rod.normals[i] = tilt * new Vector3(rod.normals[i].y, -rod.normals[i].z, -rod.normals[i].x);
            }
            BuildKit.SaveMesh(rod.ToMesh(FishBook.rodId + "_icone"), AssetPaths.meshes + "/Items/" + FishBook.rodId + IconBuilder.iconMeshSuffix);
        }

        static LineRenderer Thread(Transform parent)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "LinhaPesca" };
            material.SetColor("_BaseColor", new Color(0.86f, 0.9f, 0.92f, 1f));
            LineRenderer thread = BuildKit.NewObject("Linha", parent, Layers.item).AddComponent<LineRenderer>();
            thread.sharedMaterial = BuildKit.SaveAsset(material, AssetPaths.materials + "/LinhaPesca.mat");
            thread.useWorldSpace = true;
            thread.positionCount = 28;
            thread.startWidth = 0.006f;
            thread.endWidth = 0.02f;
            thread.numCapVertices = 1;
            thread.shadowCastingMode = ShadowCastingMode.Off;
            thread.receiveShadows = false;
            thread.lightProbeUsage = LightProbeUsage.Off;
            thread.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return thread;
        }
    }
}
