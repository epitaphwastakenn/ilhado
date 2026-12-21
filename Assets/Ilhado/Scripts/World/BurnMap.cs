using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class BurnMap
    {
        public const int resolution = 2048;
        public const int tileTexels = 64;
        public const int tilesPerSide = resolution / tileTexels;

        static readonly int mapId = Shader.PropertyToID("_BurnMap");
        static readonly int areaId = Shader.PropertyToID("_BurnMapArea");

        readonly Color32[] buffer = new Color32[tileTexels * tileTexels];
        readonly float[] scorched = new float[tileTexels * tileTexels];
        readonly float[] heated = new float[tileTexels * tileTexels];
        readonly float[] melted = new float[tileTexels * tileTexels];
        readonly float[] bare = new float[tileTexels * tileTexels];
        Texture2D map;
        Texture2D staging;
        float origin;
        float texel;

        public float tileSize => texel * tileTexels;

        public void Begin(TerrainGenerator terrain)
        {
            Release();
            origin = terrain.groundOrigin;
            texel = terrain.mapWorldSize / resolution;
            map = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, true) { name = "MapaDeQueimadas", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            staging = new Texture2D(tileTexels, tileTexels, TextureFormat.RGBA32, false, true) { name = "BlocoDeQueimada" };
            var clear = new Color32[resolution * resolution];
            map.SetPixels32(clear);
            map.Apply(false, true);
            Shader.SetGlobalTexture(mapId, map);
            Shader.SetGlobalVector(areaId, new Vector4(origin, origin, 1f / terrain.mapWorldSize, 1f));
        }

        public void Release()
        {
            Shader.SetGlobalVector(areaId, Vector4.zero);
            if (map != null) Object.Destroy(map);
            if (staging != null) Object.Destroy(staging);
            map = null;
            staging = null;
        }

        public int TileAt(float x, float z)
        {
            int i = Mathf.FloorToInt((x - origin) / tileSize);
            int j = Mathf.FloorToInt((z - origin) / tileSize);
            return i < 0 || j < 0 || i >= tilesPerSide || j >= tilesPerSide ? -1 : j * tilesPerSide + i;
        }

        public void Touched(float x, float z, float radius, List<int> tiles)
        {
            int minI = Mathf.Max(0, Mathf.FloorToInt((x - radius - origin) / tileSize));
            int maxI = Mathf.Min(tilesPerSide - 1, Mathf.FloorToInt((x + radius - origin) / tileSize));
            int minJ = Mathf.Max(0, Mathf.FloorToInt((z - radius - origin) / tileSize));
            int maxJ = Mathf.Min(tilesPerSide - 1, Mathf.FloorToInt((z + radius - origin) / tileSize));
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++) tiles.Add(j * tilesPerSide + i);
            }
        }

        public static float Reach(GroundBurn burn) => burn.radius * 1.75f + 1.2f;

        public void Paint(int tile, List<GroundBurn> burns, float now)
        {
            if (map == null) return;
            int left = tile % tilesPerSide * tileTexels;
            int bottom = tile / tilesPerSide * tileTexels;
            System.Array.Clear(scorched, 0, scorched.Length);
            System.Array.Clear(heated, 0, heated.Length);
            System.Array.Clear(melted, 0, melted.Length);
            System.Array.Clear(bare, 0, bare.Length);
            for (int b = 0; b < burns.Count; b++) Splat(burns[b], left, bottom, now);
            for (int i = 0; i < buffer.Length; i++) buffer[i] = new Color32(Level(scorched[i]), Level(heated[i]), Level(melted[i]), Level(bare[i]));
            staging.SetPixelData(buffer, 0);
            staging.Apply(false, false);
            Graphics.CopyTexture(staging, 0, 0, 0, 0, tileTexels, tileTexels, map, 0, 0, left, bottom);
        }

        static byte Level(float value) => value <= 0f ? (byte)0 : value >= 1f ? (byte)255 : (byte)(value * 255f);

        void Splat(GroundBurn burn, int left, int bottom, float now)
        {
            float age = now - burn.time;
            if (age < 0f) return;
            float reach = Reach(burn);
            int minX = Mathf.Clamp(Mathf.FloorToInt((burn.x - reach - origin) / texel) - left, 0, tileTexels);
            int maxX = Mathf.Clamp(Mathf.CeilToInt((burn.x + reach - origin) / texel) - left, 0, tileTexels);
            int minZ = Mathf.Clamp(Mathf.FloorToInt((burn.z - reach - origin) / texel) - bottom, 0, tileTexels);
            int maxZ = Mathf.Clamp(Mathf.CeilToInt((burn.z + reach - origin) / texel) - bottom, 0, tileTexels);
            if (minX >= maxX || minZ >= maxZ) return;
            float radius = Mathf.Max(0.3f, burn.radius) * BurnTiming.Growth(burn.kind, age);
            bool scorch = burn.kind == BurnKind.Scorch;
            bool fuel = burn.kind == BurnKind.Fuel;
            bool melt = burn.kind == BurnKind.Melt;
            float flames = BurnTiming.Flames(burn.kind);
            float black = melt ? 0f : fuel ? 0.72f : 1f;
            float charred = black * (1f - Mathf.Clamp01((age - BurnTiming.charHold * (fuel ? 0.35f : 1f)) / ((BurnTiming.charGone - BurnTiming.charHold) * (fuel ? 0.5f : 1f))));
            float thawed = 1f - Mathf.Clamp01((age - BurnTiming.meltHold) / (BurnTiming.meltGone - BurnTiming.meltHold));
            float stripped = fuel || melt ? 0f : 1f - Mathf.Clamp01((age - BurnTiming.plantHold) / (BurnTiming.plantBack - BurnTiming.plantHold));
            float fire = scorch ? 0.85f * Mathf.Exp(-age / 3.2f) : flames <= 0f ? 0f : Mathf.Clamp01(age / 0.6f) * (age < flames ? 1f : Mathf.Exp(-(age - flames) / 9f));
            float seedX = burn.x * 0.37f + burn.time;
            float seedZ = burn.z * 0.41f - burn.time;
            for (int j = minZ; j < maxZ; j++)
            {
                float z = origin + (bottom + j + 0.5f) * texel;
                float dz = z - burn.z;
                for (int i = minX; i < maxX; i++)
                {
                    float x = origin + (left + i + 0.5f) * texel;
                    float dx = x - burn.x;
                    float distance = Mathf.Sqrt(dx * dx + dz * dz);
                    if (distance > reach) continue;
                    float wobble = 0.82f + 0.4f * Mathf.PerlinNoise(x * 0.42f + seedX, z * 0.42f + seedZ);
                    float r = radius * wobble;
                    float value = Mathf.Clamp01(1f - (distance - r * 0.5f) / Mathf.Max(0.35f, r * 0.75f));
                    int k = j * tileTexels + i;
                    float dark = value * charred;
                    if (dark > scorched[k]) scorched[k] = dark;
                    float front = Mathf.Clamp01(1.25f - Mathf.Abs(distance - r * 0.8f) / Mathf.Max(0.5f, r * 0.9f));
                    float hot = Mathf.Min(value * 1.6f, 1f) * fire * (scorch ? value : 0.45f + 0.55f * front);
                    if (hot > heated[k]) heated[k] = hot;
                    float wide = Mathf.Clamp01(1f - (distance - r * 0.85f) / Mathf.Max(0.5f, r * 0.8f)) * thawed;
                    if (wide > melted[k]) melted[k] = wide;
                    float gone = value * 1.15f * stripped * (scorch ? 1f : Mathf.Clamp01((age - 0.8f) / 2.5f));
                    if (gone > bare[k]) bare[k] = gone;
                }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Shader.SetGlobalVector(areaId, Vector4.zero);
    }
}
