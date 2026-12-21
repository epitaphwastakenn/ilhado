using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class StorageBox : ContainerBase
    {
        public NetworkVariable<bool> inUse = new NetworkVariable<bool>();
        public NetworkVariable<bool> stocked = new NetworkVariable<bool>();

        StructurePiece cachedPiece;

        public StructurePiece piece
        {
            get
            {
                if (cachedPiece == null) cachedPiece = GetComponent<StructurePiece>();
                return cachedPiece;
            }
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (visual != null) visual.Show(inUse.Value, stocked.Value, true);
        }

        protected override void Update()
        {
            base.Update();
            if (!IsSpawned) return;
            if (IsServer)
            {
                bool used = viewerCount > 0;
                bool holds = !EnsureGrid().isEmpty;
                if (inUse.Value != used) inUse.Value = used;
                if (stocked.Value != holds) stocked.Value = holds;
            }
            if (visual != null) visual.Show(inUse.Value, stocked.Value, false);
        }

        public override bool CanAccess(PlayerAgent player)
        {
            if (!base.CanAccess(player)) return false;
            StructurePiece owner = piece;
            if (owner == null) return true;
            return owner.isAlive && BuildingSystem.IsAlly(owner, player);
        }

        public void ServerDropContents()
        {
            if (!IsServer) return;
            ServerCloseAll();
            List<ItemStack> items = ServerTakeAll();
            if (items == null || items.Count == 0) return;
            StructurePiece owner = piece;
            string ownerName = owner != null ? owner.ownerDisplayName : "";
            Vector3 position = transform.position + Vector3.up * 0.35f;
            if (DeathBag.ServerSpawn(position, items, ownerName) != null) return;
            for (int i = 0; i < items.Count; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 0.8f;
                WorldItem.ServerSpawn(items[i], position + new Vector3(offset.x, 0.3f, offset.y));
            }
        }

        public void ServerCapture(StructureSave save)
        {
            if (save == null || !IsServer) return;
            save.storage = ServerCapture();
        }

        public void ServerRestore(StructureSave save)
        {
            if (save == null || !IsServer || save.storage == null || save.storage.isEmpty) return;
            ServerRestore(save.storage);
        }
    }
}
