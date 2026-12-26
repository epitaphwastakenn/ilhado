using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(96)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public sealed partial class CavernLume : MonoBehaviour
    {
        struct Pool
        {
            public Vector3 position;
            public float radius;
            public float power;
            public int tone;
            public ResourceNode node;
            public int firstHalo;
            public int haloCount;
            public bool gone;
        }

        struct Halo
        {
            public Vector3 position;
            public float radius;
            public float power;
            public int tone;
        }

        const int side = 640;
        const int watchPerFrame = 80;
        const float strongest = 2.4f;
        const float leastCells = 1.25f;

        public static readonly Swatch[] tones = { Swatch.LumeCyan, Swatch.FungusGlow, Swatch.LumeBlue, Swatch.LumeViolet, Swatch.GeodePink, Swatch.LumeTeal, Swatch.LumeWhite, Swatch.TorchGlow, Swatch.GeodePurple, Swatch.VeilBlue, Swatch.LumeBlueDeep, Swatch.NadirRed };

        static readonly int mapId = Shader.PropertyToID("_LumeMap");
        static readonly int areaId = Shader.PropertyToID("_LumeArea");
        static readonly int moodId = Shader.PropertyToID("_LumeMood");
        static readonly int tonesId = Shader.PropertyToID("_LumeTones");

        public Vector2 glowGain = new Vector2(0.92f, 1.3f);
        public Vector2 poolGain = new Vector2(0.62f, 1.05f);

        readonly List<Pool> pools = new List<Pool>(4096);
        readonly List<Halo> halos = new List<Halo>(4096);
        readonly List<int> watched = new List<int>(4096);
        readonly List<int> bright = new List<int>(4096);
        readonly Color[] lights = new Color[tones.Length];
        Vector4[] field;
        ushort[] halves;
        Texture2D texture;
        TerrainGenerator terrain;
        AbismoFloraLibrary library;
        Vector4[] haloLooks = new Vector4[0];
        Mesh haloMesh;
        MeshRenderer haloRenderer;
        RectInt dirty;
        float extent;
        float clock;
        int cursor;
        bool cast;
        bool built;
        bool stale;
        bool haloStale;
        bool haloDimmed;

        public static CavernLume current { get; private set; }
        public int poolCount => pools.Count;
        public int haloCount => halos.Count;
        public bool isBuilt => built;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => current = null;

        public static CavernLume Raise(TerrainGenerator owner, Transform parent)
        {
            var holder = new GameObject("Lume") { layer = Layers.world };
            holder.transform.SetParent(parent, false);
            var lume = holder.AddComponent<CavernLume>();
            lume.terrain = owner;
            lume.extent = owner.mapWorldSize;
            return lume;
        }

        public static void Shine(Vector3 position, float radius, float power, Swatch tone, float halo = 0f)
        {
            if (current != null) current.Add(position, radius, power, ToneOf(tone), null, halo);
        }

        public static int ToneOf(Swatch swatch)
        {
            for (int i = 0; i < tones.Length; i++)
            {
                if (tones[i] == swatch) return i;
            }
            Color wanted = Palette.ColorOf(swatch);
            int best = 0;
            float least = float.MaxValue;
            for (int i = 0; i < tones.Length; i++)
            {
                Color tone = Palette.ColorOf(tones[i]);
                float gap = (tone.r - wanted.r) * (tone.r - wanted.r) + (tone.g - wanted.g) * (tone.g - wanted.g) + (tone.b - wanted.b) * (tone.b - wanted.b);
                if (gap >= least) continue;
                least = gap;
                best = i;
            }
            return best;
        }

        void Awake()
        {
            current = this;
            library = AbismoFloraLibrary.instance;
            var vectors = new Vector4[16];
            for (int i = 0; i < tones.Length; i++)
            {
                lights[i] = ((Color)Palette.ColorOf(tones[i])).linear;
                vectors[i] = lights[i];
            }
            Shader.SetGlobalVectorArray(tonesId, vectors);
            SetMood(0f);
        }

        void OnDestroy()
        {
            if (current != this) return;
            current = null;
            Shader.SetGlobalVector(areaId, Vector4.zero);
            if (texture != null) Destroy(texture);
            if (haloMesh != null) Destroy(haloMesh);
        }

        public void Add(LumeBody body, Matrix4x4 place, ResourceNode node)
        {
            if (body == null) return;
            float scale = place.MultiplyVector(Vector3.up).magnitude;
            Vector3 root = place.GetColumn(3);
            int first = halos.Count;
            for (int i = 0; i < body.halos.Length; i++)
            {
                LumeGlow glow = body.halos[i];
                halos.Add(new Halo { position = place.MultiplyPoint3x4(glow.point), radius = glow.radius * scale, power = glow.power, tone = glow.tone });
            }
            var pool = new Pool { position = root, radius = body.pool.radius * scale, power = body.pool.power, tone = body.pool.tone, node = node, firstHalo = first, haloCount = halos.Count - first };
            Keep(pool);
            if (body.hums || body.puffs) Listen(body, root, scale);
        }

        void Add(Vector3 position, float radius, float power, int tone, ResourceNode node, float halo)
        {
            int first = halos.Count;
            if (halo > 0f) halos.Add(new Halo { position = position, radius = halo, power = power, tone = tone });
            var pool = new Pool { position = position, radius = radius, power = power, tone = tone, node = node, firstHalo = first, haloCount = halos.Count - first };
            Keep(pool);
        }

        void Keep(in Pool pool)
        {
            if (pool.node != null) watched.Add(pools.Count);
            if (pool.haloCount > 0) bright.Add(pools.Count);
            haloStale |= pool.haloCount > 0;
            pools.Add(pool);
            if (cast) Splat(pool, 1f);
        }

        public void Clear()
        {
            for (int i = 0; cast && i < pools.Count; i++)
            {
                if (!pools[i].gone) Splat(pools[i], -1f);
            }
            pools.Clear();
            halos.Clear();
            watched.Clear();
            bright.Clear();
            Hush();
            cursor = 0;
            for (int i = 0; i < nearest.Length; i++) nearest[i] = -1;
            for (int i = 0; i < lamps.Length; i++) lamps[i].halo = -1;
            mothCount = 0;
            haloStale = true;
        }

        void LateUpdate()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || terrain == null || !terrain.isGenerated) return;
            if (!built) BuildField();
            clock += Time.deltaTime;
            SetMood(Game.dayNight != null ? Game.dayNight.nightBlend : 0f);
            Watch();
            if (stale) Upload();
            if (haloStale) WeaveHalos();
            else if (haloDimmed) haloMesh.SetUVs(1, haloLooks);
            haloDimmed = false;
            Glimmer();
        }

        void SetMood(float night)
        {
            float moving = GraphicsOptions.Look(GraphicsOptions.plants) > 0 ? 1f : 0f;
            Shader.SetGlobalVector(moodId, new Vector4(Mathf.Lerp(glowGain.x, glowGain.y, night), Mathf.Lerp(poolGain.x, poolGain.y, night), clock % 5000f, moving));
        }

        public void Cast()
        {
            if (cast) return;
            field = new Vector4[side * side];
            halves = new ushort[side * side * 4];
            float cell = extent / side;
            float origin = -extent * 0.5f;
            Vector4[] target = field;
            TerrainGenerator ground = terrain;
            System.Threading.Tasks.Parallel.For(0, side, j =>
            {
                for (int i = 0; i < side; i++) target[j * side + i].w = ground.GetHeight(origin + (i + 0.5f) * cell, origin + (j + 0.5f) * cell);
            });
            for (int i = 0; i < pools.Count; i++) Splat(pools[i], 1f);
            Convert(new RectInt(0, 0, side, side));
            stale = false;
            cast = true;
        }

        void BuildField()
        {
            Cast();
            built = true;
            float origin = -extent * 0.5f;
            texture = new Texture2D(side, side, GraphicsFormat.R16G16B16A16_SFloat, TextureCreationFlags.None) { name = "Lume", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            Shader.SetGlobalTexture(mapId, texture);
            Shader.SetGlobalVector(areaId, new Vector4(origin, origin, 1f / extent, 1f));
            stale = haloStale = true;
        }

        void Splat(in Pool pool, float sign)
        {
            if (pool.radius <= 0.1f || pool.power <= 0f) return;
            float cell = extent / side;
            float origin = -extent * 0.5f;
            float radius = Mathf.Max(pool.radius, cell * leastCells);
            float thin = pool.radius / radius;
            int minI = Mathf.Clamp(Mathf.FloorToInt((pool.position.x - radius - origin) / cell), 0, side - 1);
            int maxI = Mathf.Clamp(Mathf.CeilToInt((pool.position.x + radius - origin) / cell), 0, side - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((pool.position.z - radius - origin) / cell), 0, side - 1);
            int maxJ = Mathf.Clamp(Mathf.CeilToInt((pool.position.z + radius - origin) / cell), 0, side - 1);
            Color light = lights[pool.tone] * (pool.power * sign * thin * thin);
            float square = radius * radius;
            Soil(minI, minJ, maxI, maxJ);
            for (int j = minJ; j <= maxJ; j++)
            {
                float dz = origin + (j + 0.5f) * cell - pool.position.z;
                for (int i = minI; i <= maxI; i++)
                {
                    float dx = origin + (i + 0.5f) * cell - pool.position.x;
                    float share = 1f - (dx * dx + dz * dz) / square;
                    if (share <= 0f) continue;
                    int index = j * side + i;
                    float step = Mathf.Abs(field[index].w - pool.position.y) / radius;
                    share *= share * Mathf.Clamp01(1.35f - step * 1.2f);
                    if (share <= 0f) continue;
                    field[index].x += light.r * share;
                    field[index].y += light.g * share;
                    field[index].z += light.b * share;
                }
            }
        }

        void Soil(int minI, int minJ, int maxI, int maxJ)
        {
            var spot = new RectInt(minI, minJ, maxI - minI + 1, maxJ - minJ + 1);
            if (stale) spot.SetMinMax(Vector2Int.Min(spot.min, dirty.min), Vector2Int.Max(spot.max, dirty.max));
            dirty = spot;
            stale = true;
        }

        void Upload()
        {
            stale = false;
            Convert(dirty);
            texture.SetPixelData(halves, 0);
            texture.Apply(false, false);
            dirty = default;
        }

        void Convert(RectInt area)
        {
            ushort[] data = halves;
            for (int j = area.yMin; j < area.yMax; j++)
            {
                for (int i = j * side + area.xMin; i < j * side + area.xMax; i++)
                {
                    Vector4 spot = field[i];
                    float most = Mathf.Max(spot.x, Mathf.Max(spot.y, spot.z));
                    float tame = most > 1f ? (1f + (strongest - 1f) * (1f - Mathf.Exp((1f - most) / (strongest - 1f)))) / most : 1f;
                    data[i * 4] = Mathf.FloatToHalf(Mathf.Max(0f, spot.x * tame));
                    data[i * 4 + 1] = Mathf.FloatToHalf(Mathf.Max(0f, spot.y * tame));
                    data[i * 4 + 2] = Mathf.FloatToHalf(Mathf.Max(0f, spot.z * tame));
                    data[i * 4 + 3] = Mathf.FloatToHalf(spot.w);
                }
            }
        }

        void Watch()
        {
            int count = watched.Count;
            if (count == 0) return;
            for (int k = 0; k < watchPerFrame && k < count; k++)
            {
                cursor = (cursor + 1) % count;
                Pool pool = pools[watched[cursor]];
                if (pool.node == null) continue;
                bool gone = pool.node.isDepleted && pool.node.kind != ResourceKind.Berry || pool.node.isScorched;
                if (gone == pool.gone) continue;
                pool.gone = gone;
                pools[watched[cursor]] = pool;
                Splat(pool, gone ? -1f : 1f);
                Dim(pool);
            }
        }

        void Dim(in Pool pool)
        {
            if (haloStale || haloMesh == null) return;
            for (int h = pool.firstHalo; h < pool.firstHalo + pool.haloCount; h++)
            {
                for (int c = 0; c < 4; c++) haloLooks[h * 4 + c].y = pool.gone ? 0f : halos[h].power;
            }
            haloDimmed |= pool.haloCount > 0;
        }

        void WeaveHalos()
        {
            haloStale = false;
            if (library == null || library.halo == null) return;
            int count = halos.Count;
            var points = new Vector3[count * 4];
            var corners = new Vector2[count * 4];
            var looks = haloLooks = new Vector4[count * 4];
            var order = new int[count * 6];
            for (int p = 0; p < pools.Count; p++)
            {
                Pool pool = pools[p];
                for (int h = pool.firstHalo; h < pool.firstHalo + pool.haloCount; h++)
                {
                    Halo halo = halos[h];
                    var look = new Vector4(halo.radius, pool.gone ? 0f : halo.power, halo.tone, h * 1.7f % 6.28f);
                    for (int c = 0; c < 4; c++)
                    {
                        points[h * 4 + c] = halo.position;
                        corners[h * 4 + c] = new Vector2(c == 0 || c == 3 ? -1f : 1f, c < 2 ? -1f : 1f);
                        looks[h * 4 + c] = look;
                    }
                    order[h * 6] = h * 4;
                    order[h * 6 + 1] = h * 4 + 1;
                    order[h * 6 + 2] = h * 4 + 2;
                    order[h * 6 + 3] = h * 4;
                    order[h * 6 + 4] = h * 4 + 2;
                    order[h * 6 + 5] = h * 4 + 3;
                }
            }
            if (haloMesh == null)
            {
                haloMesh = new Mesh { name = "Halos", hideFlags = HideFlags.HideAndDontSave };
                gameObject.AddComponent<MeshFilter>().sharedMesh = haloMesh;
                haloRenderer = gameObject.AddComponent<MeshRenderer>();
                haloRenderer.sharedMaterial = library.halo;
                haloRenderer.shadowCastingMode = ShadowCastingMode.Off;
                haloRenderer.receiveShadows = false;
            }
            haloMesh.Clear();
            haloMesh.indexFormat = points.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            haloMesh.SetVertices(points);
            haloMesh.SetUVs(0, corners);
            haloMesh.SetUVs(1, looks);
            haloMesh.SetTriangles(order, 0, false);
            haloMesh.bounds = new Bounds(new Vector3(0f, 60f, 0f), new Vector3(extent, 400f, extent));
        }
    }
}
