using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class SoundReverb : MonoBehaviour
    {
        const float silence = -10000f;
        const float brightness = 5000f;
        const float veiledHigh = -6000f;
        const float veiledRoom = -1400f;

        AudioReverbZone zone;
        float level;
        float cave;
        float shownLevel = -1f;
        float shownCave = -1f;
        float shownVeil = -1f;
        float vast;
        float hall;
        float shownVast = -1f;
        float shownHall = -1f;

        public float amount => level;
        public float caveShare => cave;

        void Awake()
        {
            var holder = new GameObject("Eco");
            holder.transform.SetParent(transform, false);
            zone = holder.AddComponent<AudioReverbZone>();
            zone.reverbPreset = AudioReverbPreset.User;
            zone.minDistance = 5000f;
            zone.maxDistance = 6000f;
            zone.diffusion = 92f;
            zone.density = 100f;
            Shape();
        }

        void LateUpdate()
        {
            bool ready = Time.timeScale > 0f && SoundSpace.Listen();
            float dt = Time.unscaledDeltaTime;
            bool inside = ready && SoundSpace.earCave >= 0;
            bool echo = inside || ready && SoundSpace.distantEcho;
            float wanted = echo ? 1f : ready && SoundSpace.roomWet > 0.02f ? 1f : 0f;
            level = Mathf.MoveTowards(level, wanted, dt * 1.6f);
            cave = Mathf.MoveTowards(cave, echo ? 1f : 0f, dt * 1.4f);
            vast = Mathf.MoveTowards(vast, ready ? SoundSpace.vast : 0f, dt * 0.8f);
            hall = Mathf.MoveTowards(hall, ready ? SoundSpace.hall : 0f, dt * 0.8f);
            if (ready) zone.transform.position = SoundSpace.ear;
            Shape();
        }

        void Shape()
        {
            bool heard = level > 0.001f;
            if (zone.enabled != heard) zone.enabled = heard;
            float veil = Mathf.InverseLerp(1f, 0f, EarVeil.ambience);
            if (!heard || level == shownLevel && cave == shownCave && veil == shownVeil && vast == shownVast && hall == shownHall) return;
            shownVeil = veil;
            shownLevel = level;
            shownCave = cave;
            shownVast = vast;
            shownHall = hall;
            zone.room = Mathf.RoundToInt(Mathf.Max(silence, Mathf.Lerp(silence, Mathf.Lerp(-600f, -220f, cave), Mathf.Pow(level, 0.18f)) + veiledRoom * veil));
            zone.roomHF = Mathf.RoundToInt(Mathf.Lerp(Mathf.Lerp(-1000f, -700f, cave), veiledHigh, veil));
            zone.HFReference = Mathf.Min(brightness, EarVeil.cutoff * 2f);
            zone.decayTime = Mathf.Lerp(0.5f, 2.7f, cave);
            zone.decayHFRatio = Mathf.Lerp(0.7f, 0.55f, cave);
            zone.reflections = Mathf.RoundToInt(Mathf.Lerp(-700f, -350f, cave));
            zone.reflectionsDelay = Mathf.Lerp(0.004f, 0.02f, cave);
            zone.reverb = Mathf.RoundToInt(Mathf.Lerp(-500f, 420f, cave));
            zone.reverbDelay = Mathf.Lerp(0.008f, 0.035f, cave);
            if (vast <= 0f && hall <= 0f) return;
            zone.room = Mathf.RoundToInt(Blend(zone.room, -480f, -260f, vast, hall) + veiledRoom * veil * Mathf.Max(vast, hall));
            zone.roomHF = Mathf.RoundToInt(Mathf.Lerp(Blend(zone.roomHF, -1500f, -1100f, vast, hall), veiledHigh, veil));
            zone.decayTime = Blend(zone.decayTime, 6.8f, 2.4f, vast, hall);
            zone.decayHFRatio = Blend(zone.decayHFRatio, 0.42f, 0.6f, vast, hall);
            zone.reflections = Mathf.RoundToInt(Blend(zone.reflections, -1300f, -600f, vast, hall));
            zone.reflectionsDelay = Blend(zone.reflectionsDelay, 0.21f, 0.028f, vast, hall);
            zone.reverb = Mathf.RoundToInt(Blend(zone.reverb, -120f, 200f, vast, hall));
            zone.reverbDelay = Blend(zone.reverbDelay, 0.095f, 0.03f, vast, hall);
        }

        static float Blend(float plain, float cavern, float castle, float open, float roofed) => Mathf.Lerp(Mathf.Lerp(plain, cavern, open), castle, roofed);
    }
}
