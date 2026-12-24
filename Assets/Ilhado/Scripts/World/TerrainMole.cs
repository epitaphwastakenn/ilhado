using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        bool CaveFloor(int i, int j, out Vector3 vertex)
        {
            int index = j * verts + i;
            vertex = new Vector3(origin + i * step, heights[index], origin + j * step);
            return surfaceHeights != null && heights[index] < surfaceHeights[index] - 1f;
        }

        public void FillCaveCircle(Vector3 center, float radius, float curtain, List<Vector3> points, List<Vector2> coordinates, List<int> indices)
        {
            points.Clear();
            coordinates.Clear();
            indices.Clear();
            int minI = Mathf.Clamp(Mathf.FloorToInt((center.x - radius - origin) / step), 0, cells - 1);
            int maxI = Mathf.Clamp(Mathf.FloorToInt((center.x + radius - origin) / step), 0, cells - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((center.z - radius - origin) / step), 0, cells - 1);
            int maxJ = Mathf.Clamp(Mathf.FloorToInt((center.z + radius - origin) / step), 0, cells - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    bool a = CaveFloor(i, j, out Vector3 nearLeft);
                    bool b = CaveFloor(i + 1, j, out Vector3 nearRight);
                    bool c = CaveFloor(i + 1, j + 1, out Vector3 farRight);
                    bool d = CaveFloor(i, j + 1, out Vector3 farLeft);
                    if (a && c && b) AddFlat(nearLeft, farRight, nearRight, points, coordinates, indices);
                    if (a && d && c) AddFlat(nearLeft, farLeft, farRight, points, coordinates, indices);
                }
            }
            const int segments = 72;
            bool joined = false;
            for (int k = 0; k <= segments; k++)
            {
                float angle = k * Mathf.PI * 2f / segments;
                var rim = new Vector3(center.x + Mathf.Cos(angle) * radius, 0f, center.z + Mathf.Sin(angle) * radius);
                rim.y = GetHeight(rim.x, rim.z);
                bool inside = IsInsideCave(rim + Vector3.up * 1.2f);
                if (!inside)
                {
                    joined = false;
                    continue;
                }
                int at = points.Count;
                points.Add(rim);
                points.Add(rim + Vector3.up * curtain);
                coordinates.Add(new Vector2(1f, 0f));
                coordinates.Add(new Vector2(1f, 1f));
                if (joined)
                {
                    indices.Add(at - 2);
                    indices.Add(at - 1);
                    indices.Add(at + 1);
                    indices.Add(at - 2);
                    indices.Add(at + 1);
                    indices.Add(at);
                }
                joined = true;
            }
        }
    }
}
