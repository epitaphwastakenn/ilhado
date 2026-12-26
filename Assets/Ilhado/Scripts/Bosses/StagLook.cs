using UnityEngine;

namespace Ilhado
{
    public class StagLook : MonoBehaviour
    {
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int flareId = Shader.PropertyToID("_Flare");
        static readonly int dragId = Shader.PropertyToID("_Drag");
        static readonly int pulseId = Shader.PropertyToID("_Pulse");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int spanId = Shader.PropertyToID("_Span");
        static readonly int meltId = Shader.PropertyToID("_Melt");
        static readonly int alphaId = Shader.PropertyToID("_Alpha");
        static readonly int tailId = Shader.PropertyToID("_Tail");

        public Renderer[] veils = new Renderer[0];
        public Renderer horns;
        public Renderer marks;
        public Renderer body;
        public Renderer spirit;
        public Transform crest;
        public Light halo;
        public ParticleSystem motes;
        public float haloPower = 2.6f;
        public float tallness = 17.5f;
        public Color haloLow = new Color(0.42f, 1f, 0.72f, 1f);
        public Color haloHigh = new Color(0.86f, 0.5f, 1f, 1f);

        const float haloGain = 36f;

        MaterialPropertyBlock veilBlock;
        MaterialPropertyBlock hornBlock;
        MaterialPropertyBlock markBlock;
        MaterialPropertyBlock spiritBlock;
        Vector3 lastCrest;
        Vector3 drag;
        Vector3 smoothDrag;
        float pulse = -1f;
        float pulseSpeed;
        float shownMotes = -1f;
        bool known;

        public float flare { get; private set; }
        public float power { get; private set; }

        public void Restart()
        {
            known = false;
            drag = Vector3.zero;
            smoothDrag = Vector3.zero;
            pulse = -1f;
            flare = 0f;
            power = 0f;
            shownMotes = -1f;
        }

        public void Pulse(float speed)
        {
            pulse = 0f;
            pulseSpeed = speed;
        }

        public void Show(float wantedPower, float wantedFlare, float glow, float dt)
        {
            if (!BossFx.canRender) return;
            power = Mathf.MoveTowards(power, wantedPower, dt * 1.6f);
            flare = Mathf.Lerp(flare, wantedFlare, 1f - Mathf.Exp(-6f * dt));
            Stream(dt);
            if (pulse >= 0f)
            {
                pulse += dt * pulseSpeed;
                if (pulse > 1.6f) pulse = -1f;
            }
            if (veilBlock == null)
            {
                veilBlock = new MaterialPropertyBlock();
                hornBlock = new MaterialPropertyBlock();
                markBlock = new MaterialPropertyBlock();
            }
            veilBlock.SetFloat(powerId, power);
            veilBlock.SetFloat(flareId, flare);
            veilBlock.SetVector(dragId, smoothDrag);
            for (int i = 0; i < veils.Length; i++)
            {
                if (veils[i] == null) continue;
                bool shown = power > 0.01f;
                if (veils[i].enabled != shown) veils[i].enabled = shown;
                if (shown) veils[i].SetPropertyBlock(veilBlock);
            }
            if (horns != null)
            {
                hornBlock.SetFloat(powerId, power);
                hornBlock.SetFloat(flareId, flare);
                hornBlock.SetVector(pulseId, new Vector4(pulse, 0.16f, 0f, 0f));
                horns.SetPropertyBlock(hornBlock);
            }
            if (marks != null)
            {
                marks.GetPropertyBlock(markBlock);
                float level = glow * (0.35f + 0.65f * power) + flare * 0.9f;
                markBlock.SetColor(emissionId, new Color(level, level, level, 1f));
                marks.SetPropertyBlock(markBlock);
            }
            Halo();
            Motes();
        }

        void Stream(float dt)
        {
            if (crest == null || dt <= 0f) return;
            Vector3 now = crest.position;
            Vector3 speed = known ? (now - lastCrest) / dt : Vector3.zero;
            if (speed.sqrMagnitude > 4900f) speed = Vector3.zero;
            lastCrest = now;
            known = true;
            drag = Vector3.Lerp(drag, Vector3.ClampMagnitude(speed * -0.11f, 3.4f), 1f - Mathf.Exp(-5f * dt));
            smoothDrag = Vector3.Lerp(smoothDrag, drag + Vector3.up * (drag.magnitude * 0.12f), 1f - Mathf.Exp(-7f * dt));
        }

        void Halo()
        {
            if (halo == null) return;
            float night = Game.dayNight != null ? Mathf.Max(Game.dayNight.nightBlend, BorealSky.gloom) : 0f;
            float strength = haloPower * power * Mathf.Lerp(0.12f, 1f, night) * (1f + Mathf.Min(1f, flare) * 0.45f);
            bool lit = strength > 0.03f;
            if (halo.enabled != lit) halo.enabled = lit;
            if (!lit) return;
            halo.intensity = strength * haloGain;
            halo.color = Color.Lerp(haloLow, haloHigh, 0.5f + 0.5f * Mathf.Sin(Time.time * 0.8f));
        }

        void Motes()
        {
            if (motes == null) return;
            float rate = power * (1f + flare * 2.5f);
            if (Mathf.Abs(rate - shownMotes) < 0.05f) return;
            shownMotes = rate;
            ParticleSystem.EmissionModule emission = motes.emission;
            emission.rateOverTimeMultiplier = 16f * rate;
        }

        public void ShowSpirit(float alpha, float melt, float ground, Vector3 trail)
        {
            if (spirit == null || !BossFx.canRender) return;
            bool shown = alpha > 0.005f && melt < 1.05f;
            if (spirit.enabled != shown) spirit.enabled = shown;
            if (!shown) return;
            if (spiritBlock == null) spiritBlock = new MaterialPropertyBlock();
            spiritBlock.SetFloat(alphaId, alpha);
            spiritBlock.SetFloat(meltId, melt);
            spiritBlock.SetVector(spanId, new Vector4(ground, tallness, 0f, 0f));
            spiritBlock.SetVector(tailId, trail);
            spirit.SetPropertyBlock(spiritBlock);
        }

        public void ShowBody(bool shown)
        {
            if (body != null && body.enabled != shown) body.enabled = shown;
            if (marks != null && marks.enabled != shown) marks.enabled = shown;
        }

        public void ShowHorns(bool shown)
        {
            if (horns != null && horns.enabled != shown) horns.enabled = shown;
        }
    }
}
