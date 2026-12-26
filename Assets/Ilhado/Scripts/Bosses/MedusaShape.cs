using UnityEngine;

namespace Ilhado
{
    public static class MedusaShape
    {
        public const int lobes = 12;
        public const float top = 7f;
        public const float low = -0.3f;
        public const float rimRadius = 5.98f;

        public static float Ease(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        public static float Tight(Vector4 squeeze, float t)
        {
            float x = t * 3f;
            float total = 0f;
            for (int i = 0; i < 4; i++) total += Mathf.Max(0f, 1f - Mathf.Abs(x - i)) * squeeze[i];
            return total;
        }

        public static Vector3 Bend(Vector3 point, Vector4 squeeze, Vector3 shear)
        {
            float t = Mathf.Clamp01((top - point.y) / (top - low));
            float wave = Ease(0.04f, 1f, t);
            float c = Tight(squeeze, t);
            float open = Mathf.Max(0f, -c);
            float shut = Mathf.Max(0f, c);
            float girth = 1f - 0.33f * c * wave - 0.07f * shut * wave * wave * wave * wave;
            float y = point.y + 0.55f * c * (1f - t) + 1.5f * open * wave * wave * wave - 0.3f * shut * wave + shear.y * wave * wave;
            return new Vector3(point.x * girth + shear.x * wave * wave, y, point.z * girth + shear.z * wave * wave);
        }

        public static float Contraction(float phase)
        {
            phase = Mathf.Repeat(phase, 1f);
            if (phase < 0.2f) return Mathf.Sin(phase / 0.2f * Mathf.PI * 0.5f);
            if (phase < 0.72f) return Mathf.Lerp(1f, -0.16f, Ease(0.2f, 0.72f, phase));
            return Mathf.Lerp(-0.16f, 0f, Ease(0.72f, 1f, phase));
        }

        public static float Thrust(float phase)
        {
            phase = Mathf.Repeat(phase, 1f);
            const float rest = 0.42f;
            const float peak = 2.15f;
            if (phase < 0.2f) return Mathf.Lerp(rest, peak, Ease(0.02f, 0.2f, phase));
            return rest + (peak - rest) * Mathf.Exp(-(phase - 0.2f) * 3.6f);
        }
    }
}
