using UnityEngine;

namespace Ilhado
{
    public class FortalezaVirote : MonoBehaviour, IPoolable
    {
        const float plowSeconds = 0.24f;
        const float buriedAngle = 24f;

        public Transform shaft;
        public Transform glow;
        public ParticleSystem trail;
        public ParticleSystem soil;

        Vector3 start;
        Vector3 entry;
        Vector3 end;
        float flight;
        float fuse;
        float age;
        bool high;
        bool active;
        bool plowing;

        public void OnSpawned()
        {
            active = false;
            plowing = false;
            if (glow != null) glow.localScale = Vector3.one;
        }

        public void OnDespawned()
        {
            active = false;
            if (trail != null) trail.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (soil != null) soil.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Fly(Vector3 from, Vector3 first, Vector3 last, float speed, float stay, bool overhead)
        {
            start = from;
            entry = first;
            end = last;
            high = overhead;
            fuse = stay;
            flight = Mathf.Max(0.03f, Vector3.Distance(from, high ? last : first) / Mathf.Max(1f, speed));
            age = 0f;
            plowing = false;
            active = true;
            transform.localScale = Vector3.one;
            if (trail != null) trail.Play(true);
            Place();
        }

        void Update()
        {
            if (!active) return;
            age += Time.deltaTime;
            Place();
            float life = high || fuse <= 0f ? flight : flight + plowSeconds + fuse;
            if (age < life) return;
            active = false;
            Pools.Despawn(gameObject);
        }

        void Place()
        {
            if (age < flight || high)
            {
                Vector3 goal = high ? end : entry;
                Vector3 way = goal - start;
                transform.SetPositionAndRotation(Vector3.Lerp(start, goal, age / flight), Quaternion.LookRotation(way));
                return;
            }
            Vector3 along = end - entry;
            Vector3 flat = new Vector3(along.x, 0f, along.z);
            if (flat.sqrMagnitude < 0.01f) flat = transform.forward;
            float k = Mathf.Clamp01((age - flight) / plowSeconds);
            float eased = 1f - (1f - k) * (1f - k);
            Quaternion lying = Quaternion.LookRotation(flat) * Quaternion.Euler(buriedAngle, 0f, 0f);
            float ring = Mathf.Exp(-(age - flight - plowSeconds) * 9f) * Mathf.Sin((age - flight - plowSeconds) * 60f) * 5f;
            transform.SetPositionAndRotation(Vector3.Lerp(entry, end, eased) + Vector3.up * 0.75f, k < 1f ? lying : lying * Quaternion.Euler(ring, 0f, 0f));
            if (!plowing)
            {
                plowing = true;
                if (soil != null) soil.Play(true);
                if (trail != null) trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            if (k >= 1f && soil != null && soil.isEmitting) soil.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (glow == null) return;
            float left = Mathf.Clamp01((flight + plowSeconds + fuse - age) / Mathf.Max(0.1f, fuse));
            float throb = Mathf.Max(0f, Mathf.Sin(age * Mathf.Lerp(46f, 12f, left)));
            glow.localScale = Vector3.one * (1f + (1f - left) * 0.9f + throb * 0.35f);
        }
    }
}
