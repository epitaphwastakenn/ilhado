using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class TreasureBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Tesouro";
        const string prefabFolder = AssetPaths.localPrefabs + "/Tesouro";
        const string chestPath = AssetPaths.netPrefabs + "/World/TreasureChest.prefab";

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(AssetPaths.netPrefabs + "/World");
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            var glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            var library = ScriptableObject.CreateInstance<TreasureLibrary>();
            library.name = TreasureLibrary.resourcePath;
            library.bottle = Bottle(lit);
            library.mark = Mark(lit);
            library.chest = Chest(lit, glow);
            library.dig = DigSpray();
            library.burst = RiseBurst();
            library.unearth = UnearthBurst();
            BuildKit.SaveAsset(library, AssetPaths.root + "/Resources/" + TreasureLibrary.resourcePath + ".asset");
            AssetDatabase.SaveAssets();
        }

        static GameObject Piece(BlenderModel model, string part, string file, Transform parent, Material material, bool shadows = true)
        {
            GameObject piece = BuildKit.NewObject(part, parent, parent.gameObject.layer);
            BuildKit.AddMesh(piece, BuildKit.SaveMesh(model.Part(part).ToMesh(file + "_" + part), meshFolder + "/" + file + "_" + part + ".asset"), material, shadows);
            return piece;
        }

        static Material GlassMaterial()
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "VidroGarrafa" };
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            material.SetTexture("_BaseMap", palette);
            material.mainTexture = palette;
            material.SetColor("_BaseColor", new Color(0.95f, 1.15f, 0.95f, 0.7f));
            material.SetTexture("_EmissionMap", palette);
            material.SetColor("_EmissionColor", new Color(0.3f, 0.3f, 0.3f, 1f));
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            material.EnableKeyword("_EMISSION");
            material.SetFloat("_Smoothness", 0.93f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", 2f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/VidroGarrafa.mat");
        }

        static GameObject Bottle(Material lit)
        {
            BlenderModel model = BlenderModel.Load("TESOURO/garrafa");
            GameObject root = BuildKit.NewObject("Garrafa", null, Layers.item);
            GameObject body = BuildKit.NewObject("Corpo", root.transform, Layers.item);
            Piece(model, "miolo", "Garrafa", body.transform, lit);
            Piece(model, "vidro", "Garrafa", body.transform, GlassMaterial());
            var zone = root.AddComponent<BoxCollider>();
            zone.isTrigger = true;
            zone.center = new Vector3(-0.24f, 0.18f, 0f);
            zone.size = new Vector3(0.95f, 0.5f, 0.7f);
            GameObject glint = BuildKit.NewObject("Brilho", root.transform, Layers.item);
            glint.transform.localPosition = new Vector3(-0.2f, 0.2f, 0f);
            Loop(glint, 4, 0.9f, 0.04f, 1.05f, Swatch.Flash, Swatch.White, 0f, 0.12f, 1.1f);
            root.transform.localScale = Vector3.one * 1.25f;
            root.AddComponent<TreasureBottle>().body = body.transform;
            return BuildKit.SavePrefab(root, prefabFolder + "/Garrafa.prefab");
        }

        static GameObject Mark(Material lit)
        {
            BlenderModel model = BlenderModel.Load("TESOURO/marca");
            GameObject root = BuildKit.NewObject("MarcaTesouro", null, Layers.item);
            var mark = root.AddComponent<TreasureMark>();
            mark.mound = Piece(model, "terra", "Marca", root.transform, lit).transform;
            Piece(model, "pedras", "Marca", root.transform, lit);
            mark.planks = Piece(model, "tabuas", "Marca", root.transform, lit).transform;
            mark.hole = Piece(BlenderModel.Load("TESOURO/cova"), "cova", "Cova", root.transform, lit).transform;
            mark.hole.gameObject.SetActive(false);
            var zone = root.AddComponent<BoxCollider>();
            zone.isTrigger = true;
            zone.center = new Vector3(0f, 0.3f, 0f);
            zone.size = new Vector3(2f, 0.8f, 2f);
            mark.zone = zone;
            return BuildKit.SavePrefab(root, prefabFolder + "/MarcaTesouro.prefab");
        }

        static GameObject Chest(Material lit, Material glow)
        {
            BlenderModel model = BlenderModel.Load("TESOURO/bau");
            GameObject root = BuildKit.NewObject("TreasureChest", null, Layers.item);
            root.AddComponent<NetworkObject>();
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.5f, 0f);
            trigger.size = new Vector3(1.6f, 1.1f, 1.15f);
            Piece(BlenderModel.Load("TESOURO/cova"), "cova", "Cova", root.transform, lit);
            GameObject planks = Piece(BlenderModel.Load("TESOURO/marca"), "tabuas", "Marca", root.transform, lit);
            planks.transform.localPosition = new Vector3(1.35f, -0.14f, -0.6f);
            planks.transform.localRotation = Quaternion.Euler(4f, 70f, -9f);
            GameObject lifted = BuildKit.NewObject("Subida", root.transform, Layers.item);
            GameObject body = Piece(model, "corpo", "Bau", lifted.transform, lit);
            GameObject hinge = BuildKit.NewObject("Dobradica", lifted.transform, Layers.item);
            hinge.transform.localPosition = model.Part("tampa").pivot;
            GameObject lid = Piece(model, "tampa", "Bau", hinge.transform, lit);
            GameObject hoard = BuildKit.NewObject("Tesouro", lifted.transform, Layers.item);
            GameObject gold = Piece(model, "ouro", "Bau", hoard.transform, lit);
            Piece(model, "joias", "Bau", hoard.transform, glow, false);
            GameObject solid = BuildKit.NewObject("Solid", lifted.transform, Layers.world);
            var blocker = solid.AddComponent<BoxCollider>();
            blocker.center = new Vector3(0f, 0.42f, 0f);
            blocker.size = new Vector3(1.32f, 0.84f, 0.84f);
            GameObject gleam = BuildKit.NewObject("Brilho", root.transform, Layers.item);
            gleam.transform.localPosition = new Vector3(0f, 0.62f, 0f);
            GameObject sand = BuildKit.NewObject("Areia", lifted.transform, Layers.item);
            sand.transform.localPosition = new Vector3(0f, 0.86f, 0f);
            GameObject dust = BuildKit.NewObject("Poeira", sand.transform, Layers.item);
            GameObject lamp = BuildKit.NewObject("Luz", root.transform, Layers.item);
            lamp.transform.localPosition = new Vector3(0f, 1f, 0.35f);
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.77f, 0.32f, 1f);
            light.range = 6.5f;
            light.intensity = 0f;
            light.shadows = LightShadows.None;
            var chest = root.AddComponent<TreasureChest>();
            chest.width = 8;
            chest.height = 6;
            chest.title = "Baú Enterrado";
            chest.openRange = 4f;
            chest.keepOpenRange = 6f;
            chest.masculine = true;
            chest.emptyDespawnMinutes = 4f;
            chest.treasure = hoard;
            chest.lid = hinge.transform;
            chest.lidOpenEuler = new Vector3(-104f, 0f, 0f);
            chest.lidSpeed = 1.3f;
            chest.lifted = lifted.transform;
            chest.shine = light;
            chest.shineIntensity = 1.7f;
            chest.gleam = Loop(gleam, 24, 1.4f, 0.5f, 0.11f, Swatch.Flash, Swatch.Gold, -0.12f, 0.42f, 7f);
            chest.pouring = Loop(sand, 260, 0.7f, 0.9f, 0.075f, Swatch.Soil, Swatch.Dirt, 1.4f, 0.68f, 130f);
            Loop(dust, 40, 0.9f, 0.4f, 0.7f, Swatch.Sand, Swatch.Dirt, 0.1f, 0.7f, 18f);
            Quiet(gleam);
            Quiet(sand);
            Quiet(dust);
            chest.visual = root.AddComponent<ContainerVisual>();
            chest.visual.renderers = new[] { body.GetComponent<MeshRenderer>(), lid.GetComponent<MeshRenderer>(), gold.GetComponent<MeshRenderer>() };
            chest.visual.pitch = 0.82f;
            return BuildKit.SavePrefab(root, chestPath);
        }

        static void Quiet(GameObject host)
        {
            ParticleSystem.MainModule main = host.GetComponent<ParticleSystem>().main;
            main.playOnAwake = false;
        }

        internal static ParticleSystem Burst(GameObject host, int count, float lifetime, float speed, float size, Swatch light, Swatch dark, float gravity, float angle, float radius, float tilt = -90f)
        {
            ParticleSystem system = BuildKit.AddBurstParticles(host, BuildKit.Load<Material>(AssetPaths.particleMaterial), count, lifetime, speed, size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.gravityModifier = gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(tilt, 0f, 0f);
            shape.angle = angle;
            shape.radius = Mathf.Max(0.01f, radius);
            BossPuffs.Dress(system, light, dark);
            return system;
        }

        static ParticleSystem Loop(GameObject host, int limit, float lifetime, float speed, float size, Swatch light, Swatch dark, float gravity, float radius, float rate)
        {
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.maxParticles = limit;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.radius = radius;
            shape.radiusThickness = 1f;
            BossPuffs.Dress(system, light, dark);
            return system;
        }

        static GameObject Save(GameObject root, float lifetime)
        {
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, prefabFolder + "/" + root.name + ".prefab");
        }

        static GameObject DigSpray()
        {
            GameObject root = BuildKit.NewObject("TerraCavada");
            Burst(root, 20, 0.95f, 4.6f, 0.13f, Swatch.Soil, Swatch.Dirt, 1.5f, 24f, 0.24f, -58f);
            Burst(BuildKit.NewObject("Poeira", root.transform), 6, 0.8f, 1.1f, 0.5f, Swatch.Sand, Swatch.Dirt, 0.1f, 50f, 0.3f);
            return Save(root, 1.2f);
        }

        static GameObject RiseBurst()
        {
            GameObject root = BuildKit.NewObject("BauSubindo");
            Burst(root, 46, 1.3f, 5.2f, 0.17f, Swatch.Soil, Swatch.Dirt, 1.5f, 42f, 0.7f);
            Burst(BuildKit.NewObject("Poeira", root.transform), 18, 1.5f, 1.8f, 0.95f, Swatch.Sand, Swatch.Dirt, 0.05f, 74f, 0.8f);
            return Save(root, 1.8f);
        }

        static GameObject UnearthBurst()
        {
            GameObject root = BuildKit.NewObject("MortoSaindo");
            Burst(root, 30, 1.1f, 3.8f, 0.14f, Swatch.Soil, Swatch.Dirt, 1.5f, 30f, 0.45f);
            Burst(BuildKit.NewObject("Poeira", root.transform), 10, 1.2f, 1.2f, 0.7f, Swatch.Sand, Swatch.Dirt, 0.05f, 70f, 0.5f);
            return Save(root, 1.5f);
        }
    }
}
