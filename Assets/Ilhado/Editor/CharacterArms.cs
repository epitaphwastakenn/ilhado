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
        static readonly Vector2[] sizes = { new Vector2(0.0291f, 0.0281f), new Vector2(0.0297f, 0.0282f), new Vector2(0.034f, 0.031f), new Vector2(0.0365f, 0.034f), new Vector2(0.0385f, 0.036f), new Vector2(0.04f, 0.0375f), new Vector2(0.0385f, 0.036f) };
        static readonly Vector3[] fistCenter = { new Vector3(0.0052f, -0.0066f, -0.0385f), new Vector3(0.0043f, -0.0042f, -0.0305f), new Vector3(0.0034f, -0.0018f, -0.0195f), new Vector3(0.0028f, -0.0003f, -0.0065f), new Vector3(0.0024f, 0f, 0.031f), new Vector3(0.0024f, 0f, 0.038f), new Vector3(0.0024f, 0f, 0.0432f), new Vector3(0.0024f, 0f, 0.0452f) };
        static readonly Vector3[] fistSize = { new Vector3(0.0296f, 0.0288f, 0.028f), new Vector3(0.0329f, 0.0344f, 0.0275f), new Vector3(0.0357f, 0.0402f, 0.0255f), new Vector3(0.0371f, 0.0434f, 0.0235f), new Vector3(0.0371f, 0.0438f, 0.0215f), new Vector3(0.0349f, 0.0416f, 0.0195f), new Vector3(0.0296f, 0.0363f, 0.0155f), new Vector3(0.0224f, 0.0291f, 0.0105f) };
        static readonly float[] fistTurn = { 0.8f, 0.5f, 0.24f, 0.06f, 0f, 0f, 0f, 0f };
        const float fistLean = 0.1f;
        const float fistTaper = 0.07f;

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
            for (int i = fistCenter.Length - 1; i >= 0; i--)
            {
                float along = (-0.036f - fistCenter[i].z) / shrink;
                int[] ring = FistRing(sculpt, side, i);
                CharacterBody.MapAround(sculpt, ring, group, along, elbow, Vector3.up);
                if (previous == null)
                {
                    int front = sculpt.Add(sculpt.Center(ring), None);
                    sculpt.Map(front, group, float.NaN, along);
                    sculpt.Fan(ring, front, Mirror(fistCenter[3], side), slot);
                    previous = ring;
                    continue;
                }
                previous = sculpt.Bridge(previous, ring, slot);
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
        }

        static int[] FistRing(Sculpt sculpt, float side, int index)
        {
            Vector3 size = fistSize[index];
            Vector3 axis = Vector3.Slerp(new Vector3(0f, fistLean * Mathf.Clamp01(index - 2), -1f).normalized, forearmDirection, fistTurn[index]).normalized;
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, axis).normalized;
            Vector3 across = Vector3.Cross(up, axis).normalized;
            float radius = Mathf.Min(size.z, Mathf.Min(size.x, size.y) - 0.0005f);
            var ring = new int[sides];
            for (int k = 0; k < sides; k++)
            {
                int corner = k / 4;
                float angle = (corner * 90f + k % 4 * 30f) * Mathf.Deg2Rad;
                float x = (corner == 0 || corner == 3 ? 1f : -1f) * (size.x - radius) + Mathf.Cos(angle) * radius;
                float y = (corner < 2 ? 1f : -1f) * (size.y - radius) + Mathf.Sin(angle) * radius;
                x *= 1f + fistTaper * (1f - fistTurn[index]) * y / size.y;
                ring[k] = sculpt.Add(Mirror(fistCenter[index] + across * x + up * y, side), None);
            }
            return ring;
        }

        public static void BuildCuff(Sculpt sculpt, float side)
        {
            Shapes.Band(sculpt, ForearmRing(side, cuffDistance), Vector3.up, 0.002f, 0.007f, 0.014f, sides, None, CharacterLook.shirtTrim);
        }

        public static CharacterAccessories.ArmFrame Frame(float side)
        {
            return new CharacterAccessories.ArmFrame { influence = None, outer = Vector3.up, up = Mirror(forearmDirection, side), scale = shrink, ring = along => ForearmRing(side, Mathf.Max(0.004f, along * shrink)) };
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
