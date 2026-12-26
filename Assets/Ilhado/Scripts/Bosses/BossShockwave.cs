using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class BossShockwave : MonoBehaviour, IPoolable
    {
        const float dustLinger = 1.1f;
        const float eye = 6f;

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
        float shown = float.NaN;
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
            speed = waveSpeed < 0f ? Mathf.Min(-1f, waveSpeed) : Mathf.Max(1f, waveSpeed);
            color = tint;
            radius = waveSpeed < 0f ? maxRadius : 0.4f;
            fade = 0f;
            shown = float.NaN;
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
                radius = Mathf.Clamp(radius + speed * dt, 0.4f, maxRadius);
                if (speed > 0f ? radius >= maxRadius : radius <= eye)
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
            float closing = speed < 0f ? Mathf.Clamp01((radius - eye) / 3f) : Mathf.Clamp01((maxRadius - radius) / Mathf.Max(1f, maxRadius * 0.15f));
            Paint(alpha * visible * Mathf.Lerp(0.55f, 1f, closing));
        }

        void Paint(float value)
        {
            if (renderers == null || renderers.Length == 0) return;
            value = Mathf.Clamp01(value);
            if (value == shown) return;
            shown = value;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(baseColorId, new Color(color.r, color.g, color.b, value));
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer target = renderers[i];
                if (target == null) continue;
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
