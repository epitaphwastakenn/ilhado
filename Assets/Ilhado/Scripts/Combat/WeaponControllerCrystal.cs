using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        float crystalShotAt = -10f;
        float crystalWear;

        public bool hasCrystal => isGunHeld && OverCrystal.IsMounted(heldExtraValue);
        public int crystalWorn => OverCrystal.WearOf(heldExtraValue);

        void RefreshCrystal(uint extra)
        {
            WeaponDefinition before = heldWeapon;
            heldExtraValue = extra;
            heldWeapon = WeaponFit.Of(heldItem, extra);
            if (shotWeapon == before) shotWeapon = heldWeapon;
            if (boltWeapon == before) boltWeapon = heldWeapon;
            if (caseWeapon == before) caseWeapon = heldWeapon;
        }

        void UpdateCrystal()
        {
            if (viewMuzzle == null && worldMuzzle == null) return;
            float left = OverCrystal.Left01(heldExtraValue);
            float since = Time.time - crystalShotAt;
            if (viewMuzzle is CrystalGear near) near.Charge(left, since);
            if (worldMuzzle is CrystalGear far) far.Charge(left, since);
        }

        void ServerWearCrystal(WeaponDefinition weapon)
        {
            uint extra = inventory.heldStack.extra;
            uint worn = OverCrystal.Spend(extra, weapon, ref crystalWear);
            if (worn == extra) return;
            inventory.ServerSetHeldExtra(worn);
            if (OverCrystal.IsLit(worn)) return;
            crystalWear = 0f;
            CrystalDiedRpc();
            inventory.ServerNotify("O cristal apagou. Repare na bancada, com Estilhaço de Geodo.", true);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CrystalDiedRpc()
        {
            if (IsOwner)
            {
                Sfx.Play(SfxId.CrystalBreak, 0.9f, 1.15f);
                if (cameraRig != null) cameraRig.AddShake(0.12f);
            }
            else Sfx.PlayAt(SfxId.CrystalBreak, transform.position + Vector3.up * 1.4f, 0.9f, 1.15f);
            CrystalLibrary fx = CrystalLibrary.instance;
            if (fx == null || !CombatLibrary.canRender) return;
            if (ownFirstPerson)
            {
                Transform tip = viewModel.muzzle;
                if (tip != null && fx.snapView != null) Vfx.Spawn(fx.snapView, tip.position, tip.rotation, 1f, tip);
                return;
            }
            if (fx.snapWorld != null && TryGetWorldMuzzle(out Vector3 muzzle)) Vfx.Spawn(fx.snapWorld, muzzle, WorldMuzzleRotation(transform.forward), 1f);
        }
    }
}
