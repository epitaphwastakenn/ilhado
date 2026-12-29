using UnityEngine;

namespace Ilhado
{
    public static class PoiCrops
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static void Straw(ItemFrame f, Vector3 root, Vector3 reach, float width, Swatch swatch)
        {
            Vector3 side = Vector3.Cross(reach, Mathf.Abs(reach.normalized.y) > 0.8f ? Vector3.forward : Vector3.up).normalized * (width * 0.5f);
            Blade(f, root, root + reach, side, swatch);
        }

        static void Blade(ItemFrame f, Vector3 root, Vector3 tip, Vector3 side, Swatch swatch)
        {
            Vector3 a = f.At(root - side);
            Vector3 c = f.At(root + side);
            Vector3 t = f.At(tip);
            f.b.kit.Triangle(a, c, t, swatch);
            f.b.kit.Triangle(c, a, t, swatch);
        }

        static void Frond(
            ItemFrame f,
            Vector3 root,
            Vector3 middle,
            Vector3 tip,
            Vector3 side,
            Swatch top,
            Swatch under)
        {
            MeshKit kit = f.b.kit;
            Vector3 up = f.rotation * Vector3.up;
            Vector3 a = f.At(root);
            Vector3 l = f.At(middle - side);
            Vector3 r = f.At(middle + side);
            Vector3 t = f.At(tip);
            kit.TriangleFacing(a, l, r, up, top);
            kit.TriangleFacing(l, t, r, up, top);
            kit.TriangleFacing(a, l, r, -up, under);
            kit.TriangleFacing(l, t, r, -up, under);
        }

