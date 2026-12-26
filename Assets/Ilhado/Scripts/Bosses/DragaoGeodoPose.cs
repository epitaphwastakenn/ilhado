using UnityEngine;

namespace Ilhado
{
    public partial class DragaoGeodo
    {
        const float introHang = 0.14f;
        const float introBrake = 0.5f;
        const float introTouch = 0.66f;
        const float introRoar = 0.72f;
        const float deathTurn = 0.9f;
        const float deathStill = 2.7f;
        const float deathBreak = 3.4f;

        public DragonRig bodyRig;

        DragonAct shownAct;
        bool hasShownAct;
        float actClock;
        float beatPhase;
        float turnRate;
        Vector3 lastForward;
        Vector3 smoothPush;
        Vector3 lastVelocity;
        Vector3 focusPoint;
        float introDrop;
        bool introLanded;
        bool introRoared;
        bool introBraked;
        float deathClock;
        bool deathBroken;
        float dryLanding;
        float tiredSide = 1f;

        Transform space => bodyRig.frame;
        float roarOpen => Mathf.Clamp01(roarBlend * 1.6f);

        protected override void OnBossSpawned()
        {
            lastForward = transform.forward;
            bodyRig.Prepare();
            bodyRig.stepped = OnStep;
            focusPoint = transform.position + forward * 18f + Vector3.up;
            PrepareEffects();
            if (!isIntro || rig == null) return;
            PlayArrival();
            rig.localPosition = Vector3.up * introDrop;
            bodyRig.grounded = false;
            IntroPose(0f, out DragonPose pose);
            bodyRig.Drive(pose, 0.0001f);
        }

        protected override void PlayArrival()
        {
            introDrop = Mathf.Min(52f, Roof(transform.position) - GroundHeight(transform.position) - 12f);
        }

        protected override bool ShapesFootprint(Collider part) => bodyRig == null || part.name == footprintName;

        public const string footprintName = "Pisada";

        protected override void AnimateIntro(float progress)
        {
            if (rig == null) return;
            if (introDrop <= 0f) introDrop = 46f;
            float height;
            if (progress < introHang) height = introDrop;
            else if (progress < introBrake)
            {
                float t = Mathf.InverseLerp(introHang, introBrake, progress);
                height = Mathf.Lerp(introDrop, 8.5f, t * t);
            }
            else
            {
                float t = Mathf.InverseLerp(introBrake, introTouch, progress);
                height = Mathf.Lerp(8.5f, 0f, t * t * (1.6f - 0.6f * t));
            }
            rig.localPosition = Vector3.up * height;
            rig.localRotation = Quaternion.identity;
            if (!introBraked && progress >= introBrake)
            {
                introBraked = true;
                TundraBossKit.Sound(SfxId.DragonWing, transform.position + Vector3.up * 9f, 1f, 0.6f);
                LocalFx(fxGust, Ground(transform.position), 3f);
                bodyRig.RestartFlap(1.5f);
                SweepWings(2.4f);
            }
            if (!introLanded && progress >= introTouch)
            {
                introLanded = true;
                Vector3 ground = Ground(transform.position);
                LocalFx(fxSlam, ground, 3f);
                LocalFx(fxErupt, ground, 2f);
                Bloom(ground, 6.4f, 14, 0.75f);
                TundraBossKit.Sound(SfxId.BossSlam, ground, 1f, 0.6f);
                BossFx.Shake(ground, 90f, 0.9f);
                bodyRig.Jolt(Vector3.down * 9f, Vector3.right * 40f, Vector3.down * 12f);
            }
            if (introRoared || progress < introRoar) return;
            introRoared = true;
            Vector3 head = transform.position + Vector3.up * 12f;
            BossFx library = BossFx.instance;
            TundraBossKit.Sound(SfxId.DragonRoar, head, 1f, 1f);
            BossFx.Shake(transform.position, 80f, 0.6f);
            if (library != null) BossFx.Spawn(library.roar, transform.position + Vector3.up * 0.3f, Quaternion.identity, 3f);
            SweepWings(3f);
        }

        protected override void AnimateDeath(float progress)
        {
            if (rig == null) return;
            rig.localPosition = Vector3.MoveTowards(rig.localPosition, Vector3.zero, Time.deltaTime * 30f);
            rig.localRotation = Quaternion.identity;
            rig.localScale = Vector3.one;
        }

