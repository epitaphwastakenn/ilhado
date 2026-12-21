using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const int groundBlurPasses = 4;
        const float cliffFacet = 0.6f;
        const float trenchDepth = 1.5f;
        const float softVariation = 0.14f;

        Vector3[] groundColors;
        Vector3[] groundNormals;
        Material groundMaterial;

        void BlendGround()
        {
            BuildGroundNormals();
            groundColors = new Vector3[cells * cells];
            var kinds = new byte[cells * cells];
            Color seabed = Palette.ColorOf(biome == Biome.Tundra ? Swatch.Gravel : Swatch.SandWet);
            var outside = new Vector3(seabed.r, seabed.g, seabed.b);
            Parallel.For(0, cells, j =>
            {
                for (int i = 0; i < cells; i++)
                {
                    int cell = j * cells + i;
                    byte[] source = IsCaveCell(i, j) ? lidSwatches : triangleSwatches;
                    groundColors[cell] = outside;
                    if (source[cell * 2] == byte.MaxValue) continue;
                    Color first = Palette.ColorOf((Swatch)source[cell * 2]);
                    Color second = Palette.ColorOf((Swatch)source[cell * 2 + 1]);
                    groundColors[cell] = new Vector3(first.r + second.r, first.g + second.g, first.b + second.b) * 0.5f;
                    kinds[cell] = (byte)(1 + Mathf.Min(paint[cell], (byte)200));
                }
            });
            for (int pass = 0; pass < groundBlurPasses; pass++) BlurGround(kinds, pass, true);
            BlurGround(kinds, groundBlurPasses, false);
            VaryGround(kinds);
            UploadGround();
        }

        void BlurGround(byte[] kinds, int pass, bool keepEdges)
        {
            Vector3[] source = groundColors;
            var target = new Vector3[source.Length];
            const byte arena = 1 + (byte)GroundStyle.Arena;
            Parallel.For(0, cells, j =>
            {
                for (int i = 0; i < cells; i++)
                {
                    int cell = j * cells + i;
                    byte kind = kinds[cell];
                    if (kind == 0 || (kind == arena && keepEdges && pass > 0))
                    {
                        target[cell] = source[cell];
                        continue;
                    }
                    Vector3 sum = Vector3.zero;
                    float total = 0f;
                    for (int dj = -1; dj <= 1; dj++)
                    {
                        for (int di = -1; di <= 1; di++)
                        {
                            int ni = i + di;
                            int nj = j + dj;
                            if (ni < 0 || nj < 0 || ni >= cells || nj >= cells) continue;
                            int other = nj * cells + ni;
                            if (kinds[other] == 0 || (keepEdges && kinds[other] != kind)) continue;
                            float weight = (di == 0 ? 2f : 1f) * (dj == 0 ? 2f : 1f);
                            sum += source[other] * weight;
                            total += weight;
                        }
                    }
                    target[cell] = sum / total;
                }
            });
            groundColors = target;
        }

        void VaryGround(byte[] kinds)
        {
            Parallel.For(0, cells, j =>
            {
                for (int i = 0; i < cells; i++)
                {
                    int cell = j * cells + i;
                    if (kinds[cell] == 0) continue;
                    float x = origin + (i + 0.5f) * step;
                    float z = origin + (j + 0.5f) * step;
                    float wave = paintNoise.Sample01(x * 0.05f + 7f, z * 0.05f + 31f) * 0.65f + paintNoise.Sample01(x * 0.13f + 53f, z * 0.13f + 19f) * 0.35f;
                    groundColors[cell] *= 1f + (wave - 0.5f) * softVariation;
                }
            });
        }

        void UploadGround()
        {
            var pixels = new Color32[groundColors.Length];
            for (int k = 0; k < pixels.Length; k++) pixels[k] = new Color(groundColors[k].x, groundColors[k].y, groundColors[k].z, 1f);
            var texture = new Texture2D(cells, cells, TextureFormat.RGBA32, false) { name = "CoresDoChao", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            ownedAssets.Add(texture);
            groundMaterial = new Material(terrainMaterial) { name = "Chao", mainTexture = texture };
            ownedAssets.Add(groundMaterial);
        }

        void BuildGroundNormals()
        {
            float[] source = surfaceHeights ?? heights;
            groundNormals = new Vector3[verts * verts];
            Parallel.For(0, verts, j =>
            {
                for (int i = 0; i < verts; i++) groundNormals[j * verts + i] = SlopeNormal(source, i, j);
            });
        }

        Vector3 GroundNormal(Vector3 point, Vector3 face)
        {
            float gx = Mathf.Clamp((point.x - origin) / step, 0f, cells - 0.001f);
            float gz = Mathf.Clamp((point.z - origin) / step, 0f, cells - 0.001f);
            int i = (int)gx;
            int j = (int)gz;
            int row = j * verts + i;
            Vector3 low = Vector3.Lerp(groundNormals[row], groundNormals[row + 1], gx - i);
            Vector3 high = Vector3.Lerp(groundNormals[row + verts], groundNormals[row + verts + 1], gx - i);
            float facet = Mathf.InverseLerp(0.86f, 0.6f, face.y) * cliffFacet;
            return Vector3.Lerp(Vector3.Lerp(low, high, gz - j), face, facet).normalized;
        }

        void AddTrench(Transform parent, List<Vector2Int> trench)
        {
            if (trench.Count == 0) return;
            var vertices = new List<Vector3>(trench.Count * 4);
            var normals = new List<Vector3>(trench.Count * 4);
            var uvs = new List<Vector2>(trench.Count * 4);
            var indices = new List<int>(trench.Count * 6);
            for (int k = 0; k < trench.Count; k++)
            {
                int first = vertices.Count;
                for (int corner = 0; corner < 4; corner++)
                {
                    int i = trench[k].x + (corner == 1 || corner == 2 ? 1 : 0);
                    int j = trench[k].y + (corner >= 2 ? 1 : 0);
                    Vector3 point = Vertex(i, j);
                    vertices.Add(point);
                    normals.Add(SlopeNormal(heights, i, j));
                    uvs.Add(GroundUv(point));
                }
                indices.AddRange(new[] { first, first + 2, first + 1, first, first + 3, first + 2 });
            }
            var mesh = new Mesh { name = "Entrada" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
            ownedAssets.Add(mesh);
            var holder = new GameObject("Entrada");
            holder.layer = Layers.world;
            holder.transform.SetParent(parent, false);
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = holder.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = groundMaterial;
            meshRenderer.shadowCastingMode = ShadowCastingMode.On;
        }

        Vector3 SlopeNormal(float[] source, int i, int j)
        {
            int left = Mathf.Max(0, i - 1);
            int right = Mathf.Min(verts - 1, i + 1);
            int down = Mathf.Max(0, j - 1);
            int up = Mathf.Min(verts - 1, j + 1);
            float slopeX = (source[j * verts + right] - source[j * verts + left]) / ((right - left) * step);
            float slopeZ = (source[up * verts + i] - source[down * verts + i]) / ((up - down) * step);
            return new Vector3(-slopeX, 1f, -slopeZ).normalized;
        }

        Vector2 GroundUv(Vector3 point) => new Vector2((point.x - origin) / extent, (point.z - origin) / extent);

        public bool TryGroundColorAt(float x, float z, out Color color)
        {
            color = Color.white;
            if (groundColors == null) return false;
            float gx = Mathf.Clamp((x - origin) / step - 0.5f, 0f, cells - 1.001f);
            float gz = Mathf.Clamp((z - origin) / step - 0.5f, 0f, cells - 1.001f);
            int i = (int)gx;
            int j = (int)gz;
            int row = j * cells + i;
            Vector3 low = Vector3.Lerp(groundColors[row], groundColors[row + 1], gx - i);
            Vector3 high = Vector3.Lerp(groundColors[row + cells], groundColors[row + cells + 1], gx - i);
            Vector3 mixed = Vector3.Lerp(low, high, gz - j);
            color = new Color(mixed.x, mixed.y, mixed.z, 1f);
            return true;
        }
    }
}
