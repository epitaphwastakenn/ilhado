using UnityEngine;

namespace Ilhado
{
    public class ChargeGlow : MonoBehaviour
    {
        public ParticleSystem inflow;
        public ParticleSystem sparks;
        public ParticleSystem pulse;
        public Transform ball;
        public Renderer ballRenderer;
        public Transform heart;
        public ParticleSystem halo;
        public Renderer haloRenderer;
        public Light glow;
        public AudioSource hum;
        public Color[] colors = { new Color(1f, 0.62f, 0.08f, 1f), new Color(0.1f, 0.92f, 0.32f, 1f), new Color(0.1f, 0.55f, 1f, 1f) };
        public float ballSize = 0.05f;
        public float lightIntensity = 1.5f;
        public float inflowRate = 46f;
        public float sparkRate = 26f;
        public float humVolume = 0.34f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        MaterialPropertyBlock block;
        SoundMuffle muffle;
        float strength;
        int level = -1;

        public void Set(float charge, int newLevel, bool charging)
        {
            float dt = Time.deltaTime;
            strength = Mathf.MoveTowards(strength, charging ? Mathf.Clamp01(charge) : 0f, dt * (charging ? 6f : 14f));
            bool visible = strength > 0.001f;
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
                if (visible) Begin();
            }
            if (!visible)
            {
                level = -1;
                return;
            }
            if (newLevel != level)
            {
                bool risen = level >= 0 && newLevel > level;
                level = newLevel;
                Recolor(colors[Mathf.Clamp(level, 0, colors.Length - 1)]);
                if (risen) pulse.Play(true);
            }
            float tremble = 1f + Mathf.Sin(Time.time * (30f + 25f * strength)) * 0.09f;
            float size = ballSize * (0.35f + 0.4f * strength + 0.3f * Mathf.Max(0, level)) * tremble;
            ball.localScale = Vector3.one * size;
            ball.localRotation = Quaternion.Euler(Time.time * 210f, Time.time * 330f, 0f);
            heart.localScale = Vector3.one * (0.62f + 0.08f * Mathf.Sin(Time.time * 47f));
            glow.intensity = lightIntensity * strength * tremble;
            ParticleSystem.EmissionModule flow = inflow.emission;
            flow.rateOverTime = inflowRate * strength;
            ParticleSystem.EmissionModule spit = sparks.emission;
            spit.rateOverTime = level > 0 ? sparkRate * level : 0f;
            UpdateHum();
        }

        void Begin()
        {
            halo.Play(false);
            inflow.Play(false);
            sparks.Play(false);
        }

        void Recolor(Color color)
        {
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(baseColorId, color);
            haloRenderer.SetPropertyBlock(block);
            Color shell = Color.Lerp(color, Color.white, 0.25f);
            shell.a = 0.62f;
            block.SetColor(baseColorId, shell);
            ballRenderer.SetPropertyBlock(block);
            glow.color = color;
            Paint(inflow, color);
            Paint(sparks, color);
            Paint(pulse, color);
        }

        static void Paint(ParticleSystem system, Color color)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient(color, Color.Lerp(color, Color.white, 0.6f));
        }

        void UpdateHum()
        {
            if (hum == null) return;
            if (hum.clip == null && SfxPlayer.instance != null)
            {
                AudioClip[] clips = SfxPlayer.instance.ClipsOf(SfxId.PlasmaHum);
                if (clips != null && clips.Length > 0) hum.clip = clips[0];
            }
            if (hum.clip == null) return;
            if (muffle == null) hum.TryGetComponent(out muffle);
            hum.volume = humVolume * Mathf.Lerp(0.25f, 1f, strength) * (muffle != null ? muffle.gain : 1f);
            hum.pitch = Mathf.Lerp(0.55f, 1.55f, strength) * (level >= 2 ? 1f + Mathf.Sin(Time.time * 26f) * 0.03f : 1f);
            if (!hum.isPlaying) hum.Play();
        }
    }
}
