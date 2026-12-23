using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        static readonly Vector3 holsterFingers = new Vector3(0.05f, -0.75f, 0.65f);
        static readonly Vector3 holsterPalm = new Vector3(-1f, 0f, 0f);

        float holsterBlend;
        float carryBlend;

        public bool handOnHolster { get; set; }
        public bool gunAtRest { get; set; }

        void UpdateHolster(float dt)
        {
            holsterBlend = Approach(holsterBlend, handOnHolster && holdStyle == HoldStyle.None ? 1f : 0f, 9f, dt);
            carryBlend = Approach(carryBlend, gunAtRest && holdStyle == HoldStyle.Rifle ? 1f : 0f, 8f, dt);
        }

        void PoseHolster()
        {
            if (holsterBlend <= 0.001f || hips == null) return;
            Vector3 grip = transform.InverseTransformPoint(hips.position) + new Vector3(0.235f, 0.1f, 0.01f);
            poseGrip = Vector3.Lerp(poseGrip, grip, holsterBlend);
            poseRightBend = Vector3.Lerp(poseRightBend, new Vector3(0.55f, 0.05f, -1f), holsterBlend);
        }

        void LayOnHolster()
        {
            if (holsterBlend <= 0.001f || handRight == null) return;
            Vector3 up = -(torso.rotation * holsterFingers).normalized;
            Vector3 right = Vector3.ProjectOnPlane(torso.rotation * -holsterPalm, up);
            handRight.rotation = Quaternion.Slerp(handRight.rotation, Quaternion.LookRotation(Vector3.Cross(right, up), up), holsterBlend);
        }
    }
}
