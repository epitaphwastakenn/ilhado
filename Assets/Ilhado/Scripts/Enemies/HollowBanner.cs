using UnityEngine;

namespace Ilhado
{
    public class HollowBanner : MonoBehaviour, IPoolable
    {
        const float dropSeconds = 0.16f;
        const float fallSeconds = 2.4f;

        public Transform pole;
        public Transform[] cloth = new Transform[0];
        public Renderer[] plates = new Renderer[0];
        public Material fade;
        public Light lamp;
        public ParticleSystem motes;

        static readonly int fadeId = Shader.PropertyToID("_Fade");
        Material[] normal;
        MaterialPropertyBlock block;
        Quaternion[] rests;
        float power;
        float age;
        float seed;
        float leaving = -1f;

        void Awake()
        {
            normal = new Material[plates.Length];
            for (int i = 0; i < plates.Length; i++) normal[i] = plates[i].sharedMaterial;
            rests = new Quaternion[cloth.Length];
            for (int i = 0; i < cloth.Length; i++) rests[i] = cloth[i].localRotation;
            power = lamp != null ? lamp.intensity : 0f;
            block = new MaterialPropertyBlock();
        }

        public void OnSpawned()
        {
            age = 0f;
            leaving = -1f;
            seed = Random.value * 20f;
            for (int i = 0; i < plates.Length; i++)
            {
                plates[i].sharedMaterial = normal[i];
                plates[i].SetPropertyBlock(null);
                plates[i].enabled = true;
            }
            if (motes != null) motes.Play(true);
        }

        public void OnDespawned() { }

        public void Leave()
        {
            if (leaving >= 0f) return;
            leaving = 0f;
            if (motes != null) motes.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            age += dt;
            float drop = Mathf.Clamp01(age / dropSeconds);
            float shake = Mathf.Exp(-5f * Mathf.Max(0f, age - dropSeconds)) * Mathf.Sin(age * 34f) * 5f;
            pole.localPosition = Vector3.up * (0.5f * (1f - drop * drop));
            pole.localRotation = Quaternion.Euler(shake + 2.5f, 0f, shake * 0.6f + 1.5f);
            float wind = Time.time + seed;
            for (int i = 0; i < cloth.Length; i++)
            {
                float lag = i * 0.7f;
                float kick = Mathf.Exp(-2.4f * age) * Mathf.Sin(age * 13f - lag) * 16f;
                cloth[i].localRotation = rests[i] * Quaternion.Euler(Mathf.Sin(wind * 1.3f - lag) * (2.4f + i) + kick, 0f, Mathf.Sin(wind * 0.9f - lag * 0.8f) * 2.6f);
            }
            if (lamp != null) lamp.intensity = power * (0.85f + Mathf.PerlinNoise(wind * 2.4f, seed) * 0.4f) * (leaving < 0f ? drop : Mathf.Clamp01(1f - leaving * 1.4f));
            if (leaving < 0f) return;
            leaving += dt;
            float gone = Mathf.Clamp01((leaving - 0.8f) / (fallSeconds - 0.8f));
            for (int i = 0; i < plates.Length; i++)
            {
                if (fade != null && plates[i].sharedMaterial != fade) plates[i].sharedMaterial = fade;
                block.SetFloat(fadeId, gone);
                plates[i].SetPropertyBlock(block);
            }
            if (leaving >= fallSeconds) Pools.Despawn(gameObject);
        }
    }
}