        static void Stalk(ItemFrame f, Vector3 from, Vector3 to, float low, float high, Swatch swatch)
        {
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f;
                float c = (i + 1) * Mathf.PI * 2f / 3f;
                Vector3 p = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Vector3 q = V(Mathf.Cos(c), 0f, Mathf.Sin(c));
                f.b.kit.QuadFacing(f.At(from + p * low), f.At(from + q * low), f.At(to + q * high), f.At(to + p * high), f.rotation * (p + q), swatch);
            }
        }

        static void Spindle(
            ItemFrame f,
            Vector3 from,
            Vector3 to,
            float radius,
            float belly,
            Swatch low,
            Swatch high)
        {
            Vector3 axis = (to - from).normalized;
            Vector3 right = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.forward : Vector3.up).normalized;
            Vector3 front = Vector3.Cross(right, axis);
            Vector3 middle = Vector3.Lerp(from, to, belly);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                float c = (i + 1) * Mathf.PI * 0.5f;
                Vector3 p = middle + (right * Mathf.Cos(a) + front * Mathf.Sin(a)) * radius;
                Vector3 q = middle + (right * Mathf.Cos(c) + front * Mathf.Sin(c)) * radius;
                Vector3 facing = f.rotation * ((p + q) * 0.5f - middle);
                f.b.kit.TriangleFacing(f.At(from), f.At(p), f.At(q), facing, low);
                f.b.kit.TriangleFacing(f.At(to), f.At(p), f.At(q), facing, high);
            }
        }

        public static void Corn(ItemFrame f, float height, int seed)
        {
            Swatch leaf = PoiGoods.Pick(seed, 1) < 0.34f ? Swatch.LeafLight : Swatch.CropGreen;
            float lean = (PoiGoods.Pick(seed, 2) - 0.5f) * 0.14f;
            Vector3 crown = V(lean, height * 0.86f, lean * 0.6f);
            Stalk(f, V(0f, -0.04f, 0f), crown, 0.036f, 0.016f, Swatch.LeafLight);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 2.6f + PoiGoods.Pick(seed, 10 + i) * 0.7f;
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float reach = 0.52f - i * 0.045f;
                Vector3 root = Vector3.Lerp(V(0f, -0.04f, 0f), crown, 0.18f + i * 0.17f);
                Vector3 side = V(-outward.z, 0f, outward.x) * 0.072f;
                Frond(f, root, root + outward * (reach * 0.46f) + V(0f, 0.2f, 0f), root + outward * reach + V(0f, 0.02f - i * 0.01f, 0f), side, leaf, Swatch.LeafMid);
            }
            float cob = PoiGoods.Pick(seed, 20) * 6.3f;
            Vector3 toward = V(Mathf.Cos(cob), 0f, Mathf.Sin(cob));
            Vector3 socket = Vector3.Lerp(Vector3.zero, crown, 0.56f);
            Spindle(f, socket, socket + toward * 0.12f + V(0f, 0.32f, 0f), 0.06f, 0.5f, leaf, Swatch.Hay);
            for (int i = 0; i < 3; i++)
            {
                float angle = i * 2.1f + cob;
                Blade(f, crown - V(0f, 0.02f, 0f), crown + V(Mathf.Cos(angle) * 0.1f, height * 0.15f, Mathf.Sin(angle) * 0.1f), V(-Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * 0.024f, Swatch.HayDark);
            }
        }

        public static void Cane(ItemFrame f, float height, int seed)
        {
            for (int i = 0; i < 2; i++)
            {
                float angle = i * 3f + PoiGoods.Pick(seed, i) * 1.4f;
                Vector3 foot = V(Mathf.Cos(angle) * 0.06f, -0.04f, Mathf.Sin(angle) * 0.06f);
                Vector3 top = foot + V(Mathf.Cos(angle) * 0.1f, height * (0.68f - i * 0.1f), Mathf.Sin(angle) * 0.1f);
                Stalk(f, foot, Vector3.Lerp(foot, top, 0.52f), 0.03f, 0.027f, i == 0 ? Swatch.BirchLeafGold : Swatch.MeadowGrass);
                Stalk(f, Vector3.Lerp(foot, top, 0.52f), top, 0.027f, 0.02f, Swatch.LeafLight);
                for (int k = 0; k < 4; k++)
                {
                    float turn = angle + k * 1.65f + PoiGoods.Pick(seed, 20 + k + i * 7) * 0.6f;
                    Vector3 outward = V(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                    Vector3 root = Vector3.Lerp(foot, top, 0.7f + k * 0.1f);
                    float rise = height * (k == 3 ? 0.36f : 0.2f);
                    float reach = k == 3 ? 0.22f : 0.46f;
                    Frond(f, root, root + outward * (reach * 0.4f) + V(0f, rise, 0f), root + outward * reach + V(0f, rise * 0.55f, 0f), V(-outward.z, 0f, outward.x) * 0.034f, k % 2 == 0 ? Swatch.LeafMid : Swatch.LeafLight, Swatch.LeafDark);
                }
            }
        }

        public static void WheatRow(ItemFrame f, float length, float height, int seed, bool pale)
        {
            Swatch ripe = pale ? Swatch.HayDark : Swatch.Hay;
            Swatch deep = pale ? Swatch.BrassDark : Swatch.HayDark;
            float half = length * 0.5f;
            f.b.kit.QuadFacing(f.At(V(-0.2f, -0.03f, -half)), f.At(V(-0.2f, -0.03f, half)), f.At(V(-0.13f, height * 0.66f, half)), f.At(V(-0.13f, height * 0.66f, -half)), f.rotation * Vector3.left, deep);
            f.b.kit.QuadFacing(f.At(V(0.2f, -0.03f, -half)), f.At(V(0.2f, -0.03f, half)), f.At(V(0.13f, height * 0.66f, half)), f.At(V(0.13f, height * 0.66f, -half)), f.rotation * Vector3.right, deep);
            f.b.kit.QuadFacing(f.At(V(-0.13f, height * 0.66f, -half)), f.At(V(-0.13f, height * 0.66f, half)), f.At(V(0.13f, height * 0.66f, half)), f.At(V(0.13f, height * 0.66f, -half)), f.rotation * Vector3.up, deep);
            int tufts = Mathf.Max(4, Mathf.RoundToInt(length / 0.27f));
            for (int i = 0; i < tufts; i++)
            {
                float z = -half + (i + 0.5f) * length / tufts;
                for (int side = -1; side <= 1; side++)
                {
                    int roll = seed + i * 5 + side;
                    float x = side * 0.15f + (PoiGoods.Pick(roll, 1) - 0.5f) * 0.05f;
                    float rise = height * (0.86f + PoiGoods.Pick(roll, 2) * 0.2f);
                    Vector3 sway = V(side * 0.07f + (PoiGoods.Pick(roll, 3) - 0.5f) * 0.09f, 0f, (PoiGoods.Pick(roll, 4) - 0.5f) * 0.16f);
                    Vector3 foot = V(x, side == 0 ? height * 0.6f : height * 0.08f, z);
                    Vector3 neck = V(x, rise, z) + sway;
                    Blade(f, foot, neck, V(0f, 0f, 0.075f), side == 0 ? ripe : deep);
                    Spindle(f, neck - V(sway.x * 0.2f, 0.05f, 0f), neck + V(sway.x * 0.6f, 0.13f, sway.z * 0.6f), 0.027f, 0.45f, ripe, Swatch.DuneLight);
                }
            }
            for (int end = -1; end <= 1; end += 2)
            {
                for (int i = 0; i < 4; i++) Blade(f, V(-0.15f + i * 0.1f, -0.02f, end * (half - 0.02f)), V(-0.17f + i * 0.115f, height * 0.8f, end * (half + 0.05f)), V(0.055f, 0f, 0f), i % 2 == 0 ? deep : ripe);
            }
        }

        public static void Coffee(ItemFrame f, float height, int seed)
        {
            Stalk(f, V(0f, -0.05f, 0f), V(0f, height * 0.86f, 0f), 0.04f, 0.015f, Swatch.BarkGray);
            const int tiers = 5;
            for (int t = 0; t < tiers; t++)
            {
                float share = (t + 0.5f) / tiers;
                float y = height * (0.16f + share * 0.76f);
                float reach = height * (0.44f - share * 0.26f);
                for (int i = 0; i < 5; i++)
                {
                    float angle = i * 1.2566f + t * 0.63f + PoiGoods.Pick(seed, t * 5 + i) * 0.4f;
                    Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    Vector3 side = V(-outward.z, 0f, outward.x) * (reach * 0.42f);
                    Swatch top = (i + t) % 3 == 0 ? Swatch.LeafMid : Swatch.JungleLeafDark;
                    Frond(f, V(0f, y, 0f), outward * (reach * 0.6f) + V(0f, y + 0.06f, 0f), outward * reach + V(0f, y - reach * 0.34f, 0f), side, top, Swatch.LeafDark);
                    if ((i + t + seed) % 3 != 0 || t == tiers - 1) continue;
                    Vector3 berry = outward * (reach * 0.62f) + V(0f, y + 0.085f, 0f);
                    Spindle(f, berry - V(0f, 0.05f, 0f), berry + V(0f, 0.05f, 0f), 0.045f, 0.5f, Swatch.Berry, Swatch.ClothRed);
                }
            }
            Frond(f, V(0f, height * 0.84f, 0f), V(0.05f, height * 0.95f, 0f), V(0.12f, height, 0.03f), V(0f, 0f, 0.09f), Swatch.LeafLight, Swatch.LeafMid);
        }

        public static void Cabbage(ItemFrame f, float scale, int seed, bool frost)
        {
            Swatch outer = frost ? Swatch.PineLight : PoiGoods.Pick(seed, 1) < 0.34f ? Swatch.LeafMid : Swatch.CropGreen;
            Swatch inner = frost ? Swatch.FrozenGrass : Swatch.LeafLight;
            for (int i = 0; i < 7; i++)
            {
                float angle = i * 0.898f + PoiGoods.Pick(seed, 2 + i) * 0.3f;
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                bool low = i % 2 == 0;
                Frond(f, outward * (0.03f * scale) + V(0f, 0f, 0f), (outward * (low ? 0.16f : 0.12f) + V(0f, low ? 0.08f : 0.15f, 0f)) * scale, (outward * (low ? 0.27f : 0.17f) + V(0f, low ? 0.13f : 0.25f, 0f)) * scale, V(-outward.z, 0f, outward.x) * (0.105f * scale), low ? outer : inner, low ? Swatch.LeafDark : outer);
            }
            f.b.kit.Blob(f.At(V(0f, 0.12f * scale, 0f)), Vector3.one * (0.115f * scale), 0, 0.06f, seed & 255, inner);
        }

        public static void PumpkinVine(ItemFrame f, float length, int seed, bool fruit)
        {
            int leaves = Mathf.Max(4, Mathf.RoundToInt(length / 0.24f));
            Vector3 last = V(0f, 0.05f, -length * 0.5f);
            for (int i = 0; i < leaves; i++)
            {
                float t = (i + 0.5f) / leaves;
                float z = (t - 0.5f) * length;
                float x = Mathf.Sin(i * 1.9f + seed % 7) * 0.12f;
                Vector3 point = V(x, 0.05f, z);
                Stalk(f, last, point, 0.014f, 0.014f, Swatch.LeafDark);
                last = point;
                float angle = i * 2.3f + PoiGoods.Pick(seed, i) * 1.2f;
                Vector3 outward = V(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float rise = 0.12f + PoiGoods.Pick(seed, 30 + i) * 0.1f;
                Vector3 neck = point + outward * 0.08f + V(0f, rise, 0f);
                Blade(f, point, neck + outward * 0.05f, V(-outward.z, 0f, outward.x) * 0.012f, Swatch.LeafLight);
                Frond(f, neck - outward * 0.05f, neck + outward * 0.1f + V(0f, 0.035f, 0f), neck + outward * 0.27f - V(0f, 0.03f, 0f), V(-outward.z, 0f, outward.x) * 0.14f, i % 3 == 0 ? Swatch.LeafLight : Swatch.LeafMid, Swatch.LeafDark);
            }
            if (PoiGoods.Pick(seed, 50) < 0.5f) Spindle(f, V(0.13f, 0.1f, length * 0.24f), V(0.18f, 0.22f, length * 0.24f), 0.05f, 0.75f, Swatch.LeafLight, Swatch.BlossomYellow);
            if (fruit) Pumpkin(f.Sub(V((PoiGoods.Pick(seed, 60) - 0.5f) * 0.1f, -0.01f, (PoiGoods.Pick(seed, 61) - 0.5f) * 0.3f), Quaternion.Euler((PoiGoods.Pick(seed, 62) - 0.5f) * 26f, seed % 360, 0f)), 0.23f + PoiGoods.Pick(seed, 63) * 0.05f);
        }

        public static void Pumpkin(ItemFrame f, float radius)
        {
            const int ribs = 8;
            System.Span<Spin> profile = stackalloc Spin[] { new Spin(0.3f, 0f, Swatch.BruteDark), new Spin(0.84f, 0.14f, Swatch.ClothOrange), new Spin(1f, 0.6f, Swatch.ClothOrange), new Spin(0.84f, 1.12f, Swatch.ClothOrange), new Spin(0.42f, 1.34f, Swatch.ClothOrange), new Spin(0.14f, 1.24f, Swatch.BruteDark) };
            for (int i = 0; i < ribs * 2; i++)
            {
                float a = i * Mathf.PI / ribs;
                float c = (i + 1) * Mathf.PI / ribs;
                float ra = (i & 1) == 0 ? 0.86f : 1f;
                float rc = (i & 1) == 0 ? 1f : 0.86f;
                for (int k = 1; k < profile.Length; k++)
                {
                    Vector3 p = V(Mathf.Cos(a) * ra * profile[k - 1].radius, profile[k - 1].y, Mathf.Sin(a) * ra * profile[k - 1].radius) * radius;
                    Vector3 q = V(Mathf.Cos(c) * rc * profile[k - 1].radius, profile[k - 1].y, Mathf.Sin(c) * rc * profile[k - 1].radius) * radius;
                    Vector3 s = V(Mathf.Cos(c) * rc * profile[k].radius, profile[k].y, Mathf.Sin(c) * rc * profile[k].radius) * radius;
                    Vector3 t = V(Mathf.Cos(a) * ra * profile[k].radius, profile[k].y, Mathf.Sin(a) * ra * profile[k].radius) * radius;
                    f.b.kit.QuadAround(f.At(p), f.At(q), f.At(s), f.At(t), f.At(V(0f, radius * 0.6f, 0f)), k == 1 ? Swatch.BruteDark : profile[k].swatch);
                }
            }
            f.Lathe(V(0f, radius * 1.2f, 0f), PoiShapes.Roll(12f), 5, stackalloc Spin[] { new Spin(radius * 0.2f, 0f, Swatch.LeafDark), new Spin(radius * 0.11f, radius * 0.18f, Swatch.LeafMid), new Spin(radius * 0.13f, radius * 0.46f, Swatch.LeafMid), new Spin(0f, radius * 0.48f, Swatch.LogEnd) });
        }

        public static void Ridge(PoiBuild b, Vector3 center, Quaternion turn, float length, bool first, bool last, float floor = float.MinValue)
        {
            const float low = 0.36f;
            const float high = 0.19f;
            Vector3 along = turn * Vector3.forward * (length * 0.5f);
            Vector3 across = turn * Vector3.right;
            Vector3 a = center - along;
            Vector3 c = center + along;
            a.y = Mathf.Max(floor, b.GroundAt(a.x, a.z));
            c.y = Mathf.Max(floor, b.GroundAt(c.x, c.z));
            Vector3 down = Vector3.down * 0.1f;
            Vector3 up = Vector3.up * 0.14f;
            using (b.Role(PartRole.Ground))
            {
                using (b.Piece(PartShape.Box, center, turn, Swatch.Soil))
                {
                    MeshKit kit = b.kit;
                    kit.QuadFacing(a - across * low + down, c - across * low + down, c - across * high + up, a - across * high + up, -across, Swatch.Mud);
                    kit.QuadFacing(a + across * low + down, c + across * low + down, c + across * high + up, a + across * high + up, across, Swatch.Mud);
                    kit.QuadFacing(a - across * high + up, c - across * high + up, c + across * high + up, a + across * high + up, Vector3.up, Swatch.Soil);
                    if (first) kit.QuadFacing(a - across * low + down, a + across * low + down, a + across * high + up, a - across * high + up, -along, Swatch.Mud);
                    if (last) kit.QuadFacing(c - across * low + down, c + across * low + down, c + across * high + up, c - across * high + up, along, Swatch.Mud);
                }
            }
        }
    }
}
