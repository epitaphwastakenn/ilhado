using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum VehicleWeaponKind : byte
    {
        Gun,
        Cannon,
        GuidedMissile,
        DumbBomb,
        BallisticMissile
    }

    [Serializable]
    public class VehicleTurret
    {
        public int seat = 1;
        public Transform yaw;
        public Transform pitch;
        public Transform sight;
        public Vector2 yawLimits = new Vector2(-180f, 180f);
        public Vector2 pitchLimits = new Vector2(-8f, 40f);
        public float yawSpeed = 80f;
        public float pitchSpeed = 55f;
        public float zoomFov = 24f;

        [NonSerialized] public float yawNow;
        [NonSerialized] public float pitchNow;
        [NonSerialized] public float yawRate;
        [NonSerialized] public Vector3 point;
        [NonSerialized] public float reach;

        public bool isFree => yawLimits.y - yawLimits.x >= 359f;
        public Transform pivot => pitch != null ? pitch : yaw;
    }

    [Serializable]
    public class VehicleStation
    {
        public string title = "Metralhadora";
        public VehicleWeaponKind kind;
        public int seat = 1;
        public int turret = -1;
        public Transform[] muzzles = new Transform[0];
        public Transform[] barrels = new Transform[0];
        public GameObject[] stores = new GameObject[0];
        public string ammo = "municao_30mm";
        public int capacity = 40;
        public float interval = 0.2f;
        public int clip;
        public float reload = 3f;
        public float damage = 40f;
        public float structureDamage = 20f;
        public float blastRadius = 1.4f;
        public float blastDamage = 18f;
        public float speed = 300f;
        public float gravity = 0.5f;
        public float range = 600f;
        public float minRange;
        public float spread = 0.15f;
        public float lockAngle;
        public bool lockByView;
        public float turnRate = 70f;
        public VehicleMissile missile;
        public GunVoice voice = GunVoice.Fifty;
        public float voicePitch = 0.72f;
        public float voiceVolume = 1.2f;
        public float flash = 2.2f;
        public GameObject flashFx;
        public float kick = 0.1f;
        public float kickReturn = 9f;
        public float rock;
        public float shake = 0.12f;
        public Color tracer = new Color(1f, 0.62f, 0.2f, 1f);

        [NonSerialized] public Vector3[] barrelRest;
        [NonSerialized] public float[] barrelBack;
        [NonSerialized] public int nextMuzzle;
        [NonSerialized] public float readyAt;
        [NonSerialized] public float waitFrom;
        [NonSerialized] public int used;
        [NonSerialized] public float lastShot;
        [NonSerialized] public int pending;
        [NonSerialized] public double serverReady;
        [NonSerialized] public int serverUsed;
        [NonSerialized] public double serverLast;

        public bool isAutomatic => kind == VehicleWeaponKind.Gun;
        public bool isTraced => kind == VehicleWeaponKind.Gun || kind == VehicleWeaponKind.Cannon;
    }

    public struct VehicleRounds : INetworkSerializable, IEquatable<VehicleRounds>
    {
        public const int slots = 6;

        public ushort a;
        public ushort b;
        public ushort c;
        public ushort d;
        public ushort e;
        public ushort f;

        public int this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0: return a;
                    case 1: return b;
                    case 2: return c;
                    case 3: return d;
                    case 4: return e;
                    case 5: return f;
                    default: return 0;
                }
            }
            set
            {
                ushort amount = (ushort)Mathf.Clamp(value, 0, ushort.MaxValue);
                switch (index)
                {
                    case 0: a = amount; break;
                    case 1: b = amount; break;
                    case 2: c = amount; break;
                    case 3: d = amount; break;
                    case 4: e = amount; break;
                    case 5: f = amount; break;
                }
            }
        }

        public bool Equals(VehicleRounds other) => a == other.a && b == other.b && c == other.c && d == other.d && e == other.e && f == other.f;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref a);
            serializer.SerializeValue(ref b);
            serializer.SerializeValue(ref c);
            serializer.SerializeValue(ref d);
            serializer.SerializeValue(ref e);
            serializer.SerializeValue(ref f);
        }
    }

    public struct TurretAim : INetworkSerializable, IEquatable<TurretAim>
    {
        const float scale = 90f;

        public short yaw;
        public short pitch;
        public bool steady;

        public float yaw01 => yaw / scale;
        public float pitch01 => pitch / scale;

        public static TurretAim Of(float yaw, float pitch, bool steady) => new TurretAim { yaw = (short)Mathf.RoundToInt(Mathf.DeltaAngle(0f, yaw) * scale), pitch = (short)Mathf.RoundToInt(Mathf.Clamp(pitch, -90f, 90f) * scale), steady = steady };

        public static TurretAim Toward(Vector3 direction) => Of(Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(direction.normalized.y, -1f, 1f)) * Mathf.Rad2Deg, true);

        public Vector3 direction => Quaternion.Euler(-pitch01, yaw01, 0f) * Vector3.forward;

        public bool Equals(TurretAim other) => yaw == other.yaw && pitch == other.pitch && steady == other.steady;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref yaw);
            serializer.SerializeValue(ref pitch);
            serializer.SerializeValue(ref steady);
        }
    }

    public struct VehicleAims : INetworkSerializable, IEquatable<VehicleAims>
    {
        public const int slots = 3;

        public TurretAim a;
        public TurretAim b;
        public TurretAim c;

        public TurretAim this[int index]
        {
            get => index == 0 ? a : index == 1 ? b : c;
            set
            {
                if (index == 0) a = value;
                else if (index == 1) b = value;
                else c = value;
            }
        }

        public bool Equals(VehicleAims other) => a.Equals(other.a) && b.Equals(other.b) && c.Equals(other.c);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            a.NetworkSerialize(serializer);
            b.NetworkSerialize(serializer);
            c.NetworkSerialize(serializer);
        }
    }
}
