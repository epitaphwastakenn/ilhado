using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public sealed class TreasurePainter
    {
        public const int width = 1180;
        public const int height = 830;
        const int cell = 3;
        const float textShare = 0.27f;

        readonly TerrainGenerator terrain;
        readonly Vector3 spot;
        readonly int seed;
        readonly System.Random random;
        readonly float[] ink = new float[width * height];
        readonly float[] red = new float[width * height];
        readonly float[] road = new float[width * height];
        readonly int columns = width / cell + 3;
        readonly int rows = height / cell + 3;
        float[] heights;
        float[] shore;
        float scale;
        Vector2 origin;
        Vector2 cross;
        Vector2 landmark;
        bool hasLandmark;

        TreasurePainter(ushort id, Vector3 target)
        {
            terrain = Game.terrain;
            spot = target;
            seed = id * 7919 + 13;
            random = new System.Random(seed);
        }

        public static Task<Color32[]> Paint(ushort id, Vector3 target) => Task.Run(() => Draw(id, target));

        static Color32[] Draw(ushort id, Vector3 target)
        {
            var painter = new TreasurePainter(id, target);
            painter.Frame();
            painter.Survey();
            painter.Roads();
            painter.Houses();
            painter.Woods();
            painter.Compass();
            painter.Cross();
            return painter.Compose();
        }

        public static Texture2D Upload(Color32[] pixels)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = "MapaTesouro", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        float Roll(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());

        Vector2 ToPaper(float x, float z) => new Vector2((x - origin.x) / scale, (z - origin.y) / scale);

        Vector2 ToWorld(float x, float y) => new Vector2(origin.x + x * scale, origin.y + y * scale);

        void Frame()
        {
            float span = 560f;
            Vector2 lean = new Vector2(Roll(-0.5f, 0.5f), Roll(-0.5f, 0.5f));
            hasLandmark = TreasureHint.Landmark(spot, out PoiInfo poi);
            if (hasLandmark)
            {
                Vector3 way = poi.position - spot;
                way.y = 0f;
                span = Mathf.Clamp(way.magnitude * 2.3f, 440f, 820f);
                lean = new Vector2(way.x, way.z).normalized;
            }
            scale = span / width;
            float free = height * (1f - textShare);
            cross = new Vector2(width * (0.5f - lean.x * 0.2f), height * textShare + free * (0.5f - lean.y * 0.2f));
            origin = new Vector2(spot.x - cross.x * scale, spot.z - cross.y * scale);
            if (hasLandmark) landmark = ToPaper(poi.position.x, poi.position.z);
        }

        void Survey()
        {
            heights = new float[columns * rows];
            shore = new float[columns * rows];
            Parallel.For(0, rows, y =>
            {
                for (int x = 0; x < columns; x++)
                {
                    Vector2 point = ToWorld((x - 1) * cell, (y - 1) * cell);
                    float at = terrain.SurfaceHeight(point.x, point.y) - terrain.seaLevel;
                    heights[y * columns + x] = at;
                    shore[y * columns + x] = at > 0f ? 0f : 9999f;
                }
            });
            const float slant = 1.4142f;
            for (int y = 1; y < rows; y++) for (int x = 1; x < columns - 1; x++) Nearer(x, y, -1, 0, 1f, 0, -1, 1f, -1, -1, slant, 1, -1, slant);
            for (int y = rows - 2; y >= 0; y--) for (int x = columns - 2; x > 0; x--) Nearer(x, y, 1, 0, 1f, 0, 1, 1f, 1, 1, slant, -1, 1, slant);
            for (int i = 0; i < road.Length; i++) road[i] = 99f;
        }

        void Nearer(int x, int y, int ax, int ay, float a, int bx, int by, float b, int cx, int cy, float c, int dx, int dy, float d)
        {
            int at = y * columns + x;
            float best = Mathf.Min(Mathf.Min(shore[(y + ay) * columns + x + ax] + a, shore[(y + by) * columns + x + bx] + b), Mathf.Min(shore[(y + cy) * columns + x + cx] + c, shore[(y + dy) * columns + x + dx] + d));
            if (best < shore[at]) shore[at] = best;
        }

        float Read(float[] field, float x, float y)
        {
            float fx = Mathf.Clamp(x / cell + 1f, 0f, columns - 1.01f);
            float fy = Mathf.Clamp(y / cell + 1f, 0f, rows - 1.01f);
            int ix = (int)fx;
            int iy = (int)fy;
            fx -= ix;
            fy -= iy;
            int at = iy * columns + ix;
            return Mathf.Lerp(Mathf.Lerp(field[at], field[at + 1], fx), Mathf.Lerp(field[at + columns], field[at + columns + 1], fx), fy);
        }

        void Stroke(float[] sheet, Vector2 from, Vector2 to, float fromWidth, float toWidth, float strength = 1f)
        {
            float reach = Mathf.Max(fromWidth, toWidth) + 2f;
            int minX = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(from.x, to.x) - reach), 0, width - 1);
            int maxX = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(from.x, to.x) + reach), 0, width - 1);
            int minY = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(from.y, to.y) - reach), 0, height - 1);
            int maxY = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(from.y, to.y) + reach), 0, height - 1);
            Vector2 way = to - from;
            float length = Mathf.Max(0.001f, way.sqrMagnitude);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    var point = new Vector2(x, y);
                    float t = Mathf.Clamp01(Vector2.Dot(point - from, way) / length);
                    float rough = (Mathf.PerlinNoise(x * 0.21f + seed, y * 0.21f) - 0.5f) * 1.3f;
                    float mark = Mathf.Clamp01(Mathf.Lerp(fromWidth, toWidth, t) * 0.5f + 0.5f + rough * 0.6f - (point - from - way * t).magnitude) * strength;
                    int at = y * width + x;
                    if (mark > sheet[at]) sheet[at] = mark;
                }
            }
        }

        void Curve(float[] sheet, Vector2 from, Vector2 bend, Vector2 to, float fromWidth, float toWidth, int parts, float strength = 1f)
        {
            Vector2 last = from;
            for (int i = 1; i <= parts; i++)
            {
                float t = i / (float)parts;
                Vector2 next = Vector2.Lerp(Vector2.Lerp(from, bend, t), Vector2.Lerp(bend, to, t), t);
                Stroke(sheet, last, next, Mathf.Lerp(fromWidth, toWidth, (i - 1f) / parts), Mathf.Lerp(fromWidth, toWidth, t), strength);
                last = next;
            }
        }

        bool Inside(Vector2 point, float margin) => point.x > -margin && point.y > -margin && point.x < width + margin && point.y < height + margin;

        void Roads()
        {
            RoadNetwork network = Game.pois != null ? Game.pois.roadNetwork : null;
            if (network == null) return;
            for (int l = 0; l < network.lines.Count; l++)
            {
                Vector2[] points = network.lines[l].points;
                if (points == null || points.Length < 2) continue;
                float half = network.lines[l].kind == RoadClass.Track ? 1.2f : 0f;
                Vector2 last = ToPaper(points[0].x, points[0].y);
                for (int i = 1; i < points.Length; i++)
                {
                    Vector2 next = ToPaper(points[i].x, points[i].y);
                    if ((next - last).sqrMagnitude < 9f && i < points.Length - 1) continue;
                    if (Inside(next, 20f) || Inside(last, 20f)) Bed(last, next, half);
                    last = next;
                }
            }
        }

        void Bed(Vector2 from, Vector2 to, float extra)
        {
            const float reach = 8f;
            int minX = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(from.x, to.x) - reach), 0, width - 1);
            int maxX = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(from.x, to.x) + reach), 0, width - 1);
            int minY = Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(from.y, to.y) - reach), 0, height - 1);
            int maxY = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(from.y, to.y) + reach), 0, height - 1);
            Vector2 way = to - from;
            float length = Mathf.Max(0.001f, way.sqrMagnitude);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    var point = new Vector2(x, y);
                    float distance = (point - from - way * Mathf.Clamp01(Vector2.Dot(point - from, way) / length)).magnitude + extra;
                    int at = y * width + x;
                    if (distance < road[at]) road[at] = distance;
                }
            }
        }

        void Houses()
        {
            IReadOnlyList<PoiMapMark> marks = Game.pois != null ? Game.pois.mapMarks : null;
            for (int m = 0; marks != null && m < marks.Count; m++)
            {
                PoiMapMark mark = marks[m];
                Vector2 center = ToPaper(mark.center.x, mark.center.y);
                Vector2 half = mark.halfSize / scale;
                if (!Inside(center, 10f) || Mathf.Min(half.x, half.y) < 2.2f || Mathf.Max(half.x, half.y) > 90f) continue;
                if (mark.round)
                {
                    for (int i = 0; i < 14; i++) Stroke(ink, center + Spoke(i / 14f) * half.x, center + Spoke((i + 1) / 14f) * half.x, 1.5f, 1.5f, 0.85f);
                    continue;
                }
                float yaw = -mark.yaw * Mathf.Deg2Rad;
                Vector2 right = new Vector2(Mathf.Cos(yaw), Mathf.Sin(yaw));
                Vector2 up = new Vector2(-right.y, right.x);
                Vector2 a = center - right * half.x - up * half.y;
                Vector2 b = center + right * half.x - up * half.y;
                Vector2 c = center + right * half.x + up * half.y;
                Vector2 d = center - right * half.x + up * half.y;
                Stroke(ink, a, b, 2f, 2f, 0.9f);
                Stroke(ink, b, c, 2f, 2f, 0.9f);
                Stroke(ink, c, d, 1.5f, 1.5f, 0.9f);
                Stroke(ink, d, a, 1.5f, 1.5f, 0.9f);
                int lines = Mathf.Clamp(Mathf.FloorToInt(half.x * 2f / 4.5f), 0, 24);
                for (int i = 1; i < lines; i++) Stroke(ink, Vector2.Lerp(a, b, i / (float)lines), Vector2.Lerp(d, c, i / (float)lines), 1f, 0.8f, 0.45f);
            }
        }

        static Vector2 Spoke(float turn) => new Vector2(Mathf.Cos(turn * Mathf.PI * 2f), Mathf.Sin(turn * Mathf.PI * 2f));

        void Woods()
        {
            var found = new List<Obstacle>();
            const float step = 27f;
            for (float y = height * textShare; y < height - 30f; y += step)
            {
                for (float x = 34f; x < width - 34f; x += step)
                {
                    var at = new Vector2(x + Roll(-9f, 9f), y + Roll(-8f, 8f));
                    if ((at - cross).magnitude < 58f || Read(heights, at.x, at.y) < 1f || road[Mathf.Clamp((int)at.y, 0, height - 1) * width + Mathf.Clamp((int)at.x, 0, width - 1)] < 8f) continue;
                    Vector2 point = ToWorld(at.x, at.y);
                    if (Game.pois != null && Game.pois.IsInsidePoi(new Vector3(point.x, 0f, point.y), 0f)) continue;
                    terrain.QueryObstacles(new Vector3(point.x, terrain.GetHeight(point.x, point.y), point.y), 9f, found);
                    if (found.Count < 2) continue;
                    float size = Roll(5.5f, 8f);
                    Stroke(ink, at, at + new Vector2(Roll(-1f, 1f), size * 0.8f), 1.7f, 1.2f, 0.8f);
                    Vector2 crown = at + new Vector2(0f, size * 1.35f);
                    for (int i = 0; i < 9; i++) Stroke(ink, crown + Vector2.Scale(Spoke(i / 9f), new Vector2(size * 0.85f, size * 0.7f)), crown + Vector2.Scale(Spoke((i + 1) / 9f), new Vector2(size * 0.85f, size * 0.7f)), i > 5 ? 2f : 1.2f, i > 5 ? 2f : 1.2f, 0.8f);
                }
            }
        }

        void Compass()
        {
            bool left = cross.x > width * 0.5f;
            var center = new Vector2(left ? 118f : width - 118f, height - 122f);
            for (int i = 0; i < 8; i++)
            {
                Vector2 way = Spoke(i / 8f);
                Vector2 side = new Vector2(-way.y, way.x);
                float reach = i == 2 ? 52f : i % 2 == 0 ? 42f : 21f;
                float wide = i % 2 == 0 ? 6.5f : 4f;
                Vector2 tip = center + way * reach;
                Stroke(ink, center + side * wide, tip, 1.6f, 1.2f);
                Stroke(ink, center - side * wide, tip, 1.6f, 1.2f);
                for (float f = 0.15f; f < 0.95f; f += 0.09f) Stroke(ink, center + way * reach * f, center + way * reach * f + side * wide * (1f - f), 1.3f, 1.3f);
            }
            for (int i = 0; i < 28; i++) Stroke(ink, center + Spoke(i / 28f) * 27f, center + Spoke((i + 1) / 28f) * 27f, 1.2f, 1.2f, 0.8f);
            Vector2 letter = center + new Vector2(-6f, 59f);
            Stroke(ink, letter, letter + new Vector2(0f, 17f), 2.4f, 2f);
            Stroke(ink, letter + new Vector2(0f, 17f), letter + new Vector2(12f, 0f), 2.4f, 2.4f);
            Stroke(ink, letter + new Vector2(12f, 0f), letter + new Vector2(12f, 17f), 2f, 2.4f);
        }

        void Cross()
        {
            const float arm = 25f;
            Curve(red, cross + new Vector2(-arm, -arm * 0.92f), cross + new Vector2(3f, -3f), cross + new Vector2(arm * 1.08f, arm), 5f, 9.5f, 8);
            Curve(red, cross + new Vector2(-arm * 0.94f, arm * 1.04f), cross + new Vector2(-2f, -2f), cross + new Vector2(arm, -arm), 9.5f, 5.5f, 8);
            Vector2 start = hasLandmark ? landmark : cross + Spoke(Roll(0f, 1f)) * 260f;
            start.x = Mathf.Clamp(start.x, 60f, width - 60f);
            start.y = Mathf.Clamp(start.y, height * textShare + 20f, height - 60f);
            Vector2 way = start - cross;
            float length = way.magnitude;
            if (length < 90f) return;
            way /= length;
            var side = new Vector2(-way.y, way.x);
            Vector2 bend = cross + way * length * 0.5f + side * length * Roll(0.12f, 0.24f) * (random.Next(2) == 0 ? 1f : -1f);
            Vector2 begin = cross + way * length * 0.97f;
            Vector2 end = cross + (bend - cross).normalized * 42f;
            int dashes = Mathf.Max(3, Mathf.RoundToInt(length / 22f));
            for (int i = 0; i < dashes; i++)
            {
                float t = i / (float)dashes;
                float next = t + 0.56f / dashes;
                Vector2 a = Vector2.Lerp(Vector2.Lerp(begin, bend, t), Vector2.Lerp(bend, end, t), t);
                Vector2 b = Vector2.Lerp(Vector2.Lerp(begin, bend, next), Vector2.Lerp(bend, end, next), next);
                Stroke(red, a, b, 3.6f, 3.2f, 0.88f);
            }
        }

        Color32[] Compose()
        {
            var pixels = new Color32[width * height];
            var paper = new Color(0.87f, 0.75f, 0.53f);
            var brown = new Color(0.4f, 0.24f, 0.1f);
            var inkColor = new Color(0.23f, 0.13f, 0.07f);
            var redColor = new Color(0.68f, 0.09f, 0.06f);
            var seaWash = new Color(0.72f, 0.72f, 0.57f);
            float shift = seed % 997 * 0.37f;
            var ring = new Vector2(width * (cross.x > width * 0.5f ? 0.13f : 0.86f), height * 0.2f);
            Parallel.For(0, height, y =>
            {
                for (int x = 0; x < width; x++)
                {
                    int at = y * width + x;
                    float broad = Mathf.PerlinNoise(x * 0.0055f + shift, y * 0.0055f + 3f);
                    float mid = Mathf.PerlinNoise(x * 0.034f + shift, y * 0.028f + 9f);
                    float fiber = Mathf.PerlinNoise(x * 0.4f, y * 0.06f + shift);
                    float fine = Mathf.PerlinNoise(x * 0.17f + shift, y * 0.17f + 40f);
                    float edge = Mathf.Min(Mathf.Min(x, width - 1 - x), Mathf.Min(y, height - 1 - y));
                    float tear = 5f + Mathf.PerlinNoise(x * 0.02f + shift, y * 0.02f) * 20f + mid * 9f + fine * 5f;
                    float body = edge - tear;
                    float alpha = Mathf.Clamp01(body + 0.5f);
                    if (alpha <= 0f)
                    {
                        pixels[at] = new Color32(70, 42, 20, 0);
                        continue;
                    }
                    Color color = paper * (1f + (broad - 0.5f) * 0.24f + (mid - 0.5f) * 0.1f + (fiber - 0.5f) * 0.07f);
                    float worn = Mathf.Clamp01(1f - body / 120f);
                    color = Color.Lerp(color, brown, worn * worn * 0.5f + Mathf.Clamp01(broad - 0.6f) * 0.5f);
                    float creaseA = Mathf.Abs(x - width * 0.335f + (mid - 0.5f) * 5f);
                    float creaseB = Mathf.Abs(x - width * 0.667f + (mid - 0.5f) * 5f);
                    float creaseC = Mathf.Abs(y - height * 0.5f + (mid - 0.5f) * 5f);
                    float crease = Mathf.Min(creaseA, Mathf.Min(creaseB, creaseC));
                    color *= 1f - 0.17f * Mathf.Clamp01(1f - crease / 2.2f) + 0.06f * Mathf.Clamp01(1f - Mathf.Abs(crease - 4f) / 2.5f);
                    float halo = Mathf.Abs(new Vector2(x - ring.x, y - ring.y).magnitude - 66f + (mid - 0.5f) * 5f);
                    color = Color.Lerp(color, brown, Mathf.Clamp01(1f - halo / 4.5f) * 0.3f * Mathf.Clamp01(broad * 2f - 0.3f));
                    float room = Mathf.Min(Mathf.Min(body - 14f, y - height * textShare + (broad - 0.5f) * 40f), 60f);
                    float shown = Mathf.Clamp01(room / 46f);
                    float line = 0f;
                    if (shown > 0f)
                    {
                        float wx = x + (Mathf.PerlinNoise(x * 0.045f + 7f, y * 0.045f) - 0.5f) * 5f;
                        float wy = y + (Mathf.PerlinNoise(x * 0.045f, y * 0.045f + 7f) - 0.5f) * 5f;
                        float h = Read(heights, wx, wy);
                        float gx = (Read(heights, wx + 3f, wy) - Read(heights, wx - 3f, wy)) / 6f;
                        float gy = (Read(heights, wx, wy + 3f) - Read(heights, wx, wy - 3f)) / 6f;
                        float slope = Mathf.Max(0.004f, Mathf.Sqrt(gx * gx + gy * gy));
                        float coast = Mathf.Abs(h) / slope;
                        line = Mathf.Clamp01(1.9f + fine * 1.2f - coast) * 0.95f;
                        if (h <= 0f)
                        {
                            float away = Read(shore, wx, wy) * cell;
                            color = Color.Lerp(color, seaWash * (0.94f + broad * 0.12f), shown * 0.42f);
                            color = Color.Lerp(color, new Color(0.45f, 0.52f, 0.45f), shown * 0.3f * Mathf.Clamp01(1f - away / 46f));
                            for (int r = 0; r < 4; r++)
                            {
                                float target = 8f + r * r * 3.2f + r * 7f;
                                line = Mathf.Max(line, Mathf.Clamp01(1.25f - Mathf.Abs(away - target + (mid - 0.5f) * 4f)) * (0.55f - r * 0.11f) * Mathf.Clamp01(fine * 3f - 0.55f));
                            }
                        }
                        else
                        {
                            float grade = slope / scale;
                            float shade = (gx * 0.75f - gy * 0.65f) / scale;
                            float contour = Mathf.Abs(Mathf.Repeat(h / 8f + 0.5f, 1f) - 0.5f) * 8f / slope;
                            line = Mathf.Max(line, Mathf.Clamp01(1.05f - contour) * 0.2f);
                            float hatch = Mathf.Abs(Mathf.Repeat((wx + wy * 0.8f) / 6.5f, 1f) - 0.5f);
                            line = Mathf.Max(line, Mathf.Clamp01((-shade - 0.2f) * 2.6f) * Mathf.Clamp01((hatch - 0.3f) * 9f) * 0.62f * Mathf.Clamp01(fine * 2.4f - 0.3f));
                            color *= 1f - Mathf.Clamp01(-shade * 0.32f) * 0.35f * shown - Mathf.Clamp01(grade - 1f) * 0.06f * shown;
                            float bed = road[at];
                            if (bed < 6f)
                            {
                                if (bed < 2.6f) line = 0f;
                                color = Color.Lerp(color, paper * 1.1f, Mathf.Clamp01(3.2f - bed) * shown * 0.55f);
                                line = Mathf.Max(line, Mathf.Clamp01(1.25f - Mathf.Abs(bed - 3.1f)) * 0.75f);
                            }
                        }
                        line *= shown;
                    }
                    line = Mathf.Max(line, ink[at] * (ink[at] > 0f ? Mathf.Clamp01(shown * 1.6f) : 0f)) * (0.78f + fine * 0.35f);
                    color = Color.Lerp(color, inkColor, Mathf.Clamp01(line) * 0.88f);
                    color = Color.Lerp(color, redColor, Mathf.Clamp01(red[at] * (0.8f + fine * 0.35f)) * 0.93f);
                    float burnt = Mathf.Clamp01(1f - body / (3.5f + mid * 9f));
                    color = Color.Lerp(color, new Color(0.17f, 0.09f, 0.04f), burnt * 0.85f);
                    color.a = alpha;
                    pixels[at] = color;
                }
            });
            return pixels;
        }
    }
}
