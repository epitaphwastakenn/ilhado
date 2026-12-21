using System.Collections.Generic;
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
            BuildPolicial();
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
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.47f, 0f), new Vector3(0.58f, 0.46f, 0.58f), 1, 0.06f, 11, d => d.y > -0.2f ? Swatch.SlimeLight : Swatch.SlimeDark);
            Eye(kit, new Vector3(-0.18f, 0.56f, 0.52f), new Vector3(0.16f, 0.2f, 0.1f), -1f, 0f);
            Eye(kit, new Vector3(0.18f, 0.56f, 0.52f), new Vector3(0.16f, 0.2f, 0.1f), 1f, 0f);
            kit.Box(new Vector3(0f, 0.36f, 0.55f), new Vector3(0.14f, 0.045f, 0.06f), Swatch.EyeBlack);
            kit.Blob(new Vector3(-0.27f, 0.78f, 0.31f), new Vector3(0.09f, 0.05f, 0.06f), 0, 0f, 12, Swatch.White);
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 2; ridge++)
                    Cone(kit, new Vector3(flank * 0.14f, 0.81f, -0.08f - ridge * 0.116f), new Vector3(flank * .7f, 1, -.65f), 0.075f, 0.21f - ridge * 0.0315f, Swatch.LeafLight);
            Enemy enemy = NewEnemy("Gosma", 0.55f, 1f);
            AddVisual(enemy, SaveMesh(kit, "Gosma"), null);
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
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.3f, -0.06f), new Vector3(0.28f, 0.21f, 0.34f), 1, 0.06f, 21, d => d.y > 0.25f ? Swatch.FleaLight : Swatch.FleaDark);
            kit.Blob(new Vector3(0f, 0.36f, 0.27f), new Vector3(0.18f, 0.16f, 0.16f), 1, 0.05f, 22, d => d.y > 0f ? Swatch.FleaLight : Swatch.FleaDark);
            Eye(kit, new Vector3(-0.09f, 0.42f, 0.4f), new Vector3(0.13f, 0.15f, 0.07f), -1f, 0f);
            Eye(kit, new Vector3(0.09f, 0.42f, 0.4f), new Vector3(0.13f, 0.15f, 0.07f), 1f, 0f);
            kit.Box(new Vector3(0f, 0.3f, 0.41f), new Vector3(0.06f, 0.03f, 0.04f), Swatch.EyeBlack);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 3; i++)
                {
                    float z = 0.12f - i * 0.16f;
                    float splay = (1 - i) * 0.08f;
                    var hip = new Vector3(side * 0.18f, 0.28f, z);
                    var knee = new Vector3(side * 0.38f, 0.42f, z + splay);
                    var foot = new Vector3(side * 0.46f, 0f, z + splay * 2f);
                    {
                        var part = Joint(hip, side * (i % 2 == 0 ? 1 : -1), false);
                        Leg(part, hip, knee, foot, 0.045f, Swatch.FleaDark);
                    }
                }
                Limb(kit, new Vector3(side * 0.06f, 0.48f, 0.33f), new Vector3(side * 0.15f, 0.66f, 0.47f), 0.03f, Swatch.FleaDark);
            }
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 2; ridge++)
                    Cone(kit, new Vector3(flank * 0.2f, 0.44f, -0.12f - ridge * 0.093f), new Vector3(flank * .7f, 1, -.65f), 0.06f, 0.18f - ridge * 0.027f, Swatch.FleaLight);
            Enemy enemy = NewEnemy("Pulga", 0.35f, 0.72f);
            AddVisual(enemy, SaveMesh(kit, "Pulga"), null);
            Body(enemy, "pulga", "Pulga", 20f, 6.2f, 6f);
            Melee(enemy, 1.8f, 0.22f, 0.8f, 3.5f, 0.6f);
            Reward(enemy, 1, 3, "ilha");
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headFraction = 0.55f;
            enemy.headCenter = new Vector3(0f, 0.38f, 0.3f);
            enemy.headRadius = 0.26f;
            enemy.aggroRange = 30f;
            enemy.acceleration = 40f;
            enemy.turnSharpness = 16f;
            enemy.knockbackScale = 1.4f;
            enemy.jumpSpeed = 7f;
            EnemyAnimator animator = Look(enemy, 0.05f, 0.45f, 0.1f, 0.8f);
            Sounds(animator, SfxId.EnemyGrowl, 1.9f, 7f, SfxId.EnemyAttack, SfxId.Kill);
            Effects(enemy, HitVfx("PulgaAcerto", Swatch.FleaLight, Swatch.FleaDark), SaveVfx(DeathVfx("PulgaMorte", Swatch.FleaLight, Swatch.FleaDark, 14, 0.18f, 5f), 0.8f));
            SaveEnemy(enemy, "Pulga");
        }

        static void BuildBrutamonte()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                for (int row = 0; row < 2; row++)
                {
                    var foot = new Vector3(side * 0.55f, 0f, row == 0 ? 0.5f : -0.6f);
                    {
                        var part = Joint(foot + Vector3.up * .56f, side * (row == 0 ? 1 : -1), false);
                        part.Prism(foot, 0.24f, 0.2f, 0.6f, 6, Swatch.BruteDark);
                        part.Prism(foot, 0.27f, 0.25f, 0.1f, 6, Swatch.RockDark);
                    }
                }
            }
            kit.Blob(new Vector3(0f, 1.15f, -0.1f), new Vector3(0.95f, 0.8f, 1.1f), 1, 0.07f, 31, d => d.y > -0.25f ? Swatch.BruteLight : Swatch.BruteDark);
            kit.Blob(new Vector3(0f, 1.25f, 0.95f), new Vector3(0.55f, 0.5f, 0.45f), 1, 0.06f, 32, d => d.y > -0.3f ? Swatch.BruteLight : Swatch.BruteDark);
            kit.Box(new Vector3(0f, 1.05f, 1.35f), new Vector3(0.46f, 0.32f, 0.26f), Swatch.BruteDark);
            kit.Box(new Vector3(-0.1f, 1.08f, 1.485f), new Vector3(0.07f, 0.1f, 0.02f), Swatch.EyeBlack);
            kit.Box(new Vector3(0.1f, 1.08f, 1.485f), new Vector3(0.07f, 0.1f, 0.02f), Swatch.EyeBlack);
            for (int side = -1; side <= 1; side += 2)
            {
                Cone(kit, new Vector3(side * 0.22f, 0.98f, 1.38f), new Vector3(side * 0.35f, 1f, 0.45f), 0.07f, 0.42f, Swatch.RockLight);
                Cone(kit, new Vector3(side * 0.3f, 1.62f, 0.82f), new Vector3(side * 0.6f, 1f, 0.35f), 0.12f, 0.5f, Swatch.RockLight);
                Eye(kit, new Vector3(side * 0.22f, 1.42f, 1.32f), new Vector3(0.15f, 0.11f, 0.08f), side, 0f);
                kit.Box(new Vector3(side * 0.22f, 1.53f, 1.3f), Quaternion.Euler(0f, 0f, side * 20f), new Vector3(0.26f, 0.06f, 0.12f), Swatch.BruteDark);
            }
            kit.Blob(new Vector3(0f, 1.95f, -0.15f), new Vector3(0.32f, 0.3f, 0.32f), 0, 0.18f, 33, Swatch.RockMid);
            kit.Blob(new Vector3(0.32f, 1.85f, -0.65f), new Vector3(0.26f, 0.24f, 0.26f), 0, 0.18f, 34, Swatch.RockLight);
            kit.Blob(new Vector3(-0.3f, 1.88f, 0.3f), new Vector3(0.24f, 0.26f, 0.24f), 0, 0.18f, 35, Swatch.RockMid);
            kit.Blob(new Vector3(-0.2f, 1.75f, -0.95f), new Vector3(0.2f, 0.2f, 0.2f), 0, 0.18f, 36, Swatch.RockDark);
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 3; ridge++)
                    Cone(kit, new Vector3(flank * 0.54f, 1.68f, -0.3f - ridge * 0.264f), new Vector3(flank * .7f, 1, -.65f), 0.17f, 0.52f - ridge * 0.078f, Swatch.RockDark);
            Enemy enemy = NewEnemy("Brutamonte", 0.85f, 2.3f);
            AddVisual(enemy, SaveMesh(kit, "Brutamonte"), null);
            AddHitCapsule(enemy, new Vector3(0f, 1.15f, 0.2f), 0.85f, 2.9f, 2);
            Body(enemy, "brutamonte", "Brutamonte", 220f, 2.6f, 24f);
            Melee(enemy, 2.4f, 0.6f, 1.6f, 3f, 7f);
            Reward(enemy, 8, 14, "ilha", DropOf("carne_crua", 2, 3, 0.8f));
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.headFraction = 0.58f;
            enemy.headCenter = new Vector3(0f, 1.28f, 1.3f);
            enemy.headRadius = 0.6f;
            enemy.aggroRange = 24f;
            enemy.acceleration = 12f;
            enemy.turnSharpness = 4f;
            enemy.knockbackScale = 0.25f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 2.5f;
            EnemyAnimator animator = Look(enemy, 0.12f, 1.5f, 0.08f, 1.5f);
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
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.52f, 0f), new Vector3(0.64f, 0.5f, 0.64f), 1, 0.07f, 71, d => d.y > -0.15f ? Swatch.Ice : Swatch.IceDark);
            Eye(kit, new Vector3(-0.2f, 0.6f, 0.59f), new Vector3(0.17f, 0.2f, 0.1f), -1f, 0f);
            Eye(kit, new Vector3(0.2f, 0.6f, 0.59f), new Vector3(0.17f, 0.2f, 0.1f), 1f, 0f);
            kit.Box(new Vector3(-0.2f, 0.74f, 0.57f), Quaternion.Euler(0f, 0f, -18f), new Vector3(0.2f, 0.05f, 0.1f), Swatch.IceDark);
            kit.Box(new Vector3(0.2f, 0.74f, 0.57f), Quaternion.Euler(0f, 0f, 18f), new Vector3(0.2f, 0.05f, 0.1f), Swatch.IceDark);
            kit.Box(new Vector3(0f, 0.42f, 0.62f), new Vector3(0.16f, 0.05f, 0.06f), Swatch.EyeBlack);
            kit.Box(new Vector3(-0.04f, 0.385f, 0.63f), new Vector3(0.035f, 0.04f, 0.03f), Swatch.White);
            kit.Box(new Vector3(0.04f, 0.385f, 0.63f), new Vector3(0.035f, 0.04f, 0.03f), Swatch.White);
            var crystals = new MeshKit();
            Cone(crystals, new Vector3(0f, 0.92f, -0.05f), new Vector3(0f, 1f, -0.15f), 0.13f, 0.52f, Swatch.Crystal);
            Cone(crystals, new Vector3(0.28f, 0.86f, -0.1f), new Vector3(0.5f, 1f, -0.2f), 0.1f, 0.4f, Swatch.Crystal);
            Cone(crystals, new Vector3(-0.3f, 0.84f, -0.04f), new Vector3(-0.5f, 1f, 0f), 0.1f, 0.42f, Swatch.Frost);
            Cone(crystals, new Vector3(0.12f, 0.76f, -0.38f), new Vector3(0.2f, 0.8f, -0.6f), 0.09f, 0.34f, Swatch.Frost);
            Cone(crystals, new Vector3(-0.18f, 0.72f, -0.42f), new Vector3(-0.3f, 0.7f, -0.6f), 0.08f, 0.3f, Swatch.Crystal);
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 2; ridge++)
                    Cone(kit, new Vector3(flank * 0.24f, 0.87f, 0f - ridge * 0.121f), new Vector3(flank * .7f, 1, -.65f), 0.078f, 0.27f - ridge * 0.0405f, Swatch.IceDark);
            Enemy enemy = NewEnemy("GosmaGelo", 0.6f, 1.1f);
            AddVisual(enemy, SaveMesh(kit, "GosmaGelo"), SaveMesh(crystals, "GosmaGeloCristais"));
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
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.68f, -0.05f), new Vector3(0.27f, 0.26f, 0.6f), 1, 0.05f, 81, d => d.y > 0.45f ? Swatch.WolfDark : d.y < -0.45f ? Swatch.Snow : Swatch.WolfGray);
            kit.Blob(new Vector3(0f, 0.74f, 0.38f), new Vector3(0.29f, 0.3f, 0.25f), 1, 0.08f, 82, d => d.y < -0.25f || d.z > 0.6f ? Swatch.Snow : Swatch.WolfGray);
            kit.Blob(new Vector3(0f, 0.96f, 0.66f), new Vector3(0.2f, 0.19f, 0.22f), 1, 0.05f, 83, d => d.y > 0.5f ? Swatch.WolfDark : Swatch.WolfGray);
            kit.Box(new Vector3(0f, 0.9f, 0.9f), new Vector3(0.16f, 0.13f, 0.26f), Swatch.WolfGray);
            kit.Box(new Vector3(0f, 0.945f, 1.03f), new Vector3(0.08f, 0.06f, 0.05f), Swatch.EyeBlack);
            kit.Box(new Vector3(0f, 0.83f, 0.88f), new Vector3(0.13f, 0.05f, 0.2f), Swatch.WolfDark);
            kit.Box(new Vector3(0.03f, 0.805f, 0.97f), Quaternion.Euler(20f, 0f, 0f), new Vector3(0.05f, 0.02f, 0.07f), Swatch.Meat);
            for (int side = -1; side <= 1; side += 2)
            {
                Cone(kit, new Vector3(side * 0.1f, 1.08f, 0.6f), new Vector3(side * 0.3f, 1f, -0.15f), 0.07f, 0.2f, Swatch.WolfDark);
                kit.Box(new Vector3(side * 0.085f, 1.035f, 0.85f), Quaternion.Euler(0f, 0f, -side * 15f), new Vector3(0.09f, 0.025f, 0.04f), Swatch.WolfDark);
                {
                    var part = Joint(new Vector3(side * .15f, .62f, .36f), side, false);
                    Leg(part, new Vector3(side * 0.15f, 0.62f, 0.36f), new Vector3(side * 0.16f, 0.32f, 0.39f), new Vector3(side * 0.16f, 0.06f, 0.38f), 0.1f, Swatch.WolfGray);
                    part.Box(new Vector3(side * 0.16f, 0.035f, 0.42f), new Vector3(0.11f, 0.07f, 0.15f), Swatch.WolfDark);
                }
                {
                    var part = Joint(new Vector3(side * .15f, .62f, -.42f), -side, false);
                    Leg(part, new Vector3(side * 0.15f, 0.62f, -0.42f), new Vector3(side * 0.16f, 0.3f, -0.5f), new Vector3(side * 0.16f, 0.06f, -0.43f), 0.11f, Swatch.WolfGray);
                    part.Box(new Vector3(side * 0.16f, 0.035f, -0.39f), new Vector3(0.11f, 0.07f, 0.15f), Swatch.WolfDark);
                }


            }
            kit.matrix = Matrix4x4.TRS(new Vector3(0f, 0.72f, -0.82f), Quaternion.Euler(-28f, 0f, 0f), Vector3.one);
            kit.Blob(Vector3.zero, new Vector3(0.1f, 0.1f, 0.3f), 1, 0.08f, 84, d => d.z < -0.55f ? Swatch.Snow : Swatch.WolfGray);
            kit.matrix = Matrix4x4.identity;
            var eyes = new MeshKit();
            eyes.Box(new Vector3(-0.085f, 0.99f, 0.865f), new Vector3(0.07f, 0.04f, 0.03f), Swatch.Gold);
            eyes.Box(new Vector3(0.085f, 0.99f, 0.865f), new Vector3(0.07f, 0.04f, 0.03f), Swatch.Gold);
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 3; ridge++)
                    Cone(kit, new Vector3(flank * 0.18f, 0.86f, 0.32f - ridge * 0.15f), new Vector3(flank * .7f, 1, -.65f), 0.097f, 0.25f - ridge * 0.0375f, Swatch.SnowShadow);
            Enemy enemy = NewEnemy("Lobo", 0.4f, 1f);
            AddVisual(enemy, SaveMesh(kit, "Lobo"), SaveMesh(eyes, "LoboOlhos"));
            AddHitBox(enemy, new Vector3(0f, 0.72f, 0.15f), new Vector3(0.6f, 0.65f, 1.75f));
            Body(enemy, "lobo", "Lobo", 55f, 6.8f, 11f);
            Melee(enemy, 2.1f, 0.32f, 1f, 8f, 2.5f);
            Reward(enemy, 3, 5, "tundra", DropOf("carne_crua", 1, 2, 0.7f), DropOf("pano", 1, 1, 0.25f));
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headFraction = 0.75f;
            enemy.headCenter = new Vector3(0f, 0.95f, 0.75f);
            enemy.headRadius = 0.24f;
            enemy.aggroRange = 32f;
            enemy.leashRange = 60f;
            enemy.acceleration = 30f;
            enemy.turnSharpness = 12f;
            enemy.knockbackScale = 1.1f;
            enemy.jumpSpeed = 7f;
            EnemyAnimator animator = Look(enemy, 0.08f, 1.3f, 0.06f, 1f);
            Sounds(animator, SfxId.WolfHowl, 1f, 14f, SfxId.EnemyAttack, SfxId.Kill);
            animator.aggroSound = SfxId.EnemyGrowl;
            animator.windupGrowl = true;
            Effects(enemy, HitVfx("LoboAcerto", Swatch.WolfGray, Swatch.Blood), SaveVfx(DeathVfx("LoboMorte", Swatch.WolfGray, Swatch.Blood, 20, 0.22f, 6f), 0.9f));
            SaveEnemy(enemy, "Lobo");
        }

        static void BuildYetiJovem()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                {
                    var part = Joint(new Vector3(side * .32f, .59f, 0f), side, false);
                    part.Prism(new Vector3(side * 0.32f, 0f, 0f), 0.2f, 0.23f, 0.6f, 6, Swatch.YetiFur);
                    part.Box(new Vector3(side * 0.32f, 0.07f, 0.12f), new Vector3(0.3f, 0.14f, 0.44f), Swatch.YetiSkin);
                }
                {
                    var part = Joint(new Vector3(side * .7f, 1.6f, .05f), -side, true);
                    Limb(part, new Vector3(side * 0.7f, 1.6f, 0.05f), new Vector3(side * 0.88f, 1.12f, 0.18f), 0.3f, Swatch.YetiFur);
                    Limb(part, new Vector3(side * 0.88f, 1.12f, 0.18f), new Vector3(side * 0.86f, 0.68f, 0.32f), 0.28f, Swatch.YetiFur);
                    part.Blob(new Vector3(side * 0.86f, 0.56f, 0.36f), new Vector3(0.21f, 0.2f, 0.21f), 0, 0.1f, 90 + side, Swatch.YetiSkin);
                }
                Cone(kit, new Vector3(side * 0.55f, 1.85f, -0.1f), new Vector3(side * 0.4f, 1f, -0.4f), 0.12f, 0.24f, Swatch.YetiFur);
                Cone(kit, new Vector3(side * 0.2f, 2.22f, 0.24f), new Vector3(side * 0.5f, 1f, -0.3f), 0.07f, 0.22f, Swatch.Bone);
                kit.Box(new Vector3(side * 0.09f, 2f, 0.605f), new Vector3(0.075f, 0.075f, 0.04f), Swatch.EyeBlack);
                if (eyeShine == null) eyeShine = new MeshKit();
                eyeShine.Box(new Vector3(side * 0.1f, 2.02f, 0.627f), new Vector3(0.025f, 0.025f, 0.01f), Swatch.White);
                Cone(kit, new Vector3(side * 0.05f, 1.855f, 0.625f), Vector3.up, 0.025f, 0.07f, Swatch.White);
            }
            kit.Blob(new Vector3(0f, 1.22f, 0f), new Vector3(0.72f, 0.7f, 0.58f), 1, 0.08f, 91, Swatch.YetiFur);
            kit.Blob(new Vector3(0f, 1.08f, 0.3f), new Vector3(0.44f, 0.46f, 0.32f), 1, 0.05f, 92, Swatch.YetiSkin);
            kit.Blob(new Vector3(0f, 1.72f, -0.12f), new Vector3(0.6f, 0.3f, 0.45f), 1, 0.1f, 93, Swatch.YetiFur);
            kit.Blob(new Vector3(0f, 2f, 0.28f), new Vector3(0.34f, 0.32f, 0.3f), 1, 0.08f, 94, Swatch.YetiFur);
            kit.Blob(new Vector3(0f, 1.95f, 0.5f), new Vector3(0.24f, 0.2f, 0.12f), 1, 0.04f, 95, Swatch.YetiSkin);
            kit.Box(new Vector3(0f, 2.075f, 0.575f), new Vector3(0.34f, 0.06f, 0.08f), Swatch.YetiFur);
            kit.Box(new Vector3(0f, 1.87f, 0.61f), new Vector3(0.18f, 0.05f, 0.03f), Swatch.EyeBlack);
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 3; ridge++)
                    Cone(kit, new Vector3(flank * 0.57f, 1.72f, 0f - ridge * 0.217f), new Vector3(flank * .7f, 1, -.65f), 0.14f, 0.38f - ridge * 0.057f, Swatch.IceDark);
            Enemy enemy = NewEnemy("YetiJovem", 0.6f, 2.2f);
            AddVisual(enemy, SaveMesh(kit, "YetiJovem"), null);
            AddHitBox(enemy, new Vector3(0f, 1.15f, 0.12f), new Vector3(2f, 2.3f, 1.1f));
            Body(enemy, "yeti_jovem", "Yeti Jovem", 240f, 2.8f, 26f);
            Melee(enemy, 2.4f, 0.6f, 1.7f, 3f, 8f);
            Reward(enemy, 10, 15, "tundra", DropOf("carne_crua", 2, 2, 0.6f), DropOf("pano", 2, 4, 0.6f));
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.headFraction = 0.8f;
            enemy.headCenter = new Vector3(0f, 1.98f, 0.35f);
            enemy.headRadius = 0.38f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 12f;
            enemy.turnSharpness = 5f;
            enemy.knockbackScale = 0.3f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 2.5f;
            EnemyAnimator animator = Look(enemy, 0.14f, 1.4f, 0.08f, 1.5f);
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
            var kit = new MeshKit();
            System.Func<Vector3, Swatch> shell = d => d.y > -0.1f ? Swatch.ScorpionAmber : Swatch.ScorpionDark;
            kit.Blob(new Vector3(0f, 0.36f, 0.18f), new Vector3(0.34f, 0.17f, 0.36f), 1, 0.05f, 101, shell);
            kit.Blob(new Vector3(0f, 0.35f, -0.2f), new Vector3(0.3f, 0.16f, 0.24f), 1, 0.05f, 102, shell);
            kit.Blob(new Vector3(0f, 0.36f, -0.46f), new Vector3(0.25f, 0.15f, 0.2f), 1, 0.05f, 103, shell);
            Vector3[] tail = { new Vector3(0f, 0.45f, -0.66f), new Vector3(0f, 0.66f, -0.78f), new Vector3(0f, 0.9f, -0.78f), new Vector3(0f, 1.1f, -0.66f), new Vector3(0f, 1.2f, -0.46f) };
            for (int i = 0; i < tail.Length; i++)
            {
                float size = 0.12f - i * 0.009f;
                kit.Blob(tail[i], new Vector3(size, size, size * 1.15f), 0, 0.05f, 104 + i, i % 2 == 0 ? Swatch.ScorpionAmber : Swatch.ScorpionDark);
            }
            kit.Blob(new Vector3(0f, 1.17f, -0.3f), new Vector3(0.1f, 0.09f, 0.11f), 0, 0.05f, 110, Swatch.ScorpionAmber);
            Eye(kit, new Vector3(-0.1f, 0.5f, 0.46f), new Vector3(0.1f, 0.12f, 0.06f), -1f, 0f);
            Eye(kit, new Vector3(0.1f, 0.5f, 0.46f), new Vector3(0.1f, 0.12f, 0.06f), 1f, 0f);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.05f, 0.31f, 0.54f), Quaternion.Euler(0f, side * 20f, 0f), new Vector3(0.04f, 0.04f, 0.1f), Swatch.ScorpionDark);
                Limb(kit, new Vector3(side * 0.28f, 0.38f, 0.38f), new Vector3(side * 0.5f, 0.42f, 0.62f), 0.09f, Swatch.ScorpionDark);
                kit.Blob(new Vector3(side * 0.48f, 0.44f, 0.82f), new Vector3(0.14f, 0.1f, 0.19f), 0, 0.06f, 111 + side, Swatch.ScorpionAmber);
                Cone(kit, new Vector3(side * 0.42f, 0.45f, 0.96f), new Vector3(-side * 0.15f, 0f, 1f), 0.045f, 0.2f, Swatch.ScorpionDark);
                Cone(kit, new Vector3(side * 0.55f, 0.43f, 0.94f), new Vector3(side * 0.1f, 0f, 1f), 0.04f, 0.17f, Swatch.ScorpionDark);
                for (int i = 0; i < 4; i++)
                {
                    float z = 0.26f - i * 0.16f;
                    float splay = (z - 0.02f) * 0.6f;
                    {
                        var part = Joint(new Vector3(side * .28f, .36f, z), side * (i % 2 == 0 ? 1 : -1), false);
                        Leg(part, new Vector3(side * 0.28f, 0.36f, z), new Vector3(side * 0.56f, 0.52f, z + splay * 0.5f), new Vector3(side * 0.74f, 0f, z + splay), 0.055f, Swatch.ScorpionDark);
                    }
                }
            }
            var stinger = new MeshKit();
            Cone(stinger, new Vector3(0f, 1.13f, -0.22f), new Vector3(0f, -0.7f, 1f), 0.05f, 0.24f, Swatch.Poison);
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 3; ridge++)
                    Cone(kit, new Vector3(flank * 0.24f, 0.49f, 0.12f - ridge * 0.093f), new Vector3(flank * .7f, 1, -.65f), 0.06f, 0.18f - ridge * 0.027f, Swatch.Gold);
            Enemy enemy = NewEnemy("Escorpiao", 0.45f, 0.9f);
            AddVisual(enemy, SaveMesh(kit, "Escorpiao"), SaveMesh(stinger, "EscorpiaoFerrao"));
            AddHitBox(enemy, new Vector3(0f, 0.42f, 0.15f), new Vector3(1.2f, 0.55f, 1.5f));
            AddHitBox(enemy, new Vector3(0f, 0.85f, -0.6f), new Vector3(0.35f, 0.8f, 0.5f));
            Body(enemy, "escorpiao", "Escorpião", 70f, 4.4f, 10f);
            Melee(enemy, 1.9f, 0.4f, 1.1f, 4f, 1.2f);
            Reward(enemy, 3, 6, "deserto", DropOf("carne_crua", 1, 1, 0.3f));
            enemy.moveStyle = MoveStyle.Skitter;
            enemy.headFraction = 0.5f;
            enemy.headCenter = new Vector3(0f, 0.42f, 0.42f);
            enemy.headRadius = 0.26f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 30f;
            enemy.turnSharpness = 12f;
            enemy.knockbackScale = 0.8f;
            enemy.jumpSpeed = 6f;
            enemy.poisonDps = 4f;
            enemy.poisonSeconds = 4f;
            EnemyAnimator animator = Look(enemy, 0.04f, 0.7f, 0.06f, 1f);
            Sounds(animator, SfxId.EnemyGrowl, 1.6f, 9f, SfxId.Sting, SfxId.Kill);
            GameObject death = DeathVfx("EscorpiaoMorte", Swatch.ScorpionAmber, Swatch.ScorpionDark, 22, 0.2f, 6f);
            AddBits(death, Swatch.Poison, Swatch.Goo, 8, 0.16f, 5f);
            Effects(enemy, HitVfx("EscorpiaoAcerto", Swatch.ScorpionAmber, Swatch.Poison), SaveVfx(death, 0.9f));
            SaveEnemy(enemy, "Escorpiao");
        }

        static void BuildLagarto()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.26f, 0f), new Vector3(0.19f, 0.14f, 0.42f), 1, 0.05f, 121, d => d.y > 0.35f ? Swatch.SandstoneDark : d.y < -0.45f ? Swatch.Sand : Swatch.Sandstone);
            kit.Blob(new Vector3(0f, 0.3f, 0.48f), new Vector3(0.15f, 0.11f, 0.18f), 1, 0.04f, 122, d => d.y > 0.4f ? Swatch.SandstoneDark : Swatch.Sandstone);
            kit.Box(new Vector3(0f, 0.28f, 0.64f), new Vector3(0.13f, 0.08f, 0.12f), Swatch.Sandstone);
            kit.Box(new Vector3(0f, 0.25f, 0.665f), new Vector3(0.135f, 0.015f, 0.1f), Swatch.SandstoneDark);
            Cone(kit, new Vector3(0f, 0.25f, -0.36f), new Vector3(0f, -0.1f, -1f), 0.12f, 0.85f, Swatch.Sandstone);
            for (int i = 0; i < 4; i++)
            {
                float z = 0.32f - i * 0.18f;
                Cone(kit, new Vector3(0f, 0.37f, z), new Vector3(0f, 1f, -0.3f), 0.035f, 0.09f, Swatch.Clay);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                if (eyeShine == null) eyeShine = new MeshKit();
                eyeShine.Box(new Vector3(side * 0.13f, 0.36f, 0.52f), new Vector3(0.07f, 0.11f, 0.11f), Swatch.EyeWhite);
                kit.Box(new Vector3(side * 0.168f, 0.36f, 0.54f), new Vector3(0.01f, 0.065f, 0.06f), Swatch.EyeBlack);
                for (int row = 0; row < 2; row++)
                {
                    float z = row == 0 ? 0.22f : -0.24f;
                    {
                        var part = Joint(new Vector3(side * .15f, .24f, z), side * (row == 0 ? 1 : -1), false);
                        Leg(part, new Vector3(side * 0.15f, 0.24f, z), new Vector3(side * 0.33f, 0.24f, z + 0.04f), new Vector3(side * 0.38f, 0.02f, z + 0.1f), 0.065f, Swatch.Sandstone);
                        part.Box(new Vector3(side * 0.4f, 0.02f, z + 0.14f), new Vector3(0.1f, 0.03f, 0.12f), Swatch.SandstoneDark);
                    }
                }
            }
            for (int flank = -1; flank <= 1; flank += 2)
                for (int ridge = 0; ridge < 4; ridge++)
                    Cone(kit, new Vector3(flank * 0.065f, 0.39f, 0f - ridge * 0.081f), new Vector3(flank * .7f, 1, -.65f), 0.052f, 0.16f - ridge * 0.024f, Swatch.ClothOrange);
            Enemy enemy = NewEnemy("Lagarto", 0.3f, 0.62f);
            AddVisual(enemy, SaveMesh(kit, "Lagarto"), null);
            AddHitBox(enemy, new Vector3(0f, 0.27f, -0.05f), new Vector3(0.7f, 0.36f, 1.7f));
            Body(enemy, "lagarto", "Lagarto", 35f, 7f, 7f);
            Melee(enemy, 1.6f, 0.25f, 0.9f, 5f, 0.8f);
            Reward(enemy, 2, 4, "deserto", DropOf("carne_crua", 1, 1, 0.55f));
            enemy.moveStyle = MoveStyle.Slither;
            enemy.headFraction = 0.5f;
            enemy.headCenter = new Vector3(0f, 0.32f, 0.55f);
            enemy.headRadius = 0.17f;
            enemy.aggroRange = 28f;
            enemy.acceleration = 45f;
            enemy.turnSharpness = 18f;
            enemy.knockbackScale = 1.3f;
            enemy.jumpSpeed = 6.5f;
            enemy.dartCycle = 0.9f;
            EnemyAnimator animator = Look(enemy, 0.03f, 0.9f, 0.06f, 0.8f);
            Sounds(animator, SfxId.Spit, 1.5f, 8f, SfxId.EnemyAttack, SfxId.Kill);
            Effects(enemy, HitVfx("LagartoAcerto", Swatch.Sandstone, Swatch.Blood), SaveVfx(DeathVfx("LagartoMorte", Swatch.Sandstone, Swatch.SandstoneDark, 16, 0.18f, 5f), 0.8f));
            SaveEnemy(enemy, "Lagarto");
        }

        static void BuildMumia()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                {
                    var part = Joint(new Vector3(side * .13f, .92f, 0f), side, false);
                    part.Box(new Vector3(side * 0.14f, 0.05f, 0.05f), new Vector3(0.17f, 0.1f, 0.28f), Swatch.Bone);
                    Limb(part, new Vector3(side * 0.13f, 0.92f, 0f), new Vector3(side * 0.14f, 0.5f, 0.03f), 0.19f, Swatch.MummyCloth);
                    Limb(part, new Vector3(side * 0.14f, 0.5f, 0.03f), new Vector3(side * 0.14f, 0.08f, 0f), 0.17f, Swatch.MummyCloth);
                    part.Box(new Vector3(side * 0.14f, 0.3f, 0.015f), Quaternion.Euler(0f, 0f, side * 8f), new Vector3(0.2f, 0.05f, 0.2f), Swatch.Paper);
                    part.Box(new Vector3(side * 0.135f, 0.66f, 0.02f), Quaternion.Euler(0f, 0f, -side * 6f), new Vector3(0.21f, 0.05f, 0.21f), Swatch.Paper);
                }
                {
                    var part = Joint(new Vector3(side * .31f, 1.52f, .08f), -side, true);
                    Limb(part, new Vector3(side * 0.31f, 1.52f, 0.08f), new Vector3(side * 0.29f, 1.44f, 0.4f), 0.15f, Swatch.MummyCloth);
                    Limb(part, new Vector3(side * 0.29f, 1.44f, 0.4f), new Vector3(side * 0.27f, 1.4f, 0.66f), 0.13f, Swatch.MummyCloth);
                    part.Box(new Vector3(side * 0.29f, 1.44f, 0.4f), new Vector3(0.17f, 0.17f, 0.05f), Swatch.Paper);
                    part.Box(new Vector3(side * 0.27f, 1.39f, 0.74f), new Vector3(0.12f, 0.08f, 0.14f), Swatch.Bone);
                }
            }
            kit.Box(new Vector3(0f, 0.95f, 0f), new Vector3(0.42f, 0.2f, 0.26f), Swatch.MummyCloth);
            kit.Box(new Vector3(0f, 1.28f, 0.03f), Quaternion.Euler(10f, 0f, 0f), new Vector3(0.5f, 0.66f, 0.3f), Swatch.MummyCloth);
            for (int i = 0; i < 3; i++)
            {
                float y = 1.06f + i * 0.18f;
                kit.Box(new Vector3(0f, y, 0.04f + i * 0.03f), Quaternion.Euler(10f, 0f, i % 2 == 0 ? 5f : -5f), new Vector3(0.53f, 0.06f, 0.33f), Swatch.Paper);
            }
            kit.Box(new Vector3(0f, 1.76f, 0.1f), new Vector3(0.32f, 0.34f, 0.3f), Swatch.MummyCloth);
            kit.Box(new Vector3(0f, 1.68f, 0.1f), Quaternion.Euler(0f, 0f, -6f), new Vector3(0.34f, 0.05f, 0.32f), Swatch.Paper);
            kit.Box(new Vector3(0f, 1.88f, 0.1f), Quaternion.Euler(0f, 0f, 7f), new Vector3(0.34f, 0.05f, 0.32f), Swatch.Paper);
            kit.Box(new Vector3(0f, 1.79f, 0.255f), new Vector3(0.24f, 0.07f, 0.015f), Swatch.EyeBlack);
            kit.Box(new Vector3(0.2f, 0.78f, 0.13f), Quaternion.Euler(0f, 0f, 6f), new Vector3(0.06f, 0.32f, 0.015f), Swatch.Paper);
            kit.Box(new Vector3(-0.29f, 1.3f, 0.45f), new Vector3(0.05f, 0.22f, 0.015f), Swatch.Paper);
            var eyes = new MeshKit();
            eyes.Box(new Vector3(-0.065f, 1.79f, 0.265f), new Vector3(0.055f, 0.035f, 0.015f), Swatch.Gold);
            eyes.Box(new Vector3(0.065f, 1.79f, 0.265f), new Vector3(0.055f, 0.035f, 0.015f), Swatch.Gold);
            kit.Box(new Vector3(0, 1.35f, .17f), Quaternion.Euler(0,0,45), new Vector3(.18f,.18f,.065f), Swatch.Gold);
            kit.Box(new Vector3(0, 1.35f, .204f), Quaternion.Euler(0,0,45), new Vector3(.11f,.11f,.04f), Swatch.LichPurple);
            Enemy enemy = NewEnemy("Mumia", 0.34f, 1.85f);
            AddVisual(enemy, SaveMesh(kit, "Mumia"), SaveMesh(eyes, "MumiaOlhos"));
            AddHitBox(enemy, new Vector3(0f, 1.42f, 0.42f), new Vector3(0.75f, 0.3f, 0.7f));
            Body(enemy, "mumia", "Múmia", 180f, 2.2f, 22f);
            Melee(enemy, 1.9f, 0.55f, 1.5f, 2f, 4f);
            Reward(enemy, 8, 12, "deserto", DropOf("pano", 2, 4, 0.7f), DropOf("bandagem", 1, 1, 0.2f));
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.headFraction = 0.85f;
            enemy.headCenter = new Vector3(0f, 1.76f, 0.1f);
            enemy.headRadius = 0.21f;
            enemy.aggroRange = 24f;
            enemy.acceleration = 10f;
            enemy.turnSharpness = 5f;
            enemy.knockbackScale = 0.4f;
            enemy.jumpSpeed = 0f;
            enemy.structureDamageMultiplier = 2f;
            EnemyAnimator animator = Look(enemy, 0.05f, 0.8f, 0.04f, 1.1f);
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
            animator.outfit = Wardrobe(Costume("camiseta", "traje_pirata_camisa", Swatch.ClothWhite), Costume("bermuda", "traje_pirata_bermuda", Swatch.ClothNavy), Costume("bandana", "traje_pirata_bandana", Swatch.ClothRed));
            animator.optionalOutfit = Wardrobe(Costume("chapeu_cowboy", "traje_pirata_chapeu", Swatch.ClothBlack));
            animator.optionalChance = 0.55f;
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
            animator.outfit = Wardrobe(Costume("jaqueta", "traje_cacador_parca", Swatch.ClothOlive), Costume("calca_cargo", "traje_cacador_calca", Swatch.ClothKhaki), Costume("ushanka", "traje_cacador_ushanka", Swatch.ClothBrown));
            animator.optionalOutfit = Wardrobe(Costume("mochila_pequena", "traje_cacador_mochila", Swatch.Leather));
            animator.optionalChance = 0.5f;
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
            animator.outfit = Wardrobe(Costume("chapeu_cowboy", "traje_bandido_chapeu", Swatch.Leather), Costume("bandana", "traje_bandido_bandana", Swatch.ClothBlack), Costume("jaqueta", "traje_bandido_casaco", Swatch.ClothKhaki), Costume("calca_jeans", "traje_bandido_calca", Swatch.Denim));
            animator.optionalOutfit = Wardrobe(Costume("oculos_sol", "traje_bandido_oculos", Swatch.ClothBlack));
            animator.optionalChance = 0.3f;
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
                int gearKind = name == "Pirata" ? 0 : name == "Cacador" ? 1 : name == "Policial" ? 3 : 2;
                PlayerCharacterBuilder.AddGear(animator.model, name + "Gear", gearKind, lit);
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

        static void BuildShops()
        {
            ShopCatalog ilha = NewShop("shop_ilha", "Zé", "Peixe fresco, bala barata e conversa fiada! Chega mais.");
            ilha.traderProfile = new CharacterProfile { skinTone = 3, hairStyle = 1, hairColor = 0, eyeColor = 0, beard = 1, face = 1, [Trait.Body] = 4, [Trait.Nose] = 1, [Trait.Blush] = 3, [Trait.BodyHair] = 3, [Trait.Necklace] = 4, [Trait.WristLeft] = 3 };
            ilha.traderOutfit = Wardrobe(Item("bone"), Item("camiseta"), Item("bermuda"), Item("oculos_sol"));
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
            Supplies(ilhaStock);
            RareAmmo(ilhaStock);
            Special(ilhaStock);
            Sell(ilhaStock, AirstrikeSystem.itemId, 1, 3500);
            SaveShop(ilha, ilhaStock);

            ShopCatalog tundra = NewShop("shop_tundra", "Nina", "Esquenta as mãos aí! Munição, comida quente e ferramenta boa.");
            tundra.traderProfile = new CharacterProfile { skinTone = 0, hairStyle = 4, hairColor = 4, eyeColor = 2, beard = 0, face = 1, [Trait.Body] = 6, [Trait.Height] = 2, [Trait.Eyes] = 7, [Trait.Freckles] = 2, [Trait.Blush] = 2, [Trait.Lips] = 1 };
            tundra.traderOutfit = Wardrobe(Item("ushanka"), Item("jaqueta"), Item("calca_cargo"));
            tundra.traderHeldItem = Item("machado");
            var tundraStock = new List<ShopEntry>();
            Sell(tundraStock, "carabina_sks", 1, 1800);
            Mods(tundraStock, "mod_pulo_duplo", "mod_ricochete", "mod_coracao", "mod_mira_firme", "mod_estomago");
            Sell(tundraStock, "municao_308", 10, 20);
            Sell(tundraStock, "municao_762", 10, 18);
            Sell(tundraStock, "municao_44", 10, 14);
            Sell(tundraStock, "municao_9mm", 10, 10);
            Sell(tundraStock, "virote", 10, 12);
            Basics(tundraStock);
            Sell(tundraStock, "cantil", 1, 25);
            Sell(tundraStock, "carne_assada", 1, 15);
            Supplies(tundraStock);
            RareAmmo(tundraStock);
            Special(tundraStock);
            Sell(tundraStock, AirstrikeSystem.itemId, 1, 3500);
            SaveShop(tundra, tundraStock);

            ShopCatalog deserto = NewShop("shop_deserto", "Omar", "Bem-vindo ao bazar, amigo! Aqui tudo tem preço.");
            deserto.traderProfile = new CharacterProfile { skinTone = 4, hairStyle = 0, hairColor = 0, eyeColor = 0, beard = 2, face = 0, [Trait.Body] = 5, [Trait.Height] = 3, [Trait.Nose] = 4, [Trait.Brows] = 3, [Trait.Mark] = 2, [Trait.Earrings] = 4, [Trait.WristRight] = 8, [Trait.Ring] = 2 };
            deserto.traderOutfit = Wardrobe(Item("oculos_sol"), Costume("camiseta", "traje_omar_camisa", Swatch.ClothOrange), Item("calca_cargo"));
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
            Supplies(desertoStock);
            RareAmmo(desertoStock);
            Special(desertoStock);
            Sell(desertoStock, AirstrikeSystem.itemId, 1, 3500);
            SaveShop(deserto, desertoStock);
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

        static void SaveShop(ShopCatalog shop, List<ShopEntry> stock)
        {
            shop.entries = stock.ToArray();
            BuildKit.SaveAsset(shop, AssetPaths.shopsFolder + "/" + shop.id + ".asset");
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

        static void AddHitBox(Enemy enemy, Vector3 center, Vector3 size)
        {
            BoxCollider box = HitboxObject(enemy).AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void AddHitCapsule(Enemy enemy, Vector3 center, float radius, float height, int direction)
        {
            CapsuleCollider capsule = HitboxObject(enemy).AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = height;
            capsule.direction = direction;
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
            GameObject glint = BuildKit.NewObject("InimigoMira");
            ParticleSystem star = BuildKit.AddBurstParticles(glint, particle, 1, 0.45f, 0f, 0.55f);
            ConfigureGlint(star, 45f);
            GameObject cross = BuildKit.NewObject("Cruz", glint.transform);
            ConfigureGlint(BuildKit.AddBurstParticles(cross, particle, 1, 0.45f, 0f, 0.36f), 0f);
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

        static void ConfigureGlint(ParticleSystem system, float angle)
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
            ConfigureBurst(system, light, dark, 1.2f, 58f, .05f);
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
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return BuildKit.SavePrefab(root, vfxFolder + "/" + root.name + ".prefab");
        }

        static void ConfigureBurst(ParticleSystem system, Swatch light, Swatch dark, float gravity, float coneAngle, float coneRadius)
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
