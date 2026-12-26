using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        readonly MeleeShield shieldPoser = new MeleeShield();

        bool PlaceShield(Vector3 sway, Vector3 swayTurn, float low, float dt)
        {
            MeleeMoves.Frame frame = shieldPoser.Step(weapon.act, false, Smooth(sprintWeight), low, dt);
            frame.grip += sway * 0.7f + kickPosition * 0.4f;
            frame.rotation = Quaternion.Euler(swayTurn * 0.7f + kickRotation * 0.35f) * frame.rotation;
            if (weapon.ownShield != null) weapon.ownShield.transform.SetLocalPositionAndRotation(frame.grip, frame.rotation);
            ref MeleeGrip grip = ref grips[0];
            grip.Solve(frame.grip, MeleeShield.Strap(frame.rotation), MeleeShield.Elbow(frame), -1, dt);
            Quaternion inverse = Quaternion.Inverse(transform.localRotation);
            leftArm.localPosition = inverse * (frame.grip - transform.localPosition);
            leftArm.localRotation = inverse * grip.palm;
            Bend(-1, grip.forearm);
            return true;
        }
    }
}
