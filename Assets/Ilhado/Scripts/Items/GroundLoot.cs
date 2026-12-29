using System;
using System.Collections.Generic;
using System.IO;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public struct GroundLootEntry : INetworkSerializeByMemcpy, IEquatable<GroundLootEntry>
    {
        const float flatStep = 0.025f;
        const float heightStep = 0.01f;

        public short x;
        public short y;
        public short z;
        public ushort item;
        public ushort amount;
        public ushort data;
        public ushort turn;

        public bool isEmpty => item == 0 || amount == 0;
        public ItemStack stack => new ItemStack(item, amount, data);
        public Vector3 position => new Vector3(x * flatStep, y * heightStep, z * flatStep);
        public float yaw => turn * 0.1f;

        public static GroundLootEntry At(Vector3 position, float yaw)
        {
            var entry = new GroundLootEntry { turn = (ushort)Mathf.RoundToInt(Mathf.Repeat(yaw, 360f) * 10f) };
            entry.x = Pack(position.x / flatStep);
            entry.y = Pack(position.y / heightStep);
            entry.z = Pack(position.z / flatStep);
            return entry;
        }

        public GroundLootEntry With(ItemStack value)
        {
            GroundLootEntry copy = this;
            copy.item = value.isEmpty ? (ushort)0 : value.item;
            copy.amount = value.isEmpty ? (ushort)0 : value.amount;
            copy.data = value.isEmpty ? (ushort)0 : value.data;
            return copy;
        }

        static short Pack(float value) => (short)Mathf.Clamp(Mathf.RoundToInt(value), short.MinValue, short.MaxValue);

        public bool Equals(GroundLootEntry other) => x == other.x && y == other.y && z == other.z && item == other.item && amount == other.amount && data == other.data && turn == other.turn;

        public override bool Equals(object obj) => obj is GroundLootEntry other && Equals(other);

        public override int GetHashCode() => x ^ z << 8 ^ y << 16 ^ item;
    }

    [NoAutoStaticsCleanup]
    public partial class GroundLoot : NetworkBehaviour
    {
        const byte saveVersion = 1;
        const int plantedParent = -3;
        const double renewBudgetSeconds = 0.001;
        const double viewBudgetSeconds = 0.0015;

        public GameObject viewPrefab;
        public int extraSlots = 220;
        public float fillChance = 0.72f;
        public float respawnMinMinutes = 8f;
        public float respawnMaxMinutes = 15f;
        public float staleMinMinutes = 25f;
        public float staleMaxMinutes = 40f;
        public float quietRadius = 45f;
        public float pickupRange = 4f;
        public float smallViewDistance = 38f;
        public float largeViewDistance = 70f;
        public int viewsPerScan = 8;

        public NetworkList<GroundLootEntry> entries = new NetworkList<GroundLootEntry>();

        static readonly RaycastHit[] sightHits = new RaycastHit[12];

        readonly List<LootSpot> spots = new List<LootSpot>();
        readonly List<ItemStack> rolled = new List<ItemStack>();
        readonly Dictionary<int, GroundLootView> views = new Dictionary<int, GroundLootView>();
        readonly Stack<GroundLootView> pool = new Stack<GroundLootView>();
        readonly List<int> discarded = new List<int>();
        readonly LootTable[] tables = new LootTable[Enum.GetValues(typeof(LootTag)).Length];
        double[] dueTimes = new double[0];
        int[] parents = new int[0];
        float[] viewDistances = new float[0];
        Transform viewRoot;
        bool populated;
        readonly HashSet<int> kept = new HashSet<int>();
        bool subscribedSave;
        float tickTimer;
        int sweepIndex = -1;
        float scanTimer;

        public static GroundLoot instance { get; private set; }

        public IReadOnlyList<LootSpot> serverSpots => spots;
        public bool isPopulated => populated;
        public bool wasRestored { get; private set; }
        public int viewCount => views.Count;
        public float lastCollectMilliseconds { get; private set; }
        public float scanMilliseconds { get; private set; }
        public float worstScanMilliseconds { get; private set; }

        public override void OnNetworkSpawn()
        {
            instance = this;
            entries.OnListChanged += OnEntriesChanged;
            scanTimer = 0f;
            if (!IsServer || Game.save == null) return;
            Game.save.capturing += OnCapturing;
            subscribedSave = true;
        }

        public override void OnNetworkDespawn()
        {
            if (instance == this) instance = null;
            entries.OnListChanged -= OnEntriesChanged;
            if (subscribedSave && Game.save != null) Game.save.capturing -= OnCapturing;
            subscribedSave = false;
            populated = false;
            sweepIndex = -1;
            ClearViews();
            if (viewRoot != null) Destroy(viewRoot.gameObject);
            viewRoot = null;
            pool.Clear();
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (IsServer) ServerTick();
            scanTimer -= Time.deltaTime;
            if (scanTimer > 0f) return;
            scanTimer = 0.2f;
            float started = Time.realtimeSinceStartup;
            ScanViews();
            scanMilliseconds = (Time.realtimeSinceStartup - started) * 1000f;
            worstScanMilliseconds = Mathf.Max(worstScanMilliseconds, scanMilliseconds);
        }

        public LootTable TableFor(LootTag tag)
        {
            int index = (int)tag;
            if (tables[index] != null) return tables[index];
            MapDefinition map = Game.world != null ? Game.world.map : null;
            if (map == null || Game.data == null) return null;
            LootTable table = Game.data.FindLoot(TableId(map.id, tag));
            if (table == null) table = Game.data.FindLoot(TableId(map.id, LootTag.General));
            return tables[index] = table;
        }

        public static string TableId(string mapId, LootTag tag) => mapId + "_tag_" + tag.ToString().ToLowerInvariant();

        void ServerTick()
        {
            WorldState world = Game.world;
            if (world == null || !world.contentReady || !Game.worldReady) return;
            if (!populated)
            {
                Populate();
                return;
            }
            tickTimer -= Time.deltaTime;
            double now = Time.timeAsDouble;
            if (sweepIndex < 0)
            {
                if (tickTimer > 0f) return;
                tickTimer = 1f;
                TickMasks(now);
                sweepIndex = 0;
            }
            double deadline = Time.realtimeSinceStartupAsDouble + renewBudgetSeconds;
            bool spent = false;
            for (; sweepIndex < spots.Count; sweepIndex++)
            {
                if (dueTimes[sweepIndex] > now) continue;
                if (spent) return;
                if (Renew(sweepIndex, now)) spent = Time.realtimeSinceStartupAsDouble >= deadline;
            }
            sweepIndex = -1;
        }

        bool Renew(int index, double now)
        {
            if (kept.Contains(index))
            {
                dueTimes[index] = now + 600.0;
                return false;
            }
            Vector3 position = entries[index].position;
            if (PlayerNear(position, quietRadius))
            {
                dueTimes[index] = now + 20.0;
                return false;
            }
            if (Physics.CheckSphere(position + Vector3.up * 0.3f, 0.5f, Layers.structureMask, QueryTriggerInteraction.Ignore))
            {
                SetStack(index, ItemStack.empty);
                dueTimes[index] = now + 120.0;
                return true;
            }
            if (KeepsMask(index))
            {
                dueTimes[index] = now + 60.0;
                return true;
            }
            ServerRoll(index, fillChance);
            return true;
        }

        void Populate()
        {
            populated = true;
            kept.Clear();
            float started = Time.realtimeSinceStartup;
            Array.Clear(tables, 0, tables.Length);
            WorldSave saved = Game.save != null ? Game.save.current : null;
            strays.Clear();
            bool restored = saved != null && TryRestore(saved.groundLoot, saved.refitted);
            wasRestored = restored;
            if (!restored)
            {
                PoiLootSpots.Collect(Game.pois, Game.terrain, Game.world.seed.Value, spots);
                PrepareEntries();
            }
            lastCollectMilliseconds = (Time.realtimeSinceStartup - started) * 1000f;
            if (!restored)
            {
                for (int i = 0; i < spots.Count; i++) ServerRoll(i, fillChance);
            }
            for (int i = 0; i < strays.Count; i++)
            {
                Vector3 place = strays[i].Key.position;
                MapRevision.Settle(ref place, 0.25f, 0.6f, 0.6f);
                ServerPlant(place, strays[i].Key.yaw, strays[i].Value);
            }
            if (strays.Count > 0) Debug.Log("[Saque] " + strays.Count + " itens largados por jogadores mudaram para o mapa refeito.");
            PlanMasks(restored);
            Debug.Log("[Saque] " + spots.Count + " pontos no chão em " + Mathf.RoundToInt(lastCollectMilliseconds) + " ms" + (restored ? " (estado restaurado)." : "."));
        }

        void PrepareEntries()
        {
            int total = spots.Count + Mathf.Max(0, extraSlots);
            dueTimes = new double[total];
            parents = new int[total];
            entries.Clear();
            for (int i = 0; i < total; i++)
            {
                parents[i] = -1;
                entries.Add(i < spots.Count ? GroundLootEntry.At(spots[i].position, spots[i].yaw) : default);
            }
        }

        public void ServerRoll(int index, float chance)
        {
            if (!IsServer || index < 0 || index >= spots.Count || kept.Contains(index)) return;
            ClearChildren(index);
            LootSpot spot = spots[index];
            LootTable table = TableFor(spot.tag);
            ItemStack main = ItemStack.empty;
            if (table != null && (spot.tag == LootTag.Gold || Random.value < chance))
            {
                for (int attempt = 0; attempt < 6; attempt++)
                {
                    rolled.Clear();
                    table.Roll(rolled, 0f);
                    if (rolled.Count == 0 || !Fits(rolled[0], spot) || PieceLocals.Barred(spot, rolled)) continue;
                    main = rolled[0];
                    break;
                }
            }
            SetStack(index, main);
            double now = Time.timeAsDouble;
            dueTimes[index] = now + (main.isEmpty ? Random.Range(respawnMinMinutes, respawnMaxMinutes) : Random.Range(staleMinMinutes, staleMaxMinutes)) * 60f;
            if (main.isEmpty) return;
            for (int i = 1; i < rolled.Count; i++) SpawnBeside(index, spot, rolled[i], i);
        }

        void SpawnBeside(int parent, LootSpot spot, ItemStack stack, int order)
        {
            int slot = -1;
            for (int i = spots.Count; i < entries.Count && slot < 0; i++)
            {
                if (entries[i].isEmpty) slot = i;
            }
            if (slot < 0) return;
            Vector3 best = spot.position + Vector3.up * 0.01f;
            float start = spot.yaw + 90f + order * 180f;
            for (int k = 0; k < 24; k++)
            {
                bool below = spot.raised && k >= 8;
                float reach = below ? 0.55f + k / 8 * 0.1f : spot.raised ? 0.3f : 0.5f - k / 8 * 0.08f;
                float angle = (start + (k % 2 == 0 ? k : -k) * 24f) * Mathf.Deg2Rad;
                Vector3 point = spot.position + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * reach;
                if (!Physics.Raycast(point + Vector3.up * 0.4f, Vector3.down, out RaycastHit hit, below ? 2.2f : 0.7f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                if (!below && Mathf.Abs(hit.point.y - spot.position.y) > 0.16f || below && Blocked(hit.point + Vector3.up * 1.2f, spot.position)) continue;
                if (Physics.CheckSphere(hit.point + Vector3.up * 0.14f, 0.09f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                if (Crowded(parent, hit.point)) continue;
                best = hit.point;
                break;
            }
            parents[slot] = parent;
            entries[slot] = GroundLootEntry.At(best, Random.Range(0f, 360f)).With(stack);
        }

        bool Crowded(int parent, Vector3 point)
        {
            for (int i = spots.Count; i < parents.Length; i++)
            {
                if (parents[i] == parent && !entries[i].isEmpty && (entries[i].position - point).sqrMagnitude < 0.04f) return true;
            }
            return false;
        }

        void ClearChildren(int parent)
        {
            for (int i = spots.Count; i < parents.Length; i++)
            {
                if (parents[i] != parent) continue;
                parents[i] = -1;
                if (!entries[i].isEmpty) SetStack(i, ItemStack.empty);
            }
        }

        static bool Fits(ItemStack stack, LootSpot spot)
        {
            ItemDefinition item = stack.definition;
            if (item == null || item.mesh == null) return item != null;
            Bounds bounds = ItemPose.Rest(item, item.mesh, out _);
            return bounds.size.z <= spot.space + 0.12f && (!spot.raised || bounds.size.y < 0.5f);
        }

        void SetStack(int index, ItemStack stack)
        {
            GroundLootEntry current = entries[index];
            GroundLootEntry next = current.With(stack);
            if (!next.Equals(current)) entries[index] = next;
        }

        public void RequestPickup(int index, ItemStack expected)
        {
            if (IsSpawned) RequestPickupRpc((ushort)index, expected.item);
        }

        [Rpc(SendTo.Server)]
        void RequestPickupRpc(ushort index, ushort item, RpcParams rpcParams = default)
        {
            ServerPickup(Game.FindPlayer(rpcParams.Receive.SenderClientId), index, item);
        }

        public bool ServerPickup(PlayerAgent player, int index, ushort item)
        {
            if (!ServerReach(player, index, item, out GroundLootEntry entry)) return false;
            ItemStack stack = Lucky(player, entry.stack);
            int leftover = player.inventory.ServerAdd(stack);
            int picked = stack.amount - leftover;
            if (picked <= 0)
            {
                player.inventory.ServerNotify("Sem espaço no inventário.", true);
                return false;
            }
            player.inventory.ServerPickupFeedback(stack.WithAmount(picked));
            PoliceWatch.ReportTheft(player, entry.position);
            ServerLeave(index, leftover <= 0 ? 0 : Mathf.Max(0, entry.amount - picked));
            return true;
        }

        public bool ServerReach(PlayerAgent player, int index, ushort item, out GroundLootEntry entry)
        {
            entry = default;
            if (!IsServer || !populated || index < 0 || index >= entries.Count) return false;
            if (player == null || !player.isAlive || player.inventory == null) return false;
            entry = entries[index];
            if (entry.isEmpty || entry.item != item) return false;
            float range = pickupRange + 1f;
            return (player.transform.position - entry.position).sqrMagnitude <= range * range && !Blocked(player, entry.position);
        }

        public void ServerLeave(int index, int amount)
        {
            SetStack(index, amount > 0 ? entries[index].stack.WithAmount(amount) : ItemStack.empty);
            if (amount > 0) return;
            TouchMasks(index);
            if (index < spots.Count) dueTimes[index] = Time.timeAsDouble + Random.Range(respawnMinMinutes, respawnMaxMinutes) * 60f;
            else parents[index] = -1;
        }

        public static ItemStack Lucky(PlayerAgent player, ItemStack stack)
        {
            ItemDefinition item = stack.definition;
            if (item == null || item.maxStack <= 1 || player.stats == null) return stack;
            float bonus = stack.amount * Mathf.Max(0f, player.stats.Get(StatId.LootLuckPercent)) / 100f;
            if (bonus <= 0f) return stack;
            int extra = Mathf.FloorToInt(bonus);
            if (Random.value < bonus - extra) extra++;
            return stack.WithAmount(Mathf.Min(item.maxStack, stack.amount + extra));
        }

        public static bool GlassBetween(Vector3 from, Vector3 to) => Physics.Linecast(from, to, 1 << Layers.pane, QueryTriggerInteraction.Ignore);

        public static bool BehindGlass(Vector3 eye, Vector3 item) => GlassBetween(eye, item + Vector3.up * 0.1f) || GlassBetween(eye, item + Vector3.up * 0.45f);

        public static bool Blocked(PlayerAgent viewer, Vector3 item) => viewer == null || Hidden(viewer.eyePosition, item);

        public static bool Hidden(Vector3 eye, Vector3 item) => Blocked(eye, item) || Overhead(eye, item);

        public static bool Blocked(Vector3 eye, Vector3 item)
        {
            Vector3 point = item + Vector3.up * 0.1f;
            Vector3 delta = point - eye;
            float length = delta.magnitude;
            if (length < 0.3f) return false;
            if (GlassBetween(eye, point)) return true;
            int count = Physics.RaycastNonAlloc(eye, delta / length, sightHits, length, Layers.worldMask | Layers.defaultMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = sightHits[i].collider;
                if (hit.gameObject.layer == Layers.structure && Between(hit, sightHits[i].normal, eye, point)) return true;
                if (sightHits[i].distance > length - 0.3f) continue;
                if (hit is BoxCollider && (hit.ClosestPoint(point) - point).sqrMagnitude < 0.0144f) continue;
                return true;
            }
            return false;
        }

        public static bool Overhead(Vector3 eye, Vector3 item)
        {
            Vector3 delta = item + Vector3.up * 0.1f - eye;
            if (delta.y < 0.1f) return false;
            float length = delta.magnitude;
            int count = Physics.RaycastNonAlloc(eye, delta / length, sightHits, length, Layers.worldMask | Layers.defaultMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (sightHits[i].normal.y > -0.5f) continue;
                StructurePiece piece = sightHits[i].collider.GetComponentInParent<StructurePiece>();
                if (piece != null ? piece.isAlive && piece.kind != PieceKind.Placeable : delta.y > 1f) return true;
            }
            return false;
        }

        static bool Between(Collider hit, Vector3 normal, Vector3 eye, Vector3 point)
        {
            if (Mathf.Abs(normal.y) > 0.5f) return false;
            Vector3 back = eye - point;
            if (!hit.Raycast(new Ray(point, back), out _, back.magnitude)) return false;
            StructurePiece piece = hit.GetComponentInParent<StructurePiece>();
            return piece != null && piece.isAlive && piece.kind != PieceKind.Placeable;
        }

        static bool PlayerNear(Vector3 position, float radius)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && (player.transform.position - position).sqrMagnitude < radius * radius) return true;
            }
            return false;
        }

        void OnEntriesChanged(NetworkListEvent<GroundLootEntry> change)
        {
            if (change.Type != NetworkListEvent<GroundLootEntry>.EventType.Value)
            {
                if (change.Type != NetworkListEvent<GroundLootEntry>.EventType.Add) ClearViews();
                scanTimer = 0f;
                return;
            }
            if (!views.TryGetValue(change.Index, out GroundLootView view))
            {
                scanTimer = 0f;
                return;
            }
            GroundLootEntry entry = change.Value;
            if (entry.isEmpty) Release(change.Index);
            else view.Show(this, change.Index, entry.stack, entry.position, entry.yaw);
        }

        void ScanViews()
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || viewPrefab == null || !Game.worldReady) return;
            Vector3 origin = local.cameraRig != null && local.cameraRig.worldCamera != null ? local.cameraRig.worldCamera.transform.position : local.transform.position;
            discarded.Clear();
            foreach (KeyValuePair<int, GroundLootView> pair in views)
            {
                GroundLootEntry entry = pair.Key < entries.Count ? entries[pair.Key] : default;
                float range = entry.isEmpty ? 0f : ViewDistance(entry.item) + 6f;
                if ((entry.position - origin).sqrMagnitude > range * range) discarded.Add(pair.Key);
            }
            for (int i = 0; i < discarded.Count; i++) Release(discarded[i]);
            int budget = Mathf.Max(1, viewsPerScan);
            double deadline = Time.realtimeSinceStartupAsDouble + viewBudgetSeconds;
            int total = entries.Count;
            for (int i = 0; i < total && budget > 0; i++)
            {
                GroundLootEntry entry = entries[i];
                if (entry.isEmpty) continue;
                float range = ViewDistance(entry.item);
                if ((entry.position - origin).sqrMagnitude > range * range || views.ContainsKey(i)) continue;
                GroundLootView view = Acquire();
                views.Add(i, view);
                view.Show(this, i, entry.stack, entry.position, entry.yaw);
                budget = Time.realtimeSinceStartupAsDouble < deadline ? budget - 1 : 0;
            }
            if (budget == 0) scanTimer = 0f;
        }

        float ViewDistance(ushort item)
        {
            if (viewDistances.Length == 0 && Game.items != null)
            {
                viewDistances = new float[Game.items.count];
                for (int i = 0; i < viewDistances.Length; i++)
                {
                    ItemDefinition definition = Game.items.Get(i);
                    float size = definition != null && definition.mesh != null ? definition.mesh.bounds.size.magnitude : 0.3f;
                    viewDistances[i] = Mathf.Lerp(smallViewDistance, largeViewDistance, Mathf.InverseLerp(0.2f, 1f, size));
                }
            }
            return item < viewDistances.Length ? viewDistances[item] : smallViewDistance;
        }

        GroundLootView Acquire()
        {
            if (viewRoot == null) viewRoot = new GameObject("Itens no chao").transform;
            while (pool.Count > 0)
            {
                GroundLootView reused = pool.Pop();
                if (reused == null) continue;
                reused.gameObject.SetActive(true);
                return reused;
            }
            GroundLootView fresh = Instantiate(viewPrefab, viewRoot).GetComponent<GroundLootView>();
            ShadeReach.Add(fresh.meshRenderer, true);
            return fresh;
        }

        void Release(int index)
        {
            if (!views.TryGetValue(index, out GroundLootView view)) return;
            views.Remove(index);
            if (view == null) return;
            view.gameObject.SetActive(false);
            pool.Push(view);
        }

        void ClearViews()
        {
            discarded.Clear();
            foreach (KeyValuePair<int, GroundLootView> pair in views) discarded.Add(pair.Key);
            for (int i = 0; i < discarded.Count; i++) Release(discarded[i]);
        }

        void OnCapturing(WorldSave save)
        {
            if (populated) save.groundLoot = CaptureState();
            else if (Game.save != null && Game.save.current != null) save.groundLoot = Game.save.current.groundLoot;
        }

        int LayoutHash()
        {
            PoiGenerator pois = Game.pois;
            int hash = WorldNoise.Combine(pois.lootRooms.Count, pois.lootTops.Count);
            for (int i = 0; i < pois.lootRooms.Count; i++) hash = WorldNoise.Combine(hash, PoiLoot.Hash(pois.lootRooms[i].center) ^ (int)pois.lootRooms[i].tag);
            for (int i = 0; i < pois.lootTops.Count; i++) hash = WorldNoise.Combine(hash, PoiLoot.Hash(pois.lootTops[i].center));
            return hash;
        }

        public string CaptureState()
        {
            var names = new List<string>();
            var lookup = new Dictionary<ushort, int>();
            for (int i = 0; i < entries.Count; i++)
            {
                GroundLootEntry entry = entries[i];
                if (entry.isEmpty || lookup.ContainsKey(entry.item)) continue;
                ItemDefinition definition = Game.items.Get(entry.item);
                lookup.Add(entry.item, names.Count + 1);
                names.Add(definition != null ? definition.id : string.Empty);
            }
            double now = Time.timeAsDouble;
            using (var stream = new MemoryStream(entries.Count * 24 + 1024))
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(saveVersion);
                writer.Write(LayoutHash());
                writer.Write((ushort)names.Count);
                for (int i = 0; i < names.Count; i++) writer.Write(names[i]);
                writer.Write((ushort)spots.Count);
                for (int i = 0; i < spots.Count; i++)
                {
                    WriteSpot(writer, entries[i], spots[i]);
                    WriteStack(writer, entries[i], lookup);
                    writer.Write((ushort)Mathf.Clamp((float)(dueTimes[i] - now), 0f, 60000f));
                }
                int extras = 0;
                for (int i = spots.Count; i < entries.Count; i++)
                {
                    if (!entries[i].isEmpty) extras++;
                }
                writer.Write((ushort)extras);
                for (int i = spots.Count; i < entries.Count; i++)
                {
                    GroundLootEntry entry = entries[i];
                    if (entry.isEmpty) continue;
                    WriteStack(writer, entry, lookup);
                    writer.Write(entry.x);
                    writer.Write(entry.y);
                    writer.Write(entry.z);
                    writer.Write(entry.turn);
                    writer.Write((short)parents[i]);
                }
                writer.Flush();
                return Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length);
            }
        }

        static void WriteSpot(BinaryWriter writer, GroundLootEntry entry, LootSpot spot)
        {
            writer.Write(entry.x);
            writer.Write(entry.y);
            writer.Write(entry.z);
            writer.Write(entry.turn);
            writer.Write((byte)Mathf.Clamp(Mathf.RoundToInt(spot.space * 50f), 0, 255));
            writer.Write((byte)spot.tag);
            writer.Write((short)spot.poiIndex);
            writer.Write((byte)((spot.raised ? 1 : 0) | (spot.outdoor ? 2 : 0)));
        }

        static LootSpot ReadSpot(BinaryReader reader)
        {
            var entry = new GroundLootEntry { x = reader.ReadInt16(), y = reader.ReadInt16(), z = reader.ReadInt16(), turn = reader.ReadUInt16() };
            var spot = new LootSpot { position = entry.position, yaw = entry.yaw, space = reader.ReadByte() / 50f, tag = (LootTag)reader.ReadByte(), poiIndex = reader.ReadInt16() };
            int flags = reader.ReadByte();
            spot.raised = (flags & 1) != 0;
            spot.outdoor = (flags & 2) != 0;
            return spot;
        }

        static void WriteStack(BinaryWriter writer, GroundLootEntry entry, Dictionary<ushort, int> lookup)
        {
            if (entry.isEmpty)
            {
                writer.Write((ushort)0);
                return;
            }
            writer.Write((ushort)lookup[entry.item]);
            writer.Write(entry.amount);
            writer.Write(entry.data);
        }

        static ItemStack ReadStack(BinaryReader reader, List<ushort> items)
        {
            int slot = reader.ReadUInt16();
            if (slot == 0) return ItemStack.empty;
            ushort amount = reader.ReadUInt16();
            ushort data = reader.ReadUInt16();
            ushort item = slot <= items.Count ? items[slot - 1] : (ushort)0;
            return item == 0 ? ItemStack.empty : new ItemStack(item, amount, data);
        }

        readonly List<KeyValuePair<GroundLootEntry, ItemStack>> strays = new List<KeyValuePair<GroundLootEntry, ItemStack>>();

        bool TryRestore(string encoded, bool refitted)
        {
            if (string.IsNullOrEmpty(encoded)) return false;
            try
            {
                using (var reader = new BinaryReader(new MemoryStream(Convert.FromBase64String(encoded))))
                {
                    if (reader.ReadByte() != saveVersion) return false;
                    bool foreign = reader.ReadInt32() != LayoutHash();
                    if (foreign && !refitted) return false;
                    var items = new List<ushort>();
                    int names = reader.ReadUInt16();
                    for (int i = 0; i < names; i++) items.Add(Game.items.IndexOf(reader.ReadString()));
                    double now = Time.timeAsDouble;
                    int count = reader.ReadUInt16();
                    var stacks = new ItemStack[count];
                    var waits = new ushort[count];
                    spots.Clear();
                    for (int i = 0; i < count; i++)
                    {
                        spots.Add(ReadSpot(reader));
                        stacks[i] = ReadStack(reader, items);
                        waits[i] = reader.ReadUInt16();
                    }
                    PrepareEntries();
                    for (int i = 0; i < count; i++)
                    {
                        SetStack(i, stacks[i]);
                        dueTimes[i] = now + waits[i];
                    }
                    int extras = reader.ReadUInt16();
                    for (int k = 0; k < extras; k++)
                    {
                        ItemStack stack = ReadStack(reader, items);
                        var entry = new GroundLootEntry { x = reader.ReadInt16(), y = reader.ReadInt16(), z = reader.ReadInt16(), turn = reader.ReadUInt16() };
                        int parent = reader.ReadInt16();
                        int slot = spots.Count + k;
                        if (foreign && !stack.isEmpty && parent < 0) strays.Add(new KeyValuePair<GroundLootEntry, ItemStack>(entry, stack));
                        if (foreign || stack.isEmpty || slot >= entries.Count) continue;
                        entries[slot] = entry.With(stack);
                        parents[slot] = parent;
                    }
                    if (foreign)
                    {
                        spots.Clear();
                        return false;
                    }
                }
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Saque] Estado salvo dos itens no chão inválido: " + exception.Message);
                return false;
            }
        }

        public bool ServerPlant(Vector3 position, float yaw, ItemStack stack)
        {
            if (!IsServer || !populated || stack.isEmpty) return false;
            int slot = -1;
            for (int i = spots.Count; i < entries.Count; i++)
            {
                if (entries[i].isEmpty)
                {
                    slot = i;
                    break;
                }
                if (parents[i] >= 0) slot = i;
            }
            if (slot < 0) return false;
            parents[slot] = plantedParent;
            entries[slot] = GroundLootEntry.At(position, yaw).With(stack);
            return true;
        }

        public bool IsBuiltOver(int index) => Occupied(entries[index].position);

        public void ServerPin(int index, ItemStack stack, float seconds)
        {
            if (!IsServer || index < 0 || index >= spots.Count) return;
            ClearChildren(index);
            SetStack(index, stack);
            dueTimes[index] = Time.timeAsDouble + seconds;
        }

        public bool IsKept(int index) => kept.Contains(index);

        public void ServerKeep(int index)
        {
            if (!IsServer || index < 0 || index >= spots.Count) return;
            ClearChildren(index);
            SetStack(index, ItemStack.empty);
            kept.Add(index);
        }

        public void ServerRelease(int index)
        {
            if (IsServer && kept.Remove(index)) dueTimes[index] = Time.timeAsDouble + Random.Range(respawnMinMinutes, respawnMaxMinutes) * 60f;
        }

        public void ServerUproot(ushort item, float quiet)
        {
            if (!IsServer || !populated || item == 0) return;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].item != item || PlayerNear(entries[i].position, quiet)) continue;
                ServerLeave(i, 0);
            }
        }

        public void ServerExpire(int index)
        {
            if (IsServer && index >= 0 && index < dueTimes.Length) dueTimes[index] = 0.0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;
    }
}
