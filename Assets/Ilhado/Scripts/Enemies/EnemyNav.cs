using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

namespace Ilhado
{
    public enum NavRoute : byte
    {
        None,
        Busy,
        Partial,
        Complete
    }

    public sealed class EnemyNav
    {
        public const float cellSize = 32f;
        const float slimRadius = 0.42f;
        const float mediumRadius = 0.5f;
        const float slimVoxel = 0.1f;
        const float wideVoxel = 0.13f;
        const int tileVoxels = 256;
        const int convertPerFrame = 300;
        const float wantInterval = 0.4f;
        const float signatureInterval = 0.6f;
        const float forgetSeconds = 90f;
        const float gatherSeconds = 1.2f;
        const float playerReach = 52f;
        const float enemyReach = 20f;
        const float floorDepth = -40f;
        const float ceiling = 140f;
        const int notWalkable = 1;
        const int queriesPerFrame = 5;
        const float queryBudget = 1.5f;
        const int solidMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask | 1 << Layers.pane;

        sealed class Cell
        {
            public Vector2Int index;
            public readonly List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>(256);
            public bool collected;
            public bool stale;
            public float wanted;
            public ulong signature;
            public readonly bool[] ready = new bool[3];
        }

        sealed class Body
        {
            public NavMeshBuildSettings settings;
            public NavMeshQueryFilter filter;
            public NavMeshData data;
            public NavMeshDataInstance instance;
            public AsyncOperation job;
            public bool stale;
            public bool used;
            public float jobStarted;
            public readonly List<Cell> covered = new List<Cell>(64);
        }

        readonly Dictionary<Vector2Int, Cell> cells = new Dictionary<Vector2Int, Cell>(64);
        readonly List<Cell> active = new List<Cell>(64);
        readonly List<Cell> pending = new List<Cell>(32);
        readonly List<NavMeshBuildSource> merged = new List<NavMeshBuildSource>(8192);
        readonly List<NavMeshBuildSource> fixedSources = new List<NavMeshBuildSource>(8);
        readonly Collider[] found = new Collider[6144];
        Cell converting;
        int foundCount;
        int foundIndex;
        double queryTotal;
        int queryCount;
        readonly HashSet<Component> seen = new HashSet<Component>();
        readonly HashSet<Component> doorLeaves = new HashSet<Component>();
        readonly Dictionary<Vector2Int, ulong> signatures = new Dictionary<Vector2Int, ulong>(64);
        readonly Body[] bodies = { new Body(), new Body(), new Body() };
        readonly Stopwatch watch = new Stopwatch();
        NavMeshPath path;
        Bounds bounds;
        TerrainGenerator terrain;
        int worldSeed;
        MapDefinition worldMap;
        bool alive;
        bool mergedStale;
        float wantTimer;
        float signatureTimer;
        float gatherTimer;
        int queryFrame = -1;
        int queries;
        float querySpent;

        public bool opensWards { get; set; }
        public int version { get; private set; }
        public int cellCount => active.Count;
        public int sourceCount => merged.Count;
        public int builds { get; private set; }
        public float worstCollect { get; private set; }
        public float worstStart { get; private set; }
        public float worstBuild { get; private set; }
        public float worstQuery { get; private set; }
        public float worstMerge { get; private set; }
        public int slowSteps { get; private set; }
        public float averageQuery => queryCount > 0 ? (float)(queryTotal / queryCount) : 0f;
        public bool idle => pending.Count == 0 && converting == null && !Working(bodies[0]) && !Working(bodies[1]) && !Working(bodies[2]);

        static bool Working(Body body) => body.used && (body.stale || body.job != null);

        public void ResetStats()
        {
            worstCollect = 0f;
            worstStart = 0f;
            worstBuild = 0f;
            worstQuery = 0f;
            worstMerge = 0f;
            slowSteps = 0;
            queryTotal = 0d;
            queryCount = 0;
        }

        public void Clear()
        {
            for (int i = 0; i < bodies.Length; i++)
            {
                Body body = bodies[i];
                if (body.job != null && !body.job.isDone && body.data != null) NavMeshBuilder.Cancel(body.data);
                body.job = null;
                if (body.instance.valid) body.instance.Remove();
                if (body.data != null) Object.Destroy(body.data);
                body.data = null;
                if (alive) NavMesh.RemoveSettings(body.settings.agentTypeID);
                body.stale = false;
                body.used = false;
                body.covered.Clear();
            }
            cells.Clear();
            active.Clear();
            pending.Clear();
            converting = null;
            foundCount = 0;
            foundIndex = 0;
            for (int i = 0; i < found.Length; i++) found[i] = null;
            merged.Clear();
            fixedSources.Clear();
            doorLeaves.Clear();
            signatures.Clear();
            alive = false;
            terrain = null;
            worldMap = null;
            version++;
        }

