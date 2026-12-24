using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public struct FloraInfo
    {
        public float trunk;
        public float crown;
        public float height;
    }

    public delegate Swatch FloraPaint(Vector3 normal, float along, float speckle);

    public sealed class FloraCoat
    {
        public Swatch swatch;
        public float share = 1f;
        public float soft = 0.08f;
        public System.Func<Vector3, Vector3, float> weight;

        public static FloraCoat Lying(Swatch swatch, float from, float to, float share, float soft)
        {
            return new FloraCoat { swatch = swatch, share = share, soft = soft, weight = (point, normal) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, normal.y)) };
        }

        public static FloraCoat Climbing(Swatch swatch, float from, float to, float share, float soft)
        {
            return new FloraCoat { swatch = swatch, share = share, soft = soft, weight = (point, normal) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(to, from, point.y)) };
        }
    }

    public sealed class FloraBark
    {
        public static readonly Vector2 fibres = new Vector2(8f, 0.85f);

        public readonly Swatch main;
        public readonly float grain;
        public readonly FloraCoat coat;
        public readonly Vector2 fibre;

        public FloraBark(Swatch main, float grain, FloraCoat coat = null) : this(main, grain, coat, fibres) { }

        public FloraBark(Swatch main, float grain, FloraCoat coat, Vector2 fibre)
        {
            this.main = main;
            this.grain = grain;
            this.coat = coat;
            this.fibre = fibre;
        }
    }

    public struct FloraCorner
    {
        public Vector3 point;
        public Vector3 normal;
        public Vector3 grain;
    }

    public sealed class TubeStyle
    {
        public int sides = 6;
        public float phase;
        public System.Func<int, float, float> shape;
        public FloraPaint paint;
        public FloraPaint cap;
        public float capStart = -1f;
        public float capEnd = -1f;
        public Swatch[] rings;
        public FloraCoat coat;
        public float grain;
        public Vector2 fibre = FloraBark.fibres;

        public FloraBark bark
        {
            set
            {
                paint = FloraSmith.Solid(value.main);
                coat = value.coat;
                grain = value.grain;
                fibre = value.fibre;
            }
        }
    }

    public sealed class ClumpStyle
    {
        public float jitter = 0.15f;
        public float flatten = 0.3f;
        public FloraPaint paint;
        public FloraCoat coat;
    }

    public sealed class SkirtStyle
    {
        public int points = 8;
        public float droop = 0.3f;
        public float inner = 0.7f;
        public float bandLine = 0.42f;
        public float bandEnd = 0.84f;
        public float jitter = 0.12f;
        public FloraPaint paint;
        public FloraPaint band;
        public FloraPaint under;
    }

    public sealed class FrondStyle
    {
        public float width = 0.4f;
        public float droop = 0.9f;
        public int segments = 6;
        public bool serrate = true;
        public float fold = 0.3f;
        public Swatch front;
        public Swatch back;
    }

    [NoAutoStaticsCleanup]
    public sealed class FloraSmith
    {
        static readonly List<Vector3>[] spherePoints = new List<Vector3>[3];
        static readonly List<int>[] sphereFaces = new List<int>[3];
        static readonly Vector3[] octahedronPoints = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        static readonly int[] octahedronFaces = { 0, 2, 4, 4, 2, 1, 1, 2, 5, 5, 2, 0, 0, 4, 3, 4, 1, 3, 1, 5, 3, 5, 0, 3 };

        const float coatMark = 2f;
        const float grainMark = 4f;

        public readonly MeshKit kit = new MeshKit();
        readonly List<Vector4> coats = new List<Vector4>();
        readonly List<Vector4> grains = new List<Vector4>();
        public readonly bool high;
        public readonly bool far;
        public bool charred;
        public float trunk;
        public float crown;
        public float top;
        public Vector3 stemTop;
        public float stemRadius;
        readonly int salt;
        int faceCount;

        public FloraSmith(bool high, int salt)
        {
            this.high = high;
            this.salt = salt;
        }

        public FloraSmith(int salt)
        {
            far = true;
            this.salt = salt;
        }

        public FloraInfo info => new FloraInfo { trunk = trunk, crown = crown, height = top };

        public static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

        public static FloraPaint Solid(Swatch swatch) => (normal, along, speckle) => swatch;

        public static FloraPaint Foliage(Swatch light, Swatch mid, Swatch dark, float noise)
        {
            return (normal, along, speckle) =>
            {
                float up = normal.y + (speckle - 0.5f) * noise;
                return up > 0.42f ? light : up > -0.28f ? mid : dark;
            };
        }

        public void Grow(Vector3 point, float radius)
        {
            float horizontal = Mathf.Sqrt(point.x * point.x + point.z * point.z) + radius;
            if (horizontal > crown) crown = horizontal;
            if (point.y + radius > top) top = point.y + radius;
        }

        public void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 interior, float along, FloraPaint paint)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(normal, (a + b + c) / 3f - interior) < 0f) normal = -normal;
            float speckle = WorldNoise.Hash01(faceCount++, salt, 977);
            kit.TriangleAround(a, b, c, interior, charred ? Swatch.Soot : paint(normal.normalized, along, speckle));
            float y = Mathf.Max(a.y, Mathf.Max(b.y, c.y));
            if (y > top) top = y;
        }

        void Face(
            FloraCorner a,
            FloraCorner b,
            FloraCorner c,
            Vector3 interior,
            float along,
            FloraPaint paint,
            FloraCoat coat,
            float grain)
        {
            Vector3 normal = Vector3.Cross(b.point - a.point, c.point - a.point);
            if (normal.sqrMagnitude < 1e-12f) return;
            bool turned = Vector3.Dot(normal, (a.point + b.point + c.point) / 3f - interior) < 0f;
            Pad();
            int start = kit.vertexCount;
            Face(a.point, b.point, c.point, interior, along, paint);
            if (far || kit.vertexCount != start + 3) return;
            Mark(a, coat, grain);
            Mark(turned ? c : b, coat, grain);
            Mark(turned ? b : c, coat, grain);
        }

        void Mark(FloraCorner corner, FloraCoat coat, float grain)
        {
            if (charred)
            {
                coat = null;
                grain = grain != 0f ? 0.42f : 0f;
            }
            if (coat == null) coats.Add(Vector4.zero);
            else
            {
                Vector2 uv = Palette.Uv(coat.swatch);
                coats.Add(new Vector4(uv.x, uv.y, coatMark + Mathf.Clamp01(coat.weight(corner.point, corner.normal) * coat.share), coat.soft));
            }
            grains.Add(grain != 0f ? new Vector4(corner.grain.x, corner.grain.y, corner.grain.z, grainMark + grain) : Vector4.zero);
        }

        void Pad()
        {
            while (coats.Count < kit.vertexCount) coats.Add(Vector4.zero);
            while (grains.Count < kit.vertexCount) grains.Add(Vector4.zero);
        }

        public bool isCoated => coats.Exists(coat => coat.z > 0f);

        public Mesh ToMesh(string name)
        {
            Mesh mesh = kit.ToMesh(name);
            if (coats.Count == 0) return mesh;
            Pad();
            if (coats.Exists(coat => coat.z > 0f)) mesh.SetUVs(1, coats);
            if (grains.Exists(grain => grain.w > 0f)) mesh.SetUVs(2, grains);
            return mesh;
        }

        public void Twigs(Vector3 from, float size, int seed)
        {
            if (far) return;
            var random = new System.Random(seed);
            var style = new TubeStyle { sides = 3, grain = 0.3f };
            int count = size > 1f ? 4 : 3;
            float turn = (float)random.NextDouble() * Mathf.PI * 2f;
            for (int i = 0; i < count; i++)
            {
                float angle = turn + i * 2.39996f;
                float lift = 0.25f + (float)random.NextDouble() * 0.75f;
                float length = size * (0.5f + (float)random.NextDouble() * 0.55f);
                var direction = new Vector3(Mathf.Cos(angle), lift, Mathf.Sin(angle)).normalized;
                Vector3 end = from + direction * length;
                float girth = Mathf.Clamp(size * 0.034f, 0.018f, 0.09f);
                style.phase = angle;
                Tube(new[] { from, from + direction * (length * 0.55f) + Vector3.down * (length * 0.05f), end }, new[] { girth, girth * 0.6f, 0.006f }, style);
                Vector3 fork = Vector3.Lerp(from, end, 0.5f);
                var side = new Vector3(Mathf.Cos(angle + 0.9f), lift + 0.3f, Mathf.Sin(angle + 0.9f)).normalized;
                Tube(new[] { fork, fork + side * (length * 0.45f) }, new[] { girth * 0.5f, 0.005f }, style);
            }
        }

        void BareTier(Vector3 center, float height, float radius, float phase, SkirtStyle style)
        {
            var bark = new TubeStyle { sides = 3, grain = 0.3f };
            int count = far ? 3 : high ? 6 : 4;
            int key = Mathf.RoundToInt(phase * 1000f);
            for (int i = 0; i < count; i++)
            {
                float wobble = WorldNoise.Hash01(i, key, salt);
                float angle = phase + i * Mathf.PI * 2f / count + (wobble - 0.5f) * 0.8f;
                var heading = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float reach = radius * (0.42f + 0.42f * wobble);
                Vector3 start = center + Vector3.up * (height * (0.2f + 0.16f * wobble));
                Vector3 end = start + heading * reach + Vector3.down * (style.droop * 0.7f + reach * 0.12f);
                float girth = Mathf.Clamp(radius * 0.028f, 0.014f, 0.08f) * (far ? 2.2f : 1f);
                bark.phase = angle;
                Tube(new[] { start, Vector3.Lerp(start, end, 0.55f) + Vector3.up * (reach * 0.05f), end }, new[] { girth, girth * 0.65f, 0.006f }, bark);
                if (!high) continue;
                Vector3 knee = Vector3.Lerp(start, end, 0.5f);
                var side = new Vector3(Mathf.Cos(angle + 0.7f), -0.15f, Mathf.Sin(angle + 0.7f));
                Tube(new[] { knee, knee + side * (reach * 0.32f) }, new[] { girth * 0.5f, 0.005f }, bark);
            }
        }

        void BareRib(Vector3 origin, float yaw, float pitch, float length, FrondStyle style)
        {
            if (WorldNoise.Hash01(Mathf.RoundToInt(yaw * 100f), salt, 41) < 0.38f) return;
            var heading = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw));
            var path = new Vector3[4];
            for (int i = 0; i < path.Length; i++)
            {
                float t = i / 3f * 0.62f;
                path[i] = origin + heading * (Mathf.Cos(pitch) * length * t) + Vector3.up * ((Mathf.Sin(pitch) * t - (style.droop + 0.7f) * t * t) * length);
            }
            float girth = far ? 0.12f : 0.045f;
            Tube(path, new[] { girth, girth * 0.75f, girth * 0.5f, 0.008f }, new TubeStyle { sides = 3, phase = yaw });
        }

        public void Blade(Vector3 a, Vector3 b, Vector3 c, Swatch front, Swatch back)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.sqrMagnitude < 1e-12f) return;
            bool upward = normal.y >= 0f;
            kit.TriangleFacing(a, b, c, normal, upward ? front : back);
            kit.TriangleFacing(a, b, c, -normal, upward ? back : front);
            float y = Mathf.Max(a.y, Mathf.Max(b.y, c.y));
            if (y > top) top = y;
        }

        public void Tube(Vector3[] path, float[] radii, TubeStyle style)
        {
            if (far)
            {
                float widest = 0f;
                for (int i = 0; i < radii.Length; i++) widest = Mathf.Max(widest, radii[i]);
                if (widest < 0.11f) return;
                if (path.Length > 3)
                {
                    path = new[] { path[0], path[path.Length / 2], path[path.Length - 1] };
                    radii = new[] { radii[0], radii[radii.Length / 2], radii[radii.Length - 1] };
                }
            }
            int count = path.Length;
            int sides = far ? Mathf.Min(4, Mathf.Max(3, style.sides)) : Mathf.Max(3, style.sides);
            var rings = new FloraCorner[count * sides];
            float travelled = 0f;
            Vector3 forward = (path[1] - path[0]).normalized;
            Vector3 startForward = forward;
            Vector3 normal = Mathf.Abs(forward.y) < 0.95f ? Vector3.Cross(forward, Vector3.up).normalized : Vector3.Cross(forward, Vector3.right).normalized;
            for (int i = 0; i < count; i++)
            {
                forward = i == 0 ? path[1] - path[0] : i == count - 1 ? path[i] - path[i - 1] : path[i + 1] - path[i - 1];
                forward.Normalize();
                normal = Vector3.ProjectOnPlane(normal, forward).normalized;
                Vector3 binormal = Vector3.Cross(forward, normal);
                if (i > 0) travelled += Vector3.Distance(path[i - 1], path[i]);
                for (int s = 0; s < sides; s++)
                {
                    float angle = style.phase + s * Mathf.PI * 2f / sides;
                    float radius = radii[i] * (style.shape != null ? style.shape(i, angle) : 1f);
                    Vector3 outward = normal * Mathf.Cos(angle) + binormal * Mathf.Sin(angle);
                    rings[i * sides + s] = new FloraCorner { point = path[i] + outward * radius, normal = outward, grain = new Vector3(Mathf.Cos(angle) * radii[i] * style.fibre.x, travelled * style.fibre.y + style.phase * 3f, Mathf.Sin(angle) * radii[i] * style.fibre.x) };
                }
            }
            for (int i = 0; i < count - 1; i++)
            {
                Vector3 interior = (path[i] + path[i + 1]) * 0.5f;
                float along = (i + 0.5f) / (count - 1);
                for (int s = 0; s < sides; s++)
                {
                    int n = (s + 1) % sides;
                    FloraCorner a = rings[i * sides + s];
                    FloraCorner b = rings[i * sides + n];
                    FloraCorner c = rings[(i + 1) * sides + n];
                    FloraCorner d = rings[(i + 1) * sides + s];
                    Face(a, b, c, interior, along, style.paint, style.coat, style.grain);
                    Face(a, c, d, interior, along, style.paint, style.coat, style.grain);
                }
            }
            if (style.capEnd >= 0f && radii[count - 1] > 0.0005f) Cap(rings, (count - 1) * sides, sides, path[count - 1], forward * radii[count - 1], style.capEnd, 1f, style);
            if (style.capStart >= 0f && radii[0] > 0.0005f) Cap(rings, 0, sides, path[0], startForward * -radii[0], style.capStart, 0f, style);
        }

        void Cap(
            FloraCorner[] rings,
            int first,
            int sides,
            Vector3 middle,
            Vector3 way,
            float rise,
            float along,
            TubeStyle style)
        {
            Vector3 apex = middle + way * rise;
            Vector3 inside = middle - way;
            FloraPaint paint = style.cap ?? style.paint;
            bool cut = style.cap != null;
            FloraCoat coat = cut ? null : style.coat;
            int bands = style.rings != null && high && !charred ? style.rings.Length : 1;
            Vector3 facing = way.normalized;
            for (int band = 0; band < bands; band++)
            {
                float outer = band == 0 ? 0f : Mathf.Pow(band / (float)bands, 1.35f) + 0.06f;
                float inner = Mathf.Pow((band + 1f) / bands, 1.35f) + 0.06f;
                FloraPaint tone = bands > 1 ? Solid(style.rings[band]) : paint;
                for (int s = 0; s < sides; s++)
                {
                    FloraCorner a = rings[first + s];
                    FloraCorner b = rings[first + (s + 1) % sides];
                    var tip = new FloraCorner { point = apex, normal = facing, grain = (a.grain + b.grain) * 0.5f };
                    FloraCorner outerA = Between(a, tip, outer);
                    FloraCorner outerB = Between(b, tip, outer);
                    if (band == bands - 1)
                    {
                        Face(outerA, outerB, tip, inside, along, tone, coat, cut ? 0f : style.grain);
                        continue;
                    }
                    FloraCorner innerA = Between(a, tip, inner);
                    FloraCorner innerB = Between(b, tip, inner);
                    Face(outerA, outerB, innerB, inside, along, tone, coat, 0f);
                    Face(outerA, innerB, innerA, inside, along, tone, coat, 0f);
                }
            }
        }

        static FloraCorner Between(FloraCorner a, FloraCorner b, float t) => new FloraCorner { point = Vector3.Lerp(a.point, b.point, t), normal = Vector3.Lerp(a.normal, b.normal, t).normalized, grain = Vector3.Lerp(a.grain, b.grain, t) };

        public void Clump(Vector3 center, Vector3 radii, ClumpStyle style, int seed) => Clump(center, Quaternion.identity, radii, style, seed);

        public void Clump(Vector3 center, Quaternion rotation, Vector3 radii, ClumpStyle style, int seed)
        {
            if (charred) return;
            int detail = high ? 1 : 0;
            IList<Vector3> points = far ? octahedronPoints : SpherePoints(detail);
            IList<int> faces = far ? octahedronFaces : SphereFaces(detail);
            var random = new System.Random(seed);
            var shaped = new FloraCorner[points.Count];
            float shrink = far ? 0.9f : 1f;
            Quaternion spin = far ? Quaternion.Euler(25f + (seed & 31), (seed >> 5) % 360, (seed >> 3) % 40) : Quaternion.identity;
            for (int i = 0; i < points.Count; i++)
            {
                float scale = (1f + ((float)random.NextDouble() * 2f - 1f) * style.jitter) * shrink;
                Vector3 offset = Vector3.Scale(spin * points[i] * scale, radii);
                if (offset.y < 0f) offset.y *= 1f - style.flatten;
                Vector3 round = spin * points[i];
                shaped[i] = new FloraCorner { point = center + rotation * offset, normal = (rotation * new Vector3(round.x / radii.x, round.y / radii.y, round.z / radii.z)).normalized };
            }
            for (int f = 0; f < faces.Count; f += 3)
            {
                FloraCorner a = shaped[faces[f]];
                FloraCorner b = shaped[faces[f + 1]];
                FloraCorner c = shaped[faces[f + 2]];
                float along = Mathf.Clamp01(((a.point.y + b.point.y + c.point.y) / 3f - (center.y - radii.y)) / Mathf.Max(0.01f, radii.y * 2f));
                Face(a, b, c, center, along, style.paint, style.coat, 0f);
            }
            Grow(center, Mathf.Max(radii.x, radii.z) * (1f + style.jitter * 0.5f));
        }

        public void Skirt(Vector3 center, float height, float radius, float phase, SkirtStyle style)
        {
            if (charred)
            {
                BareTier(center, height, radius, phase, style);
                return;
            }
            if (far)
            {
                FarSkirt(center, height, radius, phase, style);
                return;
            }
            int count = style.points * 2;
            Vector3 apex = center + Vector3.up * height;
            var rim = new Vector3[count];
            var upper = new Vector3[count];
            var lower = new Vector3[count];
            int phaseKey = Mathf.RoundToInt(phase * 1000f);
            for (int i = 0; i < count; i++)
            {
                float wobble = (WorldNoise.Hash01(i, phaseKey, salt) - 0.5f) * 2f * style.jitter;
                float angle = phase + (i + wobble * 0.6f) * Mathf.PI / style.points;
                bool tip = i % 2 == 0;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float reach = (tip ? radius : radius * style.inner) * (1f + (tip ? wobble : wobble * 0.4f));
                rim[i] = center + direction * reach + Vector3.down * (tip ? style.droop * (1f + wobble) : 0f);
                upper[i] = Vector3.Lerp(apex, rim[i], tip ? style.bandLine : style.bandLine * 0.82f);
                lower[i] = Vector3.Lerp(apex, rim[i], tip ? style.bandEnd : Mathf.Min(0.97f, style.bandEnd * 1.1f));
                Grow(rim[i], 0f);
            }
            Vector3 interior = center + Vector3.up * (height * 0.32f);
            Vector3 hub = center + Vector3.up * (height * 0.2f);
            FloraPaint band = style.band ?? style.paint;
            for (int i = 0; i < count; i++)
            {
                int n = (i + 1) % count;
                Face(apex, upper[i], upper[n], interior, 1f, style.paint);
                Face(upper[i], lower[i], lower[n], interior, 0.7f, band);
                Face(upper[i], lower[n], upper[n], interior, 0.7f, band);
                Face(lower[i], rim[i], rim[n], interior, 0.3f, style.paint);
                Face(lower[i], rim[n], lower[n], interior, 0.3f, style.paint);
                Face(rim[i], rim[n], hub, apex, 0f, style.under);
            }
        }

        void FarSkirt(Vector3 center, float height, float radius, float phase, SkirtStyle style)
        {
            const int count = 8;
            Vector3 apex = center + Vector3.up * height;
            Vector3 hub = center + Vector3.up * (height * 0.2f);
            Vector3 interior = center + Vector3.up * (height * 0.32f);
            var rim = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                float angle = phase + i * Mathf.PI * 2f / count;
                bool tip = i % 2 == 0;
                rim[i] = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (radius * (tip ? 0.92f : 0.68f)) + Vector3.down * (tip ? style.droop : 0f);
                Grow(rim[i], 0f);
            }
            for (int i = 0; i < count; i++)
            {
                int n = (i + 1) % count;
                Face(apex, rim[i], rim[n], interior, 1f, style.band != null && i % 2 == 0 ? style.band : style.paint);
                Face(rim[i], rim[n], hub, apex, 0f, style.under);
            }
        }

        public void Frond(Vector3 origin, float yaw, float pitch, float length, FrondStyle style)
        {
            if (charred)
            {
                BareRib(origin, yaw, pitch, length, style);
                return;
            }
            int segments = far ? Mathf.Min(2, Mathf.Max(1, style.segments)) : Mathf.Max(1, style.segments);
            var heading = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw));
            var side = new Vector3(heading.z, 0f, -heading.x);
            var spine = new Vector3[segments + 1];
            var left = new Vector3[segments + 1];
            var right = new Vector3[segments + 1];
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float rise = Mathf.Sin(pitch) * t - style.droop * t * t;
                spine[i] = origin + heading * (Mathf.Cos(pitch) * length * t) + Vector3.up * (rise * length);
                float w = style.width * Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.72f));
                if (style.serrate && !far && i % 2 == 1) w *= 0.58f;
                Vector3 sag = Vector3.down * (w * style.fold);
                left[i] = spine[i] + side * w + sag;
                right[i] = spine[i] - side * w + sag;
                Grow(spine[i], w);
            }
            for (int i = 0; i < segments; i++)
            {
                Blade(spine[i], left[i], left[i + 1], style.front, style.back);
                Blade(spine[i], left[i + 1], spine[i + 1], style.front, style.back);
                Blade(spine[i], spine[i + 1], right[i + 1], style.front, style.back);
                Blade(spine[i], right[i + 1], right[i], style.front, style.back);
            }
        }

        public void Spikes(Vector3 center, float length, float radius, int count, int seed, FloraPaint paint)
        {
            if (far) return;
            if (charred) count /= 3;
            var random = new System.Random(seed);
            var style = new TubeStyle { sides = 3, paint = paint };
            for (int i = 0; i < count; i++)
            {
                float angle = i * 2.39996f + (float)random.NextDouble() * 0.5f;
                float up = Mathf.Clamp(Mathf.Lerp(-0.25f, 1f, (i + 0.5f) / count) + ((float)random.NextDouble() - 0.5f) * 0.2f, -0.6f, 1f);
                float ring = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up));
                var direction = new Vector3(Mathf.Cos(angle) * ring, up, Mathf.Sin(angle) * ring);
                Vector3 end = center + direction * (length * (0.75f + (float)random.NextDouble() * 0.4f));
                style.phase = angle;
                Tube(new[] { center, end }, new[] { radius, 0f }, style);
                Grow(end, 0f);
            }
        }

        static List<Vector3> SpherePoints(int detail)
        {
            Prepare(detail);
            return spherePoints[detail];
        }

        static List<int> SphereFaces(int detail)
        {
            Prepare(detail);
            return sphereFaces[detail];
        }

        static void Prepare(int detail)
        {
            if (spherePoints[detail] != null) return;
            float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
            var points = new List<Vector3>
            {
                new Vector3(-1f, t, 0f), new Vector3(1f, t, 0f), new Vector3(-1f, -t, 0f), new Vector3(1f, -t, 0f),
                new Vector3(0f, -1f, t), new Vector3(0f, 1f, t), new Vector3(0f, -1f, -t), new Vector3(0f, 1f, -t),
                new Vector3(t, 0f, -1f), new Vector3(t, 0f, 1f), new Vector3(-t, 0f, -1f), new Vector3(-t, 0f, 1f)
            };
            for (int i = 0; i < points.Count; i++) points[i] = points[i].normalized;
            var faces = new List<int>
            {
                0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11,
                1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
                3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9,
                4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1
            };
            for (int level = 0; level < detail; level++)
            {
                var cache = new Dictionary<long, int>();
                var result = new List<int>(faces.Count * 4);
                for (int f = 0; f < faces.Count; f += 3)
                {
                    int a = faces[f];
                    int b = faces[f + 1];
                    int c = faces[f + 2];
                    int ab = Midpoint(points, cache, a, b);
                    int bc = Midpoint(points, cache, b, c);
                    int ca = Midpoint(points, cache, c, a);
                    result.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
                }
                faces = result;
            }
            spherePoints[detail] = points;
            sphereFaces[detail] = faces;
        }

        static int Midpoint(List<Vector3> points, Dictionary<long, int> cache, int a, int b)
        {
            long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
            if (cache.TryGetValue(key, out int index)) return index;
            index = points.Count;
            points.Add(((points[a] + points[b]) * 0.5f).normalized);
            cache[key] = index;
            return index;
        }
    }
}
