using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public class SoundMuffle : MonoBehaviour
    {
        const float interval = 0.15f;

        public bool carries = true;

        AudioSource source;
        AudioLowPassFilter filter;
        float timer;
        float goal = 22000f;
        float heardGain = 1f;
        float shown = 22000f;
        bool closed;

        public float gain => heardGain;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            if (!TryGetComponent(out filter)) filter = gameObject.AddComponent<AudioLowPassFilter>();
            filter.lowpassResonanceQ = 0.9f;
            filter.cutoffFrequency = goal;
            filter.enabled = false;
        }

        void OnEnable()
        {
            timer = 0f;
            Sense(1f);
        }

        void LateUpdate()
        {
            if (!source.isPlaying) return;
            timer -= Time.deltaTime;
            Sense(1f - Mathf.Exp(-8f * Time.deltaTime));
        }

        void Sense(float share)
        {
            if (timer <= 0f)
            {
                timer = interval;
                bool audible = SoundSpace.Resolve(transform.position, source.maxDistance * 1.2f, carries, out SoundSpace.Heard heard);
                goal = audible ? Mathf.Min(22000f, heard.cutoff) : 300f;
                heardGain = audible ? heard.gain * Detour(heard.distance) : 0f;
                source.reverbZoneMix = source.spatialBlend > 0.5f ? heard.wet : SoundSpace.earWet;
            }
            float next = Mathf.Lerp(shown, Mathf.Min(goal, EarVeil.ceiling), share);
            if (next != shown)
            {
                shown = next;
                filter.cutoffFrequency = next;
            }
            bool muffled = shown < 20000f;
            if (muffled == closed) return;
            closed = muffled;
            filter.enabled = muffled;
        }

        float Detour(float path)
        {
            float straight = Vector3.Distance(SoundSpace.ear, transform.position);
            if (path <= straight + 0.5f) return 1f;
            return Mathf.Min(1f, Falling(path) / Mathf.Max(0.01f, Falling(straight)));
        }

        float Falling(float distance) => Mathf.Clamp01((source.maxDistance - distance) / Mathf.Max(0.1f, source.maxDistance - source.minDistance));
    }
}
