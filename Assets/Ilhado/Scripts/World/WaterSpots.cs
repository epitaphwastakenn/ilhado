using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum FallKind
    {
        Sheet,
        Jet,
        Bell,
        Foam,
        Cavern,
        Stream
    }

    public sealed class WaterFall
    {
        public FallKind kind;
        public Vector3 lip;
        public Vector3 way;
        public Vector3 side;
        public float width;
        public float drop;
        public float reach;
        public float thickness;
        public bool pooled;
        public Vector4[] stones;

        public Vector3 foot => lip + way * (kind == FallKind.Bell ? 0f : reach) + Vector3.down * drop;
        public float flow => kind == FallKind.Bell ? width * 3f : width;

        public Vector3 Along(float u) => lip + way * (reach * u) + Vector3.down * (drop * u * u);

        public float Offset(Vector3 point, out float across)
        {
            float u = Mathf.Sqrt(Mathf.Clamp01((lip.y - point.y) / Mathf.Max(0.05f, drop)));
            float x = point.x - lip.x;
            float z = point.z - lip.z;
            if (kind == FallKind.Bell)
            {
                across = 0f;
                return Mathf.Sqrt(x * x + z * z) - width - reach * u;
            }
            across = x * side.x + z * side.z;
            return x * way.x + z * way.z - reach * u;
        }

        public bool Covers(Vector3 point, float margin)
        {
            if (kind == FallKind.Foam || point.y > lip.y || point.y < lip.y - drop - 0.2f) return false;
            float off = Offset(point, out float across);
            return Mathf.Abs(off) < thickness + margin && Mathf.Abs(across) < width * 0.5f + margin * 0.5f;
        }
    }

    public struct WaterBasin
    {
        public Vector3 center;
        public Quaternion turn;
        public Vector2 half;
        public float depth;
        public bool round;

        public bool Holds(float x, float z)
        {
            Vector3 local = turn * new Vector3(x - center.x, 0f, z - center.z);
            float u = local.x / half.x;
            float v = local.z / half.y;
            return round ? u * u + v * v <= 1f : Mathf.Abs(u) <= 1f && Mathf.Abs(v) <= 1f;
        }

        public float Room(Vector3 from, Vector3 direction, float most)
        {
            if (!Holds(from.x, from.z)) return 0f;
            float low = 0f;
            float high = most;
            if (Holds(from.x + direction.x * most, from.z + direction.z * most)) return most;
            for (int i = 0; i < 9; i++)
            {
                float middle = (low + high) * 0.5f;
                if (Holds(from.x + direction.x * middle, from.z + direction.z * middle)) low = middle;
                else high = middle;
            }
            return low;
        }
    }

    [NoAutoStaticsCleanup]
    public static class WaterSpots
    {
        const float above = 1.2f;
        const float streamStep = 0.6f;

        static readonly List<WaterFall> placed = new List<WaterFall>();
        static readonly List<WaterFall> wild = new List<WaterFall>();
        static readonly List<WaterBasin> basins = new List<WaterBasin>();

        public static IReadOnlyList<WaterFall> falls => placed;
        public static IReadOnlyList<WaterFall> cascades => wild;
        public static int basinCount => basins.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Clear();
            wild.Clear();
        }

        public static void Clear()
        {
            placed.Clear();
            basins.Clear();
        }

        public static void Forget(Vector3 center, float reach)
        {
            placed.RemoveAll(fall => new Vector2(fall.lip.x - center.x, fall.lip.z - center.z).magnitude < reach);
            basins.RemoveAll(basin => new Vector2(basin.center.x - center.x, basin.center.z - center.z).magnitude < reach);
        }

        public static void Add(WaterFall fall) => placed.Add(fall);

        public static void Add(WaterBasin basin) => basins.Add(basin);

        public static void Follow(IReadOnlyList<CavernCascade> cascades)
        {
            if (wild.Count == cascades.Count && (wild.Count == 0 || wild[0].lip == cascades[0].lip)) return;
            wild.Clear();
            for (int i = 0; i < cascades.Count; i++)
            {
                CavernCascade cascade = cascades[i];
                Vector3 run = cascade.foot - cascade.lip;
                var way = new Vector3(cascade.inward.x, 0f, cascade.inward.y);
                wild.Add(new WaterFall { kind = FallKind.Cavern, lip = cascade.lip, way = way, side = new Vector3(-way.z, 0f, way.x), width = cascade.width * 1.05f, drop = -run.y, reach = new Vector2(run.x, run.z).magnitude, thickness = 1.3f, pooled = true, stones = Stones(cascade) });
            }
        }

        static Vector4[] Stones(CavernCascade cascade)
        {
            var stones = new Vector4[CavernWaters.stones];
            for (int i = 0; i < stones.Length; i++) stones[i] = CavernWaters.Stone(cascade, i, Game.terrain.seed);
            return stones;
        }

        public static bool BasinUnder(Vector3 point, float deepest, out WaterBasin found)
        {
            found = default;
            bool any = false;
            for (int i = 0; i < basins.Count; i++)
            {
                WaterBasin basin = basins[i];
                if (basin.center.y > point.y + 0.3f || basin.center.y < point.y - deepest || !basin.Holds(point.x, point.z)) continue;
                if (any && basin.center.y < found.center.y) continue;
                found = basin;
                any = true;
            }
            return any;
        }

        public static bool LevelAt(Vector3 point, out float level)
        {
            for (int i = 0; i < basins.Count; i++)
            {
                WaterBasin basin = basins[i];
                if (point.y > basin.center.y + above || point.y < basin.center.y - basin.depth - 0.4f || !basin.Holds(point.x, point.z)) continue;
                level = basin.center.y;
                return true;
            }
            level = 0f;
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated && terrain.hasCeiling && terrain.shape.StreamLevel(point.x, point.z, out level) && point.y < level + above && point.y > level - 3f;
        }

        public static bool Wets(Vector3 feet) => LevelAt(feet, out float level) && feet.y < level - 0.05f;

        public static WaterFall Over(Vector3 point, float margin)
        {
            for (int i = 0; i < placed.Count; i++) if (placed[i].Covers(point, margin)) return placed[i];
            for (int i = 0; i < wild.Count; i++) if (wild[i].Covers(point, margin)) return wild[i];
            return null;
        }

        public static bool Crosses(Vector3 from, Vector3 to, out Vector3 point, out bool curtain)
        {
            point = to;
            curtain = false;
            float best = 2f;
            for (int i = 0; i < basins.Count; i++)
            {
                WaterBasin basin = basins[i];
                float level = basin.center.y;
                if (from.y <= level || to.y >= level) continue;
                float t = (from.y - level) / (from.y - to.y);
                Vector3 at = Vector3.Lerp(from, to, t);
                if (t >= best || !basin.Holds(at.x, at.z)) continue;
                best = t;
                point = at;
            }
            Pierce(placed, from, to, ref best, ref point, ref curtain);
            Pierce(wild, from, to, ref best, ref point, ref curtain);
            return best <= 1f || Streams(from, to, out point);
        }

        static void Pierce(List<WaterFall> falls, Vector3 from, Vector3 to, ref float best, ref Vector3 point, ref bool curtain)
        {
            for (int i = 0; i < falls.Count; i++)
            {
                WaterFall fall = falls[i];
                if (fall.kind == FallKind.Foam || Mathf.Min(from.y, to.y) > fall.lip.y || Mathf.Max(from.y, to.y) < fall.lip.y - fall.drop) continue;
                bool before = fall.Offset(from, out _) > 0f;
                if (fall.Offset(to, out _) > 0f == before) continue;
                float low = 0f;
                float high = 1f;
                for (int step = 0; step < 12; step++)
                {
                    float middle = (low + high) * 0.5f;
                    if (fall.Offset(Vector3.Lerp(from, to, middle), out _) > 0f == before) low = middle;
                    else high = middle;
                }
                Vector3 at = Vector3.Lerp(from, to, high);
                if (high >= best || !fall.Covers(at, 0f)) continue;
                best = high;
                point = at;
                curtain = true;
            }
        }

        static bool Streams(Vector3 from, Vector3 to, out Vector3 point)
        {
            point = to;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || !terrain.hasCeiling || to.y >= from.y) return false;
            if (!terrain.shape.StreamLevel(to.x, to.z, out float level) || to.y > level + streamStep || from.y < level) return false;
            point = Vector3.Lerp(from, to, Mathf.Clamp01((from.y - level) / Mathf.Max(0.001f, from.y - to.y)));
            return terrain.GetHeight(point.x, point.z) < level - 0.03f;
        }
    }
}
