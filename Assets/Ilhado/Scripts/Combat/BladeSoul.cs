using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class BladeSoul : BladeGlow
    {
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int waveId = Shader.PropertyToID("_Wave");
        static readonly Vector3 eyeLamp = new Vector3(-0.1f, 0.16f, 0.02f);

        public Renderer[] veins = new Renderer[0];
        public Renderer[] bodies = new Renderer[0];
        public BladeCharm[] charms = new BladeCharm[0];
        public Transform[] growths = new Transform[0];
        public ParticleSystem shed;
        public float shedRate = 80f;
        public float calm = 0.62f;
        public float breath = 0.1f;
        public float breathPace = 1.7f;
        public float eager = 0.5f;
        public float warmth = 0.95f;

        MaterialPropertyBlock block;
        float heat;
        float wanted;
        float burst;
        float wave = -1f;
        float shownPower = -1f;
        float shownWave = -2f;
        float feeding = -1f;
        bool visibleNow = true;
        ShadowCastingMode shade = ShadowCastingMode.On;
        Transform eye;
        bool near;

        public void Warm(float amount) => wanted = Mathf.Clamp01(amount);

        public void Surge(float strength)
        {
            burst = Mathf.Max(burst, strength);
            wave = 0f;
        }

        public void Watch(Transform viewer) => eye = viewer;

        public override void Dress(int layer, bool view)
        {
            base.Dress(layer, view);
            if (lamp != null) lamp.color = Color.Lerp(lamp.color, Color.white, 0.55f);
            near = view;
            if (!view)
            {
                brightness *= 0.38f;
                return;
            }
            Shade(ShadowCastingMode.Off);
            shedRate *= 0.55f;
        }

        public void Shade(ShadowCastingMode mode)
        {
            if (shade == mode) return;
            shade = mode;
            foreach (Renderer body in bodies) if (body != null) body.shadowCastingMode = mode;
            foreach (Renderer vein in veins) if (vein != null) vein.shadowCastingMode = mode;
        }

        public void Appear(bool shown)
        {
            if (visibleNow == shown) return;
            visibleNow = shown;
            foreach (Renderer body in bodies) if (body != null) body.enabled = shown;
            foreach (Renderer vein in veins) if (vein != null) vein.enabled = shown;
            foreach (BladeCharm charm in charms) if (charm != null) charm.Settle();
            if (!shown && shed != null) shed.Clear(false);
        }

        public override void Snap()
        {
            base.Snap();
            heat = wanted;
            burst = 0f;
            wave = -1f;
            Grow(1f);
            foreach (BladeCharm charm in charms) if (charm != null) charm.Settle();
        }

        public override void Step(bool visible, float effort, float dt)
        {
            base.Step(visible, effort, dt);
            heat = Mathf.MoveTowards(heat, wanted, dt * (wanted > heat ? 5f : 1.6f));
            burst = Mathf.MoveTowards(burst, 0f, dt * 2.6f);
            if (wave >= 0f)
            {
                wave += dt * 3.4f;
                if (wave > 1.25f) wave = -1f;
            }
            float flow = calm + breath * Mathf.Sin(Time.time * breathPace) + warmth * heat + eager * effort + burst * 1.5f;
            if (lamp != null && lamp.enabled)
            {
                lamp.intensity *= near ? 0.7f + heat * 0.3f + burst * 0.22f : 0.7f + heat * 0.7f + burst * 1.3f;
                if (eye != null) lamp.transform.position = eye.TransformPoint(eyeLamp);
            }
            if (shed != null)
            {
                float rate = visible && effort >= 0.99f ? shedRate : 0f;
                if (rate != feeding)
                {
                    feeding = rate;
                    ParticleSystem.EmissionModule emission = shed.emission;
                    emission.rateOverTime = rate;
                    if (rate > 0f && !shed.isPlaying) shed.Play(false);
                }
            }
            if (!visibleNow || veins.Length > 0 && !veins[0].isVisible) return;
            foreach (BladeCharm charm in charms) if (charm != null) charm.Swing(dt);
            if (growths.Length > 0) Grow(dt * 9f);
            Paint(flow);
        }

        void Grow(float step)
        {
            for (int i = 0; i < growths.Length; i++)
            {
                float goal = wanted * growths.Length >= i + 0.99f ? 1f : 0f;
                float size = Mathf.MoveTowards(growths[i].localScale.y, goal, goal > 0f ? step : step * 0.6f);
                growths[i].localScale = Vector3.one * size;
                if (growths[i].gameObject.activeSelf != size > 0.01f) growths[i].gameObject.SetActive(size > 0.01f);
            }
        }

        void Paint(float flow)
        {
            if (Mathf.Abs(flow - shownPower) < 0.004f && Mathf.Approximately(wave, shownWave)) return;
            shownPower = flow;
            shownWave = wave;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetFloat(powerId, flow);
            block.SetFloat(waveId, wave);
            foreach (Renderer vein in veins) if (vein != null) vein.SetPropertyBlock(block);
        }
    }
}
