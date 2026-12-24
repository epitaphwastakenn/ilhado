using UnityEngine;

namespace Ilhado
{
    public class EnemyPuddle : MonoBehaviour, IPoolable
    {
        const float openTime = 0.45f;
        const float closeTime = 1.6f;

        static readonly int openId = Shader.PropertyToID("_Open");
        static readonly int boilId = Shader.PropertyToID("_Boil");
        static readonly int seedId = Shader.PropertyToID("_Seed");

        public Renderer surface;
        public ParticleSystem bubbles;
        public float calmRate = 3f;
        public float boilRate = 46f;

        MaterialPropertyBlock block;
        float age;
        float life;
        float boilEnd = -1f;
        float boil;
        float seed;
        bool timed;

        public void OnSpawned()
        {
            timed = false;
            boil = 0f;
            boilEnd = -1f;
            seed = Random.value * 40f;
            Drive(0f, 0f);
        }

        public void OnDespawned() => timed = false;

        public void Show(float radius, float seconds)
        {
            timed = true;
            age = 0f;
            life = seconds;
            transform.localScale = new Vector3(radius * 2f, 1f, radius * 2f);
        }

        public void Boil(float seconds)
        {
            boilEnd = age + seconds;
            life = Mathf.Max(life, boilEnd + 0.8f);
        }

        public void Drive(float open, float heat)
        {
            if (block == null) block = new MaterialPropertyBlock();
            bool visible = open > 0.01f;
            if (surface.enabled != visible) surface.enabled = visible;
            if (bubbles != null)
            {
                ParticleSystem.EmissionModule emission = bubbles.emission;
                emission.rateOverTime = visible ? Mathf.Lerp(calmRate, boilRate, heat) * open : 0f;
            }
            if (!visible) return;
            block.SetFloat(openId, open);
            block.SetFloat(boilId, heat);
            block.SetFloat(seedId, seed);
            surface.SetPropertyBlock(block);
        }

        void Update()
        {
            if (!timed) return;
            age += Time.deltaTime;
            boil = Mathf.MoveTowards(boil, age < boilEnd ? 1f : 0f, Time.deltaTime * 3.5f);
            float grow = Mathf.Clamp01(age / openTime);
            float open = (1f - (1f - grow) * (1f - grow)) * Mathf.Clamp01((life - age) / closeTime);
            Drive(open, boil);
            if (age < life) return;
            timed = false;
            Pools.Despawn(gameObject);
        }
    }
}
