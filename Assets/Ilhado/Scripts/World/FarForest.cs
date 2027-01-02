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
            public MeshRenderer renderer;
            public LODGroup group;
            public Region region;
        }

        sealed class Region
        {
            public readonly List<Chunk> chunks = new List<Chunk>();
            public MeshFilter filter;
            public MeshRenderer renderer;
            public Mesh mesh;
            public Bounds bounds;
            public bool far;
            public bool stale;
        }

        const float chunkSize = 64f;
        const int chunksPerFrame = 6;
        const float assumedLodBias = 2f;
        const float referenceViewSpan = 1.678f;
        const int regionSide = 3;
        const float regionRoom = 50f;
        const float regionSlack = 12f;

        readonly List<Chunk> chunks = new List<Chunk>();
        readonly List<CombineInstance> active = new List<CombineInstance>();
        readonly List<Region> regions = new List<Region>();
        Region[] regionGrid;
        Chunk[] grid;
        int gridSize;
        float gridOrigin;
        float handover;
        Material material;
        int cursor;

        public int chunkCount => chunks.Count;
        public int treeCount { get; private set; }
        public int rebuildCount { get; private set; }

        public static FarForest current { get; private set; }

        void OnEnable() => current = this;

        void OnDisable()
        {
            if (current == this) current = null;
        }

        public void Begin(float extent, float handoverDistance, bool grouped)
        {
            gridOrigin = -extent * 0.5f;
            gridSize = Mathf.Max(1, Mathf.CeilToInt(extent / chunkSize));
            grid = new Chunk[gridSize * gridSize];
            handover = handoverDistance;
            int wide = (gridSize + regionSide - 1) / regionSide;
            regionGrid = grouped ? new Region[wide * wide] : null;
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
                if (regionGrid != null) chunk.region = RegionAt(cx / regionSide, cz / regionSide, chunk);
            }
            chunk.instances.Add(new CombineInstance { mesh = mesh, transform = matrix });
            chunk.nodes.Add(node);
            treeCount++;
        }

        Region RegionAt(int x, int z, Chunk chunk)
        {
            int index = z * ((gridSize + regionSide - 1) / regionSide) + x;
            Region region = regionGrid[index];
            if (region == null)
            {
                region = new Region();
                regionGrid[index] = region;
                regions.Add(region);
            }
            region.chunks.Add(chunk);
            return region;
        }

        public IEnumerator<LoadPause> Finish(LoadPlan plan)
        {
            grid = null;
            regionGrid = null;
            for (int i = 0; i < chunks.Count; i++)
            {
                Chunk chunk = chunks[i];
                var holder = new GameObject("FlorestaDistante");
                holder.transform.SetParent(transform, false);
                chunk.filter = holder.AddComponent<MeshFilter>();
                var renderer = holder.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                chunk.renderer = renderer;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = true;
                chunk.signature = Signature(chunk);
                Rebuild(chunk);
                var lodGroup = holder.AddComponent<LODGroup>();
                chunk.group = lodGroup;
                lodGroup.SetLODs(new[] { new LOD(0.9f, new Renderer[0]), new LOD(0.0001f, new Renderer[] { renderer }) });
                lodGroup.RecalculateBounds();
                float threshold = Mathf.Clamp(assumedLodBias * lodGroup.size / (referenceViewSpan * handover), 0.001f, 0.99f);
                lodGroup.SetLODs(new[] { new LOD(threshold, new Renderer[0]), new LOD(0.0001f, new Renderer[] { renderer }) });
                plan.Advance(2f);
                yield return LoadPause.slice;
            }
            for (int i = 0; i < regions.Count; i++)
            {
                Region region = regions[i];
                if (region.chunks.Count < 2) continue;
                var holder = new GameObject("FlorestaDaRegiao");
                holder.transform.SetParent(transform, false);
                region.filter = holder.AddComponent<MeshFilter>();
                region.renderer = holder.AddComponent<MeshRenderer>();
                region.renderer.sharedMaterial = material;
                region.renderer.shadowCastingMode = ShadowCastingMode.Off;
                region.renderer.receiveShadows = true;
                region.renderer.enabled = false;
                region.bounds = region.chunks[0].renderer.bounds;
                for (int k = 1; k < region.chunks.Count; k++) region.bounds.Encapsulate(region.chunks[k].renderer.bounds);
                Rebuild(region);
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
                if (chunk.region != null) chunk.region.stale = true;
            }
        }

        public void Look(Camera view)
        {
            Vector3 eye = view.transform.position;
            float limit = handover * QualitySettings.lodBias / assumedLodBias * referenceViewSpan / (2f * Mathf.Max(0.01f, Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad))) + regionRoom;
            for (int i = 0; i < regions.Count; i++)
            {
                Region region = regions[i];
                if (region.renderer == null) continue;
                float reach = limit + (region.far ? 0f : regionSlack);
                bool far = region.bounds.SqrDistance(eye) > reach * reach;
                if (far && region.stale) Rebuild(region);
                if (far == region.far) continue;
                region.far = far;
                region.renderer.enabled = far;
                for (int k = 0; k < region.chunks.Count; k++)
                {
                    region.chunks[k].group.enabled = !far;
                    region.chunks[k].renderer.enabled = !far;
                }
            }
        }

        public IEnumerable<(Mesh, Matrix4x4)> Standing()
        {
            for (int c = 0; c < chunks.Count; c++)
            {
                Chunk chunk = chunks[c];
                for (int i = 0; i < chunk.instances.Count; i++)
                {
                    ResourceNode node = chunk.nodes[i];
                    if (node == null || node.farState == 0) yield return (chunk.instances[i].mesh, chunk.instances[i].transform);
                }
            }
        }

        public bool TryPart(Renderer shown, Vector3 eye, out Bounds part)
        {
            part = default;
            Chunk chunk = chunks.Find(one => one.renderer == shown);
            if (chunk == null) return false;
            float closest = float.MaxValue;
            foreach (CombineInstance one in chunk.instances)
            {
                Vector3 place = one.transform.MultiplyPoint3x4(one.mesh.bounds.center);
                float away = (place - eye).sqrMagnitude;
                if (away >= closest) continue;
                closest = away;
                part = new Bounds(place, one.mesh.bounds.size * one.transform.lossyScale.y);
            }
            return true;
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

        void Rebuild(Region region)
        {
            region.stale = false;
            active.Clear();
            int vertexCount = 0;
            for (int i = 0; i < region.chunks.Count; i++) vertexCount += Collect(region.chunks[i]);
            Mesh mesh = Merge(vertexCount);
            Release(region.mesh);
            region.mesh = mesh;
            region.filter.sharedMesh = mesh;
        }

        int Collect(Chunk chunk)
        {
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
            return vertexCount;
        }

        Mesh Merge(int vertexCount)
        {
            var mesh = new Mesh { name = "FlorestaDistante" };
            mesh.indexFormat = vertexCount > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            if (active.Count > 0) mesh.CombineMeshes(active.ToArray(), true, true, false);
            mesh.UploadMeshData(true);
            return mesh;
        }

        void Rebuild(Chunk chunk)
        {
            active.Clear();
            Mesh mesh = Merge(Collect(chunk));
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
            for (int i = 0; i < regions.Count; i++) Release(regions[i].mesh);
            regions.Clear();
        }

        static void Release(Mesh mesh)
        {
            if (mesh == null) return;
            if (Application.isPlaying) Destroy(mesh);
            else DestroyImmediate(mesh);
        }
    }
}
