using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum PlayerStance : byte
    {
        Standing,
        Crouching,
        Prone,
        Sliding
    }

    public partial class PlayerMotor
    {
        public const byte flagProne = 32;
        public const byte flagSliding = 64;

        public float leanDistance = 0.45f;
        public float leanDrop = 0.08f;
        public float leanRadius = 0.17f;
        public float leanTime = 0.09f;
        public float proneHeight = 0.56f;
        public float proneEyeHeight = 0.36f;
        public float proneEyeForward = 0.3f;
        public float proneSpeed = 1.35f;
        public float proneTransitionSpeed = 3.4f;
        public float proneSpread = 0.65f;
        public float slideHeight = 1f;
        public float slideEyeHeight = 0.7f;
        public float limpSpeed = 0.72f;

        public NetworkVariable<sbyte> leanTarget = new NetworkVariable<sbyte>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        public bool isProne => simulating ? stance == PlayerStance.Prone : (moveFlags.Value & flagProne) != 0;
        public bool isSliding => simulating ? stance == PlayerStance.Sliding : (moveFlags.Value & flagSliding) != 0;
        public bool isLimping => agent != null && agent.vitals != null && agent.vitals.isLegBroken && !agent.vitals.isNumb;
        public float lean => leanAmount;
        public float proneBlend { get; private set; }
        public float slideBlend { get; private set; }
        public float limpWave { get; private set; }
        public Vector3 groundNormal { get; private set; } = Vector3.up;
        public float groundGap { get; private set; }
        public Vector3 eyeOffset { get; private set; }
        public float stanceSpread => isProne ? proneSpread : isCrouching ? 0.85f : 1f;
        public float lastFallHeight { get; private set; }

        PlayerStance stance;
        CapsuleCollider bodyProxy;
        float leanAmount;
        float leanVelocity;
        bool crouchWasHeld;
        bool jumpRequested;
        bool limpStep;
        float nextStanceNotice;
        float fallPeak;
        float lastDownSpeed;
        float proneRoom = 1f;

        void CreateProxy()
        {
            var proxy = new GameObject("BodyProxy") { layer = gameObject.layer };
            proxy.transform.SetParent(transform, false);
            bodyProxy = proxy.AddComponent<CapsuleCollider>();
            bodyProxy.excludeLayers = ~0;
            bodyProxy.enabled = false;
        }

        void ResetStance()
        {
            stance = PlayerStance.Standing;
            leanAmount = 0f;
            leanVelocity = 0f;
            proneBlend = 0f;
            ResetSlide();
            groundNormal = Vector3.up;
            eyeOffset = Vector3.zero;
            fallPeak = transform.position.y;
            lastDownSpeed = 0f;
            if (bodyProxy != null) bodyProxy.enabled = false;
            SetHeight(standHeight);
        }

        void UpdateStance(float dt, bool control)
        {
            bool crouchHeld = control && GameInput.crouchHeld && !localSwimming;
            bool crouchPressed = crouchHeld && !crouchWasHeld;
            crouchWasHeld = crouchHeld;
            jumpRequested = control && GameInput.jumpPressed;
            bool proneRequested = control && GameInput.pronePressed;
            BuildTool tool = agent != null ? agent.buildTool : null;
            bool building = tool != null && tool.isActive;
            if (localSwimming)
            {
                if (stance != PlayerStance.Standing && (diving || Fits(standHeight))) stance = PlayerStance.Standing;
            }
            else if (stance == PlayerStance.Prone)
            {
                bool wantsUp = proneRequested || jumpRequested || crouchPressed || building;
                jumpRequested = false;
                if (wantsUp && !LeaveProne(crouchHeld) && building) tool.Cancel();
            }
            else if (proneRequested && !building && localGrounded)
            {
                stance = PlayerStance.Prone;
                proneRoom = 1f;
            }
            else if (stance == PlayerStance.Sliding)
            {
                if (!crouchHeld || airTime > 0.4f || isInWater) EndSlide();
            }
            else if (crouchHeld && localGrounded && ShouldSlide(crouchPressed))
            {
                StartSlide(false);
            }
            else if (crouchHeld)
            {
                stance = PlayerStance.Crouching;
            }
            else if (stance == PlayerStance.Crouching && Fits(standHeight))
            {
                stance = PlayerStance.Standing;
            }
            float target = diving ? diveHeight : HeightOf(stance);
            float speed = stance == PlayerStance.Prone || currentHeight < crouchHeight - 0.01f ? proneTransitionSpeed : crouchTransitionSpeed;
            if (stance == PlayerStance.Sliding) speed = crouchTransitionSpeed;
            if (Mathf.Abs(currentHeight - target) > 0.0001f) SetHeight(Mathf.MoveTowards(currentHeight, target, speed * dt));
        }

        float HeightOf(PlayerStance value)
        {
            switch (value)
            {
                case PlayerStance.Crouching: return crouchHeight;
                case PlayerStance.Prone: return proneHeight;
                case PlayerStance.Sliding: return slideHeight;
                default: return standHeight;
            }
        }

        float EyeHeightOf(PlayerStance value)
        {
            switch (value)
            {
                case PlayerStance.Crouching: return crouchEyeHeight;
                case PlayerStance.Prone: return proneEyeHeight;
                case PlayerStance.Sliding: return slideEyeHeight;
                default: return eyeHeight;
            }
        }

        bool LeaveProne(bool crouchHeld)
        {
            if (isLimping)
            {
                StanceNotice("Perna quebrada: você ainda não consegue levantar");
                return false;
            }
            if (!crouchHeld && Fits(standHeight)) stance = PlayerStance.Standing;
            else if (Fits(crouchHeight)) stance = PlayerStance.Crouching;
            else
            {
                StanceNotice("Sem espaço para levantar aqui");
                return false;
            }
            return true;
        }

        void StanceNotice(string text)
        {
            if (Time.time < nextStanceNotice) return;
            nextStanceNotice = Time.time + 2f;
            GameEvents.Notify(text, UiTheme.bad);
        }

        bool Fits(float height)
        {
            if (height <= currentHeight) return true;
            float radius = body.radius;
            Vector3 feet = transform.position;
            Vector3 bottom = feet + Vector3.up * Mathf.Max(standRadius, currentHeight - radius);
            Vector3 top = feet + Vector3.up * Mathf.Max(standRadius, height - standRadius);
            return !Physics.CheckCapsule(bottom, top, standRadius * 0.86f, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        void SenseGround()
        {
            Vector3 origin = transform.position + Vector3.up * 0.5f;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 1.4f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.4f)
            {
                groundNormal = hit.normal;
                groundGap = isGrounded ? Mathf.Clamp(transform.position.y - hit.point.y, 0f, 0.35f) : 0f;
                return;
            }
            groundNormal = Vector3.up;
            groundGap = 0f;
        }

        void UpdateLean(float dt, bool control)
        {
            float axis = control && CanLean() ? GameInput.leanAxis : 0f;
            float target = Mathf.Abs(axis) > 0.01f ? axis * LeanRoom(axis) : 0f;
            leanAmount = Mathf.SmoothDamp(leanAmount, target, ref leanVelocity, leanTime, 20f, dt);
            if (Mathf.Abs(leanAmount) < 0.002f && target == 0f) leanAmount = 0f;
            if (leanAmount != 0f && target == 0f)
            {
                float room = LeanRoom(leanAmount);
                leanAmount = Mathf.Clamp(leanAmount, -room, room);
            }
            sbyte sent = (sbyte)Mathf.RoundToInt(target * 100f);
            if (sent == leanTarget.Value || (sent != 0 && Mathf.Abs(sent - leanTarget.Value) < 5)) return;
            leanTarget.Value = sent;
        }

        bool CanLean()
        {
            if (localSwimming || localSprinting || stance == PlayerStance.Sliding || stance == PlayerStance.Prone) return false;
            return agent == null || agent.buildTool == null || !agent.buildTool.isActive;
        }

        float LeanRoom(float side)
        {
            Vector3 eye = transform.position + Vector3.up * currentEyeHeight;
            Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * (side < 0f ? Vector3.left : Vector3.right);
            if (!Physics.SphereCast(eye, leanRadius, direction, out RaycastHit hit, leanDistance, Layers.groundMask, QueryTriggerInteraction.Ignore)) return 1f;
            return Mathf.Clamp01((hit.distance - 0.02f) / leanDistance);
        }

        void UpdateBody(float dt)
        {
            bool prone = isProne;
            bool sliding = isSliding;
            proneBlend = Mathf.MoveTowards(proneBlend, prone ? 1f : 0f, dt * 3.2f);
            slideBlend = Mathf.MoveTowards(slideBlend, sliding ? 1f : 0f, dt * 6f);
            TrackRush(dt, sliding, new Vector2(velocity.x, velocity.z).magnitude);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 offset = turn * new Vector3(leanAmount * leanDistance, -leanAmount * leanAmount * leanDrop, 0f);
            if (prone || sliding) SenseGround();
            if (proneBlend > 0.001f)
            {
                Vector3 forward = Vector3.ProjectOnPlane(turn * Vector3.forward, groundNormal).normalized;
                Vector3 eye = transform.position + Vector3.up * currentEyeHeight;
                float room = Physics.SphereCast(eye, 0.14f, forward, out RaycastHit hit, proneEyeForward, Layers.groundMask, QueryTriggerInteraction.Ignore) ? Mathf.Clamp01((hit.distance - 0.02f) / proneEyeForward) : 1f;
                proneRoom = Mathf.Min(room, Mathf.MoveTowards(proneRoom, room, dt * 4f));
                offset += forward * (proneEyeForward * proneRoom * Smooth01(proneBlend));
            }
            eyeOffset = offset;
            UpdateProxy(prone, sliding, turn);
        }

        void UpdateProxy(bool prone, bool sliding, Quaternion turn)
        {
            if (bodyProxy == null || SeatProxy()) return;
            bool wanted = body != null && body.enabled;
            if (bodyProxy.enabled != wanted)
            {
                bodyProxy.enabled = wanted;
                if (wanted) Physics.IgnoreCollision(body, bodyProxy, true);
            }
            if (!wanted) return;
            Vector3 from;
            Vector3 to;
            float radius;
            if (prone)
            {
                from = new Vector3(0f, 0.14f, -1.12f);
                to = new Vector3(0f, 0.4f, 0.24f);
                radius = 0.21f;
            }
            else if (isDiving)
            {
                from = new Vector3(0f, Mathf.Lerp(0.05f, 0.46f, swimEffort), Mathf.Lerp(-0.7f, -1.15f, swimEffort));
                to = new Vector3(0f, 0.6f, 0.1f);
                radius = 0.24f;
            }
            else if (sliding)
            {
                from = new Vector3(0f, 0.2f, 0.62f);
                to = new Vector3(0f, 0.72f, -0.3f);
                radius = 0.22f;
            }
            else
            {
                from = new Vector3(0f, 0.41f, 0f);
                to = new Vector3(leanAmount * leanDistance, Mathf.Max(0.41f, currentEyeHeight + 0.02f), 0f);
                radius = 0.23f;
            }
            Quaternion tilt = prone || sliding ? Quaternion.FromToRotation(Vector3.up, groundNormal) * turn : turn;
            Vector3 axis = tilt * (to - from);
            Transform proxy = bodyProxy.transform;
            proxy.SetPositionAndRotation(transform.position + tilt * ((from + to) * 0.5f), Quaternion.FromToRotation(Vector3.up, axis));
            bodyProxy.radius = radius;
            bodyProxy.height = axis.magnitude + radius * 2f;
        }

        public bool IsHeadPoint(Vector3 point)
        {
            Vector3 local = Quaternion.Inverse(Quaternion.Euler(0f, yaw, 0f)) * (point - transform.position);
            if (isSeated) return (point - HeadCenter()).sqrMagnitude <= 0.34f * 0.34f;
            if (isDiving) return (point - HeadCenter()).sqrMagnitude <= 0.32f * 0.32f;
            if (isProne) return local.z >= 0.06f && (point - ProneHead()).sqrMagnitude <= 0.36f * 0.36f;
            if (isSliding) return local.y >= 0.66f;
            if (Mathf.Abs(leanAmount) > 0.12f)
            {
                var head = new Vector3(leanAmount * leanDistance, currentEyeHeight, 0f);
                return local.y >= currentEyeHeight - 0.24f && (local - head).sqrMagnitude <= 0.34f * 0.34f;
            }
            return local.y >= (isCrouching ? DamageSystem.crouchHeadHeight : DamageSystem.headHeight);
        }

        public Vector3 HeadCenter()
        {
            if (isProne) return ProneHead();
            if (isSliding) return transform.position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0.8f, -0.32f);
            return transform.position + Vector3.up * currentEyeHeight + eyeOffset;
        }

        Vector3 ProneHead()
        {
            Quaternion tilt = Quaternion.FromToRotation(Vector3.up, groundNormal) * Quaternion.Euler(0f, yaw, 0f);
            return transform.position + tilt * new Vector3(0f, 0.38f, 0.26f);
        }

        void TrackFall(bool wasGrounded, bool grounded, float startY, float downSpeed)
        {
            float y = transform.position.y;
            if (wasGrounded || localSwimming) fallPeak = startY;
            fallPeak = Mathf.Max(fallPeak, y);
            if (!grounded) lastDownSpeed = Mathf.Max(0f, downSpeed);
        }

        float FallHeight(float fallSpeed, float dt)
        {
            float acceleration = Mathf.Abs(gravity);
            float speed = Mathf.Min(fallSpeed, lastDownSpeed + acceleration * dt * 2f);
            SenseGround();
            float into = -Vector3.Dot(new Vector3(horizontalVelocity.x, -speed, horizontalVelocity.z), groundNormal);
            speed = Mathf.Clamp(into, 0f, speed);
            return Mathf.Min(fallPeak - transform.position.y, speed * speed / (2f * acceleration));
        }

        void TrackRemoteStance(float dt)
        {
            leanAmount = Mathf.SmoothDamp(leanAmount, leanTarget.Value / 100f, ref leanVelocity, leanTime, 20f, dt);
            if (Mathf.Abs(leanAmount) < 0.002f && leanTarget.Value == 0) leanAmount = 0f;
        }

        PlayerStance RemoteStance()
        {
            byte flags = moveFlags.Value;
            if ((flags & flagProne) != 0) return PlayerStance.Prone;
            if ((flags & flagSliding) != 0) return PlayerStance.Sliding;
            return (flags & flagCrouching) != 0 ? PlayerStance.Crouching : PlayerStance.Standing;
        }

        static float Smooth01(float t) => t * t * (3f - 2f * t);
    }
}
