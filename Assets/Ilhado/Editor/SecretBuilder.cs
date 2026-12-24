using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class SecretBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Segredos";
        const string prefabFolder = AssetPaths.localPrefabs + "/Segredos";
        static readonly Swatch[] glows = { Swatch.LightBlade, Swatch.Gold, Swatch.LightBladeRed };

        public static MeshKit Card(string id)
        {
            var kit = new MeshKit();
            BlenderModel.Load("PORTAS/" + id).AddTo(kit);
            return kit;
        }

        public static StorageModel Crate()
        {
            BlenderModel source = BlenderModel.Load("PORTAS/cofre");
            var model = new StorageModel(1.1f, 0.62f, 0.66f);
            source.Part("corpo").AddTo(model.body, source.Part("corpo").pivot);
            source.Part("brilho").AddTo(model.glow, source.Part("brilho").pivot);
            source.Part("conteudo").AddTo(model.fill, source.Part("conteudo").pivot);
            BlenderPart lid = source.Part("tampa");
            lid.AddTo(model.Hinge("Tampa", lid.pivot, new Vector3(-74f, 0f, 0f), 0.1f, 1f).kit, Vector3.zero);
            return model;
        }

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            var lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            var glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            var library = ScriptableObject.CreateInstance<SecretLibrary>();
            library.name = SecretLibrary.resourcePath;
            library.doors = new GameObject[SecretVault.tones.Length];
            for (int i = 0; i < library.doors.Length; i++) library.doors[i] = Door(SecretVault.tones[i], glows[i], lit, glow);
            library.papers = Papers(lit, glow);
            BuildKit.SaveAsset(library, AssetPaths.root + "/Resources/" + SecretLibrary.resourcePath + ".asset");
            AssetDatabase.SaveAssets();
        }

        static GameObject Door(string tone, Swatch swatch, Material lit, Material glow)
        {
            BlenderModel model = BlenderModel.Load("PORTAS/porta_" + tone);
            GameObject root = BuildKit.NewObject("PortaEspecial_" + tone, null, Layers.world);
            var door = root.AddComponent<SecretDoor>();
            GameObject Piece(string name, Transform parent, Material material, bool shadows)
            {
                GameObject piece = BuildKit.NewObject(name, parent, Layers.world);
                BuildKit.AddMesh(piece, BuildKit.SaveMesh(model.Part(name).ToMesh(tone + "_" + name), meshFolder + "/" + tone + "_" + name + ".asset"), material, shadows);
                return piece;
            }
            void Box(GameObject host, Vector3 low, Vector3 high, bool trigger = false)
            {
                var box = host.AddComponent<BoxCollider>();
                box.center = (low + high) * 0.5f;
                box.size = high - low;
                box.isTrigger = trigger;
            }
            GameObject frame = Piece("moldura", root.transform, lit, true);
            Box(frame, new Vector3(0.95f, 0f, -0.3f), new Vector3(1.66f, 3f, 0.3f));
            Box(frame, new Vector3(-1.66f, 0f, -0.3f), new Vector3(-0.95f, 3f, 0.3f));
            Box(frame, new Vector3(-1.69f, 2.55f, -0.38f), new Vector3(1.69f, 3.03f, 0.38f));
            Box(frame, new Vector3(-0.98f, -0.05f, -0.25f), new Vector3(0.98f, 0.028f, 0.25f));
            Piece("leitor", root.transform, lit, true);
            door.clamp = Piece("tranca", root.transform, lit, true).transform;
            GameObject use = BuildKit.NewObject("Uso", root.transform, Layers.world);
            use.AddComponent<SecretDoorUse>().door = door;
            Transform Leaf(string name, float low, float high, float back, float front)
            {
                GameObject leaf = Piece(name, use.transform, lit, true);
                Box(leaf, new Vector3(low, 0f, back), new Vector3(high, 2.6f, front));
                return leaf.transform;
            }
            door.leadRight = Leaf("folha_guia_d", 0f, 0.52f, 0.02f, 0.166f);
            door.leadLeft = Leaf("folha_guia_e", -0.52f, 0f, 0.02f, 0.166f);
            door.backRight = Leaf("folha_fundo_d", 0.46f, 1f, -0.166f, -0.02f);
            door.backLeft = Leaf("folha_fundo_e", -1f, -0.46f, -0.166f, -0.02f);
            GameObject reader = BuildKit.NewObject("Leitores", use.transform, Layers.item);
            Box(reader, new Vector3(1.05f, 1f, 0.24f), new Vector3(1.5f, 1.66f, 0.5f), true);
            Box(reader, new Vector3(-1.45f, 1.02f, -0.42f), new Vector3(-1.09f, 1.48f, -0.24f), true);
            door.reader = reader;
            GameObject closed = BuildKit.NewObject("Trancada", root.transform, Layers.world);
            Piece("luz_fechada", closed.transform, glow, false);
            Piece("miolo", closed.transform, lit, false);
            door.lockedGlow = closed;
            door.openGlow = Piece("luz_aberta", root.transform, glow, false);
            door.deniedGlow = Piece("luz_negada", root.transform, glow, false);
            door.openGlow.SetActive(false);
            door.deniedGlow.SetActive(false);
            door.lockedColor = Palette.ColorOf(swatch);
            door.openColor = Palette.ColorOf(Swatch.LightBladeGreen);
            door.deniedColor = Palette.ColorOf(Swatch.Ember);
            GameObject lampHost = BuildKit.NewObject("Luz", root.transform);
            lampHost.transform.localPosition = new Vector3(0f, 2.35f, 0.95f);
            var light = lampHost.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = door.lockedColor;
            light.range = 5.5f;
            light.intensity = door.lampIntensity;
            light.shadows = LightShadows.None;
            light.enabled = false;
            lampHost.AddComponent<LampShade>().target = light;
            door.lamp = light;
            door.steam = new[] { Steam(root.transform, -1f), Steam(root.transform, 1f) };
            door.dust = Dust(root.transform);
            return BuildKit.SavePrefab(root, prefabFolder + "/PortaEspecial_" + tone + ".prefab");
        }

        static ParticleSystem Steam(Transform parent, float side)
        {
            ParticleSystem system = FxParticles.Add(parent, new FxSpec { name = "Vapor", kind = FxKind.Glow, material = FireMaterials.vapor, duration = 1.1f, rate = 46f, limit = 70, life = new Vector2(0.55f, 1.25f), speed = new Vector2(1.4f, 2.8f), size = new Vector2(0.1f, 0.2f), turn = new Vector2(0f, 360f), shape = ParticleSystemShapeType.Cone, angle = 11f, radius = 0.03f, shapeTurn = new Vector3(38f, side * 24f, 0f), position = new Vector3(side * 0.42f, 2.52f, 0.3f), rise = new Vector2(0.1f, 0.4f), drag = 0.12f, dragSpeed = 0.3f, colorA = new Color(0.8f, 0.84f, 0.88f, 0.5f), colorB = new Color(0.95f, 0.97f, 1f, 0.32f), grow = FxParticles.Curve((0f, 0.35f), (1f, 3.4f)), fade = FxParticles.Alpha((0f, 0f), (0.1f, 0.9f), (0.45f, 0.45f), (1f, 0f)) });
            return system;
        }

        static ParticleSystem Dust(Transform parent)
        {
            return FxParticles.Add(parent, new FxSpec { name = "Poeira", kind = FxKind.Glow, material = FireMaterials.vapor, duration = 2.6f, rate = 24f, limit = 80, life = new Vector2(0.9f, 1.9f), speed = new Vector2(0.15f, 0.6f), size = new Vector2(0.12f, 0.28f), turn = new Vector2(0f, 360f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(1.8f, 0.04f, 0.5f), shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, 0.08f, 0f), rise = new Vector2(0.05f, 0.18f), colorA = new Color(0.62f, 0.6f, 0.56f, 0.34f), colorB = new Color(0.74f, 0.72f, 0.68f, 0.2f), grow = FxParticles.Curve((0f, 0.5f), (1f, 2.4f)), fade = FxParticles.Alpha((0f, 0f), (0.15f, 0.8f), (0.6f, 0.4f), (1f, 0f)) });
        }

        static SecretLibrary.Paper[] Papers(Material lit, Material glow)
        {
            var papers = new List<SecretLibrary.Paper>();
            foreach (BlenderPart part in BlenderModel.Load("PORTAS/papeis").parts)
            {
                if (part.name.EndsWith("_brilho", StringComparison.Ordinal)) continue;
                GameObject root = BuildKit.NewObject("Papel_" + part.name, null, Layers.item);
                Mesh mesh = BuildKit.SaveMesh(part.ToMesh(part.name), meshFolder + "/papel_" + part.name + ".asset");
                BuildKit.AddMesh(BuildKit.NewObject("Modelo", root.transform, Layers.item), mesh, lit);
                Bounds bounds = mesh.bounds;
                BlenderModel all = BlenderModel.Load("PORTAS/papeis");
                if (all.Has(part.name + "_brilho")) BuildKit.AddMesh(BuildKit.NewObject("Brilho", root.transform, Layers.item), BuildKit.SaveMesh(all.Part(part.name + "_brilho").ToMesh(part.name + "_brilho"), meshFolder + "/papel_" + part.name + "_brilho.asset"), glow, false);
                var box = root.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.center = new Vector3(bounds.center.x, Mathf.Max(bounds.size.y, 0.16f) * 0.5f, bounds.center.z);
                box.size = new Vector3(Mathf.Max(bounds.size.x, 0.26f) + 0.06f, Mathf.Max(bounds.size.y, 0.16f), Mathf.Max(bounds.size.z, 0.26f) + 0.06f);
                root.AddComponent<SecretPaper>();
                papers.Add(new SecretLibrary.Paper { model = part.name, prefab = BuildKit.SavePrefab(root, prefabFolder + "/Papel_" + part.name + ".prefab") });
            }
            return papers.ToArray();
        }
    }
}
