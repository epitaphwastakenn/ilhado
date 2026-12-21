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

        public static WaterMap map { get; private set; }
        public static float level { get; private set; }
        public static double clock { get; private set; }
        public static bool isReady => map != null;
        public static Vector4[] swellVectors => swell;
        public static Vector4 surfVector => new Vector4(surfClock, surfHeight, runUp, level);
        public static float travelPerPeriod => travel;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            map = null;
            level = 0f;
            clock = 0d;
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
            for (int i = 0; i < swellCount; i++)
            {
                WaterSwell wave = look.swell[i];
                float number = Mathf.PI * 2f / Mathf.Max(0.5f, wave.length);
                float angle = wave.heading * Mathf.Deg2Rad;
                double phase = System.Math.Sqrt(gravity * number) * time % (System.Math.PI * 2d);
                swell[i] = new Vector4(number * Mathf.Cos(angle), number * Mathf.Sin(angle), wave.height, -(float)phase);
            }
        }

        public static float HeightAt(Vector3 position) => HeightAt(position.x, position.z);

        public static float HeightAt(float x, float z)
        {
            if (map == null) return level;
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
            float share = point.open * Mathf.Lerp(Mathf.Lerp(0.55f, 0.14f, point.beach), 1f, Smooth(6f, 50f, d));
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
