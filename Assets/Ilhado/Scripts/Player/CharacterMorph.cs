using UnityEngine;

namespace Ilhado
{
    public struct BodyShape
    {
        public float shoulder;
        public float chestWide;
        public float waistWide;
        public float hipWide;
        public float chestFront;
        public float bellyFront;
        public float backOut;
        public float hipBack;
        public float upperArm;
        public float lowerArm;
        public float thigh;
        public float calf;
        public float neck;
        public float legOut;
        public float pecs;
        public float bust;
    }

    public struct FaceShape
    {
        public float jaw;
        public float cheek;
        public float temple;
        public float chinDown;
        public float chinForward;
        public float puff;
        public float bones;
        public float soft;
    }

    public struct CharacterMorph
    {
        const float probe = 0.004f;
        const float cleanLow = 0.55f;
        const float cleanHigh = 0.92f;
        const float legLow = 0.6f;
        const float legHigh = 0.7f;

        public BodyShape body;
        public FaceShape face;
        public bool active;

        public static CharacterMorph For(in CharacterProfile profile)
        {
            int build = profile[Trait.Body];
            int head = profile[Trait.FaceShape];
            int silhouette = profile[Trait.Silhouette];
            FaceShape face = Face(head, build);
            CharacterSilhouette.Soften(ref face, silhouette);
            return new CharacterMorph { body = CharacterSilhouette.Shape(Body(build), build, silhouette), face = face, active = build != 0 || head != 0 || silhouette != 0 };
        }

        static BodyShape Body(int type)
        {
            switch (type)
            {
                case 1: return new BodyShape { shoulder = -0.012f, chestWide = -0.07f, waistWide = -0.1f, hipWide = -0.07f, chestFront = -0.014f, bellyFront = -0.018f, backOut = -0.012f, hipBack = -0.01f, upperArm = 0.83f, lowerArm = 0.86f, thigh = 0.85f, calf = 0.87f, neck = 0.9f, legOut = -0.004f };
                case 2: return new BodyShape { shoulder = 0.013f, chestWide = 0.055f, waistWide = -0.03f, hipWide = 0f, chestFront = 0.012f, bellyFront = -0.006f, backOut = 0.008f, upperArm = 1.1f, lowerArm = 1.07f, thigh = 1.05f, calf = 1.06f, neck = 1.1f, pecs = 0.01f };
                case 3: return new BodyShape { shoulder = 0.038f, chestWide = 0.155f, waistWide = 0.02f, hipWide = 0.02f, chestFront = 0.026f, bellyFront = 0f, backOut = 0.022f, upperArm = 1.28f, lowerArm = 1.18f, thigh = 1.13f, calf = 1.11f, neck = 1.3f, legOut = 0.006f, pecs = 0.02f };
                case 4: return new BodyShape { shoulder = 0.024f, chestWide = 0.075f, waistWide = 0.21f, hipWide = 0.17f, chestFront = 0.016f, bellyFront = 0.086f, backOut = 0.018f, hipBack = 0.03f, upperArm = 1.14f, lowerArm = 1.09f, thigh = 1.16f, calf = 1.1f, neck = 1.18f, legOut = 0.014f, pecs = 0.008f };
                case 5: return new BodyShape { shoulder = 0.042f, chestWide = 0.165f, waistWide = 0.16f, hipWide = 0.11f, chestFront = 0.032f, bellyFront = 0.042f, backOut = 0.03f, hipBack = 0.018f, upperArm = 1.26f, lowerArm = 1.21f, thigh = 1.17f, calf = 1.16f, neck = 1.32f, legOut = 0.012f, pecs = 0.012f };
                case 6: return new BodyShape { shoulder = -0.008f, chestWide = -0.03f, waistWide = -0.14f, hipWide = 0.085f, chestFront = 0f, bellyFront = -0.014f, hipBack = 0.024f, upperArm = 0.89f, lowerArm = 0.9f, thigh = 1.07f, calf = 0.94f, neck = 0.88f, legOut = 0.004f, bust = 0.036f };
                default: return new BodyShape { upperArm = 1f, lowerArm = 1f, thigh = 1f, calf = 1f, neck = 1f };
            }
        }

