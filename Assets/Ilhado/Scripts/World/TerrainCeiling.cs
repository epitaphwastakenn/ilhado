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
        public const float pieceSettle = 0.05f;
        const float seatMargin = 0.6f;
        const float seatBlend = 4.5f;

        readonly HashSet<Collider> ceilingColliders = new HashSet<Collider>();
        readonly Dictionary<AbismoSet, Bounds> seats = new Dictionary<AbismoSet, Bounds>();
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
            if (pois == null) return;
            IReadOnlyList<PoiSite> sites = pois.siteList;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                GameObject piece = site.piece.Length > 0 ? AbismoLibrary.PieceFor(site.piece) : biome == Biome.Cavern ? AbismoLibrary.Choose(site.layout, site.seed, terrainShape.cavernMirrored) : null;
                if (piece == null) continue;
                AbismoSet set = piece.GetComponent<AbismoSet>();
                if (set == null) continue;
                if (set.shaped) EachZoneVertex(site, site.info.radius + 12f, (index, x, z, distance) => Dig(index, set.ReliefAt(x, z), set.earth.Length > 0));
                SeatChildren(set, site.info.position, site.yaw, site.info.index, 0);
            }
        }

        void SeatChildren(AbismoSet set, Vector3 position, float yaw, int poi, int depth)
        {
            if (depth >= 4) return;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            for (int i = 0; i < set.pieces.Length; i++)
            {
                AbismoSet.Spot child = set.pieces[i];
                GameObject[] variants = AbismoLibrary.Variants(child.kind);
                if (variants.Length == 0) continue;
                AbismoSet inner = variants[Mathf.Abs(WorldNoise.Combine(poi * 31 + 7, i)) % variants.Length].GetComponent<AbismoSet>();
                if (inner == null) continue;
                Vector3 place = position + turn * child.position;
                float facing = yaw + child.yaw;
                if (child.size.x > 0.5f && !terrainShape.NearStream(place.x, place.z, 7f))
                {
                    place.y = GetHeight(place.x, place.z);
                    Seat(inner, place, facing);
                }
                else if (biome == Biome.Tundra && inner.pits.Length > 0 && inner.earth.Length > 0) DigCellar(inner, place, facing);
                SeatChildren(inner, place, facing, poi, depth + 1);
            }
        }

        void DigCellar(AbismoSet set, Vector3 place, float yaw)
        {
            float reach = 0f;
            for (int i = 0; i < set.pits.Length; i++) reach = Mathf.Max(reach, new Vector2(set.pits[i].position.x, set.pits[i].position.z).magnitude + new Vector2(set.pits[i].size.x, set.pits[i].size.z).magnitude + set.pits[i].size.y);
            var cellar = new PoiSite { yaw = yaw, info = new PoiInfo { position = place } };
            EachZoneVertex(cellar, reach + step, (index, x, z, distance) => Dig(index, set.ReliefAt(x, z), true));
        }

        void Seat(AbismoSet set, Vector3 place, float yaw)
        {
            if (!seats.TryGetValue(set, out Bounds box))
            {
                bool any = false;
                foreach (AbismoSet.Skin skin in set.skins)
                {
                    if (skin.renderer == null) continue;
                    if (any) box.Encapsulate(skin.room);
                    else box = skin.room;
                    any = true;
                }
                seats[set] = box;
                if (!any) return;
            }
            if (box.size.x < 0.1f || box.size.x > 90f || box.size.z > 90f) return;
            float radians = yaw * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            float halfX = box.extents.x + seatMargin;
            float halfZ = box.extents.z + seatMargin;
            float reach = Mathf.Sqrt(halfX * halfX + halfZ * halfZ) + seatBlend;
            float level = place.y - pieceSettle;
            int minI = Mathf.Clamp(Mathf.FloorToInt((place.x - reach - origin) / step), 0, verts - 1);
            int maxI = Mathf.Clamp(Mathf.CeilToInt((place.x + reach - origin) / step), 0, verts - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((place.z - reach - origin) / step), 0, verts - 1);
            int maxJ = Mathf.Clamp(Mathf.CeilToInt((place.z + reach - origin) / step), 0, verts - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    float dx = origin + i * step - place.x;
                    float dz = origin + j * step - place.z;
                    float lx = dx * cos - dz * sin - box.center.x;
                    float lz = dx * sin + dz * cos - box.center.z;
                    float outside = Mathf.Sqrt(Mathf.Pow(Mathf.Max(0f, Mathf.Abs(lx) - halfX), 2f) + Mathf.Pow(Mathf.Max(0f, Mathf.Abs(lz) - halfZ), 2f));
                    if (outside >= seatBlend) continue;
                    float weight = TerrainShape.SmoothStep01(1f - outside / seatBlend);
                    int index = j * verts + i;
                    heights[index] = Mathf.Lerp(heights[index], level, weight);
                }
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
                    if (Mathf.Abs(heights[index] - site.level) < 1.4f) heights[index] = site.level - pieceSettle;
                });
            }
        }
    }
}
