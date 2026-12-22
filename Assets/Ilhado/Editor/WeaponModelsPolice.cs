using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        public static WeaponModel Smg()
        {
            var g = new Gun(310, 49, 108);
            g.Grip(polymer, navy);
            g.Guard(ink, steel, 71);
            g.Shell(navy, 7, (-69, 19, 55, 21), (-30, 3, 55, 23), (21, 0, 53, 23), (62, 2, 50, 22), (129, 8, 51, 24));
            g.Turn(0, 53, 12, (-83, 0, polymer), (-83, 25, polymer), (-74, 30, polymer), (-61, 30, blued), (-57, 27, steel), (121, 27, blued), (149, 21, blued));
            g.Shell(blued, 5, (-85, 19, 76, 29), (-67, 15, 76, 29));
            g.Shell(polymer, 7, (-273, -27, 60, 22), (-263, -32, 69, 26), (-247, -25, 68, 24), (-237, 21, 62, 19));
            for (int side = -1; side <= 1; side += 2)
            {
                g.Block(steel, side * 20, 42, -159, 10, 13, 186);
                g.Block(polymer, side * 24, 43, -118, 6, 6, 88);
            }
            g.Pin(-75, 47, 31, 6, nickel);
            g.Selector(-46, 41, 23.4f);
            g.Port(17, 45, 27, 82, 19);
            g.Down(polymer, blued, 5, (-30, 66, 127, 22), (20, 67, 124, 22), (28, 66, 121, 23));
            g.Clip(94, 170, 22, 16, 43, blued, polymer, 2, -12, 122, 64, -28.2f);
            g.Barrel(49, 123, 310, 15, 12, 7, steel);
            g.Shell(navy, 10, (128, 4, 59, 26), (146, -3, 61, 30), (216, 8, 60, 26), (238, 13, 55, 23));
            for (int i = 0; i < 5; i++)
            {
                float z = 150 + i * 15;
                g.Shell(polymer, 9, (z, -5 + i * 2, 62, 31 - i), (z + 6, -4 + i * 2, 62, 31 - i));
            }
            g.Band(steel, 71, 90, 240, 10);
            g.Band(polymer, 71, 217, 244, 12);
            g.Slide(V(-55, 71, 158), 64, p =>
            {
                p.Rod(blued, V(0, 70, 162), V(-40, 70, 158), 6);
                p.Block(polymer, -39, 70, 158, 19, 14, 23);
            });
            g.Band(polymer, 49, 234, 258, 19);
            g.Band(blued, 49, 272, 302, 17);
            g.Band(polymer, 49, 280, 287, 18);
            g.Shell(blued, 4, (228, 40, 87, 13), (243, 39, 87, 12), (250, 44, 75, 9));
            g.Shell(polymer, 4, (-56, 74, 88, 15), (-20, 70, 88, 16), (-8, 73, 80, 13));
            return g.Irons(-36, 235, 82, 80);
        }

        public static WeaponModel Carbine9()
        {
            var g = new Gun(429, 51, 106);
            g.Loft(navy, blued, 9, (-341, -42, 49, 25), (-294, -27, 56, 25), (-198, 21, 59, 21), (-82, 21, 64, 21), (-35, 3, 70, 25), (88, 3, 70, 25), (143, 6, 66, 25), (278, 11, 55, 21));
            g.Shell(polymer, 9, (-362, -53, 41, 23), (-347, -54, 52, 28), (-334, -44, 53, 26));
            g.Strip(blued, 24, 23, (-317, -24), (-259, -59), (-61, -77), (-27, -10));
            g.Down(polymer, blued, 7, (-16, -35, 22, 21), (16, -26, 18, 20), (72, -76, -21, 21), (91, -78, -36, 19));
            g.Guard(ink, steel, 71);
            g.Down(blued, polymer, 6, (-22, 68, 135, 22), (27, 72, 125, 21));
            g.Clip(101, 132, 20, 15, 0, polymer, steel, 1, -27, 98, 60, -27.2f);
            g.Band(blued, 52, -72, 162, 26, 0, 12);
            g.Port(10, 39, 26, 89, 22, S.MetalLight);
            g.Slide(V(-54, 52, 92), 58, p => p.Shell(blued, 3, (85, 47, 57, 34), (99, 47, 57, 34)));
            g.Rail(12, 138, 79, 8);
            g.Pin(-50, 38, 26, 6, steel);
            g.Barrel(51, 135, 429, 14, 11, 7, steel);
            g.Band(polymer, 51, 158, 365, 23, 0, 12);
            g.Band(blued, 51, 349, 378, 25, 0, 12);
            g.Band(polymer, 51, 398, 421, 15);
            g.Shell(blued, 8, (154, 2, 46, 26), (206, -4, 46, 27), (287, 15, 44, 22));
            for (int i = 0; i < 6; i++)
            {
                float z = 173 + 29 * i;
                g.Inlay(steel, 22.6f, (z, 49), (z + 18, 49), (z + 22, 56), (z + 4, 56));
            }
            g.Shell(blued, 4, (-50, 66, 86, 14), (-13, 69, 86, 16));
            return g.Irons(-31, 361, 80, 70);
        }

        public static WeaponModel PatrolRifle()
        {
            var g = new Gun(658, 49, 128);
            g.Loft(polymer, blued, 9, (-387, -49, 64, 26), (-363, -47, 67, 26), (-191, 4, 68, 22), (-98, 21, 69, 21));
            g.Shell(ink, 9, (-408, -46, 56, 24), (-398, -53, 66, 27), (-383, -49, 66, 27));
            g.Inlay(navy, 25.7f, (-362, 4), (-343, 48), (-201, 49), (-245, 29));
            g.ArReceiver(navy, 175);
            g.Clip(119, 110, 33, 18, 10, steel, blued, 3, 0, 94, 66, -40.2f);
            g.Strip(blued, 26, 15, (-70, 61), (-54, 102), (-38, 108), (81, 108), (97, 104), (125, 69));
            g.Block(polymer, 0, 75, 21, 31, 10, 169);
            g.Shell(polymer, 3, (-66, 99, 111, 16), (-20, 99, 111, 16));
            g.Barrel(49, 157, 658, 15, 12, 7, steel);
            g.Turn(0, 49, 12, (166, 0, ink), (166, 37, blued), (185, 39, polymer), (438, 28, navy), (453, 28, ink), (453, 0, ink));
            for (int i = 0; i < 10; i++)
            {
                float z = 189 + 25 * i;
                g.Band(polymer, 49, z, z + 10, 40 - i, 0, 12);
            }
            g.Band(blued, 49, 447, 521, 19);
            g.Strip(blued, 17, 13, (455, 60), (487, 108), (501, 109), (511, 60));
            g.Band(polymer, 49, 599, 648, 17);
            g.Band(blued, 49, 609, 617, 18);
            return g.Irons(-44, 494, 105, 103);
        }
    }
}
