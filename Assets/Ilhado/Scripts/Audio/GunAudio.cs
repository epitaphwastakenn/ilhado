using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum GunVoice : byte
    {
        Pistol,
        Revolver,
        Smg,
        Rifle,
        Lever,
        Hunting,
        Fifty,
        Shotgun,
        Lmg,
        Bow,
        Minigun,
        Railgun,
        Rocket,
        Suppressed,
        Tank,
        Autocannon,
        SiegeBow,
        Shards
    }

    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class GunAudio : MonoBehaviour
    {
        struct Profile
        {
            public SfxId close;
            public SfxId near;
            public SfxId far;
            public SfxId tail;
            public float range;
            public bool hasFar;
            public bool hasTail;

            public Profile(SfxId close, SfxId near, SfxId far, SfxId tail, float range)
            {
                this.close = close;
                this.near = near;
                this.far = far;
                this.tail = tail;
                this.range = range;
                hasFar = far != near;
                hasTail = tail != near;
            }
        }

        class Voice
        {
            public AudioSource source;
            public AudioLowPassFilter filter;
            public int emitter = int.MinValue;
            public int rank;
            public bool tail;
            public bool paused;
            public double start;
            public double end;
            public float volume;
            public float fadeAt = -1f;
            public float fadeLength;
            public Vector3 origin;
            public float freeCutoff;
            public float veil = 1f;
        }

        class Emitter
        {
            public Voice tail;
            public double tailStart = -100.0;
            public Voice farTail;
            public double farTailStart = -100.0;
            public float seen;
        }

        static readonly Profile[] profiles =
        {
            new Profile(SfxId.GunPistolClose, SfxId.GunPistolNear, SfxId.GunPistolFar, SfxId.GunTailSmall, 350f),
            new Profile(SfxId.GunRevolverClose, SfxId.GunRevolverNear, SfxId.GunRevolverFar, SfxId.GunTailMedium, 430f),
            new Profile(SfxId.GunSmgClose, SfxId.GunSmgNear, SfxId.GunSmgFar, SfxId.GunTailSmall, 400f),
            new Profile(SfxId.GunRifleClose, SfxId.GunRifleNear, SfxId.GunRifleFar, SfxId.GunTailMedium, 700f),
            new Profile(SfxId.GunLeverClose, SfxId.GunLeverNear, SfxId.GunLeverFar, SfxId.GunTailMedium, 650f),
            new Profile(SfxId.GunHuntingClose, SfxId.GunHuntingNear, SfxId.GunHuntingFar, SfxId.GunTailLarge, 850f),
            new Profile(SfxId.GunFiftyClose, SfxId.GunFiftyNear, SfxId.GunFiftyFar, SfxId.GunTailLarge, 1000f),
            new Profile(SfxId.GunShotgunClose, SfxId.GunShotgunNear, SfxId.GunShotgunFar, SfxId.GunTailLarge, 450f),
            new Profile(SfxId.GunLmgClose, SfxId.GunLmgNear, SfxId.GunLmgFar, SfxId.GunTailMedium, 700f),
            new Profile(SfxId.ShootBow, SfxId.ShootBow, SfxId.ShootBow, SfxId.ShootBow, 40f),
            new Profile(SfxId.MinigunShot, SfxId.MinigunShot, SfxId.GunLmgFar, SfxId.GunTailMedium, 700f),
            new Profile(SfxId.RailShot, SfxId.RailShot, SfxId.GunFiftyFar, SfxId.GunTailLarge, 900f),
            new Profile(SfxId.RocketLaunch, SfxId.RocketLaunch, SfxId.GunShotgunFar, SfxId.GunTailLarge, 450f),
            new Profile(SfxId.GunSuppressedClose, SfxId.GunSuppressedNear, SfxId.GunSuppressedNear, SfxId.GunSuppressedNear, 75f),
            new Profile(SfxId.TankShot, SfxId.TankShot, SfxId.GunFiftyFar, SfxId.GunTailLarge, 1100f),
            new Profile(SfxId.AutocannonShot, SfxId.AutocannonShot, SfxId.GunFiftyFar, SfxId.GunTailLarge, 900f),
            new Profile(SfxId.CrossbowShot, SfxId.CrossbowShot, SfxId.CrossbowShot, SfxId.CrossbowShot, 60f),
            new Profile(SfxId.ShardShot, SfxId.ShardShot, SfxId.GunShotgunFar, SfxId.GunTailLarge, 420f)
        };

        public static GunAudio instance { get; private set; }

        public int voiceCount = 40;
        public float referenceDistance = 8f;
        public float rolloffExponent = 0.42f;
        public float rangeFade = 0.3f;
        public float farBlendStart = 55f;
        public float farBlendEnd = 240f;
        public float tailBlendStart = 90f;
        public float tailBlendEnd = 320f;
        public float delayStart = 40f;
        public float delayFull = 65f;
        public float speedOfSound = 343f;
        public float lowPassStart = 14f;
        public float lowPassExponent = 0.85f;
        public float minCutoff = 650f;
        public float localVolume = 0.74f;
        public float localTailVolume = 0.8f;
        public float remoteTailVolume = 0.9f;
        public float farTailVolume = 1.6f;
        public float farVolume = 3.4f;
        public float tailRetrigger = 0.3f;
        public float tailFadeOut = 0.35f;
        public int maxReportsPerEmitter = 3;
        public float explosionReference = 14f;
        public float shellRange = 18f;

        readonly Dictionary<int, Emitter> emitters = new Dictionary<int, Emitter>(32);
        readonly List<int> staleEmitters = new List<int>(16);
        Voice[] voices;
        AudioListener cachedListener;
        float nextListenerSearch;
        float nextPrune;
        bool frozen;
        float launchWet;
        Vector3 launchFrom;
        float launchCutoff;
        float shownShelter;

        public int activeVoices
        {
            get
            {
                if (voices == null) return 0;
                double now = AudioSettings.dspTime;
                int count = 0;
                for (int i = 0; i < voices.Length; i++)
                {
                    if (voices[i].end > now) count++;
                }
                return count;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(this);
                return;
            }
            instance = this;
            CreateVoices();
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        void CreateVoices()
        {
            var group = new GameObject("SfxGuns");
            group.transform.SetParent(transform, false);
            var flat = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
            voices = new Voice[Mathf.Max(8, voiceCount)];
            for (int i = 0; i < voices.Length; i++)
            {
                var child = new GameObject("Gun_" + i);
                child.transform.SetParent(group.transform, false);
                var source = child.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.dopplerLevel = 0f;
                source.rolloffMode = AudioRolloffMode.Custom;
                source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, flat);
                source.minDistance = 1f;
                source.maxDistance = 5000f;
                source.priority = 32;
                var filter = child.AddComponent<AudioLowPassFilter>();
                filter.cutoffFrequency = 22000f;
                filter.lowpassResonanceQ = 1f;
                filter.enabled = false;
                voices[i] = new Voice { source = source, filter = filter };
            }
        }

        void Update()
        {
            if (voices == null) return;
            bool freeze = Time.timeScale <= 0f;
            if (freeze != frozen)
            {
                frozen = freeze;
                Freeze(freeze);
            }
            Refresh();
            float now = Time.unscaledTime;
            for (int i = 0; i < voices.Length; i++)
            {
                Voice voice = voices[i];
                if (voice.fadeAt < 0f) continue;
                float t = (now - voice.fadeAt) / Mathf.Max(0.005f, voice.fadeLength);
                if (t >= 1f)
                {
                    Silence(voice);
                    continue;
                }
                voice.source.volume = voice.volume * (1f - t);
            }
            if (now >= nextPrune) Prune(now);
        }

        void Refresh()
        {
            if (SoundSpace.shelter == shownShelter) return;
            shownShelter = SoundSpace.shelter;
            double now = AudioSettings.dspTime;
            for (int i = 0; i < voices.Length; i++)
            {
                Voice voice = voices[i];
                if (voice.end <= now || voice.source.spatialBlend < 0.5f) continue;
                float veil = SoundSpace.Veil(voice.origin);
                voice.volume *= veil / voice.veil;
                voice.veil = veil;
                if (voice.fadeAt < 0f) voice.source.volume = voice.volume;
                float cutoff = veil < 1f ? Mathf.Min(voice.freeCutoff, SoundSpace.shelterCeiling) : voice.freeCutoff;
                voice.filter.enabled = cutoff < 20000f;
                voice.filter.cutoffFrequency = cutoff;
            }
        }

        void Freeze(bool freeze)
        {
            for (int i = 0; i < voices.Length; i++)
            {
                Voice voice = voices[i];
                if (freeze)
                {
                    if (!voice.source.isPlaying) continue;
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

        void Prune(float now)
        {
            nextPrune = now + 5f;
            staleEmitters.Clear();
            foreach (KeyValuePair<int, Emitter> pair in emitters)
            {
                if (now - pair.Value.seen > 12f) staleEmitters.Add(pair.Key);
            }
            for (int i = 0; i < staleEmitters.Count; i++) emitters.Remove(staleEmitters[i]);
        }

        public static GunVoice VoiceOf(WeaponDefinition weapon) => weapon == null ? GunVoice.Rifle : weapon.voice;

        public static float PitchOf(WeaponDefinition weapon) => weapon == null ? 1f : weapon.voicePitch;

        public static void Owner(WeaponDefinition weapon, int emitter)
        {
            if (instance == null) return;
            instance.PlayOwner(VoiceOf(weapon), PitchOf(weapon), emitter, weapon != null ? weapon.voiceVolume : 1f, true);
            if (weapon != null && weapon.layerVolume > 0f) instance.PlayOwner(weapon.layerVoice, weapon.layerPitch, LayerEmitter(emitter), weapon.layerVolume, false);
        }

        public static void Owner(GunVoice voice, float pitch, int emitter)
        {
            if (instance != null) instance.PlayOwner(voice, pitch, emitter, 1f, true);
        }

        public static void Remote(WeaponDefinition weapon, Vector3 position, int emitter)
        {
            if (instance == null) return;
            instance.PlayShot(VoiceOf(weapon), position, PitchOf(weapon), emitter, weapon != null ? weapon.voiceVolume : 1f, true);
            if (weapon != null && weapon.layerVolume > 0f) instance.PlayShot(weapon.layerVoice, position, weapon.layerPitch, LayerEmitter(emitter), weapon.layerVolume, false);
        }

        public static void Shot(GunVoice voice, Vector3 position, float pitch, int emitter, float loudness)
        {
            if (instance != null) instance.PlayShot(voice, position, pitch, emitter, loudness, true);
        }

        public static void Blast(Vector3 position, float radius, bool large)
        {
            if (instance != null) instance.PlayBlast(position, radius, large);
        }

        public static void Shell(Vector3 position, bool hull, float delay, float volume)
        {
            if (instance != null) instance.PlayShell(position, hull, delay, volume);
        }

        static int LayerEmitter(int emitter) => emitter ^ 0x40000000;

        public static int EmitterOfPlayer(ulong clientId) => (int)(clientId & 0xFFFFF) + 1;

        public static int EmitterOfObject(ulong objectId) => (int)(objectId & 0xFFFFF) + 0x200000;

        public static float SoundDelay(float distance)
        {
            GunAudio audio = instance;
            if (audio == null) return 0f;
            return (float)audio.Delay(distance);
        }

        public bool TryListener(out Vector3 position)
        {
            PlayerAgent local = Game.localPlayer;
            if (local != null && local.cameraRig != null && local.cameraRig.worldCamera != null)
            {
                position = local.cameraRig.worldCamera.transform.position;
                return true;
            }
            if ((cachedListener == null || !cachedListener.isActiveAndEnabled) && Time.unscaledTime >= nextListenerSearch)
            {
                nextListenerSearch = Time.unscaledTime + 1f;
                cachedListener = FindAnyObjectByType<AudioListener>();
            }
            if (cachedListener != null && cachedListener.isActiveAndEnabled)
            {
                position = cachedListener.transform.position;
                return true;
            }
            position = Vector3.zero;
            return false;
        }

        void PlayOwner(GunVoice gun, float pitch, int emitter, float loudness, bool tail)
        {
            Profile profile = profiles[(int)gun];
            SoundSpace.Listen();
            launchWet = SoundSpace.earWet;
            LimitReports(emitter);
            Launch(profile.close, emitter, 3, false, false, Vector3.zero, localVolume * loudness, pitch, 22000f, 0f, 0.0);
            if (!tail || !profile.hasTail) return;
            Emitter state = EmitterOf(emitter);
            double begin = AudioSettings.dspTime;
            state.tail = Retrigger(state.tail, ref state.tailStart, begin, profile.tail, emitter, 2, false, Vector3.zero, localTailVolume * loudness, pitch, 22000f, 0f, 0.0);
        }

        void PlayShot(GunVoice gun, Vector3 position, float pitch, int emitter, float loudness, bool tail)
        {
            if (!SoundSpace.Listen()) return;
            Vector3 source = position;
            Profile profile = profiles[(int)gun];
            float range = profile.range * Mathf.Clamp(loudness, 0.3f, 1.5f);
            if (!SoundSpace.Resolve(position, range, true, out SoundSpace.Heard heard)) return;
            float distance = heard.distance;
            position = heard.position;
            launchWet = heard.wet;
            launchFrom = source;
            float gain = Gain(distance, range, referenceDistance) * Mathf.Min(1f, loudness) * heard.gain;
            if (gain <= 0.003f) return;
            double delay = Delay(distance);
            float cutoff = Mathf.Min(Cutoff(distance), heard.cutoff);
            launchCutoff = Mathf.Min(Cutoff(distance), heard.freeCutoff);
            float blend = profile.hasFar ? Smooth(farBlendStart, farBlendEnd, distance) : 0f;
            float nearWeight = Mathf.Cos(blend * Mathf.PI * 0.5f);
            float farWeight = Mathf.Sin(blend * Mathf.PI * 0.5f);
            float spread = Mathf.Lerp(0f, 70f, Smooth(40f, 400f, distance));
            LimitReports(emitter);
            if (nearWeight > 0.02f) Launch(profile.near, emitter, 2, false, true, position, gain * nearWeight, pitch, cutoff, spread, delay);
            if (farWeight > 0.02f) Launch(profile.far, emitter, 1, false, true, position, gain * farWeight * Mathf.Lerp(1.5f, farVolume, Smooth(140f, 450f, distance)), pitch, cutoff, spread, delay);
            if (!tail || !profile.hasTail) return;
            Emitter state = EmitterOf(emitter);
            float tailBlend = Smooth(tailBlendStart, tailBlendEnd, distance);
            float tailNear = Mathf.Cos(tailBlend * Mathf.PI * 0.5f);
            float tailFar = Mathf.Sin(tailBlend * Mathf.PI * 0.5f);
            double begin = AudioSettings.dspTime + delay;
            float tailSpread = Mathf.Lerp(60f, 160f, tailBlend);
            if (tailNear > 0.02f) state.tail = Retrigger(state.tail, ref state.tailStart, begin, profile.tail, emitter, 1, true, position, gain * tailNear * remoteTailVolume, pitch, cutoff, tailSpread, delay);
            if (tailFar > 0.02f) state.farTail = Retrigger(state.farTail, ref state.farTailStart, begin, SfxId.GunTailFar, emitter, 1, true, position, gain * tailFar * farTailVolume, pitch, cutoff, 160f, delay);
        }

        void PlayBlast(Vector3 position, float radius, bool large)
        {
            if (!SoundSpace.Listen()) return;
            float range = large ? Mathf.Clamp(radius * 170f, 450f, 950f) : Mathf.Clamp(radius * 90f, 120f, 300f);
            Vector3 origin = position;
            if (!SoundSpace.Resolve(position, range, true, out SoundSpace.Heard heard)) return;
            float distance = heard.distance;
            position = heard.position;
            launchWet = heard.wet;
            launchFrom = origin;
            float gain = Gain(distance, range, large ? explosionReference : referenceDistance) * (large ? 1f : 0.5f) * heard.gain;
            if (gain <= 0.003f) return;
            double delay = Delay(distance);
            float cutoff = Mathf.Min(Cutoff(distance), heard.cutoff);
            launchCutoff = Mathf.Min(Cutoff(distance), heard.freeCutoff);
            float pitch = Random.Range(0.94f, 1.06f) * (large ? Mathf.Lerp(1.08f, 0.8f, Mathf.InverseLerp(3f, 7f, radius)) : 1.3f);
            int emitter = Mathf.RoundToInt(origin.x * 0.5f) * 73856093 ^ Mathf.RoundToInt(origin.z * 0.5f) * 19349663;
            float blend = large ? Smooth(70f, 320f, distance) : 0f;
            float nearWeight = Mathf.Cos(blend * Mathf.PI * 0.5f);
            float farWeight = Mathf.Sin(blend * Mathf.PI * 0.5f);
            float spread = Mathf.Lerp(30f, 140f, Smooth(20f, 300f, distance));
            if (nearWeight > 0.02f) Launch(SfxId.Explosion, emitter, 3, false, true, position, gain * nearWeight, pitch, cutoff, spread, delay);
            if (farWeight > 0.02f) Launch(SfxId.ExplosionFar, emitter, 2, false, true, position, gain * farWeight * farVolume * 0.54f, pitch, cutoff, spread, delay);
        }

        void PlayShell(Vector3 position, bool hull, float delay, float volume)
        {
            if (!TryListener(out Vector3 ear)) return;
            float distance = Vector3.Distance(ear, position);
            if (distance >= shellRange) return;
            float gain = volume * (1f - distance / shellRange);
            launchWet = SoundSpace.earWet;
            launchFrom = position;
            launchCutoff = 22000f;
            float veil = SoundSpace.Veil(position);
            Launch(hull ? SfxId.ShellHull : SfxId.ShellBrass, 0, 0, false, true, position, gain * veil, Random.Range(0.92f, 1.1f), veil < 1f ? SoundSpace.shelterCeiling : 22000f, 0f, Mathf.Max(0f, delay));
        }

        Voice Retrigger(
            Voice current,
            ref double started,
            double begin,
            SfxId id,
            int emitter,
            int rank,
            bool spatial,
            Vector3 position,
            float volume,
            float pitch,
            float cutoff,
            float spread,
            double delay
        )
        {
            bool alive = current != null && current.emitter == emitter && current.tail && current.end > AudioSettings.dspTime && current.fadeAt < 0f;
            if (alive && begin - started < tailRetrigger) return current;
            if (alive) Fade(current, tailFadeOut);
            Voice voice = Launch(id, emitter, rank, true, spatial, position, volume, pitch, cutoff, spread, delay);
            if (voice != null) started = begin;
            return voice;
        }

        Voice Launch(
            SfxId id,
            int emitter,
            int rank,
            bool tail,
            bool spatial,
            Vector3 position,
            float volume,
            float pitch,
            float cutoff,
            float spread,
            double delay
        )
        {
            SfxPlayer player = SfxPlayer.instance;
            if (player == null || voices == null || volume <= 0.002f || frozen) return null;
            AudioClip[] clips = player.ClipsOf(id);
            if (clips == null || clips.Length == 0) return null;
            Voice voice = Take(rank);
            if (voice == null) return null;
            AudioClip clip = clips[player.NextVariant(id, clips.Length)];
            if (clip == null) return null;
            SfxSettings entry = player.SettingsOf(id);
            float variance = entry != null ? entry.pitchVariance : 0f;
            float level = Mathf.Clamp01(volume * (entry != null ? entry.volume : 1f));
            AudioSource source = voice.source;
            source.Stop();
            source.clip = clip;
            source.pitch = Mathf.Clamp(pitch * (1f + Random.Range(-variance, variance)), 0.3f, 2.5f);
            source.volume = level;
            source.spatialBlend = spatial ? 1f : 0f;
            source.spread = spread;
            source.reverbZoneMix = launchWet;
            source.transform.position = position;
            bool filtered = cutoff < 20000f;
            voice.filter.enabled = filtered;
            if (filtered) voice.filter.cutoffFrequency = cutoff;
            double begin = AudioSettings.dspTime + delay;
            if (delay > 0.004) source.PlayScheduled(begin);
            else source.Play();
            voice.emitter = emitter;
            voice.rank = rank;
            voice.tail = tail;
            voice.start = begin;
            voice.end = begin + clip.length / Mathf.Max(0.05f, source.pitch) + 0.05;
            voice.volume = level;
            voice.origin = launchFrom;
            voice.freeCutoff = spatial ? launchCutoff : 22000f;
            voice.veil = spatial ? SoundSpace.Veil(launchFrom) : 1f;
            voice.fadeAt = -1f;
            voice.paused = false;
            return voice;
        }

        Voice Take(int rank)
        {
            double now = AudioSettings.dspTime;
            Voice best = null;
            for (int i = 0; i < voices.Length; i++)
            {
                Voice voice = voices[i];
                if (voice.end <= now && voice.fadeAt < 0f) return voice;
                if (voice.rank > rank) continue;
                if (best == null || voice.rank < best.rank || (voice.rank == best.rank && voice.start < best.start)) best = voice;
            }
            if (best != null) Silence(best);
            return best;
        }

        void LimitReports(int emitter)
        {
            double now = AudioSettings.dspTime;
            int count = 0;
            Voice oldest = null;
            for (int i = 0; i < voices.Length; i++)
            {
                Voice voice = voices[i];
                if (voice.emitter != emitter || voice.tail || voice.end <= now || voice.fadeAt >= 0f) continue;
                count++;
                if (oldest == null || voice.start < oldest.start) oldest = voice;
            }
            if (count >= maxReportsPerEmitter && oldest != null) Fade(oldest, 0.05f);
        }

        void Fade(Voice voice, float length)
        {
            if (voice.fadeAt >= 0f) return;
            voice.fadeAt = Time.unscaledTime;
            voice.fadeLength = length;
        }

        void Silence(Voice voice)
        {
            voice.source.Stop();
            voice.fadeAt = -1f;
            voice.end = 0.0;
            voice.emitter = int.MinValue;
            voice.paused = false;
        }

        Emitter EmitterOf(int key)
        {
            if (!emitters.TryGetValue(key, out Emitter state))
            {
                state = new Emitter();
                emitters[key] = state;
            }
            state.seen = Time.unscaledTime;
            return state;
        }

        float Gain(float distance, float range, float reference)
        {
            float d = Mathf.Max(distance, reference);
            float gain = Mathf.Pow(reference / d, rolloffExponent);
            float fade = 1f - Smooth(range * (1f - rangeFade), range, distance);
            return gain * fade;
        }

        double Delay(float distance) => distance / speedOfSound * Smooth(delayStart, delayFull, distance);

        float Cutoff(float distance)
        {
            if (distance <= lowPassStart) return 22000f;
            return Mathf.Max(minCutoff, 22000f * Mathf.Pow(lowPassStart / distance, lowPassExponent));
        }

        static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / Mathf.Max(0.0001f, to - from));
            return t * t * (3f - 2f * t);
        }
    }
}
