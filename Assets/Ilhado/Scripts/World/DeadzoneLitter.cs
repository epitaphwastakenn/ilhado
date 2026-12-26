using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class DeadzoneLitter
    {
        const int scatterTarget = 120;
        const float cellSize = 44f;
        const float pathGap = 2.4f;
        const int groupTarget = 21;
        const float bigSize = 2.8f;
        const int towerTarget = 6;
        const int smallShift = 100;

        struct Piece
        {
            public string name;
            public Vector2 spot;
            public float yaw;

            public Piece(string name, float x, float z, float yaw)
            {
                this.name = name;
                spot = new Vector2(x, z);
                this.yaw = yaw;
            }
        }

        static readonly Piece[][] groups =
        {
            new[] { new Piece("trincheira", 0f, 0f, 0f), new Piece("trincheira", 7.4f, -1.2f, 14f), new Piece("ourico", -1.5f, 6.2f, 20f), new Piece("ourico", 5.4f, 5.6f, 70f), new Piece("caixotes", -4.6f, -3.4f, 40f), new Piece("ossada_b", 2.2f, -3f, 110f), new Piece("barris", 6.2f, -5f, 0f) },
            new[] { new Piece("arvore_a", 0f, 0f, 0f), new Piece("arvore_b", 3.8f, 1.6f, 80f), new Piece("arvore_a", -3f, 3.4f, 200f), new Piece("arvore_c", 1.4f, 4.8f, 40f), new Piece("arvore_b", -4.6f, -1.8f, 130f), new Piece("arvore_c", 1.8f, -3.4f, 300f), new Piece("tronco", -1.4f, -4.8f, 60f), new Piece("arvore_a", 6.4f, -1.8f, 10f) },
            new[] { new Piece("estrada_carro_a", 0f, 0f, 20f), new Piece("estrada_picape", 6f, 1.6f, -38f), new Piece("estrada_barreira", -1.6f, 5.4f, 6f), new Piece("estrada_barreira", 3f, 6f, -10f), new Piece("estrada_malas", 2.8f, -3.8f, 0f), new Piece("barris", -4.8f, -1.6f, 0f) },
            new[] { new Piece("arvore_b", 0f, 0f, 0f), new Piece("arvore_a", -4.2f, 1.4f, 70f), new Piece("arvore_c", 3.2f, -2.6f, 20f), new Piece("arvore_b", 4.8f, 3.4f, 150f), new Piece("pedras_b", 0.6f, 5.2f, 0f), new Piece("arvore_a", -2.4f, -4.4f, 240f), new Piece("arvore_c", -6f, 5.4f, 90f), new Piece("neve", 4f, 8f, 0f) },
            new[] { new Piece("cratera", 0f, 0f, 0f), new Piece("cratera", -5.4f, 5.2f, 140f), new Piece("tronco", 5.8f, -2.4f, 70f), new Piece("pedras_b", 3.6f, 5.4f, 0f), new Piece("estrada_tombado", -5.6f, -3.4f, 35f) },
            new[] { new Piece("abrigo", 0f, 0f, 160f), new Piece("abrigo", 6.4f, 0.8f, 205f), new Piece("caixotes", -4.8f, 1f, 15f), new Piece("cova", 0.4f, -5.6f, 0f), new Piece("barris", 5f, -4.4f, 70f), new Piece("trincheira", 2.4f, 6.4f, 0f) },
            new[] { new Piece("ourico", 0f, 0f, 0f), new Piece("ourico", 4.4f, 0.6f, 50f), new Piece("ourico", -4.4f, 0.4f, 110f), new Piece("estrada_barreira", 2.2f, -3.4f, 0f), new Piece("estrada_barreira", -2.6f, -3.2f, 8f), new Piece("estrada_caminhao", 0.4f, -8f, 84f) }
        };

        static readonly Piece[][] cavernGroups =
        {
            new[] { new Piece("ruina", 0f, 0f, 0f), new Piece("arco", 6.2f, 1.2f, 24f), new Piece("estatua", -4.6f, 3.6f, 30f), new Piece("cavaleiro", 2.2f, 4.6f, 110f), new Piece("cavaleiro", -1.8f, -3.6f, 250f), new Piece("estrada_marco", 4.6f, -3.2f, 0f), new Piece("ruina", -7.4f, -1.6f, 78f) },
            new[] { new Piece("espinho_a", 0f, 0f, 0f), new Piece("espinho_b", 3.6f, 1.8f, 80f), new Piece("crosta", -3.8f, 2.6f, 200f), new Piece("espinho_b", 1.2f, 4.9f, 40f), new Piece("crosta", 4.4f, -3.2f, 130f), new Piece("espinho_b", -2.6f, -3.6f, 300f), new Piece("espinho_a", -6.8f, -1.4f, 160f) },
            new[] { new Piece("estalagmite_b", 0f, 0f, 0f), new Piece("estalagmite_a", -4.4f, 1.6f, 70f), new Piece("estalagmite_c", 3.6f, -2.4f, 20f), new Piece("estalagmite_a", 5.2f, 3.4f, 150f), new Piece("pedras_b", 0.4f, 5.6f, 0f), new Piece("lume_a", -2.4f, -4.6f, 240f), new Piece("cogumelo_b", -6.2f, 5.2f, 90f) },
            new[] { new Piece("abrigo", 0f, 0f, 160f), new Piece("abrigo", 6.4f, 0.8f, 205f), new Piece("caixotes", -4.8f, 1f, 15f), new Piece("estrada_malas", 0.4f, -4.6f, 0f), new Piece("barris", 5f, -4.4f, 70f), new Piece("cova", -4.4f, -4.6f, 0f), new Piece("ossada", 2.6f, 4.2f, 60f) },
            new[] { new Piece("tubo", 0f, 0f, 0f), new Piece("tubo", 0.6f, 6.4f, 6f), new Piece("tubo", -0.4f, -6.4f, 184f), new Piece("crosta", 4.6f, 1.6f, 60f), new Piece("barris", -4.2f, 3f, 30f), new Piece("ossada_b", 3.4f, -4f, 130f) },
            new[] { new Piece("cogumelo_a", 0f, 0f, 0f), new Piece("cogumelo_b", 3.6f, 1.4f, 50f), new Piece("cogumelo_a", -4f, 2.8f, 110f), new Piece("capim", 1.8f, -2.8f, 0f), new Piece("cogumelo_b", -2.4f, -3.8f, 200f), new Piece("lume_b", 4.6f, -3.6f, 0f), new Piece("capim", 0.4f, 4.4f, 84f) },
            new[] { new Piece("trincheira", 0f, 0f, 0f), new Piece("trincheira", 7.2f, -1.2f, 14f), new Piece("ourico", -1.5f, 5.8f, 20f), new Piece("ourico", 5.2f, 5.2f, 70f), new Piece("caixotes", -5f, -3.4f, 40f), new Piece("ossada_b", 2.2f, -3f, 110f), new Piece("cavaleiro", 1.4f, 8.6f, 180f) }
        };

        struct Kind
        {
            public GameObject prefab;
            public DeadzoneSet set;
        }

        public static IEnumerator<LoadPause> Scatter(PoiBuild b, PoiSite site, DeadzoneLibrary.Place place)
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
                    yield return LoadPause.slice;
                }
            }
            Dictionary<string, Kind> named = Names(place.litter);
            Gather(b, site, named, random, cells, taken);
            yield return LoadPause.slice;
            float total = 0f;
            for (int i = 0; i < wild.Count; i++) total += wild[i].set.weight;
            for (int n = 0, attempt = 0; n < scatterTarget && attempt < scatterTarget * 5 && total > 0f; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt(Mathf.Lerp(58f * 58f, 89f * 89f, (float)random.NextDouble()));
                float pick = (float)random.NextDouble() * total;
                float yaw = (float)random.NextDouble() * 360f;
                Vector2 point = site.center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                int kind = 0;
                while (kind < wild.Count - 1 && pick > wild[kind].set.weight) pick -= wild[kind++].set.weight;
                if (!Open(b.terrain, site, point, wild[kind].set.flat, taken)) continue;
                if (Drop(b, site, wild[kind], point, yaw, cells, taken)) n++;
                yield return LoadPause.slice;
            }
            Border(b, site, place.border, random, cells);
            yield return LoadPause.slice;
            foreach (DeadzoneSet cell in cells.Values)
            {
                DeadzoneAtmosphere.Join(cell);
                ShadeReach.AddAll(cell.gameObject);
            }
        }

        static List<Kind> Kinds(GameObject[] prefabs, bool roadside)
        {
            var result = new List<Kind>();
            for (int i = 0; prefabs != null && i < prefabs.Length; i++)
            {
                DeadzoneSet set = prefabs[i] != null ? prefabs[i].GetComponent<DeadzoneSet>() : null;
                if (set != null && set.weight != 0f && set.weight < 0f == roadside) result.Add(new Kind { prefab = prefabs[i], set = set });
            }
            return result;
        }

        static Dictionary<string, Kind> Names(GameObject[] prefabs)
        {
            var result = new Dictionary<string, Kind>();
            for (int i = 0; prefabs != null && i < prefabs.Length; i++)
            {
                DeadzoneSet set = prefabs[i] != null ? prefabs[i].GetComponent<DeadzoneSet>() : null;
                if (set != null) result[prefabs[i].name.Substring(prefabs[i].name.IndexOf("_l_", System.StringComparison.Ordinal) + 3)] = new Kind { prefab = prefabs[i], set = set };
            }
            return result;
        }

        static void Gather(PoiBuild b, PoiSite site, Dictionary<string, Kind> named, System.Random random, Dictionary<Vector2Int, DeadzoneSet> cells, List<Vector3> taken)
        {
            if (named.TryGetValue("vigia", out Kind tower))
            {
                for (int i = 0; i < towerTarget; i++)
                {
                    float angle = (i + 0.5f) * 360f / towerTarget;
                    for (int attempt = 0; attempt < 8; attempt++)
                    {
                        float turn = angle + Next(random, -4f, 4f) * attempt;
                        Vector2 point = Ring(site, turn, DeadzoneGround.wideRadius - 7f - Next(random, 0f, 2f));
                        if (!Open(b.terrain, site, point, tower.set.flat, taken)) continue;
                        if (Drop(b, site, tower, point, site.yaw + turn + 180f, cells, taken)) break;
                    }
                }
            }
            Piece[][] scenes = b.terrain.biome == Biome.Cavern ? cavernGroups : groups;
            int first = random.Next(scenes.Length);
            for (int i = 0; i < groupTarget; i++)
            {
                Piece[] group = scenes[(first + i) % scenes.Length];
                float angle = (i + Next(random, 0.2f, 0.8f)) * 360f / groupTarget;
                Vector2 middle = Ring(site, angle, i % 2 == 0 ? Next(random, 77f, 83f) : Next(random, 64f, 70f));
                float outward = site.yaw + angle;
                float radians = outward * Mathf.Deg2Rad;
                var ahead = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians));
                var side = new Vector2(ahead.y, -ahead.x);
                for (int k = 0; k < group.Length; k++)
                {
                    if (!named.TryGetValue(group[k].name, out Kind kind)) continue;
                    Vector2 point = middle + side * group[k].spot.x + ahead * group[k].spot.y;
                    if (Open(b.terrain, site, point, kind.set.flat, taken)) Drop(b, site, kind, point, outward + group[k].yaw, cells, taken);
                }
            }
        }

        static float Next(System.Random random, float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());

        static bool Open(TerrainGenerator terrain, PoiSite site, Vector2 point, float reach, List<Vector3> taken)
        {
            float distance = Vector2.Distance(point, site.center);
            if (distance < DeadzoneGround.flat + 0.5f + reach || distance > DeadzoneGround.wideRadius - 4f - reach) return false;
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
            bool small = Size(prefab) < bigSize;
            var index = new Vector2Int(Mathf.FloorToInt((position.x - site.center.x) / cellSize) + (small ? smallShift : 0), Mathf.FloorToInt((position.z - site.center.y) / cellSize));
            if (!cells.TryGetValue(index, out DeadzoneSet cell))
            {
                var host = new GameObject("Entulho " + index.x + " " + index.y) { layer = Layers.world };
                host.transform.SetParent(b.root, false);
                host.transform.position = new Vector3(site.center.x + (index.x - (small ? smallShift : 0) + 0.5f) * cellSize, site.level, site.center.y + (index.y + 0.5f) * cellSize);
                cells[index] = cell = host.AddComponent<DeadzoneSet>();
                cell.flat = cellSize * 0.4f;
                cell.weight = small ? 1f : 0f;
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

        static float Size(GameObject prefab)
        {
            float size = 0f;
            foreach (MeshFilter filter in prefab.GetComponentsInChildren<MeshFilter>(true)) if (filter.sharedMesh != null) size = Mathf.Max(size, filter.sharedMesh.bounds.size.magnitude);
            return size;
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
