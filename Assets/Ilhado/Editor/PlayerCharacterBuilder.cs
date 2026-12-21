using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class PlayerCharacterBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Player";
        const float creaseAngle = 50f;

        static readonly Bounds partBounds = new Bounds(new Vector3(0f, 0.95f, 0f), new Vector3(2.2f, 2.5f, 2.2f));

        sealed class Rig
        {
            public Transform root;
            public Transform[] bones;
            public Matrix4x4[] bindposes;
            public Material lit;
            public Material glow;
            public int layer;
            public readonly List<CharacterPart> parts = new List<CharacterPart>();
        }

        public static CharacterModel Build(GameObject root, int layer, Material lit, Material glow)
        {
            var rig = new Rig { root = root.transform, lit = lit, glow = glow, layer = layer, bones = new Transform[CharacterBody.boneCount], bindposes = CharacterBody.Bindposes() };
            CreateBones(rig);
            Part(rig, "Body", CharacterPartGroup.Body, 0, CharacterBody.Build);
            for (int i = 0; i < 3; i++) Part(rig, "Face" + i, CharacterPartGroup.Face, i, s => CharacterFace.Build(s, i));
            for (int i = 1; i < CharacterHair.styleCount; i++)
            {
                Part(rig, "Hair" + i, CharacterPartGroup.Hair, i, s => CharacterHair.Build(s, i, false));
                Part(rig, "HairUnderHat" + i, CharacterPartGroup.HairUnderHat, i, s => CharacterHair.Build(s, i, true));
            }
            for (int i = 1; i <= 2; i++) Part(rig, "Beard" + i, CharacterPartGroup.Beard, i, s => CharacterHair.BuildBeard(s, i));
            for (int i = 0; i < CharacterClothes.shirtStyles; i++) Part(rig, "Shirt" + i, CharacterPartGroup.Shirt, i, s => CharacterClothes.BuildShirt(s, i));
            for (int i = 0; i < CharacterClothes.pantsStyles; i++) Part(rig, "Pants" + i, CharacterPartGroup.Pants, i, s => CharacterClothes.BuildPants(s, i));
            for (int i = 0; i < CharacterClothes.vestStyles; i++) Part(rig, "Vest" + i, CharacterPartGroup.Vest, i, s => CharacterClothes.BuildVest(s, i));
            for (int i = 0; i < CharacterClothes.backpackStyles; i++) Part(rig, "Backpack" + i, CharacterPartGroup.Backpack, i, s => CharacterClothes.BuildBackpack(s, i));
            for (int i = 0; i < CharacterHeadwear.hatStyles; i++) Part(rig, "Hat" + i, CharacterPartGroup.Hat, i, s => CharacterHeadwear.BuildHat(s, i));
            for (int i = 0; i < CharacterHeadwear.glassesStyles; i++) Part(rig, "Glasses" + i, CharacterPartGroup.Glasses, i, s => CharacterHeadwear.BuildGlasses(s, i));
            for (int i = 0; i < CharacterHeadwear.maskStyles; i++) Part(rig, "Mask" + i, CharacterPartGroup.Mask, i, s => CharacterHeadwear.BuildMask(s, i));
            CharacterModel model = root.AddComponent<CharacterModel>();
            Transform[] b = rig.bones;
            model.rig = b[CharacterBody.rig];
            model.hips = b[CharacterBody.hips];
            model.torso = b[CharacterBody.torso];
            model.head = b[CharacterBody.head];
            model.eyes = b[CharacterBody.eyes];
            model.ponytail = b[CharacterBody.ponytail];
            model.armLeft = b[CharacterBody.armLeft];
            model.forearmLeft = b[CharacterBody.forearmLeft];
            model.handLeft = b[CharacterBody.handLeft];
            model.armRight = b[CharacterBody.armRight];
            model.forearmRight = b[CharacterBody.forearmRight];
            model.handRight = b[CharacterBody.handRight];
            model.legLeft = b[CharacterBody.legLeft];
            model.shinLeft = b[CharacterBody.shinLeft];
            model.footLeft = b[CharacterBody.footLeft];
            model.legRight = b[CharacterBody.legRight];
            model.shinRight = b[CharacterBody.shinRight];
            model.footRight = b[CharacterBody.footRight];
            model.ankleHeight = 0.09f;
            model.handLength = 0.066f;
            model.heldMaterial = lit;
            BuildHeld(rig, model);
            BuildRelic(rig, model);
            BuildFlashlight(rig, model);
            model.parts = rig.parts.ToArray();
            if (layer == 0) Summary(rig);
            return model;
        }

        static void Summary(Rig r)
        {
            var builder = new System.Text.StringBuilder("[Builder] Personagem:");
            foreach (CharacterPart part in r.parts)
            {
                var skinned = part.renderer as SkinnedMeshRenderer;
                if (skinned == null || skinned.sharedMesh == null) continue;
                builder.Append(' ').Append(skinned.name.Replace("Character", "")).Append('=').Append(skinned.sharedMesh.triangles.Length / 3);
            }
            Debug.Log(builder.ToString());
        }

        public static void AddGear(CharacterModel model, string name, int kind, Material lit)
        {
            Transform[] bones = BonesOf(model);
            var sculpt = new Sculpt();
            CharacterClothes.BuildGear(sculpt, kind);
            Mesh mesh = SaveSkinned(sculpt.ToMesh(name, CharacterBody.Bindposes(), true, creaseAngle), AssetPaths.meshes + "/Enemies/" + name + ".asset");
            SkinnedMeshRenderer renderer = AddSkinned(model.transform, name, mesh, bones, lit, model.gameObject.layer);
            var parts = new List<CharacterPart>(model.parts) { new CharacterPart { renderer = renderer, group = CharacterPartGroup.Gear, variant = 0, look = true } };
            model.parts = parts.ToArray();
        }

        static Transform[] BonesOf(CharacterModel model)
        {
            var bones = new Transform[CharacterBody.boneCount];
            bones[CharacterBody.rig] = model.rig;
            bones[CharacterBody.hips] = model.hips;
            bones[CharacterBody.torso] = model.torso;
            bones[CharacterBody.head] = model.head;
            bones[CharacterBody.eyes] = model.eyes;
            bones[CharacterBody.ponytail] = model.ponytail;
            bones[CharacterBody.armLeft] = model.armLeft;
            bones[CharacterBody.forearmLeft] = model.forearmLeft;
            bones[CharacterBody.handLeft] = model.handLeft;
            bones[CharacterBody.armRight] = model.armRight;
            bones[CharacterBody.forearmRight] = model.forearmRight;
            bones[CharacterBody.handRight] = model.handRight;
            bones[CharacterBody.legLeft] = model.legLeft;
            bones[CharacterBody.shinLeft] = model.shinLeft;
            bones[CharacterBody.footLeft] = model.footLeft;
            bones[CharacterBody.legRight] = model.legRight;
            bones[CharacterBody.shinRight] = model.shinRight;
            bones[CharacterBody.footRight] = model.footRight;
            return bones;
        }

        static void CreateBones(Rig r)
        {
            for (int i = 0; i < CharacterBody.boneCount; i++)
            {
                int parent = CharacterBody.boneParents[i];
                GameObject go = BuildKit.NewObject(CharacterBody.boneNames[i], parent >= 0 ? r.bones[parent] : r.root, r.layer);
                go.transform.localPosition = CharacterBody.boneLocal[i];
                r.bones[i] = go.transform;
            }
        }

        static void Part(Rig r, string name, CharacterPartGroup group, int variant, System.Action<Sculpt> build)
        {
            var sculpt = new Sculpt();
            build(sculpt);
            if (sculpt.triangleCount == 0) return;
            string assetName = "Character" + name;
            Mesh mesh = SaveSkinned(sculpt.ToMesh(assetName, r.bindposes, true, creaseAngle), meshFolder + "/" + assetName + ".asset");
            SkinnedMeshRenderer renderer = AddSkinned(r.root, assetName, mesh, r.bones, r.lit, r.layer);
            r.parts.Add(new CharacterPart { renderer = renderer, group = group, variant = (byte)variant, look = true });
        }

        static SkinnedMeshRenderer AddSkinned(Transform parent, string name, Mesh mesh, Transform[] bones, Material material, int layer)
        {
            GameObject go = BuildKit.NewObject(name, parent, layer);
            var skinned = go.AddComponent<SkinnedMeshRenderer>();
            skinned.sharedMesh = mesh;
            skinned.bones = bones;
            skinned.rootBone = bones[CharacterBody.rig];
            skinned.quality = SkinQuality.Bone4;
            skinned.updateWhenOffscreen = false;
            skinned.skinnedMotionVectors = false;
            skinned.localBounds = partBounds;
            skinned.sharedMaterial = material;
            skinned.shadowCastingMode = ShadowCastingMode.On;
            skinned.receiveShadows = true;
            return skinned;
        }

        static void BuildHeld(Rig r, CharacterModel model)
        {
            GameObject holdObject = BuildKit.NewObject("HoldPoint", r.bones[CharacterBody.torso], r.layer);
            holdObject.transform.localPosition = new Vector3(0.25f, 0.1f, 0.3f);
            GameObject held = BuildKit.NewObject("HeldItem", holdObject.transform, r.layer);
            held.AddComponent<MeshFilter>();
            var renderer = held.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = r.lit;
            renderer.shadowCastingMode = ShadowCastingMode.On;
            renderer.receiveShadows = true;
            renderer.enabled = false;
            model.holdPoint = holdObject.transform;
            model.heldFilter = held.GetComponent<MeshFilter>();
            model.heldRenderer = renderer;
        }

        static void BuildRelic(Rig r, CharacterModel model)
        {
            GameObject anchor = BuildKit.NewObject("Relic", r.bones[CharacterBody.rig], r.layer);
            anchor.transform.localPosition = new Vector3(0.42f, 2.02f, 0f);
            var kit = new MeshKit();
            kit.Box(Vector3.zero, Quaternion.Euler(45f, 0f, 45f), new Vector3(0.12f, 0.12f, 0.12f), Swatch.LichGlow);
            kit.Box(Vector3.zero, Quaternion.Euler(0f, 45f, 0f), new Vector3(0.08f, 0.16f, 0.08f), Swatch.Gold);
            Mesh mesh = BuildKit.SaveMesh(kit, meshFolder + "/RelicOrb.asset");
            GameObject orb = BuildKit.NewObject("RelicOrb", anchor.transform, r.layer);
            MeshRenderer renderer = BuildKit.AddMesh(orb, mesh, r.glow != null ? r.glow : r.lit, false);
            renderer.enabled = false;
            r.parts.Add(new CharacterPart { renderer = renderer, group = CharacterPartGroup.Relic, variant = 0, look = false });
            model.relicAnchor = anchor.transform;
        }

        static void BuildFlashlight(Rig r, CharacterModel model)
        {
            GameObject go = BuildKit.NewObject("Flashlight", r.bones[CharacterBody.head], r.layer);
            go.transform.localPosition = new Vector3(0.07f, 0.29f, 0.25f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.range = 46f;
            light.spotAngle = 70f;
            light.innerSpotAngle = 28f;
            light.intensity = 20f;
            light.color = new Color(1f, 0.95f, 0.82f, 1f);
            light.shadows = LightShadows.Hard;
            light.shadowNearPlane = 1f;
            light.enabled = false;
            model.flashlight = light;
            var lensKit = new MeshKit();
            lensKit.Box(Vector3.zero, new Vector3(0.07f, 0.07f, 0.025f), Swatch.Flash);
            GameObject lens = BuildKit.NewObject("Lente", go.transform, r.layer);
            MeshRenderer lensRenderer = BuildKit.AddMesh(lens, BuildKit.SaveMesh(lensKit, meshFolder + "/LanternaLente.asset"), r.glow != null ? r.glow : r.lit, false);
            lensRenderer.enabled = false;
            var beam = go.AddComponent<FlashlightBeam>();
            beam.beam = light;
            beam.lens = lensRenderer;
        }

        public static Mesh SaveSkinned(Mesh mesh, string path)
        {
            BuildKit.EnsureParentFolder(path);
            mesh.name = System.IO.Path.GetFileNameWithoutExtension(path);
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }
            existing.Clear();
            existing.indexFormat = mesh.indexFormat;
            existing.SetVertices(mesh.vertices);
            existing.SetNormals(mesh.normals);
            existing.SetUVs(0, mesh.uv);
            existing.subMeshCount = 1;
            existing.SetTriangles(mesh.triangles, 0);
            existing.boneWeights = mesh.boneWeights;
            existing.bindposes = mesh.bindposes;
            existing.RecalculateBounds();
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
            return existing;
        }
    }
}
