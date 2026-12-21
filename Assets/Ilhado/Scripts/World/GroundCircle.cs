using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class GroundCircle : MonoBehaviour, IPoolable
    {
        static readonly int colorId = Shader.PropertyToID("_Color");
        static readonly int growId = Shader.PropertyToID("_Grow");
        static readonly int fillId = Shader.PropertyToID("_Fill");
        static readonly int edgeId = Shader.PropertyToID("_Edge");
        static readonly int marksId = Shader.PropertyToID("_Marks");

        public Renderer body;
        public float reach = 16f;

        MaterialPropertyBlock block;

        public void OnSpawned() => Paint(Color.clear, 0f, 0f, 0f, 0f);

        public void OnDespawned()
        {
        }

        public void Place(Vector3 center, float radius)
        {
            transform.SetPositionAndRotation(center, Quaternion.identity);
            transform.localScale = new Vector3(radius * 2f, reach * 2f, radius * 2f);
        }

        public void Paint(Color color, float grow, float fill, float edge, float marks)
        {
            if (body == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(colorId, color);
            block.SetFloat(growId, grow);
            block.SetFloat(fillId, fill);
            block.SetFloat(edgeId, edge);
            block.SetFloat(marksId, marks);
            body.SetPropertyBlock(block);
        }

        public void Warn(Color color, float age, float duration, float linger)
        {
            float t = Mathf.Clamp01(age / Mathf.Max(0.05f, duration));
            if (age < duration)
            {
                float pulse = Mathf.Sin(age * 11f * (1f + t)) * 0.5f + 0.5f;
                Paint(color, Mathf.Max(0.02f, t * t * (3f - 2f * t)), 0.3f * (0.55f + 0.45f * t) + pulse * 0.06f, 0.9f * (0.7f + 0.3f * pulse), 0f);
                return;
            }
            if (age < duration + linger)
            {
                float pulse = Mathf.Sin(age * 22f) * 0.5f + 0.5f;
                Paint(color, 1f, 0.4f + pulse * 0.12f, 1f, 0f);
                return;
            }
            float fade = Mathf.Clamp01(1f - (age - duration - linger) / 0.45f);
            Paint(color, 1f, 0.5f * fade, fade, 0f);
        }
    }
}
