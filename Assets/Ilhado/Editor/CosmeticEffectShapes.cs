using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CosmeticEffectShapes
    {
        const string folder = AssetPaths.meshes + "/Fx/Cosmetic";

        sealed class Facets
        {
            readonly List<Vector3> points = new List<Vector3>();
            readonly List<Vector3> normals = new List<Vector3>();
            readonly List<Color32> colors = new List<Color32>();
            readonly List<int> order = new List<int>();

            public void Tri(Vector3 a, Vector3 b, Vector3 c, Color color)
            {
                Vector3 normal = Vector3.Cross(b - a, c - a);
                if (normal.sqrMagnitude < 1e-10f) return;
                normal.Normalize();
                foreach (Vector3 point in new[] { a, b, c })
                {
                    order.Add(points.Count);
                    points.Add(point);
                    normals.Add(normal);
                    colors.Add(color);
                }
            }

            public void Outward(Vector3 a, Vector3 b, Vector3 c, Vector3 middle, Color color)
            {
                bool flip = Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - middle) < 0f;
                if (flip) Tri(a, c, b, color);
                else Tri(a, b, c, color);
            }

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(points);
                mesh.SetNormals(normals);
                mesh.SetColors(colors);
                mesh.SetUVs(0, new Vector2[points.Count]);
                mesh.SetTriangles(order, 0);
                mesh.RecalculateBounds();
                return mesh;
            }
        }

        static Mesh Keep(Mesh mesh) => BuildKit.SaveAsset(mesh, folder + mesh.name + ".asset");

        static Color Tone(float light) => new Color(light, light, light, 1f);

        static Color Tone(float light, Color tint) => new Color(light * tint.r, light * tint.g, light * tint.b, 1f);

        static Vector2 HeartEdge(float t)
        {
            float s = Mathf.Sin(t);
            float x = 16f * s * s * s;
            float y = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t);
            return new Vector2(x, y + 2.4f) / 32f;
        }

        public static Mesh Heart(string name, Color tint, Color shine)
        {
            float[] half = { 0f, 0.42f, 0.78f, 1.16f, 1.58f, 2.04f };
            var edge = new List<Vector2>();
            foreach (float t in half) edge.Add(HeartEdge(t));
            edge.Add(HeartEdge(Mathf.PI));
            for (int i = half.Length - 1; i > 0; i--) edge.Add(HeartEdge(-half[i]));
            var facets = new Facets();
            int count = edge.Count;
            for (int side = -1; side <= 1; side += 2)
            {
                var middle = new Vector3(0f, -0.02f, side * 0.21f);
                for (int i = 0; i < count; i++)
                {
                    Vector2 a = edge[i];
                    Vector2 b = edge[(i + 1) % count];
                    Vector3 a0 = a;
                    Vector3 b0 = b;
                    Vector3 a1 = Inset(a, side);
                    Vector3 b1 = Inset(b, side);
                    float high = Mathf.InverseLerp(-0.45f, 0.45f, (a.y + b.y) * 0.5f);
                    float left = (a.x + b.x) * 0.5f * side < 0f ? 0.06f : 0f;
                    Color rim = Tone(0.64f + 0.16f * high, tint);
                    Color face = Tone(0.84f + 0.1f * high + left, tint);
                    facets.Outward(a0, b0, b1, Vector3.zero, rim);
                    facets.Outward(a0, b1, a1, Vector3.zero, rim);
                    facets.Outward(a1, b1, middle, Vector3.zero, face);
                    if (i == (side > 0 ? count - 3 : 2)) Shine(facets, a1, b1, middle, side, shine);
                }
            }
            return Keep(facets.ToMesh(name));
        }

        static Vector3 Inset(Vector2 p, int side) => new Vector3(p.x * 0.66f, p.y * 0.66f - 0.005f, side * 0.17f);

        static void Shine(Facets facets, Vector3 a, Vector3 b, Vector3 middle, int side, Color color)
        {
            Vector3 lift = new Vector3(0f, 0f, side * 0.012f);
            Vector3 core = (a + b) * 0.36f + middle * 0.28f + lift;
            Vector3 p = Vector3.Lerp(core, a + lift, 0.6f);
            Vector3 q = Vector3.Lerp(core, b + lift, 0.6f);
            Vector3 r = Vector3.Lerp(core, middle + lift, 0.45f);
            facets.Outward(p, q, r, Vector3.zero, color);
        }

        public static Mesh Star()
        {
            var facets = new Facets();
            for (int side = -1; side <= 1; side += 2)
            {
                var middle = new Vector3(0f, 0f, side * 0.17f);
                for (int i = 0; i < 10; i++) facets.Outward(StarPoint(i), StarPoint(i + 1), middle, Vector3.zero, Tone(i % 2 == 0 ? 1f : 0.74f));
            }
            return Keep(facets.ToMesh("Star"));
        }

        static Vector3 StarPoint(int i)
        {
            float angle = Mathf.PI * 0.5f - i * Mathf.PI / 5f;
            float reach = i % 2 == 0 ? 0.5f : 0.27f;
            return new Vector3(Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach, 0f);
        }

        public static Mesh Glint()
        {
            var facets = new Facets();
            for (int i = 0; i < 8; i++)
            {
                Vector3 a = GlintPoint(i);
                Vector3 b = GlintPoint(i + 1);
                facets.Tri(Vector3.zero, b, a, Color.white);
            }
            return Keep(facets.ToMesh("Glint"));
        }

        static Vector3 GlintPoint(int i)
        {
            float angle = i * Mathf.PI / 4f;
            float reach = i % 2 != 0 ? 0.085f : i % 4 == 0 ? 0.34f : 0.5f;
            return new Vector3(Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach, 0f);
        }

        public static Mesh Gem()
        {
            var facets = new Facets();
            Vector3[] belt = { new Vector3(0.3f, 0f, 0f), new Vector3(0f, 0.3f, 0f), new Vector3(-0.3f, 0f, 0f), new Vector3(0f, -0.3f, 0f) };
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = belt[i];
                Vector3 b = belt[(i + 1) % 4];
                facets.Outward(a, b, new Vector3(0f, 0f, 0.5f), Vector3.zero, Tone(i % 2 == 0 ? 1f : 0.82f));
                facets.Outward(a, b, new Vector3(0f, 0f, -0.5f), Vector3.zero, Tone(i % 2 == 0 ? 0.9f : 0.74f));
            }
            return Keep(facets.ToMesh("Gem"));
        }

        static readonly Vector2[] petalEdge = { new Vector2(0.05f, 0f), new Vector2(0.27f, 0.26f), new Vector2(0.43f, 0.58f), new Vector2(0.36f, 0.86f), new Vector2(0.15f, 1f), new Vector2(0f, 0.87f) };

        static void Petal(Facets facets, Matrix4x4 place, float cup, float arch, Color root, Color tip)
        {
            float[] spine = { 0f, 0.3f, 0.62f, 0.87f };
            for (int side = -1; side <= 1; side += 2)
            {
                var outer = new Vector3[petalEdge.Length];
                for (int i = 0; i < outer.Length; i++) outer[i] = place.MultiplyPoint3x4(Curl(petalEdge[i].x * side, petalEdge[i].y, cup, arch));
                var inner = new Vector3[spine.Length];
                for (int i = 0; i < inner.Length; i++) inner[i] = place.MultiplyPoint3x4(Curl(0f, spine[i], cup, arch));
                float shade = side > 0 ? 1f : 0.9f;
                Leaf(facets, inner[0], outer[0], outer[1], side, Tone(shade * 0.94f, root));
                Leaf(facets, inner[0], outer[1], inner[1], side, Tone(shade * 0.98f, root));
                Leaf(facets, inner[1], outer[1], outer[2], side, Tone(shade, Color.Lerp(root, tip, 0.45f)));
                Leaf(facets, inner[1], outer[2], inner[2], side, Tone(shade * 0.96f, Color.Lerp(root, tip, 0.55f)));
                Leaf(facets, inner[2], outer[2], outer[3], side, Tone(shade, tip));
                Leaf(facets, inner[2], outer[3], outer[4], side, Tone(shade * 0.97f, tip));
                Leaf(facets, inner[2], outer[4], outer[5], side, Tone(shade, tip));
            }
        }

        static void Leaf(Facets facets, Vector3 a, Vector3 b, Vector3 c, int side, Color color)
        {
            if (side > 0) facets.Tri(a, b, c, color);
            else facets.Tri(a, c, b, color);
        }

        static Vector3 Curl(float x, float y, float cup, float arch) => new Vector3(x, y, x * x * cup * 2.6f - Mathf.Sin(y * Mathf.PI) * arch);

        public static Mesh Petal()
        {
            var facets = new Facets();
            Petal(facets, Matrix4x4.Translate(new Vector3(0f, -0.5f, 0f)), 0.75f, 0.17f, new Color(1f, 0.5f, 0.64f), Color.white);
            return Keep(facets.ToMesh("Petal"));
        }

        public static Mesh Blossom()
        {
            var facets = new Facets();
            for (int i = 0; i < 5; i++)
            {
                Matrix4x4 place = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, i * 72f) * Quaternion.Euler(26f, 0f, 0f)) * Matrix4x4.TRS(new Vector3(0f, 0.05f, 0f), Quaternion.identity, new Vector3(0.5f, 0.45f, 0.45f));
                Petal(facets, place, 0.6f, 0.12f, new Color(1f, 0.46f, 0.62f), Color.white);
            }
            var pollen = new Color(1f, 0.78f, 0.2f, 1f);
            var peak = new Vector3(0f, 0f, 0.13f);
            for (int i = 0; i < 6; i++)
            {
                Vector3 a = Quaternion.Euler(0f, 0f, i * 60f) * new Vector3(0.105f, 0f, 0.035f);
                Vector3 b = Quaternion.Euler(0f, 0f, i * 60f + 60f) * new Vector3(0.105f, 0f, 0.035f);
                facets.Tri(a, b, peak, Tone(i % 2 == 0 ? 1f : 0.86f, pollen));
            }
            return Keep(facets.ToMesh("Blossom"));
        }

        public static Mesh Bolt(int variant)
        {
            var random = new System.Random(771 + variant * 37);
            var points = new List<Vector3>();
            var tangents = new List<Vector3>();
            var shapes = new List<Vector2>();
            var spans = new List<Vector2>();
            var order = new List<int>();
            float reach = 78f + variant * 16f;
            const int steps = 10;
            var spine = new Vector3[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float kick = i % 2 == 0 ? 1f : -1f;
                float calm = Mathf.Min(1f, Mathf.Min(t, 1f - t) * 5f + 0.25f);
                float swerve = kick * Mathf.Lerp(3f, 9f, (float)random.NextDouble()) * calm;
                float lift = 1f + ((float)random.NextDouble() * 0.2f - 0.04f) * calm;
                spine[i] = Quaternion.Euler(swerve, Mathf.Lerp(-0.5f, 0.5f, t) * reach, 0f) * Vector3.forward * lift;
            }
            Ribbon(spine, 0f, 1f, 0.12f, points, tangents, shapes, spans, order);
            for (int branch = 0; branch < 2; branch++)
            {
                int from = 3 + branch * 3 + variant % 2;
                float turn = branch == 0 ? 1f : -1f;
                Vector3 ahead = (spine[from + 1] - spine[from]).normalized;
                Vector3 across = Vector3.Cross(spine[from].normalized, ahead) * turn;
                var twig = new Vector3[4];
                twig[0] = spine[from];
                for (int k = 1; k < 4; k++)
                {
                    Vector3 way = ahead * Mathf.Lerp(0.07f, 0.13f, (float)random.NextDouble()) + across * (k % 2 == 0 ? 0.05f : 0.16f);
                    twig[k] = (twig[k - 1] + way).normalized * (twig[k - 1].magnitude + 0.02f);
                }
                float at = from / (float)steps;
                Ribbon(twig, at, at + 0.22f, 0.075f, points, tangents, shapes, spans, order);
            }
            var mesh = new Mesh { name = "Bolt" + variant };
            mesh.SetVertices(points);
            mesh.SetNormals(tangents);
            var colors = new Color32[points.Count];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            mesh.SetColors(colors);
            mesh.SetUVs(0, shapes);
            mesh.SetUVs(1, spans);
            mesh.SetTriangles(order, 0);
            mesh.RecalculateBounds();
            return Keep(mesh);
        }

        static void Ribbon(
            Vector3[] line,
            float from,
            float to,
            float width,
            List<Vector3> points,
            List<Vector3> tangents,
            List<Vector2> shapes,
            List<Vector2> spans,
            List<int> order
        )
        {
            for (int i = 0; i < line.Length - 1; i++)
            {
                Vector3 along = (line[i + 1] - line[i]).normalized;
                int start = points.Count;
                for (int end = 0; end < 2; end++)
                {
                    float t = (i + end) / (float)(line.Length - 1);
                    Vector3 before = i + end > 0 ? (line[i + end] - line[i + end - 1]).normalized : along;
                    Vector3 after = i + end < line.Length - 1 ? (line[i + end + 1] - line[i + end]).normalized : along;
                    Vector3 bisector = (before + after).normalized;
                    float half = width * (0.28f + 0.72f * Mathf.Sin(Mathf.PI * Mathf.Clamp(from > 0f ? 0.5f + t * 0.5f : t, 0.03f, 0.97f)));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        points.Add(line[i + end]);
                        tangents.Add(bisector);
                        shapes.Add(new Vector2(side, half));
                        spans.Add(new Vector2(Mathf.Lerp(from, to, t), line[i + end].magnitude));
                    }
                }
                order.AddRange(new[] { start, start + 1, start + 2, start + 2, start + 1, start + 3 });
            }
        }
    }
}
