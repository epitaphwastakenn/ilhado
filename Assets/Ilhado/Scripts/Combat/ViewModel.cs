using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel : MonoBehaviour
    {
        enum HoldMode
        {
            Fists,
            Gun,
            Pistol,
            Melee,
            Item,
            Cannon
        }

        public Transform muzzle;
        public Transform ejector;
        public Transform weaponPivot;
        public MeshFilter weaponFilter;
        public MeshRenderer weaponRenderer;
        public Transform rightArm;
        public MeshRenderer rightArmRenderer;
        public MeshRenderer rightSleeveRenderer;
        public Transform leftArm;
        public MeshRenderer leftArmRenderer;
        public MeshRenderer leftSleeveRenderer;
        public Material defaultMaterial;

        public Vector3 gripEuler = new Vector3(17f, 0f, 0f);
        public Vector3 supportEuler = new Vector3(-4f, 12f, 48f);
        public Vector3 pistolSupport = new Vector3(-0.016f, -0.03f, 0.004f);
        public Vector3 pistolSupportEuler = new Vector3(10f, 16f, -14f);
        public float supportHeight = -0.036f;
        public float supportSide = -0.017f;
        public Vector2 supportRange = new Vector2(0.12f, 0.38f);
        const float bipodGap = 0.075f;
        public Vector3 itemPosition = new Vector3(0.19f, -0.18f, 0.4f);
        public Vector3 itemEuler = new Vector3(0f, -10f, 0f);
        public Vector3 itemHandOffset = new Vector3(0f, 0.03f, 0.035f);
        public float itemFitSize = 0.17f;
        public Vector3 fistEuler = new Vector3(8f, 0f, 0f);
        public Vector3 punchShoulder = new Vector3(0.24f, -0.34f, -0.14f);
        public Vector3 punchRest = new Vector3(0.21f, -0.44f, 0.05f);
        public Vector3 punchCocked = new Vector3(0.15f, -0.21f, 0.16f);
        public Vector3 punchExtended = new Vector3(0.045f, -0.07f, 0.42f);
        public Vector3 punchSettle = new Vector3(0.004f, -0.006f, -0.026f);
        public float punchWindup = 0.1f;
        public float punchHold = 0.18f;
        public float punchRoll = 78f;
        public Vector3 itemJab = new Vector3(-0.06f, 0.06f, 0.15f);
        public Vector3 itemJabRotation = new Vector3(-10f, -8f, 4f);
        public Vector3 hipRotation = Vector3.zero;
        public Vector3 sprintOffset = new Vector3(-0.05f, -0.045f, -0.03f);
        public Vector3 sprintRotation = new Vector3(12f, -28f, 12f);
        public Vector3 crouchOffset = new Vector3(-0.01f, -0.012f, -0.006f);
        public Vector3 crouchRotation = new Vector3(0f, 0f, 6f);
        public Vector3 useOffset = new Vector3(-0.15f, 0.1f, -0.16f);
        public Vector3 useRotation = new Vector3(-24f, 28f, 26f);
        public Vector3 uplinkOffset = new Vector3(-0.13f, 0.1f, -0.03f);
        public Vector3 uplinkRotation = new Vector3(-7f, 12f, 3f);
        public Vector3 drawOffset = new Vector3(0f, -0.24f, -0.04f);
        public Vector3 drawRotation = new Vector3(40f, 0f, 6f);
        public float swaySensitivity = 0.00011f;
        public float swayRotation = 0.018f;
        public float swayRoll = 0.012f;
        public float maxSwayPosition = 0.03f;
        public float maxSwayRotation = 6f;
        public float maxAngularSpeed = 900f;
        public float swaySmoothing = 16f;
        public float bobFrequency = 12.5f;
        public float walkSpeed01 = 0.65f;
        public Vector3 walkBob = new Vector3(0.012f, 0.009f, 0.003f);
        public Vector3 sprintBob = new Vector3(0.026f, 0.018f, 0.008f);
        public float walkBobRoll = 1.6f;
        public float sprintBobRoll = 4f;
        public float bobPitch = 1.2f;
        public float breathAmount = 0.0025f;
        public float breathSpeed = 1.6f;
        public float offsetStiffness = 150f;
        public float offsetDamping = 19f;
        public float kickStiffness = 320f;
        public float kickDamping = 22f;
        public float kickBack = 1.1f;
        public float kickLift = 0.12f;
        public float kickSide = 0.1f;
        public float kickPitch = 110f;
        public float kickYaw = 22f;
        public float kickRoll = 40f;
        public float adsKickScale = 0.75f;
        public float adsKickSide = 0.12f;
        public float adsKickRotationScale = 0.3f;
        public float landKick = 0.05f;
        public float maxLandKick = 0.8f;
        public float airLift = 0.0025f;
        public float maxAirLift = 0.025f;
        public float throwDuration = 0.55f;
        public float throwHideTime = 0.45f;

        WeaponController weapon;
        PlayerMotor motor;
        PlayerMotor subscribedMotor;
        WeaponController subscribedWeapon;
        bool armsReady;
        HoldMode mode;
        Vector3 offsetPosition;
        Vector3 offsetPositionVelocity;
        Vector3 offsetRotation;
        Vector3 offsetRotationVelocity;
        Vector3 kickPosition;
        Vector3 kickPositionVelocity;
        Vector3 kickRotation;
        Vector3 kickRotationVelocity;
        Vector2 angularVelocity;
        Quaternion lastReferenceRotation = Quaternion.identity;
        bool hasReference;
        bool hasMesh;
        bool leftVisible;
        bool punchingLeft;
        bool punchingRight;
        float sprintWeight;
        float groundWeight = 1f;
        float crouchWeight;
        float useWeight;
        float bobWeight;
        float bobPhase;
        float breathPhase;
        float throwStart = -10f;
        int seenVersion = -1;
        Vector3 basePositionNow;
        Quaternion baseRotationNow = Quaternion.identity;
        readonly MeleePoser meleePoser = new MeleePoser();

        bool mirrored => weapon.owner != null && weapon.owner.isLeftHanded;
        float handSide => mirrored ? -1f : 1f;
        int punchSide => mirrored && weapon.punchSide >= 0 ? 1 - weapon.punchSide : weapon.punchSide;

        void Awake()
        {
            if (defaultMaterial == null && weaponRenderer != null) defaultMaterial = weaponRenderer.sharedMaterial;
        }

        void OnEnable()
        {
            hasReference = false;
            Resolve();
        }

        void OnDisable()
        {
            Unsubscribe();
        }

        void Resolve()
        {
            if (weapon == null) weapon = GetComponentInParent<WeaponController>();
            if (motor == null) motor = GetComponentInParent<PlayerMotor>();
            if (weapon != subscribedWeapon || motor != subscribedMotor) Subscribe();
        }

        void Subscribe()
        {
            Unsubscribe();
            if (weapon != null)
            {
                weapon.kicked += OnKicked;
                weapon.impacted += OnImpacted;
                weapon.actionPlayed += OnAction;
                weapon.RegisterViewModel(this);
                subscribedWeapon = weapon;
            }
            if (motor != null)
            {
                motor.landed += OnLanded;
                subscribedMotor = motor;
            }
        }

        void Unsubscribe()
        {
            if (subscribedWeapon != null)
            {
                subscribedWeapon.kicked -= OnKicked;
                subscribedWeapon.impacted -= OnImpacted;
                subscribedWeapon.actionPlayed -= OnAction;
            }
            if (subscribedMotor != null) subscribedMotor.landed -= OnLanded;
            subscribedWeapon = null;
            subscribedMotor = null;
        }

        public void Kick(float strength)
        {
            float ads = weapon != null ? weapon.aimBlend : 0f;
            float positionScale = strength * Mathf.Lerp(1f, adsKickScale, ads);
            float rotationScale = strength * Mathf.Lerp(1f, adsKickRotationScale, ads);
            kickPositionVelocity += new Vector3(Random.Range(-kickSide, kickSide), kickLift * Random.Range(0.5f, 1f), -kickBack) * positionScale;
            kickRotationVelocity += new Vector3(-kickPitch * Random.Range(0.85f, 1.1f), Random.Range(-kickYaw, kickYaw), Random.Range(-kickRoll, kickRoll)) * rotationScale;
        }

        void OnKicked(float strength)
        {
            if (strength >= 0f)
            {
                Kick(strength);
                return;
            }
            float cycle = -strength;
            Impulse(new Vector3(0f, 0.06f, -0.4f) * cycle, new Vector3(-28f, 14f, 22f) * cycle);
        }

        void OnImpacted(float strength)
        {
            Impulse(new Vector3(0.04f, 0.12f, -0.7f) * strength, new Vector3(-55f, 14f, 22f) * strength);
        }

        void OnAction(AvatarAction action)
        {
            if (action == AvatarAction.Throw) throwStart = Time.time;
        }

        void OnLanded(float fallSpeed)
        {
            float strength = Mathf.Min(Mathf.Abs(fallSpeed) * landKick, maxLandKick);
            if (strength <= 0.01f) return;
            float ads = weapon != null ? weapon.aimBlend : 0f;
            float scale = Mathf.Lerp(1f, 0.4f, ads);
            kickPositionVelocity += new Vector3(0f, -strength, 0f) * scale;
            kickRotationVelocity += new Vector3(strength * 55f, 0f, Random.Range(-1f, 1f) * strength * 18f) * scale;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            dt = Mathf.Min(dt, 0.1f);
            Resolve();
            if (weapon == null) return;
            if (weapon.heldVersion != seenVersion) ApplyHeld();
            UpdateAppearance();

            float ads = holdsGun ? weapon.aimBlend : 0f;
            float adsEase = Smooth(ads);
            float motion = 1f - adsEase;

            bool sprinting = motor != null && motor.isSprinting;
            bool grounded = motor == null || motor.isGrounded;
            bool crouching = motor != null && (motor.isCrouching || motor.isSliding);
            float speed01 = motor != null ? Mathf.Clamp01(motor.speed01) : 0f;

            sprintWeight = Mathf.MoveTowards(sprintWeight, sprinting ? 1f : 0f, dt * 6f);
            groundWeight = Mathf.MoveTowards(groundWeight, grounded ? 1f : 0f, dt * 8f);
            crouchWeight = Mathf.MoveTowards(crouchWeight, crouching ? 1f : 0f, dt * 6f);
            useWeight = Mathf.MoveTowards(useWeight, weapon.useProgress01 > 0f ? 1f : 0f, dt * 6f);

            MeasureAngularVelocity(dt);
            TrackSwim(dt);
            SampleReload();

            float sprintPose = mode == HoldMode.Melee ? 0f : Smooth(sprintWeight) * (1f - adsEase) * (1f - reload.pose);
            float crouchPose = Smooth(crouchWeight) * (1f - adsEase) * (1f - sprintPose) * (1f - reload.pose);
            float usePose = Smooth(useWeight);

            bool uplink = AirstrikeRadio.HoldsUplink(weapon.heldItem);
            Vector3 targetPosition = sprintOffset * sprintPose + crouchOffset * crouchPose + (uplink ? uplinkOffset : useOffset) * usePose;
            Vector3 targetRotation = sprintRotation * sprintPose + crouchRotation * crouchPose + (uplink ? uplinkRotation : useRotation) * usePose;
            if (usePose > 0.01f)
            {
                float chew = Mathf.Sin(Time.time * 14f) * 0.008f * usePose;
                targetPosition.y += chew;
                targetRotation.x += chew * 120f;
            }

            SwimPose(1f - adsEase, ref targetPosition, ref targetRotation);

            Vector3 swayOffset = Vector3.ClampMagnitude(new Vector3(-angularVelocity.x, angularVelocity.y, 0f) * swaySensitivity, maxSwayPosition);
            float swayPitch = Mathf.Clamp(-angularVelocity.y * swayRotation, -maxSwayRotation, maxSwayRotation);
            float swayYaw = Mathf.Clamp(-angularVelocity.x * swayRotation, -maxSwayRotation, maxSwayRotation);
            float swayTilt = Mathf.Clamp(angularVelocity.x * swayRoll, -maxSwayRotation, maxSwayRotation);
            targetPosition += swayOffset * motion;
            targetRotation += new Vector3(swayPitch, swayYaw, swayTilt) * motion;

            if (motor != null)
            {
                float lift = Mathf.Clamp(-motor.velocity.y * airLift, -maxAirLift, maxAirLift);
                targetPosition.y += lift * (1f - groundWeight) * motion;
            }

            StepSpring(ref offsetPosition, ref offsetPositionVelocity, targetPosition, offsetStiffness, offsetDamping, dt);
            StepSpring(ref offsetRotation, ref offsetRotationVelocity, targetRotation, offsetStiffness, offsetDamping, dt);
            StepSpring(ref kickPosition, ref kickPositionVelocity, Vector3.zero, kickStiffness, kickDamping, dt);
            StepSpring(ref kickRotation, ref kickRotationVelocity, Vector3.zero, kickStiffness, kickDamping, dt);

            float moving = Mathf.Clamp01(speed01 / Mathf.Max(0.05f, walkSpeed01)) * groundWeight;
            bobWeight = Mathf.MoveTowards(bobWeight, moving, dt * 5f);
            bobPhase = Mathf.Repeat(bobPhase + dt * bobFrequency * speed01, Mathf.PI * 2f);
            breathPhase = Mathf.Repeat(breathPhase + dt * breathSpeed, Mathf.PI * 4f);

            float sine = Mathf.Sin(bobPhase);
            float dip = (Mathf.Cos(bobPhase * 2f) - 1f) * 0.5f;
            float bobScale = bobWeight * motion;
            Vector3 amplitude = Vector3.Lerp(walkBob, sprintBob, sprintWeight) * bobScale;
            float roll = Mathf.Lerp(walkBobRoll, sprintBobRoll, sprintWeight) * bobScale;
            Vector3 bobOffset = new Vector3(sine * amplitude.x, dip * amplitude.y, dip * amplitude.z);
            Vector3 bobRotation = new Vector3(-dip * bobPitch * bobScale, 0f, sine * roll);

            float breathScale = motion * (1f - bobWeight * 0.5f);
            Vector3 breathOffset = new Vector3(Mathf.Sin(breathPhase * 0.5f) * 0.6f, Mathf.Sin(breathPhase), 0f) * (breathAmount * breathScale);
            Vector3 breathRotation = new Vector3(Mathf.Sin(breathPhase + 0.6f) * 0.3f, Mathf.Sin(breathPhase * 0.5f) * 0.2f, 0f) * breathScale;

            ActionPose(out Vector3 actionPosition, out Vector3 actionRotation);
            BasePose(adsEase, out Vector3 basePosition, out Vector3 baseRotation);
            basePositionNow = basePosition;
            baseRotationNow = Quaternion.Euler(baseRotation);
            float kickSpan = Mathf.Lerp(1f, adsKickSide, adsEase);
            Vector3 kick = new Vector3(kickPosition.x * kickSpan, kickPosition.y * kickSpan, kickPosition.z);
            transform.localPosition = basePosition + (offsetPosition + actionPosition) * motion + kick + bobOffset + breathOffset;
            transform.localRotation = Quaternion.Euler(baseRotation + (offsetRotation + actionRotation) * motion + kickRotation + bobRotation + breathRotation);
            if (mode == HoldMode.Melee)
            {
                float low = motor == null ? 0 : motor.isSwimming ? 1 : motor.proneBlend;
                bool artful = weapon.act.art != null;
                var frame = artful ? meleePoser.Step(weapon.act, false, Smooth(sprintWeight), low, dt) : MeleeMoves.Sample(weapon.heldItem.id, weapon.swingProgress01, weapon.meleeStep, Smooth(sprintWeight), low, weapon.axeInWood);
                leftVisible = MeleeMoves.View(this, frame);
            }
            SteadySight(adsEase);
            PoseBolt();
            GlowCannon();
            PunchArms();
            SwimArms();
            GlideArms(dt);
            PoseReload();
            PoseLauncher();
            UpdateVisibility();
        }

        void PunchArms()
        {
            int side = punchSide;
            float t = weapon.swingProgress01;
            bool active = side >= 0 && t > 0f;
            punchingLeft = active && side == 0;
            punchingRight = active && side == 1;
            if (mode != HoldMode.Fists && mode != HoldMode.Item) return;
            if (punchingLeft) PoseFist(leftArm, -1f, t);
            if (punchingRight && mode == HoldMode.Fists) PoseFist(rightArm, 1f, t);
        }

        void PoseFist(Transform arm, float side, float t)
        {
            if (arm == null) return;
            PunchFrame(t, out Vector3 position, out float roll);
            position.x *= side;
            var shoulder = new Vector3(punchShoulder.x * side, punchShoulder.y, punchShoulder.z);
            Quaternion rotation = Quaternion.LookRotation(position - shoulder, Vector3.up) * Quaternion.Euler(0f, 0f, roll * side);
            Quaternion inverse = Quaternion.Inverse(baseRotationNow);
            arm.localPosition = inverse * (position - basePositionNow);
            arm.localRotation = inverse * rotation;
        }

        void PunchFrame(float t, out Vector3 position, out float roll)
        {
            float contact = WeaponController.punchContact;
            float hold = contact + punchHold;
            if (t < punchWindup)
            {
                float k = 1f - (1f - t / punchWindup) * (1f - t / punchWindup);
                position = Vector3.Lerp(punchRest, punchCocked, k);
                roll = Mathf.Lerp(-18f, -10f, k);
                return;
            }
            if (t < contact)
            {
                float u = (t - punchWindup) / Mathf.Max(0.001f, contact - punchWindup);
                float k = 1f - (1f - u) * (1f - u) * (1f - u);
                position = Vector3.Lerp(punchCocked, punchExtended, k);
                roll = Mathf.Lerp(-10f, punchRoll, k);
                return;
            }
            if (t < hold)
            {
                float u = (t - contact) / Mathf.Max(0.001f, hold - contact);
                position = punchExtended + punchSettle * Mathf.Sin(u * Mathf.PI * 0.5f);
                roll = punchRoll;
                return;
            }
            float r = Mathf.Clamp01((t - hold) / Mathf.Max(0.001f, 1f - hold));
            float e = r * r;
            position = Vector3.Lerp(punchExtended + punchSettle, punchRest, e);
            roll = Mathf.Lerp(punchRoll, -18f, e);
        }

        float PunchReach(float t)
        {
            float contact = WeaponController.punchContact;
            if (t < punchWindup) return -0.25f * Smooth(t / punchWindup);
            if (t < contact)
            {
                float u = (t - punchWindup) / Mathf.Max(0.001f, contact - punchWindup);
                return Mathf.Lerp(-0.25f, 1f, 1f - (1f - u) * (1f - u) * (1f - u));
            }
            if (t < contact + punchHold) return 1f;
            float r = Mathf.Clamp01((t - contact - punchHold) / Mathf.Max(0.001f, 1f - contact - punchHold));
            return 1f - r * r;
        }

        void BasePose(float adsEase, out Vector3 position, out Vector3 rotation)
        {
            WeaponDefinition held = weapon.heldWeapon;
            switch (mode)
            {
                case HoldMode.Gun:
                case HoldMode.Pistol:
                case HoldMode.Cannon:
                    position = held != null ? Vector3.Lerp(held.hipPosition, held.adsPosition, adsEase) : itemPosition;
                    rotation = mode == HoldMode.Cannon ? Vector3.Lerp(cannonHipEuler, cannonAimEuler, adsEase) : Vector3.Lerp(hipRotation, Vector3.zero, adsEase);
                    return;
                case HoldMode.Item:
                    position = itemPosition;
                    rotation = itemEuler;
                    return;
                default:
                    position = Vector3.zero;
                    rotation = Vector3.zero;
                    return;
            }
        }

        void ActionPose(out Vector3 position, out Vector3 rotation)
        {
            position = Vector3.zero;
            rotation = Vector3.zero;
            if (mode == HoldMode.Fists) return;
            if (mode == HoldMode.Gun || mode == HoldMode.Pistol)
            {
                if (mode == HoldMode.Gun) BoltPose(out position, out rotation);
                HeavyPose(ref position, ref rotation);
                LauncherPose(ref position, ref rotation);
                position += reload.position + reload.kick;
                rotation += reload.euler + reload.kickEuler;
                return;
            }
            if (mode == HoldMode.Cannon)
            {
                ChargePose(out position, out rotation);
                return;
            }
            if (mode == HoldMode.Item && punchSide == 1 && weapon.swingProgress01 > 0f)
            {
                float reach = PunchReach(weapon.swingProgress01);
                position = itemJab * reach;
                rotation = itemJabRotation * reach;
                return;
            }
            float elapsed = Time.time - throwStart;
            if (mode != HoldMode.Item || elapsed < 0f || elapsed > throwDuration) return;
            float t = elapsed / throwDuration;
            float release = Mathf.Clamp01(weapon.throwWindupTime / throwDuration);
            position = Keyframes(t, release, Mathf.Min(0.95f, release + 0.18f), new Vector3(0.06f, 0.12f, -0.14f), new Vector3(-0.06f, 0.04f, 0.22f));
            rotation = Keyframes(t, release, Mathf.Min(0.95f, release + 0.18f), new Vector3(-42f, 12f, 4f), new Vector3(38f, -10f, -6f));
        }

        static Vector3 Keyframes(float t, float windupEnd, float strikeEnd, Vector3 windup, Vector3 strike)
        {
            if (t < windupEnd) return Vector3.Lerp(Vector3.zero, windup, Smooth(t / Mathf.Max(0.001f, windupEnd)));
            if (t < strikeEnd) return Vector3.Lerp(windup, strike, Smooth((t - windupEnd) / Mathf.Max(0.001f, strikeEnd - windupEnd)));
            return Vector3.Lerp(strike, Vector3.zero, Smooth((t - strikeEnd) / Mathf.Max(0.001f, 1f - strikeEnd)));
        }

        void ApplyHeld()
        {
            seenVersion = weapon.heldVersion;
            ItemDefinition item = weapon.heldItem;
            WeaponDefinition held = weapon.heldWeapon;
            mode = ModeFor(item, held);
            Mesh mesh = null;
            Material material = defaultMaterial;
            if (holdsGun) mesh = held.viewMesh != null ? held.viewMesh : item.mesh;
            else if (item != null) mesh = held != null && mode == HoldMode.Melee && held.viewMesh != null ? held.viewMesh : item.mesh;
            if (item != null && item.material != null) material = item.material;
            hasMesh = mesh != null && mode != HoldMode.Fists;
            if (weaponFilter != null) weaponFilter.sharedMesh = hasMesh ? mesh : null;
            if (weaponRenderer != null && material != null) weaponRenderer.sharedMaterial = material;
            SetBoltMesh(held);
            SetPartMeshes(held);
            PlaceWeapon(item, held, mesh);
            PlaceArms(held);
            offsetPosition = drawOffset;
            offsetRotation = drawRotation;
            offsetPositionVelocity = Vector3.zero;
            offsetRotationVelocity = Vector3.zero;
            kickPosition = Vector3.zero;
            kickRotation = Vector3.zero;
            kickPositionVelocity = Vector3.zero;
            kickRotationVelocity = Vector3.zero;
            throwStart = -10f;
        }

        static HoldMode ModeFor(ItemDefinition item, WeaponDefinition held)
        {
            if (item == null) return HoldMode.Fists;
            if (held != null && held.isEnergy) return HoldMode.Cannon;
            if (held != null && held.isGun) return held.weaponClass == WeaponClass.Pistol ? HoldMode.Pistol : HoldMode.Gun;
            if (held != null && (held.weaponClass == WeaponClass.Melee || held.weaponClass == WeaponClass.Tool)) return HoldMode.Melee;
            if (item.category == ItemCategory.Explosive || item.isConsumable || item.category == ItemCategory.Placeable) return HoldMode.Item;
            return item.mesh != null ? HoldMode.Item : HoldMode.Fists;
        }

        void PlaceWeapon(ItemDefinition item, WeaponDefinition held, Mesh mesh)
        {
            if (weaponPivot == null) return;
            weaponPivot.localScale = Vector3.one;
            weaponPivot.localPosition = Vector3.zero;
            weaponPivot.localRotation = Quaternion.identity;
            if (muzzle != null)
            {
                muzzle.localPosition = held != null && held.isGun ? held.muzzleTip : new Vector3(0f, 0.05f, 0.3f);
                muzzle.localRotation = Quaternion.identity;
            }
            if (ejector != null)
            {
                float height = held != null && held.isGun ? held.muzzleLocal.y + 0.01f : 0.04f;
                ejector.localPosition = new Vector3(0.04f, height, 0.05f);
                ejector.localRotation = Quaternion.Euler(-20f, 75f, 0f);
            }
            if (mode != HoldMode.Item || mesh == null) return;
            Bounds bounds = mesh.bounds;
            float size = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            bool keepScale = item != null && item.category == ItemCategory.Explosive;
            float scale = keepScale || size < 0.0001f ? 1f : Mathf.Clamp(itemFitSize / size, 0.3f, 2f);
            Quaternion rotation = Quaternion.Euler(item != null ? item.holdEuler : Vector3.zero);
            Vector3 grip = itemHandOffset;
            if (item != null && item.gripSize > 0f && size > 0.0001f)
            {
                scale = item.gripSize / size;
                rotation = Quaternion.Euler(item.gripEuler);
                grip += item.gripOffset;
            }
            weaponPivot.localScale = Vector3.one * scale;
            weaponPivot.localRotation = rotation;
            weaponPivot.localPosition = grip - rotation * (AirstrikeRadio.Holds(item) ? AirstrikeRadio.grip : bounds.center) * scale;
        }

        void PlaceArms(WeaponDefinition held)
        {
            if (rightArm != null && mode != HoldMode.Fists)
            {
                rightArm.localPosition = Vector3.zero;
                rightArm.localRotation = Quaternion.Euler(mode == HoldMode.Cannon ? cannonArmEuler : mode == HoldMode.Gun || mode == HoldMode.Pistol ? gripEuler : fistEuler);
                if (floats) rightArm.localRotation = ReloadMotion.ArmTurn(held.hipPosition, Quaternion.identity, Vector3.zero, staffLean, 1);
                rightRestTurn = rightArm.localRotation;
            }
            leftVisible = mode == HoldMode.Gun && !floats || mode == HoldMode.Pistol;
            if (leftArm == null) return;
            switch (mode)
            {
                case HoldMode.Gun:
                    float reach = held != null ? Mathf.Clamp(held.muzzleLocal.z * 0.5f, supportRange.x, supportRange.y) : 0.3f;
                    if (held != null && held.hasBipod) reach = Mathf.Min(reach, held.bipodStart - bipodGap);
                    bool placed = held != null && held.supportPoint != Vector3.zero;
                    leftArm.localPosition = placed ? held.supportPoint : new Vector3(supportSide, supportHeight, reach);
                    leftArm.localRotation = placed ? ReloadMotion.ArmTurn(held.hipPosition, Quaternion.identity, held.supportPoint, held.supportUp, -1) : Quaternion.Euler(supportEuler);
                    break;
                case HoldMode.Pistol:
                    leftArm.localPosition = pistolSupport;
                    leftArm.localRotation = Quaternion.Euler(pistolSupportEuler);
                    break;
                case HoldMode.Fists:
                    break;
                default:
                    leftArm.localPosition = new Vector3(-0.3f, -0.45f, -0.1f);
                    leftArm.localRotation = Quaternion.identity;
                    break;
            }
            leftRest = leftArm.localPosition;
            leftRestTurn = leftArm.localRotation;
        }

        void UpdateAppearance()
        {
            PlayerAgent player = weapon.owner;
            CharacterModel model = player != null ? player.model : null;
            armsReady = model != null && model.DressViewArms(this);
        }

        void UpdateVisibility()
        {
            PlayerAgent player = weapon.owner;
            bool hide = weapon.isScoped || player != null && !player.isAlive;
            float sinceThrow = Time.time - throwStart;
            bool thrown = sinceThrow >= weapon.throwWindupTime && sinceThrow < weapon.throwWindupTime + throwHideTime;
            bool fists = mode == HoldMode.Fists;
            bool right = !hide && (!fists || punchingRight || swimArms || glideArms);
            bool left = !hide && (swimArms || glideArms || (fists ? punchingLeft : leftVisible || mode == HoldMode.Item && punchingLeft));
            SetVisible(weaponRenderer, !hide && hasMesh && !thrown);
            SetVisible(boltRenderer, !hide && boltFilter != null && boltFilter.sharedMesh != null);
            ShowParts(hide);
            weapon.ShowViewGear(weaponRenderer != null && weaponRenderer.enabled);
            SetVisible(rightArmRenderer, right && armsReady);
            SetVisible(leftArmRenderer, left && armsReady);
        }

        static void SetVisible(Renderer target, bool visible)
        {
            if (target != null && target.enabled != visible) target.enabled = visible;
        }

        void MeasureAngularVelocity(float dt)
        {
            Transform reference = transform.parent;
            if (reference == null)
            {
                angularVelocity = Vector2.zero;
                return;
            }
            Quaternion current = reference.rotation;
            if (!hasReference)
            {
                lastReferenceRotation = current;
                hasReference = true;
            }
            Vector3 euler = (Quaternion.Inverse(lastReferenceRotation) * current).eulerAngles;
            lastReferenceRotation = current;
            Vector2 measured = new Vector2(Mathf.DeltaAngle(0f, euler.y) * handSide, Mathf.DeltaAngle(0f, euler.x)) / dt;
            measured = Vector2.ClampMagnitude(measured, maxAngularSpeed);
            angularVelocity = Vector2.Lerp(angularVelocity, measured, 1f - Mathf.Exp(-swaySmoothing * dt));
        }

        void Impulse(Vector3 linear, Vector3 angular)
        {
            kickPositionVelocity += linear;
            kickRotationVelocity += angular;
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        static void StepSpring(ref Vector3 value, ref Vector3 velocity, Vector3 target, float stiffness, float damping, float dt)
        {
            int steps = Mathf.Clamp(Mathf.CeilToInt(dt * 120f), 1, 12);
            float step = dt / steps;
            for (int i = 0; i < steps; i++)
            {
                velocity += ((target - value) * stiffness - velocity * damping) * step;
                value += velocity * step;
            }
        }
    }
}
