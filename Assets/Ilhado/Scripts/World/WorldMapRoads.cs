using UnityEngine;

namespace Ilhado
{
    public static partial class WorldMapPainter
    {
        static void DrawNetwork(RoadNetwork network, Color32[] pixels, int size, float half, float pixel)
        {
            var tracks = new float[pixels.Length];
            var streets = new float[pixels.Length];
            var highways = new float[pixels.Length];
            for (int i = 0; i < pixels.Length; i++) tracks[i] = streets[i] = highways[i] = float.MaxValue;
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                bool major = line.kind == RoadClass.Highway;
                float[] field = major ? highways : line.kind == RoadClass.Street ? streets : tracks;
                float width = Mathf.Max(line.width * 0.5f, pixel * (major ? 2.3f : line.kind == RoadClass.Street ? 1.6f : 1f));
                for (int k = 0; k + 1 < line.points.Length; k++) Measure(field, line.points[k], line.points[k + 1], width, size, half, pixel);
            }
            for (int i = 0; i < network.caps.Count; i++)
            {
                RoadCap cap = network.caps[i];
                if (cap.radius > 0f) Measure(streets, cap.point, cap.point, cap.radius, size, half, pixel);
            }
            var casing = new Color32(66, 50, 38, 255);
            var dirt = network.biome == Biome.Tundra ? new Color32(150, 128, 108, 255) : network.biome == Biome.Desert ? new Color32(150, 92, 56, 255) : network.biome == Biome.Cavern ? new Color32(158, 154, 146, 255) : new Color32(174, 124, 78, 255);
            var paved = new Color32(236, 226, 204, 255);
            var main = new Color32(250, 212, 122, 255);
            for (int i = 0; i < pixels.Length; i++)
            {
                float joined = Mathf.Min(streets[i], highways[i]);
                Stroke(pixels, i, tracks[i], 0.9f, 0.5f, pixel, casing);
                Stroke(pixels, i, tracks[i], 0f, 1f, pixel, dirt);
                Stroke(pixels, i, joined, 1.5f, 0.92f, pixel, casing);
                Stroke(pixels, i, streets[i], 0f, 1f, pixel, paved);
                Stroke(pixels, i, highways[i], 0f, 1f, pixel, main);
            }
        }

        static void Measure(float[] field, Vector2 from, Vector2 to, float width, int size, float half, float pixel)
        {
            float reach = width + pixel * 3f;
            Vector2 segment = to - from;
            float lengthSquared = Mathf.Max(0.0001f, segment.sqrMagnitude);
            int minX = Mathf.Clamp(Mathf.FloorToInt((Mathf.Min(from.x, to.x) - reach + half) / pixel), 0, size - 1);
            int maxX = Mathf.Clamp(Mathf.CeilToInt((Mathf.Max(from.x, to.x) + reach + half) / pixel), 0, size - 1);
            int minY = Mathf.Clamp(Mathf.FloorToInt((Mathf.Min(from.y, to.y) - reach + half) / pixel), 0, size - 1);
            int maxY = Mathf.Clamp(Mathf.CeilToInt((Mathf.Max(from.y, to.y) + reach + half) / pixel), 0, size - 1);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    var point = new Vector2(-half + (x + 0.5f) * pixel, -half + (y + 0.5f) * pixel);
                    float t = Mathf.Clamp01(Vector2.Dot(point - from, segment) / lengthSquared);
                    float distance = Vector2.Distance(point, from + segment * t) - width;
                    int index = y * size + x;
                    if (distance < field[index]) field[index] = distance;
                }
            }
        }

        static void Stroke(Color32[] pixels, int index, float distance, float grow, float strength, float pixel, Color32 color)
        {
            float cover = Mathf.Clamp01(0.5f + grow - distance / pixel) * strength;
            if (cover > 0f) pixels[index] = Color32.Lerp(pixels[index], color, cover);
        }
    }
}
