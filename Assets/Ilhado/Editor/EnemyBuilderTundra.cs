using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        static void BuildAranhaGelo()
        {
            var kit = new MeshKit();
            var crystals = new MeshKit();
            kit.Blob(new Vector3(0f, 0.4f, 0.16f), new Vector3(0.24f, 0.17f, 0.26f), 1, 0.04f, 251, d => d.y > 0.35f ? Swatch.GlacierBlue : Swatch.SlateDark);
            Vector3[] belly = { new Vector3(0f, 0.42f, -0.06f), new Vector3(0f, 0.5f, -0.22f), new Vector3(0f, 0.55f, -0.46f), new Vector3(0f, 0.5f, -0.7f), new Vector3(0f, 0.42f, -0.84f) };
            Vector2[] girth = { new Vector2(0.09f, 0.08f), new Vector2(0.27f, 0.23f), new Vector2(0.35f, 0.29f), new Vector2(0.23f, 0.2f), new Vector2(0.05f, 0.05f) };
            Loft(kit, belly, girth, 10, (along, angle) => angle > 60f && angle < 120f ? Swatch.GlacierIce : angle > 200f && angle < 340f ? Swatch.SlateDark : along > 0.3f && along < 0.55f ? Swatch.GlacierBlue : Swatch.RoofSlate);
            Vector3[] shard = { new Vector3(0f, 0.8f, -0.36f), new Vector3(0.17f, 0.76f, -0.46f), new Vector3(-0.18f, 0.75f, -0.42f), new Vector3(0.05f, 0.76f, -0.62f), new Vector3(-0.1f, 0.72f, -0.68f) };
            for (int i = 0; i < shard.Length; i++)
            {
                Vector3 lean = new Vector3(shard[i].x * 2.2f, 1f, -0.35f - i * 0.08f);
                IceShard(crystals, shard[i] - lean.normalized * 0.06f, lean, 0.075f - i * 0.007f, 0.36f - i * 0.04f, i % 2 == 0 ? Swatch.Crystal : Swatch.Frost);
            }
            Vector3 face = new Vector3(0f, 0.42f, 0.4f);
            for (int side = -1; side <= 1; side += 2)
            {
                if (eyeShine == null) eyeShine = new MeshKit();
                eyeShine.Blob(face + new Vector3(side * 0.06f, 0.055f, 0.01f), Vector3.one * 0.052f, 1, 0f, 252, Swatch.Xp);
                eyeShine.Blob(face + new Vector3(side * 0.14f, 0.075f, -0.04f), Vector3.one * 0.036f, 0, 0f, 253, Swatch.Xp);
                eyeShine.Blob(face + new Vector3(side * 0.1f, 0.13f, -0.06f), Vector3.one * 0.028f, 0, 0f, 254, Swatch.Xp);
                Limb(kit, new Vector3(side * 0.12f, 0.32f, 0.36f), new Vector3(side * 0.17f, 0.24f, 0.52f), 0.045f, Swatch.RoofSlate);
                Cone(kit, new Vector3(side * 0.17f, 0.25f, 0.5f), new Vector3(-side * 0.2f, -0.6f, 0.7f), 0.025f, 0.13f, Swatch.GlacierBlue);
                for (int i = 0; i < 4; i++)
                {
                    float spread = (1.4f - i) * 0.38f;
                    var hip = new Vector3(side * 0.18f, 0.38f, 0.28f - i * 0.1f);
                    var knee = new Vector3(side * 0.52f, 0.82f - i % 2 * 0.05f, 0.2f + spread * 0.42f - i * 0.04f);
                    var shin = new Vector3(side * 0.82f, 0.4f, 0.16f + spread * 0.78f - i * 0.03f);
                    var foot = new Vector3(side * 0.94f, 0f, 0.14f + spread * 0.95f - i * 0.02f);
                    MeshKit leg = CrawlJoint(hip, side * (i % 2 == 0 ? 1 : -1), 26f);
                    Tapered(leg, hip, knee, 0.05f, 0.042f, 6, Swatch.RoofSlate);
                    leg.Blob(knee, Vector3.one * 0.05f, 0, 0f, 255, Swatch.GlacierIce);
                    Tapered(leg, knee, shin, 0.042f, 0.03f, 6, Swatch.SlateDark);
                    Tapered(leg, shin, foot, 0.032f, 0.006f, 5, Swatch.GlacierIce);
                    Cone(leg, Vector3.Lerp(hip, knee, 0.7f), new Vector3(side * 0.2f, 1f, 0f), 0.02f, 0.09f, Swatch.Ice);
                }
            }
            LimbKit fangs = AddLimb("presas", new Vector3(0f, 0.36f, 0.38f));
            for (int side = -1; side <= 1; side += 2)
            {
                Tapered(fangs.body, new Vector3(side * 0.055f, 0.36f, 0.37f), new Vector3(side * 0.07f, 0.28f, 0.47f), 0.045f, 0.035f, 6, Swatch.GlacierBlue);
                Cone(fangs.body, new Vector3(side * 0.07f, 0.29f, 0.46f), new Vector3(-side * 0.12f, -1f, 0.12f), 0.03f, 0.17f, Swatch.Snow);
            }
            Enemy enemy = NewEnemy("AranhaGelo", 0.45f, 0.9f);
            AddVisual(enemy, SaveMesh(kit, "AranhaGelo"), SaveMesh(crystals, "AranhaGeloCristais"));
            Body(enemy, "aranha_gelo", "Aranha-do-Gelo", 44f, 5.4f, 9f);
            Melee(enemy, 1.7f, 0.35f, 1.2f, 3f, 1f);
            Reward(enemy, 3, 6, "tundra", DropOf("corda", 1, 1, 0.35f));
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headCenter = new Vector3(0f, 0.44f, 0.34f);
            enemy.headRadius = 0.2f;
            enemy.aggroRange = 28f;
            enemy.acceleration = 34f;
            enemy.turnSharpness = 13f;
            enemy.knockbackScale = 1.1f;
            enemy.jumpSpeed = 7f;
            EnemyAnimator animator = Look(enemy, 0.06f, 0.85f, 0.05f, 1f);
            Sounds(animator, SfxId.BugChitter, 0.8f, 7f, SfxId.EnemyAttack, SfxId.IceCrack);
            animator.windupLean = -16f;
            animator.strikeLean = 14f;
            GameObject death = DeathVfx("AranhaGeloMorte", Swatch.GlacierBlue, Swatch.SlateDark, 18, 0.2f, 6f);
            AddBits(death, Swatch.Crystal, Swatch.Frost, 10, 0.16f, 7f);
            Effects(enemy, HitVfx("AranhaGeloAcerto", Swatch.GlacierIce, Swatch.Crystal), SaveVfx(death, 1f));
            Behave<EnemyBehaviourLeaper>(enemy);
            SaveEnemy(enemy, "AranhaGelo");
        }

        static void IceShard(MeshKit kit, Vector3 foot, Vector3 direction, float radius, float length, Swatch swatch)
        {
            Vector3 way = direction.normalized;
            Tapered(kit, foot, foot + way * length * 0.62f, radius * 0.75f, radius, 5, swatch);
            Tapered(kit, foot + way * length * 0.62f, foot + way * length, radius, 0f, 5, swatch);
        }

        static void BuildBonecoNeve()
        {
            var kit = new MeshKit();
            System.Func<Vector3, Swatch> snow = d => d.y < -0.45f ? Swatch.SnowShadow : d.y > 0.55f ? Swatch.White : Swatch.Snow;
            kit.Blob(new Vector3(0f, 0.46f, 0f), new Vector3(0.62f, 0.52f, 0.6f), 2, 0.025f, 261, snow);
            kit.Blob(new Vector3(0f, 1.14f, 0f), new Vector3(0.45f, 0.4f, 0.43f), 2, 0.025f, 262, snow);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 40f * Mathf.Deg2Rad;
                kit.Blob(new Vector3(Mathf.Cos(angle) * 0.56f, 0.06f, Mathf.Sin(angle) * 0.54f), new Vector3(0.17f, 0.1f, 0.17f), 0, 0.15f, 263 + i, i % 2 == 0 ? Swatch.Snow : Swatch.SnowShadow);
            }
            for (int i = 0; i < 3; i++) kit.Blob(new Vector3(0f, 0.98f + i * 0.15f, 0.405f + (i == 1 ? 0.02f : 0f)), new Vector3(0.042f, 0.042f, 0.03f), 0, 0.1f, 272 + i, Swatch.Soot);
            for (int i = 0; i < 10; i++)
            {
                float a = i * 36f * Mathf.Deg2Rad;
                float b = (i + 1) * 36f * Mathf.Deg2Rad;
                Limb(kit, new Vector3(Mathf.Sin(a) * 0.31f, 1.48f, Mathf.Cos(a) * 0.3f), new Vector3(Mathf.Sin(b) * 0.31f, 1.48f, Mathf.Cos(b) * 0.3f), 0.12f, i % 2 == 0 ? Swatch.ClothRed : Swatch.HullRed);
            }
            kit.Box(new Vector3(0.17f, 1.24f, 0.41f), Quaternion.Euler(-8f, 12f, 7f), new Vector3(0.15f, 0.42f, 0.045f), Swatch.ClothRed);
            kit.Box(new Vector3(0.195f, 1.06f, 0.435f), Quaternion.Euler(-8f, 12f, 7f), new Vector3(0.155f, 0.06f, 0.05f), Swatch.ClothWhite);
            LimbKit head = AddLimb("cabeca", new Vector3(0f, 1.52f, 0f));
            head.body.Blob(new Vector3(0f, 1.8f, 0f), new Vector3(0.335f, 0.3f, 0.32f), 2, 0.02f, 275, snow);
            Cone(head.body, new Vector3(0f, 1.8f, 0.29f), new Vector3(0.04f, -0.05f, 1f), 0.055f, 0.38f, Swatch.ClothOrange);
            head.body.Prism(new Vector3(0f, 2.03f, -0.02f), 0.33f, 0.33f, 0.035f, 10, Swatch.Soot);
            head.body.Prism(new Vector3(0f, 2.06f, -0.02f), 0.21f, 0.235f, 0.27f, 10, Swatch.CharLeatherDark);
            head.body.Prism(new Vector3(0f, 2.07f, -0.02f), 0.225f, 0.228f, 0.06f, 10, Swatch.ClothRed);
            for (int side = -1; side <= 1; side += 2)
            {
                head.body.Blob(new Vector3(side * 0.12f, 1.885f, 0.275f), new Vector3(0.05f, 0.055f, 0.035f), 0, 0.08f, 276, Swatch.Soot);
                head.body.Box(new Vector3(side * 0.125f, 1.965f, 0.275f), Quaternion.Euler(-14f, side * 16f, side * 20f), new Vector3(0.12f, 0.024f, 0.03f), Swatch.Soot);
            }
            LimbKit jaw = AddLimb("boca", new Vector3(0f, 1.7f, 0.1f), "cabeca");
            for (int i = 0; i < 6; i++)
            {
                float a = (-36f + i * 14.4f) * Mathf.Deg2Rad;
                jaw.body.Blob(new Vector3(Mathf.Sin(a) * 0.3f, 1.68f + Mathf.Abs(i - 2.5f) * 0.012f, Mathf.Cos(a) * 0.3f), new Vector3(0.03f, 0.028f, 0.022f), 0, 0.1f, 277 + i, Swatch.Soot);
            }
            jaw.body.Blob(new Vector3(0f, 1.63f, 0.15f), new Vector3(0.2f, 0.07f, 0.17f), 1, 0.02f, 284, d => d.y > 0.3f ? Swatch.CharMouth : Swatch.Snow);
            for (int i = 0; i < 5; i++) Cone(jaw.body, new Vector3(-0.12f + i * 0.06f, 1.655f, 0.26f + (i == 2 ? 0.04f : i % 4 == 0 ? -0.03f : 0.02f)), new Vector3(0f, 1f, 0.1f), 0.022f, 0.085f, Swatch.Ice);
            LimbKit rage = AddLimb("ira", new Vector3(0f, 1.8f, 0f), "cabeca");
            for (int side = -1; side <= 1; side += 2) rage.shine.Blob(new Vector3(side * 0.12f, 1.885f, 0.3f), new Vector3(0.06f, 0.058f, 0.035f), 1, 0f, 285, Swatch.Xp);
            rage.shine.Box(new Vector3(0f, 1.72f, 0.298f), new Vector3(0.24f, 0.035f, 0.02f), Swatch.Xp);
            StickArm("bracoE", -1);
            StickArm("bracoD", 1);
            Enemy enemy = NewEnemy("BonecoNeve", 0.55f, 2.1f);
            AddVisual(enemy, SaveMesh(kit, "BonecoNeve"), null);
            Body(enemy, "boneco_neve", "Boneco de Neve", 120f, 4f, 13f);
            Melee(enemy, 2.1f, 0.5f, 1.4f, 3f, 5f);
            Reward(enemy, 5, 9, "tundra", DropOf("agua", 1, 2, 0.5f), DropOf("madeira", 2, 5, 0.6f));
            enemy.moveStyle = MoveStyle.Hop;
            enemy.headCenter = new Vector3(0f, 1.82f, 0.02f);
            enemy.headRadius = 0.36f;
            enemy.aggroRange = 24f;
            enemy.acceleration = 16f;
            enemy.turnSharpness = 7f;
            enemy.knockbackScale = 0.4f;
            enemy.jumpSpeed = 5.5f;
            enemy.slowOnHit = 0.25f;
            enemy.slowSeconds = 1.6f;
            EnemyAnimator animator = Look(enemy, 0.2f, 1.25f, 0.08f, 1.3f);
            Sounds(animator, SfxId.EnemyGrowl, 0.85f, 9f, SfxId.EnemyAttack, SfxId.IceCrack);
            GameObject death = DeathVfx("BonecoNeveMorte", Swatch.White, Swatch.SnowShadow, 40, 0.34f, 6f);
            AddBits(death, Swatch.Soot, Swatch.ClothOrange, 8, 0.14f, 6f);
            Effects(enemy, HitVfx("BonecoNeveAcerto", Swatch.White, Swatch.SnowShadow), SaveVfx(death, 1.1f));
            EnemyBehaviourMimic mimic = Behave<EnemyBehaviourMimic>(enemy);
            mimic.wakeRenderers = animator.FindPart("ira").GetComponentsInChildren<Renderer>(true);
            mimic.wakeVfxPrefab = SaveVfx(Burst("BonecoAcorda", 0.9f, 34, 5f, 0.34f, Swatch.White, Swatch.SnowShadow, 1f, 78f, 0.5f), 1.1f);
            var ball = new MeshKit();
            ball.Blob(Vector3.zero, Vector3.one * 0.19f, 1, 0.08f, 286, snow);
            GameObject splat = SaveVfx(Burst("BolaNeveRespingo", 0.6f, 22, 5f, 0.24f, Swatch.White, Swatch.Frost, 1.4f, 70f, 0.3f), 0.8f);
            mimic.lobPrefab = LobPrefab("BolaNeve", ball, false, Swatch.White, Swatch.SnowShadow, splat, SfxId.ImpactDirt, 1.3f);
            mimic.lobMuzzle = new Vector3(0.55f, 1.9f, 0.4f);
            mimic.lobSpeed = 15f;
            mimic.lobArch = 1.5f;
            mimic.lobRadius = 1.5f;
            mimic.lobSlow = 35f;
            mimic.lobSlowSeconds = 1.8f;
            mimic.lobKnockback = 2.5f;
            mimic.lobSource = DamageSource.Melee;
            mimic.lobColor = new Color(0.62f, 0.86f, 1f, 1f);
            mimic.lobSound = SfxId.Throw;
            mimic.lobPitch = 0.8f;
            SaveEnemy(enemy, "BonecoNeve");
        }

        static void StickArm(string name, int side)
        {
            Vector3 shoulder = new Vector3(side * 0.38f, 1.22f, 0.02f);
            LimbKit arm = AddLimb(name, shoulder);
            Vector3 elbow = shoulder + new Vector3(side * 0.36f, -0.06f, 0.05f);
            Vector3 wrist = elbow + new Vector3(side * 0.28f, -0.2f, 0.09f);
            Tapered(arm.body, shoulder - new Vector3(side * 0.06f, 0f, 0f), elbow, 0.04f, 0.034f, 6, Swatch.RootDark);
            Tapered(arm.body, elbow, wrist, 0.034f, 0.024f, 6, Swatch.BarkDark);
            for (int i = -1; i <= 1; i++) Tapered(arm.body, wrist, wrist + new Vector3(side * (0.13f - Mathf.Abs(i) * 0.02f), -0.05f + i * 0.09f, 0.05f + i * 0.05f), 0.02f, 0.005f, 5, Swatch.RootDark);
            Tapered(arm.body, Vector3.Lerp(shoulder, elbow, 0.6f), Vector3.Lerp(shoulder, elbow, 0.6f) + new Vector3(side * 0.06f, 0.16f, 0f), 0.018f, 0.004f, 5, Swatch.RootDark);
        }

        static void BuildAssombracao()
        {
            var kit = new MeshKit();
            System.Func<float, float, Swatch> cloak = (along, angle) => Mathf.Sin(angle * Mathf.Deg2Rad * 6f) > 0.3f ? Swatch.GhostBlue : along > 0.7f ? Swatch.Frost : Swatch.GlacierBlue;
            Vector3[] body = { new Vector3(0f, 0.95f, -0.05f), new Vector3(0f, 1.2f, 0f), new Vector3(0f, 1.48f, 0.02f), new Vector3(0f, 1.66f, 0.03f), new Vector3(0f, 1.76f, 0.05f) };
            Vector2[] girth = { new Vector2(0.27f, 0.2f), new Vector2(0.27f, 0.2f), new Vector2(0.35f, 0.21f), new Vector2(0.29f, 0.18f), new Vector2(0.13f, 0.12f) };
            Loft(kit, body, girth, 12, Vector3.back, cloak);
            for (int i = 0; i < 3; i++) kit.Box(new Vector3(0f, 1.22f + i * 0.1f, 0.21f), Quaternion.Euler(-5f, 0f, 0f), new Vector3(0.24f - i * 0.02f, 0.03f, 0.04f), Swatch.White);
            Vector3[] hood = { new Vector3(0f, 1.7f, -0.05f), new Vector3(0f, 1.88f, -0.03f), new Vector3(0f, 2.06f, -0.01f), new Vector3(0f, 2.21f, -0.07f), new Vector3(0f, 2.3f, -0.2f), new Vector3(0f, 2.28f, -0.36f) };
            Vector2[] hoodGirth = { new Vector2(0.16f, 0.14f), new Vector2(0.24f, 0.22f), new Vector2(0.25f, 0.23f), new Vector2(0.18f, 0.17f), new Vector2(0.09f, 0.09f), new Vector2(0.015f, 0.015f) };
            Loft(kit, hood, hoodGirth, 10, Vector3.back, cloak);
            kit.Blob(new Vector3(0f, 1.96f, 0.13f), new Vector3(0.18f, 0.22f, 0.11f), 1, 0f, 291, Swatch.CharLens);
            LimbKit jaw = AddLimb("boca", new Vector3(0f, 1.87f, 0.22f));
            jaw.body.Blob(new Vector3(0f, 1.85f, 0.22f), new Vector3(0.055f, 0.055f, 0.035f), 1, 0f, 292, Swatch.Black);
            LimbKit gaze = AddLimb("olhar", new Vector3(0f, 1.99f, 0.22f));
            for (int side = -1; side <= 1; side += 2) gaze.shine.Box(new Vector3(side * 0.075f, 2f, 0.235f), Quaternion.Euler(0f, side * 14f, side * 16f), new Vector3(0.085f, 0.055f, 0.03f), Swatch.Xp);
            LimbKit tail = AddLimb("cauda", new Vector3(0f, 1f, -0.02f));
            Vector3[] skirt = { new Vector3(0f, 1.02f, -0.05f), new Vector3(0f, 0.8f, -0.09f), new Vector3(0f, 0.56f, -0.16f) };
            Vector2[] skirtGirth = { new Vector2(0.27f, 0.2f), new Vector2(0.31f, 0.24f), new Vector2(0.27f, 0.22f) };
            Loft(tail.body, skirt, skirtGirth, 12, Vector3.back, cloak);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 40f * Mathf.Deg2Rad;
                float reach = 0.3f + i % 3 * 0.11f;
                var from = new Vector3(Mathf.Cos(angle) * 0.23f, 0.6f, -0.16f + Mathf.Sin(angle) * 0.19f);
                Tapered(tail.body, from, from + new Vector3(Mathf.Cos(angle) * 0.05f, -reach, Mathf.Sin(angle) * 0.05f - 0.1f), 0.085f, 0f, 4, i % 2 == 0 ? Swatch.GhostBlue : Swatch.Frost);
            }
            SpectreArm("bracoE", -1);
            SpectreArm("bracoD", 1);
            Enemy enemy = NewEnemy("Assombracao", 0.4f, 2.2f);
            AddVisual(enemy, SaveMesh(kit, "Assombracao"), null);
            Body(enemy, "assombracao", "Assombração", 75f, 3.9f, 14f);
            Melee(enemy, 1.9f, 0.6f, 1.6f, 2f, 1.5f);
            Reward(enemy, 6, 10, "tundra", DropOf("pano", 1, 3, 0.5f));
            enemy.moveStyle = MoveStyle.Fly;
            enemy.headCenter = new Vector3(0f, 2.12f, 0.02f);
            enemy.headRadius = 0.32f;
            enemy.aggroRange = 30f;
            enemy.acceleration = 9f;
            enemy.turnSharpness = 6f;
            enemy.knockbackScale = 0.5f;
            enemy.jumpSpeed = 0f;
            enemy.slowOnHit = 0.35f;
            enemy.slowSeconds = 2f;
            EnemyAnimator animator = Look(enemy, 0.16f, 1f, 0.03f, 1.1f);
            Sounds(animator, SfxId.GhostWail, 1f, 9f, SfxId.Whoosh, SfxId.GhostWail);
            animator.windupLean = -8f;
            animator.strikeLean = 20f;
            GameObject death = DeathVfx("AssombracaoMorte", Swatch.Frost, Swatch.GhostBlue, 34, 0.3f, 3.5f);
            Effects(enemy, HitVfx("AssombracaoAcerto", Swatch.Frost, Swatch.GhostBlue), SaveVfx(death, 1.1f));
            Material veilMaterial = GhostMaterial("AssombracaoVeu", new Color(0.16f, 0.2f, 0.27f, 1f));
            Material gazeMaterial = GhostMaterial("AssombracaoOlhar", new Color(2f, 2f, 2f, 1f));
            var veil = new List<Renderer>();
            var eyes = new List<Renderer>();
            foreach (Renderer renderer in enemy.GetComponentsInChildren<Renderer>(true))
            {
                bool gazing = renderer.sharedMaterial == glow;
                renderer.sharedMaterial = gazing ? gazeMaterial : veilMaterial;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                (gazing ? eyes : veil).Add(renderer);
            }
            EnemyBehaviourSpectre spectre = Behave<EnemyBehaviourSpectre>(enemy);
            spectre.veil = veil.ToArray();
            spectre.eyes = eyes.ToArray();
            SaveEnemy(enemy, "Assombracao");
        }

        static void SpectreArm(string name, int side)
        {
            Vector3 shoulder = new Vector3(side * 0.32f, 1.56f, 0.02f);
            LimbKit arm = AddLimb(name, shoulder);
            Vector3 elbow = shoulder + new Vector3(side * 0.07f, -0.32f, -0.03f);
            Vector3 wrist = elbow + new Vector3(-side * 0.02f, -0.3f, 0.06f);
            Vector3[] sleeve = { shoulder + Vector3.up * 0.04f, elbow, wrist + new Vector3(0f, 0.04f, 0f) };
            Vector2[] girth = { new Vector2(0.1f, 0.1f), new Vector2(0.095f, 0.1f), new Vector2(0.14f, 0.17f) };
            Loft(arm.body, sleeve, girth, 8, Vector3.forward, (along, angle) => along > 0.6f ? Swatch.Frost : Swatch.GlacierBlue);
            for (int i = -1; i <= 1; i++)
            {
                Vector3 knuckle = wrist + new Vector3(i * 0.045f, -0.07f, 0.03f);
                Tapered(arm.body, wrist, knuckle, 0.028f, 0.02f, 5, Swatch.White);
                Tapered(arm.body, knuckle, knuckle + new Vector3(i * 0.05f, -0.2f, 0.06f), 0.02f, 0.003f, 5, Swatch.White);
            }
            Tapered(arm.body, wrist, wrist + new Vector3(-side * 0.09f, -0.1f, 0.05f), 0.022f, 0.003f, 5, Swatch.White);
        }

        static void BuildDuendeCorneteiro()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                MeshKit leg = Joint(new Vector3(side * 0.11f, 0.36f, 0f), side, false);
                Tapered(leg, new Vector3(side * 0.11f, 0.38f, 0f), new Vector3(side * 0.12f, 0.12f, 0.02f), 0.075f, 0.06f, 6, Swatch.CharLeatherDark);
                leg.Prism(new Vector3(side * 0.12f, 0.12f, 0.02f), 0.09f, 0.095f, 0.07f, 7, Swatch.CharFur);
                leg.Blob(new Vector3(side * 0.12f, 0.07f, 0.07f), new Vector3(0.09f, 0.07f, 0.16f), 1, 0.03f, 301, Swatch.Leather);
                Cone(leg, new Vector3(side * 0.12f, 0.08f, 0.2f), new Vector3(0f, 0.9f, 0.7f), 0.04f, 0.1f, Swatch.Leather);
                MeshKit arm = Joint(new Vector3(side * 0.24f, 0.74f, 0.02f), -side, true);
                Tapered(arm, new Vector3(side * 0.22f, 0.76f, 0.02f), new Vector3(side * 0.31f, 0.56f, 0.06f), 0.075f, 0.065f, 6, Swatch.Leather);
                Tapered(arm, new Vector3(side * 0.31f, 0.56f, 0.06f), new Vector3(side * 0.27f, 0.45f, 0.2f), 0.05f, 0.045f, 6, Swatch.FernGreen);
                arm.Blob(new Vector3(side * 0.26f, 0.43f, 0.24f), Vector3.one * 0.06f, 1, 0.04f, 302, Swatch.FernGreen);
            }
            Vector3[] coat = { new Vector3(0f, 0.27f, -0.01f), new Vector3(0f, 0.42f, 0f), new Vector3(0f, 0.6f, 0f), new Vector3(0f, 0.8f, 0.01f), new Vector3(0f, 0.88f, 0.02f) };
            Vector2[] girth = { new Vector2(0.27f, 0.23f), new Vector2(0.25f, 0.21f), new Vector2(0.23f, 0.18f), new Vector2(0.21f, 0.16f), new Vector2(0.11f, 0.1f) };
            Loft(kit, coat, girth, 10, Vector3.back, (along, angle) => along < 0.15f ? Swatch.CharFurDark : along > 0.6f ? Swatch.Leather : Swatch.CharLeatherDark);
            kit.Prism(new Vector3(0f, 0.47f, 0f), 0.255f, 0.25f, 0.055f, 10, Swatch.CharLeatherDark);
            kit.Box(new Vector3(0f, 0.5f, 0.225f), new Vector3(0.08f, 0.07f, 0.03f), Swatch.Brass);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 40f * Mathf.Deg2Rad;
                kit.Blob(new Vector3(Mathf.Cos(angle) * 0.17f, 0.85f, Mathf.Sin(angle) * 0.14f + 0.01f), new Vector3(0.075f, 0.06f, 0.075f), 0, 0.16f, 303 + i, i % 2 == 0 ? Swatch.CharFur : Swatch.YetiFur);
            }
            LimbKit head = AddLimb("cabeca", new Vector3(0f, 0.9f, 0.02f));
            head.body.Blob(new Vector3(0f, 1.02f, 0.05f), new Vector3(0.18f, 0.165f, 0.17f), 1, 0.03f, 312, Swatch.FernGreen);
            Tapered(head.body, new Vector3(0f, 1.01f, 0.18f), new Vector3(0f, 0.95f, 0.4f), 0.055f, 0.022f, 6, Swatch.CactusDark);
            head.body.Box(new Vector3(0f, 0.915f, 0.19f), new Vector3(0.15f, 0.025f, 0.05f), Swatch.CharMouth);
            for (int side = -1; side <= 1; side += 2)
            {
                Cone(head.body, new Vector3(side * 0.06f, 0.905f, 0.21f), Vector3.up, 0.014f, 0.05f, Swatch.CharTeeth);
                Sheet(head.body, Swatch.CharBlush, Swatch.FernGreen, new Vector3(0f, 0.15f, 1f), new Vector3(side * 0.15f, 1.08f, 0.05f), new Vector3(side * 0.47f, 1.12f, -0.04f), new Vector3(side * 0.16f, 0.94f, 0.05f));
                Tapered(head.body, new Vector3(side * 0.15f, 1.08f, 0.04f), new Vector3(side * 0.47f, 1.12f, -0.04f), 0.03f, 0.008f, 5, Swatch.CactusDark);
                GlowEye(head.eyes, head.body, new Vector3(side * 0.078f, 1.045f, 0.185f), new Vector3(0.05f, 0.042f, 0.035f), new Vector3(side * 0.2f, 0f, 1f), Swatch.BlossomYellow);
                head.body.Box(new Vector3(side * 0.08f, 1.1f, 0.2f), Quaternion.Euler(0f, 0f, side * 22f), new Vector3(0.12f, 0.03f, 0.05f), Swatch.CactusDark);
            }
            Vector3[] hood = { new Vector3(0f, 0.98f, -0.04f), new Vector3(0f, 1.12f, -0.02f), new Vector3(0f, 1.24f, -0.03f), new Vector3(0f, 1.4f, -0.09f), new Vector3(0f, 1.49f, -0.22f), new Vector3(0f, 1.44f, -0.36f) };
            Vector2[] hoodGirth = { new Vector2(0.19f, 0.15f), new Vector2(0.215f, 0.19f), new Vector2(0.17f, 0.16f), new Vector2(0.1f, 0.1f), new Vector2(0.055f, 0.055f), new Vector2(0.03f, 0.03f) };
            Loft(head.body, hood, hoodGirth, 9, Vector3.back, (along, angle) => along < 0.45f ? Swatch.CharFurDark : Swatch.ClothBrown);
            head.body.Blob(new Vector3(0f, 1.41f, -0.38f), Vector3.one * 0.055f, 0, 0.12f, 313, Swatch.Bone);
            for (int i = 0; i < 8; i++)
            {
                float angle = (-105f + i * 30f) * Mathf.Deg2Rad;
                head.body.Blob(new Vector3(Mathf.Sin(angle) * 0.205f, 1.155f - Mathf.Abs(i - 3.5f) * 0.018f, Mathf.Cos(angle) * 0.18f), new Vector3(0.065f, 0.045f, 0.055f), 0, 0.14f, 314 + i, Swatch.CharFur);
            }
            LimbKit horn = AddLimb("trompa", new Vector3(0f, 0.82f, 0.22f));
            Vector3[] curve = { new Vector3(0f, 0.8f, 0.27f), new Vector3(0f, 0.68f, 0.3f), new Vector3(0f, 0.53f, 0.36f), new Vector3(0f, 0.4f, 0.48f), new Vector3(0f, 0.34f, 0.64f), new Vector3(0f, 0.38f, 0.78f) };
            float[] bore = { 0.028f, 0.042f, 0.062f, 0.088f, 0.125f, 0.18f };
            var bores = new Vector2[bore.Length];
            for (int i = 0; i < bore.Length; i++) bores[i] = new Vector2(bore[i], bore[i]);
            Loft(horn.body, curve, bores, 9, Vector3.back, (along, angle) => along > 0.99f ? Swatch.Soot : along > 0.7f ? Swatch.Bone : Swatch.CharCanvas);
            for (int i = 1; i < 5; i += 2) Tapered(horn.body, curve[i], Vector3.Lerp(curve[i], curve[i + 1], 0.22f), bore[i] * 1.2f, bore[i] * 1.25f, 9, Swatch.Brass);
            Tapered(horn.body, Vector3.Lerp(curve[5], curve[4], 0.16f), curve[5] + (curve[5] - curve[4]).normalized * 0.005f, 0.188f, 0.2f, 10, Swatch.Brass);
            Vector3 mouth = (curve[5] - curve[4]).normalized;
            Tapered(horn.body, curve[5] + mouth * 0.002f, curve[5] + mouth * 0.012f, 0.165f, 0.165f, 10, Swatch.Soot);
            Limb(kit, new Vector3(-0.17f, 0.84f, 0.05f), new Vector3(0.1f, 0.56f, 0.23f), 0.035f, Swatch.CharLeatherDark);
            Enemy enemy = NewEnemy("DuendeCorneteiro", 0.32f, 1.35f);
            AddVisual(enemy, SaveMesh(kit, "DuendeCorneteiro"), null);
            Body(enemy, "duende_corneteiro", "Duende Corneteiro", 60f, 4.6f, 8f);
            Melee(enemy, 1.5f, 0.35f, 1f, 2.5f, 1f);
            Reward(enemy, 8, 14, "tundra", DropOf("municao_308", 2, 5, 0.3f), DropOf("pano", 1, 2, 0.4f));
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headCenter = new Vector3(0f, 1.07f, 0.03f);
            enemy.headRadius = 0.25f;
            enemy.aggroRange = 32f;
            enemy.acceleration = 26f;
            enemy.turnSharpness = 11f;
            enemy.knockbackScale = 1.1f;
            enemy.jumpSpeed = 6.5f;
            EnemyAnimator animator = Look(enemy, 0.07f, 0.8f, 0.05f, 0.9f);
            Sounds(animator, SfxId.EnemyGrowl, 1.7f, 8f, SfxId.EnemyAttack, SfxId.Kill);
            animator.windupLean = 0f;
            Effects(enemy, HitVfx("DuendeCorneteiroAcerto", Swatch.FernGreen, Swatch.Blood), SaveVfx(DeathVfx("DuendeCorneteiroMorte", Swatch.FernGreen, Swatch.CharFurDark, 20, 0.2f, 5f), 0.9f));
            EnemyBehaviourCaller caller = Behave<EnemyBehaviourCaller>(enemy);
            caller.packIds = new[] { "lobo", "gosma_gelo" };
            caller.hornTip = new Vector3(0f, 1.4f, 0.75f);
            GameObject call = BuildKit.NewObject("CorneteiroChamado");
            ParticleSystem notes = BuildKit.AddBurstParticles(call, particle, 10, 0.7f, 7f, 0.2f);
            ConfigureBurst(notes, Swatch.Gold, Swatch.Flash, -0.1f, 34f, 0.12f);
            ParticleSystem.ShapeModule shape = notes.shape;
            shape.rotation = Vector3.zero;
            caller.callVfxPrefab = SaveVfx(call, 0.9f);
            SaveEnemy(enemy, "DuendeCorneteiro");
        }
    }
}
