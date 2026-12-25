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

        static float presence;
        static float depth;

        public static float cutoff { get; private set; } = openCutoff;
        public static float gain { get; private set; } = 1f;
        public static float ambience { get; private set; } = 1f;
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
            ambience = Mathf.Lerp(1f, Mathf.Lerp(wideAmbience, deepAmbience, depth), share);
            Turn(Mathf.Lerp(1f, Mathf.Lerp(wideGain, deepGain, depth), share));
        }

        public static void Clear()
        {
            presence = 0f;
            depth = 0f;
            cutoff = openCutoff;
            ambience = 1f;
            Turn(1f);
        }

        static void Turn(float wanted)
        {
            if (wanted == gain) return;
            AudioListener.volume *= wanted / gain;
            gain = wanted;
        }
    }
}
