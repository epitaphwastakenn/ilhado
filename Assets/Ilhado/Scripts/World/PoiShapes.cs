using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public readonly struct Hoop
    {
        public readonly float y;
        public readonly float x;
        public readonly float z;
        public readonly float cut;
        public readonly Swatch side;
        public readonly Swatch edge;
        public readonly float shiftX;
        public readonly float shiftZ;

        public Hoop(float y, float x, float z, float cut, Swatch side) : this(y, x, z, cut, side, side, 0f, 0f) { }

        public Hoop(float y, float x, float z, float cut, Swatch side, Swatch edge) : this(y, x, z, cut, side, edge, 0f, 0f) { }

        public Hoop(
            float y,
            float x,
            float z,
            float cut,
            Swatch side,
            Swatch edge,
            float shiftX,
            float shiftZ)
        {
            this.y = y;
            this.x = x;
            this.z = z;
            this.cut = cut;
            this.side = side;
            this.edge = edge;
            this.shiftX = shiftX;
            this.shiftZ = shiftZ;
        }
    }

    public readonly struct Spin
    {
        public readonly float radius;
        public readonly float y;
        public readonly Swatch swatch;

        public Spin(float radius, float y, Swatch swatch)
        {
            this.radius = radius;
            this.y = y;
            this.swatch = swatch;
        }
    }

    [NoAutoStaticsCleanup]
    public static class PoiShapes
    {
        public const int capNone = 0;
        public const int capLow = 1;
        public const int capHigh = 2;
        public const int capBoth = 3;
        const int maxSides = 32;
        const int maxOutline = 48;

        public static readonly Quaternion toFront = Quaternion.Euler(90f, 0f, 0f);
        public static readonly Quaternion toBack = Quaternion.Euler(-90f, 0f, 0f);
        public static readonly Quaternion toRight = Quaternion.Euler(0f, 0f, -90f);

        static Vector3[] last = new Vector3[maxSides];
        static Vector3[] next = new Vector3[maxSides];
        static readonly Vector2[] outer = new Vector2[maxOutline];
        static readonly Vector2[] inner = new Vector2[maxOutline];
        static readonly List<int> ears = new List<int>(maxOutline);

        public static Quaternion Yaw(float degrees) => Quaternion.Euler(0f, degrees, 0f);

        public static Quaternion Pitch(float degrees) => Quaternion.Euler(degrees, 0f, 0f);

        public static Quaternion Roll(float degrees) => Quaternion.Euler(0f, 0f, degrees);

        static void Swap() => (last, next) = (next, last);

        static void Fill(in Hoop hoop, Vector3 origin, Quaternion rotation)
        {
            Vector3 right = rotation * Vector3.right;
            Vector3 forward = rotation * Vector3.forward;
            Vector3 center = origin + rotation * new Vector3(hoop.shiftX, hoop.y, hoop.shiftZ);
            float cut = Mathf.Min(hoop.cut, Mathf.Min(hoop.x, hoop.z));
            float x = hoop.x - cut;
            float z = hoop.z - cut;
            next[0] = center + right * hoop.x - forward * z;
            next[1] = center + right * hoop.x + forward * z;
            next[2] = center + right * x + forward * hoop.z;
            next[3] = center - right * x + forward * hoop.z;
            next[4] = center - right * hoop.x + forward * z;
            next[5] = center - right * hoop.x - forward * z;
            next[6] = center - right * x - forward * hoop.z;
            next[7] = center + right * x - forward * hoop.z;
        }

        static void Cap(MeshKit kit, Vector3[] ring, int count, bool high, Swatch swatch)
        {
            for (int i = 1; i < count - 1; i++)
            {
                if (high) kit.Triangle(ring[0], ring[i + 1], ring[i], swatch);
                else kit.Triangle(ring[0], ring[i], ring[i + 1], swatch);
            }
        }

        public static void Loft(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Swatch low,
            Swatch high,
            int caps,
            ReadOnlySpan<Hoop> hoops)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 origin = f.At(center);
            Quaternion rotation = f.rotation * turn;
            var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var max = -min;
            for (int h = 0; h < hoops.Length; h++)
            {
                ref readonly Hoop hoop = ref hoops[h];
                Fill(hoop, origin, rotation);
                min = Vector3.Min(min, new Vector3(hoop.shiftX - hoop.x, hoop.y, hoop.shiftZ - hoop.z));
                max = Vector3.Max(max, new Vector3(hoop.shiftX + hoop.x, hoop.y, hoop.shiftZ + hoop.z));
                if (h == 0)
                {
                    if ((caps & capLow) != 0) Cap(kit, next, 8, false, low);
                }
                else
                {
                    for (int i = 0; i < 8; i++)
                    {
                        int j = (i + 1) & 7;
                        Swatch swatch = (i & 1) == 0 ? hoop.side : hoop.edge;
                        kit.Quad(last[i], next[i], next[j], last[j], swatch);
                    }
                }
                Swap();
            }
            if ((caps & capHigh) != 0) Cap(kit, last, 8, true, high);
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, origin + rotation * ((min + max) * 0.5f), rotation, (max - min) * 0.5f, hoops[Mathf.Min(1, hoops.Length - 1)].side);
        }

        public static void Block(this ItemFrame f, Vector3 center, Vector3 size, float cut, Swatch swatch) => Block(f, center, Quaternion.identity, size, cut, swatch, PoiTones.Light(swatch), PoiTones.Dark(swatch));

        public static void Block(this ItemFrame f, Vector3 center, Quaternion turn, Vector3 size, float cut, Swatch swatch) => Block(f, center, turn, size, cut, swatch, PoiTones.Light(swatch), PoiTones.Dark(swatch));

        public static void Block(
            this ItemFrame f,
            Vector3 center,
            Vector3 size,
            float cut,
            Swatch swatch,
            Swatch light,
            Swatch dark) => Block(f, center, Quaternion.identity, size, cut, swatch, light, dark);

        public static void Block(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Vector3 size,
            float cut,
            Swatch swatch,
            Swatch light,
            Swatch dark)
        {
            Vector3 half = size * 0.5f;
            cut = Mathf.Min(cut, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.92f);
            Loft(f, center, turn, dark, swatch, capBoth, stackalloc Hoop[]
            {
                new Hoop(-half.y, half.x - cut, half.z - cut, 0f, dark),
                new Hoop(cut - half.y, half.x, half.z, cut, dark),
                new Hoop(half.y - cut, half.x, half.z, cut, swatch, light),
                new Hoop(half.y, half.x - cut, half.z - cut, 0f, light)
            });
        }

        public static void Stand(this ItemFrame f, Vector3 foot, Vector3 size, float cut, Swatch swatch) => Stand(f, foot, Quaternion.identity, size, cut, swatch, PoiTones.Light(swatch));

        public static void Stand(
            this ItemFrame f,
            Vector3 foot,
            Quaternion turn,
            Vector3 size,
            float cut,
            Swatch swatch,
            Swatch light)
        {
            float x = size.x * 0.5f;
            float z = size.z * 0.5f;
            cut = Mathf.Min(cut, Mathf.Min(size.y, Mathf.Min(x, z)) * 0.92f);
            Loft(f, foot, turn, swatch, swatch, capHigh, stackalloc Hoop[]
            {
                new Hoop(0f, x, z, cut, swatch),
                new Hoop(size.y - cut, x, z, cut, swatch, light),
                new Hoop(size.y, x - cut, z - cut, 0f, light)
            });
        }

        public static void Board(this ItemFrame f, Vector3 center, Vector3 size, float cut, Swatch swatch) => Board(f, center, Quaternion.identity, size, cut, swatch, PoiTones.Light(swatch));

        public static void Board(this ItemFrame f, Vector3 center, Quaternion turn, Vector3 size, float cut, Swatch swatch) => Board(f, center, turn, size, cut, swatch, PoiTones.Light(swatch));

        public static void Board(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Vector3 size,
            float cut,
            Swatch swatch,
            Swatch light)
        {
            Vector3 half = size * 0.5f;
            cut = Mathf.Min(cut, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.92f);
            Loft(f, center, turn, PoiTones.Dark(swatch), swatch, capBoth, stackalloc Hoop[]
            {
                new Hoop(-half.y, half.x, half.z, 0f, swatch),
                new Hoop(half.y - cut, half.x, half.z, 0f, swatch),
                new Hoop(half.y, half.x - cut, half.z - cut, 0f, light)
            });
        }

        public static void Cushion(this ItemFrame f, Vector3 center, Vector3 size, float round, Swatch swatch) => Cushion(f, center, Quaternion.identity, size, round, swatch, PoiTones.Light(swatch), PoiTones.Dark(swatch));

        public static void Cushion(this ItemFrame f, Vector3 center, Quaternion turn, Vector3 size, float round, Swatch swatch) => Cushion(f, center, turn, size, round, swatch, PoiTones.Light(swatch), PoiTones.Dark(swatch));

        public static void Cushion(
            this ItemFrame f,
            Vector3 center,
            Vector3 size,
            float round,
            Swatch swatch,
            Swatch light,
            Swatch dark) => Cushion(f, center, Quaternion.identity, size, round, swatch, light, dark);

        public static void Cushion(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Vector3 size,
            float round,
            Swatch swatch,
            Swatch light,
            Swatch dark)
        {
            Vector3 half = size * 0.5f;
            round = Mathf.Min(round, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.95f);
            float soft = round * 0.42f;
            Loft(f, center, turn, dark, swatch, capBoth, stackalloc Hoop[]
            {
                new Hoop(-half.y, half.x - round, half.z - round, soft, dark),
                new Hoop(soft - half.y, half.x - soft * 0.5f, half.z - soft * 0.5f, round, dark),
                new Hoop(0f, half.x, half.z, round, swatch),
                new Hoop(half.y - round * 0.75f, half.x - soft * 0.4f, half.z - soft * 0.4f, round, swatch),
                new Hoop(half.y - soft * 0.35f, half.x - round, half.z - round, round, light),
                new Hoop(half.y, half.x - round * 2.1f, half.z - round * 2.1f, round * 0.6f, swatch)
            });
        }

        public static void Lathe(this ItemFrame f, Vector3 foot, int sides, ReadOnlySpan<Spin> profile) => Lathe(f, foot, Quaternion.identity, sides, 0f, profile);

        public static void Lathe(this ItemFrame f, Vector3 foot, Quaternion turn, int sides, ReadOnlySpan<Spin> profile) => Lathe(f, foot, turn, sides, 0f, profile);

        public static void Lathe(this ItemFrame f, Vector3 foot, Quaternion turn, int sides, float twist, ReadOnlySpan<Spin> profile)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 origin = f.At(foot);
            Quaternion rotation = f.rotation * turn;
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;
            Vector3 forward = rotation * Vector3.forward;
            sides = Mathf.Clamp(sides, 3, maxSides);
            float reach = 0f;
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int k = 0; k < profile.Length; k++)
            {
                ref readonly Spin point = ref profile[k];
                Vector3 center = origin + up * point.y;
                reach = Mathf.Max(reach, point.radius);
                low = Mathf.Min(low, point.y);
                high = Mathf.Max(high, point.y);
                for (int i = 0; i < sides; i++)
                {
                    float angle = (i + 0.5f) * Mathf.PI * 2f / sides + twist;
                    next[i] = center + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * point.radius;
                }
                if (k > 0)
                {
                    for (int i = 0; i < sides; i++)
                    {
                        int j = (i + 1) % sides;
                        kit.Quad(last[i], next[i], next[j], last[j], point.swatch);
                    }
                }
                Swap();
            }
            if (!f.b.noting) return;
            bool upright = up.y > 0.999f;
            f.b.NoteRange(start, upright ? PartShape.Prism : PartShape.Box, origin + up * ((low + high) * 0.5f), upright ? Quaternion.identity : rotation, new Vector3(reach, (high - low) * 0.5f, reach) * (upright ? 1f : 0.96f), profile[Mathf.Min(1, profile.Length - 1)].swatch);
        }

        static Vector3[] sheetFront = new Vector3[96];
        static Vector3[] sheetBack = new Vector3[96];

        public static void Sheet(
            this ItemFrame f,
            int columns,
            int rows,
            Vector3 interior,
            Swatch front,
            Swatch back,
            Swatch edge,
            Func<float, float, Vector3> at)
        {
            const float thick = 0.016f;
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            int width = columns + 1;
            int count = width * (rows + 1);
            if (sheetFront.Length < count)
            {
                sheetFront = new Vector3[count];
                sheetBack = new Vector3[count];
            }
            float side = 0f;
            for (int k = 0; k <= rows; k++)
            {
                float v = SheetRow(k, rows);
                for (int i = 0; i < width; i++)
                {
                    float u = i / (float)columns;
                    Vector3 point = at(u, v);
                    Vector3 normal = SheetNormal(at, u, v);
                    side += Vector3.Dot(normal, point - interior);
                    sheetFront[k * width + i] = point;
                    sheetBack[k * width + i] = normal;
                }
            }
            float sign = side < 0f ? -1f : 1f;
            for (int i = 0; i < count; i++)
            {
                Vector3 point = sheetFront[i];
                sheetFront[i] = f.At(point);
                sheetBack[i] = f.At(point - sheetBack[i] * (sign * thick));
            }
            for (int k = 0; k < rows; k++)
            {
                bool hem = rows > 1 && k == rows - 1;
                for (int i = 0; i < columns; i++)
                {
                    int a = k * width + i;
                    int d = a + width;
                    if (sign > 0f)
                    {
                        kit.Quad(sheetFront[a], sheetFront[a + 1], sheetFront[d + 1], sheetFront[d], hem ? edge : front);
                        kit.Quad(sheetBack[d], sheetBack[d + 1], sheetBack[a + 1], sheetBack[a], hem ? edge : back);
                    }
                    else
                    {
                        kit.Quad(sheetFront[d], sheetFront[d + 1], sheetFront[a + 1], sheetFront[a], hem ? edge : front);
                        kit.Quad(sheetBack[a], sheetBack[a + 1], sheetBack[d + 1], sheetBack[d], hem ? edge : back);
                    }
                }
            }
            for (int i = 0; i < columns; i++)
            {
                int low = rows * width + i;
                SheetEdge(kit, low, low + 1, sheetFront[low] - sheetFront[low - width], edge);
                SheetEdge(kit, i, i + 1, sheetFront[i] - sheetFront[i + width], edge);
            }
            for (int k = 0; k < rows; k++)
            {
                int a = k * width;
                SheetEdge(kit, a, a + width, sheetFront[a + width] - sheetFront[a + width + 1], edge);
                SheetEdge(kit, a + columns, a + columns + width, sheetFront[a + columns + width] - sheetFront[a + columns + width - 1], edge);
            }
            if (!f.b.noting) return;
            Bounds bounds = Reach(f, start);
            f.b.NoteRange(start, PartShape.Box, f.At(bounds.center), f.rotation, bounds.extents, front);
        }

        static Bounds Reach(ItemFrame f, int start) => f.b.kit.Range(start, Matrix4x4.TRS(f.b.World(f.origin), f.b.rotation * f.rotation, Vector3.one).inverse);

        static float SheetRow(int k, int rows) => rows < 2 ? k : k == rows ? 1f : k * 0.95f / (rows - 1f);

        static Vector3 SheetNormal(Func<float, float, Vector3> at, float u, float v)
        {
            u = Mathf.Clamp(u, 0.05f, 0.95f);
            v = Mathf.Clamp(v, 0.14f, 0.95f);
            return Vector3.Cross(at(u + 0.04f, v) - at(u - 0.04f, v), at(u, v + 0.04f) - at(u, v - 0.04f)).normalized;
        }

        static void SheetEdge(MeshKit kit, int a, int b, Vector3 outward, Swatch edge)
        {
            if ((sheetFront[a] - sheetFront[b]).sqrMagnitude < 0.000001f) return;
            kit.QuadFacing(sheetFront[a], sheetFront[b], sheetBack[b], sheetBack[a], outward, edge);
        }

        public static void Arc(
            this ItemFrame f,
            Vector3 center,
            float from,
            float to,
            float inner,
            float outer,
            float low,
            float high,
            float cut,
            Swatch swatch)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 p = new Vector3(Mathf.Cos(from * Mathf.Deg2Rad), 0f, Mathf.Sin(from * Mathf.Deg2Rad));
            Vector3 q = new Vector3(Mathf.Cos(to * Mathf.Deg2Rad), 0f, Mathf.Sin(to * Mathf.Deg2Rad));
            Vector3 bottom = Vector3.up * low;
            Vector3 shoulder = Vector3.up * (high - cut);
            Vector3 top = Vector3.up * high;
            Vector3 middle = f.At(center + (p + q) * ((inner + outer) * 0.25f) + Vector3.up * ((low + high) * 0.5f));
            Vector3 At(Vector3 local) => f.At(center + local);
            Swatch light = PoiTones.Light(swatch);
            Swatch dark = PoiTones.Dark(swatch);
            kit.QuadAround(At(p * outer + bottom), At(q * outer + bottom), At(q * outer + shoulder), At(p * outer + shoulder), middle, swatch);
            if (cut > 0f) kit.QuadAround(At(p * outer + shoulder), At(q * outer + shoulder), At(q * (outer - cut) + top), At(p * (outer - cut) + top), middle, light);
            kit.QuadAround(At(p * inner + top), At(q * inner + top), At(q * (outer - cut) + top), At(p * (outer - cut) + top), middle, light);
            kit.QuadAround(At(p * inner + bottom), At(q * inner + bottom), At(q * inner + top), At(p * inner + top), middle, dark);
            kit.QuadAround(At(p * inner + bottom), At(p * outer + bottom), At(p * outer + shoulder), At(p * inner + top), middle, dark);
            kit.QuadAround(At(q * inner + bottom), At(q * outer + bottom), At(q * outer + shoulder), At(q * inner + top), middle, dark);
            if (low > 0.02f) kit.QuadAround(At(p * inner + bottom), At(q * inner + bottom), At(q * outer + bottom), At(p * outer + bottom), middle, dark);
            if (!f.b.noting) return;
            Bounds bounds = Reach(f, start);
            f.b.NoteRange(start, PartShape.Box, f.At(bounds.center), f.rotation, bounds.extents, swatch);
        }

        public static void Canopy(
            this ItemFrame f,
            Vector3 foot,
            int sides,
            float radius,
            float crown,
            float rise,
            float curve,
            int courses,
            Swatch main,
            Swatch other,
            Swatch trim)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 Rim(int k, float t, float lift)
            {
                float angle = (k + 0.5f) * Mathf.PI * 2f / sides;
                float r = Mathf.Lerp(radius, crown, t);
                return foot + new Vector3(Mathf.Sin(angle) * r, lift + rise * ((1f - curve) * t + curve * t * t), Mathf.Cos(angle) * r);
            }
            Vector3 inside = f.At(foot + Vector3.down * Mathf.Max(0.6f, rise));
            Vector3 lip = f.rotation * Vector3.up * 0.045f;
            for (int k = 0; k < sides; k++)
            {
                for (int row = 0; row < courses; row++)
                {
                    float t0 = row / (float)courses;
                    float t1 = (row + 1f) / courses;
                    Vector3 a = f.At(Rim(k, t0, 0.045f));
                    Vector3 b = f.At(Rim(k + 1, t0, 0.045f));
                    Vector3 c = f.At(Rim(k + 1, t1, 0f));
                    Vector3 d = f.At(Rim(k, t1, 0f));
                    Swatch tone = (row + k) % 2 == 0 ? main : other;
                    kit.QuadAround(a, b, c, d, inside, tone);
                    kit.QuadAround(a - lip, b - lip, b, a, inside, PoiTones.Dark(other));
                    f.Pipe(0.045f, 5, trim, false, stackalloc Vector3[] { Rim(k, t0, 0.055f), Rim(k, t1, 0.055f) });
                }
                Vector3 low = f.At(Rim(k, 0f, 0f));
                Vector3 next = f.At(Rim(k + 1, 0f, 0f));
                kit.TriangleFacing(f.At(foot), low, next, f.rotation * Vector3.down, PoiTones.Dark(other));
            }
            if (!f.b.noting) return;
            Bounds bounds = Reach(f, start);
            f.b.NoteRange(start, PartShape.Box, f.At(bounds.center), f.rotation, bounds.extents, main);
        }

        public static void Stripe(this ItemFrame f, Vector3 center, Vector3 size, float cut, Swatch swatch)
        {
            float x = size.x * 0.5f;
            float y = size.y * 0.5f;
            f.Shape(center, Quaternion.identity, size.z, 0f, swatch, stackalloc Vector2[] { new Vector2(-x, -y), new Vector2(x, -y), new Vector2(x, y - cut), new Vector2(x - cut, y), new Vector2(cut - x, y), new Vector2(-x, y - cut) });
        }

        public static void Staves(
            this ItemFrame f,
            Vector3 foot,
            Quaternion turn,
            int sides,
            Swatch main,
            Swatch other,
            ReadOnlySpan<Spin> profile)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 origin = f.At(foot);
            Quaternion rotation = f.rotation * turn;
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;
            Vector3 forward = rotation * Vector3.forward;
            sides = Mathf.Clamp(sides, 3, maxSides);
            float reach = 0f;
            for (int k = 0; k < profile.Length; k++)
            {
                ref readonly Spin point = ref profile[k];
                Vector3 center = origin + up * point.y;
                reach = Mathf.Max(reach, point.radius);
                for (int i = 0; i < sides; i++)
                {
                    float angle = (i + 0.5f) * Mathf.PI * 2f / sides;
                    next[i] = center + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * point.radius;
                }
                if (k > 0)
                {
                    for (int i = 0; i < sides; i++)
                    {
                        int j = (i + 1) % sides;
                        kit.Quad(last[i], next[i], next[j], last[j], point.swatch == main && (i & 1) == 1 ? other : point.swatch);
                    }
                }
                Swap();
            }
            if (!f.b.noting) return;
            float low = profile[0].y;
            float high = profile[profile.Length - 1].y;
            f.b.NoteRange(start, up.y > 0.999f ? PartShape.Prism : PartShape.Box, origin + up * ((low + high) * 0.5f), up.y > 0.999f ? Quaternion.identity : rotation, new Vector3(reach, Mathf.Abs(high - low) * 0.5f, reach), main);
        }

        public static void Drum(
            this ItemFrame f,
            Vector3 foot,
            float radius,
            float height,
            int sides,
            float cut,
            Swatch swatch) => Drum(f, foot, Quaternion.identity, radius, height, sides, cut, swatch, PoiTones.Light(swatch));

        public static void Drum(
            this ItemFrame f,
            Vector3 foot,
            Quaternion turn,
            float radius,
            float height,
            int sides,
            float cut,
            Swatch swatch) => Drum(f, foot, turn, radius, height, sides, cut, swatch, PoiTones.Light(swatch));

        public static void Drum(
            this ItemFrame f,
            Vector3 foot,
            Quaternion turn,
            float radius,
            float height,
            int sides,
            float cut,
            Swatch swatch,
            Swatch light)
        {
            cut = Mathf.Min(cut, Mathf.Min(radius, height) * 0.9f);
            Lathe(f, foot, turn, sides, stackalloc Spin[]
            {
                new Spin(0f, 0f, swatch),
                new Spin(radius, 0f, PoiTones.Dark(swatch)),
                new Spin(radius, height - cut, swatch),
                new Spin(radius - cut, height, light),
                new Spin(0f, height, swatch)
            });
        }

        public static void Pipe(this ItemFrame f, float radius, int sides, Swatch swatch, bool caps, ReadOnlySpan<Vector3> points)
        {
            if (points.Length < 2) return;
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            sides = Mathf.Clamp(sides, 3, 12);
            Vector3 along = (points[1] - points[0]).normalized;
            Vector3 u = Vector3.Cross(along, Mathf.Abs(along.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var max = -min;
            for (int k = 0; k < points.Length; k++)
            {
                Vector3 before = k > 0 ? (points[k] - points[k - 1]).normalized : (points[1] - points[0]).normalized;
                Vector3 after = k < points.Length - 1 ? (points[k + 1] - points[k]).normalized : before;
                Vector3 path = (before + after).normalized;
                if (path.sqrMagnitude < 0.5f) path = before;
                u = (u - path * Vector3.Dot(u, path)).normalized;
                Vector3 v = Vector3.Cross(u, path);
                float stretch = 1f / Mathf.Max(0.6f, Mathf.Sqrt(Mathf.Max(0f, (1f + Vector3.Dot(before, after)) * 0.5f)));
                for (int i = 0; i < sides; i++)
                {
                    float angle = (i + 0.5f) * Mathf.PI * 2f / sides;
                    next[i] = f.At(points[k] + (u * Mathf.Cos(angle) + v * Mathf.Sin(angle)) * (radius * stretch));
                }
                min = Vector3.Min(min, points[k]);
                max = Vector3.Max(max, points[k]);
                if (k == 0)
                {
                    if (caps) Cap(kit, next, sides, false, swatch);
                }
                else
                {
                    for (int i = 0; i < sides; i++)
                    {
                        int j = (i + 1) % sides;
                        kit.Quad(last[i], next[i], next[j], last[j], swatch);
                    }
                }
                Swap();
            }
            if (caps) Cap(kit, last, sides, true, swatch);
            if (!f.b.noting) return;
            if (points.Length == 2)
            {
                Vector3 delta = points[1] - points[0];
                float length = delta.magnitude;
                if (length < 0.001f) return;
                f.b.NoteRange(start, PartShape.Box, f.At((points[0] + points[1]) * 0.5f), f.rotation * Quaternion.LookRotation(delta / length, Mathf.Abs(delta.y) > length * 0.95f ? Vector3.forward : Vector3.up), new Vector3(radius * 0.92f, radius * 0.92f, length * 0.5f), swatch);
                return;
            }
            f.b.NoteRange(start, PartShape.Box, f.At((min + max) * 0.5f), f.rotation, (max - min) * 0.5f + Vector3.one * (radius * 0.9f), swatch);
        }

        public static void Leg(this ItemFrame f, Vector3 from, Vector3 to, float fromWidth, float toWidth, Swatch swatch) => Leg(f, from, to, new Vector2(fromWidth, fromWidth), new Vector2(toWidth, toWidth), swatch, capBoth);

        public static void Leg(
            this ItemFrame f,
            Vector3 from,
            Vector3 to,
            Vector2 fromSize,
            Vector2 toSize,
            Swatch swatch,
            int caps)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.001f) return;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, delta / length);
            Loft(f, from, turn, PoiTones.Dark(swatch), PoiTones.Light(swatch), caps, stackalloc Hoop[]
            {
                new Hoop(0f, fromSize.x * 0.5f, fromSize.y * 0.5f, 0f, swatch),
                new Hoop(length, toSize.x * 0.5f, toSize.y * 0.5f, 0f, swatch)
            });
        }

        public static void Bar(
            this ItemFrame f,
            Vector3 from,
            Vector3 to,
            float width,
            float height,
            float cut,
            Swatch swatch)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.001f) return;
            Vector3 along = delta / length;
            Quaternion turn = Quaternion.LookRotation(along, Mathf.Abs(along.y) > 0.95f ? Vector3.forward : Vector3.up);
            Block(f, (from + to) * 0.5f, turn, new Vector3(width, height, length), cut, swatch);
        }

        public static void Ball(this ItemFrame f, Vector3 center, Vector3 radii, int detail, Swatch swatch) => Lump(f, center, Quaternion.identity, radii, detail, 0f, 1, swatch);

        public static void Lump(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Vector3 radii,
            int detail,
            float jitter,
            int seed,
            Swatch swatch)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Matrix4x4 frame = kit.matrix;
            kit.matrix = frame * Matrix4x4.TRS(f.At(center), f.rotation * turn, Vector3.one);
            kit.Blob(Vector3.zero, radii, detail, jitter, seed, swatch);
            kit.matrix = frame;
            if (f.b.noting) f.b.NoteRange(start, PartShape.Blob, f.At(center), Quaternion.identity, radii * (1f + jitter), swatch);
        }

        public static void Mottled(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Vector3 radii,
            int detail,
            float jitter,
            int seed,
            Swatch body,
            Swatch top,
            Swatch under)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Matrix4x4 frame = kit.matrix;
            kit.matrix = frame * Matrix4x4.TRS(f.At(center), f.rotation * turn, Vector3.one);
            Quaternion back = Quaternion.Inverse(turn);
            Vector3 up = back * Vector3.up;
            kit.Blob(Vector3.zero, radii, detail, jitter, seed, direction =>
            {
                float height = Vector3.Dot(direction, up);
                return height > 0.42f ? top : height < -0.35f ? under : body;
            });
            kit.matrix = frame;
            if (f.b.noting) f.b.NoteRange(start, PartShape.Blob, f.At(center), Quaternion.identity, radii * (1f + jitter), body);
        }

        public static void Panel(
            this ItemFrame f,
            Vector3 center,
            Vector3 size,
            float rail,
            float sink,
            Swatch frame,
            Swatch field) => Panel(f, center, Quaternion.identity, size, rail, sink, frame, field);

        public static void Panel(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Vector3 size,
            float rail,
            float sink,
            Swatch frame,
            Swatch field)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 origin = f.At(center);
            Quaternion rotation = f.rotation * turn;
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;
            Vector3 front = rotation * Vector3.forward;
            float x = size.x * 0.5f;
            float y = size.y * 0.5f;
            float z = size.z * 0.5f;
            float cut = Mathf.Min(0.008f, Mathf.Min(rail * 0.4f, size.z * 0.4f));
            Swatch light = PoiTones.Light(frame);
            Swatch dark = PoiTones.Dark(frame);
            float slope = Mathf.Min(sink, Mathf.Min(x, y) * 0.3f);
            Quad4(origin, right, up, front, x, y, -z, last);
            Quad4(origin, right, up, front, x, y, z - cut, next);
            Belt(kit, frame, frame, frame);
            Quad4(origin, right, up, front, x - cut, y - cut, z, next);
            Belt(kit, light, light, dark);
            Quad4(origin, right, up, front, x - rail, y - rail, z, next);
            Belt(kit, frame, frame, frame);
            Quad4(origin, right, up, front, x - rail - slope, y - rail - slope, z - sink, next);
            Belt(kit, dark, dark, light);
            kit.Quad(last[0], last[3], last[2], last[1], field);
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, origin, rotation, size * 0.5f, frame);
        }

        static void Quad4(
            Vector3 origin,
            Vector3 right,
            Vector3 up,
            Vector3 front,
            float x,
            float y,
            float z,
            Vector3[] ring)
        {
            Vector3 center = origin + front * z;
            ring[0] = center + right * x - up * y;
            ring[1] = center - right * x - up * y;
            ring[2] = center - right * x + up * y;
            ring[3] = center + right * x + up * y;
        }

        static void Belt(MeshKit kit, Swatch top, Swatch sides, Swatch bottom)
        {
            for (int i = 0; i < 4; i++)
            {
                int j = (i + 1) & 3;
                Swatch swatch = i == 0 ? bottom : i == 2 ? top : sides;
                kit.Quad(last[i], next[i], next[j], last[j], swatch);
            }
            Swap();
        }

        public static void Shape(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            float depth,
            float cut,
            Swatch swatch,
            ReadOnlySpan<Vector2> outline) => Shape(f, center, turn, depth, cut, swatch, PoiTones.Light(swatch), swatch, outline);

        public static void Shape(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            float depth,
            float cut,
            Swatch side,
            Swatch edge,
            Swatch face,
            ReadOnlySpan<Vector2> outline)
        {
            int count = Mathf.Min(outline.Length, maxOutline);
            if (count < 3) return;
            float area = 0f;
            for (int i = 0; i < count; i++)
            {
                Vector2 p = outline[i];
                Vector2 q = outline[(i + 1) % count];
                area += p.x * q.y - q.x * p.y;
            }
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = -min;
            for (int i = 0; i < count; i++)
            {
                outer[i] = area < 0f ? outline[i] : outline[count - 1 - i];
                min = Vector2.Min(min, outer[i]);
                max = Vector2.Max(max, outer[i]);
            }
            cut = Mathf.Min(cut, depth * 0.45f);
            for (int i = 0; i < count; i++)
            {
                Vector2 before = (outer[i] - outer[(i + count - 1) % count]).normalized;
                Vector2 after = (outer[(i + 1) % count] - outer[i]).normalized;
                var normal = new Vector2(before.y + after.y, -before.x - after.x);
                float length = normal.magnitude;
                float scale = length > 0.001f ? 2f / Mathf.Max(0.8f, length * length) : 0f;
                inner[i] = outer[i] + normal * (cut * scale);
            }
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 origin = f.At(center);
            Quaternion rotation = f.rotation * turn;
            float half = depth * 0.5f;
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count;
                Vector3 a = origin + rotation * new Vector3(outer[i].x, outer[i].y, -half);
                Vector3 b = origin + rotation * new Vector3(outer[j].x, outer[j].y, -half);
                Vector3 c = origin + rotation * new Vector3(outer[j].x, outer[j].y, half - cut);
                Vector3 d = origin + rotation * new Vector3(outer[i].x, outer[i].y, half - cut);
                kit.Quad(a, d, c, b, side);
                if (cut <= 0f) continue;
                Vector3 e = origin + rotation * new Vector3(inner[j].x, inner[j].y, half);
                Vector3 g = origin + rotation * new Vector3(inner[i].x, inner[i].y, half);
                kit.Quad(d, g, e, c, edge);
            }
            Vector2[] top = cut > 0f ? inner : outer;
            Ears(count);
            for (int i = 0; i < ears.Count; i += 3)
            {
                Vector2 a = top[ears[i]];
                Vector2 b = top[ears[i + 1]];
                Vector2 c = top[ears[i + 2]];
                Vector3 depthwise = new Vector3(0f, 0f, half);
                kit.TriangleFacing(origin + rotation * ((Vector3)a + depthwise), origin + rotation * ((Vector3)b + depthwise), origin + rotation * ((Vector3)c + depthwise), rotation * Vector3.forward, face);
                a = outer[ears[i]];
                b = outer[ears[i + 1]];
                c = outer[ears[i + 2]];
                kit.TriangleFacing(origin + rotation * ((Vector3)a - depthwise), origin + rotation * ((Vector3)b - depthwise), origin + rotation * ((Vector3)c - depthwise), rotation * Vector3.back, face);
            }
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, origin + rotation * (Vector3)((min + max) * 0.5f), rotation, new Vector3((max.x - min.x) * 0.5f, (max.y - min.y) * 0.5f, half), side);
        }

        static readonly List<int> loop = new List<int>(maxOutline);

        static void Ears(int count)
        {
            ears.Clear();
            loop.Clear();
            for (int i = 0; i < count; i++) loop.Add(i);
            int guard = 0;
            while (loop.Count > 3 && guard++ < 400)
            {
                bool clipped = false;
                for (int i = 0; i < loop.Count; i++)
                {
                    int a = loop[(i + loop.Count - 1) % loop.Count];
                    int b = loop[i];
                    int c = loop[(i + 1) % loop.Count];
                    if (Cross(outer[a], outer[b], outer[c]) >= -1e-9f) continue;
                    bool empty = true;
                    for (int k = 0; k < loop.Count && empty; k++)
                    {
                        int p = loop[k];
                        if (p == a || p == b || p == c) continue;
                        empty = !(Cross(outer[a], outer[b], outer[p]) <= 0f && Cross(outer[b], outer[c], outer[p]) <= 0f && Cross(outer[c], outer[a], outer[p]) <= 0f);
                    }
                    if (!empty) continue;
                    ears.Add(a);
                    ears.Add(b);
                    ears.Add(c);
                    loop.RemoveAt(i);
                    clipped = true;
                    break;
                }
                if (!clipped) break;
            }
            for (int i = 1; i + 1 < loop.Count; i++)
            {
                ears.Add(loop[0]);
                ears.Add(loop[i]);
                ears.Add(loop[i + 1]);
            }
        }

        static float Cross(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        public static void Handle(
            this ItemFrame f,
            Vector3 center,
            float length,
            bool upright,
            float reach,
            float radius,
            Swatch swatch) => Handle(f, center, Quaternion.identity, length, upright, reach, radius, swatch);

        public static void Handle(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            float length,
            bool upright,
            float reach,
            float radius,
            Swatch swatch)
        {
            Vector3 along = turn * (upright ? Vector3.up : Vector3.right) * (length * 0.5f);
            Vector3 front = turn * Vector3.forward * reach;
            Pipe(f, radius, 4, swatch, false, stackalloc Vector3[] { center - along, center - along * 0.86f + front, center + along * 0.86f + front, center + along });
        }

        public static void Bolt(this ItemFrame f, Vector3 center, Quaternion turn, float radius, float height, Swatch swatch)
        {
            Lathe(f, center, turn, 6, stackalloc Spin[]
            {
                new Spin(radius, 0f, swatch),
                new Spin(radius * 0.86f, height, PoiTones.Dark(swatch)),
                new Spin(0f, height, swatch)
            });
        }

        public static void Louvres(
            this ItemFrame f,
            Vector3 center,
            Quaternion turn,
            Vector2 size,
            int count,
            float depth,
            Swatch slat,
            Swatch hollow)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 origin = f.At(center);
            Quaternion rotation = f.rotation * turn;
            Vector3 right = rotation * Vector3.right * (size.x * 0.5f);
            Vector3 up = rotation * Vector3.up;
            Vector3 front = rotation * Vector3.forward;
            float pitch = size.y / count;
            for (int i = 0; i < count; i++)
            {
                float low = -size.y * 0.5f + i * pitch;
                Vector3 back = origin + up * (low + pitch) - front * depth;
                Vector3 lip = origin + up * (low + pitch * 0.18f);
                Vector3 under = origin + up * low;
                Vector3 deep = origin + up * low - front * depth;
                kit.QuadFacing(back - right, back + right, lip + right, lip - right, front + up, slat);
                kit.QuadFacing(lip - right, lip + right, under + right, under - right, front, PoiTones.Light(slat));
                kit.QuadFacing(under - right, under + right, deep + right, deep - right, -up, hollow);
            }
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, origin - front * (depth * 0.5f), rotation, new Vector3(size.x * 0.5f, size.y * 0.5f, depth * 0.5f), slat);
        }

        public static void Mosaic(this ItemFrame f, Vector3 center, Quaternion turn, Vector2 size, string[] rows, Func<char, Swatch> paint)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 origin = f.At(center);
            Quaternion rotation = f.rotation * turn;
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;
            Vector3 front = rotation * Vector3.forward;
            int height = rows.Length;
            int width = rows[0].Length;
            float cellX = size.x / width;
            float cellY = size.y / height;
            for (int j = 0; j < height; j++)
            {
                string row = rows[j];
                for (int i = 0; i < width;)
                {
                    int run = 1;
                    while (i + run < width && row[i + run] == row[i]) run++;
                    if (row[i] != ' ' && !Covered(rows, i, j, run))
                    {
                        int tall = 1;
                        while (j + tall < height && Same(rows, i, j + tall, run, row[i])) tall++;
                        float x0 = -size.x * 0.5f + i * cellX;
                        float x1 = x0 + run * cellX;
                        float y1 = size.y * 0.5f - j * cellY;
                        float y0 = y1 - tall * cellY;
                        Vector3 a = origin + right * x1 + up * y0;
                        Vector3 b = origin + right * x0 + up * y0;
                        Vector3 c = origin + right * x0 + up * y1;
                        Vector3 d = origin + right * x1 + up * y1;
                        kit.QuadFacing(a, b, c, d, front, paint(row[i]));
                    }
                    i += run;
                }
            }
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, origin, rotation, new Vector3(size.x * 0.5f, size.y * 0.5f, 0.004f), paint(rows[0].Trim().Length > 0 ? rows[0].Trim()[0] : ' '));
        }

        static bool Same(string[] rows, int column, int row, int run, char value)
        {
            string line = rows[row];
            for (int i = column; i < column + run; i++)
            {
                if (line[i] != value) return false;
            }
            return (column == 0 || line[column - 1] != value) && (column + run >= line.Length || line[column + run] != value);
        }

        static bool Covered(string[] rows, int column, int row, int run) => row > 0 && Same(rows, column, row - 1, run, rows[row][column]);

        public static void Drape(
            this ItemFrame f,
            Vector3 left,
            Vector3 right,
            float drop,
            int folds,
            float depth,
            float taper,
            Swatch cloth,
            Swatch shade)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 along = right - left;
            Vector3 front = Vector3.Cross(along.normalized, Vector3.up).normalized;
            int columns = Mathf.Max(2, folds * 2);
            var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var max = -min;
            for (int i = 0; i < columns; i++)
            {
                for (int k = 0; k < 2; k++)
                {
                    float t0 = i / (float)columns;
                    float t1 = (i + 1) / (float)columns;
                    float v0 = k * 0.5f;
                    float v1 = v0 + 0.5f;
                    Vector3 a = Hang(left, along, front, t0, v0, i, drop, depth, taper);
                    Vector3 b = Hang(left, along, front, t1, v0, i + 1, drop, depth, taper);
                    Vector3 c = Hang(left, along, front, t1, v1, i + 1, drop, depth, taper);
                    Vector3 d = Hang(left, along, front, t0, v1, i, drop, depth, taper);
                    Swatch swatch = (i & 1) == 0 ? cloth : shade;
                    kit.QuadFacing(f.At(a), f.At(b), f.At(c), f.At(d), f.rotation * front, swatch);
                    kit.QuadFacing(f.At(a), f.At(b), f.At(c), f.At(d), f.rotation * -front, shade);
                    min = Vector3.Min(min, Vector3.Min(Vector3.Min(a, b), Vector3.Min(c, d)));
                    max = Vector3.Max(max, Vector3.Max(Vector3.Max(a, b), Vector3.Max(c, d)));
                }
            }
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, f.At((min + max) * 0.5f), f.rotation, (max - min) * 0.5f + Vector3.one * 0.004f, cloth);
        }

        static Vector3 Hang(
            Vector3 left,
            Vector3 along,
            Vector3 front,
            float t,
            float v,
            int column,
            float drop,
            float depth,
            float taper)
        {
            float spread = Mathf.Lerp(t, 0.5f, v * taper);
            float wave = ((column & 1) == 0 ? 1f : -1f) * depth * Mathf.Lerp(0.35f, 1f, v);
            return left + along * spread + front * wave + Vector3.down * (drop * v);
        }

        public static void Leaf(
            this ItemFrame f,
            Vector3 root,
            Vector3 middle,
            Vector3 tip,
            float width,
            Swatch top,
            Swatch under)
        {
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Vector3 along = tip - root;
            Vector3 side = Vector3.Cross(along, Vector3.up);
            if (side.sqrMagnitude < 1e-6f) side = Vector3.right;
            side = side.normalized * (width * 0.5f);
            Vector3 up = Vector3.Cross(side, along).normalized;
            if (up.y < 0f) up = -up;
            Vector3 left = middle - side - up * (width * 0.12f);
            Vector3 right = middle + side - up * (width * 0.12f);
            Vector3 a = f.At(root);
            Vector3 m = f.At(middle);
            Vector3 t = f.At(tip);
            Vector3 l = f.At(left);
            Vector3 r = f.At(right);
            Vector3 facing = f.rotation * up;
            Swatch pale = PoiTones.Light(top);
            kit.TriangleFacing(a, l, m, facing, top);
            kit.TriangleFacing(a, m, r, facing, pale);
            kit.TriangleFacing(l, t, m, facing, top);
            kit.TriangleFacing(m, t, r, facing, pale);
            kit.TriangleFacing(a, l, m, -facing, under);
            kit.TriangleFacing(a, m, r, -facing, under);
            kit.TriangleFacing(l, t, m, -facing, under);
            kit.TriangleFacing(m, t, r, -facing, under);
            if (!f.b.noting) return;
            Vector3 min = Vector3.Min(Vector3.Min(root, tip), Vector3.Min(left, right));
            Vector3 max = Vector3.Max(Vector3.Max(root, tip), Vector3.Max(left, right));
            f.b.NoteRange(start, PartShape.Box, f.At((min + max) * 0.5f), f.rotation, (max - min) * 0.5f + Vector3.one * 0.003f, top);
        }

        public static void Timber(
            this ItemFrame f,
            Vector3 from,
            Vector3 to,
            float radius,
            float tipRadius,
            int sides,
            Swatch bark,
            int seed)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.001f) return;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, delta / length);
            float wobble = WorldNoise.Hash01(seed, 3, 17) * 0.05f;
            float ring = radius * 0.08f;
            Staves(f, from, turn * Yaw(WorldNoise.Hash01(seed, 9, 5) * 180f), sides, bark, radius > 0.1f ? PoiTones.Dark(bark) : bark, stackalloc Spin[]
            {
                new Spin(0f, 0f, Swatch.LogLight),
                new Spin(radius * 0.34f, 0f, Swatch.LogLight),
                new Spin(radius * 0.84f, 0f, Swatch.LogEnd),
                new Spin(radius, ring, PoiTones.Dark(bark)),
                new Spin(Mathf.Lerp(radius, tipRadius, 0.5f) * (1f + wobble), length * 0.5f, bark),
                new Spin(tipRadius, length - ring, bark),
                new Spin(tipRadius * 0.84f, length, PoiTones.Dark(bark)),
                new Spin(tipRadius * 0.34f, length, Swatch.LogEnd),
                new Spin(0f, length, Swatch.LogLight)
            });
        }
    }
}