        protected override void ClientAnimate(float dt)
        {
            if (bodyRig == null || dt <= 0f) return;
            bool dead = animState.Value == animDead;
            DragonAct act = dead ? DragonAct.Crash : (DragonAct)animState.Value;
            if (!hasShownAct || act != shownAct)
            {
                if (hasShownAct && !dead) OnActStarted(act);
                shownAct = act;
                hasShownAct = true;
                actClock = 0f;
            }
            actClock += dt;
            float yawStep = Vector3.SignedAngle(lastForward, transform.forward, Vector3.up) / dt;
            lastForward = transform.forward;
            turnRate = Mathf.Lerp(turnRate, Mathf.Clamp(yawStep, -160f, 160f), 1f - Mathf.Exp(-6f * dt));
            Vector3 pushNow = (velocity - lastVelocity) / dt;
            lastVelocity = velocity;
            smoothPush = Vector3.Lerp(smoothPush, Vector3.ClampMagnitude(pushNow, 40f), 1f - Mathf.Exp(-5f * dt));
            PlayerAgent prey = target;
            Vector3 wanted = prey != null ? prey.transform.position + Vector3.up * 1.2f : transform.position + forward * 20f + Vector3.up * 3f;
            focusPoint = Vector3.Lerp(focusPoint, wanted, 1f - Mathf.Exp(-6f * dt));
            float anger = Mathf.Lerp(1f, 1.55f, 1f - health01) * (inPhaseTwo ? 1.2f : 1f);
            beatPhase += dt * (act == DragonAct.Tired || act == DragonAct.Downed ? 5.6f : 2.7f) * anger;
            DragonPose pose;
            if (dead)
            {
                DeathPose(out pose, dt);
                if (deathBroken)
                {
                    TickEffects(act, dt);
                    return;
                }
                float still = 1f - Mathf.Clamp01((deathClock - deathTurn) / (deathStill - deathTurn));
                bodyRig.Drive(pose, dt * Mathf.Max(0.001f, still * still));
                TickEffects(act, dt);
                return;
            }
            bool afoot = act < DragonAct.TakeOff || act >= DragonAct.Tired && act <= DragonAct.Roar && act != DragonAct.Crash && act != DragonAct.Cling && act != DragonAct.Sing || act == DragonAct.TakeOff;
            bodyRig.grounded = afoot && !isIntro || isIntro && introLanded;
            bodyRig.travel = bodyRig.grounded && !isIntro ? velocity : Vector3.zero;
            if (isIntro) IntroPose(introProgress, out pose);
            else Compose(act, out pose);
            if (bodyRig.grounded && !isIntro) Growl(ref pose);
            bodyRig.Drive(pose, dt);
            TrackHeart(act);
            TickEffects(act, dt);
        }

        void TrackHeart(DragonAct act)
        {
            if (act == DragonAct.Cling || act == DragonAct.Sing)
            {
                headCenter = new Vector3(0f, -60f, 0f);
                return;
            }
            headCenter = transform.InverseTransformPoint(bodyRig.BonePoint(DragonRig.chest, bodyRig.heartPoint));
        }

        void Growl(ref DragonPose pose)
        {
            float open = roarOpen;
            if (open <= 0.01f) return;
            pose.jaw = Mathf.Max(pose.jaw, 46f * open);
            pose.head = Vector3.Lerp(pose.head, new Vector3(Mathf.Sin(clock * 9f) * 0.3f, 12.4f + pose.body.y, 7.4f), open * 0.8f);
            pose.look = Vector3.Slerp(pose.look, new Vector3(0f, 0.4f, 1f).normalized, open * 0.8f);
            pose.ribs = Mathf.Max(pose.ribs, 44f * open);
            pose.wing = DragonWing.Perch;
        }

        static DragonPose Standing()
        {
            return new DragonPose { body = new Vector3(0f, -0.55f, 0f), head = new Vector3(0f, 9.2f, 9.6f), look = new Vector3(0f, -0.14f, 1f), neckRise = 0.55f, jaw = 5f, ribs = 7f, wing = DragonWing.Folded, wingSharp = 4f, flapRate = 0.6f, tailLift = -10f, tailSway = 9f, sharp = 5.5f };
        }

