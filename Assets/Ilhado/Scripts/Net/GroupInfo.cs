using System;
using Unity.Collections;
using Unity.Netcode;

namespace Ilhado
{
    public struct GroupInfo : INetworkSerializeByMemcpy, IEquatable<GroupInfo>
    {
        public int id;
        public FixedString32Bytes creator;
        public FixedString32Bytes leader;
        public FixedString32Bytes name;

        public bool Equals(GroupInfo other) => id == other.id && creator.Equals(other.creator) && leader.Equals(other.leader) && name.Equals(other.name);

        public override bool Equals(object obj) => obj is GroupInfo other && Equals(other);

        public override int GetHashCode() => id;
    }
}
