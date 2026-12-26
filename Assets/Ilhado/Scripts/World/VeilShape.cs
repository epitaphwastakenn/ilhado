using UnityEngine;

namespace Ilhado
{
    public static class VeilShape
    {
        public const float height = 114f;
        const int columns = 78;
        const int rows = 22;
        const float folds = 13f;

        static float Smooth(float low, float high, float value)
        {
            float t = Mathf.Clamp01((value - low) / (high - low));
            return t * t * (3f - 2f * t);
        }

        static float Roll(int a, int b) => WorldNoise.Hash01(a, b, 90210);

        static float Curve(float v, float[] at, float[] values)
        {
            for (int i = 0; i + 1 < at.Length; i++)
            {
                if (v > at[i + 1]) continue;
                return Mathf.Lerp(values[i], values[i + 1], Smooth(at[i], at[i + 1], v));
            }
            return values[values.Length - 1];
        }

        static readonly float[] marks = { 0f, 0.12f, 0.3f, 0.46f, 0.58f, 0.69f, 0.745f, 0.8f, 0.87f, 0.94f, 1f };
        static readonly float[] wide = { 29f, 23.5f, 17.6f, 14.6f, 15f, 16.8f, 13f, 9.8f, 9.9f, 8.1f, 0.9f };
        static readonly float[] deep = { 26f, 21f, 15.8f, 13f, 12.8f, 12.6f, 11f, 10.2f, 11.6f, 10.4f, 1.4f };
        static readonly float[] lean = { 0f, 0f, 0.2f, 0.8f, 1.4f, 2.6f, 3.6f, 4.8f, 7f, 9.6f, 11.6f };
        static readonly float[] gap = { 34f, 29f, 24f, 21f, 19f, 18f, 22f, 32f, 42f, 40f, 4f };

        static readonly float[] bodyMarks = { 0f, 0.14f, 0.32f, 0.5f, 0.62f, 0.7f, 0.755f, 0.785f, 0.83f, 0.875f, 0.915f };
        static readonly float[] body = { 19f, 16.4f, 12.4f, 9.9f, 9.8f, 10.4f, 6.4f, 3.5f, 4.9f, 4.4f, 0.2f };

        static float Fold(float turn, float count, float sharp)
        {
            float wave = Mathf.Abs(Mathf.Repeat(turn * count / 360f, 1f) * 2f - 1f);
            return Mathf.Pow(wave, sharp) * 2f - 1f;
        }

