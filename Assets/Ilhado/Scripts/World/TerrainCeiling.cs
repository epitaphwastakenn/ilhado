using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float ceilingStep = 9f;
        const int ceilingTile = 14;
        const float ceilingReach = 668f;
        const float ceilingClearance = 46f;
        const float ceilingSink = 16f;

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
            ceilingVerts = (Mathf.CeilToInt(ceilingReach / ceilingStep) + 1) * 2 + 1;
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
                    float height = Mathf.Lerp(terrainShape.CavernVault(x, z), ground - ceilingSink, TerrainShape.CavernEdge(radius));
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
            cascades.Clear();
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
            plan.Begin(LoadStep.Caves, rock.Length);
            for (int tile = 0; tile < rock.Length; tile++)
            {
                plan.Advance();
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
            float squared = x * x + z * z;
            return squared < ceilingReach * ceilingReach && squared > 1.3f * 1.3f * TerrainShape.shaftReach * TerrainShape.shaftReach;
        }

        int CeilingSide() => (ceilingVerts - 1 + ceilingTile - 1) / ceilingTile;

        int CeilingTileAt(float x, float z, int side)
        {
            int tx = Mathf.Clamp((int)((x - ceilingOrigin) / ceilingStep) / ceilingTile, 0, side - 1);
            int tz = Mathf.Clamp((int)((z - ceilingOrigin) / ceilingStep) / ceilingTile, 0, side - 1);
            return tz * side + tx;
        }

        void RoofFaces(StoneKit kit, CavernGround ground, int tileX, int tileZ)
        {
            int half = (ceilingVerts - 1) / 2;
            int minI = tileX * ceilingTile;
            int minJ = tileZ * ceilingTile;
            int maxI = Mathf.Min(ceilingVerts - 1, minI + ceilingTile);
            int maxJ = Mathf.Min(ceilingVerts - 1, minJ + ceilingTile);
            int width = maxI - minI + 1;
            if (width < 2 || maxJ <= minJ) return;
            var ids = new int[width * (maxJ - minJ + 1)];
            bool any = false;
            for (int j = minJ; j < maxJ && !any; j++)
            {
                for (int i = minI; i < maxI && !any; i++) any = CeilingCell(i, j);
            }
            if (!any) return;
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++) ids[(j - minJ) * width + i - minI] = CavernVault.Roof(kit, ground, i - half, j - half, ceilingStep, CeilingAt);
            }
            for (int j = minJ; j < maxJ; j++)
            {
                for (int i = minI; i < maxI; i++)
                {
                    if (!CeilingCell(i, j)) continue;
                    int a = ids[(j - minJ) * width + i - minI];
                    int b = a + 1;
                    int d = a + width;
                    int c = d + 1;
                    if (((i + j) & 1) == 0)
                    {
                        kit.Facing(a, b, c, Vector3.down);
                        kit.Facing(a, c, d, Vector3.down);
                    }
                    else
                    {
                        kit.Facing(a, b, d, Vector3.down);
                        kit.Facing(b, c, d, Vector3.down);
                    }
                }
            }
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
                for (int i = minI; i <= maxI; i++) points.Add(new Vector3(ceilingOrigin + i * ceilingStep, ceilingHeights[j * ceilingVerts + i], ceilingOrigin + j * ceilingStep));
            }
            for (int j = minJ; j < maxJ; j++)
            {
                for (int i = minI; i < maxI; i++)
                {
                    float x = ceilingOrigin + (i + 0.5f) * ceilingStep;
                    float z = ceilingOrigin + (j + 0.5f) * ceilingStep;
                    if (x * x + z * z >= ceilingReach * ceilingReach) continue;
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

        void DigPieces(PoiGenerator pois)
        {
            if (biome != Biome.Cavern || pois == null) return;
            IReadOnlyList<PoiSite> sites = pois.siteList;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                GameObject piece = AbismoLibrary.Choose(site.layout, site.seed, terrainShape.cavernMirrored);
                if (piece == null) continue;
                AbismoSet set = piece.GetComponent<AbismoSet>();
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
