using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ArtBuilder
    {
        const string litShader = "Universal Render Pipeline/Lit";
        const string unlitShader = "Universal Render Pipeline/Unlit";
        const string particleShader = "Universal Render Pipeline/Particles/Unlit";
        const string skyboxShader = "Skybox/Procedural";

        public static void Run()
        {
            Texture2D palette = SavePalette();
            SaveSprite(CreateSolid(4, Color.white), AssetPaths.uiWhiteSprite, Vector4.zero);
            SaveSprite(CreatePanel(), AssetPaths.uiPanelSprite, new Vector4(2f, 2f, 2f, 2f));
            BuildKit.SaveAsset(CreatePaletteLit(palette), AssetPaths.paletteLitMaterial);
            BuildKit.SaveAsset(CreatePaletteGlow(palette), AssetPaths.paletteGlowMaterial);
            BuildKit.SaveAsset(CreatePaletteGlass(palette), AssetPaths.paletteGlassMaterial);
            BuildKit.SaveAsset(CreatePaletteUnlit(palette), AssetPaths.paletteUnlitMaterial);
            BuildKit.SaveAsset(CreateFlash(), AssetPaths.flashMaterial);
            BuildKit.SaveAsset(CreateWater(), AssetPaths.waterMaterial);
            BuildKit.SaveAsset(CreateParticle(), AssetPaths.particleMaterial);
            Material haze = NewMaterial(particleShader, "Haze");
            SetTransparent(haze, Color.white);
            BuildKit.SaveAsset(haze, AssetPaths.materials + "/Haze.mat");
            BuildKit.SaveAsset(CreateSkybox(), AssetPaths.skyboxMaterial);
            BuildKit.SaveAsset(CreateEyes(palette), AssetPaths.eyeMaterial);
            BuildKit.SaveAsset(CreateGhost("GhostValid", new Color(0.35f, 1f, 0.45f, 0.38f)), AssetPaths.ghostValidMaterial);
            BuildKit.SaveAsset(CreateGhost("GhostInvalid", new Color(1f, 0.3f, 0.25f, 0.38f)), AssetPaths.ghostInvalidMaterial);
            AssetDatabase.SaveAssets();
        }

        static Texture2D SavePalette()
        {
            Texture2D source = Palette.CreateTexture();
            BuildKit.SavePng(source, AssetPaths.paletteTexture, false, Vector4.zero);
            Object.DestroyImmediate(source);
            KeepExactSize(AssetPaths.paletteTexture);
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            if (palette == null) throw new System.InvalidOperationException($"[Builder] Falha ao gerar a paleta em {AssetPaths.paletteTexture}");
            return palette;
        }

        static void SaveSprite(Texture2D source, string path, Vector4 border)
        {
            BuildKit.SavePng(source, path, true, border);
            Object.DestroyImmediate(source);
            KeepExactSize(path);
            if (AssetDatabase.LoadAssetAtPath<Sprite>(path) == null) Debug.LogError($"[Builder] Sprite não foi gerado: {path}");
        }

        static void KeepExactSize(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null || importer.npotScale == TextureImporterNPOTScale.None) return;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
        }

        static Texture2D CreateSolid(int size, Color color)
        {
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            return CreateTexture(size, pixels);
        }

        static Texture2D CreatePanel()
        {
            const int size = 9;
            var fill = new Color(0.82f, 0.82f, 0.82f, 1f);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int ring = Mathf.Min(Mathf.Min(x, y), Mathf.Min(size - 1 - x, size - 1 - y));
                    pixels[y * size + x] = ring == 0 ? Color.black : ring == 1 ? Color.white : fill;
                }
            }
            return CreateTexture(size, pixels);
        }

        static Texture2D CreateTexture(int size, Color[] pixels)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            return texture;
        }

        static Material CreatePaletteLit(Texture2D palette) => SetupPaletteLit(NewMaterial(litShader, "PaletteLit"), palette);

        static Material CreatePaletteGlow(Texture2D palette)
        {
            Material material = SetupPaletteLit(NewMaterial(litShader, "PaletteGlow"), palette);
            material.SetTexture("_EmissionMap", palette);
            material.SetColor("_EmissionColor", new Color(1.6f, 1.6f, 1.6f, 1f));
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            return material;
        }

        static Material CreatePaletteGlass(Texture2D palette)
        {
            Material material = NewMaterial(unlitShader, "PaletteGlass");
            SetBaseMap(material, palette);
            SetTransparent(material, new Color(1f, 1f, 1f, 0.12f));
            return material;
        }

        static Material CreateEyes(Texture2D palette)
        {
            Material material = CreatePaletteGlow(palette);
            material.name = "OlhosNoite";
            material.SetColor("_EmissionColor", new Color(0.5f, 0.5f, 0.5f, 1f));
            return material;
        }

        static Material SetupPaletteLit(Material material, Texture2D palette)
        {
            SetBaseMap(material, palette);
            SetBaseColor(material, Color.white);
            material.SetFloat("_Smoothness", 0f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_SpecularHighlights", 0f);
            material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            material.SetFloat("_EnvironmentReflections", 0f);
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            material.enableInstancing = true;
            DisableEmission(material);
            return material;
        }

        static Material CreatePaletteUnlit(Texture2D palette)
        {
            Material material = NewMaterial(unlitShader, "PaletteUnlit");
            SetBaseMap(material, palette);
            SetBaseColor(material, Color.white);
            material.enableInstancing = true;
            return material;
        }

        static Material CreateFlash()
        {
            Material material = NewMaterial(unlitShader, "Flash");
            SetBaseColor(material, Color.white);
            return material;
        }

        static Material CreateWater()
        {
            Material material = NewMaterial(litShader, "Water");
            SetBaseColor(material, new Color(0.32f, 0.76f, 0.88f, 1f));
            material.SetFloat("_Smoothness", 0.55f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_SpecularHighlights", 1f);
            material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            material.SetFloat("_EnvironmentReflections", 0f);
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            DisableEmission(material);
            return material;
        }

        static Material CreateParticle()
        {
            Material material = NewMaterial(particleShader, "Particle");
            material.SetFloat("_Surface", 0f);
            material.SetFloat("_Cull", 0f);
            SetBaseColor(material, Color.white);
            DisableEmission(material);
            return material;
        }

        static Material CreateSkybox()
        {
            Material material = NewMaterial(skyboxShader, "Skybox");
            material.SetFloat("_SunDisk", 1f);
            material.DisableKeyword("_SUNDISK_NONE");
            material.EnableKeyword("_SUNDISK_SIMPLE");
            material.DisableKeyword("_SUNDISK_HIGH_QUALITY");
            material.SetFloat("_SunSize", 0.06f);
            material.SetFloat("_AtmosphereThickness", 0.9f);
            material.SetColor("_SkyTint", new Color(0.5f, 0.62f, 0.85f, 1f));
            material.SetColor("_GroundColor", new Color(0.38f, 0.42f, 0.45f, 1f));
            material.SetFloat("_Exposure", 1.25f);
            return material;
        }

        static Material CreateGhost(string materialName, Color color)
        {
            Material material = NewMaterial(unlitShader, materialName);
            SetTransparent(material, color);
            return material;
        }

        static void SetTransparent(Material material, Color color)
        {
            SetBaseColor(material, color);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        static Material NewMaterial(string shaderName, string materialName)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado (necessário para {materialName}.mat). Confira se o pacote URP está instalado e sem erros de compilação.");
            return new Material(shader) { name = materialName };
        }

        static void SetBaseMap(Material material, Texture texture)
        {
            material.SetTexture("_BaseMap", texture);
            material.mainTexture = texture;
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
        }

        static void SetBaseColor(Material material, Color color)
        {
            material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        }

        static void DisableEmission(Material material)
        {
            material.DisableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
        }
    }
}
