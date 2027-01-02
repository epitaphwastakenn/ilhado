using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class BuildKit
    {
        public static void EnsureFolder(string folder)
        {
            folder = folder.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(folder)) return;
            int slash = folder.LastIndexOf('/');
            if (slash <= 0) return;
            EnsureFolder(folder.Substring(0, slash));
            AssetDatabase.CreateFolder(folder.Substring(0, slash), folder.Substring(slash + 1));
        }

        public static void EnsureParentFolder(string assetPath)
        {
            int slash = assetPath.Replace('\\', '/').LastIndexOf('/');
            if (slash > 0) EnsureFolder(assetPath.Substring(0, slash));
        }

        public static T Load<T>(string path) where T : Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) Debug.LogError($"[Builder] Asset não encontrado: {path}");
            return asset;
        }

        public static T SaveAsset<T>(T asset, string path) where T : Object
        {
            EnsureParentFolder(path);
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing == null)
            {
                if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(asset, path);
                return asset;
            }
            if (existing == asset)
            {
                EditorUtility.SetDirty(existing);
                return existing;
            }
            EditorUtility.CopySerialized(asset, existing);
            existing.name = Path.GetFileNameWithoutExtension(path);
            EditorUtility.SetDirty(existing);
            if (!EditorUtility.IsPersistent(asset)) Object.DestroyImmediate(asset);
            return existing;
        }

        public static Mesh SaveMesh(Mesh mesh, string path)
        {
            EnsureParentFolder(path);
            mesh.name = Path.GetFileNameWithoutExtension(path);
            if (FaceChecks.Guards(path) && FaceChecks.Close(mesh) is int closed && closed > 0) Debug.Log($"[Faces] {mesh.name}: {closed} faces fechadas");
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }
            existing.Clear();
            existing.indexFormat = mesh.indexFormat;
            existing.SetVertices(mesh.vertices);
            existing.SetNormals(mesh.normals);
            existing.SetUVs(0, mesh.uv);
            if (mesh.GetVertexAttributeDimension(UnityEngine.Rendering.VertexAttribute.TexCoord0) > 2) CopyExtra(mesh, existing, 0);
            if (mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color)) existing.SetColors(mesh.colors);
            CopyExtra(mesh, existing, 1);
            CopyExtra(mesh, existing, 2);
            existing.subMeshCount = mesh.subMeshCount;
            for (int i = 0; i < mesh.subMeshCount; i++) existing.SetTriangles(mesh.GetTriangles(i), i);
            existing.RecalculateBounds();
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
            return existing;
        }

        static void CopyExtra(Mesh from, Mesh to, int channel)
        {
            if (!from.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0 + channel)) return;
            var values = new System.Collections.Generic.List<Vector4>();
            from.GetUVs(channel, values);
            to.SetUVs(channel, values);
        }

        public static Mesh SaveMesh(MeshKit kit, string path)
        {
            return SaveMesh(kit.ToMesh(Path.GetFileNameWithoutExtension(path)), path);
        }

        public static Texture2D SavePng(Texture2D texture, string path, bool sprite, Vector4 spriteBorder)
        {
            EnsureParentFolder(path);
            File.WriteAllBytes(Path.GetFullPath(path), texture.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            if (sprite)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 1f;
                importer.spriteBorder = spriteBorder;
                var textureSettings = new TextureImporterSettings();
                importer.ReadTextureSettings(textureSettings);
                textureSettings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(textureSettings);
            }
            importer.filterMode = FilterMode.Point;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static GameObject SavePrefab(GameObject root, string path)
        {
            EnsureParentFolder(path);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path, out bool success);
            Object.DestroyImmediate(root);
            if (!success) Debug.LogError($"[Builder] Falha ao salvar prefab: {path}");
            return prefab;
        }

        public static GameObject NewObject(string name, Transform parent = null, int layer = 0)
        {
            var go = new GameObject(name);
            go.layer = layer;
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        public static MeshRenderer AddMesh(GameObject go, Mesh mesh, Material material, bool shadows = true)
        {
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = shadows;
            return renderer;
        }

        public static void SetLayerRecursively(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform child in go.transform) SetLayerRecursively(child.gameObject, layer);
        }

        public static ParticleSystem AddBurstParticles(GameObject go, Material material, int count, float lifetime, float speed, float size)
        {
            var system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = Mathf.Max(0.05f, lifetime);
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = Mathf.Max(count * 2, 8);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.1f;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return system;
        }
    }
}
