using UnityEngine;

namespace Ilhado
{
    public class StuckBolt : MonoBehaviour, IPoolable
    {
        public Transform shaft;
        public float lifetime = 60f;
        public float shrinkSeconds = 0.4f;
        public float quiverSeconds = 0.45f;
        public float quiverDegrees = 5f;
        public float quiverSpeed = 95f;

        [System.NonSerialized] public PlayerAgent holder;

        float age;
        bool holderFell;

        public void OnSpawned()
        {
            age = 0f;
            holder = null;
            holderFell = false;
            shaft.localScale = Vector3.one;
            shaft.localRotation = Quaternion.identity;
        }

        public void OnDespawned() { }

        void Update()
        {
            age += Time.deltaTime;
            if (holder != null)
            {
                if (!holder.isAlive) holderFell = true;
                else if (holderFell)
                {
                    Pools.Despawn(gameObject);
                    return;
                }
            }
            if (age < quiverSeconds)
            {
                float fade = 1f - age / quiverSeconds;
                shaft.localRotation = Quaternion.Euler(Mathf.Sin(age * quiverSpeed) * quiverDegrees * fade * fade, 0f, 0f);
                return;
            }
            if (age < lifetime - shrinkSeconds) return;
            shaft.localScale = Vector3.one * Mathf.Clamp01((lifetime - age) / shrinkSeconds);
            if (age >= lifetime) Pools.Despawn(gameObject);
        }
    }
}
