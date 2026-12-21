using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum BurnKind : byte
    {
        Grass,
        Snow,
        Fuel,
        Scorch,
        Melt
    }

    public struct GroundBurn : INetworkSerializable, IEquatable<GroundBurn>
    {
        public float x;
        public float z;
        public float time;
        public byte size;
        public BurnKind kind;

        public float radius => size * 0.05f;
        public bool flaming => kind == BurnKind.Grass || kind == BurnKind.Snow || kind == BurnKind.Fuel;

        public static byte Size(float radius) => (byte)Mathf.Clamp(Mathf.RoundToInt(radius * 20f), 1, 255);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref x);
            serializer.SerializeValue(ref z);
            serializer.SerializeValue(ref time);
            serializer.SerializeValue(ref size);
            serializer.SerializeValue(ref kind);
        }

        public bool Equals(GroundBurn other) => x == other.x && z == other.z && time == other.time && size == other.size && kind == other.kind;
    }

    public struct TreeBurn : INetworkSerializable, IEquatable<TreeBurn>
    {
        public int nodeId;
        public float time;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref nodeId);
            serializer.SerializeValue(ref time);
        }

        public bool Equals(TreeBurn other) => nodeId == other.nodeId && time == other.time;
    }

    public struct BodyBurn : INetworkSerializable, IEquatable<BodyBurn>
    {
        public ulong objectId;
        public float time;
        public float until;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref objectId);
            serializer.SerializeValue(ref time);
            serializer.SerializeValue(ref until);
        }

        public bool Equals(BodyBurn other) => objectId == other.objectId && time == other.time && until == other.until;
    }

    public static class BurnTiming
    {
        public const float grow = 5.5f;
        public const float charHold = 170f;
        public const float charGone = 300f;
        public const float meltHold = 130f;
        public const float meltGone = 320f;
        public const float plantHold = 210f;
        public const float plantBack = 330f;
        public const float groundGone = 332f;

        public static float Flames(BurnKind kind)
        {
            switch (kind)
            {
                case BurnKind.Grass: return 12f;
                case BurnKind.Snow: return 8f;
                case BurnKind.Fuel: return 7f;
                default: return 0f;
            }
        }

        public static float Gone(BurnKind kind) => kind == BurnKind.Fuel ? 150f : groundGone;

        public static float Growth(BurnKind kind, float age)
        {
            if (kind == BurnKind.Scorch) return Mathf.Clamp01(age / 0.15f + 0.4f);
            float t = Mathf.Clamp01(age / (kind == BurnKind.Melt ? 9f : grow));
            return 0.25f + 0.75f * (1f - (1f - t) * (1f - t));
        }
    }
}
