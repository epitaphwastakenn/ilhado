using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class FaceChecks
    {
        const int size = 112;
        const int noise = 14;
        const float reach = size * 0.47f;

        static readonly float[] depth = new float[size * size];
        static readonly int[] owner = new int[size * size];
        static readonly string[] folders = { "/Meshes/Items/", "/Meshes/Weapons/", "/Meshes/Combat/" };

        public static bool Guards(string path)
        {
            foreach (string folder in folders) if (path.Contains(folder)) return !path.EndsWith(IconBuilder.iconMeshSuffix);
            return false;
        }

        public static HashSet<int> Exposed(Mesh mesh)
        {
            var exposed = new HashSet<int>();
            if (mesh.GetTopology(0) != MeshTopology.Triangles || mesh.vertexCount == 0) return exposed;
            Vector3[] points = mesh.vertices;
            int[] corners = mesh.triangles;
            Vector3 middle = mesh.bounds.center;
            float radius = Mathf.Max(0.0001f, mesh.bounds.extents.magnitude);
            var view = new Vector3[points.Length];
            for (int tilt = -2; tilt <= 2; tilt++)
            {
                int turns = Mathf.Abs(tilt) == 2 ? 1 : 6;
                for (int turn = 0; turn < turns; turn++)
                {
                    Quaternion inverse = Quaternion.Inverse(Quaternion.Euler(tilt * 44f, turn * 60f + 7f, 0f));
                    for (int i = 0; i < points.Length; i++)
                    {
                        Vector3 p = inverse * (points[i] - middle) / radius;
                        view[i] = new Vector3(p.x * reach + size * 0.5f, p.y * reach + size * 0.5f, p.z);
                    }
                    Look(view, corners, exposed);
                }
            }
            return exposed;
        }

        static void Look(Vector3[] view, int[] corners, HashSet<int> exposed)
        {
            for (int i = 0; i < depth.Length; i++)
            {
                depth[i] = float.MaxValue;
                owner[i] = 0;
            }
            for (int t = 0; t < corners.Length; t += 3) Fill(view[corners[t]], view[corners[t + 1]], view[corners[t + 2]], t / 3 + 1);
            var seen = new Dictionary<int, int>();
            int total = 0;
            for (int i = 0; i < owner.Length; i++)
            {
                if (owner[i] >= 0) continue;
                total++;
                seen[-owner[i] - 1] = 1;
            }
            if (total >= noise) foreach (int triangle in seen.Keys) exposed.Add(triangle);
        }

        static void Fill(Vector3 a, Vector3 b, Vector3 c, int id)
        {
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (Mathf.Abs(area) < 0.0001f) return;
            bool behind = area > 0f;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))));
            int x1 = Mathf.Min(size - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))));
            int y1 = Mathf.Min(size - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float wa = ((b.x - px) * (c.y - py) - (b.y - py) * (c.x - px)) / area;
                    float wb = ((c.x - px) * (a.y - py) - (c.y - py) * (a.x - px)) / area;
                    float wc = 1f - wa - wb;
                    if (wa < 0f || wb < 0f || wc < 0f) continue;
                    float z = wa * a.z + wb * b.z + wc * c.z + (behind ? 0.012f : 0f);
                    int at = y * size + x;
                    if (z >= depth[at]) continue;
                    depth[at] = z;
                    owner[at] = behind ? -id : id;
                }
            }
        }

        public static int Close(Mesh mesh)
        {
            if (mesh.subMeshCount != 1 || mesh.HasVertexAttribute(VertexAttribute.BlendWeight)) return 0;
            HashSet<int> exposed = Exposed(mesh);
            if (exposed.Count == 0) return 0;
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            mesh.GetVertices(points);
            mesh.GetNormals(normals);
            if (normals.Count != points.Count) return 0;
            var triangles = new List<int>(mesh.triangles);
            var copies = new List<int>();
            var known = new Dictionary<int, int>();
            float sink = mesh.bounds.extents.magnitude * 0.0012f;
            int Twin(int source)
            {
                if (known.TryGetValue(source, out int twin)) return twin;
                twin = points.Count;
                points.Add(points[source] - normals[source] * sink);
                normals.Add(-normals[source]);
                copies.Add(source);
                known[source] = twin;
                return twin;
            }
            foreach (int t in exposed)
            {
                int a = triangles[t * 3];
                int b = triangles[t * 3 + 1];
                int c = triangles[t * 3 + 2];
                triangles.Add(Twin(a));
                triangles.Add(Twin(c));
                triangles.Add(Twin(b));
            }
            var channels = new List<(int, int, List<Vector4>)>();
            for (int k = 0; k < 4; k++)
            {
                int wide = mesh.GetVertexAttributeDimension(VertexAttribute.TexCoord0 + k);
                if (wide == 0) continue;
                var values = new List<Vector4>();
                mesh.GetUVs(k, values);
                foreach (int source in copies) values.Add(values[source]);
                channels.Add((k, wide, values));
            }
            var colors = new List<Color>();
            mesh.GetColors(colors);
            if (colors.Count > 0) foreach (int source in copies) colors.Add(colors[source]);
            if (points.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            if (colors.Count > 0) mesh.SetColors(colors);
            foreach ((int k, int wide, List<Vector4> values) in channels)
            {
                if (wide > 2) mesh.SetUVs(k, values);
                else mesh.SetUVs(k, values.ConvertAll(value => (Vector2)value));
            }
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return exposed.Count;
        }

        public static void Run()
        {
            int bad = 0;
            int checkedCount = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Mesh", new[] { AssetPaths.meshes + "/Items", AssetPaths.meshes + "/Weapons" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (mesh == null || !Guards(path)) continue;
                checkedCount++;
                int open = Exposed(mesh).Count;
                if (open == 0) continue;
                bad++;
                Debug.Log($"[Faces] {path}: {open} de {mesh.triangles.Length / 3} triângulos vistos por trás");
            }
            Debug.Log($"[Faces] {checkedCount} malhas de item conferidas, {bad} com face faltando");
        }
    }
}
