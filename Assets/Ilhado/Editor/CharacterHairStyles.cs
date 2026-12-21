using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class CharacterHair
    {
        static readonly Flow plain = Flow.plain;
        static readonly Flow broad = Flow.plain.Shape(0.85f, 0.45f, 0.16f);
        static readonly Flow swept = Flow.plain.Shape(0.6f, 0.4f, 0.3f);

        static Influence Tail(Vector3 p) => Influence.One(CharacterBody.ponytail);

        static Influence Front(Vector3 p) => Influence.Blend(CharacterBody.head, CharacterBody.torso, CharacterBody.Smooth(1.45f, 1.27f, p.y));

        static Influence Nape(Vector3 p) => Influence.Blend(CharacterBody.head, CharacterBody.ponytail, CharacterBody.Smooth(1.6f, 1.44f, p.y) * 0.9f);

        static Vector3 OverDirection(float side, float angle)
        {
            float s = side * Mathf.Deg2Rad;
            float a = angle * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(s), Mathf.Cos(s) * Mathf.Sin(a), Mathf.Cos(s) * Mathf.Cos(a));
        }

        static Vector3 AcrossDirection(float front, float roll)
        {
            float f = front * Mathf.Deg2Rad;
            float r = roll * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(f) * Mathf.Sin(r), Mathf.Cos(f) * Mathf.Cos(r), Mathf.Sin(f));
        }

        static Vector3 Compass(float yaw, float elevation)
        {
            float a = yaw * Mathf.Deg2Rad;
            float e = elevation * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(a) * Mathf.Cos(e));
        }

        static void Along(
            Sculpt sculpt,
            IList<Vector3> directions,
            IList<float> lifts,
            float width,
            float thick,
            int tone,
            Flow flow
        )
        {
            var path = new List<Vector3>();
            var normals = new List<Vector3>();
            for (int i = 0; i < directions.Count; i++)
            {
                Surface(directions[i], out Vector3 point, out Vector3 normal);
                path.Add(point + normal * lifts[i]);
                normals.Add(normal);
            }
            Clump(sculpt, path, normals, width, thick, tone, flow);
        }

        static void Over(Sculpt sculpt, float width, float thick, int tone, Flow flow, float side, params float[] steps) => Swath(sculpt, width, thick, tone, flow, steps, v => OverDirection(side, v));

        static void Across(Sculpt sculpt, float width, float thick, int tone, Flow flow, float front, params float[] steps) => Swath(sculpt, width, thick, tone, flow, steps, v => AcrossDirection(front, v));

        static void Swath(
            Sculpt sculpt,
            float width,
            float thick,
            int tone,
            Flow flow,
            float[] steps,
            Func<float, Vector3> direction
        )
        {
            var controls = new List<Vector3>();
            for (int i = 0; i + 1 < steps.Length; i += 2) controls.Add(new Vector3(steps[i], steps[i + 1], 0f));
            var directions = new List<Vector3>();
            var lifts = new List<float>();
            foreach (Vector3 step in Spline(controls, 3))
            {
                directions.Add(direction(step.x));
                lifts.Add(step.y);
            }
            Along(sculpt, directions, lifts, width, thick, tone, flow);
        }

        static void Sweep(
            Sculpt sculpt,
            float width,
            float thick,
            int tone,
            Flow flow,
            float yaw0,
            float elevation0,
            float yaw1,
            float elevation1,
            float lift0,
            float liftMiddle,
            float lift1
        )
        {
            Vector3 from = Compass(yaw0, elevation0);
            Vector3 to = Compass(yaw1, elevation1);
            var directions = new List<Vector3>();
            var lifts = new List<float>();
            for (int i = 0; i <= 6; i++)
            {
                float t = i / 6f;
                directions.Add(Vector3.Slerp(from, to, t).normalized);
                lifts.Add(t < 0.5f ? Mathf.Lerp(lift0, liftMiddle, CharacterBody.Smooth(0f, 1f, t * 2f)) : Mathf.Lerp(liftMiddle, lift1, CharacterBody.Smooth(0f, 1f, t * 2f - 1f)));
            }
            Along(sculpt, directions, lifts, width, thick, tone, flow);
        }

        static void Tuft(
            Sculpt sculpt,
            float yaw,
            float elevation,
            float length,
            float width,
            float thick,
            float heading,
            float stand,
            int tone,
            Flow flow
        )
        {
            Surface(yaw, elevation, out Vector3 point, out Vector3 normal);
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, normal);
            if (up.sqrMagnitude < 0.01f) up = Vector3.ProjectOnPlane(Vector3.back, normal);
            Vector3 lean = Quaternion.AngleAxis(heading, normal) * up.normalized;
            var path = new[]
            {
                point + normal * 0.004f,
                point + (normal * stand + lean * 0.35f).normalized * (length * 0.36f),
                point + (normal * stand + lean * 0.75f).normalized * (length * 0.7f),
                point + (normal * stand * 0.9f + lean).normalized * length
            };
            Clump(sculpt, path, new[] { normal, normal, normal, normal }, width, thick, tone, flow);
        }

        static void Spike(
            Sculpt sculpt,
            float yaw,
            float elevation,
            float length,
            float width,
            float thick,
            float heading,
            float stand,
            int tone
        )
        {
            Surface(yaw, elevation, out Vector3 point, out Vector3 normal);
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, normal);
            if (up.sqrMagnitude < 0.01f) up = Vector3.ProjectOnPlane(Vector3.back, normal);
            Vector3 lean = Quaternion.AngleAxis(heading, normal) * up.normalized;
            Vector3 direction = (normal * stand + lean).normalized;
            Vector3 curve = lean * length * 0.12f;
            var path = new[] { point - normal * 0.01f, point + direction * length * 0.3f - curve * 0.7f, point + direction * length * 0.65f - curve * 0.6f, point + direction * length };
            Vector3 facing = Vector3.ProjectOnPlane(normal, direction).normalized;
            Clump(sculpt, path, new[] { facing, facing, facing, facing }, width, thick, tone, plain.Shape(1f, 0.12f, 0.03f));
        }

        static void Fin(
            Sculpt sculpt,
            float angle,
            float height,
            float width,
            float thick,
            float lean,
            int tone,
            Flow flow
        )
        {
            Surface(OverDirection(0f, angle), out Vector3 point, out Vector3 normal);
            Vector3 target = angle < 92f ? Vector3.up : new Vector3(0f, 0.55f, -1f).normalized;
            normal = Vector3.Slerp(normal, target, angle < 92f ? 0.62f : 0.3f).normalized;
            Vector3 back = -Vector3.Cross(Vector3.right, normal);
            var path = new[]
            {
                point - normal * 0.006f,
                point + normal * height * 0.34f + back * height * lean * 0.1f,
                point + normal * height * 0.7f + back * height * lean * 0.42f,
                point + normal * height + back * height * lean
            };
            Clump(sculpt, path, new[] { Vector3.right, Vector3.right, Vector3.right, Vector3.right }, width, thick, tone, flow);
        }

        static ShellSpec Thin(float front = 1.737f, float temple = 1.712f, float side = 1.642f, float back = 1.54f, float depth = 0.011f)
        {
            return Cap(front, temple, side, back, (theta, v) => depth + 0.004f * Rise(0f, 0.4f, v) + 0.0055f * Ridge(theta, 26f, 0f) * (1f - Rise(0.55f, 0.95f, v)), 0.004f, 26f);
        }

        static void Sideburns(Sculpt sculpt, float low, float width = 0.046f)
        {
            for (int k = -1; k <= 1; k += 2) Lock(sculpt, width * 1.3f, 0.02f, 2, broad.Shape(1f, 0.3f, 0.5f), k * 79f, 14f, 0.006f, k * 76f, 3f, 0.009f, k * 74.5f, low, 0.004f);
        }

        static void Shape(Sculpt sculpt, int style, bool underHat)
        {
            switch (style)
            {
                case 1:
                    HeadShell.Build(sculpt, Cap(1.739f, 1.714f, 1.64f, 1.535f, (theta, v) => Mathf.Lerp(0.009f, 0.023f, Rise(0f, 0.5f, v)) + 0.0095f * Ridge(theta, 22f, 0f) * (1f - Rise(0.6f, 0.95f, v)), 0.007f, 22f));
                    for (int i = -3; i <= 3; i++) Lock(sculpt, 0.07f, 0.03f, i % 2 == 0 ? 2 : 3, plain, i * 12f - 7f, 56f, 0.018f, i * 12.5f - 1f, 42f, 0.03f, i * 13f + 5f, 28f - Mathf.Abs(i) * 1.6f, 0.013f);
                    Tuft(sculpt, 170f, 70f, 0.085f, 0.06f, 0.026f, 160f, 0.55f, 3, plain);
                    Tuft(sculpt, 205f, 62f, 0.08f, 0.055f, 0.026f, 200f, 0.5f, 2, plain);
                    Tuft(sculpt, 130f, 64f, 0.08f, 0.055f, 0.026f, 130f, 0.45f, 2, plain);
                    Sideburns(sculpt, -8f);
                    return;
                case 2:
                    if (underHat) return;
                    Over(sculpt, 0.075f, 0.034f, 1, broad, 0f, 27f, 0.004f, 70f, 0.012f, 130f, 0.012f, 196f, 0.004f);
                    for (int i = 0; i < 9; i++)
                    {
                        float t = i / 8f;
                        Fin(sculpt, Mathf.Lerp(31f, 188f, t), 0.052f + 0.062f * Mathf.Sin(t * Mathf.PI), 0.082f, 0.05f, 0.5f, i % 2 == 0 ? 2 : 3, plain.Shape(0.95f, 0.2f, 0.08f));
                    }
                    return;
                case 3:
                    Straight(sculpt, 1.34f, 1.44f, 0.18f);
                    return;
                case 4:
                    HeadShell.Build(sculpt, Thin(1.742f, 1.716f, 1.646f, 1.56f));
                    PulledTo(sculpt, 180f, 21f, 15, 0.02f, 0.024f);
                    Ponytail(sculpt);
                    return;
                case 5:
                    HeadShell.Build(sculpt, underHat ? Puff(1.735f, 1.705f, 1.625f, 1.505f, 0.066f, 0.02f, 0.022f) : Puff(1.735f, 1.705f, 1.635f, 1.52f, 0.02f, 0.104f, 0.026f));
                    return;
                case 6:
                    return;
                case 7:
                    HeadShell.Build(sculpt, Thin(1.737f, 1.712f, 1.64f, 1.535f, 0.01f));
                    for (int i = -3; i <= 3; i++)
                    {
                        float side = i * 11.5f;
                        float fade = 1f - Mathf.Abs(i) * 0.09f;
                        Over(sculpt, 0.082f, 0.056f, i % 2 == 0 ? 2 : 3, swept, side, 24f, 0.008f, 31f, 0.062f * fade, 47f, 0.104f * fade, 74f, 0.092f * fade, 104f, 0.05f, 140f, 0.018f);
                    }
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Over(sculpt, 0.07f, 0.034f, 1, swept, k * 47f, 22f, 0.008f, 48f, 0.034f, 88f, 0.034f, 140f, 0.016f);
                        Over(sculpt, 0.066f, 0.026f, 1, swept, k * 58f, 18f, 0.008f, 52f, 0.022f, 96f, 0.022f, 150f, 0.012f);
                    }
                    Sideburns(sculpt, -8f);
                    return;
                case 8:
                    var bowl = Cap(1.673f, 1.667f, 1.606f, 1.548f, (theta, v) => Mathf.Lerp(0.026f, 0.039f, Rise(0f, 0.16f, v)) - 0.008f * Rise(0.6f, 1f, v) + 0.0035f * Ridge(theta, 34f, 0f) * (1f - Rise(0.6f, 0.95f, v)), 0.003f, 34f);
                    bowl.columns = 68;
                    HeadShell.Build(sculpt, bowl);
                    return;
                case 9:
                    Bob(sculpt);
                    return;
                case 10:
                    HeadShell.Build(sculpt, Cap(1.739f, 1.714f, 1.636f, 1.53f, (theta, v) => 0.013f + 0.012f * Rise(0f, 0.5f, v) + 0.01f * Ridge(theta, 22f, 0f) * (1f - Rise(0.55f, 0.95f, v)), 0.01f, 22f));
                    for (int i = 0; i < 30; i++)
                    {
                        float yaw = i * 137.5f;
                        float elevation = Mathf.Lerp(20f, 84f, Mathf.Sqrt(Noise(i * 7 + 3)));
                        if (Mathf.Abs(Mathf.DeltaAngle(0f, yaw)) < 68f) elevation = Mathf.Max(elevation, 40f);
                        Tuft(sculpt, yaw, elevation, Noise(i * 7 + 4, 0.095f, 0.145f), Noise(i * 7 + 5, 0.058f, 0.08f), 0.04f, Noise(i * 7 + 6, 70f, 300f), Noise(i * 7 + 8, 0.45f, 0.95f), 1 + i % 3, plain);
                    }
                    for (int i = -2; i <= 2; i++) Lock(sculpt, 0.066f, 0.03f, i % 2 == 0 ? 3 : 2, plain, i * 17f + 8f, 58f, 0.02f, i * 17f - 2f, 40f, 0.036f, i * 18f - 9f, 21f + Noise(i + 50, -3f, 5f), 0.018f);
                    Sideburns(sculpt, -8f, 0.05f);
                    return;
                case 11:
                    Spiky(sculpt);
                    return;
                case 12:
                    HeadShell.Build(sculpt, Thin(1.742f, 1.716f, 1.646f, 1.55f));
                    PulledTo(sculpt, 180f, 84f, 18, 0.014f, 0.02f);
                    Tie(sculpt, new Vector3(0f, 1.874f, -0.026f), Vector3.up, 0.05f, 0.012f, CharacterLook.tie);
                    Bun(sculpt, new Vector3(0f, 1.934f, -0.03f), new Vector3(0f, 1f, -0.18f), 0.088f, 0.86f);
                    for (int k = -1; k <= 1; k += 2) Hang(sculpt, 0.022f, 0.012f, 2, plain.Shape(0.6f, 0.4f, 0.1f), new Vector3(k * 0.226f, 1.675f, 0.105f), new Vector3(k * 0.253f, 1.6f, 0.098f), new Vector3(k * 0.246f, 1.52f, 0.106f));
                    return;
                case 13:
                    HeadShell.Build(sculpt, Thin(1.745f, 1.716f, 1.646f, 1.55f));
                    for (int k = -1; k <= 1; k += 2)
                    {
                        HalfPulled(sculpt, k, 82f, 50f);
                        Surface(k * 80f, 51f, out Vector3 at, out Vector3 normal);
                        Tie(sculpt, at + normal * 0.018f, normal, 0.042f, 0.01f, CharacterLook.tie);
                        Bun(sculpt, at + normal * 0.07f, normal, 0.074f, 0.86f);
                    }
                    return;
                case 14:
                    HeadShell.Build(sculpt, Thin(1.745f, 1.716f, 1.646f, 1.55f));
                    for (int k = -1; k <= 1; k += 2)
                    {
                        HalfPulled(sculpt, k, 106f, 16f);
                        Surface(k * 106f, 16f, out Vector3 at, out Vector3 normal);
                        Vector3 knot = at + normal * 0.022f;
                        Tie(sculpt, knot, normal + Vector3.down * 0.25f, 0.034f, 0.013f, CharacterLook.tie);
                        for (int i = 0; i < 5; i++)
                        {
                            float turn = i * 72f * Mathf.Deg2Rad;
                            var spread = new Vector3(Mathf.Cos(turn) * 0.022f * k, 0f, Mathf.Sin(turn) * 0.03f);
                            Hang(sculpt, 0.066f, 0.05f, 1 + i % 3, broad.Shape(0.5f, 0.42f, 0.1f), knot + normal * 0.004f + spread * 0.3f, knot + new Vector3(k * 0.05f, 0.012f, -0.01f) + spread, knot + new Vector3(k * 0.082f, -0.09f, -0.012f) + spread * 1.35f, knot + new Vector3(k * 0.066f, -0.205f - 0.012f * (i % 2), 0f) + spread * 0.9f);
                        }
                    }
                    return;
                case 15:
                    HeadShell.Build(sculpt, Thin(1.742f, 1.716f, 1.646f, 1.545f));
                    PulledTo(sculpt, 180f, -4f, 15, 0.02f, 0.026f);
                    var spine = new[] { new Vector3(0f, 1.585f, -0.25f), new Vector3(0f, 1.49f, -0.272f), new Vector3(0f, 1.36f, -0.262f), new Vector3(0f, 1.22f, -0.232f), new Vector3(0f, 1.1f, -0.226f) };
                    Braid(sculpt, spine, 0.052f, 0.034f, 0.25f, 0.86f, Tail);
                    BraidEnd(sculpt, spine[4], new Vector3(0f, -0.09f, 0.004f), 0.03f, Tail);
                    return;
                case 16:
                    HeadShell.Build(sculpt, Thin(1.745f, 1.716f, 1.646f, 1.545f));
                    for (int k = -1; k <= 1; k += 2)
                    {
                        HalfPulled(sculpt, k, 112f, -8f);
                        var braid = new[] { new Vector3(k * 0.246f, 1.565f, -0.075f), new Vector3(k * 0.262f, 1.485f, -0.01f), new Vector3(k * 0.232f, 1.405f, 0.09f), new Vector3(k * 0.178f, 1.315f, 0.176f), new Vector3(k * 0.158f, 1.2f, 0.206f), new Vector3(k * 0.152f, 1.09f, 0.21f) };
                        Braid(sculpt, braid, 0.041f, 0.029f, 0.2f, 0.86f, Front);
                        BraidEnd(sculpt, braid[5], new Vector3(0f, -0.078f, 0f), 0.026f, Front);
                    }
                    return;
                case 17:
                    Dreads(sculpt);
                    return;
                case 18:
                    Cornrows(sculpt);
                    return;
                case 19:
                    HeadShell.Build(sculpt, Cap(1.735f, 1.708f, 1.636f, 1.53f, (theta, v) => 0.026f, 0f));
                    CurlCrown(sculpt, 142, 0.052f, 0.022f);
                    return;
                case 20:
                    HeadShell.Build(sculpt, Cap(1.735f, 1.708f, 1.636f, 1.5f, (theta, v) => 0.026f, 0f));
                    CurlCrown(sculpt, 122, 0.054f, 0.024f, 12f);
                    for (int i = 0; i < 11; i++)
                    {
                        float yaw = Mathf.Lerp(62f, 298f, i / 10f);
                        Vector3 at = Compass(yaw, 0f);
                        int drops = Mathf.Abs(yaw - 180f) < 60f ? 6 : 5;
                        for (int j = 0; j < drops; j++)
                        {
                            float t = j / (drops - 1f);
                            float y = Mathf.Lerp(1.63f, i % 2 == 0 ? 1.355f : 1.385f, t);
                            float reach = Mathf.Lerp(0.272f, 0.262f, t) + (j % 2 == 0 ? 0.012f : -0.004f);
                            var p = new Vector3(at.x * reach * 1.02f, y, at.z * reach * 0.96f - 0.006f);
                            Curl(sculpt, p, Mathf.Lerp(0.05f, 0.036f, t), 1 + (i + j) % 3, Mathf.Lerp(0.3f, 1f, t), i * 31 + j * 7);
                        }
                    }
                    return;
                case 21:
                    SideWave(sculpt);
                    return;
                case 22:
                    for (int i = 0; i < 9; i++)
                    {
                        float front = Mathf.Lerp(48f, -50f, i / 8f);
                        float reach = Mathf.Lerp(-74f, -50f, i / 8f);
                        float volume = Mathf.Lerp(1f, 0.55f, i / 8f);
                        Across(sculpt, 0.082f, 0.046f * volume, 1 + i % 3, swept, front, 34f, 0.006f, 20f, 0.05f * volume, -8f, 0.066f * volume, -38f, 0.054f * volume, reach, 0.026f * volume);
                    }
                    for (int i = 0; i < 3; i++) Lock(sculpt, 0.07f, 0.036f, 3 - i, plain, 26f - i * 12f, 44f, 0.034f, -4f - i * 12f, 36f, 0.052f, -30f - i * 12f, 24f - i * 5f, 0.036f, -46f - i * 11f, 8f - i * 6f, 0.022f);
                    return;
                case 23:
                    HeadShell.Build(sculpt, Thin(1.74f, 1.714f, 1.636f, 1.53f, 0.012f));
                    for (int i = 0; i < 9; i++)
                    {
                        float front = Mathf.Lerp(46f, -60f, i / 8f);
                        Across(sculpt, 0.068f, 0.028f, i % 2 == 0 ? 2 : 3, swept, front, 37f, 0.005f, 24f, 0.03f, -4f, 0.034f, -36f, 0.026f, -60f, 0.012f);
                        Across(sculpt, 0.066f, 0.02f, 1 + i % 2, swept, front, 39f, 0.005f, 52f, 0.018f, 70f, 0.012f);
                    }
                    Sideburns(sculpt, -9f);
                    return;
                case 24:
                    HeadShell.Build(sculpt, Thin(1.742f, 1.716f, 1.642f, 1.53f, 0.01f));
                    for (int i = -4; i <= 4; i++)
                    {
                        float side = i * 13.5f;
                        float volume = 1f - Mathf.Abs(i) * 0.12f;
                        Over(sculpt, 0.076f, 0.034f, (i & 1) == 0 ? 2 : 3, swept, side, 27f - Mathf.Abs(i) * 2.4f, 0.005f, 42f, 0.036f * volume, 80f, 0.034f * volume, 130f, 0.024f, 176f, 0.018f, 204f, 0.012f);
                    }
                    for (int k = -1; k <= 1; k += 2) Lock(sculpt, 0.07f, 0.026f, 1, swept, k * 70f, 12f, 0.006f, k * 100f, 12f, 0.018f, k * 135f, 2f, 0.018f, k * 164f, -14f, 0.012f);
                    return;
                case 25:
                    HeadShell.Build(sculpt, Cap(1.739f, 1.714f, 1.64f, 1.53f, (theta, v) => 0.012f + 0.012f * Rise(0f, 0.5f, v) + 0.009f * Ridge(theta, 22f, 0f) * (1f - Rise(0.55f, 0.95f, v)), 0.008f, 22f));
                    for (int i = 0; i < 14; i++) Tuft(sculpt, i * 137.5f, i < 5 ? 80f : 60f, 0.105f, 0.068f, 0.038f, 180f + Noise(i + 90, -36f, 36f), 1.35f, 1 + i % 3, plain);
                    for (int i = -2; i <= 2; i++) Lock(sculpt, 0.064f, 0.028f, i % 2 == 0 ? 3 : 2, plain, i * 15f, 56f, 0.02f, i * 16f, 42f, 0.036f, i * 17f + 3f, 27f, 0.014f);
                    for (int i = -4; i <= 4; i++)
                    {
                        float x = i * 0.052f;
                        float z = -0.232f + Mathf.Abs(i) * 0.011f;
                        float end = 1.315f + Mathf.Abs(i) * 0.012f;
                        Hang(sculpt, 0.076f, 0.034f, 1 + (i + 4) % 3, broad.Shape(0.6f, 0.4f, 0.1f), new Vector3(x * 0.92f, 1.655f, z), new Vector3(x, 1.55f, z - 0.03f), new Vector3(x * 1.05f, 1.42f, z - 0.026f), new Vector3(x * 1.16f, end, z - 0.05f));
                    }
                    Sideburns(sculpt, -9f, 0.05f);
                    return;
                case 26:
                    if (underHat) return;
                    Over(sculpt, 0.082f, 0.036f, 1, broad, 0f, 27f, 0.004f, 70f, 0.012f, 130f, 0.012f, 200f, 0.004f);
                    for (int i = 0; i < 8; i++)
                    {
                        float t = i / 7f;
                        float height = 0.13f + 0.115f * Mathf.Sin(Mathf.Clamp01(t * 0.9f + 0.12f) * Mathf.PI);
                        Fin(sculpt, Mathf.Lerp(32f, 192f, t), height, 0.094f, 0.066f, 0.14f, i % 2 == 0 ? 2 : 3, plain.Shape(0.95f, 0.14f, 0.05f));
                    }
                    return;
                case 27:
                    HeadShell.Build(sculpt, Cap(1.737f, 1.708f, 1.62f, 1.51f, (theta, v) => Mathf.Lerp(0.014f, 0.03f, Rise(0f, 0.5f, v)) + 0.004f * Ridge(theta, 26f, 0f) * (1f - Rise(0.6f, 0.95f, v)), 0.01f, 26f));
                    for (int i = 0; i < 6; i++)
                    {
                        float t = i / 5f;
                        Lock(sculpt, 0.086f, 0.032f, 1 + i % 3, broad.Shape(0.55f, 0.55f, 0.14f), 36f - t * 6f, 60f + t * 9f, 0.018f + t * 0.03f, 14f - t * 16f, 47f, 0.03f + t * 0.034f, -5f - t * 20f, 24f + (1f - t) * 6f, 0.032f + t * 0.036f, -11f - t * 24f, Mathf.Lerp(12f, -8f, t), 0.028f + t * 0.032f, -15f - t * 25f, Mathf.Lerp(3f, -24f, t), 0.02f + t * 0.026f);
                    }
                    Hang(sculpt, 0.052f, 0.026f, 2, broad, new Vector3(-0.215f, 1.69f, 0.13f), new Vector3(-0.252f, 1.6f, 0.13f), new Vector3(-0.244f, 1.5f, 0.142f), new Vector3(-0.225f, 1.445f, 0.155f));
                    Hang(sculpt, 0.042f, 0.022f, 1, broad, new Vector3(0.226f, 1.69f, 0.1f), new Vector3(0.258f, 1.6f, 0.1f), new Vector3(0.25f, 1.52f, 0.112f));
                    for (int i = -4; i <= 4; i++) Lock(sculpt, 0.062f, 0.026f, 1 + (i + 4) % 3, plain, 180f + i * 15f, 6f, 0.02f, 180f + i * 15f, -10f, 0.028f, 180f + i * 16.5f, -27f, 0.03f);
                    return;
                case 28:
                    Shag(sculpt);
                    return;
                case 29:
                    Balding(sculpt);
                    return;
                case 30:
                    HeadShell.Build(sculpt, Thin(1.742f, 1.716f, 1.646f, 1.52f));
                    for (int i = 0; i < 13; i++)
                    {
                        float yaw = Mathf.Lerp(-84f, 84f, i / 12f);
                        Sweep(sculpt, 0.074f, 0.024f, 1 + i % 3, swept, yaw, Mathf.Lerp(28f, 6f, Mathf.Abs(yaw) / 84f), 180f, 46f, 0.007f, 0.02f, 0.02f);
                    }
                    for (int i = -4; i <= 4; i++)
                    {
                        float x = i * 0.05f;
                        float z = -0.226f + Mathf.Abs(i) * 0.013f;
                        Hang(sculpt, 0.074f, 0.03f, 1 + (i + 4) % 3, broad, new Vector3(x * 0.9f, 1.7f, z + 0.012f), new Vector3(x, 1.58f, z - 0.014f), new Vector3(x * 1.02f, 1.47f, z - 0.018f), new Vector3(x * 0.96f, 1.375f + Mathf.Abs(i) * 0.008f, z - 0.012f));
                    }
                    Surface(180f, 47f, out Vector3 knotAt, out Vector3 knotNormal);
                    Tie(sculpt, knotAt + knotNormal * 0.024f, knotNormal, 0.032f, 0.012f, CharacterLook.leather);
                    Bun(sculpt, knotAt + knotNormal * 0.066f, knotNormal, 0.056f, 0.8f);
                    for (int k = -1; k <= 1; k += 2) Hang(sculpt, 0.03f, 0.016f, 2, plain.Shape(0.6f, 0.4f, 0.1f), new Vector3(k * 0.2f, 1.7f, 0.135f), new Vector3(k * 0.247f, 1.61f, 0.14f), new Vector3(k * 0.238f, 1.5f, 0.152f));
                    return;
                case 31:
                    HeadShell.Build(sculpt, Thin(1.74f, 1.714f, 1.642f, 1.535f, 0.012f));
                    PulledTo(sculpt, 0f, 87f, 16, 0.016f, 0.02f);
                    var stem = new Vector3(0f, 1.876f, -0.012f);
                    Tie(sculpt, stem, Vector3.up, 0.034f, 0.016f, CharacterLook.tie);
                    for (int i = 0; i < 9; i++)
                    {
                        float turn = (i * 40f + 12f) * Mathf.Deg2Rad;
                        var out2 = new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn));
                        float reach = i % 2 == 0 ? 0.135f : 0.108f;
                        Vector3[] arch = { stem, stem + Vector3.up * 0.062f + out2 * 0.014f, stem + Vector3.up * 0.112f + out2 * reach * 0.5f, stem + Vector3.up * 0.082f + out2 * reach, stem + Vector3.up * (i % 2 == 0 ? 0.018f : 0.036f) + out2 * reach * 1.22f };
                        List<Vector3> path = Spline(arch, 3);
                        var normals = new List<Vector3>();
                        for (int j = 0; j < path.Count; j++) normals.Add(Vector3.Slerp(out2, Vector3.up, Mathf.Clamp01(j / 6f)).normalized);
                        Clump(sculpt, path, normals, 0.052f, 0.022f, 1 + i % 3, plain.Shape(0.4f, 0.5f, 0.1f));
                    }
                    return;
            }
        }

        static void PulledTo(Sculpt sculpt, float yaw, float elevation, int count, float lift, float thick)
        {
            for (int i = 0; i < count; i++)
            {
                float from = i * 360f / count;
                float angle = Mathf.Abs(Mathf.DeltaAngle(0f, from));
                float line = angle < 48f ? Mathf.Lerp(29f, 20f, angle / 48f) : angle < 90f ? Mathf.Lerp(20f, 5f, (angle - 48f) / 42f) : Mathf.Lerp(5f, -18f, (angle - 90f) / 90f);
                if (Mathf.Abs(Mathf.DeltaAngle(from, yaw)) < 26f && elevation < 40f) line = -16f;
                Sweep(sculpt, 0.094f, thick, i % 2 == 0 ? 2 : 1 + i % 4, swept, from, line, yaw, elevation, 0.005f, lift, lift);
            }
        }

        static void HalfPulled(Sculpt sculpt, float k, float yaw, float elevation)
        {
            float[] starts = { 9f, 35f, 26f, 31f, 44f, 25f, 62f, 18f, 5f, 62f, 5f, 92f, 5f, 122f, 5f, 152f, 5f, 182f, 150f, -15f, 128f, -9f };
            for (int i = 0; i + 1 < starts.Length; i += 2)
            {
                bool top = starts[i] < 6f;
                float from = top && starts[i + 1] > 90f ? 180f - starts[i] : starts[i];
                float height = top && starts[i + 1] > 90f ? 180f - starts[i + 1] : starts[i + 1];
                if (elevation < 0f && starts[i] > 100f && starts[i] < 140f) continue;
                Sweep(sculpt, 0.088f, 0.024f, i % 4 == 0 ? 2 : i % 3 == 0 ? 3 : 1, swept.Shape(0.5f, 0.35f, 0.3f), k * from, height, k * yaw, elevation, 0.006f, 0.018f, 0.02f);
            }
        }

        static void Ponytail(Sculpt sculpt)
        {
            Vector3 origin = CharacterBody.JointPosition(CharacterBody.ponytail);
            Tie(sculpt, origin + new Vector3(0f, -0.004f, -0.026f), new Vector3(0f, -0.3f, -1f), 0.036f, 0.012f, CharacterLook.tie, Tail);
            for (int i = 0; i < 6; i++)
            {
                float turn = i * 60f * Mathf.Deg2Rad;
                var spread = new Vector3(Mathf.Cos(turn) * 0.034f, 0f, Mathf.Sin(turn) * 0.024f);
                int from = sculpt.vertexCount;
                Hang(sculpt, 0.064f, 0.046f, 1 + i % 3, broad.Shape(0.5f, 0.45f, 0.1f).Tips(0.3f, 1f), origin + new Vector3(0f, 0f, -0.018f) + spread * 0.3f, origin + new Vector3(0f, -0.022f, -0.066f) + spread * 0.8f, origin + new Vector3(0f, -0.105f, -0.092f) + spread * 1.15f, origin + new Vector3(0f, -0.215f, -0.09f) + spread, origin + new Vector3(0f, -0.315f - (i % 2) * 0.02f, -0.066f) + spread * 0.55f);
                Weigh(sculpt, from, Tail);
            }
        }

        static void BraidEnd(Sculpt sculpt, Vector3 at, Vector3 drop, float radius, Func<Vector3, Influence> influence)
        {
            Tie(sculpt, at + drop * 0.05f, drop, radius * 0.8f, 0.011f, CharacterLook.tie, influence);
            int from = sculpt.vertexCount;
            for (int i = 0; i < 3; i++)
            {
                float turn = i * 120f * Mathf.Deg2Rad;
                var spread = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * radius * 0.4f;
                Hang(sculpt, radius * 1.5f, radius * 1.1f, 1 + i, plain.Tips(0.9f, 1f), at + drop * 0.12f + spread * 0.3f, at + drop * 0.55f + spread * 1.2f, at + drop + spread * 0.5f);
            }
            Weigh(sculpt, from, influence);
        }

        static ShellSpec Puff(
            float front,
            float temple,
            float side,
            float back,
            float low,
            float high,
            float bumps
        )
        {
            const int cells = 120;
            var centers = new Vector3[cells];
            for (int i = 0; i < cells; i++)
            {
                float height = 1f - (i + 0.5f) * 2f / cells;
                float ring = Mathf.Sqrt(Mathf.Max(0f, 1f - height * height));
                float turn = i * 137.508f * Mathf.Deg2Rad;
                centers[i] = new Vector3(Mathf.Sin(turn) * ring, height, Mathf.Cos(turn) * ring);
            }
            return new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, front, temple, side, back),
                thickness = (theta, v) =>
                {
                    float y = Mathf.Lerp(HeadShell.Around(theta, front, temple, side, back), CharacterBody.crownPole.y - 0.002f, Mathf.Sin(v * Mathf.PI * 0.5f));
                    Vector3 direction = (CharacterBody.HeadSurface(theta, y) - middle).normalized;
                    float nearest = 4f;
                    for (int i = 0; i < cells; i++) nearest = Mathf.Min(nearest, (centers[i] - direction).sqrMagnitude);
                    float dome = Mathf.Sqrt(Mathf.Max(0f, 1f - nearest / 0.034f));
                    return low + high * Rise(0f, 0.6f, v) + bumps * dome * Rise(0f, 0.12f, v);
                },
                slot = CharacterLook.strand,
                rimSlot = CharacterLook.strandShade,
                columns = 66,
                rows = 20
            };
        }

        static ShellSpec Wedge(float from, float to, float teeth, Func<float, float> bottom, Func<float, float, float> thickness)
        {
            float span = to - from;
            return new ShellSpec
            {
                thetaFrom = from * Mathf.Deg2Rad,
                thetaTo = to * Mathf.Deg2Rad,
                columns = Mathf.RoundToInt(teeth * span / 360f) * 2,
                rows = 11,
                bottom = bottom,
                thickness = thickness,
                slotAt = (theta, v) => ClumpTone(theta, teeth, v),
                slot = CharacterLook.strand,
                rimSlot = CharacterLook.strandShade,
                influenceAt = HairInfluence
            };
        }

        static ShellSpec Drape(ShellSpec spec, float flare)
        {
            spec.curtain = 1.5f;
            spec.flare = flare;
            spec.lining = true;
            spec.rows = 15;
            return spec;
        }

        static void Straight(Sculpt sculpt, float backLength, float sideLength, float flare)
        {
            HeadShell.Build(sculpt, Wedge(-97.5f, 97.5f, 24f, theta => HeadShell.Around(theta, 1.745f, 1.708f, 1.638f, 1.36f), (theta, v) => Mathf.Lerp(0.01f, 0.026f, Rise(0f, 0.4f, v)) + 0.009f * Ridge(theta, 24f, 0f) * (1f - Rise(0.7f, 0.95f, v))));
            HeadShell.Build(sculpt, Drape(Wedge(90f, 270f, 26f, theta => Mathf.Lerp(sideLength, backLength, CharacterBody.Smooth(96f, 150f, Angle(theta))) - 0.016f * (Ridge(theta, 26f, 0f) - 0.5f), (theta, v) => Mathf.Lerp(0.011f, 0.03f, Rise(0f, 0.4f, v)) + 0.0125f * Ridge(theta, 26f, 0f) * (1f - Rise(0.75f, 0.97f, v))), flare));
            for (int k = -1; k <= 1; k += 2)
            {
                Lock(sculpt, 0.1f, 0.034f, 2, swept, k * 3f, 74f, 0.022f, k * 16f, 52f, 0.032f, k * 36f, 34f, 0.034f, k * 56f, 14f, 0.026f);
                Lock(sculpt, 0.09f, 0.03f, 3, swept, k * 4f, 60f, 0.024f, k * 20f, 42f, 0.032f, k * 42f, 23f, 0.028f, k * 58f, 8f, 0.02f);
                Hang(sculpt, 0.06f, 0.028f, 2, broad, new Vector3(k * 0.214f, 1.705f, 0.118f), new Vector3(k * 0.258f, 1.6f, 0.098f), new Vector3(k * 0.262f, 1.48f, 0.082f), new Vector3(k * 0.254f, sideLength - 0.01f, 0.076f));
                Hang(sculpt, 0.066f, 0.028f, 1, broad, new Vector3(k * 0.234f, 1.68f, 0.05f), new Vector3(k * 0.274f, 1.58f, 0.026f), new Vector3(k * 0.276f, 1.47f, 0.016f), new Vector3(k * 0.268f, sideLength - 0.02f, 0.012f));
            }
        }

        static void Bob(Sculpt sculpt)
        {
            HeadShell.Build(sculpt, Wedge(-60f, 60f, 36f, theta => 1.684f - 0.006f * (Ridge(theta, 36f, 0f) - 0.5f), (theta, v) => Mathf.Lerp(0.016f, 0.031f, Rise(0f, 0.2f, v)) + 0.005f * Ridge(theta, 36f, 0f) * (1f - Rise(0.7f, 0.97f, v))));
            HeadShell.Build(sculpt, Drape(Wedge(50f, 310f, 36f, theta => Mathf.Lerp(1.442f, 1.468f, CharacterBody.Smooth(100f, 170f, Angle(theta))) - 0.006f * (Ridge(theta, 36f, 0f) - 0.5f), (theta, v) => Mathf.Lerp(0.018f, 0.04f, Rise(0f, 0.22f, v)) - 0.004f * Rise(0.6f, 1f, v) + 0.0062f * Ridge(theta, 36f, 0f) * (1f - Rise(0.7f, 0.97f, v))), -0.2f));
        }

        static void Spiky(Sculpt sculpt)
        {
            HeadShell.Build(sculpt, Cap(1.739f, 1.712f, 1.632f, 1.52f, (theta, v) => 0.015f + 0.014f * Rise(0f, 0.5f, v) + 0.011f * Ridge(theta, 20f, 0f) * (1f - Rise(0.55f, 0.95f, v)), 0.012f, 20f));
            float[] spikes =
            {
                0f, 82f, 0.2f, 180f, -40f, 70f, 0.19f, 200f, 42f, 68f, 0.19f, 160f, -88f, 52f, 0.18f, 205f, 90f, 50f, 0.18f, 155f, -128f, 40f, 0.2f, 190f, 130f, 38f, 0.2f, 170f, 180f, 56f, 0.21f, 180f,
                -160f, 26f, 0.19f, 184f, 158f, 24f, 0.19f, 176f, -100f, 24f, 0.14f, 176f, 102f, 22f, 0.14f, 184f, -150f, -4f, 0.14f, 180f, 180f, 0f, 0.15f, 180f, 150f, -4f, 0.14f, 180f, 180f, 82f, 0.2f, 180f
            };
            for (int i = 0; i + 3 < spikes.Length; i += 4)
            {
                float elevation = spikes[i + 1];
                float stand = elevation > 45f ? 1.25f : 0.95f;
                Spike(sculpt, spikes[i], elevation, spikes[i + 2] * 1.12f, 0.125f, 0.092f, spikes[i + 3], stand, 1 + i / 4 % 3);
            }
            float[] bangs = { -40f, 9f, -20f, 17f, 2f, 12f, 21f, 18f, 41f, 8f };
            for (int i = 0; i + 1 < bangs.Length; i += 2) Lock(sculpt, 0.088f, 0.044f, 1 + i / 2 % 3, plain.Shape(0.9f, 0.25f, 0.05f), bangs[i] * 0.7f, 62f, 0.022f, bangs[i] * 0.85f, 42f, 0.05f, bangs[i], bangs[i + 1] + 12f, 0.05f, bangs[i] * 1.12f, bangs[i + 1], 0.034f);
            for (int k = -1; k <= 1; k += 2) Lock(sculpt, 0.06f, 0.034f, 2, plain, k * 66f, 26f, 0.018f, k * 66f, 8f, 0.026f, k * 63f, -14f, 0.018f);
        }

        static void Dreads(Sculpt sculpt)
        {
            HeadShell.Build(sculpt, Cap(1.737f, 1.71f, 1.638f, 1.52f, (theta, v) => 0.018f + 0.008f * Ridge(theta, 20f, 0.3f), 0.004f, 20f));
            for (int i = 0; i < 26; i++)
            {
                float yaw = Mathf.Lerp(48f, 312f, i / 25f);
                float back = Mathf.Abs(yaw - 180f);
                Vector3 way = Compass(yaw, 0f);
                float length = Mathf.Lerp(1.36f, 1.44f, back / 132f) + Noise(i + 300, -0.016f, 0.016f);
                float reach = 0.272f + Noise(i + 340, -0.006f, 0.014f);
                float rootYaw = Mathf.Lerp(yaw, back > 100f ? yaw < 180f ? 12f : 348f : yaw, 0.6f);
                var points = new[]
                {
                    Scalp(rootYaw, i % 2 == 0 ? 66f : 50f, 0.022f),
                    Scalp(yaw, i % 2 == 0 ? 34f : 24f, 0.034f),
                    new Vector3(way.x * reach, 1.575f, way.z * reach * 0.94f),
                    new Vector3(way.x * reach * 1.03f, (1.575f + length) * 0.5f, way.z * reach * 0.96f),
                    new Vector3(way.x * reach * 0.99f, length, way.z * reach * 0.92f)
                };
                Rope(sculpt, points, 0.0205f, 0.0155f, 0.09f, 1 + i % 3, 0f, 1f);
                if (i % 5 == 2) Tie(sculpt, Vector3.Lerp(points[3], points[4], 0.62f), Vector3.up, 0.0165f, 0.009f, CharacterLook.jewel);
            }
            for (int i = 0; i < 6; i++)
            {
                float side = (i - 2.5f) * 15f;
                Over(sculpt, 0.042f, 0.036f, 1 + i % 3, broad.Shape(0.8f, 0.5f, 0.5f), side, 30f, 0.012f, 62f, 0.028f, 100f, 0.03f, 140f, 0.028f);
            }
        }

        static void Cornrows(Sculpt sculpt)
        {
            for (int i = -4; i <= 4; i++)
            {
                float side = i * 14.5f;
                int from = sculpt.vertexCount;
                var path = new List<Vector3>();
                var radii = new List<float>();
                float start = 28f - Mathf.Abs(i) * 2.2f;
                const int beads = 30;
                for (int j = 0; j <= beads; j++)
                {
                    float t = j / (float)beads;
                    Surface(OverDirection(side, Mathf.Lerp(start, 201f, t)), out Vector3 point, out Vector3 normal);
                    path.Add(point + normal * 0.0075f);
                    radii.Add((j % 2 == 0 ? 0.0185f : 0.0142f) * Mathf.Lerp(0.75f, 1f, Mathf.Clamp01(t * 6f)));
                }
                Vector3 last = path[beads];
                Shapes.Tube(sculpt, path, radii, 6, Influence.One(CharacterBody.head), Tone(i % 2 == 0 ? 2 : 1), true, true, Vector3.up);
                Dye(sculpt, from, Around(path[2]), p => Mathf.Clamp01((1.85f - p.y) / 0.6f) * (p.z < 0f ? 0.8f : 0.2f));
                var drop = new[] { last, last + new Vector3(0f, -0.05f, -0.022f), last + new Vector3(0f, -0.115f - Mathf.Abs(i) * 0.004f, -0.016f) };
                Rope(sculpt, drop, 0.0165f, 0.0125f, 0.12f, i % 2 == 0 ? 2 : 1, 0.8f, 1f);
                Tie(sculpt, drop[2] + Vector3.up * 0.012f, Vector3.up, 0.0125f, 0.007f, i % 2 == 0 ? CharacterLook.jewel : CharacterLook.tie);
            }
        }

        static void CurlCrown(Sculpt sculpt, int count, float radius, float lift, float floor = -90f)
        {
            for (int i = 0; i < count; i++)
            {
                float height = 1f - (i + 0.5f) * 2f / count;
                float elevation = Mathf.Asin(height) * Mathf.Rad2Deg;
                float yaw = i * 137.508f;
                float angle = Mathf.Abs(Mathf.DeltaAngle(0f, yaw));
                float line = angle < 48f ? 31f - angle * 0.12f : angle < 96f ? Mathf.Lerp(25f, 9f, (angle - 48f) / 48f) : Mathf.Lerp(9f, -14f, (angle - 96f) / 84f);
                if (elevation < Mathf.Max(line, floor)) continue;
                float size = radius * Noise(i + 500, 0.86f, 1.16f);
                Curl(sculpt, Scalp(yaw, elevation, lift + Noise(i + 540, -0.004f, 0.01f)), size, 1 + i % 3, elevation < line + 12f ? 0.8f : 0.3f, i * 11);
            }
            float[] fringe = { -30f, 27f, -12f, 24f, 8f, 26f, 27f, 23f };
            for (int i = 0; i + 1 < fringe.Length; i += 2) Curl(sculpt, Scalp(fringe[i], fringe[i + 1], 0.02f), radius * 0.74f, 2 + i / 2 % 2, 0.9f, 900 + i);
        }

        static void SideWave(Sculpt sculpt)
        {
            float Wave(float theta, float v) => 0.008f * Mathf.Sin(v * 24f + Mathf.Sin(theta * 3f) * 1.2f) * (1f - Rise(0.55f, 0.8f, v));
            HeadShell.Build(sculpt, Wedge(-97.5f, 97.5f, 24f, theta => HeadShell.Around(theta, 1.745f, 1.708f, 1.638f, 1.36f), (theta, v) => Mathf.Lerp(0.012f, 0.028f, Rise(0f, 0.4f, v)) + 0.006f * Ridge(theta, 24f, 0f) * (1f - Rise(0.7f, 0.95f, v))));
            ShellSpec back = Drape(Wedge(90f, 270f, 26f, theta => Mathf.Lerp(Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg) > 0f ? 1.43f : 1.36f, 1.33f, CharacterBody.Smooth(96f, 160f, Angle(theta))) + 0.012f * Mathf.Sin(Angle(theta) * 0.3f), (theta, v) => Mathf.Lerp(0.014f, 0.032f, Rise(0f, 0.4f, v)) + Wave(theta, v) + 0.007f * Ridge(theta, 26f, 0f) * (1f - Rise(0.75f, 0.97f, v))), 0.24f);
            back.rows = 22;
            HeadShell.Build(sculpt, back);
            Lock(sculpt, 0.125f, 0.05f, 2, swept, 30f, 62f, 0.014f, 14f, 52f, 0.046f, -14f, 42f, 0.052f, -40f, 27f, 0.044f, -58f, 8f, 0.034f);
            Lock(sculpt, 0.115f, 0.046f, 3, swept, 26f, 48f, 0.012f, 8f, 42f, 0.04f, -18f, 32f, 0.048f, -42f, 15f, 0.044f, -58f, -6f, 0.036f);
            for (int i = 0; i < 3; i++)
            {
                float x = -0.232f - i * 0.02f;
                float z = 0.142f - i * 0.052f;
                Hang(sculpt, 0.084f, 0.04f, 2 + (i + 1) % 2, broad.Shape(0.7f, 0.5f, 0.12f), new Vector3(x + 0.03f, 1.69f, z), new Vector3(x - 0.026f, 1.61f, z + 0.012f), new Vector3(x + 0.004f, 1.53f, z + 0.004f), new Vector3(x - 0.026f, 1.45f, z + 0.012f), new Vector3(x + 0.004f, 1.365f + i * 0.008f, z - 0.004f));
            }
            Lock(sculpt, 0.09f, 0.034f, 1, swept, 34f, 58f, 0.012f, 56f, 40f, 0.026f, 82f, 24f, 0.026f, 112f, 6f, 0.024f);
        }

        static void Shag(Sculpt sculpt)
        {
            HeadShell.Build(sculpt, Cap(1.739f, 1.71f, 1.62f, 1.49f, (theta, v) => 0.014f + 0.014f * Rise(0f, 0.5f, v) + 0.009f * Ridge(theta, 22f, 0f) * (1f - Rise(0.55f, 0.95f, v)), 0.01f, 22f));
            for (int i = 0; i < 13; i++)
            {
                float yaw = Mathf.Lerp(66f, 294f, i / 12f);
                Vector3 way = Compass(yaw, 0f);
                float drop = Mathf.Abs(yaw - 180f) < 62f ? 1.355f : 1.415f;
                Vector3 root = Scalp(yaw, 18f, 0.022f);
                Hang(sculpt, 0.08f, 0.032f, 1 + i % 2, broad.Shape(0.6f, 0.4f, 0.08f), root, new Vector3(way.x * 0.27f, 1.57f, way.z * 0.255f), new Vector3(way.x * 0.264f, 1.47f, way.z * 0.248f), new Vector3(way.x * 0.312f, drop, way.z * 0.292f));
            }
            for (int i = 0; i < 12; i++)
            {
                float yaw = Mathf.Lerp(58f, 302f, i / 11f);
                Vector3 way = Compass(yaw, 0f);
                Vector3 root = Scalp(yaw, 52f, 0.022f);
                Hang(sculpt, 0.084f, 0.034f, 2 + i % 2, broad.Shape(0.55f, 0.45f, 0.08f), root, Scalp(yaw, 26f, 0.042f), new Vector3(way.x * 0.292f, 1.59f, way.z * 0.272f), new Vector3(way.x * 0.336f, 1.515f + (i % 2) * 0.014f, way.z * 0.31f));
            }
            for (int k = -1; k <= 1; k += 2)
            {
                Lock(sculpt, 0.09f, 0.036f, 3, broad.Shape(0.5f, 0.5f, 0.1f), k * 4f, 70f, 0.02f, k * 13f, 48f, 0.042f, k * 29f, 25f, 0.042f, k * 46f, 6f, 0.03f, k * 57f, -6f, 0.034f);
                Lock(sculpt, 0.074f, 0.032f, 2, broad.Shape(0.5f, 0.5f, 0.1f), k * 3f, 60f, 0.018f, k * 8f, 42f, 0.036f, k * 20f, 24f, 0.034f, k * 30f, 13f, 0.02f);
                Over(sculpt, 0.09f, 0.032f, 2, swept, k * 14f, 66f, 0.022f, 98f, 0.036f, 134f, 0.034f, 162f, 0.028f);
            }
        }

        static void Balding(Sculpt sculpt)
        {
            HeadShell.Build(sculpt, new ShellSpec
            {
                thetaFrom = 1.18f,
                thetaTo = Mathf.PI * 2f - 1.18f,
                columns = 36,
                rows = 6,
                bottom = theta =>
                {
                    float a = Angle(theta);
                    float low = a < 88f ? Mathf.Lerp(1.578f, 1.632f, CharacterBody.Smooth(72f, 88f, a)) : a < 104f ? 1.632f : Mathf.Lerp(1.632f, 1.505f, CharacterBody.Smooth(104f, 140f, a));
                    return low + 0.005f * Ridge(theta, 26f, 0f);
                },
                top = theta => Mathf.Lerp(1.688f, 1.716f, CharacterBody.Smooth(80f, 130f, Angle(theta))) + 0.014f * Ridge(theta, 26f, 0f),
                thickness = (theta, v) => 0.005f + (0.004f + 0.022f * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI) + 0.008f * Ridge(theta, 26f, 0f) * Mathf.Sin(Mathf.Clamp01(v) * Mathf.PI)) * CharacterBody.Smooth(66f, 86f, Angle(theta)),
                slotAt = (theta, v) => ClumpTone(theta, 26f, v * 0.8f),
                slot = CharacterLook.strand,
                rimSlot = CharacterLook.strandShade
            });
            for (int i = 0; i < 5; i++) Across(sculpt, 0.018f, 0.007f, 1 + i % 2, broad.Shape(0.7f, 0.5f, 0.4f), 30f - i * 13f, 57f, 0.003f, 30f, 0.004f, 0f, 0.005f, -30f, 0.004f, -57f + i * 3f, 0.002f);
        }
    }
}
