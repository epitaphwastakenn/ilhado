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

        static Vector3 Ring(float radius, int index, int segments, float y)
        {
            float angle = index * Mathf.PI * 2f / segments;
            return new Vector3(Mathf.Sin(angle) * radius, y, Mathf.Cos(angle) * radius);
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

        static Swatch CrabPaint(Vector3 direction)
        {
            if (direction.y < -0.5f) return Swatch.SandWet;
            if (direction.y < -0.15f) return Swatch.CrabShell;
            if (direction.y > 0.4f && Mathf.Sin(direction.x * 9f) * Mathf.Sin(direction.z * 7f) > 0.55f) return Swatch.CrabShell;
            return Swatch.CrabRed;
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
                case "rei_oco":
                    BlenderModel.Load("CHEFOES/reliquia_rei_oco").AddTo(kit);
                    break;
                case "mecha_bandido":
                    RelicEngine(kit);
                    break;
                case "galeao_maldito":
                    BlenderModel.Load("CHEFOES/galeao_itens").Part("Bussola").AddTo(kit, Vector3.zero);
                    break;
                case "cervo_boreal":
                    BlenderModel.Load("CHEFOES/cervo_reliquia").AddTo(kit);
                    break;
                case "dragao_geodo":
                    RelicHeart(kit);
                    break;
                case "medusa_lume":
                    BlenderModel.Load("CHEFOES/medusa_reliquia").AddTo(kit);
                    break;
                case "fortaleza_viva":
                    BlenderModel.Load("CHEFOES/reliquia_fortaleza_viva").AddTo(kit);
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
