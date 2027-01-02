using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float mooring = 0.55f;
        const float regionCell = 9f;
        const int featureNodes = 900000000;

        readonly List<Vector3> anchors = new List<Vector3>();
        readonly Dictionary<Mesh, AbismoSprig> sprigByMesh = new Dictionary<Mesh, AbismoSprig>();
        readonly Dictionary<ScatterZone, List<Vector2>> regions = new Dictionary<ScatterZone, List<Vector2>>();
        AbismoFloraLibrary cavernFlora;
        CavernLume lume;
        SprigField sprigField;

        public int featureCount { get; private set; }

        void BeginCavern()
        {
            anchors.Clear();
            sprigByMesh.Clear();
            regions.Clear();
            featureCount = 0;
            lume = null;
            sprigField = null;
            cavernFlora = biome == Biome.Cavern ? AbismoFloraLibrary.instance : null;
            if (cavernFlora == null) return;
            for (int i = 0; i < cavernFlora.sprigs.Length; i++) sprigByMesh[cavernFlora.sprigs[i].near] = cavernFlora.sprigs[i];
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || scatterBackdrop) return;
            lume = CavernLume.Raise(this, propsRoot);
            sprigField = SprigField.Raise(this, propsRoot);
        }

        IEnumerator<LoadPause> FinishCavern(int worldSeed, PoiGenerator pois)
        {
            yield return LoadPause.Run(DressCliffs(worldSeed, pois));
            HangRoots(worldSeed);
            yield return LoadPause.slice;
            if (lume != null) yield return LoadPause.Work(lume.Cast);
            if (sprigField != null) sprigField.Finish(Game.building != null && Game.building.count > 0 ? IsBuiltOver : null);
        }

        void Companion(ScatterRule rule, System.Random random, out float x, out float z)
        {
            Vector3 anchor = anchors[random.Next(anchors.Count)];
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            float share = (float)random.NextDouble();
            float reach = anchor.z + Mathf.Lerp(rule.companion.x, rule.companion.y, share * share);
            x = anchor.x + Mathf.Cos(angle) * reach;
            z = anchor.y + Mathf.Sin(angle) * reach;
        }

        float CavernShare(ScatterZone zone, float x, float z, float height)
        {
            if (terrainShape.CavernWallAt(x, z) > 0.2f) return 0f;
            float nadir = terrainShape.NadirAt(x, z);
            float alive = 1f - Mathf.SmoothStep(0f, 1f, nadir * 1.7f);
            if (zone == ScatterZone.Scorched) return nadir;
            if (zone == ScatterZone.Anywhere) return Mathf.Lerp(0.35f, 1f, alive);
            if (alive <= 0.01f) return 0f;
            float fungus = terrainShape.FungusAt(x, z);
            float geode = terrainShape.GeodeAt(x, z);
            switch (zone)
            {
                case ScatterZone.Grove: return fungus * alive;
                case ScatterZone.Geodes: return geode * alive;
                case ScatterZone.LakeSide: return Mathf.Clamp01((8.5f - height) / 4f) * Mathf.Clamp01((320f - Mathf.Sqrt(x * x + z * z)) / 60f) * alive;
                case ScatterZone.Terraces: return Mathf.Clamp01((height - 17f) / 9f) * (1f - geode) * (1f - fungus) * alive;
                case ScatterZone.Wilds: return (1f - fungus) * (1f - geode) * alive;
                case ScatterZone.Settled: return Settled(x, z) * alive;
                default: return alive;
            }
        }

        float Settled(float x, float z)
        {
            float best = 0f;
            IReadOnlyList<CavernSite> sites = terrainShape.cavernSites;
            for (int i = 0; i < sites.Count; i++)
            {
                string id = sites[i].id;
                if (id != "vila" && id != "cidadela" && id != "ponte" && id != "afundado" && id != "arena" && id != "mercador") continue;
                float dx = x - sites[i].center.x;
                float dz = z - sites[i].center.y;
                float gap = Mathf.Sqrt(dx * dx + dz * dz) - sites[i].radius;
                if (gap < 0f || gap > 78f) continue;
                best = Mathf.Max(best, 1f - gap / 78f);
            }
            return best;
        }

        List<Vector2> RegionOf(ScatterZone zone)
        {
            if (zone < ScatterZone.Grove) return null;
            if (regions.TryGetValue(zone, out List<Vector2> cells)) return cells;
            regions[zone] = cells = new List<Vector2>(512);
            float limit = islandRadius + regionCell;
            for (float z = -limit; z < limit; z += regionCell)
            {
                for (float x = -limit; x < limit; x += regionCell)
                {
                    if (x * x + z * z > limit * limit) continue;
                    float most = 0f;
                    for (int k = 0; k < 5; k++)
                    {
                        float px = x + (k == 4 ? 0.5f : k % 2) * regionCell;
                        float pz = z + (k == 4 ? 0.5f : k / 2) * regionCell;
                        float height = GetHeight(px, pz) - seaLevel;
                        most = Mathf.Max(most, zone == ScatterZone.Afloat ? height < -mooring ? 1f : 0f : height > -1f ? CavernShare(zone, px, pz, height) : 0f);
                    }
                    if (most > 0.02f) cells.Add(new Vector2(x, z));
                }
            }
            return cells;
        }

        void Plant(VariantState state, ScatterRule rule, Matrix4x4 place)
        {
            scatterDecorCount++;
            if (sprigField == null) return;
            sprigByMesh.TryGetValue(state.combineMesh, out AbismoSprig sprig);
            float reach = rule.cullDistance > 0f ? rule.cullDistance : 90f;
            sprigField.Add(state.combineMesh, sprig != null ? sprig.middle : state.combineMesh, state.combineMaterial, reach, rule.loose, place);
            if (lume != null) lume.Add(state.variant.prefab.GetComponent<LumeBody>(), place, null);
        }

        bool Moor(ScatterRule rule, VariantState state, float x, float z, float yaw, float scaleRoll, PoiGenerator pois)
        {
            if (state == null) return false;
            ScatterVariant variant = state.variant;
            float scale = Mathf.Lerp(variant.minScale, variant.maxScale, scaleRoll);
            return Float(variant.prefab, variant.crownRadius * scale, x, z, yaw, scale, rule.poiClearance, pois);
        }

        bool Float(GameObject prefab, float reach, float x, float z, float yaw, float scale, float clearance, PoiGenerator pois)
        {
            if (Hushed(x, z)) return false;
            float water = WaterLevelAt(x, z);
            for (int k = 0; k < ring.Length; k++)
            {
                if (GetHeight(x + ring[k].x * reach, z + ring[k].y * reach) > water - mooring) return false;
            }
            if (pois != null && pois.IsInsidePoi(new Vector3(x, water, z), clearance)) return false;
            QueryObstacles(new Vector3(x, water, z), reach + 0.25f, queryBuffer);
            bool crowded = queryBuffer.Count > 0;
            queryBuffer.Clear();
            if (crowded) return false;
            var spot = new Vector3(x, water + 0.02f, z);
            PlaceFeature(prefab, spot, Quaternion.Euler(0f, yaw, 0f), Vector3.one * scale, null);
            AddObstacle(spot, reach);
            return true;
        }

        Transform PlaceFeature(GameObject prefab, Vector3 position, Quaternion rotation, Vector3 scale, Mesh far)
        {
            if (prefab == null) return null;
            featureCount++;
            if (scatterBackdrop) return null;
            Soften(prefab, far != null);
            ResourceNode node = PlaceInstance(prefab, position, rotation, scale, featureNodes + featureCount);
            Transform instance = propsRoot.GetChild(propsRoot.childCount - 1);
            Matrix4x4 place = Matrix4x4.TRS(position, rotation, scale);
            if (lume != null) lume.Add(prefab.GetComponent<LumeBody>(), place, node);
            if (far != null) farForest.Add(far, cavernFlora.flora, place, node, SeatOf(prefab, instance));
            else KeepCover(instance);
            return instance;
        }

        bool Roomy(float x, float z, float radius, float roadGap, float steepest, PoiGenerator pois)
        {
            if (x * x + z * z > (islandRadius - 46f) * (islandRadius - 46f)) return false;
            float ground = GetHeight(x, z);
            if (ground < seaLevel + 1.4f || IsCaveFootprint(x, z) || Hushed(x, z) || terrainShape.CavernWallAt(x, z) > 0.02f) return false;
            if (terrainShape.pondCount > 0 && terrainShape.InPond(x, z, radius)) return false;
            if (roadGap >= 0f && roadNetwork != null && NearRoad(x, z, roadGap)) return false;
            if (InClearing(new Vector2(x, z), 17f + radius) || terrainShape.NearStream(x, z, 4.2f + radius)) return false;
            if (pois != null && pois.IsInsidePoi(new Vector3(x, ground, z), radius + 3f)) return false;
            if (hasTrader && (new Vector2(x, z) - traderCenter).sqrMagnitude < Sq(traderReach + radius + 3f)) return false;
            float allowed = radius * Mathf.Tan(steepest * Mathf.Deg2Rad) + 0.35f;
            for (int k = 0; k < ring.Length; k++)
            {
                if (Mathf.Abs(GetHeight(x + ring[k].x * radius, z + ring[k].y * radius) - ground) > allowed) return false;
                if (PaintAt(x + ring[k].x * radius, z + ring[k].y * radius) != GroundStyle.None) return false;
            }
            QueryObstacles(new Vector3(x, ground, z), radius * 0.8f, queryBuffer);
            bool free = queryBuffer.Count == 0;
            queryBuffer.Clear();
            return free;
        }

        void Claim(float x, float z, float radius)
        {
            float y = GetHeight(x, z);
            if (radius <= 3.6f)
            {
                AddObstacle(new Vector3(x, y, z), radius);
                return;
            }
            AddObstacle(new Vector3(x, y, z), 3.6f);
            int count = Mathf.CeilToInt(radius * Mathf.PI * 2f / 4.6f);
            for (float reach = radius - 2.6f; reach > 1.5f; reach -= 4.4f)
            {
                for (int i = 0; i < count; i++) AddObstacle(new Vector3(x + Mathf.Cos(i * Mathf.PI * 2f / count) * reach, y, z + Mathf.Sin(i * Mathf.PI * 2f / count) * reach), 2.8f);
            }
        }

        Transform SetPiece(string id, float x, float z, float yaw, float scale, float follow)
        {
            AbismoSprig sprig = cavernFlora.Find(id);
            if (sprig == null || sprig.prefab == null) return null;
            Vector3 size = Vector3.one * scale;
            ScatterSeat seat = ScatterSeat.Of(sprig.near, null);
            Vector3 position;
            Quaternion rotation;
            if (seat != null && follow > 0f)
            {
                Seating seating = Settle(seat, x, z, yaw, size, new SeatStyle { follow = follow, sink = 0.06f });
                position = seating.position;
                rotation = seating.rotation;
            }
            else
            {
                float reach = Mathf.Max(0.6f, Mathf.Min(sprig.trunk, 7f) * scale * 0.8f);
                position = new Vector3(x, LowestGround(x, z, reach, Vector2.zero, 0f) - 0.05f, z);
                rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            return PlaceFeature(sprig.prefab, position, rotation, size, sprig.far);
        }
    }
}
