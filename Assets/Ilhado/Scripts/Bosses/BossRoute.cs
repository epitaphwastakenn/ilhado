using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class BossRoute
    {
        const float cellSize = 12f;
        const float bodyMargin = 5f;
        const float steepLimit = 0.8f;
        const float deepWater = 1.2f;
        const float baseReach = 30f;
        const byte wall = byte.MaxValue;

        static readonly int[] stepX = { 1, -1, 0, 0, 1, 1, -1, -1 };
        static readonly int[] stepZ = { 0, 0, 1, -1, 1, -1, 1, -1 };
        static readonly float[] heights = new float[9];
        static readonly Collider[] clutter = new Collider[24];
        static readonly List<int> trail = new List<int>(256);

        static byte[] ground = new byte[0];
        static float[] fear = new float[0];
        static float[] cost = new float[0];
        static int[] parent = new int[0];
        static int[] stamp = new int[0];
        static bool[] closed = new bool[0];
        static int[] heap = new int[0];
        static float[] rank = new float[0];
        static int heapCount;
        static int size;
        static float origin;
        static int generation = -1;
        static TerrainGenerator source;
        static int search;

        public static int cells => size * size;
        public static int openCells { get; private set; }

        public static bool Ensure()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            if (terrain == source && terrain.generation == generation) return true;
            source = terrain;
            generation = terrain.generation;
            size = Mathf.CeilToInt(terrain.boundaryRadius * 2f / cellSize);
            origin = -size * cellSize * 0.5f;
            int total = size * size;
            ground = new byte[total];
            fear = new float[total];
            cost = new float[total];
            parent = new int[total];
            stamp = new int[total];
            closed = new bool[total];
            heap = new int[total * 8 + 8];
            rank = new float[total * 8 + 8];
            search = 0;
            openCells = 0;
            for (int z = 0; z < size; z++)
            {
                for (int x = 0; x < size; x++)
                {
                    byte value = Survey(terrain, Center(x, z));
                    ground[z * size + x] = value;
                    if (value != wall) openCells++;
                }
            }
            return true;
        }

        static byte Survey(TerrainGenerator terrain, Vector3 middle)
        {
            float limit = terrain.boundaryRadius - 14f;
            if (middle.x * middle.x + middle.z * middle.z > limit * limit) return wall;
            if (Deadzone.Contains(middle, 14f)) return wall;
            const float reach = 5.5f;
            for (int i = 0; i < 9; i++)
            {
                float x = middle.x + (i % 3 - 1) * reach;
                float z = middle.z + (i / 3 - 1) * reach;
                if (terrain.IsCaveFootprint(x, z)) return wall;
                heights[i] = Mathf.Max(terrain.GetHeight(x, z), terrain.seaLevel - 4f);
            }
            if (heights[4] < terrain.seaLevel - deepWater) return wall;
            float steepest = 0f;
            for (int i = 0; i < 9; i++)
            {
                if (i % 3 < 2) steepest = Mathf.Max(steepest, Mathf.Abs(heights[i + 1] - heights[i]) / reach);
                if (i < 6) steepest = Mathf.Max(steepest, Mathf.Abs(heights[i + 3] - heights[i]) / reach);
            }
            if (steepest > steepLimit) return wall;
            PoiGenerator pois = Game.pois;
            if (pois != null)
            {
                IReadOnlyList<PoiInfo> list = pois.pois;
                for (int i = 0; i < list.Count; i++)
                {
                    PoiInfo poi = list[i];
                    if (poi.kind == PoiKind.BossArena) continue;
                    float keep = poi.radius + bodyMargin;
                    if (poi.kind == PoiKind.Trader) keep = Mathf.Max(keep, pois.safeZoneRadius + bodyMargin + 6f);
                    if (BossBase.PlanarDistance(middle, poi.position) < keep) return wall;
                }
            }
            float weight = steepest * 12f;
            if (heights[4] < terrain.seaLevel) weight += 6f;
            weight += Clutter(middle, heights[4]);
            return (byte)Mathf.Clamp(Mathf.RoundToInt(weight), 0, 60);
        }

        static float Clutter(Vector3 middle, float height)
        {
            int count = Physics.OverlapBoxNonAlloc(new Vector3(middle.x, height + 3f, middle.z), new Vector3(5.5f, 1.6f, 5.5f), clutter, Quaternion.identity, BossWorld.surfaceMask, QueryTriggerInteraction.Ignore);
            int solid = 0;
            for (int i = 0; i < count; i++) if (BossWorld.IsStatic(BossWorld.Classify(clutter[i]))) solid++;
            return Mathf.Min(24f, solid * 8f);
        }

        static Vector3 Center(int x, int z) => new Vector3(origin + (x + 0.5f) * cellSize, 0f, origin + (z + 0.5f) * cellSize);

        static int CellAt(Vector3 point)
        {
            int x = Mathf.Clamp(Mathf.FloorToInt((point.x - origin) / cellSize), 0, size - 1);
            int z = Mathf.Clamp(Mathf.FloorToInt((point.z - origin) / cellSize), 0, size - 1);
            return z * size + x;
        }

        public static bool IsOpen(Vector3 point) => Ensure() && ground[CellAt(point)] != wall;

        public static bool TryNearestOpen(Vector3 point, int rings, out Vector3 open)
        {
            open = point;
            if (!Ensure()) return false;
            int cell = Nearest(CellAt(point), point, rings);
            if (cell < 0) return false;
            open = Center(cell % size, cell / size);
            return true;
        }

        static int Nearest(int cell, Vector3 point, int rings)
        {
            if (ground[cell] != wall) return cell;
            int cx = cell % size;
            int cz = cell / size;
            for (int ring = 1; ring <= rings; ring++)
            {
                int best = -1;
                float bestDistance = float.MaxValue;
                for (int dz = -ring; dz <= ring; dz++)
                {
                    for (int dx = -ring; dx <= ring; dx++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz)) != ring) continue;
                        int x = cx + dx;
                        int z = cz + dz;
                        if (x < 0 || z < 0 || x >= size || z >= size || ground[z * size + x] == wall) continue;
                        float distance = BossBase.PlanarDistance(Center(x, z), point);
                        if (distance >= bestDistance) continue;
                        bestDistance = distance;
                        best = z * size + x;
                    }
                }
                if (best >= 0) return best;
            }
            return -1;
        }

        public static void Shun(Vector3 point, float amount)
        {
            if (!Ensure()) return;
            int cell = CellAt(point);
            fear[cell] = Mathf.Min(fear[cell] + amount, 400f);
        }

        static void WeighBases()
        {
            for (int i = 0; i < cost.Length; i++) cost[i] = fear[i];
            BuildingSystem building = Game.building;
            if (building == null) return;
            IReadOnlyList<ClaimFlag> flags = building.claimFlags;
            for (int i = 0; i < flags.Count; i++)
            {
                ClaimFlag flag = flags[i];
                if (flag == null || !flag.isActiveClaim || BossBase.HasOwnerOnline(flag.structure)) continue;
                Cover(flag.transform.position, baseReach + 14f, 60f);
            }
            IReadOnlyList<Bed> beds = building.allBeds;
            for (int i = 0; i < beds.Count; i++)
            {
                Bed bed = beds[i];
                if (bed == null || !bed.isUsable) continue;
                StructurePiece piece = bed.GetComponent<StructurePiece>();
                if (piece == null || BossBase.HasOwnerOnline(piece)) continue;
                Cover(bed.transform.position, baseReach, 60f);
            }
        }

        static void Cover(Vector3 middle, float reach, float amount)
        {
            int span = Mathf.CeilToInt(reach / cellSize);
            int cell = CellAt(middle);
            for (int z = cell / size - span; z <= cell / size + span; z++)
            {
                for (int x = cell % size - span; x <= cell % size + span; x++)
                {
                    if (x < 0 || z < 0 || x >= size || z >= size || BossBase.PlanarDistance(Center(x, z), middle) > reach + cellSize * 0.5f) continue;
                    cost[z * size + x] = Mathf.Max(cost[z * size + x], amount);
                }
            }
        }

        public static bool Find(Vector3 from, Vector3 to, List<Vector3> path)
        {
            path.Clear();
            if (!Ensure()) return false;
            int start = Nearest(CellAt(from), from, 6);
            int goal = Nearest(CellAt(to), to, 12);
            if (start < 0 || goal < 0) return false;
            WeighBases();
            if (!Search(start, goal)) return false;
            trail.Clear();
            for (int cell = goal; cell >= 0; cell = cell == start ? -1 : parent[cell]) trail.Add(cell);
            trail.Reverse();
            int anchor = 0;
            Vector3 last = from;
            while (anchor < trail.Count - 1)
            {
                int reach = anchor + 1;
                for (int next = Mathf.Min(trail.Count - 1, anchor + 14); next > anchor + 1; next--)
                {
                    if (!Clear(anchor == 0 && ground[CellAt(from)] != wall ? last : CenterOf(trail[anchor]), CenterOf(trail[next]))) continue;
                    reach = next;
                    break;
                }
                anchor = reach;
                path.Add(CenterOf(trail[anchor]));
            }
            if (path.Count == 0) path.Add(CenterOf(goal));
            if (ground[CellAt(to)] != wall) path[path.Count - 1] = new Vector3(to.x, 0f, to.z);
            return true;
        }

        static Vector3 CenterOf(int cell) => Center(cell % size, cell / size);

        static bool Clear(Vector3 a, Vector3 b)
        {
            float length = BossBase.PlanarDistance(a, b);
            int steps = Mathf.Max(1, Mathf.CeilToInt(length / 3f));
            Vector3 side = Vector3.Cross(Vector3.up, (b - a).normalized) * 4f;
            for (int i = 0; i <= steps; i++)
            {
                Vector3 point = Vector3.Lerp(a, b, i / (float)steps);
                for (int s = -1; s <= 1; s++)
                {
                    int cell = CellAt(point + side * s);
                    if (ground[cell] == wall || ground[cell] > 7 || cost[cell] > 20f) return false;
                }
            }
            return true;
        }

        static bool Search(int start, int goal)
        {
            search++;
            heapCount = 0;
            Open(start, -1, 0f, goal);
            int visited = 0;
            while (heapCount > 0)
            {
                int cell = Pop();
                if (closed[cell]) continue;
                closed[cell] = true;
                if (cell == goal) return true;
                if (++visited > ground.Length) return false;
                int cx = cell % size;
                int cz = cell / size;
                float travelled = travel[cell];
                for (int i = 0; i < 8; i++)
                {
                    int x = cx + stepX[i];
                    int z = cz + stepZ[i];
                    if (x < 0 || z < 0 || x >= size || z >= size) continue;
                    int next = z * size + x;
                    if (ground[next] == wall) continue;
                    if (i >= 4 && (ground[cz * size + x] == wall || ground[z * size + cx] == wall)) continue;
                    float step = (i >= 4 ? 1.4142f : 1f) * (1f + ground[next] * 0.12f) + cost[next] * 0.25f;
                    Open(next, cell, travelled + step, goal);
                }
            }
            return false;
        }

        static float[] travel = new float[0];

        static void Open(int cell, int from, float travelled, int goal)
        {
            if (travel.Length != ground.Length) travel = new float[ground.Length];
            if (stamp[cell] == search && (closed[cell] || travel[cell] <= travelled)) return;
            if (stamp[cell] != search)
            {
                stamp[cell] = search;
                closed[cell] = false;
            }
            travel[cell] = travelled;
            parent[cell] = from;
            float dx = cell % size - goal % size;
            float dz = cell / size - goal / size;
            Push(cell, travelled + Mathf.Sqrt(dx * dx + dz * dz));
        }

        static void Push(int cell, float value)
        {
            if (heapCount >= heap.Length) return;
            int slot = heapCount++;
            while (slot > 0)
            {
                int above = (slot - 1) >> 1;
                if (rank[above] <= value) break;
                heap[slot] = heap[above];
                rank[slot] = rank[above];
                slot = above;
            }
            heap[slot] = cell;
            rank[slot] = value;
        }

        static int Pop()
        {
            int top = heap[0];
            heapCount--;
            int cell = heap[heapCount];
            float value = rank[heapCount];
            int slot = 0;
            while (true)
            {
                int child = slot * 2 + 1;
                if (child >= heapCount) break;
                if (child + 1 < heapCount && rank[child + 1] < rank[child]) child++;
                if (rank[child] >= value) break;
                heap[slot] = heap[child];
                rank[slot] = rank[child];
                slot = child;
            }
            heap[slot] = cell;
            rank[slot] = value;
            return top;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            source = null;
            generation = -1;
            size = 0;
            openCells = 0;
        }
    }
}
