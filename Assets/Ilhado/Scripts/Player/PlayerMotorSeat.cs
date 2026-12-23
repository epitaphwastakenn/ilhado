using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        bool seatedBody;
        float lookIdle = 10f;
        float seatTurn;

        public bool isSeated => agent != null && agent.seat != null && agent.seat.isPosed;
        public float lookIdleTime => lookIdle;
        public float seatYaw => seatTurn;

        bool SeatStep(float dt, bool alive)
        {
            if (!isSeated)
            {
                if (seatedBody) EndSeat();
                return false;
            }
            if (!seatedBody) BeginSeat();
            float yawBefore = localYaw;
            float pitchBefore = localPitch;
            if (alive) Look(dt);
            bool looked = Mathf.Abs(Mathf.DeltaAngle(yawBefore, localYaw)) + Mathf.Abs(pitchBefore - localPitch) > 0.02f;
            lookIdle = looked ? 0f : lookIdle + dt;
            ApplyRecoil(dt, alive);
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            localVelocity = agent.seat.rideVelocity * 0.12f;
            speed01 = 0f;
            localGrounded = true;
            localSprinting = false;
            localSwimming = false;
            diving = false;
            diveIntent = false;
            isInWater = false;
            airTime = 0f;
            fallPeak = transform.position.y;
            lastDownSpeed = 0f;
            leanAmount = 0f;
            if (leanTarget.Value != 0) leanTarget.Value = 0;
            stance = PlayerStance.Standing;
            currentEyeHeight = PlayerSeat.eyeHeight;
            WriteFlags();
            return true;
        }

        void BeginSeat()
        {
            seatedBody = true;
            EndGlide();
            ResetStance();
            body.enabled = false;
            bodyParked = true;
            lookIdle = 10f;
            pendingPitch = 0f;
            pendingYaw = 0f;
            swimVelocity = Vector3.zero;
            Transform seat = agent.seat.posture.anchor;
            localYaw = seat.eulerAngles.y;
            localPitch = agent.seat.isSitting || agent.cameraRig != null && !agent.cameraRig.ridesInChase ? 3f : agent.seat.vehicle.chasePitch;
            if (agent.buildTool != null && agent.buildTool.isActive) agent.buildTool.Cancel();
        }

        void EndSeat()
        {
            seatedBody = false;
            eyeOffset = Vector3.zero;
            if (body.enabled) return;
            Teleport(transform.position + Vector3.up * 0.2f, localYaw);
        }

        public void Face(float yaw, float pitch)
        {
            localYaw = Mathf.Repeat(yaw, 360f);
            localPitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        }

        float SeatLook() => isSeated && agent.cameraRig != null ? agent.cameraRig.gunnerLook : 1f;

        public void FollowSeat(PlayerSeat seat, float turn, float dt)
        {
            seatTurn = turn;
            PlayerCameraRig rig = agent.cameraRig;
            bool chase = rig != null && rig.isThirdPerson;
            seat.vehicle.SteerView(seat, chase, turn, lookIdle, dt, ref localYaw, ref localPitch);
            localYaw = Mathf.Repeat(localYaw, 360f);
            localPitch = Mathf.Clamp(localPitch, -maxPitch, maxPitch);
        }

        public void PoseSeat(PlayerSeat seat)
        {
            currentEyeHeight = PlayerSeat.eyeHeight;
            eyeOffset = seat.EyePoint() - (transform.position + Vector3.up * currentEyeHeight);
            SeatProxy();
        }

        bool SeatProxy()
        {
            if (!isSeated || bodyProxy == null) return false;
            bool alive = agent.vitals == null || agent.vitals.isAlive;
            if (bodyProxy.enabled != alive) bodyProxy.enabled = alive;
            Transform anchor = agent.seat.posture.anchor;
            Vector3 low = anchor.position + anchor.up * 0.08f;
            Vector3 high = agent.seat.EyePoint();
            Vector3 axis = high - low;
            bodyProxy.transform.SetPositionAndRotation((low + high) * 0.5f, Quaternion.FromToRotation(Vector3.up, axis));
            bodyProxy.radius = 0.24f;
            bodyProxy.height = axis.magnitude + 0.48f;
            return true;
        }
    }
}