        void Watch(ref DragonPose pose, Vector3 seat, float yawLimit, float follow)
        {
            Vector3 pivot = new Vector3(0f, seat.y, 3.4f + pose.body.z);
            Vector3 way = space.InverseTransformPoint(focusPoint) - seat;
            float yaw = Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -yawLimit, yawLimit);
            pose.head = pivot + Quaternion.Euler(0f, yaw * follow, 0f) * (seat - pivot);
            way = space.InverseTransformPoint(focusPoint) - pose.head;
            float flat = new Vector2(way.x, way.z).magnitude;
            float turn = Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -yawLimit - 24f, yawLimit + 24f);
            float pitch = Mathf.Clamp(-Mathf.Atan2(way.y, Mathf.Max(0.1f, flat)) * Mathf.Rad2Deg, -45f, 52f);
            pose.look = Quaternion.Euler(pitch, turn, 0f) * Vector3.forward;
        }

        void Airborne(ref DragonPose pose, float reach, float rise)
        {
            float planar = new Vector2(velocity.x, velocity.z).magnitude;
            float pitch = -Mathf.Atan2(velocity.y, Mathf.Max(7f, planar)) * Mathf.Rad2Deg;
            float bank = Mathf.Clamp(-turnRate * Mathf.Clamp01(planar / 12f) * 0.62f, -48f, 48f);
            pose.bodyTurn = new Vector3(Mathf.Clamp(pitch * 0.8f, -42f, 58f), 0f, bank);
            pose.body = new Vector3(0f, rig != null ? bodyRig.flapPower * 0.65f - 0.2f : 0f, 0f);
            pose.airFront = 1f;
            pose.airBack = 1f;
            pose.neckRise = 0.18f;
            pose.wing = DragonWing.Glide;
            pose.wingSharp = 4.5f;
            pose.tailLift = 1f;
            pose.tailSway = 7f;
            pose.tailCurl = Mathf.Clamp(turnRate * 0.05f, -6f, 6f);
            pose.sharp = 6f;
            pose.ribs = 10f;
            pose.jaw = 7f;
            Quaternion lean = Quaternion.Euler(pose.bodyTurn.x * 0.55f, 0f, 0f);
            Vector3 middle = new Vector3(0f, bodyLift, 0f) + pose.body;
            Vector3 seat = middle + lean * new Vector3(0f, rise, reach);
            Vector3 way = space.InverseTransformPoint(focusPoint) - seat;
            float yaw = Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -64f, 64f);
            pose.head = middle + Quaternion.Euler(0f, yaw * 0.35f, 0f) * (seat - middle);
            float dip = Mathf.Clamp(-Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg, -30f, 48f);
            pose.look = Quaternion.Euler(Mathf.Lerp(pose.bodyTurn.x * 0.6f, dip, 0.55f), yaw * 0.8f, 0f) * Vector3.forward;
        }

        void Compose(DragonAct act, out DragonPose pose)
        {
            float t = actClock;
            float breathe = Mathf.Sin(clock * 1.25f);
            pose = Standing();
            pose.body.y += breathe * 0.07f;
            pose.ribs += breathe * 3f;
            switch (act)
            {
                case DragonAct.Walk:
                    float pace = Mathf.Clamp01(new Vector2(velocity.x, velocity.z).magnitude / 5f);
                    pose.body.y -= 0.2f * pace;
                    pose.bodyTurn = new Vector3(2f * pace, 0f, 0f);
                    pose.chestTurn = new Vector3(0f, Mathf.Clamp(turnRate * 0.12f, -9f, 9f), 0f);
                    pose.hipsTurn = new Vector3(0f, Mathf.Clamp(-turnRate * 0.12f, -9f, 9f), 0f);
                    Watch(ref pose, new Vector3(0f, 8.5f + 0.18f * Mathf.Sin(clock * 5f) * pace, 10.3f), 58f, 0.6f);
                    pose.jaw = 9f + 3f * Mathf.Sin(clock * 3f);
                    pose.tailSway = 12f;
                    pose.wing = inPhaseTwo ? DragonWing.Perch : DragonWing.Folded;
                    break;
                case DragonAct.BreathWindup:
                    BreathCharge(t, ref pose);
                    break;
                case DragonAct.Breath:
                    BreathBlow(ref pose);
                    break;
                case DragonAct.GustWindup:
                    Rear(ref pose, Smooth(t / 1.15f), DragonWing.Mantle);
                    pose.cup = -9f;
                    pose.jaw = 8f + 10f * Smooth((t - 1.6f) / 0.8f);
                    break;
                case DragonAct.Gust:
                    GustPose(t, ref pose);
                    break;
                case DragonAct.SlamWindup:
                    Rear(ref pose, Smooth(t / 0.6f), DragonWing.Raised);
                    pose.jaw = 26f;
                    pose.sharp = 7f;
                    break;
                case DragonAct.Slam:
                    float drop = Mathf.Exp(-t * 2.6f);
                    pose.body = new Vector3(0f, -0.55f - 1.25f * drop, 0.7f * drop);
                    pose.bodyTurn = new Vector3(6f * drop, 0f, 0f);
                    Watch(ref pose, new Vector3(0f, 9.2f - 2.6f * drop, 9.8f + 0.9f * drop), 46f, 0.5f);
                    pose.jaw = 6f + 28f * drop;
                    pose.wing = drop > 0.4f ? DragonWing.Low : DragonWing.Perch;
                    pose.wingSharp = drop > 0.4f ? 13f : 4f;
                    pose.sharp = 11f;
                    pose.cup = 12f * drop;
                    break;
                case DragonAct.TakeOff:
                    float squat = Smooth(t / 0.55f);
                    pose.body = new Vector3(0f, -0.55f - 1.5f * squat, -0.2f * squat);
                    pose.bodyTurn = new Vector3(-7f * squat, 0f, 0f);
                    Watch(ref pose, new Vector3(0f, 9.2f - 1.3f * squat, 9.5f), 48f, 0.5f);
                    pose.wing = DragonWing.Raised;
                    pose.wingSharp = 4.6f;
                    pose.cup = -8f;
                    pose.jaw = 12f;
                    pose.tailLift = -4f;
                    break;
                case DragonAct.Climb:
                    Airborne(ref pose, 9.6f, 2.6f);
                    pose.bodyTurn.x = Mathf.Lerp(-34f, pose.bodyTurn.x, Smooth(t / 1.1f));
                    pose.flapSize = 48f;
                    pose.flapRate = 1.5f;
                    pose.cup = 7f;
                    pose.dangle = 1f - Smooth((t - 0.5f) / 0.8f);
                    break;
                case DragonAct.Fly:
                    Airborne(ref pose, 10.2f, 1.7f);
                    float effort = Mathf.Clamp01(velocity.y / 5f + 0.25f + 0.55f * Mathf.Clamp01(Mathf.Sin(clock * 0.62f) * 1.6f) + Mathf.Clamp01(1f - velocity.magnitude / 9f));
                    pose.flapSize = Mathf.Lerp(5f, 40f, effort);
                    pose.flapRate = Mathf.Lerp(0.75f, 1.25f, effort);
                    pose.cup = 5f;
                    break;
                case DragonAct.Aim:
                    Airborne(ref pose, 8.6f, 3.4f);
                    pose.bodyTurn.x = -30f;
                    pose.wing = DragonWing.Brake;
                    pose.flapSize = 42f;
                    pose.flapRate = 1.7f;
                    pose.dangle = 1f;
                    pose.claws = 0.45f;
                    pose.hold = isCarrying ? 1f : 0f;
                    pose.jaw = 34f * Smooth(1f - Mathf.Abs(t - 0.35f) / 0.45f) + 6f;
                    pose.cup = 10f;
                    break;
                case DragonAct.Dive:
                    float above = transform.position.y - GroundHeight(transform.position);
                    float skim = 1f - Mathf.Clamp01((above - 1.4f) / 5f);
                    Airborne(ref pose, 10.6f, 0.9f);
                    pose.bodyTurn.x = Mathf.Lerp(Mathf.Min(54f, pose.bodyTurn.x * 1.15f), -3f, skim);
                    pose.wing = skim > 0.4f ? DragonWing.Glide : DragonWing.Dive;
                    pose.wingSharp = skim > 0.4f ? 8f : 6f;
                    pose.flapSize = 0f;
                    pose.cup = Mathf.Lerp(-4f, 13f, skim);
                    pose.claws = Smooth((t - 0.35f) / 0.6f);
                    pose.jaw = 30f;
                    pose.sharp = 9f;
                    pose.look = Vector3.Slerp(pose.look, new Vector3(0f, -0.2f, 1f).normalized, 0.7f);
                    break;
                case DragonAct.Snatch:
                    float near = 1f - Mathf.Clamp01((transform.position.y - GroundHeight(transform.position) - 1.2f) / 6f);
                    Airborne(ref pose, 10.2f, 1.8f);
                    pose.bodyTurn = new Vector3(Mathf.Lerp(Mathf.Min(46f, pose.bodyTurn.x), -22f, near), 0f, pose.bodyTurn.z);
                    pose.wing = near > 0.45f ? DragonWing.Brake : DragonWing.Dive;
                    pose.wingSharp = 8f;
                    pose.flapSize = 0f;
                    pose.cup = Mathf.Lerp(-4f, 16f, near);
                    pose.claws = Smooth((t - 0.15f) / 0.45f);
                    pose.jaw = 34f;
                    pose.sharp = 9f;
                    break;
                case DragonAct.Carry:
                    Airborne(ref pose, 9.9f, 2.1f);
                    float glance = Mathf.Clamp01(Mathf.Sin(t * 1.5f - 0.4f) * 2f);
                    pose.bodyTurn.x = Mathf.Lerp(pose.bodyTurn.x, -9f, 0.6f);
                    pose.bodyTurn.z *= 0.6f;
                    pose.flapSize = 42f;
                    pose.flapRate = 1.35f;
                    pose.cup = 9f;
                    pose.hold = 1f;
                    pose.ribs = 84f;
                    pose.jaw = 14f + 22f * glance;
                    pose.head = Vector3.Lerp(pose.head, new Vector3(1.6f, 8.6f, 9.4f), glance * 0.7f);
                    pose.look = Vector3.Slerp(pose.look, new Vector3(-0.35f, -0.85f, 0.35f).normalized, glance * 0.6f);
                    break;
                case DragonAct.Land:
                    Airborne(ref pose, 8.8f, 3.2f);
                    pose.bodyTurn = new Vector3(Mathf.Lerp(pose.bodyTurn.x, -28f, Smooth(t / 0.7f)), 0f, pose.bodyTurn.z * 0.4f);
                    pose.wing = DragonWing.Brake;
                    pose.flapSize = 38f;
                    pose.flapRate = 1.45f;
                    pose.dangle = Smooth(t / 0.8f);
                    pose.claws = 0.75f * Smooth(t / 0.8f);
                    pose.cup = 13f;
                    break;
                case DragonAct.Tired:
                    float pant = Mathf.Sin(clock * 5.2f);
                    pose.body = new Vector3(0f, -1.7f + 0.11f * pant, 0.25f);
                    pose.bodyTurn = new Vector3(3f, 0f, 1.5f * Mathf.Sin(clock * 0.9f));
                    pose.chestTurn = new Vector3(4f + 1.5f * pant, 0f, 0f);
                    Watch(ref pose, new Vector3(0f, 4.1f + 0.2f * pant, 10f), 30f, 0.3f);
                    pose.head.x += tiredSide * 3.3f;
                    pose.look = Quaternion.Euler(0f, tiredSide * -16f, 0f) * pose.look;
                    pose.jaw = 21f + 6f * pant;
                    pose.ribs = 76f + 6f * pant;
                    pose.wing = DragonWing.Perch;
                    pose.wingSharp = 2.4f;
                    pose.tailSway = 4f;
                    pose.sharp = 4f;
                    break;
                case DragonAct.Crash:
                    Airborne(ref pose, 9f, 2f);
                    pose.bodyTurn = new Vector3(12f + 22f * Mathf.Sin(t * 3.1f), 0f, 44f * Mathf.Sin(t * 4.4f + 0.6f));
                    pose.wing = Mathf.Repeat(t, 0.5f) < 0.25f ? DragonWing.Raised : DragonWing.Brake;
                    pose.wingSharp = 9f;
                    pose.flapSize = 26f;
                    pose.flapRate = 3.2f;
                    pose.dangle = 1f;
                    pose.jaw = 42f;
                    pose.look = new Vector3(Mathf.Sin(t * 6f) * 0.5f, 0.3f + 0.3f * Mathf.Sin(t * 5f), 1f).normalized;
                    pose.tailSway = 26f;
                    break;
                case DragonAct.Downed:
                    float gasp = Mathf.Sin(clock * 3.1f);
                    float rise = Smooth((t - 4.4f) / 1f);
                    pose.body = new Vector3(0f, Mathf.Lerp(-3.05f, -1.4f, rise) + 0.06f * gasp, 0f);
                    pose.bodyTurn = new Vector3(3f, 0f, 8f * (1f - rise));
                    pose.chestTurn = new Vector3(2f + gasp, 0f, 3f);
                    pose.head = new Vector3(2.4f, Mathf.Lerp(1.9f, 6.5f, rise) + 0.08f * gasp, 10.9f);
                    pose.look = new Vector3(0.22f, -0.03f + 0.02f * gasp, 1f).normalized;
                    pose.neckRise = Mathf.Lerp(-0.1f, 0.45f, rise);
                    pose.jaw = 13f + 5f * gasp;
                    pose.ribs = 86f;
                    pose.wing = DragonWing.Sprawl;
                    pose.wingSharp = 6f;
                    pose.tailSway = 2f;
                    pose.tailLift = -6f;
                    pose.sharp = t < 0.5f ? 10f : 4f;
                    break;
                case DragonAct.Roar:
                    float swell = Smooth(t / 0.35f);
                    pose.body = new Vector3(0f, -0.55f + 0.6f * swell, -0.5f * swell);
                    pose.bodyTurn = new Vector3(-9f * swell, 0f, 0f);
                    pose.chestTurn = new Vector3(-9f * swell, 0f, 0f);
                    pose.head = Vector3.Lerp(pose.head, new Vector3(0.35f * Mathf.Sin(clock * 9f), 12.7f, 7.3f), swell);
                    pose.look = Vector3.Slerp(pose.look, new Vector3(0f, 0.42f, 1f).normalized, swell);
                    pose.jaw = 46f * swell + 2f * Mathf.Sin(clock * 38f);
                    pose.ribs = 46f * swell;
                    pose.wing = DragonWing.Raised;
                    pose.wingSharp = 5f;
                    pose.cup = -6f + 3f * Mathf.Sin(clock * 21f);
                    break;
                case DragonAct.Cling:
                case DragonAct.Sing:
                    ClingPose(act == DragonAct.Sing, t, ref pose);
                    break;
                default:
                    Watch(ref pose, new Vector3(0f, 9.2f + 0.13f * Mathf.Sin(clock * 1.25f - 0.6f), 9.6f), 62f, 0.6f);
                    pose.jaw = 5f + 9f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(clock * 0.72f)), 8f);
                    pose.tailCurl = 5f * Mathf.Sin(clock * 0.5f);
                    pose.wing = inPhaseTwo ? DragonWing.Perch : DragonWing.Folded;
                    break;
            }
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        void BreathCharge(float t, ref DragonPose pose)
        {
            float u = Smooth(t / 1.5f);
            float tremble = Mathf.Sin(clock * 41f) * Mathf.Clamp01((t - 1.1f) / 0.8f);
            Vector3 mark = breathing ? breathPath[0] : focusPoint;
            focusPoint = Vector3.Lerp(focusPoint, mark, 0.12f);
            pose.body = new Vector3(0.03f * tremble, -0.4f - 0.2f * u, -1f * u);
            pose.bodyTurn = new Vector3(-7f * u, 0f, 0f);
            pose.chestTurn = new Vector3(-13f * u, 0f, 0f);
            Watch(ref pose, Vector3.Lerp(new Vector3(0f, 9.2f, 9.6f), new Vector3(0f, 11.9f, 5.6f), u), 46f, 0.7f);
            pose.head.x += 0.07f * tremble;
            pose.neckRise = Mathf.Lerp(0.55f, 0.95f, u);
            pose.jaw = Mathf.Lerp(6f, 20f, u) + 2f * tremble;
            pose.ribs = 62f * u + 3f * tremble;
            pose.wing = DragonWing.Perch;
            pose.tailLift = Mathf.Lerp(-10f, -5f, u);
            pose.sharp = 5f;
        }

        void BreathBlow(ref DragonPose pose)
        {
            focusPoint = breathPoint;
            float tremble = Mathf.Sin(clock * 47f);
            pose.body = new Vector3(0.04f * tremble, -0.95f, 0.8f);
            pose.bodyTurn = new Vector3(5f, 0f, 0f);
            pose.chestTurn = new Vector3(7f, 0f, 0f);
            Watch(ref pose, new Vector3(0f, 8.1f, 10.8f), 60f, 0.75f);
            Vector3 across = Vector3.Cross(Vector3.up, pose.look);
            if (across.sqrMagnitude > 0.01f) pose.look = Quaternion.AngleAxis(-17f, across.normalized) * pose.look;
            pose.head += new Vector3(0.05f * tremble, 0.04f * Mathf.Sin(clock * 53f), 0f);
            pose.jaw = 41f + 1.5f * tremble;
            pose.ribs = 40f;
            pose.wing = DragonWing.Perch;
            pose.sharp = 10f;
            pose.neckRise = 0.35f;
        }

        void Rear(ref DragonPose pose, float up, DragonWing wing)
        {
            pose.body = new Vector3(0f, -0.55f + 2.75f * up, -1.9f * up);
            pose.bodyTurn = new Vector3(-37f * up, 0f, 0f);
            pose.hipsTurn = new Vector3(13f * up, 0f, 0f);
            pose.chestTurn = new Vector3(-5f * up, 0f, 0f);
            pose.airFront = up > 0.12f ? 1f : 0f;
            pose.dangle = 0.4f;
            pose.claws = 0.35f + 0.12f * Mathf.Sin(clock * 3f);
            Watch(ref pose, Vector3.Lerp(new Vector3(0f, 9.2f, 9.6f), new Vector3(0f, 14.6f, 4.6f), up), 40f, 0.5f);
            pose.neckRise = Mathf.Lerp(0.55f, 0.2f, up);
            pose.ribs = 72f * up;
            pose.wing = up > 0.1f ? wing : DragonWing.Folded;
            pose.wingSharp = 3.4f;
            pose.tailLift = Mathf.Lerp(-10f, -15f, up);
            pose.tailSway = 5f;
            pose.sharp = 5f;
        }

        void GustPose(float t, ref DragonPose pose)
        {
            Rear(ref pose, 1f, DragonWing.Mantle);
            float beat = Mathf.Repeat(t, gustBeat) / gustBeat;
            float push = beat < 0.4f ? Smooth(beat / 0.22f) : 1f - Smooth((beat - 0.4f) / 0.5f);
            pose.body += new Vector3(0f, 0.7f * push, 1.3f * push);
            pose.bodyTurn.x += 15f * push;
            pose.wing = beat < 0.4f ? DragonWing.Low : DragonWing.Mantle;
            pose.wingSharp = beat < 0.4f ? 15f : 7f;
            pose.cup = beat < 0.4f ? 24f : -12f;
            pose.jaw = 34f * push + 10f;
            pose.sharp = 9f;
        }

        void ClingPose(bool singing, float t, ref DragonPose pose)
        {
            Vector3 axis = spire.Value;
            float middle = transform.position.y + bodyLift;
            Vector3 outward = -transform.forward;
            bodyRig.gripCenter = axis;
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                float height = i < 2 ? 3.6f + 0.35f * side : -3.4f - 0.4f * side;
                float level = middle + height - axis.y;
                Vector3 way = Quaternion.Euler(0f, side * (i < 2 ? 46f : 52f), 0f) * outward;
                bodyRig.grips[i] = new Vector3(axis.x, middle + height, axis.z) + way * Mathf.Lerp(2.75f, 1.9f, Mathf.Clamp01(level / 19f));
            }
            float hum = Mathf.Sin(clock * 1.7f);
            pose.grip = 1f;
            pose.airFront = 1f;
            pose.airBack = 1f;
            pose.body = new Vector3(0f, 0.12f * hum, 0f);
            pose.bodyTurn = new Vector3(-76f, 0f, 0f);
            pose.neckRise = 0.12f;
            pose.wing = singing ? DragonWing.Glide : DragonWing.Perch;
            pose.wingSharp = singing ? 5f : 3f;
            pose.flapSize = singing ? 9f : 3f;
            pose.flapRate = singing ? 2.4f : 0.5f;
            pose.cup = singing ? -10f : 4f;
            pose.tailLift = 5f;
            pose.tailSway = 10f;
            pose.ribs = 20f;
            pose.sharp = 5.5f;
            Vector3 focus = space.InverseTransformPoint(focusPoint);
            float side_ = Mathf.Clamp(focus.x * 0.12f, -2.4f, 2.4f);
            float call = singing ? Smooth(t / 0.3f) * (1f - Smooth((t - 0.95f) / 0.3f)) : 0f;
            pose.head = Vector3.Lerp(new Vector3(side_, 12.8f + 0.2f * hum, -4.4f), new Vector3(side_ * 0.4f, 15.6f, -1.9f), call);
            Vector3 down = (focus - pose.head).normalized;
            if (down.z > -0.15f) down = new Vector3(down.x, down.y, -0.15f).normalized;
            pose.look = Vector3.Slerp(down, new Vector3(0f, 0.8f, -0.6f), call);
            pose.jaw = Mathf.Lerp(11f + 4f * hum, 46f, call) + call * 2f * Mathf.Sin(clock * 40f);
        }

        void IntroPose(float progress, out DragonPose pose)
        {
            pose = Standing();
            if (progress < introTouch)
            {
                Airborne(ref pose, 9.6f, 2f);
                pose.body = Vector3.zero;
                float brake = Smooth((progress - introBrake + 0.03f) / 0.07f);
                float fall = Smooth((progress - introHang) / 0.12f);
                pose.bodyTurn = new Vector3(Mathf.Lerp(Mathf.Lerp(12f, 66f, fall), -30f, brake), 0f, 0f);
                Quaternion lean = Quaternion.Euler(pose.bodyTurn.x * 0.8f, 0f, 0f);
                pose.head = new Vector3(0f, bodyLift, 0f) + lean * new Vector3(0f, Mathf.Lerp(0.8f, 3.2f, brake), Mathf.Lerp(11f, 9f, brake));
                pose.look = Vector3.Slerp(lean * Vector3.forward, new Vector3(0f, -0.35f, 1f).normalized, brake);
                pose.wing = brake > 0.2f ? DragonWing.Brake : progress < introHang ? DragonWing.Folded : DragonWing.Dive;
                pose.wingSharp = brake > 0.2f ? 11f : 6f;
                pose.cup = 18f * brake;
                pose.flapSize = 26f * brake;
                pose.flapRate = 1.6f;
                pose.dangle = brake;
                pose.claws = 0.8f * brake;
                pose.sharp = 10f;
                return;
            }
            float land = Mathf.Exp(-(progress - introTouch) * introDuration * 3f);
            float cry = Smooth((progress - introRoar) / 0.05f) * (1f - Smooth((progress - 0.95f) / 0.05f));
            pose.body = new Vector3(0f, -0.55f - 1.5f * land + 0.6f * cry, -0.5f * cry);
            pose.bodyTurn = new Vector3(7f * land - 10f * cry, 0f, 0f);
            pose.head = Vector3.Lerp(new Vector3(0f, 9f - 2.6f * land, 10f), new Vector3(0.35f * Mathf.Sin(clock * 9f), 12.8f, 7.2f), cry);
            pose.look = Vector3.Slerp(new Vector3(0f, -0.2f, 1f).normalized, new Vector3(0f, 0.45f, 1f).normalized, cry);
            pose.jaw = 6f + 42f * cry + 2f * cry * Mathf.Sin(clock * 38f);
            pose.ribs = 12f + 40f * cry;
            pose.wing = progress > 0.95f ? DragonWing.Folded : DragonWing.Raised;
            pose.wingSharp = 5f;
            pose.cup = 10f * land - 6f * cry;
            pose.sharp = 8f;
        }

        void DeathPose(out DragonPose pose, float dt)
        {
            float above = transform.position.y - GroundHeight(transform.position);
            dryLanding += dt;
            if (deathClock <= 0f && above > 0.6f && dryLanding < 2.2f)
            {
                bodyRig.grounded = false;
                Compose(DragonAct.Crash, out pose);
                return;
            }
            bodyRig.grounded = true;
            bodyRig.travel = Vector3.zero;
            deathClock += dt;
            float up = Smooth(deathClock / 0.8f);
            pose = Standing();
            pose.body = new Vector3(0f, -0.55f + 1.1f * up, -0.8f * up);
            pose.bodyTurn = new Vector3(-19f * up, 0f, 6f * up);
            pose.chestTurn = new Vector3(-10f * up, 0f, 0f);
            pose.head = Vector3.Lerp(new Vector3(0f, 7f, 10f), new Vector3(1.4f, 14.6f, 5.8f), up);
            pose.look = Vector3.Slerp(Vector3.forward, new Vector3(0.18f, 0.75f, 0.62f).normalized, up);
            pose.jaw = 48f * up;
            pose.ribs = 90f * up;
            pose.wing = DragonWing.Raised;
            pose.wingSharp = 4f;
            pose.cup = -8f;
            pose.tailLift = 2f;
            pose.tailCurl = 7f;
            pose.sharp = 5f;
            if (deathBroken || deathClock < deathBreak) return;
            deathBroken = true;
            BreakBody();
        }
    }
}
