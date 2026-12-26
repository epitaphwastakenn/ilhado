using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class ReiOco
    {
        struct Foot
        {
            public Vector3 point;
            public Vector3 from;
            public Vector3 shown;
            public float yaw;
            public float fromYaw;
            public float shownYaw;
            public float swing;
            public bool planted;
        }

        public const int boneHips = 0;
        public const int boneChest = 1;
        public const int boneHelm = 2;
        public const int boneCrown = 3;
        public const int boneShoulder = 4;
        public const int boneUpper = 6;
        public const int boneLower = 8;
        public const int boneHand = 10;
        public const int boneSword = 12;
        public const int boneFoot = 13;
        public const int boneThigh = 15;
        public const int boneShin = 17;
        public const int boneCount = 19;
        const int trackCount = 15;
        const float thighLength = 2.1f;
        const float shinLength = 2.2f;
        const float walkDuty = 0.6f;
        const float guardDelay = 1.6f;

        static readonly string[] trackNames = { "Quadril", "Peito", "Elmo", "Coroa", "OmbroE", "OmbroD", "BracoE", "BracoD", "AntebracoE", "AntebracoD", "MaoE", "MaoD", "Espada", "PeE", "PeD", "CanalLuz", "CanalMao" };
        static readonly string[] clipNames = { "pronto", "anda", "lanca_arma", "lanca", "apanha", "atingido", "decreto_arma", "decreto", "decreto_fim", "corrente_arma", "corrente_joga", "corrente_puxa", "joelhos_arma", "joelhos", "joelhos_fim", "golpe_arma", "golpe", "rugido", "cai", "ajoelha", "ajoelha", "levanta", "cheio" };

        public TextAsset clipData;
        public Transform[] bones = new Transform[0];
        public Transform[] fingers = new Transform[0];
        public Transform[] strips = new Transform[0];
        public Transform shackle;
        public Transform captiveSeat;
        public GameObject[] solidParts = new GameObject[0];
        public GameObject[] plateParts = new GameObject[0];
        public GameObject heartPart;

        readonly Vector3[] spot = new Vector3[boneCount];
        readonly Quaternion[] turn = new Quaternion[boneCount];
        readonly Vector3[] lastSpot = new Vector3[boneCount];
        readonly Quaternion[] lastTurn = new Quaternion[boneCount];
        readonly Vector3[] heldSpot = new Vector3[boneCount];
        readonly Quaternion[] heldTurn = new Quaternion[boneCount];
        readonly Vector3[] worldSpot = new Vector3[boneCount];
        readonly Quaternion[] worldTurn = new Quaternion[boneCount];
        readonly Vector3[] shake = new Vector3[boneCount];
        readonly Vector3[] shakeSpeed = new Vector3[boneCount];
        readonly Foot[] feet = new Foot[2];
        readonly float[] courtCurl = new float[2];
        AlienClips clips;
        AlienClips.Clip[] acts;
        AlienClips.Clip guardClip;
        AlienClips.Clip waitClip;
        AlienClips.Clip holdClip;
        AlienClips.Clip dieClip;
        AlienClips.Clip shownClip;
        int[] trackMap;
        bool awakened;
        bool solidShown = true;
        bool heartShown;
        int shownState = -1;
        bool shownGuard;
        float actClock;
        float loneClock;
        float blendAge;
        float blendSeconds = 0.2f;
        int markIndex;
        float walkPhase;
        float lightFlame = 1f;
        float lightLoose;
        float lightEmber = 1f;
        float curlLeft;
        float curlRight = 1f;
        float swordHeld = 1f;
        Vector3 heldLight;
        Vector3 heldHand;
        Vector2 lookAngles;
        float hipsShift;
        Vector3 crownAt;
        Vector3 crownSpeed;
        bool crownKnown;
        Vector3 stripSwing;
        Vector3 stripSpeed;
        Vector3 shackleSwing;
        Vector3 shackleSpeed;
        Vector3 lastHips;
        bool wasDead;

        bool isDead => animState.Value == animDead;

        void WakeBody()
        {
            if (awakened) return;
            awakened = true;
            for (int i = 0; i < boneCount; i++) heldTurn[i] = lastTurn[i] = turn[i] = worldTurn[i] = Quaternion.identity;
            UseClips(AlienClips.Of(clipData));
            WakePieces();
            WakeShow();
        }

        public void OverrideClips(byte[] data)
        {
            WakeBody();
            UseClips(AlienClips.From(data));
            shownState = -1;
        }

        void UseClips(AlienClips made)
        {
            clips = made;
            if (made == null) return;
            trackMap = new int[trackNames.Length];
            for (int i = 0; i < trackNames.Length; i++) trackMap[i] = System.Array.IndexOf(made.bones, trackNames[i]);
            acts = new AlienClips.Clip[clipNames.Length];
            for (int i = 0; i < clipNames.Length; i++) acts[i] = made.Find(clipNames[i]);
            guardClip = made.Find("guarda");
            waitClip = made.Find("espera");
            holdClip = made.Find("decreto_segura");
            dieClip = made.Find("morre");
        }

        public float ClipSeconds(HollowAct value)
        {
            WakeBody();
            AlienClips.Clip clip = acts != null && (int)value < acts.Length ? acts[(int)value] : null;
            return clip != null ? clip.seconds : 1f;
        }

        bool IsLegPart(Collider part)
        {
            Transform owner = part.transform.parent;
            for (int i = 0; i < bones.Length; i++)
            {
                if (bones[i] == owner) return i == boneHips || i >= boneFoot;
            }
            return false;
        }

        protected override void AnimateIntro(float progress)
        {
        }

        protected override void AnimateDeath(float progress)
        {
        }

        protected override void ClientAnimate(float dt)
        {
            WakeBody();
            if (clips == null || bones.Length < boneCount) return;
            if (rig != null)
            {
                rig.localPosition = Vector3.zero;
                rig.localRotation = Quaternion.identity;
                rig.localScale = Vector3.one;
            }
            bool dead = isDead;
            if (dead && !wasDead) BeginDeath();
            wasDead = dead;
            TrackAct(dt, dead);
            Sample(dt);
            if (!apart) LookAround(dt, dead);
            PlantBody(dt, dead);
            TickMarks();
            for (int i = 0; i < boneCount; i++)
            {
                lastSpot[i] = spot[i];
                lastTurn[i] = turn[i];
            }
            Rattle(dt);
            FloatCrown(dt);
            for (int i = 0; i < boneCount; i++)
            {
                worldSpot[i] = transform.TransformPoint(spot[i]);
                worldTurn[i] = transform.rotation * turn[i];
            }
            PlacePieces(dt, dead);
            FlySword(dt);
            for (int i = 0; i < boneCount; i++)
            {
                if (bones[i] != null) bones[i].SetPositionAndRotation(worldSpot[i], worldTurn[i]);
            }
            CurlFingers();
            HangCloth(dt);
            SwapParts(dead);
            TickShow(dt, dead);
            AimWeakSpot();
            HoldCaptive();
        }

        void TrackAct(float dt, bool dead)
        {
            int state = dead ? 255 : animState.Value;
            loneClock = hasTarget || state != animIdle ? 0f : loneClock + dt;
            bool guard = !dead && state == animIdle && (isIntro || loneClock > guardDelay);
            if (state != shownState || guard != shownGuard)
            {
                for (int i = 0; i < boneCount; i++)
                {
                    heldSpot[i] = lastSpot[i];
                    heldTurn[i] = lastTurn[i];
                }
                heldLight = new Vector3(lightFlame, lightLoose, lightEmber);
                heldHand = new Vector3(curlLeft, curlRight, swordHeld);
                blendSeconds = shownState < 0 ? 0f : FadeInto(state, guard);
                blendAge = 0f;
                actClock = 0f;
                markIndex = 0;
                shownState = state;
                shownGuard = guard;
                if (shownState >= 0 && !dead && !guard) OnAct((HollowAct)state);
                shownClip = dead ? dieClip : guard ? guardClip : acts[Mathf.Clamp(state, 0, acts.Length - 1)];
            }
            blendAge += dt;
            float pace = dead ? 1f : Mathf.Clamp(tempo.Value, 0.3f, 4f);
            actClock += dt * pace;
            if (state == animMove && !dead)
            {
                float speed = new Vector2(velocity.x, velocity.z).magnitude;
                float ahead = Vector3.Dot(velocity, transform.forward) >= -0.2f ? 1f : -1f;
                float length = shownClip != null && shownClip.stride > 0.1f ? shownClip.stride : 6.6f;
                walkPhase = Mathf.Repeat(walkPhase + ahead * Mathf.Max(speed, 0.6f) * dt / length, 1f);
            }
            else walkPhase = 0.1f;
        }

        static float FadeInto(int state, bool guard)
        {
            if (guard) return 0.9f;
            switch ((HollowAct)state)
            {
                case HollowAct.Idle: return 0.45f;
                case HollowAct.Walk: return 0.4f;
                case HollowAct.Throw:
                case HollowAct.Kneel:
                case HollowAct.Slam:
                case HollowAct.Decree:
                case HollowAct.ChainCast: return 0.05f;
                case HollowAct.Catch:
                case HollowAct.Struck: return 0.09f;
                case HollowAct.Collapse: return 0.12f;
                case HollowAct.Full:
                case HollowAct.Mend:
                case HollowAct.Court: return 0.3f;
                default: return 0.24f;
            }
        }

        void Sample(float dt)
        {
            AlienClips.Clip clip = shownClip;
            if (clip == null) return;
            float time = actClock;
            if (shownState == animMove) time = walkPhase * clip.seconds;
            else if (!clip.loop && time > clip.seconds)
            {
                AlienClips.Clip next = shownState == (int)HollowAct.Throw ? waitClip : shownState == (int)HollowAct.Decree ? holdClip : null;
                time -= clip.seconds;
                if (next != null) clip = next;
                else time = clip.seconds;
            }
            float place = clip.loop ? Mathf.Repeat(time / clip.seconds, 1f) : Mathf.Clamp01(time / clip.seconds);
            place *= clip.frames - 1;
            int a = Mathf.Clamp((int)place, 0, clip.frames - 1);
            int c = Mathf.Min(a + 1, clip.frames - 1);
            float t = place - a;
            float blend = blendSeconds > 0f ? Mathf.SmoothStep(0f, 1f, blendAge / blendSeconds) : 1f;
            for (int i = 0; i < trackCount; i++)
            {
                int track = trackMap[i];
                Vector3 point = Vector3.LerpUnclamped(clip.moves[track][a], clip.moves[track][c], t);
                Quaternion way = Quaternion.SlerpUnclamped(clip.turns[track][a], clip.turns[track][c], t);
                spot[i] = blend < 1f ? Vector3.Lerp(heldSpot[i], point, blend) : point;
                turn[i] = blend < 1f ? Quaternion.Slerp(heldTurn[i], way, blend) : way;
            }
            Vector3 light = Vector3.Lerp(clip.moves[trackMap[trackCount]][a], clip.moves[trackMap[trackCount]][c], t);
            Vector3 hand = Vector3.Lerp(clip.moves[trackMap[trackCount + 1]][a], clip.moves[trackMap[trackCount + 1]][c], t);
            light = Vector3.Lerp(heldLight, light, blend);
            hand = Vector3.Lerp(heldHand, hand, blend);
            lightFlame = light.x;
            lightLoose = light.y;
            lightEmber = light.z;
            curlLeft = hand.x;
            curlRight = hand.y;
            swordHeld = hand.z;
        }

        void TickMarks()
        {
            AlienClips.Clip clip = shownClip;
            if (clip == null || clip.marks == null || clip.marks.Length == 0) return;
            if (shownState == animMove) return;
            while (markIndex < clip.marks.Length && actClock >= clip.marks[markIndex].time) OnMark(clip.marks[markIndex++].name);
        }

        float LookWeight(bool dead)
        {
            if (dead || isIntro) return 0f;
            switch ((HollowAct)shownState)
            {
                case HollowAct.Idle:
                case HollowAct.Walk: return 0.9f;
                case HollowAct.ThrowWindup:
                case HollowAct.ChainWindup:
                case HollowAct.KneelWindup:
                case HollowAct.Decree:
                case HollowAct.ChainCast:
                case HollowAct.SlamWindup: return 0.7f;
                case HollowAct.Throw: return actClock > 0.8f ? 0.6f : 0.1f;
                default: return 0f;
            }
        }

        void LookAround(float dt, bool dead)
        {
            PlayerAgent focus = target;
            Vector2 wanted = Vector2.zero;
            float weight = focus != null ? LookWeight(dead) : 0f;
            if (weight > 0f)
            {
                Vector3 local = transform.InverseTransformPoint(focus.transform.position + Vector3.up * 1.5f) - (spot[boneHelm] + turn[boneHelm] * new Vector3(0f, 0.9f, 0f));
                Vector3 facing = turn[boneHelm] * Vector3.forward;
                float yaw = Mathf.DeltaAngle(Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg, Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg);
                float level = new Vector2(local.x, local.z).magnitude;
                float pitch = Mathf.Atan2(facing.y, new Vector2(facing.x, facing.z).magnitude) * Mathf.Rad2Deg - Mathf.Atan2(local.y, Mathf.Max(2f, level)) * Mathf.Rad2Deg;
                wanted = new Vector2(Mathf.Clamp(pitch, -22f, 34f), Mathf.Clamp(yaw, -58f, 58f)) * weight;
            }
            lookAngles = Vector2.Lerp(lookAngles, wanted, 1f - Mathf.Exp(-5.5f * dt));
            Quaternion before = turn[boneHelm];
            Vector3 right = Vector3.Cross(Vector3.up, before * Vector3.forward).normalized;
            if (right.sqrMagnitude < 0.5f) right = Vector3.right;
            Quaternion after = Quaternion.AngleAxis(lookAngles.y, Vector3.up) * Quaternion.AngleAxis(lookAngles.x, right) * before;
            Quaternion undo = Quaternion.Inverse(before);
            turn[boneHelm] = after;
            spot[boneCrown] = spot[boneHelm] + after * (undo * (spot[boneCrown] - spot[boneHelm]));
            turn[boneCrown] = after * (undo * turn[boneCrown]);
        }

        void PlantBody(float dt, bool dead)
        {
            bool loose = apart || isAirborne || isIntro;
            bool walking = shownState == animMove && !dead;
            float low = 0f;
            for (int i = 0; i < 2; i++)
            {
                int bone = boneFoot + i;
                Vector3 ankle = spot[bone];
                Vector3 facing = turn[bone] * Vector3.forward;
                Vector3 flat = new Vector3(facing.x, 0f, facing.z);
                if (flat.sqrMagnitude < 0.01f) flat = turn[bone] * Vector3.up;
                float clipYaw = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
                Vector3 goal = transform.TransformPoint(new Vector3(ankle.x, 0f, ankle.z));
                float goalYaw = transform.eulerAngles.y + clipYaw;
                float arc = 0f;
                ref Foot foot = ref feet[i];
                if (loose || !foot.planted)
                {
                    foot.planted = !loose;
                    foot.point = foot.shown = goal;
                    foot.yaw = foot.shownYaw = goalYaw;
                    foot.swing = 1f;
                }
                else if (walking) StrideFoot(ref foot, i, ankle, goalYaw);
                else arc = StepFoot(ref foot, feet[1 - i].swing < 1f, goal, goalYaw, dt);
                Vector3 local = transform.InverseTransformPoint(foot.shown);
                float slope = loose || dead ? 0f : FootSlope(i, foot.shown, 1.4f);
                low = i == 0 ? slope : Mathf.Min(low, slope);
                spot[bone] = new Vector3(local.x, ankle.y + slope + arc, local.z);
                turn[bone] = Quaternion.AngleAxis(Mathf.DeltaAngle(clipYaw, foot.shownYaw - transform.eulerAngles.y), Vector3.up) * turn[bone];
            }
            hipsShift = Mathf.Lerp(hipsShift, loose ? 0f : Mathf.Clamp(low, -1.4f, 0.7f), 1f - Mathf.Exp(-9f * dt));
            for (int i = 0; i < boneFoot; i++) spot[i] += Vector3.up * hipsShift;
            for (int i = 0; i < 2; i++) SolveLeg(i);
        }

        void StrideFoot(ref Foot foot, int index, Vector3 ankle, float goalYaw)
        {
            float phase = Mathf.Repeat(walkPhase + index * 0.5f, 1f);
            if (phase < walkDuty)
            {
                if (foot.swing < 1f)
                {
                    foot.swing = 1f;
                    foot.point = foot.shown;
                    foot.yaw = foot.shownYaw;
                    Footfall(foot.point, 1f);
                }
                foot.shown = foot.point;
                foot.shownYaw = foot.yaw;
                return;
            }
            if (foot.swing >= 1f)
            {
                foot.from = foot.shown;
                foot.fromYaw = foot.shownYaw;
            }
            float k = (phase - walkDuty) / (1f - walkDuty);
            foot.swing = Mathf.Min(0.999f, k);
            float length = shownClip != null && shownClip.stride > 0.1f ? shownClip.stride : 6.6f;
            Vector3 landing = transform.TransformPoint(new Vector3(ankle.x, 0f, length * walkDuty * 0.5f - 0.1f));
            foot.shown = Vector3.Lerp(foot.from, landing, Mathf.SmoothStep(0f, 1f, k));
            foot.shownYaw = Mathf.LerpAngle(foot.fromYaw, goalYaw, k);
        }

        float StepFoot(ref Foot foot, bool otherBusy, Vector3 goal, float goalYaw, float dt)
        {
            if (foot.swing >= 1f)
            {
                float gap = PlanarDistance(foot.point, goal);
                float twist = Mathf.Abs(Mathf.DeltaAngle(foot.yaw, goalYaw));
                if ((gap > 0.5f || twist > 24f) && (!otherBusy || gap > 1.5f))
                {
                    foot.swing = 0f;
                    foot.from = foot.point;
                    foot.fromYaw = foot.yaw;
                }
                else
                {
                    foot.shown = foot.point;
                    foot.shownYaw = foot.yaw;
                    return 0f;
                }
            }
            float far = PlanarDistance(foot.from, goal);
            foot.swing = Mathf.Min(1f, foot.swing + dt / Mathf.Lerp(0.22f, 0.36f, far / 3f));
            float eased = Mathf.SmoothStep(0f, 1f, foot.swing);
            foot.shown = Vector3.Lerp(foot.from, goal, eased);
            foot.shownYaw = Mathf.LerpAngle(foot.fromYaw, goalYaw, eased);
            if (foot.swing < 1f) return Mathf.Sin(foot.swing * Mathf.PI) * Mathf.Min(0.6f, 0.22f + far * 0.14f);
            foot.point = foot.shown;
            foot.yaw = foot.shownYaw;
            Footfall(foot.point, Mathf.Clamp01(0.3f + far * 0.25f));
            return 0f;
        }

        void SolveLeg(int side)
        {
            float mirror = side == 0 ? -1f : 1f;
            Vector3 joint = spot[boneHips] + turn[boneHips] * new Vector3(mirror, -0.3f, 0f);
            Vector3 ankle = spot[boneFoot + side];
            Vector3 toe = turn[boneFoot + side] * Vector3.forward;
            toe.y = 0f;
            if (toe.sqrMagnitude < 0.05f) toe = turn[boneFoot + side] * Vector3.up;
            Vector3 pole = toe.normalized + Vector3.Cross(Vector3.up, toe.normalized) * (0.12f * mirror);
            Vector3 way = ankle - joint;
            float distance = Mathf.Max(0.01f, way.magnitude);
            way /= distance;
            float stretch = Mathf.Max(1f, distance / ((thighLength + shinLength) * 0.985f));
            float a = thighLength * stretch;
            float c = shinLength * stretch;
            float along = (a * a - c * c + distance * distance) / (2f * distance);
            float high = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
            Vector3 front = pole - way * Vector3.Dot(pole, way);
            front = front.sqrMagnitude > 0.0001f ? front.normalized : Vector3.forward;
            Vector3 knee = joint + way * along + front * high;
            spot[boneThigh + side] = joint;
            turn[boneThigh + side] = Limb(joint - knee, front);
            spot[boneShin + side] = knee;
            turn[boneShin + side] = Limb(knee - ankle, front);
        }

        static Quaternion Limb(Vector3 up, Vector3 front)
        {
            up.Normalize();
            front -= up * Vector3.Dot(front, up);
            return front.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(front.normalized, up) : Quaternion.FromToRotation(Vector3.up, up);
        }

        public void Jolt(float strength)
        {
            Vector3 middle = spot[boneChest] + Vector3.up * 0.6f;
            for (int i = 0; i < boneCount; i++)
            {
                Vector3 way = spot[i] - middle;
                way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.up;
                float grain = Mathf.Abs(Mathf.Sin(i * 12.9f + 1.3f));
                shakeSpeed[i] += (way * (1.5f + 2.2f * grain) + new Vector3(Mathf.Sin(i * 7.1f), Mathf.Cos(i * 3.7f), Mathf.Sin(i * 5.3f)) * 0.7f) * strength;
            }
        }

        void Rattle(float dt)
        {
            Vector3 middle = spot[boneChest] + Vector3.up * 0.6f;
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.012f), 1, 6);
            float h = Mathf.Min(dt, 0.07f) / steps;
            float amount = lightLoose * 0.13f;
            for (int i = 0; i < boneCount; i++)
            {
                if (i == boneSword) continue;
                Vector3 way = spot[i] - middle;
                way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.up;
                Vector3 goal = way * amount;
                for (int k = 0; k < steps; k++)
                {
                    shakeSpeed[i] += ((goal - shake[i]) * 430f - shakeSpeed[i] * 13f) * h;
                    shake[i] += shakeSpeed[i] * h;
                }
                shake[i] = Vector3.ClampMagnitude(shake[i], 0.7f);
                spot[i] += shake[i];
                turn[i] = turn[i] * Quaternion.Euler(shake[i].z * 7f, 0f, -shake[i].x * 7f);
            }
        }

        void FloatCrown(float dt)
        {
            Vector3 goal = transform.TransformPoint(spot[boneCrown]);
            if (!crownKnown || (crownAt - goal).sqrMagnitude > 25f || dt <= 0f)
            {
                crownKnown = true;
                crownAt = goal;
                crownSpeed = Vector3.zero;
            }
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.012f), 1, 6);
            float h = Mathf.Min(dt, 0.07f) / steps;
            for (int k = 0; k < steps; k++)
            {
                crownSpeed += ((goal - crownAt) * 190f - crownSpeed * 13f) * h;
                crownAt += crownSpeed * h;
            }
            Vector3 lag = Vector3.ClampMagnitude(transform.InverseTransformVector(crownAt - goal), 0.75f);
            spot[boneCrown] += lag;
            turn[boneCrown] = Quaternion.Euler(lag.z * 26f, 0f, -lag.x * 26f) * turn[boneCrown];
        }

        void CurlFingers()
        {
            if (fingers.Length < 6) return;
            for (int i = 0; i < 2; i++)
            {
                courtCurl[i] = Mathf.Lerp(courtCurl[i], HandCurl(i, i == 0 ? curlLeft : curlRight), courtBlend > 0f ? 0.2f : 1f);
                float curl = courtCurl[i];
                float mirror = i == 0 ? -1f : 1f;
                fingers[i * 3].localRotation = Quaternion.Euler(-76f * curl, 0f, 0f);
                fingers[i * 3 + 1].localRotation = Quaternion.Euler(-82f * curl, 0f, 0f);
                fingers[i * 3 + 2].localRotation = Quaternion.Euler(-40f * curl, -mirror * 52f * curl, 0f);
            }
        }

        void HangCloth(float dt)
        {
            Vector3 hips = worldSpot[boneHips];
            Vector3 speed = dt > 0f ? (hips - lastHips) / dt : Vector3.zero;
            lastHips = hips;
            if (speed.sqrMagnitude > 900f) speed = Vector3.zero;
            Quaternion undo = Quaternion.Inverse(worldTurn[boneHips]);
            Vector3 down = undo * Vector3.down;
            Vector3 drag = undo * speed;
            Vector3 goal = new Vector3(Mathf.Atan2(down.z, -down.y) * Mathf.Rad2Deg - drag.z * 3.2f, 0f, Mathf.Atan2(down.x, -down.y) * Mathf.Rad2Deg - drag.x * 3.2f);
            goal.x = Mathf.Clamp(goal.x, -12f, 75f);
            goal.z = Mathf.Clamp(goal.z, -45f, 45f);
            Spring(ref stripSwing, ref stripSpeed, goal, 60f, 6.5f, dt);
            for (int i = 0; i < strips.Length; i++)
            {
                if (strips[i] == null) continue;
                float share = i == 0 ? 0.8f : 0.16f;
                float ripple = Mathf.Sin(clock * 2.1f - i * 0.9f) * (1.2f + i);
                strips[i].localRotation = Quaternion.Euler(-stripSwing.x * share - ripple, 0f, stripSwing.z * share);
            }
            if (shackle == null) return;
            Vector3 pull = Vector3.down * 9f - speed * 0.55f;
            Vector3 local = Quaternion.Inverse(worldTurn[boneLower]) * pull;
            Vector3 lean = new Vector3(Mathf.Atan2(local.z, -local.y) * Mathf.Rad2Deg, 0f, Mathf.Atan2(local.x, -local.y) * Mathf.Rad2Deg);
            Spring(ref shackleSwing, ref shackleSpeed, new Vector3(Mathf.Clamp(lean.x, -150f, 150f), 0f, Mathf.Clamp(lean.z, -150f, 150f)), 46f, 3.2f, dt);
            shackle.localRotation = Quaternion.Euler(-shackleSwing.x, 0f, shackleSwing.z);
        }

        static void Spring(ref Vector3 value, ref Vector3 speed, Vector3 goal, float stiffness, float damping, float dt)
        {
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt / 0.016f), 1, 5);
            float h = Mathf.Min(dt, 0.08f) / steps;
            for (int k = 0; k < steps; k++)
            {
                speed += ((goal - value) * stiffness - speed * damping) * h;
                value += speed * h;
            }
        }

        void SwapParts(bool dead)
        {
            if (dead) return;
            bool solid = shownState != (int)HollowAct.Court;
            if (solid != solidShown)
            {
                solidShown = solid;
                for (int i = 0; i < solidParts.Length; i++) solidParts[i].SetActive(solid);
                for (int i = 0; i < plateParts.Length; i++) plateParts[i].SetActive(!solid);
            }
            bool heart = captive.Value != DamageInfo.noClient;
            if (heart == heartShown || heartPart == null) return;
            heartShown = heart;
            heartPart.SetActive(heart);
        }

        bool handOpen => shownState == (int)HollowAct.Throw && actClock > 0.62f;

        void AimWeakSpot()
        {
            Vector3 point = handOpen ? worldSpot[boneHand + 1] + worldTurn[boneHand + 1] * new Vector3(0f, -0.75f, 0.1f) : worldSpot[boneHelm] + worldTurn[boneHelm] * new Vector3(0f, 0.95f, 0.12f);
            headCenter = transform.InverseTransformPoint(point);
            headRadius = handOpen ? 1.05f : 1.2f;
        }

        void HoldCaptive()
        {
            if (captive.Value == DamageInfo.noClient) return;
            PlayerAgent worn = Game.FindPlayer(captive.Value);
            if (worn == null || worn.motor == null || worn.motor.isSeated) return;
            if (worn == Game.localPlayer) worn.motor.PoseGrip();
            else if (worn.isAlive && captiveSeat != null) worn.transform.position = captiveSeat.position;
        }
    }
}
