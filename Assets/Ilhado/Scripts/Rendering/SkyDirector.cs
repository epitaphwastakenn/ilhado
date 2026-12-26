using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(70)]
    [DisallowMultipleComponent]
    public class SkyDirector : MonoBehaviour
    {
        struct Cloud
        {
            public Vector2 seat;
            public float height;
            public float size;
            public float tall;
            public float turn;
            public float rank;
            public int shape;
        }

        const int cloudCount = 60;
        const float field = 2300f;
        const float full = 900f;
        const float gone = 1150f;
        const float low = 190f;
        const float high = 330f;
        const float moonCycle = Mathf.PI * 2f;
        const float lampSwap = 0.3196f;

        static readonly Color moonTint = new Color(0.26f, 0.37f, 0.95f, 1f);
        static readonly int sunId = Shader.PropertyToID("_SkySun");
        static readonly int moonId = Shader.PropertyToID("_SkyMoon");
        static readonly int moodId = Shader.PropertyToID("_SkyMood");
        static readonly int driftId = Shader.PropertyToID("_SkyDrift");
        static readonly int horizonId = Shader.PropertyToID("_SkyHorizon");
        static readonly int duskId = Shader.PropertyToID("_SkyDusk");
        static readonly int glowId = Shader.PropertyToID("_SkyGlow");
        static readonly int litId = Shader.PropertyToID("_CloudLit");
        static readonly int shadeId = Shader.PropertyToID("_CloudShade");
        static readonly int cloudLookId = Shader.PropertyToID("_CloudLook");
        static readonly int wispLookId = Shader.PropertyToID("_SkyWispLook");
        static readonly int starLookId = Shader.PropertyToID("_SkyStarLook");
        static readonly int sunLookId = Shader.PropertyToID("_SkySunLook");
        static readonly int duskLookId = Shader.PropertyToID("_SkyDuskLook");
        static readonly int moonLookId = Shader.PropertyToID("_SkyMoonLook");
        static readonly int leafLookId = Shader.PropertyToID("_LeafLook");

        public float hazeSharpness = 13f;
        public float duskHazeSharpness = 12f;
        public Vector4 wispLook = new Vector4(0.5f, 0.92f, 0.62f, 0.22f);
        public Vector4 starLook = new Vector4(0.9958f, 1f, 0.16f, 0.052f);
        public Vector4 sunLook = new Vector4(0.6f, 0.1f, 0.028f, 9f);
        public Vector4 duskLook = new Vector4(1.1f, 0.58f, 0.3f, 0.62f);
        public Vector4 moonLook = new Vector4(1.5f, 1f, 0.047f, 0.86f);
        public Vector4 cloudLook = new Vector4(0.4f, 0.08f, 0.55f, 1.34f);
        public Vector4 cloudShade = new Vector4(0.95f, 0.62f, 0.36f, 0.66f);
        public Vector4 cloudHaze = new Vector4(10f, 7f, 1f, 1f);
        public Vector2 cloudNear = new Vector2(170f, 420f);
        public Vector2 cloudGrow = new Vector2(0.8f, 1.5f);
        public Vector2 menuRise = new Vector2(0f, 0.045f);
        public Vector4 leafLook = new Vector4(0.1f, 0.42f, 2.6f, 0f);
        public Vector3 coverByBiome = new Vector3(0.56f, 0.62f, 0.24f);

        readonly Cloud[] clouds = new Cloud[cloudCount];
        Matrix4x4[][] poses = new Matrix4x4[0][];
        int[] counts = new int[0];
        SceneryLibrary library;
        Vector2 drift;
        float cover = 0.5f;
        bool covered;

        public float cloudCover => cover;
        static bool aloft => Game.localPlayer == null && (MenuStage.current == null || MenuStage.current.isAloft);

        void Awake()
        {
            library = SceneryLibrary.instance;
            var random = new System.Random(4127);
            for (int i = 0; i < clouds.Length; i++)
            {
                float width = Mathf.Lerp(70f, 190f, Mathf.Pow((float)random.NextDouble(), 1.4f));
                clouds[i] = new Cloud { seat = new Vector2((float)random.NextDouble(), (float)random.NextDouble()) * field, height = Mathf.Lerp(low, high, (float)random.NextDouble()), size = width, tall = Mathf.Lerp(0.82f, 1.3f, (float)random.NextDouble()), turn = (float)random.NextDouble() * 360f, rank = (i + 0.5f) / clouds.Length, shape = i };
            }
            if (library == null || library.clouds.Length == 0) return;
            poses = new Matrix4x4[library.clouds.Length][];
            counts = new int[library.clouds.Length];
            for (int i = 0; i < poses.Length; i++) poses[i] = new Matrix4x4[cloudCount];
        }

        void LateUpdate()
        {
            FireWind.Upload();
            DayNightCycle cycle = Game.dayNight;
            if (cycle == null || cycle.sun == null) return;
            int level = GraphicsOptions.Look(GraphicsOptions.sky);
            Shader.SetGlobalVector(moodId, new Vector4(0f, 0f, 0f, level));
            Shader.SetGlobalVector(leafLookId, leafLook);
            if (level == 0) return;
            Shader.SetGlobalVector(wispLookId, wispLook);
            Shader.SetGlobalVector(starLookId, starLook);
            Shader.SetGlobalVector(sunLookId, sunLook);
            Shader.SetGlobalVector(duskLookId, duskLook);
            Shader.SetGlobalVector(moonLookId, moonLook);
            float night = cycle.nightBlend;
            float dark = 1f - Mathf.Pow(1f - night, 1.8f);
            Color day = cycle.sun.color.linear;
            Vector3 toLamp = -cycle.sun.transform.forward;
            bool moon = night >= 0.5f;
            Vector3 toSun = moon ? new Vector3(-toLamp.x, -0.35f, -toLamp.z).normalized : toLamp;
            float rise = Mathf.Clamp01(night * 2f - 1f);
            float warmth = moon ? 0f : (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.46f, toSun.y))) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.5f, night)));
            float shine = moon ? 0f : 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 0.45f, night));
            cover = Mathf.MoveTowards(cover, Cover(), covered ? Time.deltaTime * Mathf.Lerp(0.04f, 0.6f, Mathf.Max(WeatherLook.thick, WeatherLook.cover * 0.2f)) : 1f);
            covered = true;
            Vector3 wind = FireWind.now;
            drift += new Vector2(wind.x, wind.z).normalized * (Time.deltaTime * 2.4f);
            float veil = Weather.kind == WeatherKind.Clear || Weather.kind == WeatherKind.Heat ? 1f : 1f - Weather.intensity01 * 0.9f;
            Color fog = RenderSettings.fogColor.linear;
            int today = Game.world != null && Game.world.IsSpawned ? Mathf.Max(1, Game.world.day.Value) : 1;
            veil *= OrbitalSky.lamps * (1f - BorealSky.gloom * 0.92f);
            float shown = cover * OrbitalSky.calm * BorealSky.opening * (1f - DeadzoneAtmosphere.veil);
            Shader.SetGlobalVector(sunId, Pack(toSun, shine * veil));
            Shader.SetGlobalVector(moonId, Pack(moon ? toLamp : Vector3.Slerp(toLamp, MoonAhead(cycle), Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(lampSwap, 0.5f, night))).normalized, rise * rise * veil));
            Shader.SetGlobalVector(moodId, new Vector4(dark, warmth, shown, level));
            Shader.SetGlobalVector(driftId, new Vector4(drift.x * 0.0011f, drift.y * 0.0011f, (today - 1) * moonCycle / Mathf.Max(1f, cycle.moonCycleDays), Time.time % 3600f));
            Shader.SetGlobalVector(horizonId, new Vector4(fog.r, fog.g, fog.b, Mathf.Lerp(hazeSharpness, duskHazeSharpness, warmth) * (aloft ? 1.2f : 1f - 0.6f * Twilight(night))));
            Shader.SetGlobalVector(duskId, Color.Lerp(day, new Color(1f, 0.32f, 0.1f), 0.45f));
            PushClouds(cycle, night, warmth, day, fog);
        }

        static float Twilight(float night) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 0.5f, night)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.8f, night)));

        static Vector3 MoonAhead(DayNightCycle cycle)
        {
            TerrainGenerator terrain = Game.terrain;
            float azimuth = terrain != null && terrain.map != null && terrain.map.colors != null ? terrain.map.colors.sunAzimuth : 0f;
            return Quaternion.Euler(cycle.moonElevation, azimuth + cycle.moonAzimuthOffset + (cycle.dayProgress < 0.5f ? 15f : -15f), 0f) * Vector3.back;
        }

        static Vector4 Pack(Vector3 direction, float w) => new Vector4(direction.x, direction.y, direction.z, w);

        float Cover()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.hasCeiling) return 0f;
            Biome biome = terrain != null && terrain.isGenerated ? terrain.biome : Biome.Island;
            float calm = biome == Biome.Desert ? coverByBiome.z : biome == Biome.Tundra ? coverByBiome.y : coverByBiome.x;
            float slow = Mathf.PerlinNoise((float)(FireWind.Clock() * 0.0031 % 1000.0), 5.3f) - 0.5f;
            calm = Mathf.Clamp(calm + slow * 0.34f, 0.12f, 0.8f);
            return Weather.kind == WeatherKind.Clear || Weather.kind == WeatherKind.Heat ? calm : Mathf.Lerp(calm, 0f, Mathf.Max(Weather.intensity01 * 1.6f, WeatherLook.cover * 1.25f));
        }

        void PushClouds(DayNightCycle cycle, float night, float warmth, Color day, Color fog)
        {
            Color sky = RenderSettings.ambientSkyColor.linear;
            float lamp = Mathf.Clamp01(cycle.sun.intensity);
            Color shade = Color.Lerp(sky, fog, cloudShade.z) * Mathf.Lerp(cloudShade.x, cloudShade.y, warmth);
            shade = Color.Lerp(shade, new Color(0.3f, 0.2f, 0.36f) * lamp, warmth * cloudShade.w);
            Color afterglow = shade * (1.15f * (1f - Mathf.SmoothStep(0f, 1f, night * 2f - 1f)));
            Color evening = Color.Lerp(Color.white, day, 0.35f + warmth * 0.65f) * Mathf.Lerp(0.16f, cloudLook.w, Mathf.Sqrt(lamp));
            Color lit = night >= 0.5f ? day * (0.036f + lamp * 1.2f) + afterglow : Color.Lerp(evening, moonTint * 0.036f + afterglow, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.5f, night)));
            float twilight = Twilight(night);
            float lull = 1f - 0.5f * twilight;
            shade *= lull;
            lit *= lull * Mathf.Lerp(0.24f, 1f, OrbitalSky.lamps) * Mathf.Lerp(1f, 0.09f, BorealSky.gloom);
            lit += BorealSky.shine;
            Shader.SetGlobalVector(litId, new Vector4(lit.r, lit.g, lit.b, 1f));
            Shader.SetGlobalVector(shadeId, new Vector4(shade.r, shade.g, shade.b, Mathf.Lerp(cloudHaze.x, cloudHaze.y, warmth) * (aloft ? 2.4f : 1f - 0.6f * twilight)));
            Shader.SetGlobalVector(cloudLookId, cloudLook);
            Shader.SetGlobalVector(glowId, new Vector4(lit.r, lit.g, lit.b, 1f) * 0.86f);
            if (poses.Length == 0 || library.cloud == null) return;
            Transform view = ViewPoint();
            if (view == null) return;
            Vector3 eye = view.position;
            float carried = Mathf.Max(0f, eye.y - 12f);
            bool menu = aloft;
            float shown = cover * OrbitalSky.calm * BorealSky.opening * (1f - DeadzoneAtmosphere.veil);
            for (int i = 0; i < counts.Length; i++) counts[i] = 0;
            for (int i = 0; i < clouds.Length; i++)
            {
                Cloud cloud = clouds[i];
                float grown = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(cloud.rank - 0.03f, cloud.rank + 0.05f, shown)) * Mathf.Clamp01(shown * 16f);
                if (grown <= 0.01f) continue;
                float x = Mathf.Repeat(cloud.seat.x + drift.x - eye.x + field * 0.5f, field) - field * 0.5f;
                float z = Mathf.Repeat(cloud.seat.y + drift.y - eye.z + field * 0.5f, field) - field * 0.5f;
                float away = Mathf.Sqrt(x * x + z * z);
                if (away > gone) continue;
                float leaving = Mathf.InverseLerp(full, gone, away);
                float scale = cloud.size * grown * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(cloudNear.x, cloudNear.y, away)) * Mathf.Lerp(cloudGrow.x, cloudGrow.y, away / gone) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1f, leaving)));
                if (scale < 6f) continue;
                float lift = carried + Mathf.Lerp(cloud.height * Mathf.Lerp(1f, 0.42f, Mathf.InverseLerp(260f, gone, away)), away * 0.03f, Mathf.SmoothStep(0f, 1f, leaving));
                if (menu) lift = eye.y + away * Mathf.Lerp(menuRise.x, menuRise.y, Mathf.Repeat(cloud.turn * 0.618f, 1f));
                int shape = cloud.shape % poses.Length;
                poses[shape][counts[shape]++] = Matrix4x4.TRS(new Vector3(eye.x + x, lift, eye.z + z), Quaternion.Euler(0f, cloud.turn, 0f), new Vector3(scale * cloudHaze.z, scale * cloud.tall * cloudHaze.w, scale * cloudHaze.z * 0.8f));
            }
            var look = new RenderParams(library.cloud) { layer = Layers.world, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false, lightProbeUsage = LightProbeUsage.Off, worldBounds = new Bounds(new Vector3(eye.x, carried + 200f, eye.z), new Vector3(2600f, 900f, 2600f)) };
            for (int i = 0; i < poses.Length; i++)
            {
                if (counts[i] > 0) Graphics.RenderMeshInstanced(look, library.clouds[i], 0, poses[i], counts[i]);
            }
        }

        static Transform ViewPoint()
        {
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : Camera.main;
            return view != null ? view.transform : null;
        }
    }
}
