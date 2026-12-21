using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterArms
    {
        const int sides = 16;
        const float cuffDistance = 0.085f;
        const float shrink = 0.514f;

        static readonly Vector3 forearmDirection = CharacterLook.viewElbow.normalized;
        static readonly Vector3 wrist = CharacterLook.viewWrist;
        static readonly float[] distances = { 0.012f, 0.04f, cuffDistance, 0.16f, 0.27f, 0.38f, 0.44f };
        static readonly Vector2[] sizes = { new Vector2(0.0275f, 0.0265f), new Vector2(0.0285f, 0.0272f), new Vector2(0.034f, 0.031f), new Vector2(0.0365f, 0.034f), new Vector2(0.0385f, 0.036f), new Vector2(0.04f, 0.0375f), new Vector2(0.0385f, 0.036f) };
        static readonly float[] palmDepth = { -0.0395f, -0.031f, -0.0195f, -0.004f, 0.009f, 0.0185f };
        static readonly Vector2[] palmSize = { new Vector2(0.0283f, 0.0285f), new Vector2(0.0322f, 0.0352f), new Vector2(0.0352f, 0.0415f), new Vector2(0.0358f, 0.0438f), new Vector2(0.0335f, 0.0428f), new Vector2(0.0285f, 0.0385f) };
        static readonly float[] palmShape = { 2.5f, 2.8f, 3.2f, 3.4f, 3.2f, 3f };
        static readonly float[] fingerHeight = { 0.0325f, 0.0112f, -0.0102f, -0.0305f };
        static readonly float[] fingerRadius = { 0.0116f, 0.0122f, 0.0118f, 0.0104f };

        static Influence None => Influence.One(0);

        public static Mesh Arm(float side, string name)
        {
            var sculpt = new Sculpt();
            BuildArm(sculpt, side);
            return sculpt.ToMesh(name, null, true, 55f);
        }

        public static Mesh Cuff(float side, string name)
        {
            var sculpt = new Sculpt();
            BuildCuff(sculpt, side);
            return sculpt.ToMesh(name, null, true, 55f);
        }

        public static void BuildArm(Sculpt sculpt, float side)
        {
            int slot = side < 0f ? CharacterLook.viewArmLeft : CharacterLook.viewArmRight;
            int group = side < 0f ? CharacterLook.viewLeftGroup : CharacterLook.viewRightGroup;
            Vector3 elbow = Mirror(forearmDirection, side);
            int[] previous = null;
            for (int i = palmDepth.Length - 1; i >= 0; i--)
            {
                var spec = new RingSpec(Mirror(new Vector3(0.0015f, 0f, palmDepth[i]), side), Vector3.back, palmSize[i].x, palmSize[i].y, palmShape[i]);
                int[] ring = CharacterBody.Ring(sculpt, spec, sides, None, Vector3.up);
                CharacterBody.MapAround(sculpt, ring, group, (-0.036f - palmDepth[i]) / shrink, elbow, Vector3.up);
                if (previous == null) sculpt.Cap(ring, Mirror(new Vector3(0.0015f, 0f, 0.0225f), side), None, CharacterLook.skin);
                else ring = sculpt.Bridge(previous, ring, slot);
                previous = ring;
            }
            for (int i = 0; i < distances.Length; i++)
            {
                int[] ring = CharacterBody.Ring(sculpt, ForearmRing(side, distances[i]), sides, None, Vector3.up);
                CharacterBody.MapAround(sculpt, ring, group, distances[i] / shrink, elbow, Vector3.up);
                previous = sculpt.Bridge(previous, ring, slot);
            }
            int end = sculpt.Add(Mirror(wrist, side) + elbow * 0.455f, None);
            sculpt.Map(end, group, float.NaN, 0.455f / shrink);
            sculpt.Fan(previous, end, Mirror(wrist, side) + elbow * 0.3f, slot);
            for (int i = 0; i < fingerHeight.Length; i++) Finger(sculpt, side, fingerHeight[i], fingerRadius[i]);
            Thumb(sculpt, side);
        }

        static void Finger(Sculpt sculpt, float side, float height, float radius)
        {
            float bend = height * 0.06f;
            var path = new[]
            {
                Mirror(new Vector3(0.0235f, height * 0.98f, 0.006f), side),
                Mirror(new Vector3(0.029f, height, 0.0205f), side),
                Mirror(new Vector3(0.0185f, height - bend, 0.0332f), side),
                Mirror(new Vector3(-0.0022f, height - bend, 0.0362f), side),
                Mirror(new Vector3(-0.0205f, height - bend, 0.0298f), side),
                Mirror(new Vector3(-0.0282f, height - bend, 0.0148f), side),
                Mirror(new Vector3(-0.0262f, height - bend, 0.0008f), side)
            };
            float[] scale = { 0.92f, 1.06f, 1f, 0.97f, 1f, 0.94f, 0.76f };
            var smooth = new List<Vector3>();
            var radii = new List<float>();
            for (int i = 0; i + 1 < path.Length; i++)
            {
                for (int k = 0; k < 2; k++)
                {
                    float t = k * 0.5f;
                    smooth.Add(Bend(path, i, t));
                    radii.Add(radius * Mathf.Lerp(scale[i], scale[i + 1], t));
                }
            }
            smooth.Add(path[path.Length - 1]);
            radii.Add(radius * scale[scale.Length - 1]);
            Shapes.Tube(sculpt, smooth, radii, 8, None, CharacterLook.skin, true, true, Vector3.up);
            Vector3 nail = Mirror(new Vector3(-0.0262f - radius * 0.76f, height - bend, 0.0062f), side);
            Shapes.Blob(sculpt, nail, new Vector3(0.0018f, radius * 0.5f, 0.0066f), Quaternion.identity, 2.6f, 2.6f, 5, 8, None, CharacterLook.skinLight);
        }

        static void Thumb(Sculpt sculpt, float side)
        {
            var path = new[]
            {
                Mirror(new Vector3(-0.0155f, 0.0255f, -0.023f), side),
                Mirror(new Vector3(-0.0265f, 0.0362f, -0.0095f), side),
                Mirror(new Vector3(-0.0318f, 0.0412f, 0.0065f), side),
                Mirror(new Vector3(-0.0305f, 0.0432f, 0.0225f), side),
                Mirror(new Vector3(-0.0248f, 0.0436f, 0.0345f), side)
            };
            var smooth = new List<Vector3>();
            var radii = new List<float>();
            float[] scale = { 0.0118f, 0.0136f, 0.0126f, 0.0122f, 0.0092f };
            for (int i = 0; i + 1 < path.Length; i++)
            {
                for (int k = 0; k < 2; k++)
                {
                    smooth.Add(Bend(path, i, k * 0.5f));
                    radii.Add(Mathf.Lerp(scale[i], scale[i + 1], k * 0.5f));
                }
            }
            smooth.Add(path[path.Length - 1]);
            radii.Add(scale[scale.Length - 1]);
            Shapes.Tube(sculpt, smooth, radii, 9, None, CharacterLook.skin, true, true, Vector3.up);
            Shapes.Blob(sculpt, Mirror(new Vector3(-0.0294f, 0.0535f, 0.0292f), side), new Vector3(0.0068f, 0.0021f, 0.0086f), Quaternion.Euler(9f, side * 24f, side * 14f), 2.6f, 2.4f, 5, 10, None, CharacterLook.skinLight);
        }

        static Vector3 Bend(Vector3[] path, int i, float t)
        {
            Vector3 a = path[Mathf.Max(0, i - 1)];
            Vector3 b = path[i];
            Vector3 c = path[i + 1];
            Vector3 d = path[Mathf.Min(path.Length - 1, i + 2)];
            float t2 = t * t;
            float t3 = t2 * t;
            return (b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * t2 + (b * 3f - a - c * 3f + d) * t3) * 0.5f;
        }

        public static void BuildCuff(Sculpt sculpt, float side)
        {
            Shapes.Band(sculpt, ForearmRing(side, cuffDistance), Vector3.up, 0.002f, 0.007f, 0.014f, sides, None, CharacterLook.shirtTrim);
        }

        public static CharacterAccessories.ArmFrame Frame(float side)
        {
            return new CharacterAccessories.ArmFrame { influence = None, outer = Vector3.up, up = Mirror(forearmDirection, side), scale = shrink, ring = along => ForearmRing(side, Mathf.Max(0.004f, along * shrink)) };
        }

        public static void BuildRing(Sculpt sculpt, int style)
        {
            CharacterAccessories.BuildRing(sculpt, style, new Vector3(0.0272f, fingerHeight[2], 0.0262f), new Vector3(-0.62f, 0f, 0.78f), new Vector3(0.8f, 0.3f, 0.6f), fingerRadius[2] * 1.02f, None);
        }

        static RingSpec ForearmRing(float side, float distance)
        {
            int i = 0;
            while (i + 2 < distances.Length && distances[i + 1] < distance) i++;
            Vector2 size = Vector2.Lerp(sizes[i], sizes[i + 1], Mathf.InverseLerp(distances[i], distances[i + 1], distance));
            Vector3 direction = Mirror(forearmDirection, side);
            return new RingSpec(Mirror(wrist, side) + direction * distance, -direction, size.x, size.y, 2.3f);
        }

        static Vector3 Mirror(Vector3 value, float side) => new Vector3(value.x * side, value.y, value.z);
    }
}