        void Prepare()
        {
            terrain = Game.terrain;
            worldSeed = terrain.seed;
            worldMap = terrain.map;
            float side = (Mathf.Max(terrain.islandRadius, terrain.boundaryRadius) + 8f) * 2f;
            bounds = new Bounds(new Vector3(0f, (floorDepth + ceiling) * 0.5f, 0f), new Vector3(side, ceiling - floorDepth, side));
            Setup(bodies[0], 0.29f, 1.7f, 0.42f, slimVoxel);
            Setup(bodies[1], 0.39f, 1.2f, 0.42f, slimVoxel);
            Setup(bodies[2], 0.62f, 1.9f, 0.45f, wideVoxel);
            bodies[0].used = true;
            CollectDoors();
            CollectZones();
            alive = true;
            mergedStale = true;
            wantTimer = 0f;
        }

        public static int SizeFor(float radius) => radius <= slimRadius ? 0 : radius <= mediumRadius ? 1 : 2;

        static void Setup(Body body, float radius, float height, float climb, float voxel)
        {
            body.settings = NavMesh.CreateSettings();
            body.settings.agentRadius = radius;
            body.settings.agentHeight = height;
            body.settings.agentClimb = climb;
            body.settings.agentSlope = 48f;
            body.settings.minRegionArea = 2.6f;
            body.settings.overrideVoxelSize = true;
            body.settings.voxelSize = voxel;
            body.settings.overrideTileSize = true;
            body.settings.tileSize = tileVoxels;
            body.settings.maxJobWorkers = 2;
            body.filter = new NavMeshQueryFilter { agentTypeID = body.settings.agentTypeID, areaMask = NavMesh.AllAreas };
            body.data = new NavMeshData(body.settings.agentTypeID);
            body.instance = NavMesh.AddNavMeshData(body.data);
        }

        void CollectDoors()
        {
            doorLeaves.Clear();
            PoiGenerator pois = Game.pois;
            if (pois == null) return;
            for (int i = 0; i < pois.doorways.Count; i++)
            {
                WorldDoor door = pois.DoorAt(i);
                if (door == null) continue;
                for (int leaf = 0; leaf < door.leafCount; leaf++) doorLeaves.Add(door.Box(leaf));
            }
        }

        void CollectZones()
        {
            fixedSources.Clear();
            IReadOnlyList<Deadzone.Shelter> shelters = Deadzone.shelters;
            for (int i = 0; i < shelters.Count && !opensWards; i++)
            {
                if (shelters[i].set == null) continue;
                foreach (DeadzoneSet.Spot room in shelters[i].set.cleans) fixedSources.Add(Ward(shelters[i], room));
                foreach (DeadzoneSet.Spot room in shelters[i].set.secrets) fixedSources.Add(Ward(shelters[i], room));
            }
            if (Game.pois == null || !Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader)) return;
            float zone = Game.pois.safeZoneRadius + 0.6f;
            const int slabs = 6;
            float half = Mathf.Cos(Mathf.PI * 0.5f / slabs) * zone;
            float width = Mathf.Sin(Mathf.PI * 0.5f / slabs) * zone;
            for (int i = 0; i < slabs; i++) fixedSources.Add(Blocker(trader.position, Quaternion.Euler(0f, i * 180f / slabs, 0f), new Vector3(width * 2f, 80f, half * 2f)));
        }

        static NavMeshBuildSource Ward(Deadzone.Shelter shelter, DeadzoneSet.Spot room)
        {
            Vector3 middle = room.position + Vector3.up * (room.size.y * 0.5f - 0.2f);
            return Blocker(shelter.World(middle), Quaternion.Euler(0f, shelter.yaw + room.yaw, 0f), new Vector3(room.size.x, room.size.y + 0.4f, room.size.z));
        }

        static NavMeshBuildSource Blocker(Vector3 center, Quaternion rotation, Vector3 size)
        {
            return new NavMeshBuildSource { shape = NavMeshBuildSourceShape.ModifierBox, area = notWalkable, size = size, transform = Matrix4x4.TRS(center, rotation, Vector3.one) };
        }

