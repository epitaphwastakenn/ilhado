using UnityEngine;

namespace Ilhado
{
    public class LightFlash : MonoBehaviour, IPoolable
    {
        public Light target;
        public float lifetime = 0.08f;
        public float peakIntensity = 4f;
        public float baseRange = 7f;
        public bool scaleRangeWithTransform = true;
        public float minRangeScale = 0.6f;
        public float maxRangeScale = 2.5f;
        public bool playOnEnable = true;

        const float nightBoost = 2.2f;
        const float nightRange = 1.5f;

        float elapsed;
        bool playing;

        void Awake()
        {
            if (target == null) target = GetComponent<Light>();
            if (target == null) return;
            if (peakIntensity <= 0f) peakIntensity = target.intensity;
            if (baseRange <= 0f) baseRange = target.range;
            target.enabled = false;
        }

        void OnEnable()
        {
            if (playOnEnable) Play();
        }

        void OnDisable()
        {
            Stop();
        }

        public void OnSpawned()
        {
            Play();
        }

        public void OnDespawned()
        {
            Stop();
        }

        public void Play()
        {
            if (target == null) return;
            elapsed = 0f;
            playing = true;
            target.enabled = true;
            Apply(1f);
        }

        public void Stop()
        {
            playing = false;
            if (target != null) target.enabled = false;
        }

        void Update()
        {
            if (!playing) return;
            elapsed += Time.deltaTime;
            float t = lifetime > 0f ? elapsed / lifetime : 1f;
            if (t >= 1f)
            {
                Stop();
                return;
            }
            float fade = 1f - t;
            Apply(fade * fade);
        }

        void Apply(float strength)
        {
            float night = Game.dayNight != null ? Mathf.Max(Game.dayNight.nightBlend, Game.dayNight.caveDarkness) : 0f;
            target.intensity = peakIntensity * strength * Mathf.Lerp(1f, nightBoost, night);
            float scale = scaleRangeWithTransform ? Mathf.Clamp(transform.lossyScale.x, minRangeScale, maxRangeScale) : 1f;
            target.range = baseRange * scale * Mathf.Lerp(1f, nightRange, night);
        }
    }
}
