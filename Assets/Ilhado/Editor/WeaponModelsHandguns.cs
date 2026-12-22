using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        public static WeaponModel Revolver()
        {
            var g = new Gun(245, 55, 99, 320);
            g.Down(walnut, S.Leather, 7, (-18, -38, 12, 16), (5, -40, 15, 18), (27, -39, 7, 21), (54, -47, -6, 22), (78, -64, -9, 22), (93, -81, -10, 22), (104, -83, -17, 20), (109, -77, -26, 16));
            g.Inlay(honey, 22.4f, (-37, -56), (-16, -56), (-19, -88), (-61, -92));
            g.Pin(-32, -73, 23, 7, S.Leather);
            g.Pin(-32, -73, 23.6f, 4, brass);
            g.Shell(steel, 6, (-49, 24, 45, 12), (-36, 3, 65, 18), (-16, 0, 75, 21), (2, 1, 76, 19));
            g.Shell(steel, 4, (-32, 2, 26, 15), (3, -5, 16, 17), (72, -3, 12, 16), (92, 7, 29, 13));
            g.Loft(steel, nickel, 4, (-22, 65, 75, 13), (1, 69, 80, 15), (75, 69, 80, 15), (94, 60, 75, 12));
            g.Shell(steel, 6, (73, 9, 76, 18), (84, 9, 77, 19), (98, 16, 72, 16));
            g.Guard(blued, brass, 75);
            g.Block(blued, -20, 39, -17, 6, 13, 25, -8);
            g.Pin(-21, 40, 22, 7, blued);
            g.Pin(-21, 40, 23.8f, 3, nickel);
            g.Strip(blued, 13, 13, (-27, 47), (-39, 65), (-55, 76), (-68, 77));
            g.Block(steel, 0, 83, -62, 17, 4, 16, -4);
            for (int i = 0; i < 3; i++) g.Block(polymer, 0, 85, -67 + i * 5, 15, 2, 2);
            var crane = V(-18, 10, 36);
            Vector3 Chamber(int i) => V(19 * Mathf.Sin((i + .5f) * Mathf.PI / 3), 40 + 19 * Mathf.Cos((i + .5f) * Mathf.PI / 3), 0);
            var drum = g.Part(PartKind.Cylinder, crane, p =>
            {
            p.Turn(0, 40, 36, (-1, 0, blued), (-1, 28, blued), (4, 32, steel), (23, 32, blued));
            for (int i = 0; i < 36; i++)
            {
                Vector3 Point(int index, float z, float recess)
                {
                    float a = (index + .5f) * Mathf.PI / 18;
                    float radius = 32 - (index % 6 == 0 ? recess : index % 6 == 1 || index % 6 == 5 ? recess * .72f : 0);
                    return V(Mathf.Cos(a) * radius, 40 + Mathf.Sin(a) * radius, z);
                }
                int j = i + 1;
                var k = p.kit;
                var n = Point(i, 0, 0) - V(0, 40, 0);
                S flute = i % 6 == 0 || i % 6 == 5 ? ink : i % 6 == 1 || i % 6 == 4 ? steel : blued;
                k.QuadFacing(Point(i, 23, 0), Point(j, 23, 0), Point(j, 31, 6), Point(i, 31, 6), n, steel);
                k.QuadFacing(Point(i, 31, 6), Point(j, 31, 6), Point(j, 70, 6), Point(i, 70, 6), n, flute);
                k.TriangleFacing(Point(i, 70, 6), Point(j, 70, 6), V(0, 40, 70), Vector3.forward, blued);
            }
            p.Band(S.MetalLight, 40, 9, 13, 32.8f, 0, 18);
            p.Band(blued, 40, 69, 76, 24);
            for (int i = 0; i < 6; i++)
            {
                var hole = Chamber(i);
                p.Band(ink, hole.y, -1.7f, -1.1f, 8.6f, hole.x, 10);
            }
            p.Band(steel, 40, -3.4f, -1, 7, 0, 10);
            p.Rod(nickel, V(-11, 29, 78), V(-11, 29, 191), 5);
            p.Band(blued, 29, 169, 190, 7, -11);
            });
            drum.turn = 98;
            drum.grip = V(-30, 78, 38) * .001f;
            drum.travel = V(-11, 29, 214) * .001f;
            for (int half = 0; half < 2; half++)
            {
                int from = half * 3;
                g.Part(PartKind.Round, crane, p =>
                {
                    for (int i = from; i < from + 3; i++) p.Cartridge(Chamber(i).x, Chamber(i).y, -3.2f, 26, 28, 8);
                });
            }
            g.Loose(PartKind.Round, crane, Vector3.zero, p =>
            {
                for (int i = 0; i < 6; i++) p.Cartridge(Chamber(i).x, Chamber(i).y, -3.2f, 26, 42, 8, brass, S.Leather);
            });
            var loader = g.Loose(PartKind.Magazine, crane, Vector3.zero, p => p.Turn(0, 40, 12, (-33, 0, blued), (-33, 9, blued), (-30, 11, blued), (-18, 11, blued), (-18, 24, polymer), (-16, 28, polymer), (-7, 28, polymer), (-5, 26, polymer), (-5, 0, polymer)));
            loader.grip = V(-14, 74, -26) * .001f;
            g.Barrel(55, 92, 245, 18, 16, 9, steel);
            g.Shell(blued, 3, (86, 64, 78, 10), (109, 67, 77, 9), (233, 66, 77, 9), (244, 66, 72, 8));
            g.Shell(blued, 4, (95, 14, 48, 12), (117, 17, 48, 12), (197, 18, 48, 12), (231, 32, 46, 10));
            for (int i = 0; i < 3; i++) g.Inlay(ink, 9.4f, (121 + i * 23, 71), (136 + i * 23, 71), (140 + i * 23, 74), (125 + i * 23, 74));
            g.reloadStyle = ReloadStyle.Cylinder;
            return g.Irons(-6, 223, 73, 73);
        }

        public static WeaponModel Pistol22()
        {
            var g = new Gun(161, 46, 78, 326);
            g.Down(polymer, blued, 6, (-17, -31, 29, 16), (7, -28, 18, 17), (72, -60, -11, 17), (87, -70, -15, 18));
            g.Clip(-3, 76, 12, 10, 0, nickel, steel, 1, -35.4f, 122, 112, -87.4f, 0, brass, S.MetalLight, p => p.Down(blued, steel, 4, (85, -70, -14, 19), (94, -74, -17, 18)));
            g.Inlay(walnut, 17.6f, (-22, 0), (9, 0), (-23, -74), (-53, -74));
            g.Inlay(honey, 18, (-21, -6), (3, -6), (-25, -68), (-47, -68));
            g.Pin(-15, -15, 18.6f, 3, nickel);
            g.Pin(-34, -57, 18.6f, 3, nickel);
            g.Shell(blued, 5, (-48, 18, 31, 11), (-34, 11, 35, 16), (-10, 2, 38, 18), (62, 4, 37, 18), (83, 21, 36, 14));
            g.Guard(polymer, S.MetalLight, 60);
            g.Turn(0, 46, 12, (-54, 0, ink), (-54, 14, steel), (-47, 18, blued), (65, 18, steel), (76, 15, blued));
            g.Slide(V(0, 46, -52), 30, p =>
            {
                p.Band(steel, 46, -52, -6, 15, 0, 12);
                p.Band(blued, 46, -50, -31, 19, 0, 12);
                for (int i = 0; i < 3; i++) p.Band(polymer, 46, -46 + i * 5, -44 + i * 5, 19.7f, 0, 12);
                p.Band(steel, 46, -56, -51, 10);
            });
            g.Barrel(46, 69, 161, 15, 11, 5, blued);
            g.Shell(polymer, 2, (123, 52, 59, 7), (152, 52, 60, 7));
            g.Port(6, 40, 17.6f, 44, 14, nickel);
            g.Pin(-13, 17, 19, 5, brass);
            return g.Irons(-13, 141, 58, 54);
        }

        public static WeaponModel Colt45()
        {
            var g = new Gun(183, 49, 86, 320);
            g.Down(blued, steel, 6, (-20, -29, 26, 19), (12, -29, 20, 19), (102, -62, -10, 19));
            g.Clip(-7, 91, 14, 12, 0, nickel, steel, 1, -25, 145, 124, -102.4f, 0, brass, S.Rust, p => p.Down(polymer, blued, 4, (100, -60, -13, 18), (109, -62, -13, 18)));
            g.Inlay(walnut, 19.6f, (-24, 1), (15, 1), (-15, -93), (-52, -93));
            g.Inlay(S.Rust, 20.1f, (-22, -5), (10, -5), (-18, -87), (-47, -87));
            for (int i = 0; i < 6; i++)
            {
                float z = -26 - i * 3;
                float y = -29 - i * 8;
                g.Inlay(walnut, 20.5f, (z, y), (z + 25, y + 11), (z + 24, y + 8), (z - 1, y - 3));
            }
            g.Pin(-9, -14, 21, 4, brass);
            g.Pin(-32, -79, 21, 4, brass);
            g.Shell(blued, 4, (-66, 19, 28, 11), (-41, 11, 29, 18), (-23, 0, 30, 20), (71, 1, 30, 20), (88, 12, 30, 19), (129, 14, 30, 17));
            g.Guard(steel, nickel, 69);
            g.Strip(blued, 12, 10, (-34, 29), (-49, 50), (-62, 58));
            g.Pin(-62, 58, 8, 10, steel);
            g.Pin(-62, 58, 8.6f, 5, ink);
            g.Band(blued, 49, 92, 172, 12);
            g.Barrel(49, 171, 183, 12, 12, 8, blued);
            g.Slide(V(0, 60, -14), 46, p =>
            {
                p.Loft(steel, nickel, 7, (-45, 32, 59, 17), (-40, 28, 67, 20), (166, 28, 67, 20), (175, 31, 63, 17));
                p.Band(blued, 30, 121, 175.8f, 9);
                for (int i = 0; i < 6; i++)
                {
                    float z = -38 + i * 6;
                    p.Inlay(blued, 20.5f, (z, 36), (z + 3, 36), (z + 10, 59), (z + 7, 59));
                }
                p.Port(34, 40, 20.4f, 61, 19, blued);
                p.Irons(-23, 155, 60, 62);
            });
            g.Pin(9, 19, 23, 5, nickel);
            g.Block(polymer, -21, 20, 27, 5, 6, 37);
            return g.Finish();
        }

        public static WeaponModel Pistol()
        {
            var g = new Gun(170, 50, 87, 320);
            g.Grip(polymer, navy, true);
            g.Shell(polymer, 5, (-48, 17, 32, 15), (-32, 4, 34, 21), (72, 3, 34, 21), (85, 9, 34, 20), (152, 12, 34, 20));
            g.Guard(ink, steel, 70);
            g.Band(steel, 50, 84, 159, 11);
            g.Barrel(50, 158, 170, 12, 11, 7, polymer);
            g.Slide(V(0, 60, -20), 44, p =>
            {
                p.Loft(blued, steel, 6, (-51, 37, 63, 16), (-46, 31, 69, 22), (148, 31, 69, 22), (162, 34, 65, 18));
                p.Block(polymer, 0, 48, -51, 25, 21, 3);
                p.Block(steel, 0, 50, -53, 13, 4, 2);
                p.Port(28, 40, 22.5f, 60, 20);
                for (int i = 0; i < 8; i++)
                {
                    float z = i < 5 ? -43 + i * 8 : 113 + (i - 5) * 8;
                    p.Inlay(ink, 22.4f, (z, 39), (z + 4, 39), (z + 10, 62), (z + 6, 62));
                }
                p.Irons(-27, 139, 61, 63);
            });
            g.Clip(-1, 95, 14, 12, 0, steel, blued, 1, -30, 145, 122, -101.6f, 0, brass, S.Rust, p => p.Down(polymer, polymer, 5, (100, -59, -7, 19), (109, -61, -9, 19), (112, -59, -12, 17)));
            g.Block(navy, 0, 18, 115, 42, 11, 69);
            g.Shell(ink, 4, (83, 0, 17, 17), (96, -9, 17, 20), (144, -9, 17, 20));
            g.Band(blued, 3, 140, 154, 11);
            g.Band(S.Glass, 3, 152, 154.5f, 7);
            g.Pin(18, 21, 22, 4, steel);
            g.Block(steel, -22, 25, -5, 4, 6, 24);
            return g.Finish();
        }
    }
}
