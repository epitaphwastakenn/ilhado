using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FishingSystem : NetworkBehaviour
    {
        public const string linePath = "LinhaPesca";
        public const float flySeconds = 0.8f;
        public const float biteSeconds = 1.25f;
        const float lateSeconds = 0.35f;
        const float nibbleSeconds = 0.4f;
        const float longest = 27f;
        const float pullReach = 40f;
        const float rainHurry = 0.6f;

        sealed class Cast
        {
            public int kind;
            public int nibbles;
            public float next;
            public float fightAt;
            public float startGap;
        }

        readonly NetworkList<FishingLineState> lines = new NetworkList<FishingLineState>();
        readonly Dictionary<ulong, Cast> casts = new Dictionary<ulong, Cast>();
        readonly Dictionary<ulong, FishingLine> views = new Dictionary<ulong, FishingLine>();
        readonly List<ulong> gone = new List<ulong>();
        GameObject linePrefab;
        bool stale = true;

        [NonSerialized] public int forcedKind = -1;
        [NonSerialized] public float forcedWait = -1f;

        public static FishingSystem instance { get; private set; }

        public static event Action<PlayerAgent, ItemDefinition, int> landed;

        public int lineCount => lines.Count;
        public double clock => IsSpawned && NetworkManager != null ? NetworkManager.ServerTime.Time : 0d;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            landed = null;
        }

        public bool TryLine(ulong owner, out FishingLineState state)
        {
            int index = IndexOf(owner);
            state = index >= 0 ? lines[index] : default;
            return index >= 0;
        }

        public FishingLine ViewOf(ulong owner) => views.TryGetValue(owner, out FishingLine view) ? view : null;

        int IndexOf(ulong owner)
        {
            if (!IsSpawned) return -1;
            for (int i = 0; i < lines.Count; i++) if (lines[i].owner == owner) return i;
            return -1;
        }

        public override void OnNetworkSpawn()
        {
            instance = this;
            linePrefab = Resources.Load<GameObject>(linePath);
            lines.OnListChanged += OnLines;
            stale = true;
        }

        public override void OnNetworkDespawn()
        {
            lines.OnListChanged -= OnLines;
            foreach (FishingLine view in views.Values) if (view != null) Destroy(view.gameObject);
            views.Clear();
            casts.Clear();
            if (instance == this) instance = null;
        }

        void OnLines(NetworkListEvent<FishingLineState> change) => stale = true;

        void Update()
        {
            if (!IsSpawned || !Game.worldReady) return;
            if (IsServer) for (int i = lines.Count - 1; i >= 0; i--) ServerStep(i);
            if (stale) RefreshViews();
        }

        void RefreshViews()
        {
            stale = false;
            if (linePrefab == null || !CombatLibrary.canRender) return;
            gone.Clear();
            foreach (ulong owner in views.Keys) gone.Add(owner);
            for (int i = 0; i < lines.Count; i++)
            {
                ulong owner = lines[i].owner;
                gone.Remove(owner);
                if (views.TryGetValue(owner, out FishingLine known) && known != null) continue;
                FishingLine view = Instantiate(linePrefab).GetComponent<FishingLine>();
                view.owner = owner;
                views[owner] = view;
            }
            for (int i = 0; i < gone.Count; i++)
            {
                if (views[gone[i]] != null) Destroy(views[gone[i]].gameObject);
                views.Remove(gone[i]);
            }
        }

        static bool Fishes(PlayerAgent player) => player != null && player.isAlive && player.inventory != null && FishingRod.Holds(player.inventory.heldItem) && (player.motor == null || !player.motor.isSwimming) && (player.seat == null || !player.seat.isPosed || VehicleBoat.Angler(player));

        static float Planar(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        void ServerStep(int index)
        {
            FishingLineState state = lines[index];
            PlayerAgent player = Game.FindPlayer(state.owner);
            float reach = state.phase == FishPhase.Fight ? pullReach : longest;
            if (!casts.TryGetValue(state.owner, out Cast cast) || !Fishes(player) || Planar(player.transform.position, state.spot) > reach)
            {
                Remove(index);
                return;
            }
            if (state.phase == FishPhase.Fight || Time.time < cast.next) return;
            switch (state.phase)
            {
                case FishPhase.Flying:
                    Settle(ref state, cast);
                    break;
                case FishPhase.Waiting:
                    if (cast.nibbles > 0)
                    {
                        cast.nibbles--;
                        state.phase = FishPhase.Nibble;
                        cast.next = Time.time + nibbleSeconds;
                    }
                    else
                    {
                        state.phase = FishPhase.Bite;
                        state.kind = (byte)cast.kind;
                        cast.next = Time.time + biteSeconds + lateSeconds;
                    }
                    break;
                case FishPhase.Nibble:
                    state.phase = FishPhase.Waiting;
                    cast.next = Time.time + Random.Range(0.7f, 1.7f);
                    break;
                case FishPhase.Bite:
                    player.inventory.ServerNotify("O peixe levou a isca e foi embora.", false);
                    Settle(ref state, cast);
                    break;
            }
            state.since = clock;
            lines[index] = state;
        }

        void Settle(ref FishingLineState state, Cast cast)
        {
            Biome biome = Game.world != null && Game.world.map != null ? Game.world.map.biome : Biome.Island;
            WeatherSystem weather = WeatherSystem.instance;
            bool wet = weather != null && weather.isLive && (weather.now.Value.kind == WeatherKind.Rain || weather.now.Value.kind == WeatherKind.Storm);
            cast.kind = forcedKind >= 0 ? forcedKind : FishBook.Roll(FishBook.PlaceAt(state.spot), FishBook.LandOf(biome), FishingSpots.DepthAt(state.spot), Random.value);
            cast.nibbles = Random.Range(0, 3);
            cast.next = Time.time + (forcedWait >= 0f ? forcedWait : Random.Range(4f, 13f) * (wet ? rainHurry : 1f));
            state.phase = FishPhase.Waiting;
        }

        void Remove(int index)
        {
            casts.Remove(lines[index].owner);
            lines.RemoveAt(index);
        }

        [Rpc(SendTo.Server)]
        public void CastRpc(Vector3 spot, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Game.FindPlayer(sender);
            if (!Fishes(player) || IndexOf(sender) >= 0 || Game.terrain == null || !float.IsFinite(spot.x + spot.y + spot.z)) return;
            spot.y = Game.terrain.seaLevel;
            if (Planar(player.transform.position, spot) > FishingSpots.farthest + 2f || FishingSpots.DepthAt(spot) < FishingSpots.shallowest * 0.8f) return;
            casts[sender] = new Cast { next = Time.time + flySeconds };
            lines.Add(new FishingLineState { owner = sender, spot = spot, phase = FishPhase.Flying, gap = Planar(player.transform.position, spot), since = clock });
            CastShownRpc(sender, player.transform.position);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void CastShownRpc(ulong owner, Vector3 from)
        {
            if (NetworkManager.LocalClientId != owner) Sfx.PlayAt(SfxId.Whoosh, from + Vector3.up * 1.6f, 0.45f, 1.35f, 22f);
        }

        [Rpc(SendTo.Server)]
        public void ClickRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            int index = IndexOf(sender);
            if (index < 0 || !casts.TryGetValue(sender, out Cast cast)) return;
            FishingLineState state = lines[index];
            PlayerAgent player = Game.FindPlayer(sender);
            if (state.phase == FishPhase.Flying || state.phase == FishPhase.Fight || player == null) return;
            if (state.phase != FishPhase.Bite)
            {
                if (state.phase == FishPhase.Nibble) player.inventory.ServerNotify("Cedo demais: ele só estava beliscando.", false);
                Remove(index);
                return;
            }
            cast.fightAt = Time.time;
            cast.startGap = Mathf.Max(FishFight.landGap + 1f, Planar(player.transform.position, state.spot));
            state.phase = FishPhase.Fight;
            state.gap = cast.startGap;
            state.since = clock;
            lines[index] = state;
        }

        [Rpc(SendTo.Server)]
        public void PullRpc(float gap, byte strain, RpcParams rpcParams = default)
        {
            int index = IndexOf(rpcParams.Receive.SenderClientId);
            if (index < 0 || !float.IsFinite(gap)) return;
            FishingLineState state = lines[index];
            if (state.phase != FishPhase.Fight) return;
            state.gap = Mathf.Clamp(gap, 1f, FishFight.mostGap);
            state.strain = strain;
            lines[index] = state;
        }

        [Rpc(SendTo.Server)]
        public void LoseRpc(bool snapped, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            int index = IndexOf(sender);
            if (index < 0 || lines[index].phase != FishPhase.Fight) return;
            PlayerAgent player = Game.FindPlayer(sender);
            if (player != null && player.inventory != null) player.inventory.ServerNotify(snapped ? "A linha arrebentou! Solte quando ele correr." : "Linha frouxa demais: o peixe se soltou.", true);
            Remove(index);
        }

        [Rpc(SendTo.Server)]
        public void LandRpc(RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            int index = IndexOf(sender);
            PlayerAgent player = Game.FindPlayer(sender);
            if (index < 0 || !Fishes(player) || !casts.TryGetValue(sender, out Cast cast)) return;
            FishingLineState state = lines[index];
            float least = (cast.startGap - FishFight.landGap) / FishFight.fastestReel * 0.8f - 0.3f;
            if (state.phase != FishPhase.Fight || Time.time - cast.fightAt < least) return;
            FishKind kind = FishBook.all[cast.kind];
            Vector3 from = Surface(player.transform.position, state.spot, FishFight.landGap);
            Remove(index);
            ServerReward(player, kind, from);
        }

        void ServerReward(PlayerAgent player, FishKind kind, Vector3 from)
        {
            string id = kind.id;
            ushort data = 0;
            if (id == TreasureSystem.itemId)
            {
                data = TreasureSystem.instance != null ? TreasureSystem.instance.ServerBury(player.transform.position) : (ushort)0;
                if (data == 0) id = FishBook.bootId;
            }
            ushort item = Game.items.IndexOf(id);
            if (item == 0) return;
            int amount = kind.most > 1 && data == 0 ? Random.Range(1, kind.most + 1) : 1;
            var catchStack = new ItemStack(item, (ushort)amount, data);
            player.inventory.ServerAddOrDrop(catchStack);
            player.inventory.ServerPickupFeedback(catchStack);
            LandedRpc(player.OwnerClientId, from, item, (byte)amount);
            ItemDefinition definition = Game.items.Get(item);
            if (definition.category == ItemCategory.Food && definition.rarity >= Rarity.Epic && Game.chat != null) Game.chat.ServerAnnounce(player.displayName + " pescou: " + definition.displayName + "!");
        }

        [Rpc(SendTo.ClientsAndHost)]
        void LandedRpc(ulong owner, Vector3 from, ushort item, byte amount)
        {
            PlayerAgent player = Game.FindPlayer(owner);
            ItemDefinition definition = Game.items != null ? Game.items.Get(item) : null;
            if (player == null || definition == null) return;
            landed?.Invoke(player, definition, amount);
            WaterFx.SplashAt(from, 0.8f);
            Sfx.PlayAt(SfxId.SplashBig, from, 0.55f, Random.Range(1.15f, 1.3f), 35f);
            if (CombatLibrary.canRender) FishLeap.Show(player, definition, from);
        }

        public static Vector3 Surface(Vector3 player, Vector3 spot, float gap)
        {
            Vector3 way = spot - player;
            way.y = 0f;
            float length = way.magnitude;
            Vector3 point = length > 0.05f ? player + way * (gap / length) : spot;
            return OnWater(point);
        }

        public static Vector3 OnWater(Vector3 point)
        {
            point.y = WaterSurface.isReady ? WaterSurface.HeightAt(point.x, point.z) : point.y;
            if (Game.terrain != null && Game.terrain.isGenerated) point.y = Mathf.Max(point.y, Game.terrain.GetHeight(point.x, point.z) + 0.06f);
            return point;
        }
    }
}
