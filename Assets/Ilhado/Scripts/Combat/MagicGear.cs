using UnityEngine;

namespace Ilhado
{
    public abstract class MagicGear : MonoBehaviour
    {
        public Light lamp;
        public Vector2 lampRange = new Vector2(0.5f, 2.6f);
        public ParticleSystem[] resting = new ParticleSystem[0];
        public ParticleSystem[] gathering = new ParticleSystem[0];
        public ParticleSystem[] casting = new ParticleSystem[0];
        public Renderer[] glows = new Renderer[0];
        public Vector2 glowRange = new Vector2(0.55f, 1.8f);
        public Renderer[] lit = new Renderer[0];
        public SoundLoop hum;
        public Vector2 humVolume = new Vector2(0.08f, 0.5f);
        public Vector2 humPitch = new Vector2(0.7f, 1.4f);

        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        MaterialPropertyBlock block;
        MaterialPropertyBlock shade;
        bool started;
        bool restingOn;
        bool gatheringOn;
        float castSeen = 100f;
        float shine;

        public float flare { get; private set; }
        public float glow { get; private set; }

        protected virtual void OnEnable()
        {
            started = false;
            castSeen = 100f;
            flare = 0f;
        }

        public void Show(in MagicState state, float dt)
        {
            if (!started)
            {
                started = true;
                restingOn = false;
                gatheringOn = false;
                Toggle(gathering, false);
                Begin(state);
            }
            bool rests = !state.dry;
            bool gathers = state.power > 0.04f;
            if (rests != restingOn) Toggle(resting, restingOn = rests);
            if (gathers != gatheringOn) Toggle(gathering, gatheringOn = gathers);
            if (state.castAge < castSeen && state.castAge < 0.3f)
            {
                flare = 1f;
                for (int i = 0; i < casting.Length; i++) casting[i].Play(false);
                Struck(state);
            }
            castSeen = state.castAge;
            flare = Mathf.MoveTowards(flare, 0f, dt * (1.2f + flare * 5f));
            float wanted = Mathf.Lerp(0.3f, 0.62f, state.energy) + 0.6f * state.power;
            shine = Mathf.Lerp(shine, state.dry ? 0.1f : wanted, 1f - Mathf.Exp(-7f * dt));
            float beat = 1f + 0.09f * Mathf.Sin(Time.time * Mathf.Lerp(2.3f, 15f, state.power));
            glow = Mathf.Lerp(glowRange.x, glowRange.y, shine * beat) + flare * glowRange.y;
            if (glows.Length > 0)
            {
                if (block == null) block = new MaterialPropertyBlock();
                block.SetFloat(powerId, glow);
                for (int i = 0; i < glows.Length; i++) glows[i].SetPropertyBlock(block);
            }
            if (lit.Length > 0)
            {
                if (shade == null) shade = new MaterialPropertyBlock();
                shade.SetColor(emissionId, Color.white * glow);
                for (int i = 0; i < lit.Length; i++) lit[i].SetPropertyBlock(shade);
            }
            if (lamp != null) lamp.intensity = (Mathf.Lerp(lampRange.x, lampRange.y, shine) + flare * lampRange.y) * beat;
            if (hum != null) hum.Set(shine > 0.12f, Mathf.Lerp(humVolume.x, humVolume.y, state.power), Mathf.Lerp(humPitch.x, humPitch.y, state.power));
            Pose(state, dt);
        }

        protected virtual void Begin(in MagicState state) { }

        protected virtual void Struck(in MagicState state) { }

        protected abstract void Pose(in MagicState state, float dt);

        static void Toggle(ParticleSystem[] systems, bool on)
        {
            for (int i = 0; i < systems.Length; i++)
            {
                if (on) systems[i].Play(false);
                else systems[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        protected static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        protected static float Back(float t)
        {
            t = Mathf.Clamp01(t) - 1f;
            return 1f + t * t * (2.8f * t + 1.8f);
        }
    }
}
