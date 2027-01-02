using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float seaChunk = 80f;
        const float seaOrigin = -OceanShape.side * 0.5f;
        const int seaSide = 40;
        const int coarseCells = 16;
        const int fineCells = 32;
        const int seaTexels = 32;
        const int farCell = 20;
        const int farTile = 20;
        const float farSink = 0.7f;
        const int seaNodeStart = 400000;
        const int seaNodeStride = 9000;

        float[][] seaGrids;
        Color32[] seaColors;
        Material seaMaterial;
        GameObject seaRoot;
        bool[] seaLasting;
        TerrainPainter seaPainter;
        OceanShape.Islet scatterIslet;
        int scatterIsletIndex;

        public OceanShape ocean { get; private set; }
        public bool hasOcean => ocean != null;
        public float reachRadius => ocean != null ? OceanShape.reach : boundaryRadius;
        public float chartSize => ocean != null ? OceanShape.side : extent;
        public Texture seaColorTexture => seaMaterial != null ? seaMaterial.mainTexture : null;
        public float oceanMilliseconds { get; private set; }

        public bool InOcean(float x, float z) => ocean != null && seaGrids != null && (x < origin || z < origin || x > origin + extent || z > origin + extent);

        void ForgetOcean()
        {
            ocean = null;
            chart = null;
            seaGrids = null;
            seaColors = null;
            seaMaterial = null;
            seaLasting = null;
            seaPainter = null;
            scatterIslet = null;
            if (seaRoot != null) Discard(seaRoot);
            seaRoot = null;
        }

        static bool InnerChunk(int cx, int cz) => cx >= 11 && cx < 29 && cz >= 11 && cz < 29;

        void BuildOceanHeights(int worldSeed)
        {
            if (ocean == null) return;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            Parallel.For(0, verts, j =>
            {
                float z = origin + j * step;
                for (int i = 0; i < verts; i++)
                {
                    float x = origin + i * step;
                    float share = OceanShape.JoinAt(x, z);
                    int index = j * verts + i;
                    float deep = seaLevel - heights[index];
                    if (biome == Biome.Desert && deep > 5f && x * x + z * z > 250000f) share = Mathf.Max(share, TerrainShape.SmoothStep01((deep - 5f) / 4f));
                    if (share <= 0f) continue;
                    heights[index] = Mathf.Lerp(heights[index], seaLevel + ocean.HeightAt(x, z), share);
                }
            });
            for (int k = 1; k < verts - 1; k += 2)
            {
                heights[k] = (heights[k - 1] + heights[k + 1]) * 0.5f;
                int top = (verts - 1) * verts + k;
                heights[top] = (heights[top - 1] + heights[top + 1]) * 0.5f;
                int left = k * verts;
                heights[left] = (heights[left - verts] + heights[left + verts]) * 0.5f;
                int right = left + verts - 1;
                heights[right] = (heights[right - verts] + heights[right + verts]) * 0.5f;
            }
            seaLasting = new bool[seaSide * seaSide];
            foreach (OceanShape.Islet islet in ocean.islets) MarkLasting(islet.center, islet.radius * 1.35f + 26f);
            foreach (OceanShape.Slot slot in ocean.slots) MarkLasting(slot.center, slot.radius + 20f);
            var grids = new float[seaSide * seaSide][];
            Parallel.For(0, grids.Length, chunk =>
            {
                int cx = chunk % seaSide;
                int cz = chunk / seaSide;
                if (InnerChunk(cx, cz)) return;
                int count = seaLasting[chunk] ? fineCells : coarseCells;
                float cell = seaChunk / count;
                var grid = new float[(count + 1) * (count + 1)];
                for (int j = 0; j <= count; j++)
                {
                    for (int i = 0; i <= count; i++) grid[j * (count + 1) + i] = seaLevel + ocean.HeightAt(seaOrigin + cx * seaChunk + i * cell, seaOrigin + cz * seaChunk + j * cell);
                }
                if (count == fineCells) Stitch(grid, count + 1);
                grids[chunk] = grid;
            });
            seaGrids = grids;
            oceanMilliseconds = (float)watch.Elapsed.TotalMilliseconds;
        }

        static void Stitch(float[] grid, int width)
        {
            for (int k = 1; k < width - 1; k += 2)
            {
                int top = (width - 1) * width + k;
                int left = k * width;
                int right = left + width - 1;
                grid[k] = (grid[k - 1] + grid[k + 1]) * 0.5f;
                grid[top] = (grid[top - 1] + grid[top + 1]) * 0.5f;
                grid[left] = (grid[left - width] + grid[left + width]) * 0.5f;
                grid[right] = (grid[right - width] + grid[right + width]) * 0.5f;
            }
        }

        void MarkLasting(Vector2 center, float reach)
        {
            for (int cz = SeaIndex(center.y - reach); cz <= SeaIndex(center.y + reach); cz++)
            {
                for (int cx = SeaIndex(center.x - reach); cx <= SeaIndex(center.x + reach); cx++) seaLasting[cz * seaSide + cx] = !InnerChunk(cx, cz);
            }
        }

        static int SeaIndex(float value) => Mathf.Clamp(Mathf.FloorToInt((value - seaOrigin) / seaChunk), 0, seaSide - 1);

        float SeaHeight(float x, float z)
        {
            x = Mathf.Clamp(x, seaOrigin, -seaOrigin - 0.01f);
            z = Mathf.Clamp(z, seaOrigin, -seaOrigin - 0.01f);
            int cx = SeaIndex(x);
            int cz = SeaIndex(z);
            if (InnerChunk(cx, cz))
            {
                if (x < 0f) cx = x - (seaOrigin + cx * seaChunk) < 0.01f ? cx - 1 : cx;
                if (z < 0f) cz = z - (seaOrigin + cz * seaChunk) < 0.01f ? cz - 1 : cz;
            }
            float[] grid = seaGrids[cz * seaSide + cx];
            if (grid == null) return seaLevel - 7f;
            int count = grid.Length == (fineCells + 1) * (fineCells + 1) ? fineCells : coarseCells;
            float cell = seaChunk / count;
            float gx = Mathf.Clamp((x - seaOrigin - cx * seaChunk) / cell, 0f, count);
            float gz = Mathf.Clamp((z - seaOrigin - cz * seaChunk) / cell, 0f, count);
            int i = Mathf.Min((int)gx, count - 1);
            int j = Mathf.Min((int)gz, count - 1);
            float fx = gx - i;
            float fz = gz - j;
            int index = j * (count + 1) + i;
            float h00 = grid[index];
            float h10 = grid[index + 1];
            float h01 = grid[index + count + 1];
            float h11 = grid[index + count + 2];
            return fx >= fz ? h00 + fx * (h10 - h00) + fz * (h11 - h10) : h00 + fz * (h01 - h00) + fx * (h11 - h01);
        }

        Vector3 SeaNormal(float x, float z, float span) => new Vector3(GetHeight(x - span, z) - GetHeight(x + span, z), span * 2f, GetHeight(x, z - span) - GetHeight(x, z + span)).normalized;

        Swatch SeaSwatch(float x, float z, float height, Vector3 normal, float roll, float shade)
        {
            float depth = -height;
            if (depth < 1.2f)
            {
                bool cold = biome == Biome.Tundra;
                if (normal.y < 0.7f) return cold ? Swatch.SlateRock : seaPainter.Pick(height, normal, x, z, roll, shade, default);
                return seaPainter.Pick(height, normal, x, z, roll, shade, default);
            }
            if (normal.y < 0.72f) return biome == Biome.Desert ? Swatch.Mud : biome == Biome.Tundra ? Swatch.SlateRock : Swatch.BasaltDark;
            if (ocean.ShareOf(SeaSpotKind.Kelp, x, z) > 0.35f + roll * 0.3f) return roll < 0.5f ? Swatch.MossRock : Swatch.Mud;
            if (ocean.ShareOf(SeaSpotKind.Reef, x, z) > 0.3f + roll * 0.4f) return roll < 0.45f ? Swatch.Sand : biome == Biome.Island ? Swatch.BasaltLight : Swatch.MossRock;
            if (ocean.ShareOf(SeaSpotKind.Bank, x, z) > 0.4f) return biome == Biome.Tundra ? Swatch.Gravel : Swatch.Sand;
            if (depth > 30f) return biome == Biome.Desert ? Swatch.Mud : Swatch.SlateDark;
            if (biome == Biome.Tundra) return roll < 0.75f ? Swatch.Gravel : Swatch.SlateRock;
            return depth > 18f ? roll < 0.6f ? Swatch.SandWet : Swatch.Mud : Swatch.SandWet;
        }

        IEnumerator<LoadPause> BuildOcean(int worldSeed)
        {
            if (ocean == null) yield break;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            seaPainter = new TerrainPainter(terrainShape, paintNoise);
            seaRoot = new GameObject("FundoDoMar") { layer = Layers.world };
            seaRoot.transform.SetParent(transform, false);
            const int width = seaSide * seaTexels;
            int rollSeed = WorldNoise.Combine(worldSeed, 70801);
            yield return LoadPause.Work(() => PaintSea(width, rollSeed));
            var texture = new Texture2D(width, width, TextureFormat.RGBA32, false) { name = "CoresDoMar", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(seaColors);
            texture.Apply(false, true);
            ownedAssets.Add(texture);
            seaMaterial = new Material(groundMaterial) { name = "ChaoDoMar", mainTexture = texture };
            ownedAssets.Add(seaMaterial);
            yield return LoadPause.slice;
            var meshes = new List<Mesh>();
            var colliders = new List<MeshCollider>();
            for (int chunk = 0; chunk < seaLasting.Length; chunk++)
            {
                if (!seaLasting[chunk]) continue;
                GameObject block = SeaBlock(chunk % seaSide, chunk / seaSide, out Mesh mesh);
                ownedAssets.Add(mesh);
                meshes.Add(mesh);
                colliders.Add(block.AddComponent<MeshCollider>());
                colliders[^1].cookingOptions = colliderCooking;
                yield return LoadPause.slice;
            }
            yield return LoadPause.Run(BakeColliders(meshes, colliders));
            if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null) yield return LoadPause.Run(BuildFarSea());
            if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null) OceanMist.Raise(seaRoot.transform, seaLevel, worldSeed);
            yield return LoadPause.Run(OceanRocks.Build(this, seaRoot.transform, ownedAssets, meshes, colliders));
            yield return LoadPause.Run(BakeColliders(meshes, colliders));
            seaRoot.AddComponent<OceanFloor>().Begin(this);
            oceanMilliseconds += (float)watch.Elapsed.TotalMilliseconds;
            Debug.Log($"[Mundo] mar: {ocean.islets.Count} ilhotas, {ocean.slots.Count} vagas, {ocean.rocks.Count} rochedos, {ocean.bergs.Count} icebergs, {ocean.floes.Count} placas, {oceanMilliseconds:0} ms.");
        }

        void PaintSea(int width, int rollSeed)
        {
            seaColors = new Color32[width * width];
            const float texel = OceanShape.side / (seaSide * seaTexels);
            Parallel.For(0, width, j =>
            {
                float z = seaOrigin + (j + 0.5f) * texel;
                for (int i = 0; i < width; i++)
                {
                    float x = seaOrigin + (i + 0.5f) * texel;
                    float far = x * x + z * z;
                    if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < OceanShape.inner - 8f || far > 2560000f)
                    {
                        seaColors[j * width + i] = new Color32(90, 84, 70, 255);
                        continue;
                    }
                    Vector3 normal = SeaNormal(x, z, texel);
                    float height = GetHeight(x, z) - seaLevel;
                    Color mixed = Color.black;
                    for (int k = 0; k < 3; k++) mixed += Palette.ColorOf(SeaSwatch(x, z, height, normal, WorldNoise.Hash01(i * 3 + k, j, rollSeed), WorldNoise.Hash01(i, j * 3 + k, rollSeed + 1)));
                    float wave = 1f + (paintNoise.Sample01(x * 0.05f + 7f, z * 0.05f + 31f) - 0.5f) * softVariation;
                    mixed *= wave / 3f;
                    mixed.a = 1f;
                    seaColors[j * width + i] = mixed;
                }
            });
        }

        public GameObject SeaBlock(int cx, int cz, out Mesh mesh)
        {
            mesh = SeaMesh(cx, cz);
            var block = new GameObject("Mar " + cx + "," + cz) { layer = Layers.world };
            block.transform.SetParent(seaRoot.transform, false);
            block.AddComponent<MeshFilter>().sharedMesh = mesh;
            var look = block.AddComponent<MeshRenderer>();
            look.sharedMaterial = seaMaterial;
            look.shadowCastingMode = seaLasting[cz * seaSide + cx] ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return block;
        }

        Mesh SeaMesh(int cx, int cz)
        {
            float[] grid = seaGrids[cz * seaSide + cx];
            int count = seaLasting[cz * seaSide + cx] ? fineCells : coarseCells;
            int width = count + 1;
            float cell = seaChunk / count;
            var points = new Vector3[width * width];
            var normals = new Vector3[width * width];
            var uvs = new Vector2[width * width];
            var indices = new int[count * count * 6];
            for (int j = 0; j < width; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    int index = j * width + i;
                    float x = seaOrigin + cx * seaChunk + i * cell;
                    float z = seaOrigin + cz * seaChunk + j * cell;
                    points[index] = new Vector3(x, grid[index], z);
                    normals[index] = SeaNormal(x, z, 2.5f);
                    uvs[index] = new Vector2((x - seaOrigin) / OceanShape.side, (z - seaOrigin) / OceanShape.side);
                }
            }
            int k = 0;
            for (int j = 0; j < count; j++)
            {
                for (int i = 0; i < count; i++)
                {
                    int a = j * width + i;
                    indices[k++] = a;
                    indices[k++] = a + width + 1;
                    indices[k++] = a + 1;
                    indices[k++] = a;
                    indices[k++] = a + width;
                    indices[k++] = a + width + 1;
                }
            }
            var mesh = new Mesh { name = "FundoDoMar" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
            return mesh;
        }

        public bool SeaChunkAt(int cx, int cz) => cx >= 0 && cz >= 0 && cx < seaSide && cz < seaSide && !InnerChunk(cx, cz) && !seaLasting[cz * seaSide + cx];

        IEnumerator<LoadPause> BuildFarSea()
        {
            const int count = (int)OceanShape.side / farCell;
            const int width = count + 1;
            var low = new float[width * width];
            yield return LoadPause.Work(() => Parallel.For(0, width, j =>
            {
                for (int i = 0; i < width; i++)
                {
                    float x = seaOrigin + i * farCell;
                    float z = seaOrigin + j * farCell;
                    float least = GetHeight(x, z);
                    for (int dj = -3; dj <= 3; dj++) for (int di = -3; di <= 3; di++) least = Mathf.Min(least, GetHeight(x + di * 5f, z + dj * 5f));
                    low[j * width + i] = Mathf.Min(least - farSink, seaLevel - 1.5f);
                }
            }));
            for (int tz = 0; tz < count; tz += farTile)
            {
                for (int tx = 0; tx < count; tx += farTile)
                {
                    var points = new List<Vector3>();
                    var uvs = new List<Vector2>();
                    var indices = new List<int>();
                    for (int j = tz; j <= tz + farTile; j++)
                    {
                        for (int i = tx; i <= tx + farTile; i++)
                        {
                            points.Add(new Vector3(seaOrigin + i * farCell, low[j * width + i], seaOrigin + j * farCell));
                            uvs.Add(new Vector2((float)i / count, (float)j / count));
                            if (i == tx + farTile || j == tz + farTile || InnerChunk(i * farCell / (int)seaChunk, j * farCell / (int)seaChunk)) continue;
                            int a = points.Count - 1;
                            indices.AddRange(new[] { a, a + farTile + 2, a + 1, a, a + farTile + 1, a + farTile + 2 });
                        }
                    }
                    if (indices.Count == 0) continue;
                    var mesh = new Mesh { name = "FundoDistante" };
                    mesh.SetVertices(points);
                    mesh.SetUVs(0, uvs);
                    mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
                    mesh.RecalculateNormals();
                    ownedAssets.Add(mesh);
                    var tile = new GameObject("FundoDistante") { layer = Layers.world };
                    tile.transform.SetParent(seaRoot.transform, false);
                    tile.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var look = tile.AddComponent<MeshRenderer>();
                    look.sharedMaterial = seaMaterial;
                    look.shadowCastingMode = ShadowCastingMode.Off;
                    yield return LoadPause.slice;
                }
            }
        }

        bool TrySeaColor(float x, float z, out Color color)
        {
            const int width = seaSide * seaTexels;
            int i = Mathf.Clamp((int)((x - seaOrigin) / OceanShape.side * width), 0, width - 1);
            int j = Mathf.Clamp((int)((z - seaOrigin) / OceanShape.side * width), 0, width - 1);
            color = seaColors != null ? (Color)seaColors[j * width + i] : Color.gray;
            return seaColors != null;
        }

        bool TrySeaSwatch(float x, float z, out Swatch swatch)
        {
            swatch = Swatch.SandWet;
            if (seaPainter == null) return false;
            swatch = SeaSwatch(x, z, GetHeight(x, z) - seaLevel, SeaNormal(x, z, 1.25f), 0.5f, 0.5f);
            return true;
        }

        void PlaceSea(PoiGenerator pois)
        {
            if (ocean == null || pois == null) return;
            foreach (OceanShape.Slot slot in ocean.slots)
            {
                AbismoSet set = AbismoLibrary.SetFor(slot.place.piece);
                if (set is null) continue;
                var site = new PoiSite { yaw = slot.yaw, level = seaLevel + slot.level, piece = slot.place.piece, set = set, seed = WorldNoise.Combine(seed, 70900 + pois.siteList.Count) };
                site.rule = new PoiRule { kind = PoiKind.Landmark, count = 1, names = new[] { slot.place.name }, layouts = new[] { slot.place.piece }, footprint = slot.radius, fitted = true, wish = new PieceCatalog.Place { kind = PoiKind.Landmark, loot = slot.place.loot, crates = slot.place.crates } };
                site.info = new PoiInfo { kind = PoiKind.Landmark, position = new Vector3(slot.center.x, seaLevel + slot.level, slot.center.y), radius = slot.radius, name = slot.place.name };
                pois.AdoptGuest(site, -1);
                LayFloor(set, site.info.position, site.yaw, site.info.index, 0);
            }
        }

        IEnumerator<LoadPause> ScatterIslets(int worldSeed, PoiGenerator pois)
        {
            if (ocean == null || map.scatter == null) yield break;
            for (int n = 0; n < ocean.islets.Count; n++)
            {
                scatterIslet = ocean.islets[n];
                scatterIsletIndex = n;
                float share = scatterIslet.radius * scatterIslet.radius / (islandRadius * islandRadius) * 1.7f;
                for (int r = 0; r < map.scatter.Length; r++)
                {
                    ScatterRule rule = map.scatter[r];
                    if (rule == null || rule.count <= 0 || rule.companion.y > 0f || rule.zone == ScatterZone.Afloat || rule.zone == ScatterZone.Pondside) continue;
                    if (rule.prefab == null && (rule.variants == null || rule.variants.Length == 0)) continue;
                    isletQuota = Mathf.Min(60, Mathf.RoundToInt(rule.count * share + WorldNoise.Hash01(n, r, worldSeed) * 0.9f));
                    if (isletQuota > 0) yield return LoadPause.Run(ScatterOne(rule, r, new System.Random(WorldNoise.Combine(worldSeed, 71000 + n * 97 + r)), scatterIslet.radius * 1.3f, pois));
                }
            }
            scatterIslet = null;
        }

        int isletQuota;
        const int chartResolution = 1600;
        Texture2D chart;

        public Texture2D chartTexture
        {
            get
            {
                if (ocean != null && chart == null && isGenerated) KeepChart(WorldMapPainter.Chart(this, chartResolution));
                return ocean != null ? chart : null;
            }
        }

        void KeepChart(Color32[] pixels)
        {
            chart = WorldMapPainter.Upload(pixels, chartResolution, false);
            ownedAssets.Add(chart);
        }

        public Rect LandCrop(Rect crop)
        {
            if (ocean == null) return crop;
            float ratio = chartSize / extent;
            return new Rect((crop.x - 0.5f) * ratio + 0.5f, (crop.y - 0.5f) * ratio + 0.5f, crop.width * ratio, crop.height * ratio);
        }
    }
}
