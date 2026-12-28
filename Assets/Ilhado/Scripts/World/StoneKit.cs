using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct StoneTone
    {
        public Color rock;
        public float moss;
        public float vein;
        public float layer;
    }

    public sealed class StoneKit
    {
        public readonly List<Vector3> points = new List<Vector3>();
        public readonly List<Color> colors = new List<Color>();
        public readonly List<Vector4> looks = new List<Vector4>();
        public readonly List<int> indices = new List<int>();
        public readonly List<Vector3> hullPoints = new List<Vector3>();
        public readonly List<int> hullIndices = new List<int>();
        public readonly List<Vector4> seats = new List<Vector4>();
        public readonly List<Vector4> soles = new List<Vector4>();

        readonly Vector3[] ring = new Vector3[16];

        public int triangleCount => indices.Count / 3;

        public void Append(StoneKit other)
        {
            int start = points.Count;
            points.AddRange(other.points);
            colors.AddRange(other.colors);
            looks.AddRange(other.looks);
            for (int i = 0; i < other.indices.Count; i++) indices.Add(start + other.indices[i]);
        }

        public int Point(Vector3 position, StoneTone tone, float shade)
        {
            points.Add(position);
            colors.Add(new Color(tone.rock.r, tone.rock.g, tone.rock.b, shade));
            looks.Add(new Vector4(tone.moss, tone.vein, tone.layer, 0f));
            return points.Count - 1;
        }

        public void Face(int a, int b, int c)
        {
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
        }

        public void Facing(int a, int b, int c, Vector3 outward)
        {
            Vector3 normal = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            if (Vector3.Dot(normal, outward) >= 0f) Face(a, b, c);
            else Face(a, c, b);
        }

        public static float Roll(int seed, int index) => WorldNoise.Hash01(index, 7, seed);

        public static StoneTone Shade(StoneTone tone, float gain)
        {
            tone.rock = new Color(tone.rock.r * gain, tone.rock.g * gain, tone.rock.b * gain, 1f);
            return tone;
        }

        public struct Prism
        {
            public Vector3 foot;
            public float height;
            public float radius;
            public float stretch;
            public float yaw;
            public float taper;
            public float bevel;
            public Vector2 lean;
            public Vector2 tilt;
            public int sides;
            public int seed;
            public float dark;
            public bool solid;
            public bool capped;
            public Vector2 shift;
        }

        public void Column(Prism p, StoneTone tone)
        {
            int sides = Mathf.Clamp(p.sides, 3, 12);
            float cosYaw = Mathf.Cos(p.yaw);
            float sinYaw = Mathf.Sin(p.yaw);
            float stretch = p.stretch > 0f ? p.stretch : 1f;
            for (int i = 0; i < sides; i++)
            {
                float angle = (i + (Roll(p.seed, i) - 0.5f) * 0.62f) * Mathf.PI * 2f / sides;
                float reach = p.radius * (0.84f + 0.32f * Roll(p.seed, i + 40));
                float x = Mathf.Cos(angle) * reach * stretch;
                float z = Mathf.Sin(angle) * reach;
                ring[i] = new Vector3(x * cosYaw - z * sinYaw, 0f, x * sinYaw + z * cosYaw);
            }
            StoneTone low = Shade(tone, 0.86f);
            StoneTone rim = Shade(tone, 1.12f);
            float bevel = Mathf.Min(p.bevel, p.height * 0.3f);
            Vector3 lift = Vector3.up * p.height + new Vector3(p.lean.x, 0f, p.lean.y);
            int first = points.Count;
            for (int i = 0; i < sides; i++)
            {
                float grow = p.taper;
                Point(p.foot + ring[i] * grow + new Vector3(p.shift.x, 0f, p.shift.y), low, p.dark);
            }
            for (int i = 0; i < sides; i++)
            {
                Vector3 edge = ring[i];
                float slope = edge.x * p.tilt.x + edge.z * p.tilt.y;
                Point(p.foot + lift + edge + Vector3.up * (slope - bevel), tone, 1f);
            }
            for (int i = 0; i < sides; i++)
            {
                Vector3 edge = ring[i] * (1f - bevel / Mathf.Max(0.2f, p.radius) * 0.9f);
                float slope = edge.x * p.tilt.x + edge.z * p.tilt.y;
                Point(p.foot + lift + edge + Vector3.up * slope, rim, 1f);
            }
            int top = Point(p.foot + lift + Vector3.up * (p.radius * 0.06f), rim, 1f);
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                for (int level = 0; level < 2; level++)
                {
                    int a = first + level * sides + i;
                    int b = first + level * sides + j;
                    int c = b + sides;
                    int d = a + sides;
                    if (((i + p.seed) & 1) == 0)
                    {
                        Face(a, d, c);
                        Face(a, c, b);
                    }
                    else
                    {
                        Face(a, d, b);
                        Face(b, d, c);
                    }
                }
                Face(first + sides * 2 + i, top, first + sides * 2 + j);
            }
            if (p.capped)
            {
                int under = Point(p.foot + new Vector3(p.shift.x, 0f, p.shift.y), low, p.dark * 0.8f);
                for (int i = 0; i < sides; i++) Face(first + (i + 1) % sides, under, first + i);
            }
            if (!p.solid) return;
            seats.Add(new Vector4(p.foot.x, p.foot.y, p.foot.z, p.radius * Mathf.Lerp(1f, stretch, 0.92f)));
            soles.Add(new Vector4(p.foot.x + p.shift.x, p.foot.y, p.foot.z + p.shift.y, p.radius * p.taper * 1.02f));
            int start = hullPoints.Count;
            for (int i = 0; i < sides; i++) hullPoints.Add(points[first + i]);
            for (int i = 0; i < sides; i++) hullPoints.Add(points[first + sides * 2 + i] * 0.5f + points[first + sides + i] * 0.5f);
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                Hull(start + i, start + sides + i, start + sides + j);
                Hull(start + i, start + sides + j, start + j);
                if (i > 1) Hull(start + sides, start + sides + i, start + sides + i - 1);
            }
        }

        void Hull(int a, int b, int c)
        {
            hullIndices.Add(a);
            hullIndices.Add(b);
            hullIndices.Add(c);
        }

        public void Rings(Vector3[] centers, float[] radii, int sides, int seed, StoneTone tone, StoneTone tip, float rough, bool closeStart, bool closeEnd, bool solid)
        {
            int first = points.Count;
            int count = centers.Length;
            for (int level = 0; level < count; level++)
            {
                Vector3 along = centers[Mathf.Min(count - 1, level + 1)] - centers[Mathf.Max(0, level - 1)];
                along = along.sqrMagnitude > 1e-6f ? along.normalized : Vector3.down;
                Vector3 side = Vector3.Cross(along, Mathf.Abs(along.y) > 0.8f ? Vector3.forward : Vector3.up).normalized;
                Vector3 other = Vector3.Cross(side, along);
                float t = level / (float)(count - 1);
                var mixed = new StoneTone { rock = Color.Lerp(tone.rock, tip.rock, t * t), moss = tone.moss, vein = Mathf.Lerp(tone.vein, tip.vein, t), layer = tone.layer };
                for (int i = 0; i < sides; i++)
                {
                    float groove = 0.8f + 0.4f * Roll(seed, i);
                    float chip = 1f + (Roll(seed + 31, level * 17 + i) - 0.5f) * rough;
                    float angle = (i + (Roll(seed + 9, i) - 0.5f) * 0.5f) * Mathf.PI * 2f / sides;
                    Vector3 spoke = side * Mathf.Cos(angle) + other * Mathf.Sin(angle);
                    Point(centers[level] + spoke * (radii[level] * groove * chip), mixed, 1f);
                }
            }
            Vector3 middle = (centers[0] + centers[count - 1]) * 0.5f;
            if (solid) soles.Add(new Vector4(centers[0].x, centers[0].y, centers[0].z, radii[0]));
            for (int level = 0; level + 1 < count; level++)
            {
                Vector3 axis = (centers[level] + centers[level + 1]) * 0.5f;
                for (int i = 0; i < sides; i++)
                {
                    int j = (i + 1) % sides;
                    int a = first + level * sides + i;
                    int b = first + level * sides + j;
                    int c = b + sides;
                    int d = a + sides;
                    Vector3 outward = (points[a] + points[b] + points[c] + points[d]) * 0.25f - axis;
                    if (((level + i) & 1) == 0)
                    {
                        Facing(a, d, c, outward);
                        Facing(a, c, b, outward);
                    }
                    else
                    {
                        Facing(a, d, b, outward);
                        Facing(b, d, c, outward);
                    }
                    if (!solid) continue;
                    Shell(a, d, c, outward);
                    Shell(a, c, b, outward);
                }
            }
            if (closeStart) Cap(first, sides, centers[0], centers[0] - middle, tone);
            if (closeEnd) Cap(first + (count - 1) * sides, sides, centers[count - 1], centers[count - 1] - middle, tip);
        }

        public void Shell(int a, int b, int c, Vector3 outward)
        {
            int start = hullPoints.Count;
            hullPoints.Add(points[a]);
            hullPoints.Add(points[b]);
            hullPoints.Add(points[c]);
            Vector3 normal = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            if (Vector3.Dot(normal, outward) >= 0f) Hull(start, start + 1, start + 2);
            else Hull(start, start + 2, start + 1);
        }

        void Cap(int first, int sides, Vector3 center, Vector3 outward, StoneTone tone)
        {
            int middle = Point(center, tone, 1f);
            for (int i = 0; i < sides; i++) Facing(first + i, first + (i + 1) % sides, middle, outward);
        }
    }
}
