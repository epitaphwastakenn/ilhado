using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterAccessories
    {
        const float n = CharacterFace.noseHeight;
        const float m = CharacterFace.mouthHeight;
        const float b = CharacterFace.browHeight;

        static Influence Head => Influence.One(CharacterBody.head);

        static Vector3 Lobe(float side) => CharacterFace.EarPoint(side, 0f, -0.0455f, 0.0145f, 1f, 16f);

        public static Vector3 LobeOffset(int ear)
        {
            Vector3 at;
            switch (ear)
            {
                case 1: at = CharacterFace.EarPoint(1f, 0f, -0.0455f, 0.0145f, 0.76f, 13f); break;
                case 2: at = CharacterFace.EarPoint(1f, 0f, -0.0455f, 0.0145f, 1.36f, 20f); break;
                case 3: at = CharacterFace.EarPoint(1f, 0f, -0.0455f, 0.0145f, 1.2f, 52f); break;
                case 4: at = CharacterFace.EarPoint(1f, 0f, -0.0455f, 0.0145f, 1.02f, 18f); break;
                case 5: at = CharacterFace.EarPoint(1f, 0f, -0.0455f, 0.0145f, 1.02f, 34f); break;
                case 6: at = CharacterFace.EarPoint(1f, 0f, -0.078f, 0.0145f, 1f, 18f); break;
                case 7: at = CharacterFace.EarPoint(1f, 0f, -0.0455f, 0.0145f, 1.06f, 18f); break;
                default: return Vector3.zero;
            }
            return at - Lobe(1f);
        }

        static readonly Vector3[] nostrils =
        {
            new Vector3(0.0235f, n - 0.004f, 0.01f), new Vector3(0.0365f, n - 0.007f, 0.012f), new Vector3(0.0225f, n - 0.0145f, 0.018f), new Vector3(0.0178f, n, 0.018f), new Vector3(0.0185f, n - 0.0115f, 0.02f), new Vector3(0.0445f, n - 0.004f, 0.009f),
            new Vector3(0.0138f, n - 0.008f, 0.012f), new Vector3(0.0268f, n - 0.008f, 0.012f), new Vector3(0.0345f, n - 0.004f, 0.032f), new Vector3(0.0195f, n + 0.002f, 0.016f), new Vector3(0.037f, n - 0.002f, 0.006f), new Vector3(0.0125f, n - 0.004f, 0.002f)
        };

        static readonly Vector3[] septums =
        {
            new Vector3(0f, n - 0.0165f, 0.016f), new Vector3(0f, n - 0.0245f, 0.026f), new Vector3(0f, n - 0.0375f, 0.028f), new Vector3(0f, n - 0.0085f, 0.027f), new Vector3(0f, n - 0.031f, 0.024f), new Vector3(0f, n - 0.0175f, 0.018f),
            new Vector3(0f, n - 0.0175f, 0.018f), new Vector3(0f, n - 0.0215f, 0.018f), new Vector3(0f, n - 0.0305f, 0.032f), new Vector3(0f, n - 0.0095f, 0.028f), new Vector3(0f, n - 0.0145f, 0.012f), new Vector3(0f, n - 0.01f, 0.003f)
        };

        public static Vector3 NoseOffset(int nose, bool septum)
        {
            Vector3[] table = septum ? septums : nostrils;
            Vector3 at = table[Mathf.Clamp(nose, 0, table.Length - 1)];
            float front = CharacterBody.HeadFront(0f, at.y).z - CharacterBody.HeadFront(0f, table[0].y).z;
            return at - table[0] + new Vector3(0f, 0f, front);
        }

        static void Torus(
            Sculpt sculpt,
            Vector3 center,
            Vector3 axis,
            float radius,
            float thickness,
            int sides,
            int slot,
            Influence influence,
            float from = 0f,
            float to = 360f
        )
        {
            Quaternion turn = Quaternion.FromToRotation(Vector3.forward, axis.normalized);
            bool closed = to - from >= 359.9f;
            int count = Mathf.Max(6, Mathf.RoundToInt(sides * (to - from) / 360f));
            int[] first = null;
            int[] previous = null;
            int last = closed ? count - 1 : count;
            for (int i = 0; i <= last; i++)
            {
                float angle = Mathf.Lerp(from, to, i / (float)count) * Mathf.Deg2Rad;
                var radial = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                var along = new Vector3(-Mathf.Sin(angle), Mathf.Cos(angle), 0f);
                int[] ring = CharacterBody.Ring(sculpt, new RingSpec(center + turn * radial * radius, turn * along, thickness, thickness, 2f), 6, influence, turn * radial);
                if (previous == null) first = ring;
                else ring = sculpt.Bridge(previous, ring, slot);
                previous = ring;
            }
            if (closed)
            {
                sculpt.Bridge(previous, first, slot);
                return;
            }
            float a0 = from * Mathf.Deg2Rad;
            float a1 = to * Mathf.Deg2Rad;
            sculpt.Cap(first, center + turn * (new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * radius + new Vector3(Mathf.Sin(a0), -Mathf.Cos(a0), 0f) * thickness), influence, slot);
            sculpt.Cap(previous, center + turn * (new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * radius + new Vector3(-Mathf.Sin(a1), Mathf.Cos(a1), 0f) * thickness), influence, slot);
        }

        static void Ball(Sculpt sculpt, Vector3 at, float radius, int slot, Influence influence, int stacks = 5, int slices = 8) => Shapes.Ellipsoid(sculpt, at, Vector3.one * radius, Quaternion.identity, stacks, slices, influence, slot);

        static void Plate(
            Sculpt sculpt,
            IList<Vector2> outline,
            Vector3 center,
            Quaternion turn,
            float thickness,
            int slot,
            int edge,
            Influence influence
        )
        {
            int count = outline.Count;
            var front = new int[count];
            var back = new int[count];
            for (int i = 0; i < count; i++)
            {
                var p = new Vector3(outline[i].x, outline[i].y, 0f);
                front[i] = sculpt.Add(center + turn * (p + Vector3.forward * thickness * 0.5f), influence);
                back[i] = sculpt.Add(center + turn * (p - Vector3.forward * thickness * 0.5f), influence);
            }
            int middleFront = sculpt.Add(center + turn * Vector3.forward * thickness * 0.62f, influence);
            int middleBack = sculpt.Add(center - turn * Vector3.forward * thickness * 0.62f, influence);
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                sculpt.Triangle(front[i], front[next], middleFront, turn * Vector3.forward, slot);
                sculpt.Triangle(back[i], back[next], middleBack, turn * Vector3.back, slot);
                Vector3 away = sculpt.Position(front[i]) + sculpt.Position(front[next]) - center * 2f;
                sculpt.Quad(front[i], front[next], back[next], back[i], away, edge);
            }
        }

        static List<Vector2> Outline(params float[] points)
        {
            var list = new List<Vector2>();
            for (int i = 0; i + 1 < points.Length; i += 2) list.Add(new Vector2(points[i], points[i + 1]));
            return list;
        }

        static List<Vector2> CrossOutline(float size)
        {
            float w = size * 0.16f;
            float h = size * 0.34f;
            float top = size * 0.42f;
            return Outline(-w, top, w, top, w, top - size * 0.22f, h, top - size * 0.22f, h, top - size * 0.52f, w, top - size * 0.52f, w, -size * 0.58f, -w, -size * 0.58f, -w, top - size * 0.52f, -h, top - size * 0.52f, -h, top - size * 0.22f, -w, top - size * 0.22f);
        }

        static List<Vector2> HeartOutline(float size)
        {
            var points = new List<Vector2>();
            for (int i = 0; i < 18; i++)
            {
                float t = i / 18f * Mathf.PI * 2f;
                float s = Mathf.Sin(t);
                points.Add(new Vector2(16f * s * s * s, 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t)) * (size / 17f));
            }
            return points;
        }

        public static void BuildEarrings(Sculpt sculpt, int style)
        {
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                if (style == 4 && side < 0f) continue;
                Vector3 lobe = Lobe(side);
                var outward = new Vector3(side, 0f, 0f);
                Quaternion face = Quaternion.LookRotation(outward, Vector3.up);
                switch (style)
                {
                    case 1:
                        Ball(sculpt, lobe + outward * 0.0065f, 0.0078f, CharacterLook.jewel, Head);
                        break;
                    case 2:
                        Torus(sculpt, lobe + new Vector3(side * 0.003f, -0.0165f, 0f), outward, 0.0195f, 0.0036f, 18, CharacterLook.jewel, Head);
                        break;
                    case 3:
                        Torus(sculpt, lobe + new Vector3(side * 0.007f, -0.0345f, 0f), outward + Vector3.up * 0.12f, 0.0385f, 0.0042f, 24, CharacterLook.jewel, Head);
                        break;
                    case 4:
                        Torus(sculpt, lobe + new Vector3(side * 0.004f, -0.022f, 0f), outward, 0.0255f, 0.0046f, 20, CharacterLook.jewel, Head);
                        Ball(sculpt, lobe + new Vector3(side * 0.004f, -0.0475f, 0f), 0.0072f, CharacterLook.jewelShade, Head);
                        break;
                    case 5:
                        Ball(sculpt, lobe + outward * 0.0055f, 0.0055f, CharacterLook.jewel, Head, 4, 7);
                        Shapes.Tube(sculpt, new[] { lobe + outward * 0.007f, lobe + new Vector3(side * 0.0075f, -0.018f, 0f) }, new[] { 0.0018f, 0.0018f }, 5, Head, CharacterLook.jewelShade, true, true, Vector3.forward);
                        Plate(sculpt, CrossOutline(0.044f), lobe + new Vector3(side * 0.0078f, -0.0365f, 0f), face, 0.0062f, CharacterLook.jewel, CharacterLook.jewelShade, Head);
                        break;
                    case 6:
                        Ball(sculpt, lobe + outward * 0.0055f, 0.0065f, CharacterLook.jewel, Head, 4, 7);
                        Plate(sculpt, Outline(0f, 0.004f, 0.0085f, -0.012f, 0.0145f, -0.034f, 0.0135f, -0.052f, 0.0155f, -0.058f, 0.0115f, -0.07f, 0.0005f, -0.096f, -0.0065f, -0.078f, -0.0115f, -0.07f, -0.0105f, -0.062f, -0.0135f, -0.046f, -0.0105f, -0.022f, -0.0045f, -0.006f), lobe + new Vector3(side * 0.0085f, -0.004f, 0f), face * Quaternion.Euler(6f, 0f, 0f), 0.004f, CharacterLook.feather, CharacterLook.featherTip, Head);
                        Shapes.Tube(sculpt, new[] { lobe + new Vector3(side * 0.0105f, 0f, 0f), lobe + new Vector3(side * 0.0165f, -0.088f, 0f) }, new[] { 0.0022f, 0.0014f }, 5, Head, CharacterLook.featherTip, true, true, Vector3.forward);
                        break;
                    case 7:
                        Shapes.Tube(sculpt, new[] { lobe + new Vector3(-side * 0.012f, 0.0035f, 0f), lobe + new Vector3(side * 0.0095f, 0.0035f, 0f) }, new[] { 0.0168f, 0.0168f }, 14, Head, CharacterLook.black, true, true, Vector3.up);
                        Shapes.Tube(sculpt, new[] { lobe + new Vector3(0f, 0.0035f, 0f), lobe + new Vector3(side * 0.0128f, 0.0035f, 0f) }, new[] { 0.0105f, 0.0105f }, 12, Head, CharacterLook.jewel, true, true, Vector3.up);
                        break;
                    case 8:
                        Ball(sculpt, lobe + outward * 0.0055f, 0.0065f, CharacterLook.jewel, Head, 4, 7);
                        Shapes.Tube(sculpt, new[] { lobe + new Vector3(side * 0.0075f, -0.005f, 0f), lobe + new Vector3(side * 0.0115f, -0.026f, 0.003f), lobe + new Vector3(side * 0.0125f, -0.047f, 0.012f), lobe + new Vector3(side * 0.0115f, -0.062f, 0.025f) }, new[] { 0.0082f, 0.0088f, 0.0064f, 0.0014f }, 8, Head, CharacterLook.bone, true, true, Vector3.forward);
                        break;
                    case 9:
                        Ball(sculpt, lobe + new Vector3(side * 0.0065f, 0f, 0f), 0.0052f, CharacterLook.jewel, Head, 4, 7);
                        Ball(sculpt, lobe + new Vector3(side * 0.0085f, -0.0165f, 0f), 0.0122f, CharacterLook.pearl, Head, 7, 10);
                        break;
                }
            }
        }

        public static void BuildPiercing(Sculpt sculpt, int style)
        {
            Vector3 front = CharacterBody.HeadFront(0f, nostrils[0].y);
            switch (style)
            {
                case 1:
                    Torus(sculpt, new Vector3(nostrils[0].x, nostrils[0].y, front.z + nostrils[0].z), new Vector3(0.75f, 0f, 0.65f), 0.0105f, 0.0024f, 14, CharacterLook.jewel, Head);
                    return;
                case 2:
                    float base2 = CharacterBody.HeadFront(0f, septums[0].y).z;
                    Torus(sculpt, new Vector3(0f, septums[0].y - 0.0035f, base2 + septums[0].z), Vector3.forward, 0.0115f, 0.0029f, 16, CharacterLook.jewel, Head, 130f, 410f);
                    for (int k = -1; k <= 1; k += 2) Ball(sculpt, new Vector3(k * 0.0078f, septums[0].y + 0.0055f, base2 + septums[0].z), 0.0044f, CharacterLook.jewel, Head, 4, 7);
                    return;
                case 3:
                    Ball(sculpt, CharacterFace.On(0.112f, b + 0.021f, 0.006f), 0.0068f, CharacterLook.jewel, Head);
                    Ball(sculpt, CharacterFace.On(0.117f, b - 0.013f, 0.006f), 0.0068f, CharacterLook.jewel, Head);
                    Shapes.Tube(sculpt, new[] { CharacterFace.On(0.112f, b + 0.021f, 0.006f), CharacterFace.On(0.1145f, b + 0.004f, 0.0135f), CharacterFace.On(0.117f, b - 0.013f, 0.006f) }, new[] { 0.0028f, 0.0028f, 0.0028f }, 6, Head, CharacterLook.jewelShade, true, true, Vector3.forward);
                    return;
                case 4:
                    Torus(sculpt, CharacterFace.On(0f, m - 0.0165f, 0.007f), new Vector3(1f, 0f, 0f), 0.0098f, 0.0026f, 14, CharacterLook.jewel, Head);
                    return;
                case 5:
                    for (int k = -1; k <= 1; k += 2) Ball(sculpt, CharacterFace.On(k * 0.0225f, m - 0.0175f, 0.004f), 0.0066f, CharacterLook.jewel, Head);
                    return;
                case 6:
                    for (int k = -1; k <= 1; k += 2) Ball(sculpt, CharacterFace.On(k * 0.0235f, 1.592f, 0.004f), 0.0068f, CharacterLook.jewel, Head);
                    Shapes.Tube(sculpt, new[] { CharacterFace.On(-0.0235f, 1.592f, 0.004f), CharacterFace.On(0f, 1.593f, 0.006f), CharacterFace.On(0.0235f, 1.592f, 0.004f) }, new[] { 0.0028f, 0.0028f, 0.0028f }, 6, Head, CharacterLook.jewelShade, true, true, Vector3.up);
                    return;
                case 7:
                    var start = new Vector3(nostrils[0].x, nostrils[0].y, front.z + nostrils[0].z);
                    Torus(sculpt, start, new Vector3(0.75f, 0f, 0.65f), 0.0088f, 0.0022f, 12, CharacterLook.jewel, Head);
                    var links = new List<Vector3>();
                    links.Add(start + new Vector3(0.008f, -0.006f, 0f));
                    Drape(links, 0.14f, n - 0.014f, 1.5f, 1.528f, 0.03f, 0.0045f);
                    links.Add(Lobe(1f) + new Vector3(0f, 0.004f, 0.014f));
                    Chain(sculpt, links, 0.0042f, CharacterLook.jewel, CharacterLook.jewelShade, p => Head);
                    return;
            }
        }

        static void Drape(
            List<Vector3> path,
            float theta0,
            float y0,
            float theta1,
            float y1,
            float sag,
            float lift
        )
        {
            for (int i = 0; i <= 14; i++)
            {
                float t = i / 14f;
                float theta = Mathf.Lerp(theta0, theta1, t);
                float y = Mathf.Lerp(y0, y1, t) - sag * Mathf.Sin(t * Mathf.PI);
                path.Add(CharacterBody.HeadSurface(theta, y) + CharacterBody.HeadNormal(theta, y) * lift);
            }
        }

        static void Chain(Sculpt sculpt, IList<Vector3> path, float size, int slot, int second, Func<Vector3, Influence> influence)
        {
            float total = 0f;
            for (int i = 1; i < path.Count; i++) total += Vector3.Distance(path[i - 1], path[i]);
            int count = Mathf.Max(4, Mathf.RoundToInt(total / (size * 2.1f)));
            for (int i = 0; i < count; i++)
            {
                float target = (i + 0.5f) / count * total;
                float walked = 0f;
                for (int j = 0; j + 1 < path.Count; j++)
                {
                    float length = Vector3.Distance(path[j], path[j + 1]);
                    if (walked + length < target)
                    {
                        walked += length;
                        continue;
                    }
                    Vector3 at = Vector3.Lerp(path[j], path[j + 1], (target - walked) / Mathf.Max(1e-6f, length));
                    Vector3 direction = (path[j + 1] - path[j]).normalized;
                    bool flat = i % 2 == 0;
                    Quaternion turn = Quaternion.FromToRotation(Vector3.up, direction) * Quaternion.Euler(0f, flat ? 0f : 90f, 0f);
                    Shapes.Blob(sculpt, at, new Vector3(size * 0.95f, size * 1.35f, size * 0.5f), turn, 2.4f, 2.2f, 4, 6, influence(at), flat ? slot : second);
                    break;
                }
            }
        }

        public static void BuildFaceGear(Sculpt sculpt, int style)
        {
            const float eye = CharacterFace.eyeHeight;
            const float gap = CharacterFace.eyeSpacing;
            switch (style)
            {
                case 1:
                    CharacterFace.Relief(sculpt, -gap, eye - 0.002f, 0.108f, s => 0.046f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(s * Mathf.PI)), 0.42f), s => -0.05f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(s * Mathf.PI)), 0.5f), 0.0225f, 0.42f, 16, 10, Head, CharacterLook.black);
                    CharacterFace.Stroke(sculpt, 0.0025f, 0.0042f, Head, CharacterLook.strap, -gap + 0.034f, eye + 0.03f, 0.0072f, -0.02f, eye + 0.072f, 0.0072f, 0.06f, eye + 0.118f, 0.0072f, 0.15f, eye + 0.155f, 0.0072f, 0.19f, eye + 0.17f, 0.0072f);
                    var strap = new List<Vector3> { CharacterFace.On(-gap - 0.042f, eye + 0.01f, 0.0025f), CharacterFace.On(-0.16f, eye + 0.018f, 0.0025f) };
                    var strapNormals = new List<Vector3> { Vector3.forward, Vector3.forward };
                    for (int i = 0; i <= 7; i++)
                    {
                        float theta = Mathf.Lerp(-0.86f, -1.86f, i / 7f);
                        float y = eye + Mathf.Lerp(0.026f, 0.054f, i / 7f);
                        strap.Add(CharacterBody.HeadSurface(theta, y) + CharacterBody.HeadNormal(theta, y) * 0.0025f);
                        strapNormals.Add(CharacterBody.HeadNormal(theta, y));
                    }
                    var strapWidths = new List<float>();
                    for (int i = 0; i < strap.Count; i++) strapWidths.Add(0.0072f);
                    CharacterFace.Ribbon(sculpt, strap, strapNormals, strapWidths, 0.0042f, Head, CharacterLook.strap);
                    CharacterFace.Stroke(sculpt, 0.0215f, 0.0018f, Head, CharacterLook.leather, -gap - 0.02f, eye + 0.012f, 0.0022f, -gap, eye - 0.002f, 0.0026f, -gap + 0.02f, eye - 0.016f, 0.0022f);
                    CharacterFace.Stroke(sculpt, 0.0215f, 0.0018f, Head, CharacterLook.leather, -gap + 0.02f, eye + 0.012f, 0.0022f, -gap, eye - 0.002f, 0.0026f, -gap - 0.02f, eye - 0.016f, 0.0022f);
                    return;
                case 2:
                    CharacterFace.Stroke(sculpt, 0.0012f, 0.0038f, Head, CharacterLook.gauze, 0.098f, 1.541f, 0.0112f, 0.12f, 1.533f, 0.0125f, 0.142f, 1.525f, 0.0125f, 0.164f, 1.517f, 0.0112f);
                    CharacterFace.Stroke(sculpt, 0.0032f, 0.0032f, Head, CharacterLook.gauzeShade, 0.12f, 1.533f, 0.0088f, 0.131f, 1.529f, 0.0092f, 0.142f, 1.525f, 0.0088f);
                    return;
                case 3:
                    for (int k = -1; k <= 1; k += 2)
                    {
                        CharacterFace.FacePoint(k * gap, eye, out Vector3 point, out Vector3 normal);
                        Torus(sculpt, point + normal * 0.024f, normal, 0.0525f, 0.0042f, 22, CharacterLook.gold, Head);
                        Vector3 hinge = CharacterFace.On(k * 0.143f, eye + 0.012f, 0.022f);
                        Vector3 bend = CharacterBody.HeadSurface(k * 1.15f, 1.6f) + CharacterBody.HeadNormal(k * 1.15f, 1.6f) * 0.01f;
                        Vector3 ear = CharacterBody.HeadSurface(k * 1.52f, 1.606f) + CharacterBody.HeadNormal(k * 1.52f, 1.606f) * 0.008f;
                        Shapes.Tube(sculpt, new[] { hinge, bend, ear }, new[] { 0.004f, 0.0036f, 0.0036f }, 6, Head, CharacterLook.gold, true, true, Vector3.up);
                    }
                    Shapes.Tube(sculpt, new[] { CharacterFace.On(-0.037f, eye + 0.008f, 0.024f), CharacterFace.On(0f, eye + 0.016f, 0.03f), CharacterFace.On(0.037f, eye + 0.008f, 0.024f) }, new[] { 0.0038f, 0.0038f, 0.0038f }, 6, Head, CharacterLook.gold, true, true, Vector3.up);
                    return;
                case 4:
                    CharacterFace.FacePoint(gap, eye, out Vector3 lens, out Vector3 look);
                    Torus(sculpt, lens + look * 0.024f, look, 0.0515f, 0.0052f, 22, CharacterLook.jewel, Head);
                    var chain = new List<Vector3>();
                    chain.Add(lens + look * 0.023f + new Vector3(0.05f, -0.012f, 0f));
                    Drape(chain, 0.62f, eye - 0.03f, 1.5f, 1.556f, 0.036f, 0.006f);
                    Chain(sculpt, chain, 0.0038f, CharacterLook.jewel, CharacterLook.jewelShade, p => Head);
                    return;
                case 5:
                    Ball(sculpt, new Vector3(0f, n, CharacterBody.HeadFront(0f, n).z + 0.026f), 0.041f, CharacterLook.clownNose, Head, 10, 16);
                    return;
                case 6:
                    Vector3 back = new Vector3(0.262f, 1.618f, -0.075f);
                    Vector3 tip = new Vector3(0.268f, 1.64f, 0.108f);
                    Vector3 way = (tip - back).normalized;
                    Shapes.Tube(sculpt, new[] { back, tip }, new[] { 0.0078f, 0.0078f }, 6, Head, CharacterLook.pencil, true, false, Vector3.up);
                    Shapes.Tube(sculpt, new[] { tip, tip + way * 0.016f }, new[] { 0.0078f, 0.0026f }, 6, Head, CharacterLook.pencilWood, false, false, Vector3.up);
                    Shapes.Tube(sculpt, new[] { tip + way * 0.0155f, tip + way * 0.021f }, new[] { 0.0027f, 0.0007f }, 6, Head, CharacterLook.black, false, true, Vector3.up);
                    Shapes.Tube(sculpt, new[] { back - way * 0.012f, back }, new[] { 0.0084f, 0.0084f }, 8, Head, CharacterLook.petal, true, false, Vector3.up);
                    Shapes.Tube(sculpt, new[] { back - way * 0.001f, back + way * 0.007f }, new[] { 0.0088f, 0.0088f }, 8, Head, CharacterLook.metalLight, false, false, Vector3.up);
                    return;
                case 7:
                    var center = new Vector3(-0.268f, 1.648f, 0.062f);
                    Vector3 facing = new Vector3(-0.86f, 0.22f, 0.5f).normalized;
                    Quaternion turn = Quaternion.LookRotation(facing, Vector3.up);
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * 60f;
                        Quaternion petal = turn * Quaternion.Euler(0f, 0f, a);
                        Shapes.Blob(sculpt, center + petal * new Vector3(0f, 0.0285f, 0.004f), new Vector3(0.0175f, 0.0235f, 0.0062f), petal * Quaternion.Euler(-16f, 0f, 0f), 2f, 2f, 5, 8, Head, i % 2 == 0 ? CharacterLook.petal : CharacterLook.petalShade);
                    }
                    Shapes.Ellipsoid(sculpt, center + facing * 0.0075f, new Vector3(0.0135f, 0.0135f, 0.0095f), turn, 5, 9, Head, CharacterLook.beadB);
                    for (int k = -1; k <= 1; k += 2) Shapes.Blob(sculpt, center + turn * new Vector3(k * 0.036f, -0.026f, -0.006f), new Vector3(0.012f, 0.0265f, 0.0036f), turn * Quaternion.Euler(0f, 0f, k * 54f), 1.6f, 1.7f, 5, 7, Head, CharacterLook.leaf);
                    return;
            }
        }

        static Vector3 TorsoFront(float x, float y, float lift)
        {
            Section section = CharacterBody.ColumnAt(y, 0, CharacterBody.neckSection);
            float ratio = Mathf.Clamp(x / section.width, -0.999f, 0.999f);
            float theta = Mathf.Asin(Mathf.Clamp(Mathf.Sign(ratio) * Mathf.Pow(Mathf.Abs(ratio), section.squareness / 2f), -1f, 1f));
            Vector3 normal = y < 1.345f ? CharacterBody.TorsoNormal(theta, y) : new Vector3(Mathf.Sin(theta) * 0.6f, 0.75f, Mathf.Cos(theta) * 0.6f).normalized;
            return section.Point(theta) + normal * lift;
        }

        static List<Vector3> Loop(float drop, float width, float lift)
        {
            var path = new List<Vector3>();
            const int half = 13;
            for (int i = -half; i <= half; i++)
            {
                float t = i / (float)half;
                float across = Mathf.Sin(t * Mathf.PI * 0.5f);
                float y = Mathf.Lerp(drop, 1.366f, 1f - Mathf.Sqrt(Mathf.Max(0f, 1f - across * across * 0.985f)));
                path.Add(TorsoFront(across * width, y, lift));
            }
            Section rim = CharacterBody.ColumnAt(1.366f, 0, CharacterBody.neckSection);
            float start = Mathf.Asin(Mathf.Pow(Mathf.Clamp01(width / rim.width), rim.squareness / 2f));
            const int around = 20;
            for (int i = 1; i < around; i++)
            {
                float t = i / (float)around;
                float theta = Mathf.Lerp(start, Mathf.PI * 2f - start, t);
                float y = 1.366f + 0.012f * Mathf.Sin(t * Mathf.PI);
                Vector3 p = CharacterBody.ColumnAt(y, 0, CharacterBody.neckSection).Point(theta);
                Vector3 normal = (new Vector3(p.x, 0f, p.z + 0.01f).normalized + Vector3.up * 0.9f).normalized;
                path.Add(p + normal * lift);
            }
            path.Add(path[0]);
            return path;
        }

        static Influence Torso(Vector3 p) => p.y > 1.36f ? Influence.Blend(CharacterBody.torso, CharacterBody.head, 0.12f) : Influence.One(CharacterBody.torso);

        static void CordLoop(Sculpt sculpt, float drop, float width, float radius, int slot)
        {
            int from = sculpt.vertexCount;
            List<Vector3> path = Loop(drop, width, radius * 0.75f);
            var radii = new List<float>();
            for (int i = 0; i < path.Count; i++) radii.Add(radius);
            Shapes.Tube(sculpt, path, radii, 6, Influence.One(CharacterBody.torso), slot, false, false, Vector3.up);
            for (int i = from; i < sculpt.vertexCount; i++) sculpt.Reweight(i, Torso(sculpt.Position(i)));
        }

        static Quaternion ChestTurn(float y) => Quaternion.LookRotation(CharacterBody.TorsoNormal(0f, y), Vector3.up);

        public static void BuildNecklace(Sculpt sculpt, int style)
        {
            Influence torso = Influence.One(CharacterBody.torso);
            switch (style)
            {
                case 1:
                    Chain(sculpt, Loop(1.272f, 0.112f, 0.0055f), 0.0062f, CharacterLook.jewel, CharacterLook.jewelShade, Torso);
                    return;
                case 2:
                    Chain(sculpt, Loop(1.232f, 0.122f, 0.0105f), 0.0125f, CharacterLook.jewel, CharacterLook.jewelShade, Torso);
                    return;
                case 3:
                    Chain(sculpt, Loop(1.212f, 0.106f, 0.004f), 0.0042f, CharacterLook.metalLight, CharacterLook.metalDark, Torso);
                    for (int i = 0; i < 2; i++)
                    {
                        var tag = new List<Vector2>();
                        for (int k = 0; k < 16; k++)
                        {
                            float a = k * Mathf.PI / 8f;
                            tag.Add(new Vector2(0.0155f * CharacterBody.Super(Mathf.Cos(a), 3.4f), 0.0265f * CharacterBody.Super(Mathf.Sin(a), 2.6f)));
                        }
                        float y = 1.182f - i * 0.006f;
                        Plate(sculpt, tag, TorsoFront((i - 0.5f) * 0.018f, y, 0.008f + i * 0.005f), ChestTurn(y) * Quaternion.Euler(0f, 0f, i == 0 ? 11f : -9f), 0.0038f, i == 0 ? CharacterLook.metalLight : CharacterLook.watchFace, CharacterLook.metalDark, torso);
                    }
                    return;
                case 4:
                    CordLoop(sculpt, 1.275f, 0.108f, 0.0036f, CharacterLook.cord);
                    Plate(sculpt, Outline(-0.0165f, 0.013f, -0.008f, 0.017f, 0f, 0.0145f, 0.008f, 0.017f, 0.0165f, 0.013f, 0.0115f, -0.004f, 0.0055f, -0.021f, 0.001f, -0.034f, -0.0045f, -0.02f, -0.0105f, -0.003f), TorsoFront(0f, 1.258f, 0.0085f), ChestTurn(1.258f), 0.0075f, CharacterLook.bone, CharacterLook.paper, torso);
                    for (int k = -1; k <= 1; k += 2) Ball(sculpt, TorsoFront(k * 0.02f, 1.28f, 0.006f), 0.0068f, CharacterLook.beadC, torso, 4, 7);
                    return;
                case 5:
                    List<Vector3> beads = Loop(1.262f, 0.116f, 0.0085f);
                    float total = 0f;
                    for (int i = 1; i < beads.Count; i++) total += Vector3.Distance(beads[i - 1], beads[i]);
                    int[] colors = { CharacterLook.beadA, CharacterLook.beadB, CharacterLook.beadC, CharacterLook.beadD };
                    const int count = 38;
                    for (int i = 0; i < count; i++)
                    {
                        float target = i / (float)count * total;
                        float walked = 0f;
                        for (int j = 0; j + 1 < beads.Count; j++)
                        {
                            float length = Vector3.Distance(beads[j], beads[j + 1]);
                            if (walked + length < target)
                            {
                                walked += length;
                                continue;
                            }
                            Vector3 at = Vector3.Lerp(beads[j], beads[j + 1], (target - walked) / Mathf.Max(1e-6f, length));
                            Ball(sculpt, at, i % 4 == 0 ? 0.0118f : 0.0094f, colors[i % 4], Torso(at), 4, 6);
                            break;
                        }
                    }
                    return;
                case 6:
                    Section neck = CharacterBody.ColumnAt(1.386f, CharacterBody.neckBaseSection, CharacterBody.neckSection);
                    Shapes.Band(sculpt, new RingSpec(new Vector3(0f, 1.386f, neck.offset), Vector3.up, neck.width, neck.depth, 2.05f), Vector3.forward, 0.003f, 0.0075f, 0.0105f, 24, Influence.Blend(CharacterBody.torso, CharacterBody.head, 0.55f), CharacterLook.black);
                    Torus(sculpt, new Vector3(0f, 1.379f, neck.offset + neck.depth + 0.011f), Vector3.forward, 0.0125f, 0.0032f, 14, CharacterLook.jewel, Influence.Blend(CharacterBody.torso, CharacterBody.head, 0.55f));
                    return;
                case 7:
                    Chain(sculpt, Loop(1.245f, 0.108f, 0.0045f), 0.005f, CharacterLook.jewel, CharacterLook.jewelShade, Torso);
                    Plate(sculpt, CrossOutline(0.066f), TorsoFront(0f, 1.216f, 0.0085f), ChestTurn(1.216f), 0.0085f, CharacterLook.jewel, CharacterLook.jewelShade, torso);
                    return;
                case 8:
                    Chain(sculpt, Loop(1.262f, 0.106f, 0.004f), 0.0044f, CharacterLook.jewel, CharacterLook.jewelShade, Torso);
                    Plate(sculpt, HeartOutline(0.0255f), TorsoFront(0f, 1.24f, 0.009f), ChestTurn(1.24f), 0.0098f, CharacterLook.heart, CharacterLook.jewel, torso);
                    return;
                case 9:
                    CordLoop(sculpt, 1.268f, 0.108f, 0.0034f, CharacterLook.cord);
                    Vector3 shell = TorsoFront(0f, 1.244f, 0.0085f);
                    Quaternion lie = ChestTurn(1.244f);
                    for (int i = -3; i <= 3; i++) Shapes.Blob(sculpt, shell + lie * new Vector3(Mathf.Sin(i * 0.36f) * 0.0135f, -Mathf.Cos(i * 0.36f) * 0.0135f + 0.008f, 0f), new Vector3(0.0048f, 0.0155f, 0.0062f), lie * Quaternion.Euler(0f, 0f, i * 20.5f), 2f, 2f, 5, 7, torso, (i & 1) == 0 ? CharacterLook.shell : CharacterLook.shellShade);
                    Ball(sculpt, shell + lie * new Vector3(0f, 0.0125f, 0f), 0.0072f, CharacterLook.shellShade, torso, 4, 7);
                    return;
                case 10:
                    CordLoop(sculpt, 1.222f, 0.11f, 0.0038f, CharacterLook.strap);
                    Vector3 hang = TorsoFront(0f, 1.198f, 0.0175f);
                    Shapes.Tube(sculpt, new[] { hang + new Vector3(-0.0115f, -0.004f, 0f), hang + new Vector3(0.0115f, -0.004f, 0f) }, new[] { 0.0152f, 0.0152f }, 12, torso, CharacterLook.plastic, true, true, Vector3.up);
                    Shapes.Blob(sculpt, hang + new Vector3(0f, 0.0055f, 0.0195f), new Vector3(0.0092f, 0.0052f, 0.0185f), Quaternion.identity, 3.4f, 3.4f, 5, 10, torso, CharacterLook.plastic);
                    Shapes.Blob(sculpt, hang + new Vector3(0f, 0.0088f, 0.004f), new Vector3(0.0062f, 0.0032f, 0.0052f), Quaternion.identity, 3f, 3f, 4, 8, torso, CharacterLook.plasticShade);
                    Torus(sculpt, hang + new Vector3(0f, 0.0165f, -0.0065f), Vector3.forward, 0.0058f, 0.0016f, 10, CharacterLook.metalLight, torso);
                    return;
            }
        }

        public sealed class ArmFrame
        {
            public Func<float, RingSpec> ring;
            public Influence influence;
            public Vector3 outer;
            public Vector3 up;
            public float scale = 1f;
        }

        public static ArmFrame BodyArm(float side)
        {
            return new ArmFrame
            {
                influence = Influence.One(CharacterBody.Forearm(side)),
                outer = new Vector3(side, 0f, 0f),
                up = Vector3.up,
                ring = along =>
                {
                    float y = CharacterBody.armRings[CharacterBody.wristRing].center.y + along;
                    int i = CharacterBody.elbowRing;
                    while (i + 1 < CharacterBody.armRings.Length && CharacterBody.armRings[i + 1].center.y > y) i++;
                    RingSpec above = CharacterBody.armRings[i];
                    RingSpec below = CharacterBody.armRings[Mathf.Min(i + 1, CharacterBody.armRings.Length - 1)];
                    float t = Mathf.InverseLerp(above.center.y, below.center.y, y);
                    return new RingSpec(Vector3.Lerp(above.center, below.center, t), Vector3.down, Mathf.Lerp(above.front, below.front, t), Mathf.Lerp(above.side, below.side, t), 2.2f).Mirrored(side);
                }
            };
        }

        static void Cuff(
            Sculpt sculpt,
            ArmFrame arm,
            float along,
            float grow,
            float half,
            int slot,
            int sides = 18
        )
        {
            float[] places = { -1f, -1f, -0.45f, 0.45f, 1f, 1f };
            float[] grows = { -0.003f, grow * 0.7f, grow, grow, grow * 0.7f, -0.003f };
            var rings = new int[places.Length][];
            for (int i = 0; i < places.Length; i++) rings[i] = CharacterBody.Ring(sculpt, arm.ring(along + places[i] * half).Grown(grows[i] * arm.scale), sides, arm.influence, arm.outer);
            for (int i = 0; i + 1 < rings.Length; i++) Shapes.BridgeAround(sculpt, rings[i], rings[i + 1], arm.ring(along).center, slot);
        }

        static Vector3 Around(ArmFrame arm, float along, float degrees, float lift)
        {
            RingSpec spec = arm.ring(along);
            Vector3 down = spec.axis.normalized;
            Vector3 outer = Vector3.ProjectOnPlane(arm.outer, down).normalized;
            Vector3 across = Vector3.Cross(down, outer);
            float a = degrees * Mathf.Deg2Rad;
            Vector3 direction = outer * Mathf.Cos(a) + across * Mathf.Sin(a);
            float x = Mathf.Cos(a) / spec.front;
            float y = Mathf.Sin(a) / spec.side;
            return spec.center + direction * (1f / Mathf.Sqrt(x * x + y * y) + lift * arm.scale);
        }

        static Quaternion Facing(ArmFrame arm, float along, float degrees)
        {
            RingSpec spec = arm.ring(along);
            return Quaternion.LookRotation((Around(arm, along, degrees, 0.01f) - spec.center).normalized, -spec.axis.normalized);
        }

        public static void BuildWrist(Sculpt sculpt, int style, ArmFrame arm)
        {
            float k = arm.scale;
            const float at = 0.042f;
            switch (style)
            {
                case 1:
                    Cuff(sculpt, arm, at, 0.0085f, 0.031f, CharacterLook.terry);
                    Cuff(sculpt, arm, at + 0.0095f, 0.0098f, 0.0036f, CharacterLook.beadA);
                    Cuff(sculpt, arm, at - 0.0095f, 0.0098f, 0.0036f, CharacterLook.beadC);
                    return;
                case 2:
                    Cuff(sculpt, arm, at, 0.0062f, 0.0195f, CharacterLook.leather);
                    Cuff(sculpt, arm, at + 0.0165f, 0.0076f, 0.0026f, CharacterLook.leatherDark);
                    Cuff(sculpt, arm, at - 0.0165f, 0.0076f, 0.0026f, CharacterLook.leatherDark);
                    for (int i = 0; i < 9; i++) Shapes.Ellipsoid(sculpt, Around(arm, at, i * 40f, 0.0068f), Vector3.one * 0.0058f * k, Quaternion.identity, 4, 6, arm.influence, CharacterLook.jewel);
                    return;
                case 3:
                    Cuff(sculpt, arm, at, 0.0052f, 0.0125f, CharacterLook.leatherDark);
                    Quaternion dial = Facing(arm, at, 0f);
                    Vector3 middle = Around(arm, at, 0f, 0.0052f);
                    Vector3 outward = dial * Vector3.forward;
                    Vector3 twelve = dial * Vector3.up;
                    float[] lifts = { -0.004f, 0.0052f, 0.0082f, 0.0092f };
                    float[] widths = { 0.0268f, 0.0282f, 0.027f, 0.0232f };
                    var levels = new Vector3[lifts.Length];
                    for (int i = 0; i < lifts.Length; i++)
                    {
                        levels[i] = middle + outward * (lifts[i] * k);
                        widths[i] *= k;
                    }
                    Shapes.Tube(sculpt, levels, widths, 18, arm.influence, CharacterLook.jewel, true, false, twelve);
                    int[] glass = CharacterBody.Ring(sculpt, new RingSpec(levels[3], outward, widths[3], widths[3], 2f), 18, arm.influence, twelve);
                    sculpt.Cap(glass, middle + outward * 0.0099f * k, arm.influence, CharacterLook.watchFace);
                    Vector3 pin = middle + outward * 0.0104f * k;
                    Shapes.Tube(sculpt, new[] { pin - twelve * 0.003f * k, pin + twelve * 0.0155f * k }, new[] { 0.0015f * k, 0.0011f * k }, 5, arm.influence, CharacterLook.watchCase, true, true, outward);
                    Shapes.Tube(sculpt, new[] { pin, pin + dial * new Vector3(0.0115f, -0.004f, 0f) * k }, new[] { 0.0016f * k, 0.0012f * k }, 5, arm.influence, CharacterLook.red, true, true, outward);
                    Shapes.Ellipsoid(sculpt, middle + dial * new Vector3(0.0285f, 0f, 0.0035f) * k, Vector3.one * 0.0046f * k, Quaternion.identity, 4, 6, arm.influence, CharacterLook.jewelShade);
                    return;
                case 4:
                    var loop = new List<Vector3>();
                    for (int i = 0; i <= 24; i++) loop.Add(Around(arm, at - 0.01f + 0.007f * Mathf.Cos(i * 15f * Mathf.Deg2Rad), i * 15f, 0.0068f));
                    Chain(sculpt, loop, 0.0092f * k, CharacterLook.jewel, CharacterLook.jewelShade, p => arm.influence);
                    return;
                case 5:
                    int[] colors = { CharacterLook.beadA, CharacterLook.beadB, CharacterLook.beadC, CharacterLook.beadD, CharacterLook.pearl };
                    for (int row = 0; row < 2; row++)
                    {
                        for (int i = 0; i < 20; i++) Shapes.Ellipsoid(sculpt, Around(arm, at - 0.012f + row * 0.021f, i * 18f + row * 9f, 0.0062f), Vector3.one * 0.0098f * k, Quaternion.identity, 4, 6, arm.influence, colors[(i * (row + 1) + row) % 5]);
                    }
                    return;
                case 6:
                    int[] ribbons = { CharacterLook.beadA, CharacterLook.beadB, CharacterLook.beadD };
                    for (int i = 0; i < 3; i++)
                    {
                        float place = at - 0.017f + i * 0.0165f;
                        Cuff(sculpt, arm, place, 0.0036f, 0.0062f, ribbons[i], 14);
                        float turn = 24f + i * 38f;
                        for (int end = 0; end < 2; end++)
                        {
                            Vector3 knot = Around(arm, place, turn, 0.005f);
                            Quaternion lie = Facing(arm, place, turn);
                            var points = new[] { knot, knot + lie * new Vector3(end == 0 ? 0.007f : -0.007f, -0.022f, 0.0055f) * k, knot + lie * new Vector3(end == 0 ? 0.0115f : -0.0145f, -0.045f - i * 0.004f, 0.004f) * k };
                            CharacterFace.Ribbon(sculpt, points, new[] { lie * Vector3.forward, lie * Vector3.forward, lie * Vector3.forward }, new[] { 0.0046f * k, 0.005f * k, 0.005f * k }, 0.0012f * k, arm.influence, ribbons[i]);
                        }
                    }
                    return;
                case 7:
                    Cuff(sculpt, arm, at, 0.0062f, 0.0225f, CharacterLook.black);
                    for (int row = 0; row < 2; row++)
                    {
                        for (int i = 0; i < 9; i++)
                        {
                            float turn = i * 40f + row * 20f;
                            float place = at - 0.011f + row * 0.022f;
                            Shapes.Tube(sculpt, new[] { Around(arm, place, turn, 0.004f), Around(arm, place, turn, 0.0245f) }, new[] { 0.0082f * k, 0.0008f * k }, 7, arm.influence, CharacterLook.jewel, false, true, arm.up);
                        }
                    }
                    return;
                case 8:
                    Cuff(sculpt, arm, at + 0.004f, 0.0068f, 0.0265f, CharacterLook.jewel);
                    Cuff(sculpt, arm, at + 0.031f, 0.0098f, 0.0042f, CharacterLook.jewelShade);
                    Cuff(sculpt, arm, at - 0.023f, 0.0098f, 0.0042f, CharacterLook.jewelShade);
                    Shapes.Blob(sculpt, Around(arm, at + 0.004f, 0f, 0.0075f), new Vector3(0.0115f, 0.0155f, 0.0066f) * k, Facing(arm, at + 0.004f, 0f), 2f, 2f, 5, 10, arm.influence, CharacterLook.emerald);
                    return;
                case 9:
                    for (int i = 0; i < 6; i++)
                    {
                        RingSpec spec = arm.ring(at - 0.034f + i * 0.0185f);
                        spec.axis = Quaternion.AngleAxis(i % 2 == 0 ? 9f : -9f, Vector3.Cross(spec.axis, arm.outer)) * spec.axis;
                        Shapes.Band(sculpt, spec, arm.outer, 0.003f * k, (0.0048f + (i % 2) * 0.0014f) * k, 0.0125f * k, 16, arm.influence, i % 2 == 0 ? CharacterLook.gauze : CharacterLook.gauzeShade);
                    }
                    return;
            }
        }

        public static void BuildRing(
            Sculpt sculpt,
            int style,
            Vector3 center,
            Vector3 axis,
            Vector3 outward,
            float radius,
            Influence influence
        )
        {
            Vector3 front = Vector3.ProjectOnPlane(outward, axis).normalized;
            float k = radius / 0.0166f;
            Shapes.Band(sculpt, new RingSpec(center, axis, radius, radius, 2.1f), front, 0.002f * k, 0.0032f * k, 0.0046f * k, 14, influence, CharacterLook.jewel);
            Vector3 top = center + front * (radius + 0.0035f * k);
            Quaternion turn = Quaternion.LookRotation(front, axis);
            switch (style)
            {
                case 2:
                case 3:
                    Shapes.Blob(sculpt, top, new Vector3(0.0092f, 0.0105f, 0.0062f) * k, turn, 2.6f, 1.7f, 4, 8, influence, style == 2 ? CharacterLook.ruby : CharacterLook.emerald);
                    return;
                case 4:
                    Shapes.Ellipsoid(sculpt, top + axis.normalized * 0.001f * k, new Vector3(0.0092f, 0.0098f, 0.0072f) * k, turn, 6, 10, influence, CharacterLook.jewel);
                    for (int s = -1; s <= 1; s += 2) Shapes.Ellipsoid(sculpt, top + turn * new Vector3(s * 0.0036f, 0.0012f, 0.0058f) * k, new Vector3(0.0024f, 0.0028f, 0.002f) * k, turn, 4, 6, influence, CharacterLook.black);
                    return;
                case 5:
                    Shapes.Blob(sculpt, top, new Vector3(0.0105f, 0.0115f, 0.0042f) * k, turn, 3.4f, 4f, 5, 12, influence, CharacterLook.jewel);
                    Shapes.Blob(sculpt, top + front * 0.003f * k, new Vector3(0.0068f, 0.0076f, 0.0028f) * k, turn, 3.4f, 4f, 5, 12, influence, CharacterLook.black);
                    return;
            }
        }

        public static void BuildBodyRing(Sculpt sculpt, int style)
        {
            CharacterHands.RingSeat(out Vector3 spot, out Vector3 along, out float radius);
            BuildRing(sculpt, style, spot, along, Vector3.right, radius, Influence.One(CharacterBody.fingersRight));
        }

        public static void BuildUnderwear(Sculpt sculpt, int cut)
        {
            CharacterClothes.TorsoBand(sculpt, 0.94f, 0.0052f, 0.0158f, CharacterLook.fabricTrim);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                switch (cut)
                {
                    case 0:
                        Hem(sculpt, side, 0.7f, 0.0036f, 0.0065f, CharacterLook.fabric);
                        break;
                    case 2:
                        Skirt(sculpt, side, new[] { 0.7f, 0.64f, 0.59f, 0.545f }, new[] { 0.006f, 0.0115f, 0.0155f, 0.0195f }, 0.55f);
                        break;
                    case 3:
                        Skirt(sculpt, side, new[] { 0.7f, 0.66f, 0.625f }, new[] { 0.0055f, 0.0095f, 0.0125f }, 0.63f);
                        break;
                    case 4:
                        Hem(sculpt, side, 0.176f, 0.0058f, 0.0125f, CharacterLook.fabricTrim);
                        break;
                    case 5:
                        Hem(sculpt, side, 0.692f, 0.0165f, 0.0165f, CharacterLook.fabric);
                        Hem(sculpt, side, 0.672f, 0.0135f, 0.0062f, CharacterLook.fabricShade);
                        Vector3 pin = CharacterBody.TorsoSurface(side * 0.62f, 0.902f) + CharacterBody.TorsoNormal(side * 0.62f, 0.902f) * 0.0325f;
                        Shapes.Blob(sculpt, pin, new Vector3(0.0225f, 0.0068f, 0.0055f), Quaternion.LookRotation(CharacterBody.TorsoNormal(side * 0.62f, 0.902f), Vector3.up), 2.4f, 2f, 5, 10, Influence.One(CharacterBody.hips), CharacterLook.jewel);
                        Shapes.Ellipsoid(sculpt, pin + new Vector3(side * 0.018f, 0f, -0.002f), new Vector3(0.0088f, 0.0088f, 0.0072f), Quaternion.identity, 5, 8, Influence.One(CharacterBody.hips), CharacterLook.petal);
                        break;
                }
            }
            if (cut != 5) return;
            var rings = new List<int[]>();
            float[] heights = { 0.762f, 0.728f, 0.755f, 0.8f, 0.85f, 0.9f, 0.93f };
            float[] grows = { -0.03f, -0.004f, 0.021f, 0.031f, 0.0295f, 0.0215f, 0.002f };
            for (int i = 0; i < heights.Length; i++)
            {
                Section section = CharacterBody.TorsoAt(Mathf.Max(0.745f, heights[i]));
                var spec = new RingSpec(new Vector3(0f, heights[i], section.offset), Vector3.up, section.width + grows[i], section.depth + grows[i], section.squareness);
                int[] ring = CharacterBody.Ring(sculpt, spec, CharacterBody.columnSides, Influence.One(0), Vector3.forward);
                foreach (int index in ring) sculpt.Reweight(index, CharacterBody.TorsoInfluence(sculpt.Position(index)));
                CharacterBody.MapAround(sculpt, ring, CharacterLook.torsoGroup, Mathf.Max(0.745f, heights[i]), Vector3.up, Vector3.forward);
                rings.Add(ring);
            }
            for (int i = 0; i + 1 < rings.Count; i++) Shapes.BridgeAround(sculpt, rings[i], rings[i + 1], new Vector3(0f, i == 0 ? 3f : 0.85f, 0f), CharacterLook.torsoSkin);
        }

        static RingSpec LegAt(float y, float side, float grow)
        {
            RingSpec[] rings = CharacterBody.legRings;
            int i = 0;
            while (i + 1 < rings.Length && rings[i + 1].center.y > y) i++;
            RingSpec above = rings[i];
            RingSpec below = rings[Mathf.Min(i + 1, rings.Length - 1)];
            float t = Mathf.InverseLerp(above.center.y, below.center.y, y);
            Vector3 center = Vector3.Lerp(above.center, below.center, t);
            center.y = y;
            return new RingSpec(center, Vector3.down, Mathf.Lerp(above.side, below.side, t) + grow, Mathf.Lerp(above.front, below.front, t) + grow, 2.2f).Mirrored(side);
        }

        static Influence LegWeight(float side, float y)
        {
            RingSpec[] rings = CharacterBody.legRings;
            int i = 0;
            while (i + 1 < rings.Length && rings[i + 1].center.y > y) i++;
            float t = i + 1 < rings.Length ? Mathf.InverseLerp(rings[i].center.y, rings[i + 1].center.y, y) : 0f;
            return Influence.Lerp(CharacterBody.LegInfluence(side, i), CharacterBody.LegInfluence(side, Mathf.Min(i + 1, rings.Length - 1)), t);
        }

        static void Hem(Sculpt sculpt, float side, float y, float grow, float half, int slot)
        {
            int first = sculpt.vertexCount;
            Shapes.Band(sculpt, LegAt(y, side, 0f), Vector3.forward, 0.003f, grow, half, CharacterBody.legSides, LegWeight(side, y), slot);
            for (int i = first; i < sculpt.vertexCount; i++) sculpt.Move(i, CharacterBody.Seat(sculpt.Position(i)));
        }

        static int[] SkirtRing(Sculpt sculpt, float side, float height, float grow, float along)
        {
            int[] ring = CharacterBody.Ring(sculpt, LegAt(height, side, grow), CharacterBody.legSides, LegWeight(side, height), Vector3.forward);
            foreach (int index in ring) sculpt.Move(index, CharacterBody.Seat(sculpt.Position(index)));
            CharacterBody.MapAround(sculpt, ring, CharacterBody.LegGroup(side), along, Vector3.up, Vector3.forward);
            return ring;
        }

        static void Skirt(Sculpt sculpt, float side, float[] heights, float[] grows, float hem)
        {
            const float cloth = 0.0055f;
            int slot = CharacterLook.mapped + CharacterBody.LegGroup(side);
            int last = heights.Length - 1;
            int[] outer = CharacterBody.PelvisLoop(sculpt, side, -0.0015f);
            CharacterBody.MapAround(sculpt, outer, CharacterBody.LegGroup(side), CharacterBody.column[0].y, Vector3.up, Vector3.forward);
            CharacterBody.SnapSeam(sculpt, outer, CharacterBody.LegGroup(side));
            for (int k = 0; k <= last; k++) outer = sculpt.Bridge(outer, SkirtRing(sculpt, side, heights[k], grows[k], Mathf.Max(heights[k], hem + 0.004f)), slot);
            int[] inner = SkirtRing(sculpt, side, heights[last], grows[last] - cloth, hem + 0.009f);
            for (int j = 0; j < outer.Length; j++) sculpt.Quad(outer[j], outer[(j + 1) % outer.Length], inner[(j + 1) % outer.Length], inner[j], Vector3.down, slot);
            for (int k = last - 1; k >= 0; k--)
            {
                int[] next = SkirtRing(sculpt, side, heights[k], grows[k] - cloth, Mathf.Max(heights[k], hem + 0.03f));
                Vector3 middle = (sculpt.Center(inner) + sculpt.Center(next)) * 0.5f;
                for (int j = 0; j < inner.Length; j++)
                {
                    int after = (j + 1) % inner.Length;
                    sculpt.Quad(inner[j], inner[after], next[after], next[j], middle - (sculpt.Position(inner[j]) + sculpt.Position(next[after])) * 0.5f, slot);
                }
                inner = next;
            }
        }
    }
}
