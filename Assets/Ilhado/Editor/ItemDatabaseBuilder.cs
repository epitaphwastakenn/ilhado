using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ItemDatabaseBuilder
    {
        public static void Run()
        {
            var items = new List<ItemDefinition>();
            var seen = new HashSet<string>();
            if (AssetDatabase.IsValidFolder(AssetPaths.itemsFolder))
            {
                foreach (string path in AssetDatabase.FindAssets("t:ItemDefinition", new[] { AssetPaths.itemsFolder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(path => path, System.StringComparer.Ordinal))
                {
                    var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
                    if (item == null) continue;
                    if (string.IsNullOrEmpty(item.id))
                    {
                        Debug.LogWarning($"[Builder] Item sem id ignorado: {path}");
                        continue;
                    }
                    if (!seen.Add(item.id))
                    {
                        Debug.LogWarning($"[Builder] Item com id repetido \"{item.id}\" ignorado: {path}");
                        continue;
                    }
                    items.Add(item);
                }
            }
            items.Sort((a, b) => string.CompareOrdinal(a.id, b.id));
            if (items.Count >= ushort.MaxValue) Debug.LogError($"[Builder] Itens demais ({items.Count}); o índice de rede é ushort.");
            var database = ScriptableObject.CreateInstance<ItemDatabase>();
            database.name = "ItemDatabase";
            database.items = new ItemDefinition[items.Count + 1];
            for (int i = 0; i < items.Count; i++) database.items[i + 1] = items[i];
            ItemDatabase saved = BuildKit.SaveAsset(database, AssetPaths.itemDatabase);
            saved.Rebuild();
            AssetDatabase.SaveAssets();
            Debug.Log($"[Builder] Banco de itens: {items.Count} itens");
        }

        public static void Configure(GameDatabase database)
        {
            if (database == null) return;
            database.items = BuildKit.Load<ItemDatabase>(AssetPaths.itemDatabase);
            database.crafting = BuildKit.Load<CraftingDatabase>(AssetPaths.craftingDatabase);
            database.lootTables = LootBuilder.AllTables();
            EditorUtility.SetDirty(database);
        }
    }
}
