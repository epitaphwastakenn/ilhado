using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum SeatKind : byte
    {
        Rooted,
        Body,
        Stems
    }

    [NoAutoStaticsCleanup]
    public sealed class ScatterSeat
    {
        struct Island
        {
            public Vector3 foot;
            public int count;
        }

        const int sectors = 16;
        const int fewest = 3;
        const int most = 14;
        const float grainSize = 0.14f;
        const int stemLimit = 48;
        const float rootDepth = -0.25f;
        const float solidShare = 0.2f;
        const float leafShare = 0.0004f;
        const float lowShare = 0.45f;
        const float inset = 0.3f;
        const float droop = -0.12f;
        const float trunkShare = 0.5f;
        const float rootShare = 0.3f;
        const float highestContact = 0.22f;

        static readonly Dictionary<Mesh, ScatterSeat> seats = new Dictionary<Mesh, ScatterSeat>();

        public SeatKind kind { get; private set; }
        public Vector3[] contacts { get; private set; }
        public Vector3[] probes { get; private set; }
        public float reach { get; private set; }
        public float height { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => seats.Clear();

        public static ScatterSeat Of(GameObject prefab)
        {
            if (prefab == null) return null;
            if (!prefab.TryGetComponent(out MeshFilter filter)) filter = prefab.GetComponentInChildren<MeshFilter>(true);
            if (filter == null) return null;
            Transform lod = prefab.transform.Find("LOD1");
            return Of(filter.sharedMesh, lod != null && lod.TryGetComponent(out MeshFilter low) ? low.sharedMesh : null);
        }

        public static ScatterSeat Of(Mesh mesh, Mesh low)
        {
            if (mesh == null || !mesh.isReadable) return null;
            if (seats.TryGetValue(mesh, out ScatterSeat seat)) return seat;
            seat = new ScatterSeat(mesh, low != null && low.isReadable ? low : null);
            seats[mesh] = seat;
            return seat;
        }

        ScatterSeat(Mesh mesh, Mesh low)
        {
            Bounds bounds = mesh.bounds;
            Vector3[] points = mesh.vertices;
            int[] order = mesh.triangles;
            height = Mathf.Max(0.05f, bounds.max.y);
            Vector3 size = bounds.size;
            float share = Volume(points, order) / Mathf.Max(1e-6f, size.x * size.y * size.z);
            float collar = Girth(points, order, 0.03f);
            bool rooted = bounds.min.y < Mathf.Min(rootDepth, -rootShare * collar) && share > leafShare && Girth(points, order, bounds.min.y + 0.06f) > trunkShare * collar;
            kind = rooted ? SeatKind.Rooted : share > solidShare ? SeatKind.Body : SeatKind.Stems;
            var found = new List<Vector3>();
            if (kind == SeatKind.Stems) Stems(points, order, bounds, found);
            else
            {
                Underside(points, order, found);
                if (low != null) Underside(low.vertices, low.triangles, found);
            }
            contacts = found.ToArray();
            if (kind == SeatKind.Stems)
            {
                float ring = Mathf.Max(0.25f, 0.6f * Mathf.Max(bounds.extents.x, bounds.extents.z));
                for (int i = 0; i < 6; i++) found.Add(new Vector3(Mathf.Cos(i * Mathf.PI / 3f), 0f, Mathf.Sin(i * Mathf.PI / 3f)) * ring);
            }
            probes = found.ToArray();
            for (int i = 0; i < contacts.Length; i++) reach = Mathf.Max(reach, new Vector2(contacts[i].x, contacts[i].z).magnitude);
        }

        static float Girth(Vector3[] points, int[] order, float level)
        {
            float reach = 0f;
            for (int i = 0; i < order.Length; i++)
            {
                Vector3 a = points[order[i]];
                Vector3 b = points[order[i % 3 == 2 ? i - 2 : i + 1]];
                if (a.y > level == b.y > level) continue;
                Vector3 cut = Vector3.Lerp(a, b, (level - a.y) / (b.y - a.y));
                reach = Mathf.Max(reach, new Vector2(cut.x, cut.z).magnitude);
            }
            return reach;
        }

        static float Volume(Vector3[] points, int[] order)
        {
            float sum = 0f;
            for (int i = 0; i < order.Length; i += 3) sum += Vector3.Dot(points[order[i]], Vector3.Cross(points[order[i + 1]], points[order[i + 2]]));
            return Mathf.Abs(sum) / 6f;
        }

        public static void Sample(Vector3[] points, int[] order, float ceiling, List<Vector3> samples)
        {
            samples.Clear();
            for (int i = 0; i < order.Length; i += 3)
            {
                Vector3 a = points[order[i]];
                Vector3 b = points[order[i + 1]];
                Vector3 c = points[order[i + 2]];
                if (Mathf.Min(a.y, Mathf.Min(b.y, c.y)) > ceiling) continue;
                float longest = Mathf.Max((b - a).magnitude, Mathf.Max((c - b).magnitude, (a - c).magnitude));
                int split = Mathf.Clamp(Mathf.CeilToInt(longest / grainSize), fewest, most);
                for (int u = 0; u <= split; u++)
                {
                    for (int v = 0; v <= split - u; v++)
                    {
                        Vector3 point = a + (b - a) * (u / (float)split) + (c - a) * (v / (float)split);
                        if (point.y <= ceiling) samples.Add(point);
                    }
                }
            }
        }

        public static int Sector(Vector3 point, int count) => Mathf.FloorToInt((Mathf.Atan2(point.z, point.x) / (Mathf.PI * 2f) + 1f) * count + 0.5f) % count;

        void Underside(Vector3[] points, int[] order, List<Vector3> found)
        {
            float bottom = float.MaxValue;
            float top = float.MinValue;
            for (int i = 0; i < points.Length; i++)
            {
                bottom = Mathf.Min(bottom, points[i].y);
                top = Mathf.Max(top, points[i].y);
            }
            float ceiling = kind == SeatKind.Rooted ? 0.12f : bottom + (top - bottom) * lowShare;
            var samples = new List<Vector3>();
            Sample(points, order, ceiling, samples);
            var rim = new float[sectors];
            var under = new float[sectors];
            var spot = new Vector3[sectors];
            float sideX = 0f;
            float sideZ = 0f;
            for (int i = 0; i < samples.Count; i++)
            {
                Vector3 point = samples[i];
                int sector = Sector(point, sectors);
                rim[sector] = Mathf.Max(rim[sector], new Vector2(point.x, point.z).magnitude);
                sideX = Mathf.Max(sideX, Mathf.Abs(point.x));
                sideZ = Mathf.Max(sideZ, Mathf.Abs(point.z));
                under[sector] = float.MaxValue;
            }
            float back = inset * Mathf.Min(sideX, sideZ);
            for (int i = 0; i < samples.Count; i++)
            {
                Vector3 point = samples[i];
                int sector = Sector(point, sectors);
                float distance = new Vector2(point.x, point.z).magnitude;
                float wanted = Mathf.Max(rim[sector] - back, rim[sector] * 0.5f);
                if (distance < wanted - back * 0.5f || distance > wanted + back * 0.5f || point.y >= under[sector]) continue;
                under[sector] = point.y;
                spot[sector] = new Vector3(point.x, 0f, point.z).normalized * wanted;
            }
            for (int k = 0; k < sectors; k++)
            {
                if (rim[k] <= 0f || under[k] > ceiling) continue;
                found.Add(new Vector3(spot[k].x, kind == SeatKind.Rooted ? 0f : Mathf.Clamp(under[k], 0f, highestContact * top), spot[k].z));
            }
        }

        void Stems(Vector3[] points, int[] order, Bounds bounds, List<Vector3> found)
        {
            if (bounds.min.y < droop)
            {
                found.Add(Vector3.zero);
                return;
            }
            List<Vector3> feet = Feet(points, order);
            float limit = bounds.min.y + bounds.size.y * 0.3f;
            int stride = Mathf.Max(1, Mathf.CeilToInt(feet.Count / (float)stemLimit));
            for (int i = 0; i < feet.Count; i += stride)
            {
                if (feet[i].y <= limit) found.Add(new Vector3(feet[i].x, Mathf.Max(0f, feet[i].y), feet[i].z));
            }
        }

        public static List<Vector3> Feet(Vector3[] points, int[] order)
        {
            var known = new Dictionary<Vector3Int, int>();
            var parents = new List<int>();
            var owner = new int[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                Vector3Int key = Vector3Int.RoundToInt(points[i] * 1000f);
                if (!known.TryGetValue(key, out int index))
                {
                    index = parents.Count;
                    parents.Add(index);
                    known[key] = index;
                }
                owner[i] = index;
            }
            int Root(int index)
            {
                while (parents[index] != index)
                {
                    parents[index] = parents[parents[index]];
                    index = parents[index];
                }
                return index;
            }
            for (int i = 0; i < order.Length; i += 3)
            {
                parents[Root(owner[order[i + 1]])] = Root(owner[order[i]]);
                parents[Root(owner[order[i + 2]])] = Root(owner[order[i]]);
            }
            var lowest = new Dictionary<int, float>();
            var roots = new List<int>();
            for (int i = 0; i < points.Length; i++)
            {
                int root = Root(owner[i]);
                if (!lowest.TryGetValue(root, out float y))
                {
                    roots.Add(root);
                    y = float.MaxValue;
                }
                lowest[root] = Mathf.Min(y, points[i].y);
            }
            var islands = new Dictionary<int, Island>();
            for (int i = 0; i < points.Length; i++)
            {
                int root = Root(owner[i]);
                if (points[i].y > lowest[root] + 0.01f) continue;
                islands.TryGetValue(root, out Island island);
                island.foot += points[i];
                island.count++;
                islands[root] = island;
            }
            var feet = new List<Vector3>();
            for (int i = 0; i < roots.Count; i++) feet.Add(islands[roots[i]].foot / islands[roots[i]].count);
            return feet;
        }
    }
}
