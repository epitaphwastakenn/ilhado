using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct CavernGlow
    {
        public string site;
        public Vector3 offset;
        public float radius;
        public float squash;
        public float shine;
        public Vector3 day;
        public Vector3 night;
    }

    public struct CavernMood
    {
        public Color sun;
        public float sunPower;
        public float shadow;
        public Color sky;
        public Color equator;
        public Color ground;
        public Vector3 hazeLow;
        public Vector3 hazeHigh;
        public Vector2 hazeHeights;
        public Vector3 mist;
        public float density;
        public float mistDensity;
        public float mistHeight;
        public float clear;
        public float patch;
        public Color fog;
        public float fogDensity;
        public Vector4 veil;
        public Vector3 mirror;
        public Vector2 stars;
        public float shaft;
        public float rays;
        public float dust;
        public float earth;

        public const float veilHeight = 60f;

        public static readonly CavernMood high = new CavernMood
        {
            sun = new Color(0.66f, 0.9f, 1f),
            sunPower = 1f,
            shadow = 0.92f,
            sky = new Color(0.23f, 0.35f, 0.43f),
            equator = new Color(0.18f, 0.31f, 0.38f),
            ground = new Color(0.13f, 0.25f, 0.3f),
            hazeLow = new Vector3(0.003f, 0.0145f, 0.023f),
            hazeHigh = new Vector3(0.001f, 0.0032f, 0.0066f),
            hazeHeights = new Vector2(4f, 95f),
            mist = new Vector3(0.012f, 0.072f, 0.093f),
            density = 0.0021f,
            mistDensity = 0.003f,
            mistHeight = 11f,
            clear = 80f,
            patch = 0.7f,
            fog = new Color(0.075f, 0.2f, 0.25f),
            fogDensity = 0.0003f,
            veil = new Vector4(1f, 1f, 1f, 0.45f),
            mirror = new Vector3(0.1f, 0.42f, 1.35f),
            stars = new Vector2(1.5f, 1f),
            shaft = 1f,
            rays = 0.5f,
            dust = 0.5f,
            earth = 1f
        };

        public static readonly CavernMood low = new CavernMood
        {
            sun = new Color(0.56f, 0.66f, 1f),
            sunPower = 0.8f,
            shadow = 0.86f,
            sky = new Color(0.21f, 0.29f, 0.43f),
            equator = new Color(0.165f, 0.24f, 0.37f),
            ground = new Color(0.12f, 0.19f, 0.31f),
            hazeLow = new Vector3(0.0032f, 0.0082f, 0.022f),
            hazeHigh = new Vector3(0.0009f, 0.0018f, 0.0052f),
            hazeHeights = new Vector2(4f, 95f),
            mist = new Vector3(0.0105f, 0.028f, 0.07f),
            density = 0.0021f,
            mistDensity = 0.0034f,
            mistHeight = 12f,
            clear = 80f,
            patch = 0.75f,
            fog = new Color(0.07f, 0.11f, 0.2f),
            fogDensity = 0.0003f,
            veil = new Vector4(0.62f, 0.42f, 0.66f, 0.42f),
            mirror = new Vector3(0.12f, 0.17f, 0.78f),
            stars = new Vector2(2.6f, 1.7f),
            shaft = 0.12f,
            rays = 0.35f,
            dust = 1f,
            earth = 1f
        };

        public static readonly CavernGlow[] glows =
        {
            new CavernGlow { site = "veu", offset = new Vector3(0f, 52f, 0f), radius = 48f, squash = 1f, shine = 7f, day = new Vector3(0.0075f, 0.05f, 0.122f), night = new Vector3(0.012f, 0.021f, 0.084f) },
            new CavernGlow { site = "veu", offset = new Vector3(0f, 4f, 0f), radius = 150f, squash = 2.6f, shine = 4f, day = new Vector3(0.0018f, 0.023f, 0.031f), night = new Vector3(0.0022f, 0.009f, 0.022f) },
            new CavernGlow { site = "vila", offset = new Vector3(0f, 7f, 0f), radius = 20f, squash = 1f, shine = 3f, day = new Vector3(0.07f, 0.03f, 0.007f), night = new Vector3(0.095f, 0.038f, 0.008f) },
            new CavernGlow { site = "cidadela", offset = new Vector3(0f, 20f, 0f), radius = 44f, squash = 1f, shine = 1.6f, day = new Vector3(0.016f, 0.026f, 0.034f), night = new Vector3(0.026f, 0.022f, 0.034f) },
            new CavernGlow { site = "nadir", offset = new Vector3(0f, 8f, 0f), radius = 46f, squash = 1f, shine = 4.4f, day = new Vector3(0.043f, 0.0035f, 0.005f), night = new Vector3(0.056f, 0.004f, 0.007f) },
            new CavernGlow { site = "bosque", offset = new Vector3(0f, 6f, 0f), radius = 70f, squash = 1.4f, shine = 2.2f, day = new Vector3(0.004f, 0.038f, 0.022f), night = new Vector3(0.005f, 0.055f, 0.034f) },
            new CavernGlow { site = "geodo", offset = new Vector3(0f, 12f, 0f), radius = 62f, squash = 1.4f, shine = 3.6f, day = new Vector3(0.022f, 0.0055f, 0.037f), night = new Vector3(0.035f, 0.0085f, 0.057f) },
            new CavernGlow { site = "ferro", offset = new Vector3(0f, 12f, 0f), radius = 26f, squash = 1f, shine = 1.4f, day = new Vector3(0.02f, 0.028f, 0.032f), night = new Vector3(0.036f, 0.04f, 0.042f) },
            new CavernGlow { site = "ponte", offset = new Vector3(0f, 10f, 0f), radius = 20f, squash = 1f, shine = 1.2f, day = new Vector3(0.03f, 0.016f, 0.007f), night = new Vector3(0.05f, 0.025f, 0.009f) },
            new CavernGlow { site = "afundado", offset = new Vector3(0f, 3f, 0f), radius = 30f, squash = 1.6f, shine = 1.6f, day = new Vector3(0.003f, 0.036f, 0.042f), night = new Vector3(0.005f, 0.036f, 0.056f) }
        };

        static Vector3 Mix(Vector3 a, Vector3 b, float t) => a + (b - a) * t;

        public static CavernMood Blend(CavernMood a, CavernMood b, float t)
        {
            return new CavernMood
            {
                sun = Color.Lerp(a.sun, b.sun, t),
                sunPower = Mathf.Lerp(a.sunPower, b.sunPower, t),
                shadow = Mathf.Lerp(a.shadow, b.shadow, t),
                sky = Color.Lerp(a.sky, b.sky, t),
                equator = Color.Lerp(a.equator, b.equator, t),
                ground = Color.Lerp(a.ground, b.ground, t),
                hazeLow = Mix(a.hazeLow, b.hazeLow, t),
                hazeHigh = Mix(a.hazeHigh, b.hazeHigh, t),
                hazeHeights = Vector2.Lerp(a.hazeHeights, b.hazeHeights, t),
                mist = Mix(a.mist, b.mist, t),
                density = Mathf.Lerp(a.density, b.density, t),
                mistDensity = Mathf.Lerp(a.mistDensity, b.mistDensity, t),
                mistHeight = Mathf.Lerp(a.mistHeight, b.mistHeight, t),
                clear = Mathf.Lerp(a.clear, b.clear, t),
                patch = Mathf.Lerp(a.patch, b.patch, t),
                fog = Color.Lerp(a.fog, b.fog, t),
                fogDensity = Mathf.Lerp(a.fogDensity, b.fogDensity, t),
                veil = Vector4.Lerp(a.veil, b.veil, t),
                mirror = Mix(a.mirror, b.mirror, t),
                stars = Vector2.Lerp(a.stars, b.stars, t),
                shaft = Mathf.Lerp(a.shaft, b.shaft, t),
                rays = Mathf.Lerp(a.rays, b.rays, t),
                dust = Mathf.Lerp(a.dust, b.dust, t),
                earth = Mathf.Lerp(a.earth, b.earth, t)
            };
        }

        public static Vector3 ToLight(Vector3 eye)
        {
            var flat = new Vector2(-eye.x, -eye.z);
            float away = flat.magnitude;
            float rise = (34f + 44f * Mathf.Clamp01(1f - away / 90f)) * Mathf.Deg2Rad;
            Vector2 way = away > 0.5f ? flat / away : Vector2.up;
            return new Vector3(way.x * Mathf.Cos(rise), Mathf.Sin(rise), way.y * Mathf.Cos(rise));
        }

        public static int Place(TerrainShape shape, Vector4[] spots, Vector4[] forms)
        {
            int count = 0;
            for (int i = 0; i < glows.Length && count < spots.Length; i++)
            {
                CavernGlow glow = glows[i];
                Vector3 center = glow.offset;
                if (glow.site != "veu")
                {
                    if (!shape.TryCavernSite(glow.site, out CavernSite site)) continue;
                    center += new Vector3(site.center.x, site.level, site.center.y);
                }
                else center.y += shape.seaLevel;
                spots[count] = new Vector4(center.x, center.y, center.z, glow.radius);
                forms[count] = new Vector4(glow.squash, glow.shine, i, 0f);
                count++;
            }
            return count;
        }

        public static Vector4 TintOf(int index, float night, float pulse)
        {
            CavernGlow glow = glows[index];
            Vector3 tint = Mix(glow.day, glow.night, night) * pulse;
            return new Vector4(tint.x, tint.y, tint.z, 0f);
        }
    }
}
