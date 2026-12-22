using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildTool
    {
        const int upgradeBlows = 2;
        const float hammerReach = 9f;

        StructurePiece hammerTarget;
        string hammerReason;
        float upgradeHeld;
        int blowsStarted;
        int blowsLanded;
        bool upgradeSpent;

        public StructurePiece hammerPiece => hammerTarget;
        public bool canUpgrade => hammerTarget != null && hammerReason == null;
        public string upgradeReason => hammerReason;
        public float upgradeProgress01 => blowsStarted > 0 && player.weapon != null ? Mathf.Clamp01(upgradeHeld / LandingTime(upgradeBlows)) : 0f;

        float LandingTime(int blow) => player.weapon.blowLength * (blow - 1) + player.weapon.blowContact;

        void RestHammer()
        {
            upgradeHeld = 0f;
            blowsStarted = 0;
            blowsLanded = 0;
        }

        void UpdateHammer(bool blocked)
        {
            StructurePiece previous = hammerTarget;
            hammerTarget = blocked ? null : FindHammerTarget();
            hammerReason = null;
            bool held = !blocked && GameInput.aimHeld;
            if (!held) upgradeSpent = false;
            if (hammerTarget == null || hammerTarget != previous) RestHammer();
            if (hammerTarget == null || hammerTarget.kind == PieceKind.Placeable || Game.building == null) return;
            bool allowed = Game.building.CanUpgrade(hammerTarget, player, out hammerReason);
            if (!held || upgradeSpent)
            {
                RestHammer();
                return;
            }
            if (!allowed)
            {
                upgradeSpent = true;
                RestHammer();
                GameEvents.Notify(hammerReason, UiTheme.bad);
                Sfx.Play(SfxId.UiError, 0.6f);
                return;
            }
            if (blowsStarted > 0) upgradeHeld += Time.deltaTime;
            if (blowsStarted == blowsLanded && blowsStarted < upgradeBlows && player.weapon.StartBlow()) upgradeHeld = player.weapon.blowLength * blowsStarted++;
            if (blowsLanded == blowsStarted || upgradeHeld < LandingTime(blowsStarted)) return;
            blowsLanded++;
            Sfx.PlayAt(SfxId.HammerHit, hammerTarget.center, 0.7f, 0.95f + blowsLanded * 0.12f);
            hammerTarget.Nudge(0.2f + blowsLanded * 0.08f);
            if (blowsLanded < upgradeBlows) return;
            upgradeSpent = true;
            RestHammer();
            UpgradeRpc(new NetworkObjectReference(hammerTarget.NetworkObject));
        }

        StructurePiece FindHammerTarget()
        {
            WeaponDefinition held = player.weapon != null ? player.weapon.heldWeapon : null;
            if (held == null || !held.repairsStructures) return null;
            if (!StructurePiece.TryGetAimed(player.AimRay(), 14f, out StructurePiece piece)) return null;
            return Vector3.Distance(player.eyePosition, piece.center) <= hammerReach ? piece : null;
        }

        [Rpc(SendTo.Server)]
        void UpgradeRpc(NetworkObjectReference target, RpcParams rpcParams = default)
        {
            if (!ServerAccept(rpcParams)) return;
            BuildingSystem building = Game.building;
            if (building == null || !target.TryGet(out NetworkObject networkObject)) return;
            StructurePiece piece = networkObject.GetComponent<StructurePiece>();
            if (piece == null) return;
            if (!building.ServerUpgrade(piece, player, out string reason)) BuildFailedRpc(BuildingSystem.ToFixed128(reason));
        }
    }
}
