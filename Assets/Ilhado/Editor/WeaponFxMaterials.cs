using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class WeaponFxMaterials
    {
        public const string folder = AssetPaths.materials + "/Fx";
        public const string textureFolder = AssetPaths.art + "/Fx";
        public const string meshFolder = AssetPaths.meshes + "/Fx";
        const string particleShader = "Universal Render Pipeline/Particles/Unlit";

        static Material additive;
        static Material glow;
        static Material tracerGlow;
        static Material tracerCore;
        static Material decal;
        static Material halo;
        static Material trail;
        static Material smoke;
        static Mesh brass;
        static Mesh hull;
        static Mesh quad;

        public static void Reset()
        {
            additive = null;
            glow = null;
            tracerGlow = null;
            tracerCore = null;
            decal = null;
            halo = null;
            trail = null;
            smoke = null;
            brass = null;
            hull = null;
            quad = null;
        }

        public static Material Additive()
        {
            if (additive == null) additive = Save(Particle("FxAdditive", null, new Color(1.8f, 1.8f, 1.8f, 1f), true), "FxAdditive");
            return additive;
        }

        public static Material Glow()
        {
            if (glow == null) glow = Save(Particle("FxGlow", DotTexture(), new Color(3f, 3f, 3f, 1f), true), "FxGlow");
            return glow;
        }

        public static Material TracerGlow()
        {
            if (tracerGlow == null) tracerGlow = Save(Particle("TracerGlow", LineTexture("TracerGlowLine", 0.36f, 0.08f), new Color(1.1f, 1.1f, 1.1f, 1f), false), "TracerGlow");
            return tracerGlow;
        }

        public static Material TracerCore()
        {
            if (tracerCore == null) tracerCore = Save(Particle("TracerCore", LineTexture("TracerCoreLine", 0.16f, 0.3f), new Color(1.25f, 1.25f, 1.25f, 1f), false), "TracerCore");
            return tracerCore;
        }

        public static Material BladeHalo()
        {
            if (halo == null) halo = Save(Particle("LaminaHalo", LineTexture("LaminaHaloLinha", 0.36f, 0.06f), new Color(1.35f, 1.35f, 1.35f, 1f), false), "LaminaHalo");
            return halo;
        }

        public static Material BladeTrail()
        {
            if (trail == null) trail = Save(Particle("LaminaRastro", null, new Color(1.3f, 1.3f, 1.3f, 1f), false), "LaminaRastro");
            return trail;
        }

        public static Material Smoke()
        {
            if (smoke == null) smoke = Save(Particle("FxSmoke", DotTexture(), new Color(1f, 1f, 1f, 1f), false), "FxSmoke");
            return smoke;
        }

        public static Material Decal()
        {
            if (decal == null)
            {
                Material material = Particle("BulletHole", HoleTexture(), Color.white, false);
                material.renderQueue = (int)RenderQueue.Transparent - 50;
                decal = Save(material, "BulletHole");
            }
            return decal;
        }

        public static Mesh BrassMesh()
        {
            if (brass != null) return brass;
            var kit = new MeshKit();
            kit.Prism(new Vector3(0f, -0.0135f, 0f), 0.0058f, 0.0058f, 0.004f, 8, Swatch.BrassDark);
            kit.Prism(new Vector3(0f, -0.0095f, 0f), 0.0055f, 0.0055f, 0.019f, 8, Swatch.Brass);
            kit.Prism(new Vector3(0f, 0.0095f, 0f), 0.0055f, 0.0042f, 0.004f, 8, Swatch.Brass);
            brass = BuildKit.SaveMesh(kit, meshFolder + "/Brass.asset");
            return brass;
        }

        public static Mesh HullMesh()
        {
            if (hull != null) return hull;
            var kit = new MeshKit();
            kit.Prism(new Vector3(0f, -0.033f, 0f), 0.0105f, 0.0105f, 0.014f, 8, Swatch.Gold);
            kit.Prism(new Vector3(0f, -0.019f, 0f), 0.0098f, 0.0098f, 0.05f, 8, Swatch.HullRed);
            hull = BuildKit.SaveMesh(kit, meshFolder + "/Hull.asset");
            return hull;
        }

        public static Mesh QuadMesh()
        {
            if (quad != null) return quad;
            var mesh = new Mesh { name = "DecalQuad" };
            mesh.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f) };
            mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) };
            mesh.normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward };
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateBounds();
            quad = BuildKit.SaveMesh(mesh, meshFolder + "/DecalQuad.asset");
            return quad;
        }

        static Material Save(Material material, string name) => BuildKit.SaveAsset(material, folder + "/" + name + ".mat");

        static Material Particle(string name, Texture2D texture, Color color, bool add)
        {
            Shader shader = Shader.Find(particleShader);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{particleShader}\" não encontrado para {name}.mat");
            var material = new Material(shader) { name = name };
            if (texture != null)
            {
                material.SetTexture("_BaseMap", texture);
                material.mainTexture = texture;
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", add ? 2f : 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)(add ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)(add ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.DisableKeyword("_ALPHAMODULATE_ON");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            material.DisableKeyword("_EMISSION");
            return material;
        }

        static Texture2D DotTexture()
        {
            const int size = 32;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f;
                    float dy = (y + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(Mathf.Exp(-r * r * 3.2f) - 0.04f) / 0.96f;
                    a *= Mathf.Clamp01((1f - r) * 6f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            return SaveTexture("FxDot", size, size, pixels);
        }

        static Texture2D LineTexture(string name, float sigma, float plateau)
        {
            const int width = 4;
            const int height = 32;
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                float v = Mathf.Abs((y + 0.5f) / height * 2f - 1f);
                float d = Mathf.Max(0f, v - plateau);
                float a = Mathf.Exp(-(d * d) / (2f * sigma * sigma));
                a = Mathf.Clamp01((a - 0.02f) / 0.98f);
                for (int x = 0; x < width; x++) pixels[y * width + x] = new Color(1f, 1f, 1f, a);
            }
            return SaveTexture(name, width, height, pixels);
        }

        static Texture2D HoleTexture()
        {
            const int size = 32;
            var pixels = new Color[size * size];
            var random = new System.Random(4711);
            float[] wobble = new float[12];
            for (int i = 0; i < wobble.Length; i++) wobble[i] = 0.85f + 0.3f * (float)random.NextDouble();
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f;
                    float dy = (y + 0.5f) / size * 2f - 1f;
                    float angle = (Mathf.Atan2(dy, dx) / (Mathf.PI * 2f) + 0.5f) * wobble.Length;
                    int a0 = Mathf.FloorToInt(angle) % wobble.Length;
                    int a1 = (a0 + 1) % wobble.Length;
                    float edge = Mathf.Lerp(wobble[a0], wobble[a1], angle - Mathf.Floor(angle));
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / edge;
                    Color color;
                    if (r < 0.28f) color = new Color(0f, 0f, 0f, 0.96f);
                    else if (r < 0.52f) color = new Color(0f, 0f, 0f, Mathf.Lerp(0.8f, 0.55f, (r - 0.28f) / 0.24f));
                    else if (r < 0.95f) color = new Color(0f, 0f, 0f, Mathf.Lerp(0.38f, 0f, (r - 0.52f) / 0.43f));
                    else color = new Color(0f, 0f, 0f, 0f);
                    pixels[y * size + x] = color;
                }
            }
            return SaveTexture("BulletHole", size, size, pixels);
        }

        static Texture2D SaveTexture(string name, int width, int height, Color[] pixels)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels(pixels);
            texture.Apply(false, false);
            string path = textureFolder + "/" + name + ".png";
            Texture2D saved = BuildKit.SavePng(texture, path, false, Vector4.zero);
            Object.DestroyImmediate(texture);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path) ?? saved;
        }
    }
}
