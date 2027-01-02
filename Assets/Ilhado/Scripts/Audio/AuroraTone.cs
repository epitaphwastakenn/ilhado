using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class AuroraTone : MonoBehaviour
    {
        const int rate = 22050;
        const float hissSeconds = 3f;
        const float beat = 0.3f;

        static readonly float[] tune = { 659.3f, 784f, 987.8f, 880f, 784f, 659.3f, 587.3f, 0f, 659.3f, 987.8f, 1174.7f, 987.8f, 880f, 784f, 659.3f, 0f };
        static AudioClip hissClip;
        static AudioClip tuneClip;

        AudioSource hiss;
        AudioSource song;
        AudioLowPassFilter veil;
        float level;
        float wanted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            hissClip = null;
            tuneClip = null;
        }

        public static AuroraTone Attach(Transform parent)
        {
            var holder = new GameObject("Som da antena");
            holder.transform.SetParent(parent, false);
            return holder.AddComponent<AuroraTone>();
        }

        public void Begin()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            if (hiss == null)
            {
                if (hissClip == null) hissClip = Make("Chiado", Hiss());
                if (tuneClip == null) tuneClip = Make("Caixinha", Tune());
                hiss = Source("Chiado", hissClip);
                veil = hiss.gameObject.AddComponent<AudioLowPassFilter>();
                song = Source("Sinal", tuneClip);
            }
            wanted = 1f;
            hiss.Play();
            song.Play();
        }

        public void End()
        {
            wanted = 0f;
            level = 0f;
            if (hiss != null) hiss.Stop();
            if (song != null) song.Stop();
        }

        public void Hear(float strength, float offset, float dt)
        {
            if (hiss == null) return;
            level = Mathf.MoveTowards(level, wanted, dt * 5f);
            float clean = Mathf.InverseLerp(0.3f, 0.95f, strength);
            hiss.volume = level * Mathf.Lerp(0.34f, 0.02f, clean);
            veil.cutoffFrequency = Mathf.Lerp(7500f, 1800f, clean);
            song.volume = level * 0.42f * clean * clean;
            song.pitch = 1f + Mathf.Clamp(offset, -0.25f, 0.25f) * 1.3f;
        }

        AudioSource Source(string name, AudioClip clip)
        {
            var speaker = new GameObject(name);
            speaker.transform.SetParent(transform, false);
            AudioSource source = speaker.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            source.priority = 40;
            source.volume = 0f;
            source.clip = clip;
            return source;
        }

        static AudioClip Make(string name, float[] samples)
        {
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static float[] Hiss()
        {
            var random = new System.Random(4417);
            var samples = new float[(int)(rate * hissSeconds)];
            float slow = 0f;
            float pop = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float white = (float)(random.NextDouble() * 2d - 1d);
                slow += (white - slow) * 0.18f;
                if (random.Next(2600) == 0) pop = 0.7f * (random.Next(2) == 0 ? 1f : -1f);
                pop *= 0.985f;
                float swell = 0.78f + 0.22f * Mathf.Sin(i / (float)samples.Length * Mathf.PI * 4f);
                samples[i] = (white * 0.3f + slow * 0.55f) * swell + pop * 0.45f;
            }
            Seam(samples, rate / 12);
            return samples;
        }

        static float[] Tune()
        {
            int step = (int)(rate * beat);
            var samples = new float[step * tune.Length];
            for (int n = 0; n < tune.Length; n++)
            {
                if (tune[n] <= 0f) continue;
                for (int i = 0; i < step * 4; i++)
                {
                    float t = i / (float)rate;
                    float fade = Mathf.Exp(-t * 4.2f) * Mathf.Clamp01(t * 400f) * Mathf.Clamp01((step * 4 - i) / (rate * 0.05f));
                    float turn = t * tune[n] * Mathf.PI * 2f;
                    samples[(n * step + i) % samples.Length] += (Mathf.Sin(turn) * 0.32f + Mathf.Sin(turn * 2.01f) * 0.1f * Mathf.Exp(-t * 9f) + Mathf.Sin(turn * 4.8f) * 0.06f * Mathf.Exp(-t * 22f)) * fade;
                }
            }
            return samples;
        }

        static void Seam(float[] samples, int width)
        {
            for (int i = 0; i < width; i++)
            {
                float t = i / (float)width;
                int tail = samples.Length - width + i;
                samples[tail] = samples[tail] * (1f - t) + samples[width - 1 - i] * t;
            }
        }
    }
}
