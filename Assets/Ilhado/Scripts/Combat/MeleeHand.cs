using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class MeleeHand
    {
        const int palmSides = 28;
        const float bendStart = -0.016f;
        const float bendEnd = 0.05f;

        static readonly Vector3[] fistCenters = { new Vector3(0.0052f, -0.0045f, -0.031f), new Vector3(0.0036f, -0.0018f, -0.0185f), new Vector3(0.0028f, 0f, -0.004f), new Vector3(0.0024f, 0f, 0.014f), new Vector3(0.0024f, 0f, 0.0275f), new Vector3(0.0024f, 0f, 0.037f), new Vector3(0.0024f, 0f, 0.043f), new Vector3(0.0024f, 0f, 0.0464f) };
        static readonly Vector3[] fistSizes = { new Vector3(0.0314f, 0.0342f, 2.5f), new Vector3(0.0348f, 0.0394f, 2.7f), new Vector3(0.0368f, 0.042f, 2.8f), new Vector3(0.0372f, 0.0424f, 2.8f), new Vector3(0.0356f, 0.0406f, 2.7f), new Vector3(0.0316f, 0.0364f, 2.6f), new Vector3(0.0246f, 0.0294f, 2.5f), new Vector3(0.0142f, 0.0184f, 2.3f) };

        public readonly List<Vector3> points = new List<Vector3>(640);
        public readonly List<Vector3> normals = new List<Vector3>(640);
        public readonly List<int> corners = new List<int>(3200);

        public static float Bend(Vector3 point, int side, bool cloth = false)
        {
            Vector3 wrist = CharacterLook.viewWrist;
            Vector3 elbow = CharacterLook.viewElbow.normalized;
            wrist.x *= side;
            elbow.x *= side;
            float along = Vector3.Dot(point - wrist, elbow);
            float k = cloth ? Mathf.InverseLerp(-0.034f, 0.006f, along) : Mathf.InverseLerp(bendStart, bendEnd, along);
            return k * k * (3f - 2f * k);
        }

        public static bool Fist(Vector3 point, int side)
        {
            Vector3 wrist = CharacterLook.viewWrist;
            Vector3 elbow = CharacterLook.viewElbow.normalized;
            wrist.x *= side;
            elbow.x *= side;
            return Vector3.Dot(point - wrist, elbow) < 0.006f;
        }

        public MeleeHand(float handle, int side)
        {
            Mitten(handle);
            Thumb();
            Smooth();
            if (side > 0) return;
            for (int i = 0; i < points.Count; i++)
            {
                points[i] = Flip(points[i]);
                normals[i] = Flip(normals[i]);
            }
            for (int i = 0; i < corners.Count; i += 3) (corners[i], corners[i + 1]) = (corners[i + 1], corners[i]);
        }

        static Vector3 Flip(Vector3 value) => new Vector3(-value.x, value.y, value.z);

        void Mitten(float handle)
        {
            int from = Ring(new Vector3(0.0182f, -0.0279f, -0.1126f), new Vector3(-0.155f, 0.25f, 0.95f), 0.0262f, 0.0254f, palmSides, 2.3f);
            from = Bridge(from, Ring(new Vector3(0.0105f, -0.0158f, -0.066f), new Vector3(-0.155f, 0.25f, 0.95f), 0.0268f, 0.0258f, palmSides, 2.3f), palmSides);
            from = Bridge(from, Ring(new Vector3(0.0078f, -0.0095f, -0.0455f), new Vector3(-0.04f, 0.2f, 0.97f), 0.0276f, 0.0276f, palmSides, 2.3f), palmSides);
            float grow = Mathf.Max(1f, (handle + 0.0145f) / 0.037f);
            for (int i = 0; i < fistCenters.Length; i++)
            {
                if (i > 0 && i < 6) from = Fist(from, Vector3.Lerp(fistCenters[i - 1], fistCenters[i], 0.5f), Vector3.Lerp(fistSizes[i - 1], fistSizes[i], 0.5f), grow);
                from = Fist(from, fistCenters[i], fistSizes[i], grow);
            }
            Cap(from, palmSides, new Vector3(0.0024f, 0f, 0.0476f));
        }

        int Fist(int from, Vector3 center, Vector3 size, float grow) => Bridge(from, Ring(center, Vector3.forward, size.x * grow, size.y, palmSides, size.z), palmSides);

        void Thumb()
        {
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 point = points[i];
                if (point.x > -0.012f) continue;
                float high = (point.y - 0.0125f) / 0.0145f;
                float reach = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.036f, -0.01f, point.z)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.013f, 0.031f, point.z)));
                point.x -= 0.0075f * Mathf.Exp(-high * high) * reach;
                points[i] = point;
            }
        }

        int Ring(Vector3 center, Vector3 axis, float wide, float high, int sides, float power)
        {
            axis = axis.normalized;
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, axis).normalized;
            Vector3 across = Vector3.Cross(up, axis).normalized;
            int first = points.Count;
            float round = 2f / power;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                float x = Mathf.Cos(angle);
                float y = Mathf.Sin(angle);
                points.Add(center + across * (Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), round) * wide) + up * (Mathf.Sign(y) * Mathf.Pow(Mathf.Abs(y), round) * high));
            }
            return first;
        }

        int Bridge(int from, int to, int sides)
        {
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                Triangle(from + i, to + i, from + next);
                Triangle(from + next, to + i, to + next);
            }
            return to;
        }

        void Cap(int from, int sides, Vector3 tip)
        {
            points.Add(tip);
            for (int i = 0; i < sides; i++) Triangle(from + i, points.Count - 1, from + (i + 1) % sides);
        }

        void Triangle(int a, int b, int c)
        {
            corners.Add(a);
            corners.Add(c);
            corners.Add(b);
        }

        void Smooth()
        {
            for (int i = 0; i < points.Count; i++) normals.Add(Vector3.zero);
            for (int i = 0; i < corners.Count; i += 3)
            {
                Vector3 face = Vector3.Cross(points[corners[i + 1]] - points[corners[i]], points[corners[i + 2]] - points[corners[i]]);
                for (int k = 0; k < 3; k++) normals[corners[i + k]] += face;
            }
            for (int i = 0; i < normals.Count; i++) normals[i] = normals[i].normalized;
        }
    }
}
