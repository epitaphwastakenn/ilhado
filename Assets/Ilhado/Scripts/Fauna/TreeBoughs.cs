using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class TreeBoughs
    {
        const int most = 6;

        static readonly Dictionary<Mesh, Vector3[]> known = new Dictionary<Mesh, Vector3[]>();
        static readonly List<Vector3> points = new List<Vector3>();
        static readonly List<int> corners = new List<int>();

        public static bool TryPick(Collider hit, out Vector3 spot)
        {
            spot = Vector3.zero;
            ResourceNode tree = hit != null ? hit.GetComponentInParent<ResourceNode>() : null;
            if (tree == null || tree.isDepleted || tree.isStripped || tree.isScorched || tree.isBurning || !tree.TrySurface(out Mesh mesh, out Matrix4x4 place)) return false;
            if (!known.TryGetValue(mesh, out Vector3[] boughs)) known[mesh] = boughs = Search(mesh);
            if (boughs.Length == 0) return false;
            spot = place.MultiplyPoint3x4(boughs[Random.Range(0, boughs.Length)]);
            return true;
        }

        static Vector3[] Search(Mesh mesh)
        {
            if (!mesh.isReadable) return new Vector3[0];
            mesh.GetVertices(points);
            corners.Clear();
            var part = new List<int>();
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                mesh.GetTriangles(part, i);
                corners.AddRange(part);
            }
            float low = mesh.bounds.min.y + mesh.bounds.size.y * 0.5f;
            var found = new List<(Vector3 spot, float worth)>();
            for (int i = 0; i + 2 < corners.Count; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                Vector3 side = Vector3.Cross(b - a, c - a);
                float size = side.magnitude;
                Vector3 middle = (a + b + c) / 3f;
                if (size < 0.12f || Mathf.Abs(side.y) < size * 0.8f || middle.y < low) continue;
                found.Add((middle, middle.y + Mathf.Min(size, 1f) * 0.4f));
            }
            found.Sort((x, y) => y.worth.CompareTo(x.worth));
            var chosen = new List<Vector3>();
            for (int i = 0; i < found.Count && i < 60 && chosen.Count < most; i++)
            {
                Vector3 spot = found[i].spot;
                if (chosen.Exists(other => (other - spot).sqrMagnitude < 0.8f) || Covered(spot)) continue;
                chosen.Add(spot);
            }
            return chosen.ToArray();
        }

        static bool Covered(Vector3 spot)
        {
            for (int i = 0; i + 2 < corners.Count; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
                if (Mathf.Abs(area) < 0.00001f) continue;
                float v = ((spot.x - a.x) * (c.z - a.z) - (c.x - a.x) * (spot.z - a.z)) / area;
                float w = ((b.x - a.x) * (spot.z - a.z) - (spot.x - a.x) * (b.z - a.z)) / area;
                if (v < 0f || w < 0f || v + w > 1f) continue;
                if (a.y + (b.y - a.y) * v + (c.y - a.y) * w > spot.y + 0.05f) return true;
            }
            return false;
        }
    }
}
