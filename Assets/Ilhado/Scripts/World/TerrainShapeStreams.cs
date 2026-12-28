using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class CavernRiver
    {
        public Vector2[] line;
        public float[] along;
        public float[] levels;
        public float[] halves;
        public int first;
        public int last;
        public float deepest;

        public float LevelAt(int index, float t) => index < first ? levels[first] : index >= last ? levels[last] : Mathf.Lerp(levels[index], levels[index + 1], t);

        public float HalfAt(int index, float t) => index < first ? halves[first] : index >= last ? halves[last] : Mathf.Lerp(halves[index], halves[index + 1], t);
    }

    public sealed partial class TerrainShape
    {
        public const float streamHalf = 2.5f;
        public const float poolHalf = 6.8f;
        public const float streamLip = 0.9f;
        const float streamDeep = 0.7f;
        const float poolDeep = 1.5f;
        const float streamCut = 0.45f;
        const float streamBank = 0.45f;
        const float streamReach = 32f;
        const float trailClearance = 1.9f;
        const float deckReach = 8f;
        const float deckRise = 2.1f;

        readonly List<CavernRiver> rivers = new List<CavernRiver>();

        public IReadOnlyList<CavernRiver> cavernRivers => rivers;

        public float StreamDeck(float x, float z)
        {
            float deck = float.MinValue;
            for (int i = 0; i < rivers.Count; i++)
            {
                if (!streamBeds[i].Closest(x, z, deckReach + poolHalf, out float distance, out int index, out float t) || index < rivers[i].first || index >= rivers[i].last) continue;
                if (distance < rivers[i].HalfAt(index, t) + deckReach) deck = Mathf.Max(deck, rivers[i].LevelAt(index, t) + deckRise);
            }
            return deck;
        }

        public bool StreamLevel(float x, float z, out float level)
        {
            level = 0f;
            for (int i = 0; i < rivers.Count; i++)
            {
                CavernRiver river = rivers[i];
                if (!streamBeds[i].Closest(x, z, poolHalf + 1f, out float distance, out int index, out float t) || index >= river.last || index < river.first - 3) continue;
                if (distance > river.HalfAt(index, t) + streamLip) continue;
                level = river.LevelAt(index, t);
                return level > seaLevel + 0.05f;
            }
            return false;
        }

        float SurveyStream(Vector2 spot, Vector2 side)
        {
            float middle = Sample(spot.x, spot.y);
            float left = Sample(spot.x + side.x * 3f, spot.y + side.y * 3f);
            float right = Sample(spot.x - side.x * 3f, spot.y - side.y * 3f);
            return Mathf.Min(middle, (left + right) * 0.5f);
        }

        void SettleStreams()
        {
            var settled = new List<CavernRiver>();
            for (int s = 0; s < streamBeds.Count; s++)
            {
                Spine spine = streamBeds[s];
                Vector2[] line = spine.points;
                int count = line.Length;
                var ground = new float[count];
                for (int i = 0; i < count; i++)
                {
                    Vector2 way = (line[Mathf.Min(count - 1, i + 1)] - line[Mathf.Max(0, i - 1)]).normalized;
                    var side = new Vector2(-way.y, way.x);
                    ground[i] = SurveyStream(line[i], side);
                    for (int k = 0; k < trails.Count; k++)
                    {
                        if (!trails[k].spine.Closest(line[i].x, line[i].y, trailHalf + 2f, out _, out int index, out float t)) continue;
                        ground[i] = Mathf.Min(ground[i], seaLevel + Mathf.Lerp(trails[k].levels[index], trails[k].levels[index + 1], t) - trailClearance + streamCut);
                    }
                }
                var river = new CavernRiver { line = line, along = spine.along, levels = new float[count], halves = new float[count], first = 1 };
                for (int pass = 0; pass < 2 && river.first == 1; pass++)
                {
                    for (int i = 1; i + 12 < count; i++)
                    {
                        if (line[i].magnitude > 606f || ground[i] > ground[i + 5] + 5f || pass == 0 && ground[i] > ground[i + 11] + 11f) continue;
                        river.first = i;
                        break;
                    }
                }
                int first = river.first;
                float[] levels = river.levels;
                for (int i = 0; i < count; i++) levels[i] = ground[i] - streamCut;
                levels[first] = Mathf.Min(levels[first], levels[Mathf.Min(count - 1, first + 1)] + 0.4f);
                for (int pass = 0; pass < 3; pass++)
                {
                    for (int i = first + 1; i < count; i++) levels[i] = Mathf.Max(seaLevel, Mathf.Min(levels[i], levels[i - 1] - 0.02f));
                    if (pass == 2) break;
                    float before = levels[first];
                    for (int i = first + 1; i + 1 < count; i++)
                    {
                        float here = levels[i];
                        levels[i] = Mathf.Min(ground[i] - streamCut, Mathf.Max(here - 0.45f, before * 0.25f + here * 0.5f + levels[i + 1] * 0.25f));
                        before = here;
                    }
                }
                river.last = count - 1;
                for (int i = first; i < count; i++)
                {
                    if (levels[i] > seaLevel + 0.001f || ground[i] > seaLevel - 0.7f) continue;
                    river.last = i;
                    break;
                }
                for (int i = 0; i < count; i++)
                {
                    float pool = 1f - SmoothStep01((river.along[i] - river.along[first] - 2f) / 15f);
                    float mouth = 1f - SmoothStep01((levels[i] - seaLevel) / 1.3f);
                    float own = streamHalf * (0.86f + 0.34f * noise.Sample01(line[i].x * 0.05f + 7f, line[i].y * 0.05f + 91f)) * (1f + mouth * 0.7f);
                    river.halves[i] = Mathf.Lerp(own, poolHalf, pool);
                    if (i >= first && i <= river.last) river.deepest = Mathf.Max(river.deepest, ground[i] - levels[i]);
                }
                settled.Add(river);
            }
            rivers.AddRange(settled);
        }

        float ChasmBed(float x, float z)
        {
            if (chasm == null) return 1f;
            float wild = Mathf.Clamp01((Vector2.Distance(new Vector2(x, z), bridgeHeart) - bridgeCalm) / 30f);
            if (wild >= 1f) return 1f;
            float floor = chasm.spine.Closest(x, z, chasmHalf + 14f, out float distance, out _, out _) ? 1f - SmoothStep01((distance - chasmHalf) / 6.5f) : 0f;
            return Mathf.Lerp(floor, 1f, wild);
        }

        float CarveStreams(float x, float z, float height, float pad, ref TerrainTraits traits)
        {
            for (int i = 0; i < rivers.Count; i++)
            {
                if (!streamBeds[i].Closest(x, z, streamReach, out float distance, out int index, out float t)) continue;
                CavernRiver river = rivers[i];
                if (index < river.first) distance = Vector2.Distance(new Vector2(x, z), river.line[river.first]);
                else if (index >= river.last) distance = Vector2.Distance(new Vector2(x, z), river.line[river.last]);
                float level = river.LevelAt(index, t) - seaLevel;
                float half = river.HalfAt(index, t);
                float lip = half + streamLip;
                float outer = lip + 1.1f;
                if (distance > streamReach) continue;
                float deep = Mathf.Lerp(streamDeep, poolDeep, (half - streamHalf * 1.2f) / (poolHalf - streamHalf * 1.2f));
                float share = distance / lip;
                float own = share < 1f ? level - deep * (1f - share * share) : level + Mathf.Min(streamBank, (distance - lip) * 0.42f);
                if (own > height) own = Mathf.Lerp(height, own, SmoothStep01((level - 0.25f) / 0.7f));
                float blend = Mathf.Clamp(3f + Mathf.Abs(height - own) * 1.6f, 3f, streamReach - outer);
                float weight = (1f - SmoothStep01((distance - outer) / blend)) * (1f - pad) * ChasmBed(x, z);
                if (weight <= 0f) continue;
                for (int k = 0; k < trails.Count; k++)
                {
                    if (trails[k].spine.Closest(x, z, trailHalf + 4f, out float away, out _, out _)) weight *= SmoothStep01((away - trailHalf + 2.5f) / 3.5f);
                }
                height = Mathf.Lerp(height, own, weight);
                if (distance < lip + 1.7f) traits.valley = Mathf.Max(traits.valley, weight);
            }
            return height;
        }
    }
}
