using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class StrikeAudio
    {
        static AudioClip engine;
        static AudioClip whistle;
        static AudioClip call;

        public static AudioClip Engine()
        {
            if (engine == null) engine = FireAudio.Seamless(EngineRecipe(), 0.4f);
            return engine;
        }

        public static AudioClip Whistle()
        {
            if (whistle == null) whistle = SfxSynth.CreateClip(WhistleRecipe());
            return whistle;
        }

        public static AudioClip Call()
        {
            if (call == null) call = SfxSynth.CreateClip(CallRecipe());
            return call;
        }

        public static void Prepare()
        {
            Engine();
            Whistle();
            Call();
        }

        public static void PlayCall(Vector3 position, bool own)
        {
            FireLibrary library = FireLibrary.instance;
            if (library == null || library.speaker == null) return;
            GameObject holder = Pools.Spawn(library.speaker, position, Quaternion.identity);
            var source = holder.GetComponent<AudioSource>();
            source.clip = Call();
            source.spatialBlend = own ? 0f : 1f;
            source.volume = own ? 0.55f : 0.8f;
            source.Play();
            Pools.DespawnAfter(holder, source.clip.length + 0.1f);
        }

        static SfxRecipe EngineRecipe()
        {
            const float length = 2.4f;
            return new SfxRecipe
            {
                name = "SfxAviao",
                peak = 0.9f,
                drive = 0.8f,
                layers = new[]
                {
                    new SfxLayer { wave = SfxWave.Saw, frequency = 86f, sustain = length, decay = 0f, lowPass = 900f, gain = 0.8f, vibratoDepth = 0.012f, vibratoSpeed = 21f, seed = 5 },
                    new SfxLayer { wave = SfxWave.Saw, frequency = 88.5f, sustain = length, decay = 0f, lowPass = 1500f, gain = 0.55f, vibratoDepth = 0.01f, vibratoSpeed = 17f, seed = 6 },
                    new SfxLayer { wave = SfxWave.Square, frequency = 43f, sustain = length, decay = 0f, lowPass = 320f, gain = 0.7f, seed = 7 },
                    new SfxLayer { wave = SfxWave.Saw, frequency = 173f, sustain = length, decay = 0f, lowPass = 2400f, gain = 0.22f, vibratoDepth = 0.02f, vibratoSpeed = 29f, seed = 8 },
                    new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, sustain = length, decay = 0f, lowPass = 1100f, highPass = 120f, gain = 0.5f, seed = 9 }
                }
            };
        }

        static SfxRecipe WhistleRecipe()
        {
            return new SfxRecipe
            {
                name = "SfxAssobio",
                peak = 0.55f,
                layers = new[]
                {
                    new SfxLayer { wave = SfxWave.Sine, frequency = 1750f, slide = -390f, minFrequency = 420f, attack = 0.9f, sustain = 1.3f, decay = 0.35f, vibratoDepth = 0.006f, vibratoSpeed = 9f, gain = 0.8f, seed = 21 },
                    new SfxLayer { wave = SfxWave.Triangle, frequency = 1180f, slide = -250f, minFrequency = 300f, attack = 1.2f, sustain = 1f, decay = 0.35f, gain = 0.25f, seed = 22 },
                    new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, attack = 1.6f, sustain = 0.6f, decay = 0.35f, lowPass = 2600f, highPass = 700f, gain = 0.3f, seed = 23 }
                }
            };
        }

        static SfxRecipe CallRecipe()
        {
            var random = new System.Random(914);
            var layers = new List<SfxLayer>
            {
                new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, sustain = 0.05f, decay = 0.09f, highPass = 900f, lowPass = 4200f, gain = 0.7f, seed = 31 },
                new SfxLayer { wave = SfxWave.Square, frequency = 1240f, delay = 0.1f, sustain = 0.06f, decay = 0.02f, highPass = 500f, lowPass = 3200f, gain = 0.35f, seed = 32 },
                new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, delay = 0.16f, sustain = 1.5f, decay = 0.12f, highPass = 1200f, lowPass = 3600f, gain = 0.09f, seed = 33 },
                new SfxLayer { wave = SfxWave.Square, frequency = 980f, delay = 1.72f, sustain = 0.05f, decay = 0.01f, highPass = 500f, lowPass = 3200f, gain = 0.3f, seed = 34 },
                new SfxLayer { wave = SfxWave.Square, frequency = 1480f, delay = 1.79f, sustain = 0.06f, decay = 0.03f, highPass = 500f, lowPass = 3200f, gain = 0.3f, seed = 35 }
            };
            float at = 0.24f;
            for (int i = 0; i < 9; i++)
            {
                float length = 0.06f + (float)random.NextDouble() * 0.09f;
                float pitch = 118f + (float)random.NextDouble() * 62f;
                float open = 700f + (float)random.NextDouble() * 1500f;
                layers.Add(new SfxLayer { wave = SfxWave.Saw, frequency = pitch, slide = ((float)random.NextDouble() - 0.6f) * 160f, delay = at, attack = 0.012f, sustain = length, decay = 0.03f, highPass = 420f, lowPass = open, resonance = 0.55f, gain = 1f, crushBits = 7, crushRate = 9000f, seed = 40 + i });
                if (random.NextDouble() < 0.5) layers.Add(new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, delay = at - 0.02f, sustain = 0.02f, decay = 0.03f, highPass = 1800f, lowPass = 5000f, gain = 0.35f, seed = 60 + i });
                at += length + 0.03f + (float)random.NextDouble() * 0.05f;
                if (i == 3) at += 0.12f;
            }
            return new SfxRecipe { name = "SfxRadioAereo", peak = 0.7f, drive = 1.2f, layers = layers.ToArray() };
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            engine = null;
            whistle = null;
            call = null;
        }
    }
}
