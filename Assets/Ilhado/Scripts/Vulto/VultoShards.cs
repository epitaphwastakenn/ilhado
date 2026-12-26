using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    internal sealed class VultoShards
    {
        const int nearby = 3;
        const float jitter = 0.86f;

        struct Point
        {
            public Vector3 corner;
            public Vector3 kind;
            public Vector4 heart;
            public Vector4 luck;
        }

        readonly List<Point> points = new List<Point>(120000);
        readonly List<int> triangles = new List<int>(240000);
        Task work;

        public float aspect { get; private set; }
        public Vector2 cell { get; private set; }
        public Mesh mesh { get; private set; }
        public bool spent { get; private set; }

        public static VultoShards Prepare(float aspect, int count, int plates)
        {
            var shards = new VultoShards { aspect = aspect };
            shards.work = Task.Run(() => shards.Break(count, plates));
            return shards;
        }

        public bool Ready()
        {
            if (mesh != null) return true;
            if (work == null || !work.IsCompleted) return false;
            if (work.IsFaulted) return false;
            Upload();
            return true;
        }

        public void Finish()
        {
            if (work != null && !work.IsCompleted) work.Wait(400);
            Ready();
        }

        public void Release()
        {
            if (mesh != null) Object.Destroy(mesh);
            mesh = null;
            work = null;
            spent = true;
        }

        void Upload()
        {
            var layout = new[]
            {
                new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
                new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4)
            };
            const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
            mesh = new Mesh { name = "Cacos", hideFlags = HideFlags.DontSave };
            mesh.SetVertexBufferParams(points.Count, layout);
            mesh.SetVertexBufferData(points, 0, 0, points.Count, 0, quiet);
            mesh.SetIndexBufferParams(triangles.Count, IndexFormat.UInt32);
            mesh.SetIndexBufferData(triangles, 0, 0, triangles.Count, quiet);
            mesh.SetSubMesh(0, new SubMeshDescriptor(0, triangles.Count), quiet);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 8000f);
            mesh.UploadMeshData(true);
            points.Clear();
            points.TrimExcess();
            triangles.Clear();
            triangles.TrimExcess();
        }

        void Break(int count, int plateCount)
        {
            var random = new System.Random(41);
            Seeds(count, random, out int wide, out int tall, out Vector2[] seeds);
            Seeds(plateCount, random, out int broad, out int high, out Vector2[] plates);
            cell = new Vector2(1f / wide, 1f / tall);
            var cellShape = new List<Vector2>(16);
            var scratch = new List<Vector2>(16);
            for (int y = 0; y < tall; y++)
            {
                for (int x = 0; x < wide; x++)
                {
                    Vector2 seed = seeds[y * wide + x];
                    cellShape.Clear();
                    cellShape.Add(new Vector2(0f, 0f));
                    cellShape.Add(new Vector2(aspect, 0f));
                    cellShape.Add(new Vector2(aspect, 1f));
                    cellShape.Add(new Vector2(0f, 1f));
                    for (int v = -nearby; v <= nearby; v++)
                    {
                        for (int u = -nearby; u <= nearby; u++)
                        {
                            int column = x + u;
                            int row = y + v;
                            if (u == 0 && v == 0 || column < 0 || row < 0 || column >= wide || row >= tall) continue;
                            Clip(cellShape, scratch, seed, seeds[row * wide + column]);
                        }
                    }
                    if (cellShape.Count < 3) continue;
                    Vector2 heart = Vector2.zero;
                    foreach (Vector2 corner in cellShape) heart += corner;
                    heart /= cellShape.Count;
                    Vector2 plate = Nearest(plates, broad, high, heart);
                    Add(cellShape, heart, plate, new Vector4((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble()));
                }
            }
        }

        void Seeds(int count, System.Random random, out int wide, out int tall, out Vector2[] seeds)
        {
            tall = Mathf.Max(3, Mathf.RoundToInt(Mathf.Sqrt(count / aspect)));
            wide = Mathf.Max(3, Mathf.RoundToInt(tall * aspect));
            seeds = new Vector2[wide * tall];
            for (int y = 0; y < tall; y++)
            {
                for (int x = 0; x < wide; x++)
                {
                    float shift = (y % 2 == 0 ? 0.25f : -0.25f) + 0.5f;
                    float u = (x + shift + ((float)random.NextDouble() - 0.5f) * jitter) / wide;
                    float v = (y + 0.5f + ((float)random.NextDouble() - 0.5f) * jitter) / tall;
                    seeds[y * wide + x] = new Vector2(u * aspect, v);
                }
            }
        }

        Vector2 Nearest(Vector2[] plates, int wide, int tall, Vector2 spot)
        {
            int column = Mathf.Clamp((int)(spot.x / aspect * wide), 0, wide - 1);
            int row = Mathf.Clamp((int)(spot.y * tall), 0, tall - 1);
            Vector2 best = plates[row * wide + column];
            float least = float.MaxValue;
            for (int v = -2; v <= 2; v++)
            {
                for (int u = -2; u <= 2; u++)
                {
                    int x = column + u;
                    int y = row + v;
                    if (x < 0 || y < 0 || x >= wide || y >= tall) continue;
                    float away = (plates[y * wide + x] - spot).sqrMagnitude;
                    if (away >= least) continue;
                    least = away;
                    best = plates[y * wide + x];
                }
            }
            return best;
        }

        static void Clip(List<Vector2> shape, List<Vector2> scratch, Vector2 seed, Vector2 other)
        {
            Vector2 way = other - seed;
            float limit = Vector2.Dot((seed + other) * 0.5f, way);
            scratch.Clear();
            for (int i = 0; i < shape.Count; i++)
            {
                Vector2 a = shape[i];
                Vector2 b = shape[(i + 1) % shape.Count];
                float before = Vector2.Dot(a, way) - limit;
                float after = Vector2.Dot(b, way) - limit;
                if (before <= 0f) scratch.Add(a);
                if (before < 0f && after > 0f || before > 0f && after < 0f) scratch.Add(a + (b - a) * (before / (before - after)));
            }
            shape.Clear();
            shape.AddRange(scratch);
        }

        Vector2 Uv(Vector2 spot) => new Vector2(spot.x / aspect, spot.y);

        void Add(List<Vector2> shape, Vector2 heart, Vector2 plate, Vector4 luck)
        {
            Vector2 middle = Uv(heart);
            Vector2 owner = Uv(plate);
            var pack = new Vector4(middle.x, middle.y, owner.x, owner.y);
            int count = shape.Count;
            for (int side = 0; side < 2; side++)
            {
                int first = points.Count;
                for (int i = 0; i < count; i++)
                {
                    Vector2 corner = Uv(shape[i]);
                    points.Add(new Point { corner = new Vector3(corner.x, corner.y, side), kind = new Vector3(0f, 0f, side * 2f), heart = pack, luck = luck });
                }
                for (int i = 2; i < count; i++)
                {
                    triangles.Add(first);
                    triangles.Add(side == 0 ? first + i : first + i - 1);
                    triangles.Add(side == 0 ? first + i - 1 : first + i);
                }
            }
            for (int i = 0; i < count; i++)
            {
                Vector2 a = Uv(shape[i]);
                Vector2 b = Uv(shape[(i + 1) % count]);
                Vector2 along = (shape[(i + 1) % count] - shape[i]).normalized;
                var kind = new Vector3(along.y, -along.x, 1f);
                int first = points.Count;
                points.Add(new Point { corner = new Vector3(a.x, a.y, 0f), kind = kind, heart = pack, luck = luck });
                points.Add(new Point { corner = new Vector3(b.x, b.y, 0f), kind = kind, heart = pack, luck = luck });
                points.Add(new Point { corner = new Vector3(a.x, a.y, 1f), kind = kind, heart = pack, luck = luck });
                points.Add(new Point { corner = new Vector3(b.x, b.y, 1f), kind = kind, heart = pack, luck = luck });
                triangles.Add(first);
                triangles.Add(first + 1);
                triangles.Add(first + 2);
                triangles.Add(first + 1);
                triangles.Add(first + 3);
                triangles.Add(first + 2);
            }
        }
    }
}
