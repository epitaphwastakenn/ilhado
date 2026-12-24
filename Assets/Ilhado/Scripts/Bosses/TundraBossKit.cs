using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class TundraBossKit
    {
        public const float soundRange = 170f;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        public static Vector3 Planar(Vector3 vector) => new Vector3(vector.x, 0f, vector.z);

        public static float PlanarDistance(Vector3 a, Vector3 b) => BossBase.PlanarDistance(a, b);

        public static Vector3 PlanarDirection(Vector3 from, Vector3 to, Vector3 fallback)
        {
            Vector3 delta = Planar(to - from);
            if (delta.sqrMagnitude > 0.0001f) return delta.normalized;
            Vector3 flat = Planar(fallback);
            return flat.sqrMagnitude > 0.0001f ? flat.normalized : Vector3.forward;
        }

        public static Vector3 Rotate(Vector3 direction, float degrees) => Quaternion.Euler(0f, degrees, 0f) * direction;

        public static Vector3 Bounded(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated ? terrain.ClampToBounds(position) : position;
        }

        public static Vector3 Predict(PlayerAgent player, float seconds, float maxLead)
        {
            if (player == null) return Vector3.zero;
            Vector3 position = player.transform.position;
            if (player.motor == null) return position;
            return position + Vector3.ClampMagnitude(Planar(player.motor.velocity) * seconds, maxLead);
        }

        public static void CollectPlayers(Vector3 center, float range, List<PlayerAgent> results)
        {
            results.Clear();
            float limit = range * range;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || !player.isAlive) continue;
                if (player.vitals != null && (player.vitals.godMode || player.vitals.isProtected)) continue;
                if (Game.pois != null && Game.pois.IsSafeZone(player.transform.position)) continue;
                if (Planar(player.transform.position - center).sqrMagnitude <= limit) results.Add(player);
            }
        }

        public static bool InCone(Vector3 origin, Vector3 direction, float angle, float range, Vector3 point)
        {
            Vector3 offset = Planar(point - origin);
            float distance = offset.magnitude;
            if (distance > range) return false;
            if (distance < 1.5f) return true;
            return Vector3.Angle(Planar(direction), offset) <= angle * 0.5f;
        }

        public static float SegmentDistance(Vector3 point, Vector3 from, Vector3 to)
        {
            Vector3 segment = Planar(to - from);
            Vector3 offset = Planar(point - from);
            float lengthSquared = segment.sqrMagnitude;
            float t = lengthSquared > 0.0001f ? Mathf.Clamp01(Vector3.Dot(offset, segment) / lengthSquared) : 0f;
            return (offset - segment * t).magnitude;
        }

        public static void Knock(PlayerAgent player, Vector3 impulse)
        {
            if (player == null || player.motor == null || !player.isAlive) return;
            player.motor.ServerKnock(impulse);
        }

        public static void Slow(PlayerAgent player, float percent, float seconds)
        {
            if (player == null || player.vitals == null || !player.isAlive) return;
            player.vitals.ApplySlow(Mathf.Min(percent, BossBase.slowCap), seconds);
        }

        public static float Dip(float degrees, float leg) => leg * (1f - Mathf.Cos(degrees * Mathf.Deg2Rad));

        public static float Blend(float sharpness, float dt) => 1f - Mathf.Exp(-sharpness * dt);

        public static void Pose(Transform part, Vector3 euler, float blend)
        {
            if (part == null) return;
            part.localRotation = Quaternion.Slerp(part.localRotation, Quaternion.Euler(euler), blend);
        }

        public static void Sound(SfxId id, Vector3 position, float volume, float pitch) => BossFx.Sound(id, position, volume, pitch, soundRange);

        public static void Glow(Renderer[] renderers, MaterialPropertyBlock block, Color emission)
        {
            if (renderers == null || block == null || !BossFx.canRender) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null) continue;
                renderer.GetPropertyBlock(block);
                block.SetColor(emissionId, emission);
                renderer.SetPropertyBlock(block);
            }
        }

        public static void Tint(Renderer renderer, MaterialPropertyBlock block, Color color)
        {
            if (renderer == null || block == null || !BossFx.canRender) return;
            renderer.GetPropertyBlock(block);
            block.SetColor(baseColorId, color);
            renderer.SetPropertyBlock(block);
        }
    }
}
