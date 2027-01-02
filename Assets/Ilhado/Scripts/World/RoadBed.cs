using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct RoadGuard
    {
        public int site;
        public Vector2 center;
        public float radius;
    }

    public sealed class RoadBed
    {
        static readonly float[] highwayGrades = { 0.09f, 0.11f, 0.135f, 0.165f, 0.2f, 0.25f, 0.31f, 0.4f, 0.55f };
        static readonly float[] trackGrades = { 0.15f, 0.19f, 0.24f, 0.3f, 0.38f, 0.5f, 0.7f };

        public const float widestBlend = 17f;

        static readonly float[] softGrades = { 0.3f, 0.34f, 0.38f, 0.43f, 0.5f };
        const float harshGrade = 0.35f;
        const float deepestCut = 7f;

        readonly RoadNetwork network;
        const float gateRoom = 9f;

        readonly IReadOnlyList<RoadGuard> guards;
        readonly bool soft;
        float[] weight;
        float[] sum;
        float[] total;
        float[] near;
        float[] level;
        float[] reachOf;
        float[] sunk;
        readonly List<int> touched = new List<int>();

        public float worstCut { get; private set; }

        public RoadBed(RoadNetwork network, IReadOnlyList<RoadGuard> guards, bool soft = false)
        {
            this.network = network;
            this.guards = guards;
            this.soft = soft;
        }

        public static float Shoulder(RoadClass kind) => kind == RoadClass.Highway ? 2.6f : kind == RoadClass.Street ? 1.7f : 1.3f;

        public void Solve(System.Func<float, float, float> ground, float floor)
        {
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                line.heights = new float[line.points.Length];
                line.cuts = new float[line.points.Length];
                if (line.site >= 0)
                {
                    for (int k = 0; k < line.heights.Length; k++) line.heights[k] = line.level;
                    continue;
                }
                Profile(line, ground, floor);
            }
        }

        public static float GroundUnder(RoadLine line, int k, System.Func<float, float, float> ground, float floor)
        {
            Vector2 point = line.points[k];
            Vector2 tangent = line.Direction(line.along[k]);
            var normal = new Vector2(tangent.y, -tangent.x) * (line.width * 0.45f);
            return Mathf.Max(floor, (ground(point.x, point.y) * 2f + ground(point.x + normal.x, point.y + normal.y) + ground(point.x - normal.x, point.y - normal.y)) * 0.25f);
        }

        void Profile(RoadLine line, System.Func<float, float, float> ground, float floor)
        {
            int count = line.points.Length;
            bool highway = line.kind != RoadClass.Track;
            float limit = highway ? 4.5f : 2.2f;
            var target = new float[count];
            var pinned = new bool[count];
            float[] profile = line.heights;
            RoadLine main = null;
            for (int j = 0; j < network.joints.Count && main == null; j++)
            {
                if (network.joints[j].arm == line.index && !network.joints[j].atStart) main = network.lines[network.joints[j].main];
            }
            for (int k = 0; k < count; k++)
            {
                Vector2 point = line.points[k];
                target[k] = GroundUnder(line, k, ground, floor);
                float left = line.length - line.along[k];
                if (line.startSite >= 0 && line.along[k] <= line.startFlat)
                {
                    target[k] = line.startLevel;
                    pinned[k] = true;
                }
                else if (line.endSite >= 0 && left <= line.endFlat)
                {
                    target[k] = line.endLevel;
                    pinned[k] = true;
                }
                else if (main != null && left <= main.width * 0.5f + 4f)
                {
                    main.Nearest(point, out float at);
                    target[k] = main.HeightAt(at);
                    pinned[k] = true;
                }
            }
            float[] grades = highway ? highwayGrades : trackGrades;
            for (int g = 0; g < grades.Length; g++)
            {
                System.Array.Copy(target, profile, count);
                Smooth(profile, pinned, highway ? 6 : 3, highway ? 4 : 2);
                for (int pass = 0; pass < 4; pass++)
                {
                    Clamp(line, profile, pinned, grades[g]);
                    Smooth(profile, pinned, highway ? 4 : 2, pass == 3 ? 1 : 2);
                }
                Clamp(line, profile, pinned, grades[g] * 1.12f);
                float worst = 0f;
                float jump = 0f;
                for (int k = 0; k < count; k++)
                {
                    profile[k] = Mathf.Max(profile[k], floor);
                    worst = Mathf.Max(worst, Mathf.Abs(profile[k] - target[k]));
                    if (k > 0) jump = Mathf.Max(jump, Mathf.Abs(profile[k] - profile[k - 1]) / Mathf.Max(0.05f, line.along[k] - line.along[k - 1]));
                }
                if (worst <= limit && jump <= grades[g] * 1.2f) break;
            }
            if (soft && Steepest(line, profile) > harshGrade) Soften(line, profile, target, pinned, floor);
            for (int k = 0; k < count; k++)
            {
                line.cuts[k] = Mathf.Abs(profile[k] - target[k]);
                worstCut = Mathf.Max(worstCut, line.cuts[k]);
            }
        }

        static float Steepest(RoadLine line, float[] profile)
        {
            float worst = 0f;
            for (int k = 1; k < profile.Length; k++) worst = Mathf.Max(worst, Mathf.Abs(profile[k] - profile[k - 1]) / Mathf.Max(0.05f, line.along[k] - line.along[k - 1]));
            return worst;
        }

        static void Soften(RoadLine line, float[] profile, float[] target, bool[] pinned, float floor)
        {
            int count = profile.Length;
            float least = LeastGrade(line, profile, pinned);
            if (least > softGrades[0])
            {
                Release(line, pinned);
                least = LeastGrade(line, profile, pinned);
            }
            var harsh = (float[])profile.Clone();
            for (int g = 0; g < softGrades.Length; g++)
            {
                float grade = Mathf.Max(softGrades[g], least * 1.04f);
                System.Array.Copy(harsh, profile, count);
                Clamp(line, profile, pinned, grade);
                Smooth(profile, pinned, 2, 2);
                Clamp(line, profile, pinned, grade);
                float worst = 0f;
                for (int k = 0; k < count; k++)
                {
                    profile[k] = Mathf.Max(profile[k], floor);
                    worst = Mathf.Max(worst, Mathf.Abs(profile[k] - target[k]));
                }
                if (worst <= deepestCut) return;
            }
        }

        static void Release(RoadLine line, bool[] pinned)
        {
            for (int k = 0; k < pinned.Length; k++)
            {
                float s = line.along[k];
                if (line.startSite >= 0 && s <= line.startFlat && s > Mathf.Max(2.5f, line.startFlat * 0.4f)) pinned[k] = false;
                if (line.endSite >= 0 && line.length - s <= line.endFlat && line.length - s > Mathf.Max(2.5f, line.endFlat * 0.4f)) pinned[k] = false;
            }
        }

        static float LeastGrade(RoadLine line, float[] profile, bool[] pinned)
        {
            int count = profile.Length;
            float least = 0f;
            int last = -1;
            for (int k = 0; k < count; k++)
            {
                if (!pinned[k]) continue;
                if (last >= 0) least = Mathf.Max(least, Mathf.Abs(profile[k] - profile[last]) / Mathf.Max(0.05f, line.along[k] - line.along[last]));
                last = k;
            }
            return least;
        }

        static void Smooth(float[] profile, bool[] pinned, int radius, int passes)
        {
            int count = profile.Length;
            var scratch = new float[count];
            for (int pass = 0; pass < passes; pass++)
            {
                for (int k = 0; k < count; k++)
                {
                    float value = 0f;
                    float mass = 0f;
                    for (int o = -radius; o <= radius; o++)
                    {
                        float w = radius + 1f - Mathf.Abs(o);
                        value += profile[Mathf.Clamp(k + o, 0, count - 1)] * w;
                        mass += w;
                    }
                    scratch[k] = value / mass;
                }
                for (int k = 0; k < count; k++)
                {
                    if (!pinned[k]) profile[k] = scratch[k];
                }
            }
        }

        static void Clamp(RoadLine line, float[] profile, bool[] pinned, float grade)
        {
            int count = profile.Length;
            for (int k = 1; k < count; k++)
            {
                float room = grade * (line.along[k] - line.along[k - 1]);
                if (!pinned[k]) profile[k] = Mathf.Clamp(profile[k], profile[k - 1] - room, profile[k - 1] + room);
            }
            for (int k = count - 2; k >= 0; k--)
            {
                float room = grade * (line.along[k + 1] - line.along[k]);
                if (!pinned[k]) profile[k] = Mathf.Clamp(profile[k], profile[k + 1] - room, profile[k + 1] + room);
            }
        }

        public float[] Stamp(float[] heights, int verts, float step, float origin)
        {
            weight = new float[heights.Length];
            sum = new float[heights.Length];
            total = new float[heights.Length];
            near = new float[heights.Length];
            level = new float[heights.Length];
            reachOf = new float[heights.Length];
            sunk = new float[heights.Length];
            for (int i = 0; i < near.Length; i++) near[i] = float.MaxValue;
            for (int i = 0; i < network.lines.Count; i++) StampLine(network.lines[i], verts, step, origin);
            for (int i = 0; i < network.caps.Count; i++) StampCap(network.caps[i], verts, step, origin);
            for (int i = 0; i < heights.Length; i++)
            {
                if (total[i] > 0f) heights[i] = Mathf.Lerp(heights[i], sum[i] / total[i], weight[i]);
            }
            var surface = (float[])heights.Clone();
            for (int i = 0; i < heights.Length; i++) heights[i] -= sunk[i];
            return surface;
        }

        bool Strays(RoadLine line, int site, float x, float z)
        {
            if (!network.pieced || network.biome != Biome.Tundra) return false;
            line.Nearest(new Vector2(x, z), out float at, 60f);
            return (site != line.startSite || at > line.startFlat + gateRoom) && (site != line.endSite || line.length - at > line.endFlat + gateRoom);
        }

        void StampLine(RoadLine line, int verts, float step, float origin)
        {
            touched.Clear();
            bool highway = line.kind != RoadClass.Track;
            for (int k = 0; k + 1 < line.points.Length; k++)
            {
                Vector2 a = line.points[k];
                Vector2 b = line.points[k + 1];
                float cut = Mathf.Max(line.cuts[k], line.cuts[k + 1]);
                float blend = line.site >= 0 ? 4f : highway ? Mathf.Clamp(5.5f + cut * 2.4f, 5.5f, widestBlend) : Mathf.Clamp(3.5f + cut * 2f, 3.5f, 9f);
                float flat = Mathf.Max(line.WidthAt(line.along[k]), line.WidthAt(line.along[k + 1])) * 0.5f + Shoulder(line.kind);
                float reach = flat + blend;
                int minI = Mathf.Clamp(Mathf.CeilToInt((Mathf.Min(a.x, b.x) - reach - origin) / step), 0, verts - 1);
                int maxI = Mathf.Clamp(Mathf.FloorToInt((Mathf.Max(a.x, b.x) + reach - origin) / step), 0, verts - 1);
                int minJ = Mathf.Clamp(Mathf.CeilToInt((Mathf.Min(a.y, b.y) - reach - origin) / step), 0, verts - 1);
                int maxJ = Mathf.Clamp(Mathf.FloorToInt((Mathf.Max(a.y, b.y) + reach - origin) / step), 0, verts - 1);
                Vector2 segment = b - a;
                float squared = Mathf.Max(0.0001f, segment.sqrMagnitude);
                for (int j = minJ; j <= maxJ; j++)
                {
                    for (int i = minI; i <= maxI; i++)
                    {
                        var point = new Vector2(origin + i * step, origin + j * step);
                        float t = Mathf.Clamp01(Vector2.Dot(point - a, segment) / squared);
                        float distance = Vector2.Distance(point, a + segment * t);
                        int index = j * verts + i;
                        if (distance >= reach || distance >= near[index]) continue;
                        if (near[index] == float.MaxValue) touched.Add(index);
                        near[index] = distance;
                        level[index] = Mathf.Lerp(line.heights[k], line.heights[k + 1], t);
                        reachOf[index] = distance <= flat ? 1f : TerrainShape.SmoothStep01(1f - (distance - flat) / blend);
                    }
                }
            }
            for (int n = 0; n < touched.Count; n++)
            {
                int index = touched[n];
                float x = origin + index % verts * step;
                float z = origin + index / verts * step;
                Fold(index, near[index], level[index], reachOf[index] * Guard(line, x, z));
                line.Nearest(new Vector2(x, z), out float at, near[index] + 0.1f);
                float inner = line.WidthAt(at) * 0.5f - 0.35f;
                if (near[index] < inner && at > 1.5f && line.length - at > 1.5f) sunk[index] = Mathf.Max(sunk[index], (highway ? 0.12f : 0.08f) * Mathf.Clamp01((inner - near[index]) / 0.6f));
                near[index] = float.MaxValue;
            }
        }

        void StampCap(RoadCap cap, int verts, float step, float origin)
        {
            if (cap.radius <= 0f) return;
            float flat = cap.radius + 1.6f;
            const float blend = 5f;
            float reach = flat + blend;
            int minI = Mathf.Clamp(Mathf.CeilToInt((cap.point.x - reach - origin) / step), 0, verts - 1);
            int maxI = Mathf.Clamp(Mathf.FloorToInt((cap.point.x + reach - origin) / step), 0, verts - 1);
            int minJ = Mathf.Clamp(Mathf.CeilToInt((cap.point.y - reach - origin) / step), 0, verts - 1);
            int maxJ = Mathf.Clamp(Mathf.FloorToInt((cap.point.y + reach - origin) / step), 0, verts - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    float distance = Vector2.Distance(new Vector2(origin + i * step, origin + j * step), cap.point);
                    if (distance >= reach) continue;
                    Fold(j * verts + i, Mathf.Max(0f, distance - cap.radius), cap.level, distance <= flat ? 1f : TerrainShape.SmoothStep01(1f - (distance - flat) / blend));
                }
            }
        }

        void Fold(int index, float distance, float height, float w)
        {
            if (w <= 0f) return;
            float share = w / ((0.6f + distance) * (0.6f + distance));
            sum[index] += height * share;
            total[index] += share;
            weight[index] = Mathf.Max(weight[index], w);
        }

        float Guard(RoadLine line, float x, float z)
        {
            float result = 1f;
            for (int i = 0; i < guards.Count; i++)
            {
                RoadGuard guard = guards[i];
                bool own = guard.site == line.startSite || guard.site == line.endSite;
                if (guard.site == line.site || own && !network.pieced) continue;
                float dx = guard.center.x - x;
                float dz = guard.center.y - z;
                float outer = guard.radius + 3.5f;
                float distance = dx * dx + dz * dz;
                if (distance >= outer * outer || own && !Strays(line, guard.site, x, z)) continue;
                result = Mathf.Min(result, TerrainShape.SmoothStep01((Mathf.Sqrt(distance) - guard.radius) / 3.5f));
            }
            return result;
        }
    }
}
