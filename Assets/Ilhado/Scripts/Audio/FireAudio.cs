using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FireAudio
    {
        static AudioClip crackle;
        static AudioClip roar;

        public static AudioClip Crackle()
        {
            if (crackle != null) return crackle;
            AudioClip[] recorded = SfxPlayer.instance != null ? SfxPlayer.instance.ClipsOf(SfxId.FireCrackle) : null;
            if (recorded != null && recorded.Length > 0) return recorded[0];
            crackle = Loop("SfxFogueira", 7781, 17, 0.22f, 700f, 0.06f, 0.6f);
            return crackle;
        }

        public static AudioClip Roar()
        {
            if (roar == null) roar = Loop("SfxIncendio", 4409, 26, 0.75f, 320f, 0.2f, 0.85f);
            return roar;
        }

        static AudioClip Loop(
            string name,
            int seed,
            int pops,
            float bedGain,
            float bedCut,
            float hissGain,
            float peak
        )
        {
            var recipe = new SfxRecipe { name = name, peak = peak };
            var random = new System.Random(seed);
            var layers = new SfxLayer[pops + 2];
            layers[0] = new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, sustain = 2.4f, decay = 0f, lowPass = bedCut, highPass = 40f, gain = bedGain, seed = 3 };
            layers[1] = new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, sustain = 2.4f, decay = 0f, lowPass = 2600f, highPass = 900f, gain = hissGain, seed = 9 };
            for (int i = 2; i < layers.Length; i++)
            {
                float big = (float)random.NextDouble();
                layers[i] = new SfxLayer
                {
                    wave = SfxWave.Noise,
                    frequency = 44100f,
                    delay = (float)random.NextDouble() * 2.3f,
                    sustain = 0.002f,
                    decay = 0.012f + big * 0.05f,
                    decayPower = 2,
                    punch = 0.6f,
                    highPass = 900f + (1f - big) * 2200f,
                    lowPass = 6000f + big * 5000f,
                    gain = 0.35f + big * 0.65f,
                    seed = 100 + i * 13
                };
            }
            recipe.layers = layers;
            return Seamless(recipe, 0.25f);
        }

        public static AudioClip Seamless(SfxRecipe recipe, float overlap)
        {
            float[] samples = SfxSynth.Render(recipe);
            int blend = Mathf.Min(samples.Length / 3, Mathf.RoundToInt(overlap * SfxSynth.sampleRate));
            int length = samples.Length - blend;
            var loop = new float[length];
            System.Array.Copy(samples, loop, length);
            for (int i = 0; i < blend; i++)
            {
                float share = (float)i / blend;
                loop[i] = samples[i] * Mathf.Sqrt(share) + samples[length + i] * Mathf.Sqrt(1f - share);
            }
            AudioClip clip = AudioClip.Create(recipe.name, length, 1, SfxSynth.sampleRate, false);
            if (clip != null) clip.SetData(loop, 0);
            return clip;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            crackle = null;
            roar = null;
        }
    }
}
