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

        public static void FacePoint(float x, float y, out Vector3 point, out Vector3 normal)
        {
            point = CharacterBody.HeadFront(x, y);
            Section section = CharacterBody.HeadAt(y);
            float ratio = Mathf.Clamp(x / section.width, -0.999f, 0.999f);
            float theta = Mathf.Asin(Mathf.Clamp(Mathf.Sign(ratio) * Mathf.Pow(Mathf.Abs(ratio), section.squareness / 2f), -1f, 1f));
            normal = CharacterBody.HeadNormal(theta, y);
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

        public static void Build(Sculpt sculpt, int variant)
        {
            Influence head = Influence.One(CharacterBody.head);
            Influence eyes = Influence.One(CharacterBody.eyes);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                float x = side * eyeSpacing;
                Feature(sculpt, x, eyeHeight, new Vector3(0.031f, 0.0115f, 0.04f), 0.0055f, 0f, eyes, CharacterLook.iris);
                Feature(sculpt, x - side * 0.002f, eyeHeight - 0.004f, new Vector3(0.019f, 0.0105f, 0.026f), 0.0075f, 0f, eyes, CharacterLook.pupil);
                Feature(sculpt, x + 0.011f, eyeHeight + 0.013f, new Vector3(0.009f, 0.006f, 0.0095f), 0.0089f, 0f, eyes, CharacterLook.white);
                Brow(sculpt, side, variant, head);
            }
            Mouth(sculpt, variant, head);
            if (variant != 1) return;
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                Feature(sculpt, side * 0.152f, 1.516f, new Vector3(0.03f, 0.008f, 0.017f), 0.0025f, 0f, head, CharacterLook.blush);
            }
        }

        static void Brow(Sculpt sculpt, float side, int variant, Influence head)
        {
            float raise = variant == 1 ? 0.009f : variant == 2 ? -0.005f : 0f;
            float tilt = variant == 1 ? -9f : variant == 2 ? 21f : 3f;
            float x = side * (eyeSpacing + (variant == 2 ? -0.004f : 0.002f));
            Feature(sculpt, x, browHeight + raise, new Vector3(0.036f, 0.0115f, 0.0105f), 0.0062f, side * tilt, head, CharacterLook.brow);
        }

        static void Mouth(Sculpt sculpt, int variant, Influence head)
        {
            switch (variant)
            {
                case 1:
                    OpenSmile(sculpt, head);
                    return;
                case 2:
                    var frown = new List<Vector3>();
                    for (int i = 0; i <= 6; i++)
                    {
                        float x = Mathf.Lerp(-0.031f, 0.031f, i / 6f);
                        float y = mouthHeight - 0.004f + 0.009f * Mathf.Cos(x / 0.031f * Mathf.PI * 0.5f);
                        FacePoint(x, y, out Vector3 point, out Vector3 normal);
                        frown.Add(point + normal * 0.0012f);
                    }
                    Shapes.Tube(sculpt, frown, new[] { 0.0045f, 0.0056f, 0.006f, 0.006f, 0.006f, 0.0056f, 0.0045f }, 6, head, CharacterLook.mouth, true, true, Vector3.forward);
                    return;
                default:
                    var line = new List<Vector3>();
                    for (int i = 0; i <= 4; i++)
                    {
                        float x = Mathf.Lerp(-0.026f, 0.026f, i / 4f);
                        float y = mouthHeight + 0.004f * (Mathf.Abs(x) / 0.026f) * (Mathf.Abs(x) / 0.026f);
                        FacePoint(x, y, out Vector3 point, out Vector3 normal);
                        line.Add(point + normal * 0.0012f);
                    }
                    Shapes.Tube(sculpt, line, new[] { 0.0046f, 0.0056f, 0.0058f, 0.0056f, 0.0046f }, 6, head, CharacterLook.mouth, true, true, Vector3.forward);
                    return;
            }
        }

        static void OpenSmile(Sculpt sculpt, Influence head)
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
                FacePoint(x, y, out Vector3 point, out Vector3 normal);
                outline.Add(sculpt.Add(point - normal * 0.002f, head));
                FacePoint(x * 0.82f, Mathf.Lerp(top, y, 0.82f), out Vector3 innerPoint, out Vector3 innerNormal);
                inner.Add(sculpt.Add(innerPoint + innerNormal * 0.0042f, head));
            }
            FacePoint(0f, top - 0.012f, out Vector3 middle, out Vector3 middleNormal);
            int center = sculpt.Add(middle + middleNormal * 0.005f, head);
            Vector3 interior = middle - middleNormal * 0.05f;
            for (int i = 0; i < steps; i++)
            {
                sculpt.QuadAround(outline[i], outline[i + 1], inner[i + 1], inner[i], interior, CharacterLook.mouth);
                sculpt.TriangleAround(inner[i], inner[i + 1], center, interior, CharacterLook.mouth);
            }
            sculpt.QuadAround(outline[steps], outline[0], inner[0], inner[steps], interior, CharacterLook.mouth);
            sculpt.TriangleAround(inner[steps], inner[0], center, interior, CharacterLook.mouth);
            Feature(sculpt, 0f, top - 0.026f, new Vector3(0.022f, 0.0065f, 0.01f), 0.0063f, 0f, head, CharacterLook.tongue);
            Feature(sculpt, 0f, top - 0.0035f, new Vector3(0.03f, 0.005f, 0.0045f), 0.0061f, 0f, head, CharacterLook.teeth);
        }
    }
}
