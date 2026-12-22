using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        public static MeshKit OrbitalUplink()
        {
            var g = new Gun(0, 0, 0);
            g.kit.matrix *= Matrix4x4.TRS(V(0, 3, 0), Quaternion.identity, Vector3.one * 0.87f);
            const S plate = S.MetalPlate;
            const S graphite = S.MetalDark;
            const S glowing = S.Xp;
            g.Down(polymer, blued, 8, (-70, -24, 24, 23), (-58, -21, 21, 20), (18, -21, 23, 19), (76, -23, 26, 20), (92, -21, 24, 18));
            for (int i = 0; i < 5; i++) g.Block(ink, 0, 40 - i * 23, 1, 42, 9, 48);
            g.Down(graphite, plate, 6, (90, -28, 30, 25), (106, -31, 33, 28), (119, -28, 30, 25));
            g.Block(glowing, 0, -106, -31, 22, 5, 3);
            g.Block(S.Hazard, 0, 62, 1, 50, 7, 54);

            Matrix4x4 rest = g.kit.matrix;
            g.kit.matrix = rest * Matrix4x4.TRS(V(0, 121, 6), R(-17, 0, 0), Vector3.one);
            g.Down(graphite, plate, 11, (-62, -14, 15, 74), (-54, -20, 21, 83), (50, -20, 21, 83), (60, -15, 16, 76));
            for (int side = -1; side <= 1; side += 2)
            {
                for (int end = -1; end <= 1; end += 2) g.Shell(plate, 5, (-25, end * 45 - 14, end * 45 + 14, 0.1f), (-24.9f, end * 45 - 14, end * 45 + 14, 0.1f));
                g.Down(S.ClothOrange, S.Hazard, 4, (-34, -23, 24, 5.5f), (30, -23, 24, 5.5f));
                g.kit.matrix = rest * Matrix4x4.TRS(V(0, 121, 6), R(-17, 0, 0), Vector3.one) * Matrix4x4.Translate(V(side * 82, 0, 0));
                g.Down(plate, S.MetalLight, 6, (-60, -23, 25, 10), (-20, -25, 27, 12), (18, -25, 27, 12), (58, -23, 25, 10));
                for (int i = 0; i < 3; i++) g.Block(S.Hazard, side * 11.5f, 30 - i * 30, 1, 3, 13, 34, 0);
                g.kit.matrix = rest * Matrix4x4.TRS(V(0, 121, 6), R(-17, 0, 0), Vector3.one);
            }
            g.Block(ink, -14, 8, -21, 112, 88, 6);
            g.Block(S.ClothNavy, -14, 8, -24.5f, 102, 78, 2);
            Vector3 middle = V(-14, 8, -26.5f);
            for (int i = 0; i < 24; i++)
            {
                if (i % 6 == 0) continue;
                float a = i * Mathf.PI / 12;
                float b = (i + 1) * Mathf.PI / 12;
                g.Beam(glowing, middle + V(Mathf.Cos(a) * 28, Mathf.Sin(a) * 28, 0), middle + V(Mathf.Cos(b) * 28, Mathf.Sin(b) * 28, 0), 3.4f, 2.4f);
            }
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6;
                float b = (i + 1) * Mathf.PI / 6;
                g.Beam(glowing, middle + V(Mathf.Cos(a) * 13, Mathf.Sin(a) * 13, 0), middle + V(Mathf.Cos(b) * 13, Mathf.Sin(b) * 13, 0), 2.6f, 2.4f);
            }
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI / 2;
                g.Beam(S.Red, middle + V(Mathf.Cos(a) * 19, Mathf.Sin(a) * 19, -0.4f), middle + V(Mathf.Cos(a) * 36, Mathf.Sin(a) * 36, -0.4f), 4, 2.6f);
            }
            g.Block(S.Red, -14, 8, -27.4f, 6, 6, 2.4f);
            for (int i = 0; i < 3; i++) g.Block(glowing, -54 + i * 6, -23 + i * 1.5f, -26.4f, 3.6f, 5 + i * 3, 2);
            for (int i = 0; i < 3; i++) g.Block(i == 0 ? S.Hazard : glowing, 25, 40 - i * 6, -26.4f, 14 - i * 3, 2.6f, 2);
            g.Rod(S.Hazard, V(58, 20, -20), V(58, 20, -25), 18, 12);
            g.Rod(ink, V(58, 20, -24), V(58, 20, -27), 14.5f, 12);
            g.Rod(S.Red, V(58, 20, -26), V(58, 20, -35), 11.5f, 12);
            for (int i = 0; i < 3; i++)
            {
                g.Block(polymer, 58, -14 - i * 14, -22, 26, 10, 5);
                g.Block(i == 1 ? glowing : S.MetalLight, 52, -14 - i * 14, -25, 7, 5, 2);
            }
            g.Block(ink, 0, 0, 22, 120, 78, 5);
            for (int i = 0; i < 6; i++) g.Block(S.MetalLight, 0, 30 - i * 12, 25, 104, 5, 4);
            g.kit.matrix = rest;

            g.Rod(graphite, V(0, 176, 22), V(0, 200, 27), 17, 10);
            g.Rod(steel, V(0, 196, 26), V(0, 226, 33), 9, 8);
            g.Rod(plate, V(-19, 222, 33), V(19, 222, 33), 8, 8);
            g.kit.matrix = rest * Matrix4x4.TRS(V(0, 238, 40), R(-52, 0, 0), Vector3.one);
            g.Turn(0, 0, 14, (-14, 0, steel), (-14, 18, steel), (-3, 21, graphite), (-1, 24, plate), (6, 52, plate), (17, 78, plate), (24, 90, plate), (28, 91, S.Hazard), (29, 86, S.Hazard), (20, 76, S.White), (9, 50, S.Marble), (3, 24, S.White), (2, 0, S.White));
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2 / 3 + 0.5f;
                g.Beam(graphite, V(Mathf.Cos(a) * 80, Mathf.Sin(a) * 80, 24), V(Mathf.Cos(a) * 6, Mathf.Sin(a) * 6, 76), 4.4f, 4.4f);
            }
            g.Turn(0, 0, 8, (58, 0, S.Red), (58, 5, S.Red), (70, 11, S.ClothOrange), (84, 12, graphite), (92, 7, graphite), (92, 0, graphite));
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI * 2 / 7;
                g.Beam(S.MetalLight, V(Mathf.Cos(a) * 22, Mathf.Sin(a) * 22, -6), V(Mathf.Cos(a) * 80, Mathf.Sin(a) * 80, 12), 5, 6);
            }
            g.kit.matrix = rest;

            g.Rod(graphite, V(-68, 170, 20), V(-70, 194, 24), 8, 8);
            g.Rod(polymer, V(-70, 190, 24), V(-86, 336, 34), 3.6f, 6);
            g.Rod(S.Red, V(-86, 332, 34), V(-87, 344, 35), 5.5f, 6);
            Vector3[] cable = { V(44, 164, 32), V(52, 186, 46), V(46, 208, 54), V(26, 224, 48), V(8, 226, 40) };
            for (int i = 1; i < cable.Length; i++) g.Rod(i % 2 == 0 ? S.ClothOrange : ink, cable[i - 1], cable[i], 4.6f, 6);
            return g.Finish().kit;
        }
    }
}
