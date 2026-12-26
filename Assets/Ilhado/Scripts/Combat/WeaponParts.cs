using System;
using UnityEngine;

namespace Ilhado
{
    public enum WeaponAction : byte
    {
        Normal,
        Charge,
        Stream,
        Spin,
        Rocket,
        Beam
    }

    public enum PartKind : byte
    {
        Magazine,
        Slide,
        Cylinder,
        Barrels,
        Cover,
        Belt,
        Pump,
        Lever,
        Round,
        Spinner,
        Bolt
    }

    public enum ReloadStyle : byte
    {
        Magazine,
        Cylinder,
        Break,
        Shells,
        TopLoad,
        Bow,
        Belt,
        Tank,
        Rockets,
        None,
        Crank,
        Pour
    }

    [Serializable]
    public struct WeaponPart
    {
        public PartKind kind;
        public Mesh mesh;
        public Vector3 pivot;
        public Vector3 grip;
        public Vector3 travel;
        public float turn;
        public bool loose;
    }
}
