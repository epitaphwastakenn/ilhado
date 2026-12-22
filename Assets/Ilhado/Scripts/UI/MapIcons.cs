using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class MapIcons
    {
        const int size = 64;
        const int samples = 4;
        const int frameSize = 256;

        static Sprite circle;
        static Sprite ring;
        static Sprite arrow;
        static Sprite diamond;
        static Sprite frame;
        static Sprite reach;

        public static Sprite circleSprite
        {
            get
            {
                if (circle == null) circle = Build("MapaCirculo", 0);
                return circle;
            }
        }

        public static Sprite ringSprite
        {
            get
            {
                if (ring == null) ring = Build("MapaAnel", 1);
                return ring;
            }
        }

        public static Sprite arrowSprite
        {
            get
            {
                if (arrow == null) arrow = Build("MapaSeta", 2);
                return arrow;
            }
        }

        public static Sprite diamondSprite
        {
            get
            {
                if (diamond == null) diamond = Build("MapaLosango", 3);
                return diamond;
            }
        }

        public static Sprite frameSprite
        {
            get
            {
                if (frame == null) frame = Build("MapaMoldura", 4, frameSize);
                return frame;
            }
        }

        public static Sprite reachSprite
        {
            get
            {
                if (reach == null) reach = BuildReach();
                return reach;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            circle = null;
            ring = null;
            arrow = null;
            diamond = null;
            frame = null;
            reach = null;
        }

        static Sprite BuildReach()
        {
            var texture = new Texture2D(frameSize, frameSize, TextureFormat.RGBA32, false) { name = "MapaAlcance", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[frameSize * frameSize];
            float half = frameSize * 0.5f;
            float outer = half - 2f;
            for (int i = 0; i < pixels.Length; i++)
            {
                float distance = new Vector2(i % frameSize + 0.5f - half, i / frameSize + 0.5f - half).magnitude;
                float inside = Mathf.Clamp01(outer - distance);
                float rim = Mathf.Clamp01(distance - outer + 6f);
                pixels[i] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255f * inside * Mathf.Lerp(0.18f, 1f, rim)));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, frameSize, frameSize), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        static Sprite Build(string name, int shape, int size = MapIcons.size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = name;
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color32[size * size];
            float half = size * 0.5f;
            float step = 1f / samples;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int hits = 0;
                    for (int sy = 0; sy < samples; sy++)
                    {
                        for (int sx = 0; sx < samples; sx++)
                        {
                            float px = x + (sx + 0.5f) * step - half;
                            float py = y + (sy + 0.5f) * step - half;
                            if (Inside(shape, px, py, half)) hits++;
                        }
                    }
                    byte alpha = (byte)Mathf.RoundToInt(255f * hits / (samples * samples));
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        static bool Inside(int shape, float x, float y, float half)
        {
            float radius = half - 2f;
            float distance = Mathf.Sqrt(x * x + y * y);
            switch (shape)
            {
                case 0:
                    return distance <= radius;
                case 1:
                    return distance <= radius && distance >= radius - 7f;
                case 2:
                    var tip = new Vector2(0f, radius);
                    var left = new Vector2(-radius * 0.72f, -radius * 0.82f);
                    var notch = new Vector2(0f, -radius * 0.36f);
                    var right = new Vector2(radius * 0.72f, -radius * 0.82f);
                    var point = new Vector2(x, y);
                    return InTriangle(point, tip, left, notch) || InTriangle(point, tip, notch, right);
                case 4:
                    return distance <= radius && distance >= radius - 11f;
                default:
                    return Mathf.Abs(x) + Mathf.Abs(y) <= radius;
            }
        }

        static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Cross(p, a, b);
            float d2 = Cross(p, b, c);
            float d3 = Cross(p, c, a);
            bool negative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool positive = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(negative && positive);
        }

        static float Cross(Vector2 p, Vector2 a, Vector2 b) => (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
    }
}
