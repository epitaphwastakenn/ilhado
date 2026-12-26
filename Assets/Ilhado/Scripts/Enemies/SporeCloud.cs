using UnityEngine;

namespace Ilhado
{
    public class SporeCloud : MonoBehaviour, IPoolable
    {
        const float closing = 1.6f;

        public ParticleSystem[] systems = new ParticleSystem[0];
        public float unitRate = 1.1f;

        ParticleSystem rim;
        float left;
        bool flowing;

        void Awake()
        {
            Transform edge = transform.Find("Borda");
            if (edge != null) rim = edge.GetComponent<ParticleSystem>();
        }

        public void OnSpawned()
        {
            flowing = false;
            left = 0f;
        }

        public void OnDespawned()
        {
            flowing = false;
            for (int i = 0; i < systems.Length; i++) systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (rim != null) rim.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Show(float radius, float height, float seconds)
        {
            left = seconds;
            flowing = true;
            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem.ShapeModule shape = systems[i].shape;
                shape.scale = new Vector3(radius, radius, height);
                ParticleSystem.EmissionModule emission = systems[i].emission;
                emission.rateOverTimeMultiplier = Mathf.Clamp(radius * radius * unitRate, 5f, 42f) * (i == 0 ? 1f : 1.6f);
                systems[i].Clear(false);
                systems[i].Play(false);
            }
            if (rim == null) return;
            ParticleSystem.ShapeModule edge = rim.shape;
            edge.scale = new Vector3(radius, radius, 1f);
            rim.transform.localPosition = Vector3.down * (height * 0.42f - 0.1f);
            ParticleSystem.EmissionModule flow = rim.emission;
            flow.rateOverTimeMultiplier = radius * 15f;
            rim.Clear(false);
            rim.Play(false);
        }

        void Update()
        {
            if (left <= 0f) return;
            left -= Time.deltaTime;
            if (flowing && left < closing)
            {
                flowing = false;
                for (int i = 0; i < systems.Length; i++) systems[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
                if (rim != null) rim.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
            if (left <= -0.9f || left <= 0f && Quiet()) Pools.Despawn(gameObject);
        }

        bool Quiet()
        {
            left = 0.01f;
            for (int i = 0; i < systems.Length; i++) if (systems[i].IsAlive(false)) return false;
            left = 0f;
            return true;
        }
    }
}
