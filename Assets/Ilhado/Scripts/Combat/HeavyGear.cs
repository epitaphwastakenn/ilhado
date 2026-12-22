using UnityEngine;

namespace Ilhado
{
    public class HeavyGear : MonoBehaviour
    {
        public Transform[] spinners = new Transform[0];
        public Vector3 spinAxis = Vector3.forward;
        public float spinSpeed = 1500f;
        public float spinRest;
        public float spinDrag = 3f;
        public Transform bob;
        public float bobHeight;
        public Renderer[] glows = new Renderer[0];
        public string glowProperty = "_EmissionColor";
        public bool glowNumber;
        public Color glowColor = Color.white;
        public Vector2 glowRange = new Vector2(0.7f, 2.4f);
        public float glowThrob = 0.2f;
        public float throbSpeed = 2.4f;
        public float glowWarming = 9f;
        public float glowCooling = 1.5f;
        public bool glowLiveOnly;
        public ParticleSystem[] resting = new ParticleSystem[0];
        public ParticleSystem[] working = new ParticleSystem[0];
        public ParticleSystem[] burning = new ParticleSystem[0];
        public Light lamp;
        public Vector2 lampRange = new Vector2(0.6f, 3f);
        public SoundLoop hum;
        public Vector2 humVolume = new Vector2(0f, 1f);
        public Vector2 humPitch = new Vector2(0.7f, 1f);
        public SoundLoop voice;

        MaterialPropertyBlock block;
        int glowId;
        float turn;
        float heat;
        bool started;
        bool wasWorking;
        bool wasBurning;
        bool wasSpent;
        float life = 1f;
        Vector3 bobBase;

        public float glow { get; private set; }
        public bool spent { get; set; }

        void Awake()
        {
            glowId = Shader.PropertyToID(glowProperty);
            block = new MaterialPropertyBlock();
            if (bob != null) bobBase = bob.localPosition;
        }

        void OnEnable()
        {
            started = false;
            wasWorking = false;
            wasBurning = false;
        }

        public void Set(float power, bool live, float dt)
        {
            if (!started)
            {
                started = true;
                wasSpent = spent;
                life = spent ? 0f : 1f;
                Toggle(resting, !spent);
                Toggle(working, false);
                Toggle(burning, false);
            }
            if (spent != wasSpent) Toggle(resting, !(wasSpent = spent));
            life = Mathf.MoveTowards(life, spent ? 0f : 1f, dt / 1.4f);
            bool working01 = power > 0.02f;
            if (working01 != wasWorking) Toggle(working, wasWorking = working01);
            if (live != wasBurning) Toggle(burning, wasBurning = live);
            Turn(power, live, dt);
            Shine(power, live, dt);
            float loudness = Mathf.Lerp(humVolume.x, humVolume.y, power) * life;
            if (hum != null) hum.Set(loudness > 0.01f, loudness, Mathf.Lerp(humPitch.x, humPitch.y, power) * (live ? 1f + 0.02f * Mathf.Sin(Time.time * 31f) : 1f) * Mathf.Lerp(0.5f, 1f, life));
            if (voice != null) voice.Set(live, 1f, 1f);
        }

        void Turn(float power, bool live, float dt)
        {
            float wanted = spinSpeed * Mathf.Lerp(spinRest, 1f, power * power);
            turn = wanted > turn ? wanted : Mathf.Lerp(turn, wanted, 1f - Mathf.Exp(-spinDrag * dt));
            for (int i = 0; i < spinners.Length; i++) spinners[i].localRotation *= Quaternion.AngleAxis(turn * life * dt * (i % 2 == 0 ? 1f : -0.72f), spinAxis);
            if (bob != null) bob.localPosition = bobBase + Vector3.forward * (Mathf.Sin(Time.time * 1.7f) * bobHeight * life * (1f - 0.6f * power)) + (live ? Random.insideUnitSphere * (bobHeight * 0.35f) : Vector3.zero);
        }

        void Shine(float power, bool live, float dt)
        {
            float target = live ? 1f : glowLiveOnly ? 0f : power * 0.75f;
            heat = Mathf.MoveTowards(heat, target, dt * (target > heat ? glowWarming : glowCooling));
            float beat = Mathf.Sin(Time.time * throbSpeed * Mathf.Lerp(1f, 5f, heat));
            float breath = 1f + glowThrob * (0.6f * beat + 0.4f * beat * beat * beat) + (live ? Random.Range(-0.12f, 0.12f) : 0f);
            glow = Mathf.Lerp(glowRange.x, glowRange.y, heat) * breath * Mathf.Lerp(0.05f, 1f, life);
            if (glowNumber) block.SetFloat(glowId, glow);
            else block.SetColor(glowId, glowColor * glow);
            for (int i = 0; i < glows.Length; i++) glows[i].SetPropertyBlock(block);
            if (lamp != null) lamp.intensity = Mathf.Lerp(lampRange.x, lampRange.y, heat) * breath * life;
        }

        static void Toggle(ParticleSystem[] systems, bool on)
        {
            for (int i = 0; i < systems.Length; i++)
            {
                if (on) systems[i].Play(false);
                else systems[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
