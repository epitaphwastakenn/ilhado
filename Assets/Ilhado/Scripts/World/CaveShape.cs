using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum CaveTheme
    {
        Crystal,
        Mushroom,
        Camp,
        Ice,
        Mine,
        Magma
    }

    public enum CaveRock
    {
        Basalt,
        Slate,
        Glacier,
        RedRock
    }

    public sealed class CaveTunnel
    {
        public Vector3[] points;
        public float[] halfWidths;
        public float[] heights;
        public float spring = 0.38f;
        public bool timbered;
        public float minX;
        public float maxX;
        public float minZ;
        public float maxZ;

        public void Seal(float margin)
        {
            minX = minZ = float.MaxValue;
            maxX = maxZ = float.MinValue;
            for (int i = 0; i < points.Length; i++)
            {
                float reach = halfWidths[i] + margin;
                minX = Mathf.Min(minX, points[i].x - reach);
                maxX = Mathf.Max(maxX, points[i].x + reach);
                minZ = Mathf.Min(minZ, points[i].z - reach);
                maxZ = Mathf.Max(maxZ, points[i].z + reach);
            }
        }

        public bool Column(float x, float z, out float radial, out float halfWidth, out float floor, out float height)
        {
            radial = halfWidth = floor = height = 0f;
            if (x < minX || x > maxX || z < minZ || z > maxZ) return false;
            float best = float.MaxValue;
            int bestIndex = 0;
            float bestT = 0f;
            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector3 a = points[i];
                Vector3 b = points[i + 1];
                float sx = b.x - a.x;
                float sz = b.z - a.z;
                float px = x - a.x;
                float pz = z - a.z;
                float lengthSquared = sx * sx + sz * sz;
                float t = lengthSquared > 0.0001f ? (px * sx + pz * sz) / lengthSquared : 0f;
                if (t < 0f) t = 0f;
                else if (t > 1f) t = 1f;
                float dx = px - sx * t;
                float dz = pz - sz * t;
                float squared = dx * dx + dz * dz;
                if (squared >= best) continue;
                best = squared;
                bestIndex = i;
                bestT = t;
            }
            radial = Mathf.Sqrt(best);
            halfWidth = halfWidths[bestIndex] + (halfWidths[bestIndex + 1] - halfWidths[bestIndex]) * bestT;
            floor = points[bestIndex].y + (points[bestIndex + 1].y - points[bestIndex].y) * bestT;
            height = heights[bestIndex] + (heights[bestIndex + 1] - heights[bestIndex]) * bestT;
            return true;
        }

        public Vector2 Direction(int index)
        {
            int a = Mathf.Max(0, index - 1);
            int b = Mathf.Min(points.Length - 1, index + 1);
            var direction = new Vector2(points[b].x - points[a].x, points[b].z - points[a].z);
            return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.up;
        }
    }

    public sealed class CaveChamber
    {
        public Vector3 center;
        public float radiusX;
        public float radiusZ;
        public float height;
        public float yaw;
        public float phase;
        public float spring = 0.26f;
        public CaveTheme theme;
        public bool pocket;
        float cos = 1f;
        float sin;

        public float reach => Mathf.Max(radiusX, radiusZ) * 1.3f;

        public void Seal()
        {
            cos = Mathf.Cos(yaw);
            sin = Mathf.Sin(yaw);
        }

        public void Column(float x, float z, out float radial, out float halfWidth)
        {
            float dx = x - center.x;
            float dz = z - center.z;
            float localX = dx * cos + dz * sin;
            float localZ = dz * cos - dx * sin;
            float nx = localX / radiusX;
            float nz = localZ / radiusZ;
            float normalized = Mathf.Sqrt(nx * nx + nz * nz);
            float angle = Mathf.Atan2(nz, nx);
            float lobe = 1f + 0.13f * Mathf.Sin(3f * angle + phase) + 0.07f * Mathf.Sin(5f * angle + phase * 2.3f);
            halfWidth = Mathf.Min(radiusX, radiusZ);
            radial = normalized / lobe * halfWidth;
        }

        public float RadiusAt(float angle)
        {
            float local = angle - yaw;
            float c = Mathf.Cos(local) / radiusX;
            float s = Mathf.Sin(local) / radiusZ;
            float normalizedAngle = Mathf.Atan2(s, c);
            float lobe = 1f + 0.13f * Mathf.Sin(3f * normalizedAngle + phase) + 0.07f * Mathf.Sin(5f * normalizedAngle + phase * 2.3f);
            return lobe / Mathf.Max(0.0001f, Mathf.Sqrt(c * c + s * s));
        }
    }

    public struct CaveMouth
    {
        public Vector3 position;
        public Vector3 trench;
        public Vector2 approach;
        public Vector2 outward;
        public float halfWidth;
        public float height;
        public int tunnel;
    }

    public sealed class CaveColumn
    {
        public readonly float[] radial;
        public readonly float[] halfWidth;
        public readonly float[] floor;
        public readonly float[] height;
        public readonly float[] spring;
        public int count;

        public CaveColumn(int capacity)
        {
            radial = new float[capacity];
            halfWidth = new float[capacity];
            floor = new float[capacity];
            height = new float[capacity];
            spring = new float[capacity];
        }
    }

    public sealed class CaveLayout
    {
        public const float floorDepth = 2.5f;
        public const float columnReach = 9f;
        const float blend = 2.6f;

        public string name;
        public int index;
        public int seed;
        public CaveRock rock;
        public float noiseAmplitude = 0.85f;
        public readonly List<CaveTunnel> tunnels = new List<CaveTunnel>();
        public readonly List<CaveChamber> chambers = new List<CaveChamber>();
        public readonly List<CaveMouth> mouths = new List<CaveMouth>();
        public float minX;
        public float maxX;
        public float minZ;
        public float maxZ;
        public float minY;
        public float maxY;
        int noiseSeed;

        public int capacity => tunnels.Count + chambers.Count;

        public void Seal()
        {
            noiseSeed = WorldNoise.Combine(seed, 4111);
            minX = minZ = minY = float.MaxValue;
            maxX = maxZ = maxY = float.MinValue;
            for (int i = 0; i < tunnels.Count; i++)
            {
                CaveTunnel tunnel = tunnels[i];
                tunnel.Seal(columnReach);
                minX = Mathf.Min(minX, tunnel.minX);
                maxX = Mathf.Max(maxX, tunnel.maxX);
                minZ = Mathf.Min(minZ, tunnel.minZ);
                maxZ = Mathf.Max(maxZ, tunnel.maxZ);
                for (int k = 0; k < tunnel.points.Length; k++)
                {
                    minY = Mathf.Min(minY, tunnel.points[k].y - floorDepth);
                    maxY = Mathf.Max(maxY, tunnel.points[k].y + tunnel.heights[k]);
                }
            }
            for (int i = 0; i < chambers.Count; i++)
            {
                CaveChamber chamber = chambers[i];
                chamber.Seal();
                float reach = chamber.reach + columnReach;
                minX = Mathf.Min(minX, chamber.center.x - reach);
                maxX = Mathf.Max(maxX, chamber.center.x + reach);
                minZ = Mathf.Min(minZ, chamber.center.z - reach);
                maxZ = Mathf.Max(maxZ, chamber.center.z + reach);
                minY = Mathf.Min(minY, chamber.center.y - floorDepth);
                maxY = Mathf.Max(maxY, chamber.center.y + chamber.height);
            }
            minY -= 1.5f;
            maxY += 1.5f;
        }

        public bool Contains(float x, float z) => x >= minX && x <= maxX && z >= minZ && z <= maxZ;

        public void Column(float x, float z, CaveColumn column)
        {
            column.count = 0;
            if (!Contains(x, z)) return;
            for (int i = 0; i < tunnels.Count; i++)
            {
                CaveTunnel tunnel = tunnels[i];
                if (!tunnel.Column(x, z, out float radial, out float halfWidth, out float floor, out float height)) continue;
                if (radial - halfWidth > columnReach) continue;
                int k = column.count++;
                column.radial[k] = radial;
                column.halfWidth[k] = halfWidth;
                column.floor[k] = floor;
                column.height[k] = height;
                column.spring[k] = tunnel.spring;
            }
            for (int i = 0; i < chambers.Count; i++)
            {
                CaveChamber chamber = chambers[i];
                chamber.Column(x, z, out float radial, out float halfWidth);
                if (radial - halfWidth > columnReach) continue;
                int k = column.count++;
                column.radial[k] = radial;
                column.halfWidth[k] = halfWidth;
                column.floor[k] = chamber.center.y;
                column.height[k] = chamber.height;
                column.spring[k] = chamber.spring;
            }
        }

        public float Distance(CaveColumn column, float x, float y, float z)
        {
            if (column.count == 0) return 100f;
            float result = Profile(column.radial[0], column.halfWidth[0], y - column.floor[0], column.height[0], column.spring[0]);
            for (int i = 1; i < column.count; i++) result = SmoothMin(result, Profile(column.radial[i], column.halfWidth[i], y - column.floor[i], column.height[i], column.spring[i]), blend);
            return result + Noise(x, y, z);
        }

        public float Distance(Vector3 point)
        {
            if (!Contains(point.x, point.z)) return 100f;
            float result = float.MaxValue;
            bool any = false;
            for (int i = 0; i < tunnels.Count; i++)
            {
                CaveTunnel tunnel = tunnels[i];
                if (!tunnel.Column(point.x, point.z, out float radial, out float halfWidth, out float floor, out float height)) continue;
                if (radial - halfWidth > columnReach) continue;
                float value = Profile(radial, halfWidth, point.y - floor, height, tunnel.spring);
                result = any ? SmoothMin(result, value, blend) : value;
                any = true;
            }
            for (int i = 0; i < chambers.Count; i++)
            {
                CaveChamber chamber = chambers[i];
                chamber.Column(point.x, point.z, out float radial, out float halfWidth);
                if (radial - halfWidth > columnReach) continue;
                float value = Profile(radial, halfWidth, point.y - chamber.center.y, chamber.height, chamber.spring);
                result = any ? SmoothMin(result, value, blend) : value;
                any = true;
            }
            return any ? result + Noise(point.x, point.y, point.z) : 100f;
        }

        public float Floor(CaveColumn column, float x, float z)
        {
            float weightSum = 0f;
            float floorSum = 0f;
            for (int i = 0; i < column.count; i++)
            {
                float outside = Mathf.Max(0f, column.radial[i] - column.halfWidth[i]);
                float weight = 1f / (1f + outside * outside * 0.3f);
                weightSum += weight;
                floorSum += weight * column.floor[i];
            }
            if (weightSum <= 0f) return float.NaN;
            return floorSum / weightSum + FloorBump(x, z);
        }

        public float FloorBump(float x, float z) => (Value(x * 0.29f, 3.7f, z * 0.29f, noiseSeed + 41) - 0.5f) * 0.42f;

        public float Depth(float x, float z)
        {
            float best = float.MaxValue;
            for (int i = 0; i < mouths.Count; i++)
            {
                float dx = x - mouths[i].position.x;
                float dz = z - mouths[i].position.z;
                float along = dx * -mouths[i].outward.x + dz * -mouths[i].outward.y;
                float distance = Mathf.Sqrt(dx * dx + dz * dz);
                float depth = along < 0f ? along : distance;
                if (depth < best) best = depth;
            }
            return best;
        }

        public float Ceiling(float x, float floor, float z, float limit)
        {
            float low = floor + 1.2f;
            if (Distance(new Vector3(x, low, z)) >= 0f) return low;
            float high = low;
            while (high < floor + limit)
            {
                high += 0.5f;
                if (Distance(new Vector3(x, high, z)) >= 0f) break;
            }
            for (int i = 0; i < 6; i++)
            {
                float middle = (low + high) * 0.5f;
                if (Distance(new Vector3(x, middle, z)) < 0f) low = middle;
                else high = middle;
            }
            return (low + high) * 0.5f;
        }

        public Vector3 Gradient(Vector3 point)
        {
            const float delta = 0.35f;
            float dx = Distance(point + new Vector3(delta, 0f, 0f)) - Distance(point - new Vector3(delta, 0f, 0f));
            float dy = Distance(point + new Vector3(0f, delta, 0f)) - Distance(point - new Vector3(0f, delta, 0f));
            float dz = Distance(point + new Vector3(0f, 0f, delta)) - Distance(point - new Vector3(0f, 0f, delta));
            var gradient = new Vector3(dx, dy, dz);
            return gradient.sqrMagnitude > 0.000001f ? gradient.normalized : Vector3.up;
        }

        float Noise(float x, float y, float z)
        {
            float coarse = Value(x * 0.16f, y * 0.22f, z * 0.16f, noiseSeed) - 0.5f;
            float fine = Value(x * 0.45f, y * 0.52f, z * 0.45f, noiseSeed + 17) - 0.5f;
            return (coarse * 1.6f + fine * 0.65f) * noiseAmplitude;
        }

        static float Profile(float radial, float halfWidth, float v, float height, float spring)
        {
            float springY = height * spring;
            float dome = Mathf.Max(0.8f, height - springY);
            float scale = Mathf.Min(halfWidth, dome);
            float u = radial / halfWidth;
            float distance;
            if (v <= springY)
            {
                distance = (u - 1f) * scale;
            }
            else
            {
                float w = (v - springY) / dome;
                distance = (Mathf.Sqrt(u * u + w * w) - 1f) * scale;
            }
            float bottom = -(v + floorDepth);
            return distance > bottom ? distance : bottom;
        }

        static float SmoothMin(float a, float b, float k)
        {
            float h = Mathf.Max(k - Mathf.Abs(a - b), 0f) / k;
            return Mathf.Min(a, b) - h * h * k * 0.25f;
        }

        public static float Value(float x, float y, float z, int seed)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            int iz = Mathf.FloorToInt(z);
            float fx = x - ix;
            float fy = y - iy;
            float fz = z - iz;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            fz = fz * fz * (3f - 2f * fz);
            float c000 = Hash(ix, iy, iz, seed);
            float c100 = Hash(ix + 1, iy, iz, seed);
            float c010 = Hash(ix, iy + 1, iz, seed);
            float c110 = Hash(ix + 1, iy + 1, iz, seed);
            float c001 = Hash(ix, iy, iz + 1, seed);
            float c101 = Hash(ix + 1, iy, iz + 1, seed);
            float c011 = Hash(ix, iy + 1, iz + 1, seed);
            float c111 = Hash(ix + 1, iy + 1, iz + 1, seed);
            float x00 = c000 + (c100 - c000) * fx;
            float x10 = c010 + (c110 - c010) * fx;
            float x01 = c001 + (c101 - c001) * fx;
            float x11 = c011 + (c111 - c011) * fx;
            float y0 = x00 + (x10 - x00) * fy;
            float y1 = x01 + (x11 - x01) * fy;
            return y0 + (y1 - y0) * fz;
        }

        public static float Hash(int x, int y, int z, int seed)
        {
            uint h = (uint)seed * 0x9E3779B1u;
            h ^= (uint)x * 0x85EBCA77u;
            h = ((h << 13) | (h >> 19)) * 0xC2B2AE3Du;
            h ^= (uint)y * 0x27D4EB2Fu;
            h = ((h << 13) | (h >> 19)) * 0x165667B1u;
            h ^= (uint)z * 0x9E3779B1u;
            h = ((h << 13) | (h >> 19)) * 0x85EBCA77u;
            h ^= h >> 16;
            h *= 0x7FEB352Du;
            h ^= h >> 15;
            return (h & 16777215u) / 16777215f;
        }
    }
}
