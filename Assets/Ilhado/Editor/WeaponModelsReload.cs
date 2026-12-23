using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        sealed partial class Gun
        {
            public ModelPart Part(PartKind kind, Vector3 pivot, System.Action<Gun> draw)
            {
                var piece = new Gun(0, 0, line);
                draw(piece);
                var part = new ModelPart { kind = kind, kit = piece.Finish().kit, pivot = pivot * .001f, grip = pivot * .001f, sightRanges = piece.sightRanges };
                parts.Add(part);
                return part;
            }

            public ModelPart Slide(Vector3 grip, float travel, System.Action<Gun> draw)
            {
                var part = Part(PartKind.Slide, grip, draw);
                part.travel = V(0, 0, -travel) * .001f;
                return part;
            }

            public ModelPart Loose(PartKind kind, Vector3 pivot, Vector3 travel, System.Action<Gun> draw)
            {
                var part = Part(kind, pivot, draw);
                part.travel = travel * .001f;
                part.loose = true;
                return part;
            }

            public void Clip(float center, float length, float span, float half, float curve, S color, S accent, int ribs,
                float rake, float hold, float clear, float well, float rock = 0, S round = brass, S tip = S.Rust, System.Action<Gun> plate = null)
            {
                Block(ink, 0, well - .2f, center + rake * Mathf.Max(0, -well) / length, half * 2 - 3, 1, span * 2 - 5);
                float t = hold / length;
                var axis = V(0, -1, rake / length).normalized;
                var part = Part(PartKind.Magazine, rock != 0 ? V(0, 0, center + span) : V(0, 0, center), p =>
                {
                    p.Magazine(center, length, span, half, curve, color, accent, ribs, rake);
                    plate?.Invoke(p);
                });
                part.grip = V(0, -hold, center + t * (rake + curve * t)) * .001f;
                part.travel = axis * (clear * .001f);
                part.turn = rock;
                Topping(part, p => p.Rounds(12.5f, center - span + 6, center + span * .8f, half * .56f, Mathf.Min(half * .42f, 6.5f), round, tip));
            }

            public void Box(Vector3 pivot, Vector3 hold, Vector3 clear, Vector3 mouth, Vector3 opening, System.Action<Gun> draw, System.Action<Gun> rounds)
            {
                Block(ink, mouth.x, mouth.y, mouth.z, opening.x, 1, opening.z);
                var part = Part(PartKind.Magazine, pivot, draw);
                part.grip = hold * .001f;
                part.travel = clear * .001f;
                Topping(part, rounds);
            }

            void Topping(ModelPart magazine, System.Action<Gun> rounds)
            {
                var part = Part(PartKind.Round, magazine.pivot * 1000, rounds);
                part.grip = magazine.grip;
                part.travel = magazine.travel;
                part.loose = true;
            }

            public void Rounds(float y, float start, float end, float apart, float thick, S round = brass, S tip = S.Rust)
            {
                for (int i = 0; i < 2; i++)
                {
                    float x = apart * (i - .5f);
                    float neck = Mathf.Lerp(start, end, .68f);
                    Rod(round, V(x, y - i * 3, start), V(x, y - i * 3, neck), thick, 6);
                    Cone(kit, V(x, y - i * 3, neck), thick * .8f, end - neck, tip, 6);
                }
            }

            public void Cartridge(float x, float y, float start, float neck, float end, float thick, S round = brass, S tip = S.Rust)
            {
                Rod(steel, V(x, y, start - 1.2f), V(x, y, start), thick * .5f, 6);
                Rod(round, V(x, y, start), V(x, y, start + 2.4f), thick * 1.12f, 8);
                Rod(round, V(x, y, start + 2.4f), V(x, y, neck), thick, 8);
                Cone(kit, V(x, y, neck), thick * .84f, end - neck, tip, 8);
            }

            public void ShellCase(float x, float y, float start, float end, S hull = S.Red)
            {
                Rod(steel, V(x, y, start - 1), V(x, y, start), 4, 8);
                Rod(brass, V(x, y, start), V(x, y, start + 3), 12.6f, 10);
                Rod(brass, V(x, y, start + 3), V(x, y, start + 15), 11.6f, 10);
                Rod(hull, V(x, y, start + 15), V(x, y, end - 3), 11, 10);
                Rod(hull, V(x, y, end - 3), V(x, y, end), 9, 10);
            }

            public void Plate(S color, float x, params (float z, float y)[] points)
            {
                var ring = new Vector3[points.Length];
                for (int i = 0; i < ring.Length; i++) ring[i] = V(x, points[i].y, points[i].z);
                Cap(ring, Vector3.right * Mathf.Sign(x), color);
                var center = Vector3.zero;
                foreach (var p in ring) center += p / ring.Length;
                var inset = Vector3.left * (Mathf.Sign(x) * 2.5f);
                for (int i = 0; i < ring.Length; i++)
                {
                    var a = ring[i];
                    var b = ring[(i + 1) % ring.Length];
                    kit.QuadFacing(a, b, b + inset, a + inset, (a + b) * .5f - center, color);
                }
                for (int i = 2; i < ring.Length; i++) kit.TriangleFacing(ring[0] + inset, ring[i - 1] + inset, ring[i] + inset, inset, color);
            }

            public void Door(float z, float y, float half, float length, float depth, Vector3 press, float open, S bolt = steel)
            {
                float end = z + length;
                float top = y + depth;
                Inlay(ink, half, (z, y + 4), (z + 6, y), (end - 5, y), (end, y + 5), (end, top - 4), (end - 4, top), (z + 4, top), (z, top - 4));
                var part = Part(PartKind.Bolt, V(0, y, z + 5), p => p.Inlay(bolt, half + .4f, (z + 5, y + 5), (end - 17, y + 5), (end - 11, top - 4), (z + 5, top - 4)));
                part.grip = press * .001f;
                part.travel = V(0, 0, -open) * .001f;
                part.turn = (length - 16) * .001f;
            }
        }
    }
}
