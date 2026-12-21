using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        sealed partial class Gun
        {
            public void FieldStock(float heel, S wood, S trim, S pad, bool high = false)
            {
                float comb = high ? 54 : 40;
                float toe = high ? -68 : -78;
                Loft(wood, trim, 10, (heel, toe, comb - 12, 24), (heel + 21, toe + 2, comb - 7, 26), (-190, -36, comb, 25), (-150, -25, comb - 2, 22), (-124, -22, 24, 19), (-92, -29, 21, 19), (-64, -47, 28, 21), (-39, -48, 42, 22), (-14, -21, 49, 21), (10, 5, 48, 20));
                Shell(pad, 9, (heel - 18, toe + 7, comb - 19, 22), (heel - 13, toe - 2, comb - 10, 26), (heel + 2, toe, comb - 10, 25));
                Loft(trim, wood, 6, (heel + 2, toe + 11, comb - 16, 24), (heel + 7, toe + 12, comb - 15, 25));
                Inlay(trim, 26.3f, (heel + 25, 2), (heel + 41, comb - 20), (-208, comb - 14), (-239, 1), (heel + 58, -19));
                Pin(heel + 49, -32, 26, 4, pad);
            }

            public void Saddle(S shell, float x, float y, float start, int count)
            {
                Block(ink, x + 6, y, start + (count - 1) * 13, 18, 38, count * 26 + 6);
                for (int i = 0; i < count; i++)
                {
                    float z = start + 26 * i;
                    Rod(shell, V(x, y - 30, z), V(x, y + 21, z), 11);
                    Rod(brass, V(x, y + 21, z), V(x, y + 31, z), 11.6f);
                    Rod(S.Leather, V(x, y + 30, z), V(x, y + 32, z), 4);
                    Rod(polymer, V(x, y - 13, z), V(x, y + 1, z), 12.5f);
                }
            }
        }

        public static WeaponModel PumpShotgun()
        {
            var g = new Gun(680, 56, 101);
            g.FieldStock(-373, navy, blued, polymer, true);
            g.Loft(blued, steel, 8, (-53, 3, 49, 20), (-28, 0, 74, 26), (-4, 0, 80, 27), (142, 1, 80, 27), (166, 8, 71, 24));
            g.Guard(polymer, steel, 77, true);
            g.Port(35, 31, 27.4f, 102, 34, S.MetalLight);
            g.Pin(-14, 21, 27.5f, 5, steel);
            g.Saddle(S.ClothRed, -40, 40, 21, 4);
            g.Barrel(56, 156, 680, 20, 17, 12, blued);
            g.Band(steel, 17, 150, 578, 16, 0, 12);
            g.Band(polymer, 17, 560, 590, 19);
            g.Band(blued, 17, 588, 595, 13);
            g.Shell(polymer, 5, (527, 0, 72, 16), (545, 0, 72, 16));
            g.Pin(536, 34, 18, 5, nickel);
            g.Shell(navy, 10, (208, -5, 34, 23), (220, -12, 42, 30), (389, -12, 42, 30), (414, -1, 34, 25));
            for (int i = 0; i < 9; i++)
            {
                float z = 228 + i * 19;
                g.Shell(polymer, 11, (z, -15, 44, 33), (z + 10, -15, 44, 33));
            }
            g.Band(polymer, 56, 632, 672, 19);
            return g.Irons(15, 654, 74, 69);
        }

        public static WeaponModel SingleShotgun()
        {
            var g = new Gun(657, 48, 91);
            g.Loft(honey, walnut, 9, (-365, -86, 12, 24), (-333, -78, 17, 24), (-165, -26, 30, 21), (-133, -20, 24, 19), (-104, -23, 24, 18), (-57, -36, 34, 22), (-30, -25, 42, 21), (3, 3, 47, 19));
            g.Shell(blued, 8, (-382, -84, 7, 22), (-376, -89, 12, 25), (-361, -86, 15, 25));
            g.Inlay(walnut, 24.2f, (-349, -35), (-331, -27), (-241, -12), (-266, -24), (-342, -46));
            g.Pin(-345, -57, 25, 5, steel);
            g.Shell(blued, 7, (-36, 5, 48, 20), (-13, 0, 63, 22), (65, 0, 65, 22), (105, 12, 48, 20));
            g.Pin(68, 22, 23, 11, steel);
            g.Pin(68, 22, 24, 5, polymer);
            g.Pin(5, 32, 23, 5, nickel);
            g.Strip(steel, 11, 11, (-8, 44), (-27, 62), (-50, 68));
            g.Guard(polymer, S.MetalLight, 71, true);
            g.Barrel(48, 91, 657, 21, 16, 11, blued);
            g.Turn(0, 48, 12, (56, 0, blued), (56, 23, steel), (169, 23, steel), (201, 19, blued));
            g.Band(polymer, 48, 143, 153, 24);
            g.Loft(honey, walnut, 9, (96, 11, 36, 18), (115, 1, 43, 24), (302, 7, 43, 23), (340, 14, 40, 21), (363, 25, 39, 15));
            g.Pin(185, 20, 24.6f, 4, steel);
            g.Shell(walnut, 8, (293, 5, 44, 25), (308, 6, 44, 25));
            g.Band(steel, 48, 615, 652, 17.8f);
            return g.Irons(29, 636, 59, 60);
        }

        public static WeaponModel DoubleBarrel()
        {
            var g = new Gun(610, 46, 94);
            g.FieldStock(-371, S.Rust, walnut, blued, true);
            g.Guard(blued, brass, 84, true);
            g.Trigger(brass, 54);
            g.Shell(steel, 8, (-44, 7, 49, 19), (-16, -1, 67, 29), (11, -2, 71, 34), (96, 0, 70, 35), (124, 10, 54, 32));
            g.Shell(nickel, 5, (-7, 7, 52, 32), (9, 5, 60, 36), (94, 6, 60, 36), (106, 11, 51, 33));
            g.Inlay(blued, 36.4f, (13, 31), (25, 15), (76, 15), (89, 31), (76, 51), (26, 51));
            g.Inlay(steel, 36.8f, (18, 31), (28, 19), (74, 19), (84, 31), (74, 47), (28, 47));
            g.Inlay(brass, 37.2f, (25, 32), (51, 27), (76, 32), (51, 37));
            g.Inlay(S.DesertSandDark, 37.4f, (42, 32), (51, 21), (60, 32), (51, 43));
            g.Pin(51, 32, 37.6f, 4, blued);
            g.Pin(96, 18, 36.6f, 9, blued);
            g.Pin(96, 18, 37, 5, brass);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 20.2f;
                g.Barrel(46, 97, 610, 18.4f, 17, 12, blued, x);
                g.Band(steel, 46, 88, 175, 19.3f, x, 12);
                g.Band(S.DesertSandDark, 46, 153, 159, 20, x, 12);
            }
            g.Shell(steel, 2, (72, 47, 69, 8), (173, 50, 68, 8), (607, 51, 66, 7));
            g.Block(blued, 0, 48, 394, 12, 9, 428);
            g.Loft(S.Rust, walnut, 8, (112, 10, 40, 27), (136, 1, 42, 32), (278, 4, 42, 30), (313, 16, 39, 26), (331, 28, 39, 22));
            g.Pin(213, 18, 31.5f, 4, brass);
            g.Strip(blued, 12, 9, (1, 61), (-18, 68), (-61, 60));
            g.Block(steel, 0, 62, -59, 19, 7, 18, -12);
            return g.Irons(35, 589, 66, 62);
        }

        public static WeaponModel Carbine22()
        {
            var g = new Gun(591, 45, 84);
            g.FieldStock(-350, honey, S.PlankDark, polymer);
            g.Loft(honey, S.PlankDark, 8, (-27, 3, 39, 21), (12, -1, 42, 23), (153, 0, 42, 23), (236, 6, 43, 21), (340, 12, 43, 19), (354, 20, 41, 16));
            g.Shell(blued, 6, (-25, 31, 48, 15), (-13, 28, 64, 20), (115, 27, 64, 20), (144, 32, 59, 16));
            g.Guard(polymer, steel, 74, true);
            g.Port(18, 43, 20.5f, 76, 15, nickel);
            g.Rod(steel, V(17, 52, 75), V(34, 52, 75), 5);
            g.Pin(113, 20, 24, 4, blued);
            g.Down(blued, steel, 4, (-5, 89, 141, 17), (22, 92, 140, 17), (30, 94, 132, 15));
            g.Barrel(45, 132, 591, 14, 10, 5, blued);
            g.Shell(polymer, 8, (297, 9, 46, 22), (317, 10, 46, 22));
            g.Band(polymer, 45, 298, 316, 15);
            g.Band(steel, 45, 550, 585, 13);
            g.Inlay(walnut, 22.9f, (146, 16), (211, 23), (224, 28), (171, 26));
            return g.Irons(12, 567, 58, 52);
        }

        public static WeaponModel LeverAction()
        {
            var g = new Gun(610, 56, 99);
            g.Loft(walnut, honey, 9, (-378, -72, 25, 24), (-352, -66, 31, 25), (-190, -23, 42, 22), (-159, -15, 38, 20), (-142, -13, 29, 19), (-34, 2, 54, 20));
            g.Shell(blued, 7, (-394, -73, 21, 22), (-389, -76, 26, 25), (-375, -73, 27, 25));
            g.Shell(S.DesertSandDark, 6, (-48, 1, 51, 21), (-34, 0, 72, 24), (98, 0, 72, 24), (127, 12, 68, 21));
            g.Shell(blued, 5, (-41, 56, 68, 17), (-23, 57, 76, 19), (116, 55, 76, 18));
            g.Inlay(brass, 24.4f, (-26, 17), (-10, 7), (88, 7), (93, 52), (5, 52), (-26, 42));
            g.Port(5, 23, 24.8f, 79, 21, blued);
            g.Pin(-16, 31, 25, 6, blued);
            g.Pin(91, 15, 25, 4, steel);
            g.Trigger(steel, 28);
            g.Strip(blued, 13, 8, (-43, 11), (-54, 62), (-68, 74), (-81, 76));
            g.Strip(blued, 12, 8, (71, 8), (66, -22), (56, -37), (31, -48), (-52, -64), (-79, -62), (-94, -51), (-99, -33), (-93, -19), (-80, -10), (-61, -4), (-38, 2));
            g.Strip(blued, 11, 6, (1, 6), (-3, -13), (3, -30), (22, -48));
            g.Barrel(56, 110, 610, 15, 13, 7, blued);
            g.Band(blued, 26, 104, 570, 12);
            g.Band(steel, 26, 561, 577, 13);
            g.Loft(walnut, honey, 9, (118, 7, 49, 20), (145, 0, 51, 25), (326, 2, 51, 24), (353, 10, 49, 21));
            g.Shell(S.DesertSandDark, 7, (322, -1, 53, 26), (337, 0, 53, 26));
            g.Band(steel, 56, 323, 336, 16);
            g.Shell(steel, 8, (515, 12, 70, 15), (530, 12, 70, 15));
            g.Pin(522, 40, 16, 4, brass);
            return g.Irons(77, 589, 69, 63);
        }

    }
}
