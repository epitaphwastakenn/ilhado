using UnityEngine;

namespace Ilhado
{
    public static class MeleeBody
    {
        public static Vector3 Hips(MeleeMoves.Frame frame) => new Vector3(-0.0012f * frame.hips, -0.05f * frame.step, 0.075f * frame.step);

        public static Vector3 Foot(MeleeMoves.Frame frame, float side)
        {
            float step = Mathf.Clamp01(frame.step);
            if (side > 0f) return new Vector3(0.02f * step, 0f, -0.1f * step);
            return new Vector3(-0.02f * step, 0.075f * Mathf.Sin(step * Mathf.PI), 0.2f * step);
        }

        public static float Heel(MeleeMoves.Frame frame, float side) => side > 0f ? 26f * Mathf.Clamp01(frame.step) : -14f * Mathf.Sin(Mathf.Clamp01(frame.step) * Mathf.PI);

        public static Vector3 Balance(MeleeMoves.Frame frame) => Vector3.Lerp(new Vector3(-0.52f, -0.24f, -0.1f), new Vector3(-0.36f, -0.08f, 0.3f), (frame.turn + 26f) / 52f);

        public static void Hold(MeleeMoves.Frame frame, float low, float swim, out Vector3 grip, out Vector3 right, out Vector3 left)
        {
            right = new Vector3(0.63f, -0.6f, -0.55f) + frame.rightElbow;
            left = new Vector3(-0.64f, -0.7f, -0.36f) + frame.leftElbow;
            grip = frame.grip;
            if (frame.body) return;
            float overhead = Mathf.Clamp01((frame.rotation * Vector3.forward).y * 3f - 2f);
            grip.x = grip.x * (frame.both ? 0.72f : 1f) - 0.085f;
            grip.y += overhead * frame.weight * 0.164f * (1f - low) + swim * 0.186f;
            grip.y += Mathf.Lerp(-0.045f, 0.142f, frame.weight) + 0.135f * low * (1f - frame.weight);
            grip.z = grip.z * (frame.both ? 0.65f : 0.84f) + 0.025f;
        }
    }
}
