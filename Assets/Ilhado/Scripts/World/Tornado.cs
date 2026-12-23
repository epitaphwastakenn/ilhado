using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Tornado
    {
        public const float core = 19f;
        public const float reach = 88f;
        public const float ceiling = 34f;
        public const float carrySeconds = 3.4f;
        public const float roofReach = 14f;
        const float wallReach = 9f;
        const int wallRays = 8;

        public static bool isLive;
        public static Vector3 foot;
        public static Vector3 velocity;
        public static Vector2 lean;
        public static float grow;
        public static float rope;
        public static float power;
        public static float force;
        public static float time;
        public static float phase;
        public static bool wet;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            isLive = false;
            foot = Vector3.zero;
            velocity = Vector3.zero;
            lean = Vector2.zero;
            grow = 0f;
            rope = 0f;
            power = 0f;
            force = 0f;
            time = 0f;
            phase = 0f;
            wet = false;
        }

        public static float Radius(float rise)
        {
            float k = Mathf.Clamp01(rise / TornadoPlan.height);
            float body = 15f + 16f * k + 74f * k * k;
            float thin = Mathf.Lerp(1f, 0.26f, rope * (1f - WeatherPlan.Smooth((k - 0.45f) / 0.45f)));
            float flare = Mathf.Clamp01((k - 0.58f) / 0.42f);
            return body * thin + 225f * flare * flare * (0.55f + 0.45f * flare);
        }

        public static Vector2 Axis(float rise)
        {
            float k = Mathf.Clamp01(rise / TornadoPlan.height);
            float sway = swayWidth * WeatherPlan.Smooth(k / 0.3f) * (1f - 0.55f * WeatherPlan.Smooth((k - 0.7f) / 0.3f)) * (1f + 1.6f * rope);
            return lean * (k * k) + new Vector2(Mathf.Sin(k * 5.6f - time * 0.52f + phase), Mathf.Sin(k * 4.3f - time * 0.41f + phase * 1.7f)) * sway;
        }

        public const float swayWidth = 9f;

        public static Vector3 Middle(float rise)
        {
            Vector2 bend = Axis(rise);
            return new Vector3(foot.x + bend.x, foot.y + rise, foot.z + bend.y);
        }

        public static float Distance(Vector3 position) => new Vector2(position.x - foot.x, position.z - foot.z).magnitude;

        public static bool Near(Vector3 position, float range) => isLive && force > 0.02f && (position.x - foot.x) * (position.x - foot.x) + (position.z - foot.z) * (position.z - foot.z) < range * range;

        public static float Grip(Vector3 position)
        {
            if (!Near(position, reach)) return 0f;
            float rise = position.y - foot.y;
            if (rise < -14f || rise > 120f) return 0f;
            Vector3 middle = Middle(Mathf.Max(0f, rise));
            float gap = new Vector2(position.x - middle.x, position.z - middle.z).magnitude;
            float near = 1f - Mathf.Clamp01((gap - core) / (reach - core));
            return near * near * force * Mathf.Clamp01(1.6f - rise / 90f);
        }

        public static void Compass(Vector3 position, out Vector3 inward, out Vector3 around, out float gap)
        {
            Vector3 middle = Middle(Mathf.Max(0f, position.y - foot.y));
            var offset = new Vector3(middle.x - position.x, 0f, middle.z - position.z);
            gap = Mathf.Max(0.05f, offset.magnitude);
            inward = offset / gap;
            around = new Vector3(-inward.z, 0f, inward.x);
        }

        public static Vector3 Carry(Vector3 position, float age, float hold, float spread)
        {
            Compass(position, out Vector3 inward, out Vector3 around, out float gap);
            float rise = position.y - foot.y;
            if (age < hold)
            {
                float top = Mathf.Lerp(ceiling * 0.55f, ceiling, spread);
                float seat = core * Mathf.Lerp(0.75f, 1.1f, spread);
                float lift = Mathf.Clamp((top - rise) * 0.9f, -4f, 13f);
                return around * 17f + inward * Mathf.Clamp((gap - seat) * 1.6f, -9f, 12f) + Vector3.up * lift + velocity;
            }
            return around * Mathf.Lerp(12f, 17f, spread) - inward * Mathf.Lerp(9f, 13f, spread) + Vector3.up * 5f;
        }

        public static float Exposure(Vector3 feet)
        {
            if (DamageSystem.UnderRock(feet)) return 0f;
            Vector3 eye = feet + Vector3.up * 0.9f;
            if (!Physics.Raycast(eye, Vector3.up, out RaycastHit roof, roofReach, Layers.groundMask, QueryTriggerInteraction.Ignore)) return 1f;
            int walls = 0;
            int planks = 0;
            for (int i = 0; i < wallRays; i++)
            {
                Vector3 way = Quaternion.Euler(-6f, i * 45f + 11f, 0f) * Vector3.forward;
                if (!Physics.Raycast(eye, way, out RaycastHit wall, wallReach, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                walls++;
                if (IsWeak(wall.collider)) planks++;
            }
            if (walls < 5) return 1f;
            return planks > 2 || IsWeak(roof.collider) ? 0.3f : 0f;
        }

        static bool IsWeak(Collider surface)
        {
            if (surface == null) return false;
            var piece = surface.GetComponentInParent<StructurePiece>();
            return piece != null && piece.tier == BuildTier.Wood && piece.kind != PieceKind.Placeable;
        }
    }
}
