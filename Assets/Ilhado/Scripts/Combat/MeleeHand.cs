using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class MeleeHand
    {
        const int fingerSides = 8;
        const int palmSides = 14;
        const float fingerGap = 0.0187f;
        const float bendStart = -0.016f;
        const float bendEnd = 0.05f;

        static readonly float[] fingerHeights = { 0.0288f, 0.0097f, -0.0093f, -0.0274f };
        static readonly float[] fingerSizes = { 0.0099f, 0.0102f, 0.0098f, 0.0088f };
        static readonly float[] knuckleReach = { 0.0372f, 0.0392f, 0.0378f, 0.0348f };
        static readonly float[] fingerTurns = { 22f, 27f, 25f, 19f };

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
            Palm();
            for (int i = 0; i < fingerHeights.Length; i++) Finger(i, handle);
            Thumb(handle);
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

        void Palm()
        {
            int from = Ring(new Vector3(0.0182f, -0.0279f, -0.1126f), new Vector3(-0.155f, 0.25f, 0.95f), 0.0262f, 0.0254f, palmSides, 2.3f);
            from = Bridge(from, Ring(new Vector3(0.0105f, -0.0158f, -0.066f), new Vector3(-0.155f, 0.25f, 0.95f), 0.0268f, 0.0258f, palmSides, 2.3f), palmSides);
            from = Bridge(from, Ring(new Vector3(0.0078f, -0.0095f, -0.0455f), new Vector3(-0.04f, 0.2f, 0.97f), 0.0276f, 0.0276f, palmSides, 2.3f), palmSides);
            from = Bridge(from, Ring(new Vector3(0.0102f, -0.0042f, -0.0325f), new Vector3(0.12f, 0.08f, 1f), 0.0262f, 0.0322f, palmSides, 2.5f), palmSides);
            from = Bridge(from, Ring(new Vector3(0.0185f, -0.0006f, -0.0165f), new Vector3(0.3f, 0f, 1f), 0.0202f, 0.0366f, palmSides, 2.7f), palmSides);
            from = Bridge(from, Ring(new Vector3(0.0262f, 0.0006f, 0.0005f), new Vector3(0.25f, 0f, 1f), 0.0148f, 0.0378f, palmSides, 2.8f), palmSides);
            from = Bridge(from, Ring(new Vector3(0.0292f, 0.0008f, 0.0118f), new Vector3(0.05f, 0f, 1f), 0.0112f, 0.0364f, palmSides, 2.8f), palmSides);
            Cap(from, palmSides, new Vector3(0.0285f, 0.0008f, 0.0185f));
        }

        void Finger(int index, float handle)
        {
            float size = fingerSizes[index];
            float around = handle + size * 0.86f;
            Vector3 knuckle = At(fingerTurns[index], knuckleReach[index] - 0.003f);
            Vector3 first = At(74f + index * 1.5f, around * 1.24f);
            Vector3 second = At(143f - index * 2f, around * 1.2f);
            Vector3 third = At(203f - index * 3f, around * 1.04f);
            Vector3 tip = At(236f - index * 4f, around * 0.94f);
            float height = fingerHeights[index];
            Vector3 lift = Vector3.up * height;
            Vector3 root = new Vector3(0.0245f, height * 0.94f, -0.008f);
            int from = Ring(root, knuckle + lift - root, size * 0.8f, size * 0.86f, fingerSides, 2.2f);
            from = Bridge(from, Ring(Vector3.Lerp(root, knuckle + lift, 0.72f), knuckle + lift - root, size * 1.02f, size * 1.0f, fingerSides, 2.3f), fingerSides);
            from = Bridge(from, Ring(knuckle + lift, first - root, size * 1.24f, size * 1.08f, fingerSides, 2.2f), fingerSides);
            from = Limb(from, knuckle, first, lift, size, 0.98f, 1.06f);
            from = Limb(from, first, second, lift, size, 0.94f, 1.0f);
            from = Limb(from, second, third, lift, size, 0.9f, 0.9f);
            from = Bridge(from, Ring(tip + lift, tip - third, size * 0.62f, size * 0.68f, fingerSides, 2.1f), fingerSides);
            Cap(from, fingerSides, tip + lift + (tip - third).normalized * size * 0.34f);
        }

        int Limb(int from, Vector3 start, Vector3 end, Vector3 lift, float size, float waist, float joint)
        {
            Vector3 along = end - start;
            from = Bridge(from, Ring(start + along * 0.3f + lift, along, size * waist, size * waist, fingerSides, 2.3f), fingerSides);
            from = Bridge(from, Ring(start + along * 0.78f + lift, along, size * waist, size * waist, fingerSides, 2.3f), fingerSides);
            Vector3 turned = Vector3.Cross(end, Vector3.up) * -1f;
            Vector3 way = (along.normalized + turned.normalized * 0.7f).normalized;
            return Bridge(from, Ring(end + lift, way, size * joint, size, fingerSides, 2.3f), fingerSides);
        }

        void Thumb(float handle)
        {
            float outer = handle + 0.0265f;
            float open = Mathf.InverseLerp(0.004f, 0.015f, handle);
            Vector3 root = new Vector3(0.006f, 0.0095f, -0.038f);
            Vector3 ball = Vector3.Lerp(new Vector3(-0.0125f, 0.0225f, -0.0255f), new Vector3(-0.0135f, 0.0245f, -0.0265f), open);
            Vector3 bend = Vector3.Lerp(new Vector3(-0.0285f, 0.0205f, -0.0065f), new Vector3(-outer * 0.79f, 0.0295f, -0.0085f), open);
            Vector3 middle = Vector3.Lerp(new Vector3(-0.0315f, 0.0105f, 0.0135f), new Vector3(-outer * 0.9f, 0.0205f, 0.0125f), open);
            Vector3 tip = Vector3.Lerp(new Vector3(-0.0195f, 0.0025f, 0.0305f), new Vector3(-outer * 0.69f, 0.0095f, 0.0325f), open);
            int from = Ring(root, ball - root, 0.0125f, 0.0135f, fingerSides, 2.2f);
            from = Bridge(from, Ring(ball, bend - root, 0.0132f, 0.014f, fingerSides, 2.2f), fingerSides);
            from = Bridge(from, Ring(Vector3.Lerp(ball, bend, 0.6f), bend - ball, 0.0112f, 0.0116f, fingerSides, 2.2f), fingerSides);
            from = Bridge(from, Ring(bend, middle - ball, 0.0114f, 0.0117f, fingerSides, 2.2f), fingerSides);
            from = Bridge(from, Ring(Vector3.Lerp(bend, middle, 0.55f), middle - bend, 0.0101f, 0.0107f, fingerSides, 2.2f), fingerSides);
            from = Bridge(from, Ring(middle, tip - bend, 0.0098f, 0.0108f, fingerSides, 2.2f), fingerSides);
            from = Bridge(from, Ring(Vector3.Lerp(middle, tip, 0.72f), tip - middle, 0.0079f, 0.0092f, fingerSides, 2.2f), fingerSides);
            Cap(from, fingerSides, tip);
        }

        static Vector3 At(float turn, float reach) => new Vector3(Mathf.Cos(turn * Mathf.Deg2Rad) * reach, 0f, Mathf.Sin(turn * Mathf.Deg2Rad) * reach);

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
