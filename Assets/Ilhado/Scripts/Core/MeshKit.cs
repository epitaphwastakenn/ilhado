using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class MeshKit
    {
        static readonly Vector3[] icosahedronPoints = BuildIcosahedronPoints();

        static readonly int[] icosahedronFaces =
        {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11,
            1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9,
            4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
        };

        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Vector2> uvs = new List<Vector2>();
        readonly List<int> indices = new List<int>();

        public Matrix4x4 matrix = Matrix4x4.identity;
        public bool shared;

        public int vertexCount => vertices.Count;
        public int triangleCount => indices.Count / 3;

        public void Clear()
        {
            vertices.Clear();
            normals.Clear();
            uvs.Clear();
            indices.Clear();
            matrix = Matrix4x4.identity;
        }

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Swatch swatch)
        {
            AddWorldTriangle(matrix.MultiplyPoint3x4(a), matrix.MultiplyPoint3x4(b), matrix.MultiplyPoint3x4(c), swatch);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Swatch swatch)
        {
            a = matrix.MultiplyPoint3x4(a);
            b = matrix.MultiplyPoint3x4(b);
            c = matrix.MultiplyPoint3x4(c);
            d = matrix.MultiplyPoint3x4(d);
            bool first = Vector3.Cross(b - a, c - a).sqrMagnitude > 1e-14f;
            bool second = Vector3.Cross(c - a, d - a).sqrMagnitude > 1e-14f;
            if (!first && !second) return;
            if (!first || !second)
            {
                if (first) AddWorldTriangle(a, b, c, swatch);
                else AddWorldTriangle(a, c, d, swatch);
                return;
            }
            AddWorldQuad(a, b, c, d, Vector3.Cross(c - a, d - b).normalized, swatch);
        }

        void AddWorldQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, Swatch swatch)
        {
            Vector2 uv = Palette.Uv(swatch);
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);
            for (int i = 0; i < 4; i++)
            {
                normals.Add(normal);
                uvs.Add(uv);
            }
            indices.Add(start);
            indices.Add(start + 1);
            indices.Add(start + 2);
            indices.Add(start);
            indices.Add(start + 2);
            indices.Add(start + 3);
        }

        public void TriangleAround(Vector3 a, Vector3 b, Vector3 c, Vector3 interior, Swatch swatch)
        {
            Vector3 wa = matrix.MultiplyPoint3x4(a);
            Vector3 wb = matrix.MultiplyPoint3x4(b);
            Vector3 wc = matrix.MultiplyPoint3x4(c);
            Vector3 wi = matrix.MultiplyPoint3x4(interior);
            Vector3 centroid = (wa + wb + wc) / 3f;
            if (Vector3.Dot(Vector3.Cross(wb - wa, wc - wa), centroid - wi) < 0f) AddWorldTriangle(wa, wc, wb, swatch);
            else AddWorldTriangle(wa, wb, wc, swatch);
        }

        public void TriangleFacing(Vector3 a, Vector3 b, Vector3 c, Vector3 direction, Swatch swatch)
        {
            Vector3 wa = matrix.MultiplyPoint3x4(a);
            Vector3 wb = matrix.MultiplyPoint3x4(b);
            Vector3 wc = matrix.MultiplyPoint3x4(c);
            Vector3 wd = matrix.MultiplyVector(direction);
            if (Vector3.Dot(Vector3.Cross(wb - wa, wc - wa), wd) < 0f) AddWorldTriangle(wa, wc, wb, swatch);
            else AddWorldTriangle(wa, wb, wc, swatch);
        }

        bool Flat(Vector3 a, Vector3 b, Vector3 c, Vector3 d, out Vector3 normal)
        {
            Vector3 first = Vector3.Cross(b - a, c - a);
            Vector3 second = Vector3.Cross(c - a, d - a);
            normal = first + second;
            float size = normal.sqrMagnitude;
            if (first.sqrMagnitude < 1e-12f || second.sqrMagnitude < 1e-12f || size < 1e-12f) return false;
            normal /= Mathf.Sqrt(size);
            return Vector3.Dot(first.normalized, normal) > 0.99999f && Vector3.Dot(second.normalized, normal) > 0.99999f;
        }

        public void QuadAround(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 interior, Swatch swatch)
        {
            if (shared)
            {
                Vector3 wa = matrix.MultiplyPoint3x4(a);
                Vector3 wb = matrix.MultiplyPoint3x4(b);
                Vector3 wc = matrix.MultiplyPoint3x4(c);
                Vector3 wd = matrix.MultiplyPoint3x4(d);
                if (Flat(wa, wb, wc, wd, out Vector3 normal))
                {
                    if (Vector3.Dot(normal, wa - matrix.MultiplyPoint3x4(interior)) < 0f) AddWorldQuad(wa, wd, wc, wb, -normal, swatch);
                    else AddWorldQuad(wa, wb, wc, wd, normal, swatch);
                    return;
                }
            }
            TriangleAround(a, b, c, interior, swatch);
            TriangleAround(a, c, d, interior, swatch);
        }

        public void QuadFacing(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 direction, Swatch swatch)
        {
            if (shared)
            {
                Vector3 wa = matrix.MultiplyPoint3x4(a);
                Vector3 wb = matrix.MultiplyPoint3x4(b);
                Vector3 wc = matrix.MultiplyPoint3x4(c);
                Vector3 wd = matrix.MultiplyPoint3x4(d);
                if (Flat(wa, wb, wc, wd, out Vector3 normal))
                {
                    if (Vector3.Dot(normal, matrix.MultiplyVector(direction)) < 0f) AddWorldQuad(wa, wd, wc, wb, -normal, swatch);
                    else AddWorldQuad(wa, wb, wc, wd, normal, swatch);
                    return;
                }
            }
            TriangleFacing(a, b, c, direction, swatch);
            TriangleFacing(a, c, d, direction, swatch);
        }

        public void Box(Vector3 center, Vector3 size, Swatch swatch) => Box(center, Quaternion.identity, size, swatch);

        public void Box(Vector3 center, Quaternion rotation, Vector3 size, Swatch swatch)
        {
            var corners = new Vector3[8];
            for (int i = 0; i < 8; i++)
            {
                var local = new Vector3((i & 1) == 0 ? -0.5f : 0.5f, (i & 2) == 0 ? -0.5f : 0.5f, (i & 4) == 0 ? -0.5f : 0.5f);
                corners[i] = center + rotation * Vector3.Scale(local, size);
            }
            QuadAround(corners[0], corners[2], corners[6], corners[4], center, swatch);
            QuadAround(corners[1], corners[3], corners[7], corners[5], center, swatch);
            QuadAround(corners[0], corners[1], corners[5], corners[4], center, swatch);
            QuadAround(corners[2], corners[3], corners[7], corners[6], center, swatch);
            QuadAround(corners[0], corners[1], corners[3], corners[2], center, swatch);
            QuadAround(corners[4], corners[5], corners[7], corners[6], center, swatch);
        }

        public void Prism(Vector3 baseCenter, float bottomRadius, float topRadius, float height, int sides, Swatch swatch)
        {
            sides = Mathf.Max(3, sides);
            Vector3 top = baseCenter + Vector3.up * height;
            Vector3 interior = baseCenter + Vector3.up * (height * 0.5f);
            for (int i = 0; i < sides; i++)
            {
                float angle0 = i * Mathf.PI * 2f / sides;
                float angle1 = (i + 1) * Mathf.PI * 2f / sides;
                var direction0 = new Vector3(Mathf.Cos(angle0), 0f, Mathf.Sin(angle0));
                var direction1 = new Vector3(Mathf.Cos(angle1), 0f, Mathf.Sin(angle1));
                Vector3 bottom0 = baseCenter + direction0 * bottomRadius;
                Vector3 bottom1 = baseCenter + direction1 * bottomRadius;
                if (topRadius <= 0.0001f)
                {
                    TriangleAround(bottom0, bottom1, top, interior, swatch);
                }
                else
                {
                    Vector3 top0 = top + direction0 * topRadius;
                    Vector3 top1 = top + direction1 * topRadius;
                    QuadAround(bottom0, bottom1, top1, top0, interior, swatch);
                    TriangleAround(top, top0, top1, interior, swatch);
                }
                if (bottomRadius > 0.0001f) TriangleAround(baseCenter, bottom1, bottom0, interior, swatch);
            }
        }

        public void Blob(Vector3 center, Vector3 radii, int detail, float jitter, int seed, Swatch swatch)
        {
            Blob(center, radii, detail, jitter, seed, direction => swatch);
        }

        public void Blob(Vector3 center, Vector3 radii, int detail, float jitter, int seed, System.Func<Vector3, Swatch> paint)
        {
            var points = new List<Vector3>(icosahedronPoints);
            var faces = new List<int>(icosahedronFaces);
            for (int level = 0; level < detail; level++) Subdivide(points, faces);
            var random = new System.Random(seed);
            var shaped = new Vector3[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 direction = points[i].normalized;
                float scale = 1f + ((float)random.NextDouble() * 2f - 1f) * jitter;
                shaped[i] = center + Vector3.Scale(direction * scale, radii);
            }
            for (int f = 0; f < faces.Count; f += 3)
            {
                Vector3 direction = (points[faces[f]] + points[faces[f + 1]] + points[faces[f + 2]]).normalized;
                TriangleAround(shaped[faces[f]], shaped[faces[f + 1]], shaped[faces[f + 2]], center, paint(direction));
            }
        }

        public void Merge(MeshKit other)
        {
            int start = vertices.Count;
            for (int i = 0; i < other.vertices.Count; i++)
            {
                vertices.Add(matrix.MultiplyPoint3x4(other.vertices[i]));
                normals.Add(matrix.MultiplyVector(other.normals[i]).normalized);
                uvs.Add(other.uvs[i]);
            }
            for (int i = 0; i < other.indices.Count; i++) indices.Add(start + other.indices[i]);
        }

        public void Weave(Vector3[] points, Vector3[] directions, Vector2[] paints, int[] triangles, Vector3 offset)
        {
            int start = vertices.Count;
            Matrix4x4 facing = matrix.inverse.transpose;
            bool mirrored = matrix.determinant < 0f;
            for (int i = 0; i < points.Length; i++)
            {
                vertices.Add(matrix.MultiplyPoint3x4(points[i] + offset));
                normals.Add(facing.MultiplyVector(directions[i]).normalized);
                uvs.Add(paints[i]);
            }
            for (int i = 0; i < triangles.Length; i += 3)
            {
                indices.Add(start + triangles[i]);
                indices.Add(start + triangles[mirrored ? i + 2 : i + 1]);
                indices.Add(start + triangles[mirrored ? i + 1 : i + 2]);
            }
        }

        public Bounds Range(int fromTriangle, Matrix4x4 frame)
        {
            var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var max = -min;
            for (int i = fromTriangle * 3; i < indices.Count; i++)
            {
                Vector3 point = frame.MultiplyPoint3x4(vertices[indices[i]]);
                min = Vector3.Min(min, point);
                max = Vector3.Max(max, point);
            }
            var bounds = new Bounds();
            bounds.SetMinMax(min, max);
            return bounds;
        }

        public void Append(
            Vector3[] points,
            Vector3[] directions,
            Vector2[] paints,
            int[] order,
            Matrix4x4 pose,
            Vector3 hidden,
            Vector3 covered)
        {
            for (int i = 0; i < order.Length; i += 3)
            {
                Vector3 facing = pose.MultiplyVector(directions[order[i]]).normalized;
                if (Vector3.Dot(facing, hidden) > 0.55f || Vector3.Dot(facing, covered) > 0.55f) continue;
                Vector3 normal = matrix.MultiplyVector(facing);
                for (int k = 0; k < 3; k++)
                {
                    int source = order[i + k];
                    indices.Add(vertices.Count);
                    vertices.Add(matrix.MultiplyPoint3x4(pose.MultiplyPoint3x4(points[source])));
                    normals.Add(normal);
                    uvs.Add(paints[source]);
                }
            }
        }

        public MeshKit Shift(Vector3 offset)
        {
            for (int i = 0; i < vertices.Count; i++) vertices[i] += offset;
            return this;
        }

        public Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name };
            ApplyTo(mesh);
            return mesh;
        }

        public void ApplyTo(Mesh mesh)
        {
            mesh.Clear();
            mesh.indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateBounds();
        }

        void AddWorldTriangle(Vector3 a, Vector3 b, Vector3 c, Swatch swatch)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            float lengthSquared = normal.sqrMagnitude;
            if (lengthSquared < 1e-14f) return;
            normal /= Mathf.Sqrt(lengthSquared);
            Vector2 uv = Palette.Uv(swatch);
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            normals.Add(normal);
            normals.Add(normal);
            normals.Add(normal);
            uvs.Add(uv);
            uvs.Add(uv);
            uvs.Add(uv);
            indices.Add(start);
            indices.Add(start + 1);
            indices.Add(start + 2);
        }

        static void Subdivide(List<Vector3> points, List<int> faces)
        {
            var cache = new Dictionary<long, int>();
            var result = new List<int>(faces.Count * 4);
            for (int f = 0; f < faces.Count; f += 3)
            {
                int a = faces[f];
                int b = faces[f + 1];
                int c = faces[f + 2];
                int ab = Midpoint(points, cache, a, b);
                int bc = Midpoint(points, cache, b, c);
                int ca = Midpoint(points, cache, c, a);
                result.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
            }
            faces.Clear();
            faces.AddRange(result);
        }

        static int Midpoint(List<Vector3> points, Dictionary<long, int> cache, int a, int b)
        {
            long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
            if (cache.TryGetValue(key, out int index)) return index;
            index = points.Count;
            points.Add(((points[a] + points[b]) * 0.5f).normalized);
            cache[key] = index;
            return index;
        }

        static Vector3[] BuildIcosahedronPoints()
        {
            float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
            var points = new[]
            {
                new Vector3(-1f, t, 0f),
                new Vector3(1f, t, 0f),
                new Vector3(-1f, -t, 0f),
                new Vector3(1f, -t, 0f),
                new Vector3(0f, -1f, t),
                new Vector3(0f, 1f, t),
                new Vector3(0f, -1f, -t),
                new Vector3(0f, 1f, -t),
                new Vector3(t, 0f, -1f),
                new Vector3(t, 0f, 1f),
                new Vector3(-t, 0f, -1f),
                new Vector3(-t, 0f, 1f),
            };
            for (int i = 0; i < points.Length; i++) points[i] = points[i].normalized;
            return points;
        }
    }
}
