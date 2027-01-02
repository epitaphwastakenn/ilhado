using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-500)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class SfxPlayer : MonoBehaviour
    {
        class Voice
        {
            public AudioSource source;
            public AudioLowPassFilter filter;
            public int id = -1;
            public int priority;
            public float startTime;
            public bool paused;
            public SoundSpace.Heard heard;
            public Vector3 origin;
            public float loudness;
            public float span;
            public float swell = 1f;
        }

        public static SfxPlayer instance { get; private set; }

        public int flatVoiceCount = 16;
        public int spatialVoiceCount = 32;
        public float minDistance = 2f;
        public float maxDistance = 60f;
        public bool logGeneration = true;

        Voice[] flatVoices;
        Voice[] spatialVoices;
        int flatCursor;
        int spatialCursor;
        SfxSettings[] settings;
        AudioClip[][] clips;
        float[] lastPlayTimes;
        float[] recentTimes;
        Vector3[] recentPositions;
        int[] recentCursors;
        internal event System.Action<SfxId, AudioSource> played;
        int[] lastVariants;
        bool frozen;
        float shownShelter;
        int sustained;

        public bool isReady => clips != null;

        const int recentSlots = 6;
        const float closeRange = 6f;
        const float sustainIn = 0.06f;
        const float sustainOut = 0.7f;

        void Awake()
        {
            if (instance != null && instance != this && instance.gameObject.scene == gameObject.scene)
            {
                Destroy(this);
                return;
            }
            instance = this;
            flatVoices = CreateVoices("Sfx2D", flatVoiceCount, false);
            spatialVoices = CreateVoices("Sfx3D", spatialVoiceCount, true);
            GenerateClips();
            if (GetComponent<GunAudio>() == null) gameObject.AddComponent<GunAudio>();
            if (GetComponent<AmbiencePlayer>() == null) gameObject.AddComponent<AmbiencePlayer>();
            if (GetComponent<SoundReverb>() == null) gameObject.AddComponent<SoundReverb>();
            if (GetComponent<WeatherAudio>() == null) gameObject.AddComponent<WeatherAudio>();
            if (GetComponent<MenuMusic>() == null) gameObject.AddComponent<MenuMusic>();
            if (GetComponent<CastleMusic>() == null) gameObject.AddComponent<CastleMusic>();
            if (GetComponent<SeaAir>() == null) gameObject.AddComponent<SeaAir>();
        }

        void Start()
        {
            if (instance == this) AudioListener.volume = GameSettings.masterVolume * EarVeil.gain;
        }

        void Update()
        {
            Refresh();
            if (sustained > 0) Sustain();
            bool freeze = Time.timeScale <= 0f;
            if (freeze == frozen || clips == null) return;
            frozen = freeze;
            Freeze(flatVoices, freeze);
            Freeze(spatialVoices, freeze);
        }

        void Refresh()
        {
            if (SoundSpace.shelter == shownShelter || clips == null) return;
            shownShelter = SoundSpace.shelter;
            for (int i = 0; i < spatialVoices.Length; i++)
            {
                Voice voice = spatialVoices[i];
                if (voice.id < 0 || voice.source == null || !voice.source.isPlaying) continue;
                SoundSpace.Shelter(voice.origin, ref voice.heard);
                Tint(voice);
            }
        }

        void Sustain()
        {
            sustained = 0;
            Sustain(flatVoices, false);
            Sustain(spatialVoices, true);
        }

        void Sustain(Voice[] pool, bool spatial)
        {
            for (int i = 0; i < pool.Length; i++)
            {
                Voice voice = pool[i];
                if (voice.span <= 0f || voice.source == null) continue;
                if (!voice.source.isPlaying && !voice.paused)
                {
                    voice.span = 0f;
                    continue;
                }
                sustained++;
                float age = voice.source.time / Mathf.Max(0.05f, voice.source.pitch);
                if (age >= voice.span)
                {
                    voice.source.Stop();
                    voice.span = 0f;
                    continue;
                }
                voice.swell = Mathf.Clamp01(age / sustainIn) * Mathf.SmoothStep(0f, 1f, (voice.span - age) / sustainOut);
                voice.source.volume = Mathf.Clamp01(voice.loudness * voice.swell * (spatial ? voice.heard.gain : 1f));
            }
        }

        static void Tint(Voice voice)
        {
            voice.source.volume = Mathf.Clamp01(voice.loudness * voice.heard.gain * voice.swell);
            bool muffled = voice.heard.cutoff < 20000f;
            voice.filter.enabled = muffled;
            if (muffled) voice.filter.cutoffFrequency = voice.heard.cutoff;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
            if (clips == null) return;
            foreach (AudioClip[] variants in clips)
            {
                if (variants == null) continue;
                foreach (AudioClip clip in variants)
                {
                    if (clip != null && (clip.hideFlags & HideFlags.DontSave) != 0) Destroy(clip);
                }
            }
            clips = null;
        }

        public void Play(SfxId id, float volume, float pitch) => Trigger(id, volume, pitch, false, Vector3.zero, 0f);

        public void PlayAt(SfxId id, Vector3 position, float volume, float pitch, float range) => Trigger(id, volume, pitch, true, position, range);

        public void SetMasterVolume(float value)
        {
            GameSettings.masterVolume = value;
            AudioListener.volume = GameSettings.masterVolume * EarVeil.gain;
        }

        void Trigger(SfxId id, float volume, float pitch, bool spatial, Vector3 position, float range)
        {
            if (clips == null || volume <= 0f || !isActiveAndEnabled) return;
            int index = (int)id;
            if (index < 0 || index >= clips.Length) return;
            SfxSettings entry = settings[index];
            if (Time.timeScale <= 0f && !entry.unscaled) return;
            if (range <= 0f) range = entry.maxDistance > 0f ? entry.maxDistance : maxDistance;
            bool earKnown = SoundSpace.Listen();
            if (spatial && earKnown && (SoundSpace.ear - position).sqrMagnitude >= range * range) return;
            float now = Time.unscaledTime;
            int channel = spatial ? index + clips.Length : index;
            if (spatial ? Throttled(index, entry, now, position) : now - lastPlayTimes[channel] < entry.minInterval) return;
            AudioClip[] variants = clips[index];
            if (variants == null || variants.Length == 0) return;
            SoundSpace.Heard heard = default;
            if (spatial && !SoundSpace.Resolve(position, range, out heard)) return;
            Voice voice = spatial ? TakeVoice(spatialVoices, ref spatialCursor, index, entry) : TakeVoice(flatVoices, ref flatCursor, index, entry);
            if (voice == null || voice.source == null) return;
            AudioClip clip = variants[PickVariant(index, variants.Length)];
            if (clip == null) return;
            lastPlayTimes[channel] = now;
            if (spatial) Remember(index, now, position);
            AudioSource source = voice.source;
            source.Stop();
            source.clip = clip;
            voice.loudness = volume * entry.volume;
            voice.span = entry.span;
            voice.swell = entry.span > 0f ? 0f : 1f;
            if (entry.span > 0f) sustained++;
            source.volume = Mathf.Clamp01(voice.loudness * voice.swell);
            float variance = entry.pitchVariance > 0f ? Random.Range(-entry.pitchVariance, entry.pitchVariance) : 0f;
            source.pitch = Mathf.Clamp(pitch * entry.tone * (1f + variance), 0.05f, 3f);
            source.priority = Mathf.Clamp(128 - entry.priority * 16, 0, 256);
            source.reverbZoneMix = entry.unscaled ? 0f : spatial ? heard.wet : SoundSpace.earWet;
            if (spatial)
            {
                source.spatialBlend = Mathf.Lerp(Mathf.Clamp01(entry.spatialBlend), 1f, heard.distance / closeRange);
                source.transform.position = heard.position;
                source.maxDistance = range;
                voice.heard = heard;
                voice.origin = position;
                Tint(voice);
            }
            source.Play();
            played?.Invoke(id, source);
            voice.id = index;
            voice.priority = entry.priority;
            voice.startTime = now;
            voice.paused = false;
        }

        bool Throttled(int index, SfxSettings entry, float now, Vector3 position)
        {
            if (entry.minInterval <= 0f) return false;
            float radius = entry.throttleRadius * entry.throttleRadius;
            int start = index * recentSlots;
            for (int i = 0; i < recentSlots; i++)
            {
                if (now - recentTimes[start + i] < entry.minInterval && (recentPositions[start + i] - position).sqrMagnitude <= radius) return true;
            }
            return false;
        }

        void Remember(int index, float now, Vector3 position)
        {
            int slot = index * recentSlots + recentCursors[index];
            recentTimes[slot] = now;
            recentPositions[slot] = position;
            recentCursors[index] = (recentCursors[index] + 1) % recentSlots;
        }

        internal AudioClip[] ClipsOf(SfxId id)
        {
            int index = (int)id;
            return clips != null && index >= 0 && index < clips.Length ? clips[index] : null;
        }

        internal SfxSettings SettingsOf(SfxId id)
        {
            int index = (int)id;
            return settings != null && index >= 0 && index < settings.Length ? settings[index] : null;
        }

        internal int NextVariant(SfxId id, int count) => PickVariant((int)id, count);

        void Freeze(Voice[] pool, bool freeze)
        {
            if (pool == null) return;
            foreach (Voice voice in pool)
            {
                if (voice.source == null || voice.id < 0 || voice.id >= settings.Length) continue;
                if (freeze)
                {
                    if (settings[voice.id].unscaled || !voice.source.isPlaying) continue;
                    voice.source.Pause();
                    voice.paused = true;
                }
                else if (voice.paused)
                {
                    voice.source.UnPause();
                    voice.paused = false;
                }
            }
        }

        Voice TakeVoice(Voice[] pool, ref int cursor, int id, SfxSettings entry)
        {
            if (pool == null || pool.Length == 0) return null;
            int count = pool.Length;
            int free = -1;
            int sameCount = 0;
            int oldestSame = -1;
            for (int n = 0; n < count; n++)
            {
                int index = (cursor + n) % count;
                Voice voice = pool[index];
                if (free >= 0 && voice.id != id) continue;
                if (voice.source == null || (!voice.source.isPlaying && !voice.paused))
                {
                    if (free < 0) free = index;
                    continue;
                }
                if (voice.id != id) continue;
                sameCount++;
                if (oldestSame < 0 || voice.startTime < pool[oldestSame].startTime) oldestSame = index;
            }
            int chosen = free;
            if (entry.maxVoices > 0 && sameCount >= entry.maxVoices) chosen = oldestSame;
            else if (chosen < 0) chosen = FindVictim(pool, cursor, entry.priority);
            if (chosen < 0) return null;
            cursor = (chosen + 1) % count;
            return pool[chosen];
        }

        static int FindVictim(Voice[] pool, int cursor, int priority)
        {
            int best = -1;
            for (int n = 0; n < pool.Length; n++)
            {
                int index = (cursor + n) % pool.Length;
                Voice voice = pool[index];
                if (voice.priority > priority) continue;
                if (best < 0 || voice.priority < pool[best].priority || (voice.priority == pool[best].priority && voice.startTime < pool[best].startTime)) best = index;
            }
            return best;
        }

        int PickVariant(int index, int count)
        {
            if (count <= 1) return 0;
            int variant = (lastVariants[index] + 1 + Random.Range(0, count - 1)) % count;
            lastVariants[index] = variant;
            return variant;
        }

        Voice[] CreateVoices(string label, int count, bool spatial)
        {
            var group = new GameObject(label);
            group.transform.SetParent(transform, false);
            var pool = new Voice[Mathf.Max(1, count)];
            for (int i = 0; i < pool.Length; i++)
            {
                var child = new GameObject(label + "_" + i);
                child.transform.SetParent(group.transform, false);
                var source = child.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = spatial ? 1f : 0f;
                source.rolloffMode = AudioRolloffMode.Custom;
                source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Falloff());
                source.minDistance = minDistance;
                source.maxDistance = maxDistance;
                source.dopplerLevel = 0f;
                AudioLowPassFilter filter = null;
                if (spatial)
                {
                    filter = child.AddComponent<AudioLowPassFilter>();
                    filter.lowpassResonanceQ = 0.9f;
                    filter.enabled = false;
                }
                pool[i] = new Voice { source = source, filter = filter };
            }
            return pool;
        }

        public static AnimationCurve Falloff()
        {
            var curve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.1f, 0.8f), new Keyframe(0.25f, 0.45f), new Keyframe(0.5f, 0.16f), new Keyframe(0.75f, 0.045f), new Keyframe(1f, 0f));
            for (int i = 0; i < curve.length; i++) curve.SmoothTangents(i, 0f);
            return curve;
        }

        void GenerateClips()
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            int count = System.Enum.GetValues(typeof(SfxId)).Length;
            settings = new SfxSettings[count];
            clips = new AudioClip[count][];
            lastPlayTimes = new float[count * 2];
            lastVariants = new int[count];
            recentTimes = new float[count * recentSlots];
            recentPositions = new Vector3[count * recentSlots];
            recentCursors = new int[count];
            for (int i = 0; i < recentTimes.Length; i++) recentTimes[i] = -1000f;
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                var id = (SfxId)i;
                SfxSettings entry = SfxLibrary.SettingsOf(id);
                settings[i] = entry;
                var samples = Resources.LoadAll<AudioClip>("FieldAudio/" + id);
                if (samples.Length == 0 && entry.standInPitch > 0f)
                {
                    samples = Resources.LoadAll<AudioClip>("FieldAudio/" + entry.standIn);
                    entry.tone = entry.standInPitch;
                }
                if (samples.Length > 0)
                {
                    foreach (AudioClip sample in samples)
                    {
                        if (sample.loadState == AudioDataLoadState.Unloaded) sample.LoadAudioData();
                    }
                    clips[i] = samples;
                    lastPlayTimes[i + count] = lastPlayTimes[i] = -1000f;
                    total += samples.Length;
                    continue;
                }
                var variants = new AudioClip[Mathf.Max(1, entry.variants)];
                for (int v = 0; v < variants.Length; v++)
                {
                    variants[v] = SfxSynth.CreateClip(SfxLibrary.RecipeOf(id, v));
                    variants[v].hideFlags = HideFlags.DontSave;
                    total++;
                }
                clips[i] = variants;
                lastPlayTimes[i + count] = lastPlayTimes[i] = -1000f;
            }
            watch.Stop();
            if (logGeneration) Debug.Log($"[Sfx] {total} sons carregados em {watch.Elapsed.TotalMilliseconds:0} ms");
        }
    }
}
