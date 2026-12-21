using UnityEngine;

namespace Ilhado
{
    public class BossSpike : MonoBehaviour, IPoolable
    {
        public Transform body;
        public ParticleSystem[] bursts = new ParticleSystem[0];
        public float depth = 3f;
        public float riseTime = 0.12f;
        public float holdTime = 0.9f;
        public float sinkTime = 0.45f;
        public float wobble = 6f;

        float age;
        float spin;
        bool active;

        public void OnSpawned()
        {
            age = 0f;
            active = true;
            spin = Random.Range(0f, 360f);
            for (int i = 0; i < bursts.Length; i++)
            {
                if (bursts[i] == null) continue;
                bursts[i].Clear(true);
                bursts[i].Play(true);
            }
            Apply();
        }

        public void OnDespawned()
        {
            active = false;
        }

        void Update()
        {
            if (!active) return;
            age += Time.deltaTime;
            if (age >= riseTime + holdTime + sinkTime)
            {
                active = false;
                Pools.Despawn(gameObject);
                return;
            }
            Apply();
        }

        void Apply()
        {
            if (body == null) return;
            float offset;
            if (age < riseTime)
            {
                float t = age / Mathf.Max(0.01f, riseTime);
                offset = 1f - t * (2f - t);
            }
            else if (age < riseTime + holdTime)
            {
                offset = 0f;
            }
            else
            {
                float t = (age - riseTime - holdTime) / Mathf.Max(0.01f, sinkTime);
                offset = t * t;
            }
            float shake = age < riseTime + 0.25f ? Mathf.Sin(age * 60f) * wobble * (1f - Mathf.Clamp01(age / (riseTime + 0.25f))) : 0f;
            body.localPosition = Vector3.down * depth * offset;
            body.localRotation = Quaternion.Euler(shake, spin, shake * 0.5f);
        }
    }
}
