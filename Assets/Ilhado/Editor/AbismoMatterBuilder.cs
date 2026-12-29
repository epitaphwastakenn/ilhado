using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class AbismoMatterBuilder
    {
        const string sheetFolder = BlenderModel.folder + "/MATERIA";
        const string materialPath = AssetPaths.materials + "/AbismoMateria.mat";
        const string townPath = AssetPaths.root + "/Resources/" + TownMatter.resourcePath + ".mat";
        const string sheetPath = AssetPaths.materials + "/AbismoMaterias.asset";

        public static Material Load()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            return material != null ? material : Build();
        }

        static Material Skin(string shader, string name, Texture palette, Texture sheets)
        {
            var material = new Material(Shader.Find(shader)) { name = name };
            material.SetTexture("_BaseMap", palette);
            material.SetTexture("_Detail", sheets);
            return material;
        }

        public static Material Build()
        {
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            Texture palette = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial).GetTexture("_BaseMap");
            Texture2DArray sheets = Sheets();
            Material houses = Skin("Ilhado/TownMatter", TownMatter.resourcePath, palette, sheets);
            houses.SetFloat("_Stain", 0.24f);
            houses.SetFloat("_Foot", 0.55f);
            houses.SetColor("_Damp", new Color(0.74f, 0.7f, 0.64f, 1f));
            houses.SetColor("_BaseColor", new Color(1.04f, 1.04f, 1.04f, 1f));
            BuildKit.SaveAsset(houses, townPath);
            return BuildKit.SaveAsset(Skin("Ilhado/AbismoMatter", "AbismoMateria", palette, sheets), materialPath);
        }

        static Texture2DArray Sheets()
        {
            string[] files = Directory.GetFiles(sheetFolder, "*.png");
            System.Array.Sort(files, string.CompareOrdinal);
            Texture2DArray sheets = null;
            for (int i = 0; i < files.Length; i++)
            {
                var raw = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
                raw.LoadImage(File.ReadAllBytes(files[i]));
                var sheet = new Texture2D(raw.width, raw.height, TextureFormat.RGBA32, true, true);
                sheet.SetPixels32(raw.GetPixels32());
                sheet.Apply(true, false);
                EditorUtility.CompressTexture(sheet, TextureFormat.BC7, TextureCompressionQuality.Normal);
                if (sheets == null) sheets = new Texture2DArray(sheet.width, sheet.height, files.Length, TextureFormat.BC7, true, true) { name = "AbismoMaterias", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
                for (int mip = 0; mip < sheet.mipmapCount; mip++) sheets.SetPixelData(sheet.GetPixelData<byte>(mip), mip, i);
                Object.DestroyImmediate(raw);
                Object.DestroyImmediate(sheet);
            }
            sheets.Apply(false, false);
            AssetDatabase.DeleteAsset(sheetPath);
            AssetDatabase.CreateAsset(sheets, sheetPath);
            var saved = new SerializedObject(sheets);
            saved.FindProperty("m_IsReadable").boolValue = false;
            saved.ApplyModifiedPropertiesWithoutUndo();
            return sheets;
        }

        public static void Weave(Mesh mesh, Vector3 pivot, bool fixture, bool detail, bool town)
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var plans = new List<Vector2>();
            var traits = new List<Color32>();
            mesh.GetVertices(points);
            mesh.GetNormals(normals);
            mesh.GetUVs(0, uvs);
            var triangles = new List<int>(mesh.triangles);
            for (int i = 0; i < points.Count; i++) points[i] += pivot;
            AbismoMatter.Weave(points, normals, uvs, triangles, fixture && !detail, !fixture, false, plans, traits, town);
            for (int i = 0; i < points.Count; i++) points[i] -= pivot;
            mesh.Clear();
            mesh.indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            AbismoMatter.Paint(mesh, plans, traits);
            EditorUtility.SetDirty(mesh);
        }
    }
}
