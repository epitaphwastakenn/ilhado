using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterFeet
    {
        const float seam = 0.012f;

        static readonly float[] rootAcross = { -0.0725f, -0.0255f, 0.0048f, 0.0302f, 0.0525f, 0.0715f };
        static readonly float[] rootTop = { 0.158f, 0.1655f, 0.164f, 0.157f, 0.146f, 0.131f };
        static readonly float[] rootHeight = { 0.0335f, 0.0395f, 0.0375f, 0.0345f, 0.031f, 0.0265f };
        static readonly float[] toeTip = { 0.2085f, 0.2095f, 0.2f, 0.1865f, 0.169f };
        static readonly float[] toeWide = { 0.0232f, 0.0149f, 0.0129f, 0.0117f, 0.0106f };
        static readonly float[] toeTall = { 0.0186f, 0.0146f, 0.0133f, 0.0122f, 0.0113f };
        static readonly float[] toeTurn = { 3f, 0f, -3f, -7f, -13f };

        public static void Build(Sculpt sculpt, float side, int[] ankle, int slot)
        {
            CharacterCage cage = Shape(side, slot).Refined();
            RingSpec ring = CharacterBody.legRings[CharacterBody.ankleRing].Mirrored(side);
            var rim = cage.Rim();
            foreach (int index in rim)
            {
                Vector3 p = cage[index] - ring.center;
                float angle = Mathf.Atan2(p.x / ring.side, p.z / ring.front);
                cage[index] = new Vector3(ring.center.x + ring.side * CharacterBody.Super(Mathf.Sin(angle), ring.squareness), cage[index].y, ring.center.z + ring.front * CharacterBody.Super(Mathf.Cos(angle), ring.squareness));
            }
            for (int i = 0; i < cage.count; i++)
            {
                Vector3 p = cage[i];
                if (p.y < 0.0025f) cage[i] = new Vector3(p.x, 0f, p.z);
            }
            int[] map = cage.Emit(sculpt);
            var edge = new int[rim.Count];
            for (int i = 0; i < edge.Length; i++) edge[i] = map[rim[i]];
            sculpt.Stitch(ankle, edge, slot);
        }

        static CharacterCage Shape(float side, int slot)
        {
            var cage = new CharacterCage();
            float middle = CharacterBody.legRings[CharacterBody.ankleRing].center.x;
            int[] ball = Instep(cage, side, slot, 0f, CharacterBody.legRings[CharacterBody.ankleRing].center.y - seam);
            var roots = new int[12];
            for (int i = 0; i < 6; i++)
            {
                roots[i] = cage.Add(new Vector3(side * (middle + rootAcross[i]), rootHeight[i], rootTop[i]), CharacterBody.FootSkin(side, rootTop[i]));
                roots[11 - i] = cage.Add(new Vector3(side * (middle + rootAcross[i]), 0.0035f, rootTop[i] - 0.0125f), CharacterBody.FootSkin(side, rootTop[i] - 0.0125f));
            }
            cage.Sleeve(ball, roots, slot);
            for (int i = 0; i < 5; i++) Toe(cage, side, i, new[] { roots[i], roots[i + 1], roots[10 - i], roots[11 - i] }, middle, slot);
            return cage;
        }

        static int[] Loop(
            CharacterCage cage,
            float side,
            Vector2 low,
            Vector2 high,
            float wide,
            float squareness,
            float arch,
            float shift,
            float along,
            Influence influence
        )
        {
            float middle = CharacterBody.legRings[CharacterBody.ankleRing].center.x + shift;
            Vector2 center = (low + high) * 0.5f;
            Vector2 up = (high - low) * 0.5f;
            var loop = new int[12];
            for (int i = 0; i < 12; i++)
            {
                float a = (165f - i * 30f) * Mathf.Deg2Rad;
                float across = wide * CharacterBody.Super(Mathf.Cos(a), squareness);
                Vector2 at = center + up * CharacterBody.Super(Mathf.Sin(a), squareness);
                float inner = Mathf.Clamp01(-across / wide);
                if (i > 5) at.x += arch * inner * inner;
                loop[i] = cage.Add(new Vector3(side * (middle + across), at.x, at.y), at.y > 0.112f ? CharacterBody.FootSkin(side, at.y) : influence, new Vector3(side * Mathf.Cos(a), Mathf.Sin(a), along));
            }
            return loop;
        }

        static int[] Instep(CharacterCage cage, float side, int slot, float grow, float top)
        {
            RingSpec ring = CharacterBody.legRings[CharacterBody.ankleRing];
            int foot = CharacterBody.Foot(side);
            int shin = CharacterBody.Shin(side);
            Influence whole = Influence.One(foot);
            float g = grow;
            int[] cuff = Loop(cage, side, new Vector2(top, ring.center.z - ring.front - g), new Vector2(top, ring.center.z + ring.front + g), ring.side + g, ring.squareness, 0f, 0f, top, Influence.Blend(shin, foot, 0.45f));
            int[] heel = Loop(cage, side, new Vector2(0.0455f, -0.0835f - g), new Vector2(0.1005f + g * 0.4f, 0.0795f + g), 0.0695f + g, 2.25f, 0f, 0f, 0.066f, Influence.Blend(shin, foot, 0.85f));
            int[] instep = Loop(cage, side, new Vector2(-0.006f, -0.0545f - g), new Vector2(0.0835f + g, 0.1005f + g * 0.4f), 0.0672f + g, 2.4f, 0.004f, 0f, 0.018f, whole);
            int[] arch = Loop(cage, side, new Vector2(-0.004f, 0.034f), new Vector2(0.0655f + g, 0.1235f), 0.0688f + g, 2.5f, g > 0f ? 0.004f : 0.0165f, 0f, -0.024f, whole);
            int[] ball = Loop(cage, side, new Vector2(-0.0045f, 0.0985f), new Vector2(0.0505f + g, 0.145f), 0.0765f + g, 2.8f, 0.0015f, 0f, -0.064f, whole);
            cage.Sleeve(cuff, heel, slot);
            cage.Sleeve(heel, instep, slot);
            cage.Sleeve(instep, arch, slot);
            cage.Sleeve(arch, ball, slot);
            return ball;
        }

        public static void Cover(
            Sculpt sculpt,
            float side,
            int[] ankle,
            float grow,
            float top,
            float ground,
            int slot
        )
        {
            var cage = new CharacterCage();
            int[] ball = Instep(cage, side, slot, grow, top);
            Influence whole = Influence.One(CharacterBody.Foot(side));
            float g = grow;
            int[] toes = Loop(cage, side, new Vector2(-0.0045f, 0.158f), new Vector2(0.0405f + g, 0.182f), 0.0735f + g, 2.7f, 0f, -0.001f, -0.1f, whole);
            int[] tip = Loop(cage, side, new Vector2(0.0015f, 0.196f + g), new Vector2(0.0285f + g, 0.2045f + g), (ground > 0f ? 0.0455f : 0.054f) + g, 2.4f, 0f, -0.0055f, -0.132f, whole);
            cage.Sleeve(ball, toes, slot);
            cage.Sleeve(toes, tip, slot);
            for (int i = 0; i < 5; i++) cage.Face(slot, tip[i], tip[i + 1], tip[10 - i], tip[11 - i]);
            cage = cage.Refined();
            for (int i = 0; i < cage.count; i++)
            {
                Vector3 p = cage[i];
                if (p.y < ground + 0.0025f) cage[i] = new Vector3(p.x, ground, p.z);
            }
            List<int> rim = cage.Rim();
            int[] map = cage.Emit(sculpt, slot >= CharacterLook.mapped ? CharacterLook.GroupOf(slot) : -1);
            var edge = new int[rim.Count];
            for (int i = 0; i < edge.Length; i++) edge[i] = map[rim[i]];
            sculpt.Stitch(ankle, edge, slot);
        }

        static void Toe(CharacterCage cage, float side, int index, int[] root, float middle, int slot)
        {
            Influence foot = Influence.One(CharacterBody.Toes(side));
            float across = (rootAcross[index] + rootAcross[index + 1]) * 0.5f;
            float back = (rootTop[index] + rootTop[index + 1]) * 0.5f - 0.005f;
            float length = toeTip[index] - back;
            float wide = toeWide[index];
            float tall = toeTall[index];
            Quaternion turn = Quaternion.Euler(0f, toeTurn[index], 0f);
            int[] previous = root;

            void Section(float share, float height, float width, float thick, float tilt, int above)
            {
                Quaternion lean = turn * Quaternion.Euler(tilt, 0f, 0f);
                Vector3 spot = new Vector3(across, height, back) + turn * new Vector3(0f, 0f, length * share);
                Vector3[] corners = { new Vector3(-width, thick, 0f), new Vector3(width, thick, 0f), new Vector3(width, -thick, 0f), new Vector3(-width, -thick, 0f) };
                var next = new int[4];
                for (int i = 0; i < 4; i++)
                {
                    Vector3 p = spot + lean * corners[i];
                    next[i] = cage.Add(new Vector3(side * (middle + p.x), p.y, p.z), foot);
                }
                for (int i = 0; i < 4; i++) cage.Face(i == 0 ? above : slot, previous[i], previous[(i + 1) % 4], next[(i + 1) % 4], next[i]);
                previous = next;
            }

            int shown = slot == CharacterLook.ghost ? slot : CharacterLook.nail;
            Section(0.24f, tall * 1.02f, wide * 0.93f, tall * 0.98f, 6f, slot);
            Section(0.56f, tall * 1.02f, wide * 1.0f, tall * 1.03f, 10f, slot);
            Section(0.9f, tall * 0.88f, wide * 0.92f, tall * 0.86f, 20f, shown);
            Section(1.04f, tall * 0.72f, wide * 0.55f, tall * 0.42f, 26f, slot);
            cage.Face(slot, previous);
        }
    }
}
