using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        public bool prone { get; set; }
        public bool sliding { get; set; }
        public bool limping { get; set; }
        public float lean { get; set; }
        public Vector3 groundNormal { get; set; } = Vector3.up;
        public float groundGap { get; set; }

        static readonly Vector3 proneHips = new Vector3(0f, 0.16f, -0.42f);
        static readonly Vector3 slideHips = new Vector3(0f, 0.25f, -0.1f);
        const float pronePitch = 82f;
        const float slidePitch = -48f;
        const float proneHand = 0.034f;

        float proneBlend;
        float slideBlend;
        float limpBlend;
        float tiltPitch;
        float smoothedGap;
        bool tilted;
        Vector3 smoothedNormal = Vector3.up;

        void UpdateStanceBlends(float dt)
        {
            proneBlend = Settle(Approach(proneBlend, prone && !swimming ? 1f : 0f, 8f, dt), prone);
            slideBlend = Settle(Approach(slideBlend, sliding && !swimming ? 1f : 0f, 13f, dt), sliding);
            limpBlend = Approach(limpBlend, limping ? 1f - proneBlend : 0f, 6f, dt);
            float tilt = Mathf.Max(proneBlend, slideBlend);
            tiltPitch = 0f;
            if (tilt <= 0f)
            {
                smoothedNormal = Vector3.up;
                smoothedGap = 0f;
                if (tilted) transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                tilted = false;
                return;
            }
            tilted = true;
            Vector3 local = transform.parent != null ? Quaternion.Inverse(transform.parent.rotation) * groundNormal : groundNormal;
            smoothedNormal = Vector3.Slerp(smoothedNormal, local, 1f - Mathf.Exp(-9f * dt));
            smoothedGap = Mathf.Lerp(smoothedGap, groundGap, 1f - Mathf.Exp(-14f * dt));
            transform.localPosition = Vector3.down * (smoothedGap * tilt);
            transform.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, smoothedNormal), tilt);
            Vector3 forward = transform.localRotation * Vector3.forward;
            tiltPitch = -Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
        }

        static float Settle(float value, bool on) => on ? value : value < 0.004f ? 0f : value;

        void ResetStanceBlends()
        {
            proneBlend = 0f;
            slideBlend = 0f;
            limpBlend = 0f;
            tiltPitch = 0f;
            smoothedNormal = Vector3.up;
            smoothedGap = 0f;
            if (tilted) transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            tilted = false;
        }

        void PoseStanceBody(float sway)
        {
            if (limpBlend > 0.001f)
            {
                float dip = Mathf.Max(0f, sway) * gaitAmount * limpBlend;
                hips.localPosition += Vector3.down * (0.075f * dip);
                torso.localRotation *= Quaternion.Euler(5f * limpBlend + 7f * dip, 0f, -9f * dip);
            }
            float side = lean * (1f - proneBlend) * (1f - slideBlend);
            if (Mathf.Abs(side) > 0.001f)
            {
                hips.localPosition += new Vector3(side * 0.08f, -Mathf.Abs(side) * 0.025f, 0f);
                hips.localRotation = Quaternion.Euler(0f, 0f, -side * 9f) * hips.localRotation;
                torso.localRotation = Quaternion.Euler(0f, 0f, -side * 19f) * torso.localRotation;
            }
            if (slideBlend > 0f)
            {
                hips.localPosition = Vector3.Lerp(hips.localPosition, slideHips, slideBlend);
                hips.localRotation = Quaternion.Slerp(hips.localRotation, Quaternion.Euler(slidePitch, 10f, 0f), slideBlend);
                torso.localRotation = Quaternion.Slerp(torso.localRotation, Quaternion.Euler(12f, 6f, 0f), slideBlend);
            }
            if (proneBlend <= 0f) return;
            float crawl = sway * gaitAmount;
            hips.localPosition = Vector3.Lerp(hips.localPosition, proneHips + new Vector3(crawl * 0.03f, Mathf.Abs(crawl) * 0.015f, 0f), proneBlend);
            hips.localRotation = Quaternion.Slerp(hips.localRotation, Quaternion.Euler(pronePitch, 0f, 0f) * Quaternion.Euler(0f, crawl * 5f, crawl * 7f), proneBlend);
            torso.localRotation = Quaternion.Slerp(torso.localRotation, Quaternion.Euler(-6f - hurtFlinch * 8f, -crawl * 6f, -crawl * 9f), proneBlend);
        }

        void PoseStanceHead()
        {
            float side = lean * (1f - proneBlend) * (1f - slideBlend);
            if (Mathf.Abs(side) > 0.001f) head.localRotation = Quaternion.Euler(0f, 0f, side * 14f) * head.localRotation;
            if (slideBlend > 0f) head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.Euler(Mathf.Clamp(pitchSmoothed - slidePitch - 12f, 5f, 55f), -8f, 0f), slideBlend);
            if (proneBlend > 0f) head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.Euler(Mathf.Clamp(pitchSmoothed - pronePitch + 6f, -88f, -30f), 0f, 0f), proneBlend);
        }

        void RestHands()
        {
            float phase = Mathf.Cos(gaitPhase * tau) * gaitAmount * 0.15f;
            float swing = Mathf.Sin(gaitPhase * tau) * gaitAmount * 0.05f;
            var right = new Vector3(poseChest.x + 0.15f, proneHand + Mathf.Max(0f, -swing), poseChest.z + 0.34f + phase);
            var left = new Vector3(poseChest.x - 0.33f, proneHand + Mathf.Max(0f, swing), poseChest.z + 0.34f - phase);
            poseGrip = Vector3.Lerp(poseGrip, right, proneBlend);
            poseLeft = Vector3.Lerp(poseLeft, left, proneBlend);
        }

        void PoseStanceArms()
        {
            float side = lean * (1f - proneBlend) * (1f - slideBlend);
            bool gun = holdStyle == HoldStyle.Rifle || holdStyle == HoldStyle.Pistol;
            if (gun && Mathf.Abs(side) > 0.001f) poseRotation *= Quaternion.Euler(0f, 0f, -side * 12f);
            if (slideBlend > 0f && !gun && !actionActive) poseLeft = Vector3.Lerp(poseLeft, new Vector3(-0.5f, 0.16f, -0.3f), slideBlend);
            if (proneBlend <= 0f) return;
            if (gun)
            {
                bool reloading = actionActive && currentAction == AvatarAction.Reload;
                Vector3 grip = poseChest + poseAim * Vector3.Lerp(new Vector3(0.05f, 0.06f, 0.34f), new Vector3(0.03f, 0.12f, 0.34f), aimBlend);
                poseGrip = Vector3.Lerp(poseGrip, grip, proneBlend);
                if (!reloading) poseRotation = Quaternion.Slerp(poseRotation, holdsStaff ? poseAim * staffLying : poseAim, proneBlend);
            }
            else if (!actionActive && holdStyle != HoldStyle.Melee)
            {
                if (holdStyle != HoldStyle.None) poseGrip = Vector3.Lerp(poseGrip, new Vector3(poseChest.x + 0.14f, 0.085f, poseChest.z + 0.34f + Mathf.Cos(gaitPhase * tau) * gaitAmount * 0.12f), proneBlend);
            }
            float floor = holdStyle == HoldStyle.None ? proneHand : 0.08f;
            poseGrip.y = Mathf.Max(poseGrip.y, floor * proneBlend);
            poseLeft.y = Mathf.Max(poseLeft.y, proneHand * proneBlend);
            Vector3 elbow = gun ? new Vector3(0.62f, -1f, -0.12f) : new Vector3(1f, -0.62f, -0.25f);
            poseRightBend = Vector3.Lerp(poseRightBend, elbow, proneBlend);
            poseLeftBend = Vector3.Lerp(poseLeftBend, new Vector3(-elbow.x, elbow.y, elbow.z), proneBlend);
        }

        void PoseStanceLeg(float side, float phase, ref Vector3 target, ref Vector3 bend, ref float footPitch)
        {
            if (limpBlend > 0.001f && side > 0f)
            {
                target.y = Mathf.Lerp(target.y, ankleHeight + (target.y - ankleHeight) * 0.35f, limpBlend);
                target.z -= 0.05f * limpBlend;
            }
            if (slideBlend > 0f)
            {
                Vector3 pose = side > 0f ? new Vector3(0.13f, 0.12f, 0.6f) : new Vector3(-0.17f, ankleHeight, 0.3f);
                target = Vector3.Lerp(target, pose, slideBlend);
                bend = Vector3.Lerp(bend, side > 0f ? new Vector3(0.1f, 1f, 0.2f) : new Vector3(-0.45f, 1f, 0.2f), slideBlend);
                footPitch = Mathf.Lerp(footPitch, side > 0f ? -48f : -6f, slideBlend);
            }
            if (proneBlend <= 0f) return;
            float crawl = Mathf.Cos(phase * tau) * gaitAmount;
            float pull = Mathf.Max(0f, crawl);
            var lying = new Vector3(side * (0.155f + pull * 0.13f), 0.095f, proneHips.z - 0.7f + pull * 0.26f);
            target = Vector3.Lerp(target, lying, proneBlend);
            bend = Vector3.Lerp(bend, new Vector3(side * Mathf.Lerp(0.32f, 1f, pull), Mathf.Lerp(-1f, -0.5f, pull), 0f), proneBlend);
            footPitch = Mathf.Lerp(footPitch, 152f, proneBlend);
        }
    }
}
