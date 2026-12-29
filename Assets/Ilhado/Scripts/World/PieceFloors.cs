using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class PieceFloors
    {
        public const float cell = 0.25f;
        const float lowest = -0.4f;
        const float highest = 0.85f;
        const float widest = 95f;

        static readonly string[] lawns = { "GrassLight", "GrassMid", "GrassDark", "LeafLight", "LeafMid", "LeafDark", "BushGreen", "PalmLeaf" };

        readonly List<Vector3> corners = new List<Vector3>();
        readonly HashSet<Vector2> green = new HashSet<Vector2>();

        public PieceFloors()
        {
            foreach (string name in lawns) if (System.Enum.TryParse(name, out Swatch swatch)) green.Add(Palette.Uv(swatch));
        }

        public void Add(string kind, Vector3 pivot, Vector3[] points, int[] triangles, Vector2[] uvs)
        {
            if (kind != "malha") return;
            for (int t = 0; t < triangles.Length; t += 3)
            {
                if (green.Contains(uvs[triangles[t]])) continue;
                Vector3 a = points[triangles[t]] + pivot;
                Vector3 b = points[triangles[t + 1]] + pivot;
                Vector3 c = points[triangles[t + 2]] + pivot;
                Vector3 normal = Vector3.Cross(b - a, c - a);
                if (normal.y < 0.5f * normal.magnitude || normal.y < 0.004f) continue;
                corners.Add(a);
                corners.Add(b);
                corners.Add(c);
            }
        }

        public static void Shape(AbismoSet set, Vector3 pivot, Vector3[] points, int[] triangles)
        {
            Vector3 edge = points[triangles[1]] - points[triangles[0]];
            float step = Mathf.Max(Mathf.Abs(edge.x), Mathf.Abs(edge.z));
            Vector3 low = points[0];
            Vector3 high = low;
            foreach (Vector3 point in points)
            {
                low = Vector3.Min(low, point);
                high = Vector3.Max(high, point);
            }
            int side = Mathf.RoundToInt((high.x - low.x) / step) + 1;
            set.relief = new float[side * side];
            foreach (Vector3 point in points)
            {
                int i = Mathf.RoundToInt((point.x - low.x) / step);
                int j = Mathf.RoundToInt((point.z - low.z) / step);
                if (i < side && j < side) set.relief[j * side + i] = point.y + pivot.y;
            }
            set.reliefSide = side;
            set.reliefStep = step;
            set.reliefCorner = new Vector2(low.x + pivot.x, low.z + pivot.z);
        }

        public void Press(AbismoSet set)
        {
            float reach = 0f;
            for (int i = 0; i < corners.Count; i++) reach = Mathf.Max(reach, Mathf.Max(Mathf.Abs(corners[i].x), Mathf.Abs(corners[i].z)));
            reach = Mathf.Min(widest, Mathf.Ceil(reach) + 1f);
            int side = Mathf.CeilToInt(reach * 2f / cell);
            var marks = new byte[(side * side + 7) / 8];
            int stamped = 0;
            for (int t = 0; t < corners.Count; t += 3)
            {
                Vector3 a = corners[t];
                Vector3 b = corners[t + 1];
                Vector3 c = corners[t + 2];
                float ground = set.StageAt((a.x + b.x + c.x) / 3f, (a.z + b.z + c.z) / 3f);
                float height = Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - ground;
                if (height < lowest || height > highest) continue;
                int x0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) + reach) / cell));
                int x1 = Mathf.Min(side - 1, Mathf.FloorToInt((Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + reach) / cell));
                int z0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.z, Mathf.Min(b.z, c.z)) + reach) / cell));
                int z1 = Mathf.Min(side - 1, Mathf.FloorToInt((Mathf.Max(a.z, Mathf.Max(b.z, c.z)) + reach) / cell));
                for (int z = z0; z <= z1; z++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        if (!Touches(a, b, c, (x + 0.5f) * cell - reach, (z + 0.5f) * cell - reach)) continue;
                        int index = z * side + x;
                        if ((marks[index >> 3] & 1 << (index & 7)) == 0) stamped++;
                        marks[index >> 3] |= (byte)(1 << (index & 7));
                    }
                }
            }
            set.floors = stamped > 0 ? marks : new byte[0];
            set.floorSide = side;
            set.floorReach = reach;
        }

        static bool Touches(Vector3 a, Vector3 b, Vector3 c, float x, float z)
        {
            float slack = cell * 0.55f;
            return Beyond(a, b, x, z) < slack && Beyond(b, c, x, z) < slack && Beyond(c, a, x, z) < slack;
        }

        static float Beyond(Vector3 a, Vector3 b, float x, float z)
        {
            float ex = b.x - a.x;
            float ez = b.z - a.z;
            float length = Mathf.Sqrt(ex * ex + ez * ez);
            return length < 1e-5f ? 0f : (ex * (z - a.z) - ez * (x - a.x)) / length;
        }
    }

    public partial class TerrainGenerator
    {
        struct Floor
        {
            public AbismoSet set;
            public float x;
            public float z;
            public float cos;
            public float sin;
        }

        const float floorCell = 32f;
        const float vergeRoom = 1f;

        readonly List<Floor> floorList = new List<Floor>();
        readonly Dictionary<long, List<int>> floorCells = new Dictionary<long, List<int>>();

        public void LayFloors(PoiGenerator pois)
        {
            floorList.Clear();
            floorCells.Clear();
            if (pois == null || biome == Biome.Cavern) return;
            foreach (PoiSite site in pois.siteList)
            {
                GameObject piece = site.piece.Length > 0 ? AbismoLibrary.PieceFor(site.piece) : null;
                if (piece != null && piece.TryGetComponent(out AbismoSet set)) LayFloor(set, site.info.position, site.yaw, site.info.index, 0);
            }
        }

        void LayFloor(AbismoSet set, Vector3 position, float yaw, int poi, int depth)
        {
            if (set.floors.Length > 0)
            {
                float radians = yaw * Mathf.Deg2Rad;
                floorList.Add(new Floor { set = set, x = position.x, z = position.z, cos = Mathf.Cos(radians), sin = Mathf.Sin(radians) });
                float reach = set.floorReach * 1.4143f;
                for (int z = Mathf.FloorToInt((position.z - reach) / floorCell); z <= Mathf.FloorToInt((position.z + reach) / floorCell); z++)
                {
                    for (int x = Mathf.FloorToInt((position.x - reach) / floorCell); x <= Mathf.FloorToInt((position.x + reach) / floorCell); x++)
                    {
                        long key = SpacingKey(x, z);
                        if (!floorCells.TryGetValue(key, out List<int> list)) floorCells.Add(key, list = new List<int>(2));
                        list.Add(floorList.Count - 1);
                    }
                }
            }
            if (depth >= 4) return;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            for (int i = 0; i < set.pieces.Length; i++)
            {
                AbismoSet.Spot child = set.pieces[i];
                GameObject[] variants = AbismoLibrary.Variants(child.kind);
                if (variants.Length == 0 || Mathf.Abs(child.position.y - set.StageAt(child.position.x, child.position.z)) > 1f) continue;
                if (variants[Mathf.Abs(WorldNoise.Combine(poi * 31 + 7, i)) % variants.Length].TryGetComponent(out AbismoSet inner)) LayFloor(inner, position + turn * child.position, yaw + child.yaw, poi, depth + 1);
            }
        }

        public bool Floored(float x, float z)
        {
            if (!floorCells.TryGetValue(SpacingKey(Mathf.FloorToInt(x / floorCell), Mathf.FloorToInt(z / floorCell)), out List<int> list)) return false;
            for (int i = 0; i < list.Count; i++)
            {
                Floor floor = floorList[list[i]];
                float dx = x - floor.x;
                float dz = z - floor.z;
                if (floor.set.FloorAt(dx * floor.cos - dz * floor.sin, dx * floor.sin + dz * floor.cos)) return true;
            }
            return false;
        }

        public bool Trodden(float x, float z, float radius)
        {
            if (floorList.Count == 0) return false;
            if (roadNetwork != null && roadNetwork.InMouth(x, z)) return true;
            if (Floored(x, z)) return true;
            for (int k = 0; radius > 0.05f && k < ring.Length; k++) if (Floored(x + ring[k].x * radius, z + ring[k].y * radius)) return true;
            return false;
        }

        public bool Grown(Transform part) => propsRoot != null && part.IsChildOf(propsRoot);

        public bool Bare(float x, float z) => biome != Biome.Cavern && (Floored(x, z) || roadNetwork != null && (roadNetwork.Near(x, z, vergeRoom) || roadNetwork.InMouth(x, z)));
    }
}
