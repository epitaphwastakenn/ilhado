using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BossModels
    {
        public static void Tapered(MeshKit kit, Vector3 from, Vector3 to, Vector2 radii, int sides, Swatch swatch)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.0001f) return;
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, delta / length), Vector3.one);
            kit.Prism(Vector3.zero, radii.x, radii.y, length, sides, swatch);
            kit.matrix = previous;
        }

        public static void Cone(MeshKit kit, Vector3 basePosition, Vector3 direction, float radius, float length, Swatch swatch)
        {
            Tapered(kit, basePosition, basePosition + direction.normalized * length, new Vector2(radius, 0f), 5, swatch);
        }

        public static void Limb(MeshKit kit, Vector3 from, Vector3 to, float thickness, Swatch swatch)
        {
            Vector3 delta = to - from;
            if (delta.sqrMagnitude < 0.000001f) return;
            kit.Box((from + to) * 0.5f, Quaternion.FromToRotation(Vector3.up, delta), new Vector3(thickness, delta.magnitude, thickness), swatch);
        }

        public static void Disc(MeshKit kit, float radius, int segments, float y, Swatch swatch)
        {
            var center = new Vector3(0f, y, 0f);
            for (int i = 0; i < segments; i++)
            {
                kit.TriangleFacing(center, Ring(radius, i, segments, y), Ring(radius, i + 1, segments, y), Vector3.up, swatch);
            }
        }

        public static void Annulus(MeshKit kit, float inner, float outer, int segments, float y, Swatch swatch)
        {
            for (int i = 0; i < segments; i++)
            {
                kit.QuadFacing(Ring(inner, i, segments, y), Ring(inner, i + 1, segments, y), Ring(outer, i + 1, segments, y), Ring(outer, i, segments, y), Vector3.up, swatch);
            }
        }

        public static void Band(MeshKit kit, float radius, float bandHeight, int segments, Swatch swatch)
        {
            for (int i = 0; i < segments; i++)
            {
                Vector3 a = Ring(radius, i, segments, 0f);
                Vector3 b = Ring(radius, i + 1, segments, 0f);
                Vector3 up = Vector3.up * bandHeight;
                Vector3 outward = (a + b).normalized;
                kit.QuadFacing(a, b, b + up, a + up, outward, swatch);
                kit.QuadFacing(a, b, b + up, a + up, -outward, swatch);
            }
        }

        public static void Patch(MeshKit kit, Vector3 center, Vector3 radii, Rect range, Swatch swatch)
        {
            const int columns = 12;
            const int rows = 6;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    Vector3 a = Ellipsoid(center, radii, range.x + range.width * c / columns, range.y + range.height * r / rows);
                    Vector3 b = Ellipsoid(center, radii, range.x + range.width * (c + 1) / columns, range.y + range.height * r / rows);
                    Vector3 d = Ellipsoid(center, radii, range.x + range.width * c / columns, range.y + range.height * (r + 1) / rows);
                    Vector3 e = Ellipsoid(center, radii, range.x + range.width * (c + 1) / columns, range.y + range.height * (r + 1) / rows);
                    kit.QuadAround(a, b, e, d, center, swatch);
                }
            }
        }

        public static Vector3 Ellipsoid(Vector3 center, Vector3 radii, float longitude, float latitude)
        {
            float lon = longitude * Mathf.Deg2Rad;
            float lat = latitude * Mathf.Deg2Rad;
            return center + new Vector3(Mathf.Cos(lat) * Mathf.Sin(lon) * radii.x, Mathf.Sin(lat) * radii.y, Mathf.Cos(lat) * Mathf.Cos(lon) * radii.z);
        }

        public static void HalfCylinderX(MeshKit kit, Vector3 center, float radius, float length, Swatch swatch)
        {
            const int segments = 10;
            float half = length * 0.5f;
            for (int i = 0; i < segments; i++)
            {
                float a0 = Mathf.PI * i / segments;
                float a1 = Mathf.PI * (i + 1) / segments;
                var p0 = new Vector3(0f, Mathf.Sin(a0) * radius, Mathf.Cos(a0) * radius);
                var p1 = new Vector3(0f, Mathf.Sin(a1) * radius, Mathf.Cos(a1) * radius);
                Vector3 left = center + Vector3.left * half;
                Vector3 right = center + Vector3.right * half;
                kit.QuadAround(left + p0, right + p0, right + p1, left + p1, center, swatch);
                kit.TriangleFacing(left, left + p0, left + p1, Vector3.left, swatch);
                kit.TriangleFacing(right, right + p0, right + p1, Vector3.right, swatch);
            }
            kit.QuadFacing(center + new Vector3(-half, 0f, radius), center + new Vector3(half, 0f, radius), center + new Vector3(half, 0f, -radius), center + new Vector3(-half, 0f, -radius), Vector3.down, swatch);
        }

        static Vector3 Ring(float radius, int index, int segments, float y)
        {
            float angle = index * Mathf.PI * 2f / segments;
            return new Vector3(Mathf.Sin(angle) * radius, y, Mathf.Cos(angle) * radius);
        }

        static void Eye(MeshKit kit, Vector3 center, Vector3 size, float side)
        {
            kit.Blob(center, size, 1, 0f, 3, Swatch.EyeWhite);
            kit.Blob(center + new Vector3(-side * size.x * 0.1f, -size.y * 0.12f, size.z * 0.8f), new Vector3(size.x * 0.45f, size.y * 0.48f, size.z * 0.4f), 1, 0f, 4, Swatch.EyeBlack);
            kit.Blob(center + new Vector3(side * size.x * 0.15f, size.y * 0.22f, size.z * 1.05f), new Vector3(size.x * 0.14f, size.y * 0.14f, size.z * 0.12f), 0, 0f, 5, Swatch.White);
        }

        public static MeshKit TelegraphDisc()
        {
            var kit = new MeshKit();
            Disc(kit, 1f, 48, 0f, Swatch.White);
            return kit;
        }

        public static MeshKit TelegraphRing()
        {
            var kit = new MeshKit();
            Annulus(kit, 0.93f, 1f, 64, 0.01f, Swatch.White);
            return kit;
        }

        public static MeshKit WeakSpotMark()
        {
            var kit = new MeshKit();
            const int segments = 40;
            for (int i = 0; i < segments; i++)
            {
                if (i % 10 == 9) continue;
                float a = i * Mathf.PI * 2f / segments;
                float b = (i + 1) * Mathf.PI * 2f / segments;
                kit.QuadFacing(Circle(a, 0.86f), Circle(b, 0.86f), Circle(b, 1f), Circle(a, 1f), Vector3.back, Swatch.White);
            }
            for (int i = 0; i < 4; i++)
            {
                float angle = (i + 0.95f) * Mathf.PI * 0.5f;
                Vector3 tip = Circle(angle, 0.62f);
                Vector3 side = Vector3.Cross(Vector3.forward, tip.normalized) * 0.13f;
                Vector3 back = Circle(angle, 1.12f);
                kit.TriangleFacing(tip, back - side, back + side, Vector3.back, Swatch.White);
            }
            return kit;
        }

        static Vector3 Circle(float angle, float radius) => new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);

        public static MeshKit UnitQuad(bool centered)
        {
            var kit = new MeshKit();
            float back = centered ? -0.5f : 0f;
            float front = centered ? 0.5f : 1f;
            kit.QuadFacing(new Vector3(-0.5f, 0f, back), new Vector3(0.5f, 0f, back), new Vector3(0.5f, 0f, front), new Vector3(-0.5f, 0f, front), Vector3.up, Swatch.White);
            return kit;
        }

        public static MeshKit ShockwaveBand()
        {
            var kit = new MeshKit();
            Band(kit, 1f, 1f, 64, Swatch.White);
            return kit;
        }

        public static MeshKit Orb()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, new Vector3(0.5f, 0.5f, 0.5f), 2, 0.03f, 9, Swatch.White);
            kit.Blob(new Vector3(-0.17f, 0.2f, 0.28f), new Vector3(0.13f, 0.09f, 0.08f), 0, 0f, 3, Swatch.Flash);
            return kit;
        }

        public static MeshKit RootSpike()
        {
            var kit = new MeshKit();
            Tapered(kit, new Vector3(0f, -0.4f, 0f), new Vector3(0.25f, 3.1f, 0.1f), new Vector2(0.75f, 0.05f), 6, Swatch.TreantBark);
            Tapered(kit, new Vector3(0.3f, 0.6f, 0.1f), new Vector3(1.1f, 1.8f, 0.2f), new Vector2(0.28f, 0.02f), 5, Swatch.BarkDark);
            Tapered(kit, new Vector3(-0.2f, 0.3f, -0.2f), new Vector3(-0.9f, 1.4f, -0.5f), new Vector2(0.24f, 0.02f), 5, Swatch.BarkDark);
            kit.Blob(new Vector3(0.05f, 1.2f, 0.35f), new Vector3(0.35f, 0.2f, 0.25f), 0, 0.2f, 6, Swatch.TreantMoss);
            kit.Blob(new Vector3(0f, -0.1f, 0f), new Vector3(1.1f, 0.35f, 1.1f), 1, 0.3f, 7, Swatch.Dirt);
            return kit;
        }

        public static MeshKit SlimeBody()
        {
            var kit = new MeshKit();
            var center = new Vector3(0f, 4.9f, 0f);
            kit.Blob(center, new Vector3(5.6f, 4.9f, 5.6f), 3, 0.02f, 77, SlimePaint);
            kit.Blob(new Vector3(-2.2f, 8.1f, 2.9f), new Vector3(1.1f, 0.6f, 0.55f), 1, 0f, 3, Swatch.White);
            kit.Blob(new Vector3(-3.1f, 7.0f, 3.4f), new Vector3(0.45f, 0.3f, 0.25f), 0, 0f, 4, Swatch.White);
            kit.Blob(new Vector3(2.9f, 8.3f, -1.2f), new Vector3(0.7f, 0.4f, 0.5f), 0, 0f, 5, Swatch.Frost);
            for (int i = 0; i < 12; i++)
            {
                float angle = i * Mathf.PI * 2f / 12f + 0.2f;
                var position = new Vector3(Mathf.Sin(angle) * 5.1f, 0.35f, Mathf.Cos(angle) * 5.1f);
                kit.Blob(position, new Vector3(1.3f, 0.55f + (i % 3) * 0.12f, 1.3f), 1, 0.1f, 20 + i, i % 2 == 0 ? Swatch.SlimeDark : Swatch.FleaDark);
            }
            for (int i = 0; i < 7; i++)
            {
                float angle = i * 0.9f + 0.6f;
                var position = new Vector3(Mathf.Sin(angle) * 4.6f, 5.5f + Mathf.Sin(i * 2.3f) * 1.8f, Mathf.Cos(angle) * 4.6f);
                kit.Blob(position, new Vector3(0.45f, 0.45f, 0.45f), 0, 0f, 40 + i, Swatch.Frost);
            }
            var shell = new Vector3(5.78f, 5.06f, 5.78f);
            Patch(kit, center, shell, new Rect(125f, -16f, 110f, 70f), Swatch.ClothRed);
            Patch(kit, center, shell + new Vector3(0.06f, 0.06f, 0.06f), new Rect(122f, -24f, 116f, 8f), Swatch.ClothWhite);
            Patch(kit, center, shell + new Vector3(0.08f, 0.08f, 0.08f), new Rect(130f, 54f, 100f, 6f), Swatch.Gold);
            for (int i = 0; i < 9; i++)
            {
                float lon = 128f + i * 13f;
                Vector3 spot = Ellipsoid(center, shell + new Vector3(0.12f, 0.12f, 0.12f), lon, -20f);
                kit.Box(spot, Quaternion.Euler(0f, lon, 0f), new Vector3(0.22f, 0.45f, 0.08f), Swatch.ClothBlack);
            }
            return kit;
        }

        static Swatch SlimePaint(Vector3 direction)
        {
            if (direction.y < -0.55f) return Swatch.FleaDark;
            float swirl = Mathf.Sin(direction.x * 6f + direction.y * 4f) * Mathf.Cos(direction.z * 5f - direction.y * 3f);
            if (swirl > 0.62f && direction.y > -0.3f) return Swatch.FleaLight;
            if (direction.y < -0.12f) return Swatch.SlimeDark;
            if (direction.y > 0.8f) return Swatch.Frost;
            return Swatch.SlimeLight;
        }

        public static MeshKit SlimeEyes()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                Eye(kit, new Vector3(side * 1.7f, 0f, 0.1f), new Vector3(1.15f, 1.35f, 0.65f), side);
                kit.Box(new Vector3(side * 1.65f, 1.6f, 0.3f), Quaternion.Euler(0f, 0f, side * 18f), new Vector3(2.2f, 0.45f, 0.6f), Swatch.FleaDark);
            }
            return kit;
        }

        public static MeshKit SlimeMouth()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0f, 0.05f), new Vector3(2.3f, 0.85f, 0.55f), 1, 0.05f, 8, Swatch.EyeBlack);
            for (int i = 0; i < 5; i++)
            {
                float x = -1.4f + i * 0.7f;
                Cone(kit, new Vector3(x, 0.62f, 0.42f), new Vector3(0f, -1f, 0.15f), 0.22f, 0.55f, Swatch.White);
            }
            kit.Blob(new Vector3(0.3f, -0.45f, 0.35f), new Vector3(0.9f, 0.3f, 0.35f), 1, 0.05f, 9, Swatch.Berry);
            return kit;
        }

        public static MeshKit SlimeCrown()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4;
                Vector3 r = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a));
                kit.Blob(r * 2.37f + Vector3.up * .6f, Vector3.one * .28f, 0, 0, i, Swatch.LichPurple);
                kit.Blob(r * 2.59f + Vector3.up * .68f, Vector3.one * .095f, 0, 0, i, Swatch.White);
            }
            kit.matrix = Matrix4x4.Rotate(Quaternion.Euler(0f, 22.5f, 0f));
            kit.Prism(Vector3.zero, 2.3f, 2.6f, 1.3f, 8, Swatch.Gold);
            kit.Prism(new Vector3(0f, -0.05f, 0f), 2.38f, 2.38f, 0.25f, 8, Swatch.ScorpionAmber);
            kit.Prism(new Vector3(0f, 1.15f, 0f), 2.64f, 2.64f, 0.2f, 8, Swatch.Coin);
            for (int i = 0; i < 8; i++)
            {
                float angle = (i * 45f + 22.5f) * Mathf.Deg2Rad;
                var basePosition = new Vector3(Mathf.Cos(angle) * 2.45f, 1.25f, Mathf.Sin(angle) * 2.45f);
                Cone(kit, basePosition, new Vector3(Mathf.Cos(angle) * 0.15f, 1f, Mathf.Sin(angle) * 0.15f), 0.34f, 1.2f, Swatch.Gold);
                kit.Blob(basePosition + new Vector3(Mathf.Cos(angle) * 0.18f, 1.3f, Mathf.Sin(angle) * 0.18f), new Vector3(0.24f, 0.24f, 0.24f), 0, 0f, 50 + i, Swatch.Coin);
            }
            kit.matrix = Matrix4x4.identity;
            kit.Blob(new Vector3(0f, 0.8f, 0f), new Vector3(2.15f, 0.95f, 2.15f), 1, 0.04f, 12, Swatch.ClothRed);
            kit.Blob(new Vector3(0f, 1.75f, 0f), new Vector3(0.4f, 0.4f, 0.4f), 1, 0f, 13, Swatch.Gold);
            Cone(kit, new Vector3(0f, 2.05f, 0f), Vector3.up, 0.12f, 0.6f, Swatch.Gold);
            kit.Box(new Vector3(0f, 2.45f, 0f), new Vector3(0.55f, 0.12f, 0.12f), Swatch.Gold);
            return kit;
        }

        public static MeshKit SlimeCrownGems()
        {
            var kit = new MeshKit();
            Swatch[] colors = { Swatch.Red, Swatch.Magic, Swatch.Xp, Swatch.Magic };
            for (int i = 0; i < 4; i++)
            {
                float yaw = i * 90f;
                Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
                Vector3 position = rotation * new Vector3(0f, 0.65f, 2.53f);
                kit.Box(position, rotation * Quaternion.Euler(0f, 0f, 45f), i == 0 ? new Vector3(0.65f, 0.65f, 0.22f) : new Vector3(0.42f, 0.42f, 0.18f), colors[i]);
            }
            return kit;
        }

        public static MeshKit CrabBody()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < 4; i++)
                {
                    var p = new Vector3(side * (3.5f + i * .27f), 6.75f, 1.5f - i * 1.12f);
                    BossModels.Cone(kit, p, new Vector3(side, .9f, -.4f), .72f, 2.45f - .24f * i, Swatch.CrabShell);
                    kit.Blob(p, Vector3.one * .77f, 0, .06f, i, Swatch.CrabRed);
                }
            kit.Blob(new Vector3(0f, 5.3f, 0f), new Vector3(6.2f, 2.7f, 4.8f), 2, 0.05f, 5, CrabPaint);
            kit.Blob(new Vector3(0f, 3.8f, 0f), new Vector3(4.6f, 1.1f, 3.6f), 1, 0.05f, 6, Swatch.SandWet);
            for (int k = -3; k <= 3; k++)
            {
                float angle = k * 18f * Mathf.Deg2Rad;
                var position = new Vector3(Mathf.Sin(angle) * 5.8f, 5.0f, Mathf.Cos(angle) * 4.4f);
                Cone(kit, position, new Vector3(Mathf.Sin(angle), 0.25f, Mathf.Cos(angle)), 0.45f, 1.3f, Swatch.CrabShell);
            }
            for (int k = 0; k < 2; k++)
            {
                float side = k == 0 ? -1f : 1f;
                Cone(kit, new Vector3(side * 5.9f, 5.2f, 0.6f), new Vector3(side, 0.3f, 0.1f), 0.5f, 1.5f, Swatch.CrabShell);
                Cone(kit, new Vector3(side * 5.6f, 5.2f, -1.8f), new Vector3(side, 0.3f, -0.3f), 0.45f, 1.2f, Swatch.CrabShell);
            }
            kit.Blob(new Vector3(-2.1f, 7.6f, -0.4f), new Vector3(1.2f, 0.5f, 1.0f), 1, 0.1f, 7, Swatch.CrabShell);
            kit.Blob(new Vector3(2.0f, 7.6f, -0.6f), new Vector3(1.1f, 0.5f, 1.0f), 1, 0.1f, 8, Swatch.CrabShell);
            kit.Blob(new Vector3(0f, 7.9f, -1.7f), new Vector3(1.4f, 0.55f, 1.1f), 1, 0.1f, 9, Swatch.CrabShell);
            for (int i = 0; i < 9; i++)
            {
                float x = -2.6f + (i % 3) * 1.1f + (i / 3) * 0.4f;
                float z = -2.4f - (i / 3) * 0.7f;
                float y = 7.45f - (i / 3) * 0.25f;
                kit.Prism(new Vector3(x, y, z), 0.38f, 0.22f, 0.45f, 6, Swatch.RockLight);
                kit.Prism(new Vector3(x, y + 0.45f, z), 0.2f, 0.06f, 0.12f, 6, Swatch.White);
            }
            for (int i = 0; i < 5; i++)
            {
                float x = -3f + i * 1.5f;
                Limb(kit, new Vector3(x, 4.9f, -4.4f), new Vector3(x + 0.3f, 2.4f, -4.9f), 0.22f, i % 2 == 0 ? Swatch.LeafDark : Swatch.TreantMoss);
            }
            kit.Box(new Vector3(0f, 4.3f, 4.5f), new Vector3(2.0f, 0.9f, 0.4f), Swatch.EyeBlack);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.55f, 4.25f, 4.85f), Quaternion.Euler(15f, 0f, side * 8f), new Vector3(0.5f, 1.1f, 0.35f), Swatch.CrabShell);
            }
            kit.Blob(new Vector3(0.6f, 3.9f, 4.9f), new Vector3(0.25f, 0.25f, 0.25f), 0, 0f, 10, Swatch.Frost);
            kit.Blob(new Vector3(-0.4f, 3.7f, 5.0f), new Vector3(0.18f, 0.18f, 0.18f), 0, 0f, 11, Swatch.Frost);
            return kit;
        }

        static Swatch CrabPaint(Vector3 direction)
        {
            if (direction.y < -0.5f) return Swatch.SandWet;
            if (direction.y < -0.15f) return Swatch.CrabShell;
            if (direction.y > 0.4f && Mathf.Sin(direction.x * 9f) * Mathf.Sin(direction.z * 7f) > 0.55f) return Swatch.CrabShell;
            return Swatch.CrabRed;
        }

        public static MeshKit CrabEyes()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                Tapered(kit, new Vector3(side * 1.1f, 0f, 0f), new Vector3(side * 1.5f, 2.3f, 0.5f), new Vector2(0.42f, 0.3f), 6, Swatch.CrabRed);
                kit.Prism(new Vector3(side * 1.5f, 2.05f, 0.5f), 0.5f, 0.5f, 0.25f, 8, Swatch.CrabShell);
                kit.Blob(new Vector3(side * 1.5f, 2.65f, 0.6f), new Vector3(0.85f, 0.85f, 0.85f), 1, 0f, 14, Swatch.EyeWhite);
                kit.Blob(new Vector3(side * 1.45f, 2.72f, 1.32f), new Vector3(0.42f, 0.5f, 0.22f), 1, 0f, 15, Swatch.EyeBlack);
                kit.Blob(new Vector3(side * 1.6f, 2.95f, 1.42f), new Vector3(0.12f, 0.12f, 0.08f), 0, 0f, 16, Swatch.White);
            }
            return kit;
        }

        public static MeshKit CrabLeg(float side)
        {
            var kit = new MeshKit();
            var knee = new Vector3(side * 2.6f, 2.0f, 0f);
            var tip = new Vector3(side * 4.0f, -4.6f, 0f);
            Tapered(kit, Vector3.zero, knee, new Vector2(0.75f, 0.6f), 6, Swatch.CrabRed);
            kit.Blob(knee, new Vector3(0.72f, 0.72f, 0.72f), 1, 0.05f, 17, Swatch.CrabShell);
            Tapered(kit, knee, tip + new Vector3(0f, 0.8f, 0f), new Vector2(0.62f, 0.3f), 6, Swatch.CrabRed);
            Tapered(kit, tip + new Vector3(0f, 0.8f, 0f), tip, new Vector2(0.3f, 0.04f), 5, Swatch.CrabShell);
            Vector3 middle = Vector3.Lerp(knee, tip, 0.45f);
            Cone(kit, middle, new Vector3(side * 0.6f, 0.3f, 0f), 0.16f, 0.5f, Swatch.CrabShell);
            Cone(kit, Vector3.Lerp(knee, tip, 0.7f), new Vector3(side * 0.6f, 0.2f, 0f), 0.14f, 0.45f, Swatch.CrabShell);
            return kit;
        }

        public static MeshKit CrabClaw(float side)
        {
            var kit = new MeshKit();
            var elbow = new Vector3(side * 1.8f, 0.8f, 2.6f);
            var wrist = new Vector3(side * 2.2f, 0.6f, 5.2f);
            Tapered(kit, Vector3.zero, elbow, new Vector2(0.9f, 0.8f), 6, Swatch.CrabRed);
            kit.Blob(elbow, new Vector3(0.85f, 0.85f, 0.85f), 1, 0.05f, 18, Swatch.CrabShell);
            Tapered(kit, elbow, wrist, new Vector2(0.85f, 0.8f), 6, Swatch.CrabRed);
            kit.Blob(new Vector3(side * 2.3f, 0.8f, 6.9f), new Vector3(1.8f, 1.5f, 2.2f), 2, 0.04f, 19, direction => direction.y > 0.3f && Mathf.Sin(direction.x * 8f + direction.z * 5f) > 0.5f ? Swatch.CrabShell : Swatch.CrabRed);
            Tapered(kit, new Vector3(side * 2.2f, 0.1f, 8.4f), new Vector3(side * 1.9f, -0.3f, 11.6f), new Vector2(0.75f, 0.05f), 6, Swatch.CrabShell);
            for (int i = 0; i < 3; i++)
            {
                Vector3 tooth = Vector3.Lerp(new Vector3(side * 2.2f, 0.55f, 8.8f), new Vector3(side * 1.95f, 0.05f, 11f), i / 3f);
                Cone(kit, tooth, Vector3.up, 0.15f, 0.4f, Swatch.White);
            }
            return kit;
        }

        public static MeshKit CrabPincer(float side)
        {
            var kit = new MeshKit();
            Tapered(kit, Vector3.zero, new Vector3(-side * 0.3f, 0.25f, 3.3f), new Vector2(0.7f, 0.05f), 6, Swatch.CrabRed);
            for (int i = 0; i < 3; i++)
            {
                Vector3 tooth = Vector3.Lerp(new Vector3(0f, -0.3f, 0.6f), new Vector3(-side * 0.25f, -0.05f, 2.8f), i / 3f);
                Cone(kit, tooth, Vector3.down, 0.14f, 0.38f, Swatch.White);
            }
            return kit;
        }

        public static MeshKit TreeTrunk()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 7; i++)
            {
                float a = i * .68f;
                var p = new Vector3(Mathf.Cos(a) * 2.85f, 7.5f + i * .56f, Mathf.Sin(a) * 2.85f);
                kit.Blob(p, new Vector3(.86f, .21f, .84f), 1, .1f, i, Swatch.Clay);
                kit.Blob(p + Vector3.down * .12f, new Vector3(.76f, .15f, .72f), 0, 0, i, Swatch.Sand);
            }
            kit.Blob(new Vector3(0f, 6.6f, 0f), new Vector3(3.0f, 1.7f, 2.7f), 1, 0.08f, 21, Swatch.BarkDark);
            Tapered(kit, new Vector3(0f, 6.2f, 0f), new Vector3(0f, 15.2f, 0f), new Vector2(3.0f, 2.4f), 8, Swatch.TreantBark);
            kit.Blob(new Vector3(0f, 14.7f, 0f), new Vector3(3.4f, 1.6f, 2.8f), 1, 0.08f, 22, Swatch.TreantBark);
            for (int i = 2; i <= 10; i++)
            {
                Quaternion rotation = Quaternion.Euler(0f, i * 30f, 0f);
                Vector3 position = rotation * new Vector3(0f, 10.6f, 2.72f);
                kit.Box(position, rotation * Quaternion.Euler(-3.5f, 0f, 0f), new Vector3(0.45f, 8.4f, 0.4f), Swatch.BarkDark);
            }
            kit.Blob(new Vector3(-2.2f, 15.4f, 0.4f), new Vector3(1.4f, 0.5f, 1.2f), 1, 0.2f, 23, Swatch.TreantMoss);
            kit.Blob(new Vector3(2.3f, 15.3f, -0.2f), new Vector3(1.3f, 0.5f, 1.3f), 1, 0.2f, 24, Swatch.TreantMoss);
            kit.Blob(new Vector3(1.8f, 7.6f, 1.9f), new Vector3(1.1f, 0.6f, 0.7f), 1, 0.2f, 25, Swatch.TreantMoss);
            kit.Blob(new Vector3(-2.4f, 9.2f, -1.4f), new Vector3(0.9f, 1.2f, 0.7f), 1, 0.2f, 26, Swatch.TreantMoss);
            kit.Box(new Vector3(0f, 13.75f, 2.55f), Quaternion.Euler(-10f, 0f, 0f), new Vector3(4.0f, 0.8f, 1.0f), Swatch.BarkDark);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 1.0f, 12.9f, 2.62f), new Vector3(1.3f, 0.85f, 0.5f), Swatch.EyeBlack);
                kit.Blob(new Vector3(side * 1.6f, 11.6f, 2.6f), new Vector3(0.55f, 0.45f, 0.45f), 0, 0.1f, 27, Swatch.BarkDark);
            }
            kit.Blob(new Vector3(0f, 12.1f, 2.85f), new Vector3(0.55f, 0.75f, 0.6f), 1, 0.1f, 28, Swatch.BarkDark);
            kit.Box(new Vector3(0f, 10.9f, 2.6f), new Vector3(2.4f, 0.7f, 0.45f), Swatch.EyeBlack);
            for (int i = 0; i < 5; i++)
            {
                kit.Box(new Vector3(-0.9f + i * 0.45f, 11.13f, 2.78f), new Vector3(0.22f, 0.25f, 0.12f), Swatch.WoodLight);
            }
            for (int i = 0; i < 7; i++)
            {
                float x = -1.2f + i * 0.4f;
                Limb(kit, new Vector3(x, 10.4f, 2.62f), new Vector3(x * 1.1f, 8.4f - Mathf.Abs(x) * 0.6f, 2.95f), 0.32f, i % 2 == 0 ? Swatch.TreantMoss : Swatch.LeafDark);
            }
            for (int i = 0; i < 3; i++)
            {
                var stem = new Vector3(-2.9f, 8.2f + i * 0.9f, -0.6f + i * 0.5f);
                Limb(kit, stem, stem + new Vector3(-0.35f, 0.25f, 0f), 0.16f, Swatch.White);
                kit.Prism(stem + new Vector3(-0.45f, 0.25f, 0f), 0.38f, 0.05f, 0.28f, 6, Swatch.ClothRed);
            }
            return kit;
        }

        public static MeshKit TreeEyes()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 1.0f, 0f, 0.12f), new Vector3(0.8f, 0.45f, 0.15f), Swatch.Poison);
                kit.Box(new Vector3(side * 1.0f, 0f, 0.16f), new Vector3(0.3f, 0.3f, 0.12f), Swatch.Flash);
            }
            return kit;
        }

        public static MeshKit TreeBranches()
        {
            var kit = new MeshKit();
            Vector3[] tips = { new Vector3(3.4f, 2.8f, 1.0f), new Vector3(-3.2f, 3.2f, -0.6f), new Vector3(0.8f, 3.4f, -3.2f), new Vector3(-0.6f, 3.0f, 3.0f), new Vector3(0.2f, 4.6f, 0f) };
            for (int i = 0; i < tips.Length; i++)
            {
                Tapered(kit, new Vector3(0f, -0.4f, 0f), tips[i], new Vector2(0.95f, 0.35f), 6, Swatch.BarkDark);
            }
            Tapered(kit, new Vector3(2.4f, 2.0f, 0.7f), new Vector3(5.4f, 2.6f, 2.0f), new Vector2(0.35f, 0.08f), 5, Swatch.BarkDark);
            Tapered(kit, new Vector3(-2.2f, 2.2f, -0.4f), new Vector3(-5.6f, 1.8f, -1.6f), new Vector2(0.35f, 0.08f), 5, Swatch.BarkDark);
            return kit;
        }

        public static MeshKit TreeLeaves()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 3.8f, 0f), new Vector3(5.8f, 3.4f, 5.4f), 2, 0.12f, 31, direction => LeafPaint(direction, Swatch.LeafMid));
            kit.Blob(new Vector3(4.2f, 2.6f, 1.2f), new Vector3(3.6f, 2.8f, 3.4f), 2, 0.14f, 32, direction => LeafPaint(direction, Swatch.LeafDark));
            kit.Blob(new Vector3(-4.3f, 2.8f, -0.7f), new Vector3(3.4f, 2.8f, 3.6f), 2, 0.14f, 33, direction => LeafPaint(direction, Swatch.LeafMid));
            kit.Blob(new Vector3(1.0f, 3.0f, -4.2f), new Vector3(3.4f, 2.7f, 3.0f), 2, 0.14f, 34, direction => LeafPaint(direction, Swatch.TreantMoss));
            kit.Blob(new Vector3(-1.3f, 2.4f, 4.0f), new Vector3(3.2f, 2.5f, 2.9f), 2, 0.14f, 35, direction => LeafPaint(direction, Swatch.LeafDark));
            kit.Blob(new Vector3(0.3f, 5.8f, 0.2f), new Vector3(3.0f, 2.0f, 2.8f), 2, 0.14f, 36, direction => LeafPaint(direction, Swatch.LeafLight));
            Vector3[] flowers = { new Vector3(3.6f, 4.6f, 3.2f), new Vector3(-2.8f, 5.2f, 2.6f), new Vector3(5.6f, 2.4f, -1.4f), new Vector3(-5.2f, 3.6f, 1.8f), new Vector3(1.4f, 6.8f, 1.8f), new Vector3(-1.6f, 6.2f, -2.4f), new Vector3(2.2f, 1.6f, 4.4f) };
            for (int i = 0; i < flowers.Length; i++)
            {
                kit.Blob(flowers[i], new Vector3(0.45f, 0.3f, 0.45f), 0, 0.1f, 60 + i, i % 2 == 0 ? Swatch.ClothPink : Swatch.Berry);
                kit.Blob(flowers[i] + Vector3.up * 0.2f, new Vector3(0.15f, 0.12f, 0.15f), 0, 0f, 70 + i, Swatch.ClothYellow);
            }
            Vector3[] nuts = { new Vector3(1.8f, 0.6f, 2.6f), new Vector3(-2.2f, 0.7f, 2.2f), new Vector3(2.8f, 0.4f, -1.8f) };
            for (int i = 0; i < nuts.Length; i++) kit.Blob(nuts[i], new Vector3(0.55f, 0.6f, 0.55f), 1, 0.08f, 80 + i, Swatch.WoodDark);
            return kit;
        }

        static Swatch LeafPaint(Vector3 direction, Swatch main)
        {
            if (direction.y > 0.55f) return Swatch.LeafLight;
            if (direction.y < -0.45f) return Swatch.LeafDark;
            return main;
        }

        public static MeshKit TreeArm(float side)
        {
            var kit = new MeshKit();
            var elbow = new Vector3(side * 1.6f, -4.6f, 0.5f);
            Tapered(kit, Vector3.zero, elbow, new Vector2(1.05f, 0.85f), 7, Swatch.TreantBark);
            kit.Blob(new Vector3(side * 0.6f, 0.6f, 0f), new Vector3(1.4f, 0.8f, 1.2f), 1, 0.15f, 37, Swatch.LeafMid);
            kit.Blob(elbow, new Vector3(0.95f, 0.95f, 0.95f), 1, 0.1f, 38, Swatch.BarkDark);
            Limb(kit, new Vector3(side * 0.9f, -2.4f, 0.6f), new Vector3(side * 1.8f, -2.0f, 1.4f), 0.28f, Swatch.BarkDark);
            kit.Blob(new Vector3(side * 1.9f, -1.9f, 1.5f), new Vector3(0.5f, 0.35f, 0.45f), 0, 0.2f, 39, Swatch.LeafLight);
            return kit;
        }

        public static MeshKit TreeForearm(float side)
        {
            var kit = new MeshKit();
            var wrist = new Vector3(side * 0.5f, -4.0f, 1.2f);
            Tapered(kit, Vector3.zero, wrist, new Vector2(0.85f, 0.65f), 7, Swatch.TreantBark);
            kit.Blob(wrist, new Vector3(0.75f, 0.6f, 0.75f), 1, 0.1f, 40, Swatch.BarkDark);
            Vector3[] fingers = { new Vector3(side * 0.5f, -1f, 0.6f), new Vector3(side * 0.1f, -1f, 0.9f), new Vector3(-side * 0.3f, -1f, 0.7f), new Vector3(side * 0.9f, -0.4f, 0.8f) };
            for (int i = 0; i < fingers.Length; i++)
            {
                Tapered(kit, wrist, wrist + fingers[i].normalized * (i == 3 ? 1.6f : 2.3f), new Vector2(0.38f, 0.06f), 5, Swatch.BarkDark);
            }
            kit.Blob(wrist + new Vector3(side * 0.3f, 0.6f, 0.2f), new Vector3(0.6f, 0.4f, 0.5f), 0, 0.2f, 41, Swatch.LeafMid);
            return kit;
        }

        public static MeshKit TreeLeg(float side)
        {
            var kit = new MeshKit();
            var ankle = new Vector3(side * 0.3f, -5.2f, 0.1f);
            Tapered(kit, Vector3.zero, ankle, new Vector2(1.4f, 1.15f), 8, Swatch.TreantBark);
            kit.Blob(new Vector3(side * 0.15f, -2.6f, 0.7f), new Vector3(0.9f, 0.7f, 0.6f), 1, 0.2f, 42, Swatch.TreantMoss);
            kit.Blob(ankle, new Vector3(1.3f, 0.8f, 1.3f), 1, 0.1f, 43, Swatch.BarkDark);
            Vector3[] toes = { new Vector3(0f, -6.35f, 2.6f), new Vector3(side * 1.8f, -6.35f, 2.0f), new Vector3(side * 2.4f, -6.35f, 0f), new Vector3(side * 0.5f, -6.35f, -2.2f), new Vector3(-side * 0.8f, -6.35f, 2.2f) };
            for (int i = 0; i < toes.Length; i++)
            {
                Tapered(kit, ankle, toes[i], new Vector2(0.75f, 0.12f), 6, Swatch.BarkDark);
            }
            return kit;
        }

        public static MeshKit Sapling()
        {
            var kit = new MeshKit();
            Tapered(kit, new Vector3(0f, 0.35f, 0f), new Vector3(0f, 1.45f, 0f), new Vector2(0.24f, 0.17f), 6, Swatch.TreantBark);
            kit.Blob(new Vector3(0f, 1.78f, 0f), new Vector3(0.6f, 0.45f, 0.55f), 1, 0.15f, 44, direction => LeafPaint(direction, Swatch.LeafMid));
            kit.Blob(new Vector3(0.3f, 2.05f, -0.1f), new Vector3(0.3f, 0.25f, 0.3f), 1, 0.15f, 45, Swatch.LeafLight);
            kit.Box(new Vector3(0f, 1.18f, 0.2f), new Vector3(0.34f, 0.12f, 0.06f), Swatch.EyeBlack);
            kit.Box(new Vector3(-0.08f, 1.18f, 0.23f), new Vector3(0.08f, 0.07f, 0.03f), Swatch.Poison);
            kit.Box(new Vector3(0.08f, 1.18f, 0.23f), new Vector3(0.08f, 0.07f, 0.03f), Swatch.Poison);
            kit.Box(new Vector3(0f, 0.95f, 0.21f), new Vector3(0.18f, 0.06f, 0.03f), Swatch.EyeBlack);
            for (int i = 0; i < 3; i++)
            {
                float angle = (i * 120f + 30f) * Mathf.Deg2Rad;
                Tapered(kit, new Vector3(0f, 0.5f, 0f), new Vector3(Mathf.Sin(angle) * 0.45f, 0f, Mathf.Cos(angle) * 0.45f), new Vector2(0.12f, 0.04f), 5, Swatch.BarkDark);
            }
            Tapered(kit, new Vector3(0.18f, 1.15f, 0f), new Vector3(0.6f, 1.35f, 0.15f), new Vector2(0.07f, 0.02f), 4, Swatch.BarkDark);
            Tapered(kit, new Vector3(-0.18f, 1.1f, 0f), new Vector3(-0.55f, 1.4f, 0.1f), new Vector2(0.07f, 0.02f), 4, Swatch.BarkDark);
            kit.Blob(new Vector3(0.62f, 1.38f, 0.15f), new Vector3(0.12f, 0.08f, 0.1f), 0, 0f, 46, Swatch.LeafLight);
            return kit;
        }

        public static MeshKit ChestBody()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.4f, 0f), new Vector3(1.8f, 0.8f, 1.1f), Swatch.Gold);
            kit.Box(new Vector3(0f, 0.04f, 0f), new Vector3(1.86f, 0.08f, 1.16f), Swatch.ScorpionAmber);
            kit.Box(new Vector3(0f, 0.76f, 0f), new Vector3(1.84f, 0.07f, 1.14f), Swatch.ScorpionAmber);
            float[] bands = { -0.85f, -0.3f, 0.3f, 0.85f };
            for (int i = 0; i < bands.Length; i++) kit.Box(new Vector3(bands[i], 0.4f, 0f), new Vector3(0.1f, 0.82f, 1.14f), Swatch.Coin);
            kit.Box(new Vector3(0f, 0.55f, 0.57f), new Vector3(0.34f, 0.42f, 0.06f), Swatch.Coin);
            kit.Box(new Vector3(0f, 0.5f, 0.6f), new Vector3(0.07f, 0.14f, 0.02f), Swatch.EyeBlack);
            kit.Box(new Vector3(0f, 0.4f, 0f), new Vector3(1.7f, 0.7f, 1.0f), Swatch.ClothRed);
            return kit;
        }

        public static MeshKit ChestLid()
        {
            var kit = new MeshKit();
            HalfCylinderX(kit, new Vector3(0f, 0f, 0.55f), 0.55f, 1.8f, Swatch.Gold);
            float[] bands = { -0.85f, -0.3f, 0.3f, 0.85f };
            for (int i = 0; i < bands.Length; i++) HalfCylinderX(kit, new Vector3(bands[i], 0f, 0.55f), 0.58f, 0.1f, Swatch.Coin);
            kit.Box(new Vector3(0f, 0.05f, 1.1f), new Vector3(0.3f, 0.2f, 0.06f), Swatch.Coin);
            return kit;
        }

        public static MeshKit ChestGems()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.62f, 0.62f), Quaternion.Euler(0f, 0f, 45f), new Vector3(0.14f, 0.14f, 0.05f), Swatch.Red);
            kit.Box(new Vector3(-0.92f, 0.45f, 0f), Quaternion.Euler(45f, 0f, 0f), new Vector3(0.05f, 0.16f, 0.16f), Swatch.Magic);
            kit.Box(new Vector3(0.92f, 0.45f, 0f), Quaternion.Euler(45f, 0f, 0f), new Vector3(0.05f, 0.16f, 0.16f), Swatch.Magic);
            return kit;
        }

        public static MeshKit ChestLidGems()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.56f, 0.55f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.22f, 0.12f, 0.22f), Swatch.Xp);
            kit.Box(new Vector3(-0.6f, 0.48f, 0.8f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.12f, 0.08f, 0.12f), Swatch.Red);
            kit.Box(new Vector3(0.6f, 0.48f, 0.8f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.12f, 0.08f, 0.12f), Swatch.Red);
            return kit;
        }

        public static MeshKit Beam()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.55f, 0.2f, 30f, 8, Swatch.White);
            return kit;
        }

        public static MeshKit Relic(string bossId)
        {
            var kit = new MeshKit();
            switch (bossId)
            {
                case "rei_gosma":
                    RelicCrown(kit);
                    break;
                case "caranguejo_colossal":
                    RelicShell(kit);
                    break;
                case "arvore_ancia":
                    RelicSeed(kit);
                    break;
                case "yeti_tita":
                    RelicHeart(kit);
                    break;
                case "lobo_alfa":
                    RelicMoon(kit);
                    break;
                case "golem_gelo":
                    RelicCore(kit);
                    break;
                case "escorpiao_imperador":
                    RelicStinger(kit);
                    break;
                case "verme_areia":
                    RelicTooth(kit);
                    break;
                case "mecha_bandido":
                    RelicEngine(kit);
                    break;
                default:
                    RelicEye(kit);
                    break;
            }
            return kit;
        }

        static void RelicCrown(MeshKit kit)
        {
            kit.matrix = Matrix4x4.Rotate(Quaternion.Euler(0f, 22.5f, 0f));
            kit.Prism(Vector3.zero, 0.22f, 0.25f, 0.14f, 8, Swatch.Gold);
            for (int i = 0; i < 8; i++)
            {
                float angle = (i * 45f + 22.5f) * Mathf.Deg2Rad;
                Cone(kit, new Vector3(Mathf.Cos(angle) * 0.23f, 0.13f, Mathf.Sin(angle) * 0.23f), Vector3.up, 0.04f, 0.12f, Swatch.Gold);
            }
            kit.matrix = Matrix4x4.identity;
            kit.Blob(new Vector3(0f, 0.09f, 0f), new Vector3(0.2f, 0.1f, 0.2f), 1, 0.05f, 3, Swatch.SlimeLight);
            kit.Box(new Vector3(0f, 0.07f, 0.245f), Quaternion.Euler(0f, 0f, 45f), new Vector3(0.07f, 0.07f, 0.03f), Swatch.Red);
            kit.Blob(new Vector3(0.18f, -0.02f, 0.14f), new Vector3(0.05f, 0.08f, 0.05f), 0, 0f, 4, Swatch.SlimeLight);
            kit.Blob(new Vector3(-0.2f, 0f, -0.08f), new Vector3(0.04f, 0.06f, 0.04f), 0, 0f, 5, Swatch.SlimeDark);
        }

        static void RelicShell(MeshKit kit)
        {
            kit.Blob(new Vector3(0f, 0.12f, 0f), new Vector3(0.3f, 0.14f, 0.24f), 2, 0.05f, 6, CrabPaint);
            for (int k = -2; k <= 2; k++)
            {
                float angle = k * 25f * Mathf.Deg2Rad;
                Cone(kit, new Vector3(Mathf.Sin(angle) * 0.28f, 0.1f, Mathf.Cos(angle) * 0.22f), new Vector3(Mathf.Sin(angle), 0.3f, Mathf.Cos(angle)), 0.04f, 0.1f, Swatch.CrabShell);
            }
            kit.Prism(new Vector3(-0.08f, 0.24f, -0.05f), 0.04f, 0.02f, 0.05f, 6, Swatch.White);
            kit.Prism(new Vector3(0.06f, 0.25f, -0.08f), 0.035f, 0.02f, 0.05f, 6, Swatch.White);
        }

        static void RelicSeed(MeshKit kit)
        {
            kit.Blob(new Vector3(0f, 0.18f, 0f), new Vector3(0.17f, 0.22f, 0.15f), 2, 0.05f, 7, Swatch.TreantBark);
            kit.Box(new Vector3(0f, 0.18f, 0.14f), new Vector3(0.03f, 0.3f, 0.04f), Swatch.Poison);
            kit.Box(new Vector3(0.1f, 0.2f, 0.1f), Quaternion.Euler(0f, 45f, 20f), new Vector3(0.025f, 0.2f, 0.03f), Swatch.Poison);
            Tapered(kit, new Vector3(0f, 0.38f, 0f), new Vector3(0.03f, 0.55f, 0f), new Vector2(0.025f, 0.015f), 5, Swatch.LeafMid);
            kit.Blob(new Vector3(0.08f, 0.56f, 0f), new Vector3(0.08f, 0.025f, 0.05f), 0, 0f, 8, Swatch.LeafLight);
            kit.Blob(new Vector3(-0.06f, 0.52f, 0.02f), new Vector3(0.07f, 0.02f, 0.045f), 0, 0f, 9, Swatch.LeafMid);
        }

        static void RelicHeart(MeshKit kit)
        {
            kit.Blob(new Vector3(-0.09f, 0.3f, 0f), new Vector3(0.14f, 0.13f, 0.12f), 1, 0.05f, 10, Swatch.Ice);
            kit.Blob(new Vector3(0.09f, 0.3f, 0f), new Vector3(0.14f, 0.13f, 0.12f), 1, 0.05f, 11, Swatch.Ice);
            Tapered(kit, new Vector3(0f, 0.26f, 0f), new Vector3(0f, 0.02f, 0f), new Vector2(0.2f, 0.02f), 7, Swatch.IceDark);
            Cone(kit, new Vector3(0.1f, 0.38f, 0.02f), new Vector3(0.4f, 1f, 0.2f), 0.04f, 0.14f, Swatch.Frost);
            Cone(kit, new Vector3(-0.12f, 0.36f, -0.02f), new Vector3(-0.5f, 1f, 0f), 0.035f, 0.12f, Swatch.Frost);
            kit.Blob(new Vector3(0f, 0.28f, 0.1f), new Vector3(0.05f, 0.05f, 0.03f), 0, 0f, 12, Swatch.YetiFur);
        }

        static void RelicMoon(MeshKit kit)
        {
            for (int i = 0; i < 9; i++)
            {
                float a0 = Mathf.Lerp(-150f, 150f, i / 9f) * Mathf.Deg2Rad;
                float a1 = Mathf.Lerp(-150f, 150f, (i + 1) / 9f) * Mathf.Deg2Rad;
                float t0 = 1f - Mathf.Abs(i - 4f) / 5f;
                Limb(kit, new Vector3(Mathf.Sin(a0) * 0.2f, 0.25f + Mathf.Cos(a0) * 0.2f, 0f), new Vector3(Mathf.Sin(a1) * 0.2f, 0.25f + Mathf.Cos(a1) * 0.2f, 0f), 0.03f + t0 * 0.05f, Swatch.GhostBlue);
            }
            Cone(kit, new Vector3(0f, 0.12f, 0f), Vector3.down, 0.045f, 0.12f, Swatch.Bone);
            kit.Prism(new Vector3(0f, 0.43f, 0f), 0.03f, 0.03f, 0.05f, 6, Swatch.Leather);
            kit.Box(new Vector3(0f, 0.25f, 0.03f), new Vector3(0.06f, 0.06f, 0.02f), Swatch.WolfGray);
        }

        static void RelicCore(MeshKit kit)
        {
            Tapered(kit, new Vector3(0f, 0.2f, 0f), new Vector3(0f, 0.45f, 0f), new Vector2(0.15f, 0f), 6, Swatch.Crystal);
            Tapered(kit, new Vector3(0f, 0.2f, 0f), new Vector3(0f, 0.02f, 0f), new Vector2(0.15f, 0f), 6, Swatch.Ice);
            kit.matrix = Matrix4x4.TRS(new Vector3(0f, 0.22f, 0f), Quaternion.Euler(70f, 0f, 20f), Vector3.one);
            Annulus(kit, 0.22f, 0.25f, 24, 0f, Swatch.Frost);
            kit.matrix = Matrix4x4.identity;
        }

        static void RelicStinger(MeshKit kit)
        {
            Vector3 previous = new Vector3(-0.18f, 0.05f, 0f);
            for (int i = 1; i <= 5; i++)
            {
                float t = i / 5f;
                var next = new Vector3(-0.18f + t * 0.3f, 0.05f + Mathf.Sin(t * 2.4f) * 0.35f, 0f);
                kit.Blob(next, new Vector3(0.07f, 0.06f, 0.06f) * (1.2f - t * 0.4f), 0, 0.05f, 13 + i, Swatch.Gold);
                Limb(kit, previous, next, 0.07f - t * 0.03f, Swatch.ScorpionAmber);
                previous = next;
            }
            Cone(kit, previous, new Vector3(0.6f, -0.6f, 0f), 0.05f, 0.16f, Swatch.Poison);
        }

        static void RelicTooth(MeshKit kit)
        {
            kit.Blob(new Vector3(0f, 0.06f, 0f), new Vector3(0.12f, 0.07f, 0.1f), 1, 0.1f, 19, Swatch.WormDark);
            Vector3 previous = new Vector3(0f, 0.08f, 0f);
            for (int i = 1; i <= 4; i++)
            {
                float t = i / 4f;
                var next = new Vector3(Mathf.Sin(t * 1.2f) * 0.12f, 0.08f + t * 0.42f, 0f);
                Tapered(kit, previous, next, new Vector2(0.1f * (1.1f - t * 0.8f), 0.1f * (1.1f - (t + 0.25f) * 0.8f)), 6, Swatch.Bone);
                previous = next;
            }
        }

        static void RelicEngine(MeshKit kit)
        {
            kit.Box(new Vector3(0f, 0.12f, 0f), new Vector3(0.36f, 0.22f, 0.26f), Swatch.MechaGray);
            kit.Box(new Vector3(0f, 0.25f, 0f), new Vector3(0.3f, 0.06f, 0.2f), Swatch.MechaYellow);
            for (int i = 0; i < 3; i++) kit.Prism(new Vector3(-0.1f + i * 0.1f, 0.28f, 0f), 0.04f, 0.04f, 0.12f, 6, Swatch.MetalLight);
            kit.Prism(new Vector3(0.15f, 0.2f, -0.1f), 0.03f, 0.04f, 0.22f, 6, Swatch.MetalDark);
            kit.Box(new Vector3(0f, 0.12f, 0.135f), new Vector3(0.14f, 0.1f, 0.02f), Swatch.Fire);
            kit.Box(new Vector3(-0.19f, 0.12f, 0f), new Vector3(0.02f, 0.16f, 0.16f), Swatch.Hazard);
        }

        static void RelicEye(MeshKit kit)
        {
            kit.matrix = Matrix4x4.TRS(new Vector3(0f, 0.27f, 0f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(new Vector3(0f, -0.03f, 0f), 0.25f, 0.25f, 0.06f, 12, Swatch.Gold);
            kit.Prism(new Vector3(0f, 0.03f, 0f), 0.2f, 0.2f, 0.01f, 12, Swatch.LichPurple);
            kit.matrix = Matrix4x4.identity;
            kit.Blob(new Vector3(0f, 0.28f, 0.05f), new Vector3(0.12f, 0.07f, 0.03f), 1, 0f, 20, Swatch.EyeWhite);
            kit.Blob(new Vector3(0f, 0.28f, 0.07f), new Vector3(0.05f, 0.05f, 0.02f), 0, 0f, 21, Swatch.LichGlow);
            Limb(kit, new Vector3(0.02f, 0.2f, 0.06f), new Vector3(0.05f, 0.1f, 0.06f), 0.025f, Swatch.LichGlow);
            Limb(kit, new Vector3(-0.08f, 0.21f, 0.06f), new Vector3(-0.16f, 0.15f, 0.06f), 0.02f, Swatch.LichGlow);
        }
    }
}
