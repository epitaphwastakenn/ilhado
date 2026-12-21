using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterHair
    {
        public const int styleCount = 6;

        public static float HatLine(float theta) => HeadShell.Around(theta, 1.716f, 1.7f, 1.668f, 1.632f);

        public static void Build(Sculpt sculpt, int style, bool underHat)
        {
            switch (style)
            {
                case 1:
                    Short(sculpt, underHat);
                    return;
                case 2:
                    Mohawk(sculpt, underHat);
                    return;
                case 3:
                    Long(sculpt, underHat);
                    return;
                case 4:
                    Ponytail(sculpt, underHat);
                    return;
                case 5:
                    Afro(sculpt, underHat);
                    return;
            }
        }

        static ShellSpec Cap(float front, float temple, float side, float back, bool underHat)
        {
            var spec = new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, front, temple, side, back),
                slot = CharacterLook.hair,
                rimSlot = CharacterLook.hairShade,
                columns = 44,
                rows = 12
            };
            if (underHat) spec.top = theta => HatLine(theta) + 0.035f;
            return spec;
        }

        static ShellSpec Thin(ShellSpec spec, bool underHat)
        {
            if (!underHat) return spec;
            System.Func<float, float, float> full = spec.thickness;
            spec.thickness = (theta, v) => Mathf.Min(full(theta, v), 0.013f);
            return spec;
        }

        static float Fringe(float theta, float v)
        {
            float a = Mathf.Abs(Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg));
            float wave = 0.5f + 0.5f * Mathf.Cos(theta * 9f);
            return (1f - CharacterBody.Smooth(20f, 48f, a)) * (1f - CharacterBody.Smooth(0.05f, 0.4f, v)) * (0.006f + 0.006f * wave);
        }

        static void Short(Sculpt sculpt, bool underHat)
        {
            ShellSpec spec = Cap(1.737f, 1.712f, 1.64f, 1.535f, underHat);
            spec.thickness = (theta, v) => Mathf.Lerp(0.011f, 0.028f, CharacterBody.Smooth(0f, 0.55f, v)) + Fringe(theta, v) + Tuft(theta, v);
            HeadShell.Build(sculpt, Thin(spec, underHat));
            if (!underHat) Sideburns(sculpt);
        }

        static float Tuft(float theta, float v)
        {
            float a = Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg);
            float near = Mathf.Exp(-((a - 25f) * (a - 25f)) / 260f) * Mathf.Exp(-((v - 0.55f) * (v - 0.55f)) / 0.02f);
            return near * 0.014f;
        }

        static void Sideburns(Sculpt sculpt)
        {
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                var spec = new ShellSpec
                {
                    thetaFrom = side > 0f ? 1.2f : -1.42f,
                    thetaTo = side > 0f ? 1.42f : -1.2f,
                    columns = 4,
                    rows = 4,
                    bottom = theta => 1.585f,
                    top = theta => 1.66f,
                    thickness = (theta, v) => Mathf.Lerp(0.006f, 0.011f, v),
                    slot = CharacterLook.hair,
                    rimSlot = CharacterLook.hairShade
                };
                HeadShell.Build(sculpt, spec);
            }
        }

        static void Mohawk(Sculpt sculpt, bool underHat)
        {
            var path = new List<Vector3>();
            var heights = new List<float>();
            var normals = new List<Vector3>();
            const int steps = 13;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float angle = Mathf.Lerp(-0.15f, 3.05f, t);
                float theta = angle < 1.45f ? 0f : Mathf.PI;
                float y = MeridianHeight(angle);
                Vector3 point = CharacterBody.HeadSurface(theta, y);
                Vector3 normal = CharacterBody.HeadNormal(theta, y);
                if (underHat && y > HatLine(theta) - 0.01f) continue;
                float spike = i % 2 == 0 ? 1f : 0.56f;
                float height = Mathf.Lerp(0.04f, 0.088f, Mathf.Sin(t * Mathf.PI)) * spike + 0.012f;
                path.Add(point + normal * (height * 0.42f - 0.006f));
                heights.Add(height * 0.5f);
                normals.Add(normal);
            }
            if (path.Count < 2) return;
            int[] previous = null;
            Influence head = Influence.One(CharacterBody.head);
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 forward = i + 1 < path.Count ? path[i + 1] - path[i] : path[i] - path[i - 1];
                var spec = new RingSpec(path[i], forward.normalized, 0.034f, heights[i], 2.4f);
                int[] ring = CharacterBody.Ring(sculpt, spec, 10, head, normals[i]);
                if (previous != null) ring = sculpt.Bridge(previous, ring, CharacterLook.hair);
                else sculpt.Cap(ring, path[0] - forward.normalized * 0.012f, head, CharacterLook.hair);
                previous = ring;
            }
            Vector3 end = path[path.Count - 1] + (path[path.Count - 1] - path[path.Count - 2]).normalized * 0.012f;
            sculpt.Cap(previous, end, head, CharacterLook.hair);
        }

        static float MeridianHeight(float angle)
        {
            float a = Mathf.Clamp(angle, -0.2f, 3.2f);
            if (a < 1.45f) return Mathf.Lerp(1.745f, CharacterBody.crownPole.y - 0.002f, CharacterBody.Smooth(-0.2f, 1.45f, a));
            return Mathf.Lerp(CharacterBody.crownPole.y - 0.002f, 1.575f, CharacterBody.Smooth(1.45f, 3.2f, a));
        }

        static void Long(Sculpt sculpt, bool underHat)
        {
            ShellSpec spec = Cap(1.735f, 1.708f, 1.638f, 1.36f, underHat);
            spec.bottom = theta =>
            {
                float a = Mathf.Abs(Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg));
                if (a < 96f) return HeadShell.Around(theta, 1.735f, 1.708f, 1.638f, 1.36f);
                return Mathf.Lerp(1.43f, 1.34f, CharacterBody.Smooth(96f, 150f, a)) + 0.01f * Mathf.Sin(a * 0.35f);
            };
            spec.curtain = 1.5f;
            spec.flare = 0.18f;
            spec.rows = 16;
            spec.thickness = (theta, v) => Mathf.Lerp(0.014f, 0.03f, CharacterBody.Smooth(0f, 0.6f, v)) + Fringe(theta, v) * 0.6f;
            HeadShell.Build(sculpt, Thin(spec, underHat));
        }

        static void Ponytail(Sculpt sculpt, bool underHat)
        {
            ShellSpec spec = Cap(1.742f, 1.716f, 1.646f, 1.56f, underHat);
            spec.thickness = (theta, v) => Mathf.Lerp(0.01f, 0.022f, CharacterBody.Smooth(0f, 0.6f, v)) + Fringe(theta, v) * 0.5f;
            HeadShell.Build(sculpt, Thin(spec, underHat));
            Influence tail = Influence.One(CharacterBody.ponytail);
            Vector3 origin = CharacterBody.JointPosition(CharacterBody.ponytail);
            var tie = new RingSpec(origin + new Vector3(0f, -0.006f, -0.022f), new Vector3(0f, -0.35f, -1f), 0.03f, 0.03f, 2f);
            Shapes.Band(sculpt, tie, Vector3.up, 0f, 0.008f, 0.011f, 10, tail, CharacterLook.tie);
            var path = new List<Vector3>
            {
                origin + new Vector3(0f, 0f, -0.006f),
                origin + new Vector3(0f, -0.02f, -0.045f),
                origin + new Vector3(0f, -0.075f, -0.078f),
                origin + new Vector3(0f, -0.15f, -0.09f),
                origin + new Vector3(0f, -0.23f, -0.084f),
                origin + new Vector3(0f, -0.29f, -0.066f)
            };
            float[] radii = { 0.03f, 0.041f, 0.05f, 0.048f, 0.036f, 0.016f };
            Shapes.Tube(sculpt, path, radii, 10, tail, CharacterLook.hair, true, true, Vector3.forward);
        }

        static void Afro(Sculpt sculpt, bool underHat)
        {
            ShellSpec spec = Cap(1.735f, 1.705f, 1.635f, 1.52f, underHat);
            spec.columns = 48;
            spec.rows = 14;
            if (!underHat)
            {
                spec.thickness = (theta, v) => 0.026f + 0.11f * CharacterBody.Smooth(0f, 0.65f, v) + Curl(theta, v);
            }
            else
            {
                spec.thickness = (theta, v) => Mathf.Lerp(0.05f + Curl(theta, v), 0.016f, CharacterBody.Smooth(0.35f, 0.9f, v));
            }
            HeadShell.Build(sculpt, spec);
        }

        static float Curl(float theta, float v)
        {
            return 0.009f * Mathf.Sin(theta * 7f + v * 9f) * Mathf.Sin(v * 11f + theta * 3f) * CharacterBody.Smooth(0.05f, 0.3f, v);
        }

        public static void BuildBeard(Sculpt sculpt, int style)
        {
            if (style <= 0) return;
            Influence head = Influence.One(CharacterBody.head);
            if (style == 2)
            {
                var spec = new ShellSpec
                {
                    thetaFrom = -1.46f,
                    thetaTo = 1.46f,
                    columns = 30,
                    rows = 9,
                    bottom = theta => 1.403f,
                    top = theta => HeadShell.Around(theta, 1.466f, 1.5f, 1.556f, 1.556f),
                    thickness = (theta, v) => 0.015f + 0.024f * (1f - CharacterBody.Smooth(0f, 0.8f, Mathf.Abs(theta))) * (1f - CharacterBody.Smooth(0.2f, 0.9f, v)),
                    slot = CharacterLook.hair,
                    rimSlot = CharacterLook.hairShade
                };
                HeadShell.Build(sculpt, spec);
            }
            var line = new List<Vector3>();
            float[] xs = { -0.064f, -0.045f, -0.022f, 0f, 0.022f, 0.045f, 0.064f };
            float[] ys = { 1.494f, 1.505f, 1.511f, 1.51f, 1.511f, 1.505f, 1.494f };
            for (int i = 0; i < xs.Length; i++)
            {
                CharacterFace.FacePoint(xs[i], ys[i], out Vector3 point, out Vector3 normal);
                line.Add(point + normal * 0.004f);
            }
            float[] radii = { 0.006f, 0.012f, 0.015f, 0.013f, 0.015f, 0.012f, 0.006f };
            Shapes.Tube(sculpt, line, radii, 8, head, CharacterLook.hair, true, true, Vector3.up);
        }
    }
}
