using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class EarVeil
    {
        public const float openCutoff = 22000f;
        const float wideCutoff = 2500f;
        const float deepCutoff = 300f;
        const float wideGain = 0.65f;
        const float deepGain = 0.42f;
        const float wideAmbience = 0.45f;
        const float deepAmbience = 0.05f;
        const float widest = 60f;
        const float enterSeconds = 0.5f;
        const float leaveSeconds = 2.6f;
        const float turnRate = 9f;

        const float leastGain = 0.0001f;

        static float presence;
        static float depth;
        static float veil = 1f;
        static float calm = 1f;
        static float shut;
        static float dull;

        const float dullCutoff = 480f;

        public static float cutoff { get; private set; } = openCutoff;
        public static float ceiling => dull <= 0f ? openCutoff : openCutoff * Mathf.Pow(dullCutoff / openCutoff, dull);
        public static float gain { get; private set; } = 1f;
        public static float ambience => calm * Mathf.Max(leastGain, 1f - shut) * (1f - 0.7f * dull);
        public static bool isActive => presence > 0f;

        public static void Feel(bool present, float angle, float dt)
        {
            if (!present && presence <= 0f) return;
            if (present)
            {
                float goal = 1f - Mathf.Clamp01(angle / widest);
                depth = presence <= 0f ? goal : Mathf.Lerp(depth, goal, 1f - Mathf.Exp(-turnRate * dt));
            }
            presence = Mathf.MoveTowards(presence, present ? 1f : 0f, dt / (present ? enterSeconds : leaveSeconds));
            if (presence <= 0f)
            {
                Clear();
                return;
            }
            float share = Mathf.SmoothStep(0f, 1f, presence);
            cutoff = openCutoff * Mathf.Pow(wideCutoff * Mathf.Pow(deepCutoff / wideCutoff, depth) / openCutoff, share);
            calm = Mathf.Lerp(1f, Mathf.Lerp(wideAmbience, deepAmbience, depth), share);
            Turn(Mathf.Lerp(1f, Mathf.Lerp(wideGain, deepGain, depth), share));
        }

        public static void Clear()
        {
            presence = 0f;
            depth = 0f;
            cutoff = openCutoff;
            calm = 1f;
            Turn(1f);
        }

        public static void Dull(float share) => dull = Mathf.Clamp01(share);

        public static void Shut(float share)
        {
            shut = Mathf.Clamp01(share);
            Turn(veil);
        }

        static void Turn(float wanted)
        {
            veil = wanted;
            float total = Mathf.Max(leastGain, veil * (1f - shut));
            if (total == gain) return;
            AudioListener.volume *= total / gain;
            gain = total;
        }
    }
}
