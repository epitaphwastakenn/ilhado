using UnityEngine;

namespace Ilhado
{
    public static class SfxSynth
    {
        public const int sampleRate = 44100;
        const int controlInterval = 16;
        const int sineSize = 1024;
        const float invRate = 1f / sampleRate;
        const float toneCeiling = sampleRate * 0.45f;
        const float fadeTime = 0.002f;
        const float tailFade = 0.4f;
        const float dcPole = 0.998f;

        static readonly float[] sineTable = BuildSineTable();

        public static AudioClip CreateClip(SfxRecipe recipe)
        {
            float[] samples = Render(recipe);
            string clipName = recipe != null && !string.IsNullOrEmpty(recipe.name) ? recipe.name : "Sfx";
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, sampleRate, false);
            if (clip != null) clip.SetData(samples, 0);
            return clip;
        }

        public static float[] Render(SfxRecipe recipe)
        {
            float duration = recipe != null ? recipe.duration : 0f;
            var samples = new float[Mathf.Max(256, Mathf.CeilToInt(duration * sampleRate) + 1)];
            if (recipe == null) return samples;
            if (recipe.layers != null)
            {
                foreach (SfxLayer layer in recipe.layers)
                {
                    if (layer != null) RenderLayer(layer, samples);
                }
            }
            if (recipe.echoDelay > 0f && recipe.echoFeedback > 0f) ApplyEcho(samples, recipe.echoDelay, recipe.echoFeedback, recipe.echoDamping);
            if (recipe.drive > 0f) Saturate(samples, recipe.drive);
            RemoveDc(samples);
            ApplyFades(samples, recipe.tail);
            Normalize(samples, recipe.peak);
            return samples;
        }

