using UnityEngine;

namespace Ilhado
{
    public partial class FortalezaViva
    {
        struct Stance
        {
            public float lift;
            public float pitch;
            public float roll;
            public float surge;
            public float sway;
            public float jaw;
            public float grate;
            public float lids;
            public float brow;
            public float quake;
            public float pace;
            public float jawPace;
        }

        struct Leg
        {
            public Vector3 planted;
            public Vector3 from;
            public Vector3 goal;
            public float swing;
            public float span;
            public bool moving;
            public float restless;
        }

        const float standing = 6.2f;
        const float shoulder = 5.7f;
        const float shin = 8.75f;
        const float hipHeight = 4.9f;
        const float folded = 4.2f;
        const float stance = 4.9f;
        const float stepAt = 2.5f;
        const float hingeHeight = 1.1f;
        const float bridgeLength = 7.6f;
        const float linkLength = 1.2f;
        const float buried = 19f;
        const float risenAt = 0.42f;
        const float heartLeaves = 0.55f;
        const float heartBursts = 0.86f;

        static readonly Vector3[] hips = { new Vector3(-4.9f, hipHeight, 3.7f), new Vector3(4.9f, hipHeight, 3.7f), new Vector3(-4.9f, hipHeight, -5.4f), new Vector3(4.9f, hipHeight, -5.4f) };
        static readonly Vector3[] outs = { Heading(-52f), Heading(52f), Heading(-128f), Heading(128f) };
        static readonly Vector3 pivot = new Vector3(0f, 0f, -0.3f);
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        public Transform corpo;
        public Transform[] buttresses = new Transform[4];
        public Transform[] towers = new Transform[4];
        public Transform bridge;
        public Transform grate;
        public Transform bell;
        public Transform clapper;
        public Transform heart;
        public Transform hat;
        public Transform crater;
        public Transform[] doors = new Transform[2];
        public Transform[] shutters = new Transform[4];
        public Transform[] brows = new Transform[2];
        public Transform[] links = new Transform[0];
        public Vector3 bellOffset = new Vector3(0f, -1.3f, 0f);
        public Vector3 heartFront = new Vector3(0f, 3.1f, 2.3f);
        public Vector3 chainHole = new Vector3(2.25f, 7.3f, 6.3f);
        public Vector3 chainHook = new Vector3(1.95f, 0.32f, 6.45f);
        public Renderer[] mortar = new Renderer[0];
        public Renderer[] eyes = new Renderer[0];
        public Renderer[] windowsHigh = new Renderer[0];
        public Renderer[] windowsLow = new Renderer[0];
        public Renderer[] windowsLegs = new Renderer[0];
        public Renderer[] heartGlow = new Renderer[0];
        public Renderer[] craterGlow = new Renderer[0];
        public Renderer[] boltGlow = new Renderer[0];
        public Renderer[] helmGlow = new Renderer[0];
        public Light faceLight;
        public Light heartLight;

        readonly Leg[] stand = new Leg[4];
        readonly float[] shownGlow = { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
        readonly float[] shutterRest = { 118f, -118f, 118f, -118f };
        MaterialPropertyBlock glowBlock;
        Vector3 bridgeRest;
        Vector3 grateRest;
        Vector3 heartRest;
        Vector3 hatRest;
        Vector3 bellRest;
        bool bellFell;
        Transform debris;
        Color faceTint = Color.white;
        readonly Quaternion[] browRest = new Quaternion[2];
        readonly Vector3[] browSpot = new Vector3[2];
        bool prepared;
        bool legsKnown;
        Stance pose;
        float liftSpeed, pitchSpeed, rollSpeed, surgeSpeed, swaySpeed, jawSpeed;
        float jawAngle;
        float grateLift;
        float lidShut = 1f;
        float browDrop;
        float sink;
        float bellAngle;
        float bellSpeed;
        float clapperAngle;
        float clapperSpeed;
        float hitGlow;
        float openness;
        float lastStep;
        byte shownState = 254;
        float stateSeen;
        int tollsHeard;

        public Vector3 bellPoint => bell != null ? bell.TransformPoint(bellOffset) : transform.position + Vector3.up * 18f;
        Vector3 GatePoint() => corpo != null ? corpo.TransformPoint(new Vector3(0f, 3.2f, 6.2f)) : transform.position + forward * 6f + Vector3.up * 9f;
        Vector3 HatPoint() => corpo != null ? corpo.TransformPoint(new Vector3(3.75f, 9.6f, 4.75f)) : center;

        static Vector3 Heading(float yaw) => new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0f, Mathf.Cos(yaw * Mathf.Deg2Rad));

        void PrepareBody()
        {
            if (prepared || corpo == null) return;
            prepared = true;
            bridgeRest = bridge.localPosition;
            grateRest = grate.localPosition;
            heartRest = heart.localPosition;
            hatRest = hat.localPosition;
            bellRest = bell.localPosition;
            if (faceLight != null) faceTint = faceLight.color;
            for (int i = 0; i < brows.Length; i++)
            {
                browRest[i] = brows[i].localRotation;
                browSpot[i] = brows[i].localPosition;
            }
            crater.gameObject.SetActive(false);
            debris = corpo.Find("Destrocos");
            PrepareStones();
            PrepareAims();
            openness = inPhaseTwo ? 1f : 0f;
        }

        public void PoseDormant()
        {
            corpo.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            bridge.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            for (int i = 0; i < 4; i++) PoseLeg(i, transform.position + transform.rotation * (new Vector3(hips[i].x, 0f, hips[i].z) + outs[i] * folded));
            UpdateChains();
            crater.gameObject.SetActive(false);
            Transform loose = corpo.Find("Destrocos");
            if (loose != null) loose.gameObject.SetActive(false);
        }

