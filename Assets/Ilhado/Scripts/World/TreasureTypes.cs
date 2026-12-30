using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct TreasureBottleState : INetworkSerializable, IEquatable<TreasureBottleState>
    {
        public ushort id;
        public Vector3 position;
        public float yaw;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref id);
            serializer.SerializeValue(ref position);
            serializer.SerializeValue(ref yaw);
        }

        public bool Equals(TreasureBottleState other) => id == other.id && position == other.position && yaw == other.yaw;
    }

    public struct TreasurePitState : INetworkSerializable, IEquatable<TreasurePitState>
    {
        public ushort id;
        public Vector3 position;
        public float yaw;
        public byte dug;
        public bool risen;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref id);
            serializer.SerializeValue(ref position);
            serializer.SerializeValue(ref yaw);
            serializer.SerializeValue(ref dug);
            serializer.SerializeValue(ref risen);
        }

        public bool Equals(TreasurePitState other) => id == other.id && position == other.position && yaw == other.yaw && dug == other.dug && risen == other.risen;
    }

    [Serializable]
    public class TreasureSpotSave
    {
        public int id;
        public Vector3 position;
        public float yaw;
        public int dug;
        public bool risen;
    }

    [Serializable]
    public class TreasureChestSave
    {
        public int id;
        public Vector3 position;
        public float yaw;
        public bool opened;
        public InventorySave items;
    }

    [Serializable]
    public class TreasureSave
    {
        public int nextId = 1;
        public int tideDay;
        public List<TreasureSpotSave> bottles = new List<TreasureSpotSave>();
        public List<TreasureSpotSave> pits = new List<TreasureSpotSave>();
        public List<TreasureChestSave> chests = new List<TreasureChestSave>();
    }
}
