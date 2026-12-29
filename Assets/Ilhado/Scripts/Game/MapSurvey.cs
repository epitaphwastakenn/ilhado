using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Ilhado
{
    public sealed class MapSurvey
    {
        public const float reach = 644f;
        public const float cell = 0.5f;
        public const int side = 2592;
        const float origin = -side * cell * 0.5f;
        const int tile = 16;
        const int tiles = side / tile;
        const int hitsPerRay = 14;
        const int batch = 60000;
        const float body = 0.345f;
        const float castBody = 0.34f;
        const float diveTall = 0.95f;
        const float tall = 1.8f;
        const float skin = 0.06f;
        const float jumpRise = 1.72f;
        const float easyRise = 1.4f;
        const float scrambleSlope = 3.9f;
        const float overRail = 1.2f;
        const float stepRise = 0.45f;
        const float floatDepth = 1.45f;
        const float standDepth = 1.04f;
        const float swimStep = 0.47f;
        const float skyStart = 262f;
        const float walkUp = 0.6428f;
        const float leastUp = 0.2f;

        public const byte steep = 1;
        public const byte swim = 2;
        public const byte sunk = 4;
        public const byte shifted = 8;

        const byte walkUpEdge = 1;
        const byte jumpUpEdge = 2;
        const byte downEdge = 4;
        const byte scrambleEdge = 8;
        const byte anyUp = walkUpEdge | jumpUpEdge | scrambleEdge;

        public enum Effort
        {
            Walk,
            Jump,
            Scramble
        }

        public sealed class Pocket
        {
            public int nodes;
            public float area;
            public Vector3 center;
            public Vector3 deepest;
            public Vector3 exit;
            public Vector3 entryFrom;
            public Vector3 entryTo;
            public float depth;
            public float fall;
            public bool inPlace;
            public string near;
            public string around;
            public readonly List<int> members = new List<int>();
        }

        readonly TerrainGenerator terrain;
        readonly bool[] fine = new bool[tiles * tiles];
        readonly int[] first = new int[side * side];
        readonly byte[] amount = new byte[side * side];
        readonly List<Vector3> places = new List<Vector3>(2600000);
        readonly List<byte> marks = new List<byte>(2600000);
        readonly List<Vector3> normals = new List<Vector3>(2600000);
        readonly List<int> low = new List<int>(9000000);
        readonly List<int> high = new List<int>(9000000);
        readonly List<byte> kinds = new List<byte>(9000000);
        int[] outStart;
        int[] outList;
        byte[] outKind;
        int[] inStart;
        int[] inList;
        byte[] inKind;

        public bool[] forward;
        public bool[] back;
        public bool[] easy;
        public bool[] onFoot;

        public int nodeCount => places.Count;
        public int pairCount => low.Count;
        public Vector3 Place(int node) => places[node];
        public bool Is(int node, byte mark) => (marks[node] & mark) != 0;

        public MapSurvey(TerrainGenerator terrain) => this.terrain = terrain;

        public void MarkFine(Vector2 center, float radius)
        {
            for (int j = 0; j < tiles; j++)
            {
                for (int i = 0; i < tiles; i++)
                {
                    float x = origin + (i + 0.5f) * tile * cell - center.x;
                    float z = origin + (j + 0.5f) * tile * cell - center.y;
                    if (Mathf.Abs(x) < radius + tile * cell * 0.5f && Mathf.Abs(z) < radius + tile * cell * 0.5f) fine[j * tiles + i] = true;
                }
            }
        }

        bool Fine(int i, int j) => fine[j / tile * tiles + i / tile];

        static QueryParameters Query(bool many) => new QueryParameters(Layers.groundMask, many, QueryTriggerInteraction.Ignore, false);

        public void Scan()
        {
            for (int i = 0; i < first.Length; i++) first[i] = -1;
            var columns = new List<int>(batch);
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    float x = origin + i * cell;
                    float z = origin + j * cell;
                    if (x * x + z * z > reach * reach) continue;
                    if (!Fine(i, j) && ((i | j) & 1) != 0) continue;
                    columns.Add(j * side + i);
                    if (columns.Count < batch) continue;
                    Drill(columns);
                    columns.Clear();
                }
            }
            if (columns.Count > 0) Drill(columns);
        }

        struct Floor
        {
            public Vector3 point;
            public Vector3 normal;
            public int column;
            public byte mark;
        }

        static float Seat(Vector3 normal) => body / Mathf.Max(0.3f, normal.y) - body;

        static readonly Vector2[] nudges = { new Vector2(0.2f, 0f), new Vector2(-0.2f, 0f), new Vector2(0f, 0.2f), new Vector2(0f, -0.2f), new Vector2(0.17f, 0.17f), new Vector2(-0.17f, 0.17f), new Vector2(0.17f, -0.17f), new Vector2(-0.17f, -0.17f) };

        void Drill(List<int> columns)
        {
            var rays = new NativeArray<RaycastCommand>(columns.Count, Allocator.TempJob);
            var hits = new NativeArray<RaycastHit>(columns.Count * hitsPerRay, Allocator.TempJob);
            for (int k = 0; k < columns.Count; k++) rays[k] = new RaycastCommand(new Vector3(origin + columns[k] % side * cell, skyStart, origin + columns[k] / side * cell), Vector3.down, Query(true), skyStart + 40f);
            RaycastCommand.ScheduleBatch(rays, hits, 256, hitsPerRay).Complete();
            var floors = new List<Floor>(columns.Count * 2);
            var stack = new List<RaycastHit>(hitsPerRay);
            for (int k = 0; k < columns.Count; k++)
            {
                stack.Clear();
                for (int h = 0; h < hitsPerRay; h++)
                {
                    RaycastHit hit = hits[k * hitsPerRay + h];
                    if (hit.colliderEntityId == default) break;
                    if (hit.normal.y < leastUp) continue;
                    stack.Add(hit);
                }
                stack.Sort((a, b) => b.point.y.CompareTo(a.point.y));
                float x = origin + columns[k] % side * cell;
                float z = origin + columns[k] / side * cell;
                float water = terrain.WaterLevelAt(x, z);
                bool wet = false;
                float last = float.MaxValue;
                for (int h = 0; h < stack.Count; h++)
                {
                    RaycastHit hit = stack[h];
                    if (last - hit.point.y < 0.1f) continue;
                    last = hit.point.y;
                    byte mark = hit.normal.y < walkUp ? steep : (byte)0;
                    if (hit.point.y < water - standDepth)
                    {
                        if (!wet)
                        {
                            wet = true;
                            floors.Add(new Floor { point = new Vector3(x, Mathf.Max(water - floatDepth, hit.point.y), z), normal = Vector3.up, column = columns[k], mark = swim });
                        }
                        if (hit.point.y > water - floatDepth - 0.1f) continue;
                        mark |= sunk;
                    }
                    floors.Add(new Floor { point = hit.point, normal = hit.normal, column = columns[k], mark = mark });
                }
            }
            rays.Dispose();
            hits.Dispose();
            var kept = new List<Floor>(floors.Count);
            bool[] free = Clear(floors);
            var tight = new List<Floor>();
            for (int i = 0; i < floors.Count; i++)
            {
                if (free[i]) kept.Add(floors[i]);
                else if (Fine(floors[i].column % side, floors[i].column / side) && (floors[i].mark & (sunk | steep)) == 0) tight.Add(floors[i]);
            }
            if (tight.Count > 0) kept.AddRange(Nudge(tight));
            kept.Sort((a, b) => a.column != b.column ? a.column.CompareTo(b.column) : b.point.y.CompareTo(a.point.y));
            for (int i = 0; i < kept.Count; i++)
            {
                int column = kept[i].column;
                if (first[column] < 0) first[column] = places.Count;
                amount[column]++;
                places.Add(kept[i].point);
                normals.Add(kept[i].normal);
                marks.Add(kept[i].mark);
            }
        }

        bool[] Clear(List<Floor> floors)
        {
            var asks = new NativeArray<OverlapCapsuleCommand>(floors.Count, Allocator.TempJob);
            var found = new NativeArray<ColliderHit>(floors.Count, Allocator.TempJob);
            for (int i = 0; i < floors.Count; i++)
            {
                Vector3 foot = floors[i].point + Vector3.up * (Seat(floors[i].normal) + skin);
                asks[i] = new OverlapCapsuleCommand(foot + Vector3.up * body, foot + Vector3.up * (tall - body), body, Query(false));
            }
            OverlapCapsuleCommand.ScheduleBatch(asks, found, 128, 1).Complete();
            var free = new bool[floors.Count];
            for (int i = 0; i < free.Length; i++) free[i] = found[i].entityId == default;
            asks.Dispose();
            found.Dispose();
            return free;
        }

        List<Floor> Nudge(List<Floor> tight)
        {
            var moved = new List<Floor>(tight.Count * nudges.Length);
            var source = new List<int>(tight.Count * nudges.Length);
            var rays = new NativeArray<RaycastCommand>(tight.Count * nudges.Length, Allocator.TempJob);
            var hits = new NativeArray<RaycastHit>(tight.Count * nudges.Length, Allocator.TempJob);
            for (int i = 0; i < rays.Length; i++)
            {
                Vector2 nudge = nudges[i % nudges.Length];
                Floor floor = tight[i / nudges.Length];
                bool afloat = (floor.mark & swim) != 0;
                rays[i] = new RaycastCommand(floor.point + new Vector3(nudge.x, afloat ? tall : 0.5f, nudge.y), Vector3.down, Query(false), afloat ? tall : 1f);
            }
            RaycastCommand.ScheduleBatch(rays, hits, 256, 1).Complete();
            for (int i = 0; i < hits.Length; i++)
            {
                Floor floor = tight[i / nudges.Length];
                if ((floor.mark & swim) != 0)
                {
                    if (hits[i].colliderEntityId != default) continue;
                    Vector2 nudge = nudges[i % nudges.Length];
                    moved.Add(new Floor { point = floor.point + new Vector3(nudge.x, 0f, nudge.y), normal = Vector3.up, column = floor.column, mark = (byte)(floor.mark | shifted) });
                    source.Add(i / nudges.Length);
                    continue;
                }
                if (hits[i].colliderEntityId == default || hits[i].normal.y < walkUp) continue;
                moved.Add(new Floor { point = hits[i].point, normal = hits[i].normal, column = floor.column, mark = (byte)(floor.mark | shifted) });
                source.Add(i / nudges.Length);
            }
            rays.Dispose();
            hits.Dispose();
            var kept = new List<Floor>();
            if (moved.Count == 0) return kept;
            bool[] free = Clear(moved);
            int done = -1;
            for (int i = 0; i < free.Length; i++)
            {
                if (!free[i] || source[i] == done) continue;
                done = source[i];
                kept.Add(moved[i]);
            }
            return kept;
        }

        static readonly int[] sideX = { 1, 0, 1, 1 };
        static readonly int[] sideZ = { 0, 1, 1, -1 };

        struct Link
        {
            public int low;
            public int high;
            public float lift;
            public byte kind;
        }

        public void Join()
        {
            var links = new List<Link>(batch);
            for (int column = 0; column < first.Length; column++)
            {
                if (first[column] < 0) continue;
                int i = column % side;
                int j = column / side;
                for (int k = 1; k < amount[column]; k++)
                {
                    int upper = first[column] + k - 1;
                    int under = first[column] + k;
                    if ((marks[under] & sunk) != 0 && (marks[upper] & (sunk | swim)) != 0) links.Add(new Link { low = under, high = upper, kind = walkUpEdge | downEdge });
                }
                bool here = Fine(i, j);
                bool even = ((i | j) & 1) == 0;
                for (int d = 0; d < 4; d++)
                {
                    int other = -1;
                    for (int stride = here ? 1 : 2; stride <= 2 && other < 0; stride++)
                    {
                        if (stride == 2 && !even) break;
                        int ni = i + sideX[d] * stride;
                        int nj = j + sideZ[d] * stride;
                        if (ni < 0 || nj < 0 || ni >= side || nj >= side) break;
                        if (first[nj * side + ni] >= 0) other = nj * side + ni;
                    }
                    if (other >= 0) Pair(column, other, links);
                }
                if (links.Count < batch) continue;
                Prove(links);
                links.Clear();
            }
            if (links.Count > 0) Prove(links);
            Weave();
        }

        void Pair(int a, int b, List<Link> links)
        {
            for (int m = 0; m < amount[a]; m++)
            {
                int one = first[a] + m;
                for (int n = 0; n < amount[b]; n++)
                {
                    int two = first[b] + n;
                    bool up = places[two].y >= places[one].y;
                    var link = new Link { low = up ? one : two, high = up ? two : one };
                    float rise = places[link.high].y - places[link.low].y;
                    byte lowMark = marks[link.low];
                    byte highMark = marks[link.high];
                    bool lowWet = (lowMark & (swim | sunk)) != 0;
                    bool highWet = (highMark & (swim | sunk)) != 0;
                    if (lowWet && highWet)
                    {
                        link.kind = walkUpEdge | downEdge;
                        links.Add(link);
                        continue;
                    }
                    int under = up ? b : a;
                    int rank = up ? n : m;
                    float run = Vector2.Distance(new Vector2(places[one].x, places[one].z), new Vector2(places[two].x, places[two].z));
                    bool highSteep = (highMark & steep) != 0;
                    bool lowSteep = (lowMark & steep) != 0;
                    bool climbable = rise <= (lowWet ? swimStep : jumpRise) || !lowWet && (highSteep || lowSteep) && rise <= run * scrambleSlope && rise <= 0.6f + run * 1.2f * Mathf.Max(Grade(link.low), Grade(link.high));
                    if (!climbable && Between(up ? a : b, places[link.low].y, places[link.high].y)) continue;
                    link.kind = downEdge;
                    if (!highSteep && (rise <= stepRise + 0.03f || !lowSteep && rise <= run * 1.19f + 0.02f)) link.kind |= walkUpEdge;
                    else if (climbable && !(lowWet && highSteep)) link.kind |= rise <= easyRise && !lowSteep ? jumpUpEdge : scrambleEdge;
                    links.Add(link);
                }
            }
        }

        float Grade(int node) => Mathf.Sqrt(Mathf.Max(0f, 1f - normals[node].y * normals[node].y)) / Mathf.Max(0.05f, normals[node].y);

        bool Between(int column, float floor, float top)
        {
            for (int k = 0; k < amount[column]; k++)
            {
                float y = places[first[column] + k].y;
                if (y > floor + 0.2f && y <= top + 0.3f) return true;
            }
            return false;
        }

        void Prove(List<Link> links)
        {
            var open = new bool[links.Count];
            var pending = new List<int>(links.Count);
            for (int i = 0; i < links.Count; i++) pending.Add(i);
            for (int pass = 0; pass < 3 && pending.Count > 0; pass++)
            {
                var casts = new NativeArray<CapsulecastCommand>(pending.Count * 2, Allocator.TempJob);
                var hits = new NativeArray<RaycastHit>(pending.Count * 2, Allocator.TempJob);
                var rises = new NativeArray<OverlapCapsuleCommand>(pending.Count, Allocator.TempJob);
                var stops = new NativeArray<ColliderHit>(pending.Count, Allocator.TempJob);
                for (int k = 0; k < pending.Count; k++)
                {
                    Link link = links[pending[k]];
                    Vector3 from = places[link.low];
                    Vector3 to = places[link.high];
                    float highFoot = to.y + Seat(normals[link.high]) + skin;
                    float lowFoot = from.y + Seat(normals[link.low]) + skin;
                    bool dive = pass > 0 && Wet(link.low) && Wet(link.high);
                    float bulk = dive ? diveTall : tall;
                    float level = dive ? Mathf.Max(highFoot, lowFoot) + (pass == 1 ? 0.03f : -0.4f) : pass == 0 ? Mathf.Max(highFoot, lowFoot) + 0.03f : pass == 1 ? Mathf.Max(highFoot, lowFoot) + 0.32f : Mathf.Max(highFoot, from.y + overRail);
                    var start = new Vector3(from.x, level, from.z);
                    Vector3 way = new Vector3(to.x, level, to.z) - start;
                    float length = way.magnitude;
                    casts[k * 2 + 1] = new CapsulecastCommand(start + way + Vector3.up * castBody, start + way + Vector3.up * (bulk - castBody), castBody, length > 0.001f ? -way / length : Vector3.forward, Query(false), length);
                    casts[k * 2] = new CapsulecastCommand(start + Vector3.up * castBody, start + Vector3.up * (bulk - castBody), castBody, length > 0.001f ? way / length : Vector3.forward, Query(false), length);
                    float girth = (link.kind & anyUp) != 0 ? castBody : 0.08f;
                    rises[k] = new OverlapCapsuleCommand(new Vector3(from.x, lowFoot + castBody, from.z), new Vector3(from.x, Mathf.Max(lowFoot + castBody, level + bulk - castBody), from.z), girth, Query(false));
                }
                JobHandle sweep = CapsulecastCommand.ScheduleBatch(casts, hits, 128, 1);
                JobHandle rise = OverlapCapsuleCommand.ScheduleBatch(rises, stops, 128, 1);
                JobHandle.CombineDependencies(sweep, rise).Complete();
                var left = new List<int>();
                for (int k = 0; k < pending.Count; k++)
                {
                    int at = pending[k];
                    bool through = hits[k * 2].colliderEntityId == default && hits[k * 2 + 1].colliderEntityId == default;
                    if (through && stops[k].entityId == default)
                    {
                        open[at] = true;
                        Link link = links[at];
                        if (pass < 2 || (link.kind & walkUpEdge) == 0 || Wet(link.low) && Wet(link.high)) continue;
                        if (Wet(link.low))
                        {
                            link.kind = downEdge;
                            links[at] = link;
                            continue;
                        }
                        link.kind = (byte)(jumpUpEdge | downEdge);
                        links[at] = link;
                    }
                    else if ((links[at].kind & anyUp) != 0) left.Add(at);
                }
                casts.Dispose();
                hits.Dispose();
                rises.Dispose();
                stops.Dispose();
                pending = left;
            }
            Lean(links, open);
            Shore(links, open);
            for (int i = 0; i < open.Length; i++)
            {
                if (!open[i]) continue;
                low.Add(links[i].low);
                high.Add(links[i].high);
                kinds.Add(links[i].kind);
            }
        }

        bool Wet(int node) => (marks[node] & (swim | sunk)) != 0;

        void Shore(List<Link> links, bool[] open)
        {
            var asked = new List<int>();
            for (int i = 0; i < open.Length; i++) if (open[i] && (links[i].kind & anyUp) != 0 && Wet(links[i].low) && !Wet(links[i].high) && places[links[i].high].y - places[links[i].low].y > swimStep) asked.Add(i);
            if (asked.Count == 0) return;
            const int probes = 7;
            var rays = new NativeArray<RaycastCommand>(asked.Count * probes, Allocator.TempJob);
            var hits = new NativeArray<RaycastHit>(asked.Count * probes, Allocator.TempJob);
            for (int i = 0; i < rays.Length; i++)
            {
                Link link = links[asked[i / probes]];
                Vector3 spot = Vector3.Lerp(places[link.low], places[link.high], (i % probes + 1f) / (probes + 1f));
                spot.y = places[link.high].y + 0.3f;
                rays[i] = new RaycastCommand(spot, Vector3.down, Query(false), spot.y - places[link.low].y + 0.3f);
            }
            RaycastCommand.ScheduleBatch(rays, hits, 256, 1).Complete();
            for (int k = 0; k < asked.Count; k++)
            {
                Link link = links[asked[k]];
                float last = places[link.low].y;
                bool gentle = true;
                for (int p = 0; p < probes && gentle; p++)
                {
                    float ground = hits[k * probes + p].colliderEntityId == default ? last : Mathf.Max(places[link.low].y, hits[k * probes + p].point.y);
                    gentle = ground - last <= swimStep;
                    last = ground;
                }
                if (gentle && places[link.high].y - last <= swimStep) continue;
                link.kind = downEdge;
                links[asked[k]] = link;
            }
            rays.Dispose();
            hits.Dispose();
        }

        void Lean(List<Link> links, bool[] open)
        {
            var asked = new List<int>();
            for (int i = 0; i < open.Length; i++) if (open[i] && links[i].kind == downEdge && (marks[links[i].low] & (swim | sunk)) == 0) asked.Add(i);
            if (asked.Count == 0) return;
            const int probes = 3;
            var casts = new NativeArray<SpherecastCommand>(asked.Count * probes, Allocator.TempJob);
            var hits = new NativeArray<RaycastHit>(asked.Count * probes, Allocator.TempJob);
            var rises = new NativeArray<OverlapCapsuleCommand>(asked.Count, Allocator.TempJob);
            var stops = new NativeArray<ColliderHit>(asked.Count, Allocator.TempJob);
            for (int k = 0; k < asked.Count; k++)
            {
                Vector3 from = places[links[asked[k]].low];
                Vector3 to = places[links[asked[k]].high];
                Vector3 way = new Vector3(to.x - from.x, 0f, to.z - from.z);
                float length = way.magnitude;
                for (int p = 0; p < probes; p++) casts[k * probes + p] = new SpherecastCommand(new Vector3(from.x, Mathf.Lerp(from.y + 0.6f, to.y - 0.1f, p / (probes - 1f)), from.z), 0.2f, way / Mathf.Max(0.01f, length), Query(false), length);
                float foot = from.y + Seat(normals[links[asked[k]].low]) + skin;
                rises[k] = new OverlapCapsuleCommand(new Vector3(from.x, foot + 0.25f, from.z), new Vector3(from.x, to.y + tall - 0.2f, from.z), 0.2f, Query(false));
            }
            JobHandle.CombineDependencies(SpherecastCommand.ScheduleBatch(casts, hits, 128, 1), OverlapCapsuleCommand.ScheduleBatch(rises, stops, 128, 1)).Complete();
            for (int k = 0; k < asked.Count; k++)
            {
                bool leans = stops[k].entityId == default;
                for (int p = 0; p < probes && leans; p++) leans = hits[k * probes + p].colliderEntityId == default || hits[k * probes + p].normal.y > 0.035f;
                if (!leans) continue;
                Link link = links[asked[k]];
                link.kind |= scrambleEdge;
                links[asked[k]] = link;
            }
            casts.Dispose();
            hits.Dispose();
            rises.Dispose();
            stops.Dispose();
        }

        void Weave()
        {
            int total = places.Count;
            outStart = new int[total + 1];
            inStart = new int[total + 1];
            for (int e = 0; e < low.Count; e++)
            {
                outStart[high[e] + 1]++;
                inStart[low[e] + 1]++;
                if ((kinds[e] & anyUp) == 0) continue;
                outStart[low[e] + 1]++;
                inStart[high[e] + 1]++;
            }
            for (int i = 0; i < total; i++)
            {
                outStart[i + 1] += outStart[i];
                inStart[i + 1] += inStart[i];
            }
            outList = new int[outStart[total]];
            outKind = new byte[outStart[total]];
            inList = new int[inStart[total]];
            inKind = new byte[inStart[total]];
            var outAt = (int[])outStart.Clone();
            var inAt = (int[])inStart.Clone();
            for (int e = 0; e < low.Count; e++)
            {
                outKind[outAt[high[e]]] = downEdge;
                outList[outAt[high[e]]++] = low[e];
                inKind[inAt[low[e]]] = downEdge;
                inList[inAt[low[e]]++] = high[e];
                if ((kinds[e] & anyUp) == 0) continue;
                outKind[outAt[low[e]]] = (byte)(kinds[e] & anyUp);
                outList[outAt[low[e]]++] = high[e];
                inKind[inAt[high[e]]] = (byte)(kinds[e] & anyUp);
                inList[inAt[high[e]]++] = low[e];
            }
        }

        public int Nearest(Vector3 point, float limit)
        {
            int best = -1;
            float least = limit;
            int ci = Mathf.RoundToInt((point.x - origin) / cell);
            int cj = Mathf.RoundToInt((point.z - origin) / cell);
            int wide = Mathf.CeilToInt(limit / cell);
            for (int j = Mathf.Max(0, cj - wide); j <= Mathf.Min(side - 1, cj + wide); j++)
            {
                for (int i = Mathf.Max(0, ci - wide); i <= Mathf.Min(side - 1, ci + wide); i++)
                {
                    int column = j * side + i;
                    if (first[column] < 0) continue;
                    for (int k = 0; k < amount[column]; k++)
                    {
                        float gap = Vector3.Distance(places[first[column] + k], point);
                        if (gap >= least) continue;
                        least = gap;
                        best = first[column] + k;
                    }
                }
            }
            return best;
        }

        public bool[] Flood(int start, bool reverse, Effort effort)
        {
            var seen = new bool[places.Count];
            if (start < 0) return seen;
            int[] starts = reverse ? inStart : outStart;
            int[] list = reverse ? inList : outList;
            byte[] kind = reverse ? inKind : outKind;
            var queue = new Queue<int>();
            seen[start] = true;
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                for (int e = starts[node]; e < starts[node + 1]; e++)
                {
                    int next = list[e];
                    if (seen[next] || effort != Effort.Scramble && (kind[e] & scrambleEdge) != 0) continue;
                    if (effort == Effort.Walk && ((outKind[e] & jumpUpEdge) != 0 || (marks[next] & (steep | swim | sunk)) != 0 || places[node].y - places[next].y > 1.25f)) continue;
                    seen[next] = true;
                    queue.Enqueue(next);
                }
            }
            return seen;
        }

        public List<Vector2Int> Seams(Pocket pocket)
        {
            var seams = new List<Vector2Int>();
            foreach (int node in pocket.members)
            {
                int i = Mathf.RoundToInt((places[node].x - origin) / cell);
                int j = Mathf.RoundToInt((places[node].z - origin) / cell);
                for (int dj = -1; dj <= 1; dj++)
                {
                    for (int di = -1; di <= 1; di++)
                    {
                        int column = (j + dj) * side + i + di;
                        if (di == 0 && dj == 0 || column < 0 || column >= first.Length || first[column] < 0) continue;
                        for (int k = 0; k < amount[column]; k++)
                        {
                            int other = first[column] + k;
                            if (back[other] && Mathf.Abs(places[other].y - places[node].y) < jumpRise) seams.Add(new Vector2Int(node, other));
                        }
                    }
                }
            }
            seams.Sort((a, b) => (places[a.y].y - places[a.x].y).CompareTo(places[b.y].y - places[b.x].y));
            return seams;
        }

        public List<int> Route(int from, int to)
        {
            var came = new int[places.Count];
            for (int i = 0; i < came.Length; i++) came[i] = -1;
            var queue = new Queue<int>();
            came[from] = from;
            queue.Enqueue(from);
            while (queue.Count > 0 && came[to] < 0)
            {
                int node = queue.Dequeue();
                for (int e = outStart[node]; e < outStart[node + 1]; e++)
                {
                    if (came[outList[e]] >= 0) continue;
                    came[outList[e]] = node;
                    queue.Enqueue(outList[e]);
                }
            }
            var route = new List<int>();
            if (came[to] < 0) return route;
            for (int node = to; node != from; node = came[node]) route.Add(node);
            route.Add(from);
            route.Reverse();
            return route;
        }

        public List<Vector2Int> Entrances(Pocket pocket)
        {
            var ways = new List<Vector2Int>();
            foreach (int node in pocket.members) for (int e = inStart[node]; e < inStart[node + 1]; e++) if (back[inList[e]] && forward[inList[e]]) ways.Add(new Vector2Int(inList[e], node));
            return ways;
        }

        public float[] Ashore()
        {
            var far = new float[places.Count];
            var queue = new Queue<int>();
            for (int i = 0; i < far.Length; i++)
            {
                bool dry = back[i] && forward[i] && !Wet(i) && (marks[i] & steep) == 0;
                far[i] = dry ? 0f : -1f;
                if (dry) queue.Enqueue(i);
            }
            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                for (int e = inStart[node]; e < inStart[node + 1]; e++)
                {
                    int next = inList[e];
                    if (far[next] >= 0f || !Wet(next) || (inKind[e] & scrambleEdge) != 0) continue;
                    far[next] = far[node] + Vector3.Distance(places[node], places[next]);
                    queue.Enqueue(next);
                }
            }
            return far;
        }

        public int[] Steps(int start, bool walkOnly)
        {
            var steps = new int[places.Count];
            for (int i = 0; i < steps.Length; i++) steps[i] = -1;
            if (start < 0) return steps;
            var queue = new Queue<int>();
            steps[start] = 0;
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                for (int e = outStart[node]; e < outStart[node + 1]; e++)
                {
                    int next = outList[e];
                    if (steps[next] >= 0) continue;
                    if (walkOnly && ((outKind[e] & (jumpUpEdge | scrambleEdge)) != 0 || (marks[next] & (steep | swim | sunk)) != 0 || places[node].y - places[next].y > 1.25f)) continue;
                    steps[next] = steps[node] + Mathf.Max(1, Mathf.RoundToInt(Vector3.Distance(places[node], places[next]) * 2f));
                    queue.Enqueue(next);
                }
            }
            return steps;
        }

        static readonly int[] ringX = { 1, 1, 0, -1, -1, -1, 0, 1 };
        static readonly int[] ringZ = { 0, 1, 1, 1, 0, -1, -1, -1 };

        void Leap()
        {
            var links = new List<Link>(batch);
            for (int node = 0; node < places.Count; node++)
            {
                if (!forward[node] || easy[node] || (marks[node] & (swim | sunk)) != 0) continue;
                int i = Mathf.RoundToInt((places[node].x - origin) / cell);
                int j = Mathf.RoundToInt((places[node].z - origin) / cell);
                for (int d = 0; d < 8; d++)
                {
                    for (int stride = 3; stride <= 9; stride++)
                    {
                        int ni = i + ringX[d] * stride;
                        int nj = j + ringZ[d] * stride;
                        if (ni < 0 || nj < 0 || ni >= side || nj >= side) break;
                        int column = nj * side + ni;
                        if (first[column] < 0) continue;
                        for (int k = 0; k < amount[column]; k++)
                        {
                            int other = first[column] + k;
                            float drop = places[node].y - places[other].y;
                            if (drop > 0.4f)
                            {
                                links.Add(new Link { low = other, high = node, kind = downEdge });
                                break;
                            }
                            float run = stride * cell * (ringX[d] != 0 && ringZ[d] != 0 ? 1.4142f : 1f);
                            if (drop > -1f && run < 3.2f && (marks[other] & steep) == 0 && (marks[node] & steep) == 0) links.Add(new Link { low = node, high = other, kind = jumpUpEdge | downEdge });
                        }
                    }
                }
                if (links.Count < batch) continue;
                Prove(links);
                links.Clear();
            }
            if (links.Count > 0) Prove(links);
            Weave();
        }

        public void Explore(int start)
        {
            for (int round = 0; round < 3; round++)
            {
                forward = Flood(start, false, Effort.Scramble);
                back = Flood(start, true, Effort.Scramble);
                easy = Flood(start, true, Effort.Jump);
                if (round < 2) Leap();
            }
            onFoot = Flood(start, false, Effort.Walk);
        }

        public float Area(int node)
        {
            int column = Mathf.RoundToInt((places[node].z - origin) / cell) * side + Mathf.RoundToInt((places[node].x - origin) / cell);
            return Fine(column % side, column / side) ? cell * cell : cell * cell * 4f;
        }

        public List<Pocket> Pockets(bool[] home)
        {
            var pockets = new List<Pocket>();
            var seen = new bool[places.Count];
            var queue = new Queue<int>();
            for (int start = 0; start < seen.Length; start++)
            {
                if (seen[start] || !forward[start] || home[start]) continue;
                var pocket = new Pocket { deepest = Vector3.up * 1000f, depth = float.MaxValue, fall = float.MaxValue };
                seen[start] = true;
                queue.Enqueue(start);
                Vector3 sum = Vector3.zero;
                while (queue.Count > 0)
                {
                    int node = queue.Dequeue();
                    pocket.members.Add(node);
                    pocket.nodes++;
                    pocket.area += Area(node);
                    sum += places[node];
                    if (places[node].y < pocket.deepest.y) pocket.deepest = places[node];
                    for (int pass = 0; pass < 2; pass++)
                    {
                        int[] starts = pass == 0 ? outStart : inStart;
                        int[] list = pass == 0 ? outList : inList;
                        for (int e = starts[node]; e < starts[node + 1]; e++)
                        {
                            int next = list[e];
                            if (home[next])
                            {
                                float rise = places[next].y - places[node].y;
                                if (pass == 1 && forward[next] && rise < pocket.fall)
                                {
                                    pocket.fall = rise;
                                    pocket.entryFrom = places[next];
                                    pocket.entryTo = places[node];
                                }
                                if (rise < pocket.depth)
                                {
                                    pocket.depth = rise;
                                    pocket.exit = places[next];
                                }
                                continue;
                            }
                            if (seen[next] || !forward[next]) continue;
                            seen[next] = true;
                            queue.Enqueue(next);
                        }
                    }
                }
                pocket.center = sum / pocket.nodes;
                pockets.Add(pocket);
            }
            pockets.Sort((a, b) => b.area.CompareTo(a.area));
            return pockets;
        }
    }
}
