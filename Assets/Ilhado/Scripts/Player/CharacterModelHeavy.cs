using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        static readonly Quaternion staffLying = Quaternion.Euler(43f, 0f, 0f);

        public float heavyPower { get; set; }
        public int rocketsLeft { get; set; } = int.MaxValue;

        bool carriesHeavy => heldItem != null && heldItem.weapon != null && heldItem.weapon.isHeavy;
        bool holdsStaff => carriesHeavy && heldItem.weapon.action == WeaponAction.Beam;
        bool showsRockets => carriesHeavy && heldItem.weapon.action == WeaponAction.Rocket;

        void FitHeavyMesh(ItemDefinition item)
        {
            if (item != null && item.weapon != null && item.weapon.worldMesh != null && heldFilter != null) heldFilter.sharedMesh = item.weapon.worldMesh;
        }

        void PoseHeavyGun()
        {
            if (!carriesHeavy) return;
            WeaponDefinition weapon = heldItem.weapon;
            float calm = 1f - sprintBlend * (1f - aimBlend);
            float power = Smooth(heavyPower);
            switch (weapon.action)
            {
                case WeaponAction.Spin:
                    Vector3 low = poseChest + poseAim * Vector3.Lerp(new Vector3(0.15f, -0.34f, 0.17f), new Vector3(0.12f, -0.22f, 0.2f), aimBlend);
                    poseGrip = Vector3.Lerp(poseGrip, low, calm) + Shiver(0.006f * power);
                    poseRightBend = new Vector3(0.8f, -0.35f, -0.6f);
                    poseLeftBend = new Vector3(-0.85f, -0.2f, 0.1f);
                    break;
                case WeaponAction.Rocket:
                    Vector3 shoulder = poseChest + poseAim * new Vector3(0.075f, 0.005f + 0.03f * aimBlend, 0.27f);
                    poseGrip = Vector3.Lerp(poseGrip, shoulder, calm);
                    poseRightBend = new Vector3(0.55f, -0.85f, -0.1f);
                    break;
                case WeaponAction.Beam:
                    PoseStaff(power);
                    return;
                case WeaponAction.Stream:
                    poseGrip += poseAim * new Vector3(0f, -0.05f * calm, 0f) + Shiver(0.004f * power);
                    break;
                case WeaponAction.Charge:
                    poseGrip += poseAim * new Vector3(0f, 0f, -0.03f * power) + Shiver(0.003f * power);
                    break;
            }
        }

        Vector3 SupportRest()
        {
            WeaponDefinition weapon = heldItem != null ? heldItem.weapon : null;
            if (weapon == null || weapon.supportPoint == Vector3.zero) return SupportSpot();
            return weapon.carryPoint != Vector3.zero ? weapon.carryPoint : weapon.supportPoint;
        }

        void PoseStaff(float power)
        {
            float run = sprintBlend * (1f - power);
            Vector3 rest = poseChest + new Vector3(0.23f, -0.25f + 0.04f * run, 0.21f + 0.05f * run);
            Vector3 cast = poseChest + poseAim * new Vector3(0.19f, -0.06f, 0.42f);
            poseGrip = Vector3.Lerp(rest, cast, power) + Shiver(0.007f * power);
            Quaternion upright = Quaternion.Euler(-29f + 22f * run, 5f, -15f);
            Quaternion aimed = Quaternion.Euler(pitchSmoothed + 22f, 0f, -5f);
            poseRotation = Quaternion.Slerp(upright, aimed, power);
            poseRightBend = new Vector3(0.7f, -0.6f, -0.25f);
            float reach = (armLengths.x + armLengths.y) * 0.965f + handLength;
            Vector3 loose = FreeHand(transform.InverseTransformPoint(armLeft.position), -1f, reach);
            poseLeft = Vector3.Lerp(loose, loose + new Vector3(-0.2f, 0.2f, 0.16f), power);
            poseLeftBend = Vector3.Lerp(new Vector3(-0.25f, -0.25f, -1f), new Vector3(-0.8f, -0.5f, -0.4f), power);
            poseLeftOnItem = false;
        }

        Vector3 Shiver(float size) => new Vector3(Mathf.Sin(clock * 71f), Mathf.Sin(clock * 83f), Mathf.Sin(clock * 59f)) * size;
    }
}
