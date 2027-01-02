using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string domArt = "Assets/Ilhado/Art/Chefes/";

        public static MeshKit DomKey()
        {
            var kit = new MeshKit();
            BlenderModel.Load("BICHOS/dom_moveis").Part("Chave").AddTo(kit, Vector3.zero);
            return kit;
        }

        public static Material DomMaterial(string picture, string name)
        {
            string path = domArt + picture + ".png";
            AssetDatabase.ImportAsset(path);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && (importer.maxTextureSize != 2048 || importer.anisoLevel != 4 || importer.wrapMode != TextureWrapMode.Clamp))
            {
                importer.maxTextureSize = 2048;
                importer.anisoLevel = 4;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.mipmapEnabled = true;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            material.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(path));
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Smoothness", 0.22f);
            material.SetFloat("_Metallic", 0f);
            material.enableInstancing = true;
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/" + name + ".mat");
        }

        static ItemDefinition DomGun(params string[] ids)
        {
            foreach (string id in ids) if (items.ContainsKey(id)) return items[id];
            return null;
        }

        static ItemDefinition DomSword(BlenderModel model, Material skin)
        {
            ItemDefinition source = Item("facao");
            if (source == null) return null;
            Mesh mesh = BuildKit.SaveMesh(model.Part("Espada").ToMesh("DomEspada"), meshFolder + "/DomEspada.asset");
            WeaponDefinition weapon = Object.Instantiate(source.weapon);
            weapon.viewMesh = mesh;
            weapon.worldMesh = null;
            weapon.meleeRate = 1.15f;
            weapon = BuildKit.SaveAsset(weapon, outfitFolder + "/dom_espada_arma.asset");
            ItemDefinition sword = Object.Instantiate(source);
            sword.id = "bengala_dom";
            sword.displayName = "Bengala do Dom";
            sword.mesh = mesh;
            sword.material = skin;
            sword.weapon = weapon;
            sword.price = 0;
            return BuildKit.SaveAsset(sword, outfitFolder + "/bengala_dom.asset");
        }

        static Transform DomPiece(BlenderModel model, string name, Transform parent, Vector3 from, Material skin, int layer = Layers.enemy)
        {
            BlenderPart part = model.Part(name);
            GameObject piece = BuildKit.NewObject(name, parent, layer);
            piece.transform.localPosition = part.pivot - from;
            BuildKit.AddMesh(piece, BuildKit.SaveMesh(part.ToMesh("Dom" + name), meshFolder + "/Dom" + name + ".asset"), skin);
            return piece.transform;
        }

        static void DomBox(Transform target, Vector3 center, Vector3 size)
        {
            BoxCollider box = target.gameObject.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
        }

        static void DomSkin(CharacterModel body, BlenderPart part, Material skin)
        {
            Mesh mesh = part.ToMesh("DomCorpo");
            BoneWeight[] weights = part.weights;
            for (int i = 0; i < weights.Length; i++)
            {
                BoneWeight w = weights[i];
                w.boneIndex0 = DomBone(part, w.boneIndex0);
                w.boneIndex1 = DomBone(part, w.boneIndex1);
                w.boneIndex2 = DomBone(part, w.boneIndex2);
                w.boneIndex3 = DomBone(part, w.boneIndex3);
                weights[i] = w;
            }
            mesh.boneWeights = weights;
            mesh.bindposes = CharacterBody.Bindposes();
            mesh = PlayerCharacterBuilder.SaveSkinned(mesh, meshFolder + "/DomCorpo.asset");
            GameObject target = BuildKit.NewObject("DomCorpo", body.skin.transform.parent, Layers.enemy);
            var shown = target.AddComponent<SkinnedMeshRenderer>();
            shown.sharedMesh = mesh;
            shown.sharedMaterial = skin;
            shown.bones = body.skin.bones;
            shown.rootBone = body.skin.rootBone;
            shown.quality = SkinQuality.Bone4;
            shown.updateWhenOffscreen = false;
            shown.skinnedMotionVectors = false;
            shown.shadowCastingMode = ShadowCastingMode.On;
            shown.receiveShadows = true;
            shown.localBounds = new Bounds(new Vector3(0f, 0.95f, 0f), new Vector3(2.4f, 2.6f, 2.4f));
        }

        static int DomBone(BlenderPart part, int index)
        {
            int found = System.Array.IndexOf(CharacterBody.boneNames, part.bones[index]);
            if (found < 0) throw new System.ArgumentException("Dom: osso desconhecido " + part.bones[index]);
            return found;
        }

        static GameObject DomSmoke()
        {
            GameObject root = Burst("DomFumaca", 6.2f, 46, 1.9f, 2.9f, Swatch.Smoke, Swatch.White, -0.03f, 52f, 1.7f);
            GameObject low = BuildKit.NewObject("Rente", root.transform);
            ConfigureBurst(BuildKit.AddBurstParticles(low, particle, 30, 5.8f, 2.2f, 2.3f), Swatch.Smoke, Swatch.White, -0.01f, 80f, 1.2f);
            return SaveVfx(root, 6.6f);
        }

        static GameObject DomCrash()
        {
            GameObject root = Burst("DomMesaVira", 0.9f, 16, 4.2f, 0.16f, Swatch.WoodDark, Swatch.LogLight, 1.5f, 70f, 0.9f);
            AddBits(root, Swatch.Paper, Swatch.Paper, 26, 0.17f, 4.6f);
            AddBits(root, Swatch.Gold, Swatch.Coin, 8, 0.07f, 5f);
            return SaveVfx(root, 1.2f);
        }

        static void BuildDom()
        {
            Material skin = DomMaterial("dom_bellacorte", "DomBellacorte");
            Material wood = DomMaterial("dom_moveis", "DomMoveis");
            BlenderModel model = BlenderModel.Load("BICHOS/dom_bellacorte");
            BlenderModel props = BlenderModel.Load("BICHOS/dom_moveis");
            Enemy enemy = NewHumanoid("DomBellacorte", Swatch.ClothWhite, Swatch.ClothWhite);
            Body(enemy, MafiaRules.bossId, "Dom Bellacorte", 2600f, 5.6f, 24f);
            CharacterController frame = enemy.GetComponent<CharacterController>();
            frame.radius = enemy.radius = 0.4f;
            enemy.coinMin = 0;
            enemy.coinMax = 0;
            enemy.lootTableId = string.Empty;
            enemy.aggroRange = 20f;
            enemy.leashRange = 0f;
            enemy.knockbackScale = 0.12f;
            enemy.acceleration = 26f;
            enemy.turnSharpness = 11f;
            enemy.corpseTime = 14f;
            enemy.headCenter = new Vector3(0f, 1.7f, 0.02f);
            enemy.headRadius = 0.27f;
            enemy.tracerColor = new Color(1f, 0.82f, 0.42f, 1f);
            AddHitCapsule(enemy, new Vector3(0f, 1.08f, 0.06f), 0.36f, 1f, 1);
            AddHitCapsule(enemy, new Vector3(0f, 0.42f, 0f), 0.26f, 0.84f, 1);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            CharacterModel body = animator.model;
            animator.deathShake = 0.2f;
            animator.voicePitch = 0.84f;
            animator.visual.localScale = Vector3.one * 1.06f;
            DomSkin(body, model.Part("Corpo"), skin);
            Vector3 headPivot = model.Part("Cabeca").pivot;
            Transform head = DomPiece(model, "Cabeca", body.head, headPivot, skin);
            var mind = Behave<EnemyBehaviourDom>(enemy);
            mind.jaw = DomPiece(model, "Queixo", head, headPivot, skin);
            mind.eyes = DomPiece(model, "Olhos", head, headPivot, skin);
            mind.lids = DomPiece(model, "Palpebras", head, headPivot, skin);
            mind.browLeft = DomPiece(model, "SobrancelhaE", head, headPivot, skin);
            mind.browRight = DomPiece(model, "SobrancelhaD", head, headPivot, skin);
            mind.moustache = DomPiece(model, "Bigode", head, headPivot, skin);
            mind.cigar = DomPiece(model, "Charuto", head, headPivot, skin);
            mind.coat = DomPiece(model, "Casaco", body.torso, new Vector3(0f, 0.88f, 0f), skin);
            mind.cigarSmoke = Loop(mind.cigar, "FumacaCharuto", Swatch.Smoke, Swatch.White, 3.2f, 1.7f, 0.22f, 0.07f, 0.006f, -0.03f);
            mind.cigarSmoke.transform.localPosition = new Vector3(0.05f, -0.01f, 0.105f);
            ParticleSystem.MainModule trail = mind.cigarSmoke.main;
            trail.playOnAwake = true;
            GameObject room = BuildKit.NewObject("Moveis", enemy.transform, Layers.world);
            Transform chair = DomPiece(props, "Poltrona", room.transform, new Vector3(0f, 0f, 0.16f), wood, Layers.world);
            DomBox(chair, new Vector3(0f, 0.72f, -0.36f), new Vector3(0.76f, 1.3f, 0.16f));
            const float edge = 0.49f;
            GameObject hinge = BuildKit.NewObject("Mesa", room.transform, Layers.world);
            hinge.transform.localPosition = new Vector3(0f, 0f, 0.97f + edge);
            Transform desk = DomPiece(props, "Mesa", hinge.transform, new Vector3(0f, 0f, edge), wood, Layers.world);
            DomBox(desk, new Vector3(0f, 0.39f, 0f), new Vector3(2.1f, 0.78f, 0.96f));
            Transform clutter = DomPiece(props, "Tralha", hinge.transform, new Vector3(0f, 0f, edge), wood, Layers.world);
            Transform cane = DomPiece(props, "Bengala", room.transform, Vector3.zero, wood, Layers.world);
            cane.localPosition = new Vector3(1.19f, 0.83f, 0.8f);
            cane.localRotation = Quaternion.Euler(0f, 0f, 9f);
            room.SetActive(false);
            mind.furniture = room.transform;
            mind.desk = hinge.transform;
            mind.clutter = clutter;
            mind.cane = cane;
            mind.held = new[] { DomGun(MafiaRules.revolverId, "revolver"), DomGun(MafiaRules.drumId, "smg"), DomSword(props, wood), DomGun(MafiaRules.sawedId, "escopeta_dupla") };
            mind.smokeVfx = DomSmoke();
            mind.puffVfx = SaveVfx(Burst("DomSome", 1.1f, 14, 1.6f, 0.9f, Swatch.Smoke, Swatch.White, -0.05f, 80f, 0.3f), 1.3f);
            mind.deskVfx = DomCrash();
            Effects(enemy, HitVfx("DomAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("DomMorte", Swatch.ClothWhite, Swatch.Gold, 20, 0.2f, 4.4f), 1f));
            SaveEnemy(enemy, "DomBellacorte");
        }
    }
}
