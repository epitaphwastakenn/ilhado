using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        static readonly Vector3 stationIconEuler = new Vector3(20f, 152f, 0f);

        static void AddStations(List<Spec> specs, Context context)
        {
            specs.Add(WorkbenchSpec(context));
            specs.Add(WeaponBenchSpec(context));
            specs.Add(AnvilSpec(context));
            AddKitchen(specs);
            Spec fire = specs.FirstOrDefault(spec => spec.id == "fogueira");
            if (fire == null) return;
            fire.description = "Ilumina a noite e esquenta. Fique perto dela para cozinhar carne, peixe, milho e ensopado.";
            fire.item.description = fire.description;
            EditorUtility.SetDirty(fire.item);
            fire.components += (root, parts, ctx) => AddStation(root, CraftingStationKind.Campfire, new Vector3(0f, 0.8f, 0f));
        }

        public static void AddWorldCampfire(GameObject campfire)
        {
            GameObject reach = BuildKit.NewObject("Cozinhar", campfire.transform, Layers.item);
            var trigger = reach.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.25f, 0f);
            trigger.radius = 0.6f;
            AddStation(campfire, CraftingStationKind.Campfire, new Vector3(0f, 0.8f, 0f));
        }

        static void AddStation(GameObject root, CraftingStationKind kind, Vector3 workPoint)
        {
            CraftingStation station = root.GetComponent<CraftingStation>();
            if (station == null) station = root.AddComponent<CraftingStation>();
            station.kind = kind;
            station.workPoint = workPoint;
        }

        static Spec WorkbenchSpec(Context context)
        {
            const string description = "Bancada de marceneiro. Fique perto dela para fabricar caixas, cama, lampiões, mochila e as outras estações.";
            var info = new ItemInfo { id = "bancada", name = "Bancada de Trabalho", description = description, size = new Vector2Int(3, 2), price = 110, scale = 0.24f, build = StationModels.Workbench };
            return StationSpec(context, info, BuildTier.Wood, 450f, CraftingStationKind.Bench, new Vector3(0f, 1.15f, 0f), new Bounds(new Vector3(0f, 0.84f, 0.02f), new Vector3(1.94f, 1.68f, 0.94f)), root =>
            {
                AddBox(root, new Vector3(0f, 0.46f, 0f), new Vector3(1.94f, 0.92f, 0.84f));
                AddBox(root, new Vector3(0f, 1.29f, -0.4f), new Vector3(1.8f, 0.74f, 0.1f));
            });
        }

        static Spec WeaponBenchSpec(Context context)
        {
            const string description = "Bancada com prensa de recarga. Fique perto dela para fabricar munição, granadas e C4.";
            var info = new ItemInfo { id = "bancada_armas", name = "Bancada de Armas", description = description, size = new Vector2Int(3, 2), price = 260, scale = 0.23f, build = StationModels.WeaponBench };
            return StationSpec(context, info, BuildTier.Wood, 600f, CraftingStationKind.WeaponBench, new Vector3(0f, 1.15f, 0f), new Bounds(new Vector3(0f, 0.85f, 0f), new Vector3(2.04f, 1.7f, 0.86f)), root =>
            {
                AddBox(root, new Vector3(0f, 0.47f, 0f), new Vector3(2.02f, 0.94f, 0.84f));
                AddBox(root, new Vector3(0f, 1.32f, -0.39f), new Vector3(1.96f, 0.76f, 0.07f));
            });
        }

        static Spec AnvilSpec(Context context)
        {
            const string description = "Bigorna de ferro em cima de um toco. Fique perto dela para forjar ferramentas e armas brancas.";
            var info = new ItemInfo { id = "bigorna", name = "Bigorna", description = description, size = new Vector2Int(2, 2), price = 220, scale = 0.4f, build = StationModels.Anvil };
            return StationSpec(context, info, BuildTier.Metal, 1200f, CraftingStationKind.Anvil, new Vector3(0f, 1.05f, 0f), new Bounds(new Vector3(0f, 0.47f, 0f), new Vector3(1.3f, 0.94f, 0.86f)), root =>
            {
                AddBox(root, new Vector3(0f, 0.22f, 0f), new Vector3(0.72f, 0.44f, 0.72f));
                AddBox(root, new Vector3(0.04f, 0.65f, 0f), new Vector3(1.06f, 0.42f, 0.28f));
                AddBox(root, new Vector3(-0.55f, 0.15f, 0.26f), new Vector3(0.32f, 0.3f, 0.32f));
            });
        }

        static Spec StationSpec(
            Context context,
            ItemInfo info,
            BuildTier tier,
            float maxHealth,
            CraftingStationKind kind,
            Vector3 workPoint,
            Bounds bounds,
            System.Action<GameObject> colliders)
        {
            ItemDefinition item = PlaceableItem(context, info);
            item.iconEuler = stationIconEuler;
            EditorUtility.SetDirty(item);
            return new Spec
            {
                id = info.id,
                displayName = info.name,
                description = info.description,
                kind = PieceKind.Placeable,
                tier = tier,
                maxHealth = maxHealth,
                cost = Cost(item, 1),
                boundsCenter = bounds.center,
                boundsSize = bounds.size,
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = stationIconEuler,
                visual = (parts, ctx) => AddPart(parts, parts.visual, "Corpo", CachedMesh(ctx, info.id, () => SingleKit(info.build)), ctx.lit),
                colliders = (root, parts) => colliders(root),
                components = (root, parts, ctx) => AddStation(root, kind, workPoint)
            };
        }
    }
}
