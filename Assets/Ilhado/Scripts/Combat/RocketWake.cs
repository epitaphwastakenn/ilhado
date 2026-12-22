using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(60)]
    public class RocketWake : MonoBehaviour, IPoolable
    {
        public GameObject smoke;
        public Transform nozzle;
        public SoundLoop voice;
        public float linger = 3.2f;

        ParticleSystem[] systems;
        GameObject trail;

        public void OnSpawned()
        {
            trail = Pools.Spawn(smoke, nozzle.position, nozzle.rotation);
            if (trail == null) return;
            systems = trail.GetComponentsInChildren<ParticleSystem>(true);
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].Clear(false);
                systems[i].Play(false);
            }
            if (voice != null) voice.Play();
        }

        public void OnDespawned()
        {
            if (voice != null) voice.Stop();
            if (trail == null) return;
            for (int i = 0; i < systems.Length; i++) systems[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            Pools.DespawnAfter(trail, linger);
            trail = null;
        }

        void LateUpdate()
        {
            if (trail != null) trail.transform.SetPositionAndRotation(nozzle.position, nozzle.rotation);
        }
    }
}
