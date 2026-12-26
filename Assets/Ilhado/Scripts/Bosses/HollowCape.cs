using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class HollowCape : MonoBehaviour
    {
        const int columns = 13;
        const int rows = 13;
        const int bodyCount = 6;
        const float gravity = 15f;
        const float drag = 1.7f;
        const float outwards = 2.2f;
        const float backwards = 1.1f;

        static readonly float[] across = { -1f, -0.9f, -0.83f, -0.63f, -0.42f, -0.21f, 0f, 0.21f, 0.42f, 0.63f, 0.83f, 0.9f, 1f };
        static readonly int[] ragged = { 1, 1, 3, 0, 1, 2, 0, 2, 1, 0, 3, 1 };

        struct Body
        {
            public Vector3 from;
            public Vector3 to;
            public float near;
            public float far;
        }

        public MeshFilter filter;
        public Renderer cloth;
        public float length = 8.7f;
        public float topWidth = 3f;
        public float bottomWidth = 7.4f;
        public Vector3 collar = new Vector3(0f, 2.3f, -1.26f);
        public float thickness = 0.05f;

        readonly Vector3[] points = new Vector3[columns * rows];
        readonly Vector3[] before = new Vector3[columns * rows];
        readonly Vector3[] facing = new Vector3[columns * rows];
        readonly float[] widths = new float[rows];
        readonly Body[] bodies = new Body[bodyCount];
        Mesh mesh;
        Vector3[] vertices;
        Vector3[] normals;
        int[] sources;
        float[] sides;
        bool ready;
        bool known;
        float clock;
        float floorHere;
        float floorBack;

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        static int At(int row, int column) => row * columns + column;

        public void Shield(int index, Vector3 from, Vector3 to, float near, float far) => bodies[index] = new Body { from = from, to = to, near = near, far = far };

        Vector3 Pin(Vector3 chest, Quaternion turn, int column)
        {
            float u = across[column];
            return chest + turn * (collar + new Vector3(u * topWidth * 0.5f, 0.1f - 0.26f * u * u, 0.62f * u * u));
        }

        public void Drive(Vector3 chest, Quaternion turn, BossBase owner, float gone)
        {
            if (!ready) Weave();
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (!known || (points[At(0, columns / 2)] - Pin(chest, turn, columns / 2)).sqrMagnitude > 64f) Drape(chest, turn);
            clock += dt;
            floorHere = owner.GroundHeight(chest);
            floorBack = owner.GroundHeight(chest - turn * Vector3.forward * 4f);
            int steps = dt > 0.026f ? 2 : 1;
            int passes = cloth.isVisible ? 6 : 2;
            for (int s = 0; s < steps; s++) Step(dt / steps, passes, chest, turn);
            if (cloth.isVisible || gone > 0f) Shape(gone);
            else transform.position = points[At(0, columns / 2)];
        }

        void Drape(Vector3 chest, Quaternion turn)
        {
            known = true;
            float step = length / (rows - 1f);
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    Vector3 point = Pin(chest, turn, c) + turn * new Vector3(across[c] * 0.5f * (widths[r] - topWidth), 0f, -0.16f * r) + Vector3.down * (step * r);
                    points[At(r, c)] = before[At(r, c)] = point;
                }
            }
        }

        void Step(float dt, int passes, Vector3 chest, Quaternion turn)
        {
            float keep = Mathf.Exp(-drag * dt);
            float square = dt * dt;
            Vector3 back = turn * Vector3.back;
            Vector3 side = turn * Vector3.right;
            Vector3 fall = Vector3.down * (gravity * square);
            for (int r = 1; r < rows; r++)
            {
                float share = r / (float)rows * square;
                for (int c = 0; c < columns; c++)
                {
                    int i = At(r, c);
                    Vector3 held = points[i];
                    float gust = Mathf.Sin(clock * 1.7f + c * 0.55f - r * 0.35f) * 0.8f + Mathf.Sin(clock * 0.9f + c * 0.21f) * 0.6f;
                    points[i] = held + (held - before[i]) * keep + fall + back * ((gust * 1.6f + backwards) * share) + side * (across[c] * outwards * share);
                    before[i] = held;
                }
            }
            for (int c = 0; c < columns; c++) points[At(0, c)] = Pin(chest, turn, c);
            float step = length / (rows - 1f);
            Vector3 ahead = turn * Vector3.forward;
            for (int pass = 0; pass < passes; pass++)
            {
                for (int r = 0; r < rows; r++)
                {
                    float half = widths[r] * 0.5f;
                    for (int c = 0; c < columns; c++)
                    {
                        if (r + 1 < rows) Tie(At(r, c), At(r + 1, c), step, r == 0, 0.5f);
                        if (r == 0) continue;
                        if (c + 1 < columns) Tie(At(r, c), At(r, c + 1), half * (across[c + 1] - across[c]), false, 0.9f);
                        if (c + 2 < columns) Spread(At(r, c), At(r, c + 2), half * (across[c + 2] - across[c]) * 0.93f);
                        if (r + 2 < rows) Spread(At(r, c), At(r + 2, c), step * 1.7f);
                    }
                }
                if ((pass & 1) == 0 && pass + 1 < passes) continue;
                for (int i = columns; i < points.Length; i++) Push(i, chest, ahead);
            }
        }

        void Tie(int a, int b, float rest, bool pinned, float stiffness)
        {
            Vector3 gap = points[b] - points[a];
            float distance = gap.magnitude;
            if (distance < 0.0001f) return;
            Vector3 fix = gap * ((distance - rest) / distance * (distance < rest ? stiffness : 1f));
            if (pinned)
            {
                points[b] -= fix;
                return;
            }
            points[a] += fix * 0.5f;
            points[b] -= fix * 0.5f;
        }

        void Spread(int a, int b, float least)
        {
            Vector3 gap = points[b] - points[a];
            float square = gap.sqrMagnitude;
            if (square >= least * least || square < 0.00000001f) return;
            float distance = Mathf.Sqrt(square);
            Vector3 fix = gap * ((distance - least) / distance * 0.5f);
            points[a] += fix;
            points[b] -= fix;
        }

        void Push(int i, Vector3 chest, Vector3 ahead)
        {
            Vector3 point = points[i];
            for (int k = 0; k < bodyCount; k++)
            {
                Body body = bodies[k];
                if (body.near <= 0f) continue;
                Vector3 axis = body.to - body.from;
                float t = Mathf.Clamp01(Vector3.Dot(point - body.from, axis) / Mathf.Max(0.0001f, axis.sqrMagnitude));
                float radius = Mathf.Lerp(body.near, body.far, t);
                Vector3 away = point - (body.from + axis * t);
                float square = away.sqrMagnitude;
                if (square >= radius * radius || square < 0.00000001f) continue;
                float distance = Mathf.Sqrt(square);
                point += away * ((radius - distance) / distance);
            }
            float floor = Mathf.Lerp(floorHere, floorBack, Mathf.Clamp01(Vector3.Dot(chest - point, ahead) * 0.25f)) + 0.09f;
            if (point.y < floor)
            {
                point.y = floor;
                before[i] = Vector3.Lerp(before[i], point, 0.35f);
            }
            points[i] = point;
        }

        void Weave()
        {
            ready = true;
            for (int r = 0; r < rows; r++) widths[r] = Mathf.Lerp(topWidth, bottomWidth, Mathf.Pow(r / (rows - 1f), 0.62f));
            var source = new List<int>();
            var side = new List<float>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            Vector2 red = Palette.Uv(Swatch.CastleBanner);
            Vector2 wine = Palette.Uv(Swatch.CastleBannerDark);
            Vector2 gold = Palette.Uv(Swatch.AgedGold);
            Vector2 fur = Palette.Uv(Swatch.OldBone);
            for (int face = 0; face < 2; face++)
            {
                for (int c = 0; c < columns - 1; c++)
                {
                    int last = rows - 1 - ragged[c];
                    for (int r = 0; r <= last; r++)
                    {
                        bool tooth = r == last;
                        if (tooth && r >= rows - 1) continue;
                        Vector2 tone = face == 1 ? wine : c == 0 || c == columns - 2 ? fur : c == 1 || c == columns - 3 ? gold : tooth ? wine : red;
                        int first = source.Count;
                        int[] corners = tooth ? new[] { At(r, c), At(r, c + 1), At(r + 1, c + c % 2) } : new[] { At(r, c), At(r, c + 1), At(r + 1, c + 1), At(r + 1, c) };
                        for (int k = 0; k < corners.Length; k++)
                        {
                            source.Add(corners[k]);
                            side.Add(face == 0 ? 1f : -1f);
                            uvs.Add(tone);
                        }
                        for (int k = 1; k + 1 < corners.Length; k++)
                        {
                            triangles.Add(first);
                            triangles.Add(first + (face == 0 ? k : k + 1));
                            triangles.Add(first + (face == 0 ? k + 1 : k));
                        }
                    }
                }
            }
            sources = source.ToArray();
            sides = side.ToArray();
            vertices = new Vector3[sources.Length];
            normals = new Vector3[sources.Length];
            mesh = new Mesh { name = "CapaDoRei" };
            mesh.MarkDynamic();
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            filter.sharedMesh = mesh;
        }

        void Shape(float gone)
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    Vector3 wide = points[At(r, Mathf.Min(c + 1, columns - 1))] - points[At(r, Mathf.Max(c - 1, 0))];
                    Vector3 down = points[At(Mathf.Min(r + 1, rows - 1), c)] - points[At(Mathf.Max(r - 1, 0), c)];
                    Vector3 normal = Vector3.Cross(wide, down);
                    facing[At(r, c)] = normal.sqrMagnitude > 0.000001f ? normal.normalized : Vector3.up;
                }
            }
            Vector3 origin = points[At(0, columns / 2)];
            transform.SetPositionAndRotation(origin, Quaternion.identity);
            Vector3 sink = Vector3.down * (gone * gone * 2.6f);
            var low = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 high = -low;
            for (int i = 0; i < sources.Length; i++)
            {
                int s = sources[i];
                Vector3 normal = facing[s] * sides[i];
                Vector3 local = points[s] - origin + normal * (thickness * 0.5f) + sink;
                vertices[i] = local;
                normals[i] = normal;
                low = Vector3.Min(low, local);
                high = Vector3.Max(high, local);
            }
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.bounds = new Bounds((low + high) * 0.5f, high - low);
        }
    }
}
