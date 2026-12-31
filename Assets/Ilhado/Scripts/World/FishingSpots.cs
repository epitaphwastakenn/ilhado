using UnityEngine;

namespace Ilhado
{
    public static class FishingSpots
    {
        public const float nearest = 4.5f;
        public const float farthest = 18f;
        public const float shallowest = 0.7f;
        const float step = 1.5f;

        public static float DepthAt(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || AirPockets.IsDry(spot)) return 0f;
            return Mathf.Max(0f, terrain.WaterLevelAt(spot.x, spot.z) - terrain.GetHeight(spot.x, spot.z));
        }

        public static bool Find(PlayerAgent player, out Vector3 spot, out string refused)
        {
            spot = default;
            refused = null;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || !WaterSurface.isReady) return false;
            Ray aim = player.AimRay();
            Vector3 feet = player.transform.position;
            float level = terrain.seaLevel;
            if (feet.y < level - 1.6f) return false;
            Vector3 ahead = aim.direction;
            ahead.y = 0f;
            if (ahead.sqrMagnitude < 0.0004f) return false;
            ahead.Normalize();
            float far = 13f;
            if (aim.direction.y < -0.02f) far = (aim.origin.y - level) / -aim.direction.y * new Vector2(aim.direction.x, aim.direction.z).magnitude;
            far = Mathf.Clamp(far, nearest, farthest);
            bool found = false;
            for (float reach = far; reach <= farthest + 0.01f; reach += step)
            {
                spot = feet + ahead * reach;
                spot.y = level;
                if (DepthAt(spot) < shallowest) continue;
                found = true;
                break;
            }
            for (float reach = far - step; !found && reach >= nearest; reach -= step)
            {
                spot = feet + ahead * reach;
                spot.y = level;
                found = DepthAt(spot) >= shallowest;
            }
            if (!found) return false;
            if (player.motor != null && player.motor.isSwimming) refused = "Saia da água para pescar";
            else if (!Clear(aim.origin, spot)) refused = "Tem alguma coisa no caminho da linha";
            return true;
        }

        public static bool Clear(Vector3 from, Vector3 spot)
        {
            Vector3 before = from;
            for (int i = 1; i <= 5; i++)
            {
                Vector3 next = Arc(from, spot, i / 5f);
                if (i == 5) next += Vector3.up * 0.12f;
                if (Physics.Linecast(before, next, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
                before = next;
            }
            return true;
        }

        public static Vector3 Arc(Vector3 from, Vector3 to, float t)
        {
            float rise = Mathf.Clamp(Vector3.Distance(from, to) * 0.16f, 0.6f, 2.6f);
            return Vector3.Lerp(from, to, t) + Vector3.up * (4f * rise * t * (1f - t));
        }
    }
}
