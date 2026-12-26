using UnityEngine;

namespace Ilhado
{
    public class MagicSigil : MonoBehaviour, IPoolable
    {
        static readonly int tintId = Shader.PropertyToID("_Tint");
        static readonly int growId = Shader.PropertyToID("_Grow");
        static readonly int strengthId = Shader.PropertyToID("_Strength");
        static readonly int breakId = Shader.PropertyToID("_Break");
        static readonly int spinId = Shader.PropertyToID("_Spin");

        public Renderer body;
        public float depth = 1.6f;
        public float spinSpeed = 0.35f;

        MaterialPropertyBlock block;
        float spin;
        float haste = 1f;

        public void OnSpawned()
        {
            spin = 0f;
            haste = 1f;
            Paint(Color.clear, 0f, 0f, 0f);
        }

        public void OnDespawned() { }

        public void Place(Vector3 point, Vector3 normal, float radius)
        {
            Vector3 up = normal.sqrMagnitude > 0.01f && normal.y > 0.3f ? Vector3.Slerp(Vector3.up, normal.normalized, 0.8f) : Vector3.up;
            transform.SetPositionAndRotation(point, Quaternion.FromToRotation(Vector3.up, up));
            transform.localScale = new Vector3(radius * 2f, depth * 2f, radius * 2f);
        }

        public void Hurry(float amount) => haste = amount;

        public void Paint(Color tint, float grow, float strength, float shatter)
        {
            if (body == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            bool shown = strength > 0.002f;
            if (body.enabled != shown) body.enabled = shown;
            if (!shown) return;
            block.SetColor(tintId, tint);
            block.SetFloat(growId, grow);
            block.SetFloat(strengthId, strength);
            block.SetFloat(breakId, shatter);
            block.SetFloat(spinId, spin);
            body.SetPropertyBlock(block);
        }

        void Update() => spin = Mathf.Repeat(spin + spinSpeed * haste * Time.deltaTime, Mathf.PI * 2f);
    }
}
