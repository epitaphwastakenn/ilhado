using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum FishPhase : byte
    {
        Flying,
        Waiting,
        Nibble,
        Bite,
        Fight
    }

    public struct FishingLineState : INetworkSerializable, IEquatable<FishingLineState>
    {
        public ulong owner;
        public Vector3 spot;
        public FishPhase phase;
        public byte kind;
        public byte strain;
        public float gap;
        public double since;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref owner);
            serializer.SerializeValue(ref spot);
            serializer.SerializeValue(ref phase);
            serializer.SerializeValue(ref kind);
            serializer.SerializeValue(ref strain);
            serializer.SerializeValue(ref gap);
            serializer.SerializeValue(ref since);
        }

        public bool Equals(FishingLineState other) => owner == other.owner && spot == other.spot && phase == other.phase && kind == other.kind && strain == other.strain && gap == other.gap && since == other.since;
    }
}
