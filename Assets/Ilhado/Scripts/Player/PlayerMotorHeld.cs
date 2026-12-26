using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float heldGrace = 0.3f;
        const float heldTurnTime = 0.55f;
        const float heldLoose = 1.2f;

        bool heldNow;
        float heldUntil;
        float heldClock;
        float heldLooseUntil;

        public bool isHeld => heldNow;

        public void Hold(Vector3 point, float turn, Vector3 face)
        {
            if (!simulating || spin.active || isSeated || !isPlaced || !IsFinite(point)) return;
            if (!heldNow)
            {
                heldNow = true;
                heldClock = 0f;
                if (agent != null && agent.buildTool != null && agent.buildTool.isActive) agent.buildTool.Cancel();
                EndGlide();
                ResetStance();
                ParkBody(true);
            }
            heldUntil = Time.time + heldGrace;
            localYaw = Mathf.Repeat(localYaw + turn, 360f);
            if (heldClock < heldTurnTime)
            {
                Vector3 way = face - (point + Vector3.up * eyeHeight);
                float share = 1f - Mathf.Exp(-9f * Time.deltaTime);
                localYaw = Mathf.LerpAngle(localYaw, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, share);
                localPitch = Mathf.Lerp(localPitch, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg, share);
            }
            transform.SetPositionAndRotation(point, Quaternion.Euler(0f, localYaw, 0f));
        }

        bool HeldStep(float dt, bool alive)
        {
            if (heldLooseUntil > 0f && Time.time > heldLooseUntil)
            {
                heldLooseUntil = 0f;
                body.excludeLayers = 0;
            }
            if (!heldNow) return false;
            if (!alive || spin.active || isSeated || Time.time > heldUntil)
            {
                ReleaseHold();
                return false;
            }
            heldClock += dt;
            Look(dt);
            ApplyRecoil(dt, true);
            ParkBody(true);
            transform.rotation = Quaternion.Euler(0f, localYaw, 0f);
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            localVelocity = Vector3.zero;
            speed01 = 0f;
            localGrounded = false;
            localSprinting = false;
            localSwimming = false;
            diving = false;
            diveIntent = false;
            isInWater = false;
            launched = false;
            airTime = 0f;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            ForgetKnock();
            softLanding = true;
            fallPeak = transform.position.y;
            lastDownSpeed = 0f;
            currentEyeHeight = Mathf.Lerp(currentEyeHeight, eyeHeight, 1f - Mathf.Exp(-12f * dt));
            UpdateBody(dt);
            WriteFlags();
            localGrounded = true;
            return true;
        }

        void ReleaseHold()
        {
            heldNow = false;
            heldLooseUntil = Time.time + heldLoose;
            body.excludeLayers = Layers.bossMask;
            ParkBody(false);
            Physics.SyncTransforms();
            softLanding = true;
            launched = true;
            localGrounded = false;
            fallPeak = transform.position.y;
            lastDownSpeed = 0f;
            KeepAboveTerrain();
        }
    }
}
