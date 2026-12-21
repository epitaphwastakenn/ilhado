using System;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class SeaLifeModels
    {
        const float turn = Mathf.PI * 2f;
        const float golden = 2.39996f;

        static float Roll(int seed, int index)
        {
            float value = Mathf.Sin(seed * 12.9898f + index * 78.233f) * 43758.5453f;
            return value - Mathf.Floor(value);
        }

        static Vector3 Around(float angle, float radius, float height) => new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius);

        static void Blade(MeshKit kit, Vector3 root, float angle, float height, float width, float lean, int steps, Swatch low, Swatch mid, Swatch high)
        {
            Vector3 outward = Around(angle, 1f, 0f);
            Vector3 side = Around(angle + turn * 0.25f, width * 0.5f, 0f);
            Vector3 last = root;
            float lastWide = 0.75f;
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                Vector3 next = root + Vector3.up * (height * t * (1f - 0.22f * lean * t)) + outward * (lean * height * t * t);
                Swatch swatch = t < 0.45f ? low : t < 0.8f ? mid : high;
                if (i == steps)
                {
                    kit.TriangleFacing(last - side * lastWide, last + side * lastWide, next, outward + Vector3.up * 0.2f, swatch);
                    return;
                }
                float wide = Mathf.Lerp(1f, 0.62f, t);
                kit.QuadFacing(last - side * lastWide, last + side * lastWide, next + side * wide, next - side * wide, outward + Vector3.up * 0.2f, swatch);
                last = next;
                lastWide = wide;
            }
        }

        static void Limb(MeshKit kit, Vector3 from, Vector3 to, float bottom, float top, int sides, Swatch swatch)
        {
            Vector3 along = (to - from).normalized;
            Vector3 u = Vector3.Cross(along, Mathf.Abs(along.y) < 0.92f ? Vector3.up : Vector3.right).normalized;
            Vector3 v = Vector3.Cross(along, u);
            Vector3 middle = (from + to) * 0.5f;
            for (int i = 0; i < sides; i++)
            {
                float a = i * turn / sides;
                float b = (i + 1) * turn / sides;
                Vector3 da = u * Mathf.Cos(a) + v * Mathf.Sin(a);
                Vector3 db = u * Mathf.Cos(b) + v * Mathf.Sin(b);
                if (top <= 0.0005f) kit.TriangleAround(from + da * bottom, from + db * bottom, to, middle, swatch);
                else kit.QuadAround(from + da * bottom, from + db * bottom, to + db * top, to + da * top, middle, swatch);
            }
        }

        static void Finger(MeshKit kit, Vector3 from, Vector3 to, float bottom, float top, int sides, Swatch body, Swatch tip)
        {
            Limb(kit, from, to, bottom, top, sides, body);
            Vector3 along = (to - from).normalized;
            Limb(kit, to, to + along * (top * 0.8f), top, top * 0.62f, sides, tip);
            Limb(kit, to + along * (top * 0.8f), to + along * (top * 1.25f), top * 0.62f, 0f, sides, tip);
        }

        public static MeshKit Seagrass(int seed, int blades, float height, Swatch low, Swatch mid, Swatch high) => Meadow(seed, 1, blades, height, low, mid, high);

        public static MeshKit Meadow(int seed, int tufts, int blades, float height, Swatch low, Swatch mid, Swatch high)
        {
            var kit = new MeshKit();
            for (int k = 0; k < tufts; k++)
            {
                Vector3 center = tufts > 1 ? Around(k * golden + seed, 0.5f * Mathf.Sqrt((k + 0.35f) / tufts), 0f) : Vector3.zero;
                float share = tufts > 1 ? Mathf.Lerp(1f, 0.6f, k / (float)tufts) : 1f;
                for (int i = 0; i < blades; i++)
                {
                    int index = i + k * blades;
                    float angle = i * golden + Roll(seed, index) * 0.7f + k;
                    float reach = 0.13f * Mathf.Sqrt((i + 0.5f) / blades);
                    float tall = height * share * Mathf.Lerp(0.55f, 1f, Roll(seed, index + 140));
                    Blade(kit, center + Around(angle, reach, 0f), angle + Roll(seed, index + 280), tall, 0.045f + 0.025f * Roll(seed, index + 420), Mathf.Lerp(0.18f, 0.5f, Roll(seed, index + 560)), 3, low, mid, high);
                }
            }
            return kit;
        }

        public static MeshKit Kelp(int seed, float height, int nodes, float leaf, Swatch stem, Swatch low, Swatch high)
        {
            var kit = new MeshKit();
            Vector3 last = Vector3.zero;
            for (int i = 1; i <= nodes; i++)
            {
                float t = i / (float)nodes;
                var next = new Vector3(Mathf.Sin(t * 4.1f + seed) * 0.05f, height * t, Mathf.Cos(t * 3.3f + seed) * 0.05f);
                Limb(kit, last, next, Mathf.Lerp(0.02f, 0.008f, (i - 1f) / nodes), Mathf.Lerp(0.02f, 0.008f, t), 3, stem);
                for (int k = 0; k < 3; k++)
                {
                    float angle = i * 1.3f + k * turn / 3f + Roll(seed, i * 2 + k) * 0.7f;
                    float reach = leaf * Mathf.Lerp(1f, 0.55f, t) * Mathf.Lerp(0.8f, 1.15f, Roll(seed, i * 3 + k));
                    Vector3 outward = Around(angle, 1f, 0f);
                    Vector3 side = Around(angle + turn * 0.25f, reach * 0.19f, 0f);
                    Vector3 middle = next + outward * (reach * 0.42f) + Vector3.up * (reach * 0.5f);
                    Vector3 tip = next + outward * (reach * 0.9f) + Vector3.up * (reach * 0.72f);
                    kit.TriangleFacing(next, middle - side, middle + side, Vector3.up, Roll(seed, i * 5 + k) < 0.4f ? high : low);
                    kit.TriangleFacing(middle - side, middle + side, tip, Vector3.up, high);
                }
                last = next;
            }
            return kit;
        }

        public static MeshKit Weed(int seed, float height, Swatch stem, Swatch low, Swatch high)
        {
            const int nodes = 5;
            var kit = new MeshKit();
            for (int s = 0; s < 5; s++)
            {
                float angle = s * golden + seed;
                Vector3 root = Around(angle, 0.03f + 0.05f * (s % 3), 0f);
                float tall = height * Mathf.Lerp(0.6f, 1f, Roll(seed, s));
                Vector3 side = Around(angle + 1.57f, 0.008f, 0f);
                Vector3 last = root;
                for (int i = 1; i <= nodes; i++)
                {
                    float t = i / (float)nodes;
                    Vector3 next = root + Vector3.up * (tall * t) + Around(angle, 0.22f * tall * t * t, 0f);
                    kit.QuadFacing(last - side, last + side, next + side, next - side, Around(angle, 1f, 0.2f), stem);
                    for (int k = 0; k < 3; k++)
                    {
                        float a = k * turn / 3f + i * 0.9f + s;
                        float reach = 0.13f * Mathf.Lerp(1f, 0.45f, t);
                        Vector3 wide = Around(a + 1.57f, reach * 0.24f, 0f);
                        kit.TriangleFacing(next - wide, next + wide, next + Around(a, reach, reach * 0.7f), Vector3.up, i >= nodes - 1 ? high : low);
                    }
                    last = next;
                }
            }
            return kit;
        }

        static void Branch(MeshKit kit, Vector3 from, Vector3 along, float length, float radius, int depth, int seed, Swatch body, Swatch tip)
        {
            Vector3 to = from + along * length;
            if (depth == 0)
            {
                Finger(kit, from, to, radius, radius * 0.78f, 5, body, tip);
                return;
            }
            Limb(kit, from, to, radius, radius * 0.8f, 5, body);
            int children = depth > 1 ? 4 : 2;
            for (int i = 0; i < children; i++)
            {
                float angle = i * turn / children + Roll(seed, i) * 1.4f + depth;
                Vector3 bent = (along * 0.62f + Around(angle, 0.75f, 0.32f)).normalized;
                Branch(kit, to - along * (radius * 0.5f), bent, length * Mathf.Lerp(0.72f, 1f, Roll(seed, i + 9)), radius * 0.78f, depth - 1, seed * 7 + i + 3, body, tip);
            }
        }

        public static MeshKit Staghorn(int seed, Swatch body, Swatch tip)
        {
            var kit = new MeshKit();
            Branch(kit, new Vector3(0f, -0.04f, 0f), new Vector3(0.06f, 1f, 0.03f).normalized, 0.15f, 0.062f, 2, seed, body, tip);
            return kit;
        }

        public static MeshKit Brain(int seed, Swatch light, Swatch dark)
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.1f, 0f), new Vector3(0.34f, 0.27f, 0.31f), 2, 0.035f, seed, d => Mathf.Sin(d.x * 8f + Mathf.Sin(d.z * 7f + seed) * 2.2f + d.y * 5f) > 0.15f ? light : dark);
            return kit;
        }

        public static MeshKit Table(int seed, Swatch top, Swatch rim, Swatch under)
        {
            var kit = new MeshKit();
            Shelf(kit, new Vector3(0f, -0.05f, 0f), new Vector3(0.05f, 0.24f, 0.02f), 0.46f, seed, top, rim, under);
            Shelf(kit, new Vector3(0.24f, -0.05f, 0.16f), new Vector3(0.46f, 0.15f, 0.27f), 0.27f, seed + 5, top, rim, under);
            Shelf(kit, new Vector3(-0.16f, -0.05f, -0.2f), new Vector3(-0.27f, 0.36f, -0.24f), 0.23f, seed + 9, top, rim, under);
            return kit;
        }

        static void Shelf(MeshKit kit, Vector3 root, Vector3 head, float radius, int seed, Swatch top, Swatch rim, Swatch under)
        {
            Limb(kit, root, head, radius * 0.2f, radius * 0.13f, 6, under);
            Limb(kit, head + Vector3.down * (radius * 0.16f), head, radius * 0.13f, radius * 0.42f, 6, under);
            Plate(kit, head, radius, seed, top, rim, under);
        }

        static void Plate(MeshKit kit, Vector3 center, float radius, int seed, Swatch top, Swatch rim, Swatch under)
        {
            const int sides = 11;
            for (int i = 0; i < sides; i++)
            {
                float ra = radius * Mathf.Lerp(0.7f, 1.1f, Roll(seed, i));
                float rb = radius * Mathf.Lerp(0.7f, 1.1f, Roll(seed, (i + 1) % sides));
                Vector3 a = Around(i * turn / sides, 1f, 0f);
                Vector3 b = Around((i + 1) * turn / sides, 1f, 0f);
                Vector3 ia = center + a * (ra * 0.84f) + Vector3.up * 0.035f;
                Vector3 ib = center + b * (rb * 0.84f) + Vector3.up * 0.035f;
                Vector3 oa = center + a * ra + Vector3.up * 0.075f;
                Vector3 ob = center + b * rb + Vector3.up * 0.075f;
                Vector3 thick = Vector3.down * 0.028f;
                kit.TriangleFacing(center + Vector3.up * 0.02f, ia, ib, Vector3.up, top);
                kit.QuadFacing(ia, ib, ob, oa, Vector3.up, rim);
                kit.TriangleFacing(center + Vector3.down * 0.045f, oa + thick, ob + thick, Vector3.down, under);
                kit.QuadFacing(oa, ob, ob + thick, oa + thick, a + b, rim);
            }
            for (int i = 0; i < 9; i++)
            {
                Vector3 bud = center + Around(i * golden, radius * 0.68f * Mathf.Sqrt((i + 0.6f) / 9f), 0.02f);
                Limb(kit, bud, bud + new Vector3(0f, radius * 0.16f, 0f), radius * 0.07f, radius * 0.02f, 4, rim);
            }
        }

        public static MeshKit Fan(int seed, Swatch inner, Swatch outer, Swatch rib)
        {
            const int slices = 9;
            var kit = new MeshKit();
            float[] rings = { 0.1f, 0.42f, 0.74f, 1f };
            var points = new Vector3[slices + 1, rings.Length];
            for (int i = 0; i <= slices; i++)
            {
                float angle = Mathf.Lerp(-1.22f, 1.22f, i / (float)slices);
                float reach = 0.62f * Mathf.Lerp(0.86f, 1.08f, Roll(seed, i)) * (1f - 0.14f * Mathf.Abs(angle));
                for (int r = 0; r < rings.Length; r++) points[i, r] = new Vector3(Mathf.Sin(angle) * reach * rings[r], Mathf.Cos(angle) * reach * rings[r] + 0.03f, Mathf.Sin(angle * 2.2f + seed) * 0.07f * rings[r]);
            }
            for (int i = 0; i < slices; i++)
            {
                for (int r = 0; r + 1 < rings.Length; r++)
                {
                    if (r == 2 && Roll(seed, i * 7 + 3) < 0.3f) continue;
                    kit.QuadFacing(points[i, r], points[i + 1, r], points[i + 1, r + 1], points[i, r + 1], Vector3.forward, r == 0 ? rib : r == 1 ? inner : outer);
                }
            }
            for (int i = 1; i < slices; i += 2)
            {
                Vector3 wide = new Vector3(points[i, 3].y, -points[i, 3].x, 0f).normalized * 0.014f;
                for (int face = -1; face <= 1; face += 2)
                {
                    Vector3 lift = Vector3.forward * (0.012f * face);
                    kit.QuadFacing(points[i, 0] + lift - wide, points[i, 0] + lift + wide, points[i, 3] + lift + wide * 0.4f, points[i, 3] + lift - wide * 0.4f, Vector3.forward * face, rib);
                }
            }
            Limb(kit, new Vector3(0f, -0.05f, 0f), new Vector3(0f, 0.1f, 0f), 0.04f, 0.028f, 5, rib);
            return kit;
        }

        public static MeshKit Tubes(int seed, Swatch body, Swatch rim, Swatch hole)
        {
            const int sides = 6;
            var kit = new MeshKit();
            for (int k = 0; k < 5; k++)
            {
                float angle = k * golden + seed;
                Vector3 root = Around(angle, k == 0 ? 0f : 0.09f + 0.02f * k, -0.03f);
                float tall = Mathf.Lerp(0.2f, 0.46f, Roll(seed, k)) * (k == 0 ? 1.15f : 1f);
                Vector3 top = root + Vector3.up * tall + Around(angle, 0.05f + tall * 0.16f, 0f);
                float wide = Mathf.Lerp(0.052f, 0.078f, Roll(seed, k + 11));
                Vector3 along = (top - root).normalized;
                Limb(kit, root, top, wide * 0.72f, wide, sides, body);
                Limb(kit, top, top + along * 0.018f, wide, wide * 0.72f, sides, rim);
                Vector3 u = Vector3.Cross(along, Vector3.right).normalized;
                Vector3 v = Vector3.Cross(along, u);
                Vector3 mouth = top + along * 0.017f;
                for (int i = 0; i < sides; i++)
                {
                    float a = i * turn / sides;
                    float b = (i + 1) * turn / sides;
                    kit.TriangleFacing(top + along * 0.004f, mouth + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * (wide * 0.7f), mouth + (u * Mathf.Cos(b) + v * Mathf.Sin(b)) * (wide * 0.7f), along, hole);
                }
            }
            return kit;
        }

        public static MeshKit Fingers(int seed, Swatch body, Swatch tip)
        {
            var kit = new MeshKit();
            for (int k = 0; k < 7; k++)
            {
                float angle = k * golden + seed;
                float out01 = k / 7f;
                Vector3 root = Around(angle, 0.03f + 0.1f * out01, -0.03f);
                float tall = Mathf.Lerp(0.3f, 0.15f, out01) * Mathf.Lerp(0.8f, 1.2f, Roll(seed, k));
                Finger(kit, root, root + Around(angle, tall * 0.45f * out01, tall), 0.05f, 0.042f, 5, body, tip);
            }
            return kit;
        }

        public static MeshKit Anemone(int seed, Swatch stalk, Swatch arm, Swatch tip)
        {
            const int sides = 7;
            var kit = new MeshKit();
            Limb(kit, new Vector3(0f, -0.03f, 0f), new Vector3(0f, 0.12f, 0f), 0.13f, 0.11f, sides, stalk);
            for (int i = 0; i < sides; i++) kit.TriangleFacing(new Vector3(0f, 0.1f, 0f), Around(i * turn / sides, 0.11f, 0.12f), Around((i + 1) * turn / sides, 0.11f, 0.12f), Vector3.up, tip);
            for (int i = 0; i < 18; i++)
            {
                bool outer = i < 11;
                float angle = outer ? i * turn / 11f : (i - 11) * turn / 7f + 0.3f;
                Vector3 root = Around(angle, outer ? 0.1f : 0.055f, 0.115f);
                float tall = (outer ? 0.17f : 0.21f) * Mathf.Lerp(0.85f, 1.2f, Roll(seed, i));
                Vector3 middle = root + Around(angle, tall * (outer ? 0.55f : 0.2f), tall * 0.55f);
                Vector3 end = middle + Around(angle, tall * (outer ? 0.32f : 0.16f), tall * 0.5f);
                Limb(kit, root, middle, 0.02f, 0.017f, 3, arm);
                Limb(kit, middle, end, 0.017f, 0f, 3, tip);
            }
            return kit;
        }

        public static MeshKit Urchin(int seed, Swatch body, Swatch spike)
        {
            const int spikes = 30;
            var kit = new MeshKit();
            var center = new Vector3(0f, 0.06f, 0f);
            kit.Blob(center, new Vector3(0.07f, 0.058f, 0.07f), 0, 0.05f, seed, body);
            for (int i = 0; i < spikes; i++)
            {
                float y = Mathf.Lerp(-0.12f, 1f, (i + 0.5f) / spikes);
                Vector3 along = Around(i * golden, Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), y);
                Limb(kit, center + along * 0.05f, center + along * Mathf.Lerp(0.13f, 0.18f, Roll(seed, i)), 0.009f, 0f, 3, spike);
            }
            return kit;
        }

        public static MeshKit Starfish(int seed, Swatch light, Swatch dark)
        {
            var kit = new MeshKit();
            var top = new Vector3(0f, 0.05f, 0f);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * turn / 5f + Roll(seed, i) * 0.18f;
                Vector3 tip = Around(angle, 0.2f, 0.012f);
                Vector3 ridge = Around(angle, 0.105f, 0.042f);
                Vector3 left = Around(angle - turn * 0.1f, 0.068f, 0f);
                Vector3 right = Around(angle + turn * 0.1f, 0.068f, 0f);
                kit.TriangleFacing(top, ridge, left, Vector3.up, light);
                kit.TriangleFacing(top, ridge, right, Vector3.up, dark);
                kit.TriangleFacing(ridge, tip, left, Vector3.up, light);
                kit.TriangleFacing(ridge, tip, right, Vector3.up, dark);
            }
            return kit;
        }

        static Vector3 ShellPoint(float angle, float reach, float height) => new Vector3(Mathf.Sin(angle) * reach, height, Mathf.Cos(angle) * reach - 0.06f);

        public static MeshKit Scallop(Swatch light, Swatch dark)
        {
            const int ribs = 9;
            var kit = new MeshKit();
            var hinge = new Vector3(0f, 0.012f, -0.06f);
            for (int i = 0; i < ribs; i++)
            {
                float a = Mathf.Lerp(-1.15f, 1.15f, i / (float)ribs);
                float b = Mathf.Lerp(-1.15f, 1.15f, (i + 1f) / ribs);
                float m = (a + b) * 0.5f;
                Vector3 ridge = ShellPoint(m, 0.085f, 0.055f);
                Vector3 edge = ShellPoint(m, 0.158f, 0.016f);
                kit.TriangleFacing(hinge, ShellPoint(a, 0.085f, 0.042f), ridge, Vector3.up, light);
                kit.TriangleFacing(hinge, ridge, ShellPoint(b, 0.085f, 0.042f), Vector3.up, dark);
                kit.QuadFacing(ShellPoint(a, 0.085f, 0.042f), ridge, edge, ShellPoint(a, 0.142f, 0f), Vector3.up, light);
                kit.QuadFacing(ridge, ShellPoint(b, 0.085f, 0.042f), ShellPoint(b, 0.142f, 0f), edge, Vector3.up, dark);
            }
            kit.Box(new Vector3(0f, 0.012f, -0.062f), new Vector3(0.07f, 0.022f, 0.03f), dark);
            return kit;
        }

        public static MeshKit Conch(Swatch light, Swatch dark, Swatch lip)
        {
            var kit = new MeshKit();
            var from = new Vector3(-0.02f, 0.055f, 0f);
            Vector3 along = new Vector3(1f, -0.12f, 0.1f).normalized;
            float radius = 0.07f;
            Limb(kit, from, new Vector3(-0.13f, 0.03f, 0.015f), 0.055f, 0.006f, 7, light);
            for (int i = 0; i < 5; i++)
            {
                float length = radius * 0.62f;
                Limb(kit, from, from + along * (length * 0.45f), radius * 0.78f, radius, 7, i % 2 == 0 ? light : dark);
                Limb(kit, from + along * (length * 0.45f), from + along * length, radius, radius * 0.6f, 7, i % 2 == 0 ? dark : light);
                from += along * (length * 0.92f);
                radius *= 0.68f;
            }
            Limb(kit, from, from + along * 0.03f, radius, 0f, 5, light);
            kit.QuadFacing(new Vector3(-0.12f, 0.02f, 0.03f), new Vector3(-0.05f, 0.012f, 0.085f), new Vector3(0.01f, 0.04f, 0.085f), new Vector3(-0.03f, 0.075f, 0.055f), Vector3.forward + Vector3.up, lip);
            return kit;
        }

        public static MeshKit Stone(int seed, Swatch rock, Swatch shade, Swatch growth)
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.06f, 0f), new Vector3(0.36f, 0.22f, 0.3f), 1, 0.16f, seed, d => d.y > 0.55f && Mathf.Sin(d.x * 6f + d.z * 5f + seed) > -0.4f ? growth : d.y > 0.1f ? rock : shade);
            return kit;
        }

        public static MeshKit Pebbles(int seed, Swatch light, Swatch mid, Swatch dark)
        {
            var kit = new MeshKit();
            for (int i = 0; i < 4; i++)
            {
                float size = Mathf.Lerp(0.05f, 0.12f, Roll(seed, i));
                kit.Blob(Around(i * 2.1f + seed, i == 0 ? 0f : 0.17f, size * 0.25f), new Vector3(size, size * 0.62f, size * 0.85f), 0, 0.12f, seed + i, i % 3 == 0 ? light : i % 3 == 1 ? mid : dark);
            }
            return kit;
        }

        static readonly float[] fishAlong = { 0.5f, 0.37f, 0.15f, -0.08f, -0.27f, -0.39f };
        static readonly float[] fishTall = { 0.08f, 0.64f, 1f, 0.88f, 0.46f, 0.2f };
        static readonly float[] fishWide = { 0.1f, 0.74f, 1f, 0.82f, 0.4f, 0.16f };

        static Vector3 FishCorner(int section, int corner, float height, float width)
        {
            float h = height * fishTall[section];
            float w = width * fishWide[section];
            float z = fishAlong[section];
            switch (corner % 6)
            {
                case 0: return new Vector3(0f, h, z);
                case 1: return new Vector3(w, h * 0.42f, z);
                case 2: return new Vector3(w * 0.9f, -h * 0.4f, z);
                case 3: return new Vector3(0f, -h * 0.94f, z);
                case 4: return new Vector3(-w * 0.9f, -h * 0.4f, z);
                default: return new Vector3(-w, h * 0.42f, z);
            }
        }

        public static MeshKit Fish(float height, float width, Func<int, int, Swatch> paint, Swatch fin, Swatch tail)
        {
            var kit = new MeshKit();
            for (int s = 0; s + 1 < fishAlong.Length; s++)
            {
                var inside = new Vector3(0f, 0f, (fishAlong[s] + fishAlong[s + 1]) * 0.5f);
                for (int c = 0; c < 6; c++)
                {
                    int part = c == 0 || c == 5 ? 0 : c == 1 || c == 4 ? 1 : 2;
                    kit.QuadAround(FishCorner(s, c, height, width), FishCorner(s, c + 1, height, width), FishCorner(s + 1, c + 1, height, width), FishCorner(s + 1, c, height, width), inside, paint(s, part));
                }
            }
            kit.QuadFacing(FishCorner(0, 0, height, width), FishCorner(0, 1, height, width), FishCorner(0, 3, height, width), FishCorner(0, 5, height, width), Vector3.forward, paint(0, 1));
            var high = new Vector3(0f, height * 0.2f, -0.37f);
            var low = new Vector3(0f, -height * 0.2f, -0.37f);
            var fork = new Vector3(0f, 0f, -0.53f);
            kit.TriangleFacing(high, new Vector3(0f, height * 0.95f, -0.64f), fork, Vector3.right, tail);
            kit.TriangleFacing(low, new Vector3(0f, -height * 0.95f, -0.64f), fork, Vector3.right, tail);
            kit.TriangleFacing(high, low, fork, Vector3.right, tail);
            kit.TriangleFacing(new Vector3(0f, height * 0.92f, 0.2f), new Vector3(0f, height * 1.42f, -0.06f), new Vector3(0f, height * 0.72f, -0.18f), Vector3.right, fin);
            kit.TriangleFacing(new Vector3(0f, height * 1.42f, -0.06f), new Vector3(0f, height * 1.05f, -0.26f), new Vector3(0f, height * 0.72f, -0.18f), Vector3.right, fin);
            kit.TriangleFacing(new Vector3(0f, -height * 0.84f, 0.02f), new Vector3(0f, -height * 1.3f, -0.18f), new Vector3(0f, -height * 0.5f, -0.24f), Vector3.right, fin);
            for (int side = -1; side <= 1; side += 2)
            {
                var shoulder = new Vector3(side * width * 0.95f, -height * 0.12f, 0.2f);
                kit.TriangleFacing(shoulder, shoulder + new Vector3(side * 0.07f, -height * 0.34f, -0.15f), shoulder + new Vector3(side * 0.02f, height * 0.16f, -0.13f), Vector3.right * side, fin);
                var eye = new Vector3(side * (width * 0.8f + 0.004f), height * 0.24f, 0.335f);
                Eye(kit, eye, side, 0.036f, Swatch.EyeWhite);
                Eye(kit, eye + new Vector3(side * 0.006f, 0f, 0.004f), side, 0.022f, Swatch.EyeBlack);
            }
            return kit;
        }

        static void Eye(MeshKit kit, Vector3 center, int side, float size, Swatch swatch)
        {
            kit.QuadFacing(center + new Vector3(0f, size, 0f), center + new Vector3(side * -0.008f, 0f, size), center + new Vector3(0f, -size, 0f), center + new Vector3(side * 0.008f, 0f, -size), Vector3.right * side, swatch);
        }
    }
}
