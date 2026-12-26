using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public enum FuelKind : byte
    {
        None,
        Floor,
        Grass,
        Snow
    }

    public partial class TerrainGenerator
    {
        public const int burnTileCells = 8;

        public float burnTileSize => burnTileCells * step;
        public float groundOrigin => origin;

        public FuelKind FuelAt(float x, float z)
        {
            if (heights == null || GetHeight(x, z) < seaLevel + 0.3f) return FuelKind.None;
            if (terrainShape.pondCount > 0 && terrainShape.InPond(x, z, 0f)) return FuelKind.None;
            if (IsCaveFootprint(x, z) && SurfaceHeight(x, z) < RawSurface(x, z) - 0.05f) return FuelKind.None;
            GroundStyle style = PaintAt(x, z);
            if (style == GroundStyle.Road || style == GroundStyle.Concrete || style == GroundStyle.Arena) return FuelKind.Floor;
            if (!TrySurfaceSwatchAt(x, z, out Swatch swatch)) return FuelKind.None;
            switch (swatch)
            {
                case Swatch.GrassLight:
                case Swatch.GrassMid:
                case Swatch.GrassDark:
                case Swatch.JungleGrass:
                case Swatch.JungleGrassDark:
                case Swatch.MeadowGrass:
                case Swatch.OasisGrass:
                case Swatch.FrozenGrass:
                case Swatch.TundraMoss:
                case Swatch.CavernGrass:
                case Swatch.CavernGrassTip:
                case Swatch.TreantMoss: return FuelKind.Grass;
                case Swatch.Snow:
                case Swatch.SnowMid:
                case Swatch.SnowShadow: return FuelKind.Snow;
                case Swatch.Ice:
                case Swatch.IceDark:
                case Swatch.GlacierIce:
                case Swatch.GlacierBlue: return FuelKind.None;
                default: return FuelKind.Floor;
            }
        }

        bool Dry(int i, int j)
        {
            float limit = seaLevel - 0.4f;
            return Vertex(i, j).y > limit || Vertex(i + 1, j).y > limit || Vertex(i, j + 1).y > limit || Vertex(i + 1, j + 1).y > limit;
        }

        public bool FillBurnTile(int tileX, int tileZ, Mesh mesh, List<Vector3> points, List<Vector3> normals, List<int> indices)
        {
            points.Clear();
            normals.Clear();
            indices.Clear();
            int minI = tileX * burnTileCells;
            int minJ = tileZ * burnTileCells;
            for (int j = minJ; j < minJ + burnTileCells; j++)
            {
                for (int i = minI; i < minI + burnTileCells; i++)
                {
                    if (i < 0 || j < 0 || i >= cells || j >= cells || IsCaveCell(i, j) || !RenderCell(i, j) || !Dry(i, j)) continue;
                    AddBurnTriangle(i, j, i + 1, j + 1, i + 1, j, points, normals, indices);
                    AddBurnTriangle(i, j, i, j + 1, i + 1, j + 1, points, normals, indices);
                }
            }
            mesh.Clear();
            if (indices.Count == 0) return false;
            mesh.indexFormat = IndexFormat.UInt16;
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetTriangles(indices, 0, true);
            return true;
        }

        Vector3 CircleVertex(int i, int j)
        {
            int index = j * verts + i;
            float height = surfaceHeights != null ? Mathf.Max(surfaceHeights[index], heights[index]) : heights[index];
            return new Vector3(origin + i * step, Mathf.Max(height, seaLevel + 0.05f), origin + j * step);
        }

        public void FillCircle(Vector3 center, float radius, float curtain, List<Vector3> points, List<Vector2> coordinates, List<int> indices)
        {
            points.Clear();
            coordinates.Clear();
            indices.Clear();
            int minI = Mathf.Clamp(Mathf.FloorToInt((center.x - radius - origin) / step), 0, cells - 1);
            int maxI = Mathf.Clamp(Mathf.FloorToInt((center.x + radius - origin) / step), 0, cells - 1);
            int minJ = Mathf.Clamp(Mathf.FloorToInt((center.z - radius - origin) / step), 0, cells - 1);
            int maxJ = Mathf.Clamp(Mathf.FloorToInt((center.z + radius - origin) / step), 0, cells - 1);
            for (int j = minJ; j <= maxJ; j++)
            {
                for (int i = minI; i <= maxI; i++)
                {
                    Vector3 a = CircleVertex(i, j);
                    Vector3 c = CircleVertex(i + 1, j + 1);
                    AddFlat(a, c, CircleVertex(i + 1, j), points, coordinates, indices);
                    AddFlat(a, CircleVertex(i, j + 1), c, points, coordinates, indices);
                }
            }
            const int segments = 72;
            int first = points.Count;
            for (int k = 0; k <= segments; k++)
            {
                float angle = k * Mathf.PI * 2f / segments;
                var rim = new Vector3(center.x + Mathf.Cos(angle) * radius, 0f, center.z + Mathf.Sin(angle) * radius);
                rim.y = Mathf.Max(SurfaceHeight(rim.x, rim.z), seaLevel + 0.05f);
                points.Add(rim);
                points.Add(rim + Vector3.up * curtain);
                coordinates.Add(new Vector2(1f, 0f));
                coordinates.Add(new Vector2(1f, 1f));
                if (k == segments) break;
                int at = first + k * 2;
                indices.Add(at);
                indices.Add(at + 1);
                indices.Add(at + 3);
                indices.Add(at);
                indices.Add(at + 3);
                indices.Add(at + 2);
            }
        }

        static void AddFlat(Vector3 a, Vector3 b, Vector3 c, List<Vector3> points, List<Vector2> coordinates, List<int> indices)
        {
            for (int k = 0; k < 3; k++)
            {
                indices.Add(points.Count + k);
                coordinates.Add(Vector2.zero);
            }
            points.Add(a);
            points.Add(b);
            points.Add(c);
        }

        void AddBurnTriangle(
            int i0,
            int j0,
            int i1,
            int j1,
            int i2,
            int j2,
            List<Vector3> points,
            List<Vector3> normals,
            List<int> indices
        )
        {
            Vector3 a = Vertex(i0, j0);
            Vector3 b = Vertex(i1, j1);
            Vector3 c = Vertex(i2, j2);
            Vector3 face = Vector3.Cross(b - a, c - a).normalized;
            float facet = Mathf.InverseLerp(0.86f, 0.6f, face.y) * cliffFacet;
            float[] source = surfaceHeights ?? heights;
            indices.Add(points.Count);
            indices.Add(points.Count + 1);
            indices.Add(points.Count + 2);
            points.Add(a);
            points.Add(b);
            points.Add(c);
            normals.Add(Vector3.Lerp(SlopeNormal(source, i0, j0), face, facet).normalized);
            normals.Add(Vector3.Lerp(SlopeNormal(source, i1, j1), face, facet).normalized);
            normals.Add(Vector3.Lerp(SlopeNormal(source, i2, j2), face, facet).normalized);
        }
    }
}
