using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public sealed class CavernPockets
    {
        public const int side = 1200;
        const int cells = side * side;
        const float headroom = 1.72f;
        const float squeeze = 1.6f;
        public const float origin = -side * 0.5f;
        const float reach = 590f;
        const float stepRise = 0.48f;
        const float leapRise = 1.2f;
        const float walkSlope = 1.04f;
        const float flatUp = 0.69f;
        const float floatDepth = 1.45f;
        const int bands = 24;

        public struct Sink
        {
            public int foot;
            public int exit;
            public float rise;
            public int first;
            public int count;
        }

        static readonly int[] aroundX = { 1, -1, 0, 0, 1, 1, -1, -1 };
        static readonly int[] aroundZ = { 0, 0, 1, -1, 1, -1, 1, -1 };
        const float diagonal = 1.4142f;

        public readonly float[] top = new float[cells * 2];
        readonly float[] roof = new float[cells];
        readonly float[] under = new float[cells];
        readonly float[] stone = new float[side * side];
        readonly bool[] stoneFlat = new bool[side * side];
        readonly bool[] flat = new bool[cells * 2];
        readonly bool[] home = new bool[cells * 2];
        readonly int[] queue = new int[cells * 2];
        readonly int[] group = new int[cells * 2];
        readonly Func<float, float, float> ground;
        readonly Func<float, float, bool> outside;
        readonly bool[] ignored = new bool[side * side];
        readonly float sea;
        readonly Dictionary<int, int> searched = new Dictionary<int, int>();
        const int searchMost = 5000;
        const int searchRings = 34;
        const int searchSlack = 5;
        public readonly List<Sink> sinks = new List<Sink>();
        public readonly List<int> members = new List<int>();

        public CavernPockets(Func<float, float, float> ground, Func<float, float, bool> outside, float sea)
        {
            this.ground = ground;
            this.outside = outside;
            this.sea = sea;
            Parallel.For(0, side, j =>
            {
                for (int i = 0; i < side; i++)
                {
                    stone[j * side + i] = float.MinValue;
                    under[j * side + i] = float.MaxValue;
                    ignored[j * side + i] = outside != null && outside(origin + i, origin + j);
                }
            });
        }

        public static Vector2 Spot(int cell) => new Vector2(origin + cell % side, origin + cell % cells / side);

        public static int CellAt(float x, float z) => Mathf.Clamp(Mathf.RoundToInt(z - origin), 1, side - 2) * side + Mathf.Clamp(Mathf.RoundToInt(x - origin), 1, side - 2);

        public void Cover(StoneKit[] kits, int[] from, int[] to)
        {
            Parallel.For(0, bands, band =>
            {
                int low = band * side / bands;
                int high = (band + 1) * side / bands - 1;
                for (int k = 0; k < kits.Length; k++)
                {
                    if (kits[k] == null) continue;
                    Cover(kits[k], from != null ? from[k] : 0, to != null ? to[k] : kits[k].hullIndices.Count, low, high);
                    Sole(kits[k], 0, low, high);
                }
            });
        }

        void Sole(StoneKit kit, int from, int low, int high)
        {
            for (int s = from; s < kit.soles.Count; s++)
            {
                Vector4 sole = kit.soles[s];
                int fromJ = Mathf.Max(low, Mathf.CeilToInt(sole.z - sole.w - origin));
                int toJ = Mathf.Min(high, Mathf.FloorToInt(sole.z + sole.w - origin));
                for (int j = fromJ; j <= toJ; j++)
                {
                    float dz = origin + j - sole.z;
                    float half = Mathf.Sqrt(Mathf.Max(0f, sole.w * sole.w - dz * dz));
                    int fromI = Mathf.Max(0, Mathf.CeilToInt(sole.x - half - origin));
                    int toI = Mathf.Min(side - 1, Mathf.FloorToInt(sole.x + half - origin));
                    for (int i = fromI; i <= toI; i++) under[j * side + i] = Mathf.Min(under[j * side + i], sole.y);
                }
            }
        }

        void Cover(StoneKit kit, int from, int to, int low, int high)
        {
            for (int t = from; t < to; t += 3)
            {
                Vector3 a = kit.hullPoints[kit.hullIndices[t]];
                Vector3 b = kit.hullPoints[kit.hullIndices[t + 1]];
                Vector3 c = kit.hullPoints[kit.hullIndices[t + 2]];
                int fromJ = Mathf.Max(low, Mathf.CeilToInt(Mathf.Min(a.z, Mathf.Min(b.z, c.z)) - origin));
                int toJ = Mathf.Min(high, Mathf.FloorToInt(Mathf.Max(a.z, Mathf.Max(b.z, c.z)) - origin));
                if (fromJ > toJ) continue;
                float area = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
                if (Mathf.Abs(area) < 0.0001f) continue;
                int fromI = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - origin));
                int toI = Mathf.Min(side - 1, Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - origin));
                Vector3 normal = Vector3.Cross(b - a, c - a);
                bool level = Mathf.Abs(normal.y) > flatUp * normal.magnitude;
                for (int j = fromJ; j <= toJ; j++)
                {
                    float z = origin + j;
                    for (int i = fromI; i <= toI; i++)
                    {
                        float x = origin + i;
                        float u = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / area;
                        float v = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / area;
                        float w = 1f - u - v;
                        if (u < -0.001f || v < -0.001f || w < -0.001f) continue;
                        float y = u * a.y + v * b.y + w * c.y;
                        int cell = j * side + i;
                        if (y < under[cell]) under[cell] = y;
                        if (y <= stone[cell]) continue;
                        stone[cell] = y;
                        stoneFlat[cell] = level;
                    }
                }
            }
        }

        public void Settle()
        {
            Parallel.For(0, side, j =>
            {
                float z = origin + j;
                for (int i = 0; i < side; i++)
                {
                    float x = origin + i;
                    int cell = j * side + i;
                    if (x * x + z * z > reach * reach)
                    {
                        top[cell] = float.MaxValue;
                        top[cell + cells] = float.MaxValue;
                        continue;
                    }
                    float here = ground(x, z);
                    float floor = here;
                    top[cell + cells] = float.MaxValue;
                    if (stone[cell] > here)
                    {
                        here = stone[cell];
                        flat[cell] = stoneFlat[cell];
                    }
                    else
                    {
                        flat[cell] = Gentle(x, z);
                    }
                    if (here < sea - floatDepth)
                    {
                        here = sea - floatDepth;
                        flat[cell] = false;
                    }
                    top[cell] = here;
                    if (stone[cell] <= floor || under[cell] == float.MaxValue || under[cell] - floor < headroom) continue;
                    roof[cell] = under[cell];
                    top[cell + cells] = Mathf.Max(floor, sea - floatDepth);
                    flat[cell + cells] = floor > sea - floatDepth && Gentle(x, z);
                }
            });
        }

        bool Gentle(float x, float z)
        {
            float east = ground(x + 0.3f, z) - ground(x - 0.3f, z);
            float north = ground(x, z + 0.3f) - ground(x, z - 0.3f);
            return east * east + north * north < walkSlope * walkSlope * 0.36f;
        }

        bool Fits(int a, int b)
        {
            float level = Mathf.Max(top[a], top[b]) + squeeze;
            return (a < cells || level <= roof[a - cells]) && (b < cells || level <= roof[b - cells]);
        }

        bool Climbs(int from, int to, bool aslant)
        {
            float rise = top[to] - top[from];
            if (rise <= 0f) return true;
            if (rise <= stepRise) return flat[to] || rise < 0.3f;
            return flat[to] && flat[from] && rise <= (aslant ? walkSlope * diagonal : leapRise);
        }

        public void Find(int gate)
        {
            Array.Clear(home, 0, home.Length);
            int tail = 0;
            home[gate] = true;
            queue[tail++] = gate;
            for (int head = 0; head < tail; head++)
            {
                int cell = queue[head];
                int i = cell % side;
                int j = cell % cells / side;
                for (int n = 0; n < 16; n++)
                {
                    int k = n >> 1;
                    int ni = i + aroundX[k];
                    int nj = j + aroundZ[k];
                    if (ni < 0 || nj < 0 || ni >= side || nj >= side) continue;
                    int next = nj * side + ni + (n & 1) * cells;
                    if (home[next] || top[next] == float.MaxValue || !Fits(next, cell) || !Climbs(next, cell, k > 3)) continue;
                    home[next] = true;
                    queue[tail++] = next;
                }
            }
            Gather();
        }

        void Search(int from, ref int foot, ref int exit)
        {
            searched.Clear();
            for (int n = from; n < members.Count; n++) searched[members[n]] = 0;
            int start = members.Count;
            int found = -1;
            int ring = int.MaxValue;
            float least = float.MaxValue;
            for (int head = from; head < members.Count && members.Count - from < searchMost; head++)
            {
                int cell = members[head];
                int depth = searched[cell];
                if (depth > ring || depth > searchRings) break;
                int i = cell % side;
                int j = cell % cells / side;
                for (int k = 0; k < 8; k++)
                {
                    int ni = i + aroundX[k];
                    int nj = j + aroundZ[k];
                    if (ni < 0 || nj < 0 || ni >= side || nj >= side) continue;
                    int next = nj * side + ni;
                    if (top[next] == float.MaxValue || searched.ContainsKey(next)) continue;
                    searched[next] = depth + 1;
                    if (!home[next])
                    {
                        members.Add(next);
                        continue;
                    }
                    if (!flat[next]) continue;
                    if (ring == int.MaxValue) ring = depth + searchSlack;
                    if (top[next] >= least) continue;
                    least = top[next];
                    found = next;
                }
            }
            if (found < 0) return;
            exit = found;
            foot = members[from];
            float near = float.MaxValue;
            for (int n = from; n < start; n++)
            {
                float gap = (Spot(members[n]) - Spot(found)).sqrMagnitude;
                if (gap >= near) continue;
                near = gap;
                foot = members[n];
            }
        }

        void Gather()
        {
            sinks.Clear();
            members.Clear();
            Array.Clear(group, 0, group.Length);
            int mark = 0;
            for (int start = 0; start < group.Length; start++)
            {
                if (group[start] != 0 || home[start] || top[start] == float.MaxValue) continue;
                mark++;
                group[start] = mark;
                int tail = 0;
                queue[tail++] = start;
                bool drains = false;
                bool skipped = false;
                int foot = -1;
                int exit = -1;
                float least = float.MaxValue;
                for (int head = 0; head < tail; head++)
                {
                    int cell = queue[head];
                    skipped |= ignored[cell % cells];
                    int i = cell % side;
                    int j = cell % cells / side;
                    for (int n = 0; n < 16; n++)
                    {
                        int k = n >> 1;
                        int ni = i + aroundX[k];
                        int nj = j + aroundZ[k];
                        if (ni < 0 || nj < 0 || ni >= side || nj >= side) continue;
                        int next = nj * side + ni + (n & 1) * cells;
                        if (top[next] == float.MaxValue || !Fits(cell, next)) continue;
                        if (home[next])
                        {
                            float cost = top[next] - top[cell] + (flat[next] ? 0f : 2f);
                            if (cost >= least) continue;
                            least = cost;
                            foot = cell;
                            exit = next;
                            continue;
                        }
                        if (group[next] == mark || !Climbs(cell, next, k > 3)) continue;
                        if (!Climbs(next, cell, k > 3))
                        {
                            drains = true;
                            continue;
                        }
                        if (group[next] != 0) continue;
                        group[next] = mark;
                        queue[tail++] = next;
                    }
                }
                if (drains || skipped || top[start] < sea - floatDepth + 0.05f) continue;
                int from = members.Count;
                for (int n = 0; n < tail; n++) members.Add(queue[n]);
                if (foot < 0 || !flat[exit]) Search(from, ref foot, ref exit);
                if (foot < 0 || top[exit] <= top[foot])
                {
                    members.RemoveRange(from, members.Count - from);
                    continue;
                }
                sinks.Add(new Sink { foot = foot, exit = exit, rise = top[exit] - top[foot], first = from, count = members.Count - from });
            }
        }
    }
}
