using UnityEngine;
using S = Ilhado.Swatch;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        const S ink = S.Black;
        const S blued = S.MetalDark;
        const S steel = S.MetalPlateDark;
        const S nickel = S.MetalPlate;
        const S polymer = S.Rubber;
        const S navy = S.ClothNavy;
        const S walnut = S.WoodDark;
        const S honey = S.WoodLight;
        const S olive = S.ClothOlive;
        const S sand = S.ClothKhaki;
        const S brass = S.Gold;

        sealed partial class Gun : WeaponModel
        {
            readonly float line;

            public Gun(float end, float axis, float height, float relief = 300)
            {
                muzzle = V(0, axis, end) * .001f;
                sightHeight = height * .001f;
                sightDistance = relief * .001f;
                line = height;
                kit.matrix = Matrix4x4.Scale(Vector3.one * .001f);
            }

            public WeaponModel Finish()
            {
                kit.matrix = Matrix4x4.identity;
                return this;
            }

            public void Block(S color, float x, float y, float z,
                float width, float height, float length, float tilt = 0)
            {
                kit.Box(V(x, y, z), R(tilt, 0, 0), V(width, height, length), color);
            }

            public void Beam(S color, Vector3 a, Vector3 b, float width, float height)
            {
                Bar(kit, a, b, new Vector2(width, height), color);
            }

            public void Rod(S color, Vector3 a, Vector3 b, float radius, int sides = 8)
            {
                var previous = kit.matrix;
                kit.matrix *= Matrix4x4.TRS(a, Quaternion.FromToRotation(Vector3.up, b - a), Vector3.one);
                kit.Prism(Vector3.zero, radius, radius, (b - a).magnitude, sides, color);
                kit.matrix = previous;
            }

            public void Pin(float z, float y, float half, float radius, S color)
            {
                Rod(color, V(-half, y, z), V(half, y, z), radius, 6);
            }

            public void Shell(S color, float cut, params (float z, float bottom, float top, float half)[] sections)
            {
                Loft(color, color, cut, sections);
            }

            public void Down(S color, S trim, float cut, params (float depth, float back, float front, float half)[] sections)
            {
                var previous = kit.matrix;
                kit.matrix *= Matrix4x4.Rotate(R(90, 0, 0));
                Loft(color, trim, cut, sections);
                kit.matrix = previous;
            }

            public void Loft(S color, S trim, float cut, params (float z, float bottom, float top, float half)[] sections)
            {
                Vector3[] last = null;
                foreach (var (z, bottom, top, half) in sections)
                {
                    float bevel = Mathf.Min(cut, half * .85f, (top - bottom) * .45f);
                    float side = half - bevel;
                    float low = bottom + bevel;
                    float high = top - bevel;
                    Vector3[] ring = { V(-side, bottom, z), V(side, bottom, z), V(half, low, z), V(half, high, z), V(side, top, z), V(-side, top, z), V(-half, high, z), V(-half, low, z) };
                    if (last == null) Cap(ring, Vector3.back, color);
                    else
                    {
                        for (int i = 0; i < ring.Length; i++)
                        {
                            int j = (i + 1) % ring.Length;
                            Vector3 outwards = Vector3.Cross(ring[j] - ring[i], Vector3.forward);
                            kit.QuadFacing(last[i], last[j], ring[j], ring[i], outwards, i == 3 || i == 5 ? trim : color);
                        }
                    }
                    last = ring;
                }
                Cap(last, Vector3.forward, color);
            }

            void Cap(Vector3[] ring, Vector3 normal, S color)
            {
                for (int i = 2; i < ring.Length; i++) kit.TriangleFacing(ring[0], ring[i - 1], ring[i], normal, color);
            }

            public void Inlay(S color, float half, params (float z, float y)[] points)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    var ring = new Vector3[points.Length];
                    for (int i = 0; i < ring.Length; i++) ring[i] = V(half * side, points[i].y, points[i].z);
                    Cap(ring, Vector3.right * side, color);
                    var center = Vector3.zero;
                    foreach (var p in ring) center += p / ring.Length;
                    var inset = Vector3.left * (side * 2.5f);
                    for (int i = 0; i < ring.Length; i++)
                    {
                        var a = ring[i];
                        var b = ring[(i + 1) % ring.Length];
                        kit.QuadFacing(a, b, b + inset, a + inset, (a + b) * .5f - center, color);
                    }
                }
            }

            public void Turn(float x, float y, int sides, params (float z, float radius, S color)[] profile)
            {
                Vector3[] last = null;
                foreach (var (z, radius, color) in profile)
                {
                    var ring = new Vector3[sides];
                    for (int i = 0; i < sides; i++)
                    {
                        float a = (i + .5f) * 2 * Mathf.PI / sides;
                        ring[i] = V(x + Mathf.Cos(a) * radius, y + Mathf.Sin(a) * radius, z);
                    }
                    if (last != null)
                    {
                        for (int i = 0; i < sides; i++)
                        {
                            int j = (i + 1) % sides;
                            kit.Triangle(last[i], last[j], ring[j], color);
                            kit.Triangle(last[i], ring[j], ring[i], color);
                        }
                    }
                    last = ring;
                }
            }

            public void Band(S color, float y, float start, float end,
                float radius, float x = 0, int sides = 10)
            {
                Turn(x, y, sides, (start, 0, color), (start, radius, color), (end, radius, color), (end, 0, color));
            }

            public void Barrel(float y, float start, float end, float root,
                float tip, float hole, S finish, float x = 0)
            {
                Turn(x, y, 12, (start, root, finish), (end - 2, tip, finish), (end, tip - 1.5f, steel), (end, hole, S.MetalLight), (end - 3, hole - 1, polymer), (end - 16, hole - 1, ink), (end - 16, 0, ink));
            }

            public WeaponModel Irons(float rear, float front, float rearBase, float frontBase)
            {
                RearSight(rear, rearBase);
                FrontSight(front, frontBase);
                return Finish();
            }

            public void RearSight(float rear, float rearBase)
            {
                float h = line;
                int from = kit.vertexCount;
                Shell(blued, 3, (rear - 15, rearBase, h - 12, 14), (rear - 10, rearBase, h - 9, 18), (rear + 8, rearBase, h - 9, 18), (rear + 16, rearBase, h - 14, 13));
                for (int side = -1; side <= 1; side += 2)
                {
                    Block(ink, side * 11, h - 6, rear, 10, 12, 15);
                    Band(S.EyeWhite, h - 4, rear - 8.3f, rear - 7, 2, side * 11, 8);
                }
                sightRanges.Add(new Vector2Int(from, kit.vertexCount));
            }

            public void FrontSight(float front, float frontBase)
            {
                float h = line;
                int from = kit.vertexCount;
                Shell(blued, 2, (front - 14, frontBase, h - 15, 8), (front - 6, frontBase, h - 12, 10), (front + 6, frontBase, h - 12, 10), (front + 12, frontBase, h - 16, 7));
                Block(ink, 0, h - 9, front, 6, 10, 10);
                Block(S.ClothOrange, 0, h - 2, front, 6, 4, 10);
                sightRanges.Add(new Vector2Int(from, kit.vertexCount));
            }
        }
    }
}
