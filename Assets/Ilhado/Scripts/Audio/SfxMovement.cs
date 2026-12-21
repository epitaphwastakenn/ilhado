using UnityEngine;

namespace Ilhado
{
    public static class SfxMovement
    {
        const float white = 44100f;

        public static SfxRecipe Slide(int variant)
        {
            float tune = 1f + (variant - 0.5f) * 0.12f;
            var scrape = new SfxLayer { wave = SfxWave.Noise, frequency = white, attack = 0.03f, sustain = 0.34f, decay = 0.5f, decayPower = 2, lowPass = 1700f * tune, lowPassSweep = -1.2f, resonance = 0.35f, highPass = 220f, gain = 0.9f, seed = 911 + variant };
            var grit = new SfxLayer { wave = SfxWave.Noise, frequency = 5200f * tune, slide = -2.5f, minFrequency = 900f, repeatTime = 0.045f, attack = 0.01f, sustain = 0.28f, decay = 0.38f, decayPower = 2, lowPass = 2600f, highPass = 500f, gain = 0.3f, seed = 923 + variant * 3 };
            var body = new SfxLayer { wave = SfxWave.Noise, frequency = white, sustain = 0.02f, decay = 0.13f, decayPower = 2, punch = 0.6f, lowPass = 320f, gain = 0.7f, seed = 937 + variant };
            return new SfxRecipe { layers = new[] { scrape, grit, body }, peak = 0.7f };
        }

        public static SfxRecipe SlideWind()
        {
            var gust = new SfxLayer { wave = SfxWave.Noise, frequency = white, attack = 0.16f, sustain = 1.1f, decay = 1.35f, decayPower = 2, lowPass = 900f, lowPassSweep = -0.35f, resonance = 0.45f, highPass = 180f, gain = 0.8f, seed = 971 };
            var whistle = new SfxLayer { wave = SfxWave.Noise, frequency = white, attack = 0.3f, sustain = 0.9f, decay = 1.2f, decayPower = 2, lowPass = 2400f, lowPassSweep = -0.4f, resonance = 0.7f, highPass = 1500f, gain = 0.18f, seed = 977 };
            return new SfxRecipe { layers = new[] { gust, whistle }, peak = 0.6f };
        }

        public static SfxRecipe BoneBreak()
        {
            var snap = new SfxLayer { wave = SfxWave.Noise, frequency = white, sustain = 0.004f, decay = 0.05f, decayPower = 3, punch = 1.2f, lowPass = 5200f, highPass = 700f, gain = 1f, seed = 951 };
            var crack = new SfxLayer { wave = SfxWave.Noise, frequency = white, delay = 0.045f, sustain = 0.003f, decay = 0.07f, decayPower = 3, punch = 0.9f, lowPass = 3400f, highPass = 500f, gain = 0.75f, seed = 957 };
            var thud = new SfxLayer { wave = SfxWave.Sine, frequency = 150f, slide = -3f, minFrequency = 45f, sustain = 0.03f, decay = 0.2f, decayPower = 2, gain = 0.85f, seed = 961 };
            return new SfxRecipe { layers = new[] { snap, crack, thud }, peak = 0.85f };
        }
    }
}
