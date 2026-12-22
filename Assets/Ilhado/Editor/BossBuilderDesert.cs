using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BossBuilderDesert
    {
        public const string meshFolder = AssetPaths.meshes + "/Bosses/Deserto";
        public const string vfxFolder = AssetPaths.localPrefabs + "/Bosses/Deserto";
        public const string bossFolder = AssetPaths.netPrefabs + "/Bosses";
        public const string enemyFolder = AssetPaths.netPrefabs + "/Enemies";
        public const string materialFolder = AssetPaths.materials + "/Bosses";
        public const string darknessMaterialPath = materialFolder + "/EscuridaoFarao.mat";
        public const string turretPrefabPath = enemyFolder + "/TorretaMecha.prefab";

        struct Puff
        {
            public int count;
            public float lifetime;
            public float speed;
            public float size;
            public float gravity;
            public float cone;
            public float radius;
            public Swatch light;
            public Swatch dark;
        }

        static Material lit => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
        static Material glow => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteGlowMaterial);
        static Material particle => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.particleMaterial);
        static Material flash => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.flashMaterial);

        public static void Run()
        {
            if (lit == null || glow == null || particle == null) Debug.LogWarning("[Builder] Materiais da paleta ausentes; rode o ArtBuilder antes dos chefes do deserto.");
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(vfxFolder);
            BuildKit.EnsureFolder(bossFolder);
            BuildKit.EnsureFolder(enemyFolder);
            BuildKit.EnsureFolder(materialFolder);
            GameObject sand = SandBurst("DesertoAreia");
            GameObject eruption = Eruption("DesertoErupcao");
            BuildEscorpiao(sand, eruption);
            BuildVerme(sand, eruption);
            BuildTorreta();
            BuildMecha();
            BuildFarao();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Chefes do deserto: Escorpião Imperador, Verme da Areia, Mecha Bandido, Faraó Lich + Torreta do Mecha.");
        }

        static void BuildEscorpiao(GameObject sand, GameObject eruption)
        {
            BlenderModel model = BossShapes.Load("escorpiao_imperador");
            GameObject root = NewRoot("EscorpiaoImperador");
            EscorpiaoImperador boss = root.AddComponent<EscorpiaoImperador>();
            AddSync(root, true);
            Transform visual = Skeleton(root, boss);
            GameObject body = Bone("Corpo", visual, Vector3.zero, model, "EscorpiaoCorpo");
            AddBox(body, new Vector3(0f, 3.1f, -1.2f), new Vector3(5.6f, 3f, 12.4f));
            Piece("Olhos", body.transform, Vector3.zero, BossShapes.Save(model, "Olhos", meshFolder + "/EscorpiaoOlhos"), glow);
            GameObject fury = Piece("Furia", body.transform, Vector3.zero, BossShapes.Save(model, "Furia", meshFolder + "/EscorpiaoFuria"), glow);
            fury.SetActive(false);
            float[] hipZ = { 2.3f, 0.8f, -0.7f, -2.2f };
            var legs = new Transform[8];
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                for (int i = 0; i < 4; i++)
                {
                    int index = side * 4 + i;
                    legs[index] = Bone("Perna" + index, body.transform, new Vector3(s * 2.2f, 2.85f, hipZ[i]), model, "EscorpiaoPerna" + index).transform;
                }
            }
            var claws = new Transform[2];
            var pincers = new Transform[2];
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                GameObject claw = Bone("Garra" + side, body.transform, new Vector3(s * 2f, 3f, 4.6f), model, "EscorpiaoGarra" + side);
                AddBox(claw, new Vector3(s * 1.3f, 0.45f, 4.2f), new Vector3(2.6f, 2f, 8f));
                GameObject pincer = BossShapes.Bone("Pinca", claw.transform, new Vector3(s * 0.85f, 0.35f, 7f), model, "Pinca" + side, meshFolder + "/EscorpiaoPinca" + side);
                claws[side] = claw.transform;
                pincers[side] = pincer.transform;
            }
            float[] lengths = { 3f, 2.8f, 2.6f, 2.4f, 2.2f, 2f, 1.8f };
            float[] radii = { 1.1f, 1f, 0.92f, 0.84f, 0.76f, 0.68f, 0.6f };
            var tail = new Transform[lengths.Length];
            Transform parent = body.transform;
            var at = new Vector3(0f, 3.8f, -6.2f);
            for (int i = 0; i < lengths.Length; i++)
            {
                GameObject joint = Bone("Cauda" + i, parent, at, model, "EscorpiaoCauda" + i);
                AddCapsule(joint, new Vector3(0f, lengths[i] * 0.5f, 0f), radii[i] * 0.95f, lengths[i] + radii[i] * 0.6f, 1);
                tail[i] = joint.transform;
                parent = joint.transform;
                at = new Vector3(0f, lengths[i], 0f);
            }
            GameObject stinger = Bone("Ferrao", parent, at, model, "EscorpiaoFerrao");
            stinger.transform.localRotation = Quaternion.Euler(35f, 0f, 0f);
            AddCapsule(stinger, new Vector3(0f, 0.9f, 0f), 0.85f, 2.2f, 1);
            Piece("Veneno", stinger.transform, Vector3.zero, BossShapes.Save(model, "Veneno", meshFolder + "/EscorpiaoFerraoBrilho"), glow);
            GameObject dune = Bone("Duna", root.transform, Vector3.zero, model, "EscorpiaoDuna");
            AddLoop(dune, "Poeira", new Puff { lifetime = 1.4f, speed = 4f, size = 1.3f, gravity = 0.5f, cone = 35f, radius = 3.5f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark }, 28f);
            dune.SetActive(false);
            boss.bossId = "escorpiao_imperador";
            boss.displayName = "Escorpião Imperador";
            boss.relicItemId = "reliquia_escorpiao_imperador";
            boss.baseHealth = 6000f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 6.5f;
            boss.turnSpeed = 80f;
            boss.radius = 5f;
            boss.height = 7f;
            boss.headCenter = new Vector3(0f, 3.4f, 4.6f);
            boss.headRadius = 1.6f;
            boss.introDuration = 3.2f;
            boss.deathDuration = 6f;
            boss.contactPush = 7f;
            boss.roarPitch = 1.15f;
            boss.telegraphColor = new Color(1f, 0.14f, 0.08f, 1f);
            boss.body = body.transform;
            boss.legs = legs;
            boss.claws = claws;
            boss.pincers = pincers;
            boss.tail = tail;
            boss.tailLengths = lengths;
            boss.tailReach = 8.5f;
            boss.stingerTip = new Vector2(2.4f, 35f);
            boss.dune = dune.transform;
            boss.furyGlow = fury;
            boss.tornadoPrefab = Tornado(model);
            var effects = new GameObject[EscorpiaoImperador.fxCount];
            effects[EscorpiaoImperador.fxSand] = sand;
            effects[EscorpiaoImperador.fxPoison] = Bubbles("EscorpiaoVeneno");
            effects[EscorpiaoImperador.fxEruption] = eruption;
            effects[EscorpiaoImperador.fxImpact] = Splash("EscorpiaoFerroada", Swatch.Poison, Swatch.Goo);
            effects[EscorpiaoImperador.fxFury] = Flare("EscorpiaoFuriaFx", Swatch.Gold, Swatch.Fire);
            effects[EscorpiaoImperador.fxDeath] = Blast("EscorpiaoMorte", Swatch.ScorpionAmber, Swatch.Gold, Swatch.Poison);
            boss.fx = effects;
            boss.deathFxIndex = EscorpiaoImperador.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/EscorpiaoImperador.prefab");
        }

        static GameObject Tornado(BlenderModel model)
        {
            GameObject root = BuildKit.NewObject("TornadoAreia");
            GameObject funnel = BuildKit.NewObject("Funil", root.transform);
            BuildKit.AddMesh(funnel, BossShapes.Save(model, "Tornado", meshFolder + "/TornadoFunil"), lit, false);
            ParticleSystem dust = AddLoop(root, "Poeira", new Puff { lifetime = 1.8f, speed = 3f, size = 1.8f, gravity = -0.25f, cone = 30f, radius = 1.8f, light = Swatch.DesertSand, dark = Swatch.SandstoneDark }, 40f);
            ParticleSystem.MainModule main = dust.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 2.2f);
            return SaveLocal(root);
        }

        static void BuildVerme(GameObject sand, GameObject eruption)
        {
            BlenderModel model = BossShapes.Load("verme_areia");
            GameObject root = NewRoot("VermeAreia");
            VermeAreia boss = root.AddComponent<VermeAreia>();
            AddSync(root, false);
            Transform visual = Skeleton(root, boss);
            GameObject head = Bone("Cabeca", visual, Vector3.zero, model, "VermeCabeca");
            AddSphere(head, new Vector3(0f, 0f, -0.5f), 2.6f);
            Piece("Olhos", head.transform, Vector3.zero, BossShapes.Save(model, "Olhos", meshFolder + "/VermeOlhos"), glow);
            GameObject fury = Piece("Furia", head.transform, Vector3.zero, BossShapes.Save(model, "Furia", meshFolder + "/VermeFuria"), glow);
            fury.SetActive(false);
            Mesh jawMesh = BossShapes.Save(model, "Mandibula0", meshFolder + "/VermeMandibula");
            var jaws = new Transform[4];
            for (int i = 0; i < jaws.Length; i++)
            {
                float angle = 45f + i * 90f;
                float radians = angle * Mathf.Deg2Rad;
                GameObject jaw = Piece("Mandibula" + i, head.transform, new Vector3(Mathf.Cos(radians) * 2.15f, Mathf.Sin(radians) * 2.15f, 1.25f), jawMesh, lit);
                jaw.transform.localRotation = Quaternion.Euler(0f, 0f, angle - 90f) * Quaternion.Euler(12f, 0f, 0f);
                jaws[i] = jaw.transform;
            }
            const int count = 13;
            const float spacing = 1.8f;
            Mesh segmentMesh = BossShapes.Save(model, "Segmento0", meshFolder + "/VermeSegmento");
            Mesh tailMesh = BossShapes.Save(model, "Segmento12", meshFolder + "/VermeCauda");
            var segments = new Transform[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)(count - 1);
                float radius = Mathf.Lerp(2.45f, 0.85f, Mathf.Pow(t, 1.3f));
                bool last = i == count - 1;
                GameObject segment = Piece("Segmento" + i, visual, new Vector3(0f, 0f, -2.4f - i * spacing), last ? tailMesh : segmentMesh, lit);
                segment.transform.localScale = new Vector3(radius, radius, last ? 1.2f : spacing / 1.1f * 1.08f);
                if (last) AddCapsule(segment, new Vector3(0f, 0f, -0.7f), 0.9f, 2.4f, 2);
                else AddCapsule(segment, Vector3.zero, 0.95f, 1.15f, 2);
                segments[i] = segment.transform;
            }
            GameObject dune = Bone("Duna", root.transform, Vector3.zero, model, "VermeDuna");
            AddLoop(dune, "Poeira", new Puff { lifetime = 1.3f, speed = 4.5f, size = 1.4f, gravity = 0.6f, cone = 30f, radius = 2.6f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark }, 34f);
            dune.SetActive(false);
            var sprays = new Transform[2];
            for (int i = 0; i < sprays.Length; i++)
            {
                GameObject spray = BuildKit.NewObject("Jato" + i, root.transform, Layers.boss);
                AddLoop(spray, "Areia", new Puff { lifetime = 1.1f, speed = 9f, size = 1.4f, gravity = 1.3f, cone = 28f, radius = 1.8f, light = Swatch.DesertSand, dark = Swatch.SandstoneDark }, 45f);
                spray.SetActive(false);
                sprays[i] = spray.transform;
            }
            boss.bossId = "verme_areia";
            boss.displayName = "Verme da Areia";
            boss.relicItemId = "reliquia_verme_areia";
            boss.baseHealth = 4000f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 13f;
            boss.turnSpeed = 140f;
            boss.radius = 2.6f;
            boss.height = 5f;
            boss.headCenter = new Vector3(0f, 0f, 0f);
            boss.headRadius = 2.2f;
            boss.introDuration = 3f;
            boss.deathDuration = 6f;
            boss.contactPush = 7f;
            boss.roarPitch = 0.7f;
            boss.telegraphColor = new Color(1f, 0.14f, 0.08f, 1f);
            boss.head = head.transform;
            boss.jaws = jaws;
            boss.segments = segments;
            boss.spacing = spacing;
            boss.neckGap = 2.4f;
            boss.dune = dune.transform;
            boss.sprays = sprays;
            boss.furyGlow = fury;
            var effects = new GameObject[VermeAreia.fxCount];
            effects[VermeAreia.fxSand] = sand;
            effects[VermeAreia.fxEruption] = eruption;
            effects[VermeAreia.fxSpit] = Spit("VermeCuspe");
            effects[VermeAreia.fxFury] = FireBuilder.Rage("VermeFuriaFx");
            effects[VermeAreia.fxDeath] = Blast("VermeMorte", Swatch.WormSkin, Swatch.DesertSand, Swatch.Bone);
            boss.fx = effects;
            boss.deathFxIndex = VermeAreia.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/VermeAreia.prefab");
        }

        static void BuildTorreta()
        {
            GameObject root = BuildKit.NewObject("TorretaMecha", null, Layers.enemy);
            root.AddComponent<NetworkObject>();
            NetworkTransform sync = root.AddComponent<NetworkTransform>();
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Server;
            sync.SyncPositionX = true;
            sync.SyncPositionY = true;
            sync.SyncPositionZ = true;
            sync.SyncRotAngleX = false;
            sync.SyncRotAngleY = true;
            sync.SyncRotAngleZ = false;
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.InLocalSpace = false;
            sync.Interpolate = true;
            sync.UseHalfFloatPrecision = true;
            sync.UseUnreliableDeltas = true;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.5f;
            CharacterController controller = root.AddComponent<CharacterController>();
            controller.radius = 0.75f;
            controller.height = 1.8f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.3f;
            controller.slopeLimit = 50f;
            controller.skinWidth = 0.06f;
            controller.minMoveDistance = 0f;
            Enemy enemy = root.AddComponent<Enemy>();
            EnemyAnimator animator = root.AddComponent<EnemyAnimator>();
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.enemy);
            CreatureRig.DressTorreta(root, AssetPaths.meshes + "/Enemies", lit, glow, AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.eyeMaterial));
            GameObject hitbox = BuildKit.NewObject("Hitbox", root.transform, Layers.enemy);
            Rigidbody body = hitbox.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            AddBox(hitbox, new Vector3(0f, 1.3f, 0f), new Vector3(0.95f, 0.75f, 1f));
            AddBox(hitbox, new Vector3(0f, 1.32f, 0.85f), new Vector3(0.6f, 0.26f, 0.9f));
            AddBox(hitbox, new Vector3(0f, 0.4f, 0f), new Vector3(1.5f, 0.8f, 1.5f));
            enemy.enemyId = "torreta_mecha";
            enemy.displayName = "Torreta do Mecha";
            enemy.maxHealth = 90f;
            enemy.moveSpeed = 0f;
            enemy.damage = 0f;
            enemy.attackRange = 30f;
            enemy.attackWindup = 1f;
            enemy.attackCooldown = 2.8f;
            enemy.radius = 0.75f;
            enemy.height = 1.8f;
            enemy.headFraction = 0.75f;
            enemy.headCenter = new Vector3(0f, 1.56f, 0.42f);
            enemy.headRadius = 0.22f;
            EnemyBuilder.AddHead(enemy);
            enemy.aggroRange = 45f;
            enemy.leashRange = 0f;
            enemy.isRanged = true;
            enemy.projectileSpeed = 45f;
            enemy.projectileDamage = 4f;
            enemy.burstCount = 3;
            enemy.burstInterval = 0.1f;
            enemy.spreadAngle = 3.5f;
            enemy.muzzleOffset = new Vector3(0f, 1.32f, 1.35f);
            enemy.tracerColor = new Color(1f, 0.8f, 0.3f, 1f);
            enemy.coinMin = 1;
            enemy.coinMax = 3;
            enemy.lootTableId = "";
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.turnSharpness = 6f;
            enemy.knockbackScale = 0f;
            enemy.hitKnockback = 0f;
            enemy.jumpSpeed = 0f;
            enemy.patrolRadius = 0.5f;
            enemy.structureDamageMultiplier = 0.5f;
            ItemDefinition smg = FindItem("smg");
            enemy.guns = smg == null ? new EnemyGun[0] : new[] { TurretGun(smg) };
            animator.flashMaterial = flash;
            animator.visual = visual.transform;
            animator.renderers = visual.GetComponentsInChildren<Renderer>(true);
            animator.hopHeight = 0f;
            animator.strideLength = 1f;
            animator.squash = 0.03f;
            animator.vfxScale = 1f;
            animator.idleVoice = false;
            animator.windupGrowl = false;
            animator.voiceSound = SfxId.ReloadStart;
            animator.aggroSound = SfxId.ReloadStart;
            animator.attackSound = SfxId.ReloadEnd;
            animator.deathSound = SfxId.Explosion;
            animator.aimVfxPrefab = Glint("TorretaMira");
            animator.hitVfxPrefab = Splash("TorretaAcerto", Swatch.Flash, Swatch.Gold);
            animator.deathVfxPrefab = FireBuilder.MachineBlast("TorretaMorte", 0.6f);
            animator.vanishVfxPrefab = FireBuilder.Steam("TorretaSumir");
            BuildKit.SavePrefab(root, turretPrefabPath);
        }

        static EnemyGun TurretGun(ItemDefinition item)
        {
            return new EnemyGun
            {
                item = item,
                pellets = 1,
                damage = 4f,
                spread = 3.5f,
                burst = 3,
                burstInterval = 0.1f,
                range = 30f,
                speed = 45f,
                windup = 1f,
                cooldown = 2.8f,
                aimSound = SfxId.ReloadEnd,
                muzzleOffset = new Vector3(0f, 1.32f, 1.35f),
                ammoDrop = new EnemyDrop { itemId = "", min = 0, max = 0, chance = 0f },
                gunDropChance = 0f
            };
        }

        static void BuildMecha()
        {
            BlenderModel model = BossShapes.Load("mecha_bandido");
            GameObject root = NewRoot("MechaBandido");
            MechaBandido boss = root.AddComponent<MechaBandido>();
            AddSync(root, true);
            Transform visual = Skeleton(root, boss);
            GameObject pelvis = Bone("Pelvis", visual, new Vector3(0f, 6.35f, 0f), model, "MechaPelvis");
            AddBox(pelvis, Vector3.zero, new Vector3(3.6f, 1.3f, 2.4f));
            var thighs = new Transform[2];
            var shins = new Transform[2];
            var feet = new Transform[2];
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                string label = side == 0 ? "E" : "D";
                GameObject thigh = BossShapes.Bone("Coxa" + label, pelvis.transform, new Vector3(s * 1.75f, -0.3f, 0f), model, "CoxaE", meshFolder + "/MechaCoxa");
                AddCapsule(thigh, new Vector3(0f, -1.45f, 0.2f), 0.7f, 3.2f, 1);
                GameObject shin = BossShapes.Bone("Canela" + label, thigh.transform, new Vector3(0f, -2.9f, 0.35f), model, "CanelaE", meshFolder + "/MechaCanela");
                AddCapsule(shin, new Vector3(0f, -1.45f, 0f), 0.75f, 3.2f, 1);
                GameObject foot = BossShapes.Bone("Pe" + label, shin.transform, new Vector3(0f, -2.9f, -0.3f), model, "PeE", meshFolder + "/MechaPe");
                AddBox(foot, new Vector3(0f, -0.1f, 0.6f), new Vector3(1.9f, 0.5f, 3.2f));
                thighs[side] = thigh.transform;
                shins[side] = shin.transform;
                feet[side] = foot.transform;
            }
            GameObject torso = Bone("Torso", pelvis.transform, new Vector3(0f, 0.7f, 0f), model, "MechaTorso");
            AddBox(torso, new Vector3(0f, 1.4f, 0f), new Vector3(5.4f, 2.6f, 4.4f));
            AddBox(torso, new Vector3(0f, 3.5f, -0.9f), new Vector3(5.4f, 1.8f, 2.6f));
            Piece("Luzes", torso.transform, Vector3.zero, BossShapes.Save(model, "Luzes", meshFolder + "/MechaLuzes"), glow);
            GameObject fury = Piece("Furia", torso.transform, Vector3.zero, BossShapes.Save(model, "Furia", meshFolder + "/MechaFuria"), glow);
            fury.SetActive(false);
            GameObject pilot = Bone("Piloto", torso.transform, new Vector3(0f, 2.75f, 0.9f), model, "MechaPiloto");
            AddBox(pilot, new Vector3(0f, 0.7f, 0f), new Vector3(1.3f, 2f, 1.2f));
            GameObject gunArm = Bone("BracoArma", torso.transform, new Vector3(-3.2f, 3f, 0.2f), model, "MechaBracoArma");
            AddBox(gunArm, new Vector3(-0.2f, -1.5f, 1.6f), new Vector3(1.7f, 3.2f, 3.6f));
            GameObject barrels = Bone("Canos", gunArm.transform, new Vector3(-0.2f, -2f, 3.4f), model, "MechaCanos");
            GameObject clawArm = Bone("BracoGarra", torso.transform, new Vector3(3.2f, 3f, 0.2f), model, "MechaBracoGarra");
            AddBox(clawArm, new Vector3(0.2f, -1.8f, 1f), new Vector3(1.5f, 4f, 2.6f));
            GameObject pod = Bone("Lancador", torso.transform, new Vector3(1.4f, 4.55f, -0.6f), model, "MechaLancador");
            AddBox(pod, new Vector3(0f, 0.75f, 0f), new Vector3(2.4f, 1.5f, 2.6f));
            GameObject lid = Bone("Tampa", pod.transform, new Vector3(0f, 1.5f, -1.3f), model, "MechaTampa");
            GameObject hatch = Bone("Escotilha", torso.transform, new Vector3(0f, 0.3f, -2.22f), model, "MechaEscotilha");
            boss.bossId = "mecha_bandido";
            boss.displayName = "Mecha Bandido";
            boss.relicItemId = "reliquia_mecha_bandido";
            boss.baseHealth = 4200f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 5f;
            boss.turnSpeed = 70f;
            boss.radius = 3f;
            boss.height = 12f;
            boss.headCenter = new Vector3(0f, 10.65f, 0.9f);
            boss.headRadius = 0.9f;
            boss.introDuration = 3.2f;
            boss.deathDuration = 6f;
            boss.contactPush = 7f;
            boss.maxSummons = 3;
            boss.roarSound = SfxId.BossWarning;
            boss.roarPitch = 1f;
            boss.telegraphColor = new Color(1f, 0.3f, 0.15f, 1f);
            boss.pelvis = pelvis.transform;
            boss.torso = torso.transform;
            boss.thighs = thighs;
            boss.shins = shins;
            boss.feet = feet;
            boss.gunArm = gunArm.transform;
            boss.barrels = barrels.transform;
            boss.clawArm = clawArm.transform;
            boss.pod = pod.transform;
            boss.podLid = lid.transform;
            boss.pilot = pilot.transform;
            boss.hatch = hatch.transform;
            boss.furyGlow = fury;
            boss.missilePrefab = Missile(model);
            var sway = new List<BossSway.Piece>();
            BossShapes.Flag(sway, torso.transform, Vector3.zero, model, meshFolder + "/MechaBandeira");
            BossShapes.Loose(sway, pelvis.transform, Vector3.zero, model, "Correntes", meshFolder + "/MechaCorrentes", new BossSway.Piece { swing = new Vector3(9f, 0f, 4f), speed = 2.6f });
            BossShapes.Sway(boss, sway);
            boss.turretId = "torreta_mecha";
            var effects = new GameObject[MechaBandido.fxCount];
            effects[MechaBandido.fxSteam] = FireBuilder.Steam("MechaVapor");
            effects[MechaBandido.fxExplosion] = FireBuilder.MachineBlast("MechaExplosao", 1f);
            effects[MechaBandido.fxDust] = Dust("MechaPoeira", 40);
            effects[MechaBandido.fxStep] = Dust("MechaPasso", 14);
            effects[MechaBandido.fxFury] = FireBuilder.Rage("MechaFuriaFx");
            effects[MechaBandido.fxDeath] = FireBuilder.MachineDeath("MechaMorte");
            boss.fx = effects;
            boss.deathFxIndex = MechaBandido.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/MechaBandido.prefab");
        }

        static GameObject Missile(BlenderModel model)
        {
            GameObject root = BuildKit.NewObject("MisselMecha");
            BossShapes.Bone("Corpo", root.transform, Vector3.zero, model, "Missel", meshFolder + "/MisselMecha");
            GameObject flame = BuildKit.NewObject("Chama", root.transform);
            BuildKit.AddMesh(flame, BossShapes.Save(model, "MisselChama", meshFolder + "/MisselMechaChama"), glow, false);
            GameObject trail = BuildKit.NewObject("Rastro", root.transform);
            trail.transform.localPosition = new Vector3(0f, 0f, -0.9f);
            FireBuilder.Exhaust(trail.transform, Vector3.zero, 0.3f);
            return SaveLocal(root);
        }

        static void BuildFarao()
        {
            BlenderModel model = BossShapes.Load("farao_lich");
            GameObject root = NewRoot("FaraoLich");
            FaraoLich boss = root.AddComponent<FaraoLich>();
            AddSync(root, true);
            Transform visual = Skeleton(root, boss);
            GameObject body = Bone("Corpo", visual, Vector3.zero, model, "FaraoTronco");
            AddCapsule(body, new Vector3(0f, 3.2f, 0f), 1.9f, 8f, 1);
            GameObject robe = Bone("Manto", body.transform, new Vector3(0f, 3.4f, 0f), model, "FaraoManto");
            var wraps = new Transform[7];
            for (int i = 0; i < wraps.Length; i++)
            {
                float angle = i / (float)wraps.Length * Mathf.PI * 2f + 0.3f;
                GameObject wrap = Bone("Faixa" + i, robe.transform, new Vector3(Mathf.Sin(angle) * 2.2f, -4.2f, Mathf.Cos(angle) * 2.2f), model, "FaraoFaixa" + i);
                wrap.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                wraps[i] = wrap.transform;
            }
            GameObject head = Bone("Cabeca", body.transform, new Vector3(0f, 6.8f, 0f), model, "FaraoCabeca");
            AddSphere(head, new Vector3(0f, 0.9f, 0f), 1.1f);
            Piece("Olhos", head.transform, Vector3.zero, BossShapes.Save(model, "Olhos", meshFolder + "/FaraoOlhos"), glow);
            GameObject fury = Piece("Furia", body.transform, Vector3.zero, BossShapes.Save(model, "Furia", meshFolder + "/FaraoFuria"), glow);
            fury.SetActive(false);
            var arms = new Transform[2];
            Transform staff = null;
            Transform orb = null;
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                GameObject arm = Bone(side == 0 ? "BracoE" : "BracoD", body.transform, new Vector3(s * 2f, 6f, 0f), model, "FaraoBraco" + side);
                AddCapsule(arm, new Vector3(0f, -2.2f, 0.3f), 0.5f, 4.6f, 1);
                arms[side] = arm.transform;
                if (side == 1)
                {
                    Piece("Magia", arm.transform, Vector3.zero, BossShapes.Save(model, "Magia", meshFolder + "/FaraoMaoBrilho"), glow);
                    continue;
                }
                GameObject staffObject = Bone("Cajado", arm.transform, new Vector3(0f, -4.4f, 0.6f), model, "FaraoCajado");
                GameObject orbObject = Piece("Orbe", staffObject.transform, new Vector3(0f, 6.35f, 0f), BossShapes.Save(model, "Orbe", meshFolder + "/FaraoOrbe"), glow);
                staff = staffObject.transform;
                orb = orbObject.transform;
            }
            boss.bossId = "farao_lich";
            boss.displayName = "Faraó Lich";
            boss.relicItemId = "reliquia_farao_lich";
            boss.baseHealth = 3800f;
            boss.baseDamage = 28f;
            boss.moveSpeed = 4.5f;
            boss.turnSpeed = 100f;
            boss.radius = 2.2f;
            boss.height = 11f;
            boss.hoverHeight = 2.2f;
            boss.headCenter = new Vector3(0f, 7.7f, 0.15f);
            boss.headRadius = 1f;
            boss.introDuration = 3.5f;
            boss.deathDuration = 5f;
            boss.contactPush = 6f;
            boss.maxSummons = 3;
            boss.roarPitch = 0.6f;
            boss.telegraphColor = new Color(0.62f, 0.3f, 1f, 1f);
            boss.body = body.transform;
            boss.head = head.transform;
            boss.arms = arms;
            boss.staff = staff;
            boss.orb = orb;
            boss.robe = robe.transform;
            boss.wraps = wraps;
            boss.furyGlow = fury;
            boss.minionId = "mumia";
            boss.beamPrefab = Beam();
            var sway = new List<BossSway.Piece>();
            BossShapes.Loose(sway, robe.transform, new Vector3(0f, 3.4f, 0f), model, "Alma", meshFolder + "/FaraoAlma", new BossSway.Piece { swing = new Vector3(6f, 0f, 6f), pulse = 0.07f, speed = 2.1f });
            BossShapes.Loose(sway, body.transform, Vector3.zero, model, "Disco", meshFolder + "/FaraoDisco", new BossSway.Piece { spin = new Vector3(0f, 0f, 9f), speed = 1f });
            BossShapes.Loose(sway, body.transform, Vector3.zero, model, "AsaE", meshFolder + "/FaraoAsaE", new BossSway.Piece { swing = new Vector3(0f, 9f, 4f), speed = 1.5f });
            BossShapes.Loose(sway, body.transform, Vector3.zero, model, "AsaD", meshFolder + "/FaraoAsaD", new BossSway.Piece { swing = new Vector3(0f, -9f, -4f), speed = 1.5f });
            BossShapes.Sway(boss, sway);
            boss.darknessPrefab = Darkness();
            var effects = new GameObject[FaraoLich.fxCount];
            effects[FaraoLich.fxTeleport] = Teleport("FaraoTeleporte");
            effects[FaraoLich.fxCast] = Flare("FaraoConjuro", Swatch.LichGlow, Swatch.LichPurple);
            effects[FaraoLich.fxRise] = Rise("FaraoRessurgir");
            effects[FaraoLich.fxFury] = Flare("FaraoFuriaFx", Swatch.LichPurple, Swatch.Gold);
            effects[FaraoLich.fxDeath] = Blast("FaraoMorte", Swatch.LichGlow, Swatch.MummyCloth, Swatch.Gold);
            boss.fx = effects;
            boss.deathFxIndex = FaraoLich.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/FaraoLich.prefab");
        }

        static GameObject Beam()
        {
            GameObject root = BuildKit.NewObject("RaioMaldicao");
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0f, 0.5f), new Vector3(1.3f, 1.3f, 1f), Swatch.LichPurple);
            kit.Box(new Vector3(0f, 0f, 0.5f), Quaternion.Euler(0f, 0f, 45f), new Vector3(0.9f, 0.9f, 1.002f), Swatch.Magic);
            GameObject outer = BuildKit.NewObject("Feixe", root.transform);
            BuildKit.AddMesh(outer, Save(kit, "FaraoRaio"), glow, false);
            var core = new MeshKit();
            core.Box(new Vector3(0f, 0f, 0.5f), new Vector3(0.45f, 0.45f, 1.004f), Swatch.White);
            GameObject inner = BuildKit.NewObject("Nucleo", root.transform);
            BuildKit.AddMesh(inner, Save(core, "FaraoRaioNucleo"), glow, false);
            GameObject sparks = BuildKit.NewObject("Faiscas", root.transform);
            ParticleSystem burst = AddPuff(sparks, "Brilho", new Puff { count = 24, lifetime = 0.5f, speed = 6f, size = 0.5f, gravity = -0.2f, cone = 70f, radius = 0.4f, light = Swatch.LichGlow, dark = Swatch.Magic });
            ParticleSystem.MainModule main = burst.main;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            return SaveVfx(root, 0.65f);
        }

        static GameObject Darkness()
        {
            GameObject root = BuildKit.NewObject("EscuridaoFarao");
            Material shade = DarknessMaterial();
            var wall = new MeshKit();
            const int sides = 32;
            for (int i = 0; i < sides; i++)
            {
                float a0 = i / (float)sides * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)sides * Mathf.PI * 2f;
                var p0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0));
                var p1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1));
                Vector3 outward = (p0 + p1).normalized;
                wall.QuadFacing(p0, p1, p1 + Vector3.up, p0 + Vector3.up, outward, Swatch.White);
                wall.QuadFacing(p0, p1, p1 + Vector3.up, p0 + Vector3.up, -outward, Swatch.White);
            }
            GameObject wallObject = BuildKit.NewObject("Parede", root.transform);
            BuildKit.AddMesh(wallObject, Save(wall, "FaraoEscuridaoParede"), shade, false);
            GameObject shadow = BuildKit.NewObject("Sombra", root.transform);
            BuildKit.AddMesh(shadow, Save(Annulus(1f, 6.5f, 0.008f, Swatch.White), "FaraoEscuridaoSombra"), shade, false);
            GameObject ring = BuildKit.NewObject("Anel", root.transform);
            BuildKit.AddMesh(ring, Save(Annulus(0.94f, 1f, 0.012f, Swatch.Gold), "FaraoEscuridaoAnel"), glow, false);
            GameObject motes = BuildKit.NewObject("Particulas", root.transform);
            ParticleSystem dark = AddLoop(motes, "Trevas", new Puff { lifetime = 2.2f, speed = 1.6f, size = 1.4f, gravity = -0.15f, cone = 8f, radius = 1f, light = Swatch.LichPurple, dark = Swatch.Black }, 60f);
            ParticleSystem.MainModule main = dark.main;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            ParticleSystem.ShapeModule shape = dark.shape;
            shape.radiusThickness = 0f;
            return SaveLocal(root);
        }

        static Material DarknessMaterial()
        {
            Material source = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.ghostInvalidMaterial);
            if (source == null) return lit;
            var material = new Material(source) { name = "EscuridaoFarao" };
            material.SetColor("_BaseColor", new Color(0.1f, 0.02f, 0.16f, 0.55f));
            return BuildKit.SaveAsset(material, darknessMaterialPath);
        }

        static MeshKit Annulus(float inner, float outer, float lift, Swatch swatch)
        {
            var kit = new MeshKit();
            const int sides = 32;
            for (int i = 0; i < sides; i++)
            {
                float a0 = i / (float)sides * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)sides * Mathf.PI * 2f;
                var d0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0));
                var d1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1));
                Vector3 up = Vector3.up * lift;
                kit.QuadFacing(d0 * inner + up, d0 * outer + up, d1 * outer + up, d1 * inner + up, Vector3.up, swatch);
            }
            return kit;
        }

        static GameObject SandBurst(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Areia", new Puff { count = 40, lifetime = 1.2f, speed = 9f, size = 1.3f, gravity = 1f, cone = 60f, radius = 1f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            AddPuff(root, "Pedras", new Puff { count = 12, lifetime = 1f, speed = 10f, size = 0.5f, gravity = 2f, cone = 45f, radius = 0.6f, light = Swatch.Sandstone, dark = Swatch.SandstoneDark });
            return SaveVfx(root, 1.4f);
        }

        static GameObject Eruption(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Geiser", new Puff { count = 70, lifetime = 1.6f, speed = 16f, size = 1.7f, gravity = 1.4f, cone = 22f, radius = 1.5f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            AddPuff(root, "Pedras", new Puff { count = 20, lifetime = 1.5f, speed = 14f, size = 0.7f, gravity = 2.2f, cone = 35f, radius = 1f, light = Swatch.Sandstone, dark = Swatch.SandstoneDark });
            ParticleSystem ring = AddPuff(root, "Anel", new Puff { count = 36, lifetime = 1f, speed = 11f, size = 1.4f, gravity = 0.2f, cone = 88f, radius = 2.5f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            ParticleSystem.MainModule main = ring.main;
            main.startSize = new ParticleSystem.MinMaxCurve(1f, 2.2f);
            return SaveVfx(root, 1.8f);
        }

        static GameObject Bubbles(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Respingo", new Puff { count = 16, lifetime = 0.8f, speed = 5f, size = 0.6f, gravity = 1.4f, cone = 50f, radius = 1f, light = Swatch.Poison, dark = Swatch.Goo });
            ParticleSystem bubbles = AddPuff(root, "Bolhas", new Puff { count = 1, lifetime = 1.2f, speed = 1.2f, size = 0.6f, gravity = -0.12f, cone = 15f, radius = 4f, light = Swatch.Poison, dark = Swatch.Goo });
            ParticleSystem.MainModule main = bubbles.main;
            main.duration = 7.5f;
            main.maxParticles = 64;
            ParticleSystem.EmissionModule emission = bubbles.emission;
            emission.rateOverTime = 12f;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            ParticleSystem.ShapeModule shape = bubbles.shape;
            shape.radiusThickness = 1f;
            return SaveVfx(root, 9f);
        }

        static GameObject Splash(string name, Swatch light, Swatch dark)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Respingo", new Puff { count = 30, lifetime = 0.7f, speed = 10f, size = 0.7f, gravity = 1.6f, cone = 55f, radius = 0.6f, light = light, dark = dark });
            AddPuff(root, "Areia", new Puff { count = 18, lifetime = 0.9f, speed = 6f, size = 1f, gravity = 0.8f, cone = 75f, radius = 1f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            return SaveVfx(root, 1.1f);
        }

        static GameObject Flare(string name, Swatch light, Swatch dark)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Faiscas", new Puff { count = 50, lifetime = 1.1f, speed = 12f, size = 0.7f, gravity = 0.3f, cone = 80f, radius = 1f, light = light, dark = dark });
            ParticleSystem ring = AddPuff(root, "Onda", new Puff { count = 40, lifetime = 0.9f, speed = 14f, size = 1.2f, gravity = 0f, cone = 89f, radius = 2f, light = dark, dark = Swatch.White });
            ParticleSystem.MainModule main = ring.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
            return SaveVfx(root, 1.4f);
        }

        static GameObject Blast(string name, Swatch light, Swatch dark, Swatch bits)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Nuvem", new Puff { count = 70, lifetime = 1.8f, speed = 11f, size = 2.2f, gravity = 0.4f, cone = 80f, radius = 2f, light = light, dark = dark });
            AddPuff(root, "Pedacos", new Puff { count = 30, lifetime = 1.6f, speed = 15f, size = 0.8f, gravity = 2f, cone = 60f, radius = 1.5f, light = bits, dark = dark });
            AddPuff(root, "Poeira", new Puff { count = 40, lifetime = 2.2f, speed = 6f, size = 2.6f, gravity = -0.1f, cone = 88f, radius = 3f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            return SaveVfx(root, 2.4f);
        }

        static GameObject Spit(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem spray = AddPuff(root, "Jato", new Puff { count = 45, lifetime = 0.8f, speed = 18f, size = 1.1f, gravity = 1.2f, cone = 20f, radius = 0.8f, light = Swatch.DesertSand, dark = Swatch.SandstoneDark });
            ParticleSystem.ShapeModule shape = spray.shape;
            shape.rotation = Vector3.zero;
            AddPuff(root, "Nuvem", new Puff { count = 14, lifetime = 1f, speed = 3f, size = 1.8f, gravity = 0f, cone = 60f, radius = 0.8f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            return SaveVfx(root, 1.1f);
        }

        static GameObject Dust(string name, int count)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem ring = AddPuff(root, "Poeira", new Puff { count = count, lifetime = 1f, speed = 6f, size = 1.5f, gravity = 0.1f, cone = 88f, radius = 1.4f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            ParticleSystem.MainModule main = ring.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
            AddPuff(root, "Pedras", new Puff { count = Mathf.Max(4, count / 4), lifetime = 0.8f, speed = 7f, size = 0.4f, gravity = 2f, cone = 50f, radius = 1f, light = Swatch.Sandstone, dark = Swatch.SandstoneDark });
            return SaveVfx(root, 1.2f);
        }

        static GameObject Teleport(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Nevoa", new Puff { count = 40, lifetime = 1f, speed = 5f, size = 1.8f, gravity = -0.3f, cone = 85f, radius = 1.5f, light = Swatch.LichPurple, dark = Swatch.Black });
            AddPuff(root, "Faiscas", new Puff { count = 30, lifetime = 0.8f, speed = 9f, size = 0.4f, gravity = -0.5f, cone = 70f, radius = 1f, light = Swatch.LichGlow, dark = Swatch.Magic });
            AddPuff(root, "Ouro", new Puff { count = 10, lifetime = 1f, speed = 6f, size = 0.3f, gravity = 0.8f, cone = 60f, radius = 0.6f, light = Swatch.Gold, dark = Swatch.Coin });
            return SaveVfx(root, 1.2f);
        }

        static GameObject Rise(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Areia", new Puff { count = 30, lifetime = 1.1f, speed = 6f, size = 1.2f, gravity = 0.8f, cone = 40f, radius = 1f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            AddPuff(root, "Maldicao", new Puff { count = 20, lifetime = 1.2f, speed = 4f, size = 0.6f, gravity = -0.4f, cone = 30f, radius = 0.8f, light = Swatch.LichGlow, dark = Swatch.LichPurple });
            return SaveVfx(root, 1.4f);
        }

        static GameObject Glint(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem star = AddPuff(root, "Brilho", new Puff { count = 1, lifetime = 0.45f, speed = 0f, size = 0.6f, gravity = 0f, cone = 0f, radius = 0.01f, light = Swatch.Flash, dark = Swatch.Red });
            ParticleSystem.MainModule main = star.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            return SaveVfx(root, 0.5f);
        }

        static ParticleSystem AddPuff(GameObject parent, string name, Puff puff)
        {
            GameObject node = BuildKit.NewObject(name, parent.transform, parent.layer);
            ParticleSystem system = BuildKit.AddBurstParticles(node, particle, Mathf.Max(1, puff.count), puff.lifetime, puff.speed, puff.size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(puff.light), (Color)Palette.ColorOf(puff.dark));
            main.gravityModifier = puff.gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = puff.cone;
            shape.radius = Mathf.Max(0.01f, puff.radius);
            BossPuffs.Dress(system, puff.light, puff.dark);
            return system;
        }

        static ParticleSystem AddLoop(GameObject parent, string name, Puff puff, float rate)
        {
            ParticleSystem system = AddPuff(parent, name, puff);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.maxParticles = Mathf.Max(64, Mathf.CeilToInt(rate * puff.lifetime * 2f));
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate * BossPuffs.dustShare;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            return system;
        }

        static GameObject SaveVfx(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + root.name + ".prefab");
        }

        static GameObject SaveLocal(GameObject root) => BuildKit.SavePrefab(root, vfxFolder + "/" + root.name + ".prefab");

        static GameObject NewRoot(string name)
        {
            GameObject root = BuildKit.NewObject(name, null, Layers.boss);
            root.AddComponent<NetworkObject>();
            return root;
        }

        static void AddSync(GameObject root, bool rotation)
        {
            NetworkTransform sync = root.AddComponent<NetworkTransform>();
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Server;
            sync.SyncPositionX = true;
            sync.SyncPositionY = true;
            sync.SyncPositionZ = true;
            sync.SyncRotAngleX = false;
            sync.SyncRotAngleY = rotation;
            sync.SyncRotAngleZ = false;
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.InLocalSpace = false;
            sync.Interpolate = true;
            sync.UseHalfFloatPrecision = false;
            sync.UseUnreliableDeltas = false;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.5f;
        }

        static Transform Skeleton(GameObject root, BossBase boss)
        {
            GameObject rig = BuildKit.NewObject("Rig", root.transform, Layers.boss);
            Rigidbody body = rig.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            GameObject visual = BuildKit.NewObject("Visual", rig.transform, Layers.boss);
            boss.rig = rig.transform;
            boss.visual = visual.transform;
            return visual.transform;
        }

        static GameObject Piece(string name, Transform parent, Vector3 localPosition, Mesh mesh, Material material)
        {
            GameObject go = BuildKit.NewObject(name, parent, parent != null ? parent.gameObject.layer : Layers.boss);
            go.transform.localPosition = localPosition;
            if (mesh != null) BuildKit.AddMesh(go, mesh, material, material == lit);
            return go;
        }

        static void AddBox(GameObject target, Vector3 center, Vector3 size)
        {
            BoxCollider box = target.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void AddCapsule(GameObject target, Vector3 center, float radius, float height, int direction)
        {
            CapsuleCollider capsule = target.AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = Mathf.Max(height, radius * 2f);
            capsule.direction = direction;
        }

        static void AddSphere(GameObject target, Vector3 center, float radius)
        {
            SphereCollider sphere = target.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
        }

        static Mesh Save(MeshKit kit, string name) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static GameObject Bone(string name, Transform parent, Vector3 position, BlenderModel model, string mesh) => BossShapes.Bone(name, parent, position, model, meshFolder + "/" + mesh);

        static ItemDefinition FindItem(string id)
        {
            if (!AssetDatabase.IsValidFolder(AssetPaths.itemsFolder)) return null;
            foreach (string guid in AssetDatabase.FindAssets("t:ItemDefinition", new[] { AssetPaths.itemsFolder }))
            {
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (item != null && item.id == id) return item;
            }
            Debug.LogWarning("[Builder] Item \"" + id + "\" não encontrado; a Torreta do Mecha usa disparo genérico.");
            return null;
        }
    }
}
