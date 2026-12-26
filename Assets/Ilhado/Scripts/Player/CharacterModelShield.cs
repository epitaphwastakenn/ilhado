using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        readonly MeleeShield shieldPoser = new MeleeShield();
        MeleeMoves.Frame shieldFrame;

        bool shielded => artful && meleeAct.art.shield;

        void SampleShield(float low, float dt)
        {
            if (shielded) shieldFrame = shieldPoser.Step(meleeAct, true, sprintBlend, low, dt);
            else shieldPoser.Forget();
        }

        void ApplyShield()
        {
            if (!shielded) return;
            Vector3 hand = shieldFrame.grip;
            hand.y += 0.02f * gaitAmount * Mathf.Sin(gaitPhase * tau + 0.8f);
            poseLeft = poseChest + Quaternion.Slerp(Quaternion.identity, poseAim, 0.5f) * hand;
            poseLeftBend = shieldFrame.leftElbow;
        }

        public void CarryShield(Transform shield)
        {
            Transform forearm = mirrored ? forearmRight : forearmLeft;
            Transform hand = mirrored ? handRight : handLeft;
            if (forearm == null || hand == null) return;
            Vector3 along = (hand.position - forearm.position).normalized;
            Vector3 wanted = shieldFrame.rotation * Vector3.forward;
            if (mirrored) wanted.x = -wanted.x;
            Vector3 face = Vector3.ProjectOnPlane(transform.TransformDirection(wanted), along);
            if (face.sqrMagnitude < 0.0004f) face = Vector3.ProjectOnPlane(transform.up, along);
            face = face.normalized;
            Vector3 up = Vector3.Cross(face, along);
            shield.SetPositionAndRotation(hand.position + along * (handLength * 0.8f), Quaternion.LookRotation(face, mirrored ? -up : up));
            shield.localScale = new Vector3(mirrored ? -1f : 1f, 1f, 1f);
        }
    }
}
