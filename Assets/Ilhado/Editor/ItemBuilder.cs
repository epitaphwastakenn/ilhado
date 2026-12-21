using Unity.Netcode;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ItemBuilder
    {
        public const string meshFolder = AssetPaths.meshes + "/Items";

        public static void Run()
        {
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            foreach (ItemSpec spec in ItemSpecs.All()) BuildItem(spec, lit);
            BuildWorldItem(lit);
            BuildGroundLoot(lit);
            BuildDeathBag(lit);
            BuildCrate(false, lit);
            BuildCrate(true, lit);
            AssetDatabase.SaveAssets();
        }

        public static string ItemPath(ItemSpec spec) => AssetPaths.itemsFolder + "/" + spec.folder + "/" + spec.id + ".asset";

        static ItemDefinition BuildItem(ItemSpec spec, Material lit)
        {
            Mesh mesh = BuildKit.SaveMesh(ItemModels.Build(spec.id), meshFolder + "/" + spec.id + ".asset");
            string path = ItemPath(spec);
            var existing = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.name = spec.id;
            item.id = spec.id;
            item.displayName = spec.name;
            item.description = spec.description;
            item.category = spec.category;
            item.rarity = spec.rarity;
            item.width = spec.width;
            item.height = spec.height;
            item.maxStack = Mathf.Max(1, spec.stack);
            item.price = spec.price;
            item.icon = existing != null ? existing.icon : null;
            item.mesh = mesh;
            item.material = lit;
            item.iconEuler = spec.iconEuler;
            Bounds bounds = mesh.bounds;
            item.holdOffset = new Vector3(-bounds.center.x, -bounds.center.y, 0.03f - bounds.center.z);
            if (spec.id == AirstrikeSystem.itemId) item.holdOffset = new Vector3(0f, 0f, 0.03f) - AirstrikeRadio.grip;
            item.holdEuler = Vector3.zero;
            item.clothingSlot = spec.category == ItemCategory.Clothing ? spec.slot : ClothingSlot.None;
            item.storageWidth = spec.storageWidth;
            item.storageHeight = spec.storageHeight;
            item.armor = spec.armor;
            item.tint = Palette.ColorOf(spec.tint);
            item.wornStyle = spec.wornStyle;
            item.weapon = null;
            item.food = spec.food;
            item.water = spec.water;
            item.health = spec.health;
            item.stamina = spec.stamina;
            item.useTime = spec.useTime;
            item.spawnPrefab = null;
            item.placeKey = string.Empty;
            item.effects = new ModEffect[0];
            return BuildKit.SaveAsset(item, path);
        }

        static void BuildWorldItem(Material lit)
        {
            Mesh parcel = BuildKit.SaveMesh(ItemModels.Parcel(), meshFolder + "/WorldItemParcel.asset");
            GameObject root = BuildKit.NewObject("WorldItem", null, Layers.item);
            root.AddComponent<NetworkObject>();
            var collider = root.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.center = new Vector3(0f, 0.15f, 0f);
            collider.size = new Vector3(0.4f, 0.3f, 0.4f);
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.item);
            GameObject meshObject = BuildKit.NewObject("Mesh", visual.transform, Layers.item);
            MeshRenderer renderer = BuildKit.AddMesh(meshObject, parcel, lit);
            var worldItem = root.AddComponent<WorldItem>();
            worldItem.visual = visual.transform;
            worldItem.meshFilter = meshObject.GetComponent<MeshFilter>();
            worldItem.meshRenderer = renderer;
            worldItem.pickupCollider = collider;
            BuildKit.SavePrefab(root, AssetPaths.worldItemPrefab);
        }

        static void BuildGroundLoot(Material lit)
        {
            var paints = new[] { Swatch.White, Swatch.LeafLight, Swatch.ClothBlue, Swatch.LichPurple, Swatch.Gold, Swatch.Red };
            GameObject root = BuildKit.NewObject("GroundLoot", null, Layers.item);
            var collider = root.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(0.3f, 0.2f, 0.3f);
            GameObject meshObject = BuildKit.NewObject("Mesh", root.transform, Layers.item);
            var view = root.AddComponent<GroundLootView>();
            view.rarityRings = new Mesh[paints.Length];
            for (int i = 1; i < paints.Length; i++) view.rarityRings[i] = BuildKit.SaveMesh(RarityRing(paints[i]), meshFolder + "/GroundRing" + i + ".asset");
            view.meshRenderer = BuildKit.AddMesh(meshObject, null, lit);
            view.meshFilter = meshObject.GetComponent<MeshFilter>();
            GameObject ringObject = BuildKit.NewObject("Ring", root.transform, Layers.item);
            view.ringRenderer = BuildKit.AddMesh(ringObject, view.rarityRings[1], lit, false);
            view.ringFilter = ringObject.GetComponent<MeshFilter>();
            view.pickupCollider = collider;
            BuildKit.SavePrefab(root, AssetPaths.groundLootPrefab);
        }

        static MeshKit RarityRing(Swatch paint)
        {
            const int sides = 14;
            const float height = 0.006f;
            const float inner = 0.93f;
            var kit = new MeshKit();
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                float c = (i + 1) * Mathf.PI * 2f / sides;
                var from = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                var to = new Vector3(Mathf.Sin(c), 0f, Mathf.Cos(c));
                Vector3 lift = Vector3.up * height;
                kit.QuadFacing(from * inner + lift, to * inner + lift, to + lift, from + lift, Vector3.up, paint);
            }
            return kit;
        }

        static void BuildDeathBag(Material lit)
        {
            Mesh mesh = BuildKit.SaveMesh(ItemModels.DuffelBag(), meshFolder + "/DeathBag.asset");
            GameObject root = BuildKit.NewObject("DeathBag", null, Layers.item);
            root.AddComponent<NetworkObject>();
            var collider = root.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.center = new Vector3(0f, 0.22f, 0f);
            collider.size = new Vector3(0.95f, 0.5f, 0.55f);
            GameObject meshObject = BuildKit.NewObject("Mesh", root.transform, Layers.item);
            BuildKit.AddMesh(meshObject, mesh, lit);
            var bag = root.AddComponent<DeathBag>();
            bag.width = 10;
            bag.height = 10;
            bag.title = "Mochila";
            bag.openRange = 4f;
            bag.keepOpenRange = 6f;
            bag.lifetimeMinutes = 20f;
            BuildKit.SavePrefab(root, AssetPaths.deathBagPrefab);
        }

        static void BuildCrate(bool military, Material lit)
        {
            string label = military ? "MilitaryCrate" : "LootCrate";
            Mesh body = BuildKit.SaveMesh(ItemModels.CrateBody(military), meshFolder + "/" + label + "Body.asset");
            Mesh lid = BuildKit.SaveMesh(ItemModels.CrateLid(military), meshFolder + "/" + label + "Lid.asset");
            Vector3 size = military ? new Vector3(1.04f, 0.47f, 0.58f) : new Vector3(0.94f, 0.51f, 0.64f);
            GameObject root = BuildKit.NewObject(label, null, Layers.item);
            root.AddComponent<NetworkObject>();
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, size.y * 0.5f + 0.04f, 0f);
            trigger.size = size + new Vector3(0.1f, 0.12f, 0.1f);
            GameObject bodyObject = BuildKit.NewObject("Body", root.transform, Layers.item);
            BuildKit.AddMesh(bodyObject, body, lit);
            GameObject lidPivot = BuildKit.NewObject("Lid", root.transform, Layers.item);
            lidPivot.transform.localPosition = military ? new Vector3(0f, 0.46f, 0.275f) : new Vector3(0f, 0.5f, 0.31f);
            GameObject lidMesh = BuildKit.NewObject("LidMesh", lidPivot.transform, Layers.item);
            BuildKit.AddMesh(lidMesh, lid, lit);
            GameObject solid = BuildKit.NewObject("Solid", root.transform, Layers.world);
            var blocker = solid.AddComponent<BoxCollider>();
            blocker.center = new Vector3(0f, size.y * 0.5f, 0f);
            blocker.size = size;
            var crate = root.AddComponent<LootCrate>();
            crate.width = military ? 7 : 6;
            crate.height = 4;
            crate.title = military ? "Caixa militar" : "Caixa de madeira";
            crate.openRange = 4f;
            crate.keepOpenRange = 6f;
            crate.lid = lidPivot.transform;
            crate.lidOpenEuler = new Vector3(108f, 0f, 0f);
            crate.lootTableId = string.Empty;
            BuildKit.SavePrefab(root, military ? AssetPaths.militaryCratePrefab : AssetPaths.lootCratePrefab);
        }
    }
}
