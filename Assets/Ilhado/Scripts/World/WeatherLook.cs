using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class WeatherLook
    {
        public struct Tone
        {
            public Color fog;
            public float density;
            public float sun;
            public Color sunTint;
            public float shadow;
            public float ambient;
            public Color ambientTint;
            public float grey;
            public Color low;
            public Color high;
            public float clouds;
            public float dark;
            public float bright;
            public float haze;
            public float exposure;
            public float contrast;
            public float saturation;
            public float temperature;
        }

        static readonly int lowId = Shader.PropertyToID("_WxSkyLow");
        static readonly int highId = Shader.PropertyToID("_WxSkyHigh");
        static readonly int shapeId = Shader.PropertyToID("_WxSkyShape");
        static readonly int toneId = Shader.PropertyToID("_WxSkyTone");
        static readonly int flashId = Shader.PropertyToID("_WxFlash");
        static readonly int airId = Shader.PropertyToID("_WxAir");
        static readonly int airTintId = Shader.PropertyToID("_WxAirTint");
        static readonly Color flashTint = new Color(0.62f, 0.76f, 1f, 1f);

        const float nightLevel = 0.0105f;
        const float nightGlow = 1.7f;
        const float nightAmbient = 1.75f;
        const float nightMoon = 0.8f;

        public static readonly Tone[] tones =
        {
            new Tone { fog = Color.white, sun = 1f, sunTint = Color.white, shadow = 1f, ambient = 1f, ambientTint = Color.white, low = Color.white, high = Color.white },
            new Tone { fog = new Color(0.62f, 0.67f, 0.71f), density = 0.0062f, sun = 0.34f, sunTint = new Color(0.9f, 0.96f, 1f), shadow = 0.6f, ambient = 0.86f, ambientTint = new Color(0.92f, 0.98f, 1.06f), grey = 0.6f, low = new Color(0.66f, 0.71f, 0.74f), high = new Color(0.4f, 0.45f, 0.51f), clouds = 1f, dark = 0.62f, bright = 0.62f, haze = 9f, exposure = -0.03f, contrast = 2f, saturation = -9f, temperature = -7f },
            new Tone { fog = new Color(0.46f, 0.515f, 0.53f), density = 0.0085f, sun = 0.13f, sunTint = new Color(0.82f, 0.94f, 1f), shadow = 0.5f, ambient = 0.6f, ambientTint = new Color(0.86f, 0.98f, 1.08f), grey = 0.7f, low = new Color(0.6f, 0.65f, 0.64f), high = new Color(0.19f, 0.22f, 0.27f), clouds = 1f, dark = 0.5f, bright = 0.5f, haze = 7f, exposure = 0f, contrast = 5f, saturation = -12f, temperature = -9f },
            new Tone { fog = new Color(0.82f, 0.87f, 0.93f), density = 0.0085f, sun = 0.45f, sunTint = new Color(0.97f, 0.98f, 1f), shadow = 0.6f, ambient = 0.94f, ambientTint = new Color(0.98f, 1f, 1.04f), grey = 0.5f, low = new Color(0.83f, 0.88f, 0.93f), high = new Color(0.63f, 0.69f, 0.77f), clouds = 1f, dark = 0.86f, bright = 0.8f, haze = 14f, exposure = -0.05f, contrast = 0f, saturation = -8f, temperature = -5f },
            new Tone { fog = new Color(0.78f, 0.84f, 0.91f), density = 0.03f, sun = 0.16f, sunTint = new Color(0.9f, 0.95f, 1f), shadow = 0.35f, ambient = 0.86f, ambientTint = new Color(0.93f, 0.99f, 1.08f), grey = 0.7f, low = new Color(0.78f, 0.84f, 0.91f), high = new Color(0.52f, 0.59f, 0.68f), clouds = 1f, dark = 0.8f, bright = 0.7f, haze = 24f, exposure = -0.08f, contrast = -2f, saturation = -16f, temperature = -12f },
            new Tone { fog = new Color(0.76f, 0.5f, 0.27f), density = 0.031f, sun = 0.22f, sunTint = new Color(1f, 0.72f, 0.42f), shadow = 0.4f, ambient = 0.72f, ambientTint = new Color(1.16f, 0.88f, 0.58f), grey = 0.75f, low = new Color(0.76f, 0.5f, 0.27f), high = new Color(0.54f, 0.3f, 0.14f), clouds = 1f, dark = 0.8f, bright = 0.7f, haze = 24f, exposure = 0f, contrast = 0f, saturation = -2f, temperature = 10f },
            new Tone { fog = new Color(0.99f, 0.9f, 0.74f), density = 0.0012f, sun = 1.22f, sunTint = new Color(1f, 0.95f, 0.8f), shadow = 1f, ambient = 1.06f, ambientTint = new Color(1.05f, 1f, 0.9f), grey = 0.1f, low = new Color(1f, 0.93f, 0.8f), high = new Color(0.86f, 0.86f, 0.82f), clouds = 0f, dark = 1f, bright = 1f, haze = 12f, exposure = 0.2f, contrast = 6f, saturation = -6f, temperature = 17f },
            new Tone { fog = new Color(0.75f, 0.8f, 0.83f), density = 0.032f, sun = 0.3f, sunTint = new Color(1f, 0.98f, 0.94f), shadow = 0.4f, ambient = 0.92f, ambientTint = new Color(1f, 1f, 1.02f), grey = 0.6f, low = new Color(0.75f, 0.8f, 0.83f), high = new Color(0.8f, 0.84f, 0.87f), clouds = 0.4f, dark = 0.94f, bright = 0.9f, haze = 42f, exposure = -0.04f, contrast = -4f, saturation = -14f, temperature = -3f }
        };

        static readonly Tone ashTone = new Tone { fog = new Color(0.4f, 0.34f, 0.31f), density = 0.0022f, sun = 0.3f, sunTint = new Color(1f, 0.72f, 0.5f), shadow = 0.5f, ambient = 0.62f, ambientTint = new Color(1.06f, 0.94f, 0.88f), grey = 0.6f, low = new Color(0.55f, 0.4f, 0.32f), high = new Color(0.17f, 0.145f, 0.145f), clouds = 1f, dark = 0.5f, bright = 0.45f, haze = 7f, exposure = 0f, contrast = 6f, saturation = -10f, temperature = 7f };

        public static readonly Tone[] tornadoTones =
        {
            new Tone { fog = new Color(0.5f, 0.57f, 0.5f), density = 0.0009f, sun = 0.24f, sunTint = new Color(0.9f, 1f, 0.86f), shadow = 0.55f, ambient = 0.66f, ambientTint = new Color(0.9f, 1.02f, 0.92f), grey = 0.55f, low = new Color(0.68f, 0.74f, 0.6f), high = new Color(0.17f, 0.205f, 0.2f), clouds = 1f, dark = 0.52f, bright = 0.42f, haze = 5f, exposure = 0f, contrast = 7f, saturation = -8f, temperature = -3f },
            new Tone { fog = new Color(0.66f, 0.72f, 0.8f), density = 0.0013f, sun = 0.3f, sunTint = new Color(0.92f, 0.96f, 1f), shadow = 0.5f, ambient = 0.72f, ambientTint = new Color(0.94f, 0.99f, 1.07f), grey = 0.6f, low = new Color(0.78f, 0.83f, 0.88f), high = new Color(0.28f, 0.33f, 0.41f), clouds = 1f, dark = 0.6f, bright = 0.45f, haze = 7f, exposure = -0.04f, contrast = 5f, saturation = -12f, temperature = -9f },
            new Tone { fog = new Color(0.74f, 0.53f, 0.33f), density = 0.0013f, sun = 0.34f, sunTint = new Color(1f, 0.78f, 0.5f), shadow = 0.5f, ambient = 0.68f, ambientTint = new Color(1.12f, 0.92f, 0.68f), grey = 0.6f, low = new Color(0.86f, 0.62f, 0.38f), high = new Color(0.33f, 0.2f, 0.12f), clouds = 1f, dark = 0.6f, bright = 0.45f, haze = 7f, exposure = 0f, contrast = 6f, saturation = -2f, temperature = 9f }
        };

        static readonly Tone hollowMist = new Tone { fog = new Color(0.15f, 0.34f, 0.4f), density = 0.0085f, sun = 0.72f, sunTint = Color.white, shadow = 0.6f, ambient = 1f, ambientTint = new Color(0.96f, 1.02f, 1.03f), grey = 0.1f, low = new Color(0.15f, 0.34f, 0.4f), high = new Color(0.05f, 0.12f, 0.16f), dark = 1f, bright = 1f, haze = 30f };

        public static WeatherKind kind;
        public static float cover;
        public static float thick;
        public static float flash;
        public static float rainbow;
        public static bool dusting;
        public static Vector3 flashPoint;
        public static Vector3 eye;

        static bool applied;
        static float night;

        public static float daylight { get; private set; } = 1f;
        public static float density { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            kind = WeatherKind.Clear;
            cover = 0f;
            thick = 0f;
            flash = 0f;
            rainbow = 0f;
            dusting = false;
            density = 0f;
            night = 0f;
            daylight = 1f;
            applied = false;
            Rest();
        }

        public static Tone ToneOf(WeatherKind which) => CavernSky.active ? which == WeatherKind.Clear ? tones[0] : hollowMist : which == WeatherKind.Eruption ? ashTone : which == WeatherKind.Tornado ? tornadoTones[Game.terrain != null ? Mathf.Clamp((int)Game.terrain.biome, 0, tornadoTones.Length - 1) : 0] : tones[Mathf.Clamp((int)which, 0, tones.Length - 1)];

        static void Rest()
        {
            Shader.SetGlobalVector(lowId, Vector4.zero);
            Shader.SetGlobalVector(highId, Vector4.zero);
            Shader.SetGlobalVector(shapeId, Vector4.zero);
            Shader.SetGlobalVector(toneId, Vector4.zero);
            Shader.SetGlobalVector(flashId, Vector4.zero);
            Shader.SetGlobalVector(airId, Vector4.zero);
            Shader.SetGlobalVector(airTintId, Vector4.zero);
        }

        static float Luma(Color color) => color.r * 0.2126f + color.g * 0.7152f + color.b * 0.0722f;

        static Color Scaled(Color color, float gain) => new Color(color.r * gain, color.g * gain, color.b * gain, color.a);

        static Color Times(Color a, Color b) => new Color(a.r * b.r, a.g * b.g, a.b * b.b, a.a);

        static Color Grade(Color source, Tone tone, float share, Color extra)
        {
            Color color = source.linear;
            float luma = Luma(color);
            var plain = new Color(luma, luma, luma, 1f);
            Color graded = Scaled(Times(Color.Lerp(color, plain, tone.grey), tone.ambientTint), Mathf.Lerp(tone.ambient, Mathf.Max(tone.ambient, nightAmbient), night));
            Color result = Color.Lerp(color, graded, share) + extra;
            result.a = 1f;
            return result.gamma;
        }

        public static void Apply(DayNightCycle cycle, DayNightColors colors)
        {
            Color horizon = RenderSettings.fogColor.linear;
            night = Mathf.Clamp01(cycle.nightBlend);
            float least = nightLevel * Mathf.Lerp(0.65f, 1f, cycle.moonlight) * Mathf.Lerp(1f, nightGlow, Mathf.Max(cover, thick) * night);
            float level = Mathf.Clamp(Luma(horizon) / Mathf.Max(0.001f, Luma(colors.dayFog.linear)), least, 1.1f);
            daylight = level;
            density = RenderSettings.fogDensity;
            if (cover < 0.002f && thick < 0.002f && flash < 0.002f && rainbow < 0.002f)
            {
                if (applied) Rest();
                applied = false;
                return;
            }
            applied = true;
            Tone tone = ToneOf(kind);
            float veil = Mathf.Max(cover * 0.75f, thick);
            float shade = Mathf.Max(cover, thick);
            Color spark = Scaled(flashTint, flash);
            float inside = (1f - cycle.indoor * 0.82f) * (1f - cycle.caveDarkness);
            Color blaze = kind == WeatherKind.Eruption ? Blaze() : Color.clear;
            Color fog = Color.Lerp(horizon, Scaled(tone.fog.linear, level), veil) + Scaled(spark, 0.2f) + Scaled(blaze, 0.35f);
            fog.a = 1f;
            RenderSettings.fogColor = fog.gamma;
            float calm = density;
            density = calm + tone.density * Mathf.Lerp(cover * 0.25f, 1f, thick);
            float roofed = Mathf.Max(cycle.indoor, Mathf.Clamp01(cycle.caveDarkness * 3f));
            RenderSettings.fogDensity = Mathf.Sqrt(Mathf.Lerp(density * density, calm * calm, roofed));
            float held = roofed * (density * density - calm * calm);
            Color skySpark = Scaled(spark, 0.12f);
            RenderSettings.ambientSkyColor = Grade(RenderSettings.ambientSkyColor, tone, shade, Scaled(spark, 0.5f * inside) + Scaled(blaze, 0.55f * inside));
            RenderSettings.ambientEquatorColor = Grade(RenderSettings.ambientEquatorColor, tone, shade, Scaled(spark, 0.34f * inside) + Scaled(blaze, 0.95f * inside));
            RenderSettings.ambientGroundColor = Grade(RenderSettings.ambientGroundColor, tone, shade, Scaled(spark, 0.16f * inside) + Scaled(blaze, 0.3f * inside));
            Light(cycle.sun, tone, shade);
            Color low = Color.Lerp(horizon, Scaled(tone.low.linear, level), Mathf.Max(cover, thick)) + skySpark + Scaled(blaze, 1.1f);
            Color high = Scaled(tone.high.linear, level) + skySpark + Scaled(blaze, 0.4f);
            Shader.SetGlobalVector(lowId, new Vector4(low.r, low.g, low.b, cover));
            Shader.SetGlobalVector(highId, new Vector4(high.r, high.g, high.b, tone.clouds));
            Shader.SetGlobalVector(toneId, new Vector4(tone.dark, tone.bright, tone.haze, rainbow));
            Shader.SetGlobalVector(shapeId, new Vector4(density, thick, kind == WeatherKind.Heat ? thick : 0f, level));
            Vector3 way = flashPoint - eye;
            Shader.SetGlobalVector(flashId, new Vector4(way.x, way.y, way.z, flash));
            Shader.SetGlobalVector(airId, new Vector4(held, Billows(kind) * thick, density, GraphicsOptions.effectScale < 0.6f ? 5f : 9f));
            Shader.SetGlobalVector(airTintId, new Vector4(fog.r, fog.g, fog.b, kind == WeatherKind.Fog ? 0.55f : 1f));
        }

        static Color Blaze()
        {
            float power = Mathf.Max(Volcano.fury, 0.45f * Volcano.lake * (1f - Volcano.cool)) * Mathf.Lerp(0.3f, 1f, night) * Mathf.Lerp(0.3f, 1f, Volcano.Ash(eye));
            power *= 0.86f + 0.14f * Mathf.PerlinNoise(Volcano.age * 1.6f, 4f);
            return new Color(0.062f * power, 0.0165f * power, 0.004f * power, 0f);
        }

        static float Billows(WeatherKind which)
        {
            switch (which)
            {
                case WeatherKind.Fog: return 2.1f;
                case WeatherKind.Blizzard: return 1.1f;
                case WeatherKind.Sandstorm: return 1.2f;
                case WeatherKind.Storm: return 0.55f;
                case WeatherKind.Snow: return 0.35f;
                case WeatherKind.Rain: return 0.4f;
                case WeatherKind.Eruption: return 0.2f + 0.7f * Volcano.Ash(eye);
                case WeatherKind.Tornado: return 0.25f + 1.5f * Tornado.Grip(eye);
                default: return 0f;
            }
        }

        static void Light(Light sun, Tone tone, float shade)
        {
            if (sun == null) return;
            sun.color = Color.Lerp(sun.color, Times(sun.color, tone.sunTint), shade);
            sun.intensity = Mathf.Max(0.0005f, sun.intensity * Mathf.Lerp(1f, Mathf.Lerp(tone.sun, Mathf.Max(tone.sun, nightMoon), night), shade));
            sun.shadowStrength *= Mathf.Lerp(1f, tone.shadow, shade);
            if (flash < 0.01f) return;
            Vector3 way = eye - flashPoint;
            float flat = Mathf.Max(1f, new Vector2(way.x, way.z).magnitude);
            way.y = -Mathf.Clamp(flat * 0.75f, 0.6f, 400f);
            sun.transform.rotation = Quaternion.LookRotation(way.normalized);
            float power = flash * 2.3f;
            float share = power / (power + sun.intensity);
            sun.color = Color.Lerp(sun.color, new Color(0.76f, 0.86f, 1f, 1f), share);
            sun.intensity += power;
            sun.shadowStrength = Mathf.Lerp(sun.shadowStrength, 0.94f, share);
        }
    }
}
