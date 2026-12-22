using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public enum CavePart : byte
    {
        Wall,
        Floor,
        Top,
        Rock,
        Ghost
    }

    public interface ICaveGround
    {
        float Surface(float x, float z);
        float Floor(float x, float z);
        Vector3 SurfaceNormal(float x, float z);
        Vector3 FloorNormal(float x, float z);
    }

    public struct CaveRect
    {
        public float minX;
        public float maxX;
        public float minZ;
        public float maxZ;

        public bool Contains(float x, float z, float margin) => x >= minX - margin && x <= maxX + margin && z >= minZ - margin && z <= maxZ + margin;
    }

    public sealed class CaveCollar
    {
        const float outside = -100f;

        public Vector3[] centers;
        public float[] radii;
        public int seed;
        public Vector3 min;
        public Vector3 max;

        public void Seal()
        {
            min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            max = -min;
            for (int i = 0; i < centers.Length; i++)
            {
                Vector3 reach = Vector3.one * (radii[i] + 1.4f);
                min = Vector3.Min(min, centers[i] - reach);
                max = Vector3.Max(max, centers[i] + reach);
            }
        }

        public bool Reaches(float x, float z, List<int> near)
        {
            near.Clear();
            if (x < min.x || x > max.x || z < min.z || z > max.z) return false;
            for (int i = 0; i + 1 < centers.Length; i++)
            {
                float reach = Mathf.Max(radii[i], radii[i + 1]) + 1.4f;
                if (x < Mathf.Min(centers[i].x, centers[i + 1].x) - reach || x > Mathf.Max(centers[i].x, centers[i + 1].x) + reach) continue;
                if (z < Mathf.Min(centers[i].z, centers[i + 1].z) - reach || z > Mathf.Max(centers[i].z, centers[i + 1].z) + reach) continue;
                near.Add(i);
            }
            return near.Count > 0;
        }

        public float Solid(float x, float y, float z)
        {
            var near = new List<int>();
            return Reaches(x, z, near) ? Solid(x, y, z, near) : outside;
        }

        public float Solid(float x, float y, float z, List<int> near)
        {
            if (y < min.y || y > max.y) return outside;
            float best = outside;
            for (int n = 0; n < near.Count; n++)
            {
                int i = near[n];
                Vector3 a = centers[i];
                Vector3 b = centers[i + 1];
                float sx = b.x - a.x;
                float sy = b.y - a.y;
                float sz = b.z - a.z;
                float px = x - a.x;
                float py = y - a.y;
                float pz = z - a.z;
                float squared = sx * sx + sy * sy + sz * sz;
                float t = squared > 0.0001f ? (px * sx + py * sy + pz * sz) / squared : 0f;
                t = t < 0f ? 0f : t > 1f ? 1f : t;
                px -= sx * t;
                py -= sy * t;
                pz -= sz * t;
                float depth = radii[i] + (radii[i + 1] - radii[i]) * t - Mathf.Sqrt(px * px + py * py + pz * pz);
                if (depth > best) best = depth;
            }
            if (best < -1.3f) return best;
            float broad = CaveLayout.Value(x * 0.5f, y * 0.55f, z * 0.5f, seed) - 0.5f;
            return best + broad * 0.8f + CaveStone.Relief(x, y, z) * 0.7f;
        }
    }

    public sealed class CaveSurface
    {
        public readonly List<Vector3> vertices = new List<Vector3>();
        public readonly List<Vector3> normals = new List<Vector3>();
        public readonly List<float> gaps = new List<float>();
        public readonly List<float> rims = new List<float>();
        public readonly List<CavePart> parts = new List<CavePart>();
        public readonly List<int> triangles = new List<int>();
    }

    public sealed class CaveMesher
    {
        public const float rimBlend = 1.1f;
        public const float floorBlend = 0.7f;
        const float collarBlend = 0.8f;
        const float wallRelief = 0.3f;
        const float rock = 100f;
        const float outsideReach = 6.6f;
        const int coarseParts = 3;
        const int fineParts = 5;

        static readonly int[] edgeA = { 0, 2, 4, 6, 0, 1, 4, 5, 0, 1, 2, 3 };
        static readonly int[] edgeB = { 1, 3, 5, 7, 2, 3, 6, 7, 4, 5, 6, 7 };

        readonly CaveLayout layout;
        readonly ICaveGround ground;
        readonly List<CaveRect> rects;
        readonly float cell;
        readonly float origin;
        readonly List<int> nearby = new List<int>();
        readonly List<int> border = new List<int>();
        List<CaveCollar> collars;
        CaveSurface output;
        float[] xs;
        float[] ys;
        float[] zs;
        int nx;
        int ny;
        int nz;
        int layer;
        float[] cavern;
        float[] values;
        float[] tops;
        float[] topRises;
        float[] floors;
        float[] floorRises;

        public CaveMesher(CaveLayout layout, ICaveGround ground, List<CaveRect> rects, float cell, float origin)
        {
            this.layout = layout;
            this.ground = ground;
            this.rects = rects;
            this.cell = cell;
            this.origin = origin;
            Frame();
            Sample();
        }

        public CaveSurface Build(List<CaveCollar> frame)
        {
            collars = frame;
            output = new CaveSurface();
            border.Clear();
            Compose();
            Quads(Vertices());
            for (int r = 0; r < rects.Count; r++) Stitch(rects[r]);
            return output;
        }

        void Frame()
        {
            float minX = layout.minX + outsideReach;
            float maxX = layout.maxX - outsideReach;
            float minZ = layout.minZ + outsideReach;
            float maxZ = layout.maxZ - outsideReach;
            float minY = layout.minY + CaveLayout.floorDepth;
            float maxY = layout.maxY + 0.5f;
            var denseX = new List<Vector2>();
            var denseY = new List<Vector2>();
            var denseZ = new List<Vector2>();
            for (int r = 0; r < rects.Count; r++)
            {
                CaveRect rect = rects[r];
                minX = Mathf.Min(minX, rect.minX - cell * 0.5f);
                maxX = Mathf.Max(maxX, rect.maxX + cell * 0.5f);
                minZ = Mathf.Min(minZ, rect.minZ - cell * 0.5f);
                maxZ = Mathf.Max(maxZ, rect.maxZ + cell * 0.5f);
                float low = float.MaxValue;
                float high = float.MinValue;
                for (float z = rect.minZ; z <= rect.maxZ + 0.01f; z += cell)
                {
                    for (float x = rect.minX; x <= rect.maxX + 0.01f; x += cell)
                    {
                        low = Mathf.Min(low, Mathf.Min(ground.Floor(x, z), ground.Surface(x, z)));
                        high = Mathf.Max(high, ground.Surface(x, z));
                    }
                }
                low -= 1f;
                high += 3f;
                minY = Mathf.Min(minY, low);
                maxY = Mathf.Max(maxY, high);
                denseX.Add(new Vector2(rect.minX, rect.maxX));
                denseY.Add(new Vector2(low, high));
                denseZ.Add(new Vector2(rect.minZ, rect.maxZ));
            }
            xs = Lines(minX, maxX, origin, denseX);
            ys = Lines(minY, maxY, 0f, denseY);
            zs = Lines(minZ, maxZ, origin, denseZ);
            nx = xs.Length;
            ny = ys.Length;
            nz = zs.Length;
            layer = nx * ny;
        }

        float[] Lines(float min, float max, float start, List<Vector2> dense)
        {
            int first = Mathf.FloorToInt((min - start) / cell);
            int last = Mathf.CeilToInt((max - start) / cell);
            var lines = new List<float>();
            for (int c = first; c < last; c++)
            {
                float from = start + c * cell;
                int parts = coarseParts;
                for (int d = 0; d < dense.Count; d++)
                {
                    if (from < dense[d].y - 0.01f && from + cell > dense[d].x + 0.01f) parts = fineParts;
                }
                for (int p = 0; p < parts; p++) lines.Add(from + cell * p / parts);
            }
            lines.Add(start + last * cell);
            return lines.ToArray();
        }

        bool Open(float x, float z, float margin)
        {
            for (int r = 0; r < rects.Count; r++)
            {
                if (rects[r].Contains(x, z, margin)) return true;
            }
            return false;
        }

        void Sample()
        {
            cavern = new float[layer * nz];
            values = new float[layer * nz];
            tops = new float[nx * nz];
            topRises = new float[nx * nz];
            floors = new float[nx * nz];
            floorRises = new float[nx * nz];
            Parallel.For(0, nz, k =>
            {
                var column = new CaveColumn(layout.capacity);
                float z = zs[k];
                for (int i = 0; i < nx; i++)
                {
                    float x = xs[i];
                    layout.Column(x, z, column);
                    float low = float.MaxValue;
                    float high = float.MinValue;
                    for (int e = 0; e < column.count; e++)
                    {
                        low = Mathf.Min(low, column.floor[e] - CaveLayout.floorDepth);
                        high = Mathf.Max(high, column.floor[e] + column.height[e] + 3f);
                    }
                    bool sky = Open(x, z, 0.9f);
                    int at = k * nx + i;
                    tops[at] = sky ? ground.Surface(x, z) : float.MaxValue;
                    topRises[at] = sky ? ground.SurfaceNormal(x, z).y : 1f;
                    floors[at] = ground.Floor(x, z);
                    floorRises[at] = ground.FloorNormal(x, z).y;
                    int row = k * layer + i;
                    for (int j = 0; j < ny; j++) cavern[row + j * nx] = column.count == 0 || ys[j] < low || ys[j] > high ? rock : layout.Distance(column, x, ys[j], z);
                }
            });
        }

        void Compose()
        {
            Parallel.For(0, nz, k =>
            {
                float z = zs[k];
                var near = new List<int>();
                for (int i = 0; i < nx; i++)
                {
                    float x = xs[i];
                    int at = k * nx + i;
                    CaveCollar collar = tops[at] < float.MaxValue ? CollarAt(x, z, near) : null;
                    int row = k * layer + i;
                    for (int j = 0; j < ny; j++)
                    {
                        float y = ys[j];
                        float cave = cavern[row + j * nx];
                        if (collars != null && cave > -1.2f && cave < 1.2f) cave += CaveStone.Relief(x, y, z) * wallRelief;
                        values[row + j * nx] = Blend(cave, collar != null ? collar.Solid(x, y, z, near) : -rock, y, tops[at], topRises[at], floors[at], floorRises[at]);
                    }
                }
            });
        }

        CaveCollar CollarAt(float x, float z, List<int> near)
        {
            if (collars == null) return null;
            for (int c = 0; c < collars.Count; c++)
            {
                if (collars[c].Reaches(x, z, near)) return collars[c];
            }
            return null;
        }

        float Collar(Vector3 point)
        {
            CaveCollar collar = CollarAt(point.x, point.z, nearby);
            return collar != null ? collar.Solid(point.x, point.y, point.z, nearby) : -rock;
        }

        static float Blend(float cave, float collar, float y, float top, float topRise, float floor, float floorRise)
        {
            bool sky = top < float.MaxValue;
            float depth = sky ? Mathf.Clamp01((top - floor - 0.2f) * 0.5f) : 1f;
            float value = sky ? SmoothMin(cave, (top - y) * topRise, 0.02f + rimBlend * depth) : cave;
            if (collar > -collarBlend * 2f) value = -SmoothMin(-value, -collar, collarBlend);
            return -SmoothMin(-value, (y - floor) * floorRise, 0.02f + floorBlend * depth);
        }

        static float SmoothMin(float a, float b, float k)
        {
            float h = Mathf.Max(k - Mathf.Abs(a - b), 0f) / k;
            return Mathf.Min(a, b) - h * h * k * 0.25f;
        }

        int[] Vertices()
        {
            int cellsX = nx - 1;
            int cellsY = ny - 1;
            int cellsZ = nz - 1;
            var cellVertex = new int[cellsX * cellsY * cellsZ];
            var corner = new float[8];
            for (int k = 0; k < cellsZ; k++)
            {
                for (int j = 0; j < cellsY; j++)
                {
                    for (int i = 0; i < cellsX; i++)
                    {
                        int index = (k * cellsY + j) * cellsX + i;
                        cellVertex[index] = -1;
                        int start = k * layer + j * nx + i;
                        corner[0] = values[start];
                        corner[1] = values[start + 1];
                        corner[2] = values[start + nx];
                        corner[3] = values[start + nx + 1];
                        corner[4] = values[start + layer];
                        corner[5] = values[start + layer + 1];
                        corner[6] = values[start + layer + nx];
                        corner[7] = values[start + layer + nx + 1];
                        int mask = 0;
                        for (int c = 0; c < 8; c++)
                        {
                            if (corner[c] < 0f) mask |= 1 << c;
                        }
                        if (mask == 0 || mask == 255) continue;
                        Vector3 sum = Vector3.zero;
                        int crossings = 0;
                        for (int e = 0; e < 12; e++)
                        {
                            int from = edgeA[e];
                            int to = edgeB[e];
                            if ((corner[from] < 0f) == (corner[to] < 0f)) continue;
                            float t = corner[from] / (corner[from] - corner[to]);
                            sum += Vector3.Lerp(Corner(from), Corner(to), t);
                            crossings++;
                        }
                        cellVertex[index] = output.vertices.Count;
                        AddVertex(i, j, k, Settle(corner, sum / crossings, i, j, k));
                    }
                }
            }
            return cellVertex;
        }

        static Vector3 Corner(int index) => new Vector3(index & 1, (index >> 1) & 1, (index >> 2) & 1);

        Vector3 Settle(float[] corner, Vector3 local, int i, int j, int k)
        {
            var size = new Vector3(xs[i + 1] - xs[i], ys[j + 1] - ys[j], zs[k + 1] - zs[k]);
            for (int pass = 0; pass < 2; pass++)
            {
                float x00 = Mathf.Lerp(corner[0], corner[1], local.x);
                float x10 = Mathf.Lerp(corner[2], corner[3], local.x);
                float x01 = Mathf.Lerp(corner[4], corner[5], local.x);
                float x11 = Mathf.Lerp(corner[6], corner[7], local.x);
                float y0 = Mathf.Lerp(x00, x10, local.y);
                float y1 = Mathf.Lerp(x01, x11, local.y);
                float value = Mathf.Lerp(y0, y1, local.z);
                float dx = Mathf.Lerp(Mathf.Lerp(corner[1] - corner[0], corner[3] - corner[2], local.y), Mathf.Lerp(corner[5] - corner[4], corner[7] - corner[6], local.y), local.z) / size.x;
                float dy = Mathf.Lerp(x10 - x00, x11 - x01, local.z) / size.y;
                float dz = (y1 - y0) / size.z;
                float squared = dx * dx + dy * dy + dz * dz;
                if (squared < 0.0001f) break;
                float back = Mathf.Clamp(value / squared, -0.6f, 0.6f);
                local.x = Mathf.Clamp(local.x - dx * back / size.x, 0.05f, 0.95f);
                local.y = Mathf.Clamp(local.y - dy * back / size.y, 0.05f, 0.95f);
                local.z = Mathf.Clamp(local.z - dz * back / size.z, 0.05f, 0.95f);
            }
            return local;
        }

        void AddVertex(int i, int j, int k, Vector3 local)
        {
            var position = new Vector3(Mathf.Lerp(xs[i], xs[i + 1], local.x), Mathf.Lerp(ys[j], ys[j + 1], local.y), Mathf.Lerp(zs[k], zs[k + 1], local.z));
            Vector3 normal = Vector3.zero;
            for (int c = 0; c < 8; c++)
            {
                int cx = c & 1;
                int cy = (c >> 1) & 1;
                int cz = (c >> 2) & 1;
                float weight = (cx == 0 ? 1f - local.x : local.x) * (cy == 0 ? 1f - local.y : local.y) * (cz == 0 ? 1f - local.z : local.z);
                normal -= Gradient(i + cx, j + cy, k + cz) * weight;
            }
            normal = normal.sqrMagnitude > 0.000001f ? normal.normalized : Vector3.up;
            float gap = layout.Distance(position);
            CavePart part = CavePart.Wall;
            bool rimmed = false;
            float rim = rock;
            if (Open(position.x, position.z, 0.9f))
            {
                float x = position.x;
                float z = position.z;
                Hold(ref x, ref z);
                float top = ground.Surface(x, z);
                float floor = ground.Floor(x, z);
                Vector3 rise = ground.SurfaceNormal(x, z);
                float depth = Mathf.Clamp01((top - floor - 0.2f) * 0.5f);
                float collar = Collar(position);
                rimmed = collar > -collarBlend;
                rim = -collar;
                if (!rimmed && Mathf.Abs(position.y - top) < 1.2f && gap - (top - position.y) * rise.y > 0.02f + rimBlend * depth)
                {
                    if (x != position.x || z != position.z) border.Add(output.vertices.Count);
                    position = new Vector3(x, top, z);
                    normal = rise;
                    part = CavePart.Top;
                }
            }
            if (part == CavePart.Wall && !rimmed)
            {
                float floor = ground.Floor(position.x, position.z);
                Vector3 rise = ground.FloorNormal(position.x, position.z);
                if (Mathf.Abs(position.y - floor) < 0.5f && (floor - position.y) * rise.y - gap > floorBlend)
                {
                    position.y = floor;
                    normal = rise;
                    part = CavePart.Floor;
                }
            }
            output.vertices.Add(position);
            output.normals.Add(normal);
            output.gaps.Add(gap);
            output.rims.Add(rim);
            output.parts.Add(part);
        }

        void Stitch(CaveRect rect)
        {
            for (int side = 0; side < 4; side++)
            {
                bool alongX = side >= 2;
                float line = side == 0 ? rect.minX : side == 1 ? rect.maxX : side == 2 ? rect.minZ : rect.maxZ;
                var spots = new List<Vector2>();
                for (int b = 0; b < border.Count; b++)
                {
                    Vector3 point = output.vertices[border[b]];
                    if (!rect.Contains(point.x, point.z, 0.01f) || Mathf.Abs((alongX ? point.z : point.x) - line) > 0.001f) continue;
                    spots.Add(new Vector2(alongX ? point.x : point.z, border[b]));
                }
                spots.Sort((a, b) => a.x.CompareTo(b.x));
                for (int k = 0; k + 1 < spots.Count; k++)
                {
                    float knot = origin + Mathf.Ceil((spots[k].x - origin) / cell - 0.0001f) * cell;
                    if (knot <= spots[k].x + 0.001f || knot >= spots[k + 1].x - 0.001f || spots[k + 1].x - spots[k].x > cell * 0.5f) continue;
                    float x = alongX ? knot : line;
                    float z = alongX ? line : knot;
                    int middle = output.vertices.Count;
                    output.vertices.Add(new Vector3(x, ground.Surface(x, z), z));
                    output.normals.Add(ground.SurfaceNormal(x, z));
                    output.gaps.Add(output.gaps[(int)spots[k].y]);
                    output.rims.Add(output.rims[(int)spots[k].y]);
                    output.parts.Add(CavePart.Top);
                    int from = (int)spots[k].y;
                    int to = (int)spots[k + 1].y;
                    output.triangles.AddRange(new[] { from, middle, to, from, to, middle });
                }
            }
        }

        void Hold(ref float x, ref float z)
        {
            for (int r = 0; r < rects.Count; r++)
            {
                CaveRect rect = rects[r];
                if (!rect.Contains(x, z, 0.9f)) continue;
                x = Mathf.Clamp(x, rect.minX, rect.maxX);
                z = Mathf.Clamp(z, rect.minZ, rect.maxZ);
                return;
            }
        }

        Vector3 Gradient(int i, int j, int k)
        {
            int left = Mathf.Max(0, i - 1);
            int right = Mathf.Min(nx - 1, i + 1);
            int down = Mathf.Max(0, j - 1);
            int up = Mathf.Min(ny - 1, j + 1);
            int back = Mathf.Max(0, k - 1);
            int front = Mathf.Min(nz - 1, k + 1);
            int row = k * layer + j * nx;
            float dx = (values[row + right] - values[row + left]) / (xs[right] - xs[left]);
            float dy = (values[k * layer + up * nx + i] - values[k * layer + down * nx + i]) / (ys[up] - ys[down]);
            float dz = (values[front * layer + j * nx + i] - values[back * layer + j * nx + i]) / (zs[front] - zs[back]);
            return new Vector3(dx, dy, dz);
        }

        void Quads(int[] cellVertex)
        {
            int cellsX = nx - 1;
            int cellsY = ny - 1;
            int cellsZ = nz - 1;
            var quad = new int[4];
            for (int k = 0; k < nz; k++)
            {
                for (int j = 0; j < ny; j++)
                {
                    for (int i = 0; i < nx; i++)
                    {
                        int index = k * layer + j * nx + i;
                        bool air = values[index] < 0f;
                        if (i < nx - 1 && j > 0 && k > 0 && j < cellsY && k < cellsZ && air != values[index + 1] < 0f && Kept(air ? i : i + 1, j, k, i, k, i + 1, k))
                        {
                            quad[0] = cellVertex[((k - 1) * cellsY + (j - 1)) * cellsX + i];
                            quad[1] = cellVertex[((k - 1) * cellsY + j) * cellsX + i];
                            quad[2] = cellVertex[(k * cellsY + j) * cellsX + i];
                            quad[3] = cellVertex[(k * cellsY + (j - 1)) * cellsX + i];
                            Emit(quad, air);
                        }
                        if (j < ny - 1 && i > 0 && k > 0 && i < cellsX && k < cellsZ && air != values[index + nx] < 0f && Kept(i, air ? j : j + 1, k, i, k, i, k))
                        {
                            quad[0] = cellVertex[((k - 1) * cellsY + j) * cellsX + (i - 1)];
                            quad[1] = cellVertex[((k - 1) * cellsY + j) * cellsX + i];
                            quad[2] = cellVertex[(k * cellsY + j) * cellsX + i];
                            quad[3] = cellVertex[(k * cellsY + j) * cellsX + (i - 1)];
                            Emit(quad, !air);
                        }
                        if (k < nz - 1 && i > 0 && j > 0 && i < cellsX && j < cellsY && air != values[index + layer] < 0f && Kept(i, j, air ? k : k + 1, i, k, i, k + 1))
                        {
                            quad[0] = cellVertex[(k * cellsY + (j - 1)) * cellsX + (i - 1)];
                            quad[1] = cellVertex[(k * cellsY + (j - 1)) * cellsX + i];
                            quad[2] = cellVertex[(k * cellsY + j) * cellsX + i];
                            quad[3] = cellVertex[(k * cellsY + j) * cellsX + (i - 1)];
                            Emit(quad, air);
                        }
                    }
                }
            }
        }

        bool Kept(int airI, int airJ, int airK, int fromI, int fromK, int toI, int toK)
        {
            if (ys[airJ] <= tops[airK * nx + airI] - 0.01f) return true;
            return Open((xs[fromI] + xs[toI]) * 0.5f, (zs[fromK] + zs[toK]) * 0.5f, 0.02f);
        }

        void Emit(int[] quad, bool turned)
        {
            if (quad[0] < 0 || quad[1] < 0 || quad[2] < 0 || quad[3] < 0) return;
            List<Vector3> vertices = output.vertices;
            float first = (vertices[quad[0]] - vertices[quad[2]]).sqrMagnitude;
            float second = (vertices[quad[1]] - vertices[quad[3]]).sqrMagnitude;
            if (first <= second)
            {
                Triangle(quad[0], quad[1], quad[2], turned);
                Triangle(quad[0], quad[2], quad[3], turned);
            }
            else
            {
                Triangle(quad[0], quad[1], quad[3], turned);
                Triangle(quad[1], quad[2], quad[3], turned);
            }
        }

        void Triangle(int a, int b, int c, bool turned)
        {
            List<Vector3> vertices = output.vertices;
            if (Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]).sqrMagnitude < 1e-10f) return;
            output.triangles.Add(a);
            output.triangles.Add(turned ? c : b);
            output.triangles.Add(turned ? b : c);
        }

        public float Field(Vector3 point)
        {
            int i = Slot(xs, point.x);
            int j = Slot(ys, point.y);
            int k = Slot(zs, point.z);
            float fx = Mathf.Clamp01((point.x - xs[i]) / (xs[i + 1] - xs[i]));
            float fy = Mathf.Clamp01((point.y - ys[j]) / (ys[j + 1] - ys[j]));
            float fz = Mathf.Clamp01((point.z - zs[k]) / (zs[k + 1] - zs[k]));
            int start = k * layer + j * nx + i;
            float low = Mathf.Lerp(Mathf.Lerp(values[start], values[start + 1], fx), Mathf.Lerp(values[start + nx], values[start + nx + 1], fx), fy);
            start += layer;
            float high = Mathf.Lerp(Mathf.Lerp(values[start], values[start + 1], fx), Mathf.Lerp(values[start + nx], values[start + nx + 1], fx), fy);
            return Mathf.Lerp(low, high, fz);
        }

        static int Slot(float[] lines, float value)
        {
            int low = 0;
            int high = lines.Length - 2;
            while (low < high)
            {
                int middle = (low + high + 1) >> 1;
                if (lines[middle] <= value) low = middle;
                else high = middle - 1;
            }
            return low;
        }
    }
}
