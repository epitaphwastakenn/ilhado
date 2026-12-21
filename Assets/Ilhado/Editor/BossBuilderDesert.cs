using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class BossBuilderDesert
    {
        public const string meshFolder = AssetPaths.meshes + "/Bosses/Deserto";
        public const string vfxFolder = AssetPaths.localPrefabs + "/Bosses/Deserto";
        public const string bossFolder = AssetPaths.netPrefabs + "/Bosses";
        public const string enemyFolder = AssetPaths.netPrefabs + "/Enemies";
        public const string materialFolder = AssetPaths.materials + "/Bosses";
        public const string darknessMaterialPath = materialFolder + "/EscuridaoFarao.mat";
        public const string turretPrefabPath = enemyFolder + "/TorretaMecha.prefab";

        struct Puff
        {
            public int count;
            public float lifetime;
            public float speed;
            public float size;
            public float gravity;
            public float cone;
            public float radius;
            public Swatch light;
            public Swatch dark;
        }

        static Material lit => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
        static Material glow => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteGlowMaterial);
        static Material particle => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.particleMaterial);
        static Material flash => AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.flashMaterial);

        public static void Run()
        {
            if (lit == null || glow == null || particle == null) Debug.LogWarning("[Builder] Materiais da paleta ausentes; rode o ArtBuilder antes dos chefes do deserto.");
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(vfxFolder);
            BuildKit.EnsureFolder(bossFolder);
            BuildKit.EnsureFolder(enemyFolder);
            BuildKit.EnsureFolder(materialFolder);
            GameObject sand = SandBurst("DesertoAreia");
            GameObject eruption = Eruption("DesertoErupcao");
            BuildEscorpiao(sand, eruption);
            BuildVerme(sand, eruption);
            BuildTorreta();
            BuildMecha();
            BuildFarao();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Chefes do deserto: Escorpião Imperador, Verme da Areia, Mecha Bandido, Faraó Lich + Torreta do Mecha.");
        }

        static void BuildEscorpiao(GameObject sand, GameObject eruption)
        {
            GameObject root = NewRoot("EscorpiaoImperador");
            EscorpiaoImperador boss = root.AddComponent<EscorpiaoImperador>();
            AddSync(root, true);
            Transform visual = Skeleton(root, boss);
            GameObject body = Piece("Corpo", visual, Vector3.zero, Save(ScorpionBody(), "EscorpiaoCorpo"), lit);
            AddBox(body, new Vector3(0f, 3.1f, -1.2f), new Vector3(5.6f, 3f, 12.4f));
            Piece("Olhos", body.transform, Vector3.zero, Save(ScorpionEyes(), "EscorpiaoOlhos"), glow);
            GameObject fury = Piece("Furia", body.transform, Vector3.zero, Save(ScorpionFury(), "EscorpiaoFuria"), glow);
            fury.SetActive(false);
            float[] hipZ = { 2.3f, 0.8f, -0.7f, -2.2f };
            float[] splay = { 1.6f, 0.5f, -0.6f, -1.7f };
            var legs = new Transform[8];
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                for (int i = 0; i < 4; i++)
                {
                    int index = side * 4 + i;
                    var kit = new MeshKit();
                    var knee = new Vector3(s * 3.1f, 2.1f, splay[i] * 0.5f);
                    var foot = new Vector3(s * 5.6f, -2.8f, splay[i]);
                    Rod(kit, Vector3.zero, knee, new Vector2(0.52f, 0.44f), 7, Swatch.ScorpionDark);
                    kit.Blob(knee, Vector3.one * 0.56f, 0, 0.03f, 340 + index, Swatch.ScorpionAmber);
                    Rod(kit, knee, foot, new Vector2(0.42f, 0.1f), 7, Swatch.ScorpionDark);
                    kit.Box(Vector3.Lerp(knee, foot, 0.32f), Quaternion.FromToRotation(Vector3.up, foot - knee), new Vector3(0.62f, 0.26f, 0.62f), Swatch.Gold);
                    legs[index] = Piece("Perna" + index, body.transform, new Vector3(s * 2.2f, 2.85f, hipZ[i]), Save(kit, "EscorpiaoPerna" + index), lit).transform;
                }
            }
            var claws = new Transform[2];
            var pincers = new Transform[2];
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                GameObject claw = Piece("Garra" + side, body.transform, new Vector3(s * 2f, 3f, 4.6f), Save(ScorpionClaw(s), "EscorpiaoGarra" + side), lit);
                AddBox(claw, new Vector3(s * 1.3f, 0.45f, 4.2f), new Vector3(2.6f, 2f, 8f));
                var finger = new MeshKit();
                Cone(finger, Vector3.zero, new Vector3(s * 0.22f, 0f, 1f), 0.4f, 2.1f, Swatch.ScorpionDark);
                for (int t = 0; t < 3; t++) Cone(finger, new Vector3(s * 0.25f, 0f, 0.5f + t * 0.45f), new Vector3(s, 0f, 0.2f), 0.1f, 0.35f, Swatch.Bone);
                GameObject pincer = Piece("Pinca", claw.transform, new Vector3(s * 0.85f, 0.35f, 7f), Save(finger, "EscorpiaoPinca" + side), lit);
                claws[side] = claw.transform;
                pincers[side] = pincer.transform;
            }
            float[] lengths = { 3f, 2.8f, 2.6f, 2.4f, 2.2f, 2f, 1.8f };
            float[] radii = { 1.1f, 1f, 0.92f, 0.84f, 0.76f, 0.68f, 0.6f };
            var tail = new Transform[lengths.Length];
            Transform parent = body.transform;
            var at = new Vector3(0f, 3.8f, -6.2f);
            for (int i = 0; i < lengths.Length; i++)
            {
                GameObject joint = Piece("Cauda" + i, parent, at, Save(TailSegment(lengths[i], radii[i], i), "EscorpiaoCauda" + i), lit);
                AddCapsule(joint, new Vector3(0f, lengths[i] * 0.5f, 0f), radii[i] * 0.95f, lengths[i] + radii[i] * 0.6f, 1);
                tail[i] = joint.transform;
                parent = joint.transform;
                at = new Vector3(0f, lengths[i], 0f);
            }
            GameObject stinger = Piece("Ferrao", parent, at, Save(StingerBulb(), "EscorpiaoFerrao"), lit);
            stinger.transform.localRotation = Quaternion.Euler(35f, 0f, 0f);
            AddCapsule(stinger, new Vector3(0f, 0.9f, 0f), 0.85f, 2.2f, 1);
            Piece("Veneno", stinger.transform, Vector3.zero, Save(StingerBarb(), "EscorpiaoFerraoBrilho"), glow);
            GameObject dune = Piece("Duna", root.transform, Vector3.zero, Save(Mound(new Vector3(4.6f, 1.4f, 5.6f), 401), "EscorpiaoDuna"), lit);
            AddLoop(dune, "Poeira", new Puff { lifetime = 1.4f, speed = 4f, size = 1.3f, gravity = 0.5f, cone = 35f, radius = 3.5f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark }, 28f);
            dune.SetActive(false);
            boss.bossId = "escorpiao_imperador";
            boss.displayName = "Escorpião Imperador";
            boss.relicItemId = "reliquia_escorpiao_imperador";
            boss.baseHealth = 6000f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 6.5f;
            boss.turnSpeed = 80f;
            boss.radius = 5f;
            boss.height = 7f;
            boss.headCenter = new Vector3(0f, 3.4f, 4.6f);
            boss.headRadius = 1.6f;
            boss.introDuration = 3.2f;
            boss.deathDuration = 6f;
            boss.contactPush = 7f;
            boss.roarPitch = 1.15f;
            boss.telegraphColor = new Color(1f, 0.14f, 0.08f, 1f);
            boss.body = body.transform;
            boss.legs = legs;
            boss.claws = claws;
            boss.pincers = pincers;
            boss.tail = tail;
            boss.tailLengths = lengths;
            boss.tailReach = 8.5f;
            boss.stingerTip = new Vector2(2.4f, 35f);
            boss.dune = dune.transform;
            boss.furyGlow = fury;
            boss.tornadoPrefab = Tornado();
            var effects = new GameObject[EscorpiaoImperador.fxCount];
            effects[EscorpiaoImperador.fxSand] = sand;
            effects[EscorpiaoImperador.fxPoison] = Bubbles("EscorpiaoVeneno");
            effects[EscorpiaoImperador.fxEruption] = eruption;
            effects[EscorpiaoImperador.fxImpact] = Splash("EscorpiaoFerroada", Swatch.Poison, Swatch.Goo);
            effects[EscorpiaoImperador.fxFury] = Flare("EscorpiaoFuriaFx", Swatch.Gold, Swatch.Fire);
            effects[EscorpiaoImperador.fxDeath] = Blast("EscorpiaoMorte", Swatch.ScorpionAmber, Swatch.Gold, Swatch.Poison);
            boss.fx = effects;
            boss.deathFxIndex = EscorpiaoImperador.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/EscorpiaoImperador.prefab");
        }

        static MeshKit ScorpionBody()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < 4; i++)
                {
                    var origin = new Vector3(side * 2f, 3.9f, 3.6f - 1.05f * i);
                    BossModels.Cone(kit, origin, new Vector3(side, .6f, -1), .49f, 1.7f, Swatch.ScorpionDark);
                    kit.Blob(origin, Vector3.one * .51f, 0, 0, i, Swatch.Gold);
                }
            System.Func<Vector3, Swatch> shell = d => d.y > -0.25f ? Swatch.ScorpionAmber : Swatch.ScorpionDark;
            kit.Blob(new Vector3(0f, 3.2f, 2.4f), new Vector3(2.9f, 1.5f, 2.9f), 1, 0.04f, 301, shell);
            kit.Blob(new Vector3(0f, 3f, 4.7f), new Vector3(2f, 1.1f, 1f), 1, 0.03f, 302, shell);
            float[] zs = { 0f, -1.5f, -2.9f, -4.2f, -5.4f };
            float[] rx = { 2.85f, 2.75f, 2.55f, 2.25f, 1.9f };
            float[] ry = { 1.4f, 1.35f, 1.28f, 1.18f, 1.05f };
            for (int i = 0; i < zs.Length; i++)
            {
                float y = 3.1f + i * 0.08f;
                kit.Blob(new Vector3(0f, y, zs[i]), new Vector3(rx[i], ry[i], 1.05f), 1, 0.03f, 310 + i, shell);
                kit.Box(new Vector3(0f, y + ry[i] * 0.8f, zs[i] - 0.72f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(rx[i] * 1.5f, 0.28f, 0.5f), Swatch.Gold);
                kit.Box(new Vector3(0f, y + ry[i] * 0.96f, zs[i] + 0.1f), new Vector3(0.5f, 0.32f, 0.9f), Swatch.ScorpionDark);
            }
            kit.Box(new Vector3(0f, 2f, -1.6f), new Vector3(4.2f, 0.5f, 8.6f), Swatch.ScorpionDark);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.55f, 2.55f, 5.55f), Quaternion.Euler(20f, side * 12f, 0f), new Vector3(0.5f, 0.6f, 0.9f), Swatch.ScorpionDark);
                Cone(kit, new Vector3(side * 0.55f, 2.3f, 5.95f), new Vector3(-side * 0.3f, -0.6f, 1f), 0.16f, 0.55f, Swatch.Bone);
                kit.Blob(new Vector3(side * 0.45f, 4.25f, 2.6f), new Vector3(0.42f, 0.36f, 0.42f), 0, 0.02f, 320 + side, Swatch.ScorpionDark);
            }
            kit.Prism(new Vector3(0f, 4.35f, 3.4f), 1.45f, 1.55f, 0.45f, 8, Swatch.Gold);
            for (int i = 0; i < 7; i++)
            {
                float angle = i / 7f * Mathf.PI * 2f;
                var basePosition = new Vector3(Mathf.Sin(angle) * 1.45f, 4.75f, 3.4f + Mathf.Cos(angle) * 1.45f);
                Cone(kit, basePosition, new Vector3(Mathf.Sin(angle) * 0.25f, 1f, Mathf.Cos(angle) * 0.25f), 0.3f, i % 2 == 0 ? 1f : 0.65f, Swatch.Gold);
            }
            return kit;
        }

        static MeshKit ScorpionEyes()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.45f, 4.5f, 2.75f), new Vector3(0.34f, 0.3f, 0.34f), Swatch.Red);
                for (int e = 0; e < 3; e++) kit.Box(new Vector3(side * (1.35f + e * 0.18f), 3.75f - e * 0.12f, 4.55f - e * 0.35f), new Vector3(0.18f, 0.16f, 0.18f), Swatch.Red);
            }
            kit.Box(new Vector3(0f, 4.6f, 4.75f), new Vector3(0.4f, 0.4f, 0.2f), Swatch.Red);
            return kit;
        }

        static MeshKit ScorpionFury()
        {
            var kit = new MeshKit();
            float[] zs = { 0f, -1.5f, -2.9f, -4.2f, -5.4f };
            float[] rx = { 2.85f, 2.75f, 2.55f, 2.25f, 1.9f };
            float[] ry = { 1.4f, 1.35f, 1.28f, 1.18f, 1.05f };
            for (int i = 0; i < zs.Length; i++)
            {
                float y = 3.1f + i * 0.08f;
                kit.Box(new Vector3(0f, y + ry[i] * 1.0f, zs[i] - 0.3f), new Vector3(rx[i] * 1.1f, 0.1f, 0.16f), Swatch.Fire);
                kit.Box(new Vector3(0f, y + ry[i] * 1.0f, zs[i] + 0.3f), new Vector3(0.18f, 0.1f, 0.7f), Swatch.Fire);
            }
            for (int i = 0; i < 7; i++)
            {
                float angle = i / 7f * Mathf.PI * 2f;
                kit.Box(new Vector3(Mathf.Sin(angle) * 1.56f, 4.58f, 3.4f + Mathf.Cos(angle) * 1.56f), Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f), new Vector3(0.36f, 0.3f, 0.12f), Swatch.Red);
            }
            return kit;
        }

        static MeshKit ScorpionClaw(float s)
        {
            var kit = new MeshKit();
            System.Func<Vector3, Swatch> shell = d => d.y > -0.3f ? Swatch.ScorpionAmber : Swatch.ScorpionDark;
            var elbow = new Vector3(s * 1.9f, 0.7f, 2.3f);
            var wrist = new Vector3(s * 1.3f, 0.35f, 4.6f);
            Rod(kit, Vector3.zero, elbow, new Vector2(0.6f, 0.52f), 8, Swatch.ScorpionDark);
            kit.Blob(elbow, Vector3.one * 0.62f, 0, 0.03f, 350, Swatch.ScorpionAmber);
            Rod(kit, elbow, wrist, new Vector2(0.52f, 0.64f), 8, Swatch.ScorpionAmber);
            kit.Blob(new Vector3(s * 1.3f, 0.35f, 5.9f), new Vector3(1.15f, 0.95f, 1.6f), 1, 0.03f, 351, shell);
            kit.Box(new Vector3(s * 1.3f, 1.15f, 5.7f), new Vector3(1.4f, 0.3f, 1.8f), Swatch.Gold);
            Cone(kit, new Vector3(s * 1.75f, 0.35f, 7.1f), new Vector3(-s * 0.2f, 0f, 1f), 0.42f, 2.3f, Swatch.ScorpionDark);
            for (int t = 0; t < 3; t++) Cone(kit, new Vector3(s * 1.5f, 0.35f, 7.5f + t * 0.45f), new Vector3(-s, 0f, 0.2f), 0.1f, 0.35f, Swatch.Bone);
            return kit;
        }

        static MeshKit TailSegment(float length, float radius, int index)
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, length * 0.5f, 0f), new Vector3(radius, length * 0.56f, radius), 1, 0.03f, 360 + index, d => Mathf.Abs(d.y) > 0.72f ? Swatch.ScorpionDark : Swatch.ScorpionAmber);
            if (index % 2 == 0) kit.Box(new Vector3(0f, length * 0.5f, -radius * 0.86f), new Vector3(radius * 1.2f, length * 0.4f, 0.26f), Swatch.Gold);
            Cone(kit, new Vector3(0f, length * 0.55f, -radius * 0.9f), new Vector3(0f, 0.3f, -1f), 0.18f + radius * 0.12f, 0.6f + radius * 0.3f, Swatch.ScorpionDark);
            return kit;
        }

        static MeshKit StingerBulb()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.9f, 0f), new Vector3(0.85f, 0.95f, 0.85f), 1, 0.03f, 370, d => d.y > 0.4f ? Swatch.Gold : Swatch.ScorpionAmber);
            kit.Box(new Vector3(0f, 0.9f, -0.82f), new Vector3(0.9f, 0.9f, 0.2f), Swatch.ScorpionDark);
            return kit;
        }

        static MeshKit StingerBarb()
        {
            var kit = new MeshKit();
            Cone(kit, new Vector3(0f, 1.6f, 0.05f), new Vector3(0f, 1f, 0.3f), 0.38f, 1.1f, Swatch.Poison);
            kit.Blob(new Vector3(0f, 2.55f, 0.35f), Vector3.one * 0.12f, 0, 0f, 371, Swatch.Goo);
            return kit;
        }

        static GameObject Tornado()
        {
            GameObject root = BuildKit.NewObject("TornadoAreia");
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.9f, 4.6f, 10f, 7, Swatch.DesertSand);
            Matrix4x4 previous = kit.matrix;
            kit.matrix = Matrix4x4.TRS(new Vector3(0f, 1.5f, 0f), Quaternion.Euler(0f, 25f, 0f), Vector3.one);
            kit.Prism(Vector3.zero, 1.3f, 4.2f, 8.6f, 7, Swatch.DesertSandDark);
            kit.matrix = previous;
            for (int i = 0; i < 10; i++)
            {
                float angle = i * 2.4f;
                float y = 1f + i * 0.9f;
                float distance = 1.6f + y * 0.38f;
                kit.Box(new Vector3(Mathf.Sin(angle) * distance, y, Mathf.Cos(angle) * distance), Quaternion.Euler(i * 37f, i * 53f, 0f), Vector3.one * (0.35f + (i % 3) * 0.15f), i % 2 == 0 ? Swatch.Sandstone : Swatch.DryBush);
            }
            GameObject funnel = BuildKit.NewObject("Funil", root.transform);
            BuildKit.AddMesh(funnel, Save(kit, "TornadoFunil"), lit, false);
            ParticleSystem dust = AddLoop(root, "Poeira", new Puff { lifetime = 1.8f, speed = 3f, size = 1.8f, gravity = -0.25f, cone = 30f, radius = 1.8f, light = Swatch.DesertSand, dark = Swatch.SandstoneDark }, 40f);
            ParticleSystem.MainModule main = dust.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 2.2f);
            return SaveLocal(root);
        }

        static void BuildVerme(GameObject sand, GameObject eruption)
        {
            GameObject root = NewRoot("VermeAreia");
            VermeAreia boss = root.AddComponent<VermeAreia>();
            AddSync(root, false);
            Transform visual = Skeleton(root, boss);
            GameObject head = Piece("Cabeca", visual, Vector3.zero, Save(WormHead(), "VermeCabeca"), lit);
            AddSphere(head, new Vector3(0f, 0f, -0.5f), 2.6f);
            Piece("Olhos", head.transform, Vector3.zero, Save(WormEyes(), "VermeOlhos"), glow);
            GameObject fury = Piece("Furia", head.transform, Vector3.zero, Save(WormFury(), "VermeFuria"), glow);
            fury.SetActive(false);
            Mesh jawMesh = Save(WormJaw(), "VermeMandibula");
            var jaws = new Transform[4];
            for (int i = 0; i < jaws.Length; i++)
            {
                float angle = 45f + i * 90f;
                float radians = angle * Mathf.Deg2Rad;
                GameObject jaw = Piece("Mandibula" + i, head.transform, new Vector3(Mathf.Cos(radians) * 2.15f, Mathf.Sin(radians) * 2.15f, 1.25f), jawMesh, lit);
                jaw.transform.localRotation = Quaternion.Euler(0f, 0f, angle - 90f) * Quaternion.Euler(12f, 0f, 0f);
                jaws[i] = jaw.transform;
            }
            const int count = 13;
            const float spacing = 1.8f;
            Mesh segmentMesh = Save(WormSegment(), "VermeSegmento");
            Mesh tailMesh = Save(WormTail(), "VermeCauda");
            var segments = new Transform[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)(count - 1);
                float radius = Mathf.Lerp(2.45f, 0.85f, Mathf.Pow(t, 1.3f));
                bool last = i == count - 1;
                GameObject segment = Piece("Segmento" + i, visual, new Vector3(0f, 0f, -2.4f - i * spacing), last ? tailMesh : segmentMesh, lit);
                segment.transform.localScale = new Vector3(radius, radius, last ? 1.2f : spacing / 1.1f * 1.08f);
                if (last) AddCapsule(segment, new Vector3(0f, 0f, -0.7f), 0.9f, 2.4f, 2);
                else AddCapsule(segment, Vector3.zero, 0.95f, 1.15f, 2);
                segments[i] = segment.transform;
            }
            GameObject dune = Piece("Duna", root.transform, Vector3.zero, Save(Mound(new Vector3(3.4f, 1.2f, 5.8f), 402), "VermeDuna"), lit);
            AddLoop(dune, "Poeira", new Puff { lifetime = 1.3f, speed = 4.5f, size = 1.4f, gravity = 0.6f, cone = 30f, radius = 2.6f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark }, 34f);
            dune.SetActive(false);
            var sprays = new Transform[2];
            for (int i = 0; i < sprays.Length; i++)
            {
                GameObject spray = BuildKit.NewObject("Jato" + i, root.transform, Layers.boss);
                AddLoop(spray, "Areia", new Puff { lifetime = 1.1f, speed = 9f, size = 1.4f, gravity = 1.3f, cone = 28f, radius = 1.8f, light = Swatch.DesertSand, dark = Swatch.SandstoneDark }, 45f);
                spray.SetActive(false);
                sprays[i] = spray.transform;
            }
            boss.bossId = "verme_areia";
            boss.displayName = "Verme da Areia";
            boss.relicItemId = "reliquia_verme_areia";
            boss.baseHealth = 4000f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 13f;
            boss.turnSpeed = 140f;
            boss.radius = 2.6f;
            boss.height = 5f;
            boss.headCenter = new Vector3(0f, 0f, 0f);
            boss.headRadius = 2.2f;
            boss.introDuration = 3f;
            boss.deathDuration = 6f;
            boss.contactPush = 7f;
            boss.roarPitch = 0.7f;
            boss.telegraphColor = new Color(1f, 0.14f, 0.08f, 1f);
            boss.head = head.transform;
            boss.jaws = jaws;
            boss.segments = segments;
            boss.spacing = spacing;
            boss.neckGap = 2.4f;
            boss.dune = dune.transform;
            boss.sprays = sprays;
            boss.furyGlow = fury;
            var effects = new GameObject[VermeAreia.fxCount];
            effects[VermeAreia.fxSand] = sand;
            effects[VermeAreia.fxEruption] = eruption;
            effects[VermeAreia.fxSpit] = Spit("VermeCuspe");
            effects[VermeAreia.fxFury] = Flare("VermeFuriaFx", Swatch.Fire, Swatch.DesertSand);
            effects[VermeAreia.fxDeath] = Blast("VermeMorte", Swatch.WormSkin, Swatch.DesertSand, Swatch.Bone);
            boss.fx = effects;
            boss.deathFxIndex = VermeAreia.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/VermeAreia.prefab");
        }

        static MeshKit WormHead()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6;
                var radial = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0);
                BossModels.Cone(kit, radial * 2.44f - Vector3.forward * .98f, radial - Vector3.forward, .38f, i % 2 == 0 ? 1.46f : .92f, Swatch.Sandstone);
            }
            Rod(kit, new Vector3(0f, 0f, -2.3f), new Vector3(0f, 0f, 1f), new Vector2(2.55f, 2.4f), 10, Swatch.WormSkin);
            Rod(kit, new Vector3(0f, 0f, -1.25f), new Vector3(0f, 0f, -0.9f), new Vector2(2.7f, 2.7f), 10, Swatch.WormDark);
            Rod(kit, new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 1.42f), new Vector2(2.4f, 2.1f), 10, Swatch.WormDark);
            Rod(kit, new Vector3(0f, 0f, 1.38f), new Vector3(0f, 0f, 1.44f), new Vector2(1.98f, 1.98f), 10, Swatch.Meat);
            Rod(kit, new Vector3(0f, 0f, 1.4f), new Vector3(0f, 0f, 1.47f), new Vector2(1.35f, 1.35f), 10, Swatch.Black);
            for (int k = 0; k < 16; k++)
            {
                float angle = k / 16f * Mathf.PI * 2f;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);
                Cone(kit, new Vector3(cos * 1.85f, sin * 1.85f, 1.42f), new Vector3(-cos * 0.8f, -sin * 0.8f, 0.6f), 0.17f, 0.75f, Swatch.Bone);
                if (k % 2 == 0) Cone(kit, new Vector3(cos * 1.5f, sin * 1.5f, 1.44f), new Vector3(-cos * 0.6f, -sin * 0.6f, 0.8f), 0.12f, 0.5f, Swatch.Bone);
            }
            for (int j = 0; j < 3; j++)
            {
                float z = -1.9f + j * 1.05f;
                kit.Box(new Vector3(0f, 2.45f, z), Quaternion.Euler(-8f, 0f, 0f), new Vector3(2.2f - j * 0.2f, 0.4f, 1f), Swatch.WormDark);
                Cone(kit, new Vector3(0f, 2.62f, z), new Vector3(0f, 1f, -0.5f), 0.3f, 1.2f - j * 0.15f, Swatch.Bone);
                for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 2.3f, 1.1f, z + 0.3f), Quaternion.Euler(0f, 0f, side * -28f), new Vector3(0.35f, 1.3f, 0.8f), Swatch.WormDark);
            }
            kit.Box(new Vector3(0f, -2.35f, -0.6f), new Vector3(2.6f, 0.35f, 3f), Swatch.Sandstone);
            return kit;
        }

        static MeshKit WormEyes()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                for (int e = 0; e < 3; e++) kit.Box(new Vector3(side * (2.42f - e * 0.06f), 0.9f - e * 0.45f, 0.1f - e * 0.55f), Quaternion.Euler(0f, side * 20f, 0f), new Vector3(0.14f, 0.34f - e * 0.06f, 0.34f - e * 0.06f), Swatch.Fire);
            }
            return kit;
        }

        static MeshKit WormFury()
        {
            var kit = new MeshKit();
            for (int k = 0; k < 8; k++)
            {
                float angle = k / 8f * Mathf.PI * 2f + 0.2f;
                var normal = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                kit.Box(normal * 2.52f + new Vector3(0f, 0f, -0.6f), Quaternion.LookRotation(Vector3.forward, normal), new Vector3(0.14f, 0.08f, 2.2f), Swatch.Fire);
            }
            Rod(kit, new Vector3(0f, 0f, 1.36f), new Vector3(0f, 0f, 1.46f), new Vector2(1.5f, 1.5f), 10, Swatch.Ember);
            return kit;
        }

        static MeshKit WormJaw()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0f, 1.3f), Quaternion.Euler(-6f, 0f, 0f), new Vector3(1.9f, 0.45f, 2.8f), Swatch.WormDark);
            kit.Box(new Vector3(0f, -0.35f, 2.85f), Quaternion.Euler(28f, 0f, 0f), new Vector3(1.4f, 0.4f, 1.4f), Swatch.WormDark);
            kit.Box(new Vector3(0f, 0.25f, 1.1f), new Vector3(1.2f, 0.12f, 1.8f), Swatch.WormSkin);
            for (int t = 0; t < 3; t++) Cone(kit, new Vector3(-0.6f + t * 0.6f, -0.22f, 0.9f + t * 0.35f), new Vector3(0f, -1f, 0.35f), 0.15f, 0.6f, Swatch.Bone);
            Cone(kit, new Vector3(0f, -0.5f, 3.3f), new Vector3(0f, -0.8f, 1f), 0.2f, 0.8f, Swatch.Bone);
            return kit;
        }

        static MeshKit WormSegment()
        {
            var kit = new MeshKit();
            Rod(kit, new Vector3(0f, 0f, -0.55f), Vector3.zero, new Vector2(0.9f, 1f), 10, Swatch.WormSkin);
            Rod(kit, Vector3.zero, new Vector3(0f, 0f, 0.55f), new Vector2(1f, 0.9f), 10, Swatch.WormSkin);
            Rod(kit, new Vector3(0f, 0f, -0.6f), new Vector3(0f, 0f, -0.42f), new Vector2(1.03f, 1.03f), 10, Swatch.WormDark);
            kit.Box(new Vector3(0f, 0.95f, 0.05f), Quaternion.Euler(-6f, 0f, 0f), new Vector3(0.9f, 0.22f, 0.75f), Swatch.WormDark);
            Cone(kit, new Vector3(0f, 1.05f, 0.05f), new Vector3(0f, 1f, -0.45f), 0.2f, 0.75f, Swatch.Bone);
            kit.Box(new Vector3(0f, -0.92f, 0f), new Vector3(1.1f, 0.2f, 0.9f), Swatch.Sandstone);
            return kit;
        }

        static MeshKit WormTail()
        {
            var kit = new MeshKit();
            Rod(kit, new Vector3(0f, 0f, 0.55f), new Vector3(0f, 0f, -2.2f), new Vector2(1f, 0.12f), 10, Swatch.WormSkin);
            Rod(kit, new Vector3(0f, 0f, -0.35f), new Vector3(0f, 0f, -0.15f), new Vector2(0.86f, 0.84f), 10, Swatch.WormDark);
            Rod(kit, new Vector3(0f, 0f, -1.2f), new Vector3(0f, 0f, -1f), new Vector2(0.5f, 0.48f), 10, Swatch.WormDark);
            Cone(kit, new Vector3(0f, 0.8f, 0f), new Vector3(0f, 1f, -0.6f), 0.18f, 0.7f, Swatch.Bone);
            Cone(kit, new Vector3(0f, 0f, -2.1f), Vector3.back, 0.14f, 0.8f, Swatch.Bone);
            return kit;
        }

        static void BuildTorreta()
        {
            GameObject root = BuildKit.NewObject("TorretaMecha", null, Layers.enemy);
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
            controller.radius = 0.75f;
            controller.height = 1.8f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.3f;
            controller.slopeLimit = 50f;
            controller.skinWidth = 0.06f;
            controller.minMoveDistance = 0f;
            Enemy enemy = root.AddComponent<Enemy>();
            EnemyAnimator animator = root.AddComponent<EnemyAnimator>();
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.enemy);
            BuildKit.AddMesh(visual, Save(TurretMesh(), "TorretaMecha"), lit);
            var shineKit = new MeshKit();
            shineKit.Box(new Vector3(0f, 1.5f, 0.57f), new Vector3(0.22f, 0.14f, 0.06f), Swatch.Red);
            shineKit.Box(new Vector3(0f, 1.66f, -0.3f), new Vector3(0.12f, 0.12f, 0.12f), Swatch.Red);
            GameObject shine = BuildKit.NewObject("Brilho", visual.transform, Layers.enemy);
            BuildKit.AddMesh(shine, Save(shineKit, "TorretaMechaBrilho"), glow, false);
            GameObject hitbox = BuildKit.NewObject("Hitbox", root.transform, Layers.enemy);
            Rigidbody body = hitbox.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            AddBox(hitbox, new Vector3(0f, 1.05f, 0.1f), new Vector3(1.3f, 1.9f, 1.5f));
            enemy.enemyId = "torreta_mecha";
            enemy.displayName = "Torreta do Mecha";
            enemy.maxHealth = 90f;
            enemy.moveSpeed = 0f;
            enemy.damage = 0f;
            enemy.attackRange = 30f;
            enemy.attackWindup = 1f;
            enemy.attackCooldown = 2.8f;
            enemy.radius = 0.75f;
            enemy.height = 1.8f;
            enemy.headFraction = 0.75f;
            enemy.headCenter = new Vector3(0f, 1.35f, 0.15f);
            enemy.headRadius = 0.35f;
            enemy.aggroRange = 45f;
            enemy.leashRange = 0f;
            enemy.isRanged = true;
            enemy.projectileSpeed = 45f;
            enemy.projectileDamage = 4f;
            enemy.burstCount = 3;
            enemy.burstInterval = 0.1f;
            enemy.spreadAngle = 3.5f;
            enemy.muzzleOffset = new Vector3(0f, 1.32f, 1.35f);
            enemy.tracerColor = new Color(1f, 0.8f, 0.3f, 1f);
            enemy.coinMin = 1;
            enemy.coinMax = 3;
            enemy.lootTableId = "";
            enemy.moveStyle = MoveStyle.Stomp;
            enemy.turnSharpness = 6f;
            enemy.knockbackScale = 0f;
            enemy.hitKnockback = 0f;
            enemy.jumpSpeed = 0f;
            enemy.patrolRadius = 0.5f;
            enemy.structureDamageMultiplier = 0.5f;
            ItemDefinition smg = FindItem("smg");
            enemy.guns = smg == null ? new EnemyGun[0] : new[] { TurretGun(smg) };
            animator.flashMaterial = flash;
            animator.visual = visual.transform;
            animator.renderers = visual.GetComponentsInChildren<Renderer>(true);
            animator.hopHeight = 0f;
            animator.strideLength = 1f;
            animator.squash = 0.03f;
            animator.vfxScale = 1f;
            animator.idleVoice = false;
            animator.windupGrowl = false;
            animator.voiceSound = SfxId.ReloadStart;
            animator.aggroSound = SfxId.ReloadStart;
            animator.attackSound = SfxId.ReloadEnd;
            animator.deathSound = SfxId.Explosion;
            animator.aimVfxPrefab = Glint("TorretaMira");
            animator.hitVfxPrefab = Splash("TorretaAcerto", Swatch.Flash, Swatch.Gold);
            animator.deathVfxPrefab = Blast("TorretaMorte", Swatch.Fire, Swatch.Smoke, Swatch.MetalDark);
            animator.vanishVfxPrefab = Steam("TorretaSumir");
            BuildKit.SavePrefab(root, turretPrefabPath);
        }

        static EnemyGun TurretGun(ItemDefinition item)
        {
            return new EnemyGun
            {
                item = item,
                pellets = 1,
                damage = 4f,
                spread = 3.5f,
                burst = 3,
                burstInterval = 0.1f,
                range = 30f,
                speed = 45f,
                windup = 1f,
                cooldown = 2.8f,
                aimSound = SfxId.ReloadEnd,
                muzzleOffset = new Vector3(0f, 1.32f, 1.35f),
                ammoDrop = new EnemyDrop { itemId = "", min = 0, max = 0, chance = 0f },
                gunDropChance = 0f
            };
        }

        static MeshKit TurretMesh()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 3; i++)
            {
                float angle = i * 120f * Mathf.Deg2Rad + 0.5f;
                var foot = new Vector3(Mathf.Sin(angle) * 1.05f, 0.05f, Mathf.Cos(angle) * 1.05f);
                Limb(kit, new Vector3(0f, 0.85f, 0f), foot, 0.16f, Swatch.MechaGray);
                kit.Box(foot, new Vector3(0.3f, 0.1f, 0.3f), Swatch.MetalDark);
            }
            kit.Prism(new Vector3(0f, 0.75f, 0f), 0.35f, 0.3f, 0.3f, 8, Swatch.MetalDark);
            kit.Box(new Vector3(0f, 1.3f, 0f), new Vector3(1f, 0.7f, 1.1f), Swatch.MechaYellow);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.51f, 1.3f, 0f), new Vector3(0.04f, 0.5f, 0.9f), Swatch.Black);
                for (int k = 0; k < 3; k++) kit.Box(new Vector3(side * 0.53f, 1.3f, -0.3f + k * 0.3f), Quaternion.Euler(30f, 0f, 0f), new Vector3(0.04f, 0.55f, 0.12f), Swatch.Hazard);
                Rod(kit, new Vector3(side * 0.18f, 1.32f, 0.5f), new Vector3(side * 0.18f, 1.32f, 1.35f), new Vector2(0.09f, 0.08f), 6, Swatch.MetalDark);
            }
            kit.Box(new Vector3(0f, 1.32f, 0.6f), new Vector3(0.6f, 0.28f, 0.2f), Swatch.MechaGray);
            kit.Box(new Vector3(-0.62f, 1.1f, -0.2f), new Vector3(0.3f, 0.4f, 0.5f), Swatch.MechaGray);
            kit.Box(new Vector3(0f, 1.72f, -0.1f), new Vector3(0.7f, 0.12f, 0.8f), Swatch.MechaGray);
            Limb(kit, new Vector3(0.3f, 1.7f, -0.35f), new Vector3(0.35f, 2.3f, -0.4f), 0.04f, Swatch.MetalDark);
            return kit;
        }

        static void BuildMecha()
        {
            GameObject root = NewRoot("MechaBandido");
            MechaBandido boss = root.AddComponent<MechaBandido>();
            AddSync(root, true);
            Transform visual = Skeleton(root, boss);
            GameObject pelvis = Piece("Pelvis", visual, new Vector3(0f, 6.35f, 0f), Save(MechPelvis(), "MechaPelvis"), lit);
            AddBox(pelvis, Vector3.zero, new Vector3(3.6f, 1.3f, 2.4f));
            var thighs = new Transform[2];
            var shins = new Transform[2];
            var feet = new Transform[2];
            Mesh thighMesh = Save(MechThigh(), "MechaCoxa");
            Mesh shinMesh = Save(MechShin(), "MechaCanela");
            Mesh footMesh = Save(MechFoot(), "MechaPe");
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                string label = side == 0 ? "E" : "D";
                GameObject thigh = Piece("Coxa" + label, pelvis.transform, new Vector3(s * 1.75f, -0.3f, 0f), thighMesh, lit);
                AddCapsule(thigh, new Vector3(0f, -1.45f, 0.2f), 0.7f, 3.2f, 1);
                GameObject shin = Piece("Canela" + label, thigh.transform, new Vector3(0f, -2.9f, 0.35f), shinMesh, lit);
                AddCapsule(shin, new Vector3(0f, -1.45f, 0f), 0.75f, 3.2f, 1);
                GameObject foot = Piece("Pe" + label, shin.transform, new Vector3(0f, -2.9f, -0.3f), footMesh, lit);
                AddBox(foot, new Vector3(0f, -0.1f, 0.6f), new Vector3(1.9f, 0.5f, 3.2f));
                thighs[side] = thigh.transform;
                shins[side] = shin.transform;
                feet[side] = foot.transform;
            }
            GameObject torso = Piece("Torso", pelvis.transform, new Vector3(0f, 0.7f, 0f), Save(MechTorso(), "MechaTorso"), lit);
            AddBox(torso, new Vector3(0f, 1.4f, 0f), new Vector3(5.4f, 2.6f, 4.4f));
            AddBox(torso, new Vector3(0f, 3.5f, -0.9f), new Vector3(5.4f, 1.8f, 2.6f));
            Piece("Luzes", torso.transform, Vector3.zero, Save(MechLights(), "MechaLuzes"), glow);
            GameObject fury = Piece("Furia", torso.transform, Vector3.zero, Save(MechFury(), "MechaFuria"), glow);
            fury.SetActive(false);
            GameObject pilot = Piece("Piloto", torso.transform, new Vector3(0f, 2.75f, 0.9f), Save(MechPilot(), "MechaPiloto"), lit);
            AddBox(pilot, new Vector3(0f, 0.7f, 0f), new Vector3(1.3f, 2f, 1.2f));
            GameObject gunArm = Piece("BracoArma", torso.transform, new Vector3(-3.2f, 3f, 0.2f), Save(MechGunArm(), "MechaBracoArma"), lit);
            AddBox(gunArm, new Vector3(-0.2f, -1.5f, 1.6f), new Vector3(1.7f, 3.2f, 3.6f));
            GameObject barrels = Piece("Canos", gunArm.transform, new Vector3(-0.2f, -2f, 3.4f), Save(MechBarrels(), "MechaCanos"), lit);
            GameObject clawArm = Piece("BracoGarra", torso.transform, new Vector3(3.2f, 3f, 0.2f), Save(MechClawArm(), "MechaBracoGarra"), lit);
            AddBox(clawArm, new Vector3(0.2f, -1.8f, 1f), new Vector3(1.5f, 4f, 2.6f));
            GameObject pod = Piece("Lancador", torso.transform, new Vector3(1.4f, 4.55f, -0.6f), Save(MechPod(), "MechaLancador"), lit);
            AddBox(pod, new Vector3(0f, 0.75f, 0f), new Vector3(2.4f, 1.5f, 2.6f));
            var lidKit = new MeshKit();
            lidKit.Box(new Vector3(0f, 0.08f, 1.3f), new Vector3(2.45f, 0.16f, 2.6f), Swatch.MechaGray);
            lidKit.Box(new Vector3(0f, 0.18f, 1.3f), new Vector3(1.6f, 0.06f, 0.5f), Swatch.Hazard);
            GameObject lid = Piece("Tampa", pod.transform, new Vector3(0f, 1.5f, -1.3f), Save(lidKit, "MechaTampa"), lit);
            var hatchKit = new MeshKit();
            hatchKit.Box(new Vector3(0f, 0.9f, -0.07f), new Vector3(2.4f, 1.8f, 0.14f), Swatch.Hazard);
            hatchKit.Box(new Vector3(0f, 0.9f, -0.15f), new Vector3(2.4f, 0.4f, 0.04f), Swatch.Black);
            GameObject hatch = Piece("Escotilha", torso.transform, new Vector3(0f, 0.3f, -2.22f), Save(hatchKit, "MechaEscotilha"), lit);
            boss.bossId = "mecha_bandido";
            boss.displayName = "Mecha Bandido";
            boss.relicItemId = "reliquia_mecha_bandido";
            boss.baseHealth = 4200f;
            boss.baseDamage = 30f;
            boss.moveSpeed = 5f;
            boss.turnSpeed = 70f;
            boss.radius = 3f;
            boss.height = 12f;
            boss.headCenter = new Vector3(0f, 10.65f, 0.9f);
            boss.headRadius = 0.9f;
            boss.introDuration = 3.2f;
            boss.deathDuration = 6f;
            boss.contactPush = 7f;
            boss.maxSummons = 3;
            boss.roarSound = SfxId.BossWarning;
            boss.roarPitch = 1f;
            boss.telegraphColor = new Color(1f, 0.3f, 0.15f, 1f);
            boss.pelvis = pelvis.transform;
            boss.torso = torso.transform;
            boss.thighs = thighs;
            boss.shins = shins;
            boss.feet = feet;
            boss.gunArm = gunArm.transform;
            boss.barrels = barrels.transform;
            boss.clawArm = clawArm.transform;
            boss.pod = pod.transform;
            boss.podLid = lid.transform;
            boss.pilot = pilot.transform;
            boss.hatch = hatch.transform;
            boss.furyGlow = fury;
            boss.missilePrefab = Missile();
            boss.turretId = "torreta_mecha";
            var effects = new GameObject[MechaBandido.fxCount];
            effects[MechaBandido.fxSteam] = Steam("MechaVapor");
            effects[MechaBandido.fxExplosion] = Explosion("MechaExplosao");
            effects[MechaBandido.fxDust] = Dust("MechaPoeira", 40);
            effects[MechaBandido.fxStep] = Dust("MechaPasso", 14);
            effects[MechaBandido.fxFury] = Flare("MechaFuriaFx", Swatch.Fire, Swatch.Hazard);
            effects[MechaBandido.fxDeath] = Blast("MechaMorte", Swatch.Fire, Swatch.MechaYellow, Swatch.MetalDark);
            boss.fx = effects;
            boss.deathFxIndex = MechaBandido.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/MechaBandido.prefab");
        }

        static MeshKit MechPelvis()
        {
            var kit = new MeshKit();
            kit.Box(Vector3.zero, new Vector3(3.6f, 1.3f, 2.4f), Swatch.MechaGray);
            kit.Box(new Vector3(0f, -0.2f, 1.25f), new Vector3(2.4f, 0.8f, 0.2f), Swatch.MechaYellow);
            for (int k = 0; k < 4; k++) kit.Box(new Vector3(-0.9f + k * 0.6f, -0.2f, 1.37f), Quaternion.Euler(0f, 0f, 35f), new Vector3(0.22f, 0.9f, 0.05f), Swatch.Black);
            for (int side = -1; side <= 1; side += 2) Rod(kit, new Vector3(side * 1.6f, 0f, -0.6f), new Vector3(side * 1.6f, 0f, 0.6f), new Vector2(0.62f, 0.62f), 8, Swatch.MetalDark);
            return kit;
        }

        static MeshKit MechThigh()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one * 0.75f, 0, 0.02f, 501, Swatch.MetalDark);
            Limb(kit, Vector3.zero, new Vector3(0f, -2.9f, 0.35f), 1.15f, Swatch.MechaYellow);
            kit.Box(new Vector3(0f, -1.4f, 0.72f), new Vector3(1.25f, 1.9f, 0.25f), Swatch.MechaGray);
            for (int k = 0; k < 3; k++) kit.Box(new Vector3(0f, -0.9f - k * 0.5f, 0.86f), Quaternion.Euler(0f, 0f, 30f), new Vector3(1.1f, 0.16f, 0.04f), k % 2 == 0 ? Swatch.Hazard : Swatch.Black);
            Rod(kit, new Vector3(0.62f, -0.3f, -0.3f), new Vector3(0.62f, -2.5f, 0f), new Vector2(0.14f, 0.14f), 6, Swatch.MetalLight);
            return kit;
        }

        static MeshKit MechShin()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0f, 0.12f), Vector3.one * 0.78f, 0, 0.02f, 502, Swatch.MechaYellow);
            Limb(kit, Vector3.zero, new Vector3(0f, -2.9f, -0.3f), 1.25f, Swatch.MechaGray);
            Rod(kit, new Vector3(0f, -0.4f, -0.65f), new Vector3(0f, -2.4f, -0.75f), new Vector2(0.16f, 0.16f), 6, Swatch.MetalLight);
            kit.Box(new Vector3(0f, -1.4f, 0.58f), new Vector3(1.3f, 2.1f, 0.3f), Swatch.MechaYellow);
            kit.Box(new Vector3(0f, -2.2f, 0.75f), new Vector3(1.32f, 0.3f, 0.06f), Swatch.Hazard);
            kit.Box(new Vector3(0f, -2.5f, 0.75f), new Vector3(1.32f, 0.3f, 0.06f), Swatch.Black);
            return kit;
        }

        static MeshKit MechFoot()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one * 0.58f, 0, 0.02f, 503, Swatch.MetalDark);
            kit.Box(new Vector3(0f, -0.1f, 0.6f), new Vector3(1.9f, 0.45f, 3.2f), Swatch.MechaGray);
            kit.Box(new Vector3(0f, 0.08f, 2.1f), new Vector3(1.95f, 0.35f, 0.6f), Swatch.Hazard);
            kit.Box(new Vector3(0f, -0.05f, -0.9f), new Vector3(1.2f, 0.4f, 0.8f), Swatch.MechaGray);
            for (int t = -1; t <= 1; t++) Cone(kit, new Vector3(t * 0.6f, -0.15f, 2.25f), Vector3.forward, 0.16f, 0.45f, Swatch.MetalDark);
            return kit;
        }

        static MeshKit MechTorso()
        {
            var kit = new MeshKit();
            for (int flank = -1; flank <= 1; flank += 2)
            {
                var pipe = new Vector3(flank * 2.24f, 3.7f, -1.66f);
                kit.Prism(pipe, .39f, .38f, 2.1f, 8, Swatch.MetalDark);
                kit.Prism(pipe + Vector3.up * 1.73f, .45f, .45f, .26f, 8, Swatch.Rust);
                kit.Prism(pipe + Vector3.up * 2.1f, .31f, .31f, .02f, 8, Swatch.Black);
                for (int i = 0; i < 3; i++)
                    kit.Box(new Vector3(flank * 2.71f, 1.25f, i * .65f), Quaternion.Euler(-28, 0, 0), new Vector3(.07f, 1.45f, .27f), Swatch.Black);
            }
            kit.Box(new Vector3(0f, 1.4f, 0f), new Vector3(5.4f, 2.6f, 4.4f), Swatch.MechaYellow);
            kit.Box(new Vector3(0f, 3.4f, -1.1f), new Vector3(5.4f, 1.4f, 2.2f), Swatch.MechaYellow);
            kit.Box(new Vector3(0f, 4.35f, 0.2f), new Vector3(5f, 0.4f, 4f), Swatch.MechaGray);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 2.4f, 3.3f, 2f), new Vector3(0.3f, 1.8f, 0.3f), Swatch.MechaGray);
                kit.Box(new Vector3(side * 2.4f, 3.3f, -0.2f), new Vector3(0.3f, 1.8f, 0.3f), Swatch.MechaGray);
                kit.Box(new Vector3(side * 2.75f, 1.4f, 0f), new Vector3(0.2f, 2f, 3.6f), Swatch.MechaGray);
                Rod(kit, new Vector3(side * 1.5f, 3.9f, -2f), new Vector3(side * 1.6f, 6f, -2.3f), new Vector2(0.32f, 0.3f), 7, Swatch.MetalDark);
                Rod(kit, new Vector3(side * 1.6f, 5.85f, -2.28f), new Vector3(side * 1.61f, 6.15f, -2.33f), new Vector2(0.38f, 0.38f), 7, Swatch.Rust);
                kit.Box(new Vector3(side * 2.86f, 1.6f, 0.6f), Quaternion.Euler(0f, 0f, 45f), new Vector3(0.9f, 0.18f, 0.06f), Swatch.ClothRed);
                kit.Box(new Vector3(side * 2.86f, 1.6f, 0.6f), Quaternion.Euler(0f, 0f, -45f), new Vector3(0.9f, 0.18f, 0.06f), Swatch.ClothRed);
            }
            kit.Box(new Vector3(0f, 4f, 2.05f), new Vector3(4.8f, 0.25f, 0.25f), Swatch.MechaGray);
            kit.Box(new Vector3(0f, 2.7f, 1.6f), new Vector3(3f, 0.2f, 1f), Swatch.MechaGray);
            for (int k = -4; k <= 4; k++) kit.Box(new Vector3(k * 0.56f, 0.6f, 2.22f), new Vector3(0.56f, 0.5f, 0.06f), (k & 1) == 0 ? Swatch.Hazard : Swatch.Black);
            kit.Box(new Vector3(0f, 1.6f, 2.21f), new Vector3(2.2f, 0.8f, 0.04f), Swatch.MechaGray);
            Rod(kit, new Vector3(2f, 4.5f, -1.3f), new Vector3(2.2f, 7f, -1.6f), new Vector2(0.06f, 0.05f), 5, Swatch.MetalDark);
            kit.Box(new Vector3(2.15f, 6.4f, -1.52f), Quaternion.Euler(0f, 0f, 8f), new Vector3(0.05f, 0.5f, 0.8f), Swatch.ClothRed);
            return kit;
        }

        static MeshKit MechLights()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 1.6f, 1.8f, 2.24f), new Vector3(0.6f, 0.4f, 0.06f), Swatch.Flash);
            kit.Box(new Vector3(2.22f, 7.05f, -1.62f), new Vector3(0.22f, 0.22f, 0.22f), Swatch.Red);
            return kit;
        }

        static MeshKit MechFury()
        {
            var kit = new MeshKit();
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2) kit.Box(new Vector3(x * 2.3f, 4.65f, 0.2f + z * 1.7f), new Vector3(0.36f, 0.36f, 0.36f), Swatch.Red);
                Rod(kit, new Vector3(x * 1.61f, 6.15f, -2.33f), new Vector3(x * 1.62f, 6.3f, -2.36f), new Vector2(0.3f, 0.3f), 7, Swatch.Fire);
                for (int k = 0; k < 3; k++) kit.Box(new Vector3(x * 2.87f, 0.9f + k * 0.35f, -1f), new Vector3(0.04f, 0.14f, 1.4f), Swatch.Fire);
            }
            return kit;
        }

        static MeshKit MechPilot()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0f, 0f), new Vector3(1.2f, 1f, 0.7f), Swatch.ClothBrown);
            kit.Box(new Vector3(0f, 0.05f, 0.36f), new Vector3(0.9f, 0.8f, 0.04f), Swatch.Leather);
            kit.Box(new Vector3(0f, 0.85f, 0f), new Vector3(0.75f, 0.8f, 0.75f), Swatch.Skin);
            kit.Box(new Vector3(0f, 0.68f, 0.38f), new Vector3(0.78f, 0.34f, 0.06f), Swatch.ClothRed);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.17f, 0.97f, 0.38f), new Vector3(0.13f, 0.08f, 0.04f), Swatch.EyeBlack);
                Limb(kit, new Vector3(side * 0.62f, 0.25f, 0f), new Vector3(side * 0.55f, -0.2f, 0.7f), 0.28f, Swatch.ClothBrown);
                kit.Box(new Vector3(side * 0.55f, -0.25f, 0.78f), new Vector3(0.22f, 0.22f, 0.22f), Swatch.Skin);
                Limb(kit, new Vector3(side * 0.55f, -0.8f, 0.9f), new Vector3(side * 0.55f, -0.2f, 0.82f), 0.1f, Swatch.MetalDark);
            }
            kit.Box(new Vector3(0f, 1.3f, 0f), new Vector3(1.5f, 0.08f, 1.4f), Swatch.Leather);
            kit.Box(new Vector3(0f, 1.55f, 0f), new Vector3(0.8f, 0.45f, 0.75f), Swatch.Leather);
            kit.Box(new Vector3(0f, 1.38f, 0f), new Vector3(0.82f, 0.1f, 0.77f), Swatch.ClothRed);
            kit.Box(new Vector3(0f, 0.9f, -0.4f), new Vector3(0.7f, 0.5f, 0.1f), Swatch.ClothBlack);
            return kit;
        }

        static MeshKit MechGunArm()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one * 0.95f, 0, 0.02f, 504, Swatch.MechaGray);
            kit.Box(new Vector3(-0.2f, 0.6f, 0f), new Vector3(1.6f, 0.5f, 1.8f), Swatch.Hazard);
            kit.Box(new Vector3(-0.2f, 0.62f, 0f), new Vector3(1.62f, 0.2f, 0.4f), Swatch.Black);
            Limb(kit, Vector3.zero, new Vector3(-0.2f, -1.6f, 0.9f), 0.9f, Swatch.MechaYellow);
            kit.Box(new Vector3(-0.2f, -2f, 2f), new Vector3(1.5f, 1.5f, 2.8f), Swatch.MechaGray);
            kit.Box(new Vector3(-1.2f, -2.3f, 1.4f), new Vector3(0.7f, 1.3f, 1.6f), Swatch.Hazard);
            Limb(kit, new Vector3(-1.1f, -2.9f, 1.6f), new Vector3(-0.5f, -2.6f, 2.6f), 0.25f, Swatch.Gold);
            return kit;
        }

        static MeshKit MechBarrels()
        {
            var kit = new MeshKit();
            for (int k = 0; k < 6; k++)
            {
                float angle = k * 60f * Mathf.Deg2Rad;
                var offset = new Vector3(Mathf.Cos(angle) * 0.36f, Mathf.Sin(angle) * 0.36f, 0f);
                Rod(kit, offset, offset + Vector3.forward * 3.2f, new Vector2(0.13f, 0.13f), 6, Swatch.MetalDark);
            }
            Rod(kit, Vector3.zero, new Vector3(0f, 0f, 0.35f), new Vector2(0.62f, 0.62f), 8, Swatch.MechaGray);
            Rod(kit, new Vector3(0f, 0f, 2.85f), new Vector3(0f, 0f, 3.05f), new Vector2(0.58f, 0.58f), 8, Swatch.MechaGray);
            Rod(kit, new Vector3(0f, 0f, 0.3f), new Vector3(0f, 0f, 3f), new Vector2(0.12f, 0.12f), 6, Swatch.Black);
            return kit;
        }

        static MeshKit MechClawArm()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one * 0.95f, 0, 0.02f, 505, Swatch.MechaGray);
            kit.Box(new Vector3(0.2f, 0.6f, 0f), new Vector3(1.6f, 0.5f, 1.8f), Swatch.MechaYellow);
            var elbow = new Vector3(0.2f, -2.2f, 0.8f);
            var wrist = new Vector3(0.2f, -3.4f, 2f);
            Limb(kit, Vector3.zero, elbow, 0.95f, Swatch.MechaGray);
            kit.Blob(elbow, Vector3.one * 0.6f, 0, 0.02f, 506, Swatch.MetalDark);
            Limb(kit, elbow, wrist, 0.85f, Swatch.MechaYellow);
            kit.Box(wrist, new Vector3(1f, 0.6f, 0.8f), Swatch.MechaGray);
            for (int f = -1; f <= 1; f++)
            {
                var knuckle = wrist + new Vector3(f * 0.35f, -0.2f, 0.4f);
                var tip = knuckle + new Vector3(f * 0.25f, -0.9f, 0.7f);
                Limb(kit, knuckle, tip, 0.22f, Swatch.MetalDark);
                Cone(kit, tip, new Vector3(0f, -1f, -0.3f), 0.13f, 0.45f, Swatch.MetalLight);
            }
            return kit;
        }

        static MeshKit MechPod()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.75f, 0f), new Vector3(2.4f, 1.5f, 2.6f), Swatch.MechaYellow);
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 1.21f, 0.75f, 0f), new Vector3(0.04f, 0.4f, 2.4f), Swatch.Hazard);
            for (int gx = 0; gx < 2; gx++)
            {
                for (int gz = 0; gz < 3; gz++)
                {
                    var hole = new Vector3(-0.45f + gx * 0.9f, 1.5f, -0.8f + gz * 0.8f);
                    kit.Box(hole, new Vector3(0.6f, 0.04f, 0.6f), Swatch.Black);
                    Cone(kit, hole + Vector3.down * 0.3f, Vector3.up, 0.22f, 0.32f, Swatch.Red);
                }
            }
            kit.Box(new Vector3(0f, -0.1f, 0f), new Vector3(1f, 0.3f, 1f), Swatch.MetalDark);
            return kit;
        }

        static GameObject Missile()
        {
            GameObject root = BuildKit.NewObject("MisselMecha");
            var kit = new MeshKit();
            Rod(kit, new Vector3(0f, 0f, -0.8f), new Vector3(0f, 0f, 0.6f), new Vector2(0.24f, 0.24f), 7, Swatch.MechaGray);
            Cone(kit, new Vector3(0f, 0f, 0.6f), Vector3.forward, 0.24f, 0.5f, Swatch.Red);
            for (int k = 0; k < 4; k++) kit.Box(new Vector3(0f, 0f, -0.65f), Quaternion.Euler(0f, 0f, k * 90f), new Vector3(0.08f, 0.9f, 0.35f), Swatch.Hazard);
            GameObject shell = BuildKit.NewObject("Corpo", root.transform);
            BuildKit.AddMesh(shell, Save(kit, "MisselMecha"), lit, false);
            var flameKit = new MeshKit();
            Cone(flameKit, new Vector3(0f, 0f, -0.8f), Vector3.back, 0.2f, 0.7f, Swatch.Fire);
            GameObject flame = BuildKit.NewObject("Chama", root.transform);
            BuildKit.AddMesh(flame, Save(flameKit, "MisselMechaChama"), glow, false);
            GameObject trail = BuildKit.NewObject("Rastro", root.transform);
            trail.transform.localPosition = new Vector3(0f, 0f, -0.9f);
            ParticleSystem smoke = AddLoop(trail, "Fumaca", new Puff { lifetime = 0.8f, speed = 0.4f, size = 0.8f, gravity = -0.1f, cone = 10f, radius = 0.1f, light = Swatch.Smoke, dark = Swatch.White }, 45f);
            ParticleSystem.MainModule main = smoke.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
            return SaveLocal(root);
        }

        static void BuildFarao()
        {
            GameObject root = NewRoot("FaraoLich");
            FaraoLich boss = root.AddComponent<FaraoLich>();
            AddSync(root, true);
            Transform visual = Skeleton(root, boss);
            GameObject body = Piece("Corpo", visual, Vector3.zero, Save(LichTorso(), "FaraoTronco"), lit);
            AddCapsule(body, new Vector3(0f, 3.2f, 0f), 1.9f, 8f, 1);
            GameObject robe = Piece("Manto", body.transform, new Vector3(0f, 3.4f, 0f), Save(LichRobe(), "FaraoManto"), lit);
            Mesh wrapMesh = Save(LichWrap(), "FaraoFaixa");
            var wraps = new Transform[7];
            for (int i = 0; i < wraps.Length; i++)
            {
                float angle = i / (float)wraps.Length * Mathf.PI * 2f + 0.3f;
                GameObject wrap = Piece("Faixa" + i, robe.transform, new Vector3(Mathf.Sin(angle) * 2.2f, -4.2f, Mathf.Cos(angle) * 2.2f), wrapMesh, lit);
                wrap.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);
                wraps[i] = wrap.transform;
            }
            GameObject head = Piece("Cabeca", body.transform, new Vector3(0f, 6.8f, 0f), Save(LichHead(), "FaraoCabeca"), lit);
            AddSphere(head, new Vector3(0f, 0.9f, 0f), 1.1f);
            Piece("Olhos", head.transform, Vector3.zero, Save(LichEyes(), "FaraoOlhos"), glow);
            GameObject fury = Piece("Furia", body.transform, Vector3.zero, Save(LichFury(), "FaraoFuria"), glow);
            fury.SetActive(false);
            var arms = new Transform[2];
            Transform staff = null;
            Transform orb = null;
            for (int side = 0; side < 2; side++)
            {
                float s = side == 0 ? -1f : 1f;
                GameObject arm = Piece(side == 0 ? "BracoE" : "BracoD", body.transform, new Vector3(s * 2f, 6f, 0f), Save(LichArm(s), "FaraoBraco" + side), lit);
                AddCapsule(arm, new Vector3(0f, -2.2f, 0.3f), 0.5f, 4.6f, 1);
                arms[side] = arm.transform;
                if (side == 1)
                {
                    var palm = new MeshKit();
                    palm.Blob(new Vector3(0f, -4.65f, 0.55f), Vector3.one * 0.42f, 0, 0.05f, 610, Swatch.LichGlow);
                    Piece("Magia", arm.transform, Vector3.zero, Save(palm, "FaraoMaoBrilho"), glow);
                    continue;
                }
                GameObject staffObject = Piece("Cajado", arm.transform, new Vector3(0f, -4.4f, 0.6f), Save(LichStaff(), "FaraoCajado"), lit);
                var orbKit = new MeshKit();
                orbKit.Blob(Vector3.zero, Vector3.one * 0.62f, 1, 0.04f, 611, Swatch.LichGlow);
                GameObject orbObject = Piece("Orbe", staffObject.transform, new Vector3(0f, 6.35f, 0f), Save(orbKit, "FaraoOrbe"), glow);
                staff = staffObject.transform;
                orb = orbObject.transform;
            }
            boss.bossId = "farao_lich";
            boss.displayName = "Faraó Lich";
            boss.relicItemId = "reliquia_farao_lich";
            boss.baseHealth = 3800f;
            boss.baseDamage = 28f;
            boss.moveSpeed = 4.5f;
            boss.turnSpeed = 100f;
            boss.radius = 2.2f;
            boss.height = 11f;
            boss.hoverHeight = 2.2f;
            boss.headCenter = new Vector3(0f, 7.7f, 0.15f);
            boss.headRadius = 1f;
            boss.introDuration = 3.5f;
            boss.deathDuration = 5f;
            boss.contactPush = 6f;
            boss.maxSummons = 3;
            boss.roarPitch = 0.6f;
            boss.telegraphColor = new Color(0.62f, 0.3f, 1f, 1f);
            boss.body = body.transform;
            boss.head = head.transform;
            boss.arms = arms;
            boss.staff = staff;
            boss.orb = orb;
            boss.robe = robe.transform;
            boss.wraps = wraps;
            boss.furyGlow = fury;
            boss.minionId = "mumia";
            boss.beamPrefab = Beam();
            boss.darknessPrefab = Darkness();
            var effects = new GameObject[FaraoLich.fxCount];
            effects[FaraoLich.fxTeleport] = Teleport("FaraoTeleporte");
            effects[FaraoLich.fxCast] = Flare("FaraoConjuro", Swatch.LichGlow, Swatch.LichPurple);
            effects[FaraoLich.fxRise] = Rise("FaraoRessurgir");
            effects[FaraoLich.fxFury] = Flare("FaraoFuriaFx", Swatch.LichPurple, Swatch.Gold);
            effects[FaraoLich.fxDeath] = Blast("FaraoMorte", Swatch.LichGlow, Swatch.MummyCloth, Swatch.Gold);
            boss.fx = effects;
            boss.deathFxIndex = FaraoLich.fxDeath;
            BuildKit.SavePrefab(root, bossFolder + "/FaraoLich.prefab");
        }

        static MeshKit LichTorso()
        {
            var kit = new MeshKit();
            Rod(kit, new Vector3(0f, 3.3f, 0f), new Vector3(0f, 6.6f, 0f), new Vector2(1.5f, 1.9f), 8, Swatch.MummyCloth);
            for (int k = 0; k < 6; k++)
            {
                float y = 3.6f + k * 0.5f;
                kit.Box(new Vector3(0f, y, 0f), Quaternion.Euler(0f, k * 23f, k % 2 == 0 ? 9f : -9f), new Vector3(3.4f + k * 0.12f, 0.16f, 3.4f + k * 0.12f), k % 2 == 0 ? Swatch.Bone : Swatch.Paper);
            }
            kit.Prism(new Vector3(0f, 6.2f, 0f), 2.35f, 1.25f, 0.55f, 12, Swatch.Gold);
            for (int k = 0; k < 12; k++)
            {
                float angle = k / 12f * Mathf.PI * 2f;
                kit.Box(new Vector3(Mathf.Sin(angle) * 1.95f, 6.42f, Mathf.Cos(angle) * 1.95f), Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f), new Vector3(0.36f, 0.14f, 0.5f), k % 2 == 0 ? Swatch.LichPurple : Swatch.Crystal);
            }
            kit.Prism(new Vector3(0f, 3.2f, 0f), 1.62f, 1.62f, 0.4f, 8, Swatch.Gold);
            kit.Box(new Vector3(0f, 2.6f, 1.45f), new Vector3(0.7f, 1.4f, 0.12f), Swatch.LichPurple);
            kit.Box(new Vector3(0f, 2.2f, 1.47f), new Vector3(0.5f, 0.14f, 0.1f), Swatch.Gold);
            return kit;
        }

        static MeshKit LichRobe()
        {
            var kit = new MeshKit();
            Rod(kit, new Vector3(0f, -4.9f, 0f), Vector3.zero, new Vector2(2.4f, 1.5f), 8, Swatch.MummyCloth);
            Rod(kit, new Vector3(0f, -4.95f, 0f), new Vector3(0f, -4.5f, 0f), new Vector2(2.45f, 2.35f), 8, Swatch.LichPurple);
            for (int k = 0; k < 5; k++)
            {
                float y = -4f + k * 0.8f;
                float r = Mathf.Lerp(2.3f, 1.55f, (y + 4.9f) / 4.9f);
                kit.Box(new Vector3(0f, y, 0f), Quaternion.Euler(0f, 15f + k * 31f, k % 2 == 0 ? 7f : -7f), new Vector3(r * 1.75f, 0.15f, r * 1.75f), Swatch.Bone);
            }
            kit.Box(new Vector3(0f, -2.2f, 1.9f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(0.9f, 4.2f, 0.12f), Swatch.LichPurple);
            for (int k = 0; k < 4; k++) kit.Box(new Vector3(0f, -0.9f - k * 1f, 1.96f - k * 0.2f), Quaternion.Euler(-12f, 0f, 0f), new Vector3(0.95f, 0.12f, 0.1f), Swatch.Gold);
            return kit;
        }

        static MeshKit LichWrap()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, -0.5f, 0f), Quaternion.Euler(6f, 0f, 0f), new Vector3(0.55f, 1f, 0.1f), Swatch.MummyCloth);
            kit.Box(new Vector3(0.05f, -1.2f, 0.08f), Quaternion.Euler(14f, 0f, 8f), new Vector3(0.4f, 0.45f, 0.08f), Swatch.Bone);
            return kit;
        }

        static MeshKit LichHead()
        {
            var kit = new MeshKit();
            for (int i = -3; i <= 3; i++)
            {
                Quaternion rot = Quaternion.Euler(0, 0, i * 22);
                Vector3 ray = rot * Vector3.up;
                kit.Box(Vector3.up + ray * 1.16f, rot, new Vector3(.23f, 1.12f, .28f), Swatch.Gold);
                kit.Blob(Vector3.up + ray * 1.76f, Vector3.one * .18f, 0, 0, i + 3, Swatch.LichPurple);
            }
            kit.Box(new Vector3(0f, 0.9f, 0.15f), new Vector3(1.3f, 1.6f, 1.2f), Swatch.Gold);
            kit.Box(new Vector3(0f, 1.25f, 0.76f), new Vector3(1f, 0.14f, 0.06f), Swatch.LichPurple);
            kit.Box(new Vector3(0f, 0.55f, 0.78f), new Vector3(0.22f, 0.5f, 0.1f), Swatch.Gold);
            kit.Box(new Vector3(0f, 0.2f, 0.74f), new Vector3(0.6f, 0.1f, 0.06f), Swatch.Black);
            kit.Box(new Vector3(0f, 1.25f, -0.3f), new Vector3(2.1f, 1.6f, 1.4f), Swatch.Gold);
            for (int k = 0; k < 5; k++) kit.Box(new Vector3(0f, 0.65f + k * 0.3f, -0.3f), new Vector3(2.14f, 0.12f, 1.44f), Swatch.LichPurple);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * 0.9f, 0.05f, 0.25f), Quaternion.Euler(0f, 0f, side * 6f), new Vector3(0.45f, 1.9f, 0.95f), Swatch.Gold);
                for (int k = 0; k < 4; k++) kit.Box(new Vector3(side * 0.9f, -0.6f + k * 0.42f, 0.25f), Quaternion.Euler(0f, 0f, side * 6f), new Vector3(0.48f, 0.12f, 0.98f), Swatch.LichPurple);
            }
            kit.Box(new Vector3(0f, 1.85f, 0.78f), new Vector3(0.22f, 0.4f, 0.16f), Swatch.Gold);
            Cone(kit, new Vector3(0f, 2.02f, 0.84f), new Vector3(0f, 0.5f, 1f), 0.13f, 0.35f, Swatch.Gold);
            kit.Box(new Vector3(0f, -0.25f, 0.6f), new Vector3(0.36f, 1f, 0.3f), Swatch.Gold);
            for (int k = 0; k < 3; k++) kit.Box(new Vector3(0f, -0.55f + k * 0.3f, 0.6f), new Vector3(0.38f, 0.07f, 0.32f), Swatch.LichPurple);
            return kit;
        }

        static MeshKit LichEyes()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 0.3f, 1.02f, 0.77f), new Vector3(0.3f, 0.14f, 0.06f), Swatch.LichGlow);
            kit.Box(new Vector3(0f, 1.95f, 0.88f), new Vector3(0.1f, 0.1f, 0.08f), Swatch.Red);
            return kit;
        }

        static MeshKit LichFury()
        {
            var kit = new MeshKit();
            for (int k = 0; k < 8; k++)
            {
                float angle = k / 8f * Mathf.PI * 2f;
                var normal = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                kit.Box(normal * 1.72f + Vector3.up * (4.2f + (k % 3) * 0.6f), Quaternion.LookRotation(normal), new Vector3(0.18f, 0.5f, 0.06f), Swatch.Magic);
                kit.Box(normal * 2.05f + Vector3.up * 1.6f, Quaternion.LookRotation(normal) * Quaternion.Euler(0f, 0f, 45f), new Vector3(0.3f, 0.3f, 0.06f), Swatch.LichGlow);
            }
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 0.3f, 7.82f, 0.95f), new Vector3(0.38f, 0.2f, 0.04f), Swatch.LichGlow);
            return kit;
        }

        static MeshKit LichArm(float s)
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, new Vector3(0.75f, 0.6f, 0.75f), 0, 0.03f, 620, Swatch.Gold);
            var elbow = new Vector3(0f, -2.2f, 0.2f);
            var wrist = new Vector3(0f, -4.2f, 0.5f);
            Rod(kit, Vector3.zero, elbow, new Vector2(0.5f, 0.42f), 7, Swatch.MummyCloth);
            Rod(kit, elbow, wrist, new Vector2(0.42f, 0.36f), 7, Swatch.MummyCloth);
            for (int k = 0; k < 5; k++)
            {
                Vector3 point = k < 3 ? Vector3.Lerp(Vector3.zero, elbow, 0.2f + k * 0.3f) : Vector3.Lerp(elbow, wrist, 0.25f + (k - 3) * 0.45f);
                kit.Box(point, Quaternion.Euler(k * 17f, k * 40f, k % 2 == 0 ? 20f : -20f), new Vector3(1f, 0.1f, 1f), Swatch.Bone);
            }
            Rod(kit, Vector3.Lerp(elbow, wrist, 0.7f), Vector3.Lerp(elbow, wrist, 0.85f), new Vector2(0.46f, 0.44f), 7, Swatch.Gold);
            kit.Box(new Vector3(0f, -4.6f, 0.55f), new Vector3(0.6f, 0.6f, 0.45f), Swatch.Bone);
            for (int f = 0; f < 4; f++) Limb(kit, new Vector3(-0.22f + f * 0.15f, -4.85f, 0.6f), new Vector3(-0.25f + f * 0.17f, -5.35f, 0.85f), 0.09f, Swatch.Bone);
            return kit;
        }

        static MeshKit LichStaff()
        {
            var kit = new MeshKit();
            for (int k = 0; k < 6; k++)
            {
                float y0 = -3.5f + k * 1.5f;
                Rod(kit, new Vector3(0f, y0, 0f), new Vector3(0f, y0 + 1.5f, 0f), new Vector2(0.15f, 0.15f), 6, k % 2 == 0 ? Swatch.Gold : Swatch.Black);
            }
            kit.Box(new Vector3(0f, 5.7f, 0f), new Vector3(1.4f, 0.22f, 0.22f), Swatch.Gold);
            for (int k = 0; k < 10; k++)
            {
                float angle = k / 10f * Mathf.PI * 2f;
                kit.Box(new Vector3(Mathf.Sin(angle) * 0.62f, 6.35f + Mathf.Cos(angle) * 0.82f, 0f), Quaternion.Euler(0f, 0f, -angle * Mathf.Rad2Deg), new Vector3(0.18f, 0.48f, 0.18f), Swatch.Gold);
            }
            return kit;
        }

        static GameObject Beam()
        {
            GameObject root = BuildKit.NewObject("RaioMaldicao");
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0f, 0.5f), new Vector3(1.3f, 1.3f, 1f), Swatch.LichPurple);
            kit.Box(new Vector3(0f, 0f, 0.5f), Quaternion.Euler(0f, 0f, 45f), new Vector3(0.9f, 0.9f, 1.002f), Swatch.Magic);
            GameObject outer = BuildKit.NewObject("Feixe", root.transform);
            BuildKit.AddMesh(outer, Save(kit, "FaraoRaio"), glow, false);
            var core = new MeshKit();
            core.Box(new Vector3(0f, 0f, 0.5f), new Vector3(0.45f, 0.45f, 1.004f), Swatch.White);
            GameObject inner = BuildKit.NewObject("Nucleo", root.transform);
            BuildKit.AddMesh(inner, Save(core, "FaraoRaioNucleo"), glow, false);
            GameObject sparks = BuildKit.NewObject("Faiscas", root.transform);
            ParticleSystem burst = AddPuff(sparks, "Brilho", new Puff { count = 24, lifetime = 0.5f, speed = 6f, size = 0.5f, gravity = -0.2f, cone = 70f, radius = 0.4f, light = Swatch.LichGlow, dark = Swatch.Magic });
            ParticleSystem.MainModule main = burst.main;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            return SaveVfx(root, 0.65f);
        }

        static GameObject Darkness()
        {
            GameObject root = BuildKit.NewObject("EscuridaoFarao");
            Material shade = DarknessMaterial();
            var wall = new MeshKit();
            const int sides = 32;
            for (int i = 0; i < sides; i++)
            {
                float a0 = i / (float)sides * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)sides * Mathf.PI * 2f;
                var p0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0));
                var p1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1));
                Vector3 outward = (p0 + p1).normalized;
                wall.QuadFacing(p0, p1, p1 + Vector3.up, p0 + Vector3.up, outward, Swatch.White);
                wall.QuadFacing(p0, p1, p1 + Vector3.up, p0 + Vector3.up, -outward, Swatch.White);
            }
            GameObject wallObject = BuildKit.NewObject("Parede", root.transform);
            BuildKit.AddMesh(wallObject, Save(wall, "FaraoEscuridaoParede"), shade, false);
            GameObject shadow = BuildKit.NewObject("Sombra", root.transform);
            BuildKit.AddMesh(shadow, Save(Annulus(1f, 6.5f, 0.008f, Swatch.White), "FaraoEscuridaoSombra"), shade, false);
            GameObject ring = BuildKit.NewObject("Anel", root.transform);
            BuildKit.AddMesh(ring, Save(Annulus(0.94f, 1f, 0.012f, Swatch.Gold), "FaraoEscuridaoAnel"), glow, false);
            GameObject motes = BuildKit.NewObject("Particulas", root.transform);
            ParticleSystem dark = AddLoop(motes, "Trevas", new Puff { lifetime = 2.2f, speed = 1.6f, size = 1.4f, gravity = -0.15f, cone = 8f, radius = 1f, light = Swatch.LichPurple, dark = Swatch.Black }, 60f);
            ParticleSystem.MainModule main = dark.main;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            ParticleSystem.ShapeModule shape = dark.shape;
            shape.radiusThickness = 0f;
            return SaveLocal(root);
        }

        static Material DarknessMaterial()
        {
            Material source = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.ghostInvalidMaterial);
            if (source == null) return lit;
            var material = new Material(source) { name = "EscuridaoFarao" };
            material.SetColor("_BaseColor", new Color(0.1f, 0.02f, 0.16f, 0.55f));
            return BuildKit.SaveAsset(material, darknessMaterialPath);
        }

        static MeshKit Annulus(float inner, float outer, float lift, Swatch swatch)
        {
            var kit = new MeshKit();
            const int sides = 32;
            for (int i = 0; i < sides; i++)
            {
                float a0 = i / (float)sides * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)sides * Mathf.PI * 2f;
                var d0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0));
                var d1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1));
                Vector3 up = Vector3.up * lift;
                kit.QuadFacing(d0 * inner + up, d0 * outer + up, d1 * outer + up, d1 * inner + up, Vector3.up, swatch);
            }
            return kit;
        }

        static MeshKit Mound(Vector3 radii, int seed)
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, -radii.y * 0.35f, 0f), radii, 1, 0.12f, seed, d => d.y > 0.45f ? Swatch.DesertSand : Swatch.DesertSandDark);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 1.3f + seed;
                kit.Box(new Vector3(Mathf.Sin(angle) * radii.x * 0.7f, 0.1f, Mathf.Cos(angle) * radii.z * 0.7f), Quaternion.Euler(i * 23f, i * 61f, 0f), Vector3.one * (0.4f + (i % 3) * 0.2f), Swatch.Sandstone);
            }
            return kit;
        }

        static GameObject SandBurst(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Areia", new Puff { count = 40, lifetime = 1.2f, speed = 9f, size = 1.3f, gravity = 1f, cone = 60f, radius = 1f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            AddPuff(root, "Pedras", new Puff { count = 12, lifetime = 1f, speed = 10f, size = 0.5f, gravity = 2f, cone = 45f, radius = 0.6f, light = Swatch.Sandstone, dark = Swatch.SandstoneDark });
            return SaveVfx(root, 1.4f);
        }

        static GameObject Eruption(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Geiser", new Puff { count = 70, lifetime = 1.6f, speed = 16f, size = 1.7f, gravity = 1.4f, cone = 22f, radius = 1.5f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            AddPuff(root, "Pedras", new Puff { count = 20, lifetime = 1.5f, speed = 14f, size = 0.7f, gravity = 2.2f, cone = 35f, radius = 1f, light = Swatch.Sandstone, dark = Swatch.SandstoneDark });
            ParticleSystem ring = AddPuff(root, "Anel", new Puff { count = 36, lifetime = 1f, speed = 11f, size = 1.4f, gravity = 0.2f, cone = 88f, radius = 2.5f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            ParticleSystem.MainModule main = ring.main;
            main.startSize = new ParticleSystem.MinMaxCurve(1f, 2.2f);
            return SaveVfx(root, 1.8f);
        }

        static GameObject Bubbles(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Respingo", new Puff { count = 16, lifetime = 0.8f, speed = 5f, size = 0.6f, gravity = 1.4f, cone = 50f, radius = 1f, light = Swatch.Poison, dark = Swatch.Goo });
            ParticleSystem bubbles = AddPuff(root, "Bolhas", new Puff { count = 1, lifetime = 1.2f, speed = 1.2f, size = 0.6f, gravity = -0.12f, cone = 15f, radius = 4f, light = Swatch.Poison, dark = Swatch.Goo });
            ParticleSystem.MainModule main = bubbles.main;
            main.duration = 7.5f;
            main.maxParticles = 64;
            ParticleSystem.EmissionModule emission = bubbles.emission;
            emission.rateOverTime = 12f;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            ParticleSystem.ShapeModule shape = bubbles.shape;
            shape.radiusThickness = 1f;
            return SaveVfx(root, 9f);
        }

        static GameObject Splash(string name, Swatch light, Swatch dark)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Respingo", new Puff { count = 30, lifetime = 0.7f, speed = 10f, size = 0.7f, gravity = 1.6f, cone = 55f, radius = 0.6f, light = light, dark = dark });
            AddPuff(root, "Areia", new Puff { count = 18, lifetime = 0.9f, speed = 6f, size = 1f, gravity = 0.8f, cone = 75f, radius = 1f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            return SaveVfx(root, 1.1f);
        }

        static GameObject Flare(string name, Swatch light, Swatch dark)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Faiscas", new Puff { count = 50, lifetime = 1.1f, speed = 12f, size = 0.7f, gravity = 0.3f, cone = 80f, radius = 1f, light = light, dark = dark });
            ParticleSystem ring = AddPuff(root, "Onda", new Puff { count = 40, lifetime = 0.9f, speed = 14f, size = 1.2f, gravity = 0f, cone = 89f, radius = 2f, light = dark, dark = Swatch.White });
            ParticleSystem.MainModule main = ring.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
            return SaveVfx(root, 1.4f);
        }

        static GameObject Blast(string name, Swatch light, Swatch dark, Swatch bits)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Nuvem", new Puff { count = 70, lifetime = 1.8f, speed = 11f, size = 2.2f, gravity = 0.4f, cone = 80f, radius = 2f, light = light, dark = dark });
            AddPuff(root, "Pedacos", new Puff { count = 30, lifetime = 1.6f, speed = 15f, size = 0.8f, gravity = 2f, cone = 60f, radius = 1.5f, light = bits, dark = dark });
            AddPuff(root, "Poeira", new Puff { count = 40, lifetime = 2.2f, speed = 6f, size = 2.6f, gravity = -0.1f, cone = 88f, radius = 3f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            return SaveVfx(root, 2.4f);
        }

        static GameObject Spit(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem spray = AddPuff(root, "Jato", new Puff { count = 45, lifetime = 0.8f, speed = 18f, size = 1.1f, gravity = 1.2f, cone = 20f, radius = 0.8f, light = Swatch.DesertSand, dark = Swatch.SandstoneDark });
            ParticleSystem.ShapeModule shape = spray.shape;
            shape.rotation = Vector3.zero;
            AddPuff(root, "Nuvem", new Puff { count = 14, lifetime = 1f, speed = 3f, size = 1.8f, gravity = 0f, cone = 60f, radius = 0.8f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            return SaveVfx(root, 1.1f);
        }

        static GameObject Steam(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Vapor", new Puff { count = 30, lifetime = 1.5f, speed = 5f, size = 1.8f, gravity = -0.3f, cone = 35f, radius = 0.8f, light = Swatch.White, dark = Swatch.Smoke });
            AddPuff(root, "Faiscas", new Puff { count = 12, lifetime = 0.6f, speed = 8f, size = 0.3f, gravity = 1f, cone = 60f, radius = 0.4f, light = Swatch.Flash, dark = Swatch.Fire });
            return SaveVfx(root, 1.7f);
        }

        static GameObject Explosion(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Fogo", new Puff { count = 36, lifetime = 0.7f, speed = 9f, size = 1.6f, gravity = -0.2f, cone = 85f, radius = 0.8f, light = Swatch.Flash, dark = Swatch.Fire });
            AddPuff(root, "Fumaca", new Puff { count = 24, lifetime = 1.4f, speed = 4f, size = 2.2f, gravity = -0.3f, cone = 70f, radius = 1f, light = Swatch.Smoke, dark = Swatch.Black });
            AddPuff(root, "Estilhacos", new Puff { count = 14, lifetime = 0.9f, speed = 13f, size = 0.35f, gravity = 2f, cone = 60f, radius = 0.5f, light = Swatch.MetalDark, dark = Swatch.Ember });
            return SaveVfx(root, 1.5f);
        }

        static GameObject Dust(string name, int count)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem ring = AddPuff(root, "Poeira", new Puff { count = count, lifetime = 1f, speed = 6f, size = 1.5f, gravity = 0.1f, cone = 88f, radius = 1.4f, light = Swatch.DesertSand, dark = Swatch.Smoke });
            ParticleSystem.MainModule main = ring.main;
            main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
            AddPuff(root, "Pedras", new Puff { count = Mathf.Max(4, count / 4), lifetime = 0.8f, speed = 7f, size = 0.4f, gravity = 2f, cone = 50f, radius = 1f, light = Swatch.Sandstone, dark = Swatch.SandstoneDark });
            return SaveVfx(root, 1.2f);
        }

        static GameObject Teleport(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Nevoa", new Puff { count = 40, lifetime = 1f, speed = 5f, size = 1.8f, gravity = -0.3f, cone = 85f, radius = 1.5f, light = Swatch.LichPurple, dark = Swatch.Black });
            AddPuff(root, "Faiscas", new Puff { count = 30, lifetime = 0.8f, speed = 9f, size = 0.4f, gravity = -0.5f, cone = 70f, radius = 1f, light = Swatch.LichGlow, dark = Swatch.Magic });
            AddPuff(root, "Ouro", new Puff { count = 10, lifetime = 1f, speed = 6f, size = 0.3f, gravity = 0.8f, cone = 60f, radius = 0.6f, light = Swatch.Gold, dark = Swatch.Coin });
            return SaveVfx(root, 1.2f);
        }

        static GameObject Rise(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            AddPuff(root, "Areia", new Puff { count = 30, lifetime = 1.1f, speed = 6f, size = 1.2f, gravity = 0.8f, cone = 40f, radius = 1f, light = Swatch.DesertSand, dark = Swatch.DesertSandDark });
            AddPuff(root, "Maldicao", new Puff { count = 20, lifetime = 1.2f, speed = 4f, size = 0.6f, gravity = -0.4f, cone = 30f, radius = 0.8f, light = Swatch.LichGlow, dark = Swatch.LichPurple });
            return SaveVfx(root, 1.4f);
        }

        static GameObject Glint(string name)
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem star = AddPuff(root, "Brilho", new Puff { count = 1, lifetime = 0.45f, speed = 0f, size = 0.6f, gravity = 0f, cone = 0f, radius = 0.01f, light = Swatch.Flash, dark = Swatch.Red });
            ParticleSystem.MainModule main = star.main;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            return SaveVfx(root, 0.5f);
        }

        static ParticleSystem AddPuff(GameObject parent, string name, Puff puff)
        {
            GameObject node = BuildKit.NewObject(name, parent.transform, parent.layer);
            ParticleSystem system = BuildKit.AddBurstParticles(node, particle, Mathf.Max(1, puff.count), puff.lifetime, puff.speed, puff.size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(puff.light), (Color)Palette.ColorOf(puff.dark));
            main.gravityModifier = puff.gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = puff.cone;
            shape.radius = Mathf.Max(0.01f, puff.radius);
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.6f, 0.8f), new Keyframe(1f, 0f)));
            return system;
        }

        static ParticleSystem AddLoop(GameObject parent, string name, Puff puff, float rate)
        {
            ParticleSystem system = AddPuff(parent, name, puff);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.maxParticles = Mathf.Max(64, Mathf.CeilToInt(rate * puff.lifetime * 2f));
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            return system;
        }

        static GameObject SaveVfx(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return BuildKit.SavePrefab(root, vfxFolder + "/" + root.name + ".prefab");
        }

        static GameObject SaveLocal(GameObject root) => BuildKit.SavePrefab(root, vfxFolder + "/" + root.name + ".prefab");

        static GameObject NewRoot(string name)
        {
            GameObject root = BuildKit.NewObject(name, null, Layers.boss);
            root.AddComponent<NetworkObject>();
            return root;
        }

        static void AddSync(GameObject root, bool rotation)
        {
            NetworkTransform sync = root.AddComponent<NetworkTransform>();
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Server;
            sync.SyncPositionX = true;
            sync.SyncPositionY = true;
            sync.SyncPositionZ = true;
            sync.SyncRotAngleX = false;
            sync.SyncRotAngleY = rotation;
            sync.SyncRotAngleZ = false;
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.InLocalSpace = false;
            sync.Interpolate = true;
            sync.UseHalfFloatPrecision = false;
            sync.UseUnreliableDeltas = false;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.5f;
        }

        static Transform Skeleton(GameObject root, BossBase boss)
        {
            GameObject rig = BuildKit.NewObject("Rig", root.transform, Layers.boss);
            Rigidbody body = rig.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            GameObject visual = BuildKit.NewObject("Visual", rig.transform, Layers.boss);
            boss.rig = rig.transform;
            boss.visual = visual.transform;
            return visual.transform;
        }

        static GameObject Piece(string name, Transform parent, Vector3 localPosition, Mesh mesh, Material material)
        {
            GameObject go = BuildKit.NewObject(name, parent, parent != null ? parent.gameObject.layer : Layers.boss);
            go.transform.localPosition = localPosition;
            if (mesh != null) BuildKit.AddMesh(go, mesh, material, material == lit);
            return go;
        }

        static void AddBox(GameObject target, Vector3 center, Vector3 size)
        {
            BoxCollider box = target.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void AddCapsule(GameObject target, Vector3 center, float radius, float height, int direction)
        {
            CapsuleCollider capsule = target.AddComponent<CapsuleCollider>();
            capsule.center = center;
            capsule.radius = radius;
            capsule.height = Mathf.Max(height, radius * 2f);
            capsule.direction = direction;
        }

        static void AddSphere(GameObject target, Vector3 center, float radius)
        {
            SphereCollider sphere = target.AddComponent<SphereCollider>();
            sphere.center = center;
            sphere.radius = radius;
        }

        static Mesh Save(MeshKit kit, string name) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static void Rod(MeshKit kit, Vector3 from, Vector3 to, Vector2 radii, int sides, Swatch swatch)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.0001f) return;
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(from, Quaternion.FromToRotation(Vector3.up, delta / length), Vector3.one);
            kit.Prism(Vector3.zero, radii.x, radii.y, length, sides, swatch);
            kit.matrix = previous;
        }

        static void Cone(MeshKit kit, Vector3 basePosition, Vector3 direction, float radius, float length, Swatch swatch)
        {
            Rod(kit, basePosition, basePosition + direction.normalized * length, new Vector2(radius, 0f), 6, swatch);
        }

        static void Limb(MeshKit kit, Vector3 from, Vector3 to, float thickness, Swatch swatch)
        {
            Vector3 delta = to - from;
            if (delta.sqrMagnitude < 0.000001f) return;
            kit.Box((from + to) * 0.5f, Quaternion.FromToRotation(Vector3.up, delta), new Vector3(thickness, delta.magnitude, thickness), swatch);
        }

        static ItemDefinition FindItem(string id)
        {
            if (!AssetDatabase.IsValidFolder(AssetPaths.itemsFolder)) return null;
            foreach (string guid in AssetDatabase.FindAssets("t:ItemDefinition", new[] { AssetPaths.itemsFolder }))
            {
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (item != null && item.id == id) return item;
            }
            Debug.LogWarning("[Builder] Item \"" + id + "\" não encontrado; a Torreta do Mecha usa disparo genérico.");
            return null;
        }
    }
}
