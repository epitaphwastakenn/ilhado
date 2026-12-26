using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float ceilingStep = 10f;
        const int ceilingTile = 16;
        const float ceilingReach = 668f;
        const float ceilingClearance = 46f;
        const float ceilingSink = 16f;
        const int stalactiteTries = 760;
        const int starCount = 900;

        readonly HashSet<Collider> ceilingColliders = new HashSet<Collider>();
        float[] ceilingHeights;
        int ceilingVerts;
        float ceilingOrigin;
        GameObject ceilingRoot;

        public bool hasCeiling => ceilingHeights != null;
        public Transform ceilingHolder => ceilingRoot != null ? ceilingRoot.transform : null;

        public float CeilingAt(float x, float z)
        {
            if (ceilingHeights == null) return float.MaxValue;
            float gx = Mathf.Clamp((x - ceilingOrigin) / ceilingStep, 0f, ceilingVerts - 1.001f);
            float gz = Mathf.Clamp((z - ceilingOrigin) / ceilingStep, 0f, ceilingVerts - 1.001f);
            int i = (int)gx;
            int j = (int)gz;
            float fx = gx - i;
            float fz = gz - j;
            int index = j * ceilingVerts + i;
            float h00 = ceilingHeights[index];
            float h10 = ceilingHeights[index + 1];
            float h01 = ceilingHeights[index + ceilingVerts];
            float h11 = ceilingHeights[index + ceilingVerts + 1];
            if (fx >= fz) return h00 + fx * (h10 - h00) + fz * (h11 - h10);
            return h00 + fz * (h01 - h00) + fx * (h11 - h01);
        }

        public bool IsCeilingCollider(Collider collider) => ceilingColliders.Count > 0 && ceilingColliders.Contains(collider);

        void ShapeCeiling()
        {
            ceilingHeights = null;
            if (biome != Biome.Cavern) return;
            ceilingVerts = Mathf.CeilToInt(ceilingReach * 2f / ceilingStep) + 1;
            ceilingOrigin = -(ceilingVerts - 1) * ceilingStep * 0.5f;
            var shaped = new float[ceilingVerts * ceilingVerts];
            Parallel.For(0, ceilingVerts, j =>
            {
                float z = ceilingOrigin + j * ceilingStep;
                for (int i = 0; i < ceilingVerts; i++)
                {
                    float x = ceilingOrigin + i * ceilingStep;
                    float radius = Mathf.Sqrt(x * x + z * z);
                    float ground = GetHeight(x, z);
                    float dome = terrainShape.CavernDome(x, z);
                    float edge = TerrainShape.CavernEdge(radius);
                    float height = Mathf.Lerp(dome, ground - ceilingSink, edge);
                    if (radius < 600f) height = Mathf.Max(height, ground + ceilingClearance);
                    shaped[j * ceilingVerts + i] = height;
                }
            });
            ceilingHeights = shaped;
        }

        void ClearCeiling()
        {
            ceilingHeights = null;
            ceilingColliders.Clear();
            if (ceilingRoot != null) Discard(ceilingRoot);
            ceilingRoot = null;
        }

        IEnumerator<LoadPause> BuildCeiling(int worldSeed)
        {
            if (ceilingHeights == null) yield break;
            ceilingRoot = new GameObject("Teto") { layer = Layers.world };
            ceilingRoot.transform.SetParent(transform, false);
            int side = (ceilingVerts - 1 + ceilingTile - 1) / ceilingTile;
            var rock = new MeshKit[side * side];
            var stars = new MeshKit[side * side];
            yield return LoadPause.Work(() => FillCeiling(worldSeed, rock, stars, side));
            var meshes = new List<Mesh>();
            var colliders = new List<MeshCollider>();
            PoiGenerator pois = ResolvePois();
            Material lit = pois != null && pois.material != null ? pois.material : terrainMaterial;
            Material glow = pois != null && pois.glowMaterial != null ? pois.glowMaterial : lit;
            for (int tile = 0; tile < rock.Length; tile++)
            {
                if (rock[tile].vertexCount == 0) continue;
                var holder = new GameObject("Teto " + tile) { layer = Layers.world };
                holder.transform.SetParent(ceilingRoot.transform, false);
                ShowCeiling(holder, rock[tile], lit, "Teto");
                if (stars[tile].vertexCount > 0)
                {
                    var lights = new GameObject("Estrelas") { layer = Layers.world };
                    lights.transform.SetParent(holder.transform, false);
                    ShowCeiling(lights, stars[tile], glow, "Estrelas");
                }
                Mesh solid = CeilingSolid(tile % side, tile / side);
                if (solid == null) continue;
                ownedAssets.Add(solid);
                var body = new GameObject("Colisor") { layer = Layers.world };
                body.transform.SetParent(holder.transform, false);
                var meshCollider = body.AddComponent<MeshCollider>();
                meshCollider.cookingOptions = colliderCooking;
                ceilingColliders.Add(meshCollider);
                meshes.Add(solid);
                colliders.Add(meshCollider);
                yield return LoadPause.slice;
            }
            yield return LoadPause.Run(BakeColliders(meshes, colliders));
        }

        void FillCeiling(int worldSeed, MeshKit[] rock, MeshKit[] stars, int side)
        {
            Parallel.For(0, side * side, tile =>
            {
                rock[tile] = new MeshKit();
                stars[tile] = new MeshKit();
                CeilingFaces(rock[tile], tile % side, tile / side);
            });
            HangStalactites(worldSeed, rock, side);
            LightStars(worldSeed, stars, side);
        }

        void ShowCeiling(GameObject holder, MeshKit kit, Material material, string name)
        {
            Mesh mesh = kit.ToMesh(name);
            mesh.UploadMeshData(true);
            ownedAssets.Add(mesh);
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var shown = holder.AddComponent<MeshRenderer>();
            shown.sharedMaterial = material;
            shown.shadowCastingMode = ShadowCastingMode.Off;
            shown.receiveShadows = false;
        }

        Vector3 CeilingVertex(int i, int j) => new Vector3(ceilingOrigin + i * ceilingStep, ceilingHeights[j * ceilingVerts + i], ceilingOrigin + j * ceilingStep);

        bool CeilingCell(int i, int j)
        {
            float x = ceilingOrigin + (i + 0.5f) * ceilingStep;
            float z = ceilingOrigin + (j + 0.5f) * ceilingStep;
            return x * x + z * z < ceilingReach * ceilingReach;
        }

        void CeilingFaces(MeshKit kit, int tileX, int tileZ)
        {
            for (int j = tileZ * ceilingTile; j < Mathf.Min(ceilingVerts - 1, (tileZ + 1) * ceilingTile); j++)
            {
                for (int i = tileX * ceilingTile; i < Mathf.Min(ceilingVerts - 1, (tileX + 1) * ceilingTile); i++)
                {
                    if (!CeilingCell(i, j)) continue;
                    Vector3 a = CeilingVertex(i, j);
                    Vector3 b = CeilingVertex(i + 1, j);
                    Vector3 c = CeilingVertex(i + 1, j + 1);
                    Vector3 d = CeilingVertex(i, j + 1);
                    kit.TriangleFacing(a, b, c, Vector3.down, CeilingSwatch(a, b, c, i * 2, j));
                    kit.TriangleFacing(a, c, d, Vector3.down, CeilingSwatch(a, c, d, i * 2 + 1, j));
                }
            }
        }

        Swatch CeilingSwatch(Vector3 a, Vector3 b, Vector3 c, int column, int row)
        {
            Vector3 center = (a + b + c) / 3f;
            float roll = WorldNoise.Hash01(column, row, seed + 919);
            if (terrainShape.NadirAt(center.x, center.z) > 0.35f + roll * 0.4f) return roll < 0.7f ? Swatch.NadirCrust : Swatch.NadirRedDark;
            if (terrainShape.GeodeAt(center.x, center.z) > 0.5f && roll > 0.93f) return Swatch.GeodePurple;
            float tone = paintNoise.Sample01(center.x * 0.012f + 41f, center.z * 0.012f + 13f) + (roll - 0.5f) * 0.3f;
            return tone < 0.55f ? Swatch.CavernRockDark : tone < 0.8f ? Swatch.CavernRock : Swatch.CavernMossDark;
        }

        Mesh CeilingSolid(int tileX, int tileZ)
        {
            int minI = tileX * ceilingTile;
            int minJ = tileZ * ceilingTile;
            int maxI = Mathf.Min(ceilingVerts - 1, minI + ceilingTile);
            int maxJ = Mathf.Min(ceilingVerts - 1, minJ + ceilingTile);
            int width = maxI - minI + 1;
            var points = new List<Vector3>();
            var indices = new List<int>();
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++) points.Add(CeilingVertex(i, j));
            }
            for (int j = minJ; j < maxJ; j++)
            {
                for (int i = minI; i < maxI; i++)
                {
                    if (!CeilingCell(i, j)) continue;
                    int a = (j - minJ) * width + i - minI;
                    indices.Add(a);
                    indices.Add(a + 1);
                    indices.Add(a + width + 1);
                    indices.Add(a);
                    indices.Add(a + width + 1);
                    indices.Add(a + width);
                }
            }
            if (indices.Count == 0) return null;
            var mesh = new Mesh { name = "TetoColisao" };
            mesh.SetVertices(points);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
            return mesh;
        }

        int CeilingTileAt(float x, float z, int side)
        {
            int tx = Mathf.Clamp((int)((x - ceilingOrigin) / ceilingStep) / ceilingTile, 0, side - 1);
            int tz = Mathf.Clamp((int)((z - ceilingOrigin) / ceilingStep) / ceilingTile, 0, side - 1);
            return tz * side + tx;
        }

        void HangStalactites(int worldSeed, MeshKit[] kits, int side)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 5151));
            for (int k = 0; k < stalactiteTries; k++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 590f;
                float length = Mathf.Lerp(9f, 62f, Mathf.Pow((float)random.NextDouble(), 2.4f));
                float lean = ((float)random.NextDouble() - 0.5f) * 0.12f;
                int sides = 5 + random.Next(3);
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                if (paintNoise.Sample01(x * 0.011f + 77f, z * 0.011f + 29f) < 0.44f) continue;
                float top = CeilingAt(x, z);
                length = Mathf.Min(length, top - GetHeight(x, z) - ceilingClearance - 4f);
                if (length < 7f) continue;
                float radius = Mathf.Clamp(length * 0.13f, 1.4f, 6.5f);
                Swatch main = k % 5 == 0 ? Swatch.CavernRock : Swatch.CavernRockDark;
                MeshKit kit = kits[CeilingTileAt(x, z, side)];
                var hang = new Vector3(x, top, z);
                var bend = new Vector3(lean, 0f, lean * 0.6f) * length;
                kit.Prism(hang + bend * 0.25f - Vector3.up * (length * 0.32f), radius * 0.62f, radius * 1.25f, length * 0.32f + 5f, sides, main);
                kit.Prism(hang + bend * 0.6f - Vector3.up * (length * 0.7f), radius * 0.3f, radius * 0.64f, length * 0.39f, sides, main);
                kit.Prism(hang + bend - Vector3.up * length, 0.05f, radius * 0.31f, length * 0.31f, sides, Swatch.CavernRockLight);
            }
        }

        void LightStars(int worldSeed, MeshKit[] kits, int side)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 5252));
            Swatch[] tones = { Swatch.LumeWhite, Swatch.LumeCyan, Swatch.LumeCyan, Swatch.LumeBlue, Swatch.LumeTeal, Swatch.LumeViolet };
            for (int k = 0; k < starCount; k++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 585f;
                float size = Mathf.Lerp(0.3f, 1.3f, Mathf.Pow((float)random.NextDouble(), 5f));
                float turn = (float)random.NextDouble() * Mathf.PI;
                Swatch tone = tones[random.Next(tones.Length)];
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                if (terrainShape.NadirAt(x, z) > 0.3f) tone = Swatch.NadirRed;
                var center = new Vector3(x, CeilingAt(x, z) - size * 0.4f, z);
                var side1 = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * size;
                var side2 = new Vector3(-Mathf.Sin(turn), 0f, Mathf.Cos(turn)) * size;
                Vector3 tip = center + Vector3.down * (size * 1.7f);
                MeshKit kit = kits[CeilingTileAt(x, z, side)];
                kit.TriangleAround(center + side1, center + side2, tip, center, tone);
                kit.TriangleAround(center + side2, center - side1, tip, center, tone);
                kit.TriangleAround(center - side1, center - side2, tip, center, tone);
                kit.TriangleAround(center - side2, center + side1, tip, center, tone);
            }
        }

        void DigPieces(PoiGenerator pois)
        {
            if (biome != Biome.Cavern || pois == null) return;
            IReadOnlyList<PoiSite> sites = pois.siteList;
            for (int i = 0; i < sites.Count; i++)
            {
                GameObject[] variants = AbismoLibrary.Variants(sites[i].layout);
                if (variants.Length == 0) continue;
                PoiSite site = sites[i];
                AbismoSet set = variants[Mathf.Abs(site.seed) % variants.Length].GetComponent<AbismoSet>();
                if (set == null || set.pits.Length == 0) continue;
                EachZoneVertex(site, site.info.radius + 12f, (index, x, z, distance) => heights[index] += set.ReliefAt(x, z));
            }
        }

        void SettleCavern()
        {
            if (biome != Biome.Cavern) return;
            IReadOnlyList<CavernSite> list = terrainShape.cavernSites;
            for (int s = 0; s < list.Count; s++)
            {
                CavernSite site = list[s];
                if (site.radius > 100f) continue;
                var place = new PoiSite { yaw = site.yaw, info = new PoiInfo { position = new Vector3(site.center.x, site.level, site.center.y) } };
                EachZoneVertex(place, site.radius + 3f, (index, x, z, distance) =>
                {
                    if (Mathf.Abs(heights[index] - site.level) < 1.4f) heights[index] = site.level;
                });
            }
        }
    }
}
