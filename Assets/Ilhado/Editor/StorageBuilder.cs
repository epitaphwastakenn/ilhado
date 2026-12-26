using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        sealed class StorageDesign
        {
            public string name;
            public string description;
            public bool masculine;
            public BuildTier tier;
            public Vector2Int slots;
            public float health;
            public Vector2Int size;
            public int price;
            public float scale;
            public Rarity rarity;
            public Func<StorageModel> model;
            public SfxId openSfx = SfxId.ChestOpen;
            public float pitch = 1f;
            public float seconds = 0.6f;
        }

        static readonly string[] newStorages = { "armario_madeira", "armario_metal", "cofre_metal", "cofre_reforcado", "armario_reforcado" };

        public static IEnumerable<(string name, StorageModel model)> StorageModelsForChecks()
        {
            yield return ("caixa_madeira", DesignOf("caixa_madeira").model());
            yield return ("caixa_metal", DesignOf("caixa_metal").model());
            foreach (string id in newStorages) yield return (id, DesignOf(id).model());
        }

        static StorageDesign DesignOf(string id)
        {
            switch (id)
            {
                case "caixa_madeira": return new StorageDesign { name = "Caixa de Madeira", description = "Baú de madeira com 24 espaços. Só você e seu grupo podem abrir.", tier = BuildTier.Wood, slots = new Vector2Int(6, 4), health = 450f, size = new Vector2Int(2, 2), price = 120, scale = 0.42f, model = () => StorageModels.WoodCrate(1.2f, 0.75f, 0.75f, true) };
                case "caixa_metal": return new StorageDesign { name = "Caixa de Metal", description = "Baú reforçado com 48 espaços. Bem mais difícil de arrombar.", tier = BuildTier.Metal, slots = new Vector2Int(8, 6), health = 1700f, size = new Vector2Int(3, 2), price = 350, scale = 0.38f, model = StorageModels.MetalChest, pitch = 0.85f };
                case "armario_madeira": return new StorageDesign { name = "Armário de Madeira", description = "Armário alto com 36 espaços: cabe mais que na caixa de madeira, mas as portas são frágeis.", masculine = true, tier = BuildTier.Wood, slots = new Vector2Int(6, 6), health = 300f, size = new Vector2Int(2, 3), price = 180, scale = 0.24f, model = StorageModels.WoodCabinet, openSfx = SfxId.DoorOpen, pitch = 1.1f, seconds = 0.75f };
                case "armario_metal": return new StorageDesign { name = "Armário de Metal", description = "Armário industrial com 72 espaços. A chapa é fina: aguenta menos que a caixa de metal.", masculine = true, tier = BuildTier.Metal, slots = new Vector2Int(8, 9), health = 900f, size = new Vector2Int(3, 3), price = 560, scale = 0.23f, rarity = Rarity.Uncommon, model = StorageModels.MetalCabinet, openSfx = SfxId.DoorOpen, pitch = 0.95f, seconds = 0.8f };
                case "cofre_metal": return new StorageDesign { name = "Cofre de Metal", description = "Cofre pesado com 40 espaços. Só você e seu grupo sabem o segredo, e precisa de muito explosivo para arrombar.", masculine = true, tier = BuildTier.Metal, slots = new Vector2Int(8, 5), health = 4500f, size = new Vector2Int(2, 3), price = 950, scale = 0.4f, rarity = Rarity.Rare, model = StorageModels.Safe, openSfx = SfxId.DoorOpen, pitch = 0.75f, seconds = 1.1f };
                case "cofre_reforcado": return new StorageDesign { name = "Cofre Reforçado", description = "Cofre blindado com 36 espaços e a porta mais grossa da ilha. Para o que você não pode perder.", masculine = true, tier = BuildTier.Metal, slots = new Vector2Int(6, 6), health = 11000f, size = new Vector2Int(2, 2), price = 1700, scale = 0.42f, rarity = Rarity.Epic, model = StorageModels.HeavySafe, openSfx = SfxId.DoorOpen, pitch = 0.65f, seconds = 1.2f };
                case "armario_reforcado": return new StorageDesign { name = "Armário Reforçado", description = "Armário blindado com 80 espaços, o maior de todos, com portas de cofre e teclado. Cabe o arsenal inteiro e aguenta bem mais explosivo que o armário de metal.", masculine = true, tier = BuildTier.Metal, slots = new Vector2Int(8, 10), health = 6500f, size = new Vector2Int(3, 3), price = 1500, scale = 0.23f, rarity = Rarity.Epic, model = StorageModels.HeavyCabinet, openSfx = SfxId.DoorOpen, pitch = 0.62f, seconds = 1.25f };
                default: throw new ArgumentException("Armazenamento desconhecido: " + id);
            }
        }

        static Spec StorageSpec(string id, Context context)
        {
            StorageDesign design = DesignOf(id);
            StorageModel model = design.model();
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = id, name = design.name, description = design.description, size = design.size, price = design.price, scale = design.scale, build = model.DrawClosed });
            item.rarity = design.rarity;
            item.iconEuler = new Vector3(20f, 150f, 0f);
            UnityEditor.EditorUtility.SetDirty(item);
            return new Spec
            {
                id = id,
                displayName = design.name,
                description = design.description,
                kind = PieceKind.Placeable,
                tier = design.tier,
                maxHealth = design.health,
                cost = Cost(item, 1),
                boundsCenter = new Vector3(0f, model.size.y * 0.5f, 0f),
                boundsSize = model.size,
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = (Quaternion.Euler(-22f, 0f, 0f) * Quaternion.Euler(0f, 146f, 0f)).eulerAngles,
                visual = (parts, ctx) =>
                {
                    CrateBuilder.Assemble(model, parts.visual, parts.movers, parts.contents, (parent, name, kit, glowing) => AddPart(parts, parent, name, CachedMesh(ctx, id + "_" + name, () => kit), glowing ? ctx.glow : ctx.lit));
                    foreach (GameObject content in parts.contents) content.SetActive(false);
                },
                colliders = (root, parts) => AddBox(root, new Vector3(0f, model.size.y * 0.5f, 0f), model.size),
                components = (root, parts, ctx) =>
                {
                    var box = root.AddComponent<StorageBox>();
                    box.width = design.slots.x;
                    box.height = design.slots.y;
                    box.title = design.name;
                    box.masculine = design.masculine;
                    box.visual = CrateBuilder.AddVisual(root, parts.movers, parts.contents);
                    box.visual.openSfx = design.openSfx;
                    box.visual.pitch = design.pitch;
                    box.visual.openSeconds = design.seconds;
                }
            };
        }
    }
}
