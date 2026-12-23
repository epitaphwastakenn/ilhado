using UnityEngine;

namespace Ilhado
{
    public class BladeWave : MonoBehaviour, IPoolable
    {
        public const float speed = 27f;
        public const float reach = 24f;

        public Transform crescent;
        public ParticleSystem[] systems = new ParticleSystem[0];
        public Light lamp;
        public GameObject burst;
        public float lampPower = 2.4f;

        float traveled;
        float limit;
        float size = 1f;

        public void OnSpawned()
        {
            traveled = 0f;
            limit = reach;
            foreach (ParticleSystem system in systems)
            {
                system.Clear(false);
                system.Play(false);
            }
        }

        public void OnDespawned()
        {
            foreach (ParticleSystem system in systems) system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Launch(float roll, float scale)
        {
            size = scale;
            crescent.localRotation = Quaternion.Euler(0f, 0f, roll);
            limit = Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, reach, DamageSystem.coverMask, QueryTriggerInteraction.Ignore) ? hit.distance : reach;
            Shape();
        }

        void Update()
        {
            float step = speed * Time.deltaTime;
            traveled += step;
            transform.position += transform.forward * step;
            if (traveled >= limit)
            {
                if (limit < reach - 0.1f) ProjectileSystem.SpawnEffect(burst, transform.position, -transform.forward, 1f);
                Pools.Despawn(gameObject);
                return;
            }
            Shape();
        }

        void Shape()
        {
            float k = traveled / reach;
            float open = Mathf.Clamp01(traveled / 1.4f);
            float fade = 1f - Mathf.Clamp01((k - 0.72f) / 0.28f);
            crescent.localScale = new Vector3(Mathf.Lerp(0.55f, 1.15f, open), Mathf.Lerp(0.6f, 1f, open), 1f) * (size * Mathf.Lerp(0.2f, 1f, fade));
            if (lamp != null) lamp.intensity = lampPower * fade;
        }
    }
}
