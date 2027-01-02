using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public interface IHeadshotTarget
    {
        bool IsHeadshot(Vector3 point);
    }

    public enum DamageTargetKind : byte
    {
        None,
        Player,
        Creature,
        Structure,
        Vehicle
    }

    [NoAutoStaticsCleanup]
    public static partial class DamageSystem
    {
        struct KnownAttacker
        {
            public NetworkObject source;
            public string name;
        }

        struct PendingHeal
        {
            public PlayerVitals vitals;
            public float amount;
        }

        struct Blast
        {
            public Vector3 center;
            public float radius;
            public float damage;
            public float structureDamage;
            public DamageInfo template;
            public bool sparePieces;
            public Func<StructurePiece, float, float> pieceLimit;
        }

        public const float headHeight = 1.42f;
        public const float crouchHeadHeight = 0.99f;
        public const int explosionMask = Layers.playerMask | Layers.enemyMask | Layers.bossMask | Layers.structureMask | Layers.vehicleHullMask;
        public const int coverMask = Layers.worldMask | Layers.structureMask;

        static int syncedFrame = -1;
        static int explodeDepth;
        static readonly Dictionary<ulong, KnownAttacker> knownAttackers = new Dictionary<ulong, KnownAttacker>();
        const int maxKnownAttackers = 128;
        static readonly List<PendingHeal> pendingHeals = new List<PendingHeal>();
        static int applyDepth;

        public static bool pvpEnabled => Game.world != null && Game.world.pvp.Value;

        public static void SyncPhysics()
        {
            int frame = Time.frameCount;
            if (frame == syncedFrame) return;
            syncedFrame = frame;
            Physics.SyncTransforms();
        }

        public static DamageTargetKind Classify(Component target, out PlayerAgent player, out StructurePiece piece)
        {
            player = null;
            DamageTargetKind kind = Classify(target, out piece);
            if (kind == DamageTargetKind.Player) player = target.GetComponentInParent<PlayerAgent>();
            return kind;
        }

        public static DamageTargetKind Classify(Component target, out StructurePiece piece)
        {
            piece = null;
            if (target == null) return DamageTargetKind.None;
            if (target is WorldDoor) return DamageTargetKind.Structure;
            if (target is Vehicle || target is MoleBody || target.gameObject.layer == Layers.vehicleHull) return DamageTargetKind.Vehicle;
            piece = target as StructurePiece;
            if (piece == null) piece = target.GetComponentInParent<StructurePiece>();
            if (piece != null) return DamageTargetKind.Structure;
            return target.GetComponentInParent<PlayerAgent>() != null ? DamageTargetKind.Player : DamageTargetKind.Creature;
        }

        public static bool IsStructure(Component target) => target != null && ((target as StructurePiece) != null || target is WorldDoor || target.GetComponentInParent<StructurePiece>() != null);

        public static PlayerAgent Attacker(DamageInfo info) => info.fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;

        public static bool PlayersHostile(PlayerAgent attacker, PlayerAgent victim)
        {
            if (attacker == null || victim == null || attacker == victim) return false;
            if (!pvpEnabled) return false;
            if (Game.groups != null)
            {
                if (Game.groups.AreAllies(attacker, victim)) return false;
            }
            else if (attacker.groupId.Value != 0 && attacker.groupId.Value == victim.groupId.Value)
            {
                return false;
            }
            if (Game.pois != null && (Game.pois.IsSafeZone(victim.transform.position) || Game.pois.IsSafeZone(attacker.transform.position))) return false;
            return true;
        }

        public static bool IsAlliedStructure(StructurePiece piece, PlayerAgent player)
        {
            if (piece == null || player == null) return false;
            if (piece.ownerName.Value.Length == 0) return true;
            string owner = piece.ownerName.Value.ToString();
            if (Game.groups != null) return Game.groups.IsAllyOf(owner, piece.groupId.Value, player);
            if (owner == player.displayName) return true;
            return piece.groupId.Value != 0 && piece.groupId.Value == player.groupId.Value;
        }

        public static bool CanDamage(DamageInfo info, Component target)
        {
            if (target == null) return false;
            IDamageable damageable = target as IDamageable;
            if (damageable == null) damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.isAlive) return false;
            DamageTargetKind kind = Classify(target, out PlayerAgent victim, out StructurePiece piece);
            if (Defenses.IsDevice(info)) return Defenses.Allows(info, kind, victim, target);
            return CanDamage(info, kind, victim, piece) && (kind != DamageTargetKind.Creature || Enemy.CanHurtCreature(info, target));
        }

        static bool CanDamage(DamageInfo info, DamageTargetKind kind, PlayerAgent victim, StructurePiece piece)
        {
            bool fromPlayer = info.attackerKind == AttackerKind.Player;
            PlayerAgent attacker = fromPlayer ? Game.FindPlayer(info.attackerClientId) : null;
            bool area = info.source == DamageSource.Explosion || info.source == DamageSource.Fire;
            switch (kind)
            {
                case DamageTargetKind.Player:
                    if (!fromPlayer) return info.attackerKind != AttackerKind.Enemy || !PoliceWatch.Spares(info, victim);
                    if (attacker == null) return false;
                    if (attacker == victim) return area;
                    return PlayersHostile(attacker, victim);
                case DamageTargetKind.Structure:
                    if (!fromPlayer) return true;
                    if (attacker == null) return false;
                    if (piece == null) return true;
                    if (IsAlliedStructure(piece, attacker)) return area || (info.source == DamageSource.Melee && BuildingSystem.SameName(piece.ownerDisplayName, attacker.displayName));
                    if (!pvpEnabled) return false;
                    return Game.pois == null || !Game.pois.IsSafeZone(piece.transform.position);
                case DamageTargetKind.Creature:
                    return true;
                case DamageTargetKind.Vehicle:
                    return !fromPlayer || attacker != null;
                default:
                    return false;
            }
        }

        public static bool Apply(IDamageable target, DamageInfo info) => Apply(target, info, -1f);

        public static bool Apply(IDamageable target, DamageInfo info, float lifeOnHit)
        {
            if (!Game.isServer || target == null || info.amount <= 0f) return false;
            Component component = target as Component;
            if (component == null || !target.isAlive) return false;
            DamageTargetKind kind = Classify(component, out PlayerAgent victim, out StructurePiece piece);
            bool device = Defenses.IsDevice(info);
            if (device ? !Defenses.Allows(info, kind, victim, component) : !CanDamage(info, kind, victim, piece) || kind == DamageTargetKind.Creature && !Enemy.CanHurtCreature(info, component)) return false;
            if (device && kind == DamageTargetKind.Player) info.amount *= Defenses.DeviceOf(info).playerDamage;
            info.amount *= Enemy.DamageScale(info);
            if (kind == DamageTargetKind.Player) info.amount *= Enemy.TrialScale(info);
            if (kind == DamageTargetKind.Player && info.fromPlayer) info.amount *= PvpDamage.Scale(info, victim);
            if (kind == DamageTargetKind.Player && info.attackerKind == AttackerKind.Enemy) RememberAttacker(info.attackerClientId);
            if (kind == DamageTargetKind.Player) Reputation.ReportHurt(info, victim);
            else if (kind == DamageTargetKind.Vehicle) Reputation.ReportHurt(info, component as Vehicle);
            bool nested = applyDepth > 0;
            bool tracked = TryReadHealth(target, out float before);
            applyDepth++;
            try
            {
                target.ApplyDamage(info);
            }
            finally
            {
                applyDepth--;
            }
            bool killed = !target.isAlive;
            float dealt = info.amount;
            if (tracked && !killed && TryReadHealth(target, out float after)) dealt = Mathf.Max(0f, before - after);
            if (!nested) FlushHeals();
            bool landed = killed || dealt > 0.001f;
            if (landed && info.fromPlayer && !info.accidental && kind != DamageTargetKind.Structure) PoliceWatch.ReportHurt(info, victim, component);
            PlayerAgent attacker = Attacker(info);
            if (attacker == null || attacker == victim) return landed;
            bool periodic = info.source == DamageSource.Poison || info.source == DamageSource.Fire;
            bool structure = kind == DamageTargetKind.Structure;
            if (attacker.weapon != null && (landed || (!periodic && !structure)))
            {
                var hit = new HitConfirm { melee = info.source == DamageSource.Melee, point = info.point, amount = landed ? dealt : 0f, critical = landed && info.critical, killed = killed, structure = structure, player = kind == DamageTargetKind.Player, periodic = periodic, vehicle = kind == DamageTargetKind.Vehicle };
                attacker.weapon.ServerSendHitConfirm(hit);
            }
            if (!landed || structure || kind == DamageTargetKind.Vehicle || attacker.stats == null || attacker.vitals == null || !attacker.isAlive) return landed;
            if (!nested && (info.source == DamageSource.Bullet || info.source == DamageSource.Melee) && attacker.weapon != null && attacker.stats.Has(StatId.GeodeBurst) && !IgnoresMods(info.weaponItem)) attacker.weapon.ServerPlantGeode(component, info, dealt);
            if (!nested && attacker.weapon != null) attacker.weapon.ServerCountCannon(component, info, dealt);
            if (!nested && !IgnoresMods(info.weaponItem)) BellToll.ServerStrike(attacker, component, info);
            float heal = 0f;
            if (!nested && (info.source == DamageSource.Bullet || info.source == DamageSource.Melee)) heal += lifeOnHit >= 0f ? lifeOnHit : attacker.stats.Get(StatId.LifeOnHit);
            if (killed && !IgnoresMods(info.weaponItem)) heal += attacker.stats.Get(StatId.LifeOnKill);
            if (heal <= 0f) return landed;
            if (nested) pendingHeals.Add(new PendingHeal { vitals = attacker.vitals, amount = heal });
            else attacker.vitals.ServerHeal(heal);
            return landed;
        }

        static bool IgnoresMods(ushort weaponItem)
        {
            ItemDefinition item = weaponItem != 0 && Game.items != null ? Game.items.Get(weaponItem) : null;
            return item != null && item.weapon != null && item.weapon.ignoresMods;
        }

        static void FlushHeals()
        {
            for (int i = 0; i < pendingHeals.Count; i++)
            {
                PendingHeal pending = pendingHeals[i];
                if (pending.vitals != null) pending.vitals.ServerHeal(pending.amount);
            }
            pendingHeals.Clear();
        }

        public static bool IsShielded(Component target)
        {
            BossBase boss = AliveBoss(target);
            return boss != null && boss.invulnerable.Value;
        }

        public static bool IsImmune(Component target, PlayerAgent shooter)
        {
            BossBase boss = AliveBoss(target);
            if (boss == null) return false;
            if (boss.invulnerable.Value || boss.introProgress < 0.7f) return true;
            return shooter != null && Game.pois != null && Game.pois.IsSafeZone(shooter.transform.position);
        }

        static BossBase AliveBoss(Component target)
        {
            if (target == null) return null;
            BossBase boss = target as BossBase;
            if (boss == null) boss = target.GetComponentInParent<BossBase>();
            return boss != null && boss.IsSpawned && boss.isAlive ? boss : null;
        }

        static bool TryReadHealth(IDamageable target, out float health)
        {
            health = 0f;
            switch (target)
            {
                case PlayerVitals vitals:
                    health = vitals.effectiveHealth;
                    return true;
                case Enemy enemy:
                    health = enemy.health.Value;
                    return true;
                case BossBase boss:
                    health = boss.health.Value;
                    return true;
                case GolemCrystal crystal:
                    health = crystal.health.Value;
                    return true;
                case GalleonAnchor anchor:
                    health = anchor.life;
                    return true;
                case StructurePiece piece:
                    health = piece.health.Value;
                    return true;
                case Vehicle vehicle:
                    health = vehicle.health.Value;
                    return true;
                case MoleBody mole:
                    health = MoleSystem.instance != null ? MoleSystem.instance.HullOf(mole.seed) : 0f;
                    return true;
                case WorldDoor door:
                    health = WorldDoors.instance != null ? WorldDoors.instance.Health(door.id) : 0f;
                    return true;
                default:
                    return false;
            }
        }

        public static void Explode(Vector3 center, float radius, float damage, float structureDamage, DamageInfo template)
        {
            Explode(center, radius, damage, structureDamage, template, true);
        }

        public static void Explode(Vector3 center, float radius, float damage, float structureDamage, DamageInfo template, bool broadcast) => Explode(center, radius, damage, structureDamage, template, broadcast, false);

        public static void Explode(
            Vector3 center,
            float radius,
            float damage,
            float structureDamage,
            DamageInfo template,
            bool broadcast,
            bool sparePieces,
            Func<StructurePiece, float, float> pieceLimit = null
        )
        {
            if (!Game.isServer || radius <= 0f) return;
            AnimalSystem.ReportNoise(center, 60f + radius * 6f);
            if (broadcast) FireSystem.ServerBlast(center, radius, structureDamage, template);
            if (SecretVault.instance != null) SecretVault.instance.ServerBlastVault(center, radius, structureDamage, template);
            Physics.SyncTransforms();
            BlastScratch scratch = ScratchAt(explodeDepth);
            explodeDepth++;
            try
            {
                Detonate(new Blast { center = center, radius = radius, damage = damage, structureDamage = structureDamage, template = template, sparePieces = sparePieces, pieceLimit = pieceLimit }, scratch);
            }
            finally
            {
                explodeDepth--;
                collecting = false;
                covers.Clear();
                scratch.targets.Clear();
                scratch.known.Clear();
            }
        }

        static bool Covered(Vector3 center, Bounds bounds)
        {
            Vector3 middle = bounds.center;
            if (!Physics.Linecast(center, middle, coverMask, QueryTriggerInteraction.Ignore)) return false;
            Vector3 top = new Vector3(middle.x, bounds.max.y - 0.1f, middle.z);
            return Physics.Linecast(center, top, coverMask, QueryTriggerInteraction.Ignore);
        }

        public static bool IsHeadshot(Component target, Vector3 point)
        {
            if (target == null || target is ParachuteCanopy) return false;
            PlayerAgent player = target.GetComponentInParent<PlayerAgent>();
            if (player != null)
            {
                return player.motor != null ? player.motor.IsHeadPoint(point) : point.y >= player.transform.position.y + headHeight;
            }
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy != null) return enemy.IsHeadshot(point);
            IHeadshotTarget custom = target.GetComponentInParent<IHeadshotTarget>();
            return custom != null && custom.IsHeadshot(point);
        }

        public static string Describe(DamageInfo info)
        {
            string defense = Defenses.Describe(info);
            if (defense != null) return defense;
            switch (info.source)
            {
                case DamageSource.Hunger: return "fome";
                case DamageSource.Thirst: return "sede";
                case DamageSource.Fall: return "queda";
                case DamageSource.Drown: return "afogamento";
                case DamageSource.Debug: return "comando";
                case DamageSource.Vehicle: return RunOver(info);
                case DamageSource.Harvester: return Harvested(info);
                case DamageSource.Crash: return "acidente de veículo";
                case DamageSource.Radiation: return "radiação";
                case DamageSource.Tornado: return "tornado";
                case DamageSource.Volcano: return "o vulcão";
            }
            if (info.attackerKind == AttackerKind.Player)
            {
                PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
                string name = attacker != null ? attacker.displayName : "Alguém";
                ItemDefinition weapon = Game.items != null ? Game.items.Get(info.weaponItem) : null;
                if (weapon != null) return name + " com " + weapon.displayName;
                if (info.source == DamageSource.Melee) return name + " na porrada";
                return name;
            }
            if (info.attackerKind == AttackerKind.Enemy)
            {
                string enemyName = AttackerName(info.attackerClientId);
                if (!string.IsNullOrEmpty(enemyName)) return enemyName;
                return info.source == DamageSource.Boss ? "um chefe" : "uma criatura";
            }
            switch (info.source)
            {
                case DamageSource.Explosion: return "uma explosão";
                case DamageSource.Fire: return "fogo";
                case DamageSource.Poison: return "veneno";
                case DamageSource.Frost: return "congelamento";
                case DamageSource.Lightning: return "um raio";
                case DamageSource.Boss: return "um chefe";
                default: return "o ambiente";
            }
        }

        static string Harvested(DamageInfo info)
        {
            PlayerAgent attacker = Attacker(info);
            return attacker != null ? attacker.displayName + " com uma colheitadeira" : "uma colheitadeira";
        }

        static string RunOver(DamageInfo info)
        {
            PlayerAgent attacker = Attacker(info);
            return attacker != null ? "atropelamento de " + attacker.displayName : "atropelamento";
        }

        public static string AttackerName(ulong objectId)
        {
            NetworkObject spawned = Spawned(objectId);
            if (knownAttackers.TryGetValue(objectId, out KnownAttacker known) && (spawned == null || known.source == null || known.source == spawned)) return known.name;
            if (spawned == null) return null;
            return RememberAttacker(objectId, spawned);
        }

        public static void ResetSession()
        {
            knownAttackers.Clear();
            pendingHeals.Clear();
            applyDepth = 0;
        }

        static void RememberAttacker(ulong objectId)
        {
            NetworkObject spawned = Spawned(objectId);
            if (spawned != null) RememberAttacker(objectId, spawned);
        }

        static string RememberAttacker(ulong objectId, NetworkObject spawned)
        {
            if (knownAttackers.TryGetValue(objectId, out KnownAttacker known) && known.source == spawned) return known.name;
            string name = ResolveAttackerName(spawned);
            if (string.IsNullOrEmpty(name)) return null;
            if (knownAttackers.Count >= maxKnownAttackers) knownAttackers.Clear();
            knownAttackers[objectId] = new KnownAttacker { source = spawned, name = name };
            return name;
        }

        static NetworkObject Spawned(ulong objectId)
        {
            NetworkManager network = NetworkManager.Singleton;
            if (network == null || network.SpawnManager == null) return null;
            return network.SpawnManager.SpawnedObjects.TryGetValue(objectId, out NetworkObject spawned) ? spawned : null;
        }

        static string ResolveAttackerName(NetworkObject spawned)
        {
            if (spawned == null) return null;
            BossBase boss = spawned.GetComponent<BossBase>();
            if (boss == null) boss = spawned.GetComponentInChildren<BossBase>();
            if (boss != null) return string.IsNullOrEmpty(boss.displayName) ? null : boss.displayName;
            Enemy enemy = spawned.GetComponent<Enemy>();
            string name = enemy != null && !string.IsNullOrEmpty(enemy.displayName) ? enemy.displayName : null;
            BossBase master = SummonerOf(spawned);
            if (master == null || string.IsNullOrEmpty(master.displayName)) return name;
            if (name == null || name == master.displayName) return master.displayName;
            return name + " (" + master.displayName + ")";
        }

        static BossBase SummonerOf(NetworkObject spawned)
        {
            IReadOnlyList<BossBase> bosses = BossBase.all;
            if (bosses == null) return null;
            for (int i = 0; i < bosses.Count; i++)
            {
                BossBase boss = bosses[i];
                if (boss != null && boss.OwnsSummon(spawned)) return boss;
            }
            return null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            syncedFrame = -1;
            explodeDepth = 0;
            mainScratch.targets.Clear();
            mainScratch.known.Clear();
            knownAttackers.Clear();
            pendingHeals.Clear();
            applyDepth = 0;
        }
    }
}
