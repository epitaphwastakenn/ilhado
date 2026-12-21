using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class DesertBossKit
    {
        public static float GroundHeight(float x, float z, float fallback)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return fallback;
            return Mathf.Max(terrain.GetHeight(x, z), terrain.seaLevel);
        }

        public static Vector3 Ground(Vector3 point)
        {
            float floor = GroundHeight(point.x, point.z, point.y);
            if (BossWorld.TryElevated(point, 1.6f, floor, out float raised)) floor = raised;
            return new Vector3(point.x, floor, point.z);
        }

        public static Vector3 Planar(Vector3 vector) => new Vector3(vector.x, 0f, vector.z);

        public static Vector3 PlanarDirection(Vector3 from, Vector3 to, Vector3 fallback)
        {
            Vector3 delta = Planar(to - from);
            if (delta.sqrMagnitude > 0.0001f) return delta.normalized;
            Vector3 flat = Planar(fallback);
            return flat.sqrMagnitude > 0.0001f ? flat.normalized : Vector3.forward;
        }

        public static Vector3 Rotate(Vector3 direction, float degrees) => Quaternion.Euler(0f, degrees, 0f) * direction;

        public static Vector3 Predict(PlayerAgent player, float seconds, float maxLead)
        {
            if (player == null) return Vector3.zero;
            Vector3 position = player.transform.position;
            if (player.motor == null) return Ground(position);
            Vector3 lead = Vector3.ClampMagnitude(Planar(player.motor.velocity) * seconds, maxLead);
            return Ground(position + lead);
        }

        public static void CollectPlayers(Vector3 center, float range, List<PlayerAgent> results)
        {
            results.Clear();
            float limit = range * range;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive) continue;
                if (player.vitals != null && (player.vitals.godMode || player.vitals.isProtected)) continue;
                if (Game.pois != null && Game.pois.IsSafeZone(player.transform.position)) continue;
                if (Planar(player.transform.position - center).sqrMagnitude <= limit) results.Add(player);
            }
        }

        public static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * b + t * t * c;
        }

        public static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        public static float Pulse(float t, float rise, float fall)
        {
            if (t <= 0f) return 0f;
            if (t < rise) return t / Mathf.Max(0.0001f, rise);
            return Mathf.Clamp01(1f - (t - rise) / Mathf.Max(0.0001f, fall));
        }

        public static bool canRender => SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;

        public static Vector2 ChainDirection(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
        }

        public static Vector2 ChainTip(float[] angles, float[] lengths, Vector2 origin, Vector2 tip, Vector2[] points)
        {
            Vector2 point = origin;
            int count = Mathf.Min(angles.Length, lengths.Length);
            for (int i = 0; i < count; i++)
            {
                points[i] = point;
                point += ChainDirection(angles[i]) * lengths[i];
            }
            points[count] = point;
            if (count == 0) return point;
            return point + ChainDirection(angles[count - 1] + tip.y) * tip.x;
        }

        public static void SolveChain(float[] angles, float[] lengths, Vector2 origin, Vector2 goal, Vector2 tip, Vector2 bendLimits)
        {
            int count = Mathf.Min(angles.Length, lengths.Length);
            if (count == 0) return;
            var points = new Vector2[count + 1];
            for (int iteration = 0; iteration < 16; iteration++)
            {
                for (int joint = count - 1; joint >= 0; joint--)
                {
                    Vector2 end = ChainTip(angles, lengths, origin, tip, points);
                    Vector2 toEnd = end - points[joint];
                    Vector2 toGoal = goal - points[joint];
                    if (toEnd.sqrMagnitude < 0.0001f || toGoal.sqrMagnitude < 0.0001f) continue;
                    float delta = -Vector2.SignedAngle(toEnd, toGoal);
                    float previous = joint > 0 ? angles[joint - 1] : 0f;
                    float wanted = angles[joint] + delta;
                    float relative = joint > 0 ? Mathf.Clamp(wanted - previous, bendLimits.x, bendLimits.y) : Mathf.Clamp(wanted, -75f, 75f);
                    float applied = (joint > 0 ? previous + relative : relative) - angles[joint];
                    for (int k = joint; k < count; k++) angles[k] += applied;
                }
                if ((ChainTip(angles, lengths, origin, tip, points) - goal).sqrMagnitude < 0.04f) return;
            }
        }

        public static void ApplyChain(Transform[] joints, float[] angles)
        {
            int count = Mathf.Min(joints.Length, angles.Length);
            for (int i = 0; i < count; i++)
            {
                if (joints[i] == null) continue;
                float relative = i == 0 ? angles[0] : angles[i] - angles[i - 1];
                joints[i].localRotation = Quaternion.Euler(relative, 0f, 0f);
            }
        }

    }
}
