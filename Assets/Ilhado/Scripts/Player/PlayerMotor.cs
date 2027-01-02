using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(CharacterController))]
    public partial class PlayerMotor : NetworkBehaviour
    {
        public const byte flagGrounded = 1;
        public const byte flagCrouching = 2;
        public const byte flagSprinting = 4;
        public const byte flagAiming = 8;
        public const byte flagSwimming = 16;

        public float walkSpeed = 5.2f;
        public float sprintSpeed = 8.2f;
        public float crouchSpeed = 2.8f;
        public float swimSpeed = 3.2f;
        public float swimSprintSpeed = 4.4f;
        public float groundAcceleration = 70f;
        public float groundFriction = 55f;
        public float airAcceleration = 20f;
        public float jumpHeight = 1.25f;
        public float gravity = -26f;
        public float maxFallSpeed = 50f;
        public float glideFallSpeed = 2.5f;
        public float coyoteTime = 0.1f;
        public float jumpBufferTime = 0.1f;
        public float groundStickSpeed = 2f;
        public float groundSnapDistance = 0.45f;
        public float standHeight = 1.8f;
        public float standRadius = 0.35f;
        public float crouchHeight = 1.3f;
        public float crouchTransitionSpeed = 6f;
        public float eyeHeight = 1.6f;
        public float crouchEyeHeight = 1.12f;
        public float deadEyeHeight = 0.35f;
        public float eyeSharpness = 14f;
        public float lookSensitivity = 0.09f;
        public float stickLookSpeed = 170f;
        public float maxPitch = 88f;
        public float recoilSnappiness = 24f;
        public float wadeDepth = 0.4f;
        public float swimDepth = 1.6f;
        public float swimExitDepth = 1.3f;
        public float swimFloatDepth = 1.45f;
        public float waterSpeedMultiplier = 0.7f;
        public float sprintStaminaPerSecond = 10f;
        public float swimStaminaPerSecond = 4f;
        public float jumpStaminaCost = 6f;
        public float walkStride = 2.1f;
        public float sprintStride = 2.8f;
        public float crouchStride = 1.4f;
        public float boundaryPushStrength = 6f;
        public float killPlaneHeight = -40f;
        public float underTerrainTolerance = 1.5f;
        public float placementTimeout = 8f;
        public float fovMultiplier = 1f;
        public float lookScale = 1f;
        public float moveMultiplier = 1f;

        public NetworkVariable<byte> moveFlags = new NetworkVariable<byte>(flagGrounded, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        public event System.Action<float> landed;

        public float yaw => simulating ? localYaw : transform.eulerAngles.y;
        public float pitch => simulating ? localPitch : agent != null ? agent.aimPitch.Value : 0f;

        public Vector3 velocity => simulating ? localVelocity : remoteVelocity;
        public bool isGrounded => simulating ? localGrounded : (moveFlags.Value & flagGrounded) != 0;
        public bool isCrouching => simulating ? stance == PlayerStance.Crouching : (moveFlags.Value & flagCrouching) != 0;
        public bool isSprinting => simulating ? localSprinting : (moveFlags.Value & flagSprinting) != 0;
        public bool isAiming => (moveFlags.Value & flagAiming) != 0;
        public bool isSwimming => simulating ? localSwimming : (moveFlags.Value & flagSwimming) != 0;
        public bool isInWater { get; private set; }
        public bool isPlaced { get; private set; }
        public float speed01 { get; private set; }
        public float currentEyeHeight { get; private set; }
        public float slowMultiplier => Time.time < slowUntil ? Mathf.Clamp01(1f - slowPercent / 100f) : 1f;
        public bool respawnPending => Time.time < respawnPendingUntil;
        public CharacterController frame => body;

        PlayerAgent agent;
        CharacterController body;
        NetworkTransform networkTransform;
        float localYaw;
        float localPitch;
        Vector3 localVelocity;
        Vector3 remoteVelocity;
        Vector3 lastRemotePosition;
        bool remoteTracked;
        bool localGrounded;
        bool localSprinting;
        bool localSwimming;
        bool exhausted;
        Vector3 horizontalVelocity;
        float verticalVelocity;
        float coyoteTimer;
        float jumpBufferTimer;
        float airTime;
        int airJumpsUsed;
        float currentHeight;
        float pendingPitch;
        float pendingYaw;
        float stepDistance;
        bool launched;
        float slowPercent;
        float slowUntil;
        float placementClock;
        float remoteHeight;
        float respawnPendingUntil;
        bool bodyParked;

        bool simulating => IsSpawned && IsOwner;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
            body = GetComponent<CharacterController>();
            networkTransform = GetComponent<NetworkTransform>();
            localYaw = transform.eulerAngles.y;
            currentHeight = standHeight;
            remoteHeight = standHeight;
            currentEyeHeight = eyeHeight;
            CreateProxy();
        }

        public override void OnNetworkSpawn()
        {
            localYaw = transform.eulerAngles.y;
            localPitch = 0f;
            lastRemotePosition = transform.position;
            remoteTracked = false;
            fallPeak = transform.position.y;
            if (IsOwner) moveFlags.Value = flagGrounded;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || !IsSpawned) return;
            TickToss(dt);
            GuardCanopy();
            if (!IsOwner)
            {
                TrackRemote(dt);
                return;
            }
            bool vitalsAlive = agent == null || agent.vitals == null || agent.vitals.isAlive;
            if (vitalsAlive) respawnPendingUntil = 0f;
            bool alive = vitalsAlive || respawnPending;
            if (!isPlaced)
            {
                WaitForPlacement(dt);
                return;
            }
            if (pinned)
            {
                Hang();
                return;
            }
            if (MountStep(dt, alive)) return;
            if (SeatStep(dt, alive)) return;
            if (HeldStep(dt, alive)) return;
            if (GripStep(dt, alive)) return;
            if (FlyStep(dt, alive)) return;
            bool control = alive && agent != null;
            if (control) Look(dt);
            ApplyRecoil(dt, control);
            if (!alive && localGrounded && !localSwimming)
            {
                ParkBody(true);
                SettleDead(dt);
                UpdateBody(dt);
                WriteFlags();
                return;
            }
            ParkBody(false);
            TrackCanopy(dt, control);
            bool steady = control && !isTossed;
            UpdateStance(dt, steady);
            Simulate(dt, steady);
            UpdateLean(dt, steady);
            transform.rotation = Quaternion.Euler(0f, localYaw, 0f);
            float targetEye = !alive ? deadEyeHeight : diving ? diveEyeHeight : localSwimming ? swimFloatDepth + floatEyeHeight : EyeHeightOf(stance);
            float eyeBefore = currentEyeHeight;
            currentEyeHeight = Mathf.Lerp(currentEyeHeight, Mathf.Min(targetEye, currentHeight - 0.12f), 1f - Mathf.Exp(-EyeSharpness() * dt));
            HoldEye(eyeBefore);
            UpdateBody(dt);
            if (transform.position.y < killPlaneHeight) Rescue();
            else KeepAboveTerrain();
            WriteFlags();
        }

        void KeepAboveTerrain()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || body == null) return;
            Vector3 position = transform.position;
            float ground = terrain.GetHeight(position.x, position.z);
            bool buried = terrain.IsBuriedInCave(position);
            if (!buried && position.y > ground - underTerrainTolerance) return;
            position.y = (buried ? terrain.SurfaceHeight(position.x, position.z) : ground) + 0.3f;
            body.enabled = false;
            if (networkTransform != null && networkTransform.CanCommitToTransform) networkTransform.Teleport(position, transform.rotation, transform.localScale);
            else transform.position = position;
            body.enabled = true;
            bodyParked = false;
            if (bodyProxy != null) bodyProxy.enabled = false;
            Physics.SyncTransforms();
            verticalVelocity = 0f;
            launched = false;
            localGrounded = false;
            fallPeak = position.y;
            lastDownSpeed = 0f;
        }

        public void AddRecoil(float pitchUp, float yawRight)
        {
            pendingPitch += pitchUp;
            pendingYaw += yawRight;
        }

        public void AddImpulse(Vector3 velocityChange)
        {
            if (!IsSpawned) return;
            if (!IsOwner)
            {
                if (IsServer) ImpulseRpc(velocityChange);
                return;
            }
            ApplyImpulse(velocityChange);
        }

        public void MarkRespawnPending()
        {
            respawnPendingUntil = Time.time + 1.5f;
        }

        public void ApplySlow(float percent, float seconds)
        {
            if (!IsSpawned || percent <= 0f || seconds <= 0f) return;
            if (!IsOwner)
            {
                if (IsServer) SlowRpc(percent, seconds);
                return;
            }
            ApplySlowLocal(percent, seconds);
        }

        public void Teleport(Vector3 position, float yawDegrees)
        {
            if (body == null) body = GetComponent<CharacterController>();
            Quaternion rotation = Quaternion.Euler(0f, yawDegrees, 0f);
            body.enabled = false;
            if (networkTransform != null && IsSpawned && networkTransform.CanCommitToTransform) networkTransform.Teleport(position, rotation, transform.localScale);
            else transform.SetPositionAndRotation(position, rotation);
            body.enabled = true;
            bodyParked = false;
            Physics.SyncTransforms();
            localYaw = yawDegrees;
            localPitch = 0f;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            localVelocity = Vector3.zero;
            speed01 = 0f;
            localGrounded = false;
            localSwimming = false;
            diving = false;
            diveIntent = false;
            swimVelocity = Vector3.zero;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            airTime = 0f;
            airJumpsUsed = 0;
            pendingPitch = 0f;
            pendingYaw = 0f;
            stepDistance = 0f;
            launched = false;
            spin.End();
            EndGlide();
            ForgetThrow();
            ForgetKnock();
            ResetStance();
            isPlaced = true;
            if (agent != null && agent.cameraRig != null) agent.cameraRig.Snap();
        }

        [Rpc(SendTo.Owner)]
        void ImpulseRpc(Vector3 velocityChange)
        {
            ApplyImpulse(velocityChange);
        }

        [Rpc(SendTo.Owner)]
        void SlowRpc(float percent, float seconds)
        {
            ApplySlowLocal(percent, seconds);
        }

        void ApplyImpulse(Vector3 velocityChange)
        {
            if (!IsFinite(velocityChange) || detached) return;
            velocityChange = Vector3.ClampMagnitude(velocityChange, 40f);
            if (gliding)
            {
                canopyDrift = Vector3.ClampMagnitude(canopyDrift + new Vector3(velocityChange.x, 0f, velocityChange.z), 25f);
                verticalVelocity += velocityChange.y;
                return;
            }
            horizontalVelocity += new Vector3(velocityChange.x, 0f, velocityChange.z);
            verticalVelocity += velocityChange.y;
            if (velocityChange.y > 0.5f)
            {
                MarkThrown();
                launched = true;
                localGrounded = false;
                coyoteTimer = 0f;
                if (verticalVelocity < velocityChange.y) verticalVelocity = velocityChange.y;
            }
        }

        void ApplySlowLocal(float percent, float seconds)
        {
            if (detached) return;
            percent = Mathf.Clamp(percent, 0f, 90f);
            if (Time.time >= slowUntil || percent >= slowPercent)
            {
                slowPercent = percent;
                slowUntil = Mathf.Max(slowUntil, Time.time + Mathf.Clamp(seconds, 0f, 15f));
            }
        }

        void WaitForPlacement(float dt)
        {
            localVelocity = Vector3.zero;
            speed01 = 0f;
            if (!SessionWorldReady())
            {
                placementClock = 0f;
                return;
            }
            placementClock += dt;
            if (placementClock < placementTimeout || Game.session != null && Game.session.state == SessionState.Connecting) return;
            Vector3 point = Game.pois != null ? Game.pois.RandomSpawnPoint() : transform.position;
            if (Game.terrain != null) point.y = Mathf.Max(point.y, Game.terrain.GetHeight(point.x, point.z)) + 0.2f;
            Teleport(point, localYaw);
        }

        public static bool SessionWorldReady()
        {
            if (Game.world == null || !Game.world.IsSpawned || !Game.worldReady) return false;
            if (Game.terrain.seed != Game.world.seed.Value || Game.terrain.worldGeneration != Game.world.worldGeneration.Value) return false;
            MapDefinition map = Game.world.map;
            return map == null || Game.terrain.map == map;
        }

        void Look(float dt)
        {
            float zoom = Mathf.Clamp(lookScale * SeatLook(), 0.05f, 1f);
            float sensitivity = GameSettings.mouseSensitivity;
            float mouseScale = lookSensitivity * sensitivity * zoom;
            float stickScale = stickLookSpeed * sensitivity * zoom * dt;
            Vector2 mouse = GameInput.lookDelta;
            Vector2 stick = GameInput.lookStick;
            stick *= Mathf.Clamp01(stick.magnitude);
            localYaw = Mathf.Repeat(localYaw + mouse.x * mouseScale + stick.x * stickScale, 360f);
            localPitch = Mathf.Clamp(localPitch - mouse.y * mouseScale - stick.y * stickScale, -maxPitch, maxPitch);
        }

        void ApplyRecoil(float dt, bool control)
        {
            if (!control)
            {
                pendingPitch = 0f;
                pendingYaw = 0f;
                return;
            }
            float t = 1f - Mathf.Exp(-recoilSnappiness * dt);
            float pitchStep = pendingPitch * t;
            float yawStep = pendingYaw * t;
            pendingPitch -= pitchStep;
            pendingYaw -= yawStep;
            localYaw = Mathf.Repeat(localYaw + yawStep, 360f);
            localPitch = Mathf.Clamp(localPitch - pitchStep, -maxPitch, maxPitch);
        }

        void SetHeight(float height)
        {
            currentHeight = height;
            ShapeBody(height);
        }

        void ShapeBody(float height)
        {
            body.radius = Mathf.Min(standRadius, height * 0.5f - 0.005f);
            body.height = height;
            body.center = new Vector3(0f, height * 0.5f, 0f);
            body.stepOffset = height < crouchHeight - 0.05f ? 0.3f : 0.45f;
        }

        void Simulate(float dt, bool control)
        {
            PlayerVitals vitals = agent != null ? agent.vitals : null;
            PlayerStats stats = agent != null ? agent.stats : null;
            WeaponController weapon = agent != null ? agent.weapon : null;
            Vector2 input = control ? GameInput.move : Vector2.zero;
            bool aiming = weapon != null && (weapon.isAiming || weapon.scopeView || weapon.isGuarding);
            bool firing = control && GameInput.fireHeld && (weapon == null || weapon.heldItem == null || !weapon.heldItem.isConsumable);
            bool limping = isLimping;
            UpdateWater();
            float stamina = vitals != null ? vitals.currentStamina : 100f;
            if (stamina <= 0.5f) exhausted = true;
            else if (exhausted && vitals != null && stamina >= vitals.maxStamina * 0.25f) exhausted = false;
            bool wantsSprint = control && GameInput.sprintHeld && input.y > 0.3f && stance == PlayerStance.Standing && !aiming && !firing && !exhausted && !limping && !gliding;
            float multiplier = SpeedMultiplier(stats);
            float baseSpeed = localSwimming ? (wantsSprint ? swimSprintSpeed : swimSpeed) : stance == PlayerStance.Prone ? proneSpeed : stance != PlayerStance.Standing ? crouchSpeed : wantsSprint ? sprintSpeed : walkSpeed;
            if (limping && !localSwimming && stance != PlayerStance.Prone) baseSpeed *= limpSpeed;
            if (localSwimming && stamina <= 0.5f) baseSpeed *= 0.6f;
            float targetSpeed = baseSpeed * multiplier;
            Vector3 wish = Quaternion.Euler(0f, localYaw, 0f) * new Vector3(input.x, 0f, input.y);
            float inputAmount = Mathf.Clamp01(wish.magnitude);
            Vector3 wishDirection = inputAmount > 0.001f ? wish.normalized : Vector3.zero;
            float wishSpeed = targetSpeed * inputAmount;
            float fall = Mathf.Abs(gravity);
            float jumpScale = stats != null ? Mathf.Max(0.1f, stats.Multiplier(StatId.JumpHeightPercent)) : 1f;
            int extraJumps = stats != null ? Mathf.Max(0, stats.GetInt(StatId.ExtraJumps)) : 0;
            bool glide = stats != null && stats.Has(StatId.Glide) && control && GameInput.gameplayEnabled && GameInput.RawHeld(GameButton.Jump);

            if (jumpRequested && !gliding) jumpBufferTimer = jumpBufferTime;
            else jumpBufferTimer -= dt;
            if (localGrounded) coyoteTimer = coyoteTime;
            else coyoteTimer -= dt;

            bool jumped = false;
            if (!localSwimming && !gliding && stance != PlayerStance.Prone && jumpBufferTimer > 0f)
            {
                bool groundJump = coyoteTimer > 0f;
                bool airJump = !groundJump && airJumpsUsed < extraJumps && airTime > 0.05f;
                if ((groundJump || airJump) && stamina > 0.5f)
                {
                    verticalVelocity = Mathf.Sqrt(2f * fall * Mathf.Max(0f, jumpHeight * jumpScale));
                    jumpBufferTimer = 0f;
                    coyoteTimer = 0f;
                    jumped = true;
                    if (stance == PlayerStance.Sliding || slidRecently)
                    {
                        horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, slideJumpCap * SlideScale());
                        EndSlide();
                        KeepMomentum(slideJumpCarry);
                    }
                    if (airJump)
                    {
                        airJumpsUsed++;
                        if (wishDirection.sqrMagnitude > 0f) horizontalVelocity = wishDirection * Mathf.Max(horizontalVelocity.magnitude, wishSpeed);
                    }
                    if (vitals != null) vitals.OwnerSpendStamina(jumpStaminaCost);
                    Sfx.Play(SfxId.Jump, 0.5f, Random.Range(0.95f, 1.05f) * (airJump ? 1.2f : 1f));
                }
            }

            if (localSwimming)
            {
                SwimStep(dt, input, wishDirection, wishSpeed, wantsSprint, control);
                if (vitals != null && inputAmount > 0.01f) vitals.OwnerDrainStamina((wantsSprint ? swimStaminaPerSecond * 2f : swimStaminaPerSecond) * dt);
            }
            else if (localGrounded && !jumped && !launched)
            {
                float rate = isTossed ? tossFriction : inputAmount > 0.01f ? groundAcceleration : groundFriction;
                if (stance == PlayerStance.Sliding) SlideStep(dt, wishDirection);
                else if (!CarryMomentum(dt, wishDirection, wishSpeed)) horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, wishDirection * wishSpeed, rate * dt);
                verticalVelocity = -groundStickSpeed;
            }
            else if (gliding) GlideStep(dt, input);
            else
            {
                AirAccelerate(wishDirection, wishSpeed, sprintSpeed * multiplier, dt);
                if (!jumped) verticalVelocity = Mathf.Max(verticalVelocity - fall * dt, -maxFallSpeed);
                if (glide && verticalVelocity < -glideFallSpeed) verticalVelocity = -glideFallSpeed;
            }
            FloatStep(stats, control, dt);

            RideDraft(dt);
            Vector3 push = BoundaryPush(dt) + WhirlStep(dt) + LiftStep(dt) + DragStep(dt);
            Vector3 shoved = KnockStep(dt);
            Vector3 motion = (horizontalVelocity + Vector3.up * verticalVelocity) * dt + push + shoved;
            Vector3 before = transform.position;
            bool wasGrounded = localGrounded;
            float fallSpeed = -verticalVelocity;
            CollisionFlags flags = body.Move(motion);
            bool grounded = (flags & CollisionFlags.Below) != 0;
            if (!grounded && wasGrounded && !jumped && !launched && !localSwimming) grounded = SnapToGround();
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;
            Vector3 displacement = transform.position - before;
            BlockKnock(shoved, displacement, motion);
            if ((!grounded || stance == PlayerStance.Sliding) && (flags & CollisionFlags.Sides) != 0)
            {
                var actual = new Vector3(displacement.x / dt, 0f, displacement.z / dt);
                if (actual.sqrMagnitude < horizontalVelocity.sqrMagnitude) horizontalVelocity = actual;
            }
            if (launched && verticalVelocity <= 0f) launched = false;
            SettleGlide(dt, displacement, flags);

            localGrounded = grounded && !localSwimming;
            TrackFall(wasGrounded && !jumped, localGrounded, before.y, -displacement.y / dt);
            if (localGrounded)
            {
                if (gliding) EndGlide();
                if (!wasGrounded)
                {
                    float flight = airTime;
                    Land(fallSpeed, stats, dt);
                    if (crouchWasHeld && flight > 0.12f && stance != PlayerStance.Prone && stance != PlayerStance.Sliding && horizontalVelocity.magnitude > slideStartSpeed && CanSlide()) StartSlide(true);
                }
                if (verticalVelocity < 0f) verticalVelocity = -groundStickSpeed;
                airTime = 0f;
                airJumpsUsed = 0;
            }
            else
            {
                airTime += dt;
                if (localSwimming) airJumpsUsed = 0;
            }

            SettleThrow(wasGrounded);
            localVelocity = displacement / dt;
            float flatSpeed = new Vector2(localVelocity.x, localVelocity.z).magnitude;
            speed01 = Mathf.Clamp01(flatSpeed / Mathf.Max(0.01f, sprintSpeed));
            localSprinting = wantsSprint && flatSpeed > walkSpeed * 0.5f;
            if (localSprinting && !localSwimming && vitals != null) vitals.OwnerDrainStamina(sprintStaminaPerSecond * dt);
            AdvanceStroke(displacement.magnitude, dt, localSwimming);
            if (!localSwimming) Footsteps(flatSpeed * dt);
        }

        float SpeedMultiplier(PlayerStats stats)
        {
            float statMultiplier = stats != null ? Mathf.Max(0.1f, stats.Multiplier(StatId.MoveSpeedPercent)) : 1f;
            float water = isInWater && !localSwimming ? waterSpeedMultiplier : 1f;
            return Mathf.Max(0f, moveMultiplier) * statMultiplier * water * slowMultiplier * Weather.strideScale;
        }

        void AirAccelerate(Vector3 wishDirection, float wishSpeed, float speedCap, float dt)
        {
            if (wishSpeed <= 0.001f) return;
            float before = horizontalVelocity.magnitude;
            float add = wishSpeed - Vector3.Dot(horizontalVelocity, wishDirection);
            if (add <= 0f) return;
            horizontalVelocity += wishDirection * Mathf.Min(add, airAcceleration * dt);
            float limit = Mathf.Max(before, speedCap);
            float after = horizontalVelocity.magnitude;
            if (after > limit) horizontalVelocity *= limit / after;
        }

        Vector3 BoundaryPush(float dt)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return Vector3.zero;
            Vector3 position = transform.position;
            Vector3 drift = terrain.hasOcean && isInWater ? SeaMap.CurrentAt(position) * dt : Vector3.zero;
            Vector3 offset = terrain.ClampToBounds(position) - position;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (distance < 0.001f) return drift;
            Vector3 inward = offset / distance;
            float outward = -Vector3.Dot(horizontalVelocity, inward);
            if (outward > 0f) horizontalVelocity += inward * outward;
            return drift + offset * Mathf.Clamp01(boundaryPushStrength * dt);
        }

        bool SnapToGround()
        {
            float radius = body.radius;
            Vector3 origin = transform.position + Vector3.up * (radius + 0.05f);
            if (!Physics.SphereCast(origin, radius * 0.95f, Vector3.down, out RaycastHit hit, groundSnapDistance + 0.05f, footingMask, QueryTriggerInteraction.Ignore)) return false;
            if (hit.normal.y < Mathf.Cos(body.slopeLimit * Mathf.Deg2Rad)) return false;
            CollisionFlags flags = body.Move(Vector3.down * (hit.distance + body.skinWidth));
            return (flags & CollisionFlags.Below) != 0;
        }

        void Land(float fallSpeed, PlayerStats stats, float dt)
        {
            float height = FallHeight(fallSpeed, dt);
            lastFallHeight = height;
            if (TossLand(fallSpeed)) return;
            if (fallSpeed < 2f || airTime < 0.1f) return;
            landed?.Invoke(fallSpeed);
            if (agent != null && agent.cameraRig != null) agent.cameraRig.AddLandingDip(fallSpeed);
            if (fallSpeed > 3f) Sfx.Play(isInWater ? SfxId.Splash : SfxId.Land, Mathf.Clamp(fallSpeed / 14f, 0.3f, 1f), Random.Range(0.92f, 1.06f));
            if (fallSpeed > 12f && agent != null && agent.cameraRig != null) agent.cameraRig.AddShake((fallSpeed - 12f) * 0.05f);
            stepDistance = 0f;
            ReportLanding(height, stats);
        }

        void Footsteps(float distance)
        {
            limpWave = 0f;
            if (stance == PlayerStance.Sliding || stance == PlayerStance.Prone)
            {
                stepDistance = 0f;
                return;
            }
            if (!localGrounded || distance <= 0f) return;
            bool crouching = stance == PlayerStance.Crouching;
            stepDistance += distance;
            float stride = crouching ? crouchStride : localSprinting ? sprintStride : walkStride;
            if (isLimping && limpStep) limpWave = Mathf.Sin(Mathf.Clamp01(stepDistance / stride) * Mathf.PI);
            if (stepDistance < stride) return;
            stepDistance -= stride;
            limpStep = !limpStep;
            float volume = crouching ? .32f : localSprinting ? .86f : .64f;
            SfxId step = isInWater || WaterSpots.Wets(transform.position) ? SfxId.StepWater : Sfx.Footing(transform.position);
            Sfx.Play(step, volume, localSprinting ? 1.04f : 1f);
        }

        void Rescue()
        {
            Vector3 point = Game.pois != null ? Game.pois.RandomSpawnPoint() : Vector3.up * 10f;
            if (Game.terrain != null && Game.terrain.isGenerated) point.y = Mathf.Max(point.y, Game.terrain.GetHeight(point.x, point.z)) + 0.3f;
            Teleport(point, localYaw);
        }

        void SettleDead(float dt)
        {
            localVelocity = Vector3.zero;
            speed01 = 0f;
            localSprinting = false;
            currentEyeHeight = Mathf.Lerp(currentEyeHeight, deadEyeHeight, 1f - Mathf.Exp(-eyeSharpness * dt));
        }

        void ParkBody(bool parked)
        {
            if (body == null || bodyParked == parked) return;
            bodyParked = parked;
            body.enabled = !parked;
            if (bodyProxy != null) bodyProxy.enabled = false;
        }

        void WriteFlags()
        {
            byte flags = 0;
            if (localGrounded) flags |= flagGrounded;
            if (stance == PlayerStance.Crouching) flags |= flagCrouching;
            if (stance == PlayerStance.Prone) flags |= flagProne;
            if (stance == PlayerStance.Sliding) flags |= flagSliding;
            if (localSprinting) flags |= flagSprinting;
            if (agent != null && agent.weapon != null && agent.weapon.isAiming) flags |= flagAiming;
            if (localSwimming) flags |= flagSwimming;
            if (diving) flags |= flagDiving;
            if (moveFlags.Value != flags) moveFlags.Value = flags;
        }

        void TrackRemote(float dt)
        {
            Vector3 position = transform.position;
            if (!remoteTracked)
            {
                remoteTracked = true;
                lastRemotePosition = position;
                remoteVelocity = Vector3.zero;
            }
            Vector3 raw = (position - lastRemotePosition) / dt;
            lastRemotePosition = position;
            if (raw.sqrMagnitude > 900f) raw = Vector3.zero;
            remoteVelocity = Vector3.Lerp(remoteVelocity, raw, 1f - Mathf.Exp(-12f * dt));
            float flatSpeed = new Vector2(remoteVelocity.x, remoteVelocity.z).magnitude;
            speed01 = Mathf.Clamp01(flatSpeed / Mathf.Max(0.01f, sprintSpeed));
            bool alive = agent == null || agent.vitals == null || agent.vitals.isAlive;
            PlayerStance remote = RemoteStance();
            currentEyeHeight = !alive ? deadEyeHeight : isDiving ? diveEyeHeight : EyeHeightOf(remote);
            eyeDepth = WaterHeight(position) - (position.y + currentEyeHeight);
            AdvanceStroke(raw.magnitude * dt, dt, isSwimming);
            TrackRemoteStance(dt);
            TrackRemoteFloat(dt);
            UpdateBody(dt);
            if (body == null) return;
            bool solid = alive && !isSeated;
            if (body.enabled != solid) body.enabled = solid;
            float target = isDiving ? diveHeight : HeightOf(remote);
            if (Mathf.Abs(remoteHeight - target) < 0.0001f) return;
            remoteHeight = Mathf.MoveTowards(remoteHeight, target, crouchTransitionSpeed * dt);
            ShapeBody(remoteHeight);
        }

        static bool IsFinite(Vector3 value) => !float.IsNaN(value.x) && !float.IsNaN(value.y) && !float.IsNaN(value.z) && !float.IsInfinity(value.x) && !float.IsInfinity(value.y) && !float.IsInfinity(value.z);
    }
}
