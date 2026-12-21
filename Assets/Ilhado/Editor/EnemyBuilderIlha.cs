using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        static void BuildNightCreatures()
        {
            BuildCocoBomba();
            BuildMorcegao();
            BuildCaranguejoEscudeiro();
            BuildSapoCuspidor();
            BuildAranhaGelo();
            BuildBonecoNeve();
            BuildAssombracao();
            BuildDuendeCorneteiro();
            BuildFormigaLeao();
            BuildFenecoLadrao();
            BuildEscaravelho();
            BuildJarroMaldito();
        }

        static void BuildCocoBomba()
        {
            var kit = new MeshKit();
            Vector3 middle = new Vector3(0f, 0.66f, -0.04f);
            kit.matrix = Matrix4x4.TRS(middle, Quaternion.Euler(-14f, 0f, 0f), Vector3.one);
            kit.Blob(Vector3.zero, new Vector3(0.43f, 0.45f, 0.43f), 2, 0.025f, 201, d => Mathf.Sin(Mathf.Atan2(d.x, d.z) * 9f) > 0.45f ? Swatch.WoodLight : d.y < -0.55f ? Swatch.RootDark : Mathf.Sin(Mathf.Atan2(d.x, d.z) * 5f + d.y * 6f) > 0.75f ? Swatch.RoofShingle : Swatch.WoodDark);
            for (int i = 0; i < 11; i++)
            {
                float angle = i * 137.5f * Mathf.Deg2Rad;
                float reach = 0.28f + i % 3 * 0.06f;
                var foot = new Vector3(Mathf.Cos(angle) * reach, 0.36f - i % 3 * 0.05f, Mathf.Sin(angle) * reach);
                Cone(kit, foot, new Vector3(Mathf.Cos(angle), 0.55f, Mathf.Sin(angle)), 0.035f, 0.17f, i % 2 == 0 ? Swatch.WoodLight : Swatch.Rope);
            }
            kit.Prism(new Vector3(0f, 0.4f, 0f), 0.1f, 0.06f, 0.14f, 7, Swatch.RoofShingle);
            for (int i = 0; i < 4; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, i * 90f + 35f, 0f);
                Vector3 side = turn * Vector3.right;
                Vector3 ahead = turn * Vector3.forward;
                Vector3 root = new Vector3(0f, 0.5f, 0f);
                Vector3 bend = root + ahead * 0.2f + Vector3.up * (0.2f - i % 2 * 0.05f);
                Vector3 tip = root + ahead * 0.46f + Vector3.up * (0.08f - i % 2 * 0.06f);
                Sheet(kit, Swatch.LeafLight, Swatch.LeafDark, Vector3.up, root, bend - side * 0.07f, bend + side * 0.07f);
                Sheet(kit, Swatch.LeafMid, Swatch.LeafDark, Vector3.up, bend - side * 0.07f, tip, bend + side * 0.07f);
            }
            kit.matrix = Matrix4x4.identity;
            kit.Blob(new Vector3(0f, 0.36f, 0.12f), new Vector3(0.3f, 0.16f, 0.32f), 1, 0.05f, 202, d => d.y > 0.2f ? Swatch.CrabRed : Swatch.RoofTile);
            kit.Blob(new Vector3(0f, 0.42f, 0.37f), new Vector3(0.21f, 0.14f, 0.14f), 1, 0.04f, 203, Swatch.CrabRed);
            kit.Box(new Vector3(0f, 0.36f, 0.5f), new Vector3(0.16f, 0.045f, 0.05f), Swatch.CharMouth);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.045f, 0.375f, 0.515f), new Vector3(0.035f, 0.04f, 0.03f), Swatch.CharTeeth);
                Tapered(kit, new Vector3(side * 0.1f, 0.5f, 0.42f), new Vector3(side * 0.15f, 0.68f, 0.5f), 0.035f, 0.028f, 5, Swatch.CrabRed);
                if (eyeShine == null) eyeShine = new MeshKit();
                GlowEye(eyeShine, kit, new Vector3(side * 0.155f, 0.73f, 0.52f), new Vector3(0.082f, 0.095f, 0.082f), Vector3.forward, Swatch.Gold);
                kit.Box(new Vector3(side * 0.15f, 0.82f, 0.55f), Quaternion.Euler(12f, 0f, side * 24f), new Vector3(0.16f, 0.04f, 0.1f), Swatch.CrabShell);
                Tapered(kit, new Vector3(side * 0.24f, 0.36f, 0.3f), new Vector3(side * 0.36f, 0.33f, 0.5f), 0.055f, 0.045f, 6, Swatch.CrabRed);
                kit.Blob(new Vector3(side * 0.34f, 0.36f, 0.6f), new Vector3(0.085f, 0.07f, 0.12f), 1, 0.05f, 204 + side, Swatch.CrabShell);
                Cone(kit, new Vector3(side * 0.37f, 0.38f, 0.68f), new Vector3(-side * 0.2f, 0.1f, 1f), 0.032f, 0.15f, Swatch.CrabRed);
                Cone(kit, new Vector3(side * 0.3f, 0.35f, 0.68f), new Vector3(side * 0.1f, 0f, 1f), 0.028f, 0.12f, Swatch.CrabRed);
                for (int i = 0; i < 3; i++)
                {
                    float z = 0.18f - i * 0.2f;
                    var hip = new Vector3(side * 0.24f, 0.33f, z);
                    var knee = new Vector3(side * 0.46f, 0.4f, z + (1 - i) * 0.06f);
                    var foot = new Vector3(side * 0.56f, 0f, z + (1 - i) * 0.13f);
                    MeshKit leg = CrawlJoint(hip, side * (i % 2 == 0 ? 1 : -1), 34f);
                    Tapered(leg, hip, knee, 0.055f, 0.045f, 5, Swatch.CrabRed);
                    leg.Blob(knee, Vector3.one * 0.052f, 0, 0f, 206, Swatch.CrabShell);
                    Tapered(leg, knee, foot, 0.045f, 0.012f, 5, Swatch.CrabShell);
                }
            }
            LimbKit core = AddLimb("nucleo", middle);
            core.shine.matrix = Matrix4x4.Rotate(Quaternion.Euler(-14f, 0f, 0f));
            for (int i = 0; i < 7; i++) Crack(core.shine, 0.425f, i * 51.4f + 12f, i % 2 == 0 ? 58f : 30f, 4 + i % 2, i);
            Enemy enemy = NewEnemy("CocoBomba", 0.42f, 1.05f);
            AddVisual(enemy, SaveMesh(kit, "CocoBomba"), null);
            Body(enemy, "coco_bomba", "Coco-Bomba", 34f, 5f, 9f);
            Melee(enemy, 0.9f, 0.3f, 1.2f, 1f, 1f);
            Reward(enemy, 2, 4, "ilha", DropOf("polvora", 1, 2, 0.4f));
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headCenter = new Vector3(0f, 0.6f, 0.46f);
            enemy.headRadius = 0.24f;
            enemy.aggroRange = 28f;
            enemy.acceleration = 26f;
            enemy.turnSharpness = 11f;
            enemy.knockbackScale = 1f;
            enemy.jumpSpeed = 6.5f;
            EnemyAnimator animator = Look(enemy, 0.05f, 0.62f, 0.09f, 1f);
            Sounds(animator, SfxId.BugChitter, 0.9f, 7f, SfxId.EnemyAttack, SfxId.Kill);
            animator.windupLean = 0f;
            GameObject death = DeathVfx("CocoBombaMorte", Swatch.WoodDark, Swatch.WoodLight, 14, 0.2f, 6f);
            AddBits(death, Swatch.White, Swatch.MushroomCream, 8, 0.18f, 6f);
            Effects(enemy, HitVfx("CocoBombaAcerto", Swatch.WoodLight, Swatch.CrabRed), SaveVfx(death, 0.9f));
            Behave<EnemyBehaviourBomb>(enemy);
            SaveEnemy(enemy, "CocoBomba");
        }

        static void Crack(MeshKit kit, float radius, float heading, float top, int steps, int seed)
        {
            var random = new System.Random(seed * 31 + 5);
            Vector3 last = OnSphere(radius, heading, top);
            float bearing = heading;
            for (int i = 1; i <= steps; i++)
            {
                bearing += (i % 2 == 0 ? -1f : 1f) * (9f + (float)random.NextDouble() * 13f);
                Vector3 next = OnSphere(radius, bearing, top - i * 19f);
                Vector3 along = next - last;
                Vector3 outward = ((next + last) * 0.5f).normalized;
                float width = Mathf.Lerp(0.05f, 0.018f, i / (float)steps);
                kit.Box((next + last) * 0.5f, Quaternion.LookRotation(along, outward), new Vector3(width, 0.03f, along.magnitude * 1.12f), i % 2 == 0 ? Swatch.Fire : Swatch.HotSpark);
                last = next;
            }
        }

        static Vector3 OnSphere(float radius, float heading, float latitude)
        {
            float flat = Mathf.Cos(latitude * Mathf.Deg2Rad);
            return new Vector3(Mathf.Sin(heading * Mathf.Deg2Rad) * flat, Mathf.Sin(latitude * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad) * flat) * radius;
        }

        static void BuildMorcegao()
        {
            var kit = new MeshKit();
            const float y = 0.5f;
            Swatch fur = Swatch.RootDark;
            Swatch light = Swatch.LogLight;
            Vector3[] spine = { new Vector3(0f, y - 0.1f, -0.44f), new Vector3(0f, y - 0.04f, -0.28f), new Vector3(0f, y, -0.04f), new Vector3(0f, y + 0.03f, 0.2f), new Vector3(0f, y + 0.05f, 0.36f) };
            Vector2[] width = { new Vector2(0.04f, 0.04f), new Vector2(0.15f, 0.14f), new Vector2(0.23f, 0.21f), new Vector2(0.21f, 0.2f), new Vector2(0.12f, 0.12f) };
            Loft(kit, spine, width, 8, (along, angle) => angle > 200f && angle < 340f ? light : fur);
            for (int i = 0; i < 7; i++)
            {
                float angle = -60f + i * 20f;
                var direction = new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad), Mathf.Cos(angle * Mathf.Deg2Rad), -0.5f);
                Cone(kit, new Vector3(0f, y + 0.02f, 0.18f) + Vector3.Scale(direction, new Vector3(0.18f, 0.17f, 0f)), direction, 0.06f, 0.15f, i % 2 == 0 ? Swatch.Rust : Swatch.BarkDark);
            }
            Vector3 head = new Vector3(0f, y + 0.1f, 0.44f);
            kit.Blob(head, new Vector3(0.19f, 0.17f, 0.18f), 1, 0.04f, 211, d => d.y > 0.3f ? Swatch.BarkDark : fur);
            Tapered(kit, head + new Vector3(0f, -0.04f, 0.1f), head + new Vector3(0f, -0.05f, 0.23f), 0.09f, 0.062f, 6, light);
            kit.Box(head + new Vector3(0f, 0.005f, 0.24f), new Vector3(0.085f, 0.05f, 0.035f), Swatch.CharMouth);
            kit.Box(head + new Vector3(0f, -0.105f, 0.19f), new Vector3(0.12f, 0.02f, 0.1f), Swatch.CharMouth);
            for (int side = -1; side <= 1; side += 2)
            {
                Cone(kit, head + new Vector3(side * 0.045f, -0.09f, 0.22f), Vector3.down, 0.018f, 0.075f, Swatch.CharTeeth);
                Vector3 ear = head + new Vector3(side * 0.1f, 0.1f, -0.02f);
                Vector3 tip = ear + new Vector3(side * 0.13f, 0.34f, -0.05f);
                Sheet(kit, Swatch.CharBlush, fur, new Vector3(-side * 0.3f, 0.1f, 1f), ear + new Vector3(-side * 0.07f, 0f, 0.05f), ear + new Vector3(side * 0.02f, 0.17f, 0.06f), tip, ear + new Vector3(side * 0.15f, 0.12f, 0f), ear + new Vector3(side * 0.09f, -0.03f, 0f));
                Tapered(kit, ear + new Vector3(-side * 0.07f, 0f, 0.03f), tip, 0.03f, 0.012f, 5, Swatch.BarkDark);
                Tapered(kit, ear + new Vector3(side * 0.09f, -0.03f, 0f), tip, 0.03f, 0.012f, 5, Swatch.BarkDark);
                if (eyeShine == null) eyeShine = new MeshKit();
                GlowEye(eyeShine, kit, head + new Vector3(side * 0.095f, 0.035f, 0.13f), new Vector3(0.05f, 0.058f, 0.05f), new Vector3(side * 0.35f, 0.05f, 1f), Swatch.Fire);
                kit.Box(head + new Vector3(side * 0.09f, 0.095f, 0.15f), Quaternion.Euler(0f, 0f, side * 22f), new Vector3(0.11f, 0.025f, 0.05f), Swatch.BarkDark);
                Tapered(kit, new Vector3(side * 0.08f, y - 0.14f, -0.26f), new Vector3(side * 0.1f, y - 0.3f, -0.34f), 0.035f, 0.025f, 5, Swatch.BarkDark);
                for (int c = -1; c <= 1; c++) Cone(kit, new Vector3(side * 0.1f, y - 0.29f, -0.34f), new Vector3(c * 0.5f, -1f, 0.5f), 0.016f, 0.09f, Swatch.Bone);
                BatWing(side, y);
            }
            Enemy enemy = NewEnemy("Morcegao", 0.4f, 1f);
            AddVisual(enemy, SaveMesh(kit, "Morcegao"), null);
            AddHitBox(enemy, new Vector3(0f, 0.55f, 0f), new Vector3(1.7f, 0.5f, 0.9f));
            Body(enemy, "morcegao", "Morcegão", 38f, 6.4f, 12f);
            Melee(enemy, 1.2f, 0.75f, 2f, 0f, 3.5f);
            Reward(enemy, 3, 5, "ilha", DropOf("pano", 1, 2, 0.3f));
            enemy.moveStyle = MoveStyle.Fly;
            enemy.headCenter = new Vector3(0f, 0.62f, 0.48f);
            enemy.headRadius = 0.24f;
            enemy.aggroRange = 34f;
            enemy.patrolRadius = 9f;
            enemy.turnSharpness = 7f;
            enemy.jumpSpeed = 0f;
            enemy.knockbackScale = 0f;
            EnemyAnimator animator = Look(enemy, 0f, 1f, 0.06f, 0.9f);
            Sounds(animator, SfxId.BatScreech, 1.25f, 9f, SfxId.Whoosh, SfxId.Kill);
            animator.windupLean = 0f;
            animator.strikeLean = 0f;
            Effects(enemy, HitVfx("MorcegaoAcerto", Swatch.BarkDark, Swatch.Blood), SaveVfx(DeathVfx("MorcegaoMorte", Swatch.RootDark, Swatch.HullRed, 18, 0.2f, 5f), 0.9f));
            Behave<EnemyBehaviourDiver>(enemy);
            SaveEnemy(enemy, "Morcegao");
        }

        static void BatWing(int side, float y)
        {
            Vector3 shoulder = new Vector3(side * 0.17f, y + 0.08f, 0.16f);
            Vector3 elbow = new Vector3(side * 0.62f, y + 0.2f, 0.3f);
            Vector3 hipSide = new Vector3(side * 0.13f, y - 0.02f, -0.34f);
            Vector3 innerEdge = new Vector3(side * 0.42f, y + 0.02f, -0.26f);
            Vector3 elbowBack = new Vector3(side * 0.66f, y + 0.08f, -0.42f);
            LimbKit wing = AddLimb(side < 0 ? "asaE" : "asaD", shoulder);
            Tapered(wing.body, shoulder, elbow, 0.05f, 0.034f, 6, Swatch.BarkDark);
            wing.body.Blob(elbow, Vector3.one * 0.05f, 0, 0f, 212, Swatch.RootDark);
            Tapered(wing.body, elbow, elbowBack, 0.022f, 0.008f, 4, Swatch.BarkDark);
            Sheet(wing.body, Swatch.TimberRedDark, Swatch.CharMouth, Vector3.up, shoulder, elbow, elbowBack, innerEdge, hipSide);
            LimbKit tip = AddLimb(side < 0 ? "pontaE" : "pontaD", elbow, side < 0 ? "asaE" : "asaD");
            Vector3 hand = new Vector3(side * 0.98f, y + 0.26f, 0.36f);
            Vector3 first = new Vector3(side * 1.52f, y + 0.16f, 0.08f);
            Vector3 second = new Vector3(side * 1.36f, y + 0.08f, -0.34f);
            Vector3 third = new Vector3(side * 1f, y + 0.06f, -0.46f);
            Tapered(tip.body, elbow, hand, 0.036f, 0.026f, 6, Swatch.BarkDark);
            Tapered(tip.body, hand, first, 0.022f, 0.006f, 4, Swatch.BarkDark);
            Tapered(tip.body, hand, second, 0.02f, 0.006f, 4, Swatch.BarkDark);
            Tapered(tip.body, hand, third, 0.02f, 0.006f, 4, Swatch.BarkDark);
            Cone(tip.body, hand, new Vector3(side * 0.2f, 0.5f, 1f), 0.022f, 0.14f, Swatch.Bone);
            Vector3 scallopA = (first + second) * 0.5f + (hand - (first + second) * 0.5f) * 0.18f;
            Vector3 scallopB = (second + third) * 0.5f + (hand - (second + third) * 0.5f) * 0.18f;
            Vector3 scallopC = (third + elbowBack) * 0.5f + (elbow - (third + elbowBack) * 0.5f) * 0.16f;
            Sheet(tip.body, Swatch.TimberRedDark, Swatch.CharMouth, Vector3.up, hand, first, scallopA, second);
            Sheet(tip.body, Swatch.TimberRed, Swatch.CharMouth, Vector3.up, hand, second, scallopB, third);
            Sheet(tip.body, Swatch.TimberRedDark, Swatch.CharMouth, Vector3.up, elbow, hand, third, scallopC, elbowBack);
        }

        static void BuildCaranguejoEscudeiro()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.72f, -0.12f), new Vector3(0.72f, 0.34f, 0.56f), 2, 0.035f, 221, d => d.y < -0.25f ? Swatch.PlasterCream : d.y > 0.35f && Mathf.Sin(d.x * 8f) * Mathf.Sin(d.z * 7f + 1f) > 0.4f ? Swatch.WaterShallow : Swatch.RoofBlue);
            for (int i = 0; i < 7; i++)
            {
                float angle = (-90f + i * 30f) * Mathf.Deg2Rad;
                var out3 = new Vector3(Mathf.Sin(angle), 0.25f, -Mathf.Cos(angle));
                Cone(kit, new Vector3(Mathf.Sin(angle) * 0.62f, 0.78f, -0.12f - Mathf.Cos(angle) * 0.47f), out3, 0.085f, 0.24f, Swatch.ClothOrange);
            }
            for (int i = 0; i < 3; i++) kit.Blob(new Vector3(-0.28f + i * 0.28f, 1.02f - Mathf.Abs(i - 1) * 0.03f, -0.3f + i % 2 * 0.16f), new Vector3(0.1f, 0.06f, 0.1f), 0, 0.12f, 223 + i, Swatch.BlossomYellow);
            kit.Box(new Vector3(0f, 0.62f, 0.41f), new Vector3(0.34f, 0.13f, 0.06f), Swatch.CharMouth);
            for (int i = -1; i <= 1; i += 2) kit.Box(new Vector3(i * 0.08f, 0.6f, 0.45f), Quaternion.Euler(10f, 0f, i * 9f), new Vector3(0.12f, 0.2f, 0.05f), Swatch.PlasterCream);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 3; i++)
                {
                    float z = 0.12f - i * 0.28f;
                    var hip = new Vector3(side * 0.56f, 0.64f, z);
                    var knee = new Vector3(side * 0.95f, 0.86f, z + (1 - i) * 0.12f);
                    var foot = new Vector3(side * 1.16f, 0f, z + (1 - i) * 0.26f);
                    MeshKit leg = CrawlJoint(hip, side * (i % 2 == 0 ? 1 : -1), 24f);
                    Tapered(leg, hip, knee, 0.095f, 0.075f, 6, Swatch.RoofBlue);
                    leg.Blob(knee, Vector3.one * 0.09f, 0, 0f, 228, Swatch.ClothOrange);
                    Vector3 shin = Vector3.Lerp(knee, foot, 0.62f);
                    Tapered(leg, knee, shin, 0.075f, 0.05f, 6, Swatch.Stained);
                    Tapered(leg, shin, foot, 0.05f, 0.01f, 5, Swatch.ClothOrange);
                }
            }
            LimbKit eyes = AddLimb("olhos", new Vector3(0f, 0.95f, 0.26f));
            for (int side = -1; side <= 1; side += 2)
            {
                var stalk = new Vector3(side * 0.2f, 1.52f, 0.36f);
                Tapered(eyes.body, new Vector3(side * 0.14f, 0.9f, 0.26f), stalk, 0.06f, 0.04f, 6, Swatch.Stained);
                eyes.body.Prism(stalk + Vector3.up * -0.02f, 0.075f, 0.09f, 0.05f, 7, Swatch.ClothOrange);
                GlowEye(eyes.eyes, eyes.body, stalk + Vector3.up * 0.11f, new Vector3(0.1f, 0.12f, 0.1f), Vector3.forward, Swatch.EyeWhite);
            }
            CrabShield();
            LimbKit small = AddLimb("garra", new Vector3(-0.52f, 0.66f, 0.28f));
            Tapered(small.body, small.pivot, new Vector3(-0.68f, 0.62f, 0.56f), 0.085f, 0.07f, 6, Swatch.RoofBlue);
            small.body.Blob(new Vector3(-0.66f, 0.64f, 0.7f), new Vector3(0.12f, 0.11f, 0.16f), 1, 0.04f, 231, Swatch.ClothOrange);
            Cone(small.body, new Vector3(-0.72f, 0.67f, 0.82f), new Vector3(0.25f, 0.1f, 1f), 0.045f, 0.22f, Swatch.PlasterCream);
            Cone(small.body, new Vector3(-0.61f, 0.62f, 0.82f), new Vector3(-0.1f, 0f, 1f), 0.04f, 0.18f, Swatch.PlasterCream);
            Enemy enemy = NewEnemy("CaranguejoEscudeiro", 0.7f, 1.45f);
            AddVisual(enemy, SaveMesh(kit, "CaranguejoEscudeiro"), null);
            AddHitBox(enemy, new Vector3(0.1f, 0.78f, 0.35f), new Vector3(1.7f, 1.3f, 1.4f));
            AddHitBox(enemy, new Vector3(0f, 1.55f, 0.36f), new Vector3(0.62f, 0.4f, 0.3f));
            Body(enemy, "caranguejo_escudeiro", "Caranguejo Escudeiro", 130f, 3.1f, 24f);
            Melee(enemy, 2.2f, 0.8f, 1.6f, 0f, 7f);
            Reward(enemy, 6, 10, "ilha", DropOf("carne_crua", 1, 2, 0.7f), DropOf("metal", 1, 2, 0.25f));
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headCenter = new Vector3(0f, 1.63f, 0.38f);
            enemy.headRadius = 0.33f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 14f;
            enemy.turnSharpness = 2.1f;
            enemy.knockbackScale = 0.2f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 2f;
            EnemyAnimator animator = Look(enemy, 0.04f, 0.95f, 0.04f, 1.2f);
            Sounds(animator, SfxId.BugChitter, 0.6f, 9f, SfxId.Whoosh, SfxId.Kill);
            animator.windupLean = -7f;
            animator.strikeLean = 9f;
            animator.deathShake = 0.12f;
            GameObject death = DeathVfx("CaranguejoEscudeiroMorte", Swatch.RoofBlue, Swatch.ClothOrange, 26, 0.26f, 6f);
            AddBits(death, Swatch.PlasterCream, Swatch.WaterShallow, 8, 0.22f, 6f);
            Effects(enemy, HitVfx("CaranguejoEscudeiroAcerto", Swatch.Stained, Swatch.ClothOrange), SaveVfx(death, 1f));
            EnemyBehaviourShield shield = Behave<EnemyBehaviourShield>(enemy);
            shield.blockVfxPrefab = SaveVfx(Burst("EscudoFaisca", 0.32f, 9, 6f, 0.1f, Swatch.Flash, Swatch.HotSpark, 1.2f, 42f, 0.04f), 0.5f);
            shield.slamVfxPrefab = SaveVfx(Burst("EscudoPancada", 0.7f, 18, 5f, 0.4f, Swatch.Smoke, Swatch.Dirt, 0.6f, 84f, 0.9f), 0.9f);
            SaveEnemy(enemy, "CaranguejoEscudeiro");
        }

        static void CrabShield()
        {
            LimbKit claw = AddLimb("escudo", new Vector3(0.5f, 0.66f, 0.24f));
            Vector3 elbow = new Vector3(0.86f, 0.56f, 0.6f);
            Tapered(claw.body, claw.pivot, elbow, 0.13f, 0.12f, 7, Swatch.RoofBlue);
            claw.body.Blob(elbow, Vector3.one * 0.16f, 1, 0.04f, 224, Swatch.ClothOrange);
            Vector3 palm = new Vector3(0.36f, 0.68f, 0.84f);
            claw.body.Blob(palm, new Vector3(0.52f, 0.5f, 0.21f), 2, 0.018f, 225, d => d.z > 0.35f && d.x > 0.05f ? Swatch.ClothOrange : d.y < -0.45f ? Swatch.BlossomYellowDark : Swatch.Fire);
            for (int i = 0; i < 5; i++)
            {
                float angle = (-20f - i * 33f) * Mathf.Deg2Rad;
                Vector3 rim = palm + new Vector3(Mathf.Cos(angle) * 0.47f, Mathf.Sin(angle) * 0.45f, 0.02f);
                Cone(claw.body, rim, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0.2f), 0.065f, 0.17f, Swatch.PlasterCream);
            }
            for (int i = 0; i < 4; i++) claw.body.Blob(palm + new Vector3(0.24f - i * 0.16f, 0.2f - i % 2 * 0.17f, 0.17f - i * 0.004f), new Vector3(0.062f, 0.062f, 0.045f), 0, 0.1f, 226 + i, Swatch.PlasterCream);
            Vector3[] lower = { palm + new Vector3(-0.22f, -0.14f, 0f), palm + new Vector3(-0.52f, -0.24f, 0.03f), palm + new Vector3(-0.84f, -0.2f, 0.07f), palm + new Vector3(-1.08f, 0f, 0.1f) };
            Vector2[] lowerGirth = { new Vector2(0.17f, 0.27f), new Vector2(0.14f, 0.2f), new Vector2(0.1f, 0.13f), new Vector2(0.012f, 0.012f) };
            Loft(claw.body, lower, lowerGirth, 8, (along, angle) => along > 0.66f ? Swatch.PlasterCream : Swatch.ClothOrange);
            for (int i = 0; i < 4; i++) Cone(claw.body, Vector3.Lerp(lower[0], lower[2], 0.25f + i * 0.22f) + Vector3.up * (0.2f - i * 0.028f), new Vector3(-0.2f, 1f, 0f), 0.05f, 0.12f, Swatch.White);
            Vector3 hinge = palm + new Vector3(-0.02f, 0.34f, 0f);
            LimbKit finger = AddLimb("dedo", hinge, "escudo");
            finger.body.Blob(hinge, new Vector3(0.17f, 0.17f, 0.17f), 1, 0.03f, 229, Swatch.MushroomRed);
            Vector3[] upper = { hinge, palm + new Vector3(-0.32f, 0.5f, 0.02f), palm + new Vector3(-0.68f, 0.5f, 0.06f), palm + new Vector3(-0.98f, 0.34f, 0.1f), palm + new Vector3(-1.1f, 0.12f, 0.11f) };
            Vector2[] upperGirth = { new Vector2(0.15f, 0.17f), new Vector2(0.15f, 0.18f), new Vector2(0.125f, 0.145f), new Vector2(0.08f, 0.09f), new Vector2(0.01f, 0.01f) };
            Loft(finger.body, upper, upperGirth, 8, (along, angle) => along > 0.7f ? Swatch.PlasterCream : Swatch.MushroomRed);
            for (int i = 0; i < 4; i++) Cone(finger.body, Vector3.Lerp(upper[1], upper[2], i * 0.33f) + Vector3.down * (0.15f - i * 0.012f), new Vector3(-0.15f, -1f, 0f), 0.045f, 0.12f, Swatch.White);
        }

        static void BuildSapoCuspidor()
        {
            var kit = new MeshKit();
            Vector3[] spine = { new Vector3(0f, 0.3f, -0.62f), new Vector3(0f, 0.42f, -0.42f), new Vector3(0f, 0.56f, -0.08f), new Vector3(0f, 0.62f, 0.24f), new Vector3(0f, 0.6f, 0.46f), new Vector3(0f, 0.58f, 0.62f) };
            Vector2[] width = { new Vector2(0.12f, 0.1f), new Vector2(0.4f, 0.28f), new Vector2(0.56f, 0.4f), new Vector2(0.56f, 0.34f), new Vector2(0.46f, 0.2f), new Vector2(0.28f, 0.09f) };
            Loft(kit, spine, width, 12, (along, angle) => angle > 195f && angle < 345f ? Swatch.BirchLeaf : angle > 78f && angle < 102f ? Swatch.JungleLeafDark : Mathf.Sin(along * 19f + angle * 0.05f) > 0.72f ? Swatch.JungleLeafDark : Swatch.JungleLeafLight);
            int[] wart = { -34, 28, -12, 46, 8, -48, 20, -26 };
            for (int i = 0; i < wart.Length; i++)
            {
                float angle = wart[i] * Mathf.Deg2Rad;
                float z = -0.4f + i * 0.095f;
                kit.Blob(new Vector3(Mathf.Sin(angle) * 0.52f, 0.52f + Mathf.Cos(angle) * 0.4f + (z < -0.2f ? -0.08f : 0.01f), z), Vector3.one * (0.055f + i % 3 * 0.015f), 0, 0.1f, 240 + i, i % 2 == 0 ? Swatch.Poison : Swatch.CactusDark);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                var bulge = new Vector3(side * 0.27f, 0.93f, 0.34f);
                kit.Blob(bulge, new Vector3(0.15f, 0.13f, 0.15f), 1, 0.03f, 233 + side, Swatch.JungleLeafLight);
                if (eyeShine == null) eyeShine = new MeshKit();
                eyeShine.Blob(bulge + new Vector3(side * 0.03f, 0.03f, 0.06f), new Vector3(0.115f, 0.105f, 0.115f), 1, 0f, 234, Swatch.BlossomYellow);
                kit.Box(bulge + new Vector3(side * 0.045f, 0.035f, 0.168f), Quaternion.Euler(0f, side * 14f, 0f), new Vector3(0.13f, 0.035f, 0.02f), Swatch.EyeBlack);
                kit.Blob(bulge + new Vector3(side * 0.02f, 0.09f, 0.025f), new Vector3(0.165f, 0.075f, 0.165f), 1, 0.02f, 242, Swatch.JungleLeafDark);
                kit.Box(new Vector3(side * 0.055f, 0.7f, 0.655f), new Vector3(0.025f, 0.025f, 0.02f), Swatch.EyeBlack);
                kit.Blob(new Vector3(side * 0.53f, 0.36f, -0.26f), new Vector3(0.18f, 0.24f, 0.34f), 1, 0.04f, 235 + side, d => d.y > 0.2f ? Swatch.JungleLeafDark : Swatch.JungleLeafLight);
                MeshKit hind = Joint(new Vector3(side * 0.6f, 0.26f, -0.3f), side, false);
                Tapered(hind, new Vector3(side * 0.62f, 0.28f, -0.48f), new Vector3(side * 0.73f, 0.06f, -0.06f), 0.1f, 0.065f, 6, Swatch.JungleLeafLight);
                hind.Blob(new Vector3(side * 0.735f, 0.055f, -0.05f), new Vector3(0.08f, 0.055f, 0.085f), 1, 0.02f, 243, Swatch.JungleLeafLight);
                FrogFoot(hind, new Vector3(side * 0.74f, 0.035f, -0.04f), side, 0.3f);
                MeshKit front = Joint(new Vector3(side * 0.42f, 0.38f, 0.34f), -side, false);
                Tapered(front, new Vector3(side * 0.42f, 0.42f, 0.32f), new Vector3(side * 0.55f, 0.22f, 0.38f), 0.1f, 0.075f, 6, Swatch.JungleLeafLight);
                Tapered(front, new Vector3(side * 0.55f, 0.22f, 0.38f), new Vector3(side * 0.5f, 0.05f, 0.54f), 0.075f, 0.06f, 6, Swatch.JungleLeafLight);
                front.Blob(new Vector3(side * 0.5f, 0.05f, 0.54f), new Vector3(0.07f, 0.05f, 0.075f), 1, 0.02f, 244, Swatch.JungleLeafLight);
                FrogFoot(front, new Vector3(side * 0.5f, 0.035f, 0.55f), side, 0.2f);
            }
            LimbKit jaw = AddLimb("boca", new Vector3(0f, 0.55f, 0.28f));
            Vector3[] chin = { new Vector3(0f, 0.5f, 0.2f), new Vector3(0f, 0.5f, 0.44f), new Vector3(0f, 0.53f, 0.64f) };
            Vector2[] chinWidth = { new Vector2(0.44f, 0.07f), new Vector2(0.44f, 0.075f), new Vector2(0.24f, 0.05f) };
            Loft(jaw.body, chin, chinWidth, 10, (along, angle) => angle < 180f ? Swatch.CharMouth : Swatch.BirchLeaf);
            jaw.body.Box(new Vector3(0f, 0.575f, 0.45f), new Vector3(0.2f, 0.03f, 0.3f), Swatch.CharTongue);
            LimbKit sac = AddLimb("papo", new Vector3(0f, 0.44f, 0.42f));
            sac.body.Blob(new Vector3(0f, 0.4f, 0.46f), new Vector3(0.27f, 0.2f, 0.22f), 2, 0.02f, 238, d => Mathf.Sin(d.x * 13f) > 0.55f ? Swatch.BlossomYellow : Swatch.Poison);
            Enemy enemy = NewEnemy("SapoCuspidor", 0.55f, 1.05f);
            AddVisual(enemy, SaveMesh(kit, "SapoCuspidor"), null);
            AddHitBox(enemy, new Vector3(0f, 0.55f, 0.08f), new Vector3(1.15f, 0.9f, 1.35f));
            Body(enemy, "sapo_cuspidor", "Sapo Cuspidor", 58f, 3.8f, 10f);
            Melee(enemy, 1.5f, 0.4f, 1.4f, 2.5f, 1.5f);
            Reward(enemy, 3, 6, "ilha", DropOf("carne_crua", 1, 1, 0.45f));
            enemy.moveStyle = MoveStyle.Hop;
            enemy.headCenter = new Vector3(0f, 0.85f, 0.42f);
            enemy.headRadius = 0.36f;
            enemy.aggroRange = 30f;
            enemy.acceleration = 26f;
            enemy.turnSharpness = 9f;
            enemy.knockbackScale = 0.8f;
            enemy.jumpSpeed = 7f;
            EnemyAnimator animator = Look(enemy, 0.4f, 1.7f, 0.12f, 1.1f);
            Sounds(animator, SfxId.FrogCroak, 1f, 6f, SfxId.EnemyAttack, SfxId.Kill);
            animator.windupLean = -12f;
            GameObject death = DeathVfx("SapoCuspidorMorte", Swatch.JungleLeafLight, Swatch.Poison, 24, 0.24f, 6f);
            Effects(enemy, HitVfx("SapoCuspidorAcerto", Swatch.JungleLeafLight, Swatch.Poison), SaveVfx(death, 1f));
            EnemyBehaviourSpitter spitter = Behave<EnemyBehaviourSpitter>(enemy);
            var goo = new MeshKit();
            goo.Blob(Vector3.zero, new Vector3(0.2f, 0.2f, 0.2f), 1, 0.12f, 239, d => d.y > 0.2f ? Swatch.BirchLeaf : Swatch.Poison);
            goo.Blob(new Vector3(0.13f, 0.1f, 0.05f), Vector3.one * 0.08f, 0, 0.1f, 240, Swatch.LeafLight);
            GameObject splat = SaveVfx(Burst("SapoRespingo", 0.6f, 20, 5f, 0.22f, Swatch.Poison, Swatch.BirchLeaf, 1.8f, 68f, 0.4f), 0.8f);
            spitter.lobPrefab = LobPrefab("SapoCuspe", goo, true, Swatch.Poison, Swatch.BirchLeaf, splat, SfxId.Splash, 0.9f);
            spitter.lobMuzzle = new Vector3(0f, 0.68f, 0.62f);
            spitter.lobRadius = 2f;
            spitter.poolSeconds = 4.5f;
            spitter.poolRadius = 1.9f;
            spitter.poolDps = 4f;
            spitter.lobSource = DamageSource.Poison;
            SaveEnemy(enemy, "SapoCuspidor");
        }

        static void FrogFoot(MeshKit kit, Vector3 center, int side, float length)
        {
            for (int toe = -1; toe <= 1; toe++)
            {
                Vector3 end = center + new Vector3(toe * 0.09f + side * 0.03f, -0.005f, length * (toe == 0 ? 1f : 0.8f));
                Tapered(kit, center, end, 0.05f, 0.028f, 5, Swatch.JungleLeafLight);
                kit.Blob(end, new Vector3(0.045f, 0.028f, 0.045f), 0, 0f, 241, Swatch.BirchLeaf);
            }
        }
    }
}
