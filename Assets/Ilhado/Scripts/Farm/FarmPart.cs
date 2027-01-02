using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract class FarmPart : NetworkBehaviour
    {
        StructurePiece cachedPiece;
        float serverNextTime;

        public StructurePiece piece
        {
            get
            {
                if (cachedPiece == null) cachedPiece = GetComponent<StructurePiece>();
                return cachedPiece;
            }
        }

        public bool isUsable => IsSpawned && piece != null && piece.isAlive;
        public virtual bool standsAlone => false;

        public virtual void ServerCapture(StructureSave save)
        {
        }

        public virtual void ServerPrepare(StructureSave state, bool fresh)
        {
        }

        public virtual void ServerReturn(PlayerAgent player)
        {
        }

        protected bool Accepts(RpcParams rpcParams, bool ally, out PlayerAgent player)
        {
            player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !isUsable || Time.time < serverNextTime) return false;
            if (ally && !BuildingSystem.IsAlly(piece, player)) return false;
            if (Vector3.Distance(player.eyePosition, piece.center) > 6.5f) return false;
            serverNextTime = Time.time + 0.15f;
            return true;
        }

        protected static ItemDefinition Held(PlayerAgent player)
        {
            if (player == null || player.inventory == null) return null;
            ItemStack held = player.inventory.heldStack;
            return held.isEmpty ? null : held.definition;
        }
    }
}
