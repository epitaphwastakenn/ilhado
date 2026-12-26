using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BossBuilderGaleao
    {
        const string meshFolder = AssetPaths.meshes + "/Bosses/Galeao";
        const string vfxFolder = AssetPaths.localPrefabs + "/Bosses/Galeao";
        const string sailMaterialPath = BossShapes.materialFolder + "/VelaFantasma.mat";
        const string seaMaterialPath = BossShapes.materialFolder + "/MarDeTerra.mat";
        const string cannonPath = BossBuilder.resourcesFolder + "/" + GhostCannon.resourcePath + ".prefab";
        const int linkCount = 24;

        static readonly Color ghost = new Color(0.32f, 1f, 0.6f, 1f);
        static readonly Color ghostPale = new Color(0.72f, 1f, 0.86f, 1f);

        struct Puff
        {
            public string name;
            public int count;
            public Vector2 life;
            public Vector2 speed;
            public Vector2 size;
            public float gravity;
            public float cone;
            public float radius;
            public Swatch light;
            public Swatch dark;
            public bool forward;
            public bool spectral;
        }

        static Material lit => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
        static Material particle => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.particleMaterial);

        static readonly Dictionary<string, Transform> nodes = new Dictionary<string, Transform>();
        static BlenderModel model;

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(vfxFolder);
            BuildKit.EnsureFolder(BossBuilder.bossFolder);
            BuildKit.EnsureFolder(BossBuilder.resourcesFolder);
            BuildBoss();
            BuildGhostCannon();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Galeão Maldito e canhão fantasma prontos.");
        }

        static Material SailMaterial()
        {
            Shader shader = Shader.Find("Ilhado/GhostSail");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader Ilhado/GhostSail não encontrado.");
            var material = new Material(shader) { name = "VelaFantasma" };
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            material.SetTexture("_BaseMap", palette);
            material.mainTexture = palette;
            return BuildKit.SaveAsset(material, sailMaterialPath);
        }

        static Material SeaMaterial()
        {
            Shader shader = Shader.Find("Ilhado/EarthSea");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader Ilhado/EarthSea não encontrado.");
            return BuildKit.SaveAsset(new Material(shader) { name = "MarDeTerra" }, seaMaterialPath);
        }

        static Transform Node(string name, string parent, Vector3? shift = null)
        {
            Transform owner = nodes[parent];
            Vector3 from = model.Has(parent) ? model.Part(parent).pivot : Vector3.zero;
            Vector3 place = shift ?? model.Part(name).pivot - from;
            nodes[name] = BossShapes.Bone(name, owner, place, model, meshFolder + "/" + name).transform;
            return nodes[name];
        }

        static Renderer Sail(string name, string parent, Material material)
        {
            Transform owner = nodes[parent];
            GameObject node = BuildKit.NewObject(name, owner, Layers.boss);
            node.transform.localPosition = model.Part(name).pivot - model.Part(parent).pivot;
            nodes[name] = node.transform;
            return BuildKit.AddMesh(node, BossShapes.Save(model, name, meshFolder + "/" + name), material);
        }

        static void BuildBoss()
        {
            model = BossShapes.Load("galeao_maldito");
            nodes.Clear();
            GameObject root = BuildKit.NewObject("GaleaoMaldito", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            Sync(root);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            var boss = root.AddComponent<GaleaoMaldito>();
            GameObject rig = BuildKit.NewObject("Rig", root.transform, Layers.boss);
            GameObject visual = BuildKit.NewObject("Visual", rig.transform, Layers.boss);
            GameObject ship = BuildKit.NewObject("Navio", visual.transform, Layers.boss);
            nodes["Navio"] = ship.transform;
            boss.rig = rig.transform;
            boss.visual = visual.transform;
            boss.ship = ship.transform;
            boss.sternHalf = Node("Popa", "Navio");
            boss.bowHalf = Node("Proa", "Navio");
            boss.heart = Node("Coracao", "Popa", new Vector3(0f, -2.35f, 0.2f));
            boss.rudder = Node("Leme", "Popa");
            boss.wheel = Node("Timao", "Popa");
            boss.captain = Node("Capitao", "Popa");
            Node("Tripulacao", "Popa");
            boss.guns = new[] { Node("CanhoesE", "Popa"), Node("CanhoesD", "Popa") };
            boss.highGuns = new[] { Node("CanhoesAltosE", "Popa"), Node("CanhoesAltosD", "Popa") };
            boss.lids = new[] { Node("TampasE", "Popa"), Node("TampasD", "Popa") };
            boss.mainMast = Node("MastroGrande", "Popa");
            boss.mizzenMast = Node("MastroMezena", "Popa");
            boss.foreMast = Node("MastroProa", "Proa");
            Node("Gurupes", "Proa");
            Node("Figura", "Proa");
            boss.figureHead = Node("CabecaFigura", "Figura");
            boss.bell = Node("Sino", "Proa");
            boss.sternLantern = Node("Farol", "Popa");
            boss.hangingAnchor = Node("Ancora", "Proa");
            boss.lanterns = new[] { Node("FarolPopaE", "Popa"), Node("FarolPopaD", "Popa"), Node("LanternaE", "MastroGrande"), Node("LanternaD", "MastroGrande") };
            boss.ghostFires = new[] { Node("Santelmo", "MastroGrande").gameObject, Node("SantelmoProa", "MastroProa").gameObject };
            GameObject hawse = BuildKit.NewObject("Escovem", nodes["Proa"], Layers.boss);
            hawse.transform.localPosition = new Vector3(1.6f, 4.9f, 10.9f);
            boss.hawse = hawse.transform;
            Dress(boss);
            Solid();
            Tune(boss);
            Anchor(boss, root.transform);
            Spray(boss, ship.transform);
            Swirl(boss, visual.transform);
            Lights();
            boss.fx = Effects();
            boss.deathFxIndex = GaleaoMaldito.fxDeath;
            boss.shotPrefab = Shot();
            boss.raiderPrefab = Raider();
            boss.seaMaterial = SeaMaterial();
            BuildKit.SetLayerRecursively(root, Layers.boss);
            BuildKit.SavePrefab(root, BossBuilder.bossFolder + "/GaleaoMaldito.prefab");
        }

        static void Sync(GameObject root)
        {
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
            sync.RotAngleThreshold = 0.2f;
        }

        static void Dress(GaleaoMaldito boss)
        {
            Material material = SailMaterial();
            var square = new Vector4(0f, 0f, 1f, 4.6f);
            var along = new Vector4(1f, 0f, 0f, 5.5f);
            boss.sails = new[]
            {
                Sail("VelaGrande", "MastroGrande", material),
                Sail("VelaGavea", "MastroGrande", material),
                Sail("VelaJoanete", "MastroGrande", material),
                Sail("VelaTraquete", "MastroProa", material),
                Sail("VelaVelacho", "MastroProa", material),
                Sail("VelaLatina", "MastroMezena", material),
                Sail("VelaBujarrona", "Gurupes", material),
                Sail("VelaGiba", "Gurupes", material)
            };
            boss.sailAxes = new[] { square, square, new Vector4(0f, 0f, 1f, 3f), square, square, along, along, along };
            var sway = new List<BossSway.Piece>();
            BossShapes.Flag(sway, nodes["MastroGrande"], model.Part("MastroGrande").pivot, model, meshFolder + "/Bandeira");
            BossShapes.Loose(sway, nodes["MastroGrande"], model.Part("MastroGrande").pivot, model, "AlgasGrande", meshFolder + "/AlgasGrande", new BossSway.Piece { swing = new Vector3(5f, 0f, 3f), speed = 1.4f });
            BossShapes.Loose(sway, nodes["MastroProa"], model.Part("MastroProa").pivot, model, "AlgasProa", meshFolder + "/AlgasProa", new BossSway.Piece { swing = new Vector3(6f, 0f, 3f), speed = 1.5f, delay = 0.8f });
            BossShapes.Loose(sway, nodes["Gurupes"], model.Part("Gurupes").pivot, model, "AlgasGurupes", meshFolder + "/AlgasGurupes", new BossSway.Piece { swing = new Vector3(4f, 0f, 9f), speed = 1.2f, delay = 1.6f });
            BossShapes.Sway(boss, sway);
        }

        static void Solid()
        {
            GameObject stern = nodes["Popa"].gameObject;
            Box(stern, new Vector3(0f, 0.7f, -5.1f), new Vector3(6.8f, 7.8f, 11f));
            Box(stern, new Vector3(0f, 6.9f, -8.1f), new Vector3(5.6f, 5f, 6.4f));
            GameObject bow = nodes["Proa"].gameObject;
            Box(bow, new Vector3(0f, 0.7f, 3.9f), new Vector3(6.4f, 7.8f, 7f));
            Box(bow, new Vector3(0f, 1.7f, 9f), new Vector3(3.4f, 7f, 3.6f));
            Box(bow, new Vector3(0f, 6.4f, 8.2f), new Vector3(5.6f, 2.8f, 4.6f));
            Post(nodes["MastroGrande"].gameObject, new Vector3(0f, 9.2f, -0.35f), 0.6f, 18.4f);
            Post(nodes["MastroProa"].gameObject, new Vector3(0f, 6.8f, 0.17f), 0.52f, 13.6f);
            Post(nodes["MastroMezena"].gameObject, new Vector3(0f, 5.2f, -0.3f), 0.45f, 10.4f);
            Box(nodes["VelaGrande"].gameObject, new Vector3(0f, -2.7f, 1.6f), new Vector3(11.4f, 4.6f, 0.9f));
            Box(nodes["VelaGavea"].gameObject, new Vector3(0f, -2.4f, 1.3f), new Vector3(9.4f, 4.2f, 0.8f));
            Box(nodes["VelaJoanete"].gameObject, new Vector3(0f, -1.6f, 0.8f), new Vector3(5.8f, 2.8f, 0.7f));
            Box(nodes["VelaTraquete"].gameObject, new Vector3(0f, -1.9f, 1.2f), new Vector3(9f, 3.2f, 0.8f));
            Box(nodes["VelaVelacho"].gameObject, new Vector3(0f, -2.1f, 1.1f), new Vector3(7.4f, 3.8f, 0.8f));
            Ball(nodes["Farol"].gameObject, new Vector3(0f, 1.6f, 0f), 1.45f);
            Ball(nodes["Coracao"].gameObject, Vector3.zero, 1.15f);
        }

        static void Tune(GaleaoMaldito boss)
        {
            boss.bossId = "galeao_maldito";
            boss.displayName = "Galeão Maldito";
            boss.relicItemId = "reliquia_galeao_maldito";
            boss.chestTitle = "Baú do Galeão Maldito";
            boss.baseHealth = 5600f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 7.4f;
            boss.turnSpeed = 40f;
            boss.radius = 5.4f;
            boss.height = 21f;
            boss.headCenter = new Vector3(0f, 13.15f, -12.35f);
            boss.headRadius = 1.5f;
            boss.introDuration = 5.6f;
            boss.deathDuration = 9f;
            boss.contactPush = 0f;
            boss.marchPace = 0.95f;
            boss.crushPerSecond = 300f;
            boss.roarSound = SfxId.GalleonRoar;
            boss.roarPitch = 1f;
            boss.telegraphSound = SfxId.GalleonCreak;
            boss.telegraphPitch = 1.1f;
            boss.telegraphColor = new Color(1f, 0.36f, 0.12f, 1f);
            boss.spiritColor = ghost;
        }

        static void Anchor(GaleaoMaldito boss, Transform root)
        {
            GameObject thrown = BuildKit.NewObject("AncoraVoando", root, Layers.boss);
            BossShapes.Dress(thrown, model, "Ancora", meshFolder + "/Ancora");
            Box(thrown, new Vector3(0f, -2f, 0f), new Vector3(3.8f, 4.4f, 2.6f));
            var anchor = thrown.AddComponent<GalleonAnchor>();
            anchor.ship = boss;
            Mesh link = BossShapes.Save(model, "Elo", meshFolder + "/Elo");
            GameObject chain = BuildKit.NewObject("Corrente", root, Layers.boss);
            anchor.links = new Transform[linkCount];
            for (int i = 0; i < linkCount; i++)
            {
                GameObject piece = BuildKit.NewObject("Elo" + i, chain.transform, Layers.boss);
                BuildKit.AddMesh(piece, link, lit, false);
                piece.SetActive(false);
                anchor.links[i] = piece.transform;
            }
            thrown.SetActive(false);
            boss.anchor = anchor;
        }

        static void Spray(GaleaoMaldito boss, Transform ship)
        {
            boss.earthSpray = new ParticleSystem[2];
            boss.foamSpray = new ParticleSystem[2];
            for (int side = 0; side < 2; side++)
            {
                float hand = side == 0 ? -1f : 1f;
                GameObject bow = BuildKit.NewObject("Borrifo" + side, ship, Layers.boss);
                bow.transform.localPosition = new Vector3(hand * 1.7f, 0.2f, 8.6f);
                bow.transform.localRotation = Quaternion.LookRotation(new Vector3(hand * 1f, 0.95f, 0.35f));
                boss.earthSpray[side] = Loop(bow.transform, new Puff { name = "Terra", count = 90, life = new Vector2(0.6f, 1.15f), speed = new Vector2(4f, 9f), size = new Vector2(0.18f, 0.62f), gravity = 1.7f, cone = 24f, radius = 1.1f, light = Swatch.Dirt, dark = Swatch.RootDark, forward = true });
                boss.foamSpray[side] = Loop(bow.transform, new Puff { name = "Espuma", count = 80, life = new Vector2(0.5f, 1f), speed = new Vector2(3.5f, 8f), size = new Vector2(0.1f, 0.3f), gravity = 1f, cone = 30f, radius = 1.2f, light = Swatch.LichGlow, dark = Swatch.LichGlow, forward = true, spectral = true });
            }
            GameObject fog = BuildKit.NewObject("Bruma", ship, Layers.boss);
            fog.transform.localPosition = new Vector3(0f, 0.4f, -1f);
            boss.mist = Loop(fog.transform, new Puff { name = "Nevoa", count = 60, life = new Vector2(2.4f, 4f), speed = new Vector2(0.2f, 0.8f), size = new Vector2(2.4f, 4.2f), gravity = -0.02f, cone = 88f, radius = 6f, light = Swatch.GhostBlue, dark = Swatch.GhostBlue, spectral = true });
            ParticleSystem.ShapeModule shape = boss.mist.shape;
            shape.scale = new Vector3(0.75f, 1.9f, 1f);
            ParticleSystem.MainModule main = boss.mist.main;
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.42f, 0.86f, 0.66f, 0.5f), new Color(0.3f, 0.62f, 0.56f, 0.35f));
            GameObject soul = BuildKit.NewObject("Almas", ship, Layers.boss);
            soul.transform.localPosition = new Vector3(0f, 5f, 0f);
            boss.souls = Loop(soul.transform, new Puff { name = "Subindo", count = 160, life = new Vector2(2.4f, 4.6f), speed = new Vector2(1f, 3f), size = new Vector2(0.25f, 0.8f), gravity = -0.35f, cone = 35f, radius = 6f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true });
        }

        static void Swirl(GaleaoMaldito boss, Transform visual)
        {
            GameObject holder = BuildKit.NewObject("Redemoinho", visual, Layers.boss);
            holder.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            boss.swirl = new[]
            {
                Orbit(holder.transform, new Puff { name = "Destrocos", count = 220, life = new Vector2(4.5f, 6.5f), speed = new Vector2(0f, 0.3f), size = new Vector2(0.25f, 0.8f), radius = 21f, light = Swatch.GhostWood, dark = Swatch.RootDark }),
                Orbit(holder.transform, new Puff { name = "Fagulhas", count = 300, life = new Vector2(3.5f, 5.5f), speed = new Vector2(0f, 0.3f), size = new Vector2(0.14f, 0.42f), radius = 22f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true })
            };
        }

        static ParticleSystem Orbit(Transform parent, Puff puff)
        {
            ParticleSystem system = Loop(parent, puff);
            ParticleSystem.MainModule main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.radius = puff.radius;
            shape.radiusThickness = 0.55f;
            ParticleSystem.VelocityOverLifetimeModule motion = system.velocityOverLifetime;
            motion.enabled = true;
            motion.space = ParticleSystemSimulationSpace.Local;
            motion.orbitalY = 1.25f;
            motion.radial = -2.6f;
            return system;
        }

        static void Lights()
        {
            Lamp("LuzFarol", nodes["Farol"], new Vector3(0f, 1.6f, 0f), 17f, 5.5f);
            Lamp("LuzConves", nodes["Navio"], new Vector3(0f, 6.4f, 1.6f), 15f, 3.2f);
        }

        static void Lamp(string name, Transform parent, Vector3 place, float range, float intensity)
        {
            GameObject host = BuildKit.NewObject(name, parent, Layers.boss);
            host.transform.localPosition = place;
            var light = host.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.45f, 1f, 0.68f, 1f);
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            var shade = host.AddComponent<LampShade>();
            shade.target = light;
            shade.nearPlane = 1.4f;
        }

        static GameObject[] Effects()
        {
            var effects = new GameObject[GaleaoMaldito.fxCount];
            effects[GaleaoMaldito.fxMuzzle] = Effect("GaleaoDisparo", 1.6f,
                new Puff { name = "Clarao", count = 16, life = new Vector2(0.12f, 0.32f), speed = new Vector2(8f, 22f), size = new Vector2(0.4f, 0.95f), cone = 16f, radius = 0.2f, light = Swatch.LichGlow, dark = Swatch.LichGlow, forward = true, spectral = true },
                new Puff { name = "Fumaca", count = 12, life = new Vector2(0.8f, 1.5f), speed = new Vector2(2f, 9f), size = new Vector2(1f, 1.9f), gravity = -0.05f, cone = 17f, radius = 0.35f, light = Swatch.Smoke, dark = Swatch.White, forward = true },
                new Puff { name = "Faiscas", count = 18, life = new Vector2(0.3f, 0.8f), speed = new Vector2(6f, 18f), size = new Vector2(0.08f, 0.2f), gravity = 0.8f, cone = 26f, radius = 0.2f, light = Swatch.LichGlow, dark = Swatch.LichGlow, forward = true, spectral = true });
            effects[GaleaoMaldito.fxFurrow] = Effect("GaleaoSulco", 0.9f,
                new Puff { name = "Terra", count = 7, life = new Vector2(0.45f, 0.8f), speed = new Vector2(3f, 7f), size = new Vector2(0.16f, 0.42f), gravity = 1.8f, cone = 34f, radius = 0.4f, light = Swatch.Dirt, dark = Swatch.RootDark },
                new Puff { name = "Poeira", count = 3, life = new Vector2(0.5f, 0.9f), speed = new Vector2(0.5f, 2f), size = new Vector2(0.7f, 1.3f), gravity = 0f, cone = 80f, radius = 0.4f, light = Swatch.Smoke, dark = Swatch.Dirt });
            effects[GaleaoMaldito.fxBurst] = Effect("GaleaoEstouro", 1.6f,
                new Puff { name = "Terra", count = 24, life = new Vector2(0.6f, 1.3f), speed = new Vector2(5f, 13f), size = new Vector2(0.2f, 0.65f), gravity = 1.9f, cone = 38f, radius = 0.5f, light = Swatch.Dirt, dark = Swatch.RootDark },
                new Puff { name = "Espirito", count = 26, life = new Vector2(0.35f, 0.9f), speed = new Vector2(4f, 13f), size = new Vector2(0.15f, 0.5f), gravity = 0.4f, cone = 75f, radius = 0.3f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true },
                new Puff { name = "Poeira", count = 12, life = new Vector2(0.8f, 1.5f), speed = new Vector2(1.5f, 5f), size = new Vector2(1.2f, 2.3f), gravity = 0f, cone = 70f, radius = 0.6f, light = Swatch.Smoke, dark = Swatch.Dirt });
            effects[GaleaoMaldito.fxAnchor] = Effect("GaleaoAncorada", 1.6f,
                new Puff { name = "Terra", count = 34, life = new Vector2(0.7f, 1.4f), speed = new Vector2(6f, 14f), size = new Vector2(0.25f, 0.8f), gravity = 1.9f, cone = 42f, radius = 0.9f, light = Swatch.Dirt, dark = Swatch.RootDark },
                new Puff { name = "Pedras", count = 12, life = new Vector2(0.8f, 1.5f), speed = new Vector2(6f, 13f), size = new Vector2(0.3f, 0.7f), gravity = 2.1f, cone = 50f, radius = 0.7f, light = Swatch.RockMid, dark = Swatch.RockDark },
                new Puff { name = "Poeira", count = 18, life = new Vector2(0.9f, 1.7f), speed = new Vector2(3f, 8f), size = new Vector2(1.4f, 2.6f), gravity = 0f, cone = 87f, radius = 1f, light = Swatch.Smoke, dark = Swatch.Dirt });
            effects[GaleaoMaldito.fxSlam] = Effect("GaleaoMergulho", 2.2f,
                new Puff { name = "Terra", count = 60, life = new Vector2(0.8f, 1.8f), speed = new Vector2(6f, 15f), size = new Vector2(0.3f, 1f), gravity = 1.7f, cone = 50f, radius = 2.4f, light = Swatch.Dirt, dark = Swatch.RootDark },
                new Puff { name = "Espuma", count = 60, life = new Vector2(0.5f, 1.4f), speed = new Vector2(5f, 14f), size = new Vector2(0.18f, 0.55f), gravity = 1.1f, cone = 62f, radius = 2.4f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true },
                new Puff { name = "Poeira", count = 40, life = new Vector2(1.1f, 2.1f), speed = new Vector2(5f, 13f), size = new Vector2(1.8f, 3.4f), gravity = 0f, cone = 88f, radius = 2f, light = Swatch.Smoke, dark = Swatch.Dirt });
            effects[GaleaoMaldito.fxCrash] = Effect("GaleaoTombo", 2.2f,
                new Puff { name = "Terra", count = 50, life = new Vector2(0.8f, 1.7f), speed = new Vector2(5f, 13f), size = new Vector2(0.3f, 0.95f), gravity = 1.7f, cone = 55f, radius = 3f, light = Swatch.Dirt, dark = Swatch.RootDark },
                new Puff { name = "Lascas", count = 30, life = new Vector2(1f, 2f), speed = new Vector2(6f, 15f), size = new Vector2(0.25f, 0.7f), gravity = 1.6f, cone = 60f, radius = 2.4f, light = Swatch.GhostWood, dark = Swatch.GhostWoodDark },
                new Puff { name = "Poeira", count = 36, life = new Vector2(1.1f, 2f), speed = new Vector2(4f, 11f), size = new Vector2(1.8f, 3.2f), gravity = 0f, cone = 87f, radius = 2.6f, light = Swatch.Smoke, dark = Swatch.Dirt });
            effects[GaleaoMaldito.fxSpirit] = Effect("GaleaoEspirito", 1.8f,
                new Puff { name = "Almas", count = 46, life = new Vector2(0.6f, 1.6f), speed = new Vector2(3f, 9f), size = new Vector2(0.2f, 0.65f), gravity = -0.35f, cone = 85f, radius = 0.8f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true });
            effects[GaleaoMaldito.fxFury] = Effect("GaleaoFuria", 2.4f,
                new Puff { name = "Fogo", count = 90, life = new Vector2(0.7f, 1.9f), speed = new Vector2(5f, 15f), size = new Vector2(0.3f, 0.95f), gravity = -0.5f, cone = 80f, radius = 1.2f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true },
                new Puff { name = "Fumaca", count = 16, life = new Vector2(1f, 2f), speed = new Vector2(2f, 7f), size = new Vector2(1.6f, 3f), gravity = -0.1f, cone = 80f, radius = 1f, light = Swatch.Smoke, dark = Swatch.White });
            effects[GaleaoMaldito.fxDeath] = Effect("GaleaoMorte", 3f,
                new Puff { name = "Almas", count = 120, life = new Vector2(1.2f, 3f), speed = new Vector2(4f, 16f), size = new Vector2(0.3f, 1f), gravity = -0.3f, cone = 85f, radius = 4f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true },
                new Puff { name = "Lascas", count = 60, life = new Vector2(1.2f, 2.6f), speed = new Vector2(8f, 20f), size = new Vector2(0.3f, 1f), gravity = 1.4f, cone = 70f, radius = 4f, light = Swatch.GhostWood, dark = Swatch.GhostWoodDark },
                new Puff { name = "Ouro", count = 26, life = new Vector2(1.2f, 2.4f), speed = new Vector2(8f, 16f), size = new Vector2(0.14f, 0.3f), gravity = 1.6f, cone = 55f, radius = 2f, light = Swatch.AgedGold, dark = Swatch.AgedGoldDark });
            effects[GaleaoMaldito.fxGhost] = Effect("GaleaoSopro", 1.2f,
                new Puff { name = "Sopro", count = 18, life = new Vector2(0.4f, 1f), speed = new Vector2(1.5f, 5f), size = new Vector2(0.15f, 0.45f), gravity = -0.2f, cone = 80f, radius = 0.4f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true });
            return effects;
        }

        static GameObject Shot()
        {
            GameObject root = BuildKit.NewObject("BalaGaleao");
            GameObject ball = BuildKit.NewObject("Bala", root.transform);
            BossShapes.Dress(ball, model, "Bala", meshFolder + "/Bala");
            var shot = root.AddComponent<GalleonShot>();
            shot.ball = ball.transform;
            shot.trail = Trail(root.transform, 3.2f, new Vector2(0.25f, 0.6f), new Vector2(0.25f, 0.55f));
            shot.furrowFx = AssetDatabase.LoadAssetAtPath<GameObject>(vfxFolder + "/GaleaoSulco.prefab");
            shot.burstFx = AssetDatabase.LoadAssetAtPath<GameObject>(vfxFolder + "/GaleaoEstouro.prefab");
            return BuildKit.SavePrefab(root, vfxFolder + "/BalaGaleao.prefab");
        }

        static GameObject Raider()
        {
            GameObject root = BuildKit.NewObject("MarujoFantasma");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            BossShapes.Dress(body, model, "Marujo", meshFolder + "/Marujo");
            GameObject rope = BuildKit.NewObject("Corda", root.transform);
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0f, 0.5f), new Vector3(0.05f, 0.05f, 1f), Swatch.RootDark);
            BuildKit.AddMesh(rope, BuildKit.SaveMesh(kit, meshFolder + "/Corda.asset"), lit, false);
            var raider = root.AddComponent<GalleonRaider>();
            raider.body = body.transform;
            raider.rope = rope.transform;
            GameObject trail = BuildKit.NewObject("Rastro", body.transform);
            trail.transform.localPosition = new Vector3(0f, -1.9f, -0.2f);
            raider.mist = Trail(trail.transform, 5f, new Vector2(0.35f, 0.8f), new Vector2(0.15f, 0.4f));
            return BuildKit.SavePrefab(root, vfxFolder + "/MarujoFantasma.prefab");
        }

        static void BuildGhostCannon()
        {
            BlenderModel items = BlenderModel.Load("CHEFOES/galeao_itens");
            GameObject root = BuildKit.NewObject("CanhaoFantasma");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            GameObject barrel = BuildKit.NewObject("Cano", body.transform);
            BossShapes.Dress(barrel, items, "Canhao", meshFolder + "/CanhaoFantasma");
            GameObject muzzle = BuildKit.NewObject("Boca", body.transform);
            muzzle.transform.localPosition = new Vector3(0f, 0f, 0.95f);
            GameObject ball = BuildKit.NewObject("Bala", root.transform);
            BossShapes.Dress(ball, items, "BalaFantasma", meshFolder + "/BalaFantasma");
            var cannon = root.AddComponent<GhostCannon>();
            cannon.body = body.transform;
            cannon.barrel = barrel.transform;
            cannon.muzzle = muzzle.transform;
            cannon.ball = ball.transform;
            cannon.trail = Trail(ball.transform, 4f, new Vector2(0.2f, 0.45f), new Vector2(0.12f, 0.3f));
            GameObject smoke = BuildKit.NewObject("Bruma", root.transform);
            cannon.mist = Burst(smoke, new Puff { name = "Chegada", count = 16, life = new Vector2(0.3f, 0.7f), speed = new Vector2(0.8f, 2.6f), size = new Vector2(0.08f, 0.24f), gravity = -0.2f, cone = 85f, radius = 0.35f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true });
            cannon.muzzleFx = Effect("CanhaoFantasmaDisparo", 0.9f,
                new Puff { name = "Clarao", count = 12, life = new Vector2(0.1f, 0.26f), speed = new Vector2(3f, 9f), size = new Vector2(0.12f, 0.34f), cone = 18f, radius = 0.08f, light = Swatch.LichGlow, dark = Swatch.LichGlow, forward = true, spectral = true },
                new Puff { name = "Fumaca", count = 5, life = new Vector2(0.4f, 0.8f), speed = new Vector2(0.8f, 3f), size = new Vector2(0.25f, 0.5f), gravity = -0.05f, cone = 20f, radius = 0.1f, light = Swatch.Smoke, dark = Swatch.White, forward = true });
            cannon.burstFx = Effect("CanhaoFantasmaImpacto", 1.2f,
                new Puff { name = "Espirito", count = 34, life = new Vector2(0.25f, 0.8f), speed = new Vector2(3f, 10f), size = new Vector2(0.14f, 0.42f), gravity = 0.2f, cone = 88f, radius = 0.25f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true },
                new Puff { name = "Fumaca", count = 6, life = new Vector2(0.5f, 1f), speed = new Vector2(1f, 3f), size = new Vector2(0.6f, 1.2f), gravity = -0.05f, cone = 80f, radius = 0.3f, light = Swatch.Smoke, dark = Swatch.White });
            BuildKit.SavePrefab(root, cannonPath);
        }

        static ParticleSystem Trail(Transform parent, float perMeter, Vector2 life, Vector2 size)
        {
            ParticleSystem trail = Loop(parent, new Puff { name = "Rastro", count = 120, life = life, speed = new Vector2(0.1f, 0.8f), size = size, gravity = 0f, cone = 60f, radius = 0.12f, light = Swatch.LichGlow, dark = Swatch.LichGlow, spectral = true });
            ParticleSystem.EmissionModule emission = trail.emission;
            emission.rateOverTime = 0f;
            emission.rateOverDistance = perMeter;
            ParticleSystem.MainModule main = trail.main;
            main.playOnAwake = false;
            return trail;
        }

        static GameObject Effect(string name, float lifetime, params Puff[] puffs)
        {
            GameObject root = BuildKit.NewObject(name);
            for (int i = 0; i < puffs.Length; i++) Burst(BuildKit.NewObject(puffs[i].name, root.transform), puffs[i]);
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static ParticleSystem Burst(GameObject node, Puff puff)
        {
            ParticleSystem system = BuildKit.AddBurstParticles(node, particle, Mathf.Max(1, puff.count), puff.life.y, puff.speed.y, puff.size.y);
            ParticleSystem.MainModule main = system.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(puff.life.x, puff.life.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(puff.speed.x, puff.speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(puff.size.x, puff.size.y);
            main.gravityModifier = puff.gravity;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(puff.light), (Color)Palette.ColorOf(puff.dark));
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = puff.forward ? Vector3.zero : new Vector3(-90f, 0f, 0f);
            shape.angle = puff.cone;
            shape.radius = Mathf.Max(0.01f, puff.radius);
            BossPuffs.Dress(system, puff.light, puff.dark);
            if (puff.spectral) main.startColor = new ParticleSystem.MinMaxGradient(ghost, ghostPale);
            return system;
        }

        static ParticleSystem Loop(Transform parent, Puff puff)
        {
            ParticleSystem system = Burst(BuildKit.NewObject(puff.name, parent, parent.gameObject.layer), puff);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.maxParticles = Mathf.Max(16, puff.count);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            emission.rateOverTime = 0f;
            return system;
        }

        static void Box(GameObject target, Vector3 center, Vector3 size)
        {
            var box = target.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void Post(GameObject target, Vector3 center, float radius, float height)
        {
            var capsule = target.AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = height;
            capsule.direction = 1;
        }

        static void Ball(GameObject target, Vector3 center, float radius)
        {
            var sphere = target.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
        }
    }
}
