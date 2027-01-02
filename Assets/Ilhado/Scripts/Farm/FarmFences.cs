using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FarmFences
    {
        public const float cellSize = 0.75f;
        const float bucketSize = 4f;
        const int largestPen = 3600;
        const float joint = 0.14f;
        const float cornerAngle = 24f;
        const float tallest = 2.2f;
        const float skin = 0.12f;
        const string aviaryId = "viveiro";
        const float aviaryRadius = 1.35f;

        struct Line
        {
            public Vector2 a;
            public Vector2 b;
            public float low;
            public float high;
        }

        static readonly List<FenceSection> fences = new List<FenceSection>();
        static readonly List<Line> lines = new List<Line>();
        static readonly Dictionary<long, List<int>> buckets = new Dictionary<long, List<int>>();
        static readonly List<FarmPen> pens = new List<FarmPen>();
        static readonly HashSet<long> openCells = new HashSet<long>();
        static readonly Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        static readonly Vector2Int[] sides = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) };
        static bool dirty = true;
        static int nextPen = 1;
        static Rect reach;

        public static IReadOnlyList<FenceSection> all => fences;
        public static int version { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            fences.Clear();
            lines.Clear();
            buckets.Clear();
            pens.Clear();
            openCells.Clear();
            dirty = true;
            version = 0;
            nextPen = 1;
        }

        public static void MarkDirty()
        {
            if (!dirty) version++;
            dirty = true;
        }

        public static void Changed(FenceSection fence)
        {
            fences.RemoveAll(one => one == null || one == fence);
            if (fence.isUsable) fences.Add(fence);
            MarkDirty();
            for (int side = 0; side < 2; side++) ElectAt(fence.End(side));
        }

        public static void Elect(FenceSection fence)
        {
            for (int side = 0; side < 2; side++) ElectAt(fence.End(side));
        }

        static void ElectAt(Vector3 joining)
        {
            FenceSection keeper = null;
            int keeperSide = 0;
            int count = 0;
            bool corner = false;
            Vector3 first = Vector3.zero;
            for (int i = 0; i < fences.Count; i++)
            {
                FenceSection fence = fences[i];
                if (fence == null || !fence.isUsable) continue;
                for (int side = 0; side < 2; side++)
                {
                    if (Away(fence.End(side), joining) > joint) continue;
                    Vector3 way = fence.transform.right * (side == 0 ? 1f : -1f);
                    if (count == 0) first = way;
                    else if (Vector3.Angle(first, -way) > cornerAngle) corner = true;
                    count++;
                    if (keeper != null && (keeper.isGate && !fence.isGate || keeper.isGate == fence.isGate && keeper.NetworkObjectId < fence.NetworkObjectId)) continue;
                    keeper = fence;
                    keeperSide = side;
                }
            }
            if (keeper == null) return;
            bool strong = corner || count != 2;
            for (int i = 0; i < fences.Count; i++)
            {
                FenceSection fence = fences[i];
                if (fence == null || !fence.isUsable || fence.shape == null) continue;
                for (int side = 0; side < 2; side++)
                {
                    if (Away(fence.End(side), joining) <= joint) fence.shape.ShowPost(side, fence == keeper && side == keeperSide, strong);
                }
            }
        }

        static float Away(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        public static long CellOf(float x, float z) => Key(Mathf.FloorToInt(x / cellSize), Mathf.FloorToInt(z / cellSize));

        static long Key(int x, int z) => (long)x << 32 ^ (uint)z;

        static void Rebuild()
        {
            if (!dirty) return;
            dirty = false;
            lines.Clear();
            pens.Clear();
            openCells.Clear();
            foreach (List<int> bucket in buckets.Values) bucket.Clear();
            reach = new Rect(float.MaxValue, float.MaxValue, 0f, 0f);
            BuildingSystem building = Game.building;
            if (building == null) return;
            IReadOnlyList<StructurePiece> pieces = building.structures;
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.isAlive) continue;
                if (piece.farm is FenceSection fence)
                {
                    if (fence.isShut) AddLine(piece, -fence.length.Value * 0.5f, fence.length.Value * 0.5f, 1.3f);
                }
                else if (piece.pieceId == aviaryId)
                {
                    for (int edge = piece.door != null && piece.door.open.Value ? 1 : 0; edge < 8; edge++) AddEdge(piece, edge);
                }
                else if (piece.kind == PieceKind.Doorway)
                {
                    float end = BuildingSystem.EndOf(piece);
                    AddLine(piece, -end, -BuildingSystem.doorWidth * 0.5f, tallest);
                    AddLine(piece, BuildingSystem.doorWidth * 0.5f, end, tallest);
                }
                else if (piece.kind == PieceKind.Door)
                {
                    if (piece.door != null && !piece.door.open.Value) AddLine(piece, -BuildingSystem.doorWidth * 0.5f, BuildingSystem.doorWidth * 0.5f, tallest);
                }
                else if (BuildText.IsWallLike(piece.kind))
                {
                    float end = BuildingSystem.EndOf(piece);
                    float gap = piece.door != null && piece.door.open.Value ? piece.door.gapWidth * 0.5f : 0f;
                    if (gap <= 0f) AddLine(piece, -end, end, tallest);
                    else
                    {
                        AddLine(piece, -end, -gap, tallest);
                        AddLine(piece, gap, end, tallest);
                    }
                }
            }
        }

        static void AddEdge(StructurePiece piece, int edge)
        {
            Vector3 a = piece.place + piece.facing * Quaternion.Euler(0f, edge * 45f - 22.5f, 0f) * Vector3.forward * aviaryRadius;
            Vector3 b = piece.place + piece.facing * Quaternion.Euler(0f, edge * 45f + 22.5f, 0f) * Vector3.forward * aviaryRadius;
            AddSpan(a, b, piece.place.y, 2.4f);
        }

        static void AddLine(StructurePiece piece, float from, float to, float rise)
        {
            Vector3 along = piece.facing * Vector3.right;
            AddSpan(piece.place + along * from, piece.place + along * to, piece.place.y, rise);
        }

        static void AddSpan(Vector3 a, Vector3 b, float foot, float rise)
        {
            int index = lines.Count;
            float left = Mathf.Min(a.x, b.x);
            float near = Mathf.Min(a.z, b.z);
            float right = Mathf.Max(a.x, b.x);
            float far = Mathf.Max(a.z, b.z);
            reach = index == 0 ? Rect.MinMaxRect(left, near, right, far) : Rect.MinMaxRect(Mathf.Min(reach.xMin, left), Mathf.Min(reach.yMin, near), Mathf.Max(reach.xMax, right), Mathf.Max(reach.yMax, far));
            lines.Add(new Line { a = new Vector2(a.x, a.z), b = new Vector2(b.x, b.z), low = foot - 1.4f, high = foot + rise });
            int x0 = Mathf.FloorToInt(Mathf.Min(a.x, b.x) / bucketSize);
            int x1 = Mathf.FloorToInt(Mathf.Max(a.x, b.x) / bucketSize);
            int z0 = Mathf.FloorToInt(Mathf.Min(a.z, b.z) / bucketSize);
            int z1 = Mathf.FloorToInt(Mathf.Max(a.z, b.z) / bucketSize);
            for (int x = x0; x <= x1; x++)
            {
                for (int z = z0; z <= z1; z++)
                {
                    long key = Key(x, z);
                    if (!buckets.TryGetValue(key, out List<int> bucket)) buckets[key] = bucket = new List<int>();
                    bucket.Add(index);
                }
            }
        }

        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        static bool Meets(Vector2 from, Vector2 to, Line line, out float when)
        {
            when = 1f;
            Vector2 step = to - from;
            Vector2 wall = line.b - line.a;
            float turn = Cross(step, wall);
            if (Mathf.Abs(turn) < 0.000001f) return false;
            Vector2 offset = line.a - from;
            float t = Cross(offset, wall) / turn;
            float u = Cross(offset, step) / turn;
            if (t < 0f || t > 1f || u < -0.02f || u > 1.02f) return false;
            when = t;
            return true;
        }

        static bool Hit(Vector3 from, Vector3 to, out Line wall, out float when)
        {
            Rebuild();
            wall = default;
            when = float.MaxValue;
            if (lines.Count == 0) return false;
            var a = new Vector2(from.x, from.z);
            var b = new Vector2(to.x, to.z);
            int x0 = Mathf.FloorToInt(Mathf.Min(a.x, b.x) / bucketSize);
            int x1 = Mathf.FloorToInt(Mathf.Max(a.x, b.x) / bucketSize);
            int z0 = Mathf.FloorToInt(Mathf.Min(a.y, b.y) / bucketSize);
            int z1 = Mathf.FloorToInt(Mathf.Max(a.y, b.y) / bucketSize);
            for (int x = x0; x <= x1; x++)
            {
                for (int z = z0; z <= z1; z++)
                {
                    if (!buckets.TryGetValue(Key(x, z), out List<int> bucket)) continue;
                    for (int i = 0; i < bucket.Count; i++)
                    {
                        Line line = lines[bucket[i]];
                        if (from.y < line.low || from.y > line.high || !Meets(a, b, line, out float t) || t >= when) continue;
                        when = t;
                        wall = line;
                    }
                }
            }
            return when <= 1f;
        }

        public static bool Blocks(Vector3 from, Vector3 to) => Hit(from, to, out _, out _);

        public static Vector3 Slide(Vector3 from, Vector3 to)
        {
            if (!Hit(from, to, out Line wall, out float when)) return to;
            Vector2 along = (wall.b - wall.a).normalized;
            var step = new Vector2(to.x - from.x, to.z - from.z);
            float back = Mathf.Max(0f, when - skin / Mathf.Max(0.001f, step.magnitude));
            Vector2 slide = along * Vector2.Dot(step * (1f - back), along);
            var point = new Vector3(from.x + step.x * back + slide.x, to.y, from.z + step.y * back + slide.y);
            return Blocks(from, point) ? new Vector3(from.x, to.y, from.z) : point;
        }

        static Vector3 CenterOf(Vector2Int cell, float height) => new Vector3((cell.x + 0.5f) * cellSize, height, (cell.y + 0.5f) * cellSize);

        public static FarmPen PenAt(Vector3 point)
        {
            Rebuild();
            if (lines.Count == 0 || !reach.Contains(new Vector2(point.x, point.z))) return null;
            var start = new Vector2Int(Mathf.FloorToInt(point.x / cellSize), Mathf.FloorToInt(point.z / cellSize));
            if (Blocks(point, CenterOf(start, point.y)))
            {
                bool found = false;
                for (int i = 0; i < sides.Length && !found; i++)
                {
                    if (Blocks(point, CenterOf(start + sides[i], point.y))) continue;
                    start += sides[i];
                    found = true;
                }
                if (!found) return null;
            }
            long key = Key(start.x, start.y);
            for (int i = 0; i < pens.Count; i++)
            {
                if (pens[i].cells.Contains(key) && Mathf.Abs(pens[i].center.y - point.y) < 6f) return pens[i];
            }
            return openCells.Contains(key) ? null : Flood(start, point.y);
        }

        static FarmPen Flood(Vector2Int start, float height)
        {
            var pen = new FarmPen { id = nextPen++ };
            frontier.Clear();
            frontier.Enqueue(start);
            pen.cells.Add(Key(start.x, start.y));
            TerrainGenerator terrain = Game.terrain;
            Vector2 sum = Vector2.zero;
            while (frontier.Count > 0)
            {
                Vector2Int cell = frontier.Dequeue();
                Vector3 here = CenterOf(cell, height);
                if (terrain != null) here.y = terrain.GroundHeight(here.x, here.z, height) + 0.4f;
                pen.spots.Add(new Vector2(here.x, here.z));
                sum += new Vector2(here.x, here.z);
                if (pen.spots.Count > largestPen || !reach.Contains(new Vector2(here.x, here.z)))
                {
                    openCells.UnionWith(pen.cells);
                    return null;
                }
                for (int i = 0; i < sides.Length; i++)
                {
                    Vector2Int next = cell + sides[i];
                    long key = Key(next.x, next.y);
                    if (pen.cells.Contains(key) || Blocks(here, CenterOf(next, here.y))) continue;
                    pen.cells.Add(key);
                    frontier.Enqueue(next);
                }
            }
            Vector2 middle = sum / pen.spots.Count;
            pen.center = new Vector3(middle.x, terrain != null ? terrain.GroundHeight(middle.x, middle.y, height) : height, middle.y);
            pens.Add(pen);
            return pen;
        }
    }
}