        static void RenderLayer(SfxLayer layer, float[] output)
        {
            int start = Mathf.Max(0, Mathf.RoundToInt(layer.delay * sampleRate));
            int attackSamples = Mathf.Max(0, Mathf.RoundToInt(layer.attack * sampleRate));
            int sustainSamples = Mathf.Max(0, Mathf.RoundToInt(layer.sustain * sampleRate));
            int decaySamples = Mathf.Max(1, Mathf.RoundToInt(layer.decay * sampleRate));
            int decayStart = attackSamples + sustainSamples;
            int count = Mathf.Min(decayStart + decaySamples, output.Length - start);
            if (count <= 0) return;

            SfxWave wave = layer.wave;
            float ceiling = wave == SfxWave.Noise ? sampleRate : toneCeiling;
            double minFrequency = Mathf.Clamp(layer.minFrequency, 1f, ceiling);
            double maxFrequency = Mathf.Clamp(layer.maxFrequency, (float)minFrequency, ceiling);
            double startSlide = System.Math.Pow(2.0, layer.slide / (double)sampleRate);
            double slideAccel = System.Math.Pow(2.0, layer.slideAccel / ((double)sampleRate * sampleRate));
            double frequency = layer.frequency;
            double slideFactor = startSlide;

            float duty = Mathf.Clamp(layer.duty, 0.02f, 0.98f);
            float dutyStep = layer.dutySweep * invRate;
            bool vibrato = layer.vibratoDepth > 0f && layer.vibratoSpeed > 0f;
            float vibratoDepth = layer.vibratoDepth;
            float vibratoStep = layer.vibratoSpeed * invRate;
            float vibratoPhase = 0f;
            int arpeggioSample = layer.arpeggioTime > 0f ? Mathf.RoundToInt(layer.arpeggioTime * sampleRate) : -1;
            int repeatSamples = layer.repeatTime > 0f ? Mathf.Max(64, Mathf.RoundToInt(layer.repeatTime * sampleRate)) : 0;
            int localSample = 0;

            float phase = 0f;
            uint noiseState = SeedNoise(layer.seed);
            float noiseValue = NextNoise(ref noiseState);

            bool useDrive = layer.drive > 0f;
            float driveGain = 1f + layer.drive * 3f;

            bool useLowPass = layer.lowPass > 0f;
            float lowCutoff = Mathf.Clamp(layer.lowPass, 20f, toneCeiling);
            float lowSweep = Mathf.Pow(2f, layer.lowPassSweep * controlInterval * invRate);
            float damping = Mathf.Lerp(1.4f, 0.1f, layer.resonance);
            float a1 = 0f;
            float a2 = 0f;
            float a3 = 0f;
            float ic1 = 0f;
            float ic2 = 0f;

            bool useHighPass = layer.highPass > 0f;
            float highCutoff = Mathf.Clamp(layer.highPass, 10f, toneCeiling);
            float highSweep = Mathf.Pow(2f, layer.highPassSweep * controlInterval * invRate);
            float highCoefficient = 1f;
            float highState = 0f;
            float highInput = 0f;

            int crushBits = Mathf.Clamp(layer.crushBits, 0, 16);
            float crushLevels = crushBits > 0 ? 1 << (crushBits - 1) : 1f;
            float crushInverse = 1f / crushLevels;
            bool useCrushRate = layer.crushRate > 0f && layer.crushRate < sampleRate;
            float crushStep = layer.crushRate * invRate;
            float crushPhase = 1f;
            float crushHeld = 0f;

            float punch = Mathf.Max(0f, layer.punch);
            int decayPower = Mathf.Clamp(layer.decayPower, 1, 4);
            float attackScale = attackSamples > 0 ? (sustainSamples > 0 ? 1f + punch : 1f) / attackSamples : 0f;
            float sustainScale = sustainSamples > 0 ? 1f / sustainSamples : 0f;
            float decayScale = 1f / decaySamples;
            float gain = layer.gain;
            int controlCounter = 0;

            for (int i = 0; i < count; i++)
            {
                if (controlCounter == 0)
                {
                    controlCounter = controlInterval;
                    if (useLowPass)
                    {
                        float g = Mathf.Tan(Mathf.PI * lowCutoff * invRate);
                        a1 = 1f / (1f + g * (g + damping));
                        a2 = g * a1;
                        a3 = g * a2;
                        lowCutoff = Mathf.Clamp(lowCutoff * lowSweep, 20f, toneCeiling);
                    }
                    if (useHighPass)
                    {
                        highCoefficient = 1f / (1f + 2f * Mathf.PI * highCutoff * invRate);
                        highCutoff = Mathf.Clamp(highCutoff * highSweep, 10f, toneCeiling);
                    }
                }
                controlCounter--;

                if (repeatSamples > 0 && localSample >= repeatSamples)
                {
                    localSample = 0;
                    frequency = layer.frequency;
                    slideFactor = startSlide;
                    duty = Mathf.Clamp(layer.duty, 0.02f, 0.98f);
                }
                if (localSample == arpeggioSample) frequency *= layer.arpeggioMultiplier;
                localSample++;

                frequency *= slideFactor;
                slideFactor *= slideAccel;
                if (frequency < minFrequency) frequency = minFrequency;
                else if (frequency > maxFrequency) frequency = maxFrequency;
                if (dutyStep != 0f) duty = Mathf.Clamp(duty + dutyStep, 0.02f, 0.98f);

                float current = (float)frequency;
                if (vibrato)
                {
                    vibratoPhase += vibratoStep;
                    if (vibratoPhase >= 1f) vibratoPhase -= 1f;
                    current *= 1f + vibratoDepth * Sine(vibratoPhase);
                    if (current > ceiling) current = ceiling;
                }
                float step = current * invRate;

                float sample;
                if (wave == SfxWave.Noise)
                {
                    sample = noiseValue;
                }
                else if (wave == SfxWave.Square)
                {
                    float fall = phase + 1f - duty;
                    if (fall >= 1f) fall -= 1f;
                    sample = (phase < duty ? 1f : -1f) + PolyBlep(phase, step) - PolyBlep(fall, step);
                }
                else if (wave == SfxWave.Saw)
                {
                    sample = 2f * phase - 1f - PolyBlep(phase, step);
                }
                else if (wave == SfxWave.Triangle)
                {
                    sample = 1f - 4f * Mathf.Abs(phase - 0.5f);
                }
                else
                {
                    sample = Sine(phase);
                }

                phase += step;
                if (phase >= 1f)
                {
                    phase -= (int)phase;
                    if (wave == SfxWave.Noise) noiseValue = NextNoise(ref noiseState);
                }

                if (useDrive) sample = SoftClip(sample * driveGain);
                if (useLowPass)
                {
                    float v3 = sample - ic2;
                    float v1 = a1 * ic1 + a2 * v3;
                    float v2 = ic2 + a2 * ic1 + a3 * v3;
                    ic1 = 2f * v1 - ic1;
                    ic2 = 2f * v2 - ic2;
                    sample = v2;
                }
                if (useHighPass)
                {
                    float filtered = highCoefficient * (highState + sample - highInput);
                    highInput = sample;
                    highState = filtered;
                    sample = filtered;
                }

                float envelope;
                if (i < attackSamples)
                {
                    envelope = i * attackScale;
                }
                else if (i < decayStart)
                {
                    envelope = 1f + punch * (1f - (i - attackSamples) * sustainScale);
                }
                else
                {
                    float remaining = 1f - (i - decayStart) * decayScale;
                    envelope = remaining;
                    for (int power = 1; power < decayPower; power++) envelope *= remaining;
                }
                sample *= envelope;

                if (useCrushRate)
                {
                    crushPhase += crushStep;
                    if (crushPhase >= 1f)
                    {
                        crushPhase -= 1f;
                        crushHeld = sample;
                    }
                    sample = crushHeld;
                }
                if (crushBits > 0) sample = Mathf.Round(sample * crushLevels) * crushInverse;

                output[start + i] += sample * gain;
            }
        }

