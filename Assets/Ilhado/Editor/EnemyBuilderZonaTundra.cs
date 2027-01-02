using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string beastMeshes = meshFolder + "/ZonaTundra";
        const string motionFolder = AssetPaths.data + "/Enemies/Motion";

        sealed class Beast
        {
            public Enemy enemy;
            public BeastBody body;
            public EnemyAnimator look;
            public Transform visual;
            public readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
            public readonly Dictionary<string, Vector3> pivots = new Dictionary<string, Vector3>();
            public readonly Dictionary<string, Renderer> skins = new Dictionary<string, Renderer>();
            public string[] order = new string[0];

            public Transform Bone(string name) => bones.TryGetValue(name, out Transform bone) ? bone : throw new System.ArgumentException("Osso ausente: " + name);

            public BeastBody.Sway Sway(string bone, float pitch, float yaw, float roll, float drift, float rate) => new BeastBody.Sway { bone = Bone(bone), gain = new Vector3(pitch, yaw, roll), drift = drift, rate = rate };

            public BeastBody.Gaze Gaze(string bone, float share) => new BeastBody.Gaze { bone = Bone(bone), share = share };

            public BeastBody.Droop Droop(string bone, int group, float x, float y, float z) => new BeastBody.Droop { bone = System.Array.IndexOf(order, bone), group = group, euler = new Vector3(x, y, z) };
        }

        static void BuildZonaTundra()
        {
            BuildKit.EnsureFolder(beastMeshes);
            BuildKit.EnsureFolder(motionFolder);
            foreach (System.Action build in new System.Action[] { BuildLoboMutante, BuildAlceMutante, BuildCorvosMutantes, BuildLiquidador, BuildUrsoMutante })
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

        static BeastMotion LoadMotion(string file, out string[] order, string source = "BICHOS")
        {
            string path = BlenderModel.folder + "/" + source + "/" + file + "_mov.bytes";
            var motion = ScriptableObject.CreateInstance<BeastMotion>();
            using (var reader = new BinaryReader(File.OpenRead(path)))
            {
                if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "ILHA" || reader.ReadInt32() != 1) throw new InvalidDataException("Movimento inválido: " + path);
                order = new string[reader.ReadInt32()];
                for (int i = 0; i < order.Length; i++) order[i] = MotionText(reader);
                motion.boneCount = order.Length;
                motion.clips = new BeastMotion.Clip[reader.ReadInt32()];
                for (int i = 0; i < motion.clips.Length; i++)
                {
                    var clip = new BeastMotion.Clip { name = MotionText(reader), seconds = reader.ReadSingle(), loop = reader.ReadInt32() != 0, stride = reader.ReadSingle(), frames = reader.ReadInt32() };
                    clip.moves = new Vector3[clip.frames];
                    clip.turns = new Quaternion[clip.frames * order.Length];
                    for (int frame = 0; frame < clip.frames; frame++)
                    {
                        clip.moves[frame] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                        for (int bone = 0; bone < order.Length; bone++) clip.turns[frame * order.Length + bone] = new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                    }
                    motion.clips[i] = clip;
                }
            }
            return BuildKit.SaveAsset(motion, motionFolder + "/" + (source == "BICHOS" ? file : source + "_" + file) + ".asset");
        }

        static string MotionText(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));

        static Beast AddBeast(Enemy enemy, string file, bool moves = true, string source = "BICHOS", string meshes = beastMeshes)
        {
            BlenderModel model = BlenderModel.Load(source + "/" + file);
            var beast = new Beast { enemy = enemy, look = enemy.GetComponent<EnemyAnimator>(), visual = BuildKit.NewObject("Visual", enemy.transform, Layers.enemy).transform };
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length > 0) continue;
                bool child = part.parent.Length > 0;
                GameObject bone = BuildKit.NewObject(part.name, child ? beast.Bone(part.parent) : beast.visual, Layers.enemy);
                bone.transform.localPosition = child ? part.pivot - beast.pivots[part.parent] : part.pivot;
                beast.bones[part.name] = bone.transform;
                beast.pivots[part.name] = part.pivot;
            }
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length == 0) continue;
                bool shine = part.name.StartsWith("Brilho");
                GameObject piece = BuildKit.NewObject(part.name, beast.visual, Layers.enemy);
                var skin = piece.AddComponent<SkinnedMeshRenderer>();
                skin.sharedMesh = SaveSkin(part, beast.pivots, meshes + "/" + file + "_" + part.name + ".asset");
                skin.sharedMaterial = shine ? glow : lit;
                skin.rootBone = beast.visual;
                skin.bones = System.Array.ConvertAll(part.bones, bone => beast.bones[bone]);
                skin.quality = SkinQuality.Bone4;
                skin.updateWhenOffscreen = false;
                skin.skinnedMotionVectors = false;
                skin.shadowCastingMode = shine ? ShadowCastingMode.Off : ShadowCastingMode.On;
                float reach = Mathf.Max(enemy.height, enemy.radius * 2f) * 1.4f;
                skin.localBounds = new Bounds(Vector3.up * enemy.height * 0.55f, new Vector3(reach * 1.5f, reach * 1.4f, reach * 2.4f));
                PaintSkin(skin, source, file, part.name);
                beast.skins[part.name] = skin;
            }
            beast.look.visual = beast.visual;
            beast.look.renderers = new[] { beast.skins["Corpo"] };
            beast.look.ownDeath = true;
            enemy.moveStyle = MoveStyle.Walk;
            if (!moves) return beast;
            beast.body = enemy.gameObject.AddComponent<BeastBody>();
            beast.body.motion = LoadMotion(file, out beast.order, source);
            beast.body.bones = System.Array.ConvertAll(beast.order, beast.Bone);
            beast.body.shown = beast.skins["Corpo"];
            return beast;
        }

        static void Steps(BeastBody body, SfxId sound, float volume, float pitch, float shake, float[] walk, float[] run)
        {
            body.stepSound = sound;
            body.stepVolume = volume;
            body.stepPitch = pitch;
            body.stepShake = shake;
            body.walkSteps = walk;
            body.runSteps = run;
        }

        static Light Halo(Transform parent, Vector3 position, float intensity, float range)
        {
            var light = BuildKit.NewObject("Halo", parent, Layers.enemy).AddComponent<Light>();
            light.transform.localPosition = position;
            light.type = LightType.Point;
            light.color = new Color(0.36f, 0.74f, 1f);
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }

        static void BuildLoboMutante()
        {
            Enemy enemy = NewEnemy("LoboMutante", 0.4f, 1.15f);
            Beast beast = AddBeast(enemy, "lobo_mutante");
            Body(enemy, "lobo_mutante", "Lobo de Duas Cabeças", 135f, 6.6f, 14f);
            Melee(enemy, 2.1f, 0.5f, 1.2f, 3f, 2f);
            Reward(enemy, 4, 9, "tundra", DropOf("carne_crua", 1, 2, 0.45f), DropOf("pano", 1, 2, 0.3f), DropOf("municao_9mm", 4, 10, 0.18f));
            enemy.aggroRange = 30f;
            enemy.leashRange = 60f;
            enemy.acceleration = 24f;
            enemy.turnSharpness = 9f;
            enemy.knockbackScale = 0.9f;
            enemy.jumpSpeed = 7f;
            enemy.corpseTime = 5f;
            enemy.headFraction = 0.86f;
            EnemyAnimator look = Look(enemy, 0f, 1f, 0f, 1f);
            Sounds(look, SfxId.TwinGrowl, 0.95f, 8f, SfxId.TwinBite, SfxId.TwinYelp);
            look.aggroSound = SfxId.TwinGrowl;
            GameObject death = Burst("LoboMutanteMorte", 0.7f, 16, 4f, 0.16f, Swatch.BarkGray, Swatch.AshBark, 1.6f, 66f, 0.3f);
            AddBits(death, Swatch.MangeSore, Swatch.MangeDeep, 10, 0.12f, 4.5f);
            Effects(enemy, HitVfx("LoboMutanteAcerto", Swatch.MangeSore, Swatch.MangeDeep), SaveVfx(death, 0.9f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.9f;
            body.runSpeed = 6.4f;
            body.slopeFollow = 0.85f;
            Steps(body, SfxId.StepPaw, 0.42f, 0.86f, 0f, new[] { 0f, 0.24f, 0.5f, 0.74f }, new[] { 0f, 0.1f, 0.44f, 0.55f });
            body.sways = new[] { beast.Sway("cauda1", -10f, 16f, 0f, 3f, 1.3f), beast.Sway("cauda2", -14f, 22f, 0f, 5f, 1.3f), beast.Sway("cauda3", -16f, 26f, 0f, 6f, 1.3f), beast.Sway("pescocoB", 12f, 10f, 10f, 2f, 0.9f), beast.Sway("cabecaB", 14f, 8f, 12f, 3f, 1.1f), beast.Sway("orelhaA", 16f, 8f, 8f, 4f, 2.3f), beast.Sway("orelhaB", 20f, 10f, 10f, 5f, 1.9f) };
            body.gazes = new[] { beast.Gaze("pescocoA", 0.35f), beast.Gaze("cabecaA", 0.4f), beast.Gaze("pescocoB", 0.25f), beast.Gaze("cabecaB", 0.35f) };
            body.droops = new[] { beast.Droop("pescocoA", 0, 62f, -10f, 0f), beast.Droop("cabecaA", 0, 34f, -8f, 24f), beast.Droop("mandibulaA", 0, 30f, 0f, 0f), beast.Droop("pescocoB", 1, 50f, 14f, 0f), beast.Droop("cabecaB", 1, 40f, 0f, 26f), beast.Droop("mandibulaB", 1, 30f, 0f, 0f) };
            body.flinch = new Vector3(5f, 9f, 5f);
            AddHitCapsule(enemy, new Vector3(0f, 0.84f, -0.06f), 0.26f, 1.2f, 2);
            AddHitBox(enemy, new Vector3(0f, 0.36f, 0.34f), new Vector3(0.46f, 0.72f, 0.24f));
            AddHitBox(enemy, new Vector3(0f, 0.36f, -0.48f), new Vector3(0.46f, 0.72f, 0.36f));
            AddHitBox(enemy, new Vector3(-0.22f, 1.12f, 0.82f), new Vector3(0.36f, 0.42f, 0.62f));
            AddHitBox(enemy, new Vector3(0.36f, 0.9f, 0.84f), new Vector3(0.38f, 0.4f, 0.6f));
            Behave<EnemyBehaviourTwinWolf>(enemy);
            SaveEnemy(enemy, "LoboMutante");
        }

        static void BuildAlceMutante()
        {
            Enemy enemy = NewEnemy("AlceMutante", 0.6f, 2.1f);
            Beast beast = AddBeast(enemy, "alce_mutante");
            Body(enemy, "alce_mutante", "Alce Radiante", 520f, 4.4f, 24f);
            Melee(enemy, 2.8f, 0.6f, 1.6f, 2f, 5f);
            Reward(enemy, 14, 28, "tundra", DropOf("carne_crua", 2, 4, 0.8f), DropOf("municao_556", 8, 18, 0.35f), DropOf("bandagem", 1, 2, 0.3f));
            enemy.aggroRange = 30f;
            enemy.leashRange = 60f;
            enemy.acceleration = 20f;
            enemy.turnSharpness = 5f;
            enemy.knockbackScale = 0.2f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 6f;
            enemy.headCenter = new Vector3(0f, 1.72f, 1.18f);
            enemy.headRadius = 0.3f;
            EnemyAnimator look = Look(enemy, 0f, 1.6f, 0f, 1.4f);
            Sounds(look, SfxId.ElkSnort, 0.95f, 9f, SfxId.ElkSnort, SfxId.ElkBellow);
            look.aggroSound = SfxId.ElkSnort;
            look.deathShake = 0.2f;
            GameObject death = Burst("AlceMutanteMorte", 0.8f, 22, 4.5f, 0.24f, Swatch.RootDark, Swatch.Soot, 1.5f, 70f, 0.5f);
            Motes(death.transform, "Brilhos", 20, 5f, 0.12f, 0.8f, 0.5f, false);
            Effects(enemy, HitVfx("AlceMutanteAcerto", Swatch.MangeSore, Swatch.MangeDeep), SaveVfx(death, 1f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.7f;
            body.runSpeed = 6.6f;
            body.slopeFollow = 0.7f;
            body.stiffness = 55f;
            Steps(body, SfxId.StepHard, 0.6f, 0.72f, 0f, new[] { 0f, 0.23f, 0.5f, 0.73f }, new[] { 0f, 0.12f, 0.45f, 0.58f });
            body.sways = new[] { beast.Sway("barbela", 22f, 0f, 20f, 3f, 1.4f), beast.Sway("fita", 26f, 0f, 24f, 5f, 1.7f), beast.Sway("orelhaE", 8f, 10f, 6f, 5f, 2.1f), beast.Sway("orelhaD", 8f, 10f, 6f, 5f, 2.6f), beast.Sway("perninha", 20f, 0f, 14f, 3f, 1.6f), beast.Sway("perninha2", 26f, 0f, 16f, 4f, 1.6f), beast.Sway("cauda1", 10f, 12f, 0f, 6f, 3.1f) };
            body.gazes = new[] { beast.Gaze("pescoco", 0.35f), beast.Gaze("cabeca", 0.35f) };
            body.gazeLimit = new Vector2(50f, 20f);
            body.flinch = new Vector3(3f, 5f, 3f);
            body.glows = new[] { beast.skins["BrilhoGalhada"] };
            AddHitCapsule(enemy, new Vector3(0f, 1.38f, -0.06f), 0.4f, 1.7f, 2);
            AddHitBox(enemy, new Vector3(0f, 0.56f, 0.42f), new Vector3(0.56f, 1.12f, 0.32f));
            AddHitBox(enemy, new Vector3(0f, 0.56f, -0.6f), new Vector3(0.56f, 1.12f, 0.44f));
            AddHitBox(enemy, new Vector3(0f, 1.62f, 0.76f), new Vector3(0.36f, 0.5f, 0.5f));
            var elk = Behave<EnemyBehaviourGlowElk>(enemy);
            GameObject crash = Burst("AlceMutanteBatida", 0.7f, 20, 6f, 0.16f, Swatch.Concrete, Swatch.ConcreteDark, 1.4f, 60f, 0.4f);
            Motes(crash.transform, "Brilhos", 34, 9f, 0.13f, 1f, 0.3f, true);
            AddBits(crash, Swatch.Bone, Swatch.DeadWood, 8, 0.12f, 6f);
            elk.crashVfx = SaveVfx(crash, 1f);
            elk.scrapeVfx = SaveVfx(Burst("AlceMutanteRaspa", 0.6f, 14, 4.2f, 0.16f, Swatch.Concrete, Swatch.StoneDust, 1.1f, 34f, 0.12f), 0.8f);
            elk.sparks = AntlerSparks(beast.Bone("cabeca"), new Vector3(0f, 0.5f, -0.05f));
            elk.halo = Halo(beast.Bone("cabeca"), new Vector3(0f, 0.62f, 0.1f), 1.5f, 7.5f);
            SaveEnemy(enemy, "AlceMutante");
        }

        static void BuildCorvosMutantes()
        {
            Enemy enemy = NewEnemy("CorvosMutantes", 0.4f, 0.9f);
            Beast beast = AddBeast(enemy, "corvos_mutantes", false);
            Body(enemy, "corvos_mutantes", "Corvos Mutantes", 108f, 4.6f, 5f);
            Melee(enemy, 1.4f, 0.4f, 1f, 0f, 0f);
            Reward(enemy, 8, 18, "tundra", DropOf("municao_9mm", 5, 14, 0.3f), DropOf("carne_crua", 1, 2, 0.35f));
            enemy.moveStyle = MoveStyle.Fly;
            enemy.aggroRange = 22f;
            enemy.leashRange = 48f;
            enemy.turnSharpness = 7f;
            enemy.knockbackScale = 0f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 5f;
            enemy.headFraction = 9f;
            EnemyAnimator look = Look(enemy, 0f, 1f, 0f, 0.8f);
            Sounds(look, SfxId.CrowCaw, 1f, 9f, SfxId.CrowCaw, SfxId.CrowFlurry);
            look.idleVoice = false;
            GameObject feathers = SaveVfx(Burst("CorvosMutantesPenas", 1.1f, 9, 2.2f, 0.11f, Swatch.Soot, Swatch.ClothBlack, 0.45f, 74f, 0.12f), 1.2f);
            Effects(enemy, feathers, feathers);
            Renderer shown = beast.skins["Corpo"];
            foreach (Renderer skin in beast.skins.Values) ((SkinnedMeshRenderer)skin).localBounds = new Bounds(Vector3.zero, Vector3.one * 9f);
            var flock = Behave<EnemyBehaviourCrowFlock>(enemy);
            flock.shown = shown;
            flock.featherVfx = feathers;
            GameObject holder = HitboxObject(enemy);
            var crows = new List<EnemyBehaviourCrowFlock.Crow>();
            for (int i = 0; beast.bones.ContainsKey("c" + i + "_corpo"); i++)
            {
                Transform Part(string name) => beast.Bone("c" + i + "_" + name);
                SphereCollider ball = holder.AddComponent<SphereCollider>();
                ball.radius = 0.24f;
                ball.center = new Vector3(Mathf.Sin(i * 0.7f), 0.2f, Mathf.Cos(i * 0.7f));
                crows.Add(new EnemyBehaviourCrowFlock.Crow { body = Part("corpo"), head = Part("cabeca"), beak = Part("bico"), feet = Part("pes"), folded = Part("dobra"), tail = Part("cauda"), wingL = Part("asaE"), tipL = Part("pontaE"), wingR = Part("asaD"), tipR = Part("pontaD"), hit = ball });
            }
            flock.crows = crows.ToArray();
            SaveEnemy(enemy, "CorvosMutantes");
        }

        static void BuildLiquidador()
        {
            Enemy enemy = NewEnemy("Liquidador", 0.42f, 1.95f);
            Beast beast = AddBeast(enemy, "liquidador");
            Body(enemy, "liquidador", "Liquidador", 220f, 1.75f, 16f);
            Melee(enemy, 1.9f, 0.6f, 1.6f, 1.5f, 5f);
            Reward(enemy, 8, 18, "tundra", DropOf("bandagem", 1, 2, 0.4f), DropOf("combustivel", 8, 24, 0.25f), DropOf("polvora", 2, 6, 0.3f));
            enemy.aggroRange = 25f;
            enemy.leashRange = 55f;
            enemy.acceleration = 9f;
            enemy.turnSharpness = 5f;
            enemy.knockbackScale = 0.35f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 5f;
            enemy.headCenter = new Vector3(0f, 1.68f, 0.12f);
            enemy.headRadius = 0.27f;
            EnemyAnimator look = Look(enemy, 0f, 0.8f, 0f, 1f);
            Sounds(look, SfxId.SuitBreath, 0.95f, 5f, SfxId.SuitBreath, SfxId.SuitBreath);
            Effects(enemy, HitVfx("LiquidadorAcerto", Swatch.StoneDust, Swatch.Gravel), SaveVfx(Burst("LiquidadorMorte", 0.6f, 14, 2.6f, 0.18f, Swatch.StoneDust, Swatch.Gravel, 0.8f, 70f, 0.3f), 0.8f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.3f;
            body.runSpeed = 4.5f;
            body.slopeFollow = 0.1f;
            body.stiffness = 60f;
            Steps(body, SfxId.StepHeavy, 0.4f, 1.15f, 0f, new[] { 0f, 0.5f }, new[] { 0f, 0.5f });
            body.sways = new[] { beast.Sway("avental", 26f, 0f, 14f, 2f, 1.3f), beast.Sway("abaE", 16f, 0f, 18f, 2f, 1.5f), beast.Sway("abaD", 16f, 0f, 18f, 2f, 1.7f), beast.Sway("tanque", 5f, 4f, 5f, 0.5f, 1.1f) };
            body.gazes = new[] { beast.Gaze("peito", 0.2f), beast.Gaze("cabeca", 0.5f) };
            body.flinch = new Vector3(-8f, 10f, 5f);
            body.glows = new[] { beast.skins["BrilhoTanque"] };
            AddHitCapsule(enemy, new Vector3(0f, 0.79f, 0.03f), 0.3f, 1.41f, 1);
            AddHitBox(enemy, new Vector3(0f, 1.34f, -0.42f), new Vector3(0.46f, 0.8f, 0.42f));
            var suit = Behave<EnemyBehaviourLiquidator>(enemy);
            suit.tank = beast.Bone("tanque");
            Vector3 lance = new Vector3(0f, -0.45f, 1f).normalized;
            suit.spray = LiquidJet(beast.Bone("lanca"), lance * 0.76f, lance);
            suit.drip = Motes(suit.tank, "Pinga", 0, 0.2f, 0.07f, 1.1f, 0.02f, false);
            suit.drip.gameObject.layer = Layers.enemy;
            suit.drip.transform.localPosition = new Vector3(0.16f, -0.36f, -0.2f);
            ParticleSystem.MainModule drops = suit.drip.main;
            drops.loop = true;
            drops.playOnAwake = true;
            drops.maxParticles = 12;
            ParticleSystem.EmissionModule leak = suit.drip.emission;
            leak.rateOverTime = 6f;
            suit.steam = SteamJet(suit.tank, new Vector3(0.18f, 0.06f, -0.2f), new Vector3(0.6f, 0.25f, -0.8f));
            GameObject rupture = BuildKit.NewObject("LiquidadorFuro");
            Motes(rupture.transform, "Respingos", 26, 7f, 0.1f, 1.2f, 0.08f, true);
            Haze(rupture.transform, "Vapor", 10, 3f, new Vector2(0.2f, 0.4f), steamTone, 0.8f, 0.1f);
            suit.ruptureVfx = SaveVfx(rupture, 1.2f);
            GameObject blast = Burst("LiquidadorEstouro", 0.9f, 14, 11f, 0.2f, Swatch.MechaYellow, Swatch.SteelGrayDark, 1.4f, 88f, 0.3f);
            AddBits(blast, Swatch.StoneDust, Swatch.LeadGray, 10, 0.18f, 8f);
            Motes(blast.transform, "Clarao", 3, 0.4f, 3.4f, 0f, 0.1f, false);
            Motes(blast.transform, "Respingos", 90, 13f, 0.17f, 1.5f, 0.25f, true);
            Haze(blast.transform, "Vapor", 18, 6f, new Vector2(0.8f, 1.5f), steamTone, 0.75f, 0.5f, 0.05f);
            Haze(blast.transform, "Nevoa", 12, 4.5f, new Vector2(0.7f, 1.2f), Color.Lerp(coolantPale, Color.white, 0.2f), 0.6f, 0.6f);
            DustRing(blast.transform, Color.Lerp(coolantPale, Color.white, 0.45f), 26, 9f);
            suit.burstVfx = SaveVfx(blast, 1.8f);
            SaveEnemy(enemy, "Liquidador");
        }

        static void BuildUrsoMutante()
        {
            Enemy enemy = NewEnemy("UrsoMutante", 0.8f, 2.4f);
            Beast beast = AddBeast(enemy, "urso_mutante");
            Body(enemy, "urso_mutante", "Urso do Reator", 1500f, 3f, 34f);
            Melee(enemy, 3.1f, 0.8f, 1.8f, 2f, 6f);
            Reward(enemy, 70, 130, "tundra", DropOf("celula_trilho", 2, 5, 0.35f), DropOf("combustivel", 30, 80, 0.35f), DropOf("foguete", 1, 3, 0.3f), DropOf("kit_medico", 1, 2, 0.7f), DropOf("carne_crua", 3, 5, 1f));
            enemy.aggroRange = 26f;
            enemy.acceleration = 14f;
            enemy.turnSharpness = 3.6f;
            enemy.knockbackScale = 0.05f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 9f;
            enemy.structureDamageMultiplier = 2.5f;
            enemy.headCenter = new Vector3(0f, 1.42f, 1.56f);
            enemy.headRadius = 0.42f;
            EnemyAnimator look = Look(enemy, 0f, 1.8f, 0f, 1.8f);
            Sounds(look, SfxId.BearHuff, 0.95f, 7f, SfxId.BearHuff, SfxId.BearRoar);
            look.aggroSound = SfxId.BearHuff;
            look.deathShake = 0.45f;
            GameObject death = Burst("UrsoMutanteMorte", 1f, 30, 5f, 0.34f, Swatch.FloorTile, Swatch.DeadWood, 1.1f, 76f, 0.8f);
            Motes(death.transform, "Brilhos", 40, 6f, 0.17f, 0.7f, 0.8f, false);
            Effects(enemy, HitVfx("UrsoMutanteAcerto", Swatch.MangeSore, Swatch.MangeDeep), SaveVfx(death, 1.2f));
            BeastBody body = beast.body;
            body.walkSpeed = 1.9f;
            body.runSpeed = 7.4f;
            body.slopeFollow = 0.6f;
            body.stiffness = 48f;
            body.variety = 0f;
            Steps(body, SfxId.BearStep, 0.8f, 1f, 0.12f, new[] { 0f, 0.22f, 0.5f, 0.72f }, new[] { 0f, 0.12f, 0.44f, 0.57f });
            body.sways = new[] { beast.Sway("orelhaE", 14f, 8f, 8f, 4f, 2.1f), beast.Sway("orelhaD", 14f, 8f, 8f, 4f, 2.7f), beast.Sway("hastes", 8f, 0f, 8f, 1f, 1.9f), beast.Sway("fornalhaE", 4f, 0f, 4f, 1.4f, 2.4f), beast.Sway("fornalhaD", 4f, 0f, 4f, 1.4f, 2.4f) };
            body.gazes = new[] { beast.Gaze("pescoco", 0.35f), beast.Gaze("cabeca", 0.35f) };
            body.gazeLimit = new Vector2(48f, 18f);
            body.flinch = new Vector3(2f, 3f, 2f);
            body.glows = new[] { beast.skins["BrilhoFornalha"], beast.skins["BrilhoColar"] };
            AddHitCapsule(enemy, new Vector3(0f, 1.36f, -0.1f), 0.68f, 2.4f, 2);
            AddHitBox(enemy, new Vector3(0f, 0.55f, 0.74f), new Vector3(1.4f, 1.1f, 0.5f));
            AddHitBox(enemy, new Vector3(0f, 0.55f, -0.64f), new Vector3(1.2f, 1.1f, 0.6f));
            AddHitCapsule(enemy, new Vector3(0f, 1.9f, 0.24f), 0.36f, 0.95f, 2);
            var bear = Behave<EnemyBehaviourReactorBear>(enemy);
            GameObject slam = Burst("UrsoMutantePancada", 0.9f, 40, 8f, 0.32f, Swatch.Concrete, Swatch.ConcreteDark, 1f, 84f, 1.2f);
            AddBits(slam, Swatch.StoneBlock, Swatch.StoneBlockDark, 20, 0.22f, 8f);
            Motes(slam.transform, "Brilhos", 26, 9f, 0.14f, 1.1f, 0.6f, true);
            DustRing(slam.transform, Palette.ColorOf(Swatch.Concrete), 46, 11.5f);
            bear.slamVfx = SaveVfx(slam, 1.5f);
            GameObject dust = Burst("UrsoMutantePo", 1.1f, 14, 1.2f, 0.26f, Swatch.StoneDust, Swatch.Concrete, 1.5f, 80f, 0.4f);
            AddBits(dust, Swatch.StoneBlock, Swatch.ConcreteDark, 7, 0.14f, 1.4f);
            bear.dustVfx = SaveVfx(dust, 1.3f);
            GameObject vent = BuildKit.NewObject("UrsoMutanteSopro");
            Haze(vent.transform, "Vapor", 22, 5f, new Vector2(0.5f, 1f), steamTone, 0.8f, 0.4f, 0.12f);
            Motes(vent.transform, "Brilhos", 36, 7f, 0.15f, 0.5f, 0.35f, true);
            bear.ventVfx = SaveVfx(vent, 1.8f);
            bear.smoke = SteamJet(beast.Bone("peito"), new Vector3(0f, 0.6f, -0.08f), Vector3.up);
            ParticleSystem.ShapeModule spread = bear.smoke.shape;
            spread.radius = 0.32f;
            spread.angle = 14f;
            bear.halo = Halo(beast.Bone("peito"), new Vector3(0f, 1.1f, -0.1f), 2f, 9f);
            SaveEnemy(enemy, "UrsoMutante");
        }
    }
}
