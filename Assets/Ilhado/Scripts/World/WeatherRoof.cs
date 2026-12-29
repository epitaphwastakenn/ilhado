using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public sealed class WeatherRoof
    {
        struct Slab
        {
            public Mesh mesh;
            public Matrix4x4 place;
            public Vector2 min;
            public Vector2 max;
        }

        const int resolution = 1024;
        const float size = 128f;
        const float slide = 9f;
        const float refresh = 1.6f;
        const float bareRefresh = 8f;
        const float emptyHeight = -1000f;

        static readonly int mapId = Shader.PropertyToID("_WxRoof");
        static readonly int areaId = Shader.PropertyToID("_WxRoofArea");
        static readonly int drawAreaId = Shader.PropertyToID("_WxDrawArea");
        static readonly int sweepFromId = Shader.PropertyToID("_WxSweepFrom");
        static readonly int sweepId = Shader.PropertyToID("_WxSweep");
        static readonly int spareId = Shader.PropertyToID("_WxSpare");

        readonly List<Slab> slabs = new List<Slab>(512);
        readonly List<MeshFilter> found = new List<MeshFilter>(256);
        readonly Dictionary<StructurePiece, MeshFilter[]> pieces = new Dictionary<StructurePiece, MeshFilter[]>();
        readonly Material material;
        CommandBuffer buffer;
        RenderTexture map;
        Vector2 corner;
        float timer;
        int structureCount = -1;
        int placeCount = -1;
        bool drawn;
        bool sheltered;

        public int drawCount { get; private set; }
        public bool isReady => drawn;

        public WeatherRoof(Material material)
        {
            this.material = material;
        }

        public void Forget()
        {
            slabs.Clear();
            pieces.Clear();
            placeCount = -1;
            structureCount = -1;
            drawn = false;
            Shader.SetGlobalVector(areaId, Vector4.zero);
        }

        public void Release()
        {
            Forget();
            if (buffer != null) buffer.Release();
            buffer = null;
            if (map == null) return;
            map.Release();
            Object.Destroy(map);
            map = null;
        }

        void Collect(TerrainGenerator terrain, PoiGenerator places)
        {
            slabs.Clear();
            Transform root = terrain.transform;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (child == terrain.propsRoot || child == terrain.ceilingHolder || (terrain.water != null && terrain.water.transform.IsChildOf(child))) continue;
                AddAll(child);
            }
            if (places == null || places.transform == root) return;
            for (int i = 0; i < places.transform.childCount; i++) AddAll(places.transform.GetChild(i));
        }

        void AddAll(Transform root)
        {
            found.Clear();
            root.GetComponentsInChildren(true, found);
            for (int i = 0; i < found.Count; i++)
            {
                MeshFilter filter = found[i];
                if (filter.sharedMesh == null || filter.gameObject.layer != Layers.world || filter.name == "Moveis" || filter.name == "Vidro" || filter.name == "Vitral") continue;
                if (!filter.TryGetComponent(out MeshRenderer shown)) continue;
                Bounds bounds = shown.bounds;
                if (bounds.size.x * bounds.size.z < 0.6f) continue;
                slabs.Add(new Slab { mesh = filter.sharedMesh, place = filter.transform.localToWorldMatrix, min = new Vector2(bounds.min.x, bounds.min.z), max = new Vector2(bounds.max.x, bounds.max.z) });
            }
            found.Clear();
        }

        public void Tick(Vector3 eye, Vector3 forward, float dt)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || material == null) return;
            timer -= dt;
            var ahead = new Vector2(forward.x, forward.z);
            Vector2 center = new Vector2(eye.x, eye.z) + Vector2.ClampMagnitude(ahead, 1f) * (size * 0.12f);
            Vector2 wanted = center - Vector2.one * (size * 0.5f);
            int structures = Game.building != null ? Game.building.count : 0;
            bool lost = map == null || !map.IsCreated();
            bool moved = (wanted - corner).sqrMagnitude > slide * slide;
            if (drawn && !lost && !moved && structures == structureCount && timer > 0f) return;
            int places = terrain.transform.childCount + (Game.pois != null ? Game.pois.transform.childCount * 4096 : 0) + AbismoPlaces.raised * 1048576;
            if (places != placeCount)
            {
                placeCount = places;
                Collect(terrain, Game.pois);
            }
            structureCount = structures;
            if (moved || !drawn)
            {
                float grid = size / resolution * 8f;
                corner = new Vector2(Mathf.Round(wanted.x / grid) * grid, Mathf.Round(wanted.y / grid) * grid);
            }
            Draw();
            timer = sheltered ? refresh : bareRefresh;
        }

        void Draw()
        {
            if (map == null) map = new RenderTexture(resolution, resolution, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear) { name = "TetosDoClima", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, useMipMap = false };
            if (!map.IsCreated()) map.Create();
            if (buffer == null) buffer = new CommandBuffer { name = "TetosDoClima" };
            buffer.Clear();
            buffer.SetRenderTarget(map);
            buffer.ClearRenderTarget(false, true, new Color(emptyHeight, 0f, 0f, 0f));
            var area = new Vector4(corner.x, corner.y, 1f / size, 1f);
            buffer.SetGlobalVector(drawAreaId, area);
            Vector2 far = corner + Vector2.one * size;
            drawCount = 0;
            sheltered = false;
            for (int i = 0; i < slabs.Count; i++)
            {
                Slab slab = slabs[i];
                if (slab.mesh == null || slab.max.x < corner.x || slab.max.y < corner.y || slab.min.x > far.x || slab.min.y > far.y) continue;
                Add(slab.mesh, slab.place);
            }
            AddStructures(far);
            Smooth();
            Graphics.ExecuteCommandBuffer(buffer);
            Shader.SetGlobalTexture(mapId, map);
            Shader.SetGlobalVector(areaId, area);
            drawn = true;
        }

        void Smooth()
        {
            if (material.passCount < 2) return;
            buffer.GetTemporaryRT(spareId, resolution, resolution, 0, FilterMode.Point, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
            Sweep(map, spareId, 1f, 0f, 0f);
            Sweep(spareId, map, 0f, 1f, 0f);
            Sweep(map, spareId, 1f, 0f, 1f);
            Sweep(spareId, map, 0f, 1f, 1f);
            buffer.ReleaseTemporaryRT(spareId);
        }

        void Sweep(RenderTargetIdentifier from, RenderTargetIdentifier to, float x, float y, float highest)
        {
            buffer.SetRenderTarget(to);
            buffer.SetGlobalTexture(sweepFromId, from);
            buffer.SetGlobalVector(sweepId, new Vector4(x, y, highest, resolution));
            buffer.DrawProcedural(Matrix4x4.identity, material, 1, MeshTopology.Triangles, 3);
        }

        void Add(Mesh mesh, Matrix4x4 place)
        {
            int parts = mesh.subMeshCount;
            for (int i = 0; i < parts; i++) buffer.DrawMesh(mesh, place, material, i, 0);
            drawCount += parts;
        }

        void AddStructures(Vector2 far)
        {
            if (Game.building == null) return;
            IReadOnlyList<StructurePiece> all = Game.building.structures;
            if (pieces.Count > all.Count + 256) pieces.Clear();
            for (int i = 0; i < all.Count; i++)
            {
                StructurePiece piece = all[i];
                if (piece == null) continue;
                Vector3 position = piece.transform.position;
                if (position.x < corner.x - 4f || position.z < corner.y - 4f || position.x > far.x + 4f || position.z > far.y + 4f) continue;
                sheltered = true;
                if (!pieces.TryGetValue(piece, out MeshFilter[] filters))
                {
                    filters = piece.GetComponentsInChildren<MeshFilter>();
                    pieces[piece] = filters;
                }
                for (int k = 0; k < filters.Length; k++)
                {
                    if (filters[k] != null && filters[k].sharedMesh != null) Add(filters[k].sharedMesh, filters[k].transform.localToWorldMatrix);
                }
            }
        }
    }
}
