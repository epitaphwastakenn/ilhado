using UnityEngine;

namespace Ilhado
{
    public static class SfxWater
    {
        const float white = 44100f;

        static SfxLayer Hiss(
            int seed,
            float attack,
            float sustain,
            float decay,
            float low,
            float sweep,
            float high,
            float gain
        )
        {
            return new SfxLayer { wave = SfxWave.Noise, frequency = white, attack = attack, sustain = sustain, decay = decay, decayPower = 2, lowPass = low, lowPassSweep = sweep, resonance = 0.2f, highPass = high, gain = gain, seed = seed };
        }

        static SfxLayer Blip(int seed, float delay, float from, float slide, float decay, float gain)
        {
            return new SfxLayer { wave = SfxWave.Sine, delay = delay, frequency = from, slide = slide, maxFrequency = 1900f, attack = 0.006f, sustain = 0.012f, decay = decay, decayPower = 2, gain = gain, seed = seed };
        }

        public static SfxRecipe SplashBig(int variant)
        {
            float tune = 1f + variant * 0.08f;
            SfxLayer body = Hiss(1201 + variant, 0.008f, 0.1f, 0.85f, 2600f * tune, -1.6f, 90f, 1f);
            SfxLayer spray = Hiss(1207 + variant, 0.05f, 0.14f, 1.1f, 7800f * tune, -1.1f, 1500f, 0.45f);
            var thump = new SfxLayer { wave = SfxWave.Sine, frequency = 118f * tune, slide = -2.2f, minFrequency = 38f, sustain = 0.04f, decay = 0.32f, decayPower = 2, gain = 0.95f, seed = 1213 };
            return new SfxRecipe { layers = new[] { body, spray, thump, Blip(1219, 0.42f, 380f, 2.4f, 0.09f, 0.22f), Blip(1221, 0.58f, 520f, 2.1f, 0.08f, 0.18f) }, peak = 0.85f };
        }

        public static SfxRecipe Stroke(int variant)
        {
            float tune = 1f + (variant - 1) * 0.1f;
            return new SfxRecipe { layers = new[] { Hiss(1301 + variant, 0.09f, 0.1f, 0.42f, 2300f * tune, -1.4f, 260f, 0.9f), Hiss(1307 + variant, 0.16f, 0.05f, 0.35f, 5200f, -0.8f, 1700f, 0.22f), Blip(1311 + variant, 0.24f, 430f * tune, 2.2f, 0.07f, 0.16f) }, peak = 0.6f };
        }

        public static SfxRecipe DiveStroke(int variant)
        {
            float tune = 1f + (variant - 1) * 0.12f;
            return new SfxRecipe { layers = new[] { Hiss(1401 + variant, 0.14f, 0.1f, 0.5f, 620f * tune, -0.9f, 60f, 1f), Blip(1407 + variant, 0.2f, 260f * tune, 1.8f, 0.09f, 0.14f) }, peak = 0.6f };
        }

        public static SfxRecipe DiveIn()
        {
            return new SfxRecipe { layers = new[] { Hiss(1501, 0.02f, 0.08f, 0.6f, 1900f, -3.2f, 70f, 1f), Blip(1503, 0.16f, 300f, 2.6f, 0.1f, 0.3f), Blip(1505, 0.27f, 420f, 2.4f, 0.09f, 0.26f), Blip(1507, 0.36f, 560f, 2.2f, 0.08f, 0.2f) }, peak = 0.72f };
        }

        public static SfxRecipe WaterExit()
        {
            return new SfxRecipe { layers = new[] { Hiss(1601, 0.05f, 0.1f, 0.7f, 5200f, -1.3f, 420f, 1f), Hiss(1603, 0.2f, 0.1f, 0.9f, 8200f, -0.7f, 2400f, 0.3f), Blip(1605, 0.5f, 900f, 1.2f, 0.05f, 0.12f), Blip(1607, 0.66f, 1100f, 1f, 0.05f, 0.1f) }, peak = 0.68f };
        }

        public static SfxRecipe Bubbles(int variant)
        {
            var random = new System.Random(1701 + variant);
            var layers = new SfxLayer[11];
            float delay = 0f;
            for (int i = 0; i < layers.Length; i++)
            {
                float t = i / (float)layers.Length;
                layers[i] = Blip(1703 + i, delay, Mathf.Lerp(210f, 520f, (float)random.NextDouble()), Mathf.Lerp(2f, 4.4f, (float)random.NextDouble()), Mathf.Lerp(0.05f, 0.1f, (float)random.NextDouble()), Mathf.Lerp(0.55f, 0.2f, t));
                delay += Mathf.Lerp(0.03f, 0.09f, (float)random.NextDouble());
            }
            return new SfxRecipe { layers = layers, peak = 0.6f };
        }

        public static SfxRecipe WaveBreak(int variant)
        {
            float tune = 1f + (variant - 1) * 0.09f;
            SfxLayer roll = Hiss(1801 + variant, 0.55f, 0.25f, 1.9f, 1250f * tune, -0.55f, 70f, 1f);
            SfxLayer crash = Hiss(1807 + variant, 0.75f, 0.12f, 1.5f, 5200f * tune, -0.7f, 700f, 0.5f);
            SfxLayer fizz = Hiss(1813 + variant, 1.2f, 0.2f, 1.7f, 9500f, -0.35f, 3600f, 0.16f);
            return new SfxRecipe { layers = new[] { roll, crash, fizz }, peak = 0.7f };
        }

        public static float[] DeepLoop(int sampleRate, float seconds)
        {
            int count = Mathf.RoundToInt(sampleRate * seconds);
            int fade = sampleRate;
            var raw = new float[count + fade];
            var random = new System.Random(1901);
            float low = 0f;
            float lower = 0f;
            float airy = 0f;
            float deep = 0f;
            for (int i = 0; i < raw.Length; i++)
            {
                float noise = (float)random.NextDouble() * 2f - 1f;
                low += (noise - low) * 0.026f;
                lower += (low - lower) * 0.026f;
                airy += (lower - airy) * 0.045f;
                deep += (airy - deep) * 0.012f;
                float t = i / (float)sampleRate;
                float swell = 0.7f + 0.3f * Mathf.Sin(t * 0.79f) * Mathf.Sin(t * 0.31f + 1f);
                raw[i] = (deep * 5f + airy * 1.4f) * swell;
            }
            float loudest = 0.0001f;
            var loop = new float[count];
            for (int i = 0; i < count; i++)
            {
                float mix = i < fade ? i / (float)fade : 1f;
                loop[i] = i < fade ? raw[i] * Mathf.Sqrt(mix) + raw[count + i] * Mathf.Sqrt(1f - mix) : raw[i];
                loudest = Mathf.Max(loudest, Mathf.Abs(loop[i]));
            }
            for (int i = 0; i < count; i++) loop[i] *= 0.8f / loudest;
            return loop;
        }
    }
}
