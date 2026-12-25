using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class Bed : NetworkBehaviour, IInteractable
    {
        public Vector3 spawnOffset = new Vector3(0f, 0.75f, 0f);
        public float interactRange = 4f;

        public NetworkVariable<FixedString32Bytes> assignedTo = new NetworkVariable<FixedString32Bytes>();

        StructurePiece piece;
        string assignedText = "";
        float nextRequestTime;
        string cachedPrompt;
        string cachedOwner;
        string cachedShared;
        string cachedSharedOwner;

        public string assignedName => assignedText;
        public Vector3 spawnPosition => transform.TransformPoint(spawnOffset);
        public bool isUsable => IsSpawned && (piece == null || piece.isAlive);

        void Awake()
        {
            piece = GetComponent<StructurePiece>();
        }

        public override void OnNetworkSpawn()
        {
            assignedTo.OnValueChanged += OnAssignedChanged;
            assignedText = assignedTo.Value.ToString();
            if (Game.building != null) Game.building.RegisterBed(this);
        }

        public override void OnNetworkDespawn()
        {
            assignedTo.OnValueChanged -= OnAssignedChanged;
            if (Game.building != null) Game.building.UnregisterBed(this);
        }

        public void ServerSetAssigned(string playerName)
        {
            if (!Game.isServer) return;
            assignedTo.Value = BuildingSystem.ToFixed32(playerName);
            assignedText = string.IsNullOrEmpty(playerName) ? "" : playerName;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || !isUsable) return null;
            if (BuildingSystem.SameName(assignedText, viewer.displayName)) return "Sua cama · ponto de renascer";
            if (piece != null && !BuildingSystem.IsAlly(piece, viewer))
            {
                string owner = piece.ownerDisplayName;
                if (cachedPrompt == null || cachedOwner != owner)
                {
                    cachedOwner = owner;
                    cachedPrompt = string.IsNullOrEmpty(owner) ? "Cama" : "Cama de " + owner;
                }
                return cachedPrompt;
            }
            if (assignedText.Length > 0)
            {
                if (cachedShared == null || cachedSharedOwner != assignedText)
                {
                    cachedSharedOwner = assignedText;
                    cachedShared = "Cama de " + assignedText;
                }
                return cachedShared;
            }
            return "[E] Definir como ponto de renascer";
        }

        public bool CanInteract(PlayerAgent viewer)
        {
            if (viewer == null || !viewer.isAlive || !isUsable) return false;
            if (assignedText.Length > 0) return false;
            return piece == null || BuildingSystem.IsAlly(piece, viewer);
        }

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) AssignRpc();
        }

        [Rpc(SendTo.Server)]
        void AssignRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Game.FindPlayer(sender);
            if (player == null || !player.isAlive || !isUsable) return;
            if (Time.time < nextRequestTime) return;
            nextRequestTime = Time.time + 0.5f;
            if (Vector3.Distance(player.eyePosition, transform.position) > interactRange + 1.5f || !InteractSight.ServerReaches(player, this)) return;
            if (piece != null && !BuildingSystem.IsAlly(piece, player)) return;
            if (assignedText.Length > 0) return;
            if (Game.building != null) Game.building.ServerAssignBed(this, player.displayName);
            else ServerSetAssigned(player.displayName);
            AssignedRpc(RpcTarget.Single(sender, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void AssignedRpc(RpcParams rpcParams)
        {
            GameEvents.Notify("Ponto de renascer definido nesta cama", UiTheme.good);
            Sfx.Play(SfxId.UiConfirm);
        }

        void OnAssignedChanged(FixedString32Bytes previous, FixedString32Bytes current)
        {
            assignedText = current.ToString();
        }
    }
}
