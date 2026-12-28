using System;
using UnityEngine;

namespace Ilhado
{
    public sealed class CavernGround
    {
        public TerrainShape shape;
        public WorldNoise noise;
        public int seed;
        public Func<float, float, float> height;
        public Func<float, float, float, bool> blocked;
        public Func<float, float, float, bool> crowded;
        public Func<float, float, float, bool> inPiece;
        public Func<float, float, float, bool> onRoad;

        public StoneTone Tone(float x, float y, float z, int roll)
        {
            float wave = noise.Sample01(x * 0.013f + 41f, z * 0.013f + 13f);
            float chance = Mathf.Clamp01(noise.Sample01(x * 0.052f + 7f, z * 0.052f + y * 0.021f + 29f) + (WorldNoise.Hash01(roll, 3, seed + 77) - 0.5f) * 0.16f);
            Color rock = Color.Lerp(Palette.ColorOf(Swatch.CavernRockDark), Palette.ColorOf(Swatch.CavernRock), Mathf.Clamp01(wave * 1.5f - 0.35f + (chance - 0.5f) * 0.7f));
            rock = Color.Lerp(rock, Palette.ColorOf(Swatch.CavernRockLight), 0.5f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.62f, 0.9f, chance)));
            var tone = new StoneTone { rock = rock, moss = 0.75f, vein = 0f, layer = 1f };
            float geode = shape.GeodeAt(x, z);
            float fungus = shape.FungusAt(x, z);
            float nadir = shape.NadirAt(x, z);
            if (geode > 0f)
            {
                tone.rock = Color.Lerp(tone.rock, Color.Lerp(Palette.ColorOf(Swatch.CavernRockDark), Palette.ColorOf(Swatch.GeodePurple), 0.26f + chance * 0.2f), geode * 0.85f);
                tone.moss *= 1f - geode * 0.8f;
                tone.vein = geode * 0.8f;
            }
            if (fungus > 0f)
            {
                tone.rock = Color.Lerp(tone.rock, Color.Lerp(Palette.ColorOf(Swatch.CavernRockDark), Palette.ColorOf(Swatch.CavernMossDark), 0.55f), fungus * 0.7f);
                tone.moss = Mathf.Lerp(tone.moss, 1f, fungus);
            }
            if (nadir > 0f)
            {
                tone.rock = Color.Lerp(tone.rock, Color.Lerp(Palette.ColorOf(Swatch.NadirCrust), Palette.ColorOf(Swatch.NadirRedDark), chance * 0.4f), nadir);
                tone.moss *= 1f - nadir;
            }
            float wet = Mathf.Clamp01(1f - (y - 0.4f) / 3.2f);
            tone.rock = Color.Lerp(tone.rock, tone.rock * 0.62f, wet);
            tone.rock.a = 1f;
            return tone;
        }
    }

    public static class CavernCrags
    {
        const float giantStep = 9.2f;
        const float greatStep = 5.3f;
        const float ledgeStep = 4.6f;
        const float smallStep = 3f;
        const float edge = 640f;

        struct Seat
        {
            public float x;
            public float z;
            public float here;
            public float low;
            public float high;
            public float grade;
            public Vector2 uphill;
            public float roll;
            public float other;
            public int tag;
        }

        public static void Fill(StoneKit kit, CavernGround ground, float minX, float minZ, float size)
        {
            for (int layer = 0; layer < 4; layer++)
            {
                float step = layer == 0 ? giantStep : layer == 1 ? greatStep : layer == 2 ? ledgeStep : smallStep;
                int lastI = Mathf.CeilToInt((minX + size) / step);
                int lastJ = Mathf.CeilToInt((minZ + size) / step);
                int salt = ground.seed + 501 + layer * 137;
                for (int j = Mathf.CeilToInt(minZ / step); j < lastJ; j++)
                {
                    for (int i = Mathf.CeilToInt(minX / step); i < lastI; i++)
                    {
                        float x = (i + (WorldNoise.Hash01(i, j, salt) - 0.5f) * 0.74f) * step;
                        float z = (j + (WorldNoise.Hash01(i, j, salt + 1) - 0.5f) * 0.74f) * step;
                        if (x * x + z * z > edge * edge) continue;
                        float probe = layer == 0 ? 8f : layer == 1 ? 5f : layer == 2 ? 4.4f : 3f;
                        Seat seat = Sit(ground, x, z, probe);
                        if (seat.high < -1.5f) continue;
                        seat.roll = WorldNoise.Hash01(i, j, salt + 2);
                        seat.other = WorldNoise.Hash01(i, j, salt + 3);
                        seat.tag = unchecked(i * 7349 + j * 91193 + salt);
                        float drop = seat.high - seat.low;
                        if (layer == 0 && drop > 20f && seat.grade > 1.2f) Giant(kit, ground, seat);
                        else if (layer == 1 && drop > 11.5f && seat.grade > 1.15f) Great(kit, ground, seat);
                        else if (layer == 2 && drop > 4.6f && drop < 17f && seat.grade > 0.86f) Ledge(kit, ground, seat);
                        else if (layer == 3) Rubble(kit, ground, seat);
                    }
                }
            }
        }

        static Seat Sit(CavernGround ground, float x, float z, float probe)
        {
            float east = ground.height(x + probe, z);
            float west = ground.height(x - probe, z);
            float north = ground.height(x, z + probe);
            float south = ground.height(x, z - probe);
            var slope = new Vector2(east - west, north - south) / (probe * 2f);
            float grade = slope.magnitude;
            return new Seat { x = x, z = z, here = ground.height(x, z), low = Mathf.Min(Mathf.Min(east, west), Mathf.Min(north, south)), high = Mathf.Max(Mathf.Max(east, west), Mathf.Max(north, south)), grade = grade, uphill = slope / Mathf.Max(grade, 0.001f) };
        }

        static void Giant(StoneKit kit, CavernGround ground, Seat seat)
        {
            float radius = Mathf.Lerp(4.4f, 7.6f, seat.roll * seat.roll);
            if (ground.crowded(seat.x, seat.z, radius)) return;
            float top = Mathf.Lerp(seat.here, seat.high, 0.25f + 0.75f * seat.other) + Mathf.Lerp(-2.5f, 5.5f, seat.roll);
            Stand(kit, ground, seat, radius, top, seat.low - 5f, 0.012f, 7 + (int)(seat.other * 2.99f));
        }

        static void Great(StoneKit kit, CavernGround ground, Seat seat)
        {
            float radius = Mathf.Lerp(2.3f, 3.9f, seat.roll * seat.roll);
            if (ground.crowded(seat.x, seat.z, radius)) return;
            float top = Mathf.Lerp(seat.here, seat.high, seat.other * seat.other * 0.9f) + Mathf.Lerp(0.2f, 3.4f, seat.roll * seat.roll);
            Stand(kit, ground, seat, radius, top, seat.low - 3f, 0.02f, 5 + (int)(seat.other * 2.99f));
        }

        static void Stand(StoneKit kit, CavernGround ground, Seat seat, float radius, float top, float foot, float back, int sides)
        {
            float height = top - foot;
            if (height < 2.5f) return;
            kit.Column(new StoneKit.Prism
            {
                foot = new Vector3(seat.x, foot, seat.z),
                height = height,
                radius = radius,
                yaw = seat.other * 6.2831853f,
                taper = 1.06f + 0.12f * seat.roll,
                bevel = radius * Mathf.Lerp(0.08f, 0.2f, seat.other),
                lean = seat.uphill * (back * height) + new Vector2(seat.roll - 0.5f, seat.other - 0.5f) * 0.7f,
                tilt = new Vector2(seat.roll - 0.5f, seat.other - 0.5f) * 0.4f - seat.uphill * 0.1f,
                sides = sides,
                seed = seat.tag,
                dark = 0.6f,
                solid = true
            }, ground.Tone(seat.x, seat.here, seat.z, seat.tag));
        }

        static void Ledge(StoneKit kit, CavernGround ground, Seat seat)
        {
            float radius = Mathf.Lerp(2.7f, 4.6f, seat.roll * seat.roll);
            if (ground.crowded(seat.x, seat.z, radius)) return;
            const float thick = 3.4f;
            float wave = ground.noise.Sample(seat.x * 0.012f + 19f, seat.z * 0.012f + 47f) * 4f;
            int layer = Mathf.FloorToInt((seat.here + wave) / thick + 0.35f);
            float strength = WorldNoise.Hash01(layer, 11, ground.seed);
            float level = layer * thick - wave + (WorldNoise.Hash01(layer, 13, ground.seed) - 0.5f) * 1.2f + (seat.other - 0.5f) * 0.5f;
            level = Mathf.Clamp(level, seat.here - 0.4f, seat.high + 0.7f);
            float push = Mathf.Lerp(-0.2f, 1.9f, strength);
            float stretch = Mathf.Lerp(1.2f, 1.9f, seat.other);
            var along = new Vector2(-seat.uphill.y, seat.uphill.x) * (radius * stretch * 0.8f);
            Vector2 front = new Vector2(seat.x, seat.z) - seat.uphill * (push + radius);
            float under = Mathf.Min(ground.height(front.x, front.y), Mathf.Min(ground.height(front.x + along.x, front.y + along.y), ground.height(front.x - along.x, front.y - along.y)));
            float height = Mathf.Max(thick * 1.25f, level - Mathf.Min(seat.low, under) + 1f);
            if (height > 15f) return;
            Vector2 back = seat.uphill * Mathf.Min(height * 0.3f, 2.2f);
            kit.Column(new StoneKit.Prism
            {
                foot = new Vector3(seat.x - seat.uphill.x * push, level - height, seat.z - seat.uphill.y * push),
                height = height,
                radius = radius,
                stretch = stretch,
                yaw = Mathf.Atan2(seat.uphill.y, seat.uphill.x) + Mathf.PI * 0.5f + (seat.roll - 0.5f) * 0.5f,
                taper = 0.92f,
                shift = back,
                bevel = radius * 0.1f,
                tilt = new Vector2(seat.roll - 0.5f, seat.other - 0.5f) * 0.12f,
                sides = 6 + (int)(seat.roll * 2.99f),
                seed = seat.tag,
                dark = 0.66f,
                solid = true,
                capped = true
            }, ground.Tone(seat.x, level, seat.z, seat.tag));
        }

        static void Rubble(StoneKit kit, CavernGround ground, Seat seat)
        {
            if (seat.grade > 1.1f || seat.roll > 0.3f) return;
            float above = ground.height(seat.x + seat.uphill.x * 9f, seat.z + seat.uphill.y * 9f) - seat.here;
            float beside = Mathf.Max(ground.height(seat.x + 9f, seat.z), ground.height(seat.x - 9f, seat.z));
            beside = Mathf.Max(beside, Mathf.Max(ground.height(seat.x, seat.z + 9f), ground.height(seat.x, seat.z - 9f))) - seat.here;
            if (Mathf.Max(above, beside) < 9f) return;
            float radius = Mathf.Lerp(0.6f, 2.1f, Mathf.Pow(seat.other, 2.4f));
            if (ground.crowded(seat.x, seat.z, radius + 1.2f)) return;
            float turn = seat.other * 40f;
            kit.Column(new StoneKit.Prism
            {
                foot = new Vector3(seat.x, seat.low - 0.7f, seat.z),
                height = seat.here - seat.low + 0.7f + radius * Mathf.Lerp(0.5f, 1.3f, seat.roll / 0.3f),
                radius = radius,
                stretch = 1.25f,
                yaw = turn,
                taper = 1.1f,
                bevel = radius * 0.34f,
                tilt = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * 0.34f,
                sides = 5 + (seat.tag & 1),
                seed = seat.tag,
                dark = 0.6f,
                solid = radius > 1f
            }, ground.Tone(seat.x, seat.here, seat.z, seat.tag));
        }
    }
}
