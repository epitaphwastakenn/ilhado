using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterPaint
    {
        const float eyeLine = 1.583f;
        const float eyeGap = 8.8f;

        static readonly Color chalk = new Color(0.96f, 0.95f, 0.92f);
        static readonly Color soot = new Color(0.1f, 0.09f, 0.11f);
        static readonly Color clownRed = new Color(0.86f, 0.12f, 0.12f);

        static Color NoseColor(in CharacterProfile profile, Color skin)
        {
            switch (profile[Trait.FacePaint])
            {
                case 4: return soot;
                case 5: return clownRed;
                case 6: return new Color(0.25f, 0.13f, 0.12f);
                case 7: return profile.ColorOf(Trait.PaintColor);
                case 13:
                case 14: return chalk;
            }
            return profile[Trait.Blush] == 3 ? Color.Lerp(skin, new Color(0.9f, 0.3f, 0.26f), 0.42f) : skin;
        }

        static Color LidColor(in CharacterProfile profile, Color skin)
        {
            switch (profile[Trait.EyeMakeup])
            {
                case 3: return new Color(0.94f, 0.5f, 0.68f);
                case 4: return new Color(0.34f, 0.6f, 0.92f);
                case 5: return new Color(0.58f, 0.36f, 0.8f);
                case 6: return Color.Lerp(skin, new Color(0.16f, 0.14f, 0.18f), 0.78f);
            }
            switch (profile[Trait.FacePaint])
            {
                case 5:
                case 13:
                case 14: return CharacterLook.Shade(chalk, 0.9f);
                case 4:
                case 15: return new Color(0.16f, 0.15f, 0.18f);
                case 2: return profile.ColorOf(Trait.PaintColor);
            }
            return CharacterLook.Shade(skin, 0.92f);
        }

        static void Face(float x = 0f, float y = 0f, float scale = 1f, float degrees = 0f, bool mirror = false) => canvas.At(x * 0.01f, eyeLine + y * 0.01f, scale * 0.01f, degrees, mirror);

        static void Patches(int seed, int count, float low, float high, float size)
        {
            for (int i = 0; i < count; i++)
            {
                canvas.At(Hash(seed + i * 9, -0.5f, 0.5f) * canvas.girth, Hash(seed + i * 9 + 1, low, high), 0.01f * size * Hash(seed + i * 9 + 2, 0.6f, 1.5f), Hash(seed + i * 9 + 3, 0f, 360f));
                canvas.Smooth(4.2f, 0.4f, 3f, 2.4f, 0.8f, 1.8f, -1.2f, 3f, -3.8f, 1.8f, -3f, -0.4f, -4f, -2.2f, -1f, -2.4f, 0.8f, -3.4f, 3.4f, -2f);
            }
        }

        static void PaintBodyMarks(in CharacterProfile profile, int seed, float low, float high)
        {
            int mark = profile[Trait.Mark];
            if (mark == 4)
            {
                Patches(seed, 5, low, high, 1.5f);
                canvas.Fill(Color.Lerp(profile.skin, new Color(1f, 0.9f, 0.84f), 0.62f));
            }
            else if (mark == 5)
            {
                Patches(seed, 5, low, high, 1.2f);
                canvas.Fill(new Color(0.26f, 0.19f, 0.13f), 0.38f);
            }
        }

        static void PaintMarks(in CharacterProfile profile, Color skin)
        {
            Color shade = CharacterLook.Shade(skin, 0.8f);
            switch (profile[Trait.Mark])
            {
                case 1:
                    Face();
                    canvas.Disc(5.6f, -7.6f, 0.62f);
                    canvas.Fill(CharacterLook.Shade(skin, 0.32f));
                    return;
                case 2:
                    Face();
                    for (int i = 0; i < 3; i++) canvas.Curve(0.55f, 0.55f, -9f + i, 9.4f + i * 1.9f, -4f, 10.2f + i * 1.9f, 0f, 9.7f + i * 1.9f, 4f, 10.2f + i * 1.9f, 9f - i, 9.4f + i * 1.9f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Taper(0.6f, 0.2f, 13.6f, 0.8f, 17f, 2.6f);
                        canvas.Taper(0.6f, 0.2f, 13.8f, -0.4f, 17.6f, -0.4f);
                        canvas.Taper(0.6f, 0.2f, 13.6f, -1.6f, 16.8f, -3.4f);
                        canvas.Curve(0.4f, 0.8f, 4f, -5f, 6.4f, -7.4f, 6.8f, -10.6f);
                        canvas.Curve(0.6f, 0.4f, 5f, -4.8f, 8.8f, -5.8f, 12.4f, -4.4f);
                    }
                    canvas.Fill(shade);
                    return;
                case 3:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * eyeGap, 0f);
                        canvas.Smooth(-4.4f, -1.6f, 0f, -3.6f, 4.4f, -1.6f, 4f, -4.6f, 0f, -6.6f, -4f, -4.6f);
                    }
                    canvas.Fill(Color.Lerp(skin, new Color(0.38f, 0.22f, 0.4f), 0.42f));
                    return;
                case 4:
                    Face(-10f, 3f, 2.3f, 20f);
                    canvas.Smooth(4.2f, 0.4f, 3f, 2.4f, 0.8f, 1.8f, -1.2f, 3f, -3.8f, 1.8f, -3f, -0.4f, -4f, -2.2f, -1f, -2.4f, 0.8f, -3.4f, 3.4f, -2f);
                    Face(4f, -11f, 1.7f, 120f);
                    canvas.Smooth(4.2f, 0.4f, 3f, 2.4f, 0.8f, 1.8f, -1.2f, 3f, -3.8f, 1.8f, -3f, -0.4f, -4f, -2.2f, -1f, -2.4f, 0.8f, -3.4f, 3.4f, -2f);
                    Face(19f, 8f, 1.5f, 60f);
                    canvas.Smooth(4.2f, 0.4f, 3f, 2.4f, 0.8f, 1.8f, -1.2f, 3f, -3.8f, 1.8f, -3f, -0.4f, -4f, -2.2f, -1f, -2.4f, 0.8f, -3.4f, 3.4f, -2f);
                    canvas.Fill(Color.Lerp(skin, new Color(1f, 0.9f, 0.84f), 0.62f));
                    return;
                case 5:
                    Face(-15f, -7f, 1.3f, 12f);
                    canvas.Smooth(4.2f, 0.4f, 3f, 1.8f, 0.8f, 1.2f, -1.2f, 2f, -3.8f, 1.2f, -3f, -0.4f, -4f, -1.4f, -1f, -1.6f, 0.8f, -2.2f, 3.4f, -1.4f);
                    Face(9f, 10.6f, 1.2f, 160f);
                    canvas.Smooth(4.2f, 0.4f, 3f, 1.8f, 0.8f, 1.2f, -1.2f, 2f, -3.8f, 1.2f, -3f, -0.4f, -4f, -1.4f, -1f, -1.6f, 0.8f, -2.2f, 3.4f, -1.4f);
                    Face(8f, -13.6f, 0.9f, 40f);
                    canvas.Smooth(4.2f, 0.4f, 3f, 1.8f, 0.8f, 1.2f, -1.2f, 2f, -3.8f, 1.2f, -3f, -0.4f, -4f, -1.4f, -1f, -1.6f, 0.8f, -2.2f, 3.4f, -1.4f);
                    canvas.Fill(new Color(0.26f, 0.19f, 0.13f), 0.42f);
                    return;
                case 6:
                    Face(-12f, 3f, 2.7f, 30f);
                    canvas.Smooth(4.2f, 0.4f, 3f, 2.4f, 0.8f, 1.8f, -1.2f, 3f, -3.8f, 1.8f, -3f, -0.4f, -4f, -2.2f, -1f, -2.4f, 0.8f, -3.4f, 3.4f, -2f);
                    canvas.Fill(Color.Lerp(skin, new Color(0.6f, 0.16f, 0.22f), 0.5f));
                    return;
                case 7:
                    Face(-eyeGap - 1.4f, -6.6f);
                    canvas.Smooth(0f, 2.2f, 0.9f, 0f, 0.8f, -1f, 0f, -1.6f, -0.8f, -1f, -0.9f, 0f);
                    canvas.Fill(CharacterLook.Shade(new Color(0.16f, 0.2f, 0.32f), 1f));
                    return;
                case 8:
                    Face();
                    canvas.Polygon(-26f, 16f, -4f, 16f, -5.4f, 9.4f, -13f, 7.4f, -26f, 9f);
                    canvas.Fill(Color.Lerp(skin, new Color(0.62f, 0.72f, 0.5f), 0.55f));
                    canvas.Polygon(9f, -5.6f, 22f, -3f, 24f, -13f, 13f, -16f, 8f, -11f);
                    canvas.Fill(Color.Lerp(skin, new Color(0.8f, 0.6f, 0.62f), 0.5f));
                    Stitches(-4f, 16f, -5.4f, 9.4f, 3);
                    Stitches(-5.4f, 9.4f, -13f, 7.4f, 3);
                    Stitches(-13f, 7.4f, -26f, 9f, 5);
                    Stitches(22f, -3f, 9f, -5.6f, 5);
                    Stitches(9f, -5.6f, 8f, -11f, 3);
                    Stitches(8f, -11f, 13f, -16f, 3);
                    canvas.Fill(CharacterLook.Shade(skin, 0.3f));
                    return;
            }
        }

        static void Stitches(float x0, float y0, float x1, float y1, int count)
        {
            canvas.Line(0.42f, x0, y0, x1, y1);
            var along = new Vector2(x1 - x0, y1 - y0).normalized;
            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.5f) / count;
                float x = Mathf.Lerp(x0, x1, t);
                float y = Mathf.Lerp(y0, y1, t);
                canvas.Line(0.5f, x - along.y * 1.25f, y + along.x * 1.25f, x + along.y * 1.25f, y - along.x * 1.25f);
            }
        }

        static void PaintScalp(in CharacterProfile profile)
        {
            int style = profile[Trait.Hair];
            if (style == 0 || style == 2) return;
            Color hair = profile.hair;
            switch (style)
            {
                case 6:
                    ScalpArea(15.2f, 12.8f, 3f, -7f);
                    canvas.Fill(Color.Lerp(profile.skin, hair, 0.72f));
                    return;
                case 18:
                    ScalpArea(15f, 12.8f, 4.6f, -5f);
                    canvas.Fill(Color.Lerp(profile.skin, hair, 0.35f));
                    return;
                case 22:
                case 26:
                    ScalpArea(15f, 12.8f, 3f, -6f);
                    canvas.Fill(Color.Lerp(profile.skin, hair, 0.45f));
                    return;
                case 29:
                    return;
                default:
                    ScalpArea(17.6f, 15.6f, 9.6f, 2f);
                    canvas.Fill(CharacterLook.Shade(hair, 0.62f));
                    return;
            }
        }

        static void ScalpArea(float front, float temple, float side, float back)
        {
            Face();
            canvas.Polygon(
                -95f, 30f, -95f, back, -56f, back + 0.6f, -47f, side - 1.6f, -40f, side, -34f, side - 3f, -30f, side - 3f, -27.6f, side + 2f, -24.6f, temple - 3f,
                -18f, temple, -10f, front - 0.6f, 0f, front, 10f, front - 0.6f, 18f, temple, 24.6f, temple - 3f, 27.6f, side + 2f, 30f, side - 3f, 34f, side - 3f, 40f, side, 47f, side - 1.6f, 56f, back + 0.6f, 95f, back, 95f, 30f
            );
        }

        static void PaintStubble(in CharacterProfile profile)
        {
            int beard = profile[Trait.Beard];
            if (beard == 0) return;
            float amount;
            switch (beard)
            {
                case 3: amount = 0.42f; break;
                case 2:
                case 12:
                case 13:
                case 14:
                case 15:
                case 16: amount = 0.62f; break;
                case 10: amount = 0.16f; break;
                case 17: amount = 0.12f; break;
                default: return;
            }
            Face();
            canvas.Smooth(
                -37f, 4f, -31f, 3.6f, -28f, -3f, -22.4f, -7.2f, -14f, -8.6f, -8.4f, -6.8f, -3.4f, -5.9f, 0f, -6.6f, 3.4f, -5.9f, 8.4f, -6.8f, 14f, -8.6f, 22.4f, -7.2f,
                28f, -3f, 31f, 3.6f, 37f, 4f, 37f, -8f, 30f, -15f, 16f, -20.4f, 0f, -21.4f, -16f, -20.4f, -30f, -15f, -37f, -8f
            );
            canvas.OvalHole(0f, -9.7f, 3.5f, 1.35f);
            canvas.Fill(Color.Lerp(profile.skin, CharacterLook.Shade(profile.beardColor, 0.82f), amount));
            if (beard != 3) return;
            Hairs(5003, 90, 0f, eyeLine - 0.135f, 0.24f, 0.06f, 0.7f, 0f);
            canvas.Fill(CharacterLook.Shade(profile.beardColor, 0.7f), 0.5f);
        }

        static void PaintCheeks(in CharacterProfile profile, Color skin)
        {
            switch (profile[Trait.Blush])
            {
                case 1:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * 15.4f, -6.7f);
                        canvas.Oval(0f, 0f, 3f, 1.7f);
                    }
                    canvas.Fill(Palette.ColorOf(Swatch.CharBlush));
                    return;
                case 2:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * 15.4f, -6.2f, 1f, k * -8f);
                        canvas.Oval(0f, 0f, 5f, 3.2f);
                    }
                    canvas.Fill(new Color(0.95f, 0.36f, 0.36f), 0.42f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * 15.8f, -6.2f, 1f, k * -8f);
                        canvas.Oval(0f, 0f, 3f, 1.8f);
                    }
                    canvas.Fill(new Color(0.96f, 0.34f, 0.36f), 0.45f);
                    return;
                case 3:
                    Face();
                    canvas.Smooth(-22f, -3f, -14f, -2.4f, -5f, -2f, 0f, -1.6f, 5f, -2f, 14f, -2.4f, 22f, -3f, 21f, -8f, 13f, -9f, 5f, -5.6f, 0f, -6.8f, -5f, -5.6f, -13f, -9f, -21f, -8f);
                    canvas.Smooth(-8f, 13f, 0f, 14f, 8f, 13f, 8f, 10f, 0f, 9.6f, -8f, 10f);
                    canvas.Fill(new Color(0.92f, 0.28f, 0.22f), 0.38f);
                    return;
                case 4:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * 15f, -7f);
                        canvas.Disc(0f, 0f, 3.5f);
                    }
                    canvas.Fill(new Color(0.98f, 0.42f, 0.56f), 0.85f);
                    return;
                case 5:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Smooth(30f, -2f, 22f, -6.4f, 12f, -10.4f, 9f, -11.6f, 13f, -12.4f, 22f, -10f, 31f, -6f);
                    }
                    canvas.Fill(CharacterLook.Shade(skin, 0.78f));
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Smooth(12f, -4.4f, 18f, -2.4f, 24f, 0.4f, 23f, -2.4f, 17f, -5f);
                    }
                    canvas.Fill(CharacterLook.Tint(skin, 0.3f));
                    return;
            }
        }

        static void PaintFreckles(in CharacterProfile profile, Color skin)
        {
            int amount = profile[Trait.Freckles];
            if (amount == 0) return;
            if (amount == 1) FreckleField(6007, 9, 13f, -4.8f, 4.6f, 2.2f, true);
            if (amount == 2) FreckleField(6107, 20, 13f, -5f, 6.4f, 3.4f, true);
            if (amount == 2 || amount == 3) FreckleField(6301, 14, 0f, -2.8f, 6.4f, 1.9f, false);
            if (amount == 4)
            {
                FreckleField(6407, 26, 13f, -5f, 8f, 4.4f, true);
                FreckleField(6601, 18, 0f, -2.8f, 7f, 2f, false);
                FreckleField(6701, 34, 0f, 10.4f, 17f, 3.4f, false);
                FreckleField(6901, 20, 0f, -14f, 12f, 2.4f, false);
            }
            canvas.Fill(Color.Lerp(CharacterLook.Shade(skin, 0.6f), new Color(0.56f, 0.28f, 0.16f), 0.4f), 0.85f);
        }

        static void FreckleField(
            int seed,
            int count,
            float x,
            float y,
            float spreadX,
            float spreadY,
            bool both
        )
        {
            for (int i = 0; i < count; i++)
            {
                float r = Mathf.Sqrt(Hash(seed + i * 4));
                float a = Hash(seed + i * 4 + 1) * Mathf.PI * 2f;
                float dx = Mathf.Cos(a) * r * spreadX;
                float dy = Mathf.Sin(a) * r * spreadY;
                float size = Hash(seed + i * 4 + 2, 0.3f, 0.55f);
                Face();
                canvas.Disc(x + dx, y + dy, size);
                if (both) canvas.Disc(-x + dx * Hash(seed + i, -1f, 1f), y - dy, size);
            }
        }

        static void Cut(float width, params float[] points)
        {
            canvas.Curve(width * 0.7f, width * 0.35f, points);
        }

        static void PaintScars(in CharacterProfile profile, Color skin)
        {
            int scar = profile[Trait.Scar];
            if (scar == 0) return;
            Color flesh = Color.Lerp(skin, new Color(0.94f, 0.6f, 0.56f), 0.62f);
            Color edge = CharacterLook.Shade(skin, 0.7f);
            for (int pass = 0; pass < 2; pass++)
            {
                float w = pass == 0 ? 2f : 1.05f;
                Face();
                switch (scar)
                {
                    case 1:
                        Cut(w, 13.4f, 11f, 12f, 7f, 11.4f, 3.4f);
                        break;
                    case 2:
                        Cut(w * 1.15f, -19f, -2.4f, -14f, -6.4f, -8.6f, -11.4f);
                        break;
                    case 3:
                        Cut(w * 1.2f, 11.4f, 12f, 9.4f, 4f, 9f, -4f, 7f, -10f);
                        break;
                    case 4:
                        Cut(w, 11f, -3.6f, 18f, -10.6f);
                        Cut(w, 18f, -3.6f, 11f, -10.6f);
                        break;
                    case 5:
                        Cut(w, -21f, 3f, -17f, -4f, -11f, -10f);
                        break;
                    case 6:
                        for (int i = 0; i < 3; i++) Cut(w * 1.1f, -16f + i * 5.4f, 13f - i, -9f + i * 5.4f, 3f - i, -1f + i * 5.2f, -10f - i);
                        break;
                    case 7:
                        Cut(w * 1.1f, -5.6f, -1.6f, 0f, -2.8f, 5.6f, -2.2f);
                        break;
                    default:
                        Cut(w * 1.1f, 4f, -9.4f, 9f, -8.6f, 14f, -4.8f);
                        Cut(w * 1.1f, -4f, -9.4f, -9f, -8.6f, -14f, -4.8f);
                        break;
                }
                canvas.Fill(pass == 0 ? edge : flesh);
            }
            Face();
            if (scar == 5)
            {
                Ticks(-21f, 3f, -17f, -4f, 3);
                Ticks(-17f, -4f, -11f, -10f, 3);
            }
            else if (scar == 8)
            {
                Ticks(5f, -9.2f, 9f, -8.6f, 2);
                Ticks(9f, -8.6f, 14f, -4.8f, 2);
                Ticks(-5f, -9.2f, -9f, -8.6f, 2);
                Ticks(-9f, -8.6f, -14f, -4.8f, 2);
            }
            else return;
            canvas.Fill(CharacterLook.Shade(skin, 0.3f));
        }

        static void Ticks(float x0, float y0, float x1, float y1, int count)
        {
            var along = new Vector2(x1 - x0, y1 - y0).normalized;
            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.5f) / count;
                float x = Mathf.Lerp(x0, x1, t);
                float y = Mathf.Lerp(y0, y1, t);
                canvas.Line(0.5f, x - along.y * 1.5f, y + along.x * 1.5f, x + along.y * 1.5f, y - along.x * 1.5f);
            }
        }

        static void PaintFace(in CharacterProfile profile, Color skin)
        {
            int paint = profile[Trait.FacePaint];
            if (paint == 0) return;
            Color main = profile.ColorOf(Trait.PaintColor);
            Color dark = CharacterLook.Shade(main, 0.6f);
            switch (paint)
            {
                case 1:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Polygon(5.4f, -5f, 20f, -4f, 19.6f, -6.4f, 5.4f, -7f);
                        canvas.Polygon(6.4f, -8.2f, 19.4f, -7.6f, 18.8f, -9.8f, 6.6f, -10f);
                    }
                    canvas.Fill(main);
                    return;
                case 2:
                    Face();
                    canvas.Smooth(-44f, 3.4f, -30f, 4.2f, -18f, 5.2f, -8f, 4.8f, 0f, 3.6f, 8f, 4.8f, 18f, 5.2f, 30f, 4.2f, 44f, 3.4f, 44f, -4f, 30f, -4.4f, 18f, -5.2f, 9f, -5.2f, 3f, -2.6f, 0f, -2.2f, -3f, -2.6f, -9f, -5.2f, -18f, -5.2f, -30f, -4.4f, -44f, -4f);
                    canvas.Fill(main);
                    return;
                case 3:
                    Face();
                    canvas.Polygon(0f, 28f, 1.4f, 14f, -1.2f, 9f, 1.4f, 5f, -0.8f, 0f, 1f, -4f, -1f, -8f, 1f, -12f, -0.6f, -16f, 0f, -24f, 95f, -24f, 95f, 30f);
                    canvas.Fill(main);
                    return;
                case 4:
                    Base(chalk);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Smooth(3f, 1f, 5f, 5.6f, 9.4f, 6.6f, 14f, 5f, 15.6f, 0.4f, 13f, -5f, 8f, -6f, 4f, -3.6f);
                        canvas.Smooth(12f, -8.4f, 20f, -6.4f, 21f, -9f, 15f, -14f, 11.4f, -12f);
                    }
                    canvas.Smooth(0f, -2f, 2.6f, -5.6f, 1.6f, -7.2f, 0f, -6.4f, -1.6f, -7.2f, -2.6f, -5.6f);
                    canvas.Line(0.7f, -10.4f, -9.6f, 10.4f, -9.6f);
                    for (int i = -4; i <= 4; i++) canvas.Taper(0.7f, 0.35f, i * 2.2f, -7.8f + Mathf.Abs(i) * 0.12f, i * 2.2f, -11.8f - Mathf.Abs(i) * 0.05f);
                    canvas.Taper(0.7f, 0.2f, 5f, 15f, 7f, 11.4f, 5.4f, 9.4f);
                    canvas.Fill(soot);
                    return;
                case 5:
                    Base(chalk);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * eyeGap, 0f);
                        canvas.Smooth(0f, 12f, 3.2f, 4f, 5f, 0f, 3.2f, -4.4f, 0f, -9f, -3.2f, -4.4f, -5f, 0f, -3.2f, 4f);
                        canvas.Fill(k < 0 ? new Color(0.2f, 0.46f, 0.88f) : main.grayscale < 0.2f ? new Color(0.98f, 0.76f, 0.2f) : main);
                    }
                    Face();
                    canvas.Smooth(-13f, -5.4f, -10f, -7.6f, -5f, -7f, 0f, -7.4f, 5f, -7f, 10f, -7.6f, 13f, -5.4f, 11f, -11f, 5f, -14.4f, 0f, -15f, -5f, -14.4f, -11f, -11f);
                    canvas.Fill(clownRed);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * 17.4f, -5f);
                        canvas.Disc(0f, 0f, 2.6f);
                    }
                    canvas.Fill(new Color(0.96f, 0.5f, 0.56f));
                    return;
                case 6:
                    Base(new Color(0.95f, 0.55f, 0.14f));
                    Face();
                    canvas.Smooth(-7f, -6f, 0f, -4.6f, 7f, -6f, 9f, -11f, 5f, -16f, 0f, -17f, -5f, -16f, -9f, -11f);
                    canvas.Oval(-eyeGap, 4.6f, 4.4f, 2.4f, 10f);
                    canvas.Oval(eyeGap, 4.6f, 4.4f, 2.4f, -10f);
                    canvas.Fill(chalk);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Blade(2.2f, 30f, 6f, 24f, 5f, 17f, 2f);
                        canvas.Blade(2.2f, 31f, -1f, 24f, -2.4f, 16.4f, -3f);
                        canvas.Blade(2.2f, 30f, -8f, 23f, -8.4f, 14f, -7f);
                        canvas.Blade(2f, 25f, -14.6f, 19f, -13f, 11.6f, -12f);
                        canvas.Blade(2f, 7.4f, 16f, 6f, 12.6f, 3.4f, 9.6f);
                        canvas.Blade(1.6f, 14f, 15f, 12f, 12f, 9f, 9.6f);
                        canvas.Disc(4.6f, -8f, 0.42f);
                        canvas.Disc(6.6f, -8.8f, 0.42f);
                        canvas.Disc(5f, -10f, 0.42f);
                    }
                    canvas.Taper(2.2f, 0.5f, 0f, 17f, 0f, 7.6f);
                    canvas.Fill(soot);
                    return;
                case 7:
                    Face();
                    canvas.Smooth(-6.4f, -6f, 0f, -5f, 6.4f, -6f, 7.6f, -10f, 4f, -13f, 0f, -13.4f, -4f, -13f, -7.6f, -10f);
                    canvas.Fill(chalk, 0.85f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Taper(0.7f, 0.25f, 8.6f, -6.6f, 21f, -4f);
                        canvas.Taper(0.7f, 0.25f, 8.8f, -8.4f, 22f, -8.2f);
                        canvas.Taper(0.7f, 0.25f, 8.6f, -10.2f, 20.6f, -12.4f);
                        canvas.Taper(1f, 0.3f, 12.4f, 1.6f, 16.6f, 4.6f);
                    }
                    canvas.Line(0.6f, 0f, -6f, 0f, -8.6f);
                    canvas.Fill(main);
                    return;
                case 8:
                    Base(new Color(0.42f, 0.46f, 0.26f));
                    FacePatches(7001, 12, new Color(0.22f, 0.27f, 0.16f));
                    FacePatches(7201, 9, new Color(0.52f, 0.42f, 0.27f));
                    FacePatches(7401, 7, new Color(0.13f, 0.13f, 0.11f));
                    return;
                case 9:
                    Face(9f, 1f, 1.12f);
                    canvas.Polygon(-3f, 15f, 5.4f, 15f, 2f, 5f, 6.6f, 5.6f, -3.4f, -14f, -0.6f, -2.4f, -5.2f, -3f);
                    canvas.Fill(CharacterLook.Tint(main, 0.75f));
                    Face(9f, 1f);
                    canvas.Polygon(-2.4f, 13.6f, 4.2f, 13.6f, 1f, 4.2f, 5.4f, 4.6f, -2.6f, -11.4f, 0f, -1.6f, -4.2f, -2f);
                    canvas.Fill(main);
                    return;
                case 10:
                    Face(-eyeGap, 0f);
                    canvas.Star(0f, 0.6f, 12.4f, 5.4f, 5);
                    canvas.Fill(CharacterLook.Tint(main, 0.7f));
                    canvas.Star(0f, 0.6f, 10.8f, 4.7f, 5);
                    canvas.Fill(main);
                    return;
                case 11:
                    Face();
                    for (int i = -1; i <= 1; i++)
                    {
                        canvas.Taper(1.5f, 1f, i * 3f, -12.6f, i * 3f, -19f);
                        canvas.Taper(1.2f, 0.6f, i * 3.4f, 9.6f, i * 4.4f, 15f - Mathf.Abs(i));
                    }
                    for (int k = -1; k <= 1; k += 2)
                    {
                        for (int i = 0; i < 4; i++) canvas.Disc(k * (6f + i * 3.4f), -5.8f + i * 0.55f, 0.72f);
                        canvas.Taper(1.2f, 0.5f, k * 14f, 1.4f, k * 23f, 3.8f);
                        canvas.Taper(1.2f, 0.5f, k * 14f, -0.9f, k * 23.4f, -0.4f);
                    }
                    canvas.Fill(main);
                    return;
                case 12:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * 15f, -6.8f, 1f, k * 8f);
                        canvas.Heart(0f, 0f, 3.6f);
                        Face(k * 20.4f, -2.4f, 1f, k * 16f);
                        canvas.Heart(0f, 0f, 1.6f);
                    }
                    canvas.Fill(main);
                    return;
                case 13:
                    Base(chalk);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(k * eyeGap, 0f);
                        canvas.Polygon(-1.2f, 3f, 0f, 11f, 1.2f, 3f, 1.2f, -3f, 0f, -11.6f, -1.2f, -3f);
                    }
                    canvas.Fill(soot);
                    return;
                case 14:
                    Base(chalk);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Blade(3f, 5f, -2.4f, 9f, -5.4f, 15f, -2f, 20f, 7f, 17f, 13f);
                        canvas.Blade(3f, 4.4f, 7.4f, 8f, 10.6f, 13f, 12.6f, 15f, 17f);
                        canvas.Blade(2.6f, 28f, 2f, 22f, -5f, 14f, -9f, 11f, -13f);
                        canvas.Blade(2.4f, 26f, -8f, 20f, -12.4f, 12f, -16f);
                    }
                    canvas.Blade(2.4f, 0f, 16f, 0.2f, 12f, 0f, 7.6f);
                    canvas.Fill(main.grayscale < 0.2f ? new Color(0.82f, 0.1f, 0.13f) : main);
                    return;
                case 15:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Smooth(1.2f, 2f, 5f, 6.6f, 11f, 7.6f, 19f, 5f, 28f, 0f, 22f, -7f, 13f, -8f, 6f, -5.4f);
                    }
                    canvas.Fill(chalk);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Face(0f, 0f, 1f, 0f, k < 0);
                        canvas.Smooth(2.6f, 1.4f, 6f, 5f, 11f, 5.8f, 18f, 3.4f, 24.6f, -0.6f, 20.4f, -5.2f, 13f, -6.2f, 6.4f, -4f);
                    }
                    canvas.Taper(2.6f, 1f, 0f, 16f, 0f, 2f);
                    canvas.Fill(new Color(0.16f, 0.15f, 0.18f));
                    return;
                case 16:
                    Color[] flag = { new Color(0f, 0.6f, 0.26f), new Color(1f, 0.85f, 0.05f), new Color(0.06f, 0.2f, 0.55f) };
                    for (int i = 0; i < 3; i++)
                    {
                        for (int k = -1; k <= 1; k += 2)
                        {
                            Face(0f, 0f, 1f, 0f, k < 0);
                            float y = -3.6f - i * 2.5f;
                            canvas.Polygon(8f + i * 0.4f, y - 1f, 21f, y + 1.6f, 21f, y - 0.7f, 8.4f + i * 0.4f, y - 3.3f);
                        }
                        canvas.Fill(flag[i]);
                    }
                    return;
                default:
                    Face(0f, 0f, 1f, 0f, false);
                    canvas.Blade(2.6f, 3.4f, 15f, 9f, 10.4f, 17f, 7f, 20f, -0.4f, 14f, -7f);
                    canvas.Blade(2.2f, 24f, 9f, 24f, 2f, 21.6f, -6f, 14f, -14f);
                    canvas.Blade(2f, 4.4f, -4.6f, 9f, -6f, 14f, -11f, 13f, -17f);
                    canvas.Blade(1.8f, 11f, 15.6f, 16f, 12f, 22f, 12.6f);
                    canvas.Polygon(18f, 3.4f, 24.4f, 5f, 19.6f, 0.4f);
                    canvas.Polygon(15f, -6f, 21f, -9f, 15.4f, -9.4f);
                    canvas.Polygon(5f, 9.6f, 6f, 5.6f, 9.4f, 8.6f);
                    canvas.Fill(main);
                    return;
            }
        }

        static void Base(Color color)
        {
            Face();
            canvas.Smooth(-27f, 6f, -24f, 13f, -12f, 17f, 0f, 17.8f, 12f, 17f, 24f, 13f, 27f, 6f, 28f, -4f, 25f, -12f, 17f, -18.4f, 0f, -20f, -17f, -18.4f, -25f, -12f, -28f, -4f);
            canvas.Fill(color);
        }

        static void FacePatches(int seed, int count, Color color)
        {
            for (int i = 0; i < count; i++)
            {
                Face(Hash(seed + i * 5, -25f, 25f), Hash(seed + i * 5 + 1, -16f, 15f), Hash(seed + i * 5 + 2, 0.75f, 1.35f), Hash(seed + i * 5 + 3, -30f, 30f));
                canvas.Smooth(4.6f, 0.4f, 3f, 1.7f, 0.8f, 1.1f, -1.2f, 2f, -4.4f, 1f, -3.4f, -0.6f, -4.4f, -1.6f, -1f, -1.2f, 0.8f, -2f, 3.6f, -1.2f);
            }
            canvas.Fill(color);
        }

        static void PaintEyeMakeup(in CharacterProfile profile)
        {
            int makeup = profile[Trait.EyeMakeup];
            if (makeup == 0) return;
            Color line = new Color(0.09f, 0.08f, 0.1f);
            if (makeup >= 3 && makeup <= 6)
            {
                Color lid = LidColor(profile, profile.skin);
                for (int k = -1; k <= 1; k += 2)
                {
                    Face(k * eyeGap, 0f, 1f, 0f, k < 0);
                    canvas.Smooth(-4.6f, 0.4f, -3.4f, 4.4f, 0.6f, 6f, 5f, 5.4f, 7.4f, 3f, 5f, 0.4f, 0f, 2f);
                    if (makeup == 6) canvas.Smooth(-4.8f, 0f, -3f, -4.4f, 1f, -5.4f, 5f, -4f, 6f, 0.6f, 2f, 2f);
                }
                canvas.Fill(lid, makeup == 6 ? 0.75f : 0.8f);
            }
            if (makeup == 1 || makeup == 2 || makeup >= 3 && makeup <= 5)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    Face(k * eyeGap, 0f, 1f, 0f, k < 0);
                    canvas.Curve(0.7f, 1.3f, -3.9f, 0.6f, -2.6f, 3.6f, 0f, 4.7f, 2.8f, 3.4f, 4.2f, 0.8f);
                    if (makeup == 2) canvas.Taper(1.6f, 0.15f, 3.4f, 1f, 6f, 2.6f, 9f, 5.4f);
                }
                canvas.Fill(line);
                return;
            }
            if (makeup != 7) return;
            for (int k = -1; k <= 1; k += 2)
            {
                Face(k * eyeGap, 0f, 1f, 0f, k < 0);
                canvas.Smooth(-4.4f, 0.6f, -2.6f, 4.2f, 1f, 5f, 4.6f, 2.6f, 4.8f, -2f, 1.6f, -5f, -2.4f, -4.6f);
                canvas.Curve(1.7f, 0.5f, -1.8f, -3.6f, -2.2f, -7f, -1.4f, -10.6f);
                canvas.Curve(1.9f, 0.6f, 1f, -4f, 1.6f, -8.6f, 0.8f, -14f);
                canvas.Curve(1.4f, 0.4f, 3f, -3.4f, 3.8f, -6f, 3.6f, -8.6f);
            }
            canvas.Fill(line, 0.8f);
        }
    }
}
