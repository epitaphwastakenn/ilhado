using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class IconBuilder
    {
        public const int pixelsPerCell = 96;
        public const int maxSize = 512;
        public const int supersample = 4;
        public const string iconMeshSuffix = "_icone.asset";

        public static void Run() => Run(null);

        public static void Run(ICollection<string> ids)
        {
            Texture2D palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            BuildKit.EnsureFolder(AssetPaths.icons);
            int rendered = 0;
            foreach (ItemDefinition item in Items())
            {
                if (ids != null && !ids.Contains(item.id)) continue;
                if (item.mesh == null)
                {
                    Debug.LogWarning($"[Builder] Item \"{item.id}\" sem malha; ícone não gerado.");
                    continue;
                }
                Mesh posed = AssetDatabase.LoadAssetAtPath<Mesh>(AssetPaths.meshes + "/Items/" + item.id + iconMeshSuffix);
                Sprite icon = RenderIcon(posed != null ? posed : item.mesh, item.material, item.iconEuler, new Vector2Int(item.width, item.height), AssetPaths.icons + "/" + item.id + ".png", palette);
                if (icon == null) continue;
                item.icon = icon;
                EditorUtility.SetDirty(item);
                rendered++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[Builder] Ícones: {rendered}");
        }

        public static Sprite RenderIcon(Mesh mesh, Material material, Vector3 viewEuler, Vector2Int cells, string assetPath, Texture2D palette)
        {
            if (mesh == null || !mesh.isReadable) return null;
            Vector2Int size = PixelSize(cells);
            var request = new IconRequest { viewEuler = viewEuler, width = size.x, height = size.y, supersample = supersample, padding = 0.07f, lit = !IsUnlit(material), emission = IsEmissive(material) ? 0.55f : 0f };
            Color32[] pixels = Painted(material, palette) ? Fine(mesh, material, request) : IconRaster.Render(mesh.vertices, mesh.triangles, TriangleColors(mesh, material, palette), request);
            var texture = new Texture2D(size.x, size.y, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);
            return SaveSprite(png, assetPath);
        }

        public static Vector2Int PixelSize(Vector2Int cells)
        {
            int w = Mathf.Max(1, cells.x) * pixelsPerCell;
            int h = Mathf.Max(1, cells.y) * pixelsPerCell;
            float shrink = Mathf.Min(1f, maxSize / (float)Mathf.Max(w, h));
            return new Vector2Int(Mathf.Max(16, Mathf.RoundToInt(w * shrink)), Mathf.Max(16, Mathf.RoundToInt(h * shrink)));
        }

        static IEnumerable<ItemDefinition> Items()
        {
            var database = AssetDatabase.LoadAssetAtPath<ItemDatabase>(AssetPaths.itemDatabase);
            if (database != null && database.items != null && database.items.Length > 1) return database.items.Where(item => item != null);
            if (!AssetDatabase.IsValidFolder(AssetPaths.itemsFolder)) return new ItemDefinition[0];
            return AssetDatabase.FindAssets("t:ItemDefinition", new[] { AssetPaths.itemsFolder }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<ItemDefinition>).Where(item => item != null);
        }

        static bool Painted(Material material, Texture2D palette)
        {
            Texture main = material != null && material.HasProperty("_BaseMap") ? material.GetTexture("_BaseMap") : null;
            return main != null && main != palette && main.name != "Palette" && AssetDatabase.GetAssetPath(main).EndsWith(".png");
        }

        static Color32[] Fine(Mesh mesh, Material material, IconRequest request)
        {
            const int steps = 10;
            var picture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
            picture.LoadImage(File.ReadAllBytes(Path.GetFullPath(AssetDatabase.GetAssetPath(material.GetTexture("_BaseMap")))));
            Vector3[] points = System.Array.ConvertAll(mesh.vertices, point => point * 200f);
            Vector2[] uv = mesh.uv;
            int[] triangles = mesh.triangles;
            int count = triangles.Length / 3 * steps * steps;
            var vertices = new Vector3[count * 3];
            var order = new int[count * 3];
            var colors = new Color[count];
            int at = 0;
            for (int t = 0; t < triangles.Length; t += 3)
            {
                int a = triangles[t];
                int b = triangles[t + 1];
                int c = triangles[t + 2];
                Vector3 Point(int i, int j) => points[a] + (points[b] - points[a]) * (i / (float)steps) + (points[c] - points[a]) * (j / (float)steps);
                for (int i = 0; i < steps; i++)
                {
                    for (int j = 0; j < steps - i; j++)
                    {
                        for (int half = 0; half < (i + j < steps - 1 ? 2 : 1); half++)
                        {
                            float along = (i + (half == 0 ? 0.333f : 0.667f)) / steps;
                            float across = (j + (half == 0 ? 0.333f : 0.667f)) / steps;
                            Vector2 spot = uv[a] + (uv[b] - uv[a]) * along + (uv[c] - uv[a]) * across;
                            vertices[at * 3] = half == 0 ? Point(i, j) : Point(i + 1, j);
                            vertices[at * 3 + 1] = half == 0 ? Point(i + 1, j) : Point(i + 1, j + 1);
                            vertices[at * 3 + 2] = Point(i, j + 1);
                            for (int k = 0; k < 3; k++) order[at * 3 + k] = at * 3 + k;
                            colors[at++] = picture.GetPixelBilinear(spot.x, spot.y, 1);
                        }
                    }
                }
            }
            Object.DestroyImmediate(picture);
            return IconRaster.Render(vertices, order, colors, request);
        }

        static Color[] TriangleColors(Mesh mesh, Material material, Texture2D palette)
        {
            int[] triangles = mesh.triangles;
            Vector2[] uv = mesh.uv;
            var colors = new Color[triangles.Length / 3];
            Texture main = material != null && material.HasProperty("_BaseMap") ? material.GetTexture("_BaseMap") : null;
            if (main == null && material != null) main = material.mainTexture;
            Color tint = material != null && material.HasProperty("_BaseColor") ? material.GetColor("_BaseColor") : Color.white;
            bool usePalette = main == null || main == palette || main.name == "Palette";
            var readable = !usePalette ? main as Texture2D : null;
            if (readable != null && !readable.isReadable) readable = null;
            for (int t = 0; t < colors.Length; t++)
            {
                Vector2 coordinate = uv != null && uv.Length > triangles[t * 3] ? uv[triangles[t * 3]] : Vector2.zero;
                Color color = usePalette ? IconRaster.PaletteColor(coordinate) : readable != null ? readable.GetPixelBilinear(coordinate.x, coordinate.y) : Color.white;
                colors[t] = new Color(color.r * tint.r, color.g * tint.g, color.b * tint.b, 1f);
            }
            return colors;
        }

        static bool IsUnlit(Material material) => material != null && material.shader != null && material.shader.name.Contains("Unlit");

        static bool IsEmissive(Material material) => material != null && material.IsKeywordEnabled("_EMISSION");

        static Sprite SaveSprite(byte[] png, string assetPath)
        {
            BuildKit.EnsureParentFolder(assetPath);
            string fullPath = Path.GetFullPath(assetPath);
            bool unchanged = File.Exists(fullPath) && File.ReadAllBytes(fullPath).SequenceEqual(png);
            if (!unchanged) File.WriteAllBytes(fullPath, png);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            }
            else if (!unchanged)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            }
            if (importer == null)
            {
                Debug.LogWarning($"[Builder] Não foi possível importar o ícone {assetPath}");
                return null;
            }
            if (Configure(importer)) importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        static bool Configure(TextureImporter importer)
        {
            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }
            if (importer.mipmapEnabled)
            {
                importer.mipmapEnabled = false;
                changed = true;
            }
            if (importer.filterMode != FilterMode.Bilinear)
            {
                importer.filterMode = FilterMode.Bilinear;
                changed = true;
            }
            if (importer.wrapMode != TextureWrapMode.Clamp)
            {
                importer.wrapMode = TextureWrapMode.Clamp;
                changed = true;
            }
            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                changed = true;
            }
            if (importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                changed = true;
            }
            if (importer.npotScale != TextureImporterNPOTScale.None)
            {
                importer.npotScale = TextureImporterNPOTScale.None;
                changed = true;
            }
            if (importer.maxTextureSize < 1024)
            {
                importer.maxTextureSize = 1024;
                changed = true;
            }
            if (!Mathf.Approximately(importer.spritePixelsPerUnit, 100f))
            {
                importer.spritePixelsPerUnit = 100f;
                changed = true;
            }
            return changed;
        }
    }
}
