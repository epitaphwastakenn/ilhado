using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class Campfire : MonoBehaviour
    {
        static AudioClip crackleClip;

        public Light fireLight;
        public AudioSource crackleSource;
        public Transform flames;
        public float baseIntensity = 2.6f;
        public float baseRange = 9f;
        public float flickerSpeed = 6.5f;
        public float flameSpeed = 9f;

        float seed;
        Vector3 flameScale = Vector3.one;
        bool headless;

        void Awake()
        {
            seed = Random.Range(0f, 100f);
            if (flames != null) flameScale = flames.localScale;
            headless = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        }

        void Start()
        {
            if (headless || crackleSource == null) return;
            AudioClip clip = CrackleClip();
            if (clip == null) return;
            crackleSource.clip = clip;
            crackleSource.loop = true;
            crackleSource.time = Random.Range(0f, Mathf.Max(0f, clip.length - 0.05f));
            crackleSource.Play();
        }

        void Update()
        {
            if (headless) return;
            float time = Time.time;
            float slow = Mathf.PerlinNoise(time * flickerSpeed * 0.35f, seed);
            float fast = Mathf.PerlinNoise(time * flickerSpeed, seed + 17.3f);
            float flicker = 0.72f + slow * 0.38f + fast * 0.22f;
            if (fireLight != null)
            {
                fireLight.intensity = baseIntensity * flicker;
                fireLight.range = baseRange * (0.92f + slow * 0.12f);
            }
            if (flames != null)
            {
                float lick = Mathf.PerlinNoise(time * flameSpeed, seed + 41.7f);
                float sway = Mathf.PerlinNoise(seed + 7.1f, time * flameSpeed * 0.6f) - 0.5f;
                flames.localScale = new Vector3(flameScale.x * (0.9f + fast * 0.2f), flameScale.y * (0.78f + lick * 0.45f), flameScale.z * (0.9f + slow * 0.2f));
                flames.localRotation = Quaternion.Euler(sway * 8f, time * 25f % 360f, -sway * 8f);
            }
        }

        static AudioClip CrackleClip()
        {
            if (crackleClip != null) return crackleClip;
            var recipe = new SfxRecipe { name = "SfxFogueira", peak = 0.6f };
            var random = new System.Random(7781);
            var layers = new SfxLayer[19];
            layers[0] = new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, sustain = 2.4f, decay = 0f, lowPass = 700f, highPass = 60f, gain = 0.22f, seed = 3 };
            layers[1] = new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, sustain = 2.4f, decay = 0f, lowPass = 2600f, highPass = 900f, gain = 0.06f, seed = 9 };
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
            crackleClip = SfxSynth.CreateClip(recipe);
            return crackleClip;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            crackleClip = null;
        }
    }
}
