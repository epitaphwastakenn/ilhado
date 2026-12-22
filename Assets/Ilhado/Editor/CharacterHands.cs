using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterHands
    {
        struct Digit
        {
            public float down;
            public float across;
            public float lift;
            public float fan;
            public Vector3 curl;
            public Vector3 length;
            public float radius;
            public int joint;
            public int tip;
        }

        const float center = 0.31f;
        const float seam = 0.009f;
        const float size = 1.1f;

        static readonly float[] knuckleAcross = { 0.0525f, 0.0268f, 0.0008f, -0.0245f, -0.0478f };
        static readonly float[] knuckleDown = { 0.0775f, 0.0835f, 0.0862f, 0.0825f, 0.0735f };
        static readonly float[] knuckleBack = { 0.0125f, 0.0178f, 0.0186f, 0.0168f, 0.0108f };
        static readonly float[] knucklePalm = { -0.0125f, -0.0156f, -0.0162f, -0.0158f, -0.0128f };

        static readonly Digit[] fingers =
        {
            new Digit { down = 0.0815f, across = 0.0398f, lift = 0.0012f, fan = 5f, curl = new Vector3(9f, 25f, 42f), length = new Vector3(0.037f, 0.0245f, 0.0195f), radius = 0.0134f, joint = CharacterBody.indexRight, tip = CharacterBody.indexTipRight },
            new Digit { down = 0.0852f, across = 0.0138f, lift = 0.0016f, fan = 1f, curl = new Vector3(14f, 31f, 48f), length = new Vector3(0.0395f, 0.0268f, 0.0198f), radius = 0.014f, joint = CharacterBody.fingersRight, tip = CharacterBody.tipsRight },
            new Digit { down = 0.0846f, across = -0.0119f, lift = 0.001f, fan = -2.5f, curl = new Vector3(18f, 37f, 55f), length = new Vector3(0.0365f, 0.0248f, 0.0192f), radius = 0.0134f, joint = CharacterBody.fingersRight, tip = CharacterBody.tipsRight },
            new Digit { down = 0.0782f, across = -0.0362f, lift = -0.0008f, fan = -7f, curl = new Vector3(21f, 41f, 60f), length = new Vector3(0.0298f, 0.0195f, 0.0172f), radius = 0.0121f, joint = CharacterBody.fingersRight, tip = CharacterBody.tipsRight }
        };

        public static void Build(Sculpt sculpt, float side, int[] wrist)
        {
            CharacterCage cage = Shape(side).Refined();
            RingSpec ring = CharacterBody.armRings[CharacterBody.wristRing].Mirrored(side);
            ring.center.y -= seam;
            var rim = cage.Rim();
            foreach (int index in rim)
            {
                Vector3 p = cage[index] - ring.center;
                float angle = Mathf.Atan2(p.x / ring.side, p.z / ring.front);
                cage[index] = ring.center + new Vector3(ring.side * CharacterBody.Super(Mathf.Sin(angle), ring.squareness), 0f, ring.front * CharacterBody.Super(Mathf.Cos(angle), ring.squareness));
            }
            Knuckles(cage, side);
            int[] map = cage.Emit(sculpt);
            var edge = new int[rim.Count];
            for (int i = 0; i < edge.Length; i++) edge[i] = map[rim[i]];
            sculpt.Stitch(wrist, edge, CharacterLook.skin);
        }

        static void Knuckles(CharacterCage cage, float side)
        {
            float wrist = CharacterBody.armRings[CharacterBody.wristRing].center.y;
            for (int i = 0; i < cage.count; i++)
            {
                Vector3 p = cage[i];
                float back = p.x * side - center;
                if (back < 0.004f) continue;
                float rise = 0f;
                foreach (Digit digit in fingers)
                {
                    var away = new Vector2((p.y - wrist + (digit.down - 0.0015f) * size) / 0.0125f, (p.z - digit.across * size) / 0.0098f);
                    rise = Mathf.Max(rise, Mathf.Exp(-away.sqrMagnitude));
                }
                cage[i] = new Vector3(p.x + side * rise * 0.0036f, p.y, p.z);
            }
        }

        public static void RingSeat(out Vector3 spot, out Vector3 along, out float radius)
        {
            Digit digit = fingers[2];
            float curl = digit.curl.x * Mathf.Deg2Rad;
            float fan = digit.fan * Mathf.Deg2Rad;
            along = new Vector3(-Mathf.Sin(curl) * Mathf.Cos(fan), -Mathf.Cos(curl) * Mathf.Cos(fan), Mathf.Sin(fan));
            spot = new Vector3(center + digit.lift * size, CharacterBody.armRings[CharacterBody.wristRing].center.y - digit.down * size, digit.across * size) + along * (0.0215f * size);
            radius = digit.radius * size * 1.01f;
        }

        static CharacterCage Shape(float side)
        {
            var cage = new CharacterCage();
            int hand = CharacterBody.Hand(side);
            int forearm = CharacterBody.Forearm(side);
            RingSpec ring = CharacterBody.armRings[CharacterBody.wristRing];
            float wrist = ring.center.y;

            int Put(float down, float across, float back, Influence influence) => cage.Add(new Vector3(side * (center + back * size), wrist - down * size, across * size), influence);

            int[] Row(
                float down,
                float front,
                float rear,
                float back,
                float palm,
                Influence influence,
                float bow
            )
            {
                var row = new int[10];
                for (int i = 0; i < 5; i++)
                {
                    float t = i / 4f;
                    float across = Mathf.Lerp(front, rear, t);
                    float round = Mathf.Sin((0.18f + t * 0.64f) * Mathf.PI);
                    row[i] = Put(down + bow * round, across, back * Mathf.Lerp(0.55f, 1f, round), influence);
                    row[9 - i] = Put(down + bow * round, across, palm * Mathf.Lerp(0.6f, 1f, round), influence);
                }
                return row;
            }

            var cuff = new int[10];
            float[] turns = { 34f, 61f, 90f, 119f, 146f, -146f, -119f, -90f, -61f, -34f };
            for (int i = 0; i < 10; i++)
            {
                float a = turns[i] * Mathf.Deg2Rad;
                cuff[i] = Put(seam / size, ring.front / size * Mathf.Cos(a), ring.side / size * Mathf.Sin(a), Influence.Blend(forearm, hand, 0.55f));
            }
            Influence palmSkin = Influence.One(hand);
            int[] heel = Row(0.0225f, 0.0465f, -0.0455f, 0.0285f, -0.0315f, Influence.Blend(forearm, hand, 0.9f), 0f);
            int[] middle = Row(0.0525f, 0.0495f, -0.0485f, 0.0225f, -0.0278f, palmSkin, 0.002f);
            var knuckles = new int[10];
            for (int i = 0; i < 5; i++)
            {
                Influence skin = i == 0 ? Bent(hand, fingers[0], side, 0.35f) : Bent(hand, fingers[Mathf.Min(3, i)], side, 0.35f);
                knuckles[i] = Put(knuckleDown[i], knuckleAcross[i], knuckleBack[i], skin);
                knuckles[9 - i] = Put(knuckleDown[i] + 0.0035f, knuckleAcross[i], knucklePalm[i], skin);
            }
            cage.Sleeve(cuff, heel, CharacterLook.skin);
            cage.Sleeve(heel, middle, CharacterLook.skin, 9);
            cage.Sleeve(middle, knuckles, CharacterLook.skin);
            for (int i = 0; i < 4; i++) Finger(cage, side, fingers[i], new[] { knuckles[i], knuckles[i + 1], knuckles[8 - i], knuckles[9 - i] });
            Thumb(cage, side, new[] { heel[0], middle[0], middle[9], heel[9] });
            return cage;
        }

        static int Joint(int right, float side) => side > 0f ? right : right - CharacterBody.jointsPerHand;

        static Influence Bent(int hand, Digit digit, float side, float amount) => Influence.Blend(hand, Joint(digit.joint, side), amount);

        static void Finger(CharacterCage cage, float side, Digit digit, int[] root)
        {
            int joint = Joint(digit.joint, side);
            int tip = Joint(digit.tip, side);
            float wrist = CharacterBody.armRings[CharacterBody.wristRing].center.y;
            var at = new Vector3(digit.lift, digit.down, digit.across);
            int[] previous = root;

            Vector3 Along(float curl) => new Vector3(-Mathf.Sin(curl * Mathf.Deg2Rad) * Mathf.Cos(digit.fan * Mathf.Deg2Rad), Mathf.Cos(curl * Mathf.Deg2Rad) * Mathf.Cos(digit.fan * Mathf.Deg2Rad), Mathf.Sin(digit.fan * Mathf.Deg2Rad));

            void Section(Vector3 spot, float curl, float wide, float thick, Influence influence, int back)
            {
                Vector3 along = Along(curl);
                Vector3 across = Vector3.ProjectOnPlane(Vector3.forward, along).normalized;
                Vector3 up = Vector3.Cross(across, along);
                if (up.x < 0f) up = -up;
                Vector3[] corners = { across * wide + up * thick, -across * wide + up * thick, -across * wide - up * thick, across * wide - up * thick };
                var next = new int[4];
                for (int i = 0; i < 4; i++)
                {
                    Vector3 p = spot + corners[i];
                    next[i] = cage.Add(new Vector3(side * (center + p.x * size), wrist - p.y * size, p.z * size), influence);
                }
                for (int i = 0; i < 4; i++) cage.Face(i == 0 ? back : CharacterLook.skin, previous[i], previous[(i + 1) % 4], next[(i + 1) % 4], next[i]);
                previous = next;
            }

            float r = digit.radius;
            Vector3 first = at + Along(digit.curl.x) * digit.length.x;
            Vector3 second = first + Along(digit.curl.y) * digit.length.y;
            Vector3 end = second + Along(digit.curl.z) * digit.length.z;
            Section(at + Along(digit.curl.x) * 0.0135f, digit.curl.x, r * 0.985f, r * 1.03f, Influence.One(joint), CharacterLook.skin);
            Section(first - Along(digit.curl.x) * r * 0.62f, digit.curl.x, r * 0.985f, r * 1.02f, Influence.Blend(joint, tip, 0.22f), CharacterLook.skin);
            Section(first + Along(digit.curl.y) * r * 0.55f, digit.curl.y, r * 1f, r * 1.01f, Influence.Blend(joint, tip, 0.78f), CharacterLook.skin);
            Section(second, Mathf.Lerp(digit.curl.y, digit.curl.z, 0.5f), r * 0.96f, r * 0.95f, Influence.One(tip), CharacterLook.skin);
            Section(end - Along(digit.curl.z) * r * 0.5f, digit.curl.z, r * 0.9f, r * 0.82f, Influence.One(tip), CharacterLook.nail);
            Section(end + Along(digit.curl.z) * r * 0.2f, digit.curl.z, r * 0.62f, r * 0.5f, Influence.One(tip), CharacterLook.skin);
            cage.Face(CharacterLook.skin, previous);
        }

        static void Thumb(CharacterCage cage, float side, int[] root)
        {
            int hand = CharacterBody.Hand(side);
            int joint = Joint(CharacterBody.thumbRight, side);
            float wrist = CharacterBody.armRings[CharacterBody.wristRing].center.y;
            Vector3[] path = { new Vector3(-0.0055f, 0.0445f, 0.0595f), new Vector3(-0.0105f, 0.0625f, 0.0705f), new Vector3(-0.0148f, 0.0775f, 0.0762f), new Vector3(-0.0195f, 0.0935f, 0.0775f), new Vector3(-0.0225f, 0.1025f, 0.0768f) };
            float[] wide = { 0.0182f, 0.0156f, 0.0149f, 0.0128f, 0.0076f };
            float[] thick = { 0.0176f, 0.0152f, 0.0146f, 0.0116f, 0.0062f };
            float[] share = { 0.5f, 0.92f, 1f, 1f, 1f };
            int[] previous = root;
            for (int k = 0; k < path.Length; k++)
            {
                Vector3 along = (path[Mathf.Min(path.Length - 1, k + 1)] - path[Mathf.Max(0, k - 1)]).normalized;
                Vector3 facing = Vector3.ProjectOnPlane(new Vector3(0.42f, -0.35f, 0.84f), along).normalized;
                Vector3 across = Vector3.Cross(facing, along);
                if (across.x < 0f) across = -across;
                Vector3[] corners = { across * wide[k] + facing * thick[k], across * wide[k] - facing * thick[k], -across * wide[k] - facing * thick[k], -across * wide[k] + facing * thick[k] };
                var next = new int[4];
                for (int i = 0; i < 4; i++)
                {
                    Vector3 p = path[k] + corners[i];
                    next[i] = cage.Add(new Vector3(side * (center + p.x * size), wrist - p.y * size, p.z * size), Influence.Blend(hand, joint, share[k]));
                }
                for (int i = 0; i < 4; i++) cage.Face(i == 3 && k == 3 ? CharacterLook.nail : CharacterLook.skin, previous[i], previous[(i + 1) % 4], next[(i + 1) % 4], next[i]);
                previous = next;
            }
            cage.Face(CharacterLook.skin, previous);
        }
    }
}
