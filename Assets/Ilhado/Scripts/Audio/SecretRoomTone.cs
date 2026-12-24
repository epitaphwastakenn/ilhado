using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public class SecretRoomTone : MonoBehaviour
    {
        const float reach = 18f;
        const float leak = 0.06f;
        const float threshold = 0.4f;
        const float shutCutoff = 300f;
        const float doorCutoff = 1400f;
        const float roomCutoff = 9000f;
        const float ease = 2.6f;
        const float slew = 0.12f;

        static SecretRoomTone within;

        public float peak = 0.3f;

        SecretDoor door;
        AudioSource source;
        AudioLowPassFilter filter;
        bool paused;

        public float level { get; private set; }
        public float cutoff { get; private set; } = shutCutoff;
        public AudioSource output => source;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => within = null;

        public static float PeakOf(string id) => id == "SecretRoomTundraBlue" ? 0.2f : id == "SecretRoomDesertRed" ? 0.36f : 0.3f;

        public static SecretRoomTone Attach(SecretDoor door, AudioClip clip, float peak)
        {
            var holder = new GameObject("Som da sala");
            holder.transform.SetParent(door.transform, false);
            var tone = holder.AddComponent<SecretRoomTone>();
            tone.door = door;
            tone.peak = peak;
            tone.source = holder.AddComponent<AudioSource>();
            tone.source.playOnAwake = false;
            tone.source.loop = true;
            tone.source.clip = clip;
            tone.source.volume = 0f;
            tone.source.spatialBlend = 0f;
            tone.source.bypassReverbZones = true;
            tone.source.priority = 24;
            tone.filter = holder.AddComponent<AudioLowPassFilter>();
            tone.filter.lowpassResonanceQ = 0.8f;
            tone.filter.cutoffFrequency = shutCutoff;
            tone.enabled = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            return tone;
        }

        void OnDisable()
        {
            if (within == this) within = null;
            level = 0f;
            if (source != null) source.Stop();
        }

        void LateUpdate()
        {
            bool frozen = Time.timeScale <= 0f;
            if (frozen != paused)
            {
                paused = frozen;
                if (frozen) source.Pause();
                else source.UnPause();
            }
            if (frozen) return;
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            float tint = shutCutoff;
            float goal = Game.localPlayer != null && SoundSpace.Listen() ? Aim(SoundSpace.ear, out tint) : 0f;
            float blend = 1f - Mathf.Exp(-dt / ease);
            level = Mathf.MoveTowards(level, Mathf.Lerp(level, goal, blend), slew * dt);
            cutoff = cutoff * Mathf.Pow(tint / cutoff, blend);
            if (goal <= 0f && level < 0.002f) level = 0f;
            source.volume = level * peak * GameSettings.ambienceVolume;
            filter.cutoffFrequency = cutoff;
            if (level > 0f && !source.isPlaying)
            {
                source.time = Random.Range(0f, source.clip.length * 0.95f);
                source.Play();
            }
            else if (level <= 0f && source.isPlaying) source.Stop();
        }

        float Aim(Vector3 ear, out float tint)
        {
            float open = Mathf.SmoothStep(0f, 1f, door.openness);
            float near = Mathf.Clamp01(1f - Vector3.Distance(ear, door.center) / reach);
            bool inside = door.IsInside(ear);
            if (inside) within = this;
            else if (within == this) within = null;
            tint = Mathf.Lerp(shutCutoff, doorCutoff, open * near);
            if (inside)
            {
                Vector3 middle = door.place.hasRoom ? door.place.roomCenter : door.transform.position - door.transform.forward * 4.5f;
                middle.y = ear.y;
                Vector3 entry = door.center;
                entry.y = ear.y;
                float deep = Mathf.SmoothStep(0f, 1f, Vector3.Distance(ear, entry) / Mathf.Max(1f, Vector3.Distance(entry, middle) * 0.6f));
                tint = doorCutoff * Mathf.Pow(roomCutoff / doorCutoff, deep);
                return Mathf.Lerp(threshold, 1f, deep);
            }
            return within != null ? 0f : near * near * Mathf.Lerp(leak, threshold, open);
        }
    }
}
