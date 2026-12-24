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

        protected override bool canRest => !IsServer || inUse.Value == viewerCount > 0 && stocked.Value != grid.isEmpty;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            inUse.OnValueChanged += OnLookChanged;
            stocked.OnValueChanged += OnLookChanged;
            if (visual != null) visual.Show(inUse.Value, stocked.Value, true);
        }

        public override void OnNetworkDespawn()
        {
            inUse.OnValueChanged -= OnLookChanged;
            stocked.OnValueChanged -= OnLookChanged;
            base.OnNetworkDespawn();
        }

        void OnLookChanged(bool previous, bool next) => Stir();

        public override InventoryModel.Grid EnsureGrid()
        {
            if (IsSpawned) Stir();
            return base.EnsureGrid();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsSpawned) return;
            if (IsServer)
            {
                bool used = viewerCount > 0;
                bool holds = !grid.isEmpty;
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

        public void ServerDropContents(bool collapse)
        {
            if (!IsServer) return;
            ServerCloseAll();
            List<ItemStack> items = ServerTakeAll() ?? new List<ItemStack>();
            StructurePiece owner = piece;
            BuildPiece definition = collapse && owner != null ? owner.definition : null;
            ushort self = definition != null && Game.items != null ? Game.items.IndexOf(definition.item) : (ushort)0;
            if (self != 0) items.Add(new ItemStack(self, 1));
            if (items.Count == 0) return;
            string ownerName = owner != null ? owner.ownerDisplayName : "";
            Vector3 position = transform.position + Vector3.down * 0.4f;
            if (DeathBag.ServerGather(position, items, ownerName) != null) return;
            for (int i = 0; i < items.Count; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 0.8f;
                WorldItem.ServerSpawn(items[i], position + new Vector3(offset.x, 0f, offset.y));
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
