using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class CharacterModel
    {
        public float boltProgress { get; set; }
        public bool cannonCharging { get; set; }

        MeshFilter boltFilter;
        MeshRenderer boltRenderer;
        float cannonRaise;

        float boltNow => isReloading ? reload.bolt : boltProgress;
        bool worksBolt => boltNow > 0f && heldItem != null && heldItem.weapon != null && heldItem.weapon.fireMode == FireMode.Bolt;

        void SetHeldBolt(ItemDefinition item)
        {
            Mesh mesh = item != null && item.weapon != null ? item.weapon.boltMesh : null;
            if (mesh != null && boltFilter == null && heldFilter != null)
            {
                boltFilter = Instantiate(heldFilter, heldFilter.transform.parent);
                boltFilter.name = "HeldBolt";
                boltRenderer = boltFilter.GetComponent<MeshRenderer>();
            }
            if (boltFilter == null) return;
            boltFilter.sharedMesh = mesh;
            boltFilter.gameObject.SetActive(mesh != null);
            if (mesh != null && heldFilter != null && item.weapon.viewMesh != null) heldFilter.sharedMesh = item.weapon.viewMesh;
        }

        void PoseBoltGun()
        {
            if (!worksBolt) return;
            float pose = isReloading ? 0f : BoltMotion.Pose(boltProgress);
            float jolt = BoltMotion.Jolt(boltNow);
            poseGrip += poseAim * new Vector3(-0.015f, -0.02f, 0.035f - 0.02f * jolt) * pose;
            poseRotation *= Quaternion.Euler(-5f * pose - 2.5f * jolt, 0f, 15f * pose);
        }

        void PoseCannon()
        {
            float ready = Mathf.Max(aimBlend, Mathf.Clamp01(fireKick * 3f), cannonCharging ? 1f : 0f);
            cannonRaise = Approach(cannonRaise, ready * (1f - sprintBlend), 14f, Time.deltaTime);
            Vector3 low = poseChest + poseAim * new Vector3(0.13f, -0.2f, 0.31f);
            Vector3 high = poseChest + poseAim * new Vector3(0.07f, 0.03f, 0.43f);
            poseGrip = Vector3.Lerp(Vector3.Lerp(low, high, cannonRaise), poseChest + new Vector3(0.13f, -0.29f, 0.17f), sprintBlend * (1f - cannonRaise));
            poseRotation = poseAim;
            poseRightBend = Vector3.Lerp(new Vector3(0.55f, -0.85f, -0.3f), new Vector3(1f, -0.12f, -0.15f), cannonRaise);
            poseLeftBend = new Vector3(-0.5f, -0.8f, 0f);
            poseLeftOnItem = cannonRaise > 0.5f;
            poseLeftItem = new Vector3(-0.03f, -0.085f, 0.02f);
        }

        void PoseHeldGun(Vector3 gripWorld)
        {
            if (holdStyle == HoldStyle.Cannon)
            {
                Vector3 along = handRight.position - forearmRight.position;
                if (along.sqrMagnitude > 0.0001f) holdPoint.rotation = Quaternion.LookRotation(along, transform.up);
                return;
            }
            if (boltFilter != null && boltFilter.sharedMesh != null && heldFilter != null)
            {
                BoltMotion.Place(heldItem.weapon, boltNow, out Vector3 slide, out Quaternion turn);
                Transform gun = heldFilter.transform;
                boltFilter.transform.SetLocalPositionAndRotation(gun.localPosition + gun.localRotation * slide, gun.localRotation * turn);
                boltRenderer.enabled = heldRenderer.enabled;
                boltRenderer.sharedMaterial = heldRenderer.sharedMaterial;
                boltRenderer.shadowCastingMode = heldRenderer.shadowCastingMode;
            }
            if (!worksBolt || heldFilter == null) return;
            float hand = BoltMotion.Hand(boltNow);
            if (hand <= 0.001f) return;
            Vector3 knob = heldFilter.transform.TransformPoint(BoltMotion.Knob(heldItem.weapon, boltNow) + new Vector3(0.012f, -0.008f, -0.012f));
            Vector3 target = Vector3.Lerp(gripWorld, knob, hand);
            SolveTwoBone(armRight, forearmRight, WristTarget(armRight, target), transform.TransformDirection(new Vector3(0.95f, -0.45f, -0.35f)), armLengths, false);
        }
    }
}
