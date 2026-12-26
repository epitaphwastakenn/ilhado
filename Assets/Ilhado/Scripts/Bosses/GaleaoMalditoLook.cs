using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class GaleaoMaldito
    {
        enum AnchorPlace : byte
        {
            Home,
            Whirling,
            Flying,
            Stuck,
            Reeling,
            Lost
        }

        struct ShipPose
        {
            public float heave;
            public float ahead;
            public float rise;
            public float roll;
            public float shake;
        }

        const float hornAngle = 180f;
        const float gunRest = 0.95f;
        const float anchorHead = 1.7f;

        static readonly int windId = Shader.PropertyToID("_Wind");
        static readonly int axisId = Shader.PropertyToID("_Axis");
        static readonly int spiritId = Shader.PropertyToID("_Spirit");

        public Transform ship;
        public Transform sternHalf;
        public Transform bowHalf;
        public Transform heart;
        public Transform wheel;
        public Transform rudder;
        public Transform figureHead;
        public Transform bell;
        public Transform sternLantern;
        public Transform mainMast;
        public Transform foreMast;
        public Transform mizzenMast;
        public Transform hangingAnchor;
        public Transform hawse;
        public Transform captain;
        public Transform[] lanterns = new Transform[0];
        public Transform[] guns = new Transform[0];
        public Transform[] highGuns = new Transform[0];
        public Transform[] lids = new Transform[0];
        public GameObject[] ghostFires = new GameObject[0];
        public Renderer[] sails = new Renderer[0];
        public Vector4[] sailAxes = new Vector4[0];
        public ParticleSystem[] earthSpray = new ParticleSystem[0];
        public ParticleSystem[] foamSpray = new ParticleSystem[0];
        public ParticleSystem mist;
        public ParticleSystem souls;
        public ParticleSystem[] swirl = new ParticleSystem[0];
        public GalleonAnchor anchor;
        public GameObject shotPrefab;
        public GameObject raiderPrefab;
        public Material seaMaterial;
        public Color spiritColor = new Color(0.32f, 1f, 0.6f, 1f);
        public Vector3 lanternWeak = new Vector3(0f, 1.6f, 0f);
        public float lanternRadius = 1.5f;
        public float heartRadius = 1.7f;

        MaterialPropertyBlock sailBlock;
        GalleonSea sea;
        AnchorPlace anchorPlace;
        Vector3 anchorFrom;
        Vector3 anchorTo;
        Vector3 anchorSpot;
        float anchorFlight;
        float anchorPace;
        float anchorAge;
        float ahead01;
        float turning;
        float lastYaw;
        float slopeRise;
        float slopeRoll;
        float kick;
        float kickPace;
        float[] gunOut = new float[2];
        float[] gunRecoil = new float[2];
        float bellAngle;
        float bellPace;
        float whirlShown;
        float unfurl = 1f;
        float burn;
        float wheelAngle;
        float creakTimer = 4f;
        float dirtTimer;
        float fireSize;
        float introSeen;
        float deathSeen;
        float swellTime;
        bool settled;
        Vector3[] gunHome;
        Vector3[] highHome;
        Quaternion lookHead = Quaternion.identity;

        void Awaken()
        {
            lastYaw = transform.eulerAngles.y;
            gunHome = System.Array.ConvertAll(guns, gun => gun != null ? gun.localPosition : Vector3.zero);
            highHome = System.Array.ConvertAll(highGuns, gun => gun != null ? gun.localPosition : Vector3.zero);
            introSeen = introProgress;
            unfurl = isIntro ? 0f : 1f;
            ShowAnchor(false);
            for (int i = 0; i < ghostFires.Length; i++) ghostFires[i].SetActive(false);
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
            DropSea();
        }

        public override void OnDestroy()
        {
            DropSea();
            base.OnDestroy();
        }

        void DropSea()
        {
            if (sea != null) Destroy(sea.gameObject);
            sea = null;
        }

        protected override void AnimateIntro(float progress) => RestRig();

        protected override void AnimateDeath(float progress) => RestRig();

        void RestRig()
        {
            if (rig == null) return;
            rig.localPosition = Vector3.zero;
            rig.localRotation = Quaternion.identity;
            rig.localScale = Vector3.one;
        }

        protected override void ClientAnimate(float dt)
        {
            if (ship == null || dt <= 0f) return;
            swellTime = (float)(ServerNow() % 3600d);
            Sense(dt);
            byte state = animState.Value;
            bool dead = state == animDead;
            ShipPose pose = dead ? Sinking(deathProgress) : isIntro ? Surfacing(introProgress) : Sailing(state, dt);
            Settle(pose, dead);
            AnimateGuns(state, dt);
            AnimateFittings(state, dt, dead);
            AnimateAnchor(state, dt);
            PlaceWeakSpot(state);
            if (!BossFx.canRender) return;
            AnimateSails(dt);
            AnimateSpray(dt, dead);
            AnimateSea(state, dt, dead);
            AnimateVoice(dt, dead);
        }

        void Sense(float dt)
        {
            float yaw = transform.eulerAngles.y;
            float rate = Mathf.Clamp(Mathf.DeltaAngle(lastYaw, yaw) / dt, -90f, 90f);
            lastYaw = yaw;
            turning = Mathf.Lerp(turning, rate, 1f - Mathf.Exp(-3.2f * dt));
            float pace = Mathf.Clamp01(Mathf.Abs(Vector3.Dot(velocity, forward)) / Mathf.Max(1f, moveSpeed));
            ahead01 = Mathf.Lerp(ahead01, pace, 1f - Mathf.Exp(-2.6f * dt));
            Vector3 at = transform.position;
            Vector3 along = forward * 7.5f;
            Vector3 across = transform.right * 3.4f;
            float rise = Mathf.Atan2(SeaLevel(at + along) - SeaLevel(at - along), 15f) * Mathf.Rad2Deg;
            float lean = Mathf.Atan2(SeaLevel(at + across) - SeaLevel(at - across), 6.8f) * Mathf.Rad2Deg;
            float blend = settled ? 1f - Mathf.Exp(-2.4f * dt) : 1f;
            settled = true;
            slopeRise = Mathf.Lerp(slopeRise, Mathf.Clamp(rise, -17f, 17f), blend);
            slopeRoll = Mathf.Lerp(slopeRoll, Mathf.Clamp(lean * 0.55f, -9f, 9f), blend);
        }

        float tiltSide => starboard.Value ? 1f : -1f;

        static float Bounce(float t, float pace, float fade) => Mathf.Sin(t * pace) * Mathf.Exp(-t * fade);

        ShipPose Sailing(byte state, float dt)
        {
            float time = animStateTime;
            float sway = 0.7f + 0.6f * ahead01;
            float phase = swellTime * (0.95f + 0.3f * (inPhaseTwo ? 1f : 0f));
            var pose = new ShipPose
            {
                heave = (0.3f * Mathf.Sin(phase) + 0.13f * Mathf.Sin(phase * 1.73f + 1.1f)) * sway,
                rise = (2.1f * Mathf.Cos(phase) + 0.8f * Mathf.Cos(phase * 1.73f + 1.1f)) * sway + 1.6f * ahead01,
                roll = 2.3f * Mathf.Sin(phase * 0.67f + 0.7f) * sway + Mathf.Clamp(turning * 0.2f, -8f, 8f) * (0.35f + ahead01)
            };
            kickPace += (-26f * kick - 4.2f * kickPace) * dt;
            kick += kickPace * dt;
            pose.roll += kick;
            float hand = tiltSide;
            switch (state)
            {
                case stateAim:
                    pose.roll -= hand * 3.5f * DesertBossKit.Smooth(time / 0.8f);
                    break;
                case stateHoist:
                    pose.roll += 5f * DesertBossKit.Smooth(time / 0.7f);
                    pose.rise -= 2f * DesertBossKit.Smooth(time / 0.7f);
                    break;
                case stateHaul:
                    pose.rise -= 4.5f * DesertBossKit.Smooth(time / 0.5f);
                    pose.shake = 0.05f;
                    break;
                case stateRear:
                    float reared = DesertBossKit.Smooth(time / 1.15f);
                    pose.rise = Mathf.Lerp(pose.rise, 21f + Mathf.Sin(time * 9f) * 0.7f, reared);
                    pose.heave += 1.5f * reared;
                    pose.ahead = -1.8f * reared;
                    break;
                case statePlunge:
                    float fall = Mathf.Clamp01(time / 0.13f);
                    float calm = Mathf.Clamp01((time - 0.13f) / 0.9f);
                    pose.rise += Mathf.Lerp(Mathf.Lerp(21f, -12f, fall * fall), 0f, DesertBossKit.Smooth(calm)) + 3f * Bounce(calm * 0.9f, 9f, 2.5f);
                    pose.heave += Mathf.Lerp(Mathf.Lerp(1.5f, -0.8f, fall), 0f, calm);
                    pose.ahead = Mathf.Lerp(-1.8f, 0.6f, fall) * (1f - calm);
                    break;
                case stateBoard:
                    pose.roll += hand * 7f * DesertBossKit.Smooth(time / 1.2f);
                    break;
                case stateFury:
                    pose.rise += 7f * DesertBossKit.Pulse(time, 0.5f, 1.9f);
                    pose.roll += Mathf.Sin(time * 8f) * 3f * DesertBossKit.Pulse(time, 0.4f, 2f);
                    pose.shake = 0.12f;
                    break;
                case stateStagger:
                    pose.roll += 17f * Bounce(time, 5.2f, 0.9f);
                    pose.rise += -7f * Bounce(time, 4.1f, 1.1f);
                    break;
                case stateHeel:
                    pose.roll = -hand * 9f * DesertBossKit.Pulse(time, 0.45f, 0.5f) + hand * 36f * DesertBossKit.Smooth((time - 0.5f) / 1.7f) + Mathf.Sin(time * 6.3f) * 1.4f;
                    pose.shake = 0.06f;
                    break;
                case stateCapsize:
                    pose.roll = hand * (time < 0.55f ? Mathf.Lerp(36f, 97f, time * time / 0.3025f) : Mathf.Lerp(97f, hornAngle, 1f - Mathf.Pow(1f - Mathf.Clamp01((time - 0.55f) / 0.95f), 2.4f)));
                    pose.heave = Mathf.Sin(Mathf.Clamp01(time / 1.5f) * Mathf.PI) * 1.6f + 0.9f * Mathf.Clamp01(time / 1.5f);
                    pose.rise = 0f;
                    break;
                case stateHull:
                    pose.roll = hand * hornAngle + Mathf.Sin(time * 1.9f) * 6f;
                    pose.heave = 1f + 0.35f * Mathf.Sin(time * 1.4f);
                    pose.rise = 4f * Mathf.Sin(time * 1.13f);
                    break;
                case stateGather:
                    float sink = DesertBossKit.Smooth(time / 1.9f);
                    pose.roll = hand * hornAngle + Mathf.Sin(time * 13f) * 3f * sink;
                    pose.heave = Mathf.Lerp(1f, -5.4f, sink);
                    pose.rise = 0f;
                    pose.shake = 0.12f * sink;
                    break;
                case stateBreach:
                    float turnOver = DesertBossKit.Smooth(time / 0.5f);
                    pose.roll = hand * Mathf.Lerp(hornAngle, 360f, turnOver) + hand * 12f * Bounce(Mathf.Max(0f, time - 0.5f), 6f, 2f);
                    pose.heave = time < 0.42f ? Mathf.Lerp(-5.4f, 6.4f, 1f - Mathf.Pow(1f - time / 0.42f, 2f)) : Mathf.Max(6.4f - 26f * (time - 0.42f) * (time - 0.42f), -1.1f * Mathf.Exp(-(time - 0.95f) * 2.6f) * Mathf.Cos(Mathf.Max(0f, time - 0.95f) * 6f));
                    pose.rise = 26f * DesertBossKit.Pulse(time, 0.3f, 0.7f) - 5f * DesertBossKit.Pulse(time - 0.85f, 0.12f, 0.6f);
                    break;
            }
            return pose;
        }

        ShipPose Surfacing(float p)
        {
            var pose = new ShipPose();
            float up = Mathf.Clamp01((p - 0.14f) / 0.36f);
            float eased = 1f - Mathf.Pow(1f - up, 2.2f);
            float fall = Mathf.Clamp01((p - 0.5f) / 0.11f);
            float rest = Mathf.Clamp01((p - 0.61f) / 0.39f);
            pose.heave = Mathf.Lerp(-29f, 5f, eased);
            pose.rise = Mathf.Lerp(52f, 27f, eased);
            pose.ahead = Mathf.Lerp(-9f, 1.5f, eased);
            pose.shake = 0.16f * (1f - up) * Mathf.Clamp01(p / 0.1f);
            if (fall > 0f)
            {
                float drop = fall * fall;
                pose.heave = Mathf.Lerp(5f, -1.4f, drop);
                pose.rise = Mathf.Lerp(27f, -9f, drop);
                pose.ahead = Mathf.Lerp(1.5f, 0f, drop);
            }
            if (rest > 0f)
            {
                float seconds = rest * introDuration * 0.39f;
                pose.heave = -1.4f * Mathf.Exp(-seconds * 1.7f) * Mathf.Cos(seconds * 4.6f);
                pose.rise = -9f * Mathf.Exp(-seconds * 1.8f) * Mathf.Cos(seconds * 4.2f) + 1.5f * rest;
                pose.roll = 7f * Bounce(seconds, 3.7f, 1.1f);
                pose.ahead = 0f;
            }
            return pose;
        }

        ShipPose Sinking(float p)
        {
            var pose = new ShipPose();
            float groan = Mathf.Clamp01(p / 0.14f);
            float snap = DesertBossKit.Smooth((p - 0.13f) / 0.24f);
            float sink = Mathf.Clamp01((p - 0.3f) / 0.66f);
            pose.roll = tiltSide * (9f * groan * (1f - snap) + 6f * sink) + 5f * Bounce(p * 8f, 7f, 0.8f);
            pose.heave = 1.6f * groan * (1f - snap) - 1.2f * snap - 27f * sink * sink;
            pose.rise = 3f * groan * (1f - snap) - 4f * sink;
            pose.shake = 0.1f * (1f - sink);
            float open = 17f * snap + 33f * sink;
            if (sternHalf != null) sternHalf.localRotation = Quaternion.Euler(open, 0f, 4f * snap);
            if (bowHalf != null) bowHalf.localRotation = Quaternion.Euler(-open * 0.85f, 0f, -5f * snap);
            float topple = DesertBossKit.Smooth((p - 0.2f) / 0.33f);
            if (mainMast != null) mainMast.localRotation = Quaternion.Euler(-34f * topple * topple, 0f, -tiltSide * 26f * topple);
            if (foreMast != null) foreMast.localRotation = Quaternion.Euler(24f * topple * topple, 0f, tiltSide * 21f * topple);
            if (mizzenMast != null) mizzenMast.localRotation = Quaternion.Euler(-12f * topple, 0f, tiltSide * 30f * topple);
            return pose;
        }

        void Settle(ShipPose pose, bool dead)
        {
            float clockShake = clock * 47f;
            var jitter = new Vector3(Mathf.Sin(clockShake), Mathf.Sin(clockShake * 0.83f + 1f) * 0.5f, 0f) * pose.shake;
            float level = isIntro || dead ? 1f : Mathf.Clamp01(1f - Mathf.Abs(Mathf.DeltaAngle(0f, pose.roll)) / 90f);
            ship.localPosition = Vector3.up * pose.heave + Vector3.forward * pose.ahead + jitter;
            ship.localRotation = Quaternion.Euler(-slopeRise * level, 0f, slopeRoll * level) * Quaternion.Euler(-pose.rise, 0f, 0f) * Quaternion.Euler(0f, 0f, -pose.roll);
        }

        void AnimateGuns(byte state, float dt)
        {
            bool aiming = state == stateAim || state == stateFire;
            for (int side = 0; side < 2; side++)
            {
                bool right = side == 1;
                bool used = aiming && right == starboard.Value;
                gunOut[side] = Mathf.MoveTowards(gunOut[side], used ? 1f : 0f, dt * (used ? 2.4f : 0.9f));
                gunRecoil[side] = Mathf.MoveTowards(gunRecoil[side], 0f, dt * 1.6f);
                float hand = right ? 1f : -1f;
                float drawn = gunRest * (1f - DesertBossKit.Smooth(gunOut[side])) + 1.05f * gunRecoil[side] * gunRecoil[side];
                if (side < guns.Length && guns[side] != null) guns[side].localPosition = gunHome[side] + Vector3.right * (-hand * drawn);
                if (side < highGuns.Length && highGuns[side] != null) highGuns[side].localPosition = highHome[side] + Vector3.right * (-hand * drawn * 0.75f);
                if (side < lids.Length && lids[side] != null) lids[side].localRotation = Quaternion.Euler(0f, 0f, -hand * (1f - DesertBossKit.Smooth(gunOut[side] * 1.6f)) * 62f + Mathf.Sin(clock * 2.3f + side) * 2.5f);
            }
        }

        void AnimateFittings(byte state, float dt, bool dead)
        {
            float time = animStateTime;
            wheelAngle += (turning * 5f + Mathf.Sin(clock * 0.8f) * 9f) * dt;
            if (wheel != null) wheel.localRotation = Quaternion.Euler(0f, 0f, wheelAngle);
            if (rudder != null) rudder.localRotation = Quaternion.Euler(0f, Mathf.Clamp(-turning * 0.8f, -28f, 28f), 0f);
            bellPace += (-31f * bellAngle - 1.3f * bellPace) * dt;
            bellAngle += bellPace * dt;
            if (bell != null) bell.localRotation = Quaternion.Euler(bellAngle + 3f * Mathf.Sin(clock * 1.4f) * ahead01, 0f, 0f);
            if (heart != null)
            {
                float beat = Mathf.Repeat(clock * (inPhaseTwo ? 1.9f : 1.15f), 1f);
                float throb = Mathf.Exp(-beat * 7f) + 0.6f * Mathf.Exp(-Mathf.Repeat(beat - 0.28f, 1f) * 9f);
                heart.localScale = Vector3.one * (1f + 0.16f * throb);
            }
            if (sternLantern != null) sternLantern.localRotation = Quaternion.Euler(Mathf.Sin(clock * 1.1f) * 2f, 0f, Mathf.Sin(clock * 0.9f + 1f) * 2.5f);
            bool upright = Vector3.Dot(ship.up, Vector3.up) > 0.45f;
            for (int i = 0; i < lanterns.Length; i++)
            {
                Transform lamp = lanterns[i];
                if (lamp == null) continue;
                Quaternion goal = upright ? Quaternion.Euler(Mathf.Sin(clock * 1.9f + i * 1.3f) * 8f - ahead01 * 6f, transform.eulerAngles.y, Mathf.Sin(clock * 1.5f + i * 2.1f) * 9f) : lamp.parent.rotation;
                lamp.rotation = Quaternion.Slerp(lamp.rotation, goal, 1f - Mathf.Exp(-5f * dt));
            }
            if (captain != null) captain.localRotation = Quaternion.Euler(0f, Mathf.Sin(clock * 0.6f) * 14f, Mathf.Sin(clock * 1.3f) * 4f);
            LookAhead(dt, state, dead);
            float wanted = inPhaseTwo && !dead ? 1f : 0f;
            fireSize = Mathf.MoveTowards(fireSize, wanted, dt * 0.9f);
            for (int i = 0; i < ghostFires.Length; i++)
            {
                GameObject fire = ghostFires[i];
                bool lit = fireSize > 0.02f;
                if (fire.activeSelf != lit) fire.SetActive(lit);
                if (lit) fire.transform.localScale = Vector3.one * (fireSize * (1f + 0.035f * Mathf.Sin(clock * 11f + i * 2f)));
            }
            if (dead) return;
            float pull = state == stateFury ? 6f * DesertBossKit.Pulse(time, 0.3f, 1.8f) : 0f;
            float bend = 1.1f * ahead01 + 0.7f * Mathf.Sin(swellTime * 0.95f + 0.6f) + pull;
            if (mainMast != null) mainMast.localRotation = Quaternion.Euler(bend * 0.7f, 0f, -turning * 0.035f);
            if (foreMast != null) foreMast.localRotation = Quaternion.Euler(bend * 0.8f, 0f, -turning * 0.04f);
            if (mizzenMast != null) mizzenMast.localRotation = Quaternion.Euler(bend * 0.6f, 0f, -turning * 0.045f);
            if (sternHalf != null) sternHalf.localRotation = Quaternion.identity;
            if (bowHalf != null) bowHalf.localRotation = Quaternion.identity;
        }

        void LookAhead(float dt, byte state, bool dead)
        {
            if (figureHead == null) return;
            Quaternion goal = Quaternion.Euler(-14f * roarBlend, Mathf.Sin(clock * 0.5f) * 12f, 0f);
            PlayerAgent prey = dead ? null : target;
            if (prey != null)
            {
                Vector3 way = figureHead.parent.InverseTransformDirection(prey.transform.position + Vector3.up * 1.4f - figureHead.position);
                float yaw = Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -78f, 78f);
                float pitch = Mathf.Clamp(-Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg, -20f, 34f);
                goal = Quaternion.Euler(pitch - 26f * roarBlend, yaw, state == stateHoist || state == stateRear ? Mathf.Sin(clock * 23f) * 4f : 0f);
            }
            lookHead = Quaternion.Slerp(lookHead, goal, 1f - Mathf.Exp(-3.5f * dt));
            figureHead.localRotation = lookHead;
        }

        void PlaceWeakSpot(byte state)
        {
            bool belly = state == stateHull || state == stateGather || state == stateCapsize && animStateTime > 0.9f;
            Transform spot = belly ? heart : sternLantern;
            if (spot == null) return;
            headCenter = transform.InverseTransformPoint(belly ? spot.position : spot.TransformPoint(lanternWeak));
            headRadius = belly ? heartRadius : lanternRadius;
        }

        void AnimateSails(float dt)
        {
            if (sailBlock == null) sailBlock = new MaterialPropertyBlock();
            bool intro = isIntro;
            bool dead = animState.Value == animDead;
            float wanted = intro ? Mathf.Clamp01((introProgress - 0.62f) / 0.3f) : 1f;
            unfurl = Mathf.MoveTowards(unfurl, wanted, dt * 1.6f);
            burn = dead ? Mathf.Clamp01((deathProgress - 0.16f) / 0.5f) : 0f;
            float snap = Mathf.Sin(Mathf.Clamp01(unfurl) * Mathf.PI);
            float fill = 0.62f + 0.52f * ahead01 + 0.07f * Mathf.Sin(clock * 1.7f) + 0.3f * snap;
            float flap = Mathf.Lerp(0.24f, 0.11f, ahead01) + 0.3f * snap + (dead ? 0.15f : 0f);
            Color spirit = spiritColor;
            spirit.a = inPhaseTwo ? 1.5f : 0.7f;
            for (int i = 0; i < sails.Length; i++)
            {
                if (sails[i] == null) continue;
                sails[i].GetPropertyBlock(sailBlock);
                sailBlock.SetVector(windId, new Vector4(fill, flap, i < sailAxes.Length && sailAxes[i].z < 0.5f ? Mathf.Max(burn, 1f - unfurl) : burn, i * 1.37f));
                if (i < sailAxes.Length) sailBlock.SetVector(axisId, sailAxes[i]);
                sailBlock.SetVector(spiritId, new Vector4(spirit.r, spirit.g, spirit.b, spirit.a));
                sails[i].SetPropertyBlock(sailBlock);
                bool square = i >= sailAxes.Length || sailAxes[i].z > 0.5f;
                float open = DesertBossKit.Smooth(unfurl * 1.25f - i * 0.03f);
                float drop = square ? Mathf.Lerp(0.14f, 1f, open) : 1f;
                Transform sheet = sails[i].transform;
                if (Mathf.Abs(sheet.localScale.y - drop) > 0.001f) sheet.localScale = new Vector3(1f, drop, 1f);
            }
        }

        void AnimateSpray(float dt, bool dead)
        {
            bool under = ship.localPosition.y < -4f || Vector3.Dot(ship.up, Vector3.up) < 0.5f;
            float power = dead || under ? 0f : ahead01;
            dirtTimer -= dt;
            if (dirtTimer <= 0f)
            {
                dirtTimer = 0.35f;
                Color earth = Palette.ColorOf(Swatch.Dirt);
                if (Game.terrain != null && Game.terrain.TryGroundColorAt(transform.position.x, transform.position.z, out Color found)) earth = Color.Lerp(earth, found, 0.35f);
                for (int i = 0; i < earthSpray.Length; i++)
                {
                    if (earthSpray[i] == null) continue;
                    ParticleSystem.MainModule main = earthSpray[i].main;
                    main.startColor = new ParticleSystem.MinMaxGradient(earth, earth * 0.62f);
                }
            }
            for (int i = 0; i < earthSpray.Length; i++) Rate(earthSpray[i], 34f * power * power);
            for (int i = 0; i < foamSpray.Length; i++) Rate(foamSpray[i], 26f * power * power);
            Rate(mist, dead ? 0f : 9f);
            if (souls != null) Rate(souls, dead && deathProgress > 0.2f && deathProgress < 0.85f ? 42f : 0f);
            for (int i = 0; i < swirl.Length; i++) Spin(swirl[i], i == 0 ? 30f : 44f);
        }

        void Spin(ParticleSystem system, float rate)
        {
            if (system == null) return;
            Rate(system, whirlShown > 0.15f ? rate * whirlShown : 0f);
            if (whirlShown <= 0f) return;
            ParticleSystem.VelocityOverLifetimeModule motion = system.velocityOverLifetime;
            motion.orbitalY = -tiltSide * 1.25f;
        }

        static void Rate(ParticleSystem system, float rate)
        {
            if (system == null) return;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
        }

        void AnimateSea(byte state, float dt, bool dead)
        {
            if (sea == null) sea = GalleonSea.Create(seaMaterial);
            bool spinning = whirlStart.Value > 0d;
            whirlShown = Mathf.MoveTowards(whirlShown, spinning && !dead ? 1f : 0f, dt * 0.8f);
            float press = 0f;
            float swell = 0.16f + 0.12f * ahead01;
            if (state == stateGather) press = 0.55f * Mathf.Clamp01(animStateTime / 1.5f);
            else if (state == stateHeel) press = 0.25f * Mathf.Clamp01(animStateTime);
            else if (state == stateHaul) press = 0.1f;
            if (isIntro) Emerge(ref press, ref swell);
            if (dead) press = Mathf.Clamp01((deathProgress - 0.15f) * 3f) * Mathf.Clamp01((0.9f - deathProgress) * 5f) * 0.6f;
            sea.Fade(dead ? Mathf.Clamp01((1f - deathProgress) * 7f) : 1f);
            var hull = new GalleonSea.Hull
            {
                position = transform.position,
                forward = forward,
                speed = Mathf.Max(0f, Vector3.Dot(velocity, forward)),
                turn = turning,
                press = press,
                swell = swell,
                whirl = DesertBossKit.Smooth(whirlShown),
                whirlCenter = whirlSpot.Value,
                whirlSpin = tiltSide
            };
            sea.Tick(hull, dt);
        }

        void Emerge(ref float press, ref float swell)
        {
            float p = introProgress;
            press = p < 0.5f ? 0.75f * Mathf.Clamp01(p / 0.14f) : 0f;
            swell = 0.4f * Mathf.Clamp01(p / 0.1f);
            if (introSeen < 0.02f && p >= 0.02f) BossFx.Sound(SfxId.GalleonBell, transform.position, 1f, 0.8f, 220f);
            if (introSeen < 0.15f && p >= 0.15f)
            {
                BossFx.Shake(transform.position, 90f, 0.7f);
                sea.Kick(transform.position + forward * 5f, 8f, 14f, 1f);
                BossFx.Spawn(FxOf(fxCrash), Ground(transform.position + forward * 6f), Quaternion.identity, 1.7f);
                BossFx.Sound(SfxId.GalleonCreak, transform.position, 1f, 0.6f, 180f);
            }
            if (introSeen < 0.61f && p >= 0.61f)
            {
                BossFx.Shake(transform.position, 100f, 1f);
                sea.Kick(transform.position + forward * 8f, 7f, 18f, 1f);
                sea.Kick(transform.position, 12f, 12f, 0.7f);
                BossFx.Spawn(FxOf(fxSlam), Ground(transform.position + forward * 9f), Quaternion.identity, 2.2f);
                BossFx.Sound(SfxId.BossSlam, transform.position, 1f, 0.55f, 220f);
            }
            if (introSeen < 0.7f && p >= 0.7f) BossFx.Sound(SfxId.GalleonRoar, transform.position, 1f, 0.95f, 230f);
            introSeen = p;
        }

        void AnimateVoice(float dt, bool dead)
        {
            if (dead)
            {
                float p = deathProgress;
                if (deathSeen < 0.14f && p >= 0.14f)
                {
                    BossFx.Sound(SfxId.GalleonCreak, transform.position, 1f, 0.5f, 200f);
                    BossFx.Sound(SfxId.ChopWood, transform.position, 1f, 0.45f, 160f);
                    BossFx.Shake(transform.position, 80f, 0.8f);
                    BossFx.Spawn(FxOf(fxCrash), transform.position, Quaternion.identity, 1.8f);
                    sea.Kick(transform.position, 7f, 14f, 1f);
                }
                if (deathSeen < 0.5f && p >= 0.5f)
                {
                    BossFx.Sound(SfxId.GalleonBell, transform.position, 1f, 0.65f, 220f);
                    BossFx.Spawn(FxOf(fxSpirit), ship.position + Vector3.up * 6f, Quaternion.identity, 2.2f);
                }
                if (deathSeen < 0.78f && p >= 0.78f)
                {
                    BossFx.Sound(SfxId.GhostWail, transform.position, 1f, 0.6f, 200f);
                    BossFx.Spawn(FxOf(fxSlam), Ground(transform.position), Quaternion.identity, 1.8f);
                    sea.Kick(transform.position, 9f, 13f, 1f);
                }
                deathSeen = p;
                return;
            }
            creakTimer -= dt * (1f + Mathf.Abs(turning) * 0.03f);
            if (creakTimer > 0f || isIntro) return;
            creakTimer = Random.Range(4.5f, 9f);
            BossFx.Sound(SfxId.GalleonCreak, ship.position + Vector3.up * 4f, 0.55f, Random.Range(0.8f, 1.15f), 70f);
        }

        GameObject FxOf(int index) => fx != null && index < fx.Length ? fx[index] : null;

        void ShowAnchor(bool thrown)
        {
            if (anchor == null) return;
            if (anchor.gameObject.activeSelf != thrown) anchor.gameObject.SetActive(thrown);
            if (hangingAnchor != null && hangingAnchor.gameObject.activeSelf == thrown) hangingAnchor.gameObject.SetActive(!thrown);
            if (!thrown) anchor.Coil();
        }

        void AnimateAnchor(byte state, float dt)
        {
            if (anchor == null || hawse == null) return;
            anchorAge += dt;
            if (state == stateHoist && anchorPlace == AnchorPlace.Home)
            {
                anchorPlace = AnchorPlace.Whirling;
                anchorAge = 0f;
                ShowAnchor(true);
            }
            if (anchorPlace == AnchorPlace.Home)
            {
                if (hangingAnchor != null) hangingAnchor.localRotation = Quaternion.Euler(Mathf.Sin(clock * 1.3f) * 4f - ahead01 * 7f, 0f, Mathf.Sin(clock * 1.1f + 1f) * 3f);
                return;
            }
            if (state != stateHoist && anchorPlace == AnchorPlace.Whirling && anchorAge > 0.4f && state != stateHaul)
            {
                BringAnchorHome();
                return;
            }
            Vector3 root = hawse.position;
            float slack = 0.3f;
            switch (anchorPlace)
            {
                case AnchorPlace.Whirling:
                    float lift = DesertBossKit.Smooth(anchorAge / 0.7f);
                    float angle = anchorAge * (3f + 3.4f * lift);
                    Vector3 radial = transform.right * Mathf.Cos(angle) + forward * Mathf.Sin(angle);
                    Vector3 hub = root + Vector3.up * (1.5f + 4.2f * lift);
                    anchorSpot = hub + radial * (1.4f + 1.5f * lift);
                    Aim(anchorSpot, Vector3.Lerp(Vector3.down, radial - Vector3.up * 0.1f, lift));
                    root = Vector3.Lerp(root, hub, 0.35f);
                    slack = 0f;
                    break;
                case AnchorPlace.Flying:
                    float t = Mathf.Clamp01(anchorAge / Mathf.Max(0.05f, anchorFlight));
                    Vector3 before = anchorSpot;
                    anchorSpot = Vector3.Lerp(anchorFrom + Vector3.up * 3f, anchorTo + Vector3.up * anchorHead, t) + Vector3.up * (3.2f * t * (1f - t));
                    Vector3 course = anchorSpot - before;
                    Aim(anchorSpot, course.sqrMagnitude > 0.0001f ? course.normalized : (anchorTo - anchorFrom).normalized);
                    slack = 1.2f * (1f - t);
                    if (t >= 1f)
                    {
                        anchorPlace = AnchorPlace.Stuck;
                        anchorAge = 0f;
                        if (sea != null) sea.Kick(anchorTo, 3f, 9f, 0.9f);
                    }
                    break;
                case AnchorPlace.Stuck:
                    anchorSpot = anchorTo + Vector3.up * anchorHead;
                    Aim(anchorSpot, (Planar(anchorTo - anchorFrom).normalized * 0.55f + Vector3.down).normalized);
                    slack = 1.4f * Mathf.Clamp01(1f - anchorAge / 0.35f);
                    break;
                case AnchorPlace.Reeling:
                    Vector3 way = Planar(anchorFrom - anchorTo);
                    float gone = Mathf.Min(anchorAge * anchorPace, Mathf.Max(0f, way.magnitude - reelStop));
                    Vector3 spot = anchorTo + way.normalized * gone;
                    spot.y = GroundHeight(spot) + 1.15f + 0.12f * Mathf.Sin(anchorAge * 19f);
                    anchorSpot = spot;
                    Aim(spot, (-way.normalized + Vector3.down * 0.42f).normalized);
                    slack = 0.05f;
                    if (sea != null && Mathf.Repeat(anchorAge, 0.16f) < dt) sea.Kick(spot - way.normalized * 1.5f, 1.8f, 4.6f, 0.4f);
                    break;
                case AnchorPlace.Lost:
                    if (anchorAge > 2.6f)
                    {
                        BringAnchorHome();
                        return;
                    }
                    anchor.transform.position = anchorSpot + Vector3.down * (2.8f * DesertBossKit.Smooth((anchorAge - 0.8f) / 1.6f));
                    return;
            }
            if (BossFx.canRender) anchor.Stretch(root, anchorSpot, slack);
        }

        static Vector3 Planar(Vector3 way) => new Vector3(way.x, 0f, way.z);

        void Aim(Vector3 spot, Vector3 flukes)
        {
            Vector3 side = Vector3.Cross(flukes, Vector3.up);
            if (side.sqrMagnitude < 0.001f) side = transform.right;
            anchor.transform.SetPositionAndRotation(spot, Quaternion.LookRotation(Vector3.Cross(side.normalized, -flukes), -flukes));
        }

        void BringAnchorHome()
        {
            anchorPlace = AnchorPlace.Home;
            ShowAnchor(false);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BarrageRpc(Vector3[] from, Vector3[] way, float[] reach, byte rank, bool right)
        {
            if (from == null || way == null || reach == null) return;
            int side = right ? 1 : 0;
            gunRecoil[side] = 1f;
            gunOut[side] = 1f;
            kickPace += (right ? -1f : 1f) * 30f;
            if (!BossFx.canRender) return;
            Vector3 middle = Vector3.zero;
            float lift = (rank & 1) == 0 ? 2.1f : 4.4f;
            for (int i = 0; i < from.Length && i < way.Length && i < reach.Length; i++)
            {
                Vector3 muzzle = from[i] + way[i] * 1.6f + Vector3.up * lift;
                middle += muzzle / from.Length;
                BossFx.Spawn(FxOf(fxMuzzle), muzzle, Quaternion.LookRotation(way[i]), 1f);
                GameObject shown = Pools.Spawn(shotPrefab, muzzle, Quaternion.LookRotation(way[i]));
                GalleonShot shot = shown != null ? shown.GetComponent<GalleonShot>() : null;
                if (shot != null) shot.Launch(muzzle, from[i], way[i], reach[i], shotSpeed, i * 0.02f, sea);
            }
            for (int i = 0; i < 3; i++) BossFx.Sound(SfxId.GalleonCannon, middle + forward * (i * 4f - 4f), 1f, 0.85f + 0.12f * i, 230f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void AnchorThrowRpc(Vector3 from, Vector3 to, float flight)
        {
            anchorFrom = from;
            anchorTo = to;
            anchorFlight = flight;
            anchorAge = 0f;
            anchorPlace = AnchorPlace.Flying;
            ShowAnchor(true);
            if (!BossFx.canRender) return;
            BossFx.Sound(SfxId.GalleonChain, from, 1f, 1.15f, 120f);
            BossFx.Sound(SfxId.Whoosh, from, 1f, 0.5f, 120f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void AnchorReelRpc(float pace)
        {
            anchorPace = pace;
            anchorAge = 0f;
            anchorPlace = AnchorPlace.Reeling;
            if (BossFx.canRender) BossFx.Sound(SfxId.GalleonChain, anchorTo, 1f, 0.9f, 120f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void AnchorHomeRpc()
        {
            if (anchorPlace != AnchorPlace.Lost) BringAnchorHome();
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void AnchorSnapRpc(Vector3 point)
        {
            anchorPlace = AnchorPlace.Lost;
            anchorAge = 0f;
            if (anchor != null) anchor.Coil();
            if (!BossFx.canRender) return;
            BossFx.Spawn(FxOf(fxSpirit), point, Quaternion.identity, 1.3f);
            BossFx.Sound(SfxId.GalleonChain, point, 1f, 1.5f, 140f);
            BossFx.Sound(SfxId.ParryClang, point, 1f, 0.6f, 140f);
            GameEvents.Notify("A corrente arrebentou!", spiritColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void AnchorHitRpc(Vector3 point)
        {
            BossFx.Sound(SfxId.ParryClang, point, 0.45f, Random.Range(0.9f, 1.1f), 60f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void HookedRpc(ulong clientId)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.OwnerClientId != clientId) return;
            GameEvents.Notify("A âncora te fisgou! Atire nela para arrebentar a corrente!", new Color(1f, 0.55f, 0.3f, 1f));
            if (local.cameraRig != null) local.cameraRig.AddShake(0.5f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BoardRpc(Vector3[] from, Vector3 way, float windup, float beat, float swing)
        {
            if (from == null || !BossFx.canRender) return;
            for (int i = 0; i < from.Length; i++)
            {
                GameObject shown = Pools.Spawn(raiderPrefab, from[i] + Vector3.up * 4f, Quaternion.LookRotation(way));
                GalleonRaider raider = shown != null ? shown.GetComponent<GalleonRaider>() : null;
                if (raider != null) raider.Board(from[i], way, windup + i * beat, swing);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void TollRpc(Vector3 middle)
        {
            bellPace += bellPace >= 0f ? 260f : -260f;
            if (!BossFx.canRender) return;
            BossFx.Sound(SfxId.GalleonBell, middle, 1f, 0.92f, 230f);
            BossFx.Spawn(FxOf(fxSpirit), middle + Vector3.up * 4f, Quaternion.identity, 1.2f);
            BossFx.Shake(middle, 45f, 0.25f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void FuryRpc()
        {
            if (!BossFx.canRender || ship == null) return;
            BossFx.Spawn(FxOf(fxFury), ship.position + Vector3.up * 12f, Quaternion.identity, 2.4f);
            BossFx.Spawn(FxOf(fxFury), ship.position + forward * 7f + Vector3.up * 9f, Quaternion.identity, 1.7f);
            GameEvents.Notify("O Galeão vai virar! Saia do lado que ele inclinar.", spiritColor);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WaveRpc(Vector3 point, float radius, float force)
        {
            if (sea != null) sea.Kick(point, radius, force, 0.9f);
        }
    }
}