        protected override void AnimateIntro(float progress)
        {
            if (rig == null) return;
            rig.localPosition = Vector3.zero;
            rig.localRotation = Quaternion.identity;
            rig.localScale = Vector3.one;
        }

        protected override void AnimateDeath(float progress)
        {
            if (rig == null) return;
            rig.localPosition = Vector3.zero;
            rig.localRotation = Quaternion.identity;
            rig.localScale = Vector3.one;
        }

        protected override void ClientAnimate(float dt)
        {
            if (corpo == null || dt <= 0f) return;
            PrepareBody();
            byte state = animState.Value;
            if (isIntro && state != animDead) state = stateRise;
            if (state != shownState)
            {
                if (shownState != 254) OnStateShown(shownState, state);
                shownState = state;
                stateSeen = 0f;
            }
            stateSeen += dt;
            float t = isIntro ? 0f : animStateTime;
            Stance goal = Compose(state, t);
            Settle(goal, dt);
            PlaceBody(goal, dt);
            UpdateLegs(state, dt);
            UpdateFace(state, dt);
            UpdateBell(state, dt);
            UpdateHeart(dt);
            UpdateStones(dt);
            UpdateAims(state, dt);
            UpdateSentinels(dt);
            UpdateHat(dt);
            UpdateChains();
            UpdateGlow(state, dt);
            UpdateTolls();
            Crumbs(state);
            DeathBeats(state);
            headCenter = transform.InverseTransformPoint(openness > 0.5f ? heart.TransformPoint(new Vector3(0f, 0.4f, 0f)) : bellPoint);
            headRadius = openness > 0.5f ? 1.45f : 1.5f;
            if (IsServer && isAlive && !isIntro) ServerWatch(dt);
            RideLocal(state, dt);
        }

