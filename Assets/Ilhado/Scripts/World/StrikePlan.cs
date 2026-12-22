using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct StrikeData : INetworkSerializable, IEquatable<StrikeData>
    {
        public ulong caller;
        public Vector3 target;
        public float heading;
        public float altitude;
        public float time;
        public int seed;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref caller);
            serializer.SerializeValue(ref target);
            serializer.SerializeValue(ref heading);
            serializer.SerializeValue(ref altitude);
            serializer.SerializeValue(ref time);
            serializer.SerializeValue(ref seed);
        }

        public bool Equals(StrikeData other) => caller == other.caller && target == other.target && heading == other.heading && altitude == other.altitude && time == other.time && seed == other.seed;
    }

    public struct StrikeBomb
    {
        public int plane;
        public int store;
        public bool heavy;
        public float release;
        public float impact;
        public float x;
        public float z;
    }

    public static class StrikePlan
    {
        public const float radius = 15f;
        public const float maxRange = 120f;
        public const int planeCount = 3;
        public const int storesPerPlane = 6;
        public const int bombCount = planeCount * storesPerPlane;
        public const float firstImpact = 5.8f;
        public const float carpet = 1.6f;
        public const float fall = 2.5f;
        public const float planeSpeed = 105f;
        public const float lead = 218f;
        public const float runway = 640f;

        public static float passTime => firstImpact - fall + (lead + radius * 0.86f) / planeSpeed;
        public static float lastImpact => firstImpact + carpet + 0.25f;
        public static float endTime => passTime + runway / planeSpeed;

        static float Dice(int seed, int index, int salt) => WorldNoise.Hash01(index, salt, seed);

        public static Vector3 Forward(StrikeData strike) => Quaternion.Euler(0f, strike.heading, 0f) * Vector3.forward;

        public static StrikeBomb Bomb(StrikeData strike, int index)
        {
            int plane = index / storesPerPlane;
            int store = index % storesPerPlane;
            float share = store / (storesPerPlane - 1f);
            float along = plane == 0 ? Mathf.Lerp(-0.86f, 0.86f, share) : Mathf.Lerp(-0.7f, 0.7f, share);
            float side = plane == 0 ? 0f : plane == 1 ? -0.56f : 0.56f;
            bool heavy = plane == 0 && store == 2;
            float swayAlong = (Dice(strike.seed, index, 11) - 0.5f) * 0.14f;
            float swaySide = (Dice(strike.seed, index, 23) - 0.5f) * 0.2f;
            if (heavy)
            {
                along = 0f;
                swayAlong = 0f;
                swaySide = 0f;
            }
            Vector3 forward = Forward(strike);
            var right = new Vector3(forward.z, 0f, -forward.x);
            Vector3 point = strike.target + (forward * (along + swayAlong) + right * (side + swaySide)) * radius;
            float impact = firstImpact + share * carpet + (plane == 0 ? 0f : 0.12f) + Dice(strike.seed, index, 37) * 0.1f;
            return new StrikeBomb { plane = plane, store = store, heavy = heavy, release = impact - fall, impact = impact, x = point.x, z = point.z };
        }

        public static void Plane(StrikeData strike, int plane, float age, out Vector3 position, out Quaternion rotation)
        {
            Path(strike, plane, age, out position, out float bank);
            Path(strike, plane, age + 0.08f, out Vector3 ahead, out float _);
            Vector3 heading = ahead - position;
            if (heading.sqrMagnitude < 0.0001f) heading = Forward(strike);
            rotation = Quaternion.LookRotation(heading.normalized, Vector3.up) * Quaternion.Euler(0f, 0f, bank);
        }

        static void Path(StrikeData strike, int plane, float age, out Vector3 position, out float bank)
        {
            Vector3 forward = Forward(strike);
            var right = new Vector3(forward.z, 0f, -forward.x);
            float along = (age - passTime) * planeSpeed;
            float side = plane == 0 ? 0f : plane == 1 ? -23f : 23f;
            float back = plane == 0 ? 0f : -21f;
            float wave = age * 1.35f + plane * 2.1f + strike.seed % 7;
            float approach = Mathf.Clamp01((-along - 180f) / 460f);
            float leave = Mathf.Max(0f, along - 190f);
            float up = (plane == 0 ? 0f : -2.6f) + approach * approach * 34f + leave * leave * 0.00042f + Mathf.Sin(wave) * 0.45f;
            float turn = plane == 0 ? 0f : Mathf.Sign(side);
            side += turn * leave * leave * 0.00036f + Mathf.Sin(wave * 0.8f + 1f) * 0.5f;
            position = strike.target + forward * (along + back) + right * side;
            position.y = strike.altitude + up;
            bank = Mathf.Sin(wave * 0.9f) * 2.2f - turn * Mathf.Clamp(leave * 0.16f, 0f, 38f);
        }

        public static Vector3 Falling(StrikeData strike, StrikeBomb bomb, Vector3 ground, float age, out Vector3 velocity)
        {
            Plane(strike, bomb.plane, bomb.release, out Vector3 from, out Quaternion _);
            from.y -= 1.3f;
            float u = Mathf.Clamp01((age - bomb.release) / fall);
            Vector3 current = Arc(from, ground, u);
            velocity = Arc(from, ground, Mathf.Min(1.04f, u + 0.02f)) - current;
            return current;
        }

        static Vector3 Arc(Vector3 from, Vector3 to, float u)
        {
            float flat = u * (1.45f - 0.45f * u);
            return new Vector3(Mathf.LerpUnclamped(from.x, to.x, flat), Mathf.LerpUnclamped(from.y, to.y, u * u), Mathf.LerpUnclamped(from.z, to.z, flat));
        }

        public static Vector3 Ground(float x, float z, float top)
        {
            TerrainGenerator terrain = Game.terrain;
            float height = terrain != null && terrain.isGenerated ? Mathf.Max(terrain.SurfaceHeight(x, z), terrain.seaLevel) : 0f;
            var from = new Vector3(x, Mathf.Max(top, height + 4f), z);
            if (Physics.Raycast(from, Vector3.down, out RaycastHit hit, from.y - height + 2f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.point.y > height) height = hit.point.y;
            return new Vector3(x, height, z);
        }

        public static float ChooseHeading(Vector3 from, Vector3 target, int seed, out float altitude)
        {
            Vector3 flat = target - from;
            float direct = flat.x * flat.x + flat.z * flat.z > 4f ? Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg : Dice(seed, 1, 5) * 360f;
            float tilt = Dice(seed, 2, 5) < 0.5f ? -1f : 1f;
            float best = float.MaxValue;
            float chosen = direct;
            altitude = target.y + 62f;
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 9; i++)
            {
                float turn = (18f + i / 2 * 27f) * (i % 2 == 0 ? tilt : -tilt);
                float heading = direct + turn;
                Vector3 forward = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
                float highest = target.y;
                for (float s = -330f; terrain != null && terrain.isGenerated && s <= 330f; s += 22f)
                {
                    Vector3 spot = target + forward * s;
                    highest = Mathf.Max(highest, terrain.GetHeight(spot.x, spot.z));
                }
                float level = Mathf.Clamp(highest + 30f, target.y + 62f, target.y + 130f);
                float cost = level + Mathf.Abs(turn) * 0.12f;
                if (cost >= best) continue;
                best = cost;
                chosen = heading;
                altitude = level;
            }
            return Mathf.Repeat(chosen, 360f);
        }

        public static string Blocked(Vector3 target) => Blocked(target, radius, "Perto demais do comerciante: os pilotos se recusam");

        public static string Blocked(Vector3 target, float size, string refusal)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return "Aguarde o mapa carregar";
            float half = terrain.mapWorldSize * 0.5f - size;
            if (Mathf.Abs(target.x) > half || Mathf.Abs(target.z) > half) return "Fora do mapa";
            if (Game.pois != null && Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader))
            {
                float dx = trader.position.x - target.x;
                float dz = trader.position.z - target.z;
                float keep = Game.pois.safeZoneRadius + size + 4f;
                if (dx * dx + dz * dz < keep * keep) return refusal;
            }
            return null;
        }
    }
}
