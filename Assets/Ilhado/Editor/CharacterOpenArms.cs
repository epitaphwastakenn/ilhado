using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterOpenArms
    {
        struct Spread
        {
            public float fingers;
            public float tips;
            public float index;
            public float indexTip;
            public Vector3 thumb;
        }

        const float shrink = 0.514f;

        static readonly float[] distances = { 0.024f, 0.05f, 0.085f, 0.13f, 0.19f, 0.27f, 0.38f, 0.44f };
        static readonly Vector2[] sizes = { new Vector2(0.0226f, 0.0238f), new Vector2(0.0262f, 0.0258f), new Vector2(0.0332f, 0.0304f), new Vector2(0.0352f, 0.0326f), new Vector2(0.0372f, 0.0348f), new Vector2(0.0385f, 0.036f), new Vector2(0.04f, 0.0375f), new Vector2(0.0385f, 0.036f) };

        static readonly Spread cup = new Spread { fingers = -7f, tips = -9f, index = -9f, indexTip = -8f, thumb = new Vector3(4f, 20f, -14f) };
        static readonly Spread cast = new Spread { fingers = -13f, tips = 5f, index = -21f, indexTip = -2f, thumb = new Vector3(10f, 32f, -22f) };

        public static void Build(Sculpt sculpt, float side, int variant)
        {
            Spread shape = variant == 1 ? cup : cast;
            int slot = side < 0f ? CharacterLook.viewArmLeft : CharacterLook.viewArmRight;
            int group = side < 0f ? CharacterLook.viewLeftGroup : CharacterLook.viewRightGroup;
            Vector3 elbow = Mirror(CharacterLook.viewElbow.normalized, side);
            Vector3 wrist = Mirror(CharacterLook.viewWrist, side);
            int first = sculpt.vertexCount;
            RingSpec cuff = CharacterBody.armRings[CharacterBody.wristRing].Mirrored(side);
            int[] ring = CharacterBody.Ring(sculpt, cuff, CharacterBody.armSides, Influence.One(CharacterBody.Hand(side)), Vector3.forward);
            CharacterHands.Build(sculpt, side, ring);
            Matrix4x4[] pose = Pose(shape, side);
            Vector3 fingers = -elbow;
            Vector3 back = -Vector3.ProjectOnPlane(Vector3.up, fingers).normalized;
            Vector3 thumb = Vector3.Cross(fingers, back) * side;
            for (int i = first; i < sculpt.vertexCount; i++)
            {
                Vector3 away = Bent(sculpt.Position(i), sculpt.InfluenceOf(i), pose) - cuff.center;
                sculpt.Move(i, wrist + (fingers * -away.y + back * (away.x * side) + thumb * away.z) * shrink);
                sculpt.Reweight(i, Influence.One(0));
            }
            CharacterBody.MapAround(sculpt, ring, group, 0f, elbow, Vector3.up);
            int[] previous = ring;
            for (int i = 0; i < distances.Length; i++)
            {
                int[] next = CharacterBody.Ring(sculpt, new RingSpec(wrist + elbow * distances[i], -elbow, sizes[i].x, sizes[i].y, 2.3f), CharacterBody.armSides, Influence.One(0), Vector3.up);
                CharacterBody.MapAround(sculpt, next, group, distances[i] / shrink, elbow, Vector3.up);
                previous = sculpt.Bridge(previous, next, slot);
            }
            int end = sculpt.Add(wrist + elbow * 0.455f, Influence.One(0));
            sculpt.Map(end, group, float.NaN, 0.455f / shrink);
            sculpt.Fan(previous, end, wrist + elbow * 0.3f, slot);
        }

        static Matrix4x4[] Pose(Spread shape, float side)
        {
            int root = side > 0f ? CharacterBody.fingersRight : CharacterBody.fingersLeft;
            var pose = new Matrix4x4[CharacterBody.boneCount];
            for (int i = 0; i < pose.Length; i++) pose[i] = Matrix4x4.identity;
            pose[root] = Around(root, Quaternion.Euler(0f, 0f, -side * shape.fingers));
            pose[root + 1] = pose[root] * Around(root + 1, Quaternion.Euler(0f, 0f, -side * shape.tips));
            pose[root + 2] = Around(root + 2, Quaternion.Euler(0f, 0f, -side * shape.index));
            pose[root + 3] = pose[root + 2] * Around(root + 3, Quaternion.Euler(0f, 0f, -side * shape.indexTip));
            pose[root + 4] = Around(root + 4, Quaternion.Euler(shape.thumb.x, side * shape.thumb.y, side * shape.thumb.z));
            return pose;
        }

        static Matrix4x4 Around(int bone, Quaternion turn)
        {
            Vector3 joint = CharacterBody.JointPosition(bone);
            return Matrix4x4.TRS(joint, turn, Vector3.one) * Matrix4x4.Translate(-joint);
        }

        static Vector3 Bent(Vector3 point, Influence skin, Matrix4x4[] pose)
        {
            Vector3 sum = Vector3.zero;
            float total = 0f;
            for (int i = 0; i < 4; i++)
            {
                if (skin.bones[i] < 0f || skin.weights[i] <= 0f) continue;
                sum += pose[(int)skin.bones[i]].MultiplyPoint3x4(point) * skin.weights[i];
                total += skin.weights[i];
            }
            return total > 0f ? sum / total : point;
        }

        static Vector3 Mirror(Vector3 value, float side) => new Vector3(value.x * side, value.y, value.z);
    }
}
