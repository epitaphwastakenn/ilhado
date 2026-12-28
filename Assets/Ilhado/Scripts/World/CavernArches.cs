using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class CavernArches
    {
        static float Next(System.Random random, float low, float high) => low + (float)random.NextDouble() * (high - low);

        static readonly Vector3[] windows = { new Vector3(287f, 208f, 1f), new Vector3(52f, 205f, 1f), new Vector3(196f, 236f, 0.9f), new Vector3(338f, 214f, 0.86f), new Vector3(134f, 222f, 0.95f), new Vector3(256f, 404f, 1.2f), new Vector3(62f, 452f, 1.25f) };

        public static void Pick(CavernGround ground, int worldSeed, List<CavernLots.Arch> picked)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 5656));
            for (int i = 0; i < windows.Length; i++)
            {
                int seed = random.Next();
                for (int k = 0; k < 60; k++)
                {
                    float angle = windows[i].x + (k == 0 ? 0f : Next(random, -13f, 13f));
                    float reach = windows[i].y + (k == 0 ? 0f : Next(random, -20f, 26f));
                    float half = Next(random, 11f, 15f) * windows[i].z;
                    Vector2 center = ground.shape.PlanToWorld(angle, reach);
                    Vector2 way = center.normalized;
                    var side = new Vector2(-way.y, way.x);
                    side = (side + way * Next(random, -0.24f, 0.24f)).normalized;
                    Vector2 left = center - side * half;
                    Vector2 right = center + side * half;
                    float a = ground.height(left.x, left.y);
                    float b = ground.height(right.x, right.y);
                    float middle = ground.height(center.x, center.y);
                    float sea = ground.shape.seaLevel;
                    if (Mathf.Abs(a - b) > 4.5f || middle > Mathf.Max(a, b) + 1.6f || a < sea + 0.4f || b < sea + 0.4f) continue;
                    if (ground.blocked(left.x, left.y, 5f) || ground.blocked(right.x, right.y, 5f)) continue;
                    picked.Add(new CavernLots.Arch { left = left, right = right, center = center, half = half, rise = half * Next(random, 1.25f, 1.6f), thick = 3.5f * windows[i].z, seed = seed });
                    break;
                }
            }
            Span(ground, picked, WorldNoise.Combine(worldSeed, 5657));
        }

        public static void Raise(CavernGround ground, List<CavernLots.Arch> picked, Func<float, float, StoneKit> kitAt, List<Vector4> stood)
        {
            for (int i = 0; i < picked.Count; i++)
            {
                CavernLots.Arch arch = picked[i];
                Vector2 left = arch.left;
                Vector2 right = arch.right;
                var a = new Vector3(left.x, ground.height(left.x, left.y), left.y);
                var b = new Vector3(right.x, ground.height(right.x, right.y), right.y);
                if (arch.span)
                {
                    Deck(kitAt(arch.center.x, arch.center.y), ground, a, b, 7.4f, arch.seed);
                    stood.Add(new Vector4(arch.center.x, (a.y + b.y) * 0.5f, arch.center.y, -Vector3.Distance(a, b) * 0.5f));
                    continue;
                }
                if (ground.crowded(left.x, left.y, 1.5f) && ground.inPiece(left.x, left.y, 4f) || ground.crowded(right.x, right.y, 1.5f) && ground.inPiece(right.x, right.y, 4f)) continue;
                Arch(kitAt(arch.center.x, arch.center.y), ground, a, b, arch.rise, arch.thick, arch.seed);
                stood.Add(new Vector4(arch.center.x, ground.height(arch.center.x, arch.center.y), arch.center.y, arch.half));
            }
        }

        public static void Arch(StoneKit kit, CavernGround ground, Vector3 left, Vector3 right, float rise, float thick, int seed)
        {
            const int levels = 15;
            const int sides = 7;
            Vector3 flat = right - left;
            flat.y = 0f;
            float half = flat.magnitude * 0.5f;
            Vector3 way = flat.normalized;
            Vector3 beside = Vector3.Cross(Vector3.up, way);
            Vector3 center = (left + right) * 0.5f;
            float skew = (WorldNoise.Hash01(seed, 1, 3) - 0.5f) * 0.5f;
            int first = kit.points.Count;
            for (int level = 0; level < levels; level++)
            {
                float t = level / (float)(levels - 1);
                float turn = t * Mathf.PI;
                float bow = Mathf.Max(0f, Mathf.Sin(turn));
                float lift = Mathf.Pow(bow, 0.72f);
                float across = -Mathf.Cos(turn) * half * (1f + 0.1f * lift);
                float foot = Mathf.Lerp(left.y, right.y, t);
                Vector3 middle = center + way * (across + skew * lift * half) + beside * ((WorldNoise.Hash01(seed, level, 4) - 0.5f) * thick * 0.4f);
                middle.y = foot + lift * rise * (0.94f + 0.12f * WorldNoise.Hash01(seed, level, 6)) - (1f - Mathf.Clamp01(lift * 4f)) * 3f;
                var along = way * (Mathf.Sin(turn) * half) + Vector3.up * (Mathf.Cos(turn) * rise);
                along.Normalize();
                Vector3 outer = Vector3.Cross(beside, along);
                float girth = thick * Mathf.Lerp(1.5f, 0.78f, Mathf.Pow(bow, 0.5f)) * (0.86f + 0.3f * WorldNoise.Hash01(seed, level, 8));
                StoneTone tone = ground.Tone(middle.x, middle.y, middle.z, seed + level);
                for (int i = 0; i < sides; i++)
                {
                    float angle = (i + (WorldNoise.Hash01(seed, i, 9) - 0.5f) * 0.5f) * Mathf.PI * 2f / sides;
                    float reach = girth * (0.8f + 0.4f * WorldNoise.Hash01(seed, level * 13 + i, 10));
                    kit.Point(middle + (beside * Mathf.Cos(angle) * 1.15f + outer * Mathf.Sin(angle)) * reach, tone, level < 2 || level > levels - 3 ? 0.75f : 1f);
                }
                kit.seats.Add(new Vector4(middle.x, foot, middle.z, level < 2 || level > levels - 3 ? girth : 0.01f));
            }
            Skin(kit, first, levels, sides, false);
            for (int i = 0; i < 5; i++)
            {
                float t = 0.3f + 0.1f * i;
                int level = Mathf.RoundToInt(t * (levels - 1));
                Vector3 under = Vector3.zero;
                for (int k = 0; k < sides; k++) under += kit.points[first + level * sides + k] / sides;
                CavernVault.Hang(kit, ground, under + Vector3.down * (thick * 0.45f), 1.5f + 3.4f * WorldNoise.Hash01(seed, i, 12), 0.5f, seed + i);
            }
        }

        static void Skin(StoneKit kit, int first, int levels, int sides, bool closed)
        {
            for (int level = 0; level + 1 < levels; level++)
            {
                Vector3 axis = Vector3.zero;
                for (int i = 0; i < sides * 2; i++) axis += kit.points[first + level * sides + i] / (sides * 2);
                for (int i = 0; i < sides; i++)
                {
                    int a = first + level * sides + i;
                    int b = first + level * sides + (i + 1) % sides;
                    int c = b + sides;
                    int d = a + sides;
                    Vector3 outward = (kit.points[a] + kit.points[b] + kit.points[c] + kit.points[d]) * 0.25f - axis;
                    if (((level + i) & 1) == 0)
                    {
                        kit.Facing(a, d, c, outward);
                        kit.Facing(a, c, b, outward);
                        kit.Shell(a, d, c, outward);
                        kit.Shell(a, c, b, outward);
                    }
                    else
                    {
                        kit.Facing(a, d, b, outward);
                        kit.Facing(b, d, c, outward);
                        kit.Shell(a, d, b, outward);
                        kit.Shell(b, d, c, outward);
                    }
                }
            }
        }

        static bool Rim(CavernGround ground, Vector2 center, Vector2 way, out Vector3 rim)
        {
            float low = ground.height(center.x, center.y);
            rim = Vector3.zero;
            for (float reach = 14f; reach < 52f; reach += 1.5f)
            {
                Vector2 here = center + way * reach;
                float now = ground.height(here.x, here.y);
                Vector2 next = center + way * (reach + 6f);
                if (now < low + 12f || ground.height(next.x, next.y) > now + 1.1f) continue;
                rim = new Vector3(here.x, now, here.y) + new Vector3(way.x, 0f, way.y) * 4.5f;
                rim.y = Mathf.Max(now, ground.height(rim.x, rim.z));
                return true;
            }
            return false;
        }

        static void Span(CavernGround ground, List<CavernLots.Arch> picked, int seed)
        {
            Vector2[] line = ground.shape.cavernChasm;
            for (int k = 0; k < 24; k++)
            {
                Vector2 center = ground.shape.PlanToWorld(100f, 338f + (k % 2 == 0 ? k : -k) * 1.5f);
                int near = 0;
                for (int i = 1; i < line.Length; i++) if ((line[i] - center).sqrMagnitude < (line[near] - center).sqrMagnitude) near = i;
                Vector2 way = (line[Mathf.Min(line.Length - 1, near + 1)] - line[Mathf.Max(0, near - 1)]).normalized;
                center = line[near];
                var side = new Vector2(-way.y, way.x);
                if (!Rim(ground, center, side, out Vector3 a) || !Rim(ground, center, -side, out Vector3 b)) continue;
                if (Mathf.Abs(a.y - b.y) > 9f || ground.blocked(a.x, a.z, 3f) || ground.blocked(b.x, b.z, 3f)) continue;
                picked.Add(new CavernLots.Arch { left = new Vector2(a.x, a.z), right = new Vector2(b.x, b.z), center = center, seed = seed, span = true });
                return;
            }
        }

        static void Deck(StoneKit kit, CavernGround ground, Vector3 a, Vector3 b, float width, int seed)
        {
            Vector3 flat = b - a;
            flat.y = 0f;
            int levels = Mathf.Max(8, Mathf.RoundToInt(flat.magnitude / 4f));
            const int sides = 9;
            Vector3 way = flat.normalized;
            Vector3 beside = Vector3.Cross(Vector3.up, way);
            int first = kit.points.Count;
            for (int level = 0; level <= levels; level++)
            {
                float t = level / (float)levels;
                float end = Mathf.Abs(t * 2f - 1f);
                Vector3 middle = Vector3.Lerp(a, b, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 2.4f - Mathf.Pow(end, 10f) * 0.5f);
                middle += beside * (Mathf.Sin(t * 5.3f + seed % 7) * 1.4f * (1f - end));
                float half = width * 0.5f * (1f + 0.85f * Mathf.Pow(end, 5f)) * (0.9f + 0.24f * WorldNoise.Hash01(seed, level, 2));
                float deep = 2.6f + 9.5f * Mathf.Pow(end, 2.4f);
                StoneTone tone = ground.Tone(middle.x, middle.y, middle.z, seed + level);
                float[] across = { -1f, -0.45f, 0.45f, 1f, 1.08f, 0.62f, 0f, -0.62f, -1.08f };
                float[] drop = { -0.08f, 0.03f, 0.03f, -0.08f, -0.34f, -0.9f, -1.06f, -0.9f, -0.34f };
                for (int i = 0; i < sides; i++)
                {
                    float chip = WorldNoise.Hash01(seed, level * 17 + i, 5) - 0.5f;
                    float down = i < 4 ? drop[i] * 1.2f + chip * 0.1f : drop[i] * deep * (1f + chip * 0.3f);
                    kit.Point(middle + beside * (across[i] * half * (i < 4 ? 1f : 1f + chip * 0.2f)) + Vector3.up * down, tone, i < 4 ? 1f : 0.75f);
                }
            }
            Skin(kit, first, levels + 1, sides, false);
            for (int i = 0; i < 9; i++)
            {
                float t = 0.16f + 0.085f * i;
                Vector3 under = Vector3.Lerp(a, b, t) + beside * ((WorldNoise.Hash01(seed, i, 21) - 0.5f) * width * 0.6f);
                under.y += Mathf.Sin(t * Mathf.PI) * 2.4f - 2.2f - 9.5f * Mathf.Pow(Mathf.Abs(t * 2f - 1f), 2.4f);
                CavernVault.Hang(kit, ground, under, 3f + 7f * WorldNoise.Hash01(seed, i, 22), 0.8f, seed + i);
            }
        }
    }
}
