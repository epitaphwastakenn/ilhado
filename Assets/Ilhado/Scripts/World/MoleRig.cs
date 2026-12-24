using System;
using UnityEngine;

namespace Ilhado
{
    public enum MoleState : byte
    {
        Bore,
        Breach,
        Grind,
        Overload,
        Dead,
        Gone
    }

    [Serializable]
    public class MoleSegment
    {
        public Transform root;
        public float front;
        public float back;
    }

    [Serializable]
    public class MoleArm
    {
        public Transform shoulder;
        public Transform elbow;
        public Transform tip;
        public float side = 1f;
        public ParticleSystem[] plant = new ParticleSystem[0];
        [NonSerialized] public float reach;
        [NonSerialized] public float beat;
        [NonSerialized] public bool planted;
    }

    public class MoleRig : MonoBehaviour, IPoolable
    {
        static readonly int heatId = Shader.PropertyToID("_Heat");
        static readonly int coreId = Shader.PropertyToID("_Core");
        static readonly int crackId = Shader.PropertyToID("_Crack");
        static readonly int deadId = Shader.PropertyToID("_Dead");
        static readonly int lampId = Shader.PropertyToID("_Lamp");
        static readonly int beatId = Shader.PropertyToID("_Beat");
        static readonly int dustId = Shader.PropertyToID("_DustColor");
        static readonly int powerId = Shader.PropertyToID("_Power");

        public const float radius = 1.9f;
        public const float length = 10.6f;
        const float stride = 4.6f;
        const float stance = 0.56f;

        public MoleSegment[] segments = new MoleSegment[0];
        public Transform[] hulls = new Transform[0];
        public Transform wheel;
        public Transform cone;
        public Transform core;
        public Transform turbine;
        public Transform[] petals = new Transform[0];
        public Transform[] shoes = new Transform[0];
        public MoleArm[] arms = new MoleArm[0];
        public MeshFilter[] belts = new MeshFilter[0];
        public Mesh[] beltFrames = new Mesh[0];
        public float beltPitch = 0.12f;
        public Renderer[] skin = new Renderer[0];
        public Renderer[] beams = new Renderer[0];
        public ParticleSystem[] boreDust = new ParticleSystem[0];
        public ParticleSystem[] exhausts = new ParticleSystem[0];
        public ParticleSystem[] sparks = new ParticleSystem[0];
        public ParticleSystem[] overloadFx = new ParticleSystem[0];
        public ParticleSystem[] damageFx = new ParticleSystem[0];
        public ParticleSystem[] deadFx = new ParticleSystem[0];
        public ParticleSystem[] hurtFx = new ParticleSystem[0];
        public ParticleSystem[] dusty = new ParticleSystem[0];
        public Light[] beacons = new Light[0];
        public float beaconPeak = 64f;
        public Light headLight;
        public Light heatLight;
        public float headLightPeak = 60f;
        public float heatLightPeak = 15f;
        public float smokeLight = 13f;
        public float petalOpen = 26f;
        public float coreRest = 0.8f;
        public float coreSlide = 0.36f;
        public Color hotLight = new Color(1f, 0.36f, 0.1f, 1f);
        public Color whiteLight = new Color(1f, 0.47f, 0.19f, 1f);

        MoleThin thin;
        Material look;
        MaterialPropertyBlock block;
        Vector3[] hullRest;
        Vector3[] shoeRest;
        Vector3[] petalRest;
        Quaternion[] petalTurn;
        Quaternion coneRest = Quaternion.identity;
        float wheelSpin;
        float coneSpin;
        float turbineSpin;
        float travel;
        float clock;
        float spin;
        float embers;
        float burnt;
        float opened;
        float deploy;
        float nextHurt;
        float nextGroan;
        int hisses;
        bool started;

        void Awake()
        {
            thin = new MoleThin(this);
            hullRest = Array.ConvertAll(hulls, item => item.localPosition);
            shoeRest = Array.ConvertAll(shoes, item => item.localPosition);
            petalRest = Array.ConvertAll(petals, item => item.localPosition);
            petalTurn = Array.ConvertAll(petals, item => item.localRotation);
            if (skin.Length == 0 || skin[0] == null) return;
            look = new Material(skin[0].sharedMaterial);
            for (int i = 0; i < skin.Length; i++) skin[i].sharedMaterial = look;
        }

        void OnDestroy()
        {
            if (look != null) Destroy(look);
        }

        public void OnSpawned()
        {
            started = false;
            thin.Apply();
            MoleTone.Learn(transform.position);
            MoleTone.Stain(dusty);
            if (look != null) look.SetColor(dustId, MoleTone.dust);
        }

        public void OnDespawned() => Silence();

