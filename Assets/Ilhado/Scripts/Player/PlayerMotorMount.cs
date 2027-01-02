using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float mountRadius = 0.42f;
        const float mountTall = 1.25f;
        const float trotShare = 0.46f;
        const float trotAcceleration = 5.5f;
        const float gallopAcceleration = 4.6f;
        const float coastBrake = 4.2f;
        const float reinBrake = 12f;
        const float backPace = 1.4f;
        const float lowJump = 0.75f;
        const float highJump = 1.5f;
        const float jumpBreath = 0.1f;
        const float rearSeconds = 1.5f;
        const float mountSink = 1.3f;
        const float mountSwim = 3f;
        const float mountSafeFall = 3.5f;

        bool riding;
        float rideHeading;
        float ridePace;
        float rideSpin;
        float rideBreathLeft = 1f;
        bool rideSpent;
        float rideClimb;
        float rideEase;
        float rideEaseSpeed;
        float rideAirFrom;
        float rearUntil;
        float kickAsked = -10f;
        bool crouchKnown;

        public MountPose ridePose => new MountPose { heading = rideHeading, pace = ridePace, breath = (byte)Mathf.RoundToInt(rideBreathLeft * 100f), rearing = Time.time < rearUntil };
        public float rideDrop => rideEase;
        public float rideBreath => rideBreathLeft;
        public bool rideTired => rideSpent;
        public float mountPace01 => riding && agent.seat.steed != null ? Mathf.Clamp01(ridePace / Mathf.Max(1f, agent.seat.steed.kind.run)) : 0f;

        bool MountStep(float dt, bool alive)
        {
            PlayerSeat seat = agent != null ? agent.seat : null;
            if (seat == null || !seat.isMounted)
            {
                if (riding) EndMount();
                return false;
            }
            if (!riding) BeginMount(seat.steed);
            if (alive) Look(dt);
            ApplyRecoil(dt, alive);
            RideStep(dt, alive && GameInput.gameplayEnabled, seat.steed);
            transform.rotation = Quaternion.Euler(0f, localYaw, 0f);
            stance = PlayerStance.Standing;
            localSwimming = false;
            diving = false;
            airTime = 0f;
            fallPeak = transform.position.y;
            lastDownSpeed = 0f;
            leanAmount = 0f;
            if (leanTarget.Value != 0) leanTarget.Value = 0;
            if (transform.position.y < killPlaneHeight) Rescue();
            else KeepAboveTerrain();
            WriteFlags();
            return true;
        }

        void BeginMount(AnimalBehaviour steed)
        {
            riding = true;
            float view = localYaw;
            float look = localPitch;
            rideHeading = steed.transform.eulerAngles.y;
            EndGlide();
            Teleport(steed.transform.position, rideHeading);
            Face(view, look);
            body.excludeLayers = Layers.enemyMask;
            body.radius = mountRadius;
            body.height = steed.saddleHeight + mountTall;
            body.center = Vector3.up * (body.height * 0.5f);
            body.stepOffset = 0.5f;
            ridePace = 0f;
            rideSpin = 0f;
            rideEase = 0f;
            rideEaseSpeed = 0f;
            rideClimb = 0f;
            rearUntil = 0f;
            rideAirFrom = transform.position.y;
            crouchKnown = true;
            if (agent.buildTool != null && agent.buildTool.isActive) agent.buildTool.Cancel();
        }

        void EndMount()
        {
            riding = false;
            rideEase = 0f;
            eyeOffset = Vector3.zero;
            localSprinting = false;
            body.excludeLayers = 0;
            ResetStance();
            SetHeight(standHeight);
            currentEyeHeight = eyeHeight;
        }

        void RideStep(float dt, bool control, AnimalBehaviour steed)
        {
            AnimalKind kind = steed.kind;
            WeaponController weapon = agent.weapon;
            Vector2 input = control ? GameInput.move : Vector2.zero;
            bool aiming = weapon != null && weapon.isAiming;
            bool rears = Time.time < rearUntil;
            float gallop = kind.run;
            float trot = gallop * trotShare;
            float stroll = kind.walk * 1.15f;
            bool wantsGallop = control && GameInput.sprintHeld && input.y > 0.3f && !rideSpent && !aiming;

            float wished = rideHeading;
            float target = 0f;
            bool reins = false;
            if (input.y > 0.1f)
            {
                wished = localYaw + Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;
                target = (wantsGallop ? gallop : aiming ? stroll : trot) * Mathf.Clamp01(input.magnitude);
            }
            else if (input.y < -0.1f)
            {
                reins = ridePace > 0.4f;
                target = reins ? 0f : -backPace;
                wished = rideHeading + input.x * 45f;
            }
            else if (Mathf.Abs(input.x) > 0.1f)
            {
                wished = rideHeading + Mathf.Sign(input.x) * 60f;
                target = stroll * 0.6f;
            }
            float gap = Mathf.DeltaAngle(rideHeading, wished);
            float agile = Mathf.Lerp(190f, 82f, Mathf.Clamp01(Mathf.Abs(ridePace) / gallop)) * (localGrounded ? 1f : 0.3f);
            if (rears) agile = 0f;
            rideSpin = Mathf.Lerp(rideSpin, Mathf.Clamp(gap * 4.4f, -agile, agile), 1f - Mathf.Exp(-9f * dt));
            rideHeading = Mathf.Repeat(rideHeading + rideSpin * dt, 360f);
            target *= Mathf.Lerp(1f, 0.45f, Mathf.InverseLerp(40f, 140f, Mathf.Abs(gap)));
            Vector3 forward = Quaternion.Euler(0f, rideHeading, 0f) * Vector3.forward;

            float climb = 0f;
            if (localGrounded && Physics.SphereCast(transform.position + Vector3.up * 0.8f, 0.3f, Vector3.down, out RaycastHit ground, 1.3f, footingMask, QueryTriggerInteraction.Ignore)) climb = -Vector3.Dot(forward, ground.normal);
            rideClimb = Mathf.Lerp(rideClimb, climb, 1f - Mathf.Exp(-6f * dt));
            if (target > 0f) target *= 1f - Mathf.Clamp01((rideClimb - 0.12f) * 1.3f) * 0.6f;

            UpdateWater();
            float depth = WaterHeight(transform.position) - transform.position.y;
            bool floats = depth > mountSink - 0.05f && FloorBelow(transform.position) < transform.position.y - 0.05f;
            if (depth > 0.45f) target = Mathf.Min(target, floats || depth > mountSink ? mountSwim : gallop * 0.45f);
            target *= slowMultiplier * Weather.strideScale;
            if (rears) target = 0f;

            float rate = reins || rears ? reinBrake : target > ridePace ? ridePace < trot ? trotAcceleration : gallopAcceleration : coastBrake;
            if (localGrounded || floats) ridePace = Mathf.MoveTowards(ridePace, target, rate * dt);

            bool galloping = wantsGallop && ridePace > trot * 1.15f;
            if (galloping) rideBreathLeft = Mathf.Max(0f, rideBreathLeft - dt / steed.gallopSeconds);
            else rideBreathLeft = Mathf.Min(1f, rideBreathLeft + dt / (ridePace > stroll * 1.5f ? 17f : 9f));
            if (rideBreathLeft <= 0f) rideSpent = true;
            else if (rideBreathLeft > 0.35f) rideSpent = false;

            bool jumped = false;
            if (control && GameInput.jumpPressed && localGrounded && !rears && !floats)
            {
                if (ridePace > 2.2f && rideBreathLeft > 0.03f)
                {
                    float high = Mathf.Lerp(lowJump, highJump, Mathf.InverseLerp(trot * 0.6f, gallop * 0.75f, ridePace));
                    verticalVelocity = Mathf.Sqrt(2f * Mathf.Abs(gravity) * high);
                    rideBreathLeft = Mathf.Max(0f, rideBreathLeft - jumpBreath);
                    jumped = true;
                    Sfx.Play(SfxId.Whoosh, 0.35f, 0.8f);
                }
                else if (Mathf.Abs(ridePace) < 0.6f)
                {
                    rearUntil = Time.time + rearSeconds;
                    ridePace = 0f;
                }
            }
            bool crouch = control && GameInput.crouchHeld;
            ItemDefinition held = weapon != null ? weapon.heldItem : null;
            bool bareFire = control && GameInput.firePressed && (held == null || held.weapon == null && !held.isConsumable && held.category != ItemCategory.Explosive && held.id != AnimalBehaviour.lassoId);
            if ((crouch && !crouchKnown || bareFire) && Time.time - kickAsked > 1f)
            {
                kickAsked = Time.time;
                agent.seat.AskKick();
            }
            crouchKnown = crouch;

            Vector3 flat = forward * ridePace;
            if (!jumped)
            {
                if (floats) verticalVelocity = Mathf.Clamp((depth - mountSink) * 3.5f, -2f, 2f);
                else if (localGrounded) verticalVelocity = -groundStickSpeed;
                else verticalVelocity = Mathf.Max(verticalVelocity - Mathf.Abs(gravity) * dt, -maxFallSpeed);
            }
            horizontalVelocity = flat;
            Vector3 push = BoundaryPush(dt) + WhirlStep(dt) + KnockStep(dt);
            Vector3 before = transform.position;
            bool wasGrounded = localGrounded;
            CollisionFlags flags = body.Move((flat + Vector3.up * verticalVelocity) * dt + push);
            bool grounded = (flags & CollisionFlags.Below) != 0;
            if (!grounded && wasGrounded && !jumped && !floats) grounded = SnapToGround();
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;
            Vector3 moved = transform.position - before;
            localVelocity = moved / dt;
            if ((flags & CollisionFlags.Sides) != 0)
            {
                float real = Vector3.Dot(new Vector3(localVelocity.x, 0f, localVelocity.z), forward);
                if (Mathf.Abs(real) < Mathf.Abs(ridePace)) ridePace = Mathf.MoveTowards(ridePace, real, 45f * dt);
            }
            if (!grounded && wasGrounded) rideAirFrom = before.y;
            if (!grounded) rideAirFrom = Mathf.Max(rideAirFrom, transform.position.y);
            if (grounded && !wasGrounded) LandMount(rideAirFrom - transform.position.y);
            if (floats) rideAirFrom = transform.position.y;
            localGrounded = grounded;
            EaseMount(moved.y, grounded && wasGrounded, dt);
            float pace = new Vector2(localVelocity.x, localVelocity.z).magnitude;
            speed01 = Mathf.Clamp01(pace / gallop);
            localSprinting = galloping;
        }

        void EaseMount(float rise, bool settled, float dt)
        {
            if (settled) rideEase = Mathf.Clamp(rideEase - rise, -0.4f, 0.4f);
            rideEase = Mathf.SmoothDamp(rideEase, 0f, ref rideEaseSpeed, settled ? 0.075f : 0.05f, 60f, dt);
        }

        void LandMount(float height)
        {
            if (height > 0.5f)
            {
                if (agent.cameraRig != null) agent.cameraRig.AddLandingDip(Mathf.Clamp(height * 2.4f, 1.5f, 8f));
                Sfx.Play(isInWater ? SfxId.Splash : SfxId.Land, Mathf.Clamp(height * 0.3f, 0.35f, 1f), 0.75f);
            }
            if (height <= mountSafeFall || agent.vitals == null) return;
            float hard = height - mountSafeFall + 2f;
            if (PlayerVitals.LandingDamage(hard, WetShare(), 100f) > 0f) agent.vitals.ReportFallRpc(hard, WetShare());
        }
    }
}
