using System.Collections.Generic;
using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public sealed class ModelPart
    {
        public PartKind kind;
        public MeshKit kit;
        public Vector3 pivot;
        public Vector3 grip;
        public Vector3 travel;
        public float turn;
        public bool loose;
        public List<Vector2Int> sightRanges = new List<Vector2Int>();
    }

    public class WeaponModel
    {
        public readonly MeshKit kit = new MeshKit();
        public readonly List<ModelPart> parts = new List<ModelPart>();
        public ReloadStyle reloadStyle;
        public MeshKit bolt;
        public Vector3 boltPivot;
        public float boltTravel;
        public Vector3 muzzle;
        public float sightHeight;
        public float sightDistance = 0.22f;
        public Vector3 scopeLens;
        public readonly List<Vector2Int> sightRanges = new List<Vector2Int>();
    }

    public static partial class WeaponModels
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Quaternion R(float x, float y, float z) => Quaternion.Euler(x, y, z);

        static void Tube(MeshKit kit, Vector3 start, float radius, float length, Swatch swatch, int sides = 8)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(start, Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(Vector3.zero, radius, radius, length, sides, swatch);
            kit.matrix = previous;
        }

        static void Cone(MeshKit kit, Vector3 start, float radius, float length, Swatch swatch, int sides = 8)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(start, Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(Vector3.zero, radius, 0f, length, sides, swatch);
            kit.matrix = previous;
        }

        static void Bar(MeshKit kit, Vector3 from, Vector3 to, Vector2 thickness, Swatch swatch)
        {
            Vector3 axis = to - from;
            float length = axis.magnitude;
            if (length < 0.0001f) return;
            Vector3 up = Mathf.Abs(Vector3.Dot(axis / length, Vector3.up)) > 0.98f ? Vector3.forward : Vector3.up;
            kit.Box((from + to) * 0.5f, Quaternion.LookRotation(axis / length, up), new Vector3(thickness.x, thickness.y, length), swatch);
        }

        static void Blade(Gun g, params (float y, float back, float edge, float half)[] slices)
        {
            Vector3[] previous = null;
            foreach (var (y, back, edge, half) in slices)
            {
                float width = edge - back;
                var ring = new Vector3[8];
                for (int s = 0; s < 2; s++)
                {
                    float x = s == 0 ? half : -half;
                    int i = s * 7;
                    int d = s == 0 ? 1 : -1;
                    ring[i] = V(x * .65f, y, back);
                    ring[i + d] = V(x, y, back + width * .15f);
                    ring[i + 2 * d] = V(x, y, edge - width * .33f);
                    ring[i + 3 * d] = V(x * .15f, y, edge);
                }
                if (previous == null)
                {
                    for (int i = 2; i < 8; i++) g.kit.TriangleFacing(ring[0], ring[i - 1], ring[i], Vector3.down, steel);
                }
                else
                {
                    for (int i = 0; i < 8; i++)
                    {
                        int j = (i + 1) % 8;
                        var normal = Vector3.Cross(Vector3.up, ring[j] - ring[i]);
                        var color = i == 7 ? blued : i == 0 || i == 6 ? steel : i == 1 || i == 5 ? nickel : i == 3 ? S.White : S.SnowShadow;
                        g.kit.QuadFacing(previous[i], previous[j], ring[j], ring[i], normal, color);
                    }
                }
                previous = ring;
            }
            for (int i = 2; i < 8; i++) g.kit.TriangleFacing(previous[0], previous[i - 1], previous[i], Vector3.up, S.MetalLight);
        }

        static void Binding(Gun g, float y, float z, float radius, float height, S color, float angle = 0)
        {
            var matrix = g.kit.matrix;
            g.kit.matrix *= Matrix4x4.TRS(V(0, y, z), R(0, 0, angle) * R(-90, 0, 0), V(1, 1.08f, 1));
            g.Turn(0, 0, 8, (-height / 2, radius - 6, color), (1 - height / 2, radius, color), (height / 2 - 1, radius, color), (height / 2, radius - 6, color));
            g.kit.matrix = matrix;
        }

        public static MeshKit Knife()
        {
            var g = new Gun(0, 0, 0);
            g.Down(polymer, blued, 6, (-55, -14, 15, 12), (-35, -15, 14, 13), (23, -15, 15, 13), (52, -15, 16, 13));
            for (int i = 0; i < 6; i++) Binding(g, i * 16 - 41, 0, 18, 13, i % 5 == 0 ? walnut : S.Leather, -5);
            g.Down(blued, steel, 6, (49, -20, 19, 16), (57, -21, 21, 17), (64, -18, 18, 14));
            g.Down(blued, nickel, 4, (-65, -29, 36, 9), (-56, -27, 32, 12), (-51, -18, 20, 15));
            g.Pin(27, 60, 11, 3, brass);
            Blade(g, (64, -19, 15, 4), (80, -19, 15, 4), (85, -19, 21, 4), (152, -19, 21, 4), (173, -17, 18, 4), (198, -7, 10, 2.6f), (224, -6, -5, .6f));
            g.Inlay(blued, 4.3f, (-10, 89), (-5, 94), (-5, 150), (-10, 165));
            return g.Finish().kit;
        }

        public static MeshKit ObsidianDagger()
        {
            var g = new Gun(0, 0, 0);
            g.Down(S.BarkDark, walnut, 7, (-62, -15, 15, 12), (-44, -17, 16, 14), (-8, -15, 14, 13), (30, -16, 16, 14), (52, -19, 19, 15), (62, -15, 15, 11));
            for (int i = 0; i < 8; i++) Binding(g, i * 12 - 38, 0, 18.5f, 11, i % 4 == 1 ? S.ClothRed : S.Leather, i % 2 == 0 ? 6 : -6);
            g.Pin(0, -58, 10, 7, brass);
            Binding(g, 58, 0, 20, 14, S.Leather, 0);
            var random = new System.Random(23);
            float Roll(float from, float to) => from + (float)random.NextDouble() * (to - from);
            const int rows = 9;
            const float foot = 60f;
            const float reach = 172f;
            float Wide(float t) => Mathf.Lerp(15f, 25f, Mathf.Sin(Mathf.Clamp01(t * 2.6f) * Mathf.PI * 0.5f)) * Mathf.Pow(Mathf.Max(0f, 1f - t * t * t), 0.75f);
            for (int s = -1; s <= 1; s += 2)
            {
                var ridge = new Vector3[rows + 1];
                for (int i = 0; i <= rows; i++)
                {
                    float t = i / (float)rows;
                    ridge[i] = V(s * Mathf.Lerp(8f, 0.8f, t * t), foot + reach * t, i == rows ? 0f : (i % 2 == 0 ? 3.4f : -3.2f) * (1f - t));
                }
                for (int e = -1; e <= 1; e += 2)
                {
                    var rim = new Vector3[rows + 1];
                    for (int i = 0; i <= rows; i++)
                    {
                        float t = Mathf.Clamp01((i + (i == 0 || i == rows ? 0f : e > 0 ? 0.35f : -0.25f)) / rows);
                        rim[i] = V(0f, foot + reach * t, e * (Wide(t) - (i % 2 == 0 ? 2.6f : 0f) * (1f - t)));
                    }
                    for (int i = 0; i < rows; i++)
                    {
                        Vector3 way = V(s, 0f, e * 0.2f);
                        Vector3 chip = Vector3.Lerp(rim[i], rim[i + 1], 0.5f) + (Vector3.Lerp(ridge[i], ridge[i + 1], 0.5f) - Vector3.Lerp(rim[i], rim[i + 1], 0.5f)) * Roll(0.34f, 0.5f) + V(s * 1.1f, 0f, 0f);
                        g.kit.TriangleFacing(ridge[i], ridge[i + 1], chip, way, i % 4 == 1 ? S.RoofSlateDark : S.ClothBlack);
                        g.kit.TriangleFacing(ridge[i], rim[i], chip, way, (i + e + s) % 3 == 0 ? S.SteelGrayDark : S.BasaltDark);
                        g.kit.TriangleFacing(ridge[i + 1], rim[i + 1], chip, way, S.ClothBlack);
                        g.kit.TriangleFacing(rim[i], rim[i + 1], chip, way, i % 3 == 0 ? S.SteelGrayLight : S.SteelGrayDark);
                    }
                }
            }
            return g.Finish().kit;
        }

        public static MeshKit ObsidianBolts()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 3; i++)
            {
                float x = -0.018f + i * 0.018f;
                float lift = i == 1 ? 0.016f : 0.007f;
                kit.Box(V(x, lift, 0f), V(0.007f, 0.007f, 0.2f), Swatch.BarkDark);
                Cone(kit, V(x, lift, 0.088f), 0.0115f, 0.05f, i == 1 ? Swatch.SlateRock : Swatch.BasaltDark, 4);
                kit.Box(V(x, lift, 0.088f), V(0.011f, 0.011f, 0.014f), Swatch.Leather);
                kit.Box(V(x, lift + 0.007f, -0.085f), V(0.002f, 0.013f, 0.034f), Swatch.ClothRed);
                kit.Box(V(x + 0.006f, lift, -0.085f), V(0.012f, 0.002f, 0.034f), Swatch.ClothBlack);
            }
            kit.Box(V(0f, 0.009f, 0f), V(0.056f, 0.02f, 0.012f), Swatch.Leather);
            return kit;
        }

        public static MeshKit Machete()
        {
            var g = new Gun(0, 0, 0);
            g.Down(walnut, S.Leather, 7, (-67, -20, 24, 16), (-49, -21, 16, 17), (-20, -22, 20, 17), (31, -19, 18, 17), (55, -16, 27, 17), (66, -14, 30, 12));
            foreach (int y in new[] { -47, -6, 41 })
            {
                g.Pin(1, y, 18, 6, polymer);
                g.Pin(1, y, 19, 4, brass);
            }
            g.Down(blued, steel, 5, (-74, -24, 40, 11), (-66, -23, 34, 17), (-58, -20, 23, 18));
            Binding(g, 53, 4, 20, 9, S.Red);
            Blade(g, (72, -19, 24, 5), (102, -18, 24, 5), (116, -18, 32, 5), (254, -21, 31, 5), (374, -28, 38, 5), (430, -33, 44, 5), (456, -35, 39, 4), (475, -34, 19, 3), (493, -32, -30, 1));
            g.Inlay(steel, 5.2f, (-10, 116), (-4, 125), (-7, 330), (-15, 392));
            return g.Finish().kit;
        }

        static Gun Haft(bool stone, bool pick)
        {
            var g = new Gun(0, 0, 0);
            g.Down(stone ? S.BarkLight : honey, stone ? S.BarkDark : S.PlankDark, 9, (-429, -19, 19, 15), (-311, -21, 21, 18), (-238, -22, 17, 16), (-120, -17, 22, 16), (45, -21, 18, 16), (127, -27, 12, 17), (163, -34, 13, 20), (176, -32, 11, 18));
            Binding(g, 46, 0, 21, 13, stone ? sand : pick ? S.ClothBlue : S.ClothOrange);
            for (int i = 0; i < 6; i++) Binding(g, 27 - 22 * i, -i, 21, 22, i % 3 == 0 ? walnut : S.Leather, -8);
            Binding(g, -101, -6, 21, 11, stone ? sand : polymer);
            if (stone) return g;
            g.Pin(-10, -151, 21, 7, walnut);
            g.Pin(-10, -151, 22, 4, brass);
            g.Down(polymer, steel, 7, (-358, -25, 25, 23), (-308, -25, 25, 22), (-294, -22, 21, 19));
            Binding(g, 298, 0, 24, 10, pick ? S.ClothBlue : S.ClothOrange);
            g.Block(blued, 0, 429, 0, 6, 4, 31);
            return g;
        }

        public static MeshKit Axe()
        {
            var g = Haft(false, false);
            g.Loft(blued, steel, 8, (-52, 360, 414, 19), (-46, 355, 420, 23), (-30, 351, 419, 22), (-20, 336, 424, 27), (21, 336, 424, 27), (39, 348, 418, 20), (67, 340, 420, 15), (94, 307, 435, 10));
            g.Shell(nickel, 3, (94, 307, 435, 10), (115, 306, 441, 6));
            g.Shell(S.SnowShadow, 1, (115, 306, 441, 6), (124, 317, 433, 3), (130, 347, 409, 1.3f), (132, 368, 388, .8f));
            g.Inlay(steel, 27.5f, (-16, 353), (16, 353), (13, 410), (-13, 410));
            g.Pin(0, 381, 29, 8, blued);
            return g.Finish().kit;
        }

        public static MeshKit Pickaxe()
        {
            var g = Haft(false, true);
            g.Loft(blued, steel, 7, (-177, 345, 362, 24), (-124, 366, 389, 17), (-63, 379, 409, 16), (0, 375, 420, 21), (80, 375, 407, 16), (151, 357, 384, 13), (198, 339, 360, 10));
            g.Shell(nickel, 4, (198, 339, 360, 10), (223, 327, 340, 7), (249, 311, 313, 1));
            g.Loft(steel, S.MetalLight, 4, (-205, 340, 343, 30), (-177, 345, 362, 24));
            g.Loft(steel, nickel, 8, (-43, 371, 418, 22), (-29, 362, 425, 29), (29, 362, 425, 29), (43, 371, 418, 22));
            g.Pin(0, 393, 30, 11, blued);
            g.Pin(0, 393, 31, 6, nickel);
            return g.Finish().kit;
        }

        static MeshKit StoneTool(bool pick)
        {
            var g = Haft(true, pick);
            (int z, int low, int high, int width)[] sections = pick
                ? new[] { (-183, 336, 345, 6), (-150, 348, 379, 19), (-102, 365, 400, 18), (-57, 367, 420, 24), (4, 354, 428, 34), (69, 361, 414, 23), (121, 355, 397, 21), (171, 330, 362, 14), (218, 311, 315, 2) }
                : new[] { (-68, 369, 402, 10), (-42, 349, 414, 23), (-14, 344, 428, 31), (34, 338, 422, 34), (68, 327, 430, 27), (95, 302, 436, 16), (117, 320, 424, 6), (131, 354, 391, 2) };
            var rings = new Vector3[sections.Length][];
            for (int n = 0; n < rings.Length; n++)
            {
                var (z, low, high, w) = sections[n];
                float mid = Mathf.Lerp(low, high, n % 2 == 0 ? .62f : .39f);
                rings[n] = new[] { V(-w * .52f, low, z), V(w * .44f, low + 1, z), V(w, mid, z), V(w * .37f, high, z), V(-w * .49f, high - 2, z), V(-w, mid, z) };
            }
            for (int n = 1; n < rings.Length; n++)
            {
                var last = rings[n - 1];
                var ring = rings[n];
                for (int j = 0; j < 6; j++)
                {
                    int k = (j + 1) % 6;
                    var normal = Vector3.Cross(ring[k] - ring[j], Vector3.forward);
                    g.kit.TriangleFacing(last[j], last[k], ring[j], normal, (j + n) % 3 == 0 ? S.RockLight : S.SlateRock);
                    g.kit.TriangleFacing(last[k], ring[k], ring[j], normal, j == 0 || (j + n) % 4 == 0 ? S.SlateDark : S.RockMid);
                }
            }
            for (int j = 2; j < 6; j++)
            {
                g.kit.TriangleFacing(rings[0][0], rings[0][j - 1], rings[0][j], Vector3.back, S.RockLight);
                g.kit.TriangleFacing(rings[^1][0], rings[^1][j - 1], rings[^1][j], Vector3.forward, S.RockLight);
            }
            for (int i = 0; i < 2; i++) Binding(g, 308 + 16 * i, 0, 24, 17, i == 1 ? S.PlankDark : sand, 5);
            Vector3 Skin(int j, float z, float lift)
            {
                int n = 0;
                while (n < sections.Length - 2 && z > sections[n + 1].z) n++;
                float f = Mathf.InverseLerp(sections[n].z, sections[n + 1].z, z);
                var point = Vector3.Lerp(rings[n][j], rings[n + 1][j], f);
                float center = Mathf.Lerp(sections[n].low + sections[n].high, sections[n + 1].low + sections[n + 1].high, f) * .5f;
                var away = V(point.x, point.y - center, 0).normalized;
                return point + away * lift;
            }
            float[] rise = { 0, 0, .5f, 1, 1, .5f };
            for (int strand = 0; strand < 6; strand++)
            {
                int cross = strand % 2 == 0 ? 1 : -1;
                float shift = (strand / 2 - 1) * 9.5f;
                float lift = cross > 0 ? 2.2f : 5.4f;
                S rope = strand / 2 == 1 ? S.PlankDark : sand;
                for (int j = 0; j < 6; j++)
                {
                    int k = (j + 1) % 6;
                    var from = Skin(j, shift + cross * Mathf.Lerp(-23, 23, rise[j]), lift);
                    var to = Skin(k, shift + cross * Mathf.Lerp(-23, 23, rise[k]), lift);
                    var along = (to - from).normalized * 2.4f;
                    g.Rod(rope, from - along, to + along, 3.4f, 5);
                }
            }
            return g.Finish().kit;
        }

        public static MeshKit StoneAxe() => StoneTool(false);

        public static MeshKit StonePickaxe() => StoneTool(true);

        public static MeshKit Hammer()
        {
            var g = new Gun(0, 0, 0);
            g.Down(walnut, honey, 7, (-242, -15, 19, 13), (-174, -17, 18, 15), (-90, -13, 16, 13), (-49, -15, 16, 15), (74, -17, 17, 15));
            g.Down(polymer, blued, 9, (-62, -19, 20, 18), (-40, -17, 19, 17), (55, -19, 18, 17), (78, -24, 21, 20), (86, -22, 19, 18));
            Binding(g, 60, 0, 20, 11, S.MechaYellow);
            Binding(g, -63, -1, 21, 9, S.MechaYellow);
            for (int i = 0; i < 5; i++) Binding(g, i * 20 - 42, 0, 19, 7, blued, 11);
            g.Loft(steel, nickel, 6, (-47, 216, 240, 19), (-25, 203, 245, 21), (-15, 194, 245, 22), (22, 194, 245, 22), (37, 206, 236, 15));
            g.Turn(0, 221, 10, (32, 14, steel), (52, 14, blued), (62, 23, steel), (76, 23, nickel), (80, 20, S.MetalLight), (80, 0, nickel));
            for (int s = -1; s <= 1; s += 2)
            {
                var matrix = g.kit.matrix;
                g.kit.matrix *= Matrix4x4.TRS(V(s * 8, 0, -35), R(0, -s * 4, 0), Vector3.one);
                g.Loft(steel, nickel, 3, (-64, 179, 183, 6), (-49, 196, 206, 7), (-28, 211, 226, 8), (-9, 218, 240, 9), (2, 215, 240, 10));
                g.kit.matrix = matrix;
            }
            g.Pin(0, 221, 23, 9, blued);
            return g.Finish().kit;
        }

        public static MeshKit Bat()
        {
            var g = new Gun(0, 0, 0);
            g.kit.matrix *= Matrix4x4.Rotate(R(-90, 0, 0));
            g.Turn(0, 0, 12, (-115, 0, walnut), (-115, 23, walnut), (-110, 29, honey), (-97, 29, walnut), (-89, 18, honey), (146, 19, honey), (230, 22, honey), (355, 33, honey), (435, 37, honey), (581, 39, honey), (606, 36, honey), (616, 25, S.PlankLight), (616, 20, honey), (610, 17, walnut), (610, 0, S.PlankDark));
            g.Turn(0, 0, 12, (320, 29, walnut), (321, 31, S.Red), (346, 34, S.Red), (352, 34, S.ClothWhite), (357, 34, walnut), (357, 31, walnut));
            for (int i = 0; i < 8; i++)
            {
                g.kit.matrix *= Matrix4x4.Rotate(R(0, 0, 45));
                int z = 406 + i * 41 % 138;
                float r = 36 + (z - 406) * .014f;
                g.kit.TriangleFacing(V(-6, r, z), V(3, r, z + 8), V(6, r + .7f, z + 54), Vector3.up, i % 2 == 0 ? S.PlankLight : walnut);
            }
            g.kit.matrix = Matrix4x4.Scale(Vector3.one * .001f);
            for (int i = 0; i < 11; i++) Binding(g, -78 + i * 21, 0, 21, 23, i % 4 == 0 ? S.ClothGray : S.ClothWhite, 10);
            Binding(g, 147, 0, 22, 14, polymer);
            return g.Finish().kit;
        }

        public static MeshKit Grenade()
        {
            var kit = new MeshKit();
            kit.Prism(V(0f, -0.042f, 0f), 0.026f, 0.034f, 0.02f, 8, Swatch.ClothOlive);
            kit.Prism(V(0f, -0.022f, 0f), 0.034f, 0.034f, 0.044f, 8, Swatch.ClothOlive);
            kit.Prism(V(0f, 0.022f, 0f), 0.034f, 0.018f, 0.02f, 8, Swatch.ClothOlive);
            kit.Prism(V(0f, -0.002f, 0f), 0.0355f, 0.0355f, 0.006f, 8, Swatch.ClothGreen);
            kit.Box(V(0f, 0.05f, 0f), V(0.024f, 0.02f, 0.024f), Swatch.MetalDark);
            Bar(kit, V(0.013f, 0.056f, 0f), V(0.036f, -0.018f, 0f), new Vector2(0.014f, 0.005f), Swatch.MetalLight);
            kit.Box(V(-0.019f, 0.054f, 0f), V(0.005f, 0.022f, 0.022f), Swatch.Gold);
            kit.Prism(V(0,.017f,0), .036f,.036f,.006f,8,Swatch.ClothYellow);
            return kit;
        }

        public static MeshKit C4()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.025f, 0f), V(0.16f, 0.05f, 0.1f), Swatch.Paper);
            kit.Box(V(0.045f, 0.025f, 0f), V(0.02f, 0.053f, 0.103f), Swatch.ClothOlive);
            kit.Box(V(-0.045f, 0.025f, 0f), V(0.02f, 0.053f, 0.103f), Swatch.ClothOlive);
            kit.Box(V(0f, 0.059f, 0f), V(0.052f, 0.018f, 0.042f), Swatch.Black);
            kit.Box(V(0.032f, 0.062f, 0.016f), V(0.044f, 0.005f, 0.005f), Swatch.Red);
            kit.Box(V(0.032f, 0.062f, -0.016f), V(0.044f, 0.005f, 0.005f), Swatch.ClothBlue);
            kit.Box(V(-0.012f, 0.07f, 0f), V(0.009f, 0.006f, 0.009f), Swatch.Red);
            kit.Box(V(0.012f, 0.0685f, 0f), V(0.014f, 0.003f, 0.02f), Swatch.Neon);
            for (int i = -1; i <= 1; i++) kit.Box(V(i*.012f,.067f,.019f), V(.007f,.007f,.008f), Swatch.Red);
            return kit;
        }

        public static MeshKit Molotov()
        {
            var kit = new MeshKit();
            kit.Prism(V(0f, -0.08f, 0f), 0.034f, 0.036f, 0.12f, 8, Swatch.LeafDark);
            kit.Prism(V(0f, 0.04f, 0f), 0.036f, 0.014f, 0.03f, 8, Swatch.LeafDark);
            kit.Prism(V(0f, 0.07f, 0f), 0.013f, 0.013f, 0.05f, 6, Swatch.LeafDark);
            kit.Box(V(0f, -0.02f, 0.034f), V(0.044f, 0.05f, 0.006f), Swatch.Paper);
            kit.Box(V(0f, 0.13f, 0f), V(0.028f, 0.04f, 0.028f), Swatch.ClothKhaki);
            Bar(kit, V(0f, 0.13f, 0.01f), V(0.02f, 0.09f, 0.03f), new Vector2(0.022f, 0.006f), Swatch.ClothKhaki);
            kit.Box(V(0f, 0.155f, 0f), V(0.02f, 0.014f, 0.02f), Swatch.Fire);
            kit.Prism(V(0,-.054f,0), .037f,.038f,.053f,8,Swatch.ClothKhaki);
            kit.Prism(V(0,-.023f,0), .038f,.039f,.012f,8,Swatch.Red);
            return kit;
        }

        public static MeshKit AmmoBox(Swatch box, Swatch bullet, Swatch tip, float bulletLength)
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.022f, 0f), V(0.09f, 0.044f, 0.065f), box);
            kit.Box(V(0f, 0.045f, 0.028f), V(0.092f, 0.004f, 0.012f), Swatch.Paper);
            for (int row = 0; row < 2; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    var position = V(-0.03f + column * 0.02f, 0.044f, -0.012f + row * 0.02f);
                    kit.Prism(position, 0.007f, 0.007f, bulletLength, 6, bullet);
                    kit.Prism(position + Vector3.up * bulletLength, 0.007f, 0.002f, bulletLength * 0.5f, 6, tip);
                }
            }
            return kit;
        }

        public static MeshKit AmmoCan()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.04f, 0f), V(0.12f, 0.08f, 0.06f), Swatch.ClothOlive);
            kit.Box(V(0f, 0.083f, 0f), V(0.124f, 0.008f, 0.064f), Swatch.MetalDark);
            kit.Box(V(0f, 0.092f, 0f), V(0.05f, 0.008f, 0.01f), Swatch.MetalDark);
            kit.Box(V(0f, 0.045f, 0.031f), V(0.1f, 0.016f, 0.002f), Swatch.Hazard);
            kit.Box(V(-0.035f, 0.06f, 0.0315f), V(0.03f, 0.014f, 0.002f), Swatch.Paper);
            return kit;
        }

        public static MeshKit Shells()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 4; i++)
            {
                Vector3 start = V(-0.039f + i * 0.026f, 0.012f, -0.035f);
                Tube(kit, start, 0.012f, 0.012f, Swatch.Gold);
                Tube(kit, start + Vector3.forward * 0.012f, 0.0115f, 0.058f, Swatch.Red);
            }
            return kit;
        }

        public static MeshKit Bolts()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 3; i++)
            {
                float x = -0.016f + i * 0.016f;
                float lift = i == 1 ? 0.014f : 0.006f;
                kit.Box(V(x, lift, 0f), V(0.007f, 0.007f, 0.2f), Swatch.WoodLight);
                Cone(kit, V(x, lift, 0.1f), 0.007f, 0.026f, Swatch.MetalDark, 4);
                kit.Box(V(x, lift + 0.007f, -0.085f), V(0.002f, 0.012f, 0.03f), Swatch.Red);
            }
            kit.Box(V(0f, 0.008f, 0f), V(0.05f, 0.018f, 0.012f), Swatch.Leather);
            return kit;
        }

        public static MeshKit StuckBolt()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0f, -0.215f), V(0.014f, 0.014f, 0.37f), Swatch.PlankLight);
            Cone(kit, V(0f, 0f, -0.035f), 0.014f, 0.045f, Swatch.MetalDark, 4);
            kit.Box(V(0f, 0f, -0.406f), V(0.018f, 0.018f, 0.022f), Swatch.MetalDark);
            kit.Box(V(0f, 0.018f, -0.35f), V(0.004f, 0.026f, 0.075f), Swatch.ClothRed);
            kit.Box(V(0.018f, 0f, -0.35f), V(0.026f, 0.004f, 0.075f), Swatch.Red);
            kit.Box(V(-0.018f, 0f, -0.35f), V(0.026f, 0.004f, 0.075f), Swatch.Red);
            return kit;
        }

        public static MeshKit ModChip(Rarity rarity, string id)
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.006f, 0f), V(0.1f, 0.012f, 0.1f), BoardColor(rarity));
            for (int i = 0; i < 5; i++) kit.Box(V(-0.032f + i * 0.016f, 0.0125f, -0.046f), V(0.009f, 0.002f, 0.008f), Swatch.Gold);
            kit.Box(V(0.044f, 0.0125f, 0.044f), V(0.006f, 0.002f, 0.006f), Swatch.Gold);
            kit.Box(V(0f, 0.016f, 0.006f), V(0.074f, 0.008f, 0.074f), Swatch.Black);
            Symbol(kit, id);
            return kit;
        }

        static Swatch BoardColor(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return Swatch.ClothGreen;
                case Rarity.Rare: return Swatch.ClothBlue;
                case Rarity.Epic: return Swatch.LichPurple;
                case Rarity.Legendary: return Swatch.Gold;
                case Rarity.Relic: return Swatch.Red;
                default: return Swatch.MetalLight;
            }
        }

        static void Flame(MeshKit kit, float size, float bottom, float top, Swatch swatch)
        {
            var outline = new[] { new Vector2(0f, -0.031f), new Vector2(0.018f, -0.026f), new Vector2(0.027f, -0.01f), new Vector2(0.023f, 0.012f), new Vector2(0.014f, 0.002f), new Vector2(0.009f, 0.022f), new Vector2(-0.004f, 0.038f), new Vector2(-0.007f, 0.018f), new Vector2(-0.017f, 0.006f), new Vector2(-0.02f, 0.016f), new Vector2(-0.027f, -0.009f), new Vector2(-0.018f, -0.026f) };
            var middle = new Vector2(0f, -0.018f);
            Vector3 Lift(Vector2 point, float height) => V(middle.x + (point.x - middle.x) * size, height, middle.y + (point.y - middle.y) * size);
            for (int i = 0; i < outline.Length; i++)
            {
                Vector2 a = outline[i];
                Vector2 b = outline[(i + 1) % outline.Length];
                kit.TriangleFacing(Lift(middle, top), Lift(a, top), Lift(b, top), Vector3.up, swatch);
                kit.QuadAround(Lift(a, bottom), Lift(b, bottom), Lift(b, top), Lift(a, top), Lift(middle, bottom), swatch);
            }
        }

        static void Symbol(MeshKit kit, string id)
        {
            const float y = 0.026f;
            var thin = new Vector2(0.008f, 0.008f);
            switch (id)
            {
                case "mod_balas_magneticas":
                    kit.Box(V(-0.018f, y, 0.004f), V(0.012f, 0.012f, 0.04f), Swatch.Red);
                    kit.Box(V(0.018f, y, 0.004f), V(0.012f, 0.012f, 0.04f), Swatch.Red);
                    kit.Box(V(0f, y, -0.02f), V(0.048f, 0.012f, 0.012f), Swatch.Red);
                    kit.Box(V(-0.018f, y, 0.028f), V(0.0125f, 0.0125f, 0.009f), Swatch.White);
                    kit.Box(V(0.018f, y, 0.028f), V(0.0125f, 0.0125f, 0.009f), Swatch.White);
                    break;
                case "mod_ricochete":
                    Bar(kit, V(-0.03f, y, -0.02f), V(-0.006f, y, 0.02f), thin, Swatch.Gold);
                    Bar(kit, V(-0.006f, y, 0.02f), V(0.014f, y, -0.014f), thin, Swatch.Gold);
                    Bar(kit, V(0.014f, y, -0.014f), V(0.03f, y, 0.02f), thin, Swatch.Gold);
                    kit.Box(V(0.03f, y, 0.024f), R(0f, 45f, 0f), V(0.015f, 0.008f, 0.015f), Swatch.Gold);
                    break;
                case "mod_perfurante":
                    Bar(kit, V(0f, y, -0.032f), V(0f, y, 0.022f), thin, Swatch.MetalLight);
                    kit.Box(V(0f, y, 0.026f), R(0f, 45f, 0f), V(0.02f, 0.008f, 0.02f), Swatch.MetalLight);
                    kit.Box(V(-0.017f, y, 0f), V(0.006f, 0.012f, 0.026f), Swatch.Red);
                    kit.Box(V(0.017f, y, 0f), V(0.006f, 0.012f, 0.026f), Swatch.Red);
                    break;
                case "mod_bala_explosiva":
                    kit.Blob(V(0f, 0.036f, 0.004f), V(0.019f, 0.019f, 0.019f), 1, 0f, 11, Swatch.Black);
                    Bar(kit, V(0.008f, 0.052f, 0.01f), V(0.016f, 0.062f, 0.016f), new Vector2(0.004f, 0.004f), Swatch.Dirt);
                    kit.Box(V(0.017f, 0.065f, 0.017f), V(0.009f, 0.009f, 0.009f), Swatch.Fire);
                    break;
                case "mod_chumbo_grosso":
                    kit.Blob(V(-0.014f, 0.03f, -0.008f), V(0.011f, 0.011f, 0.011f), 1, 0f, 3, Swatch.MetalDark);
                    kit.Blob(V(0.014f, 0.03f, -0.008f), V(0.011f, 0.011f, 0.011f), 1, 0f, 4, Swatch.MetalDark);
                    kit.Blob(V(0f, 0.03f, 0.016f), V(0.011f, 0.011f, 0.011f), 1, 0f, 5, Swatch.MetalDark);
                    break;
                case "mod_bumerangue":
                    Bar(kit, V(-0.028f, y, -0.012f), V(0f, y, 0.022f), new Vector2(0.012f, 0.008f), Swatch.WoodLight);
                    Bar(kit, V(0f, y, 0.022f), V(0.028f, y, -0.012f), new Vector2(0.012f, 0.008f), Swatch.WoodLight);
                    kit.Box(V(-0.028f, y, -0.012f), V(0.012f, 0.009f, 0.012f), Swatch.ClothRed);
                    kit.Box(V(0.028f, y, -0.012f), V(0.012f, 0.009f, 0.012f), Swatch.ClothRed);
                    break;
                case "mod_bala_semente":
                    kit.Blob(V(0f, 0.022f, 0.004f), V(0.026f, 0.007f, 0.026f), 1, 0f, 6, Swatch.Dirt);
                    kit.Box(V(0f, 0.035f, 0.004f), V(0.005f, 0.022f, 0.005f), Swatch.LeafDark);
                    kit.Box(V(-0.009f, 0.045f, 0.004f), R(0f, 0f, 30f), V(0.018f, 0.005f, 0.011f), Swatch.LeafLight);
                    kit.Box(V(0.009f, 0.045f, 0.004f), R(0f, 0f, -30f), V(0.018f, 0.005f, 0.011f), Swatch.LeafLight);
                    break;
                case "mod_recuo_foguete":
                    Tube(kit, V(0f, 0.03f, -0.02f), 0.01f, 0.034f, Swatch.White, 6);
                    Cone(kit, V(0f, 0.03f, 0.014f), 0.01f, 0.018f, Swatch.Red, 6);
                    kit.Box(V(0.012f, 0.03f, -0.016f), V(0.007f, 0.015f, 0.012f), Swatch.Red);
                    kit.Box(V(-0.012f, 0.03f, -0.016f), V(0.007f, 0.015f, 0.012f), Swatch.Red);
                    kit.Box(V(0f, 0.03f, -0.03f), V(0.011f, 0.011f, 0.014f), Swatch.Fire);
                    break;
                case "mod_bala_gosma":
                    kit.Blob(V(0f, 0.032f, 0.004f), V(0.02f, 0.016f, 0.02f), 1, 0f, 7, Swatch.SlimeLight);
                    kit.Prism(V(0f, 0.042f, 0.004f), 0.011f, 0f, 0.018f, 6, Swatch.SlimeLight);
                    kit.Box(V(0f, 0.021f, 0.004f), V(0.052f, 0.003f, 0.046f), Swatch.SlimeDark);
                    break;
                case "mod_bala_eletrica":
                    Bar(kit, V(0.012f, y, 0.032f), V(-0.008f, y, 0.006f), new Vector2(0.012f, 0.01f), Swatch.Electric);
                    Bar(kit, V(-0.01f, y, 0.005f), V(0.012f, y, 0.001f), new Vector2(0.012f, 0.01f), Swatch.Electric);
                    Bar(kit, V(0.01f, y, 0f), V(-0.01f, y, -0.03f), new Vector2(0.012f, 0.01f), Swatch.Electric);
                    for (int i = -1; i <= 1; i += 2) kit.Prism(V(i * 0.026f, 0.02f, 0.004f), 0.006f, 0.004f, 0.016f, 6, Swatch.WaterShallow);
                    break;
                case "mod_bala_fogo":
                    Flame(kit, 1f, 0.02f, 0.03f, Swatch.Ember);
                    Flame(kit, 0.72f, 0.02f, 0.034f, Swatch.Fire);
                    Flame(kit, 0.42f, 0.02f, 0.038f, Swatch.Gold);
                    break;
                case "mod_bala_saltitante":
                    kit.Blob(V(0.01f, 0.042f, 0.012f), V(0.013f, 0.013f, 0.013f), 1, 0f, 8, Swatch.ClothPink);
                    kit.Box(V(-0.008f, 0.026f, -0.004f), V(0.007f, 0.007f, 0.007f), Swatch.White);
                    kit.Box(V(-0.02f, 0.032f, -0.014f), V(0.006f, 0.006f, 0.006f), Swatch.White);
                    kit.Box(V(-0.028f, 0.024f, -0.024f), V(0.005f, 0.005f, 0.005f), Swatch.White);
                    break;
                case "mod_tiro_duplo":
                    kit.Box(V(-0.012f, 0.03f, -0.006f), V(0.012f, 0.012f, 0.032f), Swatch.Gold);
                    kit.Box(V(0.012f, 0.03f, -0.006f), V(0.012f, 0.012f, 0.032f), Swatch.Gold);
                    Cone(kit, V(-0.012f, 0.03f, 0.01f), 0.0065f, 0.016f, Swatch.MetalLight, 6);
                    Cone(kit, V(0.012f, 0.03f, 0.01f), 0.0065f, 0.016f, Swatch.MetalLight, 6);
                    break;
                case "mod_pente_sortudo":
                    kit.Box(V(0.011f, 0.028f, 0.017f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    kit.Box(V(-0.011f, 0.028f, 0.017f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    kit.Box(V(0.011f, 0.028f, -0.005f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    kit.Box(V(-0.011f, 0.028f, -0.005f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    Bar(kit, V(0f, 0.027f, 0.006f), V(0.008f, 0.027f, -0.03f), new Vector2(0.004f, 0.004f), Swatch.LeafDark);
                    break;
                case "mod_vampiro":
                    kit.Blob(V(0f, 0.032f, 0.01f), V(0.015f, 0.013f, 0.015f), 1, 0f, 9, Swatch.Blood);
                    kit.Prism(V(0f, 0.04f, 0.01f), 0.01f, 0f, 0.017f, 6, Swatch.Blood);
                    kit.Box(V(-0.012f, 0.028f, -0.02f), R(0f, 0f, 12f), V(0.006f, 0.016f, 0.006f), Swatch.White);
                    kit.Box(V(0.012f, 0.028f, -0.02f), R(0f, 0f, -12f), V(0.006f, 0.016f, 0.006f), Swatch.White);
                    break;
                case "mod_gatilho_leve":
                    Bar(kit, V(0.012f, y, 0.03f), V(-0.006f, y, 0.002f), new Vector2(0.01f, 0.008f), Swatch.Electric);
                    Bar(kit, V(-0.006f, y, 0.002f), V(0.008f, y, 0.002f), new Vector2(0.01f, 0.008f), Swatch.Electric);
                    Bar(kit, V(0.008f, y, 0.002f), V(-0.012f, y, -0.03f), new Vector2(0.01f, 0.008f), Swatch.Electric);
                    break;
                case "mod_calibre":
                    kit.Prism(V(0f, 0.02f, 0.004f), 0.015f, 0.015f, 0.026f, 8, Swatch.Gold);
                    kit.Prism(V(0f, 0.046f, 0.004f), 0.015f, 0f, 0.024f, 8, Swatch.MetalLight);
                    break;
                case "mod_mira_firme":
                    kit.Box(V(0f, y, 0.026f), V(0.032f, 0.007f, 0.007f), Swatch.Red);
                    kit.Box(V(0f, y, -0.018f), V(0.032f, 0.007f, 0.007f), Swatch.Red);
                    kit.Box(V(0.022f, y, 0.004f), V(0.007f, 0.007f, 0.032f), Swatch.Red);
                    kit.Box(V(-0.022f, y, 0.004f), V(0.007f, 0.007f, 0.032f), Swatch.Red);
                    kit.Box(V(0f, 0.027f, 0.004f), V(0.007f, 0.008f, 0.007f), Swatch.White);
                    break;
                case "mod_botas_mola":
                    for (int i = 0; i < 4; i++) kit.Box(V(0f, 0.024f + i * 0.009f, 0.004f), R(0f, i * 25f, i % 2 == 0 ? 8f : -8f), V(0.03f, 0.004f, 0.03f), Swatch.MetalLight);
                    kit.Box(V(0f, 0.06f, 0.004f), V(0.036f, 0.008f, 0.03f), Swatch.ClothRed);
                    break;
                case "mod_pulo_duplo":
                    for (int i = 0; i < 2; i++)
                    {
                        float x = i == 0 ? -0.013f : 0.013f;
                        kit.Box(V(x, y, -0.01f), V(0.007f, 0.007f, 0.026f), Swatch.ClothBlue);
                        kit.Box(V(x, y, 0.008f), R(0f, 45f, 0f), V(0.016f, 0.007f, 0.016f), Swatch.ClothBlue);
                    }
                    break;
                case "mod_pes_ligeiros":
                    Bar(kit, V(-0.022f, y, -0.022f), V(0.022f, y, 0.024f), new Vector2(0.012f, 0.006f), Swatch.White);
                    for (int i = 0; i < 3; i++) Bar(kit, V(-0.012f + i * 0.012f, y, -0.012f + i * 0.012f), V(0.002f + i * 0.012f, y, -0.026f + i * 0.012f), new Vector2(0.006f, 0.005f), Swatch.Paper);
                    break;
                case "mod_estomago":
                    kit.Blob(V(0.006f, 0.032f, 0.01f), V(0.018f, 0.013f, 0.015f), 1, 0f, 10, Swatch.Meat);
                    Bar(kit, V(-0.004f, 0.028f, -0.002f), V(-0.022f, 0.028f, -0.022f), new Vector2(0.007f, 0.007f), Swatch.Bone);
                    kit.Box(V(-0.024f, 0.028f, -0.024f), V(0.012f, 0.01f, 0.012f), Swatch.Bone);
                    break;
                case "mod_sorte":
                    kit.Blob(V(0f, 0.03f, 0.01f), V(0.012f, 0.011f, 0.022f), 1, 0f, 12, Swatch.White);
                    kit.Box(V(0f, 0.027f, -0.02f), V(0.014f, 0.006f, 0.009f), Swatch.Gold);
                    kit.Box(V(0f, 0.025f, -0.03f), V(0.008f, 0.004f, 0.012f), Swatch.Gold);
                    break;
                case "mod_lenhador":
                    Bar(kit, V(-0.02f, y, -0.026f), V(0.012f, y, 0.02f), new Vector2(0.007f, 0.007f), Swatch.WoodLight);
                    kit.Box(V(0.012f, y, 0.022f), R(0f, 45f, 0f), V(0.022f, 0.009f, 0.012f), Swatch.MetalLight);
                    break;
                case "mod_espinhos":
                    kit.Prism(V(0f, 0.02f, 0.004f), 0.011f, 0.011f, 0.04f, 6, Swatch.Cactus);
                    kit.Box(V(0.014f, 0.036f, 0.004f), V(0.014f, 0.008f, 0.008f), Swatch.Cactus);
                    kit.Box(V(0.019f, 0.044f, 0.004f), V(0.008f, 0.016f, 0.008f), Swatch.Cactus);
                    kit.Box(V(-0.012f, 0.03f, 0.004f), V(0.008f, 0.002f, 0.002f), Swatch.White);
                    kit.Box(V(0f, 0.05f, 0.016f), V(0.002f, 0.002f, 0.008f), Swatch.White);
                    kit.Box(V(0f, 0.04f, -0.008f), V(0.002f, 0.002f, 0.008f), Swatch.White);
                    break;
                case "mod_coracao":
                    kit.Blob(V(-0.009f, 0.03f, 0.012f), V(0.013f, 0.009f, 0.013f), 1, 0f, 13, Swatch.Red);
                    kit.Blob(V(0.009f, 0.03f, 0.012f), V(0.013f, 0.009f, 0.013f), 1, 0f, 14, Swatch.Red);
                    kit.Box(V(0f, 0.03f, -0.004f), R(0f, 45f, 0f), V(0.022f, 0.016f, 0.022f), Swatch.Red);
                    break;
                default:
                    kit.Box(V(0f, y, 0.004f), V(0.03f, 0.01f, 0.03f), Swatch.Crystal);
                    break;
            }
        }
    }
}
