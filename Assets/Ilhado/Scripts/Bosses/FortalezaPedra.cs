using UnityEngine;

namespace Ilhado
{
    public class FortalezaPedra : MonoBehaviour, IPoolable
    {
        const float linger = 1.6f;

        public Transform stone;
        public ParticleSystem dust;

        Transform hand;
        Vector3 from;
        Vector3 to;
        Vector3 axis;
        float hold;
        float flight;
        float age;
        bool active;

        public void OnSpawned()
        {
            active = false;
        }

        public void OnDespawned()
        {
            active = false;
            hand = null;
            if (dust != null) dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Fly(Transform holder, Vector3 target, float held, float seconds)
        {
            hand = holder;
            from = holder != null ? holder.position : transform.position;
            to = target;
            hold = held;
            flight = Mathf.Max(held + 0.2f, seconds);
            age = 0f;
            axis = Random.onUnitSphere;
            active = true;
            if (dust != null) dust.Play(true);
            Place();
        }

        void Update()
        {
            if (!active) return;
            age += Time.deltaTime;
            Place();
            if (age < flight + linger) return;
            active = false;
            Pools.Despawn(gameObject);
        }

        void Place()
        {
            if (age < hold && hand != null)
            {
                from = hand.TransformPoint(new Vector3(0f, -0.8f, 0.2f));
                transform.position = from;
                stone.localRotation = hand.rotation;
                return;
            }
            float t = Mathf.Clamp01((age - hold) / (flight - hold));
            Vector3 place = Vector3.Lerp(from, to + Vector3.up * 0.45f, t);
            place.y += 4f * Mathf.Clamp(Vector3.Distance(from, to) * 0.13f, 1.2f, 5f) * t * (1f - t);
            if (t >= 1f)
            {
                if (dust != null && dust.isEmitting) dust.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                place.y -= Mathf.Max(0f, age - flight - linger * 0.55f) * 1.4f;
            }
            else stone.localRotation = Quaternion.AngleAxis(age * 420f, axis);
            transform.position = place;
        }
    }
}
