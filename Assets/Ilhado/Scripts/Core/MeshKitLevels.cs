using System.Buffers;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class MeshKit
    {
        public const int leveledAbove = 1500;

        static int Root(int[] parent, int one)
        {
            while (parent[one] != one) one = parent[one] = parent[parent[one]];
            return one;
        }

        static int Level(Packed[] points, int size, ref int[] corners, int written, float[] sizes, List<MeshLodRange> ranges)
        {
            ranges.Add(new MeshLodRange((uint)0, (uint)written));
            int slots = Mathf.NextPowerOfTwo(size * 2);
            int[] parent = ArrayPool<int>.Shared.Rent(size);
            int[] table = ArrayPool<int>.Shared.Rent(slots);
            Vector3[] low = ArrayPool<Vector3>.Shared.Rent(size);
            Vector3[] high = ArrayPool<Vector3>.Shared.Rent(size);
            System.Array.Clear(table, 0, slots);
            for (int i = 0; i < size; i++)
            {
                parent[i] = i;
                Vector3 spot = points[i].position;
                uint hash = (uint)Mathf.RoundToInt(spot.x * 500f) * 73856093u ^ (uint)Mathf.RoundToInt(spot.y * 500f) * 19349663u ^ (uint)Mathf.RoundToInt(spot.z * 500f) * 83492791u;
                int slot = (int)((hash ^ hash >> 15) & (uint)(slots - 1));
                while (table[slot] != 0 && (points[table[slot] - 1].position - spot).sqrMagnitude > 1e-7f) slot = slot + 1 & slots - 1;
                if (table[slot] == 0) table[slot] = i + 1;
                else parent[i] = Root(parent, table[slot] - 1);
            }
            for (int i = 0; i < written; i += 3)
            {
                int a = Root(parent, corners[i]);
                parent[Root(parent, corners[i + 1])] = a;
                parent[Root(parent, corners[i + 2])] = a;
            }
            for (int i = 0; i < size; i++) low[i] = high[i] = points[i].position;
            for (int i = 0; i < size; i++)
            {
                int root = Root(parent, i);
                low[root] = Vector3.Min(low[root], points[i].position);
                high[root] = Vector3.Max(high[root], points[i].position);
            }
            int end = written;
            int before = written;
            for (int level = 0; level < sizes.Length; level++)
            {
                int start = end;
                if (corners.Length < end + before)
                {
                    int[] wider = ArrayPool<int>.Shared.Rent(end + before);
                    System.Array.Copy(corners, wider, end);
                    ArrayPool<int>.Shared.Return(corners);
                    corners = wider;
                }
                for (int i = 0; i < written; i += 3)
                {
                    int root = Root(parent, corners[i]);
                    Vector3 span = high[root] - low[root];
                    if (Mathf.Max(span.x, Mathf.Max(span.y, span.z)) < sizes[level]) continue;
                    corners[end++] = corners[i];
                    corners[end++] = corners[i + 1];
                    corners[end++] = corners[i + 2];
                }
                int count = end - start;
                if (count == 0 || count > before * 9 / 10)
                {
                    end = start;
                    break;
                }
                ranges.Add(new MeshLodRange((uint)start, (uint)count));
                before = count;
            }
            ArrayPool<int>.Shared.Return(parent);
            ArrayPool<int>.Shared.Return(table);
            ArrayPool<Vector3>.Shared.Return(low);
            ArrayPool<Vector3>.Shared.Return(high);
            return end;
        }
    }
}
