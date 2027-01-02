using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        sealed class CombineBucket
        {
            public Material material;
            public bool shadows;
            public float cullDistance;
            public List<CombineInstance>[] chunks;
            public List<CombineInstance>[] loose;
        }

        sealed class VariantState
        {
            public ScatterVariant variant;
            public bool isNode;
            public Mesh combineMesh;
            public Material combineMaterial;
            public Material material;
            public bool loose;
            public ScatterSeat seat;
            public SeatStyle stance;
        }

        struct Canopy
        {
            public float x;
            public float z;
            public float radius;
        }

        const int nodeIdStride = 1000000;
        const float forestCellSize = 4f;
        const float canopyCellSize = 8f;
        const float trunkGap = 0.35f;
        const float defaultCullDistance = 180f;
        const float referenceViewSpan = 1.678f;
        const float farHandover = 105f;
        const float middleStretch = 1.12f;

        static readonly Vector2[] ring = Ring(8);
        public static readonly List<Vector4> scatterTrace = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-ilhaConfere") >= 0 ? new List<Vector4>() : null;

        readonly Dictionary<long, Vector2> spacing = new Dictionary<long, Vector2>();
        readonly List<CombineBucket> buckets = new List<CombineBucket>();
        readonly Dictionary<GameObject, float> softened = new Dictionary<GameObject, float>();
        readonly List<VariantState> variantStates = new List<VariantState>();
        readonly List<int> candidateCells = new List<int>();
        List<Canopy>[] canopyCells;
        int canopyGridSize;
        float canopyOrigin;
        float maxCanopy;
        float[] forest;
        int forestSize;
        float forestOrigin;
        int forestGeneration = -1;
        bool hasTrader;
        Vector2 traderCenter;
        float traderReach;
        FarForest farForest;
        bool scatterBackdrop;

        public int scatterInstanceCount { get; private set; }
        public int scatterDecorCount { get; private set; }
        public int scatterDecorVertices { get; private set; }
        public long scatterMilliseconds { get; private set; }
        public long scatterMaskMilliseconds { get; private set; }
        public long scatterCombineMilliseconds { get; private set; }
        public int scatterChecksum { get; private set; }

        public float ForestAt(float x, float z)
        {
            if (forest == null) return 0f;
            float gx = (x - forestOrigin) / forestCellSize;
            float gz = (z - forestOrigin) / forestCellSize;
            if (!(gx >= 0f) || !(gz >= 0f) || gx >= forestSize - 1 || gz >= forestSize - 1) return 0f;
            int i = (int)gx;
            int j = (int)gz;
            float fx = gx - i;
            float fz = gz - j;
            int index = j * forestSize + i;
            float bottom = forest[index] + (forest[index + 1] - forest[index]) * fx;
            float top = forest[index + forestSize] + (forest[index + forestSize + 1] - forest[index + forestSize]) * fx;
            return bottom + (top - bottom) * fz;
        }

        IEnumerator<LoadPause> Scatter(int worldSeed, PoiGenerator pois)
        {
            scatterInstanceCount = 0;
            scatterTrace?.Clear();
            scatterDecorCount = 0;
            scatterDecorVertices = 0;
            scatterChecksum = 17;
            ForgetDetail();
            if (map.scatter == null) yield break;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            EnsurePropsRoot();
            yield return LoadPause.Work(() => PrepareForestMask(worldSeed));
            scatterMaskMilliseconds = watch.ElapsedMilliseconds;
            var farHolder = new GameObject("FlorestasDistantes");
            farHolder.transform.SetParent(propsRoot, false);
            farForest = farHolder.AddComponent<FarForest>();
            farForest.enabled = false;
            farForest.Begin(extent, farHandover, biome == Biome.Cavern && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null);
            ResetCanopy();
            BeginCavern();
            hasTrader = false;
            if (pois != null && pois.TryFind(PoiKind.Trader, out PoiInfo trader))
            {
                hasTrader = true;
                traderCenter = new Vector2(trader.position.x, trader.position.z);
                traderReach = pois.safeZoneRadius;
            }
            float placeRadius = Mathf.Min(islandRadius, boundaryRadius);
            if (cavernFlora != null) yield return LoadPause.Run(ComposeCavern(worldSeed, pois));
            float wanted = 0f;
            for (int r = 0; r < map.scatter.Length; r++) wanted += Expected(map.scatter[r]);
            plan.Begin(LoadStep.Plants, wanted);
            float reached = 0f;
            for (int r = 0; r < map.scatter.Length; r++)
            {
                ScatterRule rule = map.scatter[r];
                if (rule == null || rule.count <= 0) continue;
                if (rule.prefab == null && (rule.variants == null || rule.variants.Length == 0)) continue;
                yield return LoadPause.Run(ScatterOne(rule, r, new System.Random(WorldNoise.Combine(worldSeed, 1000 + r)), placeRadius, pois));
                reached += Expected(rule);
                plan.Reach(reached);
            }
            yield return LoadPause.Run(ScatterIslets(worldSeed, pois));
            DressCaves();
            yield return LoadPause.slice;
            if (cavernFlora != null) yield return LoadPause.Run(FinishCavern(worldSeed, pois));
            long combineStart = watch.ElapsedMilliseconds;
            plan.Begin(LoadStep.Cover, farForest.chunkCount * 2f + buckets.Count * chunkCount);
            yield return LoadPause.Run(farForest.Finish(plan));
            yield return LoadPause.Run(BuildCombined());
            scatterCombineMilliseconds = watch.ElapsedMilliseconds - combineStart;
            scatterMilliseconds = watch.ElapsedMilliseconds;
            canopyCells = null;
        }

        float Expected(ScatterRule rule) => rule == null || scatterBackdrop && rule.combine ? 0f : Mathf.Max(0, rule.count);

        public void PrepareForestMask(int worldSeed)
        {
            if (forest != null && forestGeneration == generation) return;
            BuildForestMask(worldSeed);
            forestGeneration = generation;
        }

        void BuildForestMask(int worldSeed)
        {
            var noise = new WorldNoise(WorldNoise.Combine(worldSeed, 9091));
            forestOrigin = origin;
            forestSize = Mathf.CeilToInt(extent / forestCellSize) + 2;
            forest = new float[forestSize * forestSize];
            float scale = 1f / 150f;
            float bias = 0.02f;
            float contrast = 1.45f;
            float treeLine = maxHeight * 0.8f;
            switch (biome)
            {
                case Biome.Tundra:
                    scale = 1f / 125f;
                    bias = 0.05f;
                    contrast = 1.5f;
                    treeLine = maxHeight * 0.7f;
                    break;
                case Biome.Desert:
                    scale = 1f / 120f;
                    bias = -0.1f;
                    contrast = 1.7f;
                    treeLine = maxHeight * 0.62f;
                    break;
                case Biome.Cavern:
                    scale = 1f / 110f;
                    bias = -0.2f;
                    contrast = 1.5f;
                    treeLine = maxHeight;
                    break;
            }
            float treeBand = Mathf.Max(2f, maxHeight * 0.08f);
            float limit = (islandRadius + 8f) * (islandRadius + 8f);
            for (int j = 0; j < forestSize; j++)
            {
                float z = forestOrigin + j * forestCellSize;
                for (int i = 0; i < forestSize; i++)
                {
                    float x = forestOrigin + i * forestCellSize;
                    if (x * x + z * z > limit) continue;
                    float height = GetHeight(x, z) - seaLevel;
                    if (height < beachHeight) continue;
                    float wx = x + 42f * noise.Fbm(x * 0.0042f + 11.3f, z * 0.0042f + 7.1f, 2, 0.5f, 2f);
                    float wz = z + 42f * noise.Fbm(x * 0.0042f + 31.7f, z * 0.0042f + 19.9f, 2, 0.5f, 2f);
                    float value = 0.5f + bias + noise.Fbm(wx * scale, wz * scale, 4, 0.55f, 2f) * contrast + noise.Sample(x * 0.05f + 5.3f, z * 0.05f + 9.1f) * 0.1f;
                    float slope = Mathf.Acos(Mathf.Clamp(GetNormal(x, z).y, -1f, 1f)) * Mathf.Rad2Deg;
                    value -= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(22f, 38f, slope)) * 0.55f;
                    value *= 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(treeLine - treeBand, treeLine + treeBand, height));
                    value *= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(beachHeight + 0.4f, beachHeight + 3.5f, height));
                    if (biome == Biome.Cavern) value = (value + 0.52f * terrainShape.FungusAt(x, z)) * (1f - terrainShape.NadirAt(x, z)) - 0.3f * terrainShape.GeodeAt(x, z);
                    if (biome == Biome.Island && terrainShape.pondCount > 0)
                    {
                        float edge = terrainShape.PondEdgeDistance(x, z);
                        if (edge > 0f && edge < 26f) value += 0.2f * (1f - edge / 26f);
                    }
                    forest[j * forestSize + i] = Mathf.Clamp01(value);
                }
            }
        }

        IEnumerator<LoadPause> ScatterOne(ScatterRule rule, int ruleIndex, System.Random random, float placeRadius, PoiGenerator pois)
        {
            if (scatterBackdrop && rule.combine) yield break;
            spacing.Clear();
            PrepareVariants(rule);
            float spacingCell = rule.minSpacing > 0.05f ? rule.minSpacing * 0.7071f : 0f;
            float minimumUp = Mathf.Cos(Mathf.Clamp(rule.maxSlope, 0f, 89f) * Mathf.Deg2Rad);
            float maximumUp = rule.minSlope > 0f ? Mathf.Cos(Mathf.Clamp(rule.minSlope, 0f, 89f) * Mathf.Deg2Rad) : 2f;
            float clusterOffsetX = ruleIndex * 13.7f + 3.1f;
            float clusterOffsetZ = ruleIndex * 7.3f + 5.9f;
            bool masked = rule.forestMin > 0f || rule.forestMax < 1f;
            bool sampled = scatterIslet == null && rule.forestMin > 0f && CollectCells(rule.forestMin - rule.forestFade, rule.forestMax + rule.forestFade);
            List<Vector2> region = cavernFlora != null ? RegionOf(rule.zone) : null;
            if (region != null && region.Count == 0) yield break;
            if (sampled && candidateCells.Count == 0) yield break;
            int placed = 0;
            int maxAttempts = Mathf.Min(nodeIdStride - 1, rule.count * Mathf.Max(1, rule.attempts) + 100);
            int counted = 0;
            int quota = scatterIslet != null ? isletQuota : rule.count;
            if (scatterIslet != null) maxAttempts = Mathf.Min(seaNodeStride - 1, quota * 30 + 30);
            for (int attempt = 0; attempt < maxAttempts && placed < quota; attempt++)
            {
                if ((attempt & 31) == 31)
                {
                    plan.Advance(placed - counted);
                    counted = placed;
                    yield return LoadPause.slice;
                }
                float x;
                float z;
                if (rule.companion.y > 0f)
                {
                    if (anchors.Count == 0) yield break;
                    Companion(rule, random, out x, out z);
                }
                else if (region != null)
                {
                    Vector2 corner = region[random.Next(region.Count)];
                    x = corner.x + (float)random.NextDouble() * regionCell;
                    z = corner.y + (float)random.NextDouble() * regionCell;
                }
                else if (sampled)
                {
                    int cell = candidateCells[random.Next(candidateCells.Count)];
                    x = forestOrigin + (cell % forestSize + (float)random.NextDouble()) * forestCellSize;
                    z = forestOrigin + (cell / forestSize + (float)random.NextDouble()) * forestCellSize;
                }
                else
                {
                    x = ((float)random.NextDouble() * 2f - 1f) * placeRadius;
                    z = ((float)random.NextDouble() * 2f - 1f) * placeRadius;
                }
                float scaleRoll = (float)random.NextDouble();
                float yaw = (float)random.NextDouble() * 360f;
                float pick = (float)random.NextDouble();
                float keep = (float)random.NextDouble();
                float stretch = (float)random.NextDouble();
                float lean = (float)random.NextDouble();
                if (x * x + z * z > placeRadius * placeRadius) continue;
                if (scatterIslet != null)
                {
                    x += scatterIslet.center.x;
                    z += scatterIslet.center.y;
                }
                float ground = GetHeight(x, z);
                float height = ground - seaLevel;
                if (height < rule.minHeight || height > rule.maxHeight) continue;
                if (!ZoneAllows(rule.zone, x, z, height)) continue;
                float forestValue = scatterIslet != null ? 0.35f + 0.6f * paintNoise.Sample01(x * 0.035f + 3f, z * 0.035f + 8f) : ForestAt(x, z);
                float chance = rule.density;
                if (masked) chance *= Window(forestValue, rule.forestMin, rule.forestMax, rule.forestFade) * Mathf.Lerp(rule.edgeDensity, 1f, Mathf.InverseLerp(rule.forestMin, rule.forestMax, forestValue));
                if (cavernFlora != null) chance *= CavernShare(rule.zone, x, z, height);
                if (keep >= chance) continue;
                if (biome == Biome.Cavern && terrainShape.NearStream(x, z, 4.2f)) continue;
                Vector3 normal = GetNormal(x, z);
                if (normal.y < minimumUp || normal.y > maximumUp) continue;
                float slope = Mathf.Acos(Mathf.Clamp(normal.y, -1f, 1f)) * Mathf.Rad2Deg;
                if (rule.zone == ScatterZone.Afloat)
                {
                    if (Moor(rule, PickVariant(forestValue, pick), x, z, yaw, scaleRoll, pois)) placed++;
                    continue;
                }
                if (rule.zone != ScatterZone.Pondside && terrainShape.pondCount > 0 && terrainShape.InPond(x, z, 1f)) continue;
                if (rule.clusterScale > 0f && paintNoise.Sample01(x * rule.clusterScale + clusterOffsetX, z * rule.clusterScale + clusterOffsetZ) < rule.clusterThreshold) continue;
                VariantState state = PickVariant(forestValue, pick);
                if (state == null) continue;
                ScatterVariant variant = state.variant;
                float scale = variant.maxScale > 0f ? Mathf.Lerp(variant.minScale, variant.maxScale, scaleRoll) : Mathf.Lerp(rule.minScale, rule.maxScale, scaleRoll);
                float footprint = Mathf.Max(0f, variant.trunkRadius * scale) * (rule.alignToNormal ? 1f + 0.75f * Mathf.Sin(slope * Mathf.Deg2Rad) : 1f);
                float canopy = Mathf.Max(0f, variant.crownRadius * scale);
                bool blocking = footprint > 0f;
                Vector2 axis = Vector2.zero;
                float reachAlong = 0f;
                if (variant.length > footprint * 2f)
                {
                    float radians = yaw * Mathf.Deg2Rad;
                    axis = new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians));
                    reachAlong = Mathf.Max(0f, variant.length * scale * 0.5f - footprint);
                }
                if (IsCaveFootprint(x, z) || PaintAt(x, z) != GroundStyle.None) continue;
                if (Trodden(x, z, blocking ? footprint + reachAlong * 0.6f : 0.22f)) continue;
                if (roadNetwork != null && NearRoad(x, z, blocking || state.isNode ? 1.6f + footprint + canopy * 0.3f : 0.7f)) continue;
                if ((blocking || state.isNode) && InClearing(new Vector2(x, z), 16f + footprint)) continue;
                if (hasTrader && (blocking || state.isNode) && (new Vector2(x, z) - traderCenter).sqrMagnitude < Sq(traderReach + footprint + 1.5f)) continue;
                if (pois != null && pois.IsInsidePoi(new Vector3(x, ground, z), rule.poiClearance + canopy * rule.crownClearance + reachAlong)) continue;
                if (blocking)
                {
                    if (!FootprintClear(x, z, footprint, axis, reachAlong)) continue;
                    if (canopy > 0f && rule.crownSpacing > 0f && !CanopyFree(x, z, canopy, rule.crownSpacing)) continue;
                }
                else
                {
                    QueryObstacles(new Vector3(x, ground, z), rule.clearance, queryBuffer);
                    if (queryBuffer.Count > 0) continue;
                }
                if (spacingCell > 0f && !IsSpaced(x, z, rule.minSpacing, spacingCell)) continue;
                float stretchY = 1f + (stretch - 0.5f) * 2f * rule.heightJitter;
                Vector3 prefabScale = variant.prefab.transform.localScale;
                var scale3 = new Vector3(prefabScale.x * scale, prefabScale.y * scale * stretchY, prefabScale.z * scale);
                Seating seating;
                if (state.seat != null)
                {
                    seating = Settle(state.seat, x, z, rule.randomYaw ? yaw : 0f, scale3, state.stance);
                    if (!seating.fits) continue;
                }
                else
                {
                    Quaternion rotation = rule.alignToNormal ? Quaternion.FromToRotation(Vector3.up, normal) : Quaternion.identity;
                    if (rule.randomYaw) rotation *= Quaternion.Euler(0f, yaw, 0f);
                    if (rule.tilt > 0f) rotation = Quaternion.AngleAxis((lean - 0.5f) * 2f * rule.tilt, Quaternion.Euler(0f, yaw * 1.7f, 0f) * Vector3.right) * rotation;
                    float baseY;
                    if (rule.alignToNormal) baseY = ground - rule.sink * scale;
                    else if (blocking) baseY = LowestGround(x, z, footprint * 0.95f, axis, reachAlong) - rule.sink;
                    else baseY = ground - (Mathf.Min(0.8f, Mathf.Tan(Mathf.Min(slope, 60f) * Mathf.Deg2Rad) * Mathf.Max(0.25f, rule.obstacleRadius * scale)) + rule.sink);
                    seating = new Seating { position = new Vector3(x, baseY, z), rotation = rotation, scale = scale3 };
                }
                if (groundLift != null)
                {
                    float lift = LiftUnder(x, z, blocking ? footprint : 0f);
                    ground += lift;
                    seating.position.y += lift;
                }
                bool hushed = Hushed(x, z);
                if (hushed)
                {
                    if (blocking) MuteFootprint(x, ground, z, footprint, axis, reachAlong);
                }
                else if (cavernFlora != null && state.combineMesh != null) Plant(state, rule, seating.matrix);
                else if (state.combineMesh != null) AddCombined(state, rule, seating.matrix);
                else if (scatterBackdrop)
                {
                    if (variant.farMesh != null) farForest.Add(variant.farMesh, state.material, seating.matrix, null);
                }
                else
                {
                    ResourceNode node = PlaceInstance(variant.prefab, seating.position, seating.rotation, scale3, (ruleIndex + 1) * nodeIdStride + (scatterIslet != null ? seaNodeStart + scatterIsletIndex * seaNodeStride : 0) + attempt);
                    if (lume != null) lume.Add(variant.prefab.GetComponent<LumeBody>(), seating.matrix, node);
                    if (variant.farMesh != null) farForest.Add(variant.farMesh, state.material, seating.matrix, node, SeatOf(variant.prefab, propsRoot.GetChild(propsRoot.childCount - 1)));
                    else KeepCover(propsRoot.GetChild(propsRoot.childCount - 1));
                }
                scatterTrace?.Add(new Vector4(x, ground, z, footprint));
                if (spacingCell > 0f) spacing[SpacingKey(Mathf.FloorToInt(x / spacingCell), Mathf.FloorToInt(z / spacingCell))] = new Vector2(x, z);
                if (blocking) AddFootprint(x, ground, z, footprint, axis, reachAlong);
                if (canopy > 0f && rule.crownSpacing > 0f) AddCanopy(x, z, canopy);
                if (rule.anchor) anchors.Add(new Vector3(x, z, Mathf.Max(footprint, canopy * 0.35f)));
                placed++;
            }
            queryBuffer.Clear();
        }

        bool CollectCells(float min, float max)
        {
            candidateCells.Clear();
            if (forest == null) return false;
            for (int j = 0; j < forestSize - 1; j++)
            {
                for (int i = 0; i < forestSize - 1; i++)
                {
                    int index = j * forestSize + i;
                    float a = forest[index];
                    float b = forest[index + 1];
                    float c = forest[index + forestSize];
                    float d = forest[index + forestSize + 1];
                    float high = Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d));
                    float low = Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d));
                    if (high >= min && low <= max && high > 0f) candidateCells.Add(index);
                }
            }
            return true;
        }

        void PrepareVariants(ScatterRule rule)
        {
            variantStates.Clear();
            if (rule.variants != null && rule.variants.Length > 0)
            {
                for (int i = 0; i < rule.variants.Length; i++)
                {
                    ScatterVariant variant = rule.variants[i];
                    if (variant == null || variant.prefab == null || variant.weight <= 0f) continue;
                    variantStates.Add(StateOf(variant, rule));
                }
                return;
            }
            if (rule.prefab == null) return;
            var single = new ScatterVariant { prefab = rule.prefab, weight = 1f, minScale = rule.minScale, maxScale = rule.maxScale, trunkRadius = rule.obstacleRadius, forestMin = 0f, forestMax = 1f };
            variantStates.Add(StateOf(single, rule));
        }

        VariantState StateOf(ScatterVariant variant, ScatterRule rule)
        {
            var state = new VariantState { variant = variant, isNode = variant.prefab.GetComponent<ResourceNode>() != null };
            Soften(variant.prefab, variant.farMesh != null);
            var renderer = variant.prefab.GetComponent<MeshRenderer>();
            if (renderer != null) state.material = cavernFlora != null ? cavernFlora.flora : variant.farMesh != null ? terrainMaterial : renderer.sharedMaterial;
            ScatterSeat seat = ScatterSeat.Of(variant.prefab);
            if (seat != null && seat.kind != SeatKind.Rooted)
            {
                state.seat = seat;
                state.stance = StanceOf(rule, seat.kind);
            }
            if (!rule.combine || state.isNode) return state;
            var filter = variant.prefab.GetComponent<MeshFilter>();
            if (filter == null || renderer == null || filter.sharedMesh == null || renderer.sharedMaterial == null) return state;
            state.combineMesh = cavernFlora != null ? filter.sharedMesh : SwayMesh(filter.sharedMesh, rule.sway, IsLoose(filter.sharedMesh) ? rule.cullDistance > 0f ? rule.cullDistance : defaultCullDistance : 0f);
            state.combineMaterial = renderer.sharedMaterial;
            state.loose = IsLoose(filter.sharedMesh);
            return state;
        }

        VariantState PickVariant(float forestValue, float roll)
        {
            float total = 0f;
            for (int i = 0; i < variantStates.Count; i++)
            {
                ScatterVariant variant = variantStates[i].variant;
                if (forestValue >= variant.forestMin && forestValue <= variant.forestMax) total += variant.weight;
            }
            if (total <= 0f) return null;
            float target = roll * total;
            VariantState last = null;
            for (int i = 0; i < variantStates.Count; i++)
            {
                ScatterVariant variant = variantStates[i].variant;
                if (forestValue < variant.forestMin || forestValue > variant.forestMax) continue;
                last = variantStates[i];
                target -= variant.weight;
                if (target <= 0f) return last;
            }
            return last;
        }

        static float Window(float value, float min, float max, float fade)
        {
            if (fade <= 0f) return value >= min && value <= max ? 1f : 0f;
            float rise = Mathf.Clamp01((value - (min - fade)) / (2f * fade));
            float fall = Mathf.Clamp01((max + fade - value) / (2f * fade));
            return rise * fall;
        }

        static float Sq(float value) => value * value;

        static Vector2[] Ring(int count)
        {
            var points = new Vector2[count];
            for (int i = 0; i < count; i++) points[i] = new Vector2(Mathf.Cos(i * Mathf.PI * 2f / count), Mathf.Sin(i * Mathf.PI * 2f / count));
            return points;
        }

        static int Segments(float footprint, float reachAlong) => reachAlong > 0f ? Mathf.CeilToInt(2f * reachAlong / Mathf.Max(0.2f, footprint)) + 1 : 1;

        static float SegmentOffset(int index, int segments, float reachAlong) => segments == 1 ? 0f : Mathf.Lerp(-reachAlong, reachAlong, index / (segments - 1f));

        bool FootprintClear(float x, float z, float footprint, Vector2 axis, float reachAlong)
        {
            int segments = Segments(footprint, reachAlong);
            for (int s = 0; s < segments; s++)
            {
                float offset = SegmentOffset(s, segments, reachAlong);
                float cx = x + axis.x * offset;
                float cz = z + axis.y * offset;
                QueryObstacles(new Vector3(cx, 0f, cz), footprint + trunkGap, queryBuffer);
                if (queryBuffer.Count > 0) return false;
                float edge = footprint + 0.6f;
                for (int k = 0; k < ring.Length; k++)
                {
                    float px = cx + ring[k].x * edge;
                    float pz = cz + ring[k].y * edge;
                    if (PaintAt(px, pz) != GroundStyle.None || IsCaveFootprint(px, pz)) return false;
                    if (terrainShape.pondCount > 0 && terrainShape.InPond(px, pz, 0.5f)) return false;
                }
            }
            return true;
        }

        float LowestGround(float x, float z, float radius, Vector2 axis, float reachAlong)
        {
            float lowest = GetHeight(x, z);
            int segments = Segments(radius, reachAlong);
            for (int s = 0; s < segments; s++)
            {
                float offset = SegmentOffset(s, segments, reachAlong);
                float cx = x + axis.x * offset;
                float cz = z + axis.y * offset;
                lowest = Mathf.Min(lowest, GetHeight(cx, cz));
                for (int k = 0; k < ring.Length; k++) lowest = Mathf.Min(lowest, GetHeight(cx + ring[k].x * radius, cz + ring[k].y * radius));
            }
            return lowest;
        }

        void AddFootprint(float x, float y, float z, float footprint, Vector2 axis, float reachAlong)
        {
            int segments = Segments(footprint, reachAlong);
            for (int s = 0; s < segments; s++)
            {
                float offset = SegmentOffset(s, segments, reachAlong);
                AddObstacle(new Vector3(x + axis.x * offset, y, z + axis.y * offset), footprint);
            }
        }

        void ResetCanopy()
        {
            float reach = Mathf.Max(islandRadius, boundaryRadius) + canopyCellSize;
            canopyOrigin = -reach;
            canopyGridSize = Mathf.Max(1, Mathf.CeilToInt(reach * 2f / canopyCellSize));
            canopyCells = new List<Canopy>[canopyGridSize * canopyGridSize];
            maxCanopy = 0f;
        }

        int CanopyCell(float value) => Mathf.Clamp(Mathf.FloorToInt((value - canopyOrigin) / canopyCellSize), 0, canopyGridSize - 1);

        bool CanopyFree(float x, float z, float canopy, float factor)
        {
            float reach = (canopy + maxCanopy) * factor;
            int minX = CanopyCell(x - reach);
            int maxX = CanopyCell(x + reach);
            int minZ = CanopyCell(z - reach);
            int maxZ = CanopyCell(z + reach);
            for (int cz = minZ; cz <= maxZ; cz++)
            {
                for (int cx = minX; cx <= maxX; cx++)
                {
                    List<Canopy> cell = canopyCells[cz * canopyGridSize + cx];
                    if (cell == null) continue;
                    for (int k = 0; k < cell.Count; k++)
                    {
                        Canopy other = cell[k];
                        float limit = (canopy + other.radius) * factor;
                        float dx = other.x - x;
                        float dz = other.z - z;
                        if (dx * dx + dz * dz < limit * limit) return false;
                    }
                }
            }
            return true;
        }

        void AddCanopy(float x, float z, float radius)
        {
            int index = CanopyCell(z) * canopyGridSize + CanopyCell(x);
            if (canopyCells[index] == null) canopyCells[index] = new List<Canopy>(8);
            canopyCells[index].Add(new Canopy { x = x, z = z, radius = radius });
            if (radius > maxCanopy) maxCanopy = radius;
        }

        bool ZoneAllows(ScatterZone zone, float x, float z, float height)
        {
            switch (zone)
            {
                case ScatterZone.Beach: return height < beachHeight + 0.8f;
                case ScatterZone.Inland: return height >= beachHeight + 0.6f;
                case ScatterZone.Highland: return height >= maxHeight * 0.42f;
                case ScatterZone.Lowland: return height < maxHeight * 0.4f;
                case ScatterZone.Pondside:
                    if (terrainShape.pondCount == 0) return false;
                    float edge = terrainShape.PondEdgeDistance(x, z);
                    return edge > 1.2f && edge < 10f;
                case ScatterZone.Lakeshore:
                    if (terrainShape.pondCount == 0) return false;
                    float shore = terrainShape.PondEdgeDistance(x, z);
                    return shore > 1.5f && shore < 30f && height >= beachHeight * 0.5f;
                case ScatterZone.Mountain: return height >= maxHeight * 0.55f;
                case ScatterZone.Coast: return height >= 0.3f && height < beachHeight + 3.6f;
                default: return true;
            }
        }

        void PlaceInstance(ScatterRule rule, Vector3 position, Quaternion rotation, float scale, int nodeId)
        {
            PlaceInstance(rule.prefab, position, rotation, rule.prefab.transform.localScale * scale, nodeId);
        }

        float Soften(GameObject prefab, bool handed = false)
        {
            if (softened.TryGetValue(prefab, out float last) && (!handed || last > 0f)) return last;
            last = 0f;
            if (!VistaFade.former && prefab.TryGetComponent(out LODGroup group))
            {
                VistaFade.Soften(group);
                LOD[] steps = group.GetLODs();
                if (handed && steps.Length > 0)
                {
                    LOD end = steps[steps.Length - 1];
                    if (steps.Length > 1) end.screenRelativeTransitionHeight = Mathf.Max(end.screenRelativeTransitionHeight, steps[0].screenRelativeTransitionHeight / middleStretch);
                    steps[steps.Length - 1] = end;
                    group.SetLODs(steps);
                    last = end.screenRelativeTransitionHeight;
                }
            }
            softened[prefab] = last;
            return last;
        }

        static Vector4 SeatOf(Transform instance, float last)
        {
            if (last <= 0f || !instance.TryGetComponent(out LODGroup group)) return default;
            Vector3 scale = instance.lossyScale;
            Vector3 middle = instance.TransformPoint(group.localReferencePoint);
            return new Vector4(middle.x, middle.y, middle.z, group.size * Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z))) / last);
        }

        Vector4 SeatOf(GameObject prefab, Transform instance) => SeatOf(instance, Soften(prefab, true));

        ResourceNode PlaceInstance(GameObject prefab, Vector3 position, Quaternion rotation, Vector3 scale, int nodeId)
        {
            Soften(prefab);
            GameObject instance = Instantiate(prefab, position, rotation, propsRoot);
            instance.name = prefab.name;
            instance.transform.localScale = scale;
            scatterInstanceCount++;
            scatterChecksum = WorldNoise.Combine(scatterChecksum, WorldNoise.Combine(nodeId, Mathf.RoundToInt(position.x * 10f) * 73856093 ^ Mathf.RoundToInt(position.z * 10f)));
            var node = instance.GetComponent<ResourceNode>();
            if (node == null) return null;
            node.nodeId = nodeId;
            node.Initialize();
            nodes[nodeId] = node;
            nodeList.Add(node);
            return node;
        }

        void AddCombined(VariantState state, ScatterRule rule, Matrix4x4 matrix)
        {
            float cull = rule.cullDistance > 0f ? rule.cullDistance : defaultCullDistance;
            CombineBucket bucket = null;
            for (int i = 0; i < buckets.Count; i++)
            {
                if (buckets[i].material == state.combineMaterial && buckets[i].shadows == rule.castShadows && Mathf.Approximately(buckets[i].cullDistance, cull))
                {
                    bucket = buckets[i];
                    break;
                }
            }
            if (bucket == null)
            {
                bucket = new CombineBucket { material = state.combineMaterial, shadows = rule.castShadows, cullDistance = cull, chunks = new List<CombineInstance>[chunkCount * chunkCount], loose = new List<CombineInstance>[chunkCount * chunkCount] };
                buckets.Add(bucket);
            }
            Vector3 position = matrix.GetColumn(3);
            int cx = Mathf.Clamp(Mathf.FloorToInt((position.x - origin) / chunkSize), 0, chunkCount - 1);
            int cz = Mathf.Clamp(Mathf.FloorToInt((position.z - origin) / chunkSize), 0, chunkCount - 1);
            int index = cz * chunkCount + cx;
            List<CombineInstance>[] cellsOfBucket = state.loose ? bucket.loose : bucket.chunks;
            if (cellsOfBucket[index] == null) cellsOfBucket[index] = new List<CombineInstance>(64);
            cellsOfBucket[index].Add(new CombineInstance { mesh = state.combineMesh, transform = matrix });
            scatterDecorCount++;
        }

        IEnumerator<LoadPause> BuildCombined()
        {
            looseShare = GraphicsOptions.grassShare;
            for (int b = 0; b < buckets.Count; b++)
            {
                for (int index = 0; index < buckets[b].chunks.Length; index++)
                {
                    if (buckets[b].chunks[index] != null) BuildCombined(buckets[b], buckets[b].chunks[index], false);
                    if (buckets[b].loose[index] != null) BuildCombined(buckets[b], buckets[b].loose[index], true);
                    if (index % chunkCount == chunkCount - 1) plan.Advance();
                    yield return LoadPause.slice;
                }
            }
            RefreshCover();
        }

        bool IsSpaced(float x, float z, float minSpacing, float cell)
        {
            int cx = Mathf.FloorToInt(x / cell);
            int cz = Mathf.FloorToInt(z / cell);
            float limit = minSpacing * minSpacing;
            for (int dz = -2; dz <= 2; dz++)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    if (!spacing.TryGetValue(SpacingKey(cx + dx, cz + dz), out Vector2 other)) continue;
                    float ox = other.x - x;
                    float oz = other.y - z;
                    if (ox * ox + oz * oz < limit) return false;
                }
            }
            return true;
        }

        static long SpacingKey(int x, int z) => ((long)x << 32) | (uint)z;
    }
}
