using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string undeadMeshes = meshFolder + "/ZonaMorta";
        static readonly string[] undeadThemes = { "ilha", "tundra", "deserto" };

        static GameObject bloodVfx;
        static GameObject fallVfx;

        static void BuildUndead()
        {
            if (!File.Exists(BlenderModel.folder + "/DEADZONE/zumbi.bytes"))
            {
                Debug.LogWarning("[Builder] Mortos da Zona Morta sem modelo.");
                return;
            }
            BuildKit.EnsureFolder(undeadMeshes);
            bloodVfx = HitVfx("ZumbiAcerto", Swatch.RotFlesh, Swatch.RotFleshDark);
            fallVfx = SaveVfx(Burst("ZumbiMorte", 0.6f, 12, 3.4f, 0.13f, Swatch.RotFlesh, Swatch.RotFleshDark, 1.9f, 62f, 0.18f), 0.8f);
            foreach (System.Action build in new System.Action[] { BuildZumbi, BuildCorredor, BuildInchado, BuildBrutal })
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

        static Dictionary<string, Transform> AddUndead(Enemy enemy, string file)
        {
            BlenderModel model = BlenderModel.Load("DEADZONE/" + file);
            GameObject visual = BuildKit.NewObject("Visual", enemy.transform, Layers.enemy);
            var bones = new Dictionary<string, Transform>();
            var pivots = new Dictionary<string, Vector3>();
            foreach (BlenderPart part in model.parts)
            {
                if (!part.name.StartsWith("osso;")) continue;
                string name = part.name.Substring(5);
                Transform parent = visual.transform;
                Vector3 origin = Vector3.zero;
                if (part.parent.StartsWith("osso;"))
                {
                    parent = bones[part.parent.Substring(5)];
                    origin = pivots[part.parent.Substring(5)];
                }
                GameObject bone = BuildKit.NewObject(name, parent, Layers.enemy);
                bone.transform.localPosition = part.pivot - origin;
                bones[name] = bone.transform;
                pivots[name] = part.pivot;
            }
            var body = enemy.gameObject.AddComponent<UndeadBody>();
            var skins = new List<UndeadBody.Skin>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length == 0) continue;
                string[] fields = part.name.Split(';');
                string look = fields[1];
                UndeadBody.Skin skin = skins.Find(entry => entry.root.name == look);
                if (skin == null)
                {
                    int theme = System.Array.FindIndex(undeadThemes, entry => look.StartsWith(entry));
                    skin = new UndeadBody.Skin { biome = (Biome)Mathf.Max(0, theme), root = BuildKit.NewObject(look, visual.transform, Layers.enemy) };
                    skins.Add(skin);
                }
                bool shine = fields[0] == "brilho";
                Mesh mesh = SaveSkin(part, pivots, undeadMeshes + "/" + file + "_" + look + (shine ? "_brilho" : "") + ".asset");
                GameObject piece = BuildKit.NewObject(shine ? "Brilho" : "Corpo", skin.root.transform, Layers.enemy);
                var renderer = piece.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.sharedMaterial = shine ? eyeMaterial : lit;
                renderer.rootBone = visual.transform;
                renderer.bones = System.Array.ConvertAll(part.bones, bone => bones[bone]);
                renderer.quality = SkinQuality.Bone4;
                renderer.shadowCastingMode = shine ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
                renderer.localBounds = new Bounds(Vector3.up * enemy.height * 0.55f, new Vector3(enemy.height * 1.7f, enemy.height * 1.7f, enemy.height * 1.9f));
            }
            foreach (UndeadBody.Skin skin in skins)
            {
                skin.renderers = skin.root.GetComponentsInChildren<Renderer>(true);
                skin.root.SetActive(skin == skins[0]);
            }
            body.skins = skins.ToArray();
            body.hips = bones["quadril"];
            body.torso = bones["tronco"];
            body.chest = bones["peito"];
            body.head = bones["cabeca"];
            body.jaw = bones["mandibula"];
            body.armL = bones["bracoE"];
            body.foreL = bones["antebracoE"];
            body.handL = bones["maoE"];
            body.armR = bones["bracoD"];
            body.foreR = bones["antebracoD"];
            body.handR = bones["maoD"];
            body.legL = bones["coxaE"];
            body.shinL = bones["canelaE"];
            body.footL = bones["peE"];
            body.legR = bones["coxaD"];
            body.shinR = bones["canelaD"];
            body.footR = bones["peD"];
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.visual = visual.transform;
            animator.renderers = skins[0].renderers;
            animator.ownDeath = true;
            return bones;
        }

        static Mesh SaveSkin(BlenderPart part, Dictionary<string, Vector3> pivots, string path)
        {
            Mesh mesh = part.ToMesh(Path.GetFileNameWithoutExtension(path));
            mesh.bindposes = System.Array.ConvertAll(part.bones, bone => Matrix4x4.Translate(-pivots[bone]));
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        static EnemyAnimator UndeadLook(Enemy enemy, float stride, float pitch, float interval)
        {
            EnemyAnimator animator = Look(enemy, 0f, stride, 0f, 1f);
            animator.windupLean = -4f;
            animator.strikeLean = 8f;
            Sounds(animator, SfxId.ZombieIdle, pitch, interval, SfxId.ZombieAttack, SfxId.ZombieDeath);
            animator.aggroSound = SfxId.ZombieAggro;
            enemy.moveStyle = MoveStyle.Walk;
            Effects(enemy, bloodVfx, fallVfx);
            return animator;
        }

        static void BuildZumbi()
        {
            Enemy enemy = NewEnemy("Zumbi", 0.36f, 1.82f);
            Dictionary<string, Transform> bones = AddUndead(enemy, "zumbi");
            Body(enemy, "zumbi", "Zumbi", 115f, 2.5f, 17f);
            Melee(enemy, 1.75f, 0.5f, 1.35f, 3.2f, 2.4f);
            Reward(enemy, 3, 8, "ilha", DropOf("municao_9mm", 4, 12, 0.22f), DropOf("pano", 1, 2, 0.35f), DropOf("bandagem", 1, 1, 0.1f), DropOf("mascara_gas", 1, 1, 0.012f));
            enemy.headCenter = new Vector3(0f, 1.6f, 0.24f);
            enemy.headRadius = 0.27f;
            enemy.headFraction = 0.8f;
            enemy.aggroRange = 23f;
            enemy.acceleration = 14f;
            enemy.turnSharpness = 6f;
            enemy.knockbackScale = 0.85f;
            enemy.jumpSpeed = 5f;
            enemy.corpseTime = 3.5f;
            UndeadLook(enemy, 0.84f, 1f, 7f);
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            body.gait = new UndeadGait { reach = 27f, knee = 46f, drag = 0.7f, sway = 8f, lean = 20f, armSpread = 9f, reachL = 66f, reachR = 42f };
            body.sprouts = new[] { bones["brotoA"], bones["brotoB"], bones["brotoC"] };
            var zombie = Behave<EnemyBehaviourZombie>(enemy);
            GameObject burst = Burst("ZumbiMutacao", 0.8f, 26, 6.5f, 0.2f, Swatch.RotFlesh, Swatch.RotFleshDark, 1.7f, 74f, 0.25f);
            AddBits(burst, Swatch.ToxicLight, Swatch.ToxicGlow, 18, 0.13f, 7f);
            AddBits(burst, Swatch.Bone, Swatch.Bone, 6, 0.12f, 6f);
            zombie.mutateVfx = SaveVfx(burst, 1f);
            zombie.lieBox = LieBox(enemy, new Vector3(0f, 0.18f, 0f), new Vector3(0.72f, 0.36f, 1.85f));
            SaveEnemy(enemy, "Zumbi");
        }

        static Collider LieBox(Enemy enemy, Vector3 center, Vector3 size)
        {
            BoxCollider box = HitboxObject(enemy).AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
            box.enabled = false;
            return box;
        }

        static void BuildCorredor()
        {
            Enemy enemy = NewEnemy("ZumbiCorredor", 0.38f, 1.5f);
            Dictionary<string, Transform> bones = AddUndead(enemy, "corredor");
            Body(enemy, "zumbi_corredor", "Estripador", 85f, 6.6f, 13f);
            Melee(enemy, 1.7f, 0.24f, 0.8f, 3.4f, 1.5f);
            Reward(enemy, 4, 9, "ilha", DropOf("municao_556", 5, 14, 0.24f), DropOf("bandagem", 1, 2, 0.18f), DropOf("mascara_gas", 1, 1, 0.012f));
            enemy.headCenter = new Vector3(0f, 1.15f, 0.55f);
            enemy.headRadius = 0.34f;
            enemy.headFraction = 0.75f;
            enemy.aggroRange = 30f;
            enemy.acceleration = 26f;
            enemy.turnSharpness = 11f;
            enemy.knockbackScale = 1.2f;
            enemy.jumpSpeed = 7f;
            enemy.corpseTime = 3f;
            UndeadLook(enemy, 1.7f, 1.32f, 5f);
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            body.gait = new UndeadGait { reach = 30f, knee = 58f, drag = 0f, sway = 6f, lean = 46f, armSpread = 6f, reachL = 40f, reachR = 52f };
            body.sprouts = new[] { bones["brotoA"], bones["brotoB"], bones["brotoC"] };
            body.fallTime = 0.45f;
            Behave<EnemyBehaviourPouncer>(enemy);
            AddHitBox(enemy, new Vector3(0f, 0.775f, 0.35f), new Vector3(0.55f, 0.65f, 0.7f));
            SaveEnemy(enemy, "ZumbiCorredor");
        }

        static void BuildInchado()
        {
            Enemy enemy = NewEnemy("ZumbiInchado", 0.55f, 1.86f);
            Dictionary<string, Transform> bones = AddUndead(enemy, "inchado");
            Body(enemy, "zumbi_inchado", "Inchado", 240f, 1.75f, 20f);
            Melee(enemy, 2f, 0.65f, 1.9f, 2f, 5f);
            Reward(enemy, 6, 14, "ilha", DropOf("polvora", 2, 6, 0.4f), DropOf("combustivel", 8, 24, 0.12f), DropOf("kit_medico", 1, 1, 0.08f));
            enemy.headCenter = new Vector3(0f, 1.66f, 0.12f);
            enemy.headRadius = 0.27f;
            enemy.headFraction = 0.84f;
            enemy.aggroRange = 24f;
            enemy.acceleration = 8f;
            enemy.turnSharpness = 4.5f;
            enemy.knockbackScale = 0.3f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 2.5f;
            UndeadLook(enemy, 0.62f, 0.62f, 6f);
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            body.gait = new UndeadGait { reach = 20f, knee = 26f, drag = 0.1f, sway = 9f, lean = -5f, armSpread = 20f, reachL = 40f, reachR = 40f };
            body.fallTime = 0.75f;
            body.seat = 0.24f;
            var bloater = Behave<EnemyBehaviourBloater>(enemy);
            bloater.belly = bones["barriga"];
            var goo = new MeshKit();
            goo.Blob(Vector3.zero, new Vector3(0.23f, 0.23f, 0.23f), 1, 0.14f, 61, d => d.y > 0.2f ? Swatch.ToxicLight : Swatch.ToxicGlow);
            goo.Blob(new Vector3(0.15f, 0.1f, 0.05f), Vector3.one * 0.1f, 0, 0.1f, 62, Swatch.ToxicGlow);
            GameObject splat = SaveVfx(Burst("AcidoRespingo", 0.6f, 24, 5.5f, 0.2f, Swatch.ToxicLight, Swatch.ToxicGlow, 1.8f, 70f, 0.45f), 0.8f);
            bloater.lobPrefab = LobPrefab("AcidoInchado", goo, true, Swatch.ToxicLight, Swatch.ToxicGlow, splat, SfxId.KillGoo, 1.1f);
            bloater.lobMuzzle = new Vector3(0f, 1.7f, 0.42f);
            bloater.lobSpeed = 13f;
            bloater.lobRadius = 2.3f;
            bloater.lobSlow = 25f;
            bloater.lobSlowSeconds = 1.4f;
            bloater.poolSeconds = 6f;
            bloater.poolRadius = 2.1f;
            bloater.poolDps = 9f;
            bloater.lobSource = DamageSource.Poison;
            bloater.lobColor = Palette.ColorOf(Swatch.ToxicGlow);
            bloater.lobPitch = 0.6f;
            GameObject burst = Burst("InchadoEstouro", 0.9f, 40, 8f, 0.34f, Swatch.ToxicLight, Swatch.ToxicGlow, 1.6f, 80f, 0.4f);
            AddBits(burst, Swatch.RotFlesh, Swatch.RotFleshDark, 26, 0.26f, 8.5f);
            AddBits(burst, Swatch.RotSkin, Swatch.RotSkinDark, 14, 0.22f, 7f);
            bloater.burstVfx = SaveVfx(burst, 1.1f);
            AddHitCapsule(enemy, new Vector3(0f, 1.08f, 0.1f), 0.5f, 1.3f, 1);
            SaveEnemy(enemy, "ZumbiInchado");
        }

        static void BuildBrutal()
        {
            Enemy enemy = NewEnemy("MutanteBrutal", 0.75f, 2.5f);
            Dictionary<string, Transform> bones = AddUndead(enemy, "brutal");
            Body(enemy, "mutante_brutal", "Colosso Mutante", 1150f, 2.7f, 30f);
            Melee(enemy, 2.5f, 0.55f, 1.5f, 3f, 7f);
            Reward(enemy, 60, 120, "ilha", DropOf("celula_trilho", 2, 5, 0.35f), DropOf("combustivel", 30, 80, 0.35f), DropOf("foguete", 1, 3, 0.3f), DropOf("kit_medico", 1, 2, 0.7f));
            enemy.headCenter = new Vector3(0f, 2.28f, 0.5f);
            enemy.headRadius = 0.3f;
            enemy.headFraction = 0.9f;
            enemy.aggroRange = 27f;
            enemy.acceleration = 12f;
            enemy.turnSharpness = 4f;
            enemy.knockbackScale = 0.08f;
            enemy.jumpSpeed = 0f;
            enemy.corpseTime = 7f;
            EnemyAnimator animator = UndeadLook(enemy, 1.25f, 0.6f, 9f);
            animator.voiceSound = SfxId.MutantRoar;
            animator.aggroSound = SfxId.MutantRoar;
            animator.voicePitch = 0.85f;
            animator.deathShake = 0.3f;
            animator.vfxScale = 1.6f;
            animator.windupLean = -3f;
            animator.strikeLean = 6f;
            UndeadBody body = enemy.GetComponent<UndeadBody>();
            body.gait = new UndeadGait { reach = 25f, knee = 40f, drag = 0.25f, sway = 7f, lean = 22f, armSpread = 12f, reachL = 34f, reachR = 10f };
            body.sprouts = new[] { bones["tentaculoA"], bones["tentaculoB"], bones["tentaculoC"], bones["tentaculoD"] };
            body.fallTime = 1.05f;
            body.seat = 0.3f;
            var brute = Behave<EnemyBehaviourBrute>(enemy);
            brute.heart = bones["coracao"];
            brute.plateL = bones["placaE"];
            brute.plateR = bones["placaD"];
            GameObject dust = Burst("MutantePancada", 0.8f, 34, 7f, 0.26f, Swatch.Mud, Swatch.BasaltDark, 0.9f, 84f, 1.1f);
            AddBits(dust, Swatch.RockMid, Swatch.RockDark, 18, 0.2f, 7.5f);
            AddBits(dust, Swatch.ToxicLight, Swatch.ToxicGlow, 14, 0.13f, 6f);
            brute.slamVfx = SaveVfx(dust, 1f);
            GameObject burst = Burst("MutanteTransforma", 1f, 44, 8f, 0.32f, Swatch.RotFlesh, Swatch.RotFleshDark, 1.5f, 80f, 0.4f);
            AddBits(burst, Swatch.ToxicLight, Swatch.ToxicGlow, 36, 0.2f, 9f);
            AddBits(burst, Swatch.Bone, Swatch.Bone, 12, 0.18f, 8f);
            brute.changeVfx = SaveVfx(burst, 1.2f);
            AddHitCapsule(enemy, new Vector3(0f, 1.48f, 0f), 0.72f, 2.06f, 1);
            AddHitBox(enemy, new Vector3(0f, 2.28f, 0.4f), new Vector3(0.4f, 0.46f, 0.5f));
            SaveEnemy(enemy, "MutanteBrutal");
        }
    }
}
