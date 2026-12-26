using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct MoleRoute
    {
        public Vector2 breach;
        public Vector2 bend;
        public Vector2 target;
        public float run;
        public float solid;
        public float incidence;
        public float squeeze;
        public float turn;
        public float room;
        public float wide;
        public float score;
    }

    [NoAutoStaticsCleanup]
    public static partial class MoleScout
    {
        const int headings = 24;
        const float step = 0.5f;
        const float farthest = 17f;
        const float leastSolid = 5f;
        const float leastIncidence = 0.5f;
        const float straightIncidence = 0.8f;
        const float leastCover = 3.4f;
        const float sharpest = 11f;
        const float gentle = 8f;
        public const float mouthKeep = 7f;
        const float mouthInside = 8f;
        const float mouthReach = 13f;

        static readonly float[] legs = { 3f, 5f, 7.5f, 10f };
        static readonly float[] turns = { -75f, -50f, -25f, 25f, 50f, 75f };
        static readonly Dictionary<CaveLayout, MoleField> fields = new Dictionary<CaveLayout, MoleField>();
        static TerrainGenerator known;
        static float incidenceFloor = leastIncidence;
        static float turnLimit = sharpest;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            fields.Clear();
            known = null;
            incidenceFloor = leastIncidence;
            turnLimit = sharpest;
        }

        public static MoleField FieldOf(CaveLayout layout)
        {
            TerrainGenerator terrain = Game.terrain;
            if (known != terrain || fields.Count > 0 && !Holds(terrain, layout))
            {
                known = terrain;
                fields.Clear();
            }
            if (!fields.TryGetValue(layout, out MoleField field))
            {
                field = new MoleField(terrain, layout);
                fields[layout] = field;
            }
            return field;
        }

        static bool Holds(TerrainGenerator terrain, CaveLayout layout)
        {
            foreach (CaveLayout other in fields.Keys)
            {
                bool present = false;
                for (int i = 0; i < terrain.caves.Count && !present; i++) present = terrain.caves[i] == other;
                return present;
            }
            return true;
        }

        public static bool Ground(Vector3 spot, out Vector3 floor, out CaveLayout cave)
        {
            floor = spot;
            cave = null;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || !terrain.IsCaveFootprint(spot.x, spot.z)) return false;
            float height = terrain.GetHeight(spot.x, spot.z);
            if (spot.y > terrain.SurfaceHeight(spot.x, spot.z) - 1.2f) return false;
            floor.y = height;
            int index = terrain.CaveIndexAt(floor + Vector3.up * 1.3f);
            if (index < 0) return false;
            cave = terrain.caves[index];
            return true;
        }

        public static bool Settle(Vector3 spot, out Vector3 floor, out CaveLayout cave)
        {
            if (Inside(spot, out floor, out cave) && cave.Depth(floor.x, floor.z) >= mouthKeep) return true;
            return Enter(spot, ref floor, ref cave) || cave != null;
        }

        static bool Enter(Vector3 spot, ref Vector3 floor, ref CaveLayout cave)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            float closest = mouthReach;
            CaveLayout chosen = null;
            CaveMouth gate = default;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout layout = terrain.caves[c];
                for (int m = 0; m < layout.mouths.Count; m++)
                {
                    CaveMouth mouth = layout.mouths[m];
                    Vector3 offset = spot - mouth.position;
                    float side = Mathf.Abs(offset.x * -mouth.outward.y + offset.z * mouth.outward.x);
                    float distance = offset.magnitude;
                    if (distance >= closest || side > mouth.halfWidth + 2.5f || offset.y < -4f || offset.y > mouth.height + 2f) continue;
                    closest = distance;
                    chosen = layout;
                    gate = mouth;
                }
            }
            if (chosen == null) return false;
            CaveTunnel tunnel = chosen.tunnels[gate.tunnel];
            int start = 0;
            for (int i = 1; i < tunnel.points.Length; i++)
            {
                if ((tunnel.points[i] - gate.position).sqrMagnitude < (tunnel.points[start] - gate.position).sqrMagnitude) start = i;
            }
            for (int i = start; i < tunnel.points.Length; i++)
            {
                Vector3 point = tunnel.points[i];
                if (chosen.Depth(point.x, point.z) < mouthInside || !Ground(point + Vector3.up * 0.5f, out Vector3 inner, out CaveLayout owner) || owner != chosen) continue;
                floor = inner;
                cave = chosen;
                return true;
            }
            return false;
        }

        static bool Inside(Vector3 spot, out Vector3 floor, out CaveLayout cave)
        {
            if (Ground(spot, out floor, out cave) && FieldOf(cave).Gap(floor.x, floor.z) < -1f) return true;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            for (int c = 0; c < terrain.caves.Count; c++)
            {
                CaveLayout layout = terrain.caves[c];
                if (!layout.Contains(spot.x, spot.z) || spot.y > layout.maxY + 1f || spot.y < layout.minY - 1f || layout.Distance(spot) > 1.6f) continue;
                MoleField field = FieldOf(layout);
                var place = new Vector2(spot.x, spot.z);
                for (int i = 0; i < 10 && field.Gap(place.x, place.y) > -1.4f; i++) place -= field.Outward(place.x, place.y) * 0.5f;
                if (Ground(new Vector3(place.x, spot.y, place.y), out floor, out cave) && cave == layout) return true;
            }
            return false;
        }

        public static string Blocked(Vector3 floor, CaveLayout cave)
        {
            return cave.Depth(floor.x, floor.z) < mouthKeep ? "Perto demais da entrada: marque mais fundo" : Barred(floor);
        }

        public static string Barred(Vector3 floor)
        {
            if (Deadzone.Contains(floor, MolePlan.blastRadius + 3f)) return "Perto demais da Zona Morta: a Toupeira não vem";
            return StrikePlan.Blocked(floor, MolePlan.blastRadius, "Perto demais do comerciante: a Toupeira não vem");
        }

        public static bool Find(CaveLayout cave, Vector3 floor, Vector3 caller, out MoleRoute best)
        {
            turnLimit = gentle;
            incidenceFloor = straightIncidence;
            if (Seek(cave, floor, caller, out best)) return true;
            incidenceFloor = leastIncidence;
            if (Seek(cave, floor, caller, out best)) return true;
            turnLimit = sharpest;
            return Seek(cave, floor, caller, out best);
        }

        static bool Seek(CaveLayout cave, Vector3 floor, Vector3 caller, out MoleRoute best)
        {
            best = default;
            best.score = float.MinValue;
            MoleField field = FieldOf(cave);
            var target = new Vector2(floor.x, floor.z);
            var from = new Vector2(caller.x, caller.z);
            Vector2 away = target - from;
            away = away.sqrMagnitude > 1f ? away.normalized : Vector2.zero;
            for (int h = 0; h < headings; h++)
            {
                Vector2 arrive = Heading(h * 360f / headings);
                float open = March(field, target, -arrive, farthest);
                if (open < farthest && open > 1.2f) Judge(field, floor.y, target - arrive * open, target - arrive * (open * 0.5f), target, away, ref best);
                for (int l = 0; l < legs.Length; l++)
                {
                    if (legs[l] > open - 1.2f) break;
                    Vector2 bend = target - arrive * legs[l];
                    for (int t = 0; t < turns.Length; t++)
                    {
                        Vector2 enter = Rotate(arrive, turns[t]);
                        float wall = March(field, bend, -enter, farthest - legs[l]);
                        if (wall < farthest - legs[l] && wall > 1.2f) Judge(field, floor.y, bend - enter * wall, bend, target, away, ref best);
                    }
                }
            }
            return best.score > float.MinValue;
        }

        static Vector2 Heading(float degrees) => new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

        static Vector2 Rotate(Vector2 way, float degrees)
        {
            float c = Mathf.Cos(degrees * Mathf.Deg2Rad);
            float s = Mathf.Sin(degrees * Mathf.Deg2Rad);
            return new Vector2(way.x * c + way.y * s, way.y * c - way.x * s);
        }

        static float March(MoleField field, Vector2 from, Vector2 way, float limit)
        {
            float previous = field.Gap(from.x, from.y);
            if (previous >= 0f) return 0f;
            for (float along = step; along < limit; along += step)
            {
                Vector2 spot = from + way * along;
                float gap = field.Gap(spot.x, spot.y);
                if (gap >= 0f) return along - step * gap / Mathf.Max(0.001f, gap - previous);
                previous = gap;
            }
            return limit;
        }

        static void Judge(
            MoleField field,
            float floor,
            Vector2 breach,
            Vector2 bend,
            Vector2 target,
            Vector2 away,
            ref MoleRoute best
        )
        {
            Vector2 enter = (bend - breach).normalized;
            float incidence = -Vector2.Dot(enter, field.Outward(breach.x, breach.y));
            if (incidence < incidenceFloor) return;
            const int samples = 12;
            float run = 0f;
            float squeeze = 0f;
            float room = float.MaxValue;
            float turn = 0f;
            float open = 0f;
            int counted = 0;
            Vector2 last = breach;
            Vector2 lastWay = enter;
            for (int i = 1; i <= samples; i++)
            {
                Vector2 spot = MolePath.Curve(breach, bend, target, i / (float)samples);
                float length = Vector2.Distance(spot, last);
                if (length > 0.001f)
                {
                    Vector2 way = (spot - last) / length;
                    turn = Mathf.Max(turn, Vector2.Angle(way, lastWay) / length);
                    lastWay = way;
                }
                run += length;
                last = spot;
                if (run < 1.8f && i < samples) continue;
                float gap = field.Gap(spot.x, spot.y);
                room = Mathf.Min(room, -gap);
                squeeze = Mathf.Max(squeeze, gap + 1.9f);
                if (run < 2.6f && i < samples) continue;
                open -= gap;
                counted++;
            }
            if (turn > turnLimit || room < 0.7f) return;
            float score = incidence * 7f - Mathf.Max(0f, squeeze) * 2.2f - Mathf.Max(0f, turn - 5f) * 0.9f;
            score -= run < 7f ? (7f - run) * 1f : run > 13f ? (run - 13f) * 0.6f : 0f;
            score += Vector2.Dot(enter, -away) * 1.2f;
            if (score + 3f <= best.score) return;
            float solid = Solid(field, floor + MoleRig.radius, breach, -enter);
            if (solid < leastSolid) return;
            score += Mathf.Min(solid, 14f) * 0.22f;
            if (score <= best.score) return;
            best = new MoleRoute { breach = breach, bend = bend, target = target, run = run, solid = solid, incidence = incidence, squeeze = squeeze, turn = turn, room = room, wide = open / Mathf.Max(1, counted), score = score };
        }

        static float Solid(MoleField field, float height, Vector2 breach, Vector2 way)
        {
            const float most = 14f;
            for (float along = 1f; along <= most; along += 1f)
            {
                Vector2 spot = breach + way * along;
                float gap = field.Gap(spot.x, spot.y);
                if (along > 1.5f && gap < 0.9f || field.Cover(spot.x, spot.y, height) < leastCover) return along - 1f;
            }
            return most;
        }

        public static float ScaleOf(CaveLayout cave, MoleRoute route, float floor)
        {
            float side = Mathf.Lerp(0.82f, 1.15f, Mathf.InverseLerp(1.9f, 4.8f, route.wide));
            float ceiling = float.MaxValue;
            for (int i = 0; i <= 3; i++)
            {
                Vector2 spot = MolePath.Curve(route.breach, route.bend, route.target, 0.25f + i * 0.25f);
                float ground = Game.terrain.GetHeight(spot.x, spot.y);
                ceiling = Mathf.Min(ceiling, cave.Ceiling(spot.x, ground, spot.y, 12f) - ground);
            }
            return Mathf.Clamp(Mathf.Min(side, ceiling / (MoleRig.radius * 2.15f)), 0.78f, 1.15f);
        }

        public static MoleData Mark(ulong caller, CaveLayout cave, Vector3 floor, MoleRoute route)
        {
            TerrainGenerator terrain = Game.terrain;
            float scale = cave != null ? ScaleOf(cave, route, floor.y) : 1.05f;
            Vector2 inner = route.breach + (route.bend - route.breach).normalized * 1.4f;
            float ground = terrain.GetHeight(inner.x, inner.y);
            return new MoleData
            {
                caller = caller,
                target = floor,
                breach = new Vector3(route.breach.x, ground + MoleRig.radius * scale, route.breach.y),
                bend = new Vector3(route.bend.x, floor.y, route.bend.y),
                scale = scale,
                solid = route.solid,
                hull = 200
            };
        }
    }
}
