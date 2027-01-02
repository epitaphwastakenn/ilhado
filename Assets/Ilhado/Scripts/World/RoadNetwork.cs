using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum RoadClass : byte
    {
        Highway,
        Street,
        Track
    }

    public enum RoadTip : byte
    {
        Open,
        Slab,
        Flush,
        Joint,
        Yard,
        Pumps,
        Compound,
        Turn
    }

    public sealed class RoadLine
    {
        public int index;
        public RoadClass kind;
        public float width;
        public float startWidth;
        public float endWidth;
        public RoadTip startTip;
        public RoadTip endTip;
        public int startSite = -1;
        public int endSite = -1;
        public int site = -1;
        public bool closed;
        public float level;
        public float startLevel;
        public float endLevel;
        public float startFlat;
        public float endFlat;
        public Vector2[] points;
        public float[] along;
        public float[] heights;
        public float[] cuts;
        public float length;
        public readonly List<int> joints = new List<int>();

        public const float taper = 14f;
        public float narrow = taper;

        public bool Paved(Biome biome) => kind != RoadClass.Track && !biome.Earthen();

        public float WidthAt(float s)
        {
            float result = width;
            if (startWidth > 0f && s < narrow) result = Mathf.Lerp(startWidth, result, TerrainShape.SmoothStep01(s / narrow));
            if (endWidth > 0f && length - s < narrow) result = Mathf.Lerp(endWidth, result, TerrainShape.SmoothStep01((length - s) / narrow));
            return result;
        }

        public int Segment(float s)
        {
            int low = 0;
            int high = points.Length - 2;
            while (low < high)
            {
                int middle = (low + high + 1) / 2;
                if (along[middle] <= s) low = middle;
                else high = middle - 1;
            }
            return low;
        }

        public Vector2 PointAt(float s, out Vector2 tangent)
        {
            int k = Segment(s);
            float span = Mathf.Max(0.0001f, along[k + 1] - along[k]);
            tangent = Direction(s);
            return Vector2.LerpUnclamped(points[k], points[k + 1], (s - along[k]) / span);
        }

        public Vector2 Direction(float s)
        {
            int k = Segment(s);
            float span = Mathf.Max(0.0001f, along[k + 1] - along[k]);
            float t = Mathf.Clamp01((s - along[k]) / span);
            Vector2 here = (points[k + 1] - points[k]).normalized;
            Vector2 other = t < 0.5f ? k > 0 ? (points[k] - points[k - 1]).normalized : closed ? (points[points.Length - 1] - points[points.Length - 2]).normalized : here : k + 2 < points.Length ? (points[k + 2] - points[k + 1]).normalized : closed ? (points[1] - points[0]).normalized : here;
            return Vector2.Lerp(here, other, Mathf.Abs(t - 0.5f)).normalized;
        }

        public float HeightAt(float s)
        {
            if (heights == null) return level;
            int k = Segment(s);
            float span = Mathf.Max(0.0001f, along[k + 1] - along[k]);
            return Mathf.Lerp(heights[k], heights[k + 1], Mathf.Clamp01((s - along[k]) / span));
        }

        public void Measure()
        {
            along = new float[points.Length];
            for (int i = 1; i < points.Length; i++) along[i] = along[i - 1] + Vector2.Distance(points[i - 1], points[i]);
            length = along[points.Length - 1];
        }

        public float Nearest(Vector2 point, out float s, float within = float.MaxValue)
        {
            float best = within < 1000f ? within * within : float.MaxValue;
            s = 0f;
            for (int i = 0; i + 1 < points.Length; i++)
            {
                Vector2 segment = points[i + 1] - points[i];
                float t = Mathf.Clamp01(Vector2.Dot(point - points[i], segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
                float distance = (points[i] + segment * t - point).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                s = Mathf.Lerp(along[i], along[i + 1], t);
            }
            return Mathf.Sqrt(best);
        }
    }

    public struct RoadJoint
    {
        public int main;
        public float along;
        public int side;
        public int arm;
        public bool atStart;
        public Vector2 point;
    }

    public struct RoadCap
    {
        public int site;
        public Vector2 point;
        public Vector2 outward;
        public float half;
        public float walk;
        public float radius;
        public bool paved;
        public float level;
    }

    public sealed class RoadNetwork
    {
        const float cellSize = 16f;

        public readonly List<RoadLine> lines = new List<RoadLine>();
        public readonly List<RoadJoint> joints = new List<RoadJoint>();
        public readonly List<RoadCap> caps = new List<RoadCap>();
        readonly Dictionary<long, List<Vector2Int>> cells = new Dictionary<long, List<Vector2Int>>();

        public Biome biome { get; private set; }
        public bool pieced;
        public float totalLength { get; private set; }

        public void Clear(Biome world)
        {
            biome = world;
            lines.Clear();
            joints.Clear();
            caps.Clear();
            cells.Clear();
            totalLength = 0f;
        }

        public RoadLine Add(RoadLine line)
        {
            line.index = lines.Count;
            if (line.along == null || line.along.Length != line.points.Length) line.Measure();
            lines.Add(line);
            return line;
        }

        public void Join(RoadJoint joint)
        {
            lines[joint.main].joints.Add(joints.Count);
            joints.Add(joint);
        }

        static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

        public void Index()
        {
            cells.Clear();
            totalLength = 0f;
            for (int i = 0; i < lines.Count; i++)
            {
                RoadLine line = lines[i];
                if (line.site < 0) totalLength += line.length;
                float reach = line.width * 0.5f + 6f;
                for (int k = 0; k + 1 < line.points.Length; k++)
                {
                    Vector2 a = line.points[k];
                    Vector2 b = line.points[k + 1];
                    int x0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - reach) / cellSize);
                    int x1 = Mathf.FloorToInt((Mathf.Max(a.x, b.x) + reach) / cellSize);
                    int z0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - reach) / cellSize);
                    int z1 = Mathf.FloorToInt((Mathf.Max(a.y, b.y) + reach) / cellSize);
                    for (int z = z0; z <= z1; z++)
                    {
                        for (int x = x0; x <= x1; x++)
                        {
                            long key = Key(x, z);
                            if (!cells.TryGetValue(key, out List<Vector2Int> list)) cells.Add(key, list = new List<Vector2Int>(6));
                            list.Add(new Vector2Int(i, k));
                        }
                    }
                }
            }
        }

        public float[] Reach(int joint, int way, int siteCount)
        {
            int count = siteCount + joints.Count;
            var distance = new float[count];
            var done = new bool[count];
            for (int i = 0; i < count; i++) distance[i] = float.MaxValue;
            RoadJoint origin = joints[joint];
            done[siteCount + joint] = true;
            if (way < 2) Walk(lines[origin.main], origin.along, 0f, way == 0 ? 1 : -1, distance, siteCount);
            else Walk(lines[origin.arm], origin.atStart ? 0f : lines[origin.arm].length, 0f, origin.atStart ? 1 : -1, distance, siteCount);
            for (int step = 0; step < count; step++)
            {
                int best = -1;
                for (int i = 0; i < count; i++)
                {
                    if (!done[i] && distance[i] < float.MaxValue && (best < 0 || distance[i] < distance[best])) best = i;
                }
                if (best < 0) break;
                done[best] = true;
                for (int l = 0; l < lines.Count; l++)
                {
                    RoadLine line = lines[l];
                    if (line.site >= 0) continue;
                    if (line.startSite == best) Walk(line, 0f, distance[best], 1, distance, siteCount);
                    if (line.endSite == best) Walk(line, line.length, distance[best], -1, distance, siteCount);
                    if (best < siteCount) continue;
                    RoadJoint here = joints[best - siteCount];
                    if (here.main == l)
                    {
                        Walk(line, here.along, distance[best], 1, distance, siteCount);
                        Walk(line, here.along, distance[best], -1, distance, siteCount);
                    }
                    if (here.arm == l) Walk(line, here.atStart ? 0f : line.length, distance[best], here.atStart ? 1 : -1, distance, siteCount);
                }
            }
            return distance;
        }

        void Walk(RoadLine line, float s, float travelled, int direction, float[] distance, int siteCount)
        {
            int node = -1;
            float gap = float.MaxValue;
            for (int j = 0; j < line.joints.Count; j++)
            {
                float ahead = (joints[line.joints[j]].along - s) * direction;
                if (ahead <= 0.01f || ahead >= gap) continue;
                gap = ahead;
                node = siteCount + line.joints[j];
            }
            if (node < 0)
            {
                gap = direction > 0 ? line.length - s : s;
                node = direction > 0 ? line.endSite : line.startSite;
                for (int j = 0; j < joints.Count && node < 0; j++)
                {
                    if (joints[j].arm == line.index && joints[j].atStart == direction < 0) node = siteCount + j;
                }
            }
            if (node >= 0) distance[node] = Mathf.Min(distance[node], travelled + gap);
        }

        public float Edge(float x, float z) => Edge(x, z, out _, out _);

        public float Edge(float x, float z, out RoadLine line, out float s)
        {
            line = null;
            s = 0f;
            float best = float.MaxValue;
            if (cells.TryGetValue(Key(Mathf.FloorToInt(x / cellSize), Mathf.FloorToInt(z / cellSize)), out List<Vector2Int> list))
            {
                var point = new Vector2(x, z);
                for (int i = 0; i < list.Count; i++)
                {
                    RoadLine road = lines[list[i].x];
                    int k = list[i].y;
                    Vector2 a = road.points[k];
                    Vector2 segment = road.points[k + 1] - a;
                    float t = Mathf.Clamp01(Vector2.Dot(point - a, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
                    float at = Mathf.Lerp(road.along[k], road.along[k + 1], t);
                    float distance = Vector2.Distance(point, a + segment * t) - road.WidthAt(at) * 0.5f;
                    if (distance >= best) continue;
                    best = distance;
                    line = road;
                    s = at;
                }
            }
            for (int i = 0; i < caps.Count; i++)
            {
                if (caps[i].radius <= 0f) continue;
                float dx = caps[i].point.x - x;
                float dz = caps[i].point.y - z;
                float limit = caps[i].radius + 8f;
                if (dx * dx + dz * dz > limit * limit) continue;
                best = Mathf.Min(best, Mathf.Sqrt(dx * dx + dz * dz) - caps[i].radius);
            }
            return best;
        }

        public bool InMouth(float x, float z)
        {
            var point = new Vector2(x, z);
            for (int j = 0; j < joints.Count; j++)
            {
                if ((joints[j].point - point).sqrMagnitude > 484f) continue;
                RoadLine main = lines[joints[j].main];
                RoadLine arm = lines[joints[j].arm];
                float bend = main.kind == RoadClass.Highway && arm.kind == RoadClass.Highway ? 7.6f : 4.4f;
                float past = bend - (main.Nearest(point, out float s) - main.WidthAt(s) * 0.5f);
                float beside = bend - (arm.Nearest(point, out float t) - arm.WidthAt(t) * 0.5f);
                if (past > 0f && beside > 0f && past * past + beside * beside > bend * bend * 0.92f) return true;
            }
            return false;
        }

        public bool Near(float x, float z, float margin) => cells.Count > 0 && Edge(x, z) < margin;

        public bool Paved(float x, float z) => !biome.Earthen() && cells.Count > 0 && Edge(x, z, out RoadLine line, out _) < 0f && (line == null || line.kind != RoadClass.Track);

        public bool Spot(int line, float s, float across, out Vector3 position, out float yaw)
        {
            RoadLine road = lines[line];
            Vector2 center = road.PointAt(Mathf.Clamp(s, 0f, road.length), out Vector2 tangent);
            var normal = new Vector2(tangent.y, -tangent.x);
            position = new Vector3(center.x + normal.x * across, road.HeightAt(s), center.y + normal.y * across);
            yaw = Mathf.Atan2(tangent.x, tangent.y) * Mathf.Rad2Deg;
            return true;
        }
    }
}
