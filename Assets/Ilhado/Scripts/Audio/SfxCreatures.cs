using UnityEngine;

namespace Ilhado
{
    public static class SfxCreatures
    {
        const float white = 44100f;

        public static SfxSettings SettingsOf(SfxId id)
        {
            switch (id)
            {
                case SfxId.BombHiss: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 4, priority = 4, maxDistance = 40f };
                case SfxId.BatScreech: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, variants = 2, maxDistance = 55f };
                case SfxId.FrogCroak: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, variants = 2, maxDistance = 45f };
                case SfxId.WarHorn: return new SfxSettings { volume = 0.95f, pitchVariance = 0.02f, minInterval = 0.6f, maxVoices = 2, priority = 6, spatialBlend = 0.85f, maxDistance = 140f };
                case SfxId.GhostWail: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.4f, maxVoices = 3, priority = 4, variants = 2, maxDistance = 38f };
                case SfxId.BugChitter: return new SfxSettings { volume = 0.55f, pitchVariance = 0.06f, minInterval = 0.06f, maxVoices = 4, priority = 3, variants = 2, maxDistance = 38f };
                case SfxId.JarBreak: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 4, maxDistance = 60f };
                case SfxId.FoxYelp: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, variants = 2, maxDistance = 60f };
                case SfxId.NightOmen: return new SfxSettings { volume = 0.7f, minInterval = 2f, maxVoices = 1, priority = 7 };
                default: return new SfxSettings();
            }
        }

        public static SfxRecipe Build(SfxId id, int variant)
        {
            float tune = 1f + (variant % 2 == 0 ? 0f : 0.09f);
            switch (id)
            {
                case SfxId.BombHiss: return BombHiss();
                case SfxId.BatScreech: return BatScreech(tune);
                case SfxId.FrogCroak: return FrogCroak(tune);
                case SfxId.WarHorn: return WarHorn();
                case SfxId.GhostWail: return GhostWail(tune);
                case SfxId.BugChitter: return BugChitter(tune, variant);
                case SfxId.JarBreak: return JarBreak();
                case SfxId.FoxYelp: return FoxYelp(tune);
                case SfxId.NightOmen: return NightOmen();
                default: return null;
            }
        }

        static SfxRecipe BombHiss()
        {
            var fuse = new SfxLayer { wave = SfxWave.Noise, frequency = white, attack = 0.04f, sustain = 0.95f, decay = 0.18f, highPass = 2600f, highPassSweep = 0.8f, lowPass = 9000f, gain = 0.55f, seed = 1201 };
            var crackle = new SfxLayer { wave = SfxWave.Noise, frequency = 7000f, repeatTime = 0.031f, attack = 0.02f, sustain = 0.95f, decay = 0.12f, slide = -14f, highPass = 1200f, gain = 0.35f, seed = 1207 };
            var rise = new SfxLayer { wave = SfxWave.Square, frequency = 170f, slide = 1.5f, vibratoDepth = 0.12f, vibratoSpeed = 24f, attack = 0.2f, sustain = 0.75f, decay = 0.15f, duty = 0.3f, lowPass = 1500f, lowPassSweep = 1.2f, gain = 0.28f };
            return new SfxRecipe { layers = new[] { fuse, crackle, rise }, peak = 0.75f };
        }

        static SfxRecipe BatScreech(float tune)
        {
            var cry = new SfxLayer { wave = SfxWave.Saw, frequency = 1900f * tune, slide = 2.6f, slideAccel = -9f, vibratoDepth = 0.07f, vibratoSpeed = 38f, attack = 0.02f, sustain = 0.3f, decay = 0.28f, decayPower = 2, highPass = 900f, lowPass = 7000f, resonance = 0.3f, gain = 0.55f };
            var edge = new SfxLayer { wave = SfxWave.Square, frequency = 2870f * tune, slide = 2.2f, slideAccel = -8f, vibratoDepth = 0.09f, vibratoSpeed = 31f, delay = 0.03f, attack = 0.02f, sustain = 0.22f, decay = 0.24f, decayPower = 2, duty = 0.2f, highPass = 1500f, gain = 0.22f };
            var air = new SfxLayer { wave = SfxWave.Noise, frequency = white, attack = 0.02f, sustain = 0.2f, decay = 0.3f, decayPower = 2, highPass = 3200f, gain = 0.22f, seed = 1213 };
            return new SfxRecipe { layers = new[] { cry, edge, air }, peak = 0.75f, echoDelay = 0.09f, echoFeedback = 0.22f, echoDamping = 0.5f, tail = 0.25f };
        }

        static SfxRecipe FrogCroak(float tune)
        {
            var pulse = new SfxLayer { wave = SfxWave.Saw, frequency = 128f * tune, repeatTime = 0.034f, slide = -5f, attack = 0.03f, sustain = 0.42f, decay = 0.16f, lowPass = 1400f, lowPassSweep = 1.1f, resonance = 0.65f, drive = 0.8f, gain = 0.8f };
            var body = new SfxLayer { wave = SfxWave.Sine, frequency = 92f * tune, slide = 0.7f, attack = 0.03f, sustain = 0.4f, decay = 0.2f, gain = 0.5f };
            var wet = new SfxLayer { wave = SfxWave.Noise, frequency = 2400f, repeatTime = 0.034f, slide = -10f, attack = 0.02f, sustain = 0.36f, decay = 0.12f, lowPass = 2200f, gain = 0.2f, seed = 1217 };
            return new SfxRecipe { layers = new[] { pulse, body, wet }, peak = 0.75f };
        }

        static SfxRecipe WarHorn()
        {
            var low = new SfxLayer { wave = SfxWave.Saw, frequency = 116f, slide = 0.12f, vibratoDepth = 0.012f, vibratoSpeed = 5f, attack = 0.14f, sustain = 1.35f, decay = 0.4f, lowPass = 520f, lowPassSweep = 0.9f, resonance = 0.45f, drive = 0.6f, gain = 0.7f };
            var fifth = new SfxLayer { wave = SfxWave.Saw, frequency = 174f, delay = 0.5f, vibratoDepth = 0.014f, vibratoSpeed = 5.6f, attack = 0.1f, sustain = 0.9f, decay = 0.4f, lowPass = 900f, resonance = 0.35f, gain = 0.45f };
            var breath = new SfxLayer { wave = SfxWave.Noise, frequency = 3000f, attack = 0.08f, sustain = 1.3f, decay = 0.3f, highPass = 400f, lowPass = 1500f, gain = 0.12f, seed = 1223 };
            return new SfxRecipe { layers = new[] { low, fifth, breath }, peak = 0.85f, echoDelay = 0.23f, echoFeedback = 0.36f, echoDamping = 0.6f, tail = 0.7f };
        }

        static SfxRecipe GhostWail(float tune)
        {
            var voice = new SfxLayer { wave = SfxWave.Sine, frequency = 330f * tune, slide = 0.9f, slideAccel = -1.1f, vibratoDepth = 0.05f, vibratoSpeed = 5.2f, attack = 0.4f, sustain = 0.6f, decay = 0.9f, gain = 0.6f };
            var shadow = new SfxLayer { wave = SfxWave.Triangle, frequency = 347f * tune, slide = 0.7f, slideAccel = -1f, vibratoDepth = 0.07f, vibratoSpeed = 4.1f, delay = 0.08f, attack = 0.45f, sustain = 0.55f, decay = 0.9f, lowPass = 1600f, gain = 0.35f };
            var wind = new SfxLayer { wave = SfxWave.Noise, frequency = white, attack = 0.5f, sustain = 0.4f, decay = 1f, lowPass = 760f, lowPassSweep = 0.7f, resonance = 0.8f, highPass = 300f, gain = 0.4f, seed = 1229 };
            return new SfxRecipe { layers = new[] { voice, shadow, wind }, peak = 0.7f, echoDelay = 0.17f, echoFeedback = 0.45f, echoDamping = 0.5f, tail = 0.8f };
        }

        static SfxRecipe BugChitter(float tune, int variant)
        {
            var click = new SfxLayer { wave = SfxWave.Noise, frequency = 9000f * tune, repeatTime = 0.026f, slide = -30f, attack = 0.01f, sustain = 0.3f, decay = 0.14f, highPass = 1500f, lowPass = 8000f, resonance = 0.3f, gain = 0.6f, seed = 1231 + variant };
            var buzz = new SfxLayer { wave = SfxWave.Square, frequency = 520f * tune, repeatTime = 0.026f, slide = 9f, vibratoDepth = 0.2f, vibratoSpeed = 21f, attack = 0.01f, sustain = 0.28f, decay = 0.12f, duty = 0.15f, highPass = 700f, gain = 0.26f };
            return new SfxRecipe { layers = new[] { click, buzz }, peak = 0.65f };
        }

        static SfxRecipe JarBreak()
        {
            var crack = new SfxLayer { wave = SfxWave.Noise, frequency = white, sustain = 0.01f, decay = 0.09f, decayPower = 2, punch = 1f, highPass = 700f, lowPass = 9000f, gain = 0.9f, seed = 1237 };
            var body = new SfxLayer { wave = SfxWave.Triangle, frequency = 430f, slide = -7f, sustain = 0.01f, decay = 0.16f, decayPower = 2, gain = 0.6f };
            var first = new SfxLayer { wave = SfxWave.Triangle, frequency = 1720f, slide = -1f, delay = 0.06f, sustain = 0.004f, decay = 0.13f, decayPower = 2, gain = 0.32f };
            var second = new SfxLayer { wave = SfxWave.Triangle, frequency = 2350f, slide = -1f, delay = 0.13f, sustain = 0.004f, decay = 0.11f, decayPower = 2, gain = 0.26f };
            var third = new SfxLayer { wave = SfxWave.Triangle, frequency = 1410f, slide = -1f, delay = 0.21f, sustain = 0.004f, decay = 0.14f, decayPower = 2, gain = 0.22f };
            var grit = new SfxLayer { wave = SfxWave.Noise, frequency = 6000f, delay = 0.05f, repeatTime = 0.05f, slide = -20f, sustain = 0.12f, decay = 0.22f, decayPower = 2, highPass = 1500f, gain = 0.4f, seed = 1249 };
            return new SfxRecipe { layers = new[] { crack, body, first, second, third, grit }, peak = 0.85f };
        }

        static SfxRecipe FoxYelp(float tune)
        {
            var first = new SfxLayer { wave = SfxWave.Saw, frequency = 780f * tune, slide = 5f, slideAccel = -34f, attack = 0.01f, sustain = 0.05f, decay = 0.11f, lowPass = 3600f, resonance = 0.4f, highPass = 400f, gain = 0.7f };
            SfxLayer second = first.Clone();
            second.delay = 0.17f;
            second.frequency = 900f * tune;
            SfxLayer third = first.Clone();
            third.delay = 0.31f;
            third.frequency = 1010f * tune;
            third.decay = 0.18f;
            return new SfxRecipe { layers = new[] { first, second, third }, peak = 0.7f };
        }

        static SfxRecipe NightOmen()
        {
            var drone = new SfxLayer { wave = SfxWave.Saw, frequency = 55f, vibratoDepth = 0.01f, vibratoSpeed = 3f, attack = 0.9f, sustain = 1.4f, decay = 1.4f, lowPass = 260f, lowPassSweep = 0.4f, resonance = 0.4f, gain = 0.6f };
            var minor = new SfxLayer { wave = SfxWave.Triangle, frequency = 65.4f, vibratoDepth = 0.012f, vibratoSpeed = 2.4f, delay = 0.6f, attack = 0.8f, sustain = 1f, decay = 1.3f, gain = 0.45f };
            var bell = new SfxLayer { wave = SfxWave.Sine, frequency = 207.65f, delay = 0.12f, attack = 0.004f, sustain = 0.02f, decay = 2.2f, decayPower = 2, gain = 0.5f };
            var overtone = new SfxLayer { wave = SfxWave.Sine, frequency = 554f, delay = 0.12f, attack = 0.004f, sustain = 0.01f, decay = 1.1f, decayPower = 3, gain = 0.2f };
            var whisper = new SfxLayer { wave = SfxWave.Noise, frequency = white, delay = 0.3f, attack = 1f, sustain = 0.5f, decay = 1.4f, lowPass = 900f, lowPassSweep = -0.6f, resonance = 0.7f, highPass = 350f, gain = 0.16f, seed = 1259 };
            return new SfxRecipe { layers = new[] { drone, minor, bell, overtone, whisper }, peak = 0.75f, echoDelay = 0.31f, echoFeedback = 0.35f, echoDamping = 0.6f, tail = 0.9f };
        }
    }
}
