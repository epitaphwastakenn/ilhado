using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct BoatHold : INetworkSerializable, IEquatable<BoatHold>
    {
        public const byte loose = 0;
        public const byte resting = 1;
        public const byte anchored = 2;
        public const byte moored = 3;

        public byte mode;
        public Vector3 point;

        public bool isHeld => mode != loose;
        public bool isFixed => mode >= anchored;

        public bool Equals(BoatHold other) => mode == other.mode && point == other.point;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref mode);
            if (mode != loose) serializer.SerializeValue(ref point);
        }
    }
}
