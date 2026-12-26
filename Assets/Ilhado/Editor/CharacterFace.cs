using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterFace
    {
        public const float eyeHeight = 1.583f;
        public const float eyeSpacing = 0.088f;
        public const float browHeight = 1.648f;
        public const float mouthHeight = 1.487f;
        public const float noseHeight = 1.532f;

        static Influence Head => Influence.One(CharacterBody.head);
        static Influence Eyes => Influence.One(CharacterBody.eyes);

        public static void FacePoint(float x, float y, out Vector3 point, out Vector3 normal)
        {
            point = CharacterBody.HeadFront(x, y);
            Section section = CharacterBody.HeadAt(y);
            float ratio = Mathf.Clamp(x / section.width, -0.999f, 0.999f);
            float theta = Mathf.Asin(Mathf.Clamp(Mathf.Sign(ratio) * Mathf.Pow(Mathf.Abs(ratio), section.squareness / 2f), -1f, 1f));
            normal = CharacterBody.HeadNormal(theta, y);
        }

        static float Arch(float s, float power) => Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.Clamp01(s) * Mathf.PI)), power);

        public static Vector3 On(float x, float y, float lift)
        {
            FacePoint(x, y, out Vector3 point, out Vector3 normal);
            return point + normal * lift;
        }

        public static void Feature(
            Sculpt sculpt,
            float x,
            float y,
            Vector3 radii,
            float protrude,
            float roll,
            Influence influence,
            int slot
        )
        {
            FacePoint(x, y, out Vector3 point, out Vector3 normal);
            Quaternion rotation = Quaternion.LookRotation(normal, Vector3.up) * Quaternion.Euler(0f, 0f, roll);
            Vector3 center = point + normal * (protrude - radii.y);
            Shapes.Blob(sculpt, center, new Vector3(radii.x, radii.y, radii.z), rotation * Quaternion.Euler(90f, 0f, 0f), 2f, 2f, 6, 14, influence, slot);
        }

        public static void Relief(
            Sculpt sculpt,
            float x,
            float y,
            float width,
            Func<float, float> upper,
            Func<float, float> lower,
            float height,
            float power,
            int columns,
            int rows,
            Influence influence,
            int slot
        )
        {
            var grid = new int[columns + 1, rows + 1];
            for (int i = 0; i <= columns; i++)
            {
                float s = i / (float)columns;
                float high = upper(s);
                float low = lower(s);
                for (int j = 0; j <= rows; j++)
                {
                    float t = j / (float)rows;
                    float edge = (1f - (2f * s - 1f) * (2f * s - 1f)) * (1f - (2f * t - 1f) * (2f * t - 1f));
                    bool rim = i == 0 || j == 0 || i == columns || j == rows;
                    float lift = rim ? -0.003f : height * Mathf.Pow(Mathf.Max(0f, edge), power);
                    grid[i, j] = sculpt.Add(On(x + (s - 0.5f) * width, y + Mathf.Lerp(low, high, t), lift), influence);
                }
            }
            FacePoint(x, y, out _, out Vector3 outward);
            for (int i = 0; i < columns; i++)
            {
                for (int j = 0; j < rows; j++) sculpt.Quad(grid[i, j], grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1], outward, slot);
            }
        }

        public static void Stroke(Sculpt sculpt, float lift, float thickness, Influence influence, int slot, params float[] points)
        {
            int count = points.Length / 3;
            var path = new List<Vector3>();
            var normals = new List<Vector3>();
            var widths = new List<float>();
            for (int i = 0; i < count; i++)
            {
                FacePoint(points[i * 3], points[i * 3 + 1], out Vector3 point, out Vector3 normal);
                path.Add(point + normal * lift);
                normals.Add(normal);
                widths.Add(points[i * 3 + 2]);
            }
            Ribbon(sculpt, path, normals, widths, thickness, influence, slot);
        }

        public static void Ribbon(
            Sculpt sculpt,
            IList<Vector3> path,
            IList<Vector3> normals,
            IList<float> widths,
            float thickness,
            Influence influence,
            int slot
        )
        {
            int count = path.Count;
            int[] previous = null;
            float widest = 0f;
            for (int i = 0; i < count; i++) widest = Mathf.Max(widest, widths[i]);
            for (int i = 0; i < count; i++)
            {
                Vector3 before = i > 0 ? path[i] - path[i - 1] : path[1] - path[0];
                Vector3 after = i + 1 < count ? path[i + 1] - path[i] : before;
                Vector3 axis = (before.normalized + after.normalized).normalized;
                float depth = thickness * Mathf.Lerp(0.45f, 1f, widths[i] / widest);
                int[] ring = CharacterBody.Ring(sculpt, new RingSpec(path[i], axis, widths[i], depth, 2.2f), 8, influence, normals[i]);
                if (previous == null) sculpt.Cap(ring, path[0] - axis * widths[0] * 0.7f, influence, slot);
                else ring = sculpt.Bridge(previous, ring, slot);
                previous = ring;
                if (i == count - 1) sculpt.Cap(ring, path[i] + axis * widths[i] * 0.7f, influence, slot);
            }
        }

        sealed class EyeForm
        {
            public float side = 1f;
            public float x = eyeSpacing;
            public float y = eyeHeight;
            public float width = 0.076f;
            public float up = 0.037f;
            public float down = 0.036f;
            public float tilt;
            public float power = 0.5f;
            public float height = 0.0085f;

            public float Upper(float s) => up * Arch(s, power);

            public float Lower(float s) => -down * Arch(s, power);

            public float Dome(float dx, float dy)
            {
                float s = dx / width + 0.5f;
                if (s <= 0f || s >= 1f) return 0f;
                float high = Upper(s);
                float low = Lower(s);
                if (high - low < 0.0001f) return 0f;
                float t = Mathf.Clamp01((dy - low) / (high - low));
                return height * Mathf.Sqrt(Mathf.Max(0f, (1f - (2f * s - 1f) * (2f * s - 1f)) * (1f - (2f * t - 1f) * (2f * t - 1f))));
            }

            public Vector3 Point(float dx, float dy, float lift)
            {
                float radians = tilt * Mathf.Deg2Rad;
                float px = dx * Mathf.Cos(radians) - dy * Mathf.Sin(radians);
                float py = dx * Mathf.Sin(radians) + dy * Mathf.Cos(radians);
                return On(side * x + side * px, y + py, Dome(dx, dy) + lift);
            }

            public Vector3 Normal()
            {
                FacePoint(side * x, y, out _, out Vector3 normal);
                return normal;
            }
        }

        static EyeForm Form(
            float side,
            float width,
            float up,
            float down,
            float tilt = 0f,
            float power = 0.5f,
            float height = 0.0085f
        )
        {
            return new EyeForm { side = side, width = width, up = up, down = down, tilt = tilt, power = power, height = height };
        }

        static void Sclera(Sculpt sculpt, EyeForm form, int slot)
        {
            const int columns = 14;
            const int rows = 8;
            var grid = new int[columns + 1, rows + 1];
            for (int i = 0; i <= columns; i++)
            {
                float s = 0.5f - 0.5f * Mathf.Cos(i / (float)columns * Mathf.PI);
                for (int j = 0; j <= rows; j++)
                {
                    float t = 0.5f - 0.5f * Mathf.Cos(j / (float)rows * Mathf.PI);
                    bool rim = i == 0 || j == 0 || i == columns || j == rows;
                    grid[i, j] = sculpt.Add(form.Point((s - 0.5f) * form.width, Mathf.Lerp(form.Lower(s), form.Upper(s), t), rim ? -0.003f : 0f), Eyes);
                }
            }
            Vector3 outward = form.Normal();
            for (int i = 0; i < columns; i++)
            {
                for (int j = 0; j < rows; j++) sculpt.Quad(grid[i, j], grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1], outward, slot);
            }
        }

        static void Coin(
            Sculpt sculpt,
            EyeForm form,
            float dx,
            float dy,
            float radiusX,
            float radiusY,
            float lift,
            int slot,
            bool clip = true
        )
        {
            const int sides = 18;
            float[] scales = { 1f, 0.94f, 0.5f };
            float[] lifts = { lift - 0.005f, lift, lift + 0.0004f };
            var rings = new int[scales.Length][];
            for (int r = 0; r < scales.Length; r++)
            {
                rings[r] = new int[sides];
                for (int k = 0; k < sides; k++)
                {
                    float angle = k * Mathf.PI * 2f / sides;
                    float px = dx + Mathf.Cos(angle) * radiusX * scales[r];
                    float py = dy + Mathf.Sin(angle) * radiusY * scales[r];
                    if (clip)
                    {
                        float s = px / form.width + 0.5f;
                        py = Mathf.Clamp(py, form.Lower(s) * 0.95f, form.Upper(s) * 0.95f);
                    }
                    rings[r][k] = sculpt.Add(form.Point(px, py, lifts[r]), Eyes);
                }
            }
            float middleY = clip ? Mathf.Clamp(dy, form.Lower(dx / form.width + 0.5f) * 0.9f, form.Upper(dx / form.width + 0.5f) * 0.9f) : dy;
            int center = sculpt.Add(form.Point(dx, middleY, lift + 0.0004f), Eyes);
            Vector3 interior = form.Point(dx, middleY, -0.05f);
            for (int r = 0; r + 1 < rings.Length; r++) Shapes.BridgeAround(sculpt, rings[r], rings[r + 1], interior, slot);
            sculpt.Fan(rings[rings.Length - 1], center, interior, slot);
        }

        static void Lid(
            Sculpt sculpt,
            EyeForm form,
            float inner,
            float outer,
            float bow,
            float grow,
            bool top,
            int slot,
            int edgeSlot
        )
        {
            const int columns = 14;
            const int rows = 5;
            var grid = new int[columns + 1, rows + 1];
            var under = new int[columns + 1];
            float reach = form.width + grow * 2f;
            for (int i = 0; i <= columns; i++)
            {
                float s = 0.5f - 0.5f * Mathf.Cos(i / (float)columns * Mathf.PI);
                float dx = (s - 0.5f) * reach;
                float limit = top ? form.Upper(s) + grow : form.Lower(s) - grow;
                float cut = Mathf.Lerp(inner, outer, s) + bow * Mathf.Sin(s * Mathf.PI);
                cut = top ? Mathf.Min(cut, limit) : Mathf.Max(cut, limit);
                float sideFade = Mathf.Clamp01(Mathf.Min(s, 1f - s) * 9f);
                for (int j = 0; j <= rows; j++)
                {
                    float t = j / (float)rows;
                    float dy = Mathf.Lerp(cut, limit, t);
                    float lift = Mathf.Lerp(-0.003f, 0.0046f, sideFade * (1f - t * t * t * t));
                    grid[i, j] = sculpt.Add(form.Point(dx, dy, lift), Eyes);
                }
                under[i] = sculpt.Add(form.Point(dx, cut + (top ? 0.0012f : -0.0012f), -0.001f), Eyes);
            }
            Vector3 outward = form.Normal();
            for (int i = 0; i < columns; i++)
            {
                sculpt.Quad(under[i], under[i + 1], grid[i + 1, 0], grid[i, 0], top ? Vector3.down : Vector3.up, edgeSlot);
                for (int j = 0; j < rows; j++) sculpt.Quad(grid[i, j], grid[i + 1, j], grid[i + 1, j + 1], grid[i, j + 1], outward, slot);
            }
        }

        static void LashLine(
            Sculpt sculpt,
            EyeForm form,
            float from,
            float to,
            float thin,
            float thick,
            float lift,
            int slot,
            Func<float, float> along = null
        )
        {
            var path = new List<Vector3>();
            var normals = new List<Vector3>();
            var widths = new List<float>();
            Vector3 normal = form.Normal();
            const int steps = 9;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float s = Mathf.Lerp(from, to, t);
                float dy = along != null ? along(s) : form.Upper(s);
                path.Add(form.Point((s - 0.5f) * form.width, dy, lift));
                normals.Add(normal);
                widths.Add(Mathf.Lerp(thin, thick, Mathf.Sin(Mathf.Clamp01(t * 0.8f + 0.15f) * Mathf.PI)));
            }
            Ribbon(sculpt, path, normals, widths, 0.0034f, Eyes, slot);
        }

        static void Lash(Sculpt sculpt, EyeForm form, float s, float length, float lean, float width)
        {
            float dx = (s - 0.5f) * form.width;
            float dy = form.Upper(s);
            var path = new[] { form.Point(dx, dy - 0.001f, 0.002f), form.Point(dx + lean * length * 0.45f, dy + length * 0.5f, 0.0075f), form.Point(dx + lean * length, dy + length * 0.86f, 0.0135f) };
            Vector3 normal = form.Normal();
            Ribbon(sculpt, path, new[] { normal, normal, normal }, new[] { width, width * 0.8f, width * 0.2f }, 0.0024f, Eyes, CharacterLook.lash);
        }

        static void Pupils(
            Sculpt sculpt,
            EyeForm form,
            float dx,
            float dy,
            float iris,
            float tall,
            float pupil,
            float lift = 0.0014f
        )
        {
            bool right = form.side > 0f;
            Coin(sculpt, form, dx, dy, iris, iris * tall, lift, right ? CharacterLook.irisRim : CharacterLook.irisRimLeft);
            Coin(sculpt, form, dx, dy, iris * 0.84f, iris * tall * 0.84f, lift + 0.0009f, right ? CharacterLook.iris : CharacterLook.irisLeft);
            if (pupil > 0f) Coin(sculpt, form, dx, dy, pupil, pupil * tall, lift + 0.0018f, CharacterLook.pupil);
        }

        static void Spark(Sculpt sculpt, EyeForm form, float dx, float dy, float radius, float lift = 0.0046f)
        {
            Coin(sculpt, form, form.side * dx, dy, radius, radius * 1.08f, lift, CharacterLook.white, false);
        }

        public static void BuildEyes(Sculpt sculpt, int style)
        {
            for (int s = 0; s < 2; s++) BuildEye(sculpt, style, s == 0 ? -1f : 1f);
        }

        public static void BuildEye(Sculpt sculpt, int style, float side)
        {
            int iris = side > 0f ? CharacterLook.iris : CharacterLook.irisLeft;
            int rim = side > 0f ? CharacterLook.irisRim : CharacterLook.irisRimLeft;
            float x = side * eyeSpacing;
            EyeForm form;
            switch (style)
            {
                case 1:
                    form = Form(side, 0.078f, 0.041f, 0.039f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.001f, -0.001f, 0.0235f, 1.06f, 0.0132f);
                    Spark(sculpt, form, 0.008f, 0.0115f, 0.0062f);
                    LashLine(sculpt, form, 0.06f, 0.94f, 0.0016f, 0.0034f, 0.0008f, CharacterLook.lash);
                    return;
                case 2:
                    form = Form(side, 0.086f, 0.03f, 0.024f, 6f, 0.72f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.002f, 0.001f, 0.0225f, 1.08f, 0.0125f);
                    Spark(sculpt, form, 0.0075f, 0.0115f, 0.0055f);
                    Lid(sculpt, form, 0.021f, 0.0215f, 0.0035f, 0.0045f, true, CharacterLook.eyelid, CharacterLook.lash);
                    LashLine(sculpt, form, 0.03f, 1.03f, 0.0018f, 0.0036f, 0.0036f, CharacterLook.lash, t => Mathf.Min(form.Upper(t), Mathf.Lerp(0.021f, 0.0215f, t) + 0.0035f * Mathf.Sin(t * Mathf.PI)));
                    return;
                case 3:
                    form = Form(side, 0.088f, 0.0205f, 0.0155f, 11f, 0.8f, 0.0075f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.002f, 0.002f, 0.0195f, 1.1f, 0.0112f);
                    Spark(sculpt, form, 0.0065f, 0.0085f, 0.0044f);
                    LashLine(sculpt, form, 0f, 1.05f, 0.0022f, 0.0044f, 0.0024f, CharacterLook.lash);
                    LashLine(sculpt, form, 0.12f, 0.9f, 0.0008f, 0.0014f, 0.0012f, CharacterLook.eyelidEdge, t => form.Upper(t) + 0.0085f);
                    return;
                case 4:
                    form = Form(side, 0.078f, 0.036f, 0.034f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.001f, -0.005f, 0.0225f, 1.06f, 0.0125f);
                    Spark(sculpt, form, 0.007f, -0.002f, 0.0048f);
                    Lid(sculpt, form, 0.005f, 0.001f, 0.001f, 0.0055f, true, CharacterLook.eyelid, CharacterLook.lash);
                    LashLine(sculpt, form, 0.02f, 0.98f, 0.0016f, 0.0032f, 0.0044f, CharacterLook.lash, t => Mathf.Lerp(0.005f, 0.001f, t) + 0.001f * Mathf.Sin(t * Mathf.PI));
                    LashLine(sculpt, form, 0.16f, 0.84f, 0.0006f, 0.0014f, 0.0054f, CharacterLook.eyelidEdge, t => form.Upper(t) * 0.66f);
                    return;
                case 5:
                    form = Form(side, 0.08f, 0.037f, 0.035f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.004f, -0.003f, 0.0225f, 1.05f, 0.0125f);
                    Spark(sculpt, form, 0.007f, 0.003f, 0.005f);
                    Lid(sculpt, form, -0.003f, 0.027f, 0.001f, 0.005f, true, CharacterLook.eyelid, CharacterLook.lash);
                    LashLine(sculpt, form, 0.03f, 1f, 0.002f, 0.0038f, 0.0046f, CharacterLook.lash, t => Mathf.Min(form.Upper(t) + 0.003f, Mathf.Lerp(-0.003f, 0.027f, t) + 0.001f * Mathf.Sin(t * Mathf.PI)));
                    return;
                case 6:
                    form = Form(side, 0.08f, 0.038f, 0.034f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.003f, -0.002f, 0.0235f, 1.06f, 0.0132f);
                    Spark(sculpt, form, 0.008f, 0.0085f, 0.0062f);
                    Spark(sculpt, form, -0.007f, -0.011f, 0.0036f);
                    Lid(sculpt, form, 0.034f, 0f, 0.002f, 0.005f, true, CharacterLook.eyelid, CharacterLook.lash);
                    LashLine(sculpt, form, 0.04f, 1f, 0.0016f, 0.003f, 0.0046f, CharacterLook.lash, t => Mathf.Min(form.Upper(t) + 0.003f, Mathf.Lerp(0.034f, 0f, t) + 0.002f * Mathf.Sin(t * Mathf.PI)));
                    return;
                case 7:
                    form = Form(side, 0.082f, 0.044f, 0.038f, 4f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.002f, 0f, 0.0265f, 1.12f, 0.0145f);
                    Spark(sculpt, form, 0.0095f, 0.0145f, 0.0072f);
                    Spark(sculpt, form, -0.0085f, -0.0125f, 0.0036f);
                    LashLine(sculpt, form, 0.02f, 1f, 0.0024f, 0.0054f, 0.001f, CharacterLook.lash);
                    Lash(sculpt, form, 0.95f, 0.026f, 1.05f, 0.0042f);
                    Lash(sculpt, form, 0.84f, 0.027f, 0.7f, 0.0042f);
                    Lash(sculpt, form, 0.68f, 0.024f, 0.38f, 0.0038f);
                    Lash(sculpt, form, 0.5f, 0.019f, 0.12f, 0.0034f);
                    return;
                case 8:
                    form = Form(side, 0.078f, 0.035f, 0.034f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, 0f, -0.002f, 0.0205f, 1.05f, 0.011f);
                    Spark(sculpt, form, 0.006f, 0.0045f, 0.0042f);
                    Lid(sculpt, form, 0.013f, 0.005f, 0f, 0.0055f, true, CharacterLook.eyelid, CharacterLook.eyelidEdge);
                    Lid(sculpt, form, -0.017f, -0.019f, -0.003f, 0.0055f, false, CharacterLook.eyelid, CharacterLook.eyelidEdge);
                    LashLine(sculpt, form, 0.1f, 0.94f, 0.001f, 0.0026f, -0.0004f, CharacterLook.eyelidEdge, t => form.Lower(t) - 0.0125f);
                    return;
                case 9:
                    Feature(sculpt, x, eyeHeight, new Vector3(0.0165f, 0.009f, 0.0205f), 0.0065f, 0f, Eyes, rim);
                    Feature(sculpt, x, eyeHeight, new Vector3(0.0125f, 0.0085f, 0.0155f), 0.0078f, 0f, Eyes, CharacterLook.pupil);
                    Feature(sculpt, x + 0.0055f, eyeHeight + 0.0065f, new Vector3(0.0046f, 0.005f, 0.005f), 0.009f, 0f, Eyes, CharacterLook.white);
                    return;
                case 10:
                    form = Form(side, 0.084f, 0.035f, 0.028f, 9f, 0.7f, 0.0095f);
                    Sclera(sculpt, form, rim);
                    Coin(sculpt, form, -0.001f, 0f, 0.035f, 0.029f, 0.001f, iris);
                    Coin(sculpt, form, -0.001f, 0.001f, 0.0058f, 0.026f, 0.002f, CharacterLook.pupil);
                    Spark(sculpt, form, 0.0105f, 0.0105f, 0.0052f);
                    LashLine(sculpt, form, 0f, 1.04f, 0.0024f, 0.0048f, 0.002f, CharacterLook.lash);
                    return;
                case 11:
                    form = Form(side, 0.074f, 0.053f, 0.046f, 0f, 0.42f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.002f, -0.003f, 0.0275f, 1.45f, 0.0165f);
                    Coin(sculpt, form, -0.002f, -0.0225f, 0.0165f, 0.0125f, 0.004f, iris);
                    Spark(sculpt, form, 0.0095f, 0.017f, 0.0092f, 0.0052f);
                    Spark(sculpt, form, -0.0085f, -0.017f, 0.0052f, 0.0052f);
                    Spark(sculpt, form, 0.0125f, -0.004f, 0.003f, 0.0052f);
                    LashLine(sculpt, form, 0.02f, 0.98f, 0.003f, 0.0062f, 0.001f, CharacterLook.lash);
                    Lash(sculpt, form, 0.94f, 0.02f, 0.95f, 0.0046f);
                    return;
                case 12:
                    Feature(sculpt, x, eyeHeight + 0.004f, new Vector3(0.045f, 0.041f, 0.047f), 0.031f, 0f, Eyes, CharacterLook.eyeWhite);
                    Feature(sculpt, x + side * 0.002f, eyeHeight + 0.003f, new Vector3(0.0205f, 0.012f, 0.021f), 0.0335f, 0f, Eyes, rim);
                    Feature(sculpt, x + side * 0.002f, eyeHeight + 0.003f, new Vector3(0.0165f, 0.011f, 0.017f), 0.0346f, 0f, Eyes, iris);
                    Feature(sculpt, x + side * 0.002f, eyeHeight + 0.003f, new Vector3(0.0092f, 0.009f, 0.0095f), 0.0358f, 0f, Eyes, CharacterLook.pupil);
                    Feature(sculpt, x + side * 0.002f + 0.0065f, eyeHeight + 0.012f, new Vector3(0.0046f, 0.006f, 0.0048f), 0.0362f, 0f, Eyes, CharacterLook.white);
                    return;
                case 13:
                    Stroke(sculpt, 0.0016f, 0.0052f, Eyes, CharacterLook.lash, x - 0.036f, eyeHeight - 0.012f, 0.0034f, x - 0.028f, eyeHeight + 0.002f, 0.0052f, x - 0.015f, eyeHeight + 0.0125f, 0.0062f, x, eyeHeight + 0.0165f, 0.0064f, x + 0.015f, eyeHeight + 0.0125f, 0.0062f, x + 0.028f, eyeHeight + 0.002f, 0.0052f, x + 0.036f, eyeHeight - 0.012f, 0.0034f);
                    return;
                case 19:
                    form = Form(side, 0.083f, 0.037f, 0.0305f, 5f, 0.62f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.0015f, 0f, 0.0255f, 1.14f, 0.0135f);
                    Spark(sculpt, form, 0.0088f, 0.0125f, 0.0064f);
                    Spark(sculpt, form, -0.0078f, -0.0115f, 0.0032f);
                    LashLine(sculpt, form, 0.03f, 1.03f, 0.0018f, 0.0046f, 0.0018f, CharacterLook.lash);
                    LashLine(sculpt, form, 0.2f, 0.88f, 0.0006f, 0.0012f, 0.001f, CharacterLook.eyelidEdge, t => form.Upper(t) + 0.0095f);
                    Lash(sculpt, form, 0.97f, 0.0165f, 1.15f, 0.0036f);
                    Lash(sculpt, form, 0.87f, 0.0135f, 0.85f, 0.003f);
                    return;
                case 14:
                    form = Form(side, 0.086f, 0.05f, 0.047f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.003f, 0f, 0.0125f, 1.04f, 0.0058f);
                    Spark(sculpt, form, 0.0045f, 0.0055f, 0.003f);
                    LashLine(sculpt, form, 0.05f, 0.95f, 0.0012f, 0.0026f, 0.0006f, CharacterLook.eyelidEdge);
                    LashLine(sculpt, form, 0.05f, 0.95f, 0.001f, 0.002f, 0.0006f, CharacterLook.eyelidEdge, t => form.Lower(t));
                    return;
                case 15:
                    form = Form(side, 0.08f, 0.034f, 0.03f, 6f, 0.62f, 0.0095f);
                    Sclera(sculpt, form, CharacterLook.white);
                    LashLine(sculpt, form, 0f, 1.02f, 0.0024f, 0.0046f, 0.001f, CharacterLook.lash);
                    LashLine(sculpt, form, 0.05f, 0.98f, 0.0012f, 0.0024f, 0.0006f, CharacterLook.lash, t => form.Lower(t));
                    return;
                case 16:
                    form = Form(side, 0.08f, 0.044f, 0.042f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Pupils(sculpt, form, -0.001f, 0f, 0.0305f, 1.08f, 0f);
                    Emblem(sculpt, form, StarOutline(0.0225f, 0.0095f), CharacterLook.starEye);
                    Spark(sculpt, form, 0.0125f, 0.016f, 0.0046f, 0.0058f);
                    LashLine(sculpt, form, 0.05f, 0.95f, 0.0022f, 0.0046f, 0.0008f, CharacterLook.lash);
                    return;
                case 17:
                    form = Form(side, 0.08f, 0.044f, 0.042f);
                    Sclera(sculpt, form, CharacterLook.eyeWhite);
                    Emblem(sculpt, form, HeartOutline(0.0275f), CharacterLook.heart);
                    Spark(sculpt, form, 0.011f, 0.013f, 0.0056f, 0.0058f);
                    LashLine(sculpt, form, 0.05f, 0.95f, 0.0022f, 0.0046f, 0.0008f, CharacterLook.lash);
                    return;
                case 18:
                    Stroke(sculpt, 0.0018f, 0.005f, Eyes, CharacterLook.lash, x - 0.026f, eyeHeight - 0.026f, 0.0052f, x, eyeHeight, 0.0066f, x + 0.026f, eyeHeight + 0.026f, 0.0052f);
                    Stroke(sculpt, 0.0018f, 0.005f, Eyes, CharacterLook.lash, x + 0.026f, eyeHeight - 0.026f, 0.0052f, x, eyeHeight, 0.0066f, x - 0.026f, eyeHeight + 0.026f, 0.0052f);
                    return;
                default:
                    Feature(sculpt, x, eyeHeight, new Vector3(0.031f, 0.0115f, 0.04f), 0.0055f, 0f, Eyes, iris);
                    Feature(sculpt, x - side * 0.002f, eyeHeight - 0.004f, new Vector3(0.019f, 0.0105f, 0.026f), 0.0075f, 0f, Eyes, CharacterLook.pupil);
                    Feature(sculpt, x + 0.011f, eyeHeight + 0.013f, new Vector3(0.009f, 0.006f, 0.0095f), 0.0089f, 0f, Eyes, CharacterLook.white);
                    return;
            }
        }

        static List<Vector2> StarOutline(float radius, float inner)
        {
            var points = new List<Vector2>();
            for (int i = 0; i < 10; i++)
            {
                float angle = (90f + i * 36f) * Mathf.Deg2Rad;
                points.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (i % 2 == 0 ? radius : inner));
            }
            return points;
        }

        static List<Vector2> HeartOutline(float size)
        {
            var points = new List<Vector2>();
            for (int i = 0; i < 22; i++)
            {
                float t = i / 22f * Mathf.PI * 2f;
                float s = Mathf.Sin(t);
                points.Add(new Vector2(16f * s * s * s, 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t) + 1f) * (size / 17f));
            }
            return points;
        }

        static void Emblem(Sculpt sculpt, EyeForm form, List<Vector2> outline, int slot)
        {
            int count = outline.Count;
            var low = new int[count];
            var high = new int[count];
            for (int i = 0; i < count; i++)
            {
                low[i] = sculpt.Add(form.Point(outline[i].x, outline[i].y, 0f), Eyes);
                high[i] = sculpt.Add(form.Point(outline[i].x * 0.94f, outline[i].y * 0.94f, 0.0048f), Eyes);
            }
            Vector3 interior = form.Point(0f, 0f, -0.05f);
            int center = sculpt.Add(form.Point(0f, 0f, 0.0056f), Eyes);
            Shapes.BridgeAround(sculpt, low, high, interior, slot);
            sculpt.Fan(high, center, interior, slot);
        }

        public static void BuildBrows(Sculpt sculpt, int style)
        {
            const int slot = CharacterLook.brow;
            const float e = eyeSpacing;
            const float b = browHeight;
            for (int s = 0; s < 2; s++)
            {
                float k = s == 0 ? -1f : 1f;
                switch (style)
                {
                    case 1:
                        Feature(sculpt, k * (e + 0.002f), b + 0.009f, new Vector3(0.036f, 0.0115f, 0.0105f), 0.0062f, k * -9f, Head, slot);
                        break;
                    case 2:
                        Feature(sculpt, k * (e - 0.004f), b - 0.005f, new Vector3(0.036f, 0.0115f, 0.0105f), 0.0062f, k * 21f, Head, slot);
                        break;
                    case 3:
                        Stroke(sculpt, 0.0015f, 0.0095f, Head, slot, k * 0.044f, b + 0.002f, 0.0115f, k * 0.062f, b + 0.005f, 0.0135f, k * 0.088f, b + 0.008f, 0.0135f, k * 0.112f, b + 0.004f, 0.011f, k * 0.132f, b - 0.007f, 0.0052f);
                        break;
                    case 4:
                        Stroke(sculpt, 0.001f, 0.0042f, Head, slot, k * 0.05f, b - 0.003f, 0.0042f, k * 0.07f, b + 0.008f, 0.0048f, k * 0.092f, b + 0.0145f, 0.0044f, k * 0.114f, b + 0.0095f, 0.0036f, k * 0.132f, b - 0.004f, 0.0016f);
                        break;
                    case 5:
                        if (s == 0) Stroke(sculpt, 0.0014f, 0.0082f, Head, slot, -0.13f, b - 0.006f, 0.0052f, -0.106f, b + 0.0045f, 0.0098f, -0.07f, b + 0.006f, 0.0112f, -0.032f, b - 0.001f, 0.0098f, 0f, b - 0.005f, 0.0086f, 0.032f, b - 0.001f, 0.0098f, 0.07f, b + 0.006f, 0.0112f, 0.106f, b + 0.0045f, 0.0098f, 0.13f, b - 0.006f, 0.0052f);
                        break;
                    case 6:
                        Stroke(sculpt, 0.0015f, 0.0078f, Head, slot, k * 0.046f, b + 0.016f, 0.0092f, k * 0.068f, b + 0.0105f, 0.0098f, k * 0.092f, b + 0.003f, 0.0084f, k * 0.122f, b - 0.008f, 0.0046f);
                        break;
                    case 7:
                        Stroke(sculpt, 0.0015f, 0.0078f, Head, slot, k * 0.048f, b + 0.001f, 0.0092f, k * 0.068f, b + 0.0065f, 0.0102f, k * 0.09f, b + 0.0085f, 0.0098f);
                        if (s == 0) Stroke(sculpt, 0.0015f, 0.0078f, Head, slot, k * 0.09f, b + 0.0085f, 0.0098f, k * 0.114f, b + 0.0045f, 0.0082f, k * 0.132f, b - 0.005f, 0.0042f);
                        else Stroke(sculpt, 0.0015f, 0.0078f, Head, slot, k * 0.107f, b + 0.0065f, 0.0088f, k * 0.12f, b + 0.0025f, 0.0076f, k * 0.134f, b - 0.0055f, 0.004f);
                        break;
                    case 8:
                        Stroke(sculpt, 0.0015f, 0.0075f, Head, slot, k * 0.046f, b + 0.0015f, 0.0082f, k * 0.074f, b + 0.0025f, 0.0088f, k * 0.102f, b + 0.0025f, 0.0082f, k * 0.13f, b + 0.0005f, 0.0062f);
                        break;
                    case 9:
                        for (int i = 0; i < 6; i++)
                        {
                            float t = i / 5f;
                            float x = Mathf.Lerp(0.046f, 0.126f, t);
                            float y = b + 0.004f + 0.007f * Mathf.Sin(t * Mathf.PI);
                            Stroke(sculpt, 0.003f, 0.0105f, Head, i % 2 == 0 ? slot : CharacterLook.browShade, k * (x - 0.007f), y - 0.009f, 0.0095f, k * (x + 0.002f), y + 0.002f, 0.0098f, k * (x + 0.0145f + t * 0.004f), y + 0.0145f - t * 0.009f, 0.0024f);
                        }
                        break;
                    case 10:
                        if (s == 0) Stroke(sculpt, 0.0015f, 0.0082f, Head, slot, k * 0.048f, b + 0.012f, 0.0088f, k * 0.068f, b + 0.024f, 0.0102f, k * 0.092f, b + 0.029f, 0.0098f, k * 0.116f, b + 0.02f, 0.0076f, k * 0.134f, b + 0.004f, 0.0036f);
                        else Stroke(sculpt, 0.0015f, 0.0082f, Head, slot, k * 0.044f, b - 0.012f, 0.0092f, k * 0.068f, b - 0.0065f, 0.0104f, k * 0.094f, b - 0.0015f, 0.0096f, k * 0.128f, b + 0.001f, 0.0046f);
                        break;
                    case 11:
                        Feature(sculpt, k * 0.066f, b + 0.028f, new Vector3(0.0165f, 0.009f, 0.0125f), 0.0056f, 0f, Head, slot);
                        break;
                    case 12:
                        Stroke(sculpt, 0.0015f, 0.0075f, Head, slot, k * 0.042f, b - 0.007f, 0.0072f, k * 0.076f, b + 0.0115f, 0.0082f, k * 0.079f, b - 0.0015f, 0.0076f, k * 0.108f, b + 0.0155f, 0.0074f, k * 0.111f, b + 0.0035f, 0.0062f, k * 0.14f, b + 0.0165f, 0.0022f);
                        break;
                    case 13:
                        break;
                    case 14:
                        Stroke(sculpt, 0.0012f, 0.0052f, Head, slot, k * 0.05f, b + 0.002f, 0.005f, k * 0.07f, b + 0.0085f, 0.0064f, k * 0.092f, b + 0.0115f, 0.0058f, k * 0.112f, b + 0.0075f, 0.0044f, k * 0.128f, b - 0.0015f, 0.0018f);
                        break;
                    default:
                        Feature(sculpt, k * (e + 0.002f), b, new Vector3(0.036f, 0.0115f, 0.0105f), 0.0062f, k * 3f, Head, slot);
                        break;
                }
            }
        }

        static Vector3 Mid(float y, float forward, float x = 0f)
        {
            Vector3 front = CharacterBody.HeadFront(x, y);
            return new Vector3(x, y, front.z + forward);
        }

        static void Bridge(Sculpt sculpt, int slot, params float[] steps)
        {
            int count = steps.Length / 5;
            var path = new List<Vector3>();
            var side = new List<float>();
            var front = new List<float>();
            for (int i = 0; i < count; i++)
            {
                path.Add(Mid(steps[i * 5], steps[i * 5 + 1], steps[i * 5 + 2]));
                side.Add(steps[i * 5 + 3]);
                front.Add(steps[i * 5 + 4]);
            }
            Shapes.Loft(sculpt, path, side, front, 10, Head, slot, Vector3.forward, 2.2f);
        }

        static void Nostril(Sculpt sculpt, float x, float y, float forward, Vector3 radii, int slot)
        {
            for (int k = -1; k <= 1; k += 2) Shapes.Ellipsoid(sculpt, Mid(y, forward) + new Vector3(k * x, 0f, 0f), radii, Quaternion.identity, 6, 10, Head, slot);
        }

        public static void BuildNose(Sculpt sculpt, int style)
        {
            const int slot = CharacterLook.noseSkin;
            const float n = noseHeight;
            switch (style)
            {
                case 1:
                    Shapes.Ellipsoid(sculpt, Mid(n + 0.026f, 0.001f), new Vector3(0.0155f, 0.026f, 0.014f), Quaternion.identity, 6, 10, Head, slot);
                    Shapes.Ellipsoid(sculpt, Mid(n - 0.001f, 0.0145f), new Vector3(0.031f, 0.0275f, 0.0285f), Quaternion.identity, 8, 12, Head, slot);
                    Nostril(sculpt, 0.0245f, n - 0.0062f, 0.0065f, new Vector3(0.0152f, 0.0142f, 0.0185f), slot);
                    return;
                case 2:
                    Bridge(sculpt, slot, n + 0.054f, -0.006f, 0f, 0.0085f, 0.0085f, n + 0.034f, 0.0085f, 0f, 0.0115f, 0.0125f, n + 0.012f, 0.0205f, 0f, 0.0145f, 0.0165f, n - 0.0095f, 0.0305f, 0f, 0.0185f, 0.0195f, n - 0.0265f, 0.0285f, 0f, 0.0165f, 0.0155f);
                    Nostril(sculpt, 0.0138f, n - 0.0145f, 0.0125f, new Vector3(0.0098f, 0.0098f, 0.0175f), slot);
                    return;
                case 3:
                    Bridge(sculpt, slot, n + 0.05f, -0.006f, 0f, 0.0085f, 0.0085f, n + 0.026f, 0.0035f, 0f, 0.0105f, 0.0105f, n + 0.0085f, 0.0125f, 0f, 0.0135f, 0.0125f, n + 0.0035f, 0.0265f, 0f, 0.0155f, 0.0125f, n + 0.0065f, 0.0375f, 0f, 0.0125f, 0.0095f);
                    Nostril(sculpt, 0.0098f, n + 0.0005f, 0.0125f, new Vector3(0.0088f, 0.0084f, 0.0155f), slot);
                    return;
                case 4:
                    Bridge(sculpt, slot, n + 0.062f, -0.006f, 0f, 0.0085f, 0.0085f, n + 0.046f, 0.0125f, 0f, 0.0115f, 0.0125f, n + 0.027f, 0.0275f, 0f, 0.0125f, 0.0135f, n + 0.004f, 0.0335f, 0f, 0.0135f, 0.0145f, n - 0.0165f, 0.0315f, 0f, 0.0125f, 0.0125f, n - 0.0265f, 0.0225f, 0f, 0.0085f, 0.0085f);
                    Nostril(sculpt, 0.0105f, n - 0.0115f, 0.0145f, new Vector3(0.0088f, 0.0098f, 0.0175f), slot);
                    return;
                case 5:
                    Shapes.Ellipsoid(sculpt, Mid(n + 0.022f, 0f), new Vector3(0.0175f, 0.026f, 0.0125f), Quaternion.identity, 6, 10, Head, slot);
                    Shapes.Ellipsoid(sculpt, Mid(n, 0.0085f), new Vector3(0.0265f, 0.0205f, 0.0215f), Quaternion.identity, 7, 12, Head, slot);
                    Nostril(sculpt, 0.0268f, n - 0.0032f, 0.0035f, new Vector3(0.0198f, 0.0158f, 0.0185f), slot);
                    return;
                case 6:
                    Bridge(sculpt, slot, n + 0.06f, -0.006f, 0f, 0.0055f, 0.0065f, n + 0.038f, 0.0045f, 0f, 0.0072f, 0.0095f, n + 0.013f, 0.0145f, 0f, 0.0088f, 0.0115f, n - 0.0055f, 0.0215f, 0f, 0.0112f, 0.0118f, n - 0.0135f, 0.0145f, 0f, 0.0085f, 0.0075f);
                    Nostril(sculpt, 0.0078f, n - 0.0082f, 0.0085f, new Vector3(0.0066f, 0.0068f, 0.0115f), slot);
                    return;
                case 7:
                    Bridge(sculpt, slot, n + 0.056f, -0.006f, 0f, 0.0105f, 0.0095f, n + 0.036f, 0.0085f, 0.0075f, 0.0135f, 0.0125f, n + 0.017f, 0.0125f, -0.0055f, 0.0135f, 0.0125f, n - 0.0025f, 0.0185f, 0.0015f, 0.0195f, 0.0165f, n - 0.0145f, 0.0125f, 0.0015f, 0.0145f, 0.0115f);
                    Nostril(sculpt, 0.0165f, n - 0.0078f, 0.0065f, new Vector3(0.0115f, 0.0108f, 0.0145f), slot);
                    return;
                case 8:
                    Shapes.Ellipsoid(sculpt, Mid(n + 0.0015f, 0.0205f), new Vector3(0.0375f, 0.0355f, 0.0335f), Quaternion.identity, 9, 14, Head, slot);
                    return;
                case 9:
                    Bridge(sculpt, slot, n + 0.034f, -0.007f, 0f, 0.0125f, 0.0145f, n + 0.0165f, 0.0125f, 0f, 0.0165f, 0.0175f, n + 0.0045f, 0.0355f, 0f, 0.0132f, 0.0135f, n - 0.0055f, 0.0575f, 0f, 0.0085f, 0.0088f, n - 0.0155f, 0.0735f, 0f, 0.0035f, 0.0036f);
                    Nostril(sculpt, 0.0112f, n + 0.0015f, 0.0085f, new Vector3(0.0092f, 0.0092f, 0.0165f), slot);
                    Shapes.Ellipsoid(sculpt, Mid(n + 0.0145f, 0.0345f) + new Vector3(0.0105f, 0f, 0f), new Vector3(0.0052f, 0.0052f, 0.0052f), Quaternion.identity, 5, 8, Head, CharacterLook.skinDeep);
                    return;
                case 10:
                    Shapes.Ellipsoid(sculpt, Mid(n + 0.0015f, 0.0015f), new Vector3(0.0385f, 0.0175f, 0.0125f), Quaternion.identity, 7, 14, Head, slot);
                    for (int k = -1; k <= 1; k += 2) Feature(sculpt, k * 0.0125f, n - 0.0065f, new Vector3(0.0056f, 0.005f, 0.0036f), 0.0132f, k * 14f, Head, CharacterLook.skinDeep);
                    return;
                case 11:
                    for (int k = -1; k <= 1; k += 2) Feature(sculpt, k * 0.0078f, n, new Vector3(0.0032f, 0.004f, 0.0078f), 0.0014f, k * -16f, Head, CharacterLook.skinDeep);
                    return;
                default:
                    Shapes.Ellipsoid(sculpt, CharacterBody.HeadFront(0f, n) + new Vector3(0f, 0f, 0.008f), new Vector3(0.027f, 0.022f, 0.02f), Quaternion.identity, 7, 12, Head, slot);
                    return;
            }
        }

        static float SmileLift(float s) => 0.0055f * (2f * s - 1f) * (2f * s - 1f);

        public static void BuildMouth(Sculpt sculpt, int style)
        {
            const float m = mouthHeight;
            const int line = CharacterLook.mouthLine;
            switch (style)
            {
                case 1:
                    OpenSmile(sculpt);
                    Feature(sculpt, 0f, m - 0.015f, new Vector3(0.022f, 0.0065f, 0.01f), 0.0063f, 0f, Head, CharacterLook.tongue);
                    Feature(sculpt, 0f, m + 0.0075f, new Vector3(0.03f, 0.005f, 0.0045f), 0.0061f, 0f, Head, CharacterLook.teeth);
                    return;
                case 2:
                    Line(sculpt, line, 0.031f, 0.006f, 0.0045f, x => -0.004f + 0.009f * Mathf.Cos(x * Mathf.PI * 0.5f));
                    return;
                case 3:
                    Line(sculpt, line, 0.044f, 0.0058f, 0.0042f, x => -0.006f + 0.0155f * x * x);
                    for (int k = -1; k <= 1; k += 2) Stroke(sculpt, 0.0008f, 0.0036f, Head, line, k * 0.0425f, m + 0.0055f, 0.0024f, k * 0.0475f, m + 0.0115f, 0.0044f, k * 0.0475f, m + 0.0175f, 0.0022f);
                    return;
                case 4:
                    Line(sculpt, line, 0.038f, 0.0058f, 0.0036f, x => -0.002f - 0.003f * x + 0.0065f * x * x - Mathf.Max(0f, -x) * 0.0095f * x);
                    Stroke(sculpt, 0.0008f, 0.0036f, Head, line, -0.0375f, m + 0.0165f, 0.0026f, -0.0435f, m + 0.0195f, 0.0042f, -0.0465f, m + 0.0265f, 0.002f);
                    return;
                case 5:
                    Line(sculpt, line, 0.036f, 0.0058f, 0.0042f, x => 0.006f - 0.0165f * x * x);
                    Stroke(sculpt, 0.0004f, 0.0026f, Head, CharacterLook.lip, -0.012f, m - 0.018f, 0.0014f, 0f, m - 0.0205f, 0.0032f, 0.012f, m - 0.018f, 0.0014f);
                    return;
                case 6:
                    Oval(sculpt, 0f, m - 0.006f, 0.0225f, 0.0285f, 0.0038f, CharacterLook.lipLow);
                    Oval(sculpt, 0f, m - 0.006f, 0.0162f, 0.0218f, 0.0052f, CharacterLook.mouth);
                    Feature(sculpt, 0f, m - 0.0185f, new Vector3(0.0105f, 0.005f, 0.0065f), 0.0068f, 0f, Head, CharacterLook.tongue);
                    return;
                case 7:
                    Line(sculpt, line, 0.04f, 0.0058f, 0.0042f, x => 0.001f + 0.0075f * x * x);
                    for (int k = -1; k <= 1; k += 2) Tooth(sculpt, k * 0.0086f, m - 0.0095f, 0.0079f, 0.0125f, 0.0088f, CharacterLook.teeth);
                    return;
                case 8:
                    OpenSmile(sculpt);
                    Feature(sculpt, 0f, m - 0.0155f, new Vector3(0.021f, 0.0065f, 0.0088f), 0.0063f, 0f, Head, CharacterLook.tongue);
                    for (int i = -2; i <= 2; i++)
                    {
                        if (i != 1) Tooth(sculpt, i * 0.0122f, m + 0.0045f - Mathf.Abs(i) * 0.0006f, 0.0055f, 0.0062f, 0.0074f, CharacterLook.teeth);
                    }
                    Tooth(sculpt, -0.0085f, m - 0.0152f, 0.005f, 0.0046f, 0.0076f, CharacterLook.teeth);
                    return;
                case 9:
                    Line(sculpt, line, 0.041f, 0.0058f, 0.0042f, x => -0.001f + 0.0105f * x * x);
                    Relief(sculpt, 0.0035f, m - 0.002f, 0.0305f, s => 0.0015f, s => -0.036f * Arch(s, 0.42f), 0.0125f, 0.34f, 10, 8, Head, CharacterLook.tongue);
                    Stroke(sculpt, 0.0118f, 0.0018f, Head, CharacterLook.lip, 0.0035f, m - 0.007f, 0.0008f, 0.0035f, m - 0.016f, 0.0017f, 0.0035f, m - 0.026f, 0.0008f);
                    return;
                case 10:
                    Feature(sculpt, 0f, m + 0.0075f, new Vector3(0.0165f, 0.0135f, 0.0095f), 0.0118f, 0f, Head, CharacterLook.lipLow);
                    Feature(sculpt, 0f, m - 0.0085f, new Vector3(0.0152f, 0.0145f, 0.0102f), 0.0128f, 0f, Head, CharacterLook.lipLow);
                    Stroke(sculpt, 0.0112f, 0.0018f, Head, CharacterLook.mouth, -0.0092f, m - 0.0005f, 0.0012f, 0f, m - 0.0006f, 0.0021f, 0.0092f, m - 0.0005f, 0.0012f);
                    return;
                case 11:
                    Relief(sculpt, 0f, m + 0.0008f, 0.074f, s => Arch(s, 1f) * (0.0168f - 0.0052f * Mathf.Exp(-(s - 0.5f) * (s - 0.5f) / 0.0052f)), s => -0.001f, 0.0098f, 0.45f, 14, 5, Head, CharacterLook.lipLow);
                    Relief(sculpt, 0f, m - 0.0012f, 0.064f, s => 0.001f, s => -0.0205f * Arch(s, 0.72f), 0.0122f, 0.45f, 14, 5, Head, CharacterLook.lipLow);
                    Stroke(sculpt, 0.0062f, 0.0026f, Head, CharacterLook.mouth, -0.0355f, m + 0.0018f, 0.0009f, -0.018f, m - 0.0004f, 0.0019f, 0f, m - 0.0012f, 0.0021f, 0.018f, m - 0.0004f, 0.0019f, 0.0355f, m + 0.0018f, 0.0009f);
                    return;
                case 12:
                    Line(sculpt, line, 0.04f, 0.0058f, 0.0042f, x => -0.001f + 0.0085f * x * x);
                    for (int k = -1; k <= 1; k += 2) Stroke(sculpt, 0.0028f, 0.0048f, Head, CharacterLook.teeth, k * 0.0205f, m - 0.0005f, 0.0058f, k * 0.0205f, m - 0.0095f, 0.0046f, k * 0.02f, m - 0.0205f, 0.0008f);
                    return;
                case 13:
                case 14:
                    int metal = style == 14 ? CharacterLook.jewel : CharacterLook.teeth;
                    Box(sculpt, 0f, m, 0.0445f, 0.0168f, 0.0034f, CharacterLook.mouth);
                    for (int row = 0; row < 2; row++)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            float x = (i - 2.5f) * 0.0132f;
                            int slot = style == 13 ? CharacterLook.teeth : row == 0 && (i == 1 || i == 4) || row == 1 ? metal : CharacterLook.teeth;
                            Tooth(sculpt, x, m + (row == 0 ? 0.0066f : -0.0066f), 0.0058f, 0.0058f, 0.0058f, slot);
                        }
                    }
                    return;
                case 16:
                    Relief(sculpt, 0f, m + 0.0008f, 0.05f, s => Arch(s, 1f) * (0.0098f - 0.003f * Mathf.Exp(-(s - 0.5f) * (s - 0.5f) / 0.006f)) + SmileLift(s), s => -0.001f + SmileLift(s), 0.0072f, 0.45f, 12, 5, Head, CharacterLook.lipLow);
                    Relief(sculpt, 0f, m - 0.0008f, 0.042f, s => 0.001f + SmileLift(s), s => -0.0122f * Arch(s, 0.72f) + SmileLift(s), 0.0086f, 0.45f, 12, 5, Head, CharacterLook.lipLow);
                    Stroke(sculpt, 0.0052f, 0.002f, Head, line, -0.0275f, m + 0.0062f, 0.0008f, -0.014f, m + 0.0014f, 0.0015f, 0f, m - 0.0002f, 0.0016f, 0.014f, m + 0.0014f, 0.0015f, 0.0275f, m + 0.0062f, 0.0008f);
                    return;
                case 15:
                    Line(sculpt, line, 0.034f, 0.0058f, 0.0042f, x => 0.001f + 0.0045f * x * x + 0.0025f * x);
                    Vector3 start = On(0.0145f, m, 0.0015f);
                    var stalk = new[] { start, start + new Vector3(0.014f, 0.0035f, 0.03f), start + new Vector3(0.036f, 0.004f, 0.058f), start + new Vector3(0.062f, -0.006f, 0.078f) };
                    Shapes.Tube(sculpt, stalk, new[] { 0.0021f, 0.002f, 0.0018f, 0.0016f }, 5, Head, CharacterLook.grassStalk, true, true, Vector3.up);
                    for (int i = 0; i < 5; i++)
                    {
                        Vector3 at = Vector3.Lerp(stalk[2], stalk[3], 0.42f + i * 0.16f) + new Vector3((i % 2 == 0 ? 1f : -1f) * 0.0026f, 0.0028f, 0f);
                        Shapes.Ellipsoid(sculpt, at, new Vector3(0.0036f, 0.0036f, 0.0068f), Quaternion.Euler(-14f, 40f + (i % 2 == 0 ? 16f : -16f), 0f), 5, 6, Head, CharacterLook.beadA);
                    }
                    return;
                default:
                    Line(sculpt, line, 0.026f, 0.0058f, 0.0046f, x => 0.004f * x * x);
                    return;
            }
        }

        static void Line(Sculpt sculpt, int slot, float half, float middle, float end, Func<float, float> height)
        {
            const int steps = 8;
            var path = new List<Vector3>();
            var radii = new List<float>();
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps * 2f - 1f;
                path.Add(On(t * half, mouthHeight + height(t), 0.0012f));
                radii.Add(Mathf.Lerp(middle, end, t * t));
            }
            Shapes.Tube(sculpt, path, radii, 8, Head, slot, true, true, Vector3.forward);
        }

        static void Oval(
            Sculpt sculpt,
            float x,
            float y,
            float radiusX,
            float radiusY,
            float lift,
            int slot
        )
        {
            Plate(sculpt, x, y, 20, k =>
            {
                float angle = k * Mathf.PI * 2f / 20f;
                return new Vector2(Mathf.Cos(angle) * radiusX, Mathf.Sin(angle) * radiusY);
            }, lift, slot);
        }

        static void Box(
            Sculpt sculpt,
            float x,
            float y,
            float halfX,
            float halfY,
            float lift,
            int slot
        )
        {
            Plate(sculpt, x, y, 24, k =>
            {
                float angle = k * Mathf.PI * 2f / 24f;
                return new Vector2(halfX * CharacterBody.Super(Mathf.Cos(angle), 4.5f), halfY * CharacterBody.Super(Mathf.Sin(angle), 4.5f));
            }, lift, slot);
        }

        static void Tooth(
            Sculpt sculpt,
            float x,
            float y,
            float halfX,
            float halfY,
            float lift,
            int slot
        )
        {
            Plate(sculpt, x, y, 12, k =>
            {
                float angle = (k + 0.5f) * Mathf.PI * 2f / 12f;
                return new Vector2(halfX * CharacterBody.Super(Mathf.Cos(angle), 4.2f), halfY * CharacterBody.Super(Mathf.Sin(angle), 4.2f));
            }, lift, slot);
        }

        static void Plate(
            Sculpt sculpt,
            float x,
            float y,
            int count,
            Func<int, Vector2> outline,
            float lift,
            int slot
        )
        {
            var low = new int[count];
            var high = new int[count];
            for (int k = 0; k < count; k++)
            {
                Vector2 p = outline(k);
                low[k] = sculpt.Add(On(x + p.x, y + p.y, -0.003f), Head);
                high[k] = sculpt.Add(On(x + p.x * 0.93f, y + p.y * 0.93f, lift), Head);
            }
            Vector3 interior = On(x, y, -0.05f);
            int center = sculpt.Add(On(x, y, lift + 0.0006f), Head);
            Shapes.BridgeAround(sculpt, low, high, interior, slot);
            sculpt.Fan(high, center, interior, slot);
        }

        static void OpenSmile(Sculpt sculpt)
        {
            const int steps = 14;
            float top = mouthHeight + 0.011f;
            var outline = new List<int>();
            var inner = new List<int>();
            for (int i = 0; i <= steps; i++)
            {
                float angle = Mathf.PI * i / steps;
                float x = -Mathf.Cos(angle) * 0.043f;
                float y = top - Mathf.Sin(angle) * 0.034f;
                outline.Add(sculpt.Add(On(x, y, -0.002f), Head));
                inner.Add(sculpt.Add(On(x * 0.82f, Mathf.Lerp(top, y, 0.82f), 0.0042f), Head));
            }
            int center = sculpt.Add(On(0f, top - 0.012f, 0.005f), Head);
            Vector3 interior = On(0f, top - 0.012f, -0.05f);
            for (int i = 0; i < steps; i++)
            {
                sculpt.QuadAround(outline[i], outline[i + 1], inner[i + 1], inner[i], interior, CharacterLook.mouthLine);
                sculpt.TriangleAround(inner[i], inner[i + 1], center, interior, CharacterLook.mouth);
            }
            sculpt.QuadAround(outline[steps], outline[0], inner[0], inner[steps], interior, CharacterLook.mouthLine);
            sculpt.TriangleAround(inner[steps], inner[0], center, interior, CharacterLook.mouth);
        }

        public static void BuildEars(Sculpt sculpt, int style, bool underHat)
        {
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                switch (style)
                {
                    case 1:
                        Ear(sculpt, side, 0.76f, 13f, angle => 1f);
                        break;
                    case 2:
                        Ear(sculpt, side, 1.36f, 20f, angle => 1f);
                        break;
                    case 3:
                        Ear(sculpt, side, 1.2f, underHat ? 24f : 52f, angle => 1f);
                        break;
                    case 4:
                        Ear(sculpt, side, 1.02f, 18f, angle => 1f + (underHat ? 0.3f : 0.62f) * Spike(angle, underHat ? 205f : 238f, 24f));
                        break;
                    case 5:
                        Ear(sculpt, side, 1.02f, underHat ? 22f : 34f, angle => 1f + (underHat ? 1.1f : 1.95f) * Spike(angle, underHat ? 192f : 216f, 21f));
                        break;
                    case 6:
                        Ear(sculpt, side, 1f, 18f, angle => 1f + 0.85f * Spike(angle, 98f, 30f));
                        break;
                    case 7:
                        float cut = side;
                        Ear(sculpt, side, 1.06f, 18f, angle => 1f - (cut < 0f ? 0.5f : 0.16f) * Spike(angle, cut < 0f ? 226f : 176f, 15f));
                        break;
                    default:
                        Ear(sculpt, side, 1f, 16f, angle => 1f);
                        break;
                }
            }
        }

        static float Spike(float angle, float at, float width)
        {
            float d = Mathf.DeltaAngle(angle, at) / width;
            return Mathf.Exp(-d * d);
        }

        public static Vector3 EarPoint(float side, float back, float up, float outward, float scale, float flare)
        {
            Quaternion turn = Quaternion.Euler(0f, -side * flare, 0f);
            var hinge = new Vector3(side * 0.243f, 1.563f, 0.03f);
            return hinge + turn * new Vector3(side * outward, up * scale, -(0.036f + back) * scale);
        }

        static void Ear(Sculpt sculpt, float side, float scale, float flare, Func<float, float> shape)
        {
            const int sides = 20;
            float[] sizes = { 0.78f, 1f, 0.985f, 0.8f, 0.64f, 0.34f };
            float[] outs = { -0.016f, 0.008f, 0.0185f, 0.0195f, 0.0085f, 0.006f };
            int[] slots = { CharacterLook.skin, CharacterLook.skin, CharacterLook.skin, CharacterLook.skinShade, CharacterLook.skinShade };
            var rings = new int[sizes.Length][];
            for (int r = 0; r < sizes.Length; r++)
            {
                rings[r] = new int[sides];
                for (int k = 0; k < sides; k++)
                {
                    float degrees = k * 360f / sides;
                    float angle = degrees * Mathf.Deg2Rad;
                    float vertical = -Mathf.Sin(angle);
                    float reach = shape(degrees);
                    float size = r <= 3 ? sizes[r] * reach : sizes[r] * Mathf.Lerp(1f, reach, 0.55f);
                    float width = 0.0385f * (vertical < 0f ? Mathf.Lerp(1f, 0.74f, -vertical) : 1f);
                    float back = -Mathf.Cos(angle) * width * size;
                    float up = vertical * 0.0545f * size;
                    rings[r][k] = sculpt.Add(EarPoint(side, back, up, outs[r], scale, flare), Head);
                }
            }
            Vector3 inside = EarPoint(side, 0f, 0f, -0.05f, scale, flare);
            Vector3 outward = Quaternion.Euler(0f, -side * flare, 0f) * new Vector3(side, 0f, 0f);
            for (int r = 0; r + 1 < rings.Length; r++)
            {
                for (int k = 0; k < sides; k++)
                {
                    int next = (k + 1) % sides;
                    if (r < 2) sculpt.QuadAround(rings[r][k], rings[r][next], rings[r + 1][next], rings[r + 1][k], inside, slots[r]);
                    else sculpt.Quad(rings[r][k], rings[r][next], rings[r + 1][next], rings[r + 1][k], outward, slots[r]);
                }
            }
            int center = sculpt.Add(EarPoint(side, 0f, 0f, 0.0055f, scale, flare), Head);
            for (int k = 0; k < sides; k++) sculpt.Triangle(rings[5][k], rings[5][(k + 1) % sides], center, outward, CharacterLook.skinShade);
            Shapes.Ellipsoid(sculpt, EarPoint(side, -0.0235f, -0.0035f, 0.0125f, scale, flare), new Vector3(0.0085f, 0.0145f, 0.0105f) * scale, Quaternion.Euler(0f, -side * flare, 0f), 5, 8, Head, CharacterLook.skin);
        }
    }
}