        static FaceShape Face(int shape, int build)
        {
            FaceShape face;
            switch (shape)
            {
                case 1: face = new FaceShape { jaw = -0.05f, cheek = 0.055f, temple = -0.01f, chinForward = 0.006f, puff = 0.012f }; break;
                case 2: face = new FaceShape { jaw = 0.1f, cheek = 0.03f, temple = 0.01f, chinForward = 0.01f, chinDown = 0.008f }; break;
                case 3: face = new FaceShape { jaw = -0.13f, cheek = -0.1f, temple = -0.07f }; break;
                case 4: face = new FaceShape { jaw = -0.18f, cheek = 0.02f, temple = 0.045f, chinDown = 0.012f, chinForward = 0.008f }; break;
                case 5: face = new FaceShape { jaw = -0.07f, cheek = -0.07f, temple = -0.05f, chinDown = 0.04f, chinForward = 0.01f }; break;
                case 6: face = new FaceShape { jaw = 0.03f, chinForward = 0.045f, chinDown = 0.02f }; break;
                case 7: face = new FaceShape { jaw = 0.04f, cheek = 0.06f, puff = 0.032f }; break;
                case 8: face = new FaceShape { jaw = 0.13f, cheek = 0.09f, temple = -0.05f, puff = 0.01f }; break;
                case 9: face = new FaceShape { jaw = -0.02f, cheek = 0.01f, bones = 1f, chinForward = 0.012f }; break;
                default: face = default; break;
            }
            if (build == 4)
            {
                face.jaw += 0.035f;
                face.cheek += 0.025f;
                face.puff += 0.012f;
            }
            else if (build == 1)
            {
                face.jaw -= 0.03f;
                face.cheek -= 0.02f;
            }
            else if (build == 3 || build == 5)
            {
                face.jaw += 0.035f;
            }
            return face;
        }