        public void Begin(int seed, float age)
        {
            started = true;
            wheelSpin = seed % 97 * 3.7f;
            coneSpin = seed % 61 * 5.9f;
            travel = seed % 10 * 0.46f;
            clock = age;
            spin = 1f;
            embers = 0.85f;
            burnt = 0f;
            opened = 0f;
            deploy = 0f;
            nextHurt = 0f;
            nextGroan = clock + 1.4f;
            hisses = 0;
            for (int i = 0; i < arms.Length; i++)
            {
                arms[i].reach = 0f;
                arms[i].planted = false;
            }
        }

        static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        public void Pose(MoleState state, float stateAge, float heat, float speed, float health, float deltaTime)
        {
            if (!started) Begin(1, 0f);
            clock += deltaTime;
            travel += speed * deltaTime / Mathf.Max(0.1f, transform.lossyScale.x);
            bool dead = state == MoleState.Dead;
            float charge = state == MoleState.Overload ? Smooth(0f, 3.4f, stateAge) : 0f;
            float stutter = state == MoleState.Overload && Mathf.PerlinNoise(clock * 8f, 2.7f) > 0.6f ? 0.12f : 1f;
            float pace = dead ? Mathf.Exp(-stateAge * 1.7f) : state == MoleState.Overload ? (1f + charge * 1.6f) * stutter : state == MoleState.Breach ? 1.25f : 1f;
            spin = Mathf.Lerp(spin, pace, 1f - Mathf.Exp(-deltaTime * 14f));
            Turn(deltaTime);
            float glow = dead ? 0.72f * Mathf.Exp(-stateAge * 0.24f) : state == MoleState.Overload ? Mathf.Lerp(0.62f, 1.05f, charge) : state == MoleState.Grind ? Mathf.Lerp(1f, 0.58f, Smooth(0f, 5f, stateAge)) : 1f;
            embers = Mathf.Lerp(embers, Mathf.Max(glow, dead ? 0f : heat), 1f - Mathf.Exp(-deltaTime * 6f));
            float beat = 0.5f + 0.5f * Mathf.Sin(clock * (6f + charge * 26f));
            Bloom(charge, beat, dead ? stateAge : -1f);
            Haul(state, stateAge, charge, deltaTime);
            Crawl(state);
            Shiver(state, stateAge, charge);
            burnt = dead ? Mathf.Clamp01(stateAge / 3.2f) * 0.6f : 0f;
            Paint(state, stateAge, charge, beat, health, dead);
            Shine(state, stateAge, charge, beat, dead);
            Run(boreDust, state == MoleState.Bore || state == MoleState.Breach);
            Run(exhausts, state == MoleState.Breach || state == MoleState.Grind || state == MoleState.Overload);
            Run(sparks, state == MoleState.Breach || state == MoleState.Grind && speed > 0.1f);
            Run(overloadFx, state == MoleState.Overload);
            Run(damageFx, health < 0.5f && !dead);
            Run(deadFx, dead);
            Complain(state, stateAge, health);
        }

        void Complain(MoleState state, float stateAge, float health)
        {
            if (hulls.Length < 3) return;
            if (state >= MoleState.Breach && clock >= nextGroan)
            {
                bool strained = state >= MoleState.Overload || health < 0.5f;
                nextGroan = clock + UnityEngine.Random.Range(1.5f, 3.2f) * (strained ? 0.6f : 1f);
                if (state != MoleState.Dead || stateAge < 7f) Sfx.PlayAt(SfxId.MoleStress, hulls[1].position, strained ? 0.9f : 0.6f, UnityEngine.Random.Range(0.9f, 1.1f));
            }
            bool venting = state == MoleState.Overload || state == MoleState.Dead;
            if (!venting || hisses >= 5 || stateAge < 0.3f + hisses * 0.55f) return;
            Sfx.PlayAt(SfxId.MoleSteam, hulls[1 + hisses % 2].position, 0.85f, 1f);
            hisses++;
        }

        void Turn(float deltaTime)
        {
            wheelSpin = Mathf.Repeat(wheelSpin + 150f * spin * deltaTime, 360f);
            coneSpin = Mathf.Repeat(coneSpin - 290f * spin * deltaTime, 360f);
            turbineSpin = Mathf.Repeat(turbineSpin + 620f * spin * deltaTime, 360f);
            if (wheel != null) wheel.localRotation = Quaternion.Euler(0f, 0f, wheelSpin);
            if (cone != null) cone.localRotation = coneRest * Quaternion.Euler(0f, 0f, coneSpin);
            if (turbine != null) turbine.localRotation = Quaternion.Euler(0f, 0f, turbineSpin);
        }

