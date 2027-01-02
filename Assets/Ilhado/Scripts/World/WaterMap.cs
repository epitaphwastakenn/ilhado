using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public struct WaterPoint
    {
        public float shore;
        public float ground;
        public float open;
        public float beach;
    }

    public sealed class WaterMap
    {
        public const float farShore = 320f;
        const float noSeed = 1000000f;
        const int openWindow = 12;

        public readonly int side;
        public readonly float step;
        public readonly float origin;
        readonly float[] shore;
        readonly float[] ground;
        readonly float[] open;
        readonly float[] beach;
        WaterMap wide;

        WaterMap(int side, float step, float origin)
        {
            this.side = side;
            this.step = step;
            this.origin = origin;
            shore = new float[side * side];
            ground = new float[side * side];
            open = new float[side * side];
            beach = new float[side * side];
        }

        public Vector4 rect => wide != null ? new Vector4(wide.origin - step * 0.5f, wide.origin - step * 0.5f, 1f / (step * wideSide), wideSide) : new Vector4(origin - step * 0.5f, origin - step * 0.5f, 1f / (step * side), side);

        public static WaterMap Build(
            float[] heights,
            int side,
            float step,
            float origin,
            float level,
            TerrainShape shape,
            IReadOnlyList<Vector3> harbours
        )
        {
            var map = new WaterMap(side, step, origin);
            Parallel.For(0, heights.Length, k => map.ground[k] = heights[k] - level);
            bool[] sea = map.FloodSea();
            map.MeasureOpen(sea);
            map.MeasureShore(sea);
            map.CalmPonds(shape);
            map.CalmHarbours(harbours);
            return map;
        }

        int wideSide => Mathf.RoundToInt((wide.side - 1) * wide.step / step) + 1;

        public void Widen(TerrainGenerator terrain, IReadOnlyList<Vector3> harbours)
        {
            const float stride = 5f;
            int count = Mathf.RoundToInt(terrain.chartSize / stride) + 1;
            var map = new WaterMap(count, stride, -terrain.chartSize * 0.5f);
            Parallel.For(0, count, j =>
            {
                for (int i = 0; i < count; i++) map.ground[j * count + i] = terrain.GetHeight(map.origin + i * stride, map.origin + j * stride) - terrain.seaLevel;
            });
            bool[] sea = map.FloodSea();
            map.MeasureOpen(sea);
            map.MeasureShore(sea);
            wide = map;
        }

        bool Outside(float x, float z)
        {
            float last = origin + step * (side - 1);
            return x < origin || z < origin || x > last || z > last;
        }

        public WaterPoint Sample(float x, float z)
        {
            if (wide != null && Outside(x, z)) return wide.Sample(x, z);
            float gx = Mathf.Clamp((x - origin) / step, 0f, side - 1.001f);
            float gz = Mathf.Clamp((z - origin) / step, 0f, side - 1.001f);
            int i = (int)gx;
            int j = (int)gz;
            float fx = gx - i;
            float fz = gz - j;
            int k = j * side + i;
            float a = (1f - fx) * (1f - fz);
            float b = fx * (1f - fz);
            float c = (1f - fx) * fz;
            float d = fx * fz;
            return new WaterPoint
            {
                shore = shore[k] * a + shore[k + 1] * b + shore[k + side] * c + shore[k + side + 1] * d,
                ground = ground[k] * a + ground[k + 1] * b + ground[k + side] * c + ground[k + side + 1] * d,
                open = open[k] * a + open[k + 1] * b + open[k + side] * c + open[k + side + 1] * d,
                beach = beach[k] * a + beach[k + 1] * b + beach[k + side] * c + beach[k + side + 1] * d
            };
        }

        Texture2D WideTexture()
        {
            int count = wideSide;
            int skip = Mathf.RoundToInt((origin - wide.origin) / step);
            var data = new ushort[count * count * 4];
            Parallel.For(0, count, j =>
            {
                for (int i = 0; i < count; i++)
                {
                    int a = i - skip;
                    int b = j - skip;
                    bool own = a >= 0 && b >= 0 && a < side && b < side;
                    int k = b * side + a;
                    WaterPoint point = own ? new WaterPoint { shore = shore[k], ground = ground[k], open = open[k], beach = beach[k] } : wide.Sample(wide.origin + i * step, wide.origin + j * step);
                    int at = (j * count + i) * 4;
                    data[at] = Mathf.FloatToHalf(point.shore);
                    data[at + 1] = Mathf.FloatToHalf(point.ground);
                    data[at + 2] = Mathf.FloatToHalf(point.open);
                    data[at + 3] = Mathf.FloatToHalf(point.beach);
                }
            });
            var texture = new Texture2D(count, count, TextureFormat.RGBAHalf, false, true) { name = "MapaDaAgua", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixelData(data, 0);
            texture.Apply(false, true);
            return texture;
        }

        public Texture2D ToTexture()
        {
            if (wide != null) return WideTexture();
            var data = new ushort[side * side * 4];
            Parallel.For(0, side * side, k =>
            {
                data[k * 4] = Mathf.FloatToHalf(shore[k]);
                data[k * 4 + 1] = Mathf.FloatToHalf(ground[k]);
                data[k * 4 + 2] = Mathf.FloatToHalf(open[k]);
                data[k * 4 + 3] = Mathf.FloatToHalf(beach[k]);
            });
            var texture = new Texture2D(side, side, TextureFormat.RGBAHalf, false, true) { name = "MapaDaAgua", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixelData(data, 0);
            texture.Apply(false, true);
            return texture;
        }

        bool[] FloodSea()
        {
            var sea = new bool[side * side];
            var pending = new Stack<int>();
            for (int k = 0; k < side; k++)
            {
                Reach(k, sea, pending);
                Reach((side - 1) * side + k, sea, pending);
                Reach(k * side, sea, pending);
                Reach(k * side + side - 1, sea, pending);
            }
            while (pending.Count > 0)
            {
                int cell = pending.Pop();
                int i = cell % side;
                int j = cell / side;
                if (i > 0) Reach(cell - 1, sea, pending);
                if (i < side - 1) Reach(cell + 1, sea, pending);
                if (j > 0) Reach(cell - side, sea, pending);
                if (j < side - 1) Reach(cell + side, sea, pending);
            }
            return sea;
        }

        void Reach(int cell, bool[] sea, Stack<int> pending)
        {
            if (sea[cell] || ground[cell] >= 0f) return;
            sea[cell] = true;
            pending.Push(cell);
        }

        void MeasureOpen(bool[] sea)
        {
            for (int k = 0; k < open.Length; k++) open[k] = sea[k] ? 1f : 0f;
            Blur(open, openWindow);
            Blur(open, openWindow);
            Parallel.For(0, open.Length, k => open[k] = TerrainShape.SmoothStep01((open[k] - 0.2f) / 0.26f));
        }

        void MeasureShore(bool[] sea)
        {
            var seedX = new float[side * side];
            var seedZ = new float[side * side];
            for (int k = 0; k < seedX.Length; k++) seedX[k] = seedZ[k] = noSeed;
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    if (i < side - 1) Cross(i, j, 1, 0, seedX, seedZ);
                    if (j < side - 1) Cross(i, j, 0, 1, seedX, seedZ);
                    if (i < side - 1 && j < side - 1) Cross(i, j, 1, 1, seedX, seedZ);
                }
            }
            foreach (int jump in new[] { 64, 32, 16, 8, 4, 2, 1, 1 }) Spread(ref seedX, ref seedZ, jump);
            var land = new float[side * side];
            Parallel.For(0, land.Length, k => land[k] = Mathf.Clamp(ground[k], 0f, 6f));
            Blur(land, 2);
            var openNear = (float[])open.Clone();
            Parallel.For(0, side, j =>
            {
                for (int i = 0; i < side; i++)
                {
                    int k = j * side + i;
                    float distance = Mathf.Min(farShore, Mathf.Sqrt(Squared(seedX[k], seedZ[k], i, j)) * step);
                    shore[k] = ground[k] < 0f ? distance : -distance;
                    beach[k] = 1f;
                    if (distance >= farShore - 1f) continue;
                    int seed = Mathf.Clamp(Mathf.RoundToInt(seedZ[k]), 0, side - 1) * side + Mathf.Clamp(Mathf.RoundToInt(seedX[k]), 0, side - 1);
                    beach[k] = 1f - TerrainShape.SmoothStep01((land[seed] - 0.42f) / 0.73f);
                    if (distance < 40f) openNear[k] = Mathf.Max(openNear[k], open[seed]);
                }
            });
            openNear.CopyTo(open, 0);
            QuietPonds(sea);
            Blur(beach, 2);
            Blur(beach, 2);
            Blur(open, 3);
            Blur(open, 3);
            QuietPonds(sea);
            Blur(open, 1);
        }

        void QuietPonds(bool[] sea)
        {
            const int reach = 6;
            var row = new bool[side * side];
            var pond = new bool[side * side];
            Parallel.For(0, side, j =>
            {
                for (int i = 0; i < side; i++)
                {
                    for (int d = -reach; d <= reach && !row[j * side + i]; d++)
                    {
                        int k = j * side + Mathf.Clamp(i + d, 0, side - 1);
                        row[j * side + i] = ground[k] < 0f && !sea[k];
                    }
                }
            });
            Parallel.For(0, side, j =>
            {
                for (int i = 0; i < side; i++)
                {
                    for (int d = -reach; d <= reach && !pond[j * side + i]; d++) pond[j * side + i] = row[Mathf.Clamp(j + d, 0, side - 1) * side + i];
                }
            });
            Parallel.For(0, open.Length, k =>
            {
                if (pond[k] && !sea[k]) open[k] = 0f;
            });
        }

        void CalmPonds(TerrainShape shape)
        {
            const float fade = 45f;
            if (shape == null) return;
            for (int p = 0; p < shape.pondCount; p++)
            {
                TerrainPond pond = shape.Pond(p);
                int cells = Mathf.CeilToInt((pond.radius * 1.4f + fade) / step);
                int ci = Mathf.RoundToInt((pond.center.x - origin) / step);
                int cj = Mathf.RoundToInt((pond.center.y - origin) / step);
                Parallel.For(Mathf.Max(0, cj - cells), Mathf.Min(side - 1, cj + cells) + 1, j =>
                {
                    for (int i = Mathf.Max(0, ci - cells); i <= Mathf.Min(side - 1, ci + cells); i++)
                    {
                        int k = j * side + i;
                        if (open[k] > 0f) open[k] *= TerrainShape.SmoothStep01(shape.PondEdgeDistance(origin + i * step, origin + j * step) / fade);
                    }
                });
            }
        }

        void CalmHarbours(IReadOnlyList<Vector3> harbours)
        {
            if (harbours == null) return;
            const float reach = 44f;
            int cells = Mathf.CeilToInt(reach / step);
            for (int h = 0; h < harbours.Count; h++)
            {
                int ci = Mathf.RoundToInt((harbours[h].x - origin) / step);
                int cj = Mathf.RoundToInt((harbours[h].z - origin) / step);
                for (int j = Mathf.Max(0, cj - cells); j <= Mathf.Min(side - 1, cj + cells); j++)
                {
                    for (int i = Mathf.Max(0, ci - cells); i <= Mathf.Min(side - 1, ci + cells); i++)
                    {
                        float distance = Mathf.Sqrt((i - ci) * (i - ci) + (j - cj) * (j - cj)) * step;
                        open[j * side + i] *= Mathf.Lerp(0.42f, 1f, TerrainShape.SmoothStep01((distance - 18f) / 26f));
                    }
                }
            }
        }

        void Cross(int i, int j, int di, int dj, float[] seedX, float[] seedZ)
        {
            int a = j * side + i;
            int b = (j + dj) * side + i + di;
            if (ground[a] < 0f == ground[b] < 0f) return;
            float t = ground[a] / (ground[a] - ground[b]);
            float x = i + di * t;
            float z = j + dj * t;
            if (Squared(x, z, i, j) < Squared(seedX[a], seedZ[a], i, j))
            {
                seedX[a] = x;
                seedZ[a] = z;
            }
            if (Squared(x, z, i + di, j + dj) >= Squared(seedX[b], seedZ[b], i + di, j + dj)) return;
            seedX[b] = x;
            seedZ[b] = z;
        }

        void Spread(ref float[] seedX, ref float[] seedZ, int jump)
        {
            float[] fromX = seedX;
            float[] fromZ = seedZ;
            var toX = new float[fromX.Length];
            var toZ = new float[fromZ.Length];
            Parallel.For(0, side, j =>
            {
                for (int i = 0; i < side; i++)
                {
                    int k = j * side + i;
                    float x = fromX[k];
                    float z = fromZ[k];
                    float best = Squared(x, z, i, j);
                    for (int dj = -jump; dj <= jump; dj += jump)
                    {
                        int nj = j + dj;
                        if (nj < 0 || nj >= side) continue;
                        for (int di = -jump; di <= jump; di += jump)
                        {
                            int ni = i + di;
                            if (ni < 0 || ni >= side) continue;
                            int other = nj * side + ni;
                            float distance = Squared(fromX[other], fromZ[other], i, j);
                            if (distance >= best) continue;
                            best = distance;
                            x = fromX[other];
                            z = fromZ[other];
                        }
                    }
                    toX[k] = x;
                    toZ[k] = z;
                }
            });
            seedX = toX;
            seedZ = toZ;
        }

        static float Squared(float x, float z, int i, int j) => (x - i) * (x - i) + (z - j) * (z - j);

        void Blur(float[] values, int radius)
        {
            var middle = new float[values.Length];
            float share = 1f / (radius * 2 + 1);
            Parallel.For(0, side, j =>
            {
                int row = j * side;
                float sum = 0f;
                for (int d = -radius; d <= radius; d++) sum += values[row + Mathf.Clamp(d, 0, side - 1)];
                for (int i = 0; i < side; i++)
                {
                    middle[row + i] = sum * share;
                    sum += values[row + Mathf.Min(side - 1, i + radius + 1)] - values[row + Mathf.Max(0, i - radius)];
                }
            });
            Parallel.For(0, side, i =>
            {
                float sum = 0f;
                for (int d = -radius; d <= radius; d++) sum += middle[Mathf.Clamp(d, 0, side - 1) * side + i];
                for (int j = 0; j < side; j++)
                {
                    values[j * side + i] = sum * share;
                    sum += middle[Mathf.Min(side - 1, j + radius + 1) * side + i] - middle[Mathf.Max(0, j - radius) * side + i];
                }
            });
        }
    }
}
