using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class WorldDoors : NetworkBehaviour
    {
        public const byte closed = 0;
        public const byte opened = 1;
        public const byte broken = 2;

        const float resealDelay = 3f;

        public float doorHealth = 60f;
        public float interactRange = 3.5f;
        public float toggleDelay = 0.25f;
        public float enemyOpenDelay = 0.7f;
        public float enemyHitDelay = 1.1f;
        public float restoreDelay = 20f;

        public NetworkList<byte> states = new NetworkList<byte>();

        struct Pressure
        {
            public float since;
            public float last;
            public float nextHit;
        }

        readonly Dictionary<int, float> health = new Dictionary<int, float>();
        readonly Dictionary<int, float> lastHit = new Dictionary<int, float>();
        readonly Dictionary<int, float> nextToggle = new Dictionary<int, float>();
        readonly Dictionary<int, Pressure> pressures = new Dictionary<int, Pressure>();
        bool subscribedSave;

        public static WorldDoors instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => instance = null;

        public override void OnNetworkSpawn()
        {
            instance = this;
            PoiDoorHook.isFree = IsFree;
            states.OnListChanged += OnStateChanged;
            GameEvents.worldReady += OnWorldReady;
            if (IsServer && Game.save != null)
            {
                Game.save.capturing += Capture;
                Game.save.restored += Restore;
                subscribedSave = true;
            }
            if (Game.worldReady) OnWorldReady();
        }

        public override void OnNetworkDespawn()
        {
            states.OnListChanged -= OnStateChanged;
            GameEvents.worldReady -= OnWorldReady;
            if (subscribedSave && Game.save != null)
            {
                Game.save.capturing -= Capture;
                Game.save.restored -= Restore;
            }
            subscribedSave = false;
            if (instance == this) instance = null;
        }

        public static bool IsFree(int doorwayId)
        {
            WorldDoor door = Game.pois != null ? Game.pois.DoorAt(doorwayId) : null;
            return door == null || door.isBroken;
        }

        public bool Has(int doorId) => IsSpawned && doorId >= 0 && doorId < states.Count;

        public byte StateOf(int doorId) => Has(doorId) ? states[doorId] : closed;

        void OnWorldReady()
        {
            if (Game.pois == null) return;
            if (IsServer)
            {
                health.Clear();
                lastHit.Clear();
                nextToggle.Clear();
                pressures.Clear();
                states.Clear();
                int count = Game.pois.doorways.Count;
                for (int i = 0; i < count; i++) states.Add(closed);
            }
            ApplyAll();
        }

        void ApplyAll()
        {
            if (Game.pois == null || !Game.worldReady) return;
            int count = Mathf.Min(states.Count, Game.pois.doorways.Count);
            for (int i = 0; i < count; i++)
            {
                WorldDoor door = Game.pois.DoorAt(i);
                if (door != null && door.state != states[i]) door.SetState(states[i], true);
            }
        }

        void OnStateChanged(NetworkListEvent<byte> change)
        {
            if (change.Type != NetworkListEvent<byte>.EventType.Value)
            {
                if (change.Type == NetworkListEvent<byte>.EventType.Full) ApplyAll();
                return;
            }
            WorldDoor door = Game.pois != null && Game.worldReady ? Game.pois.DoorAt(change.Index) : null;
            if (door != null) door.SetState(change.Value, false);
        }

        [Rpc(SendTo.Server)]
        public void RequestToggleRpc(ushort doorId, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            WorldDoor door = Has(doorId) && Game.pois != null ? Game.pois.DoorAt(doorId) : null;
            if (door != null && InteractSight.ServerReaches(player, door)) ServerToggle(doorId, player);
        }

        public bool ServerToggle(int doorId, PlayerAgent player)
        {
            if (!IsServer || !Has(doorId) || player == null || !player.isAlive || states[doorId] == broken) return false;
            WorldDoor door = Game.pois != null ? Game.pois.DoorAt(doorId) : null;
            if (door == null) return false;
            if (nextToggle.TryGetValue(doorId, out float next) && Time.time < next) return false;
            if (Vector3.Distance(player.eyePosition, door.center) > interactRange + 1.5f) return false;
            if (door.doorway.barred && (states[doorId] == opened || door.doorway.Shuts(player.transform.position))) return false;
            nextToggle[doorId] = Time.time + toggleDelay;
            states[doorId] = states[doorId] == opened ? closed : opened;
            if (door.doorway.airtight && states[doorId] == opened) StartCoroutine(Reseal(door));
            return true;
        }

        IEnumerator Reseal(WorldDoor door)
        {
            var wait = new WaitForSeconds(0.5f);
            float since = Time.time;
            while (door != null && Has(door.id) && states[door.id] == opened)
            {
                if (Crowded(door)) since = Time.time;
                else if (Time.time - since > resealDelay) states[door.id] = closed;
                yield return wait;
            }
        }

        static bool Crowded(WorldDoor door) => Physics.CheckSphere(door.center, door.doorway.width * 0.5f + 0.7f, Layers.playerMask | Layers.enemyMask, QueryTriggerInteraction.Ignore);

        public void ServerDamage(WorldDoor door, DamageInfo info)
        {
            if (!IsServer || door == null || !Has(door.id) || states[door.id] == broken || info.amount <= 0f) return;
            int doorId = door.id;
            if (door.doorway.military || door.doorway.barred)
            {
                HitRpc((ushort)doorId, info.point, 0.4f);
                return;
            }
            float current = Health(doorId) - info.amount;
            lastHit[doorId] = Time.time;
            if (current <= 0.01f)
            {
                health.Remove(doorId);
                states[doorId] = broken;
                return;
            }
            health[doorId] = current;
            HitRpc((ushort)doorId, info.point, Mathf.Clamp(info.amount * 0.12f, 0.8f, 3f));
        }

        public void ServerBlast(Vector3 center, float radius, float damage, DamageInfo template)
        {
            if (!IsServer || damage <= 0f || Game.pois == null) return;
            for (int i = 0; i < states.Count; i++)
            {
                if (states[i] == broken) continue;
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null) continue;
                Vector3 push = door.center - center;
                float distance = Mathf.Max(0f, push.magnitude - door.doorway.width * 0.5f);
                if (distance >= radius) continue;
                DamageInfo info = template;
                info.amount = damage * (1f - distance / radius);
                info.point = door.center;
                info.direction = push.sqrMagnitude > 0.0001f ? push.normalized : Vector3.up;
                if (info.amount >= DamageSystem.leastStructureHit) ServerDamage(door, info);
            }
        }

        public float Health(int doorId)
        {
            if (!health.TryGetValue(doorId, out float current)) return doorHealth;
            if (lastHit.TryGetValue(doorId, out float time) && Time.time - time > restoreDelay) return doorHealth;
            return current;
        }

        public WorldDoor Ahead(Vector3 position, Vector3 direction, float reach)
        {
            if (Game.pois == null) return null;
            WorldDoor found = null;
            float best = reach * reach;
            for (int i = 0; i < Game.pois.doorways.Count; i++)
            {
                Vector3 offset = Game.pois.doorways[i].position - position;
                if (offset.y > 1.2f || offset.y < -1.2f) continue;
                offset.y = 0f;
                float distance = offset.sqrMagnitude;
                if (distance >= best || Vector3.Dot(offset, direction) < 0f) continue;
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null) continue;
                best = distance;
                found = door;
            }
            return found;
        }

        public bool ServerPush(WorldDoor door, Enemy enemy)
        {
            if (!IsServer || door == null || enemy == null || !Has(door.id) || states[door.id] != closed || door.doorway.airtight || door.doorway.barred) return false;
            int doorId = door.id;
            float now = Time.time;
            if (!pressures.TryGetValue(doorId, out Pressure pressure) || now - pressure.last > 1.5f) pressure = new Pressure { since = now, nextHit = now + enemyHitDelay * 0.5f };
            pressure.last = now;
            bool handy = enemy.isRanged || door.doorway.military;
            if (handy)
            {
                if (now - pressure.since >= enemyOpenDelay) states[doorId] = opened;
            }
            else if (now >= pressure.nextHit)
            {
                pressure.nextHit = now + enemyHitDelay;
                Vector3 toward = door.center - enemy.transform.position;
                toward.y = 0f;
                ServerDamage(door, new DamageInfo(Mathf.Max(6f, enemy.damage), door.center, toward.normalized, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, enemy.NetworkObjectId, 0));
            }
            pressures[doorId] = pressure;
            return true;
        }

        [Rpc(SendTo.ClientsAndHost)]
        void HitRpc(ushort doorId, Vector3 point, float strength)
        {
            WorldDoor door = Game.pois != null ? Game.pois.DoorAt(doorId) : null;
            if (door == null) return;
            door.Shake(strength);
            Sfx.PlayAt(door.doorway.military ? SfxId.HammerHit : SfxId.ChopWood, point, 0.8f, door.doorway.military ? 1.25f : 0.85f);
        }

        public static void PlayBreak(WorldDoor door)
        {
            Sfx.PlayAt(SfxId.BuildBreak, door.center, 1f, 1.1f);
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            BuildPiece piece = catalog != null ? catalog.Find("porta_madeira") : null;
            StructurePiece template = piece != null && piece.prefab != null ? piece.prefab.GetComponent<StructurePiece>() : null;
            if (template != null && template.debrisPrefab != null) Vfx.Spawn(template.debrisPrefab, door.doorway.position, door.doorway.rotation);
        }

        void Capture(WorldSave save)
        {
            save.doors.Clear();
            save.doorCount = states.Count;
            for (int i = 0; i < states.Count; i++)
            {
                if (states[i] != closed) save.doors.Add(i * 4 + states[i]);
            }
        }

        void Restore(WorldSave save)
        {
            if (!IsServer || save.doors == null || save.doorCount != states.Count) return;
            for (int i = 0; i < save.doors.Count; i++)
            {
                int doorId = save.doors[i] / 4;
                byte state = (byte)(save.doors[i] % 4);
                if (doorId < 0 || doorId >= states.Count || state > broken || Game.pois.doorways[doorId].airtight) continue;
                states[doorId] = state;
            }
        }
    }
}