        Stance Compose(byte state, float t)
        {
            float breath = Mathf.Sin(clock * 1.25f);
            var s = new Stance { lift = standing + 0.13f * breath, pitch = 1.2f + 0.7f * Mathf.Sin(clock * 0.8f), roll = 0.7f * Mathf.Sin(clock * 0.57f), jaw = 124f + 4f * Mathf.Sin(clock * 1.25f + 0.6f), grate = 1.9f, brow = 0.35f, pace = 0.85f, jawPace = 1.2f };
            switch (state)
            {
                case animMove:
                    s.lift = standing - 0.15f;
                    s.pitch = 2.6f;
                    s.jaw = 116f;
                    break;
                case stateSleep:
                    s = Asleep();
                    s.pace = 0.5f;
                    break;
                case stateRise:
                    s = Waking(isIntro ? Mathf.InverseLerp(risenAt, 1f, introProgress) : Mathf.Clamp01(t / riseSeconds));
                    break;
                case stateAim:
                    s.lift = standing - 0.7f;
                    s.pitch = 0f;
                    s.jaw = 100f;
                    s.grate = 0.9f;
                    s.brow = 1f;
                    break;
                case stateRear:
                    float back = Smooth(t / 1.1f);
                    s.lift = Mathf.Lerp(standing, 7.9f, back);
                    s.pitch = Mathf.Lerp(0f, -8.5f, back);
                    s.surge = -1.1f * back;
                    s.jaw = Mathf.Lerp(110f, 4f, Smooth(t / 0.8f));
                    s.grate = Mathf.Lerp(1.9f, 0.2f, back);
                    s.brow = 1f;
                    s.quake = 0.05f * Smooth((t - 0.9f) / 0.5f);
                    s.pace = 1.15f;
                    s.jawPace = 1.4f;
                    break;
                case stateSlam:
                    s.lift = 1.5f + 0.04f * breath;
                    s.pitch = 7f;
                    s.surge = 0.9f;
                    s.jaw = 170f;
                    s.grate = 2.9f;
                    s.brow = 0.7f;
                    s.pace = t < 0.5f ? 4.6f : 1.2f;
                    s.jawPace = 5.5f;
                    break;
                case stateHaul:
                    s.lift = Mathf.Lerp(1.6f, standing, Smooth(t / 1.3f));
                    s.pitch = Mathf.Lerp(7f, 0f, Smooth(t / 0.9f));
                    s.jaw = Mathf.Lerp(118f, 12f, Smooth(t / 1.1f));
                    s.grate = Mathf.Lerp(2.9f, 0.4f, Smooth((t - 0.5f) / 0.6f));
                    s.pace = 1.3f;
                    s.jawPace = 1.6f;
                    break;
                case stateToll:
                    s.lift = 5.2f;
                    s.pitch = 0f;
                    s.roll = bellAngle * 0.05f;
                    s.jaw = 82f + Mathf.Abs(bellAngle) * 0.5f;
                    s.grate = 1.2f;
                    s.brow = 0.2f;
                    break;
                case stateHeave:
                    s.lift = 7f;
                    s.pitch = -4f;
                    s.roll = crumbleSide * -4.2f;
                    s.jaw = 70f;
                    s.brow = 1f;
                    s.quake = 0.05f * Smooth((t - 0.8f) / 0.6f);
                    s.pace = 1f;
                    break;
                case stateFall:
                    s.lift = 1.3f;
                    s.pitch = 5.5f;
                    s.roll = crumbleSide * 4.4f;
                    s.jaw = 128f;
                    s.pace = t < 0.5f ? 3.4f : 1.2f;
                    s.jawPace = 3f;
                    break;
                case stateKneel:
                case stateRecall:
                    s.lift = 1.25f + 0.08f * breath;
                    s.pitch = 5.2f;
                    s.roll = crumbleSide * 4.2f;
                    s.jaw = 132f;
                    s.grate = 2.4f;
                    s.brow = -0.7f;
                    s.lids = 0.12f;
                    s.quake = state == stateRecall ? 0.05f : 0f;
                    break;
                case stateGather:
                    s.lift = Mathf.Lerp(1.6f, standing, Smooth(t / 1.1f));
                    s.pitch = Mathf.Lerp(5f, 0f, Smooth(t));
                    s.roll = crumbleSide * Mathf.Lerp(4f, 0f, Smooth(t));
                    s.pace = 1.5f;
                    break;
                case stateInhale:
                    s.lift = 1.7f;
                    s.pitch = 6.5f;
                    s.surge = 0.5f;
                    s.jaw = 170f;
                    s.grate = 2.9f;
                    s.brow = 1f;
                    s.quake = 0.035f;
                    s.pace = 2.2f;
                    s.jawPace = 2.6f;
                    break;
                case stateBite:
                    s.lift = 3.4f;
                    s.pitch = 2f;
                    s.surge = 1.2f;
                    s.jaw = 6f;
                    s.grate = 0f;
                    s.brow = 1f;
                    s.pace = 3f;
                    s.jawPace = 6f;
                    break;
                case stateDigest:
                    s.lift = standing - 0.3f + 0.25f * Mathf.Sin(t * 6f);
                    s.pitch = -1.5f;
                    s.roll = 2.4f * Mathf.Sin(t * 3f);
                    s.jaw = 4f + 7f * Mathf.Max(0f, Mathf.Sin(t * 9f));
                    s.grate = 0f;
                    s.brow = 0f;
                    s.lids = 0.3f;
                    s.pace = 1.6f;
                    s.jawPace = 4f;
                    break;
                case stateSpit:
                    float push = Smooth((t - 0.2f) / 0.2f);
                    s.lift = Mathf.Lerp(4.6f, 5.6f, push);
                    s.pitch = Mathf.Lerp(-7f, 5f, push);
                    s.surge = Mathf.Lerp(-1.2f, 1.4f, push);
                    s.jaw = Mathf.Lerp(20f, 138f, push);
                    s.grate = 2.9f * push;
                    s.brow = 1f;
                    s.pace = 2.6f;
                    s.jawPace = 4f;
                    break;
                case stateStun:
                    float drop = Smooth(t / 0.5f);
                    s.lift = Mathf.Lerp(standing - 1f, 0.35f, drop * drop);
                    s.pitch = 2.6f * drop;
                    s.roll = 2f * drop + 0.5f * Mathf.Sin(clock * 1.4f);
                    s.jaw = 170f;
                    s.grate = 2.9f;
                    s.brow = -1f;
                    s.lids = 0.5f + 0.2f * Mathf.Sin(clock * 5f);
                    s.pace = t < 0.8f ? 3f : 1f;
                    s.jawPace = 2f;
                    break;
                case stateLift:
                    float up = Smooth(t / 1.4f);
                    s.lift = Mathf.Lerp(standing, 8.7f, up);
                    s.pitch = 0f;
                    s.jaw = 60f;
                    s.grate = 0f;
                    s.brow = 1f;
                    s.quake = 0.07f * Smooth((t - 1f) / 0.6f);
                    s.pace = 1.2f;
                    break;
                case stateSit:
                    s.lift = 0f;
                    s.pitch = 0f;
                    s.roll = 0f;
                    s.jaw = 170f;
                    s.grate = 2.9f;
                    s.pace = t < 0.5f ? 4.4f : 1f;
                    s.jawPace = 3f;
                    break;
                case stateFury:
                    float rage = Smooth((t - 2.4f) / 0.6f);
                    s.lift = Mathf.Lerp(4.4f, 7.6f, rage);
                    s.pitch = Mathf.Lerp(3f, -7f, rage);
                    s.roll = 2.2f * Mathf.Sin(t * 5.2f) * (1f - rage);
                    s.jaw = Mathf.Lerp(40f + 25f * Mathf.Sin(t * 11f), 140f, rage);
                    s.grate = Mathf.Lerp(0.8f + 0.5f * Mathf.Sin(t * 13f), 2.9f, rage);
                    s.brow = 1f;
                    s.quake = 0.12f * (1f - rage) + 0.04f;
                    s.pace = 1.6f;
                    s.jawPace = 3f;
                    break;
                case animDead:
                    s = Dying(deathProgress);
                    break;
            }
            float roar = state == animDead || state == stateSleep ? 0f : roarBlend;
            if (roar > 0.01f)
            {
                s.pitch = Mathf.Lerp(s.pitch, -6.5f, roar);
                s.lift += 0.7f * roar;
                s.jaw = Mathf.Lerp(s.jaw, 146f, roar);
                s.grate = Mathf.Lerp(s.grate, 2.9f, roar);
                s.brow = Mathf.Lerp(s.brow, 1f, roar);
                s.quake = Mathf.Max(s.quake, 0.07f * roar);
                s.jawPace = Mathf.Max(s.jawPace, 3f);
            }
            return s;
        }

        static Stance Asleep() => new Stance { lids = 1f, pace = 0.6f, jawPace = 1f };

        static Stance Waking(float k)
        {
            float up = Smooth((k - 0.34f) / 0.42f);
            Stance s = Asleep();
            s.lift = Mathf.Lerp(0f, standing + 0.7f, up);
            s.pitch = -3f * Mathf.Sin(up * Mathf.PI);
            s.roll = 2.2f * Mathf.Sin(up * Mathf.PI * 2f);
            s.lids = 1f - Smooth((k - 0.2f) / 0.06f);
            s.brow = up;
            s.quake = k < 0.76f ? 0.03f + 0.06f * Mathf.Sin(Mathf.Clamp01(k / 0.76f) * Mathf.PI) : 0f;
            s.jaw = Mathf.Lerp(0f, 60f, Smooth((k - 0.6f) / 0.15f));
            s.grate = 1.4f * Smooth((k - 0.6f) / 0.15f);
            s.pace = 1.5f;
            s.jawPace = 2f;
            return s;
        }

