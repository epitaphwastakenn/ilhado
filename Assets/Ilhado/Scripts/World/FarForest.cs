using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class FarForest : MonoBehaviour
    {
        sealed class Chunk
        {
            public readonly List<CombineInstance> instances = new List<CombineInstance>();
            public readonly List<ResourceNode> nodes = new List<ResourceNode>();
            public MeshFilter filter;
            public Mesh mesh;
            public int signature;
        }

        const float chunkSize = 64f;
        const int chunksPerFrame = 6;
        const float assumedLodBias = 2f;
        const float referenceViewSpan = 1.678f;

        readonly List<Chunk> chunks = new List<Chunk>();
        readonly List<CombineInstance> active = new List<CombineInstance>();
        Chunk[] grid;
        int gridSize;
        float gridOrigin;
        float handover;
        Material material;
        int cursor;

        public int chunkCount => chunks.Count;
        public int treeCount { get; private set; }
        public int rebuildCount { get; private set; }

        public void Begin(float extent, float handoverDistance)
        {
            gridOrigin = -extent * 0.5f;
            gridSize = Mathf.Max(1, Mathf.CeilToInt(extent / chunkSize));
            grid = new Chunk[gridSize * gridSize];
            handover = handoverDistance;
        }

        public void Add(Mesh mesh, Material sharedMaterial, Matrix4x4 matrix, ResourceNode node)
        {
            if (grid == null || mesh == null) return;
            if (material == null) material = sharedMaterial;
            Vector3 position = matrix.GetColumn(3);
            int cx = Mathf.Clamp(Mathf.FloorToInt((position.x - gridOrigin) / chunkSize), 0, gridSize - 1);
            int cz = Mathf.Clamp(Mathf.FloorToInt((position.z - gridOrigin) / chunkSize), 0, gridSize - 1);
            int index = cz * gridSize + cx;
            Chunk chunk = grid[index];
            if (chunk == null)
            {
                chunk = new Chunk();
                grid[index] = chunk;
                chunks.Add(chunk);
            }
            chunk.instances.Add(new CombineInstance { mesh = mesh, transform = matrix });
            chunk.nodes.Add(node);
            treeCount++;
        }

        public IEnumerator<LoadPause> Finish(LoadPlan plan)
        {
            grid = null;
            for (int i = 0; i < chunks.Count; i++)
            {
                Chunk chunk = chunks[i];
                var holder = new GameObject("FlorestaDistante");
                holder.transform.SetParent(transform, false);
                chunk.filter = holder.AddComponent<MeshFilter>();
                var renderer = holder.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = true;
                chunk.signature = Signature(chunk);
                Rebuild(chunk);
                var lodGroup = holder.AddComponent<LODGroup>();
                lodGroup.SetLODs(new[] { new LOD(0.9f, new Renderer[0]), new LOD(0.0001f, new Renderer[] { renderer }) });
                lodGroup.RecalculateBounds();
                float threshold = Mathf.Clamp(assumedLodBias * lodGroup.size / (referenceViewSpan * handover), 0.001f, 0.99f);
                lodGroup.SetLODs(new[] { new LOD(threshold, new Renderer[0]), new LOD(0.0001f, new Renderer[] { renderer }) });
                plan.Advance(2f);
                yield return LoadPause.slice;
            }
            enabled = true;
        }

        void Update()
        {
            int count = chunks.Count;
            if (count == 0) return;
            for (int k = 0; k < chunksPerFrame && k < count; k++)
            {
                cursor = (cursor + 1) % count;
                Chunk chunk = chunks[cursor];
                int signature = Signature(chunk);
                if (signature == chunk.signature) continue;
                chunk.signature = signature;
                Rebuild(chunk);
            }
        }

        static int Signature(Chunk chunk)
        {
            int signature = 17;
            List<ResourceNode> nodes = chunk.nodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                ResourceNode node = nodes[i];
                int state = node != null ? node.farState : 0;
                if (state != 0) signature = signature * 31 + i * 3 + state;
            }
            return signature;
        }

        void Rebuild(Chunk chunk)
        {
            active.Clear();
            int vertexCount = 0;
            for (int i = 0; i < chunk.instances.Count; i++)
            {
                ResourceNode node = chunk.nodes[i];
                int state = node != null ? node.farState : 0;
                if (state == 1 || (state == 2 && node.burntFarMesh == null)) continue;
                CombineInstance instance = chunk.instances[i];
                if (state == 2) instance.mesh = node.burntFarMesh;
                active.Add(instance);
                vertexCount += instance.mesh.vertexCount;
            }
            var mesh = new Mesh { name = "FlorestaDistante" };
            mesh.indexFormat = vertexCount > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            if (active.Count > 0) mesh.CombineMeshes(active.ToArray(), true, true, false);
            mesh.UploadMeshData(true);
            Release(chunk.mesh);
            chunk.mesh = mesh;
            chunk.filter.sharedMesh = mesh;
            rebuildCount++;
        }

        void OnDestroy()
        {
            for (int i = 0; i < chunks.Count; i++)
            {
                Release(chunks[i].mesh);
                chunks[i].mesh = null;
            }
            chunks.Clear();
        }

        static void Release(Mesh mesh)
        {
            if (mesh == null) return;
            if (Application.isPlaying) Destroy(mesh);
            else DestroyImmediate(mesh);
        }
    }
}
