using UnityEngine;

namespace Ilhado
{
    public static class StagStance
    {
        public static StagPose Stand(float speed, float gallop)
        {
            float walk = Mathf.Clamp01(speed / 3f);
            return new StagPose
            {
                neckLow = Mathf.Lerp(Mathf.Lerp(-3f, 9f, walk), 26f, gallop),
                neckHigh = Mathf.Lerp(Mathf.Lerp(-2f, 5f, walk), 14f, gallop),
                head = Mathf.Lerp(Mathf.Lerp(4f, 3f, walk), 12f, gallop),
                ears = Mathf.Lerp(4f, -26f, gallop),
                tail = 4f,
                gaze = Mathf.Lerp(0.85f, 0.35f, gallop),
                sharpness = 4f
            };
        }

        public static StagPose Aim(float time, int side)
        {
            float beat = Mathf.Repeat(time, 0.72f) / 0.72f;
            float up = Mathf.Sin(Mathf.PI * Mathf.Clamp01(beat / 0.55f));
            float along = beat < 0.5f ? Mathf.Lerp(-0.7f, 1.5f, Mathf.SmoothStep(0f, 1f, beat / 0.5f)) : Mathf.Lerp(1.5f, -0.7f, Mathf.Pow((beat - 0.5f) / 0.5f, 1.6f));
            var paw = new Vector3(0f, up * 1.35f, along);
            return new StagPose
            {
                neckLow = 56f,
                neckHigh = 30f,
                head = 58f,
                jaw = 6f,
                ears = -34f,
                tail = 26f,
                pitch = 5f,
                lift = -0.35f,
                reach = -0.45f,
                gaze = 0.35f,
                sharpness = 7f,
                freed = side > 0 ? new Vector4(0f, 1f, 0f, 0f) : new Vector4(1f, 0f, 0f, 0f),
                frontLeft = paw,
                frontRight = paw,
                frontFold = up * 0.85f
            };
        }

        public static StagPose Charge() => new StagPose { neckLow = 50f, neckHigh = 24f, head = 54f, jaw = 10f, ears = -40f, tail = 30f, pitch = 2f, lift = -0.3f, reach = 0.2f, sharpness = 13f };

        public static StagPose Brake() => new StagPose { neckLow = -8f, neckHigh = -8f, head = 26f, ears = -20f, tail = 10f, pitch = -9f, lift = -0.75f, reach = -0.5f, sharpness = 11f };

        public static StagPose Summon(bool held) => new StagPose { neckLow = held ? -4f : -9f, neckHigh = held ? -4f : -12f, head = held ? -8f : -26f, jaw = held ? 4f : 15f, ears = -30f, tail = 12f, pitch = held ? -2f : -6f, lift = held ? 0f : 0.12f, sharpness = 4.5f };

        public static StagPose Raise() => new StagPose { neckLow = 4f, neckHigh = 16f, head = 30f, ears = -12f, tail = 8f, pitch = -4f, lift = 0.05f, reach = -0.25f, sharpness = 7f, freed = new Vector4(1f, 0f, 0f, 0f), frontLeft = new Vector3(0f, 2.5f, 1.35f), frontFold = 1f };

        public static StagPose Stomp() => new StagPose { neckLow = 24f, neckHigh = 18f, head = 36f, ears = -12f, tail = 8f, pitch = 3f, lift = -0.3f, reach = 0.25f, sharpness = 24f, freed = new Vector4(1f, 0f, 0f, 0f), frontLeft = new Vector3(0f, 0f, 0.9f), frontFold = 0f };

        public static StagPose Reign(float time) => new StagPose { neckLow = -9f, neckHigh = -3f + Mathf.Sin(time * 1.7f) * 1.2f, head = 17f, jaw = 5f, ears = -22f, tail = 6f, pitch = -1.5f, lift = 0.15f, sharpness = 4f };

        public static StagPose Tired(float time)
        {
            float pant = Mathf.Sin(time * 5.2f);
            return new StagPose { neckLow = 60f + pant * 1.6f, neckHigh = 30f + pant, head = 34f - pant * 2f, jaw = 9f + pant * 4f, ears = -8f, tail = 0f, pitch = 3f, lift = -0.3f + pant * 0.05f, gaze = 0.2f, sharpness = 3.6f };
        }

        public static StagPose Bellow(float time)
        {
            float tremble = Mathf.Sin(time * 31f) * 0.6f;
            return new StagPose { neckLow = 2f, neckHigh = -22f + tremble, head = -36f + tremble, jaw = 25f, ears = -34f, tail = 14f, pitch = -4f, lift = 0.1f, sharpness = 5f };
        }

        public static StagPose Rear(float time)
        {
            float kick = Mathf.Sin(time * 7f) * 0.45f;
            return new StagPose { neckLow = 16f, neckHigh = 6f, head = -4f, jaw = 24f, ears = -36f, tail = 20f, pitch = -40f, lift = -0.3f, reach = -0.4f, sharpness = 6f, freed = new Vector4(1f, 1f, 0f, 0f), frontLeft = new Vector3(0f, 5.4f + kick, 0.7f), frontRight = new Vector3(0f, 4.7f - kick, 1.15f), frontFold = 1f };
        }

        public static StagPose Fall(float progress)
        {
            float kneel = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress / 0.26f));
            float rest = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((progress - 0.2f) / 0.26f));
            return new StagPose
            {
                neckLow = Mathf.Lerp(Mathf.Lerp(4f, 30f, kneel), 44f, rest),
                neckHigh = Mathf.Lerp(10f, 26f, rest),
                head = Mathf.Lerp(10f, 34f, kneel),
                jaw = 6f,
                ears = -10f,
                pitch = Mathf.Lerp(Mathf.Lerp(0f, 15f, kneel), 3f, rest),
                roll = Mathf.Lerp(0f, 5f, rest),
                lift = Mathf.Lerp(Mathf.Lerp(0f, -0.9f, kneel), -3.3f, rest),
                sharpness = 5f,
                freed = new Vector4(kneel, Mathf.Clamp01(kneel * 1.4f), rest, rest),
                frontLeft = new Vector3(0f, 0.3f, -1.5f),
                frontRight = new Vector3(0f, 0.3f, -1.1f),
                hind = new Vector3(0f, 0.05f, 1.55f),
                frontFold = 0.62f
            };
        }
    }
}
