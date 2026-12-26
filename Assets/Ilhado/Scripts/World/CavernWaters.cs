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
        const float bedLift = 0.55f;
        const float halfStream = 3.1f;

        static float Bank(Vector2 spot, int seed, int salt) => halfStream * (0.84f + 0.4f * Mathf.PerlinNoise(spot.x * 0.09f + salt * 13.7f + seed % 97, spot.y * 0.09f + salt * 5.3f));

        static float Next(System.Random random, float low, float high) => low + (float)random.NextDouble() * (high - low);

        public static void Plan(CavernGround ground, Func<float, float, float> roof, List<CavernCascade> cascades)
        {
            IReadOnlyList<Vector2[]> streams = ground.shape.cavernStreams;
            for (int s = 0; s < streams.Count; s++)
            {
                Vector2[] line = streams[s];
                int seat = -1;
                for (int i = 1; i + 8 < line.Length; i++)
                {
                    float here = ground.height(line[i].x, line[i].y);
                    float ahead = ground.height(line[i + 5].x, line[i + 5].y);
                    if (line[i].magnitude > 606f || here > ahead + 5f) continue;
                    seat = i;
                    break;
                }
                if (seat < 0) continue;
                Vector2 foot = line[seat];
                Vector2 inward = (line[seat + 4] - foot).normalized;
                float floor = Mathf.Max(ground.height(foot.x, foot.y), ground.shape.seaLevel);
                Vector2 back = foot - inward * 14f;
                float tall = Mathf.Clamp(roof(back.x, back.y) - floor - 34f, 58f, 118f);
                cascades.Add(new CavernCascade { foot = new Vector3(foot.x, floor + 0.2f, foot.y), lip = new Vector3(back.x, floor + tall, back.y), inward = inward, width = 7.5f + 3.5f * WorldNoise.Hash01(s, 3, ground.seed) });
            }
        }

        public static void Falls(SheetKit water, SheetKit mist, CavernCascade fall, int seed)
        {
            var random = new System.Random(seed);
            var side = new Vector3(-fall.inward.y, 0f, fall.inward.x);
            Sheet(water, fall, side, 0f, 1f, 0f, 1f, 1f);
            Sheet(water, fall, side, -fall.width * 0.34f, 0.42f, 1.3f, 0.92f, 0.85f);
            Sheet(water, fall, side, fall.width * 0.4f, 0.36f, 1.9f, 0.86f, 0.8f);
            Sheet(water, fall, side, fall.width * 0.05f, 0.7f, -1.4f, 1f, 0.75f);
            var inward = new Vector3(fall.inward.x, 0f, fall.inward.y);
            for (int i = 0; i < 40; i++)
            {
                float spread = Next(random, -1f, 1f);
                Vector3 seat = fall.foot + side * (spread * fall.width * 0.8f) + inward * Next(random, -3f, 7f) + Vector3.up * Next(random, 0f, 3f);
                Vector3 drift = side * (spread * Next(random, 2f, 7f)) + inward * Next(random, 1f, 12f) + Vector3.up * Next(random, 2f, 11f);
                mist.Board(seat, new Color(0.9f, 0.97f, 1f, (float)random.NextDouble()), Next(random, 3.5f, 8.5f), Next(random, 0.1f, 0.2f), new Vector4(drift.x, drift.y, drift.z, 0.9f));
            }
            for (int i = 0; i < 16; i++)
            {
                float u = Next(random, 0.15f, 0.9f);
                Vector3 seat = Along(fall, u) + side * Next(random, -fall.width * 0.6f, fall.width * 0.6f) + inward * 1.5f;
                mist.Board(seat, new Color(0.75f, 0.9f, 1f, (float)random.NextDouble()), Next(random, 4f, 9f), Next(random, 0.12f, 0.2f), new Vector4(inward.x * 3f, Next(random, -24f, -10f), inward.z * 3f, 0.7f));
            }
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
                run += Vector3.Distance(middle, before);
                before = middle;
                float wide = fall.width * share * Mathf.Lerp(0.62f, 1.12f, Mathf.Sqrt(u));
                for (int column = 0; column <= columns; column++)
                {
                    float k = column / (float)columns * 2f - 1f;
                    Vector3 point = middle + side * (across * (0.7f + 0.5f * u) + k * wide * 0.5f) + new Vector3(fall.inward.x, 0f, fall.inward.y) * (ahead * u + (1f - k * k) * 0.9f);
                    point.y -= u > 0.99f ? 0.6f : 0f;
                    float fade = Mathf.Clamp01((u - (1f - from)) * 14f + 0.02f);
                    kit.Point(point, new Color(1f, 0f, 0f, cover * fade), new Vector4(k * wide * 0.5f + across, run, k, 0f));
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

        public static void Stream(SheetKit kit, CavernGround ground, Vector2[] line, Vector3 source, Func<float, float, bool> covered, List<Vector3> path)
        {
            const float stride = 2.5f;
            const int columns = 6;
            var spots = new List<Vector2>();
            float skip = float.MaxValue;
            int first = 0;
            for (int i = 0; i < line.Length; i++)
            {
                float gap = (line[i] - new Vector2(source.x, source.z)).sqrMagnitude;
                if (gap >= skip) continue;
                skip = gap;
                first = i;
            }
            for (int i = first; i + 1 < line.Length; i++)
            {
                int steps = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(line[i], line[i + 1]) / stride));
                for (int k = 0; k < steps; k++) spots.Add(Vector2.Lerp(line[i], line[i + 1], k / (float)steps));
            }
            for (int pass = 0; pass < 8; pass++)
            {
                for (int i = 1; i + 1 < spots.Count; i++) spots[i] = (spots[i - 1] + spots[i] * 2f + spots[i + 1]) * 0.25f;
            }
            float level = float.MaxValue;
            float run = 0f;
            int rows = 0;
            int start = kit.points.Count;
            for (int i = 0; i + 1 < spots.Count; i++)
            {
                Vector2 spot = spots[i];
                Vector2 way = (spots[Mathf.Min(spots.Count - 1, i + 3)] - spots[Mathf.Max(0, i - 3)]).normalized;
                var side = new Vector2(-way.y, way.x);
                float bed = ground.height(spot.x, spot.y);
                if (bed < ground.shape.seaLevel - 0.7f) break;
                float before = level;
                bool hidden = covered(spot.x, spot.y);
                level = Mathf.Max(Mathf.Min(level, bed + bedLift), bed + 0.16f);
                if (hidden) level = Mathf.Min(before, bed - 0.35f);
                level = Mathf.Max(level, ground.shape.seaLevel + 0.02f);
                float steep = i == 0 ? 0f : Mathf.Clamp01((before - level) / stride * 1.3f);
                run += i == 0 ? 0f : Mathf.Sqrt(stride * stride + (before - level) * (before - level));
                path.Add(new Vector3(spot.x, level, spot.y));
                float left = Bank(spot, ground.seed, 5);
                float right = Bank(spot, ground.seed, 9);
                for (int column = 0; column <= columns; column++)
                {
                    float k = column / (float)columns * 2f - 1f;
                    Vector2 point = spot + side * (k * (k < 0f ? left : right));
                    kit.Point(new Vector3(point.x, level - Mathf.Abs(k) * 0.05f, point.y), new Color(Mathf.Min(0.92f, steep), i < 5 ? 0.8f - i * 0.14f : steep * 0.6f, 0f, hidden ? 0f : 0.9f), new Vector4(k * halfStream, run, k * 0.94f, 0f));
                }
                rows++;
            }
            Weave(kit, start, rows - 1, columns);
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
