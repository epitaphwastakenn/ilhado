using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        const int gasMask = 1;
        const float maskEdge = 1.33f;
        const float pressedHair = 0.004f;

        struct RigidPart
        {
            public int first;
            public int last;
            public Vector3 pivot;
        }

        static readonly Vector3[] maskPivots = { new Vector3(0f, 1.466f, 0.2246f), new Vector3(-0.1846f, 1.455f, 0.1682f), new Vector3(0.1846f, 1.455f, 0.1682f) };

        static readonly float[] headHeights = { 1.402f, 1.418f, 1.44f, 1.472f, 1.51f, 1.6f, 1.69f, 1.728f, 1.76f };
        static readonly Vector4[] headSections =
        {
            new Vector4(0.172f, 0.15f, 2.4f, 0.012f),
            new Vector4(0.204f, 0.182f, 2.55f, 0.012f),
            new Vector4(0.224f, 0.202f, 2.7f, 0.012f),
            new Vector4(0.2375f, 0.2155f, 2.8f, 0.0115f),
            new Vector4(0.244f, 0.222f, 2.9f, 0.01f),
            new Vector4(0.248f, 0.226f, 3f, 0.006f),
            new Vector4(0.244f, 0.222f, 3f, 0f),
            new Vector4(0.2362f, 0.2162f, 2.9f, -0.002f),
            new Vector4(0.224f, 0.206f, 2.8f, -0.004f)
        };

        readonly List<RigidPart> rigidParts = new List<RigidPart>();

        void AddGasMask(int hair)
        {
            const int face = 1;
            const int straps = 2;
            const int sunkStraps = 3;
            const int firstRigid = 4;
            Add(CharacterPartGroup.Mask, face);
            Add(CharacterPartGroup.Mask, CharacterLibrary.Find(CharacterPartGroup.Hair, hair) != null ? sunkStraps : straps);
            for (int i = 0; i < maskPivots.Length; i++)
            {
                int first = vertexCount;
                Add(CharacterPartGroup.Mask, firstRigid + i);
                rigidParts.Add(new RigidPart { first = first, last = vertexCount, pivot = maskPivots[i] });
            }
        }

        bool MoveRigid(int index, CharacterMorph morph)
        {
            for (int i = 0; i < rigidParts.Count; i++)
            {
                RigidPart part = rigidParts[i];
                if (index < part.first || index >= part.last) continue;
                positions[index] += morph.Point(part.pivot, new PieceSkin { head = 1f }) - part.pivot;
                return true;
            }
            return false;
        }

        void PressUnderMask(int first) => PressHair(first, vertexCount, pressedHair, 0f);

        void PressHair(int first, int last, float limit, float crest)
        {
            for (int i = first; i < last; i++)
            {
                Vector3 p = positions[i];
                if (p.y < 1.36f || p.y > Mathf.Max(1.76f, crest + 0.03f) || p.z < -0.02f) continue;
                Vector4 section = HeadSection(p.y);
                float x = p.x / section.x;
                float z = (p.z - section.w) / section.y;
                float ratio = Mathf.Pow(Mathf.Pow(Mathf.Abs(x), section.z) + Mathf.Pow(Mathf.Abs(z), section.z), 1f / section.z);
                float size = new Vector2(p.x, p.z - section.w).magnitude;
                if (ratio < 1f || size < 0.01f) continue;
                float depth = size * (1f - 1f / ratio);
                if (depth <= limit) continue;
                float around = Mathf.Abs(Mathf.Atan2(Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), section.z * 0.5f), Mathf.Sign(z) * Mathf.Pow(Mathf.Abs(z), section.z * 0.5f)));
                float top = crest > 0f ? crest : MaskTop(around);
                float bottom = Mathf.Lerp(1.404f, 1.462f, Ease(0.5f, maskEdge, around));
                float hold = (1f - Ease(maskEdge - 0.1f, maskEdge + 0.1f, around)) * (1f - Ease(top - 0.004f, top + 0.042f, p.y)) * Ease(bottom - 0.04f, bottom + 0.004f, p.y);
                if (hold <= 0f) continue;
                float shrink = 1f - (depth - limit) * hold / size;
                positions[i] = new Vector3(p.x * shrink, p.y, section.w + (p.z - section.w) * shrink);
            }
        }

        static float MaskTop(float around)
        {
            float degrees = around * Mathf.Rad2Deg;
            return degrees < 34f ? Mathf.Lerp(1.7f, 1.69f, Ease(0f, 34f, degrees)) : Mathf.Lerp(1.69f, 1.648f, Ease(34f, 88f, degrees));
        }

        static Vector4 HeadSection(float y)
        {
            if (y <= headHeights[0]) return headSections[0];
            for (int i = 1; i < headHeights.Length; i++)
            {
                if (y <= headHeights[i]) return Vector4.Lerp(headSections[i - 1], headSections[i], Mathf.InverseLerp(headHeights[i - 1], headHeights[i], y));
            }
            return headSections[headSections.Length - 1];
        }

        static float Ease(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }
    }
}
