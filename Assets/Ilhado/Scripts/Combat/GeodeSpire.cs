using UnityEngine;

namespace Ilhado
{
    public class GeodeSpire : MonoBehaviour, IPoolable
    {
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int waveId = Shader.PropertyToID("_Wave");

        const float riseTime = 0.1f;
        const float settleTime = 0.2f;
        const float breakTime = 0.14f;
        const float debrisTime = 1f;

        public Transform[] shapes = new Transform[0];
        public Renderer[] skins = new Renderer[0];
        public Transform[] soils = new Transform[0];
        public ParticleSystem[] burst = new ParticleSystem[0];
        public ParticleSystem[] shatter = new ParticleSystem[0];
        public Light lamp;
        public float lampPower = 2.6f;

        MaterialPropertyBlock block;
        float age;
        float wait;
        float hold;
        float size;
        int pick;
        int soil;
        bool risen;
        bool broken;
        bool lit;

        public void OnSpawned()
        {
            age = 0f;
            risen = false;
            broken = false;
            for (int i = 0; i < shapes.Length; i++) shapes[i].gameObject.SetActive(false);
            for (int i = 0; i < soils.Length; i++) soils[i].gameObject.SetActive(false);
            if (lamp != null) lamp.enabled = false;
        }

        public void OnDespawned()
        {
            foreach (ParticleSystem system in burst) system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach (ParticleSystem system in shatter) system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Raise(int variant, float delay, float seconds, float scale, bool bright)
        {
            pick = Mathf.Abs(variant) % shapes.Length;
            soil = Mathf.Abs(variant * 7 + 3) % soils.Length;
            wait = delay;
            hold = seconds;
            size = scale;
            lit = bright;
            age = 0f;
        }

        void Update()
        {
            age += Time.deltaTime;
            float t = age - wait;
            if (t < 0f) return;
            if (!risen) Rise();
            float end = riseTime + settleTime + hold;
            if (t < end)
            {
                Stand(t, end);
                return;
            }
            if (!broken) Break();
            float gone = (t - end) / breakTime;
            shapes[pick].localScale = Vector3.one * (size * Mathf.Clamp01(1f - gone * gone));
            soils[soil].localScale = Vector3.one * (size * Mathf.Clamp01(1f - (t - end) / debrisTime * 1.6f));
            if (lamp != null) lamp.intensity = lampPower * 1.6f * Mathf.Clamp01(1f - gone * 0.6f);
            if (lamp != null && gone > 1.6f) lamp.enabled = false;
            if (t > end + debrisTime) Pools.Despawn(gameObject);
        }

        void Rise()
        {
            risen = true;
            shapes[pick].gameObject.SetActive(true);
            soils[soil].gameObject.SetActive(true);
            foreach (ParticleSystem system in burst) system.Play(false);
            if (lamp != null) lamp.enabled = lit;
            Sfx.PlayAt(SfxId.GeodeHit, transform.position, 0.75f, Random.Range(0.62f, 0.8f));
        }

        void Break()
        {
            broken = true;
            foreach (ParticleSystem system in shatter) system.Play(false);
            Sfx.PlayAt(SfxId.CrystalBreak, transform.position, 0.5f, Random.Range(0.9f, 1.15f));
        }

        void Stand(float t, float end)
        {
            float rise = Mathf.Clamp01(t / riseTime);
            float after = Mathf.Clamp01((t - riseTime) / settleTime);
            float spring = rise < 1f ? 1f - (1f - rise) * (1f - rise) : 1f + 0.14f * Mathf.Sin(after * Mathf.PI * 2f) * (1f - after);
            shapes[pick].localScale = new Vector3(Mathf.Lerp(0.72f, 1f, rise), spring, Mathf.Lerp(0.72f, 1f, rise)) * size;
            shapes[pick].localPosition = Vector3.down * (1.05f * size * (1f - Mathf.Min(1f, spring)));
            soils[soil].localScale = Vector3.one * (size * Mathf.Min(1f, spring));
            float cool = Mathf.Exp(-t * 3.4f);
            float strain = Mathf.InverseLerp(end - 0.35f, end, t);
            float power = 0.62f + 1.9f * cool + 1.5f * strain * strain;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetFloat(powerId, power);
            block.SetFloat(waveId, t < 0.5f ? t * 2.4f : -1f);
            skins[pick].SetPropertyBlock(block);
            if (lamp != null && lit) lamp.intensity = lampPower * (0.25f + cool + strain * 0.7f);
        }
    }
}
