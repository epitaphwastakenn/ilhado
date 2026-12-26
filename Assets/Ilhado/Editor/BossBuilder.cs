using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class BossBuilder
    {
        public const string bossFolder = AssetPaths.netPrefabs + "/Bosses";
        public const string minionFolder = bossFolder + "/Minions";
        public const string localFolder = AssetPaths.localPrefabs + "/Bosses";
        public const string meshFolder = AssetPaths.meshes + "/Bosses";
        public const string relicFolder = AssetPaths.itemsFolder + "/Relic";
        public const string resourcesFolder = AssetPaths.root + "/Resources";
        public const string libraryPath = resourcesFolder + "/" + BossFx.resourcePath + ".asset";
        public const string decalMaterialPath = AssetPaths.materials + "/BossDecal.mat";
        public const string beamMaterialPath = AssetPaths.materials + "/BossBeam.mat";

        struct BurstSpec
        {
            public int count;
            public float lifetime;
            public float speed;
            public float size;
            public Swatch light;
            public Swatch dark;
            public float gravity;
            public float cone;
            public float radius;
            public float tilt;
        }

        static Material lit;
        static Material glow;
        static Material particle;
        static Material flash;
        static Material decal;
        static Material beam;
        static GameObject minionVanish;
        static GameObject minionStep;

        public static void Run()
        {
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            flash = BuildKit.Load<Material>(AssetPaths.flashMaterial);
            BuildKit.EnsureFolder(bossFolder);
            BuildKit.EnsureFolder(minionFolder);
            BuildKit.EnsureFolder(localFolder);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(relicFolder);
            BuildKit.EnsureFolder(resourcesFolder);
            decal = TransparentMaterial("BossDecal", Color.white, decalMaterialPath);
            beam = TransparentMaterial("BossBeam", new Color(1f, 0.84f, 0.32f, 0.2f), beamMaterialPath);
            BossShapes.BuildMaterials();
            BossPuffs.BuildMaterials();
            BuildLibrary();
            BuildChest();
            BuildRelics();
            BuildMinionVfx();
            BuildReiGosma();
            BuildCaranguejo();
            BuildArvore();
            AssetDatabase.SaveAssets();
            BossBuilderTundra.Run();
            BossBuilderDesert.Run();
            BossBuilderCervo.Run();
            BossBuilderDragao.Run();
            BossBuilderGaleao.Run();
            BossBuilderMedusa.Run();
            BossBuilderRei.Run();
            BossBuilderFortaleza.Run();
            AssetDatabase.SaveAssets();
            Debug.Log($"[Builder] Chefes: {AllBossPrefabs().Length} prefabs de chefe.");
        }

        public static GameObject[] AllBossPrefabs()
        {
            var result = new List<GameObject>();
            if (!AssetDatabase.IsValidFolder(bossFolder)) return result.ToArray();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { bossFolder }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null && prefab.GetComponent<BossBase>() != null) result.Add(prefab);
            }
            result.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return result.ToArray();
        }

        public static BossFx LoadLibrary() => AssetDatabase.LoadAssetAtPath<BossFx>(libraryPath);

        public static void Configure(BossDirector director)
        {
            if (director == null) return;
            director.bossPrefabs = AllBossPrefabs();
            director.chestPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetPaths.bossChestPrefab);
        }

        static Material TransparentMaterial(string materialName, Color color, string path)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader URP Unlit não encontrado para {materialName}.");
            var material = new Material(shader) { name = materialName };
            Texture2D palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            if (palette != null)
            {
                material.SetTexture("_BaseMap", palette);
                material.mainTexture = palette;
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            material.enableInstancing = true;
            return BuildKit.SaveAsset(material, path);
        }

        static Mesh SaveMesh(MeshKit kit, string name) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static GameObject Part(string name, Transform parent, Mesh mesh, Material material, Vector3 position)
        {
            GameObject part = BuildKit.NewObject(name, parent, parent != null ? parent.gameObject.layer : 0);
            part.transform.localPosition = position;
            if (mesh != null) BuildKit.AddMesh(part, mesh, material, material != decal && material != beam);
            return part;
        }

        static GameObject Bone(string name, Transform parent, Vector3 position, BlenderModel model, string path) => BossShapes.Bone(name, parent, position, model, meshFolder + "/" + path);

        static ParticleSystem AddBurst(GameObject target, BurstSpec spec)
        {
            ParticleSystem system = BuildKit.AddBurstParticles(target, particle, spec.count, spec.lifetime, spec.speed, spec.size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(spec.light), (Color)Palette.ColorOf(spec.dark));
            main.gravityModifier = spec.gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(spec.tilt, 0f, 0f);
            shape.angle = spec.cone;
            shape.radius = Mathf.Max(0.01f, spec.radius);
            BossPuffs.Dress(system, spec.light, spec.dark);
            return system;
        }

        static BurstSpec Spec(int count, float lifetime, float speed, float size, Swatch light, Swatch dark)
        {
            return new BurstSpec { count = count, lifetime = lifetime, speed = speed, size = size, light = light, dark = dark, gravity = 1f, cone = 60f, radius = 0.3f, tilt = -90f };
        }

        static BurstSpec Shape(BurstSpec spec, float gravity, float cone, float radius)
        {
            spec.gravity = gravity;
            spec.cone = cone;
            spec.radius = radius;
            return spec;
        }

        static GameObject Effect(string name, float lifetime, params BurstSpec[] bursts)
        {
            GameObject root = BuildKit.NewObject(name);
            for (int i = 0; i < bursts.Length; i++)
            {
                GameObject holder = i == 0 ? root : BuildKit.NewObject(name + "_" + i, root.transform);
                AddBurst(holder, bursts[i]);
            }
            return SaveVfx(root, lifetime);
        }

        static GameObject SaveVfx(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, localFolder + "/" + root.name + ".prefab");
        }

        static ParticleSystem LoopParticles(GameObject target, BurstSpec spec, float rate)
        {
            var system = target.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(spec.lifetime * 0.6f, spec.lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(spec.speed * 0.4f, spec.speed);
            main.startSize = new ParticleSystem.MinMaxCurve(spec.size * 0.5f, spec.size);
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(spec.light), (Color)Palette.ColorOf(spec.dark));
            main.gravityModifier = spec.gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.maxParticles = Mathf.Max(16, spec.count);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.radius = Mathf.Max(0.01f, spec.radius);
            shape.radiusThickness = spec.cone;
            BossPuffs.Dress(system, spec.light, spec.dark);
            return system;
        }

        static void BuildLibrary()
        {
            var library = ScriptableObject.CreateInstance<BossFx>();
            library.telegraphCircle = BuildTelegraphCircle(false);
            library.hazard = BuildTelegraphCircle(true);
            library.telegraphLine = BuildTelegraphLine();
            library.telegraphCone = BuildTelegraphCone();
            library.shockwave = BuildShockwave();
            library.orb = BuildOrb();
            library.orbPop = Effect("BossOrbEstouro", 0.8f, Shape(Spec(16, 0.5f, 5f, 0.35f, Swatch.White, Swatch.White), 1.2f, 70f, 0.2f));
            library.hit = Effect("BossAcerto", 0.5f, Shape(Spec(12, 0.35f, 6f, 0.25f, Swatch.Flash, Swatch.Gold), 1f, 60f, 0.1f));
            library.roar = Effect("BossRugido", 1.2f, Shape(Spec(50, 0.9f, 22f, 1.2f, Swatch.Smoke, Swatch.White), 0f, 88f, 1f), Shape(Spec(18, 1f, 12f, 0.4f, Swatch.RockLight, Swatch.Dirt), 1.6f, 50f, 1f));
            library.arrival = Effect("BossChegada", 1.6f, Shape(Spec(70, 1.4f, 14f, 1.4f, Swatch.Dirt, Swatch.RockMid), 1.5f, 55f, 2f), Shape(Spec(40, 1.2f, 16f, 1.6f, Swatch.Smoke, Swatch.SandWet), 0f, 88f, 1.5f));
            library.death = Effect("BossMorte", 2.2f, Shape(Spec(90, 1.6f, 18f, 0.9f, Swatch.Gold, Swatch.Flash), 1.2f, 70f, 1.5f), Shape(Spec(40, 2f, 6f, 2.2f, Swatch.Smoke, Swatch.White), -0.2f, 60f, 2f));
            library.summon = Effect("BossInvocacao", 1.1f, Shape(Spec(24, 0.9f, 4f, 0.5f, Swatch.Magic, Swatch.LichPurple), -0.3f, 60f, 0.6f));
            library.dust = Effect("BossPoeira", 1f, Shape(Spec(16, 0.8f, 5f, 0.8f, Swatch.Smoke, Swatch.Dirt), 0.2f, 86f, 0.5f));
            library.shield = Effect("BossEscudo", 0.5f, Shape(Spec(10, 0.3f, 5f, 0.3f, Swatch.Frost, Swatch.Crystal), 0f, 60f, 0.1f));
            library.weakSpot = BuildWeakSpot();
            library.flashMaterial = flash;
            BuildKit.SaveAsset(library, libraryPath);
        }

        static GameObject BuildWeakSpot()
        {
            Mesh mark = SaveMesh(BossModels.WeakSpotMark(), "Shared/PontoFraco");
            GameObject root = BuildKit.NewObject("BossPontoFraco");
            GameObject ring = Part("Mira", root.transform, mark, decal, Vector3.zero);
            root.AddComponent<BossWeakSpot>().renderers = ring.GetComponentsInChildren<Renderer>(true);
            return BuildKit.SavePrefab(root, localFolder + "/BossPontoFraco.prefab");
        }

        static GameObject BuildTelegraphCircle(bool hazard)
        {
            Mesh disc = SaveMesh(BossModels.TelegraphDisc(), "Shared/AvisoDisco");
            Mesh ring = SaveMesh(BossModels.TelegraphRing(), "Shared/AvisoAnel");
            string name = hazard ? "BossPerigo" : "BossAvisoCirculo";
            GameObject root = BuildKit.NewObject(name);
            GameObject fill = Part("Fill", root.transform, disc, decal, Vector3.zero);
            GameObject edge = Part("Edge", root.transform, ring, decal, new Vector3(0f, 0.02f, 0f));
            var telegraph = root.AddComponent<BossTelegraph>();
            telegraph.shape = hazard ? BossTelegraphShape.Hazard : BossTelegraphShape.Circle;
            telegraph.fill = fill.transform;
            telegraph.edge = edge.transform;
            if (hazard)
            {
                GameObject bubbles = BuildKit.NewObject("Bolhas", root.transform);
                bubbles.transform.localPosition = new Vector3(0f, 0.1f, 0f);
                var spec = new BurstSpec { count = 160, lifetime = 1.1f, speed = 0.6f, size = 0.45f, light = Swatch.White, dark = Swatch.White, gravity = -0.12f, cone = 1f, radius = 0.95f };
                ParticleSystem system = LoopParticles(bubbles, spec, 20f);
                ParticleSystem.MainModule main = system.main;
                main.playOnAwake = false;
                telegraph.particles = system;
                telegraph.lift = 0.08f;
            }
            return BuildKit.SavePrefab(root, localFolder + "/" + name + ".prefab");
        }

        static GameObject BuildTelegraphLine()
        {
            Mesh quad = SaveMesh(BossModels.UnitQuad(false), "Shared/AvisoFaixa");
            Mesh bar = SaveMesh(BossModels.UnitQuad(true), "Shared/AvisoBorda");
            GameObject root = BuildKit.NewObject("BossAvisoLinha");
            GameObject fill = Part("Fill", root.transform, quad, decal, Vector3.zero);
            string[] names = { "EdgeLeft", "EdgeRight", "EdgeStart", "EdgeEnd" };
            var bars = new Transform[names.Length];
            for (int i = 0; i < names.Length; i++) bars[i] = Part(names[i], root.transform, bar, decal, new Vector3(0f, 0.01f, 0f)).transform;
            var telegraph = root.AddComponent<BossTelegraph>();
            telegraph.shape = BossTelegraphShape.Line;
            telegraph.fill = fill.transform;
            telegraph.bars = bars;
            return BuildKit.SavePrefab(root, localFolder + "/BossAvisoLinha.prefab");
        }

        static GameObject BuildTelegraphCone()
        {
            GameObject root = BuildKit.NewObject("BossAvisoCone");
            GameObject fill = BuildKit.NewObject("Fill", root.transform);
            BuildKit.AddMesh(fill, null, decal, false);
            GameObject edge = BuildKit.NewObject("Edge", root.transform);
            edge.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            BuildKit.AddMesh(edge, null, decal, false);
            var telegraph = root.AddComponent<BossTelegraph>();
            telegraph.shape = BossTelegraphShape.Cone;
            telegraph.fill = fill.transform;
            telegraph.edge = edge.transform;
            telegraph.fillFilter = fill.GetComponent<MeshFilter>();
            telegraph.edgeFilter = edge.GetComponent<MeshFilter>();
            return BuildKit.SavePrefab(root, localFolder + "/BossAvisoCone.prefab");
        }

        static GameObject BuildShockwave()
        {
            Mesh band = SaveMesh(BossModels.ShockwaveBand(), "Shared/OndaChoque");
            GameObject root = BuildKit.NewObject("BossOndaChoque");
            GameObject ring = Part("Anel", root.transform, band, decal, Vector3.zero);
            GameObject dust = BuildKit.NewObject("Poeira", root.transform);
            var spec = new BurstSpec { count = 220, lifetime = 0.7f, speed = 1.5f, size = 1.1f, light = Swatch.Smoke, dark = Swatch.Dirt, gravity = -0.15f, cone = 0f, radius = 1f };
            ParticleSystem system = LoopParticles(dust, spec, 110f);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.scalingMode = ParticleSystemScalingMode.Local;
            var wave = root.AddComponent<BossShockwave>();
            wave.ring = ring.transform;
            wave.renderers = ring.GetComponentsInChildren<Renderer>(true);
            wave.dust = system;
            return BuildKit.SavePrefab(root, localFolder + "/BossOndaChoque.prefab");
        }

        static GameObject BuildOrb()
        {
            Mesh mesh = SaveMesh(BossModels.Orb(), "Shared/Orbe");
            GameObject root = BuildKit.NewObject("BossOrbe");
            Part("Malha", root.transform, mesh, decal, Vector3.zero);
            GameObject trail = BuildKit.NewObject("Rastro", root.transform);
            var spec = new BurstSpec { count = 60, lifetime = 0.5f, speed = 0.3f, size = 0.55f, light = Swatch.White, dark = Swatch.White, gravity = 0f, cone = 1f, radius = 0.2f };
            ParticleSystem system = LoopParticles(trail, spec, 0f);
            ParticleSystem.MainModule main = system.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverDistance = 4f;
            root.AddComponent<VfxPlayer>().lifetime = 20f;
            return BuildKit.SavePrefab(root, localFolder + "/BossOrbe.prefab");
        }

        static void BuildMinionVfx()
        {
            minionVanish = Effect("BossLacaioSumir", 1f, Shape(Spec(26, 0.9f, 3f, 0.5f, Swatch.Smoke, Swatch.White), -0.2f, 80f, 0.4f));
            minionStep = Effect("BossLacaioPasso", 0.7f, Shape(Spec(10, 0.6f, 3f, 0.35f, Swatch.Smoke, Swatch.Dirt), 0.4f, 82f, 0.4f));
        }

        static void BuildChest()
        {
            StorageModel model = StorageModels.BossChest();
            Mesh body = SaveMesh(model.body, "Bau/Corpo");
            Mesh lid = SaveMesh(model.parts[0].kit, "Bau/Tampa");
            Mesh treasure = SaveMesh(model.fill, "Bau/Tesouro");
            Mesh gems = SaveMesh(StorageModels.BossGems(false), "Bau/Joias");
            Mesh lidGems = SaveMesh(StorageModels.BossGems(true), "Bau/TampaJoias");
            Mesh beamMesh = SaveMesh(BossModels.Beam(), "Bau/Feixe");
            GameObject root = BuildKit.NewObject("BossChest", null, Layers.item);
            root.AddComponent<NetworkObject>();
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.65f, 0f);
            trigger.size = new Vector3(2.0f, 1.4f, 1.4f);
            Part("Corpo", root.transform, body, lit, Vector3.zero);
            Part("Joias", root.transform, gems, glow, Vector3.zero);
            GameObject pile = Part("Tesouro", root.transform, treasure, lit, Vector3.zero);
            GameObject hinge = Part("Tampa", root.transform, null, null, model.parts[0].pivot);
            Part("TampaMalha", hinge.transform, lid, lit, Vector3.zero);
            Part("TampaJoias", hinge.transform, lidGems, glow, Vector3.zero);
            GameObject shaft = Part("Feixe", root.transform, beamMesh, beam, new Vector3(0f, 0.3f, 0f));
            GameObject sparkle = BuildKit.NewObject("Brilho", root.transform, Layers.item);
            sparkle.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            var sparkSpec = new BurstSpec { count = 60, lifetime = 1.6f, speed = 0.8f, size = 0.18f, light = Swatch.Flash, dark = Swatch.Gold, gravity = -0.25f, cone = 1f, radius = 1.1f };
            LoopParticles(sparkle, sparkSpec, 14f);
            GameObject lamp = BuildKit.NewObject("Luz", root.transform, Layers.item);
            lamp.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.8f, 0.35f, 1f);
            light.range = 10f;
            light.intensity = 3f;
            light.shadows = LightShadows.None;
            GameObject solid = BuildKit.NewObject("Solid", root.transform, Layers.world);
            var blocker = solid.AddComponent<BoxCollider>();
            blocker.center = new Vector3(0f, 0.45f, 0f);
            blocker.size = new Vector3(1.8f, 0.9f, 1.1f);
            var chest = root.AddComponent<BossChest>();
            chest.width = 8;
            chest.height = 6;
            chest.title = "Baú do Chefe";
            chest.openRange = 4.5f;
            chest.keepOpenRange = 6.5f;
            chest.masculine = true;
            chest.treasure = pile;
            chest.visual = root.AddComponent<ContainerVisual>();
            chest.visual.renderers = System.Array.FindAll(root.GetComponentsInChildren<MeshRenderer>(), renderer => renderer.sharedMaterial == lit);
            chest.visual.pitch = 0.75f;
            chest.lid = hinge.transform;
            chest.lidOpenEuler = new Vector3(-110f, 0f, 0f);
            chest.beam = shaft.transform;
            chest.sparkle = sparkle.transform;
            chest.glow = light;
            chest.glowIntensity = 3f;
            BuildKit.SetLayerRecursively(root, Layers.item);
            solid.layer = Layers.world;
            BuildKit.SavePrefab(root, AssetPaths.bossChestPrefab);
        }

        static void BuildRelics()
        {
            Relic("rei_gosma", "Coroa do Rei Gosma", "A coroa ainda pinga gosma real. Cada tiro se divide em dois, as balas fazem curva atrás dos inimigos e deixam todo mundo grudento. Longa vida ao novo rei!", Stat(StatId.SplitShot, 2f), Stat(StatId.MagneticStrength, 4f), Stat(StatId.GooSlowPercent, 30f));
            Relic("caranguejo_colossal", "Carapaça Colossal", "Um pedaço da casca do Caranguejo Colossal. Você aguenta muito mais pancada e quem te bate de perto sente o dobro. Andar de lado é opcional.", Stat(StatId.DamageReductionPercent, 35f), Stat(StatId.ThornsPercent, 60f), Stat(StatId.MaxHealth, 50f));
            Relic("arvore_ancia", "Semente Ancestral", "Pulsa com a vida da Árvore Anciã. Você se regenera sozinho, todo tiro no chão vira arbusto e as árvores praticamente se cortam sozinhas.", Stat(StatId.HealthRegen, 4f), Stat(StatId.SeedBulletChance, 100f), Stat(StatId.GatherPercent, 200f));
            Relic("yeti_tita", "Coração do Yeti", "Ainda bate, gelado como uma nevasca. Suas balas congelam os alvos, sua vida aumenta e a fome demora a chegar. Cheiro de neve molhada incluso.", Stat(StatId.FrostSlowPercent, 50f), Stat(StatId.MaxHealth, 40f), Stat(StatId.HungerReductionPercent, 50f));
            Relic("lobo_alfa", "Uivo do Alfa", "O espírito do Lobo Alfa corre com você: muito mais velocidade, um pulo extra no ar e vida a cada abate. Uivar para a lua é opcional, mas recomendado.", Stat(StatId.MoveSpeedPercent, 35f), Stat(StatId.ExtraJumps, 1f), Stat(StatId.LifeOnKill, 15f));
            Relic("golem_gelo", "Núcleo de Gelo", "O coração cristalino do Golem de Gelo. Balas mais rápidas, mais fortes e que atravessam até 4 alvos em fila. Frio na espinha garantido.", Stat(StatId.Pierce, 4f), Stat(StatId.ProjectileSpeedPercent, 50f), Stat(StatId.DamagePercent, 30f));
            Relic("escorpiao_imperador", "Ferrão Imperial", "O ferrão dourado do imperador do deserto. Cada tiro envenena, bate mais forte e ricocheteia para outros alvos. Não lamba.", Stat(StatId.PoisonDps, 12f), Stat(StatId.DamagePercent, 25f), Stat(StatId.Ricochet, 2f));
            Relic("verme_areia", "Dente do Verme", "Um dente do tamanho de um braço. As balas quicam em tudo, pulam de alvo em alvo e saem do cano bem mais rápido. Fio dental não incluso.", Stat(StatId.BouncyBullets, 3f), Stat(StatId.Ricochet, 3f), Stat(StatId.FireRatePercent, 25f));
            Relic("mecha_bandido", "Motor do Mecha", "Ainda ronca e cheira a óleo queimado. Transforma qualquer arma em automática, dobra o pente e faz cada bala explodir. O que pode dar errado?", Stat(StatId.AutoFire, 1f), Stat(StatId.ExplosionRadius, 3f), Stat(StatId.ExplosionDamagePercent, 60f), Stat(StatId.MagazinePercent, 100f));
            Relic("rei_oco", "Coroa Oca", "Flutua sozinha, porque não sobrou cabeça para segurar. Veste em você uma armadura de lume que ninguém vê: apanha no seu lugar, some quando quebra e volta quando a poeira baixa. E o Rei, que não tem cabeça, faz questão da dos outros.", Stat(StatId.HollowGuard, 50f), Stat(StatId.HeadshotDamagePercent, 35f), Stat(StatId.NoFallDamage, 1f));
            Relic("farao_lich", "Olho do Faraó", "Vê através das paredes, rouba vida a cada acerto, deixa você planar como um espírito e solta raios entre os inimigos. A maldição vem de brinde.", Stat(StatId.XRayRange, 40f), Stat(StatId.LifeOnHit, 6f), Stat(StatId.Glide, 1f), Stat(StatId.ChainLightning, 2f));
            Relic("cervo_boreal", "Galhada Boreal", "Um par de galhos com um pedaço do céu preso no meio. Cada tiro e cada golpe se repetem sozinhos um instante depois, como um eco colorido. De brinde, você pula feito cervo e cai sem se machucar.", Stat(StatId.EchoShot, 30f), Stat(StatId.JumpHeightPercent, 35f), Stat(StatId.NoFallDamage, 1f));
            Relic("galeao_maldito", "Bússola do Galeão", "A agulha não aponta para o norte: aponta para quem te deve. A cada seis acertos, de tiro ou de lâmina, um canhão fantasma surge atrás de você e cobra a dívida. Ela também fareja moedas e tesouros.", Stat(StatId.GhostCannon, 60f), Stat(StatId.LootLuckPercent, 40f), Stat(StatId.CoinLuckPercent, 60f));
            Relic("medusa_lume", "Sino da Medusa", "O sino que a Medusa engoliu ainda balança sozinho. Segure o pulo no ar e uma campânula de luz desce você devagar; enquanto seus pés não tocarem o chão, cada tiro ou golpe solta uma faísca que salta entre os inimigos. Não pendure na porta de casa.", Stat(StatId.JellyFloat, 1f), Stat(StatId.JumpHeightPercent, 40f), Stat(StatId.ExtraJumps, 1f));
            Relic("fortaleza_viva", "Pedra-Chave", "A pedra que segurava o arco inteiro. A cada 12 segundos, seu próximo acerto faz um sino tocar dentro do alvo: a onda empurra e machuca todo mundo em volta. Vale para bala e para pancada.", Stat(StatId.BellToll, 40f), Stat(StatId.MaxHealth, 40f), Stat(StatId.DamageReductionPercent, 15f));
        }

        static ModEffect Stat(StatId stat, float value) => new ModEffect(stat, value);

        static void Relic(string bossId, string displayName, string description, params ModEffect[] effects)
        {
            string id = "reliquia_" + bossId;
            Mesh mesh = SaveMesh(BossModels.Relic(bossId), "Reliquias/" + id);
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.id = id;
            item.name = id;
            item.displayName = displayName;
            item.description = description;
            item.category = ItemCategory.Relic;
            item.rarity = Rarity.Relic;
            item.width = 2;
            item.height = 2;
            item.maxStack = 1;
            item.price = 5000;
            item.mesh = mesh;
            item.material = glow;
            item.iconEuler = bossId == "galeao_maldito" ? new Vector3(26f, 152f, 0f) : new Vector3(22f, -30f, 0f);
            item.effects = effects;
            string path = relicFolder + "/" + id + ".asset";
            ItemDefinition existing = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (existing != null && item.icon == null) item.icon = existing.icon;
            BuildKit.SaveAsset(item, path);
        }

        static T NewBoss<T>(string name, string bossId, string displayName) where T : BossBase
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
            sync.UseHalfFloatPrecision = true;
            sync.UseUnreliableDeltas = true;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.5f;
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            T boss = root.AddComponent<T>();
            boss.bossId = bossId;
            boss.displayName = displayName;
            boss.relicItemId = "reliquia_" + bossId;
            GameObject rig = BuildKit.NewObject("Rig", root.transform, Layers.boss);
            GameObject visual = BuildKit.NewObject("Visual", rig.transform, Layers.boss);
            boss.rig = rig.transform;
            boss.visual = visual.transform;
            return boss;
        }

        static void Stats(BossBase boss, float health, float damage, float speed, float turn)
        {
            boss.baseHealth = health;
            boss.baseDamage = damage;
            boss.moveSpeed = speed;
            boss.turnSpeed = turn;
        }

        static void Body(BossBase boss, float radius, float height, Vector3 head, float headRadius)
        {
            boss.radius = radius;
            boss.height = height;
            boss.headCenter = head;
            boss.headRadius = headRadius;
        }

        static void AddBox(GameObject target, Vector3 center, Vector3 size)
        {
            var box = target.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void AddSphere(GameObject target, Vector3 center, float radius)
        {
            var sphere = target.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
        }

        static void AddCapsule(GameObject target, Vector3 center, float radius, float height)
        {
            var capsule = target.AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = height;
            capsule.direction = 1;
        }

        static void SaveBoss(BossBase boss, string fileName)
        {
            BuildKit.SetLayerRecursively(boss.gameObject, Layers.boss);
            BuildKit.SavePrefab(boss.gameObject, bossFolder + "/" + fileName + ".prefab");
        }

        static Enemy NewMinion(string name, float radius, float height)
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
            var controller = root.AddComponent<CharacterController>();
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
            animator.vanishVfxPrefab = minionVanish;
            animator.stepVfxPrefab = minionStep;
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.enemy);
            animator.visual = visual.transform;
            return enemy;
        }

        static GameObject SaveMinion(Enemy enemy, string fileName)
        {
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            EnemyBuilder.AddHead(enemy);
            BuildKit.SetLayerRecursively(enemy.gameObject, Layers.enemy);
            if (animator.visual != null) animator.renderers = animator.visual.GetComponentsInChildren<Renderer>(true);
            return BuildKit.SavePrefab(enemy.gameObject, minionFolder + "/" + fileName + ".prefab");
        }

        static GameObject BuildMiniKing()
        {
            Enemy enemy = NewMinion("PrincipeGosma", 1.5f, 3.2f);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            CreatureRig.DressPrincipe(enemy.gameObject, AssetPaths.meshes + "/Enemies", lit, glow, BuildKit.Load<Material>(AssetPaths.eyeMaterial));
            enemy.enemyId = "principe_gosma";
            enemy.displayName = "Príncipe Gosma";
            enemy.maxHealth = 220f;
            enemy.moveSpeed = 3.1f;
            enemy.damage = 11f;
            enemy.attackRange = 2.9f;
            enemy.attackWindup = 0.55f;
            enemy.attackCooldown = 1.5f;
            enemy.lungeSpeed = 3f;
            enemy.hitKnockback = 5f;
            enemy.coinMin = 15;
            enemy.coinMax = 25;
            enemy.lootTableId = "enemy_ilha";
            enemy.moveStyle = MoveStyle.Hop;
            enemy.headFraction = 0.8f;
            enemy.aggroRange = 60f;
            enemy.leashRange = 120f;
            enemy.acceleration = 14f;
            enemy.turnSharpness = 5f;
            enemy.knockbackScale = 0.3f;
            enemy.jumpSpeed = 7f;
            animator.hopHeight = 0.7f;
            animator.strideLength = 2.6f;
            animator.squash = 0.2f;
            animator.vfxScale = 2.4f;
            animator.stepShake = 0.12f;
            animator.deathShake = 0.4f;
            animator.voiceSound = SfxId.EnemyGrowl;
            animator.aggroSound = SfxId.EnemyGrowl;
            animator.voicePitch = 0.8f;
            animator.voiceInterval = 7f;
            animator.attackSound = SfxId.BossSlam;
            animator.deathSound = SfxId.Splash;
            animator.hitVfxPrefab = Effect("PrincipeGosmaAcerto", 0.5f, Shape(Spec(12, 0.35f, 4f, 0.2f, Swatch.SlimeLight, Swatch.SlimeDark), 1.5f, 55f, 0.15f));
            animator.deathVfxPrefab = Effect("PrincipeGosmaMorte", 1.2f, Shape(Spec(40, 0.8f, 8f, 0.35f, Swatch.SlimeLight, Swatch.FleaLight), 1.5f, 70f, 0.5f), Shape(Spec(8, 1f, 6f, 0.2f, Swatch.Gold, Swatch.Coin), 1.6f, 50f, 0.3f));
            return SaveMinion(enemy, "PrincipeGosma");
        }

        static GameObject BuildSapling()
        {
            Enemy enemy = NewMinion("MudaAncia", 0.45f, 2f);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            CreatureRig.DressMuda(enemy.gameObject, AssetPaths.meshes + "/Enemies", lit, glow, BuildKit.Load<Material>(AssetPaths.eyeMaterial));
            enemy.enemyId = "muda_ancia";
            enemy.displayName = "Muda Anciã";
            enemy.maxHealth = 55f;
            enemy.moveSpeed = 4.6f;
            enemy.damage = 8f;
            enemy.attackRange = 1.45f;
            enemy.attackWindup = 0.4f;
            enemy.attackCooldown = 1.1f;
            enemy.lungeSpeed = 2.5f;
            enemy.hitKnockback = 1.2f;
            enemy.coinMin = 2;
            enemy.coinMax = 4;
            enemy.lootTableId = "enemy_ilha";
            enemy.moveStyle = MoveStyle.Hop;
            enemy.headFraction = 0.75f;
            enemy.headCenter = new Vector3(0f, 1.2f, 0.1f);
            enemy.headRadius = 0.34f;
            enemy.aggroRange = 50f;
            enemy.leashRange = 100f;
            enemy.acceleration = 22f;
            enemy.turnSharpness = 9f;
            enemy.knockbackScale = 1f;
            enemy.jumpSpeed = 6.5f;
            animator.hopHeight = 0.35f;
            animator.strideLength = 1.2f;
            animator.squash = 0.14f;
            animator.vfxScale = 1f;
            animator.voiceSound = SfxId.EnemyGrowl;
            animator.aggroSound = SfxId.EnemyGrowl;
            animator.voicePitch = 1.7f;
            animator.voiceInterval = 8f;
            animator.attackSound = SfxId.EnemyAttack;
            animator.deathSound = SfxId.ChopWood;
            animator.hitVfxPrefab = Effect("MudaAnciaAcerto", 0.5f, Shape(Spec(10, 0.4f, 3.5f, 0.15f, Swatch.LeafMid, Swatch.WoodLight), 1.4f, 55f, 0.12f));
            animator.deathVfxPrefab = Effect("MudaAnciaMorte", 1f, Shape(Spec(26, 1f, 5f, 0.25f, Swatch.LeafMid, Swatch.LeafLight), 0.6f, 70f, 0.3f), Shape(Spec(8, 0.8f, 5f, 0.2f, Swatch.WoodLight, Swatch.BarkDark), 1.6f, 50f, 0.2f));
            return SaveMinion(enemy, "MudaAncia");
        }

        static void BuildReiGosma()
        {
            BlenderModel model = BossShapes.Load("rei_gosma");
            GameObject miniKing = BuildMiniKing();
            ReiGosma boss = NewBoss<ReiGosma>("ReiGosma", "rei_gosma", "Rei Gosma");
            GameObject body = Bone("Corpo", boss.visual, Vector3.zero, model, "ReiGosma/Corpo");
            GameObject eyes = Bone("Olhos", body.transform, new Vector3(0f, 6.4f, 5.0f), model, "ReiGosma/Olhos");
            GameObject mouth = Bone("Boca", body.transform, new Vector3(0f, 4.3f, 5.1f), model, "ReiGosma/Boca");
            GameObject crown = Bone("Coroa", boss.visual, new Vector3(0f, 9.25f, 0f), model, "ReiGosma/Coroa");
            Part("Joias", crown.transform, BossShapes.Save(model, "Joias", meshFolder + "/ReiGosma/Joias"), glow, Vector3.zero);
            boss.body = body.transform;
            boss.eyes = eyes.transform;
            boss.mouth = mouth.transform;
            boss.crown = crown.transform;
            boss.miniKingPrefab = miniKing;
            var sway = new List<BossSway.Piece>();
            BossShapes.Loose(sway, body.transform, Vector3.zero, model, "Dentro", meshFolder + "/ReiGosma/Dentro", new BossSway.Piece { swing = new Vector3(1.5f, 2.5f, 1.5f), speed = 0.8f });
            BossShapes.Sway(boss, sway);
            AddCapsule(boss.gameObject, new Vector3(0f, 4.9f, 0f), 5.2f, 9.8f);
            AddSphere(boss.gameObject, new Vector3(0f, 10.2f, 0f), 2.4f);
            Stats(boss, 4800f, 28f, 5f, 120f);
            Body(boss, 5.4f, 10f, new Vector3(0f, 10.3f, 0f), 2.6f);
            boss.roarSound = SfxId.BossRoar;
            boss.roarPitch = 1.15f;
            boss.telegraphSound = SfxId.Spit;
            boss.telegraphPitch = 0.5f;
            boss.telegraphColor = new Color(1f, 0.25f, 0.4f, 1f);
            boss.gooColor = new Color(0.36f, 0.56f, 1f, 1f);
            boss.minionId = "gosma";
            GameObject slam = Effect("ReiGosmaImpacto", 1.4f, Shape(Spec(50, 0.9f, 16f, 0.8f, Swatch.SlimeLight, Swatch.SlimeDark), 1.6f, 85f, 1.5f), Shape(Spec(30, 1f, 12f, 1.2f, Swatch.Smoke, Swatch.Sand), 0.2f, 88f, 2f), Shape(Spec(16, 1f, 10f, 0.4f, Swatch.RockMid, Swatch.Dirt), 2f, 40f, 1f));
            GameObject splash = Effect("ReiGosmaRespingo", 0.8f, Shape(Spec(18, 0.6f, 6f, 0.4f, Swatch.SlimeLight, Swatch.SlimeDark), 1.6f, 60f, 0.3f));
            GameObject split = Effect("ReiGosmaDivisao", 1.2f, Shape(Spec(40, 0.8f, 10f, 0.6f, Swatch.SlimeLight, Swatch.FleaLight), 1.4f, 70f, 0.6f), Shape(Spec(12, 1f, 8f, 0.25f, Swatch.Gold, Swatch.Coin), 1.6f, 50f, 0.4f));
            GameObject death = Effect("ReiGosmaMorte", 1.8f, Shape(Spec(80, 1.2f, 16f, 0.9f, Swatch.SlimeLight, Swatch.FleaLight), 1.4f, 75f, 2f), Shape(Spec(20, 1.4f, 12f, 0.35f, Swatch.Gold, Swatch.Coin), 1.5f, 60f, 1f));
            boss.fx = new[] { slam, splash, split, death };
            boss.fxSlam = 0;
            boss.fxSplash = 1;
            boss.fxSplit = 2;
            boss.deathFxIndex = 3;
            SaveBoss(boss, "ReiGosma");
        }

        static void BuildCaranguejo()
        {
            BlenderModel model = BossShapes.Load("caranguejo_colossal");
            Mesh legLeft = BossShapes.Save(model, "PernaE0", meshFolder + "/Caranguejo/PernaE");
            Mesh legRight = BossShapes.Save(model, "PernaD0", meshFolder + "/Caranguejo/PernaD");
            CaranguejoColossal boss = NewBoss<CaranguejoColossal>("CaranguejoColossal", "caranguejo_colossal", "Caranguejo Colossal");
            GameObject body = Bone("Corpo", boss.visual, Vector3.zero, model, "Caranguejo/Corpo");
            GameObject eyes = Bone("Olhos", body.transform, new Vector3(0f, 7.0f, 3.5f), model, "Caranguejo/Olhos");
            float[] depths = { 2.6f, 0.9f, -0.8f, -2.5f };
            float[] yaws = { 28f, 10f, -10f, -28f };
            var legs = new List<Transform>();
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                for (int k = 0; k < depths.Length; k++)
                {
                    GameObject leg = Part((s == 0 ? "PernaE" : "PernaD") + k, boss.visual, s == 0 ? legLeft : legRight, lit, new Vector3(side * 4.6f, 4.6f, depths[k]));
                    leg.transform.localRotation = Quaternion.Euler(0f, -side * yaws[k], 0f);
                    legs.Add(leg.transform);
                }
            }
            GameObject leftClaw = Bone("GarraE", boss.visual, new Vector3(-4.2f, 4.8f, 3.6f), model, "Caranguejo/GarraE");
            GameObject rightClaw = Bone("GarraD", boss.visual, new Vector3(4.2f, 4.8f, 3.6f), model, "Caranguejo/GarraD");
            GameObject leftPincer = Bone("PincaE", leftClaw.transform, new Vector3(-2.4f, 1.3f, 8.3f), model, "Caranguejo/PincaE");
            GameObject rightPincer = Bone("PincaD", rightClaw.transform, new Vector3(2.4f, 1.3f, 8.3f), model, "Caranguejo/PincaD");
            boss.body = body.transform;
            boss.eyes = eyes.transform;
            boss.legs = legs.ToArray();
            boss.clawLeft = leftClaw.transform;
            boss.clawRight = rightClaw.transform;
            boss.pincerLeft = leftPincer.transform;
            boss.pincerRight = rightPincer.transform;
            var sway = new List<BossSway.Piece>();
            BossShapes.Flag(sway, body.transform, Vector3.zero, model, meshFolder + "/Caranguejo/Bandeira");
            BossShapes.Loose(sway, body.transform, Vector3.zero, model, "Vela", meshFolder + "/Caranguejo/Vela", new BossSway.Piece { swing = new Vector3(5f, 0f, 2f), speed = 1.7f });
            BossShapes.Loose(sway, body.transform, Vector3.zero, model, "Algas", meshFolder + "/Caranguejo/Algas", new BossSway.Piece { swing = new Vector3(6f, 0f, 3f), speed = 1.3f });
            BossShapes.Sway(boss, sway);
            AddBox(boss.gameObject, new Vector3(0f, 5.2f, 0f), new Vector3(12.4f, 5.4f, 9.6f));
            AddBox(boss.gameObject, new Vector3(-6.6f, 5.4f, 10f), new Vector3(4f, 3.6f, 8f));
            AddBox(boss.gameObject, new Vector3(6.6f, 5.4f, 10f), new Vector3(4f, 3.6f, 8f));
            AddSphere(boss.gameObject, new Vector3(0f, 9.8f, 4.2f), 2f);
            Stats(boss, 6000f, 30f, 4.5f, 70f);
            Body(boss, 6.2f, 9f, new Vector3(0f, 9.8f, 4.2f), 2.4f);
            boss.roarSound = SfxId.BossRoar;
            boss.roarPitch = 0.75f;
            boss.telegraphSound = SfxId.Whoosh;
            boss.telegraphPitch = 0.5f;
            boss.telegraphColor = new Color(1f, 0.32f, 0.15f, 1f);
            GameObject sweep = Effect("CaranguejoVarrida", 1.1f, new BurstSpec { count = 40, lifetime = 0.8f, speed = 14f, size = 0.7f, light = Swatch.Sand, dark = Swatch.SandWet, gravity = 1.2f, cone = 35f, radius = 1f, tilt = -25f });
            GameObject erupt = Effect("CaranguejoErupcao", 1.6f, Shape(Spec(70, 1.3f, 15f, 1.2f, Swatch.Sand, Swatch.DesertSand), 1.6f, 40f, 2f), Shape(Spec(20, 1.2f, 12f, 0.5f, Swatch.RockMid, Swatch.SandWet), 2f, 35f, 1.5f));
            GameObject trail = Effect("CaranguejoRastro", 0.9f, Shape(Spec(14, 0.7f, 4f, 0.9f, Swatch.Sand, Swatch.Smoke), 0.1f, 85f, 1f));
            GameObject death = Effect("CaranguejoMorte", 2f, Shape(Spec(40, 1.4f, 14f, 0.6f, Swatch.CrabRed, Swatch.CrabShell), 1.8f, 70f, 2f), Shape(Spec(30, 1.8f, 6f, 2f, Swatch.Smoke, Swatch.Sand), -0.1f, 70f, 2f));
            GameObject froth = Effect("CaranguejoEspuma", 1f, new BurstSpec { count = 20, lifetime = 0.8f, speed = 5f, size = 0.4f, light = Swatch.Frost, dark = Swatch.White, gravity = -0.2f, cone = 30f, radius = 0.3f, tilt = -10f });
            boss.fx = new[] { sweep, erupt, trail, death, froth };
            boss.fxSweep = 0;
            boss.fxErupt = 1;
            boss.fxTrail = 2;
            boss.fxFroth = 4;
            boss.deathFxIndex = 3;
            SaveBoss(boss, "CaranguejoColossal");
        }

        static void BuildArvore()
        {
            BlenderModel model = BossShapes.Load("arvore_ancia");
            Mesh spikeMesh = BossShapes.Save(model, "Raiz", meshFolder + "/Arvore/Raiz");
            GameObject sapling = BuildSapling();
            ArvoreAncia boss = NewBoss<ArvoreAncia>("ArvoreAncia", "arvore_ancia", "Árvore Anciã");
            GameObject trunk = Bone("Tronco", boss.visual, Vector3.zero, model, "Arvore/Tronco");
            GameObject eyes = Part("Olhos", trunk.transform, BossShapes.Save(model, "Olhos", meshFolder + "/Arvore/Olhos"), glow, new Vector3(0f, 12.9f, 2.75f));
            GameObject canopy = Bone("Copa", trunk.transform, new Vector3(0f, 14.6f, 0f), model, "Arvore/Galhos");
            GameObject leaves = Bone("Folhas", canopy.transform, Vector3.zero, model, "Arvore/Folhas");
            var sway = new List<BossSway.Piece>();
            BossShapes.Loose(sway, leaves.transform, new Vector3(0f, 14.6f, 0f), model, "Cipos", meshFolder + "/Arvore/Cipos", new BossSway.Piece { swing = new Vector3(3f, 0f, 3f), speed = 1.1f });
            BossShapes.Sway(boss, sway);
            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? -1f : 1f;
                string suffix = s == 0 ? "E" : "D";
                GameObject arm = Bone("Braco" + suffix, trunk.transform, new Vector3(side * 3.1f, 14.0f, 0.2f), model, "Arvore/Braco" + suffix);
                GameObject forearm = Bone("Antebraco" + suffix, arm.transform, new Vector3(side * 1.6f, -4.6f, 0.5f), model, "Arvore/Antebraco" + suffix);
                GameObject leg = Bone("Perna" + suffix, boss.visual, new Vector3(side * 1.7f, 6.4f, 0f), model, "Arvore/Perna" + suffix);
                GameObject foot = Bone("Pe" + suffix, leg.transform, new Vector3(side * 0.3f, -5.2f, 0.1f), model, "Arvore/Pe" + suffix);
                if (s == 0)
                {
                    boss.armLeft = arm.transform;
                    boss.forearmLeft = forearm.transform;
                    boss.legLeft = leg.transform;
                    boss.footLeft = foot.transform;
                }
                else
                {
                    boss.armRight = arm.transform;
                    boss.forearmRight = forearm.transform;
                    boss.legRight = leg.transform;
                    boss.footRight = foot.transform;
                }
            }
            boss.canopy = canopy.transform;
            boss.eyes = eyes.transform;
            boss.canopyRenderers = leaves.GetComponentsInChildren<Renderer>(true);
            boss.saplingPrefab = sapling;
            boss.fallbackMinion = "pulga";
            AddCapsule(boss.gameObject, new Vector3(0f, 10.6f, 0f), 3f, 10f);
            AddSphere(boss.gameObject, new Vector3(0f, 18.6f, 0f), 5.4f);
            AddCapsule(boss.gameObject, new Vector3(-1.8f, 3.2f, 0f), 1.3f, 6.4f);
            AddCapsule(boss.gameObject, new Vector3(1.8f, 3.2f, 0f), 1.3f, 6.4f);
            Stats(boss, 5600f, 31f, 3.3f, 55f);
            Body(boss, 3.6f, 21f, new Vector3(0f, 12.9f, 2.6f), 2f);
            boss.chestTitle = "Baú da Árvore Anciã";
            boss.deathDuration = 6f;
            boss.roarSound = SfxId.BossRoar;
            boss.roarPitch = 0.6f;
            boss.telegraphSound = SfxId.Burrow;
            boss.telegraphPitch = 0.7f;
            boss.telegraphColor = new Color(1f, 0.3f, 0.1f, 1f);
            GameObject spike = BuildRootSpike(spikeMesh);
            GameObject log = Effect("ArvoreTronco", 1.2f, Shape(Spec(30, 0.9f, 10f, 0.4f, Swatch.WoodLight, Swatch.BarkDark), 1.8f, 60f, 0.6f), Shape(Spec(20, 1f, 8f, 1f, Swatch.Smoke, Swatch.Dirt), 0.2f, 85f, 1f));
            GameObject leafBurst = Effect("ArvoreFolhas", 1.6f, Shape(Spec(36, 1.4f, 6f, 0.45f, Swatch.LeafMid, Swatch.LeafLight), 0.3f, 70f, 0.8f));
            GameObject fire = FireBuilder.TreeFire("ArvoreFogo");
            GameObject thorns = Effect("ArvoreEspinhos", 1.1f, Shape(Spec(50, 0.8f, 18f, 0.6f, Swatch.TreantMoss, Swatch.LeafDark), 0.8f, 87f, 2f), Shape(Spec(20, 1f, 12f, 0.4f, Swatch.TreantBark, Swatch.BarkDark), 1.6f, 60f, 1.5f));
            GameObject death = Effect("ArvoreMorte", 2.4f, Shape(Spec(90, 2f, 10f, 0.6f, Swatch.LeafMid, Swatch.LeafLight), 0.4f, 80f, 4f), Shape(Spec(30, 1.5f, 12f, 0.5f, Swatch.WoodLight, Swatch.BarkDark), 1.6f, 60f, 2f));
            boss.fx = new[] { spike, log, leafBurst, fire, thorns, death };
            boss.fxRoot = 0;
            boss.fxLog = 1;
            boss.fxLeaves = 2;
            boss.fxFire = 3;
            boss.fxThorns = 4;
            boss.deathFxIndex = 5;
            SaveBoss(boss, "ArvoreAncia");
        }

        static GameObject BuildRootSpike(Mesh mesh)
        {
            GameObject root = BuildKit.NewObject("ArvoreRaiz");
            GameObject body = Part("Corpo", root.transform, mesh, lit, Vector3.zero);
            GameObject dirt = BuildKit.NewObject("Terra", root.transform);
            ParticleSystem burst = AddBurst(dirt, Shape(Spec(16, 0.8f, 7f, 0.45f, Swatch.Dirt, Swatch.RockMid), 1.8f, 45f, 0.6f));
            var spike = root.AddComponent<BossSpike>();
            spike.body = body.transform;
            spike.bursts = new[] { burst };
            spike.depth = 3.6f;
            spike.riseTime = 0.12f;
            spike.holdTime = 0.85f;
            spike.sinkTime = 0.45f;
            return BuildKit.SavePrefab(root, localFolder + "/ArvoreRaiz.prefab");
        }
    }
}
