using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        public static WeaponModel Lmg()
        {
            var g = new Gun(860, 52, 137);
            g.Loft(olive, sand, 8, (-333, -37, 62, 26), (-293, -30, 68, 27), (-154, 17, 67, 22), (-71, 23, 63, 23));
            g.Shell(polymer, 9, (-356, -39, 58, 25), (-348, -43, 63, 28), (-328, -41, 63, 28));
            g.Shell(blued, 6, (-206, 8, 72, 25), (-180, 12, 72, 25));
            g.Grip(polymer, blued);
            g.Guard(polymer, steel, 73);
            g.Loft(blued, steel, 8, (-98, 17, 72, 28), (-69, 1, 90, 34), (219, 1, 90, 34), (271, 8, 72, 30));
            g.Shell(olive, 7, (-56, 76, 93, 32), (-29, 75, 105, 34), (162, 75, 105, 34), (197, 75, 96, 31));
            g.Rail(12, 169, 106, 8);
            g.Pin(189, 86, 38, 8, blued);
            g.Port(-35, 42, 34.5f, 110, 23);
            g.Down(olive, sand, 9, (-6, 78, 227, 53), (114, 78, 227, 53), (126, 88, 217, 46));
            g.Shell(polymer, 6, (74, -15, 12, 57), (230, -15, 12, 57));
            g.Inlay(S.PaintGreen, 53.5f, (98, -37), (205, -37), (205, -98), (98, -98));
            for (int i = 0; i < 2; i++) g.Block(S.Leather, 0, -68, 107 + i * 88, 109, 105, 16);
            g.Block(polymer, -45, 42, 130, 43, 21, 83);
            g.Beam(ink, V(-30, 69, 116), V(-70, 45, 116), 16, 11);
            g.Beam(ink, V(-70, 47, 116), V(-62, 3, 116), 17, 13);
            g.Beam(ink, V(-62, 4, 116), V(-41, -5, 116), 17, 13);
            for (int i = 0; i < 5; i++)
            {
                float x = -40 - i * 16 + Mathf.Max(0, i - 2) * 18;
                float y = 70 - i * 12 - Mathf.Max(0, i - 2) * 6;
                g.Band(S.DesertSandDark, y, 88, 144, 7, x, 8);
                g.Band(brass, y, 84, 92, 7.6f, x, 8);
                g.Band(ink, y, 109, 121, 8, x, 8);
                Cone(g.kit, V(x, y, 144), 6, 22, S.Rust, 6);
            }
            g.Shroud(olive, 254, 455, 5);
            g.Band(blued, 23, 439, 683, 13);
            g.Barrel(52, 448, 860, 19, 14, 8, steel);
            g.Shell(blued, 6, (650, 6, 71, 20), (681, 9, 71, 20));
            g.Band(polymer, 52, 794, 849, 21);
            g.Band(blued, 52, 798, 813, 23);
            g.Shell(blued, 5, (703, 33, 66, 16), (726, 32, 112, 15), (742, 30, 112, 14), (751, 34, 65, 13));
            g.Block(steel, 41, 89, 245, 14, 74, 16, 18);
            g.Block(polymer, 41, 121, 301, 24, 23, 113);
            g.Pin(233, 64, 49, 10, blued);
            g.Shell(blued, 5, (-67, 70, 114, 19), (-16, 78, 114, 19));
            return g.Irons(-42, 732, 107, 106);
        }

        public static WeaponModel Sniper50()
        {
            var g = new Gun(990, 62, 154, 265);
            g.Loft(olive, sand, 10, (-374, -38, 84, 31), (-346, -35, 91, 32), (-274, 2, 92, 32), (-104, 6, 89, 32));
            g.Shell(polymer, 9, (-405, -39, 79, 28), (-397, -45, 88, 33), (-373, -42, 87, 33));
            g.Shell(blued, 8, (-346, 75, 100, 28), (-303, 73, 113, 34), (-169, 73, 113, 34), (-150, 73, 98, 30));
            g.Block(blued, 0, -41, -351, 19, 50, 22);
            g.Block(polymer, 0, -68, -351, 39, 10, 35);
            g.Grip(polymer, olive);
            g.Guard(ink, steel, 79);
            g.Loft(blued, steel, 9, (-141, 4, 92, 34), (210, 5, 92, 34), (262, 19, 92, 34), (461, 20, 92, 34), (483, 24, 79, 30));
            g.Shell(olive, 6, (-86, 1, 39, 35), (185, -13, 39, 35), (255, 11, 39, 35));
            g.Down(polymer, blued, 6, (-17, 83, 197, 25), (105, 86, 202, 25), (111, 94, 196, 23));
            for (int i = 0; i < 3; i++) g.Block(blued, 0, -60, 107 + 32 * i, 53, 70, 11);
            g.Port(-43, 48, 34.5f, 173, 30, ink);
            g.Bolt(-25, 68, 34, 137);
            g.Rail(-76, 389, 94, 17);
            g.Optic(154, -121, 316, 95, 24, olive);
            for (int i = 0; i < 6; i++)
            {
                float z = 218 + 39 * i;
                g.Inlay(ink, 34.6f, (z, 46), (z + 19, 46), (z + 30, 77), (z + 11, 77));
            }
            g.Band(steel, 62, 471, 922, 20, 0, 12);
            g.Band(polymer, 62, 475, 518, 27);
            g.Pin(443, 35, 46, 13, polymer);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 39 * side;
                g.Rod(blued, V(x, 34, 443), V(x, 14, 716), 10);
                g.Rod(steel, V(x, 16, 707), V(x, 10, 794), 7);
                g.Block(ink, x, 10, 792, 28, 24, 20);
            }
            g.Shell(blued, 7, (872, 39, 85, 28), (896, 28, 96, 38), (969, 28, 96, 38), (985, 36, 88, 29));
            for (int i = 0; i < 2; i++)
            {
                float z = 902 + 34 * i;
                g.Inlay(ink, 38.4f, (z, 39), (z + 21, 39), (z + 30, 85), (z + 9, 85));
            }
            g.Barrel(62, 975, 990, 23, 22, 13, polymer);
            return g.Finish();
        }
    }
}
