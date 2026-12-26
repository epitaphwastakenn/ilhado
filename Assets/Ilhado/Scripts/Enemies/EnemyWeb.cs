using UnityEngine;

namespace Ilhado
{
    public class EnemyWeb : MonoBehaviour, IPoolable
    {
        const float openTime = 0.22f;
        const float closeTime = 1.2f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        public Renderer surface;
        public Color tone = Color.white;

        MaterialPropertyBlock block;
        float age;
        float life;
        float width;
        bool shown;

        public void OnSpawned()
        {
            shown = false;
            surface.enabled = false;
        }

        public void OnDespawned() => shown = false;

        public void Show(float radius, float seconds)
        {
            width = radius;
            life = seconds;
            age = 0f;
            shown = true;
            surface.enabled = true;
            Apply();
        }

        void Update()
        {
            if (!shown) return;
            age += Time.deltaTime;
            if (age >= life)
            {
                shown = false;
                Pools.Despawn(gameObject);
                return;
            }
            if (age < openTime * 2f || life - age < closeTime) Apply();
        }

        void Apply()
        {
            float open = Mathf.Clamp01(age / openTime);
            float bounce = 1f + Mathf.Sin(open * Mathf.PI) * 0.18f;
            transform.localScale = new Vector3(width * open * bounce, 1f, width * open * bounce);
            if (block == null) block = new MaterialPropertyBlock();
            Color faded = tone;
            faded.a *= Mathf.Clamp01((life - age) / closeTime);
            block.SetColor(baseColorId, faded);
            surface.SetPropertyBlock(block);
        }
    }
}
