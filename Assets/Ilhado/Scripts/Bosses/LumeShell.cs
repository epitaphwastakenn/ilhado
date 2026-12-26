using UnityEngine;

namespace Ilhado
{
    public class LumeShell : MonoBehaviour, IPoolable
    {
        static readonly int moodId = Shader.PropertyToID("_Mood");

        public Renderer body;
        public float from = 1f;
        public float to = 20f;
        public float seconds = 0.8f;
        public float strength = 1f;

        MaterialPropertyBlock block;
        float age;
        bool alive;

        public void OnSpawned()
        {
            age = 0f;
            alive = true;
            if (body != null) body.enabled = true;
            Show();
        }

        public void OnDespawned()
        {
            alive = false;
            if (body != null) body.enabled = false;
        }

        void Update()
        {
            if (!alive) return;
            age += Time.deltaTime;
            Show();
        }

        void Show()
        {
            if (body == null) return;
            float t = Mathf.Clamp01(age / Mathf.Max(0.05f, seconds));
            if (t >= 1f)
            {
                body.enabled = false;
                alive = false;
                return;
            }
            if (block == null) block = new MaterialPropertyBlock();
            float grown = 1f - (1f - t) * (1f - t) * (1f - t);
            body.transform.localScale = Vector3.one * Mathf.Lerp(from, to, grown);
            float fade = (1f - t) * (1f - t) * strength;
            block.SetVector(moodId, new Vector4(fade * 1.6f, 0f, 1f, 0f));
            body.SetPropertyBlock(block);
        }
    }
}
