using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class KitchenStations
    {
        const string hazePath = "/Fx/FxSmokeDrift.mat";

        public static CookSpot Equip(GameObject root, CraftingStationKind kind, Vector3 workPoint, params Vector3[] points)
        {
            CraftingStation station = root.GetComponent<CraftingStation>();
            if (station == null) station = root.AddComponent<CraftingStation>();
            station.kind = kind;
            station.workPoint = workPoint;
            var spot = root.AddComponent<CookSpot>();
            spot.points = points;
            spot.lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            spot.heats = kind == CraftingStationKind.Campfire || kind == CraftingStationKind.Oven;
            spot.slotSize = kind == CraftingStationKind.Campfire ? 0.3f : 0.42f;
            if (!spot.heats)
            {
                spot.workSound = kind == CraftingStationKind.Mill ? SfxId.MillLoop : kind == CraftingStationKind.Churn ? SfxId.MilkSquirt : SfxId.DoughKnead;
                return spot;
            }
            spot.steam = points.Select((point, index) => Vapor(root.transform, point, index, false)).ToArray();
            spot.smoke = points.Select((point, index) => Vapor(root.transform, point, index, true)).ToArray();
            return spot;
        }

        static ParticleSystem Vapor(Transform parent, Vector3 point, int index, bool burning)
        {
            Material haze = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.materials + hazePath);
            Color light = burning ? new Color(0.16f, 0.14f, 0.14f) : new Color(0.96f, 0.97f, 1f);
            Color deep = burning ? new Color(0.28f, 0.25f, 0.25f) : Color.white;
            var spec = new FxSpec { name = (burning ? "Queimando" : "Vapor") + index, kind = FxKind.Volume, material = haze != null ? haze : BuildKit.Load<Material>(AssetPaths.particleMaterial), loop = true, rate = burning ? 9f : 5f, limit = 24, duration = 2f, life = burning ? new Vector2(1.1f, 2f) : new Vector2(0.9f, 1.6f), speed = burning ? new Vector2(0.4f, 0.7f) : new Vector2(0.22f, 0.4f), size = burning ? new Vector2(0.12f, 0.2f) : new Vector2(0.07f, 0.13f), colorA = light, colorB = deep, turn = new Vector2(0f, 360f), spin = new Vector2(-25f, 25f), mirror = true, shape = ParticleSystemShapeType.Cone, shapeTurn = new Vector3(-90f, 0f, 0f), angle = 9f, radius = 0.07f, framePower = 0.8f, fade = FxParticles.Alpha((0f, 0f), (0.15f, burning ? 0.7f : 0.4f), (0.55f, burning ? 0.4f : 0.22f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.5f), (0.4f, 1.4f), (1f, 2.6f)) };
            ParticleSystem system = FxParticles.Add(parent, spec);
            system.transform.localPosition = point + Vector3.up * 0.08f;
            return system;
        }

        public static void Complete(ItemDefinition item, ItemSpec spec)
        {
            item.mealEffect = spec.meal;
            item.mealSeconds = spec.mealSeconds;
            item.portions = Mathf.Max(1, spec.portions);
            item.portionMeshes = item.portions > 1 ? Enumerable.Range(1, item.portions - 1).Select(eaten => Portion(spec.id, eaten)).ToArray() : new Mesh[0];
        }

        static Mesh Portion(string id, int eaten)
        {
            var kit = new MeshKit();
            foreach (BlenderPart part in BlenderModel.Load("COZINHA/" + id).parts)
            {
                if (part.name.StartsWith("Porcao") && int.Parse(part.name.Substring(6)) < eaten) continue;
                part.AddTo(kit, part.pivot);
            }
            return BuildKit.SaveMesh(kit, ItemBuilder.meshFolder + "/" + id + "_resta" + eaten + ".asset");
        }

        static readonly Dictionary<string, Mesh> pans = new Dictionary<string, Mesh>();

        public static Mesh Pan(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            string path = ItemBuilder.meshFolder + "/" + name + ".asset";
            if (pans.TryGetValue(name, out Mesh known) && known != null) return known;
            var kit = new MeshKit();
            BlenderModel.Load("COZINHA/" + name).AddTo(kit);
            return pans[name] = BuildKit.SaveMesh(kit, path);
        }
    }

    public static partial class BuildingBuilder
    {
        static void AddKitchen(List<Spec> specs)
        {
            Spec fire = specs.FirstOrDefault(spec => spec.id == "fogueira");
            if (fire != null) fire.components += (root, parts, ctx) => KitchenStations.Equip(root, CraftingStationKind.Campfire, new Vector3(0f, 0.8f, 0f), new Vector3(0.095f, 0.18f, 0.54f));
        }
    }
}
