using System.Collections.Generic;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static class SupplyBuilder
    {
        public static void Run() => FireBuilder.Supply();
    }

    public static partial class FireBuilder
    {
        const string supplyPrefabs = AssetPaths.localPrefabs + "/Carga";
        const string supplyMeshes = AssetPaths.meshes + "/Carga";
        const string supplyCrate = AssetPaths.netPrefabs + "/Items/SupplyCrate.prefab";
        const string supplyLibrary = AssetPaths.root + "/Resources/" + SupplyLibrary.resourcePath + ".asset";

        public static void Supply()
        {
            BuildKit.EnsureFolder(supplyPrefabs);
            BuildKit.EnsureFolder(supplyMeshes);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            FireMaterials.Run();
            clod = Clod();
            var library = ScriptableObject.CreateInstance<SupplyLibrary>();
            library.name = SupplyLibrary.resourcePath;
            library.crate = SupplyCratePrefab();
            library.parcel = SupplyParcelPrefab();
            library.plane = SupplyPlanePrefab();
            library.plume = SupplyPlumePrefab();
            library.dust = SupplyDustPrefab();
            library.mouth = SupplyMouthPrefab();
            library.flare = SupplyFlarePrefab();
            BuildKit.SaveAsset(library, supplyLibrary);
            AssetDatabase.SaveAssets();
        }

        static Material SupplyLit() => BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);

        static Material SupplyGlow() => BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);

        static GameObject SupplyPart(BlenderModel model, string file, string part, Transform parent, Vector3 origin, bool glowing, int layer)
        {
            BlenderPart source = model.Part(part);
            GameObject target = BuildKit.NewObject(part, parent, layer);
            target.transform.localPosition = source.pivot - origin;
            BuildKit.AddMesh(target, BuildKit.SaveMesh(source.ToMesh(file + part), supplyMeshes + "/" + file + part + ".asset"), glowing ? SupplyGlow() : SupplyLit(), !glowing);
            return target;
        }

        static Transform SupplyBox(BlenderModel model, Transform parent, int layer, out GameObject[] sides, out GameObject[] tops, out Transform lid)
        {
            GameObject body = SupplyPart(model, "Caixote", "Corpo", parent, Vector3.zero, false, layer);
            Vector3 hinge = model.Part("Tampa").pivot;
            lid = SupplyPart(model, "Caixote", "Tampa", parent, Vector3.zero, false, layer).transform;
            sides = new GameObject[SupplyLoot.originCount];
            tops = new GameObject[SupplyLoot.originCount];
            for (int i = 0; i < sides.Length; i++)
            {
                sides[i] = SupplyPart(model, "Caixote", "Lado" + i, parent, Vector3.zero, false, layer);
                tops[i] = SupplyPart(model, "Caixote", "Topo" + i, lid, hinge, false, layer);
                sides[i].SetActive(i == 0);
                tops[i].SetActive(i == 0);
            }
            return body.transform;
        }

        static ParticleSystem SupplySmoke(Transform parent, Vector3 position)
        {
            return FxParticles.Add(parent, new FxSpec { name = "Fumaca", kind = FxKind.Volume, material = FireMaterials.drift, loop = true, play = false, position = position, rate = 7f, limit = 110, life = new Vector2(10f, 14f), speed = new Vector2(3.4f, 4.6f), size = new Vector2(2.6f, 3.8f), shape = ParticleSystemShapeType.Cone, angle = 4f, radius = 0.12f, shapeTurn = new Vector3(-90f, 0f, 0f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-12f, 12f), framePower = 0.9f, startFrame = new Vector2(0.2f, 0.36f), frameSpan = 0.6f, fade = FxParticles.Alpha((0f, 0f), (0.04f, 0.95f), (0.5f, 0.72f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.3f), (0.25f, 0.9f), (1f, 2.3f)), noise = 0.25f, noiseScale = 0.12f, noiseSpeed = 0.25f, fireLight = 0.4f, fudge = 2f });
        }

        static ParticleSystem SupplyBlink(Transform parent, string name, Vector3 position, Color color)
        {
            return FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = FireMaterials.flash, loop = true, play = true, world = false, rate = 1f, limit = 3, life = new Vector2(0.34f, 0.34f), size = new Vector2(4.8f, 4.8f), radius = 0.001f, position = position, colorA = color, colorB = color, fade = FxParticles.Alpha((0f, 0f), (0.2f, 1f), (1f, 0f)), fudge = -5f });
        }

        static GameObject SupplyCratePrefab()
        {
            BlenderModel model = BlenderModel.Load("CARGA/caixote");
            GameObject root = BuildKit.NewObject("SupplyCrate", null, Layers.item);
            root.AddComponent<NetworkObject>();
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.7f, 0f);
            trigger.size = new Vector3(2.44f, 1.46f, 1.84f);
            GameObject solid = BuildKit.NewObject("Solid", root.transform, Layers.world);
            var blocker = solid.AddComponent<BoxCollider>();
            blocker.center = new Vector3(0f, 0.66f, 0f);
            blocker.size = new Vector3(2.3f, 1.32f, 1.68f);
            var crate = root.AddComponent<SupplyCrate>();
            crate.width = SupplyLoot.width;
            crate.height = SupplyLoot.height;
            crate.title = "Carga aérea";
            crate.openRange = 4.2f;
            crate.keepOpenRange = 6f;
            SupplyBox(model, root.transform, Layers.item, out crate.sides, out crate.tops, out Transform lid);
            GameObject content = SupplyPart(model, "Caixote", "Conteudo", root.transform, Vector3.zero, false, Layers.item);
            crate.redLamps = new GameObject[5];
            crate.greenLamps = new GameObject[5];
            for (int i = 0; i < 5; i++)
            {
                crate.redLamps[i] = SupplyPart(model, "Caixote", "Vermelha" + i, root.transform, Vector3.zero, true, Layers.item);
                crate.greenLamps[i] = SupplyPart(model, "Caixote", "Verde" + i, root.transform, Vector3.zero, true, Layers.item);
                crate.greenLamps[i].SetActive(false);
            }
            crate.redBeacon = SupplyPart(model, "Caixote", "FarolVermelha", root.transform, Vector3.zero, true, Layers.item);
            crate.greenBeacon = SupplyPart(model, "Caixote", "FarolVerde", root.transform, Vector3.zero, true, Layers.item);
            crate.greenBeacon.SetActive(false);
            var lamp = new Vector3(1.09f, 1.72f, -0.86f);
            var movers = new List<ContainerMover> { new ContainerMover { part = lid, openEuler = new Vector3(-104f, 0f, 0f) } };
            crate.visual = CrateBuilder.AddVisual(root, movers, new List<GameObject> { content });
            crate.visual.openSfx = SfxId.ChestOpen;
            crate.visual.pitch = 0.7f;
            crate.visual.openSeconds = 0.9f;
            crate.redBlink = SupplyBlink(root.transform, "PiscaVermelho", lamp, new Color(1f, 0.1f, 0.05f, 0.65f));
            crate.greenBlink = SupplyBlink(root.transform, "PiscaVerde", lamp, new Color(0.15f, 1f, 0.3f, 0.7f));
            crate.greenBlink.gameObject.SetActive(false);
            crate.smoke = SupplySmoke(root.transform, new Vector3(-1.05f, 0.3f, -0.95f));
            GameObject holder = BuildKit.NewObject("Luz", root.transform);
            holder.transform.localPosition = lamp + new Vector3(0f, 0.35f, 0f);
            var light = holder.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 9f;
            light.intensity = 0f;
            light.color = new Color(1f, 0.16f, 0.1f, 1f);
            light.shadows = LightShadows.None;
            crate.glow = light;
            BuildKit.EnsureParentFolder(supplyCrate);
            return BuildKit.SavePrefab(root, supplyCrate);
        }

        static GameObject SupplyParcelPrefab()
        {
            BlenderModel model = BlenderModel.Load("CARGA/caixote");
            BlenderModel cloth = BlenderModel.Load("CARGA/paraquedas");
            GameObject root = BuildKit.NewObject("CargaCaindo");
            var parcel = root.AddComponent<SupplyParcel>();
            GameObject box = BuildKit.NewObject("Caixote", root.transform);
            parcel.box = box.transform;
            SupplyBox(model, box.transform, 0, out parcel.sides, out parcel.tops, out _);
            for (int i = 0; i < 5; i++) SupplyPart(model, "Caixote", "Vermelha" + i, box.transform, Vector3.zero, true, 0);
            SupplyPart(model, "Caixote", "FarolVermelha", box.transform, Vector3.zero, true, 0);
            parcel.blink = SupplyBlink(box.transform, "Pisca", new Vector3(1.09f, 1.72f, -0.86f), new Color(1f, 0.1f, 0.05f, 0.65f));
            GameObject chute = BuildKit.NewObject("Paraquedas", root.transform);
            chute.transform.localPosition = new Vector3(0f, 2.86f, 0f);
            parcel.chute = chute.transform;
            parcel.canopy = SupplyPart(cloth, "Paraquedas", "Velame", chute.transform, Vector3.zero, false, 0).transform;
            parcel.lines = SupplyPart(cloth, "Paraquedas", "Cordas", chute.transform, Vector3.zero, false, 0).transform;
            parcel.straps = SupplyPart(cloth, "Paraquedas", "Tirantes", root.transform, Vector3.zero, false, 0);
            parcel.straps.transform.localPosition = chute.transform.localPosition;
            return BuildKit.SavePrefab(root, supplyPrefabs + "/CargaCaindo.prefab");
        }

        static GameObject SupplyPlanePrefab()
        {
            BlenderModel model = BlenderModel.Load("CARGA/cargueiro");
            BlenderModel crate = BlenderModel.Load("CARGA/caixote");
            GameObject root = BuildKit.NewObject("Cargueiro");
            var plane = root.AddComponent<SupplyPlane>();
            SupplyPart(model, "Cargueiro", "Corpo", root.transform, Vector3.zero, false, 0);
            SupplyPart(model, "Cargueiro", "Brilho", root.transform, Vector3.zero, true, 0);
            plane.ramp = SupplyPart(model, "Cargueiro", "Rampa", root.transform, Vector3.zero, false, 0).transform;
            Mesh blades = BuildKit.SaveMesh(model.Part("Helice").ToMesh("CargueiroHelice"), supplyMeshes + "/CargueiroHelice.asset");
            Mesh disc = BuildKit.SaveMesh(BladeDisc(), meshFolder + "/DiscoDaHelice.asset");
            plane.propellers = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                Vector3 hub = model.Part("Eixo" + i).pivot;
                GameObject propeller = BuildKit.NewObject("Helice" + i, root.transform);
                propeller.transform.localPosition = hub;
                BuildKit.AddMesh(propeller, blades, SupplyLit());
                plane.propellers[i] = propeller.transform;
                GameObject blur = BuildKit.NewObject("Giro" + i, root.transform);
                blur.transform.localPosition = hub + new Vector3(0f, 0f, 0.05f);
                blur.transform.localScale = Vector3.one * 1.14f;
                BuildKit.AddMesh(blur, disc, FireMaterials.blades, false);
            }
            GameObject cargo = BuildKit.NewObject("Carga", root.transform);
            cargo.transform.localPosition = model.Part("Bagageiro").pivot;
            SupplyPart(crate, "Caixote", "Corpo", cargo.transform, Vector3.zero, false, 0);
            SupplyPart(crate, "Caixote", "Tampa", cargo.transform, Vector3.zero, false, 0);
            plane.cargo = cargo.transform;
            Beacon(root.transform, "LuzVermelha", new Vector3(-13.8f, 4.25f, 1.4f), new Color(1f, 0.07f, 0.04f, 0.4f), 1f, 3.2f);
            Beacon(root.transform, "LuzVerde", new Vector3(13.8f, 4.25f, 1.4f), new Color(0.08f, 1f, 0.25f, 0.36f), 1f, 3.2f);
            Beacon(root.transform, "LuzBranca", new Vector3(0f, 8.5f, -11.6f), new Color(1f, 0.95f, 0.85f, 0.6f), 0.1f, 4.4f);
            Beacon(root.transform, "LuzBarriga", new Vector3(0f, -0.1f, 1f), new Color(1f, 0.2f, 0.1f, 0.55f), 0.12f, 4f);
            Beacon(root.transform, "LuzDoPorao", new Vector3(0f, 2.2f, -4.2f), new Color(1f, 0.82f, 0.45f, 0.34f), 1f, 3.4f);
            AudioSource engine = Voice(root, 42f, 760f);
            engine.dopplerLevel = 0.8f;
            engine.priority = 18;
            engine.spread = 50f;
            engine.rolloffMode = AudioRolloffMode.Custom;
            engine.SetCustomCurve(AudioSourceCurveType.CustomRolloff, FxParticles.Curve((0f, 1f), (0.08f, 0.92f), (0.2f, 0.58f), (0.45f, 0.24f), (0.75f, 0.07f), (1f, 0f)));
            plane.engine = engine;
            return BuildKit.SavePrefab(root, supplyPrefabs + "/Cargueiro.prefab");
        }

        static GameObject SupplyPlumePrefab()
        {
            GameObject root = BuildKit.NewObject("SinalDeFumaca");
            SupplySmoke(root.transform, new Vector3(0f, 0.1f, 0f));
            return BuildKit.SavePrefab(root, supplyPrefabs + "/SinalDeFumaca.prefab");
        }

        static GameObject SupplyDustPrefab()
        {
            GameObject root = BuildKit.NewObject("PoeiraDaCarga");
            FxSpec[] parts = { DustRing(34, new Vector2(5f, 9.5f), new Vector2(1.6f, 2.8f), new Vector2(1.4f, 2.8f)), Plume(12, new Vector2(3f, 6f), new Vector2(1.2f, 2.2f), 38f), Clods(18, new Vector2(3.5f, 7.5f), new Vector2(0.05f, 0.16f)) };
            foreach (FxSpec part in parts)
            {
                part.play = true;
                if (part.kind == FxKind.Volume) (part.colorA, part.colorB) = (new Color(0.8f, 0.7f, 0.55f, 1f), new Color(0.66f, 0.57f, 0.45f, 1f));
                FxParticles.Add(root.transform, part);
            }
            return BuildKit.SavePrefab(root, supplyPrefabs + "/PoeiraDaCarga.prefab");
        }

        static GameObject SupplyMouthPrefab()
        {
            GameObject root = BuildKit.NewObject("BocaDoTeto");
            var warm = new Color(1f, 0.93f, 0.76f, 0.5f);
            var soft = new Color(1f, 0.93f, 0.76f, 0.13f);
            FxParticles.Add(root.transform, new FxSpec { name = "Ceu", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, play = true, world = false, prewarm = true, rate = 2f, limit = 4, life = new Vector2(1f, 1f), size = new Vector2(19f, 19f), radius = 0.001f, position = new Vector3(0f, 0.6f, 0f), flat = true, colorA = warm, colorB = warm, fade = FxParticles.Alpha((0f, 0f), (0.5f, 1f), (1f, 0f)), maxSize = 6f });
            FxParticles.Add(root.transform, new FxSpec { name = "Facho", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, play = true, world = false, prewarm = true, rate = 2f, limit = 4, life = new Vector2(1.6f, 1.6f), size = new Vector2(11f, 15f), aspect = 7f, radius = 0.4f, position = new Vector3(0f, -36f, 0f), upright = true, colorA = soft, colorB = soft, fade = FxParticles.Alpha((0f, 0f), (0.5f, 1f), (1f, 0f)), maxSize = 8f });
            FxParticles.Add(root.transform, new FxSpec { name = "Pedrinhas", kind = FxKind.Chunk, material = FireMaterials.chunk, mesh = clod, loop = true, play = true, rate = 9f, limit = 70, life = new Vector2(3.5f, 5f), size = new Vector2(0.12f, 0.5f), radius = 5f, thickness = 0.4f, shape = ParticleSystemShapeType.Circle, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, -1f, 0f), gravity = 1f, spin = new Vector2(-240f, 240f) });
            GameObject holder = BuildKit.NewObject("Luz", root.transform);
            holder.transform.localPosition = new Vector3(0f, -2f, 0f);
            holder.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var light = holder.AddComponent<Light>();
            light.type = LightType.Spot;
            light.spotAngle = 26f;
            light.innerSpotAngle = 12f;
            light.range = 190f;
            light.intensity = 900f;
            light.color = new Color(1f, 0.93f, 0.78f, 1f);
            light.shadows = LightShadows.None;
            return BuildKit.SavePrefab(root, supplyPrefabs + "/BocaDoTeto.prefab");
        }

        static GameObject SupplyFlarePrefab()
        {
            GameObject root = BuildKit.NewObject("FogueteDeSinal");
            var shot = root.AddComponent<SupplyFlareShot>();
            var hot = new Color(1f, 0.32f, 0.2f, 0.95f);
            FxParticles.Add(root.transform, new FxSpec { name = "Brasa", kind = FxKind.Glow, material = FireMaterials.flash, loop = true, play = true, world = false, prewarm = true, rate = 22f, limit = 8, life = new Vector2(0.12f, 0.2f), size = new Vector2(2.6f, 4.2f), radius = 0.01f, colorA = hot, colorB = hot, fade = FxParticles.Alpha((0f, 1f), (1f, 0f)) });
            FxParticles.Add(root.transform, new FxSpec { name = "Rastro", kind = FxKind.Volume, material = FireMaterials.drift, loop = true, play = true, rate = 14f, limit = 120, life = new Vector2(3f, 5f), size = new Vector2(0.7f, 1.2f), radius = 0.05f, turn = new Vector2(0f, 360f), colorA = new Color(1f, 0.52f, 0.42f, 1f), colorB = new Color(1f, 0.66f, 0.55f, 1f), framePower = 0.9f, startFrame = new Vector2(0.2f, 0.36f), frameSpan = 0.6f, fade = FxParticles.Alpha((0f, 0f), (0.08f, 0.8f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (1f, 2.4f)) });
            GameObject holder = BuildKit.NewObject("Luz", root.transform);
            var light = holder.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 46f;
            light.intensity = 0f;
            light.color = new Color(1f, 0.38f, 0.25f, 1f);
            light.shadows = LightShadows.None;
            shot.glow = light;
            return BuildKit.SavePrefab(root, supplyPrefabs + "/FogueteDeSinal.prefab");
        }
    }
}
