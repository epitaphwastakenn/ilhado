using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string nadirMeshes = meshFolder + "/ZonaAbismo";

        static Material nadirGlow;
        static Material lumeGlow;
        static GameObject nadirHit;
        static GameObject nadirFall;

        public static void RunZonaAbismo()
        {
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            eyeMaterial = BuildKit.Load<Material>(AssetPaths.eyeMaterial);
            flash = BuildKit.Load<Material>(AssetPaths.flashMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(vfxFolder);
            BuildKit.EnsureFolder(enemyFolder);
            ScanItems();
            BuildSharedVfx();
            BuildZonaAbismo();
            AssetDatabase.SaveAssets();
        }

        static void BuildZonaAbismo()
        {
            BuildKit.EnsureFolder(nadirMeshes);
            nadirGlow = NadirGlow("NadirBrilho", new Color(0.55f, 0.5f, 0.5f, 1f), new Color(2.1f, 1.7f, 1.7f, 1f));
            lumeGlow = NadirGlow("LumeBrilho", new Color(0.6f, 0.7f, 0.75f, 1f), new Color(1.5f, 2f, 2.2f, 1f));
            BlenderModel pieces = BlenderModel.Load("BICHOS/eco_pecas");
            nadirShards = new Mesh[3];
            for (int i = 0; i < nadirShards.Length; i++) nadirShards[i] = BuildKit.SaveMesh(pieces.Part("lasca" + (i + 1)).ToMesh("Lasca" + (i + 1)), nadirMeshes + "/Lasca" + (i + 1) + ".asset");
            nadirHit = NadirHitVfx();
            nadirFall = NadirCrumble("NadirMorte", 12, 3.4f, 0.12f, 1f);
            foreach (System.Action build in new System.Action[] { BuildMineiroCristal, BuildEcoNadir, BuildVermeLume, BuildCapataz })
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

        static Material NadirGlow(string name, Color surface, Color emission)
        {
            var material = new Material(glow) { name = name };
            material.SetColor("_BaseColor", surface);
            material.SetColor("_EmissionColor", emission);
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/" + name + ".mat");
        }

        static EnemyAnimator NadirLook(Enemy enemy, SfxId voice, float pitch, float interval, SfxId death, float scale)
        {
            EnemyAnimator animator = Look(enemy, 0f, 1f, 0f, scale);
            Sounds(animator, voice, pitch, interval, SfxId.Whoosh, death);
            Effects(enemy, nadirHit, nadirFall);
            return animator;
        }

        static void Skull(EnemyBehaviourNadir behaviour, Transform bone, Vector3 boneRest, Vector3 center)
        {
            behaviour.headBone = bone;
            behaviour.headOffset = center - boneRest;
        }

        static EnemyBehaviourNadir.Shell BodyShell(Enemy enemy, Transform bone, Vector3 boneRest, Vector3 center, float radius)
        {
            SphereCollider ball = HitboxObject(enemy).AddComponent<SphereCollider>();
            ball.center = center;
            ball.radius = radius;
            return new EnemyBehaviourNadir.Shell { ball = ball, bone = bone, offset = center - boneRest };
        }

        static Vector3 RestOf(Enemy enemy, Transform bone) => enemy.transform.InverseTransformPoint(bone.position);

        static void BuildMineiroCristal()
        {
            Enemy enemy = NewEnemy("MineiroCristal", 0.38f, 1.88f);
            Dictionary<string, Transform> bones = AddAlien(enemy, "mineiro_cristal", new[] { "quadril", "coxa", "canela", "pe", "pano", "cachoC" }, nadirGlow, nadirMeshes);
            Body(enemy, "mineiro_cristal", "Mineiro de Cristal", 165f, 2.9f, 28f);
            Melee(enemy, 2.1f, 0.5f, 1.3f, 0f, 3f);
            Reward(enemy, 5, 12, "abismo", DropOf("municao_556", 6, 16, 0.18f), DropOf("cartucho_12", 3, 8, 0.12f), DropOf("bandagem", 1, 2, 0.14f), DropOf("estilhaco_geodo", 2, 6, 0.16f));
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headCenter = new Vector3(0f, 1.6f, 0.03f);
            enemy.headRadius = 0.27f;
            enemy.headFraction = 0.9f;
            enemy.aggroRange = 25f;
            enemy.acceleration = 15f;
            enemy.turnSharpness = 7f;
            enemy.knockbackScale = 0.7f;
            enemy.jumpSpeed = 5f;
            enemy.corpseTime = 4f;
            NadirLook(enemy, SfxId.MinerMoan, 1f, 8f, SfxId.MinerMoan, 1f);
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 0.95f;
            body.runSpeed = 2.9f;
            body.gazeBones = BonesOf(bones, "peito", "cabeca");
            body.gazeYaw = 52f;
            body.gazePitch = 28f;
            body.flinchBones = BonesOf(bones, "tronco", "peito", "cabeca");
            body.chains = new[]
            {
                ChainOf(bones, 190f, 15f, 2.5f, 18f, "panoE"),
                ChainOf(bones, 190f, 15f, 2.5f, 18f, "panoD"),
                ChainOf(bones, 190f, 15f, 2.5f, 18f, "panoT"),
                ChainOf(bones, 190f, 15f, 2.5f, 18f, "panoF"),
                ChainOf(bones, 150f, 12f, 2f, 22f, "cabo")
            };
            var miner = Behave<EnemyBehaviourCrystalMiner>(enemy);
            miner.swipeClip = "varrida";
            miner.stepSound = SfxId.StepGravel;
            miner.stepVolume = 0.42f;
            miner.stepPitch = 0.82f;
            miner.hurtSound = SfxId.MinerMoan;
            miner.hurtPitch = 1.35f;
            miner.fallSound = SfxId.BreakStone;
            miner.fallPitch = 0.92f;
            miner.clusters = BonesOf(bones, "cachoA", "cachoB", "cachoC");
            miner.pick = bones["maoD"];
            miner.cocoon = NadirPiece(enemy.transform, "Casulo", "eco_pecas", "casulo", Layers.enemy).transform;
            miner.cocoon.gameObject.SetActive(false);
            miner.sparkVfx = MinerSparkVfx();
            miner.strikeVfx = MinerStrikeVfx();
            miner.breakVfx = MinerBreakVfx();
            miner.burstVfx = MinerBurstVfx();
            miner.chargeVfx = MinerChargeVfx();
            miner.sproutPrefab = SproutPrefab();
            Skull(miner, bones["cabeca"], RestOf(enemy, bones["cabeca"]), enemy.headCenter);
            miner.shells = new[] { BodyShell(enemy, bones["peito"], RestOf(enemy, bones["peito"]), new Vector3(0f, 1.22f, 0f), 0.3f) };
            AddHitCapsule(enemy, new Vector3(0f, 0.62f, 0f), 0.27f, 1.24f, 1);
            SaveEnemy(enemy, "MineiroCristal");
        }

        static Material EchoMaterial()
        {
            Shader shader = Shader.Find("Ilhado/NadirEcho");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/NadirEcho\" não encontrado");
            return BuildKit.SaveAsset(new Material(shader) { name = "EcoNadir" }, AssetPaths.materials + "/EcoNadir.mat");
        }

        static void BuildEcoNadir()
        {
            Enemy enemy = NewEnemy("EcoNadir", 0.34f, 1.8f);
            Body(enemy, "eco_nadir", "Eco", 150f, 3.4f, 9f);
            Melee(enemy, 1.2f, 0.5f, 2f, 0f, 1f);
            Reward(enemy, 8, 18, "abismo", DropOf("kit_medico", 1, 1, 0.16f), DropOf("municao_762", 6, 14, 0.2f), DropOf("bandagem", 1, 2, 0.2f));
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headFraction = 0.9f;
            enemy.headCenter = new Vector3(0f, 1.625f, 0.006f);
            enemy.headRadius = 0.25f;
            enemy.aggroRange = 26f;
            enemy.leashRange = 60f;
            enemy.acceleration = 26f;
            enemy.turnSharpness = 12f;
            enemy.knockbackScale = 0.5f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 1.2f;
            EnemyAnimator animator = NadirLook(enemy, SfxId.NadirEcho, 0.9f, 9f, SfxId.NadirEcho, 1f);
            animator.idleVoice = false;
            animator.ownDeath = true;
            GameObject copy = CharacterCopy(enemy.transform, Layers.enemy);
            if (copy == null) throw new System.InvalidOperationException("[Builder] Boneco do jogador ausente; o Eco fica sem corpo");
            animator.visual = copy.transform;
            var echo = Behave<EnemyBehaviourEcho>(enemy);
            echo.model = copy.GetComponentInChildren<CharacterModel>(true);
            echo.bodyMaterial = EchoMaterial();
            Transform extras = BuildKit.NewObject("Pecas", enemy.transform, Layers.enemy).transform;
            echo.claws = new Transform[2];
            for (int i = 0; i < 2; i++) echo.claws[i] = NadirPiece(extras, i == 0 ? "GarraD" : "GarraE", "eco_pecas", "garra", Layers.enemy, null, nadirGlow).transform;
            GameObject core = NadirPiece(extras, "Nucleo", "eco_pecas", "nucleo", Layers.enemy);
            echo.core = core.transform;
            echo.shards = new Transform[9];
            for (int i = 0; i < echo.shards.Length; i++)
            {
                GameObject shard = BuildKit.NewObject("Lasca" + i, extras, Layers.enemy);
                BuildKit.AddMesh(shard, nadirShards[i % 3], i % 3 == 0 ? nadirGlow : lit, false);
                echo.shards[i] = shard.transform;
            }
            animator.renderers = core.GetComponentsInChildren<Renderer>(true);
            echo.halo = NadirLight(enemy.transform, new Vector3(0f, 1.2f, 0.3f), 4.6f, 1.1f, nadirHot, "Halo");
            AddHitCapsule(enemy, new Vector3(0f, 0.75f, 0f), 0.3f, 1.5f, 1);
            echo.trunk = HitboxObject(enemy).GetComponent<CapsuleCollider>();
            echo.appearVfx = EchoAppearVfx();
            echo.tearVfx = EchoTearVfx();
            echo.touchVfx = EchoTouchVfx();
            GameObject death = EchoDeathVfx();
            Effects(enemy, nadirHit, death);
            SaveEnemy(enemy, "EcoNadir");
        }

        static void BuildVermeLume()
        {
            const string file = "verme_lume";
            Enemy enemy = NewEnemy("VermeLume", 0.3f, 0.62f);
            Body(enemy, "verme_lume", "Verme de Lume", 175f, 1f, 20f);
            Melee(enemy, 1f, 0.5f, 3f, 0f, 0f);
            Reward(enemy, 7, 16, "abismo", DropOf("celula_trilho", 1, 2, 0.12f), DropOf("municao_9mm", 8, 20, 0.2f), DropOf("bandagem", 1, 2, 0.18f), DropOf("virote_lume", 1, 3, 0.14f));
            enemy.moveStyle = MoveStyle.Fly;
            enemy.headFraction = 0.95f;
            enemy.headCenter = new Vector3(0f, 1.6f, 0f);
            enemy.headRadius = 0.36f;
            enemy.aggroRange = 20f;
            enemy.knockbackScale = 0f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 3.4f;
            EnemyAnimator animator = NadirLook(enemy, SfxId.SpiderHiss, 0.62f, 6f, SfxId.SpiderHiss, 1.1f);
            animator.ownDeath = true;
            animator.idleVoice = false;
            animator.visual = BuildKit.NewObject("Visual", enemy.transform, Layers.enemy).transform;
            BlenderModel model = BlenderModel.Load("BICHOS/" + file);
            Transform holder = BuildKit.NewObject("Corpo", enemy.transform, Layers.enemy).transform;
            var bones = new Dictionary<string, Transform>();
            var pivots = new Dictionary<string, Vector3>();
            var segments = new List<Transform>();
            var blades = new List<Transform>();
            foreach (BlenderPart part in model.parts)
            {
                if (!part.name.StartsWith("osso;")) continue;
                string name = part.name.Substring(5);
                bool blade = name.StartsWith("lamina");
                GameObject bone = BuildKit.NewObject(name, blade ? bones["cabeca"] : holder, Layers.enemy);
                bone.transform.localPosition = part.pivot - (blade ? pivots["cabeca"] : Vector3.zero);
                bones[name] = bone.transform;
                pivots[name] = part.pivot;
                (blade ? blades : segments).Add(bone.transform);
            }
            var worm = Behave<EnemyBehaviourLightWorm>(enemy);
            var skins = new List<Renderer>();
            var shines = new List<Renderer>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length == 0) continue;
                bool bright = part.name.StartsWith("brilho");
                GameObject piece = BuildKit.NewObject(part.name.Replace(';', ' '), holder, Layers.enemy);
                var skin = piece.AddComponent<SkinnedMeshRenderer>();
                skin.sharedMesh = SaveSkin(part, pivots, nadirMeshes + "/" + file + (bright ? "_brilho" : "") + ".asset");
                skin.sharedMaterial = bright ? nadirGlow : lit;
                skin.rootBone = holder;
                skin.bones = System.Array.ConvertAll(part.bones, bone => bones[bone]);
                skin.quality = SkinQuality.Bone4;
                skin.shadowCastingMode = bright ? ShadowCastingMode.Off : ShadowCastingMode.On;
                skin.localBounds = new Bounds(Vector3.zero, Vector3.one * 9f);
                (bright ? shines : skins).Add(skin);
            }
            animator.renderers = skins.ToArray();
            worm.glows = shines.ToArray();
            worm.segments = segments.ToArray();
            worm.blades = blades.ToArray();
            worm.rootLift = 0.45f;
            worm.hole = NadirPiece(enemy.transform, "Toca", "verme_pecas", "toca", Layers.enemy).transform;
            GameObject lump = NadirPiece(enemy.transform, "Bolo", "verme_pecas", "bolo", Layers.enemy, lumeGlow);
            worm.bolus = lump.transform;
            worm.bolusGlow = lump.GetComponentInChildren<Renderer>(true);
            worm.lamp = NadirLight(enemy.transform, Vector3.up * 1.6f, 6f, 1.7f, new Color(0.78f, 0.96f, 1f), "Halo");
            worm.dust = WormDust(worm.hole);
            GameObject hitbox = HitboxObject(enemy);
            worm.shellSegments = new[] { 15, 13, 11, 9, 7, 5 };
            worm.shells = new SphereCollider[worm.shellSegments.Length];
            for (int i = 0; i < worm.shells.Length; i++)
            {
                worm.shells[i] = hitbox.AddComponent<SphereCollider>();
                worm.shells[i].radius = 0.29f;
                worm.shells[i].center = Vector3.up * (0.3f + i * 0.2f);
            }
            worm.seedPrefab = SeedPrefab();
            worm.emergeVfx = WormEmergeVfx();
            worm.oldHolePrefab = WormHolePrefab();
            worm.spitVfx = WormSpitVfx();
            worm.biteVfx = WormBiteVfx();
            worm.tearVfx = WormTearVfx();
            worm.popVfx = WormPopVfx();
            Effects(enemy, nadirHit, NadirCrumble("VermeMorte", 10, 3f, 0.11f, 0.8f));
            SaveEnemy(enemy, "VermeLume");
        }

        static Material ForemanGlass()
        {
            Material material = new Material(BuildKit.Load<Material>(AssetPaths.paletteGlassMaterial)) { name = "CapatazVidro" };
            material.SetColor("_BaseColor", new Color(1f, 0.3f, 0.26f, 0.11f));
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/CapatazVidro.mat");
        }

        static void BuildCapataz()
        {
            Enemy enemy = NewEnemy("Capataz", 0.7f, 3.2f);
            var loose = new Dictionary<string, Renderer>();
            Dictionary<string, Transform> bones = AddAlien(enemy, "capataz", new[] { "quadril", "coxa", "canela", "pe", "pano", "trofeu" }, nadirGlow, nadirMeshes, loose);
            Body(enemy, "capataz", "O Capataz", 1250f, 1.75f, 34f);
            Melee(enemy, 3f, 0.6f, 3f, 0f, 5f);
            Reward(enemy, 80, 150, "abismo", DropOf("celula_trilho", 2, 5, 0.4f), DropOf("municao_762", 14, 30, 0.5f), DropOf("foguete", 1, 3, 0.35f), DropOf("kit_medico", 1, 2, 0.8f), DropOf("estilhaco_geodo", 6, 14, 0.6f), DropOf("arcabuz_cristal", 1, 1, 0.12f));
            enemy.moveStyle = MoveStyle.Walk;
            enemy.headCenter = new Vector3(0f, 2.89f, 0.2f);
            enemy.headRadius = 0.38f;
            enemy.headFraction = 0.99f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 9f;
            enemy.turnSharpness = 3.4f;
            enemy.knockbackScale = 0.03f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 9f;
            enemy.structureDamageMultiplier = 2f;
            EnemyAnimator animator = NadirLook(enemy, SfxId.ForemanRoar, 0.82f, 11f, SfxId.ForemanRoar, 1.7f);
            animator.deathShake = 0.3f;
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.75f;
            body.runSpeed = 1.75f;
            body.runClip = "";
            body.gazeBones = BonesOf(bones, "cabeca");
            body.gazeYaw = 46f;
            body.gazePitch = 22f;
            body.flinch = 3f;
            body.flinchBones = BonesOf(bones, "peito");
            body.chains = new[]
            {
                ChainOf(bones, 150f, 13f, 3f, 15f, "panoE"),
                ChainOf(bones, 150f, 13f, 3f, 15f, "panoD"),
                ChainOf(bones, 150f, 13f, 3f, 15f, "panoT"),
                ChainOf(bones, 120f, 9f, 3f, 26f, "trofeu1"),
                ChainOf(bones, 120f, 9f, 3f, 26f, "trofeu2"),
                ChainOf(bones, 140f, 8f, 3f, 34f, "apito")
            };
            var foreman = Behave<EnemyBehaviourForeman>(enemy);
            foreman.stepSound = SfxId.DiverStep;
            foreman.stepVolume = 0.85f;
            foreman.stepPitch = 0.8f;
            foreman.hurtSound = SfxId.ForemanRoar;
            foreman.hurtPitch = 1.18f;
            Skull(foreman, bones["cabeca"], RestOf(enemy, bones["cabeca"]), enemy.headCenter);
            foreman.shells = new[]
            {
                BodyShell(enemy, bones["peito"], RestOf(enemy, bones["peito"]), new Vector3(0f, 2.12f, 0f), 0.66f),
                BodyShell(enemy, bones["giro"], RestOf(enemy, bones["giro"]), new Vector3(0.78f, 2.35f, -0.12f), 0.44f),
                BodyShell(enemy, bones["antebracoE"], RestOf(enemy, bones["antebracoE"]), new Vector3(-0.88f, 1.4f, 0.03f), 0.28f)
            };
            AddHitCapsule(enemy, new Vector3(0f, 0.95f, 0f), 0.52f, 1.9f, 1);
            foreman.pulley = bones["polia"];
            Transform rig = BuildKit.NewObject("Guindaste", enemy.transform, Layers.enemy).transform;
            foreman.hook = NadirPiece(rig, "Gancho", "capataz_pecas", "gancho", Layers.enemy).transform;
            foreman.ball = NadirPiece(rig, "Bola", "capataz_pecas", "carga", Layers.enemy).transform;
            foreman.cable = NadirPiece(rig, "Cabo", "capataz_pecas", "cabo", Layers.enemy).transform;
            foreman.ball.gameObject.SetActive(false);
            foreman.flame = loose["chama;todos"];
            foreman.flame.sharedMaterial = NadirGlow("CapatazChama", new Color(0.5f, 0.3f, 0.3f, 1f), new Color(4.6f, 1.5f, 1.2f, 1f));
            var kept = new List<Renderer>(animator.renderers);
            kept.RemoveAll(part => loose.ContainsValue(part));
            animator.renderers = kept.ToArray();
            Material pane = ForemanGlass();
            string[] stages = { "vidro;inteiro", "vidro;trinca1", "vidro;trinca2", "vidro;cacos" };
            foreman.glassParts = System.Array.ConvertAll(stages, name => loose[name].gameObject);
            for (int i = 0; i < stages.Length; i++)
            {
                loose[stages[i]].sharedMaterial = i == 0 || i == 3 ? pane : lit;
                loose[stages[i]].gameObject.SetActive(i == 0);
            }
            foreman.halo = NadirLight(enemy.transform, new Vector3(0f, 2.9f, 0.5f), 7.5f, 2.3f, new Color(1f, 0.24f, 0.2f), "Halo");
            Transform beam = BuildKit.NewObject("Facho", enemy.transform, Layers.enemy).transform;
            foreman.beamShell = BuildKit.AddMesh(beam.gameObject, BeamCone(11f), BeamMaterial(), false);
            beam.localScale = Vector3.one * foreman.beamRange;
            foreman.beam = beam;
            var spot = BuildKit.NewObject("LuzDoFacho", enemy.transform).AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 14f;
            spot.spotAngle = 27f;
            spot.innerSpotAngle = 13f;
            spot.color = new Color(1f, 0.42f, 0.36f);
            spot.intensity = 60f;
            spot.shadows = LightShadows.None;
            foreman.beamLight = spot;
            Vector3 chest = RestOf(enemy, bones["peito"]);
            foreman.smoke = ForemanSmoke(bones["peito"], new Vector3(-0.3f, 2.92f, -0.55f) - chest, false);
            foreman.steam = ForemanSmoke(bones["peito"], new Vector3(-0.3f, 2.92f, -0.55f) - chest, true);
            foreman.ballVfx = BallBreakVfx();
            foreman.slamVfx = ForemanSlamVfx();
            foreman.liftVfx = ForemanLiftVfx();
            foreman.roofVfx = ForemanRoofVfx();
            foreman.sparkVfx = ForemanSparkVfx();
            foreman.glassVfx = ForemanGlassVfx();
            foreman.fallVfx = ForemanFallVfx();
            foreman.ballPrefab = LobPiece("CapatazBola", "carga", foreman.ballVfx, SfxId.ForemanSlam, 1.05f, 1.3f);
            foreman.rockPrefab = LobPiece("CapatazPedraTeto", "teto", ForemanRockVfx(), SfxId.RockBreak, 0.85f, 0.8f);
            SaveEnemy(enemy, "Capataz");
        }

        static Material BeamMaterial()
        {
            var material = new Material(Shader.Find("Ilhado/MoleBeam")) { name = "CapatazFacho" };
            material.SetColor("_Color", new Color(1.1f, 0.26f, 0.24f, 1f));
            material.SetFloat("_Edge", 1.7f);
            material.SetFloat("_Softness", 0.5f);
            material.SetFloat("_Drift", 0.7f);
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/CapatazFacho.mat");
        }
    }
}
