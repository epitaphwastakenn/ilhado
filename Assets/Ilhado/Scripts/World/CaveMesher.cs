using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public sealed class CaveSurface
    {
        public readonly List<Vector3> vertices = new List<Vector3>();
        public readonly List<int> triangles = new List<int>();

        public void Clear()
        {
            vertices.Clear();
            triangles.Clear();
        }
    }

    public static class CaveMesher
    {
        const float rock = 100f;
        const float surfaceGap = 0.04f;
        const float floorGap = 0.3f;

        static readonly int[] edgeA = { 0, 2, 4, 6, 0, 1, 4, 5, 0, 1, 2, 3 };
        static readonly int[] edgeB = { 1, 3, 5, 7, 2, 3, 6, 7, 4, 5, 6, 7 };
        static readonly Vector3[] corners =
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(1f, 0f, 0f),
            new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 0f),
            new Vector3(0f, 0f, 1f),
            new Vector3(1f, 0f, 1f),
            new Vector3(0f, 1f, 1f),
            new Vector3(1f, 1f, 1f)
        };

        public static void Build(CaveLayout layout, float voxel, System.Func<float, float, float> surface, System.Func<float, float, float> floor, CaveSurface output)
        {
            output.Clear();
            float x0 = Mathf.Floor(layout.minX / voxel) * voxel - voxel;
            float z0 = Mathf.Floor(layout.minZ / voxel) * voxel - voxel;
            float y0 = Mathf.Floor(layout.minY / voxel) * voxel - voxel;
            int nx = Mathf.CeilToInt((layout.maxX - x0) / voxel) + 2;
            int ny = Mathf.CeilToInt((layout.maxY - y0) / voxel) + 2;
            int nz = Mathf.CeilToInt((layout.maxZ - z0) / voxel) + 2;
            int layer = nx * ny;
            var values = new float[layer * nz];
            Parallel.For(0, nz, k =>
            {
                var column = new CaveColumn(layout.capacity);
                float z = z0 + k * voxel;
                for (int i = 0; i < nx; i++)
                {
                    float x = x0 + i * voxel;
                    layout.Column(x, z, column);
                    float low = float.MaxValue;
                    float high = float.MinValue;
                    for (int e = 0; e < column.count; e++)
                    {
                        low = Mathf.Min(low, column.floor[e] - CaveLayout.floorDepth - 2f);
                        high = Mathf.Max(high, column.floor[e] + column.height[e] + 2.5f);
                    }
                    for (int j = 0; j < ny; j++)
                    {
                        float y = y0 + j * voxel;
                        values[k * layer + j * nx + i] = column.count == 0 || y < low || y > high ? rock : layout.Distance(column, x, y, z);
                    }
                }
            });
            int cellsX = nx - 1;
            int cellsY = ny - 1;
            int cellsZ = nz - 1;
            var cellVertex = new int[cellsX * cellsY * cellsZ];
            var clamped = new List<bool>();
            var below = new List<bool>();
            var corner = new float[8];
            for (int k = 0; k < cellsZ; k++)
            {
                for (int j = 0; j < cellsY; j++)
                {
                    for (int i = 0; i < cellsX; i++)
                    {
                        int cell = (k * cellsY + j) * cellsX + i;
                        cellVertex[cell] = -1;
                        int start = k * layer + j * nx + i;
                        corner[0] = values[start];
                        corner[1] = values[start + 1];
                        corner[2] = values[start + nx];
                        corner[3] = values[start + nx + 1];
                        corner[4] = values[start + layer];
                        corner[5] = values[start + layer + 1];
                        corner[6] = values[start + layer + nx];
                        corner[7] = values[start + layer + nx + 1];
                        int mask = 0;
                        for (int c = 0; c < 8; c++)
                        {
                            if (corner[c] < 0f) mask |= 1 << c;
                        }
                        if (mask == 0 || mask == 255) continue;
                        Vector3 sum = Vector3.zero;
                        int crossings = 0;
                        for (int e = 0; e < 12; e++)
                        {
                            float a = corner[edgeA[e]];
                            float b = corner[edgeB[e]];
                            if ((a < 0f) == (b < 0f)) continue;
                            float t = a / (a - b);
                            sum += corners[edgeA[e]] + (corners[edgeB[e]] - corners[edgeA[e]]) * t;
                            crossings++;
                        }
                        Vector3 local = sum / crossings;
                        var position = new Vector3(x0 + (i + local.x) * voxel, y0 + (j + local.y) * voxel, z0 + (k + local.z) * voxel);
                        float top = surface(position.x, position.z) - surfaceGap;
                        bool above = position.y > top;
                        if (above) position.y = top;
                        cellVertex[cell] = output.vertices.Count;
                        output.vertices.Add(position);
                        clamped.Add(above);
                        below.Add(position.y < floor(position.x, position.z) - floorGap);
                    }
                }
            }
            var quad = new int[4];
            for (int k = 0; k < nz; k++)
            {
                for (int j = 0; j < ny; j++)
                {
                    for (int i = 0; i < nx; i++)
                    {
                        int index = k * layer + j * nx + i;
                        bool air = values[index] < 0f;
                        if (i < nx - 1 && j > 0 && k > 0 && j < cellsY && k < cellsZ && air != values[index + 1] < 0f)
                        {
                            quad[0] = cellVertex[((k - 1) * cellsY + (j - 1)) * cellsX + i];
                            quad[1] = cellVertex[((k - 1) * cellsY + j) * cellsX + i];
                            quad[2] = cellVertex[(k * cellsY + j) * cellsX + i];
                            quad[3] = cellVertex[(k * cellsY + (j - 1)) * cellsX + i];
                            Emit(output, quad, new Vector3(air ? -1f : 1f, 0f, 0f), clamped, below);
                        }
                        if (j < ny - 1 && i > 0 && k > 0 && i < cellsX && k < cellsZ && air != values[index + nx] < 0f)
                        {
                            quad[0] = cellVertex[((k - 1) * cellsY + j) * cellsX + (i - 1)];
                            quad[1] = cellVertex[((k - 1) * cellsY + j) * cellsX + i];
                            quad[2] = cellVertex[(k * cellsY + j) * cellsX + i];
                            quad[3] = cellVertex[(k * cellsY + j) * cellsX + (i - 1)];
                            Emit(output, quad, new Vector3(0f, air ? -1f : 1f, 0f), clamped, below);
                        }
                        if (k < nz - 1 && i > 0 && j > 0 && i < cellsX && j < cellsY && air != values[index + layer] < 0f)
                        {
                            quad[0] = cellVertex[(k * cellsY + (j - 1)) * cellsX + (i - 1)];
                            quad[1] = cellVertex[(k * cellsY + (j - 1)) * cellsX + i];
                            quad[2] = cellVertex[(k * cellsY + j) * cellsX + i];
                            quad[3] = cellVertex[(k * cellsY + j) * cellsX + (i - 1)];
                            Emit(output, quad, new Vector3(0f, 0f, air ? -1f : 1f), clamped, below);
                        }
                    }
                }
            }
        }

        static void Emit(CaveSurface output, int[] quad, Vector3 facing, List<bool> clamped, List<bool> below)
        {
            if (quad[0] < 0 || quad[1] < 0 || quad[2] < 0 || quad[3] < 0) return;
            List<Vector3> vertices = output.vertices;
            float first = (vertices[quad[0]] - vertices[quad[2]]).sqrMagnitude;
            float second = (vertices[quad[1]] - vertices[quad[3]]).sqrMagnitude;
            if (first <= second)
            {
                Triangle(output, quad[0], quad[1], quad[2], facing, clamped, below);
                Triangle(output, quad[0], quad[2], quad[3], facing, clamped, below);
            }
            else
            {
                Triangle(output, quad[0], quad[1], quad[3], facing, clamped, below);
                Triangle(output, quad[1], quad[2], quad[3], facing, clamped, below);
            }
        }

        static void Triangle(CaveSurface output, int a, int b, int c, Vector3 facing, List<bool> clamped, List<bool> below)
        {
            if (clamped[a] && clamped[b] && clamped[c]) return;
            if (below[a] && below[b] && below[c]) return;
            List<Vector3> vertices = output.vertices;
            Vector3 normal = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
            if (normal.sqrMagnitude < 1e-8f) return;
            if (Vector3.Dot(normal, facing) < 0f)
            {
                int swap = b;
                b = c;
                c = swap;
            }
            output.triangles.Add(a);
            output.triangles.Add(b);
            output.triangles.Add(c);
        }
    }
}
