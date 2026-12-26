using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string cavernMap = "abismo";

        static Material livingCrystal;

        public static void RunCaverna()
        {
            joints.Clear();
            limbs.Clear();
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            eyeMaterial = BuildKit.Load<Material>(AssetPaths.eyeMaterial);
            eyeShine = null;
            flash = BuildKit.Load<Material>(AssetPaths.flashMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            foreach (string folder in new[] { meshFolder, vfxFolder, enemyFolder, outfitFolder }) BuildKit.EnsureFolder(folder);
            ScanItems();
            BuildSharedVfx();
            BuildCaverna();
            AssetDatabase.SaveAssets();
        }

        static void BuildCaverna()
        {
            BuildKit.EnsureFolder(beastMeshes);
            BuildKit.EnsureFolder(motionFolder);
            livingCrystal = LivingCrystal();
            foreach (System.Action build in new System.Action[] { BuildCristalino, BuildAranhaGeodo, BuildMorcegoLume, BuildCogumelao, BuildFungoCurandeiro, BuildEscavador })
            {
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

        static Beast CaveBeast(Enemy enemy, string file)
        {
            Beast beast = AddBeast(enemy, file);
            foreach (KeyValuePair<string, Renderer> skin in beast.skins) if (skin.Key.StartsWith("Cristal")) skin.Value.sharedMaterial = livingCrystal;
            return beast;
        }

        static void Wide(Beast beast, Vector3 center, Vector3 size)
        {
            foreach (Renderer skin in beast.skins.Values) ((SkinnedMeshRenderer)skin).localBounds = new Bounds(center, size);
        }

        static void BuildCristalino()
        {
            Enemy enemy = NewEnemy("Cristalino", 0.6f, 1.25f);
            Beast beast = CaveBeast(enemy, "cristalino");
            Wide(beast, new Vector3(0f, 0.7f, 0f), new Vector3(3.2f, 2.6f, 3.6f));
            Body(enemy, "cristalino", "Cristalino", 165f, 3.7f, 18f);
            Melee(enemy, 2.2f, 0.6f, 1.6f, 1.5f, 2f);
            Reward(enemy, 9, 17, cavernMap, DropOf("pedra", 5, 10, 0.8f), DropOf("metal", 2, 5, 0.45f), DropOf("polvora", 1, 3, 0.25f));
            enemy.aggroRange = 24f;
            enemy.leashRange = 55f;
            enemy.acceleration = 18f;
            enemy.turnSharpness = 5.5f;
            enemy.knockbackScale = 0.12f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 5f;
            enemy.structureDamageMultiplier = 2f;
            enemy.headFraction = 9f;
            enemy.headCenter = new Vector3(0f, 0.9f, 0.01f);
            enemy.headRadius = 0.27f;
            EnemyAnimator look = Look(enemy, 0f, 1f, 0f, 1.1f);
            Sounds(look, SfxId.CrystalCrawl, 0.85f, 7f, SfxId.CrystalCrawl, SfxId.CrystalBreak);
            look.deathShake = 0.12f;
            GameObject death = BuildKit.NewObject("CristalinoMorte");
            Splinters(death.transform, "Lascas", 26, 6.5f, 0.2f, geodeRose, geodeViolet, 1.4f, 0.4f);
            Splinters(death.transform, "Pedras", 14, 4.5f, 0.22f, Hue(Swatch.CavernRockLight), Hue(Swatch.CavernRockDark), 1.5f, 0.4f, true);
            Glints(death.transform, "Brilhos", 34, 5.5f, 0.14f, Color.white, geodeRose, 0.3f, 0.4f, false, 1.2f);
            Mist(death.transform, "Poeira", 8, 2f, new Vector2(0.5f, 0.9f), cavernDust, 0.5f, 0.4f, 0f, new Vector2(0.8f, 1.5f));
            Flare(death.transform, geodeRose, 3.4f, 0.3f);
            GameObject hit = BuildKit.NewObject("CristalinoAcerto");
            Splinters(hit.transform, "Pedrinhas", 5, 2.6f, 0.07f, Hue(Swatch.CavernRockLight), Hue(Swatch.CavernRock), 1.4f, 0.03f, true);
            Effects(enemy, SaveVfx(hit, 0.8f), SaveVfx(death, 1.4f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.4f;
            body.runSpeed = 3.7f;
            body.slopeFollow = 0.9f;
            body.stiffness = 70f;
            body.flinch = new Vector3(3f, 5f, 4f);
            Steps(body, SfxId.CrystalCrawl, 0.32f, 1.2f, 0f, new[] { 0f, 0.5f }, new[] { 0f, 0.5f });
            body.sways = new[] { beast.Sway("cabeca", 5f, 6f, 5f, 1f, 1.1f), beast.Sway("abdo2", -5f, 7f, 0f, 1f, 0.9f), beast.Sway("cauda", -9f, 12f, 0f, 2f, 1.2f), beast.Sway("mandibulaE", 6f, 5f, 0f, 2f, 2.3f), beast.Sway("mandibulaD", 6f, 5f, 0f, 2f, 2.7f) };
            body.gazes = new[] { beast.Gaze("torax", 0.2f), beast.Gaze("cabeca", 0.4f) };
            body.gazeLimit = new Vector2(48f, 14f);
            body.glows = new[] { beast.skins["BrilhoNucleo"], beast.skins["BrilhoVeias"] };
            AddHitBox(enemy, new Vector3(0f, 0.6f, -0.05f), new Vector3(1.12f, 0.46f, 1.5f));
            AddHitBox(enemy, new Vector3(0f, 0.6f, 0.72f), new Vector3(0.94f, 0.42f, 0.5f));
            AddHitBox(enemy, new Vector3(-0.86f, 0.42f, 0f), new Vector3(0.22f, 0.8f, 1.2f));
            AddHitBox(enemy, new Vector3(0.86f, 0.42f, 0f), new Vector3(0.22f, 0.8f, 1.2f));
            var crawler = Behave<EnemyBehaviourGeodeCrawler>(enemy);
            crawler.crystals = beast.skins["Cristal"];
            Vector3[] roots = { new Vector3(0f, 0.78f, 0.62f), new Vector3(-0.36f, 0.86f, 0.26f), new Vector3(0.36f, 0.86f, 0.26f), new Vector3(-0.42f, 0.86f, -0.06f), new Vector3(0.42f, 0.86f, -0.06f), new Vector3(-0.27f, 0.76f, -0.46f), new Vector3(0.27f, 0.76f, -0.46f), new Vector3(0f, 0.6f, -0.8f) };
            Vector3[] ways = { new Vector3(0f, 0.62f, 0.8f), new Vector3(-0.72f, 0.8f, 0.52f), new Vector3(0.72f, 0.8f, 0.52f), new Vector3(-0.95f, 0.78f, -0.02f), new Vector3(0.95f, 0.78f, -0.02f), new Vector3(-0.66f, 0.8f, -0.6f), new Vector3(0.66f, 0.8f, -0.6f), new Vector3(0f, 0.55f, -0.9f) };
            crawler.shardTurns = new[] { 0f, -45f, 45f, -90f, 90f, -135f, 135f, 180f };
            crawler.shards = new Transform[roots.Length];
            crawler.shardHits = new BoxCollider[roots.Length];
            GameObject holder = HitboxObject(enemy);
            for (int i = 0; i < roots.Length; i++)
            {
                crawler.shards[i] = beast.Bone("caco" + i);
                BoxCollider box = holder.AddComponent<BoxCollider>();
                box.center = roots[i] + ways[i].normalized * 0.27f;
                box.size = new Vector3(0.36f, 0.42f, 0.36f);
                crawler.shardHits[i] = box;
            }
            crawler.dartPrefab = ShardDart();
            GameObject shatter = BuildKit.NewObject("CristalinoQuebra");
            Splinters(shatter.transform, "Lascas", 13, 5f, 0.24f, geodeRose, geodeViolet, 1.5f, 0.12f);
            Splinters(shatter.transform, "Cacos", 6, 3.6f, 0.36f, Color.Lerp(geodeRose, Color.white, 0.5f), geodeRose, 1.6f, 0.1f);
            Glints(shatter.transform, "Brilhos", 16, 5f, 0.11f, Color.white, geodeRose, 0.6f, 0.1f, true, 0.6f);
            Flare(shatter.transform, geodeRose, 1.3f, 0.18f);
            crawler.breakVfx = SaveVfx(shatter, 1.5f);
            GameObject chip = BuildKit.NewObject("CristalinoLasca");
            Splinters(chip.transform, "Lascas", 3, 3.6f, 0.09f, geodeRose, geodeViolet, 1.4f, 0.02f);
            Glints(chip.transform, "Brilhos", 6, 4.4f, 0.06f, Color.white, geodeRose, 0.8f, 0.02f, true, 0.3f);
            crawler.chipVfx = SaveVfx(chip, 0.8f);
            GameObject crash = BuildKit.NewObject("CristalinoBatida");
            Splinters(crash.transform, "Pedras", 16, 6f, 0.24f, Hue(Swatch.CavernRockLight), Hue(Swatch.CavernRockDark), 1.3f, 0.25f, true);
            Splinters(crash.transform, "Lascas", 14, 7f, 0.16f, geodeRose, geodeViolet, 1.4f, 0.2f);
            Mist(crash.transform, "Poeira", 10, 3.4f, new Vector2(0.5f, 1f), cavernDust, 0.7f, 0.3f, 0f, new Vector2(0.7f, 1.4f));
            Flare(crash.transform, geodeRose, 2.4f);
            crawler.crashVfx = SaveVfx(crash, 1.5f);
            GameObject flare = BuildKit.NewObject("CristalinoDescarga");
            Glints(flare.transform, "Brilhos", 30, 10f, 0.13f, Color.white, geodeRose, 0.2f, 0.4f, true, 0.45f);
            Flare(flare.transform, geodeRose, 3.2f, 0.24f);
            DustRing(flare.transform, Color.Lerp(cavernDust, geodeRose, 0.35f), 18, 7f);
            crawler.flareVfx = SaveVfx(flare, 1.2f);
            crawler.grind = Glints(enemy.transform, "Raspa", 0, 4.6f, 0.075f, Color.white, geodeRose, 1f, 0.4f, true, 0.45f);
            crawler.grind.transform.localPosition = new Vector3(0f, 0.1f, 0f);
            Silent(crawler.grind, 60f, 60);
            SaveEnemy(enemy, "Cristalino");
        }

        static void BuildAranhaGeodo()
        {
            Enemy enemy = NewEnemy("AranhaGeodo", 0.5f, 1.2f);
            Beast beast = CaveBeast(enemy, "aranha_geodo");
            Wide(beast, new Vector3(0f, 0.7f, 0f), new Vector3(4.4f, 3.6f, 4.4f));
            Body(enemy, "aranha_geodo", "Aranha-Geodo", 120f, 4.8f, 14f);
            Melee(enemy, 2f, 0.5f, 1.4f, 2f, 1.5f);
            Reward(enemy, 7, 13, cavernMap, DropOf("corda", 1, 3, 0.55f), DropOf("pano", 2, 4, 0.45f), DropOf("pedra", 3, 6, 0.4f));
            enemy.aggroRange = 27f;
            enemy.leashRange = 60f;
            enemy.acceleration = 28f;
            enemy.turnSharpness = 9f;
            enemy.knockbackScale = 0.5f;
            enemy.jumpSpeed = 6f;
            enemy.corpseTime = 5f;
            enemy.headFraction = 9f;
            enemy.headCenter = new Vector3(0f, 0.64f, 0.4f);
            enemy.headRadius = 0.23f;
            EnemyAnimator look = Look(enemy, 0f, 1f, 0f, 1f);
            Sounds(look, SfxId.SpiderHiss, 1f, 8f, SfxId.SpiderHiss, SfxId.CrystalBreak);
            GameObject death = BuildKit.NewObject("AranhaGeodoMorte");
            Splinters(death.transform, "Lascas", 18, 5f, 0.17f, geodeRose, geodeViolet, 1.4f, 0.3f);
            Splinters(death.transform, "Pedras", 12, 4f, 0.18f, Hue(Swatch.CavernRockLight), Hue(Swatch.CastleRoofDark), 1.5f, 0.3f, true);
            Glints(death.transform, "Brilhos", 24, 4.5f, 0.12f, geodeRose, geodeViolet, 0.3f, 0.3f, false, 1.1f);
            GameObject hit = BuildKit.NewObject("AranhaGeodoAcerto");
            Splinters(hit.transform, "Lascas", 5, 2.8f, 0.07f, Hue(Swatch.CastleRoof), geodeViolet, 1.4f, 0.03f);
            Effects(enemy, SaveVfx(hit, 0.8f), SaveVfx(death, 1.4f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.3f;
            body.runSpeed = 4.8f;
            body.slopeFollow = 0.92f;
            body.flinch = new Vector3(5f, 7f, 6f);
            Steps(body, SfxId.CrystalCrawl, 0.2f, 1.7f, 0f, new[] { 0f, 0.25f, 0.5f, 0.75f }, new[] { 0f, 0.5f });
            body.sways = new[] { beast.Sway("abdomen", -10f, 9f, 0f, 1.5f, 1.1f), beast.Sway("fiandeira", -14f, 12f, 0f, 4f, 2.1f), beast.Sway("palpoE", 8f, 6f, 0f, 3f, 2.7f), beast.Sway("palpoD", 8f, 6f, 0f, 3f, 3.1f) };
            body.gazes = new[] { beast.Gaze("corpo", 0f) };
            body.glows = new[] { beast.skins["BrilhoOlhos"], beast.skins["BrilhoVentre"] };
            AddHitBox(enemy, new Vector3(0f, 0.6f, 0.14f), new Vector3(0.5f, 0.38f, 0.64f));
            AddHitBox(enemy, new Vector3(0f, 0.78f, -0.6f), new Vector3(0.86f, 0.86f, 1.02f));
            AddHitBox(enemy, new Vector3(0f, 0.78f, 0.1f), new Vector3(1.5f, 0.4f, 1.5f));
            var spider = Behave<EnemyBehaviourGeodeSpider>(enemy);
            spider.spinneret = beast.Bone("fiandeira");
            var bulb = new MeshKit();
            bulb.Blob(Vector3.zero, Vector3.one * 0.2f, 2, 0.05f, 9, d => d.y > 0.1f ? Swatch.LumeWhite : Swatch.GeodePink);
            GameObject swell = BuildKit.NewObject("Novelo", spider.spinneret, Layers.enemy);
            swell.transform.localPosition = new Vector3(0f, 0f, -0.2f);
            BuildKit.AddMesh(swell, SaveMesh(bulb, "AranhaNovelo"), glow, false);
            spider.globSwell = swell.transform;
            var ball = new MeshKit();
            ball.Blob(Vector3.zero, Vector3.one * 0.17f, 2, 0.12f, 12, d => d.y > 0.1f ? Swatch.LumeWhite : Swatch.GeodePink);
            for (int i = 0; i < 6; i++) ball.Box(Vector3.zero, Quaternion.Euler(i * 61f, i * 37f, i * 23f), new Vector3(0.4f, 0.016f, 0.016f), Swatch.LumeWhite);
            GameObject splat = BuildKit.NewObject("TeiaEstala");
            Glints(splat.transform, "Fios", 26, 6f, 0.1f, Color.white, new Color(0.8f, 0.7f, 1f), 0.9f, 0.2f, true, 0.5f);
            Mist(splat.transform, "Po", 7, 2.4f, new Vector2(0.35f, 0.6f), new Color(0.86f, 0.88f, 1f), 0.4f, 0.3f, 0f, new Vector2(0.5f, 0.9f));
            spider.globPrefab = LobPrefab("TeiaBola", ball, true, Swatch.LumeWhite, Swatch.GeodePink, SaveVfx(splat, 1f), SfxId.SpiderWeb, 0.75f);
            spider.webPrefab = WebPrefab();
            GameObject land = BuildKit.NewObject("AranhaPousa");
            Splinters(land.transform, "Pedras", 8, 3.4f, 0.12f, Hue(Swatch.CavernRockLight), Hue(Swatch.CavernRockDark), 1.4f, 0.3f, true);
            DustRing(land.transform, cavernDust, 14, 5f);
            spider.landVfx = SaveVfx(land, 1.2f);
            SaveEnemy(enemy, "AranhaGeodo");
        }

        static void BuildMorcegoLume()
        {
            Enemy enemy = NewEnemy("MorcegoLume", 0.32f, 0.9f);
            Beast beast = CaveBeast(enemy, "morcego_lume");
            Wide(beast, new Vector3(0f, 0.5f, 0f), new Vector3(3.2f, 2.8f, 3.2f));
            Body(enemy, "morcego_lume", "Morcego-Lume", 48f, 6.4f, 8f);
            Melee(enemy, 1.4f, 0.4f, 1f, 0f, 1f);
            Reward(enemy, 3, 6, cavernMap, DropOf("carne_crua", 1, 1, 0.35f), DropOf("pano", 1, 2, 0.25f));
            enemy.aggroRange = 26f;
            enemy.leashRange = 60f;
            enemy.turnSharpness = 8f;
            enemy.knockbackScale = 0f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 3.5f;
            enemy.headFraction = 9f;
            enemy.headCenter = new Vector3(0f, 0.55f, 0.27f);
            enemy.headRadius = 0.16f;
            EnemyAnimator look = Look(enemy, 0f, 1f, 0f, 0.8f);
            Sounds(look, SfxId.BatScreech, 1.25f, 8f, SfxId.BatScreech, SfxId.BatScreech);
            look.voicePitch = 1.25f;
            GameObject death = BuildKit.NewObject("MorcegoLumeMorte");
            Glints(death.transform, "Lume", 26, 4f, 0.12f, lumeCyan, lumeDeep, 0.25f, 0.2f, false, 1.2f);
            Mist(death.transform, "Pelo", 5, 1.6f, new Vector2(0.25f, 0.5f), Hue(Swatch.CastleRoof), 0.55f, 0.15f, 0f, new Vector2(0.5f, 1f));
            Flare(death.transform, lumeCyan, 1.8f);
            Effects(enemy, HitVfx("MorcegoLumeAcerto", Swatch.LumeCyan, Swatch.VeilDeep), SaveVfx(death, 1.2f));
            BeastBody body = beast.body;
            body.idleClip = "pairar";
            body.walkClip = "voar";
            body.runClip = "voar";
            body.walkSpeed = 3f;
            body.runSpeed = 7f;
            body.slopeFollow = 0f;
            body.stiffness = 60f;
            body.flinch = new Vector3(-14f, 12f, 16f);
            body.sways = new[] { beast.Sway("orelhaE", 14f, 6f, 8f, 3f, 3.1f), beast.Sway("orelhaD", 14f, 6f, 8f, 3f, 3.7f), beast.Sway("bolsa", 16f, 0f, 14f, 3f, 2.3f) };
            body.gazes = new[] { beast.Gaze("cabeca", 0.5f) };
            body.gazeLimit = new Vector2(50f, 40f);
            body.glows = new[] { beast.skins["BrilhoBolsa"], beast.skins["BrilhoVeias"] };
            AddHitCapsule(enemy, new Vector3(0f, 0.52f, 0f), 0.2f, 0.86f, 1);
            AddHitBox(enemy, new Vector3(0f, 0.52f, -0.04f), new Vector3(1.5f, 0.2f, 0.5f));
            var bat = Behave<EnemyBehaviourLumeBat>(enemy);
            GameObject open = BuildKit.NewObject("MorcegoLumeAbre");
            Glints(open.transform, "Lume", 30, 8f, 0.12f, Color.white, lumeCyan, 0.35f, 0.25f, true, 0.55f);
            Flare(open.transform, lumeCyan, 2.8f, 0.26f);
            DustRing(open.transform, Color.Lerp(cavernDust, lumeCyan, 0.4f), 16, 6f);
            bat.openVfx = SaveVfx(open, 1.2f);
            GameObject drip = BuildKit.NewObject("MorcegoLumePinga");
            Glints(drip.transform, "Gota", 1, 0.1f, 0.11f, lumeCyan, lumeCyan, 0.55f, 0.02f, false, 1.6f);
            bat.dripVfx = SaveVfx(drip, 1.8f);
            SaveEnemy(enemy, "MorcegoLume");
        }

        static void BuildCogumelao()
        {
            Enemy enemy = NewEnemy("Cogumelao", 0.72f, 2.5f);
            Beast beast = CaveBeast(enemy, "cogumelao");
            Wide(beast, new Vector3(0f, 1.4f, 0.2f), new Vector3(5f, 4.4f, 5.2f));
            Body(enemy, "cogumelao", "Cogumelão", 340f, 3f, 28f);
            Melee(enemy, 2.8f, 0.9f, 1.8f, 2f, 6f);
            Reward(enemy, 18, 32, cavernMap, DropOf("cogumelo", 2, 5, 1f), DropOf("madeira", 6, 12, 0.5f), DropOf("bandagem", 1, 2, 0.35f), DropOf("kit_medico", 1, 1, 0.12f));
            enemy.aggroRange = 24f;
            enemy.leashRange = 50f;
            enemy.acceleration = 13f;
            enemy.turnSharpness = 4.6f;
            enemy.knockbackScale = 0.1f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 7f;
            enemy.structureDamageMultiplier = 2.6f;
            enemy.headFraction = 9f;
            enemy.headCenter = new Vector3(0f, 1.9f, 0.22f);
            enemy.headRadius = 0.29f;
            EnemyAnimator look = Look(enemy, 0f, 1.2f, 0f, 1.6f);
            Sounds(look, SfxId.FungusGrunt, 0.85f, 8f, SfxId.FungusGrunt, SfxId.FungusGrunt);
            look.deathShake = 0.35f;
            GameObject death = BuildKit.NewObject("CogumelaoMorte");
            Splinters(death.transform, "Pedacos", 22, 5f, 0.26f, Hue(Swatch.FungusStem), Hue(Swatch.FungusCap), 1.3f, 0.6f, true);
            Glints(death.transform, "Esporos", 46, 4.5f, 0.12f, sporeGlow, geodeRose, -0.02f, 0.7f, false, 2f);
            Mist(death.transform, "Nuvem", 12, 2.6f, new Vector2(0.7f, 1.3f), sporeHaze, 0.55f, 0.6f, 0.02f, new Vector2(1f, 2f));
            GameObject hit = BuildKit.NewObject("CogumelaoAcerto");
            Splinters(hit.transform, "Pedacos", 5, 2.8f, 0.09f, Hue(Swatch.FungusStem), Hue(Swatch.OldBone), 1.3f, 0.03f, true);
            Glints(hit.transform, "Esporos", 6, 1.6f, 0.06f, sporeGlow, geodeRose, -0.05f, 0.05f, false, 0.8f);
            Effects(enemy, SaveVfx(hit, 1f), SaveVfx(death, 2f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.1f;
            body.runSpeed = 3.6f;
            body.slopeFollow = 0.15f;
            body.stiffness = 46f;
            body.damping = 5f;
            body.variety = 0.07f;
            body.flinch = new Vector3(-5f, 6f, 4f);
            Steps(body, SfxId.StepHeavy, 0.75f, 0.72f, 0.09f, new[] { 0f, 0.5f }, new[] { 0f, 0.5f });
            body.sways = new[] { beast.Sway("chapeu", 7f, 0f, 9f, 1.2f, 0.9f), beast.Sway("abaF", 12f, 0f, 0f, 2f, 1.3f), beast.Sway("abaT", 12f, 0f, 0f, 2f, 1.5f), beast.Sway("abaE", 0f, 0f, 12f, 2f, 1.4f), beast.Sway("abaD", 0f, 0f, 12f, 2f, 1.7f), beast.Sway("saia", 9f, 0f, 9f, 2f, 1.2f), beast.Sway("broto", 14f, 0f, 14f, 3f, 1.9f) };
            body.gazes = new[] { beast.Gaze("peito", 0.2f), beast.Gaze("cabeca", 0.35f) };
            body.gazeLimit = new Vector2(46f, 16f);
            body.glows = new[] { beast.skins["BrilhoLamelas"], beast.skins["BrilhoPintas"] };
            AddHitCapsule(enemy, new Vector3(0f, 1.2f, 0.02f), 0.5f, 1.9f, 1);
            AddHitBox(enemy, new Vector3(0f, 2.42f, 0f), new Vector3(2f, 0.56f, 1.95f));
            AddHitBox(enemy, new Vector3(-0.8f, 1.15f, 0.06f), new Vector3(0.42f, 1.3f, 0.5f));
            AddHitBox(enemy, new Vector3(0.8f, 1.15f, 0.06f), new Vector3(0.42f, 1.3f, 0.5f));
            AddHitBox(enemy, new Vector3(0f, 0.4f, 0.04f), new Vector3(1.05f, 0.8f, 0.6f));
            var brute = Behave<EnemyBehaviourCapBrute>(enemy);
            brute.cap = beast.Bone("chapeu");
            brute.sprout = beast.Bone("broto");
            brute.hand = beast.Bone("dedosD");
            brute.cloudPrefab = CloudPrefab();
            GameObject puff = BuildKit.NewObject("CogumelaoSopro");
            Mist(puff.transform, "Nuvem", 22, 7.5f, new Vector2(0.9f, 1.7f), sporeHaze, 0.75f, 0.5f, 0f, new Vector2(1.1f, 2.1f));
            Glints(puff.transform, "Esporos", 60, 9f, 0.12f, sporeGlow, geodeRose, 0f, 0.5f, false, 1.6f);
            DustRing(puff.transform, Color.Lerp(sporeHaze, Color.white, 0.2f), 34, 10f);
            Flare(puff.transform, sporeGlow, 3.6f, 0.3f);
            brute.puffVfx = SaveVfx(puff, 2f);
            GameObject slam = BuildKit.NewObject("CogumelaoPancada");
            Splinters(slam.transform, "Pedras", 22, 6.5f, 0.26f, Hue(Swatch.CavernRockLight), Hue(Swatch.CavernRockDark), 1.2f, 0.9f, true);
            Glints(slam.transform, "Esporos", 20, 5f, 0.1f, sporeGlow, geodeRose, 0.1f, 0.8f, false, 1f);
            DustRing(slam.transform, cavernDust, 38, 9f);
            brute.slamVfx = SaveVfx(slam, 1.6f);
            GameObject wake = BuildKit.NewObject("CogumelaoAcorda");
            Splinters(wake.transform, "Terra", 16, 3.6f, 0.16f, Hue(Swatch.CavernMoss), Hue(Swatch.CavernRockDark), 1.3f, 0.7f, true);
            Glints(wake.transform, "Esporos", 34, 2.6f, 0.1f, sporeGlow, geodeRose, -0.04f, 0.9f, false, 2.2f);
            DustRing(wake.transform, cavernDust, 22, 5f);
            brute.wakeVfx = SaveVfx(wake, 2.2f);
            var sprout = new MeshKit();
            sprout.Prism(new Vector3(0f, -0.2f, 0f), 0.07f, 0.05f, 0.24f, 7, Swatch.FungusStem);
            sprout.Blob(new Vector3(0f, 0.1f, 0f), new Vector3(0.21f, 0.16f, 0.21f), 2, 0.02f, 6, d => d.y < -0.2f ? Swatch.FungusStem : d.y > 0.72f ? Swatch.FungusCapDark : Swatch.FungusCap);
            for (int i = 0; i < 5; i++)
            {
                Vector3 d = Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0.75f, 0.62f, 0f);
                sprout.Blob(new Vector3(0f, 0.1f, 0f) + Vector3.Scale(d, new Vector3(0.21f, 0.16f, 0.21f)), Vector3.one * 0.036f, 1, 0f, i, Swatch.FungusStem);
            }
            brute.sproutPrefab = LobPrefab("CogumelaoBroto", sprout, false, Swatch.FungusGlow, Swatch.GeodePink, null, SfxId.FungusPuff, 1.4f);
            SaveEnemy(enemy, "Cogumelao");
        }

        static void BuildFungoCurandeiro()
        {
            Enemy enemy = NewEnemy("FungoCurandeiro", 0.3f, 1.25f);
            Beast beast = CaveBeast(enemy, "fungo_curandeiro");
            Wide(beast, new Vector3(0f, 0.7f, 0f), new Vector3(2.4f, 2.6f, 2.8f));
            Body(enemy, "fungo_curandeiro", "Fungo Curandeiro", 70f, 5.4f, 7f);
            Melee(enemy, 1.5f, 0.5f, 2f, 0f, 1f);
            Reward(enemy, 8, 15, cavernMap, DropOf("bandagem", 1, 2, 0.75f), DropOf("analgesico", 1, 1, 0.35f), DropOf("cogumelo", 1, 3, 0.7f), DropOf("kit_medico", 1, 1, 0.1f));
            enemy.aggroRange = 24f;
            enemy.leashRange = 55f;
            enemy.acceleration = 30f;
            enemy.turnSharpness = 11f;
            enemy.knockbackScale = 1.2f;
            enemy.jumpSpeed = 6f;
            enemy.corpseTime = 5f;
            enemy.headFraction = 9f;
            enemy.headCenter = new Vector3(0f, 0.7f, 0.04f);
            enemy.headRadius = 0.19f;
            EnemyAnimator look = Look(enemy, 0f, 0.5f, 0f, 0.8f);
            Sounds(look, SfxId.FungusHeal, 1.35f, 9f, SfxId.FungusPuff, SfxId.FungusPuff);
            GameObject death = BuildKit.NewObject("FungoCurandeiroMorte");
            Splinters(death.transform, "Pedacos", 9, 3.4f, 0.11f, Hue(Swatch.CavernMoss), Hue(Swatch.FungusStem), 1.3f, 0.2f, true);
            Glints(death.transform, "Esporos", 34, 3f, 0.11f, sporeGlow, Color.white, -0.05f, 0.25f, false, 1.8f);
            Mist(death.transform, "Nuvem", 6, 1.6f, new Vector2(0.35f, 0.6f), Color.Lerp(sporeGlow, cavernDust, 0.55f), 0.45f, 0.2f, 0.02f, new Vector2(0.7f, 1.4f));
            Effects(enemy, HitVfx("FungoCurandeiroAcerto", Swatch.FungusStem, Swatch.CavernMoss), SaveVfx(death, 1.8f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.2f;
            body.runSpeed = 5f;
            body.slopeFollow = 0.1f;
            body.stiffness = 70f;
            body.variety = 0.09f;
            Steps(body, SfxId.StepPaw, 0.3f, 1.35f, 0f, new[] { 0f, 0.5f }, new[] { 0f, 0.5f });
            body.sways = new[] { beast.Sway("chapeu1", 5f, 0f, 6f, 1f, 1.1f), beast.Sway("chapeu2", 12f, 0f, 12f, 2f, 1.3f), beast.Sway("chapeu3", 22f, 10f, 20f, 5f, 1.6f), beast.Sway("lume", 24f, 0f, 24f, 4f, 2.1f), beast.Sway("saiaF", 14f, 0f, 8f, 1f, 1.9f), beast.Sway("saiaT", 14f, 0f, 8f, 1f, 2.3f) };
            body.gazes = new[] { beast.Gaze("cabeca", 0.7f) };
            body.gazeLimit = new Vector2(60f, 26f);
            body.glows = new[] { beast.skins["BrilhoLume"], beast.skins["BrilhoLamelas"], beast.skins["BrilhoPintas"] };
            AddHitCapsule(enemy, new Vector3(0f, 0.45f, 0f), 0.22f, 0.9f, 1);
            AddHitBox(enemy, new Vector3(0f, 0.96f, -0.03f), new Vector3(0.58f, 0.36f, 0.58f));
            var healer = Behave<EnemyBehaviourCapHealer>(enemy);
            healer.lantern = beast.Bone("lume");
            healer.thread = HealingThread(enemy.transform);
            GameObject puff = BuildKit.NewObject("FungoCurandeiroSopro");
            Mist(puff.transform, "Nuvem", 12, 6f, new Vector2(0.45f, 0.85f), sporeHaze, 0.7f, 0.25f, 0f, new Vector2(0.6f, 1.2f));
            Glints(puff.transform, "Esporos", 30, 7f, 0.1f, sporeGlow, geodeRose, 0f, 0.25f, false, 0.9f);
            DustRing(puff.transform, sporeHaze, 18, 6.5f);
            healer.puffVfx = SaveVfx(puff, 1.3f);
            GameObject snap = BuildKit.NewObject("FioArrebenta");
            Glints(snap.transform, "Fagulhas", 22, 6f, 0.1f, Color.white, sporeGlow, 0.7f, 0.08f, true, 0.5f);
            Flare(snap.transform, sporeGlow, 1.4f, 0.2f);
            healer.snapVfx = SaveVfx(snap, 0.8f);
            SaveEnemy(enemy, "FungoCurandeiro");
        }

        static EnemyGun DiggerGun(string itemId, float damage, float spread, int burst, float interval, float range, float speed, float windup, float cooldown, EnemyDrop ammo, int pellets = 1)
        {
            return new EnemyGun
            {
                item = Item(itemId),
                pellets = pellets,
                damage = damage,
                spread = spread,
                burst = burst,
                burstInterval = interval,
                range = range,
                speed = speed,
                windup = windup,
                cooldown = cooldown,
                aimSound = SfxId.BoltCycle,
                muzzleOffset = new Vector3(0.18f, 1.4f, 0.85f),
                ammoDrop = ammo,
                gunDropChance = 0.05f
            };
        }

        static void BuildEscavador()
        {
            Enemy enemy = NewHumanoid("Escavador", Swatch.ClothKhaki, Swatch.ClothKhaki);
            Body(enemy, "escavador", "Escavador", 95f, 3.5f, 9f);
            Reward(enemy, 9, 16, cavernMap, DropOf("corda", 1, 2, 0.35f), DropOf("bandagem", 1, 1, 0.3f), DropOf("polvora", 1, 4, 0.3f), DropOf("municao_9mm", 6, 14, 0.3f), DropOf("enlatado", 1, 1, 0.2f));
            enemy.aggroRange = 30f;
            enemy.leashRange = 58f;
            enemy.guns = Guns(
                DiggerGun("smg", 7.5f, 4f, 4, 0.1f, 21f, 170f, 0.6f, 1.9f, DropOf("municao_9mm", 10, 20, 0.7f)),
                DiggerGun("escopeta_pump", 6.5f, 6f, 1, 0.2f, 14f, 140f, 0.75f, 1.9f, DropOf("cartucho_12", 3, 7, 0.65f), 6),
                DiggerGun("rifle_alavanca", 15f, 1.8f, 2, 0.45f, 30f, 220f, 0.85f, 2.2f, DropOf("municao_44", 3, 8, 0.65f)),
                DiggerGun("carabina_9mm", 11f, 2f, 3, 0.24f, 28f, 200f, 0.7f, 1.9f, DropOf("municao_9mm", 10, 18, 0.7f)));
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.costumes = new[]
            {
                Suit("escavador_capacete", true, 0, Costume("macacao", "traje_escavador_macacao", Swatch.ClothKhaki), Costume("calca_macacao", "traje_escavador_macacao_calca", Swatch.ClothKhaki)),
                Suit("escavador_poeira", true, 0, Costume("camisa_xadrez", "traje_escavador_xadrez", Swatch.ClothRed), Costume("calca_jeans", "traje_escavador_jeans", Swatch.Denim)),
                Suit("escavador_saqueador", true, 0, Costume("moletom", "traje_escavador_moletom", Swatch.ClothBlack), Costume("calca_cargo", "traje_escavador_cargo", Swatch.ClothBrown)),
                Suit("escavador_cristais", true, 0, Costume("camiseta", "traje_escavador_camiseta", Swatch.ClothWhite), Costume("calca_cargo", "traje_escavador_cargo_verde", Swatch.ClothOlive))
            };
            Effects(enemy, HitVfx("EscavadorAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("EscavadorMorte", Swatch.ClothKhaki, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            Light beam = animator.model != null ? animator.model.flashlight : null;
            if (beam != null)
            {
                var old = beam.GetComponent<FlashlightBeam>();
                Renderer lens = old != null ? old.lens : null;
                if (old != null) Object.DestroyImmediate(old);
                beam.transform.localPosition = new Vector3(0.07f, 0.335f, 0.272f);
                beam.range = 17f;
                beam.spotAngle = 66f;
                beam.innerSpotAngle = 24f;
                beam.intensity = 9f;
                beam.color = new Color(1f, 0.86f, 0.6f);
                beam.shadows = LightShadows.None;
                beam.enabled = false;
                var lamp = enemy.gameObject.AddComponent<EnemyHeadlamp>();
                lamp.beam = beam;
                lamp.lens = lens;
                lamp.power = 9f;
                if (lens != null) lens.enabled = true;
                animator.model.flashlight = null;
            }
            var digger = Behave<EnemyBehaviourDigger>(enemy);
            GameObject root = BuildKit.NewObject("EscavadorDinamite");
            var stick = new MeshKit();
            for (int i = 0; i < 3; i++)
            {
                Vector3 off = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 0.03f);
                stick.Prism(off + Vector3.down * 0.11f, 0.027f, 0.027f, 0.22f, 8, Swatch.HullRed);
            }
            stick.Prism(Vector3.down * 0.025f, 0.066f, 0.066f, 0.05f, 9, Swatch.ClothBlack);
            stick.Box(new Vector3(0f, 0.15f, 0f), new Vector3(0.008f, 0.09f, 0.008f), Swatch.Rope);
            GameObject body = BuildKit.NewObject("Banana", root.transform);
            BuildKit.AddMesh(body, SaveMesh(stick, "EscavadorDinamite"), lit);
            var fuse = root.AddComponent<EnemyFuse>();
            fuse.stick = body.transform;
            fuse.sparks = Glints(body.transform, "Pavio", 0, 1.8f, 0.07f, new Color(1f, 0.92f, 0.6f), new Color(1f, 0.5f, 0.16f), 0.5f, 0.015f, true, 0.3f);
            fuse.sparks.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            Silent(fuse.sparks, 55f, 40);
            BuildKit.SetLayerRecursively(root, 0);
            digger.stickPrefab = BuildKit.SavePrefab(root, vfxFolder + "/EscavadorDinamite.prefab").GetComponent<EnemyFuse>();
            SaveEnemy(enemy, "Escavador");
        }
    }
}
