using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AbismoMatter
    {
        const float wallTouch = 0.025f;
        const float narrowPanel = 1.2f;
        const float curveJoin = 0.72f;

        struct Face
        {
            public int first;
            public int count;
            public Vector3 normal;
            public Vector3 across;
            public Vector3 along;
            public Vector2 low;
            public Vector2 high;
            public Vector2 paint;
            public Family family;
            public Layer layer;
            public float area;
            public bool flat;
            public bool step;
            public bool paved;
            public bool turned;
            public bool joined;
            public Vector2 shift;
        }

        static void Turn(ref Face face)
        {
            Vector3 held = face.across;
            face.across = face.along;
            face.along = -held;
            face.turned = !face.turned;
        }

        static bool Boards(Family family) => family == Family.Wood || family == Family.Painted || family == Family.Log || family == Family.WoodRoof;

        static int Root(int[] parent, int item)
        {
            while (parent[item] != item) item = parent[item] = parent[parent[item]];
            return item;
        }

        static void UniteWalls(List<Face> faces)
        {
            var planes = new Dictionary<(Vector3Int, Vector3Int, int, Vector2), List<int>>();
            for (int i = 0; i < faces.Count; i++)
            {
                Face face = faces[i];
                if (face.paved || (face.flat ? face.step || !Boards(face.family) : Mathf.Abs(face.normal.y) > 0.02f) || face.family == Family.Other || face.family == Family.Cloth) continue;
                var key = (Vector3Int.RoundToInt(face.normal * 50f), Vector3Int.RoundToInt((face.turned ? -face.along : face.across) * 50f), Mathf.RoundToInt(face.shift.x * 100f + 0.37f), face.paint);
                if (!planes.TryGetValue(key, out List<int> list)) planes.Add(key, list = new List<int>());
                list.Add(i);
            }
            var parent = new int[faces.Count];
            for (int i = 0; i < parent.Length; i++) parent[i] = i;
            var groups = new Dictionary<int, List<int>>();
            foreach (List<int> list in planes.Values)
            {
                if (list.Count < 2) continue;
                list.Sort((a, b) => faces[a].low.x != faces[b].low.x ? faces[a].low.x.CompareTo(faces[b].low.x) : a.CompareTo(b));
                for (int i = 0; i < list.Count; i++)
                {
                    Face one = faces[list[i]];
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        Face two = faces[list[j]];
                        if (two.low.x > one.high.x + wallTouch) break;
                        if (two.low.y > one.high.y + wallTouch || two.high.y < one.low.y - wallTouch) continue;
                        parent[Root(parent, list[j])] = Root(parent, list[i]);
                    }
                }
                groups.Clear();
                foreach (int item in list)
                {
                    int root = Root(parent, item);
                    if (!groups.TryGetValue(root, out List<int> group)) groups.Add(root, group = new List<int>());
                    group.Add(item);
                }
                foreach (List<int> group in groups.Values) if (group.Count > 1) Level(faces, group);
            }
        }

        static void Level(List<Face> faces, List<int> group)
        {
            Vector2 low = Vector2.positiveInfinity;
            Vector2 high = Vector2.negativeInfinity;
            int main = group[0];
            foreach (int item in group)
            {
                low = Vector2.Min(low, faces[item].low);
                high = Vector2.Max(high, faces[item].high);
                if (faces[item].area > faces[main].area) main = item;
            }
            Face largest = faces[main];
            Vector2 size = largest.high - largest.low;
            if (Mathf.Min(size.x, size.y) < 0.42f || largest.area < 0.6f) return;
            Vector2 span = high - low;
            bool turned = !largest.flat && span.y > span.x * 1.15f && span.x < narrowPanel;
            foreach (int item in group)
            {
                Face face = faces[item];
                face.layer = largest.layer;
                face.joined = true;
                face.shift = Vector2.zero;
                if (Boards(face.family) && turned != face.turned) Turn(ref face);
                faces[item] = face;
            }
        }

        static void UniteCurves(List<Face> faces, List<Vector3> points, List<int> triangles, bool mirrored)
        {
            var edges = new Dictionary<(Vector3Int, Vector3Int, Vector2), int>();
            var links = new Dictionary<int, List<(int, Vector3)>>();
            for (int i = 0; i < faces.Count; i++)
            {
                Face face = faces[i];
                if (!Boards(face.family) || face.paved || face.joined || face.count != 6 && face.area < 0.004f) continue;
                for (int t = 0; t < face.count; t += 3)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        Vector3 a = points[triangles[face.first + t + c]];
                        Vector3 b = points[triangles[face.first + t + (c + 1) % 3]];
                        if (mirrored) (a.x, b.x) = (-a.x, -b.x);
                        Vector3Int one = Vector3Int.RoundToInt(a * 1000f);
                        Vector3Int two = Vector3Int.RoundToInt(b * 1000f);
                        if (one == two) continue;
                        if (one.x > two.x || one.x == two.x && (one.y > two.y || one.y == two.y && one.z > two.z)) (one, two) = (two, one);
                        var key = (one, two, face.paint);
                        if (!edges.TryGetValue(key, out int other))
                        {
                            edges.Add(key, i);
                            continue;
                        }
                        if (other == i || Vector3.Dot(faces[other].normal, face.normal) < curveJoin) continue;
                        Vector3 middle = (a + b) * 0.5f;
                        Link(links, i, other, middle);
                        Link(links, other, i, middle);
                    }
                }
            }
            var seen = new HashSet<int>();
            var patch = new List<int>();
            for (int i = 0; i < faces.Count; i++)
            {
                if (!links.ContainsKey(i) || !seen.Add(i)) continue;
                patch.Clear();
                patch.Add(i);
                for (int at = 0; at < patch.Count; at++) foreach ((int next, Vector3 _) in links[patch[at]]) if (seen.Add(next)) patch.Add(next);
                if (patch.Count >= 6) Comb(faces, points, triangles, mirrored, patch, links);
            }
        }

        static void Link(Dictionary<int, List<(int, Vector3)>> links, int from, int to, Vector3 middle)
        {
            if (!links.TryGetValue(from, out List<(int, Vector3)> list)) links.Add(from, list = new List<(int, Vector3)>());
            list.Add((to, middle));
        }

        static void Comb(List<Face> faces, List<Vector3> points, List<int> triangles, bool mirrored, List<int> patch, Dictionary<int, List<(int, Vector3)>> links)
        {
            float whole = 0f;
            float turned = 0f;
            float wide = 0f;
            Vector3 low = Vector3.positiveInfinity;
            Vector3 high = Vector3.negativeInfinity;
            foreach (int item in patch)
            {
                Face face = faces[item];
                whole += face.area;
                if (face.turned) turned += face.area;
                if (Mathf.Min(face.high.x - face.low.x, face.high.y - face.low.y) > 0.16f) wide += face.area;
                for (int c = 0; c < face.count; c++)
                {
                    Vector3 point = points[triangles[face.first + c]];
                    if (mirrored) point.x = -point.x;
                    low = Vector3.Min(low, point);
                    high = Vector3.Max(high, point);
                }
            }
            float share = turned / Mathf.Max(whole, 1e-6f);
            if (share < 0.08f || share > 0.92f || wide < whole * 0.4f) return;
            Vector3 center = (low + high) * 0.5f;
            float xx = 0f;
            float zz = 0f;
            float xz = 0f;
            float yy = 0f;
            foreach (int item in patch)
            {
                Face face = faces[item];
                for (int c = 0; c < face.count; c++)
                {
                    Vector3 point = points[triangles[face.first + c]];
                    if (mirrored) point.x = -point.x;
                    point -= center;
                    xx += point.x * point.x * face.area;
                    zz += point.z * point.z * face.area;
                    xz += point.x * point.z * face.area;
                    yy += point.y * point.y * face.area;
                }
            }
            float angle = 0.5f * Mathf.Atan2(2f * xz, xx - zz);
            var axis = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            float major = xx * axis.x * axis.x + zz * axis.z * axis.z + 2f * xz * axis.x * axis.z;
            float minor = xx + zz - major;
            if (major < 2.2f * minor || major < 2.2f * yy) return;
            foreach (int item in patch) if (Vector3.ProjectOnPlane(axis, faces[item].normal).sqrMagnitude < 0.2f) return;
            var done = new HashSet<int>();
            var queue = new Queue<int>();
            queue.Enqueue(patch[0]);
            done.Add(patch[0]);
            Lay(faces, patch[0], axis, points, triangles, mirrored);
            while (queue.Count > 0)
            {
                int at = queue.Dequeue();
                foreach ((int next, Vector3 middle) in links[at])
                {
                    if (!done.Add(next)) continue;
                    Lay(faces, next, axis, points, triangles, mirrored);
                    Face one = faces[at];
                    Face two = faces[next];
                    two.shift = one.shift + new Vector2(Vector3.Dot(middle, one.across - two.across), Vector3.Dot(middle, one.along - two.along));
                    faces[next] = two;
                    queue.Enqueue(next);
                }
            }
        }

        static void Lay(List<Face> faces, int item, Vector3 axis, List<Vector3> points, List<int> triangles, bool mirrored)
        {
            Face face = faces[item];
            face.across = Vector3.ProjectOnPlane(axis, face.normal).normalized;
            face.along = Vector3.Cross(face.normal, face.across);
            face.low = Vector2.positiveInfinity;
            face.high = Vector2.negativeInfinity;
            for (int c = 0; c < face.count; c++)
            {
                Vector3 point = points[triangles[face.first + c]];
                if (mirrored) point.x = -point.x;
                var spot = new Vector2(Vector3.Dot(point, face.across), Vector3.Dot(point, face.along));
                face.low = Vector2.Min(face.low, spot);
                face.high = Vector2.Max(face.high, spot);
            }
            face.layer = Layer.Planks;
            face.shift = Vector2.zero;
            face.joined = true;
            faces[item] = face;
        }
    }
}
