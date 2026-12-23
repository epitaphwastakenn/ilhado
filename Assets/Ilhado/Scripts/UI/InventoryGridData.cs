using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct InventoryEntry
    {
        public int x;
        public int y;
        public int width;
        public int height;
        public bool rotated;
        public ItemStack stack;

        public bool isEmpty => stack.isEmpty;
    }

    public class InventoryGridData
    {
        public readonly List<InventoryEntry> entries = new List<InventoryEntry>();

        const int reservedMark = -2;

        int[] cells = new int[0];

        public int width { get; private set; }
        public int height { get; private set; }
        public int reserved { get; private set; }
        public int capacity => width * height - reserved;
        public bool exists => width > 0 && height > 0;

        public int itemCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < entries.Count; i++)
                {
                    if (!entries[i].isEmpty) count++;
                }
                return count;
            }
        }

        public int usedCells
        {
            get
            {
                int used = 0;
                int size = width * height;
                for (int i = 0; i < size; i++)
                {
                    if (cells[i] >= 0) used++;
                }
                return used;
            }
        }

        public void Reset(int newWidth, int newHeight, int newReserved = 0)
        {
            width = Mathf.Clamp(newWidth, 0, 64);
            height = Mathf.Clamp(newHeight, 0, 64);
            entries.Clear();
            int size = width * height;
            if (cells.Length < size) cells = new int[size];
            reserved = Mathf.Clamp(newReserved, 0, size);
            for (int i = 0; i < size; i++) cells[i] = i < size - reserved ? -1 : reservedMark;
        }

        public int Add(int x, int y, bool rotated, ItemStack stack)
        {
            if (stack.isEmpty) return -1;
            Vector2Int size = InventoryRules.Footprint(stack, rotated);
            var entry = new InventoryEntry { x = x, y = y, width = size.x, height = size.y, rotated = rotated, stack = stack };
            entries.Add(entry);
            int index = entries.Count - 1;
            Mark(entry, index);
            return index;
        }

        public int EntryAt(int x, int y)
        {
            if (x < 0 || y < 0 || x >= width || y >= height) return -1;
            return Mathf.Max(-1, cells[y * width + x]);
        }

        public bool TryGet(int index, out InventoryEntry entry)
        {
            if (index < 0 || index >= entries.Count || entries[index].isEmpty)
            {
                entry = default;
                return false;
            }
            entry = entries[index];
            return true;
        }

        public bool CanPlace(int x, int y, int w, int h, int ignore)
        {
            if (w <= 0 || h <= 0 || x < 0 || y < 0 || x + w > width || y + h > height) return false;
            for (int cy = y; cy < y + h; cy++)
            {
                for (int cx = x; cx < x + w; cx++)
                {
                    int owner = cells[cy * width + cx];
                    if (owner == reservedMark || owner >= 0 && owner != ignore) return false;
                }
            }
            return true;
        }

        public bool TryFindSpot(int w, int h, out int x, out int y, out bool rotated)
        {
            if (TryFindExact(w, h, out x, out y))
            {
                rotated = false;
                return true;
            }
            rotated = true;
            return w != h && TryFindExact(h, w, out x, out y);
        }

        bool TryFindExact(int w, int h, out int x, out int y)
        {
            for (int cy = 0; cy + h <= height; cy++)
            {
                for (int cx = 0; cx + w <= width; cx++)
                {
                    if (!CanPlace(cx, cy, w, h, -1)) continue;
                    x = cx;
                    y = cy;
                    return true;
                }
            }
            x = 0;
            y = 0;
            return false;
        }

        public int FindMergeTarget(ItemStack incoming, int ignore)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (i == ignore) continue;
                if (InventoryRules.CanMerge(entries[i].stack, incoming)) return i;
            }
            return -1;
        }

        public int CountOf(ushort item)
        {
            int total = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                InventoryEntry entry = entries[i];
                if (!entry.isEmpty && entry.stack.item == item) total += entry.stack.amount;
            }
            return total;
        }

        public void SetStack(int index, ItemStack stack)
        {
            if (index < 0 || index >= entries.Count || entries[index].isEmpty) return;
            InventoryEntry entry = entries[index];
            entry.stack = stack;
            entries[index] = entry;
        }

        public void SetAmount(int index, int amount)
        {
            if (index < 0 || index >= entries.Count) return;
            InventoryEntry entry = entries[index];
            if (entry.isEmpty) return;
            if (amount <= 0)
            {
                Unmark(entry, index);
                entry.stack = ItemStack.empty;
            }
            else
            {
                entry.stack = entry.stack.WithAmount(amount);
            }
            entries[index] = entry;
        }

        void Mark(InventoryEntry entry, int index)
        {
            for (int cy = entry.y; cy < entry.y + entry.height; cy++)
            {
                for (int cx = entry.x; cx < entry.x + entry.width; cx++)
                {
                    if (cx < 0 || cy < 0 || cx >= width || cy >= height) continue;
                    cells[cy * width + cx] = index;
                }
            }
        }

        void Unmark(InventoryEntry entry, int index)
        {
            for (int cy = entry.y; cy < entry.y + entry.height; cy++)
            {
                for (int cx = entry.x; cx < entry.x + entry.width; cx++)
                {
                    if (cx < 0 || cy < 0 || cx >= width || cy >= height) continue;
                    if (cells[cy * width + cx] == index) cells[cy * width + cx] = -1;
                }
            }
        }
    }
}
