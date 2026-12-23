using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        sealed partial class Gun
        {
            public void Optic(float y, float start, float end, float foot, float radius, S trim)
            {
                scopeLens = V(0, y, end) * .001f;
                int from = kit.vertexCount;
                float a = start + 80;
                float b = end - 112;
                float mid = (a + b) * .5f;
                float bell = radius + 12;
                float eye = radius + 7;
                float clear = radius - 3;
                Turn(0, y, 10, (start, clear, ink), (start, eye - 2, polymer), (start + 5, eye, blued), (start + 16, eye, ink), (start + 16, eye + 1, trim), (start + 22, eye + 1, trim), (start + 22, eye, trim), (a - 31, eye, polymer), (a - 9, radius, blued), (b + 7, radius, polymer), (b + 47, bell, blued), (end - 13, bell, polymer), (end - 8, bell + 1, blued), (end, bell + 1, ink), (end, bell - 4, steel), (end - 9, bell - 4, ink), (end - 11, bell - 5, S.Denim), (b + 5, clear, ink), (a - 5, clear, ink), (start + 6, eye - 4, ink), (start, clear, S.Denim));
                foreach (float z in new[] { a + 12, b - 12 })
                {
                    Shell(blued, 4, (z - 20, foot, y - radius + 1, 16), (z + 20, foot, y - radius + 1, 16));
                    Turn(0, y, 10, (z - 10, radius - 1, steel), (z - 10, radius + 4, blued), (z + 10, radius + 4, blued), (z + 10, radius - 1, steel));
                    Pin(z, foot + 7, 18, 4, nickel);
                }
                Rod(blued, V(0, y + radius - 1, mid), V(0, y + radius + 14, mid), 14, 10);
                Rod(polymer, V(0, y + radius + 9, mid), V(0, y + radius + 17, mid), 16, 10);
                Rod(blued, V(radius - 2, y, mid), V(radius + 14, y, mid), 13, 10);
                Block(trim, 0, y + radius + 5, mid - 14, 3, 6, 2);
                sightRanges.Add(new Vector2Int(from, kit.vertexCount));
            }

            public void Bolt(float z, float y, float half, float travel)
            {
                var slide = new Gun(0, 0, 0);
                slide.Band(steel, y, z - 17, z + travel, 16);
                slide.Band(polymer, y, z - 23, z - 9, 18);
                if (half >= 25) slide.Inlay(steel, half + 1, (z - 3, y - 8), (z + travel, y - 8), (z + travel, y + 9), (z - 3, y + 9));
                slide.Rod(steel, V(0, y, z), V(half + 13, y - 4, z), 7);
                slide.Rod(S.MetalLight, V(half + 11, y - 3, z), V(half + 35, y - 29, z - 15), 6);
                var knob = V(half + 35, y - 29, z - 15);
                slide.kit.Blob(knob, V(15, 16, 15), 1, 0, 0, blued);
                slide.Rod(steel, knob + Vector3.right * 12, knob + Vector3.right * 16, 7);
                bolt = slide.Finish().kit;
                boltPivot = V(0, y, z) * .001f;
                boltTravel = travel * .001f;
            }
        }

        public static WeaponModel HuntingRifle()
        {
            var g = new Gun(780, 52, 119, 260);
            g.FieldStock(-417, walnut, honey, polymer, true);
            g.Loft(walnut, honey, 9, (-26, -3, 43, 23), (122, -3, 44, 25), (243, 3, 47, 24), (352, 11, 47, 22), (391, 23, 43, 18));
            g.Shell(S.Leather, 7, (350, 10, 48, 23), (369, 14, 47, 22), (393, 21, 44, 19));
            g.Guard(blued, brass, 77, true);
            g.Shell(blued, 4, (78, -6, 5, 19), (148, -7, 7, 19), (167, -1, 8, 18));
            g.Shell(S.Leather, 8, (-372, 16, 58, 27), (-344, 13, 64, 29), (-228, 20, 64, 27), (-197, 34, 53, 24));
            g.Pin(-337, 31, 30, 5, S.DesertSandDark);
            g.Band(ink, 52, -63, 180, 15, 0, 12);
            g.Shell(blued, 4, (8, 32, 49, 20), (119, 32, 49, 20));
            g.Band(polymer, 52, -72, -43, 20);
            g.Band(blued, 52, -45, 15, 24);
            g.Band(blued, 52, 107, 170, 24);
            g.Bolt(-29, 53, 20, 91);
            g.Barrel(52, 155, 780, 16, 11, 6, blued);
            g.Band(steel, 52, 177, 221, 17);
            g.Optic(119, -122, 250, 68, 18, brass);
            var round = g.Loose(PartKind.Round, V(0, 54, 58), V(34, 16, -6), p => p.Cartridge(0, 54, 28, 70, 94, 6.4f));
            round.grip = V(46, 29, 34) * .001f;
            g.reloadStyle = ReloadStyle.TopLoad;
            return g.Finish();
        }

        public static WeaponModel Sks()
        {
            var g = new Gun(650, 51, 109);
            g.FieldStock(-413, S.Rust, honey, blued);
            g.Loft(S.Rust, honey, 8, (-32, 1, 43, 22), (16, -2, 47, 26), (155, -3, 47, 26), (208, 0, 47, 26), (384, 7, 46, 23), (411, 14, 44, 21));
            g.Guard(blued, steel, 75, true);
            g.Down(blued, steel, 6, (-9, 78, 186, 20), (24, 79, 167, 20), (50, 89, 128, 19), (55, 96, 115, 16));
            g.Inlay(polymer, 20.4f, (88, -12), (146, -12), (115, -36), (98, -36));
            g.Loft(blued, steel, 8, (-57, 33, 51, 14), (-37, 27, 74, 22), (29, 27, 78, 22), (54, 31, 72, 21));
            g.Band(ink, 53, 24, 172, 16, 0, 12);
            g.Shell(blued, 4, (50, 30, 47, 21), (122, 30, 47, 21));
            var action = g.Slide(V(52, 60, 55), 62, p =>
            {
                p.Band(S.MetalLight, 53, 20, 122, 20, 0, 12);
                p.Rod(steel, V(13, 57, 60), V(46, 59, 55), 7);
                p.Band(blued, 59, 45, 64, 9, 43);
            });
            var strip = g.Loose(PartKind.Magazine, V(0, 62, 90), V(10, 62, -10), p =>
            {
                p.Block(steel, 0, 98, 60.5f, 13, 84, 3);
                p.Block(steel, -7, 98, 63, 2, 84, 6);
                p.Block(steel, 7, 98, 63, 2, 84, 6);
            });
            strip.grip = V(50, 114, 74) * .001f;
            var column = g.Loose(PartKind.Round, V(0, 62, 90), V(0, -82, 0), p =>
            {
                for (int i = 0; i < 10; i++) p.Cartridge(i % 2 * 5 - 2.5f, 62 + i * 7.8f, 63, 98, 118, 5.4f);
            });
            column.grip = V(14, 170, 84) * .001f;
            g.reloadStyle = ReloadStyle.TopLoad;
            g.Shell(blued, 5, (119, 32, 81, 21), (163, 34, 83, 22), (190, 33, 78, 19));
            g.Barrel(51, 163, 650, 15, 12, 6.5f, blued);
            g.Band(steel, 75, 171, 450, 11);
            g.Loft(walnut, S.Rust, 8, (191, 48, 78, 18), (213, 49, 85, 22), (355, 49, 85, 22), (383, 49, 79, 17));
            for (int i = 0; i < 5; i++)
            {
                float z = 222 + i * 28;
                g.Inlay(polymer, 22.5f, (z, 57), (z + 15, 57), (z + 20, 65), (z + 5, 65));
            }
            g.Shell(blued, 6, (382, 4, 83, 25), (401, 6, 83, 25));
            g.Shell(steel, 6, (438, 34, 85, 14), (452, 34, 85, 14), (478, 34, 58, 13));
            g.Shell(S.MetalLight, 4, (366, 11, 16, 4), (456, 8, 24, 7), (574, 8, 24, 7));
            g.Band(steel, 16, 529, 597, 10);
            g.Shell(blued, 5, (574, 6, 66, 14), (595, 7, 74, 15), (613, 35, 85, 15));
            g.Pin(585, 19, 16, 6, nickel);
            g.Band(steel, 51, 592, 629, 16);
            return g.Irons(143, 604, 76, 61);
        }

        public static WeaponModel Crossbow()
        {
            var g = new Gun(409, 72, 112);
            g.Loft(walnut, honey, 8, (-394, -52, 37, 24), (-354, -44, 42, 25), (-207, 1, 44, 22), (-125, 9, 48, 19), (-38, -1, 54, 24), (92, -1, 54, 24), (296, 9, 51, 19), (366, 26, 53, 18));
            g.Shell(polymer, 8, (-410, -54, 36, 23), (-389, -54, 40, 26));
            g.Strip(blued, 16, 13, (-366, -32), (-314, -41), (-182, -19), (-78, 21));
            g.Pin(-352, -27, 26, 6, brass);
            g.Grip(walnut, polymer);
            g.Guard(blued, brass);
            g.Shell(S.Rust, 8, (113, 0, 39, 23), (142, -18, 36, 26), (212, -20, 36, 26), (254, 15, 34, 21));
            g.Shell(steel, 4, (-62, 35, 63, 22), (357, 41, 63, 22));
            g.Shell(blued, 5, (-66, 41, 85, 19), (-21, 43, 87, 21), (32, 50, 79, 18));
            g.Pin(-7, 65, 23, 7, brass);
            g.Shell(blued, 6, (318, 11, 61, 47), (345, 9, 61, 56), (369, 22, 60, 46));
            var dart = g.Part(PartKind.Round, V(0, 72, 60), p =>
            {
                p.Band(S.PlankLight, 72, 26, 384, 5);
                Cone(p.kit, V(0, 72, 374), 11, 35, steel, 4);
                p.Shell(S.ClothRed, 1, (41, 73, 85, 2), (65, 73, 85, 2), (101, 73, 76, 2));
                for (int side = -1; side <= 1; side += 2) p.Block(S.Red, 8 * side, 72, 65, 10, 2, 47);
            });
            dart.grip = V(-14, 96, 96) * .001f;
            dart.travel = V(0, 38, -126) * .001f;
            var cord = g.Part(PartKind.Slide, V(0, 64, 276), p =>
            {
                for (int side = -1; side <= 1; side += 2) p.Beam(S.Paper, V(282 * side + 18 * side, 62, 276), V(0, 67, 35), 5, 5);
            });
            cord.grip = V(-6, 92, 268) * .001f;
            cord.travel = V(0, 0, -233) * .001f;
            g.reloadStyle = ReloadStyle.Bow;
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 282;
                g.Beam(blued, V(32 * side, 40, 341), V(100 * side, 40, 364), 43, 39);
                g.Beam(honey, V(86 * side, 41, 362), V(186 * side, 41, 348), 29, 31);
                g.Beam(walnut, V(178 * side, 41, 350), V(258 * side, 41, 299), 23, 25);
                g.Beam(blued, V(247 * side, 41, 304), V(x, 41, 288), 23, 26);
                g.Rod(polymer, V(x, 22, 288), V(x, 63, 288), 34, 12);
                g.Rod(S.DesertSandDark, V(x, 59, 288), V(x, 69, 288), 30, 12);
                g.Rod(blued, V(x, 67, 288), V(x, 72, 288), 20, 10);
                g.Rod(brass, V(x, 69, 288), V(x, 74, 288), 8);
                g.Beam(ink, V(x, 36, 302), V(-42 * side, 34, 324), 4, 5);
                g.Block(steel, side * 15, 71, 333, 9, 34, 21);
                g.Beam(blued, V(side * 37, 26, 348), V(side * 46, 13, 429), 12, 13);
            }
            g.Block(steel, 0, 86, 333, 37, 8, 22);
            g.Block(polymer, 0, 14, 427, 99, 14, 13);
            return g.Irons(-32, 333, 79, 85);
        }
    }
}
