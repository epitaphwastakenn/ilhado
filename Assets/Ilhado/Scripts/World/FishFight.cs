using UnityEngine;

namespace Ilhado
{
    public enum FightEnd : byte
    {
        None,
        Landed,
        Snapped,
        Escaped
    }

    public sealed class FishFight
    {
        public const float landGap = 2.8f;
        public const float mostGap = 32f;
        public const float fastestReel = 4.1f;
        const float plainReel = 3.1f;
        const float zoneBoost = 1.3f;
        const float outsideShare = 0.5f;
        const float restShare = 0.45f;
        const float slackSeconds = 2.4f;
        const float tireSeconds = 45f;
        const float warnSeconds = 0.7f;
        const float zoneTop = 0.83f;

        public float gap { get; private set; }
        public float tension { get; private set; }
        public bool running { get; private set; }
        public float slack01 => Mathf.Clamp01(slack / slackSeconds);
        public float reeling { get; private set; }
        public float elapsed { get; private set; }
        public float startGap { get; }
        public float zoneCenter { get; private set; }
        public float zoneHalf { get; }
        public bool inZone => Mathf.Abs(tension - zoneCenter) <= zoneHalf;
        public float progress01 => Mathf.Clamp01(1f - (gap - landGap) / Mathf.Max(0.5f, startGap - landGap));

        readonly float power;
        readonly float phase;
        readonly System.Random dice;
        float turnAt;
        float turnedAt;
        float slack;

        public FishFight(float power, float gap, int seed)
        {
            this.power = power;
            this.gap = startGap = gap;
            dice = new System.Random(seed);
            phase = Between(0f, Mathf.PI * 2f);
            zoneHalf = 0.17f - 0.07f * power;
            tension = 0.35f;
            turnAt = Between(0.9f, 1.8f);
            MoveZone();
        }

        float Between(float low, float high) => low + (high - low) * (float)dice.NextDouble();

        void MoveZone()
        {
            float pace = elapsed * (0.5f + 0.7f * power);
            zoneCenter = Mathf.Min(zoneTop - zoneHalf, 0.5f + 0.17f * Mathf.Sin(phase + pace) + 0.05f * Mathf.Sin(phase * 2f + pace * 2.3f));
        }

        public FightEnd Step(float dt, bool pulling)
        {
            elapsed += dt;
            MoveZone();
            bool good = inZone;
            float strength = power * (1f - 0.45f * Mathf.Clamp01(elapsed / tireSeconds));
            if (elapsed >= turnAt)
            {
                running = !running;
                turnedAt = elapsed;
                turnAt = elapsed + (running ? Between(0.55f, 0.85f) + strength * 0.8f : Between(1.9f, 3.4f) - strength * 0.7f);
            }
            float speed = plainReel - 1.1f * strength;
            float wanted = 0f;
            float calm = pulling ? 0.16f + 0.34f * strength : -0.55f;
            if (running)
            {
                float hard = pulling ? 0.6f + 0.8f * strength : -0.5f + 0.25f * strength;
                tension += Mathf.Lerp(calm, hard, (elapsed - turnedAt) / warnSeconds) * dt;
                if (pulling) wanted = 0.35f * (1f - strength);
                else gap += (0.25f + 0.5f * strength) * (good ? 0.3f : 1f) * dt;
            }
            else
            {
                tension += calm * dt;
                wanted = pulling ? speed * (good ? zoneBoost : outsideShare) : good ? speed * restShare : 0f;
            }
            reeling = Mathf.MoveTowards(reeling, wanted, dt * 14f);
            gap = Mathf.Min(mostGap, gap - reeling * dt);
            if (tension >= 1f)
            {
                tension = 1f;
                return FightEnd.Snapped;
            }
            tension = Mathf.Max(0f, tension);
            slack = tension <= 0.02f && !pulling ? slack + dt : Mathf.Max(0f, slack - dt * 3f);
            if (slack >= slackSeconds) return FightEnd.Escaped;
            return gap <= landGap ? FightEnd.Landed : FightEnd.None;
        }
    }
}
