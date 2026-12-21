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
        public const int thumbSides = 6;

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
            new Section(1.44f, 0.224f, 0.202f, 2.7f, 0.012f),
            new Section(1.51f, 0.244f, 0.222f, 2.9f, 0.01f),
            new Section(1.6f, 0.248f, 0.226f, 3f, 0.006f),
            new Section(1.69f, 0.244f, 0.222f, 3f, 0f),
            new Section(1.76f, 0.224f, 0.206f, 2.8f, -0.004f),
            new Section(1.808f, 0.182f, 0.166f, 2.6f, -0.008f),
            new Section(1.838f, 0.112f, 0.102f, 2.3f, -0.01f)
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
            new RingSpec(new Vector3(0.28f, 1.288f, 0f), new Vector3(1f, -0.35f, 0f), 0.08f, 0.084f, 2.2f),
            new RingSpec(new Vector3(0.311f, 1.262f, 0f), new Vector3(0.55f, -1f, 0f), 0.084f, 0.084f, 2.2f),
            new RingSpec(new Vector3(0.32f, 1.2f, 0f), new Vector3(0.08f, -1f, 0f), 0.083f, 0.085f, 2.2f),
            new RingSpec(new Vector3(0.316f, 1.13f, 0f), new Vector3(0f, -1f, 0f), 0.08f, 0.082f, 2.2f),
            new RingSpec(new Vector3(0.313f, 1.07f, 0f), new Vector3(0f, -1f, 0f), 0.075f, 0.077f, 2.2f),
            new RingSpec(new Vector3(0.31f, 1.03f, -0.002f), new Vector3(0f, -1f, 0f), 0.072f, 0.074f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.99f, 0f), new Vector3(0f, -1f, 0f), 0.07f, 0.072f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.9f, 0.004f), new Vector3(0f, -1f, 0f), 0.065f, 0.067f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.828f, 0.004f), new Vector3(0f, -1f, 0f), 0.057f, 0.059f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.792f, 0.004f), new Vector3(0f, -1f, 0f), 0.053f, 0.055f, 2.2f),
            new RingSpec(new Vector3(0.31f, 0.764f, 0.006f), new Vector3(0f, -1f, 0f), 0.046f, 0.057f, 2.4f),
            new RingSpec(new Vector3(0.31f, 0.727f, 0.008f), new Vector3(0f, -1f, 0f), 0.05f, 0.061f, 2.5f),
            new RingSpec(new Vector3(0.31f, 0.69f, 0.006f), new Vector3(0f, -1f, 0f), 0.049f, 0.058f, 2.5f),
            new RingSpec(new Vector3(0.31f, 0.66f, 0.004f), new Vector3(0f, -1f, 0f), 0.039f, 0.046f, 2.3f)
        };

        public static readonly Vector3 handTip = new Vector3(0.31f, 0.643f, 0.002f);
        public const int sleeveShortRing = 3;
        public const int elbowRing = 5;
        public const int wristRing = 9;
        public const int handFirstRing = 10;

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
            new RingSpec(new Vector3(0.135f, 0.054f, 0.13f), new Vector3(0f, 0f, 1f), 0.08f, 0.055f, 2.8f),
            new RingSpec(new Vector3(0.135f, 0.049f, 0.176f), new Vector3(0f, 0f, 1f), 0.068f, 0.047f, 2.6f)
        };

        public static readonly Vector3 toeTip = new Vector3(0.135f, 0.046f, 0.199f);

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
                case 0: return Influence.Blend(torso, Arm(side), 0.55f);
                case 1: return Influence.Blend(torso, Arm(side), 0.86f);
                case 4: return Influence.Blend(Arm(side), Forearm(side), 0.14f);
                case 5: return Influence.Blend(Arm(side), Forearm(side), 0.5f);
                case 6: return Influence.Blend(Arm(side), Forearm(side), 0.86f);
                case 9: return Influence.Blend(Forearm(side), Hand(side), 0.45f);
                default:
                    if (ring < 4) return Influence.One(Arm(side));
                    if (ring < 9) return Influence.One(Forearm(side));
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

        public static int ArmSlot(int segment)
        {
            if (segment < sleeveShortRing) return CharacterLook.upperArmTop;
            if (segment < elbowRing) return CharacterLook.upperArmLow;
            if (segment < wristRing) return CharacterLook.forearm;
            return CharacterLook.skin;
        }

        public static int LegSlot(int segment)
        {
            if (segment == 0) return CharacterLook.thighTop;
            if (segment <= shortsRing) return CharacterLook.thighMid;
            if (segment <= kneeRing + 1) return CharacterLook.legLow;
            if (segment <= ankleRing) return CharacterLook.shin;
            return CharacterLook.skin;
        }

        public static int ColumnSlot(int lower)
        {
            if (lower < beltLowSection) return CharacterLook.pelvis;
            if (lower == beltLowSection) return CharacterLook.waistBand;
            if (lower < neckBaseSection) return CharacterLook.torso;
            return CharacterLook.skin;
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
            BuildEars(sculpt);
            BuildNose(sculpt);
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
            }
            for (int i = 0; i + 1 < column.Length; i++)
            {
                int slot = ColumnSlot(i);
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
            sculpt.Fan(rings[column.Length - 1], pole, crownPole - Vector3.up * 0.2f, CharacterLook.skin);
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

        static void BuildArm(Sculpt sculpt, float side, int[] hole)
        {
            int[] previous = hole;
            for (int r = 0; r < armRings.Length; r++)
            {
                int[] ring = Ring(sculpt, armRings[r].Mirrored(side), armSides, ArmInfluence(side, r), Vector3.forward);
                int slot = r == 0 ? CharacterLook.upperArmTop : ArmSlot(r - 1);
                if (r != handFirstRing + 1)
                {
                    previous = sculpt.Bridge(previous, ring, slot);
                    continue;
                }
                int[] aligned = sculpt.Align(previous, ring);
                int middle = Closest(sculpt, previous, new Vector3(-side * 0.5f, 0f, 0.85f));
                int first = (middle + armSides - 1) % armSides;
                BridgeSkipping(sculpt, previous, aligned, slot, first);
                int last = (middle + 1) % armSides;
                int[] loop = { previous[first], previous[middle], previous[last], aligned[last], aligned[middle], aligned[first] };
                BuildThumb(sculpt, side, loop);
                previous = aligned;
            }
            Vector3 tip = handTip;
            tip.x *= side;
            sculpt.Cap(previous, tip, Influence.One(Hand(side)), CharacterLook.skin);
        }

        static int Closest(Sculpt sculpt, int[] ring, Vector3 direction)
        {
            Vector3 center = sculpt.Center(ring);
            int best = 0;
            float score = float.MinValue;
            for (int i = 0; i < ring.Length; i++)
            {
                float dot = Vector3.Dot((sculpt.Position(ring[i]) - center).normalized, direction.normalized);
                if (dot <= score) continue;
                score = dot;
                best = i;
            }
            return best;
        }

        static void BridgeSkipping(Sculpt sculpt, int[] lower, int[] upper, int slot, int skipFrom)
        {
            Vector3 axis = (sculpt.Center(lower) + sculpt.Center(upper)) * 0.5f;
            int count = lower.Length;
            for (int i = 0; i < count; i++)
            {
                if ((i - skipFrom + count) % count < 2) continue;
                int next = (i + 1) % count;
                Vector3 center = (sculpt.Position(lower[i]) + sculpt.Position(lower[next]) + sculpt.Position(upper[next]) + sculpt.Position(upper[i])) * 0.25f;
                sculpt.Quad(lower[i], lower[next], upper[next], upper[i], center - axis, slot);
            }
        }

        static void BuildThumb(Sculpt sculpt, float side, int[] loop)
        {
            Vector3 root = sculpt.Center(loop);
            Vector3 direction = new Vector3(-side * 0.55f, -0.55f, 0.9f).normalized;
            Influence hand = Influence.One(Hand(side));
            int[] ring = loop;
            float[] distances = { 0.017f, 0.036f, 0.051f };
            float[] radii = { 0.024f, 0.023f, 0.018f };
            for (int i = 0; i < distances.Length; i++)
            {
                var spec = new RingSpec(root + direction * distances[i], direction, radii[i], radii[i] * 0.9f, 2.2f);
                ring = sculpt.Bridge(ring, Ring(sculpt, spec, thumbSides, hand, Vector3.up), CharacterLook.skin);
            }
            sculpt.Cap(ring, root + direction * 0.063f, hand, CharacterLook.skin);
        }

        static void BuildLeg(Sculpt sculpt, float side, int[] loop)
        {
            int[] previous = loop;
            for (int r = 0; r < legRings.Length; r++)
            {
                int[] ring = Ring(sculpt, legRings[r].Mirrored(side), legSides, LegInfluence(side, r), Vector3.forward);
                previous = sculpt.Bridge(previous, ring, LegSlot(r));
            }
            for (int r = 0; r < footRings.Length; r++)
            {
                int[] ring = Ring(sculpt, footRings[r].Mirrored(side), legSides, FootInfluence(side, r), Vector3.up);
                FlattenSole(sculpt, ring);
                previous = sculpt.Bridge(previous, ring, CharacterLook.skin);
            }
            Vector3 tip = toeTip;
            tip.x *= side;
            sculpt.Cap(previous, tip, Influence.One(Foot(side)), CharacterLook.skin);
        }

        static void FlattenSole(Sculpt sculpt, int[] ring)
        {
            for (int i = 0; i < ring.Length; i++)
            {
                Vector3 p = sculpt.Position(ring[i]);
                if (p.y < 0.006f) sculpt.Move(ring[i], new Vector3(p.x, 0f, p.z));
            }
        }

        static void BuildEars(Sculpt sculpt)
        {
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                Vector3 center = new Vector3(side * 0.246f, 1.565f, -0.004f);
                Shapes.Ellipsoid(sculpt, center, new Vector3(0.026f, 0.058f, 0.044f), Quaternion.Euler(0f, side * -12f, side * 8f), 6, 10, Influence.One(head), CharacterLook.skin);
                Shapes.Ellipsoid(sculpt, center + new Vector3(side * 0.013f, 0.002f, 0.004f), new Vector3(0.012f, 0.036f, 0.026f), Quaternion.Euler(0f, side * -12f, side * 8f), 4, 8, Influence.One(head), CharacterLook.skinShade);
            }
        }

        static void BuildNose(Sculpt sculpt)
        {
            Vector3 front = HeadFront(0f, 1.532f);
            Shapes.Ellipsoid(sculpt, front + new Vector3(0f, 0f, 0.008f), new Vector3(0.027f, 0.022f, 0.02f), Quaternion.identity, 5, 8, Influence.One(head), CharacterLook.skin);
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
            Vector3 normal = Vector3.Cross(dY, dTheta).normalized;
            Vector3 radial = HeadSurface(theta, y) - new Vector3(0f, y, HeadAt(y).offset);
            return Vector3.Dot(normal, radial) < 0f ? -normal : normal;
        }

        public static Vector3 TorsoSurface(float theta, float y) => TorsoAt(y).Point(theta);

        public static Vector3 TorsoNormal(float theta, float y)
        {
            const float step = 0.004f;
            Vector3 dTheta = TorsoSurface(theta + step, y) - TorsoSurface(theta - step, y);
            Vector3 dY = TorsoSurface(theta, y + step) - TorsoSurface(theta, y - step);
            Vector3 normal = Vector3.Cross(dY, dTheta).normalized;
            Vector3 radial = TorsoSurface(theta, y) - new Vector3(0f, y, TorsoAt(y).offset);
            return Vector3.Dot(normal, radial) < 0f ? -normal : normal;
        }
    }
}
