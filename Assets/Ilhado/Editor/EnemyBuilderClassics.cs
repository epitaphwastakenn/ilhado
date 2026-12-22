using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public sealed class RigKit
    {
        public Transform visual;
        public EnemyRig rig;
        public EnemyAnimator animator;
        public readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        public readonly Dictionary<string, Vector3> pivots = new Dictionary<string, Vector3>();
        readonly List<EnemyRig.Leg> legs = new List<EnemyRig.Leg>();
        readonly List<EnemyRig.Limb> limbs = new List<EnemyRig.Limb>();

        public Transform Bone(string name)
        {
            if (!bones.TryGetValue(name, out Transform bone)) throw new System.ArgumentException("Osso ausente: " + name);
            return bone;
        }

        public RigKit Leg(
            string hip,
            string knee,
            string foot,
            Vector3 tip,
            float walk,
            float run,
            float reach,
            float lift,
            float roll)
        {
            Vector3 end = foot != null ? pivots[foot] : tip;
            legs.Add(new EnemyRig.Leg { hip = Bone(hip), knee = Bone(knee), foot = foot != null ? Bone(foot) : null, hipRest = pivots[hip], kneeRest = pivots[knee], footRest = end, sole = new Vector3(tip.x, 0f, tip.z), walk = walk, run = run, reach = reach, lift = lift, roll = roll });
            return this;
        }

        public RigKit Limb(string bone, EnemyRig.Limb limb)
        {
            limb.bone = Bone(bone);
            limb.seat = limb.bone.localPosition;
            limbs.Add(limb);
            return this;
        }

        public RigKit Twins(string bone, EnemyRig.Limb limb, float delay = 0f)
        {
            Limb(bone + "E", limb);
            limb.offset += delay;
            limb.idle = Mirror(limb.idle);
            limb.walk = Mirror(limb.walk);
            limb.bob = Mirror(limb.bob);
            limb.windup = Mirror(limb.windup);
            limb.strike = Mirror(limb.strike);
            limb.dead = Mirror(limb.dead);
            limb.call = Mirror(limb.call);
            limb.rest = Mirror(limb.rest);
            return Limb(bone + "D", limb);
        }

        public RigKit Pair(
            string hip,
            string knee,
            string foot,
            Vector3 tip,
            float walk,
            float run,
            float reach,
            float lift,
            float roll,
            float gap = 0.5f,
            float runGap = 0.5f)
        {
            Leg(hip + "E", knee + "E", foot != null ? foot + "E" : null, tip, walk, run, reach, lift, roll);
            return Leg(hip + "D", knee + "D", foot != null ? foot + "D" : null, new Vector3(-tip.x, tip.y, tip.z), walk + gap, run + runGap, reach, lift, roll);
        }

        static Vector3 Mirror(Vector3 euler) => new Vector3(euler.x, -euler.y, -euler.z);

        public RigKit Coats(params Color[] tones)
        {
            rig.coats = tones;
            return this;
        }

        public void Finish()
        {
            rig.legs = legs.ToArray();
            rig.limbs = limbs.ToArray();
        }
    }

    public static class CreatureRig
    {
        public const string modelFolder = "BICHOS/";

        public static void RebuildAndPlay()
        {
            BossBuilder.Run();
            EnemyBuilder.Run();
            AssetDatabase.SaveAssets();
            BuildTools.BuildWindows();
        }

        public static RigKit Dress(
            GameObject root,
            string model,
            string meshFolder,
            string meshName,
            Material lit,
            Material glow,
            Material eyes)
        {
            BlenderModel source = BlenderModel.Load(modelFolder + model);
            Transform existing = root.transform.Find("Visual");
            GameObject visual = existing != null ? existing.gameObject : BuildKit.NewObject("Visual", root.transform, Layers.enemy);
            var kit = new RigKit { visual = visual.transform, animator = root.GetComponent<EnemyAnimator>(), rig = root.AddComponent<EnemyRig>() };
            foreach (BlenderPart part in source.parts)
            {
                if (part.points.Length > 0) continue;
                Transform parent = visual.transform;
                Vector3 local = part.pivot;
                if (part.parent.Length > 0)
                {
                    parent = kit.Bone(part.parent);
                    local -= kit.pivots[part.parent];
                }
                GameObject bone = BuildKit.NewObject(part.name, parent, Layers.enemy);
                bone.transform.localPosition = local;
                kit.bones[part.name] = bone.transform;
                kit.pivots[part.name] = part.pivot;
            }
            foreach (BlenderPart part in source.parts)
            {
                if (part.points.Length == 0) continue;
                Material material = part.name.StartsWith("Brilho") ? glow : part.name.StartsWith("Olhos") ? eyes : part.name == "Gel" ? Jelly(lit) : lit;
                string path = meshFolder + "/" + meshName + (part.name == "Corpo" ? "" : "_" + part.name) + ".asset";
                if (part.bones.Length == 0)
                {
                    GameObject piece = BuildKit.NewObject(part.name, part.parent.Length > 0 ? kit.Bone(part.parent) : visual.transform, Layers.enemy);
                    BuildKit.AddMesh(piece, BuildKit.SaveMesh(part.ToMesh(part.name), path), material, material == lit);
                    continue;
                }
                Skin(kit, part, path, material);
            }
            kit.animator.visual = visual.transform;
            kit.animator.renderers = visual.GetComponentsInChildren<Renderer>(true);
            return kit;
        }

        static Material Jelly(Material lit)
        {
            var material = new Material(lit) { name = "GosmaGel" };
            material.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.66f));
            material.SetFloat("_Smoothness", 0.8f);
            material.SetFloat("_SpecularHighlights", 1f);
            material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 1f);
            material.SetFloat("_Cull", (float)CullMode.Back);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            material.SetTexture("_EmissionMap", material.GetTexture("_BaseMap"));
            material.SetColor("_EmissionColor", new Color(0.09f, 0.09f, 0.09f, 1f));
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/GosmaGel.mat");
        }

        public static void Goo(RigKit kit, float softness)
        {
            kit.Limb("topo", new EnemyRig.Limb { rate = 2.4f, idle = new Vector3(2f, 0f, 3f) * softness, windup = new Vector3(-15f, 0f, 0f), strike = new Vector3(24f, 0f, 0f), spring = new Vector3(24f, 10f, 24f) * softness });
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.92f });
            kit.Limb("boca", new EnemyRig.Limb { swell = new Vector3(0.14f, 0.55f, 0.1f) });
            kit.rig.stiffness = 70f;
            kit.rig.damping = 4.5f;
        }

        public static void DressPrincipe(GameObject root, string meshFolder, Material lit, Material glow, Material eyes)
        {
            RigKit kit = Dress(root, "principe_gosma", meshFolder, root.name, lit, glow, eyes);
            Enemy enemy = root.GetComponent<Enemy>();
            EnemyBuilder.AddHitCapsule(enemy, new Vector3(0f, 1.45f, -0.05f), 1.45f, 3f, 1);
            EnemyBuilder.AddHitBox(enemy, new Vector3(0f, 0.35f, -0.1f), new Vector3(3.5f, 0.7f, 3.4f));
            EnemyBuilder.AddHitCapsule(enemy, new Vector3(0.1f, 3f, 0f), 0.55f, 1.1f, 1);
            Goo(kit, 0.5f);
            kit.Limb("coroa", new EnemyRig.Limb { rate = 1.9f, offset = 0.6f, idle = new Vector3(2f, 0f, 3f), windup = new Vector3(-8f, 0f, 0f), strike = new Vector3(12f, 0f, 0f), spring = new Vector3(16f, 8f, 18f), dead = new Vector3(18f, 0f, 26f) });
            kit.Limb("capa", new EnemyRig.Limb { rate = 1.6f, idle = new Vector3(3f, 0f, 2f), bob = new Vector3(5f, 0f, 0f), spring = new Vector3(18f, 16f, 10f), hang = 0.6f });
            kit.Finish();
        }

        public static void DressMuda(GameObject root, string meshFolder, Material lit, Material glow, Material eyes)
        {
            RigKit kit = Dress(root, "muda_ancia", meshFolder, root.name, lit, glow, eyes);
            Enemy enemy = root.GetComponent<Enemy>();
            EnemyBuilder.AddHitCapsule(enemy, new Vector3(0f, 1f, 0f), 0.27f, 2f, 1);
            EnemyBuilder.AddHitBox(enemy, new Vector3(0f, 1.8f, 0f), new Vector3(1.05f, 0.6f, 0.75f));
            EnemyBuilder.AddHitBox(enemy, new Vector3(0f, 1.25f, 0.12f), new Vector3(1f, 0.3f, 0.3f));
            EnemyBuilder.AddHitBox(enemy, new Vector3(0f, 0.14f, 0f), new Vector3(1f, 0.28f, 0.9f));
            kit.Limb("tronco", new EnemyRig.Limb { rate = 1.9f, idle = new Vector3(1f, 3f, 2.5f), windup = new Vector3(-13f, 0f, 0f), strike = new Vector3(24f, 0f, 0f), spring = new Vector3(9f, 4f, 9f), dead = new Vector3(0f, 0f, 8f) });
            kit.Limb("copa", new EnemyRig.Limb { rate = 1.9f, offset = -0.8f, idle = new Vector3(2f, 3f, 3.5f), windup = new Vector3(-8f, 0f, 0f), strike = new Vector3(12f, 0f, 0f), spring = new Vector3(15f, 8f, 15f) });
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.85f });
            kit.Twins("braco", new EnemyRig.Limb { rate = 2.2f, idle = new Vector3(5f, 6f, 7f), windup = new Vector3(-20f, 0f, -34f), strike = new Vector3(48f, 20f, 26f), spring = new Vector3(18f, 14f, 16f), dead = new Vector3(20f, 0f, 40f), call = new Vector3(0f, 0f, -22f) }, 1.1f);
            kit.Twins("mao", new EnemyRig.Limb { rate = 2.8f, offset = -0.7f, idle = new Vector3(8f, 0f, 9f), windup = new Vector3(-24f, 0f, -14f), strike = new Vector3(46f, 0f, 0f), spring = new Vector3(24f, 18f, 20f), dead = new Vector3(40f, 0f, 20f) }, 1.1f);
            kit.Twins("raiz", new EnemyRig.Limb { rate = 1.9f, offset = 1.4f, idle = new Vector3(1.5f, 0f, 1.5f), spring = new Vector3(8f, 12f, 8f) }, 2f);
            kit.Limb("raizT", new EnemyRig.Limb { rate = 1.9f, idle = new Vector3(1.5f, 0f, 1.5f), spring = new Vector3(8f, -12f, 8f) });
            kit.rig.damping = 5f;
            kit.rig.topples = true;
            kit.rig.fallLift = 0.3f;
            kit.Finish();
        }

        public static void DressTorreta(GameObject root, string meshFolder, Material lit, Material glow, Material eyes)
        {
            RigKit kit = Dress(root, "torreta_mecha", meshFolder, root.name, lit, glow, eyes);
            kit.Limb("cabeca", new EnemyRig.Limb { rate = 0.7f, idle = new Vector3(0f, 3f, 0f), windup = new Vector3(3f, 0f, 0f), strike = new Vector3(-5f, 0f, 0f), dead = new Vector3(16f, 0f, 9f) });
            kit.Limb("canoE", new EnemyRig.Limb { slide = new Vector3(0f, 0f, -0.2f), dead = new Vector3(14f, 0f, 0f) });
            kit.Limb("canoD", new EnemyRig.Limb { slide = new Vector3(0f, 0f, -0.13f), dead = new Vector3(8f, 6f, 0f) });
            kit.Limb("olho", new EnemyRig.Limb { rate = 1.1f, idle = new Vector3(4f, 20f, 0f), strike = new Vector3(-10f, 0f, 0f), dead = new Vector3(26f, 0f, 0f) });
            kit.Limb("antena", new EnemyRig.Limb { rate = 2.6f, idle = new Vector3(2f, 0f, 2f), strike = new Vector3(-12f, 0f, 0f), spring = new Vector3(20f, 10f, 20f), dead = new Vector3(0f, 0f, -30f) });
            kit.rig.fallAngle = 8f;
            kit.rig.fallLift = -0.05f;
            kit.Finish();
        }

        public static Mesh Gear(string model, string meshFolder)
        {
            BlenderPart part = BlenderModel.Load(modelFolder + model).Part("Corpo");
            Mesh mesh = part.ToMesh(model);
            var uvs = new Vector2[part.uvs.Length];
            for (int i = 0; i < uvs.Length; i++)
            {
                Swatch swatch = SwatchAt(part.uvs[i]);
                int slot = CharacterLook.SlotOf(swatch);
                if (slot < 0) throw new System.ArgumentException($"{model}: a cor {swatch} não está na lista de roupas de CharacterLook");
                uvs[i] = CharacterLook.Uv(slot);
            }
            var weights = part.weights;
            for (int i = 0; i < weights.Length; i++)
            {
                BoneWeight w = weights[i];
                w.boneIndex0 = BodyBone(part, w.boneIndex0);
                w.boneIndex1 = BodyBone(part, w.boneIndex1);
                w.boneIndex2 = BodyBone(part, w.boneIndex2);
                w.boneIndex3 = BodyBone(part, w.boneIndex3);
                weights[i] = w;
            }
            mesh.SetUVs(0, uvs);
            mesh.boneWeights = weights;
            mesh.bindposes = CharacterBody.Bindposes();
            return PlayerCharacterBuilder.SaveSkinned(mesh, meshFolder + "/Traje_" + model + ".asset");
        }

        static Swatch SwatchAt(Vector2 uv) => (Swatch)(Mathf.FloorToInt((1f - uv.y) * Palette.rows) * Palette.columns + Mathf.FloorToInt(uv.x * Palette.columns));

        static int BodyBone(BlenderPart part, int index) => Mathf.Max(0, System.Array.IndexOf(CharacterBody.boneNames, part.bones[index]));

        static void Skin(RigKit kit, BlenderPart part, string path, Material material)
        {
            Mesh mesh = part.ToMesh(part.name);
            var bones = new Transform[part.bones.Length];
            var poses = new Matrix4x4[part.bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i] = kit.Bone(part.bones[i]);
                poses[i] = Matrix4x4.Translate(-kit.pivots[part.bones[i]]);
            }
            mesh.bindposes = poses;
            mesh = PlayerCharacterBuilder.SaveSkinned(mesh, path);
            GameObject target = BuildKit.NewObject("Pele", kit.visual, Layers.enemy);
            var skin = target.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = mesh;
            skin.sharedMaterial = material;
            skin.bones = bones;
            skin.rootBone = kit.visual;
            skin.quality = SkinQuality.Bone4;
            skin.updateWhenOffscreen = false;
            skin.skinnedMotionVectors = false;
            skin.shadowCastingMode = ShadowCastingMode.On;
            skin.receiveShadows = true;
            Bounds bounds = mesh.bounds;
            bounds.Expand(bounds.size * 0.45f);
            skin.localBounds = bounds;
            kit.rig.shown = skin;
        }
    }

    public static partial class EnemyBuilder
    {
        static RigKit Rig(Enemy enemy, string model) => CreatureRig.Dress(enemy.gameObject, model, meshFolder, enemy.name, lit, glow, eyeMaterial);

        static Vector3 V(float x, float y = 0f, float z = 0f) => new Vector3(x, y, z);

        static EnemyAnimator.Costume Suit(string model, bool coversHair, byte faceGear, params ItemDefinition[] clothes) => new EnemyAnimator.Costume { gear = new[] { CreatureRig.Gear(model, meshFolder) }, clothes = Wardrobe(clothes), coversHair = coversHair, faceGear = faceGear };

        static void DressGosma(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "gosma");
            CreatureRig.Goo(kit, 1f);
            kit.Limb("ponta", new EnemyRig.Limb { rate = 2.4f, offset = -0.9f, idle = V(5f, 0f, 7f), windup = V(-26f), strike = V(40f), spring = V(50f, 26f, 46f), dead = V(40f), call = V(-20f) });
            kit.Coats(Color.white, new Color(0.78f, 1.08f, 0.92f), new Color(1.18f, 0.92f, 1f));
            kit.Finish();
        }

        static void DressGosmaGelo(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "gosma_gelo");
            CreatureRig.Goo(kit, 0.55f);
            kit.Finish();
        }

        static void DressPulga(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "pulga");
            kit.Pair("pernaA", "canelaA", null, V(-0.35f, 0.015f, 0.36f), 0f, 0f, 0.36f, 0.08f, 0f);
            kit.Pair("pernaM", "canelaM", null, V(-0.43f, 0.015f, 0.08f), 0.5f, 0.5f, 0.36f, 0.08f, 0f);
            kit.Pair("pernaT", "canelaT", null, V(-0.345f, 0.012f, -0.1f), 0f, 0f, 0.36f, 0.1f, 0f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 4f, idle = V(1.5f), windup = V(-10f), strike = V(14f) });
            kit.Limb("traseira", new EnemyRig.Limb { rate = 4f, offset = 1.2f, idle = V(2.5f), bob = V(5f), windup = V(12f), strike = V(-16f), spring = V(10f, 8f, 8f), dead = V(30f) });
            kit.Limb("cabeca", new EnemyRig.Limb { rate = 1.3f, idle = V(4f, 10f, 5f), windup = V(12f), strike = V(-14f), dead = V(26f, 0f, 14f) });
            kit.Limb("tromba", new EnemyRig.Limb { rate = 6f, idle = V(6f), windup = V(-66f), strike = V(-78f), dead = V(30f), call = V(-34f) });
            kit.Twins("antena", new EnemyRig.Limb { rate = 3.1f, idle = V(8f, 6f, 8f), windup = V(-34f), strike = V(20f), spring = V(26f, 14f, 22f), dead = V(40f), call = V(-22f, 0f, 12f) }, 1.4f);
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.92f });
            kit.rig.slopeFollow = 0.9f;
            kit.rig.fallLift = 0.15f;
            kit.Coats(Color.white, new Color(0.84f, 0.84f, 0.96f), new Color(1.1f, 0.88f, 0.86f));
            kit.Finish();
        }

        static void DressBrutamonte(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "brutamonte");
            kit.Pair("pernaT", "canelaT", "pataT", V(-0.54f, 0f, -0.62f), 0f, 0f, 0.94f, 0.2f, 20f);
            kit.Pair("pernaF", "canelaF", "pataF", V(-0.58f, 0f, 0.54f), 0.58f, 0.56f, 0.94f, 0.2f, 22f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 1.5f, idle = V(0.8f), walk = V(0f, 0f, 2.4f), bob = V(1.6f), windup = V(4f), strike = V(-6f) });
            kit.Limb("quadril", new EnemyRig.Limb { rate = 1.5f, offset = 1.2f, idle = V(-0.8f), walk = V(0f, 3f, -2.4f) });
            kit.Limb("cabeca", new EnemyRig.Limb { rate = 0.8f, idle = V(2.5f, 5f, 1.5f), bob = V(3.5f), windup = V(26f), strike = V(-36f), dead = V(16f, 0f, 8f), call = V(-20f) });
            kit.Limb("mandibula", new EnemyRig.Limb { rate = 1.5f, idle = V(2f), windup = V(12f), strike = V(16f), dead = V(18f), call = V(17f) });
            kit.Twins("orelha", new EnemyRig.Limb { rate = 1.9f, idle = V(4f, 5f, 6f), windup = V(0f, 24f, 10f), spring = V(18f, 16f, 14f), dead = V(0f, 0f, -26f) }, 2.2f);
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.92f });
            kit.Limb("cauda1", new EnemyRig.Limb { rate = 1.7f, idle = V(4f, 0f, 14f), walk = V(0f, 0f, 14f), windup = V(-26f), spring = V(14f, 10f, 14f) });
            kit.Limb("cauda2", new EnemyRig.Limb { rate = 1.7f, offset = -0.9f, idle = V(5f, 0f, 20f), walk = V(0f, 0f, 18f), windup = V(-20f), spring = V(20f, 14f, 20f) });
            kit.rig.slopeFollow = 0.8f;
            kit.rig.stiffness = 60f;
            kit.rig.fallLift = 0.54f;
            kit.Coats(Color.white, new Color(0.82f, 0.77f, 0.76f), new Color(0.98f, 0.9f, 0.86f));
            kit.Finish();
        }

        static void DressLobo(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "lobo");
            kit.Pair("pernaT", "canelaT", "pataT", V(-0.155f, 0f, -0.41f), 0f, 0f, 0.62f, 0.17f, 42f, 0.5f, 0.11f);
            kit.Pair("pernaF", "canelaF", "pataF", V(-0.155f, 0f, 0.4f), 0.5f, 0.46f, 0.62f, 0.16f, 46f, 0.5f, 0.11f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 2.2f, idle = V(0.8f), bob = V(2f) });
            kit.Limb("quadril", new EnemyRig.Limb { rate = 2.2f, offset = -1.57f, idle = V(-0.7f), walk = V(8f), bob = V(2f), windup = V(6f), strike = V(-8f) });
            kit.Limb("pescoco", new EnemyRig.Limb { rate = 0.9f, idle = V(2.5f, 5f), bob = V(4f), windup = V(16f), strike = V(-20f), dead = V(20f), call = V(-34f) });
            kit.Limb("cabeca", new EnemyRig.Limb { rate = 0.9f, offset = 0.8f, idle = V(-2f, 6f, 3f), bob = V(-4f), windup = V(-6f), strike = V(14f), spring = V(5f, 0f, 4f), dead = V(6f, 0f, 14f), call = V(-30f) });
            kit.Limb("mandibula", new EnemyRig.Limb { rest = V(2f), rate = 5.5f, idle = V(2f), bob = V(3f), windup = V(30f), strike = V(6f), dead = V(22f), call = V(17f) });
            kit.Twins("orelha", new EnemyRig.Limb { rate = 1.7f, idle = V(3f, 7f), windup = V(-38f, 0f, 12f), strike = V(-20f), spring = V(16f, 8f, 10f), call = V(-30f) }, 2f);
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.92f });
            kit.Limb("cauda1", new EnemyRig.Limb { rate = 1.6f, idle = V(2f, 9f), walk = V(0f, 9f), bob = V(7f), windup = V(24f), spring = V(-16f, 14f, 14f), dead = V(-26f) });
            kit.Limb("cauda2", new EnemyRig.Limb { rate = 1.6f, offset = -0.9f, idle = V(2f, 13f), walk = V(0f, 13f), bob = V(8f), windup = V(14f), spring = V(-22f, 16f, 18f), dead = V(-10f) });
            kit.rig.slopeFollow = 0.85f;
            kit.rig.callSeconds = 2.2f;
            kit.rig.fallLift = 0.22f;
            kit.Coats(Color.white, new Color(0.7f, 0.7f, 0.76f), new Color(1f, 0.88f, 0.76f), new Color(1.12f, 1.12f, 1.12f));
            kit.Finish();
        }

        static void DressYetiJovem(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "yeti_jovem");
            kit.Pair("perna", "canela", "pe", V(-0.35f, 0f, 0.12f), 0f, 0f, 0.86f, 0.2f, 26f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 1.6f, idle = V(0.8f), walk = V(0f, 5f, 3f), windup = V(-6f), strike = V(10f) });
            kit.Limb("peito", new EnemyRig.Limb { rate = 1.6f, offset = 0.7f, rest = V(5f), idle = V(1.6f), walk = V(0f, -9f, -3f), windup = V(-16f), strike = V(24f), dead = V(10f), call = V(-10f) });
            kit.Limb("cabeca", new EnemyRig.Limb { rate = 0.8f, rest = V(-5f), idle = V(2.5f, 9f, 3f), windup = V(-14f), strike = V(-6f), spring = V(5f, 0f, 5f), dead = V(20f, 0f, 14f), call = V(-20f) });
            kit.Limb("mandibula", new EnemyRig.Limb { rate = 1.6f, idle = V(2.5f), windup = V(24f), strike = V(14f), dead = V(16f), call = V(24f) });
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.92f });
            kit.Limb("topete", new EnemyRig.Limb { rate = 2f, idle = V(3f, 0f, 3f), spring = V(26f, 12f, 24f) });
            kit.Twins("braco", new EnemyRig.Limb { offset = Mathf.PI * 0.5f, walk = V(26f), windup = V(-142f, 0f, -20f), strike = V(-58f, 0f, 12f), dead = V(-30f, 0f, -34f), call = V(14f, 0f, -30f) }, -Mathf.PI);
            kit.Twins("antebraco", new EnemyRig.Limb { rest = V(-10f), rate = 1.6f, idle = V(2f), offset = Mathf.PI * 0.5f, walk = V(12f), windup = V(-34f), strike = V(-8f), spring = V(10f, 6f, 8f), dead = V(-30f), call = V(-44f) }, -Mathf.PI);
            kit.Twins("mao", new EnemyRig.Limb { rate = 1.6f, offset = 0.6f, idle = V(4f, 0f, 3f), windup = V(-26f), strike = V(20f), spring = V(14f, 8f, 10f), dead = V(20f) });
            kit.rig.slopeFollow = 0.25f;
            kit.rig.fallsBack = true;
            kit.rig.fallLift = 0.5f;
            kit.rig.callSeconds = 1.5f;
            kit.rig.stiffness = 70f;
            kit.Coats(Color.white, new Color(0.9f, 0.95f, 1.02f));
            kit.Finish();
        }

        static void DressEscorpiao(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "escorpiao");
            Vector3[] tips = { V(-0.7f, 0.012f, 0.58f), V(-0.78f, 0.012f, 0.26f), V(-0.78f, 0.012f, -0.1f), V(-0.7f, 0.012f, -0.46f) };
            for (int i = 0; i < 4; i++) kit.Pair("perna" + i, "canela" + i, null, tips[i], i % 2 * 0.5f + i * 0.04f, i % 2 * 0.5f + i * 0.04f, 0.46f, 0.12f, 0f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 2f, idle = V(1f), bob = V(1f), windup = V(-7f), strike = V(8f) });
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.9f });
            kit.Twins("garra", new EnemyRig.Limb { rate = 1.4f, idle = V(3f, 5f, 0f), walk = V(0f, 4f), windup = V(-16f, -22f, 0f), strike = V(4f, 20f, 0f), dead = V(10f, 16f), call = V(-14f, -14f, 0f) }, 0.8f);
            kit.Twins("punho", new EnemyRig.Limb { rate = 1.4f, offset = 0.6f, idle = V(4f, 4f, 3f), windup = V(-12f, 10f), strike = V(8f, 12f), dead = V(12f, 20f) }, 0.8f);
            kit.Twins("dedo", new EnemyRig.Limb { rate = 2.3f, rest = V(0f, 8f), idle = V(0f, 7f), windup = V(0f, 30f), strike = V(0f, -8f), dead = V(0f, 16f), call = V(0f, 26f) }, 1.9f);
            float[] cock = { -16f, -10f, -6f, 8f, 14f };
            float[] whip = { 58f, 0f, -12f, -20f, -17f };
            for (int i = 0; i < 5; i++) kit.Limb("cauda" + (i + 1), new EnemyRig.Limb { rate = 1.7f, offset = -0.5f * i, idle = V(2f, 3f, 4f), walk = V(0f, 0f, 3f), bob = V(2f), windup = V(cock[i]), strike = V(whip[i]), spring = V(6f, 4f, 7f), dead = V(i == 0 ? -46f : i == 1 ? -38f : 8f, 0f, 9f) });
            kit.rig.slopeFollow = 0.9f;
            kit.rig.fallAngle = 12f;
            kit.rig.fallLift = -0.2f;
            kit.Coats(Color.white, new Color(0.76f, 0.68f, 0.66f), new Color(1f, 0.86f, 0.78f));
            kit.Finish();
        }

        static void DressLagarto(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "lagarto");
            kit.Pair("pernaT", "canelaT", "peT", V(-0.36f, 0f, -0.16f), 0f, 0f, 0.5f, 0.09f, 26f);
            kit.Pair("pernaF", "canelaF", "peF", V(-0.36f, 0f, 0.28f), 0.5f, 0.5f, 0.5f, 0.09f, 26f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 2.4f, idle = V(1f), walk = V(0f, 7f), windup = V(-5f), strike = V(6f) });
            kit.Limb("quadril", new EnemyRig.Limb { rate = 2.4f, offset = -0.8f, idle = V(-1f), walk = V(0f, -13f) });
            kit.Limb("pescoco", new EnemyRig.Limb { rate = 1.1f, idle = V(3f, 6f), walk = V(0f, -7f), windup = V(-14f), strike = V(10f), dead = V(14f), call = V(-12f) });
            kit.Limb("cabeca", new EnemyRig.Limb { rate = 1.1f, offset = 0.9f, idle = V(-2f, 8f, 4f), walk = V(0f, -5f), windup = V(-6f), strike = V(-4f), dead = V(8f, 0f, 14f) });
            kit.Limb("mandibula", new EnemyRig.Limb { rate = 2.4f, idle = V(2f), windup = V(30f), strike = V(12f), dead = V(22f), call = V(24f) });
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.92f });
            kit.Twins("gola", new EnemyRig.Limb { rate = 3.2f, rest = V(0f, -64f, 0f), idle = V(0f, 4f), bob = V(0f, 6f), windup = V(0f, 66f), strike = V(0f, 60f), spring = V(0f, 0f, 6f), call = V(0f, 58f) }, 0.4f);
            kit.Limb("cauda1", new EnemyRig.Limb { rate = 1.5f, offset = -1.2f, idle = V(2f, 7f), walk = V(0f, 16f), spring = V(0f, 6f, 0f), dead = V(0f, 24f) });
            kit.Limb("cauda2", new EnemyRig.Limb { rate = 1.5f, offset = -2.1f, idle = V(2f, 11f), walk = V(0f, 22f), dead = V(0f, 30f) });
            kit.Limb("cauda3", new EnemyRig.Limb { rate = 1.5f, offset = -3f, idle = V(2f, 15f), walk = V(0f, 26f), dead = V(0f, 26f) });
            kit.rig.slopeFollow = 0.95f;
            kit.rig.fallLift = 0.14f;
            kit.Coats(Color.white, new Color(0.88f, 1f, 0.82f), new Color(1.08f, 0.94f, 0.76f));
            kit.Finish();
        }

        static void DressMumia(Enemy enemy)
        {
            RigKit kit = Rig(enemy, "mumia");
            kit.Pair("perna", "canela", "pe", V(-0.14f, 0f, 0.055f), 0f, 0f, 0.64f, 0.09f, 12f);
            kit.Limb("corpo", new EnemyRig.Limb { rate = 1.3f, idle = V(0.8f, 0f, 1f), walk = V(0f, 6f, 5f), windup = V(-5f), strike = V(8f) });
            kit.Limb("peito", new EnemyRig.Limb { rate = 1.3f, offset = 0.8f, rest = V(9f), idle = V(1.6f, 0f, 1.5f), walk = V(0f, -7f, -4f), windup = V(-15f), strike = V(20f), dead = V(12f) });
            kit.Limb("cabeca", new EnemyRig.Limb { rate = 0.9f, rest = V(-7f, 0f, 5f), idle = V(3f, 7f, 6f), walk = V(0f, 0f, 5f), windup = V(-8f), strike = V(-6f), spring = V(8f, 0f, 8f), dead = V(18f, 0f, 20f), call = V(-16f, 0f, 8f) });
            kit.Limb("mandibula", new EnemyRig.Limb { rate = 1.3f, idle = V(3f), windup = V(24f), strike = V(16f), dead = V(18f), call = V(24f) });
            kit.Limb("olhos", new EnemyRig.Limb { blink = 0.85f });
            kit.Twins("braco", new EnemyRig.Limb { rate = 1.1f, offset = 1.57f, idle = V(4f, 0f, 2f), walk = V(8f, 3f), windup = V(-46f, 0f, 0f), strike = V(-8f, 8f, 0f), dead = V(50f) }, -2.6f);
            kit.Twins("antebraco", new EnemyRig.Limb { rate = 1.1f, offset = 0.8f, idle = V(4f), walk = V(5f), windup = V(-24f), strike = V(4f), dead = V(26f) }, -2.6f);
            kit.Twins("mao", new EnemyRig.Limb { rate = 1.9f, offset = 0.4f, idle = V(9f, 0f, 5f), windup = V(-30f), strike = V(26f), spring = V(16f, 10f, 10f), dead = V(40f) }, 1.7f);
            kit.Twins("tira", new EnemyRig.Limb { rate = 1.8f, idle = V(9f, 0f, 7f), walk = V(12f, 0f, 6f), windup = V(12f), strike = V(-14f), spring = V(44f, 22f, 36f), hang = 1f }, 1.3f);
            kit.Limb("tiraC", new EnemyRig.Limb { rate = 1.6f, offset = 2f, idle = V(6f, 0f, 9f), walk = V(8f, 0f, 9f), spring = V(38f, 20f, 34f), hang = 1f });
            kit.Limb("saiote", new EnemyRig.Limb { rate = 1.4f, idle = V(3f), walk = V(0f, 0f, 5f), bob = V(-7f), spring = V(30f, 14f, 16f), hang = 0.75f });
            kit.rig.slopeFollow = 0.15f;
            kit.rig.fallsBack = true;
            kit.rig.fallLift = 0.15f;
            kit.Coats(Color.white, new Color(0.9f, 0.86f, 0.78f));
            kit.Finish();
        }
    }
}
