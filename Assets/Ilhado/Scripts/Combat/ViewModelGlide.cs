using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        float glideWeight;
        bool glideArms;

        public static Vector3 GlideHand(float side, float brake) => new Vector3(side * Mathf.Lerp(0.36f, 0.31f, brake), Mathf.Lerp(0.1f, -0.2f, brake), Mathf.Lerp(0.54f, 0.5f, brake));

        void GlideArms(float dt)
        {
            ParachuteCanopy canopy = motor != null && motor.isGliding ? motor.canopy : null;
            bool wanted = canopy != null && canopy.openness > 0.5f && mode == HoldMode.Fists;
            glideWeight = Mathf.MoveTowards(glideWeight, wanted ? 1f : 0f, dt * 4f);
            if (glideWeight <= 0.001f || mode != HoldMode.Fists)
            {
                if (glideArms) PlaceArms(weapon.heldWeapon);
                glideArms = false;
                return;
            }
            glideArms = true;
            float left = canopy != null ? canopy.brakeLeft01 : 0f;
            float right = canopy != null ? canopy.brakeRight01 : 0f;
            if (!punchingLeft) PoseGlideArm(leftArm, -1f, left);
            if (!punchingRight) PoseGlideArm(rightArm, 1f, right);
        }

        void PoseGlideArm(Transform arm, float side, float brake)
        {
            if (arm == null) return;
            float sway = Mathf.Sin(Time.time * 2.1f + side) * 0.006f;
            Vector3 position = Vector3.Lerp(new Vector3(side * 0.32f, -0.56f, 0.16f), GlideHand(side, brake) + Vector3.up * sway, Smooth(glideWeight));
            var shoulder = new Vector3(side * 0.27f, -0.42f, 0.04f);
            Quaternion rotation = Quaternion.LookRotation(position - shoulder, Vector3.back) * Quaternion.Euler(0f, 0f, side * 14f);
            Quaternion inverse = Quaternion.Inverse(baseRotationNow);
            arm.localPosition = inverse * (position - basePositionNow);
            arm.localRotation = inverse * rotation;
        }
    }
}
