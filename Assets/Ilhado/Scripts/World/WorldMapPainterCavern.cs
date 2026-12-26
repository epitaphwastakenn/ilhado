using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public static partial class WorldMapPainter
    {
        static readonly Color solidRock = new Color(0.075f, 0.095f, 0.135f);
        static readonly Color32 streamColor = new Color32(96, 206, 232, 255);
        static readonly Color32 streamEdge = new Color32(24, 78, 112, 255);
        static readonly Color32 draftColor = new Color32(150, 250, 238, 255);
        static readonly Color32 draftEdge = new Color32(18, 74, 92, 255);
        static readonly Color32 pillarColor = new Color32(66, 78, 98, 255);
        static readonly Color32 pillarEdge = new Color32(18, 22, 32, 255);
        static readonly Color32 deckColor = new Color32(150, 162, 178, 255);

        static void DrawCavern(TerrainGenerator terrain, Color32[] pixels, int size, float half, float pixel)
        {
            TerrainShape shape = terrain.shape;
            Parallel.For(0, size, y =>
            {
                float z = -half + (y + 0.5f) * pixel;
                for (int x = 0; x < size; x++)
                {
                    float wx = -half + (x + 0.5f) * pixel;
                    int index = y * size + x;
                    Color color = pixels[index];
                    float radius = Mathf.Sqrt(wx * wx + z * z);
                    float inside = 1f - TerrainShape.SmoothStep01((radius - 596f) / 34f);
                    if (terrain.GetHeight(wx, z) > terrain.seaLevel + 0.1f)
                    {
                        color = Color.Lerp(color, new Color(0.46f, 0.3f, 0.62f), shape.GeodeAt(wx, z) * 0.34f);
                        color = Color.Lerp(color, new Color(0.2f, 0.52f, 0.36f), shape.FungusAt(wx, z) * 0.36f);
                        color = Color.Lerp(color, new Color(0.42f, 0.12f, 0.16f), shape.NadirAt(wx, z) * 0.44f);
                    }
                    Color rock = solidRock * ((x + y) % 14 < 2 ? 1.5f : 1f) * (radius > 634f ? 0.8f : 1f);
                    color = Color.Lerp(rock, color, inside);
                    color.a = 1f;
                    pixels[index] = color;
                }
            });
            foreach (Vector2[] line in shape.cavernStreams) DrawPath(line, terrain, pixels, size, half, pixel);
            IReadOnlyList<Vector4> pillars = terrain.cavernPillars;
            for (int i = 0; i < pillars.Count; i++) DrawDisc(new Vector2(pillars[i].x, pillars[i].z), pillars[i].w * 1.15f, pillarColor, pillarEdge, pixels, size, half, pixel);
            IReadOnlyList<Vector4> arches = terrain.cavernArches;
            for (int i = 0; i < arches.Count; i++)
            {
                if (arches[i].w >= 0f) continue;
                var center = new Vector2(arches[i].x, arches[i].z);
                Vector2 way = Across(shape.cavernChasm, center) * -arches[i].w;
                for (float t = -1f; t <= 1f; t += 0.02f) DrawDisc(center + way * t, 4.2f, deckColor, deckColor, pixels, size, half, pixel);
            }
            IReadOnlyList<CavernCascade> falls = terrain.cavernFalls;
            for (int i = 0; i < falls.Count; i++) DrawDisc(new Vector2(falls[i].foot.x, falls[i].foot.z), 8f, new Color32(232, 250, 255, 255), streamEdge, pixels, size, half, pixel);
            IReadOnlyList<CavernDraft> drafts = shape.cavernDrafts;
            for (int i = 0; i < drafts.Count; i++)
            {
                Vector2 center = drafts[i].center;
                DrawDisc(center, Mathf.Max(9f, pixel * 7f), draftEdge, draftColor, pixels, size, half, pixel);
                float arm = Mathf.Max(5f, pixel * 4f);
                for (float t = 0f; t <= 1f; t += 0.1f)
                {
                    DrawDisc(center + new Vector2(-arm * (1f - t), arm * (t - 0.45f)), pixel * 0.9f, draftColor, draftColor, pixels, size, half, pixel);
                    DrawDisc(center + new Vector2(arm * (1f - t), arm * (t - 0.45f)), pixel * 0.9f, draftColor, draftColor, pixels, size, half, pixel);
                }
            }
        }

        static Vector2 Across(Vector2[] line, Vector2 center)
        {
            int near = 0;
            for (int i = 1; i < line.Length; i++) if ((line[i] - center).sqrMagnitude < (line[near] - center).sqrMagnitude) near = i;
            Vector2 way = (line[Mathf.Min(line.Length - 1, near + 1)] - line[Mathf.Max(0, near - 1)]).normalized;
            return new Vector2(-way.y, way.x);
        }

        static void DrawPath(Vector2[] line, TerrainGenerator terrain, Color32[] pixels, int size, float half, float pixel)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                float width = pass == 0 ? Mathf.Max(3.6f, pixel * 1.9f) : Mathf.Max(2.3f, pixel * 1.1f);
                for (int i = 0; i + 1 < line.Length; i++)
                {
                    float length = Vector2.Distance(line[i], line[i + 1]);
                    for (float s = 0f; s < length; s += pixel * 0.7f)
                    {
                        Vector2 spot = Vector2.Lerp(line[i], line[i + 1], s / length);
                        if (spot.sqrMagnitude > 600f * 600f || terrain.GetHeight(spot.x, spot.y) < terrain.seaLevel - 0.4f) continue;
                        Color32 color = pass == 0 ? streamEdge : streamColor;
                        DrawDisc(spot, width, color, color, pixels, size, half, pixel);
                    }
                }
            }
        }

        static void DrawDisc(Vector2 center, float radius, Color32 fill, Color32 rim, Color32[] pixels, int size, float half, float pixel)
        {
            int minX = Mathf.Clamp(Mathf.FloorToInt((center.x - radius + half) / pixel), 0, size - 1);
            int maxX = Mathf.Clamp(Mathf.CeilToInt((center.x + radius + half) / pixel), 0, size - 1);
            int minY = Mathf.Clamp(Mathf.FloorToInt((center.y - radius + half) / pixel), 0, size - 1);
            int maxY = Mathf.Clamp(Mathf.CeilToInt((center.y + radius + half) / pixel), 0, size - 1);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = -half + (x + 0.5f) * pixel - center.x;
                    float dy = -half + (y + 0.5f) * pixel - center.y;
                    float away = Mathf.Sqrt(dx * dx + dy * dy);
                    if (away > radius) continue;
                    pixels[y * size + x] = away > radius - pixel * 1.3f ? rim : fill;
                }
            }
        }
    }
}
