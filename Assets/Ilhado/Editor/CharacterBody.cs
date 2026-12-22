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
        public const int shoulderLeft = 18;
        public const int shoulderRight = 19;
        public const int thighLeft = 20;
        public const int thighRight = 21;
        public const int fingersLeft = 22;
        public const int tipsLeft = 23;
        public const int indexLeft = 24;
        public const int indexTipLeft = 25;
        public const int thumbLeft = 26;
        public const int fingersRight = 27;
        public const int tipsRight = 28;
        public const int indexRight = 29;
        public const int indexTipRight = 30;
        public const int thumbRight = 31;
        public const int toesLeft = 32;
        public const int toesRight = 33;
        public const int boneCount = 34;
        public const int jointsPerHand = 5;

        public const int columnSides = 24;
        public const int armSides = 16;
        public const int legSides = 16;

        public static readonly string[] boneNames = { "Rig", "Hips", "Torso", "Head", "Eyes", "Ponytail", "ArmL", "ForearmL", "HandL", "ArmR", "ForearmR", "HandR", "LegL", "ShinL", "FootL", "LegR", "ShinR", "FootR", "ShoulderL", "ShoulderR", "ThighL", "ThighR", "FingersL", "TipsL", "IndexL", "IndexTipL", "ThumbL", "FingersR", "TipsR", "IndexR", "IndexTipR", "ThumbR", "ToesL", "ToesR" };
        public static readonly int[] boneParents = { -1, rig, hips, torso, head, head, torso, armLeft, forearmLeft, torso, armRight, forearmRight, hips, legLeft, shinLeft, hips, legRight, shinRight, torso, torso, hips, hips, handLeft, fingersLeft, handLeft, indexLeft, handLeft, handRight, fingersRight, handRight, indexRight, handRight, footLeft, footRight };

        public static readonly Vector3[] boneLocal =
        {
            Vector3.zero,
            new Vector3(0f, 0.8f, 0f),
            new Vector3(0f, 0.08f, 0f),
            new Vector3(0f, 0.52f, 0f),
            new Vector3(0f, 0.183f, 0.228f),
            new Vector3(0f, 0.3f, -0.215f),
            new Vector3(-0.31f, 0.405f, 0f),
            new Vector3(0f, -0.265f, 0f),
            new Vector3(0f, -0.245f, 0f),
            new Vector3(0.31f, 0.405f, 0f),
            new Vector3(0f, -0.265f, 0f),
            new Vector3(0f, -0.245f, 0f),
            new Vector3(-0.12f, 0f, 0f),
            new Vector3(0f, -0.37f, 0f),
            new Vector3(0f, -0.34f, 0f),
            new Vector3(0.12f, 0f, 0f),
            new Vector3(0f, -0.37f, 0f),
            new Vector3(0f, -0.34f, 0f),
            new Vector3(-0.31f, 0.405f, 0f),
            new Vector3(0.31f, 0.405f, 0f),
            new Vector3(-0.12f, 0f, 0f),
            new Vector3(0.12f, 0f, 0f),
            new Vector3(-0.002f, -0.0795f, 0f),
            new Vector3(0.0106f, -0.0418f, 0f),
            new Vector3(-0.002f, -0.0778f, 0.0438f),
            new Vector3(0.0064f, -0.0402f, 0.0036f),
            new Vector3(0.003f, -0.0285f, 0.0455f),
            new Vector3(0.002f, -0.0795f, 0f),
            new Vector3(-0.0106f, -0.0418f, 0f),
            new Vector3(0.002f, -0.0778f, 0.0438f),
            new Vector3(-0.0064f, -0.0402f, 0.0036f),
            new Vector3(-0.003f, -0.0285f, 0.0455f),
            new Vector3(0f, -0.07f, 0.138f),
            new Vector3(0f, -0.07f, 0.138f)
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
        const int holeStart = 3;
        const int holeSpan = 6;
        public static readonly Vector2 holeRadius = new Vector2(0.1f, 0.0675f);
        public static readonly Vector3 crownPole = new Vector3(0f, 1.851f, -0.01f);
        static readonly Vector3[] crotchStrip = { new Vector3(0f, 0.7245f, 0.0795f), new Vector3(0f, 0.708f, 0.002f), new Vector3(0f, 0.7165f, -0.0805f) };

        public static readonly RingSpec[] armRings =
        {
            new RingSpec(new Vector3(0.2568f, 1.2715f, 0f), new Vector3(0.97f, -0.242f, 0f), 0.0658f, 0.0955f, 2.2f),
            new RingSpec(new Vector3(0.2793f, 1.2621f, 0f), new Vector3(0.848f, -0.53f, 0f), 0.072f, 0.0915f, 2.2f),
            new RingSpec(new Vector3(0.2987f, 1.247f, 0f), new Vector3(0.643f, -0.766f, 0f), 0.0753f, 0.0885f, 2.2f),
            new RingSpec(new Vector3(0.3122f, 1.226f, 0f), new Vector3(0.375f, -0.927f, 0f), 0.077f, 0.0865f, 2.2f),
            new RingSpec(new Vector3(0.3171f, 1.2f, 0f), new Vector3(0.1045f, -0.9945f, 0f), 0.0785f, 0.0855f, 2.2f),
            new RingSpec(new Vector3(0.3172f, 1.166f, 0f), new Vector3(0f, -1f, 0f), 0.0785f, 0.0845f, 2.2f),
            new RingSpec(new Vector3(0.316f, 1.125f, 0f), new Vector3(0f, -1f, 0f), 0.0775f, 0.082f, 2.2f),
            new RingSpec(new Vector3(0.313f, 1.062f, 0f), new Vector3(0f, -1f, 0f), 0.0745f, 0.0775f, 2.2f),
            new RingSpec(new Vector3(0.31f, 1.02f, -0.002f), new Vector3(0f, -1f, 0f), 0.072f, 0.074f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.98f, 0f), new Vector3(0f, -1f, 0f), 0.07f, 0.072f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.912f, 0.003f), new Vector3(0f, -1f, 0f), 0.0635f, 0.066f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.843f, 0.002f), new Vector3(0f, -1f, 0f), 0.049f, 0.0535f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.787f, 0.001f), new Vector3(0f, -1f, 0f), 0.0385f, 0.0455f, 2.2f)
        };

        static readonly float[] shoulderShare = { 0.24f, 0.4f, 0.57f, 0.74f, 0.88f, 0.97f };
        public const int sleeveShortRing = 6;
        public const int elbowRing = 8;
        public const int wristRing = 12;

        public static readonly RingSpec[] legRings =
        {
            new RingSpec(new Vector3(0.126f, 0.7f, 0f), new Vector3(0f, -1f, 0f), 0.116f, 0.12f, 2.2f),
            new RingSpec(new Vector3(0.131f, 0.62f, 0f), new Vector3(0f, -1f, 0f), 0.113f, 0.116f, 2.2f),
            new RingSpec(new Vector3(0.134f, 0.53f, 0.005f), new Vector3(0f, -1f, 0f), 0.104f, 0.106f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.47f, 0.008f), new Vector3(0f, -1f, 0f), 0.098f, 0.1f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.43f, 0.01f), new Vector3(0f, -1f, 0f), 0.096f, 0.098f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.39f, 0.006f), new Vector3(0f, -1f, 0f), 0.094f, 0.096f, 2.2f),
            new RingSpec(new Vector3(0.136f, 0.305f, -0.008f), new Vector3(0f, -1f, 0f), 0.0945f, 0.0985f, 2.2f),
            new RingSpec(new Vector3(0.1355f, 0.205f, -0.0065f), new Vector3(0f, -1f, 0f), 0.0805f, 0.0835f, 2.2f),
            new RingSpec(new Vector3(0.135f, 0.122f, 0f), new Vector3(0f, -1f, 0f), 0.0685f, 0.0715f, 2.2f)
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

        public static int Shoulder(float side) => side < 0f ? shoulderLeft : shoulderRight;

        public static int Thigh(float side) => side < 0f ? thighLeft : thighRight;

        public static int Forearm(float side) => side < 0f ? forearmLeft : forearmRight;

        public static int Hand(float side) => side < 0f ? handLeft : handRight;

        public static int Leg(float side) => side < 0f ? legLeft : legRight;

        public static int Shin(float side) => side < 0f ? shinLeft : shinRight;

        public static int Toes(float side) => side < 0f ? toesLeft : toesRight;

        public static Influence FootSkin(float side, float z) => Influence.Blend(Foot(side), Toes(side), Smooth(0.112f, 0.162f, z));

        public static int Foot(float side) => side < 0f ? footLeft : footRight;

        public static Influence ColumnInfluence(Vector3 p, int section)
        {
            if (section >= firstHeadSection) return Influence.One(head);
            if (section == neckSection) return Influence.Blend(torso, head, 0.7f);
            if (section == neckBaseSection) return Influence.Blend(torso, head, 0.15f);
            float side = p.x >= 0f ? 1f : -1f;
            float across = Mathf.Abs(p.x);
            Influence influence = Influence.Blend(hips, torso, Smooth(0.875f, 1.03f, p.y));
            influence = influence.With(Shoulder(side), Smooth(0.17f, 0.25f, across) * Smooth(1.14f, 1.25f, p.y) * 0.3f);
            influence = influence.With(Thigh(side), (1f - Smooth(0.72f, 0.88f, p.y)) * Smooth(0.01f, 0.13f, across) * 0.62f);
            return influence;
        }

        public static Influence TorsoInfluence(Vector3 p)
        {
            if (p.y > 1.355f) return Influence.Blend(torso, head, Smooth(1.36f, 1.41f, p.y) * 0.7f);
            return ColumnInfluence(p, 5);
        }

        static Influence Shared(int from, int between, int to, float amount) => amount < 0.5f ? Influence.Blend(from, between, amount * 2f) : Influence.Blend(between, to, amount * 2f - 1f);

        public static Influence ArmInfluence(float side, int ring)
        {
            if (ring < shoulderShare.Length) return Shared(torso, Shoulder(side), Arm(side), shoulderShare[ring]);
            if (ring == elbowRing - 1) return Influence.Blend(Arm(side), Forearm(side), 0.14f);
            if (ring == elbowRing) return Influence.Blend(Arm(side), Forearm(side), 0.5f);
            if (ring == elbowRing + 1) return Influence.Blend(Arm(side), Forearm(side), 0.86f);
            if (ring == wristRing) return Influence.Blend(Forearm(side), Hand(side), 0.35f);
            return Influence.One(ring < elbowRing ? Arm(side) : Forearm(side));
        }

        public static Influence LegInfluence(float side, int ring)
        {
            switch (ring)
            {
                case 0: return Shared(hips, Thigh(side), Leg(side), 0.64f);
                case 1: return Shared(hips, Thigh(side), Leg(side), 0.93f);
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
            int[] crotch = CrotchPoints(sculpt, 0f);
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
                    Vector3 p = Seat(column[i].Point(j * Mathf.PI * 2f / columnSides));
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

        public static Vector3 Seat(Vector3 p)
        {
            if (p.z > -0.04f || p.y > 0.95f) return p;
            float high = (p.y - 0.79f) / (p.y > 0.79f ? 0.075f : 0.085f);
            float round = Mathf.Exp(-high * high) * Mathf.Clamp01((-0.04f - p.z) / 0.06f);
            float aside = (Mathf.Abs(p.x) - 0.1f) / 0.062f;
            float cleft = p.x / 0.03f;
            return new Vector3(p.x, p.y, p.z - round * (0.024f * Mathf.Exp(-aside * aside) - 0.006f * Mathf.Exp(-cleft * cleft)));
        }

        static bool InHole(int lower, int column)
        {
            if (lower != armpitSection && lower != shoulderSection) return false;
            return column >= holeStart && column < holeStart + holeSpan || column >= holeStart + columnSides / 2 && column < holeStart + columnSides / 2 + holeSpan;
        }

        static int[] HoleLoop(int[][] rings, float side)
        {
            int start = side > 0f ? holeStart : holeStart + columnSides / 2;
            var loop = new int[armSides];
            for (int i = 0; i <= holeSpan; i++)
            {
                loop[i] = rings[armpitSection][start + i];
                loop[holeSpan + 2 + i] = rings[shoulderTopSection][start + holeSpan - i];
            }
            loop[holeSpan + 1] = rings[shoulderSection][start + holeSpan];
            loop[holeSpan * 2 + 3] = rings[shoulderSection][start];
            return loop;
        }

        static void RoundHole(Sculpt sculpt, int[] loop, float side)
        {
            Vector3 center = sculpt.Center(loop);
            for (int k = 0; k < loop.Length; k++)
            {
                Vector3 p = sculpt.Position(loop[k]);
                float angle = (337.5f - 22.5f * k) * Mathf.Deg2Rad;
                var target = new Vector3(p.x, center.y + Mathf.Sin(angle) * holeRadius.y, center.z + side * Mathf.Cos(angle) * holeRadius.x);
                sculpt.Move(loop[k], Vector3.Lerp(p, target, 0.85f));
                if (sculpt.TryCoord(loop[k], CharacterLook.torsoGroup, out Vector2 coord)) sculpt.Map(loop[k], CharacterLook.torsoGroup, coord.x, sculpt.Position(loop[k]).y);
            }
        }

        static int[] CrotchLoop(int[] ring, int[] crotch, float side)
        {
            var loop = new int[legSides];
            int half = columnSides / 2;
            for (int i = 0; i <= half; i++) loop[i] = side > 0f ? ring[i] : ring[(half + i) % columnSides];
            for (int i = 0; i < crotch.Length; i++) loop[half + 1 + i] = side > 0f ? crotch[crotch.Length - 1 - i] : crotch[i];
            return loop;
        }

        public static int[] PelvisLoop(Sculpt sculpt, float side, float grow)
        {
            var ring = new int[columnSides];
            for (int j = 0; j < columnSides; j++)
            {
                Vector3 p = Seat(column[0].Point(j * Mathf.PI * 2f / columnSides));
                ring[j] = sculpt.Add(p + new Vector3(p.x, 0f, p.z).normalized * grow, ColumnInfluence(p, 0));
            }
            return CrotchLoop(ring, CrotchPoints(sculpt, grow), side);
        }

        static int[] CrotchPoints(Sculpt sculpt, float grow)
        {
            var crotch = new int[crotchStrip.Length];
            for (int i = 0; i < crotch.Length; i++) crotch[i] = sculpt.Add(crotchStrip[i] + Vector3.down * grow, Influence.Blend(hips, thighLeft, 0.25f).With(thighRight, 0.2f));
            return crotch;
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
            foreach (int index in hole) sculpt.Reweight(index, Shared(torso, Shoulder(side), Arm(side), 0.12f));
            int[] previous = hole;
            for (int r = 0; r <= wristRing; r++)
            {
                RingSpec spec = armRings[r].Mirrored(side);
                int[] ring = Ring(sculpt, spec, armSides, ArmInfluence(side, r), Vector3.forward);
                MapArm(sculpt, side, ring, spec.axis, ArmAlong(r));
                previous = sculpt.Bridge(previous, ring, slot);
            }
            CharacterHands.Build(sculpt, side, previous);
        }

        static void MapLeg(Sculpt sculpt, float side, int[] ring, Vector3 up, Vector3 outer, float along) => MapAround(sculpt, ring, LegGroup(side), along, up, outer);

        public static void SnapSeam(Sculpt sculpt, int[] ring, int group)
        {
            float shift = 1f;
            foreach (int index in ring)
            {
                sculpt.TryCoord(index, group, out Vector2 coord);
                float away = Mathf.Sign(coord.x) * 0.5f - coord.x;
                if (Mathf.Abs(away) < Mathf.Abs(shift)) shift = away;
            }
            foreach (int index in ring)
            {
                sculpt.TryCoord(index, group, out Vector2 coord);
                float moved = coord.x + shift;
                sculpt.Map(index, group, moved > 0.5001f ? moved - 1f : moved < -0.5001f ? moved + 1f : moved, coord.y);
            }
        }

        static void BuildLeg(Sculpt sculpt, float side, int[] loop)
        {
            int slot = CharacterLook.mapped + LegGroup(side);
            MapLeg(sculpt, side, loop, Vector3.up, Vector3.forward, column[0].y);
            SnapSeam(sculpt, loop, LegGroup(side));
            int[] previous = loop;
            for (int r = 0; r < legRings.Length; r++)
            {
                int[] ring = Ring(sculpt, legRings[r].Mirrored(side), legSides, LegInfluence(side, r), Vector3.forward);
                for (int k = 0; r < 2 && k < ring.Length; k++) sculpt.Move(ring[k], Seat(sculpt.Position(ring[k])));
                MapLeg(sculpt, side, ring, Vector3.up, Vector3.forward, legRings[r].center.y);
                previous = sculpt.Bridge(previous, ring, slot);
            }
            CharacterFeet.Build(sculpt, side, previous, CharacterLook.ghost);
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
            int[] previous = AnkleRing(sculpt, side);
            if (!sock)
            {
                CharacterFeet.Build(sculpt, side, previous, CharacterLook.skin);
                return;
            }
            CharacterFeet.Cover(sculpt, side, previous, 0.0022f, legRings[ankleRing].center.y - 0.012f, 0f, CharacterLook.mapped + LegGroup(side));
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
