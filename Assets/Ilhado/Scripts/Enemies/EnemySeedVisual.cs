using UnityEngine;

namespace Ilhado
{
    public class EnemySeedVisual : MonoBehaviour, IPoolable
    {
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        public Transform body;
        public Transform heart;
        public Renderer shine;
        public ParticleSystem trail;
        public Light lamp;
        public GameObject landVfx;
        public GameObject burstVfx;
        public float burstScale = 1f;
        public float swollen = 1.9f;

        MaterialPropertyBlock block;
        EnemyLobPath path;
        Color tone;
        float lampPower;
        float fuse;
        float age;
        bool flying;
        bool planted;
        Vector3 spin;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            if (shine != null) tone = shine.sharedMaterial.GetColor(emissionId);
            if (lamp != null) lampPower = lamp.intensity;
        }

        public void OnSpawned()
        {
            flying = false;
            planted = false;
            age = 0f;
        }

        public void OnDespawned()
        {
            flying = false;
            planted = false;
        }

        public void Launch(EnemyLobPath value, float seconds)
        {
            path = value;
            fuse = seconds;
            age = 0f;
            flying = true;
            planted = false;
            spin = Random.insideUnitSphere * 700f;
            transform.position = path.from;
            if (body != null) body.localScale = Vector3.one;
            if (trail != null) trail.Play(true);
        }

        void Glow(float power)
        {
            if (shine != null)
            {
                block.SetColor(emissionId, tone * power);
                shine.SetPropertyBlock(block);
            }
            if (lamp != null) lamp.intensity = lampPower * power;
        }

        void Update()
        {
            if (flying) Fly();
            else if (planted) Swell();
        }

        void Fly()
        {
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / Mathf.Max(0.05f, path.seconds));
            transform.position = path.At(t);
            if (body != null) body.Rotate(spin * Time.deltaTime, Space.Self);
            Glow(1f);
            if (t < 1f) return;
            flying = false;
            planted = true;
            age = 0f;
            if (trail != null) trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (landVfx != null) Vfx.Spawn(landVfx, path.to, Quaternion.identity);
            Sfx.PlayAt(SfxId.LumeHit, path.to, 0.6f, Random.Range(1.2f, 1.35f), 24f);
        }

        void Swell()
        {
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / Mathf.Max(0.05f, fuse));
            float beat = Mathf.Sin(t * t * 38f) * 0.5f + 0.5f;
            float size = Mathf.Lerp(1.05f, swollen, t * t) * (1f + beat * 0.12f);
            if (body != null) body.localScale = new Vector3(size, size * 0.92f, size);
            Glow(1f + t * 1.6f + beat * 0.9f);
            if (t < 1f) return;
            planted = false;
            if (burstVfx != null) Vfx.Spawn(burstVfx, path.to + Vector3.up * 0.1f, Quaternion.identity, burstScale);
            Sfx.PlayAt(SfxId.VoidBurst, path.to, 0.85f, Random.Range(1.15f, 1.3f), 38f);
            BossFx.Shake(path.to, 9f, 0.2f);
            Pools.Despawn(gameObject);
        }
    }
}
