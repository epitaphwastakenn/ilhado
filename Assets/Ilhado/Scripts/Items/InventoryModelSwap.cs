using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class InventoryModel
    {
        const int packOrders = 4;
        const int packShuffles = 14;

        public readonly List<ItemStack> spilled = new List<ItemStack>();

        readonly List<GridItem> lifted = new List<GridItem>();
        readonly List<GridItem> packing = new List<GridItem>();
        readonly List<GridItem> attempt = new List<GridItem>();
        readonly List<GridItem> best = new List<GridItem>();
        readonly List<int> order = new List<int>();
        readonly List<int> attemptLeft = new List<int>();
        readonly List<int> bestLeft = new List<int>();
        bool[] packed = new bool[0];

        public bool TakeOff(EquipSlot slot, out ItemStack taken)
        {
            lastError = null;
            spilled.Clear();
            lifted.Clear();
            LiftContents(slot);
            if (!TakeAt(ItemLocation.AtEquip(slot), null, 0, out taken, out Origin origin)) return false;
            StowLifted();
            return true;
        }

        bool SwapClothing(EquipSlot slot, ItemStack moving, Origin origin, Grid fromGrid)
        {
            ItemDefinition definition = Definition(moving.item);
            if (!CanEquip(definition, slot)) return Fail(definition != null ? definition.displayName + " não vai em " + SlotName(slot) + "." : "Isso não vai aí.");
            ItemStack old = equipment[(int)slot];
            LiftContents(slot);
            equipment[(int)slot] = moving.WithAmount(1);
            TouchStructure();
            RefreshDerived();
            if (moving.amount > 1 && !PutBack(origin, fromGrid, moving.WithAmount(moving.amount - 1))) return Fail("Não tem espaço.");
            if (ItemRules.PageFromSlot(slot, out InventoryPage page)) Refit((int)page, old);
            else StowOrSpill(old, -1);
            return true;
        }

        void LiftContents(EquipSlot slot)
        {
            if (!ItemRules.PageFromSlot(slot, out InventoryPage page)) return;
            Grid grid = pages[(int)page];
            lifted.AddRange(grid.items);
            grid.Clear();
        }

        void StowLifted()
        {
            lifted.Sort(CompareArea);
            for (int i = 0; i < lifted.Count; i++) StowOrSpill(lifted[i].stack, -1);
            lifted.Clear();
        }

        int CompareArea(GridItem a, GridItem b)
        {
            Vector2Int sizeA = pages[0].SizeOf(a.stack.item, false);
            Vector2Int sizeB = pages[0].SizeOf(b.stack.item, false);
            int byArea = (sizeB.x * sizeB.y).CompareTo(sizeA.x * sizeA.y);
            return byArea != 0 ? byArea : a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x);
        }

        void StowOrSpill(ItemStack stack, int preferredPage)
        {
            int rest = Stow(stack, preferredPage);
            if (rest > 0) spilled.Add(stack.WithAmount(rest));
        }

        int Stow(ItemStack stack, int preferredPage)
        {
            if (stack.isEmpty) return 0;
            int maxStack = MaxStack(stack.item);
            int remaining = stack.amount;
            for (int p = 0; p < pageCount && remaining > 0; p++) remaining = pages[p].Merge(stack.WithAmount(remaining));
            while (remaining > 0)
            {
                int amount = Mathf.Min(remaining, maxStack);
                if (!PlaceNew(stack.WithAmount(amount), preferredPage)) break;
                remaining -= amount;
            }
            return remaining;
        }

        void Refit(int page, ItemStack old)
        {
            Grid grid = pages[page];
            bool kept = KeepLayout(grid);
            if (kept && grid.PlaceAnywhere(old))
            {
                lifted.Clear();
                return;
            }
            packing.Clear();
            packing.AddRange(lifted);
            packing.Add(new GridItem(0, 0, false, old));
            if (Pack(grid, true))
            {
                lifted.Clear();
                return;
            }
            if (!kept)
            {
                packing.Clear();
                packing.AddRange(lifted);
                if (!Pack(grid, true))
                {
                    MergePartial(packing);
                    Pack(grid, false);
                    for (int i = 0; i < bestLeft.Count; i++) StowOrSpill(packing[bestLeft[i]].stack, page);
                }
            }
            lifted.Clear();
            StowOrSpill(old, page);
        }

        bool KeepLayout(Grid grid)
        {
            for (int i = 0; i < lifted.Count; i++)
            {
                GridItem item = lifted[i];
                Vector2Int size = grid.SizeOf(item);
                if (item.x + size.x > grid.width || item.y + size.y > grid.height) return false;
                if ((item.y + size.y - 1) * grid.width + item.x + size.x > grid.capacity) return false;
            }
            grid.items.Clear();
            grid.items.AddRange(lifted);
            grid.Touch(true);
            return true;
        }

        void MergePartial(List<GridItem> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                ItemStack target = items[i].stack;
                int max = MaxStack(target.item);
                for (int j = items.Count - 1; j > i && target.amount < max; j--)
                {
                    ItemStack other = items[j].stack;
                    if (other.item != target.item || other.data != target.data || other.extra != target.extra) continue;
                    int move = Mathf.Min(max - target.amount, other.amount);
                    target = target.WithAmount(target.amount + move);
                    items[i] = new GridItem(items[i].x, items[i].y, items[i].rotated, target);
                    if (move >= other.amount) items.RemoveAt(j);
                    else items[j] = new GridItem(items[j].x, items[j].y, items[j].rotated, other.WithAmount(other.amount - move));
                }
            }
        }

        bool Pack(Grid grid, bool onlyWhole)
        {
            int area = 0;
            for (int i = 0; i < packing.Count; i++)
            {
                Vector2Int size = grid.SizeOf(packing[i].stack.item, false);
                area += size.x * size.y;
            }
            if (onlyWhole && area > grid.capacity) return false;
            var random = new System.Random(packing.Count * 397 + area);
            int bestArea = -1;
            for (int round = 0; round < packOrders + packShuffles; round++)
            {
                SortOrder(grid, round, random);
                int placed = PackOnce(grid);
                if (placed <= bestArea) continue;
                bestArea = placed;
                best.Clear();
                best.AddRange(attempt);
                bestLeft.Clear();
                bestLeft.AddRange(attemptLeft);
                if (bestLeft.Count == 0) break;
            }
            if (onlyWhole && bestLeft.Count > 0) return false;
            grid.items.Clear();
            grid.items.AddRange(best);
            grid.Touch(true);
            return bestLeft.Count == 0;
        }

        void SortOrder(Grid grid, int round, System.Random random)
        {
            order.Clear();
            for (int i = 0; i < packing.Count; i++) order.Add(i);
            if (round >= packOrders)
            {
                for (int i = order.Count - 1; i > 0; i--)
                {
                    int other = random.Next(i + 1);
                    (order[i], order[other]) = (order[other], order[i]);
                }
                return;
            }
            order.Sort((a, b) =>
            {
                int byWeight = PackWeight(grid, packing[b], round).CompareTo(PackWeight(grid, packing[a], round));
                return byWeight != 0 ? byWeight : a.CompareTo(b);
            });
        }

        static int PackWeight(Grid grid, GridItem item, int round)
        {
            Vector2Int size = grid.SizeOf(item.stack.item, false);
            int area = size.x * size.y;
            int longest = Mathf.Max(size.x, size.y);
            switch (round)
            {
                case 0: return area * 32 + longest;
                case 1: return longest * 64 + area;
                case 2: return size.y * 64 + area;
                default: return size.x * 64 + area;
            }
        }

        int PackOnce(Grid grid)
        {
            int cells = grid.width * grid.height;
            if (packed.Length < cells) packed = new bool[cells];
            Array.Clear(packed, 0, cells);
            for (int i = grid.capacity; i < cells; i++) packed[i] = true;
            attempt.Clear();
            attemptLeft.Clear();
            int placed = 0;
            for (int i = 0; i < order.Count; i++)
            {
                GridItem item = packing[order[i]];
                Vector2Int size = grid.SizeOf(item.stack.item, false);
                if (!BestSpot(grid, size, out int x, out int y, out bool rotated))
                {
                    attemptLeft.Add(order[i]);
                    continue;
                }
                Vector2Int turned = rotated ? new Vector2Int(size.y, size.x) : size;
                for (int cy = y; cy < y + turned.y; cy++)
                {
                    for (int cx = x; cx < x + turned.x; cx++) packed[cy * grid.width + cx] = true;
                }
                attempt.Add(new GridItem(x, y, rotated, item.stack));
                placed += size.x * size.y;
            }
            return placed;
        }

        bool BestSpot(Grid grid, Vector2Int size, out int x, out int y, out bool rotated)
        {
            x = 0;
            y = 0;
            rotated = false;
            int bestTouch = -1;
            for (int turn = 0; turn < (size.x == size.y ? 1 : 2); turn++)
            {
                int w = turn == 0 ? size.x : size.y;
                int h = turn == 0 ? size.y : size.x;
                for (int cy = 0; cy + h <= grid.height; cy++)
                {
                    for (int cx = 0; cx + w <= grid.width; cx++)
                    {
                        int touch = Contact(grid, cx, cy, w, h);
                        if (touch <= bestTouch) continue;
                        bestTouch = touch;
                        x = cx;
                        y = cy;
                        rotated = turn == 1;
                    }
                }
            }
            return bestTouch >= 0;
        }

        int Contact(Grid grid, int x, int y, int w, int h)
        {
            for (int cy = y; cy < y + h; cy++)
            {
                for (int cx = x; cx < x + w; cx++)
                {
                    if (packed[cy * grid.width + cx]) return -1;
                }
            }
            int touch = 0;
            for (int cx = x; cx < x + w; cx++) touch += Filled(grid, cx, y - 1) + Filled(grid, cx, y + h);
            for (int cy = y; cy < y + h; cy++) touch += Filled(grid, x - 1, cy) + Filled(grid, x + w, cy);
            return touch;
        }

        int Filled(Grid grid, int x, int y) => x < 0 || y < 0 || x >= grid.width || y >= grid.height || packed[y * grid.width + x] ? 1 : 0;
    }
}
