using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        readonly Dictionary<int, float> levelled = new Dictionary<int, float>();
        readonly Dictionary<Vector2, Vector3> stageSpots = new Dictionary<Vector2, Vector3>();
        RectInt levelledArea;

        public Vector3 FindStage(float reach, float level, PoiGenerator pois)
        {
            if (stageSpots.TryGetValue(new Vector2(reach, float.IsNaN(level) ? -999f : level), out Vector3 known)) return known;
            Vector3 best = Vector3.zero;
            float least = float.MaxValue;
            for (int k = 0; k < 2400; k++)
            {
                float angle = k * 2.39996f;
                float away = Mathf.Sqrt(k / 2400f) * islandRadius * 0.92f;
                var point = new Vector3(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away);
                point.y = GetHeight(point.x, point.z);
                if (point.y < seaLevel + 2f || CaveCell(point.x, point.z) >= 0) continue;
                float low = point.y;
                float high = point.y;
                float cost = 0f;
                for (int i = 0; i < 24; i++)
                {
                    float span = i % 2 == 0 ? reach : reach * 0.55f;
                    float x = point.x + Mathf.Cos(i * 0.2618f) * span;
                    float z = point.z + Mathf.Sin(i * 0.2618f) * span;
                    float height = GetHeight(x, z);
                    low = Mathf.Min(low, height);
                    high = Mathf.Max(high, height);
                    if (CaveCell(x, z) >= 0) cost += 20f;
                    if (height < seaLevel + 0.5f) cost += 6f;
                    if (hasCeiling) cost += Mathf.Max(0f, 45f - (CeilingAt(x, z) - point.y)) * 0.2f;
                }
                cost += high - low;
                if (!float.IsNaN(level)) cost += Mathf.Max(high - level, level - low);
                if (cost < least && pois.IsInsidePoi(point, reach + 8f)) cost += 40f;
                if (cost < least && roadMap != null && roadMap.Near(point.x, point.z, reach)) cost += 12f;
                if (hasCeiling && cost < least)
                {
                    Vector3 light = CavernMood.ToLight(point);
                    for (int i = 0; i < 5; i++) if (Physics.Raycast(point + new Vector3(Mathf.Cos(i * 1.2566f) * reach * 0.6f, 3f, Mathf.Sin(i * 1.2566f) * reach * 0.6f), light, 200f, Layers.groundMask, QueryTriggerInteraction.Ignore)) cost += 4f;
                }
                if (cost >= least) continue;
                least = cost;
                best = point;
            }
            stageSpots[new Vector2(reach, float.IsNaN(level) ? -999f : level)] = best;
            return best;
        }

        public void Stage(Vector3 center, float flat, float soft, System.Func<float, float, float> relief)
        {
            RectInt before = RestoreStage();
            RectInt area = GridArea(center, flat + soft);
            for (int j = area.yMin; j <= area.yMax; j++)
            {
                for (int i = area.xMin; i <= area.xMax; i++)
                {
                    float x = origin + i * step - center.x;
                    float z = origin + j * step - center.z;
                    float away = Mathf.Sqrt(x * x + z * z);
                    if (away > flat + soft) continue;
                    int index = j * verts + i;
                    levelled[index] = heights[index];
                    heights[index] = Mathf.Lerp(center.y, heights[index], TerrainShape.SmoothStep01((away - flat) / soft)) + (relief != null ? relief(x, z) : 0f);
                }
            }
            levelledArea = area;
            if (before.width > 0) Reshape(before);
            Reshape(area);
            Physics.SyncTransforms();
        }

        public void ClearStage()
        {
            RectInt before = RestoreStage();
            if (before.width == 0) return;
            Reshape(before);
            Physics.SyncTransforms();
        }

        public void Retouch(Vector3 center, float yaw, float reach, System.Func<float, float, float> change)
        {
            RectInt area = GridArea(center, reach);
            float cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
            float sin = Mathf.Sin(yaw * Mathf.Deg2Rad);
            for (int j = area.yMin; j <= area.yMax; j++)
            {
                for (int i = area.xMin; i <= area.xMax; i++)
                {
                    float x = origin + i * step - center.x;
                    float z = origin + j * step - center.z;
                    if (x * x + z * z <= reach * reach) heights[j * verts + i] += change(x * cos - z * sin, x * sin + z * cos);
                }
            }
            Reshape(area);
            Physics.SyncTransforms();
        }

        RectInt RestoreStage()
        {
            RectInt before = levelledArea;
            foreach (KeyValuePair<int, float> pair in levelled) heights[pair.Key] = pair.Value;
            levelled.Clear();
            levelledArea = default;
            return before;
        }

        RectInt GridArea(Vector3 center, float reach)
        {
            int minI = Mathf.Clamp(Mathf.FloorToInt((center.x - reach - origin) / step), 1, verts - 2);
            int maxI = Mathf.Clamp(Mathf.CeilToInt((center.x + reach - origin) / step), 1, verts - 2);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((center.z - reach - origin) / step), 1, verts - 2);
            int maxJ = Mathf.Clamp(Mathf.CeilToInt((center.z + reach - origin) / step), 1, verts - 2);
            return new RectInt(minI, minJ, maxI - minI, maxJ - minJ);
        }

        void Reshape(RectInt area)
        {
            if (terrainObject == null) return;
            for (int chunkZ = (area.yMin - 1) / chunkCells; chunkZ <= (area.yMax + 1) / chunkCells; chunkZ++)
            {
                for (int chunkX = (area.xMin - 1) / chunkCells; chunkX <= (area.xMax + 1) / chunkCells; chunkX++)
                {
                    Transform chunk = terrainObject.transform.Find("Bloco " + chunkX + "," + chunkZ);
                    if (chunk == null) continue;
                    if (chunk.TryGetComponent(out MeshFilter filter)) ReshapeSkin(filter.sharedMesh, area);
                    if (!chunk.TryGetComponent(out MeshCollider solid)) continue;
                    Mesh mesh = solid.sharedMesh;
                    Vector3[] points = mesh.vertices;
                    for (int i = 0; i < points.Length; i++) if (OnGrid(points[i], area, out int column, out int row)) points[i].y = heights[row * verts + column];
                    mesh.SetVertices(points);
                    mesh.RecalculateBounds();
                    solid.sharedMesh = null;
                    solid.sharedMesh = mesh;
                }
            }
        }

        void ReshapeSkin(Mesh mesh, RectInt area)
        {
            Vector3[] points = mesh.vertices;
            Vector3[] normals = mesh.normals;
            for (int t = 0; t + 2 < points.Length; t += 3)
            {
                bool touched = false;
                for (int c = t; c < t + 3; c++)
                {
                    if (!OnGrid(points[c], area, out int column, out int row)) continue;
                    points[c].y = heights[row * verts + column];
                    touched = true;
                }
                if (!touched) continue;
                Vector3 face = Vector3.Cross(points[t + 1] - points[t], points[t + 2] - points[t]).normalized;
                float facet = Mathf.InverseLerp(0.86f, 0.6f, face.y) * cliffFacet;
                for (int c = t; c < t + 3; c++) if (OnGrid(points[c], area, out int column, out int row)) normals[c] = Vector3.Lerp(SlopeNormal(heights, column, row), face, facet).normalized;
            }
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.RecalculateBounds();
        }

        bool OnGrid(Vector3 point, RectInt area, out int column, out int row)
        {
            column = Mathf.RoundToInt((point.x - origin) / step);
            row = Mathf.RoundToInt((point.z - origin) / step);
            if (column < area.xMin - 1 || column > area.xMax + 1 || row < area.yMin - 1 || row > area.yMax + 1) return false;
            return caveCellOwner == null || !IsCaveCell(Mathf.Min(column, cells - 1), Mathf.Min(row, cells - 1));
        }
    }
}
