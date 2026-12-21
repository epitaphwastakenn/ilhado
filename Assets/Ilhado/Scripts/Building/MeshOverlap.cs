using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class MeshOverlap
    {
        struct Face
        {
            public Vector3 a;
            public Vector3 b;
            public Vector3 c;
            public Vector3 normal;
            public float distance;
            public Vector3 low;
            public Vector3 high;
            public int color;
            public int owner;
        }

        const float cell = 0.75f;

        readonly List<Face> faces = new List<Face>();
        readonly List<string> names = new List<string>();
        readonly Dictionary<Vector3Int, List<int>> grid = new Dictionary<Vector3Int, List<int>>();
        readonly HashSet<long> seen = new HashSet<long>();
        readonly List<Vector2> clip = new List<Vector2>();
        readonly List<Vector2> spare = new List<Vector2>();

        public float planeTolerance = 0.0035f;
        public float minimumArea = 0.00004f;
        public int between { get; private set; }
        public int within { get; private set; }
        public int faceCount => faces.Count;
        public readonly List<string> samples = new List<string>();

        public void Add(Mesh mesh, Matrix4x4 matrix, string name)
        {
            if (mesh == null) return;
            int owner = names.Count;
            names.Add(name);
            Vector3[] vertices = mesh.vertices;
            Vector2[] uvs = mesh.uv;
            int[] indices = mesh.triangles;
            for (int i = 0; i < indices.Length; i += 3)
            {
                var face = new Face { a = matrix.MultiplyPoint3x4(vertices[indices[i]]), b = matrix.MultiplyPoint3x4(vertices[indices[i + 1]]), c = matrix.MultiplyPoint3x4(vertices[indices[i + 2]]), owner = owner };
                Vector3 cross = Vector3.Cross(face.b - face.a, face.c - face.a);
                if (cross.sqrMagnitude < 1e-12f) continue;
                face.normal = cross.normalized;
                face.distance = Vector3.Dot(face.normal, face.a);
                face.low = Vector3.Min(face.a, Vector3.Min(face.b, face.c));
                face.high = Vector3.Max(face.a, Vector3.Max(face.b, face.c));
                Vector2 uv = uvs.Length > indices[i] ? uvs[indices[i]] : Vector2.zero;
                face.color = Mathf.RoundToInt(uv.x * 1024f) * 4096 + Mathf.RoundToInt(uv.y * 1024f);
                Insert(faces.Count, face);
                faces.Add(face);
            }
        }

        void Insert(int index, Face face)
        {
            Vector3Int from = Vector3Int.FloorToInt((face.low - Vector3.one * planeTolerance) / cell);
            Vector3Int to = Vector3Int.FloorToInt((face.high + Vector3.one * planeTolerance) / cell);
            for (int x = from.x; x <= to.x; x++)
            {
                for (int y = from.y; y <= to.y; y++)
                {
                    for (int z = from.z; z <= to.z; z++)
                    {
                        var key = new Vector3Int(x, y, z);
                        if (!grid.TryGetValue(key, out List<int> bucket)) grid[key] = bucket = new List<int>();
                        bucket.Add(index);
                    }
                }
            }
        }

        public int Run()
        {
            foreach (List<int> bucket in grid.Values)
            {
                for (int i = 0; i < bucket.Count; i++)
                {
                    for (int j = i + 1; j < bucket.Count; j++) Test(bucket[i], bucket[j]);
                }
            }
            return between + within;
        }

        void Test(int first, int second)
        {
            Face a = faces[first];
            Face b = faces[second];
            bool same = a.owner == b.owner;
            if (same && a.color == b.color) return;
            if (Vector3.Dot(a.normal, b.normal) < 0.99995f) return;
            if (Mathf.Abs(Vector3.Dot(a.normal, b.a) - a.distance) > planeTolerance) return;
            if (a.high.x < b.low.x - planeTolerance || b.high.x < a.low.x - planeTolerance) return;
            if (a.high.y < b.low.y - planeTolerance || b.high.y < a.low.y - planeTolerance) return;
            if (a.high.z < b.low.z - planeTolerance || b.high.z < a.low.z - planeTolerance) return;
            long key = first < second ? ((long)first << 32) | (uint)second : ((long)second << 32) | (uint)first;
            if (!seen.Add(key)) return;
            float area = Overlap(a, b);
            if (area < minimumArea) return;
            if (same) within++;
            else between++;
            if (samples.Count >= 24) return;
            Vector3 middle = (Vector3.Max(a.low, b.low) + Vector3.Min(a.high, b.high)) * 0.5f;
            samples.Add(names[a.owner] + " x " + names[b.owner] + " em " + middle.ToString("0.000") + " normal " + a.normal.ToString("0.0") + " area " + (area * 10000f).ToString("0.0") + " cm2 dist " + (Mathf.Abs(Vector3.Dot(a.normal, b.a) - a.distance) * 1000f).ToString("0.0") + " mm");
        }

        float Overlap(Face a, Face b)
        {
            Vector3 u = (a.b - a.a).normalized;
            Vector3 v = Vector3.Cross(a.normal, u);
            Vector2 Flat(Vector3 point) => new Vector2(Vector3.Dot(point - a.a, u), Vector3.Dot(point - a.a, v));
            clip.Clear();
            clip.Add(Flat(b.a));
            clip.Add(Flat(b.b));
            clip.Add(Flat(b.c));
            Cut(Flat(a.a), Flat(a.b));
            Cut(Flat(a.b), Flat(a.c));
            Cut(Flat(a.c), Flat(a.a));
            float area = 0f;
            for (int i = 0; i < clip.Count; i++)
            {
                Vector2 p = clip[i];
                Vector2 q = clip[(i + 1) % clip.Count];
                area += p.x * q.y - q.x * p.y;
            }
            return Mathf.Abs(area) * 0.5f;
        }

        void Cut(Vector2 from, Vector2 to)
        {
            spare.Clear();
            Vector2 edge = to - from;
            for (int i = 0; i < clip.Count; i++)
            {
                Vector2 p = clip[i];
                Vector2 q = clip[(i + 1) % clip.Count];
                float sideP = edge.x * (p.y - from.y) - edge.y * (p.x - from.x);
                float sideQ = edge.x * (q.y - from.y) - edge.y * (q.x - from.x);
                if (sideP >= 0f) spare.Add(p);
                if ((sideP > 0f && sideQ < 0f) || (sideP < 0f && sideQ > 0f)) spare.Add(Vector2.Lerp(p, q, sideP / (sideP - sideQ)));
            }
            clip.Clear();
            clip.AddRange(spare);
        }
    }
}
