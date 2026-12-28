using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(-150)]
    public partial class PoiGenerator : MonoBehaviour
    {
        public GameObject lootCratePrefab;
        public GameObject militaryCratePrefab;
        public GameObject[] cratePrefabs = new GameObject[0];
        public GameObject traderPrefab;
        public Material material;
        public Material glowMaterial;
        public Material glassMaterial;
        public GameObject campfirePrefab;
        public GameObject lampPrefab;
        public GameObject beaconPrefab;
        public GameObject blinkPrefab;
        public GameObject torchPrefab;
        public float safeZoneRadius = 25f;
        public float spawnCampDistance = 45f;
        const float detailCull = 0.09f;
        const float stainedAlpha = 0.5f;
        const float pieceSize = 48f;
        const int pieceAbove = 30000;
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        readonly List<PoiInfo> poiList = new List<PoiInfo>();
        readonly List<PoiSite> sites = new List<PoiSite>();
        readonly List<PoiCrateSpot> crates = new List<PoiCrateSpot>();
        readonly List<VehicleSpot> vehicles = new List<VehicleSpot>();
        readonly List<Vector3> pumps = new List<Vector3>();
        readonly List<PoiMapMark> marks = new List<PoiMapMark>();
        readonly List<PoiLootRoom> loot = new List<PoiLootRoom>();
        readonly List<PoiDoorway> openings = new List<PoiDoorway>();
        readonly List<PoiLootTop> tops = new List<PoiLootTop>();
        readonly List<Vector3> lootDoorList = new List<Vector3>();
        readonly List<Vector3> wallArtList = new List<Vector3>();
        readonly List<PoiCrateSpot> thinned = new List<PoiCrateSpot>();
        readonly List<PoiDoorLeaf> doorLeaves = new List<PoiDoorLeaf>();
        readonly List<PoiDoorLeaf> leafScratch = new List<PoiDoorLeaf>(2);
        readonly List<WorldDoor> doors = new List<WorldDoor>();
        readonly Dictionary<Vector4, Mesh> doorMeshes = new Dictionary<Vector4, Mesh>();
        readonly List<Vector3> spawnCandidates = new List<Vector3>();
        readonly List<GameObject> staticObjects = new List<GameObject>();
        readonly List<Mesh> pieces = new List<Mesh>();
        readonly List<Object> ownedMeshes = new List<Object>();
        readonly List<NetworkObject> spawnedContent = new List<NetworkObject>();
        readonly List<EnemyCamp> camps = new List<EnemyCamp>();
        readonly List<Obstacle> obstacleBuffer = new List<Obstacle>();
        readonly List<PoiRecord> records = new List<PoiRecord>();
        readonly PoiBuild build = new PoiBuild();
        readonly PoiPlanner planner = new PoiPlanner();
        MapDefinition map;
        TerrainGenerator terrain;
        bool contentSpawned;
        bool hasTraderSpot;
        Vector3 traderSpot;
        float traderYaw;

        public IReadOnlyList<PoiInfo> pois => poiList;
        public IReadOnlyList<PoiSite> siteList => sites;
        public IReadOnlyList<PoiCrateSpot> crateSpots => crates;
        public IReadOnlyList<VehicleSpot> vehicleSpots => vehicles;
        public IReadOnlyList<Vector3> fuelPumps => pumps;
        public IReadOnlyList<PoiMapMark> mapMarks => marks;
        public IReadOnlyList<PoiLootRoom> lootRooms => loot;
        public IReadOnlyList<PoiDoorway> doorways => openings;
        public IReadOnlyList<PoiLootTop> lootTops => tops;
        public IReadOnlyList<Vector3> lootDoors => lootDoorList;
        public IReadOnlyList<Vector3> wallArt => wallArtList;
        public IReadOnlyList<PoiCrateSpot> removedCrates => thinned;
        public IReadOnlyList<PoiDoorLeaf> leaves => doorLeaves;
        public IReadOnlyList<Vector3> spawnPoints => spawnCandidates;
        public MapDefinition plannedMap => map;
        public IReadOnlyList<PoiRecord> buildRecords => records;
        public RoadNetwork roadNetwork => planner.network;

        public Vector2 traderCenter => hasTraderSpot ? new Vector2(traderSpot.x, traderSpot.z) : Vector2.zero;

        public Vector3 bossArena
        {
            get
            {
                if (TryFind(PoiKind.BossArena, out PoiInfo arena)) return arena.position;
                float ground = terrain != null ? terrain.GetHeight(0f, 0f) : 0f;
                return new Vector3(0f, ground, 0f);
            }
        }

        void Awake()
        {
            Game.pois = this;
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = Vector3.one;
        }

        void OnEnable()
        {
            GameEvents.sessionEnded += OnSessionEnded;
        }

        void OnDisable()
        {
            GameEvents.sessionEnded -= OnSessionEnded;
        }

        void OnDestroy()
        {
            if (Game.pois == this) Game.pois = null;
            for (int i = 0; i < ownedMeshes.Count; i++) DestroyAsset(ownedMeshes[i]);
            ownedMeshes.Clear();
            ReleasePatrol();
        }

        public IEnumerator<LoadPause> PlanSteps(MapDefinition map, int seed, TerrainGenerator terrain)
        {
            ClearAll();
            this.map = map;
            this.terrain = terrain;
            if (map == null || terrain == null || map.pois == null) yield break;
            var settings = new PoiPlanSettings { biome = map.biome, seed = seed, mapHash = WorldNoise.StableHash(map.id), themeCount = map.campEnemies != null ? map.campEnemies.Length : 0, generation = terrain.worldGeneration };
            yield return LoadPause.Work(() => planner.Plan(map.pois, settings, terrain));
            for (int i = 0; i < planner.warnings.Count; i++) Debug.LogWarning("[Mundo] " + planner.warnings[i] + " em " + map.id + ".");
            for (int i = 0; i < planner.sites.Count; i++)
            {
                sites.Add(planner.sites[i]);
                poiList.Add(planner.sites[i].info);
            }
            for (int i = 0; i < planner.roads.Count; i++) terrain.AddRoad(planner.roads[i]);
            for (int i = 0; i < planner.patches.Count; i++) terrain.AddPatch(planner.patches[i]);
        }

        public void AdoptGuest(PoiSite site, int host)
        {
            if (site == null) return;
            bool swallows = host >= 0 && host < sites.Count;
            site.info.index = swallows ? host : sites.Count;
            if (swallows)
            {
                sites[host] = site;
                poiList[host] = site.info;
                return;
            }
            sites.Add(site);
            poiList.Add(site.info);
        }

        public IEnumerator<LoadPause> BuildSteps(LoadPlan plan)
        {
            if (map == null || terrain == null) yield break;
            float effort = 0f;
            for (int i = 0; i < sites.Count; i++) effort += Effort(sites[i].info.kind);
            plan.Begin(LoadStep.Places, effort);
            deferring = true;
            later.Clear();
            try
            {
                yield return LoadPause.Run(RaiseSites(plan));
            }
            finally
            {
                deferring = false;
                later.Clear();
            }
        }

        static float Effort(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Town: return 10f;
                case PoiKind.DeadZone: return 6f;
                case PoiKind.Village: return 5f;
                case PoiKind.Airfield: return 4f;
                case PoiKind.Military: return 4f;
                case PoiKind.Farm: return 2f;
                default: return 1f;
            }
        }

        IEnumerator<LoadPause> RaiseSites(LoadPlan plan)
        {
            Material skin = material != null ? material : terrain.terrainMaterial;
            float raised = 0f;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                var poiRoot = new GameObject(site.info.name);
                poiRoot.layer = Layers.world;
                poiRoot.transform.SetParent(transform, false);
                staticObjects.Add(poiRoot);
                build.Begin(this, terrain, i, map.biome, site.seed, poiRoot.transform);
                build.site = site;
                PoiRecord record = PoiBuild.recordAll ? new PoiRecord { poiIndex = i, name = site.info.name, kind = site.info.kind } : null;
                build.record = record;
                plan.Promise(raised + Effort(site.info.kind) * 0.9f);
                yield return LoadPause.Try(LayOut(site));
                yield return LoadPause.slice;
                Mesh opaque = FinishMesh(poiRoot.transform, build.kit, skin, "Malha", true);
                yield return LoadPause.slice;
                Mesh lit = FinishMesh(poiRoot.transform, build.glow, glowMaterial != null ? glowMaterial : material, "Brilho", false);
                FinishMesh(poiRoot.transform, build.shadeless, skin, "Suspenso", false);
                yield return LoadPause.slice;
                FinishGlass(poiRoot.transform);
                yield return LoadPause.slice;
                FinishDoors(poiRoot.transform);
                yield return LoadPause.slice;
                build.FinishFine();
                for (int d = 0; d < build.details.Count; d++)
                {
                    FinishDetail(poiRoot.transform, build.details[d], skin);
                    yield return LoadPause.slice;
                }
                FinishPatches(poiRoot.transform);
                if (record != null)
                {
                    record.opaque = opaque;
                    record.glow = lit;
                    records.Add(record);
                }
                raised += Effort(site.info.kind);
                plan.Reach(raised);
                plan.Paint(site.center, site.info.radius, TileState.Built);
                yield return LoadPause.Run(ShowPacked(waitingLimit));
            }
            yield return LoadPause.Run(ShowPacked(0));
            plan.Begin(LoadStep.Ways, 5f);
            yield return LoadPause.Try(BuildRoads(plan));
            PoiLoot.ThinCrates(crates, sites, terrain.seed, thinned);
            yield return LoadPause.Run(ShowPacked(0));
            BuildSpawnCandidates();
            if (terrain.biome == Biome.Cavern)
            {
                RaiseDrafts();
                yield return LoadPause.Run(JoinSkins());
            }
            yield return LoadPause.slice;
        }

        IEnumerator<LoadPause> JoinSkins()
        {
            var holder = new GameObject("Conjuntos") { layer = Layers.world };
            holder.transform.SetParent(transform, false);
            staticObjects.Add(holder);
            yield return LoadPause.Run(AbismoJoin.Finish(holder.transform, ownedMeshes));
        }

        void RaiseDrafts()
        {
            var holder = new GameObject("Correntes de lume");
            holder.transform.SetParent(transform, false);
            staticObjects.Add(holder);
            Physics.SyncTransforms();
            foreach (CavernDraft escape in terrain.cavernEscapes)
            {
                Vector3 floor = PocketFloor(escape);
                CavernUpdraft.Raise(holder.transform, floor, escape.radius, Mathf.Max(4f, escape.top - floor.y));
            }
            foreach (CavernDraft draft in terrain.shape.cavernDrafts)
            {
                if (IsInsidePoi(new Vector3(draft.center.x, 0f, draft.center.y), 1f)) continue;
                if (OpenColumn(draft, out Vector3 foot) && draft.top - foot.y > 6f) CavernUpdraft.Raise(holder.transform, foot, draft.radius, draft.top - foot.y);
            }
        }

        Vector3 PocketFloor(CavernDraft escape)
        {
            Vector3 best = Vector3.zero;
            for (int i = 0; i < 25; i++)
            {
                float turn = i * Mathf.PI / 4f;
                float reach = i == 0 ? 0f : 0.8f * ((i - 1) / 8 + 1);
                float x = escape.center.x + Mathf.Cos(turn) * reach;
                float z = escape.center.y + Mathf.Sin(turn) * reach;
                float ground = Mathf.Max(terrain.GetHeight(x, z), terrain.seaLevel);
                float drop = escape.top + 2f - ground;
                if (drop > 0f && Physics.Raycast(new Vector3(x, escape.top + 2f, z), Vector3.down, out RaycastHit hit, drop, Layers.worldMask, QueryTriggerInteraction.Ignore)) ground = Mathf.Max(ground, hit.point.y);
                var floor = new Vector3(x, ground, z);
                if (i == 0) best = floor;
                if (ground > best.y + 1f || Physics.CheckCapsule(floor + Vector3.up * 0.75f, floor + Vector3.up * 1.6f, 0.45f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                return floor;
            }
            return best;
        }

        bool OpenColumn(CavernDraft draft, out Vector3 foot)
        {
            foot = Vector3.zero;
            float level = Mathf.Max(terrain.GetHeight(draft.center.x, draft.center.y), terrain.seaLevel);
            for (int i = 0; i < 97; i++)
            {
                float turn = i * Mathf.PI / 8f;
                float reach = i == 0 ? 0f : 2.5f * ((i - 1) / 16 + 1);
                float x = draft.center.x + Mathf.Cos(turn) * reach;
                float z = draft.center.y + Mathf.Sin(turn) * reach;
                foot = new Vector3(x, Mathf.Max(terrain.GetHeight(x, z), terrain.seaLevel), z);
                if (Mathf.Abs(foot.y - level) > 5f) continue;
                Vector3 chest = foot + Vector3.up * 1.4f;
                if (Physics.CheckSphere(chest, 0.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (!Physics.SphereCast(chest, 0.5f, Vector3.up, out _, Mathf.Max(1f, draft.top - chest.y), Layers.groundMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        IEnumerator<LoadPause> LayOut(PoiSite site)
        {
            yield return LoadPause.Run(PoiLayouts.Steps(build, site, this));
            PoiLoot.Outdoor(build, site, this);
            if (site.info.kind == PoiKind.Farm) PoiFarm.Park(build, site);
        }

        IEnumerator<LoadPause> ShowPacked(int allowed)
        {
            while (later.Count > 0)
            {
                Deferred next = later.Peek();
                if (next.packing != null && !next.packing.isDone)
                {
                    if (later.Count <= allowed) yield break;
                    yield return LoadPause.Wait(next.packing.task);
                }
                later.Dequeue();
                if (next.packing == null) Tint(next.parent);
                else if (next.inside)
                {
                    pieces.Clear();
                    next.packing.Finish(pieces);
                    ShowDetail(next.parent, next.center, next.size, next.material);
                }
                else
                {
                    int count = next.packing.count;
                    for (int i = 0; i < count; i++)
                    {
                        Show(next.parent, next.packing.Take(i), next.material, next.name, next.shadows);
                        yield return LoadPause.slice;
                    }
                }
                yield return LoadPause.slice;
            }
        }

        public PoiRecord BuildExtra(string name, Vector3 position, int seed, System.Action<PoiBuild> layout)
        {
            if (terrain == null || layout == null) return null;
            var extraRoot = new GameObject(name);
            extraRoot.layer = Layers.world;
            extraRoot.transform.SetParent(transform, false);
            staticObjects.Add(extraRoot);
            build.Begin(this, terrain, -1, terrain.biome, seed, extraRoot.transform);
            var record = new PoiRecord { poiIndex = -1, name = name, kind = PoiKind.Landmark };
            build.record = PoiBuild.recordAll ? record : null;
            build.Frame(position, 0f);
            try
            {
                layout(build);
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
            }
            record.opaque = FinishMesh(extraRoot.transform, build.kit, material != null ? material : terrain.terrainMaterial, "Malha", true);
            record.glow = FinishMesh(extraRoot.transform, build.glow, glowMaterial != null ? glowMaterial : material, "Brilho", false);
            FinishMesh(extraRoot.transform, build.shadeless, material != null ? material : terrain.terrainMaterial, "Suspenso", false);
            FinishGlass(extraRoot.transform);
            FinishDoors(extraRoot.transform);
            if (PoiBuild.recordAll) records.Add(record);
            Physics.SyncTransforms();
            return record;
        }

        public void SpawnServerContent()
        {
            if (!Game.isServer || map == null || terrain == null) return;
            if (contentSpawned) DespawnServerContent();
            contentSpawned = true;
            Physics.SyncTransforms();
            for (int i = 0; i < crates.Count; i++) SpawnCrate(crates[i]);
            if (hasTraderSpot) SpawnTrader();
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                CreateGarrison(site);
                if (site.info.kind == PoiKind.Military) CreateCamp(site.info.position, 22f, map.militaryEnemies, 8);
                else if (site.info.kind == PoiKind.Camp && CavernWilds.TryNest(site.layout, out string[] brood)) CreateCamp(site.info.position, 11f, brood, brood.Length);
                else if (site.info.kind == PoiKind.Camp) CreateCamp(site.info.position, 13f, CampEnemies(site), site.theme == 2 ? 5 : 6);
                else if (site.info.kind == PoiKind.Town) CreatePatrol(site, i);
                else if (site.info.kind == PoiKind.DeadZone) CreateHorde(site);
                else if (site.info.kind == PoiKind.Airfield) CreateCamp(PoiAirfield.Guarded(site), 32f, map.militaryEnemies, 9);
            }
            if (terrain.biome != Biome.Cavern) return;
            CastleGarrison wilds = CavernWilds.Create(this, terrain);
            if (wilds != null) camps.Add(wilds);
        }

        public PoiInfo Nearest(Vector3 position)
        {
            var best = new PoiInfo { index = -1, name = string.Empty, position = position };
            float bestDistance = float.MaxValue;
            for (int i = 0; i < poiList.Count; i++)
            {
                float distance = FlatDistanceSquared(poiList[i].position, position);
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = poiList[i];
            }
            return best;
        }

        public bool TryFind(PoiKind kind, out PoiInfo poi)
        {
            for (int i = 0; i < poiList.Count; i++)
            {
                if (poiList[i].kind != kind) continue;
                poi = poiList[i];
                return true;
            }
            poi = new PoiInfo { index = -1, name = string.Empty };
            return false;
        }

        public bool IsSafeZone(Vector3 position)
        {
            if (!TryFind(PoiKind.Trader, out PoiInfo trader)) return false;
            return FlatDistanceSquared(trader.position, position) <= safeZoneRadius * safeZoneRadius;
        }

        public bool IsMilitaryBase(Vector3 position, float margin)
        {
            for (int i = 0; i < poiList.Count; i++)
            {
                if (poiList[i].kind != PoiKind.Military && poiList[i].kind != PoiKind.Airfield) continue;
                float limit = poiList[i].radius + margin;
                if (FlatDistanceSquared(poiList[i].position, position) < limit * limit) return true;
            }
            return false;
        }

        public bool IsInsidePoi(Vector3 position, float margin)
        {
            for (int i = 0; i < poiList.Count; i++)
            {
                float limit = poiList[i].radius + margin;
                if (FlatDistanceSquared(poiList[i].position, position) < limit * limit) return true;
            }
            return false;
        }

        public Vector3 RandomSpawnPoint()
        {
            if (terrain != null && spawnCandidates.Count > 0)
            {
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    Vector3 candidate = spawnCandidates[UnityEngine.Random.Range(0, spawnCandidates.Count)];
                    float x = candidate.x + UnityEngine.Random.Range(-1.5f, 1.5f);
                    float z = candidate.z + UnityEngine.Random.Range(-1.5f, 1.5f);
                    if (!terrain.IsLand(x, z)) continue;
                    terrain.QueryObstacles(new Vector3(x, 0f, z), 0.7f, obstacleBuffer);
                    bool blocked = obstacleBuffer.Count > 0;
                    obstacleBuffer.Clear();
                    if (blocked || Game.building != null && Game.building.IsBuiltNear(new Vector3(x, 0f, z), 3.5f)) continue;
                    return new Vector3(x, terrain.GetHeight(x, z) + 0.1f, z);
                }
                return spawnCandidates[UnityEngine.Random.Range(0, spawnCandidates.Count)] + Vector3.up * 0.1f;
            }
            if (terrain != null && terrain.TrySpawnPoint(Vector3.zero, 0f, terrain.islandRadius * 0.7f, out Vector3 point)) return point + Vector3.up * 0.1f;
            float ground = terrain != null ? terrain.GetHeight(0f, 0f) : 0f;
            return new Vector3(0f, ground + 1f, 0f);
        }

        public void AddCrateSpot(int poiIndex, Vector3 position, float yaw, bool military) => AddCrateSpot(poiIndex, position, yaw, military, null);

        public void AddCrateSpot(int poiIndex, Vector3 position, float yaw, bool military, string table)
        {
            crates.Add(new PoiCrateSpot { poiIndex = poiIndex, position = position, yaw = yaw, military = military, table = table });
        }

        public void AddVehicleSpot(VehicleSpot spot) => vehicles.Add(spot);

        public void AddFuelPump(Transform parent, Vector3 center, Quaternion rotation, Vector3 size)
        {
            pumps.Add(center);
            var holder = new GameObject("BombaDeGasolina") { layer = Layers.world };
            holder.transform.SetParent(parent, false);
            holder.transform.SetPositionAndRotation(center, rotation);
            var zone = holder.AddComponent<BoxCollider>();
            zone.isTrigger = true;
            zone.size = size;
            holder.AddComponent<FuelPump>();
        }

        public void AddMark(PoiMapMark mark) => marks.Add(mark);

        public void AddLootRoom(PoiLootRoom room) => loot.Add(room);

        public void AddLootTop(PoiLootTop top) => tops.Add(top);

        public void SortLootTops(int from, int to)
        {
            for (int i = from; i < tops.Count && to < from; i++, to++)
            {
                PoiLootTop top = tops[i];
                tops.RemoveAt(i);
                tops.Insert(to, top);
            }
        }

        public void AddLootDoor(Vector3 position) => lootDoorList.Add(position);

        public void AddWallArt(Vector3 position) => wallArtList.Add(position);

        public int AddDoorway(PoiDoorway doorway)
        {
            doorway.id = openings.Count;
            openings.Add(doorway);
            return doorway.id;
        }

        public void AddDoorLeaf(PoiDoorLeaf leaf) => doorLeaves.Add(leaf);

        public WorldDoor DoorAt(int doorwayId) => doorwayId >= 0 && doorwayId < doors.Count ? doors[doorwayId] : null;

        public void SetTraderSpot(Vector3 position, float yaw)
        {
            hasTraderSpot = true;
            traderSpot = position;
            traderYaw = yaw;
        }

        void BuildSpawnCandidates()
        {
            spawnCandidates.Clear();
            float sea = terrain.seaLevel;
            float minimumUp = Mathf.Cos(30f * Mathf.Deg2Rad);
            TerrainShape shape = terrain.shape;
            if (terrain.biome == Biome.Cavern)
            {
                CavernSpawns(shape, minimumUp);
                return;
            }
            const int rays = 180;
            for (int k = 0; k < rays; k++)
            {
                float angle = k * Mathf.PI * 2f / rays;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                for (float distance = terrain.boundaryRadius; distance > 12f; distance -= 1.5f)
                {
                    float x = direction.x * distance;
                    float z = direction.y * distance;
                    if (terrain.GetHeight(x, z) <= sea + 0.45f) continue;
                    float inX = x - direction.x * 2.5f;
                    float inZ = z - direction.y * 2.5f;
                    var candidate = new Vector3(inX, terrain.GetHeight(inX, inZ), inZ);
                    if (SpawnValid(candidate, minimumUp, shape)) spawnCandidates.Add(candidate);
                    break;
                }
            }
        }

        void CavernSpawns(TerrainShape shape, float minimumUp)
        {
            var random = new System.Random(WorldNoise.Combine(terrain.seed, 6161));
            for (int attempt = 0; attempt < 2600 && spawnCandidates.Count < 160; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float share = Mathf.Sqrt((float)random.NextDouble());
                Vector2 heart = Vector2.zero;
                float inner = 178f;
                float outer = 236f;
                int zone = attempt % 4;
                if (zone > 0 && shape.TryCavernSite(zone == 1 ? "bosque" : zone == 2 ? "vila" : "geodo", out CavernSite site))
                {
                    heart = zone == 3 ? shape.PlanToWorld(58f, 338f) : site.center;
                    inner = zone == 2 ? site.radius + 14f : 0f;
                    outer = zone == 2 ? site.radius + 60f : zone == 1 ? 120f : 44f;
                }
                float reach = Mathf.Lerp(inner, outer, share);
                float x = heart.x + Mathf.Cos(angle) * reach;
                float z = heart.y + Mathf.Sin(angle) * reach;
                if (x * x + z * z > 560f * 560f || shape.InChasm(x, z, 6f)) continue;
                var candidate = new Vector3(x, terrain.GetHeight(x, z), z);
                if (candidate.y < terrain.seaLevel + 1.2f || !SpawnValid(candidate, minimumUp, shape)) continue;
                spawnCandidates.Add(candidate);
            }
        }

        bool SpawnValid(Vector3 candidate, float minimumUp, TerrainShape shape)
        {
            if (!terrain.IsLand(candidate.x, candidate.z)) return false;
            if (terrain.GetNormal(candidate.x, candidate.z).y < minimumUp) return false;
            if (shape != null && shape.pondCount > 0 && shape.InPond(candidate.x, candidate.z, 1f)) return false;
            if (IsInsidePoi(candidate, 3f)) return false;
            for (int i = 0; i < poiList.Count; i++)
            {
                if (!PoiPlanner.Hostile(poiList[i].kind)) continue;
                float limit = spawnCampDistance + poiList[i].radius * (poiList[i].kind == PoiKind.Castle ? 1f : 0.5f);
                if (FlatDistanceSquared(poiList[i].position, candidate) < limit * limit) return false;
            }
            terrain.QueryObstacles(candidate, 0.8f, obstacleBuffer);
            bool blocked = obstacleBuffer.Count > 0;
            obstacleBuffer.Clear();
            return !blocked;
        }

        public string CrateTableId(PoiCrateSpot spot)
        {
            if (!string.IsNullOrEmpty(spot.table))
            {
                string own = map.id + "_" + spot.table;
                return spot.table.StartsWith(PoiDeadZone.secretTable) && (Game.data == null || Game.data.FindLoot(own) == null) ? map.id + "_" + PoiDeadZone.coreTable : own;
            }
            PoiKind kind = sites[spot.poiIndex].info.kind;
            string general = map.LootTableFor(kind);
            if (spot.military || kind == PoiKind.Military || kind == PoiKind.Airfield || kind == PoiKind.BossArena || PoiLoot.IsCave(spot, sites)) return general;
            string theme = CrateTheme(PoiLootSpots.CrateTag(this, spot, out _), kind);
            if (theme == null || Game.data == null) return general;
            string themed = map.id + "_" + theme;
            return Game.data.FindLoot(themed) != null ? themed : general;
        }

        public static string CrateTheme(LootTag tag, PoiKind kind)
        {
            switch (tag)
            {
                case LootTag.Pharmacy:
                case LootTag.Bathroom: return "crate_pharmacy";
                case LootTag.Market:
                case LootTag.Kitchen:
                case LootTag.Bar: return "crate_market";
                case LootTag.Clothing: return "crate_clothing";
                case LootTag.Police: return "crate_police";
                case LootTag.Armory: return "crate_armory";
                case LootTag.Tools:
                case LootTag.Garage: return kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Outpost ? "crate_tools" : null;
                default: return null;
            }
        }

        public List<CrateSave> CaptureCrates()
        {
            if (!contentSpawned) return null;
            var result = new List<CrateSave>();
            for (int i = 0; i < spawnedContent.Count; i++)
            {
                if (spawnedContent[i] == null || !spawnedContent[i].TryGetComponent(out LootCrate crate)) continue;
                CrateSave save = crate.ServerCaptureCrate();
                if (save != null) result.Add(save);
            }
            return result;
        }

        public void RestoreCrates(List<CrateSave> saved)
        {
            const float reach = 0.25f;
            for (int i = 0; i < spawnedContent.Count; i++)
            {
                if (spawnedContent[i] == null || !spawnedContent[i].TryGetComponent(out LootCrate crate)) continue;
                CrateSave match = saved.Find(save => (save.position - crate.transform.position).sqrMagnitude < reach * reach);
                if (match != null) crate.ServerRestoreCrate(match);
            }
        }

        void SpawnCrate(PoiCrateSpot spot)
        {
            if (spot.poiIndex < 0 || spot.poiIndex >= sites.Count) return;
            if (sites[spot.poiIndex].info.kind == PoiKind.DeadZone || terrain.biome == Biome.Cavern) spot.yaw = PoiDeadZone.FaceOpen(spot.position, spot.yaw);
            CrateStyle style = PoiCrateStyles.Choose(this, spot, sites);
            GameObject prefab = (int)style < cratePrefabs.Length ? cratePrefabs[(int)style] : lootCratePrefab;
            if (prefab == null) return;
            GameObject instance = Instantiate(prefab, spot.position, Quaternion.Euler(0f, spot.yaw, 0f));
            AlignBottom(instance, spot.position.y);
            var crate = instance.GetComponent<LootCrate>();
            if (crate != null)
            {
                crate.lootTableId = CrateTableId(spot);
                crate.title = PoiCrateStyles.TitleOf(spot) ?? crate.title;
            }
            SpawnNetwork(instance);
        }

        void SpawnTrader()
        {
            if (traderPrefab == null) return;
            GameObject instance = Instantiate(traderPrefab, traderSpot, Quaternion.Euler(0f, traderYaw, 0f));
            AlignBottom(instance, traderSpot.y);
            var trader = instance.GetComponent<Trader>();
            if (trader != null) trader.shopId = map.shopId;
            SpawnNetwork(instance);
        }

        void SpawnNetwork(GameObject instance)
        {
            var networkObject = instance.GetComponent<NetworkObject>();
            if (networkObject == null)
            {
                Debug.LogWarning($"[Mundo] Prefab sem NetworkObject: {instance.name}");
                Destroy(instance);
                return;
            }
            networkObject.Spawn(true);
            spawnedContent.Add(networkObject);
        }

        void CreateCamp(Vector3 center, float radius, string[] enemies, int count)
        {
            if (enemies == null || enemies.Length == 0 || count <= 0) return;
            EnemyCamp camp = EnemyCamp.Create(center, radius, enemies, count);
            if (camp != null) camps.Add(camp);
        }

        void CreateGarrison(PoiSite site)
        {
            if (AbismoPlaces.posts.Count == 0) return;
            CastleGarrison garrison = CastleGarrison.CreateFor(site, AbismoPlaces.posts);
            if (garrison != null) camps.Add(garrison);
        }

        void CreatePatrol(PoiSite site, int index)
        {
            PolicePatrol patrol = PolicePatrol.CreateFor(site, index, loot, 8);
            if (patrol != null) camps.Add(patrol);
        }

        void CreateHorde(PoiSite site)
        {
            if (site.layout == TerrainGenerator.annexLayout) return;
            DeadzoneHorde horde = DeadzoneHorde.CreateFor(site);
            if (horde != null) camps.Add(horde);
        }

        string[] CampEnemies(PoiSite site)
        {
            string[] pool = map.campEnemies;
            if (pool == null || pool.Length == 0) return pool;
            string main = pool[site.theme % pool.Length];
            string second = pool[(site.theme + 1) % pool.Length];
            string guest = map.campGuests != null && map.campGuests.Length > 0 ? map.campGuests[site.theme % map.campGuests.Length] : main;
            return site.theme == 2 ? new[] { main, second, guest, second } : new[] { main, guest, main, second };
        }

        void DespawnServerContent()
        {
            for (int i = 0; i < spawnedContent.Count; i++)
            {
                NetworkObject networkObject = spawnedContent[i];
                if (networkObject != null && networkObject.IsSpawned && Game.isServer) networkObject.Despawn(true);
            }
            spawnedContent.Clear();
            for (int i = 0; i < camps.Count; i++) DestroyCamp(camps[i]);
            camps.Clear();
            contentSpawned = false;
        }

        static void DestroyCamp(EnemyCamp camp)
        {
            if (camp == null) return;
            GameObject owner = camp.gameObject;
            bool alone = owner.GetComponents<Component>().Length <= 2 && owner.transform.childCount == 0;
            if (alone) Destroy(owner);
            else Destroy(camp);
        }

        void OnSessionEnded()
        {
            spawnedContent.Clear();
            for (int i = 0; i < camps.Count; i++) DestroyCamp(camps[i]);
            camps.Clear();
            contentSpawned = false;
        }

        struct Deferred
        {
            public Transform parent;
            public MeshKit.Packing packing;
            public Material material;
            public string name;
            public bool shadows;
            public bool inside;
            public Vector3 center;
            public float size;
        }

        const int waitingLimit = 24;

        readonly Queue<Deferred> later = new Queue<Deferred>(64);
        bool deferring;

        public IEnumerator<LoadPause> ClearSteps()
        {
            DespawnServerContent();
            FarShapes.Clear();
            for (int i = staticObjects.Count - 1; i >= 0; i--) yield return LoadPause.Run(TerrainGenerator.Dismantle(staticObjects[i]));
            staticObjects.Clear();
            for (int i = ownedMeshes.Count - 1; i >= 0; i--)
            {
                if (ownedMeshes[i] != null) DestroyImmediate(ownedMeshes[i]);
                if (i % 8 == 0) yield return LoadPause.slice;
            }
            ownedMeshes.Clear();
            ClearAll();
        }

        void ClearAll()
        {
            DespawnServerContent();
            FarShapes.Clear();
            for (int i = 0; i < staticObjects.Count; i++) Discard(staticObjects[i]);
            staticObjects.Clear();
            AbismoPlaces.Clear();
            AirPockets.Clear();
            AbismoReach.Clear();
            AbismoJoin.Clear();
            for (int i = 0; i < ownedMeshes.Count; i++) DestroyAsset(ownedMeshes[i]);
            ownedMeshes.Clear();
            poiList.Clear();
            sites.Clear();
            crates.Clear();
            vehicles.Clear();
            AirStrip.Clear();
            pumps.Clear();
            marks.Clear();
            loot.Clear();
            tops.Clear();
            lootDoorList.Clear();
            wallArtList.Clear();
            thinned.Clear();
            openings.Clear();
            doorLeaves.Clear();
            doors.Clear();
            doorMeshes.Clear();
            spawnCandidates.Clear();
            records.Clear();
            hasTraderSpot = false;
        }

        Mesh FinishMesh(Transform parent, MeshKit kit, Material meshMaterial, string meshName, bool shadows)
        {
            if (kit.vertexCount == 0) return null;
            pieces.Clear();
            if (PoiBuild.recordAll) pieces.Add(kit.ToMesh(meshName));
            else
            {
                var packing = new MeshKit.Packing(kit, meshName, shadows && kit.triangleCount > pieceAbove ? pieceSize : 0f, shadows ? FarShapes.outsideSizes : null);
                if (deferring)
                {
                    later.Enqueue(new Deferred { parent = parent, packing = packing, material = meshMaterial, name = meshName, shadows = shadows });
                    return null;
                }
                packing.Finish(pieces);
            }
            for (int i = 0; i < pieces.Count; i++) Show(parent, pieces[i], meshMaterial, meshName, shadows);
            return pieces.Count > 0 ? pieces[0] : null;
        }

        void Show(Transform parent, Mesh mesh, Material meshMaterial, string meshName, bool shadows)
        {
            mesh.UploadMeshData(!PoiBuild.recordAll);
            ownedMeshes.Add(mesh);
            var meshObject = new GameObject(meshName);
            meshObject.layer = Layers.world;
            meshObject.transform.SetParent(parent, false);
            meshObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            meshObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = meshObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = meshMaterial;
            meshRenderer.shadowCastingMode = shadows ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off;
            meshRenderer.receiveShadows = true;
            FarShapes.Add(meshRenderer, mesh, false);
        }

        void FinishGlass(Transform parent)
        {
            Material pane = glassMaterial != null ? glassMaterial : material;
            FinishMesh(parent, build.panes, pane, "Vidro", false);
            bool tinted = build.stained.vertexCount > 0;
            FinishMesh(parent, build.stained, pane, "Vitral", false);
            if (!tinted) return;
            if (deferring && !PoiBuild.recordAll) later.Enqueue(new Deferred { parent = parent });
            else Tint(parent);
        }

        static void Tint(Transform parent)
        {
            var block = new MaterialPropertyBlock();
            block.SetColor(baseColorId, new Color(1f, 1f, 1f, stainedAlpha));
            parent.GetChild(parent.childCount - 1).GetComponent<MeshRenderer>().SetPropertyBlock(block);
        }

        void FinishDoors(Transform parent)
        {
            for (int id = doors.Count; id < openings.Count; id++)
            {
                leafScratch.Clear();
                for (int i = 0; i < doorLeaves.Count; i++)
                {
                    if (doorLeaves[i].doorway == id) leafScratch.Add(doorLeaves[i]);
                }
                doors.Add(leafScratch.Count > 0 ? PoiDoors.Build(openings[id], leafScratch, parent, material != null ? material : terrain.terrainMaterial, doorMeshes, ownedMeshes) : null);
            }
        }

        void FinishDetail(Transform parent, PoiBuild.Detail detail, Material meshMaterial)
        {
            if (detail.kit.vertexCount == 0) return;
            if (deferring && !PoiBuild.recordAll)
            {
                var packing = new MeshKit.Packing(detail.kit, "Interior", 0f, FarShapes.insideSizes);
                later.Enqueue(new Deferred { parent = parent, packing = packing, material = meshMaterial, inside = true, center = detail.center, size = detail.size });
                return;
            }
            pieces.Clear();
            if (PoiBuild.recordAll) pieces.Add(detail.kit.ToMesh("Interior"));
            else detail.kit.Pack("Interior", 0f, pieces, FarShapes.insideSizes);
            ShowDetail(parent, detail.center, detail.size, meshMaterial);
        }

        void ShowDetail(Transform parent, Vector3 center, float size, Material meshMaterial)
        {
            if (pieces.Count == 0) return;
            Mesh mesh = pieces[0];
            mesh.UploadMeshData(!PoiBuild.recordAll);
            ownedMeshes.Add(mesh);
            var holder = new GameObject("Interior");
            holder.layer = Layers.world;
            holder.transform.SetParent(parent, false);
            holder.transform.SetPositionAndRotation(center, Quaternion.identity);
            var meshObject = new GameObject("Moveis");
            meshObject.layer = Layers.world;
            meshObject.transform.SetParent(holder.transform, false);
            meshObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            meshObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = meshObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = meshMaterial;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = true;
            FarShapes.Add(meshRenderer, mesh, true);
            var group = holder.AddComponent<LODGroup>();
            group.localReferencePoint = Vector3.zero;
            group.size = size;
            group.SetLODs(new[] { new LOD(detailCull, new Renderer[] { meshRenderer }) });
        }

        static void AlignBottom(GameObject instance, float floor)
        {
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
            bool any = false;
            float bottom = float.MaxValue;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] is ParticleSystemRenderer) continue;
                bottom = Mathf.Min(bottom, renderers[i].bounds.min.y);
                any = true;
            }
            if (!any) return;
            float delta = floor - bottom + 0.01f;
            if (Mathf.Abs(delta) < 1.5f) instance.transform.position += Vector3.up * delta;
        }

        static float FlatDistanceSquared(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return dx * dx + dz * dz;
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
    }
}
