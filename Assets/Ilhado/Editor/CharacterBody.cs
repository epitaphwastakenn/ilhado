using UnityEngine;

namespace Ilhado.EditorTools
{
    public struct RingSpec
    {
        public Vector3 center;
        public Vector3 axis;
        public float side;
        public float front;
        public float squareness;

        public RingSpec(Vector3 center, Vector3 axis, float side, float front, float squareness = 2f)
        {
            this.center = center;
            this.axis = axis;
            this.side = side;
            this.front = front;
            this.squareness = squareness;
        }

        public RingSpec Mirrored(float sign)
        {
            RingSpec copy = this;
            copy.center = new Vector3(center.x * sign, center.y, center.z);
            copy.axis = new Vector3(axis.x * sign, axis.y, axis.z);
            return copy;
        }

        public RingSpec Grown(float amount)
        {
            RingSpec copy = this;
            copy.side += amount;
            copy.front += amount;
            return copy;
        }
    }

    public struct Section
    {
        public float y;
        public float width;
        public float depth;
        public float squareness;
        public float offset;

        public Section(float y, float width, float depth, float squareness, float offset)
        {
            this.y = y;
            this.width = width;
            this.depth = depth;
            this.squareness = squareness;
            this.offset = offset;
        }

        public static Section Lerp(Section a, Section b, float t)
        {
            return new Section(Mathf.Lerp(a.y, b.y, t), Mathf.Lerp(a.width, b.width, t), Mathf.Lerp(a.depth, b.depth, t), Mathf.Lerp(a.squareness, b.squareness, t), Mathf.Lerp(a.offset, b.offset, t));
        }

        public Vector3 Point(float theta)
        {
            float s = Mathf.Sin(theta);
            float c = Mathf.Cos(theta);
            return new Vector3(width * CharacterBody.Super(s, squareness), y, offset + depth * CharacterBody.Super(c, squareness));
        }
    }

    public static class CharacterBody
    {
        public const int rig = 0;
        public const int hips = 1;
        public const int torso = 2;
        public const int head = 3;
        public const int eyes = 4;
        public const int ponytail = 5;
        public const int armLeft = 6;
        public const int forearmLeft = 7;
        public const int handLeft = 8;
        public const int armRight = 9;
        public const int forearmRight = 10;
        public const int handRight = 11;
        public const int legLeft = 12;
        public const int shinLeft = 13;
        public const int footLeft = 14;
        public const int legRight = 15;
        public const int shinRight = 16;
        public const int footRight = 17;
        public const int boneCount = 18;

        public const int columnSides = 24;
        public const int armSides = 12;
        public const int legSides = 14;

        public static readonly string[] boneNames = { "Rig", "Hips", "Torso", "Head", "Eyes", "Ponytail", "ArmL", "ForearmL", "HandL", "ArmR", "ForearmR", "HandR", "LegL", "ShinL", "FootL", "LegR", "ShinR", "FootR" };
        public static readonly int[] boneParents = { -1, rig, hips, torso, head, head, torso, armLeft, forearmLeft, torso, armRight, forearmRight, hips, legLeft, shinLeft, hips, legRight, shinRight };

        public static readonly Vector3[] boneLocal =
        {
            Vector3.zero,
            new Vector3(0f, 0.8f, 0f),
            new Vector3(0f, 0.08f, 0f),
            new Vector3(0f, 0.52f, 0f),
            new Vector3(0f, 0.183f, 0.228f),
            new Vector3(0f, 0.3f, -0.215f),
            new Vector3(-0.31f, 0.43f, 0f),
            new Vector3(0f, -0.28f, 0f),
            new Vector3(0f, -0.25f, 0f),
            new Vector3(0.31f, 0.43f, 0f),
            new Vector3(0f, -0.28f, 0f),
            new Vector3(0f, -0.25f, 0f),
            new Vector3(-0.12f, 0f, 0f),
            new Vector3(0f, -0.37f, 0f),
            new Vector3(0f, -0.34f, 0f),
            new Vector3(0.12f, 0f, 0f),
            new Vector3(0f, -0.37f, 0f),
            new Vector3(0f, -0.34f, 0f)
        };

