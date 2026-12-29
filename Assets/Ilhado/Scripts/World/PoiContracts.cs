using UnityEngine;

namespace Ilhado
{
    public enum LootTag : byte
    {
        General,
        Kitchen,
        Bedroom,
        Living,
        Bathroom,
        Pharmacy,
        Market,
        Clothing,
        Police,
        Military,
        Hunting,
        Tools,
        Garage,
        Office,
        Farm,
        Fishing,
        Bar,
        Church,
        Camp,
        Outdoor,
        Deadzone,
        Armory,
        Gold
    }

    public struct PoiLootRoom
    {
        public int poiIndex;
        public LootTag tag;
        public Vector3 center;
        public float yaw;
        public Vector2 half;
        public int spots;
        public bool outdoor;
    }

    public struct PoiDoorway
    {
        public int id;
        public int poiIndex;
        public Vector3 position;
        public Quaternion rotation;
        public float width;
        public float height;
        public bool military;
        public bool interior;
        public bool airtight;
        public bool barred;

        public bool Shuts(Vector3 point) => barred && Vector3.Dot(point - position, rotation * Vector3.forward) > 0f;
    }
}
