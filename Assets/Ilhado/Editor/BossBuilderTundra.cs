using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class BossBuilderTundra
    {
        const string meshFolder = AssetPaths.meshes + "/Bosses/Tundra";
        const string localFolder = AssetPaths.localPrefabs + "/Bosses/Tundra";
        const string netFolder = AssetPaths.netPrefabs + "/Bosses";
        const string extrasFolder = AssetPaths.netPrefabs + "/Bosses/Extras";
        const string ghostMaterialPath = AssetPaths.materials + "/Bosses/TundraFantasma.mat";
        const float wolfScale = 0.75f;

        static readonly List<Renderer> glows = new List<Renderer>();
        static Material lit;
        static Material glow;
        static Material particle;
        static Material ghost;

        public static void Run()
        {
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            ghost = BuildGhostMaterial();
            if (lit == null || glow == null || particle == null || ghost == null)
            {
                Debug.LogError("[Builder] Chefes da Tundra: materiais da paleta ausentes; rode o ArtBuilder antes.");
                return;
            }
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(localFolder);
            BuildKit.EnsureFolder(netFolder);
            BuildKit.EnsureFolder(extrasFolder);
            BuildYeti();
            BuildLobo();
            BuildGolem();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Chefes da Tundra: Yeti Titã, Lobo Alfa Fantasma e Golem de Gelo prontos.");
        }

        static Material BuildGhostMaterial()
        {
            Material source = BuildKit.Load<Material>(AssetPaths.ghostValidMaterial);
            if (source == null) return null;
            var material = new Material(source) { name = "TundraFantasma" };
            material.SetColor("_BaseColor", new Color(0.62f, 0.86f, 1f, 0.38f));
            return BuildKit.SaveAsset(material, ghostMaterialPath);
        }

        static void BuildYeti()
        {
            glows.Clear();
            BlenderModel model = BossShapes.Load("yeti_tita");
            GameObject root = NewBoss("YetiTita");
            YetiTita yeti = root.AddComponent<YetiTita>();
            Transform rig = BuildKit.NewObject("Rig", root.transform, Layers.boss).transform;
            Transform visual = BuildKit.NewObject("Visual", rig, Layers.boss).transform;
            var hipsPivot = new Vector3(0f, 4.3f, 0f);
            var torsoPivot = new Vector3(0f, 4.8f, 0f);
            var headPivot = new Vector3(0f, 10.4f, 1.4f);
            var jawPivot = new Vector3(0f, 11f, 2.6f);

            Transform hips = Node("Quadril", visual, hipsPivot, Vector3.zero);
            Dress(hips, model, "Quadril", "YetiQuadril");

            Transform torso = Node("Tronco", hips, torsoPivot, hipsPivot);
            Dress(torso, model, "Tronco", "YetiTronco");

            Transform head = Node("Cabeca", torso, headPivot, torsoPivot);
            Dress(head, model, "Cabeca", "YetiCabeca");

            Transform jaw = Node("Mandibula", head, jawPivot, headPivot);
            Dress(jaw, model, "Mandibula", "YetiMandibula");

            Transform breathNode = Node("Sopro", head, new Vector3(0f, 11f, 4.3f), headPivot);
            ParticleSystem breath = Looping(breathNode.gameObject, 110f, 1.1f, 21f, 1.3f);
            Paint(breath, Swatch.Frost, Swatch.White, -0.05f);
            Cone(breath, 13f, 0.7f, false);
            BossPuffs.Dress(breath, Swatch.Frost, Swatch.White, 0.7f);
            SetEmission(breath, false);

            var arms = new Transform[2];
            var forearms = new Transform[2];
            var legs = new Transform[2];
            var feet = new Transform[2];
            Transform hand = null;
            Transform held = null;
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                int index = side < 0 ? 0 : 1;
                string label = side < 0 ? "Esquerdo" : "Direito";
                var shoulder = new Vector3(s * 4.7f, 9.5f, 0.4f);
                var elbow = new Vector3(s * 5.7f, 6f, 1f);
                var hip = new Vector3(s * 2.3f, 4.2f, 0f);

                arms[index] = Node("Braco" + label, torso, shoulder, torsoPivot);
                Dress(arms[index], model, "Braco" + label, "YetiBraco" + label);

                forearms[index] = Node("Antebraco" + label, arms[index], elbow, shoulder);
                Dress(forearms[index], model, "Antebraco" + label, "YetiAntebraco" + label);

                legs[index] = Node("Perna" + label, hips, hip, hipsPivot);
                Dress(legs[index], model, "Perna" + label, "YetiPerna" + label);
                feet[index] = Node("Pe" + label, legs[index], new Vector3(s * 2.5f, 0.4f, 0.1f), hip);
                Dress(feet[index], model, "Pe" + label, "YetiPe" + label);

                if (side < 0) continue;
                hand = Node("Mao", forearms[index], new Vector3(s * 5.9f, 2f, 1.75f), elbow);
                held = Node("BolaNaMao", forearms[index], new Vector3(s * 5.5f, 1.5f, 2.4f), elbow);
                Dress(held, model, "BolaNaMao", "YetiBolaNaMao");
                held.gameObject.SetActive(false);
            }

            GameObject hitbox = Hitbox(root);
            AddBox(hitbox, new Vector3(0f, 7.6f, 0.3f), new Vector3(9f, 7.5f, 6.5f));
            AddBox(hitbox, new Vector3(0f, 2.3f, 0.3f), new Vector3(7.4f, 4.6f, 3.6f));
            AddSphere(hitbox, new Vector3(0f, 12f, 2.4f), 2.3f);

            GameObject snowball = BuildKit.NewObject("YetiBolaRolante");
            Dress(snowball.transform, model, "BolaRolante", "YetiBolaRolante");
            GameObject trail = BuildKit.NewObject("Rastro", snowball.transform);
            ParticleSystem trailSystem = Looping(trail, 0f, 0.9f, 1.6f, 0.8f);
            Paint(trailSystem, Swatch.Snow, Swatch.SnowShadow, 0.3f);
            ParticleSystem.EmissionModule trailEmission = trailSystem.emission;
            trailEmission.rateOverDistance = 2.5f;
            ParticleSystem.ShapeModule trailShape = trailSystem.shape;
            trailShape.shapeType = ParticleSystemShapeType.Sphere;
            trailShape.radius = 0.9f;
            BossPuffs.Dress(trailSystem, Swatch.Snow, Swatch.SnowShadow);

            GameObject icicle = BuildKit.NewObject("YetiEstalactite");
            BossShapes.Dress(icicle, model, "Estalactite", meshFolder + "/YetiEstalactite");

            GameObject burst = BuildKit.NewObject("YetiNeveExplosao");
            Shape(Burst(burst, 40, 1.2f, 10f, 1f), Swatch.Snow, Swatch.SnowShadow, 1.4f, 65f, 1.5f);
            Shape(Burst(Child(burst, "Nuvem"), 14, 1.5f, 3f, 2.6f), Swatch.White, Swatch.Smoke, -0.05f, 85f, 2f);
            Shape(Burst(Child(burst, "Gelo"), 12, 0.9f, 8f, 0.5f), Swatch.Ice, Swatch.Frost, 2f, 50f, 0.8f);

            GameObject shatter = BuildKit.NewObject("YetiGeloQuebra");
            Shape(Burst(shatter, 22, 0.8f, 8f, 0.5f), Swatch.Ice, Swatch.Frost, 2.2f, 70f, 0.6f);
            Shape(Burst(Child(shatter, "Nevoa"), 8, 1f, 2f, 1.6f), Swatch.Frost, Swatch.White, -0.1f, 85f, 1f);

            GameObject blast = BuildKit.NewObject("YetiRugido");
            Ring(Burst(blast, 70, 1.1f, 16f, 2f), Swatch.Frost, Swatch.White, 1.5f);
            Shape(Burst(Child(blast, "Faiscas"), 24, 0.9f, 9f, 0.4f), Swatch.Crystal, Swatch.White, -0.3f, 85f, 2f);

            GameObject step = BuildKit.NewObject("YetiPasso");
            Shape(Burst(step, 12, 0.7f, 3.5f, 1f), Swatch.Snow, Swatch.SnowShadow, 0.5f, 85f, 1f);

            GameObject death = BuildKit.NewObject("YetiMorte");
            Shape(Burst(death, 80, 1.6f, 14f, 1.4f), Swatch.Snow, Swatch.YetiFur, 1.2f, 80f, 3f);
            Shape(Burst(Child(death, "Gelo"), 30, 1.3f, 10f, 0.7f), Swatch.Ice, Swatch.Crystal, 1.6f, 70f, 2f);
            Shape(Burst(Child(death, "Nuvem"), 20, 2f, 4f, 4f), Swatch.White, Swatch.Smoke, -0.05f, 88f, 3f);

            yeti.fx = new[] { SaveVfx(burst, 1.6f), SaveVfx(shatter, 1.1f), SaveVfx(blast, 1.4f), SaveVfx(step, 0.8f), SaveVfx(death, 2.5f) };
            yeti.rollingSnowballPrefab = BuildKit.SavePrefab(snowball, localFolder + "/YetiBolaRolante.prefab");
            yeti.iciclePrefab = BuildKit.SavePrefab(icicle, localFolder + "/YetiEstalactite.prefab");
            Configure(yeti, "yeti_tita", "Yeti Titã", 6200f, 29f);
            yeti.moveSpeed = 4.6f;
            yeti.turnSpeed = 95f;
            yeti.radius = 4.6f;
            yeti.height = 14.3f;
            yeti.contactPush = 7f;
            yeti.strideLength = 3.8f;
            yeti.headCenter = new Vector3(0f, 12f, 2.6f);
            yeti.headRadius = 2.3f;
            yeti.roarSound = SfxId.BossRoar;
            yeti.roarPitch = 0.75f;
            yeti.deathFxIndex = 4;
            yeti.rig = rig;
            yeti.visual = visual;
            yeti.hips = hips;
            yeti.torso = torso;
            yeti.head = head;
            yeti.jaw = jaw;
            yeti.armLeft = arms[0];
            yeti.armRight = arms[1];
            yeti.forearmLeft = forearms[0];
            yeti.forearmRight = forearms[1];
            yeti.legLeft = legs[0];
            yeti.legRight = legs[1];
            yeti.footLeft = feet[0];
            yeti.footRight = feet[1];
            yeti.handRight = hand;
            yeti.heldSnowball = held;
            yeti.breath = breath;
            var sway = new List<BossSway.Piece>();
            BossShapes.Loose(sway, forearms[0], new Vector3(-5.7f, 6f, 1f), model, "Corrente", meshFolder + "/YetiCorrente", new BossSway.Piece { swing = new Vector3(12f, 0f, 9f), speed = 2.4f });
            BossShapes.Sway(yeti, sway);
            yeti.glowRenderers = glows.ToArray();
            BuildKit.SavePrefab(root, netFolder + "/YetiTita.prefab");
        }

        static void BuildLobo()
        {
            glows.Clear();
            BlenderModel model = BossShapes.Load("lobo_alfa");
            GameObject root = NewBoss("LoboAlfa");
            LoboAlfa wolf = root.AddComponent<LoboAlfa>();
            Transform rig = BuildKit.NewObject("Rig", root.transform, Layers.boss).transform;
            Transform visual = BuildKit.NewObject("Visual", rig, Layers.boss).transform;
            visual.localScale = Vector3.one * wolfScale;
            var bodyPivot = new Vector3(0f, 5.4f, 0f);
            var headPivot = new Vector3(0f, 6.8f, 3.6f);
            var jawPivot = new Vector3(0f, 6.85f, 5.2f);
            var tailPivot = new Vector3(0f, 6f, -4.4f);
            var tipPivot = new Vector3(0f, 6.3f, -6.9f);

            Transform body = Node("Corpo", visual, bodyPivot, Vector3.zero);
            Dress(body, model, "Corpo", "LoboCorpo");

            Transform head = Node("Cabeca", body, headPivot, bodyPivot);
            Dress(head, model, "Cabeca", "LoboCabeca");

            Transform jaw = Node("Mandibula", head, jawPivot, headPivot);
            Dress(jaw, model, "Mandibula", "LoboMandibula");

            Transform tail = Node("Cauda", body, tailPivot, bodyPivot);
            Dress(tail, model, "Cauda", "LoboCauda");

            Transform tip = Node("PontaCauda", tail, tipPivot, tailPivot);
            Dress(tip, model, "PontaCauda", "LoboPontaCauda");

            var upper = new Transform[4];
            var lower = new Transform[4];
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                int index = side < 0 ? 0 : 1;
                string label = side < 0 ? "Esquerda" : "Direita";
                Vector3 front = WolfFrontPivot(s);
                Vector3 elbow = WolfElbow(s);
                Vector3 hind = WolfHindPivot(s);
                Vector3 hock = WolfHock(s);

                upper[index] = Node("PataFrente" + label, body, front, bodyPivot);
                Dress(upper[index], model, "PataFrente" + label, "LoboPataFrente" + label);
                lower[index] = Node("CanelaFrente" + label, upper[index], elbow, front);
                Dress(lower[index], model, "CanelaFrente" + label, "LoboCanelaFrente" + label);

                upper[index + 2] = Node("PataTras" + label, body, hind, bodyPivot);
                Dress(upper[index + 2], model, "PataTras" + label, "LoboPataTras" + label);
                lower[index + 2] = Node("CanelaTras" + label, upper[index + 2], hock, hind);
                Dress(lower[index + 2], model, "CanelaTras" + label, "LoboCanelaTras" + label);
            }

            Transform wispNode = Node("Espiritos", body, new Vector3(0f, 5.6f, -0.4f), bodyPivot);
            ParticleSystem wisps = Looping(wispNode.gameObject, 14f, 1.4f, 0.5f, 1.1f);
            Paint(wisps, Swatch.GhostBlue, Swatch.Frost, -0.12f);
            ParticleSystem.ShapeModule wispShape = wisps.shape;
            wispShape.shapeType = ParticleSystemShapeType.Box;
            wispShape.scale = new Vector3(3.6f, 3.6f, 9f);
            BossPuffs.Dress(wisps, Swatch.GhostBlue, Swatch.Frost, 0.28f);

            GameObject hitbox = Hitbox(root);
            AddBox(hitbox, new Vector3(0f, 4.2f, -0.2f), new Vector3(3f, 3.5f, 7.6f));
            AddBox(hitbox, new Vector3(0f, 5.5f, 4.4f), new Vector3(1.9f, 1.9f, 2.8f));
            AddBox(hitbox, new Vector3(0f, 1.3f, -0.1f), new Vector3(2.6f, 2.6f, 6.2f));

            GameObject echo = BuildKit.NewObject("LoboEco");
            BuildKit.AddMesh(echo, BossShapes.Save(model, "Eco", meshFolder + "/LoboEco"), ghost, false);

            GameObject puff = BuildKit.NewObject("LoboFumaca");
            Shape(Burst(puff, 24, 1.1f, 5f, 1.4f), Swatch.GhostBlue, Swatch.White, -0.3f, 80f, 1.2f);
            Shape(Burst(Child(puff, "Faiscas"), 10, 0.9f, 7f, 0.35f), Swatch.Crystal, Swatch.Frost, -0.5f, 80f, 1f);

            GameObject howl = BuildKit.NewObject("LoboUivo");
            ParticleSystem howlRing = Burst(howl, 60, 1.2f, 10f, 1.2f);
            Ring(howlRing, Swatch.GhostBlue, Swatch.Frost, 1f);
            Local(howlRing);
            ParticleSystem howlSparks = Burst(Child(howl, "Faiscas"), 30, 1.2f, 9f, 0.3f);
            Ring(howlSparks, Swatch.Crystal, Swatch.White, 0.8f);
            Local(howlSparks);

            GameObject impact = BuildKit.NewObject("LoboImpacto");
            Shape(Burst(impact, 28, 0.9f, 10f, 0.9f), Swatch.Snow, Swatch.SnowShadow, 1.5f, 55f, 1f);
            Shape(Burst(Child(impact, "Fantasma"), 12, 1f, 4f, 1.3f), Swatch.GhostBlue, Swatch.Frost, -0.2f, 80f, 1f);

            GameObject step = BuildKit.NewObject("LoboPasso");
            Shape(Burst(step, 9, 0.6f, 3f, 0.8f), Swatch.Snow, Swatch.SnowShadow, 0.6f, 85f, 0.6f);

            GameObject death = BuildKit.NewObject("LoboMorte");
            Shape(Burst(death, 70, 2f, 9f, 1.4f), Swatch.GhostBlue, Swatch.Frost, -0.4f, 85f, 3f);
            Shape(Burst(Child(death, "Faiscas"), 30, 1.6f, 12f, 0.4f), Swatch.Crystal, Swatch.White, -0.6f, 85f, 2f);
            Shape(Burst(Child(death, "Neve"), 30, 1.2f, 8f, 0.9f), Swatch.Snow, Swatch.SnowShadow, 1.4f, 70f, 2f);

            wolf.fx = new[] { SaveVfx(puff, 1.2f), SaveVfx(howl, 1.6f), SaveVfx(impact, 1.1f), SaveVfx(step, 0.7f), SaveVfx(death, 2.5f) };
            wolf.afterimagePrefab = BuildKit.SavePrefab(echo, localFolder + "/LoboEco.prefab");
            Configure(wolf, "lobo_alfa", "Lobo Alfa Fantasma", 4800f, 28f);
            wolf.moveSpeed = 10f;
            wolf.strideLength = 13f;
            wolf.turnSpeed = 200f;
            wolf.radius = 3.2f;
            wolf.height = 6.5f;
            wolf.contactPush = 6f;
            wolf.maxSummons = 3;
            wolf.headCenter = new Vector3(0f, 5.6f, 4.4f);
            wolf.headRadius = 1.3f;
            wolf.roarSound = SfxId.WolfHowl;
            wolf.roarPitch = 0.5f;
            wolf.roarDuration = 2f;
            wolf.deathFxIndex = 4;
            wolf.rig = rig;
            wolf.visual = visual;
            wolf.body = body;
            wolf.head = head;
            wolf.jaw = jaw;
            wolf.tail = tail;
            wolf.tailTip = tip;
            wolf.legFrontLeft = upper[0];
            wolf.legFrontRight = upper[1];
            wolf.legBackLeft = upper[2];
            wolf.legBackRight = upper[3];
            wolf.shinFrontLeft = lower[0];
            wolf.shinFrontRight = lower[1];
            wolf.shinBackLeft = lower[2];
            wolf.shinBackRight = lower[3];
            wolf.wisps = wisps;
            wolf.mouthOffset = new Vector3(0f, 6.9f, 7.4f) * wolfScale;
            var sway = new List<BossSway.Piece>();
            for (int i = 0; i < 3; i++) BossShapes.Loose(sway, body, bodyPivot, model, "Juba" + i, meshFolder + "/LoboJuba" + i, new BossSway.Piece { swing = new Vector3(2.5f, 3f, 1.5f), pulse = 0.05f, speed = 5.5f, delay = i * 0.8f }, glows);
            BossShapes.Loose(sway, tip, tipPivot, model, "ChamaCauda", meshFolder + "/LoboChamaCauda", new BossSway.Piece { swing = new Vector3(5f, 7f, 4f), pulse = 0.07f, speed = 6.5f }, glows);
            BossShapes.Sway(wolf, sway);
            wolf.glowRenderers = glows.ToArray();
            BuildKit.SavePrefab(root, netFolder + "/LoboAlfa.prefab");
        }

        static Vector3 WolfFrontPivot(float s) => new Vector3(s * 1.35f, 5.4f, 2.4f);

        static Vector3 WolfElbow(float s) => new Vector3(s * 1.45f, 3f, 2.6f);

        static Vector3 WolfHindPivot(float s) => new Vector3(s * 1.35f, 5.4f, -3f);

        static Vector3 WolfHock(float s) => new Vector3(s * 1.45f, 2.4f, -3.9f);

        static void BuildGolem()
        {
            glows.Clear();
            BlenderModel model = BossShapes.Load("golem_gelo");
            GameObject crystalPrefab = BuildCrystal(model);
            glows.Clear();
            GameObject root = NewBoss("GolemGelo");
            GolemGelo golem = root.AddComponent<GolemGelo>();
            Transform rig = BuildKit.NewObject("Rig", root.transform, Layers.boss).transform;
            Transform visual = BuildKit.NewObject("Visual", rig, Layers.boss).transform;
            var hipsPivot = new Vector3(0f, 6.4f, 0f);
            var torsoPivot = new Vector3(0f, 7.2f, 0f);
            var headPivot = new Vector3(0f, 15f, 1.2f);
            var corePosition = new Vector3(0f, 11.4f, 3.4f);

            Transform hips = Node("Quadril", visual, hipsPivot, Vector3.zero);
            Dress(hips, model, "Quadril", "GolemQuadril");

            Transform torso = Node("Tronco", hips, torsoPivot, hipsPivot);
            Dress(torso, model, "Tronco", "GolemTronco");
            Transform core = Node("Nucleo", torso, corePosition, torsoPivot);

            Transform head = Node("Cabeca", torso, headPivot, torsoPivot);
            Dress(head, model, "Cabeca", "GolemCabeca");

            var arms = new Transform[2];
            var forearms = new Transform[2];
            var legs = new Transform[2];
            var feet = new Transform[2];
            Transform emitter = null;
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                int index = side < 0 ? 0 : 1;
                string label = side < 0 ? "Esquerdo" : "Direito";
                var shoulder = new Vector3(s * 5.8f, 13.6f, 0.2f);
                var elbow = new Vector3(s * 6.8f, 9.6f, 0.6f);
                var hip = new Vector3(s * 2.5f, 6f, 0f);

                arms[index] = Node("Braco" + label, torso, shoulder, torsoPivot);
                Dress(arms[index], model, "Braco" + label, "GolemBraco" + label);

                forearms[index] = Node("Antebraco" + label, arms[index], elbow, shoulder);
                Dress(forearms[index], model, "Antebraco" + label, "GolemAntebraco" + label);

                legs[index] = Node("Perna" + label, hips, hip, hipsPivot);
                Dress(legs[index], model, "Perna" + label, "GolemPerna" + label);
                feet[index] = Node("Pe" + label, legs[index], new Vector3(s * 2.75f, 0.4f, 0.1f), hip);
                Dress(feet[index], model, "Pe" + label, "GolemPe" + label);
                if (side > 0) emitter = Node("Emissor", forearms[index], new Vector3(s * 6.9f, 4.2f, 3.3f), elbow);
            }
            Renderer[] bodyGlows = glows.ToArray();

            var beamKit = new MeshKit();
            beamKit.matrix = Matrix4x4.Rotate(Quaternion.Euler(90f, 0f, 0f));
            beamKit.Prism(Vector3.zero, 0.5f, 0.5f, 1f, 6, Swatch.Frost);
            Mesh beamMesh = SaveMesh(beamKit, "GolemRaio");
            GameObject beam = BuildKit.NewObject("Raio", root.transform, Layers.boss);
            BuildKit.AddMesh(beam, beamMesh, glow, false);
            GameObject beamGround = BuildKit.NewObject("RaioChao", root.transform, Layers.boss);
            BuildKit.AddMesh(beamGround, beamMesh, glow, false);
            GameObject sprayNode = BuildKit.NewObject("Respingo", root.transform, Layers.boss);
            ParticleSystem spray = Looping(sprayNode, 60f, 0.6f, 7f, 0.8f);
            Paint(spray, Swatch.Frost, Swatch.White, 0.8f);
            Cone(spray, 45f, 1f, true);
            BossPuffs.Dress(spray, Swatch.Frost, Swatch.White, 0.7f);
            SetEmission(spray, false);

            GameObject shieldNode = BuildKit.NewObject("Escudo", root.transform, Layers.boss);
            shieldNode.transform.localPosition = new Vector3(0f, 9.5f, 0.5f);
            var shieldKit = new MeshKit();
            shieldKit.Blob(Vector3.zero, Vector3.one, 2, 0f, 1, Swatch.White);
            MeshRenderer shieldRenderer = BuildKit.AddMesh(shieldNode, SaveMesh(shieldKit, "GolemEscudo"), ghost, false);

            GameObject hitbox = Hitbox(root);
            AddBox(hitbox, new Vector3(0f, 11.6f, 0.2f), new Vector3(10.5f, 8.6f, 6.4f));
            AddBox(hitbox, new Vector3(0f, 16.1f, 1.8f), new Vector3(3.2f, 2.8f, 3f));
            AddBox(hitbox, new Vector3(0f, 3.4f, 0.4f), new Vector3(8.4f, 6.8f, 4.6f));

            GameObject stomp = BuildKit.NewObject("GolemImpacto");
            Shape(Burst(stomp, 36, 1.2f, 12f, 0.9f), Swatch.Ice, Swatch.IceDark, 2.2f, 60f, 1.5f);
            Shape(Burst(Child(stomp, "Nuvem"), 18, 1.6f, 4f, 2.8f), Swatch.Snow, Swatch.SnowShadow, -0.05f, 88f, 2.5f);
            Shape(Burst(Child(stomp, "Pedras"), 10, 1.2f, 9f, 1f), Swatch.TundraRock, Swatch.RockDark, 2.5f, 55f, 1f);

            GameObject shatter = BuildKit.NewObject("GolemCristalQuebra");
            Shape(Burst(shatter, 30, 1f, 10f, 0.6f), Swatch.Crystal, Swatch.Ice, 1.6f, 80f, 1f);
            Shape(Burst(Child(shatter, "Nevoa"), 12, 1.2f, 2f, 2f), Swatch.Frost, Swatch.White, -0.1f, 88f, 1.5f);

            GameObject step = BuildKit.NewObject("GolemPasso");
            Shape(Burst(step, 14, 0.8f, 4f, 1.3f), Swatch.Snow, Swatch.SnowShadow, 0.4f, 85f, 1.5f);
            Shape(Burst(Child(step, "Gelo"), 6, 0.7f, 5f, 0.4f), Swatch.Ice, Swatch.Frost, 2f, 60f, 1f);

            GameObject death = BuildKit.NewObject("GolemMorte");
            Shape(Burst(death, 90, 2f, 15f, 1.1f), Swatch.Ice, Swatch.Crystal, 1.8f, 85f, 4f);
            Shape(Burst(Child(death, "Pedras"), 40, 1.8f, 10f, 1.3f), Swatch.TundraRock, Swatch.RockDark, 2.5f, 75f, 3f);
            Shape(Burst(Child(death, "Nuvem"), 30, 2.4f, 4f, 4.5f), Swatch.Snow, Swatch.White, -0.05f, 88f, 4f);

            golem.fx = new[] { SaveVfx(stomp, 1.6f), BuildPillar(model), SaveVfx(shatter, 1.3f), SaveVfx(step, 0.9f), SaveVfx(death, 3f) };
            golem.crystalPrefab = crystalPrefab;
            Configure(golem, "golem_gelo", "Golem de Gelo", 5400f, 31f);
            golem.moveSpeed = 3f;
            golem.turnSpeed = 50f;
            golem.radius = 5.5f;
            golem.height = 18.5f;
            golem.contactPush = 7f;
            golem.strideLength = 4.6f;
            golem.maxSummons = 6;
            golem.headCenter = new Vector3(0f, 16.1f, 2f);
            golem.headRadius = 1.8f;
            golem.roarSound = SfxId.BossRoar;
            golem.roarPitch = 0.5f;
            golem.deathFxIndex = 4;
            golem.deathDuration = 6f;
            golem.rig = rig;
            golem.visual = visual;
            golem.hips = hips;
            golem.torso = torso;
            golem.head = head;
            golem.armLeft = arms[0];
            golem.armRight = arms[1];
            golem.forearmLeft = forearms[0];
            golem.forearmRight = forearms[1];
            golem.legLeft = legs[0];
            golem.legRight = legs[1];
            golem.footLeft = feet[0];
            golem.footRight = feet[1];
            golem.emitter = emitter;
            golem.core = core;
            golem.coreOffset = corePosition;
            golem.beam = beam.transform;
            golem.beamGround = beamGround.transform;
            golem.beamSpray = spray;
            golem.shield = shieldNode.transform;
            golem.shieldRenderer = shieldRenderer;
            var sway = new List<BossSway.Piece>();
            BossShapes.Loose(sway, torso, torsoPivot, model, "Estandarte", meshFolder + "/GolemEstandarte", new BossSway.Piece { swing = new Vector3(4f, 0f, 3f), speed = 2f });
            BossShapes.Sway(golem, sway);
            golem.glowRenderers = bodyGlows;
            BuildKit.SavePrefab(root, netFolder + "/GolemGelo.prefab");
        }

        static GameObject BuildPillar(BlenderModel model)
        {
            GameObject root = BuildKit.NewObject("GolemPilar");
            BossShapes.Dress(root, model, "PilarBase", meshFolder + "/GolemPilarBase");
            GameObject body = BossShapes.Bone("Corpo", root.transform, Vector3.zero, model, "Pilar", meshFolder + "/GolemPilar");
            GameObject shards = BuildKit.NewObject("Estilhacos", root.transform);
            ParticleSystem burst = Burst(shards, 26, 0.9f, 11f, 0.6f);
            Shape(burst, Swatch.Ice, Swatch.Frost, 2f, 35f, 1.4f);
            GameObject dust = BuildKit.NewObject("Neve", root.transform);
            ParticleSystem cloud = Burst(dust, 12, 1.2f, 4f, 2f);
            Shape(cloud, Swatch.Snow, Swatch.SnowShadow, 0.1f, 88f, 2f);
            BossSpike spike = root.AddComponent<BossSpike>();
            spike.body = body.transform;
            spike.bursts = new[] { burst, cloud };
            spike.depth = 8.6f;
            spike.riseTime = 0.14f;
            spike.holdTime = 1.5f;
            spike.sinkTime = 0.55f;
            spike.wobble = 4f;
            return BuildKit.SavePrefab(root, localFolder + "/GolemPilar.prefab");
        }

        static GameObject BuildCrystal(BlenderModel model)
        {
            GameObject root = BuildKit.NewObject("CristalGolem", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            GolemCrystal crystal = root.AddComponent<GolemCrystal>();
            CapsuleCollider capsule = root.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0f, 2.3f, 0f);
            capsule.radius = 1.35f;
            capsule.height = 4.8f;
            GameObject stand = BuildKit.NewObject("Base", root.transform, Layers.boss);
            BossShapes.Dress(stand, model, "CristalBase", meshFolder + "/CristalGolemBase");
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.boss);
            var shines = new List<Renderer>();
            BossShapes.Dress(visual, model, "CristalGolem", meshFolder + "/CristalGolem", shines);
            GameObject origin = BuildKit.NewObject("OrigemCorrente", root.transform, Layers.boss);
            origin.transform.localPosition = new Vector3(0f, 3.8f, 0f);
            GameObject tether = BuildKit.NewObject("Corrente", root.transform, Layers.boss);
            var line = new MeshKit();
            line.matrix = Matrix4x4.Rotate(Quaternion.Euler(90f, 0f, 0f));
            line.Prism(Vector3.zero, 0.5f, 0.5f, 1f, 5, Swatch.GhostBlue);
            BuildKit.AddMesh(tether, SaveMesh(line, "CristalGolemCorrente"), glow, false);
            tether.SetActive(false);
            crystal.visual = visual.transform;
            crystal.tether = tether.transform;
            crystal.tetherOrigin = origin.transform;
            crystal.glowRenderers = shines.ToArray();
            return BuildKit.SavePrefab(root, extrasFolder + "/CristalGolem.prefab");
        }

        static GameObject NewBoss(string name)
        {
            GameObject root = BuildKit.NewObject(name, null, Layers.boss);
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
            sync.UseHalfFloatPrecision = false;
            sync.UseUnreliableDeltas = false;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.3f;
            return root;
        }

        static void Configure(BossBase boss, string id, string displayName, float health, float damage)
        {
            boss.bossId = id;
            boss.displayName = displayName;
            boss.relicItemId = "reliquia_" + id;
            boss.chestTitle = "Baú do " + displayName;
            boss.baseHealth = health;
            boss.baseDamage = damage;
            boss.aggroRange = 90f;
            boss.leashRange = 150f;
            boss.phaseTwoAt = 0.5f;
        }

        static GameObject Hitbox(GameObject root)
        {
            GameObject hitbox = BuildKit.NewObject("Hitbox", root.transform, Layers.boss);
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

        static void AddSphere(GameObject target, Vector3 center, float radius)
        {
            SphereCollider sphere = target.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
        }

        static Transform Node(string name, Transform parent, Vector3 pivot, Vector3 parentPivot)
        {
            Transform node = BuildKit.NewObject(name, parent, Layers.boss).transform;
            node.localPosition = pivot - parentPivot;
            return node;
        }

        static void Dress(Transform node, BlenderModel model, string part, string meshName) => BossShapes.Dress(node.gameObject, model, part, meshFolder + "/" + meshName, glows);

        static Mesh SaveMesh(MeshKit kit, string name) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static GameObject Child(GameObject parent, string name) => BuildKit.NewObject(name, parent.transform);

        static ParticleSystem Burst(GameObject host, int count, float lifetime, float speed, float size) => BuildKit.AddBurstParticles(host, particle, count, lifetime, speed, size);

        static void Shape(ParticleSystem system, Swatch light, Swatch dark, float gravity, float cone, float radius)
        {
            Paint(system, light, dark, gravity);
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = cone;
            shape.radius = radius;
            BossPuffs.Dress(system, light, dark);
        }

        static void Ring(ParticleSystem system, Swatch light, Swatch dark, float radius)
        {
            Paint(system, light, dark, 0f);
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.radius = radius;
            shape.radiusThickness = 0f;
            shape.arc = 360f;
            BossPuffs.Dress(system, light, dark);
        }

        static void Local(ParticleSystem system)
        {
            ParticleSystem.MainModule main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
        }

        static void Paint(ParticleSystem system, Swatch light, Swatch dark, float gravity)
        {
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.gravityModifier = gravity;
        }

        static void Cone(ParticleSystem system, float angle, float radius, bool upward)
        {
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = upward ? new Vector3(-90f, 0f, 0f) : Vector3.zero;
            shape.angle = angle;
            shape.radius = radius;
        }

        static ParticleSystem Looping(GameObject host, float rate, float lifetime, float speed, float size)
        {
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = true;
            main.loop = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.75f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.7f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = Mathf.Max(64, Mathf.CeilToInt(rate * lifetime * 3f));
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = true;
            emission.rateOverTime = rate;
            var renderer = host.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particle;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return system;
        }

        static void SetEmission(ParticleSystem system, bool enabled)
        {
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = enabled;
        }

        static GameObject SaveVfx(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, localFolder + "/" + root.name + ".prefab");
        }
    }
}
