using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        sealed partial class Gun
        {
            public void ArReceiver(S finish, float end)
            {
                Grip(polymer, finish);
                Guard(ink, steel, 78);
                Shell(finish, 7, (-108, 25, 66, 22), (-71, 14, 68, 24), (-16, -1, 68, 24), (68, -1, 66, 24), (end - 4, 12, 64, 24));
                Down(finish, blued, 6, (-25, 70, 164, 25), (21, 75, 161, 25), (36, 74, 155, 25));
                Shell(polymer, 3, (73, -40, -30, 27), (155, -40, -30, 27));
                Loft(blued, steel, 7, (-97, 35, 70, 24), (-77, 30, 74, 27), (end, 30, 74, 27));
                Door(30, 40, 27.6f, 104, 23, V(-58, 25, 53), 82);
                Selector(-56, 47, 27.4f);
                Pin(-55, 32, 27, 5, ink);
                Pin(142, 18, 26, 5, steel);
                Block(polymer, 0, 64, -88, 69, 12, 13);
                Block(steel, -27, 24, 53, 9, 22, 14);
                Block(polymer, -30, 28, 53, 7, 10, 19);
            }

            public void SlideStock(S finish, float heel)
            {
                Band(blued, 46, heel + 45, -88, 21, 0, 12);
                Band(ink, 46, -133, -103, 25);
                Shell(finish, 9, (heel, -45, 66, 25), (heel + 26, -39, 69, 25), (heel + 72, 6, 69, 24), (heel + 159, 19, 69, 24));
                Shell(polymer, 8, (heel - 19, -42, 58, 24), (heel - 13, -49, 67, 27), (heel + 2, -47, 68, 27));
                Strip(finish, 24, 17, (heel + 10, -28), (heel + 104, -7), (heel + 133, 29));
                Pin(heel + 104, 28, 25, 7, ink);
                Inlay(blued, 24.8f, (heel + 37, 39), (heel + 149, 39), (heel + 149, 51), (heel + 37, 51));
                Block(polymer, 0, 6, heel + 125, 35, 11, 57, -13);
            }

            public void Shroud(S color, float start, float end, int count)
            {
                Shell(color, 10, (start, 7, 76, 31), (end - 13, 7, 76, 31), (end, 12, 70, 27));
                float pitch = (end - start - 25) / count;
                for (int i = 0; i < count; i++)
                {
                    float z = start + 8 + pitch * i;
                    float length = pitch * .74f;
                    Inlay(polymer, 31.5f, (z, 46), (z + length, 46), (z + length + 5, 60), (z + 5, 60));
                }
                Block(blued, 0, 25, (start + end) * .5f, 65, 12, end - start - 30);
            }
        }

        public static WeaponModel Ak()
        {
            var g = new Gun(645, 44, 115);
            g.Loft(S.Rust, honey, 8, (-390, -65, 36, 25), (-359, -61, 39, 25), (-237, -24, 52, 23), (-183, -13, 48, 21), (-148, -6, 46, 20), (-86, 3, 58, 21));
            g.Shell(polymer, 7, (-405, -64, 34, 23), (-400, -68, 38, 26), (-386, -65, 38, 26));
            g.Pin(-352, -31, 26, 6, blued);
            g.Shell(olive, 8, (-297, -46, 47, 26), (-260, -34, 51, 25));
            g.Grip(walnut, polymer);
            g.Guard(polymer, steel, 73);
            g.Clip(119, 181, 35, 19, 75, polymer, steel, 3, -8, 124, 64, -1, -24);
            g.Loft(blued, steel, 5, (-110, 5, 63, 27), (-77, -1, 65, 29), (183, 1, 65, 29), (222, 9, 62, 25));
            g.Turn(0, 62, 12, (-107, 0, polymer), (-107, 20, steel), (-91, 28, blued), (111, 28, blued), (127, 22, polymer), (127, 0, polymer));
            g.Block(steel, 0, 67, -108, 21, 11, 12);
            g.Port(7, 36, 29.6f, 129, 22, polymer);
            g.Slide(V(56, 53, 104), 74, p => p.Rod(steel, V(24, 53, 99), V(53, 53, 106), 7));
            g.Beam(steel, V(31, 44, -51), V(31, 18, 89), 5, 10);
            foreach (int z in new[] { -75, -51, 152, 172 }) g.Pin(z, 38, 31, 5, S.MetalLight);
            g.Shell(polymer, 6, (115, 40, 94, 20), (182, 38, 93, 20), (217, 38, 82, 21));
            g.Barrel(44, 207, 610, 15, 12, 7, steel);
            g.Band(blued, 77, 192, 450, 13);
            g.Loft(S.Rust, honey, 9, (215, 5, 55, 26), (236, -4, 55, 31), (279, -8, 55, 31), (397, 8, 55, 27));
            g.Shell(walnut, 7, (237, 61, 87, 21), (265, 60, 91, 23), (362, 60, 91, 23), (384, 60, 87, 21));
            g.Shell(blued, 6, (386, 6, 62, 29), (404, 7, 62, 29));
            g.Shell(blued, 5, (437, 29, 89, 15), (451, 28, 89, 15), (489, 27, 55, 13));
            g.Rod(blued, V(0, 18, 375), V(0, 18, 578), 4);
            g.Shell(blued, 5, (537, 13, 64, 14), (561, 12, 95, 14), (583, 16, 96, 13), (590, 33, 59, 12));
            g.Band(polymer, 44, 584, 617, 17);
            g.SlantBrake();
            return g.Irons(144, 571, 84, 86);
        }

        sealed partial class Gun
        {
            public void SlantBrake()
            {
                for (int i = 0; i < 12; i++)
                {
                    Vector3 Lip(int index, float radius, bool front)
                    {
                        float a = (index + .5f) * Mathf.PI / 6;
                        float y = radius * Mathf.Sin(a);
                        return V(radius * Mathf.Cos(a), 44 + y, front ? 645 - y * .72f : 614);
                    }
                    int j = i + 1;
                    var n = Lip(i, 16, false) - V(0, 44, 614);
                    kit.QuadFacing(Lip(i, 16, false), Lip(j, 16, false), Lip(j, 16, true), Lip(i, 16, true), n, blued);
                    kit.QuadFacing(Lip(i, 16, true), Lip(j, 16, true), Lip(j, 9, true), Lip(i, 9, true), Vector3.forward, steel);
                    kit.QuadFacing(Lip(i, 9, true), Lip(j, 9, true), Lip(j, 9, false), Lip(i, 9, false), -n, ink);
                }
            }
        }

        public static WeaponModel M4()
        {
            var g = new Gun(593, 49, 127);
            g.SlideStock(sand, -348);
            g.ArReceiver(sand, 176);
            g.Clip(118, 157, 33, 18, 26, blued, polymer, 3, 0, 114, 66, -40);
            g.Rail(-75, 167, 76, 12);
            g.Shroud(sand, 170, 406, 7);
            g.Rail(179, 386, 78, 10);
            g.Barrel(49, 382, 593, 15, 12, 7, steel);
            g.Band(blued, 49, 400, 443, 19);
            g.Band(polymer, 49, 529, 581, 18);
            g.Band(steel, 49, 546, 554, 19);
            int from = g.kit.vertexCount;
            g.Strip(polymer, 18, 13, (414, 59), (441, 103), (454, 104), (464, 48));
            g.sightRanges.Add(new Vector2Int(from, g.kit.vertexCount));
            g.Band(blued, 49, 451, 474, 17);
            from = g.kit.vertexCount;
            g.Shell(polymer, 5, (-78, 78, 103, 16), (-30, 77, 103, 19), (-14, 77, 87, 16));
            g.Pin(-48, 91, 22, 7, steel);
            g.sightRanges.Add(new Vector2Int(from, g.kit.vertexCount));
            return g.Irons(-50, 448, 98, 99);
        }

        public static WeaponModel Dmr()
        {
            var g = new Gun(791, 52, 139, 267);
            g.Loft(olive, sand, 9, (-389, -28, 69, 26), (-349, -25, 75, 27), (-285, 10, 74, 26), (-110, 17, 67, 22));
            g.Shell(polymer, 9, (-415, -48, 68, 25), (-389, -46, 70, 29), (-381, -26, 67, 27));
            g.Strip(olive, 21, 16, (-370, -16), (-330, -30), (-235, -14), (-179, 31));
            g.Shell(blued, 8, (-356, 55, 79, 23), (-329, 53, 88, 29), (-197, 53, 88, 29), (-172, 56, 70, 23));
            g.Pin(-304, 43, 28, 7, polymer);
            g.Pin(-218, 43, 27, 7, polymer);
            g.ArReceiver(olive, 185);
            g.Band(blued, 46, -140, -82, 25);
            g.Box(V(0, 0, 119), V(0, -86, 123), V(0, -68, 4), V(0, -40.2f, 119), V(36, 0, 72), p =>
            {
                p.Down(blued, steel, 5, (-8, 80, 157, 20), (105, 87, 164, 20));
                p.Down(polymer, polymer, 4, (101, 84, 167, 21), (112, 85, 168, 21));
                p.Inlay(polymer, 20.5f, (95, -44), (103, -44), (107, -95), (99, -95));
                p.Inlay(polymer, 20.5f, (134, -44), (142, -44), (146, -95), (138, -95));
            }, p => p.Rounds(9, 82, 150, 8, 8));
            g.Shroud(olive, 181, 491, 6);
            g.Rail(165, 477, 78, 9);
            g.Block(blued, 0, 80, 45, 31, 14, 244);
            g.Optic(139, -108, 274, 83, 20, sand);
            g.Barrel(52, 470, 791, 17, 21, 9, blued);
            g.Band(steel, 52, 505, 543, 21);
            g.Band(polymer, 52, 658, 784, 23, 0, 12);
            g.Band(olive, 52, 666, 682, 24);
            return g.Finish();
        }

        public static WeaponModel MilitarySmg()
        {
            var g = new Gun(326, 47, 110);
            g.Grip(polymer, olive);
            g.Guard(ink, steel, 78);
            g.Loft(olive, sand, 7, (-112, 17, 66, 25), (-96, 9, 74, 29), (-20, -1, 75, 29), (137, 2, 75, 29), (205, 14, 69, 26));
            g.Shell(blued, 5, (-116, 10, 72, 27), (-95, 9, 72, 30));
            g.Strip(polymer, 28, 21, (-106, 51), (-245, 51), (-267, 38), (-267, -29), (-232, -27), (-104, 28));
            g.Shell(olive, 6, (-288, -42, 51, 19), (-276, -43, 60, 21), (-258, -39, 55, 21));
            g.Pin(-103, 37, 32, 7, steel);
            g.Down(polymer, blued, 5, (-19, 74, 144, 24), (34, 77, 138, 23));
            g.Clip(108, 181, 24, 17, 0, polymer, blued, 2, 17, 130, 70, -34.2f);
            g.Port(-45, 40, 29.5f, 128, 22);
            g.Selector(-58, 46, 29.4f);
            g.Rail(-28, 166, 76, 11);
            g.Inlay(ink, 29.5f, (92, 60), (172, 60), (172, 67), (92, 67));
            g.Slide(V(-56, 63, 158), 62, p =>
            {
                p.Shell(polymer, 3, (151, 57, 70, 5), (165, 57, 70, 5));
                p.kit.Shift(V(-41, 0, 0) * .001f);
                p.Block(steel, -32, 63.5f, 158, 14, 6, 10);
            });
            g.Shell(polymer, 4, (144, -16, 46, 31), (209, -10, 53, 31), (227, 11, 52, 27));
            g.Shell(blued, 5, (187, 35, 83, 20), (223, 29, 86, 20));
            for (int i = 0; i < 3; i++) g.Block(blued, 0, 16, 157 + 20 * i, 64, 29, 9, -11);
            g.Barrel(47, 212, 326, 19, 22, 9, blued);
            g.Band(polymer, 47, 236, 320, 25, 0, 12);
            g.Band(sand, 47, 244, 252, 26, 0, 12);
            g.Shell(blued, 4, (-94, 68, 88, 16), (-48, 70, 88, 16));
            return g.Irons(-71, 205, 82, 80);
        }
    }
}
