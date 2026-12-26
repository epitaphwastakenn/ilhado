using System;
using UnityEngine;

namespace Ilhado
{
    public class LumeWisp : MonoBehaviour, IPoolable
    {
        const float flight = 0.72f;

        public Transform core;
        public TrailRenderer tail;
        public ParticleSystem motes;
        public Light lamp;
        public float lampPower = 1.6f;

        Func<Vector3> home;
        Action arrived;
        Vector3 start;
        Vector3 bend;
        float age;
        bool landed;

        public void OnSpawned()
        {
            age = 0f;
            landed = false;
            core.localScale = Vector3.one;
            tail.Clear();
            tail.emitting = false;
            motes.Clear(false);
            motes.Play(false);
        }

        public void OnDespawned()
        {
            home = null;
            arrived = null;
            motes.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            tail.Clear();
        }

        public void Fly(Vector3 from, Func<Vector3> target, Action onArrive)
        {
            start = from;
            home = target;
            arrived = onArrive;
            Vector2 around = UnityEngine.Random.insideUnitCircle.normalized;
            bend = from + new Vector3(around.x * 1.1f, 1.7f, around.y * 1.1f);
            transform.position = from;
            tail.Clear();
            tail.emitting = true;
        }

        void Update()
        {
            age += Time.deltaTime;
            float k = Mathf.Clamp01(age / flight);
            float t = k * k * (3f - 2f * k);
            Vector3 end = home != null ? home() : bend;
            if (!landed)
            {
                transform.position = Vector3.Lerp(Vector3.Lerp(start, bend, t), Vector3.Lerp(bend, end, t), t);
                core.localScale = Vector3.one * (0.8f + 0.3f * Mathf.Sin(age * 19f));
            }
            if (lamp != null) lamp.intensity = lampPower * (landed ? Mathf.Clamp01(1f - (age - flight) * 5f) : Mathf.Clamp01(age * 8f));
            if (k < 1f) return;
            if (!landed)
            {
                landed = true;
                core.localScale = Vector3.zero;
                motes.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                arrived?.Invoke();
            }
            if (age > flight + 0.45f) Pools.Despawn(gameObject);
        }
    }
}
