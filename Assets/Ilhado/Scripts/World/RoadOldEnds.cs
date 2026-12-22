using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class RoadOldEnds
    {
        const int columns = 10;
        const int rows = 7;
        const float asphaltLift = 0.05f;
        const float dirtLift = 0.024f;
        const float rutLift = 0.034f;

        static readonly List<Vector2> path = new List<Vector2>();
        static readonly List<Vector2> trail = new List<Vector2>();

        public static int Build(PoiBuild b, TerrainGenerator terrain, IReadOnlyList<PoiSite> sites)
        {
            if (b.biome == Biome.Desert) return 0;
            Physics.SyncTransforms();
            int count = 0;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                if (site.info.kind != PoiKind.Town || site.streets == null) continue;
                List<StreetLine> lines = site.streets.lines;
                for (int k = 0; k < lines.Count; k++)
                {
                    if (!lines[k].paved) continue;
                    if (Free(lines, k, lines[k].to)) count += End(b, terrain, site, lines[k], lines[k].to, lines[k].direction, count);
                    if (lines[k].gate < 0 && Free(lines, k, lines[k].from)) count += End(b, terrain, site, lines[k], lines[k].from, -lines[k].direction, count);
                }
            }
            return count;
        }

        static bool Free(List<StreetLine> lines, int own, Vector2 point)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (i == own || !lines[i].paved) continue;
                Vector2 segment = lines[i].to - lines[i].from;
                float t = Mathf.Clamp01(Vector2.Dot(point - lines[i].from, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
                if (Vector2.Distance(point, lines[i].from + segment * t) < lines[i].front + 0.5f) return false;
            }
            return true;
        }

        static int End(PoiBuild b, TerrainGenerator terrain, PoiSite site, StreetLine line, Vector2 local, Vector2 heading, int index)
        {
            Vector2 forward = site.forward;
            var right = new Vector2(forward.y, -forward.x);
            Vector2 start = site.center + right * local.x + forward * local.y;
            Vector2 outward = (right * heading.x + forward * heading.y).normalized;
            Vector2 inside = start - outward * 0.35f;
            float ground = terrain.GetHeight(inside.x, inside.y);
            float top = ground + 0.12f;
            if (Physics.Raycast(new Vector3(inside.x, ground + 2.5f, inside.y), Vector3.down, out RaycastHit hit, 3f, 1 << Layers.world)) top = hit.point.y;
            int seed = WorldNoise.Combine(site.seed, 7000 + index * 13);
            bool road = Follow(terrain.roadSegments, start, outward, 30f);
            if (!road)
            {
                path.Clear();
                path.Add(start);
                path.Add(start + outward * 8f);
            }
            Resample();
            if (!Dry(terrain, road ? 6f : 2f)) return 0;
            if (road) Trail(b, terrain, line.half, seed);
            Worn(b, terrain, line.half, top, road ? 4.6f : 1.1f, road ? 3.1f : 1.9f, seed);
            return 1;
        }

        static bool Follow(IReadOnlyList<RoadSegment> roads, Vector2 start, Vector2 outward, float reach)
        {
            path.Clear();
            path.Add(start);
            float total = 0f;
            int last = -1;
            while (total < reach)
            {
                Vector2 tip = path[path.Count - 1];
                Vector2 along = path.Count > 1 ? (tip - path[path.Count - 2]).normalized : outward;
                int best = -1;
                float straight = 0.15f;
                Vector2 next = tip;
                for (int r = 0; r < roads.Count; r++)
                {
                    if (r == last || roads[r].street) continue;
                    for (int side = 0; side < 2; side++)
                    {
                        Vector2 a = side == 0 ? roads[r].start : roads[r].end;
                        Vector2 c = side == 0 ? roads[r].end : roads[r].start;
                        if ((a - tip).sqrMagnitude > 1f) continue;
                        float dot = Vector2.Dot((c - a).normalized, along);
                        if (dot <= straight) continue;
                        straight = dot;
                        best = r;
                        next = c;
                    }
                }
                if (best < 0) break;
                last = best;
                total += Vector2.Distance(tip, next);
                path.Add(next);
            }
            return total > 6f;
        }

        static void Resample()
        {
            trail.Clear();
            const float step = 0.7f;
            float carry = 0f;
            for (int i = 0; i + 1 < path.Count; i++)
            {
                float length = Vector2.Distance(path[i], path[i + 1]);
                float at = carry;
                while (at < length)
                {
                    trail.Add(Vector2.Lerp(path[i], path[i + 1], at / length));
                    at += step;
                }
                carry = at - length;
            }
            for (int pass = 0; pass < 6; pass++)
            {
                for (int i = 2; i + 1 < trail.Count; i++) trail[i] = trail[i] * 0.5f + (trail[i - 1] + trail[i + 1]) * 0.25f;
            }
        }

        static bool Dry(TerrainGenerator terrain, float reach)
        {
            for (int i = 0; i < trail.Count && i * 0.7f < reach; i++)
            {
                if (terrain.GetHeight(trail[i].x, trail[i].y) < terrain.seaLevel + 0.4f) return false;
            }
            return trail.Count > 3;
        }

        static Vector2 Spot(float s, float across)
        {
            float x = Mathf.Clamp(s / 0.7f, 0f, trail.Count - 1.001f);
            int i = Mathf.Clamp((int)x, 0, trail.Count - 2);
            Vector2 tangent = (trail[Mathf.Min(trail.Count - 1, i + 2)] - trail[Mathf.Max(0, i - 1)]).normalized;
            return Vector2.Lerp(trail[i], trail[i + 1], x - i) + new Vector2(tangent.y, -tangent.x) * across;
        }

        static Vector3 On(TerrainGenerator terrain, Vector2 point, float lift) => new Vector3(point.x, terrain.GetHeight(point.x, point.y) + lift, point.y);

        static float Hash(int seed, int index) => WorldNoise.Hash01(index, 71, seed);

        static void Trail(PoiBuild b, TerrainGenerator terrain, float half, int seed)
        {
            bool snow = b.biome == Biome.Tundra;
            Swatch dirt = snow ? Swatch.Gravel : Swatch.Dirt;
            Swatch rut = snow ? Swatch.Mud : Swatch.BarkLight;
            float length = (trail.Count - 1) * 0.7f;
            float apron = Mathf.Min(13f, length - 1f);
            int steps = Mathf.CeilToInt(apron / 0.8f);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < steps; k++)
                {
                    float s0 = apron * k / steps;
                    float s1 = apron * (k + 1) / steps;
                    float w0 = Shoulder(half, s0 / apron, seed + side, k);
                    float w1 = Shoulder(half, s1 / apron, seed + side, k + 1);
                    Vector3 a = On(terrain, Spot(s0, 0f), dirtLift);
                    Vector3 c = On(terrain, Spot(s1, 0f), dirtLift);
                    Vector3 m = On(terrain, Spot(s0, side * w0 * 0.5f), dirtLift);
                    Vector3 n = On(terrain, Spot(s1, side * w1 * 0.5f), dirtLift);
                    b.Quad(a, m, n, c, Vector3.up, dirt);
                    b.Quad(m, On(terrain, Spot(s0, side * w0), 0.004f), On(terrain, Spot(s1, side * w1), 0.004f), n, Vector3.up, dirt);
                }
                float reach = Mathf.Min(length - 0.5f, 19f + Hash(seed, 60 + side) * 6f);
                int marks = Mathf.CeilToInt((reach - 2.5f) / 0.7f);
                for (int k = 0; k < marks; k++)
                {
                    float s0 = Mathf.Lerp(2.5f, reach, k / (float)marks);
                    float s1 = Mathf.Lerp(2.5f, reach, (k + 1) / (float)marks);
                    float w0 = 0.24f * Mathf.Clamp01((reach - s0) / 6f) * (0.8f + Hash(seed, 200 + k) * 0.4f);
                    float w1 = 0.24f * Mathf.Clamp01((reach - s1) / 6f) * (0.8f + Hash(seed, 201 + k) * 0.4f);
                    float at = side * 0.78f;
                    b.Quad(On(terrain, Spot(s0, at - w0), rutLift), On(terrain, Spot(s0, at + w0), rutLift), On(terrain, Spot(s1, at + w1), rutLift), On(terrain, Spot(s1, at - w1), rutLift), Vector3.up, rut);
                }
            }
        }

        static float Shoulder(float half, float t, int seed, int k) => Mathf.Lerp(half + 0.5f, 0.6f, t * t) + (Hash(seed, 90 + k) - 0.5f) * 0.7f * Mathf.Clamp01(t * 6f);

        static void Worn(PoiBuild b, TerrainGenerator terrain, float half, float top, float least, float spread, int seed)
        {
            var reach = new float[columns + 1];
            for (int i = 0; i <= columns; i++) reach[i] = least + spread * (Hash(seed, i) * 0.55f + Hash(seed, 700 + i / 3) * 0.45f) * (i == 0 || i == columns ? 0.35f : 1f);
            var grid = new Vector3[columns + 1, rows + 1];
            for (int i = 0; i <= columns; i++)
            {
                float x = Mathf.Lerp(-half, half, i / (float)columns);
                for (int j = 0; j <= rows; j++)
                {
                    float s = reach[i] * j / rows;
                    Vector2 point = Spot(s, x * (1f - 0.014f * s));
                    float low = terrain.GetHeight(point.x, point.y) + asphaltLift;
                    grid[i, j] = new Vector3(point.x, Mathf.Max(low, Mathf.Lerp(top - 0.004f, low, TerrainShape.SmoothStep01(s / 2.2f))), point.y);
                }
            }
            for (int i = 0; i < columns; i++)
            {
                for (int j = 0; j < rows; j++) b.Quad(grid[i, j], grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1], Vector3.up, Hash(seed, 300 + i * 11 + j) < 0.12f ? Swatch.MetalDark : Swatch.Asphalt);
                Drop(b, terrain, grid[i, rows], grid[i + 1, rows], grid[i, rows - 1]);
            }
            for (int j = 0; j < rows; j++)
            {
                Drop(b, terrain, grid[0, j], grid[0, j + 1], grid[1, j]);
                Drop(b, terrain, grid[columns, j], grid[columns, j + 1], grid[columns - 1, j]);
            }
            int chunks = 5 + (int)(Hash(seed, 50) * 4f);
            for (int k = 0; k < chunks; k++)
            {
                float x = (Hash(seed, 400 + k) * 2f - 1f) * half * 0.9f;
                int column = Mathf.Clamp(Mathf.RoundToInt((x / half * 0.5f + 0.5f) * columns), 0, columns);
                Chunk(b, terrain, Spot(reach[column] + 0.45f + Hash(seed, 420 + k) * 1.3f, x), 0.13f + Hash(seed, 440 + k) * 0.2f, seed + k * 31);
            }
        }

        static void Drop(PoiBuild b, TerrainGenerator terrain, Vector3 a, Vector3 c, Vector3 inner)
        {
            Vector3 facing = Vector3.Cross(Vector3.up, c - a);
            if (Vector3.Dot(facing, a - inner) < 0f) facing = -facing;
            var low0 = new Vector3(a.x, terrain.GetHeight(a.x, a.z) - 0.04f, a.z);
            var low1 = new Vector3(c.x, terrain.GetHeight(c.x, c.z) - 0.04f, c.z);
            b.Quad(a, c, low1, low0, facing.normalized, Swatch.MetalDark);
        }

        static void Chunk(PoiBuild b, TerrainGenerator terrain, Vector2 center, float size, int seed)
        {
            const int sides = 5;
            Vector3 middle = On(terrain, center, 0.055f);
            float turn = Hash(seed, 1) * 6.28f;
            Vector3 previous = Rim(terrain, center, size, turn, seed, 0);
            for (int i = 1; i <= sides; i++)
            {
                Vector3 next = Rim(terrain, center, size, turn, seed, i % sides);
                b.Triangle(middle, previous, next, Vector3.up, Swatch.Asphalt);
                Drop(b, terrain, previous, next, middle);
                previous = next;
            }
        }

        static Vector3 Rim(TerrainGenerator terrain, Vector2 center, float size, float turn, int seed, int i)
        {
            float angle = turn + i * Mathf.PI * 2f / 5f;
            float reach = size * (0.7f + Hash(seed, 10 + i) * 0.6f);
            return On(terrain, center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach, 0.05f);
        }
    }
}
