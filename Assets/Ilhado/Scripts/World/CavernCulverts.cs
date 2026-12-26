using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class CavernCulverts
    {
        const float stride = 0.5f;
        const float shortest = 4.5f;
        const float joined = 5f;

        static readonly List<Vector4> stood = new List<Vector4>();

        public static IReadOnlyList<Vector4> mouths => stood;

        struct Cut
        {
            public float from;
            public float to;
            public float peak;
        }

        static void At(CavernRiver river, float at, out Vector2 spot, out Vector2 way, out float level, out float half)
        {
            int index = Array.BinarySearch(river.along, at);
            if (index < 0) index = ~index - 1;
            index = Mathf.Clamp(index, 0, river.line.Length - 2);
            float t = Mathf.InverseLerp(river.along[index], river.along[index + 1], at);
            spot = Vector2.Lerp(river.line[index], river.line[index + 1], t);
            way = (river.line[index + 1] - river.line[index]).normalized;
            level = river.LevelAt(index, t);
            half = river.HalfAt(index, t);
        }

        static List<Cut> Cuts(CavernGround ground, CavernRiver river)
        {
            var cuts = new List<Cut>();
            bool under = false;
            Cut cut = default;
            for (float at = river.along[river.first]; at < river.along[river.last]; at += stride)
            {
                At(river, at, out Vector2 spot, out _, out float level, out _);
                float above = ground.height(spot.x, spot.y) - level;
                if (above > -0.45f)
                {
                    if (!under) cut = new Cut { from = at, peak = above };
                    under = true;
                    cut.peak = Mathf.Max(cut.peak, above);
                    cut.to = at;
                    continue;
                }
                if (under) cuts.Add(cut);
                under = false;
            }
            for (int i = cuts.Count - 1; i > 0; i--)
            {
                if (cuts[i].from - cuts[i - 1].to > joined) continue;
                cuts[i - 1] = new Cut { from = cuts[i - 1].from, to = cuts[i].to, peak = Mathf.Max(cuts[i - 1].peak, cuts[i].peak) };
                cuts.RemoveAt(i);
            }
            for (int i = cuts.Count - 1; i >= 0; i--)
            {
                if (cuts[i].to - cuts[i].from < shortest || cuts[i].peak < 0.7f) cuts.RemoveAt(i);
            }
            return cuts;
        }

        public static void Raise(CavernGround ground, Func<float, float, StoneKit> kitAt)
        {
            stood.Clear();
            IReadOnlyList<CavernRiver> rivers = ground.shape.cavernRivers;
            for (int r = 0; r < rivers.Count; r++)
            {
                List<Cut> cuts = Cuts(ground, rivers[r]);
                for (int i = 0; i < cuts.Count; i++)
                {
                    float tall = Mathf.Clamp(cuts[i].peak - 0.75f, 0.8f, 2.1f);
                    Mouth(ground, kitAt, rivers[r], cuts[i].from, -1f, tall, WorldNoise.Combine(ground.seed, 900 + r * 40 + i * 2));
                    Mouth(ground, kitAt, rivers[r], cuts[i].to, 1f, tall, WorldNoise.Combine(ground.seed, 901 + r * 40 + i * 2));
                }
            }
        }

        static void Mouth(CavernGround ground, Func<float, float, StoneKit> kitAt, CavernRiver river, float at, float turn, float tall, int seed)
        {
            At(river, at, out Vector2 spot, out Vector2 way, out float level, out float half);
            Vector2 outward = way * turn;
            var side = new Vector2(-outward.y, outward.x);
            StoneKit kit = kitAt(spot.x, spot.y);
            stood.Add(new Vector4(spot.x, level, spot.y, Mathf.Atan2(outward.x, outward.y) * Mathf.Rad2Deg));
            float yaw = Mathf.Atan2(side.y, side.x);
            var front = new Vector3(outward.x, 0f, outward.y);
            var across = new Vector3(side.x, 0f, side.y);
            var foot = new Vector3(spot.x, level, spot.y);
            float open = half + 0.55f;
            StoneTone tone = ground.Tone(spot.x, level + 4f, spot.y, seed);
            tone.moss = 0.45f;
            for (int k = -1; k <= 1; k += 2)
            {
                for (int row = 0; row < 2; row++)
                {
                    float grow = 0.95f + 0.25f * WorldNoise.Hash01(seed, k + row * 3, 5);
                    kit.Column(new StoneKit.Prism { foot = foot + across * (k * (open + 0.55f + row * 0.15f)) + front * (0.35f - row * 1.7f) - Vector3.up * 1.9f, height = 1.9f + tall + 0.35f + row * 0.2f, radius = grow, yaw = yaw + k * 0.2f, taper = 1.14f, bevel = 0.16f, lean = side * (-k * 0.16f), sides = 6, seed = seed + k * 7 + row, dark = 0.72f, solid = true, capped = true }, tone);
                }
            }
            kit.Column(new StoneKit.Prism { foot = foot - front * 0.85f + Vector3.up * tall, height = 0.72f, radius = 1.5f, stretch = (open + 1.7f) / 1.5f, yaw = yaw, taper = 0.94f, bevel = 0.18f, sides = 8, seed = seed + 21, dark = 0.7f, solid = true, capped = true }, tone);
            kit.Column(new StoneKit.Prism { foot = foot + front * 0.3f + Vector3.up * (tall - 0.12f), height = 0.98f, radius = 0.62f, yaw = yaw, taper = 0.8f, bevel = 0.14f, sides = 6, seed = seed + 33, dark = 0.8f, capped = true }, StoneKit.Shade(tone, 1.08f));
            StoneTone night = StoneKit.Shade(tone, 0.05f);
            night.moss = 0f;
            night.vein = 0f;
            night.layer = 0f;
            kit.Column(new StoneKit.Prism { foot = foot - front * 1.15f - Vector3.up * 1.6f, height = 1.6f + tall + 0.3f, radius = 0.55f, stretch = (open + 0.9f) / 0.55f, yaw = yaw, taper = 1f, bevel = 0.02f, sides = 8, seed = seed + 45, dark = 1f }, night);
        }
    }
}
