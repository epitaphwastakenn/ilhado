using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        struct StoneVertex
        {
            public Vector3 position;
            public Color32 color;
            public Color32 look;
        }

        const float cragTile = 80f;
        const int cragSide = 18;
        const int cragGroup = 2;
        const int roofGroup = 3;
        const int dustCount = 520;

        static readonly VertexAttributeDescriptor[] stonePacking =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4)
        };

        readonly List<CavernCascade> cascades = new List<CavernCascade>();
        readonly List<Vector4> worldPillars = new List<Vector4>();
        readonly List<Vector4> worldArches = new List<Vector4>();

        public IReadOnlyList<CavernCascade> cavernFalls => cascades;
        public IReadOnlyList<Vector4> cavernPillars => worldPillars;
        public IReadOnlyList<Vector4> cavernArches => worldArches;

        IEnumerator<LoadPause> BuildCeiling(int worldSeed)
        {
            if (ceilingHeights == null) yield break;
            ceilingRoot = new GameObject("Teto") { layer = Layers.world };
            ceilingRoot.transform.SetParent(transform, false);
            CavernLibrary library = CavernLibrary.instance;
            bool shown = library != null && library.stone != null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (library == null) Debug.LogWarning("[Mundo] Abismo sem os materiais da caverna: rode CavernBuilder.Run.");
            CavernGround ground = OpenGround(worldSeed);
            int side = CeilingSide();
            var roofs = new StoneKit[side * side];
            var crags = new StoneKit[cragSide * cragSide];
            var stars = new List<CavernVault.Star>();
            crags = earlyCrags ?? crags;
            earlyCrags = null;
            yield return LoadPause.Work(() => CarveCavern(ground, worldSeed, roofs, crags, stars, side));
            var meshes = new List<Mesh>();
            var colliders = new List<MeshCollider>();
            plan.Begin(LoadStep.Caves, crags.Length + roofs.Length);
            StoneKit[] cragShapes = null;
            StoneKit[] roofShapes = null;
            if (shown)
            {
                yield return LoadPause.Work(() =>
                {
                    cragShapes = Gather(crags, cragSide, cragGroup);
                    roofShapes = Gather(roofs, side, roofGroup);
                });
            }
            for (int k = 0; k < crags.Length; k++)
            {
                plan.Advance();
                StoneKit kit = crags[k];
                crags[k] = null;
                if (kit.points.Count == 0) continue;
                for (int i = 0; i < kit.seats.Count; i++) AddObstacle(kit.seats[i], kit.seats[i].w);
                if (kit.hullIndices.Count > 0)
                {
                    var solid = new Mesh { name = "FalesiaColisao", indexFormat = kit.hullPoints.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                    solid.SetVertices(kit.hullPoints);
                    solid.SetIndices(kit.hullIndices, MeshTopology.Triangles, 0, true);
                    AddSolid(solid, "Falésia colisor", meshes, colliders);
                }
                yield return LoadPause.slice;
            }
            for (int k = 0; shown && k < cragShapes.Length; k++)
            {
                if (cragShapes[k] != null) ShowStone(StoneMesh(cragShapes[k], "Falesia"), "Falésia " + k, library.stone, true);
                cragShapes[k] = null;
                yield return LoadPause.slice;
            }
            for (int k = 0; shown && k < roofShapes.Length; k++)
            {
                if (roofShapes[k] != null) ShowStone(StoneMesh(roofShapes[k], "Teto"), "Teto " + k, library.roof != null ? library.roof : library.stone, false);
                roofShapes[k] = null;
                yield return LoadPause.slice;
            }
            for (int tile = 0; tile < roofs.Length; tile++)
            {
                plan.Advance();
                roofs[tile] = null;
                Mesh solid = CeilingSolid(tile % side, tile / side);
                if (solid != null) ceilingColliders.Add(AddSolid(solid, "Teto colisor", meshes, colliders));
                yield return LoadPause.slice;
            }
            RaiseVeil(library, shown, meshes, colliders);
            yield return LoadPause.slice;
            if (shown)
            {
                ShowSheet(StarMesh(stars), "Constelações", library.star, new Bounds(new Vector3(0f, 180f, 0f), new Vector3(1300f, 240f, 1300f)));
                ShowSheet(DustMesh(worldSeed), "Poeira de lume", library.dust, new Bounds(Vector3.zero, Vector3.one * 4000f));
                yield return LoadPause.slice;
                yield return LoadPause.Run(RunWaters(library, ground, worldSeed));
            }
            PlaceHums();
            yield return LoadPause.Run(BakeColliders(meshes, colliders));
        }

        static StoneKit[] Gather(StoneKit[] tiles, int side, int group)
        {
            int wide = (side + group - 1) / group;
            var gathered = new StoneKit[wide * wide];
            for (int k = 0; k < tiles.Length; k++)
            {
                if (tiles[k].points.Count == 0) continue;
                int at = k / side / group * wide + k % side / group;
                if (gathered[at] == null) gathered[at] = new StoneKit();
                gathered[at].Append(tiles[k]);
            }
            return gathered;
        }

        CavernGround OpenGround(int worldSeed)
        {
            var ground = new CavernGround { shape = terrainShape, noise = new WorldNoise(WorldNoise.Combine(worldSeed, 4411)), seed = worldSeed, height = SurfaceHeight };
            ground.inPiece = InPiece;
            ground.onRoad = NearRoad;
            ground.blocked = Occupied;
            ground.crowded = (x, z, radius) => Occupied(x, z, radius) || Crowded(x, z, radius);
            return ground;
        }

        bool InPiece(float x, float z, float margin)
        {
            if (Crowded(x, z, margin - 1.5f)) return true;
            IReadOnlyList<CavernSite> sites = terrainShape.cavernSites;
            for (int i = 0; i < sites.Count; i++) if (sites[i].radius <= 100f && (sites[i].center - new Vector2(x, z)).sqrMagnitude < (sites[i].radius + margin) * (sites[i].radius + margin)) return true;
            return false;
        }

        bool Crowded(float x, float z, float radius)
        {
            PoiGenerator pois = ResolvePois();
            if (pois == null) return false;
            IReadOnlyList<PoiSite> places = pois.siteList;
            for (int i = 0; i < places.Count; i++)
            {
                PoiInfo place = places[i].info;
                if (place.radius > 40f) continue;
                float reach = place.radius + radius + 1.5f;
                float dx = x - place.position.x;
                float dz = z - place.position.z;
                if (dx * dx + dz * dz < reach * reach) return true;
            }
            return false;
        }

        bool Occupied(float x, float z, float radius)
        {
            IReadOnlyList<CavernSite> sites = terrainShape.cavernSites;
            for (int i = 0; i < sites.Count; i++)
            {
                CavernSite site = sites[i];
                if (site.radius > 100f) continue;
                float dx = x - site.center.x;
                float dz = z - site.center.y;
                float reach = site.radius + radius + 2f;
                if (dx * dx + dz * dz > reach * reach) continue;
                if (site.id != "ponte") return true;
                float turn = site.yaw * Mathf.Deg2Rad;
                float across = dx * Mathf.Cos(turn) - dz * Mathf.Sin(turn);
                float along = dx * Mathf.Sin(turn) + dz * Mathf.Cos(turn);
                if (Mathf.Abs(across) < 33f + radius || Mathf.Abs(along) > 22f - radius * 0.4f) return true;
            }
            for (int i = 0; i < cascades.Count; i++)
            {
                CavernCascade fall = cascades[i];
                Vector2 foot = new Vector2(fall.foot.x, fall.foot.z);
                Vector2 way = new Vector2(x, z) - foot;
                float ahead = Vector2.Dot(way, fall.inward);
                float beside = Mathf.Abs(way.x * -fall.inward.y + way.y * fall.inward.x);
                if (ahead > -13f && ahead < 13f && beside < fall.width * 0.62f + radius) return true;
            }
            if (radius < 0f) return false;
            PoiGenerator pois = ResolvePois();
            if (pois != null)
            {
                IReadOnlyList<PoiSite> places = pois.siteList;
                for (int i = 0; i < places.Count; i++)
                {
                    PoiInfo place = places[i].info;
                    if (places[i].cavern.Length > 0 || place.radius > 40f) continue;
                    float reach = place.radius * 0.8f + radius;
                    float px = x - place.position.x;
                    float pz = z - place.position.z;
                    if (px * px + pz * pz < reach * reach) return true;
                }
            }
            IReadOnlyList<Vector3> openings = terrainShape.cavernOpenings;
            for (int i = 0; i < openings.Count; i++)
            {
                float reach = openings[i].y + radius + 1.6f;
                if (new Vector2(openings[i].x - x, openings[i].z - z).sqrMagnitude < reach * reach) return true;
            }
            if (NearRoad(x, z, radius + 2.4f) || terrainShape.NearStream(x, z, radius + 3.6f) || InClearing(new Vector2(x, z), radius + 19f)) return true;
            for (int c = 0; c < caveLayouts.Count; c++)
            {
                List<CaveMouth> mouths = caveLayouts[c].mouths;
                for (int m = 0; m < mouths.Count; m++)
                {
                    float dx = x - mouths[m].position.x;
                    float dz = z - mouths[m].position.z;
                    float reach = 13f + radius;
                    if (dx * dx + dz * dz < reach * reach) return true;
                }
            }
            if (caveLayouts.Count == 0) return false;
            float ring = radius + 1.5f;
            return IsCaveFootprint(x, z) || IsCaveFootprint(x + ring, z) || IsCaveFootprint(x - ring, z) || IsCaveFootprint(x, z + ring) || IsCaveFootprint(x, z - ring);
        }

        void CarveCavern(CavernGround ground, int worldSeed, StoneKit[] roofs, StoneKit[] crags, List<CavernVault.Star> stars, int side)
        {
            Parallel.For(0, roofs.Length, tile =>
            {
                roofs[tile] = new StoneKit();
                RoofFaces(roofs[tile], ground, tile % side, tile / side);
            });
            StoneKit CragAt(float x, float z)
            {
                int i = Mathf.Clamp(Mathf.FloorToInt(x / cragTile) + cragSide / 2, 0, cragSide - 1);
                int j = Mathf.Clamp(Mathf.FloorToInt(z / cragTile) + cragSide / 2, 0, cragSide - 1);
                return crags[j * cragSide + i];
            }
            CavernVault.Curtain(ground, worldSeed, CeilingAt, CragAt);
            int[] before = System.Array.ConvertAll(crags, kit => kit.hullIndices.Count);
            CavernArches.Raise(ground, lots.arches, CragAt, worldArches);
            int[] after = System.Array.ConvertAll(crags, kit => kit.hullIndices.Count);
            CavernVault.Pillars(ground, lots, CeilingAt, CragAt, worldPillars);
            for (int i = 0; i < cascades.Count; i++) CavernVault.Mouth(CragAt(cascades[i].lip.x, cascades[i].lip.z), ground, cascades[i], WorldNoise.Combine(worldSeed, 600 + i));
            for (int i = 0; i < cascades.Count; i++) CavernVault.Stones(CragAt(cascades[i].foot.x, cascades[i].foot.z), ground, cascades[i], WorldNoise.Combine(worldSeed, 640 + i));
            PlugPockets(ground, crags, before, after, worldSeed);
            CavernCulverts.Raise(ground, CragAt);
            CavernVault.Stalactites(ground, worldSeed, CeilingAt, (x, z) => roofs[CeilingTileAt(x, z, side)]);
            CavernVault.Shaft(roofs[CeilingTileAt(0f, 0f, side)], ground, CeilingAt);
            CavernVault.Stars(ground, worldSeed, CeilingAt, stars);
        }

        static Mesh StoneMesh(StoneKit kit, string name)
        {
            int count = kit.points.Count;
            var data = new StoneVertex[count];
            for (int i = 0; i < count; i++)
            {
                Vector4 look = kit.looks[i];
                data[i] = new StoneVertex { position = kit.points[i], color = kit.colors[i], look = new Color(look.x, look.y, look.z, look.w) };
            }
            var mesh = new Mesh { name = name, indexFormat = count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertexBufferParams(count, stonePacking);
            mesh.SetVertexBufferData(data, 0, 0, count);
            mesh.SetIndices(kit.indices, MeshTopology.Triangles, 0, false);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            return mesh;
        }

        MeshRenderer ShowStone(Mesh mesh, string name, Material material, bool shadows)
        {
            ownedAssets.Add(mesh);
            var holder = new GameObject(name) { layer = Layers.world };
            holder.transform.SetParent(ceilingRoot.transform, false);
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var shown = holder.AddComponent<MeshRenderer>();
            shown.sharedMaterial = material;
            shown.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            shown.receiveShadows = true;
            shown.lightProbeUsage = LightProbeUsage.Off;
            shown.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return shown;
        }

        MeshRenderer ShowSheet(Mesh mesh, string name, Material material, Bounds bounds)
        {
            if (material == null) return null;
            mesh.bounds = bounds;
            mesh.UploadMeshData(true);
            MeshRenderer shown = ShowStone(mesh, name, material, false);
            shown.receiveShadows = false;
            return shown;
        }

        MeshCollider AddSolid(Mesh mesh, string name, List<Mesh> meshes, List<MeshCollider> colliders)
        {
            ownedAssets.Add(mesh);
            var holder = new GameObject(name) { layer = Layers.world };
            holder.transform.SetParent(ceilingRoot.transform, false);
            var body = holder.AddComponent<MeshCollider>();
            body.cookingOptions = colliderCooking;
            meshes.Add(mesh);
            colliders.Add(body);
            return body;
        }

        static Mesh SheetMesh(SheetKit kit, string name, bool second)
        {
            var mesh = new Mesh { name = name, indexFormat = kit.points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(kit.points);
            mesh.SetColors(kit.colors);
            mesh.SetUVs(0, kit.first);
            if (second) mesh.SetUVs(1, kit.second);
            mesh.SetTriangles(kit.indices, 0);
            return mesh;
        }

        static Mesh StarMesh(List<CavernVault.Star> stars)
        {
            var kit = new SheetKit();
            for (int i = 0; i < stars.Count; i++)
            {
                CavernVault.Star star = stars[i];
                int start = kit.points.Count;
                for (int c = 0; c < 4; c++)
                {
                    float x = c == 0 || c == 3 ? -1f : 1f;
                    float y = c < 2 ? -1f : 1f;
                    bool end = star.thread && y > 0f;
                    Vector3 toward = end ? star.other * 2f - star.position : star.other;
                    kit.Point(end ? star.other : star.position, star.tint, new Vector4(toward.x, toward.y, toward.z, y), new Vector4(x, star.size, star.phase + (end ? 0.55f : 0f), star.thread ? 1f : 0f));
                }
                kit.Quad(start, start + 1, start + 2, start + 3);
            }
            return SheetMesh(kit, "Constelacoes", true);
        }

        static Mesh DustMesh(int seed)
        {
            var random = new System.Random(WorldNoise.Combine(seed, 6161));
            var kit = new SheetKit();
            for (int i = 0; i < dustCount; i++)
            {
                int start = kit.points.Count;
                var place = new Vector3((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
                float size = Mathf.Lerp(0.014f, 0.05f, Mathf.Pow((float)random.NextDouble(), 3f));
                float roll = i / (float)dustCount;
                for (int c = 0; c < 4; c++) kit.Point(place, Color.white, new Vector4(c == 0 || c == 3 ? -1f : 1f, c < 2 ? -1f : 1f, size, roll));
                kit.Quad(start, start + 1, start + 2, start + 3);
            }
            return SheetMesh(kit, "PoeiraDeLume", false);
        }

        void RaiseVeil(CavernLibrary library, bool shown, List<Mesh> meshes, List<MeshCollider> colliders)
        {
            Vector2 toward = terrainShape.PlanToWorld(300f, 100f);
            var root = new GameObject("O Véu") { layer = Layers.world };
            root.transform.SetParent(ceilingRoot.transform, false);
            root.transform.SetPositionAndRotation(new Vector3(0f, seaLevel, 0f), Quaternion.Euler(0f, Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg, 0f));
            var cloak = new StoneKit();
            VeilShape.Cloak(cloak);
            var robe = new StoneKit();
            VeilShape.Robe(robe);
            AddSolid(BareMesh(cloak, "VeuColisao"), "Véu colisor", meshes, colliders).transform.SetParent(root.transform, false);
            AddSolid(BareMesh(robe, "ManteColisao"), "Manto colisor", meshes, colliders).transform.SetParent(root.transform, false);
            AddObstacle(root.transform.position, 4f);
            if (!shown || library.veil == null || library.veilCore == null) return;
            VeilShape.Heart(robe);
            VeilShape.Shards(robe);
            VeilShape.Spikes(robe);
            var bounds = new Bounds(new Vector3(0f, 58f, 0f), new Vector3(118f, 146f, 118f));
            ShowSheet(VeilMesh(robe, "Manto"), "Manto", library.veilCore, bounds).transform.SetParent(root.transform, false);
            ShowSheet(VeilMesh(cloak, "Veu"), "Véu", library.veil, bounds).transform.SetParent(root.transform, false);
            var beam = new SheetKit();
            var normals = new List<Vector3>();
            CavernWaters.Shaft(beam, normals, CeilingAt(0f, 0f) + 22f, seaLevel + 92f, 9f, 34f);
            Mesh cone = SheetMesh(beam, "Claridade", false);
            cone.SetNormals(normals);
            cone.RecalculateBounds();
            ShowSheet(cone, "Claridade", library.shaft, cone.bounds);
        }

        static Mesh BareMesh(StoneKit kit, string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(kit.points);
            mesh.SetIndices(kit.indices, MeshTopology.Triangles, 0, true);
            return mesh;
        }

        static Mesh VeilMesh(StoneKit kit, string name)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(kit.points);
            mesh.SetColors(kit.colors);
            mesh.SetUVs(0, kit.looks);
            mesh.SetTriangles(kit.indices, 0);
            return mesh;
        }

        IEnumerator<LoadPause> RunWaters(CavernLibrary library, CavernGround ground, int worldSeed)
        {
            IReadOnlyList<CavernRiver> rivers = terrainShape.cavernRivers;
            for (int i = 0; i < rivers.Count; i++)
            {
                var water = new SheetKit();
                var spray = new SheetKit();
                int seed = WorldNoise.Combine(worldSeed, 700 + i);
                yield return LoadPause.Work(() =>
                {
                    if (i < cascades.Count) CavernWaters.Falls(water, spray, cascades[i], rivers[i].halves[rivers[i].first], seed);
                    CavernWaters.Stream(water, ground, rivers[i]);
                });
                Mesh flow = SheetMesh(water, "Riacho", true);
                flow.RecalculateBounds();
                ShowSheet(flow, "Riacho " + i, library.fall, flow.bounds);
                if (spray.points.Count == 0) continue;
                ShowSheet(SheetMesh(spray, "Respingo", true), "Respingo " + i, library.mist, new Bounds(Vector3.Lerp(cascades[i].foot, cascades[i].lip, 0.4f), new Vector3(70f, 160f, 70f)));
                yield return LoadPause.slice;
            }
            var haze = new SheetKit();
            CavernWaters.LakeMist(haze, ground, WorldNoise.Combine(worldSeed, 790));
            ShowSheet(SheetMesh(haze, "NevoaDoLago", true), "Névoa do lago", library.mist, new Bounds(new Vector3(0f, seaLevel + 10f, 0f), new Vector3(520f, 90f, 520f)));
        }

        void PlaceHums()
        {
            void Hum(string name, Vector3 position, SfxId sound, float reach, float volume)
            {
                var holder = new GameObject(name);
                holder.transform.SetParent(ceilingRoot.transform, false);
                holder.transform.position = position;
                holder.AddComponent<AbismoHum>().Setup(sound, reach, volume);
            }
            for (int i = 0; i < cascades.Count; i++) Hum("Som da queda", cascades[i].foot + Vector3.up * 3f, SfxId.Waterfall, 95f, 0.85f);
            Hum("Som do Véu", new Vector3(0f, seaLevel + 14f, 0f), SfxId.CrystalHum, 120f, 0.5f);
        }
    }
}
