using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class StorageModel
    {
        public sealed class Part
        {
            public string name;
            public Part parent;
            public Vector3 pivot;
            public Vector3 openEuler;
            public Vector3 openOffset;
            public float start;
            public float end = 1f;
            public readonly MeshKit kit = new MeshKit();
            public readonly MeshKit fill = new MeshKit();
        }

        public readonly MeshKit body = new MeshKit();
        public readonly MeshKit fill = new MeshKit();
        public readonly MeshKit glow = new MeshKit();
        public readonly List<Part> parts = new List<Part>();
        public Vector3 size;

        public StorageModel(float width, float height, float depth) => size = new Vector3(width, height, depth);

        public Part Hinge(string name, Vector3 pivot, Vector3 openEuler, float start = 0f, float end = 1f, Part parent = null)
        {
            var part = new Part { name = name, pivot = pivot, openEuler = openEuler, start = start, end = end, parent = parent };
            parts.Add(part);
            return part;
        }

        public Part Slide(string name, Vector3 pivot, Vector3 openOffset, float start = 0f, float end = 1f)
        {
            var part = new Part { name = name, pivot = pivot, openOffset = openOffset, start = start, end = end };
            parts.Add(part);
            return part;
        }

        public void DrawClosed(MeshKit target)
        {
            Matrix4x4 frame = target.matrix;
            target.Merge(body);
            target.Merge(glow);
            foreach (Part part in parts)
            {
                target.matrix = frame * Matrix4x4.Translate(part.pivot + (part.parent != null ? part.parent.pivot : Vector3.zero));
                target.Merge(part.kit);
            }
            target.matrix = frame;
        }
    }

    public static class StorageShapes
    {
        public static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Block(this MeshKit kit, Vector3 center, Vector3 size, float bevel, Swatch swatch) => kit.Block(center, Quaternion.identity, size, bevel, swatch);

        public static void Block(this MeshKit kit, Vector3 center, Quaternion rotation, Vector3 size, float bevel, Swatch swatch)
        {
            Vector3 half = size * 0.5f;
            bevel = Mathf.Min(bevel, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.8f);
            if (bevel < 0.0015f)
            {
                kit.Box(center, rotation, size, swatch);
                return;
            }
            Vector3 low = half - Vector3.one * bevel;
            Vector3 At(int x, int y, int z, int face) => center + rotation * new Vector3(x * (face == 0 ? half.x : low.x), y * (face == 1 ? half.y : low.y), z * (face == 2 ? half.z : low.z));
            for (int s = -1; s <= 1; s += 2)
            {
                kit.QuadAround(At(s, -1, -1, 0), At(s, 1, -1, 0), At(s, 1, 1, 0), At(s, -1, 1, 0), center, swatch);
                kit.QuadAround(At(-1, s, -1, 1), At(1, s, -1, 1), At(1, s, 1, 1), At(-1, s, 1, 1), center, swatch);
                kit.QuadAround(At(-1, -1, s, 2), At(1, -1, s, 2), At(1, 1, s, 2), At(-1, 1, s, 2), center, swatch);
                for (int t = -1; t <= 1; t += 2)
                {
                    kit.QuadAround(At(s, t, -1, 0), At(s, t, 1, 0), At(s, t, 1, 1), At(s, t, -1, 1), center, swatch);
                    kit.QuadAround(At(s, -1, t, 0), At(s, 1, t, 0), At(s, 1, t, 2), At(s, -1, t, 2), center, swatch);
                    kit.QuadAround(At(-1, s, t, 1), At(1, s, t, 1), At(1, s, t, 2), At(-1, s, t, 2), center, swatch);
                    for (int u = -1; u <= 1; u += 2) kit.TriangleAround(At(s, t, u, 0), At(s, t, u, 1), At(s, t, u, 2), center, swatch);
                }
            }
        }

        public static void Rod(this MeshKit kit, Vector3 from, Vector3 to, float radius, int sides, Swatch swatch) => kit.Cone(from, to, radius, radius, sides, swatch);

        public static void Cone(
            this MeshKit kit,
            Vector3 from,
            Vector3 to,
            float fromRadius,
            float toRadius,
            int sides,
            Swatch swatch)
        {
            Matrix4x4 frame = kit.matrix;
            kit.matrix = frame * Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, to - from), Vector3.one);
            kit.Prism(Vector3.zero, fromRadius, toRadius, (to - from).magnitude, sides, swatch);
            kit.matrix = frame;
        }

        public static void Tub(
            this MeshKit kit,
            Vector3 floor,
            Vector3 size,
            float wall,
            float bevel,
            Swatch outside,
            Swatch inside)
        {
            float middle = floor.y + size.y * 0.5f;
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(floor.x + s * (size.x - wall) * 0.5f, middle, floor.z), V(wall, size.y, size.z), bevel, outside);
                kit.Block(V(floor.x, middle, floor.z + s * (size.z - wall) * 0.5f), V(size.x - wall * 1.2f, size.y - 0.002f, wall), bevel, outside);
            }
            kit.Box(V(floor.x, floor.y + wall * 0.5f, floor.z), V(size.x - wall, wall, size.z - wall), outside);
            kit.Liner(V(floor.x, middle + wall * 0.5f, floor.z), V(size.x - wall * 2f, size.y - wall, size.z - wall * 2f), Vector3.up, inside);
        }

        public static void Cabinet(
            this MeshKit kit,
            Vector3 floor,
            Vector3 size,
            float wall,
            float bevel,
            Swatch outside,
            Swatch inside)
        {
            float middle = floor.y + size.y * 0.5f;
            for (int s = -1; s <= 1; s += 2)
            {
                kit.Block(V(floor.x + s * (size.x - wall) * 0.5f, middle, floor.z), V(wall, size.y, size.z), bevel, outside);
                kit.Block(V(floor.x, middle + s * (size.y - wall) * 0.5f, floor.z), V(size.x - wall * 1.2f, wall, size.z - 0.002f), bevel, outside);
            }
            kit.Box(V(floor.x, middle, floor.z - (size.z - wall) * 0.5f), V(size.x - wall, size.y - wall, wall - 0.004f), outside);
            kit.Liner(V(floor.x, middle, floor.z + wall * 0.5f), V(size.x - wall * 2f, size.y - wall * 2f, size.z - wall), Vector3.forward, inside);
        }

        public static void Liner(this MeshKit kit, Vector3 center, Vector3 size, Vector3 open, Swatch swatch)
        {
            Vector3 half = size * 0.5f - Vector3.one * 0.006f;
            Vector3[] normals = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (Vector3 normal in normals)
            {
                if (Vector3.Dot(normal, open) > 0.5f) continue;
                Vector3 side = Mathf.Abs(normal.y) > 0.5f ? Vector3.right : Vector3.up;
                Vector3 other = Vector3.Cross(normal, side);
                Vector3 middle = center + Vector3.Scale(normal, half);
                Vector3 a = Vector3.Scale(side, half);
                Vector3 b = Vector3.Scale(other, half);
                kit.QuadFacing(middle - a - b, middle + a - b, middle + a + b, middle - a + b, -normal, swatch);
            }
        }

        public static void Pull(
            this MeshKit kit,
            Vector3 center,
            Vector3 along,
            Vector3 outward,
            float length,
            float radius,
            Swatch swatch)
        {
            Vector3 lift = outward * (radius * 3.2f);
            Vector3 reach = along * (length * 0.5f);
            for (int s = -1; s <= 1; s += 2) kit.Rod(center + reach * (s * 0.8f), center + reach * (s * 0.8f) + lift, radius * 0.9f, 6, swatch);
            kit.Rod(center - reach + lift, center + reach + lift, radius, 6, swatch);
        }

        public static void Studs(
            this MeshKit kit,
            Vector3 from,
            Vector3 to,
            Vector3 outward,
            int count,
            float radius,
            Swatch swatch)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 point = Vector3.Lerp(from, to, count > 1 ? i / (count - 1f) : 0.5f);
                kit.Cone(point - outward * 0.004f, point + outward * (radius * 0.7f), radius, radius * 0.55f, 6, swatch);
            }
        }

        public static void Can(this MeshKit kit, Vector3 floor, float radius, float height, Swatch label)
        {
            kit.Prism(floor, radius, radius, height * 0.16f, 9, Swatch.MetalPlate);
            kit.Prism(floor + Vector3.up * (height * 0.16f), radius + 0.005f, radius + 0.005f, height * 0.68f, 9, label);
            kit.Prism(floor + Vector3.up * (height * 0.84f), radius, radius * 0.96f, height * 0.16f, 9, Swatch.MetalPlate);
        }

        public static void Bottle(this MeshKit kit, Vector3 floor, float radius, float height, Swatch glass, Swatch cap)
        {
            kit.Prism(floor, radius, radius, height * 0.6f, 8, glass);
            kit.Prism(floor + Vector3.up * (height * 0.6f), radius, radius * 0.38f, height * 0.18f, 8, glass);
            kit.Prism(floor + Vector3.up * (height * 0.78f), radius * 0.38f, radius * 0.36f, height * 0.12f, 8, glass);
            kit.Prism(floor + Vector3.up * (height * 0.9f), radius * 0.48f, radius * 0.48f, height * 0.1f, 8, cap);
            kit.Prism(floor + Vector3.up * (height * 0.2f), radius + 0.005f, radius + 0.005f, height * 0.26f, 8, Swatch.Paper);
        }

        public static void Carton(this MeshKit kit, Vector3 floor, Vector3 size, float yaw, Swatch swatch, Swatch band)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3 center = floor + Vector3.up * (size.y * 0.5f);
            kit.Block(center, rotation, size, 0.006f, swatch);
            kit.Box(center + Vector3.up * (size.y * 0.12f), rotation, new Vector3(size.x + 0.01f, size.y * 0.3f, size.z + 0.01f), band);
        }

        public static void Fold(this MeshKit kit, Vector3 floor, Vector3 size, params Swatch[] cloths)
        {
            float layer = size.y / cloths.Length;
            for (int i = 0; i < cloths.Length; i++) kit.Block(floor + V((i % 2 - 0.5f) * 0.012f, layer * (i + 0.5f), 0f), Quaternion.Euler(0f, (i * 7 % 5 - 2) * 1.4f, 0f), new Vector3(size.x - i % 3 * 0.012f, layer * 0.94f, size.z), layer * 0.35f, cloths[i]);
        }

        public static void Sack(this MeshKit kit, Vector3 floor, float radius, Swatch swatch)
        {
            kit.Blob(floor + Vector3.up * (radius * 0.72f), new Vector3(radius, radius * 0.78f, radius * 0.9f), 1, 0.06f, 17, swatch);
            kit.Prism(floor + Vector3.up * (radius * 1.38f), radius * 0.3f, radius * 0.2f, radius * 0.18f, 7, Swatch.Rope);
            kit.Prism(floor + Vector3.up * (radius * 1.54f), radius * 0.22f, radius * 0.42f, radius * 0.22f, 7, swatch);
        }
    }
}