        static Stance Dying(float k)
        {
            float first = Smooth(k / 0.12f);
            float second = Smooth((k - 0.2f) / 0.1f);
            float last = Smooth((k - 0.36f) / 0.09f);
            var s = new Stance { jaw = 150f, grate = 2.9f, brow = -1f, pace = 2.2f, jawPace = 1.6f };
            s.lift = Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(standing, 4.4f, first), 2.6f, second), 0f, last);
            s.pitch = Mathf.Lerp(Mathf.Lerp(4f * first, -3f, second), 0f, last);
            s.roll = Mathf.Lerp(Mathf.Lerp(-3.5f * first, 5f, second), 1.2f, last);
            s.lids = Smooth((k - 0.42f) / 0.2f);
            s.quake = k < 0.5f ? 0.07f : 0f;
            return s;
        }

        void Settle(Stance goal, float dt)
        {
            if (pose.pace <= 0f) pose = goal;
            pose.pace = goal.pace;
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.011f), 1, 12);
            float h = dt / steps;
            for (int i = 0; i < steps; i++)
            {
                Spring(ref pose.lift, ref liftSpeed, goal.lift, goal.pace, 0.62f, h);
                Spring(ref pose.pitch, ref pitchSpeed, goal.pitch, goal.pace, 0.55f, h);
                Spring(ref pose.roll, ref rollSpeed, goal.roll, goal.pace, 0.5f, h);
                Spring(ref pose.surge, ref surgeSpeed, goal.surge, goal.pace, 0.7f, h);
                Spring(ref pose.sway, ref swaySpeed, goal.sway, goal.pace, 0.6f, h);
                Spring(ref jawAngle, ref jawSpeed, goal.jaw, goal.jawPace, 0.5f, h);
            }
            if (pose.lift < 0f)
            {
                pose.lift = 0f;
                liftSpeed = Mathf.Max(0f, liftSpeed);
            }
            grateLift = Mathf.MoveTowards(grateLift, goal.grate, dt * (goal.grate < grateLift ? 14f : 5f));
            lidShut = Mathf.MoveTowards(lidShut, Mathf.Clamp01(goal.lids), dt * (goal.lids < lidShut ? 7f : 2.4f));
            browDrop = Mathf.Lerp(browDrop, goal.brow, 1f - Mathf.Exp(-7f * dt));
        }

        static void Spring(ref float value, ref float speed, float goal, float pace, float damping, float h)
        {
            float w = pace * Mathf.PI * 2f;
            speed += (w * w * (goal - value) - 2f * damping * w * speed) * h;
            value += speed * h;
        }

        void PlaceBody(Stance goal, float dt)
        {
            float rising = isIntro ? 1f - Emerge(introProgress / risenAt) : 0f;
            sink = Mathf.Lerp(0f, buried, rising);
            float fade = animState.Value == animDead ? Mathf.Clamp01((deathProgress - 0.84f) / 0.16f) : 0f;
            sink += fade * fade * (3f - 2f * fade) * buried;
            float shiver = goal.quake + (rising > 0.001f && rising < 0.999f ? 0.06f : 0f) + fade * 0.05f;
            Vector3 tremor = new Vector3(Mathf.Sin(clock * 47f), Mathf.Sin(clock * 53f) * 0.6f, Mathf.Cos(clock * 41f)) * shiver;
            Quaternion lean = Quaternion.Euler(pose.pitch, 0f, pose.roll);
            float slope = GroundLean();
            corpo.localRotation = Quaternion.Euler(slope, 0f, 0f) * lean;
            corpo.localPosition = new Vector3(pose.sway, pose.lift - sink, pose.surge) + pivot - corpo.localRotation * pivot + tremor;
            Vector3 tip = transform.position + transform.forward * 12.5f;
            float hinge = corpo.TransformPoint(bridgeRest).y + sink - (pose.lift < 5f && isAlive ? Mathf.Max(SolePoint(tip).y, SolePoint(tip - transform.forward * 3f).y) : GroundHeight(tip));
            float widest = 90f - (pose.pitch + slope) + Mathf.Asin(Mathf.Clamp((hinge - 0.12f) / bridgeLength, -0.2f, 1f)) * Mathf.Rad2Deg;
            if (jawAngle > widest)
            {
                jawAngle = widest;
                jawSpeed = Mathf.Min(0f, jawSpeed) - Mathf.Max(0f, jawSpeed) * 0.12f;
            }
            if (jawAngle < 0f)
            {
                jawAngle = 0f;
                jawSpeed = Mathf.Max(0f, jawSpeed);
            }
            bridge.localRotation = Quaternion.Euler(jawAngle - 90f, 0f, 0f);
            grate.localPosition = grateRest + Vector3.up * grateLift;
            Levitate();
            if (rising > 0.02f && rising < 0.97f && BossFx.canRender && Time.time > lastStep + 0.16f)
            {
                lastStep = Time.time;
                Vector3 edge = transform.position + transform.rotation * new Vector3(Random.Range(-11f, 11f), 0f, Random.Range(-10f, 10f));
                SpawnFx(fxSoil, Ground(edge), Random.Range(0.8f, 1.5f));
                BossFx.Shake(transform.position, 60f, 0.16f);
            }
        }

        void Levitate()
        {
            if (debris == null) return;
            float afloat = Smooth((pose.lift - 0.8f) / 2.6f);
            if (debris.gameObject.activeSelf != afloat > 0.01f) debris.gameObject.SetActive(afloat > 0.01f);
            if (afloat > 0.01f) debris.localScale = Vector3.one * afloat;
        }

        float GroundLean()
        {
            Vector3 way = transform.forward;
            Vector3 here = transform.position;
            float front = Mathf.Clamp(GroundHeight(here + way * 7f) - here.y, -3f, 3f);
            float rear = Mathf.Clamp(GroundHeight(here - way * 7f) - here.y, -3f, 3f);
            slopeLean = Mathf.Lerp(slopeLean, Mathf.Clamp(Mathf.Atan2(rear - front, 14f) * Mathf.Rad2Deg * 0.5f, -6f, 6f), 1f - Mathf.Exp(-2f * Time.deltaTime));
            return slopeLean;
        }

        float slopeLean;

        void UpdateLegs(byte state, float dt)
        {
            Vector3 root = transform.position;
            Quaternion yaw = transform.rotation;
            float ground = GroundHeight(root);
            bool hanging = root.y > ground + 1.8f && state != animDead;
            bool snap = !legsKnown || isIntro && introProgress < risenAt + 0.02f;
            float reach = Mathf.Lerp(folded, stance, Mathf.Clamp01(pose.lift / 4f));
            Vector3 drift = velocity;
            drift.y = 0f;
            int swinging = 0;
            for (int i = 0; i < 4; i++) if (stand[i].moving) swinging++;
            float worst = 0f;
            int next = -1;
            for (int i = 0; i < 4; i++)
            {
                Vector3 rest = root + yaw * (new Vector3(hips[i].x, 0f, hips[i].z) + outs[i] * reach);
                ref Leg leg = ref stand[i];
                if (snap || (leg.planted - rest).sqrMagnitude > 400f)
                {
                    leg.planted = SolePoint(rest);
                    leg.moving = false;
                    leg.restless = 0f;
                }
                if (hanging)
                {
                    leg.moving = false;
                    leg.planted = Vector3.Lerp(leg.planted, rest + Vector3.up * 1.6f, 1f - Mathf.Exp(-9f * dt));
                    leg.restless = 9f;
                    continue;
                }
                if (leg.moving)
                {
                    leg.swing += dt / leg.span;
                    leg.goal = Vector3.Lerp(leg.goal, SoleAhead(rest, drift, leg.span * (1f - leg.swing) + 0.28f), 1f - Mathf.Exp(-10f * dt));
                    if (leg.swing >= 1f)
                    {
                        leg.moving = false;
                        leg.planted = SolePoint(leg.goal);
                        leg.restless = 0f;
                        swinging--;
                        Footfall(i, leg.planted, PlanarDistance(leg.from, leg.planted));
                    }
                    else
                    {
                        float k = Smooth(leg.swing);
                        float high = 1.3f + 0.3f * PlanarDistance(leg.from, leg.goal);
                        leg.planted = Vector3.Lerp(leg.from, leg.goal, k) + Vector3.up * (Mathf.Sin(Mathf.Clamp01(leg.swing * 1.06f) * Mathf.PI) * high);
                    }
                    continue;
                }
                if (i < 2 && stonesHold[i]) continue;
                float off = PlanarDistance(leg.planted, rest);
                leg.restless = off > 0.7f ? leg.restless + dt : 0f;
                float urge = off + (leg.restless > 0.5f ? 3f : 0f);
                if (urge <= worst || urge < stepAt) continue;
                worst = urge;
                next = i;
            }
            legsKnown = true;
            if (next >= 0 && !hanging && state != animDead && state != stateStun && MayLift(next, swinging) && Time.time > lastLift + 0.17f)
            {
                lastLift = Time.time;
                ref Leg leg = ref stand[next];
                leg.moving = true;
                leg.swing = 0f;
                leg.from = leg.planted;
                leg.span = Mathf.Clamp(0.66f - 0.03f * drift.magnitude, 0.42f, 0.66f);
                Vector3 rest = root + yaw * (new Vector3(hips[next].x, 0f, hips[next].z) + outs[next] * reach);
                leg.goal = SoleAhead(rest, drift, leg.span + 0.28f);
                Kick(next, 0.35f);
                if (BossFx.canRender) SpawnFx(fxSoil, leg.from + Vector3.up * 0.6f, 0.7f);
            }
            for (int i = 0; i < 4; i++) PoseLeg(i, stand[i].planted - Vector3.up * (isIntro || state == animDead ? sink : 0f));
        }

        float lastLift;

        bool MayLift(int index, int swinging)
        {
            if (swinging == 0) return true;
            if (swinging > 1) return false;
            for (int i = 0; i < 4; i++) if (stand[i].moving) return i + index == 3 && stand[i].swing > 0.12f;
            return true;
        }

        Vector3 SoleAhead(Vector3 rest, Vector3 drift, float seconds) => SolePoint(rest + Vector3.ClampMagnitude(drift * seconds, 3.6f));

        Vector3 SolePoint(Vector3 point)
        {
            point.y = transform.position.y;
            point.y = BossWorld.SurfaceHeight(point, 2.2f);
            return point;
        }

        void Kick(int index, float strength)
        {
            Vector3 side = hips[index];
            rollSpeed += Mathf.Sign(side.x) * -5f * strength;
            pitchSpeed += Mathf.Sign(side.z) * 4f * strength;
        }

        void Footfall(int index, Vector3 point, float distance)
        {
            float strength = Mathf.Clamp01(distance / 4f);
            liftSpeed -= 1.5f * strength;
            Kick(index, 1.1f * strength);
            jawSpeed += 34f * strength;
            if (IsServer && strength > 0.25f && !isIntro) ImpactWorld(point, 2.3f, 0.4f);
            if (!BossFx.canRender || strength < 0.12f) return;
            SpawnFx(fxStep, point, 1.1f + 0.7f * strength);
            BossFx.Sound(SfxId.FortressStep, point, 0.45f + 0.4f * strength, Random.Range(0.86f, 1.06f), 130f);
            BossFx.Shake(point, 42f, 0.1f + 0.2f * strength);
        }

        void PoseLeg(int index, Vector3 foot)
        {
            Vector3 hip = corpo.TransformPoint(hips[index]);
            Vector3 outward = transform.rotation * outs[index];
            Vector3 way = foot - hip;
            float distance = Mathf.Clamp(way.magnitude, shin - shoulder + 0.4f, shin + shoulder - 0.05f);
            way.Normalize();
            float along = (shoulder * shoulder - shin * shin + distance * distance) / (2f * distance);
            float bow = Mathf.Sqrt(Mathf.Max(0f, shoulder * shoulder - along * along));
            Vector3 pole = Vector3.ProjectOnPlane(outward + Vector3.up * 0.8f, way).normalized;
            Vector3 knee = hip + way * along + pole * bow;
            Quaternion beam = Quaternion.LookRotation(knee - hip, Vector3.up);
            Vector3 up = (knee - (hip + way * distance)).normalized;
            Quaternion tall = Quaternion.LookRotation(Vector3.ProjectOnPlane(outward, up), up);
            if (index < 2) BendLeg(index, hip, ref knee, ref beam, ref tall);
            buttresses[index].SetPositionAndRotation(hip, beam);
            towers[index].SetPositionAndRotation(knee, tall);
        }

        void UpdateFace(byte state, float dt)
        {
            Peek(state, dt);
            for (int i = 0; i < shutters.Length; i++)
            {
                if (shutters[i] == null) continue;
                float open = Mathf.Max(1f - lidShut, i < 2 ? 0f : peek * 0.24f);
                shutters[i].localRotation = Quaternion.Euler(0f, -shutterRest[i] * open * (1f + 0.03f * Mathf.Sin(clock * 9f + i)), 0f);
            }
            LookAround(state, dt);
            for (int i = 0; i < brows.Length; i++)
            {
                if (brows[i] == null) continue;
                float side = i == 0 ? -1f : 1f;
                brows[i].localPosition = browSpot[i] + Vector3.down * (0.16f * browDrop);
                brows[i].localRotation = browRest[i] * Quaternion.Euler(0f, 0f, side * 5f * browDrop);
            }
        }

        void Peek(byte state, float dt)
        {
            bool spying = false;
            PlayerAgent local = Game.localPlayer;
            if (state == stateSleep && animStateTime > 5f && local != null && local.isAlive && local.cameraRig != null)
            {
                Vector3 way = transform.position + Vector3.up * 6f - local.eyePosition;
                float distance = way.magnitude;
                float glance = Vector3.Angle(local.cameraRig.AimRay().direction, way);
                spying = distance > wakeRange && distance < 85f && glance > 24f && glance < 75f;
                if (glance <= 20f && peek > 0.3f && !caught)
                {
                    caught = true;
                    BossFx.Sound(SfxId.DoorClose, eyes.Length > 1 ? eyes[1].transform.position : center, 0.5f, 0.7f, 95f);
                }
            }
            if (peek <= 0f) caught = false;
            peek = Mathf.MoveTowards(peek, spying ? 1f : 0f, dt * (spying ? 0.55f : 9f));
        }

        float peek;
        bool caught;
        Vector3[] eyeSpot;
        Vector2 gazeAt;

        void LookAround(byte state, float dt)
        {
            if (eyeSpot == null)
            {
                eyeSpot = new Vector3[eyes.Length];
                for (int i = 0; i < eyes.Length; i++) eyeSpot[i] = eyes[i].transform.parent.localPosition;
            }
            PlayerAgent foe = state == stateSleep || peek > 0.05f ? Game.localPlayer : target;
            Vector2 wanted = new Vector2(0.1f * Mathf.Sin(clock * 0.6f), 0.05f * Mathf.Sin(clock * 0.43f));
            if (foe != null && state != stateStun && state != animDead)
            {
                Vector3 seen = corpo.InverseTransformPoint(foe.transform.position) - new Vector3(0f, 6.4f, 5f);
                wanted = new Vector2(Mathf.Clamp(seen.x / Mathf.Max(6f, Mathf.Abs(seen.z)), -1f, 1f) * 0.17f, Mathf.Clamp(seen.y / 18f, -1f, 1f) * 0.12f);
            }
            gazeAt = Vector2.Lerp(gazeAt, wanted, 1f - Mathf.Exp(-9f * dt));
            for (int i = 0; i < eyes.Length; i++) eyes[i].transform.parent.localPosition = eyeSpot[i] + new Vector3(gazeAt.x, gazeAt.y, 0f);
        }

        void Crumbs(byte state)
        {
            if (!BossFx.canRender || Time.time < nextCrumb || state == animDead && deathProgress > 0.7f || health01 > 0.35f && state != animDead) return;
            nextCrumb = Time.time + (state == animDead ? Random.Range(0.12f, 0.3f) : Random.Range(0.7f, 1.8f));
            SpawnFx(fxSoil, corpo.TransformPoint(new Vector3(Random.Range(-5.4f, 5.4f), Random.Range(1f, 8f), Random.Range(-6f, 6f))), Random.Range(0.5f, 1f));
        }

        float nextCrumb;

        void UpdateBell(byte state, float dt)
        {
            float pull = state == stateFury ? Mathf.Sin(clock * 7.4f) * 900f : 0f;
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.012f), 1, 10);
            float h = dt / steps;
            for (int i = 0; i < steps; i++)
            {
                bellSpeed += (-bellAngle * 13f - bellSpeed * 0.55f + pull - swaySpeed * 6f - surgeSpeed * 9f) * h;
                bellAngle += bellSpeed * h;
                clapperSpeed += (-(clapperAngle + bellAngle) * 17f - clapperSpeed * 1.4f) * h;
                clapperAngle += clapperSpeed * h;
                float edge = 24f;
                if (Mathf.Abs(clapperAngle) <= edge) continue;
                clapperAngle = Mathf.Sign(clapperAngle) * edge;
                clapperSpeed *= -0.3f;
            }
            if (Mathf.Abs(bellAngle) > 70f)
            {
                bellAngle = Mathf.Sign(bellAngle) * 70f;
                bellSpeed *= -0.25f;
            }
            float felled = state == animDead ? Mathf.Clamp01((deathProgress - 0.46f) / 0.05f) : 0f;
            if (felled > 0f)
            {
                if (!bellFell && felled >= 1f)
                {
                    bellFell = true;
                    bellSpeed = 60f;
                    BossFx.Sound(SfxId.FortressBell, bellPoint, 1f, 0.7f, 260f);
                    BossFx.Shake(bellPoint, 60f, 0.5f);
                    SpawnFx(fxToll, bellPoint, 2f);
                }
                float bounce = felled < 1f ? 0f : 0.35f * Mathf.Abs(Mathf.Sin((deathProgress - 0.51f) * 60f)) * Mathf.Exp(-(deathProgress - 0.51f) * 34f);
                bell.localPosition = bellRest + Vector3.down * (1.28f * felled * felled - bounce);
                bellAngle = Mathf.Lerp(bellAngle, 17f, felled);
            }
            bell.localRotation = Quaternion.Euler(bellAngle, 0f, 0f);
            clapper.localRotation = Quaternion.Euler(clapperAngle, 0f, 0f);
        }

        void SwingBell(float push)
        {
            float way = Mathf.Abs(bellSpeed) > 8f ? Mathf.Sign(bellSpeed) : bellAngle > 0f ? -1f : 1f;
            bellSpeed += way * push;
        }

        void UpdateHeart(float dt)
        {
            bool wants = inPhaseTwo && (animState.Value != stateFury || animStateTime > 1.5f);
            if (animState.Value == animDead) wants = inPhaseTwo || deathProgress > 0.4f;
            openness = Mathf.MoveTowards(openness, wants ? 1f : 0f, dt * 0.95f);
            float beat = Beat();
            float eased = Smooth(openness);
            heart.localPosition = Vector3.Lerp(heartRest, heartFront, eased) + Vector3.up * (0.12f * Mathf.Sin(clock * 1.7f) * eased);
            heart.localRotation = Quaternion.Euler(0f, clock * 14f, 4f * Mathf.Sin(clock * 1.1f));
            float dying = animState.Value == animDead ? Mathf.Clamp01((deathProgress - heartLeaves) / (heartBursts - heartLeaves)) : 0f;
            if (dying > 0f) FreeHeart(dying);
            heart.localScale = Vector3.one * ((1f + 0.11f * beat) * (1f + 0.45f * dying));
            float swing = Smooth(Mathf.Clamp01(openness * 2.6f));
            doors[0].localRotation = Quaternion.Euler(0f, -106f * swing, 0f);
            doors[1].localRotation = Quaternion.Euler(0f, 106f * swing, 0f);
        }

        void FreeHeart(float dying)
        {
            float climb = Smooth((dying - 0.2f) / 0.8f);
            heart.position = corpo.TransformPoint(Vector3.Lerp(heartFront, new Vector3(0f, 3.8f, 10.5f), Smooth(dying / 0.42f))) + Vector3.up * (17f * climb * climb);
            heart.localRotation = Quaternion.Euler(0f, clock * 14f + 1100f * dying * dying, 0f);
            if (!heart.gameObject.activeSelf) return;
            if (Time.time > nextSpark)
            {
                nextSpark = Time.time + 0.09f;
                SpawnFx(fxSpark, heart.position, 1f + 0.4f * dying);
            }
            if (dying < 1f) return;
            SpawnFx(fxFury, heart.position, 1.7f);
            BossFx.Sound(SfxId.CrystalBreak, heart.position, 1f, 0.7f, 180f);
            BossFx.Sound(SfxId.FortressBell, heart.position, 0.8f, 1.6f, 200f);
            BossFx.Shake(heart.position, 70f, 0.5f);
            heart.gameObject.SetActive(false);
        }

        float nextSpark;

        void DeathBeats(byte state)
        {
            if (state != animDead || deathBeat >= deathFalls.Length || deathProgress < deathFalls[deathBeat]) return;
            Vector3 place = Ground(transform.position + transform.rotation * deathSpots[deathBeat]);
            bool last = ++deathBeat == deathFalls.Length;
            SpawnFx(last ? fxDeath : fxSlam, place, last ? 1.6f : 1.3f);
            BossFx.Sound(SfxId.BossSlam, place, last ? 1f : 0.8f, last ? 0.42f : 0.6f, 230f);
            BossFx.Shake(place, 80f, last ? 1f : 0.55f);
        }

        int deathBeat;
        static readonly float[] deathFalls = { 0.09f, 0.27f, 0.43f };
        static readonly Vector3[] deathSpots = { new Vector3(-5f, 0f, 6f), new Vector3(5f, 0f, -6f), Vector3.zero };

        float Beat()
        {
            float rate = isAlive ? Mathf.Lerp(1.05f, 2f, 1f - health01) : Mathf.Lerp(0.9f, 0.2f, deathProgress * 2f);
            beatPhase = Mathf.Repeat(beatPhase + Time.deltaTime * rate, 1f);
            float first = Mathf.Exp(-Mathf.Pow((beatPhase - 0.12f) * 13f, 2f));
            float second = Mathf.Exp(-Mathf.Pow((beatPhase - 0.36f) * 13f, 2f));
            return first + 0.65f * second;
        }

        float beatPhase;

        void UpdateChains()
        {
            int half = links.Length / 2;
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                Vector3 hole = corpo.TransformPoint(new Vector3(chainHole.x * side, chainHole.y, chainHole.z));
                Vector3 hook = bridge.TransformPoint(new Vector3(chainHook.x * side, chainHook.y, chainHook.z));
                Vector3 line = hole - hook;
                float length = Mathf.Max(0.05f, line.magnitude);
                Quaternion turn = Quaternion.LookRotation(line / length, corpo.up);
                int used = Mathf.Min(half, Mathf.FloorToInt(length / linkLength) + 1);
                for (int i = 0; i < half; i++)
                {
                    Transform link = links[s * half + i];
                    bool shown = i < used;
                    if (link.gameObject.activeSelf != shown) link.gameObject.SetActive(shown);
                    if (shown) link.SetPositionAndRotation(hook + line / length * (linkLength * i), turn);
                }
            }
        }

        void UpdateGlow(byte state, float dt)
        {
            hitGlow = Mathf.MoveTowards(hitGlow, 0f, dt * 4f);
            if (!BossFx.canRender) return;
            float life = state == animDead ? (1f - Smooth((deathProgress - heartLeaves) / 0.08f)) * (0.55f + 0.45f * Mathf.Sin(clock * 9f + Mathf.Sin(clock * 23f) * 2f)) : 1f;
            float woken = isIntro ? Mathf.InverseLerp(risenAt, 1f, introProgress) : state == stateRise ? Mathf.Clamp01(animStateTime / riseSeconds) : state == stateSleep ? 0f : 1f;
            float beat = Mathf.Exp(-Mathf.Pow((beatPhase - 0.12f) * 9f, 2f));
            float charge = state == stateRear || state == stateHeave || state == stateLift || state == stateRecall ? 0.9f : state == stateFury ? 1.6f + Mathf.Sin(clock * 23f) * 0.6f : 0f;
            float faint = state == stateStun ? 0.12f + 0.25f * Mathf.Max(0f, Mathf.Sin(clock * 17f) * Mathf.Sin(clock * 5f)) : 1f;
            float veins = (0.85f + 0.2f * Mathf.Sin(clock * 1.9f) + 0.5f * openness * (0.6f + beat) + charge) * Smooth((woken - 0.12f) / 0.3f) * faint * life + hitGlow * 1.2f;
            float peeking = state == stateSleep ? peek * 1.5f : 0f;
            float gaze = peeking + (1.7f + 0.15f * Mathf.Sin(clock * 11f) + charge * 0.7f + openness * 0.5f) * Smooth((woken - 0.2f) / 0.06f) * (state == stateStun ? 0.35f + 0.3f * Mathf.Sin(clock * 21f) : 1f) * life;
            Shine(0, mortar, veins);
            Shine(1, eyes, Mathf.Min(gaze, 2f), Color.Lerp(Color.white, angryColor, Smooth(openness)));
            Shine(2, windowsHigh, 1.35f * Smooth((woken - 0.04f) / 0.03f) * life);
            Shine(3, windowsLow, 1.35f * Smooth((woken - 0.1f) / 0.03f) * life);
            Shine(4, windowsLegs, 1.35f * Smooth((woken - 0.16f) / 0.03f) * life);
            Shine(5, heartGlow, Mathf.Min(1.9f, 0.95f + 0.6f * beat + 0.5f * hitGlow + (state == animDead ? 0.4f : 0f)));
            Shine(6, craterGlow, (1.2f + 0.5f * beat) * life);
            Shine(7, boltGlow, state == stateAim ? 2.6f : 1f * life);
            Shine(8, helmGlow, openness * 2.2f * life);
            if (faceLight != null)
            {
                faceLight.intensity = gaze * 1.5f * (1f - lidShut);
                faceLight.color = Color.Lerp(faceTint, angryColor, Smooth(openness));
                if (faceLight.enabled != faceLight.intensity > 0.02f) faceLight.enabled = !faceLight.enabled;
            }
            if (heartLight == null) return;
            heartLight.intensity = openness * (2.2f + 2f * beat) * (state == animDead ? 1.6f : 1f);
            if (heartLight.enabled != heartLight.intensity > 0.02f) heartLight.enabled = !heartLight.enabled;
        }

        void Shine(int slot, Renderer[] group, float level) => Shine(slot, group, level, Color.white);

        void Shine(int slot, Renderer[] group, float level, Color tint)
        {
            level = Mathf.Max(0f, level);
            float print = level + tint.g * 7f;
            if (group == null || group.Length == 0 || Mathf.Abs(print - shownGlow[slot]) < 0.025f && level > 0.001f || print == shownGlow[slot]) return;
            shownGlow[slot] = print;
            if (glowBlock == null) glowBlock = new MaterialPropertyBlock();
            float body = Mathf.Lerp(0.16f, 1f, Mathf.Clamp01(level));
            for (int i = 0; i < group.Length; i++)
            {
                if (group[i] == null) continue;
                group[i].GetPropertyBlock(glowBlock);
                glowBlock.SetColor(emissionId, new Color(level * tint.r, level * tint.g, level * tint.b, 1f));
                glowBlock.SetColor(baseColorId, new Color(body * tint.r, body * tint.g, body * tint.b, 1f));
                group[i].SetPropertyBlock(glowBlock);
            }
        }

        void OnStateShown(byte before, byte now)
        {
            switch (now)
            {
                case stateRear:
                    jawSpeed -= 60f;
                    break;
                case stateSlam:
                    BossFx.Sound(SfxId.DrawbridgeMove, GatePoint(), 1f, 1.4f, 150f);
                    break;
                case stateSleep:
                    BossFx.Sound(SfxId.FortressStep, transform.position, 0.8f, 0.7f, 120f);
                    break;
                case stateFury:
                    ThrowHat();
                    break;
                case animDead:
                    SwingBell(150f);
                    break;
            }
        }

        void SpawnFx(int index, Vector3 position, float scale)
        {
            if (fx != null && index < fx.Length) BossFx.Spawn(fx[index], position, Quaternion.identity, scale);
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        static float Emerge(float t)
        {
            t = Mathf.Clamp01((t - 0.1f) / 0.9f);
            return Mathf.Lerp(Smooth(t), 1f - (1f - t) * (1f - t), 0.45f);
        }
    }
}
