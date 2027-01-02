using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(-150)]
    public partial class TerrainGenerator : MonoBehaviour, IWorldHeights
    {
        const float obstacleCellSize = 8f;
        const float chunkSize = 60f;

        public Material terrainMaterial;
        public Transform propsRoot;
        public GameObject waterPrefab;
        public Renderer water;
        public GameObject plantedBushPrefab;
        public float cellSize = 2.5f;
        public int prewarmMapResolution = mapResolution;

        readonly List<Obstacle> queryBuffer = new List<Obstacle>();
        readonly Dictionary<int, ResourceNode> nodes = new Dictionary<int, ResourceNode>();
        readonly List<ResourceNode> nodeList = new List<ResourceNode>();
        readonly List<Vector2> clearings = new List<Vector2>();
        public IReadOnlyList<Vector2> buildingSites => clearings;
        readonly List<TerrainPatch> patches = new List<TerrainPatch>();
        readonly List<RoadSegment> roads = new List<RoadSegment>();
        readonly List<Object> ownedAssets = new List<Object>();
        TerrainShape terrainShape;
        WorldNoise paintNoise;
        float[] heights;
        const ushort noSwatch = ushort.MaxValue;
        ushort[] triangleSwatches;
        byte[] paint;
        byte[] paintOwner;
        int cells;
        int verts;
        int chunkCount;
        float step = 2.5f;
        float origin = -160f;
        float extent = 320f;
        List<Obstacle>[] obstacleCells;
        int obstacleGridSize;
        float obstacleOrigin;
        float maxObstacleRadius;
        GameObject terrainObject;
        Texture2D mapTexture;
        int mapTextureResolution;
        int mapTextureGeneration = -1;

        public bool isGenerated { get; private set; }
        public MapDefinition map { get; private set; }
        public int seed { get; private set; }
        public int generation { get; private set; }
        public int worldGeneration { get; private set; }
        public int askedGeneration { get; private set; }
        public Biome biome { get; private set; }
        public float seaLevel { get; private set; }
        public float boundaryRadius { get; private set; } = 145f;
        public float islandRadius { get; private set; } = 135f;
        public float beachHeight { get; private set; } = 1.4f;
        public float maxHeight { get; private set; } = 22f;
        public int obstacleCount { get; private set; }
        public long lastGenerationMilliseconds { get; private set; }
        public float mapWorldSize => extent;
        public TerrainShape shape => terrainShape;
        public IReadOnlyList<ResourceNode> resourceNodes => nodeList;
        public IReadOnlyList<RoadSegment> roadSegments => roads;

        void Awake()
        {
            Game.terrain = this;
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = Vector3.one;
            EnsureWater();
        }

        void OnDestroy()
        {
            if (Game.terrain == this) Game.terrain = null;
            for (int i = 0; i < ownedAssets.Count; i++) DestroyAsset(ownedAssets[i]);
            ownedAssets.Clear();
            if (mapTexture != null) DestroyAsset(mapTexture);
            mapTexture = null;
        }

        LoadPlan plan = new LoadPlan();
        bool fresh;
        bool played;
        readonly List<Behaviour> sleepers = new List<Behaviour>();

        public WorldTicket ticket { get; set; }

        public void Hold(Behaviour behaviour)
        {
            if (behaviour == null || !behaviour.enabled) return;
            behaviour.enabled = false;
            sleepers.Add(behaviour);
        }

        void WakeAll()
        {
            for (int i = 0; i < sleepers.Count; i++) if (sleepers[i] != null) sleepers[i].enabled = true;
            sleepers.Clear();
        }

        public bool Take(WorldTicket wanted)
        {
            if (!fresh || !isGenerated || !ticket.Matches(wanted)) return false;
            fresh = false;
            return true;
        }

        public void GenerateWorld(MapDefinition map, int seed, int requestedGeneration = 0)
        {
            LoadRun.Finish(GenerateSteps(map, seed, requestedGeneration, !Application.isPlaying || Game.world != null, new LoadPlan(), false));
        }

        public IEnumerator<LoadPause> GenerateSteps(MapDefinition map, int seed, int requestedGeneration, bool complete, LoadPlan loadPlan, bool gradual)
        {
            if (map == null)
            {
                Debug.LogWarning("[Mundo] GenerateWorld chamado sem mapa.");
                yield break;
            }
            var watch = System.Diagnostics.Stopwatch.StartNew();
            plan = loadPlan;
            fresh = false;
            scatterBackdrop = !complete;
            PoiGenerator pois = ResolvePois();
            bool placing = pois != null;
            if (gradual)
            {
                plan.Begin(LoadStep.Clean, 3f);
                if (complete) LoadAssets.Prepare();
                yield return LoadPause.Run(CleanSteps(pois));
            }
            lots.Clear();
            if (map.biome == Biome.Cavern && placing) yield return LoadPause.Run(SoundSteps(map, seed, requestedGeneration, pois));
            ClearGenerated();
            this.map = map;
            this.seed = seed;
            int wantedGeneration = requestedGeneration > 0 ? requestedGeneration : SaveMigration.currentGeneration;
            askedGeneration = wantedGeneration;
            worldGeneration = PieceCatalog.LandGeneration(map.biome, wantedGeneration);
            generation++;
            biome = map.biome;
            seaLevel = map.seaLevel;
            islandRadius = Mathf.Max(20f, map.islandRadius);
            boundaryRadius = Mathf.Max(islandRadius + 4f, map.boundaryRadius);
            maxHeight = Mathf.Max(4f, map.maxHeight);
            int worldSeed = WorldNoise.Combine(seed, WorldNoise.StableHash(map.id));
            var shapeSettings = new TerrainShapeSettings { biome = map.biome, islandRadius = islandRadius, boundaryRadius = boundaryRadius, maxHeight = maxHeight, seaLevel = seaLevel };
            yield return LoadPause.Work(() => terrainShape = new TerrainShape(shapeSettings, worldSeed));
            beachHeight = terrainShape.beachHeight;
            if (PieceCatalog.Wide(map.biome, wantedGeneration)) yield return LoadPause.Work(() => ocean = new OceanShape(map.biome, worldSeed));
            paintNoise = new WorldNoise(WorldNoise.Combine(worldSeed, 303));
            ConfigureGrid(map.size);
            if (biome == Biome.Cavern)
            {
                plan.Rename(LoadStep.Relief, "Descendo pelo poço");
                plan.Rename(LoadStep.Caves, "Fechando o teto da caverna");
                plan.Rename(LoadStep.Plants, "Semeando os fungos");
                plan.Rename(LoadStep.Cover, "Acendendo os cristais");
                plan.Rename(LoadStep.Places, "Erguendo os castelos");
                plan.Rename(LoadStep.Ways, "Assentando os caminhos");
                plan.Rename(LoadStep.Water, "Enchendo o lago");
            }
            else if (placing) yield return LoadPause.Run(TownMatter.Prepare());
            if (placing) yield return LoadPause.Run(AbismoLibrary.Prepare(biome, worldGeneration));
            if (placing && ocean != null) yield return LoadPause.Run(AbismoLibrary.PrepareSea(gradual));
            plan.Begin(LoadStep.Relief);
            yield return LoadPause.Work(() => BuildHeights(worldSeed));
            plan.Paint(Vector2.zero, extent, TileState.Relief);
            plan.Begin(LoadStep.Plan, 4f);
            if (placing) yield return LoadPause.Try(pois.PlanSteps(map, seed, this));
            plan.Reach(3f);
            yield return LoadPause.Work(() => PlanClearings(worldSeed, placing ? pois : null));
            plan.Begin(LoadStep.Roads, 4f);
            yield return LoadPause.Work(ApplyPatches);
            if (biome == Biome.Cavern) yield return LoadPause.Work(SettleCavern);
            DigPieces(placing ? pois : null);
            LayFloors(placing ? pois : null);
            plan.Advance();
            if (gradual && complete) yield return LoadPause.Run(LoadAssets.Places());
            PlanDeadzone(pois);
            yield return LoadPause.slice;
            yield return LoadPause.Work(() => GradeRoads(placing ? pois : null));
            yield return LoadPause.Work(ShapeCeiling);
            plan.Begin(LoadStep.CavePlan, 2f);
            yield return LoadPause.Work(() => PlanCaves(worldSeed, placing ? pois : null));
            plan.Advance();
            yield return LoadPause.Run(PlaceGuest(worldSeed, pois));
            PlaceAnnexes(worldSeed, pois);
            LiftZoneRoad();
            PlaceSea(placing ? pois : null);
            yield return LoadPause.slice;
            if (biome == Biome.Cavern) yield return LoadPause.Work(() => SettleWilds(worldSeed));
            plan.Begin(LoadStep.Ground);
            yield return LoadPause.Run(BuildTerrain(worldSeed));
            yield return LoadPause.Run(BuildOcean(worldSeed));
            ResetObstacles();
            yield return LoadPause.Run(BuildCaves());
            yield return LoadPause.Run(BuildCeiling(worldSeed));
            yield return LoadPause.Try(ScatterAround(worldSeed, pois));
            if (placing) yield return LoadPause.Try(pois.BuildSteps(plan));
            yield return LoadPause.Run(BuildWater());
            if (Application.isPlaying) Physics.SyncTransforms();
            yield return LoadPause.slice;
            if (complete && Application.isPlaying && prewarmMapResolution > 0 && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null) yield return LoadPause.Run(PaintMap(prewarmMapResolution));
            plan.Advance();
            canopyCells = null;
            StashShelf.Drop();
            if (gradual && complete) yield return LoadPause.Run(LoadAssets.Settle());
            if (gradual) yield return LoadPause.Run(LoadMemory.Collect());
            isGenerated = true;
            WakeAll();
            fresh = complete;
            played = complete;
            plan.Finish();
            Debug.Log("[Mundo] etapas: " + plan.laps);
            lastGenerationMilliseconds = watch.ElapsedMilliseconds;
            Debug.Log($"[Mundo] {map.displayName} (semente {seed}) gerado em {lastGenerationMilliseconds} ms: {nodeList.Count} recursos, {obstacleCount} obstáculos, {terrainChunkCount} blocos de terreno, {terrainTriangleCount} triângulos, {caveLayouts.Count} cavernas ({caveTriangleCount} triângulos, {caveNodeCount} minérios, {caveCrateCount} caixas, {caveLightCount} luzes).");
            GameEvents.RaiseWorldReady();
        }

        public float GetHeight(float x, float z)
        {
            if (heights == null) return seaLevel;
            if (ocean != null && InOcean(x, z)) return SeaHeight(x, z);
            Locate(x, z, out int index, out float fx, out float fz);
            float h00 = heights[index];
            float h10 = heights[index + 1];
            float h01 = heights[index + verts];
            float h11 = heights[index + verts + 1];
            if (fx >= fz) return h00 + fx * (h10 - h00) + fz * (h11 - h10);
            return h00 + fz * (h01 - h00) + fx * (h11 - h01);
        }

        public Vector3 GetNormal(float x, float z)
        {
            if (heights == null) return Vector3.up;
            if (ocean != null && InOcean(x, z)) return SeaNormal(x, z, 1.25f);
            Locate(x, z, out int index, out float fx, out float fz);
            float h00 = heights[index];
            float h10 = heights[index + 1];
            float h01 = heights[index + verts];
            float h11 = heights[index + verts + 1];
            float riseX = fx >= fz ? h10 - h00 : h11 - h01;
            float riseZ = fx >= fz ? h11 - h10 : h01 - h00;
            return new Vector3(-riseX / step, 1f, -riseZ / step).normalized;
        }

        public bool IsLand(float x, float z) => GetHeight(x, z) > seaLevel + 0.25f;

        public Vector3 ClampToBounds(Vector3 position)
        {
            float distanceSquared = position.x * position.x + position.z * position.z;
            float most = reachRadius;
            if (distanceSquared <= most * most) return position;
            float factor = most / Mathf.Sqrt(distanceSquared);
            position.x *= factor;
            position.z *= factor;
            return position;
        }

        public Vector3 ClampToLand(Vector3 position)
        {
            Vector2 flat = Vector2.ClampMagnitude(new Vector2(position.x, position.z), boundaryRadius);
            return new Vector3(flat.x, position.y, flat.y);
        }

        public bool TrySpawnPoint(Vector3 around, float minDistance, float maxDistance, out Vector3 point)
        {
            point = around;
            if (heights == null) return false;
            float inner = Mathf.Max(0f, Mathf.Min(minDistance, maxDistance));
            float outer = Mathf.Max(inner, Mathf.Max(minDistance, maxDistance));
            float limit = Mathf.Max(1f, boundaryRadius - 4f);
            float limitSquared = limit * limit;
            float minimumUp = Mathf.Cos(38f * Mathf.Deg2Rad);
            for (int attempt = 0; attempt < 40; attempt++)
            {
                float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float distance = Mathf.Sqrt(Mathf.Lerp(inner * inner, outer * outer, UnityEngine.Random.value));
                float x = around.x + Mathf.Cos(angle) * distance;
                float z = around.z + Mathf.Sin(angle) * distance;
                if (x * x + z * z > limitSquared) continue;
                if (!IsLand(x, z) || IsCaveFootprint(x, z) || IsDug(x, z)) continue;
                if (GetNormal(x, z).y < minimumUp) continue;
                QueryObstacles(new Vector3(x, 0f, z), 0.9f, queryBuffer);
                if (queryBuffer.Count > 0) continue;
                point = new Vector3(x, GetHeight(x, z), z);
                queryBuffer.Clear();
                return true;
            }
            queryBuffer.Clear();
            return false;
        }

        public void QueryObstacles(Vector3 position, float radius, List<Obstacle> results)
        {
            if (results == null) return;
            results.Clear();
            if (obstacleCells == null) return;
            radius = Mathf.Max(0f, radius);
            float reach = radius + maxObstacleRadius;
            int minX = ObstacleCell(position.x - reach);
            int maxX = ObstacleCell(position.x + reach);
            int minZ = ObstacleCell(position.z - reach);
            int maxZ = ObstacleCell(position.z + reach);
            for (int cz = minZ; cz <= maxZ; cz++)
            {
                for (int cx = minX; cx <= maxX; cx++)
                {
                    List<Obstacle> cell = obstacleCells[cz * obstacleGridSize + cx];
                    if (cell == null) continue;
                    for (int k = 0; k < cell.Count; k++)
                    {
                        Obstacle obstacle = cell[k];
                        float dx = obstacle.position.x - position.x;
                        float dz = obstacle.position.z - position.z;
                        float limit = radius + obstacle.radius;
                        if (dx * dx + dz * dz < limit * limit) results.Add(obstacle);
                    }
                }
            }
        }

        public void AddObstacle(Vector3 position, float radius)
        {
            if (obstacleCells == null || radius <= 0f) return;
            radius = Mathf.Min(radius, 4f);
            int index = ObstacleCell(position.z) * obstacleGridSize + ObstacleCell(position.x);
            if (obstacleCells[index] == null) obstacleCells[index] = new List<Obstacle>(4);
            obstacleCells[index].Add(new Obstacle { position = position, radius = radius });
            if (radius > maxObstacleRadius) maxObstacleRadius = radius;
            obstacleCount++;
        }

        public void AddPatch(TerrainPatch patch) => patches.Add(patch);

        public void AddRoad(RoadSegment road) => roads.Add(road);

        public ResourceNode GetNode(int nodeId)
        {
            return nodes.TryGetValue(nodeId, out ResourceNode node) && node != null ? node : null;
        }

        public GroundStyle PaintAt(float x, float z)
        {
            if (paint == null) return GroundStyle.None;
            if (IsCaveFootprint(x, z) || InCaveApproach(x, z)) return caveGround;
            int i = Mathf.FloorToInt((x - origin) / step);
            int j = Mathf.FloorToInt((z - origin) / step);
            if (i < 0 || j < 0 || i >= cells || j >= cells) return GroundStyle.None;
            return (GroundStyle)paint[j * cells + i];
        }

        public bool TrySwatchAt(float x, float z, out Swatch swatch)
        {
            swatch = Swatch.WaterDeep;
            if (triangleSwatches == null) return false;
            if (ocean != null && InOcean(x, z)) return TrySeaSwatch(x, z, out swatch);
            if (roadNetwork != null && roadNetwork.Paved(x, z))
            {
                swatch = Swatch.Asphalt;
                return true;
            }
            float gx = (x - origin) / step;
            float gz = (z - origin) / step;
            if (!(gx >= 0f) || !(gz >= 0f) || gx >= cells || gz >= cells) return false;
            int i = (int)gx;
            int j = (int)gz;
            ushort value = triangleSwatches[(j * cells + i) * 2 + (gx - i >= gz - j ? 0 : 1)];
            if (value == noSwatch) return false;
            swatch = (Swatch)value;
            return true;
        }

        public Texture2D BuildMapTexture(int resolution)
        {
            resolution = Mathf.Clamp(resolution, 64, 2048);
            if (mapTexture != null && mapTextureGeneration == generation && mapTextureResolution == resolution) return mapTexture;
            if (mapTexture != null) DestroyAsset(mapTexture);
            KeepMap(WorldMapPainter.Paint(this, resolution, false), resolution);
            return mapTexture;
        }

        void KeepMap(Texture2D texture, int resolution)
        {
            mapTexture = texture;
            mapTextureGeneration = generation;
            mapTextureResolution = resolution;
        }

        IEnumerator<LoadPause> PaintMap(int resolution)
        {
            resolution = Mathf.Clamp(resolution, 64, 2048);
            RoadNetwork network = Game.pois != null ? Game.pois.roadNetwork : null;
            IReadOnlyList<PoiMapMark> marks = Game.pois != null ? Game.pois.mapMarks : null;
            Color32[] pixels = null;
            yield return LoadPause.Work(() => pixels = WorldMapPainter.Pixels(this, resolution, network, marks));
            KeepMap(WorldMapPainter.Upload(pixels, resolution, false), resolution);
            yield return LoadPause.slice;
            if (ocean == null) yield break;
            yield return LoadPause.Work(() => pixels = WorldMapPainter.Chart(this, chartResolution));
            KeepChart(pixels);
            yield return LoadPause.slice;
        }

        public Vector2 WorldToMap01(Vector3 world) => new Vector2(world.x / chartSize + 0.5f, world.z / chartSize + 0.5f);

        public Vector2 WorldToGround01(Vector3 world) => new Vector2((world.x - origin) / extent, (world.z - origin) / extent);

        public Vector3 Map01ToWorld(Vector2 map01)
        {
            float x = (map01.x - 0.5f) * chartSize;
            float z = (map01.y - 0.5f) * chartSize;
            return new Vector3(x, GetHeight(x, z), z);
        }

        void EnsureWater()
        {
            if (water == null && waterPrefab != null)
            {
                GameObject instance = Instantiate(waterPrefab, transform);
                instance.name = waterPrefab.name;
                water = instance.GetComponentInChildren<Renderer>();
            }
            if (waterSystem == null && water != null) waterSystem = water.GetComponentInParent<WaterSystem>();
        }

        PoiGenerator ResolvePois()
        {
            if (Game.pois != null) return Game.pois;
            return GetComponent<PoiGenerator>();
        }

        void Locate(float x, float z, out int index, out float fx, out float fz)
        {
            float gx = (x - origin) / step;
            float gz = (z - origin) / step;
            if (!(gx > 0f)) gx = 0f;
            if (!(gz > 0f)) gz = 0f;
            if (gx > cells) gx = cells;
            if (gz > cells) gz = cells;
            int i = Mathf.Min((int)gx, cells - 1);
            int j = Mathf.Min((int)gz, cells - 1);
            fx = gx - i;
            fz = gz - j;
            index = j * verts + i;
        }

        IEnumerator<LoadPause> CleanSteps(PoiGenerator pois)
        {
            isGenerated = false;
            if (pois != null) yield return LoadPause.Run(pois.ClearSteps());
            plan.Advance();
            yield return LoadPause.Run(Dismantle(terrainObject));
            yield return LoadPause.Run(Dismantle(caveRoot));
            yield return LoadPause.Run(Dismantle(ceilingRoot));
            EnsurePropsRoot();
            for (int i = propsRoot.childCount - 1; i >= 0; i--) yield return LoadPause.Run(Dismantle(propsRoot.GetChild(i).gameObject));
            for (int i = ownedAssets.Count - 1; i >= 0; i--)
            {
                if (ownedAssets[i] != null) DestroyImmediate(ownedAssets[i]);
                if (i % 8 == 0) yield return LoadPause.slice;
            }
            ownedAssets.Clear();
            ClearGenerated();
            plan.Advance();
            yield return LoadPause.nextFrame;
            if (played) yield return LoadPause.Wait(Resources.UnloadUnusedAssets());
            played = false;
            yield return LoadPause.Run(LoadMemory.Collect());
        }

        public static IEnumerator<LoadPause> Dismantle(GameObject target)
        {
            if (target == null) yield break;
            Transform root = target.transform;
            if (root.childCount > 3)
            {
                for (int i = root.childCount - 1; i >= 0; i--) yield return LoadPause.Run(Dismantle(root.GetChild(i).gameObject));
            }
            DestroyImmediate(target);
            yield return LoadPause.slice;
        }

        void ClearGenerated()
        {
            isGenerated = false;
            fresh = false;
            sleepers.Clear();
            nodes.Clear();
            nodeList.Clear();
            patches.Clear();
            roads.Clear();
            ForgetEarth();
            ForgetOcean();
            buckets.Clear();
            if (terrainObject != null) Discard(terrainObject);
            terrainObject = null;
            ClearCaves();
            ClearCeiling();
            EnsurePropsRoot();
            for (int i = propsRoot.childCount - 1; i >= 0; i--) Discard(propsRoot.GetChild(i).gameObject);
            for (int i = 0; i < ownedAssets.Count; i++) DestroyAsset(ownedAssets[i]);
            ownedAssets.Clear();
            if (mapTexture != null) DestroyAsset(mapTexture);
            mapTexture = null;
            mapTextureGeneration = -1;
            obstacleCells = null;
            maxObstacleRadius = 0f;
            obstacleCount = 0;
        }

        static void Discard(GameObject target)
        {
            if (target == null) return;
            if (Application.isPlaying)
            {
                target.SetActive(false);
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }

        static void DestroyAsset(Object asset)
        {
            if (asset == null) return;
            if (Application.isPlaying) Destroy(asset);
            else DestroyImmediate(asset);
        }

        void EnsurePropsRoot()
        {
            if (propsRoot != null && propsRoot != transform) return;
            Transform existing = transform.Find("Props");
            if (existing == null)
            {
                existing = new GameObject("Props").transform;
                existing.SetParent(transform, false);
            }
            propsRoot = existing;
        }

        void ConfigureGrid(float size)
        {
            extent = Mathf.Max(40f, size);
            cells = Mathf.Max(8, Mathf.RoundToInt(extent / Mathf.Max(1f, cellSize)));
            verts = cells + 1;
            step = extent / cells;
            origin = -extent * 0.5f;
            heights = new float[verts * verts];
            paint = new byte[cells * cells];
            paintOwner = new byte[cells * cells];
            triangleSwatches = new ushort[cells * cells * 2];
            chunkCount = Mathf.Max(1, Mathf.CeilToInt(extent / chunkSize));
        }

        void ApplyPatches()
        {
            for (int r = 0; r < roads.Count; r++)
            {
                if (!roads[r].street) RasterRoad(roads[r]);
            }
            for (int p = 0; p < patches.Count; p++)
            {
                TerrainPatch patch = patches[p];
                if (patch.flatten) Flatten(patch);
                if (patch.style != GroundStyle.None && patch.paintRadius > 0f) RasterPatch(patch, (byte)Mathf.Min(255, p + 1));
            }
            for (int r = 0; r < roads.Count; r++)
            {
                if (roads[r].street) RasterRoad(roads[r]);
            }
        }

        void PlanClearings(int worldSeed, PoiGenerator pois)
        {
            clearings.Clear();
            if (KeepClearings(pois)) return;
            var rng = new System.Random(WorldNoise.Combine(worldSeed, 812));
            int tries = biome == Biome.Cavern ? 5000 : 600;
            for (int i = 0; i < tries && clearings.Count < 16; i++)
            {
                float x = ((float)rng.NextDouble() * 2 - 1) * islandRadius;
                float z = ((float)rng.NextDouble() * 2 - 1) * islandRadius;
                var center = new Vector2(x, z);
                if (center.magnitude > islandRadius * .81f || InClearing(center, 62) || terrainShape.InPond(x, z, 34)) continue;
                if (biome == Biome.Cavern && terrainShape.NearStream(x, z, 36f)) continue;
                if (worldGeneration >= 2 && RoadWithin(center, 34f)) continue;
                float y = GetHeight(x, z);
                if (y < seaLevel + 2f || (pois != null && pois.IsInsidePoi(new Vector3(x, y, z), 38))) continue;
                bool dry = true;
                for (int j = 0; j < 12; j++)
                {
                    float a = j * Mathf.PI / 6;
                    float edge = GetHeight(x + Mathf.Sin(a) * 30, z + Mathf.Cos(a) * 30);
                    if (edge < seaLevel + 1 || Mathf.Abs(edge - y) > 6) { dry = false; break; }
                }
                if (!dry) continue;
                clearings.Add(center);
                AddPatch(new TerrainPatch { center = center, height = y, flatRadius = 15, blend = 16, flatten = true });
            }
        }

        bool InClearing(Vector2 point, float distance)
        {
            foreach (var center in clearings)
                if ((center - point).sqrMagnitude < distance * distance) return true;
            return false;
        }

        void Flatten(TerrainPatch patch)
        {
            float reach = patch.flatRadius + Mathf.Max(0.01f, patch.blend);
            int minI = Mathf.Clamp(Mathf.FloorToInt((patch.center.x - reach - origin) / step), 0, verts - 1);
            int maxI = Mathf.Clamp(Mathf.CeilToInt((patch.center.x + reach - origin) / step), 0, verts - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((patch.center.y - reach - origin) / step), 0, verts - 1);
            int maxJ = Mathf.Clamp(Mathf.CeilToInt((patch.center.y + reach - origin) / step), 0, verts - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    float dx = origin + i * step - patch.center.x;
                    float dz = origin + j * step - patch.center.y;
                    float distance = Mathf.Sqrt(dx * dx + dz * dz);
                    if (distance >= reach) continue;
                    float weight = distance <= patch.flatRadius ? 1f : TerrainShape.SmoothStep01(1f - (distance - patch.flatRadius) / Mathf.Max(0.01f, patch.blend));
                    int index = j * verts + i;
                    if (patch.quay > 0f)
                    {
                        float ahead = dx * patch.seaward.x + dz * patch.seaward.y;
                        float aside = Mathf.Abs(dx * patch.seaward.y - dz * patch.seaward.x);
                        if (ahead > patch.quay)
                        {
                            float dredged = weight * TerrainShape.SmoothStep01(1f - (aside - patch.quayHalf) / 14f);
                            heights[index] = Mathf.Min(heights[index], Mathf.Lerp(heights[index], patch.seabed, dredged));
                            continue;
                        }
                        weight *= Mathf.Max(TerrainShape.SmoothStep01(1f - (aside - patch.quayHalf) / 8f), TerrainShape.SmoothStep01((patch.quay - 3f - ahead) / 11f));
                    }
                    heights[index] = Mathf.Lerp(heights[index], patch.height + patch.rise.x * dx + patch.rise.y * dz, weight);
                }
            }
        }

        void RasterPatch(TerrainPatch patch, byte owner)
        {
            float reach = patch.paintRadius * 1.15f;
            int minI = Mathf.Clamp(Mathf.FloorToInt((patch.center.x - reach - origin) / step), 0, cells - 1);
            int maxI = Mathf.Clamp(Mathf.FloorToInt((patch.center.x + reach - origin) / step), 0, cells - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((patch.center.y - reach - origin) / step), 0, cells - 1);
            int maxJ = Mathf.Clamp(Mathf.FloorToInt((patch.center.y + reach - origin) / step), 0, cells - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    float dx = origin + (i + 0.5f) * step - patch.center.x;
                    float dz = origin + (j + 0.5f) * step - patch.center.y;
                    float limit = patch.paintRadius * (0.88f + 0.24f * WorldNoise.Hash01(i, j, seed));
                    if (dx * dx + dz * dz > limit * limit) continue;
                    paint[j * cells + i] = (byte)patch.style;
                    paintOwner[j * cells + i] = owner;
                }
            }
        }

        void RasterRoad(RoadSegment road)
        {
            float half = road.width * 0.5f + step * 0.25f;
            float minX = Mathf.Min(road.start.x, road.end.x) - half - step;
            float maxX = Mathf.Max(road.start.x, road.end.x) + half + step;
            float minZ = Mathf.Min(road.start.y, road.end.y) - half - step;
            float maxZ = Mathf.Max(road.start.y, road.end.y) + half + step;
            int minI = Mathf.Clamp(Mathf.FloorToInt((minX - origin) / step), 0, cells - 1);
            int maxI = Mathf.Clamp(Mathf.FloorToInt((maxX - origin) / step), 0, cells - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((minZ - origin) / step), 0, cells - 1);
            int maxJ = Mathf.Clamp(Mathf.FloorToInt((maxZ - origin) / step), 0, cells - 1);
            Vector2 segment = road.end - road.start;
            float lengthSquared = Mathf.Max(0.0001f, segment.sqrMagnitude);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    var point = new Vector2(origin + (i + 0.5f) * step, origin + (j + 0.5f) * step);
                    float t = Mathf.Clamp01(Vector2.Dot(point - road.start, segment) / lengthSquared);
                    float limit = half + (WorldNoise.Hash01(i, j, seed + 17) - 0.5f) * 0.9f;
                    if ((point - (road.start + segment * t)).sqrMagnitude > limit * limit) continue;
                    int cell = j * cells + i;
                    if (!road.street && paint[cell] != (byte)GroundStyle.None) continue;
                    paint[cell] = (byte)GroundStyle.Road;
                    paintOwner[cell] = 0;
                }
            }
        }

        Swatch CavernStyle(GroundStyle style, int cell, float cx, float cz, float roll)
        {
            switch (style)
            {
                case GroundStyle.Road: return roll < 0.5f ? Swatch.CavernRockLight : roll < 0.82f ? Swatch.CavernRock : Swatch.Dirt;
                case GroundStyle.Plaza: return roll < 0.46f ? Swatch.CastleStoneDark : roll < 0.8f ? Swatch.CastleStone : Swatch.CavernRockLight;
                case GroundStyle.Concrete:
                    bool light = ((cell % cells + cell / cells) & 1) == 0;
                    if (roll < 0.1f) light = !light;
                    return light ? Swatch.Concrete : Swatch.ConcreteDark;
                case GroundStyle.Camp: return roll < 0.45f ? Swatch.CavernRock : roll < 0.75f ? Swatch.Dirt : Swatch.CavernMossDark;
                case GroundStyle.Arena:
                    int owner = paintOwner[cell] - 1;
                    float distance = owner >= 0 && owner < patches.Count ? Vector2.Distance(patches[owner].center, new Vector2(cx, cz)) : 0f;
                    if (roll < 0.05f) return Swatch.CavernMoss;
                    return ((int)(distance / 3.6f) & 1) == 0 ? Swatch.CastleStone : Swatch.CastleStoneDark;
                case GroundStyle.DeadZone: return roll < 0.5f ? Swatch.NadirCrust : roll < 0.82f ? Swatch.CavernRockDark : Swatch.NadirRedDark;
                default: return roll < 0.4f ? Swatch.CavernRockLight : roll < 0.75f ? Swatch.CavernMoss : Swatch.CavernRock;
            }
        }

        Swatch StyleSwatch(GroundStyle style, int cell, float cx, float cz, float roll)
        {
            if (biome == Biome.Cavern) return CavernStyle(style, cell, cx, cz, roll);
            switch (style)
            {
                case GroundStyle.Road:
                    if (biome == Biome.Tundra) return roll < 0.5f ? Swatch.Dirt : roll < 0.8f ? Swatch.SnowShadow : Swatch.TundraRock;
                    if (biome == Biome.Desert) return roll < 0.55f ? Swatch.Clay : Swatch.DesertSandDark;
                    return roll < 0.82f ? Swatch.Dirt : Swatch.SandWet;
                case GroundStyle.Plaza:
                    if (biome == Biome.Tundra) return roll < 0.5f ? Swatch.SnowShadow : roll < 0.8f ? Swatch.Dirt : Swatch.Snow;
                    if (biome == Biome.Desert) return roll < 0.5f ? Swatch.DesertSandDark : roll < 0.8f ? Swatch.Clay : Swatch.DesertSand;
                    return roll < 0.55f ? Swatch.Dirt : roll < 0.8f ? Swatch.GrassDark : Swatch.SandWet;
                case GroundStyle.Concrete:
                    {
                        int i = cell % cells;
                        int j = cell / cells;
                        bool light = ((i + j) & 1) == 0;
                        if (roll < 0.1f) light = !light;
                        if (biome == Biome.Desert) return light ? Swatch.Sandstone : Swatch.SandstoneDark;
                        return light ? Swatch.Concrete : Swatch.ConcreteDark;
                    }
                case GroundStyle.Camp:
                    if (biome == Biome.Tundra) return roll < 0.4f ? Swatch.SnowShadow : roll < 0.7f ? Swatch.TundraRock : Swatch.Dirt;
                    if (biome == Biome.Desert) return roll < 0.4f ? Swatch.Clay : roll < 0.8f ? Swatch.DesertSandDark : Swatch.SandstoneDark;
                    return roll < 0.5f ? Swatch.Dirt : roll < 0.8f ? Swatch.GrassDark : Swatch.RockDark;
                case GroundStyle.Arena:
                    {
                        int owner = paintOwner[cell] - 1;
                        float distance = 0f;
                        if (owner >= 0 && owner < patches.Count) distance = Vector2.Distance(patches[owner].center, new Vector2(cx, cz));
                        bool even = ((int)(distance / 3.2f) & 1) == 0;
                        if (biome == Biome.Tundra) return roll < 0.1f ? Swatch.Ice : even ? Swatch.StoneBlock : Swatch.SnowShadow;
                        if (biome == Biome.Desert) return roll < 0.08f ? Swatch.Clay : even ? Swatch.Sandstone : Swatch.SandstoneDark;
                        return roll < 0.1f ? Swatch.TreantMoss : even ? Swatch.StoneBlock : Swatch.StoneBlockDark;
                    }
                case GroundStyle.DeadZone:
                    if (biome == Biome.Tundra) return roll < 0.5f ? Swatch.TundraRock : roll < 0.8f ? Swatch.SnowShadow : Swatch.Gravel;
                    if (biome == Biome.Desert) return roll < 0.5f ? Swatch.Cinder : roll < 0.8f ? Swatch.DesertVarnish : Swatch.Basalt;
                    return roll < 0.5f ? Swatch.Mud : roll < 0.8f ? Swatch.Ichor : Swatch.Cinder;
                default:
                    if (biome == Biome.Tundra) return roll < 0.6f ? Swatch.SnowShadow : roll < 0.8f ? Swatch.Dirt : Swatch.Snow;
                    if (biome == Biome.Desert) return roll < 0.6f ? Swatch.DesertSandDark : Swatch.Clay;
                    return roll < 0.45f ? Swatch.Dirt : roll < 0.8f ? Swatch.GrassDark : Swatch.GrassMid;
            }
        }

        void ResetObstacles()
        {
            float reach = Mathf.Max(islandRadius, boundaryRadius) + obstacleCellSize;
            obstacleOrigin = -reach;
            obstacleGridSize = Mathf.Max(1, Mathf.CeilToInt(reach * 2f / obstacleCellSize));
            obstacleCells = new List<Obstacle>[obstacleGridSize * obstacleGridSize];
            maxObstacleRadius = 0f;
            obstacleCount = 0;
        }

        int ObstacleCell(float value) => Mathf.Clamp(Mathf.FloorToInt((value - obstacleOrigin) / obstacleCellSize), 0, obstacleGridSize - 1);
    }
}
