using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class Ingredient
    {
        public ItemDefinition item;
        public int amount = 1;

        public Ingredient()
        {
        }

        public Ingredient(ItemDefinition item, int amount)
        {
            this.item = item;
            this.amount = amount;
        }
    }

    [Serializable]
    public class CraftingRecipe
    {
        public string id;
        public ItemDefinition result;
        public int amount = 1;
        public Ingredient[] ingredients = new Ingredient[0];
        public string category;
        public CraftingStationKind station;
        public float seconds;
        public bool burns;
        public Mesh pan;

        public bool HasIngredients(InventoryModel model, ItemDatabase database, int times)
        {
            return MaxCraftable(model, database) >= Mathf.Max(1, times);
        }

        public static int Carried(InventoryModel model, ItemDefinition item, ushort index)
        {
            int count = model.CountInPages(index);
            ItemStack worn = model.equipment[(int)EquipSlot.Relic];
            return item != null && item.category == ItemCategory.Relic && worn.item == index ? count + worn.amount : count;
        }

        public int MaxCraftable(InventoryModel model, ItemDatabase database)
        {
            if (model == null || database == null || result == null || ingredients == null) return 0;
            int best = int.MaxValue;
            for (int i = 0; i < ingredients.Length; i++)
            {
                Ingredient ingredient = ingredients[i];
                if (ingredient == null || ingredient.item == null || ingredient.amount <= 0) continue;
                ushort index = database.IndexOf(ingredient.item);
                if (index == 0) return 0;
                best = Mathf.Min(best, Carried(model, ingredient.item, index) / ingredient.amount);
            }
            return best == int.MaxValue ? 0 : best;
        }
    }

    [CreateAssetMenu(menuName = "Ilhado/Crafting")]
    public class CraftingDatabase : ScriptableObject
    {
        public CraftingRecipe[] recipes = new CraftingRecipe[0];

        public int count => recipes != null ? recipes.Length : 0;

        public CraftingRecipe Get(int index)
        {
            if (recipes == null || index < 0 || index >= recipes.Length) return null;
            return recipes[index];
        }

        public int IndexOf(string id)
        {
            if (recipes == null || string.IsNullOrEmpty(id)) return -1;
            for (int i = 0; i < recipes.Length; i++)
            {
                if (recipes[i] != null && recipes[i].id == id) return i;
            }
            return -1;
        }
    }
}
