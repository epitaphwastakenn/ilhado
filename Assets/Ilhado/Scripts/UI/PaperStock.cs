using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PaperStock
    {
        public struct Recipe
        {
            public Color tone;
            public float age;
            public float ragged;
            public float folds;
            public float wet;
            public float grain;
            public bool rubbing;
            public int seed;
        }

        static Sprite rule;

        public static Sprite ruleSprite
        {
            get
            {
                if (rule != null) return rule;
                var texture = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = "Regua", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                var pixels = new Color32[64];
                for (int i = 0; i < 64; i++) pixels[i] = new Color32(255, 255, 255, (byte)(i % 8 == 0 || i % 8 == 7 || i < 8 || i >= 56 ? 0 : 255));
                texture.SetPixels32(pixels);
                texture.Apply(false, true);
                rule = Sprite.Create(texture, new Rect(0f, 0f, 8f, 8f), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(1.5f, 1.5f, 1.5f, 1.5f));
                return rule;
            }
        }

        static Sprite mark;

        public static Sprite markSprite
        {
            get
            {
                if (mark != null) return mark;
                const int side = 128;
                var texture = new Texture2D(side, side, TextureFormat.RGBA32, true) { name = "Marca", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
                var pixels = new Color32[side * side];
                for (int i = 0; i < pixels.Length; i++)
                {
                    float x = (i % side + 0.5f) / side * 2f - 1f;
                    float y = (i / side + 0.5f) / side * 2f - 1f;
                    float reach = Mathf.Sqrt(x * x + y * y);
                    float line = Mathf.Abs(reach - 0.86f) - 0.07f;
                    if (reach < 0.86f)
                    {
                        float oval = Mathf.Sqrt(x * x / 0.16f + y * y / 0.74f);
                        line = Mathf.Min(line, Mathf.Abs(oval - 1f) * 0.42f - 0.045f);
                        line = Mathf.Min(line, Mathf.Abs(y) - 0.045f);
                        line = Mathf.Min(line, Mathf.Abs(x) - 0.045f);
                    }
                    pixels[i] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(0.5f - line * side * 0.5f) * 255f));
                }
                texture.SetPixels32(pixels);
                texture.Apply(true, true);
                mark = Sprite.Create(texture, new Rect(0f, 0f, side, side), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
                return mark;
            }
        }

        const float density = 0.45f;

        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        static readonly Dictionary<string, Task<Color32[]>> painting = new Dictionary<string, Task<Color32[]>>();
        static Task queue = Task.CompletedTask;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cache.Clear();
            painting.Clear();
            queue = Task.CompletedTask;
            rule = null;
            mark = null;
        }

        public static void Prepare(string key, Vector2 size, Recipe recipe)
        {
            if (painting.ContainsKey(key) || cache.TryGetValue(key, out Sprite sprite) && sprite != null) return;
            int width = Mathf.RoundToInt(size.x * density);
            int height = Mathf.RoundToInt(size.y * density);
            Task<Color32[]> work = queue.ContinueWith(previous => Paint(width, height, recipe), TaskScheduler.Default);
            painting[key] = work;
            queue = work;
        }

        public static Sprite Get(string key, Vector2 size, Recipe recipe)
        {
            if (cache.TryGetValue(key, out Sprite sprite) && sprite != null) return sprite;
            int width = Mathf.RoundToInt(size.x * density);
            int height = Mathf.RoundToInt(size.y * density);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = "Papel_" + key, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            bool ready = painting.TryGetValue(key, out Task<Color32[]> work) && work.Status == TaskStatus.RanToCompletion;
            texture.SetPixels32(ready ? work.Result : Paint(width, height, recipe));
            painting.Remove(key);
            texture.Apply(false, true);
            sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            sprite.name = texture.name;
            cache[key] = sprite;
            return sprite;
        }

        static Color32[] Paint(int width, int height, Recipe recipe)
        {
            if (recipe.rubbing) return Rub(width, height, recipe);
            var pixels = new Color32[width * height];
            var random = new System.Random(recipe.seed);
            float shift = recipe.seed * 13.7f;
            var drops = new Vector3[recipe.wet > 0f ? Mathf.RoundToInt(5 + recipe.wet * 9) : 0];
            for (int i = 0; i < drops.Length; i++) drops[i] = new Vector3((float)random.NextDouble() * width, (float)random.NextDouble() * height, Mathf.Lerp(7f, 34f, Mathf.Pow((float)random.NextDouble(), 2.2f)));
            var stain = new Vector3(width * Mathf.Lerp(0.62f, 0.9f, (float)random.NextDouble()), height * Mathf.Lerp(0.08f, 0.3f, (float)random.NextDouble()), width * 0.13f);
            var brown = new Color(0.46f, 0.31f, 0.14f);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float broad = Mathf.PerlinNoise(x * 0.011f + shift, y * 0.011f + 3f);
                    float mid = Mathf.PerlinNoise(x * 0.06f + shift, y * 0.05f + 9f);
                    uint hash = (uint)(x * 374761393 + y * 668265263 + recipe.seed * 974711);
                    hash = (hash ^ hash >> 13) * 1274126177u;
                    float speck = (hash >> 16 & 1023) / 1023f;
                    float light = 1f + (broad - 0.5f) * 0.075f + (mid - 0.5f) * 0.035f + (speck - 0.5f) * 0.05f * recipe.grain;
                    float edge = Mathf.Min(Mathf.Min(x, width - 1 - x), Mathf.Min(y, height - 1 - y));
                    float rag = recipe.ragged * (Mathf.PerlinNoise(x * 0.09f + shift, y * 0.09f) * 5.5f + Mathf.PerlinNoise(x * 0.35f, y * 0.35f + shift) * 2.2f);
                    float worn = Mathf.Clamp01(1f - (edge - rag) / (width * 0.17f));
                    float aged = recipe.age * (worn * worn * 0.42f + Mathf.Max(0f, broad - 0.58f) * 0.9f);
                    if (recipe.folds > 0f)
                    {
                        light += Crease(y - height * 0.335f + (mid - 0.5f) * 2f, recipe.folds) + Crease(y - height * 0.668f + (mid - 0.5f) * 2f, recipe.folds);
                        if (recipe.folds > 0.8f) light += Crease(x - width * 0.5f + (mid - 0.5f) * 2f, recipe.folds);
                    }
                    if (recipe.age > 0.55f)
                    {
                        float ring = Mathf.Sqrt((x - stain.x) * (x - stain.x) + (y - stain.y) * (y - stain.y)) + (mid - 0.5f) * 5f;
                        aged += Mathf.Clamp01(1f - Mathf.Abs(ring - stain.z) / 2.6f) * 0.34f * Mathf.Clamp01(broad * 2f) + (ring < stain.z ? 0.05f : 0f);
                    }
                    for (int d = 0; d < drops.Length; d++)
                    {
                        float dx = x - drops[d].x;
                        float dy = y - drops[d].y;
                        float reach = drops[d].z * (0.9f + mid * 0.25f);
                        float distance = dx * dx + dy * dy;
                        if (distance > (reach + 3f) * (reach + 3f)) continue;
                        distance = Mathf.Sqrt(distance);
                        light -= distance < reach ? 0.06f * recipe.wet : 0f;
                        light -= Mathf.Clamp01(1f - Mathf.Abs(distance - reach) / 2.2f) * 0.13f * recipe.wet;
                    }
                    Color tone = Color.Lerp(recipe.tone * light, brown, Mathf.Clamp01(aged) * 0.6f);
                    tone.a = Mathf.Clamp01(edge - rag + 0.8f);
                    pixels[y * width + x] = tone;
                }
            }
            return pixels;
        }

        static Color32[] Rub(int width, int height, Recipe recipe)
        {
            var pixels = new Color32[width * height];
            float shift = recipe.seed * 13.7f;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float along = x * 0.93f + y * 0.37f;
                    float across = y * 0.93f - x * 0.37f;
                    float stroke = Mathf.PerlinNoise(along * 0.018f + shift, across * 0.33f + 40f);
                    float broad = Mathf.PerlinNoise(x * 0.016f + shift, y * 0.016f + 7f);
                    float frame = Mathf.Abs(Mathf.Min(Mathf.Min(x, width - 1 - x), Mathf.Min(y, height - 1 - y)) - 25f - (broad - 0.5f) * 2f);
                    float crack = 9f;
                    for (int k = 0; k < 3; k++)
                    {
                        float reached = Mathf.PerlinNoise(k * 7.3f + shift, 2f) * width * 0.8f + width * 0.12f;
                        bool inside = k % 2 == 0 ? x < reached : x > width - reached;
                        float line = height * (0.2f + k * 0.29f) + (Mathf.PerlinNoise(x * 0.045f + k * 31f, shift) - 0.5f) * 46f + (Mathf.PerlinNoise(x * 0.3f, k * 5f) - 0.5f) * 7f;
                        if (inside) crack = Mathf.Min(crack, Mathf.Abs(y - line));
                    }
                    float pit = Mathf.PerlinNoise(x * 0.31f + shift, y * 0.31f + 5f);
                    uint hash = (uint)(x * 374761393 + y * 668265263 + recipe.seed * 974711);
                    hash = (hash ^ hash >> 13) * 1274126177u;
                    float speck = (hash >> 16 & 1023) / 1023f;
                    float edge = Mathf.Min(Mathf.Min(x, width - 1 - x), Mathf.Min(y, height - 1 - y));
                    float reach = Mathf.Clamp01((edge - 1f - stroke * 15f) / 7f);
                    float cover = 0.86f + (stroke - 0.5f) * 0.34f + (broad - 0.5f) * 0.3f + (speck - 0.5f) * 0.2f;
                    if (pit > 0.76f) cover -= (pit - 0.76f) * 2.6f;
                    if (crack < 1.3f) cover -= (1f - crack / 1.3f) * 0.5f;
                    if (frame < 1.5f) cover -= (1f - frame / 1.5f) * 0.6f;
                    Color tone = recipe.tone * (0.9f + broad * 0.25f + (speck - 0.5f) * 0.14f);
                    tone.a = Mathf.Clamp01(cover) * reach;
                    pixels[y * width + x] = tone;
                }
            }
            return pixels;
        }

        static float Crease(float distance, float strength)
        {
            float near = Mathf.Abs(distance);
            if (near > 9f) return 0f;
            return near < 1.1f ? -0.13f * strength : (distance > 0f ? 0.05f : -0.045f) * strength * (1f - near / 9f);
        }
    }
}
