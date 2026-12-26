using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public sealed class LoadPreview : MonoBehaviour
    {
        const int side = 72;
        const float settle = 2.6f;
        const int slowest = 14;

        static readonly Color empty = new Color(0.028f, 0.034f, 0.044f);
        static readonly Color seaDraft = new Color(0.052f, 0.07f, 0.092f);
        static readonly Color landDraft = new Color(0.25f, 0.265f, 0.285f);
        static readonly Color peakDraft = new Color(0.46f, 0.475f, 0.5f);
        static readonly Color roadTone = new Color(0.8f, 0.74f, 0.62f);
        static readonly Color coreTone = new Color(1f, 0.97f, 0.88f);
        static readonly Color ringTone = new Color(0.98f, 0.72f, 0.22f);
        static readonly Color dotTone = new Color(1f, 0.84f, 0.46f);
        static readonly Color rimTone = new Color(0.16f, 0.12f, 0.06f);

        readonly Color[] wanted = new Color[side * side];
        readonly Color[] shown = new Color[side * side];
        readonly float[] heat = new float[side * side];
        readonly byte[] states = new byte[side * side];
        readonly bool[] waiting = new bool[side * side];
        readonly bool[] land = new bool[side * side];
        readonly bool[] road = new bool[side * side];
        readonly Color32[] pixels = new Color32[side * side];
        readonly List<int> line = new List<int>();
        Texture2D texture;
        LoadPlan plan;
        int cursor;
        bool grown;
        bool moving;
        float glint;

        public void Build(RectTransform rect)
        {
            texture = new Texture2D(side, side, TextureFormat.RGBA32, false) { name = "MapaCarregando", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            RawImage image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            Restart(null);
        }

        void OnDestroy()
        {
            if (texture != null) Destroy(texture);
        }

        public void Restart(LoadPlan next)
        {
            plan = next;
            cursor = 0;
            grown = false;
            moving = true;
            line.Clear();
            for (int i = 0; i < shown.Length; i++)
            {
                wanted[i] = shown[i] = empty;
                heat[i] = 0f;
                states[i] = 0;
                waiting[i] = land[i] = road[i] = false;
            }
            Upload();
        }

        public void Tick(LoadPlan current, float dt)
        {
            if (current != plan) Restart(current);
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || plan == null) return;
            for (; cursor < plan.tiles.Count; cursor++) Receive(terrain, plan.tiles[cursor]);
            if (!grown && plan.current > LoadStep.Ground)
            {
                grown = true;
                Grow(terrain);
            }
            if (plan.current < LoadStep.Plan && states[0] == 0) Shimmer(dt);
            Reveal();
            if (!moving) return;
            moving = false;
            float fade = 1f - Mathf.Exp(-settle * 2.4f * dt);
            for (int i = 0; i < shown.Length; i++)
            {
                if (heat[i] <= 0f && Near(shown[i], wanted[i])) continue;
                moving = true;
                heat[i] = Mathf.Max(0f, heat[i] - dt * settle);
                shown[i] = Color.Lerp(shown[i], wanted[i], fade);
            }
            Upload();
        }

        void Shimmer(float dt)
        {
            glint += dt * 46f;
            for (; glint >= 1f; glint--) heat[Random.Range(0, heat.Length)] = 0.34f;
            moving = true;
        }

        static bool Near(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.006f;

        void Upload()
        {
            for (int i = 0; i < shown.Length; i++) pixels[i] = Color.Lerp(shown[i], Color.white, heat[i] * heat[i] * 0.75f);
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }

        static Vector2 Spot(TerrainGenerator terrain, int index)
        {
            float tile = terrain.mapWorldSize / side;
            float half = terrain.mapWorldSize * 0.5f;
            return new Vector2((index % side + 0.5f) * tile - half, (index / side + 0.5f) * tile - half);
        }

        void Receive(TerrainGenerator terrain, LoadTile tile)
        {
            if (tile.state == TileState.Relief)
            {
                for (int i = 0; i < wanted.Length; i++)
                {
                    Vector2 spot = Spot(terrain, i);
                    if (Buried(terrain, spot)) continue;
                    float height = terrain.GetHeight(spot.x, spot.y) - terrain.seaLevel;
                    land[i] = height > 0.2f;
                    float rise = Mathf.Clamp01(height / Mathf.Max(1f, terrain.maxHeight));
                    Set(i, land[i] ? Color.Lerp(landDraft, peakDraft, Mathf.Sqrt(rise)) : seaDraft, 1);
                }
                return;
            }
            float size = terrain.mapWorldSize / side;
            float half = terrain.mapWorldSize * 0.5f;
            bool built = tile.state == TileState.Built;
            float reach = built ? Mathf.Max(tile.radius, size * 0.72f) : tile.radius;
            int minX = Mathf.Clamp(Mathf.FloorToInt((tile.center.x - reach + half) / size) - 1, 0, side - 1);
            int maxX = Mathf.Clamp(Mathf.FloorToInt((tile.center.x + reach + half) / size) + 1, 0, side - 1);
            int minY = Mathf.Clamp(Mathf.FloorToInt((tile.center.y - reach + half) / size) - 1, 0, side - 1);
            int maxY = Mathf.Clamp(Mathf.FloorToInt((tile.center.y + reach + half) / size) + 1, 0, side - 1);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    int index = y * side + x;
                    Vector2 offset = Spot(terrain, index) - tile.center;
                    if (!built)
                    {
                        if (Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.y)) <= reach) Set(index, Ground(terrain, index), 2);
                        continue;
                    }
                    float gap = Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.y)) / size;
                    float edge = Mathf.Round(reach / size * 0.8f);
                    if (edge < 1.5f)
                    {
                        if (gap <= 0.5f) Set(index, dotTone, 5);
                        else if (gap <= 1.5f) Set(index, Color.Lerp(wanted[index], rimTone, 0.6f), 3);
                        continue;
                    }
                    if (gap <= edge - 0.5f) Set(index, coreTone, 5);
                    else if (gap <= edge + 0.5f) Set(index, ringTone, 4);
                    else if (gap <= edge + 1.5f) Set(index, Color.Lerp(wanted[index], rimTone, 0.55f), 3);
                }
            }
        }

        static bool Buried(TerrainGenerator terrain, Vector2 spot) => terrain.map != null && terrain.map.biome == Biome.Cavern && spot.sqrMagnitude > terrain.boundaryRadius * terrain.boundaryRadius;

        Color Ground(TerrainGenerator terrain, int index)
        {
            Vector2 spot = Spot(terrain, index);
            if (Buried(terrain, spot)) return empty;
            DayNightColors colors = terrain.map != null && terrain.map.colors != null ? terrain.map.colors : new DayNightColors();
            float height = terrain.GetHeight(spot.x, spot.y) - terrain.seaLevel;
            if (height <= 0.2f) return Color.Lerp(colors.mapShallow, colors.mapDeep, Mathf.Clamp01(-height / 7f)) * 0.82f;
            if (!terrain.TryGroundColorAt(spot.x, spot.y, out Color ground)) ground = landDraft;
            float slope = terrain.GetHeight(spot.x - 9f, spot.y + 9f) - terrain.GetHeight(spot.x + 9f, spot.y - 9f);
            return ground * Mathf.Clamp(0.96f - slope * 0.018f, 0.62f, 1.2f);
        }

        void Set(int index, Color color, byte state)
        {
            if (state < states[index]) return;
            states[index] = state;
            color.a = 1f;
            wanted[index] = color;
            if (waiting[index]) return;
            waiting[index] = true;
            line.Add(index);
        }

        void Grow(TerrainGenerator terrain)
        {
            IReadOnlyList<RoadSegment> roads = terrain.roadSegments;
            float size = terrain.mapWorldSize / side;
            float half = terrain.mapWorldSize * 0.5f;
            for (int r = 0; r < roads.Count; r++)
            {
                int count = Mathf.CeilToInt(Vector2.Distance(roads[r].start, roads[r].end) / (size * 0.5f)) + 1;
                for (int k = 0; k <= count; k++)
                {
                    Vector2 point = Vector2.Lerp(roads[r].start, roads[r].end, k / (float)count);
                    int x = Mathf.FloorToInt((point.x + half) / size);
                    int y = Mathf.FloorToInt((point.y + half) / size);
                    if (x >= 0 && y >= 0 && x < side && y < side) road[y * side + x] = true;
                }
            }
            for (int i = 0; i < wanted.Length; i++)
            {
                if (states[i] == 1) Set(i, Ground(terrain, i), 2);
                if (!land[i] || states[i] > 2) continue;
                Vector2 spot = Spot(terrain, i);
                Color tone = Color.Lerp(wanted[i], wanted[i] * 0.52f, terrain.ForestAt(spot.x, spot.y));
                Set(i, road[i] ? Color.Lerp(tone, roadTone, 0.55f) : tone, 2);
            }
        }

        void Reveal()
        {
            if (line.Count == 0) return;
            int count = Mathf.Min(line.Count, Mathf.Max(slowest, line.Count / 9));
            for (int n = 0; n < count; n++)
            {
                int best = Pick();
                int index = line[best];
                line[best] = line[line.Count - 1];
                line.RemoveAt(line.Count - 1);
                waiting[index] = false;
                heat[index] = states[index] > 3 ? 1f : states[index] == 1 ? 0.35f : 0.6f;
                if (states[index] > 3) shown[index] = wanted[index];
            }
            moving = true;
        }

        int Pick()
        {
            int best = 0;
            float least = float.MaxValue;
            int stride = Mathf.Max(1, line.Count / 48);
            for (int i = Random.Range(0, stride); i < line.Count; i += stride)
            {
                float x = line[i] % side - side * 0.5f + 0.5f;
                float y = line[i] / side - side * 0.5f + 0.5f;
                float away = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) + Random.value * 7f;
                if (away >= least) continue;
                least = away;
                best = i;
            }
            return best;
        }
    }
}
