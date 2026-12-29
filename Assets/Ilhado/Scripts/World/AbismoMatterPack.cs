using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static partial class AbismoMatter
    {
        const int headSize = 4;
        const int entrySize = 44;
        const float unplace = 1f / placeGrain;
        const float unplan = 1f / planGrain;

        static readonly ConcurrentBag<AbismoRoll> rolls = new ConcurrentBag<AbismoRoll>();

        public sealed class Bale
        {
            public Bounds bounds;
            int vertices;
            int corners;
            int start;
            int length;
            bool twin;
            bool wide;
            NativeArray<Point> points;
            NativeArray<ushort> narrow;
            NativeArray<int> broad;

            internal static Bale[] Open(NativeArray<byte> source)
            {
                var head = new byte[headSize];
                NativeArray<byte>.Copy(source, 0, head, 0, headSize);
                var bales = new Bale[System.BitConverter.ToInt32(head, 0)];
                head = new byte[bales.Length * entrySize];
                NativeArray<byte>.Copy(source, headSize, head, 0, head.Length);
                for (int i = 0; i < bales.Length; i++)
                {
                    int at = i * entrySize;
                    float Number(int slot) => System.BitConverter.ToSingle(head, at + slot * 4);
                    int Whole(int slot) => System.BitConverter.ToInt32(head, at + slot * 4);
                    bales[i] = new Bale { vertices = Whole(0), corners = Whole(1), start = Whole(2), length = Whole(3), wide = Whole(0) > 65000, twin = Whole(10) != 0, bounds = new Bounds { center = new Vector3(Number(4), Number(5), Number(6)), extents = new Vector3(Number(7), Number(8), Number(9)) } };
                }
                return bales;
            }

            public void Prepare()
            {
                points = new NativeArray<Point>(vertices, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                if (wide) broad = new NativeArray<int>(corners, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                else narrow = new NativeArray<ushort>(corners, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
            }

            public void Unroll(NativeArray<byte> source)
            {
                if (!rolls.TryTake(out AbismoRoll roll)) roll = new AbismoRoll();
                roll.Fit(vertices, corners, length);
                NativeArray<byte>.Copy(source, start, roll.packed, 0, length);
                using (var inflate = new DeflateStream(new MemoryStream(roll.packed, 0, length), CompressionMode.Decompress))
                {
                    int size = AbismoRoll.SizeFor(vertices, corners);
                    for (int read = 0; read < size;)
                    {
                        int got = inflate.Read(roll.raw, read, size - read);
                        if (got <= 0) throw new EndOfStreamException("Malha guardada incompleta.");
                        read += got;
                    }
                }
                roll.Unfold(twin);
                for (int i = 0; i < vertices; i++)
                {
                    uint trait = roll.trait[i];
                    points[i] = new Point { position = new Vector3(roll.x[i] * unplace, roll.y[i] * unplace, roll.z[i] * unplace), normal = roll.normal[i], trait = new Color32((byte)trait, (byte)(trait >> 8), (byte)(trait >> 16), (byte)(trait >> 24)), paint = roll.paint[i], plan = new Vector2(roll.u[i] * unplan, roll.v[i] * unplan) };
                }
                if (wide) NativeArray<int>.Copy(roll.order, 0, broad, 0, corners);
                else for (int i = 0; i < corners; i++) narrow[i] = (ushort)roll.order[i];
                rolls.Add(roll);
            }

            public Mesh Raise(string name)
            {
                const MeshUpdateFlags silent = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers;
                var mesh = new Mesh { name = name };
                mesh.SetVertexBufferParams(vertices, layout);
                mesh.SetVertexBufferData(points, 0, 0, vertices, 0, silent);
                mesh.SetIndexBufferParams(corners, wide ? IndexFormat.UInt32 : IndexFormat.UInt16);
                if (wide) mesh.SetIndexBufferData(broad, 0, 0, corners, silent);
                else mesh.SetIndexBufferData(narrow, 0, 0, corners, silent);
                mesh.subMeshCount = 1;
                mesh.SetSubMesh(0, new SubMeshDescriptor(0, corners) { bounds = bounds, firstVertex = 0, vertexCount = vertices }, silent);
                mesh.bounds = bounds;
                Free();
                return mesh;
            }

            public void Free()
            {
                if (points.IsCreated) points.Dispose();
                if (narrow.IsCreated) narrow.Dispose();
                if (broad.IsCreated) broad.Dispose();
            }

            internal bool Same(Point[] other, int[] order)
            {
                if (corners != order.Length || vertices != other.Length) return false;
                for (int i = 0; i < corners; i++)
                {
                    Point one = points[wide ? broad[i] : narrow[i]];
                    Point two = other[order[i]];
                    if (one.position.x != two.position.x || one.position.y != two.position.y || one.position.z != two.position.z || one.normal != two.normal || one.paint != two.paint || one.plan.x != two.plan.x || one.plan.y != two.plan.y || Whole(one.trait) != Whole(two.trait)) return false;
                }
                return true;
            }
        }

        static uint Whole(Color32 color) => (uint)(color.r | color.g << 8 | color.b << 16 | color.a << 24);

        public static void ForgetRolls() => rolls.Clear();

        public static byte[] Pack(IReadOnlyList<Mesh> meshes, bool twin)
        {
            var sources = new Point[meshes.Count][];
            var orders = new int[meshes.Count][];
            var bodies = new byte[meshes.Count][];
            var head = new MemoryStream();
            var writer = new BinaryWriter(head);
            writer.Write(meshes.Count);
            int start = headSize + entrySize * meshes.Count;
            for (int m = 0; m < meshes.Count; m++)
            {
                Mesh mesh = meshes[m];
                if (!IsCompact(mesh)) throw new System.InvalidOperationException("Malha fora do formato: " + mesh.name);
                using (Mesh.MeshDataArray data = Mesh.AcquireReadOnlyMeshData(mesh)) sources[m] = data[0].GetVertexData<Point>(0).ToArray();
                orders[m] = mesh.triangles;
                bodies[m] = Roll(sources[m], orders[m], twin);
                writer.Write(sources[m].Length);
                writer.Write(orders[m].Length);
                writer.Write(start);
                writer.Write(bodies[m].Length);
                foreach (Vector3 corner in new[] { mesh.bounds.center, mesh.bounds.extents }) for (int axis = 0; axis < 3; axis++) writer.Write(corner[axis]);
                writer.Write(twin ? 1 : 0);
                start += bodies[m].Length;
            }
            foreach (byte[] body in bodies) writer.Write(body);
            byte[] whole = head.ToArray();
            using (var copy = new NativeArray<byte>(whole, Allocator.Persistent))
            {
                Bale[] bales = Bale.Open(copy);
                for (int m = 0; m < bales.Length; m++)
                {
                    bales[m].Prepare();
                    bales[m].Unroll(copy);
                    bool same = bales[m].Same(sources[m], orders[m]);
                    bales[m].Free();
                    if (!same) throw new System.InvalidOperationException("Malha guardada diferente da original: " + meshes[m].name);
                }
            }
            return whole;
        }

        static byte[] Roll(Point[] points, int[] order, bool twin)
        {
            var roll = new AbismoRoll();
            roll.Fit(points.Length, order.Length, 0);
            var places = new int[points.Length];
            for (int i = 0; i < places.Length; i++) places[i] = -1;
            int next = 0;
            for (int i = 0; i < order.Length; i++)
            {
                if (places[order[i]] < 0) places[order[i]] = next++;
                roll.order[i] = places[order[i]];
            }
            for (int i = 0; i < points.Length; i++)
            {
                int at = places[i] < 0 ? next++ : places[i];
                Point point = points[i];
                roll.x[at] = Mathf.RoundToInt(point.position.x * placeGrain);
                roll.y[at] = Mathf.RoundToInt(point.position.y * placeGrain);
                roll.z[at] = Mathf.RoundToInt(point.position.z * placeGrain);
                roll.normal[at] = point.normal;
                roll.trait[at] = Whole(point.trait);
                roll.paint[at] = point.paint;
                roll.u[at] = Mathf.RoundToInt(point.plan.x * planGrain);
                roll.v[at] = Mathf.RoundToInt(point.plan.y * planGrain);
            }
            roll.Fold(twin);
            var packed = new MemoryStream();
            using (var deflate = new DeflateStream(packed, System.IO.Compression.CompressionLevel.Optimal, true)) deflate.Write(roll.raw, 0, AbismoRoll.SizeFor(points.Length, order.Length));
            return packed.ToArray();
        }
    }
}
