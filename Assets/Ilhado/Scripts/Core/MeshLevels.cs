using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class MeshLevels
    {
        public sealed class Cut
        {
            public int[] corners;
            public int written;
            public readonly List<MeshLodRange> ranges = new List<MeshLodRange>(4);
        }

        static int Root(int[] parent, int one)
        {
            while (parent[one] != one) one = parent[one] = parent[parent[one]];
            return one;
        }

        public static Cut Drop(Vector3[] spots, int[] source, float[] sizes)
        {
            int size = spots.Length;
            int written = source.Length;
            var cut = new Cut();
            cut.ranges.Add(new MeshLodRange(0u, (uint)written));
            int slots = Mathf.NextPowerOfTwo(size * 2);
            var parent = new int[size];
            var table = new int[slots];
            for (int i = 0; i < size; i++)
            {
                parent[i] = i;
                Vector3 spot = spots[i];
                uint hash = (uint)Mathf.RoundToInt(spot.x * 500f) * 73856093u ^ (uint)Mathf.RoundToInt(spot.y * 500f) * 19349663u ^ (uint)Mathf.RoundToInt(spot.z * 500f) * 83492791u;
                int slot = (int)((hash ^ hash >> 15) & (uint)(slots - 1));
                while (table[slot] != 0 && (spots[table[slot] - 1] - spot).sqrMagnitude > 1e-7f) slot = slot + 1 & slots - 1;
                if (table[slot] == 0) table[slot] = i + 1;
                else parent[i] = Root(parent, table[slot] - 1);
            }
            for (int i = 0; i < written; i += 3)
            {
                int a = Root(parent, source[i]);
                parent[Root(parent, source[i + 1])] = a;
                parent[Root(parent, source[i + 2])] = a;
            }
            var low = (Vector3[])spots.Clone();
            var high = (Vector3[])spots.Clone();
            for (int i = 0; i < size; i++)
            {
                int root = Root(parent, i);
                low[root] = Vector3.Min(low[root], spots[i]);
                high[root] = Vector3.Max(high[root], spots[i]);
            }
            var corners = new List<int>(written * 2);
            corners.AddRange(source);
            for (int level = 0; level < sizes.Length; level++)
            {
                int start = corners.Count;
                for (int i = 0; i < written; i += 3)
                {
                    int root = Root(parent, source[i]);
                    Vector3 span = high[root] - low[root];
                    if (Mathf.Max(span.x, Mathf.Max(span.y, span.z)) < sizes[level]) continue;
                    corners.Add(source[i]);
                    corners.Add(source[i + 1]);
                    corners.Add(source[i + 2]);
                }
                int count = corners.Count - start;
                if (count == 0)
                {
                    corners.RemoveRange(start, count);
                    break;
                }
                cut.ranges.Add(new MeshLodRange((uint)start, (uint)count));
            }
            cut.corners = corners.ToArray();
            cut.written = corners.Count;
            return cut;
        }

        public static void Apply(Mesh mesh, Cut cut)
        {
            if (cut.ranges.Count < 2) return;
            Bounds bounds = mesh.bounds;
            mesh.SetTriangles(cut.corners, 0, cut.written, 0, false);
            mesh.SetSubMesh(0, new SubMeshDescriptor(0, cut.written) { bounds = bounds, firstVertex = 0, vertexCount = mesh.vertexCount }, MeshUpdateFlags.DontRecalculateBounds);
            mesh.lodCount = cut.ranges.Count;
            mesh.SetLods(cut.ranges, 0);
            mesh.bounds = bounds;
        }
    }
}
