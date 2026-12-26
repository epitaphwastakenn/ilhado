using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct MoleData : INetworkSerializable, IEquatable<MoleData>
    {
        public ulong caller;
        public int seed;
        public float time;
        public Vector3 target;
        public Vector3 breach;
        public Vector3 bend;
        public float scale;
        public float solid;
        public float stopped;
        public byte hull;

        public float health01 => hull / 200f;
        public float rock => Mathf.Abs(solid);
        public bool surfaced => solid < 0f;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref caller);
            serializer.SerializeValue(ref seed);
            serializer.SerializeValue(ref time);
            serializer.SerializeValue(ref target);
            serializer.SerializeValue(ref breach);
            serializer.SerializeValue(ref bend);
            serializer.SerializeValue(ref scale);
            serializer.SerializeValue(ref solid);
            serializer.SerializeValue(ref stopped);
            serializer.SerializeValue(ref hull);
        }

        public bool Equals(MoleData other) => seed == other.seed && time == other.time && caller == other.caller && target == other.target && breach == other.breach && bend == other.bend && scale == other.scale && stopped == other.stopped && hull == other.hull;
    }

    public struct MolePhase
    {
        public MoleState state;
        public float age;
        public float tip;
        public float speed;
        public float heat;
    }

    public static class MolePlan
    {
        public const float warning = 20f;
        public const float crackLead = 3.5f;
        public const float showLead = 1.5f;
        public const float burst = 1.6f;
        public const float burstReach = 3f;
        public const float speed = 2.3f;
        public const float overload = 3.6f;
        public const float dying = 12f;
        public const float remains = 480f;
        public const float sinking = 8f;
        public const float blastRadius = 10f;
        public const float maxRange = 60f;

        public static float Drive(float run) => Mathf.Max(0f, run - burstReach) / speed;

        public static float OverloadAt(float run) => warning + burst + Drive(run);

        public static float BlastAt(float run) => OverloadAt(run) + overload;

        public static float EndOf(MoleData mole, float run) => mole.stopped > 0f ? mole.stopped + dying : BlastAt(run);

        static float Tip(float age, float run)
        {
            if (age < warning) return (age - warning) * speed;
            float open = age - warning;
            if (open < burst)
            {
                float t = open / burst;
                return Mathf.Min(run, burstReach * t * t * (3f - 2f * t));
            }
            return Mathf.Min(run, burstReach + (open - burst) * speed);
        }

        public static MolePhase Phase(MoleData mole, float run, float age)
        {
            float moving = mole.stopped > 0f ? Mathf.Min(age, mole.stopped) : age;
            var phase = new MolePhase { tip = Tip(moving, run) };
            if (age >= EndOf(mole, run))
            {
                phase.state = MoleState.Gone;
                phase.age = age - EndOf(mole, run);
                return phase;
            }
            if (mole.stopped > 0f && age >= mole.stopped)
            {
                phase.state = MoleState.Dead;
                phase.age = age - mole.stopped;
                phase.heat = 0.3f * Mathf.Exp(-phase.age * 0.7f);
                return phase;
            }
            if (age < warning)
            {
                phase.state = MoleState.Bore;
                phase.age = Mathf.Max(0f, age);
                phase.speed = speed;
                phase.heat = 0.85f;
                return phase;
            }
            if (age < warning + burst)
            {
                phase.state = MoleState.Breach;
                phase.age = age - warning;
                phase.speed = burstReach / burst;
                phase.heat = Mathf.Lerp(1f, 0.7f, phase.age / burst);
                return phase;
            }
            float ready = OverloadAt(run);
            if (age < ready)
            {
                phase.state = MoleState.Grind;
                phase.age = age - warning - burst;
                phase.speed = speed;
                phase.heat = Mathf.Lerp(0.25f, 0.7f, Mathf.Exp(-phase.age * 0.5f));
                return phase;
            }
            phase.state = MoleState.Overload;
            phase.age = age - ready;
            phase.heat = Mathf.Lerp(0.3f, 1f, phase.age / overload);
            return phase;
        }

        public static float Buried(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated ? terrain.SurfaceHeight(spot.x, spot.z) - spot.y : 0f;
        }
    }
}
