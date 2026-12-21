using UnityEngine;

namespace Ilhado
{
    public class PlasmaBolt : MonoBehaviour, IPoolable
    {
        public Transform core;
        public TrailRenderer trail;
        public ParticleSystem[] systems = new ParticleSystem[0];
        public Light glow;
        public float glowIntensity = 2f;
        public float spin = 720f;
        public float throb = 0.12f;
        public float throbSpeed = 34f;

        float age;

        public void OnSpawned()
        {
            age = 0f;
            if (trail != null) trail.emitting = false;
        }

        public void OnDespawned()
        {
            if (trail != null)
            {
                trail.emitting = false;
                trail.Clear();
            }
            for (int i = 0; i < systems.Length; i++) systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Launch(Vector3 start, Vector3 velocity)
        {
            transform.SetPositionAndRotation(start, Quaternion.LookRotation(velocity));
            if (trail != null)
            {
                trail.Clear();
                trail.emitting = true;
            }
            for (int i = 0; i < systems.Length; i++) systems[i].Play(false);
        }

        public void Follow(Vector3 position, Vector3 velocity)
        {
            transform.SetPositionAndRotation(position, velocity.sqrMagnitude > 0.01f ? Quaternion.LookRotation(velocity) : transform.rotation);
        }

        public void End() => Pools.Despawn(gameObject);

        void LateUpdate()
        {
            age += Time.deltaTime;
            float pulse = 1f + Mathf.Sin(age * throbSpeed) * throb;
            if (core != null)
            {
                core.localRotation = Quaternion.Euler(0f, 0f, age * spin);
                core.localScale = new Vector3(pulse, pulse, 2f - pulse);
            }
            if (glow != null) glow.intensity = glowIntensity * pulse;
        }
    }
}
