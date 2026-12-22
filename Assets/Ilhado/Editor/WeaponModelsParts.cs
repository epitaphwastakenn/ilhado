using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        sealed partial class Gun
        {
            public void Strip(S color, float width, float gauge, params (float z, float y)[] points)
            {
                Vector3 center = Vector3.zero;
                Vector3 prior = Vector3.zero;
                Vector3 across = Vector3.right * (width * .5f);
                Vector3 Normal(int index)
                {
                    var a = points[index];
                    var b = points[index + 1];
                    return V(0, b.z - a.z, a.y - b.y).normalized;
                }
                for (int i = 0; i < points.Length; i++)
                {
                    var next = V(0, points[i].y, points[i].z);
                    var first = Normal(Mathf.Max(0, i - 1));
                    var second = Normal(Mathf.Min(points.Length - 2, i));
                    var offset = (first + second) * (.5f * gauge / (1 + Vector3.Dot(first, second)));
                    if (i == 0 || i == points.Length - 1)
                    {
                        var facing = Vector3.Cross(across, offset) * (i == 0 ? -1 : 1);
                        kit.QuadFacing(next + offset - across, next + offset + across, next - offset + across, next - offset - across, facing, color);
                    }
                    if (i > 0)
                    {
                        for (int side = -1; side <= 1; side += 2)
                        {
                            var x = across * side;
                            kit.QuadFacing(center + prior + x, center - prior + x, next - offset + x, next + offset + x, x, color);
                            var a = center + prior * side;
                            var b = next + offset * side;
                            kit.QuadFacing(a - across, b - across, b + across, a + across, first * side, color);
                        }
                    }
                    center = next;
                    prior = offset;
                }
            }

            public void Guard(S frame = polymer, S trigger = steel, float front = 72, bool stock = false)
            {
                Strip(frame, 13, 6, (stock ? -26 : 0, stock ? -12 : -20), (14, -32), (26, -35), (front - 15, -34), (front - 4, -28), (front, -18), (front, 10));
                Trigger(trigger, 35);
            }

            public void Trigger(S color, float z)
            {
                Strip(color, 8, 6, (z, 9), (z - 5, -6), (z - 4, -16), (z + 3, -23));
            }

            public void Grip(S color, S edge = polymer, bool hollow = false)
            {
                Down(color, edge, 7, (-14, -28, 29, 19), (6, -27, 22, 20), (20, -32, 15, 20), (87, -54, -3, 20), (101, -61, -4, 21));
                if (!hollow) Down(edge, edge, 5, (99, -62, -3, 22), (108, -64, -5, 22), (111, -62, -8, 20));
                Inlay(edge, 20.4f, (-25, -25), (5, -25), (-11, -82), (-43, -82));
                for (int i = 0; i < 4; i++)
                {
                    float z = -23 - i * 4;
                    float y = -34 - i * 12;
                    Inlay(color == edge ? blued : color, 20.8f, (z, y), (z + 21, y + 4), (z + 20, y), (z - 1, y - 4));
                }
            }

            public void Port(float z, float y, float half, float length, float depth, S bolt = steel)
            {
                float end = z + length;
                float top = y + depth;
                Inlay(ink, half, (z, y + 4), (z + 6, y), (end - 5, y), (end, y + 5), (end, top - 4), (end - 4, top), (z + 4, top), (z, top - 4));
                Inlay(bolt, half + .4f, (z + 5, y + 5), (end - 17, y + 5), (end - 11, top - 4), (z + 5, top - 4));
            }

            public void Rail(float start, float end, float y, int count)
            {
                float pitch = (end - start) / count;
                Block(polymer, 0, y, (start + end) * .5f, 23, 8, end - start);
                for (int i = 0; i < count; i++) Block(blued, 0, y + 5, start + (i + .5f) * pitch, 30, 5, pitch * .62f);
            }
        }
        sealed partial class Gun
        {
            public void Magazine(float center, float length, float span, float half, float curve,
                S color, S accent, int ribs, float rake = 0)
            {
                Vector3 Bend(float x, float offset, float depth)
                {
                    float t = depth / length;
                    float slope = Mathf.Atan((rake + 2 * curve * t) / length);
                    return V(x, -depth + offset * Mathf.Sin(slope), center + t * (rake + curve * t) + offset * Mathf.Cos(slope));
                }
                void Segment(float from, float to, float side, float size, S paint)
                {
                    Vector3[] Ring(float d) => new[]
                    {
                        Bend(-side + 5, -size, d), Bend(side - 5, -size, d), Bend(side, -size + 5, d), Bend(side, size - 5, d),
                        Bend(side - 5, size, d), Bend(-side + 5, size, d), Bend(-side, size - 5, d), Bend(-side, -size + 5, d)
                    };
                    var a = Ring(from);
                    var b = Ring(to);
                    Vector3 inside = Bend(0, 0, (from + to) / 2);
                    for (int i = 0; i < 8; i++)
                    {
                        int j = (i + 1) % 8;
                        kit.QuadAround(a[i], a[j], b[j], b[i], inside, paint);
                    }
                    if (from < 0) Cap(a, Vector3.up, paint);
                    if (to > length)
                    {
                        Cap(a, Vector3.up, paint);
                        Cap(b, Vector3.down, paint);
                    }
                }
                Segment(-12, 22, half, span, color);
                for (int i = 0; i < 6; i++)
                {
                    float a = Mathf.Lerp(22, length, i / 6f);
                    float b = Mathf.Lerp(22, length, (i + 1) / 6f);
                    Segment(a, b, half, span, color);
                    if (i == 5) continue;
                    for (int j = 0; j < ribs; j++)
                    {
                        float offset = (j - (ribs - 1) * .5f) * (2 * span - 19) / Mathf.Max(1, ribs - 1);
                        for (int sign = -1; sign <= 1; sign += 2)
                        {
                            float x = (half + .7f) * sign;
                            Vector3 p = Bend(x, offset - 3, a);
                            Vector3 q = Bend(x, offset + 3, a);
                            Vector3 r = Bend(x, offset + 3, b);
                            Vector3 s = Bend(x, offset - 3, b);
                            kit.QuadFacing(p, q, r, s, Vector3.right * sign, accent);
                            var back = Vector3.left * sign;
                            kit.QuadFacing(p, s, s + back, p + back, Vector3.back, accent);
                            kit.QuadFacing(q, r, r + back, q + back, Vector3.forward, accent);
                            if (i == 0) kit.QuadFacing(p, q, q + back, p + back, Vector3.up, accent);
                            if (i == 4) kit.QuadFacing(s, r, r + back, s + back, Vector3.down, accent);
                        }
                    }
                }
                Segment(length - 6, length + 7, half + 2, span + 3, polymer);
            }

            public void Selector(float z, float y, float half)
            {
                Pin(z, y, half, 8, polymer);
                Pin(z, y, half + 1, 4, steel);
                for (int side = -1; side <= 1; side += 2)
                {
                    Block(polymer, side * half, y - 5, z - 9, 4, 6, 22, -28);
                    Block(S.Red, side * half, y - 9, z - 16, 4.6f, 3, 5, -28);
                }
            }
        }

    }
}
