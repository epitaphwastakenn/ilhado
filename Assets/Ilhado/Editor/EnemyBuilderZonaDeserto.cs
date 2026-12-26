using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string alienMeshes = meshFolder + "/Instituto";

        static readonly Color alienMint = new Color(0.47f, 1f, 0.75f, 1f);
        static readonly Color alienPale = new Color(0.8f, 1f, 0.93f, 1f);
        static readonly Color alienRose = new Color(0.95f, 0.3f, 0.6f, 1f);

        static Material alienGlow;
        static GameObject alienHit;
        static GameObject alienFall;

        static void BuildInstituto()
        {
            BuildKit.EnsureFolder(alienMeshes);
            alienGlow = AlienGlow();
            alienHit = AlienHitVfx();
            alienFall = AlienSplash("InstitutoMorte", 16, 3.6f, 0.13f, 0.9f);
            foreach (System.Action build in new System.Action[] { BuildParasita, BuildCientista, BuildVidente, BuildCouracado })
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

        static Material AlienGlow()
        {
            var material = new Material(glow) { name = "InstitutoBrilho" };
            material.SetColor("_BaseColor", new Color(0.32f, 0.5f, 0.44f, 1f));
            material.SetColor("_EmissionColor", new Color(0.42f, 0.92f, 0.72f, 1f));
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/InstitutoBrilho.mat");
        }

        static Material AlienFx(string name) => BuildKit.Load<Material>(AssetPaths.materials + "/Fx/" + name + ".mat");

        static GameObject AlienHitVfx()
        {
            GameObject root = BuildKit.NewObject("InstitutoAcerto");
            ParticleSystem drops = BuildKit.AddBurstParticles(root, particle, 7, 0.32f, 2.6f, 0.06f);
            ConfigureBurst(drops, Swatch.AlienFlesh, Swatch.AlienFleshDark, 1.4f, 55f, 0.05f, false);
            ParticleSystem.ShapeModule shape = drops.shape;
            shape.rotation = Vector3.zero;
            drops.GetComponent<ParticleSystemRenderer>().maxParticleSize = 0.03f;
            AlienSparks(root.transform, 5, new Vector2(1.4f, 3.6f), new Vector2(0.02f, 0.045f), 0.35f, 0.05f);
            return SaveVfx(root, 0.6f);
        }

        static void AlienSparks(Transform parent, int count, Vector2 speed, Vector2 size, float life, float radius, float gravity = 0.8f)
        {
            FxParticles.Add(parent, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = AlienFx("FxSparkHot"), count = count, life = new Vector2(life * 0.5f, life), speed = speed, size = size, colorA = alienMint, colorB = alienPale, gravity = gravity, drag = 0.1f, dragSpeed = 1.5f, radius = radius, stretch = true, lengthScale = 2f, velocityScale = 0.04f, fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.8f), (1f, 0f)), maxSize = 0.08f });
        }

        static void AlienPuff(Transform parent, string name, Color tone, int count, Vector2 size, float life, float speed, float radius, float alpha)
        {
            FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = AlienFx("FxVapor"), count = count, life = new Vector2(life * 0.6f, life), speed = new Vector2(speed * 0.3f, speed), size = size, turn = new Vector2(0f, 360f), colorA = new Color(tone.r, tone.g, tone.b, alpha), colorB = new Color(tone.r * 0.8f, tone.g * 0.8f, tone.b * 0.9f, alpha * 0.7f), drag = 0.14f, dragSpeed = 0.3f, radius = radius, grow = FxParticles.Curve((0f, 0.35f), (0.3f, 0.9f), (1f, 1.2f)), fade = FxParticles.Alpha((0f, 0f), (0.12f, 1f), (0.5f, 0.6f), (1f, 0f)), maxSize = 0.8f });
        }

        static Light AlienLight(Transform parent, Vector3 position, float range, float intensity)
        {
            GameObject lamp = BuildKit.NewObject("Luz", parent);
            lamp.transform.localPosition = position;
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = alienMint;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            return light;
        }

        static void AlienFlash(Transform parent, float range, float peak, float seconds)
        {
            Light light = AlienLight(parent, Vector3.up * 0.2f, range, peak);
            var flash = light.gameObject.AddComponent<LightFlash>();
            flash.target = light;
            flash.lifetime = seconds;
            flash.peakIntensity = peak;
            flash.baseRange = range;
        }

        static GameObject AlienSplash(string name, int count, float speed, float size, float scale)
        {
            GameObject root = Burst(name, 0.7f, count, speed, size, Swatch.AlienFlesh, Swatch.AlienFleshDark, 1.8f, 66f, 0.16f * scale);
            AddBits(root, Swatch.AlienShell, Swatch.AlienShellLight, Mathf.Max(4, count / 3), size * 0.8f, speed * 1.1f);
            AlienSparks(root.transform, count, new Vector2(speed * 0.4f, speed * 1.2f), new Vector2(size * 0.25f, size * 0.55f), 0.7f, 0.15f * scale, 1.2f);
            AlienPuff(root.transform, "Nevoa", alienMint, 5, new Vector2(0.5f, 1f) * scale, 0.7f, 0.9f, 0.2f * scale, 0.22f);
            return SaveVfx(root, 0.9f);
        }

        static Dictionary<string, Transform> AddAlien(Enemy enemy, string file, string[] lower, Material shine = null, string folder = alienMeshes, Dictionary<string, Renderer> loose = null)
        {
            BlenderModel model = BlenderModel.Load("BICHOS/" + file);
            GameObject visual = BuildKit.NewObject("Visual", enemy.transform, Layers.enemy);
            var bones = new Dictionary<string, Transform>();
            var pivots = new Dictionary<string, Vector3>();
            var order = new List<Transform>();
            var low = new List<bool>();
            foreach (BlenderPart part in model.parts)
            {
                if (!part.name.StartsWith("osso;")) continue;
                string name = part.name.Substring(5);
                bool child = part.parent.StartsWith("osso;");
                string parent = child ? part.parent.Substring(5) : null;
                GameObject bone = BuildKit.NewObject(name, child ? bones[parent] : visual.transform, Layers.enemy);
                bone.transform.localPosition = part.pivot - (child ? pivots[parent] : Vector3.zero);
                bones[name] = bone.transform;
                pivots[name] = part.pivot;
                order.Add(bone.transform);
                low.Add(System.Array.Exists(lower, entry => name.StartsWith(entry)));
            }
            var body = enemy.gameObject.AddComponent<AlienBody>();
            body.motion = AssetDatabase.LoadAssetAtPath<TextAsset>(BlenderModel.folder + "/BICHOS/" + file + "_anima.bytes");
            if (body.motion == null) throw new FileNotFoundException("Animação ausente: " + file);
            body.bones = order.ToArray();
            body.lower = low.ToArray();
            body.hips = bones["quadril"];
            body.waist = bones["tronco"];
            var looks = new Dictionary<string, List<Renderer>>();
            var shines = new List<Renderer>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length == 0) continue;
                string[] fields = part.name.Split(';');
                bool bright = fields[0] == "brilho";
                bool single = !bright && fields[0] != "corpo";
                Mesh mesh = SaveSkin(part, pivots, folder + "/" + file + "_" + (single ? fields[0] + "_" : "") + fields[1] + (bright ? "_brilho" : "") + ".asset");
                GameObject piece = BuildKit.NewObject(part.name.Replace(';', ' '), visual.transform, Layers.enemy);
                var renderer = piece.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.sharedMaterial = bright || single ? shine != null ? shine : alienGlow : lit;
                renderer.rootBone = visual.transform;
                renderer.bones = System.Array.ConvertAll(part.bones, bone => bones[bone]);
                renderer.quality = SkinQuality.Bone4;
                renderer.shadowCastingMode = bright || single ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
                renderer.localBounds = new Bounds(Vector3.up * enemy.height * 0.5f, new Vector3(enemy.height * 2f + 1f, enemy.height * 2f, enemy.height * 2f + 1.2f));
                if (single)
                {
                    if (loose != null) loose[part.name] = renderer;
                    continue;
                }
                if (bright) shines.Add(renderer);
                if (!looks.TryGetValue(fields[1], out List<Renderer> worn)) looks[fields[1]] = worn = new List<Renderer>();
                worn.Add(renderer);
            }
            var dressed = new List<AlienBody.Look>();
            foreach (KeyValuePair<string, List<Renderer>> entry in looks) if (entry.Key != "todos") dressed.Add(new AlienBody.Look { name = entry.Key, renderers = entry.Value.ToArray() });
            for (int i = 1; i < dressed.Count; i++) foreach (Renderer part in dressed[i].renderers) part.gameObject.SetActive(false);
            body.looks = dressed.ToArray();
            body.shines = shines.ToArray();
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.visual = visual.transform;
            animator.renderers = visual.GetComponentsInChildren<Renderer>(true);
            animator.ownDeath = true;
            return bones;
        }

        static Transform[] BonesOf(Dictionary<string, Transform> bones, params string[] names) => System.Array.ConvertAll(names, name => bones[name]);

        static AlienBody.Chain ChainOf(Dictionary<string, Transform> bones, float stiffness, float damping, float weight, float swing, params string[] names) => new AlienBody.Chain { bones = BonesOf(bones, names), stiffness = stiffness, damping = damping, weight = weight, swing = swing };

        static EnemyAnimator AlienLook(Enemy enemy, SfxId voice, SfxId aggro, SfxId attack, SfxId death, float interval, float scale)
        {
            enemy.moveStyle = MoveStyle.Walk;
            EnemyAnimator animator = Look(enemy, 0f, 1f, 0f, scale);
            Sounds(animator, voice, 1f, interval, attack, death);
            animator.aggroSound = aggro;
            Effects(enemy, alienHit, alienFall);
            return animator;
        }

        static void BuildParasita()
        {
            Enemy enemy = NewEnemy("Parasita", 0.32f, 0.66f);
            Dictionary<string, Transform> bones = AddAlien(enemy, "parasita", new[] { "quadril", "coxa", "canela", "tarso", "pe" });
            Body(enemy, "parasita", "Parasita", 60f, 5.8f, 7f);
            Melee(enemy, 1.35f, 0.38f, 1.25f, 1.6f, 0.8f);
            Reward(enemy, 2, 6, "deserto", DropOf("municao_9mm", 4, 10, 0.16f), DropOf("bandagem", 1, 1, 0.1f));
            enemy.headCenter = new Vector3(0f, 0.52f, 0.44f);
            enemy.headRadius = 0.2f;
            enemy.headFraction = 0.95f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 30f;
            enemy.turnSharpness = 12f;
            enemy.knockbackScale = 1.35f;
            enemy.jumpSpeed = 7f;
            enemy.corpseTime = 2.6f;
            enemy.structureDamageMultiplier = 0.4f;
            AlienLook(enemy, SfxId.ParasiteIdle, SfxId.ParasiteCall, SfxId.EnemyAttack, SfxId.ParasiteDeath, 5f, 0.9f);
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.4f;
            body.runSpeed = 5.8f;
            body.slopeFollow = 0.8f;
            body.gazeBones = BonesOf(bones, "peito", "cabeca");
            body.flinchBones = BonesOf(bones, "tronco", "cabeca");
            body.chains = new[] { ChainOf(bones, 260f, 17f, 1.5f, 11f, "cauda1", "cauda2", "cauda3", "cauda4") };
            var parasite = Behave<EnemyBehaviourParasite>(enemy);
            parasite.swipeClip = "bicada";
            parasite.swipeContact = 0.62f;
            parasite.stepSound = SfxId.StepPaw;
            parasite.stepVolume = 0.36f;
            parasite.stepPitch = 1.2f;
            parasite.hurtSound = SfxId.ParasiteHurt;
            parasite.fallPitch = 1.25f;
            parasite.sac = bones["bolsa"];
            GameObject mouth = BuildKit.NewObject("Boca", bones["cabeca"], Layers.enemy);
            mouth.transform.localPosition = new Vector3(0f, -0.01f, 0.12f);
            parasite.mouth = mouth.transform;
            parasite.drainVfx = DrainVfx();
            parasite.tearVfx = AlienSplash("ParasitaArranca", 12, 3f, 0.09f, 0.6f);
            AddHitBox(enemy, new Vector3(0f, 0.44f, 0.05f), new Vector3(0.44f, 0.42f, 0.95f));
            SaveEnemy(enemy, "Parasita");
        }

        static void BuildCientista()
        {
            Enemy enemy = NewEnemy("Cientista", 0.38f, 1.84f);
            Dictionary<string, Transform> bones = AddAlien(enemy, "cientista", new[] { "quadril", "coxa", "canela", "pe", "pano" });
            Body(enemy, "cientista", "Cientista Hospedeiro", 150f, 2.35f, 15f);
            Melee(enemy, 1.75f, 0.55f, 1.5f, 1.8f, 2f);
            Reward(enemy, 5, 12, "deserto", DropOf("bandagem", 1, 2, 0.22f), DropOf("kit_medico", 1, 1, 0.07f), DropOf("municao_9mm", 5, 14, 0.18f));
            enemy.headCenter = new Vector3(0.25f, 1.73f, 0.3f);
            enemy.headRadius = 0.23f;
            enemy.headFraction = 0.95f;
            enemy.aggroRange = 25f;
            enemy.acceleration = 13f;
            enemy.turnSharpness = 6f;
            enemy.knockbackScale = 0.8f;
            enemy.jumpSpeed = 5f;
            enemy.dartCycle = 1.7f;
            enemy.corpseTime = 4f;
            AlienLook(enemy, SfxId.HostMoan, SfxId.HostAggro, SfxId.ZombieAttack, SfxId.HostDeath, 7f, 1f);
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.3f;
            body.runSpeed = 3.4f;
            body.gazeBones = BonesOf(bones, "haste2", "haste3", "flor");
            body.gazeYaw = 46f;
            body.gazePitch = 26f;
            body.flinchBones = BonesOf(bones, "tronco", "peito", "cabeca");
            body.chains = new[]
            {
                ChainOf(bones, 170f, 13f, 4f, 15f, "chicote1", "chicote2", "chicote3", "chicote4"),
                ChainOf(bones, 190f, 15f, 2.5f, 16f, "panoE"),
                ChainOf(bones, 190f, 15f, 2.5f, 16f, "panoD"),
                ChainOf(bones, 190f, 15f, 2.5f, 16f, "panoT")
            };
            var host = Behave<EnemyBehaviourHost>(enemy);
            host.swipeClip = "garra";
            host.swipeContact = 0.6f;
            host.stepSound = SfxId.StepHard;
            host.stepVolume = 0.34f;
            host.stepPitch = 0.86f;
            host.hurtSound = SfxId.HostHurt;
            host.fallSound = SfxId.ImpactFlesh;
            host.fallPitch = 0.72f;
            host.bloom = bones["flor"];
            host.bloomForward = new Vector3(0.02f, 0.08f, 0.14f);
            host.tip = bones["chicote4"];
            host.lashVfx = LashVfx();
            host.birthVfx = AlienSplash("CientistaParto", 26, 4.4f, 0.13f, 1f);
            AddHitCapsule(enemy, new Vector3(0f, 0.95f, 0.05f), 0.31f, 1.75f, 1);
            SaveEnemy(enemy, "Cientista");
        }

        static GameObject LashVfx()
        {
            GameObject root = BuildKit.NewObject("CientistaEstalo");
            AlienSparks(root.transform, 12, new Vector2(1.5f, 5f), new Vector2(0.025f, 0.06f), 0.3f, 0.06f, 0.4f);
            FxParticles.Add(root.transform, new FxSpec { name = "Estalo", kind = FxKind.Glow, material = AlienFx("FxFlash"), count = 1, life = new Vector2(0.09f, 0.12f), size = new Vector2(0.45f, 0.6f), turn = new Vector2(0f, 360f), colorA = alienMint, colorB = alienPale, fade = FxParticles.Alpha((0f, 1f), (1f, 0f)), maxSize = 0.3f });
            return SaveVfx(root, 0.5f);
        }

        static void AlienRing(Transform parent, string name, bool flat, float from, float to, float life, float alpha, float delay = 0f)
        {
            FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = AlienFx("FxAnel"), count = 1, delay = delay, life = new Vector2(life, life), size = new Vector2(to, to), turn = new Vector2(0f, 360f), colorA = new Color(alienMint.r, alienMint.g, alienMint.b, alpha), colorB = new Color(alienPale.r, alienPale.g, alienPale.b, alpha), radius = 0.001f, flat = flat, grow = FxParticles.Curve((0f, from / to), (0.35f, 0.75f), (1f, 1f)), fade = FxParticles.Alpha((0f, 0f), (0.08f, 1f), (0.55f, 0.7f), (1f, 0f)), maxSize = 2f });
        }

        static void AlienGlare(Transform parent, float size, float life, float alpha)
        {
            FxParticles.Add(parent, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = AlienFx("FxFlash"), count = 1, life = new Vector2(life, life), size = new Vector2(size, size), turn = new Vector2(0f, 360f), colorA = new Color(alienMint.r, alienMint.g, alienMint.b, alpha), colorB = new Color(alienPale.r, alienPale.g, alienPale.b, alpha), radius = 0.001f, fade = FxParticles.Alpha((0f, 1f), (0.3f, 0.7f), (1f, 0f)), maxSize = 1f });
        }

        static void AlienInflow(Transform parent, int count, float rate, float radius, float life, Vector2 size)
        {
            FxParticles.Add(parent, new FxSpec { name = "Atrai", kind = FxKind.Glow, material = AlienFx("FxSparkHot"), count = count, rate = rate, duration = 0.9f, world = false, life = new Vector2(life * 0.7f, life), speed = new Vector2(-radius / life, -radius / life), size = size, colorA = alienMint, colorB = alienPale, radius = radius, thickness = 0.1f, stretch = true, lengthScale = 2.4f, velocityScale = 0.05f, fade = FxParticles.Alpha((0f, 0f), (0.35f, 0.9f), (0.9f, 1f), (1f, 0f)), maxSize = 0.1f });
        }

        static void BuildVidente()
        {
            Enemy enemy = NewEnemy("Vidente", 0.36f, 2.05f);
            Dictionary<string, Transform> bones = AddAlien(enemy, "vidente", new[] { "quadril", "coxa", "canela", "tarso", "pe", "manto" });
            Body(enemy, "vidente", "Vidente", 230f, 2.7f, 14f);
            Melee(enemy, 1.2f, 0.5f, 3f, 0f, 2f);
            Reward(enemy, 14, 30, "deserto", DropOf("kit_medico", 1, 1, 0.25f), DropOf("municao_556", 10, 24, 0.35f), DropOf("celula_trilho", 1, 2, 0.12f));
            enemy.headCenter = new Vector3(0f, 2.17f, 0.12f);
            enemy.headRadius = 0.24f;
            enemy.headFraction = 0.97f;
            enemy.aggroRange = 30f;
            enemy.acceleration = 16f;
            enemy.turnSharpness = 8f;
            enemy.knockbackScale = 0.35f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 5f;
            EnemyAnimator animator = AlienLook(enemy, SfxId.SeerVoice, SfxId.SeerVoice, SfxId.EnemyAttack, SfxId.SeerDeath, 8f, 1.1f);
            animator.deathShake = 0.12f;
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.7f;
            body.runSpeed = 2.7f;
            body.gazeBones = BonesOf(bones, "pescoco", "nuca", "cabeca");
            body.gazeYaw = 62f;
            body.gazePitch = 30f;
            body.flinch = 9f;
            body.flinchBones = BonesOf(bones, "tronco", "pescoco", "cabeca");
            body.foldHeight = 2.55f;
            body.folds = new[]
            {
                new AlienBody.Fold { bone = bones["quadril"], turn = new Vector3(17f, 0f, 0f) },
                new AlienBody.Fold { bone = bones["coxaE"], turn = new Vector3(-17f, 0f, 0f) },
                new AlienBody.Fold { bone = bones["coxaD"], turn = new Vector3(-17f, 0f, 0f) },
                new AlienBody.Fold { bone = bones["tronco"], turn = new Vector3(16f, 0f, 0f) },
                new AlienBody.Fold { bone = bones["peito"], turn = new Vector3(14f, 0f, 0f) },
                new AlienBody.Fold { bone = bones["pescoco"], turn = new Vector3(24f, 0f, 0f) },
                new AlienBody.Fold { bone = bones["nuca"], turn = new Vector3(12f, 0f, 0f) },
                new AlienBody.Fold { bone = bones["cabeca"], turn = new Vector3(-66f, 0f, 0f) }
            };
            body.chains = new[]
            {
                ChainOf(bones, 130f, 11f, 3f, 20f, "manto1", "manto1b"),
                ChainOf(bones, 120f, 11f, 3f, 20f, "manto2", "manto2b"),
                ChainOf(bones, 130f, 11f, 3f, 20f, "manto3", "manto3b"),
                ChainOf(bones, 140f, 12f, 3f, 20f, "fitaE"),
                ChainOf(bones, 140f, 12f, 3f, 20f, "fitaD")
            };
            var seer = Behave<EnemyBehaviourSeer>(enemy);
            seer.stepSound = SfxId.StepPaw;
            seer.stepVolume = 0.42f;
            seer.stepPitch = 0.7f;
            seer.hurtSound = SfxId.SeerHurt;
            seer.fallPitch = 0.8f;
            seer.orb = bones["olho"];
            seer.lamp = AlienLight(bones["cabeca"], new Vector3(0f, 0.55f, 0.75f), 6f, 1.3f);
            seer.tone = alienMint;
            seer.boltPrefab = BoltPrefab();
            GameObject cast = BuildKit.NewObject("VidenteDispara");
            AlienGlare(cast.transform, 1.5f, 0.16f, 0.9f);
            AlienRing(cast.transform, "Anel", false, 0.2f, 1.7f, 0.3f, 0.7f);
            AlienSparks(cast.transform, 16, new Vector2(2f, 7f), new Vector2(0.03f, 0.07f), 0.35f, 0.1f, 0.2f);
            AlienFlash(cast.transform, 8f, 4f, 0.2f);
            seer.castVfx = SaveVfx(cast, 0.6f);
            GameObject blink = BuildKit.NewObject("VidenteSome");
            AlienRing(blink.transform, "Anel", false, 0.3f, 2.6f, 0.42f, 0.8f);
            AlienRing(blink.transform, "Anel2", false, 0.2f, 1.7f, 0.5f, 0.55f, 0.1f);
            AlienInflow(blink.transform, 26, 0f, 1.5f, 0.34f, new Vector2(0.03f, 0.07f));
            AlienPuff(blink.transform, "Nevoa", new Color(0.5f, 0.3f, 0.8f), 8, new Vector2(0.8f, 1.6f), 0.7f, 0.8f, 0.3f, 0.3f);
            AlienFlash(blink.transform, 7f, 2.5f, 0.45f);
            seer.blinkVfx = SaveVfx(blink, 0.9f);
            GameObject pulse = BuildKit.NewObject("VidentePulso");
            AlienRing(pulse.transform, "Onda", true, 0.6f, 7f, 0.42f, 0.95f);
            AlienRing(pulse.transform, "Onda2", true, 0.4f, 5f, 0.5f, 0.6f, 0.07f);
            AlienGlare(pulse.transform, 2.2f, 0.18f, 0.8f);
            AlienSparks(pulse.transform, 34, new Vector2(5f, 11f), new Vector2(0.04f, 0.08f), 0.4f, 0.4f, 0.4f);
            AlienFlash(pulse.transform, 9f, 5f, 0.28f);
            seer.pulseVfx = SaveVfx(pulse, 0.8f);
            GameObject shatter = BuildKit.NewObject("VidenteRacha");
            AlienGlare(shatter.transform, 1.8f, 0.2f, 1f);
            AlienRing(shatter.transform, "Anel", false, 0.2f, 2.2f, 0.32f, 0.7f);
            AlienSparks(shatter.transform, 42, new Vector2(2f, 8f), new Vector2(0.03f, 0.08f), 0.9f, 0.12f, 1.4f);
            AddBits(shatter, Swatch.LichGlow, Swatch.AlienPale, 14, 0.09f, 5f);
            AlienFlash(shatter.transform, 9f, 5f, 0.3f);
            seer.shatterVfx = SaveVfx(shatter, 1.1f);
            GameObject charge = BuildKit.NewObject("VidenteCarrega");
            AlienInflow(charge.transform, 0, 46f, 1.1f, 0.42f, new Vector2(0.02f, 0.05f));
            seer.chargeVfx = SaveVfx(charge, 1.4f);
            AddHitCapsule(enemy, new Vector3(0f, 1.02f, 0f), 0.28f, 2f, 1);
            SaveEnemy(enemy, "Vidente");
        }

        static void BuildCouracado()
        {
            Enemy enemy = NewEnemy("Couracado", 0.75f, 2.05f);
            Dictionary<string, Transform> bones = AddAlien(enemy, "couracado", new[] { "quadril", "coxa", "canela", "tarso", "pe" });
            Body(enemy, "couracado", "Couraçado", 950f, 1.75f, 28f);
            Melee(enemy, 2.6f, 0.6f, 3f, 0f, 5f);
            Reward(enemy, 60, 120, "deserto", DropOf("celula_trilho", 2, 5, 0.35f), DropOf("municao_762", 14, 30, 0.45f), DropOf("foguete", 1, 3, 0.3f), DropOf("kit_medico", 1, 2, 0.7f));
            enemy.headCenter = new Vector3(0f, 1.38f, -0.6f);
            enemy.headRadius = 0.44f;
            enemy.headFraction = 0.99f;
            enemy.aggroRange = 26f;
            enemy.acceleration = 11f;
            enemy.turnSharpness = 1.9f;
            enemy.knockbackScale = 0.03f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 8f;
            EnemyAnimator animator = AlienLook(enemy, SfxId.BulwarkVoice, SfxId.BulwarkRoar, SfxId.EnemyAttack, SfxId.BulwarkDeath, 9f, 1.6f);
            animator.deathShake = 0.3f;
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.75f;
            body.runSpeed = 1.75f;
            body.runClip = "";
            body.flinch = 3f;
            body.flinchBones = BonesOf(bones, "peito");
            var bulwark = Behave<EnemyBehaviourBulwark>(enemy);
            bulwark.hurtSound = SfxId.BulwarkHurt;
            bulwark.sacs = BonesOf(bones, "sacoA", "sacoE", "sacoD");
            bulwark.tone = alienMint;
            GameObject clang = BuildKit.NewObject("CouracadoRicochete");
            AlienGlare(clang.transform, 0.35f, 0.07f, 0.8f);
            AlienSparks(clang.transform, 9, new Vector2(2f, 6f), new Vector2(0.015f, 0.04f), 0.28f, 0.02f, 1f);
            clang.transform.GetChild(1).localRotation = Quaternion.identity;
            AddBits(clang, Swatch.AlienShell, Swatch.AlienShellLight, 3, 0.05f, 3f);
            bulwark.clangVfx = SaveVfx(clang, 0.5f);
            GameObject slam = Burst("CouracadoPancada", 0.9f, 30, 6.5f, 0.3f, Swatch.StoneDust, Swatch.Concrete, 0.8f, 84f, 1f);
            AddBits(slam, Swatch.Concrete, Swatch.ConcreteDark, 16, 0.18f, 6.5f);
            AlienRing(slam.transform, "Onda", true, 0.8f, 6f, 0.36f, 0.85f);
            AlienSparks(slam.transform, 22, new Vector2(3f, 8f), new Vector2(0.03f, 0.07f), 0.5f, 0.6f, 1.2f);
            AlienFlash(slam.transform, 9f, 3.5f, 0.25f);
            bulwark.slamVfx = SaveVfx(slam, 1.1f);
            GameObject crash = Burst("CouracadoParede", 0.9f, 22, 5f, 0.3f, Swatch.StoneDust, Swatch.Concrete, 0.9f, 60f, 0.6f);
            AddBits(crash, Swatch.Concrete, Swatch.AlienShellLight, 14, 0.16f, 5f);
            bulwark.crashVfx = SaveVfx(crash, 1.1f);
            GameObject sac = Burst("CouracadoBolsa", 0.9f, 34, 6.5f, 0.24f, Swatch.LichGlow, Swatch.AlienPale, 1.7f, 48f, 0.16f);
            AddBits(sac, Swatch.AlienFlesh, Swatch.AlienFleshDark, 18, 0.17f, 5.5f);
            AlienSparks(sac.transform, 30, new Vector2(2f, 8f), new Vector2(0.03f, 0.09f), 0.9f, 0.15f, 1.3f);
            AlienPuff(sac.transform, "Nevoa", alienMint, 8, new Vector2(0.9f, 1.8f), 1f, 1.2f, 0.25f, 0.28f);
            AlienFlash(sac.transform, 9f, 4.5f, 0.4f);
            bulwark.burstVfx = SaveVfx(sac, 1.2f);
            AddHitBox(enemy, new Vector3(0f, 1.05f, 0.62f), new Vector3(1.55f, 1.65f, 0.6f));
            AddHitCapsule(enemy, new Vector3(0f, 1.12f, -0.16f), 0.5f, 1.75f, 1);
            SaveEnemy(enemy, "Couracado");
        }

        static GameObject BoltPrefab()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, Vector3.one * 0.13f, 2, 0f, 71, Swatch.LichGlow);
            for (int i = 0; i < 3; i++)
            {
                float angle = (90f + i * 120f) * Mathf.Deg2Rad;
                var way = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                Cone(kit, way * 0.12f, way, 0.035f, 0.2f, Swatch.LichGlow);
            }
            GameObject root = BuildKit.NewObject("VidenteEsfera");
            GameObject ball = BuildKit.NewObject("Bola", root.transform);
            BuildKit.AddMesh(ball, SaveMesh(kit, "VidenteEsfera"), alienGlow, false);
            FxParticles.Add(root.transform, new FxSpec { name = "Halo", kind = FxKind.Glow, material = AlienFx("FxVapor"), loop = true, play = true, world = false, rate = 22f, life = new Vector2(0.12f, 0.2f), size = new Vector2(0.75f, 1.1f), turn = new Vector2(0f, 360f), colorA = new Color(alienMint.r, alienMint.g, alienMint.b, 0.4f), colorB = new Color(alienPale.r, alienPale.g, alienPale.b, 0.3f), radius = 0.02f, fade = FxParticles.Alpha((0f, 0f), (0.3f, 1f), (1f, 0f)), maxSize = 0.5f });
            FxParticles.Add(root.transform, new FxSpec { name = "Rastro", kind = FxKind.Glow, material = AlienFx("FxSparkHot"), loop = true, play = true, ratePerMeter = 9f, limit = 160, life = new Vector2(0.2f, 0.5f), speed = new Vector2(0.1f, 0.7f), size = new Vector2(0.04f, 0.12f), colorA = alienMint, colorB = alienPale, radius = 0.08f, fade = FxParticles.Alpha((0f, 1f), (0.4f, 0.7f), (1f, 0f)), maxSize = 0.12f });
            AlienLight(root.transform, Vector3.zero, 6f, 2.2f);
            GameObject splat = BuildKit.NewObject("VidenteEstoura");
            AlienGlare(splat.transform, 2f, 0.18f, 0.9f);
            AlienRing(splat.transform, "Onda", true, 0.4f, 3.4f, 0.34f, 0.9f);
            AlienSparks(splat.transform, 26, new Vector2(3f, 8f), new Vector2(0.03f, 0.08f), 0.5f, 0.2f, 1f);
            AlienPuff(splat.transform, "Nevoa", alienMint, 5, new Vector2(0.7f, 1.3f), 0.5f, 1.2f, 0.3f, 0.22f);
            AlienFlash(splat.transform, 8f, 4f, 0.3f);
            EnemyLobVisual visual = root.AddComponent<EnemyLobVisual>();
            visual.ball = ball.transform;
            visual.splatPrefab = SaveVfx(splat, 0.8f);
            visual.splatSound = SfxId.SeerBurst;
            visual.splatPitch = 1.05f;
            BuildKit.SetLayerRecursively(root, 0);
            return BuildKit.SavePrefab(root, vfxFolder + "/VidenteEsfera.prefab");
        }

        static GameObject DrainVfx()
        {
            GameObject root = BuildKit.NewObject("ParasitaSuga");
            FxParticles.Add(root.transform, new FxSpec { name = "Gotas", kind = FxKind.Glow, material = AlienFx("FxVapor"), count = 6, life = new Vector2(0.18f, 0.32f), speed = new Vector2(-0.9f, -0.4f), size = new Vector2(0.035f, 0.08f), colorA = new Color(alienRose.r, alienRose.g, alienRose.b, 0.8f), colorB = new Color(0.9f, 0.12f, 0.3f, 0.8f), radius = 0.17f, thickness = 0.3f, fade = FxParticles.Alpha((0f, 0f), (0.3f, 1f), (1f, 0f)), maxSize = 0.06f });
            AlienSparks(root.transform, 3, new Vector2(0.3f, 0.9f), new Vector2(0.015f, 0.03f), 0.3f, 0.06f, 0f);
            return SaveVfx(root, 0.4f);
        }
    }
}
