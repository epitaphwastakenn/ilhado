using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public static partial class WorldMapPainter
    {
        const float minorContour = 10f;
        const float majorContour = 50f;
        const float reliefScale = 1.5f;

        public static Texture2D Paint(TerrainGenerator terrain, int resolution, bool readable = true)
        {
            int size = Mathf.Clamp(resolution, 64, 2048);
            Color32[] pixels = Pixels(terrain, size, Game.pois != null ? Game.pois.roadNetwork : null, Game.pois != null ? Game.pois.mapMarks : null);
            return Upload(pixels, size, readable);
        }

        public static Texture2D Upload(Color32[] pixels, int size, bool readable)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "MapaMundo", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            texture.SetPixels32(pixels);
            texture.Apply(false, !readable);
            return texture;
        }

        public static Color32[] Pixels(TerrainGenerator terrain, int size, RoadNetwork network, IReadOnlyList<PoiMapMark> marks)
        {
            var pixels = new Color32[size * size];
            var heights = new float[size * size];
            float world = terrain.mapWorldSize;
            float half = world * 0.5f;
            float pixel = world / size;
            float sea = terrain.seaLevel;
            Parallel.For(0, size, y =>
            {
                float z = -half + (y + 0.5f) * pixel;
                for (int x = 0; x < size; x++) heights[y * size + x] = terrain.SurfaceHeight(-half + (x + 0.5f) * pixel, z);
            });
            MapDefinition map = terrain.map;
            DayNightColors colors = map != null && map.colors != null ? map.colors : new DayNightColors();
            Color shallow = colors.mapShallow;
            Color deep = colors.mapDeep;
            Color foam = Color.Lerp(shallow, Color.white, 0.55f);
            Color cliff = new Color(0.22f, 0.2f, 0.2f);
            Vector3 light = new Vector3(-0.55f, 0.72f, 0.42f).normalized;
            Parallel.For(0, size, y =>
            {
                float z = -half + (y + 0.5f) * pixel;
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;
                    float height = heights[index];
                    float left = heights[y * size + Mathf.Max(0, x - 1)];
                    float right = heights[y * size + Mathf.Min(size - 1, x + 1)];
                    float down = heights[Mathf.Max(0, y - 1) * size + x];
                    float up = heights[Mathf.Min(size - 1, y + 1) * size + x];
                    Color color;
                    if (height <= sea + 0.02f)
                    {
                        float depth = sea - height;
                        color = Color.Lerp(shallow, deep, TerrainShape.SmoothStep01(depth / 6.5f));
                        bool nearLand = left > sea + 0.02f || right > sea + 0.02f || down > sea + 0.02f || up > sea + 0.02f;
                        if (nearLand) color = foam;
                        else if (depth > 3f && ((x + y * 3) % 23 == 0 || (x * 2 + y) % 29 == 0)) color = Color.Lerp(color, shallow, 0.18f);
                    }
                    else
                    {
                        float wx = -half + (x + 0.5f) * pixel;
                        if (!terrain.TryGroundColorAt(wx, z, out color)) color = Palette.ColorOf(Swatch.Sand);
                        float gradientX = (right - left) / (pixel * 2f);
                        float gradientZ = (up - down) / (pixel * 2f);
                        var normal = new Vector3(-gradientX * reliefScale, 1f, -gradientZ * reliefScale).normalized;
                        float lambert = Vector3.Dot(normal, light);
                        color *= Mathf.Clamp(0.68f + 0.44f * lambert, 0.45f, 1.14f);
                        float steep = gradientX * gradientX + gradientZ * gradientZ;
                        if (steep > 1.3f) color = Color.Lerp(color, cliff, Mathf.Clamp01((steep - 1.3f) * 0.35f) * 0.45f);
                        float minor = Mathf.Floor(height / minorContour);
                        if (minor != Mathf.Floor(right / minorContour) || minor != Mathf.Floor(up / minorContour))
                        {
                            float major = Mathf.Floor(height / majorContour);
                            bool strong = major != Mathf.Floor(right / majorContour) || major != Mathf.Floor(up / majorContour);
                            color *= strong ? 0.7f : 0.88f;
                        }
                        bool coast = left <= sea + 0.02f || right <= sea + 0.02f || down <= sea + 0.02f || up <= sea + 0.02f;
                        if (coast) color = Color.Lerp(color, new Color(0.25f, 0.22f, 0.18f), 0.55f);
                    }
                    color.a = terrain.hasOcean ? 1f - TerrainShape.SmoothStep01((new Vector2(-half + (x + 0.5f) * pixel, z).magnitude - 655f) / 55f) : 1f;
                    pixels[index] = color;
                }
            });
            if (terrain.biome == Biome.Cavern) DrawCavern(terrain, pixels, size, half, pixel);
            if (network != null && network.lines.Count > 0) DrawNetwork(network, pixels, size, half, pixel);
            else DrawRoads(terrain.roadSegments, pixels, size, half, pixel, terrain.biome);
            DrawMarks(marks, pixels, size, half, pixel);
            DrawCaves(terrain.caves, pixels, size, half, pixel);
            return pixels;
        }

        static Color SeaTone(float depth, Color shallow, Color deep)
        {
            Color color = Color.Lerp(shallow, deep, TerrainShape.SmoothStep01(depth / 6.5f));
            return depth > 6.5f ? Color.Lerp(color, new Color(deep.r * 0.42f, deep.g * 0.46f, deep.b * 0.62f), TerrainShape.SmoothStep01((depth - 7f) / 48f)) : color;
        }

        public static Color32[] Chart(TerrainGenerator terrain, int size)
        {
            var pixels = new Color32[size * size];
            float half = terrain.chartSize * 0.5f;
            float pixel = terrain.chartSize / size;
            float sea = terrain.seaLevel;
            DayNightColors colors = terrain.map != null && terrain.map.colors != null ? terrain.map.colors : new DayNightColors();
            Color foam = Color.Lerp(colors.mapShallow, Color.white, 0.55f);
            Color mist = Color.Lerp(colors.mapDeep, new Color(0.62f, 0.68f, 0.74f), 0.55f);
            Parallel.For(0, size, y =>
            {
                float z = -half + (y + 0.5f) * pixel;
                for (int x = 0; x < size; x++)
                {
                    float wx = -half + (x + 0.5f) * pixel;
                    float height = terrain.GetHeight(wx, z) - sea;
                    float right = terrain.GetHeight(wx + pixel, z) - sea;
                    float up = terrain.GetHeight(wx, z + pixel) - sea;
                    Color color;
                    if (height > 0.02f)
                    {
                        if (!terrain.TryGroundColorAt(wx, z, out color)) color = Palette.ColorOf(Swatch.Sand);
                        color *= Mathf.Clamp(0.95f + ((right - height) * 0.55f - (up - height) * 0.42f) / pixel, 0.55f, 1.15f);
                        if (right <= 0.02f || up <= 0.02f || terrain.GetHeight(wx - pixel, z) <= sea || terrain.GetHeight(wx, z - pixel) <= sea) color = Color.Lerp(color, new Color(0.25f, 0.22f, 0.18f), 0.5f);
                    }
                    else
                    {
                        color = SeaTone(-height, colors.mapShallow, colors.mapDeep);
                        if (right > 0.02f || up > 0.02f || terrain.GetHeight(wx - pixel, z) > sea || terrain.GetHeight(wx, z - pixel) > sea) color = foam;
                        else if (height < -8f && (Mathf.Floor(height / 10f) != Mathf.Floor(right / 10f) || Mathf.Floor(height / 10f) != Mathf.Floor(up / 10f))) color *= 0.9f;
                    }
                    float away = new Vector2(wx, z).magnitude;
                    color = Color.Lerp(color, mist, TerrainShape.SmoothStep01((away - OceanShape.reach + 70f) / 90f));
                    color.a = 1f;
                    pixels[y * size + x] = color;
                }
            });
            foreach (OceanShape.Crag crag in terrain.ocean.rocks) Dot(pixels, size, half, pixel, crag.center, crag.radius, new Color32(64, 58, 56, 255));
            foreach (OceanShape.Crag crag in terrain.ocean.bergs) Dot(pixels, size, half, pixel, crag.center, crag.radius, new Color32(232, 242, 250, 255));
            foreach (OceanShape.Crag crag in terrain.ocean.floes) Dot(pixels, size, half, pixel, crag.center, crag.radius, new Color32(206, 226, 240, 255));
            return pixels;
        }

        static void Dot(Color32[] pixels, int size, float half, float pixel, Vector2 center, float radius, Color32 color)
        {
            radius = Mathf.Max(radius, pixel);
            for (int y = Mathf.Max(0, (int)((center.y - radius + half) / pixel)); y <= Mathf.Min(size - 1, (int)((center.y + radius + half) / pixel)); y++)
            {
                for (int x = Mathf.Max(0, (int)((center.x - radius + half) / pixel)); x <= Mathf.Min(size - 1, (int)((center.x + radius + half) / pixel)); x++)
                {
                    if ((new Vector2(-half + (x + 0.5f) * pixel, -half + (y + 0.5f) * pixel) - center).magnitude <= radius) pixels[y * size + x] = color;
                }
            }
        }

        static void DrawRoads(IReadOnlyList<RoadSegment> roads, Color32[] pixels, int size, float half, float pixel, Biome biome)
        {
            if (roads == null) return;
            Color32 roadColor = biome == Biome.Desert ? new Color32(150, 92, 62, 255) : biome == Biome.Tundra ? new Color32(122, 98, 78, 255) : biome == Biome.Cavern ? new Color32(150, 146, 138, 255) : new Color32(168, 122, 80, 255);
            Color32 edgeColor = new Color32(70, 52, 38, 255);
            for (int r = 0; r < roads.Count; r++)
            {
                RoadSegment road = roads[r];
                float width = Mathf.Max(pixel * 2f, road.width * 0.55f);
                float edge = width + pixel * 1.2f;
                Vector2 segment = road.end - road.start;
                float lengthSquared = Mathf.Max(0.0001f, segment.sqrMagnitude);
                int minX = Mathf.Clamp(Mathf.FloorToInt((Mathf.Min(road.start.x, road.end.x) - edge + half) / pixel), 0, size - 1);
                int maxX = Mathf.Clamp(Mathf.CeilToInt((Mathf.Max(road.start.x, road.end.x) + edge + half) / pixel), 0, size - 1);
                int minY = Mathf.Clamp(Mathf.FloorToInt((Mathf.Min(road.start.y, road.end.y) - edge + half) / pixel), 0, size - 1);
                int maxY = Mathf.Clamp(Mathf.CeilToInt((Mathf.Max(road.start.y, road.end.y) + edge + half) / pixel), 0, size - 1);
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        var point = new Vector2(-half + (x + 0.5f) * pixel, -half + (y + 0.5f) * pixel);
                        float t = Mathf.Clamp01(Vector2.Dot(point - road.start, segment) / lengthSquared);
                        float distance = Vector2.Distance(point, road.start + segment * t);
                        if (distance > edge) continue;
                        int index = y * size + x;
                        pixels[index] = distance <= width ? Color32.Lerp(pixels[index], roadColor, 0.85f) : Color32.Lerp(pixels[index], edgeColor, 0.5f);
                    }
                }
            }
        }

        static void DrawCaves(IReadOnlyList<CaveLayout> caves, Color32[] pixels, int size, float half, float pixel)
        {
            if (caves == null) return;
            var rim = new Color32(236, 226, 204, 255);
            var fill = new Color32(78, 66, 58, 255);
            var hole = new Color32(16, 14, 16, 255);
            float radius = Mathf.Max(15f, pixel * 19f);
            for (int c = 0; c < caves.Count; c++)
            {
                CaveLayout cave = caves[c];
                for (int m = 0; m < cave.mouths.Count; m++)
                {
                    CaveMouth mouth = cave.mouths[m];
                    var center = new Vector2(mouth.trench.x, mouth.trench.z) + mouth.outward * (radius * 0.4f);
                    var down = new Vector2(0f, -1f);
                    var across = new Vector2(1f, 0f);
                    int minX = Mathf.Clamp(Mathf.FloorToInt((center.x - radius - pixel * 2f + half) / pixel), 0, size - 1);
                    int maxX = Mathf.Clamp(Mathf.CeilToInt((center.x + radius + pixel * 2f + half) / pixel), 0, size - 1);
                    int minY = Mathf.Clamp(Mathf.FloorToInt((center.y - radius - pixel * 2f + half) / pixel), 0, size - 1);
                    int maxY = Mathf.Clamp(Mathf.CeilToInt((center.y + radius + pixel * 2f + half) / pixel), 0, size - 1);
                    for (int y = minY; y <= maxY; y++)
                    {
                        for (int x = minX; x <= maxX; x++)
                        {
                            var offset = new Vector2(-half + (x + 0.5f) * pixel, -half + (y + 0.5f) * pixel) - center;
                            float distance = offset.magnitude;
                            if (distance > radius + pixel * 1.2f) continue;
                            int index = y * size + x;
                            if (distance > radius - pixel * 0.3f)
                            {
                                pixels[index] = Color32.Lerp(pixels[index], hole, 0.85f);
                                continue;
                            }
                            if (distance > radius - pixel * 1.6f)
                            {
                                pixels[index] = rim;
                                continue;
                            }
                            float along = Vector2.Dot(offset, down);
                            float side = Vector2.Dot(offset, across);
                            float arch = radius * 0.5f;
                            bool opening = along > -radius * 0.55f && (along > 0f ? Mathf.Abs(side) < arch : side * side + along * along * 2.2f < arch * arch);
                            pixels[index] = opening ? hole : fill;
                        }
                    }
                }
            }
        }

        static void DrawMarks(IReadOnlyList<PoiMapMark> marks, Color32[] pixels, int size, float half, float pixel)
        {
            if (marks == null) return;
            for (int m = 0; m < marks.Count; m++)
            {
                PoiMapMark mark = marks[m];
                Color32 outline = Color32.Lerp(mark.color, new Color32(20, 20, 24, 255), 0.6f);
                float reach = mark.round ? mark.halfSize.x : Mathf.Sqrt(mark.halfSize.x * mark.halfSize.x + mark.halfSize.y * mark.halfSize.y);
                reach += pixel * 1.5f;
                float radians = mark.yaw * Mathf.Deg2Rad;
                float cos = Mathf.Cos(radians);
                float sin = Mathf.Sin(radians);
                int minX = Mathf.Clamp(Mathf.FloorToInt((mark.center.x - reach + half) / pixel), 0, size - 1);
                int maxX = Mathf.Clamp(Mathf.CeilToInt((mark.center.x + reach + half) / pixel), 0, size - 1);
                int minY = Mathf.Clamp(Mathf.FloorToInt((mark.center.y - reach + half) / pixel), 0, size - 1);
                int maxY = Mathf.Clamp(Mathf.CeilToInt((mark.center.y + reach + half) / pixel), 0, size - 1);
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float dx = -half + (x + 0.5f) * pixel - mark.center.x;
                        float dz = -half + (y + 0.5f) * pixel - mark.center.y;
                        float inside;
                        if (mark.round)
                        {
                            inside = mark.halfSize.x - Mathf.Sqrt(dx * dx + dz * dz);
                        }
                        else
                        {
                            float localX = dx * cos - dz * sin;
                            float localZ = dx * sin + dz * cos;
                            inside = Mathf.Min(mark.halfSize.x - Mathf.Abs(localX), mark.halfSize.y - Mathf.Abs(localZ));
                        }
                        if (inside < 0f) continue;
                        pixels[y * size + x] = inside < pixel * 1.1f ? outline : mark.color;
                    }
                }
            }
        }
    }
}
