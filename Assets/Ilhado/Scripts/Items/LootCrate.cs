using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class LootCrate : ContainerBase
    {
        public string lootTableId;
        public float refillMinMinutes = 20f;
        public float refillMaxMinutes = 30f;
        public float staleMinutes = 45f;
        public float blockRadius = 30f;
        public Transform lid;
        public Vector3 lidOpenEuler = new Vector3(108f, 0f, 0f);
        public float lidSpeed = 3.5f;

        public NetworkVariable<FixedString32Bytes> networkLootTableId = new NetworkVariable<FixedString32Bytes>();
        public NetworkVariable<bool> opened = new NetworkVariable<bool>();

        readonly List<ItemStack> rolled = new List<ItemStack>();
        Quaternion lidClosed = Quaternion.identity;
        string syncedTableId;
        bool hasLoot;
        double rolledTime;
        double emptiedTime = -1;
        float refillDelay;
        float checkTimer;
        float lidBlend;

        public bool isLooted => opened.Value;
        public string tableId => !string.IsNullOrEmpty(lootTableId) ? lootTableId : networkLootTableId.Value.ToString();

        protected override SfxId openSound => SfxId.ChestOpen;

        void Awake()
        {
            if (lid != null) lidClosed = lid.localRotation;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (IsServer)
            {
                SyncTableId();
                opened.Value = false;
                checkTimer = Random.Range(0f, 2f);
            }
            lidBlend = opened.Value ? 1f : 0f;
            ApplyLid();
        }

        protected override void Update()
        {
            base.Update();
            if (IsSpawned && IsServer) ServerTick();
            AnimateLid();
        }

        public void ServerRefill()
        {
            ServerClear();
            hasLoot = false;
            emptiedTime = -1;
            opened.Value = false;
        }

        public override bool CanAccess(PlayerAgent player) => base.CanAccess(player) && (IsViewer(player.OwnerClientId) || !GroundLoot.BehindGlass(player.eyePosition, transform.position));

        public CrateSave ServerCaptureCrate()
        {
            if (!hasLoot) return null;
            double now = Time.timeAsDouble;
            double left = staleMinutes * 60f - (now - rolledTime);
            if (EnsureGrid().isEmpty) left = emptiedTime < 0 ? RollRefillDelay() : refillDelay - (now - emptiedTime);
            return new CrateSave { position = transform.position, opened = opened.Value, refillSeconds = Mathf.Max(0f, (float)left), items = ServerCapture() };
        }

        public void ServerRestoreCrate(CrateSave save)
        {
            if (!IsServer || save == null) return;
            ServerRestore(save.items);
            double now = Time.timeAsDouble;
            hasLoot = true;
            opened.Value = save.opened;
            refillDelay = Mathf.Max(0f, save.refillSeconds);
            rolledTime = now - (staleMinutes * 60f - refillDelay);
            emptiedTime = EnsureGrid().isEmpty ? now : -1;
        }

        float RollRefillDelay() => Random.Range(refillMinMinutes, Mathf.Max(refillMinMinutes, refillMaxMinutes)) * 60f;

        protected override void OnServerOpening(PlayerAgent player) => ServerOpen(player);

        public void ServerOpen(PlayerAgent player)
        {
            SyncTableId();
            if (!hasLoot)
            {
                if (EnsureGrid().isEmpty) Roll(player);
                hasLoot = true;
                rolledTime = Time.timeAsDouble;
                emptiedTime = -1;
            }
            opened.Value = true;
        }

        void Roll(PlayerAgent player)
        {
            LootTable table = Game.data != null ? Game.data.FindLoot(tableId) : null;
            if (table == null) return;
            float luck = player != null && player.stats != null ? player.stats.Get(StatId.LootLuckPercent) : 0f;
            rolled.Clear();
            table.Roll(rolled, luck);
            InventoryModel.Grid target = EnsureGrid();
            for (int i = 0; i < rolled.Count; i++) target.Insert(rolled[i]);
            rolled.Clear();
        }

        void ServerTick()
        {
            checkTimer -= Time.deltaTime;
            if (checkTimer > 0f) return;
            checkTimer = 2f;
            SyncTableId();
            if (!hasLoot) return;
            double now = Time.timeAsDouble;
            bool empty = EnsureGrid().isEmpty;
            if (!empty)
            {
                emptiedTime = -1;
            }
            else if (emptiedTime < 0)
            {
                emptiedTime = now;
                refillDelay = RollRefillDelay();
            }
            bool due = empty ? now - emptiedTime >= refillDelay : now - rolledTime >= staleMinutes * 60f;
            if (!due || viewerCount > 0 || PlayerNearby(blockRadius)) return;
            ServerRefill();
        }

        void SyncTableId()
        {
            if (string.IsNullOrEmpty(lootTableId) || lootTableId == syncedTableId) return;
            syncedTableId = lootTableId;
            networkLootTableId.Value = ItemText.Fixed32(lootTableId);
        }

        void AnimateLid()
        {
            if (lid == null) return;
            float target = opened.Value ? 1f : 0f;
            if (lidBlend == target) return;
            lidBlend = Mathf.MoveTowards(lidBlend, target, Time.deltaTime * lidSpeed);
            ApplyLid();
        }

        void ApplyLid()
        {
            if (lid == null) return;
            float eased = lidBlend * lidBlend * (3f - 2f * lidBlend);
            lid.localRotation = lidClosed * Quaternion.Euler(lidOpenEuler * eased);
        }
    }
}
