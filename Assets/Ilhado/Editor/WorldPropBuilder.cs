using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public struct FloraPrefab
    {
        public GameObject prefab;
        public FloraInfo info;
        public Mesh far;
    }

    public sealed class WorldProps
    {
        public FloraPrefab sapling;
        public FloraPrefab tree;
        public FloraPrefab roundTree;
        public FloraPrefab tallTree;
        public FloraPrefab giantTree;
        public FloraPrefab kapok;
        public FloraPrefab ipePink;
        public FloraPrefab ipeYellow;
        public FloraPrefab palm;
        public FloraPrefab palmCurved;
        public FloraPrefab palmLeaning;
        public FloraPrefab datePalm;
        public FloraPrefab pineSapling;
        public FloraPrefab pine;
        public FloraPrefab tallPine;
        public FloraPrefab giantPine;
        public FloraPrefab snowySapling;
        public FloraPrefab snowyPine;
        public FloraPrefab snowyTallPine;
        public FloraPrefab snowyGiantPine;
        public FloraPrefab birch;
        public FloraPrefab goldenBirch;
        public FloraPrefab snag;
        public FloraPrefab deadSnowy;
        public FloraPrefab deadTree;
        public FloraPrefab bigDeadTree;
        public FloraPrefab joshua;
        public FloraPrefab bigJoshua;
        public FloraPrefab acacia;
        public FloraPrefab saguaro;
        public FloraPrefab saguaroMedium;
        public FloraPrefab saguaroYoung;
        public FloraPrefab barrel;
        public FloraPrefab pricklyPear;
        public FloraPrefab fruitCactus;
        public FloraPrefab berryBush;
        public FloraPrefab snowyBerryBush;
        public FloraPrefab bush;
        public FloraPrefab bushLarge;
        public FloraPrefab snowyBush;
        public FloraPrefab fern;
        public FloraPrefab fernLarge;
        public FloraPrefab groundCover;
        public FloraPrefab twigs;
        public FloraPrefab mushrooms;
        public FloraPrefab brownMushrooms;
        public FloraPrefab log;
        public FloraPrefab snowyLog;
        public FloraPrefab dryLog;
        public FloraPrefab stump;
        public FloraPrefab snowyStump;
        public FloraPrefab dryStump;
        public FloraPrefab rockIsland;
        public FloraPrefab slabIsland;
        public FloraPrefab rockTundra;
        public FloraPrefab slabTundra;
        public FloraPrefab rockDesert;
        public FloraPrefab slabDesert;
        public FloraPrefab metalIsland;
        public FloraPrefab metalTundra;
        public FloraPrefab metalDesert;
        public FloraPrefab boulderIsland;
        public FloraPrefab tallBoulderIsland;
        public FloraPrefab boulderTundra;
        public FloraPrefab tallBoulderTundra;
        public FloraPrefab boulderDesert;
        public FloraPrefab mesaRock;
        public GameObject grassIsland;
        public GameObject tallGrass;
        public GameObject grassTundra;
        public GameObject grassDesert;
        public GameObject flowers;
        public GameObject dryBush;
        public GameObject driftwood;
        public GameObject pebbles;
        public GameObject sandPebbles;
        public GameObject iceChunk;
        public GameObject snowMound;
    }

    public static class WorldPropBuilder
    {
        public const string meshFolder = AssetPaths.meshes + "/World";
        public const string propFolder = AssetPaths.localPrefabs + "/World";
        public const string vfxFolder = AssetPaths.localPrefabs + "/Vfx/World";
        public const string waterPrefabPath = propFolder + "/Agua.prefab";
        public const string plantedBushPrefabPath = AssetPaths.netPrefabs + "/World/PlantedBush.prefab";
        public const string campfirePrefabPath = propFolder + "/Luzes/Fogueira.prefab";
        public const string lampPrefabPath = propFolder + "/Luzes/Lampiao.prefab";
        public const string beaconPrefabPath = propFolder + "/Luzes/Farol.prefab";
        public const string blinkPrefabPath = propFolder + "/Luzes/Pisca.prefab";
        public const string torchPrefabPath = propFolder + "/Luzes/Tocha.prefab";
        public const string snowAmbiencePath = vfxFolder + "/NeveAmbiente.prefab";
        public const string dustAmbiencePath = vfxFolder + "/PoeiraAmbiente.prefab";
        public const string fireflyAmbiencePath = vfxFolder + "/Vagalumes.prefab";

        public static WorldProps Build(Material litMaterial, Material glowMaterial, Material waterMaterial, Material particleMaterial)
        {
            var factory = new WorldPropFactory(litMaterial, glowMaterial, particleMaterial);
            return factory.Build(waterMaterial);
        }
    }

    public struct BurstShape
    {
        public int count;
        public float lifetime;
        public float speed;
        public float size;
        public float gravity;

        public BurstShape(int count, float lifetime, float speed, float size, float gravity)
        {
            this.count = count;
            this.lifetime = lifetime;
            this.speed = speed;
            this.size = size;
            this.gravity = gravity;
        }
    }

    public struct NodeSpec
    {
        public ResourceKind kind;
        public float maxHealth;
        public string itemId;
        public int yieldPerHit;
        public GameObject hitVfx;
        public GameObject depleteVfx;
        public float vfxHeight;
    }

    public sealed partial class WorldPropFactory
    {
        const float goldenAngle = 2.39996f;
        const string meshFolder = WorldPropBuilder.meshFolder;
        const string propFolder = WorldPropBuilder.propFolder;
        const string vfxFolder = WorldPropBuilder.vfxFolder;

        readonly Material lit;
        readonly Material glow;
        readonly Material particle;
        GameObject woodChips;
        GameObject rockChips;
        GameObject sparks;
        GameObject leafBurst;
        GameObject palmBurst;
        GameObject needleBurst;
        GameObject snowBurst;
        GameObject dustBurst;
        GameObject berryBurst;

        public WorldPropFactory(Material litMaterial, Material glowMaterial, Material particleMaterial)
        {
            lit = litMaterial;
            glow = glowMaterial;
            particle = particleMaterial;
        }

        public WorldProps Build(Material waterMaterial)
        {
            BuildEffects();
            var props = new WorldProps();
            BuildFlora(props);
            props.grassIsland = Grass("Grama", Swatch.GrassLight, Swatch.GrassMid, 0.38f, 5);
            props.tallGrass = Grass("Capim Alto", Swatch.GrassMid, Swatch.GrassDark, 0.7f, 7);
            props.grassTundra = Grass("Grama Congelada", Swatch.FrozenGrass, Swatch.SnowShadow, 0.38f, 5);
            props.grassDesert = Grass("Capim Seco", Swatch.DryBush, Swatch.Clay, 0.42f, 6);
            props.flowers = Flowers();
            props.dryBush = DryBush();
            props.driftwood = Driftwood();
            props.pebbles = Pebbles("Pedrinhas", Swatch.RockLight, Swatch.RockMid);
            props.sandPebbles = Pebbles("Pedrinhas do Deserto", Swatch.SandstoneDark, Swatch.Clay);
            props.iceChunk = IceChunk();
            props.snowMound = SnowMound();
            BuildWater(waterMaterial);
            BuildPlantedBush();
            BuildLights();
            BuildAmbience();
            return props;
        }

        void BuildEffects()
        {
            woodChips = Burst("LascasMadeira", new BurstShape(12, 0.7f, 3.6f, 0.12f, 1.5f), Swatch.WoodLight, Swatch.BarkDark);
            rockChips = Burst("LascasPedra", new BurstShape(12, 0.6f, 3.8f, 0.12f, 1.7f), Swatch.RockLight, Swatch.RockDark);
            sparks = Burst("Faiscas", new BurstShape(14, 0.35f, 5.5f, 0.07f, 1f), Swatch.Flash, Swatch.Gold);
            leafBurst = Burst("FolhasCaindo", new BurstShape(26, 1.5f, 4f, 0.2f, 0.35f), Swatch.LeafLight, Swatch.LeafDark);
            palmBurst = Burst("FolhasPalmeira", new BurstShape(20, 1.3f, 3.5f, 0.22f, 0.4f), Swatch.PalmLeaf, Swatch.LeafMid);
            needleBurst = Burst("Agulhas", new BurstShape(22, 1.2f, 3.5f, 0.15f, 0.5f), Swatch.LeafDark, Swatch.LeafMid);
            snowBurst = Burst("NeveCaindo", new BurstShape(30, 1.4f, 3.2f, 0.22f, 0.25f), Swatch.Snow, Swatch.SnowShadow);
            dustBurst = Burst("Poeira", new BurstShape(18, 0.9f, 2.4f, 0.38f, 0.15f), Swatch.RockLight, Swatch.Clay);
            berryBurst = Burst("FrutinhasPop", new BurstShape(12, 0.55f, 3.2f, 0.13f, 1.4f), Swatch.Berry, Swatch.BushGreen);
        }

        GameObject Burst(string name, BurstShape shape, Swatch light, Swatch dark)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem system = BuildKit.AddBurstParticles(root, particle, shape.count, shape.lifetime, shape.speed, shape.size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.gravityModifier = shape.gravity;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            ParticleSystem.ShapeModule emitter = system.shape;
            emitter.shapeType = ParticleSystemShapeType.Sphere;
            emitter.radius = 0.25f;
            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            root.AddComponent<VfxPlayer>().lifetime = shape.lifetime + 0.3f;
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        GameObject SaveProp(string name, MeshKit kit, bool shadows)
        {
            Mesh mesh = BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");
            GameObject root = BuildKit.NewObject(name, null, Layers.world);
            BuildKit.AddMesh(root, mesh, lit, shadows);
            return root;
        }

        static ResourceNode AddNode(GameObject root, NodeSpec spec)
        {
            var node = root.AddComponent<ResourceNode>();
            node.kind = spec.kind;
            node.maxHealth = spec.maxHealth;
            node.yieldItemId = spec.itemId;
            node.yieldPerHit = spec.yieldPerHit;
            node.hitVfx = spec.hitVfx;
            node.depleteVfx = spec.depleteVfx;
            node.vfxHeight = spec.vfxHeight;
            return node;
        }

        GameObject Save(GameObject root) => BuildKit.SavePrefab(root, propFolder + "/" + root.name + ".prefab");

        void AddInteraction(GameObject root, Vector3 center, float radius)
        {
            GameObject interaction = BuildKit.NewObject("Interacao", root.transform, Layers.item);
            var trigger = interaction.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.center = center;
            trigger.radius = radius;
            interaction.AddComponent<BerryBush>();
        }

        GameObject Grass(string name, Swatch light, Swatch mid, float height, int bladeCount)
        {
            var kit = new MeshKit();
            var random = new System.Random(77 + bladeCount);
            for (int i = 0; i < bladeCount; i++)
            {
                float angle = i * goldenAngle + (float)random.NextDouble() * 0.6f;
                float distance = i == 0 ? 0f : 0.08f + (float)random.NextDouble() * 0.14f;
                var basePosition = new Vector3(Mathf.Cos(angle) * distance, -0.05f, Mathf.Sin(angle) * distance);
                float bladeHeight = height * (0.85f + (float)random.NextDouble() * 0.5f);
                float tiltX = ((float)random.NextDouble() * 2f - 1f) * 18f;
                float tiltZ = ((float)random.NextDouble() * 2f - 1f) * 18f;
                float yaw = (float)random.NextDouble() * 120f;
                kit.matrix = Matrix4x4.TRS(basePosition, Quaternion.Euler(tiltX, yaw, tiltZ), Vector3.one);
                Blade(kit, bladeHeight, i % 2 == 0 ? light : mid);
            }
            kit.matrix = Matrix4x4.identity;
            GameObject root = SaveProp(name, kit, false);
            return Save(root);
        }

        static void Blade(MeshKit kit, float height, Swatch swatch)
        {
            Vector3 apex = Vector3.up * height;
            Vector3 inside = Vector3.up * (height * 0.3f);
            for (int s = 0; s < 3; s++)
            {
                float a0 = s * Mathf.PI * 2f / 3f;
                float a1 = (s + 1) * Mathf.PI * 2f / 3f;
                kit.TriangleAround(new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * 0.06f, new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * 0.06f, apex, inside, swatch);
            }
        }

        GameObject Flowers()
        {
            var kit = new MeshKit();
            Swatch[] petals = { Swatch.ClothYellow, Swatch.ClothPink, Swatch.White, Swatch.Berry, Swatch.ClothOrange };
            for (int i = 0; i < 5; i++)
            {
                float angle = i * goldenAngle;
                var basePosition = new Vector3(Mathf.Cos(angle) * 0.15f * i, -0.03f, Mathf.Sin(angle) * 0.15f * i);
                float height = 0.26f + i * 0.04f;
                kit.matrix = Matrix4x4.TRS(basePosition, Quaternion.identity, Vector3.one);
                Blade(kit, height, Swatch.GrassDark);
                kit.matrix = Matrix4x4.identity;
                Vector3 head = basePosition + Vector3.up * (height - 0.02f);
                for (int p = 0; p < 5; p++)
                {
                    float a0 = angle + p * Mathf.PI * 0.4f;
                    float a1 = angle + (p + 1) * Mathf.PI * 0.4f;
                    var tip = new Vector3(Mathf.Cos((a0 + a1) * 0.5f), 0.25f, Mathf.Sin((a0 + a1) * 0.5f)) * 0.1f;
                    kit.TriangleFacing(head, head + new Vector3(Mathf.Cos(a0), 0.4f, Mathf.Sin(a0)) * 0.035f, head + tip, Vector3.up, petals[i % petals.Length]);
                    kit.TriangleFacing(head, head + tip, head + new Vector3(Mathf.Cos(a1), 0.4f, Mathf.Sin(a1)) * 0.035f, Vector3.up, petals[i % petals.Length]);
                }
            }
            GameObject root = SaveProp("Flores", kit, false);
            return Save(root);
        }

        GameObject DryBush()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.28f, 0f), new Vector3(0.5f, 0.32f, 0.48f), 1, 0.3f, 61, direction => direction.y > 0.2f ? Swatch.DryBush : Swatch.DeadWood);
            kit.Blob(new Vector3(0.3f, 0.2f, 0.18f), new Vector3(0.3f, 0.22f, 0.28f), 0, 0.3f, 63, Swatch.DryBush);
            GameObject root = SaveProp("Arbusto Seco", kit, false);
            return Save(root);
        }

        GameObject Driftwood()
        {
            var kit = new MeshKit();
            kit.matrix = Matrix4x4.TRS(new Vector3(-1.1f, 0.12f, 0f), Quaternion.Euler(0f, 0f, -88f), Vector3.one);
            kit.Prism(Vector3.zero, 0.2f, 0.14f, 2.3f, 6, Swatch.DeadWood);
            kit.matrix = Matrix4x4.TRS(new Vector3(0.2f, 0.12f, 0f), Quaternion.Euler(0f, 40f, 0f) * Quaternion.Euler(0f, 0f, -80f), Vector3.one);
            kit.Prism(Vector3.zero, 0.07f, 0.03f, 0.8f, 5, Swatch.DeadWood);
            kit.matrix = Matrix4x4.identity;
            GameObject root = SaveProp("Tronco na Praia", kit, true);
            return Save(root);
        }

        GameObject Pebbles(string name, Swatch light, Swatch dark)
        {
            var kit = new MeshKit();
            for (int i = 0; i < 4; i++)
            {
                float angle = i * goldenAngle;
                kit.Blob(new Vector3(Mathf.Cos(angle) * 0.25f * i, 0.04f, Mathf.Sin(angle) * 0.25f * i), new Vector3(0.14f, 0.07f, 0.12f) * (1f + (i % 2) * 0.4f), 0, 0.2f, 80 + i, i % 2 == 0 ? light : dark);
            }
            GameObject root = SaveProp(name, kit, false);
            return Save(root);
        }

        GameObject IceChunk()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.15f, 0f), new Vector3(0.9f, 0.3f, 0.7f), 1, 0.15f, 91, direction => direction.y > 0.3f ? Swatch.Ice : Swatch.IceDark);
            kit.Blob(new Vector3(0.7f, 0.1f, 0.4f), new Vector3(0.45f, 0.2f, 0.4f), 0, 0.15f, 93, Swatch.Ice);
            GameObject root = SaveProp("Gelo", kit, true);
            return Save(root);
        }

        GameObject SnowMound()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.05f, 0f), new Vector3(1.1f, 0.35f, 0.9f), 1, 0.12f, 95, direction => direction.y > 0.1f ? Swatch.Snow : Swatch.SnowShadow);
            GameObject root = SaveProp("Monte de Neve", kit, false);
            return Save(root);
        }

        void BuildWater(Material water)
        {
            const float extent = 1200f;
            const int cellCount = 40;
            float cell = extent / cellCount;
            float start = -extent * 0.5f;
            var kit = new MeshKit();
            for (int z = 0; z < cellCount; z++)
            {
                for (int x = 0; x < cellCount; x++)
                {
                    float x0 = start + x * cell;
                    float z0 = start + z * cell;
                    kit.QuadFacing(new Vector3(x0, 0f, z0), new Vector3(x0 + cell, 0f, z0), new Vector3(x0 + cell, 0f, z0 + cell), new Vector3(x0, 0f, z0 + cell), Vector3.up, Swatch.WaterShallow);
                }
            }
            Mesh mesh = BuildKit.SaveMesh(kit, meshFolder + "/Agua.asset");
            GameObject root = BuildKit.NewObject("Agua");
            MeshRenderer waterRenderer = BuildKit.AddMesh(root, mesh, water, false);
            waterRenderer.receiveShadows = true;
            BuildKit.SavePrefab(root, WorldPropBuilder.waterPrefabPath);
        }

        void BuildPlantedBush()
        {
            GameObject root = BuildKit.NewObject("PlantedBush", null, Layers.item);
            root.AddComponent<NetworkObject>();
            var center = new Vector3(0f, 0.42f, 0f);
            var radii = new Vector3(0.55f, 0.42f, 0.52f);
            var kit = new MeshKit();
            kit.Blob(center, radii, 1, 0.15f, 101, direction => direction.y > -0.35f ? Swatch.BushGreen : Swatch.LeafDark);
            kit.Blob(new Vector3(0.26f, 0.3f, 0.18f), new Vector3(0.34f, 0.3f, 0.32f), 1, 0.15f, 103, Swatch.LeafMid);
            Mesh bodyMesh = BuildKit.SaveMesh(kit, meshFolder + "/Arbusto Plantado.asset");
            GameObject body = BuildKit.NewObject("Corpo", root.transform, Layers.item);
            BuildKit.AddMesh(body, bodyMesh, lit, true);
            var berryKit = new MeshKit();
            for (int i = 0; i < 7; i++)
            {
                float angle = i * goldenAngle;
                float y = Mathf.Lerp(0.7f, 0f, (i + 0.5f) / 7f);
                float ring = Mathf.Sqrt(1f - y * y);
                var direction = new Vector3(Mathf.Cos(angle) * ring, y, Mathf.Sin(angle) * ring);
                berryKit.Blob(center + Vector3.Scale(direction, radii) * 1.04f, Vector3.one * 0.09f, 0, 0.12f, 110 + i, Swatch.Berry);
            }
            Mesh berryMesh = BuildKit.SaveMesh(berryKit, meshFolder + "/Arbusto Plantado Frutinhas.asset");
            GameObject berries = BuildKit.NewObject("Frutinhas", body.transform, Layers.item);
            BuildKit.AddMesh(berries, berryMesh, lit, false);
            var trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.center = center;
            trigger.radius = 0.9f;
            var bush = root.AddComponent<PlantedBush>();
            bush.body = body.transform;
            bush.berries = berries.transform;
            bush.harvestVfx = berryBurst;
            BuildKit.SavePrefab(root, WorldPropBuilder.plantedBushPrefabPath);
        }

        void BuildLights()
        {
            GameObject campfire = BuildKit.NewObject("Fogueira");
            var campfireLamp = campfire.AddComponent<PoiLamp>();
            campfireLamp.nightOnly = false;
            campfireLamp.flicker = 0.35f;
            campfireLamp.lamp = AddPointLight(campfire, new Vector3(0f, 0.9f, 0f), new Color(1f, 0.6f, 0.28f), 15f, 7f);
            campfireLamp.flame = AddFlames(campfire, 0.24f, 1f, 22f);
            BuildingBuilder.AddWorldCampfire(campfire);
            BuildKit.SavePrefab(campfire, WorldPropBuilder.campfirePrefabPath);
            GameObject torch = BuildKit.NewObject("Tocha");
            var torchLamp = torch.AddComponent<PoiLamp>();
            torchLamp.nightOnly = false;
            torchLamp.flicker = 0.3f;
            torchLamp.lamp = AddPointLight(torch, new Vector3(0f, 0.6f, 0f), new Color(1f, 0.58f, 0.25f), 12f, 4.5f);
            torchLamp.flame = AddFlames(torch, 0.16f, 0.7f, 16f);
            BuildKit.SavePrefab(torch, WorldPropBuilder.torchPrefabPath);
            GameObject lamp = BuildKit.NewObject("Lampiao");
            var lampLamp = lamp.AddComponent<PoiLamp>();
            lampLamp.nightOnly = true;
            lampLamp.lamp = AddPointLight(lamp, new Vector3(0f, -0.2f, 0f), new Color(1f, 0.86f, 0.6f), 18f, 7f);
            lampLamp.glow = AddGlowBox(lamp, "Lampada", Vector3.zero, new Vector3(0.26f, 0.08f, 0.26f), Swatch.Flash);
            BuildKit.SavePrefab(lamp, WorldPropBuilder.lampPrefabPath);
            GameObject beacon = BuildKit.NewObject("Farol");
            var beaconLamp = beacon.AddComponent<PoiLamp>();
            beaconLamp.nightOnly = true;
            GameObject spinner = BuildKit.NewObject("Giro", beacon.transform);
            beaconLamp.spinner = spinner.transform;
            beaconLamp.spinSpeed = 42f;
            beaconLamp.lamp = AddSpotLight(spinner, Quaternion.Euler(6f, 0f, 0f), new Color(1f, 0.95f, 0.78f), 120f, 90f, 24f);
            AddSpotLight(spinner, Quaternion.Euler(6f, 180f, 0f), new Color(1f, 0.95f, 0.78f), 120f, 90f, 24f);
            beaconLamp.glow = AddGlowBox(spinner, "Lente", Vector3.zero, new Vector3(0.5f, 0.5f, 1.6f), Swatch.Flash);
            BuildKit.SavePrefab(beacon, WorldPropBuilder.beaconPrefabPath);
            GameObject blink = BuildKit.NewObject("Pisca");
            var blinkLamp = blink.AddComponent<PoiLamp>();
            blinkLamp.nightOnly = false;
            blinkLamp.blinkInterval = 1.6f;
            blinkLamp.lamp = AddPointLight(blink, Vector3.zero, new Color(1f, 0.15f, 0.1f), 8f, 2.6f);
            blinkLamp.glow = AddGlowBox(blink, "Lampada", Vector3.zero, new Vector3(0.32f, 0.32f, 0.32f), Swatch.Red);
            BuildKit.SavePrefab(blink, WorldPropBuilder.blinkPrefabPath);
        }

        void BuildAmbience()
        {
            ParticleSystem snow = Ambient("NeveAmbiente", new Vector3(60f, 60f, 1f), new Vector3(0f, 16f, 0f), 140f, Swatch.Snow);
            ParticleSystem.MainModule snowMain = snow.main;
            snowMain.startLifetime = new ParticleSystem.MinMaxCurve(7f, 9f);
            snowMain.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
            snowMain.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.13f);
            snowMain.gravityModifier = 0.025f;
            snowMain.maxParticles = 1400;
            ParticleSystem.ShapeModule snowShape = snow.shape;
            snowShape.rotation = new Vector3(90f, 0f, 0f);
            Drift(snow, 0.45f, 0.35f);
            BuildKit.SavePrefab(snow.gameObject, WorldPropBuilder.snowAmbiencePath);
            ParticleSystem dust = Ambient("PoeiraAmbiente", new Vector3(44f, 5f, 44f), new Vector3(0f, 2.2f, 0f), 30f, Swatch.DesertSand);
            ParticleSystem.MainModule dustMain = dust.main;
            dustMain.startLifetime = new ParticleSystem.MinMaxCurve(4f, 6f);
            dustMain.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.8f);
            dustMain.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
            dustMain.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(Swatch.DesertSand), (Color)Palette.ColorOf(Swatch.Clay));
            dustMain.maxParticles = 240;
            ParticleSystem.VelocityOverLifetimeModule wind = dust.velocityOverLifetime;
            wind.enabled = true;
            wind.space = ParticleSystemSimulationSpace.World;
            wind.x = new ParticleSystem.MinMaxCurve(1.2f, 2.6f);
            wind.y = new ParticleSystem.MinMaxCurve(-0.1f, 0.2f);
            wind.z = new ParticleSystem.MinMaxCurve(0.3f, 0.9f);
            BuildKit.SavePrefab(dust.gameObject, WorldPropBuilder.dustAmbiencePath);
            ParticleSystem fireflies = Ambient("Vagalumes", new Vector3(34f, 3f, 34f), new Vector3(0f, 1.6f, 0f), 7f, Swatch.Flash);
            ParticleSystem.MainModule fireflyMain = fireflies.main;
            fireflyMain.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
            fireflyMain.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.25f);
            fireflyMain.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.12f);
            fireflyMain.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(Swatch.Flash), (Color)Palette.ColorOf(Swatch.ClothYellow));
            fireflyMain.maxParticles = 60;
            Drift(fireflies, 0.7f, 0.5f);
            BuildKit.SavePrefab(fireflies.gameObject, WorldPropBuilder.fireflyAmbiencePath);
        }

        ParticleSystem Ambient(string name, Vector3 box, Vector3 offset, float rate, Swatch color)
        {
            GameObject root = BuildKit.NewObject(name);
            var system = root.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.duration = 5f;
            main.startColor = (Color)Palette.ColorOf(color);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = box;
            shape.position = offset;
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.15f, 1f), new Keyframe(0.85f, 1f), new Keyframe(1f, 0f)));
            var renderer = root.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particle;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return system;
        }

        static void Drift(ParticleSystem system, float strength, float frequency)
        {
            ParticleSystem.NoiseModule noise = system.noise;
            noise.enabled = true;
            noise.strength = strength;
            noise.frequency = frequency;
            noise.scrollSpeed = 0.2f;
            noise.quality = ParticleSystemNoiseQuality.Low;
        }

        Light AddPointLight(GameObject parent, Vector3 position, Color color, float range, float intensity)
        {
            GameObject lightObject = BuildKit.NewObject("Luz", parent.transform);
            lightObject.transform.localPosition = position;
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }

        Light AddSpotLight(GameObject parent, Quaternion rotation, Color color, float range, float intensity, float angle)
        {
            GameObject lightObject = BuildKit.NewObject("Feixe", parent.transform);
            lightObject.transform.localRotation = rotation;
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.5f;
            light.shadows = LightShadows.None;
            return light;
        }

        MeshRenderer AddGlowBox(GameObject parent, string name, Vector3 position, Vector3 size, Swatch swatch)
        {
            var kit = new MeshKit();
            kit.Box(Vector3.zero, size, swatch);
            Mesh mesh = BuildKit.SaveMesh(kit, meshFolder + "/Luz " + parent.name + " " + name + ".asset");
            GameObject glowObject = BuildKit.NewObject(name, parent.transform);
            glowObject.transform.localPosition = position;
            return BuildKit.AddMesh(glowObject, mesh, glow, false);
        }

        ParticleSystem AddFlames(GameObject parent, float radius, float height, float rate)
        {
            GameObject flames = BuildKit.NewObject("Chamas", parent.transform);
            var system = flames.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f * height, 0.85f * height);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f * height, 1.3f * height);
            main.startSize = new ParticleSystem.MinMaxCurve(radius * 1.2f, radius * 2.2f);
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(Swatch.Fire), (Color)Palette.ColorOf(Swatch.Ember));
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = -0.1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 64;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12f;
            shape.radius = radius;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            var renderer = flames.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particle;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return system;
        }

    }
}
