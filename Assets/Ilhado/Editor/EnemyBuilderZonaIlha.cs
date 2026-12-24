using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string abyssFolder = "BICHOS";

        static GameObject abyssPuddle;

        static void BuildAbyss()
        {
            BuildKit.EnsureFolder(undeadMeshes);
            foreach ((string file, System.Action build) in new (string, System.Action)[] { ("afogado", BuildAfogado), ("lanterna", BuildLanterna), ("caranguejo_broca", BuildCaranguejoBroca), ("mergulhador", BuildMergulhador) })
            {
                if (!File.Exists(BlenderModel.folder + "/" + abyssFolder + "/" + file + ".bytes"))
                {
                    Debug.LogWarning("[Builder] Criatura do fundo sem modelo: " + file);
                    continue;
                }
                try
                {
                    build();
                }
                catch (System.Exception error)
                {
                    Debug.LogException(error);
                }
            }
        }

        static Material AbyssWater()
        {
            var material = new Material(Shader.Find("Ilhado/DeepPuddle")) { name = "PocaNegra" };
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/PocaNegra.mat");
        }

        static ParticleSystem Wet(ParticleSystem system)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(Swatch.DeepSkinDark), (Color)Palette.ColorOf(Swatch.DeepBlue));
            float widest = main.startSize.constantMax;
            main.startSize = new ParticleSystem.MinMaxCurve(widest * 0.26f, widest * 0.58f);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = emission.rateOverTime.constantMax * 1.5f;
            for (int i = 0; i < emission.burstCount; i++)
            {
                ParticleSystem.Burst burst = emission.GetBurst(i);
                burst.count = Mathf.CeilToInt(burst.count.constantMax * 1.6f);
                emission.SetBurst(i, burst);
            }
            main.startRotation3D = false;
            main.startRotation = 0f;
            ParticleSystem.RotationOverLifetimeModule turn = system.rotationOverLifetime;
            turn.enabled = false;
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 1.15f;
            renderer.velocityScale = 0.05f;
            renderer.cameraVelocityScale = 0f;
            renderer.sharedMaterial = BuildKit.SaveAsset(new Material(Shader.Find("Ilhado/DeepDrop")) { name = "GotaNegra" }, AssetPaths.materials + "/GotaNegra.mat");
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.maxParticleSize = 0.2f;
            renderer.alignment = ParticleSystemRenderSpace.View;
            renderer.SetActiveVertexStreams(new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV });
            return system;
        }

        static void Wet(GameObject root)
        {
            foreach (ParticleSystem system in root.GetComponentsInChildren<ParticleSystem>(true)) Wet(system);
        }

        static Mesh AbyssDisc()
        {
            var mesh = new Mesh { name = "PocaDisco" };
            mesh.vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) };
            mesh.uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
            mesh.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, undeadMeshes + "/PocaDisco.asset");
        }

        static EnemyPuddle AddPuddle(GameObject target, float spread)
        {
            var puddle = target.AddComponent<EnemyPuddle>();
            puddle.surface = BuildKit.AddMesh(target, AbyssDisc(), AbyssWater(), false);
            puddle.bubbles = Wet(Loop(target.transform, "Bolhas", Swatch.DeepPale, Swatch.DeepSkin, 3f, 0.5f, 0.5f, 0.08f, spread, 0.3f));
            ParticleSystem.MainModule main = puddle.bubbles.main;
            main.playOnAwake = true;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            return puddle;
        }

        static GameObject AbyssPuddle()
        {
            if (abyssPuddle != null) return abyssPuddle;
            GameObject root = BuildKit.NewObject("PocaNegra");
            AddPuddle(root, 0.42f);
            abyssPuddle = BuildKit.SavePrefab(root, vfxFolder + "/PocaNegra.prefab");
            return abyssPuddle;
        }

        static GameObject AbyssSplash(string name, int count, float speed, float size, float radius)
        {
            GameObject root = Burst(name, 0.85f, count, speed, size, Swatch.DeepSkinDark, Swatch.DeepBlack, 1.9f, 42f, radius);
            AddBits(root, Swatch.DeepPale, Swatch.DeepSkin, count, size * 0.4f, speed * 1.2f);
            Wet(root);
            return SaveVfx(root, 1f);
        }

        static EnemyAnimator AbyssLook(Enemy enemy, float stride, float interval, SfxId voice, SfxId attack, SfxId death, GameObject hit, GameObject burst)
        {
            EnemyAnimator animator = UndeadLook(enemy, stride, 1f, interval);
            Sounds(animator, voice, 1f, interval, attack, death);
            animator.windupGrowl = false;
            Effects(enemy, hit, burst);
            return animator;
        }

        static void BuildAfogado()
        {
            Enemy enemy = NewEnemy("Afogado", 0.36f, 1.8f);
            Dictionary<string, Transform> bones = AddUndead(enemy, "afogado", abyssFolder);
            Body(enemy, "afogado", "Afogado", 130f, 2.75f, 17f);
            Melee(enemy, 1.95f, 0.55f, 1.4f, 2.8f, 2.2f);
            Reward(enemy, 4, 9, "ilha", DropOf("corda", 1, 2, 0.28f), DropOf("municao_9mm", 4, 12, 0.2f), DropOf("cartucho_12", 2, 5, 0.14f), DropOf("bandagem", 1, 1, 0.1f));
            enemy.headCenter = new Vector3(0f, 1.4f, 0.5f);
            enemy.headRadius = 0.28f;
            enemy.headFraction = 0.8f;
            enemy.aggroRange = 22f;
            enemy.acceleration = 13f;
            enemy.turnSharpness = 6f;
            enemy.knockbackScale = 0.8f;
            enemy.jumpSpeed = 5f;
            enemy.corpseTime = 3.5f;
            GameObject death = Burst("AfogadoMorte", 0.8f, 30, 4.2f, 0.13f, Swatch.DeepSkinDark, Swatch.DeepBlack, 1.9f, 66f, 0.22f);
            Wet(death);
            AddBits(death, Swatch.Bone, Swatch.MummyCloth, 6, 0.09f, 4.5f);
            AbyssLook(enemy, 0.86f, 6.5f, SfxId.DrownedIdle, SfxId.DrownedAttack, SfxId.DrownedDeath, HitVfx("AfogadoAcerto", Swatch.DeepSkinDark, Swatch.DeepMaw), SaveVfx(death, 0.9f));
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            body.gait = new UndeadGait { reach = 26f, knee = 42f, drag = 0.45f, sway = 11f, lean = 38f, armSpread = 9f, reachL = 58f, reachR = 30f };
            var drowned = Behave<EnemyBehaviourDrowned>(enemy);
            drowned.lieBox = LieBox(enemy, new Vector3(0f, 0.18f, 0f), new Vector3(0.8f, 0.36f, 1.9f));
            drowned.splashVfx = AbyssSplash("AguaNegraJorro", 30, 5.2f, 0.17f, 0.45f);
            drowned.puddlePrefab = AbyssPuddle();
            GameObject pool = BuildKit.NewObject("Poca", enemy.transform);
            pool.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            pool.transform.localScale = new Vector3(2.5f, 1f, 2.5f);
            drowned.ownPuddle = AddPuddle(pool, 0.4f);
            drowned.drips = Wet(Loop(bones["peito"], "Pingos", Swatch.DeepSkinDark, Swatch.DeepBlue, 11f, 0.75f, 0.1f, 0.045f, 0.24f, 1.1f));
            var ball = new MeshKit();
            ball.Blob(Vector3.zero, new Vector3(0.21f, 0.19f, 0.25f), 2, 0.05f, 71, d => d.y > 0.2f ? Swatch.DeepBlue : Swatch.DeepBlack);
            ball.Blob(new Vector3(0.1f, 0.06f, -0.24f), Vector3.one * 0.09f, 1, 0.04f, 72, Swatch.DeepBlue);
            ball.Blob(new Vector3(-0.08f, -0.02f, -0.34f), Vector3.one * 0.055f, 1, 0.04f, 73, Swatch.DeepBlue);
            drowned.lobPrefab = LobPrefab("AguaNegraBola", ball, false, Swatch.DeepSkinDark, Swatch.DeepBlack, AbyssSplash("AguaNegraRespingo", 24, 4.4f, 0.15f, 0.5f), SfxId.DrownedSpit, 1.5f);
            GameObject spit = PrefabUtility.LoadPrefabContents(vfxFolder + "/AguaNegraBola.prefab");
            Wet(spit);
            spit.GetComponent<EnemyLobVisual>().ball.GetComponent<MeshRenderer>().sharedMaterial = AbyssSlick();
            PrefabUtility.SaveAsPrefabAsset(spit, vfxFolder + "/AguaNegraBola.prefab");
            PrefabUtility.UnloadPrefabContents(spit);
            drowned.lobPrefab = BuildKit.Load<GameObject>(vfxFolder + "/AguaNegraBola.prefab");
            drowned.lobMuzzle = new Vector3(0f, 1.35f, 0.7f);
            drowned.lobSpeed = 11f;
            drowned.lobArch = 1.5f;
            drowned.lobRadius = 1.55f;
            drowned.lobShare = 0.55f;
            drowned.lobSlow = 30f;
            drowned.lobSlowSeconds = 1.6f;
            drowned.lobSource = DamageSource.Melee;
            drowned.lobColor = Palette.ColorOf(Swatch.DeepGlow);
            drowned.lobSound = SfxId.DrownedSpit;
            drowned.lobPitch = 1.2f;
            SaveEnemy(enemy, "Afogado");
        }

        static Light AbyssLamp(Transform parent, Vector3 place, Swatch tone, float range, float intensity)
        {
            GameObject holder = BuildKit.NewObject("Luz", parent, Layers.enemy);
            holder.transform.localPosition = place;
            var lamp = holder.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = Palette.ColorOf(tone);
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        static void BuildLanterna()
        {
            Enemy enemy = NewEnemy("Lanterna", 0.4f, 2f);
            Dictionary<string, Transform> bones = AddUndead(enemy, "lanterna", abyssFolder);
            Body(enemy, "lanterna", "Lanterna", 175f, 4.5f, 16f);
            Melee(enemy, 2.05f, 0.42f, 1.15f, 3f, 2f);
            Reward(enemy, 7, 14, "ilha", DropOf("municao_556", 5, 14, 0.24f), DropOf("metal", 2, 5, 0.3f), DropOf("kit_medico", 1, 1, 0.08f));
            enemy.headCenter = new Vector3(0f, 1.72f, 0.62f);
            enemy.headRadius = 0.36f;
            enemy.headFraction = 0.82f;
            enemy.aggroRange = 24f;
            enemy.leashRange = 48f;
            enemy.acceleration = 20f;
            enemy.turnSharpness = 9f;
            enemy.knockbackScale = 0.75f;
            enemy.jumpSpeed = 6f;
            enemy.corpseTime = 3.5f;
            GameObject death = Burst("LanternaMorte", 0.8f, 20, 4f, 0.16f, Swatch.DeepBlue, Swatch.DeepBlack, 1.8f, 66f, 0.22f);
            AddBits(death, Swatch.DeepGlow, Swatch.DeepGlow, 12, 0.08f, 5f);
            AbyssLook(enemy, 1.35f, 6f, SfxId.CrabVoice, SfxId.DrownedAttack, SfxId.LureDeath, HitVfx("LanternaAcerto", Swatch.DeepBlue, Swatch.DeepMaw), SaveVfx(death, 0.9f));
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.voicePitch = 0.78f;
            animator.aggroSound = SfxId.LureScream;
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            body.gait = new UndeadGait { reach = 33f, knee = 48f, drag = 0f, sway = 7f, lean = 47f, armSpread = 14f, reachL = 58f, reachR = 54f };
            body.fallTime = 0.75f;
            var lure = Behave<EnemyBehaviourLure>(enemy);
            lure.stalk = new[] { bones["haste1"], bones["haste2"], bones["haste3"] };
            lure.lamp = bones["isca"];
            var bulb = new MeshKit();
            bulb.Blob(new Vector3(0f, -0.115f, 0f), new Vector3(0.047f, 0.063f, 0.047f), 1, 0f, 5, Swatch.LureGlow);
            lure.bulb = BuildKit.AddMesh(BuildKit.NewObject("Lampada", lure.lamp, Layers.enemy), SaveMesh(bulb, "LanternaLampada"), eyeMaterial, false);
            lure.glow = AbyssLamp(lure.lamp, new Vector3(0f, -0.12f, 0.05f), Swatch.LureGlow, 10f, 4.2f);
            lure.halo = Loop(lure.lamp, "Halo", Swatch.Flash, Swatch.LureGlow, 9f, 0.4f, 0f, 0.44f, 0.001f, 0f);
            lure.halo.transform.localPosition = new Vector3(0f, -0.115f, 0f);
            ParticleSystem.MainModule ring = lure.halo.main;
            ring.playOnAwake = false;
            ring.startColor = (Color)Palette.ColorOf(Swatch.LureGlow) * 0.55f;
            ring.simulationSpace = ParticleSystemSimulationSpace.Local;
            GameObject shards = Burst("LampadaQuebra", 0.6f, 16, 4.5f, 0.07f, Swatch.LureGlow, Swatch.Flash, 1.8f, 80f, 0.05f);
            AddBits(shards, Swatch.MetalLight, Swatch.MetalDark, 10, 0.06f, 4f);
            lure.shatterVfx = SaveVfx(shards, 0.8f);
            lure.flareVfx = SaveVfx(Burst("LampadaClarao", 0.35f, 14, 9f, 0.16f, Swatch.Flash, Swatch.LureGlow, 0f, 85f, 0.05f), 0.5f);
            SaveEnemy(enemy, "Lanterna");
        }

        static Transform BrokenFloor(Enemy enemy)
        {
            var kit = new MeshKit();
            var random = new System.Random(71);
            for (int ring = 0; ring < 2; ring++)
            {
                int count = ring == 0 ? 6 : 10;
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + 0.35f * ring + (float)random.NextDouble() * 0.4f) * 360f / count;
                    float reach = ring == 0 ? 0.38f : 0.86f;
                    Quaternion turn = Quaternion.Euler(0f, angle, 0f);
                    Quaternion lean = turn * Quaternion.Euler(-(ring == 0 ? 34f : 17f) - (float)random.NextDouble() * 9f, (float)random.NextDouble() * 24f - 12f, (float)random.NextDouble() * 16f - 8f);
                    var size = new Vector3(0.34f + (float)random.NextDouble() * 0.16f, 0.09f, 0.36f + (float)random.NextDouble() * 0.16f);
                    kit.Box(turn * new Vector3(0f, 0f, reach) + Vector3.up * (ring == 0 ? 0.13f : 0.02f), lean, size, i % 3 == 0 ? Swatch.RockDark : i % 3 == 1 ? Swatch.RockMid : Swatch.ConcreteDark);
                }
            }
            GameObject mound = BuildKit.NewObject("Piso", enemy.transform);
            BuildKit.AddMesh(mound, SaveMesh(kit, "BrocaPiso"), lit);
            mound.SetActive(false);
            return mound.transform;
        }

        static void BuildCaranguejoBroca()
        {
            Enemy enemy = NewEnemy("CaranguejoBroca", 0.75f, 1.75f);
            RigKit kit = Rig(enemy, "caranguejo_broca");
            Vector3[] tips = { V(-1.3f, 0f, 0.92f), V(-1.5f, 0f, 0.04f), V(-1.26f, 0f, -0.92f) };
            for (int i = 0; i < 3; i++) kit.Pair("coxa" + (i + 1), "canela" + (i + 1), null, tips[i], i % 2 * 0.5f + i * 0.05f, i % 2 * 0.5f + i * 0.05f, 0.72f, 0.26f, 0f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 1.6f, idle = V(1.4f, 0f, 1f), bob = V(1.5f), windup = V(-6f), strike = V(8f), dead = V(6f, 0f, 5f) });
            kit.Limb("olhoE", new EnemyRig.Limb { rate = 1.3f, idle = V(6f, 0f, 7f), windup = V(24f), strike = V(-10f), spring = V(18f, 8f, 18f), dead = V(38f, 0f, 26f) });
            kit.Limb("olhoD", new EnemyRig.Limb { rate = 1.5f, offset = 1.4f, idle = V(7f, 0f, -6f), windup = V(24f), strike = V(-10f), spring = V(18f, 8f, 18f), dead = V(34f, 0f, -32f) });
            kit.Twins("mandibula", new EnemyRig.Limb { rate = 3.6f, idle = V(7f, 9f, 0f), walk = V(0f, 8f, 0f), windup = V(-14f, 24f, 0f), strike = V(8f, -12f, 0f), dead = V(16f, 14f, 0f), call = V(-10f, 22f, 0f) }, 0.7f);
            kit.rig.slopeFollow = 0.8f;
            kit.rig.variety = 0f;
            kit.rig.fallAngle = 9f;
            kit.rig.fallLift = -0.44f;
            kit.Finish();
            AddHitBox(enemy, new Vector3(0f, 0.93f, 0.08f), new Vector3(1.24f, 0.5f, 1.06f));
            AddHitBox(enemy, new Vector3(0f, 1.24f, -0.5f), new Vector3(0.98f, 0.98f, 0.92f));
            AddHitBox(enemy, new Vector3(-0.86f, 0.96f, 1.02f), new Vector3(0.38f, 0.46f, 1.1f));
            AddHitBox(enemy, new Vector3(0.78f, 0.98f, 1.4f), new Vector3(0.5f, 0.5f, 1.7f));
            Body(enemy, "caranguejo_broca", "Caranguejo-Broca", 780f, 3.1f, 26f);
            Melee(enemy, 2.7f, 0.62f, 1.5f, 3.5f, 3.4f);
            Reward(enemy, 45, 90, "ilha", DropOf("metal", 8, 18, 0.8f), DropOf("celula_trilho", 1, 3, 0.25f), DropOf("municao_50", 3, 8, 0.35f), DropOf("kit_medico", 1, 1, 0.5f));
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headCenter = new Vector3(0f, 1.53f, -1.04f);
            enemy.headRadius = 0.38f;
            enemy.headFraction = 2f;
            enemy.aggroRange = 24f;
            enemy.acceleration = 26f;
            enemy.turnSharpness = 4.5f;
            enemy.knockbackScale = 0.06f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 3f;
            enemy.corpseTime = 6f;
            EnemyAnimator animator = Look(enemy, 0.03f, 0.78f, 0.03f, 1.5f);
            Sounds(animator, SfxId.CrabVoice, 0.82f, 7f, SfxId.AnchorSwing, SfxId.CrabDeath);
            animator.deathShake = 0.3f;
            animator.windupLean = -5f;
            animator.strikeLean = 7f;
            GameObject death = Burst("BrocaMorte", 1f, 34, 6f, 0.26f, Swatch.DeepSkin, Swatch.DeepSkinDark, 1.6f, 76f, 0.6f);
            AddBits(death, Swatch.DeepMaw, Swatch.DeepGlow, 16, 0.14f, 6.5f);
            AddBits(death, Swatch.Rust, Swatch.MetalPlateDark, 14, 0.18f, 6f);
            Effects(enemy, HitVfx("BrocaAcerto", Swatch.DeepSkin, Swatch.DeepMaw), SaveVfx(death, 1.1f));
            var crab = Behave<EnemyBehaviourDrillCrab>(enemy);
            crab.drill = kit.Bone("broca");
            crab.drillAxis = new Vector3(-0.12f, -0.02f, 1f).normalized;
            crab.drillArm = kit.Bone("bracoD");
            crab.drillFore = kit.Bone("antebracoD");
            crab.clawArm = kit.Bone("bracoE");
            crab.clawFore = kit.Bone("antebracoE");
            crab.claw = kit.Bone("pincaE");
            crab.shell = kit.Bone("casco");
            crab.mound = BrokenFloor(enemy);
            crab.trail = Loop(enemy.transform, "Poeira", Swatch.StoneDust, Swatch.RockDark, 26f, 0.7f, 1.6f, 0.26f, 0.55f, 0.35f);
            crab.sparks = Loop(crab.drill, "Fagulhas", Swatch.HotSpark, Swatch.Fire, 60f, 0.35f, 5.5f, 0.05f, 0.12f, 1.4f);
            crab.sparks.transform.localPosition = new Vector3(-0.1f, 0f, 0.9f);
            crab.steam = Loop(crab.shell, "Vapor", Swatch.White, Swatch.Smoke, 16f, 0.9f, 1.7f, 0.3f, 0.2f, -0.25f);
            crab.steam.transform.localPosition = new Vector3(0f, 0.5f, -0.85f);
            foreach (ParticleSystem system in new[] { crab.trail, crab.sparks, crab.steam })
            {
                ParticleSystem.MainModule main = system.main;
                main.playOnAwake = false;
            }
            GameObject burst = Burst("BrocaEstouro", 1f, 40, 7.5f, 0.32f, Swatch.StoneDust, Swatch.RockDark, 1.1f, 62f, 0.7f);
            AddBits(burst, Swatch.RockMid, Swatch.ConcreteDark, 26, 0.24f, 8.5f);
            AddBits(burst, Swatch.HotSpark, Swatch.Fire, 18, 0.07f, 9f);
            crab.burstVfx = SaveVfx(burst, 1.2f);
            GameObject crash = Burst("BrocaBatida", 0.8f, 26, 6f, 0.22f, Swatch.StoneDust, Swatch.RockDark, 1f, 80f, 0.25f);
            AddBits(crash, Swatch.HotSpark, Swatch.Fire, 30, 0.07f, 8f);
            crab.crashVfx = SaveVfx(crash, 1f);
            crab.clangVfx = SaveVfx(Burst("BrocaFagulha", 0.25f, 7, 4.5f, 0.04f, Swatch.Flash, Swatch.HotSpark, 1.2f, 40f, 0.02f), 0.35f);
            SaveEnemy(enemy, "CaranguejoBroca");
        }

        static Material AbyssSlick()
        {
            var material = new Material(lit) { name = "AguaNegraLisa" };
            material.SetFloat("_Smoothness", 0.93f);
            material.SetFloat("_SpecularHighlights", 1f);
            material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/AguaNegraLisa.mat");
        }

        static Material AbyssGlass()
        {
            var material = new Material(lit) { name = "VidroEscafandro" };
            material.SetColor("_BaseColor", new Color(0.62f, 0.95f, 0.92f, 0.2f));
            material.SetFloat("_Smoothness", 0.94f);
            material.SetFloat("_SpecularHighlights", 1f);
            material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", (float)CullMode.Back);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/VidroEscafandro.mat");
        }

        static void BuildMergulhador()
        {
            Enemy enemy = NewEnemy("Mergulhador", 0.55f, 2.35f);
            Dictionary<string, Transform> bones = AddUndead(enemy, "mergulhador", abyssFolder);
            BlenderModel extra = BlenderModel.Load(abyssFolder + "/mergulhador_pecas");
            Transform head = bones["cabeca"];
            GameObject Piece(string part, Transform parent, Vector3 place, Material material)
            {
                GameObject piece = BuildKit.NewObject(part, parent, Layers.enemy);
                piece.transform.localPosition = place;
                BuildKit.AddMesh(piece, BuildKit.SaveMesh(extra.Part(part).ToMesh("Escafandro_" + part), undeadMeshes + "/Escafandro_" + part + ".asset"), material, material == lit);
                return piece;
            }
            Vector3 neck = new Vector3(0f, -1.72f, 0f);
            Material clear = AbyssGlass();
            Body(enemy, "mergulhador", "Mergulhador", 950f, 2.05f, 22f);
            Melee(enemy, 2.35f, 0.5f, 1.6f, 2.4f, 2.6f);
            Reward(enemy, 55, 110, "ilha", DropOf("metal", 6, 14, 0.7f), DropOf("municao_50", 4, 10, 0.4f), DropOf("foguete", 1, 2, 0.2f), DropOf("corda", 2, 4, 0.6f), DropOf("kit_medico", 1, 2, 0.6f));
            enemy.headCenter = new Vector3(0f, 1.95f, 0.45f);
            enemy.headRadius = 0.25f;
            enemy.headFraction = 2f;
            enemy.aggroRange = 25f;
            enemy.acceleration = 9f;
            enemy.turnSharpness = 4f;
            enemy.knockbackScale = 0.05f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 3f;
            enemy.corpseTime = 7f;
            GameObject death = Burst("MergulhadorMorte", 1f, 46, 5.5f, 0.17f, Swatch.DeepSkinDark, Swatch.DeepBlack, 1.9f, 72f, 0.4f);
            Wet(death);
            AddBits(death, Swatch.DeepGlow, Swatch.DeepPale, 14, 0.1f, 6f);
            AddBits(death, Swatch.Brass, Swatch.CopperWorn, 10, 0.12f, 5.5f);
            AbyssLook(enemy, 1.02f, 3.6f, SfxId.DiverBreath, SfxId.AnchorSwing, SfxId.DiverRoar, HitVfx("MergulhadorAcerto", Swatch.DiverCanvas, Swatch.DeepSkinDark), SaveVfx(death, 1.1f));
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            enemy.moveStyle = MoveStyle.Stomp;
            animator.stepSound = SfxId.DiverStep;
            animator.aggroSound = SfxId.DiverRoar;
            animator.stepShake = 0.05f;
            animator.deathShake = 0.35f;
            animator.vfxScale = 1.3f;
            animator.windupLean = -2f;
            animator.strikeLean = 3f;
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            body.gait = new UndeadGait { reach = 23f, knee = 34f, drag = 0.12f, sway = 9f, lean = 13f, armSpread = 17f, reachL = 34f, reachR = 6f };
            body.variety = 0f;
            body.fallTime = 1.15f;
            body.seat = 0.27f;
            var diver = Behave<EnemyBehaviourSuitDiver>(enemy);
            diver.anchor = Piece("ancora", bones["maoD"], new Vector3(0.009f, -0.117f, 0.024f), lit).transform;
            diver.hose = new[] { bones["mangueira1"], bones["mangueira2"], bones["mangueira3"] };
            diver.tentacles = new[] { bones["tentaA"], bones["tentaB"], bones["tentaC"] };
            diver.eye = bones["olho"];
            diver.pane = Piece("vidro", head, neck, clear);
            diver.cracks = new[] { Piece("trinca1", head, neck, lit), Piece("trinca2", head, neck, lit) };
            diver.shards = Piece("cacos", head, neck, clear);
            foreach (GameObject hidden in new[] { diver.cracks[0], diver.cracks[1], diver.shards }) hidden.SetActive(false);
            GameObject chain = BuildKit.NewObject("Corrente", enemy.transform);
            Mesh link = BuildKit.SaveMesh(extra.Part("elos").ToMesh("Escafandro_elos"), undeadMeshes + "/Escafandro_elos.asset");
            diver.links = new GameObject[36];
            for (int i = 0; i < diver.links.Length; i++)
            {
                diver.links[i] = BuildKit.NewObject("Elo" + i, chain.transform);
                BuildKit.AddMesh(diver.links[i], link, lit, false);
                diver.links[i].SetActive(false);
            }
            diver.gush = Wet(Loop(head, "Jorro", Swatch.DeepSkinDark, Swatch.DeepBlack, 150f, 0.75f, 3.4f, 0.12f, 0.09f, 1.7f));
            ParticleSystem.MainModule flow = diver.gush.main;
            flow.maxParticles = 260;
            diver.drip = Wet(Loop(head, "Goteja", Swatch.DeepSkinDark, Swatch.DeepBlue, 16f, 0.8f, 0.7f, 0.05f, 0.1f, 1.4f));
            foreach (ParticleSystem system in new[] { diver.gush, diver.drip })
            {
                system.transform.localPosition = new Vector3(0f, 0.24f, 0.3f);
                ParticleSystem.ShapeModule shape = system.shape;
                shape.rotation = new Vector3(12f, 0f, 0f);
                shape.angle = 16f;
                ParticleSystem.MainModule main = system.main;
                main.playOnAwake = false;
            }
            GameObject slam = Burst("AncoraPancada", 0.8f, 28, 5.5f, 0.24f, Swatch.StoneDust, Swatch.RockDark, 1f, 84f, 0.7f);
            AddBits(slam, Swatch.RockMid, Swatch.ConcreteDark, 16, 0.17f, 6.5f);
            AddBits(slam, Swatch.HotSpark, Swatch.Fire, 14, 0.06f, 7f);
            diver.slamVfx = SaveVfx(slam, 1f);
            GameObject pane = Burst("VidroEstoura", 0.9f, 44, 5f, 0.15f, Swatch.DeepSkinDark, Swatch.DeepBlack, 1.8f, 50f, 0.12f);
            Wet(pane);
            AddBits(pane, Swatch.Glass, Swatch.EyeWhite, 26, 0.07f, 6f);
            diver.paneVfx = SaveVfx(pane, 1f);
            GameObject strike = Burst("AncoraFinca", 0.5f, 14, 4.5f, 0.16f, Swatch.StoneDust, Swatch.RockDark, 1f, 60f, 0.12f);
            AddBits(strike, Swatch.HotSpark, Swatch.Fire, 16, 0.05f, 6f);
            diver.strikeVfx = SaveVfx(strike, 0.7f);
            AddHitCapsule(enemy, new Vector3(0f, 1f, 0f), 0.44f, 1.7f, 1);
            SaveEnemy(enemy, "Mergulhador");
        }
    }
}
