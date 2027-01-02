using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class VolcanoBuilder
    {
        const string prefabFolder = AssetPaths.localPrefabs + "/Vulcao";
        const string meshFolder = AssetPaths.meshes + "/Vulcao";
        const string materialFolder = AssetPaths.materials + "/Vulcao";

        static readonly Color hot = new Color(1f, 0.62f, 0.2f, 1f);
        static readonly Color red = new Color(1f, 0.26f, 0.05f, 1f);

        public static void Run()
        {
            if (FireMaterials.flame == null) FireMaterials.Run();
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(materialFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var library = ScriptableObject.CreateInstance<VolcanoLibrary>();
            library.name = VolcanoLibrary.resourcePath;
            library.lava = Create("Ilhado/VolcanoLava", "Lava");
            library.view = View(library.lava);
            library.bomb = Bomb();
            library.deposit = Deposit();
            library.chips = Chips();
            BuildKit.SaveAsset(library, AssetPaths.root + "/Resources/" + VolcanoLibrary.resourcePath + ".asset");
            AssetDatabase.SaveAssets();
        }

        public static void Everything()
        {
            var ids = new HashSet<string> { VolcanoDeposit.itemId, Obsidian.daggerId, Obsidian.boltId };
            ItemBuilder.RunOnly(ids);
            WeaponBuilder.RunObsidian();
            ItemDatabaseBuilder.Run();
            IconBuilder.Run(ids);
            CraftingBuilder.Run();
            Run();
        }

        static Material Create(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            return BuildKit.SaveAsset(new Material(shader) { name = name }, materialFolder + "/" + name + ".mat");
        }

        static Material Thick(Material source, string name, float softness, float flat, float haze)
        {
            var material = new Material(source) { name = name };
            material.SetFloat("_Haze", haze);
            material.SetFloat("_Softness", softness);
            material.SetFloat("_NearFrom", 4f);
            material.SetFloat("_NearTo", 26f);
            material.SetFloat("_Flat", flat);
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }

        static GameObject View(Material lava)
        {
            GameObject root = BuildKit.NewObject("Vulcao");
            var view = root.AddComponent<VolcanoView>();
            Transform at = root.transform;
            Material plume = Thick(FireMaterials.smoke, "Coluna", 14f, 0.12f, 0.16f);
            Material veil = Thick(FireMaterials.drift, "Vapor", 6f, 0.4f, 0.4f);
            Material flare = Thick(FireMaterials.blast, "Estouro", 10f, 0f, 0.2f);
            view.steam = FxParticles.Add(at, new FxSpec { name = "Vapor", kind = FxKind.Volume, material = veil, loop = true, rate = 5f, limit = 120, life = new Vector2(11f, 17f), speed = new Vector2(5f, 9f), size = new Vector2(17f, 28f), turn = new Vector2(0f, 360f), spin = new Vector2(-7f, 7f), mirror = true, colorA = new Color(0.3f, 0.28f, 0.275f, 0.6f), colorB = new Color(0.19f, 0.175f, 0.17f, 0.78f), shape = ParticleSystemShapeType.Cone, angle = 9f, radius = 13f, shapeTurn = new Vector3(-90f, 0f, 0f), grow = FxParticles.Curve((0f, 0.4f), (0.3f, 0.9f), (1f, 2.1f)), fade = FxParticles.Alpha((0f, 0f), (0.1f, 1f), (0.55f, 0.65f), (1f, 0f)), startFrame = new Vector2(0f, 0.3f), maxSize = 6f, fudge = 30f });
            view.column = FxParticles.Add(at, new FxSpec { name = "Coluna", kind = FxKind.Volume, material = plume, loop = true, rate = 7.5f, limit = 260, life = new Vector2(21f, 29f), speed = new Vector2(30f, 43f), size = new Vector2(42f, 66f), turn = new Vector2(0f, 360f), spin = new Vector2(-9f, 9f), mirror = true, colorA = new Color(0.12f, 0.105f, 0.1f, 1f), colorB = new Color(0.055f, 0.05f, 0.05f, 1f), shape = ParticleSystemShapeType.Cone, angle = 7f, radius = 15f, shapeTurn = new Vector3(-90f, 0f, 0f), drag = 0.03f, dragSpeed = 10f, noise = 2.4f, noiseScale = 0.02f, noiseSpeed = 0.3f, grow = FxParticles.Curve((0f, 0.42f), (0.12f, 0.75f), (0.5f, 1.7f), (1f, 3.1f)), fade = FxParticles.Alpha((0f, 0f), (0.03f, 1f), (0.62f, 0.92f), (1f, 0f)), startFrame = new Vector2(0f, 0.25f), fireLight = 1.6f, maxSize = 9f, fudge = 40f });
            view.burst = FxParticles.Add(at, new FxSpec { name = "Estouro", kind = FxKind.Volume, material = flare, count = 34, waves = 2, waveGap = 0.35f, life = new Vector2(4.5f, 8f), speed = new Vector2(24f, 66f), size = new Vector2(34f, 62f), turn = new Vector2(0f, 360f), spin = new Vector2(-16f, 16f), mirror = true, colorA = new Color(0.62f, 0.54f, 0.5f, 1f), colorB = new Color(0.4f, 0.35f, 0.33f, 1f), shape = ParticleSystemShapeType.Cone, angle = 34f, radius = 11f, shapeTurn = new Vector3(-90f, 0f, 0f), drag = 0.07f, dragSpeed = 4f, grow = FxParticles.Curve((0f, 0.35f), (0.2f, 1f), (1f, 1.9f)), glow = FxParticles.Curve((0f, 2.6f), (0.12f, 1.2f), (0.4f, 0f), (1f, 0f)), fade = FxParticles.Alpha((0f, 1f), (0.4f, 0.9f), (1f, 0f)), maxSize = 8f });
            FxParticles.Add(view.burst.transform, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 3, life = new Vector2(0.5f, 1.1f), size = new Vector2(150f, 260f), turn = new Vector2(0f, 360f), colorA = hot, colorB = red, position = Vector3.up * 12f, fade = FxParticles.Alpha((0f, 1f), (0.2f, 0.7f), (1f, 0f)), maxSize = 9f });
            FxParticles.Add(view.burst.transform, new FxSpec { name = "Respingo", kind = FxKind.Glow, material = FireMaterials.spark, count = 260, life = new Vector2(3f, 6.5f), speed = new Vector2(24f, 62f), size = new Vector2(0.7f, 1.9f), colorA = hot, colorB = red, gravity = 1.25f, shape = ParticleSystemShapeType.Cone, angle = 42f, radius = 8f, shapeTurn = new Vector3(-90f, 0f, 0f), stretch = true, lengthScale = 2.4f, velocityScale = 0.06f, fade = FxParticles.Alpha((0f, 1f), (0.7f, 0.9f), (1f, 0f)) });
            view.fountain = FxParticles.Add(at, new FxSpec { name = "Fonte", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, rate = 58f, limit = 420, life = new Vector2(2.6f, 5.2f), speed = new Vector2(16f, 40f), size = new Vector2(0.6f, 1.7f), colorA = hot, colorB = red, gravity = 1.2f, shape = ParticleSystemShapeType.Cone, angle = 21f, radius = 5f, shapeTurn = new Vector3(-90f, 0f, 0f), stretch = true, lengthScale = 2f, velocityScale = 0.05f, fade = FxParticles.Alpha((0f, 1f), (0.7f, 0.9f), (1f, 0f)) });
            view.embers = FxParticles.Add(at, new FxSpec { name = "Brasas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 26f, limit = 300, life = new Vector2(6f, 12f), speed = new Vector2(6f, 22f), size = new Vector2(0.3f, 0.8f), colorA = hot, colorB = red, gravity = 0.04f, noise = 5f, noiseScale = 0.05f, shape = ParticleSystemShapeType.Cone, angle = 32f, radius = 14f, shapeTurn = new Vector3(-90f, 0f, 0f), fade = FxParticles.Alpha((0f, 0f), (0.1f, 1f), (0.6f, 0.7f), (1f, 0f)) });
            view.glow = FxParticles.Add(at, new FxSpec { name = "Clarao da cratera", kind = FxKind.Glow, material = FireMaterials.vapor, loop = true, rate = 2.4f, limit = 14, life = new Vector2(2f, 3.6f), size = new Vector2(75f, 125f), colorA = new Color(1f, 0.36f, 0.08f, 0.6f), colorB = new Color(1f, 0.52f, 0.16f, 0.42f), radius = 7f, position = Vector3.up * 9f, fade = FxParticles.Alpha((0f, 0f), (0.4f, 1f), (1f, 0f)), maxSize = 6f });
            view.fumes = FxParticles.Add(at, new FxSpec { name = "Fumaca da lava", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, limit = 90, life = new Vector2(3.4f, 6f), speed = new Vector2(0.1f, 0.5f), size = new Vector2(2.6f, 5f), turn = new Vector2(0f, 360f), spin = new Vector2(-14f, 14f), mirror = true, colorA = new Color(0.34f, 0.32f, 0.31f, 0.5f), colorB = new Color(0.2f, 0.18f, 0.18f, 0.66f), rise = new Vector2(1.3f, 2.8f), grow = FxParticles.Curve((0f, 0.4f), (0.4f, 0.9f), (1f, 1.8f)), fade = FxParticles.Alpha((0f, 0f), (0.18f, 1f), (0.5f, 0.6f), (1f, 0f)) });
            GameObject pool = BuildKit.NewObject("Lago de lava", at, Layers.world);
            MeshRenderer sheet = BuildKit.AddMesh(pool, BuildKit.SaveMesh(Disc(), meshFolder + "/LagoDeLava.asset"), lava, false);
            Plain(sheet);
            view.lake = pool.GetComponent<MeshFilter>();
            view.crown = Lamp(at, "Clarao", 320f);
            view.lamps = new[] { Lamp(at, "LuzLava0", 21f), Lamp(at, "LuzLava1", 21f), Lamp(at, "LuzLava2", 21f) };
            return BuildKit.SavePrefab(root, prefabFolder + "/Vulcao.prefab");
        }

        static void Plain(MeshRenderer renderer)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        static Light Lamp(Transform parent, string name, float range)
        {
            var light = BuildKit.NewObject(name, parent).AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.43f, 0.13f);
            light.range = range;
            light.intensity = 0f;
            light.shadows = LightShadows.None;
            light.enabled = false;
            return light;
        }

        static Mesh Disc()
        {
            const int sides = 40;
            var points = new List<Vector3> { Vector3.zero };
            var normals = new List<Vector3> { Vector3.up };
            var places = new List<Vector4> { Vector4.zero };
            var triangles = new List<int>();
            for (int i = 0; i < sides; i++)
            {
                float turn = i * Mathf.PI * 2f / sides;
                points.Add(new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)));
                normals.Add(Vector3.up);
                places.Add(Vector4.zero);
                triangles.AddRange(new[] { 0, 1 + (i + 1) % sides, 1 + i });
            }
            var mesh = new Mesh { name = "LagoDeLava" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, places);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh Stone()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, new Vector3(0.78f, 0.62f, 0.7f), 2, 0.3f, 41, Swatch.BasaltDark);
            return kit.ToMesh("PedraEmChamas");
        }

        static GameObject Bomb()
        {
            GameObject root = BuildKit.NewObject("PedraEmChamas");
            var rock = root.AddComponent<VolcanoRock>();
            GameObject body = BuildKit.NewObject("Pedra", root.transform);
            rock.skin = BuildKit.AddMesh(body, BuildKit.SaveMesh(Stone(), meshFolder + "/PedraEmChamas.asset"), Create("Ilhado/VolcanoRock", "PedraEmChamas"), false);
            Plain(rock.skin);
            rock.stone = body.transform;
            rock.trail = FxParticles.Add(root.transform, new FxSpec { name = "Rastro", kind = FxKind.Volume, material = FireMaterials.smoke, loop = true, ratePerMeter = 0.24f, limit = 90, life = new Vector2(2.2f, 4.2f), speed = new Vector2(0f, 0.6f), size = new Vector2(1.9f, 3.3f), turn = new Vector2(0f, 360f), spin = new Vector2(-24f, 24f), mirror = true, colorA = new Color(0.24f, 0.22f, 0.21f, 0.8f), colorB = new Color(0.14f, 0.13f, 0.13f, 0.95f), radius = 0.35f, grow = FxParticles.Curve((0f, 0.45f), (0.3f, 1f), (1f, 1.9f)), fade = FxParticles.Alpha((0f, 0.9f), (0.35f, 0.75f), (1f, 0f)), maxSize = 4f });
            rock.fire = FxParticles.Add(root.transform, new FxSpec { name = "Chama", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 26f, limit = 40, life = new Vector2(0.25f, 0.6f), speed = new Vector2(0f, 1.2f), size = new Vector2(1.4f, 2.8f), colorA = new Color(1f, 0.55f, 0.16f, 0.75f), colorB = new Color(1f, 0.28f, 0.05f, 0.6f), radius = 0.3f, fade = FxParticles.Alpha((0f, 1f), (0.5f, 0.6f), (1f, 0f)), grow = FxParticles.Curve((0f, 1f), (1f, 0.35f)) });
            rock.lamp = Lamp(root.transform, "Luz", 9f);
            return BuildKit.SavePrefab(root, prefabFolder + "/PedraEmChamas.prefab");
        }

        static GameObject Deposit()
        {
            GameObject root = BuildKit.NewObject("Obsidiana", null, Layers.world);
            var deposit = root.AddComponent<VolcanoDeposit>();
            GameObject body = BuildKit.NewObject("Corpo", root.transform, Layers.world);
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.12f, 0f), new Vector3(0.92f, 0.2f, 0.84f), 2, 0.26f, 77, way => way.y > 0.5f ? Swatch.Cinder : way.y > 0f ? Swatch.Basalt : Swatch.BasaltDark);
            BuildKit.AddMesh(body, BuildKit.SaveMesh(kit.ToMesh("Obsidiana"), meshFolder + "/Obsidiana.asset"), BuildKit.Load<Material>(AssetPaths.paletteLitMaterial));
            deposit.body = body.transform;
            var shards = new MeshKit();
            ItemModels.Shards(shards, new Vector3(0f, 0.02f, 0f), 4.6f, 11, 8);
            GameObject glass = BuildKit.NewObject("Cristais", body.transform, Layers.world);
            BuildKit.AddMesh(glass, BuildKit.SaveMesh(shards.ToMesh("ObsidianaCristais"), meshFolder + "/ObsidianaCristais.asset"), Glass());
            FxParticles.Add(body.transform, new FxSpec { name = "Fagulhas", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, play = true, rate = 3.5f, limit = 16, life = new Vector2(1.6f, 3.2f), speed = new Vector2(0.1f, 0.4f), size = new Vector2(0.05f, 0.1f), colorA = hot, colorB = red, rise = new Vector2(0.3f, 0.8f), noise = 0.4f, radius = 0.6f, position = Vector3.up * 0.3f, fade = FxParticles.Alpha((0f, 0f), (0.2f, 1f), (0.6f, 0.7f), (1f, 0f)) });
            var zone = root.AddComponent<SphereCollider>();
            zone.center = new Vector3(0f, 0.5f, 0f);
            zone.radius = 0.85f;
            zone.enabled = false;
            deposit.zone = zone;
            return BuildKit.SavePrefab(root, prefabFolder + "/Obsidiana.prefab");
        }

        static Material Glass()
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "ObsidianaVidro" };
            material.SetColor("_BaseColor", new Color(0.035f, 0.028f, 0.05f, 1f));
            material.SetFloat("_Smoothness", 0.86f);
            material.SetFloat("_Metallic", 0.35f);
            return BuildKit.SaveAsset(material, materialFolder + "/ObsidianaVidro.mat");
        }

        static GameObject Chips()
        {
            GameObject root = BuildKit.NewObject("LascasDeObsidiana");
            Mesh chip = AssetDatabase.LoadAssetAtPath<Mesh>(AssetPaths.meshes + "/Fogo/Lasca.asset");
            FxParticles.Add(root.transform, new FxSpec { name = "Lascas", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = chip, play = true, count = 16, life = new Vector2(0.7f, 1.4f), speed = new Vector2(2f, 5.5f), size = new Vector2(0.06f, 0.2f), colorA = new Color(0.05f, 0.045f, 0.06f, 0.1f), colorB = new Color(0.14f, 0.12f, 0.15f, 0.25f), gravity = 1.6f, spin = new Vector2(-620f, 620f), radius = 0.25f, collide = true });
            FxParticles.Add(root.transform, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, play = true, count = 9, life = new Vector2(0.2f, 0.5f), speed = new Vector2(2f, 6f), size = new Vector2(0.03f, 0.06f), colorA = hot, colorB = red, gravity = 1f, radius = 0.1f, stretch = true, lengthScale = 2f, velocityScale = 0.04f });
            root.AddComponent<VfxPlayer>().lifetime = 1.6f;
            return BuildKit.SavePrefab(root, prefabFolder + "/LascasDeObsidiana.prefab");
        }
    }
}
