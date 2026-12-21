using UnityEngine;

namespace Ilhado
{
    public class VfxPlayer : MonoBehaviour, IPoolable
    {
        public float lifetime = 1f;

        ParticleSystem[] systems;

        void Awake()
        {
            systems = GetComponentsInChildren<ParticleSystem>(true);
        }

        public void OnSpawned()
        {
            if (systems == null) systems = GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem system in systems)
            {
                system.Clear(false);
                system.Play(false);
            }
            Pools.DespawnAfter(gameObject, lifetime);
        }

        public void OnDespawned()
        {
            if (systems == null) return;
            foreach (ParticleSystem system in systems) system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
