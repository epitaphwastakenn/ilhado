using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class BossBuilderFortaleza
    {
        public const string bossId = "fortaleza_viva";
        public const string meshFolder = BossBuilder.meshFolder + "/Fortaleza";
        public const string localFolder = BossBuilder.localFolder + "/Fortaleza";
        public const string prefabPath = BossBuilder.bossFolder + "/FortalezaViva.prefab";

        struct Puff
        {
            public int count;
            public float life;
            public float speed;
            public float size;
            public Swatch light;
            public Swatch dark;
            public float gravity;
            public float cone;
            public float radius;
            public float tilt;
        }

        static readonly float[] drumCentres = { -7.675f, -5.7f, -4f, -2.3f, -0.275f, 2.075f };
        static readonly List<Renderer> mortar = new List<Renderer>();
        static BlenderModel model;

        static Material lit => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
        static Material glow => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteGlowMaterial);
        static Material particle => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.particleMaterial);
        static Material decal => AssetDatabase.LoadAssetAtPath<Material>(BossBuilder.decalMaterialPath);

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(localFolder);
            model = BossShapes.Load(bossId);
            mortar.Clear();
            Build();
            GhostBell();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Fortaleza Viva pronta.");
        }

        static void Build()
        {
            GameObject root = NewRoot();
            FortalezaViva castle = root.AddComponent<FortalezaViva>();
            Transform rig = BuildKit.NewObject("Rig", root.transform, Layers.boss).transform;
            Transform visual = BuildKit.NewObject("Visual", rig, Layers.boss).transform;
            castle.rig = rig;
            castle.visual = visual;
            Transform corpo = Dressed("Corpo", visual, Vector3.zero, "Corpo", mortar);
            castle.corpo = corpo;
            Shell(corpo, "Casco", "Casco", false);
            Face(castle, corpo);
            Gate(castle, corpo);
            Belfry(castle, corpo);
            Legs(castle, visual, corpo);
            Arms(castle, root.transform);
            Sentinels(castle, corpo);
            Cloth(castle, corpo);
            Lights(castle, corpo);
            castle.mortar = mortar.ToArray();
            castle.wavePrefab = Wave();
            castle.boltPrefab = Bolt();
            castle.rockPrefab = Rock();
            castle.breathStream = Breath(root.transform);
            castle.fx = Effects();
            castle.deathFxIndex = -1;
            Numbers(castle);
            castle.PoseDormant();
            GameObject saved = BuildKit.SavePrefab(root, prefabPath);
            Debug.Log($"[Builder] Fortaleza Viva: {saved.GetComponentsInChildren<MeshRenderer>(true).Length} malhas, {Triangles(saved)} triângulos.");
        }

        static void Numbers(FortalezaViva castle)
        {
            castle.bossId = bossId;
            castle.displayName = "Fortaleza Viva";
            castle.relicItemId = "reliquia_" + bossId;
            castle.chestTitle = "Baú da Fortaleza Viva";
            castle.baseHealth = 6200f;
            castle.baseDamage = 30f;
            castle.moveSpeed = 4.3f;
            castle.turnSpeed = 46f;
            castle.radius = 8f;
            castle.height = 25f;
            castle.stepHeight = 1.6f;
            castle.aggroRange = 95f;
            castle.leashRange = 150f;
            castle.phaseTwoAt = 0.5f;
            castle.introDuration = 9f;
            castle.deathDuration = 11f;
            castle.contactPush = 0f;
            castle.maxSummons = 0;
            castle.marchPace = 0.95f;
            castle.headCenter = new Vector3(0f, 18f, -4.5f);
            castle.headRadius = 1.5f;
            castle.roarSound = SfxId.FortressRoar;
            castle.roarPitch = 0.9f;
            castle.roarDuration = 2.2f;
            castle.telegraphSound = SfxId.Whoosh;
            castle.telegraphPitch = 0.45f;
            castle.telegraphColor = new Color(1f, 0.4f, 0.12f, 1f);
        }

        static void Face(FortalezaViva castle, Transform corpo)
        {
            var eyes = new List<Renderer>();
            string[] sides = { "E", "D" };
            castle.brows = new Transform[2];
            castle.shutters = new Transform[4];
            for (int i = 0; i < 2; i++)
            {
                Dressed("Olho" + sides[i], corpo, "Olho" + sides[i], eyes);
                castle.brows[i] = Dressed("Cenho" + sides[i], corpo, "Cenho" + sides[i]);
                castle.shutters[i * 2] = Dressed("Folha" + sides[i] + "a", corpo, "Folha" + sides[i] + "a");
                castle.shutters[i * 2 + 1] = Dressed("Folha" + sides[i] + "b", corpo, "Folha" + sides[i] + "b");
            }
            castle.eyes = eyes.ToArray();
            var high = new List<Renderer>();
            var low = new List<Renderer>();
            Dressed("Janelas0", corpo, "Janelas0", high);
            Dressed("Janelas1", corpo, "Janelas1", low);
            Dressed("Janelas2", corpo, "Janelas2", low);
            castle.windowsHigh = high.ToArray();
            castle.windowsLow = low.ToArray();
            castle.hat = Dressed("Chapeu", corpo, "Chapeu");
            var flame = new List<Renderer>();
            castle.crater = Dressed("Cratera", corpo, "Cratera", flame);
            castle.craterGlow = flame.ToArray();
        }

        static void Gate(FortalezaViva castle, Transform corpo)
        {
            castle.grate = Dressed("Grade", corpo, "Grade");
            Box(castle.grate, "GradeCasco", new Vector3(0f, 2.1f, 0f), new Vector3(4.3f, 4.2f, 0.34f));
            castle.bridge = Dressed("Ponte", corpo, "Ponte");
            Box(castle.bridge, "PonteCasco", new Vector3(0f, 0.02f, 3.62f), new Vector3(4.3f, 0.42f, 7.2f));
            castle.doors = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                castle.doors[i] = Dressed(i == 0 ? "PortaE" : "PortaD", corpo, i == 0 ? "PortaE" : "PortaD", mortar);
                Box(castle.doors[i], "PortaCasco", new Vector3(-s * 0.6f, 1.6f, 0f), new Vector3(1.18f, 3.2f, 0.22f));
            }
            var glows = new List<Renderer>();
            castle.heart = Dressed("Coracao", corpo, "Coracao", glows);
            castle.heartGlow = glows.ToArray();
            var pulp = BuildKit.NewObject("CoracaoAlvo", castle.heart, Layers.boss).AddComponent<SphereCollider>();
            pulp.radius = 1.15f;
            Mesh link = BossShapes.Save(model, "Elo", meshFolder + "/Elo");
            castle.links = new Transform[20];
            Transform chains = BuildKit.NewObject("Correntes", corpo, Layers.boss).transform;
            for (int i = 0; i < castle.links.Length; i++)
            {
                GameObject node = BuildKit.NewObject("Elo" + i, chains, Layers.boss);
                BuildKit.AddMesh(node, link, lit, i % 2 == 0);
                castle.links[i] = node.transform;
            }
        }

        static void Belfry(FortalezaViva castle, Transform corpo)
        {
            castle.bell = Dressed("Sino", corpo, "Sino");
            Vector3 pivot = model.Part("Sino").pivot;
            castle.clapper = BossShapes.Bone("Badalo", castle.bell, model.Part("Badalo").pivot - pivot, model, meshFolder + "/Badalo").transform;
            var target = BuildKit.NewObject("SinoAlvo", castle.bell, Layers.boss).AddComponent<SphereCollider>();
            target.center = new Vector3(0f, -1.3f, 0f);
            target.radius = 1.12f;
            GameObject use = BuildKit.NewObject("SinoUso", corpo, Layers.item);
            use.transform.localPosition = pivot + new Vector3(0f, -2.2f, 0f);
            var reach = use.AddComponent<BoxCollider>();
            reach.isTrigger = true;
            reach.size = new Vector3(2.3f, 3.2f, 2.3f);
            use.AddComponent<FortalezaSino>().castle = castle;
        }

        static void Legs(FortalezaViva castle, Transform visual, Transform corpo)
        {
            castle.buttresses = new Transform[4];
            castle.towers = new Transform[4];
            castle.drums = new Transform[12];
            castle.drumShells = new Collider[12];
            var lamps = new List<Renderer>();
            for (int i = 0; i < 4; i++)
            {
                Transform beam = Dressed("Arco" + i, corpo, Vector3.zero, "Arco" + i, mortar);
                Box(beam, "ArcoCasco", new Vector3(0f, -0.1f, 2.85f), new Vector3(1.56f, 1.9f, 5.7f));
                castle.buttresses[i] = beam;
                Transform tower = BuildKit.NewObject("Torre" + i, visual, Layers.boss).transform;
                castle.towers[i] = tower;
                var flesh = BuildKit.NewObject("TorreAlvo", tower, Layers.boss).AddComponent<CapsuleCollider>();
                flesh.center = new Vector3(0f, -4.4f, 0f);
                flesh.radius = 1.7f;
                flesh.height = 8.4f;
                if (i > 1)
                {
                    BossShapes.Dress(tower.gameObject, model, "Torre" + i, meshFolder + "/Torre" + i, mortar);
                    Dressed("Luzes" + i, tower, Vector3.zero, "Luzes" + i, lamps);
                    for (int p = 0; p < 6; p++) Shell(tower, "Casco" + p, "CascoTambor" + p, true).transform.localPosition = new Vector3(0f, drumCentres[p], 0f);
                    continue;
                }
                for (int p = 0; p < 6; p++)
                {
                    Transform drum = BuildKit.NewObject("Tambor" + i + p, tower, Layers.boss).transform;
                    drum.localPosition = new Vector3(0f, drumCentres[p], 0f);
                    BossShapes.Dress(drum.gameObject, model, "Tambor0" + p, meshFolder + "/Tambor" + p, mortar);
                    castle.drums[i * 6 + p] = drum;
                    castle.drumShells[i * 6 + p] = Shell(drum, "Casco", "CascoTambor" + p, true);
                }
            }
            castle.windowsLegs = lamps.ToArray();
        }

        static void Arms(FortalezaViva castle, Transform root)
        {
            castle.ballistas = new Transform[2];
            castle.arms = new Transform[2];
            castle.darts = new Transform[2];
            castle.sights = new Transform[2];
            castle.sightRenderers = new Renderer[2];
            var tips = new List<Renderer>();
            var line = new MeshKit();
            line.Box(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 1f, 1f), Swatch.White);
            Mesh sight = BuildKit.SaveMesh(line, meshFolder + "/Mira.asset");
            for (int i = 0; i < 2; i++)
            {
                Transform crown = castle.drums[i * 6 + 5];
                castle.ballistas[i] = Dressed("Balista" + i, crown, new Vector3(0f, 0.25f, 0f), "BalistaE");
                castle.arms[i] = Dressed("Arma" + i, castle.ballistas[i], new Vector3(0f, 0.95f, 0f), "ArmaE");
                castle.darts[i] = Dressed("Virote" + i, castle.arms[i], new Vector3(0f, 0.34f, 0.55f), "ViroteE", tips);
                GameObject beam = BuildKit.NewObject("Mira" + i, root, Layers.boss);
                castle.sightRenderers[i] = BuildKit.AddMesh(beam, sight, decal, false);
                castle.sights[i] = beam.transform;
                beam.SetActive(false);
            }
            castle.boltGlow = tips.ToArray();
        }

        static void Sentinels(FortalezaViva castle, Transform corpo)
        {
            Vector3[] places = { new Vector3(-3.75f, 8.5f, 4.75f), new Vector3(3.1f, 6.18f, 3.5f), new Vector3(2.9f, 9.08f, -5.75f) };
            float[] yaws = { -8f, 14f, 160f };
            var helms = new List<Renderer>();
            castle.sentinels = new Transform[3];
            castle.sentinelArms = new Transform[3];
            castle.sentinelHelms = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                Transform body = Dressed("Sentinela" + i, corpo, places[i], "Sentinela0");
                body.localRotation = Quaternion.Euler(0f, yaws[i], 0f);
                castle.sentinels[i] = body;
                castle.sentinelArms[i] = Dressed("Braco" + i, body, new Vector3(0.42f, 1.5f, 0f), "Braco0");
                castle.sentinelHelms[i] = Dressed("Elmo" + i, body, new Vector3(0f, 1.72f, 0.02f), "Elmo0", helms);
                Box(body, "SentinelaCasco", new Vector3(0f, 1.1f, 0f), new Vector3(0.9f, 2.2f, 0.8f));
            }
            castle.helmGlow = helms.ToArray();
        }

        static void Cloth(FortalezaViva castle, Transform corpo)
        {
            var sway = new List<BossSway.Piece>();
            BossShapes.Flag(sway, corpo, Vector3.zero, model, meshFolder + "/Bandeira");
            BossShapes.Loose(sway, corpo, Vector3.zero, model, "Destrocos", meshFolder + "/Destrocos", new BossSway.Piece { spin = new Vector3(0f, 5f, 0f), swing = new Vector3(1.6f, 0f, 1.6f), speed = 0.6f }, mortar);
            BossShapes.Sway(castle, sway);
        }

        static void Lights(FortalezaViva castle, Transform corpo)
        {
            castle.faceLight = Lamp("LuzRosto", corpo, new Vector3(0f, 6f, 9.2f), new Color(1f, 0.7f, 0.36f, 1f), 17f, 2.4f);
            castle.heartLight = Lamp("LuzCoracao", castle.heart, new Vector3(0f, 0.3f, 1.4f), new Color(0.45f, 0.9f, 1f, 1f), 17f, 3f);
        }

        static Light Lamp(string name, Transform parent, Vector3 place, Color color, float range, float power)
        {
            GameObject node = BuildKit.NewObject(name, parent, Layers.boss);
            node.transform.localPosition = place;
            var lamp = node.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.range = range;
            lamp.intensity = power;
            lamp.shadows = LightShadows.None;
            lamp.enabled = false;
            return lamp;
        }

        static GameObject NewRoot()
        {
            GameObject root = BuildKit.NewObject("FortalezaViva", null, Layers.boss);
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
            sync.PositionThreshold = 0.005f;
            sync.RotAngleThreshold = 0.1f;
            Rigidbody body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            return root;
        }

        static Transform Dressed(string name, Transform parent, string part, List<Renderer> glows = null)
        {
            Vector3 pivot = model.Has(part) ? model.Part(part).pivot : model.Part(part + "_Brilho").pivot;
            return Dressed(name, parent, pivot, part, glows);
        }

        static Transform Dressed(string name, Transform parent, Vector3 place, string part, List<Renderer> glows = null)
        {
            GameObject node = BuildKit.NewObject(name, parent, Layers.boss);
            node.transform.localPosition = place;
            BossShapes.Dress(node, model, part, meshFolder + "/" + part, glows);
            return node.transform;
        }

        static MeshCollider Shell(Transform parent, string name, string part, bool convex)
        {
            GameObject node = BuildKit.NewObject(name, parent, Layers.vehicleHull);
            var shell = node.AddComponent<MeshCollider>();
            shell.sharedMesh = BossShapes.Save(model, part, meshFolder + "/" + part);
            shell.convex = convex;
            return shell;
        }

        static void Box(Transform parent, string name, Vector3 center, Vector3 size)
        {
            GameObject node = BuildKit.NewObject(name, parent, Layers.vehicleHull);
            var box = node.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static long Triangles(GameObject root)
        {
            long total = 0;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true)) if (filter.sharedMesh != null) total += filter.sharedMesh.GetIndexCount(0) / 3;
            return total;
        }

        static GameObject[] Effects()
        {
            var effects = new GameObject[FortalezaViva.fxCount];
            Puff dust = Dust(18, 1.4f, 5.5f, 2.4f, 2f);
            effects[FortalezaViva.fxStep] = Effect("FortalezaPasso", 1.4f, dust, Stones(12, 1f, 7f, 0.5f, 1.6f), Clods(8, 1f, 6f, 0.4f, 1.4f));
            effects[FortalezaViva.fxSlam] = Effect("FortalezaImpacto", 2f, Dust(30, 1.6f, 12f, 3f, 3f), Stones(26, 1.3f, 12f, 0.65f, 2.2f), Splinters(16, 1.1f, 10f, 0.5f, 1.6f), Clods(18, 1.2f, 10f, 0.5f, 2.4f));
            effects[FortalezaViva.fxRubble] = Effect("FortalezaEntulho", 1.6f, Stones(22, 1.2f, 9f, 0.6f, 0.8f), Dust(16, 1.4f, 4.5f, 2.1f, 0.9f), Sparks(14, 0.7f, 7f, 0.22f, 0.5f));
            effects[FortalezaViva.fxToll] = Effect("FortalezaDobre", 1.3f, Gold(46, 1f, 13f, 0.32f, 1f), Gold(24, 1.2f, 6f, 0.5f, 0.6f));
            effects[FortalezaViva.fxFury] = Effect("FortalezaFuria", 1.8f, Sparks(90, 1.2f, 17f, 0.42f, 1.6f), Stones(24, 1.3f, 13f, 0.6f, 1.4f), Dust(20, 1.6f, 8f, 2.8f, 1.8f));
            effects[FortalezaViva.fxDeath] = Effect("FortalezaMorte", 3f, Dust(48, 2.6f, 13f, 4f, 6f), Stones(60, 2f, 14f, 0.8f, 5f), Sparks(110, 2.4f, 11f, 0.4f, 4f), Clods(30, 1.8f, 11f, 0.6f, 5f));
            effects[FortalezaViva.fxFurrow] = Effect("FortalezaSulco", 1.3f, Clods(26, 1f, 11f, 0.45f, 0.8f, 40f, -30f), Dust(14, 1.2f, 6f, 1.9f, 0.8f), Sparks(16, 0.5f, 12f, 0.2f, 0.4f));
            effects[FortalezaViva.fxBurst] = Effect("FortalezaEstouro", 1.2f, Sparks(54, 0.8f, 11f, 0.34f, 0.5f), Splinters(12, 0.9f, 8f, 0.4f, 0.4f), Dust(10, 1f, 4f, 1.6f, 0.6f));
            effects[FortalezaViva.fxSoil] = Falling();
            effects[FortalezaViva.fxSpark] = Effect("FortalezaFagulha", 0.9f, Sparks(7, 0.9f, 2.2f, 0.3f, 0.5f));
            return effects;
        }

        static Puff Dust(int count, float life, float speed, float size, float radius) => new Puff { count = count, life = life, speed = speed, size = size, light = Swatch.Smoke, dark = Swatch.CavernRockLight, gravity = 0.05f, cone = 84f, radius = radius, tilt = -90f };

        static Puff Stones(int count, float life, float speed, float size, float radius) => new Puff { count = count, life = life, speed = speed, size = size, light = Swatch.CastleStone, dark = Swatch.CastleStoneDark, gravity = 2f, cone = 58f, radius = radius, tilt = -90f };

        static Puff Clods(int count, float life, float speed, float size, float radius, float cone = 62f, float tilt = -90f) => new Puff { count = count, life = life, speed = speed, size = size, light = Swatch.Soil, dark = Swatch.CavernRockDark, gravity = 2f, cone = cone, radius = radius, tilt = tilt };

        static Puff Splinters(int count, float life, float speed, float size, float radius) => new Puff { count = count, life = life, speed = speed, size = size, light = Swatch.WoodLight, dark = Swatch.WoodDark, gravity = 1.7f, cone = 60f, radius = radius, tilt = -90f };

        static Puff Sparks(int count, float life, float speed, float size, float radius) => new Puff { count = count, life = life, speed = speed, size = size, light = Swatch.Crystal, dark = Swatch.LumeCyan, gravity = 0.4f, cone = 80f, radius = radius, tilt = -90f };

        static Puff Gold(int count, float life, float speed, float size, float radius) => new Puff { count = count, life = life, speed = speed, size = size, light = Swatch.Flash, dark = Swatch.Gold, gravity = 0f, cone = 88f, radius = radius, tilt = -90f };

        static GameObject Effect(string name, float lifetime, params Puff[] puffs)
        {
            GameObject root = BuildKit.NewObject(name);
            for (int i = 0; i < puffs.Length; i++) Scatter(i == 0 ? root : BuildKit.NewObject(name + "_" + i, root.transform), puffs[i]);
            return SaveVfx(root, lifetime);
        }

        static ParticleSystem Scatter(GameObject host, Puff puff)
        {
            ParticleSystem system = BuildKit.AddBurstParticles(host, particle, puff.count, puff.life, puff.speed, puff.size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(puff.light), (Color)Palette.ColorOf(puff.dark));
            main.gravityModifier = puff.gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(puff.tilt, 0f, 0f);
            shape.angle = puff.cone;
            shape.radius = Mathf.Max(0.01f, puff.radius);
            if (puff.tilt < 0f && puff.size > 1.5f) shape.position = Vector3.up * (puff.size * 0.55f);
            Paint(system, puff);
            return system;
        }

        static GameObject Falling()
        {
            GameObject root = BuildKit.NewObject("FortalezaTerra");
            Puff clods = Clods(18, 1.3f, 2.2f, 0.55f, 2.6f, 20f, 90f);
            clods.gravity = 1.9f;
            Scatter(root, clods);
            Puff stones = Stones(8, 1.3f, 2f, 0.6f, 2.4f);
            stones.tilt = 90f;
            Scatter(BuildKit.NewObject("Pedras", root.transform), stones);
            Puff cloud = Dust(9, 1.8f, 1.6f, 2.4f, 2.4f);
            cloud.tilt = 90f;
            cloud.cone = 40f;
            Scatter(BuildKit.NewObject("Nuvem", root.transform), cloud);
            return SaveVfx(root, 1.8f);
        }

        static GameObject SaveVfx(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, localFolder + "/" + root.name + ".prefab");
        }

        static ParticleSystem Loop(GameObject host, float rate, Puff puff)
        {
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(puff.life * 0.6f, puff.life);
            main.startSpeed = new ParticleSystem.MinMaxCurve(puff.speed * 0.6f, puff.speed);
            main.startSize = new ParticleSystem.MinMaxCurve(puff.size * 0.55f, puff.size);
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(puff.light), (Color)Palette.ColorOf(puff.dark));
            main.gravityModifier = puff.gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.maxParticles = Mathf.Max(24, Mathf.CeilToInt(rate * puff.life * 1.4f));
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(puff.tilt, 0f, 0f);
            shape.angle = puff.cone;
            shape.radius = Mathf.Max(0.01f, puff.radius);
            var renderer = host.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particle;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            Paint(system, puff);
            return system;
        }

        static void Paint(ParticleSystem system, Puff puff)
        {
            bool cloud = puff.light == Swatch.Smoke;
            BossPuffs.Dress(system, puff.light, puff.dark, cloud ? 0.72f : 1f);
            if (!cloud) return;
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(Swatch.CastleStone), (Color)Palette.ColorOf(Swatch.CavernRockLight));
        }

        static void Circle(ParticleSystem system, float radius, float thickness)
        {
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.radius = radius;
            shape.radiusThickness = thickness;
        }

        static ParticleSystem Breath(Transform root)
        {
            GameObject host = BuildKit.NewObject("Sopro", root, Layers.boss);
            host.transform.localPosition = new Vector3(0f, 2.2f, 11f);
            ParticleSystem streaks = Loop(host, 130f, new Puff { life = 1.15f, speed = 1f, size = 0.34f, light = Swatch.Crystal, dark = Swatch.LumeCyan, gravity = 0f, cone = 30f, radius = 1.6f, tilt = 0f });
            Inward(streaks, 21f);
            ParticleSystemRenderer look = host.GetComponent<ParticleSystemRenderer>();
            look.renderMode = ParticleSystemRenderMode.Stretch;
            look.velocityScale = 0.09f;
            look.lengthScale = 1.5f;
            GameObject cloud = BuildKit.NewObject("Nuvem", host.transform, Layers.boss);
            Inward(Loop(cloud, 34f, new Puff { life = 1.3f, speed = 1f, size = 2.6f, light = Swatch.Smoke, dark = Swatch.CavernRockLight, gravity = 0f, cone = 30f, radius = 1.6f, tilt = 0f }), 17f);
            GameObject gravel = BuildKit.NewObject("Cascalho", host.transform, Layers.boss);
            Inward(Loop(gravel, 26f, new Puff { life = 1.2f, speed = 1f, size = 0.42f, light = Swatch.CastleStone, dark = Swatch.Soil, gravity = 0f, cone = 30f, radius = 1.4f, tilt = 0f }), 18f);
            return streaks;
        }

        static void Inward(ParticleSystem system, float speed)
        {
            ParticleSystem.MainModule main = system.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(-speed, -speed * 0.65f);
            main.gravityModifier = 0f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.ConeVolume;
            shape.length = 19f;
            shape.angle = 27f;
            shape.radius = 1.6f;
            shape.rotation = new Vector3(-7f, 0f, 0f);
            ParticleSystem.CollisionModule collision = system.collision;
            collision.enabled = false;
        }

        static FortalezaVirote Bolt()
        {
            GameObject root = BuildKit.NewObject("FortalezaVirote");
            GameObject shaft = BuildKit.NewObject("Haste", root.transform);
            BuildKit.AddMesh(shaft, BossShapes.Save(model, "VirotePreso", meshFolder + "/VirotePreso"), lit);
            GameObject shine = BuildKit.NewObject("Brilho", root.transform);
            BuildKit.AddMesh(shine, BossShapes.Save(model, "VirotePreso_Brilho", meshFolder + "/VirotePresoBrilho"), glow, false);
            GameObject tail = BuildKit.NewObject("Rastro", root.transform);
            tail.transform.localPosition = new Vector3(0f, 0f, -2.2f);
            ParticleSystem trail = Loop(tail, 90f, new Puff { life = 0.42f, speed = 1.2f, size = 0.42f, light = Swatch.Crystal, dark = Swatch.LumeCyan, gravity = 0f, cone = 12f, radius = 0.12f, tilt = 180f });
            ParticleSystem.EmissionModule emission = trail.emission;
            emission.rateOverDistance = 1.6f;
            GameObject dirt = BuildKit.NewObject("Terra", root.transform);
            dirt.transform.localPosition = new Vector3(0f, -0.4f, 1.6f);
            ParticleSystem soil = Loop(dirt, 150f, new Puff { life = 0.8f, speed = 9f, size = 0.42f, light = Swatch.Soil, dark = Swatch.CavernRockDark, gravity = 1.9f, cone = 34f, radius = 0.4f, tilt = -58f });
            FortalezaVirote bolt = root.AddComponent<FortalezaVirote>();
            bolt.shaft = shaft.transform;
            bolt.glow = shine.transform;
            bolt.trail = trail;
            bolt.soil = soil;
            return BuildKit.SavePrefab(root, localFolder + "/FortalezaVirote.prefab").GetComponent<FortalezaVirote>();
        }

        static FortalezaPedra Rock()
        {
            GameObject root = BuildKit.NewObject("FortalezaPedra");
            GameObject stone = BuildKit.NewObject("Pedra", root.transform);
            stone.transform.localScale = Vector3.one * 0.72f;
            BossShapes.Dress(stone, model, "Entulho", meshFolder + "/Entulho");
            GameObject tail = BuildKit.NewObject("Poeira", root.transform);
            ParticleSystem dust = Loop(tail, 20f, new Puff { life = 0.8f, speed = 0.6f, size = 0.9f, light = Swatch.Smoke, dark = Swatch.CavernRockLight, gravity = 0f, cone = 30f, radius = 0.3f, tilt = 90f });
            FortalezaPedra rock = root.AddComponent<FortalezaPedra>();
            rock.stone = stone.transform;
            rock.dust = dust;
            return BuildKit.SavePrefab(root, localFolder + "/FortalezaPedra.prefab").GetComponent<FortalezaPedra>();
        }

        static FortalezaOnda Wave()
        {
            const float half = 25f;
            float[] floors = { 0f, 0.42f, 1.1f, 2f };
            float[] tops = { 0.42f, 1.1f, 2f, 3.2f };
            GameObject root = BuildKit.NewObject("FortalezaOnda");
            FortalezaOnda wave = root.AddComponent<FortalezaOnda>();
            var bands = new List<Renderer>();
            var alphas = new List<float>();
            wave.ringSingle = Ring("Anel", root.transform, 1, half, floors, tops, bands, alphas);
            wave.ringTriple = Ring("AnelTriplo", root.transform, 3, half, floors, tops, bands, alphas);
            wave.postsSingle = Posts("Marco", root.transform, 1, half);
            wave.postsTriple = Posts("MarcoTriplo", root.transform, 3, half);
            var paths = new List<Renderer>();
            var edges = new List<Renderer>();
            wave.pathSingle = Path("Passagem", root.transform, 1, half, paths, edges);
            wave.pathTriple = Path("PassagemTripla", root.transform, 3, half, paths, edges);
            wave.bands = bands.ToArray();
            wave.bandAlpha = alphas.ToArray();
            wave.paths = paths.ToArray();
            wave.pathEdges = edges.ToArray();
            wave.gapHalf = half;
            GameObject sparkle = BuildKit.NewObject("Faiscas", root.transform);
            sparkle.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            ParticleSystem sparks = Loop(sparkle, 120f, new Puff { life = 0.7f, speed = 2.6f, size = 0.3f, light = Swatch.Flash, dark = Swatch.Gold, gravity = -0.3f, cone = 1f, radius = 7f, tilt = -90f });
            Circle(sparks, 7f, 0f);
            wave.sparks = sparks;
            return BuildKit.SavePrefab(root, localFolder + "/FortalezaOnda.prefab").GetComponent<FortalezaOnda>();
        }

        static Transform Ring(string name, Transform parent, int gaps, float half, float[] floors, float[] tops, List<Renderer> bands, List<float> alphas)
        {
            float[] strength = { 0.95f, 0.55f, 0.3f, 0.13f };
            Transform ring = BuildKit.NewObject(name, parent).transform;
            for (int b = 0; b < floors.Length; b++)
            {
                var kit = new MeshKit();
                for (int g = 0; g < gaps; g++)
                {
                    float from = g * 360f / gaps + half;
                    float to = (g + 1) * 360f / gaps - half;
                    int pieces = Mathf.CeilToInt((to - from) / 5f);
                    for (int i = 0; i < pieces; i++)
                    {
                        Vector3 p = Way(Mathf.Lerp(from, to, i / (float)pieces));
                        Vector3 q = Way(Mathf.Lerp(from, to, (i + 1) / (float)pieces));
                        kit.QuadFacing(p + Vector3.up * floors[b], q + Vector3.up * floors[b], q + Vector3.up * tops[b], p + Vector3.up * tops[b], (p + q).normalized, Swatch.White);
                    }
                }
                GameObject band = BuildKit.NewObject("Faixa" + b, ring);
                bands.Add(BuildKit.AddMesh(band, BuildKit.SaveMesh(kit, meshFolder + "/Onda" + name + b + ".asset"), decal, false));
                alphas.Add(strength[b]);
            }
            return ring;
        }

        static Transform[] Posts(string name, Transform parent, int gaps, float half)
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 1.7f, 0f), new Vector3(0.24f, 3.4f, 0.24f), Swatch.TorchGlow);
            kit.Box(new Vector3(0f, 3.5f, 0f), Quaternion.Euler(45f, 0f, 45f), new Vector3(0.34f, 0.34f, 0.34f), Swatch.Flash);
            Mesh mesh = BuildKit.SaveMesh(kit, meshFolder + "/OndaMarco.asset");
            var posts = new Transform[gaps * 2];
            for (int i = 0; i < posts.Length; i++)
            {
                GameObject post = BuildKit.NewObject(name + i, parent);
                post.transform.localRotation = Quaternion.Euler(0f, i / 2 * 360f / gaps + (i % 2 == 0 ? -half : half), 0f);
                BuildKit.AddMesh(post, mesh, glow, false);
                posts[i] = post.transform;
            }
            return posts;
        }

        static Transform Path(string name, Transform parent, int gaps, float half, List<Renderer> paths, List<Renderer> edges)
        {
            const float inner = 0.16f;
            const float rim = 0.011f;
            var fill = new MeshKit();
            var edge = new MeshKit();
            for (int g = 0; g < gaps; g++)
            {
                float middle = g * 360f / gaps;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 p = Way(middle + Mathf.Lerp(-half, half, i / 8f));
                    Vector3 q = Way(middle + Mathf.Lerp(-half, half, (i + 1) / 8f));
                    fill.QuadFacing(p * inner, q * inner, q, p, Vector3.up, Swatch.White);
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 way = Way(middle + s * half);
                    Vector3 across = Vector3.Cross(Vector3.up, way) * rim * 0.5f;
                    edge.QuadFacing(way * inner - across, way * inner + across, way + across, way - across, Vector3.up, Swatch.White);
                    for (int k = 0; k < 5; k++)
                    {
                        Vector3 at = Way(middle + s * half * 0.35f * (k % 2)) * (0.26f + k * 0.15f);
                        Vector3 side = Vector3.Cross(Vector3.up, at.normalized) * 0.03f;
                        Vector3 nose = at + at.normalized * 0.04f;
                        if (s > 0) edge.TriangleFacing(at - side, at + side, nose, Vector3.up, Swatch.White);
                    }
                }
            }
            Transform path = BuildKit.NewObject(name, parent).transform;
            paths.Add(BuildKit.AddMesh(BuildKit.NewObject("Chao", path), BuildKit.SaveMesh(fill, meshFolder + "/Onda" + name + ".asset"), decal, false));
            GameObject border = BuildKit.NewObject("Borda", path);
            border.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            edges.Add(BuildKit.AddMesh(border, BuildKit.SaveMesh(edge, meshFolder + "/Onda" + name + "Borda.asset"), decal, false));
            return path;
        }

        static void GhostBell()
        {
            GameObject root = BuildKit.NewObject(BellTollView.resourcePath);
            BellTollView view = root.AddComponent<BellTollView>();
            float[] radii = { 0.05f, 0.17f, 0.27f, 0.32f, 0.36f, 0.45f, 0.57f, 0.6f };
            float[] levels = { 0.62f, 0.58f, 0.46f, 0.26f, 0.02f, -0.24f, -0.42f, -0.52f };
            var shape = new MeshKit();
            const int sides = 12;
            for (int r = 0; r + 1 < radii.Length; r++)
            {
                for (int s = 0; s < sides; s++)
                {
                    Vector3 a = Way(s * 360f / sides);
                    Vector3 b = Way((s + 1) * 360f / sides);
                    shape.QuadFacing(a * radii[r + 1] + Vector3.up * levels[r + 1], b * radii[r + 1] + Vector3.up * levels[r + 1], b * radii[r] + Vector3.up * levels[r], a * radii[r] + Vector3.up * levels[r], (a + b).normalized, r % 3 == 1 ? Swatch.Smoke : Swatch.White);
                }
            }
            shape.Blob(new Vector3(0f, -0.58f, 0f), Vector3.one * 0.13f, 1, 0f, 1, Swatch.White);
            GameObject bell = BuildKit.NewObject("Sino", root.transform);
            view.bellRenderer = BuildKit.AddMesh(bell, BuildKit.SaveMesh(shape, meshFolder + "/SinoFantasma.asset"), decal, false);
            view.bell = bell.transform;
            var ring = new MeshKit();
            BossModels.Band(ring, 1f, 0.55f, 40, Swatch.White);
            BossModels.Annulus(ring, 0.86f, 1f, 40, 0.04f, Swatch.White);
            GameObject wave = BuildKit.NewObject("Onda", root.transform);
            view.waveRenderer = BuildKit.AddMesh(wave, BuildKit.SaveMesh(ring, meshFolder + "/SinoFantasmaOnda.asset"), decal, false);
            view.wave = wave.transform;
            view.burst = Scatter(BuildKit.NewObject("Faiscas", root.transform), Gold(30, 0.7f, 9f, 0.2f, 0.3f));
            Puff cue = Gold(14, 0.8f, 1.7f, 0.12f, 0.35f);
            cue.gravity = -0.25f;
            view.ready = Scatter(BuildKit.NewObject("Pronto", root.transform), cue);
            BuildKit.SavePrefab(root, BossBuilder.resourcesFolder + "/" + BellTollView.resourcePath + ".prefab");
        }

        static Vector3 Way(float degrees) => new Vector3(Mathf.Sin(degrees * Mathf.Deg2Rad), 0f, Mathf.Cos(degrees * Mathf.Deg2Rad));
    }
}
