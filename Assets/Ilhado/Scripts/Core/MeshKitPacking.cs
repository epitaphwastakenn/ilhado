using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class MeshKit
    {
        const int weldWindow = 10;
        const int shortIndexLimit = 65000;

        struct Packed
        {
            public Vector3 position;
            public uint normal;
            public uint trait;
            public uint paint;
        }

        static readonly VertexAttributeDescriptor[] packing =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm16, 2)
        };

        static uint Byte(float value) => (uint)(Mathf.RoundToInt(Mathf.Clamp(value, -1f, 1f) * 127f) & 0xff);

        static uint Short(float value) => (uint)Mathf.RoundToInt(Mathf.Clamp01(value) * 65535f);

        sealed class Piece
        {
            public Packed[] points;
            public int size;
            public int[] corners;
            public int written;
            public Bounds bounds;
            public readonly List<MeshLodRange> levels = new List<MeshLodRange>(3);

            public Mesh ToMesh(string name)
            {
                var mesh = new Mesh { name = name, indexFormat = size > shortIndexLimit ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertexBufferParams(size, packing);
                mesh.SetVertexBufferData(points, 0, 0, size);
                mesh.SetTriangles(corners, 0, written, 0, false);
                mesh.SetSubMesh(0, new SubMeshDescriptor(0, written) { bounds = bounds, firstVertex = 0, vertexCount = size }, MeshUpdateFlags.DontRecalculateBounds);
                if (levels.Count > 1)
                {
                    mesh.lodCount = levels.Count;
                    mesh.SetLods(levels, 0);
                }
                mesh.bounds = bounds;
                Stash<Packed>.Return(points);
                Stash<int>.Return(corners);
                return mesh;
            }
        }

        public sealed class Packing
        {
            readonly Task<List<Piece>> work;
            readonly string name;

            public Task task => work;
            public bool isDone => work.IsCompleted;

            public Packing(MeshKit kit, string name, float cell, float[] sizes)
            {
                this.name = name;
                int points = kit.vertices.Count;
                int corners = kit.indices.Count;
                Vector3[] positions = Stash<Vector3>.Rent(points);
                Vector3[] directions = Stash<Vector3>.Rent(points);
                Vector2[] tones = Stash<Vector2>.Rent(points);
                int[] sources = Stash<int>.Rent(corners);
                kit.vertices.CopyTo(positions);
                kit.normals.CopyTo(directions);
                kit.uvs.CopyTo(tones);
                kit.indices.CopyTo(sources);
                MatterSkin skin = kit.matter;
                float floor = kit.floor;
                work = Task.Run(() => Prepare(points, corners / 3, cell, sizes, positions, directions, tones, sources, skin, floor));
            }

            public int count => work.Result.Count;

            public void Finish(List<Mesh> output)
            {
                for (int i = 0; i < count; i++) output.Add(Take(i));
            }

            public Mesh Take(int index)
            {
                Mesh mesh = work.Result[index].ToMesh(name);
                work.Result[index] = null;
                return mesh;
            }
        }

        public void Pack(string name, float cell, List<Mesh> output, float[] sizes = null)
        {
            if (indices.Count >= 3) new Packing(this, name, cell, sizes).Finish(output);
        }

        public Mesh Pack(string name) => new Packing(this, name, 0f, null).Take(0);

        static List<Piece> Prepare(
            int points,
            int count,
            float cell,
            float[] sizes,
            Vector3[] positions,
            Vector3[] directions,
            Vector2[] tones,
            int[] sources,
            MatterSkin skin,
            float floor)
        {
            int[] order = Stash<int>.Rent(count);
            Packed[] raw = Stash<Packed>.Rent(points);
            if (floor != 0f) for (int i = 0; i < points; i++) positions[i].y -= floor;
            Compress(points, positions, directions, tones, raw);
            if (skin != MatterSkin.None) points = Dress(points, count * 3, positions, tones, sources, skin, ref raw);
            int[] remap = Stash<int>.Rent(points);
            for (int i = 0; i < points; i++) remap[i] = -1;
            Stash<Vector3>.Return(positions);
            Stash<Vector3>.Return(directions);
            Stash<Vector2>.Return(tones);
            List<int> ends = Sort(cell, count, sources, raw, order);
            var output = new List<Piece>(ends.Count);
            int start = 0;
            for (int i = 0; i < ends.Count; i++)
            {
                output.Add(Weld(order, start, ends[i], sources, raw, remap, points, sizes));
                start = ends[i];
            }
            Stash<int>.Return(order);
            Stash<int>.Return(remap);
            Stash<int>.Return(sources);
            Stash<Packed>.Return(raw);
            return output;
        }

        static void Compress(int count, Vector3[] positions, Vector3[] directions, Vector2[] tones, Packed[] raw)
        {
            var normal = new Vector3(float.NaN, 0f, 0f);
            var uv = new Vector2(float.NaN, 0f);
            uint facing = 0;
            uint paint = 0;
            for (int i = 0; i < count; i++)
            {
                Vector3 direction = directions[i];
                if (direction.x != normal.x || direction.y != normal.y || direction.z != normal.z)
                {
                    normal = direction;
                    facing = Byte(normal.x) | Byte(normal.y) << 8 | Byte(normal.z) << 16;
                }
                Vector2 tone = tones[i];
                if (tone.x != uv.x || tone.y != uv.y)
                {
                    uv = tone;
                    paint = Short(uv.x) | Short(uv.y) << 16;
                }
                raw[i] = new Packed { position = positions[i], normal = facing, paint = paint };
            }
        }

        static List<int> Sort(float cell, int count, int[] sources, Packed[] raw, int[] order)
        {
            var ends = new List<int>();
            if (cell <= 0f)
            {
                for (int i = 0; i < count; i++) order[i] = i;
                ends.Add(count);
                return ends;
            }
            int[] owner = Stash<int>.Rent(count);
            var cells = new Dictionary<Vector2Int, int>();
            var last = new Vector2Int(int.MinValue, 0);
            int current = 0;
            for (int i = 0; i < count; i++)
            {
                Vector3 corner = raw[sources[i * 3]].position;
                var key = new Vector2Int(Mathf.FloorToInt(corner.x / cell), Mathf.FloorToInt(corner.z / cell));
                if (key.x != last.x || key.y != last.y)
                {
                    last = key;
                    if (!cells.TryGetValue(key, out current))
                    {
                        cells[key] = current = ends.Count;
                        ends.Add(0);
                    }
                }
                owner[i] = current;
                ends[current]++;
            }
            var next = new int[ends.Count];
            int total = 0;
            for (int i = 0; i < ends.Count; i++)
            {
                next[i] = total;
                total += ends[i];
                ends[i] = total;
            }
            for (int i = 0; i < count; i++) order[next[owner[i]]++] = i;
            Stash<int>.Return(owner);
            return ends;
        }

        static Piece Weld(
            int[] order,
            int from,
            int to,
            int[] sources,
            Packed[] raw,
            int[] remap,
            int known,
            float[] sizes)
        {
            Packed[] points = Stash<Packed>.Rent(Mathf.Min(known, (to - from) * 3));
            int[] corners = Stash<int>.Rent((to - from) * 3);
            int size = 0;
            int written = 0;
            var low = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var high = -low;
            for (int i = from; i < to; i++)
            {
                int first = order[i] * 3;
                for (int k = 0; k < 3; k++)
                {
                    int source = sources[first + k];
                    int target = remap[source];
                    if (target < 0)
                    {
                        ref Packed point = ref raw[source];
                        for (int back = size - 1; back >= 0 && back >= size - weldWindow; back--)
                        {
                            ref Packed near = ref points[back];
                            if (near.position.x != point.position.x || near.position.y != point.position.y || near.position.z != point.position.z || near.normal != point.normal || near.paint != point.paint || near.trait != point.trait) continue;
                            target = back;
                            break;
                        }
                        if (target < 0)
                        {
                            target = size++;
                            points[target] = point;
                            low = Vector3.Min(low, point.position);
                            high = Vector3.Max(high, point.position);
                        }
                        remap[source] = target;
                    }
                    corners[written++] = target;
                }
            }
            for (int i = from; i < to; i++)
            {
                int first = order[i] * 3;
                for (int k = 0; k < 3; k++) remap[sources[first + k]] = -1;
            }
            var piece = new Piece { points = points, size = size, bounds = new Bounds((low + high) * 0.5f, high - low) };
            if (sizes != null && written > leveledAbove * 3) written = Level(points, size, ref corners, written, sizes, piece.levels);
            piece.corners = corners;
            piece.written = written;
            return piece;
        }
    }
}
