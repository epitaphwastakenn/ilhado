using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class TreasureSystem : NetworkBehaviour
    {
        public const string itemId = "mapa_tesouro";
        public const float digReach = 3.4f;
        public const float digSeconds = 5f;
        public const float digBeat = 0.15f;
        public const float strokeSeconds = 0.62f;
        public const int bottleLimit = 3;
        public const int bottlesPerTide = 2;
        const float bottleReach = 4.2f;
        const float toolSpeed = 1.7f;

        sealed class Ambush
        {
            public Vector3 center;
            public PlayerAgent prey;
            public float at;
            public readonly List<Vector3> spots = new List<Vector3>();
        }

        readonly NetworkList<TreasureBottleState> bottles = new NetworkList<TreasureBottleState>();
        readonly NetworkList<TreasurePitState> pits = new NetworkList<TreasurePitState>();
        readonly List<TreasureChest> chests = new List<TreasureChest>();
        readonly Dictionary<ushort, float> progress = new Dictionary<ushort, float>();
        readonly Dictionary<ulong, float> lastDig = new Dictionary<ulong, float>();
        readonly Dictionary<ushort, float> lastStroke = new Dictionary<ushort, float>();
        readonly Dictionary<ushort, TreasureBottle> bottleViews = new Dictionary<ushort, TreasureBottle>();
        readonly Dictionary<ushort, TreasureMark> markViews = new Dictionary<ushort, TreasureMark>();
        readonly HashSet<ushort> held = new HashSet<ushort>();
        readonly List<ushort> gone = new List<ushort>();
        readonly List<Ambush> ambushes = new List<Ambush>();
        readonly List<Vector3> taken = new List<Vector3>();
        System.Random dice;
        ushort nextId = 1;
        int tideDay;
        bool restored;
        bool subscribed;
        bool stale = true;
        float tick;
        int checkedPit;

        [NonSerialized] public float forcedAmbush = -1f;

        public static TreasureSystem instance { get; private set; }

        public event Action pitsChanged;

        public int bottleCount => bottles.Count;
        public int pitCount => pits.Count;
        public IReadOnlyList<TreasureChest> openChests => chests;
        public TreasureBottleState BottleAt(int index) => bottles[index];
        public TreasurePitState PitAt(int index) => pits[index];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public static bool IsMap(ItemDefinition item) => item != null && item.id == itemId;

        static bool Belongs() => Game.world != null && Game.world.map != null && Game.world.map.biome == Biome.Island;

        public bool TryPit(ushort id, out TreasurePitState pit)
        {
            for (int i = 0; id != 0 && i < pits.Count; i++)
            {
                if (pits[i].id != id) continue;
                pit = pits[i];
                return true;
            }
            pit = default;
            return false;
        }

        int IndexOf(ushort id)
        {
            for (int i = 0; i < pits.Count; i++) if (pits[i].id == id) return i;
            return -1;
        }

        public TreasureMark MarkOf(ushort id) => markViews.TryGetValue(id, out TreasureMark view) ? view : null;

        public TreasureBottle BottleOf(ushort id) => bottleViews.TryGetValue(id, out TreasureBottle view) ? view : null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            bottles.OnListChanged += OnBottles;
            pits.OnListChanged += OnPits;
            GameEvents.localInventoryChanged += OnInventory;
            if (!IsServer || Game.save == null) return;
            Game.save.capturing += OnCapturing;
            subscribed = true;
        }

        public override void OnNetworkDespawn()
        {
            bottles.OnListChanged -= OnBottles;
            pits.OnListChanged -= OnPits;
            GameEvents.localInventoryChanged -= OnInventory;
            if (subscribed && Game.save != null) Game.save.capturing -= OnCapturing;
            subscribed = false;
            foreach (TreasureBottle view in bottleViews.Values) if (view != null) Destroy(view.gameObject);
            foreach (TreasureMark view in markViews.Values) if (view != null) Destroy(view.gameObject);
            bottleViews.Clear();
            markViews.Clear();
            if (instance == this) instance = null;
        }

        void OnBottles(NetworkListEvent<TreasureBottleState> change) => stale = true;

        void OnPits(NetworkListEvent<TreasurePitState> change)
        {
            stale = true;
            pitsChanged?.Invoke();
        }

        void OnInventory() => stale = true;

        void Update()
        {
            if (!IsSpawned || !Game.worldReady || Game.terrain == null || !Game.terrain.isGenerated) return;
            if (stale) RefreshViews();
            if (IsServer) ServerUpdate();
        }

        void RefreshViews()
        {
            TreasureLibrary library = TreasureLibrary.instance;
            if (library == null) return;
            stale = false;
            ReadLocalMaps();
            gone.Clear();
            foreach (ushort id in bottleViews.Keys) gone.Add(id);
            for (int i = 0; i < bottles.Count; i++)
            {
                TreasureBottleState state = bottles[i];
                gone.Remove(state.id);
                if (bottleViews.ContainsKey(state.id)) continue;
                TreasureBottle view = Instantiate(library.bottle).GetComponent<TreasureBottle>();
                view.Place(state);
                bottleViews[state.id] = view;
            }
            for (int i = 0; i < gone.Count; i++)
            {
                if (bottleViews[gone[i]] != null) Destroy(bottleViews[gone[i]].gameObject);
                bottleViews.Remove(gone[i]);
            }
            gone.Clear();
            foreach (ushort id in markViews.Keys) gone.Add(id);
            for (int i = 0; i < pits.Count; i++)
            {
                TreasurePitState state = pits[i];
                bool holds = held.Contains(state.id);
                if (state.risen || !holds && state.dug == 0) continue;
                gone.Remove(state.id);
                if (!markViews.TryGetValue(state.id, out TreasureMark view) || view == null) markViews[state.id] = view = Instantiate(library.mark).GetComponent<TreasureMark>();
                view.Place(state, holds);
            }
            for (int i = 0; i < gone.Count; i++)
            {
                if (markViews[gone[i]] != null) Destroy(markViews[gone[i]].gameObject);
                markViews.Remove(gone[i]);
            }
        }

        void ReadLocalMaps()
        {
            held.Clear();
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.inventory == null || local.inventory.model == null || Game.items == null) return;
            ushort map = Game.items.IndexOf(itemId);
            foreach ((ItemLocation at, ItemStack stack) in Maps(local.inventory.model, map)) if (stack.data != 0) held.Add(stack.data);
        }

        static IEnumerable<(ItemLocation at, ItemStack stack)> Maps(InventoryModel model, ushort map)
        {
            for (int p = 0; p <= (int)InventoryPage.Backpack; p++)
            {
                InventoryModel.Grid page = model.Page((InventoryPage)p);
                if (page == null) continue;
                for (int i = page.items.Count - 1; i >= 0; i--)
                {
                    if (i >= page.items.Count) continue;
                    GridItem item = page.items[i];
                    if (item.stack.item == map) yield return (ItemLocation.AtPage((InventoryPage)p, item.x, item.y), item.stack);
                }
            }
        }

        [Rpc(SendTo.Server)]
        public void TakeBottleRpc(ushort id, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || player.inventory == null) return;
            for (int i = 0; i < bottles.Count; i++)
            {
                TreasureBottleState bottle = bottles[i];
                if (bottle.id != id) continue;
                if ((player.transform.position - bottle.position).sqrMagnitude > bottleReach * bottleReach) return;
                var map = new ItemStack(Game.items.IndexOf(itemId), 1);
                if (!player.inventory.model.CanFit(map))
                {
                    player.inventory.ServerNotify("Sem espaço no inventário.", true);
                    return;
                }
                ushort pit = ServerBury(bottle.position);
                if (pit == 0) return;
                bottles.RemoveAt(i);
                player.inventory.ServerAddOrDrop(new ItemStack(map.item, 1, pit));
                player.inventory.ServerPickupFeedback(map);
                UncorkRpc(bottle.position);
                return;
            }
        }

        [Rpc(SendTo.ClientsAndHost)]
        void UncorkRpc(Vector3 position)
        {
            Sfx.PlayAt(SfxId.WaterExit, position, 0.35f, 1.5f, 18f);
            Sfx.PlayAt(SfxId.PaperOpen, position, 0.7f, 1.05f, 18f);
        }

        [Rpc(SendTo.Server)]
        public void DigRpc(ushort id, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Game.FindPlayer(sender);
            int index = IndexOf(id);
            if (index < 0 || player == null || !player.isAlive || player.inventory == null) return;
            TreasurePitState pit = pits[index];
            float reach = digReach + 1f;
            if (pit.risen || (player.transform.position - pit.position).sqrMagnitude > reach * reach || !Holds(player, id)) return;
            float now = Time.time;
            float since = lastDig.TryGetValue(sender, out float last) ? now - last : 0f;
            lastDig[sender] = now;
            float step = Mathf.Min(since, digBeat * 2.5f) / digSeconds * (HasTool(player) ? toolSpeed : 1f);
            float done = (progress.TryGetValue(id, out float kept) ? kept : pit.dug / 100f) + step;
            progress[id] = done;
            if (!lastStroke.TryGetValue(id, out float struck) || now - struck >= strokeSeconds)
            {
                lastStroke[id] = now;
                StrokeRpc(pit.position, player.transform.position);
            }
            byte shown = (byte)Mathf.Clamp(Mathf.FloorToInt(done * 25f) * 4, 1, 100);
            if (done >= 1f)
            {
                pit.dug = 100;
                pit.risen = true;
                pits[index] = pit;
                progress.Remove(id);
                ServerRaise(pit.id, pit.position, Quaternion.LookRotation(Flat(player.transform.position - pit.position, pit.yaw)).eulerAngles.y);
            }
            else if (shown != pit.dug)
            {
                pit.dug = shown;
                pits[index] = pit;
            }
        }

        static Vector3 Flat(Vector3 way, float yaw)
        {
            way.y = 0f;
            return way.sqrMagnitude > 0.04f ? way.normalized : Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        }

        static bool HasTool(PlayerAgent player)
        {
            ItemDefinition item = player.inventory.heldItem;
            return item != null && (item.id == "picareta" || item.id == "picareta_pedra" || item.id == "machado");
        }

        static bool Holds(PlayerAgent player, ushort id)
        {
            foreach ((ItemLocation at, ItemStack stack) in Maps(player.inventory.model, Game.items.IndexOf(itemId))) if (stack.data == id) return true;
            return false;
        }

        [Rpc(SendTo.ClientsAndHost)]
        void StrokeRpc(Vector3 pit, Vector3 digger)
        {
            Vector3 way = Flat(pit - digger, 0f);
            TreasureLibrary library = TreasureLibrary.instance;
            if (library != null && BossFx.canRender) Vfx.Spawn(library.dig, pit - way * 0.25f + Vector3.up * 0.22f, Quaternion.LookRotation(way + Vector3.up * 0.2f));
            Sfx.PlayAt(SfxId.ImpactDirt, pit, 0.9f, Random.Range(0.72f, 0.84f), 40f);
            Sfx.PlayAt(SfxId.StepGravel, pit, 0.8f, Random.Range(0.8f, 0.95f), 32f);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void UnearthRpc(Vector3 position)
        {
            TreasureLibrary library = TreasureLibrary.instance;
            if (library != null && BossFx.canRender) Vfx.Spawn(library.unearth, position + Vector3.up * 0.05f, Quaternion.identity);
            Sfx.PlayAt(SfxId.Burrow, position, 0.9f, Random.Range(0.85f, 1f), 45f);
        }
    }
}
