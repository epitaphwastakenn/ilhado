using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilotFlora
    {
        struct Probe
        {
            public string name;
            public Vector3 position;
            public float yaw;
            public float far;
        }

        static readonly List<Probe> probes = new List<Probe>();
        static readonly List<string> results = new List<string>();
        static readonly Collider[] overlaps = new Collider[16];
        static int probeIndex;
        static float probeStart = -1f;
        static int probeFrames;
        static float probeTime;
        static float worstFrame;
        static int bareFrames;
        static float bareTime;
        static float originalFar;
        static int originalVSync = -1;
        static int originalFrameRate;
        static ResourceNode fellTarget;
        static int fellHits;
        static int fellRebuilds;
        static float fellAt = -1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            probes.Clear();
            results.Clear();
            probeIndex = 0;
            probeStart = -1f;
            probeFrames = 0;
            probeTime = 0f;
            worstFrame = 0f;
            bareFrames = 0;
            bareTime = 0f;
            originalFar = 0f;
            originalVSync = -1;
            originalFrameRate = 0;
            fellTarget = null;
            fellHits = 0;
            fellRebuilds = 0;
            fellAt = -1f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("flora", Run);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            if (t > 1f && pilot.Once("floraStats")) Stats(pilot, terrain);
            if (t > 1.5f && pilot.Once("floraMap")) DistributionMap(pilot, terrain);
            if (t > 2f && pilot.Once("floraValidate")) Validate(pilot, terrain);
            if (t > 3f && pilot.Once("floraShots"))
            {
                var watch = System.Diagnostics.Stopwatch.StartNew();
                Shots(pilot, terrain);
                long shots = watch.ElapsedMilliseconds;
                float withFlora = DroneCost(pilot, terrain, "f3");
                terrain.propsRoot.gameObject.SetActive(false);
                float withoutFlora = DroneCost(pilot, terrain, "f4");
                terrain.propsRoot.gameObject.SetActive(true);
                pilot.Note($"flora drone: {shots} ms para as fotos, {withFlora:0} ms por foto aerea sem neblina com flora, {withoutFlora:0} ms sem flora");
            }
            if (t > 3.2f && pilot.Once("floraFellSetup")) FellSetup(pilot, player, terrain);
            if (t > 4f && t < 7f) FellStep(pilot, player);
            if (t > 7f && pilot.Once("floraFellReport")) FellReport(pilot, terrain);
            if (t > 7.5f && pilot.Once("floraProbes")) PlanProbes(terrain);
            if (t > 8f) RunProbes(pilot, player, t);
        }

        static void Stats(AutoPilot pilot, TerrainGenerator terrain)
        {
            var counts = new SortedDictionary<string, int>();
            Transform root = terrain.propsRoot;
            int decor = 0;
            for (int i = 0; root != null && i < root.childCount; i++)
            {
                string name = root.GetChild(i).name;
                if (name == "Decoracao")
                {
                    decor++;
                    continue;
                }
                counts.TryGetValue(name, out int count);
                counts[name] = count + 1;
            }
            var builder = new StringBuilder();
            builder.Append($"flora: soma {terrain.scatterChecksum:X8}, geracao {terrain.lastGenerationMilliseconds} ms (dispersao {terrain.scatterMilliseconds} ms, mascara {terrain.scatterMaskMilliseconds} ms, decoracao {terrain.scatterCombineMilliseconds} ms), instancias {terrain.scatterInstanceCount}, nos {terrain.resourceNodes.Count}, decoracao combinada {terrain.scatterDecorCount} em {decor} blocos, vertices {terrain.scatterDecorVertices} | ");
            foreach (KeyValuePair<string, int> pair in counts) builder.Append(pair.Key).Append('=').Append(pair.Value).Append(' ');
            FarForest far = root != null ? root.GetComponentInChildren<FarForest>() : null;
            if (far != null) builder.Append($"| floresta distante: {far.treeCount} arvores em {far.chunkCount} blocos");
            pilot.Note(builder.ToString());
            int land = 0;
            int forest = 0;
            int dense = 0;
            int sparse = 0;
            float radius = terrain.islandRadius;
            for (float z = -radius; z <= radius; z += 6f)
            {
                for (float x = -radius; x <= radius; x += 6f)
                {
                    if (x * x + z * z > radius * radius || !terrain.IsLand(x, z)) continue;
                    land++;
                    float value = terrain.ForestAt(x, z);
                    if (value >= 0.47f) forest++;
                    if (value >= 0.68f) dense++;
                    if (value > 0.1f && value < 0.47f) sparse++;
                }
            }
            pilot.Note($"flora: mascara terra={land} floresta={Percent(forest, land)} densa={Percent(dense, land)} esparsa={Percent(sparse, land)}");
        }

        static string Percent(int value, int total) => total > 0 ? (value * 100f / total).ToString("0.0") + "%" : "-";

        static void DistributionMap(AutoPilot pilot, TerrainGenerator terrain)
        {
            const int size = 720;
            float extent = terrain.mapWorldSize;
            float origin = -extent * 0.5f;
            var pixels = new Color32[size * size];
            for (int j = 0; j < size; j++)
            {
                float z = origin + (j + 0.5f) * extent / size;
                for (int i = 0; i < size; i++)
                {
                    float x = origin + (i + 0.5f) * extent / size;
                    float height = terrain.GetHeight(x, z) - terrain.seaLevel;
                    Color color;
                    if (height <= 0.02f) color = new Color(0.2f, 0.45f, 0.7f);
                    else if (height < terrain.beachHeight) color = new Color(0.9f, 0.85f, 0.6f);
                    else
                    {
                        float shade = Mathf.Clamp01(0.55f + height / Mathf.Max(1f, terrain.maxHeight) * 0.45f);
                        color = Color.Lerp(new Color(0.78f, 0.82f, 0.6f), new Color(0.35f, 0.62f, 0.3f), terrain.ForestAt(x, z)) * shade;
                        if (terrain.PaintAt(x, z) != GroundStyle.None) color = new Color(0.62f, 0.5f, 0.38f);
                    }
                    color.a = 1f;
                    pixels[j * size + i] = color;
                }
            }
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int n = 0; n < nodes.Count; n++)
            {
                ResourceNode node = nodes[n];
                if (node == null) continue;
                Color32 dot = node.kind == ResourceKind.Wood ? new Color32(16, 70, 24, 255) : node.kind == ResourceKind.Berry ? new Color32(220, 40, 90, 255) : node.kind == ResourceKind.Metal ? new Color32(250, 200, 40, 255) : new Color32(90, 90, 100, 255);
                Plot(pixels, size, extent, node.transform.position, dot, node.kind == ResourceKind.Wood ? 0 : 1);
            }
            if (Game.pois != null)
            {
                foreach (PoiInfo poi in Game.pois.pois)
                {
                    for (int k = 0; k < 64; k++)
                    {
                        float angle = k * Mathf.PI * 2f / 64f;
                        Plot(pixels, size, extent, poi.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * poi.radius, new Color32(230, 30, 30, 255), 0);
                    }
                }
            }
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            texture.SetPixels32(pixels);
            texture.Apply(false);
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, "f00_distribuicao.png"), texture.EncodeToPNG());
            Object.Destroy(texture);
        }

        static void Plot(Color32[] pixels, int size, float extent, Vector3 position, Color32 color, int radius)
        {
            int cx = Mathf.FloorToInt((position.x + extent * 0.5f) / extent * size);
            int cz = Mathf.FloorToInt((position.z + extent * 0.5f) / extent * size);
            for (int dz = -radius; dz <= radius; dz++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int x = cx + dx;
                    int z = cz + dz;
                    if (x < 0 || z < 0 || x >= size || z >= size) continue;
                    pixels[z * size + x] = color;
                }
            }
        }

        static void Validate(AutoPilot pilot, TerrainGenerator terrain)
        {
            Physics.SyncTransforms();
            int trees = 0;
            int trunkClips = 0;
            int scatterClips = 0;
            int poiClips = 0;
            int onRoad = 0;
            int inCave = 0;
            int floating = 0;
            int buried = 0;
            var examples = new StringBuilder();
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int n = 0; n < nodes.Count; n++)
            {
                ResourceNode node = nodes[n];
                if (node == null || node.kind != ResourceKind.Wood) continue;
                var capsule = node.GetComponent<CapsuleCollider>();
                if (capsule == null) continue;
                trees++;
                Transform transform = node.transform;
                Vector3 basePoint = transform.position;
                float radius = capsule.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z) * 0.9f;
                Vector3 bottom = transform.TransformPoint(capsule.center - Vector3.up * (capsule.height * 0.5f - capsule.radius)) + Vector3.up * 0.6f;
                Vector3 top = transform.TransformPoint(capsule.center + Vector3.up * (capsule.height * 0.5f - capsule.radius));
                if (top.y < bottom.y) top = bottom;
                int hits = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, overlaps, Layers.defaultMask | Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
                for (int h = 0; h < hits; h++)
                {
                    Collider other = overlaps[h];
                    if (other == null || other.transform.IsChildOf(transform)) continue;
                    if (other is MeshCollider mesh && !mesh.convex) continue;
                    ResourceNode otherNode = other.GetComponentInParent<ResourceNode>();
                    if (otherNode != null && otherNode.kind == ResourceKind.Wood)
                    {
                        trunkClips++;
                        continue;
                    }
                    if (otherNode != null || other.transform.IsChildOf(terrain.propsRoot))
                    {
                        scatterClips++;
                        if (scatterClips <= 4) examples.Append($" [{node.name} x {other.name} em {basePoint.x:0},{basePoint.z:0} d={Vector3.Distance(basePoint, other.transform.position):0.00}]");
                        continue;
                    }
                    poiClips++;
                    if (poiClips <= 6) examples.Append($" [{node.name} x {other.name} em {basePoint.x:0},{basePoint.z:0}]");
                }
                if (terrain.PaintAt(basePoint.x, basePoint.z) != GroundStyle.None) onRoad++;
                if (terrain.IsCaveFootprint(basePoint.x, basePoint.z)) inCave++;
                float lowest = float.MaxValue;
                float highest = float.MinValue;
                for (int k = 0; k < 8; k++)
                {
                    float angle = k * Mathf.PI * 0.25f;
                    float ground = terrain.GetHeight(basePoint.x + Mathf.Cos(angle) * radius, basePoint.z + Mathf.Sin(angle) * radius);
                    lowest = Mathf.Min(lowest, ground);
                    highest = Mathf.Max(highest, ground);
                }
                if (basePoint.y > lowest + 0.05f) floating++;
                if (basePoint.y < highest - 1.2f) buried++;
            }
            pilot.Note($"flora validacao: arvores={trees} troncosSobrepostos={trunkClips / 2} troncoEmPedraOuTronco={scatterClips} arvoresEmPoi={poiClips} naEstrada={onRoad} naCaverna={inCave} flutuando={floating} enterradas={buried}{examples}");
            Penetrations(pilot, terrain);
        }

        static void Penetrations(AutoPilot pilot, TerrainGenerator terrain)
        {
            var hits = new Collider[24];
            int checkedColliders = 0;
            int floraPairs = 0;
            int poiPairs = 0;
            var examples = new StringBuilder();
            Transform root = terrain.propsRoot;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                Collider[] own = child.GetComponents<Collider>();
                for (int c = 0; c < own.Length; c++)
                {
                    Collider collider = own[c];
                    if (collider == null || collider.isTrigger || !collider.enabled) continue;
                    if (collider is MeshCollider ownMesh && !ownMesh.convex) continue;
                    checkedColliders++;
                    Bounds bounds = collider.bounds;
                    int count = Physics.OverlapBoxNonAlloc(bounds.center, bounds.extents, hits, Quaternion.identity, Layers.defaultMask | Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
                    for (int h = 0; h < count; h++)
                    {
                        Collider other = hits[h];
                        if (other == null || other == collider || other.transform.IsChildOf(child)) continue;
                        if (other is MeshCollider otherMesh && !otherMesh.convex) continue;
                        bool flora = other.transform.IsChildOf(root);
                        if (flora && other.transform.GetSiblingIndex() < i) continue;
                        if (!Physics.ComputePenetration(collider, collider.transform.position, collider.transform.rotation, other, other.transform.position, other.transform.rotation, out Vector3 direction, out float depth)) continue;
                        if (depth < 0.05f) continue;
                        if (flora) floraPairs++;
                        else poiPairs++;
                        if (floraPairs + poiPairs <= 6) examples.Append($" [{child.name} x {other.name} {depth:0.00} m em {child.position.x:0},{child.position.z:0}]");
                    }
                }
            }
            pilot.Note($"flora penetracao: colisores={checkedColliders} floraXflora={floraPairs} floraXpoi={poiPairs}{examples}");
        }

        static void Shots(AutoPilot pilot, TerrainGenerator terrain)
        {
            var random = new System.Random(pilot.worldSeed * 977 + pilot.mapNumber);
            Vector3 dense = Find(terrain, random, 0.85f, 1f);
            Vector3 edge = Find(terrain, random, 0.4f, 0.5f);
            Vector3 meadow = Find(terrain, random, 0.15f, 0.32f);
            Vector3 mid = Find(terrain, random, 0.6f, 0.75f);
            Ground(pilot, terrain, "f01_floresta_densa", dense, random);
            Ground(pilot, terrain, "f02_floresta_media", mid, random);
            Vector3 towardForest = TowardForest(terrain, edge);
            Vector3 edgeEye = edge + Vector3.up * 1.65f;
            pilot.DroneShot("f03_borda_da_floresta", edgeEye, edgeEye + towardForest * 30f + Vector3.up * 2f, 70f, 1000f);
            Ground(pilot, terrain, "f04_campo", meadow, random);
            Vector3 overlookTarget = dense;
            Vector3 high = Highest(terrain);
            Vector3 highEye = high + Vector3.up * 2.2f;
            pilot.DroneShot("f05_mirante", highEye, new Vector3(overlookTarget.x, terrain.GetHeight(overlookTarget.x, overlookTarget.z), overlookTarget.z), 70f, 1000f);
            Vector3 away = new Vector3(dense.x, 0f, dense.z).normalized;
            if (away.sqrMagnitude < 0.5f) away = Vector3.forward;
            pilot.DroneShot("f06_aereo_floresta", dense + away * 70f + Vector3.up * 55f, dense, 60f, 1000f);
            pilot.DroneShot("f07_aereo_alto", mid + away * 160f + Vector3.up * 140f, mid, 60f, 1500f);
            Vector3 beach = Coast(terrain, random);
            Vector3 beachEye = beach + Vector3.up * 1.7f;
            Vector3 inland = -new Vector3(beach.x, 0f, beach.z).normalized;
            Vector3 along = Vector3.Cross(Vector3.up, inland);
            pilot.DroneShot("f08_praia", beachEye - along * 6f, beachEye + along * 20f + inland * 8f + Vector3.up * 2f, 70f, 1000f);
            pilot.DroneShot("f09_praia_aerea", beach - inland * 40f + Vector3.up * 30f, beach + inland * 20f, 60f, 1000f);
            Vistas(pilot, terrain, random);
            Lineup(pilot, terrain);
        }

        static void Vistas(AutoPilot pilot, TerrainGenerator terrain, System.Random random)
        {
            float radius = terrain.islandRadius * 0.85f;
            float low = terrain.seaLevel + Mathf.Max(8f, terrain.maxHeight * 0.22f);
            float high = terrain.seaLevel + Mathf.Max(14f, terrain.maxHeight * 0.5f);
            int taken = 0;
            for (int attempt = 0; attempt < 6000 && taken < 3; attempt++)
            {
                float x = ((float)random.NextDouble() * 2f - 1f) * radius;
                float z = ((float)random.NextDouble() * 2f - 1f) * radius;
                if (x * x + z * z > radius * radius) continue;
                float y = terrain.GetHeight(x, z);
                if (y < low || y > high || terrain.GetNormal(x, z).y < 0.85f) continue;
                if (Game.pois != null && Game.pois.IsInsidePoi(new Vector3(x, y, z), 6f)) continue;
                Vector3 best = Vector3.zero;
                float drop = 0f;
                for (int k = 0; k < 12; k++)
                {
                    float angle = k * Mathf.PI / 6f;
                    var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    Vector3 probe = new Vector3(x, 0f, z) + direction * 120f;
                    float fall = y - terrain.GetHeight(probe.x, probe.z) + terrain.ForestAt(probe.x, probe.z) * 20f;
                    if (fall <= drop) continue;
                    drop = fall;
                    best = direction;
                }
                if (drop < 12f) continue;
                var eye = new Vector3(x, y + 2.2f, z);
                pilot.DroneShot("f1" + (3 + taken) + "_vista_encosta", eye, eye + best * 100f - Vector3.up * 18f, 70f, 1000f);
                taken++;
            }
        }

        static float DroneCost(AutoPilot pilot, TerrainGenerator terrain, string prefix)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            float reach = terrain.islandRadius;
            for (int k = 0; k < 6; k++)
            {
                float angle = k * Mathf.PI / 3f;
                var eye = new Vector3(Mathf.Cos(angle) * reach * 0.6f, 0f, Mathf.Sin(angle) * reach * 0.6f);
                eye.y = terrain.GetHeight(eye.x, eye.z) + 40f;
                pilot.DroneShot(prefix + k + "_drone_teste", eye, Vector3.zero, 55f, 1200f);
            }
            return watch.ElapsedMilliseconds / 6f;
        }

        static void Ground(AutoPilot pilot, TerrainGenerator terrain, string name, Vector3 point, System.Random random)
        {
            float angle = (float)random.NextDouble() * Mathf.PI * 2f;
            Vector3 eye = point + Vector3.up * 1.65f;
            Vector3 look = point + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 25f;
            look.y = terrain.GetHeight(look.x, look.z) + 3f;
            pilot.DroneShot(name, eye, look, 72f, 1000f);
        }

        static Vector3 Find(TerrainGenerator terrain, System.Random random, float min, float max)
        {
            float radius = terrain.islandRadius * 0.85f;
            Vector3 fallback = Vector3.zero;
            for (int attempt = 0; attempt < 4000; attempt++)
            {
                float x = ((float)random.NextDouble() * 2f - 1f) * radius;
                float z = ((float)random.NextDouble() * 2f - 1f) * radius;
                if (x * x + z * z > radius * radius || !terrain.IsLand(x, z)) continue;
                float value = terrain.ForestAt(x, z);
                if (value < min || value > max || terrain.PaintAt(x, z) != GroundStyle.None) continue;
                if (Game.pois != null && Game.pois.IsInsidePoi(new Vector3(x, 0f, z), 4f)) continue;
                var point = new Vector3(x, terrain.GetHeight(x, z), z);
                var query = new List<Obstacle>();
                terrain.QueryObstacles(point, 1.2f, query);
                if (query.Count > 0)
                {
                    fallback = point;
                    continue;
                }
                return point;
            }
            return fallback;
        }

        static Vector3 TowardForest(TerrainGenerator terrain, Vector3 point)
        {
            Vector3 best = Vector3.forward;
            float bestValue = -1f;
            for (int k = 0; k < 16; k++)
            {
                float angle = k * Mathf.PI / 8f;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 probe = point + direction * 35f;
                float value = terrain.ForestAt(probe.x, probe.z);
                if (value <= bestValue) continue;
                bestValue = value;
                best = direction;
            }
            return best;
        }

        static Vector3 Highest(TerrainGenerator terrain)
        {
            Vector3 best = Vector3.zero;
            float radius = terrain.islandRadius * 0.9f;
            for (float z = -radius; z <= radius; z += 8f)
            {
                for (float x = -radius; x <= radius; x += 8f)
                {
                    if (x * x + z * z > radius * radius) continue;
                    float height = terrain.GetHeight(x, z);
                    if (height > best.y) best = new Vector3(x, height, z);
                }
            }
            return best;
        }

        static Vector3 Coast(TerrainGenerator terrain, System.Random random)
        {
            for (int attempt = 0; attempt < 200; attempt++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                for (float distance = terrain.boundaryRadius; distance > 20f; distance -= 2f)
                {
                    Vector3 point = direction * distance;
                    if (!terrain.IsLand(point.x, point.z)) continue;
                    Vector3 inland = point - direction * 6f;
                    if (Game.pois != null && Game.pois.IsInsidePoi(inland, 10f)) break;
                    inland.y = terrain.GetHeight(inland.x, inland.z);
                    return inland;
                }
            }
            return Vector3.zero;
        }

        static void Lineup(AutoPilot pilot, TerrainGenerator terrain)
        {
            MapDefinition map = terrain.map;
            if (map == null || map.scatter == null) return;
            IReadOnlyList<Vector2> sites = terrain.buildingSites;
            if (sites.Count == 0) return;
            Vector2 site = sites[0];
            var seen = new HashSet<GameObject>();
            var prefabs = new List<GameObject>();
            foreach (ScatterRule rule in map.scatter)
            {
                if (rule == null || rule.combine) continue;
                if (rule.variants != null)
                {
                    foreach (ScatterVariant variant in rule.variants)
                    {
                        if (variant != null && variant.prefab != null && seen.Add(variant.prefab)) prefabs.Add(variant.prefab);
                    }
                }
                if (rule.prefab != null && seen.Add(rule.prefab)) prefabs.Add(rule.prefab);
            }
            var spawned = new List<GameObject>();
            int columns = Mathf.CeilToInt(prefabs.Count * 0.5f);
            const float gap = 7f;
            for (int i = 0; i < prefabs.Count; i++)
            {
                var position = new Vector3(site.x + (i % columns - (columns - 1) * 0.5f) * gap, 0f, site.y + (i / columns) * 11f);
                position.y = terrain.GetHeight(position.x, position.z);
                spawned.Add(Object.Instantiate(prefabs[i], position, Quaternion.Euler(0f, 30f, 0f)));
            }
            bool wasActive = terrain.propsRoot.gameObject.activeSelf;
            terrain.propsRoot.gameObject.SetActive(false);
            Vector3 center = new Vector3(site.x, terrain.GetHeight(site.x, site.y) + 4f, site.y + 5f);
            float width = columns * gap;
            pilot.DroneShot("f10_catalogo", center + new Vector3(0f, width * 0.2f, -width * 0.62f), center + Vector3.up * 1.5f, 55f, 1000f);
            Vector3 near = center + new Vector3(-width * 0.25f, 0f, 0f);
            pilot.DroneShot("f11_catalogo_perto", near + new Vector3(0f, -1.5f, -16f), near + new Vector3(0f, 0.5f, 0f), 75f, 1000f);
            terrain.propsRoot.gameObject.SetActive(wasActive);
            foreach (GameObject instance in spawned) Object.Destroy(instance);
        }

        static void FellSetup(AutoPilot pilot, PlayerAgent player, TerrainGenerator terrain)
        {
            fellTarget = null;
            fellHits = 0;
            fellAt = -1f;
            Vector3 origin = player.transform.position;
            float best = float.MaxValue;
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                ResourceNode node = nodes[i];
                if (node == null || node.kind != ResourceKind.Wood || node.isDepleted) continue;
                float distance = (node.transform.position - origin).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                fellTarget = node;
            }
            if (fellTarget == null) return;
            FarForest far = terrain.propsRoot.GetComponentInChildren<FarForest>();
            fellRebuilds = far != null ? far.rebuildCount : 0;
            Vector3 spot = fellTarget.transform.position + Vector3.back * 2.5f;
            spot.y = terrain.GetHeight(spot.x, spot.z) + 0.3f;
            player.ServerTeleport(spot, 0f);
        }

        static void FellStep(AutoPilot pilot, PlayerAgent player)
        {
            if (fellTarget == null || Game.resources == null) return;
            if (!fellTarget.isDepleted)
            {
                if (Game.resources.ServerHit(fellTarget.nodeId, null, player)) fellHits++;
                return;
            }
            if (fellAt < 0f) fellAt = Time.unscaledTime;
            if (Time.unscaledTime - fellAt > 0.7f && pilot.Once("floraFellShot"))
            {
                Vector3 target = fellTarget.transform.position + Vector3.up * 2f;
                pilot.DroneShot("f12_arvore_caindo", target + new Vector3(9f, 3f, -9f), target, 70f, 1000f);
            }
        }

        static void FellReport(AutoPilot pilot, TerrainGenerator terrain)
        {
            if (fellTarget == null)
            {
                pilot.Note("flora corte: nenhuma arvore encontrada");
                return;
            }
            FarForest far = terrain.propsRoot.GetComponentInChildren<FarForest>();
            int rebuilds = far != null ? far.rebuildCount - fellRebuilds : -1;
            bool hidden = true;
            foreach (Renderer renderer in fellTarget.GetComponentsInChildren<Renderer>(true)) hidden &= !renderer.enabled;
            pilot.Note($"flora corte: {fellTarget.name} id {fellTarget.nodeId} golpes {fellHits} derrubada={fellTarget.isDepleted} escondida={hidden} reconstrucoesDistantes={rebuilds}");
        }

        static void PlanProbes(TerrainGenerator terrain)
        {
            probes.Clear();
            results.Clear();
            probeIndex = 0;
            var random = new System.Random(4242);
            Vector3 dense = Find(terrain, random, 0.8f, 1f);
            Vector3 edge = Find(terrain, random, 0.42f, 0.52f);
            Vector3 high = Highest(terrain);
            Vector3 toward = TowardForest(terrain, edge);
            Vector3 center = -new Vector3(high.x, 0f, high.z);
            float overlookYaw = Mathf.Atan2(center.x, center.z) * Mathf.Rad2Deg;
            probes.Add(new Probe { name = "floresta", position = dense, yaw = 30f, far = 0f });
            probes.Add(new Probe { name = "borda", position = edge, yaw = Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg, far = 0f });
            probes.Add(new Probe { name = "mirante", position = high, yaw = overlookYaw, far = 0f });
            probes.Add(new Probe { name = "mirante_longe", position = high, yaw = overlookYaw, far = 1600f });
            probes.Add(new Probe { name = "mirante_giro", position = high, yaw = overlookYaw + 120f, far = 1600f });
        }

        static void RunProbes(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (probeIndex >= probes.Count)
            {
                if (originalVSync >= 0)
                {
                    QualitySettings.vSyncCount = originalVSync;
                    Application.targetFrameRate = originalFrameRate;
                    originalVSync = -1;
                }
                if (probes.Count > 0 && pilot.Once("floraProbeReport")) pilot.Note("flora fps: " + string.Join(" | ", results));
                if (pilot.Once("floraLeave")) pilot.Leave();
                return;
            }
            if (originalVSync < 0)
            {
                originalVSync = QualitySettings.vSyncCount;
                originalFrameRate = Application.targetFrameRate;
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
            }
            Probe probe = probes[probeIndex];
            Camera camera = player.cameraRig != null ? player.cameraRig.worldCamera : null;
            if (probeStart < 0f)
            {
                player.ServerTeleport(probe.position + Vector3.up * 0.4f, probe.yaw);
                if (camera != null)
                {
                    if (originalFar <= 0f) originalFar = camera.farClipPlane;
                    camera.farClipPlane = probe.far > 0f ? probe.far : originalFar;
                }
                probeStart = t;
                probeFrames = 0;
                probeTime = 0f;
                worstFrame = 0f;
                bareFrames = 0;
                bareTime = 0f;
                return;
            }
            float elapsed = t - probeStart;
            if (elapsed < 2f) return;
            float delta = Time.unscaledDeltaTime;
            if (elapsed < 5f)
            {
                probeFrames++;
                probeTime += delta;
                worstFrame = Mathf.Max(worstFrame, delta);
                return;
            }
            if (camera != null && pilot.Once("floraProbeShot" + probeIndex)) pilot.Shot("f2" + probeIndex + "_probe_" + probe.name);
            if (pilot.Once("floraProbeHide" + probeIndex))
            {
                Game.terrain.propsRoot.gameObject.SetActive(false);
                return;
            }
            if (elapsed < 5.6f) return;
            if (elapsed < 8.6f)
            {
                bareFrames++;
                bareTime += delta;
                return;
            }
            Game.terrain.propsRoot.gameObject.SetActive(true);
            float fps = probeTime > 0f ? probeFrames / probeTime : 0f;
            float bare = bareTime > 0f ? bareFrames / bareTime : 0f;
            results.Add($"{probe.name}={fps:0} sem flora {bare:0} (pior {worstFrame * 1000f:0.0} ms)");
            if (camera != null && originalFar > 0f) camera.farClipPlane = originalFar;
            probeIndex++;
            probeStart = -1f;
        }
    }
}