        public void Tick(float dt)
        {
            if (!Game.worldReady)
            {
                if (alive) Clear();
                return;
            }
            if (alive && (terrain != Game.terrain || worldSeed != Game.terrain.seed || worldMap != Game.terrain.map)) Clear();
            if (!alive) Prepare();
            wantTimer -= dt;
            if (wantTimer <= 0f)
            {
                wantTimer = wantInterval;
                WantCells();
            }
            signatureTimer -= dt;
            if (signatureTimer <= 0f)
            {
                signatureTimer = signatureInterval;
                CheckStructures();
            }
            CollectOne();
            if (pending.Count > 0 || converting != null) gatherTimer += dt;
            else gatherTimer = gatherSeconds;
            for (int i = 0; i < bodies.Length; i++) Advance(bodies[i], i);
        }

        void WantCells()
        {
            float now = Time.time;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.IsSpawned && player.isAlive) Want(player.transform.position, playerReach, now);
            }
            IReadOnlyList<Enemy> enemies = Game.enemies.active;
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                if (enemy != null && enemy.isAlive && enemy.isAwake) Want(enemy.transform.position, enemyReach, now);
            }
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Cell cell = active[i];
                if (now - cell.wanted < forgetSeconds) continue;
                active.RemoveAt(i);
                pending.Remove(cell);
                if (converting == cell) converting = null;
                cells.Remove(cell.index);
                MarkStale();
            }
        }

        void Want(Vector3 position, float reach, float now)
        {
            int minX = Mathf.FloorToInt((position.x - reach) / cellSize);
            int maxX = Mathf.FloorToInt((position.x + reach) / cellSize);
            int minZ = Mathf.FloorToInt((position.z - reach) / cellSize);
            int maxZ = Mathf.FloorToInt((position.z + reach) / cellSize);
            for (int x = minX; x <= maxX; x++)
            {
                for (int z = minZ; z <= maxZ; z++)
                {
                    var index = new Vector2Int(x, z);
                    if (!cells.TryGetValue(index, out Cell cell))
                    {
                        cell = new Cell { index = index };
                        cells.Add(index, cell);
                        active.Add(cell);
                        pending.Add(cell);
                    }
                    cell.wanted = now;
                }
            }
        }

        static ulong Mix(ulong value)
        {
            value ^= value >> 33;
            value *= 0xff51afd7ed558ccdUL;
            return value ^ value >> 29;
        }

        void CheckStructures()
        {
            BuildingSystem building = Game.building;
            if (building == null) return;
            signatures.Clear();
            IReadOnlyList<StructurePiece> pieces = building.structures;
            for (int i = 0; i < pieces.Count; i++)
            {
                StructurePiece piece = pieces[i];
                if (piece == null || !piece.isAlive) continue;
                Vector3 position = piece.transform.position;
                var index = new Vector2Int(Mathf.FloorToInt(position.x / cellSize), Mathf.FloorToInt(position.z / cellSize));
                ulong mark = Mix(piece.NetworkObjectId + 1UL);
                if (piece.kind == PieceKind.Door && piece.TryGetComponent(out Door door) && door.open.Value) mark = Mix(mark + 77UL);
                signatures.TryGetValue(index, out ulong total);
                signatures[index] = total + mark;
            }
            IReadOnlyList<SecretDoor> vaults = SecretVault.instance != null ? SecretVault.instance.doorList : null;
            for (int i = 0; vaults != null && i < vaults.Count; i++)
            {
                if (!vaults[i].isOpen || vaults[i].isMoving) continue;
                Vector3 position = vaults[i].transform.position;
                var index = new Vector2Int(Mathf.FloorToInt(position.x / cellSize), Mathf.FloorToInt(position.z / cellSize));
                signatures.TryGetValue(index, out ulong total);
                signatures[index] = total + Mix((ulong)vaults[i].index + 991UL);
            }
            for (int i = 0; i < active.Count; i++)
            {
                Cell cell = active[i];
                signatures.TryGetValue(cell.index, out ulong total);
                if (cell.signature == total) continue;
                cell.signature = total;
                Recollect(cell);
                for (int x = -1; x <= 1; x++)
                {
                    for (int z = -1; z <= 1; z++)
                    {
                        if ((x != 0 || z != 0) && cells.TryGetValue(cell.index + new Vector2Int(x, z), out Cell near)) Recollect(near);
                    }
                }
            }
        }

        void Recollect(Cell cell)
        {
            if (!cell.collected && cell != converting || pending.Contains(cell)) return;
            cell.stale = true;
            pending.Add(cell);
        }

        void CollectOne()
        {
            if (converting == null && pending.Count == 0) return;
            watch.Restart();
            if (converting == null) StartCell();
            Cell cell = converting;
            int end = Mathf.Min(foundCount, foundIndex + convertPerFrame);
            for (; foundIndex < end; foundIndex++)
            {
                Collider solid = found[foundIndex];
                found[foundIndex] = null;
                if (solid != null && !doorLeaves.Contains(solid)) AddSource(cell.sources, solid);
            }
            if (foundIndex >= foundCount)
            {
                float deep = terrain.seaLevel - 1f;
                Vector3 center = CellCenter(cell.index);
                if (!NearDry(center)) cell.sources.Add(Blocker(new Vector3(center.x, deep - 30f, center.z), Quaternion.identity, new Vector3(cellSize, 60f, cellSize)));
                cell.collected = true;
                cell.stale = false;
                converting = null;
                MarkStale();
            }
            Slow((float)watch.Elapsed.TotalMilliseconds);
            worstCollect = Mathf.Max(worstCollect, (float)watch.Elapsed.TotalMilliseconds);
        }

        void StartCell()
        {
            int pick = 0;
            for (int i = 1; i < pending.Count; i++)
            {
                if (pending[i].stale && !pending[pick].stale) pick = i;
            }
            converting = pending[pick];
            pending.RemoveAt(pick);
            converting.sources.Clear();
            foundIndex = 0;
            foundCount = Physics.OverlapBoxNonAlloc(CellCenter(converting.index), new Vector3(cellSize, ceiling - floorDepth, cellSize) * 0.5f, found, Quaternion.identity, solidMask, QueryTriggerInteraction.Ignore);
        }

        static bool NearDry(Vector3 center)
        {
            if (!Deadzone.exists) return false;
            float x = Mathf.Max(0f, Mathf.Abs(center.x - Deadzone.center.x) - cellSize * 0.5f);
            float z = Mathf.Max(0f, Mathf.Abs(center.z - Deadzone.center.z) - cellSize * 0.5f);
            return x * x + z * z < DeadzoneGround.dryReach * DeadzoneGround.dryReach;
        }

        static Vector3 CellCenter(Vector2Int index) => new Vector3((index.x + 0.5f) * cellSize, (floorDepth + ceiling) * 0.5f, (index.y + 0.5f) * cellSize);

        static void AddSource(List<NavMeshBuildSource> sources, Collider solid)
        {
            Transform body = solid.transform;
            var source = new NavMeshBuildSource { component = solid, area = 0 };
            Vector3 scale = body.lossyScale;
            switch (solid)
            {
                case BoxCollider box:
                    source.shape = NavMeshBuildSourceShape.Box;
                    source.size = Vector3.Scale(box.size, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
                    source.transform = Matrix4x4.TRS(body.TransformPoint(box.center), body.rotation, Vector3.one);
                    break;
                case MeshCollider mesh:
                    if (mesh.sharedMesh == null) return;
                    if (!mesh.sharedMesh.isReadable)
                    {
                        AddBounds(sources, solid);
                        return;
                    }
                    source.shape = NavMeshBuildSourceShape.Mesh;
                    source.sourceObject = mesh.sharedMesh;
                    source.transform = body.localToWorldMatrix;
                    break;
                case CapsuleCollider capsule:
                    Vector3 axis = capsule.direction == 0 ? new Vector3(0f, 0f, 90f) : capsule.direction == 2 ? new Vector3(90f, 0f, 0f) : Vector3.zero;
                    float girth = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z)) * 2f;
                    source.shape = NavMeshBuildSourceShape.Capsule;
                    source.size = new Vector3(girth, Mathf.Max(girth, capsule.height * Mathf.Abs(scale.y)), girth);
                    source.transform = Matrix4x4.TRS(body.TransformPoint(capsule.center), body.rotation * Quaternion.Euler(axis), Vector3.one);
                    break;
                case SphereCollider sphere:
                    float width = sphere.radius * 2f * Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
                    source.shape = NavMeshBuildSourceShape.Sphere;
                    source.size = new Vector3(width, width, width);
                    source.transform = Matrix4x4.TRS(body.TransformPoint(sphere.center), body.rotation, Vector3.one);
                    break;
                default:
                    AddBounds(sources, solid);
                    return;
            }
            sources.Add(source);
        }

        static void AddBounds(List<NavMeshBuildSource> sources, Collider solid)
        {
            Bounds box = solid.bounds;
            sources.Add(new NavMeshBuildSource { component = solid, shape = NavMeshBuildSourceShape.Box, size = box.size, transform = Matrix4x4.Translate(box.center) });
        }

        void Slow(float milliseconds)
        {
            if (milliseconds > 3f) slowSteps++;
        }

        void MarkStale()
        {
            mergedStale = true;
            for (int i = 0; i < bodies.Length; i++) bodies[i].stale = true;
        }

        void Merge()
        {
            if (!mergedStale) return;
            mergedStale = false;
            merged.Clear();
            seen.Clear();
            merged.AddRange(fixedSources);
            for (int i = 0; i < active.Count; i++)
            {
                List<NavMeshBuildSource> sources = active[i].sources;
                for (int k = 0; k < sources.Count; k++)
                {
                    if (sources[k].shape == NavMeshBuildSourceShape.Mesh && sources[k].sourceObject == null) Recollect(active[i]);
                    else if (sources[k].shape != NavMeshBuildSourceShape.Mesh || seen.Add(sources[k].component)) merged.Add(sources[k]);
                }
            }
        }

        void Advance(Body body, int slot)
        {
            if (body.job != null)
            {
                if (!body.job.isDone) return;
                body.job = null;
                worstBuild = Mathf.Max(worstBuild, Time.realtimeSinceStartup - body.jobStarted);
                for (int i = 0; i < body.covered.Count; i++) body.covered[i].ready[slot] = true;
                body.covered.Clear();
                version++;
            }
            if (!body.used || !body.stale || gatherTimer < gatherSeconds) return;
            watch.Restart();
            Merge();
            worstMerge = Mathf.Max(worstMerge, (float)watch.Elapsed.TotalMilliseconds);
            body.stale = false;
            for (int i = 0; i < active.Count; i++)
            {
                if (active[i].collected) body.covered.Add(active[i]);
            }
            body.jobStarted = Time.realtimeSinceStartup;
            body.job = NavMeshBuilder.UpdateNavMeshDataAsync(body.data, body.settings, merged, bounds);
            builds++;
            gatherTimer = 0f;
            Slow((float)watch.Elapsed.TotalMilliseconds);
            worstStart = Mathf.Max(worstStart, (float)watch.Elapsed.TotalMilliseconds);
        }

        public bool Ready(Vector3 position, int size)
        {
            if (!alive) return false;
            var index = new Vector2Int(Mathf.FloorToInt(position.x / cellSize), Mathf.FloorToInt(position.z / cellSize));
            if (!bodies[size].used)
            {
                bodies[size].used = true;
                bodies[size].stale = true;
            }
            return cells.TryGetValue(index, out Cell cell) && cell.ready[size];
        }

        static bool Nearest(Vector3 position, float reach, NavMeshQueryFilter filter, out NavMeshHit hit)
        {
            for (float step = 0.6f; step < reach; step *= 2.1f)
            {
                if (NavMesh.SamplePosition(position, out hit, step, filter)) return true;
            }
            return NavMesh.SamplePosition(position, out hit, reach, filter);
        }

        public bool Sample(Vector3 position, float reach, int size, out Vector3 point)
        {
            point = position;
            if (!alive || !Nearest(position, reach, bodies[size].filter, out NavMeshHit hit)) return false;
            point = hit.position;
            return true;
        }

        public NavRoute FindRoute(Vector3 from, Vector3 to, int size, Vector3[] corners, out int count)
        {
            count = 0;
            if (!alive) return NavRoute.None;
            int frame = Time.frameCount;
            if (frame != queryFrame)
            {
                queryFrame = frame;
                queries = 0;
                querySpent = 0f;
            }
            if (queries >= queriesPerFrame || querySpent > queryBudget) return NavRoute.Busy;
            queries++;
            watch.Restart();
            NavMeshQueryFilter filter = bodies[size].filter;
            if (path == null) path = new NavMeshPath();
            if (!Nearest(from, 1.6f, filter, out NavMeshHit start) || !Nearest(to, 6f, filter, out NavMeshHit end)) return NavRoute.None;
            if (!NavMesh.CalculatePath(start.position, end.position, filter, path)) return NavRoute.None;
            count = path.GetCornersNonAlloc(corners);
            float spent = (float)watch.Elapsed.TotalMilliseconds;
            querySpent += spent;
            queryCount++;
            queryTotal += spent;
            Slow(spent);
            worstQuery = Mathf.Max(worstQuery, spent);
            if (count == 0 || path.status == NavMeshPathStatus.PathInvalid) return NavRoute.None;
            if (path.status == NavMeshPathStatus.PathPartial) return NavRoute.Partial;
            Vector3 miss = end.position - to;
            return Mathf.Abs(miss.y) < 2.2f && miss.x * miss.x + miss.z * miss.z < 1.2f * 1.2f ? NavRoute.Complete : NavRoute.Partial;
        }
    }
}
