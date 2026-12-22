using System;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class ArsenalVfx
    {
        const string libraryPath = AssetPaths.root + "/Resources/" + ArsenalLibrary.resourcePath + ".asset";
        const string prefabs = WeaponVfx.vfxFolder + "/Arsenal";
        const int ribbonSteps = 220;

        static readonly Color violet = new Color(0.62f, 0.2f, 1f, 1f);
        static readonly Color orchid = new Color(0.86f, 0.56f, 1f, 1f);
        static readonly Color dusk = new Color(0.1f, 0.02f, 0.2f, 1f);
        static readonly Color spark = new Color(0.4f, 0.88f, 1f, 1f);
        static readonly Color frost = new Color(0.82f, 0.97f, 1f, 1f);
        static readonly Color blaze = new Color(1f, 0.56f, 0.16f, 1f);

        static Material ring;
        static Material soul;
        static Material brand;
        static Material gem;

        static Material Keep(Material material, string name)
        {
            material.name = name;
            return BuildKit.SaveAsset(material, WeaponFxMaterials.folder + "/" + name + ".mat");
        }

        static Material Create(string shaderName)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new InvalidOperationException("[Builder] Shader ausente: " + shaderName);
            return new Material(shader);
        }

        static Material Lamps(string name, float gloss, float level, params Swatch[] lit)
        {
            Texture2D map = Palette.CreateTexture();
            var pixels = new Color32[map.width * map.height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(0, 0, 0, 255);
            foreach (Swatch swatch in lit)
            {
                Vector2 uv = Palette.Uv(swatch);
                int left = Mathf.FloorToInt(uv.x * Palette.columns) * Palette.cellSize;
                int bottom = Mathf.FloorToInt(uv.y * Palette.rows) * Palette.cellSize;
                for (int i = 0; i < Palette.cellSize * Palette.cellSize; i++) pixels[(bottom + i / Palette.cellSize) * map.width + left + i % Palette.cellSize] = Palette.ColorOf(swatch);
            }
            map.SetPixels32(pixels);
            map.Apply();
            string path = WeaponFxMaterials.textureFolder + "/" + name + "Brilho.png";
            BuildKit.SavePng(map, path, false, Vector4.zero);
            UnityEngine.Object.DestroyImmediate(map);
            var material = new Material(BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial));
            material.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            material.SetColor("_EmissionColor", Color.white * level);
            if (gloss > 0f)
            {
                material.SetFloat("_Smoothness", gloss);
                material.SetFloat("_SpecularHighlights", 1f);
                material.DisableKeyword("_SPECULARHIGHLIGHTS_OFF");
            }
            return Keep(material, name);
        }

        public static Material StaffMaterial() => Lamps("Cajado", 0.62f, 1f, Swatch.Magic);

        public static Material RailMaterial() => Lamps("Railgun", 0.3f, 0.8f, Swatch.Xp, Swatch.Crystal);

        static Material BarrelMaterial() => Lamps("CanosGiratorios", 0.2f, 0f, Swatch.MetalPlateDark);

        static Material Ring()
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f;
                    float v = (y + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float edge = r < 0.84f ? Mathf.Exp(-(0.84f - r) * (0.84f - r) * 46f) : Mathf.Exp(-(r - 0.84f) * (r - 0.84f) * 420f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(edge * Mathf.Clamp01((1f - r) * 12f)) * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            string path = WeaponFxMaterials.textureFolder + "/FxAnel.png";
            BuildKit.SavePng(texture, path, false, Vector4.zero);
            UnityEngine.Object.DestroyImmediate(texture);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
            Material material = Create("Ilhado/FxGlow");
            material.SetTexture("_Map", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            material.SetFloat("_Intensity", 5f);
            material.SetFloat("_Cover", 0.35f);
            material.SetFloat("_Softness", 0f);
            return Keep(material, "FxAnel");
        }

        static Material Soul()
        {
            var material = new Material(FireMaterials.flame);
            material.SetFloat("_Cold", 1f);
            material.SetFloat("_GlowGain", 1.5f);
            material.SetFloat("_Smoke", 0.5f);
            return Keep(material, "FxChamaRoxa");
        }

        static Material Brand()
        {
            var material = new Material(FireMaterials.scorch);
            material.SetColor("_Brand", new Color(6.5f, 1.1f, 12f, 1f));
            material.SetColor("_Tint", new Color(0.02f, 0.012f, 0.03f, 1f));
            return Keep(material, "FxMarcaRoxa");
        }

        static Material Gem()
        {
            Material material = Create("Ilhado/FxGem");
            return Keep(material, "PedraDoJulgamento");
        }

        static Material Ribbon(string name, Color heart, Color body, Color aura, Action<Material> tune)
        {
            Material material = Create("Ilhado/FxBeam");
            material.SetColor("_Heart", heart);
            material.SetColor("_Body", body);
            material.SetColor("_Aura", aura);
            tune(material);
            return Keep(material, name);
        }

        static Mesh RibbonMesh()
        {
            var points = new Vector3[(ribbonSteps + 1) * 2];
            var order = new int[ribbonSteps * 6];
            for (int i = 0; i <= ribbonSteps; i++)
            {
                float t = i / (float)ribbonSteps;
                points[i * 2] = new Vector3(t, -1f, 0f);
                points[i * 2 + 1] = new Vector3(t, 1f, 0f);
                if (i == ribbonSteps) break;
                int k = i * 6;
                order[k] = i * 2;
                order[k + 1] = i * 2 + 1;
                order[k + 2] = i * 2 + 2;
                order[k + 3] = i * 2 + 2;
                order[k + 4] = i * 2 + 1;
                order[k + 5] = i * 2 + 3;
            }
            var mesh = new Mesh { vertices = points, normals = new Vector3[points.Length], uv = new Vector2[points.Length], triangles = order };
            return BuildKit.SaveMesh(mesh, WeaponFxMaterials.meshFolder + "/FitaDeEnergia.asset");
        }

        static Renderer RibbonOn(Transform parent, string name, Mesh mesh, Material material)
        {
            MeshRenderer renderer = BuildKit.AddMesh(BuildKit.NewObject(name, parent), mesh, material, false);
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.enabled = false;
            return renderer;
        }

        static Light Lamp(Transform parent, int layer, Vector3 position, Color color, float range, float intensity)
        {
            var lamp = BuildKit.NewObject("Luz", parent, layer).AddComponent<Light>();
            lamp.transform.localPosition = position;
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        static SoundLoop Voice(Transform parent, int layer, SfxId sound, float volume, bool flat)
        {
            var loop = BuildKit.NewObject("Som " + sound, parent, layer).AddComponent<SoundLoop>();
            loop.sound = sound;
            loop.volume = volume;
            loop.flat = flat;
            return loop;
        }

        static GameObject Burst(string name, float lifetime, int layer)
        {
            GameObject root = BuildKit.NewObject(name, null, layer);
            root.AddComponent<VfxPlayer>().lifetime = lifetime;
            return root;
        }

        static GameObject Save(GameObject root)
        {
            BuildKit.SetLayerRecursively(root, root.layer);
            return BuildKit.SavePrefab(root, prefabs + "/" + root.name + ".prefab");
        }

        static Gradient Fade(params (float time, float alpha)[] keys) => FxParticles.Alpha(keys);

        static AnimationCurve Curve(params (float time, float value)[] keys) => FxParticles.Curve(keys);

        static ParticleSystem Spread(ParticleSystem system, float dampen, float loss)
        {
            ParticleSystem.CollisionModule collision = system.collision;
            collision.dampen = dampen;
            collision.lifetimeLoss = loss;
            collision.radiusScale = 0.25f;
            return system;
        }

        static ParticleSystem Flat(ParticleSystem system)
        {
            var renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = WeaponFxMaterials.QuadMesh();
            renderer.alignment = ParticleSystemRenderSpace.Local;
            return system;
        }

        public static void Run()
        {
            if (FireMaterials.flame == null) FireMaterials.Run();
            ring = Ring();
            soul = Soul();
            brand = Brand();
            gem = Gem();
            Mesh ribbon = RibbonMesh();
            var library = ScriptableObject.CreateInstance<ArsenalLibrary>();
            library.name = ArsenalLibrary.resourcePath;
            library.beam = Beam(ribbon);
            library.beamBody = BeamBody();
            library.beamBrand = BeamBrand();
            library.beamSteam = BeamSteam();
            library.beamDeath = BeamDeath();
            library.stream = Stream();
            library.railTrail = Trail(ribbon);
            library.railHit = RailHit("TrilhoImpacto", 1f);
            library.railPierce = RailHit("TrilhoAtravessa", 0.6f);
            library.railFlashView = RailFlash(true);
            library.railFlashWorld = RailFlash(false);
            library.rocket = Rocket();
            library.rocketFlashView = RocketFlash(true);
            library.rocketFlashWorld = RocketFlash(false);
            library.backblast = Backblast();
            library.gears = new[] { StaffGear(), RailGear(), FlamerGear(), MinigunGear() };
            BuildKit.SaveAsset(library, libraryPath);
        }

        static GearSet Gear(string id, Func<bool, HeavyGear> build) => new GearSet { weapon = BuildKit.Load<WeaponDefinition>(AssetPaths.weaponsFolder + "/" + id + ".asset"), view = build(true), world = build(false) };

        static HeavyGear GearRoot(string name, bool view, Vector3 position, Quaternion rotation, out int layer)
        {
            layer = view ? Layers.viewModel : 0;
            GameObject root = BuildKit.NewObject(name + (view ? "Olho" : "Mundo"), null, layer);
            root.transform.SetLocalPositionAndRotation(position, rotation);
            return root.AddComponent<HeavyGear>();
        }

        static HeavyGear SaveGear(HeavyGear gear)
        {
            GameObject root = gear.gameObject;
            BuildKit.SetLayerRecursively(root, root.layer);
            return BuildKit.SavePrefab(root, prefabs + "/" + root.name + ".prefab").GetComponent<HeavyGear>();
        }

        static Renderer Solid(Transform parent, string name, Mesh mesh, Material material, bool view, int layer)
        {
            MeshRenderer renderer = BuildKit.AddMesh(BuildKit.NewObject(name, parent, layer), mesh, material, !view);
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }

        static Mesh PieceMesh(BlenderModel model, string part, string name) => BuildKit.SaveMesh(model.Part(part).ToMesh(name), WeaponBuilder.arsenalFolder + "/" + name + ".asset");
    }
}
