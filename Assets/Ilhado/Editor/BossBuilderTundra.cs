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
            GameObject root = NewBoss("YetiTita");
            YetiTita yeti = root.AddComponent<YetiTita>();
            Transform rig = BuildKit.NewObject("Rig", root.transform, Layers.boss).transform;
            Transform visual = BuildKit.NewObject("Visual", rig, Layers.boss).transform;
            var hipsPivot = new Vector3(0f, 4.3f, 0f);
            var torsoPivot = new Vector3(0f, 4.8f, 0f);
            var headPivot = new Vector3(0f, 10.4f, 1.4f);
            var jawPivot = new Vector3(0f, 11f, 2.6f);

            Transform hips = Node("Quadril", visual, hipsPivot, Vector3.zero);
            MeshKit hipsKit = At(hipsPivot);
            hipsKit.Blob(new Vector3(0f, 4.6f, -0.1f), new Vector3(3.4f, 1.6f, 2.6f), 1, 0.06f, 360, Swatch.YetiFur);
            Dress(hips, hipsKit, null, "YetiQuadril");

            Transform torso = Node("Tronco", hips, torsoPivot, hipsPivot);
            MeshKit torsoKit = At(torsoPivot);
            MeshKit torsoShine = At(torsoPivot);
            YetiTorso(torsoKit, torsoShine);
            Dress(torso, torsoKit, torsoShine, "YetiTronco");

            Transform head = Node("Cabeca", torso, headPivot, torsoPivot);
            MeshKit headKit = At(headPivot);
            MeshKit headShine = At(headPivot);
            YetiHead(headKit, headShine);
            Dress(head, headKit, headShine, "YetiCabeca");

            Transform jaw = Node("Mandibula", head, jawPivot, headPivot);
            MeshKit jawKit = At(jawPivot);
            MeshKit jawShine = At(jawPivot);
            YetiJaw(jawKit, jawShine);
            Dress(jaw, jawKit, jawShine, "YetiMandibula");

            Transform breathNode = Node("Sopro", head, new Vector3(0f, 11f, 4.3f), headPivot);
            ParticleSystem breath = Looping(breathNode.gameObject, 110f, 1.1f, 21f, 1.3f);
            Paint(breath, Swatch.Frost, Swatch.White, -0.05f);
            Cone(breath, 13f, 0.7f, false);
            Grow(breath, 0.5f, 1.8f);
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
                MeshKit armKit = At(shoulder);
                YetiArm(armKit, s);
                Dress(arms[index], armKit, null, "YetiBraco" + label);

                forearms[index] = Node("Antebraco" + label, arms[index], elbow, shoulder);
                MeshKit forearmKit = At(elbow);
                YetiForearm(forearmKit, s);
                Dress(forearms[index], forearmKit, null, "YetiAntebraco" + label);

                legs[index] = Node("Perna" + label, hips, hip, hipsPivot);
                MeshKit legKit = At(hip);
                YetiLeg(legKit, s);
                Dress(legs[index], legKit, null, "YetiPerna" + label);
                feet[index] = Node("Pe" + label, legs[index], new Vector3(s * 2.5f, 0.4f, 0.9f), hip);

                if (side < 0) continue;
                hand = Node("Mao", forearms[index], new Vector3(s * 5.9f, 2f, 1.75f), elbow);
                held = Node("BolaNaMao", forearms[index], new Vector3(s * 5.5f, 1.5f, 2.4f), elbow);
                BuildKit.AddMesh(held.gameObject, SaveMesh(SnowballKit(2f, 371), "YetiBolaNaMao"), lit);
                held.gameObject.SetActive(false);
            }

            GameObject hitbox = Hitbox(root);
            AddBox(hitbox, new Vector3(0f, 7.6f, 0.3f), new Vector3(9f, 7.5f, 6.5f));
            AddBox(hitbox, new Vector3(0f, 2.3f, 0.3f), new Vector3(7.4f, 4.6f, 3.6f));
            AddSphere(hitbox, new Vector3(0f, 12f, 2.4f), 2.3f);

            GameObject snowball = BuildKit.NewObject("YetiBolaRolante");
            BuildKit.AddMesh(snowball, SaveMesh(SnowballKit(1f, 372), "YetiBolaRolante"), lit);
            GameObject trail = BuildKit.NewObject("Rastro", snowball.transform);
            ParticleSystem trailSystem = Looping(trail, 0f, 0.9f, 1.6f, 0.8f);
            Paint(trailSystem, Swatch.Snow, Swatch.SnowShadow, 0.3f);
            ParticleSystem.EmissionModule trailEmission = trailSystem.emission;
            trailEmission.rateOverDistance = 2.5f;
            ParticleSystem.ShapeModule trailShape = trailSystem.shape;
            trailShape.shapeType = ParticleSystemShapeType.Sphere;
            trailShape.radius = 0.9f;
            Grow(trailSystem, 0.8f, 1.4f);

            GameObject icicle = BuildKit.NewObject("YetiEstalactite");
            MeshKit icicleRock = new MeshKit();
            icicleRock.Box(new Vector3(0f, 5.4f, 0f), Quaternion.Euler(8f, 20f, -6f), new Vector3(2f, 0.9f, 1.8f), Swatch.IceDark);
            icicleRock.Box(new Vector3(0.5f, 5.9f, -0.3f), Quaternion.Euler(-10f, 45f, 12f), new Vector3(1.2f, 0.8f, 1.1f), Swatch.Snow);
            BuildKit.AddMesh(icicle, SaveMesh(icicleRock, "YetiEstalactiteTopo"), lit);
            MeshKit icicleShine = new MeshKit();
            Spike(icicleShine, new Vector3(0f, 5.2f, 0f), Vector3.down, 0.95f, 5.2f, Swatch.Ice);
            Spike(icicleShine, new Vector3(0.7f, 5f, 0.3f), new Vector3(0.15f, -1f, 0.05f), 0.45f, 2.6f, Swatch.Frost);
            Spike(icicleShine, new Vector3(-0.6f, 5f, -0.35f), new Vector3(-0.1f, -1f, -0.1f), 0.4f, 2.1f, Swatch.Frost);
            BuildKit.AddMesh(BuildKit.NewObject("Brilho", icicle.transform), SaveMesh(icicleShine, "YetiEstalactite"), glow, false);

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
            yeti.glowRenderers = glows.ToArray();
            BuildKit.SavePrefab(root, netFolder + "/YetiTita.prefab");
        }

        static void YetiTorso(MeshKit kit, MeshKit shine)
        {
            kit.Blob(new Vector3(0f, 7.2f, 0.3f), new Vector3(4.3f, 3.6f, 3.3f), 1, 0.06f, 310, Swatch.YetiFur);
            kit.Blob(new Vector3(0f, 7.7f, 2.55f), new Vector3(2.5f, 2.5f, 1.25f), 1, 0.04f, 311, Swatch.YetiSkin);
            kit.Blob(new Vector3(0f, 9.6f, -0.2f), new Vector3(5f, 2.3f, 3f), 1, 0.08f, 312, Swatch.YetiFur);
            kit.Blob(new Vector3(0f, 10.6f, -1f), new Vector3(3.2f, 1.6f, 2.2f), 1, 0.08f, 313, Swatch.YetiFur);
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                Spike(kit, new Vector3(s * 4.6f, 9.8f, -0.2f), new Vector3(s, 0.5f, -0.3f), 0.7f, 1.4f, Swatch.YetiFur);
                Spike(kit, new Vector3(s * 4.2f, 7.6f, 0.8f), new Vector3(s, -0.3f, 0.1f), 0.6f, 1.2f, Swatch.Snow);
                Spike(kit, new Vector3(s * 3.8f, 5.6f, 0.4f), new Vector3(s, -0.8f, 0f), 0.6f, 1.1f, Swatch.YetiFur);
                Spike(kit, new Vector3(s * 2.2f, 4.9f, 2f), new Vector3(s * 0.3f, -1f, 0.4f), 0.55f, 1.2f, Swatch.Snow);
                Spike(kit, new Vector3(s * 1.2f, 10.9f, 1.6f), new Vector3(s * 0.4f, 0.4f, 1f), 0.5f, 1f, Swatch.Snow);
                Shard(shine, new Vector3(s * 2f, 10.6f, -2.3f), new Vector3(s * 0.4f, 1f, -0.6f), 0.55f, 2.6f, Swatch.Crystal);
                Shard(shine, new Vector3(s * 3.6f, 10.1f, -1.2f), new Vector3(s * 0.8f, 1f, -0.3f), 0.45f, 2f, Swatch.Ice);
                Shard(shine, new Vector3(s * 1.4f, 8.6f, -3f), new Vector3(s * 0.4f, 0.5f, -1f), 0.4f, 1.6f, Swatch.Ice);
            }
            Shard(shine, new Vector3(0.4f, 11.3f, -2f), new Vector3(0.1f, 1f, -0.4f), 0.65f, 3.2f, Swatch.Crystal);
            Shard(shine, new Vector3(-0.3f, 9.5f, -3.1f), new Vector3(0f, 0.6f, -1f), 0.5f, 2f, Swatch.Crystal);
        }

        static void YetiHead(MeshKit kit, MeshKit shine)
        {
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < 4; i++)
                    BossModels.Cone(kit, new Vector3(side * (1.67f - i * .16f), 12.2f - i * .46f, 3.08f), new Vector3(side * .62f, -1, .36f), .57f, 1.65f, i % 2 == 0 ? Swatch.SnowShadow : Swatch.YetiFur);
            kit.Blob(new Vector3(0f, 12f, 2f), new Vector3(2.4f, 2.1f, 2.1f), 1, 0.07f, 320, Swatch.YetiFur);
            kit.Blob(new Vector3(0f, 11.7f, 3.5f), new Vector3(1.75f, 1.45f, 0.85f), 1, 0.03f, 321, Swatch.YetiSkin);
            kit.Box(new Vector3(0f, 12.55f, 3.85f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(3.2f, 0.55f, 0.8f), Swatch.YetiFur);
            kit.Box(new Vector3(0f, 11.65f, 4.4f), new Vector3(0.7f, 0.45f, 0.4f), Swatch.IceDark);
            kit.Box(new Vector3(0f, 11.05f, 4.1f), new Vector3(1.7f, 0.25f, 0.5f), Swatch.YetiSkin);
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                shine.Box(new Vector3(s * 0.62f, 12.05f, 4.32f), new Vector3(0.55f, 0.38f, 0.12f), Swatch.Frost);
                kit.Box(new Vector3(s * 0.58f, 12.02f, 4.4f), new Vector3(0.22f, 0.26f, 0.06f), Swatch.EyeBlack);
                kit.Box(new Vector3(s * 0.16f, 11.62f, 4.61f), new Vector3(0.12f, 0.12f, 0.04f), Swatch.EyeBlack);
                Spike(kit, new Vector3(s * 0.65f, 11.02f, 4.22f), Vector3.down, 0.16f, 0.6f, Swatch.White);
                Limb(kit, new Vector3(s * 1.95f, 12.7f, 1.7f), new Vector3(s * 2.9f, 13.4f, 1.2f), 0.6f, Swatch.Bone);
                Spike(kit, new Vector3(s * 2.9f, 13.4f, 1.2f), new Vector3(s * 0.4f, 1f, -0.6f), 0.33f, 1.2f, Swatch.Bone);
                Spike(kit, new Vector3(s * 2.1f, 11.6f, 1.6f), new Vector3(s, -0.2f, -0.3f), 0.5f, 1f, Swatch.YetiFur);
            }
            Spike(kit, new Vector3(0f, 13.8f, 1.6f), new Vector3(0f, 1f, -0.5f), 0.55f, 1.1f, Swatch.Snow);
            Spike(kit, new Vector3(-0.8f, 13.6f, 1.2f), new Vector3(-0.3f, 1f, -0.6f), 0.45f, 0.9f, Swatch.YetiFur);
            Spike(kit, new Vector3(0.8f, 13.6f, 1.2f), new Vector3(0.3f, 1f, -0.6f), 0.45f, 0.9f, Swatch.YetiFur);
        }

        static void YetiJaw(MeshKit kit, MeshKit shine)
        {
            kit.Box(new Vector3(0f, 10.65f, 3.55f), new Vector3(1.9f, 0.6f, 1.5f), Swatch.YetiSkin);
            kit.Box(new Vector3(0f, 10.96f, 3.5f), new Vector3(1.2f, 0.1f, 1f), Swatch.Meat);
            kit.Blob(new Vector3(0f, 10.25f, 3.15f), new Vector3(1.5f, 0.6f, 1f), 1, 0.08f, 330, Swatch.YetiFur);
            for (int side = -1; side <= 1; side += 2) Spike(kit, new Vector3(side * 0.75f, 10.9f, 4.1f), Vector3.up, 0.17f, 0.75f, Swatch.White);
            float[] offsets = { -1f, -0.45f, 0.1f, 0.62f, 1.05f };
            for (int i = 0; i < offsets.Length; i++) Spike(shine, new Vector3(offsets[i], 9.95f, 3.3f + (i % 2) * 0.35f), Vector3.down, 0.2f - (i % 2) * 0.04f, 0.8f + (i % 3) * 0.3f, Swatch.Ice);
        }

        static void YetiArm(MeshKit kit, float s)
        {
            kit.Blob(new Vector3(s * 5.1f, 8.6f, 0.5f), new Vector3(1.8f, 2.2f, 1.8f), 1, 0.07f, 340 + (int)s, Swatch.YetiFur);
            Lump(kit, new Vector3(s * 4.9f, 9.2f, 0.4f), new Vector3(s * 5.7f, 5.8f, 1f), 2.6f, 342 + (int)s, Swatch.YetiFur);
            Spike(kit, new Vector3(s * 5.9f, 6.5f, -0.1f), new Vector3(s * 0.3f, -0.5f, -1f), 0.6f, 1.2f, Swatch.Snow);
        }

        static void YetiForearm(MeshKit kit, float s)
        {
            Lump(kit, new Vector3(s * 5.7f, 6.2f, 1f), new Vector3(s * 5.9f, 3f, 1.5f), 2.5f, 354 + (int)s, Swatch.YetiFur);
            kit.Blob(new Vector3(s * 5.9f, 3.3f, 1.5f), new Vector3(1.6f, 1f, 1.6f), 1, 0.1f, 350 + (int)s, Swatch.Snow);
            kit.Blob(new Vector3(s * 5.9f, 2f, 1.75f), new Vector3(1.3f, 1.15f, 1.35f), 1, 0.05f, 352 + (int)s, Swatch.YetiSkin);
            for (int k = -1; k <= 1; k++)
            {
                kit.Box(new Vector3(s * 5.9f + k * 0.55f, 1.2f, 2.45f), new Vector3(0.46f, 0.46f, 0.5f), Swatch.YetiSkin);
                Spike(kit, new Vector3(s * 5.9f + k * 0.55f, 1.05f, 2.7f), new Vector3(0f, -0.6f, 1f), 0.14f, 0.4f, Swatch.Bone);
            }
            kit.Box(new Vector3(s * 5.2f, 2.1f, 2.4f), Quaternion.Euler(0f, 0f, s * 30f), new Vector3(0.5f, 0.9f, 0.5f), Swatch.YetiSkin);
        }

        static void YetiLeg(MeshKit kit, float s)
        {
            kit.Blob(new Vector3(s * 2.4f, 3.1f, 0.1f), new Vector3(1.55f, 1.6f, 1.5f), 1, 0.07f, 300 + (int)s, Swatch.YetiFur);
            kit.Prism(new Vector3(s * 2.5f, 0.6f, 0.3f), 1.3f, 1.45f, 1.9f, 7, Swatch.YetiFur);
            kit.Blob(new Vector3(s * 2.5f, 0.45f, 0.9f), new Vector3(1.25f, 0.5f, 1.7f), 1, 0.05f, 302 + (int)s, Swatch.YetiSkin);
            for (int k = -1; k <= 1; k++)
            {
                kit.Box(new Vector3(s * 2.5f + k * 0.62f, 0.36f, 2.45f), new Vector3(0.5f, 0.46f, 0.62f), Swatch.YetiSkin);
                Spike(kit, new Vector3(s * 2.5f + k * 0.62f, 0.34f, 2.72f), Vector3.forward, 0.16f, 0.42f, Swatch.Bone);
            }
            for (int k = 0; k < 6; k++)
            {
                Vector3 around = Quaternion.Euler(0f, k * 60f + 15f, 0f) * Vector3.forward;
                Spike(kit, new Vector3(s * 2.5f, 2.35f, 0.3f) + around * 1.25f, around + Vector3.down * 0.6f, 0.38f, 0.9f, k % 2 == 0 ? Swatch.Snow : Swatch.YetiFur);
            }
        }

        static MeshKit SnowballKit(float radius, int seed)
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one * radius, 2, 0.07f, seed, direction => direction.y < -0.35f || direction.x * direction.z > 0.3f ? Swatch.SnowShadow : Swatch.Snow);
            var random = new System.Random(seed);
            for (int i = 0; i < 7; i++)
            {
                var direction = new Vector3((float)random.NextDouble() * 2f - 1f, (float)random.NextDouble() * 2f - 1f, (float)random.NextDouble() * 2f - 1f);
                if (direction.sqrMagnitude < 0.01f) direction = Vector3.up;
                direction.Normalize();
                Quaternion rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 0f, (float)random.NextDouble() * 90f);
                kit.Box(direction * radius * 0.95f, rotation, Vector3.one * radius * (0.18f + (float)random.NextDouble() * 0.12f), i % 3 == 0 ? Swatch.Ice : Swatch.TundraRock);
            }
            return kit;
        }

        static void BuildLobo()
        {
            glows.Clear();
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
            MeshKit bodyKit = At(bodyPivot);
            MeshKit bodyShine = At(bodyPivot);
            WolfBody(bodyKit, bodyShine);
            Dress(body, bodyKit, bodyShine, "LoboCorpo");

            Transform head = Node("Cabeca", body, headPivot, bodyPivot);
            MeshKit headKit = At(headPivot);
            MeshKit headShine = At(headPivot);
            WolfHead(headKit, headShine);
            Dress(head, headKit, headShine, "LoboCabeca");

            Transform jaw = Node("Mandibula", head, jawPivot, headPivot);
            MeshKit jawKit = At(jawPivot);
            WolfJaw(jawKit);
            Dress(jaw, jawKit, null, "LoboMandibula");

            Transform tail = Node("Cauda", body, tailPivot, bodyPivot);
            MeshKit tailKit = At(tailPivot);
            WolfTail(tailKit);
            Dress(tail, tailKit, null, "LoboCauda");

            Transform tip = Node("PontaCauda", tail, tipPivot, tailPivot);
            MeshKit tipKit = At(tipPivot);
            MeshKit tipShine = At(tipPivot);
            WolfTailTip(tipKit, tipShine);
            Dress(tip, tipKit, tipShine, "LoboPontaCauda");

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
                MeshKit frontKit = At(front);
                WolfFrontUpper(frontKit, s);
                Dress(upper[index], frontKit, null, "LoboPataFrente" + label);
                lower[index] = Node("CanelaFrente" + label, upper[index], elbow, front);
                MeshKit elbowKit = At(elbow);
                WolfFrontLower(elbowKit, s);
                Dress(lower[index], elbowKit, null, "LoboCanelaFrente" + label);

                upper[index + 2] = Node("PataTras" + label, body, hind, bodyPivot);
                MeshKit hindKit = At(hind);
                WolfHindUpper(hindKit, s);
                Dress(upper[index + 2], hindKit, null, "LoboPataTras" + label);
                lower[index + 2] = Node("CanelaTras" + label, upper[index + 2], hock, hind);
                MeshKit hockKit = At(hock);
                WolfHindLower(hockKit, s);
                Dress(lower[index + 2], hockKit, null, "LoboCanelaTras" + label);
            }

            Transform wispNode = Node("Espiritos", body, new Vector3(0f, 5.6f, -0.4f), bodyPivot);
            ParticleSystem wisps = Looping(wispNode.gameObject, 14f, 1.4f, 0.5f, 1.1f);
            Paint(wisps, Swatch.GhostBlue, Swatch.Frost, -0.12f);
            ParticleSystem.ShapeModule wispShape = wisps.shape;
            wispShape.shapeType = ParticleSystemShapeType.Box;
            wispShape.scale = new Vector3(3.6f, 3.6f, 9f);
            Grow(wisps, 1f, 0.6f);

            GameObject hitbox = Hitbox(root);
            AddBox(hitbox, new Vector3(0f, 4.2f, -0.2f), new Vector3(3f, 3.5f, 7.6f));
            AddBox(hitbox, new Vector3(0f, 5.5f, 4.4f), new Vector3(1.9f, 1.9f, 2.8f));
            AddBox(hitbox, new Vector3(0f, 1.3f, -0.1f), new Vector3(2.6f, 2.6f, 6.2f));

            GameObject echo = BuildKit.NewObject("LoboEco");
            BuildKit.AddMesh(echo, WolfEcho(), ghost, false);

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
            wolf.glowRenderers = glows.ToArray();
            BuildKit.SavePrefab(root, netFolder + "/LoboAlfa.prefab");
        }

        static Vector3 WolfFrontPivot(float s) => new Vector3(s * 1.35f, 5.4f, 2.4f);

        static Vector3 WolfElbow(float s) => new Vector3(s * 1.45f, 3f, 2.6f);

        static Vector3 WolfHindPivot(float s) => new Vector3(s * 1.35f, 5.4f, -3f);

        static Vector3 WolfHock(float s) => new Vector3(s * 1.45f, 2.4f, -3.9f);

        static Swatch WolfCoat(Vector3 direction) => direction.y > 0.55f ? Swatch.WolfDark : direction.y < -0.4f ? Swatch.Snow : Swatch.GhostBlue;

        static void WolfBody(MeshKit kit, MeshKit shine)
        {
            kit.Blob(new Vector3(0f, 5.6f, 1.5f), new Vector3(2f, 2.4f, 2.7f), 1, 0.06f, 400, direction => direction.y > 0.55f ? Swatch.WolfDark : direction.y < -0.35f || (direction.z > 0.6f && direction.y < 0.2f) ? Swatch.Snow : Swatch.GhostBlue);
            kit.Blob(new Vector3(0f, 5.5f, -1.2f), new Vector3(1.55f, 1.75f, 2.3f), 1, 0.06f, 401, WolfCoat);
            kit.Blob(new Vector3(0f, 5.6f, -3f), new Vector3(1.75f, 1.9f, 1.7f), 1, 0.06f, 402, WolfCoat);
            if (shine == null) return;
            for (int i = -5; i <= 5; i++)
            {
                float angle = i * 24f * Mathf.Deg2Rad;
                var ring = new Vector3(Mathf.Sin(angle) * 1.9f, Mathf.Cos(angle) * 1.9f, 0f);
                bool even = i % 2 == 0;
                Spike(shine, new Vector3(0f, 6.6f, 2.9f) + ring, new Vector3(ring.x * 0.45f, ring.y * 0.45f, -1f), 0.45f, even ? 2.7f : 2.1f, even ? Swatch.GhostBlue : Swatch.Frost);
            }
            float[] spine = { 1.2f, -0.3f, -1.8f, -3.2f };
            for (int i = 0; i < spine.Length; i++) Spike(shine, new Vector3(0f, 7.35f, spine[i]), new Vector3(0f, 1f, -0.8f), 0.38f, 1.8f - i * 0.15f, i % 2 == 0 ? Swatch.GhostBlue : Swatch.Frost);
            for (int side = -1; side <= 1; side += 2) Shard(shine, new Vector3(side * 1.6f, 7f, 2f), new Vector3(side * 0.7f, 1f, -0.3f), 0.35f, 1.6f, Swatch.Crystal);
        }

        static void WolfHead(MeshKit kit, MeshKit shine)
        {
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < 4; i++)
                    BossModels.Cone(kit, new Vector3(side * .89f, 8.15f - i * .34f, 4.8f), new Vector3(side, .35f - .26f*i, -1.2f), .47f, 1.56f, i % 2 == 0 ? Swatch.WolfDark : Swatch.GhostBlue);
            kit.Blob(new Vector3(0f, 7.6f, 4.8f), new Vector3(1.35f, 1.25f, 1.45f), 1, 0.05f, 410, direction => direction.y > 0.5f ? Swatch.WolfDark : Swatch.GhostBlue);
            kit.Box(new Vector3(0f, 7.2f, 6.5f), new Vector3(1.15f, 0.95f, 2.1f), Swatch.GhostBlue);
            kit.Box(new Vector3(0f, 7.66f, 6.4f), new Vector3(0.9f, 0.22f, 1.8f), Swatch.WolfDark);
            kit.Box(new Vector3(0f, 7.55f, 7.6f), new Vector3(0.55f, 0.4f, 0.3f), Swatch.EyeBlack);
            kit.Box(new Vector3(0f, 8.12f, 5.75f), Quaternion.Euler(-15f, 0f, 0f), new Vector3(1.7f, 0.26f, 0.45f), Swatch.WolfDark);
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                Spike(kit, new Vector3(s * 0.75f, 8.5f, 4.3f), new Vector3(s * 0.35f, 1f, -0.3f), 0.42f, 1.4f, Swatch.WolfDark);
                Spike(kit, new Vector3(s * 0.73f, 8.55f, 4.5f), new Vector3(s * 0.35f, 1f, -0.3f), 0.22f, 0.9f, Swatch.Snow);
                Spike(kit, new Vector3(s * 1.2f, 7.1f, 4.7f), new Vector3(s, -0.3f, -0.6f), 0.42f, 1.1f, Swatch.Snow);
                Spike(kit, new Vector3(s * 0.5f, 6.82f, 7.05f), Vector3.down, 0.11f, 0.6f, Swatch.White);
                Spike(kit, new Vector3(s * 0.22f, 6.8f, 7.4f), Vector3.down, 0.08f, 0.32f, Swatch.White);
                if (shine != null) shine.Box(new Vector3(s * 0.68f, 7.95f, 6.02f), Quaternion.Euler(0f, 0f, -s * 15f), new Vector3(0.5f, 0.24f, 0.22f), Swatch.Crystal);
            }
        }

        static void WolfJaw(MeshKit kit)
        {
            kit.Box(new Vector3(0f, 6.55f, 6.35f), new Vector3(1f, 0.45f, 2f), Swatch.GhostBlue);
            kit.Box(new Vector3(0f, 6.34f, 6.1f), new Vector3(0.9f, 0.2f, 1.6f), Swatch.Snow);
            kit.Box(new Vector3(0f, 6.8f, 6.2f), new Vector3(0.6f, 0.1f, 1.2f), Swatch.Meat);
            for (int side = -1; side <= 1; side += 2) Spike(kit, new Vector3(side * 0.38f, 6.75f, 7.15f), Vector3.up, 0.1f, 0.45f, Swatch.White);
        }

        static void WolfTail(MeshKit kit)
        {
            kit.Blob(new Vector3(0f, 6.25f, -5.6f), new Vector3(0.75f, 0.75f, 1.45f), 1, 0.08f, 440, direction => direction.y > 0.3f ? Swatch.WolfDark : Swatch.GhostBlue);
        }

        static void WolfTailTip(MeshKit kit, MeshKit shine)
        {
            kit.Blob(new Vector3(0f, 6.3f, -7.5f), new Vector3(0.8f, 0.8f, 1.25f), 1, 0.1f, 441, Swatch.GhostBlue);
            if (shine == null) return;
            shine.Blob(new Vector3(0f, 6.3f, -8.4f), new Vector3(0.75f, 0.7f, 1.2f), 1, 0.15f, 442, Swatch.Frost);
            Spike(shine, new Vector3(0f, 6.4f, -8.8f), new Vector3(0f, 0.3f, -1f), 0.45f, 1.4f, Swatch.GhostBlue);
            Spike(shine, new Vector3(0f, 6.9f, -8.2f), new Vector3(0f, 1f, -0.8f), 0.3f, 1f, Swatch.Frost);
        }

        static void WolfFrontUpper(MeshKit kit, float s)
        {
            kit.Blob(new Vector3(s * 1.5f, 5f, 2.4f), new Vector3(0.95f, 1.4f, 1.2f), 1, 0.06f, 420 + (int)s, WolfCoat);
            Lump(kit, WolfFrontPivot(s) + Vector3.down * 0.6f, WolfElbow(s), 1.55f, 422 + (int)s, Swatch.GhostBlue);
        }

        static void WolfFrontLower(MeshKit kit, float s)
        {
            Lump(kit, WolfElbow(s) + Vector3.up * 0.2f, new Vector3(s * 1.45f, 0.45f, 2.8f), 1.1f, 426 + (int)s, Swatch.GhostBlue);
            kit.Blob(new Vector3(s * 1.45f, 0.38f, 3.1f), new Vector3(0.75f, 0.4f, 0.95f), 1, 0.04f, 424 + (int)s, Swatch.WolfDark);
            for (int k = -1; k <= 1; k++) Spike(kit, new Vector3(s * 1.45f + k * 0.28f, 0.3f, 3.85f), Vector3.forward, 0.08f, 0.3f, Swatch.Bone);
            Spike(kit, new Vector3(s * 1.45f, 2.9f, 2.2f), new Vector3(0f, -0.4f, -1f), 0.3f, 0.8f, Swatch.Snow);
        }

        static void WolfHindUpper(MeshKit kit, float s)
        {
            kit.Blob(new Vector3(s * 1.45f, 4.5f, -3.1f), new Vector3(1f, 1.7f, 1.45f), 1, 0.06f, 430 + (int)s, WolfCoat);
            Lump(kit, new Vector3(s * 1.45f, 4f, -3.1f), WolfHock(s), 1.5f, 432 + (int)s, Swatch.GhostBlue);
        }

        static void WolfHindLower(MeshKit kit, float s)
        {
            Lump(kit, WolfHock(s) + Vector3.up * 0.2f, new Vector3(s * 1.45f, 0.45f, -3.3f), 1.1f, 436 + (int)s, Swatch.GhostBlue);
            kit.Blob(new Vector3(s * 1.45f, 0.38f, -3f), new Vector3(0.75f, 0.4f, 0.95f), 1, 0.04f, 434 + (int)s, Swatch.WolfDark);
        }

        static Mesh WolfEcho()
        {
            var kit = new MeshKit();
            WolfBody(kit, null);
            Matrix4x4 head = Turn(new Vector3(0f, 6.8f, 3.6f), new Vector3(6f, 0f, 0f));
            kit.matrix = head;
            WolfHead(kit, null);
            kit.matrix = head * Turn(new Vector3(0f, 6.85f, 5.2f), new Vector3(28f, 0f, 0f));
            WolfJaw(kit);
            Matrix4x4 tail = Turn(new Vector3(0f, 6f, -4.4f), new Vector3(-40f, 0f, 0f));
            kit.matrix = tail;
            WolfTail(kit);
            kit.matrix = tail * Turn(new Vector3(0f, 6.3f, -6.9f), new Vector3(-10f, 0f, 0f));
            WolfTailTip(kit, null);
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                Matrix4x4 front = Turn(WolfFrontPivot(s), new Vector3(-62f, 0f, 0f));
                kit.matrix = front;
                WolfFrontUpper(kit, s);
                kit.matrix = front * Turn(WolfElbow(s), new Vector3(8f, 0f, 0f));
                WolfFrontLower(kit, s);
                Matrix4x4 hind = Turn(WolfHindPivot(s), new Vector3(62f, 0f, 0f));
                kit.matrix = hind;
                WolfHindUpper(kit, s);
                kit.matrix = hind * Turn(WolfHock(s), new Vector3(-6f, 0f, 0f));
                WolfHindLower(kit, s);
            }
            kit.matrix = Matrix4x4.identity;
            return SaveMesh(kit, "LoboEco");
        }

        static void BuildGolem()
        {
            glows.Clear();
            GameObject crystalPrefab = BuildCrystal();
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
            MeshKit hipsKit = At(hipsPivot);
            hipsKit.Box(new Vector3(0f, 6.3f, 0f), new Vector3(6.8f, 2.2f, 4f), Swatch.TundraRock);
            hipsKit.Box(new Vector3(0f, 7f, 0f), new Vector3(7f, 0.5f, 4.2f), Swatch.IceDark);
            Dress(hips, hipsKit, null, "GolemQuadril");

            Transform torso = Node("Tronco", hips, torsoPivot, hipsPivot);
            MeshKit torsoKit = At(torsoPivot);
            MeshKit torsoShine = At(torsoPivot);
            GolemTorso(torsoKit, torsoShine);
            Dress(torso, torsoKit, torsoShine, "GolemTronco");
            Transform core = Node("Nucleo", torso, corePosition, torsoPivot);

            Transform head = Node("Cabeca", torso, headPivot, torsoPivot);
            MeshKit headKit = At(headPivot);
            MeshKit headShine = At(headPivot);
            GolemHead(headKit, headShine);
            Dress(head, headKit, headShine, "GolemCabeca");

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
                MeshKit armKit = At(shoulder);
                GolemArm(armKit, s);
                Dress(arms[index], armKit, null, "GolemBraco" + label);

                forearms[index] = Node("Antebraco" + label, arms[index], elbow, shoulder);
                MeshKit forearmKit = At(elbow);
                MeshKit forearmShine = At(elbow);
                GolemForearm(forearmKit, forearmShine, s);
                Dress(forearms[index], forearmKit, forearmShine, "GolemAntebraco" + label);

                legs[index] = Node("Perna" + label, hips, hip, hipsPivot);
                MeshKit legKit = At(hip);
                MeshKit legShine = At(hip);
                GolemLeg(legKit, legShine, s);
                Dress(legs[index], legKit, legShine, "GolemPerna" + label);
                feet[index] = Node("Pe" + label, legs[index], new Vector3(s * 2.75f, 0.4f, 0.9f), hip);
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
            Grow(spray, 1f, 0.5f);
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

            golem.fx = new[] { SaveVfx(stomp, 1.6f), BuildPillar(), SaveVfx(shatter, 1.3f), SaveVfx(step, 0.9f), SaveVfx(death, 3f) };
            golem.crystalPrefab = crystalPrefab;
            Configure(golem, "golem_gelo", "Golem de Gelo", 5400f, 31f);
            golem.moveSpeed = 3f;
            golem.turnSpeed = 50f;
            golem.radius = 5.5f;
            golem.height = 18.5f;
            golem.contactPush = 7f;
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
            golem.glowRenderers = bodyGlows;
            BuildKit.SavePrefab(root, netFolder + "/GolemGelo.prefab");
        }

        static void GolemTorso(MeshKit kit, MeshKit shine)
        {
            kit.Box(new Vector3(0f, 8.7f, 0.3f), Quaternion.Euler(4f, 0f, 0f), new Vector3(6.8f, 3f, 4.8f), Swatch.TundraRock);
            kit.Box(new Vector3(0f, 11.9f, 0.1f), Quaternion.Euler(-5f, 0f, 0f), new Vector3(10.2f, 4.6f, 6f), Swatch.TundraRock);
            kit.Box(new Vector3(0f, 14.25f, -0.5f), new Vector3(8f, 0.35f, 4.6f), Swatch.Snow);
            kit.Box(new Vector3(0f, 12.6f, 3.3f), new Vector3(2.8f, 0.5f, 0.9f), Swatch.IceDark);
            kit.Box(new Vector3(0f, 10.2f, 3.3f), new Vector3(2.8f, 0.5f, 0.9f), Swatch.IceDark);
            kit.Box(new Vector3(-1.4f, 11.4f, 3.3f), new Vector3(0.5f, 2.9f, 0.9f), Swatch.IceDark);
            kit.Box(new Vector3(1.4f, 11.4f, 3.3f), new Vector3(0.5f, 2.9f, 0.9f), Swatch.IceDark);
            shine.Blob(new Vector3(0f, 11.4f, 3.4f), new Vector3(1.1f, 1.1f, 0.8f), 1, 0.05f, 500, Swatch.Crystal);
            for (int side = -1; side <= 1; side += 2)
            {
                float s = side;
                kit.Box(new Vector3(s * 3.3f, 12.6f, 2.8f), Quaternion.Euler(0f, s * 8f, 0f), new Vector3(3.4f, 3.2f, 1.4f), Swatch.TundraRock);
                kit.Box(new Vector3(s * 5.4f, 14.2f, 0.1f), Quaternion.Euler(0f, 0f, s * 12f), new Vector3(3.8f, 3.2f, 4f), Swatch.TundraRock);
                kit.Box(new Vector3(s * 5.5f, 15.85f, 0.1f), Quaternion.Euler(0f, 0f, s * 12f), new Vector3(3.2f, 0.3f, 3.4f), Swatch.Snow);
                kit.Box(new Vector3(s * 3.4f, 9f, 1.8f), Quaternion.Euler(10f, s * 20f, s * 6f), new Vector3(1.8f, 1.6f, 1.6f), Swatch.IceDark);
                Shard(shine, new Vector3(s * 2.6f, 13.4f, -2.4f), new Vector3(s * 0.5f, 1f, -0.5f), 0.9f, 4.5f, Swatch.Crystal);
                Shard(shine, new Vector3(s * 1.4f, 10.8f, -3f), new Vector3(s * 0.25f, 0.6f, -1f), 0.7f, 3f, Swatch.Ice);
                Shard(shine, new Vector3(s * 5.6f, 15.6f, -0.4f), new Vector3(s * 0.3f, 1f, -0.2f), 0.8f, 3.4f, Swatch.Ice);
                Shard(shine, new Vector3(s * 6.8f, 14.6f, 0.6f), new Vector3(s, 0.6f, 0.1f), 0.5f, 2f, Swatch.Crystal);
            }
            Shard(shine, new Vector3(0.2f, 14f, -2.2f), new Vector3(0f, 1f, -0.6f), 1.1f, 5.5f, Swatch.Ice);
            Shard(shine, new Vector3(0f, 8.8f, -2.4f), new Vector3(0f, 0.3f, -1f), 0.6f, 2.4f, Swatch.Crystal);
        }

        static void GolemHead(MeshKit kit, MeshKit shine)
        {
            for (int i = -2; i <= 2; i++)
            {
                var basePoint = new Vector3(i * .56f, 17.28f, 1.9f);
                BossModels.Cone(kit, basePoint, new Vector3(i * .28f, 1, -.38f), .46f, 2.4f - Mathf.Abs(i) * .46f, Swatch.IceDark);
                shine.Box(basePoint + Vector3.forward * .51f, Quaternion.Euler(0, 0, 45), Vector3.one * .27f, Swatch.Frost);
            }
            kit.Box(new Vector3(0f, 16f, 1.8f), new Vector3(3.1f, 2.5f, 2.9f), Swatch.TundraRock);
            kit.Box(new Vector3(0f, 15.1f, 2.3f), new Vector3(2.6f, 0.8f, 2.2f), Swatch.IceDark);
            kit.Box(new Vector3(0f, 16.75f, 3.2f), Quaternion.Euler(-10f, 0f, 0f), new Vector3(3.5f, 0.75f, 0.9f), Swatch.IceDark);
            kit.Box(new Vector3(0f, 17.3f, 1.6f), new Vector3(2.6f, 0.3f, 2.4f), Swatch.Snow);
            shine.Box(new Vector3(0f, 16.1f, 3.28f), new Vector3(2.3f, 0.38f, 0.2f), Swatch.Frost);
            Shard(shine, new Vector3(0f, 17.2f, 1.6f), new Vector3(0f, 1f, -0.2f), 0.5f, 2.2f, Swatch.Crystal);
            for (int side = -1; side <= 1; side += 2) Shard(shine, new Vector3(side * 0.9f, 17.1f, 1.4f), new Vector3(side * 0.4f, 1f, -0.3f), 0.4f, 1.6f, Swatch.Ice);
        }

        static void GolemArm(MeshKit kit, float s)
        {
            Limb(kit, new Vector3(s * 5.8f, 13.6f, 0.2f), new Vector3(s * 6.8f, 9.6f, 0.6f), 2.5f, Swatch.TundraRock);
            kit.Box(new Vector3(s * 6.4f, 11.6f, 0.4f), Quaternion.Euler(12f, s * 25f, s * 8f), new Vector3(2.9f, 2.4f, 2.9f), Swatch.TundraRock);
            kit.Box(new Vector3(s * 6.8f, 9.6f, 0.6f), Quaternion.Euler(0f, 45f, 0f), new Vector3(2.2f, 1.6f, 2.2f), Swatch.IceDark);
        }

        static void GolemForearm(MeshKit kit, MeshKit shine, float s)
        {
            Limb(kit, new Vector3(s * 6.8f, 9.6f, 0.6f), new Vector3(s * 6.9f, 5.8f, 1.1f), 3f, Swatch.TundraRock);
            kit.Box(new Vector3(s * 6.9f, 4.3f, 1.4f), Quaternion.Euler(8f, s * 10f, 0f), new Vector3(3.5f, 3f, 3.5f), Swatch.Ice);
            kit.Box(new Vector3(s * 6.9f, 6.6f, 1f), Quaternion.Euler(0f, s * 15f, 0f), new Vector3(3.4f, 0.6f, 3.4f), Swatch.IceDark);
            for (int k = -1; k <= 1; k++) Spike(shine, new Vector3(s * 6.9f + k * 0.95f, 4.6f, 3f), new Vector3(0f, 0.2f, 1f), 0.38f, 1.1f, Swatch.Crystal);
            Shard(shine, new Vector3(s * 7.9f, 7.6f, 0.8f), new Vector3(s, 0.6f, -0.3f), 0.5f, 1.8f, Swatch.Crystal);
            Shard(shine, new Vector3(s * 7.6f, 5.4f, 0.2f), new Vector3(s, 0.2f, -0.6f), 0.4f, 1.3f, Swatch.Ice);
        }

        static void GolemLeg(MeshKit kit, MeshKit shine, float s)
        {
            kit.Box(new Vector3(s * 2.6f, 4.7f, 0f), Quaternion.Euler(0f, 0f, s * 4f), new Vector3(2.9f, 3.4f, 3.1f), Swatch.TundraRock);
            kit.Box(new Vector3(s * 2.7f, 2.1f, 0.25f), new Vector3(3.1f, 2.6f, 3.3f), Swatch.IceDark);
            kit.Box(new Vector3(s * 2.75f, 0.55f, 0.8f), new Vector3(3.7f, 1.1f, 4.7f), Swatch.TundraRock);
            kit.Box(new Vector3(s * 2.75f, 1.15f, 0.6f), new Vector3(3.3f, 0.2f, 3.6f), Swatch.Snow);
            for (int k = -1; k <= 1; k++) kit.Box(new Vector3(s * 2.75f + k * 1.1f, 0.45f, 3.35f), new Vector3(0.9f, 0.8f, 0.6f), Swatch.IceDark);
            Shard(shine, new Vector3(s * 2.7f, 3.3f, 1.4f), new Vector3(0f, 0.3f, 1f), 0.5f, 1.3f, Swatch.Ice);
        }

        static GameObject BuildPillar()
        {
            GameObject root = BuildKit.NewObject("GolemPilar");
            var mound = new MeshKit();
            mound.Blob(new Vector3(0f, 0.1f, 0f), new Vector3(2.6f, 0.5f, 2.6f), 1, 0.15f, 520, Swatch.Snow);
            for (int k = 0; k < 5; k++)
            {
                Vector3 around = Quaternion.Euler(0f, k * 72f + 10f, 0f) * Vector3.forward;
                mound.Box(around * 2.3f + Vector3.up * 0.2f, Quaternion.Euler(20f, k * 72f, 15f), new Vector3(0.8f, 0.5f, 0.7f), Swatch.IceDark);
            }
            BuildKit.AddMesh(root, SaveMesh(mound, "GolemPilarBase"), lit);
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            var column = new MeshKit();
            Shard(column, Vector3.down * 0.5f, Vector3.up, 1.3f, 7.8f, Swatch.Ice);
            Shard(column, new Vector3(1f, -0.5f, 0.4f), new Vector3(0.35f, 1f, 0.15f), 0.7f, 4.6f, Swatch.IceDark);
            Shard(column, new Vector3(-0.9f, -0.5f, -0.5f), new Vector3(-0.3f, 1f, -0.2f), 0.6f, 3.8f, Swatch.IceDark);
            BuildKit.AddMesh(body, SaveMesh(column, "GolemPilar"), lit);
            var core = new MeshKit();
            Shard(core, new Vector3(0.2f, 0f, 0.9f), new Vector3(0.1f, 1f, 0.3f), 0.35f, 5.8f, Swatch.Crystal);
            Shard(core, new Vector3(-0.3f, 0f, -1f), new Vector3(-0.1f, 1f, -0.3f), 0.3f, 4.4f, Swatch.Crystal);
            BuildKit.AddMesh(BuildKit.NewObject("Brilho", body.transform), SaveMesh(core, "GolemPilarBrilho"), glow, false);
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

        static GameObject BuildCrystal()
        {
            GameObject root = BuildKit.NewObject("CristalGolem", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            GolemCrystal crystal = root.AddComponent<GolemCrystal>();
            CapsuleCollider capsule = root.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0f, 2.3f, 0f);
            capsule.radius = 1.35f;
            capsule.height = 4.8f;
            GameObject stand = BuildKit.NewObject("Base", root.transform, Layers.boss);
            var rock = new MeshKit();
            rock.Blob(new Vector3(0f, 0.2f, 0f), new Vector3(1.9f, 0.7f, 1.9f), 1, 0.12f, 540, Swatch.TundraRock);
            rock.Blob(new Vector3(0f, 0.55f, 0f), new Vector3(1.5f, 0.35f, 1.5f), 1, 0.12f, 541, Swatch.Snow);
            for (int k = 0; k < 4; k++)
            {
                Vector3 around = Quaternion.Euler(0f, k * 90f + 30f, 0f) * Vector3.forward;
                rock.Box(around * 1.7f + Vector3.up * 0.3f, Quaternion.Euler(15f, k * 90f, 10f), new Vector3(0.7f, 0.6f, 0.6f), Swatch.IceDark);
            }
            BuildKit.AddMesh(stand, SaveMesh(rock, "CristalGolemBase"), lit);
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.boss);
            var ice = new MeshKit();
            Shard(ice, new Vector3(0.8f, 0.4f, 0.3f), new Vector3(0.5f, 1f, 0.2f), 0.5f, 2.4f, Swatch.IceDark);
            Shard(ice, new Vector3(-0.7f, 0.4f, -0.4f), new Vector3(-0.5f, 1f, -0.3f), 0.45f, 2f, Swatch.Ice);
            BuildKit.AddMesh(visual, SaveMesh(ice, "CristalGolemLados"), lit);
            GameObject shineNode = BuildKit.NewObject("Brilho", visual.transform, Layers.boss);
            var shine = new MeshKit();
            Shard(shine, new Vector3(0f, 0.4f, 0f), Vector3.up, 0.95f, 4.4f, Swatch.Crystal);
            Shard(shine, new Vector3(0.2f, 0.4f, 0.7f), new Vector3(0.2f, 1f, 0.6f), 0.4f, 2.2f, Swatch.Frost);
            MeshRenderer shineRenderer = BuildKit.AddMesh(shineNode, SaveMesh(shine, "CristalGolem"), glow, false);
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
            crystal.glowRenderers = new Renderer[] { shineRenderer };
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

        static MeshKit At(Vector3 pivot)
        {
            var kit = new MeshKit();
            kit.matrix = Matrix4x4.Translate(-pivot);
            return kit;
        }

        static Transform Node(string name, Transform parent, Vector3 pivot, Vector3 parentPivot)
        {
            Transform node = BuildKit.NewObject(name, parent, Layers.boss).transform;
            node.localPosition = pivot - parentPivot;
            return node;
        }

        static void Dress(Transform node, MeshKit kit, MeshKit shine, string meshName)
        {
            if (kit != null && kit.vertexCount > 0) BuildKit.AddMesh(node.gameObject, SaveMesh(kit, meshName), lit);
            if (shine == null || shine.vertexCount == 0) return;
            GameObject child = BuildKit.NewObject(node.name + "Brilho", node, Layers.boss);
            glows.Add(BuildKit.AddMesh(child, SaveMesh(shine, meshName + "Brilho"), glow, false));
        }

        static Mesh SaveMesh(MeshKit kit, string name) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static Matrix4x4 Turn(Vector3 pivot, Vector3 euler) => Matrix4x4.Translate(pivot) * Matrix4x4.Rotate(Quaternion.Euler(euler)) * Matrix4x4.Translate(-pivot);

        static void Limb(MeshKit kit, Vector3 from, Vector3 to, float thickness, Swatch swatch)
        {
            Vector3 delta = to - from;
            kit.Box((from + to) * 0.5f, Quaternion.FromToRotation(Vector3.up, delta), new Vector3(thickness, delta.magnitude, thickness), swatch);
        }

        static void Lump(MeshKit kit, Vector3 from, Vector3 to, float thickness, int seed, Swatch swatch)
        {
            Vector3 delta = to - from;
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS((from + to) * 0.5f, Quaternion.FromToRotation(Vector3.up, delta), Vector3.one);
            kit.Blob(Vector3.zero, new Vector3(thickness * 0.5f, delta.magnitude * 0.5f + thickness * 0.15f, thickness * 0.5f), 1, 0.06f, seed, swatch);
            kit.matrix = previous;
        }

        static void Spike(MeshKit kit, Vector3 basePosition, Vector3 direction, float radius, float length, Swatch swatch)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(basePosition, Quaternion.FromToRotation(Vector3.up, direction.normalized), Vector3.one);
            kit.Prism(Vector3.zero, radius, 0f, length, radius < 0.2f ? 4 : 5, swatch);
            kit.matrix = previous;
        }

        static void Shard(MeshKit kit, Vector3 basePosition, Vector3 direction, float radius, float length, Swatch swatch)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(basePosition, Quaternion.FromToRotation(Vector3.up, direction.normalized), Vector3.one);
            kit.Prism(Vector3.zero, radius * 0.8f, radius, length * 0.7f, 6, swatch);
            kit.Prism(Vector3.up * length * 0.7f, radius, 0f, length * 0.3f, 6, swatch);
            kit.matrix = previous;
        }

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
            Grow(system, 1f, 0f);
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
            Grow(system, 1f, 0.2f);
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

        static void Grow(ParticleSystem system, float start, float end)
        {
            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            float peak = Mathf.Max(start, 1f);
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, start), new Keyframe(0.55f, peak), new Keyframe(1f, end)));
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
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return BuildKit.SavePrefab(root, localFolder + "/" + root.name + ".prefab");
        }
    }
}
