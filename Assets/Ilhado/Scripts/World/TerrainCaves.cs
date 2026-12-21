using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const byte caveInteriorFlag = 1;
        const byte caveOpenFlag = 2;
        const float caveVoxel = 1f;
        const float caveTileSize = 24f;
        const int lidDivisions = 4;
        const GroundStyle caveGround = (GroundStyle)255;

        static readonly float[] caveBandDepth = { 3f, 10f, 18f };
        static readonly float[] caveBandLight = { 1f, 0.6f, 0.43f, 0.33f };

        readonly List<CaveLayout> caveLayouts = new List<CaveLayout>();
        const int caveTarget = 8;
        readonly CavePlanner cavePlanner = new CavePlanner();
        float[] surfaceHeights;
        byte[] caveCellOwner;
        byte[] caveCellFlags;
        byte[] lidSwatches;
        GameObject caveRoot;

        public IReadOnlyList<CaveLayout> caves => caveLayouts;
        public int caveTriangleCount { get; private set; }
        public int caveNodeCount { get; private set; }
        public int caveCrateCount { get; private set; }
        public int caveLightCount { get; private set; }

        partial void PlanCaves(int worldSeed, PoiGenerator pois)
        {
            caveLayouts.Clear();
            surfaceHeights = null;
            caveCellOwner = null;
            caveCellFlags = null;
            lidSwatches = null;
            if (map == null || terrainShape == null) return;
            cavePlanner.Reset();
            bool hasArena = false;
            Vector2 arena = Vector2.zero;
            if (pois != null)
            {
                IReadOnlyList<PoiInfo> list = pois.pois;
                for (int i = 0; i < list.Count; i++)
                {
                    PoiInfo poi = list[i];
                    cavePlanner.AddKeepOut(new Vector2(poi.position.x, poi.position.z), poi.radius + 14f);
                    if (poi.kind != PoiKind.BossArena || hasArena) continue;
                    hasArena = true;
                    arena = new Vector2(poi.position.x, poi.position.z);
                }
            }
            for (int i = 0; i < clearings.Count; i++) cavePlanner.AddKeepOut(clearings[i], 40f);
            for (int i = 0; i < roads.Count; i++) cavePlanner.AddRoad(roads[i].start, roads[i].end, roads[i].width * 0.5f + 10f);
            var settings = new CavePlanSettings { biome = biome, seed = WorldNoise.Combine(worldSeed, 9001), target = caveTarget, seaLevel = seaLevel, islandRadius = islandRadius, hasArena = hasArena, arena = arena };
            cavePlanner.Plan(terrainShape, GetHeight, settings);
            caveLayouts.AddRange(cavePlanner.caves);
            if (caveLayouts.Count == 0) return;
            surfaceHeights = (float[])heights.Clone();
            caveCellOwner = new byte[cells * cells];
            caveCellFlags = new byte[cells * cells];
            lidSwatches = new byte[cells * cells * 2];
            for (int c = 0; c < caveLayouts.Count; c++) Carve(caveLayouts[c], c);
        }

        void Carve(CaveLayout layout, int index)
        {
            int i0 = Mathf.Clamp(Mathf.FloorToInt((layout.minX - origin) / step), 0, verts - 1);
            int i1 = Mathf.Clamp(Mathf.CeilToInt((layout.maxX - origin) / step), 0, verts - 1);
            int j0 = Mathf.Clamp(Mathf.FloorToInt((layout.minZ - origin) / step), 0, verts - 1);
            int j1 = Mathf.Clamp(Mathf.CeilToInt((layout.maxZ - origin) / step), 0, verts - 1);
            int width = i1 - i0 + 1;
            int depth = j1 - j0 + 1;
            var interior = new bool[width * depth];
            var levels = new float[width * depth];
            Parallel.For(0, depth, row =>
            {
                var column = new CaveColumn(layout.capacity);
                float z = origin + (j0 + row) * step;
                for (int col = 0; col < width; col++)
                {
                    float x = origin + (i0 + col) * step;
                    int k = row * width + col;
                    layout.Column(x, z, column);
                    if (column.count == 0)
                    {
                        levels[k] = float.NaN;
                        continue;
                    }
                    float level = layout.Floor(column, x, z);
                    levels[k] = level;
                    interior[k] = layout.Distance(column, x, level + 1.2f, z) < 0f;
                }
            });
            var carved = new bool[width * depth];
            for (int row = 0; row < depth; row++)
            {
                for (int col = 0; col < width; col++)
                {
                    int k = row * width + col;
                    if (float.IsNaN(levels[k]) || !NearInterior(interior, width, depth, col, row)) continue;
                    int v = (j0 + row) * verts + i0 + col;
                    float target = Mathf.Max(levels[k], seaLevel + 1.5f);
                    if (target >= heights[v] - 0.01f) continue;
                    heights[v] = target;
                    carved[k] = true;
                }
            }
            byte owner = (byte)(index + 1);
            for (int row = 0; row < depth - 1; row++)
            {
                int j = j0 + row;
                if (j >= cells) continue;
                for (int col = 0; col < width - 1; col++)
                {
                    int i = i0 + col;
                    if (i >= cells) continue;
                    int k = row * width + col;
                    if (!carved[k] && !carved[k + 1] && !carved[k + width] && !carved[k + width + 1]) continue;
                    int cell = j * cells + i;
                    caveCellOwner[cell] = owner;
                    byte flags = 0;
                    if (interior[k] || interior[k + 1] || interior[k + width] || interior[k + width + 1]) flags |= caveInteriorFlag;
                    if (CornerOpen(layout, i, j)) flags |= caveOpenFlag;
                    caveCellFlags[cell] = flags;
                }
            }
        }

        static bool NearInterior(bool[] interior, int width, int depth, int col, int row)
        {
            for (int dz = -2; dz <= 2; dz++)
            {
                int r = row + dz;
                if (r < 0 || r >= depth) continue;
                for (int dx = -2; dx <= 2; dx++)
                {
                    int c = col + dx;
                    if (c >= 0 && c < width && interior[r * width + c]) return true;
                }
            }
            return false;
        }

        bool CornerOpen(CaveLayout layout, int i, int j)
        {
            for (int corner = 0; corner < 4; corner++)
            {
                int ci = i + (corner & 1);
                int cj = j + (corner >> 1);
                var point = new Vector3(origin + ci * step, surfaceHeights[cj * verts + ci], origin + cj * step);
                if (layout.Distance(point) < 0.6f) return true;
            }
            return false;
        }

        int CaveCell(float x, float z)
        {
            if (caveCellOwner == null) return -1;
            float gx = (x - origin) / step;
            float gz = (z - origin) / step;
            if (!(gx >= 0f) || !(gz >= 0f) || gx >= cells || gz >= cells) return -1;
            int cell = (int)gz * cells + (int)gx;
            return caveCellOwner[cell] != 0 ? cell : -1;
        }

        bool IsCaveCell(int i, int j) => caveCellOwner != null && caveCellOwner[j * cells + i] != 0;

        public bool IsCaveFootprint(float x, float z) => CaveCell(x, z) >= 0;

        bool InCaveApproach(float x, float z)
        {
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                List<CaveMouth> mouths = caveLayouts[c].mouths;
                for (int m = 0; m < mouths.Count; m++)
                {
                    CaveMouth mouth = mouths[m];
                    float dx = x - mouth.trench.x;
                    float dz = z - mouth.trench.z;
                    float along = dx * mouth.outward.x + dz * mouth.outward.y;
                    if (along < -10f || along > 11f) continue;
                    float lateral = Mathf.Abs(dx * -mouth.outward.y + dz * mouth.outward.x);
                    if (lateral < mouth.halfWidth + 1.2f + along * 0.12f) return true;
                }
            }
            return false;
        }

        public float SurfaceHeight(float x, float z)
        {
            int cell = CaveCell(x, z);
            if (cell < 0) return GetHeight(x, z);
            float top = Interpolate(surfaceHeights, x, z);
            if ((caveCellFlags[cell] & caveOpenFlag) != 0 && caveLayouts[caveCellOwner[cell] - 1].Distance(new Vector3(x, top, z)) < 0f) return GetHeight(x, z);
            return top;
        }

        public float GroundHeight(float x, float z, float referenceY)
        {
            if (CaveCell(x, z) < 0) return GetHeight(x, z);
            float top = SurfaceHeight(x, z);
            return referenceY < top - 1.2f ? GetHeight(x, z) : top;
        }

        public bool IsInsideCave(Vector3 point)
        {
            int cell = CaveCell(point.x, point.z);
            if (cell < 0 || point.y > Interpolate(surfaceHeights, point.x, point.z) + 0.5f) return false;
            return caveLayouts[caveCellOwner[cell] - 1].Distance(point) < 0f;
        }

        public float CaveDarknessAt(Vector3 point)
        {
            int cell = CaveCell(point.x, point.z);
            if (cell < 0 || point.y > Interpolate(surfaceHeights, point.x, point.z) - 0.2f) return 0f;
            CaveLayout layout = caveLayouts[caveCellOwner[cell] - 1];
            if (layout.Distance(point) > 0.8f) return 0f;
            return TerrainShape.SmoothStep01((layout.Depth(point.x, point.z) - 2.5f) / 13f);
        }

        public bool IsBuriedInCave(Vector3 feet)
        {
            int cell = CaveCell(feet.x, feet.z);
            if (cell < 0 || feet.y > Interpolate(surfaceHeights, feet.x, feet.z) - 0.6f) return false;
            CaveLayout layout = caveLayouts[caveCellOwner[cell] - 1];
            return layout.Distance(feet + Vector3.up * 0.5f) > 0.9f && layout.Distance(feet + Vector3.up * 1.3f) > 0.9f;
        }

        public bool TrySurfaceSwatchAt(float x, float z, out Swatch swatch)
        {
            int cell = CaveCell(x, z);
            if (cell < 0 || SurfaceHeight(x, z) < Interpolate(surfaceHeights, x, z) - 0.01f) return TrySwatchAt(x, z, out swatch);
            float gx = (x - origin) / step;
            float gz = (z - origin) / step;
            swatch = (Swatch)lidSwatches[cell * 2 + (gx - (int)gx >= gz - (int)gz ? 0 : 1)];
            return true;
        }

        float Interpolate(float[] field, float x, float z)
        {
            Locate(x, z, out int index, out float fx, out float fz);
            float h00 = field[index];
            float h10 = field[index + 1];
            float h01 = field[index + verts];
            float h11 = field[index + verts + 1];
            if (fx >= fz) return h00 + fx * (h10 - h00) + fz * (h11 - h10);
            return h00 + fz * (h01 - h00) + fx * (h11 - h01);
        }

        float RawSurface(float x, float z) => Interpolate(surfaceHeights, x, z);

        Vector3 SurfaceVertex(int i, int j) => new Vector3(origin + i * step, surfaceHeights[j * verts + i], origin + j * step);

        void PaintCaveCell(TerrainPainter painter, int i, int j, int cell, int rollSeed)
        {
            int ia = j * verts + i;
            Vector3 a = SurfaceVertex(i, j);
            Vector3 b = SurfaceVertex(i + 1, j);
            Vector3 c = SurfaceVertex(i + 1, j + 1);
            Vector3 d = SurfaceVertex(i, j + 1);
            int column = i * 2;
            float roll0 = WorldNoise.Hash01(column, j, rollSeed);
            float roll1 = WorldNoise.Hash01(column + 1, j, rollSeed);
            lidSwatches[cell * 2] = (byte)PickSwatch(painter, cell, a, b, c, ia, ia + 1, ia + verts + 1, roll0, WorldNoise.Hash01(column, j, rollSeed + 1));
            lidSwatches[cell * 2 + 1] = (byte)PickSwatch(painter, cell, a, c, d, ia, ia + verts + 1, ia + verts, roll1, WorldNoise.Hash01(column + 1, j, rollSeed + 1));
            CaveLayout layout = caveLayouts[caveCellOwner[cell] - 1];
            float x = origin + (i + 0.5f) * step;
            float z = origin + (j + 0.5f) * step;
            float depth = layout.Depth(x, z);
            float tone = CaveLayout.Value(x * 0.09f, 1.3f, z * 0.09f, layout.seed);
            triangleSwatches[cell * 2] = (byte)CaveFloorSwatch(layout.rock, depth, roll0, tone);
            triangleSwatches[cell * 2 + 1] = (byte)CaveFloorSwatch(layout.rock, depth, roll1, tone);
        }

        bool CaveRockPaint(float x, float z, float slope, float roll, out Swatch swatch)
        {
            swatch = Swatch.RockMid;
            float best = 0f;
            CaveLayout owner = null;
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                CaveLayout layout = caveLayouts[c];
                for (int m = 0; m < layout.mouths.Count; m++)
                {
                    CaveMouth mouth = layout.mouths[m];
                    float dx = x - mouth.position.x;
                    float dz = z - mouth.position.z;
                    float reach = mouth.halfWidth + 11f;
                    float squared = dx * dx + dz * dz;
                    if (squared > reach * reach * 2.4f) continue;
                    float along = dx * mouth.outward.x + dz * mouth.outward.y;
                    float stretch = along < 0f ? along * 0.6f : along * 1.3f;
                    float lateral = dx * -mouth.outward.y + dz * mouth.outward.x;
                    float distance = Mathf.Sqrt(stretch * stretch + lateral * lateral);
                    float weight = 1f - distance / reach;
                    if (weight <= best) continue;
                    best = weight;
                    owner = layout;
                }
            }
            if (owner == null) return false;
            float jitter = CaveLayout.Value(x * 0.35f, 7.1f, z * 0.35f, owner.seed) - 0.5f;
            if (best + jitter * 0.7f + (slope - 20f) * 0.012f < 0.26f) return false;
            swatch = OutcropSwatch(owner.rock, roll);
            return true;
        }

        static Swatch OutcropSwatch(CaveRock rock, float roll)
        {
            switch (rock)
            {
                case CaveRock.Slate: return roll < 0.45f ? Swatch.SlateRock : roll < 0.75f ? Swatch.TundraRock : Swatch.SlateDark;
                case CaveRock.Glacier: return roll < 0.5f ? Swatch.GlacierIce : roll < 0.8f ? Swatch.SlateRock : Swatch.GlacierBlue;
                case CaveRock.RedRock: return roll < 0.45f ? Swatch.RedRock : roll < 0.75f ? Swatch.Sandstone : Swatch.RedRockDark;
                default: return roll < 0.45f ? Swatch.BasaltLight : roll < 0.8f ? Swatch.Basalt : Swatch.Scree;
            }
        }

        void CollectLid(int i, int j, List<Vector3> points)
        {
            int cell = j * cells + i;
            Vector3 a = SurfaceVertex(i, j);
            Vector3 b = SurfaceVertex(i + 1, j);
            Vector3 c = SurfaceVertex(i + 1, j + 1);
            Vector3 d = SurfaceVertex(i, j + 1);
            CaveLayout layout = caveLayouts[caveCellOwner[cell] - 1];
            bool open = (caveCellFlags[cell] & caveOpenFlag) != 0;
            LidTriangle(layout, open, a, c, b, points);
            LidTriangle(layout, open, a, d, c, points);
        }

        static void LidTriangle(CaveLayout layout, bool open, Vector3 a, Vector3 b, Vector3 c, List<Vector3> points)
        {
            if (!open)
            {
                AddLid(a, b, c, points);
                return;
            }
            bool insideA = layout.Distance(a) < 0f;
            bool insideB = layout.Distance(b) < 0f;
            bool insideC = layout.Distance(c) < 0f;
            if (!insideA && !insideB && !insideC)
            {
                AddLid(a, b, c, points);
                return;
            }
            if (insideA && insideB && insideC) return;
            const int n = lidDivisions;
            var inside = new bool[(n + 1) * (n + 1)];
            var grid = new Vector3[(n + 1) * (n + 1)];
            for (int u = 0; u <= n; u++)
            {
                for (int v = 0; u + v <= n; v++)
                {
                    Vector3 point = a + (b - a) * (u / (float)n) + (c - a) * (v / (float)n);
                    grid[u * (n + 1) + v] = point;
                    inside[u * (n + 1) + v] = layout.Distance(point) < 0f;
                }
            }
            for (int u = 0; u < n; u++)
            {
                for (int v = 0; u + v < n; v++)
                {
                    int p00 = u * (n + 1) + v;
                    int p10 = (u + 1) * (n + 1) + v;
                    int p01 = u * (n + 1) + v + 1;
                    if (!(inside[p00] && inside[p10] && inside[p01])) AddLid(grid[p00], grid[p10], grid[p01], points);
                    if (u + v >= n - 1) continue;
                    int p11 = (u + 1) * (n + 1) + v + 1;
                    if (!(inside[p10] && inside[p11] && inside[p01])) AddLid(grid[p10], grid[p11], grid[p01], points);
                }
            }
        }

        static void AddLid(Vector3 a, Vector3 b, Vector3 c, List<Vector3> points)
        {
            points.Add(a);
            points.Add(b);
            points.Add(c);
        }

        partial void BuildCaves()
        {
            caveTriangleCount = 0;
            caveNodeCount = 0;
            caveCrateCount = 0;
            caveLightCount = 0;
            if (caveLayouts.Count == 0) return;
            caveRoot = new GameObject("Cavernas");
            caveRoot.layer = Layers.world;
            caveRoot.transform.SetParent(transform, false);
            var lighting = caveRoot.AddComponent<CaveLighting>();
            var surfaces = new CaveSurface[caveLayouts.Count];
            System.Func<float, float, float> surface = RawSurface;
            System.Func<float, float, float> floor = GetHeight;
            Parallel.For(0, caveLayouts.Count, c =>
            {
                var output = new CaveSurface();
                CaveMesher.Build(caveLayouts[c], caveVoxel, surface, floor, output);
                surfaces[c] = output;
            });
            PoiGenerator pois = ResolvePois();
            var context = new CaveContext(this, pois);
            var colliderMeshes = new List<Mesh>();
            var colliders = new List<MeshCollider>();
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                CaveBuild build = context.Begin(caveLayouts[c], c);
                AddCaveSurface(build, surfaces[c], colliderMeshes, colliders);
                AddCaveFloor(build);
                DecorateCave(build);
                FinishCave(build, lighting);
            }
            BakeColliders(colliderMeshes, colliders);
        }

        void AddCaveSurface(CaveBuild build, CaveSurface surface, List<Mesh> colliderMeshes, List<MeshCollider> colliders)
        {
            CaveLayout layout = build.layout;
            List<Vector3> vertices = surface.vertices;
            List<int> triangles = surface.triangles;
            int tilesX = Mathf.Max(1, Mathf.CeilToInt((layout.maxX - layout.minX) / caveTileSize));
            int tilesZ = Mathf.Max(1, Mathf.CeilToInt((layout.maxZ - layout.minZ) / caveTileSize));
            var tileTriangles = new List<int>[tilesX * tilesZ];
            int hashSeed = WorldNoise.Combine(layout.seed, 77);
            for (int t = 0; t < triangles.Count; t += 3)
            {
                Vector3 a = vertices[triangles[t]];
                Vector3 b = vertices[triangles[t + 1]];
                Vector3 c = vertices[triangles[t + 2]];
                Vector3 center = (a + b + c) / 3f;
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                float roll = WorldNoise.Hash01(t, layout.index, hashSeed);
                float depth = layout.Depth(center.x, center.z);
                float tone = CaveLayout.Value(center.x * 0.11f, center.y * 0.11f, center.z * 0.11f, layout.seed);
                Swatch swatch = center.y - GetHeight(center.x, center.z) < 0.9f && normal.y < 0.6f && depth > 4f ? WallBase(layout.rock, roll) : CaveWallSwatch(layout.rock, normal, depth, center.y, roll, tone);
                build.Kit(depth, roll).Triangle(a, b, c, swatch);
                int tx = Mathf.Clamp(Mathf.FloorToInt((center.x - layout.minX) / caveTileSize), 0, tilesX - 1);
                int tz = Mathf.Clamp(Mathf.FloorToInt((center.z - layout.minZ) / caveTileSize), 0, tilesZ - 1);
                int tile = tz * tilesX + tx;
                if (tileTriangles[tile] == null) tileTriangles[tile] = new List<int>();
                tileTriangles[tile].Add(t);
            }
            var remap = new int[vertices.Count];
            var stamp = new int[vertices.Count];
            for (int tile = 0; tile < tileTriangles.Length; tile++)
            {
                List<int> list = tileTriangles[tile];
                if (list == null) continue;
                var tileVertices = new List<Vector3>();
                var tileIndices = new int[list.Count * 3];
                for (int k = 0; k < list.Count; k++)
                {
                    for (int corner = 0; corner < 3; corner++)
                    {
                        int vertex = triangles[list[k] + corner];
                        if (stamp[vertex] != tile + 1)
                        {
                            stamp[vertex] = tile + 1;
                            remap[vertex] = tileVertices.Count;
                            tileVertices.Add(vertices[vertex]);
                        }
                        tileIndices[k * 3 + corner] = remap[vertex];
                    }
                }
                var mesh = new Mesh { name = "CavernaColisao" };
                if (tileVertices.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
                mesh.SetVertices(tileVertices);
                mesh.SetIndices(tileIndices, MeshTopology.Triangles, 0, true);
                ownedAssets.Add(mesh);
                var holder = new GameObject("Colisor " + tile);
                holder.layer = Layers.world;
                holder.transform.SetParent(build.root.transform, false);
                var meshCollider = holder.AddComponent<MeshCollider>();
                meshCollider.cookingOptions = colliderCooking;
                colliderMeshes.Add(mesh);
                colliders.Add(meshCollider);
            }
            caveTriangleCount += triangles.Count / 3;
        }

        void AddCaveFloor(CaveBuild build)
        {
            CaveLayout layout = build.layout;
            byte owner = (byte)(build.index + 1);
            int i0 = Mathf.Clamp(Mathf.FloorToInt((layout.minX - origin) / step), 0, cells - 1);
            int i1 = Mathf.Clamp(Mathf.CeilToInt((layout.maxX - origin) / step), 0, cells - 1);
            int j0 = Mathf.Clamp(Mathf.FloorToInt((layout.minZ - origin) / step), 0, cells - 1);
            int j1 = Mathf.Clamp(Mathf.CeilToInt((layout.maxZ - origin) / step), 0, cells - 1);
            int hashSeed = WorldNoise.Combine(layout.seed, 91);
            var trench = new List<Vector2Int>();
            for (int j = j0; j <= j1; j++)
            {
                for (int i = i0; i <= i1; i++)
                {
                    int cell = j * cells + i;
                    if (caveCellOwner[cell] != owner || (caveCellFlags[cell] & caveInteriorFlag) == 0) continue;
                    Vector3 a = Vertex(i, j);
                    Vector3 b = Vertex(i + 1, j);
                    Vector3 c = Vertex(i + 1, j + 1);
                    Vector3 d = Vertex(i, j + 1);
                    Vector3 first = (a + b + c) / 3f;
                    Vector3 second = (a + c + d) / 3f;
                    if (Mathf.Max(layout.Depth(first.x, first.z), layout.Depth(second.x, second.z)) < trenchDepth)
                    {
                        trench.Add(new Vector2Int(i, j));
                        continue;
                    }
                    build.Kit(layout.Depth(first.x, first.z), WorldNoise.Hash01(i * 2, j, hashSeed)).Triangle(a, c, b, (Swatch)triangleSwatches[cell * 2]);
                    build.Kit(layout.Depth(second.x, second.z), WorldNoise.Hash01(i * 2 + 1, j, hashSeed)).Triangle(a, d, c, (Swatch)triangleSwatches[cell * 2 + 1]);
                }
            }
            AddTrench(build.root.transform, trench);
        }

        void FinishCave(CaveBuild build, CaveLighting lighting)
        {
            for (int band = 0; band < build.bands.Length; band++)
            {
                MeshKit kit = build.bands[band];
                if (kit == null || kit.vertexCount == 0) continue;
                Mesh mesh = kit.ToMesh("Caverna");
                ownedAssets.Add(mesh);
                var holder = new GameObject("Faixa " + band);
                holder.layer = Layers.world;
                holder.transform.SetParent(build.root.transform, false);
                holder.AddComponent<MeshFilter>().sharedMesh = mesh;
                var meshRenderer = holder.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = terrainMaterial;
                meshRenderer.shadowCastingMode = band <= 1 ? ShadowCastingMode.On : ShadowCastingMode.Off;
                meshRenderer.receiveShadows = true;
                float light = caveBandLight[band] * (build.layout.rock == CaveRock.Glacier ? 1.45f : 1f);
                if (band > 0) lighting.Add(meshRenderer, Mathf.Min(1f, light), Opening(build.layout));
            }
            if (build.glow.vertexCount > 0)
            {
                Mesh mesh = build.glow.ToMesh("CavernaBrilho");
                ownedAssets.Add(mesh);
                var holder = new GameObject("Brilho");
                holder.layer = Layers.world;
                holder.transform.SetParent(build.root.transform, false);
                holder.AddComponent<MeshFilter>().sharedMesh = mesh;
                var meshRenderer = holder.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = build.context.glowMaterial != null ? build.context.glowMaterial : terrainMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
        }

        static Vector3 Opening(CaveLayout layout)
        {
            Vector3 center = layout.chambers[0].center;
            CaveMouth mouth = layout.mouths[0];
            Vector3 toward = mouth.position - center;
            toward.y = 0f;
            toward = toward.sqrMagnitude > 0.01f ? toward.normalized : new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            return (toward + Vector3.up * 0.35f).normalized;
        }

        static int CaveBand(float depth, float roll)
        {
            float jittered = depth + (roll - 0.5f) * 3.6f;
            int band = 0;
            while (band < caveBandDepth.Length && jittered >= caveBandDepth[band]) band++;
            return band;
        }

        static Swatch CaveWallSwatch(CaveRock rock, Vector3 normal, float depth, float height, float roll, float tone)
        {
            float deep = Mathf.Clamp01((depth - 3f) / 15f);
            bool near = deep < 0.18f + (tone - 0.5f) * 0.3f;
            bool ceiling = normal.y < -0.55f;
            bool main = roll < 0.84f;
            switch (rock)
            {
                case CaveRock.Slate:
                    if (near) return tone < 0.45f ? (main ? Swatch.SlateRock : Swatch.TundraRock) : (main ? Swatch.TundraRock : Swatch.SnowShadow);
                    if (ceiling) return main ? Swatch.SlateDark : Swatch.WolfDark;
                    return tone < 0.45f ? (main ? Swatch.SlateDark : Swatch.SlateRock) : (main ? Swatch.SlateRock : Swatch.SlateDark);
                case CaveRock.Glacier:
                    if (near) return tone < 0.5f ? (main ? Swatch.GlacierIce : Swatch.SnowMid) : (main ? Swatch.GlacierBlue : Swatch.GlacierIce);
                    if (tone < 0.24f && !ceiling) return main ? Swatch.SlateRock : Swatch.SlateDark;
                    if (ceiling) return main ? Swatch.GlacierBlue : Swatch.Ice;
                    return tone < 0.55f ? (main ? Swatch.GlacierBlue : Swatch.IceDark) : (main ? Swatch.Ice : Swatch.GlacierBlue);
                case CaveRock.RedRock:
                    {
                        float wobble = (tone - 0.5f) * 1.6f;
                        int layer = Mathf.FloorToInt((height + wobble) / 1.8f);
                        int stratum = ((layer % 4) + 4) % 4;
                        bool keep = roll < 0.9f;
                        if (deep > 0.5f || ceiling)
                        {
                            if (stratum == 0) return keep ? Swatch.RedRockDark : Swatch.DesertVarnish;
                            if (stratum == 1) return keep ? Swatch.DesertVarnish : Swatch.RedRockDark;
                            if (stratum == 2) return keep ? Swatch.RedRockDark : Swatch.SandstoneDark;
                            return keep ? Swatch.SandstoneDark : Swatch.RedRockDark;
                        }
                        if (stratum == 0) return keep ? Swatch.RedRock : Swatch.RedRockDark;
                        if (stratum == 1) return keep ? Swatch.Sandstone : Swatch.RedRock;
                        if (stratum == 2) return keep ? Swatch.RedRockDark : Swatch.RedRock;
                        return keep ? Swatch.PaleRock : Swatch.Sandstone;
                    }
                default:
                    if (near) return tone < 0.4f ? (main ? Swatch.MossRock : Swatch.BasaltLight) : (main ? Swatch.BasaltLight : Swatch.Basalt);
                    if (ceiling) return main ? Swatch.BasaltDark : Swatch.Basalt;
                    if (tone > 0.74f) return main ? Swatch.Cinder : Swatch.Basalt;
                    return tone < 0.45f ? (main ? Swatch.BasaltDark : Swatch.Basalt) : (main ? Swatch.Basalt : Swatch.BasaltDark);
            }
        }

        static Swatch WallBase(CaveRock rock, float roll)
        {
            switch (rock)
            {
                case CaveRock.Slate: return roll < 0.8f ? Swatch.SlateDark : Swatch.WolfDark;
                case CaveRock.Glacier: return roll < 0.8f ? Swatch.IceDark : Swatch.SlateDark;
                case CaveRock.RedRock: return roll < 0.75f ? Swatch.DesertVarnish : Swatch.RedRockDark;
                default: return roll < 0.85f ? Swatch.BasaltDark : Swatch.Cinder;
            }
        }

        static Swatch CaveFloorSwatch(CaveRock rock, float depth, float roll, float tone)
        {
            bool near = depth + (tone - 0.5f) * 6f < 5f;
            bool main = roll < 0.86f;
            bool first = tone < 0.5f;
            switch (rock)
            {
                case CaveRock.Slate:
                    if (near) return first ? (main ? Swatch.Gravel : Swatch.SnowShadow) : (main ? Swatch.SnowShadow : Swatch.Gravel);
                    return first ? (main ? Swatch.Gravel : Swatch.SlateDark) : (main ? Swatch.SlateDark : Swatch.Gravel);
                case CaveRock.Glacier:
                    if (near) return main ? Swatch.SnowShadow : Swatch.IceDark;
                    return first ? (main ? Swatch.IceDark : Swatch.Ice) : (main ? Swatch.Ice : Swatch.IceDark);
                case CaveRock.RedRock:
                    if (near) return first ? (main ? Swatch.Clay : Swatch.DesertSandDark) : (main ? Swatch.DesertSandDark : Swatch.Clay);
                    return first ? (main ? Swatch.Mud : Swatch.Clay) : (main ? Swatch.Clay : Swatch.Mud);
                default:
                    if (near) return first ? (main ? Swatch.Mud : Swatch.Gravel) : (main ? Swatch.Gravel : Swatch.Mud);
                    return first ? (main ? Swatch.Cinder : Swatch.Mud) : (main ? Swatch.Mud : Swatch.Cinder);
            }
        }

        void ClearCaves()
        {
            caveLayouts.Clear();
            surfaceHeights = null;
            caveCellOwner = null;
            caveCellFlags = null;
            lidSwatches = null;
            if (caveRoot != null) Discard(caveRoot);
            caveRoot = null;
        }
    }
}