        void Bloom(float charge, float beat, float dying)
        {
            float wanted = dying >= 0f ? 0.4f : Smooth(0.12f, 0.75f, charge) + beat * 0.07f * charge;
            opened = Mathf.Lerp(opened, wanted, 1f - Mathf.Exp(-Time.deltaTime * (dying >= 0f ? 1.5f : 9f)));
            for (int i = 0; i < petals.Length; i++)
            {
                float uneven = dying >= 0f ? 0.6f + 0.9f * Mathf.PerlinNoise(i * 3.1f, 0.4f) : 1f;
                petals[i].localPosition = petalRest[i] + Vector3.forward * (0.17f * opened);
                petals[i].localRotation = petalTurn[i] * Quaternion.Euler(-petalOpen * opened * uneven, 0f, 0f);
            }
            if (core == null) return;
            core.localPosition = new Vector3(0f, 0f, coreRest + coreSlide * opened);
            float swell = 1f + 0.16f * charge * beat + 0.12f * charge;
            core.localScale = Vector3.one * swell;
            core.localRotation = Quaternion.Euler(clock * 23f, clock * 41f, 0f);
        }

        void Haul(MoleState state, float stateAge, float charge, float deltaTime)
        {
            float wanted = state == MoleState.Grind ? 1f : state == MoleState.Overload || state == MoleState.Dead ? 1f : 0f;
            deploy = Mathf.MoveTowards(deploy, wanted, deltaTime * 1.7f);
            for (int i = 0; i < arms.Length; i++)
            {
                MoleArm arm = arms[i];
                float out01 = Smooth(i * 0.28f, 0.72f + i * 0.28f, deploy);
                float beat = Mathf.Repeat(travel / stride + i * 0.5f, 1f);
                float yaw;
                float pitch;
                float elbow;
                if (beat < stance)
                {
                    float t = beat / stance;
                    yaw = Mathf.Lerp(38f, 126f, t);
                    pitch = 45f + 3f * Mathf.Sin(t * Mathf.PI);
                    elbow = Mathf.Lerp(-6f, 12f, t);
                }
                else
                {
                    float t = (beat - stance) / (1f - stance);
                    float ease = t * t * (3f - 2f * t);
                    yaw = Mathf.Lerp(126f, 38f, ease);
                    pitch = 45f - 58f * Mathf.Sin(Mathf.Pow(t, 0.8f) * Mathf.PI);
                    elbow = Mathf.Lerp(12f, -6f, t) + 92f * Mathf.Sin(t * Mathf.PI);
                }
                if (state == MoleState.Overload)
                {
                    float brace = Smooth(0f, 0.5f, stateAge);
                    float tremble = (Mathf.PerlinNoise(clock * 19f, i * 5f) - 0.5f) * charge * 9f;
                    yaw = Mathf.Lerp(yaw, 66f + tremble, brace);
                    pitch = Mathf.Lerp(pitch, 44f + tremble * 0.4f, brace);
                    elbow = Mathf.Lerp(elbow, 8f, brace);
                }
                if (state == MoleState.Dead)
                {
                    float fall = Smooth(0f, 1.1f, stateAge);
                    yaw = Mathf.Lerp(yaw, 78f + i * 24f, fall);
                    pitch = Mathf.Lerp(pitch, 48f, fall * fall);
                    elbow = Mathf.Lerp(elbow, 26f, fall);
                }
                yaw = Mathf.Lerp(180f, yaw, out01);
                pitch = Mathf.Lerp(0f, pitch, out01 * out01);
                elbow = Mathf.Lerp(0f, elbow, out01);
                arm.shoulder.localRotation = Quaternion.Euler(0f, arm.side * yaw, 0f) * Quaternion.Euler(pitch, 0f, 0f);
                arm.elbow.localRotation = Quaternion.Euler(0f, elbow, 0f);
                bool planted = out01 > 0.95f && beat < stance;
                if (planted && !arm.planted && state == MoleState.Grind) Plant(arm);
                arm.planted = planted;
            }
        }

        void Plant(MoleArm arm)
        {
            Vector3 spot = arm.tip.position;
            if (Physics.Raycast(spot + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 3f, Layers.worldMask, QueryTriggerInteraction.Ignore)) spot = hit.point;
            for (int i = 0; i < arm.plant.Length; i++)
            {
                arm.plant[i].transform.position = spot + Vector3.up * 0.1f;
                arm.plant[i].Play(true);
            }
            Sfx.PlayAt(SfxId.MoleClaw, spot, 1f, 1f);
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null) return;
            float near = 1f - Mathf.Clamp01(Vector3.Distance(local.transform.position, spot) / 16f);
            if (near > 0f) local.cameraRig.AddShake(0.3f * near * near);
        }

