using UnityEngine;

namespace Ilhado
{
    public class AuroraDial
    {
        public const float zoneHalf = 0.034f;
        const float slowest = 0.17f;
        const float fastest = 0.5f;
        const float holdSeconds = 1.15f;
        const float leakSeconds = 2.4f;
        const float sway = 0.011f;

        readonly float home;
        readonly float decoy;
        readonly float phase;
        float speed;

        public float at { get; private set; }
        public float age { get; private set; }
        public float strength { get; private set; }
        public float lock01 { get; private set; }
        public float peak => home + Mathf.Sin(age * 0.8f + phase) * sway;
        public float offset => at - peak;
        public bool inZone => Mathf.Abs(offset) <= zoneHalf;
        public bool isDone => lock01 >= 1f;

        public AuroraDial(int seed)
        {
            var random = new System.Random(seed);
            bool right = random.Next(2) == 1;
            float far = 0.26f + (float)random.NextDouble() * 0.14f;
            home = 0.5f + (right ? far : -far);
            decoy = 0.5f + (right ? -1f : 1f) * (0.18f + (float)random.NextDouble() * 0.16f);
            phase = (float)random.NextDouble() * 6.28f;
            at = 0.5f;
            strength = At(at);
        }

        public float At(float place)
        {
            float away = Mathf.Abs(place - peak);
            float wide = 0.24f * (1f - away) * (1f - away);
            float near = 0.78f * Mathf.Exp(-away * away / 0.0072f);
            float false01 = 0.24f * Mathf.Exp(-(place - decoy) * (place - decoy) / 0.0022f);
            return Mathf.Clamp01(wide + Mathf.Max(near, false01));
        }

        public void Step(float dt, float axis, float drag)
        {
            if (isDone) return;
            age += dt;
            float most = Mathf.Lerp(fastest, slowest, Mathf.InverseLerp(0.3f, 0.95f, strength));
            speed = Mathf.MoveTowards(speed, Mathf.Clamp(axis, -1f, 1f) * most, dt * (Mathf.Abs(axis) < 0.05f ? 4f : 2.4f));
            at = Mathf.Clamp01(at + speed * dt + drag);
            if (at <= 0f || at >= 1f) speed = 0f;
            strength = At(at);
            lock01 = Mathf.Clamp01(lock01 + (inZone ? dt / holdSeconds : -dt / leakSeconds));
        }
    }
}
