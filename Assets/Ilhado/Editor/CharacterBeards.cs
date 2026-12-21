using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class CharacterHair
    {
        public const int beardCount = 18;
        const int dark = 10;
        const int base1 = 11;

        static Influence Chin(Vector3 p) => Influence.Blend(CharacterBody.head, CharacterBody.torso, CharacterBody.Smooth(1.38f, 1.16f, p.y) * 0.62f);

        public static void BuildBeard(Sculpt sculpt, int style, int cover = 0)
        {
            ShapeBeard(sculpt, style);
            if (cover == 1) FlattenBeard(sculpt);
            else if (cover == 2) FlattenUnderGas(sculpt);
        }

        static void ShapeBeard(Sculpt sculpt, int style)
        {
            switch (style)
            {
                case 1:
                    Moustache(sculpt);
                    return;
                case 2:
                    Jaw(sculpt, 1.403f, 1.466f, 1.5f, 1.556f, 1.46f, (theta, v) => 0.013f + 0.004f * Ridge(theta, 40f, 0f) + 0.024f * (1f - Rise(0f, 0.8f, Mathf.Abs(theta))) * (1f - Rise(0.2f, 0.9f, v)));
                    Moustache(sculpt);
                    return;
                case 4:
                    Moustache(sculpt);
                    Circle(sculpt, 0.0105f);
                    Tuft3(sculpt, 0f, 1.446f, 0.04f, 0.052f, 0.03f, -0.036f, 0.012f);
                    return;
                case 5:
                    Moustache(sculpt);
                    Circle(sculpt, 0.0095f);
                    for (int i = -1; i <= 1; i++) Whisk(sculpt, 0.05f, 0.042f, i == 0 ? base1 : dark, new Vector3(i * 0.021f, 1.452f, 0.232f), new Vector3(i * 0.024f, 1.41f, 0.252f), new Vector3(i * 0.012f, 1.355f, 0.262f), new Vector3(i * 0.004f, 1.3f, 0.252f));
                    return;
                case 6:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Whisk(sculpt, 0.05f, 0.036f, base1, On(k * 0.004f, 1.513f, 0.014f), On(k * 0.03f, 1.508f, 0.024f), On(k * 0.058f, 1.488f, 0.022f), On(k * 0.078f, 1.448f, 0.012f));
                        Whisk(sculpt, 0.044f, 0.032f, dark, On(k * 0.002f, 1.505f, 0.013f), On(k * 0.024f, 1.494f, 0.02f), On(k * 0.046f, 1.472f, 0.018f), On(k * 0.056f, 1.44f, 0.01f));
                        Whisk(sculpt, 0.034f, 0.03f, base1, On(k * 0.002f, 1.51f, 0.016f), On(k * 0.014f, 1.492f, 0.02f), On(k * 0.022f, 1.47f, 0.013f));
                    }
                    return;
                case 7:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var curl = new[]
                        {
                            On(k * 0.001f, 1.51f, 0.007f), On(k * 0.022f, 1.513f, 0.012f), On(k * 0.05f, 1.503f, 0.014f), On(k * 0.078f, 1.504f, 0.018f), On(k * 0.1f, 1.519f, 0.022f),
                            On(k * 0.105f, 1.538f, 0.024f), On(k * 0.094f, 1.549f, 0.024f), On(k * 0.083f, 1.542f, 0.023f), On(k * 0.084f, 1.531f, 0.023f)
                        };
                        Twirl(sculpt, curl, new[] { 0.0085f, 0.0125f, 0.0098f, 0.0075f, 0.0062f, 0.0055f, 0.005f, 0.0044f, 0.0034f });
                    }
                    return;
                case 8:
                    Moustache(sculpt);
                    for (int k = -1; k <= 1; k += 2) Whisk(sculpt, 0.034f, 0.026f, base1, On(k * 0.052f, 1.51f, 0.006f), On(k * 0.066f, 1.488f, 0.012f), On(k * 0.069f, 1.455f, 0.012f), On(k * 0.066f, 1.415f, 0.008f));
                    return;
                case 9:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        HeadShell.Build(sculpt, new ShellSpec
                        {
                            thetaFrom = k > 0 ? 0.52f : -1.42f,
                            thetaTo = k > 0 ? 1.42f : -0.52f,
                            columns = 14,
                            rows = 8,
                            bottom = theta => Mathf.Lerp(1.436f, 1.455f, CharacterBody.Smooth(0.5f, 1.4f, Mathf.Abs(theta))) + 0.006f * Ridge(theta, 40f, 0f),
                            top = theta => Mathf.Lerp(1.476f, 1.61f, CharacterBody.Smooth(0.5f, 1.25f, Mathf.Abs(theta))),
                            thickness = (theta, v) => 0.008f + (0.02f + 0.007f * Ridge(theta, 40f, 0f)) * Mathf.Sin(Mathf.Clamp01(1f - v * 0.86f) * Mathf.PI * 0.62f),
                            slotAt = (theta, v) => Tone(Noise(Mathf.FloorToInt(theta * 6.4f) + 40) < 0.4f ? dark : base1),
                            slot = CharacterLook.whisker,
                            rimSlot = CharacterLook.whiskerShade
                        });
                    }
                    return;
                case 10:
                    Jaw(sculpt, 1.406f, 1.428f, 1.44f, 1.57f, 1.52f, (theta, v) => 0.009f);
                    Stripe(sculpt, base1, 0.0052f, 0.0075f, -0.052f, 1.497f, 0f, 1.508f, 0.052f, 1.497f);
                    for (int k = -1; k <= 1; k += 2) Stripe(sculpt, base1, 0.0052f, 0.0062f, k * 0.052f, 1.497f, k * 0.064f, 1.47f, k * 0.058f, 1.436f);
                    return;
                case 11:
                    Tuft3(sculpt, 0f, 1.464f, 0.026f, 0.03f, 0.018f, -0.028f, 0.008f);
                    return;
                case 12:
                    Bush(sculpt, 1.365f, 0.03f, 0.04f);
                    return;
                case 13:
                    Bush(sculpt, 1.39f, 0.024f, 0.034f);
                    for (int i = -3; i <= 3; i++)
                    {
                        float x = i * 0.036f;
                        float end = 1.145f + Mathf.Abs(i) * 0.038f;
                        Whisk(sculpt, 0.066f, 0.05f, (i & 1) == 0 ? base1 : dark, new Vector3(x, 1.45f, 0.222f - Mathf.Abs(i) * 0.008f), new Vector3(x * 1.12f, 1.38f, 0.252f - Mathf.Abs(i) * 0.01f), new Vector3(x * 0.95f, 1.27f, 0.246f - Mathf.Abs(i) * 0.006f), new Vector3(x * 0.55f, end, 0.222f));
                    }
                    return;
                case 14:
                    Bush(sculpt, 1.385f, 0.022f, 0.032f);
                    var braid = new[] { new Vector3(0f, 1.42f, 0.246f), new Vector3(0f, 1.35f, 0.266f), new Vector3(0f, 1.26f, 0.252f), new Vector3(0f, 1.165f, 0.226f) };
                    int from = sculpt.vertexCount;
                    Braid(sculpt, braid, 0.042f, 0.026f, 0f, 1f, Chin);
                    Repaint(sculpt, from);
                    BeardTie(sculpt, braid[3], new Vector3(0f, -0.055f, -0.004f), 0.022f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var small = new[] { new Vector3(k * 0.092f, 1.43f, 0.222f), new Vector3(k * 0.1f, 1.365f, 0.236f), new Vector3(k * 0.088f, 1.285f, 0.222f) };
                        from = sculpt.vertexCount;
                        Braid(sculpt, small, 0.024f, 0.017f, 0f, 1f, Chin);
                        Repaint(sculpt, from);
                        BeardTie(sculpt, small[2], new Vector3(0f, -0.034f, -0.002f), 0.0145f);
                    }
                    return;
                case 15:
                    Bush(sculpt, 1.392f, 0.02f, 0.028f);
                    for (int k = -1; k <= 1; k += 2)
                    {
                        for (int i = 0; i < 3; i++) Whisk(sculpt, 0.058f, 0.046f, i == 1 ? dark : base1, new Vector3(k * (0.022f + i * 0.026f), 1.45f, 0.224f - i * 0.006f), new Vector3(k * (0.036f + i * 0.024f), 1.385f, 0.254f - i * 0.008f), new Vector3(k * (0.052f + i * 0.012f), 1.31f, 0.258f - i * 0.004f), new Vector3(k * 0.066f, 1.235f + i * 0.012f, 0.246f));
                    }
                    return;
                case 16:
                    Jaw(sculpt, 1.408f, 1.462f, 1.49f, 1.552f, 1.46f, (theta, v) => 0.01f + 0.006f * Ridge(theta, 44f, 0f));
                    Moustache(sculpt);
                    for (int i = 0; i < 19; i++)
                    {
                        float t = i / 18f * 2f - 1f;
                        float x = t * 0.205f;
                        float y = 1.43f + Mathf.Abs(t) * 0.05f;
                        float drop = Noise(i + 700, 0.05f, 0.14f) * (1f - Mathf.Abs(t) * 0.45f);
                        Vector3 root = On(Mathf.Clamp(x, -0.198f, 0.198f), y, 0.008f);
                        Vector3 away = (root - new Vector3(0f, 1.5f, 0f)).normalized;
                        Whisk(sculpt, 0.034f, 0.024f, i % 3 == 0 ? dark : base1, root, root + away * 0.022f + Vector3.down * drop * 0.4f, root + away * Noise(i + 730, 0.012f, 0.036f) + new Vector3(Noise(i + 760, -0.02f, 0.02f), -drop, 0f));
                    }
                    return;
                case 17:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var upturned = new[] { On(k * 0.002f, 1.509f, 0.007f), On(k * 0.026f, 1.511f, 0.0115f), On(k * 0.052f, 1.502f, 0.0125f), On(k * 0.076f, 1.507f, 0.015f), On(k * 0.093f, 1.524f, 0.018f) };
                        Twirl(sculpt, upturned, new[] { 0.0072f, 0.0102f, 0.0082f, 0.0056f, 0.0018f });
                    }
                    Whisk(sculpt, 0.036f, 0.028f, base1, On(0f, 1.464f, 0.004f), On(0f, 1.44f, 0.014f), new Vector3(0f, 1.395f, 0.252f), new Vector3(0f, 1.345f, 0.256f));
                    return;
            }
        }

        static Vector3 On(float x, float y, float lift) => CharacterFace.On(x, y, lift);

        static void Moustache(Sculpt sculpt)
        {
            int from = sculpt.vertexCount;
            var line = new List<Vector3>();
            float[] xs = { -0.064f, -0.045f, -0.022f, 0f, 0.022f, 0.045f, 0.064f };
            float[] ys = { 1.494f, 1.505f, 1.511f, 1.51f, 1.511f, 1.505f, 1.494f };
            for (int i = 0; i < xs.Length; i++) line.Add(On(xs[i], ys[i], 0.004f));
            float[] radii = { 0.006f, 0.012f, 0.015f, 0.013f, 0.015f, 0.012f, 0.006f };
            Shapes.Tube(sculpt, line, radii, 8, Influence.One(CharacterBody.head), CharacterLook.whisker, true, true, Vector3.up);
            Dye(sculpt, from, 0f, p => 0.5f, CharacterLook.beardGroup);
        }

        static void Twirl(Sculpt sculpt, IList<Vector3> path, float[] radii)
        {
            int from = sculpt.vertexCount;
            List<Vector3> dense = Spline(path, 3);
            var widths = new List<float>();
            for (int i = 0; i < dense.Count; i++)
            {
                float t = i / 3f;
                int k = Mathf.Min(radii.Length - 2, Mathf.FloorToInt(t));
                widths.Add(Mathf.Lerp(radii[k], radii[k + 1], t - k));
            }
            Shapes.Tube(sculpt, dense, widths, 7, Influence.One(CharacterBody.head), CharacterLook.whisker, true, true, Vector3.forward);
            Dye(sculpt, from, 0f, p => 0.5f, CharacterLook.beardGroup);
        }

        static void Stripe(Sculpt sculpt, int tone, float half, float thick, params float[] points)
        {
            int from = sculpt.vertexCount;
            var controls = new List<Vector3>();
            for (int i = 0; i + 1 < points.Length; i += 2) controls.Add(new Vector3(points[i], points[i + 1], 0f));
            var path = new List<Vector3>();
            var normals = new List<Vector3>();
            var widths = new List<float>();
            List<Vector3> dense = Spline(controls, 4);
            for (int i = 0; i < dense.Count; i++)
            {
                CharacterFace.FacePoint(dense[i].x, dense[i].y, out Vector3 point, out Vector3 normal);
                path.Add(point + normal * 0.002f);
                normals.Add(normal);
                widths.Add(half * Mathf.Lerp(0.55f, 1f, Mathf.Sin((i + 0.5f) / dense.Count * Mathf.PI)));
            }
            CharacterFace.Ribbon(sculpt, path, normals, widths, thick, Influence.One(CharacterBody.head), Tone(tone));
            Dye(sculpt, from, 0f, p => 0.5f, CharacterLook.beardGroup);
        }

        static void Circle(Sculpt sculpt, float half)
        {
            for (int k = -1; k <= 1; k += 2) Stripe(sculpt, base1, half, 0.013f, k * 0.056f, 1.504f, k * 0.069f, 1.485f, k * 0.066f, 1.458f, k * 0.046f, 1.438f, k * 0.018f, 1.43f);
        }

        static void Whisk(Sculpt sculpt, float width, float thick, int tone, params Vector3[] points)
        {
            List<Vector3> path = Spline(points, 3);
            var normals = new List<Vector3>();
            foreach (Vector3 p in path) normals.Add(new Vector3(p.x * 1.4f, 0f, p.z).normalized);
            int from = sculpt.vertexCount;
            Clump(sculpt, path, normals, width, thick, tone, broad.Shape(0.8f, 0.35f, 0.08f));
            Dye(sculpt, from, 0f, p => 0.5f, CharacterLook.beardGroup);
            Weigh(sculpt, from, Chin);
        }

        static void Tuft3(
            Sculpt sculpt,
            float x,
            float y,
            float width,
            float height,
            float thick,
            float drop,
            float reach
        )
        {
            for (int i = -1; i <= 1; i++)
            {
                float across = x + i * width * 0.34f;
                Whisk(sculpt, width * 0.62f, thick, i == 0 ? base1 : dark, On(across, y + height * 0.22f, 0.003f), On(across * 1.1f, y - height * 0.2f, 0.01f + reach * 0.6f), On(across * 0.7f, y - height * 0.45f, 0.012f + reach) + new Vector3(0f, drop, 0f));
            }
        }

        static void Jaw(
            Sculpt sculpt,
            float low,
            float middleTop,
            float cheek,
            float side,
            float throat,
            Func<float, float, float> thickness
        )
        {
            HeadShell.Build(sculpt, new ShellSpec
            {
                thetaFrom = -1.46f,
                thetaTo = 1.46f,
                columns = 36,
                rows = 8,
                bottom = theta => Mathf.Lerp(low, Mathf.Min(throat, side - 0.03f), CharacterBody.Smooth(1.05f, 1.46f, Mathf.Abs(theta))),
                top = theta => HeadShell.Around(theta, middleTop, cheek, side, side),
                thickness = thickness,
                slotAt = (theta, v) => Tone(Noise(Mathf.FloorToInt(theta * 6.4f) + 90) < 0.3f ? dark : base1),
                slot = CharacterLook.whisker,
                rimSlot = CharacterLook.whiskerShade
            });
        }

        static void Bush(Sculpt sculpt, float low, float thin, float thick)
        {
            Jaw(sculpt, 1.404f, 1.47f, 1.506f, 1.566f, 1.45f, (theta, v) => thin * 0.55f + 0.009f * Ridge(theta, 40f, 0f) + thin * (1f - Rise(0.1f, 0.95f, v)));
            for (int row = 0; row < 2; row++)
            {
                int count = row == 0 ? 11 : 10;
                for (int i = 0; i < count; i++)
                {
                    float t = (i + 0.5f) / count * 2f - 1f;
                    float x = t * 0.196f;
                    float y = (row == 0 ? 1.432f : 1.468f) + Mathf.Abs(t) * Mathf.Abs(t) * 0.06f;
                    float drop = Mathf.Lerp(1.42f - low, 0.02f, Mathf.Abs(t)) + (row == 0 ? 0.012f : 0f);
                    Vector3 root = On(x, y, thin * 0.5f);
                    Vector3 away = (root - new Vector3(0f, 1.5f, 0f)).normalized;
                    Whisk(sculpt, 0.056f, 0.036f, (i + row) % 2 == 0 ? base1 : dark, root, root + away * thick * 0.7f + Vector3.down * drop * 0.35f, root + away * thick * 0.62f + Vector3.down * drop + new Vector3(t * 0.008f, 0f, 0f));
                }
            }
            for (int k = -1; k <= 1; k += 2)
            {
                Whisk(sculpt, 0.036f, 0.03f, base1, On(k * 0.002f, 1.513f, 0.01f), On(k * 0.03f, 1.51f, 0.018f), On(k * 0.056f, 1.492f, 0.018f), On(k * 0.08f, 1.46f, 0.02f));
                Whisk(sculpt, 0.026f, 0.022f, dark, On(k * 0.002f, 1.505f, 0.008f), On(k * 0.026f, 1.499f, 0.014f), On(k * 0.044f, 1.484f, 0.013f));
            }
            Whisk(sculpt, 0.032f, 0.024f, dark, On(0f, 1.47f, 0.008f), On(0f, 1.45f, 0.02f), On(0f, 1.425f, 0.026f));
        }

        static void BeardTie(Sculpt sculpt, Vector3 at, Vector3 drop, float radius)
        {
            Tie(sculpt, at + drop * 0.05f, drop, radius * 0.82f, 0.0095f, CharacterLook.jewel, Chin);
            for (int i = 0; i < 2; i++) Whisk(sculpt, radius * 1.5f, radius * 1.2f, base1 - i, at + drop * 0.15f, at + drop * 0.6f + new Vector3((i - 0.5f) * radius * 0.7f, 0f, 0f), at + drop);
        }

        static void Repaint(Sculpt sculpt, int from)
        {
            for (int i = from; i < sculpt.vertexCount; i++) sculpt.Map(i, CharacterLook.beardGroup, 0f, 0.5f);
            sculpt.ReplaceSlots(from, slot => slot >= CharacterLook.strandDeep && slot <= CharacterLook.strandLight ? slot == CharacterLook.strand || slot == CharacterLook.strandLight ? CharacterLook.whisker : CharacterLook.whiskerShade : slot);
        }

        static void FlattenUnderGas(Sculpt sculpt)
        {
            var hidden = new bool[sculpt.vertexCount];
            for (int i = 0; i < sculpt.vertexCount; i++)
            {
                Vector3 p = sculpt.Position(i);
                Project(p, out float theta, out _, out Vector3 surface, out Vector3 normal, out float distance);
                float bottom = Mathf.Lerp(1.415f, 1.47f, CharacterBody.Smooth(0f, 1.4f, Mathf.Abs(theta)));
                float below = bottom - p.y;
                if (below > 0.04f) continue;
                float allowed = Mathf.Lerp(0.0095f, 0.03f, (below - 0.002f) / 0.038f);
                if (distance > allowed) sculpt.Move(i, surface + normal * allowed);
                hidden[i] = p.y > bottom + 0.014f && Mathf.Abs(theta) < 1.36f;
            }
            sculpt.RemoveFaces((a, b, c) => hidden[a] && hidden[b] && hidden[c]);
        }

        static void FlattenBeard(Sculpt sculpt)
        {
            var hidden = new bool[sculpt.vertexCount];
            var veil = new ShellSpec { curtain = 1.445f, flare = 0.25f };
            for (int i = 0; i < sculpt.vertexCount; i++)
            {
                Vector3 p = sculpt.Position(i);
                Project(p, out float theta, out float y, out Vector3 surface, out Vector3 normal, out float distance);
                float angle = Mathf.Abs(theta);
                float bottom = Mathf.Lerp(1.33f, 1.43f, CharacterBody.Smooth(0f, 1.1f, angle));
                if (p.y < bottom - 0.004f) continue;
                if (p.y < 1.445f)
                {
                    HeadShell.BaseSurface(veil, theta, p.y, out Vector3 cloth, out Vector3 outward);
                    float over = Vector3.Dot(p - cloth, outward);
                    if (over > 0.006f) sculpt.Move(i, p - outward * (over - 0.006f));
                    hidden[i] = p.y > bottom + 0.016f;
                    continue;
                }
                if (distance > 0.007f) sculpt.Move(i, surface + normal * 0.007f);
                hidden[i] = p.y < HeadShell.Around(theta, 1.556f, 1.545f, 1.522f, 1.522f) - 0.008f && angle < 1.6f;
            }
            sculpt.RemoveFaces((a, b, c) => hidden[a] && hidden[b] && hidden[c]);
        }
    }
}
