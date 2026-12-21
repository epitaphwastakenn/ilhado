using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class FxTextures
    {
        const string stamp = "fluido-5.1";
        const string folder = AssetPaths.art + "/Fx";
        public const int tiles = 8;
        public const float glowRange = 1.6f;
        public const float rampRange = 12f;

        public static Texture2D blastA => Load("FxBlastA");
        public static Texture2D blastB => Load("FxBlastB");
        public static Texture2D puffA => Load("FxPuffA");
        public static Texture2D puffB => Load("FxPuffB");
        public static Texture2D flame => Load("FxFlame");
        public static Texture2D wall => Load("FxWall");
        public static Texture2D ramp => Load("FxRamp");
        public static Texture2D dot => Load("FxSoftDot");
        public static Texture2D flare => Load("FxFlareFine");
        public static Texture2D spark => Load("FxSpark");
        public static Texture2D scorch => Load("FxScorch");

        static Texture2D Load(string name) => BuildKit.Load<Texture2D>(folder + "/" + name + ".png");

        public static void Run()
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            int baked = 0;
            if (!Fresh("FxBlastA") || !Fresh("FxBlastB"))
            {
                List<SmokeFrame> film = FluidRecipes.Blast(128, 128, tiles * tiles, 2.4f, 1.7f, 5);
                Save("FxBlastA", Sheet(film, LightA), true);
                Save("FxBlastB", Sheet(film, LightB), true);
                baked++;
            }
            if (!Fresh("FxPuffA") || !Fresh("FxPuffB"))
            {
                List<SmokeFrame> film = FluidRecipes.Puff(96, 128, tiles * tiles, 4f, 21);
                Save("FxPuffA", Sheet(film, LightA), true);
                Save("FxPuffB", Sheet(film, LightB), true);
                baked++;
            }
            if (!Fresh("FxFlame"))
            {
                Save("FxFlame", Sheet(FluidRecipes.Flame(new FlameSpec { unit = 80, nx = 80, ny = 160, nz = 80, width = 96, height = 192 }), Burning), true);
                baked++;
            }
            if (!Fresh("FxWall"))
            {
                Save("FxWall", Sheet(FluidRecipes.Flame(new FlameSpec { unit = 64, nx = 128, ny = 80, nz = 48, width = 192, height = 96, burnerX = 0.8f, burnerZ = 0.2f, lick = 7f, fullness = 0.3f, heatLoss = 1.9f, cropX = 0.94f, cropTop = 0.9f, seed = 8 }), Burning), true);
                baked++;
            }
            if (!Fresh("FxRamp")) Save("FxRamp", Ramp(), false);
            if (!Fresh("FxSoftDot")) Save("FxSoftDot", Shape(64, Dot), true);
            if (!Fresh("FxFlareFine")) Save("FxFlareFine", Shape(256, Flare), true);
            if (!Fresh("FxSpark")) Save("FxSpark", Shape(64, Spark), true);
            if (!Fresh("FxScorch")) Save("FxScorch", Scorch(), true);
            Debug.Log($"[Builder] FxTextures: {baked} simulações em {watch.ElapsedMilliseconds} ms");
        }

        static Color32 LightA(SmokeFrame frame, int i) => Pack(frame.light[0][i], frame.light[2][i], frame.light[5][i], frame.alpha[i]);

        static Color32 LightB(SmokeFrame frame, int i) => Pack(frame.light[1][i], frame.light[3][i], frame.light[4][i], Glow(frame.glow[i]));

        static Color32 Burning(SmokeFrame frame, int i) => Pack(Glow(frame.glow[i]), frame.alpha[i], 0f, 1f);

        static float Glow(float value) => Mathf.Sqrt(Mathf.Clamp01(value / glowRange));

        static Color32 Pack(float r, float g, float b, float a) => new Color32(Level(r), Level(g), Level(b), Level(a));

        static byte Level(float value) => (byte)Mathf.RoundToInt(Mathf.Clamp01(value) * 255f);

        static Texture2D Sheet(List<SmokeFrame> film, Func<SmokeFrame, int, Color32> pack)
        {
            int width = film[0].width;
            int height = film[0].height;
            var texture = new Texture2D(width * tiles, height * tiles, TextureFormat.RGBA32, false);
            var pixels = new Color32[texture.width * texture.height];
            for (int f = 0; f < film.Count; f++)
            {
                int left = f % tiles * width;
                int bottom = (tiles - 1 - f / tiles) * height;
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++) pixels[(bottom + y) * texture.width + left + x] = pack(film[f], y * width + x);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        static readonly Vector4[] heat =
        {
            new Vector4(0f, 0f, 0f, 0f),
            new Vector4(0.1f, 0.012f, 0.002f, 0.1f),
            new Vector4(0.85f, 0.11f, 0.01f, 0.28f),
            new Vector4(2.4f, 0.6f, 0.05f, 0.5f),
            new Vector4(4.6f, 1.9f, 0.28f, 0.75f),
            new Vector4(7.5f, 4.8f, 1.7f, 1f),
            new Vector4(11.5f, 9.5f, 5.6f, 1.6f)
        };

        static Texture2D Ramp()
        {
            const int width = 128;
            var texture = new Texture2D(width, 4, TextureFormat.RGBA32, false);
            for (int x = 0; x < width; x++)
            {
                float value = (x + 0.5f) / width * glowRange;
                int k = 0;
                while (k < heat.Length - 2 && value > heat[k + 1].w) k++;
                float t = Mathf.InverseLerp(heat[k].w, heat[k + 1].w, value);
                Vector3 light = Vector3.Lerp(heat[k], heat[k + 1], t);
                float peak = Mathf.Max(0.0001f, Mathf.Max(light.x, Mathf.Max(light.y, light.z)));
                float code = Mathf.Clamp01(peak / rampRange);
                Color hue = new Color(light.x / peak, light.y / peak, light.z / peak).gamma;
                hue.a = code;
                for (int y = 0; y < 4; y++) texture.SetPixel(x, y, hue);
            }
            texture.Apply(false, false);
            return texture;
        }

        static float Dot(float x, float y)
        {
            float r = Mathf.Sqrt(x * x + y * y);
            return Mathf.Clamp01((Mathf.Exp(-r * r * 4.2f) - 0.015f) / 0.985f) * Mathf.Clamp01((1f - r) * 5f);
        }

        static float Flare(float x, float y)
        {
            float r = Mathf.Sqrt(x * x + y * y);
            float angle = Mathf.Atan2(y, x);
            float rays = 0.5f + 0.5f * Mathf.Sin(angle * 5f + 0.7f) * Mathf.Sin(angle * 11f + 2.1f) + 0.25f * Mathf.Sin(angle * 23f);
            float core = 1f / (1f + r * r * 46f);
            float star = Mathf.Clamp01(rays) * Mathf.Exp(-r * 6.5f) * 0.55f;
            float window = Mathf.Clamp01(1f - r * r);
            return Mathf.Pow(Mathf.Clamp01((core + star) * window * window * window), 1f / 3f);
        }

        static float Spark(float x, float y)
        {
            float across = Mathf.Abs(y);
            float along = Mathf.Abs(x);
            float core = Mathf.Clamp01(1f - across / 0.34f);
            float halo = Mathf.Exp(-across * across * 7f) * 0.25f;
            return Mathf.Clamp01((core * core + halo) * Mathf.Clamp01((1f - along) * 2.4f));
        }

        static Texture2D Shape(int size, Func<float, float, float> shape)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++) pixels[y * size + x] = new Color32(255, 255, 255, Level(shape((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f)));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        static Texture2D Scorch()
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f;
                    float v = (y + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float angle = Mathf.Atan2(v, u);
                    float rays = FluidNoise.Fractal(Mathf.Cos(angle) * 5.5f + 9f, Mathf.Sin(angle) * 5.5f + 3f, r * 0.7f, 3, 17);
                    float grain = FluidNoise.Fractal(u * 9f, v * 9f, 1.5f, 4, 23);
                    float reach = 0.62f + rays * 0.55f;
                    float cover = Mathf.Clamp01((reach - r) / 0.36f + grain * 0.35f);
                    cover *= Mathf.Clamp01((1f - r) * 6f);
                    float ember = Mathf.Clamp01(1f - Mathf.Abs(FluidNoise.Fractal(u * 7f + 4f, v * 7f, 8f, 3, 31)) * 7f) * Mathf.Clamp01(1f - r / Mathf.Max(0.1f, reach * 0.8f));
                    pixels[y * size + x] = Pack(ember, 0.5f + grain, 0f, cover * cover * (3f - 2f * cover));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        static bool Fresh(string name)
        {
            string path = folder + "/" + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            return importer != null && importer.userData == stamp && File.Exists(path);
        }

        static void Save(string name, Texture2D texture, bool data)
        {
            string path = folder + "/" + name + ".png";
            BuildKit.EnsureParentFolder(path);
            File.WriteAllBytes(Path.GetFullPath(path), texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = !data;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = data;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = data ? FilterMode.Trilinear : FilterMode.Bilinear;
            importer.maxTextureSize = 4096;
            importer.textureCompression = data ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            importer.userData = stamp;
            importer.SaveAndReimport();
        }
    }
}
