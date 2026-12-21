using UnityEngine;

namespace Ilhado
{
    public class Campfire : MonoBehaviour
    {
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
            AudioClip clip = FireAudio.Crackle();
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
                FxLights.Submit(fireLight.transform.position, baseRange * 0.7f, fireLight.color, fireLight.intensity * 0.35f);
            }
            if (flames != null)
            {
                float lick = Mathf.PerlinNoise(time * flameSpeed, seed + 41.7f);
                float sway = Mathf.PerlinNoise(seed + 7.1f, time * flameSpeed * 0.6f) - 0.5f;
                flames.localScale = new Vector3(flameScale.x * (0.9f + fast * 0.2f), flameScale.y * (0.78f + lick * 0.45f), flameScale.z * (0.9f + slow * 0.2f));
                flames.localRotation = Quaternion.Euler(sway * 8f, time * 25f % 360f, -sway * 8f);
            }
        }
    }
}
