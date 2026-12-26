using UnityEngine;

namespace Ilhado
{
    public class MagicPit : MonoBehaviour, IPoolable
    {
        const float opening = 0.26f;
        const float closing = 0.17f;

        static readonly int strengthId = Shader.PropertyToID("_Strength");

        public Transform lens;
        public Renderer lensRenderer;
        public Transform disc;
        public Renderer discRenderer;
        public Transform debris;
        public ParticleSystem[] flow = new ParticleSystem[0];
        public MagicSigil ground;
        public Light lamp;
        public SoundLoop voice;
        public GameObject blast;
        public Color tint = new Color(0.62f, 0.4f, 1f, 1f);
        public float size = 1.5f;

        MaterialPropertyBlock block;
        float seconds;
        float age;
        bool open;

        public void OnSpawned()
        {
            open = false;
            age = 0f;
            Shape(0f, 0f);
            ground.OnSpawned();
            lamp.enabled = false;
        }

        public void OnDespawned()
        {
            open = false;
            for (int i = 0; i < flow.Length; i++) flow[i].Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (voice != null) voice.Set(false, 0f, 1f);
        }

        public void Open(float duration)
        {
            seconds = Mathf.Max(0.5f, duration);
            age = 0f;
            open = true;
            lamp.enabled = true;
            Vector3 point = transform.position;
            bool floor = Physics.Raycast(point, Vector3.down, out RaycastHit hit, 3.2f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            ground.gameObject.SetActive(floor);
            if (floor) ground.Place(hit.point + hit.normal * 0.04f, hit.normal, MagicRules.voidReach * 0.72f);
            for (int i = 0; i < flow.Length; i++) flow[i].Play(false);
            Sfx.PlayAt(SfxId.VoidCast, point, 0.8f, 0.7f);
            ProjectileSystem.Rumble(point, 4f, 0.16f);
        }

        void Update()
        {
            if (!open) return;
            age += Time.deltaTime;
            float left = seconds - age;
            float grown = Mathf.Clamp01(age / opening);
            float shut = Mathf.Clamp01(1f - left / closing);
            float swell = 1f - (1f - grown) * (1f - grown);
            float breath = 1f + 0.05f * Mathf.Sin(age * 21f) + 0.18f * age / seconds;
            float power = swell * breath * (1f - shut * shut * 0.94f);
            Shape(power, swell * Mathf.Lerp(1f, 2.6f, shut));
            disc.localRotation *= Quaternion.AngleAxis(Time.deltaTime * Mathf.Lerp(260f, 900f, age / seconds), Vector3.up);
            debris.localRotation *= Quaternion.AngleAxis(Time.deltaTime * Mathf.Lerp(130f, 620f, age / seconds), Vector3.up);
            debris.localScale = Vector3.one * (Mathf.Lerp(1.25f, 0.55f, age / seconds) * swell * (1f - shut));
            if (ground.gameObject.activeSelf)
            {
                ground.Hurry(-6f - 10f * age / seconds);
                ground.Paint(tint, swell, (0.55f + 0.35f * age / seconds) * (1f - shut), shut * 0.6f);
            }
            lamp.intensity = (2.4f + 2.2f * age / seconds + Random.Range(-0.3f, 0.3f)) * swell * (1f - shut * 0.8f);
            if (voice != null) voice.Set(left > closing, 0.9f * swell, Mathf.Lerp(0.8f, 1.5f, age / seconds));
            if (left <= 0.3f)
            {
                for (int i = 0; i < flow.Length; i++) flow[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
            if (left > 0f) return;
            open = false;
            Vector3 point = transform.position;
            Vfx.Spawn(blast, point, Quaternion.identity);
            Sfx.PlayAt(SfxId.VoidBurst, point, 1f, Random.Range(0.95f, 1.03f));
            ProjectileSystem.Rumble(point, 5f, 0.6f);
            Pools.Despawn(gameObject);
        }

        void Shape(float power, float glare)
        {
            lens.localScale = Vector3.one * (size * 4f * Mathf.Max(0.001f, power));
            disc.localScale = Vector3.one * (size * Mathf.Max(0.001f, power));
            if (block == null) block = new MaterialPropertyBlock();
            block.SetFloat(strengthId, glare);
            lensRenderer.SetPropertyBlock(block);
            discRenderer.SetPropertyBlock(block);
        }
    }
}
