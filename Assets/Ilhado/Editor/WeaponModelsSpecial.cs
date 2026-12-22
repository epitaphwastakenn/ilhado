using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        public static WeaponModel Awp()
        {
            var g = new Gun(866, 61, 146, 278);
            const S green = S.PaintGreen;
            g.Shell(polymer, 8, (-406, -57, 63, 26), (-399, -64, 72, 31), (-376, -64, 72, 31));
            g.Loft(green, olive, 9, (-376, -59, 68, 29), (-349, -58, 69, 30), (-268, -21, 69, 29), (-185, -16, 62, 28), (-136, 14, 57, 28), (-89, 21, 55, 26), (-32, 21, 54, 26), (4, 4, 51, 26));
            g.Shell(polymer, 7, (-349, 56, 78, 29), (-321, 54, 91, 32), (-184, 52, 88, 32), (-159, 52, 65, 28));
            g.Loft(green, olive, 7, (-191, -14, 13, 24), (-142, -59, -12, 25), (-109, -84, -52, 25), (-37, -88, -62, 25), (-4, -82, -56, 24));
            g.Down(green, olive, 8, (-30, -41, 18, 25), (6, -30, 15, 23), (56, -54, 1, 24), (88, -62, -9, 25));
            g.Inlay(polymer, 25, (-24, -13), (9, -13), (-7, -62), (-46, -62));
            g.Guard(ink, nickel, 78);
            g.Loft(green, olive, 9, (-26, 0, 47, 28), (78, -3, 47, 31), (181, -4, 47, 31), (223, 6, 47, 31), (402, 11, 47, 31), (431, 19, 44, 27));
            g.Box(V(0, 0, 132), V(-10, -88, 130), V(0, -56, 0), V(0, -4.2f, 131), V(40, 0, 84), p =>
            {
                p.Down(blued, steel, 6, (-16, 88, 175, 22), (1, 87, 176, 22), (72, 89, 181, 22), (80, 94, 174, 21));
                p.Block(polymer, 0, -76, 134, 49, 12, 95);
                for (int i = 0; i < 3; i++) p.Block(polymer, 0, -39, 111 + 24 * i, 46, 52, 10);
            }, p => p.Rounds(18, 91, 168, 8, 8));
            foreach (int z in new[] { -326, -215, -106, 66, 192, 306, 393 })
            {
                g.Pin(z, 30, 32, 7, polymer);
                g.Pin(z, 30, 33, 3, steel);
            }
            g.Shell(blued, 7, (-89, 40, 72, 21), (-72, 36, 86, 25), (191, 35, 86, 25), (226, 42, 82, 22));
            g.Port(-41, 52, 25.5f, 162, 26, ink);
            g.Bolt(-31, 63, 25, 104);
            g.Rail(-66, 222, 88, 13);
            g.Optic(146, -133, 287, 92, 24, green);
            g.Band(polymer, 61, 213, 271, 23, 0, 12);
            g.Band(blued, 61, 262, 798, 15, 0, 12);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4;
                g.Band(steel, 61 + 12 * Mathf.Cos(angle), 278, 769, 5, 12 * Mathf.Sin(angle), 6);
            }
            g.Band(polymer, 61, 767, 805, 18);
            g.Barrel(61, 798, 866, 22, 22, 9, blued);
            for (int i = 0; i < 3; i++) g.Pin(810 + 19 * i, 61, 22, 6, ink);
            g.Pin(415, 16, 47, 13, blued);
            g.Pin(415, 16, 48, 6, nickel);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 38 * side;
                g.Rod(polymer, V(x, 17, 414), V(x, 19, 598), 11);
                g.Rod(steel, V(x, 19, 584), V(x, 20, 668), 7);
                g.Band(blued, 19, 578, 601, 13, x);
                g.Band(ink, 20, 655, 677, 16, x);
                for (int i = 0; i < 3; i++) g.Band(polymer, 19.5f, 611 + 15 * i, 615 + 15 * i, 8, x);
            }
            return g.Finish();
        }

        public static WeaponModel MegaBuster()
        {
            var g = new Gun(259, 0, 112, 320);
            const S blue = S.ClothBlue;
            const S light = S.WaterDeep;
            const S trim = S.WaterShallow;
            g.Turn(0, 0, 16, (-65, 0, ink), (-65, 64, ink), (-177, 67, polymer), (-182, 73, navy), (-182, 87, light), (-169, 98, trim), (-149, 99, light), (-143, 90, navy), (-110, 86, navy), (-92, 100, blue), (-52, 107, blue), (79, 105, blue), (103, 96, light), (111, 88, navy), (151, 87, polymer), (157, 95, navy), (175, 101, light), (222, 99, blue), (241, 90, light), (242, 84, trim), (242, 68, navy), (254, 64, polymer), (259, 58, blued), (259, 48, S.Electric), (253, 44, S.Gold), (218, 44, ink), (215, 35, navy), (214, 27, S.LichGlow), (212, 0, ink));
            g.Turn(0, 0, 16, (118, 86, navy), (120, 92, trim), (142, 92, light), (145, 86, navy));
            g.Loft(navy, light, 8, (-112, 81, 91, 23), (-84, 89, 111, 30), (56, 92, 114, 30), (82, 93, 104, 19));
            for (int i = 0; i < 4; i++) g.Block(i == 3 ? S.Electric : S.Gold, 0, 112, -61 + i * 29, 32, 8, 16);
            g.Pin(-30, 0, 110, 37, navy);
            g.Pin(-30, 0, 114, 28, trim);
            g.Pin(-30, 0, 117, 19, polymer);
            g.Pin(-30, 0, 119, 12, S.Electric);
            for (int i = 0; i < 8; i++)
            {
                var matrix = g.kit.matrix;
                g.kit.matrix *= Matrix4x4.Rotate(R(0, 0, i * 45));
                g.Block(navy, 0, 97, 200, 22, 6, 31);
                g.Block(trim, 0, 101, 208, 13, 3, 9);
                if (i % 2 != 0) g.Shell(light, 5, (-116, 76, 90, 17), (-58, 89, 109, 19), (50, 92, 106, 17), (92, 85, 99, 12));
                g.kit.matrix = matrix;
            }
            return g.Finish();
        }

        public static Vector3[] PlaneHubs() => new[] { V(-3.45f, -.06f, 3.68f), V(3.45f, -.06f, 3.68f) };

        public static MeshKit BomberPlane()
        {
            var g = new Gun(0, 0, 0);
            const S belly = S.ClothKhaki;
            g.Loft(olive, S.MossGreen, 350, (-7040, 145, 425, 172), (-5920, 8, 566, 352), (-3380, -519, 741, 652), (-1320, -832, 815, 862), (2960, -851, 843, 912), (4840, -793, 681, 841), (5920, -641, 396, 702), (6420, -553, 227, 585));
            g.Shell(belly, 214, (-6550, 44, 211, 246), (-3390, -550, -77, 642), (-1350, -892, -225, 858), (2960, -906, -180, 919), (4840, -841, -170, 856), (5950, -687, -112, 715), (6420, -576, -173, 588));
            g.Loft(navy, S.Glass, 310, (2350, 670, 867, 522), (3180, 663, 1324, 713), (4310, 575, 1290, 692), (5110, 416, 597, 642));
            g.Shell(olive, 68, (3060, 1204, 1341, 475), (4320, 1180, 1300, 476));
            g.Loft(navy, S.Glass, 225, (6410, -528, 214, 578), (6720, -444, 127, 475), (6970, -281, -36, 219));
            g.Down(olive, S.MossGreen, 47, (-2260, -6630, -6130, 76), (-2140, -6750, -6020, 83), (-1900, -6810, -5850, 90));
            g.Down(sand, sand, 47, (-1900, -6810, -5850, 90), (-1660, -6860, -5670, 98));
            g.Down(olive, S.MossGreen, 47, (-1660, -6860, -5670, 98), (-1400, -6920, -5470, 105), (-318, -6950, -4570, 122));
            g.Beam(olive, V(0, 1306, 4300), V(0, 594, 5120), 85, 66);
            g.Beam(olive, V(0, 208, 6430), V(0, -31, 6980), 74, 62);
            foreach (int z in new[] { -840, -348, 144, 636 })
            {
                float x = 862 + (z + 1320) * .0117f;
                g.Inlay(blued, x + 4, (z, 92), (z + 283, 92), (z + 283, 351), (z, 351));
                g.Inlay(navy, x + 6, (z + 25, 116), (z + 255, 116), (z + 255, 325), (z + 25, 325));
            }
            foreach (var hub in PlaneHubs())
            {
                int sign = hub.x < 0 ? -1 : 1;
                var matrix = g.kit.matrix;
                void Wing(float z, float span, float chord, float y, float thickness)
                {
                    g.kit.matrix = matrix * Matrix4x4.TRS(V(0, y, z), R(0, sign * 90, 0), V(chord, thickness, span));
                    g.Loft(olive, S.MossGreen, .14f, (0, -.4f, .53f, .53f), (.37f, -.37f, .47f, .49f), (.91f, .06f, .48f, .29f), (1, .21f, .44f, .18f));
                    g.Shell(belly, .09f, (0, -.5f, -.15f, .48f), (.37f, -.46f, -.12f, .45f), (.91f, .025f, .22f, .26f), (.99f, .19f, .27f, .17f));
                }
                Wing(430, 10050, 3550, -80, 600);
                Wing(-5590, 3550, 1690, 375, 285);
                g.kit.matrix = matrix * Matrix4x4.Translate(hub * 1000);
                g.Loft(olive, S.MossGreen, 285, (-5420, -206, 133, 210), (-4070, -550, 359, 547), (-1430, -682, 596, 676), (-480, -638, 618, 642));
                g.Turn(0, 0, 12, (-1240, 602, olive), (-990, 706, olive), (-585, 702, olive), (-550, 704, S.ClothYellow), (-373, 704, S.ClothYellow), (-268, 621, olive), (-268, 512, steel), (-414, 493, ink), (-414, 0, blued));
                g.Band(steel, 0, -430, 0, 205);
                g.kit.matrix = matrix;
                g.Beam(olive, V(sign * 695, 916, 3210), V(sign * 397, 1325, 3210), 81, 87);
                g.Beam(olive, V(sign * 696, 930, 4300), V(sign * 397, 1290, 4300), 75, 82);
                g.Beam(olive, V(sign * 403, 1290, 4300), V(sign * 539, 603, 5090), 70, 65);
                g.Beam(olive, V(sign * 690, 919, 4300), V(sign * 604, 522, 5050), 67, 60);
                g.Beam(olive, V(sign * 694, 875, 3250), V(sign * 683, 861, 4310), 74, 80);
                g.Block(blued, sign * 249, -901, 422, 471, 47, 3091);
            }
            return g.Finish().kit;
        }

        public static MeshKit PlanePropeller()
        {
            var g = new Gun(0, 0, 0);
            g.Turn(0, 0, 12, (-153, 0, steel), (-153, 297, steel), (72, 297, olive), (283, 237, olive), (416, 91, olive), (431, 0, olive));
            for (int i = 0; i < 3; i++)
            {
                var matrix = g.kit.matrix;
                g.kit.matrix *= Matrix4x4.Rotate(R(0, 0, 120 * i) * R(0, 18, 0));
                g.Down(polymer, steel, 26, (-1480, -44, 44, 82), (-1210, -61, 61, 126), (-725, -73, 73, 155), (-210, -65, 65, 74));
                g.Down(S.ClothYellow, brass, 15, (-1640, -23, 23, 39), (-1480, -44, 44, 82));
                g.kit.matrix = matrix;
            }
            return g.Finish().kit;
        }

        public static MeshKit AerialBomb()
        {
            var g = new Gun(0, 0, 0);
            g.Turn(0, 0, 12, (-587, 0, steel), (-587, 54, blued), (-420, 66, olive), (-187, 158, olive), (241, 158, olive), (291, 158, S.ClothYellow), (353, 154, olive), (482, 117, olive), (552, 60, olive), (566, 27, steel), (607, 25, polymer), (607, 0, steel));
            for (int i = 0; i < 4; i++)
            {
                g.kit.matrix *= Matrix4x4.Rotate(R(0, 0, 90));
                g.Shell(olive, 4, (-588, 44, 186, 9), (-495, 50, 183, 11), (-277, 105, 119, 8));
            }
            return g.Finish().kit;
        }

        public static MeshKit FieldRadio()
        {
            var g = new Gun(0, 0, 0);
            g.Down(olive, S.MossGreen, 10, (-119, -32, 32, 42), (-107, -35, 35, 46), (76, -35, 35, 46), (92, -30, 30, 41));
            g.Down(polymer, blued, 9, (-126, -36, 36, 47), (-103, -36, 36, 47));
            g.Down(polymer, blued, 9, (66, -36, 36, 47), (94, -36, 36, 47));
            g.Rod(steel, V(-28, 123, 8), V(-28, 158, 8), 11);
            g.Rod(polymer, V(-28, 149, 8), V(-36, 374, 8), 6);
            g.Rod(polymer, V(21, 121, 5), V(21, 147, 5), 14);
            g.Block(brass, 21, 148, 0, 4, 3, 14);
            g.Block(ink, 0, 77, -36, 74, 37, 6);
            g.Block(S.LichGlow, 0, 77, -40, 63, 26, 3);
            for (int i = 0; i < 5; i++)
            {
                g.Block(polymer, 22 - 10 * i, 69 + 2 * i, -42, 6, 6 + 4 * i, 2);
                g.Block(blued, 0, 39 - 10 * i, -36, 62, 5, 5);
            }
            g.Block(polymer, 46, 53, 0, 10, 64, 27);
            g.Block(S.Red, 52, 60, 0, 4, 35, 19);
            g.Block(S.Electric, 0, 126, -11, 10, 6, 10);
            g.Block(steel, 0, 83, 38, 32, 15, 12);
            g.Down(polymer, steel, 3, (-88, 42, 50, 16), (-20, 41, 48, 16), (-6, 34, 43, 16));
            g.Block(ink, 0, -41, 35, 67, 31, 4);
            for (int i = 0; i < 3; i++) g.Block(i == 0 ? olive : steel, (i - 1) * 21, -41, 38, 16, 21, 4);
            return g.Finish().kit;
        }
    }
}
