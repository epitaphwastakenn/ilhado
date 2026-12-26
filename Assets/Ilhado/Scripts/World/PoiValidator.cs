using System.Collections.Generic;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public sealed class PoiIssue
    {
        public string category;
        public string poi;
        public string detail;
        public Vector3 position;
        public float amount;
    }

    [NoAutoStaticsCleanup]
    public static partial class PoiValidator
    {
        public static readonly string[] categories = { "zfight", "overlap", "floating", "door", "window", "unreachable", "crate", "tree", "buried", "terrainFloor", "gap", "hole", "doorSwing", "roadStep" };

        struct Shape
        {
            public Vector3 center;
            public Vector3 x;
            public Vector3 y;
            public Vector3 z;
            public Vector3 half;
            public PartShape kind;
            public bool upright;
            public Vector3 min;
            public Vector3 max;
        }

        struct Tri
        {
            public Vector3 a;
            public Vector3 b;
            public Vector3 c;
            public Vector3 normal;
            public float offset;
            public float area;
            public Swatch swatch;
            public int part;
            public bool glow;
            public Vector2 min;
            public Vector2 max;
        }

        sealed class Context
        {
            public PoiRecord record;
            public TerrainGenerator terrain;
            public Shape[] shapes;
            public List<PoiIssue> issues;
            public readonly Dictionary<long, List<int>> cells = new Dictionary<long, List<int>>();
            public readonly HashSet<long> reported = new HashSet<long>();
        }

        const float cellSize = 2f;
        const float pad = 0.02f;

        public static List<PoiIssue> Run(PoiGenerator pois, TerrainGenerator terrain)
        {
            var issues = new List<PoiIssue>();
            asciiBudget = 6;
            if (pois == null || terrain == null) return issues;
            List<Shape> nodes = CollectNodes(terrain);
            IReadOnlyList<PoiRecord> records = pois.buildRecords;
            for (int r = 0; r < records.Count; r++)
            {
                PoiRecord record = records[r];
                var context = new Context { record = record, terrain = terrain, issues = issues };
                context.shapes = new Shape[record.parts.Count];
                for (int i = 0; i < record.parts.Count; i++) context.shapes[i] = ShapeOf(record.parts[i]);
                Index(context);
                ZFighting(context);
                Overlaps(context);
                Floating(context);
                Openings(context);
                Reachability(context, pois);
                Trees(context, nodes);
                Buried(context);
                Watertight(context);
                DoorSwings(context, pois);
            }
            RoadSteps(pois, terrain, issues);
            return issues;
        }

        public static string Summary(List<PoiIssue> issues)
        {
            var builder = new StringBuilder();
            builder.Append("TOTAL");
            for (int c = 0; c < categories.Length; c++)
            {
                int count = 0;
                for (int i = 0; i < issues.Count; i++)
                {
                    if (issues[i].category == categories[c]) count++;
                }
                builder.Append(' ').Append(categories[c]).Append('=').Append(count);
            }
            return builder.ToString();
        }

        public static string Report(List<PoiIssue> issues, int detailLimit)
        {
            var builder = new StringBuilder();
            builder.AppendLine(Summary(issues));
            var perPoi = new SortedDictionary<string, int[]>();
            for (int i = 0; i < issues.Count; i++)
            {
                if (!perPoi.TryGetValue(issues[i].poi, out int[] counts))
                {
                    counts = new int[categories.Length];
                    perPoi[issues[i].poi] = counts;
                }
                counts[System.Array.IndexOf(categories, issues[i].category)]++;
            }
            foreach (KeyValuePair<string, int[]> pair in perPoi)
            {
                builder.Append("  ").Append(pair.Key).Append(':');
                for (int c = 0; c < categories.Length; c++)
                {
                    if (pair.Value[c] > 0) builder.Append(' ').Append(categories[c]).Append('=').Append(pair.Value[c]);
                }
                builder.AppendLine();
            }
            for (int c = 0; c < categories.Length; c++)
            {
                int shown = 0;
                for (int i = 0; i < issues.Count && shown < detailLimit; i++)
                {
                    PoiIssue issue = issues[i];
                    if (issue.category != categories[c]) continue;
                    if (shown == 0) builder.AppendLine("== " + categories[c]);
                    builder.Append("  [").Append(issue.poi).Append("] ").Append(issue.detail).Append(" @ ").Append(issue.position.ToString("F1")).Append(" v=").AppendLine(issue.amount.ToString("F3"));
                    shown++;
                }
            }
            return builder.ToString();
        }

        static void Add(Context context, string category, string detail, Vector3 position, float amount)
        {
            context.issues.Add(new PoiIssue { category = category, poi = context.record.name, detail = detail, position = position, amount = amount });
        }

        static bool Once(Context context, int category, int a, int b)
        {
            int low = Mathf.Min(a, b);
            int high = Mathf.Max(a, b);
            long key = ((long)category << 56) ^ ((long)low << 28) ^ high;
            return context.reported.Add(key);
        }

        static string Describe(Context context, int part)
        {
            if (part < 0) return "?";
            PoiPart p = context.record.parts[part];
            return context.record.GroupName(p.group) + "/" + p.role + "/" + p.swatch;
        }

        static string Where(Context context, int part)
        {
            if (part < 0) return "?";
            PoiPart p = context.record.parts[part];
            return p.center.ToString("F2") + "/" + (p.half * 2f).ToString("F2");
        }

        static Shape ShapeOf(PoiPart part)
        {
            var shape = new Shape { center = part.center, half = part.half, kind = part.shape };
            shape.x = part.rotation * Vector3.right;
            shape.y = part.rotation * Vector3.up;
            shape.z = part.rotation * Vector3.forward;
            if (part.shape != PartShape.Box)
            {
                shape.x = Vector3.right;
                shape.y = Vector3.up;
                shape.z = Vector3.forward;
            }
            shape.upright = Mathf.Abs(shape.y.y) > 0.999f;
            Vector3 extent = new Vector3(Mathf.Abs(shape.x.x) * shape.half.x + Mathf.Abs(shape.y.x) * shape.half.y + Mathf.Abs(shape.z.x) * shape.half.z, Mathf.Abs(shape.x.y) * shape.half.x + Mathf.Abs(shape.y.y) * shape.half.y + Mathf.Abs(shape.z.y) * shape.half.z, Mathf.Abs(shape.x.z) * shape.half.x + Mathf.Abs(shape.y.z) * shape.half.y + Mathf.Abs(shape.z.z) * shape.half.z);
            shape.min = shape.center - extent;
            shape.max = shape.center + extent;
            return shape;
        }

        static void Index(Context context)
        {
            context.cells.Clear();
            for (int i = 0; i < context.shapes.Length; i++)
            {
                Shape shape = context.shapes[i];
                int x0 = Mathf.FloorToInt((shape.min.x - pad) / cellSize);
                int x1 = Mathf.FloorToInt((shape.max.x + pad) / cellSize);
                int z0 = Mathf.FloorToInt((shape.min.z - pad) / cellSize);
                int z1 = Mathf.FloorToInt((shape.max.z + pad) / cellSize);
                if ((x1 - x0) * (z1 - z0) > 4000) continue;
                for (int cz = z0; cz <= z1; cz++)
                {
                    for (int cx = x0; cx <= x1; cx++)
                    {
                        long key = Key(cx, cz);
                        if (!context.cells.TryGetValue(key, out List<int> list))
                        {
                            list = new List<int>(8);
                            context.cells[key] = list;
                        }
                        list.Add(i);
                    }
                }
            }
        }

        static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

        static void Candidates(Context context, Vector3 min, Vector3 max, List<int> results, HashSet<int> seen)
        {
            results.Clear();
            seen.Clear();
            int x0 = Mathf.FloorToInt(min.x / cellSize);
            int x1 = Mathf.FloorToInt(max.x / cellSize);
            int z0 = Mathf.FloorToInt(min.z / cellSize);
            int z1 = Mathf.FloorToInt(max.z / cellSize);
            for (int cz = z0; cz <= z1; cz++)
            {
                for (int cx = x0; cx <= x1; cx++)
                {
                    if (!context.cells.TryGetValue(Key(cx, cz), out List<int> list)) continue;
                    for (int k = 0; k < list.Count; k++)
                    {
                        int index = list[k];
                        Shape shape = context.shapes[index];
                        if (shape.max.x < min.x || shape.min.x > max.x || shape.max.y < min.y || shape.min.y > max.y || shape.max.z < min.z || shape.min.z > max.z) continue;
                        if (seen.Add(index)) results.Add(index);
                    }
                }
            }
        }

        static void ForEachPair(Context context, float margin, System.Action<int, int> visit)
        {
            foreach (KeyValuePair<long, List<int>> cell in context.cells)
            {
                List<int> list = cell.Value;
                int cx = (int)(cell.Key >> 32);
                int cz = (int)(uint)cell.Key;
                for (int i = 0; i < list.Count; i++)
                {
                    int a = list[i];
                    Shape sa = context.shapes[a];
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        int b = list[j];
                        Shape sb = context.shapes[b];
                        if (sa.max.x + margin < sb.min.x || sb.max.x + margin < sa.min.x) continue;
                        if (sa.max.y + margin < sb.min.y || sb.max.y + margin < sa.min.y) continue;
                        if (sa.max.z + margin < sb.min.z || sb.max.z + margin < sa.min.z) continue;
                        float ox = Mathf.Max(sa.min.x, sb.min.x) - pad;
                        float oz = Mathf.Max(sa.min.z, sb.min.z) - pad;
                        if (Mathf.FloorToInt(ox / cellSize) != cx || Mathf.FloorToInt(oz / cellSize) != cz) continue;
                        visit(a, b);
                    }
                }
            }
        }

        static float Penetration(Shape a, Shape b, float blobScale)
        {
            if (a.kind == PartShape.Blob) a = Shrink(a, blobScale);
            if (b.kind == PartShape.Blob) b = Shrink(b, blobScale);
            bool roundA = a.kind != PartShape.Box;
            bool roundB = b.kind != PartShape.Box;
            if (roundA && roundB) return RoundRound(a, b);
            if (roundA && b.upright) return RoundBox(a, b);
            if (roundB && a.upright) return RoundBox(b, a);
            if (roundA) a = AsBox(a);
            if (roundB) b = AsBox(b);
            return BoxBox(a, b);
        }

        static Shape Shrink(Shape shape, float scale)
        {
            shape.half *= scale;
            return shape;
        }

        static Shape AsBox(Shape shape)
        {
            shape.half = new Vector3(shape.half.x * 0.92f, shape.half.y, shape.half.z * 0.92f);
            shape.kind = PartShape.Box;
            return shape;
        }

        static float RoundRound(Shape a, Shape b)
        {
            float dx = a.center.x - b.center.x;
            float dz = a.center.z - b.center.z;
            float horizontal = Mathf.Max(a.half.x, a.half.z) + Mathf.Max(b.half.x, b.half.z) - Mathf.Sqrt(dx * dx + dz * dz);
            float vertical = Mathf.Min(a.center.y + a.half.y, b.center.y + b.half.y) - Mathf.Max(a.center.y - a.half.y, b.center.y - b.half.y);
            return Mathf.Min(horizontal, vertical);
        }

        static float RoundBox(Shape round, Shape box)
        {
            Vector3 delta = round.center - box.center;
            float lx = Vector3.Dot(delta, box.x);
            float lz = Vector3.Dot(delta, box.z);
            float radius = Mathf.Max(round.half.x, round.half.z);
            float outsideX = Mathf.Abs(lx) - box.half.x;
            float outsideZ = Mathf.Abs(lz) - box.half.z;
            float horizontal;
            if (outsideX > 0f || outsideZ > 0f)
            {
                float ox = Mathf.Max(0f, outsideX);
                float oz = Mathf.Max(0f, outsideZ);
                horizontal = radius - Mathf.Sqrt(ox * ox + oz * oz);
            }
            else
            {
                horizontal = radius + Mathf.Min(-outsideX, -outsideZ);
            }
            float vertical = Mathf.Min(round.center.y + round.half.y, box.center.y + box.half.y) - Mathf.Max(round.center.y - round.half.y, box.center.y - box.half.y);
            return Mathf.Min(horizontal, vertical);
        }

        static float BoxBox(Shape a, Shape b)
        {
            Vector3 t = b.center - a.center;
            float best = float.MaxValue;
            Vector3[] axesA = { a.x, a.y, a.z };
            Vector3[] axesB = { b.x, b.y, b.z };
            for (int i = 0; i < 3; i++)
            {
                best = Mathf.Min(best, AxisOverlap(axesA[i], t, a, b));
                best = Mathf.Min(best, AxisOverlap(axesB[i], t, a, b));
                if (best < -0.5f) return best;
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Vector3 axis = Vector3.Cross(axesA[i], axesB[j]);
                    float length = axis.magnitude;
                    if (length < 1e-4f) continue;
                    best = Mathf.Min(best, AxisOverlap(axis / length, t, a, b));
                }
            }
            return best;
        }

        static float AxisOverlap(Vector3 axis, Vector3 t, Shape a, Shape b)
        {
            float ra = a.half.x * Mathf.Abs(Vector3.Dot(a.x, axis)) + a.half.y * Mathf.Abs(Vector3.Dot(a.y, axis)) + a.half.z * Mathf.Abs(Vector3.Dot(a.z, axis));
            float rb = b.half.x * Mathf.Abs(Vector3.Dot(b.x, axis)) + b.half.y * Mathf.Abs(Vector3.Dot(b.y, axis)) + b.half.z * Mathf.Abs(Vector3.Dot(b.z, axis));
            return ra + rb - Mathf.Abs(Vector3.Dot(t, axis));
        }

        static bool Solidish(PartRole role) => role != PartRole.Collider && role != PartRole.Glass && role != PartRole.Light;

        static void Overlaps(Context context)
        {
            PoiRecord record = context.record;
            ForEachPair(context, 0f, (a, b) =>
            {
                PoiPart pa = record.parts[a];
                PoiPart pb = record.parts[b];
                if (record.Joined(pa.group, pb.group)) return;
                if (!Solidish(pa.role) || !Solidish(pb.role)) return;
                if (pa.role == PartRole.Vegetation && pb.role == PartRole.Vegetation) return;
                if (pa.role == PartRole.Ground && pb.role != PartRole.Structure) return;
                if (pb.role == PartRole.Ground && pa.role != PartRole.Structure) return;
                float depth = Penetration(context.shapes[a], context.shapes[b], 0.78f);
                if (depth <= 0.015f) return;
                if (!Once(context, 1, pa.group, pb.group)) return;
                Add(context, "overlap", Describe(context, a) + " x " + Describe(context, b) + " A=" + Where(context, a) + " B=" + Where(context, b), (pa.center + pb.center) * 0.5f, depth);
            });
        }

        static void Floating(Context context)
        {
            PoiRecord record = context.record;
            int count = record.parts.Count;
            var reached = new bool[count];
            var queue = new Queue<int>();
            float sea = context.terrain.seaLevel;
            for (int i = 0; i < count; i++)
            {
                PoiPart part = record.parts[i];
                if (part.role == PartRole.Collider) continue;
                if (!Grounded(context, i, sea)) continue;
                reached[i] = true;
                queue.Enqueue(i);
            }
            var links = new List<int>[count];
            ForEachPair(context, 0.03f, (a, b) =>
            {
                if (record.parts[a].role == PartRole.Collider || record.parts[b].role == PartRole.Collider) return;
                if (Penetration(context.shapes[a], context.shapes[b], 1f) < -0.03f) return;
                if (links[a] == null) links[a] = new List<int>(4);
                if (links[b] == null) links[b] = new List<int>(4);
                links[a].Add(b);
                links[b].Add(a);
            });
            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                if (links[current] == null) continue;
                for (int k = 0; k < links[current].Count; k++)
                {
                    int next = links[current][k];
                    if (reached[next]) continue;
                    reached[next] = true;
                    queue.Enqueue(next);
                }
            }
            for (int i = 0; i < count; i++)
            {
                PoiPart part = record.parts[i];
                if (reached[i] || part.role == PartRole.Collider) continue;
                if (!Once(context, 2, part.group, part.group)) continue;
                Shape shape = context.shapes[i];
                float ground = context.terrain.GetHeight(shape.center.x, shape.center.z);
                Add(context, "floating", Describe(context, i), shape.center, shape.min.y - ground);
            }
        }

        static bool Grounded(Context context, int index, float sea)
        {
            Shape shape = context.shapes[index];
            PoiPart part = context.record.parts[index];
            if (part.role == PartRole.Floating && shape.min.y <= sea + 0.03f) return true;
            TerrainGenerator terrain = context.terrain;
            if (shape.kind != PartShape.Box)
            {
                float bottom = shape.center.y - shape.half.y;
                float radius = Mathf.Max(shape.half.x, shape.half.z) * 0.7f;
                for (int k = 0; k < 5; k++)
                {
                    float angle = k * Mathf.PI * 0.5f;
                    float reach = k == 4 ? 0f : radius;
                    float x = shape.center.x + Mathf.Cos(angle) * reach;
                    float z = shape.center.z + Mathf.Sin(angle) * reach;
                    if (bottom <= terrain.GetHeight(x, z) + 0.03f) return true;
                }
                return false;
            }
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = shape.center + shape.x * ((i & 1) == 0 ? -shape.half.x : shape.half.x) + shape.y * ((i & 2) == 0 ? -shape.half.y : shape.half.y) + shape.z * ((i & 4) == 0 ? -shape.half.z : shape.half.z);
                if (corner.y > shape.min.y + 0.05f) continue;
                if (corner.y <= terrain.GetHeight(corner.x, corner.z) + 0.03f) return true;
            }
            return false;
        }

        static void Openings(Context context)
        {
            PoiRecord record = context.record;
            var found = new List<int>();
            var seen = new HashSet<int>();
            for (int o = 0; o < record.openings.Count; o++)
            {
                PoiOpeningRecord opening = record.openings[o];
                bool door = opening.kind == OpeningKind.Door || opening.kind == OpeningKind.Passage;
                if (!door && opening.kind != OpeningKind.Window) continue;
                Quaternion facing = Quaternion.LookRotation(opening.outward, Vector3.up);
                float depth = door ? 0.6f : 0.225f;
                float halfWidth = Mathf.Max(0.05f, opening.width * 0.5f - (door ? 0.06f : 0.02f));
                float bottom = door ? opening.bottom + 0.06f : opening.bottom + 0.03f;
                float top = door ? Mathf.Min(opening.top - 0.05f, opening.bottom + 2f) : opening.top - 0.03f;
                if (top <= bottom) continue;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 center = opening.center + opening.outward * (side * (opening.thickness * 0.5f + depth + 0.01f));
                    center.y = (bottom + top) * 0.5f;
                    Shape zone = ShapeOf(new PoiPart { center = center, rotation = facing, half = new Vector3(halfWidth, (top - bottom) * 0.5f, depth), shape = PartShape.Box });
                    Candidates(context, zone.min, zone.max, found, seen);
                    for (int k = 0; k < found.Count; k++)
                    {
                        int index = found[k];
                        PoiPart part = record.parts[index];
                        if (!Blocks(part, opening, door, context.shapes[index], record)) continue;
                        float amount = Penetration(zone, context.shapes[index], 0.78f);
                        if (amount <= 0.02f) continue;
                        if (!Once(context, door ? 3 : 4, o, index)) continue;
                        Add(context, door ? "door" : "window", (side > 0 ? "fora " : "dentro ") + Describe(context, index) + " de " + record.GroupName(opening.group) + " P=" + Where(context, index), center, amount);
                    }
                    if (door && side > 0) DoorGround(context, opening, facing, o);
                }
            }
        }

        static bool Blocks(PoiPart part, PoiOpeningRecord opening, bool door, Shape shape, PoiRecord record)
        {
            if (record.Joined(part.group, opening.group)) return false;
            switch (part.role)
            {
                case PartRole.Floor:
                case PartRole.Glass:
                case PartRole.Light:
                case PartRole.Ground:
                case PartRole.Foundation:
                    return false;
                case PartRole.Decor:
                    return !door;
                case PartRole.Vegetation:
                    return shape.max.y > opening.bottom + 0.5f && door;
                case PartRole.Door:
                    return !record.Joined(part.group, opening.group);
                case PartRole.Structure:
                case PartRole.Roof:
                    return !record.Joined(part.group, opening.group);
                default:
                    return true;
            }
        }

        static void DoorGround(Context context, PoiOpeningRecord opening, Quaternion facing, int index)
        {
            TerrainGenerator terrain = context.terrain;
            Vector3 right = facing * Vector3.right;
            float threshold = opening.bottom;
            float highest = float.MinValue;
            float lowestNear = float.MaxValue;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Vector3 point = opening.center + right * (i * opening.width * 0.35f) + opening.outward * (opening.thickness * 0.5f + 0.25f + j * 0.45f);
                    float ground = terrain.GetHeight(point.x, point.z);
                    highest = Mathf.Max(highest, ground);
                    if (j == 0) lowestNear = Mathf.Min(lowestNear, Mathf.Max(ground, WalkableTop(context, point, threshold)));
                }
            }
            if (highest > threshold + 0.08f && Once(context, 5, index, index)) Add(context, "door", "terreno acima da soleira", opening.center, highest - threshold);
            if (lowestNear < threshold - 0.45f && Once(context, 6, index, index)) Add(context, "door", "degrau alto sem escada", opening.center, threshold - lowestNear);
        }

        static float WalkableTop(Context context, Vector3 point, float threshold)
        {
            float best = float.MinValue;
            var found = new List<int>();
            var seen = new HashSet<int>();
            Candidates(context, point - new Vector3(0.05f, 3f, 0.05f), point + new Vector3(0.05f, 3f, 0.05f), found, seen);
            for (int k = 0; k < found.Count; k++)
            {
                PoiPart part = context.record.parts[found[k]];
                if (part.role == PartRole.Collider || part.role == PartRole.Glass || part.role == PartRole.Light) continue;
                Shape shape = context.shapes[found[k]];
                if (shape.max.y > threshold + 0.25f) continue;
                if (!Inside2(shape, point)) continue;
                best = Mathf.Max(best, shape.max.y);
            }
            return best;
        }

        static bool Inside2(Shape shape, Vector3 point)
        {
            Vector3 delta = point - shape.center;
            if (shape.kind != PartShape.Box)
            {
                float radius = Mathf.Max(shape.half.x, shape.half.z);
                return delta.x * delta.x + delta.z * delta.z <= radius * radius;
            }
            if (!shape.upright) return point.x >= shape.min.x && point.x <= shape.max.x && point.z >= shape.min.z && point.z <= shape.max.z;
            return Mathf.Abs(Vector3.Dot(delta, shape.x)) <= shape.half.x && Mathf.Abs(Vector3.Dot(delta, shape.z)) <= shape.half.z;
        }

        static void Reachability(Context context, PoiGenerator pois)
        {
            PoiRecord record = context.record;
            var groupsWithRooms = new List<int>();
            for (int i = 0; i < record.rooms.Count; i++)
            {
                if (!groupsWithRooms.Contains(record.rooms[i].group)) groupsWithRooms.Add(record.rooms[i].group);
            }
            for (int g = 0; g < groupsWithRooms.Count; g++) ReachBuilding(context, pois, groupsWithRooms[g]);
        }

        static void ReachBuilding(Context context, PoiGenerator pois, int group)
        {
            PoiRecord record = context.record;
            TerrainGenerator terrain = context.terrain;
            var rooms = new List<PoiRoomRecord>();
            for (int i = 0; i < record.rooms.Count; i++)
            {
                if (record.rooms[i].group == group) rooms.Add(record.rooms[i]);
            }
            Quaternion rotation = rooms[0].rotation;
            Quaternion inverse = Quaternion.Inverse(rotation);
            Vector3 pivot = rooms[0].center;
            float floor = rooms[0].center.y;
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < rooms.Count; i++)
            {
                Vector3 local = inverse * (rooms[i].center - pivot);
                min = Vector2.Min(min, new Vector2(local.x - rooms[i].half.x, local.z - rooms[i].half.y));
                max = Vector2.Max(max, new Vector2(local.x + rooms[i].half.x, local.z + rooms[i].half.y));
            }
            const float step = 0.2f;
            int width = Mathf.Max(1, Mathf.CeilToInt((max.x - min.x) / step));
            int depth = Mathf.Max(1, Mathf.CeilToInt((max.y - min.y) / step));
            if (width * depth > 250000) return;
            var inside = new bool[width * depth];
            var blocked = new bool[width * depth];
            for (int j = 0; j < depth; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    var local = new Vector3(min.x + (i + 0.5f) * step, 0f, min.y + (j + 0.5f) * step);
                    Vector3 world = pivot + rotation * local;
                    for (int r = 0; r < rooms.Count; r++)
                    {
                        Vector3 roomLocal = inverse * (world - rooms[r].center);
                        if (Mathf.Abs(roomLocal.x) <= rooms[r].half.x - 0.05f && Mathf.Abs(roomLocal.z) <= rooms[r].half.y - 0.05f) inside[j * width + i] = true;
                    }
                    if (inside[j * width + i] && terrain.GetHeight(world.x, world.z) > floor - 0.03f && Once(context, 9, group, j * width + i)) Add(context, "terrainFloor", record.GroupName(group), world, terrain.GetHeight(world.x, world.z) - floor);
                }
            }
            const float radius = 0.33f;
            Vector3 worldMin = pivot + rotation * new Vector3(min.x, 0f, min.y);
            Vector3 worldMax = pivot + rotation * new Vector3(max.x, 0f, max.y);
            Vector3 boxMin = Vector3.Min(worldMin, worldMax) - new Vector3(max.x - min.x, 0f, max.y - min.y) - Vector3.one;
            Vector3 boxMax = Vector3.Max(worldMin, worldMax) + new Vector3(max.x - min.x, 0f, max.y - min.y) + Vector3.one;
            boxMin.y = floor + 0.45f;
            boxMax.y = floor + 1.75f;
            var found = new List<int>();
            var seen = new HashSet<int>();
            Candidates(context, boxMin, boxMax, found, seen);
            for (int k = 0; k < found.Count; k++)
            {
                PoiPart part = record.parts[found[k]];
                if (part.role == PartRole.Floor || part.role == PartRole.Glass || part.role == PartRole.Light || part.role == PartRole.Decor || part.role == PartRole.Ground || part.role == PartRole.Vegetation) continue;
                Shape shape = context.shapes[found[k]];
                if (shape.max.y < floor + 0.45f || shape.min.y > floor + 1.75f) continue;
                Mark(blocked, width, depth, min, step, pivot, inverse, shape, radius);
            }
            var reached = new bool[width * depth];
            var queue = new Queue<int>();
            for (int o = 0; o < record.openings.Count; o++)
            {
                PoiOpeningRecord opening = record.openings[o];
                if (opening.kind != OpeningKind.Door && opening.kind != OpeningKind.Passage) continue;
                for (int s = 0; s <= 6; s++)
                {
                    Vector3 point = opening.center - opening.outward * (opening.thickness * 0.5f + 0.1f + s * 0.1f);
                    Vector3 local = inverse * (point - pivot);
                    int i = Mathf.FloorToInt((local.x - min.x) / step);
                    int j = Mathf.FloorToInt((local.z - min.y) / step);
                    if (i < 0 || j < 0 || i >= width || j >= depth) continue;
                    int cell = j * width + i;
                    if (!inside[cell] || blocked[cell] || reached[cell]) continue;
                    if (Mathf.Abs(opening.bottom - floor) > 0.5f) continue;
                    reached[cell] = true;
                    queue.Enqueue(cell);
                }
            }
            int free = 0;
            for (int c = 0; c < inside.Length; c++)
            {
                if (inside[c] && !blocked[c]) free++;
            }
            if (queue.Count == 0)
            {
                if (free > 0) Add(context, "unreachable", record.GroupName(group) + " sem porta alcançável", pivot, free * step * step);
                return;
            }
            while (queue.Count > 0)
            {
                int cell = queue.Dequeue();
                int i = cell % width;
                int j = cell / width;
                for (int n = 0; n < 4; n++)
                {
                    int ni = i + (n == 0 ? 1 : n == 1 ? -1 : 0);
                    int nj = j + (n == 2 ? 1 : n == 3 ? -1 : 0);
                    if (ni < 0 || nj < 0 || ni >= width || nj >= depth) continue;
                    int next = nj * width + ni;
                    if (!inside[next] || blocked[next] || reached[next]) continue;
                    reached[next] = true;
                    queue.Enqueue(next);
                }
            }
            int lost = 0;
            Vector3 lostSum = Vector3.zero;
            for (int c = 0; c < inside.Length; c++)
            {
                if (!inside[c] || blocked[c] || reached[c]) continue;
                lost++;
                lostSum += pivot + rotation * new Vector3(min.x + (c % width + 0.5f) * step, 0f, min.y + (c / width + 0.5f) * step);
            }
            if (lost >= 10) Add(context, "unreachable", record.GroupName(group) + " piso isolado" + Ascii(inside, blocked, reached, width, depth, -1), lostSum / lost, lost * step * step);
            IReadOnlyList<PoiCrateSpot> spots = pois.crateSpots;
            for (int s = 0; s < spots.Count; s++)
            {
                if (spots[s].poiIndex != record.poiIndex) continue;
                Vector3 local = inverse * (spots[s].position - pivot);
                if (local.x < min.x || local.x > max.x || local.z < min.y || local.z > max.y) continue;
                if (Mathf.Abs(spots[s].position.y - floor) > 0.6f) continue;
                bool ok = false;
                for (int c = 0; c < reached.Length && !ok; c++)
                {
                    if (!reached[c]) continue;
                    float x = min.x + (c % width + 0.5f) * step - local.x;
                    float z = min.y + (c / width + 0.5f) * step - local.z;
                    ok = x * x + z * z < 1.6f * 1.6f;
                }
                if (!ok)
                {
                    int mark = Mathf.Clamp(Mathf.FloorToInt((local.x - min.x) / step), 0, width - 1) + Mathf.Clamp(Mathf.FloorToInt((local.z - min.y) / step), 0, depth - 1) * width;
                    Add(context, "crate", record.GroupName(group) + " caixa inalcançável" + Ascii(inside, blocked, reached, width, depth, mark), spots[s].position, 0f);
                }
            }
        }

        static int asciiBudget = 6;

        static string Ascii(bool[] inside, bool[] blocked, bool[] reached, int width, int depth, int mark)
        {
            if (asciiBudget <= 0) return string.Empty;
            asciiBudget--;
            var builder = new StringBuilder();
            for (int j = depth - 1; j >= 0; j--)
            {
                builder.Append("\n      ");
                for (int i = 0; i < width; i++)
                {
                    int c = j * width + i;
                    builder.Append(c == mark ? 'X' : !inside[c] ? ' ' : blocked[c] ? '#' : reached[c] ? '.' : 'o');
                }
            }
            return builder.ToString();
        }

        static void Mark(
            bool[] blocked,
            int width,
            int depth,
            Vector2 min,
            float step,
            Vector3 pivot,
            Quaternion inverse,
            Shape shape,
            float radius)
        {
            Vector3 center = inverse * (shape.center - pivot);
            Vector3 ax;
            Vector3 az;
            Vector2 half;
            if (shape.kind != PartShape.Box)
            {
                float r = Mathf.Max(shape.half.x, shape.half.z);
                ax = Vector3.right;
                az = Vector3.forward;
                half = new Vector2(r, r);
            }
            else if (shape.upright)
            {
                ax = inverse * shape.x;
                az = inverse * shape.z;
                half = new Vector2(shape.half.x, shape.half.z);
            }
            else
            {
                Vector3 rx = inverse * shape.x;
                Vector3 ry = inverse * shape.y;
                Vector3 rz = inverse * shape.z;
                ax = Vector3.right;
                az = Vector3.forward;
                float hx = Mathf.Abs(rx.x) * shape.half.x + Mathf.Abs(ry.x) * shape.half.y + Mathf.Abs(rz.x) * shape.half.z;
                float hz = Mathf.Abs(rx.z) * shape.half.x + Mathf.Abs(ry.z) * shape.half.y + Mathf.Abs(rz.z) * shape.half.z;
                half = new Vector2(hx, hz);
            }
            float reach = Mathf.Max(half.x, half.y) * 1.42f + radius;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((center.x - reach - min.x) / step));
            int i1 = Mathf.Min(width - 1, Mathf.FloorToInt((center.x + reach - min.x) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((center.z - reach - min.y) / step));
            int j1 = Mathf.Min(depth - 1, Mathf.FloorToInt((center.z + reach - min.y) / step));
            for (int j = j0; j <= j1; j++)
            {
                for (int i = i0; i <= i1; i++)
                {
                    var delta = new Vector3(min.x + (i + 0.5f) * step - center.x, 0f, min.y + (j + 0.5f) * step - center.z);
                    float dx = Mathf.Max(0f, Mathf.Abs(Vector3.Dot(delta, ax)) - half.x);
                    float dz = Mathf.Max(0f, Mathf.Abs(Vector3.Dot(delta, az)) - half.y);
                    if (dx * dx + dz * dz < radius * radius) blocked[j * width + i] = true;
                }
            }
        }

        static List<Shape> CollectNodes(TerrainGenerator terrain)
        {
            var nodes = new List<Shape>();
            if (terrain.propsRoot == null) return nodes;
            Collider[] colliders = terrain.propsRoot.GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider collider = colliders[i];
                if (collider == null || collider.isTrigger || !collider.enabled) continue;
                Bounds bounds = collider.bounds;
                float radius;
                if (collider is CapsuleCollider capsule)
                {
                    Vector3 scale = capsule.transform.lossyScale;
                    radius = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
                }
                else
                {
                    radius = Mathf.Min(bounds.extents.x, bounds.extents.z) * 0.72f;
                }
                var shape = new Shape { center = bounds.center, half = new Vector3(radius, bounds.extents.y, radius), kind = PartShape.Prism, x = Vector3.right, y = Vector3.up, z = Vector3.forward, upright = true };
                shape.min = new Vector3(bounds.center.x - radius, bounds.min.y, bounds.center.z - radius);
                shape.max = new Vector3(bounds.center.x + radius, bounds.max.y, bounds.center.z + radius);
                nodes.Add(shape);
            }
            return nodes;
        }

        static void Trees(Context context, List<Shape> nodes)
        {
            PoiRecord record = context.record;
            var found = new List<int>();
            var seen = new HashSet<int>();
            for (int n = 0; n < nodes.Count; n++)
            {
                Shape node = nodes[n];
                Candidates(context, node.min, node.max, found, seen);
                for (int k = 0; k < found.Count; k++)
                {
                    PoiPart part = record.parts[found[k]];
                    if (part.role == PartRole.Collider || part.role == PartRole.Light || part.role == PartRole.Glass || part.role == PartRole.Vegetation || part.role == PartRole.Ground) continue;
                    float depth = Penetration(node, context.shapes[found[k]], 0.78f);
                    if (depth <= 0.03f) continue;
                    if (!Once(context, 7, n, part.group)) continue;
                    Add(context, "tree", "recurso x " + Describe(context, found[k]), node.center, depth);
                }
            }
        }

        static void Buried(Context context)
        {
            PoiRecord record = context.record;
            TerrainGenerator terrain = context.terrain;
            for (int i = 0; i < record.parts.Count; i++)
            {
                PoiPart part = record.parts[i];
                switch (part.role)
                {
                    case PartRole.Foundation:
                    case PartRole.Embedded:
                    case PartRole.Ground:
                    case PartRole.Floor:
                    case PartRole.Floating:
                    case PartRole.Vegetation:
                    case PartRole.Collider:
                    case PartRole.Glass:
                        continue;
                }
                Shape shape = context.shapes[i];
                float ground = terrain.GetHeight(shape.center.x, shape.center.z);
                float height = shape.max.y - shape.min.y;
                bool full = shape.max.y < ground + 0.02f;
                bool partial = height > 0.1f && ground - shape.min.y > height * 0.4f;
                if (!full && !partial) continue;
                if (!Once(context, 8, part.group, part.group)) continue;
                Add(context, "buried", (full ? "enterrado " : "meio enterrado ") + Describe(context, i), shape.center, ground - shape.min.y);
            }
        }

        static void ZFighting(Context context)
        {
            PoiRecord record = context.record;
            var tris = new List<Tri>();
            var lookup = SwatchLookup();
            Vector3 pivot = record.parts.Count > 0 ? record.parts[0].center : Vector3.zero;
            Collect(record, record.opaque, false, tris, lookup, pivot);
            Collect(record, record.glow, true, tris, lookup, pivot);
            var buckets = new Dictionary<long, List<int>>();
            for (int i = 0; i < tris.Count; i++)
            {
                Vector3 n = tris[i].normal;
                long key = ((long)Mathf.RoundToInt(n.x * 40f) + 64) * 1000000L + ((long)Mathf.RoundToInt(n.y * 40f) + 64) * 1000L + Mathf.RoundToInt(n.z * 40f) + 64;
                if (!buckets.TryGetValue(key, out List<int> list))
                {
                    list = new List<int>();
                    buckets[key] = list;
                }
                list.Add(i);
            }
            float cosLimit = Mathf.Cos(1.5f * Mathf.Deg2Rad);
            var clipA = new List<Vector2>(12);
            var clipB = new List<Vector2>(12);
            var squares = new Dictionary<long, List<int>>();
            const float squareSize = 1.5f;
            foreach (KeyValuePair<long, List<int>> bucket in buckets)
            {
                List<int> list = bucket.Value;
                list.Sort((x, y) => tris[x].offset.CompareTo(tris[y].offset));
                Vector3 normal = tris[list[0]].normal;
                Vector3 u = Vector3.Cross(normal, Mathf.Abs(normal.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
                Vector3 v = Vector3.Cross(normal, u);
                squares.Clear();
                for (int i = 0; i < list.Count; i++)
                {
                    Tri tri = tris[list[i]];
                    int x1 = Mathf.FloorToInt(tri.max.x / squareSize);
                    int y1 = Mathf.FloorToInt(tri.max.y / squareSize);
                    for (int cy = Mathf.FloorToInt(tri.min.y / squareSize); cy <= y1; cy++)
                    {
                        for (int cx = Mathf.FloorToInt(tri.min.x / squareSize); cx <= x1; cx++)
                        {
                            long square = Key(cx, cy);
                            if (!squares.TryGetValue(square, out List<int> members)) squares[square] = members = new List<int>();
                            members.Add(list[i]);
                        }
                    }
                }
                foreach (KeyValuePair<long, List<int>> square in squares)
                {
                    List<int> members = square.Value;
                    for (int i = 0; i < members.Count; i++)
                    {
                        Tri a = tris[members[i]];
                        for (int j = i + 1; j < members.Count; j++)
                        {
                            Tri b = tris[members[j]];
                            if (b.offset - a.offset > 0.2f) break;
                            if (a.swatch == b.swatch && a.glow == b.glow) continue;
                            if (a.part == b.part && a.part >= 0) continue;
                            if (a.max.x < b.min.x || b.max.x < a.min.x || a.max.y < b.min.y || b.max.y < a.min.y) continue;
                            if (Key(Mathf.FloorToInt(Mathf.Max(a.min.x, b.min.x) / squareSize), Mathf.FloorToInt(Mathf.Max(a.min.y, b.min.y) / squareSize)) != square.Key) continue;
                            if (Vector3.Dot(a.normal, b.normal) < cosLimit) continue;
                            float separation = Mathf.Abs(Vector3.Dot(a.normal, (b.a + b.b + b.c) / 3f - a.a));
                            float limit = a.area >= 1.2f && b.area >= 1.2f && !Interior(context.record, (a.a + a.b + a.c) / 3f + pivot) ? 0.08f : 0.03f;
                            if (a.part >= 0 && b.part >= 0 && record.parts[a.part].role == PartRole.Vegetation && record.parts[b.part].role == PartRole.Vegetation) limit = 0.015f;
                            if (Mathf.Min(a.area, b.area) < 1.2f && SameObject(record, a.part, b.part)) limit = 0.005f;
                            if (separation >= limit - 0.0015f) continue;
                            if (a.normal.y < -0.9f && b.normal.y < -0.9f && Bottom(context, a, pivot) && Bottom(context, b, pivot)) continue;
                            float area = OverlapArea(a, b, u, v, clipA, clipB);
                            if (area < 0.002f) continue;
                            if (!Once(context, 0, a.part, b.part)) continue;
                            Add(context, "zfight", Describe(context, a.part) + " | " + Describe(context, b.part) + " sep=" + separation.ToString("F3") + " n=" + a.normal.ToString("F2") + " A=" + Where(context, a.part) + " B=" + Where(context, b.part), (a.a + a.b + a.c) / 3f + pivot, area);
                        }
                    }
                }
            }
            TerrainGenerator terrain = context.terrain;
            for (int i = 0; i < tris.Count; i++)
            {
                Tri t = tris[i];
                if (t.normal.y < 0.97f || t.area < 0.004f) continue;
                float limit = t.area >= 1.2f ? 0.08f : 0.03f;
                Vector3 centroid = (t.a + t.b + t.c) / 3f + pivot;
                if (!NearTerrain(terrain, t.a + pivot, limit) || !NearTerrain(terrain, t.b + pivot, limit) || !NearTerrain(terrain, t.c + pivot, limit) || !NearTerrain(terrain, centroid, limit)) continue;
                if (!Once(context, 10, t.part, t.part)) continue;
                Add(context, "zfight", Describe(context, t.part) + " | terreno", centroid, t.area);
            }
        }

        static bool SameObject(PoiRecord record, int a, int b) => a >= 0 && b >= 0 && record.parts[a].group >= 0 && record.Joined(record.parts[a].group, record.parts[b].group);

        static bool Bottom(Context context, Tri tri, Vector3 pivot)
        {
            if (tri.part < 0) return false;
            float y = (tri.a.y + tri.b.y + tri.c.y) / 3f + pivot.y;
            return y < context.shapes[tri.part].min.y + 0.012f;
        }

        static bool Interior(PoiRecord record, Vector3 point)
        {
            for (int i = 0; i < record.rooms.Count; i++)
            {
                PoiRoomRecord room = record.rooms[i];
                Vector3 local = Quaternion.Inverse(room.rotation) * (point - room.center);
                if (local.y < -0.5f || local.y > 6f) continue;
                if (Mathf.Abs(local.x) <= room.half.x + 0.05f && Mathf.Abs(local.z) <= room.half.y + 0.05f) return true;
            }
            return false;
        }

        static bool NearTerrain(TerrainGenerator terrain, Vector3 point, float limit) => Mathf.Abs(point.y - terrain.GetHeight(point.x, point.z)) < limit;

        static Dictionary<int, Swatch> lookupCache;

        static Dictionary<int, Swatch> SwatchLookup()
        {
            if (lookupCache != null && lookupCache.Count == Palette.count) return lookupCache;
            lookupCache = new Dictionary<int, Swatch>();
            for (int i = 0; i < Palette.count; i++)
            {
                Vector2 uv = Palette.Uv((Swatch)i);
                lookupCache[UvKey(uv)] = (Swatch)i;
            }
            return lookupCache;
        }

        static int UvKey(Vector2 uv) => Mathf.RoundToInt(uv.x * 2048f) * 65536 + Mathf.RoundToInt(uv.y * 2048f);

        static void Collect(PoiRecord record, Mesh mesh, bool glow, List<Tri> tris, Dictionary<int, Swatch> lookup, Vector3 pivot)
        {
            if (mesh == null) return;
            Vector3[] vertices = mesh.vertices;
            Vector2[] uvs = mesh.uv;
            int[] indices = mesh.triangles;
            int count = indices.Length / 3;
            var owner = new int[count];
            for (int i = 0; i < count; i++) owner[i] = -1;
            for (int p = 0; p < record.parts.Count; p++)
            {
                PoiPart part = record.parts[p];
                if (part.glow != glow || part.role == PartRole.Collider) continue;
                for (int t = part.triangleStart; t < part.triangleStart + part.triangleCount && t < count; t++) owner[t] = p;
            }
            for (int i = 0; i < count; i++)
            {
                Vector3 a = vertices[indices[i * 3]] - pivot;
                Vector3 b = vertices[indices[i * 3 + 1]] - pivot;
                Vector3 c = vertices[indices[i * 3 + 2]] - pivot;
                Vector3 cross = Vector3.Cross(b - a, c - a);
                float length = cross.magnitude;
                if (length < 1e-6f) continue;
                Vector3 normal = cross / length;
                lookup.TryGetValue(UvKey(uvs[indices[i * 3]]), out Swatch swatch);
                var tri = new Tri { a = a, b = b, c = c, normal = normal, offset = Vector3.Dot(normal, a), area = length * 0.5f, swatch = swatch, part = owner[i], glow = glow };
                Vector3 u = Vector3.Cross(normal, Mathf.Abs(normal.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
                Vector3 v = Vector3.Cross(normal, u);
                var pa = new Vector2(Vector3.Dot(a, u), Vector3.Dot(a, v));
                var pb = new Vector2(Vector3.Dot(b, u), Vector3.Dot(b, v));
                var pc = new Vector2(Vector3.Dot(c, u), Vector3.Dot(c, v));
                tri.min = Vector2.Min(pa, Vector2.Min(pb, pc));
                tri.max = Vector2.Max(pa, Vector2.Max(pb, pc));
                tris.Add(tri);
            }
        }

        static float OverlapArea(Tri a, Tri b, Vector3 u, Vector3 v, List<Vector2> subject, List<Vector2> output)
        {
            subject.Clear();
            subject.Add(new Vector2(Vector3.Dot(a.a, u), Vector3.Dot(a.a, v)));
            subject.Add(new Vector2(Vector3.Dot(a.b, u), Vector3.Dot(a.b, v)));
            subject.Add(new Vector2(Vector3.Dot(a.c, u), Vector3.Dot(a.c, v)));
            var clip = new[] { new Vector2(Vector3.Dot(b.a, u), Vector3.Dot(b.a, v)), new Vector2(Vector3.Dot(b.b, u), Vector3.Dot(b.b, v)), new Vector2(Vector3.Dot(b.c, u), Vector3.Dot(b.c, v)) };
            if (Signed(clip[0], clip[1], clip[2]) < 0f)
            {
                Vector2 swap = clip[1];
                clip[1] = clip[2];
                clip[2] = swap;
            }
            for (int e = 0; e < 3 && subject.Count > 0; e++)
            {
                Vector2 p0 = clip[e];
                Vector2 p1 = clip[(e + 1) % 3];
                output.Clear();
                for (int i = 0; i < subject.Count; i++)
                {
                    Vector2 current = subject[i];
                    Vector2 previous = subject[(i + subject.Count - 1) % subject.Count];
                    bool currentIn = Signed(p0, p1, current) >= 0f;
                    bool previousIn = Signed(p0, p1, previous) >= 0f;
                    if (currentIn)
                    {
                        if (!previousIn) output.Add(Intersect(previous, current, p0, p1));
                        output.Add(current);
                    }
                    else if (previousIn)
                    {
                        output.Add(Intersect(previous, current, p0, p1));
                    }
                }
                subject.Clear();
                subject.AddRange(output);
            }
            float area = 0f;
            for (int i = 0; i < subject.Count; i++)
            {
                Vector2 p = subject[i];
                Vector2 q = subject[(i + 1) % subject.Count];
                area += p.x * q.y - q.x * p.y;
            }
            return Mathf.Abs(area) * 0.5f;
        }

        static float Signed(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        static Vector2 Intersect(Vector2 a, Vector2 b, Vector2 p, Vector2 q)
        {
            float da = Signed(p, q, a);
            float db = Signed(p, q, b);
            float t = da / (da - db);
            return a + (b - a) * t;
        }
    }
}
