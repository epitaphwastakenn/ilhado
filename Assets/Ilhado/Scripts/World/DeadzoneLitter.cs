using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class DeadzoneLitter
    {
        const int scatterTarget = 300;
        const float cellSize = 44f;
        const float pathGap = 2.4f;

        struct Kind
        {
            public GameObject prefab;
            public DeadzoneSet set;
        }

        public static void Scatter(PoiBuild b, PoiSite site, DeadzoneLibrary.Place place)
        {
            var random = new System.Random(WorldNoise.Combine(site.seed, 33391));
            var taken = new List<Vector3>();
            var cells = new Dictionary<Vector2Int, DeadzoneSet>();
            List<Kind> wild = Kinds(place.litter, false);
            List<Kind> roadside = Kinds(place.litter, true);
            IReadOnlyList<DeadzonePath> paths = b.terrain.deadzonePaths;
            for (int i = 0; i < roadside.Count; i++)
            {
                int count = Mathf.RoundToInt(-roadside[i].set.weight);
                for (int n = 0, attempt = 0; n < count && attempt < 60 && paths.Count > 0; attempt++)
                {
                    DeadzonePath path = paths[random.Next(paths.Count)];
                    int at = 1 + random.Next(path.points.Count - 1);
                    Vector2 along = path.points[at] - path.points[at - 1];
                    Vector2 side = new Vector2(along.y, -along.x).normalized * (random.Next(2) == 0 ? 1f : -1f);
                    float gap = path.width * 0.5f + roadside[i].set.flat * 0.72f + Next(random, 0.7f, 2.4f);
                    Vector2 point = Vector2.Lerp(path.points[at - 1], path.points[at], (float)random.NextDouble()) + side * gap;
                    float yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg + Next(random, -24f, 24f) + (random.Next(2) == 0 ? 180f : 0f);
                    if (roadside[i].set.danger == 1) yaw = Mathf.Atan2(-side.x, -side.y) * Mathf.Rad2Deg + Next(random, -14f, 14f);
                    if (!Open(b.terrain, site, point, roadside[i].set.flat, taken)) continue;
                    if (Drop(b, site, roadside[i], point, yaw, cells, taken)) n++;
                }
            }
            float total = 0f;
            for (int i = 0; i < wild.Count; i++) total += wild[i].set.weight;
            for (int n = 0, attempt = 0; n < scatterTarget && attempt < scatterTarget * 5 && total > 0f; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt(Mathf.Lerp(66f * 66f, 134f * 134f, (float)random.NextDouble()));
                float pick = (float)random.NextDouble() * total;
                float yaw = (float)random.NextDouble() * 360f;
                Vector2 point = site.center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                int kind = 0;
                while (kind < wild.Count - 1 && pick > wild[kind].set.weight) pick -= wild[kind++].set.weight;
                if (!Open(b.terrain, site, point, wild[kind].set.flat, taken)) continue;
                if (Drop(b, site, wild[kind], point, yaw, cells, taken)) n++;
            }
            Border(b, site, place.border, random, cells);
            foreach (DeadzoneSet cell in cells.Values) DeadzoneAtmosphere.Join(cell);
        }

        static List<Kind> Kinds(GameObject[] prefabs, bool roadside)
        {
            var result = new List<Kind>();
            for (int i = 0; prefabs != null && i < prefabs.Length; i++)
            {
                DeadzoneSet set = prefabs[i] != null ? prefabs[i].GetComponent<DeadzoneSet>() : null;
                if (set != null && set.weight < 0f == roadside) result.Add(new Kind { prefab = prefabs[i], set = set });
            }
            return result;
        }

        static float Next(System.Random random, float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());

        static bool Open(TerrainGenerator terrain, PoiSite site, Vector2 point, float reach, List<Vector3> taken)
        {
            float distance = Vector2.Distance(point, site.center);
            if (distance < DeadzoneGround.radius + 1f + reach || distance > DeadzoneGround.wideRadius - 4f - reach) return false;
            IReadOnlyList<DeadzoneDistrict> places = terrain.deadzoneDistricts;
            for (int i = 0; i < places.Count; i++)
            {
                if (Vector2.Distance(places[i].center, point) < places[i].flat + reach + 1.4f) return false;
            }
            for (int i = 0; i < taken.Count; i++)
            {
                float gap = taken[i].z + reach + 0.8f;
                float x = taken[i].x - point.x;
                float z = taken[i].y - point.y;
                if (x * x + z * z < gap * gap) return false;
            }
            return terrain.DeadzonePathDistance(point) > Mathf.Min(reach, pathGap);
        }

        static bool Drop(PoiBuild b, PoiSite site, Kind kind, Vector2 point, float yaw, Dictionary<Vector2Int, DeadzoneSet> cells, List<Vector3> taken)
        {
            TerrainGenerator terrain = b.terrain;
            float height = terrain.GetHeight(point.x, point.y);
            Vector3 normal = terrain.GetNormal(point.x, point.y);
            if (height < terrain.seaLevel + 0.8f || normal.y < 0.84f) return false;
            Quaternion facing = Quaternion.Euler(0f, yaw, 0f);
            float low = height;
            if (kind.set.lean) facing = Quaternion.FromToRotation(Vector3.up, normal) * facing;
            else
            {
                float foot = Mathf.Min(kind.set.flat, 0.7f);
                for (int i = 0; i < 4; i++) low = Mathf.Min(low, terrain.GetHeight(point.x + (i - 1.5f) * foot * 0.7f, point.y + (i % 2 == 0 ? foot : -foot)));
            }
            Settle(b, site, kind.prefab, new Vector3(point.x, low, point.y), facing, cells);
            taken.Add(new Vector3(point.x, point.y, kind.set.flat));
            if (kind.prefab.name.EndsWith("_poca")) terrain.AddDeadzonePuddle(point, kind.set.flat + 0.4f);
            return true;
        }

        static void Settle(PoiBuild b, PoiSite site, GameObject prefab, Vector3 position, Quaternion rotation, Dictionary<Vector2Int, DeadzoneSet> cells)
        {
            var index = new Vector2Int(Mathf.FloorToInt((position.x - site.center.x) / cellSize), Mathf.FloorToInt((position.z - site.center.y) / cellSize));
            if (!cells.TryGetValue(index, out DeadzoneSet cell))
            {
                var host = new GameObject("Entulho " + index.x + " " + index.y) { layer = Layers.world };
                host.transform.SetParent(b.root, false);
                host.transform.position = new Vector3(site.center.x + (index.x + 0.5f) * cellSize, site.level, site.center.y + (index.y + 0.5f) * cellSize);
                cells[index] = cell = host.AddComponent<DeadzoneSet>();
                cell.flat = cellSize * 0.4f;
            }
            GameObject instance = Object.Instantiate(prefab, position, rotation, cell.transform);
            DeadzoneSet own = instance.GetComponent<DeadzoneSet>();
            cell.details = Join(cell.details, own.details);
            cell.pulses = Join(cell.pulses, own.pulses);
            cell.lamps = Join(cell.lamps, own.lamps);
            for (int i = 0; i < own.solids.Length; i++)
            {
                Vector3 trunk = instance.transform.TransformPoint(own.solids[i].position);
                b.terrain.AddObstacle(trunk, own.solids[i].size.x);
            }
        }

        static T[] Join<T>(T[] first, T[] second)
        {
            if (second.Length == 0) return first;
            var both = new T[first.Length + second.Length];
            first.CopyTo(both, 0);
            second.CopyTo(both, first.Length);
            return both;
        }

        static void Border(PoiBuild b, PoiSite site, GameObject[] pieces, System.Random random, Dictionary<Vector2Int, DeadzoneSet> cells)
        {
            if (pieces == null || pieces.Length == 0) return;
            const float reach = DeadzoneGround.wideRadius - 2.5f;
            DeadzoneSet first = pieces[0].GetComponent<DeadzoneSet>();
            float length = Mathf.Max(4f, first.flat * 2f);
            int count = Mathf.FloorToInt(Mathf.PI * 2f * reach / length);
            for (int i = 0; i < count; i++)
            {
                float middle = (i + 0.5f) * 360f / count;
                float roll = (float)random.NextDouble();
                int pick = random.Next(pieces.Length);
                if (Mathf.Abs(Mathf.DeltaAngle(middle, 0f)) < 7f || roll < 0.36f) continue;
                Vector2 from = Ring(site, i * 360f / count, reach);
                Vector2 to = Ring(site, (i + 1) * 360f / count, reach);
                if (b.terrain.DeadzonePathDistance((from + to) * 0.5f) < length * 0.6f) continue;
                float low = b.terrain.GetHeight(from.x, from.y);
                float high = b.terrain.GetHeight(to.x, to.y);
                if (Mathf.Min(low, high) < b.terrain.seaLevel + 0.7f || Mathf.Abs(high - low) > length * 0.5f) continue;
                var start = new Vector3(from.x, low, from.y);
                var end = new Vector3(to.x, high, to.y);
                Vector3 middlePoint = (start + end) * 0.5f;
                float sag = b.terrain.GetHeight(middlePoint.x, middlePoint.z) - middlePoint.y;
                if (Mathf.Abs(sag) > 0.9f) continue;
                middlePoint.y += Mathf.Min(0f, sag);
                Quaternion rotation = Quaternion.LookRotation(Vector3.Cross(end - start, Vector3.up).normalized, Vector3.up) * Quaternion.identity;
                rotation = Quaternion.FromToRotation(rotation * Vector3.right, (end - start).normalized * Mathf.Sign(Vector3.Dot(rotation * Vector3.right, end - start))) * rotation;
                Settle(b, site, pieces[pick], middlePoint, rotation, cells);
            }
        }

        static Vector2 Ring(PoiSite site, float angle, float reach)
        {
            float radians = (site.yaw + angle) * Mathf.Deg2Rad;
            return site.center + new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * reach;
        }
    }
}
