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
        const float caveTileSize = 24f;
        const int caveRectMargin = 2;
        const GroundStyle caveGround = (GroundStyle)255;

        const float caveSnowLevel = 0.5f;

        static readonly int caveDustId = Shader.PropertyToID("_Dust");
        static readonly int caveDustLevelId = Shader.PropertyToID("_DustLevel");

        readonly List<CaveLayout> caveLayouts = new List<CaveLayout>();
        const int caveTarget = 8;
        readonly CavePlanner cavePlanner = new CavePlanner();
        readonly List<List<CaveRect>> caveRects = new List<List<CaveRect>>();
        public Material caveMaterial;
        float[] surfaceHeights;
        byte[] caveCellOwner;
        byte[] caveCellFlags;
        bool[] caveOpenCells;
        ushort[] lidSwatches;
        GameObject caveRoot;

        public IReadOnlyList<CaveLayout> caves => caveLayouts;
        public int caveTriangleCount { get; private set; }
        public int caveNodeCount { get; private set; }
        public int caveCrateCount { get; private set; }
        public int caveLightCount { get; private set; }
        public int caveRockTriangles { get; private set; }
        public int caveDecorTriangles { get; private set; }
        public long caveMilliseconds { get; private set; }

        void PlanCaves(int worldSeed, PoiGenerator pois)
        {
            caveLayouts.Clear();
            caveRects.Clear();
            surfaceHeights = null;
            caveCellOwner = null;
            caveCellFlags = null;
            caveOpenCells = null;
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
            var settings = new CavePlanSettings { biome = biome, seed = WorldNoise.Combine(worldSeed, 9001), target = caveTarget, seaLevel = seaLevel, islandRadius = islandRadius, hasArena = hasArena, arena = arena, generation = worldGeneration };
            bool kept = !sounding && lots.ready;
            if (!kept) cavePlanner.Plan(terrainShape, GetHeight, settings);
            if (kept) caveLayouts.AddRange(lots.caves);
            else caveLayouts.AddRange(cavePlanner.caves);
            if (caveLayouts.Count == 0) return;
            if (worldGeneration >= 2) RaiseCrags();
            surfaceHeights = (float[])heights.Clone();
            caveCellOwner = new byte[cells * cells];
            caveCellFlags = new byte[cells * cells];
            lidSwatches = new ushort[cells * cells * 2];
            for (int c = 0; c < caveLayouts.Count; c++) Carve(caveLayouts[c], c);
            OpenCaves();
        }

        void OpenCaves()
        {
            caveOpenCells = new bool[cells * cells];
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                CaveLayout layout = caveLayouts[c];
                var rects = new List<CaveRect>();
                for (int m = 0; m < layout.mouths.Count; m++)
                {
                    if (OpenRect(layout, c, m, out CaveRect rect)) rects.Add(rect);
                }
                caveRects.Add(rects);
            }
        }

        bool OpenRect(CaveLayout layout, int index, int mouth, out CaveRect rect)
        {
            rect = default;
            Vector3 center = Vector3.Lerp(layout.mouths[mouth].position, layout.mouths[mouth].trench, 0.5f);
            int reach = Mathf.CeilToInt(30f / step);
            int ci = Mathf.FloorToInt((center.x - origin) / step);
            int cj = Mathf.FloorToInt((center.z - origin) / step);
            int minI = int.MaxValue;
            int maxI = int.MinValue;
            int minJ = int.MaxValue;
            int maxJ = int.MinValue;
            for (int j = Mathf.Max(0, cj - reach); j <= Mathf.Min(cells - 1, cj + reach); j++)
            {
                for (int i = Mathf.Max(0, ci - reach); i <= Mathf.Min(cells - 1, ci + reach); i++)
                {
                    int cell = j * cells + i;
                    if (caveCellOwner[cell] != index + 1 || (caveCellFlags[cell] & caveOpenFlag) == 0) continue;
                    minI = Mathf.Min(minI, i);
                    maxI = Mathf.Max(maxI, i);
                    minJ = Mathf.Min(minJ, j);
                    maxJ = Mathf.Max(maxJ, j);
                }
            }
            CaveTunnel tunnel = layout.tunnels[layout.mouths[mouth].tunnel];
            for (int k = 0; k < tunnel.points.Length; k++)
            {
                Vector3 point = tunnel.points[k];
                if (k > 2 && RawSurface(point.x, point.z) - point.y > tunnel.heights[k] + 1f) break;
                float around = tunnel.halfWidths[k] + 1.2f;
                minI = Mathf.Min(minI, Mathf.FloorToInt((point.x - around - origin) / step));
                maxI = Mathf.Max(maxI, Mathf.FloorToInt((point.x + around - origin) / step));
                minJ = Mathf.Min(minJ, Mathf.FloorToInt((point.z - around - origin) / step));
                maxJ = Mathf.Max(maxJ, Mathf.FloorToInt((point.z + around - origin) / step));
            }
            if (minI > maxI) return false;
            minI = Mathf.Max(1, minI - caveRectMargin);
            minJ = Mathf.Max(1, minJ - caveRectMargin);
            maxI = Mathf.Min(cells - 2, maxI + caveRectMargin);
            maxJ = Mathf.Min(cells - 2, maxJ + caveRectMargin);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++) caveOpenCells[j * cells + i] = true;
            }
            rect = new CaveRect { minX = origin + minI * step, maxX = origin + (maxI + 1) * step, minZ = origin + minJ * step, maxZ = origin + (maxJ + 1) * step };
            return true;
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

        bool IsCaveOpening(int i, int j) => caveOpenCells != null && caveOpenCells[j * cells + i];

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
                    float along = dx * mouth.approach.x + dz * mouth.approach.y;
                    if (along < -10f || along > 11f) continue;
                    float lateral = Mathf.Abs(dx * -mouth.approach.y + dz * mouth.approach.x);
                    if (lateral < mouth.halfWidth + 1.2f + along * 0.12f) return true;
                }
            }
            return false;
        }

        public float SurfaceHeight(float x, float z)
        {
            int cell = CaveCell(x, z);
            if (cell < 0) return DryAt(x, z) ? Mathf.Max(GetHeight(x, z), Deadzone.center.y) : GetHeight(x, z);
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
            lidSwatches[cell * 2] = (ushort)PickSwatch(painter, cell, a, b, c, ia, ia + 1, ia + verts + 1, roll0, WorldNoise.Hash01(column, j, rollSeed + 1));
            lidSwatches[cell * 2 + 1] = (ushort)PickSwatch(painter, cell, a, c, d, ia, ia + verts + 1, ia + verts, roll1, WorldNoise.Hash01(column + 1, j, rollSeed + 1));
            CaveLayout layout = caveLayouts[caveCellOwner[cell] - 1];
            float x = origin + (i + 0.5f) * step;
            float z = origin + (j + 0.5f) * step;
            float depth = layout.Depth(x, z);
            float tone = CaveLayout.Value(x * 0.09f, 1.3f, z * 0.09f, layout.seed);
            triangleSwatches[cell * 2] = (ushort)CaveFloorSwatch(layout.rock, depth, roll0, tone);
            triangleSwatches[cell * 2 + 1] = (ushort)CaveFloorSwatch(layout.rock, depth, roll1, tone);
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

        bool CavePathPaint(float x, float z, float roll, out Swatch swatch)
        {
            swatch = Swatch.Dirt;
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                CaveLayout layout = caveLayouts[c];
                for (int m = 0; m < layout.mouths.Count; m++)
                {
                    CaveMouth mouth = layout.mouths[m];
                    float dx = x - mouth.trench.x;
                    float dz = z - mouth.trench.z;
                    float along = dx * mouth.approach.x + dz * mouth.approach.y;
                    if (along < -10f || along > 17f) continue;
                    float lateral = dx * -mouth.approach.y + dz * mouth.approach.x;
                    float bend = (CaveLayout.Value(along * 0.17f, 1.7f, m * 5.3f, layout.seed + 31) - 0.5f) * 5f * Mathf.Clamp01(along / 7f);
                    float width = Mathf.Lerp(mouth.halfWidth * 0.8f, 1.5f, Mathf.Clamp01(along / 13f)) + (roll - 0.5f) * 0.9f;
                    if (Mathf.Abs(lateral - bend) > width) continue;
                    swatch = PathSwatch(layout.rock, roll);
                    return true;
                }
            }
            return false;
        }

        static Swatch PathSwatch(CaveRock rock, float roll)
        {
            switch (rock)
            {
                case CaveRock.Slate: return roll < 0.5f ? Swatch.SnowShadow : roll < 0.8f ? Swatch.Gravel : Swatch.TundraRock;
                case CaveRock.Glacier: return roll < 0.6f ? Swatch.SnowShadow : Swatch.SnowMid;
                case CaveRock.RedRock: return roll < 0.4f ? Swatch.Clay : roll < 0.8f ? Swatch.SandstoneDark : Swatch.DesertSandDark;
                default: return roll < 0.45f ? Swatch.Dirt : roll < 0.8f ? Swatch.Mud : Swatch.Gravel;
            }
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
            Vector3 a = SurfaceVertex(i, j);
            Vector3 b = SurfaceVertex(i + 1, j);
            Vector3 c = SurfaceVertex(i + 1, j + 1);
            Vector3 d = SurfaceVertex(i, j + 1);
            points.Add(a);
            points.Add(c);
            points.Add(b);
            points.Add(a);
            points.Add(d);
            points.Add(c);
        }

        IEnumerator<LoadPause> BuildCaves()
        {
            caveTriangleCount = 0;
            caveNodeCount = 0;
            caveCrateCount = 0;
            caveLightCount = 0;
            cavePlants.Clear();
            caveProps.Clear();
            caveRockTriangles = 0;
            caveDecorTriangles = 0;
            if (caveLayouts.Count == 0) yield break;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            caveRoot = new GameObject("Cavernas");
            caveRoot.layer = Layers.world;
            caveRoot.transform.SetParent(transform, false);
            caveRoot.AddComponent<CaveLighting>();
            PoiGenerator pois = ResolvePois();
            var context = new CaveContext(this, pois);
            var builds = new CaveBuild[caveLayouts.Count];
            plan.Begin(LoadStep.Caves, builds.Length * 3f + 4f);
            for (int c = 0; c < builds.Length; c++)
            {
                builds[c] = context.Begin(caveLayouts[c], c);
                yield return LoadPause.slice;
                yield return LoadPause.Run(DecorateCave(builds[c]));
                plan.Advance();
                yield return LoadPause.slice;
            }
            var surfaces = new CaveSurface[builds.Length];
            var paints = new CavePaint[builds.Length];
            var solids = new CaveSurface[builds.Length];
            var planes = new CavePlanes[builds.Length];
            var ground = new CaveGround(this);
            var meshers = new CaveMesher[builds.Length];
            yield return LoadPause.Work(() => Parallel.For(0, builds.Length, c =>
            {
                meshers[c] = new CaveMesher(caveLayouts[c], ground, caveRects[c], step, origin);
                if (worldGeneration < 2) solids[c] = meshers[c].Build(null);
                surfaces[c] = meshers[c].Build(builds[c].collars);
                solids[c] ??= surfaces[c];
            }));
            plan.Advance(2f);
            for (int c = 0; c < builds.Length; c++)
            {
                HangFromLip(builds[c], meshers[c]);
                yield return LoadPause.slice;
            }
            yield return LoadPause.Work(() => Parallel.For(0, builds.Length, c =>
            {
                paints[c] = PaintSurface(builds[c], meshers[c], surfaces[c], caveRects[c]);
                planes[c] = new CavePlanes(surfaces[c], paints[c], surfaces[c].triangles.Count);
                AppendBoulders(builds[c], surfaces[c], paints[c]);
                AppendDecor(builds[c], builds[c].stone, true, surfaces[c], paints[c]);
                AppendDecor(builds[c], builds[c].decor, false, surfaces[c], paints[c]);
            }));
            plan.Advance(2f);
            var colliderMeshes = new List<Mesh>();
            var colliders = new List<MeshCollider>();
            for (int c = 0; c < builds.Length; c++)
            {
                yield return LoadPause.Run(AddCaveSurface(builds[c], surfaces[c], paints[c], planes[c]));
                plan.Advance();
                yield return LoadPause.Run(AddCaveColliders(builds[c], solids[c], colliderMeshes, colliders));
                RegisterCaveProps(builds[c], surfaces[c], FinishCave(builds[c]));
                caveDecorTriangles += builds[c].decor.triangleCount + builds[c].stone.triangleCount;
                foreach (CaveBoulder boulder in builds[c].boulders) caveRockTriangles += boulder.shape.triangles.Length / 3;
                plan.Advance();
                yield return LoadPause.slice;
            }
            yield return LoadPause.Run(BakeColliders(colliderMeshes, colliders));
            caveMilliseconds = watch.ElapsedMilliseconds;
        }

        Color DustColor(CaveLayout layout)
        {
            Color sum = Color.black;
            for (int m = 0; m < layout.mouths.Count; m++)
            {
                CaveMouth mouth = layout.mouths[m];
                TryGroundColorAt(mouth.position.x - mouth.outward.x * 9f, mouth.position.z - mouth.outward.y * 9f, out Color ground);
                sum += ground;
            }
            return Color.Lerp(sum / Mathf.Max(1, layout.mouths.Count), TintOf(layout).ledge, 0.6f);
        }

        int CaveTile(CaveLayout layout, Vector3 center, out int count)
        {
            int tilesX = Mathf.Max(1, Mathf.CeilToInt((layout.maxX - layout.minX) / caveTileSize));
            int tilesZ = Mathf.Max(1, Mathf.CeilToInt((layout.maxZ - layout.minZ) / caveTileSize));
            count = tilesX * tilesZ;
            int tx = Mathf.Clamp(Mathf.FloorToInt((center.x - layout.minX) / caveTileSize), 0, tilesX - 1);
            int tz = Mathf.Clamp(Mathf.FloorToInt((center.z - layout.minZ) / caveTileSize), 0, tilesZ - 1);
            return tz * tilesX + tx;
        }

        IEnumerator<LoadPause> AddCaveSurface(CaveBuild build, CaveSurface surface, CavePaint paint, CavePlanes planes)
        {
            List<Vector3> vertices = surface.vertices;
            List<int> triangles = surface.triangles;
            CaveTile(build.layout, Vector3.zero, out int count);
            var rockTiles = new List<int>[count];
            var earthTiles = new List<int>[count];
            for (int t = 0; t < triangles.Count; t += 3)
            {
                int a = triangles[t];
                int b = triangles[t + 1];
                int c = triangles[t + 2];
                int tile = CaveTile(build.layout, (vertices[a] + vertices[b] + vertices[c]) / 3f, out int _);
                List<int>[] visible = paint.bare[a] && paint.bare[b] && paint.bare[c] ? earthTiles : rockTiles;
                (visible[tile] ??= new List<int>()).Add(t);
            }
            var tiles = new CaveTiles(surface, paint);
            Material stone = null;
            if (caveMaterial != null)
            {
                stone = planes.Dress(caveMaterial, ownedAssets);
                stone.SetColor(caveDustId, DustColor(build.layout));
                if (biome != Biome.Cavern && (build.layout.rock == CaveRock.Slate || build.layout.rock == CaveRock.Glacier)) stone.SetFloat(caveDustLevelId, caveSnowLevel);
            }
            for (int tile = 0; tile < count; tile++)
            {
                if (rockTiles[tile] != null)
                {
                    Mesh mesh = stone != null ? tiles.Rock(rockTiles[tile]) : tiles.Earth(rockTiles[tile], this);
                    AddCaveTile(build, mesh, "Rocha " + tile, stone != null ? stone : groundMaterial);
                    build.tiles.Add(new CaveTileMesh { mesh = mesh, triangles = rockTiles[tile] });
                }
                if (earthTiles[tile] != null) AddCaveTile(build, tiles.Earth(earthTiles[tile], this), "Chao " + tile, groundMaterial);
                yield return LoadPause.slice;
            }
            caveTriangleCount += triangles.Count / 3;
        }

        IEnumerator<LoadPause> AddCaveColliders(CaveBuild build, CaveSurface surface, List<Mesh> colliderMeshes, List<MeshCollider> colliders)
        {
            List<Vector3> vertices = surface.vertices;
            List<int> triangles = surface.triangles;
            CaveTile(build.layout, Vector3.zero, out int count);
            var solidTiles = new List<int>[count];
            for (int t = 0; t < triangles.Count; t += 3)
            {
                int a = triangles[t];
                int b = triangles[t + 1];
                int c = triangles[t + 2];
                if (surface.parts[a] == CavePart.Ghost) continue;
                if (surface.parts[a] == CavePart.Floor && surface.parts[b] == CavePart.Floor && surface.parts[c] == CavePart.Floor) continue;
                Vector3 center = (vertices[a] + vertices[b] + vertices[c]) / 3f;
                if (surface.parts[a] == CavePart.Top && surface.parts[b] == CavePart.Top && surface.parts[c] == CavePart.Top && !IsCaveFootprint(center.x, center.z)) continue;
                int tile = CaveTile(build.layout, center, out int _);
                (solidTiles[tile] ??= new List<int>()).Add(t);
            }
            var tiles = new CaveTiles(surface, null);
            for (int tile = 0; tile < count; tile++)
            {
                if (solidTiles[tile] == null) continue;
                Mesh mesh = tiles.Solid(solidTiles[tile]);
                ownedAssets.Add(mesh);
                var holder = new GameObject("Colisor " + tile);
                holder.layer = Layers.world;
                holder.transform.SetParent(build.root.transform, false);
                var meshCollider = holder.AddComponent<MeshCollider>();
                meshCollider.cookingOptions = colliderCooking;
                colliderMeshes.Add(mesh);
                colliders.Add(meshCollider);
                yield return LoadPause.slice;
            }
        }

        void AddCaveTile(CaveBuild build, Mesh mesh, string name, Material material)
        {
            ownedAssets.Add(mesh);
            var holder = new GameObject(name);
            holder.layer = Layers.world;
            holder.transform.SetParent(build.root.transform, false);
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = holder.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = ShadowCastingMode.TwoSided;
            meshRenderer.receiveShadows = true;
        }

        Mesh FinishCave(CaveBuild build)
        {
            if (build.glow.vertexCount == 0) return null;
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
            return mesh;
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
            caveProps.Clear();
            surfaceHeights = null;
            caveCellOwner = null;
            caveCellFlags = null;
            caveOpenCells = null;
            caveRects.Clear();
            lidSwatches = null;
            if (caveRoot != null) Discard(caveRoot);
            caveRoot = null;
        }
    }
}
