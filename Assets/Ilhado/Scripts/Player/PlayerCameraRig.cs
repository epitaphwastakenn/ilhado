using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(50)]
    public partial class PlayerCameraRig : MonoBehaviour
    {
        public Camera worldCamera;
        public Camera viewModelCamera;
        public Transform viewModelRoot;
        public Light flashlight;
        public Vector3 thirdPersonOffset = new Vector3(0.55f, 0.3f, -2.6f);
        public Vector3 thirdPersonAimOffset = new Vector3(0.62f, 0.16f, -1.45f);
        public float collisionRadius = 0.22f;
        public float collisionMargin = 0.08f;
        public float collisionReturnSpeed = 3f;
        public float minimumThirdPersonDistance = 0.55f;
        public float sprintFovKick = 8f;
        public float fovSharpness = 24f;
        public float sprintFovSharpness = 7f;
        public float thirdPersonAdsShare = 0.5f;
        public float maxShakeAngle = 3f;
        public float shakeDecay = 2.5f;
        public float shakeFrequency = 20f;
        public float landingDipPerSpeed = 0.22f;
        public float landingDipMaxSpeed = 4f;
        public float landingDipStiffness = 196f;
        public float landingDipDamping = 28f;
        public float leanRoll = 12f;
        public float leanShoulder = 0.32f;
        public float shoulderSharpness = 11f;
        public float proneLift = 0.4f;
        public float slideRoll = 4.5f;
        public float slideRushRoll = 3f;
        public float slideFovKick = 9f;
        public float slideTremble = 0.16f;
        public float limpDip = 0.075f;
        public float limpRoll = 1.6f;
        public float deathRoll = 70f;
        public float deathDropTime = 0.7f;
        public float deathOrbitDelay = 1.1f;
        public float deathOrbitDistance = 4.2f;
        public float deathOrbitPitch = 26f;
        public float deathOrbitSpeed = 9f;

        public bool isActive { get; private set; }
        public bool held
        {
            get => fixedView;
            set
            {
                fixedView = value;
                fixedPlace = transform.position;
                fixedTurn = transform.rotation;
            }
        }
        public bool isThirdPerson => (chosenThirdPerson || agent != null && agent.motor != null && agent.motor.isTossed) && !ScopeOpen();
        public bool isDeathCamera { get; private set; }
        public float trauma { get; private set; }
        public Vector3 eyePosition => EyePosition(false);
        public float shoulderSide { get; private set; } = 1f;

        PlayerAgent agent;
        AudioListener listener;
        bool fixedView;
        Vector3 fixedPlace;
        Quaternion fixedTurn;
        readonly RaycastHit[] hits = new RaycastHit[24];
        float shakeSeed;
        const float punchPace = 21f;
        const float punchKick = 57f;
        Vector3 punchTurn;
        Vector3 punchSpeed;
        float dipOffset;
        float dipVelocity;
        float currentFov;
        float sprintKick;
        float collisionFraction = 1f;
        float offsetLength = 1f;
        float deathStart = -1f;
        float deathYaw;
        bool diedInThirdPerson;
        bool viewModelShown = true;
        bool firstPersonApplied;
        bool firstPersonKnown;
        int aimPointFrame = -1;
        float aimPointDistance;
        Vector3 aimPointCached;
        float shoulder = 1f;

        void Awake()
        {
            agent = GetComponentInParent<PlayerAgent>();
            shakeSeed = Random.Range(0f, 100f);
            currentFov = GameSettings.fieldOfView;
            if (worldCamera != null) listener = worldCamera.GetComponent<AudioListener>();
        }

        void OnDestroy()
        {
            Deactivate();
        }

        public void Activate()
        {
            if (agent == null) agent = GetComponentInParent<PlayerAgent>();
            isActive = true;
            handKnown = false;
            chosenThirdPerson = GameSettings.thirdPerson;
            if (worldCamera != null)
            {
                worldCamera.enabled = true;
                worldCamera.fieldOfView = GameSettings.fieldOfView;
            }
            if (viewModelCamera != null)
            {
                viewModelCamera.cullingMask = Layers.viewModelMask;
                viewModelCamera.enabled = true;
            }
            if (listener == null && worldCamera != null) listener = worldCamera.GetComponent<AudioListener>();
            if (listener != null) listener.enabled = true;
            viewModelShown = true;
            firstPersonKnown = false;
            Snap();
        }

        public void Deactivate()
        {
            if (!isActive) return;
            isActive = false;
            if (worldCamera != null) worldCamera.enabled = false;
            if (viewModelCamera != null) viewModelCamera.enabled = false;
            if (listener != null) listener.enabled = false;
            if (flashlight != null) flashlight.enabled = false;
        }

        public void Snap()
        {
            collisionFraction = TargetCollisionFraction(PivotPosition(false), ViewRotation());
            dipOffset = 0f;
            dipVelocity = 0f;
            deathStart = -1f;
            isDeathCamera = false;
        }

        public void AddShake(float amount)
        {
            if (amount <= 0f) return;
            trauma = Mathf.Clamp01(trauma + amount);
        }

        public void Punch(Vector3 push)
        {
            punchSpeed += push * punchKick;
        }

        public void ShakeAtLeast(float amount)
        {
            if (amount > trauma) trauma = Mathf.Clamp01(amount);
        }

        public void AddLandingDip(float fallSpeed)
        {
            dipVelocity -= Mathf.Min(fallSpeed * landingDipPerSpeed, landingDipMaxSpeed);
        }

        public void SetFlashlight(bool on)
        {
            bool value = on && isActive;
            if (flashlight != null && flashlight.enabled != value) flashlight.enabled = value;
        }

        public void SetThirdPerson(bool value)
        {
            if (chosenThirdPerson == value) return;
            chosenThirdPerson = value;
            GameSettings.thirdPerson = value;
            collisionFraction = TargetCollisionFraction(PivotPosition(false), ViewRotation());
        }

        public Ray AimRay()
        {
            if (VehicleAim(out Ray vehicleRay)) return vehicleRay;
            Quaternion view = ViewRotation();
            Vector3 forward = view * Vector3.forward;
            Vector3 eye = EyePosition(false);
            if (!isActive || !isThirdPerson || !IsAlive()) return new Ray(eye, forward);
            Vector3 cameraPosition = ThirdPersonPosition(PivotPosition(false), view, collisionFraction);
            float along = Vector3.Dot(eye - cameraPosition, forward);
            return new Ray(cameraPosition + forward * Mathf.Max(0f, along), forward);
        }

        public Vector3 AimPoint(float maxDistance)
        {
            maxDistance = Mathf.Max(0.1f, maxDistance);
            if (aimPointFrame == Time.frameCount && Mathf.Approximately(aimPointDistance, maxDistance)) return aimPointCached;
            Ray ray = AimRay();
            Vector3 point = ray.origin + ray.direction * maxDistance;
            float best = maxDistance;
            int count = Physics.RaycastNonAlloc(ray, hits, maxDistance, Layers.shootMask, QueryTriggerInteraction.Ignore);
            Transform root = agent != null ? agent.transform : transform.root;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hits[i];
                if (hit.collider == null || hit.distance >= best || hit.collider.transform.IsChildOf(root) || Vehicle.Carries(hit.collider, root)) continue;
                best = hit.distance;
                point = hit.point;
            }
            aimPointFrame = Time.frameCount;
            aimPointDistance = maxDistance;
            aimPointCached = point;
            return point;
        }

        void Update()
        {
            if (!isActive || agent == null) return;
            if (GameInput.perspectivePressed && IsAlive() && !ToggleVehicleView()) SetThirdPerson(!chosenThirdPerson);
        }

        void LateUpdate()
        {
            if (fixedView) transform.SetPositionAndRotation(fixedPlace, fixedTurn);
            if (!isActive || fixedView || agent == null || agent.motor == null) return;
            float dt = Time.deltaTime;
            ApplyHand();
            if (VehicleView(dt)) return;
            trauma = Mathf.Max(0f, trauma - shakeDecay * dt);
            float springDt = Mathf.Min(dt, 0.05f);
            StepPunch(dt);
            dipVelocity += (-dipOffset * landingDipStiffness - dipVelocity * landingDipDamping) * springDt;
            dipOffset = Mathf.Clamp(dipOffset + dipVelocity * springDt, -0.3f, 0.1f);
            bool alive = IsAlive();
            UpdateShoulder(dt, alive);
            UpdateScopeSlide(dt, alive);
            UpdateGlide(dt, alive);
            UpdateMount(dt);
            Quaternion view = ViewRotation();
            Vector3 eye = EyePosition(true);
            Vector3 pivot = PivotPosition(true);
            Vector3 position;
            Quaternion rotation;
            float roll = 0f;
            bool hideBody;
            bool showViewModel;
            if (alive)
            {
                deathStart = -1f;
                isDeathCamera = false;
                if (isThirdPerson)
                {
                    float target = TargetCollisionFraction(pivot, view);
                    float fullDistance = Mathf.Max(0.001f, offsetLength);
                    collisionFraction = target < collisionFraction ? target : Mathf.MoveTowards(collisionFraction, target, collisionReturnSpeed * dt / Mathf.Max(0.5f, fullDistance));
                    position = ThirdPersonPosition(pivot, view, collisionFraction);
                    rotation = view;
                    roll = FirstPersonRoll() * scopeEase;
                    hideBody = collisionFraction * fullDistance < minimumThirdPersonDistance + (agent.motor.isDiving ? 0.6f : 0f);
                    showViewModel = false;
                }
                else
                {
                    position = eye;
                    rotation = view;
                    roll = FirstPersonRoll();
                    hideBody = true;
                    showViewModel = true;
                }
            }
            else
            {
                DeathPose(eye, view, out position, out rotation, out roll, out hideBody);
                showViewModel = false;
            }
            transform.SetPositionAndRotation(position, rotation);
            if (worldCamera != null)
            {
                worldCamera.transform.localRotation = ShakeRotation(roll);
                UpdateFov(dt, alive);
            }
            SetViewModelVisible(showViewModel);
            SetBodyHidden(hideBody);
        }

        void DeathPose(Vector3 eye, Quaternion view, out Vector3 position, out Quaternion rotation, out float roll, out bool hideBody)
        {
            if (deathStart < 0f)
            {
                deathStart = Time.time;
                deathYaw = agent.motor.yaw;
                diedInThirdPerson = isThirdPerson;
                isDeathCamera = true;
            }
            float elapsed = Time.time - deathStart;
            Vector3 feet = FeetPosition();
            Vector3 startPosition;
            Quaternion startRotation;
            if (diedInThirdPerson)
            {
                startPosition = ThirdPersonPosition(feet + Vector3.up * agent.motor.eyeHeight, view, collisionFraction);
                startRotation = view;
                roll = 0f;
            }
            else
            {
                float fall = Mathf.Clamp01(elapsed / Mathf.Max(0.05f, deathDropTime));
                fall = fall * fall * (3f - 2f * fall);
                startPosition = eye;
                startRotation = view;
                roll = fall * deathRoll;
            }
            float delay = diedInThirdPerson ? 0.25f : deathOrbitDelay;
            float orbit = Mathf.Clamp01((elapsed - delay) / 1.3f);
            orbit = orbit * orbit * (3f - 2f * orbit);
            Vector3 pivot = feet + Vector3.up * 0.6f;
            Quaternion orbitRotation = Quaternion.Euler(deathOrbitPitch, deathYaw + 25f + elapsed * deathOrbitSpeed, 0f);
            Vector3 offset = orbitRotation * new Vector3(0f, 0f, -deathOrbitDistance);
            float distance = deathOrbitDistance;
            if (Physics.SphereCast(pivot, collisionRadius, offset.normalized, out RaycastHit hit, deathOrbitDistance, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore)) distance = Mathf.Max(0.4f, hit.distance - collisionMargin);
            Vector3 orbitPosition = pivot + offset.normalized * distance;
            Quaternion lookRotation = Quaternion.LookRotation(pivot - orbitPosition, Vector3.up);
            position = Vector3.Lerp(startPosition, orbitPosition, orbit);
            rotation = Quaternion.Slerp(startRotation, lookRotation, orbit);
            roll *= 1f - orbit;
            hideBody = !diedInThirdPerson && orbit < 0.3f;
        }

        float TargetCollisionFraction(Vector3 eye, Quaternion view)
        {
            Vector3 offset = view * CurrentOffset();
            offsetLength = offset.magnitude;
            if (offsetLength < 0.001f) return 1f;
            Vector3 direction = offset / offsetLength;
            if (!Physics.SphereCast(eye, collisionRadius, direction, out RaycastHit hit, offsetLength, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore)) return 1f;
            return Mathf.Clamp01((hit.distance - collisionMargin) / offsetLength);
        }

        Vector3 ThirdPersonPosition(Vector3 eye, Quaternion view, float fraction)
        {
            Vector3 position = eye + view * CurrentOffset() * Mathf.Clamp01(fraction);
            return agent != null && agent.motor != null ? agent.motor.DryView(position) : position;
        }

        Vector3 CurrentOffset()
        {
            float aim = agent != null && agent.weapon != null ? Mathf.Clamp01(agent.weapon.aimBlend) : 0f;
            Vector3 offset = Vector3.Lerp(thirdPersonOffset, thirdPersonAimOffset, aim);
            offset.x = offset.x * shoulder + (agent != null && agent.motor != null ? agent.motor.lean * leanShoulder : 0f);
            offset = Vector3.Lerp(offset, new Vector3(offset.x * 1.3f, glideRise, offset.z * glideReach), glideView * (1f - aim));
            return MountOffset(offset, aim) * (1f - scopeEase);
        }

        Quaternion ViewRotation()
        {
            if (agent == null || agent.motor == null) return transform.rotation;
            return Quaternion.Euler(agent.motor.pitch, agent.motor.yaw, 0f);
        }

        Vector3 FeetPosition() => agent != null ? agent.transform.position : transform.position;

        float EyeHeight() => agent != null && agent.motor != null ? agent.motor.currentEyeHeight : 1.6f;

        Vector3 EyePosition(bool withDip) => FeetPosition() + Vector3.up * (EyeHeight() + (withDip ? DipHeight() : 0f)) + (agent != null && agent.motor != null ? agent.motor.eyeOffset : Vector3.zero);

        Vector3 PivotPosition(bool withDip) => scopeEase > 0f ? Vector3.Lerp(ShoulderPivot(withDip), EyePosition(withDip), scopeEase) : ShoulderPivot(withDip);

        Vector3 ShoulderPivot(bool withDip) => FeetPosition() + Vector3.up * (EyeHeight() + (withDip ? DipHeight() : 0f) + (agent != null && agent.motor != null ? agent.motor.proneBlend * proneLift + agent.motor.swimLift : 0f));

        float DipHeight() => dipOffset - (agent != null && agent.motor != null ? agent.motor.limpWave * limpDip : 0f);

        void UpdateShoulder(float dt, bool alive)
        {
            bool building = agent.buildTool != null && agent.buildTool.isActive;
            float axis = alive && !building ? GameInput.leanAxis : 0f;
            if (Mathf.Abs(axis) > 0.3f) shoulderSide = Mathf.Sign(axis);
            shoulder = Mathf.Lerp(shoulder, shoulderSide, 1f - Mathf.Exp(-shoulderSharpness * dt));
        }

        bool IsAlive() => agent == null || agent.vitals == null || agent.vitals.isAlive || (agent.motor != null && agent.motor.respawnPending);

        void StepPunch(float dt)
        {
            float fade = Mathf.Exp(-punchPace * dt);
            Vector3 pull = (punchSpeed + punchTurn * punchPace) * dt;
            punchTurn = (punchTurn + pull) * fade;
            punchSpeed = (punchSpeed - pull * punchPace) * fade;
        }

        Quaternion ShakeRotation(float roll)
        {
            float amount = trauma * maxShakeAngle;
            float time = Time.time * shakeFrequency;
            float x = amount * (Mathf.PerlinNoise(shakeSeed, time) * 2f - 1f);
            float y = amount * (Mathf.PerlinNoise(shakeSeed + 31.7f, time) * 2f - 1f);
            float z = amount * 0.6f * (Mathf.PerlinNoise(shakeSeed + 67.3f, time) * 2f - 1f);
            float share = isThirdPerson ? 0.45f : 1f;
            return Quaternion.Euler(x + punchTurn.x * share, y + punchTurn.y * share, z + roll + punchTurn.z * share);
        }

        void UpdateFov(float dt, bool alive)
        {
            float baseFov = GameSettings.fieldOfView;
            float multiplier = alive ? Mathf.Clamp(agent.motor.fovMultiplier, 0.04f, 2f) : 1f;
            multiplier = Mathf.Lerp(1f, multiplier, zoomShare);
            currentFov = Mathf.Lerp(currentFov, baseFov * multiplier, 1f - Mathf.Exp(-fovSharpness * dt));
            bool sprinting = alive && (agent.motor.isSprinting || agent.motor.isSliding);
            sprintKick = Mathf.Lerp(sprintKick, sprinting ? sprintFovKick + agent.motor.slideRush * slideFovKick : 0f, 1f - Mathf.Exp(-sprintFovSharpness * dt));
            if (alive && agent.motor.isSliding && agent.motor.slideRush > 0.2f) ShakeAtLeast(slideTremble * agent.motor.slideRush);
            worldCamera.fieldOfView = Mathf.Clamp(currentFov + sprintKick + fallKick, 4f, 150f);
        }

        void SetViewModelVisible(bool visible)
        {
            if (viewModelCamera == null || viewModelShown == visible) return;
            viewModelShown = visible;
            viewModelCamera.cullingMask = visible ? Layers.viewModelMask : 0;
            viewModelCamera.enabled = visible && isActive;
        }

        void SetBodyHidden(bool hidden)
        {
            if (agent == null || agent.model == null) return;
            if (firstPersonKnown && firstPersonApplied == hidden) return;
            firstPersonKnown = true;
            firstPersonApplied = hidden;
            agent.model.SetFirstPersonMode(hidden);
        }
    }
}
