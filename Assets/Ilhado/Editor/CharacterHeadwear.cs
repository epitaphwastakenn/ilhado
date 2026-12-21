using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterHeadwear
    {
        public const int hatStyles = 5;
        public const int glassesStyles = 2;
        public const int maskStyles = 2;

        static Influence Head => Influence.One(CharacterBody.head);

        public static void BuildHat(Sculpt sculpt, int style)
        {
            switch (style)
            {
                case 1:
                    Beanie(sculpt);
                    return;
                case 2:
                    Helmet(sculpt);
                    return;
                case 3:
                    Cowboy(sculpt);
                    return;
                case 4:
                    Ushanka(sculpt);
                    return;
                default:
                    Cap(sculpt);
                    return;
            }
        }

        static void Cap(Sculpt sculpt)
        {
            var spec = new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, 1.724f, 1.708f, 1.676f, 1.646f),
                thickness = (theta, v) => 0.021f + 0.012f * CharacterBody.Smooth(0.1f, 0.8f, v),
                slotAt = (theta, v) => Seam(theta, 60f) && v > 0.12f ? CharacterLook.hatTrim : CharacterLook.hat,
                slot = CharacterLook.hat,
                rimSlot = CharacterLook.hatTrim,
                columns = 48,
                rows = 10
            };
            HeadShell.Build(sculpt, spec);
            Shapes.Blob(sculpt, CharacterBody.crownPole + Vector3.up * 0.031f, new Vector3(0.017f, 0.009f, 0.017f), Quaternion.identity, 2f, 2f, 4, 8, Head, CharacterLook.hatTrim);
            Brim(sculpt, -1.1f, 1.1f, theta => HeadShell.Around(theta, 1.724f, 1.708f, 1.676f, 1.646f), 0.024f, 0.115f, 0.014f, -9f, CharacterLook.hatTrim);
        }

        static bool Seam(float theta, float spacing)
        {
            float degrees = Mathf.Repeat(theta * Mathf.Rad2Deg + 360f, spacing);
            return degrees < 3.8f || degrees > spacing - 3.8f;
        }

        static void Brim(
            Sculpt sculpt,
            float from,
            float to,
            System.Func<float, float> edge,
            float lift,
            float reach,
            float thickness,
            float tilt,
            int slot
        )
        {
            const int steps = 14;
            var topInner = new int[steps + 1];
            var topOuter = new int[steps + 1];
            var bottomInner = new int[steps + 1];
            var bottomOuter = new int[steps + 1];
            for (int i = 0; i <= steps; i++)
            {
                float theta = Mathf.Lerp(from, to, i / (float)steps);
                float y = edge(theta);
                Vector3 surface = CharacterBody.HeadSurface(theta, y);
                Vector3 normal = CharacterBody.HeadNormal(theta, y);
                Vector3 flat = new Vector3(normal.x, 0f, normal.z).normalized;
                float amount = Mathf.Sin(Mathf.InverseLerp(from, to, theta) * Mathf.PI);
                Vector3 inner = surface + flat * (lift * 0.5f) - Vector3.up * 0.004f;
                Vector3 outward = Quaternion.AngleAxis(tilt, Vector3.Cross(Vector3.up, flat)) * flat;
                Vector3 outer = inner + outward * (reach * Mathf.Lerp(0.18f, 1f, amount));
                topInner[i] = sculpt.Add(inner, Head);
                topOuter[i] = sculpt.Add(outer, Head);
                bottomInner[i] = sculpt.Add(inner - Vector3.up * thickness, Head);
                bottomOuter[i] = sculpt.Add(outer - Vector3.up * thickness * 0.7f, Head);
            }
            for (int i = 0; i < steps; i++)
            {
                sculpt.Quad(topInner[i], topInner[i + 1], topOuter[i + 1], topOuter[i], Vector3.up, slot);
                sculpt.Quad(bottomInner[i], bottomInner[i + 1], bottomOuter[i + 1], bottomOuter[i], Vector3.down, slot);
                Vector3 away = sculpt.Position(topOuter[i]) - sculpt.Position(topInner[i]);
                sculpt.Quad(topOuter[i], topOuter[i + 1], bottomOuter[i + 1], bottomOuter[i], away, slot);
            }
            Vector3 startAway = sculpt.Position(topInner[0]) - sculpt.Position(topInner[1]);
            sculpt.Quad(topInner[0], topOuter[0], bottomOuter[0], bottomInner[0], startAway, slot);
            Vector3 endAway = sculpt.Position(topInner[steps]) - sculpt.Position(topInner[steps - 1]);
            sculpt.Quad(topInner[steps], topOuter[steps], bottomOuter[steps], bottomInner[steps], endAway, slot);
        }

        static void Beanie(Sculpt sculpt)
        {
            var spec = new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, 1.69f, 1.674f, 1.642f, 1.604f),
                thickness = (theta, v) => (v < 0.27f ? 0.036f : 0.026f) + 0.03f * CharacterBody.Smooth(0.55f, 1f, v),
                slotAt = (theta, v) => v < 0.27f ? CharacterLook.hatTrim : CharacterLook.hat,
                slot = CharacterLook.hat,
                rimSlot = CharacterLook.hatTrim,
                columns = 48,
                rows = 12
            };
            HeadShell.Build(sculpt, spec);
            Vector3 top = CharacterBody.crownPole + Vector3.up * 0.094f;
            Shapes.Blob(sculpt, top, new Vector3(0.052f, 0.046f, 0.052f), Quaternion.identity, 2f, 2f, 7, 12, Head, CharacterLook.white);
        }

        static void Helmet(Sculpt sculpt)
        {
            var spec = new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, 1.71f, 1.676f, 1.61f, 1.585f),
                thickness = (theta, v) => 0.041f + 0.012f * CharacterBody.Smooth(0.25f, 1f, v) + (v < 0.09f ? 0.009f : 0f),
                slotAt = (theta, v) => v < 0.09f ? CharacterLook.hatTrim : CharacterLook.hat,
                slot = CharacterLook.hat,
                rimSlot = CharacterLook.hatTrim,
                columns = 48,
                rows = 12
            };
            HeadShell.Build(sculpt, spec);
            var band = new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, 1.735f, 1.705f, 1.645f, 1.62f),
                top = theta => HeadShell.Around(theta, 1.758f, 1.732f, 1.675f, 1.65f),
                thickness = (theta, v) => 0.055f,
                slot = CharacterLook.strap,
                columns = 48,
                rows = 2
            };
            HeadShell.Build(sculpt, band);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                var path = new List<Vector3>();
                float[] thetas = { 1.36f, 1.3f, 1.12f, 0.8f, 0.4f, 0f };
                float[] heights = { 1.6f, 1.52f, 1.46f, 1.42f, 1.408f, 1.405f };
                for (int i = 0; i < thetas.Length; i++)
                {
                    if (s == 0 && i == thetas.Length - 1) continue;
                    float theta = side * thetas[i];
                    path.Add(CharacterBody.HeadSurface(theta, heights[i]) + CharacterBody.HeadNormal(theta, heights[i]) * 0.006f);
                }
                var radii = new float[path.Count];
                for (int i = 0; i < radii.Length; i++) radii[i] = 0.0065f;
                Shapes.Tube(sculpt, path, radii, 6, Head, CharacterLook.strap, true, s == 0, Vector3.up);
            }
        }

        static void Cowboy(Sculpt sculpt)
        {
            float[] heights = { 1.685f, 1.72f, 1.8f, 1.9f, 1.952f };
            float[] sides = { 0.268f, 0.265f, 0.252f, 0.232f, 0.21f };
            float[] fronts = { 0.252f, 0.25f, 0.238f, 0.214f, 0.188f };
            var rings = new List<int[]>();
            for (int i = 0; i < heights.Length; i++)
            {
                var spec = new RingSpec(new Vector3(0f, heights[i], -0.004f), Vector3.up, sides[i], fronts[i], 2.5f);
                int[] ring = CharacterBody.Ring(sculpt, spec, 28, Head, Vector3.forward);
                if (i == heights.Length - 1)
                {
                    foreach (int index in ring)
                    {
                        Vector3 p = sculpt.Position(index);
                        float pinch = Mathf.Clamp01(p.z / 0.19f);
                        sculpt.Move(index, new Vector3(p.x * (1f - 0.22f * pinch), p.y - 0.012f * pinch, p.z));
                    }
                }
                rings.Add(ring);
            }
            var interior = new Vector3(0f, 1.8f, 0f);
            for (int i = 0; i + 1 < rings.Count; i++)
            {
                int slot = i == 1 ? CharacterLook.hatTrim : CharacterLook.hat;
                Shapes.BridgeAround(sculpt, rings[i], rings[i + 1], interior, slot);
            }
            int crease = sculpt.Add(new Vector3(0f, 1.925f, -0.01f), Head);
            sculpt.Fan(rings[rings.Count - 1], crease, new Vector3(0f, 1.6f, 0f), CharacterLook.hat);
            const int sides28 = 28;
            var topInner = new int[sides28];
            var topOuter = new int[sides28];
            var bottomOuter = new int[sides28];
            var bottomInner = new int[sides28];
            for (int k = 0; k < sides28; k++)
            {
                float angle = k * Mathf.PI * 2f / sides28;
                float sine = Mathf.Sin(angle);
                float cosine = Mathf.Cos(angle);
                float curl = 0.075f * Mathf.Pow(Mathf.Abs(sine), 3f) - 0.012f * cosine * cosine;
                var inner = new Vector3(sine * 0.262f, 1.69f, -0.004f + cosine * 0.246f);
                var outer = new Vector3(sine * 0.44f, 1.69f + curl, -0.004f + cosine * 0.41f);
                topInner[k] = sculpt.Add(inner + Vector3.up * 0.006f, Head);
                topOuter[k] = sculpt.Add(outer + Vector3.up * 0.006f, Head);
                bottomOuter[k] = sculpt.Add(outer - Vector3.up * 0.008f, Head);
                bottomInner[k] = sculpt.Add(inner - Vector3.up * 0.012f, Head);
            }
            var brimCenter = new Vector3(0f, 1.69f, 0f);
            for (int k = 0; k < sides28; k++)
            {
                int next = (k + 1) % sides28;
                sculpt.Quad(topInner[k], topInner[next], topOuter[next], topOuter[k], Vector3.up, CharacterLook.hat);
                sculpt.Quad(bottomInner[k], bottomInner[next], bottomOuter[next], bottomOuter[k], Vector3.down, CharacterLook.hat);
                Vector3 away = sculpt.Position(topOuter[k]) - brimCenter;
                away.y = 0f;
                sculpt.Quad(topOuter[k], topOuter[next], bottomOuter[next], bottomOuter[k], away, CharacterLook.hatTrim);
            }
        }

        static void Ushanka(Sculpt sculpt)
        {
            var spec = new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, 1.69f, 1.68f, 1.64f, 1.6f),
                thickness = (theta, v) => 0.044f + 0.012f * CharacterBody.Smooth(0.3f, 1f, v) + FrontFlap(theta, v) + 0.004f * Mathf.Sin(theta * 11f + v * 7f),
                slotAt = (theta, v) => FrontFlap(theta, v) > 0.001f ? CharacterLook.fur : CharacterLook.hat,
                slot = CharacterLook.hat,
                rimSlot = CharacterLook.fur,
                columns = 48,
                rows = 12
            };
            HeadShell.Build(sculpt, spec);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                var flap = new ShellSpec
                {
                    thetaFrom = side > 0f ? 1.12f : -2.02f,
                    thetaTo = side > 0f ? 2.02f : -1.12f,
                    columns = 8,
                    rows = 6,
                    bottom = theta => 1.47f,
                    top = theta => 1.69f,
                    thickness = (theta, v) => 0.04f + 0.006f * Mathf.Sin(v * 9f),
                    slotAt = (theta, v) => v < 0.22f ? CharacterLook.fur : CharacterLook.hat,
                    slot = CharacterLook.hat,
                    rimSlot = CharacterLook.fur
                };
                HeadShell.Build(sculpt, flap);
            }
            Star(sculpt, 0f, 1.715f, 0.026f, 0.044f + 0.024f + 0.003f);
        }

        static float FrontFlap(float theta, float v)
        {
            float a = Mathf.Abs(Mathf.DeltaAngle(0f, theta * Mathf.Rad2Deg));
            return a < 78f && v < 0.34f ? 0.024f * (1f - CharacterBody.Smooth(60f, 78f, a)) : 0f;
        }

        static void Star(Sculpt sculpt, float x, float y, float radius, float lift)
        {
            CharacterFace.FacePoint(x, y, out Vector3 point, out Vector3 normal);
            Quaternion frame = Quaternion.LookRotation(normal, Vector3.up);
            int center = sculpt.Add(point + normal * (lift + 0.004f), Head);
            var rim = new int[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                float r = i % 2 == 0 ? radius : radius * 0.42f;
                rim[i] = sculpt.Add(point + normal * lift + frame * new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r, 0f), Head);
            }
            var back = new int[10];
            for (int i = 0; i < 10; i++) back[i] = sculpt.Add(sculpt.Position(rim[i]) - normal * 0.006f, Head);
            for (int i = 0; i < 10; i++)
            {
                int next = (i + 1) % 10;
                sculpt.Triangle(rim[i], rim[next], center, normal, CharacterLook.star);
                Vector3 away = sculpt.Position(rim[i]) + sculpt.Position(rim[next]) - 2f * (point + normal * lift);
                sculpt.Quad(rim[i], rim[next], back[next], back[i], away, CharacterLook.star);
            }
        }

        public static void BuildGlasses(Sculpt sculpt, int style)
        {
            if (style == 1)
            {
                Goggles(sculpt);
                return;
            }
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                CharacterFace.FacePoint(side * 0.087f, 1.586f, out Vector3 point, out Vector3 normal);
                Quaternion rotation = Quaternion.LookRotation(normal, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
                Shapes.Blob(sculpt, point + normal * 0.022f, new Vector3(0.047f, 0.006f, 0.037f), rotation, 3f, 2f, 5, 16, Head, CharacterLook.lens);
                Shapes.Blob(sculpt, point + normal * 0.017f, new Vector3(0.053f, 0.006f, 0.043f), rotation, 3f, 2f, 5, 16, Head, CharacterLook.glasses);
                CharacterFace.FacePoint(side * 0.142f, 1.598f, out Vector3 hinge, out Vector3 hingeNormal);
                Vector3 ear = CharacterBody.HeadSurface(side * 1.5f, 1.6f) + CharacterBody.HeadNormal(side * 1.5f, 1.6f) * 0.006f;
                Vector3 middle = CharacterBody.HeadSurface(side * 1.15f, 1.6f) + CharacterBody.HeadNormal(side * 1.15f, 1.6f) * 0.007f;
                Shapes.Tube(sculpt, new[] { hinge + hingeNormal * 0.016f, middle, ear }, new[] { 0.0045f, 0.004f, 0.004f }, 5, Head, CharacterLook.glasses, true, true, Vector3.up);
            }
            CharacterFace.FacePoint(-0.04f, 1.6f, out Vector3 left, out Vector3 leftNormal);
            CharacterFace.FacePoint(0.04f, 1.6f, out Vector3 right, out Vector3 rightNormal);
            CharacterFace.FacePoint(0f, 1.604f, out Vector3 middleFace, out Vector3 middleNormal);
            Shapes.Tube(sculpt, new[] { left + leftNormal * 0.018f, middleFace + middleNormal * 0.022f, right + rightNormal * 0.018f }, new[] { 0.004f, 0.004f, 0.004f }, 5, Head, CharacterLook.glasses, false, false, Vector3.up);
        }

        static void Goggles(Sculpt sculpt)
        {
            var strap = new ShellSpec
            {
                thetaFrom = 0.44f,
                thetaTo = Mathf.PI * 2f - 0.44f,
                columns = 36,
                rows = 2,
                bottom = theta => 1.572f,
                top = theta => 1.612f,
                thickness = (theta, v) => 0.009f,
                slot = CharacterLook.strap
            };
            HeadShell.Build(sculpt, strap);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                CharacterFace.FacePoint(side * 0.088f, 1.59f, out Vector3 point, out Vector3 normal);
                Shapes.Tube(sculpt, new[] { point - normal * 0.006f, point + normal * 0.026f }, new[] { 0.046f, 0.044f }, 14, Head, CharacterLook.glasses, false, false, Vector3.up);
                Quaternion rotation = Quaternion.LookRotation(normal, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
                Shapes.Blob(sculpt, point + normal * 0.024f, new Vector3(0.041f, 0.008f, 0.041f), rotation, 2f, 2f, 5, 14, Head, CharacterLook.glass);
                Shapes.Band(sculpt, new RingSpec(point + normal * 0.026f, normal, 0.044f, 0.044f), Vector3.up, 0.002f, 0.006f, 0.005f, 14, Head, CharacterLook.metalDark);
            }
        }

        public static void BuildMask(Sculpt sculpt, int style)
        {
            if (style == 1)
            {
                GasMask(sculpt);
                return;
            }
            var spec = new ShellSpec
            {
                thetaFrom = -1.78f,
                thetaTo = 1.78f,
                columns = 34,
                rows = 10,
                bottom = theta => Mathf.Lerp(1.33f, 1.43f, CharacterBody.Smooth(0f, 1.1f, Mathf.Abs(theta))),
                top = theta => HeadShell.Around(theta, 1.556f, 1.545f, 1.522f, 1.522f),
                thickness = (theta, v) => 0.013f + 0.016f * Mathf.Exp(-theta * theta / 0.06f) * CharacterBody.Smooth(0.6f, 1f, v),
                curtain = 1.445f,
                flare = 0.25f,
                slot = CharacterLook.mask,
                rimSlot = CharacterLook.maskTrim
            };
            HeadShell.Build(sculpt, spec);
            var tie = new ShellSpec
            {
                thetaFrom = 1.7f,
                thetaTo = Mathf.PI * 2f - 1.7f,
                columns = 18,
                rows = 2,
                bottom = theta => 1.508f,
                top = theta => 1.544f,
                thickness = (theta, v) => 0.01f,
                slot = CharacterLook.mask
            };
            HeadShell.Build(sculpt, tie);
            Vector3 knot = CharacterBody.HeadSurface(Mathf.PI, 1.528f) + CharacterBody.HeadNormal(Mathf.PI, 1.528f) * 0.016f;
            Shapes.Blob(sculpt, knot, new Vector3(0.026f, 0.022f, 0.018f), Quaternion.identity, 2.2f, 2.2f, 5, 10, Head, CharacterLook.maskTrim);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                Shapes.Tube(sculpt, new[] { knot, knot + new Vector3(side * 0.03f, -0.05f, -0.012f), knot + new Vector3(side * 0.045f, -0.1f, -0.004f) }, new[] { 0.012f, 0.011f, 0.006f }, 6, Head, CharacterLook.mask, false, true, Vector3.forward);
            }
        }

        static void GasMask(Sculpt sculpt)
        {
            var spec = new ShellSpec
            {
                thetaFrom = -1.4f,
                thetaTo = 1.4f,
                columns = 30,
                rows = 10,
                bottom = theta => Mathf.Lerp(1.415f, 1.47f, CharacterBody.Smooth(0f, 1.4f, Mathf.Abs(theta))),
                top = theta => Mathf.Lerp(1.66f, 1.62f, CharacterBody.Smooth(0.4f, 1.4f, Mathf.Abs(theta))),
                thickness = (theta, v) => 0.024f + 0.012f * Mathf.Exp(-theta * theta / 0.08f) * (1f - CharacterBody.Smooth(0.2f, 0.6f, v)),
                slot = CharacterLook.mask,
                rimSlot = CharacterLook.maskTrim
            };
            HeadShell.Build(sculpt, spec);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                CharacterFace.FacePoint(side * 0.086f, 1.592f, out Vector3 point, out Vector3 normal);
                Quaternion rotation = Quaternion.LookRotation(normal, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
                Shapes.Blob(sculpt, point + normal * 0.03f, new Vector3(0.037f, 0.008f, 0.037f), rotation, 2f, 2f, 5, 14, Head, CharacterLook.glass);
                Shapes.Band(sculpt, new RingSpec(point + normal * 0.031f, normal, 0.039f, 0.039f), Vector3.up, 0.004f, 0.007f, 0.006f, 14, Head, CharacterLook.metalDark);
            }
            CharacterFace.FacePoint(0f, 1.478f, out Vector3 mouth, out Vector3 mouthNormal);
            Vector3 direction = (mouthNormal + Vector3.down * 0.35f).normalized;
            Shapes.Tube(sculpt, new[] { mouth + direction * 0.02f, mouth + direction * 0.06f, mouth + direction * 0.1f }, new[] { 0.034f, 0.038f, 0.038f }, 14, Head, CharacterLook.maskTrim, false, true, Vector3.up);
            Shapes.Band(sculpt, new RingSpec(mouth + direction * 0.095f, direction, 0.038f, 0.038f), Vector3.up, 0.002f, 0.006f, 0.01f, 14, Head, CharacterLook.metalDark);
            var strap = new ShellSpec
            {
                thetaFrom = 1.38f,
                thetaTo = Mathf.PI * 2f - 1.38f,
                columns = 26,
                rows = 2,
                bottom = theta => 1.6f,
                top = theta => 1.634f,
                thickness = (theta, v) => 0.008f,
                slot = CharacterLook.strap
            };
            HeadShell.Build(sculpt, strap);
        }
    }
}
