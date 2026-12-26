using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct BurnPlant
    {
        public ResourceNode node;
        public Vector3 position;
        public float crown;
        public float height;
        public float appetite;
        public PlantSkin skin;
        public PlantSkin bones;
        public Matrix4x4 place;
    }

    public sealed class PlantSkin
    {
        public Vector3[] points;
        public Vector3[] normals;
    }

    public sealed class FireNodes
    {
        const float cellSize = 12f;
        const int skinPoints = 128;

        readonly Dictionary<long, List<BurnPlant>> cells = new Dictionary<long, List<BurnPlant>>();
        readonly Dictionary<int, BurnPlant> byId = new Dictionary<int, BurnPlant>();
        readonly Dictionary<Mesh, PlantSkin> skins = new Dictionary<Mesh, PlantSkin>();

        public int count => byId.Count;

        public void Build(TerrainGenerator terrain)
        {
            cells.Clear();
            byId.Clear();
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                ResourceNode node = nodes[i];
                if (node == null || (node.kind != ResourceKind.Wood && node.kind != ResourceKind.Berry)) continue;
                var plant = new BurnPlant { node = node, position = node.transform.position, appetite = Appetite(node) };
                Bounds bounds = node.Shape();
                plant.height = Mathf.Max(0.8f, bounds.max.y - plant.position.y);
                plant.crown = Mathf.Max(0.5f, (bounds.extents.x + bounds.extents.z) * 0.42f);
                if (CombatLibrary.canRender && node.TrySurface(out Mesh surface, out plant.place))
                {
                    plant.skin = SkinOf(surface);
                    if (node.burntMesh != null) plant.bones = SkinOf(node.burntMesh);
                }
                byId[node.nodeId] = plant;
                long key = Key(plant.position.x, plant.position.z);
                if (!cells.TryGetValue(key, out List<BurnPlant> cell))
                {
                    cell = new List<BurnPlant>(8);
                    cells[key] = cell;
                }
                cell.Add(plant);
            }
        }

        PlantSkin SkinOf(Mesh mesh)
        {
            if (skins.TryGetValue(mesh, out PlantSkin known)) return known;
            PlantSkin skin = null;
            if (mesh.isReadable)
            {
                Vector3[] vertices = mesh.vertices;
                int[] indices = mesh.triangles;
                var share = new float[indices.Length / 3];
                float total = 0f;
                for (int t = 0; t < share.Length; t++)
                {
                    Vector3 cross = Vector3.Cross(vertices[indices[t * 3 + 1]] - vertices[indices[t * 3]], vertices[indices[t * 3 + 2]] - vertices[indices[t * 3]]);
                    total += cross.magnitude * (cross.y > 0f ? 1f : 0.45f);
                    share[t] = total;
                }
                var random = new System.Random(share.Length);
                var points = new Vector3[skinPoints];
                var normals = new Vector3[skinPoints];
                var heights = new float[skinPoints];
                for (int i = 0; i < points.Length; i++)
                {
                    int t = System.Array.BinarySearch(share, (float)random.NextDouble() * total);
                    t = Mathf.Clamp(t < 0 ? ~t : t, 0, share.Length - 1);
                    float u = (float)random.NextDouble();
                    float v = (float)random.NextDouble();
                    if (u + v > 1f)
                    {
                        u = 1f - u;
                        v = 1f - v;
                    }
                    Vector3 a = vertices[indices[t * 3]];
                    Vector3 b = vertices[indices[t * 3 + 1]];
                    Vector3 c = vertices[indices[t * 3 + 2]];
                    points[i] = a * (1f - u - v) + b * u + c * v;
                    normals[i] = Vector3.Cross(b - a, c - a).normalized;
                    heights[i] = points[i].y;
                }
                var order = new int[skinPoints];
                for (int i = 0; i < order.Length; i++) order[i] = i;
                System.Array.Sort(heights, order);
                skin = new PlantSkin { points = new Vector3[skinPoints], normals = new Vector3[skinPoints] };
                for (int i = 0; i < order.Length; i++)
                {
                    skin.points[i] = points[order[i]];
                    skin.normals[i] = normals[order[i]];
                }
            }
            skins[mesh] = skin;
            return skin;
        }

        static float Appetite(ResourceNode node)
        {
            string name = node.name;
            if (node.kind == ResourceKind.Berry) return 1.2f;
            if (name.Contains("Cogumelo")) return 0.5f;
            if (name.Contains("Seca") || name.Contains("Morto")) return 1.35f;
            if (name.Contains("Antig") || name.Contains("Sumauma")) return 0.45f;
            if (name.Contains("Nevad")) return 0.75f;
            if (name.Contains("Pinheiro")) return 1.15f;
            if (name.Contains("Josue") || name.Contains("Palmeira")) return 0.85f;
            return 1f;
        }

        public bool TryGet(int nodeId, out BurnPlant plant) => byId.TryGetValue(nodeId, out plant);

        public void Near(Vector3 position, float radius, List<BurnPlant> results)
        {
            results.Clear();
            int minX = Mathf.FloorToInt((position.x - radius) / cellSize);
            int maxX = Mathf.FloorToInt((position.x + radius) / cellSize);
            int minZ = Mathf.FloorToInt((position.z - radius) / cellSize);
            int maxZ = Mathf.FloorToInt((position.z + radius) / cellSize);
            for (int z = minZ; z <= maxZ; z++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (!cells.TryGetValue(Pack(x, z), out List<BurnPlant> cell)) continue;
                    for (int i = 0; i < cell.Count; i++)
                    {
                        float dx = cell[i].position.x - position.x;
                        float dz = cell[i].position.z - position.z;
                        if (dx * dx + dz * dz <= radius * radius) results.Add(cell[i]);
                    }
                }
            }
        }

        static long Key(float x, float z) => Pack(Mathf.FloorToInt(x / cellSize), Mathf.FloorToInt(z / cellSize));

        static long Pack(int x, int z) => ((long)x << 32) | (uint)z;
    }
}
