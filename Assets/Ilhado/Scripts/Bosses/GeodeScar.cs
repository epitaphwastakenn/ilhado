using UnityEngine;

namespace Ilhado
{
    public class GeodeScar : MonoBehaviour, IPoolable
    {
        public Transform body;
        public float depth = 0.9f;
        public float riseTime = 0.22f;
        public float holdTime = 13f;
        public float sinkTime = 1.6f;

        float age;
        bool active;

        public void OnSpawned()
        {
            age = 0f;
            active = true;
            Apply();
        }

        public void OnDespawned()
        {
            active = false;
        }

        void Update()
        {
            if (!active) return;
            float before = age;
            age += Time.deltaTime;
            if (age >= riseTime + holdTime + sinkTime)
            {
                active = false;
                Pools.Despawn(gameObject);
                return;
            }
            if (before < riseTime || age > riseTime + holdTime) Apply();
        }

        void Apply()
        {
            if (body == null) return;
            float rise = Mathf.Clamp01(age / Mathf.Max(0.01f, riseTime));
            float sink = Mathf.Clamp01((age - riseTime - holdTime) / Mathf.Max(0.01f, sinkTime));
            float shown = 1f - (1f - rise) * (1f - rise);
            body.localPosition = Vector3.down * (depth * (1f - shown + sink * sink));
        }
    }
}
