using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class SoundLoop : MonoBehaviour
    {
        public SfxId sound = SfxId.EngineIdle;
        public AudioClip clip;
        public float volume = 1f;
        public float pitch = 1f;
        public float range;
        public float fadeIn = 0.12f;
        public float fadeOut = 0.25f;
        public bool flat;
        public bool carries;
        public bool playOnEnable;
        public bool randomStart = true;

        AudioSource source;
        AudioLowPassFilter filter;
        Transform speaker;
        SfxSettings settings;
        float baseVolume = 1f;
        SoundSpace.Heard heard;
        float level;
        float gain;
        float senseTimer;
        bool wanted;
        bool audible;
        bool paused;
        float shownVolume = -1f;
        float shownPitch = -1f;
        float shownWet = -1f;
        float shownReach = -1f;
        float shownBlend = -1f;
        float shownCutoff = 22000f;
        bool muffled;

        public bool isPlaying => wanted;
        public AudioSource output => source;

        public static SoundLoop Attach(Transform parent, SfxId sound, float range = 0f, float volume = 1f)
        {
            var holder = new GameObject("Som " + sound);
            holder.transform.SetParent(parent, false);
            var loop = holder.AddComponent<SoundLoop>();
            loop.sound = sound;
            loop.range = range;
            loop.volume = volume;
            return loop;
        }

        void OnEnable()
        {
            if (playOnEnable) wanted = true;
        }

        void OnDisable()
        {
            wanted = false;
            Halt();
        }

        public void Play() => wanted = true;

        public void Stop() => wanted = false;

        public void Set(bool playing, float newVolume, float newPitch)
        {
            wanted = playing;
            volume = newVolume;
            pitch = newPitch;
        }

        void LateUpdate()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (!wanted && level <= 0f) return;
            bool frozen = Time.timeScale <= 0f;
            if (frozen != paused)
            {
                paused = frozen;
                if (source != null && frozen) source.Pause();
                else if (source != null) source.UnPause();
            }
            if (frozen || !Prepare()) return;
            float dt = Time.deltaTime;
            level = Mathf.MoveTowards(level, wanted ? 1f : 0f, dt / Mathf.Max(0.01f, wanted ? fadeIn : fadeOut));
            if (level <= 0f)
            {
                Halt();
                return;
            }
            float reach = range > 0f ? range : settings.maxDistance;
            if (flat)
            {
                Voice(0f, Mathf.Clamp01(level * volume * baseVolume), SoundSpace.earWet);
                if (!source.isPlaying) Begin();
                return;
            }
            senseTimer -= dt;
            if (senseTimer <= 0f)
            {
                bool first = !audible;
                senseTimer = 0.15f;
                audible = SoundSpace.Resolve(transform.position, reach, carries || SoundSpace.Carries(reach), out SoundSpace.Heard sensed);
                if (audible) heard = sensed;
                if (first && audible)
                {
                    gain = heard.gain;
                    speaker.position = heard.position;
                    Cut(Mathf.Min(22000f, heard.cutoff));
                }
            }
            gain = Mathf.MoveTowards(gain, audible ? heard.gain : 0f, dt * 3f);
            if (!audible && gain <= 0.001f)
            {
                if (source.isPlaying) source.Stop();
                return;
            }
            speaker.position = heard.direct ? transform.position : Vector3.Lerp(speaker.position, heard.position, 1f - Mathf.Exp(-8f * dt));
            if (reach != shownReach)
            {
                shownReach = reach;
                source.maxDistance = reach;
            }
            Voice(1f, Mathf.Clamp01(level * volume * baseVolume * gain), heard.wet);
            Cut(Mathf.Lerp(shownCutoff, Mathf.Min(22000f, heard.cutoff), 1f - Mathf.Exp(-7f * dt)));
            bool closed = shownCutoff < 20000f;
            if (closed != muffled)
            {
                muffled = closed;
                filter.enabled = closed;
            }
            if (!source.isPlaying) Begin();
        }

        void Voice(float blend, float loudness, float wet)
        {
            float tone = Mathf.Clamp(pitch, 0.05f, 3f);
            if (tone != shownPitch)
            {
                shownPitch = tone;
                source.pitch = tone;
            }
            if (blend != shownBlend)
            {
                shownBlend = blend;
                source.spatialBlend = blend;
            }
            if (loudness != shownVolume)
            {
                shownVolume = loudness;
                source.volume = loudness;
            }
            if (wet == shownWet) return;
            shownWet = wet;
            source.reverbZoneMix = wet;
        }

        void Cut(float cutoff)
        {
            if (cutoff == shownCutoff) return;
            shownCutoff = cutoff;
            filter.cutoffFrequency = cutoff;
        }

        void Begin()
        {
            if (source.clip == null) return;
            source.time = randomStart ? Random.Range(0f, source.clip.length * 0.95f) : 0f;
            source.Play();
        }

        void Halt()
        {
            level = 0f;
            audible = false;
            gain = 0f;
            senseTimer = 0f;
            if (source != null) source.Stop();
        }

        bool Prepare()
        {
            if (source != null) return source.clip != null;
            SfxPlayer player = SfxPlayer.instance;
            if (player == null || !player.isReady) return false;
            settings = player.SettingsOf(sound);
            baseVolume = clip != null ? 1f : settings.volume;
            AudioClip[] clips = player.ClipsOf(sound);
            speaker = new GameObject("Alto-falante").transform;
            speaker.SetParent(transform, false);
            source = speaker.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.dopplerLevel = 0f;
            source.minDistance = 1f;
            source.rolloffMode = AudioRolloffMode.Custom;
            source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, SfxPlayer.Falloff());
            source.priority = Mathf.Clamp(112 - settings.priority * 14, 0, 256);
            source.clip = clip != null ? clip : clips != null && clips.Length > 0 ? clips[Random.Range(0, clips.Length)] : null;
            filter = speaker.gameObject.AddComponent<AudioLowPassFilter>();
            filter.cutoffFrequency = 22000f;
            filter.lowpassResonanceQ = 0.9f;
            filter.enabled = false;
            return source.clip != null;
        }
    }
}
