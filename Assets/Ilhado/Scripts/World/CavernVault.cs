using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class CavernVault
    {
        const int columnsAround = 11;
        const int hangsAround = 7;
        const int drawsEach = 8;
        const float wallTurn = 15f;

        static float Next(System.Random random, float low, float high) => low + (float)random.NextDouble() * (high - low);

        static StoneTone RoofTone(CavernGround ground, float x, float z, int roll, float bright)
        {
            StoneTone tone = ground.Tone(x, 120f, z, roll);
            tone.rock = Color.Lerp(tone.rock, Palette.ColorOf(Swatch.CavernRockDark), 0.35f) * bright;
            tone.rock.a = 1f;
            tone.moss = 0f;
            tone.vein = 0f;
            return tone;
        }

        public static int Roof(StoneKit kit, CavernGround ground, int i, int j, float step, Func<float, float, float> roof)
        {
            float x = i * step;
            float z = j * step;
            float chipX = (WorldNoise.Hash01(i, j, ground.seed + 611) - 0.5f) * step * 0.5f;
            float chipZ = (WorldNoise.Hash01(i, j, ground.seed + 612) - 0.5f) * step * 0.5f;
            float height = roof(x + chipX, z + chipZ) + (WorldNoise.Hash01(i, j, ground.seed + 613) - 0.5f) * 3.4f;
            float rib = ground.shape.VaultRib(x + chipX, z + chipZ);
            StoneTone tone = RoofTone(ground, x, z, unchecked(i * 733 + j * 9199), Mathf.Lerp(0.8f, 1.15f, rib));
            return kit.Point(new Vector3(x + chipX, height, z + chipZ), tone, 1f);
        }

        public static void Hang(StoneKit kit, CavernGround ground, Vector3 root, float length, float radius, int seed, bool solid = false)
        {
            int levels = length > 30f ? 6 : length > 14f ? 5 : 4;
            var centers = new Vector3[levels];
            var radii = new float[levels];
            float swayX = (WorldNoise.Hash01(seed, 1, 5) - 0.5f) * 0.14f;
            float swayZ = (WorldNoise.Hash01(seed, 2, 5) - 0.5f) * 0.14f;
            for (int level = 0; level < levels; level++)
            {
                float t = level / (float)(levels - 1);
                float drop = Mathf.Pow(t, 1.18f) * length;
                centers[level] = root + new Vector3(swayX * drop, radius * 0.9f - drop, swayZ * drop);
                radii[level] = level == 0 ? radius * 1.95f : Mathf.Max(0.05f, radius * Mathf.Pow(1f - t, 0.85f) * (1f + 0.16f * Mathf.Sin(t * 9f + seed)));
            }
            StoneTone tone = RoofTone(ground, root.x, root.z, seed, 0.95f);
            StoneTone tip = StoneKit.Shade(tone, 1.5f);
            tone.vein *= 0.5f;
            kit.Rings(centers, radii, length > 40f ? 8 : length > 16f ? 7 : 5, seed, tone, tip, 0.26f, false, false, solid);
        }

        public static void Stalactites(CavernGround ground, int worldSeed, Func<float, float, float> roof, Func<float, float, StoneKit> kitAt)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 5151));
            for (int k = 0; k < 210; k++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 560f;
                float size = (float)random.NextDouble();
                float bunch = Next(random, 4f, 13f);
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                int count = 5 + random.Next(9);
                if (reach < 46f) continue;
                float great = Mathf.Lerp(16f, 74f, Mathf.Pow(size, 2.2f));
                for (int n = 0; n < count; n++)
                {
                    float away = n == 0 ? 0f : bunch * Next(random, 0.5f, 2.6f);
                    float turn = Next(random, 0f, Mathf.PI * 2f);
                    float share = n == 0 ? 1f : Next(random, 0.2f, 0.72f);
                    float px = x + Mathf.Cos(turn) * away;
                    float pz = z + Mathf.Sin(turn) * away;
                    int seed = random.Next();
                    float top = roof(px, pz);
                    float free = top - Mathf.Max(Mathf.Max(0f, ground.height(px, pz)) + 58f, ground.shape.OpenBelow(px, pz));
                    float length = Mathf.Min(great * share, free);
                    if (length < 5f) continue;
                    Hang(kitAt(px, pz), ground, new Vector3(px, top, pz), length, Mathf.Clamp(length * 0.105f + 0.7f, 1.1f, 7.6f), seed);
                }
            }
        }

        public static void Curtain(CavernGround ground, int worldSeed, Func<float, float, float> roof, Func<float, float, StoneKit> kitAt)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 5252));
            float turn = 0f;
            while (turn < 360f)
            {
                float radians = turn * Mathf.Deg2Rad;
                var way = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
                float foot = 560f;
                float floor = ground.height(way.x * 500f, way.y * 500f);
                for (float reach = 500f; reach < 625f; reach += 5f)
                {
                    float now = ground.height(way.x * reach, way.y * reach);
                    foot = reach;
                    if (now > floor + 26f && reach > 540f) break;
                    if (now < floor + 12f) floor = now;
                }
                for (int row = 0; row < 2; row++)
                {
                    float reach = foot + (row == 0 ? Next(random, 6f, 13f) : Next(random, 22f, 34f));
                    float side = Next(random, -5f, 5f);
                    float radius = row == 0 ? Next(random, 5.5f, 10.5f) : Next(random, 9f, 15f);
                    float tall = (float)random.NextDouble();
                    int seed = random.Next();
                    float x = way.x * reach - way.y * side;
                    float z = way.y * reach + way.x * side;
                    float low = ground.height(x, z) - 9f;
                    float top = roof(x, z) + 14f;
                    if (ground.blocked(x, z, row == 0 ? radius * 0.75f : -1f)) continue;
                    bool broken = row == 0 && tall < 0.45f;
                    if (broken) top = Mathf.Lerp(low + 26f, top, 0.25f + tall);
                    if (top - low < 24f) continue;
                    Pillar(kitAt(x, z), ground, new Vector3(x, low, z), top - low, radius, seed, broken ? 0.86f : 1.55f, 1.12f, 8, true);
                }
                turn += wallTurn / 600f * Mathf.Rad2Deg * Next(random, 0.7f, 1.3f);
            }
        }

        public static void Pillar(StoneKit kit, CavernGround ground, Vector3 foot, float height, float radius, int seed, float crown, float base01, int sides, bool wall)
        {
            int levels = Mathf.Clamp(Mathf.RoundToInt(height / 24f) + 3, 5, 10);
            var centers = new Vector3[levels];
            var radii = new float[levels];
            float bendX = (WorldNoise.Hash01(seed, 3, 5) - 0.5f) * radius * 0.7f;
            float bendZ = (WorldNoise.Hash01(seed, 4, 5) - 0.5f) * radius * 0.7f;
            for (int level = 0; level < levels; level++)
            {
                float t = level / (float)(levels - 1);
                float flare = Mathf.Lerp(base01, 1f, Mathf.Clamp01(t * 4f)) * Mathf.Lerp(1f, crown, Mathf.Pow(Mathf.Clamp01((t - 0.62f) / 0.38f), 1.8f));
                centers[level] = foot + new Vector3(bendX * Mathf.Sin(t * 3.1f), height * t, bendZ * Mathf.Sin(t * 2.3f + 1f));
                radii[level] = radius * flare * (0.92f + 0.16f * WorldNoise.Hash01(seed, level + 20, 5));
            }
            StoneTone tone = ground.Tone(foot.x, foot.y + height * 0.4f, foot.z, seed);
            if (wall) tone.moss *= 0.5f;
            StoneTone tip = RoofTone(ground, foot.x, foot.z, seed + 1, 1f);
            tip.vein = tone.vein;
            kit.Rings(centers, radii, sides, seed, tone, tip, 0.2f, false, crown < 1f, !wall);
        }

        public static void Pick(CavernGround ground, int worldSeed, CavernLots lots)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 5353));
            for (int k = 0; k < 900 && lots.pillars.Count < 9; k++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Next(random, 215f, 545f);
                float radius = Next(random, 7f, 13.5f);
                int seed = random.Next();
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                if (ground.blocked(x, z, radius * 1.9f + 9f)) continue;
                bool near = false;
                for (int i = 0; i < lots.pillars.Count; i++) near |= (lots.pillars[i].center - new Vector2(x, z)).sqrMagnitude < 150f * 150f;
                for (int i = 0; i < lots.arches.Count; i++) near |= (lots.arches[i].center - new Vector2(x, z)).sqrMagnitude < 62f * 62f;
                if (near) continue;
                float low = ground.height(x, z);
                float high = low;
                for (int i = 0; i < 8; i++)
                {
                    float edge = ground.height(x + Mathf.Cos(i * 0.785f) * radius * 1.5f, z + Mathf.Sin(i * 0.785f) * radius * 1.5f);
                    low = Mathf.Min(low, edge);
                    high = Mathf.Max(high, edge);
                }
                if (high - low > 9f) continue;
                var lot = new CavernLots.Pillar { center = new Vector2(x, z), radius = radius, seed = seed, draws = new float[columnsAround * drawsEach], tags = new int[columnsAround] };
                for (int n = 0; n < columnsAround; n++)
                {
                    int at = n * drawsEach;
                    lot.draws[at] = Next(random, 0f, Mathf.PI * 2f);
                    lot.draws[at + 1] = radius * Next(random, 1.15f, 2f);
                    lot.draws[at + 2] = Next(random, 1.4f, 3.6f);
                    lot.draws[at + 3] = Next(random, 2.5f, 17f) * (2.3f - lot.draws[at + 1] / radius);
                    lot.tags[n] = random.Next();
                    lot.draws[at + 4] = Next(random, -0.3f, 0.3f);
                    lot.draws[at + 5] = Next(random, -0.3f, 0.3f);
                    if (n >= hangsAround) continue;
                    lot.draws[at + 6] = Next(random, 8f, 34f);
                    lot.draws[at + 7] = Next(random, 1.4f, 3.4f);
                }
                lots.pillars.Add(lot);
            }
        }

        public static void Pillars(CavernGround ground, CavernLots lots, Func<float, float, float> roof, Func<float, float, StoneKit> kitAt, List<Vector4> stood)
        {
            foreach (CavernLots.Pillar lot in lots.pillars)
            {
                float x = lot.center.x;
                float z = lot.center.y;
                float radius = lot.radius;
                if (ground.inPiece(x, z, radius * 1.3f)) continue;
                float low = ground.height(x, z);
                for (int i = 0; i < 8; i++) low = Mathf.Min(low, ground.height(x + Mathf.Cos(i * 0.785f) * radius * 1.5f, z + Mathf.Sin(i * 0.785f) * radius * 1.5f));
                float top = roof(x, z);
                stood.Add(new Vector4(x, low, z, radius));
                StoneKit kit = kitAt(x, z);
                for (int i = 0; i < 9; i++) kit.seats.Add(new Vector4(x + (i == 8 ? 0f : Mathf.Cos(i * 0.785f) * radius * 0.95f), low, z + (i == 8 ? 0f : Mathf.Sin(i * 0.785f) * radius * 0.95f), radius * 0.62f));
                Pillar(kit, ground, new Vector3(x, low - 5f, z), top - low + 17f, radius, lot.seed, 2.3f, 1.75f, 10, false);
                for (int n = 0; n < columnsAround; n++)
                {
                    int at = n * drawsEach;
                    float turn = lot.draws[at];
                    float size = lot.draws[at + 2];
                    float tall = lot.draws[at + 3];
                    int tag = lot.tags[n];
                    float px = x + Mathf.Cos(turn) * lot.draws[at + 1];
                    float pz = z + Mathf.Sin(turn) * lot.draws[at + 1];
                    float under = ground.height(px, pz) - 2f;
                    if (!ground.onRoad(px, pz, size + 1.5f) && !ground.inPiece(px, pz, size)) kit.Column(new StoneKit.Prism { foot = new Vector3(px, under, pz), height = tall + 2f, radius = size, yaw = turn, taper = 1.3f, bevel = size * 0.3f, lean = new Vector2(-Mathf.Cos(turn), -Mathf.Sin(turn)) * tall * 0.06f, tilt = new Vector2(lot.draws[at + 4], lot.draws[at + 5]), sides = 6, seed = tag, dark = 0.6f, solid = true }, ground.Tone(px, under, pz, tag));
                    if (n < hangsAround) Hang(kit, ground, new Vector3(px, roof(px, pz), pz), lot.draws[at + 6], lot.draws[at + 7], tag);
                }
            }
        }

        public static void Mouth(StoneKit kit, CavernGround ground, CavernCascade fall, int seed)
        {
            var side = new Vector2(-fall.inward.y, fall.inward.x);
            float yaw = Mathf.Atan2(side.y, side.x);
            var back = new Vector3(-fall.inward.x, 0f, -fall.inward.y);
            var along = new Vector3(side.x, 0f, side.y);
            StoneTone tone = ground.Tone(fall.lip.x, fall.lip.y, fall.lip.z, seed);
            tone.moss = 0.4f;
            float half = fall.width * 0.62f;
            for (int k = -1; k <= 1; k += 2)
            {
                float tall = 21f + 7f * WorldNoise.Hash01(seed, k + 3, 5);
                Vector3 foot = fall.lip + along * (k * (half + 3.4f)) + back * 1.5f - Vector3.up * 12f;
                kit.Column(new StoneKit.Prism { foot = foot, height = tall, radius = 4.6f, yaw = yaw, taper = 1.15f, bevel = 0.7f, lean = side * (-k * 1.6f), tilt = side * (-k * 0.2f), sides = 7, seed = seed + k, dark = 0.5f, capped = true }, tone);
            }
            kit.Column(new StoneKit.Prism { foot = fall.lip + back * 3.4f + Vector3.up * 6.4f, height = 9f, radius = 5f, stretch = 1f + half / 5f, yaw = yaw, taper = 0.86f, bevel = 0.8f, sides = 8, seed = seed + 7, dark = 0.35f, capped = true }, tone);
            kit.Column(new StoneKit.Prism { foot = fall.lip + back * 4.6f - Vector3.up * 9.5f, height = 9.2f, radius = 5.2f, stretch = half / 5f + 0.25f, yaw = yaw, taper = 0.7f, bevel = 0.5f, sides = 8, seed = seed + 9, dark = 0.4f, capped = true }, tone);
            kit.Column(new StoneKit.Prism { foot = fall.lip + back * 11f - Vector3.up * 6f, height = 18f, radius = 5f, stretch = 1f + half / 5f, yaw = yaw, taper = 1f, bevel = 0.5f, sides = 7, seed = seed + 13, dark = 0.1f }, StoneKit.Shade(tone, 0.16f));
        }

        public static void Stones(StoneKit kit, CavernGround ground, CavernCascade fall, int seed)
        {
            StoneTone tone = ground.Tone(fall.foot.x, fall.foot.y, fall.foot.z, seed);
            tone.moss = 0.15f;
            for (int i = 0; i < CavernWaters.stones; i++)
            {
                Vector4 stone = CavernWaters.Stone(fall, i, ground.seed);
                float turn = WorldNoise.Hash01(i, seed, 41) * 6.28f;
                kit.Column(new StoneKit.Prism { foot = new Vector3(stone.x, stone.y - 2.2f, stone.z), height = 2.2f, radius = stone.w * 1.25f, stretch = 1.15f, yaw = turn, taper = 0.62f, bevel = stone.w * 0.34f, tilt = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * 0.14f, sides = 6, seed = seed + i * 3, dark = 0.35f, solid = true, capped = true }, StoneKit.Shade(tone, 0.25f));
            }
        }

        public static void Shaft(StoneKit kit, CavernGround ground, Func<float, float, float> roof)
        {
            const int sides = 18;
            float[] reach = { 27f, 19f, 13.5f, 11.4f, 10.6f };
            float[] rise = { -1.2f, 2.5f, 9f, 20f, 40f };
            float middle = roof(0f, 0f);
            int first = kit.points.Count;
            for (int level = 0; level < reach.Length; level++)
            {
                StoneTone tone = RoofTone(ground, 3f, 5f, level, 1f);
                tone.rock = Color.Lerp(tone.rock, new Color(0.62f, 0.72f, 0.8f), level * 0.2f);
                for (int i = 0; i < sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides;
                    float ragged = reach[level] * (0.88f + 0.24f * WorldNoise.Hash01(i, level, ground.seed + 88));
                    float x = Mathf.Cos(angle) * ragged;
                    float z = Mathf.Sin(angle) * ragged;
                    float height = level == 0 ? roof(x, z) + rise[level] : middle + rise[level] + (WorldNoise.Hash01(i, level, ground.seed + 89) - 0.5f) * 3f;
                    kit.Point(new Vector3(x, height, z), tone, 1f);
                }
            }
            for (int level = 0; level + 1 < reach.Length; level++)
            {
                for (int i = 0; i < sides; i++)
                {
                    int a = first + level * sides + i;
                    int b = first + level * sides + (i + 1) % sides;
                    int c = b + sides;
                    int d = a + sides;
                    Vector3 inward = -(kit.points[a] + kit.points[c]) * 0.5f;
                    inward.y = level == 0 ? -20f : 0f;
                    kit.Facing(a, b, c, inward);
                    kit.Facing(a, c, d, inward);
                }
            }
        }

        public struct Star
        {
            public Vector3 position;
            public Vector3 other;
            public float size;
            public float phase;
            public Color tint;
            public bool thread;
        }

        static Color StarTint(CavernGround ground, float x, float z, float roll)
        {
            if (ground.shape.NadirAt(x, z) > 0.3f) return Palette.ColorOf(Swatch.NadirRed);
            if (ground.shape.GeodeAt(x, z) > 0.35f) return Color.Lerp(Palette.ColorOf(Swatch.GeodePink), Palette.ColorOf(Swatch.LumeViolet), roll);
            if (ground.shape.FungusAt(x, z) > 0.4f && roll > 0.4f) return Palette.ColorOf(Swatch.FungusGlow);
            return roll < 0.4f ? Palette.ColorOf(Swatch.LumeWhite) : roll < 0.72f ? Palette.ColorOf(Swatch.LumeCyan) : roll < 0.93f ? Palette.ColorOf(Swatch.LumeBlue) : Palette.ColorOf(Swatch.LumeViolet);
        }

        public static void Stars(CavernGround ground, int worldSeed, Func<float, float, float> roof, List<Star> stars)
        {
            var random = new System.Random(WorldNoise.Combine(worldSeed, 5454));
            stars.Add(new Star { position = new Vector3(0f, roof(0f, 0f) + 27f, 0f), size = 6.4f, phase = 0.4f, tint = new Color(0.82f, 0.93f, 1f) });
            for (int k = 0; k < 760; k++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 575f;
                float size = Mathf.Lerp(0.3f, 1.05f, Mathf.Pow((float)random.NextDouble(), 4f));
                float phase = Next(random, 0f, 6.28f);
                float roll = (float)random.NextDouble();
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                if (reach < 26f) continue;
                stars.Add(new Star { position = new Vector3(x, roof(x, z) - 2.2f, z), size = size, phase = phase, tint = StarTint(ground, x, z, roll) });
            }
            for (int k = 0; k < 34; k++)
            {
                float angle = Next(random, 0f, Mathf.PI * 2f);
                float reach = Mathf.Sqrt((float)random.NextDouble()) * 500f;
                float heading = Next(random, 0f, Mathf.PI * 2f);
                int count = 5 + random.Next(5);
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                Vector3 before = Vector3.zero;
                Color tint = StarTint(ground, x, z, Next(random, 0f, 0.8f));
                for (int n = 0; n < count; n++)
                {
                    float size = Next(random, 0.7f, 1.6f);
                    float phase = k * 1.7f + n * 0.55f;
                    float turn = Next(random, -1.15f, 1.15f);
                    float stride = Next(random, 15f, 34f);
                    if (x * x + z * z < 28f * 28f || x * x + z * z > 560f * 560f) break;
                    var here = new Vector3(x, roof(x, z) - 5f, z);
                    stars.Add(new Star { position = here, size = size, phase = phase, tint = tint });
                    if (n > 0) stars.Add(new Star { position = before, other = here, size = 0.13f, phase = phase, tint = tint, thread = true });
                    if (n > 1 && n % 4 == 3)
                    {
                        float side = heading + 1.4f;
                        var branch = new Vector3(x + Mathf.Cos(side) * 17f, 0f, z + Mathf.Sin(side) * 17f);
                        branch.y = roof(branch.x, branch.z) - 5f;
                        stars.Add(new Star { position = branch, size = size * 0.8f, phase = phase + 0.5f, tint = tint });
                        stars.Add(new Star { position = here, other = branch, size = 0.13f, phase = phase + 0.5f, tint = tint, thread = true });
                    }
                    before = here;
                    heading += turn;
                    x += Mathf.Cos(heading) * stride;
                    z += Mathf.Sin(heading) * stride;
                }
            }
        }
    }
}
