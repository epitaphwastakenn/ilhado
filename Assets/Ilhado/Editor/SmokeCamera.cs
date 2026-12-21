using System;
using System.Threading.Tasks;

namespace Ilhado.EditorTools
{
    public sealed class SmokeFrame
    {
        public readonly int width;
        public readonly int height;
        public readonly float[] alpha;
        public readonly float[] glow;
        public readonly float[][] light = new float[6][];

        public SmokeFrame(int width, int height)
        {
            this.width = width;
            this.height = height;
            alpha = new float[width * height];
            glow = new float[width * height];
            for (int i = 0; i < 6; i++) light[i] = new float[width * height];
        }

        public void Soften(float side, float top, float bottom)
        {
            for (int y = 0; y < height; y++)
            {
                float v = (y + 0.5f) / height;
                float vertical = Ease(v / Math.Max(0.0001f, bottom)) * Ease((1f - v) / Math.Max(0.0001f, top));
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width;
                    float keep = vertical * Ease(u / Math.Max(0.0001f, side)) * Ease((1f - u) / Math.Max(0.0001f, side));
                    alpha[y * width + x] *= keep;
                    glow[y * width + x] *= keep;
                }
            }
        }

        public void Bleed(int passes)
        {
            var filled = new bool[alpha.Length];
            for (int i = 0; i < alpha.Length; i++) filled[i] = alpha[i] > 0.02f;
            var fresh = new System.Collections.Generic.List<int>();
            for (int pass = 0; pass < passes; pass++)
            {
                fresh.Clear();
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int i = y * width + x;
                        if (filled[i]) continue;
                        int near = 0;
                        for (int k = 0; k < 6; k++) light[k][i] = 0f;
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int px = x + dx;
                                int py = y + dy;
                                if (px < 0 || py < 0 || px >= width || py >= height) continue;
                                int j = py * width + px;
                                if (!filled[j]) continue;
                                near++;
                                for (int k = 0; k < 6; k++) light[k][i] += light[k][j];
                            }
                        }
                        if (near == 0) continue;
                        for (int k = 0; k < 6; k++) light[k][i] /= near;
                        fresh.Add(i);
                    }
                }
                foreach (int i in fresh) filled[i] = true;
            }
        }

        static float Ease(float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return t * t * (3f - 2f * t);
        }
    }

    public sealed class SmokeCamera
    {
        public float extinction = 0.35f;
        public float shadow = 0.12f;
        public float glowGain = 0.25f;
        public float glowPower = 1.5f;
        public float glowCover = 0.4f;
        public float heatFloor = 0.05f;
        public float flameOpacity = 0f;
        public float cropX = 1f;
        public float cropTop = 1f;

        readonly FluidVolume volume;
        readonly float[] thickness;
        readonly float[][] light = new float[6][];

        public SmokeCamera(FluidVolume volume)
        {
            this.volume = volume;
            thickness = new float[volume.count];
            for (int i = 0; i < 6; i++) light[i] = new float[volume.count];
        }

        public SmokeFrame Shoot(int width, int height)
        {
            Prepare();
            var frame = new SmokeFrame(width, height);
            int nx = volume.nx;
            int ny = volume.ny;
            int nz = volume.nz;
            int slab = nx * ny;
            float[] heat = volume.heat;
            Parallel.For(0, height, row =>
            {
                float y = (row + 0.5f) / height * ny * cropTop - 0.5f;
                y = Math.Clamp(y, 0f, ny - 1.001f);
                int iy = (int)y;
                float fy = y - iy;
                for (int column = 0; column < width; column++)
                {
                    float x = Math.Clamp((((column + 0.5f) / width - 0.5f) * cropX + 0.5f) * nx - 0.5f, 0f, nx - 1.001f);
                    int ix = (int)x;
                    float fx = x - ix;
                    int cell = ix + nx * iy;
                    float clear = 1f;
                    float glow = 0f;
                    float l0 = 0f, l1 = 0f, l2 = 0f, l3 = 0f, l4 = 0f, l5 = 0f;
                    for (int z = 0; z < nz; z++, cell += slab)
                    {
                        float thick = Blend(thickness, cell, nx, fx, fy);
                        float hot = Blend(heat, cell, nx, fx, fy) - heatFloor;
                        if (hot > 0f)
                        {
                            float shine = MathF.Pow(hot, glowPower) * glowGain;
                            glow += clear * shine * (1f - glowCover * Math.Min(1f, glow));
                            thick += hot * flameOpacity;
                        }
                        if (thick < 0.0005f) continue;
                        float pass = MathF.Exp(-thick);
                        float share = clear * (1f - pass);
                        l0 += share * Blend(light[0], cell, nx, fx, fy);
                        l1 += share * Blend(light[1], cell, nx, fx, fy);
                        l2 += share * Blend(light[2], cell, nx, fx, fy);
                        l3 += share * Blend(light[3], cell, nx, fx, fy);
                        l4 += share * Blend(light[4], cell, nx, fx, fy);
                        l5 += share * Blend(light[5], cell, nx, fx, fy);
                        clear *= pass;
                        if (clear < 0.004f) break;
                    }
                    int pixel = row * width + column;
                    float alpha = 1f - clear;
                    float unit = alpha > 0.0001f ? 1f / alpha : 0f;
                    frame.alpha[pixel] = alpha;
                    frame.glow[pixel] = glow;
                    frame.light[0][pixel] = l0 * unit;
                    frame.light[1][pixel] = l1 * unit;
                    frame.light[2][pixel] = l2 * unit;
                    frame.light[3][pixel] = l3 * unit;
                    frame.light[4][pixel] = l4 * unit;
                    frame.light[5][pixel] = l5 * unit;
                }
            });
            return frame;
        }

        static float Blend(float[] field, int cell, int row, float fx, float fy)
        {
            float a = field[cell] + (field[cell + 1] - field[cell]) * fx;
            float b = field[cell + row] + (field[cell + row + 1] - field[cell + row]) * fx;
            return a + (b - a) * fy;
        }

        void Prepare()
        {
            float[] smoke = volume.smoke;
            Parallel.For(0, volume.nz, z =>
            {
                int start = z * volume.nx * volume.ny;
                for (int i = start; i < start + volume.nx * volume.ny; i++) thickness[i] = smoke[i] * extinction;
            });
            Sweep(light[0], 0, true);
            Sweep(light[1], 0, false);
            Sweep(light[2], 1, true);
            Sweep(light[3], 1, false);
            Sweep(light[4], 2, false);
            Sweep(light[5], 2, true);
        }

        void Sweep(float[] target, int axis, bool fromHigh)
        {
            int nx = volume.nx;
            int ny = volume.ny;
            int nz = volume.nz;
            int stride = axis == 0 ? 1 : axis == 1 ? nx : nx * ny;
            int length = axis == 0 ? nx : axis == 1 ? ny : nz;
            int outer = axis == 2 ? ny : nz;
            int inner = axis == 0 ? ny : nx;
            float ratio = shadow / Math.Max(0.0001f, extinction);
            Parallel.For(0, outer, a =>
            {
                for (int b = 0; b < inner; b++)
                {
                    int start = axis == 0 ? nx * (b + ny * a) : axis == 1 ? b + nx * ny * a : b + nx * a;
                    float depth = 0f;
                    for (int k = 0; k < length; k++)
                    {
                        int i = start + stride * (fromHigh ? length - 1 - k : k);
                        float thick = thickness[i] * ratio;
                        depth += thick * 0.5f;
                        target[i] = MathF.Exp(-depth) * 0.75f + MathF.Exp(-depth * 0.25f) * 0.25f;
                        depth += thick * 0.5f;
                    }
                }
            });
        }
    }
}
