using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class EnemyBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Enemies";
        const string npcMeshFolder = AssetPaths.meshes + "/Npc";
        const string vfxFolder = AssetPaths.localPrefabs + "/Vfx/Enemies";
        const string enemyFolder = AssetPaths.netPrefabs + "/Enemies";
        const string outfitFolder = AssetPaths.data + "/Enemies/Outfits";

        static readonly Dictionary<string, ItemDefinition> items = new Dictionary<string, ItemDefinition>();
        static readonly HashSet<string> missing = new HashSet<string>();
        static Material lit;
        static Material glow;
        static Material eyeMaterial;
        static MeshKit eyeShine;
        static Material flash;
        static Material particle;
        static GameObject aimVfx;
        static GameObject poisonVfx;
        static GameObject frostVfx;
        static GameObject vanishVfx;
        static GameObject dustVfx;

        public static void Run()
        {
            joints.Clear();
            limbs.Clear();
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            eyeMaterial = BuildKit.Load<Material>(AssetPaths.eyeMaterial);
            eyeShine = null;
            flash = BuildKit.Load<Material>(AssetPaths.flashMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(npcMeshFolder);
            BuildKit.EnsureFolder(vfxFolder);
            BuildKit.EnsureFolder(enemyFolder);
            BuildKit.EnsureFolder(outfitFolder);
            BuildKit.EnsureFolder(AssetPaths.shopsFolder);
            ScanItems();
            BuildSharedVfx();
            BuildGosma();
            BuildPulga();
            BuildBrutamonte();
            BuildPirata();
            BuildLobo();
            BuildYetiJovem();
            BuildGosmaGelo();
            BuildCacador();
            BuildEscorpiao();
            BuildLagarto();
            BuildMumia();
            BuildBandido();
            BuildNightCreatures();
            BuildUndead();
            BuildAbyss();
            BuildInstituto();
            BuildZonaTundra();
            BuildZonaAbismo();
            BuildCaverna();
            BuildOcos();
            BuildPolicial();
            BuildFamilia();
            BuildDom();
            BuildFauna();
            BuildTrader();
            BuildShops();
            AssetDatabase.SaveAssets();
            Debug.Log($"[Builder] Inimigos: {AllEnemyPrefabs().Length} prefabs, {AllShops().Length} lojas.");
        }

        public static GameObject[] AllEnemyPrefabs()
        {
            var result = new List<GameObject>();
            if (!AssetDatabase.IsValidFolder(enemyFolder)) return result.ToArray();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { enemyFolder }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null && prefab.GetComponent<Enemy>() != null) result.Add(prefab);
            }
            result.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return result.ToArray();
        }

        public static ShopCatalog[] AllShops()
        {
            var result = new List<ShopCatalog>();
            if (!AssetDatabase.IsValidFolder(AssetPaths.shopsFolder)) return result.ToArray();
            foreach (string guid in AssetDatabase.FindAssets("t:ShopCatalog", new[] { AssetPaths.shopsFolder }))
            {
                var shop = AssetDatabase.LoadAssetAtPath<ShopCatalog>(AssetDatabase.GUIDToAssetPath(guid));
                if (shop != null) result.Add(shop);
            }
            result.Sort((a, b) => string.CompareOrdinal(a.id, b.id));
            return result.ToArray();
        }

        static void BuildGosma()
        {
            Enemy enemy = NewEnemy("Gosma", 0.55f, 1f);
            DressGosma(enemy);
            AddHitCapsule(enemy, new Vector3(0f, 0.5f, 0f), 0.52f, 1.06f, 1);
            AddHitBox(enemy, new Vector3(0f, 0.13f, 0f), new Vector3(1.12f, 0.26f, 1.12f));
            Body(enemy, "gosma", "Gosma", 45f, 3.6f, 9f);
            Melee(enemy, 1.45f, 0.35f, 1.1f, 2.5f, 1.2f);
            Reward(enemy, 2, 4, "ilha");
            enemy.moveStyle = MoveStyle.Hop;
            enemy.headFraction = 0.62f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 25f;
            enemy.turnSharpness = 10f;
            enemy.knockbackScale = 1f;
            enemy.jumpSpeed = 6.5f;
            EnemyAnimator animator = Look(enemy, 0.32f, 1.4f, 0.18f, 1f);
            Sounds(animator, SfxId.EnemyGrowl, 1.45f, 8f, SfxId.EnemyAttack, SfxId.Kill);
            Effects(enemy, HitVfx("GosmaAcerto", Swatch.SlimeLight, Swatch.SlimeDark), SaveVfx(DeathVfx("GosmaMorte", Swatch.SlimeLight, Swatch.SlimeDark, 22, 0.24f, 6f), 0.9f));
            SaveEnemy(enemy, "Gosma");
        }

        static void BuildPulga()
        {
            Enemy enemy = NewEnemy("Pulga", 0.35f, 0.72f);
            DressPulga(enemy);
            AddHitBox(enemy, new Vector3(0f, 0.36f, -0.02f), new Vector3(0.62f, 0.56f, 0.72f));
            Body(enemy, "pulga", "Pulga", 20f, 6.2f, 6f);
            Melee(enemy, 1.8f, 0.22f, 0.8f, 3.5f, 0.6f);
            Reward(enemy, 1, 3, "ilha");
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headFraction = 0.55f;
            enemy.headCenter = new Vector3(0f, 0.38f, 0.44f);
            enemy.headRadius = 0.21f;
            enemy.aggroRange = 30f;
            enemy.acceleration = 40f;
            enemy.turnSharpness = 16f;
            enemy.knockbackScale = 1.4f;
            enemy.jumpSpeed = 7f;
            EnemyAnimator animator = Look(enemy, 0.03f, 0.5f, 0.1f, 0.8f);
            Sounds(animator, SfxId.EnemyGrowl, 1.9f, 7f, SfxId.EnemyAttack, SfxId.Kill);
            Effects(enemy, HitVfx("PulgaAcerto", Swatch.FleaLight, Swatch.FleaDark), SaveVfx(DeathVfx("PulgaMorte", Swatch.FleaLight, Swatch.FleaDark, 14, 0.18f, 5f), 0.8f));
            SaveEnemy(enemy, "Pulga");
        }

        static void BuildBrutamonte()
        {
            Enemy enemy = NewEnemy("Brutamonte", 0.85f, 2.3f);
            DressBrutamonte(enemy);
            AddHitCapsule(enemy, new Vector3(0f, 1.35f, -0.3f), 0.86f, 2.4f, 2);
            AddHitBox(enemy, new Vector3(0f, 0.4f, 0f), new Vector3(1.5f, 0.8f, 1.8f));
            Body(enemy, "brutamonte", "Brutamonte", 220f, 2.6f, 24f);
            Melee(enemy, 2.4f, 0.6f, 1.6f, 3f, 7f);
            Reward(enemy, 8, 14, "ilha", DropOf("carne_crua", 2, 3, 0.8f));
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.headFraction = 0.58f;
            enemy.headCenter = new Vector3(0f, 1.3f, 1.36f);
            enemy.headRadius = 0.62f;
            enemy.aggroRange = 24f;
            enemy.acceleration = 12f;
            enemy.turnSharpness = 4f;
            enemy.knockbackScale = 0.25f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 2.5f;
            EnemyAnimator animator = Look(enemy, 0.05f, 1f, 0.06f, 1.5f);
            animator.stepShake = 0.1f;
            animator.deathShake = 0.25f;
            animator.windupGrowl = true;
            Sounds(animator, SfxId.EnemyGrowl, 0.7f, 10f, SfxId.EnemyAttack, SfxId.Kill);
            GameObject death = DeathVfx("BrutamonteMorte", Swatch.BruteLight, Swatch.BruteDark, 32, 0.28f, 7f);
            AddBits(death, Swatch.RockLight, Swatch.RockDark, 8, 0.3f, 6f);
            Effects(enemy, HitVfx("BrutamonteAcerto", Swatch.BruteLight, Swatch.BruteDark), SaveVfx(death, 1f));
            SaveEnemy(enemy, "Brutamonte");
        }

        static void BuildGosmaGelo()
        {
            Enemy enemy = NewEnemy("GosmaGelo", 0.6f, 1.1f);
            DressGosmaGelo(enemy);
            AddHitCapsule(enemy, new Vector3(0f, 0.56f, 0f), 0.56f, 1.14f, 1);
            AddHitBox(enemy, new Vector3(0f, 0.14f, 0f), new Vector3(1.2f, 0.28f, 1.2f));
            AddHitCapsule(enemy, new Vector3(0f, 1.15f, -0.1f), 0.22f, 0.6f, 1);
            Body(enemy, "gosma_gelo", "Gosma de Gelo", 60f, 3.2f, 8f);
            Melee(enemy, 1.5f, 0.4f, 1.2f, 2.5f, 1f);
            Reward(enemy, 3, 5, "tundra", DropOf("agua", 1, 1, 0.25f));
            enemy.moveStyle = MoveStyle.Hop;
            enemy.headFraction = 0.62f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 22f;
            enemy.turnSharpness = 9f;
            enemy.knockbackScale = 0.9f;
            enemy.jumpSpeed = 6f;
            enemy.slowOnHit = 0.3f;
            enemy.slowSeconds = 2f;
            EnemyAnimator animator = Look(enemy, 0.3f, 1.3f, 0.17f, 1.1f);
            Sounds(animator, SfxId.EnemyGrowl, 1.2f, 9f, SfxId.EnemyAttack, SfxId.IceCrack);
            GameObject death = DeathVfx("GosmaGeloMorte", Swatch.Ice, Swatch.IceDark, 24, 0.24f, 6f);
            AddBits(death, Swatch.Crystal, Swatch.Frost, 10, 0.18f, 7f);
            Effects(enemy, HitVfx("GosmaGeloAcerto", Swatch.Ice, Swatch.Crystal), SaveVfx(death, 1f));
            SaveEnemy(enemy, "GosmaGelo");
        }

        static void BuildLobo()
        {
            Enemy enemy = NewEnemy("Lobo", 0.4f, 1f);
            DressLobo(enemy);
            AddHitBox(enemy, new Vector3(0f, 0.72f, -0.12f), new Vector3(0.42f, 0.5f, 1.1f));
            AddHitBox(enemy, new Vector3(0f, 0.25f, 0.38f), new Vector3(0.44f, 0.5f, 0.24f));
            AddHitBox(enemy, new Vector3(0f, 0.25f, -0.45f), new Vector3(0.44f, 0.5f, 0.34f));
            AddHitBox(enemy, new Vector3(0f, 0.72f, -0.88f), new Vector3(0.24f, 0.32f, 0.5f));
            Body(enemy, "lobo", "Lobo", 55f, 6.8f, 11f);
            Melee(enemy, 2.1f, 0.32f, 1f, 8f, 2.5f);
            Reward(enemy, 3, 5, "tundra", DropOf("carne_crua", 1, 2, 0.7f), DropOf("pano", 1, 1, 0.25f));
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headFraction = 0.75f;
            enemy.headCenter = new Vector3(0f, 1.05f, 0.86f);
            enemy.headRadius = 0.31f;
            enemy.aggroRange = 32f;
            enemy.leashRange = 60f;
            enemy.acceleration = 30f;
            enemy.turnSharpness = 12f;
            enemy.knockbackScale = 1.1f;
            enemy.jumpSpeed = 7f;
            EnemyAnimator animator = Look(enemy, 0.04f, 1f, 0.05f, 1f);
            Sounds(animator, SfxId.WolfHowl, 1f, 14f, SfxId.EnemyAttack, SfxId.Kill);
            animator.aggroSound = SfxId.EnemyGrowl;
            animator.windupGrowl = true;
            Effects(enemy, HitVfx("LoboAcerto", Swatch.WolfGray, Swatch.Blood), SaveVfx(DeathVfx("LoboMorte", Swatch.WolfGray, Swatch.Blood, 20, 0.22f, 6f), 0.9f));
            SaveEnemy(enemy, "Lobo");
        }

        static void BuildYetiJovem()
        {
            Enemy enemy = NewEnemy("YetiJovem", 0.6f, 2.2f);
            DressYetiJovem(enemy);
            AddHitBox(enemy, new Vector3(0f, 1f, 0f), new Vector3(1.3f, 1.9f, 0.95f));
            AddHitBox(enemy, new Vector3(0f, 1f, 0.1f), new Vector3(2.1f, 1.3f, 0.6f));
            Body(enemy, "yeti_jovem", "Yeti Jovem", 240f, 2.8f, 26f);
            Melee(enemy, 2.4f, 0.6f, 1.7f, 3f, 8f);
            Reward(enemy, 10, 15, "tundra", DropOf("carne_crua", 2, 2, 0.6f), DropOf("pano", 2, 4, 0.6f));
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.headFraction = 0.8f;
            enemy.headCenter = new Vector3(0f, 2.06f, 0.24f);
            enemy.headRadius = 0.44f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 12f;
            enemy.turnSharpness = 5f;
            enemy.knockbackScale = 0.3f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 2.5f;
            EnemyAnimator animator = Look(enemy, 0.05f, 0.95f, 0.06f, 1.5f);
            animator.stepShake = 0.12f;
            animator.deathShake = 0.3f;
            animator.windupGrowl = true;
            Sounds(animator, SfxId.EnemyGrowl, 0.6f, 11f, SfxId.EnemyAttack, SfxId.Kill);
            GameObject death = DeathVfx("YetiJovemMorte", Swatch.YetiFur, Swatch.YetiSkin, 34, 0.3f, 7f);
            AddBits(death, Swatch.Snow, Swatch.Frost, 12, 0.22f, 6f);
            Effects(enemy, HitVfx("YetiJovemAcerto", Swatch.YetiFur, Swatch.YetiSkin), SaveVfx(death, 1.1f));
            SaveEnemy(enemy, "YetiJovem");
        }

        static void BuildEscorpiao()
        {
            Enemy enemy = NewEnemy("Escorpiao", 0.45f, 0.9f);
            DressEscorpiao(enemy);
            AddHitBox(enemy, new Vector3(0f, 0.36f, -0.12f), new Vector3(0.74f, 0.42f, 1f));
            AddHitBox(enemy, new Vector3(0f, 0.22f, 0.05f), new Vector3(1.3f, 0.4f, 1f));
            AddHitBox(enemy, new Vector3(0.45f, 0.38f, 0.85f), new Vector3(0.5f, 0.32f, 0.8f));
            AddHitBox(enemy, new Vector3(-0.45f, 0.38f, 0.85f), new Vector3(0.5f, 0.32f, 0.8f));
            AddHitBox(enemy, new Vector3(0f, 0.85f, -0.65f), new Vector3(0.32f, 0.95f, 0.5f));
            Body(enemy, "escorpiao", "Escorpião", 70f, 4.4f, 10f);
            Melee(enemy, 1.9f, 0.4f, 1.1f, 4f, 1.2f);
            Reward(enemy, 3, 6, "deserto", DropOf("carne_crua", 1, 1, 0.3f));
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headFraction = 0.5f;
            enemy.headCenter = new Vector3(0f, 0.47f, 0.4f);
            enemy.headRadius = 0.24f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 30f;
            enemy.turnSharpness = 12f;
            enemy.knockbackScale = 0.8f;
            enemy.jumpSpeed = 6f;
            enemy.poisonDps = 4f;
            enemy.poisonSeconds = 4f;
            EnemyAnimator animator = Look(enemy, 0.015f, 0.55f, 0.05f, 1f);
            Sounds(animator, SfxId.EnemyGrowl, 1.6f, 9f, SfxId.Sting, SfxId.Kill);
            GameObject death = DeathVfx("EscorpiaoMorte", Swatch.ScorpionAmber, Swatch.ScorpionDark, 22, 0.2f, 6f);
            AddBits(death, Swatch.Poison, Swatch.Goo, 8, 0.16f, 5f);
            Effects(enemy, HitVfx("EscorpiaoAcerto", Swatch.ScorpionAmber, Swatch.Poison), SaveVfx(death, 0.9f));
            SaveEnemy(enemy, "Escorpiao");
        }

        static void BuildLagarto()
        {
            Enemy enemy = NewEnemy("Lagarto", 0.3f, 0.62f);
            DressLagarto(enemy);
            AddHitBox(enemy, new Vector3(0f, 0.27f, -0.1f), new Vector3(0.36f, 0.3f, 0.9f));
            AddHitBox(enemy, new Vector3(0f, 0.15f, 0.05f), new Vector3(0.8f, 0.28f, 0.75f));
            AddHitBox(enemy, new Vector3(0f, 0.16f, -0.8f), new Vector3(0.16f, 0.16f, 0.6f));
            Body(enemy, "lagarto", "Lagarto", 35f, 7f, 7f);
            Melee(enemy, 1.6f, 0.25f, 0.9f, 5f, 0.8f);
            Reward(enemy, 2, 4, "deserto", DropOf("carne_crua", 1, 1, 0.55f));
            enemy.moveStyle = MoveStyle.Slither;
            enemy.headFraction = 0.5f;
            enemy.headCenter = new Vector3(0f, 0.35f, 0.58f);
            enemy.headRadius = 0.22f;
            enemy.aggroRange = 28f;
            enemy.acceleration = 45f;
            enemy.turnSharpness = 18f;
            enemy.knockbackScale = 1.3f;
            enemy.jumpSpeed = 6.5f;
            enemy.dartCycle = 0.9f;
            EnemyAnimator animator = Look(enemy, 0.012f, 0.7f, 0.05f, 0.8f);
            Sounds(animator, SfxId.Spit, 1.5f, 8f, SfxId.EnemyAttack, SfxId.Kill);
            GameObject death = DeathVfx("LagartoMorte", Swatch.RedRock, Swatch.RedRockDark, 16, 0.18f, 5f);
            AddBits(death, Swatch.Red, Swatch.BlossomYellow, 6, 0.14f, 5f);
            Effects(enemy, HitVfx("LagartoAcerto", Swatch.RedRock, Swatch.Blood), SaveVfx(death, 0.8f));
            SaveEnemy(enemy, "Lagarto");
        }

        static void BuildMumia()
        {
            Enemy enemy = NewEnemy("Mumia", 0.34f, 1.85f);
            DressMumia(enemy);
            AddHitBox(enemy, new Vector3(0f, 1.42f, 0.42f), new Vector3(0.66f, 0.24f, 0.7f));
            Body(enemy, "mumia", "Múmia", 180f, 2.2f, 22f);
            Melee(enemy, 1.9f, 0.55f, 1.5f, 2f, 4f);
            Reward(enemy, 8, 12, "deserto", DropOf("pano", 2, 4, 0.7f), DropOf("bandagem", 1, 1, 0.2f));
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.headFraction = 0.85f;
            enemy.headCenter = new Vector3(0f, 1.78f, 0.07f);
            enemy.headRadius = 0.23f;
            enemy.aggroRange = 24f;
            enemy.acceleration = 10f;
            enemy.turnSharpness = 5f;
            enemy.knockbackScale = 0.4f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 2f;
            EnemyAnimator animator = Look(enemy, 0.02f, 0.65f, 0.03f, 1.1f);
            animator.stepShake = 0.03f;
            animator.windupGrowl = true;
            Sounds(animator, SfxId.EnemyGrowl, 0.5f, 9f, SfxId.EnemyAttack, SfxId.Kill);
            GameObject death = DeathVfx("MumiaMorte", Swatch.MummyCloth, Swatch.Paper, 26, 0.26f, 5f);
            AddBits(death, Swatch.Bone, Swatch.Smoke, 8, 0.2f, 5f);
            Effects(enemy, HitVfx("MumiaAcerto", Swatch.MummyCloth, Swatch.Smoke), SaveVfx(death, 1f));
            SaveEnemy(enemy, "Mumia");
        }

        static void BuildPirata()
        {
            Enemy enemy = NewHumanoid("Pirata", Swatch.ClothWhite, Swatch.ClothNavy);
            Body(enemy, "pirata", "Pirata", 70f, 3.4f, 9f);
            Reward(enemy, 6, 10, "ilha", DropOf("municao_762", 8, 18, 0.22f), DropOf("municao_556", 8, 18, 0.22f));
            enemy.aggroRange = 30f;
            enemy.leashRange = 55f;
            enemy.guns = Guns(new EnemyGun
            {
                item = Item("pistola"),
                pellets = 1,
                damage = 9f,
                spread = 4f,
                burst = 3,
                burstInterval = 0.17f,
                range = 24f,
                speed = 150f,
                windup = 0.65f,
                cooldown = 2f,
                aimSound = SfxId.ReloadEnd,
                muzzleOffset = new Vector3(0.2f, 1.36f, 0.6f),
                ammoDrop = DropOf("municao_9mm", 4, 10, 0.7f),
                gunDropChance = 0.06f
            });
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.costumes = new[]
            {
                Suit("pirata_capitao", true, 1, Costume("camiseta", "traje_pirata_camisa", Swatch.ClothWhite), Costume("calca_cargo", "traje_pirata_calca", Swatch.ClothNavy)),
                Suit("pirata_marujo", true, 0, Costume("camiseta", "traje_pirata_camisa", Swatch.ClothWhite), Costume("bermuda", "traje_pirata_bermuda", Swatch.ClothNavy))
            };
            Effects(enemy, HitVfx("PirataAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("PirataMorte", Swatch.ClothWhite, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            SaveEnemy(enemy, "Pirata");
        }

        static void BuildCacador()
        {
            Enemy enemy = NewHumanoid("Cacador", Swatch.ClothOlive, Swatch.ClothKhaki);
            Body(enemy, "cacador", "Caçador", 80f, 3.2f, 16f);
            Reward(enemy, 8, 12, "tundra", DropOf("carne_crua", 1, 2, 0.35f), DropOf("municao_762", 8, 18, 0.22f), DropOf("municao_556", 8, 18, 0.22f));
            enemy.aggroRange = 40f;
            enemy.leashRange = 65f;
            enemy.guns = Guns(new EnemyGun
            {
                item = Item("rifle_caca"),
                pellets = 1,
                damage = 16f,
                spread = 1.1f,
                burst = 1,
                burstInterval = 0.2f,
                range = 42f,
                speed = 260f,
                windup = 1f,
                cooldown = 2.4f,
                aimSound = SfxId.BoltCycle,
                muzzleOffset = new Vector3(0.16f, 1.42f, 0.9f),
                ammoDrop = DropOf("municao_308", 2, 5, 0.6f),
                gunDropChance = 0.04f
            });
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.costumes = new[]
            {
                Suit("cacador_pele", true, 0, Costume("jaqueta", "traje_cacador_parca", Swatch.ClothOlive), Costume("calca_cargo", "traje_cacador_calca", Swatch.ClothKhaki)),
                Suit("cacador_neve", false, 0, Costume("jaqueta", "traje_cacador_parca", Swatch.ClothOlive), Costume("calca_cargo", "traje_cacador_calca", Swatch.ClothKhaki), Costume("ushanka", "traje_cacador_ushanka", Swatch.ClothBrown))
            };
            Effects(enemy, HitVfx("CacadorAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("CacadorMorte", Swatch.ClothOlive, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            SaveEnemy(enemy, "Cacador");
        }

        static void BuildBandido()
        {
            Enemy enemy = NewHumanoid("Bandido", Swatch.ClothKhaki, Swatch.Denim);
            Body(enemy, "bandido", "Bandido", 85f, 3.4f, 7f);
            Reward(enemy, 8, 12, "deserto", DropOf("municao_762", 8, 18, 0.22f), DropOf("municao_556", 8, 18, 0.22f));
            enemy.aggroRange = 30f;
            enemy.leashRange = 55f;
            var shotgun = new EnemyGun
            {
                item = Item("escopeta_pump"),
                pellets = 5,
                damage = 7f,
                spread = 6.5f,
                burst = 1,
                burstInterval = 0.2f,
                range = 15f,
                speed = 140f,
                windup = 0.75f,
                cooldown = 1.9f,
                aimSound = SfxId.BoltCycle,
                muzzleOffset = new Vector3(0.18f, 1.38f, 0.85f),
                ammoDrop = DropOf("cartucho_12", 3, 6, 0.6f),
                gunDropChance = 0.04f
            };
            var rifle = new EnemyGun
            {
                item = Item("rifle_alavanca"),
                pellets = 1,
                damage = 15f,
                spread = 1.8f,
                burst = 2,
                burstInterval = 0.45f,
                range = 30f,
                speed = 220f,
                windup = 0.85f,
                cooldown = 2.2f,
                aimSound = SfxId.BoltCycle,
                muzzleOffset = new Vector3(0.18f, 1.4f, 0.85f),
                ammoDrop = DropOf("municao_44", 3, 8, 0.6f),
                gunDropChance = 0.04f
            };
            enemy.guns = Guns(shotgun, rifle);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.costumes = new[]
            {
                Suit("bandido_poncho", false, 0, Costume("chapeu_cowboy", "traje_bandido_chapeu", Swatch.Leather), Costume("bandana", "traje_bandido_bandana", Swatch.ClothBlack), Costume("jaqueta", "traje_bandido_casaco", Swatch.ClothKhaki), Costume("calca_cargo", "traje_bandido_calca", Swatch.Denim)),
                Suit("bandido_couro", true, 0, Costume("bandana", "traje_bandido_lenco", Swatch.ClothRed), Costume("camiseta", "traje_bandido_camisa", Swatch.ClothWhite), Costume("calca_cargo", "traje_bandido_calca_escura", Swatch.ClothBlack))
            };
            Effects(enemy, HitVfx("BandidoAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("BandidoMorte", Swatch.ClothKhaki, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            SaveEnemy(enemy, "Bandido");
        }

        static Enemy NewHumanoid(string name, Swatch shirt, Swatch pants)
        {
            Enemy enemy = NewEnemy(name, 0.35f, 1.8f);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            GameObject copy = CharacterCopy(enemy.transform, Layers.enemy);
            if (copy != null)
            {
                animator.visual = copy.transform;
                animator.model = copy.GetComponentInChildren<CharacterModel>(true);
                if (name == "Policial") PlayerCharacterBuilder.AddGear(animator.model, name + "Gear", 3, lit);
                animator.renderers = copy.GetComponentsInChildren<Renderer>(true);
            }
            else
            {
                Debug.LogWarning($"[Builder] {AssetPaths.characterPreviewPrefab} não encontrado; {name} vai usar um boneco simples.");
                AddVisual(enemy, SaveMesh(FallbackHumanoid(shirt, pants, true), name + "Simples"), null);
            }
            Melee(enemy, 2f, 0.4f, 1.2f, 2f, 0f);
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headFraction = 0.77f;
            enemy.headCenter = new Vector3(0f, 1.625f, 0.006f);
            enemy.headRadius = 0.245f;
            enemy.acceleration = 20f;
            enemy.turnSharpness = 9f;
            enemy.knockbackScale = 0.8f;
            enemy.jumpSpeed = 0f;
            enemy.patrolRadius = 9f;
            enemy.tracerColor = new Color(1f, 0.45f, 0.3f, 1f);
            EnemyAnimator look = Look(enemy, 0.05f, 1.4f, 0.03f, 0.9f);
            look.idleVoice = false;
            look.voiceSound = SfxId.BoltCycle;
            look.aggroSound = SfxId.BoltCycle;
            look.voicePitch = 1f;
            look.attackSound = SfxId.Swing;
            look.deathSound = SfxId.PlayerDeath;
            return enemy;
        }

        static GameObject CharacterCopy(Transform parent, int layer)
        {
            var preview = AssetDatabase.LoadAssetAtPath<GameObject>(AssetPaths.characterPreviewPrefab);
            if (preview == null || preview.GetComponentInChildren<CharacterModel>(true) == null) return null;
            GameObject copy = Object.Instantiate(preview, parent);
            copy.name = "Visual";
            copy.transform.localPosition = Vector3.zero;
            copy.transform.localRotation = Quaternion.identity;
            foreach (Collider collider in copy.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
            foreach (Rigidbody body in copy.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(body);
            foreach (AudioListener listener in copy.GetComponentsInChildren<AudioListener>(true)) Object.DestroyImmediate(listener);
            foreach (Camera view in copy.GetComponentsInChildren<Camera>(true)) Object.DestroyImmediate(view);
            BuildKit.SetLayerRecursively(copy, layer);
            return copy;
        }

        static MeshKit FallbackHumanoid(Swatch shirt, Swatch pants, bool armed)
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.11f, 0.45f, 0f), new Vector3(0.17f, 0.9f, 0.2f), pants);
                kit.Box(new Vector3(side * 0.11f, 0.05f, 0.04f), new Vector3(0.18f, 0.1f, 0.27f), Swatch.Leather);
                Limb(kit, new Vector3(side * 0.29f, 1.44f, 0f), new Vector3(side * 0.16f, 1.28f, armed ? 0.36f : 0.05f), 0.11f, shirt);
                kit.Box(new Vector3(side * 0.15f, 1.27f, armed ? 0.4f : 0.06f), new Vector3(0.09f, 0.09f, 0.09f), Swatch.Skin);
            }
            kit.Box(new Vector3(0f, 1.2f, 0f), new Vector3(0.48f, 0.62f, 0.26f), shirt);
            kit.Box(new Vector3(0f, 1.66f, 0f), new Vector3(0.28f, 0.3f, 0.28f), Swatch.Skin);
            kit.Box(new Vector3(0f, 1.82f, -0.02f), new Vector3(0.3f, 0.06f, 0.3f), Swatch.BarkDark);
            kit.Box(new Vector3(-0.06f, 1.68f, 0.145f), new Vector3(0.04f, 0.05f, 0.01f), Swatch.EyeBlack);
            kit.Box(new Vector3(0.06f, 1.68f, 0.145f), new Vector3(0.04f, 0.05f, 0.01f), Swatch.EyeBlack);
            if (armed) kit.Box(new Vector3(0.05f, 1.3f, 0.6f), new Vector3(0.07f, 0.11f, 0.55f), Swatch.MetalDark);
            return kit;
        }

        static void BuildTrader()
        {
            GameObject root = BuildKit.NewObject("Trader", null, Layers.item);
            root.AddComponent<NetworkObject>();
            Trader trader = root.AddComponent<Trader>();
            trader.tradeRange = 6.5f;
            trader.sellRatio = 0.4f;
            CapsuleCollider body = root.AddComponent<CapsuleCollider>();
            body.center = new Vector3(0f, 0.9f, 0f);
            body.radius = 0.42f;
            body.height = 1.8f;
            GameObject stall = BuildKit.NewObject("Banca", root.transform, Layers.world);
            BuildKit.AddMesh(stall, SaveNpcMesh(StallKit(), "Banca"), lit);
            AddBox(stall, new Vector3(0f, -0.19f, 0.7f), new Vector3(3.3f, 0.38f, 3.2f));
            AddBox(stall, new Vector3(0f, -0.29f, 2.45f), new Vector3(1.4f, 0.18f, 0.36f));
            AddBox(stall, new Vector3(0f, 0.5f, 0.95f), new Vector3(2.46f, 1f, 0.72f));
            AddBox(stall, new Vector3(-1.18f, 1.19f, 1.22f), new Vector3(0.12f, 2.38f, 0.12f));
            AddBox(stall, new Vector3(1.18f, 1.19f, 1.22f), new Vector3(0.12f, 2.38f, 0.12f));
            AddBox(stall, new Vector3(-1.18f, 1.3f, -0.62f), new Vector3(0.12f, 2.6f, 0.12f));
            AddBox(stall, new Vector3(1.18f, 1.3f, -0.62f), new Vector3(0.12f, 2.6f, 0.12f));
            AddBox(stall, new Vector3(-1f, 0.43f, -0.35f), new Vector3(0.62f, 0.86f, 0.62f));
            AddBox(stall, new Vector3(0.95f, 0.25f, -0.35f), new Vector3(0.56f, 0.5f, 0.44f));
            var lanternKit = new MeshKit();
            lanternKit.Prism(new Vector3(-1.05f, 1.84f, 1.22f), 0.075f, 0.075f, 0.18f, 6, Swatch.Fire);
            GameObject lantern = BuildKit.NewObject("Lanterna", stall.transform, Layers.world);
            BuildKit.AddMesh(lantern, SaveNpcMesh(lanternKit, "BancaLanterna"), glow, false);
            GameObject copy = CharacterCopy(root.transform, 0);
            if (copy != null)
            {
                trader.visual = copy.transform;
                trader.model = copy.GetComponentInChildren<CharacterModel>(true);
            }
            else
            {
                Debug.LogWarning($"[Builder] {AssetPaths.characterPreviewPrefab} não encontrado; o mercador vai usar um boneco simples.");
                GameObject visual = BuildKit.NewObject("Visual", root.transform);
                BuildKit.AddMesh(visual, SaveNpcMesh(FallbackHumanoid(Swatch.ClothYellow, Swatch.Denim, false), "MercadorSimples"), lit);
                trader.visual = visual.transform;
            }
            BuildKit.SavePrefab(root, AssetPaths.traderPrefab);
        }

        static MeshKit StallKit()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, -0.19f, 0.7f), new Vector3(3.3f, 0.38f, 3.2f), Swatch.PlankDark);
            for (int i = 0; i < 7; i++) kit.Box(new Vector3(-1.41f + i * 0.47f, 0.004f, 0.7f), new Vector3(0.035f, 0.01f, 3.2f), Swatch.WoodDark);
            kit.Box(new Vector3(0f, -0.29f, 2.45f), new Vector3(1.4f, 0.18f, 0.36f), Swatch.PlankLight);
            kit.Box(new Vector3(0f, 0.46f, 0.95f), new Vector3(2.3f, 0.92f, 0.6f), Swatch.PlankLight);
            kit.Box(new Vector3(0f, 0.95f, 0.95f), new Vector3(2.46f, 0.07f, 0.72f), Swatch.PlankDark);
            for (int i = 0; i < 5; i++) kit.Box(new Vector3(-0.92f + i * 0.46f, 0.46f, 1.255f), new Vector3(0.05f, 0.86f, 0.02f), Swatch.PlankDark);
            for (int x = -1; x <= 1; x += 2)
            {
                kit.Box(new Vector3(x * 1.18f, 1.19f, 1.22f), new Vector3(0.1f, 2.38f, 0.1f), Swatch.WoodDark);
                kit.Box(new Vector3(x * 1.18f, 1.3f, -0.62f), new Vector3(0.1f, 2.6f, 0.1f), Swatch.WoodDark);
            }
            for (int i = 0; i < 6; i++)
            {
                float x = -1.25f + i * 0.5f;
                kit.Box(new Vector3(x, 2.49f, 0.335f), Quaternion.Euler(6.8f, 0f, 0f), new Vector3(0.5f, 0.05f, 2.2f), i % 2 == 0 ? Swatch.ClothRed : Swatch.ClothWhite);
            }
            for (int i = 0; i < 12; i++)
            {
                float x = -1.375f + i * 0.25f;
                Swatch color = i % 2 == 0 ? Swatch.ClothRed : Swatch.ClothWhite;
                var left = new Vector3(x - 0.125f, 2.355f, 1.43f);
                var right = new Vector3(x + 0.125f, 2.355f, 1.43f);
                var tip = new Vector3(x, 2.2f, 1.43f);
                kit.TriangleFacing(left, right, tip, Vector3.forward, color);
                kit.TriangleFacing(left, right, tip, Vector3.back, color);
            }
            kit.Box(new Vector3(0f, 2.1f, 1.3f), new Vector3(1f, 0.32f, 0.05f), Swatch.WoodLight);
            kit.matrix = Matrix4x4.TRS(new Vector3(0f, 2.1f, 1.32f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(Vector3.zero, 0.12f, 0.12f, 0.03f, 10, Swatch.Gold);
            kit.matrix = Matrix4x4.identity;
            kit.Box(new Vector3(-1.05f, 2.2f, 1.22f), new Vector3(0.015f, 0.4f, 0.015f), Swatch.MetalDark);
            kit.Prism(new Vector3(-1.05f, 2.02f, 1.22f), 0.09f, 0f, 0.08f, 6, Swatch.MetalDark);
            kit.Box(new Vector3(-0.8f, 1.11f, 0.9f), new Vector3(0.38f, 0.24f, 0.32f), Swatch.WoodLight);
            kit.Blob(new Vector3(-0.88f, 1.26f, 0.86f), new Vector3(0.08f, 0.08f, 0.08f), 0, 0.1f, 141, Swatch.Berry);
            kit.Blob(new Vector3(-0.73f, 1.26f, 0.93f), new Vector3(0.08f, 0.08f, 0.08f), 0, 0.1f, 142, Swatch.Gold);
            kit.Blob(new Vector3(-0.8f, 1.27f, 0.8f), new Vector3(0.07f, 0.07f, 0.07f), 0, 0.1f, 143, Swatch.LeafLight);
            for (int i = 0; i < 3; i++)
            {
                var bottle = new Vector3(0.38f + i * 0.13f, 0.985f, 0.85f);
                kit.Prism(bottle, 0.045f, 0.045f, 0.22f, 6, i == 1 ? Swatch.WaterShallow : Swatch.Glass);
                kit.Prism(bottle + Vector3.up * 0.22f, 0.02f, 0.02f, 0.07f, 5, Swatch.Glass);
            }
            kit.Prism(new Vector3(0.02f, 0.985f, 1.05f), 0.12f, 0.08f, 0.05f, 8, Swatch.Coin);
            kit.Prism(new Vector3(0.05f, 1.035f, 1.03f), 0.07f, 0.04f, 0.04f, 8, Swatch.Gold);
            kit.Box(new Vector3(0.88f, 1.06f, 1f), new Vector3(0.3f, 0.15f, 0.22f), Swatch.ClothOlive);
            kit.Box(new Vector3(0.88f, 1.06f, 1.112f), new Vector3(0.3f, 0.04f, 0.006f), Swatch.Hazard);
            kit.Prism(new Vector3(-1f, 0f, -0.35f), 0.3f, 0.3f, 0.85f, 10, Swatch.WoodDark);
            kit.Prism(new Vector3(-1f, 0.12f, -0.35f), 0.31f, 0.31f, 0.06f, 10, Swatch.MetalDark);
            kit.Prism(new Vector3(-1f, 0.66f, -0.35f), 0.31f, 0.31f, 0.06f, 10, Swatch.MetalDark);
            kit.Blob(new Vector3(0.95f, 0.25f, -0.35f), new Vector3(0.28f, 0.25f, 0.22f), 1, 0.08f, 144, Swatch.Paper);
            kit.Blob(new Vector3(0.7f, 0.18f, -0.55f), new Vector3(0.2f, 0.18f, 0.18f), 1, 0.08f, 145, Swatch.Tarp);
            return kit;
        }

        static CharacterProfile TundraTrader() => new CharacterProfile { skinTone = 0, hairStyle = 4, hairColor = 4, eyeColor = 2, beard = 0, face = 1, [Trait.Body] = 6, [Trait.Height] = 2, [Trait.Eyes] = 7, [Trait.Freckles] = 2, [Trait.Blush] = 2, [Trait.Lips] = 1, [Trait.Silhouette] = CharacterSilhouette.feminine };

        public static void RefreshTraders()
        {
            var tundra = BuildKit.Load<ShopCatalog>(AssetPaths.shopsFolder + "/shop_tundra.asset");
            tundra.traderProfile = TundraTrader();
            EditorUtility.SetDirty(tundra);
            AssetDatabase.SaveAssets();
        }

        static void BuildShops()
        {
            ShopCatalog ilha = NewShop("shop_ilha", "Zé", "Peixe fresco, bala barata e conversa fiada! Chega mais.");
            ilha.traderProfile = new CharacterProfile { skinTone = 3, hairStyle = 1, hairColor = 0, eyeColor = 0, beard = 1, face = 1, [Trait.Body] = 4, [Trait.Nose] = 1, [Trait.Blush] = 3, [Trait.BodyHair] = 3, [Trait.Necklace] = 4, [Trait.WristLeft] = 3 };
            ilha.traderOutfit = Wardrobe(Item("bone"), Item("camisa_florida"), Item("bermuda"), Item("oculos_sol"));
            ilha.traderHeldItem = Item("peixe");
            var ilhaStock = new List<ShopEntry>();
            Sell(ilhaStock, "fuzil_ak", 1, 2800);
            Mods(ilhaStock, "mod_balas_magneticas", "mod_vampiro", "mod_pes_ligeiros", "mod_bala_semente", "mod_lenhador");
            Sell(ilhaStock, "municao_9mm", 10, 10);
            Sell(ilhaStock, "municao_44", 10, 14);
            Sell(ilhaStock, "municao_762", 10, 18);
            Sell(ilhaStock, "cartucho_12", 10, 16);
            Basics(ilhaStock);
            Sell(ilhaStock, "refrigerante", 1, 10);
            Sell(ilhaStock, "peixe", 1, 14);
            Sell(ilhaStock, "frutinhas", 5, 8);
            Sell(ilhaStock, "coco", 1, 12);
            Sell(ilhaStock, "banana", 1, 10);
            Supplies(ilhaStock);
            Farm(ilhaStock, "ilha");
            RareAmmo(ilhaStock);
            Special(ilhaStock);
            Sell(ilhaStock, AirstrikeSystem.itemId, 1, 3500);
            Sell(ilhaStock, MoleSystem.itemId, 1, 6500);
            Sell(ilhaStock, OrbitalSystem.itemId, 1, 9000);
            Garments(ilhaStock, "ilha");
            SaveShop(ilha, ilhaStock);

            ShopCatalog tundra = NewShop("shop_tundra", "Nina", "Esquenta as mãos aí! Munição, comida quente e ferramenta boa.");
            tundra.traderProfile = TundraTrader();
            tundra.traderOutfit = Wardrobe(Item("ushanka"), Item("casaco_inverno"), Item("calca_cargo"));
            tundra.traderHeldItem = Item("machado");
            var tundraStock = new List<ShopEntry>();
            Sell(tundraStock, "carabina_sks", 1, 1800);
            Sell(tundraStock, MafiaRules.revolverId, 1, 2900);
            Sell(tundraStock, MafiaRules.knuckleId, 1, 640);
            Sell(tundraStock, "municao_45", 10, 16);
            Mods(tundraStock, "mod_pulo_duplo", "mod_ricochete", "mod_coracao", "mod_mira_firme", "mod_estomago");
            Sell(tundraStock, "municao_308", 10, 20);
            Sell(tundraStock, "municao_762", 10, 18);
            Sell(tundraStock, "municao_44", 10, 14);
            Sell(tundraStock, "municao_9mm", 10, 10);
            Sell(tundraStock, "virote", 10, 12);
            Basics(tundraStock);
            Sell(tundraStock, "cantil", 1, 25);
            Sell(tundraStock, "carne_assada", 1, 15);
            Sell(tundraStock, "ensopado", 1, 55);
            Sell(tundraStock, "pao", 1, 12);
            Sell(tundraStock, "chocolate", 1, 20);
            Supplies(tundraStock);
            Farm(tundraStock, "tundra");
            RareAmmo(tundraStock);
            Special(tundraStock);
            Sell(tundraStock, AirstrikeSystem.itemId, 1, 3500);
            Sell(tundraStock, MoleSystem.itemId, 1, 6500);
            Sell(tundraStock, OrbitalSystem.itemId, 1, 9000);
            Garments(tundraStock, "tundra");
            SaveShop(tundra, tundraStock);

            ShopCatalog deserto = NewShop("shop_deserto", "Omar", "Bem-vindo ao bazar, amigo! Aqui tudo tem preço.");
            deserto.traderProfile = new CharacterProfile { skinTone = 4, hairStyle = 0, hairColor = 0, eyeColor = 0, beard = 2, face = 0, [Trait.Body] = 5, [Trait.Height] = 3, [Trait.Nose] = 4, [Trait.Brows] = 3, [Trait.Mark] = 2, [Trait.Earrings] = 4, [Trait.WristRight] = 8, [Trait.Ring] = 2 };
            deserto.traderOutfit = Wardrobe(Item("oculos_sol"), Item("poncho"), Item("calca_larga"));
            deserto.traderHeldItem = Item("refrigerante");
            var desertoStock = new List<ShopEntry>();
            Sell(desertoStock, "escopeta_pump", 1, 1600);
            Mods(desertoStock, "mod_bala_explosiva", "mod_recuo_foguete", "mod_sorte", "mod_gatilho_leve", "mod_botas_mola", "mod_calibre");
            Sell(desertoStock, "municao_44", 10, 14);
            Sell(desertoStock, "cartucho_12", 10, 16);
            Sell(desertoStock, "municao_50", 5, 20);
            Sell(desertoStock, "municao_762", 10, 18);
            Sell(desertoStock, "municao_9mm", 10, 10);
            Basics(desertoStock);
            Sell(desertoStock, "refrigerante", 1, 10);
            Sell(desertoStock, "cantil", 1, 25);
            Sell(desertoStock, "suco", 1, 16);
            Sell(desertoStock, "milho_assado", 1, 16);
            Sell(desertoStock, "maca", 1, 9);
            Supplies(desertoStock);
            Farm(desertoStock, "deserto");
            RareAmmo(desertoStock);
            Special(desertoStock);
            Sell(desertoStock, AirstrikeSystem.itemId, 1, 3500);
            Sell(desertoStock, MoleSystem.itemId, 1, 6500);
            Sell(desertoStock, OrbitalSystem.itemId, 1, 9000);
            Garments(desertoStock, "deserto");
            SaveShop(deserto, desertoStock);

            ShopCatalog abismo = NewShop("shop_abismo", "Vesta", "Chega perto da luz! Vela, virote e corda, que aqui embaixo é o que mais falta.");
            abismo.traderProfile = new CharacterProfile { skinTone = 2, hairStyle = 4, hairColor = 5, eyeColor = 3, beard = 0, face = 1, [Trait.Body] = 5, [Trait.Height] = 2, [Trait.Eyes] = 5, [Trait.Freckles] = 1, [Trait.Necklace] = 4 };
            abismo.traderOutfit = Wardrobe(Item("poncho"), Item("calca_larga"), Item("bandana_cabeca"));
            abismo.traderHeldItem = Item("cogumelo");
            var abismoStock = new List<ShopEntry>();
            Sell(abismoStock, "besta", 1, 1300);
            Sell(abismoStock, "besta_pesada", 1, 2400);
            Sell(abismoStock, "arcabuz_cristal", 1, 2200);
            Mods(abismoStock, "mod_pulo_duplo", "mod_ricochete", "mod_coracao", "mod_botas_mola", "mod_perfurante");
            Sell(abismoStock, "virote", 10, 12);
            Sell(abismoStock, "virote_lume", 4, 64);
            Sell(abismoStock, "estilhaco_geodo", 8, 80);
            Sell(abismoStock, "cartucho_12", 10, 16);
            Sell(abismoStock, "municao_762", 10, 18);
            Sell(abismoStock, "municao_9mm", 10, 10);
            Basics(abismoStock);
            Sell(abismoStock, "mochila_paraquedas", 1, 260);
            Sell(abismoStock, "tocha_parede", 2, 12);
            Sell(abismoStock, "lampiao_mesa", 1, 30);
            Sell(abismoStock, "cogumelo", 3, 10);
            Sell(abismoStock, "carne_assada", 1, 15);
            Sell(abismoStock, "pao", 1, 12);
            Sell(abismoStock, "suco", 1, 16);
            Sell(abismoStock, "pe_de_cabra", 1, 110);
            Supplies(abismoStock);
            Farm(abismoStock, "abismo");
            RareAmmo(abismoStock);
            Special(abismoStock);
            Sell(abismoStock, AirstrikeSystem.itemId, 1, 3500);
            Sell(abismoStock, MoleSystem.itemId, 1, 6500);
            Sell(abismoStock, OrbitalSystem.itemId, 1, 9000);
            Garments(abismoStock, CavernMap.id);
            SaveShop(abismo, abismoStock);
        }

        static void Basics(List<ShopEntry> stock)
        {
            Sell(stock, "granada", 1, 220);
            Sell(stock, "c4", 1, 900);
            Sell(stock, "bandagem", 1, 20);
            Sell(stock, "analgesico", 1, 35);
            Sell(stock, "kit_medico", 1, 90);
            Sell(stock, "agua", 1, 12);
            Sell(stock, "enlatado", 1, 18);
            Sell(stock, "barra_cereal", 1, 8);
        }

        static void RareAmmo(List<ShopEntry> stock)
        {
            Restock(stock, "municao_9mm", 10, 10);
            Restock(stock, "municao_22", 10, 8);
            Restock(stock, "municao_44", 10, 14);
            Restock(stock, "municao_45", 10, 14);
            Restock(stock, "cartucho_12", 10, 16);
            Restock(stock, "virote", 10, 12);
            Restock(stock, "municao_762", 10, 18);
            Restock(stock, "municao_556", 10, 18);
            Restock(stock, "municao_308", 10, 20);
            Restock(stock, "municao_50", 5, 40);
        }

        static void Special(List<ShopEntry> stock)
        {
            Mods(stock, "mod_bala_eletrica", "mod_bala_fogo");
            Sell(stock, "megabuster", 1, 2500);
            Sell(stock, "lanca_chamas", 1, 5500);
            Sell(stock, "bazuca_quadrupla", 1, 7500);
            Sell(stock, "minigun", 1, 8000);
            Sell(stock, "railgun", 1, 9500);
            Sell(stock, "combustivel", 50, 60);
            Sell(stock, "foguete", 1, 160);
            Sell(stock, "celula_trilho", 2, 110);
        }

        static void Restock(List<ShopEntry> stock, string itemId, int amount, int price)
        {
            for (int i = 0; i < stock.Count; i++)
            {
                if (stock[i].item != null && stock[i].item.id == itemId) return;
            }
            Sell(stock, itemId, amount, price);
        }

        static void Supplies(List<ShopEntry> stock)
        {
            Sell(stock, "madeira", 10, 20);
            Sell(stock, "pedra", 10, 20);
            Sell(stock, "metal", 10, 50);
            Sell(stock, "polvora", 5, 40);
            Sell(stock, "pano", 5, 20);
            Sell(stock, "corda", 2, 16);
            Sell(stock, "machado", 1, 120);
            Sell(stock, "picareta", 1, 140);
            Sell(stock, "martelo", 1, 80);
            Sell(stock, "galao_gasolina", 1, 75);
            Sell(stock, "kit_reparo", 1, 140);
            Sell(stock, FishBook.rodId, 1, 90);
            Sell(stock, BoatBook.rowItem, 1, 420);
            Sell(stock, BoatBook.motorItem, 1, 650);
            Sell(stock, "vale_" + BoatBook.ski, 1, 2600);
            Sell(stock, "vale_" + BoatBook.sail, 1, 3200);
            Sell(stock, "vale_" + BoatBook.speed, 1, 4200);
            Sell(stock, "vale_" + BoatBook.trawler, 1, 7800);
        }

        static void Mods(List<ShopEntry> stock, params string[] ids)
        {
            foreach (string id in ids)
            {
                ItemDefinition mod = Item(id);
                if (mod != null) stock.Add(new ShopEntry { item = mod, amount = 1, price = ModPrice(mod.rarity) });
            }
        }

        static int ModPrice(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Common: return 60;
                case Rarity.Uncommon: return 150;
                case Rarity.Rare: return 350;
                case Rarity.Epic: return 800;
                default: return 1500;
            }
        }

        static void Sell(List<ShopEntry> stock, string itemId, int amount, int price)
        {
            ItemDefinition item = Item(itemId);
            if (item != null) stock.Add(new ShopEntry { item = item, amount = amount, price = price });
        }

        static ShopCatalog NewShop(string id, string traderName, string greeting)
        {
            ShopCatalog shop = ScriptableObject.CreateInstance<ShopCatalog>();
            shop.id = id;
            shop.traderName = traderName;
            shop.greeting = greeting;
            return shop;
        }

        static bool IsLegendaryGun(ShopEntry entry) => entry.item.rarity == Rarity.Legendary && entry.item.weapon != null && entry.item.weapon.isGun;

        static void WantAttachments(List<ShopEntry> wanted)
        {
            foreach (AttachmentInfo info in Attachments.all)
            {
                ItemDefinition part = Item(info.id);
                if (part != null) wanted.Add(new ShopEntry { item = part, amount = 1, price = part.price });
            }
        }

        static void WantTreasures(List<ShopEntry> wanted)
        {
            foreach (string id in new[] { "sabre_sineiro", "lamina_juramento", "foice_lume", "montante_geodo", "cajado_lume", "grimorio_queda", "cetro_vazio" })
            {
                ItemDefinition treasure = Item(id);
                if (treasure != null) wanted.Add(new ShopEntry { item = treasure, amount = 1, price = Mathf.RoundToInt(treasure.price * 0.75f) });
            }
        }

        static void Farm(List<ShopEntry> stock, string map)
        {
            Sell(stock, CropBook.hoe, 1, 55);
            Sell(stock, CropBook.wateringCan, 1, 50);
            Sell(stock, CropBook.bucket, 1, 38);
            Sell(stock, CropBook.shears, 1, 65);
            Sell(stock, CropBook.lasso, 1, 50);
            Sell(stock, CropBook.saddle, 1, 240);
            Sell(stock, FarmRules.manure, 5, 50);
            Sell(stock, CropBook.hay, 10, 50);
            foreach (CropPlant plant in CropBook.all)
            {
                if (CropBook.GrowsIn(plant, FarmBuilder.MapOf(map), false)) Sell(stock, plant.seed, plant.tree || plant.seedPrice >= 20 ? 1 : 4, Mathf.CeilToInt(plant.seedPrice * 1.3f) * (plant.tree || plant.seedPrice >= 20 ? 1 : 4));
            }
        }

        static void WantFarm(List<ShopEntry> stock, List<ShopEntry> wanted)
        {
            foreach (string id in CropBook.all.Select(plant => plant.id).Concat(CropBook.products).Concat(CropBook.all.Select(plant => plant.seed)))
            {
                ItemDefinition item = Item(id);
                if (item == null || stock.Exists(entry => entry.item == item) || wanted.Exists(entry => entry.item == item)) continue;
                wanted.Add(new ShopEntry { item = item, amount = 1, price = item.price });
            }
        }

        static void WantFish(List<ShopEntry> stock, List<ShopEntry> wanted)
        {
            foreach (FishKind kind in FishBook.all)
            {
                ItemDefinition fish = Item(kind.id);
                if (fish == null || fish.id == TreasureSystem.itemId || stock.Exists(entry => entry.item == fish) || wanted.Exists(entry => entry.item == fish)) continue;
                wanted.Add(new ShopEntry { item = fish, amount = 1, price = fish.price });
            }
        }

        const float craftedResale = 0.5f;

        static void SaveShop(ShopCatalog shop, List<ShopEntry> stock)
        {
            SellHeadgear(shop.id, stock);
            List<ShopEntry> wanted = stock.FindAll(IsLegendaryGun);
            if (stock.Exists(entry => entry.item.weapon != null && entry.item.weapon.isGun)) WantAttachments(wanted);
            ItemDefinition drum = Item(FuelCan.largeId);
            if (drum != null && stock.Exists(entry => entry.item.id == FuelCan.smallId)) wanted.Add(new ShopEntry { item = drum, amount = 1, price = drum.price });
            if (shop.id == "shop_abismo") WantTreasures(wanted);
            WantFish(stock, wanted);
            WantFarm(stock, wanted);
            ItemDefinition obsidian = Item(VolcanoDeposit.itemId);
            if (obsidian != null) wanted.Add(new ShopEntry { item = obsidian, amount = 1, price = obsidian.price });
            shop.wanted = wanted.ToArray();
            shop.entries = stock.FindAll(entry => !IsLegendaryGun(entry)).ToArray();
            CapResale(shop);
            BuildKit.SaveAsset(shop, AssetPaths.shopsFolder + "/" + shop.id + ".asset");
        }

        static void CapResale(ShopCatalog shop)
        {
            foreach (ShopEntry entry in shop.entries.Concat(shop.wanted))
            {
                float cost = CraftingBuilder.MaterialCost(entry.item.id, id => UnitPrice(shop, id));
                entry.resaleCap = cost > 0f ? cost * craftedResale : 0f;
            }
        }

        static float UnitPrice(ShopCatalog shop, string itemId)
        {
            foreach (ShopEntry entry in shop.entries)
            {
                if (entry.item.id == itemId) return entry.unitPrice;
            }
            return 0f;
        }

        static Enemy NewEnemy(string name, float radius, float height)
        {
            GameObject root = BuildKit.NewObject(name, null, Layers.enemy);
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
            float capsule = Mathf.Max(height, radius * 2f + 0.02f);
            controller.radius = radius;
            controller.height = capsule;
            controller.center = new Vector3(0f, capsule * 0.5f, 0f);
            controller.stepOffset = Mathf.Min(0.45f, capsule * 0.4f);
            controller.slopeLimit = 50f;
            controller.skinWidth = Mathf.Clamp(radius * 0.1f, 0.02f, 0.08f);
            controller.minMoveDistance = 0f;
            Enemy enemy = root.AddComponent<Enemy>();
            enemy.radius = radius;
            enemy.height = height;
            EnemyAnimator animator = root.AddComponent<EnemyAnimator>();
            animator.flashMaterial = flash;
            animator.aimVfxPrefab = aimVfx;
            animator.poisonVfxPrefab = poisonVfx;
            animator.frostVfxPrefab = frostVfx;
            animator.vanishVfxPrefab = vanishVfx;
            animator.stepVfxPrefab = dustVfx;
            return enemy;
        }

        static readonly List<(MeshKit mesh, Vector3 pivot, int phase, bool arm, float sweep)> joints = new();

        static MeshKit Joint(Vector3 pivot, int phase, bool arm)
        {
            var mesh = new MeshKit { matrix = Matrix4x4.Translate(-pivot) };
            joints.Add((mesh, pivot, phase, arm, 0f));
            return mesh;
        }

        static void AddVisual(Enemy enemy, Mesh mesh, Mesh glowMesh)
        {
            GameObject visual = BuildKit.NewObject("Visual", enemy.transform, Layers.enemy);
            BuildKit.AddMesh(visual, mesh, lit);
            if (glowMesh != null)
            {
                GameObject shine = BuildKit.NewObject("Brilho", visual.transform, Layers.enemy);
                BuildKit.AddMesh(shine, glowMesh, glow, false);
            }
            if (eyeShine != null)
            {
                GameObject eyes = BuildKit.NewObject("Olhos", visual.transform, Layers.enemy);
                BuildKit.AddMesh(eyes, SaveMesh(eyeShine, mesh.name + "_OlhosNoite"), eyeMaterial, false);
                eyeShine = null;
            }
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.joints = new EnemyAnimator.Joint[joints.Count];
            for (int i = 0; i < joints.Count; i++)
            {
                var limb = joints[i];
                var bone = BuildKit.NewObject("Joint" + i, visual.transform, Layers.enemy);
                bone.transform.localPosition = limb.pivot;
                BuildKit.AddMesh(bone, SaveMesh(limb.mesh, mesh.name + "_Joint" + i), lit);
                animator.joints[i] = new EnemyAnimator.Joint { bone = bone.transform, pivot = limb.pivot, phase = limb.phase, arm = limb.arm, sweep = limb.sweep };
            }
            joints.Clear();
            AddLimbs(animator, visual.transform, mesh.name);
            animator.visual = visual.transform;
            animator.renderers = visual.GetComponentsInChildren<Renderer>(true);
        }

        internal static void AddHitBox(Enemy enemy, Vector3 center, Vector3 size)
        {
            BoxCollider box = HitboxObject(enemy).AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        internal static void AddHitCapsule(Enemy enemy, Vector3 center, float radius, float height, int direction)
        {
            CapsuleCollider capsule = HitboxObject(enemy).AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = height;
            capsule.direction = direction;
        }

        internal static void AddHead(Enemy enemy)
        {
            if (enemy.headRadius <= 0f) return;
            SphereCollider head = HitboxObject(enemy).AddComponent<SphereCollider>();
            head.center = enemy.headCenter;
            head.radius = enemy.headRadius * 0.96f;
            enemy.headHit = head;
        }

        static GameObject HitboxObject(Enemy enemy)
        {
            Transform existing = enemy.transform.Find("Hitbox");
            if (existing != null) return existing.gameObject;
            GameObject hitbox = BuildKit.NewObject("Hitbox", enemy.transform, Layers.enemy);
            Rigidbody body = hitbox.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            return hitbox;
        }

        static void AddBox(GameObject target, Vector3 center, Vector3 size)
        {
            BoxCollider box = target.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void Body(Enemy enemy, string id, string displayName, float health, float speed, float damage)
        {
            enemy.enemyId = id;
            enemy.displayName = displayName;
            enemy.maxHealth = health;
            enemy.moveSpeed = speed;
            enemy.damage = damage;
        }

        static void Melee(Enemy enemy, float range, float windup, float cooldown, float lunge, float knockback)
        {
            enemy.attackRange = range;
            enemy.attackWindup = windup;
            enemy.attackCooldown = cooldown;
            enemy.lungeSpeed = lunge;
            enemy.hitKnockback = knockback;
        }

        static void Reward(Enemy enemy, int coinMin, int coinMax, string mapId, params EnemyDrop[] drops)
        {
            enemy.coinMin = coinMin;
            enemy.coinMax = coinMax;
            enemy.lootTableId = "enemy_" + mapId;
            enemy.drops = drops ?? new EnemyDrop[0];
        }

        static EnemyDrop DropOf(string itemId, int min, int max, float chance)
        {
            return new EnemyDrop { itemId = itemId, min = min, max = max, chance = chance };
        }

        static EnemyAnimator Look(Enemy enemy, float hop, float stride, float squash, float vfxScale)
        {
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.hopHeight = hop;
            animator.strideLength = stride;
            animator.squash = squash;
            animator.vfxScale = vfxScale;
            return animator;
        }

        static void Sounds(EnemyAnimator animator, SfxId voice, float pitch, float interval, SfxId attack, SfxId death)
        {
            animator.voiceSound = voice;
            animator.aggroSound = voice;
            animator.voicePitch = pitch;
            animator.voiceInterval = interval;
            animator.attackSound = attack;
            animator.deathSound = death;
        }

        static void Effects(Enemy enemy, GameObject hit, GameObject death)
        {
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.hitVfxPrefab = hit;
            animator.deathVfxPrefab = death;
        }

        static EnemyGun[] Guns(params EnemyGun[] guns)
        {
            var result = new List<EnemyGun>();
            foreach (EnemyGun gun in guns)
            {
                if (gun != null && gun.item != null) result.Add(gun);
            }
            return result.ToArray();
        }

        static ItemDefinition[] Wardrobe(params ItemDefinition[] pieces)
        {
            var result = new List<ItemDefinition>();
            foreach (ItemDefinition piece in pieces)
            {
                if (piece != null) result.Add(piece);
            }
            return result.ToArray();
        }

        static ItemDefinition Costume(string baseId, string costumeId, Swatch tint)
        {
            ItemDefinition source = Item(baseId);
            if (source == null) return null;
            ItemDefinition costume = Object.Instantiate(source);
            costume.id = costumeId;
            costume.tint = Palette.ColorOf(tint);
            costume.price = 0;
            return BuildKit.SaveAsset(costume, outfitFolder + "/" + costumeId + ".asset");
        }

        static void SaveEnemy(Enemy enemy, string fileName)
        {
            AddHead(enemy);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            if (animator.visual != null && (animator.renderers == null || animator.renderers.Length == 0)) animator.renderers = animator.visual.GetComponentsInChildren<Renderer>(true);
            BuildKit.SavePrefab(enemy.gameObject, enemyFolder + "/" + fileName + ".prefab");
        }

        static void ScanItems()
        {
            items.Clear();
            missing.Clear();
            if (!AssetDatabase.IsValidFolder(AssetPaths.itemsFolder)) return;
            foreach (string guid in AssetDatabase.FindAssets("t:ItemDefinition", new[] { AssetPaths.itemsFolder }))
            {
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (item != null && !string.IsNullOrEmpty(item.id) && !items.ContainsKey(item.id)) items.Add(item.id, item);
            }
        }

        static ItemDefinition Item(string id)
        {
            if (items.TryGetValue(id, out ItemDefinition item)) return item;
            if (missing.Add(id)) Debug.LogWarning($"[Builder] Item \"{id}\" não encontrado em {AssetPaths.itemsFolder}; inimigos/lojas seguem sem ele.");
            return null;
        }

        static Mesh SaveMesh(MeshKit kit, string name) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static Mesh SaveNpcMesh(MeshKit kit, string name) => BuildKit.SaveMesh(kit, npcMeshFolder + "/" + name + ".asset");

        static void BuildSharedVfx()
        {
            Material flare = GlintMaterial();
            GameObject glint = BuildKit.NewObject("InimigoMira");
            ParticleSystem star = BuildKit.AddBurstParticles(glint, particle, 1, 0.45f, 0f, 1.1f);
            ConfigureGlint(star, 45f, flare);
            GameObject cross = BuildKit.NewObject("Cruz", glint.transform);
            ConfigureGlint(BuildKit.AddBurstParticles(cross, particle, 1, 0.45f, 0f, 0.7f), 0f, flare);
            aimVfx = SaveVfx(glint, 0.5f);

            poisonVfx = PuffVfx("InimigoVeneno", Swatch.Poison, Swatch.Goo, -0.25f, 0.9f);
            frostVfx = PuffVfx("InimigoGelo", Swatch.Frost, Swatch.Ice, 0.25f, 0.7f);

            GameObject vanish = BuildKit.NewObject("InimigoSumir");
            ParticleSystem cloud = BuildKit.AddBurstParticles(vanish, particle, 26, 0.9f, 3f, 0.5f);
            ConfigureBurst(cloud, Swatch.Smoke, Swatch.White, -0.2f, 80f, 0.4f);
            AddBits(vanish, Swatch.Magic, Swatch.GhostBlue, 8, 0.15f, 4f);
            vanishVfx = SaveVfx(vanish, 1f);

            GameObject dust = BuildKit.NewObject("InimigoPoeira");
            ParticleSystem dustSystem = BuildKit.AddBurstParticles(dust, particle, 12, 0.6f, 3f, 0.35f);
            ConfigureBurst(dustSystem, Swatch.Smoke, Swatch.Dirt, 0.4f, 82f, 0.5f);
            dustVfx = SaveVfx(dust, 0.7f);
        }

        static Material GlintMaterial()
        {
            Material flash = BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxFlash.mat");
            if (flash == null) return null;
            var material = new Material(flash) { name = "InimigoMira" };
            material.SetFloat("_Intensity", 6f);
            material.SetFloat("_Softness", 0.1f);
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/InimigoMira.mat");
        }

        static void ConfigureGlint(ParticleSystem system, float angle, Material flare)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(Swatch.Flash), (Color)Palette.ColorOf(Swatch.Gold));
            main.startRotation = angle * Mathf.Deg2Rad;
            main.gravityModifier = 0f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.radius = 0.001f;
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(0.25f, 1f), new Keyframe(1f, 0f)));
            if (flare != null) FxParticles.Restyle(system, new FxSpec { kind = FxKind.Glow, material = flare, fade = FxParticles.Alpha((0f, 0f), (0.15f, 1f), (0.7f, 1f), (1f, 0f)), maxSize = 0.3f });
        }

        static GameObject PuffVfx(string name, Swatch light, Swatch dark, float gravity, float lifetime)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem puff = BuildKit.AddBurstParticles(root, particle, 3, lifetime, 0.7f, 0.16f);
            ConfigureBurst(puff, light, dark, gravity, 40f, 0.1f);
            return SaveVfx(root, lifetime + 0.1f);
        }

        static GameObject HitVfx(string name, Swatch light, Swatch dark)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem system = BuildKit.AddBurstParticles(root, particle, 6, .24f, 2.3f, .052f);
            ConfigureBurst(system, light, dark, 1.2f, 58f, .05f, false);
            var shape = system.shape;
            shape.rotation = Vector3.zero;
            var main = system.main;
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI);
            system.GetComponent<ParticleSystemRenderer>().maxParticleSize = .03f;
            return SaveVfx(root, 0.5f);
        }

        static GameObject DeathVfx(string name, Swatch light, Swatch dark, int count, float size, float speed)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem body = BuildKit.AddBurstParticles(root, particle, count, 0.65f, speed, size);
            ConfigureBurst(body, light, dark, 1.5f, 70f, 0.25f);
            AddBits(root, Swatch.EyeWhite, Swatch.EyeWhite, 3, size * 0.75f, speed * 0.8f);
            return root;
        }

        static void AddBits(GameObject root, Swatch light, Swatch dark, int count, float size, float speed)
        {
            GameObject bits = BuildKit.NewObject("Bits" + light, root.transform);
            ParticleSystem system = BuildKit.AddBurstParticles(bits, particle, count, 0.7f, speed, size);
            ConfigureBurst(system, light, dark, 1.6f, 50f, 0.2f);
        }

        static GameObject SaveVfx(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + root.name + ".prefab");
        }

        static void ConfigureBurst(
            ParticleSystem system,
            Swatch light,
            Swatch dark,
            float gravity,
            float coneAngle,
            float coneRadius,
            bool dressed = true)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.gravityModifier = gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = coneAngle;
            shape.radius = coneRadius;
            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.8f), new Keyframe(1f, 0f)));
            if (dressed) BossPuffs.Dress(system, light, dark);
        }

        static void Eye(MeshKit kit, Vector3 center, Vector3 size, float side, float tilt)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, tilt);
            if (eyeShine == null) eyeShine = new MeshKit();
            eyeShine.Box(center, rotation, size, Swatch.EyeWhite);
            var pupilSize = new Vector3(size.x * 0.5f, size.y * 0.55f, size.z * 0.5f);
            var pupilOffset = new Vector3(-side * size.x * 0.12f, -size.y * 0.08f, size.z * 0.45f);
            kit.Box(center + rotation * pupilOffset, rotation, pupilSize, Swatch.EyeBlack);
            kit.Box(center + pupilOffset + new Vector3(-size.x*.08f, size.y*.12f, size.z*.26f), size*.14f, Swatch.White);
        }

        static void Leg(MeshKit kit, Vector3 hip, Vector3 knee, Vector3 foot, float thickness, Swatch swatch)
        {
            Limb(kit, hip, knee, thickness, swatch);
            Limb(kit, knee, foot, thickness * 0.9f, swatch);
        }

        static void Limb(MeshKit kit, Vector3 from, Vector3 to, float thickness, Swatch swatch)
        {
            Vector3 delta = to - from;
            kit.Box((from + to) * 0.5f, Quaternion.FromToRotation(Vector3.up, delta), new Vector3(thickness, delta.magnitude, thickness), swatch);
        }

        static void Cone(MeshKit kit, Vector3 basePosition, Vector3 direction, float radius, float length, Swatch swatch)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(basePosition, Quaternion.FromToRotation(Vector3.up, direction.normalized), Vector3.one);
            kit.Prism(Vector3.zero, radius, 0f, length, 5, swatch);
            kit.matrix = previous;
        }
    }
}
