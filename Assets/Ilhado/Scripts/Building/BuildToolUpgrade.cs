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
            if (hammerTarget != null && hammerTarget.furniture != null) UpdateVariant(held);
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
            Ray ray = player.AimRay();
            StructurePiece.TryGetAimed(ray, 14f, out StructurePiece piece);
            TryGetSoft(ray, ref piece);
            if (piece == null) return null;
            return Vector3.Distance(player.eyePosition, piece.center) <= hammerReach ? piece : null;
        }

        void TryGetSoft(Ray ray, ref StructurePiece piece)
        {
            if (Game.building != null && Game.building.TryAimWire(ray, 5f, ref piece)) return;
            var use = player.interactor != null ? player.interactor.current as FurnitureUse : null;
            if (use == null || !use.TryGetComponent(out StructurePiece found) || !found.isAlive || found.furniture == null || !found.furniture.opens) return;
            for (int i = 0; i < found.colliders.Length; i++)
            {
                if (found.colliders[i] == null || !found.colliders[i].isTrigger || !found.colliders[i].Raycast(ray, out _, 14f)) continue;
                piece = found;
                return;
            }
        }

        void UpdateVariant(bool held)
        {
            if (!held || upgradeSpent || !hammerTarget.furniture.hasVariants) return;
            upgradeSpent = true;
            if (!BuildingSystem.IsAlly(hammerTarget, player))
            {
                Sfx.Play(SfxId.UiError, 0.6f);
                return;
            }
            if (player.weapon != null) player.weapon.StartBlow();
            hammerTarget.furniture.AskVariant();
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
