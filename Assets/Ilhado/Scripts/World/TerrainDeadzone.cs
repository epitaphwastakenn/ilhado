using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const int guestAttempts = 26000;
        const int guestLimit = 48;
        const float guestSpread = 30f;
        const float guestBlend = 10f;
        const float guestReach = DeadzoneGround.flat + guestBlend;
        const float guestHush = DeadzoneGround.reach + 3f;
        const float guestRelief = 25f;

        struct GuestSpot
        {
            public Vector3 position;
            public float penalty;
            public int host;
        }

        readonly List<Vector3> guestSpots = new List<Vector3>();
        readonly List<int> guestHosts = new List<int>();
        readonly int[] guestRefusals = new int[6];
        readonly List<Obstacle> mutedObstacles = new List<Obstacle>();
        float[] naturalHeights;
        byte[] naturalPaint;
        PoiSite guestSite;
        int guestHost = -1;

        public System.Func<IReadOnlyList<Vector3>, int> guestChooser { get; set; }
        public IReadOnlyList<Vector3> guestCandidates => guestSpots;
        public int guestSlot { get; private set; } = -1;
        public string guestReport => "lugares " + guestSpots.Count + ", recusas: local " + guestRefusals[0] + ", lago " + guestRefusals[1] + ", caverna " + guestRefusals[2] + ", água " + guestRefusals[3] + ", relevo " + guestRefusals[4] + ", nível " + guestRefusals[5];

        void PlanDeadzone(PoiGenerator pois)
        {
            Deadzone.Clear();
            guestSpots.Clear();
            mutedObstacles.Clear();
            naturalHeights = null;
            naturalPaint = null;
            guestSite = null;
            guestHost = -1;
            guestSlot = -1;
            ClearDistricts();
            if (pois == null) return;
            IReadOnlyList<PoiSite> sites = pois.siteList;
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i].info.kind != PoiKind.DeadZone) continue;
                bool wide = worldGeneration >= 3;
                if (wide) CalmWide(sites[i]);
                StampDeadzone(sites[i]);
                if (wide) PlanWide(sites[i]);
                return;
            }
        }

        IEnumerator<LoadPause> PlaceGuest(int worldSeed, PoiGenerator pois)
        {
            if (worldGeneration != 1 || pois == null || guestChooser == null || !Deadzone.guestsAllowed || Deadzone.exists) yield break;
            yield return LoadPause.Work(() => CollectGuestSpots(worldSeed, pois));
            guestSlot = guestChooser(guestSpots);
            if (guestSlot < 0 || guestSlot >= guestSpots.Count) yield break;
            Vector3 spot = guestSpots[guestSlot];
            guestHost = guestHosts[guestSlot];
            naturalHeights = (float[])heights.Clone();
            naturalPaint = (byte[])paint.Clone();
            PoiRule rule = PoiCatalog.DeadZone(biome);
            guestSite = new PoiSite { rule = rule, level = spot.y, yaw = GuestYaw(spot), seed = WorldNoise.Combine(worldSeed, 41719) };
            guestSite.info = new PoiInfo { index = guestHost >= 0 ? guestHost : pois.pois.Count, kind = PoiKind.DeadZone, name = rule.names[0], position = spot, radius = DeadzoneGround.radius };
            Flatten(new TerrainPatch { center = guestSite.center, flatRadius = DeadzoneGround.flat, blend = guestBlend, height = spot.y, flatten = true });
            StampDeadzone(guestSite);
            if (surfaceHeights == null) yield break;
            EachZoneVertex(guestSite, DeadzoneGround.reach + step, (index, x, z, distance) => surfaceHeights[index] = heights[index]);
        }

        float GuestYaw(Vector3 spot)
        {
            float best = 190f * 190f;
            Vector2 toward = -new Vector2(spot.x, spot.z);
            var center = new Vector2(spot.x, spot.z);
            for (int r = 0; r < roads.Count; r++)
            {
                Vector2 segment = roads[r].end - roads[r].start;
                float t = Mathf.Clamp01(Vector2.Dot(center - roads[r].start, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
                Vector2 offset = roads[r].start + segment * t - center;
                if (offset.sqrMagnitude >= best || offset.sqrMagnitude < DeadzoneGround.radius * DeadzoneGround.radius) continue;
                best = offset.sqrMagnitude;
                toward = offset;
            }
            return Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg;
        }

        void CollectGuestSpots(int worldSeed, PoiGenerator pois)
        {
            guestSpots.Clear();
            guestHosts.Clear();
            System.Array.Clear(guestRefusals, 0, guestRefusals.Length);
            var random = new System.Random(WorldNoise.Combine(worldSeed, WorldNoise.StableHash("zona morta")));
            var found = new List<GuestSpot>();
            float limit = islandRadius * 0.98f - guestReach;
            for (int attempt = 0; attempt < guestAttempts; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = Mathf.Sqrt((float)random.NextDouble()) * limit;
                float jitter = (float)random.NextDouble();
                float x = Mathf.Cos(angle) * distance;
                float z = Mathf.Sin(angle) * distance;
                if (!GuestFits(x, z, pois, out float level, out float penalty, out int host)) continue;
                found.Add(new GuestSpot { position = new Vector3(x, level, z), penalty = penalty + jitter * 2f, host = host });
            }
            found.Sort((a, b) => a.penalty != b.penalty ? a.penalty.CompareTo(b.penalty) : a.position.x.CompareTo(b.position.x));
            for (int i = 0; i < found.Count && guestSpots.Count < guestLimit; i++)
            {
                Vector3 spot = found[i].position;
                bool apart = true;
                for (int k = 0; k < guestSpots.Count && apart; k++) apart = Sq(guestSpots[k].x - spot.x) + Sq(guestSpots[k].z - spot.z) >= guestSpread * guestSpread;
                if (!apart) continue;
                guestSpots.Add(spot);
                guestHosts.Add(found[i].host);
            }
        }

        bool Refuse(int cause)
        {
            guestRefusals[cause]++;
            return false;
        }

        bool GuestFits(float x, float z, PoiGenerator pois, out float level, out float penalty, out int host)
        {
            level = 0f;
            penalty = 0f;
            host = -1;
            const float reach = guestReach + 2f;
            var center = new Vector2(x, z);
            IReadOnlyList<PoiInfo> places = pois.pois;
            for (int i = 0; i < places.Count; i++)
            {
                PoiInfo place = places[i];
                float gap = Vector2.Distance(new Vector2(place.position.x, place.position.z), center) - place.radius;
                bool wild = place.kind == PoiKind.Camp || place.kind == PoiKind.SurvivorCamp;
                if (wild && host < 0 && gap + place.radius * 2f <= DeadzoneGround.radius + 4f)
                {
                    host = i;
                    penalty += 14f;
                    continue;
                }
                if (gap < guestReach) return Refuse(0);
                bool settled = place.kind == PoiKind.Town || place.kind == PoiKind.Village || place.kind == PoiKind.Trader;
                if (settled) penalty += Mathf.Clamp(170f - gap, 0f, 100f) * 0.3f;
            }
            for (int i = 0; i < terrainShape.pondCount; i++)
            {
                TerrainPond pond = terrainShape.Pond(i);
                if (Vector2.Distance(pond.center, center) < pond.radius + reach + 1f) return Refuse(1);
            }
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                CaveLayout cave = caveLayouts[c];
                float dx = Mathf.Max(0f, Mathf.Max(cave.minX - x, x - cave.maxX));
                float dz = Mathf.Max(0f, Mathf.Max(cave.minZ - z, z - cave.maxZ));
                if (dx * dx + dz * dz < Sq(reach + 2f)) return Refuse(2);
            }
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            float sum = 0f;
            int count = 0;
            for (int ringIndex = 0; ringIndex < 6; ringIndex++)
            {
                float distance = reach * ringIndex / 5f;
                int samples = ringIndex == 0 ? 1 : 8 + ringIndex * 3;
                for (int k = 0; k < samples; k++)
                {
                    float angle = (k + ringIndex * 0.31f) * Mathf.PI * 2f / samples;
                    float height = GetHeight(x + Mathf.Cos(angle) * distance, z + Mathf.Sin(angle) * distance);
                    if (height < seaLevel + 0.9f) return Refuse(3);
                    minimum = Mathf.Min(minimum, height);
                    maximum = Mathf.Max(maximum, height);
                    if (ringIndex == 5) continue;
                    sum += height;
                    count++;
                }
                if (maximum - minimum > guestRelief) return Refuse(4);
            }
            terrainShape.Sample(x, z, out TerrainTraits traits);
            if (traits.volcanic > 0.5f) return Refuse(4);
            float mean = sum / count;
            level = Mathf.Max(mean, seaLevel + DeadzoneGround.minimumLevel);
            if (level - mean > 6f) return Refuse(5);
            penalty += (maximum - minimum) * 1.6f + (level - mean) * 4f;
            for (int r = 0; r < roads.Count; r++)
            {
                if (roads[r].street) continue;
                Vector2 segment = roads[r].end - roads[r].start;
                float t = Mathf.Clamp01(Vector2.Dot(center - roads[r].start, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
                float distance = Vector2.Distance(roads[r].start + segment * t, center) - roads[r].width * 0.5f;
                if (distance < reach) penalty += 6f + (reach - distance) * 0.12f;
            }
            return true;
        }

        delegate void ZoneVertex(int index, float x, float z, float distance);

        void EachZoneVertex(PoiSite site, float reach, ZoneVertex visit)
        {
            Vector2 center = site.center;
            float radians = site.yaw * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            int minI = Mathf.Clamp(Mathf.FloorToInt((center.x - reach - origin) / step), 0, verts - 1);
            int maxI = Mathf.Clamp(Mathf.CeilToInt((center.x + reach - origin) / step), 0, verts - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((center.y - reach - origin) / step), 0, verts - 1);
            int maxJ = Mathf.Clamp(Mathf.CeilToInt((center.y + reach - origin) / step), 0, verts - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    float dx = origin + i * step - center.x;
                    float dz = origin + j * step - center.y;
                    float distance = Mathf.Sqrt(dx * dx + dz * dz);
                    if (distance <= reach) visit(j * verts + i, dx * cos - dz * sin, dx * sin + dz * cos, distance);
                }
            }
        }

        void StampDeadzone(PoiSite site)
        {
            float size = worldGeneration >= 3 ? DeadzoneGround.wideRadius : DeadzoneGround.radius;
            Deadzone.Place(site.info.position, size, site.yaw, biome);
            DeadzoneSet set = MainSet();
            if (set != null && set.pits.Length > 0) EachZoneVertex(site, DeadzoneGround.dryReach, (index, x, z, distance) => heights[index] += set.ReliefAt(x, z));
            PaintZone(site.center, size);
        }

        public bool DryAt(float x, float z)
        {
            if (!Deadzone.exists) return false;
            Vector3 middle = Deadzone.center;
            return Sq(x - middle.x) + Sq(z - middle.z) < DeadzoneGround.dryReach * DeadzoneGround.dryReach;
        }

        public float WaterLevelAt(float x, float z) => DryAt(x, z) ? seaLevel - 1000f : seaLevel;

        float[] LandHeights()
        {
            if (!Deadzone.exists) return heights;
            var land = (float[])heights.Clone();
            var place = new PoiSite { yaw = Deadzone.yaw, info = new PoiInfo { position = Deadzone.center } };
            EachZoneVertex(place, DeadzoneGround.dryReach, (index, x, z, distance) => land[index] = Mathf.Max(land[index], seaLevel + 3f));
            return land;
        }

        void TintDeadzone()
        {
            if (!Deadzone.exists) return;
            Vector3 center = Deadzone.center;
            float reach = Deadzone.radius + 20f;
            for (int i = 0; i < annexSites.Count; i++) reach = Mathf.Max(reach, Deadzone.Distance(annexSites[i].info.position) + annexSites[i].info.radius + annexHalo + 6f);
            int minI = Mathf.Clamp(Mathf.FloorToInt((center.x - reach - origin) / step), 0, cells - 1);
            int maxI = Mathf.Clamp(Mathf.FloorToInt((center.x + reach - origin) / step), 0, cells - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((center.z - reach - origin) / step), 0, cells - 1);
            int maxJ = Mathf.Clamp(Mathf.FloorToInt((center.z + reach - origin) / step), 0, cells - 1);
            Parallel.For(minJ, maxJ + 1, j =>
            {
                for (int i = minI; i <= maxI; i++)
                {
                    float x = origin + (i + 0.5f) * step;
                    float z = origin + (j + 0.5f) * step;
                    int cell = j * cells + i;
                    Vector3 own = groundColors[cell];
                    float noise = paintNoise.Sample01(x * 0.045f + 91f, z * 0.045f + 17f);
                    float detail = paintNoise.Sample01(x * 0.19f + 5f, z * 0.19f + 77f);
                    var natural = new Color(own.x, own.y, own.z);
                    var point = new Vector2(x, z);
                    float weight = WideWeight(point, noise);
                    float worn = 1f - DeadzoneGround.Step(-0.4f, 1.8f, DeadzonePathDistance(point) + (detail - 0.5f) * 1.4f);
                    if (weight <= 0f && worn <= 0f) continue;
                    Color tinted = DeadzoneGround.WideTint(biome, natural, noise, detail, weight, worn * 0.85f);
                    groundColors[cell] = new Vector3(tinted.r, tinted.g, tinted.b);
                }
            });
        }

        public void DressEarth(MeshFilter filter)
        {
            if (filter == null || filter.sharedMesh == null || groundMaterial == null) return;
            Mesh mesh = Instantiate(filter.sharedMesh);
            mesh.name = "TerraDaZona";
            Vector3[] points = mesh.vertices;
            var uvs = new Vector2[points.Length];
            Transform place = filter.transform;
            for (int i = 0; i < points.Length; i++) uvs[i] = GroundUv(place.TransformPoint(points[i]));
            mesh.SetUVs(0, uvs);
            ownedAssets.Add(mesh);
            filter.sharedMesh = mesh;
            if (filter.TryGetComponent(out MeshRenderer skin)) skin.sharedMaterial = groundMaterial;
        }

        IEnumerator<LoadPause> ScatterAround(int worldSeed, PoiGenerator pois)
        {
            if (naturalHeights == null)
            {
                yield return LoadPause.Run(Scatter(worldSeed, pois));
                yield break;
            }
            float[] stamped = heights;
            byte[] painted = paint;
            heights = naturalHeights;
            paint = naturalPaint;
            try
            {
                yield return LoadPause.Run(Scatter(worldSeed, pois));
            }
            finally
            {
                heights = stamped;
                paint = painted;
                naturalHeights = null;
                naturalPaint = null;
                UnmuteObstacles();
                pois.AdoptGuest(guestSite, guestHost);
                for (int i = 0; i < annexSites.Count; i++) pois.AdoptGuest(annexSites[i], -1);
            }
        }

        bool Hushed(float x, float z)
        {
            if (HushedByAnnex(x, z)) return true;
            if (guestSite == null) return false;
            Vector2 center = guestSite.center;
            return Sq(x - center.x) + Sq(z - center.y) < guestHush * guestHush;
        }

        void MuteFootprint(float x, float y, float z, float footprint, Vector2 axis, float reachAlong)
        {
            int segments = Segments(footprint, reachAlong);
            for (int s = 0; s < segments; s++)
            {
                float offset = SegmentOffset(s, segments, reachAlong);
                mutedObstacles.Add(new Obstacle { position = new Vector3(x + axis.x * offset, y, z + axis.y * offset), radius = Mathf.Min(footprint, 4f) });
            }
        }

        void UnmuteObstacles()
        {
            for (int i = 0; i < mutedObstacles.Count; i++)
            {
                Obstacle muted = mutedObstacles[i];
                List<Obstacle> cell = obstacleCells[ObstacleCell(muted.position.z) * obstacleGridSize + ObstacleCell(muted.position.x)];
                if (cell == null) continue;
                for (int k = cell.Count - 1; k >= 0; k--)
                {
                    if (cell[k].position != muted.position || cell[k].radius != muted.radius) continue;
                    cell.RemoveAt(k);
                    obstacleCount--;
                    break;
                }
            }
            mutedObstacles.Clear();
        }
    }
}
