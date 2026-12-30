using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class TreasureSpots
    {
        public const float farFromBottle = 250f;
        public const float apart = 45f;
        const float comfortable = 620f;
        const float bottleSpacing = 130f;
        const float walkReach = 340f;
        const float walkStep = 2.5f;
        const float walkSlope = 1.05f;

        static readonly List<Obstacle> obstacles = new List<Obstacle>();
        static readonly List<StructurePiece> pieces = new List<StructurePiece>();
        static readonly List<Vector2> trail = new List<Vector2>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            obstacles.Clear();
            pieces.Clear();
            trail.Clear();
        }

        public static Quaternion Lean(Vector3 position)
        {
            const float side = 1.1f;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return Quaternion.identity;
            var normal = new Vector3(terrain.GetHeight(position.x - side, position.z) - terrain.GetHeight(position.x + side, position.z), side * 2f, terrain.GetHeight(position.x, position.z - side) - terrain.GetHeight(position.x, position.z + side));
            return Quaternion.FromToRotation(Vector3.up, normal.normalized);
        }

        static Vector3 Around(System.Random random, Vector3 center, float low, float high)
        {
            double angle = random.NextDouble() * System.Math.PI * 2d;
            float distance = Mathf.Sqrt(Mathf.Lerp(low * low, high * high, (float)random.NextDouble()));
            return center + new Vector3((float)System.Math.Cos(angle) * distance, 0f, (float)System.Math.Sin(angle) * distance);
        }

        public static bool FindBottle(System.Random random, List<Vector3> others, out Vector3 spot, out float yaw)
        {
            TerrainGenerator terrain = Game.terrain;
            float edge = terrain.islandRadius * 1.15f;
            for (int attempt = 0; attempt < 60000; attempt++)
            {
                Vector3 point = Around(random, Vector3.zero, edge * 0.3f, edge);
                if (!Ashore(terrain, ref point, out float seaward) || Crowded(point, others, attempt < 40000 ? bottleSpacing : 40f) || !BottleFits(point)) continue;
                spot = point;
                yaw = seaward + 90f + ((float)random.NextDouble() - 0.5f) * 70f;
                return true;
            }
            spot = default;
            yaw = 0f;
            return false;
        }

        static bool Crowded(Vector3 point, List<Vector3> others, float room)
        {
            for (int i = 0; i < others.Count; i++) if (BossBase.PlanarDistance(point, others[i]) < room) return true;
            return false;
        }

        static bool Ashore(TerrainGenerator terrain, ref Vector3 point, out float seaward)
        {
            seaward = 0f;
            float height = terrain.GetHeight(point.x, point.z);
            float over = height - terrain.seaLevel;
            if (over < 0.1f || over > 0.42f) return false;
            float dx = terrain.GetHeight(point.x + 2f, point.z) - terrain.GetHeight(point.x - 2f, point.z);
            float dz = terrain.GetHeight(point.x, point.z + 2f) - terrain.GetHeight(point.x, point.z - 2f);
            var up = new Vector2(dx, dz) / 4f;
            float slope = up.magnitude;
            if (slope < 0.015f || slope > 0.42f) return false;
            up /= slope;
            for (float away = 8f; away <= 48f; away += 8f) if (terrain.GetHeight(point.x - up.x * away, point.z - up.y * away) > terrain.seaLevel - 0.15f) return false;
            float inland = terrain.GetHeight(point.x + up.x * 7f, point.z + up.y * 7f) - terrain.seaLevel;
            if (inland < 0.25f || inland > 3.2f) return false;
            seaward = Mathf.Atan2(-up.x, -up.y) * Mathf.Rad2Deg;
            point.y = height;
            return true;
        }

        public static bool BottleFits(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            float over = terrain.GetHeight(spot.x, spot.z) - terrain.seaLevel;
            if (over < 0f || over > 0.45f || terrain.IsCaveFootprint(spot.x, spot.z) || Deadzone.Contains(spot, 35f)) return false;
            if (Game.pois != null && Game.pois.IsInsidePoi(spot, 6f)) return false;
            for (int i = 0; i < 8; i++) if (terrain.PaintAt(spot.x + Mathf.Cos(i * Mathf.PI / 4f) * 3f, spot.z + Mathf.Sin(i * Mathf.PI / 4f) * 3f) != GroundStyle.None) return false;
            terrain.QueryObstacles(spot, 0.9f, obstacles);
            return obstacles.Count == 0 && !Built(spot, 7f) && !Covered(spot);
        }

        static bool Built(Vector3 spot, float room)
        {
            if (Game.building == null) return false;
            Game.building.QueryNearby(spot, room, pieces);
            bool found = pieces.Count > 0;
            pieces.Clear();
            return found;
        }

        static bool Covered(Vector3 spot)
        {
            float ground = Game.terrain.GetHeight(spot.x, spot.z);
            return Physics.Raycast(new Vector3(spot.x, ground + 60f, spot.z), Vector3.down, out RaycastHit hit, 80f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.point.y > ground + 0.6f;
        }

        public static bool FindPit(System.Random random, Vector3 from, List<Vector3> others, out Vector3 spot, out float yaw)
        {
            float edge = Game.terrain.islandRadius;
            for (int attempt = 0; attempt < 30000; attempt++)
            {
                Vector3 point = attempt < 12000 ? Around(random, from, farFromBottle + 5f, comfortable) : Around(random, Vector3.zero, 0f, edge);
                if (BossBase.PlanarDistance(point, from) < farFromBottle || Crowded(point, others, apart) || !PitFits(point) || !Reached(point)) continue;
                point.y = Game.terrain.GetHeight(point.x, point.z);
                spot = point;
                yaw = (float)random.NextDouble() * 360f;
                return true;
            }
            spot = default;
            yaw = 0f;
            return false;
        }

        public static bool PitFits(Vector3 spot) => Refusal(spot) == null;

        public static string Refusal(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            float height = terrain.GetHeight(spot.x, spot.z);
            if (height < terrain.seaLevel + 1.3f) return "perto demais da água";
            if (terrain.PaintAt(spot.x, spot.z) != GroundStyle.None) return "piso pintado";
            if (Deadzone.Contains(spot, 60f)) return "Zona Morta";
            if (Game.pois != null && (Game.pois.IsInsidePoi(spot, 12f) || Game.pois.IsSafeZone(spot) || BossBase.PlanarDistance(Game.pois.bossArena, spot) < 70f)) return "lugar construído";
            if (ChallengeAltar.Near(spot, 26f)) return "altar";
            for (int ring = 0; ring < 3; ring++)
            {
                float radius = ring == 0 ? 1.5f : ring == 1 ? 3.6f : 7f;
                float room = ring == 0 ? 0.4f : ring == 1 ? 1.05f : 2.9f;
                for (int i = 0; i < 12; i++)
                {
                    float x = spot.x + Mathf.Cos(i * Mathf.PI / 6f) * radius;
                    float z = spot.z + Mathf.Sin(i * Mathf.PI / 6f) * radius;
                    float at = terrain.GetHeight(x, z);
                    if (at < terrain.seaLevel + 0.7f) return "beira de água";
                    if (Mathf.Abs(at - height) > room) return "ladeira";
                    if (terrain.PaintAt(x, z) != GroundStyle.None) return "estrada";
                    if (terrain.IsCaveFootprint(x, z)) return "caverna";
                }
            }
            terrain.QueryObstacles(spot, 3f, obstacles);
            if (obstacles.Count > 0) return "árvore ou pedra";
            terrain.QueryObstacles(spot, 8f, obstacles);
            if (obstacles.Count > 3) return "mata fechada";
            if (Built(spot, 13f)) return "base de jogador";
            return Covered(spot) ? "coberto" : null;
        }

        static bool Reached(Vector3 spot)
        {
            RoadNetwork network = Game.pois != null ? Game.pois.roadNetwork : null;
            if (network == null || network.lines.Count == 0) return true;
            trail.Clear();
            var flat = new Vector2(spot.x, spot.z);
            for (int l = 0; l < network.lines.Count; l++)
            {
                Vector2[] points = network.lines[l].points;
                if (points == null) continue;
                for (int i = 0; i < points.Length; i += 3) if ((points[i] - flat).sqrMagnitude < walkReach * walkReach) trail.Add(points[i]);
            }
            trail.Sort((a, b) => (a - flat).sqrMagnitude.CompareTo((b - flat).sqrMagnitude));
            for (int i = 0; i < trail.Count && i < 60; i += 2) if (Walks(flat, trail[i])) return true;
            return false;
        }

        static bool Walks(Vector2 from, Vector2 to)
        {
            TerrainGenerator terrain = Game.terrain;
            int steps = Mathf.Max(1, Mathf.CeilToInt((to - from).magnitude / walkStep));
            float last = terrain.GetHeight(from.x, from.y);
            float stride = (to - from).magnitude / steps;
            for (int i = 1; i <= steps; i++)
            {
                Vector2 point = Vector2.Lerp(from, to, i / (float)steps);
                float height = terrain.GetHeight(point.x, point.y);
                if (height < terrain.seaLevel - 0.4f || Mathf.Abs(height - last) > walkSlope * stride || terrain.IsCaveFootprint(point.x, point.y)) return false;
                last = height;
            }
            return true;
        }
    }
}
