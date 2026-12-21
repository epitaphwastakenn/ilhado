using System;
using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterPaint
    {
        [ThreadStatic] static Color inkAccent;

        static void PrepareTattoo(in CharacterProfile profile)
        {
            PrepareInk(profile);
            int tone = profile[Trait.InkColor];
            Color accent = tone == 0 ? new Color(0.72f, 0.16f, 0.16f) : tone == 3 ? new Color(0.16f, 0.14f, 0.17f) : Color.Lerp(ink, tone == 6 ? new Color(0.5f, 0.66f, 0.86f) : Color.white, 0.45f);
            inkAccent = Color.Lerp(accent, bare, 0.14f);
        }

        static void PaintArmTattoo(in CharacterProfile profile, bool right)
        {
            int design = profile[right ? Trait.TattooArmRight : Trait.TattooArmLeft];
            if (design == 0) return;
            PrepareTattoo(profile);
            const float upper = 0.385f;
            const float lower = 0.12f;
            bool flip = !right;
            switch (design)
            {
                case 1:
                    canvas.At(0f, upper, 0.0105f, 0f, flip);
                    canvas.Blade(3.6f, -7f, 9.6f, 0f, 9f, 5.4f, 4f, 5f, -2.6f, 0f, -9f);
                    canvas.Blade(2.7f, 7.6f, 9.4f, 9f, 2f, 6.8f, -5f, 2f, -10.5f);
                    canvas.Blade(2.6f, -8.8f, 5f, -4f, 4.8f, 0.4f, 1.6f, 0.2f, -3f, -3.4f, -7f);
                    canvas.Blade(2.2f, -9.6f, 0f, -6f, -1f, -4.2f, -4f, -5.6f, -9f);
                    canvas.Polygon(-1.4f, 9.6f, 3f, 13.4f, 2.4f, 8.6f);
                    canvas.Polygon(5f, 5.4f, 9.8f, 12f, 6.6f, 3.4f);
                    canvas.Polygon(-4.6f, 4.8f, -5.6f, 9.2f, -2f, 4.4f);
                    canvas.At(0f, lower, 0.01f, 0f, flip);
                    canvas.Blade(2.6f, -6f, 9f, 0f, 7f, 2.6f, 1.6f, 0f, -5f);
                    canvas.Blade(2f, 6f, 8f, 5.4f, 1f, 1.6f, -6.4f);
                    canvas.Blade(1.8f, -7f, 3f, -3.4f, 2f, -2.2f, -2f, -4.6f, -7f);
                    canvas.Polygon(2f, 3.4f, 6f, 9.6f, 3f, 1.4f);
                    canvas.Fill(ink);
                    return;
                case 2:
                    Scales(0.015f, 0.5f, ink, Color.Lerp(ink, bare, 0.75f));
                    Bloom(-1f, 40.5f, 8.2f, flip);
                    Bloom(2f, 12.5f, 6.4f, flip);
                    canvas.Flood(ink, 0.245f, 0.262f);
                    canvas.Flood(bare, 0.236f, 0.241f);
                    canvas.Flood(bare, 0.266f, 0.271f);
                    canvas.Flood(ink, 0.012f, 0.024f);
                    return;
                case 3:
                    canvas.Flood(ink, 0.352f, 0.392f);
                    canvas.Flood(ink, 0.334f, 0.341f);
                    canvas.Flood(ink, 0.403f, 0.41f);
                    for (int i = 0; i < 8; i++)
                    {
                        canvas.At(-0.22f + (i + 0.5f) * 0.055f, 0.372f);
                        canvas.Polygon(-1.7f, 0f, 0f, 1.5f, 1.7f, 0f, 0f, -1.5f);
                    }
                    canvas.Fill(bare);
                    canvas.Flood(ink, 0.052f, 0.078f);
                    canvas.Flood(ink, 0.088f, 0.094f);
                    canvas.Flood(ink, 0.102f, 0.106f);
                    return;
                case 4:
                    canvas.At(0f, upper + 0.005f, 0.0105f, 0f, flip);
                    Anchor();
                    return;
                case 5:
                    canvas.At(0f, upper + 0.005f, 0.0105f, 0f, false);
                    LoveHeart();
                    return;
                case 6:
                    canvas.At(0f, upper - 0.002f, 0.0105f);
                    CrossBones();
                    Skull(0f, upper + 0.012f, 0.0098f);
                    return;
                case 7:
                    Snake(flip);
                    return;
                case 8:
                    Leaves(-3f, 33.5f, 5f, 214f, flip);
                    Leaves(7f, 42f, 5f, 24f, flip);
                    Leaves(2f, 19f, 4.4f, 70f, flip);
                    Leaves(-5f, 6f, 4.2f, 220f, flip);
                    Rose(1f, 38.5f, 6.4f, flip);
                    Rose(-5.6f, 45.5f, 3.8f, flip);
                    Rose(-1f, 12.5f, 5f, flip);
                    return;
                case 9:
                    Flames();
                    return;
                case 10:
                    NauticalStar(0f, 38.5f, 6.6f);
                    NauticalStar(-8f, 46.5f, 3.2f);
                    NauticalStar(8f, 45.5f, 3.6f);
                    NauticalStar(-7.6f, 30f, 3.4f);
                    NauticalStar(7.4f, 29.5f, 2.8f);
                    NauticalStar(1f, 13f, 4.8f);
                    NauticalStar(-6f, 19.5f, 2.6f);
                    NauticalStar(6.4f, 7f, 2.6f);
                    return;
                case 11:
                    Geometry(flip);
                    return;
                case 12:
                    Circuit(flip);
                    return;
                case 13:
                    Scales(0.03f, 0.215f, Color.Lerp(ink, bare, 0.82f), ink);
                    canvas.Flood(ink, 0.215f, 0.226f);
                    canvas.Flood(ink, 0.016f, 0.03f);
                    canvas.At(0f, upper, 0.0088f, 0f, flip);
                    BigWave();
                    return;
                case 14:
                    Web(0f, 24.5f, 10.5f);
                    Spider(3f, 9f, 1.25f);
                    return;
                default:
                    canvas.At(0f, 0f, 0.01f);
                    for (int i = 0; i < 4; i++) Rune(i, 0f, 20f - i * 5.6f, 2.1f);
                    for (int i = 0; i < 3; i++) Rune(i + 4, 0f, 44.5f - i * 6.4f, 2.5f);
                    canvas.Fill(ink);
                    canvas.Flood(ink, 0.232f, 0.24f);
                    canvas.Flood(ink, 0.268f, 0.276f);
                    return;
            }
        }

        static void PaintChestTattoo(in CharacterProfile profile)
        {
            int design = profile[Trait.TattooChest];
            if (design == 0) return;
            PrepareTattoo(profile);
            const float middle = 1.225f;
            switch (design)
            {
                case 1:
                    Wings(0f, middle - 0.02f, 0.0098f, 0.8f);
                    Rose(0f, (middle - 0.035f) * 100f, 3.6f, false);
                    return;
                case 2:
                    canvas.At(0f, middle - 0.03f, 0.0135f);
                    CrossBones();
                    Skull(0f, middle - 0.012f, 0.0122f);
                    return;
                case 3:
                    canvas.At(0.075f, middle - 0.012f, 0.0105f);
                    LoveHeart();
                    return;
                case 4:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        canvas.At(0f, middle, 0.0105f, 0f, k < 0);
                        canvas.Blade(3f, 0.6f, -9f, 2f, -1f, 8f, 3.4f, 18f, 8.6f);
                        canvas.Blade(2.7f, 4f, -6f, 9f, -2.6f, 15f, -1.4f, 19f, 3.6f);
                        canvas.Blade(2.2f, 1.4f, 3f, 5f, 7f, 11f, 8f, 14f, 11f);
                        canvas.Blade(1.8f, 9f, -7f, 13f, -5.4f, 17f, -5.6f);
                        canvas.Polygon(7f, 2f, 11f, 0.4f, 9f, 4f);
                    }
                    canvas.Fill(ink);
                    return;
                case 5:
                    Sun(0f, middle - 0.012f, 0.011f);
                    return;
                case 6:
                    Swallow(-0.115f, middle + 0.035f, 0.0092f, false);
                    Swallow(0.115f, middle + 0.035f, 0.0092f, true);
                    return;
                case 7:
                    Compass(0f, middle - 0.012f, 0.0108f);
                    return;
                case 8:
                    NauticalStar(-13.5f, middle * 100f + 4f, 5.6f);
                    NauticalStar(13.5f, middle * 100f + 4f, 5.6f);
                    return;
                case 9:
                    canvas.At(0f, middle + 0.016f, 0.0104f);
                    Word("ILHADO", 1.05f, 4.9f, 0.012f);
                    canvas.Blade(1.1f, -15f, -3.2f, -7f, -5.4f, 0f, -4.2f);
                    canvas.Blade(1.1f, 15f, -3.2f, 7f, -5.4f, 0f, -4.2f);
                    canvas.Star(0f, -6.6f, 1.7f, 0.7f, 5);
                    canvas.Fill(ink);
                    return;
                case 10:
                    canvas.At(0.055f, middle - 0.01f, 0.0105f);
                    for (int i = 0; i < 4; i++) canvas.Blade(1.9f, -8f + i * 4.2f, 10f - i * 0.8f, -3.4f + i * 4.2f, 1f, -1f + i * 4f, -11f + i * 0.9f);
                    canvas.Fill(ink);
                    return;
                default:
                    canvas.At(0.012f, middle - 0.022f, 0.0098f);
                    Dragon();
                    return;
            }
        }

        static void PaintBackTattoo(in CharacterProfile profile)
        {
            int design = profile[Trait.TattooBack];
            if (design == 0) return;
            PrepareTattoo(profile);
            const float middle = 1.18f;
            for (int k = -1; k <= 1; k += 2)
            {
                float x = k * halfGirth;
                switch (design)
                {
                    case 1:
                        Wings(x, middle + 0.045f, 0.0118f, 1.35f);
                        break;
                    case 2:
                        canvas.At(x, middle - 0.02f, 0.0185f);
                        CrossBones();
                        Skull(x, middle + 0.01f, 0.0165f);
                        break;
                    case 3:
                        Spine(x);
                        break;
                    case 4:
                        for (int side = -1; side <= 1; side += 2)
                        {
                            canvas.At(x, middle, 0.0115f, 0f, side < 0);
                            canvas.Blade(3.2f, 0.4f, -17f, 2f, -7f, 5.4f, 1f, 16f, 12f);
                            canvas.Blade(2.8f, 0.5f, 13f, 4f, 7f, 10f, 5f, 18f, 5.6f);
                            canvas.Blade(2.6f, 4f, -9f, 8.6f, -4f, 14f, -2f, 18f, 1.6f);
                            canvas.Blade(2.2f, 2.6f, -15.6f, 8f, -12f, 14f, -12.4f);
                            canvas.Polygon(4.8f, 2f, 8f, 1f, 6.4f, 5.2f);
                        }
                        canvas.Oval(0f, 3f, 1.1f, 3.2f);
                        canvas.Fill(ink);
                        break;
                    case 5:
                        Mandala(x, middle + 0.02f, 0.0112f);
                        break;
                    case 6:
                        Island(x, middle + 0.01f, 0.0125f);
                        break;
                    case 7:
                        canvas.At(x, middle + 0.01f, 0.0145f);
                        Dragon();
                        break;
                    case 8:
                        canvas.At(x, middle + 0.01f, 0.0125f);
                        canvas.Polygon(-1.8f, 13f, 1.8f, 13f, 1.8f, 5.6f, 9f, 5.6f, 9f, 2f, 1.8f, 2f, 1.8f, -15f, -1.8f, -15f, -1.8f, 2f, -9f, 2f, -9f, 5.6f, -1.8f, 5.6f);
                        canvas.Star(0f, 14f, 2.8f, 1.5f, 4);
                        canvas.Star(0f, -16f, 2.8f, 1.5f, 4);
                        canvas.Star(-10f, 3.8f, 2.8f, 1.5f, 4);
                        canvas.Star(10f, 3.8f, 2.8f, 1.5f, 4);
                        canvas.Hoop(0f, 3.8f, 5.4f, 1.2f);
                        canvas.Fill(ink);
                        canvas.Line(0.7f, 0f, 12f, 0f, -14f);
                        canvas.Line(0.7f, -8f, 3.8f, 8f, 3.8f);
                        canvas.Fill(bare);
                        break;
                    case 9:
                        canvas.At(x, middle, 0.0175f);
                        BigWave();
                        break;
                    case 10:
                        Tree(x, middle - 0.035f, 0.0125f);
                        break;
                    default:
                        Wolf(x, middle + 0.015f, 0.0145f);
                        break;
                }
            }
        }

        static void Scales(float from, float to, Color fill, Color line)
        {
            canvas.Clip(from, to);
            float step = canvas.girth / 8f;
            const float rise = 0.026f;
            int rows = Mathf.CeilToInt((to - from) / rise) + 1;
            for (int r = rows; r >= -1; r--)
            {
                float y = from + r * rise;
                for (int c = -1; c <= 8; c++)
                {
                    canvas.At(-canvas.girth * 0.5f + (c + (r & 1) * 0.5f + 0.25f) * step, y);
                    canvas.Disc(0f, 0f, 2.95f);
                }
                canvas.Fill(line);
                for (int c = -1; c <= 8; c++)
                {
                    canvas.At(-canvas.girth * 0.5f + (c + (r & 1) * 0.5f + 0.25f) * step, y);
                    canvas.Disc(0f, 0f, 2.5f);
                    canvas.OvalHole(0f, 0f, 1.75f, 1.75f);
                    canvas.Disc(0f, 0f, 1.3f);
                }
                canvas.Fill(fill);
            }
            canvas.ClearClip();
        }

        static void Bloom(float x, float y, float size, bool flip)
        {
            canvas.At(flip ? -x * 0.01f : x * 0.01f, y * 0.01f, size * 0.01f);
            for (int i = 0; i < 10; i++)
            {
                float a = i * 36f * Mathf.Deg2Rad;
                canvas.Oval(Mathf.Cos(a) * 0.72f, Mathf.Sin(a) * 0.72f, 0.42f, 0.24f, i * 36f);
            }
            canvas.Disc(0f, 0f, 0.62f);
            canvas.Fill(bare);
            for (int i = 0; i < 10; i++)
            {
                float a = i * 36f * Mathf.Deg2Rad;
                canvas.Oval(Mathf.Cos(a) * 0.74f, Mathf.Sin(a) * 0.74f, 0.3f, 0.13f, i * 36f);
            }
            canvas.Fill(inkAccent);
            for (int i = 0; i < 8; i++)
            {
                float a = (i * 45f + 18f) * Mathf.Deg2Rad;
                canvas.Oval(Mathf.Cos(a) * 0.34f, Mathf.Sin(a) * 0.34f, 0.2f, 0.1f, i * 45f + 18f);
            }
            canvas.Disc(0f, 0f, 0.14f);
            canvas.Fill(ink);
        }

        static void Anchor()
        {
            canvas.Hoop(0f, 9f, 1.9f, 1.1f);
            canvas.Polygon(-0.85f, 7.6f, 0.85f, 7.6f, 1.1f, -6.8f, -1.1f, -6.8f);
            canvas.Polygon(-4.8f, 5.5f, 4.8f, 5.5f, 4.8f, 4f, -4.8f, 4f);
            canvas.Disc(-5f, 4.75f, 1.15f);
            canvas.Disc(5f, 4.75f, 1.15f);
            canvas.Curve(1.5f, 1.5f, -6.8f, -2.4f, -5.4f, -6f, 0f, -8.4f, 5.4f, -6f, 6.8f, -2.4f);
            canvas.Polygon(-8.8f, -2.8f, -4.2f, -3.6f, -7f, 1.2f);
            canvas.Polygon(8.8f, -2.8f, 4.2f, -3.6f, 7f, 1.2f);
            canvas.Polygon(-1.3f, -7f, 1.3f, -7f, 0f, -11f);
            canvas.Fill(ink);
            canvas.Curve(1.9f, 1.9f, 1.6f, 10f, 6f, 7.4f, 2f, 3f, -3.4f, 0.4f, -1f, -3f, 4f, -4.4f, 8f, -9f);
            canvas.Fill(bare);
            canvas.Curve(1f, 1f, 1.6f, 10f, 6f, 7.4f, 2f, 3f, -3.4f, 0.4f, -1f, -3f, 4f, -4.4f, 8f, -9f);
            canvas.Fill(inkAccent);
        }

        static void LoveHeart()
        {
            canvas.Line(1f, -10f, -6.4f, 9.4f, 6.4f);
            canvas.Polygon(11.4f, 7.8f, 7f, 7.4f, 8.8f, 4.2f);
            canvas.Taper(1f, 0.5f, -9.6f, -6.2f, -11f, -4.4f);
            canvas.Taper(1f, 0.5f, -9.6f, -6.2f, -9f, -8.6f);
            canvas.Taper(1f, 0.5f, -8.2f, -5.2f, -9.6f, -3.4f);
            canvas.Taper(1f, 0.5f, -8.2f, -5.2f, -7.6f, -7.6f);
            canvas.Heart(0f, 0.4f, 7.6f);
            canvas.Fill(ink);
            canvas.Heart(0f, 0.6f, 6.5f);
            canvas.Fill(inkAccent);
            canvas.Curve(0.9f, 0.5f, -4.4f, 2.6f, -3.6f, 4.4f, -1.8f, 4.2f);
            canvas.Fill(Color.Lerp(inkAccent, Color.white, 0.5f));
            canvas.Smooth(-9.4f, -2.8f, -4f, -4f, 4f, -4f, 9.4f, -2.8f, 9.4f, 1.8f, 4f, 0.6f, -4f, 0.6f, -9.4f, 1.8f);
            canvas.Fill(ink);
            canvas.Smooth(-8.8f, -2.2f, -4f, -3.4f, 4f, -3.4f, 8.8f, -2.2f, 8.8f, 1.2f, 4f, 0f, -4f, 0f, -8.8f, 1.2f);
            canvas.Fill(CharacterLook.Tint(bare, 0.5f));
            canvas.Line(0.5f, -5.6f, -2.5f, -5.6f, -0.7f, -4.5f, -1.8f, -3.4f, -0.8f, -3.4f, -2.7f);
            canvas.Line(0.5f, -1.1f, -2.9f, 0f, -1.35f, 1.1f, -2.9f);
            canvas.Line(0.35f, -0.6f, -2.4f, 0.6f, -2.4f);
            canvas.Line(0.4f, -0.8f, -0.95f, -0.25f, -0.7f, 0.25f, -0.95f, 0.8f, -0.7f);
            canvas.Line(0.5f, 5.4f, -0.7f, 3.6f, -0.9f, 3.6f, -2.8f, 5.4f, -2.6f);
            canvas.Line(0.4f, 3.6f, -1.85f, 5f, -1.7f);
            canvas.Fill(ink);
        }

        static void CrossBones()
        {
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.Line(2f, -7.6f * k, -7.4f, 7.6f * k, 0.4f);
                canvas.Disc(-8.4f * k, -7f, 1.6f);
                canvas.Disc(-7.4f * k, -8.9f, 1.6f);
                canvas.Disc(8.4f * k, 0f, 1.6f);
                canvas.Disc(7.4f * k, 1.9f, 1.6f);
            }
            canvas.Fill(ink);
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.Line(0.9f, -7.4f * k, -7.3f, 7.4f * k, 0.3f);
                canvas.Disc(-8.2f * k, -7.1f, 0.85f);
                canvas.Disc(-7.4f * k, -8.6f, 0.85f);
                canvas.Disc(8.2f * k, 0.1f, 0.85f);
                canvas.Disc(7.4f * k, 1.6f, 0.85f);
            }
            canvas.Fill(CharacterLook.Tint(bare, 0.45f));
        }

        static void Skull(float x, float y, float scale)
        {
            canvas.At(x, y, scale);
            canvas.Smooth(-6.2f, 3f, -5.2f, 7.4f, 0f, 9.4f, 5.2f, 7.4f, 6.2f, 3f, 5.6f, -1f, 4f, -3f, 3.8f, -6.4f, 0f, -7.4f, -3.8f, -6.4f, -4f, -3f, -5.6f, -1f);
            canvas.Fill(ink);
            canvas.Smooth(-5.4f, 3f, -4.5f, 6.7f, 0f, 8.5f, 4.5f, 6.7f, 5.4f, 3f, 4.8f, -0.6f, 3.3f, -2.8f, 3.1f, -5.8f, 0f, -6.6f, -3.1f, -5.8f, -3.3f, -2.8f, -4.8f, -0.6f);
            canvas.Fill(CharacterLook.Tint(bare, 0.5f));
            canvas.Oval(-2.45f, 1.5f, 1.75f, 2f, 10f);
            canvas.Oval(2.45f, 1.5f, 1.75f, 2f, -10f);
            canvas.Polygon(0f, 0.2f, 1f, -1.9f, 0.25f, -1.6f, 0f, -2f, -0.25f, -1.6f, -1f, -1.9f);
            canvas.Line(0.4f, -2.7f, -4.1f, 2.7f, -4.1f);
            for (int i = -2; i <= 2; i++) canvas.Line(0.35f, i * 1.05f, -3.1f, i * 1f, -5.6f);
            canvas.Taper(0.45f, 0.1f, 1.6f, 8.2f, 2.2f, 6.6f, 1.5f, 5.8f, 2.4f, 4.6f);
            canvas.Fill(ink);
            canvas.Disc(-2.1f, 1.2f, 0.5f);
            canvas.Disc(2.8f, 1.2f, 0.5f);
            canvas.Fill(inkAccent);
        }

        static void Snake(bool flip)
        {
            canvas.At(0f, 0f, 0.01f, 0f, flip);
            canvas.Curve(0.8f, 4.4f, -9f, 50f, 2f, 48.5f, 9.5f, 44f, 6f, 38.5f, -5f, 35.5f, -10f, 30.5f, -4f, 25.5f, 6f, 22.5f, 9f, 17f, 2f, 12.6f, -4f, 9f);
            canvas.Smooth(-1.6f, 10f, -3f, 11.6f, -7f, 9.6f, -8.2f, 5.6f, -5.6f, 3.4f, -2.2f, 5.4f, -0.4f, 8f);
            canvas.Fill(ink);
            canvas.Curve(0.2f, 1.7f, -8f, 49.8f, 2f, 48.2f, 8.8f, 44f, 5.4f, 39f, -5f, 36f, -9.2f, 30.6f, -3.8f, 26.2f, 6f, 23f, 8.2f, 17.2f, 2f, 13.4f, -3f, 10f);
            canvas.Fill(Color.Lerp(ink, bare, 0.55f));
            canvas.Disc(-5.9f, 7.6f, 0.75f);
            canvas.Disc(-3.4f, 6.2f, 0.75f);
            canvas.Fill(Color.white);
            canvas.Taper(0.6f, 0.4f, -7f, 4f, -8.6f, 1.6f);
            canvas.Taper(0.4f, 0.2f, -8.6f, 1.6f, -10.4f, 1.2f);
            canvas.Taper(0.4f, 0.2f, -8.6f, 1.6f, -8.8f, -0.4f);
            canvas.Fill(inkAccent);
        }

        static void Rose(float x, float y, float size, bool flip)
        {
            canvas.At(flip ? -x * 0.01f : x * 0.01f, y * 0.01f, size * 0.01f);
            for (int i = 0; i < 6; i++)
            {
                float a = (i * 60f + 15f) * Mathf.Deg2Rad;
                canvas.Oval(Mathf.Cos(a) * 0.56f, Mathf.Sin(a) * 0.56f, 0.5f, 0.42f, i * 60f + 15f);
            }
            canvas.Fill(ink);
            for (int i = 0; i < 6; i++)
            {
                float a = (i * 60f + 15f) * Mathf.Deg2Rad;
                canvas.Oval(Mathf.Cos(a) * 0.56f, Mathf.Sin(a) * 0.56f, 0.4f, 0.32f, i * 60f + 15f);
            }
            canvas.Fill(inkAccent);
            canvas.Disc(0f, 0f, 0.52f);
            canvas.Fill(ink);
            canvas.Disc(0f, 0f, 0.42f);
            canvas.Fill(inkAccent);
            canvas.Curve(0.1f, 0.08f, 0.4f, -0.02f, 0.2f, 0.33f, -0.22f, 0.24f, -0.28f, -0.12f, 0.04f, -0.24f, 0.2f, -0.02f, 0.02f, 0.1f);
            canvas.Fill(ink);
        }

        static void Leaves(float x, float y, float size, float degrees, bool flip)
        {
            canvas.At(flip ? -x * 0.01f : x * 0.01f, y * 0.01f, size * 0.01f, flip ? 180f - degrees : degrees);
            canvas.Smooth(0f, 0f, 0.5f, 0.42f, 1.1f, 0.34f, 1.7f, 0f, 1.1f, -0.34f, 0.5f, -0.42f);
            canvas.Fill(ink);
            canvas.Taper(0.1f, 0.04f, 0.2f, 0f, 1.4f, 0f);
            canvas.Line(0.05f, 0.6f, 0f, 0.86f, 0.22f);
            canvas.Line(0.05f, 0.6f, 0f, 0.86f, -0.22f);
            canvas.Fill(bare);
        }

        static void Flames()
        {
            canvas.Flood(ink, 0f, 0.03f);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < 9; i++)
                {
                    float x = -0.22f + i * 0.055f;
                    float tall = (i % 2 == 0 ? 19f : 12.5f) + Hash(i * 3 + 5, -2f, 3.5f);
                    canvas.At(x, 0.02f, 0.01f, 0f, i % 3 == 0);
                    if (pass == 0) canvas.Smooth(-3.4f, -1f, -3.6f, tall * 0.24f, -1.6f, tall * 0.44f, -2.2f, tall * 0.68f, 0.2f, tall, 1.2f, tall * 0.66f, 3f, tall * 0.4f, 3.4f, tall * 0.16f, 3.2f, -1f);
                    else canvas.Smooth(-1.6f, 0f, -1.8f, tall * 0.18f, -0.6f, tall * 0.32f, -0.7f, tall * 0.5f, 0.3f, tall * 0.68f, 0.7f, tall * 0.42f, 1.7f, tall * 0.24f, 1.6f, 0f);
                }
                canvas.Fill(pass == 0 ? ink : inkAccent);
            }
            canvas.At(0f, 0.385f, 0.0105f);
            canvas.Smooth(-5f, -8f, -6.4f, -2f, -3.2f, 2f, -3.6f, 7f, 0.4f, 11f, 1.4f, 6f, 3.4f, 4.6f, 3.6f, 1.6f, 6f, -2f, 5f, -8f, 0f, -10f);
            canvas.Fill(ink);
            canvas.Smooth(-2.6f, -7f, -3.2f, -3.2f, -1f, -0.4f, -0.8f, 3.6f, 1.2f, 0.6f, 2.8f, -2.6f, 2.6f, -7f, 0f, -8.2f);
            canvas.Fill(inkAccent);
        }

        static void NauticalStar(float x, float y, float size)
        {
            canvas.At(x * 0.01f, y * 0.01f, size * 0.01f);
            canvas.Star(0f, 0f, 1.14f, 0.47f, 5);
            canvas.Fill(ink);
            for (int i = 0; i < 5; i++)
            {
                float a = (90f + i * 72f) * Mathf.Deg2Rad;
                float b = (90f + i * 72f + 36f) * Mathf.Deg2Rad;
                canvas.Polygon(0f, 0f, Mathf.Cos(a) * 0.98f, Mathf.Sin(a) * 0.98f, Mathf.Cos(b) * 0.38f, Mathf.Sin(b) * 0.38f);
            }
            canvas.Fill(inkAccent);
            for (int i = 0; i < 5; i++)
            {
                float a = (90f + i * 72f) * Mathf.Deg2Rad;
                float b = (90f + i * 72f - 36f) * Mathf.Deg2Rad;
                canvas.Polygon(0f, 0f, Mathf.Cos(a) * 0.98f, Mathf.Sin(a) * 0.98f, Mathf.Cos(b) * 0.38f, Mathf.Sin(b) * 0.38f);
            }
            canvas.Fill(CharacterLook.Tint(bare, 0.4f));
        }

        static void Geometry(bool flip)
        {
            canvas.At(0f, 0.385f, 0.0105f, 0f, flip);
            canvas.Line(0.7f, 0f, 11f, 8f, -3.4f, -8f, -3.4f, 0f, 11f, 8f, -3.4f);
            canvas.Line(0.7f, 0f, -10f, 8f, 4.4f, -8f, 4.4f, 0f, -10f, 8f, 4.4f);
            canvas.Hoop(0f, 0.5f, 3.4f, 0.7f);
            canvas.Disc(0f, 0.5f, 1.5f);
            for (int i = 0; i < 6; i++)
            {
                float a = (i * 60f + 30f) * Mathf.Deg2Rad;
                canvas.Disc(Mathf.Cos(a) * 9.6f, 0.5f + Mathf.Sin(a) * 9.6f, 0.7f);
            }
            canvas.Fill(ink);
            canvas.Flood(ink, 0.262f, 0.268f);
            canvas.Flood(ink, 0.236f, 0.242f);
            for (int i = 0; i < 9; i++)
            {
                canvas.At(-0.22f + (i + 0.5f) * 0.0489f, 0.19f);
                canvas.Polygon(-2.3f, 4f, 2.3f, 4f, 0f, -0.4f);
                canvas.Disc(2.45f, 0.4f, 0.55f);
            }
            canvas.Fill(ink);
            for (int i = 0; i < 9; i++)
            {
                canvas.At(-0.22f + (i + 0.5f) * 0.0489f, 0.19f);
                canvas.Polygon(-1.2f, 3.4f, 1.2f, 3.4f, 0f, 1.1f);
            }
            canvas.Fill(bare);
            canvas.At(0f, 0.1f, 0.01f, 0f, flip);
            for (int i = 0; i < 3; i++) canvas.Line(0.6f, 0f, 6.6f - i * 1.9f, 6f - i * 1.7f, 0f, 0f, -6.6f + i * 1.9f, -6f + i * 1.7f, 0f, 0f, 6.6f - i * 1.9f, 6f - i * 1.7f, 0f);
            canvas.Fill(ink);
        }

        static void Circuit(bool flip)
        {
            canvas.At(0f, 0f, 0.01f, 0f, flip);
            canvas.Line(0.75f, 0f, 2f, 0f, 14f, 3f, 17f, 3f, 28f, 0f, 31f, 0f, 48f);
            canvas.Line(0.75f, -4f, 2f, -4f, 9f, -7f, 12f, -7f, 22f);
            canvas.Line(0.75f, 4f, 2f, 4f, 8f, 7f, 11f, 7f, 20f, 9f, 22f, 9f, 33f);
            canvas.Line(0.75f, 0f, 36f, 4f, 40f, 4f, 47f);
            canvas.Line(0.75f, 0f, 33f, -4f, 37f, -4f, 44f);
            canvas.Line(0.75f, 3f, 25f, 6f, 28f, 6f, 36f, 8f, 38f, 8f, 42f);
            canvas.Line(0.75f, -7f, 19f, -4f, 22f, -4f, 29f, -7f, 32f, -7f, 41f);
            canvas.Line(0.75f, -10f, 4f, -10f, 15f, -12f, 17f, -12f, 30f);
            canvas.Line(0.75f, 11f, 4f, 11f, 14f, 13f, 16f, 13f, 27f);
            float[] nodes = { 0f, 48f, -7f, 22f, 9f, 33f, 4f, 47f, -4f, 44f, 8f, 42f, -7f, 41f, -12f, 30f, 13f, 27f, 0f, 14f, -4f, 9f, 4f, 8f };
            for (int i = 0; i < nodes.Length; i += 2) canvas.Disc(nodes[i], nodes[i + 1], 1.3f);
            canvas.Polygon(-3f, 21f, 3f, 21f, 3f, 16f, -3f, 16f);
            canvas.Fill(ink);
            for (int i = 0; i < nodes.Length; i += 2) canvas.Disc(nodes[i], nodes[i + 1], 0.6f);
            canvas.Polygon(-1.9f, 20f, 1.9f, 20f, 1.9f, 17f, -1.9f, 17f);
            canvas.Fill(inkAccent);
        }

        static void Web(float x, float y, float radius)
        {
            canvas.At(x * 0.01f, y * 0.01f, radius * 0.01f);
            const int spokes = 10;
            for (int i = 0; i < spokes; i++)
            {
                float a = i * 36f * Mathf.Deg2Rad;
                canvas.Taper(0.075f, 0.045f, 0f, 0f, Mathf.Cos(a) * 1.12f, Mathf.Sin(a) * 1.12f);
            }
            for (int r = 1; r <= 4; r++)
            {
                float reach = r * 0.26f;
                for (int i = 0; i < spokes; i++)
                {
                    float a = i * 36f * Mathf.Deg2Rad;
                    float b = (i + 1) * 36f * Mathf.Deg2Rad;
                    float m = (a + b) * 0.5f;
                    canvas.Curve(0.05f, 0.05f, Mathf.Cos(a) * reach, Mathf.Sin(a) * reach, Mathf.Cos(m) * reach * 0.8f, Mathf.Sin(m) * reach * 0.8f, Mathf.Cos(b) * reach, Mathf.Sin(b) * reach);
                }
            }
            canvas.Fill(ink);
        }

        static void Spider(float x, float y, float size)
        {
            canvas.At(x * 0.01f, y * 0.01f, size * 0.01f);
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.Curve(0.5f, 0.2f, k * 0.6f, 0.8f, k * 3f, 2.6f, k * 3.4f, 4.6f);
                canvas.Curve(0.5f, 0.2f, k * 0.6f, 0.4f, k * 3.4f, 1.2f, k * 4.6f, 2.2f);
                canvas.Curve(0.5f, 0.2f, k * 0.6f, 0f, k * 3.4f, -0.6f, k * 4.6f, -2f);
                canvas.Curve(0.5f, 0.2f, k * 0.6f, -0.4f, k * 2.8f, -2.2f, k * 3.2f, -4.6f);
            }
            canvas.Oval(0f, -1.7f, 1.6f, 2.1f);
            canvas.Disc(0f, 0.9f, 1.1f);
            canvas.Line(0.28f, 0f, 2f, 0f, 12f);
            canvas.Fill(ink);
            canvas.Polygon(-0.7f, -0.8f, 0.7f, -0.8f, 0f, -1.7f);
            canvas.Polygon(-0.7f, -2.7f, 0.7f, -2.7f, 0f, -1.7f);
            canvas.Fill(inkAccent);
        }

        static void Rune(int kind, float x, float y, float size)
        {
            float s = size;
            const float w = 0.75f;
            switch (kind)
            {
                case 0:
                    canvas.Line(w, x - s * 0.5f, y - s, x - s * 0.5f, y + s);
                    canvas.Line(w, x - s * 0.5f, y + s * 0.1f, x + s * 0.7f, y + s);
                    canvas.Line(w, x - s * 0.5f, y - s * 0.6f, x + s * 0.7f, y + s * 0.3f);
                    return;
                case 1:
                    canvas.Line(w, x - s * 0.7f, y - s, x - s * 0.7f, y + s, x + s * 0.7f, y + s * 0.4f, x + s * 0.7f, y - s);
                    return;
                case 2:
                    canvas.Line(w, x, y - s, x, y + s);
                    canvas.Line(w, x - s * 0.8f, y + s * 0.3f, x, y + s, x + s * 0.8f, y + s * 0.3f);
                    return;
                case 3:
                    canvas.Line(w, x - s * 0.8f, y - s, x + s * 0.8f, y + s * 0.4f, x, y + s, x - s * 0.8f, y + s * 0.4f, x + s * 0.8f, y - s);
                    return;
                case 4:
                    canvas.Line(w, x, y - s, x, y + s);
                    canvas.Line(w, x - s * 0.8f, y + s, x, y + s * 0.1f, x + s * 0.8f, y + s);
                    return;
                case 5:
                    canvas.Line(w, x - s * 0.6f, y - s, x - s * 0.6f, y + s, x + s * 0.6f, y + s * 0.5f, x - s * 0.6f, y, x + s * 0.7f, y - s);
                    return;
                default:
                    canvas.Line(w, x - s * 0.7f, y - s, x - s * 0.7f, y + s, x + s * 0.7f, y - s, x + s * 0.7f, y + s);
                    return;
            }
        }

        static void Wings(float x, float y, float scale, float sweep)
        {
            for (int layer = 0; layer < 3; layer++)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    canvas.At(x, y, scale, 0f, k < 0);
                    int count = layer == 0 ? 8 : layer == 1 ? 7 : 5;
                    for (int i = 0; i < count; i++)
                    {
                        float t = i / (count - 1f);
                        float angle = Mathf.Lerp(38f, -58f * sweep, t) * Mathf.Deg2Rad;
                        float length = Mathf.Lerp(21f, 10f, t) * (layer == 0 ? 1f : layer == 1 ? 0.66f : 0.4f);
                        float rootX = Mathf.Lerp(7f, 1.6f, t);
                        float rootY = Mathf.Lerp(5f, -1.6f, t);
                        float tipX = rootX + Mathf.Cos(angle) * length;
                        float tipY = rootY + Mathf.Sin(angle) * length;
                        canvas.Blade(layer == 2 ? 2.2f : 2.7f, rootX, rootY, (rootX + tipX) * 0.5f, (rootY + tipY) * 0.5f + 1.7f, tipX, tipY);
                    }
                    if (layer == 0) canvas.Curve(2.4f, 1.8f, 1.4f, -2f, 4f, 4.4f, 9f, 6f, 13f, 9f);
                }
                canvas.Fill(layer == 1 ? Color.Lerp(ink, bare, 0.62f) : ink);
            }
        }

        static void Sun(float x, float y, float scale)
        {
            canvas.At(x, y, scale);
            for (int i = 0; i < 16; i++)
            {
                float a = i * 22.5f;
                float r = a * Mathf.Deg2Rad;
                float cx = Mathf.Cos(r);
                float cy = Mathf.Sin(r);
                float reach = i % 2 == 0 ? 11f : 8.4f;
                float width = i % 2 == 0 ? 1.5f : 0.9f;
                canvas.Polygon(cx * 5.4f - cy * width, cy * 5.4f + cx * width, cx * reach, cy * reach, cx * 5.4f + cy * width, cy * 5.4f - cx * width);
            }
            canvas.Disc(0f, 0f, 4.7f);
            canvas.Fill(ink);
            canvas.Disc(0f, 0f, 3.9f);
            canvas.Fill(inkAccent);
            canvas.Curve(0.7f, 0.5f, 3f, 0.4f, 1.6f, 2.8f, -1.6f, 2.4f, -2.6f, -0.4f, -0.8f, -2.4f, 1.4f, -1.2f, 0.8f, 0.8f, -0.8f, 0.4f);
            canvas.Fill(ink);
        }

        static void Swallow(float x, float y, float scale, bool flip)
        {
            canvas.At(x, y, scale, 0f, flip);
            canvas.Smooth(8.4f, 0.6f, 6.6f, 2.4f, 3f, 1.8f, -1.6f, -0.6f, -4.4f, -3f, -1f, -2.6f, 3.4f, -1.6f, 6.6f, -0.8f);
            canvas.Smooth(3.4f, 1.4f, 0.4f, 4f, -3.4f, 8.6f, -9f, 11.4f, -6f, 6.8f, -4f, 2.4f, 0f, -0.6f);
            canvas.Smooth(3f, -1f, 3f, -4f, 0.6f, -8f, -3.6f, -10.4f, -2.8f, -6.4f, -1.6f, -3f, 0.4f, -1f);
            canvas.Blade(1.3f, -3.6f, -2.4f, -7f, -3f, -11.4f, -1.6f);
            canvas.Blade(1.3f, -3.6f, -2.8f, -6.6f, -5f, -10f, -8f);
            canvas.Polygon(8f, 1.4f, 10.4f, 0.6f, 8f, 0f);
            canvas.Fill(ink);
            canvas.Smooth(6.4f, -0.2f, 3.4f, -0.8f, 0f, -1.4f, 2.6f, 0.2f, 5.4f, 0.6f);
            canvas.Fill(CharacterLook.Tint(bare, 0.4f));
            canvas.Smooth(7.8f, 0.4f, 6.2f, -0.3f, 5.4f, 0.4f, 6.6f, 1f);
            canvas.Fill(inkAccent);
            canvas.Taper(0.7f, 0.4f, 0.6f, 3f, -5.6f, 9f);
            canvas.Taper(0.6f, 0.4f, -0.4f, 1.8f, -4.6f, 5.6f);
            canvas.Taper(0.6f, 0.3f, 1.4f, -3f, -1.8f, -7.6f);
            canvas.Fill(CharacterLook.Tint(bare, 0.25f));
        }

        static void Compass(float x, float y, float scale)
        {
            canvas.At(x, y, scale);
            canvas.Hoop(0f, 0f, 7.6f, 0.8f);
            canvas.Hoop(0f, 0f, 6.2f, 0.35f);
            canvas.Star(0f, 0f, 7.2f, 2.2f, 4, 45f);
            canvas.Star(0f, 0f, 11.6f, 2.3f, 4, 90f);
            canvas.Fill(ink);
            for (int i = 0; i < 4; i++)
            {
                float a = (90f + i * 90f) * Mathf.Deg2Rad;
                float b = (90f + i * 90f + 45f) * Mathf.Deg2Rad;
                canvas.Polygon(0f, 0f, Mathf.Cos(a) * 10.3f, Mathf.Sin(a) * 10.3f, Mathf.Cos(b) * 2f, Mathf.Sin(b) * 2f);
            }
            canvas.Fill(CharacterLook.Tint(bare, 0.35f));
            canvas.Disc(0f, 0f, 1f);
            canvas.Fill(inkAccent);
            canvas.Line(0.6f, -1f, 12.4f, -1f, 14.8f, 1f, 12.4f, 1f, 14.8f);
            canvas.Fill(ink);
        }

        static void Word(string text, float stroke, float height, float arch)
        {
            float step = height * 1.06f;
            float x = -(text.Length - 1) * 0.5f * step;
            foreach (char letter in text)
            {
                float y = -x * x * arch;
                Letter(letter, x, y, height * 0.36f, height, stroke);
                x += step;
            }
        }

        static void Letter(char letter, float x, float y, float w, float h, float s)
        {
            switch (letter)
            {
                case 'I':
                    canvas.Line(s, x, y, x, y + h);
                    canvas.Line(s * 0.7f, x - w * 0.7f, y, x + w * 0.7f, y);
                    canvas.Line(s * 0.7f, x - w * 0.7f, y + h, x + w * 0.7f, y + h);
                    return;
                case 'L':
                    canvas.Line(s, x - w * 0.7f, y + h, x - w * 0.7f, y, x + w, y);
                    return;
                case 'H':
                    canvas.Line(s, x - w, y, x - w, y + h);
                    canvas.Line(s, x + w, y, x + w, y + h);
                    canvas.Line(s * 0.8f, x - w, y + h * 0.5f, x + w, y + h * 0.5f);
                    return;
                case 'A':
                    canvas.Line(s, x - w * 1.1f, y, x, y + h, x + w * 1.1f, y);
                    canvas.Line(s * 0.8f, x - w * 0.6f, y + h * 0.36f, x + w * 0.6f, y + h * 0.36f);
                    return;
                case 'D':
                    canvas.Line(s, x - w, y, x - w, y + h);
                    canvas.Curve(s, s, x - w, y + h, x + w * 0.6f, y + h * 0.86f, x + w, y + h * 0.5f, x + w * 0.6f, y + h * 0.14f, x - w, y);
                    return;
                default:
                    canvas.Oval(x, y + h * 0.5f, w * 1.1f + s * 0.5f, h * 0.5f + s * 0.5f);
                    canvas.OvalHole(x, y + h * 0.5f, w * 1.1f - s * 0.5f, h * 0.5f - s * 0.5f);
                    return;
            }
        }

        static void Dragon()
        {
            canvas.Curve(1f, 4.4f, -15f, -13f, -8f, -15.5f, 0f, -12f, 3f, -5.6f, -2f, -1f, -9f, 1f, -11f, 7f, -5f, 11f, 2f, 9.4f, 6.4f, 6.4f);
            canvas.Smooth(4.6f, 8.6f, 7.6f, 10f, 11f, 9f, 15f, 6.4f, 14.4f, 4.6f, 11f, 4.4f, 13f, 2.6f, 9f, 2f, 6f, 3.8f, 4f, 5.6f);
            canvas.Blade(1.4f, 6.6f, 9f, 4.6f, 12f, 1f, 13.6f);
            canvas.Blade(1.4f, 8.6f, 9.4f, 8f, 12.6f, 5.4f, 15f);
            float[] spikes = { -13f, 6f, -10.8f, -9.2f, 11f, -8.2f, -4f, 13.4f, 2f, 4.6f, -5.6f, 1.4f, 5.4f, -9f, -2f, 0.4f, -12.6f, 0f };
            for (int i = 0; i + 2 < spikes.Length; i += 3)
            {
                float angle = i * 47f;
                canvas.Star(spikes[i], spikes[i + 1], 2.4f, 0.9f, 3, angle);
            }
            canvas.Curve(1.5f, 0.6f, 2f, -5f, 7f, -5.6f, 9f, -9f, 12.6f, -9.4f);
            canvas.Curve(1.5f, 0.6f, -9f, 2.6f, -14f, 1.4f, -16f, -2.4f);
            canvas.Taper(0.7f, 0.2f, 12.6f, -9.4f, 14.8f, -7.6f);
            canvas.Taper(0.7f, 0.2f, 12.6f, -9.4f, 15f, -10.4f);
            canvas.Taper(0.7f, 0.2f, 12.6f, -9.4f, 13.4f, -12f);
            canvas.Taper(0.7f, 0.2f, -16f, -2.4f, -18.4f, -1.4f);
            canvas.Taper(0.7f, 0.2f, -16f, -2.4f, -17.6f, -4.6f);
            canvas.Polygon(-15f, -13f, -19f, -10f, -17f, -15.6f);
            canvas.Fill(ink);
            canvas.Curve(0.3f, 1.7f, -14f, -13.4f, -8f, -15.2f, 0.4f, -11.6f, 2.4f, -5.8f, -2f, -1.8f, -9f, 0.4f, -10.6f, 6.6f, -5f, 10f, 2f, 8.6f, 6f, 6f);
            canvas.Fill(inkAccent);
            canvas.Oval(9f, 7.2f, 0.9f, 0.6f, -16f);
            canvas.Fill(Color.white);
            canvas.Line(0.35f, 10.6f, 5.6f, 14f, 5.5f);
            canvas.Fill(bare);
        }

        static void Spine(float x)
        {
            for (int i = 0; i < 11; i++)
            {
                float y = 1.335f - i * 0.035f;
                float size = Mathf.Lerp(0.0078f, 0.0112f, i / 10f);
                canvas.At(x, y, size);
                canvas.Smooth(-1.7f, 1f, 0f, 1.5f, 1.7f, 1f, 1.5f, -1f, 0f, -1.4f, -1.5f, -1f);
                for (int k = -1; k <= 1; k += 2)
                {
                    canvas.Blade(1.25f, k * 1.2f, 0.4f, k * 3.6f, 0.9f, k * 6.4f, -0.9f);
                    if (i > 0 && i < 8) canvas.Curve(0.75f, 0.25f, k * 2f, 0f, k * 7.4f, 0.8f, k * (13.4f - i * 0.5f), -3.8f);
                }
                canvas.Polygon(-0.6f, -1f, 0.6f, -1f, 0f, -2.9f);
            }
            canvas.Fill(ink);
            for (int i = 0; i < 11; i++)
            {
                canvas.At(x, 1.335f - i * 0.035f, Mathf.Lerp(0.0078f, 0.0112f, i / 10f));
                canvas.Smooth(-1f, 0.5f, 0f, 0.8f, 1f, 0.5f, 0.8f, -0.4f, 0f, -0.6f, -0.8f, -0.4f);
            }
            canvas.Fill(CharacterLook.Tint(bare, 0.45f));
        }

        static void Mandala(float x, float y, float scale)
        {
            canvas.At(x, y, scale);
            Petals(16, 11.4f, 2.6f, 1.6f, 0f);
            canvas.Hoop(0f, 0f, 9.6f, 0.6f);
            canvas.Fill(ink);
            Petals(16, 11.4f, 1.5f, 0.75f, 0f);
            canvas.Fill(CharacterLook.Tint(bare, 0.3f));
            Petals(12, 7.4f, 2.4f, 1.6f, 15f);
            canvas.Fill(ink);
            Petals(12, 7.4f, 1.4f, 0.85f, 15f);
            canvas.Fill(inkAccent);
            Petals(8, 4.2f, 2f, 1.3f, 0f);
            canvas.Disc(0f, 0f, 2.6f);
            canvas.Fill(ink);
            Petals(8, 4.2f, 1.1f, 0.62f, 0f);
            canvas.Hoop(0f, 0f, 1.6f, 0.5f);
            canvas.Fill(CharacterLook.Tint(bare, 0.3f));
            for (int i = 0; i < 16; i++)
            {
                float a = (i * 22.5f + 11.25f) * Mathf.Deg2Rad;
                canvas.Disc(Mathf.Cos(a) * 14f, Mathf.Sin(a) * 14f, 0.62f);
            }
            canvas.Fill(ink);
        }

        static void Petals(int count, float distance, float length, float width, float offset)
        {
            for (int i = 0; i < count; i++)
            {
                float degrees = offset + i * 360f / count;
                float a = degrees * Mathf.Deg2Rad;
                canvas.Oval(Mathf.Cos(a) * distance, Mathf.Sin(a) * distance, length, width, degrees);
            }
        }

        static void Island(float x, float y, float scale)
        {
            canvas.At(x, y, scale);
            canvas.Disc(3.4f, 4.4f, 6.4f);
            canvas.Fill(inkAccent);
            canvas.Smooth(-12f, -6f, -7f, -3.2f, 0f, -2.4f, 7f, -3.4f, 12f, -6f, 6f, -7.2f, -6f, -7.2f);
            canvas.Curve(1.9f, 1.1f, -2.6f, -3f, -3.4f, 2f, -1.6f, 7f, 1.4f, 10.4f);
            canvas.Curve(1.3f, 0.8f, -5f, -3.4f, -7f, 0f, -8.6f, 3.4f);
            for (int i = 0; i < 7; i++)
            {
                float a = (i * 40f - 32f) * Mathf.Deg2Rad;
                canvas.Blade(1.7f, 1.4f, 10.4f, 1.4f + Mathf.Cos(a) * 4f, 11.6f + Mathf.Sin(a) * 3f, 1.4f + Mathf.Cos(a) * 7.6f, 9.4f + Mathf.Sin(a) * 5f);
            }
            for (int i = 0; i < 6; i++)
            {
                float a = (i * 44f - 20f) * Mathf.Deg2Rad;
                canvas.Blade(1.2f, -8.6f, 3.4f, -8.6f + Mathf.Cos(a) * 2.6f, 4.4f + Mathf.Sin(a) * 2f, -8.6f + Mathf.Cos(a) * 5f, 2.8f + Mathf.Sin(a) * 3.4f);
            }
            canvas.Curve(0.9f, 0.9f, -14f, -9f, -10.5f, -8f, -7f, -9f, -3.5f, -8f, 0f, -9f, 3.5f, -8f, 7f, -9f, 10.5f, -8f, 14f, -9f);
            canvas.Curve(0.9f, 0.9f, -11f, -11.4f, -7.5f, -10.4f, -4f, -11.4f, -0.5f, -10.4f, 3f, -11.4f, 6.5f, -10.4f, 10f, -11.4f);
            canvas.Curve(0.9f, 0.9f, -6f, -13.6f, -3f, -12.8f, 0f, -13.6f, 3f, -12.8f, 6f, -13.6f);
            canvas.Fill(ink);
        }

        static void BigWave()
        {
            canvas.Smooth(-13f, -9f, -13f, 0f, -9.6f, 7f, -2.4f, 11f, 5f, 9.6f, 9.4f, 5f, 8.6f, 1.6f, 6f, 3.4f, 2f, 3.6f, -1f, 1f, -1f, -2.6f, 3f, -5.4f, 9f, -5.6f, 13f, -3.6f, 13f, -9f, 0f, -10f);
            canvas.Fill(ink);
            canvas.Curve(1f, 0.6f, -11f, -7f, -10.4f, 0f, -7f, 5.6f, -1f, 8.6f, 4f, 7.6f);
            canvas.Curve(1f, 0.6f, -8f, -7.4f, -7.6f, -1f, -5f, 3.4f, -0.6f, 5.8f);
            canvas.Curve(1f, 0.6f, -5f, -7.6f, -4.6f, -3f, -3f, 0.6f);
            canvas.Curve(0.9f, 0.5f, -1f, -7.4f, 4f, -7.8f, 11f, -6.4f);
            canvas.Fill(CharacterLook.Tint(bare, 0.35f));
            float[] foam = { 9.4f, 4.4f, 1.5f, 7.2f, 2.4f, 1.3f, 9.8f, 1.8f, 1.1f, 5f, 3.6f, 1.2f, 2f, 9.8f, 1.4f, 6.4f, 9f, 1.5f, 10.8f, 6.6f, 1f, 11.6f, 3.2f, 0.7f, -3f, 11.4f, 1.1f };
            for (int i = 0; i + 2 < foam.Length; i += 3) canvas.Disc(foam[i], foam[i + 1], foam[i + 2] + 0.35f);
            canvas.Fill(ink);
            for (int i = 0; i + 2 < foam.Length; i += 3) canvas.Disc(foam[i], foam[i + 1], foam[i + 2] - 0.1f);
            canvas.Fill(CharacterLook.Tint(bare, 0.6f));
        }

        static void Tree(float x, float y, float scale)
        {
            canvas.At(x, y, scale);
            canvas.Smooth(-1.5f, -6f, -1.2f, 0f, -1.6f, 4f, 1.6f, 4f, 1.2f, 0f, 1.5f, -6f);
            Branch(0f, 3f, 90f, 5.4f, 2.1f, 0);
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.Curve(1.6f, 0.4f, k * 0.6f, -4.6f, k * 3f, -7.4f, k * 8f, -8.4f);
                canvas.Curve(1.4f, 0.3f, k * 0.4f, -5f, k * 1.6f, -8.6f, k * 4.6f, -11f);
                canvas.Curve(0.9f, 0.3f, k * 3.4f, -7.4f, k * 5.4f, -9f, k * 9.4f, -10.6f);
            }
            canvas.Taper(1.3f, 0.3f, 0f, -5f, 0f, -11.6f);
            canvas.Fill(ink);
            for (int i = 0; i < 64; i++)
            {
                float a = Hash(i * 3 + 71) * Mathf.PI * 1.24f - 0.38f;
                float r = Hash(i * 3 + 72, 4.4f, 11.4f);
                canvas.Oval(Mathf.Cos(a) * r, 5f + Mathf.Sin(a) * r * 0.92f, 1.05f, 0.62f, Hash(i * 3 + 73, 0f, 180f));
            }
            canvas.Fill(Color.Lerp(ink, inkAccent, 0.25f));
        }

        static void Branch(float x, float y, float degrees, float length, float width, int depth)
        {
            float a = degrees * Mathf.Deg2Rad;
            float tx = x + Mathf.Cos(a) * length;
            float ty = y + Mathf.Sin(a) * length;
            canvas.Taper(width, width * 0.62f, x, y, tx, ty);
            if (depth >= 3) return;
            float spread = 27f + depth * 4f;
            Branch(tx, ty, degrees - spread, length * 0.78f, width * 0.62f, depth + 1);
            Branch(tx, ty, degrees + spread * 0.9f, length * 0.74f, width * 0.62f, depth + 1);
        }

        static void Wolf(float x, float y, float scale)
        {
            canvas.At(x, y, scale);
            canvas.Polygon(-8.6f, 11f, -4f, 7f, 0f, 7.8f, 4f, 7f, 8.6f, 11f, 9.4f, 3f, 11.4f, -2f, 8f, -3f, 8.4f, -6f, 4.8f, -6f, 2.6f, -11f, 0f, -12.4f, -2.6f, -11f, -4.8f, -6f, -8.4f, -6f, -8f, -3f, -11.4f, -2f, -9.4f, 3f);
            canvas.Fill(ink);
            Color light = CharacterLook.Tint(bare, 0.35f);
            for (int k = -1; k <= 1; k += 2)
            {
                canvas.Polygon(k * 7.4f, 8.6f, k * 4.6f, 6f, k * 7.6f, 3.6f);
                canvas.Polygon(k * 1f, 6f, k * 4.4f, 5f, k * 2f, 1f, k * 0.6f, 2f);
                canvas.Polygon(k * 8.4f, 1.6f, k * 5.8f, 0.6f, k * 6.4f, -3.4f, k * 9f, -2.4f);
                canvas.Polygon(k * 5f, -1.4f, k * 1.9f, -2f, k * 2.6f, -7.6f, k * 4.2f, -5f);
            }
            canvas.Polygon(-1.2f, -0.6f, 1.2f, -0.6f, 1.6f, -6.6f, -1.6f, -6.6f);
            canvas.Fill(light);
            for (int k = -1; k <= 1; k += 2) canvas.Polygon(k * 5.4f, 2.8f, k * 2.2f, 0.4f, k * 4.6f, 0.9f);
            canvas.Fill(inkAccent);
            canvas.Polygon(-1.9f, -7f, 1.9f, -7f, 0.9f, -9f, -0.9f, -9f);
            canvas.Line(0.5f, 0f, -9f, 0f, -10.4f);
            canvas.Fill(ink);
        }
    }
}
