using UnityEngine;

namespace Ilhado
{
    public class EnemyLobVisual : MonoBehaviour, IPoolable
    {
        public Transform ball;
        public GameObject splatPrefab;
        public SfxId splatSound = SfxId.Spit;
        public float splatPitch = 0.7f;
        public float splatScale = 1f;

        EnemyLobPath path;
        float age;
        bool flying;
        Vector3 spin;

        public void OnSpawned()
        {
            flying = false;
            age = 0f;
        }

        public void OnDespawned()
        {
            flying = false;
        }

        public void Launch(EnemyLobPath value)
        {
            path = value;
            age = 0f;
            flying = true;
            spin = Random.insideUnitSphere * 520f;
            transform.position = path.from;
        }

        void Update()
        {
            if (!flying) return;
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / Mathf.Max(0.05f, path.seconds));
            Vector3 next = path.At(t);
            transform.position = next;
            if (ball != null)
            {
                ball.Rotate(spin * Time.deltaTime, Space.Self);
                float wobble = Mathf.Sin(age * 26f) * 0.12f;
                ball.localScale = new Vector3(1f + wobble, 1f - wobble, 1f + wobble);
            }
            if (t < 1f) return;
            flying = false;
            if (splatPrefab != null) Vfx.Spawn(splatPrefab, path.to + Vector3.up * 0.08f, Quaternion.identity, splatScale);
            Sfx.PlayAt(splatSound, path.to, 0.9f, splatPitch * Random.Range(0.93f, 1.07f));
            Pools.Despawn(gameObject);
        }
    }
}
