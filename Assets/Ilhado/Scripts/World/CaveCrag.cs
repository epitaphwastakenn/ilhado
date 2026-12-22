using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float cragStart = 4.4f;
        const float cragSpread = 10.5f;
        const float cragRise = 1.7f;
        const float cragCover = 3.6f;
        const float rampLength = 17f;
        const float rampShoulder = 5f;

        void RaiseCrags()
        {
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                CaveLayout layout = caveLayouts[c];
                for (int m = 0; m < layout.mouths.Count; m++)
                {
                    LayRamp(layout, m);
                    RaiseCrag(layout, m);
                }
            }
        }

        void LayRamp(CaveLayout layout, int index)
        {
            CaveMouth mouth = layout.mouths[index];
            CaveTunnel tunnel = layout.tunnels[mouth.tunnel];
            int start = 0;
            while (start < 2 && GetHeight(tunnel.points[start].x, tunnel.points[start].z) < tunnel.points[start].y - 0.25f) start++;
            var path = new List<Vector3>();
            for (int k = start; k >= 0; k--) path.Add(tunnel.points[k]);
            Vector2 way = -tunnel.Direction(0);
            Vector3 foot = tunnel.points[0];
            for (float reach = 1.5f; reach <= rampLength; reach += 1.5f) path.Add(new Vector3(foot.x + way.x * reach, foot.y, foot.z + way.y * reach));
            float top = path[0].y;
            float travelled = 0f;
            float fall = float.MaxValue;
            float length = 0f;
            for (int k = 1; k < path.Count; k++)
            {
                travelled += new Vector2(path[k].x - path[k - 1].x, path[k].z - path[k - 1].z).magnitude;
                if (travelled < 6f) continue;
                float slope = (top - GetHeight(path[k].x, path[k].z)) / travelled;
                if (slope >= fall) continue;
                fall = slope;
                length = travelled;
            }
            if (length <= 0f) return;
            fall = Mathf.Max(fall, -0.12f);
            float wide = mouth.halfWidth * 0.75f;
            float around = wide + rampShoulder + step;
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float minZ = float.MaxValue;
            float maxZ = float.MinValue;
            for (int k = 0; k < path.Count; k++)
            {
                minX = Mathf.Min(minX, path[k].x - around);
                maxX = Mathf.Max(maxX, path[k].x + around);
                minZ = Mathf.Min(minZ, path[k].z - around);
                maxZ = Mathf.Max(maxZ, path[k].z + around);
            }
            int i0 = Mathf.Clamp(Mathf.FloorToInt((minX - origin) / step), 0, verts - 1);
            int i1 = Mathf.Clamp(Mathf.CeilToInt((maxX - origin) / step), 0, verts - 1);
            int j0 = Mathf.Clamp(Mathf.FloorToInt((minZ - origin) / step), 0, verts - 1);
            int j1 = Mathf.Clamp(Mathf.CeilToInt((maxZ - origin) / step), 0, verts - 1);
            for (int j = j0; j <= j1; j++)
            {
                for (int i = i0; i <= i1; i++)
                {
                    float x = origin + i * step;
                    float z = origin + j * step;
                    float best = float.MaxValue;
                    float along = 0f;
                    float passed = 0f;
                    for (int k = 0; k + 1 < path.Count; k++)
                    {
                        var segment = new Vector2(path[k + 1].x - path[k].x, path[k + 1].z - path[k].z);
                        var offset = new Vector2(x - path[k].x, z - path[k].z);
                        float size = segment.magnitude;
                        float t = size > 0.001f ? Mathf.Clamp01(Vector2.Dot(offset, segment) / (size * size)) : 0f;
                        float distance = (offset - segment * t).magnitude;
                        if (distance < best)
                        {
                            best = distance;
                            along = passed + t * size;
                        }
                        passed += size;
                    }
                    float weight = Ramp(wide + rampShoulder, wide, best) * Ramp(length + 2f, length - 1f, along);
                    if (weight <= 0f) continue;
                    weight *= Ramp(0f, 4f, cavePlanner.RoomAround(x, z));
                    int v = j * verts + i;
                    heights[v] = Mathf.Lerp(heights[v], top - 0.05f - fall * Mathf.Min(along, length), weight);
                }
            }
        }

        void RaiseCrag(CaveLayout layout, int index)
        {
            CaveMouth mouth = layout.mouths[index];
            CaveTunnel tunnel = layout.tunnels[mouth.tunnel];
            Vector3 foot = tunnel.points[0];
            float gate = 0f;
            for (int k = 1; k < tunnel.points.Length; k++)
            {
                gate += Vector3.Distance(tunnel.points[k - 1], tunnel.points[k]);
                if ((tunnel.points[k] - mouth.position).sqrMagnitude < 0.01f) break;
            }
            int last = 1;
            float arc = 0f;
            while (last < tunnel.points.Length - 1 && arc < gate + 16f)
            {
                arc += Vector3.Distance(tunnel.points[last - 1], tunnel.points[last]);
                last++;
            }
            float reach = mouth.halfWidth + cragSpread + 3f;
            float minX = foot.x;
            float maxX = foot.x;
            float minZ = foot.z;
            float maxZ = foot.z;
            for (int k = 0; k <= last; k++)
            {
                minX = Mathf.Min(minX, tunnel.points[k].x);
                maxX = Mathf.Max(maxX, tunnel.points[k].x);
                minZ = Mathf.Min(minZ, tunnel.points[k].z);
                maxZ = Mathf.Max(maxZ, tunnel.points[k].z);
            }
            int i0 = Mathf.Clamp(Mathf.FloorToInt((minX - reach - origin) / step), 0, verts - 1);
            int i1 = Mathf.Clamp(Mathf.CeilToInt((maxX + reach - origin) / step), 0, verts - 1);
            int j0 = Mathf.Clamp(Mathf.FloorToInt((minZ - reach - origin) / step), 0, verts - 1);
            int j1 = Mathf.Clamp(Mathf.CeilToInt((maxZ + reach - origin) / step), 0, verts - 1);
            for (int j = j0; j <= j1; j++)
            {
                for (int i = i0; i <= i1; i++)
                {
                    float x = origin + i * step;
                    float z = origin + j * step;
                    if (!AlongTunnel(tunnel, last, x, z, out float along, out float lateral, out float floor)) continue;
                    float rough = CaveLayout.Value(x * 0.21f, 2.7f, z * 0.21f, layout.seed + 61) - 0.5f;
                    float outer = Mathf.Max(0f, lateral - mouth.halfWidth);
                    float face = Ramp(cragStart - 1.6f, cragStart + 1.2f, along + rough * Mathf.Min(outer, 2f) * 0.8f - outer * 0.1f);
                    float edge = Ramp(mouth.halfWidth + cragSpread, mouth.halfWidth + 1.8f, lateral + rough * Mathf.Min(outer, 3f) * 2f);
                    float back = Ramp(gate + 15f, gate + 6f, along);
                    float height = (mouth.height + Mathf.Lerp(cragRise, cragCover, Ramp(cragStart + 1f, cragStart + 5f, along)) + rough * 1.6f) * face * edge * back;
                    if (height <= 0.05f) continue;
                    float free = Ramp(0f, 3f, cavePlanner.RoomAround(x, z));
                    if (free <= 0f) continue;
                    int v = j * verts + i;
                    float target = floor + height * free;
                    float blend = Mathf.Max(0f, 2f - Mathf.Abs(target - heights[v]));
                    heights[v] = Mathf.Max(heights[v], target) + blend * blend * 0.125f * face * edge * back * free;
                }
            }
            for (int k = 1; k < tunnel.points.Length; k++)
            {
                Vector3 point = tunnel.points[k];
                if (GetHeight(point.x, point.z) - point.y < tunnel.heights[k] + 0.4f) continue;
                Vector2 way = tunnel.Direction(k);
                mouth.position = point;
                mouth.outward = -way;
                mouth.halfWidth = tunnel.halfWidths[k];
                mouth.height = tunnel.heights[k];
                layout.mouths[index] = mouth;
                return;
            }
        }

        static bool AlongTunnel(CaveTunnel tunnel, int last, float x, float z, out float along, out float lateral, out float floor)
        {
            along = 0f;
            lateral = float.MaxValue;
            floor = 0f;
            float travelled = 0f;
            for (int k = 0; k < last; k++)
            {
                Vector3 a = tunnel.points[k];
                Vector3 b = tunnel.points[k + 1];
                var segment = new Vector2(b.x - a.x, b.z - a.z);
                var way = new Vector2(x - a.x, z - a.z);
                float length = segment.magnitude;
                float raw = length > 0.001f ? Vector2.Dot(way, segment) / (length * length) : 0f;
                float t = k == 0 ? Mathf.Min(1f, raw) : Mathf.Clamp01(raw);
                float distance = (way - segment * t).magnitude;
                if (distance < lateral)
                {
                    lateral = distance;
                    along = travelled + t * length;
                    floor = Mathf.Lerp(a.y, b.y, t);
                }
                travelled += length;
            }
            return along >= 0f;
        }
    }
}
