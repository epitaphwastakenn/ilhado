using UnityEngine;

namespace Ilhado
{
    public enum SfxWave
    {
        Square,
        Saw,
        Sine,
        Triangle,
        Noise
    }

    public class SfxLayer
    {
        public SfxWave wave = SfxWave.Square;
        public float delay;
        public float gain = 1f;
        public float frequency = 440f;
        public float slide;
        public float slideAccel;
        public float minFrequency = 20f;
        public float maxFrequency = 44100f;
        public float vibratoDepth;
        public float vibratoSpeed;
        public float duty = 0.5f;
        public float dutySweep;
        public float attack;
        public float sustain = 0.05f;
        public float decay = 0.1f;
        public float punch;
        public int decayPower = 1;
        public float lowPass;
        public float lowPassSweep;
        public float resonance;
        public float highPass;
        public float highPassSweep;
        public float arpeggioTime;
        public float arpeggioMultiplier = 1f;
        public float repeatTime;
        public float drive;
        public int crushBits;
        public float crushRate;
        public int seed = 1;

        public float duration => Mathf.Max(0f, attack) + Mathf.Max(0f, sustain) + Mathf.Max(0f, decay);
        public float end => Mathf.Max(0f, delay) + duration;

        public SfxLayer Clone() => (SfxLayer)MemberwiseClone();
    }

    public class SfxRecipe
    {
        public string name = "Sfx";
        public SfxLayer[] layers = new SfxLayer[0];
        public float peak = 0.8f;
        public float echoDelay;
        public float echoFeedback;
        public float echoDamping = 0.4f;
        public float tail;
        public float drive;

        public float duration
        {
            get
            {
                float longest = 0f;
                if (layers != null)
                {
                    foreach (SfxLayer layer in layers)
                    {
                        if (layer != null && layer.end > longest) longest = layer.end;
                    }
                }
                return longest + Mathf.Max(0f, tail);
            }
        }
    }
}
