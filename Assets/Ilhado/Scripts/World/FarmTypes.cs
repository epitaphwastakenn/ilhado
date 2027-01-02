using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [Flags]
    public enum FarmMark : byte
    {
        None = 0,
        Wet = 1,
        Rich = 2,
        Bed = 4,
        Roofed = 8,
        Slow = 16
    }

    public enum FarmPestKind : byte
    {
        Crow,
        Rabbit
    }

    [Serializable]
    public class CropSave
    {
        public Vector3 spot;
        public Vector2 tilt;
        public float yaw;
        public string crop;
        public float growth;
        public float water;
        public bool rich;
        public bool bed;
        public int bites;
    }

    public struct FarmTileState : INetworkSerializable, IEquatable<FarmTileState>
    {
        const float yawScale = 90f;
        const float tiltScale = 180f;

        public ushort id;
        public Vector3 spot;
        public short turn;
        public sbyte leanX;
        public sbyte leanZ;
        public byte crop;
        public byte grown;
        public byte bites;
        public FarmMark marks;

        public float yaw { get => turn / yawScale; set => turn = (short)Mathf.RoundToInt(Mathf.DeltaAngle(0f, value) * yawScale); }
        public CropPlant plant => crop > 0 && crop <= CropBook.all.Count ? CropBook.all[crop - 1] : null;
        public float growth => grown / 100f;
        public bool ripe => crop > 0 && grown >= 100;
        public Vector3 normal => new Vector3(leanX / tiltScale, 1f, leanZ / tiltScale).normalized;
        public Quaternion rotation => Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(0f, yaw, 0f);
        public int stage => grown >= 100 ? 3 : grown >= 55 ? 2 : grown >= 22 ? 1 : 0;

        public bool Has(FarmMark mark) => (marks & mark) != 0;

        public void Mark(FarmMark mark, bool on) => marks = on ? marks | mark : marks & ~mark;

        public void Lean(Vector2 tilt)
        {
            leanX = (sbyte)Mathf.Clamp(Mathf.RoundToInt(tilt.x * tiltScale), -120, 120);
            leanZ = (sbyte)Mathf.Clamp(Mathf.RoundToInt(tilt.y * tiltScale), -120, 120);
        }

        public Vector2 tilt => new Vector2(leanX / tiltScale, leanZ / tiltScale);

        public Vector3 Local(Vector3 point) => Quaternion.Inverse(Quaternion.Euler(0f, yaw, 0f)) * (point - spot);

        public bool Covers(Vector3 point, float margin = 0f)
        {
            Vector3 local = Local(point);
            float half = CropBook.tileSize * 0.5f + margin;
            return Mathf.Abs(local.x) <= half && Mathf.Abs(local.z) <= half;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref id);
            serializer.SerializeValue(ref spot);
            serializer.SerializeValue(ref turn);
            serializer.SerializeValue(ref leanX);
            serializer.SerializeValue(ref leanZ);
            serializer.SerializeValue(ref crop);
            serializer.SerializeValue(ref grown);
            serializer.SerializeValue(ref bites);
            serializer.SerializeValue(ref marks);
        }

        public bool Equals(FarmTileState other) => id == other.id && spot == other.spot && turn == other.turn && leanX == other.leanX && leanZ == other.leanZ && crop == other.crop && grown == other.grown && bites == other.bites && marks == other.marks;
    }

    public static class FarmRules
    {
        public const string manure = "adubo";
        public const int canUses = 24;
        public const float reach = 4.4f;
        public const float serverReach = 6.5f;
        public const float waterRadius = 1.75f;
        public const float treeGap = 2.9f;
        public const float dryPace = 0.35f;
        public const float richPace = 1.35f;
        public const float harshPace = 0.5f;
        public const int mostBites = 2;

        public static float Pace(CropPlant plant, int map, FarmMark marks)
        {
            float pace = CropBook.Comfort(plant, map, (marks & FarmMark.Roofed) != 0) / Mathf.Max(0.05f, plant.days);
            if ((marks & FarmMark.Wet) == 0) pace *= dryPace;
            if ((marks & FarmMark.Rich) != 0) pace *= richPace;
            if ((marks & FarmMark.Slow) != 0) pace *= harshPace;
            return pace;
        }

        public static bool IsManure(ItemDefinition item) => item != null && item.id == manure;

        public static bool IsHoe(ItemDefinition item) => item != null && item.id == CropBook.hoe;

        public static bool IsCan(ItemDefinition item) => item != null && item.id == CropBook.wateringCan;

        public static CropPlant SeedOf(ItemDefinition item) => item != null ? CropBook.FromSeed(item.id) : null;

        public static bool Works(ItemDefinition item) => IsHoe(item) || IsCan(item) || IsManure(item) || SeedOf(item) != null;

        public static bool Holds(ItemDefinition item) => item != null && (Works(item) || Array.IndexOf(CropBook.tools, item.id) >= 0 || Array.IndexOf(CropBook.products, item.id) >= 0 || CropBook.Find(item.id) != null);

        public static int CanLeft(ItemStack stack) => Mathf.Clamp(canUses - stack.data, 0, canUses);
    }
}
