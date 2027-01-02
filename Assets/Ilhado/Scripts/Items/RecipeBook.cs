using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class RecipeBook
    {
        const string knownKey = "receitasDescobertas";
        const string freshKey = "receitasNovas";

        static HashSet<string> known;
        static HashSet<string> fresh;
        static float nextCheck;

        public static event System.Action changed;

        static HashSet<string> Read(string key) => new HashSet<string>(PlayerPrefs.GetString(key, "").Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries));

        static void Load()
        {
            if (known != null) return;
            known = Read(knownKey);
            fresh = Read(freshKey);
        }

        static void Store()
        {
            PlayerPrefs.SetString(knownKey, string.Join(",", known));
            PlayerPrefs.SetString(freshKey, string.Join(",", fresh));
            changed?.Invoke();
        }

        public static bool IsDish(CraftingRecipe recipe) => recipe != null && recipe.result != null && CraftingGuide.CategoryOf(recipe) == CraftingCategory.Food;

        public static bool IsKnown(CraftingRecipe recipe)
        {
            Load();
            return !IsDish(recipe) || known.Contains(recipe.id);
        }

        public static bool IsNew(CraftingRecipe recipe)
        {
            Load();
            return recipe != null && fresh.Contains(recipe.id);
        }

        public static void Seen(CraftingRecipe recipe)
        {
            Load();
            if (recipe != null && fresh.Remove(recipe.id)) Store();
        }

        public static void Count(out int found, out int total)
        {
            Load();
            found = 0;
            total = 0;
            CraftingDatabase crafting = Game.data != null ? Game.data.crafting : null;
            for (int i = 0; crafting != null && i < crafting.count; i++)
            {
                CraftingRecipe recipe = crafting.Get(i);
                if (!IsDish(recipe)) continue;
                total++;
                if (known.Contains(recipe.id)) found++;
            }
        }

        public static void Watch(PlayerAgent player)
        {
            if (Time.unscaledTime < nextCheck || player == null || player.inventory == null) return;
            nextCheck = Time.unscaledTime + 1f;
            Load();
            CraftingDatabase crafting = Game.data != null ? Game.data.crafting : null;
            string first = null;
            int found = 0;
            for (int i = 0; crafting != null && i < crafting.count; i++)
            {
                CraftingRecipe recipe = crafting.Get(i);
                if (recipe == null || known.Contains(recipe.id) || !IsDish(recipe) || recipe.MaxCraftable(player.inventory.model, Game.items) <= 0) continue;
                known.Add(recipe.id);
                fresh.Add(recipe.id);
                found++;
                if (first == null) first = ItemText.NameOf(recipe.result) + " (" + CraftingGuide.OnStation(recipe.station) + ")";
            }
            if (found == 0) return;
            Store();
            GameEvents.Notify(found == 1 ? "Receita descoberta: " + first : found + " receitas descobertas, entre elas " + first, UiTheme.accent);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            known = null;
            fresh = null;
            nextCheck = 0f;
            changed = null;
        }
    }
}
