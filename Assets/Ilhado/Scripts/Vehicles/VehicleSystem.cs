using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class VehicleSystem : NetworkBehaviour
    {
        public const float respawnRange = 60f;
        public const int respawnDays = 2;
        const string adminKey = "admin-";

        public Vehicle[] prefabs = new Vehicle[0];

        sealed class Entry
        {
            public VehicleSpot spot;
            public string kind;
            public Vehicle live;
            public bool destroyed;
            public double returnsAt;
        }

        readonly List<Entry> entries = new List<Entry>();
        readonly List<VehicleSave> strangers = new List<VehicleSave>();
        static readonly Collider[] overlaps = new Collider[16];
        bool subscribedSave;
        bool populated;
        float respawnTimer;

        public static VehicleSystem instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            SpawnSmashed();
            if (!IsServer || Game.save == null) return;
            Game.save.capturing += Capture;
            subscribedSave = true;
        }

        public override void OnNetworkDespawn()
        {
            if (subscribedSave && Game.save != null) Game.save.capturing -= Capture;
            subscribedSave = false;
            DespawnSmashed();
            if (IsServer) Clear();
            if (instance == this) instance = null;
        }

        void Clear()
        {
            for (int i = 0; i < entries.Count; i++)
            {
                Vehicle live = entries[i].live;
                if (live != null && live.IsSpawned && live.NetworkObject != null) live.NetworkObject.Despawn(true);
            }
            entries.Clear();
            strangers.Clear();
            populated = false;
            ForgetSmashed();
        }

        public Vehicle PrefabOf(string kind)
        {
            for (int i = 0; i < prefabs.Length; i++)
            {
                if (prefabs[i] != null && prefabs[i].kind == kind) return prefabs[i];
            }
            return null;
        }

        public void ServerPopulate(WorldSave save)
        {
            if (!IsServer || Game.pois == null) return;
            Clear();
            Physics.SyncTransforms();
            bool known = save != null && save.vehiclesKnown;
            CollectSpots(known ? save.vehicles : null);
            if (known) Restore(save.vehicles);
            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                if (entry.live != null || entry.destroyed || SpawnFresh(entry)) continue;
                entry.destroyed = true;
                entry.returnsAt = Time.timeAsDouble + 120d;
            }
            populated = true;
            int alive = 0;
            for (int i = 0; i < entries.Count; i++) alive += entries[i].live != null ? 1 : 0;
            Debug.Log("[Veículos] " + alive + " veículos em " + entries.Count + " vagas" + (known ? " (do save)." : "."));
        }

        void CollectSpots(List<VehicleSave> saved)
        {
            IReadOnlyList<VehicleSpot> spots = Game.pois.vehicleSpots;
            int pad = SavedPad(spots, saved);
            if (pad < 0) pad = PickPad(spots);
            for (int i = 0; i < spots.Count; i++)
            {
                VehicleSpot spot = spots[i];
                if (spot.kind == "helicoptero" && i != pad) continue;
                string kind = KindFor(spot);
                if (PrefabOf(kind) == null) kind = PrefabOf(spot.kind) != null ? spot.kind : null;
                if (kind == null) continue;
                entries.Add(new Entry { spot = spot, kind = kind });
            }
            AddAircraft(spots, pad, saved);
        }

        static int SavedPad(IReadOnlyList<VehicleSpot> spots, List<VehicleSave> saved)
        {
            for (int i = 0; saved != null && i < saved.Count; i++)
            {
                if (saved[i].kind != "helicoptero") continue;
                for (int k = 0; k < spots.Count; k++)
                {
                    if (spots[k].kind == "helicoptero" && spots[k].key == saved[i].spot) return k;
                }
            }
            return -1;
        }

        static int PickPad(IReadOnlyList<VehicleSpot> spots)
        {
            int best = -1;
            int first = -1;
            int score = int.MaxValue;
            for (int i = 0; i < spots.Count; i++)
            {
                if (spots[i].kind != "helicoptero") continue;
                if (first < 0) first = i;
                if (!PadClear(spots[i]) || spots[i].seed >= score) continue;
                score = spots[i].seed;
                best = i;
            }
            return best >= 0 ? best : first;
        }

        static bool PadClear(VehicleSpot spot) => Physics.OverlapBoxNonAlloc(spot.position + Vector3.up * 2.2f, new Vector3(3.6f, 1.9f, 4.2f), overlaps, spot.rotation, Layers.structureMask, QueryTriggerInteraction.Ignore) == 0;

        public static float Roll(int seed, int salt) => Mathf.Repeat(Mathf.Abs(Mathf.Sin((seed % 9973) * 12.9898f + salt * 78.233f)) * 43758.547f, 1f);

        static string KindFor(VehicleSpot spot)
        {
            if (spot.kind == PoiVehicles.armorSpot) return PoiVehicles.ArmorFor(spot.seed);
            if (spot.kind != "carro" || spot.paint == Swatch.ClothNavy) return spot.kind;
            Biome biome = Game.terrain != null ? Game.terrain.biome : Biome.Island;
            float roll = Roll(spot.seed, 1);
            float jeep = biome == Biome.Desert ? 0.4f : biome == Biome.Tundra ? 0.25f : 0.14f;
            if (roll < jeep) return "jipe";
            return roll < jeep + 0.3f ? "picape" : "carro";
        }

        bool SpawnFresh(Entry entry)
        {
            Vehicle prefab = PrefabOf(entry.kind);
            if (prefab == null) return false;
            float condition = Mathf.Lerp(prefab.freshHealth.x, prefab.freshHealth.y, Roll(entry.spot.seed, 2));
            float tank = Mathf.Lerp(prefab.freshFuel.x, prefab.freshFuel.y, Roll(entry.spot.seed, 3));
            Vector3 position = entry.spot.position;
            Quaternion rotation = entry.spot.rotation;
            if ((entry.spot.seek || Blocked(entry, position, rotation) || Crowded(entry, position, rotation)) && !FindClear(entry, ref position, ref rotation)) return false;
            entry.live = Spawn(entry.kind, position, rotation, entry.spot.paint);
            if (entry.live == null) return false;
            entry.destroyed = false;
            entry.live.ServerSetup(condition * entry.live.maxHealth, tank * entry.live.tankLiters);
            if (entry.live.armament != null) entry.live.armament.ServerFresh(entry.spot.seed);
            entry.live.spotKey = entry.spot.key;
            return true;
        }

        bool Blocked(Entry entry, Vector3 position, Quaternion rotation)
        {
            Vehicle prefab = PrefabOf(entry.kind);
            if (prefab == null) return true;
            Vector3 middle = position + rotation * (prefab.shape.center + Vector3.up * 0.25f);
            Vector3 half = Vector3.Max(prefab.shape.extents - new Vector3(0.12f, 0.2f, 0.12f), Vector3.one * 0.2f);
            return Physics.OverlapBoxNonAlloc(middle, half, overlaps, rotation, Layers.structureMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore) > 0;
        }

        bool FindClear(Entry entry, ref Vector3 position, ref Quaternion rotation)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null) return false;
            Vehicle prefab = PrefabOf(entry.kind);
            if (prefab == null) return false;
            float size = prefab.roomNeeded + 0.4f;
            for (int i = 0; i < 40; i++)
            {
                float angle = Roll(entry.spot.seed, 20 + i) * Mathf.PI * 2f;
                float distance = 8f + i * 1.1f;
                float x = entry.spot.position.x + Mathf.Cos(angle) * distance;
                float z = entry.spot.position.z + Mathf.Sin(angle) * distance;
                if (!terrain.IsLand(x, z) || terrain.IsCaveFootprint(x, z) || terrain.GetNormal(x, z).y < 0.94f) continue;
                var spot = new Vector3(x, terrain.GetHeight(x, z) + 0.05f, z);
                if (Physics.CheckBox(spot + Vector3.up * (size * 0.5f + 0.7f), new Vector3(size, size * 0.5f, size), rotation, Layers.structureMask | Layers.vehicleMask | Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                position = spot;
                rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(rotation * Vector3.forward, terrain.GetNormal(x, z)), terrain.GetNormal(x, z));
                return true;
            }
            return false;
        }

        public Vehicle ServerSpawnAdmin(string kind, Transform origin)
        {
            Vehicle prefab = PrefabOf(kind);
            TerrainGenerator terrain = Game.terrain;
            if (!IsServer || prefab == null || terrain == null) return null;
            Vector3 extents = prefab.shape.extents;
            float tight = Mathf.Max(extents.x, extents.z) + 0.3f;
            for (int pass = 0; pass < 4; pass++)
            {
                bool roomy = pass % 2 == 0;
                if (roomy && prefab.roomNeeded <= tight) continue;
                float size = roomy ? prefab.roomNeeded + 0.3f : tight;
                Vector3 half = roomy ? new Vector3(size, size * 0.5f, size) : new Vector3(extents.x + 0.3f, extents.y, extents.z + 0.3f);
                int first = pass < 2 ? 0 : 60;
                int last = pass < 2 ? 60 : 200;
                for (int i = first; i < last; i++)
                {
                    Vehicle made = TryAdminSpot(kind, prefab, origin, half, size + 2.5f + i / 20 * 6f, (i % 2 == 0 ? 1f : -1f) * (i / 2 % 10) * 18f);
                    if (made != null) return made;
                }
            }
            return null;
        }

        Vehicle TryAdminSpot(string kind, Vehicle prefab, Transform origin, Vector3 half, float distance, float side)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 way = Quaternion.Euler(0f, origin.eulerAngles.y + side, 0f) * Vector3.forward;
            Vector3 spot = origin.position + way * distance;
            if (!terrain.IsLand(spot.x, spot.z) || terrain.IsCaveFootprint(spot.x, spot.z)) return null;
            Vector3 normal = terrain.GetNormal(spot.x, spot.z);
            if (normal.y < 0.9f) return null;
            spot.y = terrain.GetHeight(spot.x, spot.z) + 0.05f;
            Quaternion turn = Quaternion.LookRotation(Vector3.ProjectOnPlane(Quaternion.Euler(0f, origin.eulerAngles.y + 90f, 0f) * Vector3.forward, normal), normal);
            Vector3 middle = turn * new Vector3(prefab.shape.center.x, 0f, prefab.shape.center.z);
            if (Physics.CheckBox(spot + middle + Vector3.up * (half.y + 0.7f), half, turn, Layers.structureMask | Layers.vehicleMask | Layers.worldMask, QueryTriggerInteraction.Ignore)) return null;
            Vehicle made = Spawn(kind, spot, turn, prefab.paints.Length > 0 ? prefab.paints[Random.Range(0, prefab.paints.Length)] : default);
            if (made == null) return null;
            var entry = new Entry { kind = kind, live = made, spot = new VehicleSpot { kind = kind, key = adminKey + System.Guid.NewGuid().ToString("N").Substring(0, 12), position = spot, rotation = turn, seed = Random.Range(0, int.MaxValue), poi = -1 } };
            entries.Add(entry);
            made.ServerSetup(made.maxHealth, made.tankLiters);
            if (made.armament != null) made.armament.ServerFill();
            made.spotKey = entry.spot.key;
            return made;
        }

        public Vehicle Spawn(string kind, Vector3 position, Quaternion rotation, Swatch paint)
        {
            Vehicle prefab = PrefabOf(kind);
            if (!IsServer || prefab == null) return null;
            Vehicle made = Instantiate(prefab, position + rotation * Vector3.up * 0.04f, rotation);
            made.paint.Value = made.PaintIndex(paint);
            made.NetworkObject.DontDestroyWithOwner = true;
            made.NetworkObject.Spawn(true);
            return made;
        }

        void Restore(List<VehicleSave> saved)
        {
            for (int i = 0; i < saved.Count; i++)
            {
                VehicleSave state = saved[i];
                Entry entry = FindEntry(state.spot);
                if (state.destroyed)
                {
                    if (entry == null) continue;
                    entry.destroyed = true;
                    entry.returnsAt = Time.timeAsDouble + Mathf.Max(0f, state.respawnSeconds);
                    continue;
                }
                string kind = PrefabOf(state.kind) != null ? state.kind : null;
                if (kind == null)
                {
                    strangers.Add(state);
                    if (entry != null) entry.destroyed = true;
                    continue;
                }
                if (entry == null)
                {
                    entry = new Entry { kind = kind, spot = new VehicleSpot { kind = kind, key = state.spot, position = state.position, rotation = state.rotation, seed = state.position.GetHashCode() & 0x7fffffff, poi = -1 } };
                    entries.Add(entry);
                }
                entry.kind = kind;
                entry.live = Spawn(kind, state.position, state.rotation, entry.spot.paint);
                if (entry.live == null) continue;
                entry.live.paint.Value = (byte)Mathf.Clamp(state.paint, 0, 255);
                entry.live.spotKey = state.spot;
                entry.live.ServerSetup(state.health, state.fuel);
                entry.live.ServerRestoreStorage(state.storage);
                entry.live.ServerRestore(state);
                if (entry.live.armament != null) entry.live.armament.ServerRestore(state.rounds);
            }
        }

        Entry FindEntry(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].spot.key == key) return entries[i];
            }
            return null;
        }

        public void ServerRenameOwner(string old, string next)
        {
            if (!IsServer || string.IsNullOrEmpty(old) || string.IsNullOrEmpty(next) || old == next) return;
            for (int i = 0; i < entries.Count; i++)
            {
                Vehicle live = entries[i].live;
                if (live != null && live.IsSpawned && live.locked.Value && BuildingSystem.SameName(live.lockOwner.Value.ToString(), old)) live.lockOwner.Value = BuildingSystem.ToFixed32(next);
            }
            for (int i = 0; i < strangers.Count; i++)
            {
                if (BuildingSystem.SameName(strangers[i].lockOwner, old)) strangers[i].lockOwner = next;
            }
        }

        void Capture(WorldSave save)
        {
            if (!populated) return;
            save.vehiclesKnown = true;
            save.vehicles.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                if (entry.live != null && entry.live.isRunnable)
                {
                    Vehicle live = entry.live;
                    var state = new VehicleSave { kind = entry.kind, spot = entry.spot.key, position = live.SavePosition(), rotation = live.SaveRotation(), health = live.health.Value, fuel = live.fuel.Value, paint = live.paint.Value, storage = live.ServerCaptureStorage() };
                    live.ServerCapture(state);
                    if (live.armament != null) state.rounds = live.armament.ServerCapture();
                    save.vehicles.Add(state);
                    continue;
                }
                save.vehicles.Add(new VehicleSave { kind = entry.kind, spot = entry.spot.key, position = entry.spot.position, rotation = entry.spot.rotation, destroyed = true, respawnSeconds = Mathf.Max(0f, (float)(entry.returnsAt - Time.timeAsDouble)) });
            }
            save.vehicles.AddRange(strangers);
        }

        public void ServerDestroyed(Vehicle vehicle)
        {
            if (!IsServer) return;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].live != vehicle) continue;
                if (entries[i].spot.key != null && entries[i].spot.key.StartsWith(adminKey))
                {
                    entries.RemoveAt(i);
                    return;
                }
                float day = Game.world != null ? Game.world.cycleLength : 1800f;
                entries[i].destroyed = true;
                entries[i].returnsAt = Time.timeAsDouble + day * respawnDays;
                return;
            }
        }

        void Update()
        {
            if (!IsSpawned || !IsServer) return;
            if (pourings.Count > 0) TickPumps(Time.deltaTime);
            if (!populated) return;
            respawnTimer -= Time.deltaTime;
            if (respawnTimer > 0f) return;
            respawnTimer = 5f;
            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                if (!entry.destroyed || entry.live != null || Time.timeAsDouble < entry.returnsAt || PlayerNear(entry.spot.position)) continue;
                if (!SpawnFresh(entry)) entry.returnsAt = Time.timeAsDouble + 120d;
            }
        }

        static bool PlayerNear(Vector3 position)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && (player.transform.position - position).sqrMagnitude < respawnRange * respawnRange) return true;
            }
            return false;
        }
    }
}
