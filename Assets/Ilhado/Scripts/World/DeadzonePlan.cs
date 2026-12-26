using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct DeadzoneDistrict
    {
        public GameObject prefab;
        public DeadzoneSet set;
        public Vector3 position;
        public float yaw;
        public float flat;
        public int danger;
        public int host;

        public Vector2 center => new Vector2(position.x, position.z);
        public Vector2 forward => new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
    }

    public sealed class DeadzonePath
    {
        public readonly List<Vector2> points = new List<Vector2>();
        public float width = 3.4f;

        public float Distance(Vector2 point)
        {
            float best = float.MaxValue;
            for (int i = 1; i < points.Count; i++) best = Mathf.Min(best, SquareTo(i, point, out _));
            return Mathf.Sqrt(best);
        }

        public float SquareTo(int index, Vector2 point, out float along)
        {
            Vector2 start = points[index - 1];
            Vector2 segment = points[index] - start;
            along = Mathf.Clamp01(Vector2.Dot(point - start, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
            return (start + segment * along - point).sqrMagnitude;
        }
    }

    public partial class TerrainGenerator
    {
        public const string annexLayout = "anexo";
        const float padBlend = 7f;
        const float annexBlend = 9f;
        const float annexHalo = 16f;
        const float pathStep = 2.5f;
        const float steepest = 0.42f;
        const int annexAttempts = 900;
        const float placeDrift = 0.8f;
        static readonly float[] placeAngles = { 90f, 180f, 270f };

        readonly List<DeadzoneDistrict> zoneDistricts = new List<DeadzoneDistrict>();
        readonly List<DeadzonePath> zonePaths = new List<DeadzonePath>();
        readonly List<PoiSite> annexSites = new List<PoiSite>();
        readonly List<Vector3> zonePuddles = new List<Vector3>();

        public IReadOnlyList<DeadzoneDistrict> deadzoneDistricts => zoneDistricts;
        public IReadOnlyList<DeadzonePath> deadzonePaths => zonePaths;
        public System.Func<IReadOnlyList<DeadzoneDistrict>, int> annexChooser { get; set; }

        void ClearDistricts()
        {
            zoneDistricts.Clear();
            zonePaths.Clear();
            annexSites.Clear();
            zonePuddles.Clear();
        }

        public void AddDeadzonePuddle(Vector2 point, float reach) => zonePuddles.Add(new Vector3(point.x, point.y, reach));

        public float DeadzonePathDistance(Vector2 point)
        {
            float best = float.MaxValue;
            for (int i = 0; i < zonePaths.Count; i++) best = Mathf.Min(best, zonePaths[i].Distance(point) - zonePaths[i].width * 0.5f);
            return best;
        }

        public float DeadGrass(float x, float z, float thick)
        {
            var point = new Vector2(x, z);
            if (Vector2.Distance(point, new Vector2(Deadzone.center.x, Deadzone.center.z)) < DeadzoneGround.flat + 1f) return 0f;
            for (int i = 0; i < zonePuddles.Count; i++)
            {
                if (Vector2.Distance(point, new Vector2(zonePuddles[i].x, zonePuddles[i].y)) < zonePuddles[i].z) return 0f;
            }
            float share = biome == Biome.Island ? 0.85f : biome == Biome.Tundra ? 0.42f : biome == Biome.Cavern ? 0.12f : 0.36f;
            for (int i = 0; i < zoneDistricts.Count; i++)
            {
                DeadzoneDistrict district = zoneDistricts[i];
                float distance = Vector2.Distance(point, district.center);
                if (distance > district.flat) continue;
                Vector3 local = Quaternion.Euler(0f, -district.yaw, 0f) * new Vector3(x - district.position.x, 0f, z - district.position.z);
                if (district.set.ReliefAt(local.x, local.z) < -0.05f) return 0f;
                share *= DeadzoneGround.Step(district.flat * 0.35f, district.flat, distance);
                break;
            }
            share *= 0.05f + 0.95f * thick;
            return share < 0.02f ? 0f : share * DeadzoneGround.Step(0f, 1.1f, DeadzonePathDistance(point));
        }

        static List<DeadzoneDistrict> DistrictTypes(Biome biome, bool gate)
        {
            var result = new List<DeadzoneDistrict>();
            DeadzoneLibrary library = DeadzoneLibrary.instance;
            GameObject[] prefabs = library != null ? library.PlacesFor(biome).districts : null;
            for (int i = 0; prefabs != null && i < prefabs.Length; i++)
            {
                DeadzoneSet set = prefabs[i] != null ? prefabs[i].GetComponent<DeadzoneSet>() : null;
                if (set != null && set.gate == gate && set.flat <= DeadzoneGround.placeFlat + 0.1f) result.Add(new DeadzoneDistrict { prefab = prefabs[i], set = set, flat = set.flat, danger = set.danger, host = i });
            }
            return result;
        }

        void CalmWide(PoiSite site)
        {
            float level = site.level;
            float worst = 0.01f;
            EachZoneVertex(site, DeadzoneGround.wideCalm, (index, x, z, distance) => worst = Mathf.Max(worst, Mathf.Abs(heights[index] - level)));
            float keep = Mathf.Min(1f, DeadzoneGround.wideRelief / worst);
            float floor = seaLevel + 2f;
            EachZoneVertex(site, DeadzoneGround.wideReach, (index, x, z, distance) =>
            {
                float weight = 1f - DeadzoneGround.Step(DeadzoneGround.wideCalm, DeadzoneGround.wideReach, distance);
                float calm = level + (heights[index] - level) * Mathf.Lerp(1f, keep, weight);
                heights[index] = distance < DeadzoneGround.wideRadius ? Mathf.Max(calm, floor) : calm;
            });
        }

        void PlanWide(PoiSite site)
        {
            List<DeadzoneDistrict> gates = DistrictTypes(biome, true);
            List<DeadzoneDistrict> types = DistrictTypes(biome, false);
            var random = new System.Random(WorldNoise.Combine(site.seed, 90217));
            for (int i = types.Count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (types[i], types[other]) = (types[other], types[i]);
            }
            if (gates.Count > 0) Settle(site, gates[random.Next(gates.Count)], 0f, DeadzoneGround.placeReach, 0f);
            for (int i = 0; types.Count > 0 && i < placeAngles.Length; i++) Settle(site, types[i % types.Count], placeAngles[i] + ((float)random.NextDouble() * 2f - 1f) * 9f, DeadzoneGround.placeReach + ((float)random.NextDouble() * 2f - 1f) * 1.5f, ((float)random.NextDouble() * 2f - 1f) * 10f);
            for (int i = 0; i < zoneDistricts.Count; i++) Pad(zoneDistricts[i], padBlend);
            PlanWidePaths(site, gates.Count > 0);
            for (int i = 0; i < zonePaths.Count; i++) CarvePath(site, zonePaths[i]);
            for (int i = 0; i < zoneDistricts.Count; i++) Dig(zoneDistricts[i]);
        }

        void Settle(PoiSite site, DeadzoneDistrict district, float angle, float reach, float swing)
        {
            Vector2 center = site.center + ZonePoint(site, angle, reach);
            district.yaw = site.yaw + angle + (district.set.gate ? 0f : 180f) + swing;
            float sum = 0f;
            int count = 0;
            for (int ringIndex = 0; ringIndex < 4; ringIndex++)
            {
                int samples = ringIndex == 0 ? 1 : ringIndex * 8;
                for (int k = 0; k < samples; k++)
                {
                    float around = k * Mathf.PI * 2f / samples;
                    float distance = district.flat * ringIndex / 3f;
                    sum += GetHeight(center.x + Mathf.Cos(around) * distance, center.y + Mathf.Sin(around) * distance);
                    count++;
                }
            }
            district.position = new Vector3(center.x, Mathf.Max(Mathf.Clamp(sum / count, site.level - placeDrift, site.level + placeDrift), seaLevel + 1.6f + district.set.depth), center.y);
            zoneDistricts.Add(district);
        }

        static Vector2 ZonePoint(PoiSite site, float angle, float reach)
        {
            float radians = (site.yaw + angle) * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * reach;
        }

        void Pad(DeadzoneDistrict district, float blend) => Flatten(new TerrainPatch { center = district.center, flatRadius = district.flat, blend = blend, height = district.position.y, flatten = true });

        void Dig(DeadzoneDistrict district)
        {
            if (district.set.pits.Length == 0) return;
            var place = new PoiSite { yaw = district.yaw, info = new PoiInfo { position = district.position } };
            EachZoneVertex(place, district.flat + 4f, (index, x, z, distance) => heights[index] += district.set.ReliefAt(x, z));
        }

        void PlanWidePaths(PoiSite site, bool gate)
        {
            var ring = new List<Vector2>();
            for (int i = 0; i < zoneDistricts.Count; i++)
            {
                DeadzoneDistrict district = zoneDistricts[i];
                Vector2 front = district.set.gate ? -district.forward : district.forward;
                Vector2 point = district.center + front * (district.flat + 1f) - site.center;
                ring.Add(new Vector2(Mathf.Repeat(Mathf.Atan2(point.x, point.y) * Mathf.Rad2Deg - site.yaw, 360f), point.magnitude));
            }
            DeadzoneSet main = MainSet();
            float frontReach = DeadzoneGround.flat - 8f;
            for (int i = 0; main != null && i < main.entries.Length; i++)
            {
                Vector3 entry = main.entries[i].position;
                if (Mathf.Abs(Mathf.Atan2(entry.x, entry.z) * Mathf.Rad2Deg) < 25f) frontReach = Mathf.Min(frontReach, new Vector2(entry.x, entry.z).magnitude + 1.5f);
            }
            if (gate)
            {
                DeadzoneDistrict post = zoneDistricts[0];
                AddZonePath(5f, site.center + ZonePoint(site, 0f, DeadzoneGround.wideRadius + 6f), post.center + post.forward * (post.flat - 2f));
                AddZonePath(5f, post.center - post.forward * (post.flat - 2f), site.center + ZonePoint(site, 0f, frontReach));
            }
            else AddZonePath(5f, site.center + ZonePoint(site, 0f, DeadzoneGround.wideRadius + 6f), site.center + ZonePoint(site, 0f, frontReach));
            if (ring.Count == 0) return;
            var ordered = new List<Vector2>(ring);
            ordered.Sort((a, b) => a.x.CompareTo(b.x));
            for (int i = 0; i < ordered.Count; i++)
            {
                Vector2 from = ordered[i];
                Vector2 to = ordered[(i + 1) % ordered.Count];
                float turn = Mathf.Repeat(to.x - from.x, 360f);
                if (turn > 125f || ordered.Count < 2) continue;
                var path = new DeadzonePath();
                int count = Mathf.Max(3, Mathf.RoundToInt(turn / 7f));
                for (int k = 0; k <= count; k++)
                {
                    float t = k / (float)count;
                    float swell = Mathf.Sin(t * Mathf.PI) * (3f + 2f * Mathf.Sin(i * 2.4f)) + Mathf.Sin(t * Mathf.PI * 3f + i) * Mathf.Sin(t * Mathf.PI) * 1.6f;
                    path.points.Add(site.center + ZonePoint(site, from.x + turn * t, Mathf.Min(Mathf.Lerp(from.y, to.y, t) + swell, DeadzoneGround.wideRadius - 6f)));
                }
                zonePaths.Add(path);
            }
            for (int m = 0; main != null && m < main.entries.Length; m++)
            {
                Vector3 entry = main.entries[m].position;
                float reach = new Vector2(entry.x, entry.z).magnitude;
                float angle = Mathf.Atan2(entry.x, entry.z) * Mathf.Rad2Deg;
                if (Mathf.Abs(angle) < 25f) continue;
                float yaw = main.entries[m].yaw * Mathf.Deg2Rad;
                var outer = new Vector2(entry.x + Mathf.Sin(yaw) * 6f, entry.z + Mathf.Cos(yaw) * 6f);
                int pick = 0;
                for (int i = 1; i < ordered.Count; i++) if (Mathf.Abs(Mathf.DeltaAngle(ordered[i].x, angle)) < Mathf.Abs(Mathf.DeltaAngle(ordered[pick].x, angle))) pick = i;
                float leave = Mathf.Atan2(outer.x, outer.y) * Mathf.Rad2Deg;
                float ringReach = Mathf.Max(DeadzoneGround.flat + 3f, outer.magnitude);
                float turn = Mathf.DeltaAngle(leave, ordered[pick].x);
                var path = new DeadzonePath { width = Mathf.Clamp(main.entries[m].size.x, 2.8f, 5f) };
                path.points.Add(site.center + ZonePoint(site, angle, reach));
                path.points.Add(site.center + ZonePoint(site, leave, outer.magnitude));
                int count = Mathf.Max(2, Mathf.RoundToInt(Mathf.Abs(turn) / 9f));
                for (int k = 1; k <= count; k++)
                {
                    float t = k / (float)count;
                    path.points.Add(site.center + ZonePoint(site, leave + turn * t, Mathf.Lerp(ringReach, ordered[pick].y, t * t)));
                }
                zonePaths.Add(path);
            }
        }

        DeadzoneSet MainSet()
        {
            GameObject prefab = DeadzoneLibrary.instance != null ? DeadzoneLibrary.instance.SetFor(biome) : null;
            return prefab != null ? prefab.GetComponent<DeadzoneSet>() : null;
        }

        void AddZonePath(float width, Vector2 from, Vector2 to)
        {
            var path = new DeadzonePath { width = width };
            int count = Mathf.Max(2, Mathf.RoundToInt(Vector2.Distance(from, to) / 8f));
            for (int i = 0; i <= count; i++) path.points.Add(Vector2.Lerp(from, to, i / (float)count));
            zonePaths.Add(path);
        }

        void CarvePath(PoiSite site, DeadzonePath path)
        {
            var samples = new DeadzonePath { width = path.width };
            for (int i = 1; i < path.points.Count; i++)
            {
                int count = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(path.points[i - 1], path.points[i]) / pathStep));
                for (int k = i == 1 ? 0 : 1; k <= count; k++) samples.points.Add(Vector2.Lerp(path.points[i - 1], path.points[i], k / (float)count));
            }
            int total = samples.points.Count;
            var profile = new float[total];
            var next = new float[total];
            for (int i = 0; i < total; i++) profile[i] = GetHeight(samples.points[i].x, samples.points[i].y);
            for (int pass = 0; pass < 14; pass++)
            {
                for (int i = 0; i < total; i++) next[i] = i == 0 || i == total - 1 ? profile[i] : profile[i - 1] * 0.25f + profile[i] * 0.5f + profile[i + 1] * 0.25f;
                (profile, next) = (next, profile);
            }
            if (path == zonePaths[0])
            {
                for (int i = total - 2; i >= 0; i--)
                {
                    float rise = steepest * Vector2.Distance(samples.points[i], samples.points[i + 1]);
                    profile[i] = Mathf.Clamp(profile[i], profile[i + 1] - rise, profile[i + 1] + rise);
                }
            }
            float half = path.width * 0.5f + 0.8f;
            const float fade = 6f;
            Vector2 low = samples.points[0];
            Vector2 high = low;
            for (int i = 1; i < total; i++)
            {
                low = Vector2.Min(low, samples.points[i]);
                high = Vector2.Max(high, samples.points[i]);
            }
            float reach = half + fade;
            int minI = Mathf.Clamp(Mathf.FloorToInt((low.x - reach - origin) / step), 0, verts - 1);
            int maxI = Mathf.Clamp(Mathf.CeilToInt((high.x + reach - origin) / step), 0, verts - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((low.y - reach - origin) / step), 0, verts - 1);
            int maxJ = Mathf.Clamp(Mathf.CeilToInt((high.y + reach - origin) / step), 0, verts - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    var point = new Vector2(origin + i * step, origin + j * step);
                    float best = reach * reach;
                    float height = 0f;
                    for (int s = 1; s < total; s++)
                    {
                        float square = samples.SquareTo(s, point, out float along);
                        if (square >= best) continue;
                        best = square;
                        height = Mathf.Lerp(profile[s - 1], profile[s], along);
                    }
                    if (best >= reach * reach) continue;
                    float weight = 1f - DeadzoneGround.Step(half, reach, Mathf.Sqrt(best));
                    weight *= DeadzoneGround.Step(DeadzoneGround.flat, DeadzoneGround.radius, Vector2.Distance(point, site.center));
                    for (int d = 0; d < zoneDistricts.Count; d++) weight *= DeadzoneGround.Step(zoneDistricts[d].flat - 1f, zoneDistricts[d].flat + 4f, Vector2.Distance(point, zoneDistricts[d].center));
                    int index = j * verts + i;
                    heights[index] = Mathf.Lerp(heights[index], height, weight);
                }
            }
        }

        void PlaceAnnexes(int worldSeed, PoiGenerator pois)
        {
            if (worldGeneration >= 3 || pois == null || annexChooser == null || !Deadzone.guestsAllowed || !Deadzone.exists) return;
            List<DeadzoneDistrict> spots = CollectAnnexes(worldSeed, pois);
            int mask = annexChooser(spots);
            if (mask <= 0) return;
            for (int i = 0; i < spots.Count && i < 31; i++)
            {
                if ((mask & 1 << i) != 0) zoneDistricts.Add(spots[i]);
            }
            if (zoneDistricts.Count == 0) return;
            if (naturalHeights == null)
            {
                naturalHeights = (float[])heights.Clone();
                naturalPaint = (byte[])paint.Clone();
            }
            for (int i = 0; i < zoneDistricts.Count; i++)
            {
                DeadzoneDistrict district = zoneDistricts[i];
                float halo = district.flat + annexHalo;
                Pad(district, annexBlend);
                Dig(district);
                Deadzone.Annex(district.position, halo);
                PaintZone(district.center, district.flat + 6f);
                var rule = new PoiRule { kind = PoiKind.DeadZone, names = new[] { district.set.title } };
                var site = new PoiSite { rule = rule, level = district.position.y, yaw = district.yaw, seed = WorldNoise.Combine(worldSeed, 51721 + district.host), theme = district.host, layout = annexLayout };
                site.info = new PoiInfo { index = -1, kind = PoiKind.DeadZone, name = district.set.title, position = district.position, radius = district.flat };
                annexSites.Add(site);
                Vector2 toward = (new Vector2(Deadzone.center.x, Deadzone.center.z) - district.center).normalized;
                float gap = Vector2.Distance(new Vector2(Deadzone.center.x, Deadzone.center.z), district.center);
                AddZonePath(3f, district.center + toward * (district.flat - 2f), district.center + toward * (gap - DeadzoneGround.flat));
                if (surfaceHeights != null) EachZoneVertex(site, district.flat + annexBlend + step, (index, x, z, distance) => surfaceHeights[index] = heights[index]);
            }
        }

        List<DeadzoneDistrict> CollectAnnexes(int worldSeed, PoiGenerator pois)
        {
            var found = new List<DeadzoneDistrict>();
            List<DeadzoneDistrict> types = DistrictTypes(biome, false);
            types.Sort((a, b) => a.flat != b.flat ? b.flat.CompareTo(a.flat) : a.host.CompareTo(b.host));
            var random = new System.Random(WorldNoise.Combine(worldSeed, WorldNoise.StableHash("anexos da zona")));
            for (int i = 0; i < types.Count; i++)
            {
                DeadzoneDistrict district = types[i];
                float best = float.MaxValue;
                Vector3 pick = Vector3.zero;
                for (int attempt = 0; attempt < annexAttempts; attempt++)
                {
                    float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                    float reach = DeadzoneGround.radius + district.flat + 5f + (float)random.NextDouble() * 24f;
                    float x = Deadzone.center.x + Mathf.Sin(angle) * reach;
                    float z = Deadzone.center.z + Mathf.Cos(angle) * reach;
                    if (!AnnexFits(x, z, district.flat, district.set.depth, pois, found, out float level, out float penalty)) continue;
                    penalty += (reach - DeadzoneGround.radius - district.flat) * 0.12f;
                    if (penalty >= best) continue;
                    best = penalty;
                    pick = new Vector3(x, level, z);
                }
                if (best == float.MaxValue) continue;
                district.position = pick;
                district.yaw = Mathf.Atan2(Deadzone.center.x - pick.x, Deadzone.center.z - pick.z) * Mathf.Rad2Deg;
                found.Add(district);
            }
            return found;
        }

        bool AnnexFits(float x, float z, float flat, float depth, PoiGenerator pois, List<DeadzoneDistrict> taken, out float level, out float penalty)
        {
            level = 0f;
            penalty = 0f;
            float reach = flat + annexBlend;
            var center = new Vector2(x, z);
            if (center.magnitude > islandRadius * 0.97f - reach) return false;
            for (int i = 0; i < taken.Count; i++)
            {
                if (Vector2.Distance(taken[i].center, center) < taken[i].flat + flat + 8f) return false;
            }
            IReadOnlyList<PoiInfo> places = pois.pois;
            for (int i = 0; i < places.Count; i++)
            {
                if (places[i].kind == PoiKind.DeadZone) continue;
                if (Vector2.Distance(new Vector2(places[i].position.x, places[i].position.z), center) < places[i].radius + reach + 10f) return false;
            }
            if (RoadWithin(center, reach + 4f) || NearRoad(x, z, reach + 6f)) return false;
            for (int i = 0; i < terrainShape.pondCount; i++)
            {
                TerrainPond pond = terrainShape.Pond(i);
                if (Vector2.Distance(pond.center, center) < pond.radius + reach + 2f) return false;
            }
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                CaveLayout cave = caveLayouts[c];
                float dx = Mathf.Max(0f, Mathf.Max(cave.minX - x, x - cave.maxX));
                float dz = Mathf.Max(0f, Mathf.Max(cave.minZ - z, z - cave.maxZ));
                if (dx * dx + dz * dz < Sq(reach + 4f)) return false;
            }
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            float sum = 0f;
            int count = 0;
            for (int ringIndex = 0; ringIndex < 5; ringIndex++)
            {
                int samples = ringIndex == 0 ? 1 : 6 + ringIndex * 4;
                for (int k = 0; k < samples; k++)
                {
                    float angle = (k + ringIndex * 0.37f) * Mathf.PI * 2f / samples;
                    float height = GetHeight(x + Mathf.Cos(angle) * reach * ringIndex / 4f, z + Mathf.Sin(angle) * reach * ringIndex / 4f);
                    if (height < seaLevel + 1.3f) return false;
                    minimum = Mathf.Min(minimum, height);
                    maximum = Mathf.Max(maximum, height);
                    if (ringIndex == 4) continue;
                    sum += height;
                    count++;
                }
                if (maximum - minimum > 12f) return false;
            }
            terrainShape.Sample(x, z, out TerrainTraits traits);
            if (traits.volcanic > 0.5f) return false;
            level = Mathf.Max(sum / count, seaLevel + 1.4f + depth);
            float raise = level - sum / count;
            if (raise > 2.6f) return false;
            penalty = maximum - minimum + raise * 3f;
            return true;
        }

        void PaintZone(Vector2 center, float size)
        {
            int minI = Mathf.Clamp(Mathf.FloorToInt((center.x - size - origin) / step), 0, cells - 1);
            int maxI = Mathf.Clamp(Mathf.FloorToInt((center.x + size - origin) / step), 0, cells - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((center.y - size - origin) / step), 0, cells - 1);
            int maxJ = Mathf.Clamp(Mathf.FloorToInt((center.y + size - origin) / step), 0, cells - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    float dx = origin + (i + 0.5f) * step - center.x;
                    float dz = origin + (j + 0.5f) * step - center.y;
                    if (dx * dx + dz * dz < size * size) paint[j * cells + i] = (byte)GroundStyle.DeadZone;
                }
            }
        }

        bool HushedByAnnex(float x, float z)
        {
            for (int i = 0; i < annexSites.Count; i++)
            {
                Vector2 center = annexSites[i].center;
                if (Sq(x - center.x) + Sq(z - center.y) < Sq(annexSites[i].info.radius + annexBlend + 2f)) return true;
            }
            return false;
        }

        float WideWeight(Vector2 point, float noise)
        {
            float ragged = (noise - 0.5f) * 18f;
            float weight = Deadzone.wide ? 1f - DeadzoneGround.Step(DeadzoneGround.wideRadius - 14f, DeadzoneGround.wideRadius + 8f, Vector2.Distance(point, new Vector2(Deadzone.center.x, Deadzone.center.z)) + ragged) : 1f - DeadzoneGround.Step(50f, 67f, Vector2.Distance(point, new Vector2(Deadzone.center.x, Deadzone.center.z)) + ragged);
            for (int i = 0; i < annexSites.Count; i++)
            {
                float flat = annexSites[i].info.radius;
                weight = Mathf.Max(weight, 1f - DeadzoneGround.Step(flat, flat + annexHalo, Vector2.Distance(point, annexSites[i].center) + ragged * 0.5f));
            }
            return weight;
        }
    }
}
