using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const int caveNodeBase = 900000000;

        sealed class CaveContext
        {
            public readonly TerrainGenerator terrain;
            public readonly PoiGenerator pois;
            public readonly Material glowMaterial;
            public readonly GameObject torchPrefab;
            public readonly GameObject campfirePrefab;
            public readonly GameObject stonePrefab;
            public readonly GameObject metalPrefab;
            public readonly int lootPoi;

            public CaveContext(TerrainGenerator terrain, PoiGenerator pois)
            {
                this.terrain = terrain;
                this.pois = pois;
                lootPoi = -1;
                if (pois != null)
                {
                    glowMaterial = pois.glowMaterial;
                    torchPrefab = pois.torchPrefab;
                    campfirePrefab = pois.campfirePrefab;
                    lootPoi = LootPoi(pois);
                }
                stonePrefab = NodePrefab(terrain.map, ResourceKind.Stone);
                metalPrefab = NodePrefab(terrain.map, ResourceKind.Metal);
            }

            public CaveBuild Begin(CaveLayout layout, int index)
            {
                var root = new GameObject(layout.name);
                root.layer = Layers.world;
                root.transform.SetParent(terrain.caveRoot.transform, false);
                var rocks = new GameObject("Rochas");
                rocks.layer = Layers.world;
                rocks.transform.SetParent(root.transform, false);
                return new CaveBuild { context = this, layout = layout, index = index, root = root, rocks = rocks, random = new System.Random(WorldNoise.Combine(layout.seed, 313)) };
            }

            static int LootPoi(PoiGenerator pois)
            {
                IReadOnlyList<PoiInfo> list = pois.pois;
                int fallback = -1;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].kind == PoiKind.Landmark) return i;
                    if (fallback < 0 && list[i].kind == PoiKind.Camp) fallback = i;
                }
                return fallback >= 0 ? fallback : list.Count > 0 ? 0 : -1;
            }

            static GameObject NodePrefab(MapDefinition map, ResourceKind kind)
            {
                if (map == null || map.scatter == null) return null;
                for (int i = 0; i < map.scatter.Length; i++)
                {
                    ScatterRule rule = map.scatter[i];
                    if (rule == null || rule.prefab == null) continue;
                    var node = rule.prefab.GetComponent<ResourceNode>();
                    if (node != null && node.kind == kind) return rule.prefab;
                }
                return null;
            }
        }

        sealed class CaveBuild
        {
            public CaveContext context;
            public CaveLayout layout;
            public int index;
            public GameObject root;
            public GameObject rocks;
            public System.Random random;
            public readonly MeshKit decor = new MeshKit();
            public readonly MeshKit stone = new MeshKit();
            public readonly MeshKit glow = new MeshKit();
            public readonly List<Vector3> props = new List<Vector3>();
            public readonly List<CaveBoulder> boulders = new List<CaveBoulder>();
            public readonly List<CaveCollar> collars = new List<CaveCollar>();
            public readonly List<Collider> solids = new List<Collider>();
            public readonly List<CaveMark> marks = new List<CaveMark>();
            public readonly List<CaveTileMesh> tiles = new List<CaveTileMesh>();
            public int boulderFirst;
            public int stoneFirst;
            public int decorFirst;
            public int nodes;

            public MeshKit KitAt(Vector3 point) => decor;

            public ItemFrame Easel(Vector3 foot, Quaternion rotation) => new ItemFrame(PoiBuild.Sketch(KitAt(foot), context.terrain.biome), foot, rotation);

            public ItemFrame Easel(MeshKit kit, Vector3 foot, Quaternion rotation) => new ItemFrame(PoiBuild.Sketch(kit, context.terrain.biome), foot, rotation);

            public float Range(float min, float max) => min + (float)random.NextDouble() * (max - min);

            public bool Chance(float probability) => random.NextDouble() < probability;
        }

        IEnumerator<LoadPause> DecorateCave(CaveBuild build)
        {
            CaveLayout layout = build.layout;
            for (int c = 0; c < layout.chambers.Count; c++)
            {
                DecorateChamber(build, layout.chambers[c], c);
                yield return LoadPause.slice;
            }
            for (int t = 0; t < layout.tunnels.Count; t++)
            {
                DecorateTunnel(build, layout.tunnels[t]);
                yield return LoadPause.slice;
            }
            for (int m = 0; m < layout.mouths.Count; m++)
            {
                DecorateMouth(build, layout.mouths[m], m);
                yield return LoadPause.slice;
            }
        }

        void DecorateChamber(CaveBuild build, CaveChamber chamber, int index)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            float radius = Mathf.Min(chamber.radiusX, chamber.radiusZ);
            CaveRock rock = build.layout.rock;
            switch (chamber.theme)
            {
                case CaveTheme.Camp:
                    Camp(build, chamber);
                    break;
                case CaveTheme.Mine:
                    MineYard(build, chamber);
                    break;
                case CaveTheme.Magma:
                    for (int k = 0; k < 3; k++) MagmaPool(build, chamber);
                    break;
                default:
                    if (!chamber.pocket) Centerpiece(build, chamber);
                    break;
            }
            if (chamber.pocket || build.Chance(0.85f)) PlaceCrate(build, chamber);
            int ores = chamber.pocket ? 1 : chamber.theme == CaveTheme.Mine ? 4 : chamber.theme == CaveTheme.Crystal ? 3 : 2;
            for (int k = 0; k < ores; k++) PlaceOre(build, chamber, k == 0 || chamber.theme == CaveTheme.Mine || chamber.theme == CaveTheme.Crystal ? build.Chance(0.75f) : build.Chance(0.3f));
            int clusters = chamber.pocket ? 2 : chamber.theme == CaveTheme.Crystal || chamber.theme == CaveTheme.Ice || chamber.theme == CaveTheme.Magma ? 8 : chamber.theme == CaveTheme.Mushroom ? 9 : 3;
            for (int k = 0; k < clusters; k++)
            {
                if (chamber.theme == CaveTheme.Mushroom || (rock == CaveRock.Basalt && chamber.theme == CaveTheme.Camp && k % 2 == 0)) MushroomCluster(build, chamber);
                else CrystalCluster(build, chamber, ChamberGlow(chamber.theme, rock, k), ChamberGlow(chamber.theme, rock, k + 1), build.Range(0.7f, 1.4f));
            }
            int stalagmites = chamber.pocket ? 2 : Mathf.RoundToInt(radius * 0.55f);
            for (int k = 0; k < stalagmites; k++) ChamberStalagmite(build, chamber);
            int stalactites = chamber.pocket ? 4 : Mathf.RoundToInt(radius * 1.1f);
            for (int k = 0; k < stalactites; k++) ChamberStalactite(build, chamber);
            int rubble = chamber.pocket ? 3 : 10;
            for (int k = 0; k < rubble; k++)
            {
                if (!Spot(build, center, 0.3f, 1f, 0.5f, -1.4f, -0.25f, 1.6f, out Vector3 spot, out Vector3 _)) continue;
                Rubble(build, spot, build.Range(0.25f, 0.6f));
                Pebbles(build, spot, 0.9f, 4);
            }
        }

        void Pebbles(CaveBuild build, Vector3 center, float spread, int count)
        {
            MeshKit kit = build.stone;
            for (int k = 0; k < count; k++)
            {
                Vector3 point = center + new Vector3(build.Range(-spread, spread), 0f, build.Range(-spread, spread));
                if (OnPath(build.layout, point.x, point.z, 1.1f)) continue;
                point.y = GetHeight(point.x, point.z);
                float size = build.Range(0.08f, 0.2f);
                CaveMark mark = Open(build, CavePropKind.Pebble);
                kit.Blob(point + Vector3.up * (size * 0.15f), new Vector3(size, size * 0.6f, size * 0.85f), 0, 0.3f, build.random.Next(), SpireSwatch(build.layout.rock, build.random));
                Close(build, mark);
            }
        }

        static Swatch ChamberGlow(CaveTheme theme, CaveRock rock, int k)
        {
            bool second = k % 3 == 2;
            if (theme == CaveTheme.Magma) return second ? Swatch.Ember : Swatch.Fire;
            switch (rock)
            {
                case CaveRock.Slate: return second ? Swatch.Frost : Swatch.Goo;
                case CaveRock.Glacier: return second ? Swatch.Frost : Swatch.Goo;
                case CaveRock.RedRock: return second ? Swatch.Magic : Swatch.ScorpionAmber;
                default: return second ? Swatch.Magic : Swatch.Crystal;
            }
        }

        void DecorateTunnel(CaveBuild build, CaveTunnel tunnel)
        {
            CaveLayout layout = build.layout;
            float along = 0f;
            float nextDecor = 3f;
            float nextFrame = 2f;
            int frame = 0;
            for (int i = 1; i < tunnel.points.Length - 1; i++)
            {
                along += Vector3.Distance(tunnel.points[i - 1], tunnel.points[i]);
                Vector3 point = tunnel.points[i];
                if (layout.Depth(point.x, point.z) < 2.5f || InChamber(layout, point, 1f)) continue;
                Vector2 direction = tunnel.Direction(i);
                var side = new Vector3(-direction.y, 0f, direction.x);
                float halfWidth = tunnel.halfWidths[i];
                if (tunnel.timbered && along >= nextFrame)
                {
                    nextFrame = along + build.Range(6f, 7.5f);
                    if (TimberFrame(build, point, side, frame % 2 == 0)) frame++;
                }
                if (along < nextDecor) continue;
                nextDecor = along + build.Range(3.2f, 5.5f);
                float floor = GetHeight(point.x, point.z);
                if (build.Chance(0.6f))
                {
                    Vector3 spot = new Vector3(point.x, floor, point.z) + side * (build.Range(-0.6f, 0.6f) * halfWidth);
                    Stalactite(build, spot, build.Range(0.5f, 1.6f), build.Range(0.18f, 0.38f));
                }
                float sign = build.Chance(0.5f) ? 1f : -1f;
                if (WallFoot(build, point, side * sign, halfWidth, -1.3f, -0.3f, out Vector3 foot))
                {
                    float roll = (float)build.random.NextDouble();
                    if (roll < 0.45f)
                    {
                        Rubble(build, foot, build.Range(0.25f, 0.55f));
                        Pebbles(build, foot, 0.8f, 3);
                    }
                    else if (roll < 0.7f) Stalagmite(build, foot, build.Range(0.6f, 1.5f), build.Range(0.2f, 0.36f));
                    else if (roll < 0.85f && layout.chambers[0].theme != CaveTheme.Mine) CrystalAt(build, foot, side * -sign, ChamberGlow(layout.chambers[0].theme, layout.rock, frame), build.Range(0.5f, 0.9f));
                }
            }
        }

        bool WallFoot(CaveBuild build, Vector3 axis, Vector3 outward, float halfWidth, float near, float far, out Vector3 foot)
        {
            foot = axis;
            for (float reach = halfWidth * 0.45f; reach < halfWidth + 2f; reach += 0.3f)
            {
                Vector3 point = axis + outward * reach;
                float floor = GetHeight(point.x, point.z);
                float distance = build.layout.Distance(new Vector3(point.x, floor + 0.5f, point.z));
                if (distance < near) continue;
                if (distance > far) return false;
                foot = new Vector3(point.x, floor, point.z);
                return Free(build, foot, 0.45f) && !OnPath(build.layout, foot.x, foot.z, 1.25f);
            }
            return false;
        }

        static bool InChamber(CaveLayout layout, Vector3 point, float margin)
        {
            for (int c = 0; c < layout.chambers.Count; c++)
            {
                CaveChamber chamber = layout.chambers[c];
                float dx = point.x - chamber.center.x;
                float dz = point.z - chamber.center.z;
                float angle = Mathf.Atan2(dz, dx);
                float limit = chamber.RadiusAt(angle) + margin;
                if (dx * dx + dz * dz < limit * limit) return true;
            }
            return false;
        }

        static bool OnPath(CaveLayout layout, float x, float z, float clearance)
        {
            for (int t = 0; t < layout.tunnels.Count; t++)
            {
                if (layout.tunnels[t].Column(x, z, out float radial, out float _, out float _, out float _) && radial < clearance) return true;
            }
            return false;
        }

        bool Spot(CaveBuild build, Vector2 center, float minFraction, float maxFraction, float radius, float near, float far, float pathClearance, out Vector3 spot, out Vector3 away)
        {
            CaveLayout layout = build.layout;
            CaveChamber chamber = NearestChamber(layout, center);
            for (int attempt = 0; attempt < 36; attempt++)
            {
                float angle = build.Range(0f, Mathf.PI * 2f);
                float wall = chamber != null ? chamber.RadiusAt(angle) : 4f;
                float distance = wall * Mathf.Lerp(minFraction, maxFraction, Mathf.Sqrt((float)build.random.NextDouble()));
                float x = center.x + Mathf.Cos(angle) * distance;
                float z = center.y + Mathf.Sin(angle) * distance;
                float floor = GetHeight(x, z);
                var point = new Vector3(x, floor + 0.7f, z);
                float value = layout.Distance(point);
                if (value < near || value > far) continue;
                if (OnPath(layout, x, z, pathClearance + radius)) continue;
                var probe = new Vector3(x, floor, z);
                if (!Free(build, probe, radius)) continue;
                if (Mathf.Abs(GetHeight(x + radius, z) - floor) > 0.45f || Mathf.Abs(GetHeight(x, z + radius) - floor) > 0.45f) continue;
                Vector3 gradient = layout.Gradient(point);
                away = new Vector3(-gradient.x, 0f, -gradient.z);
                away = away.sqrMagnitude > 0.0001f ? away.normalized : Vector3.forward;
                spot = probe;
                return true;
            }
            spot = Vector3.zero;
            away = Vector3.forward;
            return false;
        }

        static CaveChamber NearestChamber(CaveLayout layout, Vector2 point)
        {
            CaveChamber best = null;
            float bestDistance = float.MaxValue;
            for (int c = 0; c < layout.chambers.Count; c++)
            {
                float dx = layout.chambers[c].center.x - point.x;
                float dz = layout.chambers[c].center.z - point.y;
                float distance = dx * dx + dz * dz;
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = layout.chambers[c];
            }
            return best;
        }

        static bool Free(CaveBuild build, Vector3 point, float radius)
        {
            for (int i = 0; i < build.props.Count; i++)
            {
                Vector3 prop = build.props[i];
                float dx = prop.x - point.x;
                float dz = prop.z - point.z;
                float limit = prop.y + radius + 0.35f;
                if (dx * dx + dz * dz < limit * limit) return false;
            }
            return true;
        }

        static void Claim(CaveBuild build, Vector3 point, float radius) => build.props.Add(new Vector3(point.x, radius, point.z));

        void Centerpiece(CaveBuild build, CaveChamber chamber)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            if (!Spot(build, center, 0.15f, 0.6f, 1.6f, -40f, -2.6f, 1.8f, out Vector3 spot, out Vector3 away)) return;
            CaveMark mark = Open(build, CavePropKind.Crystal);
            if (chamber.theme == CaveTheme.Mushroom)
            {
                for (int k = 0; k < 3; k++)
                {
                    float angle = k * 2.1f + build.Range(0f, 0.6f);
                    Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * build.Range(0.3f, 1.1f);
                    Vector3 foot = spot + offset;
                    foot.y = GetHeight(foot.x, foot.z);
                    Mushroom(build, foot, build.Range(1.6f, 2.6f), build.Range(0.8f, 1.25f), k == 1 ? Swatch.LichGlow : Swatch.Goo, true);
                }
                Close(build, mark);
                Claim(build, spot, 1.9f);
                AddObstacle(spot, 1.5f);
                return;
            }
            Swatch primary = ChamberGlow(chamber.theme, build.layout.rock, 0);
            Swatch secondary = ChamberGlow(chamber.theme, build.layout.rock, 2);
            for (int k = 0; k < 7; k++)
            {
                Vector3 offset = new Vector3(build.Range(-0.7f, 0.7f), 0f, build.Range(-0.7f, 0.7f));
                Vector3 direction = (Vector3.up + new Vector3(build.Range(-0.45f, 0.45f), 0f, build.Range(-0.45f, 0.45f))).normalized;
                float length = k == 0 ? build.Range(2.6f, 3.4f) : build.Range(1f, 2.3f);
                Crystal(build.glow, spot + offset - Vector3.up * 0.25f, direction, length, length * build.Range(0.12f, 0.17f), k % 3 == 2 ? secondary : primary);
            }
            AddSphere(build, spot + Vector3.up * 1f, 1.1f);
            Close(build, mark);
            Claim(build, spot, 1.6f);
            AddObstacle(spot, 1.4f);
        }

        void CrystalCluster(CaveBuild build, CaveChamber chamber, Swatch primary, Swatch secondary, float size)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            if (!Spot(build, center, 0.45f, 1f, 0.7f * size, -1.5f, -0.2f, 1.5f, out Vector3 spot, out Vector3 away)) return;
            int count = 3 + build.random.Next(4);
            CaveMark mark = Open(build, CavePropKind.Crystal);
            for (int k = 0; k < count; k++)
            {
                Vector3 offset = new Vector3(build.Range(-0.35f, 0.35f), 0f, build.Range(-0.35f, 0.35f)) * size;
                Vector3 direction = (Vector3.up + away * build.Range(0.25f, 0.85f) + new Vector3(build.Range(-0.3f, 0.3f), 0f, build.Range(-0.3f, 0.3f))).normalized;
                float length = size * (k == 0 ? build.Range(1f, 1.3f) : build.Range(0.45f, 0.95f));
                Crystal(build.glow, spot + offset - Vector3.up * 0.15f, direction, length, length * build.Range(0.13f, 0.2f), k % 3 == 2 ? secondary : primary);
            }
            if (size >= 0.9f) AddSphere(build, spot + Vector3.up * (size * 0.4f), size * 0.42f);
            Close(build, mark);
            Claim(build, spot, 0.7f * size);
        }

        void CrystalAt(CaveBuild build, Vector3 foot, Vector3 away, Swatch color, float size)
        {
            int count = 2 + build.random.Next(3);
            CaveMark mark = Open(build, CavePropKind.Crystal);
            for (int k = 0; k < count; k++)
            {
                Vector3 offset = new Vector3(build.Range(-0.25f, 0.25f), 0f, build.Range(-0.25f, 0.25f)) * size;
                Vector3 direction = (Vector3.up + away * build.Range(0.3f, 0.9f) + new Vector3(build.Range(-0.3f, 0.3f), 0f, build.Range(-0.3f, 0.3f))).normalized;
                float length = size * build.Range(0.5f, 1.1f);
                Crystal(build.glow, foot + offset - Vector3.up * 0.15f, direction, length, length * build.Range(0.13f, 0.19f), color);
            }
            Close(build, mark);
            Claim(build, foot, 0.5f * size);
        }

        static void Crystal(MeshKit kit, Vector3 foot, Vector3 direction, float length, float radius, Swatch swatch)
        {
            kit.matrix = Matrix4x4.TRS(foot, Quaternion.FromToRotation(Vector3.up, direction), Vector3.one);
            kit.Prism(Vector3.zero, radius, radius * 0.84f, length * 0.74f, 6, swatch);
            kit.Prism(Vector3.up * (length * 0.74f), radius * 0.84f, 0f, length * 0.26f, 6, swatch);
            kit.matrix = Matrix4x4.identity;
        }

        void MushroomCluster(CaveBuild build, CaveChamber chamber)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            if (!Spot(build, center, 0.4f, 1f, 0.7f, -1.6f, -0.25f, 1.5f, out Vector3 spot, out Vector3 away)) return;
            int count = 3 + build.random.Next(5);
            CaveMark mark = Open(build, CavePropKind.Crystal);
            Swatch cap = build.Chance(0.18f) ? Swatch.Neon : build.Chance(0.5f) ? Swatch.Goo : Swatch.LichGlow;
            for (int k = 0; k < count; k++)
            {
                Vector3 foot = spot + new Vector3(build.Range(-0.55f, 0.55f), 0f, build.Range(-0.55f, 0.55f));
                foot.y = GetHeight(foot.x, foot.z);
                float height = k == 0 ? build.Range(0.5f, 0.85f) : build.Range(0.18f, 0.5f);
                Mushroom(build, foot, height, height * build.Range(0.45f, 0.65f), cap, false);
            }
            Close(build, mark);
            Claim(build, spot, 0.7f);
        }

        void Mushroom(CaveBuild build, Vector3 foot, float height, float capRadius, Swatch cap, bool solid)
        {
            float stem = Mathf.Max(0.04f, capRadius * 0.22f);
            CaveShapes.Mushroom(build.Easel(foot, Quaternion.identity), build.Easel(build.glow, foot, Quaternion.identity), height, stem, capRadius, cap, build.random.Next());
            if (!solid) return;
            AddCapsule(build, foot, stem * 1.2f, height);
            AddSphere(build, foot + Vector3.up * height, capRadius * 0.55f);
        }

        void ChamberStalagmite(CaveBuild build, CaveChamber chamber)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            float radius = build.Range(0.25f, 0.6f);
            if (!Spot(build, center, 0.3f, 1f, radius, -2.2f, -0.2f, 1.7f, out Vector3 spot, out Vector3 _)) return;
            float ceiling = build.layout.Ceiling(spot.x, spot.y, spot.z, chamber.height + 3f);
            float height = Mathf.Min(build.Range(0.8f, 2.8f), ceiling - spot.y - 1.2f);
            if (height < 0.5f) return;
            Stalagmite(build, spot, height, radius);
        }

        void Stalagmite(CaveBuild build, Vector3 foot, float height, float radius)
        {
            Swatch swatch = SpireSwatch(build.layout.rock, build.random);
            CaveMark mark = Open(build, CavePropKind.Stone);
            CaveShapes.Spire(build.Easel(build.stone, foot, Quaternion.identity), height, radius, swatch, PoiGoods.Seed(foot));
            if (height > 1.1f && build.Chance(0.6f))
            {
                Vector3 side = foot + new Vector3(build.Range(-1f, 1f), 0f, build.Range(-1f, 1f)).normalized * radius * 1.1f;
                side.y = GetHeight(side.x, side.z);
                CaveShapes.Spire(build.Easel(build.stone, side, Quaternion.identity), height * build.Range(0.35f, 0.6f), radius * 0.55f, swatch, PoiGoods.Seed(side));
            }
            AddCapsule(build, foot, radius * 0.75f, height * 0.85f);
            Close(build, mark);
            Claim(build, foot, radius + 0.2f);
            if (radius > 0.35f) AddObstacle(foot, radius);
        }

        void ChamberStalactite(CaveBuild build, CaveChamber chamber)
        {
            float angle = build.Range(0f, Mathf.PI * 2f);
            float distance = chamber.RadiusAt(angle) * Mathf.Sqrt((float)build.random.NextDouble()) * 0.85f;
            float x = chamber.center.x + Mathf.Cos(angle) * distance;
            float z = chamber.center.z + Mathf.Sin(angle) * distance;
            Stalactite(build, new Vector3(x, GetHeight(x, z), z), build.Range(0.7f, 2.4f), build.Range(0.2f, 0.5f));
        }

        void Stalactite(CaveBuild build, Vector3 floorPoint, float length, float radius)
        {
            float ceiling = build.layout.Ceiling(floorPoint.x, floorPoint.y, floorPoint.z, 16f);
            float room = ceiling - floorPoint.y;
            length = Mathf.Min(length, room - 2.6f);
            if (length < 0.35f) return;
            Swatch swatch = build.layout.rock == CaveRock.Glacier || (build.layout.rock == CaveRock.Slate && build.Chance(0.4f)) ? (build.Chance(0.5f) ? Swatch.Ice : Swatch.GlacierIce) : SpireSwatch(build.layout.rock, build.random);
            float embed = 0.45f + radius * 0.9f;
            var tip = new Vector3(floorPoint.x, ceiling - length, floorPoint.z);
            CaveMark mark = Open(build, CavePropKind.Stone);
            CaveShapes.Icicle(build.Easel(swatch == Swatch.Ice || swatch == Swatch.GlacierIce ? build.decor : build.stone, tip, Quaternion.identity), length + embed, radius, swatch, PoiGoods.Seed(tip));
            Close(build, mark);
        }

        static Swatch SpireSwatch(CaveRock rock, System.Random random)
        {
            bool light = random.NextDouble() < 0.5;
            switch (rock)
            {
                case CaveRock.Slate: return light ? Swatch.SlateRock : Swatch.TundraRock;
                case CaveRock.Glacier: return light ? Swatch.GlacierIce : Swatch.Ice;
                case CaveRock.RedRock: return light ? Swatch.Sandstone : Swatch.PaleRock;
                default: return light ? Swatch.Scree : Swatch.BasaltLight;
            }
        }

        void Rubble(CaveBuild build, Vector3 foot, float radius)
        {
            SpireSwatch(build.layout.rock, build.random);
            Vector3 center = foot + Vector3.up * (radius * 0.2f);
            int pick = build.random.Next();
            CaveMark mark = Open(build, CavePropKind.Stone);
            AddBoulder(build, radius < 0.45f ? CaveRockForm.Pebble : (pick & 1) == 0 ? CaveRockForm.Block : CaveRockForm.Shard, center, Quaternion.Euler(0f, pick % 360, 0f), new Vector3(radius, radius * 0.7f, radius * 0.9f), (pick & 1023) / 1024f, false, true);
            if (radius >= 0.35f) AddSphere(build, center, radius * 0.7f);
            Close(build, mark);
            Claim(build, foot, radius);
        }

        void MagmaPool(CaveBuild build, CaveChamber chamber)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            float radius = build.Range(0.9f, 1.7f);
            if (!Spot(build, center, 0.25f, 0.9f, radius + 0.4f, -40f, -0.8f, 1.9f, out Vector3 spot, out Vector3 _)) return;
            build.glow.Blob(spot - Vector3.up * 0.08f, new Vector3(radius, 0.16f, radius * 0.8f), 1, 0.08f, build.random.Next(), direction => direction.y > 0.6f ? Swatch.Fire : Swatch.Ember);
            int crust = 5 + build.random.Next(4);
            for (int k = 0; k < crust; k++)
            {
                float angle = k * Mathf.PI * 2f / crust + build.Range(-0.3f, 0.3f);
                Vector3 edge = spot + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius * 0.8f);
                edge.y = GetHeight(edge.x, edge.z);
                float size = build.Range(0.2f, 0.42f);
                build.KitAt(edge).Blob(edge + Vector3.up * (size * 0.2f), new Vector3(size, size * 0.6f, size), 0, 0.3f, build.random.Next(), k % 2 == 0 ? Swatch.Cinder : Swatch.BasaltDark);
            }
            Claim(build, spot, radius + 0.4f);
        }

        void Camp(CaveBuild build, CaveChamber chamber)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            if (!Spot(build, center, 0.1f, 0.55f, 2.4f, -40f, -3.4f, 1.6f, out Vector3 spot, out Vector3 away)) return;
            MeshKit kit = build.KitAt(spot);
            CaveMark mark = Open(build, CavePropKind.Wood);
            for (int k = 0; k < 9; k++)
            {
                float angle = k * Mathf.PI * 2f / 9f;
                int roll = build.random.Next();
                ItemFrame stone = build.Easel(kit, spot + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 0.62f, Quaternion.Euler(0f, k * 53f, 0f));
                stone.Mottled(Vector3.up * 0.06f, Quaternion.Euler(0f, 0f, k * 17f), new Vector3(0.18f, 0.14f, 0.16f), 1, 0.14f, roll & 1023, k % 3 == 0 ? Swatch.StoneBlockDark : Swatch.Gravel, Swatch.StoneBlock, Swatch.Soot);
            }
            ItemFrame hearth = build.Easel(kit, spot, Quaternion.identity);
            for (int k = 0; k < 3; k++)
            {
                Quaternion turn = Quaternion.Euler(0f, k * 60f + build.Range(-10f, 10f), 0f);
                hearth.Timber(turn * new Vector3(0f, 0.08f, -0.4f), turn * new Vector3(0f, 0.17f, 0.36f), 0.06f, 0.05f, 6, k == 1 ? Swatch.Soot : Swatch.BarkDark, k + 3);
            }
            if (build.context.campfirePrefab != null)
            {
                Object.Instantiate(build.context.campfirePrefab, spot + Vector3.up * 0.05f, Quaternion.identity, build.root.transform);
                caveLightCount++;
            }
            Close(build, mark);
            Vector3 tangent = new Vector3(-away.z, 0f, away.x);
            mark = Open(build, CavePropKind.Wood);
            Vector3 bed = spot + away * -1.9f + tangent * 0.4f;
            bed.y = GetHeight(bed.x, bed.z);
            float bedYaw = Mathf.Atan2(tangent.x, tangent.z) * Mathf.Rad2Deg;
            Swatch quilt = build.Chance(0.5f) ? Swatch.ClothRed : Swatch.ClothOlive;
            ItemFrame rest = build.Easel(kit, bed, Quaternion.Euler(0f, bedYaw, 0f));
            rest.Cushion(new Vector3(0f, 0.05f, 0f), new Vector3(0.94f, 0.12f, 1.98f), 0.05f, Swatch.HayDark, Swatch.Hay, Swatch.BrassDark);
            PoiProps.SleepingBag(rest, new Vector3(0f, 0.1f, 0f), 180f, 1.78f, quilt);
            PoiProps.Lantern(rest, new Vector3(0.66f, 0f, 0.7f));
            CaveShapes.Backpack(rest.Sub(new Vector3(-0.72f, 0f, 0.62f), PoiShapes.Yaw(28f)), quilt);
            Close(build, mark);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 seat = spot + tangent * (s * 1.55f) + away * 0.4f;
                seat.y = GetHeight(seat.x, seat.z);
                float seatYaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
                mark = Open(build, CavePropKind.Wood);
                ItemFrame log = build.Easel(kit, seat, Quaternion.Euler(0f, seatYaw, 0f));
                log.Timber(new Vector3(-0.55f, 0.18f, 0f), new Vector3(0.55f, 0.19f, 0f), 0.2f, 0.185f, 9, Swatch.BarkLight, s + 5);
                AddSphere(build, seat + Vector3.up * 0.2f, 0.22f);
                Close(build, mark);
            }
            Vector3 barrel = spot + away * 1.6f - tangent * 1.3f;
            barrel.y = GetHeight(barrel.x, barrel.z);
            mark = Open(build, CavePropKind.Wood);
            PoiFurniture.Cask(build.Easel(kit, barrel - Vector3.up * 0.03f, Quaternion.identity), Swatch.WoodLight, Swatch.PlankDark);
            AddCapsule(build, barrel, 0.32f, 0.95f);
            Close(build, mark);
            Claim(build, spot, 2.4f);
            AddObstacle(spot, 1.2f);
            AddObstacle(barrel, 0.4f);
            Vector3 crate = spot + away * 1.7f + tangent * 1.2f;
            crate.y = GetHeight(crate.x, crate.z);
            if (build.context.pois != null && build.context.lootPoi >= 0)
            {
                build.context.pois.AddCrateSpot(build.context.lootPoi, crate, Mathf.Atan2(-away.x, -away.z) * Mathf.Rad2Deg, false);
                caveCrateCount++;
                AddObstacle(crate, 0.7f);
            }
            Vector3 torch = spot - away * 0.2f - tangent * 2.3f;
            torch.y = GetHeight(torch.x, torch.z);
            if (build.layout.Distance(torch + Vector3.up) < -0.5f) Torch(build, torch);
        }

        void MineYard(CaveBuild build, CaveChamber chamber)
        {
            var center = new Vector2(chamber.center.x, chamber.center.z);
            if (!Spot(build, center, 0.3f, 0.95f, 1.5f, -3.5f, -0.9f, 1.7f, out Vector3 spot, out Vector3 away)) return;
            MeshKit kit = build.KitAt(spot);
            Vector3 tangent = new Vector3(-away.z, 0f, away.x);
            float yaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            CaveMark mark = Open(build, CavePropKind.Wood);
            ItemFrame yard = build.Easel(kit, spot, rotation);
            yard.Crate(new Vector3(0f, 0.32f, 0f), Quaternion.identity, new Vector3(0.9f, 0.64f, 0.7f), Swatch.PlankDark);
            Vector3 along = Quaternion.Inverse(rotation) * tangent;
            yard.Crate(along * 0.95f + Vector3.up * 0.31f, PoiShapes.Yaw(8f), new Vector3(0.8f, 0.62f, 0.65f), Swatch.PlankLight);
            yard.Crate(along * 0.4f + Vector3.up * 0.93f, PoiShapes.Yaw(-12f), new Vector3(0.75f, 0.58f, 0.6f), Swatch.PlankLight);
            CaveShapes.MinerTools(yard, along);
            for (int k = 0; k < 5; k++)
            {
                Vector3 nugget = spot + tangent * build.Range(-0.3f, 1.2f) + away * build.Range(0.6f, 1.1f);
                nugget.y = GetHeight(nugget.x, nugget.z);
                CaveShapes.Ore(build.Easel(kit, nugget, Quaternion.Euler(0f, k * 70f, 0f)), k % 2 == 0, build.random.Next() & 1023);
            }
            AddSphere(build, spot + Vector3.up * 0.5f + tangent * 0.45f, 0.75f);
            Close(build, mark);
            Claim(build, spot + tangent * 0.45f, 1.5f);
            AddObstacle(spot + tangent * 0.45f, 1.1f);
            Vector3 torch = spot - tangent * 1.4f;
            torch.y = GetHeight(torch.x, torch.z);
            if (build.layout.Distance(torch + Vector3.up) < -0.4f && Free(build, torch, 0.3f)) Torch(build, torch);
        }

        bool TimberFrame(CaveBuild build, Vector3 axis, Vector3 side, bool torch)
        {
            CaveLayout layout = build.layout;
            float floor = GetHeight(axis.x, axis.z);
            var center = new Vector3(axis.x, floor, axis.z);
            if (!FramePost(layout, center, side, out float right) || !FramePost(layout, center, -side, out float left)) return false;
            Vector3 rightFoot = center + side * right;
            Vector3 leftFoot = center - side * left;
            rightFoot.y = GetHeight(rightFoot.x, rightFoot.z);
            leftFoot.y = GetHeight(leftFoot.x, leftFoot.z);
            float top = Mathf.Min(layout.Ceiling(rightFoot.x, rightFoot.y, rightFoot.z, 9f), layout.Ceiling(leftFoot.x, leftFoot.y, leftFoot.z, 9f));
            top = Mathf.Min(top, layout.Ceiling(center.x, floor, center.z, 9f)) - 0.3f;
            if (top - floor < 2.7f || right + left < 2.4f) return false;
            float yaw = Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            MeshKit kit = build.KitAt(center);
            Vector3 middle = (rightFoot + leftFoot) * 0.5f;
            CaveMark mark = Open(build, CavePropKind.Wood);
            CaveShapes.Prop(build.Easel(kit, rightFoot, rotation), top - rightFoot.y, -1f);
            CaveShapes.Prop(build.Easel(kit, leftFoot, rotation), top - leftFoot.y, 1f);
            CaveShapes.Lintel(build.Easel(kit, new Vector3(middle.x, top, middle.z), rotation), right + left);
            AddCapsule(build, rightFoot, 0.2f, top - rightFoot.y);
            AddCapsule(build, leftFoot, 0.2f, top - leftFoot.y);
            Claim(build, rightFoot, 0.3f);
            Claim(build, leftFoot, 0.3f);
            if (torch && build.context.torchPrefab != null)
            {
                Vector3 mount = rightFoot - side * 0.24f + Vector3.up * Mathf.Min(1.75f, top - rightFoot.y - 0.5f);
                kit.Box(mount - Vector3.up * 0.08f, rotation, new Vector3(0.14f, 0.1f, 0.14f), Swatch.MetalDark);
                Object.Instantiate(build.context.torchPrefab, mount, Quaternion.identity, build.root.transform);
                caveLightCount++;
            }
            Close(build, mark, rightFoot, leftFoot);
            return true;
        }

        static bool FramePost(CaveLayout layout, Vector3 center, Vector3 direction, out float reach)
        {
            reach = 0f;
            for (float distance = 0.8f; distance < 5f; distance += 0.15f)
            {
                Vector3 point = center + direction * distance;
                if (layout.Distance(new Vector3(point.x, center.y + 1.1f, point.z)) < -0.5f) continue;
                reach = distance - 0.2f;
                return reach > 1f;
            }
            return false;
        }

        void PlaceOre(CaveBuild build, CaveChamber chamber, bool metal)
        {
            GameObject prefab = metal ? build.context.metalPrefab : build.context.stonePrefab;
            if (prefab == null) prefab = metal ? build.context.stonePrefab : build.context.metalPrefab;
            if (prefab == null || build.nodes >= 999) return;
            var center = new Vector2(chamber.center.x, chamber.center.z);
            float scale = build.Range(1f, 1.25f);
            if (!Spot(build, center, 0.4f, 1f, 0.95f * scale, -2.5f, -0.6f, 1.5f, out Vector3 spot, out Vector3 _)) return;
            int nodeId = caveNodeBase + build.index * 1000 + build.nodes;
            float turn = build.Range(0f, 360f);
            Vector3 size = prefab.transform.localScale * scale;
            ScatterSeat seat = ScatterSeat.Of(prefab);
            Seating seating = seat != null ? Settle(seat, spot.x, spot.z, turn, size, new SeatStyle { follow = 0.8f, sink = 0.08f }) : new Seating { position = spot - Vector3.up * 0.12f, rotation = Quaternion.Euler(0f, turn, 0f) };
            GameObject instance = Object.Instantiate(prefab, seating.position, seating.rotation, build.root.transform);
            instance.name = prefab.name;
            instance.transform.localScale = size;
            var node = instance.GetComponent<ResourceNode>();
            node.nodeId = nodeId;
            node.Initialize();
            nodes[nodeId] = node;
            nodeList.Add(node);
            build.nodes++;
            caveNodeCount++;
            Claim(build, spot, 0.95f * scale);
            AddObstacle(spot, 1f * scale);
        }

        void PlaceCrate(CaveBuild build, CaveChamber chamber)
        {
            PoiGenerator pois = build.context.pois;
            if (pois == null || build.context.lootPoi < 0) return;
            var center = new Vector2(chamber.center.x, chamber.center.z);
            if (!Spot(build, center, 0.35f, 1f, 0.75f, -2f, -0.7f, 1.4f, out Vector3 spot, out Vector3 away)) return;
            pois.AddCrateSpot(build.context.lootPoi, spot, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg, false);
            caveCrateCount++;
            Claim(build, spot, 0.75f);
            AddObstacle(spot, 0.7f);
        }

        void DecorateMouth(CaveBuild build, CaveMouth mouth, int index)
        {
            CaveLayout layout = build.layout;
            var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            var side = new Vector3(-outward.z, 0f, outward.x);
            float spring = mouth.height * 0.38f;
            float dome = mouth.height - spring;
            float yaw = Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg;
            if (RimPoint(mouth.position + Vector3.up * mouth.height, outward, out Vector3 top))
            {
                var size = new Vector3(build.Range(1.1f, 1.4f), build.Range(0.75f, 1f), mouth.halfWidth * build.Range(1.05f, 1.3f));
                Slab(build, top + Vector3.up * (size.y * 0.45f) + outward * 0.2f, size, yaw + build.Range(-8f, 8f), build.Range(-7f, 7f), false);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                float theta = s > 0 ? build.Range(0.45f, 0.75f) : Mathf.PI - build.Range(0.45f, 0.75f);
                float u = Mathf.Cos(theta) * mouth.halfWidth;
                float v = spring + Mathf.Sin(theta) * dome;
                if (RimPoint(mouth.position + side * u + Vector3.up * v, outward, out Vector3 shoulder))
                {
                    Vector3 radial = (side * u + Vector3.up * (v - spring)).normalized;
                    float scale = build.Range(1.1f, 1.5f);
                    var size = new Vector3(scale * build.Range(0.85f, 1.1f), scale * build.Range(1.1f, 1.4f), scale * build.Range(0.9f, 1.25f));
                    Slab(build, shoulder + radial * (scale * 0.55f), size, yaw + build.Range(-25f, 25f), s * build.Range(6f, 18f), false);
                }
                if (RimPoint(mouth.position + side * (s * mouth.halfWidth) + Vector3.up * (spring * 0.3f), outward, out Vector3 foot))
                {
                    float scale = build.Range(1.3f, 1.9f);
                    var size = new Vector3(scale * build.Range(0.9f, 1.2f), scale * build.Range(0.75f, 1f), scale * build.Range(1f, 1.35f));
                    Slab(build, foot + side * (s * scale * 0.62f) + outward * build.Range(0.4f, 1.4f) + Vector3.down * (scale * 0.2f), size, yaw + build.Range(-30f, 30f), s * build.Range(-8f, 8f), true);
                }
                for (int k = 0; k < 2; k++)
                {
                    Vector3 scatter = mouth.trench + side * (s * (mouth.halfWidth + build.Range(1.8f, 5f))) + outward * build.Range(-6f, 3f);
                    scatter.y = GetHeight(scatter.x, scatter.z);
                    if (layout.Distance(scatter + Vector3.up * 0.5f) < 0.6f || !build.Chance(0.75f)) continue;
                    float scale = build.Range(0.45f, 1.1f);
                    Slab(build, scatter + Vector3.up * (scale * 0.15f), new Vector3(scale * build.Range(0.9f, 1.3f), scale * build.Range(0.55f, 0.8f), scale), build.Range(0f, 360f), build.Range(-10f, 10f), true);
                }
            }
            for (int k = 0; k < 3; k++)
            {
                Vector3 above = mouth.position - outward * build.Range(3f, 9f) + side * build.Range(-mouth.halfWidth * 1.6f, mouth.halfWidth * 1.6f);
                above.y = RawSurface(above.x, above.z);
                if (layout.Distance(above) < 1.2f || !build.Chance(0.7f)) continue;
                float scale = build.Range(0.5f, 1.2f);
                Slab(build, above + Vector3.down * (scale * 0.25f), new Vector3(scale * 1.2f, scale * 0.7f, scale), build.Range(0f, 360f), build.Range(-12f, 12f), true);
            }
            for (int k = 0; k < 3; k++)
            {
                float t = build.Range(0.15f, 0.85f);
                Vector3 axis = Vector3.Lerp(mouth.trench, mouth.position, t);
                float sign = build.Chance(0.5f) ? 1f : -1f;
                if (WallFoot(build, new Vector3(axis.x, GetHeight(axis.x, axis.z), axis.z), side * sign, mouth.halfWidth, -1.2f, -0.2f, out Vector3 rubble)) Rubble(build, rubble, build.Range(0.25f, 0.55f));
            }
            FramePortal(build, mouth, index);
            CaveTheme theme = layout.chambers[0].theme;
            bool lit = theme == CaveTheme.Camp || theme == CaveTheme.Mine || build.Chance(0.4f);
            if (!lit) return;
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 foot = mouth.position - outward * 2.2f + side * (s * Mathf.Max(1.2f, mouth.halfWidth - 0.75f));
                foot.y = GetHeight(foot.x, foot.z);
                if (layout.Distance(foot + Vector3.up * 1.2f) < -0.35f && Free(build, foot, 0.3f)) Torch(build, foot);
            }
        }

        void Slab(CaveBuild build, Vector3 center, Vector3 radii, float yaw, float roll, bool shown)
        {
            if (!SlabFits(build, center, radii, yaw, roll)) return;
            if (shown && SmoothNormal(surfaceHeights, center.x, center.z, 0f).y < 0.74f) shown = false;
            Quaternion rotation = Quaternion.Euler(0f, yaw, roll);
            float pick = (build.random.Next() & 1023) / 1024f;
            bool wide = radii.z > radii.x;
            var turned = new Vector3(radii.z, radii.y, radii.x);
            CaveRockForm form = radii.y < Mathf.Max(radii.x, radii.z) * 0.6f ? CaveRockForm.Slab : radii.y > Mathf.Max(radii.x, radii.z) * 1.05f ? CaveRockForm.Pillar : CaveRockForm.Block;
            if (shown) AddBoulder(build, form, center, wide ? rotation * Quaternion.Euler(0f, 90f, 0f) : rotation, wide ? turned : radii, pick, worldGeneration >= 2, false);
            float thin = Mathf.Min(radii.x, Mathf.Min(radii.y, radii.z)) * 0.85f;
            Vector3 axis = radii.z >= radii.x ? rotation * Vector3.forward * Mathf.Max(0f, radii.z - thin) : rotation * Vector3.right * Mathf.Max(0f, radii.x - thin);
            if (shown && worldGeneration < 2)
            {
                AddSphere(build, center + axis * 0.6f, thin);
                AddSphere(build, center - axis * 0.6f, thin);
            }
            Claim(build, center, Mathf.Max(radii.x, radii.z) * 0.8f);
        }

        bool SlabFits(CaveBuild build, Vector3 center, Vector3 radii, float yaw, float roll)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, roll);
            float reach = Mathf.Max(radii.x, Mathf.Max(radii.y, radii.z)) * 1.25f;
            for (int k = 0; k < 6; k++)
            {
                Vector3 local = k == 0 ? Vector3.right : k == 1 ? Vector3.left : k == 2 ? Vector3.forward : k == 3 ? Vector3.back : k == 4 ? Vector3.down : Vector3.zero;
                Vector3 point = center + rotation * Vector3.Scale(local, radii) * 1.1f;
                if (point.y > GetHeight(point.x, point.z) + 2.6f) continue;
                if (WalkwayDistance(build.layout, point.x, point.z) < 0f) return false;
            }
            return reach > 0f;
        }

        static float WalkwayDistance(CaveLayout layout, float x, float z)
        {
            float best = float.MaxValue;
            for (int t = 0; t < layout.tunnels.Count; t++)
            {
                CaveTunnel tunnel = layout.tunnels[t];
                if (tunnel.Column(x, z, out float radial, out float halfWidth, out float _, out float _)) best = Mathf.Min(best, radial - halfWidth * 0.85f);
            }
            for (int m = 0; m < layout.mouths.Count; m++)
            {
                CaveMouth mouth = layout.mouths[m];
                var start = new Vector2(mouth.trench.x, mouth.trench.z);
                Vector2 end = start + mouth.approach * 10f;
                var point = new Vector2(x, z);
                Vector2 segment = end - start;
                float t = Mathf.Clamp01(Vector2.Dot(point - start, segment) / segment.sqrMagnitude);
                best = Mathf.Min(best, Vector2.Distance(point, start + segment * t) - mouth.halfWidth * 0.85f);
            }
            return best;
        }

        bool RimPoint(Vector3 start, Vector3 outward, out Vector3 rim)
        {
            for (float t = -2f; t <= 16f; t += 0.4f)
            {
                Vector3 point = start + outward * t;
                if (point.y < RawSurface(point.x, point.z)) continue;
                rim = point;
                return t > -1.9f;
            }
            rim = start;
            return false;
        }

        void Torch(CaveBuild build, Vector3 foot)
        {
            const float height = 1.45f;
            MeshKit kit = build.KitAt(foot);
            CaveMark mark = Open(build, CavePropKind.Wood);
            CaveShapes.TorchPole(build.Easel(kit, foot, Quaternion.identity), height, PoiGoods.Seed(foot));
            AddCapsule(build, foot, 0.12f, height);
            Claim(build, foot, 0.3f);
            if (build.context.torchPrefab != null)
            {
                Object.Instantiate(build.context.torchPrefab, foot + Vector3.up * (height + 0.06f), Quaternion.identity, build.root.transform);
                caveLightCount++;
            }
            Close(build, mark);
        }

        static void AddSphere(CaveBuild build, Vector3 center, float radius)
        {
            var sphere = build.rocks.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
            build.solids.Add(sphere);
        }

        static void AddCapsule(CaveBuild build, Vector3 foot, float radius, float height)
        {
            var capsule = build.rocks.AddComponent<CapsuleCollider>();
            capsule.direction = 1;
            capsule.radius = radius;
            capsule.height = Mathf.Max(height, radius * 2f);
            capsule.center = foot + Vector3.up * (capsule.height * 0.5f);
            build.solids.Add(capsule);
        }
    }
}
