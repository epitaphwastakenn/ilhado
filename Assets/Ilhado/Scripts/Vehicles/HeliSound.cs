using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public class HeliSound : MonoBehaviour
    {
        public SoundLoop blades;
        public SoundLoop turbine;
        public SoundLoop wind;
        public float depth = 1f;

        float spin;
        float load;
        float inside;
        bool ready;

        void Prepare()
        {
            ready = true;
            if (turbine != null) turbine.clip = HeliAudio.Turbine();
            if (wind != null) wind.clip = HeliAudio.Wind();
        }

        public void Tick(VehicleHeli heli, float step)
        {
            if (!ready)
            {
                if (heli.rotor <= 0.01f && !heli.engineOn) return;
                Prepare();
            }
            PlayerAgent local = Game.localPlayer;
            bool riding = local != null && local.seat != null && local.seat.isSeated && local.seat.vehicle == heli;
            bool enclosed = riding && local.cameraRig != null && !local.cameraRig.isThirdPerson;
            inside = Mathf.Lerp(inside, enclosed ? 1f : 0f, 1f - Mathf.Exp(-6f * step));
            float working = heli.isLandedShown ? 0f : Mathf.Clamp01(0.4f + Mathf.Abs(heli.velocity.y) * 0.05f + heli.speed * 0.011f + (1f - heli.transform.up.y) * 1.8f);
            load = Mathf.Lerp(load, working, 1f - Mathf.Exp(-3f * step));
            float rotor = heli.rotor;
            spin = Mathf.Lerp(spin, Mathf.Clamp01(rotor * (heli.engineOn ? 1.25f : 0.6f)), 1f - Mathf.Exp(-4f * step));
            float ride = riding ? Mathf.Lerp(0.6f, 0.42f, inside) : 1f;
            Drive(blades, Mathf.Clamp01(rotor * rotor * 1.15f) * (0.62f + load * 0.38f) * ride, (0.32f + rotor * 0.68f + load * 0.05f) * depth);
            Drive(turbine, spin * (0.42f + load * 0.12f) * (riding ? Mathf.Lerp(0.7f, 0.5f, inside) : 1f), (0.38f + spin * 0.62f + load * 0.03f) * depth);
            Drive(wind, riding ? Mathf.Clamp01((heli.speed - 7f) / 26f) * Mathf.Lerp(0.55f, 0.36f, inside) : 0f, 0.8f + heli.speed * 0.012f);
        }

        static void Drive(SoundLoop loop, float volume, float pitch)
        {
            if (loop != null) loop.Set(volume > 0.004f, volume, pitch);
        }
    }

    [NoAutoStaticsCleanup]
    public static class HeliAudio
    {
        const int rate = SfxSynth.sampleRate;
        const float tau = Mathf.PI * 2f;

        static AudioClip turbine;
        static AudioClip wind;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            turbine = null;
            wind = null;
        }

        public static AudioClip Turbine()
        {
            if (turbine != null) return turbine;
            const int seconds = 2;
            var loop = new float[rate * seconds];
            float[] tones = { 96f, 192f, 288f, 612f, 918f, 1224f, 1871f, 2738f };
            float[] gains = { 0.36f, 0.2f, 0.12f, 0.2f, 0.08f, 0.14f, 0.09f, 0.05f };
            for (int i = 0; i < loop.Length; i++)
            {
                float t = i / (float)rate;
                float sway = Mathf.Sin(t * tau * 1.5f) * 0.35f + Mathf.Sin(t * tau * 4f) * 0.12f;
                float sum = 0f;
                for (int k = 0; k < tones.Length; k++) sum += Mathf.Sin((t * tones[k] + sway * (0.05f + tones[k] * 0.0004f)) * tau) * gains[k];
                loop[i] = sum * (0.94f + 0.06f * Mathf.Sin(t * tau * 11.5f));
            }
            AddNoise(loop, 97, 0.32f, 0.06f, 0.24f);
            turbine = Finish("SfxTurbina", loop, 0.7f);
            return turbine;
        }

        public static AudioClip Wind()
        {
            if (wind != null) return wind;
            var loop = new float[rate * 3];
            AddNoise(loop, 41, 0.055f, 0.004f, 1f);
            for (int i = 0; i < loop.Length; i++) loop[i] *= 0.8f + 0.2f * Mathf.Sin(i / (float)rate * tau / 1.5f);
            wind = Finish("SfxVentoVoo", loop, 0.8f);
            return wind;
        }

        static void AddNoise(float[] loop, int seed, float high, float low, float gain)
        {
            var random = new System.Random(seed);
            int blend = rate / 3;
            var noise = new float[loop.Length + blend];
            float a = 0f;
            float b = 0f;
            for (int i = 0; i < noise.Length; i++)
            {
                float white = (float)random.NextDouble() * 2f - 1f;
                a += (white - a) * high;
                b += (a - b) * low;
                noise[i] = a - b;
            }
            for (int i = 0; i < loop.Length; i++)
            {
                float value = noise[i];
                if (i < blend)
                {
                    float share = i / (float)blend;
                    value = noise[i] * Mathf.Sqrt(share) + noise[loop.Length + i] * Mathf.Sqrt(1f - share);
                }
                loop[i] += value * gain;
            }
        }

        static AudioClip Finish(string name, float[] samples, float peak)
        {
            float mean = 0f;
            for (int i = 0; i < samples.Length; i++) mean += samples[i];
            mean /= samples.Length;
            float top = 0.0001f;
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = (float)System.Math.Tanh((samples[i] - mean) * 1.35f);
                top = Mathf.Max(top, Mathf.Abs(samples[i]));
            }
            for (int i = 0; i < samples.Length; i++) samples[i] *= peak / top;
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
