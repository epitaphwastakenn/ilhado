using System;
using Unity.Collections;
using Unity.Netcode;

namespace Ilhado
{
    public struct GroupMember : INetworkSerializeByMemcpy, IEquatable<GroupMember>
    {
        public int groupId;
        public FixedString32Bytes name;

        public bool Equals(GroupMember other) => groupId == other.groupId && name.Equals(other.name);

        public override bool Equals(object obj) => obj is GroupMember other && Equals(other);

        public override int GetHashCode() => groupId * 397 ^ name.GetHashCode();
    }
}
