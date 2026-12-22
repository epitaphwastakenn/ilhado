using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct OrbitalData : INetworkSerializable, IEquatable<OrbitalData>
    {
        public ulong caller;
        public Vector3 target;
        public float time;
        public int seed;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref caller);
            serializer.SerializeValue(ref target);
            serializer.SerializeValue(ref time);
            serializer.SerializeValue(ref seed);
        }

        public bool Equals(OrbitalData other) => caller == other.caller && target == other.target && time == other.time && seed == other.seed;
    }

    public static class OrbitalPlan
    {
        public const float radius = 10f;
        public const float maxRange = StrikePlan.maxRange;
        public const float ignite = 6.4f;
        public const float burn = 7.2f;
        public const float hold = 0.8f;
        public const float stop = ignite + burn;
        public const float drop = 0.13f;
        public const float hush = 0.42f;
        public const float dying = 0.62f;
        public const float sweep = 7f;
        public const float turns = 2.15f;
        public const float beamRadius = 2.6f;
        public const float busyTime = stop + 5f;
        public const float clearTime = 15f;
        public const float endTime = 92f;
        public const float soundSpeed = 340f;
        public const float cloudHeight = 420f;

        static float Dice(int seed, int salt) => WorldNoise.Hash01(salt, 71, seed);

        static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        public static float Sweep01(float age) => Mathf.Clamp01((age - ignite - hold) / (burn - hold));

        public static float SpiralRadius(float age)
        {
            float u = Sweep01(age);
            return sweep * Mathf.Lerp(u * 1.6f, Mathf.Sqrt(u), Smooth(0f, 0.3f, u));
        }

        public static Vector3 Beam(OrbitalData strike, float age)
        {
            float reach = SpiralRadius(age);
            float side = Dice(strike.seed, 5) < 0.5f ? -1f : 1f;
            float angle = Dice(strike.seed, 9) * Mathf.PI * 2f + side * reach / sweep * turns * Mathf.PI * 2f;
            return strike.target + new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
        }

        public static float Gloom(float age) => Smooth(0.25f, ignite * 0.86f, age) * (1f - Smooth(stop + 1f, stop + clearTime, age));

        public static float Hush(float age) => age < ignite ? Smooth(ignite - hush - 0.16f, ignite - hush, age) : 0f;

        public static float Blaze(float age, int seed)
        {
            if (age < ignite || age > stop + dying) return 0f;
            float t = age - ignite;
            float surge = 1f + 2.6f * Mathf.Exp(-t * 5.2f);
            float flicker = 0.92f + 0.16f * Mathf.PerlinNoise(t * 19f, seed % 97 + 0.37f);
            return surge * flicker * (1f - Smooth(stop, stop + dying, age));
        }

        public static float Width(float age)
        {
            float t = age - ignite;
            if (t < 0f) return 0.45f;
            float punch = 1f + 0.75f * Mathf.Exp(-t * 6f) - 0.18f * Mathf.Exp(-Mathf.Abs(t - 0.45f) * 9f);
            return punch * Mathf.Lerp(1f, 0.1f, Smooth(stop - 0.08f, stop + dying * 0.8f, age));
        }

        public static float Heat(float age)
        {
            if (age < ignite) return 0f;
            if (age <= stop) return Smooth(ignite, ignite + 0.35f, age);
            return Mathf.Exp(-(age - stop) / 21f) * (1f - Smooth(endTime - 16f, endTime - 6f, age));
        }

        public static float Pool(float age)
        {
            if (age < ignite) return 0f;
            float open = 3.4f * Smooth(ignite - 0.02f, ignite + 0.5f, age);
            return open + SpiralRadius(age) * 0.86f;
        }

        public static string Blocked(Vector3 target) => StrikePlan.Blocked(target, radius, "Perto demais do comerciante: o satélite não trava a mira");
    }
}
