using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public static partial class PoiValidator
    {
        const int insideRays = 36000;
        const int outsideRays = 24000;
        const float shellMargin = 0.13f;

        struct Facet
        {
            public Vector3 a;
            public Vector3 ab;
            public Vector3 ac;
            public Vector3 normal;
            public Vector3 min;
            public Vector3 max;
            public int part;
        }

        struct Node
        {
            public Vector3 min;
            public Vector3 max;
            public int first;
            public int count;
            public int right;
        }

        sealed class Shell
        {
            public Facet[] facets;
            public readonly List<Node> nodes = new List<Node>();
            public readonly List<PoiRoomRecord> rooms = new List<PoiRoomRecord>();
            public readonly List<PoiShellRecord> boxes = new List<PoiShellRecord>();
            public readonly List<PoiOpeningRecord> openings = new List<PoiOpeningRecord>();
        }

        struct Leak
        {
            public Vector3 point;
            public Vector3 origin;
            public int part;
            public bool missing;
        }

        static void Watertight(Context context)
        {
            PoiRecord record = context.record;
            var roots = new List<int>();
            for (int i = 0; i < record.rooms.Count; i++)
            {
                int root = record.Root(record.rooms[i].group);
                if (!roots.Contains(root)) roots.Add(root);
            }
            if (roots.Count == 0 || record.opaque == null) return;
            Vector3[] vertices = record.opaque.vertices;
            int[] indices = record.opaque.triangles;
            for (int r = 0; r < roots.Count; r++)
            {
                Shell shell = Gather(record, roots[r], vertices, indices);
                if (shell.facets.Length > 0) Probe(context, shell, record.GroupName(roots[r]));
            }
        }

        static Shell Gather(PoiRecord record, int root, Vector3[] vertices, int[] indices)
        {
            var shell = new Shell();
            for (int i = 0; i < record.rooms.Count; i++)
            {
                if (record.Root(record.rooms[i].group) == root) shell.rooms.Add(record.rooms[i]);
            }
            for (int i = 0; i < record.shells.Count; i++)
            {
                if (record.Root(record.shells[i].group) == root) shell.boxes.Add(record.shells[i]);
            }
            for (int i = 0; i < record.openings.Count; i++)
            {
                if (!record.openings[i].interior && record.Root(record.openings[i].group) == root) shell.openings.Add(record.openings[i]);
            }
            var facets = new List<Facet>();
            for (int p = 0; p < record.parts.Count; p++)
            {
                PoiPart part = record.parts[p];
                if (part.glow || part.role == PartRole.Collider || part.group < 0 || record.Root(part.group) != root) continue;
                for (int t = part.triangleStart; t < part.triangleStart + part.triangleCount; t++)
                {
                    Vector3 a = vertices[indices[t * 3]];
                    Vector3 b = vertices[indices[t * 3 + 1]];
                    Vector3 c = vertices[indices[t * 3 + 2]];
                    facets.Add(new Facet { a = a, ab = b - a, ac = c - a, normal = Vector3.Cross(b - a, c - a).normalized, min = Vector3.Min(a, Vector3.Min(b, c)), max = Vector3.Max(a, Vector3.Max(b, c)), part = p });
                }
            }
            shell.facets = facets.ToArray();
            if (shell.facets.Length > 0) Split(shell, 0, shell.facets.Length);
            return shell;
        }

        static int Split(Shell shell, int first, int count)
        {
            var node = new Node { min = Vector3.one * float.MaxValue, max = Vector3.one * float.MinValue, first = first, count = count, right = -1 };
            for (int i = first; i < first + count; i++)
            {
                node.min = Vector3.Min(node.min, shell.facets[i].min);
                node.max = Vector3.Max(node.max, shell.facets[i].max);
            }
            int index = shell.nodes.Count;
            shell.nodes.Add(node);
            if (count <= 6) return index;
            Vector3 size = node.max - node.min;
            int axis = size.x >= size.y && size.x >= size.z ? 0 : size.y >= size.z ? 1 : 2;
            System.Array.Sort(shell.facets, first, count, Comparer<Facet>.Create((x, y) => (x.min[axis] + x.max[axis]).CompareTo(y.min[axis] + y.max[axis])));
            int half = count / 2;
            Split(shell, first, half);
            node.right = Split(shell, first + half, count - half);
            node.count = 0;
            shell.nodes[index] = node;
            return index;
        }

        static void Trace(
            Shell shell,
            Vector3 origin,
            Vector3 direction,
            int[] stack,
            out float front,
            out int frontPart,
            out float back,
            out int backPart)
        {
            front = float.MaxValue;
            back = float.MaxValue;
            frontPart = -1;
            backPart = -1;
            var inverse = new Vector3(1f / Safe(direction.x), 1f / Safe(direction.y), 1f / Safe(direction.z));
            int depth = 0;
            stack[depth++] = 0;
            while (depth > 0)
            {
                int current = stack[--depth];
                Node node = shell.nodes[current];
                if (!Crosses(node, origin, inverse, front)) continue;
                if (node.count == 0)
                {
                    stack[depth++] = node.right;
                    stack[depth++] = current + 1;
                    continue;
                }
                for (int i = node.first; i < node.first + node.count; i++)
                {
                    Facet facet = shell.facets[i];
                    Vector3 p = Vector3.Cross(direction, facet.ac);
                    float determinant = Vector3.Dot(facet.ab, p);
                    if (Mathf.Abs(determinant) < 1e-9f) continue;
                    float scale = 1f / determinant;
                    Vector3 s = origin - facet.a;
                    float u = Vector3.Dot(s, p) * scale;
                    if (u < -0.0005f || u > 1.0005f) continue;
                    Vector3 q = Vector3.Cross(s, facet.ab);
                    float v = Vector3.Dot(direction, q) * scale;
                    if (v < -0.0005f || u + v > 1.0005f) continue;
                    float t = Vector3.Dot(facet.ac, q) * scale;
                    if (t < 0.001f) continue;
                    if (Vector3.Dot(direction, facet.normal) < 0f)
                    {
                        if (t >= front) continue;
                        front = t;
                        frontPart = facet.part;
                    }
                    else if (t < back && u > 0.004f && v > 0.004f && u + v < 0.996f)
                    {
                        back = t;
                        backPart = facet.part;
                    }
                }
            }
        }

        static float Safe(float value) => Mathf.Abs(value) < 1e-7f ? 1e-7f : value;

        static bool Crosses(Node node, Vector3 origin, Vector3 inverse, float limit)
        {
            float x0 = (node.min.x - origin.x) * inverse.x;
            float x1 = (node.max.x - origin.x) * inverse.x;
            float y0 = (node.min.y - origin.y) * inverse.y;
            float y1 = (node.max.y - origin.y) * inverse.y;
            float z0 = (node.min.z - origin.z) * inverse.z;
            float z1 = (node.max.z - origin.z) * inverse.z;
            float near = Mathf.Max(Mathf.Max(Mathf.Min(x0, x1), Mathf.Min(y0, y1)), Mathf.Min(z0, z1));
            float far = Mathf.Min(Mathf.Min(Mathf.Max(x0, x1), Mathf.Max(y0, y1)), Mathf.Max(z0, z1));
            return far + 0.001f >= Mathf.Max(near, 0f) && near <= limit;
        }

        static void Probe(Context context, Shell shell, string name)
        {
            var leaks = new List<Leak>();
            for (int r = 0; r < shell.rooms.Count; r++)
            {
                PoiRoomRecord room = shell.rooms[r];
                int seed = 7919 * (r + 1);
                Parallel.For(0, 24, worker =>
                {
                    var random = new System.Random(seed + worker * 104729);
                    var stack = new int[128];
                    int rays = insideRays / 24;
                    for (int i = 0; i < rays; i++)
                    {
                        var local = new Vector3(Mathf.Lerp(-room.half.x + 0.25f, room.half.x - 0.25f, Unit(random)), Mathf.Lerp(0.3f, 1.9f, Unit(random)), Mathf.Lerp(-room.half.y + 0.25f, room.half.y - 0.25f, Unit(random)));
                        Vector3 origin = room.center + room.rotation * local;
                        Vector3 direction = Sphere(random);
                        Trace(shell, origin, direction, stack, out float front, out int frontPart, out float back, out int backPart);
                        if (front < float.MaxValue && InsideShell(shell, origin + direction * front)) continue;
                        if (ThroughOpening(shell, origin, direction)) continue;
                        Vector3 exit = origin + direction * Exit(shell, origin, direction);
                        lock (leaks) leaks.Add(new Leak { point = exit, origin = origin, part = frontPart });
                    }
                });
            }
            Vector3 middle = Vector3.zero;
            for (int s = 0; s < shell.boxes.Count; s++) middle += shell.boxes[s].center / shell.boxes.Count;
            float around = 0f;
            for (int s = 0; s < shell.boxes.Count; s++) around = Mathf.Max(around, Vector3.Distance(middle, shell.boxes[s].center) + shell.boxes[s].half.magnitude);
            for (int s = 0; s < shell.boxes.Count; s++)
            {
                PoiShellRecord box = shell.boxes[s];
                int seed = 15485863 * (s + 1);
                Parallel.For(0, 24, worker =>
                {
                    var random = new System.Random(seed + worker * 104729);
                    var stack = new int[128];
                    int rays = outsideRays / 24;
                    float reach = around + 4f;
                    for (int i = 0; i < rays; i++)
                    {
                        float angle = Unit(random) * Mathf.PI * 2f;
                        Vector3 origin = middle + new Vector3(Mathf.Cos(angle) * reach, Mathf.Lerp(0.6f, 6f, Unit(random)), Mathf.Sin(angle) * reach);
                        var local = new Vector3(Mathf.Lerp(-box.half.x, box.half.x, Unit(random)), Mathf.Lerp(0f, box.top - box.center.y, Unit(random)), Mathf.Lerp(-box.half.y, box.half.y, Unit(random)));
                        Vector3 direction = (box.center + box.rotation * local - origin).normalized;
                        Trace(shell, origin, direction, stack, out float front, out int frontPart, out float back, out int backPart);
                        if (back >= float.MaxValue || back > front - 0.012f || ThroughOpening(shell, origin, direction)) continue;
                        lock (leaks) leaks.Add(new Leak { point = origin + direction * back, origin = origin, part = backPart, missing = true });
                    }
                });
            }
            if (leaks.Count == 0) return;
            leaks.Sort((x, y) => x.point.x != y.point.x ? x.point.x.CompareTo(y.point.x) : x.point.z.CompareTo(y.point.z));
            var cells = new Dictionary<Vector4, int>();
            var order = new List<Vector4>();
            var sample = new Dictionary<Vector4, Leak>();
            for (int i = 0; i < leaks.Count; i++)
            {
                Vector3 local = Quaternion.Inverse(shell.rooms[0].rotation) * (leaks[i].point - shell.rooms[0].center);
                var key = new Vector4(Mathf.Round(local.x), Mathf.Round(local.y), Mathf.Round(local.z), leaks[i].missing ? 1f : 0f);
                if (!cells.TryGetValue(key, out int count))
                {
                    order.Add(key);
                    sample[key] = leaks[i];
                }
                cells[key] = count + 1;
            }
            for (int i = 0; i < order.Count; i++)
            {
                Leak leak = sample[order[i]];
                Vector3 local = Quaternion.Inverse(shell.rooms[0].rotation) * (leak.point - shell.rooms[0].center);
                Vector3 from = Quaternion.Inverse(shell.rooms[0].rotation) * (leak.origin - shell.rooms[0].center);
                Add(context, leak.missing ? "hole" : "gap", name + " local=" + local.ToString("F2") + " de=" + from.ToString("F2") + " sala=" + shell.rooms[0].half.ToString("F2") + " " + Describe(context, leak.part), leak.point, cells[order[i]]);
            }
        }

        static float Unit(System.Random random) => (float)random.NextDouble();

        static Vector3 Sphere(System.Random random)
        {
            float z = Unit(random) * 2f - 1f;
            float angle = Unit(random) * Mathf.PI * 2f;
            float radius = Mathf.Sqrt(Mathf.Max(0f, 1f - z * z));
            return new Vector3(radius * Mathf.Cos(angle), z, radius * Mathf.Sin(angle));
        }

        static bool InsideShell(Shell shell, Vector3 point)
        {
            for (int i = 0; i < shell.boxes.Count; i++)
            {
                Vector3 local = Quaternion.Inverse(shell.boxes[i].rotation) * (point - shell.boxes[i].center);
                if (Mathf.Abs(local.x) <= shell.boxes[i].half.x + shellMargin && Mathf.Abs(local.z) <= shell.boxes[i].half.y + shellMargin) return true;
            }
            for (int i = 0; shell.boxes.Count == 0 && i < shell.rooms.Count; i++)
            {
                Vector3 local = Quaternion.Inverse(shell.rooms[i].rotation) * (point - shell.rooms[i].center);
                if (Mathf.Abs(local.x) <= shell.rooms[i].half.x + 0.45f && Mathf.Abs(local.z) <= shell.rooms[i].half.y + 0.45f) return true;
            }
            return false;
        }

        static float Exit(Shell shell, Vector3 origin, Vector3 direction)
        {
            for (float t = 0.1f; t < 30f; t += 0.05f)
            {
                if (!InsideShell(shell, origin + direction * t)) return t;
            }
            return 30f;
        }

        static bool ThroughOpening(Shell shell, Vector3 origin, Vector3 direction)
        {
            for (int i = 0; i < shell.openings.Count; i++)
            {
                PoiOpeningRecord opening = shell.openings[i];
                float along = Vector3.Dot(direction, opening.outward);
                if (Mathf.Abs(along) < 1e-5f) continue;
                Vector3 right = Vector3.Cross(Vector3.up, opening.outward);
                for (int face = -1; face <= 1; face++)
                {
                    Vector3 plane = opening.center + opening.outward * (face * (opening.thickness * 0.5f + 0.03f));
                    float t = Vector3.Dot(plane - origin, opening.outward) / along;
                    if (t < 0f) continue;
                    Vector3 point = origin + direction * t;
                    if (Mathf.Abs(Vector3.Dot(point - opening.center, right)) <= opening.width * 0.5f + 0.02f && point.y >= opening.bottom - 0.02f && point.y <= opening.top + 0.02f) return true;
                }
            }
            return false;
        }

        static void DoorSwings(Context context, PoiGenerator pois)
        {
            PoiRecord record = context.record;
            var found = new List<int>();
            var seen = new HashSet<int>();
            for (int i = 0; i < pois.leaves.Count; i++)
            {
                PoiDoorLeaf leaf = pois.leaves[i];
                PoiDoorway doorway = pois.doorways[leaf.doorway];
                if (doorway.poiIndex != record.poiIndex) continue;
                for (int step = 0; step <= 6; step++)
                {
                    float angle = PoiDoors.openAngle * step / 6f;
                    Quaternion turned = PoiDoors.Turned(leaf, angle);
                    Vector3 center = leaf.hinge + turned * PoiDoors.LeafCenter(leaf);
                    Shape swing = ShapeOf(new PoiPart { center = center, rotation = turned, half = new Vector3(leaf.width * 0.5f - 0.002f, leaf.height * 0.5f - 0.002f, PoiDoors.thickness * 0.5f), shape = PartShape.Box });
                    Candidates(context, swing.min, swing.max, found, seen);
                    for (int k = 0; k < found.Count; k++)
                    {
                        PoiPart part = record.parts[found[k]];
                        if (part.role == PartRole.Light || part.role == PartRole.Collider) continue;
                        float depth = Penetration(swing, context.shapes[found[k]], 0.9f);
                        if (depth <= 0.006f || !Once(context, 11, i, found[k])) continue;
                        Add(context, "doorSwing", "folha a " + angle.ToString("F0") + " graus x " + Describe(context, found[k]) + " P=" + Where(context, found[k]), center, depth);
                    }
                }
            }
        }
    }
}
