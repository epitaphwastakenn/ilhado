using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        internal MeleeAct meleeAct;
        internal MeleeSwing meleeSwing;
        MeleeMoves.Frame swingFrame;
        readonly MeleePoser meleePoser = new MeleePoser();
        MeleeSwing ownSwing;
        bool spun;

        internal MeleeMoves.Frame meleeFrame => swingFrame;
        internal float meleePull { get; private set; }

        bool artful => meleeAct != null && meleeAct.art != null && holdStyle == HoldStyle.Melee && MeleeArts.Of(heldItem) == meleeAct.art;

        void StartOwnSwing()
        {
            if (meleeSwing != null || holdStyle != HoldStyle.Melee || heldItem == null) return;
            if (ownSwing == null) ownSwing = new MeleeSwing();
            float duration = 1f / Mathf.Max(0.2f, heldGun != null ? heldGun.meleeRate : 1.6f);
            ownSwing.Begin((byte)(ownSwing.serial % MeleeTools.Of(heldItem.id).blows.Length), MeleeSwing.Contact(duration), MeleeSwing.Length(duration), false);
        }

        void SampleSwing(float dt)
        {
            float low = Mathf.Max(proneBlend, swimBlend);
            if (artful)
            {
                swingFrame = meleePoser.Step(meleeAct, true, sprintBlend, low, dt);
                SampleShield(low, dt);
                return;
            }
            if (ownSwing == null) ownSwing = new MeleeSwing();
            if (meleeSwing == null) ownSwing.Tick(dt);
            swingFrame = meleePoser.Step(MeleeTools.Of(heldItem.id), meleeSwing ?? ownSwing, true, sprintBlend, low, dt);
        }

        void SamplePunch()
        {
            swingFrame = default;
            if (!actionActive || currentAction != AvatarAction.PunchLeft && currentAction != AvatarAction.PunchRight) return;
            float t = actionProgress;
            float drive = t < WeaponController.punchContact ? Smooth(Mathf.InverseLerp(0.08f, WeaponController.punchContact, t)) : 1f - Smooth(Mathf.InverseLerp(WeaponController.punchContact + 0.12f, 1f, t));
            swingFrame.step = drive * 0.6f;
            swingFrame.hips = PunchTwist(t, currentAction == AvatarAction.PunchLeft ? 1f : -1f) * 0.4f;
        }

        float SwingFree() => seated ? 0f : (1f - gaitAmount) * (1f - proneBlend) * (1f - swimBlend) * (1f - airBlend) * (1f - slideBlend) * (1f - crouchBlend * 0.6f);

        void UndoSpin()
        {
            if (!spun) return;
            spun = false;
            if (!tilted) transform.localRotation = Quaternion.identity;
        }

        void SpinBody()
        {
            if (!artful || tilted || Mathf.Abs(swingFrame.spin) < 0.01f) return;
            spun = true;
            transform.localRotation = Quaternion.Euler(0f, flipping ? -swingFrame.spin : swingFrame.spin, 0f);
        }

        void AlignHands(ref Vector3 rightWorld)
        {
            Vector3 wanted = rightWorld;
            KeepReach(ref rightWorld);
            meleePull = Vector3.Distance(wanted, rightWorld);
        }

        void KeepReach(ref Vector3 rightWorld)
        {
            float reach = (armLengths.x + armLengths.y + handLength) * .998f;
            Vector3 right = armRight.position;
            Vector3 left = armLeft.position - transform.rotation * itemRotation * poseLeftItem;
            rightWorld = right + Vector3.ClampMagnitude(rightWorld - right, reach);
            if (!poseLeftOnItem) return;
            rightWorld = left + Vector3.ClampMagnitude(rightWorld - left, reach);
            if ((rightWorld - right).sqrMagnitude <= reach * reach) return;
            Vector3 center = (right + left) * .5f;
            Vector3 axis = right - center;
            float radius = Mathf.Sqrt(Mathf.Max(0, reach * reach - axis.sqrMagnitude));
            rightWorld = center + Vector3.ClampMagnitude(Vector3.ProjectOnPlane(rightWorld - center, axis), radius);
        }

        void SolveArm(Transform upper, Transform lower, Vector3 palm, Vector3 bend)
        {
            Vector2 lengths = armLengths;
            if (holdStyle == HoldStyle.Melee) lengths.y += handLength;
            else palm = WristTarget(upper, palm);
            SolveTwoBone(upper, lower, palm, transform.TransformDirection(bend), lengths, false);
        }

        void ApplySwing()
        {
            float weight = swingFrame.weight;
            MeleeBody.Hold(swingFrame, Mathf.Max(proneBlend, swimBlend), swimBlend, out Vector3 grip, out Vector3 right, out Vector3 left);
            grip.y += .024f * gaitAmount * Mathf.Sin(gaitPhase * tau) * (1 - weight);
            var aim = Quaternion.Slerp(Quaternion.identity, poseAim, Mathf.Lerp(.35f, 1, weight));
            poseGrip = poseChest + aim * grip;
            poseRotation = aim * swingFrame.rotation;
            poseRightBend = right;
            if (heldFilter != null) heldFilter.transform.localPosition = Vector3.forward * swingFrame.slide;
            if (!swingFrame.both)
            {
                float busy = weight * weight * 0.85f * (1f - Mathf.Max(proneBlend, swimBlend));
                poseLeft = Vector3.Lerp(poseLeft, poseChest + MeleeBody.Balance(swingFrame), busy);
                poseLeftBend = Vector3.Lerp(poseLeftBend, new Vector3(-0.8f, -0.5f, -0.4f), busy);
                ApplyShield();
                return;
            }
            poseLeftOnItem = true;
            poseLeftItem = Vector3.forward * swingFrame.support;
            poseLeftBend = left;
        }
    }
}
