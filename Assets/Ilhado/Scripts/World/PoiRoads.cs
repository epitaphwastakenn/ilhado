using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        struct Gate
        {
            public int site;
            public Vector2 point;
        }

        struct RoadEdge
        {
            public int a;
            public int b;
            public float estimate;
        }

        struct HeapEntry
        {
            public float key;
            public int cell;
        }

        const float roadCell = 6f;
        const float maxGrade = 0.11f;
        const float steepLimit = 0.55f;
        const float gradeLimit = 0.32f;
        const int expansionLimit = 140000;

        public readonly List<Vector2[]> roadLines = new List<Vector2[]>();
        public int roadFailures { get; private set; }
        public float roadLength { get; private set; }

        readonly List<Gate> gateList = new List<Gate>();
        readonly List<HeapEntry> heap = new List<HeapEntry>();
        readonly List<int> cellPath = new List<int>();
        readonly List<Vector2> points = new List<Vector2>();
        readonly List<Vector2> smooth = new List<Vector2>();
        int gridSize;
        float gridOrigin;
        float[] cellHeight;
        float[] cellSteep;
        float[] cellBonus;
        byte[] cellBlock;
        int[] cellZone;
        int mainZone;
        float[] gScore;
        int[] parent;
        int[] seen;
        int[] closed;
        int searchStamp;

        void PlanRoads()
        {
            roadLines.Clear();
            roadFailures = 0;
            roadLength = 0f;
            gateList.Clear();
            usedGates.Clear();
            for (int i = 0; i < sites.Count; i++)
            {
                for (int g = 0; g < sites[i].gates.Count; g++) gateList.Add(new Gate { site = i, point = sites[i].gates[g] });
            }
            if (gateList.Count < 2) return;
            MarkSites();
            var candidates = new List<RoadEdge>();
            var nearest = new List<RoadEdge>();
            for (int i = 0; i < gateList.Count; i++)
            {
                nearest.Clear();
                for (int j = 0; j < gateList.Count; j++)
                {
                    if (gateList[i].site == gateList[j].site) continue;
                    float length = Vector2.Distance(gateList[i].point, gateList[j].point);
                    if (length > 560f) continue;
                    nearest.Add(new RoadEdge { a = i, b = j, estimate = length });
                }
                nearest.Sort((x, y) => x.estimate != y.estimate ? x.estimate.CompareTo(y.estimate) : x.b.CompareTo(y.b));
                for (int k = 0; k < nearest.Count && k < 6; k++)
                {
                    RoadEdge edge = nearest[k];
                    int a = Mathf.Min(edge.a, edge.b);
                    int b = Mathf.Max(edge.a, edge.b);
                    bool duplicate = false;
                    for (int c = 0; c < candidates.Count && !duplicate; c++) duplicate = candidates[c].a == a && candidates[c].b == b;
                    if (duplicate) continue;
                    candidates.Add(new RoadEdge { a = a, b = b, estimate = Estimate(gateList[a].point, gateList[b].point) });
                }
            }
            candidates.Sort((x, y) => x.estimate != y.estimate ? x.estimate.CompareTo(y.estimate) : x.a != y.a ? x.a.CompareTo(y.a) : x.b.CompareTo(y.b));
            var parents = new int[gateList.Count];
            for (int i = 0; i < parents.Length; i++) parents[i] = i;
            for (int i = 0; i < gateList.Count; i++)
            {
                for (int j = i + 1; j < gateList.Count; j++)
                {
                    if (gateList[i].site == gateList[j].site) Union(parents, i, j);
                }
            }
            var laid = new List<RoadEdge>();
            var used = new bool[candidates.Count];
            var failedPairs = new HashSet<long>();
            for (int e = 0; e < candidates.Count; e++)
            {
                RoadEdge edge = candidates[e];
                if (FindRoot(parents, edge.a) == FindRoot(parents, edge.b)) continue;
                if (!Reachable(edge)) continue;
                used[e] = true;
                if (!Lay(edge))
                {
                    roadFailures++;
                    continue;
                }
                Union(parents, edge.a, edge.b);
                laid.Add(edge);
            }
            Bridge(parents, laid);
            int loops = 2 + sites.Count / 14;
            for (int e = 0; e < candidates.Count && loops > 0; e++)
            {
                if (used[e]) continue;
                RoadEdge edge = candidates[e];
                if (edge.estimate > 320f) continue;
                if (Spec(sites[gateList[edge.a].site].info.kind, settings.biome).road < 2 || Spec(sites[gateList[edge.b].site].info.kind, settings.biome).road < 2) continue;
                float detour = GraphDistance(laid, edge.a, edge.b);
                if (detour < edge.estimate * 1.9f) continue;
                if (!Reachable(edge)) continue;
                used[e] = true;
                if (!Lay(edge)) continue;
                laid.Add(edge);
                loops--;
            }
        }

        bool Reachable(RoadEdge edge)
        {
            int a = CellOf(gateList[edge.a].point);
            int b = CellOf(gateList[edge.b].point);
            if (a < 0 || b < 0) return false;
            int zoneA = ZoneNear(a);
            int zoneB = ZoneNear(b);
            return zoneA >= 0 && zoneA == zoneB;
        }

        int ZoneNear(int cell)
        {
            if (cellZone[cell] >= 0) return cellZone[cell];
            int ci = cell % gridSize;
            int cj = cell / gridSize;
            for (int dj = -1; dj <= 1; dj++)
            {
                for (int di = -1; di <= 1; di++)
                {
                    int ni = ci + di;
                    int nj = cj + dj;
                    if (ni < 0 || nj < 0 || ni >= gridSize || nj >= gridSize) continue;
                    int zone = cellZone[nj * gridSize + ni];
                    if (zone >= 0) return zone;
                }
            }
            return -1;
        }

        void Bridge(int[] parents, List<RoadEdge> laid)
        {
            for (int round = 0; round < 6; round++)
            {
                RoadEdge best = new RoadEdge { a = -1 };
                float bestLength = float.MaxValue;
                for (int i = 0; i < gateList.Count; i++)
                {
                    for (int j = i + 1; j < gateList.Count; j++)
                    {
                        if (gateList[i].site == gateList[j].site || FindRoot(parents, i) == FindRoot(parents, j)) continue;
                        var edge = new RoadEdge { a = i, b = j };
                        if (!Reachable(edge)) continue;
                        float length = Vector2.Distance(gateList[i].point, gateList[j].point);
                        if (length >= bestLength) continue;
                        bestLength = length;
                        best = edge;
                    }
                }
                if (best.a < 0) return;
                best.estimate = bestLength;
                if (Lay(best)) laid.Add(best);
                else roadFailures++;
                Union(parents, best.a, best.b);
            }
        }

        bool OnNetwork(Vector2 point)
        {
            int cell = CellOf(point);
            return cell >= 0 && mainZone >= 0 && ZoneNear(cell) == mainZone;
        }

        static void Union(int[] parents, int a, int b)
        {
            int rootA = FindRoot(parents, a);
            int rootB = FindRoot(parents, b);
            if (rootA != rootB) parents[rootA] = rootB;
        }

        static int FindRoot(int[] parents, int index)
        {
            while (parents[index] != index)
            {
                parents[index] = parents[parents[index]];
                index = parents[index];
            }
            return index;
        }

        float GraphDistance(List<RoadEdge> laid, int from, int to)
        {
            int count = gateList.Count;
            var distance = new float[count];
            var done = new bool[count];
            for (int i = 0; i < count; i++) distance[i] = float.MaxValue;
            distance[from] = 0f;
            for (int step = 0; step < count; step++)
            {
                int best = -1;
                for (int i = 0; i < count; i++)
                {
                    if (!done[i] && distance[i] < float.MaxValue && (best < 0 || distance[i] < distance[best])) best = i;
                }
                if (best < 0) break;
                if (best == to) return distance[best];
                done[best] = true;
                for (int i = 0; i < count; i++)
                {
                    if (done[i] || i == best || gateList[i].site != gateList[best].site) continue;
                    float through = distance[best] + Vector2.Distance(gateList[i].point, gateList[best].point);
                    if (through < distance[i]) distance[i] = through;
                }
                for (int e = 0; e < laid.Count; e++)
                {
                    int other = laid[e].a == best ? laid[e].b : laid[e].b == best ? laid[e].a : -1;
                    if (other < 0 || done[other]) continue;
                    float through = distance[best] + laid[e].estimate;
                    if (through < distance[other]) distance[other] = through;
                }
            }
            return float.MaxValue;
        }

        float Estimate(Vector2 from, Vector2 to)
        {
            float length = Vector2.Distance(from, to);
            float penalty = 0f;
            int samples = Mathf.Max(2, Mathf.CeilToInt(length / 8f));
            float previous = terrain.GetHeight(from.x, from.y);
            for (int i = 1; i <= samples; i++)
            {
                Vector2 point = Vector2.Lerp(from, to, i / (float)samples);
                int cell = CellOf(point);
                if (cell >= 0 && (cellBlock[cell] & 3) != 0) penalty += 60f;
                float height = terrain.GetHeight(point.x, point.y);
                float grade = Mathf.Abs(height - previous) / (length / samples);
                if (grade > maxGrade) penalty += (grade - maxGrade) * length / samples * 6f;
                previous = height;
            }
            return length + penalty;
        }

        float steepCap => settings.biome == Biome.Cavern ? 0.42f : steepLimit;
        float gradeCap => settings.biome == Biome.Cavern ? 0.2f : gradeLimit;

        void BuildGrid()
        {
            float half = islandRadius * 1.04f + 24f;
            gridSize = Mathf.CeilToInt(half * 2f / roadCell);
            gridOrigin = -gridSize * roadCell * 0.5f;
            int total = gridSize * gridSize;
            cellHeight = new float[total];
            cellSteep = new float[total];
            cellBonus = new float[total];
            cellBlock = new byte[total];
            cellZone = new int[total];
            gScore = new float[total];
            parent = new int[total];
            seen = new int[total];
            closed = new int[total];
            searchStamp = 0;
            TerrainShape shape = terrain.shape;
            float limit = islandRadius * 0.99f;
            for (int j = 0; j < gridSize; j++)
            {
                for (int i = 0; i < gridSize; i++)
                {
                    int cell = j * gridSize + i;
                    float x = gridOrigin + (i + 0.5f) * roadCell;
                    float z = gridOrigin + (j + 0.5f) * roadCell;
                    float height = terrain.GetHeight(x, z);
                    cellHeight[cell] = height;
                    cellBonus[cell] = 1f;
                    byte block = 0;
                    if (height < dry + 0.15f || x * x + z * z > limit * limit) block |= 1;
                    if (shape != null && shape.pondCount > 0 && shape.InPond(x, z, 5f)) block |= 1;
                    float dx = terrain.GetHeight(x + 3f, z) - terrain.GetHeight(x - 3f, z);
                    float dz = terrain.GetHeight(x, z + 3f) - terrain.GetHeight(x, z - 3f);
                    float steep = Mathf.Sqrt(dx * dx + dz * dz) / 6f;
                    cellSteep[cell] = steep;
                    if (steep > steepCap) block |= 4;
                    cellBlock[cell] = block;
                    cellZone[cell] = -1;
                }
            }
            var queue = new Queue<int>();
            int zones = 0;
            int bestSize = 0;
            mainZone = -1;
            for (int cell = 0; cell < total; cell++)
            {
                if (cellBlock[cell] != 0 || cellZone[cell] >= 0) continue;
                int size = 0;
                cellZone[cell] = zones;
                queue.Enqueue(cell);
                while (queue.Count > 0)
                {
                    int current = queue.Dequeue();
                    size++;
                    int ci = current % gridSize;
                    int cj = current / gridSize;
                    for (int dj = -1; dj <= 1; dj++)
                    {
                        for (int di = -1; di <= 1; di++)
                        {
                            int ni = ci + di;
                            int nj = cj + dj;
                            if (ni < 0 || nj < 0 || ni >= gridSize || nj >= gridSize) continue;
                            int next = nj * gridSize + ni;
                            if (cellBlock[next] != 0 || cellZone[next] >= 0) continue;
                            float step = di != 0 && dj != 0 ? roadCell * 1.4142f : roadCell;
                            if (Mathf.Abs(cellHeight[next] - cellHeight[current]) / step > gradeLimit) continue;
                            cellZone[next] = zones;
                            queue.Enqueue(next);
                        }
                    }
                }
                if (size > bestSize)
                {
                    bestSize = size;
                    mainZone = zones;
                }
                zones++;
            }
        }

        void MarkSites()
        {
            for (int s = 0; s < sites.Count; s++)
            {
                PoiInfo info = sites[s].info;
                float reach = info.radius + (info.kind == PoiKind.BossArena ? 20f : 2.5f);
                int minI = Mathf.Max(0, Mathf.FloorToInt((info.position.x - reach - gridOrigin) / roadCell));
                int maxI = Mathf.Min(gridSize - 1, Mathf.FloorToInt((info.position.x + reach - gridOrigin) / roadCell));
                int minJ = Mathf.Max(0, Mathf.FloorToInt((info.position.z - reach - gridOrigin) / roadCell));
                int maxJ = Mathf.Min(gridSize - 1, Mathf.FloorToInt((info.position.z + reach - gridOrigin) / roadCell));
                for (int j = minJ; j <= maxJ; j++)
                {
                    for (int i = minI; i <= maxI; i++)
                    {
                        float x = gridOrigin + (i + 0.5f) * roadCell - info.position.x;
                        float z = gridOrigin + (j + 0.5f) * roadCell - info.position.z;
                        if (x * x + z * z < reach * reach) cellBlock[j * gridSize + i] |= 2;
                    }
                }
            }
        }

        int CellOf(Vector2 point)
        {
            int i = Mathf.FloorToInt((point.x - gridOrigin) / roadCell);
            int j = Mathf.FloorToInt((point.y - gridOrigin) / roadCell);
            if (i < 0 || j < 0 || i >= gridSize || j >= gridSize) return -1;
            return j * gridSize + i;
        }

        Vector2 CellCenter(int cell) => new Vector2(gridOrigin + (cell % gridSize + 0.5f) * roadCell, gridOrigin + (cell / gridSize + 0.5f) * roadCell);

        bool Lay(RoadEdge edge)
        {
            Gate from = gateList[edge.a];
            Gate to = gateList[edge.b];
            int start = CellOf(from.point);
            int goal = CellOf(to.point);
            if (start < 0 || goal < 0) return false;
            if (!Search(start, goal)) return false;
            points.Clear();
            points.Add(from.point);
            for (int i = 1; i < cellPath.Count - 1; i++) points.Add(CellCenter(cellPath[i]));
            points.Add(to.point);
            Simplify();
            Smooth();
            int roadClass = Mathf.Min(Spec(sites[from.site].info.kind, settings.biome).road, Spec(sites[to.site].info.kind, settings.biome).road);
            float width = roadClass >= 2 ? 6f : 4.5f;
            Vector2[] line = smooth.ToArray();
            roadLines.Add(line);
            usedGates.Add(edge.a);
            usedGates.Add(edge.b);
            for (int i = 1; i < line.Length; i++)
            {
                roads.Add(new RoadSegment { start = line[i - 1], end = line[i], width = width });
                roadLength += Vector2.Distance(line[i - 1], line[i]);
            }
            Grade(line, width);
            for (int i = 0; i < line.Length; i++)
            {
                int cell = CellOf(line[i]);
                if (cell >= 0) cellBonus[cell] = 0.5f;
            }
            return true;
        }

        bool Search(int start, int goal)
        {
            searchStamp++;
            heap.Clear();
            cellPath.Clear();
            gScore[start] = 0f;
            parent[start] = -1;
            seen[start] = searchStamp;
            Vector2 target = CellCenter(goal);
            Push(new HeapEntry { key = Vector2.Distance(CellCenter(start), target) * 0.5f, cell = start });
            int expansions = 0;
            while (heap.Count > 0 && expansions < expansionLimit)
            {
                HeapEntry current = Pop();
                int cell = current.cell;
                if (closed[cell] == searchStamp) continue;
                closed[cell] = searchStamp;
                expansions++;
                if (cell == goal)
                {
                    for (int c = goal; c >= 0; c = parent[c]) cellPath.Add(c);
                    cellPath.Reverse();
                    return true;
                }
                int ci = cell % gridSize;
                int cj = cell / gridSize;
                for (int dj = -1; dj <= 1; dj++)
                {
                    for (int di = -1; di <= 1; di++)
                    {
                        if (di == 0 && dj == 0) continue;
                        int ni = ci + di;
                        int nj = cj + dj;
                        if (ni < 0 || nj < 0 || ni >= gridSize || nj >= gridSize) continue;
                        int next = nj * gridSize + ni;
                        if (closed[next] == searchStamp) continue;
                        byte block = cellBlock[next];
                        if (block != 0 && next != goal && !NearEnd(next, start, goal, block)) continue;
                        float step = di != 0 && dj != 0 ? roadCell * 1.4142f : roadCell;
                        float grade = Mathf.Abs(cellHeight[next] - cellHeight[cell]) / step;
                        if (grade > gradeLimit && next != goal) continue;
                        float gradeCost = grade / 0.06f;
                        float side = Mathf.Max(0f, cellSteep[next] - 0.1f) * 14f;
                        float cost = step * (1f + gradeCost * gradeCost * 0.55f + side) * cellBonus[next];
                        float candidate = gScore[cell] + cost;
                        if (seen[next] == searchStamp && candidate >= gScore[next]) continue;
                        seen[next] = searchStamp;
                        gScore[next] = candidate;
                        parent[next] = cell;
                        Push(new HeapEntry { key = candidate + Vector2.Distance(CellCenter(next), target) * 0.5f, cell = next });
                    }
                }
            }
            return false;
        }

        bool NearEnd(int cell, int start, int goal, byte block)
        {
            if ((block & 1) != 0) return false;
            int ci = cell % gridSize;
            int cj = cell / gridSize;
            int si = start % gridSize;
            int sj = start / gridSize;
            int gi = goal % gridSize;
            int gj = goal / gridSize;
            return Mathf.Abs(ci - si) <= 1 && Mathf.Abs(cj - sj) <= 1 || Mathf.Abs(ci - gi) <= 1 && Mathf.Abs(cj - gj) <= 1;
        }

        void Push(HeapEntry entry)
        {
            heap.Add(entry);
            int index = heap.Count - 1;
            while (index > 0)
            {
                int up = (index - 1) / 2;
                if (!Less(heap[index], heap[up])) break;
                HeapEntry swap = heap[up];
                heap[up] = heap[index];
                heap[index] = swap;
                index = up;
            }
        }

        HeapEntry Pop()
        {
            HeapEntry top = heap[0];
            int last = heap.Count - 1;
            heap[0] = heap[last];
            heap.RemoveAt(last);
            int index = 0;
            while (true)
            {
                int left = index * 2 + 1;
                int right = left + 1;
                int smallest = index;
                if (left < heap.Count && Less(heap[left], heap[smallest])) smallest = left;
                if (right < heap.Count && Less(heap[right], heap[smallest])) smallest = right;
                if (smallest == index) break;
                HeapEntry swap = heap[smallest];
                heap[smallest] = heap[index];
                heap[index] = swap;
                index = smallest;
            }
            return top;
        }

        static bool Less(HeapEntry a, HeapEntry b) => a.key < b.key || a.key == b.key && a.cell < b.cell;

        void Simplify()
        {
            if (points.Count < 3) return;
            smooth.Clear();
            smooth.Add(points[0]);
            int anchor = 0;
            while (anchor < points.Count - 1)
            {
                int next = anchor + 1;
                for (int j = Mathf.Min(points.Count - 1, anchor + 7); j > anchor + 1; j--)
                {
                    if (!Clear(points[anchor], points[j])) continue;
                    next = j;
                    break;
                }
                smooth.Add(points[next]);
                anchor = next;
            }
            points.Clear();
            points.AddRange(smooth);
        }

        bool Clear(Vector2 from, Vector2 to)
        {
            float length = Vector2.Distance(from, to);
            int samples = Mathf.Max(2, Mathf.CeilToInt(length / 2f));
            float previous = terrain.GetHeight(from.x, from.y);
            for (int i = 1; i <= samples; i++)
            {
                Vector2 point = Vector2.Lerp(from, to, i / (float)samples);
                int cell = CellOf(point);
                if (cell < 0) return false;
                if ((cellBlock[cell] & 1) != 0) return false;
                if ((cellBlock[cell] & 6) != 0 && i > 1 && i < samples) return false;
                float height = terrain.GetHeight(point.x, point.y);
                if (Mathf.Abs(height - previous) > length / samples * 0.2f) return false;
                previous = height;
            }
            return true;
        }

        void Smooth()
        {
            for (int pass = 0; pass < 2; pass++)
            {
                smooth.Clear();
                smooth.Add(points[0]);
                for (int i = 0; i < points.Count - 1; i++)
                {
                    Vector2 a = points[i];
                    Vector2 c = points[i + 1];
                    if (i > 0) smooth.Add(Vector2.Lerp(a, c, 0.25f));
                    if (i < points.Count - 2) smooth.Add(Vector2.Lerp(a, c, 0.75f));
                }
                smooth.Add(points[points.Count - 1]);
                points.Clear();
                points.AddRange(smooth);
            }
            smooth.Clear();
            smooth.Add(points[0]);
            float carry = 0f;
            for (int i = 1; i < points.Count; i++)
            {
                Vector2 a = points[i - 1];
                Vector2 c = points[i];
                float length = Vector2.Distance(a, c);
                float t = 5f - carry;
                while (t < length)
                {
                    smooth.Add(Vector2.Lerp(a, c, t / length));
                    t += 5f;
                }
                carry = length - (t - 5f);
            }
            if (Vector2.Distance(smooth[smooth.Count - 1], points[points.Count - 1]) > 1.5f) smooth.Add(points[points.Count - 1]);
            else smooth[smooth.Count - 1] = points[points.Count - 1];
        }

        void Grade(Vector2[] line, float width)
        {
            var dense = new List<Vector2>();
            for (int i = 1; i < line.Length; i++)
            {
                float length = Vector2.Distance(line[i - 1], line[i]);
                int steps = Mathf.Max(1, Mathf.CeilToInt(length / 2.5f));
                for (int k = 0; k < steps; k++) dense.Add(Vector2.Lerp(line[i - 1], line[i], k / (float)steps));
            }
            dense.Add(line[line.Length - 1]);
            int count = dense.Count;
            var ground = new float[count];
            var profile = new float[count];
            var spacing = new float[count];
            for (int k = 0; k < count; k++)
            {
                ground[k] = Expected(dense[k]);
                spacing[k] = k == 0 ? 0f : Vector2.Distance(dense[k - 1], dense[k]);
            }
            ground[0] = EndLevel(dense[0], ground[0]);
            ground[count - 1] = EndLevel(dense[count - 1], ground[count - 1]);
            var scratch = new float[count];
            System.Array.Copy(ground, profile, count);
            for (int pass = 0; pass < 3; pass++)
            {
                for (int k = 0; k < count; k++)
                {
                    float sum = 0f;
                    float weight = 0f;
                    for (int o = -4; o <= 4; o++)
                    {
                        int index = Mathf.Clamp(k + o, 0, count - 1);
                        float w = 5f - Mathf.Abs(o);
                        sum += profile[index] * w;
                        weight += w;
                    }
                    scratch[k] = sum / weight;
                }
                scratch[0] = ground[0];
                scratch[count - 1] = ground[count - 1];
                System.Array.Copy(scratch, profile, count);
            }
            for (int k = 1; k < count; k++) profile[k] = Mathf.Clamp(profile[k], profile[k - 1] - maxGrade * spacing[k], profile[k - 1] + maxGrade * spacing[k]);
            for (int k = count - 2; k >= 0; k--) profile[k] = Mathf.Clamp(profile[k], profile[k + 1] - maxGrade * spacing[k + 1], profile[k + 1] + maxGrade * spacing[k + 1]);
            for (int k = 0; k < count; k++)
            {
                float height = Mathf.Clamp(profile[k], ground[k] - 2.2f, ground[k] + 2.2f);
                float cut = Mathf.Abs(height - ground[k]);
                float ends = Mathf.Min(k, count - 1 - k) * 2.5f;
                float blend = Mathf.Clamp(3.5f + cut * 2f, 3.5f, Mathf.Clamp(ends, 3.5f, 8f));
                patches.Add(new TerrainPatch { center = dense[k], flatRadius = width * 0.5f + 0.7f, blend = blend, height = height, flatten = true, style = GroundStyle.None });
            }
        }

        float EndLevel(Vector2 point, float fallback)
        {
            for (int i = 0; i < sites.Count; i++)
            {
                for (int g = 0; g < sites[i].gates.Count; g++)
                {
                    if ((sites[i].gates[g] - point).sqrMagnitude < 1f) return Mathf.Lerp(fallback, sites[i].level, 0.65f);
                }
            }
            return fallback;
        }

        float Expected(Vector2 point)
        {
            float height = terrain.GetHeight(point.x, point.y);
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                PoiKindSpec spec = Spec(site.info.kind, settings.biome);
                Vector2 center = site.center;
                float flat = site.info.radius * spec.flat;
                if (site.info.kind == PoiKind.FishingCamp)
                {
                    center -= site.water * (site.info.radius * 0.18f);
                    flat = Mathf.Min(site.info.radius * spec.flat, Mathf.Max(5f, site.shore - 3f));
                }
                float distance = Vector2.Distance(center, point);
                if (distance >= flat + spec.blend) continue;
                float weight = distance <= flat ? 1f : TerrainShape.SmoothStep01(1f - (distance - flat) / spec.blend);
                height = Mathf.Lerp(height, site.level, weight);
            }
            return height;
        }
    }
}
