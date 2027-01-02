using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum DamageSource : byte
    {
        Bullet,
        Explosion,
        Melee,
        Fall,
        Hunger,
        Thirst,
        Boss,
        Fire,
        Poison,
        Frost,
        Debug,
        Drown,
        Radiation,
        Vehicle,
        Lightning,
        Laser,
        Trap,
        Sentry,
        Tornado,
        Crash,
        Harvester,
        Volcano
    }

    public enum AttackerKind : byte
    {
        None,
        Player,
        Enemy,
        World
    }

    public struct DamageInfo : INetworkSerializable
    {
        public const ulong noClient = ulong.MaxValue;

        public float amount;
        public Vector3 point;
        public Vector3 direction;
        public DamageSource source;
        public bool critical;
        public AttackerKind attackerKind;
        public ulong attackerClientId;
        public ushort weaponItem;
        public bool indirect;
        public bool piercing;

        public DamageInfo(float amount, Vector3 point, Vector3 direction, DamageSource source, bool critical = false)
        {
            this.amount = amount;
            this.point = point;
            this.direction = direction;
            this.source = source;
            this.critical = critical;
            attackerKind = AttackerKind.World;
            attackerClientId = noClient;
            weaponItem = 0;
            indirect = false;
            piercing = false;
        }

        public bool accidental => indirect || source == DamageSource.Fire;
        public bool fromPlayer => attackerKind == AttackerKind.Player && attackerClientId != noClient;

        public DamageInfo WithAttacker(AttackerKind kind, ulong clientId, ushort weapon)
        {
            DamageInfo copy = this;
            copy.attackerKind = kind;
            copy.attackerClientId = clientId;
            copy.weaponItem = weapon;
            return copy;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref amount);
            serializer.SerializeValue(ref point);
            serializer.SerializeValue(ref direction);
            serializer.SerializeValue(ref source);
            serializer.SerializeValue(ref critical);
            serializer.SerializeValue(ref attackerKind);
            serializer.SerializeValue(ref attackerClientId);
            serializer.SerializeValue(ref weaponItem);
        }
    }

    public struct HitConfirm : INetworkSerializable
    {
        public Vector3 point;
        public float amount;
        public bool critical;
        public bool killed;
        public bool melee;
        public bool structure;
        public bool player;
        public bool periodic;
        public bool vehicle;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref point);
            serializer.SerializeValue(ref amount);
            serializer.SerializeValue(ref critical);
            serializer.SerializeValue(ref killed);
            serializer.SerializeValue(ref melee);
            serializer.SerializeValue(ref structure);
            serializer.SerializeValue(ref player);
            serializer.SerializeValue(ref periodic);
            serializer.SerializeValue(ref vehicle);
        }
    }

    public interface IDamageable
    {
        bool isAlive { get; }
        void ApplyDamage(DamageInfo info);
    }
}
