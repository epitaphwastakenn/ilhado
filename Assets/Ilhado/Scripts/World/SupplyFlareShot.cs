using UnityEngine;

namespace Ilhado
{
    public class SupplyFlareShot : MonoBehaviour
    {
        public const float seconds = 13f;
        const float rise = 2.1f;
        const float top = 62f;

        public Light glow;
        public float brightness = 5f;

        public void Fly(Vector3 from, float age, float ceiling)
        {
            float reach = Mathf.Min(top, ceiling - from.y - 6f);
            float up = age < rise ? 1f - (1f - age / rise) * (1f - age / rise) : 1f;
            float down = Mathf.Max(0f, age - rise) * 1.9f;
            transform.position = from + new Vector3(Mathf.Sin(age * 0.8f) * 1.2f, Mathf.Max(1f, up * reach - down), Mathf.Cos(age * 0.7f) * 1.2f);
            if (glow != null) glow.intensity = brightness * Mathf.Clamp01((seconds - age) / 2f) * (0.85f + 0.15f * Mathf.Sin(age * 31f));
        }
    }
}