        public static void Cloak(StoneKit kit)
        {
            int first = kit.points.Count;
            for (int row = 0; row <= rows; row++)
            {
                float v = Mathf.Pow(row / (float)rows, 0.94f);
                float open = Curve(v, marks, gap);
                for (int column = 0; column <= columns; column++)
                {
                    float share = column / (float)columns;
                    float turn = Mathf.Lerp(open, 360f - open, share);
                    float rim = Mathf.Min(share, 1f - share) * 2f;
                    float edge = 1f - Smooth(0f, 0.07f, rim);
                    float sway = 5f * Mathf.Sin(v * 5.2f) + 3f * Mathf.Sin(v * 11f + 1.3f);
                    float fold = Fold(turn + sway, folds, 0.8f);
                    float fine = Fold(turn - sway * 0.7f + 7f, folds * 2f, 1f);
                    float loose = 1f - Smooth(0.1f, 0.78f, v);
                    float bulk = 0.35f * (1f - Smooth(0.7f, 0.9f, v)) + 3.1f * loose;
                    float radians = turn * Mathf.Deg2Rad;
                    float rx = Curve(v, marks, wide) + fold * bulk + fine * loose * 0.9f + edge * (1.2f + 2.2f * Smooth(0.2f, 0.6f, v) * (1f - Smooth(0.9f, 1f, v)));
                    float rz = Curve(v, marks, deep) + fold * bulk + fine * loose * 0.9f + edge * 1.4f;
                    float hem = Mathf.Lerp(3f, -7f, fold * 0.5f + 0.5f) + 9f * Mathf.Pow(Mathf.Abs(Mathf.Sin(turn * 0.021f + 0.6f)), 2f) + 3f * (Roll(column, 5) - 0.5f);
                    float y = Mathf.Lerp(hem, height, v);
                    float brow = Smooth(0.86f, 0.98f, v) * edge * 3.4f;
                    var point = new Vector3(Mathf.Sin(radians) * rx, y, Mathf.Cos(radians) * rz + Curve(v, marks, lean) + brow);
                    float jitter = row == 0 || row == rows ? 0f : 0.5f;
                    point += new Vector3(Roll(column, row) - 0.5f, (Roll(column + 211, row) - 0.5f) * 5f, Roll(column + 417, row) - 0.5f) * jitter;
                    Put(kit, point, edge, fold * 0.5f + 0.5f, v, 1f, Vector4.zero);
                }
            }
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int a = first + row * (columns + 1) + column;
                    int b = a + 1;
                    int c = b + columns + 1;
                    int d = a + columns + 1;
                    if (((row + column) & 1) == 0)
                    {
                        kit.Face(a, c, d);
                        kit.Face(a, b, c);
                    }
                    else
                    {
                        kit.Face(a, b, d);
                        kit.Face(b, c, d);
                    }
                }
            }
            Soften(kit, first);
        }

        static void Soften(StoneKit kit, int first)
        {
            var sums = new Vector3[kit.points.Count - first];
            for (int i = 0; i < kit.indices.Count; i += 3)
            {
                int a = kit.indices[i];
                int b = kit.indices[i + 1];
                int c = kit.indices[i + 2];
                if (a < first) continue;
                Vector3 face = Vector3.Cross(kit.points[b] - kit.points[a], kit.points[c] - kit.points[a]);
                sums[a - first] += face;
                sums[b - first] += face;
                sums[c - first] += face;
            }
            for (int i = 0; i < sums.Length; i++)
            {
                Vector3 normal = sums[i].normalized;
                kit.looks[first + i] = new Vector4(normal.x, normal.y, normal.z, 0f);
            }
        }

        public static void Robe(StoneKit kit)
        {
            const int around = 44;
            const int tall = 30;
            int first = kit.points.Count;
            for (int row = 0; row <= tall; row++)
            {
                float t = row / (float)tall;
                float v = t * 0.915f;
                float girth = Curve(v, bodyMarks, body);
                for (int column = 0; column < around; column++)
                {
                    float turn = column * 360f / around;
                    float fold = Fold(turn + 9f * Mathf.Sin(v * 6f), 11f, 0.9f);
                    float loose = 1f - Smooth(0.2f, 0.7f, v);
                    float quiet = 1f - Smooth(0.64f, 0.74f, v);
                    float front = Mathf.Max(0f, Mathf.Cos(turn * Mathf.Deg2Rad));
                    float hands = front * front * 1.7f * Mathf.Exp(-Mathf.Pow((v - 0.53f) / 0.075f, 2f));
                    float arm = Mathf.Abs(Mathf.DeltaAngle(turn, 0f));
                    float sleeve = 4.2f * Mathf.Exp(-Mathf.Pow((arm - 30f) / 15f, 2f)) * Smooth(0.16f, 0.34f, v) * (1f - Smooth(0.5f, 0.62f, v));
                    float radians = turn * Mathf.Deg2Rad;
                    float pleat = fold * (0.35f + 1.9f * loose) * quiet;
                    float rx = girth + pleat;
                    float rz = girth * Mathf.Lerp(0.92f, 1.05f, Smooth(0.75f, 0.82f, v)) + pleat + hands + sleeve;
                    var point = new Vector3(Mathf.Sin(radians) * rx, Mathf.Lerp(-6f, height * 0.915f, t), Mathf.Cos(radians) * rz + Curve(v, marks, lean) * 0.86f);
                    point += new Vector3(Roll(column + 31, row + 77) - 0.5f, (Roll(column + 51, row + 77) - 0.5f) * 4f, Roll(column + 71, row + 77) - 0.5f) * 0.4f;
                    Put(kit, point, 0f, fold * 0.5f + 0.5f, v, 0f, Vector4.zero);
                }
            }
            for (int row = 0; row < tall; row++)
            {
                for (int column = 0; column < around; column++)
                {
                    int a = first + row * around + column;
                    int b = first + row * around + (column + 1) % around;
                    int c = b + around;
                    int d = a + around;
                    kit.Face(a, c, d);
                    kit.Face(a, b, c);
                }
            }
            Soften(kit, first);
        }

        public static void Heart(StoneKit kit)
        {
            Gem(kit, new Vector3(0f, 66f, 3f), Vector3.up, 21f, 3.4f, 7, 5, 1f, Vector4.zero);
        }

        public static void Shards(StoneKit kit)
        {
            for (int i = 0; i < 17; i++)
            {
                float turn = (i - 8f) * 15.5f + (Roll(i, 1) - 0.5f) * 5f;
                float radians = turn * Mathf.Deg2Rad;
                bool great = (i & 1) == 0;
                float size = (great ? 13.5f : 7f) * (0.86f + 0.28f * Roll(i, 3)) * Mathf.Lerp(1f, 0.62f, Mathf.Abs(i - 8f) / 8f);
                var way = new Vector3(Mathf.Sin(radians), Mathf.Cos(radians), 0f);
                Vector3 center = way * (20.5f + size * 0.5f + 1.5f * Roll(i, 2)) + new Vector3(0f, 97f, 1.5f + 2f * (Roll(i, 5) - 0.5f));
                Gem(kit, center, way, size, size * (great ? 0.12f : 0.15f), 5, 100 + i, 0.42f, new Vector4(0f, 0.02f, Roll(i, 4) * 6.28f, 0.55f));
            }
            for (int i = 0; i < 54; i++)
            {
                float radians = Roll(i, 11) * 6.2831853f;
                float share = Roll(i, 12);
                float reach = Mathf.Lerp(29f, 52f, Roll(i, 13));
                float size = Mathf.Lerp(0.9f, 5.4f, Mathf.Pow(Roll(i, 14), 2.4f));
                var center = new Vector3(Mathf.Sin(radians) * reach, Mathf.Lerp(7f, 108f, share), Mathf.Cos(radians) * reach);
                var axis = new Vector3(Roll(i, 15) - 0.5f, 1.1f, Roll(i, 16) - 0.5f).normalized;
                Gem(kit, center, axis, size, size * Mathf.Lerp(0.2f, 0.34f, Roll(i, 17)), 5, 200 + i, 0.4f, new Vector4(1f, Mathf.Lerp(0.012f, 0.03f, Roll(i, 18)), Roll(i, 19) * 6.28f, 1.4f));
            }
        }

        public static void Spikes(StoneKit kit)
        {
            for (int i = 0; i < 46; i++)
            {
                float radians = (i + Roll(i, 31)) * 6.2831853f / 46f;
                float reach = Mathf.Lerp(24f, 39f, Roll(i, 32));
                float size = Mathf.Lerp(4f, 19f, Mathf.Pow(Roll(i, 33), 2f)) * Mathf.Lerp(1.15f, 0.6f, (reach - 24f) / 15f);
                var way = new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
                var axis = (Vector3.up + way * Mathf.Lerp(0.1f, 0.75f, Roll(i, 34)) + new Vector3(Roll(i, 35) - 0.5f, 0f, Roll(i, 36) - 0.5f) * 0.4f).normalized;
                Gem(kit, way * reach + axis * (size * 0.34f) + Vector3.up * -2.4f, axis, size, size * Mathf.Lerp(0.11f, 0.19f, Roll(i, 37)), 6, 300 + i, 0.12f, Vector4.zero);
            }
        }

        static void Gem(StoneKit kit, Vector3 center, Vector3 axis, float size, float radius, int sides, int seed, float power, Vector4 drift)
        {
            Vector3 side = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.forward : Vector3.up).normalized;
            Vector3 other = Vector3.Cross(side, axis);
            Vector3 low = center - axis * (size * 0.5f);
            Vector3 high = center + axis * (size * 0.5f);
            int bottom = Put(kit, low, 0f, 0.2f, center.y / height, power, drift);
            int first = kit.points.Count;
            for (int ring = 0; ring < 2; ring++)
            {
                for (int i = 0; i < sides; i++)
                {
                    float angle = (i + (Roll(seed, i) - 0.5f) * 0.5f) * 6.2831853f / sides;
                    float reach = radius * (0.8f + 0.4f * Roll(seed, i + 20));
                    Vector3 spoke = (side * Mathf.Cos(angle) + other * Mathf.Sin(angle)) * reach;
                    Put(kit, center + axis * (size * (ring == 0 ? -0.24f : 0.2f + 0.1f * Roll(seed, i + 40))) + spoke * (ring == 0 ? 0.9f : 1f), 0f, 0.5f, center.y / height, power, drift);
                }
            }
            int top = Put(kit, high, 0.6f, 1f, center.y / height, power, drift);
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                Vector3 outward = kit.points[first + i] + kit.points[first + j] - center * 2f;
                kit.Facing(bottom, first + i, first + j, outward);
                kit.Facing(first + i, first + j, first + sides + j, outward);
                kit.Facing(first + i, first + sides + j, first + sides + i, outward);
                kit.Facing(first + sides + i, first + sides + j, top, outward);
            }
        }

        static int Put(StoneKit kit, Vector3 point, float edge, float fold, float rise, float power, Vector4 drift)
        {
            kit.points.Add(point);
            kit.colors.Add(new Color(edge, fold, Mathf.Clamp01(rise), power));
            kit.looks.Add(drift);
            return kit.points.Count - 1;
        }
    }
}
