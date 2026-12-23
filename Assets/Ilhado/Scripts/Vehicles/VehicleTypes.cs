using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class VehicleSeat
    {
        public string title = "Carona";
        public Transform anchor;
        public Transform handLeft;
        public Transform handRight;
        public Transform footLeft;
        public Transform footRight;
        public Transform door;
        public float recline = 10f;
        public float viewLimit = 180f;
        public float headroom = 0.03f;
        public bool armed = true;

        [NonSerialized] public PlayerAgent occupant;

        public bool isFree => occupant == null;
    }

    [Serializable]
    public class VehicleWheel
    {
        public Transform pivot;
        public Transform spinner;
        public float radius = 0.36f;
        public bool steers;
        public bool drives = true;
        public bool trails;

        [NonSerialized] public Vector3 rest;
        [NonSerialized] public bool grounded;
        [NonSerialized] public bool onTerrain;
        [NonSerialized] public float compression;
        [NonSerialized] public Vector3 point;
        [NonSerialized] public Vector3 normal;
        [NonSerialized] public float shown;
        [NonSerialized] public float angle;
        [NonSerialized] public float grip;
        [NonSerialized] public float slip;
    }

    public struct VehicleInput
    {
        public Vector2 move;
        public float lift;
        public bool brake;
        public bool horn;
        public bool boost;
        public float yaw;
        public float pitch;

        public static VehicleInput Read(PlayerMotor motor)
        {
            return new VehicleInput
            {
                move = GameInput.move,
                lift = (GameInput.riseHeld ? 1f : 0f) - (GameInput.crouchHeld ? 1f : 0f),
                brake = GameInput.riseHeld,
                horn = GameInput.fireHeld,
                boost = GameInput.sprintHeld,
                yaw = motor != null ? motor.yaw : 0f,
                pitch = motor != null ? motor.pitch : 0f
            };
        }
    }

    [Serializable]
    public struct VehicleMotion : INetworkSerializable, IEquatable<VehicleMotion>
    {
        public const byte flagEngine = 1;
        public const byte flagBrake = 2;
        public const byte flagHorn = 4;
        public const byte flagReverse = 8;
        public const byte flagSlide = 16;
        public const byte flagAir = 32;
        public const byte flagStall = 64;
        public const byte flagTool = 128;

        public sbyte steer;
        public sbyte power;
        public byte flags;

        public float steer01 => steer / 100f;
        public float power01 => power / 100f;

        public bool Has(byte flag) => (flags & flag) != 0;

        public bool Equals(VehicleMotion other) => steer == other.steer && power == other.power && flags == other.flags;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref steer);
            serializer.SerializeValue(ref power);
            serializer.SerializeValue(ref flags);
        }
    }

    [Serializable]
    public struct SeatLink : INetworkSerializable, IEquatable<SeatLink>
    {
        public ulong vehicle;
        public byte seat;
        public bool placed;
        public Vector3 exit;
        public float exitYaw;
        public Vector3 push;

        public bool isTaken => vehicle != 0;

        public bool Equals(SeatLink other) => vehicle == other.vehicle && seat == other.seat && placed == other.placed && exit == other.exit && exitYaw == other.exitYaw && push == other.push;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref vehicle);
            serializer.SerializeValue(ref seat);
            serializer.SerializeValue(ref placed);
            if (!placed) return;
            serializer.SerializeValue(ref exit);
            serializer.SerializeValue(ref exitYaw);
            serializer.SerializeValue(ref push);
        }
    }

    public struct VehicleSpot
    {
        public string kind;
        public string key;
        public Vector3 position;
        public Quaternion rotation;
        public Swatch paint;
        public int seed;
        public int poi;
        public bool seek;
    }

    public struct VehiclePose : INetworkSerializable
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 velocity;
        public Vector3 spin;

        public bool isValid => Vehicle.IsFinite(position) && Vehicle.IsFinite(velocity) && Vehicle.IsFinite(spin) && Mathf.Abs(Quaternion.Dot(rotation, rotation) - 1f) < 0.01f;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref position);
            serializer.SerializeValue(ref rotation);
            serializer.SerializeValue(ref velocity);
            serializer.SerializeValue(ref spin);
        }
    }
}
