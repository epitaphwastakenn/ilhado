using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        public ParachuteCanopy canopy { get; set; }

        float glideBlend;
        float glideSwing;
        float glideRoll;

        void UpdateGlideBlend(float dt)
        {
            bool hanging = canopy != null && canopy.isAlive && canopy.openness > 0.25f && !isDead;
            glideBlend = Approach(glideBlend, hanging ? 1f : 0f, hanging ? 9f : 12f, dt);
            if (!hanging) return;
            float turn = Mathf.DeltaAngle(transform.eulerAngles.y, canopy.transform.eulerAngles.y) * Mathf.Deg2Rad;
            float pitch = Mathf.Clamp(canopy.sway, -30f, 30f);
            float roll = Mathf.Clamp(canopy.bank, -34f, 34f);
            glideSwing = Mathf.Lerp(glideSwing, pitch * Mathf.Cos(turn) + roll * Mathf.Sin(turn), 1f - Mathf.Exp(-9f * dt));
            glideRoll = Mathf.Lerp(glideRoll, roll * Mathf.Cos(turn) - pitch * Mathf.Sin(turn), 1f - Mathf.Exp(-9f * dt));
        }

        void PoseGlideBody()
        {
            if (glideBlend <= 0.001f) return;
            float roll = mirrored ? -glideRoll : glideRoll;
            Quaternion hang = Quaternion.Euler(glideSwing * 0.7f, 0f, roll * 0.75f);
            Vector3 shoulder = hipsRest + Vector3.up * 0.55f;
            hips.localPosition = Vector3.Lerp(hips.localPosition, shoulder + hang * (hipsRest - shoulder), glideBlend);
            hips.localRotation = Quaternion.Slerp(hips.localRotation, hang, glideBlend);
            torso.localRotation = Quaternion.Slerp(torso.localRotation, Quaternion.Euler(4f + Mathf.Sin(clock * 1.9f) * 1.2f + pitchSmoothed * 0.15f - hurtFlinch * 12f, holdStyle == HoldStyle.Rifle ? 26f : 0f, 0f), glideBlend);
        }

        void PoseGlideArms()
        {
            if (glideBlend <= 0.001f || canopy == null) return;
            bool free = holdStyle == HoldStyle.None && !actionActive;
            if (!free) return;
            Vector3 left = transform.InverseTransformPoint(canopy.gripLeft);
            Vector3 right = transform.InverseTransformPoint(canopy.gripRight);
            if (flipping)
            {
                Vector3 kept = left;
                left = new Vector3(-right.x, right.y, right.z);
                right = new Vector3(-kept.x, kept.y, kept.z);
            }
            poseLeftOnItem = false;
            poseLeft = Vector3.Lerp(poseLeft, left, glideBlend);
            poseGrip = Vector3.Lerp(poseGrip, right, glideBlend);
            poseRotation = Quaternion.Slerp(poseRotation, Quaternion.Euler(-80f, 0f, 0f), glideBlend);
            poseLeftBend = Vector3.Lerp(poseLeftBend, new Vector3(-1f, -0.75f, -0.1f), glideBlend);
            poseRightBend = Vector3.Lerp(poseRightBend, new Vector3(1f, -0.75f, -0.1f), glideBlend);
        }

        void PoseGlideLeg(float side, Vector3 rest, ref Vector3 target, ref Vector3 bend, ref float footPitch)
        {
            if (glideBlend <= 0.001f || canopy == null) return;
            float reach = (legLengths.x + legLengths.y) * 0.97f;
            float flare = (canopy.brakeLeft01 + canopy.brakeRight01) * 0.5f;
            float dangle = Mathf.Sin(clock * 2.3f + (side < 0f ? 0f : 1.7f));
            var local = new Vector3(side * 0.05f, -reach * Mathf.Lerp(0.95f, 0.86f, flare), 0.06f + 0.05f * dangle + 0.3f * flare + (side < 0f ? 0.07f : 0f));
            Vector3 hip = hips.localPosition + hips.localRotation * rest;
            target = Vector3.Lerp(target, hip + hips.localRotation * local, glideBlend);
            bend = Vector3.Lerp(bend, hips.localRotation * new Vector3(side * 0.15f, 0f, 1f), glideBlend);
            footPitch = Mathf.Lerp(footPitch, Mathf.Lerp(34f + 6f * dangle, 2f, flare), glideBlend);
        }
    }
}
