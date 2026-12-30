using System;
using Unity.Netcode;

namespace Ilhado
{
    public enum AdminAction : byte
    {
        Item,
        Enemy,
        Giant,
        Boss,
        Vehicle,
        Repair,
        Place,
        GoTo,
        Bring,
        Heal,
        Kill,
        God,
        Fly,
        Grant,
        InfiniteAmmo,
        Pvp,
        Coop,
        Day,
        Night,
        Weather,
        ClearEnemies,
        ClearBosses,
        Save,
        Unlock,
        Reputation,
        ClearReputation,
        ClearBounty,
        Supply
    }

    [Flags]
    public enum AdminMark : byte
    {
        None = 0,
        Admin = 1,
        God = 2,
        Fly = 4
    }

    public struct AdminEntry : INetworkSerializable, IEquatable<AdminEntry>
    {
        public ulong client;
        public AdminMark marks;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref client);
            serializer.SerializeValue(ref marks);
        }

        public bool Equals(AdminEntry other) => client == other.client && marks == other.marks;
    }
}
