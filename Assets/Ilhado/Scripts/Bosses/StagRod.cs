using UnityEngine;

namespace Ilhado
{
    public class StagRod : MonoBehaviour, IPoolable
    {
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        public Transform body;
        public Renderer[] glows = new Renderer[0];
        public ParticleSystem[] bursts = new ParticleSystem[0];
        public ParticleSystem shatter;
        public Transform tip;
        public float depth = 6f;
        public float riseTime = 0.16f;
        public float sinkTime = 0.5f;

        MaterialPropertyBlock block;
        float age;
        float hold = 2f;
        float charge;
        float wanted;
        float spin;
        bool active;
        bool broken;

        public Vector3 tipPoint => tip != null ? tip.position : transform.position + Vector3.up * 4f;

        public void OnSpawned()
        {
            age = 0f;
            charge = 0f;
            wanted = 0.25f;
            hold = 2f;
            spin = Random.Range(0f, 360f);
            active = true;
            broken = false;
            if (body != null) body.gameObject.SetActive(true);
            for (int i = 0; i < bursts.Length; i++) bursts[i].Play(true);
            Apply();
        }

        public void OnDespawned() => active = false;

        public void Begin(float seconds) => hold = seconds;

        public void Charge(float level) => wanted = level;

        public void Break()
        {
            if (broken || !active) return;
            broken = true;
            if (body != null) body.gameObject.SetActive(false);
            if (shatter != null) shatter.Play(true);
            Pools.DespawnAfter(gameObject, 1.4f);
        }

        void Update()
        {
            if (!active || broken) return;
            age += Time.deltaTime;
            if (age >= riseTime + hold)
            {
                Break();
                return;
            }
            Apply();
        }

        void Apply()
        {
            if (body == null) return;
            float t = Mathf.Clamp01(age / Mathf.Max(0.01f, riseTime));
            float grown = 1f + 2.2f * Mathf.Pow(t - 1f, 3f) + 1.2f * Mathf.Pow(t - 1f, 2f);
            float shake = age < riseTime + 0.3f ? Mathf.Sin(age * 62f) * 5f * (1f - Mathf.Clamp01(age / (riseTime + 0.3f))) : 0f;
            body.localPosition = Vector3.down * (depth * (1f - grown));
            body.localRotation = Quaternion.Euler(shake, spin, shake * 0.6f);
            charge = Mathf.MoveTowards(charge, wanted, Time.deltaTime * 4f);
            if (block == null) block = new MaterialPropertyBlock();
            float level = 0.5f + charge * (2.4f + 0.7f * Mathf.Sin(age * 31f));
            block.SetColor(emissionId, new Color(level, level, level, 1f));
            for (int i = 0; i < glows.Length; i++) glows[i].SetPropertyBlock(block);
        }
    }
}
