using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class CosmeticBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Cosmetics";
        const string materialFolder = AssetPaths.materials + "/Cosmetics";
        const string effectFolder = AssetPaths.localPrefabs + "/Cosmetics";
        const string libraryPath = AssetPaths.root + "/Resources/" + CosmeticLibrary.resourcePath + ".asset";

        static readonly Dictionary<UnityEngine.Object, UnityEngine.Object> kept = new Dictionary<UnityEngine.Object, UnityEngine.Object>();

        public static void Build()
        {
            PlayerCharacterBuilder.RefreshLibrary();
            BuildKit.EnsureParentFolder(libraryPath);
            var library = ScriptableObject.CreateInstance<CosmeticLibrary>();
            library.name = CosmeticLibrary.resourcePath;
            library.hats = Pieces(CosmeticSlot.Hat, CosmeticHats.names.Length, CosmeticHatModels.Build);
            library.backs = Pieces(CosmeticSlot.Back, CosmeticBacks.names.Length, CosmeticBackModels.Build);
            library.waists = Pieces(CosmeticSlot.Waist, CosmeticWaists.names.Length, CosmeticWaistModels.Build);
            library.chests = Pieces(CosmeticSlot.Chest, CosmeticChests.names.Length, CosmeticChestModels.Build);
            library.effects = new GameObject[CosmeticEffects.names.Length];
            int glows = 0;
            for (int i = 1; i < library.effects.Length; i++)
            {
                library.effects[i] = Effect(i);
                if (library.effects[i] != null) glows++;
            }
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Cosméticos: " + Count(library.hats) + " chapéus, " + Count(library.backs) + " costas, " + Count(library.waists) + " cintura, " + Count(library.chests) + " peito, " + glows + " efeitos");
        }

        static int Count(Mesh[] pieces)
        {
            int count = 0;
            for (int i = 0; i < pieces.Length; i++) if (pieces[i] != null) count++;
            return count;
        }

        static Mesh[] Pieces(CosmeticSlot slot, int count, Func<int, Mesh> build)
        {
            var pieces = new Mesh[count];
            for (int i = 1; i < count; i++)
            {
                Mesh mesh = build(i);
                if (mesh == null || mesh.vertexCount == 0) continue;
                if (AssetDatabase.Contains(mesh)) mesh = UnityEngine.Object.Instantiate(mesh);
                pieces[i] = BuildKit.SaveMesh(mesh, meshFolder + "/" + slot + i.ToString("00") + ".asset");
            }
            return pieces;
        }

        static GameObject Effect(int variant)
        {
            GameObject root = CosmeticEffectModels.Build(variant);
            kept.Clear();
            if (root == null) return null;
            if (AssetDatabase.Contains(root)) root = UnityEngine.Object.Instantiate(root);
            foreach (Light lamp in root.GetComponentsInChildren<Light>(true)) UnityEngine.Object.DestroyImmediate(lamp);
            foreach (ParticleSystem system in root.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule main = system.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            }
            foreach (Renderer part in root.GetComponentsInChildren<Renderer>(true)) Keep(part, "Efeito" + variant);
            root.SetActive(true);
            return BuildKit.SavePrefab(root, effectFolder + "/Efeito" + variant + ".prefab");
        }

        static void Keep(Renderer part, string prefix)
        {
            Material[] materials = part.sharedMaterials;
            for (int i = 0; i < materials.Length; i++) materials[i] = Keep(materials[i], prefix);
            part.sharedMaterials = materials;
            if (part is ParticleSystemRenderer particles)
            {
                particles.trailMaterial = Keep(particles.trailMaterial, prefix);
                particles.mesh = Keep(particles.mesh, prefix);
            }
            if (part.TryGetComponent(out MeshFilter filter)) filter.sharedMesh = Keep(filter.sharedMesh, prefix);
        }

        static T Known<T>(T source) where T : UnityEngine.Object => !ReferenceEquals(source, null) && kept.TryGetValue(source, out UnityEngine.Object saved) ? (T)saved : null;

        static Mesh Keep(Mesh mesh, string prefix)
        {
            Mesh known = Known(mesh);
            if (known != null) return known;
            if (mesh == null || AssetDatabase.Contains(mesh)) return mesh;
            Mesh saved = BuildKit.SaveMesh(mesh, meshFolder + "/" + prefix + "Malha" + kept.Count + ".asset");
            kept[mesh] = saved;
            return saved;
        }

        static Material Keep(Material material, string prefix)
        {
            Material known = Known(material);
            if (known != null) return known;
            if (material == null || AssetDatabase.Contains(material)) return material;
            foreach (string property in material.GetTexturePropertyNames())
            {
                Texture texture = material.GetTexture(property);
                Texture shown = Known(texture);
                if (shown == null && (texture == null || AssetDatabase.Contains(texture))) continue;
                if (shown == null)
                {
                    shown = BuildKit.SaveAsset(texture, materialFolder + "/" + prefix + "Textura" + kept.Count + ".asset");
                    kept[texture] = shown;
                }
                material.SetTexture(property, shown);
            }
            Material saved = BuildKit.SaveAsset(material, materialFolder + "/" + prefix + "Material" + kept.Count + ".mat");
            kept[material] = saved;
            return saved;
        }
    }
}
