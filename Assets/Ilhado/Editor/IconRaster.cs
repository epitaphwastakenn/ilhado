using UnityEngine;

namespace Ilhado.EditorTools
{
    public struct IconRequest
    {
        public Vector3 viewEuler;
        public int width;
        public int height;
        public int supersample;
        public float padding;
        public bool lit;
        public float emission;
    }

    public static class IconRaster
    {
        static readonly Vector3 keyLight = new Vector3(-0.5f, 0.78f, -0.6f).normalized;
        static readonly Vector3 fillLight = new Vector3(0.8f, 0.2f, -0.35f).normalized;
        static readonly Vector3 rimLight = new Vector3(0.25f, 0.55f, 0.85f).normalized;
        static readonly Color keyColor = new Color(1f, 0.96f, 0.88f, 1f);
        static readonly Color fillColor = new Color(0.78f, 0.86f, 1f, 1f);

        class Target
        {
            public int width;
            public int height;
            public float[] depth;
            public Color[] color;
        }

        public static Color PaletteColor(Vector2 uv)
        {
            int column = Mathf.Clamp(Mathf.FloorToInt(uv.x * Palette.columns), 0, Palette.columns - 1);
            int row = Mathf.Clamp(Mathf.FloorToInt((1f - uv.y) * Palette.rows), 0, Palette.rows - 1);
            int index = row * Palette.columns + column;
            return index < Palette.count ? (Color)Palette.ColorOf((Swatch)index) : new Color(1f, 0f, 1f, 1f);
        }

        public static Color32[] Render(Vector3[] vertices, int[] triangles, Color[] triangleColors, IconRequest request)
        {
            int width = Mathf.Max(1, request.width);
            int height = Mathf.Max(1, request.height);
            var output = new Color32[width * height];
            if (vertices == null || triangles == null || vertices.Length == 0 || triangles.Length < 3) return output;
            int ss = Mathf.Max(1, request.supersample);
            var target = new Target { width = width * ss, height = height * ss };
            target.depth = new float[target.width * target.height];
            target.color = new Color[target.width * target.height];
            for (int i = 0; i < target.depth.Length; i++) target.depth[i] = float.MaxValue;
            Vector3[] view = ToView(vertices, request.viewEuler, out Rect bounds);
            float padding = Mathf.Clamp(request.padding, 0f, 0.45f);
            float scale = Mathf.Min(target.width * (1f - 2f * padding) / Mathf.Max(0.0001f, bounds.width), target.height * (1f - 2f * padding) / Mathf.Max(0.0001f, bounds.height));
            var screen = new Vector3[view.Length];
            for (int i = 0; i < view.Length; i++) screen[i] = new Vector3((view[i].x - bounds.center.x) * scale + target.width * 0.5f, (view[i].y - bounds.center.y) * scale + target.height * 0.5f, view[i].z);
            int triangleCount = triangles.Length / 3;
            for (int t = 0; t < triangleCount; t++)
            {
                int ia = triangles[t * 3];
                int ib = triangles[t * 3 + 1];
                int ic = triangles[t * 3 + 2];
                Vector3 normal = Vector3.Cross(view[ib] - view[ia], view[ic] - view[ia]);
                if (normal.sqrMagnitude < 1e-16f) continue;
                normal.Normalize();
                if (normal.z > 0f) normal = -normal;
                Color baseColor = triangleColors != null && t < triangleColors.Length ? triangleColors[t] : Color.white;
                Color shaded = request.lit ? Shade(baseColor, normal) : baseColor;
                if (request.emission > 0f) shaded = Color.Lerp(shaded, baseColor * 1.15f, request.emission);
                Fill(screen[ia], screen[ib], screen[ic], shaded, target);
            }
            Resolve(target, ss, width, height, output);
            return output;
        }

        static Vector3[] ToView(Vector3[] vertices, Vector3 viewEuler, out Rect bounds)
        {
            Quaternion inverse = Quaternion.Inverse(Quaternion.Euler(viewEuler));
            var view = new Vector3[vertices.Length];
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float minY = float.MaxValue;
            float maxY = float.MinValue;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 p = inverse * vertices[i];
                view[i] = p;
                minX = Mathf.Min(minX, p.x);
                maxX = Mathf.Max(maxX, p.x);
                minY = Mathf.Min(minY, p.y);
                maxY = Mathf.Max(maxY, p.y);
            }
            bounds = new Rect(minX, minY, maxX - minX, maxY - minY);
            return view;
        }

        static void Resolve(Target target, int ss, int width, int height, Color32[] output)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float r = 0f;
                    float g = 0f;
                    float b = 0f;
                    int covered = 0;
                    for (int sy = 0; sy < ss; sy++)
                    {
                        int row = (y * ss + sy) * target.width;
                        for (int sx = 0; sx < ss; sx++)
                        {
                            int index = row + x * ss + sx;
                            if (target.depth[index] == float.MaxValue) continue;
                            Color c = target.color[index];
                            r += c.r;
                            g += c.g;
                            b += c.b;
                            covered++;
                        }
                    }
                    if (covered == 0) continue;
                    float inverse = 1f / covered;
                    output[y * width + x] = new Color(r * inverse, g * inverse, b * inverse, covered / (float)(ss * ss));
                }
            }
        }

        static Color Shade(Color baseColor, Vector3 normal)
        {
            float key = Mathf.Max(0f, Vector3.Dot(normal, keyLight));
            float fill = Mathf.Max(0f, Vector3.Dot(normal, fillLight));
            float rim = Mathf.Max(0f, Vector3.Dot(normal, rimLight));
            float sky = normal.y * 0.5f + 0.5f;
            float ambient = 0.34f + 0.16f * sky;
            Color light = new Color(ambient, ambient, ambient, 1f) + keyColor * (0.6f * key) + fillColor * (0.24f * fill);
            float glint = 0.1f * rim;
            return new Color(Mathf.Clamp01(baseColor.r * light.r + glint), Mathf.Clamp01(baseColor.g * light.g + glint), Mathf.Clamp01(baseColor.b * light.b + glint), 1f);
        }

        static void Fill(Vector3 a, Vector3 b, Vector3 c, Color shade, Target target)
        {
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (Mathf.Abs(area) < 1e-8f) return;
            if (area < 0f)
            {
                Vector3 swap = b;
                b = c;
                c = swap;
                area = -area;
            }
            int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))));
            int maxX = Mathf.Min(target.width - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
            int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))));
            int maxY = Mathf.Min(target.height - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
            float inverseArea = 1f / area;
            for (int y = minY; y <= maxY; y++)
            {
                float py = y + 0.5f;
                for (int x = minX; x <= maxX; x++)
                {
                    float px = x + 0.5f;
                    float w0 = (c.x - b.x) * (py - b.y) - (c.y - b.y) * (px - b.x);
                    float w1 = (a.x - c.x) * (py - c.y) - (a.y - c.y) * (px - c.x);
                    float w2 = (b.x - a.x) * (py - a.y) - (b.y - a.y) * (px - a.x);
                    if (w0 < 0f || w1 < 0f || w2 < 0f) continue;
                    float z = (w0 * a.z + w1 * b.z + w2 * c.z) * inverseArea;
                    int index = y * target.width + x;
                    if (z >= target.depth[index]) continue;
                    target.depth[index] = z;
                    target.color[index] = shade;
                }
            }
        }
    }
}
