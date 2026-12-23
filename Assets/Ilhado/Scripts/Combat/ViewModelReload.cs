using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        public Transform[] partPivots = new Transform[0];
        public MeshFilter[] partFilters = new MeshFilter[0];
        public MeshRenderer[] partRenderers = new MeshRenderer[0];

        readonly ReloadFrame reload = new ReloadFrame();
        readonly ReloadFrame leaving = new ReloadFrame();
        int seenBreaks;
        Vector3 leftRest;
        Quaternion leftRestTurn = Quaternion.identity;
        Quaternion rightRestTurn = Quaternion.identity;
        bool reloadArms;

        public ReloadFrame reloadFrame => reload;
        bool settles => weapon.sinceReloadBreak < ReloadMotion.settleTime;
        bool showsReload => weapon.isReloading || settles && reload.bolt > 0f;

        void SampleReload()
        {
            WeaponDefinition held = weapon.heldWeapon;
            if (held == null || mode != HoldMode.Gun && mode != HoldMode.Pistol)
            {
                ReloadMotion.Rest(null, 0, reload);
                return;
            }
            if (seenBreaks != weapon.reloadBreaks)
            {
                seenBreaks = weapon.reloadBreaks;
                leaving.Copy(reload);
            }
            float stage = weapon.isReloading ? weapon.reloadStage : -1f;
            if (stage >= 0f) ReloadMotion.Sample(held, weapon.reloadOrder, Mathf.Clamp01(stage), reload);
            else
            {
                ReloadMotion.Rest(held, weapon.ammoInMagazine, reload);
                ReloadMotion.Cycle(held, weapon.sinceShot, weapon.shotInterval, weapon.ammoInMagazine > 0, reload);
                if (settles) ReloadMotion.Settle(leaving, weapon.sinceReloadBreak / ReloadMotion.settleTime, reload);
            }
        }

        void SetPartMeshes(WeaponDefinition held)
        {
            WeaponPart[] parts = holdsGun && held != null ? held.parts : null;
            for (int i = 0; i < partFilters.Length; i++)
            {
                partFilters[i].sharedMesh = parts != null && i < parts.Length ? parts[i].mesh : null;
                partRenderers[i].sharedMaterial = weaponRenderer.sharedMaterial;
            }
            reloadArms = false;
        }

        void PoseReload()
        {
            WeaponDefinition held = weapon.heldWeapon;
            if (held == null || mode != HoldMode.Gun && mode != HoldMode.Pistol) return;
            for (int i = 0; i < partFilters.Length; i++)
            {
                if (partFilters[i].sharedMesh == null) continue;
                ReloadFrame.Place(held.parts[i], reload.parts[i], out Vector3 position, out Quaternion rotation, out Vector3 scale);
                partPivots[i].SetLocalPositionAndRotation(position, rotation);
                partPivots[i].localScale = scale;
            }
            bool busy = reload.pose > 0f || reload.left.weight > 0f || reload.right.weight > 0f;
            if (!busy && !reloadArms) return;
            reloadArms = busy;
            if (leftArm != null) PoseReloadArm(leftArm, reload.left, swimArms ? leftArm.localPosition : leftRest, swimArms ? leftArm.localRotation : LeftSettled(held), -1);
            if (rightArm == null) return;
            if (held.fireMode != FireMode.Bolt) rightArm.SetLocalPositionAndRotation(Vector3.zero, SteadyGrip());
            if (reload.right.weight > 0f) PoseReloadArm(rightArm, reload.right, rightArm.localPosition, rightArm.localRotation, 1);
        }

        Quaternion SteadyGrip() => ReloadMotion.Steady(transform.localPosition, transform.localRotation, rightRestTurn, reload.pose);

        Quaternion LeftSettled(WeaponDefinition held) => reload.pose > 0f && held.supportPoint != Vector3.zero ? ReloadMotion.ArmTurn(transform.localPosition, transform.localRotation, leftRest, held.supportUp, -1) : leftRestTurn;

        void PoseReloadArm(Transform arm, in ReloadHand hand, Vector3 rest, Quaternion restTurn, int side)
        {
            Vector3 point = hand.From(rest, side);
            Quaternion turn = hand.weight > 0f ? ReloadMotion.ArmTurn(transform.localPosition, transform.localRotation, point, hand.up, side, hand.elbow) : restTurn;
            arm.SetLocalPositionAndRotation(point, Quaternion.Slerp(restTurn, turn, hand.weight));
        }

        void ShowParts(bool hide)
        {
            for (int i = 0; i < partRenderers.Length; i++) SetVisible(partRenderers[i], !hide && reload.parts[i].visible && partFilters[i].sharedMesh != null);
        }
    }
}
