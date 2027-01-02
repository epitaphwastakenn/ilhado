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
            public readonly List<Vector4> seats = new List<Vector4>();
            public float nearest = float.MaxValue;
            public bool hidden;
            public MeshFilter filter;
            public Mesh mesh;
            public int signature;
            public MeshRenderer renderer;
            public Region region;
            public Vector3 middle;
            public float radius;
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
        const float handing = 0.84f;
        const int seatChannel = 3;
        const string farShader = "VistaArvore";
        const string farKeyword = "_VISTA_FAR";
        const float patience = 0.8f;

        static readonly int treesId = Shader.PropertyToID("_VistaTrees");

        readonly List<Chunk> chunks = new List<Chunk>();
        readonly List<CombineInstance> active = new List<CombineInstance>();
        readonly List<Vector4> seated = new List<Vector4>();
        readonly List<Vector4> spread = new List<Vector4>();
        readonly List<Region> regions = new List<Region>();
        Region[] regionGrid;
        Chunk[] grid;
        int gridSize;
        float gridOrigin;
        float handover;
        Material material;
        int cursor;
        float reachNow;
        float reachNext;
        float askedAt;
        Vector3 lastEye;
        Material dressed;

        public int chunkCount => chunks.Count;
        public int treeCount { get; private set; }
        public int rebuildCount { get; private set; }

        public static FarForest current { get; private set; }
        public static bool isSeated => current != null && current.dressed != null;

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

        public void Add(Mesh mesh, Material sharedMaterial, Matrix4x4 matrix, ResourceNode node, Vector4 seat = default)
        {
            if (grid == null || mesh == null) return;
            if (material == null) material = Dress(sharedMaterial);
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
            chunk.seats.Add(seat);
            chunk.nearest = Mathf.Min(chunk.nearest, seat.w);
            treeCount++;
        }

        Material Dress(Material shared)
        {
            if (shared == null) return null;
            if (shared.shader.keywordSpace.FindKeyword(farKeyword).isValid)
            {
                dressed = new Material(shared) { name = shared.name + " Longe" };
                dressed.EnableKeyword(farKeyword);
                return dressed;
            }
            Shader shader = Resources.Load<Shader>(farShader);
            if (shader == null || !shared.HasProperty("_BaseMap")) return shared;
            dressed = new Material(shader) { name = shared.name + " Longe" };
            dressed.SetTexture("_BaseMap", shared.GetTexture("_BaseMap"));
            dressed.SetColor("_BaseColor", shared.GetColor("_BaseColor"));
            return dressed;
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
                chunk.middle = renderer.bounds.center;
                chunk.radius = renderer.bounds.extents.magnitude;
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
            float span = QualitySettings.lodBias / (2f * Mathf.Max(0.01f, Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad)));
            if (span <= reachNow || (eye - lastEye).sqrMagnitude > 625f) reachNow = span;
            else if (Mathf.Approximately(span, reachNext)) reachNow = Time.unscaledTime - askedAt > patience ? span : reachNow;
            if (!Mathf.Approximately(span, reachNext)) askedAt = Time.unscaledTime;
            reachNext = span;
            lastEye = eye;
            Shader.SetGlobalVector(treesId, new Vector4(reachNow, 0f, 0f, 0f));
            for (int i = 0; i < chunks.Count; i++)
            {
                Chunk chunk = chunks[i];
                bool hidden = chunk.region != null && chunk.region.far;
                if (!hidden && VistaFade.former)
                {
                    float limitOld = handover * span * referenceViewSpan / assumedLodBias;
                    hidden = (chunk.middle - eye).sqrMagnitude < limitOld * limitOld;
                }
                else if (!hidden && chunk.nearest > 0f)
                {
                    float limitNear = chunk.nearest * reachNow * handing - chunk.radius;
                    hidden = limitNear > 0f && (chunk.middle - eye).sqrMagnitude < limitNear * limitNear;
                }
                if (hidden == chunk.hidden) continue;
                chunk.hidden = hidden;
                chunk.renderer.enabled = !hidden;
            }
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
                    region.chunks[k].hidden = far;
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
            seated.Clear();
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
                seated.Add(chunk.seats[i]);
                vertexCount += instance.mesh.vertexCount;
            }
            return vertexCount;
        }

        Mesh Merge(int vertexCount)
        {
            var mesh = new Mesh { name = "FlorestaDistante" };
            mesh.indexFormat = vertexCount > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            if (active.Count > 0)
            {
                mesh.CombineMeshes(active.ToArray(), true, true, false);
                spread.Clear();
                for (int i = 0; i < active.Count; i++) for (int k = active[i].mesh.vertexCount; k > 0; k--) spread.Add(seated[i]);
                mesh.SetUVs(seatChannel, spread);
            }
            mesh.UploadMeshData(true);
            return mesh;
        }

        void Rebuild(Chunk chunk)
        {
            active.Clear();
            seated.Clear();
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
            if (dressed != null) Destroy(dressed);
        }

        static void Release(Mesh mesh)
        {
            if (mesh == null) return;
            if (Application.isPlaying) Destroy(mesh);
            else DestroyImmediate(mesh);
        }
    }
}
