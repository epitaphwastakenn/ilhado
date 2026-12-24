using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FireAudio
    {
        static AudioClip crackle;
        static AudioClip roar;
        static AudioClip thump;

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

        public static AudioClip Thump()
        {
            if (thump != null) return thump;
            var recipe = new SfxRecipe { name = "SfxPulsoDoFogo", peak = 0.95f };
            recipe.layers = new[]
            {
                new SfxLayer { wave = SfxWave.Sine, frequency = 74f, slide = -6f, minFrequency = 34f, attack = 0.004f, sustain = 0.05f, decay = 0.2f, decayPower = 2, punch = 0.5f, gain = 1f, seed = 3 },
                new SfxLayer { wave = SfxWave.Sine, frequency = 60f, slide = -5f, minFrequency = 30f, delay = 0.17f, attack = 0.004f, sustain = 0.04f, decay = 0.18f, decayPower = 2, punch = 0.3f, gain = 0.6f, seed = 5 },
                new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, attack = 0.02f, sustain = 0.03f, decay = 0.3f, decayPower = 2, lowPass = 520f, highPass = 60f, gain = 0.4f, seed = 7 }
            };
            thump = SfxSynth.CreateClip(recipe);
            return thump;
        }

        public static bool Recorded(SfxId id)
        {
            AudioClip[] clips = SfxPlayer.instance != null ? SfxPlayer.instance.ClipsOf(id) : null;
            return clips != null && clips.Length > 0 && clips[0] != null && clips[0].hideFlags == HideFlags.None;
        }

        public static void PlayThump(float volume)
        {
            if (Recorded(SfxId.BurnPulse))
            {
                Sfx.Play(SfxId.BurnPulse, volume);
                return;
            }
            FireLibrary library = FireLibrary.instance;
            if (library == null || library.speaker == null || Thump() == null) return;
            GameObject holder = Pools.Spawn(library.speaker, Vector3.zero, Quaternion.identity);
            var source = holder.GetComponent<AudioSource>();
            source.clip = Thump();
            source.spatialBlend = 0f;
            source.volume = volume;
            source.Play();
            Pools.DespawnAfter(holder, source.clip.length + 0.1f);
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
            thump = null;
        }
    }
}
