using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        const float seatHip = 0.8f;

        public PlayerSeat seat { get; set; }

        bool seated;
        bool headless;
        float seatBlend;
        float seatAim;
        Vector3 seatSway;
        Vector3 seatVelocity;

        bool seatDrives => seated && seat.isDriver;
        bool boxed;

        public void SetHeadless(bool value)
        {
            if (headless == value || head == null) return;
            headless = value;
            head.localScale = value ? Vector3.one * 0.001f : Vector3.one;
        }

        void AlignSeat(float dt)
        {
            bool now = seat != null && seat.isPosed && !isDead;
            bool inside = now && seat.isSeated && !seat.IsOwner && !seat.vehicle.ShowsCrew(Game.localPlayer);
            if (inside != boxed)
            {
                boxed = inside;
                SetFirstPersonMode(inside);
            }
            if (!now)
            {
                if (!seated) return;
                seated = false;
                seatAim = 0f;
                transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                targetsReady = false;
                return;
            }
            if (!seated)
            {
                seated = true;
                targetsReady = false;
                seatSway = Vector3.zero;
                seatVelocity = seat.rideVelocity;
                gaitAmount = 0f;
                sprintBlend = 0f;
                crouchBlend = 0f;
                airBlend = 0f;
            }
            Transform anchor = seat.posture.anchor;
            transform.SetPositionAndRotation(anchor.position - anchor.up * seatHip, anchor.rotation);
            Vector3 change = dt > 0f ? (seat.rideVelocity - seatVelocity) / dt : Vector3.zero;
            seatVelocity = seat.rideVelocity;
            Vector3 pull = Vector3.ClampMagnitude(Quaternion.Inverse(anchor.rotation) * change, 16f);
            seatSway = Vector3.Lerp(seatSway, pull, 1f - Mathf.Exp(-6f * dt));
            float yaw = Mathf.DeltaAngle(anchor.eulerAngles.y, seat.transform.eulerAngles.y);
            seatAim = Mathf.LerpAngle(seatAim, Mathf.Clamp(yaw, -seat.posture.viewLimit, seat.posture.viewLimit), 1f - Mathf.Exp(-16f * dt));
        }

        bool SeatHolds() => seated && seat.canShoot && (holdStyle == HoldStyle.Rifle && !seat.isMounted || holdStyle == HoldStyle.Pistol || holdStyle == HoldStyle.Cannon || holdStyle == HoldStyle.Throwable || FishingRod.Holds(heldItem));

        void PoseSeatBody()
        {
            if (!seated) return;
            float lean = Mathf.Clamp(-seatSway.z * 0.5f, -6f, 6f);
            float roll = Mathf.Clamp(seatSway.x * 0.7f, -8f, 8f);
            bool holding = SeatHolds();
            hips.localPosition = hipsRest;
            hips.localRotation = Quaternion.Euler(-seat.posture.recline * 0.55f, holding ? Mathf.Clamp(seatAim, -60f, 60f) * 0.35f : 0f, 0f);
            float twist = holding ? Mathf.Clamp(seatAim, -150f, 150f) * 0.62f : 0f;
            float breath = Mathf.Sin(clock * 2.1f) * 0.8f;
            torso.SetLocalPositionAndRotation(torsoRest, Quaternion.Euler(-seat.posture.recline * 0.45f + lean + breath - hurtFlinch * 10f + (holding ? pitchSmoothed * 0.18f : 0f), twist, roll + hurtFlinch * hurtSide * 6f));
        }

        void PoseSeatHead()
        {
            if (!seated || head == null) return;
            float turned = SeatHolds() ? seatAim * 0.25f : Mathf.Clamp(seatAim, -78f, 78f);
            head.SetLocalPositionAndRotation(headRest, Quaternion.Euler(Mathf.Clamp(pitchSmoothed * 0.7f + seat.posture.recline * 0.7f, -35f, 32f), turned, -seatSway.x * 0.4f));
        }

        void PoseSeatArms(Vector3 shoulderLeft, Vector3 shoulderRight)
        {
            if (!seated) return;
            if (SeatHolds())
            {
                Quaternion turn = Quaternion.Euler(0f, seatAim, 0f);
                poseGrip = poseChest + turn * (poseGrip - poseChest);
                poseLeft = poseChest + turn * (poseLeft - poseChest);
                poseRotation = turn * poseRotation;
                poseRightBend = turn * poseRightBend;
                poseLeftBend = turn * poseLeftBend;
                return;
            }
            if (actionActive && !seatDrives) return;
            poseLeftOnItem = false;
            Transform gripLeft = seat.posture.handLeft;
            Transform gripRight = seat.posture.handRight;
            poseRightBend = new Vector3(0.75f, -0.8f, -0.25f);
            poseLeftBend = new Vector3(-0.75f, -0.8f, -0.25f);
            Vector3 lap = seat.isSitting ? new Vector3(0.12f, seatHip + 0.09f, 0.27f) : new Vector3(0.15f, seatHip + 0.16f, 0.36f);
            poseLeft = gripLeft != null ? transform.InverseTransformPoint(gripLeft.position) : new Vector3(-lap.x, lap.y, lap.z);
            if (holdStyle == HoldStyle.None || seatDrives) poseGrip = gripRight != null ? transform.InverseTransformPoint(gripRight.position) : lap;
            if (!seatDrives) return;
            rightTarget = poseGrip;
            leftFree = poseLeft;
            leftAttach = 0f;
        }

        void PoseSeatLeg(float side, ref Vector3 target, ref Vector3 bend, ref float footPitch)
        {
            if (!seated) return;
            Transform foot = side < 0f ? seat.posture.footLeft : seat.posture.footRight;
            target = foot != null ? transform.InverseTransformPoint(foot.position) : new Vector3(side * 0.15f, seatHip - 0.3f, 0.52f);
            bend = seat.isMounted ? new Vector3(side * 0.75f, 0.45f, 1f) : new Vector3(side * (seatDrives ? 0.5f : 0.2f), 1f, 0.35f);
            footPitch = foot != null ? foot.localEulerAngles.x : 0f;
            if (footPitch > 180f) footPitch -= 360f;
        }
    }
}
