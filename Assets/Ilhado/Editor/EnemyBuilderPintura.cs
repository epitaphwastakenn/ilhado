using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string paintedSkins = AssetPaths.materials + "/Fauna";

        static void PaintSkin(SkinnedMeshRenderer skin, string folder, string file, string part)
        {
            string path = BlenderModel.folder + "/" + folder + "/" + file;
            if (!File.Exists(path + ".png")) return;
            bool clear = part.StartsWith("Vidro");
            bool shines = File.Exists(path + "_luz.png");
            BuildKit.EnsureFolder(paintedSkins);
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = file + (clear ? "_Vidro" : "_Pele") };
            material.SetTexture("_BaseMap", SkinPicture(path + ".png", clear));
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Smoothness", clear ? 0.7f : folder == faunaFolder && IsSeaSkin(file) ? 0.5f : 0.2f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_EnvironmentReflections", 0f);
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            if (shines)
            {
                material.SetTexture("_EmissionMap", SkinPicture(path + "_luz.png", false));
                material.SetColor("_EmissionColor", Color.white * SkinGlow(file));
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            if (clear)
            {
                material.SetOverrideTag("RenderType", "Transparent");
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)RenderQueue.Transparent;
                skin.shadowCastingMode = ShadowCastingMode.Off;
            }
            skin.sharedMaterial = BuildKit.SaveAsset(material, paintedSkins + "/" + material.name + ".mat");
            Bounds shape = skin.sharedMesh.bounds;
            float span = Mathf.Max(shape.size.x, shape.size.y, shape.size.z);
            skin.localBounds = new Bounds(shape.center, Vector3.Max(shape.size * 1.2f, Vector3.one * span * 1.1f));
        }

        static float SkinGlow(string file) => file == "enguia_lume" ? 5f : file == "axolote_lume" || file == "besouro_geodo" || file == "caracol_musgo" ? 3.2f : file == "agua_viva" ? 2.4f : 1.7f;

        static bool IsSeaSkin(string file)
        {
            AnimalKind kind = AnimalBook.Find(file);
            return kind != null && AnimalRoster.IsSea(kind);
        }

        static Texture2D SkinPicture(string path, bool clear)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                importer = (TextureImporter)AssetImporter.GetAtPath(path);
            }
            if (importer.maxTextureSize != 2048 || importer.anisoLevel != 4 || importer.wrapMode != TextureWrapMode.Clamp || importer.alphaIsTransparency != clear)
            {
                importer.maxTextureSize = 2048;
                importer.anisoLevel = 4;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.alphaIsTransparency = clear;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
