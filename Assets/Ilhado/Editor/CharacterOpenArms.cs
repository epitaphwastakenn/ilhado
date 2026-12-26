using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterOpenArms
    {
        struct Slab
        {
            public float reach;
            public float turn;
            public float wide;
            public float back;
            public float palm;
        }

        struct Hold
        {
            public Slab[] slabs;
            public float cup;
            public Vector3[] thumb;
        }

        const float shrink = 0.514f;
        const float scale = shrink * 1.1f;
        const float paintReach = 0.155f;
        const float widest = 0.0515f;
        const int sides = 20;
        const int thumbSides = 12;

        static readonly float[] distances = { 0.024f, 0.05f, 0.085f, 0.13f, 0.19f, 0.27f, 0.38f, 0.44f };
        static readonly Vector2[] sizes = { new Vector2(0.0252f, 0.0246f), new Vector2(0.0272f, 0.0262f), new Vector2(0.0332f, 0.0304f), new Vector2(0.0352f, 0.0326f), new Vector2(0.0372f, 0.0348f), new Vector2(0.0385f, 0.036f), new Vector2(0.04f, 0.0375f), new Vector2(0.0385f, 0.036f) };
        static readonly float[] thumbSizes = { 0.0185f, 0.0205f, 0.0192f, 0.0174f, 0.0118f };

        static readonly Hold cup = new Hold
        {
            cup = 0.011f,
            slabs = Fingers(7f, 20f, 33f),
            thumb = new[] { new Vector3(-0.004f, 0.03f, 0.028f), new Vector3(-0.007f, 0.05f, 0.052f), new Vector3(-0.013f, 0.07f, 0.066f), new Vector3(-0.02f, 0.088f, 0.071f), new Vector3(-0.026f, 0.1f, 0.071f), new Vector3(-0.029f, 0.106f, 0.07f) }
        };
        static readonly Hold cast = new Hold
        {
            cup = 0.005f,
            slabs = Fingers(1f, 15f, 27f),
            thumb = new[] { new Vector3(-0.004f, 0.028f, 0.028f), new Vector3(-0.005f, 0.046f, 0.055f), new Vector3(-0.008f, 0.062f, 0.075f), new Vector3(-0.012f, 0.078f, 0.089f), new Vector3(-0.015f, 0.088f, 0.096f), new Vector3(-0.017f, 0.093f, 0.099f) }
        };

        static Slab[] Fingers(float root, float middle, float tip)
        {
            return new[]
            {
                new Slab { reach = 0.0225f, wide = 0.0445f, back = 0.0275f, palm = 0.0305f },
                new Slab { reach = 0.022f, wide = 0.0495f, back = 0.0235f, palm = 0.0265f },
                new Slab { reach = 0.024f, wide = 0.0515f, back = 0.0205f, palm = 0.0205f },
                new Slab { reach = 0.018f, turn = root * 0.5f, wide = 0.0515f, back = 0.0184f, palm = 0.0165f },
                new Slab { reach = 0.0225f, turn = root, wide = 0.0498f, back = 0.0165f, palm = 0.0148f },
                new Slab { reach = 0.0205f, turn = middle, wide = 0.0465f, back = 0.0148f, palm = 0.0136f },
                new Slab { reach = 0.0155f, turn = Mathf.Lerp(middle, tip, 0.5f), wide = 0.0405f, back = 0.0132f, palm = 0.0122f },
                new Slab { reach = 0.0105f, turn = tip, wide = 0.0305f, back = 0.0104f, palm = 0.0096f },
                new Slab { reach = 0.005f, turn = tip, wide = 0.0195f, back = 0.0062f, palm = 0.0058f }
            };
        }

        public static void Build(Sculpt sculpt, float side, int variant)
        {
            Hold hold = variant == 1 ? cup : cast;
            int slot = side < 0f ? CharacterLook.viewArmLeft : CharacterLook.viewArmRight;
            int group = side < 0f ? CharacterLook.viewLeftGroup : CharacterLook.viewRightGroup;
            Vector3 elbow = Mirror(CharacterLook.viewElbow.normalized, side);
            Vector3 wrist = Mirror(CharacterLook.viewWrist, side);
            Vector3 fingers = -elbow;
            Vector3 back = -Vector3.ProjectOnPlane(Vector3.up, fingers).normalized;
            Vector3 thumb = Vector3.Cross(fingers, back) * side;

            Vector3 Place(Vector3 local) => wrist + (back * local.x + fingers * local.y + thumb * local.z) * scale;

            int[] previous = null;
            for (int i = distances.Length - 1; i >= 0; i--)
            {
                int[] ring = CharacterBody.Ring(sculpt, new RingSpec(wrist + elbow * distances[i], -elbow, sizes[i].x, sizes[i].y, 2.3f), sides, Influence.One(0), Vector3.up);
                CharacterBody.MapAround(sculpt, ring, group, distances[i] / shrink, elbow, Vector3.up);
                if (previous == null)
                {
                    int end = sculpt.Add(wrist + elbow * 0.455f, Influence.One(0));
                    sculpt.Map(end, group, float.NaN, 0.455f / shrink);
                    sculpt.Fan(ring, end, wrist + elbow * 0.3f, slot);
                    previous = ring;
                }
                else previous = sculpt.Bridge(previous, ring, slot);
            }
            float whole = 0f;
            foreach (Slab slab in hold.slabs) whole += slab.reach;
            Vector3 spot = Vector3.zero;
            float walked = 0f;
            Vector3 along = Vector3.up;
            foreach (Slab slab in hold.slabs)
            {
                float turn = slab.turn * Mathf.Deg2Rad;
                along = new Vector3(-Mathf.Sin(turn), Mathf.Cos(turn), 0f);
                var lift = new Vector3(along.y, -along.x, 0f);
                spot += along * slab.reach;
                walked += slab.reach;
                float curve = hold.cup * Mathf.Clamp01(walked / 0.08f) * slab.wide * slab.wide / (widest * widest);
                var ring = new int[sides];
                for (int k = 0; k < sides; k++)
                {
                    float angle = k * Mathf.PI * 2f / sides;
                    float across = CharacterBody.Super(Mathf.Sin(angle), 2.5f);
                    float height = CharacterBody.Super(Mathf.Cos(angle), 2.3f);
                    ring[k] = sculpt.Add(Place(spot + lift * (height * (height > 0f ? slab.back : slab.palm) - curve * across * across) + Vector3.forward * (across * slab.wide)), Influence.One(0));
                }
                CharacterBody.MapAround(sculpt, ring, group, -paintReach * walked / whole, elbow, Vector3.up);
                previous = sculpt.Bridge(previous, ring, slot);
            }
            int front = sculpt.Add(Place(spot + along * 0.0022f), Influence.One(0));
            sculpt.Map(front, group, float.NaN, -paintReach);
            sculpt.Fan(previous, front, Place(spot - along * 0.03f), slot);
            Thumb(sculpt, hold.thumb, slot, group, elbow, wrist, Place);
        }

        static void Thumb(Sculpt sculpt, Vector3[] path, int slot, int group, Vector3 elbow, Vector3 wrist, System.Func<Vector3, Vector3> place)
        {
            Vector3 outer = Vector3.ProjectOnPlane(Vector3.up, elbow).normalized;
            Vector3 across = Vector3.Cross(elbow, outer);
            Vector3 middle = place(path[2]) - wrist;
            float turn = Mathf.Atan2(Vector3.Dot(middle, across), Vector3.Dot(middle, outer)) / (Mathf.PI * 2f);
            int[] previous = null;
            for (int i = 0; i < thumbSizes.Length; i++)
            {
                Vector3 axis = (path[i + 1] - path[Mathf.Max(0, i - 1)]).normalized;
                Vector3 up = Vector3.ProjectOnPlane(Vector3.right, axis).normalized;
                Vector3 wide = Vector3.Cross(up, axis);
                var ring = new int[thumbSides];
                for (int k = 0; k < thumbSides; k++)
                {
                    float angle = k * Mathf.PI * 2f / thumbSides;
                    ring[k] = sculpt.Add(place(path[i] + (up * Mathf.Cos(angle) * 0.94f + wide * Mathf.Sin(angle)) * thumbSizes[i]), Influence.One(0));
                    sculpt.Map(ring[k], group, turn, -path[i].y);
                }
                previous = previous == null ? ring : sculpt.Bridge(previous, ring, slot);
            }
            int tip = sculpt.Add(place(path[path.Length - 1]), Influence.One(0));
            sculpt.Map(tip, group, turn, -path[path.Length - 1].y);
            sculpt.Fan(previous, tip, place(path[path.Length - 3]), slot);
        }

        static Vector3 Mirror(Vector3 value, float side) => new Vector3(value.x * side, value.y, value.z);
    }
}
