using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct SupplyData : INetworkSerializable, IEquatable<SupplyData>
    {
        public int seed;
        public byte origin;
        public bool called;
        public Vector3 target;
        public float heading;
        public float altitude;
        public float time;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref seed);
            serializer.SerializeValue(ref origin);
            serializer.SerializeValue(ref called);
            serializer.SerializeValue(ref target);
            serializer.SerializeValue(ref heading);
            serializer.SerializeValue(ref altitude);
            serializer.SerializeValue(ref time);
        }

        public bool Equals(SupplyData other) => seed == other.seed && origin == other.origin && called == other.called && target == other.target && heading == other.heading && altitude == other.altitude && time == other.time;
    }

    public static class SupplyPlan
    {
        public const float intervalDays = 2.5f;
        public const float lifeDays = 1f;
        public const float warn = 40f;
        public const float calledAge = 14f;
        public const float descent = 25f;
        public const float land = warn + descent;
        public const float endTime = land + 9f;
        public const float lockSeconds = 75f;
        public const float planeSpeed = 58f;
        public const float approach = 18f;
        public const float leave = 19f;
        public const float carry = 40f;
        public const float swing = 9.4f;
        const float free = 1.7f;
        const float plunge = 11f;

        public static Vector3 Forward(SupplyData drop) => Quaternion.Euler(0f, drop.heading, 0f) * Vector3.forward;

        static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        static Vector3 Path(SupplyData drop, float t)
        {
            Vector3 forward = Forward(drop);
            var right = new Vector3(forward.z, 0f, -forward.x);
            float side = drop.seed % 2 == 0 ? 1f : -1f;
            float away = Mathf.Max(0f, t - 3f);
            Vector3 point = drop.target + forward * (t * planeSpeed - carry) + right * (Mathf.Sin(t * 0.5f) * 0.8f + side * away * away * 0.55f);
            float before = Mathf.Clamp01((-t - 4f) / (approach - 4f));
            point.y = drop.altitude + before * before * 42f + away * away * 0.28f + Mathf.Sin(t * 1.1f) * 0.5f;
            return point;
        }

        public static void Plane(SupplyData drop, float age, out Vector3 position, out Quaternion rotation)
        {
            float t = age - warn;
            position = Path(drop, t);
            Vector3 ahead = Path(drop, t + 0.1f) - position;
            float side = drop.seed % 2 == 0 ? 1f : -1f;
            float bank = Mathf.Sin(t * 0.9f) * 1.6f - side * Mathf.Clamp((t - 3f) * 4f, 0f, 24f);
            rotation = Quaternion.LookRotation(ahead.normalized, Vector3.up) * Quaternion.Euler(0f, 0f, bank);
        }

        public static float Ramp(float age) => Smooth(warn - 6f, warn - 2.4f, age) * (1f - Smooth(warn + 3f, warn + 7f, age));

        public static float Chute(float age) => Smooth(warn + free - 0.6f, warn + free + 0.9f, age);

        public static float RestYaw(SupplyData drop) => Mathf.Repeat(drop.heading + drop.seed % 360, 360f);

        public static void Parcel(SupplyData drop, Quaternion rest, bool cavern, float age, out Vector3 position, out Quaternion rotation)
        {
            float t = Mathf.Clamp(age - warn, 0f, descent);
            float left = descent - t;
            float whole = Mathf.Max(4f, drop.altitude - 1.4f - drop.target.y);
            float quick = Mathf.Min(plunge, whole * 0.3f);
            float fallen;
            if (t < free) fallen = quick * (t / free) * (t / free);
            else
            {
                float slow = (whole - quick - 2.5f) / (descent - free);
                fallen = quick + 2.5f * (1f - Mathf.Exp(-(t - free) / 0.35f)) + slow * (t - free);
            }
            fallen = Mathf.Lerp(fallen, whole, Smooth(descent - 0.6f, descent, t));
            Vector3 forward = Forward(drop);
            float calm = Mathf.Clamp01(left / 2f);
            float swayAlong = ((cavern ? 7f : 24f) * Mathf.Exp(-t / 7f) * Mathf.Sin(t * 1.7f) + 3.2f * Mathf.Sin(t * 1.15f + drop.seed % 7)) * calm;
            float swaySide = (3.6f * Mathf.Sin(t * 0.83f + drop.seed % 5) + (cavern ? 4f : 8f) * Mathf.Exp(-t / 6f) * Mathf.Sin(t * 1.3f)) * calm;
            var right = new Vector3(forward.z, 0f, -forward.x);
            Quaternion sway = Quaternion.AngleAxis(-swayAlong, right) * Quaternion.AngleAxis(swaySide, forward);
            Vector3 hang = drop.target + Vector3.up * (whole - fallen + swing);
            if (!cavern) hang -= forward * (carry * Mathf.Exp(-t / 1.2f) * Mathf.Clamp01(left / 6f));
            position = hang - sway * Vector3.up * swing;
            float spin = left * 7f * (drop.seed % 2 == 0 ? 1f : -1f);
            Quaternion upright = sway * Quaternion.Euler(0f, RestYaw(drop) + spin, 0f);
            rotation = Quaternion.Slerp(upright, rest, Smooth(descent - 0.35f, descent, t));
        }

        public static float ChooseHeading(Vector3 target, int seed, out float altitude)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.hasCeiling)
            {
                altitude = terrain.CeilingAt(target.x, target.z);
                return WorldNoise.Hash01(1, 83, seed) * 360f;
            }
            float first = WorldNoise.Hash01(2, 83, seed) * 360f;
            float best = float.MaxValue;
            float chosen = first;
            altitude = target.y + 80f;
            for (int i = 0; i < 8; i++)
            {
                float heading = first + i * 45f;
                Vector3 forward = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
                float highest = target.y;
                for (float s = -420f; terrain != null && terrain.isGenerated && s <= 320f; s += 20f)
                {
                    Vector3 spot = target + forward * s;
                    highest = Mathf.Max(highest, terrain.GetHeight(spot.x, spot.z));
                }
                float level = Mathf.Clamp(highest + 34f, target.y + 80f, target.y + 140f);
                if (level >= best) continue;
                best = level;
                chosen = heading;
                altitude = level;
            }
            return Mathf.Repeat(chosen, 360f);
        }
    }
}
