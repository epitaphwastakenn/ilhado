using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class CavePlanes
    {
        static readonly int cellMapId = Shader.PropertyToID("_CellMap");
        static readonly int cellOriginId = Shader.PropertyToID("_CellOrigin");
        static readonly int cellCountId = Shader.PropertyToID("_CellCount");
        static readonly int facetSizeId = Shader.PropertyToID("_FacetSize");

        Vector3Int origin;
        Vector3Int count;
        Color32[] texels;

        public CavePlanes(CaveSurface surface, CavePaint paint, int triangleCount)
        {
            var sums = new Dictionary<Vector3Int, Vector3>();
            var low = new Vector3Int(int.MaxValue, int.MaxValue, int.MaxValue);
            var high = new Vector3Int(int.MinValue, int.MinValue, int.MinValue);
            for (int t = 0; t < triangleCount; t += 3)
            {
                int a = surface.triangles[t];
                int b = surface.triangles[t + 1];
                int c = surface.triangles[t + 2];
                if (paint.lights[a].z + paint.lights[b].z + paint.lights[c].z < 0.05f) continue;
                Vector3 pa = surface.vertices[a];
                Vector3 pb = surface.vertices[b];
                Vector3 pc = surface.vertices[c];
                float area = Vector3.Cross(pb - pa, pc - pa).magnitude;
                Splat(sums, (pa + pb + pc) / 3f, (surface.normals[a] + surface.normals[b] + surface.normals[c]) * area, ref low, ref high);
                Splat(sums, Vector3.Lerp(pa, (pb + pc) * 0.5f, 0.3f), surface.normals[a] * area, ref low, ref high);
                Splat(sums, Vector3.Lerp(pb, (pa + pc) * 0.5f, 0.3f), surface.normals[b] * area, ref low, ref high);
                Splat(sums, Vector3.Lerp(pc, (pa + pb) * 0.5f, 0.3f), surface.normals[c] * area, ref low, ref high);
            }
            if (sums.Count == 0) return;
            origin = low;
            count = high - low + Vector3Int.one;
            texels = new Color32[count.x * count.y * count.z];
            foreach (KeyValuePair<Vector3Int, Vector3> pair in sums)
            {
                Vector3Int at = pair.Key - low;
                Vector3 normal = pair.Value.normalized * 0.5f + Vector3.one * 0.5f;
                texels[(at.z * count.y + at.y) * count.x + at.x] = new Color(normal.x, normal.y, normal.z, 1f);
            }
        }

        static void Splat(Dictionary<Vector3Int, Vector3> sums, Vector3 point, Vector3 normal, ref Vector3Int low, ref Vector3Int high)
        {
            Vector3Int cell = CaveStone.Cell(point);
            sums.TryGetValue(cell, out Vector3 sum);
            sums[cell] = sum + normal;
            low = Vector3Int.Min(low, cell);
            high = Vector3Int.Max(high, cell);
        }

        public Material Dress(Material source, List<Object> owned)
        {
            var material = new Material(source) { name = "Caverna" };
            owned.Add(material);
            material.SetFloat(facetSizeId, CaveStone.blockSize);
            if (texels == null) return material;
            var map = new Texture3D(count.x, count.y, count.z, TextureFormat.RGBA32, false) { name = "PlanosCaverna", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            map.SetPixels32(texels);
            map.Apply(false, true);
            owned.Add(map);
            material.SetTexture(cellMapId, map);
            material.SetVector(cellOriginId, new Vector4(origin.x, origin.y, origin.z, 0f));
            material.SetVector(cellCountId, new Vector4(count.x, count.y, count.z, 1f));
            return material;
        }
    }
}