        public static readonly Section[] column =
        {
            new Section(0.745f, 0.222f, 0.142f, 2.4f, 0f),
            new Section(0.8f, 0.228f, 0.152f, 2.6f, 0f),
            new Section(0.86f, 0.234f, 0.16f, 2.7f, -0.002f),
            new Section(0.925f, 0.229f, 0.16f, 2.7f, 0.004f),
            new Section(0.955f, 0.226f, 0.161f, 2.7f, 0.007f),
            new Section(1f, 0.222f, 0.164f, 2.7f, 0.012f),
            new Section(1.07f, 0.222f, 0.167f, 2.7f, 0.016f),
            new Section(1.15f, 0.224f, 0.164f, 2.7f, 0.016f),
            new Section(1.215f, 0.232f, 0.156f, 2.7f, 0.01f),
            new Section(1.282f, 0.252f, 0.147f, 2.7f, 0.002f),
            new Section(1.338f, 0.238f, 0.133f, 2.6f, -0.004f),
            new Section(1.368f, 0.15f, 0.112f, 2.3f, -0.01f),
            new Section(1.392f, 0.094f, 0.088f, 2f, -0.006f),
            new Section(1.402f, 0.172f, 0.15f, 2.4f, 0.012f),
            new Section(1.418f, 0.204f, 0.182f, 2.55f, 0.012f),
            new Section(1.44f, 0.224f, 0.202f, 2.7f, 0.012f),
            new Section(1.472f, 0.2375f, 0.2155f, 2.8f, 0.0115f),
            new Section(1.51f, 0.244f, 0.222f, 2.9f, 0.01f),
            new Section(1.6f, 0.248f, 0.226f, 3f, 0.006f),
            new Section(1.69f, 0.244f, 0.222f, 3f, 0f),
            new Section(1.728f, 0.2362f, 0.2162f, 2.9f, -0.002f),
            new Section(1.76f, 0.224f, 0.206f, 2.8f, -0.004f),
            new Section(1.787f, 0.2055f, 0.1885f, 2.7f, -0.006f),
            new Section(1.808f, 0.182f, 0.166f, 2.6f, -0.008f),
            new Section(1.826f, 0.1512f, 0.1378f, 2.45f, -0.009f),
            new Section(1.841f, 0.1045f, 0.0952f, 2.3f, -0.01f)
        };

        public const int firstHeadSection = 13;
        public const int neckSection = 12;
        public const int neckBaseSection = 11;
        public const int beltLowSection = 3;
        public const int beltHighSection = 4;
        public const int armpitSection = 8;
        public const int shoulderSection = 9;
        public const int shoulderTopSection = 10;
        public static readonly Vector2 holeRadius = new Vector2(0.084f, 0.066f);
        public static readonly Vector3 crownPole = new Vector3(0f, 1.851f, -0.01f);
        public static readonly Vector3 crotchPoint = new Vector3(0f, 0.712f, 0f);

