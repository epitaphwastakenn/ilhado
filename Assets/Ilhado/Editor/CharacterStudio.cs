using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class CharacterStudio
    {
        sealed class Doll
        {
            public GameObject root;
            public Transform[] bones;
            public readonly List<SkinnedMeshRenderer> skins = new List<SkinnedMeshRenderer>();
            public readonly List<MeshFilter> baked = new List<MeshFilter>();
        }

        sealed class Look
        {
            public Color skin = CharacterProfile.skinTones[2];
            public Color hair = CharacterProfile.hairColors[1];
            public Color eyes = CharacterProfile.eyeColors[0];
            public Color shirt = Color.clear;
            public int shirtStyle = -1;
            public Color pants = Color.clear;
            public int pantsStyle = -1;
            public Color vest = Color.gray;
            public Color backpack = Color.gray;
            public Color hat = Color.gray;
            public Color glasses = Color.black;
            public Color mask = Color.gray;
        }

        static readonly List<Doll> dolls = new List<Doll>();
        static Material baseMaterial;
        static bool smooth = true;

        public static void RenderFromCommandLine()
        {
            string folder = Arg("-studioOut", Path.GetFullPath("Temp/CharacterStudio"));
            smooth = Arg("-studioFlat", "0") == "0";
            Directory.CreateDirectory(folder);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            baseMaterial = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteLitMaterial);
            dolls.Clear();
            Camera view = Stage();
            BodyShots(view, folder);
            Clear();
            HairShots(view, folder);
            Clear();
            FaceShots(view, folder);
            Clear();
            WardrobeShots(view, folder);
            Debug.Log("[Studio] ok " + folder);
        }

        static Camera Stage()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.58f, 0.62f, 0.7f);
            var cameraObject = new GameObject("Camera");
            var view = cameraObject.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0.36f, 0.42f, 0.48f);
            view.fieldOfView = 30f;
            view.nearClipPlane = 0.05f;
            cameraObject.AddComponent<UniversalAdditionalCameraData>();
            return view;
        }

        static void Clear()
        {
            foreach (Doll doll in dolls) Object.DestroyImmediate(doll.root);
            dolls.Clear();
        }

        static void BodyShots(Camera view, string folder)
        {
            Sculpt body = Part(CharacterBody.Build);
            var dressed = new Look { shirt = Palette.ColorOf(Swatch.ClothYellow), shirtStyle = 0, pants = Palette.ColorOf(Swatch.Denim), pantsStyle = 0, eyes = CharacterProfile.eyeColors[1] };
            Doll doll = MakeDoll(Vector3.zero, 0f, dressed, body, Part(s => CharacterFace.Build(s, 1)), Part(s => CharacterHair.Build(s, 1, false)));
            Shoot(view, folder, "a_frente", new Vector3(0f, 1.05f, 4.3f), new Vector3(0f, 0.93f, 0f), 600, 800);
            Shoot(view, folder, "b_tres_quartos", new Vector3(2.7f, 1.5f, 3.3f), new Vector3(0f, 0.95f, 0f), 600, 800);
            Shoot(view, folder, "c_lado", new Vector3(4.3f, 1.05f, 0f), new Vector3(0f, 0.93f, 0f), 600, 800);
            Shoot(view, folder, "d_costas", new Vector3(-1.8f, 1.4f, -3.9f), new Vector3(0f, 0.95f, 0f), 600, 800);
            Pose(doll.bones, 1f);
            Shoot(view, folder, "e_pose", new Vector3(2.2f, 1.4f, 3.6f), new Vector3(0f, 0.95f, 0f), 600, 800);
            Clear();
            var naked = new Look { skin = CharacterProfile.skinTones[4], hair = CharacterProfile.hairColors[0] };
            MakeDoll(Vector3.zero, 0f, naked, body, Part(s => CharacterFace.Build(s, 0)), Part(s => CharacterHair.Build(s, 3, false)));
            Shoot(view, folder, "f_pelado", new Vector3(2.7f, 1.5f, 3.3f), new Vector3(0f, 0.95f, 0f), 600, 800);
            Shoot(view, folder, "g_pelado_costas", new Vector3(-2.7f, 1.5f, -3.3f), new Vector3(0f, 0.95f, 0f), 600, 800);
        }

        static void HairShots(Camera view, string folder)
        {
            Sculpt body = Part(CharacterBody.Build);
            Color[] hair = { CharacterProfile.hairColors[0], CharacterProfile.hairColors[1], CharacterProfile.hairColors[3], CharacterProfile.hairColors[4], CharacterProfile.hairColors[2], CharacterProfile.hairColors[0] };
            for (int style = 0; style < CharacterHair.styleCount; style++)
            {
                int captured = style;
                var look = new Look { hair = hair[style], skin = CharacterProfile.skinTones[style % 6], eyes = CharacterProfile.eyeColors[style % 4] };
                MakeDoll(new Vector3((style - 2.5f) * 0.72f, 0f, 0f), 0f, look, body, Part(s => CharacterFace.Build(s, captured % 3)), Part(s => CharacterHair.Build(s, captured, false)));
            }
            Shoot(view, folder, "h_cabelos_frente", new Vector3(0.4f, 1.72f, 4.6f), new Vector3(0f, 1.5f, 0f), 1400, 500);
            Shoot(view, folder, "i_cabelos_costas", new Vector3(-0.8f, 1.95f, -4.4f), new Vector3(0f, 1.5f, 0f), 1400, 500);
            Clear();
            for (int style = 0; style < CharacterHair.styleCount; style++)
            {
                int captured = style;
                var look = new Look { hair = hair[style] };
                MakeDoll(new Vector3((style - 2.5f) * 0.72f, 0f, 0f), 0f, look, body, Part(s => CharacterFace.Build(s, 0)), Part(s => CharacterHair.Build(s, captured, true)));
            }
            Shoot(view, folder, "j_cabelos_chapeu", new Vector3(1.8f, 2.0f, 5.8f), new Vector3(0f, 1.55f, 0f), 1200, 500);
        }

        static void FaceShots(Camera view, string folder)
        {
            Sculpt body = Part(CharacterBody.Build);
            for (int face = 0; face < 3; face++)
            {
                int captured = face;
                var look = new Look { skin = CharacterProfile.skinTones[face * 2], eyes = CharacterProfile.eyeColors[face + 1], hair = CharacterProfile.hairColors[face + 2] };
                MakeDoll(new Vector3((face - 1f) * 0.62f, 0f, 0f), 0f, look, body, Part(s => CharacterFace.Build(s, captured)), Part(s => CharacterHair.BuildBeard(s, captured)), Part(s => CharacterHair.Build(s, 1, false)));
            }
            Shoot(view, folder, "k_rostos", new Vector3(0.25f, 1.62f, 3.1f), new Vector3(0f, 1.58f, 0f), 1200, 500);
            Shoot(view, folder, "l_rostos_lado", new Vector3(2.4f, 1.7f, 2.2f), new Vector3(0f, 1.58f, 0f), 1200, 500);
        }

        static void WardrobeShots(Camera view, string folder)
        {
            Sculpt body = Part(CharacterBody.Build);
            Color C(Swatch swatch) => Palette.ColorOf(swatch);
            var looks = new[]
            {
                new Look { shirt = C(Swatch.ClothYellow), shirtStyle = 0, pants = C(Swatch.Denim), pantsStyle = 0, hat = C(Swatch.ClothBlue), backpack = C(Swatch.ClothRed), glasses = C(Swatch.ClothBlack), skin = CharacterProfile.skinTones[1], hair = CharacterProfile.hairColors[3] },
                new Look { shirt = C(Swatch.Leather), shirtStyle = 1, pants = C(Swatch.ClothKhaki), pantsStyle = 2, vest = C(Swatch.ClothOlive), hat = C(Swatch.ClothOlive), backpack = C(Swatch.ClothOlive), mask = C(Swatch.ClothOlive), skin = CharacterProfile.skinTones[3] },
                new Look { shirt = C(Swatch.ClothGray), shirtStyle = 2, pants = C(Swatch.ClothBlue), pantsStyle = 1, hat = C(Swatch.ClothNavy), mask = C(Swatch.ClothRed), backpack = C(Swatch.ClothOrange), skin = CharacterProfile.skinTones[5], hair = CharacterProfile.hairColors[0] },
                new Look { shirt = C(Swatch.ClothWhite), shirtStyle = 0, pants = C(Swatch.Denim), pantsStyle = 0, vest = C(Swatch.ClothNavy), hat = C(Swatch.Leather), glasses = C(Swatch.ClothBlack), skin = CharacterProfile.skinTones[2], hair = CharacterProfile.hairColors[2] },
                new Look { shirt = C(Swatch.ClothOlive), shirtStyle = 1, pants = C(Swatch.ClothKhaki), pantsStyle = 2, hat = C(Swatch.ClothBrown), backpack = C(Swatch.Leather), skin = CharacterProfile.skinTones[0], hair = CharacterProfile.hairColors[4] },
                new Look { shirt = C(Swatch.ClothWhite), shirtStyle = 0, pants = C(Swatch.ClothNavy), pantsStyle = 1, mask = C(Swatch.ClothRed), hat = C(Swatch.ClothBlack), skin = CharacterProfile.skinTones[4], hair = CharacterProfile.hairColors[0] }
            };
            var outfits = new System.Action<Sculpt>[][]
            {
                new System.Action<Sculpt>[] { s => CharacterClothes.BuildShirt(s, 0), s => CharacterClothes.BuildPants(s, 0), s => CharacterHeadwear.BuildHat(s, 0), s => CharacterHeadwear.BuildGlasses(s, 0), s => CharacterClothes.BuildBackpack(s, 0), s => CharacterHair.Build(s, 1, true), s => CharacterFace.Build(s, 1) },
                new System.Action<Sculpt>[] { s => CharacterClothes.BuildShirt(s, 1), s => CharacterClothes.BuildPants(s, 2), s => CharacterClothes.BuildVest(s, 0), s => CharacterHeadwear.BuildHat(s, 2), s => CharacterHeadwear.BuildMask(s, 1), s => CharacterClothes.BuildBackpack(s, 1), s => CharacterFace.Build(s, 0) },
                new System.Action<Sculpt>[] { s => CharacterClothes.BuildShirt(s, 2), s => CharacterClothes.BuildPants(s, 1), s => CharacterHeadwear.BuildHat(s, 1), s => CharacterHeadwear.BuildMask(s, 0), s => CharacterClothes.BuildBackpack(s, 2), s => CharacterHair.Build(s, 3, true), s => CharacterFace.Build(s, 0) },
                new System.Action<Sculpt>[] { s => CharacterClothes.BuildShirt(s, 0), s => CharacterClothes.BuildPants(s, 0), s => CharacterClothes.BuildVest(s, 1), s => CharacterHeadwear.BuildHat(s, 3), s => CharacterHeadwear.BuildGlasses(s, 1), s => CharacterHair.Build(s, 4, true), s => CharacterFace.Build(s, 2), s => CharacterHair.BuildBeard(s, 1) },
                new System.Action<Sculpt>[] { s => CharacterClothes.BuildShirt(s, 1), s => CharacterClothes.BuildPants(s, 2), s => CharacterHeadwear.BuildHat(s, 4), s => CharacterClothes.BuildGear(s, 1), s => CharacterHair.Build(s, 5, true), s => CharacterFace.Build(s, 2), s => CharacterHair.BuildBeard(s, 2) },
                new System.Action<Sculpt>[] { s => CharacterClothes.BuildShirt(s, 0), s => CharacterClothes.BuildPants(s, 1), s => CharacterHeadwear.BuildMask(s, 0), s => CharacterClothes.BuildGear(s, 0), s => CharacterHair.Build(s, 1, false), s => CharacterFace.Build(s, 2), s => CharacterHair.BuildBeard(s, 1) }
            };
            for (int i = 0; i < looks.Length; i++)
            {
                var parts = new List<Sculpt> { body };
                foreach (System.Action<Sculpt> build in outfits[i]) parts.Add(Part(build));
                MakeDoll(new Vector3((i - 2.5f) * 0.85f, 0f, 0f), 0f, looks[i], parts.ToArray());
            }
            Shoot(view, folder, "m_roupas_frente", new Vector3(0.8f, 1.5f, 7.4f), new Vector3(0f, 0.98f, 0f), 1600, 700);
            Shoot(view, folder, "n_roupas_costas", new Vector3(-1.4f, 1.7f, -7.2f), new Vector3(0f, 0.98f, 0f), 1600, 700);
            Shoot(view, folder, "o_roupas_perto", new Vector3(-0.9f, 1.55f, 3.4f), new Vector3(-1.2f, 1.25f, 0f), 1600, 700);
            Shoot(view, folder, "p_roupas_perto2", new Vector3(1.5f, 1.55f, 3.4f), new Vector3(1.3f, 1.25f, 0f), 1600, 700);
        }

        static Sculpt Part(System.Action<Sculpt> build)
        {
            var sculpt = new Sculpt();
            build(sculpt);
            return sculpt;
        }

        static Doll MakeDoll(Vector3 position, float yaw, Look look, params Sculpt[] parts)
        {
            var doll = new Doll { root = new GameObject("Doll") };
            doll.root.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            doll.bones = CreateBones(doll.root.transform);
            var material = new Material(baseMaterial) { mainTexture = LookTexture(look) };
            Matrix4x4[] bindposes = CharacterBody.Bindposes();
            foreach (Sculpt part in parts)
            {
                if (part.triangleCount == 0) continue;
                var go = new GameObject("Part");
                go.transform.SetParent(doll.root.transform, false);
                var skinned = go.AddComponent<SkinnedMeshRenderer>();
                skinned.sharedMesh = part.ToMesh("Part", bindposes, smooth, 50f);
                skinned.bones = doll.bones;
                skinned.rootBone = doll.bones[0];
                skinned.quality = SkinQuality.Bone4;
                skinned.sharedMaterial = material;
                skinned.enabled = false;
                var bakedObject = new GameObject("Baked");
                bakedObject.transform.SetParent(doll.root.transform, false);
                var filter = bakedObject.AddComponent<MeshFilter>();
                filter.sharedMesh = new Mesh();
                bakedObject.AddComponent<MeshRenderer>().sharedMaterial = material;
                skinned.BakeMesh(filter.sharedMesh);
                doll.skins.Add(skinned);
                doll.baked.Add(filter);
            }
            dolls.Add(doll);
            return doll;
        }

        static Transform[] CreateBones(Transform root)
        {
            var bones = new Transform[CharacterBody.boneCount];
            for (int i = 0; i < CharacterBody.boneCount; i++)
            {
                var go = new GameObject(CharacterBody.boneNames[i]);
                int parent = CharacterBody.boneParents[i];
                go.transform.SetParent(parent >= 0 ? bones[parent] : root, false);
                go.transform.localPosition = CharacterBody.boneLocal[i];
                bones[i] = go.transform;
            }
            return bones;
        }

        static void Pose(Transform[] bones, float amount)
        {
            bones[CharacterBody.armRight].localRotation = Quaternion.Euler(-70f * amount, 0f, 15f * amount);
            bones[CharacterBody.forearmRight].localRotation = Quaternion.Euler(-80f * amount, 0f, 0f);
            bones[CharacterBody.armLeft].localRotation = Quaternion.Euler(30f * amount, 0f, -25f * amount);
            bones[CharacterBody.forearmLeft].localRotation = Quaternion.Euler(-35f * amount, 0f, 0f);
            bones[CharacterBody.legRight].localRotation = Quaternion.Euler(-45f * amount, 0f, 0f);
            bones[CharacterBody.shinRight].localRotation = Quaternion.Euler(70f * amount, 0f, 0f);
            bones[CharacterBody.legLeft].localRotation = Quaternion.Euler(20f * amount, 0f, 0f);
            bones[CharacterBody.head].localRotation = Quaternion.Euler(25f * amount, 20f * amount, 0f);
            bones[CharacterBody.torso].localRotation = Quaternion.Euler(8f * amount, -15f * amount, 0f);
        }

        static Texture2D LookTexture(Look look)
        {
            var colors = new Color32[CharacterLook.slotCount];
            for (int i = 0; i < colors.Length; i++) colors[i] = new Color32(255, 0, 255, 255);
            CharacterLook.FillFixed(colors);
            bool shirt = look.shirtStyle >= 0;
            bool pants = look.pantsStyle >= 0;
            Color skin = look.skin;
            colors[CharacterLook.skin] = skin;
            colors[CharacterLook.skinShade] = CharacterLook.Shade(skin, 0.86f);
            colors[CharacterLook.lip] = CharacterLook.Shade(skin, 0.8f);
            colors[CharacterLook.iris] = look.eyes;
            colors[CharacterLook.hair] = look.hair;
            colors[CharacterLook.hairShade] = CharacterLook.Shade(look.hair, 0.78f);
            colors[CharacterLook.brow] = CharacterLook.Shade(look.hair, 0.85f);
            colors[CharacterLook.shirt] = look.shirt;
            colors[CharacterLook.shirtTrim] = CharacterLook.Shade(look.shirt, 0.8f);
            colors[CharacterLook.pants] = look.pants;
            colors[CharacterLook.pantsTrim] = CharacterLook.Shade(look.pants, 0.8f);
            colors[CharacterLook.shirtDark] = CharacterLook.Shade(look.shirt, 0.62f);
            colors[CharacterLook.pantsDark] = CharacterLook.Shade(look.pants, 0.62f);
            colors[CharacterLook.vest] = look.vest;
            colors[CharacterLook.vestTrim] = CharacterLook.Shade(look.vest, 0.78f);
            colors[CharacterLook.backpack] = look.backpack;
            colors[CharacterLook.backpackTrim] = CharacterLook.Shade(look.backpack, 0.78f);
            colors[CharacterLook.hat] = look.hat;
            colors[CharacterLook.hatTrim] = CharacterLook.Shade(look.hat, 0.78f);
            colors[CharacterLook.glasses] = look.glasses;
            colors[CharacterLook.glassesTrim] = CharacterLook.Shade(look.glasses, 0.78f);
            colors[CharacterLook.mask] = look.mask;
            colors[CharacterLook.maskTrim] = CharacterLook.Shade(look.mask, 0.78f);
            colors[CharacterLook.torso] = shirt ? look.shirt : skin;
            colors[CharacterLook.upperArmTop] = shirt ? look.shirt : skin;
            colors[CharacterLook.upperArmLow] = shirt && look.shirtStyle > 0 ? look.shirt : skin;
            colors[CharacterLook.forearm] = shirt && look.shirtStyle > 0 ? look.shirt : skin;
            colors[CharacterLook.waistBand] = pants ? look.pants : Palette.ColorOf(Swatch.CharUnderwearBand);
            colors[CharacterLook.pelvis] = pants ? look.pants : Palette.ColorOf(Swatch.CharUnderwear);
            colors[CharacterLook.thighTop] = pants ? look.pants : Palette.ColorOf(Swatch.CharUnderwear);
            colors[CharacterLook.thighMid] = pants ? look.pants : skin;
            colors[CharacterLook.legLow] = pants && look.pantsStyle != 1 ? look.pants : skin;
            colors[CharacterLook.shin] = pants && look.pantsStyle != 1 ? look.pants : skin;
            var texture = new Texture2D(CharacterLook.size, CharacterLook.size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(colors);
            texture.Apply(false, false);
            return texture;
        }

        static void Shoot(
            Camera view,
            string folder,
            string name,
            Vector3 position,
            Vector3 target,
            int width,
            int height
        )
        {
            foreach (Doll doll in dolls)
            {
                for (int i = 0; i < doll.skins.Count; i++)
                {
                    doll.skins[i].BakeMesh(doll.baked[i].sharedMesh);
                }
            }
            view.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            var texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            view.targetTexture = texture;
            view.Render();
            view.Render();
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = texture;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            RenderTexture.active = previous;
            File.WriteAllBytes(Path.Combine(folder, name + ".png"), image.EncodeToPNG());
            view.targetTexture = null;
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(image);
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }
    }
}