        static void ApplyEcho(float[] samples, float delay, float feedback, float damping)
        {
            int delaySamples = Mathf.Max(1, Mathf.RoundToInt(delay * sampleRate));
            float keep = 1f - Mathf.Clamp(damping, 0f, 0.95f);
            float amount = Mathf.Clamp(feedback, 0f, 0.95f);
            float state = 0f;
            for (int i = delaySamples; i < samples.Length; i++)
            {
                state += (samples[i - delaySamples] - state) * keep;
                samples[i] += state * amount;
            }
        }

        static void Saturate(float[] samples, float drive)
        {
            float loudest = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float value = samples[i] < 0f ? -samples[i] : samples[i];
                if (value > loudest) loudest = value;
            }
            if (loudest < 0.000001f) return;
            float gain = (1f + drive * 3f) / loudest;
            for (int i = 0; i < samples.Length; i++) samples[i] = SoftClip(samples[i] * gain);
        }

        static void RemoveDc(float[] samples)
        {
            float previousInput = 0f;
            float previousOutput = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float input = samples[i];
                float filtered = input - previousInput + dcPole * previousOutput;
                previousInput = input;
                previousOutput = filtered;
                samples[i] = filtered;
            }
        }

        static void Normalize(float[] samples, float peak)
        {
            float loudest = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float value = samples[i];
                if (float.IsNaN(value) || float.IsInfinity(value))
                {
                    samples[i] = 0f;
                    continue;
                }
                if (value < 0f) value = -value;
                if (value > loudest) loudest = value;
            }
            if (loudest < 0.000001f) return;
            float scale = Mathf.Clamp(peak, 0.05f, 1f) / loudest;
            for (int i = 0; i < samples.Length; i++) samples[i] *= scale;
        }

        static void ApplyFades(float[] samples, float tail)
        {
            int half = samples.Length / 2;
            int fadeIn = Mathf.Min(Mathf.RoundToInt(fadeTime * sampleRate), half);
            int fadeOut = Mathf.Min(Mathf.Max(fadeIn, Mathf.RoundToInt(tail * tailFade * sampleRate)), half);
            if (fadeIn > 0)
            {
                float inverse = 1f / fadeIn;
                for (int i = 0; i < fadeIn; i++) samples[i] *= i * inverse;
            }
            if (fadeOut > 0)
            {
                float inverse = 1f / fadeOut;
                int last = samples.Length - 1;
                for (int i = 0; i < fadeOut; i++) samples[last - i] *= i * inverse;
            }
        }

        static float PolyBlep(float t, float dt)
        {
            if (dt <= 0f) return 0f;
            if (t < dt)
            {
                t /= dt;
                return t + t - t * t - 1f;
            }
            if (t > 1f - dt)
            {
                t = (t - 1f) / dt;
                return t * t + t + t + 1f;
            }
            return 0f;
        }

        static float Sine(float phase)
        {
            float position = phase * sineSize;
            int index = (int)position;
            float fraction = position - index;
            index &= sineSize - 1;
            float a = sineTable[index];
            return a + (sineTable[index + 1] - a) * fraction;
        }

        static float SoftClip(float x)
        {
            if (x <= -3f) return -1f;
            if (x >= 3f) return 1f;
            float squared = x * x;
            return x * (27f + squared) / (27f + 9f * squared);
        }

        static uint SeedNoise(int seed)
        {
            uint state = unchecked((uint)seed * 747796405u + 2891336453u);
            if (state == 0u) state = 0x9E3779B9u;
            for (int i = 0; i < 4; i++) NextNoise(ref state);
            return state;
        }

        static float NextNoise(ref uint state)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (state >> 8) * (2f / 16777216f) - 1f;
        }

        static float[] BuildSineTable()
        {
            var table = new float[sineSize + 1];
            for (int i = 0; i <= sineSize; i++) table[i] = Mathf.Sin(i * Mathf.PI * 2f / sineSize);
            return table;
        }
    }
}
