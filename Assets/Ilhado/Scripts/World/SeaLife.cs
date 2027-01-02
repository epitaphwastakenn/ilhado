using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(90)]
    [DisallowMultipleComponent]
    public partial class SeaLife : MonoBehaviour
    {
        const float chunkSize = 14f;
        const int cells = 14;
        const int ring = 3;
        const int batch = 500;
        const int chunksPerFrame = 3;
        const float inland = 62f;
        const float ceiling = 70f;
        const float shallowest = 0.7f;

        static readonly int reachId = Shader.PropertyToID("_SeaLifeReach");

        public SeaLifeSet[] sets = new SeaLifeSet[0];
        public float fadeStart = 29f;
        public float fadeEnd = 40f;
        public float reefShare = 0.57f;
        public float meadowShare = 0.52f;
        public float sandDensity = 0.028f;
        public bool cullByView = true;

        sealed class Chunk
        {
            public int x;
            public int z;
            public int count;
            public Bounds bounds;
            public readonly byte[] kinds = new byte[cells * cells];
            public readonly Matrix4x4[] poses = new Matrix4x4[cells * cells];
        }

        readonly Dictionary<long, Chunk> chunks = new Dictionary<long, Chunk>();
        readonly Stack<Chunk> spare = new Stack<Chunk>();
        readonly List<long> stale = new List<long>();
        SeaLifeSet active;
        WaterMap builtFor;
        Matrix4x4[][] lists = new Matrix4x4[0][];
        RenderParams[] looks = new RenderParams[0];
        int[] counts = new int[0];
        readonly Plane[] viewPlanes = new Plane[6];
        int centerX;
        int centerZ;
        bool complete;

        public int plantCount { get; private set; }
        public int drawnCount { get; private set; }
        public int fishCount { get; private set; }
        public bool isSettled => complete;

        void LateUpdate()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !WaterSurface.isReady) return;
            PlayerAgent player = Game.localPlayer;
            if (player == null) return;
            if (builtFor != WaterSurface.map) Restart();
            if (active == null) return;
            Vector3 eye = player.transform.position;
            float shore = WaterSurface.map.Sample(eye.x, eye.z).shore;
            if (shore < -inland || eye.y > WaterSurface.level + ceiling)
            {
                plantCount = 0;
                fishCount = 0;
                return;
            }
            float share = GraphicsOptions.seaLifeShare;
            Shader.SetGlobalVector(reachId, new Vector4(fadeStart * share, fadeEnd * share, 0f, 0f));
            Gather(eye);
            Pack(cullByView && player.cameraRig != null ? player.cameraRig.worldCamera : null);
            Draw();
            Swim(eye, Time.deltaTime);
        }

        void Restart()
        {
            builtFor = WaterSurface.map;
            foreach (KeyValuePair<long, Chunk> pair in chunks) spare.Push(pair.Value);
            chunks.Clear();
            active = null;
            Biome biome = WaterSystem.instance != null && WaterSystem.instance.look != null ? WaterSystem.instance.look.biome : Biome.Island;
            for (int i = 0; i < sets.Length; i++)
            {
                if (sets[i].biome == biome) active = sets[i];
            }
            if (active == null) return;
            lists = new Matrix4x4[active.plants.Length][];
            counts = new int[active.plants.Length];
            looks = new RenderParams[active.plants.Length];
            for (int i = 0; i < lists.Length; i++)
            {
                lists[i] = new Matrix4x4[128];
                looks[i] = Style(active.plants[i].material);
            }
            RestartSchools();
            complete = false;
        }

        static RenderParams Style(Material material)
        {
            return new RenderParams(material) { layer = Layers.world, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false, lightProbeUsage = LightProbeUsage.Off, worldBounds = new Bounds(Vector3.zero, new Vector3(4000f, 200f, 4000f)) };
        }

        static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

        void Gather(Vector3 eye)
        {
            int x = Mathf.FloorToInt(eye.x / chunkSize);
            int z = Mathf.FloorToInt(eye.z / chunkSize);
            if (x != centerX || z != centerZ)
            {
                centerX = x;
                centerZ = z;
                complete = false;
                Forget();
            }
            if (complete) return;
            int budget = chunksPerFrame;
            for (int r = 0; r <= ring; r++)
            {
                for (int dz = -r; dz <= r; dz++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz)) != r || dx * dx + dz * dz > ring * ring + 2) continue;
                        long key = Key(x + dx, z + dz);
                        if (chunks.ContainsKey(key)) continue;
                        if (budget-- <= 0) return;
                        Chunk chunk = spare.Count > 0 ? spare.Pop() : new Chunk();
                        chunk.x = x + dx;
                        chunk.z = z + dz;
                        Fill(chunk);
                        chunks[key] = chunk;
                    }
                }
            }
            complete = true;
        }

        void Forget()
        {
            stale.Clear();
            foreach (KeyValuePair<long, Chunk> pair in chunks)
            {
                if (Mathf.Abs(pair.Value.x - centerX) > ring + 1 || Mathf.Abs(pair.Value.z - centerZ) > ring + 1) stale.Add(pair.Key);
            }
            for (int i = 0; i < stale.Count; i++)
            {
                spare.Push(chunks[stale[i]]);
                chunks.Remove(stale[i]);
            }
        }

        void Fill(Chunk chunk)
        {
            chunk.count = 0;
            float bottom = float.MaxValue;
            TerrainGenerator terrain = Game.terrain;
            WaterMap map = WaterSurface.map;
            const float cell = chunkSize / cells;
            OceanShape ocean = terrain.ocean;
            float limit = terrain.reachRadius + 40f;
            for (int j = 0; j < cells; j++)
            {
                for (int i = 0; i < cells; i++)
                {
                    int gx = chunk.x * cells + i;
                    int gz = chunk.z * cells + j;
                    float x = (gx + 0.1f + Unit(gx, gz, 1) * 0.8f) * cell;
                    float z = (gz + 0.1f + Unit(gx, gz, 2) * 0.8f) * cell;
                    if (x * x + z * z > limit * limit) continue;
                    float ground = terrain.GetHeight(x, z);
                    float depth = terrain.seaLevel - ground;
                    if (depth < shallowest) continue;
                    bool fresh = WaterSystem.FreshAt(map.Sample(x, z).open) > 0.5f;
                    float reef = Noise(x * 0.075f, z * 0.075f, 31);
                    float meadow = Noise(x * 0.058f, z * 0.058f, 47);
                    if (ocean != null && terrain.InOcean(x, z))
                    {
                        float coral = ocean.ShareOf(SeaSpotKind.Reef, x, z);
                        float forest = ocean.ShareOf(SeaSpotKind.Kelp, x, z);
                        reef = forest > 0.3f ? 0f : Mathf.Lerp(reef - 0.06f, 0.5f + reef * 0.45f, coral);
                        meadow = Mathf.Lerp(meadow, 0.62f + meadow * 0.3f, forest);
                    }
                    SeaHabitat habitat = SeaHabitat.Sand;
                    float density = sandDensity;
                    float middle = 0f;
                    if (reef > reefShare)
                    {
                        habitat = SeaHabitat.Reef;
                        middle = Mathf.Clamp01((reef - reefShare) / 0.16f);
                        float clump = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Noise(x * 0.4f, z * 0.4f, 71) - 0.42f) / 0.2f));
                        density = Mathf.Lerp(0.05f, Mathf.Lerp(0.5f, 0.95f, middle), clump);
                        middle *= clump;
                    }
                    else if (meadow > meadowShare)
                    {
                        habitat = SeaHabitat.Meadow;
                        middle = Mathf.Clamp01((meadow - meadowShare) / 0.18f);
                        density = Mathf.Lerp(0.16f, 0.6f, middle);
                    }
                    if (Unit(gx, gz, 3) > density) continue;
                    int kind = Choose(habitat, ocean != null && depth < 24f ? Mathf.Min(depth, 12f) : depth, fresh, x, z, Unit(gx, gz, 4));
                    if (kind < 0) continue;
                    Plant(chunk, kind, new Vector3(x, ground, z), depth, middle, gx, gz);
                    bottom = Mathf.Min(bottom, ground);
                }
            }
            float top = terrain.seaLevel;
            if (chunk.count > 0) chunk.bounds = new Bounds(new Vector3((chunk.x + 0.5f) * chunkSize, (bottom + top) * 0.5f, (chunk.z + 0.5f) * chunkSize), new Vector3(chunkSize + 3f, top - bottom + 1f, chunkSize + 3f));
        }

        int Choose(SeaHabitat habitat, float depth, bool fresh, float x, float z, float roll)
        {
            SeaPlantKind[] plants = active.plants;
            float total = 0f;
            for (int i = 0; i < plants.Length; i++)
            {
                if (Suits(plants[i], habitat, depth, fresh)) total += plants[i].share;
            }
            if (total <= 0f) return -1;
            float patch = Noise(x * 0.17f, z * 0.17f, 59) * 2.3f + roll * 0.34f;
            float pick = (patch - Mathf.Floor(patch)) * total;
            for (int i = 0; i < plants.Length; i++)
            {
                if (!Suits(plants[i], habitat, depth, fresh)) continue;
                pick -= plants[i].share;
                if (pick <= 0f) return i;
            }
            return -1;
        }

        static bool Suits(SeaPlantKind plant, SeaHabitat habitat, float depth, bool fresh) => plant.habitat == habitat && plant.fresh == fresh && depth >= plant.depth.x && depth <= plant.depth.y;

        void Plant(
            Chunk chunk,
            int index,
            Vector3 position,
            float depth,
            float middle,
            int gx,
            int gz
        )
        {
            SeaPlantKind plant = active.plants[index];
            float roll = Unit(gx, gz, 5);
            float scale = Mathf.Lerp(plant.scale.x, plant.scale.y, roll * Mathf.Lerp(0.55f, 1f, middle));
            TerrainGenerator terrain = Game.terrain;
            if (terrain.hasOcean && plant.habitat == SeaHabitat.Meadow && plant.tall > 0.9f && terrain.InOcean(position.x, position.z)) scale *= 1f + 1.9f * terrain.ocean.ShareOf(SeaSpotKind.Kelp, position.x, position.z);
            float room = depth - 0.4f;
            if (plant.tall * scale > room) scale = room / plant.tall;
            if (scale < plant.scale.x * 0.55f) return;
            Quaternion rotation = Quaternion.Euler(0f, Unit(gx, gz, 6) * 360f, 0f);
            if (plant.tilt > 0f) rotation = Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, Slope(position), plant.tilt)) * rotation;
            position.y -= plant.bury * scale;
            chunk.kinds[chunk.count] = (byte)index;
            chunk.poses[chunk.count] = Matrix4x4.TRS(position, rotation, new Vector3(scale, scale, scale));
            chunk.count++;
        }

        static Vector3 Slope(Vector3 position)
        {
            const float probe = 0.6f;
            TerrainGenerator terrain = Game.terrain;
            float dx = terrain.GetHeight(position.x + probe, position.z) - terrain.GetHeight(position.x - probe, position.z);
            float dz = terrain.GetHeight(position.x, position.z + probe) - terrain.GetHeight(position.x, position.z - probe);
            return new Vector3(-dx, probe * 2f, -dz).normalized;
        }

        void Pack(Camera view)
        {
            if (view != null) GeometryUtility.CalculateFrustumPlanes(view, viewPlanes);
            for (int i = 0; i < counts.Length; i++) counts[i] = 0;
            int around = 0;
            int drawn = 0;
            float reach = fadeEnd * GraphicsOptions.seaLifeShare + 1f;
            foreach (KeyValuePair<long, Chunk> pair in chunks)
            {
                Chunk chunk = pair.Value;
                around += chunk.count;
                if (chunk.count == 0 || view != null && (!GeometryUtility.TestPlanesAABB(viewPlanes, chunk.bounds) || chunk.bounds.SqrDistance(view.transform.position) > reach * reach)) continue;
                drawn += chunk.count;
                for (int i = 0; i < chunk.count; i++)
                {
                    int kind = chunk.kinds[i];
                    int slot = counts[kind]++;
                    if (slot >= lists[kind].Length) System.Array.Resize(ref lists[kind], lists[kind].Length * 2);
                    lists[kind][slot] = chunk.poses[i];
                }
            }
            plantCount = around;
            drawnCount = drawn;
        }

        void Draw()
        {
            for (int kind = 0; kind < counts.Length; kind++) DrawAll(in looks[kind], active.plants[kind].mesh, lists[kind], counts[kind]);
        }

        static void DrawAll(in RenderParams look, Mesh mesh, Matrix4x4[] poses, int count)
        {
            if (mesh == null || look.material == null) return;
            for (int start = 0; start < count; start += batch) Graphics.RenderMeshInstanced(look, mesh, 0, poses, Mathf.Min(batch, count - start), start);
        }

        static float Unit(int x, int z, uint salt) => (Mix(x, z, salt) & 0xffffff) / 16777216f;

        static uint Mix(int x, int z, uint salt)
        {
            uint h = (uint)x * 374761393u + (uint)z * 668265263u + salt * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            h *= 2654435769u;
            return h ^ (h >> 15);
        }

        internal static float Noise(float x, float z, uint salt)
        {
            int ix = Mathf.FloorToInt(x);
            int iz = Mathf.FloorToInt(z);
            float fx = x - ix;
            float fz = z - iz;
            fx = fx * fx * (3f - 2f * fx);
            fz = fz * fz * (3f - 2f * fz);
            float low = Mathf.Lerp(Unit(ix, iz, salt), Unit(ix + 1, iz, salt), fx);
            float high = Mathf.Lerp(Unit(ix, iz + 1, salt), Unit(ix + 1, iz + 1, salt), fx);
            return Mathf.Lerp(low, high, fz);
        }
    }
}
