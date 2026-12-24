using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MenuTitle : MaskableGraphic
    {
        const int cap = 176;
        const int pad = 10;
        const float stroke = 0.215f;
        const float soft = 0.045f;
        const float sunk = 0.085f;
        const int columns = 72;
        const int ripples = 8;
        const float frameGap = 0.033f;

        static readonly float[] widths = { 0.215f, 0.56f, 0.72f, 0.86f, 0.74f, 1.02f };
        static readonly float[] gaps = { 0.17f, 0.13f, 0.12f, 0.13f, 0.14f, 0f };
        static readonly Color shade = new Color(0.02f, 0.05f, 0.08f, 0.42f);
        static Texture2D lettering;
        static float ratio;

        float drawnAt = -1f;

        public static float WidthFor(float height)
        {
            Prepare();
            return height * ratio;
        }

        public override Texture mainTexture
        {
            get
            {
                Prepare();
                return lettering;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lettering = null;
            ratio = 0f;
        }

        void Update()
        {
            if (Time.unscaledTime - drawnAt < frameGap) return;
            drawnAt = Time.unscaledTime;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            Rect area = rectTransform.rect;
            float now = Time.unscaledTime;
            float size = area.height;
            Body(helper, area, now, new Vector2(size * 0.022f, -size * 0.03f), Fade(shade, color.a));
            Body(helper, area, now, Vector2.zero, color);
            float edgeX = (float)pad / lettering.width;
            for (int i = 0; i < ripples; i++)
            {
                float depth = (i + 0.35f) / ripples;
                float thick = size * Mathf.Lerp(0.03f, 0.012f, depth);
                float below = size * (0.03f + 0.34f * depth);
                float strength = Mathf.Lerp(0.5f, 0.05f, depth) * (0.82f + 0.18f * Mathf.Sin(now * 1.3f + i * 2.1f));
                float slip = Mathf.Sin(now * 0.8f + i * 1.45f) * size * (0.012f + 0.03f * depth);
                float mirrored = Row(sunk + below / size * 1.5f);
                float reach = thick / size * 0.8f * cap / lettering.height;
                Color tone = Fade(color, strength);
                float top = area.yMin + size * sunk - below;
                Quad(helper, new Vector2(area.xMin + slip, top - thick), new Vector2(area.xMax + slip, top), new Vector2(edgeX, mirrored + reach), new Vector2(1f - edgeX, mirrored), tone, tone);
            }
            Shoreline(helper, area, now, size);
        }

        static float Row(float height) => (pad + height * cap) / lettering.height;

        static float Wave(float x, float now) => sunk + 0.011f * Mathf.Sin(x * 9f + now * 1.1f) + 0.007f * Mathf.Sin(x * 21f - now * 1.7f);

        static Color Fade(Color tone, float share) => new Color(tone.r, tone.g, tone.b, tone.a * share);

        void Body(VertexHelper helper, Rect area, float now, Vector2 shift, Color tone)
        {
            float edgeX = (float)pad / lettering.width;
            int start = helper.currentVertCount;
            for (int i = 0; i <= columns; i++)
            {
                float t = (float)i / columns;
                float x = Mathf.Lerp(area.xMin, area.xMax, t) + shift.x;
                float u = Mathf.Lerp(edgeX, 1f - edgeX, t);
                float low = Wave(t * ratio, now);
                helper.AddVert(new Vector3(x, area.yMin + area.height * low + shift.y), tone, new Vector2(u, Row(low)));
                helper.AddVert(new Vector3(x, area.yMax + shift.y + area.height * 0.03f), tone, new Vector2(u, Row(1.03f)));
                if (i == 0) continue;
                int k = start + i * 2;
                helper.AddTriangle(k - 2, k - 1, k + 1);
                helper.AddTriangle(k - 2, k + 1, k);
            }
        }

        void Shoreline(VertexHelper helper, Rect area, float now, float size)
        {
            float solidU = (pad + widths[0] * cap * 0.5f) / lettering.width;
            var solid = new Vector2(solidU, Row(0.5f));
            float over = size * 0.42f;
            int start = helper.currentVertCount;
            for (int i = 0; i <= columns; i++)
            {
                float t = (float)i / columns;
                float x = Mathf.Lerp(area.xMin - over * 0.3f, area.xMax + over, t);
                float y = area.yMin + size * Wave((x - area.xMin) / size, now);
                float ends = Mathf.SmoothStep(0f, 1f, Mathf.Min(t / 0.05f, (1f - t) / 0.16f));
                float gleam = 0.62f + 0.38f * Mathf.Sin(t * 23f + now * 0.7f) * Mathf.Sin(t * 9f - now * 0.5f);
                Color tone = Fade(color, ends * gleam * 0.8f);
                float half = size * 0.0085f;
                helper.AddVert(new Vector3(x, y - half), tone, solid);
                helper.AddVert(new Vector3(x, y + half), tone, solid);
                if (i == 0) continue;
                int k = start + i * 2;
                helper.AddTriangle(k - 2, k - 1, k + 1);
                helper.AddTriangle(k - 2, k + 1, k);
            }
        }

        static void Quad(VertexHelper helper, Vector2 low, Vector2 high, Vector2 lowUv, Vector2 highUv, Color bottom, Color top)
        {
            int start = helper.currentVertCount;
            helper.AddVert(new Vector3(low.x, low.y), bottom, lowUv);
            helper.AddVert(new Vector3(low.x, high.y), top, new Vector2(lowUv.x, highUv.y));
            helper.AddVert(new Vector3(high.x, high.y), top, highUv);
            helper.AddVert(new Vector3(high.x, low.y), bottom, new Vector2(highUv.x, lowUv.y));
            helper.AddTriangle(start, start + 1, start + 2);
            helper.AddTriangle(start, start + 2, start + 3);
        }

        static void Prepare()
        {
            if (lettering != null) return;
            ratio = 0f;
            for (int i = 0; i < widths.Length; i++) ratio += widths[i] + gaps[i];
            int wide = Mathf.CeilToInt(ratio * cap) + pad * 2;
            int tall = cap + pad * 2;
            var pixels = new Color32[wide * tall];
            float left = 0f;
            for (int letter = 0; letter < widths.Length; letter++)
            {
                int from = Mathf.Max(0, pad + Mathf.FloorToInt(left * cap) - 3);
                int to = Mathf.Min(wide, pad + Mathf.CeilToInt((left + widths[letter]) * cap) + 3);
                for (int y = 0; y < tall; y++)
                {
                    float py = (y + 0.5f - pad) / cap;
                    for (int x = from; x < to; x++)
                    {
                        float distance = Letter(letter, (x + 0.5f - pad) / cap - left, py);
                        if (distance > 0.02f) continue;
                        pixels[y * wide + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(0.5f - distance * cap) * 255f));
                    }
                }
                left += widths[letter] + gaps[letter];
            }
            for (int i = 0; i < pixels.Length; i++) if (pixels[i].a == 0) pixels[i] = new Color32(255, 255, 255, 0);
            lettering = new Texture2D(wide, tall, TextureFormat.RGBA32, true) { name = "MenuLetreiro", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            lettering.SetPixels32(pixels);
            lettering.Apply(true, true);
        }

        static float Letter(int letter, float x, float y)
        {
            float wide = widths[letter];
            switch (letter)
            {
                case 0: return Block(x, y, 0f, 0f, stroke, 1f);
                case 1: return Mathf.Min(Block(x, y, 0f, 0f, stroke, 1f), Block(x, y, 0f, 0f, wide, sunk + stroke * 0.88f));
                case 2: return Mathf.Min(Mathf.Min(Block(x, y, 0f, 0f, stroke, 1f), Block(x, y, wide - stroke, 0f, wide, 1f)), Block(x, y, 0.05f, 0.4f, wide - 0.05f, 0.4f + stroke * 0.88f));
                case 3:
                {
                    float mirrored = Mathf.Abs(x - wide * 0.5f);
                    float slope = wide * 0.5f - 0.12f;
                    float lean = (mirrored - 0.0125f - (1f - y) * slope) / Mathf.Sqrt(1f + slope * slope);
                    float leg = Corner(Mathf.Abs(lean) - stroke * 0.5f, Mathf.Abs(y - 0.5f) - 0.5f);
                    float bar = Mathf.Max(Mathf.Abs(y - 0.31f) - stroke * 0.4f, mirrored - (1f - y) * slope);
                    return Mathf.Min(leg, bar);
                }
                case 4:
                {
                    float round = 0.44f;
                    float qx = x - (wide - round);
                    float qy = Mathf.Abs(y - 0.5f) - (0.5f - round);
                    float outer = qx > 0f && qy > 0f ? Mathf.Sqrt(qx * qx + qy * qy) - round : Mathf.Max(qx, qy) - round;
                    float shell = Mathf.Abs(outer + stroke * 0.5f) - stroke * 0.5f;
                    shell = Corner(shell, -x);
                    return Mathf.Min(shell, Block(x, y, 0f, 0f, stroke, 1f));
                }
                default:
                {
                    float dx = x - wide * 0.5f;
                    float dy = (y - 0.5f) * 1.02f;
                    float ring = Mathf.Abs(Mathf.Sqrt(dx * dx + dy * dy) - 0.5f + stroke * 0.44f) - stroke * 0.44f;
                    return Mathf.Min(ring, Islet(dx, y - 0.5f));
                }
            }
        }

        static float Block(float x, float y, float left, float low, float right, float high) => Corner(Mathf.Abs(x - (left + right) * 0.5f) - (right - left) * 0.5f, Mathf.Abs(y - (low + high) * 0.5f) - (high - low) * 0.5f);

        static float Corner(float a, float b)
        {
            a += soft;
            b += soft;
            float outside = Mathf.Sqrt(Mathf.Max(a, 0f) * Mathf.Max(a, 0f) + Mathf.Max(b, 0f) * Mathf.Max(b, 0f));
            return outside + Mathf.Min(Mathf.Max(a, b), 0f) - soft;
        }

        static float Islet(float x, float y)
        {
            float mound = Mathf.Max((Mathf.Sqrt(x * x / (0.21f * 0.21f) + (y + 0.17f) * (y + 0.17f) / (0.075f * 0.075f)) - 1f) * 0.06f, -0.165f - y);
            float palm = Mathf.Min(Stem(x, y, 0.02f, -0.12f, 0f, 0.01f, 0.019f, 0.015f), Stem(x, y, 0f, 0.01f, 0.03f, 0.1f, 0.015f, 0.012f));
            palm = Mathf.Min(palm, Mathf.Min(Stem(x, y, 0.03f, 0.105f, -0.045f, 0.135f, 0.019f, 0.014f), Stem(x, y, -0.045f, 0.135f, -0.105f, 0.085f, 0.014f, 0.006f)));
            palm = Mathf.Min(palm, Mathf.Min(Stem(x, y, 0.03f, 0.105f, 0.1f, 0.13f, 0.019f, 0.014f), Stem(x, y, 0.1f, 0.13f, 0.15f, 0.075f, 0.014f, 0.006f)));
            palm = Mathf.Min(palm, Mathf.Min(Stem(x, y, 0.03f, 0.105f, -0.03f, 0.05f, 0.018f, 0.006f), Stem(x, y, 0.03f, 0.105f, 0.085f, 0.04f, 0.018f, 0.006f)));
            return Mathf.Min(mound, Mathf.Min(palm, Stem(x, y, 0.03f, 0.105f, 0.045f, 0.185f, 0.017f, 0.006f)));
        }

        static float Stem(float x, float y, float ax, float ay, float bx, float by, float thickA, float thickB)
        {
            float dx = bx - ax;
            float dy = by - ay;
            float t = Mathf.Clamp01(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy));
            float ox = x - ax - dx * t;
            float oy = y - ay - dy * t;
            return Mathf.Sqrt(ox * ox + oy * oy) - Mathf.Lerp(thickA, thickB, t);
        }
    }
}
