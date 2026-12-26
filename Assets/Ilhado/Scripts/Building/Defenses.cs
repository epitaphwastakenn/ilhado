using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Defenses
    {
        public const string sentryId = "sentinela";
        public const string generatorId = "gerador";
        public const string trapId = "armadilha_escopeta";
        public const string wireId = "arame_farpado";

        public static readonly List<Generator> generators = new List<Generator>();
        public static readonly List<Sentry> sentries = new List<Sentry>();

        static readonly Dictionary<ulong, DefenseDevice> devices = new Dictionary<ulong, DefenseDevice>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            generators.Clear();
            sentries.Clear();
            devices.Clear();
        }

        public static void Add(DefenseDevice device) => devices[device.NetworkObjectId] = device;

        public static void Remove(DefenseDevice device)
        {
            if (devices.TryGetValue(device.NetworkObjectId, out DefenseDevice known) && known == device) devices.Remove(device.NetworkObjectId);
        }

        public static DefenseDevice Find(ulong id) => devices.TryGetValue(id, out DefenseDevice device) && device != null ? device : null;

        public static bool IsDevice(DamageInfo info) => info.attackerKind == AttackerKind.World && info.attackerClientId != DamageInfo.noClient;

        public static DefenseDevice DeviceOf(DamageInfo info) => IsDevice(info) ? Find(info.attackerClientId) : null;

        public static bool Hostile(StructurePiece piece, PlayerAgent victim)
        {
            if (piece == null || victim == null || !victim.isAlive || !DamageSystem.pvpEnabled || BuildingSystem.IsAlly(piece, victim)) return false;
            return Game.pois == null || !Game.pois.IsSafeZone(victim.transform.position);
        }

        public static bool Prey(Enemy enemy) => enemy != null && enemy.IsSpawned && enemy.isAlive && !enemy.isBystander && !enemy.isChampion;

        public static bool Prey(BossBase boss) => boss != null && boss.IsSpawned && boss.isAlive && !boss.invulnerable.Value && boss.introProgress >= 0.7f;

        public static bool Prey(MoleBody drill, StructurePiece piece)
        {
            PlayerAgent caller = Game.FindPlayer(drill.caller);
            return caller == null || caller.displayName != piece.ownerDisplayName && !BuildingSystem.IsAlly(piece, caller);
        }

        public static bool Allows(DamageInfo info, DamageTargetKind kind, PlayerAgent victim, Component target)
        {
            DefenseDevice device = DeviceOf(info);
            if (device == null) return false;
            switch (kind)
            {
                case DamageTargetKind.Player: return Hostile(device.piece, victim);
                case DamageTargetKind.Creature: return Spares(target) == false;
                case DamageTargetKind.Vehicle: return target is MoleBody drill ? Prey(drill, device.piece) : CarriesFoe(device.piece, target);
                default: return false;
            }
        }

        static bool Spares(Component target)
        {
            Enemy enemy = target != null ? target.GetComponentInParent<Enemy>() : null;
            return enemy != null && (enemy.isBystander || enemy.isChampion);
        }

        static bool CarriesFoe(StructurePiece piece, Component target)
        {
            Vehicle vehicle = target != null ? target.GetComponentInParent<Vehicle>() : null;
            if (vehicle == null) return false;
            for (int i = 0; i < vehicle.seats.Length; i++)
            {
                if (vehicle.seats[i].occupant != null && Hostile(piece, vehicle.seats[i].occupant)) return true;
            }
            return false;
        }

        public static bool PassesThrough(ulong deviceId, Component target, DamageTargetKind kind)
        {
            DefenseDevice device = Find(deviceId);
            if (device == null) return false;
            if (kind == DamageTargetKind.Player) return !Hostile(device.piece, target.GetComponentInParent<PlayerAgent>());
            return kind == DamageTargetKind.Creature && Spares(target);
        }

        public static float RangeOf(BuildPiece piece) => piece != null && piece.group == BuildGroup.Defense && piece.prefab != null && piece.prefab.TryGetComponent(out Generator generator) ? generator.powerRange : 0f;

        public static Generator PowerFor(Vector3 position)
        {
            Generator best = null;
            float closest = float.MaxValue;
            for (int i = 0; i < generators.Count; i++)
            {
                Generator generator = generators[i];
                if (generator == null || !generator.isRunning) continue;
                float distance = (generator.transform.position - position).sqrMagnitude;
                if (distance > closest || distance > generator.powerRange * generator.powerRange) continue;
                closest = distance;
                best = generator;
            }
            return best;
        }

        public static Generator NearestGenerator(Vector3 position)
        {
            Generator best = null;
            float closest = float.MaxValue;
            for (int i = 0; i < generators.Count; i++)
            {
                Generator generator = generators[i];
                if (generator == null || generator.piece == null || !generator.piece.isAlive) continue;
                float distance = (generator.transform.position - position).sqrMagnitude;
                if (distance > closest || distance > generator.powerRange * generator.powerRange) continue;
                closest = distance;
                best = generator;
            }
            return best;
        }

        public static string PowerNote(Vector3 position)
        {
            Vector3 socket = position + Vector3.up * 0.44f;
            if (PowerFor(socket) != null) return "Com energia";
            return NearestGenerator(socket) != null ? "O gerador está desligado" : "Longe de um gerador: não vai funcionar aqui";
        }

        public static string Describe(DamageInfo info)
        {
            DefenseDevice device = DeviceOf(info);
            if (device != null) return device.killerName;
            if (info.source == DamageSource.Trap) return "arame farpado";
            return info.source == DamageSource.Sentry ? "uma sentinela" : null;
        }

        public static float StructureDamage(BuildTier tier, DamageInfo info)
        {
            if (info.source == DamageSource.Bullet) return info.amount * 8f;
            if (info.source == DamageSource.Melee) return info.fromPlayer ? Mathf.Max(info.amount, 18f) : info.amount * 0.5f;
            return BuildingSystem.DamageTo(tier, info);
        }
    }
}
