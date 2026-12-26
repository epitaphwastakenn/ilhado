using UnityEngine;

namespace Ilhado
{
    public class GalleonRaider : MonoBehaviour, IPoolable
    {
        const float hangHeight = 13.2f;
        const float hangReach = 8.2f;
        const float ropeLength = 12.05f;
        const float firstAngle = -34f;
        const float lastAngle = 66f;
        const float wake = 0.35f;

        public Transform body;
        public Transform rope;
        public ParticleSystem mist;

        Vector3 origin;
        Vector3 direction;
        float wait;
        float swing;
        float age;
        bool active;
        bool cried;

        public void OnSpawned()
        {
            active = false;
            transform.localScale = Vector3.one * 0.01f;
        }

        public void OnDespawned() => active = false;

        public void Board(Vector3 deckSide, Vector3 way, float seconds, float duration)
        {
            origin = deckSide;
            direction = way;
            wait = Mathf.Max(0.1f, seconds);
            swing = Mathf.Max(0.1f, duration);
            age = 0f;
            active = true;
            cried = false;
            if (mist != null) mist.Play(true);
            Apply();
        }

        void LateUpdate()
        {
            if (!active) return;
            age += Time.deltaTime;
            if (age >= wait + swing + 0.5f)
            {
                active = false;
                Pools.Despawn(gameObject);
                return;
            }
            Apply();
        }

        void Apply()
        {
            float ready = Mathf.Clamp01(age / wake);
            float t = Mathf.Clamp01((age - wait) / swing);
            float gone = Mathf.Clamp01((age - wait - swing) / 0.5f);
            if (!cried && t > 0f)
            {
                cried = true;
                BossFx.Sound(SfxId.GhostWail, transform.position, 0.55f, Random.Range(1.05f, 1.3f), 60f);
                BossFx.Sound(SfxId.Whoosh, transform.position, 0.6f, Random.Range(0.75f, 0.95f), 45f);
            }
            float eased = t < 0.5f ? 1.9f * t * t + 0.05f * t : 1f - 1.9f * (1f - t) * (1f - t) - 0.05f * (1f - t);
            float angle = Mathf.Lerp(firstAngle, lastAngle, eased + gone * 0.12f) * Mathf.Deg2Rad;
            float length = Mathf.Lerp(ropeLength * 0.78f, ropeLength, Mathf.Clamp01(t * 3.2f)) - gone * 1.5f;
            float sway = t <= 0f ? Mathf.Sin(age * 3.1f + origin.x) * 0.12f : 0f;
            Vector3 pivot = origin + direction * hangReach + Vector3.up * hangHeight;
            Vector3 hang = direction * Mathf.Sin(angle + sway * 0.2f) - Vector3.up * Mathf.Cos(angle + sway * 0.2f);
            Vector3 hands = pivot + hang * length;
            float size = ready * (1f - gone) * 1.75f;
            transform.localScale = Vector3.one * Mathf.Max(0.01f, size);
            transform.SetPositionAndRotation(hands, Quaternion.LookRotation(direction, Vector3.Slerp(Vector3.up, -hang, 0.75f)));
            if (body != null) body.localRotation = Quaternion.Euler(Mathf.Lerp(-12f, 46f, Mathf.Clamp01(t * 2.4f)) - gone * 30f, 0f, 0f);
            if (rope == null) return;
            rope.position = hands;
            rope.rotation = Quaternion.LookRotation(pivot - hands);
            rope.localScale = new Vector3(1f, 1f, length / Mathf.Max(0.01f, size));
        }
    }
}
