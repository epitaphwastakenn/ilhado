using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class WeatherTextures
    {
        const int size = 512;
        const string noisePath = AssetPaths.art + "/Clima/Ruido.png";
        const string puffPath = AssetPaths.art + "/Clima/Gomos.png";

        public static Texture2D Noise()
        {
            float[] soft = Stretch(Fractal(4, 6, 0.52f, 11));
            float[] billow = Stretch(Cells(5, 4, 0.5f, 23));
            float[] fine = Stretch(Fractal(18, 4, 0.6f, 37));
            float[] strands = Stretch(Ridges(6, 5, 0.55f, 51));
            var pixels = new Color[size * size];
            for (int k = 0; k < pixels.Length; k++) pixels[k] = new Color(soft[k], billow[k], fine[k], strands[k]);
            return Save(pixels, noisePath);
        }

        public static Texture2D Puffs()
        {
            var random = new System.Random(5);
            float[] height = Lumps(new float[size * size], 34, 0.12f, 0.2f, 0.35f, random);
            height = Lumps(height, 170, 0.05f, 0.09f, 0.45f, random);
            height = Lumps(height, 620, 0.02f, 0.04f, 0.5f, random);
            height = Blur(height, 1.2f);
            float[] broad = Blur(height, 14f);
            float low = Mathf.Min(height);
            float high = Mathf.Max(height);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int k = y * size + x;
                    float slopeX = (height[y * size + (x + 1) % size] - height[y * size + (x + size - 1) % size]) * size * 0.4f;
                    float slopeY = (height[(y + 1) % size * size + x] - height[(y + size - 1) % size * size + x]) * size * 0.4f;
                    float length = Mathf.Sqrt(1f + slopeX * slopeX + slopeY * slopeY);
                    pixels[k] = new Color(0.5f - slopeX / length * 0.5f, 0.5f - slopeY / length * 0.5f, Mathf.InverseLerp(low, high, height[k]), Mathf.Clamp01(0.5f + (height[k] - broad[k]) * 9f));
                }
            }
            return Save(pixels, puffPath);
        }

        static float[] Lumps(float[] ground, int count, float small, float large, float sink, System.Random random)
        {
            var seats = new Vector4[count];
            for (int i = 0; i < count; i++)
            {
                var seat = new Vector2((float)random.NextDouble(), (float)random.NextDouble());
                float radius = Mathf.Lerp(small, large, (float)random.NextDouble());
                seats[i] = new Vector4(seat.x, seat.y, radius, ground[Mathf.Min(size - 1, (int)(seat.y * size)) * size + Mathf.Min(size - 1, (int)(seat.x * size))] - sink * radius);
            }
            var raised = new float[size * size];
            Parallel.For(0, size, y =>
            {
                for (int x = 0; x < size; x++)
                {
                    float best = ground[y * size + x];
                    for (int i = 0; i < seats.Length; i++)
                    {
                        float dy = Mathf.Repeat(y / (float)size - seats[i].y + 0.5f, 1f) - 0.5f;
                        if (dy > seats[i].z || dy < -seats[i].z) continue;
                        float dx = Mathf.Repeat(x / (float)size - seats[i].x + 0.5f, 1f) - 0.5f;
                        float inside = seats[i].z * seats[i].z - dx * dx - dy * dy;
                        if (inside > 0f) best = Mathf.Max(best, seats[i].w + Mathf.Sqrt(inside));
                    }
                    raised[y * size + x] = best;
                }
            });
            return raised;
        }

        static float[] Blur(float[] source, float sigma)
        {
            int reach = Mathf.CeilToInt(sigma * 2.6f);
            var weights = new float[reach + 1];
            float total = 0f;
            for (int i = 0; i <= reach; i++)
            {
                weights[i] = Mathf.Exp(-i * i / (2f * sigma * sigma));
                total += i == 0 ? weights[i] : weights[i] * 2f;
            }
            return Smear(Smear(source, weights, total, reach, true), weights, total, reach, false);
        }

        static float[] Smear(float[] source, float[] weights, float total, int reach, bool across)
        {
            var result = new float[source.Length];
            Parallel.For(0, size, y =>
            {
                for (int x = 0; x < size; x++)
                {
                    float sum = 0f;
                    for (int i = -reach; i <= reach; i++)
                    {
                        int px = across ? (x + i + size) % size : x;
                        int py = across ? y : (y + i + size) % size;
                        sum += source[py * size + px] * weights[Mathf.Abs(i)];
                    }
                    result[y * size + x] = sum / total;
                }
            });
            return result;
        }

        static uint Scramble(int x, int y, int seed)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 362437);
            h = (h ^ (h >> 13)) * 1274126177u;
            return h ^ (h >> 16);
        }

        static float Unit(int x, int y, int seed) => (Scramble(x, y, seed) & 0xFFFFFF) / 16777215f;

        static int Wrap(int value, int period) => ((value % period) + period) % period;

        static float Slope(int x, int y, int period, int seed, float dx, float dy)
        {
            float angle = Unit(Wrap(x, period), Wrap(y, period), seed) * Mathf.PI * 2f;
            return Mathf.Cos(angle) * dx + Mathf.Sin(angle) * dy;
        }

        static float Gradient(float x, float y, int period, int seed)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            float fx = x - ix;
            float fy = y - iy;
            float ux = fx * fx * fx * (fx * (fx * 6f - 15f) + 10f);
            float uy = fy * fy * fy * (fy * (fy * 6f - 15f) + 10f);
            float a = Slope(ix, iy, period, seed, fx, fy);
            float b = Slope(ix + 1, iy, period, seed, fx - 1f, fy);
            float c = Slope(ix, iy + 1, period, seed, fx, fy - 1f);
            float d = Slope(ix + 1, iy + 1, period, seed, fx - 1f, fy - 1f);
            return Mathf.Lerp(Mathf.Lerp(a, b, ux), Mathf.Lerp(c, d, ux), uy);
        }

        static float Cell(float x, float y, int period, int seed)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            float best = 4f;
            for (int j = -1; j <= 1; j++)
            {
                for (int i = -1; i <= 1; i++)
                {
                    int cx = Wrap(ix + i, period);
                    int cy = Wrap(iy + j, period);
                    float dx = ix + i + Unit(cx, cy, seed) - x;
                    float dy = iy + j + Unit(cx, cy, seed + 7) - y;
                    best = Mathf.Min(best, dx * dx + dy * dy);
                }
            }
            return Mathf.Sqrt(best);
        }

        delegate float Sampler(float x, float y, int period, int seed);

        static float[] Layered(int period, int octaves, float gain, int seed, Sampler sampler)
        {
            var values = new float[size * size];
            Parallel.For(0, size, j =>
            {
                for (int i = 0; i < size; i++)
                {
                    float sum = 0f;
                    float amplitude = 1f;
                    int cells = period;
                    for (int o = 0; o < octaves; o++)
                    {
                        sum += sampler(i / (float)size * cells, j / (float)size * cells, cells, seed + o * 101) * amplitude;
                        amplitude *= gain;
                        cells *= 2;
                    }
                    values[j * size + i] = sum;
                }
            });
            return values;
        }

        static float[] Fractal(int period, int octaves, float gain, int seed) => Layered(period, octaves, gain, seed, Gradient);

        static float[] Cells(int period, int octaves, float gain, int seed) => Layered(period, octaves, gain, seed, (x, y, cells, salt) => 1f - Cell(x, y, cells, salt));

        static float[] Ridges(int period, int octaves, float gain, int seed) => Layered(period, octaves, gain, seed, (x, y, cells, salt) => 1f - Mathf.Abs(Gradient(x, y, cells, salt)) * 2.6f);

        static float[] Stretch(float[] values)
        {
            var sorted = (float[])values.Clone();
            System.Array.Sort(sorted);
            float low = sorted[Mathf.RoundToInt(sorted.Length * 0.004f)];
            float high = sorted[Mathf.RoundToInt(sorted.Length * 0.996f)];
            for (int k = 0; k < values.Length; k++) values[k] = Mathf.Clamp01((values[k] - low) / Mathf.Max(0.0001f, high - low));
            return values;
        }

        static Texture2D Save(Color[] pixels, string path)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            BuildKit.SavePng(texture, path, false, Vector4.zero);
            Object.DestroyImmediate(texture);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = false;
            importer.alphaIsTransparency = false;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
