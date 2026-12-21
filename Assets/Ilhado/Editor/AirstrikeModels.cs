using System;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class AirstrikeModels
    {
        static void Hull(MeshKit kit, int sides, float turn, Func<Vector3, Vector3, Swatch> paint, params (float z, float half, float tall, float y)[] rings)
        {
            for (int r = 0; r < rings.Length - 1; r++)
            {
                Vector3 from = new Vector3(0f, rings[r].y, rings[r].z);
                Vector3 to = new Vector3(0f, rings[r + 1].y, rings[r + 1].z);
                Vector3 inside = (from + to) * 0.5f;
                for (int i = 0; i < sides; i++)
                {
                    Vector3 a = Rim(rings[r], i, sides, turn);
                    Vector3 b = Rim(rings[r], i + 1, sides, turn);
                    Vector3 c = Rim(rings[r + 1], i + 1, sides, turn);
                    Vector3 d = Rim(rings[r + 1], i, sides, turn);
                    Vector3 middle = (a + b + c + d) * 0.25f;
                    kit.QuadAround(a, b, c, d, inside, paint(middle, (middle - inside).normalized));
                }
            }
            Cap(kit, rings[0], rings[1].z, sides, turn, paint);
            Cap(kit, rings[rings.Length - 1], rings[rings.Length - 2].z, sides, turn, paint);
        }

        static Vector3 Rim((float z, float half, float tall, float y) ring, int index, int sides, float turn)
        {
            float angle = (index + turn) * Mathf.PI * 2f / sides;
            return new Vector3(Mathf.Sin(angle) * ring.half, ring.y + Mathf.Cos(angle) * ring.tall, ring.z);
        }

        static void Cap(MeshKit kit, (float z, float half, float tall, float y) ring, float other, int sides, float turn, Func<Vector3, Vector3, Swatch> paint)
        {
            if (ring.half < 0.02f) return;
            var center = new Vector3(0f, ring.y, ring.z);
            var inside = new Vector3(0f, ring.y, other);
            for (int i = 0; i < sides; i++) kit.TriangleAround(center, Rim(ring, i, sides, turn), Rim(ring, i + 1, sides, turn), inside, paint(center, new Vector3(0f, 0f, Mathf.Sign(ring.z - other))));
        }

        static Swatch Camouflage(Vector3 point, Vector3 normal)
        {
            if (normal.y < -0.3f) return Swatch.ClothGray;
            if (point.z < -4.3f && point.z > -4.9f) return Swatch.ClothYellow;
            float patch = Mathf.PerlinNoise(point.x * 0.42f + 13.7f, point.z * 0.4f + point.y * 0.5f + 31.3f);
            return patch > 0.62f ? Swatch.ClothKhaki : patch < 0.34f ? Swatch.ClothGreen : Swatch.ClothOlive;
        }

        static void Wing(MeshKit kit, (float x, float y, float z, float chord, float thick) root, (float x, float y, float z, float chord, float thick) tip, Func<Vector3, Vector3, Swatch> paint)
        {
            Vector3[] a = Foil(root);
            Vector3[] b = Foil(tip);
            Vector3 inside = (a[0] + a[2] + b[0] + b[2]) * 0.25f;
            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;
                Vector3 middle = (a[i] + a[next] + b[i] + b[next]) * 0.25f;
                Vector3 up = i < 2 ? Vector3.up : Vector3.down;
                kit.QuadAround(a[i], a[next], b[next], b[i], inside, paint(middle, up));
            }
            kit.QuadAround(b[0], b[1], b[2], b[3], inside, paint(b[0], Vector3.up));
        }

        static Vector3[] Foil((float x, float y, float z, float chord, float thick) s)
        {
            return new[] { new Vector3(s.x, s.y, s.z), new Vector3(s.x, s.y + s.thick * 0.6f, s.z - s.chord * 0.36f), new Vector3(s.x, s.y, s.z - s.chord), new Vector3(s.x, s.y - s.thick * 0.4f, s.z - s.chord * 0.36f) };
        }

        static void Fin(MeshKit kit, (float y, float z, float chord, float thick) root, (float y, float z, float chord, float thick) tip, Swatch paint)
        {
            var a = new[] { new Vector3(0f, root.y, root.z), new Vector3(root.thick, root.y, root.z - root.chord * 0.4f), new Vector3(0f, root.y, root.z - root.chord), new Vector3(-root.thick, root.y, root.z - root.chord * 0.4f) };
            var b = new[] { new Vector3(0f, tip.y, tip.z), new Vector3(tip.thick, tip.y, tip.z - tip.chord * 0.4f), new Vector3(0f, tip.y, tip.z - tip.chord), new Vector3(-tip.thick, tip.y, tip.z - tip.chord * 0.4f) };
            Vector3 inside = (a[0] + a[2] + b[0] + b[2]) * 0.25f;
            for (int i = 0; i < 4; i++) kit.QuadAround(a[i], a[(i + 1) % 4], b[(i + 1) % 4], b[i], inside, paint);
            kit.QuadAround(b[0], b[1], b[2], b[3], inside, paint);
        }

        public static MeshKit Plane()
        {
            var kit = new MeshKit();
            Hull(kit, 8, 0.5f, Camouflage, (5.3f, 0.5f, 0.55f, -0.05f), (4.5f, 0.68f, 0.74f, -0.05f), (2.7f, 0.76f, 0.88f, 0f), (0.4f, 0.8f, 0.98f, 0.05f), (-1.9f, 0.72f, 0.88f, 0.1f), (-4.2f, 0.42f, 0.55f, 0.24f), (-6.3f, 0.15f, 0.26f, 0.42f));
            Hull(kit, 8, 0.5f, (point, normal) => point.z > 1.5f || point.z < -0.9f || Mathf.Abs(point.z - 0.35f) < 0.16f ? Swatch.MetalPlateDark : normal.y > 0.7f ? Swatch.Glass : Swatch.CharLens, (2.35f, 0.16f, 0.12f, 0.86f), (1.65f, 0.46f, 0.5f, 0.94f), (0.55f, 0.54f, 0.7f, 1f), (0.15f, 0.54f, 0.71f, 1f), (-0.85f, 0.48f, 0.6f, 0.98f), (-1.9f, 0.2f, 0.2f, 0.86f));
            for (int side = -1; side <= 1; side += 2)
            {
                Wing(kit, (0.6f * side, -0.38f, 1.75f, 2.9f, 0.42f), (4.3f * side, -0.1f, 1.45f, 2.2f, 0.3f), Camouflage);
                Wing(kit, (4.3f * side, -0.1f, 1.45f, 2.2f, 0.3f), (6.7f * side, 0.12f, 1.2f, 1.6f, 0.2f), Camouflage);
                Wing(kit, (6.7f * side, 0.12f, 1.2f, 1.6f, 0.2f), (7.5f * side, 0.2f, 0.95f, 0.95f, 0.12f), (point, normal) => Swatch.ClothYellow);
                Wing(kit, (0.2f * side, 0.42f, -4.7f, 1.45f, 0.2f), (2.75f * side, 0.5f, -5f, 0.85f, 0.12f), Camouflage);
                kit.Box(new Vector3(0.66f * side, 0.06f, 3.55f), Quaternion.Euler(0f, 14f * side, 0f), new Vector3(0.26f, 0.24f, 0.9f), Swatch.Soot);
                kit.Box(new Vector3(0.95f * side, -0.32f, 2.1f), new Vector3(0.12f, 0.12f, 1.5f), Swatch.MetalDark);
                for (int i = 0; i < 3; i++) kit.Box(StorePoint(side, i) + new Vector3(0f, 0.27f, 0f), new Vector3(0.12f, 0.3f, 0.9f), Swatch.MetalPlateDark);
            }
            Fin(kit, (0.5f, -4f, 2.3f, 0.1f), (1.75f, -5.15f, 1.45f, 0.07f), Swatch.ClothOlive);
            Fin(kit, (1.75f, -5.15f, 1.45f, 0.07f), (2.1f, -5.47f, 1.2f, 0.06f), Swatch.ClothYellow);
            Fin(kit, (2.1f, -5.47f, 1.2f, 0.06f), (2.65f, -5.95f, 0.85f, 0.05f), Swatch.ClothGreen);
            kit.Box(new Vector3(0f, -0.92f, 3.4f), new Vector3(0.5f, 0.26f, 1.3f), Swatch.MetalPlateDark);
            return kit;
        }

        public static Vector3 StorePoint(int side, int index) => new Vector3((1.75f + index * 1.15f) * side, -0.86f + index * 0.09f, 0.35f);

        public static MeshKit Propeller()
        {
            var kit = new MeshKit();
            Hull(kit, 8, 0.5f, (point, normal) => Swatch.ClothYellow, (0f, 0.4f, 0.4f, 0f), (0.42f, 0.3f, 0.3f, 0f), (0.8f, 0.05f, 0.05f, 0f));
            for (int i = 0; i < 4; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, 0f, i * 90f);
                kit.Box(turn * new Vector3(0f, 0.95f, 0.18f), turn * Quaternion.Euler(0f, 32f, 0f), new Vector3(0.24f, 1.35f, 0.05f), Swatch.ClothBlack);
                kit.Box(turn * new Vector3(0f, 1.7f, 0.18f), turn * Quaternion.Euler(0f, 24f, 0f), new Vector3(0.22f, 0.18f, 0.05f), Swatch.ClothYellow);
            }
            return kit;
        }

        public static MeshKit Bomb()
        {
            var kit = new MeshKit();
            Hull(kit, 8, 0.5f, (point, normal) => point.z > 0.3f && point.z < 0.46f ? Swatch.ClothYellow : point.z < -0.45f ? Swatch.MetalPlateDark : Swatch.ClothOlive, (0.78f, 0.03f, 0.03f, 0f), (0.62f, 0.13f, 0.13f, 0f), (0.44f, 0.2f, 0.2f, 0f), (0.32f, 0.215f, 0.215f, 0f), (-0.2f, 0.21f, 0.21f, 0f), (-0.55f, 0.13f, 0.13f, 0f), (-0.78f, 0.07f, 0.07f, 0f));
            for (int i = 0; i < 4; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, 0f, 45f + i * 90f);
                kit.Box(turn * new Vector3(0f, 0.17f, -0.68f), turn, new Vector3(0.025f, 0.24f, 0.34f), Swatch.MetalPlateDark);
            }
            kit.Box(new Vector3(0f, 0.2f, 0.05f), new Vector3(0.05f, 0.1f, 0.3f), Swatch.MetalDark);
            return kit;
        }

        public static MeshKit Radio()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.105f, 0f), new Vector3(0.092f, 0.19f, 0.05f), Swatch.ClothOlive);
            kit.Box(new Vector3(0f, 0.2f, 0f), new Vector3(0.082f, 0.016f, 0.044f), Swatch.ClothKhaki);
            kit.Box(new Vector3(0f, 0.008f, 0f), new Vector3(0.098f, 0.016f, 0.056f), Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.066f, -0.026f), new Vector3(0.07f, 0.07f, 0.008f), Swatch.ClothBlack);
            for (int i = 0; i < 4; i++) kit.Box(new Vector3(0f, 0.044f + i * 0.0148f, -0.031f), new Vector3(0.056f, 0.006f, 0.006f), Swatch.MetalPlateDark);
            kit.Box(new Vector3(0f, 0.152f, -0.027f), new Vector3(0.062f, 0.036f, 0.008f), Swatch.MetalPlateDark);
            kit.Box(new Vector3(-0.004f, 0.153f, -0.032f), new Vector3(0.046f, 0.022f, 0.004f), Swatch.Neon);
            kit.Box(new Vector3(0f, 0.119f, -0.027f), new Vector3(0.076f, 0.012f, 0.006f), Swatch.Hazard);
            kit.Box(new Vector3(-0.051f, 0.12f, 0f), new Vector3(0.014f, 0.052f, 0.028f), Swatch.Red);
            kit.Box(new Vector3(-0.0485f, 0.12f, 0f), new Vector3(0.01f, 0.064f, 0.036f), Swatch.ClothBlack);
            kit.Prism(new Vector3(0.028f, 0.207f, 0.004f), 0.011f, 0.011f, 0.03f, 6, Swatch.ClothBlack);
            kit.Prism(new Vector3(0.028f, 0.237f, 0.004f), 0.0072f, 0.0048f, 0.19f, 6, Swatch.ClothBlack);
            kit.Prism(new Vector3(0.028f, 0.427f, 0.004f), 0.0085f, 0.0085f, 0.012f, 6, Swatch.Red);
            kit.Prism(new Vector3(-0.024f, 0.207f, 0.002f), 0.013f, 0.011f, 0.018f, 8, Swatch.MetalPlateDark);
            kit.Prism(new Vector3(0.001f, 0.207f, 0.002f), 0.01f, 0.0085f, 0.014f, 8, Swatch.Hazard);
            kit.Box(new Vector3(0f, 0.12f, 0.031f), new Vector3(0.03f, 0.1f, 0.012f), Swatch.MetalDark);
            kit.Box(new Vector3(0.05f, 0.1f, 0f), new Vector3(0.008f, 0.13f, 0.03f), Swatch.ClothKhaki);
            return kit;
        }
    }
}
