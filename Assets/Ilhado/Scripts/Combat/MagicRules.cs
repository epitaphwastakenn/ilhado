using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum MagicKind : byte
    {
        None,
        Lume,
        Fall,
        Void,
        Quarrel,
        Shard
    }

    public struct MagicCast : INetworkSerializable
    {
        public MagicKind kind;
        public byte power;
        public Vector3 origin;
        public Vector3 direction;
        public Vector3 target;
        public int seed;
        public double time;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref kind);
            serializer.SerializeValue(ref power);
            serializer.SerializeValue(ref origin);
            serializer.SerializeValue(ref direction);
            serializer.SerializeValue(ref target);
            serializer.SerializeValue(ref seed);
            serializer.SerializeValue(ref time);
        }
    }

    public struct MagicState
    {
        public float energy;
        public float power;
        public int orbs;
        public float castAge;
        public int castPower;
        public bool view;
        public bool dry;
    }

    public static class MagicRules
    {
        public const int maxOrbs = 3;
        public const float orbFirst = 0.34f;
        public const float orbNext = 0.27f;
        public const float orbFan = 17f;
        public const float bendTap = 80f;
        public const float bendHeld = 260f;
        public const float bendDelay = 0.05f;
        public const float preyCone = 5.5f;

        public const float fallGesture = 0.16f;
        public const float fallSeconds = 1.05f;
        public const float fallRise = 0.46f;
        public const float fallHeight = 34f;
        public const float fallCeiling = 62f;
        public const float fallStep = 0.7f;

        public const float voidGather = 0.36f;
        public const float voidFlight = 1.35f;
        public const float voidSeconds = 1.55f;
        public const float voidReach = 6.5f;
        public const float voidPull = 7.5f;
        public const float voidTick = 0.25f;
        public const float voidBite = 5f;

        public const float quarrelFuse = 0.62f;
        public const float loudness = 0.45f;

        public static float OrbTime(int orbs) => orbs <= 0 ? 0f : orbFirst + orbNext * (orbs - 1);

        public static int OrbsAt(float held) => held < orbFirst ? 0 : Mathf.Min(maxOrbs, 1 + Mathf.FloorToInt((held - orbFirst) / orbNext));

        static float Bonus(PlayerStats stats, StatId stat) => stats != null ? Mathf.Max(0.1f, stats.Multiplier(stat)) : 1f;

        public static float Pace(PlayerStats stats) => Bonus(stats, StatId.MagicRegenPercent);

        public static float Might(PlayerStats stats) => stats != null ? Mathf.Max(0f, 1f + (stats.Get(StatId.DamagePercent) + stats.Get(StatId.MagicDamagePercent)) / 100f) : 1f;

        public static float CastCost(WeaponDefinition weapon, PlayerStats stats) => weapon.energyCost.x / Bonus(stats, StatId.MagicEnergyPercent);

        public static float OrbCost(WeaponDefinition weapon, PlayerStats stats) => weapon.energyCost.y / Bonus(stats, StatId.MagicEnergyPercent);

        public static float CostOf(WeaponDefinition weapon, int power, PlayerStats stats) => weapon.magic == MagicKind.Lume && power > 0 ? OrbCost(weapon, stats) * power : CastCost(weapon, stats);

        public static int CastsIn(WeaponDefinition weapon, float energy, PlayerStats stats) => Mathf.FloorToInt((energy + 0.0005f) / Mathf.Max(0.005f, CastCost(weapon, stats)));

        public static float RestOf(WeaponDefinition weapon, float pace) => weapon.energyRest / (1f + (pace - 1f) * 0.5f);

        public static Vector3 Fan(Vector3 forward, int index, int count, int seed, float distance)
        {
            if (count <= 1) return forward;
            ShotPattern.Basis(forward, out Vector3 right, out Vector3 up);
            float turn = (index / (float)count + ShotPattern.Hash01(seed, 5)) * Mathf.PI * 2f;
            float lean = Mathf.Lerp(orbFan * 0.3f, orbFan, Mathf.InverseLerp(4f, 20f, distance)) * Mathf.Lerp(0.8f, 1.15f, ShotPattern.Hash01(seed, 11 + index)) * Mathf.Deg2Rad;
            Vector3 aside = right * Mathf.Cos(turn) + up * Mathf.Abs(Mathf.Sin(turn)) * (index == 0 ? 1f : Mathf.Sign(Mathf.Sin(turn)) * 0.6f);
            return (forward * Mathf.Cos(lean) + aside.normalized * Mathf.Sin(lean)).normalized;
        }
    }

    public sealed class MagicEnergy
    {
        readonly float[] levels = new float[Enum.GetValues(typeof(MagicKind)).Length];
        readonly float[] stamps = new float[Enum.GetValues(typeof(MagicKind)).Length];
        readonly float[] rates = new float[Enum.GetValues(typeof(MagicKind)).Length];

        float pace = 1f;

        public MagicEnergy() => Fill();

        public void Fill()
        {
            for (int i = 0; i < levels.Length; i++)
            {
                levels[i] = 1f;
                stamps[i] = -100f;
            }
        }

        public void Pace(float wanted)
        {
            if (Mathf.Approximately(pace, wanted)) return;
            for (int i = 0; i < levels.Length; i++) Settle(i);
            pace = wanted;
        }

        public float Level(WeaponDefinition weapon)
        {
            int slot = (int)weapon.magic;
            rates[slot] = weapon.energyRate;
            return Settle(slot);
        }

        float Settle(int slot)
        {
            float now = Time.time;
            float since = now - stamps[slot];
            if (since <= 0f) return levels[slot];
            levels[slot] = Mathf.Min(1f, levels[slot] + since * rates[slot] * pace);
            stamps[slot] = now;
            return levels[slot];
        }

        public bool Spend(WeaponDefinition weapon, float cost, float slack)
        {
            float level = Level(weapon);
            if (level + slack < cost) return false;
            int slot = (int)weapon.magic;
            levels[slot] = Mathf.Max(0f, level - cost);
            stamps[slot] = Time.time + MagicRules.RestOf(weapon, pace);
            return true;
        }

        public void Drain(WeaponDefinition weapon, float level)
        {
            levels[(int)weapon.magic] = Mathf.Clamp01(level);
            stamps[(int)weapon.magic] = Time.time;
        }
    }
}
