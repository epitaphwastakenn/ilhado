using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class BuildingCutter
    {
        const int boxVertices = 36;
        const float leastArea = 0.0006f;

        readonly Plane[] planes;
        readonly List<Vector3> points = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Vector2> paints = new List<Vector2>();
        readonly List<int> order = new List<int>();
        readonly List<Vector3> rim = new List<Vector3>();

        BuildingCutter(Plane[] planes)
        {
            this.planes = planes;
        }

        public static MeshKit Cut(System.Action<MeshKit> build, params Plane[] planes) => Cut(build, 0f, planes);

        public static MeshKit Cut(System.Action<MeshKit> build, float scatter, params Plane[] planes)
        {
            var source = new MeshKit();
            build(source);
            return Cut(source.ToMesh("corte"), scatter, planes);
        }

        public static MeshKit Cut(Mesh mesh, float scatter, params Plane[] planes)
        {
            var cutter = new BuildingCutter((Plane[])planes.Clone());
            Vector3[] vertices = mesh.vertices;
            Vector2[] uvs = mesh.uv;
            for (int start = 0; start < vertices.Length; start += boxVertices)
            {
                int step = start == 0 ? 3 : start / boxVertices % 3;
                for (int i = 0; i < planes.Length; i++) cutter.planes[i] = new Plane(planes[i].normal, planes[i].normal * (-planes[i].distance - step * scatter));
                cutter.Solid(vertices, uvs[start], start);
            }
            var result = new MeshKit();
            result.Weave(cutter.points.ToArray(), cutter.normals.ToArray(), cutter.paints.ToArray(), cutter.order.ToArray(), Vector3.zero);
            return result;
        }

        void Solid(Vector3[] vertices, Vector2 paint, int start)
        {
            var faces = new List<List<Vector3>>();
            for (int i = start; i < start + boxVertices; i += 3) faces.Add(new List<Vector3> { vertices[i], vertices[i + 1], vertices[i + 2] });
            foreach (Plane plane in planes)
            {
                rim.Clear();
                var kept = new List<List<Vector3>>();
                foreach (List<Vector3> face in faces)
                {
                    List<Vector3> part = Trim(face, plane);
                    if (part.Count >= 3) kept.Add(part);
                }
                List<Vector3> cap = Cap(plane.normal);
                if (cap != null) kept.Add(cap);
                faces = kept;
            }
            float area = 0f;
            foreach (List<Vector3> face in faces) area += Normal(face).magnitude * 0.5f;
            if (area < leastArea) return;
            foreach (List<Vector3> face in faces) Emit(face, paint);
        }

        List<Vector3> Trim(List<Vector3> face, Plane plane)
        {
            var part = new List<Vector3>();
            for (int i = 0; i < face.Count; i++)
            {
                Vector3 from = face[i];
                Vector3 to = face[(i + 1) % face.Count];
                float before = plane.GetDistanceToPoint(from);
                float after = plane.GetDistanceToPoint(to);
                if (before <= 0f) part.Add(from);
                if ((before < 0f && after > 0f) || (before > 0f && after < 0f))
                {
                    Vector3 crossing = Vector3.Lerp(from, to, before / (before - after));
                    part.Add(crossing);
                    rim.Add(crossing);
                }
                else if (before == 0f && after != 0f) rim.Add(from);
            }
            return part;
        }

        List<Vector3> Cap(Vector3 facing)
        {
            var corners = new List<Vector3>();
            foreach (Vector3 point in rim)
            {
                bool known = false;
                foreach (Vector3 corner in corners) known |= (corner - point).sqrMagnitude < 1e-9f;
                if (!known) corners.Add(point);
            }
            if (corners.Count < 3) return null;
            Vector3 middle = Vector3.zero;
            foreach (Vector3 corner in corners) middle += corner / corners.Count;
            Vector3 u = (corners[0] - middle).normalized;
            Vector3 v = Vector3.Cross(facing, u);
            corners.Sort((a, b) => Mathf.Atan2(Vector3.Dot(a - middle, v), Vector3.Dot(a - middle, u)).CompareTo(Mathf.Atan2(Vector3.Dot(b - middle, v), Vector3.Dot(b - middle, u))));
            if (Vector3.Dot(Normal(corners), facing) < 0f) corners.Reverse();
            return corners;
        }

        static Vector3 Normal(List<Vector3> face)
        {
            Vector3 total = Vector3.zero;
            for (int i = 1; i + 1 < face.Count; i++) total += Vector3.Cross(face[i] - face[0], face[i + 1] - face[0]);
            return total;
        }

        void Emit(List<Vector3> face, Vector2 paint)
        {
            Vector3 normal = Normal(face);
            if (normal.sqrMagnitude < 1e-12f) return;
            normal.Normalize();
            for (int i = 1; i + 1 < face.Count; i++)
            {
                if (Vector3.Cross(face[i] - face[0], face[i + 1] - face[0]).sqrMagnitude < 1e-14f) continue;
                foreach (Vector3 point in new[] { face[0], face[i], face[i + 1] })
                {
                    order.Add(points.Count);
                    points.Add(point);
                    normals.Add(normal);
                    paints.Add(paint);
                }
            }
        }
    }
}
