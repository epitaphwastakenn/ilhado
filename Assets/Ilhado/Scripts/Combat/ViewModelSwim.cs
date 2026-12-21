using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        public Vector3 swimShoulder = new Vector3(0.25f, -0.36f, -0.16f);
        public Vector3 swimItemOffset = new Vector3(0.02f, -0.075f, -0.05f);
        public Vector3 swimItemRotation = new Vector3(20f, -24f, 14f);

        float swimWeight;
        float swimMotion;
        float swimSway;
        bool swimArms;

        bool swimmingNow => motor != null && motor.isSwimming;

        void TrackSwim(float dt)
        {
            bool wet = swimmingNow && (motor.isDiving || mode == HoldMode.Fists || motor.swimEffort > 0.3f);
            swimWeight = Mathf.MoveTowards(swimWeight, wet ? 1f : 0f, dt * 3.2f);
            swimMotion = Mathf.MoveTowards(swimMotion, motor != null ? motor.swimEffort : 0f, dt * 2.6f);
            swimSway = Mathf.Repeat(swimSway + dt * 1.9f, Mathf.PI * 2f);
        }

        void SwimPose(float motion, ref Vector3 position, ref Vector3 rotation)
        {
            if (swimWeight <= 0f || mode == HoldMode.Fists) return;
            float amount = Smooth(swimWeight) * motion;
            float push = PlayerMotor.StrokePush(motor != null ? motor.strokePhase : 0f) * swimMotion;
            bool melee = mode == HoldMode.Melee;
            position += ((melee ? Vector3.zero : swimItemOffset) + new Vector3(0.012f * Mathf.Sin(swimSway), 0.01f * Mathf.Cos(swimSway * 0.7f) - push * 0.02f, -push * 0.03f)) * amount;
            rotation += ((melee ? Vector3.zero : swimItemRotation) + new Vector3(push * 6f, 0f, 3f * Mathf.Sin(swimSway))) * amount;
        }

        void SwimArms()
        {
            bool wanted = swimWeight > 0.01f && motor != null;
            if (!wanted)
            {
                if (swimArms) PlaceArms(weapon.heldWeapon);
                swimArms = false;
                return;
            }
            swimArms = true;
            float phase = motor.strokePhase;
            if (!punchingLeft) PoseSwimArm(leftArm, -1f, phase);
            if (mode == HoldMode.Fists && !punchingRight) PoseSwimArm(rightArm, 1f, phase);
        }

        void PoseSwimArm(Transform arm, float side, float phase)
        {
            if (arm == null) return;
            var scull = new Vector3(0.31f + 0.035f * Mathf.Cos(swimSway), -0.262f + 0.014f * Mathf.Sin(swimSway * 2f), 0.36f + 0.03f * Mathf.Sin(swimSway));
            Vector3 stroke = StrokePath(phase, out float roll);
            float busy = Smooth(swimMotion * 1.3f);
            Vector3 position = Vector3.Lerp(scull, stroke, busy);
            roll = Mathf.Lerp(-34f + 10f * Mathf.Sin(swimSway), roll, busy);
            position = Vector3.Lerp(new Vector3(0.3f, -0.56f, 0.12f), position, Smooth(swimWeight));
            position.x *= side;
            var shoulder = new Vector3(swimShoulder.x * side, swimShoulder.y, swimShoulder.z);
            Quaternion rotation = Quaternion.LookRotation(position - shoulder, Vector3.up) * Quaternion.Euler(0f, 0f, roll * side);
            bool melee = mode == HoldMode.Melee;
            Quaternion inverse = Quaternion.Inverse(melee ? transform.localRotation : baseRotationNow);
            arm.localPosition = inverse * (position - (melee ? transform.localPosition : basePositionNow));
            arm.localRotation = inverse * rotation;
        }

        static Vector3 StrokePath(float phase, out float roll)
        {
            var chest = new Vector3(0.085f, -0.225f, 0.2f);
            var ahead = new Vector3(0.07f, -0.118f, 0.53f);
            var wide = new Vector3(0.36f, -0.15f, 0.43f);
            var back = new Vector3(0.33f, -0.42f, 0.13f);
            if (phase < 0.3f)
            {
                float k = Smooth(phase / 0.3f);
                roll = Mathf.Lerp(-6f, -22f, k);
                return Vector3.Lerp(chest, ahead, k);
            }
            if (phase < 0.52f)
            {
                float k = Smooth((phase - 0.3f) / 0.22f);
                roll = Mathf.Lerp(-22f, 38f, k);
                return Vector3.Slerp(ahead, wide, k);
            }
            if (phase < 0.74f)
            {
                float k = Smooth((phase - 0.52f) / 0.22f);
                roll = Mathf.Lerp(38f, 12f, k);
                return Vector3.Slerp(wide, back, k);
            }
            float r = Smooth((phase - 0.74f) / 0.26f);
            roll = Mathf.Lerp(12f, -6f, r);
            return Vector3.Lerp(back, chest, r) + Vector3.down * (Mathf.Sin(r * Mathf.PI) * 0.12f);
        }
    }
}
