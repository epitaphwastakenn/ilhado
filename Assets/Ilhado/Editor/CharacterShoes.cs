using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterShoes
    {
        static readonly Vector2[] print =
        {
            new Vector2(0f, -0.0835f), new Vector2(0.035f, -0.0775f), new Vector2(0.059f, -0.056f), new Vector2(0.0675f, -0.02f), new Vector2(0.068f, 0.028f),
            new Vector2(0.0725f, 0.07f), new Vector2(0.0775f, 0.11f), new Vector2(0.0755f, 0.147f), new Vector2(0.0645f, 0.183f), new Vector2(0.0395f, 0.2045f),
            new Vector2(0f, 0.2105f), new Vector2(-0.0395f, 0.2105f), new Vector2(-0.0655f, 0.1945f), new Vector2(-0.0755f, 0.158f), new Vector2(-0.0775f, 0.115f),
            new Vector2(-0.072f, 0.07f), new Vector2(-0.0665f, 0.028f), new Vector2(-0.0675f, -0.02f), new Vector2(-0.059f, -0.056f), new Vector2(-0.035f, -0.0775f)
        };

        static float Middle => CharacterBody.toeTip.x;

        static int[] Outline(Sculpt sculpt, float side, float grow, float y)
        {
            var ring = new int[print.Length];
            for (int i = 0; i < print.Length; i++)
            {
                Vector2 along = (print[(i + 1) % print.Length] - print[(i + print.Length - 1) % print.Length]).normalized;
                Vector2 p = print[i] + new Vector2(along.y, -along.x) * grow;
                ring[i] = sculpt.Add(new Vector3(side * (Middle + p.x), y, p.y), CharacterBody.FootSkin(side, p.y));
            }
            return ring;
        }

        static void Sole(Sculpt sculpt, float side, float thickness, float grow, int slot, float bottom = 0.0005f)
        {
            Influence foot = Influence.One(CharacterBody.Foot(side));
            float[] heights = { bottom, bottom + 0.0045f, thickness * 0.62f, thickness - 0.0035f, thickness };
            float[] grows = { -0.007f, -0.0005f, 0.0015f, 0f, -0.0055f };
            Vector3 inside = new Vector3(side * Middle, thickness * 0.5f, 0.06f);
            int[] previous = null;
            for (int i = 0; i < heights.Length; i++)
            {
                int[] ring = Outline(sculpt, side, grow + grows[i], heights[i]);
                if (previous == null) sculpt.Fan(ring, sculpt.Add(new Vector3(inside.x, heights[0], inside.z), foot), inside, slot);
                else Shapes.BridgeAround(sculpt, previous, ring, inside, slot);
                previous = ring;
            }
            sculpt.Fan(previous, sculpt.Add(new Vector3(inside.x, thickness, inside.z), foot), inside, slot);
        }

        static Sculpt Upper(float side, float grow, float top, int slot)
        {
            var upper = new Sculpt();
            RingSpec[] legs = CharacterBody.legRings;
            RingSpec ankle = legs[CharacterBody.ankleRing].Mirrored(side);
            RingSpec shin = legs[CharacterBody.ankleRing - 1].Mirrored(side);
            float floor = ankle.center.y - 0.004f;
            int steps = Mathf.Max(1, Mathf.CeilToInt((top - floor) / 0.05f));
            int[] previous = null;
            for (int i = -2; i <= steps; i++)
            {
                float y = Mathf.Lerp(top, floor, Mathf.Max(0, i) / (float)steps) + (i == -1 ? 0.0035f : 0f);
                float t = Mathf.InverseLerp(ankle.center.y, shin.center.y, y);
                var spec = new RingSpec(Vector3.Lerp(ankle.center, shin.center, t), Vector3.down, Mathf.Lerp(ankle.side, shin.side, t), Mathf.Lerp(ankle.front, shin.front, t), ankle.squareness);
                spec.center.y = i == -2 ? y - 0.012f : y;
                Influence skin = Influence.Lerp(CharacterBody.LegInfluence(side, CharacterBody.ankleRing), CharacterBody.LegInfluence(side, CharacterBody.ankleRing - 1), t);
                int[] ring = CharacterBody.Ring(upper, spec.Grown(i == -2 ? -0.002f : i == -1 ? grow * 0.55f : grow), CharacterBody.legSides, skin, Vector3.forward);
                if (i == -1) Lip(upper, previous, ring, slot);
                else if (previous != null) ring = upper.Bridge(previous, ring, slot);
                previous = ring;
            }
            CharacterFeet.Cover(upper, side, previous, grow, floor - 0.012f, 0.012f, slot);
            return upper;
        }

        static void Lip(Sculpt sculpt, int[] inner, int[] outer, int slot)
        {
            Vector3 middle = sculpt.Center(inner);
            for (int j = 0; j < inner.Length; j++)
            {
                int next = (j + 1) % inner.Length;
                sculpt.Quad(inner[j], inner[next], outer[next], outer[j], middle - sculpt.Position(inner[j]) + Vector3.up * 0.02f, slot);
            }
        }

        static void Laces(Sculpt sculpt, Sculpt upper, float side, int count, int slot)
        {
            Influence foot = Influence.One(CharacterBody.Foot(side));
            for (int i = 0; i < count; i++)
            {
                float z = 0.083f + i * 0.0205f;
                if (!upper.Hit(new Vector3(side * Middle, 0.3f, z), Vector3.down, false, out Vector3 at, out Vector3 normal)) continue;
                Vector3 up = normal.y < 0f ? -normal : normal;
                Quaternion turn = Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.forward, up), up);
                for (int k = -1; k <= 1; k += 2) Shapes.Blob(sculpt, at + up * 0.001f, new Vector3(0.0285f - i * 0.001f, 0.0042f, 0.0044f), turn * Quaternion.Euler(0f, k * 15f, 0f), 2.6f, 2f, 4, 8, foot, slot);
            }
        }

        public static void Sneaker(Sculpt sculpt, float side) => Low(sculpt, side, CharacterLook.strap, CharacterLook.sole, CharacterLook.lace);

        public static void DarkSneaker(Sculpt sculpt, float side) => Low(sculpt, side, CharacterLook.combatDark, CharacterLook.combatPlate, CharacterLook.polishedShoe);

        static void Low(Sculpt sculpt, float side, int slot, int sole, int lace)
        {
            Sculpt upper = Upper(side, 0.0085f, 0.128f, slot);
            sculpt.Append(upper);
            Sole(sculpt, side, 0.027f, 0.0135f, sole);
            Laces(sculpt, upper, side, 3, lace);
        }

        public static void DressShoe(Sculpt sculpt, float side) => Polished(sculpt, side, CharacterLook.polishedShoe, CharacterLook.polishedSole);

        static Sculpt Polished(Sculpt sculpt, float side, int slot, int sole)
        {
            Sculpt upper = Upper(side, 0.0075f, 0.124f, slot);
            sculpt.Append(upper);
            Sole(sculpt, side, 0.019f, 0.0105f, sole);
            Laces(sculpt, upper, side, 2, slot);
            return upper;
        }

        public static void BuckleShoe(Sculpt sculpt, float side)
        {
            Sculpt upper = Polished(sculpt, side, CharacterLook.polishedShoe, CharacterLook.black);
            if (!upper.Hit(new Vector3(side * Middle, 0.3f, 0.106f), Vector3.down, false, out Vector3 at, out Vector3 normal)) return;
            Vector3 up = normal.y < 0f ? -normal : normal;
            Quaternion turn = Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.forward, up), up);
            Influence foot = Influence.One(CharacterBody.Foot(side));
            Shapes.Blob(sculpt, at + up * 0.003f, new Vector3(0.024f, 0.0045f, 0.0165f), turn, 4f, 3f, 4, 12, foot, CharacterLook.metalLight);
            Shapes.Blob(sculpt, at + up * 0.0045f, new Vector3(0.0135f, 0.0045f, 0.0085f), turn, 4f, 3f, 4, 12, foot, CharacterLook.polishedShoe);
        }

        public static void Boot(Sculpt sculpt, float side) => High(sculpt, side, CharacterLook.leather, CharacterLook.leatherDark);

        public static void CombatBoot(Sculpt sculpt, float side) => High(sculpt, side, CharacterLook.polishedShoe, CharacterLook.combatDark);

        public static void WorkBoot(Sculpt sculpt, float side) => High(sculpt, side, CharacterLook.polishedSole, CharacterLook.polishedShoe);

        static void High(Sculpt sculpt, float side, int slot, int trim)
        {
            Sculpt upper = Upper(side, 0.0125f, 0.226f, slot);
            sculpt.Append(upper);
            Sole(sculpt, side, 0.033f, 0.0185f, trim);
            Laces(sculpt, upper, side, 3, trim);
            RingSpec cuff = CharacterBody.legRings[CharacterBody.ankleRing - 1].Mirrored(side);
            cuff.center.y = 0.222f;
            Shapes.Band(sculpt, cuff, Vector3.forward, 0.002f, 0.0185f, 0.0115f, CharacterBody.legSides, CharacterBody.LegInfluence(side, CharacterBody.ankleRing - 1), trim);
        }

        public static void Sandal(Sculpt sculpt, float side)
        {
            Sole(sculpt, side, 0.0135f, 0.007f, CharacterLook.rubber, -0.0045f);
            var skin = new Sculpt();
            CharacterBody.BuildFoot(skin, false, side);
            var gap = new Vector3(side * (Middle - 0.0265f), 0.012f, 0.1735f);
            for (int k = -1; k <= 1; k += 2)
            {
                float edge = k < 0 ? -0.0715f : 0.0735f;
                var path = new List<Vector3> { gap };
                var ups = new List<Vector3> { Vector3.forward };
                const int steps = 9;
                for (int i = 0; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    float x = Mathf.Lerp(-0.0245f, edge * 0.97f, t * t * 0.35f + t * 0.65f);
                    float z = Mathf.Lerp(0.1505f, 0.052f, Mathf.Pow(t, 0.85f));
                    if (!skin.Hit(new Vector3(side * (Middle + x), 0.3f, z), Vector3.down, false, out Vector3 at, out Vector3 normal)) at = new Vector3(side * (Middle + edge), 0.03f, z);
                    Vector3 up = normal.y < 0f ? -normal : normal;
                    path.Add(at + up * 0.0025f);
                    ups.Add(up);
                }
                path.Add(new Vector3(side * (Middle + edge * 1.045f), 0.009f, 0.0445f));
                ups.Add(new Vector3(side * k, 0.2f, 0f).normalized);
                Strap(sculpt, side, path, ups);
            }
        }

        static void Strap(Sculpt sculpt, float side, List<Vector3> path, List<Vector3> ups)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 2; i + 1 < path.Count; i++) path[i] = Vector3.Max(path[i], (path[i - 1] + path[i] * 2f + path[i + 1]) * 0.25f);
            }
            int[] previous = null;
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 forward = path[Mathf.Min(path.Count - 1, i + 1)] - path[Mathf.Max(0, i - 1)];
                float t = i / (path.Count - 1f);
                var spec = new RingSpec(path[i], forward.normalized, Mathf.Lerp(0.0048f, 0.0088f, Mathf.Sin(t * Mathf.PI * 0.8f)), 0.0036f, 2.6f);
                int[] ring = CharacterBody.Ring(sculpt, spec, 8, CharacterBody.FootSkin(side, path[i].z), ups[i]);
                if (previous == null) sculpt.Cap(ring, path[0], CharacterBody.FootSkin(side, path[0].z), CharacterLook.tie);
                else ring = sculpt.Bridge(previous, ring, CharacterLook.tie);
                previous = ring;
            }
            sculpt.Cap(previous, path[path.Count - 1], CharacterBody.FootSkin(side, path[path.Count - 1].z), CharacterLook.tie);
        }
    }
}
