using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BrandingBuilder
    {
        const string folder = "Assets/Ilhado/Branding";

        public static void Run()
        {
            var full = LoadIcon("Icon");
            Assign(NamedBuildTarget.Unknown, full);
            Assign(NamedBuildTarget.Standalone, full);
            AssetDatabase.SaveAssets();
        }

        static void Assign(NamedBuildTarget target, Texture2D full)
        {
            int[] sizes = PlayerSettings.GetIconSizes(target, IconKind.Any);
            if (sizes.Length == 0) sizes = new[] { 1024 };
            var icons = new Texture2D[sizes.Length];
            for (int i = 0; i < sizes.Length; i++) icons[i] = sizes[i] > 256 ? full : LoadIcon("Icon_" + sizes[i]) ?? full;
            PlayerSettings.SetIcons(target, icons, IconKind.Any);
        }

        static Texture2D LoadIcon(string name)
        {
            string path = folder + "/" + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            if (importer.npotScale != TextureImporterNPOTScale.None || importer.mipmapEnabled || !importer.alphaIsTransparency || importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
