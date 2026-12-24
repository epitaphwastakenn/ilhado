using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CrateBuilder
    {
        sealed class Design
        {
            public CrateStyle style;
            public string file;
            public string title;
            public bool masculine;
            public Func<StorageModel> model;
            public SfxId openSfx = SfxId.ChestOpen;
            public float pitch = 1f;
            public float seconds = 0.55f;
            public Vector3 refill;
        }

        public const string meshFolder = AssetPaths.meshes + "/Storage";
        const string prefabFolder = AssetPaths.netPrefabs + "/Items";

        static IEnumerable<Design> Designs()
        {
            yield return new Design { style = CrateStyle.Wood, file = "LootCrate", title = "Caixa de madeira", model = () => StorageModels.WoodCrate(0.94f, 0.51f, 0.64f, false) };
            yield return new Design { style = CrateStyle.Military, file = "MilitaryCrate", title = "Caixa militar", model = StorageModels.Military, pitch = 0.85f };
            yield return new Design { style = CrateStyle.Medical, file = "MedicalCrate", title = "Armário de remédios", masculine = true, model = StorageModels.Medical, openSfx = SfxId.DoorOpen, pitch = 1.5f };
            yield return new Design { style = CrateStyle.Police, file = "PoliceCrate", title = "Armário da polícia", masculine = true, model = StorageModels.Police, openSfx = SfxId.DoorOpen, pitch = 1.25f, seconds = 0.7f };
            yield return new Design { style = CrateStyle.Tools, file = "ToolCrate", title = "Carrinho de ferramentas", masculine = true, model = StorageModels.Tools, pitch = 1.25f };
            yield return new Design { style = CrateStyle.Fridge, file = "FridgeCrate", title = "Geladeira", model = StorageModels.Fridge, openSfx = SfxId.DoorOpen, pitch = 1.35f, seconds = 0.65f };
            yield return new Design { style = CrateStyle.Kitchen, file = "KitchenCrate", title = "Armário de cozinha", masculine = true, model = StorageModels.Kitchen, openSfx = SfxId.DoorOpen, pitch = 1.45f };
            yield return new Design { style = CrateStyle.Wardrobe, file = "WardrobeCrate", title = "Guarda-roupa", masculine = true, model = StorageModels.Wardrobe, openSfx = SfxId.DoorOpen, pitch = 1.1f, seconds = 0.75f };
            yield return new Design { style = CrateStyle.Dresser, file = "DresserCrate", title = "Cômoda", model = StorageModels.Dresser, openSfx = SfxId.DoorOpen, pitch = 1.6f };
            yield return new Design { style = CrateStyle.Market, file = "MarketCrate", title = "Caixa de mercadorias", model = StorageModels.Market, pitch = 1.35f };
            yield return new Design { style = CrateStyle.Register, file = "RegisterCrate", title = "Balcão do caixa", masculine = true, model = StorageModels.Register, openSfx = SfxId.Coin, pitch = 0.95f, seconds = 0.6f };
            yield return new Design { style = CrateStyle.Old, file = "OldChest", title = "Baú antigo", masculine = true, model = StorageModels.Old, pitch = 0.8f, seconds = 0.8f };
            yield return new Design { style = CrateStyle.Altar, file = "AltarChest", title = "Relicário do altar", masculine = true, model = StorageModels.Altar, pitch = 0.9f, seconds = 0.8f };
            yield return new Design { style = CrateStyle.Office, file = "OfficeCrate", title = "Arquivo", masculine = true, model = StorageModels.Office, openSfx = SfxId.DoorOpen, pitch = 1.5f };
            yield return new Design { style = CrateStyle.Cooler, file = "CoolerCrate", title = "Caixa térmica", model = StorageModels.Cooler, pitch = 1.2f };
            yield return new Design { style = CrateStyle.Hazmat, file = "HazmatCrate", title = "Maleta de contenção", model = StorageModels.Hazmat, pitch = 1.05f, seconds = 0.6f, refill = new Vector3(34f, 48f, 60f) };
            yield return new Design { style = CrateStyle.Containment, file = "ContainmentCrate", title = "Cofre do núcleo", masculine = true, model = StorageModels.Containment, pitch = 0.62f, seconds = 1.3f, refill = new Vector3(75f, 100f, 130f) };
            yield return new Design { style = CrateStyle.Sealed, file = "SealedCrate", title = "Cofre selado", masculine = true, model = SecretBuilder.Crate, pitch = 0.8f, seconds = 0.95f, refill = new Vector3(6000f, 6000f, 6000f) };
        }

        public static void Run(Material lit, Material glow)
        {
            foreach (Design design in Designs()) Build(design, lit, glow);
        }

        public static IEnumerable<(string name, StorageModel model)> Models()
        {
            foreach (Design design in Designs()) yield return (design.file, design.model());
        }

        public static GameObject[] LoadPrefabs()
        {
            var prefabs = new GameObject[Enum.GetValues(typeof(CrateStyle)).Length];
            foreach (Design design in Designs()) prefabs[(int)design.style] = BuildKit.Load<GameObject>(PathOf(design));
            return prefabs;
        }

        static string PathOf(Design design) => prefabFolder + "/" + design.file + ".prefab";

        static void Build(Design design, Material lit, Material glow)
        {
            StorageModel model = design.model();
            GameObject root = BuildKit.NewObject(design.file, null, Layers.item);
            root.AddComponent<NetworkObject>();
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, model.size.y * 0.5f + 0.02f, 0f);
            trigger.size = model.size + new Vector3(0.1f, 0.1f, 0.1f);
            GameObject visual = BuildKit.NewObject("Modelo", root.transform, Layers.item);
            visual.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var movers = new List<ContainerMover>();
            var contents = new List<GameObject>();
            Assemble(model, visual.transform, movers, contents, (parent, name, kit, glowing) =>
            {
                GameObject part = BuildKit.NewObject(name, parent, Layers.item);
                BuildKit.AddMesh(part, BuildKit.SaveMesh(kit, meshFolder + "/" + design.file + name + ".asset"), glowing ? glow : lit, !glowing);
                return part;
            });
            GameObject solid = BuildKit.NewObject("Solid", root.transform, Layers.world);
            var blocker = solid.AddComponent<BoxCollider>();
            blocker.center = new Vector3(0f, model.size.y * 0.5f, 0f);
            blocker.size = model.size;
            var crate = root.AddComponent<LootCrate>();
            crate.width = design.style == CrateStyle.Containment || design.style == CrateStyle.Sealed ? 9 : design.style == CrateStyle.Military || design.style == CrateStyle.Hazmat ? 7 : 6;
            crate.height = design.style == CrateStyle.Containment || design.style == CrateStyle.Sealed ? 6 : 4;
            if (design.refill.x > 0f)
            {
                crate.refillMinMinutes = design.refill.x;
                crate.refillMaxMinutes = design.refill.y;
                crate.staleMinutes = design.refill.z;
            }
            crate.title = design.title;
            crate.masculine = design.masculine;
            crate.openRange = 4f;
            crate.keepOpenRange = 6f;
            crate.style = design.style;
            crate.lootTableId = string.Empty;
            crate.visual = AddVisual(root, movers, contents);
            crate.visual.openSfx = design.openSfx;
            crate.visual.pitch = design.pitch;
            crate.visual.openSeconds = design.seconds;
            BuildKit.SavePrefab(root, PathOf(design));
        }

        public static ContainerVisual AddVisual(GameObject root, List<ContainerMover> movers, List<GameObject> contents)
        {
            var visual = root.AddComponent<ContainerVisual>();
            visual.movers = movers.ToArray();
            visual.contents = contents.ToArray();
            visual.renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            foreach (GameObject content in contents) content.SetActive(false);
            return visual;
        }

        public static void Assemble(StorageModel model, Transform root, List<ContainerMover> movers, List<GameObject> contents, Func<Transform, string, MeshKit, bool, GameObject> add)
        {
            add(root, "Corpo", model.body, false);
            if (model.glow.vertexCount > 0) add(root, "Brilho", model.glow, true);
            if (model.fill.vertexCount > 0) contents.Add(add(root, "Conteudo", model.fill, false));
            var placed = new Dictionary<StorageModel.Part, Transform>();
            foreach (StorageModel.Part part in model.parts)
            {
                GameObject pivot = add(part.parent != null ? placed[part.parent] : root, part.name, part.kit, false);
                pivot.transform.localPosition = part.pivot;
                placed[part] = pivot.transform;
                movers.Add(new ContainerMover { part = pivot.transform, openEuler = part.openEuler, openOffset = part.openOffset, start = part.start, end = part.end });
                if (part.fill.vertexCount > 0) contents.Add(add(pivot.transform, part.name + "Conteudo", part.fill, false));
            }
        }
    }
}
