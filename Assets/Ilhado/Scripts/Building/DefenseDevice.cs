using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract class DefenseDevice : NetworkBehaviour
    {
        public const float holdTime = 0.45f;

        StructurePiece cachedPiece;
        bool settled;

        public StructurePiece piece
        {
            get
            {
                if (cachedPiece == null) cachedPiece = GetComponent<StructurePiece>();
                return cachedPiece;
            }
        }

        public bool isUsable => IsSpawned && piece != null && piece.isAlive;
        public virtual string killerName => "uma armadilha";
        public virtual bool switches => false;
        public virtual float playerDamage => PvpDamage.multiplier;

        public override void OnNetworkSpawn() => Defenses.Add(this);

        public override void OnNetworkDespawn() => Defenses.Remove(this);

        public abstract string Prompt(PlayerAgent viewer);

        public virtual bool Takes(ItemDefinition item) => true;

        public virtual string refusal => "Isso não cabe aqui.";

        public virtual void AskSwitch()
        {
        }

        public virtual void ServerCapture(StructureSave save)
        {
        }

        public virtual void ServerPrepare(StructureSave state, bool fresh)
        {
        }

        public virtual void ServerReturn(PlayerAgent player)
        {
        }

        public virtual Vector3 ShowShot(ProjectileSpec spec) => spec.origin;

        protected void Settle()
        {
            if (settled || !Game.worldReady || piece == null) return;
            settled = true;
            if (this is Sentry) GroundLean.Fit(transform, Defenses.sentryId);
            else piece.Lean(GroundLean.Of(transform));
        }

        protected bool Accepts(RpcParams rpcParams, out PlayerAgent player)
        {
            player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !isUsable || !BuildingSystem.IsAlly(piece, player)) return false;
            if (Vector3.Distance(player.eyePosition, piece.center) >= 5.5f) return false;
            return TryGetComponent(out IInteractable use) ? InteractSight.ServerReaches(player, use) : InteractSight.ServerReaches(player, piece.center, 0.5f);
        }

        protected static void Tell(PlayerAgent player, string text, Color color)
        {
            if (player != null && Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, text, color);
        }
    }
}
