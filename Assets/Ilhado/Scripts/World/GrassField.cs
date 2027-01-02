using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(95)]
    [DisallowMultipleComponent]
    public partial class GrassField : MonoBehaviour
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Tuft
        {
            public Vector3 position;
            public float yaw;
            public float size;
            public float tone;
            public Vector2 slope;
        }

        sealed class Chunk
        {
            public int x;
            public int z;
            public int slot;
            public int version;
            public int litter;
            public float born = -1f;
            public float away;
            public readonly int[] counts = new int[maxShapes];
            public readonly int[] steps = new int[maxShapes * (nearSteps + 1)];
            public readonly int[] starts = new int[maxShapes];
            public Bounds bounds;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Plot
        {
            public Vector4 tip;
            public Vector4 glow;
            public Vector4 born;
        }

        const float chunkSize = 8f;
        const int surveySide = (int)chunkSize + 2;
        const int maxShapes = 4;
        const int stride = 32;
        const int plotStride = 48;
        const int nearSteps = 8;
        const float nearFirst = 0.8f;
        const int pressLimit = 8;
        const float pressReach = 60f;

        static readonly Vector4 islandDeadTip = new Vector4(0.6f, 0.5f, 0.25f, 0.8f);
        static readonly Vector4 tundraDeadTip = new Vector4(0.5f, 0.44f, 0.31f, 0.85f);
        static readonly Vector4 cavernTip = new Vector4(0.3f, 0.86f, 0.74f, 0.5f);
        static readonly Vector4 cavernDeadTip = new Vector4(0.5f, 0.12f, 0.16f, 0.7f);
        static readonly int tuftsId = Shader.PropertyToID("_Tufts");
        static readonly int reachId = Shader.PropertyToID("_GrassReach");
        static readonly int lightId = Shader.PropertyToID("_GrassLight");
        static readonly int tipId = Shader.PropertyToID("_GrassTip");
        static readonly int groundId = Shader.PropertyToID("_GroundColors");
        static readonly int groundAreaId = Shader.PropertyToID("_GroundColorsArea");
        static readonly int windId = Shader.PropertyToID("_PlantWind");
        static readonly int pressId = Shader.PropertyToID("_PlantPress");
        static readonly int pressCountId = Shader.PropertyToID("_PlantPressCount");
        static readonly int plantReachId = Shader.PropertyToID("_PlantReach");
        static readonly int treesId = Shader.PropertyToID("_PlantTrees");
        static readonly int grassLookId = Shader.PropertyToID("_GrassLook");
        static readonly int plantLookId = Shader.PropertyToID("_PlantLook");
        static readonly int groundLookId = Shader.PropertyToID("_GroundLook");

        public Vector2 mediumField = new Vector2(18f, 0.6f);
        public Vector2 highField = new Vector2(32f, 0.38f);
        public Vector2 ultraField = new Vector2(50f, 0.28f);
        public Vector2 thinAway = new Vector2(13f, 21f);
        public Vector2 heights = new Vector2(0.16f, 0.32f);
        public Vector4 clumping = new Vector4(0.34f, 0.6f, 0.16f, 0.62f);
        public Vector4 grassLook = new Vector4(1.5f, 0.72f, 0.55f, 0.2f);
        public Vector4 groundLook = new Vector4(1f, 0.55f, 1f, 1f);
        public Vector4 plantLook = new Vector4(0.1f, 0.62f, 0.09f, 0.016f);
        public Vector4 islandLight = new Vector4(1.34f, 1.24f, 1.02f, 0f);
        public Vector4 islandTip = new Vector4(0.42f, 0.62f, 0.09f, 0.34f);
        public Vector4 tundraTip = new Vector4(0.36f, 0.52f, 0.46f, 0.8f);
        public Vector4 desertTip = new Vector4(0.5f, 0.3f, 0.1f, 0.85f);

        readonly Dictionary<long, Chunk> chunks = new Dictionary<long, Chunk>();
        readonly Stack<Chunk> spare = new Stack<Chunk>();
        readonly List<Vector2Int> order = new List<Vector2Int>();
        readonly List<long> stale = new List<long>();
        readonly List<Tuft>[] sorted = new List<Tuft>[maxShapes];
        readonly bool[] blocked = new bool[surveySide * surveySide];
        readonly Vector4[] presses = new Vector4[pressLimit];
        SceneryLibrary library;
        AbismoFloraLibrary cavern;
        Mesh[] shapes = new Mesh[0];
        Mesh[] thinShapes = new Mesh[0];
        Mesh[] shapedFrom;
        readonly Plot[] plot = new Plot[1];
        MaterialPropertyBlock block;
        GraphicsBuffer buffer;
        GraphicsBuffer plots;
        GraphicsBuffer commands;
        GraphicsBuffer.IndirectDrawIndexedArgs[] orders = new GraphicsBuffer.IndirectDrawIndexedArgs[1024];
        int commandCount;
        Tuft[] page = new Tuft[0];
        int pageSize;
        float reach;
        float spacing;
        Biome biome;
        int ring;
        int level = -1;
        int generation = -1;
        int builtPieces = -1;
        int version;
        int centerX;
        int centerZ;
        int cursor;
        float windClock;
        float clock;
        const float sideRoom = 1f;
        readonly List<(Material skin, MaterialPropertyBlock look, Mesh mesh, int first, int count)> batches = new List<(Material skin, MaterialPropertyBlock look, Mesh mesh, int first, int count)>();
        readonly List<Chunk>[] thick = { new List<Chunk>(), new List<Chunk>() };
        readonly Plane[] sides = new Plane[6];
        readonly Vector4[] shownLooks = new Vector4[9];
        readonly bool[] sentLooks = new bool[9];

        public int drawnTufts { get; private set; }
        public int plantedChunks => chunks.Count;
        public int filledChunks { get; private set; }
        public double fillMilliseconds { get; private set; }

        void Awake()
        {
            library = SceneryLibrary.instance;
            block = new MaterialPropertyBlock();
            farBlock = new MaterialPropertyBlock();
            for (int i = 0; i < sorted.Length; i++) sorted[i] = new List<Tuft>(256);
        }

        void OnDestroy()
        {
            Drop();
            if (farSkin != null) Destroy(farSkin);
        }

        void Drop()
        {
            DropFar();
            buffer?.Dispose();
            buffer = null;
            plots?.Dispose();
            plots = null;
            commands?.Dispose();
            commands = null;
            foreach (KeyValuePair<long, Chunk> pair in chunks) spare.Push(pair.Value);
            chunks.Clear();
            spare.Clear();
            drawnTufts = 0;
        }

        void LateUpdate()
        {
            PushWind();
            clock += Time.deltaTime;
            TerrainGenerator terrain = Game.terrain;
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : null;
            if (library == null || library.tuft == null || library.tufts.Length == 0 || terrain == null || !terrain.isGenerated || view == null || Game.localPlayer == null && (MenuStage.current == null || MenuStage.current.isAloft)) return;
            int wanted = GraphicsOptions.Look(GraphicsOptions.grass);
            if (wanted != level || generation != terrain.generation) Restart(wanted, terrain);
            if (level == 0) return;
            Vector3 eye = view.transform.position;
            int x = Mathf.FloorToInt(eye.x / chunkSize);
            int z = Mathf.FloorToInt(eye.z / chunkSize);
            if (x != centerX || z != centerZ || chunks.Count == 0)
            {
                centerX = x;
                centerZ = z;
                cursor = 0;
                Forget();
            }
            int pieces = Game.building != null ? Game.building.count : 0;
            if (pieces != builtPieces)
            {
                builtPieces = pieces;
                Replant();
            }
            WatchLitter(terrain, eye);
            WatchMown();
            Plant(terrain);
            GeometryUtility.CalculateFrustumPlanes(view, sides);
            if (!nearOnly) TendFar(terrain, eye);
            commandCount = 0;
            batches.Clear();
            Draw(eye);
            DrawFar(eye);
            Submit(eye);
        }

        void PushWind()
        {
            int moving = GraphicsOptions.Look(GraphicsOptions.plants);
            Vector3 wind = FireWind.now;
            float gale = Weather.kind == WeatherKind.Storm || Weather.kind == WeatherKind.Blizzard || Weather.kind == WeatherKind.Sandstorm || Weather.kind == WeatherKind.Tornado ? 1f + Weather.intensity01 * 1.1f : 1f + Weather.intensity01 * 0.35f;
            float power = Mathf.Clamp(wind.magnitude * 0.42f, 0.3f, 1.15f) * gale;
            windClock += Time.deltaTime * Mathf.Lerp(0.8f, 1.5f, Mathf.InverseLerp(0.3f, 2.2f, power));
            Vector2 way = new Vector2(wind.x, wind.z).normalized;
            if (Game.terrain != null && Game.terrain.biome == Biome.Cavern) Breathe(ref way, ref power);
            Shader.SetGlobalVector(windId, new Vector4(way.x, way.y, windClock % 5000f, moving > 0 ? power : 0f));
            Vector4 trees = new Vector4(moving > 1 ? 1f : 0f, 0f, 0f, 0f);
            if (Differs(0, trees)) Shader.SetGlobalFloat(treesId, trees.x);
            Push(1, plantLookId, plantLook);
            Push(2, groundLookId, GraphicsOptions.Look(GraphicsOptions.grass) >= 2 ? groundLook : Vector4.zero);
            if (Game.pixels != null && Game.pixels.sourceCamera != null) Shader.SetGlobalFloat(plantReachId, GraphicsOptions.fresh ? GraphicsOptions.viewBias * 0.5f * Zoom(Game.pixels.sourceCamera) : 0f);
            PushFeet();
        }

        bool Differs(int slot, Vector4 wanted)
        {
            if (sentLooks[slot] && shownLooks[slot] == wanted) return false;
            sentLooks[slot] = true;
            shownLooks[slot] = wanted;
            return true;
        }

        void Push(int slot, int id, Vector4 wanted)
        {
            if (Differs(slot, wanted)) Shader.SetGlobalVector(id, wanted);
        }

        bool InSight(Bounds bounds)
        {
            Vector3 center = bounds.center;
            Vector3 half = bounds.extents;
            for (int i = 0; i < 5; i++)
            {
                Vector3 normal = sides[i].normal;
                float room = Mathf.Abs(normal.x) * half.x + Mathf.Abs(normal.y) * half.y + Mathf.Abs(normal.z) * half.z + sideRoom;
                if (normal.x * center.x + normal.y * center.y + normal.z * center.z + sides[i].distance < -room) return false;
            }
            return true;
        }

        void PushFeet()
        {
            PlayerAgent local = Game.localPlayer;
            int count = 0;
            for (int i = 0; local != null && i < Game.players.Count && count < pressLimit; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || (player.transform.position - local.transform.position).sqrMagnitude > pressReach * pressReach) continue;
                Vector3 feet = player.transform.position;
                presses[count++] = new Vector4(feet.x, feet.y, feet.z, player.motor != null && player.motor.isProne ? 1.3f : player == local ? 0.55f : 0.8f);
            }
            if (local != null) count = PressWheels(local.transform.position, count);
            Shader.SetGlobalVectorArray(pressId, presses);
            Shader.SetGlobalFloat(pressCountId, GraphicsOptions.fresh ? count : 0f);
        }

        void Restart(int wanted, TerrainGenerator terrain)
        {
            Drop();
            level = wanted;
            if (generation != terrain.generation) ResetMown();
            generation = terrain.generation;
            version = 0;
            builtPieces = -1;
            if (level == 0) return;
            Vector2 field = level == 1 ? mediumField : level == 2 ? highField : ultraField;
            reach = field.x;
            spacing = field.y;
            thinAway = level == 1 ? new Vector2(7f, 11f) : level == 2 ? new Vector2(10f, 16f) : new Vector2(13f, 21f);
            biome = terrain.biome;
            cavern = biome == Biome.Cavern ? AbismoFloraLibrary.instance : null;
            Shape(cavern != null && cavern.tufts.Length > 0 ? cavern.tufts : library.tufts);
            int side = Mathf.CeilToInt(chunkSize / spacing);
            pageSize = side * side;
            page = new Tuft[pageSize];
            ring = Mathf.CeilToInt(reach / chunkSize) + 1;
            order.Clear();
            float limit = reach + chunkSize * 0.9f;
            for (int dz = -ring; dz <= ring; dz++)
            {
                for (int dx = -ring; dx <= ring; dx++)
                {
                    if (new Vector2(dx, dz).magnitude * chunkSize <= limit) order.Add(new Vector2Int(dx, dz));
                }
            }
            order.Sort((a, b) => a.sqrMagnitude.CompareTo(b.sqrMagnitude));
            int slots = order.Count + 40;
            buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, slots * pageSize, stride);
            plots = new GraphicsBuffer(GraphicsBuffer.Target.Structured, slots, plotStride);
            block.SetBuffer(tuftsId, buffer);
            block.SetBuffer(plotsId, plots);
            block.SetFloat(pageId, pageSize);
            for (int i = slots - 1; i >= 0; i--) spare.Push(new Chunk { slot = i });
            Shader.SetGlobalTexture(groundId, terrain.groundColorTexture);
            float area = terrain.mapWorldSize;
            Shader.SetGlobalVector(groundAreaId, new Vector4(-area * 0.5f, -area * 0.5f, 1f / area, 0f));
            RestartFar();
        }

        static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

        void Forget()
        {
            stale.Clear();
            foreach (KeyValuePair<long, Chunk> pair in chunks)
            {
                if (Mathf.Abs(pair.Value.x - centerX) > ring + 1 || Mathf.Abs(pair.Value.z - centerZ) > ring + 1) stale.Add(pair.Key);
            }
            for (int i = 0; i < stale.Count; i++) Release(stale[i]);
        }

        void Release(long key)
        {
            spare.Push(chunks[key]);
            chunks.Remove(key);
        }

        void Plant(TerrainGenerator terrain)
        {
            bool settling = chunks.Count < order.Count / 2;
            int budget = settling ? 8 : 3;
            double limit = fillMilliseconds + (settling ? 5.0 : 1.4);
            while (cursor < order.Count && budget > 0 && fillMilliseconds < limit)
            {
                Vector2Int step = order[cursor];
                int x = centerX + step.x;
                int z = centerZ + step.y;
                long key = Key(x, z);
                if (chunks.TryGetValue(key, out Chunk chunk) && chunk.version == version)
                {
                    cursor++;
                    continue;
                }
                if (chunk == null)
                {
                    if (spare.Count == 0) MakeRoom();
                    if (spare.Count == 0) return;
                    chunk = spare.Pop();
                    chunk.born = settling ? -100f : clock;
                    chunks[key] = chunk;
                }
                chunk.x = x;
                chunk.z = z;
                chunk.version = version;
                long begun = System.Diagnostics.Stopwatch.GetTimestamp();
                Fill(chunk, terrain);
                fillMilliseconds += (System.Diagnostics.Stopwatch.GetTimestamp() - begun) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                filledChunks++;
                cursor++;
                budget--;
            }
        }

        void MakeRoom()
        {
            long farthest = 0;
            int distance = -1;
            foreach (KeyValuePair<long, Chunk> pair in chunks)
            {
                int dx = pair.Value.x - centerX;
                int dz = pair.Value.z - centerZ;
                if (dx * dx + dz * dz <= distance) continue;
                distance = dx * dx + dz * dz;
                farthest = pair.Key;
            }
            if (distance >= 0) Release(farthest);
        }

        void Fill(Chunk chunk, TerrainGenerator terrain)
        {
            for (int i = 0; i < sorted.Length; i++) sorted[i].Clear();
            float cornerX = chunk.x * chunkSize;
            float cornerZ = chunk.z * chunkSize;
            float bottom = float.MaxValue;
            float top = float.MinValue;
            bool island = biome == Biome.Island;
            float floor = terrain.seaLevel + (island ? terrain.beachHeight * 0.8f : 0.5f);
            bool laid = terrain.EarthNear(cornerX + chunkSize * 0.5f, cornerZ + chunkSize * 0.5f, chunkSize);
            float middle = laid ? terrain.EarthBase(cornerX + chunkSize * 0.5f, cornerZ + chunkSize * 0.5f) : terrain.GetHeight(cornerX + chunkSize * 0.5f, cornerZ + chunkSize * 0.5f);
            chunk.bounds = new Bounds(new Vector3(cornerX + chunkSize * 0.5f, middle, cornerZ + chunkSize * 0.5f), Vector3.one);
            for (int i = 0; i < chunk.counts.Length; i++) chunk.counts[i] = 0;
            System.Array.Clear(chunk.steps, 0, chunk.steps.Length);
            Gather(chunk, terrain, middle);
            if (middle < floor - 3f) return;
            Survey(cornerX, cornerZ, terrain);
            int side = Mathf.CeilToInt(chunkSize / spacing);
            float cell = chunkSize / side;
            int forms = Mathf.Min(maxShapes, shapes.Length);
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    int gx = chunk.x * side + i;
                    int gz = chunk.z * side + j;
                    float x = (gx + Unit(gx, gz, 1)) * cell;
                    float z = (gz + Unit(gx, gz, 2)) * cell;
                    int cellX = Mathf.Clamp((int)(x - cornerX), 0, surveySide - 3) + 1;
                    int cellZ = Mathf.Clamp((int)(z - cornerZ), 0, surveySide - 3) + 1;
                    if (blocked[cellZ * surveySide + cellX]) continue;
                    float patch = SeaLife.Noise(x * 0.13f, z * 0.13f, 83) * 0.62f + SeaLife.Noise(x * 0.42f, z * 0.42f, 97) * 0.38f;
                    float thick = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(clumping.x, clumping.y, patch));
                    float roll = Unit(gx, gz, 3);
                    if (roll >= Mathf.Lerp(clumping.z, 1f, thick)) continue;
                    RaycastHit cover = default;
                    bool over = laid && terrain.EarthOver(x, z);
                    if (over ? !terrain.EarthAt(x, z, out cover) : terrain.Bare(x, z)) continue;
                    float ground = over ? cover.point.y : terrain.GetHeight(x, z);
                    if (ground < floor || !terrain.TryGroundColorAt(x, z, out Color color)) continue;
                    GroundStyle style = terrain.PaintAt(x, z);
                    bool dead = style == GroundStyle.DeadZone;
                    if (roll >= (dead ? terrain.DeadGrass(x, z, thick) : Lushness(color, biome, thick))) continue;
                    if (style != GroundStyle.None && style != GroundStyle.Yard && !dead) continue;
                    Vector3 normal = over ? cover.normal : terrain.GetNormal(x, z);
                    if (normal.y < 0.8f || !over && NearBlocked(cellX, cellZ) && Covered(x, z, terrain)) continue;
                    float room = Room(x, z);
                    if (room <= 0f) continue;
                    float pick = Unit(gx, gz, 4);
                    int shape = pick < 0.6f ? 0 : pick < 0.93f ? 1 : 2;
                    if (shape == 2 && (thick < 0.4f || !island && cavern == null || dead)) shape = 0;
                    shape = Mathf.Min(shape, forms - 1);
                    float size = Mathf.Lerp(heights.x, heights.y, Unit(gx, gz, 5)) * Mathf.Lerp(clumping.w, 1.24f, thick) * room;
                    if (style == GroundStyle.Yard) size *= 0.62f;
                    if (dead) size *= 1.45f;
                    else if (cavern != null) size *= Mathf.Lerp(1.05f, 2.3f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.42f, 0.74f, SeaLife.Noise(x * 0.047f, z * 0.047f, 131))));
                    else if (!island) size *= 0.9f;
                    if (IsMown(x, z)) size *= mownSize;
                    sorted[shape].Add(new Tuft { position = new Vector3(x, ground - 0.035f, z), yaw = Unit(gx, gz, 6) * 6.2831853f, size = size, tone = Unit(gx, gz, 7), slope = new Vector2(-normal.x / normal.y, -normal.z / normal.y) });
                    bottom = Mathf.Min(bottom, ground);
                    top = Mathf.Max(top, ground);
                }
            }
            int write = 0;
            Vector4 glow = cavern != null ? GlowOf(terrain, cornerX + chunkSize * 0.5f, cornerZ + chunkSize * 0.5f) : Vector4.zero;
            Vector4 tip = TipOf(terrain.PaintAt(cornerX + chunkSize * 0.5f, cornerZ + chunkSize * 0.5f) == GroundStyle.DeadZone);
            for (int s = 0; s < sorted.Length; s++)
            {
                chunk.counts[s] = sorted[s].Count;
                chunk.starts[s] = chunk.slot * pageSize + write;
                int base01 = s * (nearSteps + 1);
                chunk.steps[base01 + nearSteps] = 0;
                int first = write;
                for (int step = nearSteps - 1; step >= 0; step--)
                {
                    for (int k = 0; k < sorted[s].Count; k++) if (Mathf.Min(nearSteps - 1, (int)(Frac(sorted[s][k].tone * 7.31f) * nearSteps)) == step) page[write++] = sorted[s][k];
                    chunk.steps[base01 + step] = write - first;
                }
            }
            plot[0] = new Plot { tip = tip, glow = glow, born = new Vector4(chunk.born, 0f, 0f, 0f) };
            plots.SetData(plot, 0, chunk.slot, 1);
            if (write == 0) return;
            buffer.SetData(page, 0, chunk.slot * pageSize, write);
            chunk.bounds = new Bounds(new Vector3(cornerX + chunkSize * 0.5f, (bottom + top) * 0.5f + 0.2f, cornerZ + chunkSize * 0.5f), new Vector3(chunkSize + 1f, top - bottom + 1f, chunkSize + 1f));
        }

        Vector4 TipOf(bool dead)
        {
            if (biome == Biome.Desert) return desertTip;
            if (biome == Biome.Cavern) return dead ? cavernDeadTip : cavernTip;
            if (biome == Biome.Tundra) return dead ? tundraDeadTip : tundraTip;
            return dead ? islandDeadTip : islandTip;
        }

        float Lushness(Color color, Biome biome, float thick)
        {
            float green = Mathf.InverseLerp(0.02f, 0.16f, color.g - Mathf.Max(color.r, color.b * 1.05f));
            float lush = green * Mathf.Lerp(clumping.z, 1f, thick);
            if (biome == Biome.Tundra) return Mathf.Max(lush, color.b - color.r > 0.13f ? 0f : 0.11f * thick * thick);
            if (biome == Biome.Desert) return Mathf.Max(lush, 0.1f * thick * thick);
            if (biome == Biome.Cavern) return Mathf.InverseLerp(0.06f, 0.2f, color.g - color.r) * Mathf.Lerp(clumping.z, 0.85f, thick);
            return lush;
        }

        void Survey(float cornerX, float cornerZ, TerrainGenerator terrain)
        {
            for (int j = 0; j < surveySide; j++)
            {
                for (int i = 0; i < surveySide; i++) blocked[j * surveySide + i] = !terrain.EarthOver(cornerX + i - 0.5f, cornerZ + j - 0.5f) && Covered(cornerX + i - 0.5f, cornerZ + j - 0.5f, terrain);
            }
        }

        static bool Covered(float x, float z, TerrainGenerator terrain)
        {
            float ground = terrain.GetHeight(x, z);
            var above = new Vector3(x, ground + 14f, z);
            if (Physics.Raycast(above, Vector3.down, out RaycastHit lid, 14.02f, Layers.groundMask, QueryTriggerInteraction.Ignore) && !terrain.IsSoil(lid.colliderEntityId) || Physics.Raycast(above, Vector3.down, 14f, Layers.structureMask, QueryTriggerInteraction.Ignore)) return true;
            return Physics.CheckSphere(new Vector3(x, ground + 0.45f, z), 0.3f, Layers.structureMask, QueryTriggerInteraction.Ignore) || terrain.IsCaveFootprint(x, z);
        }

        bool NearBlocked(int cellX, int cellZ)
        {
            for (int j = cellZ - 1; j <= cellZ + 1; j++)
            {
                for (int i = cellX - 1; i <= cellX + 1; i++)
                {
                    if (blocked[j * surveySide + i]) return true;
                }
            }
            return false;
        }

        void Draw(Vector3 eye)
        {
            int drawn = 0;
            float limit = reach;
            Push(3, lightId, biome == Biome.Tundra ? new Vector4(1.08f, 1.1f, 1.12f, 0f) : islandLight);
            Push(4, tipId, TipOf(false));
            Push(5, reachId, nearOnly || rigid ? new Vector4(reach * 0.62f, reach, 9998f, 9999f) : new Vector4(reach * 0.62f, reach, thinAway.x, thinAway.y));
            Push(6, grassLookId, grassLook);
            thick[0].Clear();
            thick[1].Clear();
            foreach (KeyValuePair<long, Chunk> pair in chunks)
            {
                Chunk chunk = pair.Value;
                float away = chunk.bounds.SqrDistance(eye);
                if (away > limit * limit) continue;
                for (int s = 0; s < shapes.Length && s < maxShapes; s++) drawn += chunk.counts[s];
                if (!InSight(chunk.bounds)) continue;
                chunk.away = Mathf.Sqrt(away);
                thick[!nearOnly && !rigid && chunk.away > thinAway.y ? 1 : 0].Add(chunk);
            }
            for (int thin = 0; thin < 2; thin++)
            {
                for (int s = 0; s < shapes.Length && s < maxShapes; s++)
                {
                    Mesh mesh = thin == 1 ? thinShapes[s] : shapes[s];
                    uint whole = mesh.GetIndexCount(0);
                    int first = commandCount;
                    for (int k = 0; k < thick[thin].Count; k++)
                    {
                        Chunk chunk = thick[thin][k];
                        int step = Mathf.Clamp((int)(((chunk.away - 0.2f) / reach - nearFirst) / (1f - nearFirst) * nearSteps), 0, nearSteps - 1);
                        int count = chunk.steps[s * (nearSteps + 1) + step];
                        if (count > 0) Command(whole, count, chunk.starts[s]);
                    }
                    Send(library.tuft, block, mesh, first);
                }
            }
            drawnTufts = drawn;
        }

        void Command(uint corners, int count, int start)
        {
            if (commandCount == orders.Length) System.Array.Resize(ref orders, orders.Length * 2);
            orders[commandCount++] = new GraphicsBuffer.IndirectDrawIndexedArgs { indexCountPerInstance = corners, instanceCount = (uint)count, startInstance = (uint)start };
        }

        void Send(Material skin, MaterialPropertyBlock look, Mesh mesh, int first)
        {
            if (commandCount > first) batches.Add((skin, look, mesh, first, commandCount - first));
        }

        public void Replant()
        {
            version++;
            farVersion++;
            cursor = 0;
            farCursor = 0;
        }

        void Submit(Vector3 eye)
        {
            if (commandCount == 0) return;
            if (commands == null || commands.count < commandCount)
            {
                commands?.Dispose();
                commands = new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, orders.Length, GraphicsBuffer.IndirectDrawIndexedArgs.size);
            }
            commands.SetData(orders, 0, 0, commandCount);
            float span = (Mathf.Max(reach, farReach * farZoom) + farSize) * 2f;
            for (int i = 0; i < batches.Count; i++)
            {
                var look = new RenderParams(batches[i].skin) { layer = Layers.world, matProps = batches[i].look, worldBounds = new Bounds(eye, new Vector3(span, span, span)), shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, lightProbeUsage = LightProbeUsage.Off };
                Graphics.RenderMeshIndirect(look, batches[i].mesh, commands, batches[i].count, batches[i].first);
            }
        }

        static float Unit(int x, int z, uint salt)
        {
            uint h = (uint)x * 374761393u + (uint)z * 668265263u + salt * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            h *= 2654435769u;
            return ((h ^ (h >> 15)) & 0xffffff) / 16777216f;
        }
    }
}
