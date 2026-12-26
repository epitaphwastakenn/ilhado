using System.Collections.Generic;
using System.IO;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class AltarBuilder
    {
        public const string prefabPath = AssetPaths.netPrefabs + "/World/ChallengeAltar.prefab";
        const string auraPath = AssetPaths.localPrefabs + "/Altares/AuraCampeao.prefab";
        const string localFolder = AssetPaths.localPrefabs + "/Altares";
        const string meshFolder = AssetPaths.meshes + "/Altares";
        const string beamMaterialPath = AssetPaths.materials + "/AltarFeixe.mat";
        const string echoMaterialPath = AssetPaths.materials + "/AltarEco.mat";
        const string sparkMaterialPath = AssetPaths.materials + "/AltarFaisca.mat";
        const string emberMaterialPath = AssetPaths.materials + "/Fx/FxEmberHot.mat";
        const string beamTexturePath = AssetPaths.art + "/AltarFeixe.png";
        const string solidPrefix = "Colisao_";
        const float beamHeight = 95f;

        static readonly string[] skins = { "ilha", "tundra", "deserto", "abismo" };
        static readonly Swatch[] cavernDye = { Swatch.SlateDark, Swatch.CastleStoneDark, Swatch.SlateRock, Swatch.CastleStone, Swatch.TundraRock, Swatch.CastleStoneLight, Swatch.Ice, Swatch.CavernMoss, Swatch.Snow, Swatch.CavernGrassTip, Swatch.MetalLight, Swatch.AgedGold, Swatch.MetalDark, Swatch.AgedGoldDark };
        static readonly Color violet = new Color(0.62f, 0.3f, 1f, 1f);
        static readonly Color pale = new Color(0.86f, 0.7f, 1f, 1f);

        static Material glow;
        static Material lit;
        static Material particle;
        static Material spark;

        public static void Run()
        {
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            BuildKit.EnsureFolder(localFolder);
            BuildKit.EnsureFolder(meshFolder);
            spark = SparkMaterial();
            Material beam = BeamMaterial();
            Material echo = EchoMaterial();
            GameObject burst = Burst();
            GameObject release = ReleaseBurst();
            Aura();
            Altar(beam, echo, burst, release);
            AssetDatabase.SaveAssets();
        }

        public static void Refresh()
        {
            ArtBuilder.Run();
            LootBuilder.Run();
            Run();
            NetworkBuilder.Run();
            SceneBuilder.Run();
            BuildTools.BuildWindows();
        }

        public static void Configure(AltarSystem system)
        {
            system.altarPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            system.auraPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(auraPath);
        }

        static Material Transparent(string name, Texture texture, Color color, bool additive, bool depth)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name };
            material.SetTexture("_BaseMap", texture);
            material.mainTexture = texture;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", additive ? 2f : 0f);
            material.SetFloat("_ZWrite", depth ? 1f : 0f);
            material.SetFloat("_Cull", depth ? 2f : 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            material.SetFloat("_DstBlendAlpha", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            return material;
        }

        static Material BeamMaterial()
        {
            const int width = 4;
            const int height = 128;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            {
                float v = y / (height - 1f);
                float fade = Mathf.Pow(1f - v, 1.4f) * Mathf.SmoothStep(0f, 1f, v / 0.045f);
                for (int x = 0; x < width; x++) texture.SetPixel(x, y, new Color(1f, 1f, 1f, fade));
            }
            texture.Apply();
            Texture2D saved = BuildKit.SavePng(texture, beamTexturePath, false, Vector4.zero);
            Object.DestroyImmediate(texture);
            var importer = (TextureImporter)AssetImporter.GetAtPath(beamTexturePath);
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
            return BuildKit.SaveAsset(Transparent("AltarFeixe", saved, new Color(violet.r, violet.g, violet.b, 0.5f), false, false), beamMaterialPath);
        }

        static Material EchoMaterial()
        {
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            return BuildKit.SaveAsset(Transparent("AltarEco", palette, new Color(0.95f, 0.62f, 1.5f, 0.78f), false, true), echoMaterialPath);
        }

        static Mesh BeamMesh()
        {
            var points = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            const int sides = 10;
            for (int shell = 0; shell < 2; shell++)
            {
                float radius = shell == 0 ? 0.24f : 0.62f;
                float height = shell == 0 ? beamHeight : beamHeight * 0.72f;
                int first = points.Count;
                for (int i = 0; i <= sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides;
                    var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    points.Add(way * radius * 0.7f);
                    points.Add(way * radius + Vector3.up * height);
                    uvs.Add(new Vector2(0.5f, 0f));
                    uvs.Add(new Vector2(0.5f, 1f));
                    if (i == sides) continue;
                    int at = first + i * 2;
                    triangles.AddRange(new[] { at, at + 1, at + 2, at + 2, at + 1, at + 3 });
                }
            }
            var mesh = new Mesh { name = "Feixe" };
            mesh.SetVertices(points);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/Feixe.asset");
        }

        static Mesh Merge(string name, BlenderModel model, params string[] parts)
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();
            foreach (string part in parts)
            {
                BlenderPart source = model.Part(part);
                int first = points.Count;
                for (int i = 0; i < source.points.Length; i++) points.Add(source.points[i] + source.pivot);
                normals.AddRange(source.normals);
                uvs.AddRange(source.uvs);
                for (int i = 0; i < source.triangles.Length; i++) triangles.Add(first + source.triangles[i]);
            }
            var mesh = new Mesh { name = name, indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/" + name + ".asset");
        }

        static void Dye(BlenderModel model)
        {
            foreach (BlenderPart part in model.parts)
            {
                for (int i = 0; i < part.uvs.Length; i++)
                {
                    for (int k = 0; k + 1 < cavernDye.Length; k += 2)
                    {
                        if ((part.uvs[i] - Palette.Uv(cavernDye[k])).sqrMagnitude > 0.0000001f) continue;
                        part.uvs[i] = Palette.Uv(cavernDye[k + 1]);
                        break;
                    }
                }
            }
        }

        static Mesh Single(BlenderModel model, string part) => BuildKit.SaveMesh(model.Part(part).ToMesh(part), meshFolder + "/" + part + ".asset");

        static void Solids(Transform root, BlenderModel model)
        {
            Transform holder = BuildKit.NewObject("Colisores", root, Layers.world).transform;
            foreach (BlenderPart part in model.parts)
            {
                if (!part.name.StartsWith(solidPrefix)) continue;
                var shell = BuildKit.NewObject(part.name, holder, Layers.world).AddComponent<MeshCollider>();
                shell.convex = true;
                shell.sharedMesh = Single(model, part.name);
            }
        }

        static void Altar(Material beam, Material echo, GameObject burst, GameObject release)
        {
            GameObject root = BuildKit.NewObject("ChallengeAltar", null, Layers.world);
            var network = root.AddComponent<NetworkObject>();
            network.SynchronizeTransform = true;
            var altar = root.AddComponent<ChallengeAltar>();
            altar.stones = new GameObject[skins.Length];
            altar.rings = new GameObject[skins.Length];
            altar.halo = BuildKit.NewObject("Anel", root.transform, Layers.world).transform;
            BlenderModel model = null;
            for (int i = 0; i < skins.Length; i++)
            {
                bool own = File.Exists(BlenderModel.folder + "/CHEFES/altar_" + skins[i] + ".bytes");
                model = BlenderModel.Load("CHEFES/altar_" + (own ? skins[i] : "tundra"));
                if (!own) Dye(model);
                altar.stones[i] = BuildKit.NewObject("Pedra_" + skins[i], root.transform, Layers.world);
                BuildKit.AddMesh(altar.stones[i], Merge("Pedra_" + skins[i], model, "Pedra", "Cobertura"), lit);
                altar.stones[i].SetActive(i == 0);
                BlenderPart band = model.Part("Anel");
                altar.halo.localPosition = band.pivot;
                altar.rings[i] = BuildKit.NewObject("Anel_" + skins[i], altar.halo, Layers.world);
                BuildKit.AddMesh(altar.rings[i], BuildKit.SaveMesh(band.ToMesh("Anel_" + skins[i]), meshFolder + "/Anel_" + skins[i] + ".asset"), lit);
                altar.rings[i].SetActive(i == 0);
            }
            Solids(root.transform, model);
            altar.floorGlow = BuildKit.AddMesh(BuildKit.NewObject("Canais", root.transform, Layers.world), Single(model, "Canais"), glow, false);
            altar.haloGlow = BuildKit.AddMesh(BuildKit.NewObject("AnelRunas", altar.halo, Layers.world), Single(model, "AnelRunas"), glow, false);
            Mesh ray = RayMesh();
            altar.runes = new Renderer[3];
            altar.crystals = new Transform[3];
            altar.crystalRenderers = new Renderer[3];
            altar.rays = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                altar.runes[i] = BuildKit.AddMesh(BuildKit.NewObject("Runas" + i, root.transform, Layers.world), Single(model, "Runas" + i), glow, false);
                GameObject jewel = BuildKit.NewObject("Cristal" + i, root.transform, Layers.world);
                jewel.transform.localPosition = model.Part("Cristal" + i).pivot;
                altar.crystalRenderers[i] = BuildKit.AddMesh(jewel, Single(model, "Cristal" + i), glow, false);
                altar.crystals[i] = jewel.transform;
                GameObject bolt = BuildKit.NewObject("Raio" + i, root.transform, Layers.world);
                BuildKit.AddMesh(bolt, ray, glow, false);
                bolt.SetActive(false);
                altar.rays[i] = bolt.transform;
            }
            GameObject shaft = BuildKit.NewObject("Feixe", root.transform, Layers.world);
            shaft.transform.localPosition = new Vector3(0f, 7.4f, 0f);
            altar.beamRenderer = BuildKit.AddMesh(shaft, BeamMesh(), beam, false);
            altar.beam = shaft.transform;
            altar.echoHolder = BuildKit.NewObject("Eco", root.transform, Layers.world).transform;
            altar.echoHolder.localPosition = new Vector3(0f, 2.15f, 0f);
            altar.echoMaterial = echo;
            GameObject dust = BuildKit.NewObject("Faiscas", root.transform, Layers.world);
            dust.transform.localPosition = new Vector3(0f, 0.7f, 0f);
            altar.motes = Loop(dust, 90, 3.4f, 0.9f, 0.2f, -0.06f, 3.6f, 1f, true);
            GameObject pull = BuildKit.NewObject("Atracao", root.transform, Layers.world);
            pull.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            altar.gather = Loop(pull, 260, 1.1f, -7.5f, 0.38f, -0.25f, 8.5f, 0.1f, false);
            ParticleSystem.EmissionModule emission = altar.gather.emission;
            emission.rateOverTime = 150f;
            GameObject lantern = BuildKit.NewObject("Luz", root.transform, Layers.world);
            lantern.transform.localPosition = new Vector3(0f, 3.4f, 0f);
            var light = lantern.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = violet;
            light.range = 15f;
            light.intensity = altar.lampIntensity;
            light.shadows = LightShadows.None;
            altar.lamp = light;
            altar.shade = lantern.AddComponent<LampShade>();
            altar.shade.target = light;
            altar.burstPrefab = burst;
            altar.releasePrefab = release;
            GameObject touch = BuildKit.NewObject("Toque", root.transform, Layers.item);
            touch.transform.localPosition = new Vector3(0f, 1.9f, 0f);
            var trigger = touch.AddComponent<CapsuleCollider>();
            trigger.isTrigger = true;
            trigger.radius = 1.25f;
            trigger.height = 3.6f;
            BuildKit.SavePrefab(root, prefabPath);
        }

        static Mesh RayMesh()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 1f, 1f), Swatch.Magic);
            return BuildKit.SaveMesh(kit, meshFolder + "/Raio.asset");
        }

        static ParticleSystem Loop(GameObject target, int count, float lifetime, float speed, float size, float gravity, float radius, float thickness, bool awake)
        {
            var system = target.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = awake;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = speed;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = new ParticleSystem.MinMaxGradient(violet, pale);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 14f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.radius = radius;
            shape.radiusThickness = thickness;
            if (awake)
            {
                main.startSpeed = 0f;
                ParticleSystem.VelocityOverLifetimeModule rise = system.velocityOverLifetime;
                rise.enabled = true;
                rise.space = ParticleSystemSimulationSpace.World;
                rise.y = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
                rise.x = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
                rise.z = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
            }
            Shrink(system);
            Render(target.GetComponent<ParticleSystemRenderer>());
            Shine(system);
            return system;
        }

        static Material SparkMaterial()
        {
            Material ember = BuildKit.Load<Material>(emberMaterialPath);
            if (ember == null) return null;
            var material = new Material(ember) { name = "AltarFaisca" };
            material.SetFloat("_Intensity", 1.6f);
            return BuildKit.SaveAsset(material, sparkMaterialPath);
        }

        static void Shine(ParticleSystem system)
        {
            if (spark == null) return;
            FxParticles.Restyle(system, new FxSpec { kind = FxKind.Glow, material = spark, fade = FxParticles.Alpha((0f, 0f), (0.12f, 1f), (0.6f, 0.8f), (1f, 0f)), maxSize = 0.2f });
        }

        static void Shrink(ParticleSystem system)
        {
            ParticleSystem.SizeOverLifetimeModule sizes = system.sizeOverLifetime;
            sizes.enabled = true;
            sizes.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(0.2f, 1f), new Keyframe(1f, 0f)));
        }

        static void Render(ParticleSystemRenderer renderer)
        {
            renderer.sharedMaterial = particle;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        static ParticleSystem Puff(GameObject target, int count, float lifetime, float speed, float size, float gravity, float cone, float radius, Color a, Color b)
        {
            ParticleSystem system = BuildKit.AddBurstParticles(target, particle, count, lifetime, speed, size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient(a, b);
            main.gravityModifier = gravity;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.angle = cone;
            shape.radius = radius;
            Shrink(system);
            Shine(system);
            return system;
        }

        static GameObject Burst()
        {
            GameObject root = BuildKit.NewObject("AltarInvocar");
            Puff(root, 70, 1.1f, 13f, 0.42f, -0.1f, 9f, 1.1f, violet, pale);
            Puff(BuildKit.NewObject("Anel", root.transform), 44, 0.7f, 12f, 0.5f, 0f, 88f, 0.8f, violet, pale);
            BossPuffs.Dress(Puff(BuildKit.NewObject("Terra", root.transform), 26, 1.2f, 9f, 0.6f, 1.7f, 38f, 0.9f, Palette.ColorOf(Swatch.Dirt), Palette.ColorOf(Swatch.RockMid)), Swatch.Dirt, Swatch.RockMid);
            root.AddComponent<VfxPlayer>().lifetime = 1.6f;
            return BuildKit.SavePrefab(root, localFolder + "/AltarInvocar.prefab");
        }

        static GameObject ReleaseBurst()
        {
            GameObject root = BuildKit.NewObject("AltarVencido");
            Color gold = Palette.ColorOf(Swatch.Gold);
            Puff(root, 60, 1.8f, 10f, 0.5f, 0.5f, 32f, 0.8f, gold, Color.white);
            Puff(BuildKit.NewObject("Onda", root.transform), 50, 0.9f, 11f, 0.45f, 0f, 88f, 0.6f, violet, gold);
            root.AddComponent<VfxPlayer>().lifetime = 2.2f;
            return BuildKit.SavePrefab(root, localFolder + "/AltarVencido.prefab");
        }

        static void Aura()
        {
            GameObject root = BuildKit.NewObject("AuraCampeao");
            GameObject flame = BuildKit.NewObject("Chama", root.transform);
            flame.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            ParticleSystem system = Loop(flame, 60, 1.1f, 1.7f, 0.42f, 0f, 0.7f, 0.25f, true);
            ParticleSystem.MainModule main = system.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 26f;
            BuildKit.SavePrefab(root, auraPath);
        }
    }
}
