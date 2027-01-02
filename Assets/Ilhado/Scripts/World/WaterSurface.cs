using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class WaterSurface
    {
        public const int swellCount = 4;
        public const float gravity = 9.81f;
        public const float surfWrap = 1024f;
        const float swellMean = 0.93f;
        const float travelScale = 2.19f;
        const float edgeOffset = 1.2247449f;

        static readonly Vector4[] swell = new Vector4[swellCount];
        static float surfClock;
        static float surfHeight;
        static float runUp;
        static float travel;
        static float rage;
        static float ocean;

        public const float oceanGrowth = 1.15f;
        public const float stormGrowth = 0.95f;

        public static WaterMap map { get; private set; }
        public static float level { get; private set; }
        public static double clock { get; private set; }
        public static bool isReady => map != null;
        public static Vector4[] swellVectors => swell;
        public static Vector4 surfVector => new Vector4(surfClock, surfHeight, runUp, level);
        public static float travelPerPeriod => travel;
        public static float storm => rage;
        public static Vector2 growth => new Vector2(rage * stormGrowth, ocean);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            map = null;
            level = 0f;
            clock = 0d;
            rage = 0f;
            ocean = 0f;
        }

        public static void Assign(WaterMap value, float seaLevel)
        {
            map = value;
            level = seaLevel;
        }

        public static void Advance(double time, WaterLook look)
        {
            clock = time;
            float period = Mathf.Max(1f, look.surfPeriod);
            surfClock = (float)(time / period % surfWrap);
            surfHeight = look.surfHeight;
            runUp = look.runUp;
            travel = travelScale / period;
            rage = WeatherSystem.SeaRage();
            ocean = oceanGrowth * (1f + rage * 0.45f) * (1f - Mathf.Clamp01(look.ice) * 0.6f);
            for (int i = 0; i < swellCount; i++)
            {
                WaterSwell wave = look.swell[i];
                float number = Mathf.PI * 2f / Mathf.Max(0.5f, wave.length);
                float angle = wave.heading * Mathf.Deg2Rad;
                double phase = System.Math.Sqrt(gravity * number) * time % (System.Math.PI * 2d);
                swell[i] = new Vector4(number * Mathf.Cos(angle), number * Mathf.Sin(angle), wave.height, -(float)phase);
            }
        }

        public static float HeightAt(Vector3 position) => AirPockets.LevelAt(position, out float pool) ? pool : HeightAt(position.x, position.z);

        public static float HeightAt(float x, float z)
        {
            if (map == null) return level;
            if (Game.terrain != null && Game.terrain.DryAt(x, z)) return level - 1000f;
            WaterPoint point = map.Sample(x, z);
            float d = point.shore;
            float rough = point.open * point.beach;
            float u = surfClock + Wobble(x, z) + travel * (Mathf.Sqrt(Mathf.Max(d, 0f) + 1.5f) - edgeOffset);
            float n = Mathf.Floor(u);
            float f = u - n;
            float steep = Mathf.Lerp(0.9f, 0.8f, Smooth(12f, 34f, d));
            float back = Mathf.Exp(-f * 3f) * (1f - Smooth(0.62f, 0.95f, f));
            float front = Smooth(steep, 0.995f, f);
            float profile = Size(n, x, z) * back + Size(n + 1f, x, z) * front;
            float shoal = 1f - Smooth(13f, 58f, d);
            float bore = Mathf.Lerp(0.24f, 1f, Smooth(0f, 10f, d));
            float amplitude = surfHeight * shoal * bore * rough;
            float share = point.open * Mathf.Lerp(Mathf.Lerp(0.55f, 0.14f, point.beach), 1f, Smooth(6f, 50f, d)) * (1f + rage * stormGrowth * Smooth(20f, 160f, d) + ocean * Smooth(90f, 300f, d));
            float run = SwashAt(x, z, rough) * (1f - Smooth(0.5f, 7f, d));
            return level + Swell(x, z) * share + amplitude * (profile - 0.24f) + run;
        }

        public static float SwashAt(float x, float z, float rough)
        {
            float u = surfClock + Wobble(x, z);
            float n = Mathf.Floor(u);
            float f = u - n;
            float up = 1f - Mathf.Clamp01(f / 0.3f);
            float curve = (1f - up * up) * (1f - Smooth(0.26f, 1f, f));
            return (runUp * rough + 0.012f) * Size(n, x, z) * Lobes(x, z) * curve - 0.03f * rough;
        }

        public static float BreakerPhase(float x, float z)
        {
            float u = surfClock + Wobble(x, z);
            return u - Mathf.Floor(u);
        }

        public static bool Breaker(Vector3 near, float phase, float roll, out Vector3 crest, out Vector3 shoreward, out float strength)
        {
            const float closest = 2.5f;
            const float farthest = 17f;
            crest = shoreward = Vector3.zero;
            strength = 0f;
            WaterPoint here = map.Sample(near.x, near.z);
            if (here.open * here.beach < 0.2f || !Seaward(near, out Vector3 seaward)) return false;
            float head = surfClock + Wobble(near.x, near.z);
            float first = Mathf.Ceil(head + travel * (Mathf.Sqrt(closest + 1.5f) - edgeOffset) - phase);
            float last = Mathf.Floor(head + travel * (Mathf.Sqrt(farthest + 1.5f) - edgeOffset) - phase);
            if (last < first) return false;
            float number = first + Mathf.Floor(roll * (last - first + 0.999f));
            WaterPoint there = here;
            crest = near;
            for (int step = 0; step < 4; step++)
            {
                float root = Mathf.Max(edgeOffset, (number + phase - surfClock - Wobble(crest.x, crest.z)) / travel + edgeOffset);
                float shift = root * root - 1.5f - there.shore;
                crest += seaward * shift;
                there = map.Sample(crest.x, crest.z);
                if (Mathf.Abs(shift) < 0.12f) break;
            }
            if (there.shore < 1.5f || there.shore > farthest + 4f) return false;
            float limit = 12f + 3.4f * Mathf.Sin(crest.x * 0.071f - (number + 1f) * 2.3f + 1.7f * Mathf.Sin(crest.z * 0.052f)) + 2.4f * Mathf.Sin(crest.z * 0.093f + (number + 1f) * 1.3f + 1.2f * Mathf.Sin(crest.x * 0.064f));
            strength = (1f - Smooth(limit - 2.5f, limit + 2.5f, there.shore)) * there.open * there.beach * Size(number + 1f, crest.x, crest.z) * Mathf.Lerp(0.35f, 1f, Smooth(2f, 9f, there.shore));
            crest.y = HeightAt(crest.x, crest.z);
            shoreward = -seaward;
            return strength > 0.05f;
        }

        public static bool Seaward(Vector3 position, out Vector3 direction)
        {
            const float probe = 3f;
            direction = new Vector3(map.Sample(position.x + probe, position.z).shore - map.Sample(position.x - probe, position.z).shore, 0f, map.Sample(position.x, position.z + probe).shore - map.Sample(position.x, position.z - probe).shore);
            float length = direction.magnitude;
            if (length < 1.5f) return false;
            direction /= length;
            return true;
        }

        static float Swell(float x, float z)
        {
            float sum = 0f;
            for (int i = 0; i < swellCount; i++)
            {
                Vector4 wave = swell[i];
                sum += wave.z * (Mathf.Exp(Mathf.Sin(wave.x * x + wave.y * z + wave.w) - 1f) * 2f - swellMean);
            }
            float group = 0.5f + 0.5f * Mathf.Sin(x * 0.019f + 1.3f * Mathf.Sin(z * 0.011f));
            return sum * Mathf.Lerp(0.62f, 1.15f, group);
        }

        static float Wobble(float x, float z) => 0.42f * Mathf.Sin(x * 0.0210f + 1.7f * Mathf.Sin(z * 0.0130f)) + 0.34f * Mathf.Sin(z * 0.0270f + 1.4f * Mathf.Sin(x * 0.0170f) + 2.1f);

        static float Lobes(float x, float z) => 0.8f + 0.2f * Mathf.Sin(x * 0.33f + 2.2f * Mathf.Sin(z * 0.21f)) * Mathf.Sin(z * 0.29f + 1.9f * Mathf.Sin(x * 0.17f));

        static float Size(float n, float x, float z) => 0.74f + 0.18f * Mathf.Sin(n * 2.4114426f) + 0.14f * Mathf.Sin(x * 0.047f + n * 1.9f + 1.5f * Mathf.Sin(z * 0.036f));

        static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }
    }
}
