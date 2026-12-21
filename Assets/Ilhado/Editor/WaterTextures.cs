using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class WaterTextures
    {
        const int size = 512;
        const string folder = AssetPaths.art + "/Agua";

        public static Texture2D Foam()
        {
            var random = new System.Random(5);
            float[] warpA = Warp(6, 1.5f, random);
            float[] warpB = Warp(6, 1.5f, random);
            float[] large = Cells(9, random, warpA, warpB);
            warpA = Warp(10, 1.4f, random);
            warpB = Warp(10, 1.4f, random);
            float[] small = Cells(21, random, warpA, warpB);
            float[] fine = Noise(24, 3, 0.5f, random);
            float[] grain = Noise(8, 5, 0.6f, random);
            warpA = Warp(5, 1.1f, random, 2);
            warpB = Warp(5, 1.1f, random, 2);
            float[] light = Cells(7, random, warpA, warpB);
            float[] soft = Noise(5, 3, 0.5f, random);
            var pixels = new Color[size * size];
            for (int k = 0; k < pixels.Length; k++)
            {
                float broad = 1f - Smooth(0.02f, 0.34f, large[k]);
                float detail = 1f - Smooth(0.02f, 0.4f, small[k]);
                float lace = Mathf.Clamp01(Mathf.Max(broad, detail * (0.35f + 0.65f * broad))) * (0.75f + 0.25f * fine[k]);
                float caustic = (Mathf.Exp(-light[k] * 7f) + 0.35f * Mathf.Exp(-light[k] * 2.6f)) / 1.35f;
                pixels[k] = new Color(lace, Mathf.Clamp01((grain[k] - 0.5f) * 2.1f + 0.5f), Mathf.Clamp01(caustic), soft[k]);
            }
            return Save("Espuma", pixels);
        }

        public static Texture2D Ripples()
        {
            var random = new System.Random(9);
            var slopeX = new float[size * size];
            var slopeZ = new float[size * size];
            var height = new float[size * size];
            for (int n = 0; n < 46; n++)
            {
                float reach = 2f + 17f * Mathf.Pow((float)random.NextDouble(), 1.5f);
                float angle = Gaussian(random) * 0.85f;
                int kx = Mathf.RoundToInt(reach * Mathf.Cos(angle));
                int kz = Mathf.RoundToInt(reach * Mathf.Sin(angle));
                float length = Mathf.Sqrt(kx * kx + kz * kz);
                float phase = (float)random.NextDouble() * Mathf.PI * 2f;
                if (length < 1.5f) continue;
                float amplitude = Mathf.Pow(length, -1.35f);
                Parallel.For(0, size, j =>
                {
                    for (int i = 0; i < size; i++)
                    {
                        float t = (kx * i + kz * j) * (Mathf.PI * 2f / size) + phase;
                        float crest = Mathf.Exp(Mathf.Sin(t) - 1f) * amplitude;
                        float lean = Mathf.Cos(t) * crest;
                        int k = j * size + i;
                        height[k] += crest;
                        slopeX[k] += kx * lean;
                        slopeZ[k] += kz * lean;
                    }
                });
            }
            double energy = 0d;
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int k = 0; k < height.Length; k++)
            {
                energy += slopeX[k] * slopeX[k] + slopeZ[k] * slopeZ[k];
                low = Mathf.Min(low, height[k]);
                high = Mathf.Max(high, height[k]);
            }
            float gain = 3f * Mathf.Sqrt((float)(energy / height.Length) * 0.5f);
            var pixels = new Color[size * size];
            for (int k = 0; k < pixels.Length; k++) pixels[k] = new Color(Mathf.Clamp01(slopeX[k] / gain * 0.5f + 0.5f), Mathf.Clamp01(slopeZ[k] / gain * 0.5f + 0.5f), Mathf.InverseLerp(low, high, height[k]), 1f);
            return Save("Ondulacao", pixels);
        }

        static float Gaussian(System.Random random)
        {
            double u = 1d - random.NextDouble();
            double v = random.NextDouble();
            return (float)(System.Math.Sqrt(-2d * System.Math.Log(u)) * System.Math.Cos(System.Math.PI * 2d * v));
        }

        static float[] Warp(int cells, float strength, System.Random random, int octaves = 4)
        {
            float[] noise = Noise(cells, octaves, 0.5f, random);
            for (int k = 0; k < noise.Length; k++) noise[k] = (noise[k] - 0.5f) * strength;
            return noise;
        }

        static float[] Noise(int cells, int octaves, float gain, System.Random random)
        {
            var result = new float[size * size];
            float amplitude = 1f;
            float total = 0f;
            for (int o = 0; o < octaves; o++)
            {
                int count = cells << o;
                var grid = new float[count * count];
                for (int k = 0; k < grid.Length; k++) grid[k] = (float)random.NextDouble();
                float share = amplitude;
                Parallel.For(0, size, j =>
                {
                    float y = j * count / (float)size;
                    int y0 = (int)y;
                    float fy = Ease(y - y0);
                    for (int i = 0; i < size; i++)
                    {
                        float x = i * count / (float)size;
                        int x0 = (int)x;
                        float fx = Ease(x - x0);
                        float a = Mathf.Lerp(grid[y0 % count * count + x0 % count], grid[y0 % count * count + (x0 + 1) % count], fx);
                        float b = Mathf.Lerp(grid[(y0 + 1) % count * count + x0 % count], grid[(y0 + 1) % count * count + (x0 + 1) % count], fx);
                        result[j * size + i] += Mathf.Lerp(a, b, fy) * share;
                    }
                });
                total += amplitude;
                amplitude *= gain;
            }
            for (int k = 0; k < result.Length; k++) result[k] /= total;
            return result;
        }

        static float[] Cells(int cells, System.Random random, float[] warpX, float[] warpY)
        {
            var points = new Vector2[cells * cells];
            for (int k = 0; k < points.Length; k++) points[k] = new Vector2(0.07f + 0.86f * (float)random.NextDouble(), 0.07f + 0.86f * (float)random.NextDouble());
            var border = new float[size * size];
            Parallel.For(0, size, j =>
            {
                for (int i = 0; i < size; i++)
                {
                    int k = j * size + i;
                    float x = i * cells / (float)size + warpX[k];
                    float y = j * cells / (float)size + warpY[k];
                    int cx = Mathf.FloorToInt(x);
                    int cy = Mathf.FloorToInt(y);
                    float first = 9f;
                    float second = 9f;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            Vector2 point = points[Wrap(cy + dy, cells) * cells + Wrap(cx + dx, cells)];
                            float px = cx + dx + point.x - x;
                            float py = cy + dy + point.y - y;
                            float distance = Mathf.Sqrt(px * px + py * py);
                            if (distance < first)
                            {
                                second = first;
                                first = distance;
                            }
                            else if (distance < second) second = distance;
                        }
                    }
                    border[k] = second - first;
                }
            });
            return border;
        }

        static int Wrap(int value, int count) => (value % count + count) % count;

        static float Ease(float t) => t * t * (3f - 2f * t);

        static float Smooth(float from, float to, float value) => Ease(Mathf.Clamp01((value - from) / (to - from)));

        static Texture2D Save(string name, Color[] pixels)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            string path = folder + "/" + name + ".png";
            BuildKit.SavePng(texture, path, false, Vector4.zero);
            Object.DestroyImmediate(texture);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = false;
            importer.alphaIsTransparency = false;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.anisoLevel = 4;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
