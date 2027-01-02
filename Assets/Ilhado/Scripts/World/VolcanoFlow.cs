using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class VolcanoFlow
    {
        public const float stride = 2.5f;
        const float longest = 340f;
        const float shortest = 95f;
        const float feel = 5f;
        const float clearance = 12f;

        public readonly List<Vector3> points = new List<Vector3>();
        public float phase;
        public float length => (points.Count - 1) * stride;

        public static VolcanoFlow Trace(Vector2 center, Vector2 way, float rim, float phase)
        {
            TerrainGenerator terrain = Game.terrain;
            var flow = new VolcanoFlow { phase = phase };
            Vector2 spot = center + way * (rim * 0.72f);
            Vector2 course = way;
            float level = 0f;
            float highest = float.MinValue;
            while (flow.points.Count * stride < longest)
            {
                float height = terrain.SurfaceHeight(spot.x, spot.y);
                highest = Mathf.Max(highest, height);
                bool over = (spot - center).magnitude > rim + 7f;
                if (over && (height < terrain.seaLevel + 0.4f || height < terrain.WaterLevelAt(spot.x, spot.y) + 0.2f)) break;
                if (over && (Occupied(spot) || spot.magnitude > terrain.boundaryRadius)) break;
                flow.points.Add(new Vector3(spot.x, height, spot.y));
                if (over)
                {
                    var slope = new Vector2(terrain.GetHeight(spot.x - feel, spot.y) - terrain.GetHeight(spot.x + feel, spot.y), terrain.GetHeight(spot.x, spot.y - feel) - terrain.GetHeight(spot.x, spot.y + feel)) / (2f * feel);
                    float steep = slope.magnitude;
                    level = steep < 0.09f ? level + stride : Mathf.Max(0f, level - stride);
                    if (level > 34f || height > highest - 3f && (spot - center).magnitude > rim + 45f) break;
                    if (steep > 0.01f) course = (course * 0.74f + slope / steep * (0.3f * Mathf.Clamp01(steep * 3f)) + (spot - center).normalized * 0.05f).normalized;
                }
                spot += course * stride;
            }
            flow.Relax();
            return flow.length < shortest ? null : flow;
        }

        void Relax()
        {
            TerrainGenerator terrain = Game.terrain;
            for (int round = 0; round < 4; round++)
            {
                for (int i = 1; i < points.Count - 1; i++)
                {
                    Vector3 middle = (points[i - 1] + points[i + 1]) * 0.25f + points[i] * 0.5f;
                    middle.y = terrain.SurfaceHeight(middle.x, middle.z);
                    points[i] = middle;
                }
            }
        }

        static bool Occupied(Vector2 spot)
        {
            if (Game.pois == null) return false;
            if (Game.pois.IsSafeZone(new Vector3(spot.x, 0f, spot.y))) return true;
            for (int i = 0; i < Game.pois.pois.Count; i++)
            {
                PoiInfo poi = Game.pois.pois[i];
                float reach = poi.radius + clearance;
                if ((new Vector2(poi.position.x, poi.position.z) - spot).sqrMagnitude < reach * reach) return true;
            }
            return false;
        }

        public float Half(float along)
        {
            float share = along / Mathf.Max(1f, length);
            return Mathf.Lerp(3.1f, 5.4f, share) * (1f + 0.2f * Mathf.Sin(along * 0.11f + phase) + 0.12f * Mathf.Sin(along * 0.29f + phase * 2.3f));
        }

        public Vector3 At(float along, out Vector3 way)
        {
            float place = Mathf.Clamp(along / stride, 0f, points.Count - 1.001f);
            int index = (int)place;
            way = points[index + 1] - points[index];
            return points[index] + way * (place - index);
        }

        public float Gap(Vector3 position, float front, out float along)
        {
            float best = float.MaxValue;
            along = 0f;
            int last = Mathf.Min(points.Count - 1, Mathf.CeilToInt(front / stride));
            for (int i = 0; i < last; i++)
            {
                float dx = points[i + 1].x - points[i].x;
                float dz = points[i + 1].z - points[i].z;
                float t = Mathf.Clamp01(((position.x - points[i].x) * dx + (position.z - points[i].z) * dz) / Mathf.Max(0.01f, dx * dx + dz * dz));
                float ox = points[i].x + dx * t - position.x;
                float oz = points[i].z + dz * t - position.z;
                float here = (i + t) * stride;
                if (here > front) continue;
                float gap = Mathf.Sqrt(ox * ox + oz * oz) - Half(here);
                if (gap >= best) continue;
                best = gap;
                along = here;
            }
            return best;
        }
    }
}
