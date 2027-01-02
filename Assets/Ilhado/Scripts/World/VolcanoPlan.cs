using UnityEngine;

namespace Ilhado
{
    public struct VolcanoBomb
    {
        public Vector3 land;
        public float launch;
        public float flight;
        public float size;
        public float arc;
        public float turn;
        public bool smoulders;

        public float hitAt => launch + flight;

        public Vector3 At(Vector3 vent, float t)
        {
            Vector3 spot = Vector3.LerpUnclamped(vent, land, t);
            spot.y += 4f * arc * t * (1f - t);
            return spot;
        }
    }

    public static class VolcanoPlan
    {
        public const float blastAt = 34f;
        public const float bombsFrom = 36f;
        public const float bombGap = 0.62f;
        public const int bombCount = 340;
        public const float flowFrom = 44f;
        public const float flowSeconds = 128f;
        public const float coolSeconds = 55f;
        public const float readyAfter = 24f;
        public const float linger = 620f;
        public const float sinkSeconds = 40f;
        public const float shortest = 195f;
        public const float longest = 235f;
        public const float chance = 0.1f;
        public const float blastRadius = 4.4f;
        public const float reachMost = 340f;
        public const float ashFull = 130f;
        public const float ashLeast = 760f;

        public static int Seed(float heading) => Mathf.RoundToInt(heading * 10f) * 7919 + 131;

        public static float Smoke(float age, float duration) => (0.16f * WeatherPlan.Smooth((age - 3f) / 20f) + 0.84f * WeatherPlan.Smooth((age - blastAt) / 5f)) * (1f - WeatherPlan.Smooth((age - duration + 6f) / 40f));

        public static float Fury(float age, float duration) => WeatherPlan.Smooth((age - blastAt) / 1.5f) * (1f - WeatherPlan.Smooth((age - duration + 12f) / 16f));

        public static float Tremor(float age, float duration)
        {
            float before = age < blastAt ? 0.25f + 0.55f * WeatherPlan.Smooth((age - 2f) / (blastAt - 4f)) : 0f;
            float blast = age >= blastAt ? Mathf.Exp(-(age - blastAt) * 0.32f) : 0f;
            return Mathf.Max(before * Mathf.Clamp01(age / 3f), blast, 0.3f * Fury(age, duration));
        }

        public static float Lake(float age, float duration) => WeatherPlan.Smooth((age - blastAt + 6f) / 14f) * (1f - 0.5f * WeatherPlan.Smooth((age - duration) / 90f));

        public static float Front(float age, float duration)
        {
            float run = Mathf.Clamp01((Mathf.Min(age, duration + 4f) - flowFrom) / flowSeconds);
            return 1f - Mathf.Pow(1f - run, 1.55f);
        }

        public static float Cool(float age, float duration) => WeatherPlan.Smooth((age - duration + 4f) / coolSeconds);

        public static float Sink(float age, float duration) => WeatherPlan.Smooth((age - duration - linger + sinkSeconds) / sinkSeconds);

        public static float Ash(float gap) => Mathf.Lerp(1f, 0.16f, WeatherPlan.Smooth((gap - ashFull) / (ashLeast - ashFull)));
    }
}
