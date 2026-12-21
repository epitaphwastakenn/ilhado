using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        static void BuildFormigaLeao()
        {
            var kit = new MeshKit();
            Vector3[] spine = { new Vector3(0f, 0.36f, 0.42f), new Vector3(0f, 0.4f, 0.24f), new Vector3(0f, 0.46f, 0.06f), new Vector3(0f, 0.5f, -0.18f), new Vector3(0f, 0.5f, -0.44f), new Vector3(0f, 0.45f, -0.68f), new Vector3(0f, 0.36f, -0.9f), new Vector3(0f, 0.28f, -1.04f) };
            Vector2[] girth = { new Vector2(0.16f, 0.11f), new Vector2(0.2f, 0.14f), new Vector2(0.4f, 0.26f), new Vector2(0.54f, 0.33f), new Vector2(0.56f, 0.33f), new Vector2(0.44f, 0.27f), new Vector2(0.24f, 0.17f), new Vector2(0.05f, 0.05f) };
            Loft(kit, spine, girth, 12, (along, angle) => angle > 200f && angle < 340f ? Swatch.DuneLight : Mathf.Repeat(along * 7f, 1f) < 0.5f ? Swatch.ScorpionDark : angle > 70f && angle < 110f ? Swatch.RoofTile : Swatch.AdobeDark);
            for (int i = 1; i < 6; i++)
            {
                Vector3 ring = spine[i + 1];
                Vector2 size = girth[i + 1];
                for (int k = -2; k <= 2; k++)
                {
                    float angle = k * 33f * Mathf.Deg2Rad;
                    var way = new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), 0f);
                    Vector3 foot = ring + new Vector3(way.x * size.x, way.y * size.y, 0f) * 0.94f;
                    Cone(kit, foot, new Vector3(way.x, way.y, -0.75f), 0.045f, 0.2f - Mathf.Abs(k) * 0.02f, k % 2 == 0 ? Swatch.RootDark : Swatch.DesertVarnish);
                }
            }
            kit.Blob(new Vector3(0f, 0.36f, 0.56f), new Vector3(0.27f, 0.13f, 0.23f), 1, 0.03f, 321, d => d.y > 0.2f ? Swatch.RoofTileDark : Swatch.ScorpionDark);
            for (int side = -1; side <= 1; side += 2)
            {
                if (eyeShine == null) eyeShine = new MeshKit();
                GlowEye(eyeShine, kit, new Vector3(side * 0.2f, 0.45f, 0.66f), new Vector3(0.062f, 0.058f, 0.062f), new Vector3(side * 0.5f, 0.3f, 1f), Swatch.Fire);
                kit.Blob(new Vector3(side * 0.12f, 0.49f, 0.62f), Vector3.one * 0.03f, 0, 0f, 322, Swatch.EyeBlack);
                Tapered(kit, new Vector3(side * 0.09f, 0.47f, 0.7f), new Vector3(side * 0.2f, 0.62f, 0.92f), 0.016f, 0.005f, 4, Swatch.RootDark);
                for (int i = 0; i < 3; i++)
                {
                    float z = 0.12f - i * 0.24f;
                    var hip = new Vector3(side * 0.36f, 0.34f, z);
                    var knee = new Vector3(side * 0.72f, 0.5f, z + (1 - i) * 0.14f);
                    var foot = new Vector3(side * 0.92f, 0f, z + (1 - i) * 0.3f);
                    MeshKit leg = CrawlJoint(hip, side * (i % 2 == 0 ? 1 : -1), 25f);
                    Tapered(leg, hip, knee, 0.07f, 0.055f, 6, Swatch.RoofTileDark);
                    leg.Blob(knee, Vector3.one * 0.06f, 0, 0f, 323, Swatch.RootDark);
                    Tapered(leg, knee, foot, 0.052f, 0.008f, 5, Swatch.ScorpionDark);
                }
                AntlionJaw(side);
            }
            Enemy enemy = NewEnemy("FormigaLeao", 0.6f, 1.05f);
            AddVisual(enemy, SaveMesh(kit, "FormigaLeao"), null);
            AddHitBox(enemy, new Vector3(0f, 0.46f, -0.15f), new Vector3(1.15f, 0.75f, 1.9f));
            Body(enemy, "formiga_leao", "Formiga-Leão", 115f, 3.6f, 15f);
            Melee(enemy, 2.2f, 0.5f, 1.4f, 3.5f, 3f);
            Reward(enemy, 6, 10, "deserto", DropOf("carne_crua", 1, 2, 0.5f), DropOf("pedra", 2, 5, 0.5f));
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headCenter = new Vector3(0f, 0.38f, 0.6f);
            enemy.headRadius = 0.3f;
            enemy.aggroRange = 28f;
            enemy.acceleration = 22f;
            enemy.turnSharpness = 7f;
            enemy.knockbackScale = 0.5f;
            enemy.jumpSpeed = 5f;
            enemy.structureDamageMultiplier = 1.5f;
            EnemyAnimator animator = Look(enemy, 0.04f, 0.95f, 0.05f, 1.2f);
            Sounds(animator, SfxId.BugChitter, 0.55f, 8f, SfxId.EnemyAttack, SfxId.Kill);
            animator.windupLean = -10f;
            animator.strikeLean = 12f;
            GameObject death = DeathVfx("FormigaLeaoMorte", Swatch.RoofTile, Swatch.ScorpionDark, 28, 0.26f, 6f);
            AddBits(death, Swatch.DuneLight, Swatch.Ichor, 10, 0.2f, 5f);
            Effects(enemy, HitVfx("FormigaLeaoAcerto", Swatch.RoofTile, Swatch.Ichor), SaveVfx(death, 1f));
            EnemyBehaviourBurrower burrower = Behave<EnemyBehaviourBurrower>(enemy);
            GameObject burst = Burst("FormigaLeaoErupcao", 1f, 34, 8f, 0.42f, Swatch.DuneLight, Swatch.DesertSandDark, 2f, 46f, 0.9f);
            AddBits(burst, Swatch.Sandstone, Swatch.RockMid, 9, 0.24f, 7f);
            burrower.burstVfxPrefab = SaveVfx(burst, 1.2f);
            GameObject mound = BuildKit.NewObject("Monte", enemy.transform, Layers.enemy);
            BuildKit.AddMesh(mound, SaveMesh(SandMound(), "FormigaLeaoMonte"), lit);
            mound.SetActive(false);
            burrower.mound = mound.transform;
            burrower.trail = Loop(enemy.transform, "Rastro", Swatch.DuneLight, Swatch.DesertSandDark, 26f, 0.7f, 2.4f, 0.32f, 0.5f, 1.4f);
            SaveEnemy(enemy, "FormigaLeao");
        }

        static void AntlionJaw(int side)
        {
            Vector3 hinge = new Vector3(side * 0.14f, 0.34f, 0.72f);
            LimbKit jaw = AddLimb(side < 0 ? "mandibulaE" : "mandibulaD", hinge);
            Vector3[] curve = { hinge, hinge + new Vector3(side * 0.16f, 0.02f, 0.18f), hinge + new Vector3(side * 0.2f, 0.05f, 0.42f), hinge + new Vector3(side * 0.09f, 0.08f, 0.64f), hinge + new Vector3(-side * 0.08f, 0.1f, 0.76f) };
            Vector2[] girth = { new Vector2(0.075f, 0.06f), new Vector2(0.07f, 0.055f), new Vector2(0.055f, 0.045f), new Vector2(0.035f, 0.03f), new Vector2(0.004f, 0.004f) };
            Loft(jaw.body, curve, girth, 7, (along, angle) => along > 0.6f ? Swatch.Soot : Swatch.DesertVarnish);
            for (int i = 1; i < 4; i++) Cone(jaw.body, Vector3.Lerp(curve[i], curve[i + 1], 0.25f) - new Vector3(side * 0.03f, 0f, 0f), new Vector3(-side, 0.05f, 0.25f), 0.028f, 0.14f - i * 0.015f, Swatch.Bone);
        }

        static MeshKit SandMound()
        {
            var kit = new MeshKit();
            var random = new System.Random(77);
            const int sides = 12;
            var low = new Vector3[sides];
            var mid = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                float wobble = 0.88f + (float)random.NextDouble() * 0.24f;
                low[i] = new Vector3(Mathf.Cos(angle) * wobble, -0.12f, Mathf.Sin(angle) * 1.1f * wobble);
                mid[i] = new Vector3(Mathf.Cos(angle) * 0.58f * wobble, 0.2f + (float)random.NextDouble() * 0.07f, Mathf.Sin(angle) * 0.66f * wobble);
            }
            Vector3 peak = new Vector3(0.05f, 0.4f, 0.12f);
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                kit.QuadAround(low[i], low[next], mid[next], mid[i], Vector3.down * 0.4f, Swatch.DuneShadow);
                kit.TriangleAround(mid[i], mid[next], peak, Vector3.down * 0.4f, Swatch.DesertSand);
            }
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 63f * Mathf.Deg2Rad;
                kit.Blob(new Vector3(Mathf.Cos(angle) * 0.62f, 0.14f, Mathf.Sin(angle) * 0.7f), Vector3.one * (0.09f + i % 3 * 0.03f), 0, 0.2f, 331 + i, i % 2 == 0 ? Swatch.DesertSandDark : Swatch.Sandstone);
            }
            return kit;
        }

        static void BuildFenecoLadrao()
        {
            var kit = new MeshKit();
            Swatch coat = Swatch.AdobeLight;
            Swatch pale = Swatch.CharFur;
            Vector3[] spine = { new Vector3(0f, 0.46f, -0.34f), new Vector3(0f, 0.48f, -0.2f), new Vector3(0f, 0.47f, 0.02f), new Vector3(0f, 0.5f, 0.2f), new Vector3(0f, 0.58f, 0.32f) };
            Vector2[] girth = { new Vector2(0.07f, 0.07f), new Vector2(0.14f, 0.14f), new Vector2(0.13f, 0.13f), new Vector2(0.145f, 0.155f), new Vector2(0.09f, 0.1f) };
            Loft(kit, spine, girth, 9, (along, angle) => angle > 215f && angle < 325f ? pale : angle > 65f && angle < 115f ? Swatch.AdobeDark : coat);
            Vector3 head = new Vector3(0f, 0.74f, 0.42f);
            kit.Blob(head, new Vector3(0.16f, 0.135f, 0.15f), 1, 0.03f, 341, d => d.y < -0.3f ? pale : coat);
            Tapered(kit, head + new Vector3(0f, -0.03f, 0.08f), head + new Vector3(0f, -0.055f, 0.27f), 0.075f, 0.028f, 6, pale);
            kit.Blob(head + new Vector3(0f, -0.045f, 0.275f), Vector3.one * 0.028f, 0, 0f, 342, Swatch.EyeBlack);
            kit.Box(head + new Vector3(0f, 0.03f, 0.13f), new Vector3(0.09f, 0.05f, 0.05f), Swatch.Soot);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Blob(head + new Vector3(side * 0.078f, 0.032f, 0.105f), new Vector3(0.066f, 0.058f, 0.05f), 1, 0.02f, 345, Swatch.Soot);
                Tapered(kit, head + new Vector3(side * 0.12f, 0.035f, 0.09f), head + new Vector3(side * 0.165f, 0.065f, -0.03f), 0.032f, 0.008f, 5, Swatch.Soot);
                if (eyeShine == null) eyeShine = new MeshKit();
                GlowEye(eyeShine, kit, head + new Vector3(side * 0.07f, 0.03f, 0.145f), new Vector3(0.036f, 0.04f, 0.03f), new Vector3(side * 0.25f, 0f, 1f), Swatch.BlossomYellow);
                LimbKit ear = AddLimb(side < 0 ? "orelhaE" : "orelhaD", head + new Vector3(side * 0.09f, 0.08f, -0.03f));
                Vector3 foot = ear.pivot;
                Vector3 tip = foot + new Vector3(side * 0.16f, 0.4f, -0.05f);
                Sheet(ear.body, Swatch.CharBlush, coat, new Vector3(-side * 0.25f, 0.1f, 1f), foot + new Vector3(-side * 0.055f, 0f, 0.05f), foot + new Vector3(-side * 0.01f, 0.2f, 0.06f), tip, foot + new Vector3(side * 0.17f, 0.16f, 0f), foot + new Vector3(side * 0.09f, -0.02f, 0f));
                Tapered(ear.body, foot + new Vector3(-side * 0.055f, 0f, 0.03f), tip, 0.03f, 0.012f, 5, Swatch.AdobeDark);
                Tapered(ear.body, foot + new Vector3(side * 0.09f, -0.02f, -0.01f), foot + new Vector3(side * 0.17f, 0.16f, -0.02f), 0.03f, 0.028f, 5, Swatch.AdobeDark);
                Tapered(ear.body, foot + new Vector3(side * 0.17f, 0.16f, -0.02f), tip, 0.028f, 0.01f, 5, Swatch.AdobeDark);
                FoxLeg(new Vector3(side * 0.09f, 0.44f, 0.22f), side, 0.03f);
                FoxLeg(new Vector3(side * 0.09f, 0.44f, -0.24f), -side, -0.05f);
            }
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad;
                float b = (i + 1) * 45f * Mathf.Deg2Rad;
                Limb(kit, new Vector3(Mathf.Cos(a) * 0.115f, 0.605f + Mathf.Sin(a) * 0.03f, 0.31f + Mathf.Sin(a) * 0.11f), new Vector3(Mathf.Cos(b) * 0.115f, 0.605f + Mathf.Sin(b) * 0.03f, 0.31f + Mathf.Sin(b) * 0.11f), 0.05f, Swatch.ClothRed);
            }
            Sheet(kit, Swatch.ClothRed, Swatch.HullRed, new Vector3(0f, 0.2f, 1f), new Vector3(-0.1f, 0.6f, 0.4f), new Vector3(0.1f, 0.6f, 0.4f), new Vector3(0f, 0.4f, 0.42f));
            LimbKit tail = AddLimb("rabo", new Vector3(0f, 0.5f, -0.32f));
            Vector3[] brush = { new Vector3(0f, 0.5f, -0.32f), new Vector3(0f, 0.56f, -0.46f), new Vector3(0f, 0.68f, -0.62f), new Vector3(0f, 0.82f, -0.72f), new Vector3(0f, 0.96f, -0.74f) };
            Vector2[] brushGirth = { new Vector2(0.035f, 0.035f), new Vector2(0.075f, 0.075f), new Vector2(0.115f, 0.115f), new Vector2(0.095f, 0.095f), new Vector2(0.005f, 0.005f) };
            Loft(tail.body, brush, brushGirth, 8, (along, angle) => along > 0.72f ? Swatch.Soot : coat);
            LimbKit sack = AddLimb("saco", new Vector3(0f, 0.58f, -0.06f));
            sack.body.Blob(new Vector3(0f, 0.7f, -0.08f), new Vector3(0.15f, 0.14f, 0.16f), 1, 0.06f, 343, d => d.y > 0.6f ? Swatch.Leather : Swatch.Canvas);
            sack.body.Prism(new Vector3(0f, 0.82f, -0.08f), 0.045f, 0.075f, 0.06f, 7, Swatch.Canvas);
            sack.body.Prism(new Vector3(0f, 0.805f, -0.08f), 0.052f, 0.052f, 0.025f, 7, Swatch.ClothRed);
            LimbKit coins = AddLimb("moedas", new Vector3(0f, 0.86f, -0.08f), "saco");
            for (int i = 0; i < 6; i++)
            {
                float angle = i * 60f * Mathf.Deg2Rad;
                coins.shine.Box(new Vector3(Mathf.Cos(angle) * 0.045f, 0.885f + i % 2 * 0.025f, -0.08f + Mathf.Sin(angle) * 0.045f), Quaternion.Euler(i * 40f, i * 70f, 30f), new Vector3(0.06f, 0.014f, 0.06f), Swatch.Coin);
            }
            Limb(kit, new Vector3(-0.13f, 0.55f, -0.05f), new Vector3(0.13f, 0.55f, -0.05f), 0.035f, Swatch.Leather);
            Enemy enemy = NewEnemy("FenecoLadrao", 0.32f, 0.95f);
            AddVisual(enemy, SaveMesh(kit, "FenecoLadrao"), null);
            AddHitBox(enemy, new Vector3(0f, 0.55f, 0.05f), new Vector3(0.42f, 0.62f, 1f));
            Body(enemy, "feneco_ladrao", "Feneco Ladrão", 46f, 7.4f, 5f);
            Melee(enemy, 1.5f, 0.22f, 1f, 4f, 0.8f);
            Reward(enemy, 4, 8, "deserto", DropOf("pano", 1, 1, 0.3f));
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headCenter = new Vector3(0f, 0.78f, 0.45f);
            enemy.headRadius = 0.22f;
            enemy.aggroRange = 30f;
            enemy.leashRange = 80f;
            enemy.acceleration = 42f;
            enemy.turnSharpness = 15f;
            enemy.knockbackScale = 1.2f;
            enemy.jumpSpeed = 7f;
            EnemyAnimator animator = Look(enemy, 0.14f, 1.05f, 0.06f, 0.8f);
            Sounds(animator, SfxId.FoxYelp, 1.1f, 9f, SfxId.EnemyAttack, SfxId.FoxYelp);
            Effects(enemy, HitVfx("FenecoLadraoAcerto", Swatch.AdobeLight, Swatch.Blood), SaveVfx(DeathVfx("FenecoLadraoMorte", Swatch.AdobeLight, Swatch.Canvas, 16, 0.18f, 5f), 0.8f));
            EnemyBehaviourThief thief = Behave<EnemyBehaviourThief>(enemy);
            thief.lootRenderers = animator.FindPart("moedas").GetComponentsInChildren<Renderer>(true);
            thief.trail = Loop(enemy.transform, "RastroMoedas", Swatch.Coin, Swatch.Gold, 7f, 0.6f, 1.6f, 0.1f, 0.12f, 1.8f);
            thief.trail.transform.localPosition = new Vector3(0f, 0.8f, -0.2f);
            SaveEnemy(enemy, "FenecoLadrao");
        }

        static void FoxLeg(Vector3 hip, int phase, float bend)
        {
            float side = Mathf.Sign(hip.x);
            MeshKit leg = Joint(hip, phase, false);
            Vector3 knee = hip + new Vector3(side * 0.015f, -0.2f, bend);
            Vector3 foot = new Vector3(hip.x + side * 0.015f, 0.04f, hip.z + bend * 0.3f);
            Tapered(leg, hip, knee, 0.05f, 0.032f, 6, Swatch.AdobeLight);
            Tapered(leg, knee, foot, 0.032f, 0.024f, 6, Swatch.AdobeDark);
            leg.Blob(foot + new Vector3(0f, -0.012f, 0.025f), new Vector3(0.036f, 0.028f, 0.052f), 0, 0f, 344, Swatch.Soot);
        }

        static void BuildEscaravelho()
        {
            var kit = new MeshKit();
            var ember = new MeshKit();
            kit.Blob(new Vector3(0f, 0.17f, -0.08f), new Vector3(0.17f, 0.075f, 0.24f), 1, 0.03f, 351, Swatch.RootDark);
            ember.Blob(new Vector3(0f, 0.215f, -0.1f), new Vector3(0.13f, 0.045f, 0.19f), 1, 0.02f, 352, Swatch.HotSpark);
            kit.Blob(new Vector3(0f, 0.2f, 0.17f), new Vector3(0.17f, 0.1f, 0.11f), 1, 0.03f, 353, d => d.y > 0.4f ? Swatch.Gold : Swatch.RoofBlue);
            kit.Blob(new Vector3(0f, 0.17f, 0.3f), new Vector3(0.1f, 0.065f, 0.085f), 1, 0.03f, 354, Swatch.ClothNavy);
            Tapered(kit, new Vector3(0f, 0.2f, 0.35f), new Vector3(0f, 0.32f, 0.47f), 0.032f, 0.02f, 5, Swatch.Gold);
            for (int s = -1; s <= 1; s += 2)
            {
                int side = s;
                Cone(kit, new Vector3(0f, 0.31f, 0.46f), new Vector3(side * 0.6f, 0.8f, 0.4f), 0.018f, 0.09f, Swatch.Gold);
                Cone(kit, new Vector3(side * 0.05f, 0.14f, 0.36f), new Vector3(-side * 0.2f, 0f, 1f), 0.02f, 0.09f, Swatch.Soot);
                if (eyeShine == null) eyeShine = new MeshKit();
                eyeShine.Blob(new Vector3(side * 0.075f, 0.2f, 0.335f), new Vector3(0.03f, 0.03f, 0.03f), 1, 0f, 355, Swatch.HotSpark);
                for (int i = 0; i < 3; i++)
                {
                    float z = 0.14f - i * 0.15f;
                    var hip = new Vector3(side * 0.13f, 0.15f, z);
                    var knee = new Vector3(side * 0.27f, 0.21f, z + (1 - i) * 0.05f);
                    var foot = new Vector3(side * 0.33f, 0f, z + (1 - i) * 0.12f);
                    MeshKit leg = CrawlJoint(hip, side * (i % 2 == 0 ? 1 : -1), 30f);
                    Tapered(leg, hip, knee, 0.026f, 0.022f, 5, Swatch.ClothNavy);
                    Tapered(leg, knee, foot, 0.022f, 0.005f, 4, Swatch.Soot);
                }
                LimbKit wing = AddLimb(side < 0 ? "elitroE" : "elitroD", new Vector3(side * 0.03f, 0.25f, 0.08f));
                Vector3[] shell = { new Vector3(side * 0.07f, 0.215f, 0.08f), new Vector3(side * 0.095f, 0.23f, -0.05f), new Vector3(side * 0.09f, 0.215f, -0.2f), new Vector3(side * 0.045f, 0.18f, -0.33f) };
                Vector2[] girth = { new Vector2(0.075f, 0.07f), new Vector2(0.1f, 0.09f), new Vector2(0.09f, 0.075f), new Vector2(0.02f, 0.02f) };
                Loft(wing.body, shell, girth, 9, (along, angle) => along > 0.32f && along < 0.45f ? Swatch.Gold : angle > 35f && angle < 145f ? Swatch.WaterShallow : Swatch.RoofBlue);
            }
            Enemy enemy = NewEnemy("Escaravelho", 0.24f, 0.46f);
            AddVisual(enemy, SaveMesh(kit, "Escaravelho"), SaveMesh(ember, "EscaravelhoBrasa"));
            Body(enemy, "escaravelho", "Escaravelho", 14f, 6.6f, 4f);
            Melee(enemy, 1.15f, 0.2f, 0.9f, 3f, 0.4f);
            Reward(enemy, 1, 2, "deserto");
            enemy.lootTableId = string.Empty;
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headCenter = new Vector3(0f, 0.18f, 0.3f);
            enemy.headRadius = 0.12f;
            enemy.aggroRange = 28f;
            enemy.acceleration = 46f;
            enemy.turnSharpness = 18f;
            enemy.knockbackScale = 1.8f;
            enemy.jumpSpeed = 5.5f;
            EnemyAnimator animator = Look(enemy, 0.02f, 0.4f, 0.05f, 0.6f);
            Sounds(animator, SfxId.BugChitter, 1.6f, 6f, SfxId.EnemyAttack, SfxId.Kill);
            Effects(enemy, HitVfx("EscaravelhoAcerto", Swatch.WaterShallow, Swatch.HotSpark), SaveVfx(DeathVfx("EscaravelhoMorte", Swatch.RoofBlue, Swatch.Gold, 12, 0.14f, 5f), 0.8f));
            Behave<EnemyBehaviourSwarm>(enemy);
            SaveEnemy(enemy, "Escaravelho");
        }

        static void BuildJarroMaldito()
        {
            var kit = new MeshKit();
            Vector2[] profile = { new Vector2(0.24f, 0f), new Vector2(0.27f, 0.07f), new Vector2(0.21f, 0.14f), new Vector2(0.4f, 0.4f), new Vector2(0.49f, 0.66f), new Vector2(0.49f, 0.8f), new Vector2(0.44f, 0.96f), new Vector2(0.28f, 1.12f), new Vector2(0.21f, 1.2f), new Vector2(0.22f, 1.3f), new Vector2(0.28f, 1.36f) };
            Swatch[] bands = { Swatch.SandstoneDark, Swatch.Clay, Swatch.Clay, Swatch.RoofTile, Swatch.Clay, Swatch.AdobeLight, Swatch.Clay, Swatch.RoofTile, Swatch.SandstoneDark, Swatch.Clay };
            Lathe(kit, Vector3.zero, 14, profile, bands);
            for (int s = 0; s < 14; s++)
            {
                float a = s * Mathf.PI * 2f / 14f;
                float b = (s + 1) * Mathf.PI * 2f / 14f;
                kit.TriangleFacing(new Vector3(0f, 1.27f, 0f), new Vector3(Mathf.Cos(a) * 0.27f, 1.355f, Mathf.Sin(a) * 0.27f), new Vector3(Mathf.Cos(b) * 0.27f, 1.355f, Mathf.Sin(b) * 0.27f), Vector3.up, Swatch.Soot);
                if (s % 2 == 0) kit.Box(new Vector3(Mathf.Cos(a) * 0.468f, 0.88f, Mathf.Sin(a) * 0.468f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg + 90f, 45f), new Vector3(0.09f, 0.09f, 0.035f), s % 4 == 0 ? Swatch.RoofBlue : Swatch.Gold);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3[] handle = { new Vector3(side * 0.24f, 1.23f, 0f), new Vector3(side * 0.44f, 1.27f, 0f), new Vector3(side * 0.58f, 1.14f, 0f), new Vector3(side * 0.56f, 0.98f, 0f), new Vector3(side * 0.44f, 0.89f, 0f) };
                Tube(kit, handle, 0.05f, 0.045f, 7, Swatch.SandstoneDark);
                Quaternion slant = Quaternion.Euler(0f, side * 22f, side * 24f);
                kit.Box(new Vector3(side * 0.18f, 0.755f, 0.445f), slant, new Vector3(0.23f, 0.135f, 0.05f), Swatch.Soot);
                kit.Box(new Vector3(side * 0.19f, 0.845f, 0.455f), slant, new Vector3(0.26f, 0.045f, 0.08f), Swatch.SandstoneDark);
            }
            var glare = new MeshKit();
            for (int i = 0; i < 6; i++)
            {
                var tooth = new Vector3(-0.2f + i * 0.08f, 0.525f + (i % 2 == 0 ? 0.025f : -0.025f), 0.425f - Mathf.Abs(i - 2.5f) * 0.018f);
                Quaternion turn = Quaternion.Euler(14f, (i - 2.5f) * 10f, i % 2 == 0 ? 34f : -34f);
                kit.Box(tooth, turn, new Vector3(0.115f, 0.055f, 0.05f), Swatch.Soot);
                glare.Box(tooth + Vector3.forward * 0.015f, turn, new Vector3(0.085f, 0.022f, 0.045f), Swatch.Magic);
            }
            Vector3 fracture = new Vector3(0.36f, 0.62f, 0.31f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 next = fracture + new Vector3(i % 2 == 0 ? 0.06f : -0.03f, 0.105f, i % 2 == 0 ? -0.06f : 0.02f);
                glare.Box((fracture + next) * 0.5f, Quaternion.LookRotation(next - fracture, new Vector3(1f, 0f, 1f)), new Vector3(0.025f, 0.05f, 0.14f), Swatch.Magic);
                fracture = next;
            }
            LimbKit gaze = AddLimb("olhos", new Vector3(0f, 0.755f, 0.46f));
            for (int side = -1; side <= 1; side += 2) gaze.shine.Box(new Vector3(side * 0.18f, 0.75f, 0.462f), Quaternion.Euler(0f, side * 22f, side * 24f), new Vector3(0.085f, 0.075f, 0.04f), Swatch.LichGlow);
            LimbKit lid = AddLimb("tampa", new Vector3(0f, 1.36f, -0.22f));
            lid.body.Prism(new Vector3(0f, 1.36f, 0f), 0.31f, 0.27f, 0.075f, 14, Swatch.SandstoneDark);
            lid.body.Prism(new Vector3(0f, 1.435f, 0f), 0.2f, 0.14f, 0.05f, 12, Swatch.Gold);
            JackalHead(lid.body, new Vector3(0f, 1.48f, 0f));
            Enemy enemy = NewEnemy("JarroMaldito", 0.48f, 1.75f);
            AddVisual(enemy, SaveMesh(kit, "JarroMaldito"), SaveMesh(glare, "JarroMalditoBrilho"));
            Body(enemy, "jarro_maldito", "Jarro Maldito", 105f, 3.4f, 20f);
            Melee(enemy, 1.4f, 0.4f, 1.4f, 2f, 5f);
            Reward(enemy, 7, 12, "deserto", DropOf("pedra", 1, 4, 0.5f), DropOf("metal", 1, 2, 0.3f));
            enemy.moveStyle = MoveStyle.Hop;
            enemy.headCenter = new Vector3(0f, 1.62f, 0.02f);
            enemy.headRadius = 0.27f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 18f;
            enemy.turnSharpness = 7f;
            enemy.knockbackScale = 0.4f;
            enemy.jumpSpeed = 6f;
            enemy.structureDamageMultiplier = 1.5f;
            EnemyAnimator animator = Look(enemy, 0.26f, 1.2f, 0.06f, 1.1f);
            Sounds(animator, SfxId.BugChitter, 0.65f, 7f, SfxId.Whoosh, SfxId.JarBreak);
            GameObject death = DeathVfx("JarroMalditoMorte", Swatch.Clay, Swatch.SandstoneDark, 30, 0.32f, 7f);
            AddBits(death, Swatch.Magic, Swatch.LichPurple, 14, 0.24f, 4f);
            AddBits(death, Swatch.Gold, Swatch.RoofBlue, 8, 0.16f, 7f);
            Effects(enemy, HitVfx("JarroMalditoAcerto", Swatch.Clay, Swatch.StoneDust), SaveVfx(death, 1.1f));
            EnemyBehaviourSplitter splitter = Behave<EnemyBehaviourSplitter>(enemy);
            splitter.slamVfxPrefab = SaveVfx(Burst("JarroPancada", 0.7f, 20, 5.5f, 0.4f, Swatch.DuneLight, Swatch.DesertSandDark, 0.7f, 84f, 0.7f), 0.9f);
            SaveEnemy(enemy, "JarroMaldito");
        }

        static void JackalHead(MeshKit kit, Vector3 foot)
        {
            Tapered(kit, foot, foot + new Vector3(0f, 0.14f, 0.02f), 0.11f, 0.085f, 8, Swatch.RoofBlue);
            kit.Prism(foot + new Vector3(0f, 0.03f, 0.005f), 0.112f, 0.106f, 0.03f, 8, Swatch.Gold);
            kit.Blob(foot + new Vector3(0f, 0.21f, 0.03f), new Vector3(0.1f, 0.095f, 0.11f), 1, 0.02f, 361, Swatch.Soot);
            Tapered(kit, foot + new Vector3(0f, 0.195f, 0.09f), foot + new Vector3(0f, 0.17f, 0.27f), 0.06f, 0.028f, 6, Swatch.Soot);
            for (int side = -1; side <= 1; side += 2)
            {
                Tapered(kit, foot + new Vector3(side * 0.06f, 0.27f, 0f), foot + new Vector3(side * 0.085f, 0.47f, -0.02f), 0.038f, 0.006f, 5, Swatch.Soot);
                kit.Box(foot + new Vector3(side * 0.06f, 0.235f, 0.115f), Quaternion.Euler(0f, side * 30f, side * 8f), new Vector3(0.05f, 0.022f, 0.02f), Swatch.Gold);
            }
        }
    }
}