        public static readonly RingSpec[] armRings =
        {
            new RingSpec(new Vector3(0.262f, 1.277f, 0f), new Vector3(0.97f, -0.24f, 0f), 0.074f, 0.078f, 2.2f),
            new RingSpec(new Vector3(0.291f, 1.263f, 0f), new Vector3(0.8f, -0.6f, 0f), 0.081f, 0.083f, 2.2f),
            new RingSpec(new Vector3(0.311f, 1.236f, 0f), new Vector3(0.42f, -0.91f, 0f), 0.085f, 0.085f, 2.2f),
            new RingSpec(new Vector3(0.318f, 1.192f, 0f), new Vector3(0.06f, -1f, 0f), 0.083f, 0.085f, 2.2f),
            new RingSpec(new Vector3(0.316f, 1.13f, 0f), new Vector3(0f, -1f, 0f), 0.08f, 0.082f, 2.2f),
            new RingSpec(new Vector3(0.313f, 1.07f, 0f), new Vector3(0f, -1f, 0f), 0.075f, 0.077f, 2.2f),
            new RingSpec(new Vector3(0.31f, 1.03f, -0.002f), new Vector3(0f, -1f, 0f), 0.072f, 0.074f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.99f, 0f), new Vector3(0f, -1f, 0f), 0.07f, 0.072f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.9f, 0.004f), new Vector3(0f, -1f, 0f), 0.065f, 0.067f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.828f, 0.004f), new Vector3(0f, -1f, 0f), 0.057f, 0.059f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.792f, 0.004f), new Vector3(0f, -1f, 0f), 0.053f, 0.055f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.765f, 0.005f), new Vector3(0f, -1f, 0f), 0.044f, 0.055f, 2.4f),
            new RingSpec(new Vector3(0.309f, 0.737f, 0.005f), new Vector3(0f, -1f, 0f), 0.042f, 0.0625f, 2.7f),
            new RingSpec(new Vector3(0.3075f, 0.706f, 0.004f), new Vector3(0f, -1f, 0f), 0.0375f, 0.0635f, 2.8f)
        };

        public static readonly Vector3 handTip = new Vector3(0.306f, 0.694f, 0.003f);
        public const int sleeveShortRing = 4;
        public const int elbowRing = 6;
        public const int wristRing = 10;
        public const int handFirstRing = 11;

        public static readonly RingSpec[] legRings =
        {
            new RingSpec(new Vector3(0.126f, 0.7f, 0f), new Vector3(0f, -1f, 0f), 0.116f, 0.12f, 2.2f),
            new RingSpec(new Vector3(0.131f, 0.62f, 0f), new Vector3(0f, -1f, 0f), 0.113f, 0.116f, 2.2f),
            new RingSpec(new Vector3(0.134f, 0.53f, 0.005f), new Vector3(0f, -1f, 0f), 0.104f, 0.106f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.47f, 0.008f), new Vector3(0f, -1f, 0f), 0.098f, 0.1f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.43f, 0.01f), new Vector3(0f, -1f, 0f), 0.096f, 0.098f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.39f, 0.008f), new Vector3(0f, -1f, 0f), 0.095f, 0.097f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.3f, 0f), new Vector3(0f, -1f, 0f), 0.094f, 0.096f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.2f, -0.004f), new Vector3(0f, -1f, 0f), 0.083f, 0.085f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.122f, 0f), new Vector3(0f, -1f, 0f), 0.074f, 0.076f, 2.2f)
        };

        public const int shortsRing = 2;
        public const int kneeRing = 4;
        public const int ankleRing = 8;

        public static readonly RingSpec[] footRings =
        {
            new RingSpec(new Vector3(0.135f, 0.078f, 0.006f), new Vector3(0f, -0.75f, 0.66f), 0.078f, 0.078f, 2.3f),
            new RingSpec(new Vector3(0.135f, 0.058f, 0.066f), new Vector3(0f, -0.12f, 1f), 0.081f, 0.059f, 2.8f),
            new RingSpec(new Vector3(0.135f, 0.053f, 0.122f), new Vector3(0f, 0f, 1f), 0.081f, 0.0535f, 2.8f),
            new RingSpec(new Vector3(0.135f, 0.049f, 0.158f), new Vector3(0f, 0f, 1f), 0.0745f, 0.049f, 2.6f),
            new RingSpec(new Vector3(0.135f, 0.0455f, 0.182f), new Vector3(0f, 0f, 1f), 0.059f, 0.04f, 2.4f),
            new RingSpec(new Vector3(0.135f, 0.043f, 0.196f), new Vector3(0f, 0f, 1f), 0.034f, 0.024f, 2.2f)
        };

        public static readonly Vector3 toeTip = new Vector3(0.135f, 0.042f, 0.2f);

        static readonly RingSpec[] bareFootRings =
        {
            new RingSpec(new Vector3(0.135f, 0.079f, 0.004f), new Vector3(0f, -0.78f, 0.63f), 0.0735f, 0.077f, 2.3f),
            new RingSpec(new Vector3(0.135f, 0.061f, 0.058f), new Vector3(0f, -0.2f, 1f), 0.0725f, 0.059f, 2.6f),
            new RingSpec(new Vector3(0.136f, 0.047f, 0.108f), new Vector3(0f, -0.12f, 1f), 0.0755f, 0.045f, 2.8f),
            new RingSpec(new Vector3(0.137f, 0.035f, 0.148f), new Vector3(0f, -0.05f, 1f), 0.074f, 0.032f, 2.8f)
        };

        static readonly float[] toeAcross = { -0.05f, -0.0145f, 0.0135f, 0.0385f, 0.06f };
        static readonly float[] toeReach = { 0.166f, 0.17f, 0.163f, 0.152f, 0.138f };
        static readonly float[] toeRadius = { 0.0245f, 0.0185f, 0.0172f, 0.0158f, 0.0145f };
        static readonly float[] fingerAcross = { 0.0465f, 0.0165f, -0.0135f, -0.0415f };
        static readonly float[] fingerLength = { 0.058f, 0.064f, 0.06f, 0.048f };
        static readonly float[] fingerRadius = { 0.0165f, 0.0172f, 0.0166f, 0.0148f };

        public static Vector3 JointPosition(int bone)
        {
            Vector3 position = Vector3.zero;
            for (int index = bone; index >= 0; index = boneParents[index]) position += boneLocal[index];
            return position;
        }

        public static Matrix4x4[] Bindposes()
        {
            var poses = new Matrix4x4[boneCount];
            for (int i = 0; i < boneCount; i++) poses[i] = Matrix4x4.Translate(-JointPosition(i));
            return poses;
        }

        public static float Super(float value, float squareness)
        {
            return Mathf.Sign(value) * Mathf.Pow(Mathf.Abs(value), 2f / Mathf.Max(0.5f, squareness));
        }

        public static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        public static int Arm(float side) => side < 0f ? armLeft : armRight;

        public static int Forearm(float side) => side < 0f ? forearmLeft : forearmRight;

        public static int Hand(float side) => side < 0f ? handLeft : handRight;

        public static int Leg(float side) => side < 0f ? legLeft : legRight;

        public static int Shin(float side) => side < 0f ? shinLeft : shinRight;

        public static int Foot(float side) => side < 0f ? footLeft : footRight;

        public static Influence ColumnInfluence(Vector3 p, int section)
        {
            if (section >= firstHeadSection) return Influence.One(head);
            if (section == neckSection) return Influence.Blend(torso, head, 0.7f);
            if (section == neckBaseSection) return Influence.Blend(torso, head, 0.15f);
            float side = p.x >= 0f ? 1f : -1f;
            float across = Mathf.Abs(p.x);
            Influence influence = Influence.Blend(hips, torso, Smooth(0.875f, 1.03f, p.y));
            influence = influence.With(Arm(side), Smooth(0.17f, 0.25f, across) * Smooth(1.14f, 1.25f, p.y) * 0.3f);
            influence = influence.With(Leg(side), (1f - Smooth(0.72f, 0.86f, p.y)) * Smooth(0.02f, 0.14f, across) * 0.42f);
            return influence;
        }

        public static Influence TorsoInfluence(Vector3 p)
        {
            if (p.y > 1.355f) return Influence.Blend(torso, head, Smooth(1.36f, 1.41f, p.y) * 0.7f);
            return ColumnInfluence(p, 5);
        }

        public static Influence ArmInfluence(float side, int ring)
        {
            switch (ring)
            {
                case 0: return Influence.Blend(torso, Arm(side), 0.4f);
                case 1: return Influence.Blend(torso, Arm(side), 0.7f);
                case 2: return Influence.Blend(torso, Arm(side), 0.92f);
                case 5: return Influence.Blend(Arm(side), Forearm(side), 0.14f);
                case 6: return Influence.Blend(Arm(side), Forearm(side), 0.5f);
                case 7: return Influence.Blend(Arm(side), Forearm(side), 0.86f);
                case 10: return Influence.Blend(Forearm(side), Hand(side), 0.45f);
                default:
                    if (ring < elbowRing) return Influence.One(Arm(side));
                    if (ring < wristRing) return Influence.One(Forearm(side));
                    return Influence.One(Hand(side));
            }
        }

        public static Influence LegInfluence(float side, int ring)
        {
            switch (ring)
            {
                case 0: return Influence.Blend(hips, Leg(side), 0.78f);
                case 3: return Influence.Blend(Leg(side), Shin(side), 0.15f);
                case 4: return Influence.Blend(Leg(side), Shin(side), 0.5f);
                case 5: return Influence.Blend(Leg(side), Shin(side), 0.85f);
                case 8: return Influence.Blend(Shin(side), Foot(side), 0.35f);
                default: return Influence.One(ring < 3 ? Leg(side) : Shin(side));
            }
        }

        public static Influence FootInfluence(float side, int ring) => ring == 0 ? Influence.Blend(Shin(side), Foot(side), 0.8f) : Influence.One(Foot(side));

        public static int ArmGroup(float side) => side < 0f ? CharacterLook.armLeftGroup : CharacterLook.armRightGroup;

        public static int LegGroup(float side) => side < 0f ? CharacterLook.legLeftGroup : CharacterLook.legRightGroup;

        public static float ArmAlong(int ring)
        {
            float along = 0f;
            for (int i = Mathf.Min(ring, wristRing); i < Mathf.Max(ring, wristRing); i++) along += Vector3.Distance(armRings[i].center, armRings[i + 1].center);
            return ring <= wristRing ? along : -along;
        }

        public static void MapAround(Sculpt sculpt, int[] ring, int group, float along, Vector3 up, Vector3 outer)
        {
            Vector3 center = sculpt.Center(ring);
            Vector3 across = Vector3.Cross(up, outer);
            foreach (int index in ring)
            {
                Vector3 d = sculpt.Position(index) - center;
                sculpt.Map(index, group, Mathf.Atan2(Vector3.Dot(d, across), Vector3.Dot(d, outer)) / (Mathf.PI * 2f), along);
            }
        }

        static void MapColumn(Sculpt sculpt, int[] ring, int group)
        {
            int half = ring.Length / 2;
            float total = 0f;
            for (int j = 0; j < ring.Length; j++) total += Vector3.Distance(sculpt.Position(ring[j]), sculpt.Position(ring[(j + 1) % ring.Length]));
            float scale = 1f / total;
            float right = 0f;
            float left = 0f;
            sculpt.Map(ring[0], group, 0f, sculpt.Position(ring[0]).y);
            for (int j = 1; j <= half; j++)
            {
                right += Vector3.Distance(sculpt.Position(ring[j - 1]), sculpt.Position(ring[j]));
                sculpt.Map(ring[j], group, j == half ? 0.5f : right * scale, sculpt.Position(ring[j]).y);
                int k = ring.Length - j;
                if (k == half) break;
                left += Vector3.Distance(sculpt.Position(ring[(k + 1) % ring.Length]), sculpt.Position(ring[k]));
                sculpt.Map(ring[k], group, -left * scale, sculpt.Position(ring[k]).y);
            }
        }

        public static int[] Ring(Sculpt sculpt, RingSpec spec, int sides, Influence influence, Vector3 reference)
        {
            Vector3 axis = spec.axis.normalized;
            Vector3 front = Vector3.ProjectOnPlane(reference, axis);
            if (front.sqrMagnitude < 1e-6f) front = Vector3.ProjectOnPlane(Vector3.up, axis);
            front.Normalize();
            Vector3 across = Vector3.Cross(axis, front).normalized;
            var ring = new int[sides];
            for (int k = 0; k < sides; k++)
            {
                float angle = k * Mathf.PI * 2f / sides;
                Vector3 offset = front * (spec.front * Super(Mathf.Cos(angle), spec.squareness)) + across * (spec.side * Super(Mathf.Sin(angle), spec.squareness));
                ring[k] = sculpt.Add(spec.center + offset, influence);
            }
            return ring;
        }

        public static Vector3 RingPoint(RingSpec spec, float angle, Vector3 reference)
        {
            Vector3 axis = spec.axis.normalized;
            Vector3 front = Vector3.ProjectOnPlane(reference, axis);
            if (front.sqrMagnitude < 1e-6f) front = Vector3.ProjectOnPlane(Vector3.up, axis);
            front.Normalize();
            Vector3 across = Vector3.Cross(axis, front).normalized;
            return spec.center + front * (spec.front * Super(Mathf.Cos(angle), spec.squareness)) + across * (spec.side * Super(Mathf.Sin(angle), spec.squareness));
        }

        public static void Build(Sculpt sculpt)
        {
            int[][] rings = BuildColumn(sculpt);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                int[] hole = HoleLoop(rings, side);
                RoundHole(sculpt, hole, side);
                BuildArm(sculpt, side, hole);
            }
            int crotch = sculpt.Add(crotchPoint, Influence.Blend(hips, legLeft, 0.2f).With(legRight, 0.2f));
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                BuildLeg(sculpt, side, CrotchLoop(rings[0], crotch, side));
            }
        }

        static int[][] BuildColumn(Sculpt sculpt)
        {
            var rings = new int[column.Length][];
            for (int i = 0; i < column.Length; i++)
            {
                rings[i] = new int[columnSides];
                for (int j = 0; j < columnSides; j++)
                {
                    Vector3 p = column[i].Point(j * Mathf.PI * 2f / columnSides);
                    rings[i][j] = sculpt.Add(p, ColumnInfluence(p, i));
                }
                if (i <= neckBaseSection) MapColumn(sculpt, rings[i], CharacterLook.torsoGroup);
                if (i >= neckBaseSection) MapColumn(sculpt, rings[i], CharacterLook.headGroup);
            }
            for (int i = 0; i + 1 < column.Length; i++)
            {
                int slot = i < neckBaseSection ? CharacterLook.torsoSkin : CharacterLook.headSkin;
                Vector3 axis = new Vector3(0f, (column[i].y + column[i + 1].y) * 0.5f, (column[i].offset + column[i + 1].offset) * 0.5f);
                for (int j = 0; j < columnSides; j++)
                {
                    if (InHole(i, j)) continue;
                    int next = (j + 1) % columnSides;
                    Vector3 center = (sculpt.Position(rings[i][j]) + sculpt.Position(rings[i][next]) + sculpt.Position(rings[i + 1][next]) + sculpt.Position(rings[i + 1][j])) * 0.25f;
                    Vector3 outward = center - axis;
                    outward.y *= 0.25f;
                    sculpt.Quad(rings[i][j], rings[i][next], rings[i + 1][next], rings[i + 1][j], outward, slot);
                }
            }
            int pole = sculpt.Add(crownPole, Influence.One(head));
            sculpt.Map(pole, CharacterLook.headGroup, float.NaN, crownPole.y);
            sculpt.Fan(rings[column.Length - 1], pole, crownPole - Vector3.up * 0.2f, CharacterLook.headSkin);
            return rings;
        }

        static bool InHole(int lower, int column)
        {
            if (lower != armpitSection && lower != shoulderSection) return false;
            return (column >= 4 && column < 8) || (column >= 16 && column < 20);
        }

        static int[] HoleLoop(int[][] rings, float side)
        {
            int start = side > 0f ? 4 : 16;
            var loop = new int[12];
            for (int i = 0; i < 5; i++)
            {
                loop[i] = rings[armpitSection][start + i];
                loop[6 + i] = rings[shoulderTopSection][start + 4 - i];
            }
            loop[5] = rings[shoulderSection][start + 4];
            loop[11] = rings[shoulderSection][start];
            return loop;
        }

        static void RoundHole(Sculpt sculpt, int[] loop, float side)
        {
            Vector3 center = sculpt.Center(loop);
            for (int k = 0; k < loop.Length; k++)
            {
                Vector3 p = sculpt.Position(loop[k]);
                float angle = (330f - 30f * k) * Mathf.Deg2Rad;
                var target = new Vector3(p.x, center.y + Mathf.Sin(angle) * holeRadius.y, center.z + side * Mathf.Cos(angle) * holeRadius.x);
                sculpt.Move(loop[k], Vector3.Lerp(p, target, 0.85f));
                if (sculpt.TryCoord(loop[k], CharacterLook.torsoGroup, out Vector2 coord)) sculpt.Map(loop[k], CharacterLook.torsoGroup, coord.x, sculpt.Position(loop[k]).y);
            }
        }

        static int[] CrotchLoop(int[] ring, int crotch, float side)
        {
            var loop = new int[legSides];
            int half = columnSides / 2;
            for (int i = 0; i <= half; i++) loop[i] = side > 0f ? ring[i] : ring[(half + i) % columnSides];
            loop[half + 1] = crotch;
            return loop;
        }

        static void MapArm(Sculpt sculpt, float side, int[] ring, Vector3 axis, float along)
        {
            Vector3 down = axis.normalized;
            MapAround(sculpt, ring, ArmGroup(side), along, -down, new Vector3(-down.y * side, down.x * side, 0f).normalized);
        }

        static void BuildArm(Sculpt sculpt, float side, int[] hole)
        {
            int slot = CharacterLook.mapped + ArmGroup(side);
            MapArm(sculpt, side, hole, new Vector3(side, 0f, 0f), ArmAlong(0) + 0.026f);
            foreach (int index in hole) sculpt.Reweight(index, Influence.Blend(torso, Arm(side), 0.15f));
            int[] previous = hole;
            for (int r = 0; r < armRings.Length; r++)
            {
                RingSpec spec = armRings[r].Mirrored(side);
                int[] ring = Ring(sculpt, spec, armSides, ArmInfluence(side, r), Vector3.forward);
                MapArm(sculpt, side, ring, spec.axis, ArmAlong(r));
                previous = sculpt.Bridge(previous, ring, slot);
            }
            BuildThumb(sculpt, side);
            Vector3 tip = handTip;
            tip.x *= side;
            int apex = sculpt.Add(tip, Influence.One(Hand(side)));
            sculpt.Map(apex, ArmGroup(side), float.NaN, ArmAlong(armRings.Length - 1) - 0.012f);
            sculpt.Fan(previous, apex, tip + Vector3.up * 0.04f, slot);
            for (int i = 0; i < fingerAcross.Length; i++) BuildFinger(sculpt, side, i);
        }

        static void BuildFinger(Sculpt sculpt, float side, int finger)
        {
            float radius = fingerRadius[finger];
            float length = fingerLength[finger];
            var root = new Vector3(side * 0.309f, 0.712f, fingerAcross[finger] + 0.003f);
            var path = new[]
            {
                root,
                root + new Vector3(-side * 0.001f, -length * 0.42f, 0f),
                root + new Vector3(-side * 0.0085f, -length * 0.82f, -fingerAcross[finger] * 0.04f),
                root + new Vector3(-side * 0.0215f, -length * 1.08f, -fingerAcross[finger] * 0.09f)
            };
            Shapes.Tube(sculpt, path, new[] { radius, radius, radius * 0.96f, radius * 0.72f }, 8, Influence.One(Hand(side)), CharacterLook.skin, false, true, Vector3.forward);
        }

        static void BuildThumb(Sculpt sculpt, float side)
        {
            var path = new[]
            {
                new Vector3(side * 0.3f, 0.765f, 0.034f),
                new Vector3(side * 0.294f, 0.752f, 0.054f),
                new Vector3(side * 0.287f, 0.736f, 0.0685f),
                new Vector3(side * 0.28f, 0.7175f, 0.0755f),
                new Vector3(side * 0.274f, 0.699f, 0.0765f)
            };
            Shapes.Tube(sculpt, path, new[] { 0.0205f, 0.0212f, 0.0196f, 0.0184f, 0.0136f }, 9, Influence.One(Hand(side)), CharacterLook.skin, false, true, Vector3.forward);
        }

        static void MapLeg(Sculpt sculpt, float side, int[] ring, Vector3 up, Vector3 outer, float along) => MapAround(sculpt, ring, LegGroup(side), along, up, outer);

        static void BuildLeg(Sculpt sculpt, float side, int[] loop)
        {
            int slot = CharacterLook.mapped + LegGroup(side);
            MapLeg(sculpt, side, loop, Vector3.up, Vector3.forward, column[0].y);
            foreach (int index in loop) RemapHeight(sculpt, index, LegGroup(side));
            int[] previous = loop;
            for (int r = 0; r < legRings.Length; r++)
            {
                int[] ring = Ring(sculpt, legRings[r].Mirrored(side), legSides, LegInfluence(side, r), Vector3.forward);
                MapLeg(sculpt, side, ring, Vector3.up, Vector3.forward, legRings[r].center.y);
                previous = sculpt.Bridge(previous, ring, slot);
            }
            FootSegment(sculpt, side, previous, bareFootRings, 0, CharacterLook.ghost);
        }

        static void RemapHeight(Sculpt sculpt, int index, int group)
        {
            if (sculpt.TryCoord(index, group, out Vector2 coord)) sculpt.Map(index, group, coord.x, sculpt.Position(index).y);
        }

        static float FootAlong(RingSpec[] rings, int ring)
        {
            float along = legRings[ankleRing].center.y - Vector3.Distance(legRings[ankleRing].center, rings[0].center);
            for (int i = 1; i <= ring; i++) along -= Vector3.Distance(rings[i - 1].center, rings[i].center);
            return along;
        }

        static int[] FootSegment(Sculpt sculpt, float side, int[] previous, RingSpec[] rings, int ring, int slot)
        {
            RingSpec mirrored = rings[ring].Mirrored(side);
            int[] next = Ring(sculpt, mirrored, legSides, FootInfluence(side, ring), Vector3.up);
            FlattenSole(sculpt, next);
            Vector3 down = mirrored.axis.normalized;
            MapLeg(sculpt, side, next, -down, Vector3.ProjectOnPlane(Vector3.up + Vector3.forward * 0.2f, down).normalized, FootAlong(rings, ring));
            return sculpt.Bridge(previous, next, slot);
        }

        static int[] AnkleRing(Sculpt sculpt, float side)
        {
            int[] upper = Ring(sculpt, legRings[ankleRing - 1].Mirrored(side), legSides, LegInfluence(side, ankleRing - 1), Vector3.forward);
            int[] ankle = Ring(sculpt, legRings[ankleRing].Mirrored(side), legSides, LegInfluence(side, ankleRing), Vector3.forward);
            MapLeg(sculpt, side, ankle, Vector3.up, Vector3.forward, legRings[ankleRing].center.y);
            return sculpt.Bridge(upper, ankle, CharacterLook.ghost);
        }

        public static void BuildFeet(Sculpt sculpt, bool sock)
        {
            BuildFoot(sculpt, sock, -1f);
            BuildFoot(sculpt, sock, 1f);
        }

        public static void BuildFoot(Sculpt sculpt, bool sock, float side)
        {
            int slot = CharacterLook.mapped + LegGroup(side);
            int[] previous = AnkleRing(sculpt, side);
            RingSpec[] rings = sock ? footRings : bareFootRings;
            for (int r = 0; r < rings.Length; r++) previous = FootSegment(sculpt, side, previous, rings, r, slot);
            Influence foot = Influence.One(Foot(side));
            Vector3 tip = sock ? toeTip : new Vector3(0.137f, 0.032f, 0.16f);
            tip.x *= side;
            int apex = sculpt.Add(tip, foot);
            sculpt.Map(apex, LegGroup(side), float.NaN, FootAlong(rings, rings.Length - 1) - 0.02f);
            sculpt.Fan(previous, apex, tip - Vector3.forward * 0.06f, slot);
            if (sock) return;
            for (int i = 0; i < toeAcross.Length; i++)
            {
                float radius = toeRadius[i];
                var center = new Vector3(side * (0.136f + toeAcross[i]), radius * 0.98f, toeReach[i]);
                Quaternion turn = Quaternion.Euler(6f, side * (toeAcross[i] * 180f), 0f);
                Shapes.Blob(sculpt, center, new Vector3(radius, radius * 1.02f, radius * 1.5f), turn, 2.2f, 2.2f, 6, 8, foot, CharacterLook.skin);
            }
        }

        static void FlattenSole(Sculpt sculpt, int[] ring)
        {
            for (int i = 0; i < ring.Length; i++)
            {
                Vector3 p = sculpt.Position(ring[i]);
                if (p.y < 0.006f) sculpt.Move(ring[i], new Vector3(p.x, 0f, p.z));
            }
        }

        public static Section ColumnAt(float y, int first, int last)
        {
            if (y <= column[first].y) return column[first];
            for (int i = first; i < last; i++)
            {
                if (y > column[i + 1].y) continue;
                float t = (y - column[i].y) / Mathf.Max(0.0001f, column[i + 1].y - column[i].y);
                return Section.Lerp(column[i], column[i + 1], t);
            }
            return column[last];
        }

        public static Section HeadAt(float y)
        {
            Section last = column[column.Length - 1];
            if (y <= last.y) return ColumnAt(y, firstHeadSection, column.Length - 1);
            float t = Mathf.Clamp01((y - last.y) / (crownPole.y - last.y));
            float shrink = Mathf.Sqrt(Mathf.Max(0f, 1f - t * t));
            return new Section(y, last.width * shrink, last.depth * shrink, last.squareness, Mathf.Lerp(last.offset, crownPole.z, t));
        }

        public static Section TorsoAt(float y) => ColumnAt(y, 0, neckBaseSection);

        public static Vector3 HeadFront(float x, float y)
        {
            Section section = HeadAt(y);
            float ratio = Mathf.Clamp(x / section.width, -0.999f, 0.999f);
            float sine = Mathf.Sign(ratio) * Mathf.Pow(Mathf.Abs(ratio), section.squareness / 2f);
            float theta = Mathf.Asin(Mathf.Clamp(sine, -1f, 1f));
            return section.Point(theta);
        }

        public static Vector3 HeadSurface(float theta, float y) => HeadAt(y).Point(theta);

        public static Vector3 HeadNormal(float theta, float y)
        {
            const float step = 0.004f;
            Vector3 dTheta = HeadSurface(theta + step, y) - HeadSurface(theta - step, y);
            Vector3 dY = HeadSurface(theta, y + step) - HeadSurface(theta, y - step);
            Vector3 normal = Vector3.Cross(dY.normalized, dTheta.normalized).normalized;
            Vector3 radial = HeadSurface(theta, y) - new Vector3(0f, y, HeadAt(y).offset);
            return Vector3.Dot(normal, radial) < 0f ? -normal : normal;
        }

        public static Vector3 TorsoSurface(float theta, float y) => TorsoAt(y).Point(theta);

        public static Vector3 TorsoNormal(float theta, float y)
        {
            const float step = 0.004f;
            Vector3 dTheta = TorsoSurface(theta + step, y) - TorsoSurface(theta - step, y);
            Vector3 dY = TorsoSurface(theta, y + step) - TorsoSurface(theta, y - step);
            Vector3 normal = Vector3.Cross(dY.normalized, dTheta.normalized).normalized;
            Vector3 radial = TorsoSurface(theta, y) - new Vector3(0f, y, TorsoAt(y).offset);
            return Vector3.Dot(normal, radial) < 0f ? -normal : normal;
        }
    }
}
