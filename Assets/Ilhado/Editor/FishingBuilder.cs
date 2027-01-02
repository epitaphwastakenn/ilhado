using System.Collections.Generic;
using System.IO;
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

        const string skinFolder = AssetPaths.root + "/Art/Pesca";

        public static bool IsPainted(string id) => id != FishBook.rodId && FishBook.IndexOf(id) >= 0 && File.Exists(BlenderModel.folder + "/PESCA/" + id + ".bytes");

        public static Material Skin(string id)
        {
            bool glows = id == "peixe_lume";
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = glows ? "PeixeLume" : "Peixe" };
            material.SetTexture("_BaseMap", Picture("peixes", false));
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Smoothness", id == FishBook.bootId ? 0.2f : 0.42f);
            material.SetFloat("_Metallic", 0f);
            if (glows)
            {
                material.SetTexture("_EmissionMap", Picture("peixes_luz", false));
                material.SetColor("_EmissionColor", new Color(0.35f, 1.5f, 1.65f, 1f));
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/" + (id == FishBook.bootId ? "BotaVelha" : material.name) + ".mat");
        }

        public static void Hold(ItemDefinition item, Bounds bounds)
        {
            Quaternion turn = Quaternion.Euler(-68f, 0f, 0f);
            item.holdEuler = turn.eulerAngles;
            item.holdOffset = new Vector3(0f, 0f, 0.03f) - turn * new Vector3(bounds.center.x + bounds.extents.x * 0.12f, bounds.center.y, bounds.center.z);
        }

        public static Texture2D Picture(string name, bool readable)
        {
            string path = skinFolder + "/" + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                importer = (TextureImporter)AssetImporter.GetAtPath(path);
            }
            if (importer.maxTextureSize != 4096 || importer.anisoLevel != 4 || importer.wrapMode != TextureWrapMode.Clamp || importer.isReadable != readable)
            {
                importer.maxTextureSize = 4096;
                importer.anisoLevel = 4;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.isReadable = readable;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static void Fishes()
        {
            var ids = new HashSet<string>();
            foreach (FishKind kind in FishBook.all) if (IsPainted(kind.id)) ids.Add(kind.id);
            ItemBuilder.RunOnly(ids);
            IconBuilder.Run(ids);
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
