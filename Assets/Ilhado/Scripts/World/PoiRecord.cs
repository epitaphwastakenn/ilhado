using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum PartRole : byte
    {
        Structure,
        Foundation,
        Floor,
        Roof,
        Furniture,
        Prop,
        Decor,
        Door,
        Glass,
        Light,
        Vegetation,
        Ground,
        Embedded,
        Floating,
        Crate,
        Collider
    }

    public enum PartShape : byte
    {
        Box,
        Prism,
        Blob
    }

    public enum OpeningKind : byte
    {
        Window,
        Door,
        Passage,
        Vent
    }

    public struct PoiPart
    {
        public Vector3 center;
        public Quaternion rotation;
        public Vector3 half;
        public PartShape shape;
        public PartRole role;
        public Swatch swatch;
        public bool glow;
        public int group;
        public int triangleStart;
        public int triangleCount;
    }

    public struct PoiGroup
    {
        public string name;
        public PartRole role;
        public int attach;
    }

    public struct PoiOpeningRecord
    {
        public Vector3 center;
        public Vector3 outward;
        public float width;
        public float bottom;
        public float top;
        public float thickness;
        public OpeningKind kind;
        public bool interior;
        public int group;
    }

    public struct PoiRoomRecord
    {
        public Vector3 center;
        public Quaternion rotation;
        public Vector2 half;
        public int group;
        public string name;
    }

    public struct PoiShellRecord
    {
        public Vector3 center;
        public Quaternion rotation;
        public Vector2 half;
        public float top;
        public int group;
    }

    public sealed class PoiRecord
    {
        public int poiIndex;
        public string name;
        public PoiKind kind;
        public readonly List<PoiPart> parts = new List<PoiPart>();
        public readonly List<PoiGroup> groups = new List<PoiGroup>();
        public readonly List<PoiOpeningRecord> openings = new List<PoiOpeningRecord>();
        public readonly List<PoiRoomRecord> rooms = new List<PoiRoomRecord>();
        public readonly List<PoiShellRecord> shells = new List<PoiShellRecord>();
        public Mesh opaque;
        public Mesh glow;

        public string GroupName(int group) => group >= 0 && group < groups.Count ? groups[group].name : "solto";

        public bool Joined(int a, int b)
        {
            if (a == b) return true;
            if (a < 0 || b < 0 || a >= groups.Count || b >= groups.Count) return false;
            return Root(a) == Root(b);
        }

        public int Root(int group)
        {
            int current = group;
            for (int guard = 0; guard < 32; guard++)
            {
                int next = groups[current].attach;
                if (next < 0 || next >= groups.Count) return current;
                current = next;
            }
            return current;
        }
    }
}