        void Crawl(MoleState state)
        {
            if (beltFrames.Length > 0)
            {
                int frame = (int)(Mathf.Repeat(travel / beltPitch, 1f) * beltFrames.Length) % beltFrames.Length;
                for (int i = 0; i < belts.Length; i++) belts[i].sharedMesh = beltFrames[frame];
            }
            for (int i = 0; i < shoes.Length; i++)
            {
                float push = state == MoleState.Bore || state == MoleState.Breach ? 0.5f + 0.5f * Mathf.Sin(clock * 7f + i * Mathf.PI) : 0f;
                shoes[i].localPosition = shoeRest[i] + shoes[i].localRotation * Vector3.up * (0.12f * push);
            }
        }

        void Shiver(MoleState state, float stateAge, float charge)
        {
            float amount = state == MoleState.Dead ? 0.03f * Mathf.Exp(-stateAge * 1.2f) : 0.008f + 0.035f * charge * charge;
            for (int i = 0; i < hulls.Length; i++)
            {
                float time = clock * 31f + i * 11f;
                hulls[i].localPosition = hullRest[i] + new Vector3(Mathf.PerlinNoise(time, 0.3f) - 0.5f, Mathf.PerlinNoise(time, 5.3f) - 0.5f, 0f) * amount;
            }
        }

        void Paint(MoleState state, float stateAge, float charge, float beat, float health, bool dead)
        {
            if (look == null) return;
            float cracks = state == MoleState.Overload ? Smooth(0.05f, 1f, charge) : dead ? 0.55f * Mathf.Exp(-stateAge * 0.8f) : health < 0.5f ? (0.5f - health) * 0.5f : 0f;
            look.SetFloat(heatId, embers * (1f + 0.12f * beat * charge));
            look.SetFloat(coreId, dead ? 0.8f : 0.86f + 0.16f * charge);
            look.SetFloat(crackId, cracks);
            look.SetFloat(deadId, burnt);
            look.SetFloat(beatId, clock * (7f + charge * 24f));
            look.SetFloat(lampId, dead ? Mathf.PerlinNoise(clock * 22f, 1f) > 0.5f + stateAge * 0.3f ? 1f : 0f : 1f);
        }

        void Shine(MoleState state, float stateAge, float charge, float beat, bool dead)
        {
            float lamp = dead ? Mathf.PerlinNoise(clock * 22f, 1f) > 0.5f + stateAge * 0.3f ? 0.6f : 0f : 1f;
            if (headLight != null)
            {
                headLight.enabled = lamp > 0.01f && state >= MoleState.Breach;
                headLight.intensity = headLightPeak * lamp;
            }
            if (beams.Length > 0)
            {
                block ??= new MaterialPropertyBlock();
                block.SetFloat(powerId, lamp);
                for (int i = 0; i < beams.Length; i++)
                {
                    beams[i].enabled = lamp > 0.01f && state >= MoleState.Breach;
                    beams[i].SetPropertyBlock(block);
                }
            }
            for (int i = 0; i < beacons.Length; i++)
            {
                beacons[i].enabled = lamp > 0.01f && state >= MoleState.Breach;
                beacons[i].intensity = beaconPeak * lamp;
                beacons[i].transform.localRotation = Quaternion.Euler(8f, clock * (state == MoleState.Overload ? 620f : 340f) + i * 180f, 0f);
            }
            if (heatLight == null) return;
            float strength = embers * embers * (0.86f + 0.22f * Mathf.PerlinNoise(clock * 11f, 7.7f)) * (1f + charge * (0.35f + 0.35f * beat));
            Color tone = Color.Lerp(hotLight, whiteLight, charge);
            heatLight.enabled = strength > 0.01f;
            heatLight.color = tone;
            heatLight.intensity = heatLightPeak * strength;
            FxLights.Submit(heatLight.transform.position, 14f, tone, smokeLight * strength);
        }

        public void Hurt(Vector3 point, Vector3 normal, float amount)
        {
            if (hurtFx.Length == 0 || Time.time < nextHurt) return;
            nextHurt = Time.time + 0.04f;
            for (int i = 0; i < hurtFx.Length; i++)
            {
                hurtFx[i].transform.SetPositionAndRotation(point, Quaternion.LookRotation(normal.sqrMagnitude > 0.001f ? normal : Vector3.up));
                hurtFx[i].Play(true);
            }
        }

        static void Run(ParticleSystem[] systems, bool on)
        {
            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem system = systems[i];
                if (system == null || system.isEmitting == on) continue;
                if (on) system.Play(true);
                else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        void Silence()
        {
            thin.Silence();
        }
    }
}
