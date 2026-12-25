using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        static readonly float[] levelCells = { 0.034f, 0.078f };

        readonly Dictionary<ulong, int> clusters = new Dictionary<ulong, int>(4096);
        readonly List<MeshLodRange> ranges = new List<MeshLodRange>(3);
        int[] leaders = new int[0];
        int[] layered = new int[0];
        readonly List<int> pieceStarts = new List<int>(48);
        int layeredCount;

        void Level()
        {
            if (layered.Length < indexCount * 2) layered = new int[indexCount * 2 + 3072];
            if (leaders.Length < vertexCount) leaders = new int[positions.Length];
            System.Array.Copy(indices, layered, indexCount);
            layeredCount = indexCount;
            ranges.Clear();
            ranges.Add(new MeshLodRange((uint)0, (uint)indexCount));
            int before = indexCount;
            for (int level = 0; level < levelCells.Length; level++)
            {
                int start = layeredCount;
                Cluster(levelCells[level]);
                if (layered.Length < layeredCount + indexCount) System.Array.Resize(ref layered, layeredCount + indexCount);
                for (int i = 0; i < indexCount; i += 3)
                {
                    int a = leaders[indices[i]];
                    int b = leaders[indices[i + 1]];
                    int c = leaders[indices[i + 2]];
                    if (a == b || b == c || a == c) continue;
                    layered[layeredCount++] = a;
                    layered[layeredCount++] = b;
                    layered[layeredCount++] = c;
                }
                int count = layeredCount - start;
                if (count == 0 || count > before * 3 / 4)
                {
                    layeredCount = start;
                    break;
                }
                before = count;
                ranges.Add(new MeshLodRange((uint)start, (uint)count));
            }
        }

        void Cluster(float cell)
        {
            const int head = 3;
            clusters.Clear();
            int piece = 0;
            for (int i = 0; i < vertexCount; i++)
            {
                while (piece + 1 < pieceStarts.Count && pieceStarts[piece + 1] <= i) piece++;
                int main = i * 4;
                for (int k = main + 1; k < i * 4 + 4; k++) if (weights[k] > weights[main]) main = k;
                Vector3 spot = positions[i] / (bones[main] == head ? cell * 0.6f : cell);
                Vector3 facing = normals[i];
                ulong side = facing.z > 0.35f ? 1ul : facing.z < -0.35f ? 2ul : 0ul;
                ulong key = (ulong)(Mathf.FloorToInt(spot.x) + 512 & 1023) | (ulong)(Mathf.FloorToInt(spot.y) + 512 & 1023) << 10 | (ulong)(Mathf.FloorToInt(spot.z) + 512 & 1023) << 20 | (ulong)bones[main] << 30 | (ulong)(int)(Mathf.Repeat(uvs[i].x, 1f) * 15.99f) << 38 | (ulong)(int)(Mathf.Repeat(uvs[i].y, 1f) * 15.99f) << 42 | side << 46 | (ulong)(piece & 63) << 48;
                if (!clusters.TryGetValue(key, out int leader)) clusters.Add(key, leader = i);
                leaders[i] = leader;
            }
        }
    }
}
