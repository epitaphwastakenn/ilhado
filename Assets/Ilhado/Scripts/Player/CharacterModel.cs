using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public enum AvatarAction : byte
    {
        Fire,
        Reload,
        Swing,
        Use,
        Throw,
        Hurt,
        PunchLeft,
        PunchRight
    }

    public enum CharacterPartGroup : byte
    {
        Body,
        Face,
        Hair,
        HairUnderHat,
        Beard,
        Hat,
        Glasses,
        Mask,
        Shirt,
        Vest,
        Backpack,
        Pants,
        Relic,
        Gear
    }

    [Serializable]
    public struct CharacterPart
    {
        public Renderer renderer;
        public CharacterPartGroup group;
        public byte variant;
        public bool look;
    }

    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public partial class CharacterModel : MonoBehaviour
    {
        enum HoldStyle
        {
            None,
            Rifle,
            Pistol,
            Melee,
            Throwable,
            Consumable,
            Medical,
            Carry,
            Cannon
        }

        const int groupCount = 14;
        const float tau = Mathf.PI * 2f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly Color underwearColor = Palette.ColorOf(Swatch.CharUnderwear);
        static readonly Color underwearBandColor = Palette.ColorOf(Swatch.CharUnderwearBand);
        static readonly Quaternion boneFix = Quaternion.Euler(-90f, 0f, 0f);

        public Transform rig;
        public Transform hips;
        public Transform torso;
        public Transform head;
        public Transform eyes;
        public Transform ponytail;
        public Transform armLeft;
        public Transform forearmLeft;
        public Transform handLeft;
        public Transform armRight;
        public Transform forearmRight;
        public Transform handRight;
        public Transform legLeft;
        public Transform shinLeft;
        public Transform footLeft;
        public Transform legRight;
        public Transform shinRight;
        public Transform footRight;
        public Transform holdPoint;
        public MeshFilter heldFilter;
        public MeshRenderer heldRenderer;
        public Transform relicAnchor;
        public Light flashlight;
        public Material heldMaterial;
        public CharacterPart[] parts = new CharacterPart[0];
        public float ankleHeight = 0.09f;
        public float handLength = 0.06f;
        public float walkStride = 1.3f;
        public float runStride = 2f;
        public float crouchDrop = 0.4f;
        public float handSharpness = 20f;
        public float armSpread = 0.085f;
        public bool autoAnimate = true;

        public bool swimming { get; set; }
        public bool isDead { get; private set; }
        public bool firstPerson { get; private set; }
        public ItemDefinition heldItem { get; private set; }
        public CharacterProfile profile { get; private set; }
        public Transform heldItemTransform => heldFilter != null ? heldFilter.transform : holdPoint;
        public Material lookMaterial { get; private set; }
        public int shirtStyle => groupVariants != null ? groupVariants[(int)CharacterPartGroup.Shirt] : -1;

        Texture2D lookTexture;
        Color32[] lookColors;
        int[] groupVariants;
        Color[] groupTints;
        bool initialized;
        bool renderingEnabled;
        bool externallyDriven;
        bool hatOn;
        bool flashlightOn;
        HoldStyle holdStyle;
        float supportReach = 0.3f;

        Vector3 hipsRest;
        Vector3 torsoRest;
        Vector3 headRest;
        Vector3 legLeftRest;
        Vector3 legRightRest;
        Vector2 armLengths = new Vector2(0.28f, 0.25f);
        Vector2 legLengths = new Vector2(0.37f, 0.34f);

        Vector3 inputVelocity;
        bool inputGrounded = true;
        bool inputCrouching;
        bool inputSprinting;
        bool inputAiming;
        float inputPitch;

        float clock;
        float gaitPhase;
        float gaitAmount;
        float crouchBlend;
        float sprintBlend;
        float aimBlend;
        float airBlend;
        float swimBlend;
        float airTime;
        bool wasGrounded = true;
        float landDip;
        float landDipVelocity;
        Vector3 moveDirection = Vector3.forward;
        Vector3 smoothedVelocity;
        float pitchSmoothed;

        Vector3 poseChest;
        Quaternion poseAim = Quaternion.identity;
        Vector3 poseGrip;
        Quaternion poseRotation = Quaternion.identity;
        Vector3 poseLeft;
        bool poseLeftOnItem;
        Vector3 poseLeftItem;
        Vector3 poseRightBend;
        Vector3 poseLeftBend;

        Vector3 rightTarget;
        Vector3 leftFree;
        float leftAttach;
        Vector3 rightBend = new Vector3(0.25f, -0.25f, -1f);
        Vector3 leftBend = new Vector3(-0.25f, -0.25f, -1f);
        Quaternion itemRotation = Quaternion.identity;
        bool targetsReady;

        bool actionActive;
        AvatarAction currentAction;
        float actionTime;
        float actionDuration = 1f;
        float fireKick;
        float hurtFlinch;
        float hurtSide = 1f;

        float blinkTimer = 3f;
        float blinkTime;
        float squint;
        float ponytailAngle;
        float ponytailVelocity;

        float deadTime;
        int deathStyle;
        float deathSide = 1f;
        readonly Quaternion[] deathFrom = new Quaternion[11];

        float actionProgress => actionActive ? Mathf.Clamp01(actionTime / Mathf.Max(0.05f, actionDuration)) : 0f;

        void Awake()
        {
            EnsureInitialized();
        }

        void LateUpdate()
        {
            if (!autoAnimate || externallyDriven) return;
            inputVelocity = Vector3.zero;
            inputGrounded = true;
            inputCrouching = false;
            inputSprinting = false;
            inputAiming = false;
            inputPitch = 0f;
            Step(Time.deltaTime);
        }

        void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            renderingEnabled = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            groupVariants = new int[groupCount];
            groupTints = new Color[groupCount];
            for (int i = 0; i < groupCount; i++)
            {
                groupVariants[i] = -1;
                groupTints[i] = Color.white;
            }
            if (hips != null) hipsRest = hips.localPosition;
            if (torso != null) torsoRest = torso.localPosition;
            if (head != null) headRest = head.localPosition;
            if (legLeft != null) legLeftRest = legLeft.localPosition;
            if (legRight != null) legRightRest = legRight.localPosition;
            if (forearmLeft != null && handLeft != null) armLengths = new Vector2(Mathf.Max(0.05f, forearmLeft.localPosition.magnitude), Mathf.Max(0.05f, handLeft.localPosition.magnitude));
            if (shinLeft != null && footLeft != null) legLengths = new Vector2(Mathf.Max(0.05f, shinLeft.localPosition.magnitude), Mathf.Max(0.05f, footLeft.localPosition.magnitude));
            if (flashlight != null) flashlight.enabled = false;
            if (heldRenderer != null) heldRenderer.enabled = false;
            profile = CharacterProfile.Default();
            blinkTimer = UnityEngine.Random.Range(1.5f, 4f);
            CreateLook();
            RefreshVisibility();
            RefreshLook();
        }

        void CreateLook()
        {
            if (!renderingEnabled) return;
            Material source = heldMaterial;
            for (int i = 0; source == null && i < parts.Length; i++)
            {
                if (parts[i].look && parts[i].renderer != null) source = parts[i].renderer.sharedMaterial;
            }
            if (source == null) return;
            lookColors = new Color32[CharacterLook.slotCount];
            CharacterLook.FillFixed(lookColors);
            lookTexture = new Texture2D(CharacterLook.size, CharacterLook.size, TextureFormat.RGBA32, false) { name = "CharacterLook", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            lookMaterial = new Material(source) { name = "CharacterLook", mainTexture = lookTexture };
            lookMaterial.SetColor(baseColorId, Color.white);
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].look && parts[i].renderer != null) parts[i].renderer.sharedMaterial = lookMaterial;
            }
        }

        void OnDestroy()
        {
            if (lookMaterial != null) Destroy(lookMaterial);
            if (lookTexture != null) Destroy(lookTexture);
        }

        public void ApplyProfile(CharacterProfile value)
        {
            EnsureInitialized();
            profile = value.Sanitized();
            RefreshVisibility();
            RefreshLook();
        }

        public void SetClothing(EquipSlot slot, ItemDefinition item)
        {
            EnsureInitialized();
            if (!GroupFor(slot, out CharacterPartGroup group, out int variantCount)) return;
            int index = (int)group;
            int variant = item != null ? StyleFor(item, variantCount) : -1;
            Color tint = item != null ? (Color)item.tint : Color.white;
            if (groupVariants[index] == variant && groupTints[index] == tint) return;
            groupVariants[index] = variant;
            groupTints[index] = tint;
            if (group == CharacterPartGroup.Hat) hatOn = variant >= 0;
            RefreshVisibility();
            RefreshLook();
        }

        public void SetHeldItem(ItemDefinition item)
        {
            EnsureInitialized();
            if (item == heldItem) return;
            heldItem = item;
            holdStyle = StyleOf(item);
            if (actionActive && currentAction != AvatarAction.Use) actionActive = false;
            Mesh mesh = item != null ? item.mesh : null;
            if (heldFilter != null)
            {
                heldFilter.sharedMesh = mesh;
                Transform held = heldFilter.transform;
                held.localPosition = item != null ? item.holdOffset : Vector3.zero;
                held.localRotation = item != null ? Quaternion.Euler(item.holdEuler) : Quaternion.identity;
            }
            if (heldRenderer != null)
            {
                Material material = item != null && item.material != null ? item.material : heldMaterial;
                if (material != null) heldRenderer.sharedMaterial = material;
            }
            SetHeldBolt(item);
            supportReach = ComputeSupportReach(item, mesh);
            UpdateHeldVisibility();
        }

        public void SetFirstPersonMode(bool value)
        {
            EnsureInitialized();
            firstPerson = value;
            ShadowCastingMode mode = value ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            for (int i = 0; i < parts.Length; i++)
            {
                Renderer part = parts[i].renderer;
                if (part != null) part.shadowCastingMode = mode;
            }
            if (heldRenderer != null) heldRenderer.shadowCastingMode = mode;
        }

        public void SetFlashlight(bool on)
        {
            EnsureInitialized();
            flashlightOn = on;
            bool lit = on && !isDead;
            if (flashlight != null && flashlight.enabled != lit) flashlight.enabled = lit;
        }

        public void SetDead(bool dead)
        {
            EnsureInitialized();
            if (dead == isDead) return;
            isDead = dead;
            actionActive = false;
            fireKick = 0f;
            hurtFlinch = 0f;
            deadTime = 0f;
            if (dead)
            {
                deathStyle = UnityEngine.Random.value < 0.6f ? 0 : UnityEngine.Random.value < 0.5f ? 1 : 2;
                deathSide = UnityEngine.Random.value < 0.5f ? -1f : 1f;
                CaptureDeathStart();
            }
            else
            {
                if (rig != null) rig.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                ResetStanceBlends();
                targetsReady = false;
                landDip = 0f;
                landDipVelocity = 0f;
            }
            if (flashlight != null) flashlight.enabled = flashlightOn && !dead;
            UpdateHeldVisibility();
        }

        public void PlayAction(AvatarAction action)
        {
            EnsureInitialized();
            if (isDead) return;
            switch (action)
            {
                case AvatarAction.Fire:
                    fireKick = 1f;
                    return;
                case AvatarAction.Hurt:
                    hurtFlinch = 1f;
                    hurtSide = UnityEngine.Random.value < 0.5f ? -1f : 1f;
                    squint = 0.35f;
                    return;
            }
            currentAction = action;
            actionActive = true;
            actionTime = 0f;
            actionDuration = DurationOf(action);
        }

        public void Animate(
            Vector3 worldVelocity,
            bool grounded,
            bool crouching,
            bool sprinting,
            bool aiming,
            float aimPitch,
            float deltaTime
        )
        {
            EnsureInitialized();
            externallyDriven = true;
            inputVelocity = worldVelocity;
            inputGrounded = grounded;
            inputCrouching = crouching;
            inputSprinting = sprinting;
            inputAiming = aiming;
            inputPitch = aimPitch;
            Step(deltaTime);
        }

        void Step(float deltaTime)
        {
            float dt = Mathf.Clamp(deltaTime, 0f, 0.1f);
            clock += dt;
            UpdateTimers(dt);
            if (!renderingEnabled || rig == null || hips == null || torso == null) return;
            if (isDead)
            {
                PoseDead(dt);
                UpdateEyes(dt);
                UpdateRelic();
                return;
            }
            Vector3 local = transform.InverseTransformDirection(inputVelocity);
            smoothedVelocity = Vector3.Lerp(smoothedVelocity, local, 1f - Mathf.Exp(-14f * dt));
            var planar = new Vector3(smoothedVelocity.x, 0f, smoothedVelocity.z);
            float speed = planar.magnitude;
            bool inAir = !inputGrounded && !swimming;
            crouchBlend = Approach(crouchBlend, inputCrouching && !swimming ? 1f : 0f, 12f, dt);
            sprintBlend = Approach(sprintBlend, inputSprinting && !inAir ? 1f : 0f, 8f, dt);
            aimBlend = Approach(aimBlend, inputAiming ? 1f : 0f, 14f, dt);
            airBlend = Approach(airBlend, inAir ? 1f : 0f, inAir ? 9f : 16f, dt);
            swimBlend = Approach(swimBlend, swimming ? 1f : 0f, 6f, dt);
            UpdateStanceBlends(dt);
            pitchSmoothed = Mathf.Lerp(pitchSmoothed, Mathf.Clamp(inputPitch - tiltPitch, -80f, 80f), 1f - Mathf.Exp(-20f * dt));
            UpdateLanding(inputGrounded || swimming, dt);
            gaitAmount = Approach(gaitAmount, Mathf.Clamp01(speed / 1.1f) * (1f - slideBlend), 10f, dt);
            if (speed > 0.15f) moveDirection = Vector3.Slerp(moveDirection, planar / speed, 1f - Mathf.Exp(-12f * dt));
            gaitPhase = Mathf.Repeat(gaitPhase + speed * dt / Mathf.Max(0.2f, CurrentStride()), 1f);

            float sway = Mathf.Sin(gaitPhase * tau);
            float bobHeight = Mathf.Lerp(0.035f, 0.06f, sprintBlend) * Mathf.Lerp(1f, 0.5f, crouchBlend) * (1f - airBlend);
            float bob = (Mathf.Abs(sway) - 1f) * bobHeight * gaitAmount + 0.008f * Mathf.Sin(clock * 2.1f);
            float hipDrop = crouchDrop * crouchBlend + landDip;
            hips.localPosition = hipsRest + new Vector3(sway * 0.018f * gaitAmount, bob - hipDrop + swimBlend * 0.05f, 0f);
            float pelvisTwist = sway * 7f * gaitAmount * (1f - crouchBlend * 0.5f);
            hips.localRotation = Quaternion.Euler(0f, pelvisTwist, 0f);

            float forward01 = Mathf.Clamp(smoothedVelocity.z / 7f, -0.5f, 1.2f);
            float lean = forward01 * Mathf.Lerp(5f, 14f, sprintBlend) + crouchBlend * 16f + swimBlend * 32f;
            bool holding = holdStyle != HoldStyle.None;
            float pitchShare = (holding ? 0.32f : 0.24f) * (1f - sprintBlend) * (1f - swimBlend);
            float torsoPitch = lean + pitchSmoothed * pitchShare + Mathf.Sin(clock * 2.1f) * 0.8f - hurtFlinch * 12f + PunchLean();
            float styleTwist = (holdStyle == HoldStyle.Rifle ? 16f : holdStyle == HoldStyle.Pistol ? 6f : 0f) * (1f - sprintBlend);
            float torsoYaw = -pelvisTwist * 1.4f + styleTwist + ActionTwist();
            float torsoRoll = -smoothedVelocity.x * 1.2f + hurtFlinch * hurtSide * 7f;
            torso.SetLocalPositionAndRotation(torsoRest, Quaternion.Euler(torsoPitch, torsoYaw, torsoRoll));
            PoseStanceBody(sway);

            if (head != null)
            {
                float headPitch = Mathf.Clamp(pitchSmoothed - pitchSmoothed * pitchShare - lean * 0.85f, -40f, 30f) - hurtFlinch * 10f + HeadActionPitch();
                float idleLook = holding && aimBlend > 0.5f ? 0f : (Mathf.PerlinNoise(clock * 0.25f, 3.7f) - 0.5f) * 14f;
                float headRoll = aimBlend * (holdStyle == HoldStyle.Rifle ? 7f : 0f) - hurtFlinch * hurtSide * 6f;
                head.SetLocalPositionAndRotation(headRest, Quaternion.Euler(headPitch, idleLook - styleTwist * 0.9f, headRoll));
                PoseStanceHead();
            }

            PoseArms(dt);
            PoseLegs();
            UpdateEyes(dt);
            UpdatePonytail(dt);
            UpdateRelic();
            if (flashlight != null && flashlight.enabled) flashlight.transform.rotation = transform.rotation * Quaternion.Euler(pitchSmoothed, 0f, 0f);
        }

        float CurrentStride() => Mathf.Lerp(Mathf.Lerp(walkStride, runStride, sprintBlend) * Mathf.Lerp(1f, 0.7f, crouchBlend), 0.85f, proneBlend);

        void UpdateTimers(float dt)
        {
            if (actionActive)
            {
                actionTime += dt;
                if (actionTime >= actionDuration) actionActive = false;
            }
            fireKick = Mathf.MoveTowards(fireKick, 0f, dt * 9f);
            hurtFlinch = Mathf.MoveTowards(hurtFlinch, 0f, dt * 3.5f);
            squint = Mathf.MoveTowards(squint, 0f, dt);
            UpdateHeldVisibility();
        }

        void UpdateLanding(bool grounded, float dt)
        {
            if (!grounded)
            {
                airTime += dt;
            }
            else
            {
                if (!wasGrounded && airTime > 0.18f) landDipVelocity += Mathf.Clamp(airTime * 1.6f, 0.4f, 1.6f);
                airTime = 0f;
            }
            wasGrounded = grounded;
            float springDt = Mathf.Min(dt, 0.05f);
            landDipVelocity += (-landDip * 170f - landDipVelocity * 22f) * springDt;
            landDip = Mathf.Clamp(landDip + landDipVelocity * springDt, -0.03f, 0.22f);
        }

        void PoseArms(float dt)
        {
            if (armLeft == null || armRight == null || forearmLeft == null || forearmRight == null) return;
            Vector3 shoulderLeft = transform.InverseTransformPoint(armLeft.position);
            Vector3 shoulderRight = transform.InverseTransformPoint(armRight.position);
            poseChest = (shoulderLeft + shoulderRight) * 0.5f + new Vector3(0.09f, -0.04f, 0.05f);
            poseAim = Quaternion.Euler(pitchSmoothed, 0f, 0f);
            float reach = (armLengths.x + armLengths.y) * 0.97f;
            poseGrip = FreeHand(shoulderRight, 1f, reach);
            poseRotation = Quaternion.Euler(-10f, 0f, 0f);
            poseLeft = FreeHand(shoulderLeft, -1f, reach);
            poseRightBend = new Vector3(0.25f, -0.25f, -1f);
            poseLeftBend = new Vector3(-0.25f, -0.25f, -1f);
            poseLeftOnItem = false;
            poseLeftItem = Vector3.zero;
            float t = actionProgress;
            if (proneBlend > 0.001f && (holdStyle != HoldStyle.Rifle && holdStyle != HoldStyle.Pistol)) RestHands();

            switch (holdStyle)
            {
                case HoldStyle.Rifle:
                case HoldStyle.Pistol:
                    PoseGun(t);
                    PoseBoltGun();
                    break;
                case HoldStyle.Cannon:
                    PoseCannon();
                    break;
                case HoldStyle.Melee:
                    poseGrip = poseChest + Vector3.Lerp(new Vector3(0.22f, -0.3f, 0.12f), new Vector3(0.21f, -0.25f, 0.05f), sprintBlend);
                    poseRotation = Quaternion.Slerp(Quaternion.Euler(-55f, 0f, -8f), Quaternion.Euler(-80f, 0f, -10f), sprintBlend);
                    poseRightBend = new Vector3(0.6f, -0.5f, -0.6f);
                    if (actionActive && currentAction == AvatarAction.Swing) ApplySwing(t);
                    break;
                case HoldStyle.Throwable:
                    poseGrip = poseChest + new Vector3(0.19f, -0.25f, 0.17f);
                    poseRotation = Quaternion.Euler(-30f, 0f, 0f);
                    poseRightBend = new Vector3(0.6f, -0.6f, -0.5f);
                    if (actionActive && (currentAction == AvatarAction.Throw || currentAction == AvatarAction.Swing)) ApplyThrow(t);
                    break;
                case HoldStyle.Consumable:
                case HoldStyle.Medical:
                case HoldStyle.Carry:
                    poseGrip = poseChest + new Vector3(0.14f, -0.27f, 0.21f);
                    poseRotation = Quaternion.Euler(-15f, 0f, 0f);
                    poseRightBend = new Vector3(0.5f, -0.7f, -0.5f);
                    if (actionActive && currentAction == AvatarAction.Use) ApplyUse(t);
                    break;
                default:
                    if (actionActive && Punching()) ApplyPunch(t, currentAction == AvatarAction.PunchLeft);
                    break;
            }
            if (holdStyle == HoldStyle.Carry && actionActive && Punching()) ApplyPunch(t, currentAction == AvatarAction.PunchLeft);

            PoseStanceArms();
            if (fireKick > 0f && (holdStyle == HoldStyle.Rifle || holdStyle == HoldStyle.Pistol || holdStyle == HoldStyle.Cannon))
            {
                float kick = fireKick * fireKick;
                bool pistol = holdStyle == HoldStyle.Pistol;
                poseGrip += poseRotation * Vector3.back * ((pistol ? 0.05f : 0.06f) * kick);
                poseRotation *= Quaternion.Euler(-(pistol ? 12f : 6f) * kick, 0f, 0f);
            }

            float sharpness = actionActive ? handSharpness * 2.2f : handSharpness;
            float blend = targetsReady ? 1f - Mathf.Exp(-sharpness * dt) : 1f;
            rightTarget = Vector3.Lerp(rightTarget, poseGrip, blend);
            itemRotation = Quaternion.Slerp(itemRotation, poseRotation, blend);
            rightBend = Vector3.Lerp(rightBend, poseRightBend, blend);
            leftBend = Vector3.Lerp(leftBend, poseLeftBend, blend);
            leftFree = Vector3.Lerp(leftFree, poseLeft, blend);
            leftAttach = targetsReady ? Approach(leftAttach, poseLeftOnItem ? 1f : 0f, 16f, dt) : poseLeftOnItem ? 1f : 0f;

            Vector3 rightWorld = transform.TransformPoint(rightTarget);
            SolveTwoBone(armRight, forearmRight, WristTarget(armRight, rightWorld), transform.TransformDirection(rightBend), armLengths, false);
            if (handRight != null) handRight.localRotation = Quaternion.identity;

            Vector3 leftPoint = leftFree;
            if (holdPoint != null)
            {
                Vector3 gripWorld = rightWorld;
                if (handRight != null)
                {
                    Vector3 along = handRight.position - forearmRight.position;
                    gripWorld = handRight.position + (along.sqrMagnitude > 0.000001f ? along.normalized : Vector3.down) * handLength;
                }
                holdPoint.SetPositionAndRotation(gripWorld, transform.rotation * itemRotation);
                PoseHeldGun(gripWorld);
                if (leftAttach > 0.001f) leftPoint = Vector3.Lerp(leftFree, transform.InverseTransformPoint(holdPoint.TransformPoint(poseLeftItem)), leftAttach);
            }
            Vector3 leftWorld = transform.TransformPoint(leftPoint);
            SolveTwoBone(armLeft, forearmLeft, WristTarget(armLeft, leftWorld), transform.TransformDirection(leftBend), armLengths, false);
            if (handLeft != null) handLeft.localRotation = Quaternion.identity;
            targetsReady = true;
        }

        Vector3 WristTarget(Transform shoulder, Vector3 handWorld)
        {
            Vector3 toHand = handWorld - shoulder.position;
            return handWorld - (toHand.sqrMagnitude > 0.0001f ? toHand.normalized : Vector3.down) * handLength;
        }

        Vector3 FreeHand(Vector3 shoulder, float side, float reach)
        {
            float swingAmplitude = Mathf.Lerp(26f, 50f, sprintBlend) * gaitAmount * (1f - swimBlend);
            float swing = side * Mathf.Cos(gaitPhase * tau) * swingAmplitude + Mathf.Sin(clock * 1.3f + side) * 2f;
            float bendReach = reach * Mathf.Lerp(1f, 0.78f, Mathf.Max(sprintBlend, crouchBlend * 0.6f));
            float radians = swing * Mathf.Deg2Rad;
            var hand = new Vector3(side * (armSpread + 0.16f * airBlend), -Mathf.Cos(radians) * bendReach + airBlend * 0.18f, Mathf.Sin(radians) * bendReach + crouchBlend * 0.1f + sprintBlend * 0.06f);
            if (swimBlend > 0.01f)
            {
                float stroke = clock * 3.2f;
                var paddle = new Vector3(side * (0.18f + 0.16f * Mathf.Cos(stroke)), -0.12f + 0.08f * Mathf.Sin(stroke), 0.34f + 0.16f * Mathf.Cos(stroke));
                hand = Vector3.Lerp(hand, paddle, swimBlend);
            }
            return shoulder + hand;
        }

        void PoseGun(float t)
        {
            bool pistol = holdStyle == HoldStyle.Pistol;
            Vector3 hip = pistol ? new Vector3(0.05f, -0.12f, 0.4f) : new Vector3(0.11f, -0.16f, 0.3f);
            Vector3 ads = pistol ? new Vector3(0.02f, 0.1f, 0.47f) : new Vector3(0.06f, 0.07f, 0.24f);
            Vector3 aimed = poseChest + poseAim * Vector3.Lerp(hip, ads, aimBlend);
            Vector3 sprintGrip = poseChest + (pistol ? new Vector3(0.05f, -0.27f, 0.15f) : new Vector3(0.01f, -0.19f, 0.19f));
            Quaternion sprintRotation = pistol ? Quaternion.Euler(55f, 0f, 0f) : Quaternion.Euler(30f, -38f, 0f);
            float sprintMix = sprintBlend * (1f - aimBlend);
            poseGrip = Vector3.Lerp(aimed, sprintGrip, sprintMix);
            poseRotation = Quaternion.Slerp(poseAim, sprintRotation, sprintMix);
            poseLeftOnItem = true;
            poseLeftItem = pistol ? new Vector3(-0.045f, -0.03f, -0.015f) : new Vector3(-0.015f, -0.035f, supportReach);
            poseRightBend = pistol ? new Vector3(0.5f, -0.8f, -0.1f) : new Vector3(0.75f, -0.55f, -0.2f);
            poseLeftBend = pistol ? new Vector3(-0.5f, -0.8f, -0.1f) : new Vector3(-0.3f, -0.9f, 0f);
            if (actionActive && currentAction == AvatarAction.Reload) ApplyReload(t);
        }

        void ApplyReload(float t)
        {
            float tilt = Smooth(Mathf.InverseLerp(0f, 0.15f, t)) * (1f - Smooth(Mathf.InverseLerp(0.85f, 1f, t)));
            poseGrip = Vector3.Lerp(poseGrip, poseChest + poseAim * new Vector3(0.07f, -0.14f, 0.27f), tilt);
            poseRotation = Quaternion.Slerp(poseRotation, poseRotation * Quaternion.Euler(18f, 0f, -32f), tilt);
            var magazine = new Vector3(0f, -0.13f, Mathf.Max(0.05f, supportReach * 0.35f));
            if (t < 0.12f || t > 0.85f) return;
            if (t < 0.32f)
            {
                poseLeftItem = Vector3.Lerp(poseLeftItem, magazine, Smooth(Mathf.InverseLerp(0.12f, 0.32f, t)));
                return;
            }
            if (t < 0.68f)
            {
                poseLeftOnItem = false;
                float away = Mathf.Sin(Mathf.InverseLerp(0.32f, 0.68f, t) * Mathf.PI);
                poseLeft = poseChest + Vector3.Lerp(new Vector3(-0.11f, -0.19f, 0.25f), new Vector3(-0.31f, -0.35f, 0.05f), away);
                return;
            }
            poseLeftItem = Vector3.Lerp(magazine, poseLeftItem, Smooth(Mathf.InverseLerp(0.68f, 0.85f, t)));
        }

        void ApplySwing(float t)
        {
            Quaternion pitchFrame = Quaternion.Euler(pitchSmoothed * 0.6f, 0f, 0f);
            Vector3 windupPosition = poseChest + pitchFrame * new Vector3(.21f, .24f, -0.2f);
            Vector3 strikePosition = poseChest + pitchFrame * new Vector3(-0.12f, -0.22f, 0.48f);
            Quaternion windupRotation = pitchFrame * Quaternion.Euler(-130f, 18f, -18f);
            Quaternion strikeRotation = pitchFrame * Quaternion.Euler(45f, -22f, 0f);
            if (heldItem != null && heldItem.id == "faca")
            {
                windupPosition = poseChest + pitchFrame * new Vector3(.27f, .03f, -.07f);
                strikePosition = poseChest + pitchFrame * new Vector3(.05f, .12f, .63f);
                windupRotation = pitchFrame * Quaternion.Euler(-50, 12, 20);
                strikeRotation = pitchFrame * Quaternion.Euler(64, -7, 8);
            }
            if (t < .24f)
            {
                float k = Smooth(t / .24f);
                poseGrip = Vector3.Lerp(poseGrip, windupPosition, k);
                poseRotation = Quaternion.Slerp(poseRotation, windupRotation, k);
            }
            else if (t < WeaponController.swingContact)
            {
                float k = EaseIn((t - .24f) / .21f);
                poseGrip = Vector3.Lerp(windupPosition, strikePosition, k);
                poseRotation = Quaternion.Slerp(windupRotation, strikeRotation, k);
            }
            else
            {
                float k = Smooth((t - WeaponController.swingContact) / .55f);
                poseGrip = Vector3.Lerp(strikePosition, poseGrip, k);
                poseRotation = Quaternion.Slerp(strikeRotation, poseRotation, k);
            }
            float guard = Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
            poseLeft = Vector3.Lerp(poseLeft, poseChest + new Vector3(-0.36f, -0.02f, 0.22f), guard * 0.8f);
        }

        void ApplyThrow(float t)
        {
            Quaternion pitchFrame = Quaternion.Euler(pitchSmoothed * 0.5f, 0f, 0f);
            Vector3 windupPosition = poseChest + new Vector3(0.25f, 0.35f, -0.27f);
            Vector3 releasePosition = poseChest + new Vector3(0.03f, 0.11f, -0.03f) + pitchFrame * new Vector3(0f, 0.1f, 0.5f);
            Vector3 followPosition = poseChest + new Vector3(-0.07f, -0.22f, 0.33f);
            Vector3 aimHand = poseChest + new Vector3(-0.31f, 0.11f, 0.37f);
            Vector3 tuckHand = poseChest + new Vector3(-0.39f, -0.27f, 0f);
            Quaternion windupRotation = Quaternion.Euler(-120f, 0f, 0f);
            Quaternion releaseRotation = pitchFrame * Quaternion.Euler(-20f, 0f, 0f);
            Quaternion followRotation = Quaternion.Euler(40f, 0f, 0f);
            if (t < 0.42f)
            {
                float k = Smooth(t / 0.42f);
                poseGrip = Vector3.Lerp(poseGrip, windupPosition, k);
                poseRotation = Quaternion.Slerp(poseRotation, windupRotation, k);
                poseLeft = Vector3.Lerp(poseLeft, aimHand, k);
            }
            else if (t < 0.56f)
            {
                float k = EaseIn((t - 0.42f) / 0.14f);
                poseGrip = Vector3.Lerp(windupPosition, releasePosition, k);
                poseRotation = Quaternion.Slerp(windupRotation, releaseRotation, k);
                poseLeft = Vector3.Lerp(aimHand, tuckHand, k);
            }
            else if (t < 0.78f)
            {
                float k = Smooth((t - 0.56f) / 0.22f);
                poseGrip = Vector3.Lerp(releasePosition, followPosition, k);
                poseRotation = Quaternion.Slerp(releaseRotation, followRotation, k);
                poseLeft = tuckHand;
            }
            else
            {
                float k = Smooth((t - 0.78f) / 0.22f);
                poseGrip = Vector3.Lerp(followPosition, poseGrip, k);
                poseRotation = Quaternion.Slerp(followRotation, poseRotation, k);
                poseLeft = Vector3.Lerp(tuckHand, poseLeft, k);
            }
        }

        void ApplyUse(float t)
        {
            float raise = Smooth(Mathf.InverseLerp(0f, 0.15f, t)) * (1f - Smooth(Mathf.InverseLerp(0.85f, 1f, t)));
            if (holdStyle == HoldStyle.Medical)
            {
                float spin = clock * 7f;
                poseLeft = Vector3.Lerp(poseLeft, poseChest + new Vector3(-0.25f, -0.17f, 0.35f), raise);
                poseLeftBend = new Vector3(-0.4f, -0.8f, -0.3f);
                poseGrip = Vector3.Lerp(poseGrip, poseChest + new Vector3(-0.19f + Mathf.Cos(spin) * 0.07f, -0.13f + Mathf.Sin(spin) * 0.07f, 0.31f), raise);
                poseRotation = Quaternion.Slerp(poseRotation, Quaternion.Euler(0f, -60f, 0f), raise);
                return;
            }
            float chew = Mathf.Sin(clock * 9f) * 0.02f;
            poseGrip = Vector3.Lerp(poseGrip, poseChest + new Vector3(-0.03f, 0.2f + chew, 0.23f), raise);
            poseRotation = Quaternion.Slerp(poseRotation, Quaternion.Euler(-70f, -25f, 0f), raise);
        }

        bool Punching() => currentAction == AvatarAction.PunchLeft || currentAction == AvatarAction.PunchRight || currentAction == AvatarAction.Swing;

        void ApplyPunch(float t, bool left)
        {
            float contact = WeaponController.punchContact;
            Quaternion aim = Quaternion.Euler(pitchSmoothed * 0.6f, 0f, 0f);
            float chestX = poseChest.x - 0.09f;
            Vector3 guardRight = new Vector3(chestX + 0.13f, poseChest.y + 0.03f, poseChest.z + 0.2f);
            Vector3 guardLeft = new Vector3(chestX - 0.13f, poseChest.y + 0.03f, poseChest.z + 0.2f);
            Vector3 jab = new Vector3(chestX, poseChest.y, poseChest.z) + aim * new Vector3(left ? -0.04f : 0.04f, 0.1f, 0.6f);
            Vector3 cocked = left ? guardLeft + new Vector3(-0.02f, -0.03f, -0.05f) : guardRight + new Vector3(0.02f, -0.03f, -0.05f);
            float ready = Smooth(Mathf.InverseLerp(0f, 0.12f, t)) * (1f - Smooth(Mathf.InverseLerp(0.82f, 1f, t)));
            float strike;
            if (t < 0.12f) strike = 0f;
            else if (t < contact) strike = 1f - (1f - Mathf.InverseLerp(0.12f, contact, t)) * (1f - Mathf.InverseLerp(0.12f, contact, t));
            else if (t < contact + 0.12f) strike = 1f;
            else strike = 1f - Smooth(Mathf.InverseLerp(contact + 0.12f, 0.85f, t));
            Vector3 punchHand = Vector3.Lerp(cocked, jab, strike);
            if (left)
            {
                poseLeft = Vector3.Lerp(poseLeft, punchHand, ready);
                poseLeftBend = new Vector3(-0.8f, -0.6f, -0.2f);
                if (holdStyle == HoldStyle.None) poseGrip = Vector3.Lerp(poseGrip, guardRight, ready);
                return;
            }
            poseGrip = Vector3.Lerp(poseGrip, punchHand, ready);
            poseRightBend = new Vector3(0.8f, -0.6f, -0.2f);
            poseLeft = Vector3.Lerp(poseLeft, guardLeft, ready);
        }

        float ActionTwist()
        {
            if (!actionActive) return 0f;
            float t = actionProgress;
            switch (currentAction)
            {
                case AvatarAction.PunchLeft:
                case AvatarAction.PunchRight:
                    return PunchTwist(t, currentAction == AvatarAction.PunchLeft ? 1f : -1f);
                case AvatarAction.Swing:
                    if (holdStyle == HoldStyle.None) return PunchTwist(t, -1f);
                    if (t < .24f) return Smooth(t / .24f) * 22f;
                    if (t < WeaponController.swingContact) return Mathf.Lerp(22f, -28f, EaseIn((t - .24f) / .21f));
                    return Mathf.Lerp(-28f, 0f, Smooth((t - WeaponController.swingContact) / .55f));
                case AvatarAction.Throw:
                    if (t < 0.42f) return Smooth(t / 0.42f) * 30f;
                    if (t < 0.6f) return Mathf.Lerp(30f, -25f, Smooth((t - 0.42f) / 0.18f));
                    return Mathf.Lerp(-25f, 0f, Smooth((t - 0.6f) / 0.4f));
                default:
                    return 0f;
            }
        }

        float PunchLean()
        {
            if (!actionActive || currentAction != AvatarAction.PunchLeft && currentAction != AvatarAction.PunchRight) return 0f;
            float t = actionProgress;
            float contact = WeaponController.punchContact;
            if (t < contact) return 8f * Smooth(Mathf.InverseLerp(0.1f, contact, t));
            return 8f * (1f - Smooth(Mathf.InverseLerp(contact + 0.1f, 1f, t)));
        }

        static float PunchTwist(float t, float direction)
        {
            float contact = WeaponController.punchContact;
            if (t < 0.12f) return -direction * 8f * Smooth(t / 0.12f);
            if (t < contact) return direction * Mathf.Lerp(-8f, 24f, Smooth(Mathf.InverseLerp(0.12f, contact, t)));
            return direction * 24f * (1f - Smooth(Mathf.InverseLerp(contact + 0.1f, 1f, t)));
        }

        float HeadActionPitch()
        {
            if (!actionActive || currentAction != AvatarAction.Use || heldItem == null || heldItem.category != ItemCategory.Drink) return 0f;
            float t = actionProgress;
            return -18f * Smooth(Mathf.InverseLerp(0.1f, 0.3f, t)) * (1f - Smooth(Mathf.InverseLerp(0.8f, 1f, t)));
        }

        void PoseLegs()
        {
            if (legLeft == null || legRight == null || shinLeft == null || shinRight == null) return;
            PoseLeg(legLeft, shinLeft, footLeft, legLeftRest, -1f, 0f);
            PoseLeg(legRight, shinRight, footRight, legRightRest, 1f, 0.5f);
        }

        void PoseLeg(Transform thigh, Transform shin, Transform foot, Vector3 rest, float side, float phaseOffset)
        {
            float phase = Mathf.Repeat(gaitPhase + phaseOffset, 1f);
            float duty = Mathf.Lerp(0.52f, 0.38f, sprintBlend);
            float half = duty * CurrentStride() * 0.5f * gaitAmount;
            float liftHeight = Mathf.Lerp(0.13f, 0.24f, sprintBlend) * Mathf.Lerp(1f, 0.7f, crouchBlend) * gaitAmount;
            float along;
            float lift = 0f;
            float toe = 0f;
            if (phase < duty)
            {
                along = Mathf.Lerp(half, -half, phase / duty);
            }
            else
            {
                float s = (phase - duty) / (1f - duty);
                along = Mathf.Lerp(-half, half, Smooth(s));
                lift = Mathf.Sin(s * Mathf.PI) * liftHeight;
                toe = Mathf.Lerp(28f, -12f, s) * gaitAmount;
            }
            float stagger = crouchBlend * (side < 0f ? 0.07f : -0.09f);
            var target = new Vector3(rest.x + side * (0.02f + crouchBlend * 0.04f), ankleHeight + lift, 0.02f + stagger);
            target += moveDirection * along;
            if (airBlend > 0.001f)
            {
                Vector3 tuck = side < 0f ? new Vector3(0f, 0.3f, 0.14f) : new Vector3(0f, 0.12f, -0.18f);
                target = Vector3.Lerp(target, new Vector3(rest.x, ankleHeight, 0f) + tuck, airBlend);
                toe = Mathf.Lerp(toe, 18f, airBlend);
            }
            if (swimBlend > 0.001f)
            {
                float flutter = Mathf.Sin(clock * 7f + (side < 0f ? 0f : Mathf.PI)) * 0.1f;
                target = Vector3.Lerp(target, new Vector3(rest.x, hipsRest.y - 0.62f + flutter, -0.42f), swimBlend);
                toe = Mathf.Lerp(toe, 55f, swimBlend);
            }
            var bendHint = new Vector3(side * 0.12f, 0f, 1f);
            float footPitch = toe;
            PoseStanceLeg(side, phase, ref target, ref bendHint, ref footPitch);
            Vector3 bend = transform.TransformDirection(bendHint);
            SolveTwoBone(thigh, shin, transform.TransformPoint(target), bend, legLengths, true);
            if (foot != null) foot.rotation = transform.rotation * Quaternion.Euler(footPitch, 0f, 0f);
        }

        void UpdateEyes(float dt)
        {
            if (eyes == null) return;
            blinkTimer -= dt;
            if (blinkTimer <= 0f)
            {
                blinkTime = 0.13f;
                blinkTimer = UnityEngine.Random.Range(2.2f, 5.5f);
            }
            blinkTime = Mathf.Max(0f, blinkTime - dt);
            float open = blinkTime > 0f ? 0.12f : 1f;
            open = Mathf.Min(open, 1f - squint * 1.8f);
            if (aimBlend > 0.5f && holdStyle == HoldStyle.Rifle) open = Mathf.Min(open, 0.7f);
            if (isDead) open = Mathf.Lerp(1f, 0.1f, Mathf.Clamp01(deadTime / 0.4f));
            eyes.localScale = new Vector3(1f, Mathf.Clamp(open, 0.1f, 1f), 1f);
        }

        void UpdatePonytail(float dt)
        {
            if (ponytail == null) return;
            float target = Mathf.Clamp(-smoothedVelocity.z * 6f - airBlend * 18f, -55f, 25f) - crouchBlend * 10f;
            float springDt = Mathf.Min(dt, 0.05f);
            ponytailVelocity += ((target - ponytailAngle) * 90f - ponytailVelocity * 9f) * springDt;
            ponytailAngle += ponytailVelocity * springDt;
            ponytail.localRotation = Quaternion.Euler(ponytailAngle, 0f, Mathf.Sin(gaitPhase * tau) * 8f * gaitAmount);
        }

        void UpdateRelic()
        {
            if (relicAnchor == null || groupVariants[(int)CharacterPartGroup.Relic] < 0) return;
            float angle = clock * 1.6f;
            relicAnchor.localPosition = new Vector3(Mathf.Cos(angle) * 0.42f, 2.02f + Mathf.Sin(clock * 2.4f) * 0.07f, Mathf.Sin(angle) * 0.42f);
            relicAnchor.localRotation = Quaternion.Euler(clock * 40f, clock * 90f, 0f);
        }

        void UpdateHeldVisibility()
        {
            if (heldRenderer == null) return;
            float t = actionProgress;
            bool throwing = actionActive && currentAction == AvatarAction.Throw && t > 0.55f && t < 0.9f;
            bool visible = heldItem != null && heldFilter != null && heldFilter.sharedMesh != null && !isDead && !throwing;
            if (heldRenderer.enabled != visible) heldRenderer.enabled = visible;
        }

        void CaptureDeathStart()
        {
            deathFrom[0] = Local(hips);
            deathFrom[1] = Local(torso);
            deathFrom[2] = Local(head);
            deathFrom[3] = Local(armLeft);
            deathFrom[4] = Local(forearmLeft);
            deathFrom[5] = Local(armRight);
            deathFrom[6] = Local(forearmRight);
            deathFrom[7] = Local(legLeft);
            deathFrom[8] = Local(shinLeft);
            deathFrom[9] = Local(legRight);
            deathFrom[10] = Local(shinRight);
        }

        void PoseDead(float dt)
        {
            deadTime += dt;
            if (tilted) transform.SetLocalPositionAndRotation(Vector3.Lerp(transform.localPosition, Vector3.zero, 1f - Mathf.Exp(-8f * dt)), Quaternion.Slerp(transform.localRotation, Quaternion.identity, 1f - Mathf.Exp(-8f * dt)));
            float fall = FallCurve(Mathf.Clamp01(deadTime / 0.65f));
            float limbs = Smooth(Mathf.Clamp01(deadTime / 0.5f));
            Quaternion rigRotation;
            float lift;
            switch (deathStyle)
            {
                case 1:
                    rigRotation = Quaternion.Euler(86f * fall, 0f, deathSide * 5f * fall);
                    lift = 0.21f;
                    break;
                case 2:
                    rigRotation = Quaternion.Euler(0f, deathSide * 12f * fall, deathSide * 86f * fall);
                    lift = 0.25f;
                    break;
                default:
                    rigRotation = Quaternion.Euler(-86f * fall, 0f, deathSide * 6f * fall);
                    lift = 0.2f;
                    break;
            }
            rig.SetLocalPositionAndRotation(new Vector3(0f, lift * Mathf.Clamp01(fall), 0f), rigRotation);
            hips.localPosition = Vector3.Lerp(hips.localPosition, hipsRest, limbs);
            Pose(hips, 0, Quaternion.identity, limbs);
            Pose(torso, 1, Quaternion.Euler(deathStyle == 1 ? 8f : -6f, deathSide * 8f, 0f), limbs);
            Pose(head, 2, Quaternion.Euler(deathStyle == 0 ? -12f : 6f, deathSide * 42f, deathSide * 8f), limbs);
            Pose(armLeft, 3, Quaternion.Euler(-12f, 0f, -72f), limbs);
            Pose(forearmLeft, 4, Quaternion.Euler(-28f, 0f, 0f), limbs);
            Pose(armRight, 5, Quaternion.Euler(-8f, 0f, 66f), limbs);
            Pose(forearmRight, 6, Quaternion.Euler(-34f, 0f, 0f), limbs);
            Pose(legLeft, 7, Quaternion.Euler(-6f, 0f, -11f), limbs);
            Pose(shinLeft, 8, Quaternion.Euler(16f, 0f, 0f), limbs);
            Pose(legRight, 9, Quaternion.Euler(-14f, 0f, 9f), limbs);
            Pose(shinRight, 10, Quaternion.Euler(26f, 0f, 0f), limbs);
            if (footLeft != null) footLeft.localRotation = Quaternion.Slerp(footLeft.localRotation, Quaternion.Euler(30f, 0f, 0f), limbs);
            if (footRight != null) footRight.localRotation = Quaternion.Slerp(footRight.localRotation, Quaternion.Euler(30f, 0f, 0f), limbs);
        }

        void Pose(Transform bone, int index, Quaternion target, float amount)
        {
            if (bone != null) bone.localRotation = Quaternion.Slerp(deathFrom[index], target, amount);
        }

        void RefreshVisibility()
        {
            if (parts == null || groupVariants == null) return;
            for (int i = 0; i < parts.Length; i++)
            {
                CharacterPart part = parts[i];
                if (part.renderer == null) continue;
                bool visible;
                switch (part.group)
                {
                    case CharacterPartGroup.Body:
                    case CharacterPartGroup.Gear:
                        visible = true;
                        break;
                    case CharacterPartGroup.Face:
                        visible = part.variant == profile.face;
                        break;
                    case CharacterPartGroup.Hair:
                        visible = part.variant == profile.hairStyle && !hatOn;
                        break;
                    case CharacterPartGroup.HairUnderHat:
                        visible = part.variant == profile.hairStyle && hatOn;
                        break;
                    case CharacterPartGroup.Beard:
                        visible = part.variant == profile.beard;
                        break;
                    default:
                        visible = groupVariants[(int)part.group] == part.variant;
                        break;
                }
                if (part.renderer.enabled != visible) part.renderer.enabled = visible;
            }
        }

        void RefreshLook()
        {
            if (lookTexture == null || lookColors == null || groupVariants == null) return;
            Color skin = profile.skin;
            Color hair = profile.hair;
            int shirt = groupVariants[(int)CharacterPartGroup.Shirt];
            int pants = groupVariants[(int)CharacterPartGroup.Pants];
            Color shirtColor = groupTints[(int)CharacterPartGroup.Shirt];
            Color pantsColor = groupTints[(int)CharacterPartGroup.Pants];
            bool sleeves = shirt > 0;
            bool longPants = pants >= 0 && pants != 1;
            Set(CharacterLook.skin, skin);
            Set(CharacterLook.skinShade, CharacterLook.Shade(skin, 0.84f));
            Set(CharacterLook.lip, CharacterLook.Shade(skin, 0.78f));
            Set(CharacterLook.iris, profile.eyes);
            Set(CharacterLook.hair, hair);
            Set(CharacterLook.hairShade, CharacterLook.Shade(hair, 0.74f));
            Set(CharacterLook.brow, CharacterLook.Shade(hair, 0.82f));
            Set(CharacterLook.torso, shirt >= 0 ? shirtColor : skin);
            Set(CharacterLook.upperArmTop, shirt >= 0 ? shirtColor : skin);
            Set(CharacterLook.upperArmLow, sleeves ? shirtColor : skin);
            Set(CharacterLook.forearm, sleeves ? shirtColor : skin);
            Set(CharacterLook.waistBand, pants >= 0 ? pantsColor : underwearBandColor);
            Set(CharacterLook.pelvis, pants >= 0 ? pantsColor : underwearColor);
            Set(CharacterLook.thighTop, pants >= 0 ? pantsColor : underwearColor);
            Set(CharacterLook.thighMid, pants >= 0 ? pantsColor : skin);
            Set(CharacterLook.legLow, longPants ? pantsColor : skin);
            Set(CharacterLook.shin, longPants ? pantsColor : skin);
            Tinted(CharacterLook.shirt, CharacterLook.shirtTrim, CharacterLook.shirtDark, shirtColor);
            Tinted(CharacterLook.pants, CharacterLook.pantsTrim, CharacterLook.pantsDark, pantsColor);
            Tinted(CharacterLook.vest, CharacterLook.vestTrim, -1, groupTints[(int)CharacterPartGroup.Vest]);
            Tinted(CharacterLook.backpack, CharacterLook.backpackTrim, -1, groupTints[(int)CharacterPartGroup.Backpack]);
            Tinted(CharacterLook.hat, CharacterLook.hatTrim, -1, groupTints[(int)CharacterPartGroup.Hat]);
            Tinted(CharacterLook.glasses, CharacterLook.glassesTrim, -1, groupTints[(int)CharacterPartGroup.Glasses]);
            Tinted(CharacterLook.mask, CharacterLook.maskTrim, -1, groupTints[(int)CharacterPartGroup.Mask]);
            lookTexture.SetPixels32(lookColors);
            lookTexture.Apply(false, false);
        }

        void Set(int slot, Color color)
        {
            lookColors[slot] = color;
        }

        void Tinted(int main, int trim, int dark, Color color)
        {
            Set(main, color);
            Set(trim, CharacterLook.Shade(color, 0.76f));
            if (dark >= 0) Set(dark, CharacterLook.Shade(color, 0.58f));
        }

        float DurationOf(AvatarAction action)
        {
            WeaponDefinition weapon = heldItem != null ? heldItem.weapon : null;
            switch (action)
            {
                case AvatarAction.Reload:
                    return weapon != null ? Mathf.Clamp(weapon.reloadTime, 0.4f, 6f) : 1.5f;
                case AvatarAction.Swing:
                    return weapon != null ? Mathf.Min(.6f, .9f / Mathf.Max(.2f, weapon.meleeRate)) : .9f / 2.2f;
                case AvatarAction.PunchLeft:
                case AvatarAction.PunchRight:
                    return .9f / 2.2f;
                case AvatarAction.Throw:
                    return 0.6f;
                case AvatarAction.Use:
                    return heldItem != null ? Mathf.Clamp(heldItem.useTime, 0.4f, 8f) : 1f;
                default:
                    return 0.3f;
            }
        }

        static HoldStyle StyleOf(ItemDefinition item)
        {
            if (item == null) return HoldStyle.None;
            if (item.weapon != null)
            {
                switch (item.weapon.weaponClass)
                {
                    case WeaponClass.Pistol:
                        return HoldStyle.Pistol;
                    case WeaponClass.Melee:
                    case WeaponClass.Tool:
                        return HoldStyle.Melee;
                    case WeaponClass.Throwable:
                        return HoldStyle.Throwable;
                    case WeaponClass.Cannon:
                        return HoldStyle.Cannon;
                    default:
                        return HoldStyle.Rifle;
                }
            }
            switch (item.category)
            {
                case ItemCategory.Melee:
                case ItemCategory.Tool:
                    return HoldStyle.Melee;
                case ItemCategory.Explosive:
                    return HoldStyle.Throwable;
                case ItemCategory.Food:
                case ItemCategory.Drink:
                    return HoldStyle.Consumable;
                case ItemCategory.Medical:
                    return HoldStyle.Medical;
                default:
                    return HoldStyle.Carry;
            }
        }

        static float ComputeSupportReach(ItemDefinition item, Mesh mesh)
        {
            if (item == null || mesh == null) return 0.3f;
            Bounds bounds = mesh.bounds;
            Quaternion rotation = Quaternion.Euler(item.holdEuler);
            float maxZ = 0f;
            for (int i = 0; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? bounds.min.x : bounds.max.x, (i & 2) == 0 ? bounds.min.y : bounds.max.y, (i & 4) == 0 ? bounds.min.z : bounds.max.z);
                maxZ = Mathf.Max(maxZ, (item.holdOffset + rotation * corner).z);
            }
            return Mathf.Clamp(maxZ * 0.55f, 0.16f, 0.42f);
        }

        static bool GroupFor(EquipSlot slot, out CharacterPartGroup group, out int variantCount)
        {
            switch (slot)
            {
                case EquipSlot.Hat:
                    group = CharacterPartGroup.Hat;
                    variantCount = 5;
                    return true;
                case EquipSlot.Glasses:
                    group = CharacterPartGroup.Glasses;
                    variantCount = 2;
                    return true;
                case EquipSlot.Mask:
                    group = CharacterPartGroup.Mask;
                    variantCount = 2;
                    return true;
                case EquipSlot.Shirt:
                    group = CharacterPartGroup.Shirt;
                    variantCount = 3;
                    return true;
                case EquipSlot.Vest:
                    group = CharacterPartGroup.Vest;
                    variantCount = 2;
                    return true;
                case EquipSlot.Backpack:
                    group = CharacterPartGroup.Backpack;
                    variantCount = 3;
                    return true;
                case EquipSlot.Pants:
                    group = CharacterPartGroup.Pants;
                    variantCount = 3;
                    return true;
                case EquipSlot.Relic:
                    group = CharacterPartGroup.Relic;
                    variantCount = 1;
                    return true;
                default:
                    group = CharacterPartGroup.Body;
                    variantCount = 0;
                    return false;
            }
        }

        static int StyleFor(ItemDefinition item, int variantCount)
        {
            int style = item.wornStyle > 0 ? item.wornStyle : GuessStyle(item.id);
            return Mathf.Clamp(style, 0, Mathf.Max(0, variantCount - 1));
        }

        static int GuessStyle(string id)
        {
            switch (id)
            {
                case "jaqueta":
                case "bermuda":
                case "colete_policia":
                case "mochila_militar":
                case "gorro":
                case "mascara_gas":
                    return 1;
                case "moletom":
                case "calca_cargo":
                case "mochila_viagem":
                case "capacete":
                    return 2;
                case "chapeu_cowboy":
                    return 3;
                case "ushanka":
                    return 4;
                default:
                    return 0;
            }
        }

        static void SolveTwoBone(Transform upper, Transform lower, Vector3 target, Vector3 bendHint, Vector2 lengths, bool frontTowardBend)
        {
            float upperLength = lengths.x;
            float lowerLength = lengths.y;
            Vector3 root = upper.position;
            Vector3 toTarget = target - root;
            float distance = toTarget.magnitude;
            Vector3 direction = distance > 0.0001f ? toTarget / distance : Vector3.down;
            distance = Mathf.Clamp(distance, Mathf.Abs(upperLength - lowerLength) + 0.002f, (upperLength + lowerLength) * 0.9995f);
            float cosine = (upperLength * upperLength + distance * distance - lowerLength * lowerLength) / (2f * upperLength * distance);
            float angle = Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f));
            Vector3 bend = bendHint - direction * Vector3.Dot(bendHint, direction);
            if (bend.sqrMagnitude < 0.000001f) bend = Vector3.Cross(direction, Vector3.right);
            if (bend.sqrMagnitude < 0.000001f) bend = Vector3.Cross(direction, Vector3.forward);
            bend.Normalize();
            Vector3 elbow = root + (direction * Mathf.Cos(angle) + bend * Mathf.Sin(angle)) * upperLength;
            Vector3 end = root + direction * distance;
            Vector3 upperDirection = (elbow - root).normalized;
            Vector3 lowerDirection = end - elbow;
            lowerDirection = lowerDirection.sqrMagnitude > 0.000001f ? lowerDirection.normalized : upperDirection;
            Quaternion upperRotation = Quaternion.LookRotation(upperDirection, frontTowardBend ? bend : -bend) * boneFix;
            upper.rotation = upperRotation;
            lower.rotation = Quaternion.FromToRotation(upperDirection, lowerDirection) * upperRotation;
        }

        static Quaternion Local(Transform bone) => bone != null ? bone.localRotation : Quaternion.identity;

        static float Approach(float current, float target, float sharpness, float dt) => Mathf.Lerp(current, target, 1f - Mathf.Exp(-sharpness * dt));

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        static float EaseIn(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t;
        }

        static float FallCurve(float t)
        {
            if (t < 0.72f)
            {
                float k = t / 0.72f;
                return k * k;
            }
            float bounce = (t - 0.72f) / 0.28f;
            return 1f - Mathf.Sin(bounce * Mathf.PI) * 0.07f * (1f - bounce);
        }
    }
}
