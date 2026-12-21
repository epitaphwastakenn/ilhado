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
        public const float bigRadius = 0.5f;
        const float voxel = 0.13f;
        const int tileVoxels = 128;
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
        const int solidMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask | 1 << Layers.pane;

        sealed class Cell
        {
            public Vector2Int index;
            public readonly List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>(256);
            public bool collected;
            public bool stale;
            public float wanted;
            public ulong signature;
            public readonly bool[] ready = new bool[2];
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
        readonly List<NavMeshBuildMarkup> markups = new List<NavMeshBuildMarkup>();
        readonly HashSet<Component> seen = new HashSet<Component>();
        readonly HashSet<Component> doorLeaves = new HashSet<Component>();
        readonly Dictionary<Vector2Int, ulong> signatures = new Dictionary<Vector2Int, ulong>(64);
        readonly Body[] bodies = { new Body(), new Body() };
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

        public int version { get; private set; }
        public int cellCount => active.Count;
        public int sourceCount => merged.Count;
        public int builds { get; private set; }
        public float worstCollect { get; private set; }
        public float worstStart { get; private set; }
        public float worstBuild { get; private set; }
        public float worstQuery { get; private set; }
        public bool idle => pending.Count == 0 && !Working(bodies[0]) && !Working(bodies[1]);

        static bool Working(Body body) => body.used && (body.stale || body.job != null);

        public void ResetStats()
        {
            worstCollect = 0f;
            worstStart = 0f;
            worstBuild = 0f;
            worstQuery = 0f;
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
            Setup(bodies[0], 0.4f, 1.7f, 0.42f);
            Setup(bodies[1], 0.62f, 1.9f, 0.45f);
            bodies[0].used = true;
            CollectDoors();
            CollectZones();
            alive = true;
            mergedStale = true;
            wantTimer = 0f;
        }

        static void Setup(Body body, float radius, float height, float climb)
        {
            body.settings = NavMesh.CreateSettings();
            body.settings.agentRadius = radius;
            body.settings.agentHeight = height;
            body.settings.agentClimb = climb;
            body.settings.agentSlope = 48f;
            body.settings.minRegionArea = 1f;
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
            if (Game.pois == null || !Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader)) return;
            float zone = Game.pois.safeZoneRadius + 0.6f;
            const int slabs = 6;
            float half = Mathf.Cos(Mathf.PI * 0.5f / slabs) * zone;
            float width = Mathf.Sin(Mathf.PI * 0.5f / slabs) * zone;
            for (int i = 0; i < slabs; i++) fixedSources.Add(Blocker(trader.position, Quaternion.Euler(0f, i * 180f / slabs, 0f), new Vector3(width * 2f, 80f, half * 2f)));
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
            if (pending.Count > 0) gatherTimer += dt;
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
            if (!cell.collected || pending.Contains(cell)) return;
            cell.stale = true;
            pending.Add(cell);
        }

        void CollectOne()
        {
            if (pending.Count == 0) return;
            int pick = 0;
            for (int i = 1; i < pending.Count; i++)
            {
                if (pending[i].stale && !pending[pick].stale) pick = i;
            }
            Cell cell = pending[pick];
            pending.RemoveAt(pick);
            watch.Restart();
            var center = new Vector3((cell.index.x + 0.5f) * cellSize, (floorDepth + ceiling) * 0.5f, (cell.index.y + 0.5f) * cellSize);
            var box = new Bounds(center, new Vector3(cellSize, ceiling - floorDepth, cellSize));
            cell.sources.Clear();
            NavMeshBuilder.CollectSources(box, solidMask, NavMeshCollectGeometry.PhysicsColliders, 0, markups, cell.sources);
            for (int i = cell.sources.Count - 1; i >= 0; i--)
            {
                Component source = cell.sources[i].component;
                if (source == null || !doorLeaves.Contains(source)) continue;
                cell.sources[i] = cell.sources[cell.sources.Count - 1];
                cell.sources.RemoveAt(cell.sources.Count - 1);
            }
            float deep = terrain.seaLevel - 1f;
            cell.sources.Add(Blocker(new Vector3(center.x, deep - 30f, center.z), Quaternion.identity, new Vector3(cellSize, 60f, cellSize)));
            cell.collected = true;
            cell.stale = false;
            MarkStale();
            worstCollect = Mathf.Max(worstCollect, (float)watch.Elapsed.TotalMilliseconds);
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
                    Component component = sources[k].component;
                    if (component is null || seen.Add(component)) merged.Add(sources[k]);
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
            body.stale = false;
            for (int i = 0; i < active.Count; i++)
            {
                if (active[i].collected) body.covered.Add(active[i]);
            }
            body.jobStarted = Time.realtimeSinceStartup;
            body.job = NavMeshBuilder.UpdateNavMeshDataAsync(body.data, body.settings, merged, bounds);
            builds++;
            gatherTimer = 0f;
            worstStart = Mathf.Max(worstStart, (float)watch.Elapsed.TotalMilliseconds);
        }

        public bool Ready(Vector3 position, bool big)
        {
            if (!alive) return false;
            var index = new Vector2Int(Mathf.FloorToInt(position.x / cellSize), Mathf.FloorToInt(position.z / cellSize));
            int slot = big ? 1 : 0;
            bodies[slot].used = true;
            return cells.TryGetValue(index, out Cell cell) && cell.ready[slot];
        }

        public bool Sample(Vector3 position, float reach, bool big, out Vector3 point)
        {
            point = position;
            if (!alive || !NavMesh.SamplePosition(position, out NavMeshHit hit, reach, bodies[big ? 1 : 0].filter)) return false;
            point = hit.position;
            return true;
        }

        public NavRoute FindRoute(Vector3 from, Vector3 to, bool big, Vector3[] corners, out int count)
        {
            count = 0;
            if (!alive) return NavRoute.None;
            int frame = Time.frameCount;
            if (frame != queryFrame)
            {
                queryFrame = frame;
                queries = 0;
            }
            if (queries >= queriesPerFrame) return NavRoute.Busy;
            queries++;
            watch.Restart();
            NavMeshQueryFilter filter = bodies[big ? 1 : 0].filter;
            if (path == null) path = new NavMeshPath();
            if (!NavMesh.SamplePosition(from, out NavMeshHit start, 1.6f, filter) || !NavMesh.SamplePosition(to, out NavMeshHit end, 2.6f, filter) && !NavMesh.SamplePosition(to, out end, 6f, filter)) return NavRoute.None;
            if (!NavMesh.CalculatePath(start.position, end.position, filter, path)) return NavRoute.None;
            count = path.GetCornersNonAlloc(corners);
            worstQuery = Mathf.Max(worstQuery, (float)watch.Elapsed.TotalMilliseconds);
            if (count == 0 || path.status == NavMeshPathStatus.PathInvalid) return NavRoute.None;
            if (path.status == NavMeshPathStatus.PathPartial) return NavRoute.Partial;
            return Vector3.Distance(end.position, to) < 2.6f ? NavRoute.Complete : NavRoute.Partial;
        }
    }
}
