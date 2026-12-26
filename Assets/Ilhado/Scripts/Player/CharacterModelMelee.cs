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
                return;
            }
            if (ownSwing == null) ownSwing = new MeleeSwing();
            if (meleeSwing == null) ownSwing.Tick(dt);
            swingFrame = meleePoser.Step(MeleeTools.Of(heldItem.id), meleeSwing ?? ownSwing, sprintBlend, low, dt);
        }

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
            var grip = swingFrame.grip;
            bool both = swingFrame.both;
            float weight = swingFrame.weight;
            float low = Mathf.Max(proneBlend, swimBlend);
            grip.x = grip.x * (both ? .72f : 1) - .085f;
            float overhead = Mathf.Clamp01((swingFrame.rotation * Vector3.forward).y * 3 - 2);
            grip.y += overhead * weight * .164f * (1 - low) + swimBlend * .186f;
            grip.y += Mathf.Lerp(-.045f, .142f, weight) + .135f * low * (1 - weight);
            grip.z = grip.z * (both ? .65f : .84f) + .025f;
            grip.y += .024f * gaitAmount * Mathf.Sin(gaitPhase * tau) * (1 - weight);
            var aim = Quaternion.Slerp(Quaternion.identity, poseAim, Mathf.Lerp(.35f, 1, weight));
            poseGrip = poseChest + aim * grip;
            poseRotation = aim * swingFrame.rotation;
            poseRightBend = new Vector3(.63f, -.6f, -.55f);
            if (heldFilter != null) heldFilter.transform.localPosition = Vector3.forward * swingFrame.slide;
            if (!both) return;
            poseLeftOnItem = true;
            poseLeftItem = Vector3.forward * swingFrame.support;
            poseLeftBend = new Vector3(-.64f, -.7f, -.36f);
        }
    }
}
