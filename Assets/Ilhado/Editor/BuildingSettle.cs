using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class BuildingSettle
    {
        public struct Placement
        {
            public string first;
            public string second;
            public Matrix4x4 firstMatrix;
            public Matrix4x4 secondMatrix;
        }

        sealed class Solid
        {
            public Mesh mesh;
            public Vector3[] vertices;
            public Vector3 offset;
            public readonly List<int> starts = new List<int>();
            public readonly List<Vector2> colors = new List<Vector2>();
            public readonly List<Bounds> boxes = new List<Bounds>();
            public readonly List<int> straight = new List<int>();
            public readonly HashSet<int> pinned = new HashSet<int>();
            public Bounds bounds;
        }

        struct Pose
        {
            public int turn;
            public Vector3 position;
        }

        struct Block
        {
            public string mesh;
            public Solid solid;
            public int index;
            public Bounds bounds;
            public Matrix4x4 matrix;
        }

        const int boxVertices = 36;
        const int maxPasses = 60;
        const float cell = BuildingSystem.cellSize;
        const float half = BuildingSystem.halfCell;
        const float storey = BuildingSystem.storeyHeight;
        const float gap = 0.0045f;
        const float tolerance = 0.0044f;
        const float minimumArea = 0.00002f;
        const float minimumSize = 0.004f;

        static readonly string[] tierKeys = { "madeira", "pedra", "metal" };
        static readonly string[] shapes = { "fundacao", "piso", "parede", "batente", "janela", "porta", "escada", "pilar" };

        readonly Dictionary<string, Solid> solids = new Dictionary<string, Solid>();
        readonly Dictionary<(string mesh, int box, int face), float> moves = new Dictionary<(string mesh, int box, int face), float>();
        readonly List<Placement> placements;
        int found;
        int stuck;

        BuildingSettle(Dictionary<string, Mesh> meshes)
        {
            foreach (KeyValuePair<string, Mesh> entry in meshes) solids[entry.Key] = Read(entry.Key, entry.Value);
            placements = Placements(meshes);
        }

        public static void Run(Dictionary<string, Mesh> meshes)
        {
            var settle = new BuildingSettle(meshes);
            int first = -1;
            int pass = 0;
            for (; pass < maxPasses; pass++)
            {
                settle.Step();
                if (first < 0) first = settle.found;
                if (settle.found == 0) break;
                settle.Apply();
            }
            float largest = settle.Write();
            Debug.Log($"[Builder] Faces coplanares separadas: {first} -> {settle.found} em {pass} passadas, {settle.placements.Count} encaixes, maior ajuste {largest * 1000f:0.0} mm, sem solução {settle.stuck}");
        }

        public static string ShapeOf(string mesh) => mesh.Substring(0, mesh.IndexOf('_') < 0 ? mesh.Length : mesh.IndexOf('_'));

        static bool IsWall(string shape) => shape == "parede" || shape == "batente" || shape == "janela";

        static bool IsSurface(string shape) => shape == "fundacao" || shape == "piso";

        static Vector3 OffsetOf(string shape) => shape == "porta" ? new Vector3(-BuildingSystem.doorWidth * 0.5f, 0f, 0f) : Vector3.zero;

        static Pose Canonical(string shape)
        {
            if (IsWall(shape) || shape == "porta") return new Pose { position = new Vector3(0f, 0f, -half) };
            return new Pose { position = shape == "pilar" ? new Vector3(-half, 0f, -half) : Vector3.zero };
        }

        static List<Pose> Poses(string shape)
        {
            var poses = new List<Pose>();
            bool edge = IsWall(shape) || shape == "porta";
            for (int level = -1; level <= 1; level++)
            {
                for (int x = -1; x <= 2; x++)
                {
                    for (int z = -1; z <= 2; z++)
                    {
                        var center = new Vector3(x * cell, level * storey, z * cell);
                        if (shape == "pilar")
                        {
                            poses.Add(new Pose { position = center - new Vector3(half, 0f, half) });
                            continue;
                        }
                        for (int turn = 0; turn < 4; turn++)
                        {
                            if (!edge && x < 2 && z < 2) poses.Add(new Pose { turn = turn, position = center });
                            if (edge && turn % 2 == 0 && x < 2) poses.Add(new Pose { turn = turn, position = center - new Vector3(0f, 0f, half) });
                            if (edge && turn % 2 == 1 && z < 2) poses.Add(new Pose { turn = turn, position = center - new Vector3(half, 0f, 0f) });
                        }
                    }
                }
            }
            return poses;
        }

        static bool Legal(string a, Pose from, string b, Pose to)
        {
            Vector3 delta = to.position - from.position;
            int level = Mathf.RoundToInt(delta.y / storey);
            bool same = Mathf.Abs(delta.x) < 0.01f && Mathf.Abs(delta.z) < 0.01f;
            if (IsSurface(a) && IsSurface(b) && (same || ((a == "fundacao" || b == "fundacao") && level != 0))) return false;
            if (same && ((IsSurface(a) && b == "escada" && level == -1) || (a == "escada" && IsSurface(b) && level == 1))) return false;
            if (same && a == "escada" && b == "escada" && (level == 0 || from.turn != to.turn)) return false;
            if (same && level == 0 && ((IsWall(a) && IsWall(b)) || (a == b && (a == "pilar" || a == "porta")))) return false;
            if (same && level == 0 && (a == "porta" || b == "porta") && a != "batente" && b != "batente") return false;
            return !(a == "fundacao" && level == -1) && !(b == "fundacao" && level == 1);
        }

        public static List<Placement> Placements(Dictionary<string, Mesh> meshes)
        {
            var names = new List<string>();
            foreach (string shape in shapes)
            {
                foreach (string tier in tierKeys) names.Add(shape + "_" + tier);
            }
            var list = new List<Placement>();
            for (int i = 0; i < names.Count; i++)
            {
                string a = ShapeOf(names[i]);
                Pose from = Canonical(a);
                Matrix4x4 firstMatrix = MatrixOf(from, OffsetOf(a));
                Bounds firstBounds = Transformed(firstMatrix, meshes[names[i]].bounds);
                for (int j = i; j < names.Count; j++)
                {
                    string b = ShapeOf(names[j]);
                    foreach (Pose to in Poses(b))
                    {
                        if (!Legal(a, from, b, to)) continue;
                        Matrix4x4 secondMatrix = MatrixOf(to, OffsetOf(b));
                        Bounds secondBounds = Transformed(secondMatrix, meshes[names[j]].bounds);
                        secondBounds.Expand(0.02f);
                        if (secondBounds.Intersects(firstBounds)) list.Add(new Placement { first = names[i], second = names[j], firstMatrix = firstMatrix, secondMatrix = secondMatrix });
                    }
                }
            }
            foreach (string frame in tierKeys)
            {
                foreach (string leaf in tierKeys)
                {
                    for (int turn = 0; turn < 4; turn += 2) list.Add(new Placement { first = "batentediagonal_" + frame, second = "porta_" + leaf, firstMatrix = Matrix4x4.identity, secondMatrix = MatrixOf(new Pose { turn = turn }, OffsetOf("porta")) });
                }
            }
            var anchor = new Vector3(BuildingSystem.doorWidth - 0.17f, 1.28f, 0f);
            foreach (string tier in tierKeys)
            {
                foreach (string device in new[] { "tranca_" + Door.padlockId, "tranca_" + Door.keypadId })
                {
                    for (int turn = 0; turn < 4; turn += 2) list.Add(new Placement { first = "porta_" + tier, second = device, firstMatrix = Matrix4x4.identity, secondMatrix = MatrixOf(new Pose { turn = turn, position = anchor }, Vector3.zero) });
                }
            }
            return list;
        }

        static Matrix4x4 MatrixOf(Pose pose, Vector3 offset)
        {
            var matrix = Matrix4x4.identity;
            int cosine = pose.turn == 0 ? 1 : pose.turn == 2 ? -1 : 0;
            int sine = pose.turn == 1 ? 1 : pose.turn == 3 ? -1 : 0;
            matrix.m00 = cosine;
            matrix.m02 = sine;
            matrix.m20 = -sine;
            matrix.m22 = cosine;
            matrix.SetColumn(3, new Vector4(pose.position.x, pose.position.y, pose.position.z, 1f));
            return matrix * Matrix4x4.Translate(offset);
        }

        static Bounds Transformed(Matrix4x4 matrix, Bounds bounds)
        {
            Vector3 extents = matrix.MultiplyVector(bounds.extents);
            return new Bounds(matrix.MultiplyPoint3x4(bounds.center), new Vector3(Mathf.Abs(extents.x), Mathf.Abs(extents.y), Mathf.Abs(extents.z)) * 2f);
        }

        static Solid Read(string name, Mesh mesh)
        {
            var solid = new Solid { mesh = mesh, vertices = mesh.vertices, bounds = mesh.bounds };
            Vector2[] uvs = mesh.uv;
            int index = 0;
            while (index < solid.vertices.Length)
            {
                int straight = ReadBox(solid.vertices, index, out Bounds box);
                if (straight == 0)
                {
                    index += IsBox(solid.vertices, index) ? boxVertices : 3;
                    continue;
                }
                solid.starts.Add(index);
                solid.straight.Add(straight);
                solid.boxes.Add(box);
                solid.colors.Add(uvs[index]);
                index += boxVertices;
            }
            string shape = ShapeOf(name);
            if (!IsWall(shape) && shape != "pilar") return solid;
            for (int i = 0; i < solid.boxes.Count; i++)
            {
                if (solid.boxes[i].min.y < mesh.bounds.min.y + 0.0001f) solid.pinned.Add(i * 6 + 2);
                if (solid.boxes[i].max.y > mesh.bounds.max.y - 0.0001f) solid.pinned.Add(i * 6 + 3);
            }
            return solid;
        }

        static List<Vector3> Corners(Vector3[] vertices, int start)
        {
            var corners = new List<Vector3>();
            for (int i = start; i < start + boxVertices && i < vertices.Length; i++)
            {
                bool known = false;
                foreach (Vector3 corner in corners) known |= (corner - vertices[i]).sqrMagnitude < 1e-10f;
                if (!known) corners.Add(vertices[i]);
            }
            return corners;
        }

        static bool IsBox(Vector3[] vertices, int start) => start + boxVertices <= vertices.Length && Corners(vertices, start).Count == 8;

        static int ReadBox(Vector3[] vertices, int start, out Bounds box)
        {
            box = default;
            if (!IsBox(vertices, start)) return 0;
            box = new Bounds(vertices[start], Vector3.zero);
            for (int i = start; i < start + boxVertices; i++) box.Encapsulate(vertices[i]);
            int straight = 7;
            for (int i = start; i < start + boxVertices; i++)
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    if (Mathf.Min(vertices[i][axis] - box.min[axis], box.max[axis] - vertices[i][axis]) > 0.00002f) straight &= ~(1 << axis);
                }
            }
            return straight;
        }

        void Step()
        {
            found = 0;
            stuck = 0;
            moves.Clear();
            foreach (KeyValuePair<string, Solid> entry in solids)
            {
                Solid solid = entry.Value;
                for (int i = 0; i < solid.boxes.Count; i++)
                {
                    for (int j = i + 1; j < solid.boxes.Count; j++)
                    {
                        if (solid.colors[i] != solid.colors[j]) Compare(BlockOf(entry.Key, i, Matrix4x4.identity), BlockOf(entry.Key, j, Matrix4x4.identity));
                    }
                }
            }
            var near = new List<Block>();
            foreach (Placement placement in placements)
            {
                Solid first = solids[placement.first];
                Solid second = solids[placement.second];
                Bounds reach = Transformed(placement.firstMatrix, first.bounds);
                reach.Expand(0.02f);
                near.Clear();
                for (int j = 0; j < second.boxes.Count; j++)
                {
                    Block block = BlockOf(placement.second, j, placement.secondMatrix);
                    if (reach.Intersects(block.bounds)) near.Add(block);
                }
                if (near.Count == 0) continue;
                for (int i = 0; i < first.boxes.Count; i++)
                {
                    Block block = BlockOf(placement.first, i, placement.firstMatrix);
                    foreach (Block other in near) Compare(block, other);
                }
            }
        }

        Block BlockOf(string mesh, int index, Matrix4x4 matrix)
        {
            Solid solid = solids[mesh];
            return new Block { mesh = mesh, solid = solid, index = index, bounds = Transformed(matrix, solid.boxes[index]), matrix = matrix };
        }

        void Compare(Block a, Block b)
        {
            Vector3 lowA = a.bounds.min;
            Vector3 highA = a.bounds.max;
            Vector3 lowB = b.bounds.min;
            Vector3 highB = b.bounds.max;
            for (int axis = 0; axis < 3; axis++)
            {
                if (lowA[axis] > highB[axis] + gap || lowB[axis] > highA[axis] + gap) return;
            }
            for (int axis = 0; axis < 3; axis++)
            {
                int u = (axis + 1) % 3;
                int v = (axis + 2) % 3;
                float width = Mathf.Min(highA[u], highB[u]) - Mathf.Max(lowA[u], lowB[u]);
                float height = Mathf.Min(highA[v], highB[v]) - Mathf.Max(lowA[v], lowB[v]);
                if (width <= 0f || height <= 0f || width * height < minimumArea) continue;
                for (int side = 0; side < 2; side++)
                {
                    float ahead = side == 1 ? highA[axis] - highB[axis] : lowB[axis] - lowA[axis];
                    if (Mathf.Abs(ahead) >= tolerance) continue;
                    int faceA = LocalFace(a.matrix, axis, side);
                    int faceB = LocalFace(b.matrix, axis, side);
                    if ((a.solid.straight[a.index] & 1 << faceA / 2) == 0 || (b.solid.straight[b.index] & 1 << faceB / 2) == 0) continue;
                    found++;
                    if (a.solid == b.solid && a.index == b.index && faceA == faceB)
                    {
                        stuck++;
                        continue;
                    }
                    Resolve(a, faceA, b, faceB, axis, ahead);
                }
            }
        }

        void Resolve(Block a, int faceA, Block b, int faceB, int axis, float ahead)
        {
            bool pinnedA = a.solid.pinned.Contains(a.index * 6 + faceA);
            bool pinnedB = b.solid.pinned.Contains(b.index * 6 + faceB);
            if (pinnedA && pinnedB)
            {
                stuck++;
                return;
            }
            float distance = Mathf.Abs(ahead);
            float need = gap - distance + 0.00002f;
            float detour = gap + distance + 0.00002f;
            bool moveFirst = ahead < -0.00001f || (distance <= 0.00001f && Bulkier(a, b));
            bool canFirst = !pinnedA && a.bounds.size[axis] - (moveFirst ? need : detour) >= minimumSize;
            bool canSecond = !pinnedB && b.bounds.size[axis] - (moveFirst ? detour : need) >= minimumSize;
            if (moveFirst && !canFirst && (pinnedA || canSecond))
            {
                moveFirst = false;
                need = detour;
            }
            else if (!moveFirst && !canSecond && (pinnedB || canFirst))
            {
                moveFirst = true;
                need = detour;
            }
            (string mesh, int box, int face) key = moveFirst ? (a.mesh, a.index, faceA) : (b.mesh, b.index, faceB);
            moves[key] = moves.TryGetValue(key, out float current) ? Mathf.Max(current, need) : need;
        }

        static bool Bulkier(Block a, Block b)
        {
            float volumeA = VolumeOf(a.bounds.size);
            float volumeB = VolumeOf(b.bounds.size);
            if (Mathf.Abs(volumeA - volumeB) > 0.0000001f) return volumeA > volumeB;
            int order = string.CompareOrdinal(a.mesh, b.mesh);
            return order != 0 ? order > 0 : a.index > b.index;
        }

        static float VolumeOf(Vector3 size) => size.x * size.y * size.z;

        static int LocalFace(Matrix4x4 matrix, int axis, int side)
        {
            for (int local = 0; local < 3; local++)
            {
                float along = matrix.GetColumn(local)[axis];
                if (Mathf.Abs(along) > 0.5f) return local * 2 + (along > 0f ? side : 1 - side);
            }
            return axis * 2 + side;
        }

        void Apply()
        {
            foreach (KeyValuePair<(string mesh, int box, int face), float> move in moves)
            {
                Solid solid = solids[move.Key.mesh];
                int axis = move.Key.face / 2;
                Bounds box = solid.boxes[move.Key.box];
                Vector3 low = box.min;
                Vector3 high = box.max;
                if (move.Key.face % 2 == 1) high[axis] -= move.Value;
                else low[axis] += move.Value;
                box.SetMinMax(low, high);
                solid.boxes[move.Key.box] = box;
            }
        }

        float Write()
        {
            float largest = 0f;
            foreach (Solid solid in solids.Values)
            {
                bool changed = false;
                for (int i = 0; i < solid.boxes.Count; i++)
                {
                    int straight = ReadBox(solid.vertices, solid.starts[i], out Bounds before);
                    Bounds after = solid.boxes[i];
                    for (int k = solid.starts[i]; k < solid.starts[i] + boxVertices; k++)
                    {
                        Vector3 vertex = solid.vertices[k];
                        for (int axis = 0; axis < 3; axis++)
                        {
                            if ((straight & 1 << axis) == 0) continue;
                            float value = vertex[axis] < before.center[axis] ? after.min[axis] : after.max[axis];
                            float shift = Mathf.Abs(value - vertex[axis]);
                            largest = Mathf.Max(largest, shift);
                            changed |= shift > 0.00001f;
                            vertex[axis] = value;
                        }
                        solid.vertices[k] = vertex;
                    }
                }
                if (!changed) continue;
                solid.mesh.vertices = solid.vertices;
                solid.mesh.RecalculateBounds();
                EditorUtility.SetDirty(solid.mesh);
            }
            return largest;
        }
    }
}
