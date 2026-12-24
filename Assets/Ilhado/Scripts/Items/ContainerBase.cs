using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class ContainerBase : NetworkBehaviour, IInteractable
    {
        public int width = 6;
        public int height = 4;
        public string title = "Caixa";
        public float openRange = 4f;
        public float keepOpenRange = 6f;
        public bool masculine;
        public ContainerVisual visual;

        public NetworkVariable<FixedString64Bytes> networkTitle = new NetworkVariable<FixedString64Bytes>();

        const float blindSeconds = 0.6f;

        readonly List<ulong> viewers = new List<ulong>();
        readonly List<float> blindTimes = new List<float>();
        string cachedTitle;
        string openPrompt;
        string lockedPrompt;
        int syncedVersion = -1;
        float viewerCheckTimer;
        Bounds sight;
        bool sightKnown;
        bool stirred;

        public static ContainerBase current { get; private set; }

        public InventoryModel.Grid grid { get; protected set; }
        public ContainerSnapshot localSnapshot { get; private set; }

        public event Action changed;

        public IReadOnlyList<ulong> viewerIds => viewers;
        public int viewerCount => viewers.Count;
        public bool isOpenLocally => current == this;
        public string displayTitle => string.IsNullOrEmpty(cachedTitle) ? title : cachedTitle;
        public bool isEmpty => IsServer || !IsSpawned ? EnsureGrid().isEmpty : localSnapshot.isEmpty;

        protected virtual bool canRest => false;

        protected virtual SfxId openSound => visual != null ? visual.openSfx : SfxId.UiOpen;

        public Bounds sightBox
        {
            get
            {
                if (!sightKnown) MeasureSight();
                return sight;
            }
        }

        public override void OnNetworkSpawn()
        {
            networkTitle.OnValueChanged += OnTitleChanged;
            if (IsServer)
            {
                EnsureGrid();
                if (networkTitle.Value.IsEmpty) networkTitle.Value = ItemText.Fixed64(title);
            }
            else if (grid == null)
            {
                grid = new InventoryModel.Grid(width, height);
            }
            RefreshTitle();
            Stir();
        }

        public override void OnNetworkDespawn()
        {
            networkTitle.OnValueChanged -= OnTitleChanged;
            viewers.Clear();
            blindTimes.Clear();
            if (current != this) return;
            current = null;
            GameEvents.RaiseContainerClosed();
        }

        protected void Stir()
        {
            stirred = true;
            if (!enabled) enabled = true;
        }

        protected virtual void Update()
        {
            stirred = false;
            if (!IsSpawned || !IsServer || viewers.Count == 0) return;
            viewerCheckTimer -= Time.deltaTime;
            if (viewerCheckTimer > 0f) return;
            viewerCheckTimer = 0.25f;
            CheckViewers();
        }

        protected virtual void LateUpdate()
        {
            if (!IsSpawned) return;
            if (IsServer && grid != null && grid.version != syncedVersion)
            {
                syncedVersion = grid.version;
                SyncViewers();
            }
            if (canRest && !stirred && viewers.Count == 0) enabled = false;
        }

        public virtual InventoryModel.Grid EnsureGrid()
        {
            if (grid == null) grid = new InventoryModel.Grid(Mathf.Max(1, width), Mathf.Max(1, height));
            return grid;
        }

        public virtual string refusal => "Isso não cabe aqui.";

        public virtual bool Accepts(ItemDefinition item) => true;

        public virtual bool CanAccess(PlayerAgent player) => player != null && player.isAlive;

        public bool Sees(PlayerAgent player) => ContainerSight.Sees(player, this);

        public virtual string GetPrompt(PlayerAgent viewer)
        {
            if (openPrompt == null) RefreshTitle();
            return CanAccess(viewer) ? openPrompt : lockedPrompt;
        }

        public virtual bool CanInteract(PlayerAgent viewer)
        {
            if (visual != null) visual.Stir();
            return IsSpawned && viewer != null && viewer.isAlive;
        }

        public virtual void Interact(PlayerAgent viewer)
        {
            if (!IsSpawned) return;
            if (!CanAccess(viewer))
            {
                Sfx.Play(SfxId.DoorLocked, 0.8f);
                GameEvents.Notify(displayTitle + (masculine ? " está trancado." : " está trancada."), UiTheme.bad);
                return;
            }
            RequestOpenRpc();
        }

        public bool ServerCanUse(PlayerAgent player)
        {
            return player != null && player.isAlive && DistanceTo(player) <= keepOpenRange + 0.75f && CanAccess(player) && (IsViewer(player.OwnerClientId) || Sees(player));
        }

        public bool IsViewer(ulong clientId) => viewers.Contains(clientId);

        public int ServerAdd(ItemStack stack) => stack.isEmpty ? 0 : EnsureGrid().Insert(stack);

        public bool ServerTake(int x, int y, int amount, out ItemStack taken) => EnsureGrid().TryTake(x, y, amount, out taken);

        public bool ServerPut(int x, int y, bool rotated, ItemStack stack) => EnsureGrid().Place(x, y, rotated, stack);

        public List<ItemStack> ServerTakeAll() => EnsureGrid().TakeAll();

        public void ServerClear() => EnsureGrid().Clear();

        public void ServerMarkChanged() => syncedVersion = -1;

        public void ServerResize(int newWidth, int newHeight)
        {
            width = Mathf.Clamp(newWidth, 1, 254);
            height = Mathf.Clamp(newHeight, 1, 254);
            EnsureGrid().Resize(width, height);
        }

        public InventorySave ServerCapture() => InventorySave.FromGrid(EnsureGrid(), Game.items);

        public void ServerRestore(InventorySave save)
        {
            InventoryModel.Grid target = EnsureGrid();
            target.Clear();
            if (save == null) return;
            var leftovers = new List<ItemStack>();
            save.ToGrid(target, Game.items, leftovers);
            for (int i = 0; i < leftovers.Count; i++) WorldItem.ServerSpawn(leftovers[i], transform.position + Vector3.up);
        }

        public void ServerCloseAll()
        {
            for (int i = viewers.Count - 1; i >= 0; i--) SendForceClose(viewers[i]);
            viewers.Clear();
            blindTimes.Clear();
        }

        [Rpc(SendTo.Server)]
        public void RequestOpenRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Game.FindPlayer(sender);
            if (player == null || !player.isAlive || DistanceTo(player) > openRange + 1f || !CanAccess(player) || !Sees(player)) return;
            EnsureGrid();
            OnServerOpening(player);
            if (!viewers.Contains(sender))
            {
                viewers.Add(sender);
                blindTimes.Add(0f);
                Stir();
            }
            OpenRpc(ContainerSnapshot.From(grid), RpcTarget.Single(sender, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.Server)]
        public void RequestCloseRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            if (!RemoveViewer(viewers.IndexOf(sender))) return;
            OnServerClosed(sender);
            ClosedRpc(RpcTarget.Single(sender, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void OpenRpc(ContainerSnapshot snapshot, RpcParams rpcParams = default)
        {
            ApplySnapshot(snapshot);
            if (current != null && current != this && current.IsSpawned) current.RequestCloseRpc();
            current = this;
            Sfx.Play(openSound, 0.7f, visual != null ? visual.pitch : 1f);
            changed?.Invoke();
            GameEvents.RaiseContainerOpened(this);
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void SyncRpc(ContainerSnapshot snapshot, RpcParams rpcParams = default)
        {
            ApplySnapshot(snapshot);
            changed?.Invoke();
            if (current == this) GameEvents.RaiseLocalInventoryChanged();
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void ClosedRpc(RpcParams rpcParams = default)
        {
            if (current == this) current = null;
        }

        [Rpc(SendTo.SpecifiedInParams)]
        void ForceCloseRpc(RpcParams rpcParams = default)
        {
            if (current != this) return;
            current = null;
            GameEvents.RaiseContainerClosed();
        }

        protected virtual void OnServerOpening(PlayerAgent player)
        {
        }

        protected virtual void OnServerClosed(ulong clientId)
        {
        }

        protected float DistanceTo(PlayerAgent player) => player != null ? Vector3.Distance(player.transform.position, transform.position) : float.MaxValue;

        protected bool PlayerNearby(float radius)
        {
            float radiusSquared = radius * radius;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.isAlive && (player.transform.position - transform.position).sqrMagnitude < radiusSquared) return true;
            }
            return false;
        }

        void ApplySnapshot(ContainerSnapshot snapshot)
        {
            localSnapshot = snapshot;
            if (IsServer) return;
            if (snapshot.width > 0 && snapshot.height > 0)
            {
                width = snapshot.width;
                height = snapshot.height;
            }
            if (grid == null) grid = new InventoryModel.Grid(snapshot.width, snapshot.height);
            snapshot.ApplyTo(grid);
        }

        void CheckViewers()
        {
            for (int i = viewers.Count - 1; i >= 0; i--)
            {
                ulong id = viewers[i];
                PlayerAgent player = Game.FindPlayer(id);
                if (player != null && player.isAlive && DistanceTo(player) <= keepOpenRange && CanAccess(player) && KeepsSight(i, player)) continue;
                RemoveViewer(i);
                OnServerClosed(id);
                SendForceClose(id);
            }
        }

        bool KeepsSight(int index, PlayerAgent player)
        {
            blindTimes[index] = Sees(player) ? 0f : blindTimes[index] + 0.25f;
            return blindTimes[index] < blindSeconds;
        }

        bool RemoveViewer(int index)
        {
            if (index < 0) return false;
            viewers.RemoveAt(index);
            blindTimes.RemoveAt(index);
            return true;
        }

        void MeasureSight()
        {
            sightKnown = true;
            BoxCollider best = null;
            foreach (BoxCollider box in GetComponentsInChildren<BoxCollider>())
            {
                if (best == null || best.isTrigger && !box.isTrigger) best = box;
            }
            if (best == null)
            {
                sight = new Bounds(Vector3.up * 0.25f, Vector3.one * 0.4f);
                return;
            }
            Vector3 center = transform.InverseTransformPoint(best.transform.TransformPoint(best.center));
            sight = new Bounds(center, best.size);
        }

        void SyncViewers()
        {
            if (viewers.Count == 0) return;
            ContainerSnapshot snapshot = ContainerSnapshot.From(grid);
            for (int i = viewers.Count - 1; i >= 0; i--)
            {
                ulong id = viewers[i];
                if (!IsConnected(id))
                {
                    RemoveViewer(i);
                    continue;
                }
                SyncRpc(snapshot, RpcTarget.Single(id, RpcTargetUse.Temp));
            }
        }

        void SendForceClose(ulong clientId)
        {
            if (IsSpawned && IsConnected(clientId)) ForceCloseRpc(RpcTarget.Single(clientId, RpcTargetUse.Temp));
        }

        bool IsConnected(ulong clientId)
        {
            NetworkManager manager = NetworkManager;
            return manager != null && (clientId == manager.LocalClientId || manager.ConnectedClients.ContainsKey(clientId));
        }

        void OnTitleChanged(FixedString64Bytes previous, FixedString64Bytes next) => RefreshTitle();

        void RefreshTitle()
        {
            string value = networkTitle.Value.ToString();
            cachedTitle = string.IsNullOrEmpty(value) ? title : value;
            openPrompt = "[E] Abrir " + cachedTitle;
            lockedPrompt = cachedTitle + (masculine ? " (trancado)" : " (trancada)");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            current = null;
        }
    }
}
