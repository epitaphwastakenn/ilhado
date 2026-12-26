using System;
using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterPaint
    {
        const float halfGirth = 0.65f;
        const float briefSeam = 0.745f;

        static readonly float[] briefSide = { 8.8f, -0.6f, 9.3f, 0f, 11f, 1.8f, 17f, 6.2f, 25f, 9.3f, 33f, 9.8f, 41f, 7.6f, 47f, 3f, 49.8f, 0f, 50.3f, -0.6f };
        static readonly float[] briefLeg = { 0.2f, 0.6f, 0.65f, 0f, 3.6f, -2f, 8f, -3.6f, 12f, -4.3f, 15.5f, -4.6f, 19f, -4.8f, 23f, -4.8f, 27.5f, -4f, 30.2f, -2.1f, 32.05f, 0f, 32.5f, 0.6f };
        static readonly float[] highSide = { 6.9f, -0.6f, 7.3f, 0f, 9.4f, 2.8f, 14f, 8f, 22f, 13.4f, 32f, 15f, 41f, 12.2f, 48.5f, 5.8f, 53.5f, 0f, 54f, -0.6f };
        static readonly float[] highLeg = { 1.5f, 0.6f, 1.9f, 0f, 4.9f, -1.6f, 9f, -2.8f, 12f, -3.4f, 15.5f, -3.8f, 19f, -3.8f, 23f, -3.2f, 26.6f, -2f, 29.7f, 0f, 30.1f, 0.6f };

        [ThreadStatic] static Color ink;
        [ThreadStatic] static Color inkSoft;
        [ThreadStatic] static Color bare;

        static float Hash(int seed)
        {
            uint h = (uint)seed * 2654435761u;
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return (h & 0xFFFFFF) / 16777216f;
        }

        static float Hash(int seed, float from, float to) => from + (to - from) * Hash(seed);

        static Color HairInk(in CharacterProfile profile) => CharacterLook.Shade(profile.beardColor, 0.8f);

        static void Hairs(
            int seed,
            int count,
            float centerX,
            float centerY,
            float spreadX,
            float spreadY,
            float length,
            float angle
        )
        {
            count *= 2;
            for (int i = 0; i < count; i++)
            {
                float radius = Mathf.Sqrt(Hash(seed + i * 5));
                float turn = Hash(seed + i * 5 + 1) * Mathf.PI * 2f;
                float x = centerX + Mathf.Cos(turn) * radius * spreadX;
                float y = centerY + Mathf.Sin(turn) * radius * spreadY;
                float bend = angle + Hash(seed + i * 5 + 2, -17f, 17f);
                canvas.At(x, y, 0.01f, bend);
                float size = length * Hash(seed + i * 5 + 3, 0.6f, 1.05f);
                canvas.Taper(0.3f, 0.1f, 0f, 0f, size * 0.1f, -size * 0.5f, 0f, -size);
            }
        }

        static void PaintTorsoHair(in CharacterProfile profile)
        {
            int amount = profile[Trait.BodyHair];
            if (amount == 0) return;
            Color hair = HairInk(profile);
            if (amount == 1) Hairs(11, 14, 0f, 1.225f, 0.07f, 0.04f, 1.8f, 0f);
            else
            {
                float thick = amount >= 4 ? 1f : 0.7f;
                for (int layer = 0; layer < 3; layer++)
                {
                    canvas.At(0f, 1.226f, 0.0118f - layer * 0.0018f);
                    canvas.Smooth(0f, 4.6f, 2.6f, 4.8f, 5.4f, 4.6f, 8f, 2.6f, 8.4f, -0.4f, 6f, -2.6f, 3.4f, -3.2f, 1.6f, -5.6f, 0f, -8f, -1.6f, -5.6f, -3.4f, -3.2f, -6f, -2.6f, -8.4f, -0.4f, -8f, 2.6f, -5.4f, 4.6f, -2.6f, 4.8f);
                    canvas.Fill(hair, 0.17f * thick);
                }
                for (int k = -1; k <= 1; k += 2) Hairs(31 + k, Mathf.RoundToInt(52f * thick), k * 0.052f, 1.236f, 0.058f, 0.038f, 1.6f, k * 26f);
                Hairs(91, Mathf.RoundToInt(36f * thick), 0f, 1.196f, 0.03f, 0.05f, 1.7f, 0f);
            }
            canvas.Fill(hair, 0.78f);
            if (amount >= 3)
            {
                for (int layer = 0; layer < 2; layer++)
                {
                    canvas.At(0f, 1.05f, 0.0112f - layer * 0.003f);
                    canvas.Smooth(-1f, 11f, 1f, 11f, 1.5f, 4f, 3f, 0f, 2.4f, -6f, 3.6f, -10f, -3.6f, -10f, -2.4f, -6f, -3f, 0f, -1.5f, 4f);
                    canvas.Fill(hair, amount >= 4 ? 0.22f : 0.16f);
                }
                Hairs(211, amount >= 4 ? 46 : 30, 0f, 1.035f, 0.032f, 0.1f, 1.6f, 0f);
                canvas.Fill(hair, 0.78f);
            }
            if (amount < 4) return;
            for (int k = -1; k <= 1; k += 2)
            {
                Hairs(401, amount == 5 ? 90 : 40, k * halfGirth, 1.27f, 0.17f, 0.09f, 2f, 0f);
                Hairs(701, amount == 5 ? 60 : 16, k * halfGirth, 1f, 0.12f, 0.06f, 2f, 0f);
                Hairs(901 + k, amount == 5 ? 60 : 22, k * 0.17f, 1.12f, 0.13f, 0.13f, 2f, 0f);
            }
            canvas.Fill(hair, amount == 5 ? 0.85f : 0.65f);
        }

        static void PaintArmHair(in CharacterProfile profile)
        {
            int amount = profile[Trait.BodyHair];
            if (amount == 0) return;
            int count = amount == 5 ? 90 : amount == 4 ? 60 : amount >= 2 ? 32 : 14;
            Hairs(1201, count, 0f, 0.115f, 0.13f, 0.1f, 1.7f, 8f);
            if (amount >= 4) Hairs(1601, count / 2, 0f, 0.36f, 0.15f, 0.11f, 1.6f, 0f);
            canvas.Fill(HairInk(profile), 0.62f);
        }

        static void PaintLegHair(in CharacterProfile profile)
        {
            int amount = profile[Trait.BodyHair];
            if (amount == 0) return;
            int count = amount == 5 ? 150 : amount == 4 ? 100 : amount >= 2 ? 50 : 20;
            Hairs(2003, count, 0f, 0.27f, 0.25f, 0.14f, 1.9f, 0f);
            if (amount >= 3) Hairs(2503, count / 2, 0f, 0.56f, 0.25f, 0.11f, 1.8f, 0f);
            canvas.Fill(HairInk(profile), 0.62f);
        }

        static void PaintBuild(in CharacterProfile profile, Color skin)
        {
            Color shade = CharacterLook.Shade(skin, 0.84f);
            int body = profile[Trait.Body];
            canvas.At(0f, 1.035f);
            canvas.Oval(0f, 0f, 0.75f, 1.05f);
            canvas.Fill(CharacterLook.Shade(skin, 0.68f));
            if (body != 2 && body != 3 && body != 5) return;
            bool feminine = CharacterSilhouette.IsFeminine(profile);
            if (feminine && body == 5) return;
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.At(0f, 1.2f, 0.01f, 0f, k < 0);
                if (!feminine) canvas.Curve(0.5f, 1.1f, 1f, 2.2f, 2.4f, -0.4f, 7f, -2f, 12f, -1f, 15f, 2.4f);
                if (body == 5) continue;
                canvas.Line(0.55f, 1.2f, -7.2f, 6f, -7f);
                canvas.Line(0.55f, 1.2f, -11.2f, 6f, -11f);
                canvas.Curve(0.8f, 0.3f, 8.4f, -4f, 8f, -10f, 6.4f, -16f);
            }
            canvas.At(0f, 1.2f);
            if (body != 5) canvas.Taper(0.7f, 0.5f, 0f, 8f, 0f, -14.5f);
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.At(k * halfGirth, 1.2f);
                canvas.Taper(0.9f, 0.6f, 0f, 9f, 0f, -20f);
                canvas.Curve(0.8f, 0.2f, 3f, 8f, 7f, 2f, 9.5f, -5f);
                canvas.Curve(0.8f, 0.2f, -3f, 8f, -7f, 2f, -9.5f, -5f);
            }
            canvas.Fill(shade);
        }

        static void Fabric(in CharacterProfile profile, float from, float to)
        {
            canvas.Flood(profile.ColorOf(Trait.UnderwearColor), from, to);
            canvas.Clip(from, to);
            Print(profile, from, to);
            canvas.ClearClip();
        }

        static void Print(in CharacterProfile profile, float from, float to)
        {
            int pattern = profile[Trait.UnderwearPattern];
            if (pattern == 0) return;
            from = Mathf.Max(from, canvas.low);
            to = Mathf.Min(to, canvas.high);
            Color detail = profile.ColorOf(Trait.PatternColor);
            Color fabric = profile.ColorOf(Trait.UnderwearColor);
            float half = canvas.girth * 0.5f;
            bool motif = pattern != 1 && pattern != 2 && pattern != 5;
            int around = Mathf.Max(4, Mathf.RoundToInt(canvas.girth / (motif ? 0.076f : 0.052f)));
            float step = canvas.girth / around;
            float rowStep = motif ? 0.062f : 0.045f;
            int firstRow = Mathf.FloorToInt(from / rowStep) - 1;
            int lastRow = Mathf.CeilToInt(to / rowStep) + 1;
            switch (pattern)
            {
                case 1:
                    for (int r = Mathf.FloorToInt(from / 0.032f) - 1; r * 0.032f < to; r++)
                    {
                        canvas.At(0f, r * 0.032f, 1f);
                        canvas.Polygon(-half - 0.02f, 0f, half + 0.02f, 0f, half + 0.02f, 0.015f, -half - 0.02f, 0.015f);
                    }
                    canvas.Fill(detail);
                    return;
                case 2:
                    Columns(around, step, 0.22f, from, to);
                    canvas.Fill(detail);
                    return;
                case 5:
                    Columns(around, step, 0.26f, from, to);
                    canvas.Fill(detail, 0.45f);
                    for (int r = firstRow; r <= lastRow; r++)
                    {
                        canvas.At(0f, r * rowStep + 0.0105f, 1f);
                        canvas.Polygon(-half - 0.02f, 0f, half + 0.02f, 0f, half + 0.02f, 0.023f, -half - 0.02f, 0.023f);
                    }
                    canvas.Fill(detail, 0.45f);
                    return;
                case 7:
                    Blotches(3101, from, to, 1.15f);
                    canvas.Fill(CharacterLook.Shade(fabric, 0.62f));
                    Blotches(3301, from, to, 0.95f);
                    canvas.Fill(detail, 0.85f);
                    Blotches(3501, from, to, 0.65f);
                    canvas.Fill(CharacterLook.Shade(fabric, 0.38f));
                    return;
                case 10:
                    for (int k = 6; k >= 0; k--)
                    {
                        for (int s = -1; s <= 1; s++)
                        {
                            canvas.At(s * half + 0.03f, 0.84f);
                            float radius = 2f + k * 3.6f;
                            canvas.Star(0f, 0f, radius * 1.14f, radius * 0.88f, 13, k * 11f);
                        }
                        canvas.Fill(Color.Lerp(k % 2 == 0 ? detail : fabric, Color.HSVToRGB(Mathf.Repeat(0.12f + k * 0.17f, 1f), 0.6f, 0.95f), 0.45f));
                    }
                    return;
            }
            Motifs(pattern, firstRow, lastRow, around, step, rowStep);
            if (pattern == 11)
            {
                canvas.Fill(CharacterLook.Shade(detail, 0.25f));
                return;
            }
            if (pattern == 8)
            {
                canvas.Fill(CharacterLookColors.banana);
                Motifs(20, firstRow, lastRow, around, step, rowStep);
                canvas.Fill(CharacterLookColors.bananaTip);
                return;
            }
            canvas.Fill(detail);
            if (pattern != 9) return;
            Motifs(21, firstRow, lastRow, around, step, rowStep);
            canvas.Fill(fabric);
        }

        static void Columns(int around, float step, float width, float from, float to)
        {
            for (int c = 0; c < around; c++)
            {
                canvas.At(-canvas.girth * 0.5f + (c + 0.5f) * step, 0f, 1f);
                canvas.Polygon(-step * width, from, step * width, from, step * width, to, -step * width, to);
            }
        }

        static void Motifs(int pattern, int firstRow, int lastRow, int around, float step, float rowStep)
        {
            for (int r = firstRow; r <= lastRow; r++)
            {
                int shift = r & 1;
                for (int c = -shift; c <= around - shift; c++) Motif(pattern, -canvas.girth * 0.5f + (c + 0.25f + shift * 0.5f) * step, (r + 0.5f) * rowStep, r * 67 + (c + around) % around * 13);
            }
        }

        static void Motif(int pattern, float x, float y, int seed)
        {
            const float big = 0.0145f;
            switch (pattern)
            {
                case 3:
                    canvas.At(x, y, big);
                    canvas.Disc(0f, 0f, 1.15f);
                    return;
                case 4:
                    canvas.At(x, y, big);
                    canvas.Heart(0f, 0f, 1.45f);
                    return;
                case 6:
                    canvas.At(x, y, big);
                    canvas.Star(0f, 0f, 1.7f, 0.7f, 5);
                    return;
                case 8:
                    canvas.At(x, y, big, 24f);
                    canvas.Blade(1.15f, -1.7f, 0.85f, -0.7f, -0.35f, 0.7f, -0.35f, 1.7f, 0.85f);
                    return;
                case 9:
                    canvas.At(x, y, big);
                    canvas.Oval(0f, 0.25f, 1.3f, 1.12f);
                    canvas.Polygon(-0.72f, -0.5f, 0.72f, -0.5f, 0.6f, -1.45f, -0.6f, -1.45f);
                    return;
                case 20:
                    canvas.At(x, y, big, 24f);
                    canvas.Disc(-1.62f, 0.78f, 0.34f);
                    canvas.Disc(1.62f, 0.78f, 0.3f);
                    return;
                case 21:
                    canvas.At(x, y, big);
                    canvas.Disc(-0.52f, 0.12f, 0.4f);
                    canvas.Disc(0.52f, 0.12f, 0.4f);
                    return;
                default:
                    canvas.At(x + Hash(seed, -0.01f, 0.01f), y + Hash(seed + 1, -0.01f, 0.01f), big, Hash(seed + 2, 0f, 360f));
                    canvas.Smooth(1.45f, 0.2f, 0.7f, 1.3f, -0.8f, 1.15f, -1.4f, 0f, -0.85f, -1.05f, -0.5f, -0.4f, -0.62f, 0.2f, 0f, 0.62f, 0.62f, 0.1f);
                    canvas.Smooth(0.5f, -0.75f, 1.25f, -0.45f, 0.95f, -1.3f, 0.1f, -1.45f);
                    return;
            }
        }

        static void Blotches(int seed, float from, float to, float size)
        {
            int count = Mathf.CeilToInt(canvas.girth * (to - from) / 0.0085f) + 3;
            for (int i = 0; i < count; i++)
            {
                float x = Hash(seed + i * 7, -0.5f, 0.5f) * canvas.girth;
                float y = Hash(seed + i * 7 + 1, from, to);
                int copies = Mathf.Abs(x) > canvas.girth * 0.5f - 0.05f * size ? 2 : 1;
                for (int copy = 0; copy < copies; copy++)
                {
                    canvas.At(x - copy * Mathf.Sign(x) * canvas.girth, y, 0.01f * size, Hash(seed + i * 7 + 2, 0f, 360f));
                    canvas.Smooth(4.4f, 0.4f, 2.6f, 2.2f, 0.6f, 1.5f, -1.6f, 2.7f, -4f, 1f, -3.2f, -1.4f, -0.8f, -1.2f, 1f, -2.6f, 3.2f, -1.7f);
                }
            }
        }

        static void PaintBriefs(in CharacterProfile profile, Color skin)
        {
            int cut = profile[Trait.Underwear];
            Color fabric = profile.ColorOf(Trait.UnderwearColor);
            Color detail = profile.ColorOf(Trait.PatternColor);
            Color shade = CharacterLook.Shade(fabric, 0.76f);
            Fabric(profile, 0f, beltLow);
            if (cut == 1 || cut == 6)
            {
                float[] line = cut == 1 ? briefSide : highSide;
                for (int k = -1; k <= 1; k += 2)
                {
                    canvas.At(0f, briefSeam, 0.01f, 0f, k < 0);
                    canvas.Smooth(Closed(line, -9f));
                }
                canvas.Fill(skin);
                for (int k = -1; k <= 1; k += 2)
                {
                    canvas.At(0f, briefSeam, 0.01f, 0f, k < 0);
                    canvas.Curve(0.9f, 0.9f, line);
                }
                canvas.Fill(detail);
            }
            if (cut == 0 || cut == 2 || cut == 4)
            {
                canvas.At(0f, 0.84f);
                canvas.Curve(0.55f, 0.55f, 1.5f, 8f, 1.6f, 1f, 0.4f, -7f);
                canvas.Fill(shade);
            }
            if (cut == 2 || cut == 4)
            {
                canvas.At(0f, 0.84f);
                canvas.Disc(0f, 5f, 0.62f);
                if (cut == 4) canvas.Disc(0f, 0.6f, 0.62f);
                canvas.Fill(detail);
            }
            if (cut == 4)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    canvas.At(k * halfGirth, 0.84f);
                    canvas.Line(0.6f, -9f, 5.4f, 9f, 5.4f, 9f, -8f);
                    canvas.Line(0.6f, -9f, 5.4f, -9f, -8f);
                }
                canvas.Fill(shade);
                for (int k = -1; k <= 1; k += 2)
                {
                    canvas.At(k * halfGirth, 0.84f);
                    canvas.Disc(-7.2f, 3.4f, 0.8f);
                    canvas.Disc(7.2f, 3.4f, 0.8f);
                }
                canvas.Fill(detail);
            }
            canvas.Flood(detail, beltLow, beltTop);
        }

        static float[] Closed(float[] line, float far)
        {
            var closed = new float[line.Length + 4];
            line.CopyTo(closed, 0);
            closed[line.Length] = line[line.Length - 2] + 0.5f;
            closed[line.Length + 1] = far;
            closed[line.Length + 2] = line[0] - 0.5f;
            closed[line.Length + 3] = far;
            return closed;
        }

        static float LegHem(int cut)
        {
            switch (cut)
            {
                case 2: return 0.55f;
                case 3: return 0.63f;
                case 4: return 0.165f;
                default: return 0.7f;
            }
        }

        static void PaintLegWear(in CharacterProfile profile, Color skin, bool right)
        {
            int cut = profile[Trait.Underwear];
            float hem = LegHem(cut);
            Color detail = profile.ColorOf(Trait.PatternColor);
            if (cut == 1 || cut == 6)
            {
                float[] line = cut == 1 ? briefLeg : highLeg;
                Fabric(profile, briefSeam - 0.06f, 1f);
                canvas.At(0f, briefSeam, 0.01f, 0f, !right);
                canvas.Polygon(4.5f, -6f, 24.5f, -6f, 24.5f, 9f, 4.5f, 9f);
                canvas.Fill(profile.ColorOf(Trait.UnderwearColor));
                canvas.At(0f, briefSeam);
                canvas.Polygon(-40f, -6.4f, 40f, -6.4f, 40f, 9f, -40f, 9f);
                for (int k = 0; k < 2; k++)
                {
                    canvas.At(k * (right ? -canvas.girth : canvas.girth), briefSeam, 0.01f, 0f, !right);
                    canvas.SmoothHole(Closed(line, 9f));
                }
                canvas.Fill(skin);
                for (int k = 0; k < 2; k++)
                {
                    canvas.At(k * (right ? -canvas.girth : canvas.girth), briefSeam, 0.01f, 0f, !right);
                    canvas.Curve(0.9f, 0.9f, line);
                }
                canvas.Fill(detail);
                return;
            }
            Fabric(profile, hem, 1f);
            if (cut == 0 || cut == 5) return;
            canvas.Flood(cut == 2 ? CharacterLook.Shade(profile.ColorOf(Trait.UnderwearColor), 0.76f) : (Color32)detail, hem, hem + 0.012f);
        }

        static void PaintSock(in CharacterProfile profile, bool right)
        {
            int kind = profile[Trait.Socks];
            if (!HasSock(kind, right)) return;
            Color sock = profile.ColorOf(Trait.SocksColor);
            if (kind == 6 && !right) sock = Color.HSVToRGB(Hash(profile[Trait.SocksColor] * 7 + 3), 0.6f, 0.9f);
            Color trim = SockTrim(sock);
            float top = SockTop(kind);
            canvas.Flood(sock, -1f, top);
            if (kind == 4 || kind == 6 && !right)
            {
                for (float y = 0.06f; y < top - 0.04f; y += 0.052f) canvas.Flood(trim, y, y + 0.026f);
            }
            if (kind == 6 && right)
            {
                float step = canvas.girth / 8f;
                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        canvas.At(-canvas.girth * 0.5f + (c + (r & 1) * 0.5f + 0.25f) * step, 0.03f + r * 0.045f);
                        canvas.Disc(0f, 0f, 1.25f);
                    }
                }
                canvas.Clip(-1f, top);
                canvas.Fill(trim);
                canvas.ClearClip();
            }
            if (kind == 2 || kind == 3)
            {
                canvas.Flood(trim, top - 0.058f, top - 0.046f);
                canvas.Flood(trim, top - 0.036f, top - 0.024f);
            }
            if (kind == 7)
            {
                canvas.At(canvas.girth * 0.12f, 0.2f);
                canvas.Smooth(-2.6f, 0.4f, -0.8f, 1.9f, 1.9f, 1.3f, 2.7f, -0.7f, 0.6f, -1.9f, -1.8f, -1.4f);
                canvas.Fill(profile.skin);
                canvas.At(-canvas.girth * 0.16f, 0.12f, 0.01f, 12f);
                canvas.Polygon(-2.2f, -2f, 2.2f, -2f, 2.2f, 2f, -2.2f, 2f);
                canvas.Fill(trim);
            }
            canvas.Flood(trim, -1f, -0.075f);
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.At(k * canvas.girth * 0.5f, 0.045f);
                canvas.Oval(0f, 0f, 8.4f, 5.4f);
            }
            canvas.Fill(trim);
        }

        public static bool HasSock(int kind, bool right) => kind != 0 && (kind != 5 || right);

        public static float SockTop(int kind)
        {
            switch (kind)
            {
                case 1: return 0.15f;
                case 3: return 0.455f;
                case 4: return 0.455f;
                case 5: return 0.3f;
                default: return 0.27f;
            }
        }

        static void PaintTop(in CharacterProfile profile)
        {
            int top = profile[Trait.Top];
            if (CharacterSilhouette.NeedsTop(profile)) PaintSportTop(profile);
            if (top == 0) return;
            Color fabric = profile.ColorOf(Trait.UnderwearColor);
            Color detail = profile.ColorOf(Trait.PatternColor);
            Color shade = CharacterLook.Shade(fabric, 0.76f);
            switch (top)
            {
                case 1:
                    PaintSportTop(profile);
                    return;
                case 2:
                    Fabric(profile, beltTop, 1.245f);
                    Straps(fabric, 1.235f, 4.8f, 9.5f);
                    canvas.At(0f, 1.24f);
                    canvas.Smooth(-6f, 12f, -5f, 4f, 0f, 0.6f, 5f, 4f, 6f, 12f);
                    canvas.Fill(profile.skin);
                    canvas.At(0f, 1.24f);
                    canvas.Curve(0.8f, 0.8f, -6f, 12f, -5f, 4f, 0f, 0.6f, 5f, 4f, 6f, 12f);
                    canvas.Fill(detail);
                    canvas.Flood(detail, beltTop, beltTop + 0.012f);
                    return;
                case 3:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        canvas.At(k * 0.078f, 1.17f);
                        canvas.Smooth(-7.6f, -2.6f, 0f, -3.8f, 7.6f, -2.6f, 6.2f, 2.4f, k * 1.4f, 8.4f, -6.2f, 2.4f);
                    }
                    canvas.Fill(fabric);
                    Straps(detail, 1.24f, 1f, 9.2f);
                    canvas.Flood(detail, 1.137f, 1.149f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        canvas.At(k * halfGirth, 1.143f);
                        canvas.Oval(-2.4f, 0.2f, 2.2f, 1.3f, 12f);
                        canvas.Oval(2.4f, 0.2f, 2.2f, 1.3f, -12f);
                        canvas.Taper(0.9f, 0.5f, 0f, 0f, -2f, -4.6f);
                        canvas.Taper(0.9f, 0.5f, 0f, 0f, 2f, -4.6f);
                    }
                    canvas.Fill(detail);
                    return;
                case 4:
                    Color wrap = CharacterLookColors.gauze;
                    Color wrapShade = CharacterLook.Shade(wrap, 0.8f);
                    canvas.Flood(wrap, 1.11f, 1.27f);
                    for (int i = 0; i < 6; i++)
                    {
                        canvas.At(0f, 1.122f + i * 0.026f);
                        float tilt = i % 2 == 0 ? 0.9f : -0.9f;
                        canvas.Line(0.4f, -67f, -tilt, -30f, tilt, 0f, -tilt, 30f, tilt, 67f, -tilt);
                    }
                    canvas.Fill(wrapShade);
                    return;
                case 5:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        canvas.At(k * 0.095f, 1.16f);
                        canvas.Polygon(-1.8f, -21f, 1.8f, -21f, 1.8f, 24f, -1.8f, 24f);
                        canvas.At(k * halfGirth, 1.16f);
                        canvas.Polygon(-11f, 24f, -7.4f, 24f, 1.8f, -4f, 1.8f, -21f, -1.8f, -21f, -1.8f, -4f);
                        canvas.Polygon(11f, 24f, 7.4f, 24f, -1.8f, -4f, -1.8f, -21f, 1.8f, -21f, 1.8f, -4f);
                    }
                    canvas.Fill(detail);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        canvas.At(k * 0.095f, 0.975f);
                        canvas.Polygon(-2.4f, -1.6f, 2.4f, -1.6f, 2.4f, 1.8f, -2.4f, 1.8f);
                        canvas.At(k * halfGirth, 0.975f);
                        canvas.Polygon(-2.4f, -1.6f, 2.4f, -1.6f, 2.4f, 1.8f, -2.4f, 1.8f);
                    }
                    canvas.Fill(profile.ColorOf(Trait.Metal));
                    return;
                default:
                    Fabric(profile, beltTop, 1.235f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        canvas.At(0f, 1.1f, 0.01f, 0f, k < 0);
                        canvas.Taper(0.6f, 0.6f, 9f, 12f, 6.4f, -14f);
                        canvas.Taper(0.6f, 0.6f, 18f, 12f, 15f, -14f);
                    }
                    canvas.Fill(shade);
                    for (int i = 0; i < 6; i++)
                    {
                        canvas.At(0f, 0.985f + i * 0.042f);
                        canvas.Line(0.7f, -2.8f, 0f, 2.8f, 4.2f);
                        canvas.Line(0.7f, 2.8f, 0f, -2.8f, 4.2f);
                    }
                    canvas.Flood(detail, 1.222f, 1.235f);
                    canvas.Flood(detail, beltTop, beltTop + 0.012f);
                    canvas.Clip(beltTop, 1.235f);
                    canvas.Fill(detail);
                    canvas.ClearClip();
                    return;
            }
        }

        static void PaintSportTop(in CharacterProfile profile)
        {
            Fabric(profile, 1.105f, 1.25f);
            Straps(profile.ColorOf(Trait.UnderwearColor), 1.24f, 4.4f, 9.5f);
            canvas.Flood(profile.ColorOf(Trait.PatternColor), 1.105f, 1.127f);
        }

        static void Straps(Color color, float from, float width, float spread)
        {
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.At(k * spread * 0.01f, from);
                canvas.Polygon(-width * 0.7f, -1f, width * 0.7f, -1f, width * 0.5f, 18f, -width * 0.5f, 18f);
                for (int s = -1; s <= 1; s += 2)
                {
                    canvas.At(k * halfGirth + s * spread * 0.01f, from);
                    canvas.Polygon(-width * 0.7f, -1f, width * 0.7f, -1f, width * 0.5f, 18f, -width * 0.5f, 18f);
                }
            }
            canvas.Fill(color);
        }

        static void PrepareInk(in CharacterProfile profile)
        {
            bare = profile.skin;
            ink = Color.Lerp(profile.ColorOf(Trait.InkColor), bare, 0.1f);
            inkSoft = Color.Lerp(ink, bare, 0.45f);
        }
    }

    public static class CharacterLookColors
    {
        public static readonly Color32 banana = new Color32(252, 218, 70, 255);
        public static readonly Color32 bananaTip = new Color32(108, 72, 40, 255);
        public static readonly Color32 gauze = new Color32(238, 230, 212, 255);
    }
}
