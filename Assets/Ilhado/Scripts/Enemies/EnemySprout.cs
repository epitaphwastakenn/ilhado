using UnityEngine;

namespace Ilhado
{
    public class EnemySprout : MonoBehaviour, IPoolable
    {
        public Transform body;
        public float rise = 0.11f;
        public float hold = 0.75f;
        public float fall = 0.3f;
        public GameObject startVfx;
        public GameObject endVfx;
        public SfxId startSound = SfxId.CrystalBreak;
        public float startPitch = 1f;
        public float startVolume = 0.6f;

        float age;
        bool alive;

        public void OnSpawned()
        {
            age = 0f;
            alive = true;
            if (body != null) body.localScale = Vector3.zero;
            if (startVfx != null) Vfx.Spawn(startVfx, transform.position, transform.rotation, transform.localScale.x);
            if (startVolume > 0f) Sfx.PlayAt(startSound, transform.position, startVolume, startPitch * Random.Range(0.9f, 1.12f));
        }

        public void OnDespawned() => alive = false;

        void Update()
        {
            if (!alive || body == null) return;
            age += Time.deltaTime;
            float up = Mathf.Clamp01(age / rise);
            float over = 1f + 0.16f * Mathf.Sin(up * Mathf.PI);
            float down = Mathf.Clamp01((age - rise - hold) / fall);
            float size = up * over * (1f - down * down);
            body.localScale = new Vector3(size, Mathf.Max(0f, up * over - down * 0.9f), size);
            if (down < 1f) return;
            alive = false;
            if (endVfx != null) Vfx.Spawn(endVfx, transform.position, transform.rotation, transform.localScale.x);
            Pools.Despawn(gameObject);
        }
    }
}
