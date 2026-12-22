using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class BossShockwave : MonoBehaviour, IPoolable
    {
        const float dustLinger = 1.1f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static MaterialPropertyBlock block;

        public Transform ring;
        public Renderer[] renderers = new Renderer[0];
        public ParticleSystem dust;
        public float bandHeight = 1.1f;
        public float alpha = 0.85f;
        public float fadeTime = 0.35f;

        Color color = Color.white;
        float radius;
        float maxRadius = 10f;
        float speed = 10f;
        float fade;
        bool finished;
        bool active;

        public void OnSpawned()
        {
            active = false;
            finished = false;
            radius = 0f;
            fade = 0f;
        }

        public void OnDespawned()
        {
            active = false;
            if (dust != null) dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Launch(Vector3 center, float maximum, float waveSpeed, Color tint)
        {
            transform.SetPositionAndRotation(center + Vector3.up * 0.05f, Quaternion.identity);
            transform.localScale = Vector3.one;
            maxRadius = Mathf.Max(1f, maximum);
            speed = Mathf.Max(1f, waveSpeed);
            color = tint;
            radius = 0.4f;
            fade = 0f;
            finished = false;
            active = true;
            if (dust != null)
            {
                ParticleSystem.MainModule main = dust.main;
                main.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(tint, Color.white, 0.5f), Color.Lerp(tint, Color.gray, 0.5f));
                dust.Clear(true);
                dust.Play(true);
            }
            Apply();
        }

        void Update()
        {
            if (!active) return;
            float dt = Time.deltaTime;
            if (!finished)
            {
                radius = Mathf.Min(maxRadius, radius + speed * dt);
                if (radius >= maxRadius)
                {
                    finished = true;
                    if (dust != null) dust.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }
            }
            else
            {
                fade += dt;
                if (fade >= (dust != null ? Mathf.Max(fadeTime, dustLinger) : fadeTime))
                {
                    active = false;
                    Pools.Despawn(gameObject);
                    return;
                }
            }
            Apply();
        }

        void Apply()
        {
            if (ring != null) ring.localScale = new Vector3(radius, bandHeight, radius);
            if (dust != null)
            {
                ParticleSystem.ShapeModule shape = dust.shape;
                shape.radius = Mathf.Max(0.1f, radius);
            }
            float visible = finished ? 1f - Mathf.Clamp01(fade / Mathf.Max(0.01f, fadeTime)) : 1f;
            float closing = Mathf.Clamp01((maxRadius - radius) / Mathf.Max(1f, maxRadius * 0.15f));
            Paint(alpha * visible * Mathf.Lerp(0.55f, 1f, closing));
        }

        void Paint(float value)
        {
            if (renderers == null || renderers.Length == 0) return;
            if (block == null) block = new MaterialPropertyBlock();
            var tint = new Color(color.r, color.g, color.b, Mathf.Clamp01(value));
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer target = renderers[i];
                if (target == null) continue;
                target.GetPropertyBlock(block);
                block.SetColor(baseColorId, tint);
                target.SetPropertyBlock(block);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            block = null;
        }
    }
}
