using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class SeaRoom
    {
        public static bool isReady => WaterSurface.isReady && Game.terrain != null && Game.terrain.isGenerated;

        public static float Floor(float x, float z) => Game.terrain.GetHeight(x, z);

        public static float Level(float x, float z) => Game.terrain.WaterLevelAt(x, z);

        public static float Depth(Vector3 position) => Level(position.x, position.z) - Floor(position.x, position.z);

        public static float Depth(float x, float z) => Level(x, z) - Floor(x, z);

        public static float Top(Vector3 position) => WaterSurface.isReady ? WaterSurface.HeightAt(position.x, position.z) : position.y - 1f;

        public static bool IsSea(Vector3 position)
        {
            float edge = Reach() - 12f;
            return position.x * position.x + position.z * position.z < edge * edge && WaterSurface.map.Sample(position.x, position.z).shore > 0f && !AirPockets.IsDry(new Vector3(position.x, Level(position.x, position.z) - 0.5f, position.z));
        }

        public static float Reach() => SeaMap.limit;

        public static bool Wet(Vector3 position, float column) => Depth(position) > column;

        public static bool FindWater(Vector3 around, float near, float far, float column, float deepest, out Vector3 spot)
        {
            spot = around;
            for (int i = 0; i < 14; i++)
            {
                float angle = Random.value * Mathf.PI * 2f;
                float distance = Mathf.Lerp(near, far, Random.value);
                var point = new Vector3(around.x + Mathf.Cos(angle) * distance, 0f, around.z + Mathf.Sin(angle) * distance);
                float depth = Depth(point);
                if (depth < column || depth > deepest || !IsSea(point)) continue;
                spot = point;
                return true;
            }
            return false;
        }

        public static bool FindEntry(Vector3 from, float far, float column, out Vector3 wet)
        {
            wet = from;
            float best = float.MaxValue;
            for (int i = 0; i < 16; i++)
            {
                float angle = (i + Random.value) * Mathf.PI / 8f;
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float before = Floor(from.x, from.z);
                for (float d = 1.5f; d < far && d < best; d += 1.5f)
                {
                    Vector3 point = from + way * d;
                    float ground = Floor(point.x, point.z);
                    if (Mathf.Abs(ground - before) > 1.9f && ground > Level(point.x, point.z) - 0.5f) break;
                    before = ground;
                    if (Level(point.x, point.z) - ground < column || !IsSea(point)) continue;
                    best = d;
                    wet = point;
                    break;
                }
            }
            return best < float.MaxValue;
        }

        public static bool FindShore(Vector3 from, float far, out Vector3 wet, out Vector3 dry)
        {
            wet = dry = from;
            float best = float.MaxValue;
            for (int i = 0; i < 16; i++)
            {
                float angle = (i + Random.value) * Mathf.PI / 8f;
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                for (float d = 4f; d < far && d < best; d += 3f)
                {
                    Vector3 point = from + way * d;
                    float ground = Floor(point.x, point.z);
                    float level = Level(point.x, point.z);
                    if (ground < level + 0.2f) continue;
                    Vector3 up = point + way * 7f;
                    float rise = Floor(up.x, up.z) - ground;
                    if (rise < -0.3f || rise > 2.4f || WaterSurface.map.Sample(point.x, point.z).beach < 0.35f || Game.terrain.PaintAt(up.x, up.z) != GroundStyle.None) break;
                    if (!Smooth(point - way * 5f, up)) break;
                    best = d;
                    wet = point - way * 5f;
                    dry = up;
                    break;
                }
            }
            return best < float.MaxValue;
        }

        static bool Smooth(Vector3 low, Vector3 high)
        {
            float before = Floor(low.x, low.z);
            for (int i = 1; i <= 8; i++)
            {
                Vector3 point = Vector3.Lerp(low, high, i / 8f);
                float ground = Floor(point.x, point.z);
                if (ground < before - 0.12f || ground > before + 1.2f) return false;
                before = ground;
            }
            low.y = Floor(low.x, low.z) + 0.7f;
            high.y = Floor(high.x, high.z) + 0.7f;
            Vector3 middle = (low + high) * 0.5f;
            middle.y = Mathf.Max(middle.y, Floor(middle.x, middle.z) + 0.7f);
            return !Physics.Linecast(low, middle, Layers.groundMask, QueryTriggerInteraction.Ignore) && !Physics.Linecast(middle, high, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        public static bool Swims(PlayerAgent player) => player != null && player.IsSpawned && player.isAlive && !player.vitals.isAway && player.motor != null && (player.motor.isSwimming || player.motor.isDiving);

        public static bool IsAfloat(Vehicle vehicle)
        {
            if (vehicle == null) return false;
            Vector3 position = vehicle.transform.position;
            float level = Level(position.x, position.z);
            return Mathf.Abs(position.y - level) < 2.6f && level - Floor(position.x, position.z) > 1f;
        }

        public static Vehicle NearestBoat(Vector3 position, float range, float speed)
        {
            Vehicle best = null;
            float limit = range * range;
            IReadOnlyList<Vehicle> all = Vehicle.all;
            for (int i = 0; i < all.Count; i++)
            {
                Vehicle vehicle = all[i];
                if (vehicle == null || vehicle.velocity.sqrMagnitude < speed * speed) continue;
                float gap = (vehicle.transform.position - position).sqrMagnitude;
                if (gap >= limit || !IsAfloat(vehicle)) continue;
                limit = gap;
                best = vehicle;
            }
            return best;
        }

        public static PlayerAgent NearestSwimmer(Vector3 position, float range)
        {
            PlayerAgent best = null;
            float limit = range * range;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (!Swims(player)) continue;
                float gap = (player.transform.position - position).sqrMagnitude;
                if (gap >= limit) continue;
                limit = gap;
                best = player;
            }
            return best;
        }
    }
}
