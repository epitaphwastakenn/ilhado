using System;
using System.Collections.Generic;

namespace Ilhado
{
    [Serializable]
    public class InventorySave
    {
        public int width;
        public int height;
        public List<InventorySaveItem> items = new List<InventorySaveItem>();
        public string[] hotbar = new string[0];

        public bool isEmpty => items == null || items.Count == 0;

        public static InventorySave FromGrid(InventoryModel.Grid grid, ItemDatabase database)
        {
            var save = new InventorySave();
            if (grid == null) return save;
            save.width = grid.width;
            save.height = grid.height;
            ItemDatabase source = database != null ? database : grid.db;
            if (source == null) return save;
            for (int i = 0; i < grid.items.Count; i++)
            {
                GridItem item = grid.items[i];
                ItemDefinition definition = item.stack.isEmpty ? null : source.Get(item.stack.item);
                if (definition == null) continue;
                save.items.Add(new InventorySaveItem { id = definition.id, amount = item.stack.amount, data = item.stack.data, extra = item.stack.extra, kind = (int)LocationKind.Container, x = item.x, y = item.y, rotated = item.rotated });
            }
            return save;
        }

        public void ToGrid(InventoryModel.Grid grid, ItemDatabase database, List<ItemStack> leftovers)
        {
            if (grid == null || items == null) return;
            ItemDatabase source = database != null ? database : grid.db;
            if (source == null) return;
            var pending = new List<ItemStack>();
            for (int i = 0; i < items.Count; i++)
            {
                InventorySaveItem entry = items[i];
                if (entry == null) continue;
                ItemStack stack = source.Create(entry.id, entry.amount, entry.data, (uint)entry.extra);
                if (stack.isEmpty) continue;
                if (!grid.Place(entry.x, entry.y, entry.rotated, stack)) pending.Add(stack);
            }
            for (int i = 0; i < pending.Count; i++)
            {
                int rest = grid.Insert(pending[i]);
                if (rest > 0 && leftovers != null) leftovers.Add(pending[i].WithAmount(rest));
            }
        }
    }

    [Serializable]
    public class InventorySaveItem
    {
        public string id;
        public int amount;
        public int data;
        public long extra;
        public int kind;
        public int page;
        public int slot;
        public int x;
        public int y;
        public bool rotated;
    }
}
