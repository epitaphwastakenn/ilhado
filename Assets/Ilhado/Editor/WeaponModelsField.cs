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
            g.Door(35, 31, 27.4f, 102, 34, V(0, 0, 0), 76, S.MetalLight);
            g.Block(ink, 0, -.1f, 106, 30, 1, 92);
            g.Pin(-14, 21, 27.5f, 5, steel);
            g.Saddle(S.ClothRed, -40, 40, 21, 4);
            g.Barrel(56, 156, 680, 20, 17, 12, blued);
            g.Band(steel, 17, 150, 578, 16, 0, 12);
            g.Band(polymer, 17, 560, 590, 19);
            g.Band(blued, 17, 588, 595, 13);
            g.Shell(polymer, 5, (527, 0, 72, 16), (545, 0, 72, 16));
            g.Pin(536, 34, 18, 5, nickel);
            var pump = g.Part(PartKind.Pump, V(0, 15, 320), p =>
            {
                p.Shell(navy, 10, (246, -5, 34, 23), (258, -12, 42, 30), (389, -12, 42, 30), (414, -1, 34, 25));
                for (int i = 0; i < 7; i++)
                {
                    float z = 266 + i * 19;
                    p.Shell(polymer, 11, (z, -15, 44, 33), (z + 10, -15, 44, 33));
                }
            });
            pump.travel = V(0, 0, -72) * .001f;
            var shell = g.Loose(PartKind.Round, V(0, 14, 120), V(-10, -42, -34), p => p.ShellCase(0, 14, 88, 152));
            shell.grip = V(-16, -24, 72) * .001f;
            g.reloadStyle = ReloadStyle.Shells;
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
            g.Shell(blued, 7, (-36, 5, 48, 20), (-13, 0, 63, 22), (45, 0, 65, 22));
            g.Shell(blued, 5, (45, 0, 25, 22), (92, 2, 25, 22), (105, 8, 23, 20));
            g.Block(ink, 0, 25.2f, 70, 24, 1, 46);
            g.Pin(88, 13, 23, 9, steel);
            g.Pin(88, 13, 24, 4, polymer);
            g.Pin(5, 32, 23, 5, nickel);
            g.Strip(steel, 11, 11, (-8, 44), (-27, 62), (-50, 68));
            g.Guard(polymer, S.MetalLight, 71, true);
            var hinge = V(0, 13, 88);
            var barrels = g.Part(PartKind.Barrels, hinge, p =>
            {
                p.Barrel(48, 91, 657, 21, 16, 11, blued);
                p.Shell(steel, 6, (47, 27, 66, 21.5f), (104, 27, 66, 21.5f), (112, 31, 63, 18));
                p.Band(ink, 48, 46.4f, 47.2f, 12.2f, 0, 12);
                p.Turn(0, 48, 12, (100, 0, blued), (100, 23, steel), (169, 23, steel), (201, 19, blued));
                p.Band(polymer, 48, 143, 153, 24);
                p.Loft(honey, walnut, 9, (108, 11, 36, 18), (122, 1, 43, 24), (302, 7, 43, 23), (340, 14, 40, 21), (363, 25, 39, 15));
                p.Pin(185, 20, 24.6f, 4, steel);
                p.Shell(walnut, 8, (293, 5, 44, 25), (308, 6, 44, 25));
                p.Band(steel, 48, 615, 652, 17.8f);
                p.FrontSight(636, 60);
            });
            barrels.turn = 41;
            var shell = g.Loose(PartKind.Round, hinge, V(0, 0, -66), p => p.ShellCase(0, 48, 45, 109));
            shell.grip = V(-34, 12, 46) * .001f;
            g.reloadStyle = ReloadStyle.Break;
            g.RearSight(29, 59);
            return g.Finish();
        }

        public static WeaponModel DoubleBarrel()
        {
            var g = new Gun(610, 46, 94);
            g.FieldStock(-371, S.Rust, walnut, blued, true);
            g.Guard(blued, brass, 84, true);
            g.Trigger(brass, 54);
            g.Shell(steel, 8, (-44, 7, 49, 19), (-16, -1, 67, 29), (11, -2, 71, 34), (59, -1, 71, 35));
            g.Shell(steel, 5, (59, -1, 26, 35), (100, 0, 26, 35), (124, 9, 23, 32));
            g.Shell(nickel, 5, (-7, 7, 52, 32), (6, 5, 60, 36), (58, 5, 60, 36));
            g.Shell(nickel, 4, (58, 5, 24, 36), (98, 6, 24, 36), (110, 10, 22, 33));
            g.Block(ink, 0, 26.2f, 84, 56, 1, 40);
            g.Inlay(blued, 36.4f, (8, 31), (16, 15), (46, 15), (54, 31), (46, 51), (16, 51));
            g.Inlay(steel, 36.8f, (11.5f, 31), (18, 19), (44, 19), (50.5f, 31), (44, 47), (18, 47));
            g.Inlay(brass, 37.2f, (15, 32), (31, 27), (47, 32), (31, 37));
            g.Inlay(S.DesertSandDark, 37.4f, (24, 32), (31, 21), (38, 32), (31, 43));
            g.Pin(31, 32, 37.6f, 4, blued);
            g.Pin(98, 14, 36.6f, 8, blued);
            g.Pin(98, 14, 37, 4, brass);
            var hinge = V(0, 14, 98);
            var barrels = g.Part(PartKind.Barrels, hinge, p =>
            {
                p.Shell(steel, 6, (61, 27, 70, 35.4f), (104, 27, 69, 35.4f), (122, 30, 63, 32));
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * 20.2f;
                    p.Barrel(46, 97, 610, 18.4f, 17, 12, blued, x);
                    p.Band(steel, 46, 100, 175, 19.3f, x, 12);
                    p.Band(S.DesertSandDark, 46, 153, 159, 20, x, 12);
                    p.Band(ink, 46, 60.4f, 61.2f, 12.6f, x, 12);
                }
                p.Shell(steel, 2, (72, 47, 71.5f, 8), (173, 50, 68, 8), (607, 51, 66, 7));
                p.Block(blued, 0, 48, 394, 12, 9, 428);
                p.Loft(S.Rust, walnut, 8, (127, 10, 40, 27), (142, 1, 42, 32), (278, 4, 42, 30), (313, 16, 39, 26), (331, 28, 39, 22));
                p.Pin(213, 18, 31.5f, 4, brass);
                p.FrontSight(589, 62);
            });
            barrels.turn = 41;
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 20.2f;
                var shell = g.Loose(PartKind.Round, hinge, V(0, 0, -66), p => p.ShellCase(x, 46, 59, 123));
                shell.grip = V(x - 38, 14, 62) * .001f;
            }
            g.reloadStyle = ReloadStyle.Break;
            g.Strip(blued, 12, 9, (1, 61), (-18, 68), (-61, 60));
            g.Block(steel, 0, 62, -59, 19, 7, 18, -12);
            g.RearSight(35, 66);
            return g.Finish();
        }

        public static WeaponModel Carbine22()
        {
            var g = new Gun(591, 45, 84);
            g.FieldStock(-350, honey, S.PlankDark, polymer);
            g.Loft(honey, S.PlankDark, 8, (-27, 3, 39, 21), (12, -1, 42, 23), (153, 0, 42, 23), (236, 6, 43, 21), (340, 12, 43, 19), (354, 20, 41, 16));
            g.Shell(blued, 6, (-25, 31, 48, 15), (-13, 28, 64, 20), (115, 27, 64, 20), (144, 32, 59, 16));
            g.Guard(polymer, steel, 74, true);
            g.Port(18, 43, 20.5f, 76, 15, nickel);
            g.Slide(V(40, 52, 75), 46, p =>
            {
                p.Rod(steel, V(17, 52, 75), V(38, 52, 75), 5);
                p.Pin(75, 52, 1, 1, steel);
                p.Block(blued, 36, 52, 75, 7, 13, 13);
            });
            g.Pin(113, 20, 24, 4, blued);
            g.Box(V(0, 0, 115), V(0, -56, 115), V(0, -62, 0), V(0, -.4f, 115), V(31, 0, 48), p =>
            {
                p.Down(blued, steel, 4, (-22, 90, 139, 16), (-5, 89, 141, 17), (22, 92, 140, 17), (30, 94, 132, 15));
            }, p => p.Rounds(23, 92, 134, 5.5f, 4.5f));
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
            g.Inlay(ink, 24.8f, (5, 27), (11, 23), (79, 23), (84, 28), (84, 40), (80, 44), (9, 44), (5, 40));
            g.Plate(blued, -25.2f, (10, 28), (67, 28), (73, 40), (10, 40));
            var gate = g.Part(PartKind.Cover, V(25, 34, 72), p => p.Plate(blued, 25.2f, (10, 28), (67, 28), (73, 40), (10, 40)));
            gate.turn = 15;
            var round = g.Loose(PartKind.Round, V(12, 34, 44), V(26, 0, -42), p => p.Cartridge(12, 34, 14, 49, 69, 7.6f));
            round.grip = V(49, 8, -4) * .001f;
            g.reloadStyle = ReloadStyle.Shells;
            g.Pin(-16, 31, 25, 6, blued);
            g.Pin(91, 15, 25, 4, steel);
            g.Trigger(steel, 28);
            g.Strip(blued, 13, 8, (-43, 11), (-54, 62), (-68, 74), (-81, 76));
            var lever = g.Part(PartKind.Lever, V(0, 8, 68), p =>
            {
                p.Strip(blued, 12, 8, (71, 8), (66, -22), (56, -37), (31, -48), (-52, -64), (-79, -62), (-94, -51), (-99, -33), (-93, -19), (-80, -10), (-61, -4), (-38, 2));
                p.Strip(blued, 11, 6, (1, 6), (-3, -13), (3, -30), (22, -48));
            });
            lever.turn = -50;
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
