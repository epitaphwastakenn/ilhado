using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct AuroraState : INetworkSerializable, IEquatable<AuroraState>
    {
        public byte powered;
        public byte aligned;
        public double since;
        public double until;
        public double rest;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref powered);
            serializer.SerializeValue(ref aligned);
            serializer.SerializeValue(ref since);
            serializer.SerializeValue(ref until);
            serializer.SerializeValue(ref rest);
        }

        public bool Equals(AuroraState other) => powered == other.powered && aligned == other.aligned && since == other.since && until == other.until && rest == other.rest;
    }

    public struct AuroraIntel : INetworkSerializable, IEquatable<AuroraIntel>
    {
        public bool hasDrop;
        public Vector3 drop;
        public double dropAt;
        public WeatherKind sky;
        public double skyAt;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref hasDrop);
            serializer.SerializeValue(ref drop);
            serializer.SerializeValue(ref dropAt);
            serializer.SerializeValue(ref sky);
            serializer.SerializeValue(ref skyAt);
        }

        public bool Equals(AuroraIntel other) => hasDrop == other.hasDrop && drop == other.drop && dropAt == other.dropAt && sky == other.sky && skyAt == other.skyAt;
    }

    public struct AuroraPatrol : INetworkSerializable, IEquatable<AuroraPatrol>
    {
        public Vector3 position;
        public byte officers;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref position);
            serializer.SerializeValue(ref officers);
        }

        public bool Equals(AuroraPatrol other) => position == other.position && officers == other.officers;
    }

    public struct AuroraCatch : INetworkSerializable, IEquatable<AuroraCatch>
    {
        public ushort number;
        public double at;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref number);
            serializer.SerializeValue(ref at);
        }

        public bool Equals(AuroraCatch other) => number == other.number && at == other.at;
    }

    [Serializable]
    public class AuroraSave
    {
        public int powered;
        public int aligned;
        public float left;
        public float rest;
        public bool planned;
        public Vector3 drop;
        public int sky;
        public int heard;
    }
}
