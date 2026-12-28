using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class SheetKit
    {
        public readonly List<Vector3> points = new List<Vector3>();
        public readonly List<Color> colors = new List<Color>();
        public readonly List<Vector4> first = new List<Vector4>();
        public readonly List<Vector4> second = new List<Vector4>();
        public readonly List<int> indices = new List<int>();

        public int Point(Vector3 position, Color color, Vector4 one, Vector4 two = default)
        {
            points.Add(position);
            colors.Add(color);
            first.Add(one);
            second.Add(two);
            return points.Count - 1;
        }

        public void Quad(int a, int b, int c, int d)
        {
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
            indices.Add(a);
            indices.Add(c);
            indices.Add(d);
        }

        public void Board(Vector3 seat, Color color, float size, float speed, Vector4 drift)
        {
            int start = points.Count;
            for (int i = 0; i < 4; i++) Point(seat, color, new Vector4(i == 0 || i == 3 ? -1f : 1f, i < 2 ? -1f : 1f, size, speed), drift);
            Quad(start, start + 1, start + 2, start + 3);
        }
    }

    public struct CavernCascade
    {
        public Vector3 foot;
        public Vector3 lip;
        public Vector2 inward;
        public float width;
    }

    public static class CavernWaters
    {
        public const int stones = 5;

        static float Next(System.Random random, float low, float high) => low + (float)random.NextDouble() * (high - low);

        public static void Plan(CavernGround ground, Func<float, float, float> roof, List<CavernCascade> cascades)
        {
            IReadOnlyList<CavernRiver> rivers = ground.shape.cavernRivers;
            for (int s = 0; s < rivers.Count; s++)
            {
                CavernRiver river = rivers[s];
                if (river.first + 8 >= river.line.Length) continue;
                Vector2 foot = river.line[river.first];
                Vector2 inward = (river.line[river.first + 4] - foot).normalized;
                float floor = river.levels[river.first];
                Vector2 back = foot - inward * 14f;
                float tall = Mathf.Clamp(roof(back.x, back.y) - floor - 34f, 58f, 118f);
                cascades.Add(new CavernCascade { foot = new Vector3(foot.x, floor, foot.y), lip = new Vector3(back.x, floor + tall, back.y), inward = inward, width = 7.5f + 3.5f * WorldNoise.Hash01(s, 3, ground.seed) });
            }
        }

        public static void Falls(SheetKit water, SheetKit mist, CavernCascade fall, float pool, int seed)
        {
            var random = new System.Random(seed);
            var side = new Vector3(-fall.inward.y, 0f, fall.inward.x);
            Sheet(water, fall, side, 0f, 1f, 0f, 1f, 1f);
            Sheet(water, fall, side, -fall.width * 0.34f, 0.42f, 1.3f, 0.92f, 0.85f);
            Sheet(water, fall, side, fall.width * 0.4f, 0.36f, 1.9f, 0.86f, 0.8f);
            Sheet(water, fall, side, fall.width * 0.05f, 0.7f, -1.4f, 1f, 0.75f);
            var inward = new Vector3(fall.inward.x, 0f, fall.inward.y);
            for (int i = 0; i < 24; i++)
            {
                float spread = Next(random, -1f, 1f);
                Vector3 seat = fall.foot + side * (spread * fall.width * 0.8f) + inward * Next(random, -3f, 7f) + Vector3.up * Next(random, 0f, 3f);
                Vector3 drift = side * (spread * Next(random, 2f, 7f)) + inward * Next(random, 1f, 12f) + Vector3.up * Next(random, 1f, 8f);
                mist.Board(seat, new Color(0.9f, 0.97f, 1f, (float)random.NextDouble()), Next(random, 2.4f, 6f), Next(random, 0.1f, 0.2f), new Vector4(drift.x, drift.y, drift.z, 0.9f));
            }
            FallShapes.Disc(water, fall.foot, side, fall.width * 0.5f, pool + 0.4f, fall.foot.y + 0.05f, 1f, 1f, 0f, 0f, default, false, Vector3.zero);
            for (int i = 0; i < 22; i++)
            {
                float spread = Next(random, -1f, 1f);
                Vector3 seat = fall.foot + side * (spread * fall.width * 0.55f) + inward * Next(random, -0.6f, 1.6f) + Vector3.up * 0.2f;
                Vector3 drift = side * (spread * Next(random, 0.6f, 2.6f)) + inward * Next(random, 0.4f, 3.4f) + Vector3.up * Next(random, 1.6f, 4.6f);
                mist.Board(seat, new Color(1f, 1.05f, 1.08f, (float)random.NextDouble()), Next(random, 0.8f, 1.7f), Next(random, 0.45f, 0.8f), new Vector4(drift.x, drift.y, drift.z, 0.9f));
            }
            for (int i = 0; i < 16; i++)
            {
                float u = Next(random, 0.15f, 0.9f);
                Vector3 seat = Along(fall, u) + side * Next(random, -fall.width * 0.6f, fall.width * 0.6f) + inward * 1.5f;
                mist.Board(seat, new Color(0.75f, 0.9f, 1f, (float)random.NextDouble()), Next(random, 4f, 9f), Next(random, 0.12f, 0.2f), new Vector4(inward.x * 3f, Next(random, -24f, -10f), inward.z * 3f, 0.7f));
            }
        }

        public static Vector4 Stone(CavernCascade fall, int index, int seed)
        {
            float turn = index % 2 == 0 ? 1f : -1f;
            float across = turn * fall.width * (0.2f + 0.13f * index + 0.1f * WorldNoise.Hash01(index, seed, 31));
            float ahead = 0.4f + 2.4f * WorldNoise.Hash01(index, seed, 32) - 0.15f * index;
            float size = 0.6f + 0.65f * WorldNoise.Hash01(index, seed, 33);
            return new Vector4(fall.foot.x - fall.inward.y * across + fall.inward.x * ahead, fall.foot.y + size * 0.5f, fall.foot.z + fall.inward.x * across + fall.inward.y * ahead, size);
        }

        static Vector3 Along(CavernCascade fall, float u)
        {
            Vector3 flat = Vector3.Lerp(fall.lip, fall.foot, u);
            flat.y = Mathf.Lerp(fall.lip.y, fall.foot.y, u * u);
            return flat;
        }

        static void Sheet(SheetKit kit, CavernCascade fall, Vector3 side, float across, float share, float ahead, float from, float cover)
        {
            const int rows = 16;
            const int columns = 5;
            float run = 0f;
            Vector3 before = Along(fall, 0f);
            int start = kit.points.Count;
            for (int row = 0; row <= rows; row++)
            {
                float u = row / (float)rows;
                Vector3 middle = Along(fall, u);
                run += Vector3.Distance(middle, before) / Mathf.Lerp(7f, 15f, u);
                before = middle;
                float wide = fall.width * share * Mathf.Lerp(0.62f, 1.12f, Mathf.Sqrt(u));
                for (int column = 0; column <= columns; column++)
                {
                    float k = column / (float)columns * 2f - 1f;
                    Vector3 point = middle + side * (across * (0.7f + 0.5f * u) + k * wide * 0.5f) + new Vector3(fall.inward.x, 0f, fall.inward.y) * (ahead * u + (1f - k * k) * 0.9f);
                    point.y -= u > 0.99f ? 1.1f : 0f;
                    float fade = Mathf.Clamp01((u - (1f - from)) * 14f + 0.02f);
                    kit.Point(point, new Color(1f, 0f, 0f, cover * fade), new Vector4(k * wide * 0.5f + across, run, 1f - Mathf.Abs(k), 1f));
                }
            }
            Weave(kit, start, rows, columns);
        }

        static void Weave(SheetKit kit, int start, int rows, int columns)
        {
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int a = start + row * (columns + 1) + column;
                    kit.Quad(a, a + 1, a + columns + 2, a + columns + 1);
                }
            }
        }

        struct StreamRow
        {
            public Vector2 spot;
            public Vector2 side;
            public float level;
            public float half;
            public float slope;
            public float cover;
            public float left;
            public float right;
        }

        static float Reach(CavernGround ground, StreamRow row, float turn)
        {
            float limit = row.half + 3.4f;
            for (float reach = Mathf.Max(0.4f, row.half * 0.4f); reach < limit; reach += 0.4f)
            {
                Vector2 point = row.spot + row.side * (turn * reach);
                if (ground.height(point.x, point.y) > row.level + 0.03f) return reach + 0.35f;
            }
            return row.half + TerrainShape.streamLip + 0.5f;
        }

        static List<StreamRow> StreamRows(CavernGround ground, CavernRiver river)
        {
            const float stride = 1.25f;
            var rows = new List<StreamRow>();
            Vector2 foot = river.line[river.first];
            Vector2 ahead = (river.line[river.first + 1] - foot).normalized;
            float pool = river.halves[river.first] + TerrainShape.streamLip;
            for (float back = pool - 0.3f; back > 0.3f; back -= stride) rows.Add(new StreamRow { spot = foot - ahead * back, level = river.levels[river.first], half = Mathf.Max(0.4f, Mathf.Sqrt(pool * pool - back * back) - TerrainShape.streamLip), cover = 1f });
            int index = river.first;
            for (float at = river.along[river.first]; at < river.along[river.last]; at += stride)
            {
                while (index + 1 < river.last && river.along[index + 1] < at) index++;
                float t = Mathf.InverseLerp(river.along[index], river.along[index + 1], at);
                rows.Add(new StreamRow { spot = Vector2.Lerp(river.line[index], river.line[index + 1], t), level = river.LevelAt(index, t), half = river.HalfAt(index, t), cover = 1f });
            }
            int count = rows.Count;
            float sea = ground.shape.seaLevel;
            for (int i = 0; i < count; i++)
            {
                StreamRow row = rows[i];
                int before = Mathf.Max(0, i - 2);
                int after = Mathf.Min(count - 1, i + 2);
                Vector2 way = (rows[after].spot - rows[before].spot).normalized;
                row.side = new Vector2(-way.y, way.x);
                row.slope = Mathf.Max(0f, (rows[before].level - rows[after].level) / Mathf.Max(0.5f, Vector2.Distance(rows[before].spot, rows[after].spot)));
                row.cover = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(sea + 0.1f, sea + 0.5f, row.level));
                rows[i] = row;
            }
            for (int i = 0; i < count; i++)
            {
                StreamRow row = rows[i];
                row.left = Reach(ground, row, -1f);
                row.right = Reach(ground, row, 1f);
                rows[i] = row;
            }
            for (int pass = 0; pass < 3; pass++)
            {
                StreamRow before = rows[0];
                for (int i = 1; i + 1 < count; i++)
                {
                    StreamRow row = rows[i];
                    StreamRow after = rows[i + 1];
                    StreamRow kept = row;
                    row.slope = before.slope * 0.25f + row.slope * 0.5f + after.slope * 0.25f;
                    row.left = Mathf.Max(row.left, before.left * 0.25f + row.left * 0.5f + after.left * 0.25f);
                    row.right = Mathf.Max(row.right, before.right * 0.25f + row.right * 0.5f + after.right * 0.25f);
                    row.cover = Mathf.Min(row.cover, before.cover * 0.25f + row.cover * 0.5f + after.cover * 0.25f);
                    rows[i] = row;
                    before = kept;
                }
            }
            return rows;
        }

        public static void Stream(SheetKit kit, CavernGround ground, CavernRiver river)
        {
            const int columns = 12;
            List<StreamRow> rows = StreamRows(ground, river);
            Vector2 foot = river.line[river.first];
            float time = 0f;
            float foam = 0f;
            var caps = new float[columns + 1];
            for (int column = 0; column <= columns; column++) caps[column] = float.MaxValue;
            int start = kit.points.Count;
            for (int i = 0; i < rows.Count; i++)
            {
                StreamRow row = rows[i];
                float steep = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.22f, 0.95f, row.slope));
                float stride = i == 0 ? 0f : Mathf.Sqrt((row.spot - rows[i - 1].spot).sqrMagnitude + (row.level - rows[i - 1].level) * (row.level - rows[i - 1].level));
                time += stride / Mathf.Lerp(2f, 11f, steep);
                float away = Vector2.Distance(row.spot, foot);
                foam = Mathf.Max(foam * Mathf.Exp(-stride / 5f), Mathf.Max(steep, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2.5f, 13f, away))));
                float grade = Mathf.Min(row.slope, 4f);
                for (int column = 0; column <= columns; column++)
                {
                    float k = column / (float)columns * 2f - 1f;
                    float across = k * (k < 0f ? row.left : row.right);
                    Vector2 point = row.spot + row.side * across;
                    float bed = ground.height(point.x, point.y);
                    float level = row.level;
                    bool inside = Mathf.Abs(across) <= row.half + 0.7f;
                    if (row.slope > 0.12f && inside && bed - level < 0.9f + 0.6f * grade) level = Mathf.Clamp(level, bed + 0.05f + 0.26f * grade, bed + 0.7f + 0.5f * grade);
                    level = caps[column] = Mathf.Min(level, caps[column] + 0.02f);
                    float depth = level - bed;
                    if (inside && steep > 0f) depth = Mathf.Max(depth, steep * 0.35f * Mathf.Clamp01((row.half + 0.7f - Mathf.Abs(across)) / 0.8f));
                    kit.Point(new Vector3(point.x, level, point.y), new Color(steep, foam, 0f, row.cover), new Vector4(across, time, Mathf.Clamp(depth, -1f, 3f), 0f));
                }
            }
            Weave(kit, start, rows.Count - 1, columns);
        }

        public static void LakeMist(SheetKit mist, CavernGround ground, int seed)
        {
            var random = new System.Random(seed);
            for (int i = 0; i < 46; i++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Lerp(52f, 205f, Mathf.Sqrt((float)random.NextDouble()));
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                float floor = Mathf.Max(ground.height(x, z), ground.shape.seaLevel);
                if (floor > 7f) continue;
                float turn = Next(random, 0f, Mathf.PI * 2f);
                float drift = Next(random, 8f, 24f);
                mist.Board(new Vector3(x, floor + Next(random, 1.5f, 6f), z), new Color(0.42f, 0.62f, 0.7f, (float)random.NextDouble()), Next(random, 15f, 34f), Next(random, 0.014f, 0.03f), new Vector4(Mathf.Cos(turn) * drift, Next(random, -1f, 2.5f), Mathf.Sin(turn) * drift, 0.45f));
            }
        }

        public static void Shaft(SheetKit kit, List<Vector3> normals, float top, float bottom, float narrow, float wide)
        {
            const int around = 36;
            const int rows = 10;
            for (int row = 0; row <= rows; row++)
            {
                float t = row / (float)rows;
                float radius = Mathf.Lerp(narrow, wide, Mathf.Pow(t, 0.9f));
                float height = Mathf.Lerp(top, bottom, t);
                float fade = Mathf.Pow(1f - t, 1.25f);
                for (int i = 0; i <= around; i++)
                {
                    float angle = i * Mathf.PI * 2f / around;
                    kit.Point(new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius), new Color(1f, 1f, 1f, fade), Vector4.zero);
                    normals.Add(new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)));
                }
            }
            for (int row = 0; row < rows; row++)
            {
                for (int i = 0; i < around; i++)
                {
                    int a = row * (around + 1) + i;
                    kit.Quad(a, a + 1, a + around + 2, a + around + 1);
                }
            }
        }

        public static void Draft(SheetKit kit, float height, float radius, int seed)
        {
            var random = new System.Random(seed);
            var form = new Vector4(height, radius, 0f, 0f);
            int start = kit.points.Count;
            for (int i = 0; i < 4; i++)
            {
                float x = i == 0 || i == 3 ? -1f : 1f;
                float z = i < 2 ? -1f : 1f;
                kit.Point(new Vector3(x * 1.5f, 0.25f / height, z * 1.5f), Color.white, new Vector4(x * 1.3f, z * 1.3f, 0f, 0f), form);
            }
            kit.Quad(start, start + 3, start + 2, start + 1);
            const int around = 20;
            const int rows = 12;
            for (int layer = 0; layer < 2; layer++)
            {
                start = kit.points.Count;
                float reach = layer == 0 ? 1f : 0.52f;
                for (int row = 0; row <= rows; row++)
                {
                    float share = row / (float)rows;
                    for (int i = 0; i <= around; i++)
                    {
                        float angle = i * Mathf.PI * 2f / around;
                        kit.Point(new Vector3(Mathf.Cos(angle) * reach, share, Mathf.Sin(angle) * reach), Color.white, new Vector4(i / (float)around, 0f, height, 1f), form);
                    }
                }
                Weave(kit, start, rows, around);
            }
            int motes = Mathf.Clamp(Mathf.RoundToInt(height * 1.7f), 40, 130);
            for (int i = 0; i < motes; i++)
            {
                start = kit.points.Count;
                var root = new Vector3(Next(random, 0f, 6.28f), 0f, Mathf.Sqrt((float)random.NextDouble()));
                var path = new Vector4(height, radius, 9f / height * Next(random, 0.7f, 1.25f), (float)random.NextDouble());
                float size = Mathf.Lerp(0.05f, 0.2f, Mathf.Pow((float)random.NextDouble(), 2f));
                for (int c = 0; c < 4; c++) kit.Point(root, Color.white, new Vector4(c == 0 || c == 3 ? -1f : 1f, c < 2 ? -1f : 1f, size, 2f), path);
                kit.Quad(start, start + 1, start + 2, start + 3);
            }
        }
    }
}