        static float Rise(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        static float Bell(float value, float center, float width)
        {
            float d = (value - center) / width;
            return Mathf.Exp(-d * d);
        }

        public Vector3 ArmShift(float side) => new Vector3(side * body.shoulder, 0f, 0f);

        public Vector3 LegShift(float side) => new Vector3(side * body.legOut, 0f, 0f);

        static Vector3 Clean(Vector3 p)
        {
            if (p.y <= cleanLow || p.y >= cleanHigh) return p;
            float across = Mathf.Abs(p.x);
            float half = p.y < 0.745f ? Mathf.Lerp(0.242f, 0.222f, (p.y - 0.7f) / 0.045f) : Mathf.Lerp(0.222f, 0.234f, (p.y - 0.745f) / 0.115f);
            float spare = Mathf.Clamp01(1f - (across - half - 0.016f) / 0.03f) * (1f - Rise(0.17f, 0.22f, Mathf.Abs(p.z)));
            float push = 0.0215f * Rise(0.697f, 0.748f, p.y) * (1f - Rise(0.735f, 0.9f, p.y)) * Rise(0.06f, 0.2f, across) * spare;
            float front = Mathf.Clamp01(p.z / 0.06f);
            float z = p.z;
            if (front > 0f)
            {
                z += front * 0.009f * Bell(p.y, 0.695f, 0.055f) * Rise(0.03f, 0.09f, across) * (1f - Rise(0.15f, 0.24f, across));
                z += front * 0.026f * Bell(p.y, 0.7f, 0.036f) * Bell(across, 0f, 0.05f) * Mathf.Clamp01(1f - (p.z - 0.06f) / 0.035f);
            }
            return new Vector3(p.x + Mathf.Sign(p.x) * push, p.y, z);
        }

        static Vector3 Calm(Vector3 normal, Vector3 point, float share)
        {
            float calm = 0.85f * Bell(point.y, 0.715f, 0.045f) * Bell(point.x, 0f, 0.075f) * share * Rise(0f, 0.45f, Mathf.Abs(normal.z));
            return Vector3.Lerp(normal, new Vector3(point.x * 1.2f, -0.1f, normal.z < 0f ? -1f : 1f).normalized, calm).normalized;
        }

        Vector3 Torso(Vector3 p)
        {
            float chest = Rise(1.07f, 1.21f, p.y) * (1f - Rise(1.32f, 1.375f, p.y));
            float waist = Bell(p.y, 1.03f, 0.105f);
            float hip = p.y < 0.835f ? 1f : Bell(p.y, 0.835f, 0.105f);
            float belly = Bell(p.y, 1.015f, 0.13f);
            float front = Mathf.Clamp01(p.z / 0.15f);
            float back = Mathf.Clamp01(-p.z / 0.15f);
            float x = p.x * (1f + body.chestWide * chest + body.waistWide * waist + body.hipWide * hip);
            float z = p.z + front * (body.chestFront * chest + body.bellyFront * belly) - back * (body.backOut * (chest + waist * 0.6f) + body.hipBack * hip);
            float across = Mathf.Abs(p.x);
            if (body.pecs > 0f) z += front * body.pecs * Bell(across, 0.105f, 0.075f) * Bell(p.y, 1.24f, 0.055f);
            if (body.bust > 0f) z += front * body.bust * (1f - Rise(0.055f, 0.185f, across)) * (1f - 0.2f * Bell(across, 0f, 0.04f)) * Bell(p.y, 1.2f, p.y > 1.2f ? 0.078f : 0.058f);
            if (body.hipBack > 0f) z -= back * body.hipBack * 0.6f * Bell(across, 0.095f, 0.06f) * Bell(p.y, 0.82f, p.y < 0.82f ? 0.085f : 0.06f);
            float low = 1f - Rise(0.64f, 0.86f, p.y);
            if (low <= 0f) return Neck(new Vector3(x, p.y, z));
            Vector3 leg = Limb(p, p.x < 0f ? -1f : 1f);
            float near = Rise(0f, 0.05f, across);
            return new Vector3(Mathf.Lerp(x, p.x + (leg.x - p.x) * near, low), p.y, Mathf.Lerp(z, leg.z, low));
        }

        Vector3 Neck(Vector3 p)
        {
            if (body.neck == 1f || p.y < 1.34f || p.y > 1.42f) return p;
            float radius = Mathf.Sqrt(p.x * p.x + p.z * p.z);
            float amount = (body.neck - 1f) * Rise(1.34f, 1.372f, p.y) * (1f - Rise(1.384f, 1.399f, p.y)) * (1f - Rise(0.15f, 0.2f, radius));
            return new Vector3(p.x * (1f + amount), p.y, p.z * (1f + amount));
        }

        Vector3 Arm(Vector3 p, float side)
        {
            float scale = Mathf.Lerp(body.lowerArm, body.upperArm, Rise(0.98f, 1.1f, p.y));
            if (p.y < 0.8f) scale = Mathf.Lerp(1f + (body.lowerArm - 1f) * 0.4f, scale, Rise(0.755f, 0.8f, p.y));
            var center = new Vector3(side * 0.313f, Mathf.Min(p.y, 1.21f), 0.001f);
            return center + (p - center) * scale + new Vector3(side * body.shoulder, 0f, 0f);
        }

        Vector3 Leg(Vector3 p, float side)
        {
            if (p.y <= legLow) return Limb(p, side);
            return p.y >= legHigh ? Torso(p) : Vector3.Lerp(Limb(p, side), Torso(p), Rise(legLow, legHigh, p.y));
        }

        Vector3 Limb(Vector3 p, float side)
        {
            float scale = Mathf.Lerp(body.calf, body.thigh, Rise(0.34f, 0.58f, p.y));
            if (p.y < 0.16f) scale = Mathf.Lerp(1f + (body.calf - 1f) * 0.35f, scale, Rise(0.09f, 0.16f, p.y));
            float x = side * 0.135f;
            float across = p.x - x;
            float inner = across * side < 0f ? 1f + (scale - 1f) * 0.35f : scale;
            return new Vector3(x + across * inner + side * body.legOut, p.y, p.z * scale);
        }

        Vector3 Head(Vector3 p)
        {
            float jaw = Rise(1.36f, 1.42f, p.y) * (1f - Rise(1.455f, 1.55f, p.y));
            float cheek = Bell(p.y, 1.53f, 0.075f);
            float temple = Bell(p.y, 1.685f, 0.085f);
            float front = Mathf.Clamp01((p.z + 0.03f) / 0.22f);
            float across = Mathf.Abs(p.x);
            float x = p.x * (1f + face.jaw * jaw + face.cheek * cheek + face.temple * temple);
            float y = p.y;
            float z = p.z;
            float narrow = Bell(across, 0f, 0.125f);
            if (face.chinDown != 0f) y -= face.chinDown * front * front * (1f - Rise(1.41f, 1.545f, p.y)) * (0.45f + 0.55f * narrow) * Rise(1.3f, 1.4f, p.y);
            if (face.chinForward != 0f) z += face.chinForward * front * narrow * Bell(p.y, 1.43f, 0.055f);
            if (face.puff != 0f)
            {
                float puff = face.puff * Bell(across, 0.17f, 0.09f) * Bell(p.y, 1.497f, 0.072f) * front;
                x += Mathf.Sign(p.x) * puff * 0.7f;
                z += puff * 0.75f;
            }
            if (face.bones != 0f)
            {
                float bone = 0.011f * Bell(across, 0.178f, 0.07f) * Bell(p.y, 1.556f, 0.034f) * front;
                float hollow = 0.017f * Bell(across, 0.172f, 0.075f) * Bell(p.y, 1.474f, 0.05f) * front;
                x += Mathf.Sign(p.x) * (bone - hollow) * 0.7f;
                z += (bone - hollow) * 0.7f + 0.01f * Bell(p.y, 1.642f, 0.022f) * front * Bell(across, 0.07f, 0.1f);
            }
            if (face.soft != 0f)
            {
                float corner = face.soft * Rise(0.1f, 0.24f, across) * Mathf.Clamp01(p.z / 0.16f) * Rise(1.38f, 1.42f, p.y) * (1f - Rise(1.47f, 1.6f, p.y));
                x -= Mathf.Sign(p.x) * corner * 0.8f;
                z -= corner;
            }
            return Neck(new Vector3(x, y, z));
        }

        public Vector3 Point(Vector3 p, in PieceSkin skin)
        {
            float lower = skin.torso + skin.legLeft + skin.legRight;
            if (lower > 0f) p += (Clean(p) - p) * lower;
            if (!active) return p;
            Vector3 result = p;
            if (skin.torso > 0f) result += (Torso(p) - p) * skin.torso;
            if (skin.head > 0f) result += (Head(p) - p) * skin.head;
            if (skin.armLeft > 0f) result += (Arm(p, -1f) - p) * skin.armLeft;
            if (skin.armRight > 0f) result += (Arm(p, 1f) - p) * skin.armRight;
            if (skin.legLeft > 0f) result += (Leg(p, -1f) - p) * skin.legLeft;
            if (skin.legRight > 0f) result += (Leg(p, 1f) - p) * skin.legRight;
            return result;
        }

        public void Apply(ref Vector3 point, ref Vector3 normal, in PieceSkin skin)
        {
            float lower = skin.torso + skin.legLeft + skin.legRight;
            bool cleaned = lower > 0f && point.y > cleanLow && point.y < cleanHigh;
            if (!active && !cleaned) return;
            Vector3 start = point;
            Vector3 along = Mathf.Abs(normal.y) < 0.9f ? new Vector3(-normal.z, 0f, normal.x) : new Vector3(0f, normal.z, -normal.y);
            along = along.normalized * probe;
            Vector3 other = Vector3.Cross(normal, along);
            Vector3 moved = Point(point, skin);
            Vector3 first = Point(point + along, skin) - moved;
            Vector3 second = Point(point + other, skin) - moved;
            Vector3 turned = Vector3.Cross(first, second);
            point = moved;
            float length = turned.magnitude;
            if (length > 1e-9f) normal = turned / length;
            if (cleaned) normal = Calm(normal, start, lower);
        }
    }

    public struct PieceSkin
    {
        public float torso;
        public float head;
        public float armLeft;
        public float armRight;
        public float legLeft;
        public float legRight;

        public void Add(int bone, float weight)
        {
            if (bone <= 2) torso += weight;
            else if (bone <= 5) head += weight;
            else if (bone <= 8) armLeft += weight;
            else if (bone <= 11) armRight += weight;
            else if (bone <= 14) legLeft += weight;
            else if (bone <= 17) legRight += weight;
            else if (bone == 18 || bone >= 22 && bone <= 26) armLeft += weight;
            else if (bone == 19 || bone >= 27 && bone <= 31) armRight += weight;
            else if (bone == 20 || bone == 32) legLeft += weight;
            else legRight += weight;
        }
    }
}
