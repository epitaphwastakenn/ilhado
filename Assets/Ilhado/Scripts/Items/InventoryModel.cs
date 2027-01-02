using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct GridItem : INetworkSerializable, IEquatable<GridItem>
    {
        public byte x;
        public byte y;
        public bool rotated;
        public ItemStack stack;

        public GridItem(int x, int y, bool rotated, ItemStack stack)
        {
            this.x = (byte)Mathf.Clamp(x, 0, 254);
            this.y = (byte)Mathf.Clamp(y, 0, 254);
            this.rotated = rotated;
            this.stack = stack;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref x);
            serializer.SerializeValue(ref y);
            serializer.SerializeValue(ref rotated);
            stack.NetworkSerialize(serializer);
        }

        public bool Equals(GridItem other) => x == other.x && y == other.y && rotated == other.rotated && stack.Equals(other.stack);

        public override bool Equals(object obj) => obj is GridItem other && Equals(other);

        public override int GetHashCode() => (x | y << 8 | (rotated ? 1 << 16 : 0)) ^ stack.GetHashCode();
    }

    public partial class InventoryModel
    {
        public const int pageCount = 5;
        public const int equipmentCount = 13;
        public const int hotbarSize = 9;
        public const int firstBindableSlot = 3;

        public class Grid
        {
            public int width;
            public int height;
            public int reserved;
            public readonly List<GridItem> items = new List<GridItem>();
            public ItemDatabase database;

            bool[] occupied = new bool[0];

            public int version { get; private set; }
            public int structureVersion { get; private set; }

            public Grid()
            {
            }

            public Grid(int width, int height) : this(width, height, null)
            {
            }

            public Grid(int width, int height, ItemDatabase database)
            {
                this.width = Mathf.Max(0, width);
                this.height = Mathf.Max(0, height);
                this.database = database;
            }

            public ItemDatabase db => database != null ? database : Game.items;
            public bool isEmpty => items.Count == 0;
            public int count => items.Count;
            public int capacity => Mathf.Max(0, width * height - reserved);

            public ItemDefinition Definition(ushort item)
            {
                ItemDatabase source = db;
                return source != null ? source.Get(item) : null;
            }

            public int MaxStack(ushort item)
            {
                ItemDefinition definition = Definition(item);
                return definition != null ? Mathf.Max(1, definition.maxStack) : 1;
            }

            public Vector2Int SizeOf(ushort item, bool rotated)
            {
                ItemDefinition definition = Definition(item);
                int w = definition != null ? Mathf.Max(1, definition.width) : 1;
                int h = definition != null ? Mathf.Max(1, definition.height) : 1;
                return rotated ? new Vector2Int(h, w) : new Vector2Int(w, h);
            }

            public Vector2Int SizeOf(GridItem item) => SizeOf(item.stack.item, item.rotated);

            public bool NormalizeRotation(ushort item, bool rotated)
            {
                if (!rotated) return false;
                Vector2Int size = SizeOf(item, false);
                return size.x != size.y;
            }

            public int IndexAt(int x, int y)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    GridItem item = items[i];
                    Vector2Int size = SizeOf(item);
                    if (x >= item.x && y >= item.y && x < item.x + size.x && y < item.y + size.y) return i;
                }
                return -1;
            }

            public bool TryGetAt(int x, int y, out GridItem item)
            {
                int index = IndexAt(x, y);
                item = index >= 0 ? items[index] : default;
                return index >= 0;
            }

            public bool CanPlace(int x, int y, int w, int h, int ignoreIndex)
            {
                if (w <= 0 || h <= 0 || x < 0 || y < 0 || x + w > width || y + h > height) return false;
                if (reserved > 0 && (y + h - 1) * width + x + w - 1 >= capacity) return false;
                for (int i = 0; i < items.Count; i++)
                {
                    if (i == ignoreIndex) continue;
                    GridItem item = items[i];
                    Vector2Int size = SizeOf(item);
                    if (x < item.x + size.x && item.x < x + w && y < item.y + size.y && item.y < y + h) return false;
                }
                return true;
            }

            public bool CanPlaceItem(int x, int y, ushort item, bool rotated, int ignoreIndex)
            {
                Vector2Int size = SizeOf(item, NormalizeRotation(item, rotated));
                return CanPlace(x, y, size.x, size.y, ignoreIndex);
            }

            public bool TryFindSpot(int w, int h, out int x, out int y, out bool rotated)
            {
                rotated = false;
                x = 0;
                y = 0;
                if (w <= 0 || h <= 0 || width <= 0 || height <= 0) return false;
                FillOccupancy();
                if (Scan(w, h, out x, out y)) return true;
                if (w == h || !Scan(h, w, out x, out y)) return false;
                rotated = true;
                return true;
            }

            public int Count(ushort item)
            {
                int total = 0;
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].stack.item == item) total += items[i].stack.amount;
                }
                return total;
            }

            public int Merge(ItemStack stack)
            {
                if (stack.isEmpty) return 0;
                int maxStack = MaxStack(stack.item);
                int remaining = stack.amount;
                if (maxStack <= 1) return remaining;
                for (int i = 0; i < items.Count && remaining > 0; i++)
                {
                    GridItem item = items[i];
                    if (item.stack.item != stack.item || item.stack.data != stack.data || item.stack.extra != stack.extra || item.stack.amount >= maxStack) continue;
                    int add = Mathf.Min(remaining, maxStack - item.stack.amount);
                    item.stack = item.stack.WithAmount(item.stack.amount + add);
                    items[i] = item;
                    remaining -= add;
                }
                if (remaining != stack.amount) Touch(true);
                return remaining;
            }

            public int Insert(ItemStack stack) => Insert(stack, true);

            public int Insert(ItemStack stack, bool merge)
            {
                if (stack.isEmpty) return 0;
                int remaining = merge ? Merge(stack) : stack.amount;
                int maxStack = MaxStack(stack.item);
                Vector2Int size = SizeOf(stack.item, false);
                while (remaining > 0 && TryFindSpot(size.x, size.y, out int x, out int y, out bool rotated))
                {
                    int amount = Mathf.Min(remaining, maxStack);
                    items.Add(new GridItem(x, y, rotated, new ItemStack(stack.item, amount, stack.data, stack.extra)));
                    remaining -= amount;
                    Touch(true);
                }
                return remaining;
            }

            public bool PlaceAnywhere(ItemStack stack)
            {
                if (stack.isEmpty || stack.amount > MaxStack(stack.item)) return false;
                Vector2Int size = SizeOf(stack.item, false);
                if (!TryFindSpot(size.x, size.y, out int x, out int y, out bool rotated)) return false;
                items.Add(new GridItem(x, y, rotated, stack));
                Touch(true);
                return true;
            }

            public bool Place(int x, int y, bool rotated, ItemStack stack)
            {
                if (stack.isEmpty || stack.amount > MaxStack(stack.item)) return false;
                bool normalized = NormalizeRotation(stack.item, rotated);
                Vector2Int size = SizeOf(stack.item, normalized);
                if (!CanPlace(x, y, size.x, size.y, -1)) return false;
                items.Add(new GridItem(x, y, normalized, stack));
                Touch(true);
                return true;
            }

            public int AddToIndex(int index, int amount)
            {
                if (index < 0 || index >= items.Count || amount <= 0) return 0;
                GridItem item = items[index];
                int add = Mathf.Min(amount, MaxStack(item.stack.item) - item.stack.amount);
                if (add <= 0) return 0;
                item.stack = item.stack.WithAmount(item.stack.amount + add);
                items[index] = item;
                Touch(true);
                return add;
            }

            public bool TryTake(int x, int y, int amount, out ItemStack taken)
            {
                int index = IndexAt(x, y);
                if (index >= 0) return TakeIndex(index, amount, out taken);
                taken = ItemStack.empty;
                return false;
            }

            public bool TakeIndex(int index, int amount, out ItemStack taken)
            {
                taken = ItemStack.empty;
                if (index < 0 || index >= items.Count) return false;
                GridItem item = items[index];
                int take = amount <= 0 ? item.stack.amount : Mathf.Min(amount, item.stack.amount);
                taken = item.stack.WithAmount(take);
                if (take >= item.stack.amount)
                {
                    items.RemoveAt(index);
                }
                else
                {
                    item.stack = item.stack.WithAmount(item.stack.amount - take);
                    items[index] = item;
                }
                Touch(true);
                return !taken.isEmpty;
            }

            public int Remove(ushort item, int amount)
            {
                int removed = 0;
                while (removed < amount)
                {
                    int best = -1;
                    for (int i = 0; i < items.Count; i++)
                    {
                        if (items[i].stack.item != item) continue;
                        if (best < 0 || items[i].stack.amount < items[best].stack.amount) best = i;
                    }
                    if (best < 0 || !TakeIndex(best, amount - removed, out ItemStack taken)) break;
                    removed += taken.amount;
                }
                return removed;
            }

            public bool SetExtra(int x, int y, uint extra)
            {
                int index = IndexAt(x, y);
                if (index < 0) return false;
                GridItem item = items[index];
                item.stack.extra = extra;
                items[index] = item;
                Touch(true);
                return true;
            }

            public bool SetData(int x, int y, ushort data)
            {
                int index = IndexAt(x, y);
                if (index < 0) return false;
                GridItem item = items[index];
                if (item.stack.data == data) return true;
                item.stack.data = data;
                items[index] = item;
                Touch(false);
                return true;
            }

            public void Reserve(int cells)
            {
                cells = Mathf.Clamp(cells, 0, width * height);
                if (cells == reserved) return;
                reserved = cells;
                Touch(true);
            }

            public void Resize(int newWidth, int newHeight)
            {
                newWidth = Mathf.Clamp(newWidth, 0, 254);
                newHeight = Mathf.Clamp(newHeight, 0, 254);
                if (newWidth == width && newHeight == height) return;
                width = newWidth;
                height = newHeight;
                Touch(true);
            }

            public void Clear()
            {
                if (items.Count == 0) return;
                items.Clear();
                Touch(true);
            }

            public List<ItemStack> TakeAll()
            {
                var result = new List<ItemStack>(items.Count);
                TakeAll(result);
                return result;
            }

            public void TakeAll(List<ItemStack> results)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (!items[i].stack.isEmpty) results.Add(items[i].stack);
                }
                Clear();
            }

            public void CopyFrom(Grid other, bool copyVersions)
            {
                width = other.width;
                height = other.height;
                reserved = other.reserved;
                database = other.database;
                items.Clear();
                items.AddRange(other.items);
                if (copyVersions)
                {
                    version = other.version;
                    structureVersion = other.structureVersion;
                }
                else
                {
                    Touch(true);
                }
            }

            public void Touch(bool structure)
            {
                version++;
                if (structure) structureVersion++;
            }

            void FillOccupancy()
            {
                int cells = width * height;
                if (occupied.Length < cells) occupied = new bool[cells];
                Array.Clear(occupied, 0, cells);
                for (int i = capacity; i < cells; i++) occupied[i] = true;
                for (int i = 0; i < items.Count; i++)
                {
                    GridItem item = items[i];
                    Vector2Int size = SizeOf(item);
                    int maxX = Mathf.Min(width, item.x + size.x);
                    int maxY = Mathf.Min(height, item.y + size.y);
                    for (int cy = item.y; cy < maxY; cy++)
                    {
                        for (int cx = item.x; cx < maxX; cx++) occupied[cy * width + cx] = true;
                    }
                }
            }

            bool Scan(int w, int h, out int x, out int y)
            {
                for (int cy = 0; cy + h <= height; cy++)
                {
                    for (int cx = 0; cx + w <= width; cx++)
                    {
                        if (!Free(cx, cy, w, h)) continue;
                        x = cx;
                        y = cy;
                        return true;
                    }
                }
                x = 0;
                y = 0;
                return false;
            }

            bool Free(int x, int y, int w, int h)
            {
                for (int cy = y; cy < y + h; cy++)
                {
                    int row = cy * width;
                    for (int cx = x; cx < x + w; cx++)
                    {
                        if (occupied[row + cx]) return false;
                    }
                }
                return true;
            }
        }

        struct Origin
        {
            public LocationKind kind;
            public int page;
            public int x;
            public int y;
            public bool rotated;
            public int slot;
        }

        public readonly Grid[] pages = new Grid[pageCount];
        public readonly ItemStack[] equipment = new ItemStack[equipmentCount];
        public readonly ushort[] hotbar = new ushort[hotbarSize];

        readonly Grid[] savedPages = new Grid[pageCount];
        readonly ItemStack[] savedEquipment = new ItemStack[equipmentCount];
        readonly ushort[] savedHotbar = new ushort[hotbarSize];
        readonly Grid savedFrom = new Grid();
        readonly Grid savedTo = new Grid();
        ItemDatabase databaseValue;
        int ownVersion;
        int ownStructureVersion;
        int savedOwnVersion;
        int savedOwnStructureVersion;

        public InventoryModel() : this(null)
        {
        }

        public InventoryModel(ItemDatabase database)
        {
            for (int i = 0; i < pageCount; i++)
            {
                pages[i] = new Grid(0, 0, database);
                savedPages[i] = new Grid();
            }
            databaseValue = database;
            RefreshDerived();
        }

        public ItemDatabase database
        {
            get => databaseValue;
            set
            {
                databaseValue = value;
                for (int i = 0; i < pageCount; i++) pages[i].database = value;
            }
        }

        public ItemDatabase db => databaseValue != null ? databaseValue : Game.items;
        public string lastError { get; private set; }
        public ItemStack lastFused { get; private set; }

        public int version
        {
            get
            {
                int total = ownVersion;
                for (int i = 0; i < pageCount; i++) total += pages[i].version;
                return total;
            }
        }

        public int structureVersion
        {
            get
            {
                int total = ownStructureVersion;
                for (int i = 0; i < pageCount; i++) total += pages[i].structureVersion;
                return total;
            }
        }

        public float armor
        {
            get
            {
                float total = 0f;
                for (int slot = (int)EquipSlot.Hat; slot <= (int)EquipSlot.Pants; slot++)
                {
                    ItemDefinition definition = Definition(equipment[slot].item);
                    if (definition != null) total += definition.armor;
                }
                return total;
            }
        }

        public Grid Page(InventoryPage page)
        {
            int index = (int)page;
            return index >= 0 && index < pageCount ? pages[index] : null;
        }

        public ItemDefinition Definition(ushort item)
        {
            if (item == 0) return null;
            ItemDatabase source = db;
            return source != null ? source.Get(item) : null;
        }

        public int MaxStack(ushort item)
        {
            ItemDefinition definition = Definition(item);
            return definition != null ? Mathf.Max(1, definition.maxStack) : 1;
        }

        public ItemStack Equipped(EquipSlot slot)
        {
            int index = (int)slot;
            return index >= 0 && index < equipmentCount ? equipment[index] : ItemStack.empty;
        }

        public int Add(ItemStack stack) => Add(stack, false);

        public int Add(ItemStack stack, bool autoEquip)
        {
            if (stack.isEmpty) return 0;
            ItemDefinition definition = Definition(stack.item);
            if (definition == null) return stack.amount;
            int remaining = stack.amount;
            if (autoEquip && TryAutoSlot(definition, out EquipSlot slot))
            {
                equipment[(int)slot] = stack.WithAmount(1);
                remaining--;
                TouchStructure();
                RefreshDerived();
            }
            int maxStack = Mathf.Max(1, definition.maxStack);
            if (maxStack > 1)
            {
                for (int p = 0; p < pageCount && remaining > 0; p++) remaining = pages[p].Merge(stack.WithAmount(remaining));
            }
            while (remaining > 0)
            {
                int amount = Mathf.Min(remaining, maxStack);
                if (!PlaceNew(stack.WithAmount(amount), -1)) break;
                remaining -= amount;
            }
            if (remaining < stack.amount) AutoBind(stack.item, definition);
            return remaining;
        }

        public bool CanFit(ItemStack stack)
        {
            if (stack.isEmpty) return true;
            ItemDefinition definition = Definition(stack.item);
            if (definition == null) return false;
            int maxStack = Mathf.Max(1, definition.maxStack);
            int remaining = stack.amount;
            if (maxStack > 1)
            {
                for (int p = 0; p < pageCount && remaining > 0; p++)
                {
                    List<GridItem> items = pages[p].items;
                    for (int i = 0; i < items.Count && remaining > 0; i++)
                    {
                        ItemStack existing = items[i].stack;
                        if (existing.item == stack.item && existing.data == stack.data && existing.extra == stack.extra) remaining -= Mathf.Max(0, maxStack - existing.amount);
                    }
                }
            }
            if (remaining <= 0) return true;
            Vector2Int size = new Vector2Int(Mathf.Max(1, definition.width), Mathf.Max(1, definition.height));
            for (int p = 0; p < pageCount; p++)
            {
                if (pages[p].TryFindSpot(size.x, size.y, out int spotX, out int spotY, out bool spotRotated)) return remaining <= maxStack;
            }
            return false;
        }

        public bool Remove(ushort item, int amount)
        {
            if (amount <= 0) return true;
            if (item == 0 || CountRemovable(item) < amount) return false;
            int remaining = amount;
            while (remaining > 0)
            {
                int bestPage = -1;
                int bestIndex = -1;
                int bestAmount = int.MaxValue;
                for (int p = 0; p < pageCount; p++)
                {
                    List<GridItem> items = pages[p].items;
                    for (int i = 0; i < items.Count; i++)
                    {
                        if (items[i].stack.item != item || items[i].stack.amount >= bestAmount) continue;
                        bestPage = p;
                        bestIndex = i;
                        bestAmount = items[i].stack.amount;
                    }
                }
                if (bestPage < 0 || !pages[bestPage].TakeIndex(bestIndex, remaining, out ItemStack taken)) break;
                remaining -= taken.amount;
            }
            for (int slot = 0; slot < equipmentCount && remaining > 0; slot++)
            {
                ItemStack current = equipment[slot];
                if (current.isEmpty || current.item != item || !EquipmentRemovable((EquipSlot)slot)) continue;
                int take = Mathf.Min(remaining, current.amount);
                equipment[slot] = take >= current.amount ? ItemStack.empty : current.WithAmount(current.amount - take);
                remaining -= take;
                TouchStructure();
            }
            RefreshDerived();
            return remaining <= 0;
        }

        public int Count(ushort item)
        {
            if (item == 0) return 0;
            int total = 0;
            for (int p = 0; p < pageCount; p++) total += pages[p].Count(item);
            for (int slot = 0; slot < equipmentCount; slot++)
            {
                if (equipment[slot].item == item) total += equipment[slot].amount;
            }
            return total;
        }

        public int CountInPages(ushort item)
        {
            if (item == 0) return 0;
            int total = 0;
            for (int p = 0; p < pageCount; p++) total += pages[p].Count(item);
            return total;
        }

        public bool TryGet(ItemLocation location, out ItemStack stack) => TryPeek(location, null, out stack);

        public bool TryGet(ItemLocation location, Grid containerGrid, out ItemStack stack) => TryPeek(location, containerGrid, out stack);

        public bool TryGetGridItem(ItemLocation location, Grid containerGrid, out GridItem item)
        {
            item = default;
            if (location.kind == LocationKind.Equipment) return false;
            Grid grid = GridFor(location, containerGrid);
            return grid != null && grid.TryGetAt(location.x, location.y, out item);
        }

        public bool Move(ItemLocation from, ItemLocation to, int amount) => Move(from, to, amount, null, null);

        public bool Move(ItemLocation from, ItemLocation to, int amount, Grid fromContainer, Grid toContainer, bool fromGround = false)
        {
            lastError = null;
            lastFused = ItemStack.empty;
            spilled.Clear();
            Grid fromGrid = from.kind == LocationKind.Container ? fromContainer : null;
            Grid toGrid = to.kind == LocationKind.Container ? toContainer : null;
            if ((from.kind == LocationKind.Container && fromGrid == null) || (to.kind == LocationKind.Container && toGrid == null)) return Fail("Esse contêiner não está aberto.");
            if (!TryPeek(from, fromGrid, out ItemStack source)) return Fail("Não há nada aí.");
            bool whole = amount <= 0 || amount >= source.amount;
            int moveAmount = whole ? source.amount : amount;
            if (IsNoOp(from, to, fromGrid, toGrid, whole)) return false;
            SaveState(fromGrid, toGrid);
            if (MoveInternal(from, to, moveAmount, whole, fromGrid, toGrid, fromGround)) return true;
            string error = lastError;
            spilled.Clear();
            RestoreState(fromGrid, toGrid);
            lastError = string.IsNullOrEmpty(error) ? "Não deu para mover isso." : error;
            return false;
        }

        public bool Take(ItemLocation from, int amount, out ItemStack taken) => Take(from, amount, null, out taken);

        public bool Take(ItemLocation from, int amount, Grid containerGrid, out ItemStack taken)
        {
            lastError = null;
            taken = ItemStack.empty;
            Grid grid = from.kind == LocationKind.Container ? containerGrid : null;
            if (from.kind == LocationKind.Container && grid == null) return Fail("Esse contêiner não está aberto.");
            return TakeAt(from, grid, amount, out taken, out Origin origin);
        }

        public bool Split(ItemLocation at, int amount) => Split(at, amount, null);

        public bool Split(ItemLocation at, int amount, Grid containerGrid)
        {
            lastError = null;
            if (at.kind == LocationKind.Equipment) return Fail("Não dá para dividir isso.");
            Grid grid = GridFor(at, containerGrid);
            if (grid == null) return Fail("Esse contêiner não está aberto.");
            int index = grid.IndexAt(at.x, at.y);
            if (index < 0) return Fail("Não há nada aí.");
            int total = grid.items[index].stack.amount;
            if (total < 2) return Fail("Não dá para dividir uma unidade.");
            int take = amount <= 0 ? total / 2 : Mathf.Clamp(amount, 1, total - 1);
            SaveState(at.kind == LocationKind.Container ? grid : null, null);
            grid.TakeIndex(index, take, out ItemStack part);
            if (grid.PlaceAnywhere(part)) return true;
            if (at.kind == LocationKind.Page && PlaceNew(part, at.page)) return true;
            RestoreState(at.kind == LocationKind.Container ? grid : null, null);
            return Fail("Não tem espaço para dividir.");
        }

        public bool ToggleEquip(ItemLocation at)
        {
            lastError = null;
            if (at.kind == LocationKind.Container) return Fail("Pegue o item antes de equipar.");
            if (at.kind == LocationKind.Equipment) return Move(at, ItemLocation.AnyInInventory(), 0);
            if (!TryGet(at, out ItemStack stack)) return Fail("Não há nada aí.");
            ItemDefinition definition = Definition(stack.item);
            if (!TryChooseSlot(definition, out EquipSlot slot)) return Fail("Isso não pode ser equipado.");
            return Move(at, ItemLocation.AtEquip(slot), 1);
        }

        public bool Bind(int slot, ushort item)
        {
            lastError = null;
            if (slot < firstBindableSlot || slot > hotbarSize) return Fail("Só dá para atalhar nas teclas 3 a 9.");
            int index = slot - 1;
            if (item == 0)
            {
                if (hotbar[index] == 0) return true;
                hotbar[index] = 0;
                TouchStructure();
                return true;
            }
            ItemDefinition definition = Definition(item);
            if (!CanUseKey(definition, slot, out string reason)) return Fail(reason);
            if (Count(item) <= 0) return Fail("Você não tem esse item.");
            for (int i = firstBindableSlot - 1; i < hotbarSize; i++)
            {
                if (i != index && hotbar[i] == item) hotbar[i] = 0;
            }
            hotbar[index] = item;
            TouchStructure();
            return true;
        }

        public void SetData(ItemLocation location, ushort data) => TrySetData(location, data);

        public bool TrySetData(ItemLocation location, ushort data)
        {
            if (location.kind == LocationKind.Equipment)
            {
                if (location.index >= equipmentCount || equipment[location.index].isEmpty) return false;
                if (equipment[location.index].data == data) return true;
                equipment[location.index].data = data;
                ownVersion++;
                return true;
            }
            Grid grid = GridFor(location, null);
            return grid != null && grid.SetData(location.x, location.y, data);
        }

        public bool TryResolveSlot(int slot, ItemLocation preferred, out ItemLocation location, out ItemStack stack)
        {
            location = ItemLocation.none;
            stack = ItemStack.empty;
            if (slot == 1) return TryEquipped(EquipSlot.Primary, out location, out stack);
            if (slot == 2) return TryEquipped(EquipSlot.Secondary, out location, out stack);
            if (slot < firstBindableSlot || slot > hotbarSize) return false;
            ushort item = hotbar[slot - 1];
            if (item == 0) return false;
            if (preferred.kind == LocationKind.Page && preferred.page < pageCount && pages[preferred.page].TryGetAt(preferred.x, preferred.y, out GridItem current) && current.stack.item == item && !FuelCan.RunsDry(this, current.stack))
            {
                location = ItemLocation.AtPage((InventoryPage)preferred.page, current.x, current.y, current.rotated);
                stack = current.stack;
                return true;
            }
            return FuelCan.TryBest(this, item, true, out location, out stack) || TryFind(item, out location, out stack);
        }

        public bool TryFind(ushort item, out ItemLocation location, out ItemStack stack)
        {
            location = ItemLocation.none;
            stack = ItemStack.empty;
            if (item == 0) return false;
            for (int p = 0; p < pageCount; p++)
            {
                List<GridItem> items = pages[p].items;
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].stack.item != item) continue;
                    location = ItemLocation.AtPage((InventoryPage)p, items[i].x, items[i].y, items[i].rotated);
                    stack = items[i].stack;
                    return true;
                }
            }
            if (equipment[(int)EquipSlot.Primary].item == item) return TryEquipped(EquipSlot.Primary, out location, out stack);
            if (equipment[(int)EquipSlot.Secondary].item == item) return TryEquipped(EquipSlot.Secondary, out location, out stack);
            return false;
        }

        public bool TryChooseSlot(ItemDefinition definition, out EquipSlot slot)
        {
            slot = EquipSlot.Hat;
            if (definition == null) return false;
            if (definition.isClothing)
            {
                slot = ItemRules.SlotFor(definition.clothingSlot);
                return true;
            }
            if (definition.category == ItemCategory.Mod)
            {
                for (int s = (int)EquipSlot.Mod1; s <= (int)EquipSlot.Mod3; s++)
                {
                    if (!equipment[s].isEmpty) continue;
                    slot = (EquipSlot)s;
                    return true;
                }
                slot = EquipSlot.Mod1;
                return true;
            }
            if (definition.category == ItemCategory.Relic)
            {
                slot = EquipSlot.Relic;
                return true;
            }
            if (!IsEquippableWeapon(definition)) return false;
            if (IsSecondaryItem(definition))
            {
                bool secondaryBusy = !equipment[(int)EquipSlot.Secondary].isEmpty;
                slot = secondaryBusy && equipment[(int)EquipSlot.Primary].isEmpty ? EquipSlot.Primary : EquipSlot.Secondary;
                return true;
            }
            slot = EquipSlot.Primary;
            return true;
        }

        public bool CanBeEquipped(ItemDefinition definition) => TryChooseSlot(definition, out EquipSlot slot);

        public List<ItemStack> TakeAll()
        {
            var result = new List<ItemStack>();
            for (int slot = 0; slot < equipmentCount; slot++)
            {
                if (equipment[slot].isEmpty) continue;
                result.Add(equipment[slot]);
                equipment[slot] = ItemStack.empty;
            }
            for (int p = 0; p < pageCount; p++) pages[p].TakeAll(result);
            TouchStructure();
            RefreshDerived();
            return result;
        }

        public void Clear()
        {
            for (int p = 0; p < pageCount; p++) pages[p].Clear();
            Array.Clear(equipment, 0, equipmentCount);
            Array.Clear(hotbar, 0, hotbarSize);
            TouchStructure();
            RefreshDerived();
        }

        public InventorySnapshot ToSnapshot()
        {
            int total = 0;
            for (int p = 0; p < pageCount; p++) total += pages[p].items.Count;
            var snapshot = new InventorySnapshot
            {
                widths = new byte[pageCount],
                heights = new byte[pageCount],
                itemPages = new byte[total],
                items = new GridItem[total],
                equipment = new ItemStack[equipmentCount],
                hotbar = new ushort[hotbarSize]
            };
            int cursor = 0;
            for (int p = 0; p < pageCount; p++)
            {
                Grid grid = pages[p];
                snapshot.widths[p] = (byte)Mathf.Clamp(grid.width, 0, 254);
                snapshot.heights[p] = (byte)Mathf.Clamp(grid.height, 0, 254);
                for (int i = 0; i < grid.items.Count; i++)
                {
                    snapshot.itemPages[cursor] = (byte)p;
                    snapshot.items[cursor] = grid.items[i];
                    cursor++;
                }
            }
            Array.Copy(equipment, snapshot.equipment, equipmentCount);
            Array.Copy(hotbar, snapshot.hotbar, hotbarSize);
            return snapshot;
        }

        public void Apply(InventorySnapshot snapshot)
        {
            for (int p = 0; p < pageCount; p++)
            {
                Grid grid = pages[p];
                int w = snapshot.widths != null && p < snapshot.widths.Length ? snapshot.widths[p] : 0;
                int h = snapshot.heights != null && p < snapshot.heights.Length ? snapshot.heights[p] : 0;
                grid.Resize(w, h);
                grid.items.Clear();
                grid.Touch(true);
            }
            int count = snapshot.items != null ? snapshot.items.Length : 0;
            for (int i = 0; i < count; i++)
            {
                int page = snapshot.itemPages != null && i < snapshot.itemPages.Length ? snapshot.itemPages[i] : 0;
                if (page >= pageCount || snapshot.items[i].stack.isEmpty) continue;
                pages[page].items.Add(snapshot.items[i]);
            }
            Array.Clear(equipment, 0, equipmentCount);
            if (snapshot.equipment != null) Array.Copy(snapshot.equipment, equipment, Mathf.Min(equipmentCount, snapshot.equipment.Length));
            for (int p = (int)InventoryPage.Shirt; p < pageCount; p++) pages[p].Reserve(ReservedOf(p));
            Array.Clear(hotbar, 0, hotbarSize);
            if (snapshot.hotbar != null) Array.Copy(snapshot.hotbar, hotbar, Mathf.Min(hotbarSize, snapshot.hotbar.Length));
            TouchStructure();
        }

        public InventorySave ToSave() => ToSave(db);

        public InventorySave ToSave(ItemDatabase source)
        {
            var save = new InventorySave { width = ItemRules.handsSize.x, height = ItemRules.handsSize.y, hotbar = new string[hotbarSize] };
            if (source == null) return save;
            for (int slot = 0; slot < equipmentCount; slot++)
            {
                ItemStack stack = equipment[slot];
                ItemDefinition definition = stack.isEmpty ? null : source.Get(stack.item);
                if (definition == null) continue;
                save.items.Add(new InventorySaveItem { id = definition.id, amount = stack.amount, data = stack.data, extra = stack.extra, kind = (int)LocationKind.Equipment, slot = slot });
            }
            for (int p = 0; p < pageCount; p++)
            {
                List<GridItem> items = pages[p].items;
                for (int i = 0; i < items.Count; i++)
                {
                    ItemStack stack = items[i].stack;
                    ItemDefinition definition = stack.isEmpty ? null : source.Get(stack.item);
                    if (definition == null) continue;
                    save.items.Add(new InventorySaveItem { id = definition.id, amount = stack.amount, data = stack.data, extra = stack.extra, kind = (int)LocationKind.Page, page = p, x = items[i].x, y = items[i].y, rotated = items[i].rotated });
                }
            }
            for (int i = 0; i < hotbarSize; i++)
            {
                ItemDefinition definition = hotbar[i] != 0 ? source.Get(hotbar[i]) : null;
                save.hotbar[i] = definition != null ? definition.id : string.Empty;
            }
            return save;
        }

        public void FromSave(InventorySave save, ItemDatabase source) => FromSave(save, source, null);

        public void FromSave(InventorySave save, ItemDatabase source, List<ItemStack> leftovers)
        {
            if (source != null) database = source;
            Clear();
            ItemDatabase lookup = db;
            if (save == null || save.items == null || lookup == null) return;
            var pending = new List<ItemStack>();
            for (int i = 0; i < save.items.Count; i++)
            {
                InventorySaveItem entry = save.items[i];
                if (entry == null || entry.kind != (int)LocationKind.Equipment) continue;
                ItemStack stack = lookup.Create(entry.id, entry.amount, entry.data, (uint)entry.extra);
                if (stack.isEmpty) continue;
                bool valid = entry.slot >= 0 && entry.slot < equipmentCount && equipment[entry.slot].isEmpty && CanEquip(lookup.Get(stack.item), (EquipSlot)entry.slot);
                if (valid)
                {
                    equipment[entry.slot] = stack.WithAmount(1);
                    if (stack.amount > 1) pending.Add(stack.WithAmount(stack.amount - 1));
                }
                else
                {
                    pending.Add(stack);
                }
            }
            RefreshDerived();
            for (int i = 0; i < save.items.Count; i++)
            {
                InventorySaveItem entry = save.items[i];
                if (entry == null || entry.kind != (int)LocationKind.Page) continue;
                ItemStack stack = lookup.Create(entry.id, entry.amount, entry.data, (uint)entry.extra);
                if (stack.isEmpty) continue;
                bool placed = entry.page >= 0 && entry.page < pageCount && pages[entry.page].Place(entry.x, entry.y, entry.rotated, stack);
                if (!placed) pending.Add(stack);
            }
            for (int i = 0; i < pending.Count; i++)
            {
                int rest = Add(pending[i], false);
                if (rest > 0 && leftovers != null) leftovers.Add(pending[i].WithAmount(rest));
            }
            if (save.hotbar != null)
            {
                for (int i = firstBindableSlot - 1; i < hotbarSize && i < save.hotbar.Length; i++)
                {
                    ushort bound = lookup.IndexOf(save.hotbar[i]);
                    hotbar[i] = CanUseKey(lookup.Get(bound), i + 1, out string reason) ? bound : (ushort)0;
                }
            }
            TouchStructure();
            RefreshDerived();
        }

        public static bool CanEquip(ItemDefinition definition, EquipSlot slot)
        {
            if (definition == null) return false;
            switch (slot)
            {
                case EquipSlot.Hat:
                case EquipSlot.Glasses:
                case EquipSlot.Mask:
                case EquipSlot.Shirt:
                case EquipSlot.Vest:
                case EquipSlot.Backpack:
                case EquipSlot.Pants:
                    return definition.isClothing && ItemRules.SlotFor(definition.clothingSlot) == slot;
                case EquipSlot.Primary:
                    return IsEquippableWeapon(definition);
                case EquipSlot.Secondary:
                    return IsEquippableWeapon(definition) && IsSecondaryItem(definition);
                case EquipSlot.Mod1:
                case EquipSlot.Mod2:
                case EquipSlot.Mod3:
                    return definition.category == ItemCategory.Mod;
                case EquipSlot.Relic:
                    return definition.category == ItemCategory.Relic;
                default:
                    return false;
            }
        }

        public static bool IsThrowable(ItemDefinition definition)
        {
            if (definition == null) return false;
            if (definition.weapon != null) return definition.weapon.weaponClass == WeaponClass.Throwable;
            return definition.category == ItemCategory.Explosive;
        }

        public static bool IsEquippableWeapon(ItemDefinition definition)
        {
            if (definition == null || IsThrowable(definition)) return false;
            if (definition.weapon != null) return true;
            return definition.category == ItemCategory.Weapon || definition.category == ItemCategory.Melee || definition.category == ItemCategory.Tool;
        }

        public static bool IsSecondaryItem(ItemDefinition definition)
        {
            if (definition == null) return false;
            if (definition.weapon == null) return definition.category == ItemCategory.Melee || definition.category == ItemCategory.Tool;
            switch (definition.weapon.weaponClass)
            {
                case WeaponClass.Pistol:
                case WeaponClass.Smg:
                case WeaponClass.Melee:
                case WeaponClass.Tool:
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsHoldable(ItemDefinition definition)
        {
            if (definition == null) return false;
            if (definition.weapon != null || Vehicle.IsService(definition) || TreasureSystem.IsMap(definition) || FishingRod.Holds(definition) || FarmRules.Holds(definition)) return true;
            switch (definition.category)
            {
                case ItemCategory.Weapon:
                case ItemCategory.Melee:
                case ItemCategory.Tool:
                case ItemCategory.Explosive:
                case ItemCategory.Food:
                case ItemCategory.Drink:
                case ItemCategory.Medical:
                case ItemCategory.Placeable:
                    return true;
                default:
                    return false;
            }
        }

        public static bool CanUseKey(ItemDefinition definition, int key, out string reason)
        {
            reason = null;
            if (definition == null || !IsHoldable(definition))
            {
                reason = "Esse item não vai na barra de atalhos.";
                return false;
            }
            bool weapon = IsEquippableWeapon(definition);
            bool primary = weapon && !IsSecondaryItem(definition);
            bool sidearm = weapon && !primary && definition.weapon != null && definition.weapon.isGun;
            if (primary && key != 1) reason = definition.displayName + " é arma primária: só vai na tecla 1.";
            else if (sidearm && key != 2) reason = definition.displayName + " é arma secundária: só vai na tecla 2.";
            else if (key == 1 && !primary) reason = "A tecla 1 é só para arma primária.";
            else if (key == 2 && !weapon) reason = "A tecla 2 é só para arma secundária.";
            return reason == null;
        }

        public static bool IsQuickItem(ItemDefinition definition)
        {
            if (definition == null) return false;
            if (Vehicle.IsService(definition) || TreasureSystem.IsMap(definition) || FishingRod.Holds(definition) || FarmRules.Holds(definition)) return true;
            switch (definition.category)
            {
                case ItemCategory.Explosive:
                case ItemCategory.Food:
                case ItemCategory.Drink:
                case ItemCategory.Medical:
                case ItemCategory.Placeable:
                    return true;
                default:
                    return false;
            }
        }

        public static EquipSlot SlotForPage(InventoryPage page)
        {
            switch (page)
            {
                case InventoryPage.Shirt: return EquipSlot.Shirt;
                case InventoryPage.Pants: return EquipSlot.Pants;
                case InventoryPage.Vest: return EquipSlot.Vest;
                case InventoryPage.Backpack: return EquipSlot.Backpack;
                default: return EquipSlot.Relic;
            }
        }

        public static string PageName(InventoryPage page)
        {
            switch (page)
            {
                case InventoryPage.Shirt: return "Camisa";
                case InventoryPage.Pants: return "Calça";
                case InventoryPage.Vest: return "Colete";
                case InventoryPage.Backpack: return "Mochila";
                default: return "Mãos";
            }
        }

        public static string SlotName(EquipSlot slot)
        {
            switch (slot)
            {
                case EquipSlot.Hat: return "Chapéu";
                case EquipSlot.Glasses: return "Óculos";
                case EquipSlot.Mask: return "Máscara";
                case EquipSlot.Shirt: return "Camisa";
                case EquipSlot.Vest: return "Colete";
                case EquipSlot.Backpack: return "Mochila";
                case EquipSlot.Pants: return "Calça";
                case EquipSlot.Primary: return "Primária";
                case EquipSlot.Secondary: return "Secundária";
                case EquipSlot.Mod1: return "Mod 1";
                case EquipSlot.Mod2: return "Mod 2";
                case EquipSlot.Mod3: return "Mod 3";
                default: return "Relíquia";
            }
        }

        static string EmptyFirstText(InventoryPage page)
        {
            switch (page)
            {
                case InventoryPage.Shirt: return "Esvazie os bolsos da camisa primeiro.";
                case InventoryPage.Pants: return "Esvazie os bolsos da calça primeiro.";
                case InventoryPage.Vest: return "Esvazie o colete primeiro.";
                default: return "Esvazie a mochila primeiro.";
            }
        }

        bool MoveInternal(ItemLocation from, ItemLocation to, int amount, bool whole, Grid fromGrid, Grid toGrid, bool fromGround)
        {
            lifted.Clear();
            if (from.kind == LocationKind.Equipment) LiftContents(from.slot);
            if (!TakeAt(from, fromGrid, amount, out ItemStack moving, out Origin origin)) return false;
            if (from.kind == LocationKind.Container && to.kind == LocationKind.Page && !to.isAuto && !FusesAt(to, toGrid, moving))
            {
                var item = Definition(moving.item);
                if ((item.isClothing || item.category == ItemCategory.Mod) && TryAutoSlot(item, out EquipSlot slot))
                    to = ItemLocation.AtEquip(slot);
            }
            if (from.kind == LocationKind.Equipment && to.kind == LocationKind.Page && to.isAuto && from.index <= (int)EquipSlot.Pants)
            {
                StowLifted();
                StowOrSpill(moving, -1);
                return true;
            }
            if (to.isAuto)
            {
                int rest = to.kind == LocationKind.Container ? toGrid.Insert(moving) : Add(moving, from.kind == LocationKind.Container);
                if (rest >= moving.amount) return Fail(to.kind == LocationKind.Container ? "Não tem espaço no contêiner." : "Não tem espaço no inventário.");
                if (rest > 0 && !PutBack(origin, fromGrid, moving.WithAmount(rest))) return Fail("Não tem espaço.");
                StowLifted();
                return true;
            }
            if (to.kind == LocationKind.Equipment && to.index <= (int)EquipSlot.Pants && whole && !equipment[to.index].isEmpty) return SwapClothing(to.slot, moving, origin, fromGrid);
            if (!PutAt(to, toGrid, moving, whole, out int leftover, out ItemStack displaced)) return false;
            StowLifted();
            if (leftover > 0 && !PutBack(origin, fromGrid, moving.WithAmount(leftover))) return Fail("Não tem espaço.");
            if (displaced.isEmpty) return true;
            if (fromGround || !PlaceDisplaced(displaced, origin, fromGrid)) StowOrSpill(displaced, -1);
            return true;
        }

        bool TryPeek(ItemLocation location, Grid containerGrid, out ItemStack stack)
        {
            stack = ItemStack.empty;
            if (location.kind == LocationKind.Equipment)
            {
                if (location.index >= equipmentCount) return false;
                stack = equipment[location.index];
                return !stack.isEmpty;
            }
            Grid grid = GridFor(location, containerGrid);
            if (grid == null || !grid.TryGetAt(location.x, location.y, out GridItem item)) return false;
            stack = item.stack;
            return !stack.isEmpty;
        }

        bool TakeAt(ItemLocation location, Grid containerGrid, int amount, out ItemStack taken, out Origin origin)
        {
            taken = ItemStack.empty;
            origin = new Origin { kind = location.kind, page = location.page };
            if (location.kind == LocationKind.Equipment)
            {
                int slot = location.index;
                if (slot >= equipmentCount || equipment[slot].isEmpty) return Fail("Não há nada aí.");
                if (!EquipmentRemovable((EquipSlot)slot)) return false;
                ItemStack current = equipment[slot];
                int take = amount <= 0 ? current.amount : Mathf.Min(amount, current.amount);
                taken = current.WithAmount(take);
                equipment[slot] = take >= current.amount ? ItemStack.empty : current.WithAmount(current.amount - take);
                origin.slot = slot;
                TouchStructure();
                RefreshDerived();
                return true;
            }
            Grid grid = GridFor(location, containerGrid);
            if (grid == null) return Fail("Não há nada aí.");
            int index = grid.IndexAt(location.x, location.y);
            if (index < 0) return Fail("Não há nada aí.");
            GridItem item = grid.items[index];
            origin.x = item.x;
            origin.y = item.y;
            origin.rotated = item.rotated;
            return grid.TakeIndex(index, amount, out taken) || Fail("Não há nada aí.");
        }

        bool PutAt(ItemLocation location, Grid containerGrid, ItemStack stack, bool allowSwap, out int leftover, out ItemStack displaced)
        {
            leftover = stack.amount;
            displaced = ItemStack.empty;
            if (location.kind == LocationKind.Equipment)
            {
                int slot = location.index;
                if (slot >= equipmentCount) return Fail("Espaço inválido.");
                ItemDefinition definition = Definition(stack.item);
                if (!CanEquip(definition, (EquipSlot)slot)) return Fail(definition != null ? definition.displayName + " não vai em " + SlotName((EquipSlot)slot) + "." : "Isso não vai aí.");
                if (ItemLevels.CanFuse(definition, equipment[slot], stack))
                {
                    equipment[slot] = lastFused = ItemLevels.Fused(equipment[slot]);
                    leftover = stack.amount - 1;
                    TouchStructure();
                    RefreshDerived();
                    return true;
                }
                if (!equipment[slot].isEmpty)
                {
                    if (!allowSwap) return Fail("Esse espaço já está ocupado.");
                    if (!EquipmentRemovable((EquipSlot)slot)) return false;
                    displaced = equipment[slot];
                }
                equipment[slot] = stack.WithAmount(1);
                leftover = stack.amount - 1;
                TouchStructure();
                RefreshDerived();
                return true;
            }
            Grid grid = GridFor(location, containerGrid);
            if (grid == null || grid.width <= 0 || grid.height <= 0) return Fail("Não cabe aí.");
            int index = grid.IndexAt(location.x, location.y);
            if (index >= 0)
            {
                ItemStack existing = grid.items[index].stack;
                ItemDefinition kind = Definition(stack.item);
                if (ItemLevels.CanFuse(kind, existing, stack))
                {
                    lastFused = ItemLevels.Fused(existing);
                    grid.SetData(location.x, location.y, lastFused.data);
                    TouchStructure();
                    leftover = stack.amount - 1;
                    return true;
                }
                if (ItemLevels.SameMod(kind, existing, stack)) return Fail(ItemLevels.Refusal(kind, existing, stack));
                if (existing.item != stack.item || existing.data != stack.data || existing.extra != stack.extra || grid.MaxStack(stack.item) <= 1) return Fail("Esse espaço já está ocupado.");
                int added = grid.AddToIndex(index, stack.amount);
                if (added <= 0) return Fail("Essa pilha já está cheia.");
                leftover = stack.amount - added;
                return true;
            }
            int amount = Mathf.Min(stack.amount, grid.MaxStack(stack.item));
            if (!grid.Place(location.x, location.y, location.isRotated, stack.WithAmount(amount))) return Fail("Não cabe aí.");
            leftover = stack.amount - amount;
            return true;
        }

        bool FusesAt(ItemLocation location, Grid containerGrid, ItemStack stack)
        {
            Grid grid = GridFor(location, containerGrid);
            return grid != null && grid.TryGetAt(location.x, location.y, out GridItem item) && ItemLevels.CanFuse(Definition(stack.item), item.stack, stack);
        }

        bool PutBack(Origin origin, Grid containerGrid, ItemStack stack)
        {
            if (stack.isEmpty) return true;
            if (origin.kind == LocationKind.Equipment)
            {
                ItemStack current = equipment[origin.slot];
                if (current.isEmpty)
                {
                    equipment[origin.slot] = stack;
                }
                else
                {
                    if (current.item != stack.item || current.data != stack.data || current.extra != stack.extra || current.amount + stack.amount > MaxStack(stack.item)) return Add(stack, false) <= 0;
                    equipment[origin.slot] = current.WithAmount(current.amount + stack.amount);
                }
                TouchStructure();
                RefreshDerived();
                return true;
            }
            Grid grid = origin.kind == LocationKind.Container ? containerGrid : origin.page < pageCount ? pages[origin.page] : null;
            if (grid == null) return false;
            int remaining = stack.amount;
            int index = grid.IndexAt(origin.x, origin.y);
            if (index >= 0)
            {
                ItemStack existing = grid.items[index].stack;
                if (existing.item == stack.item && existing.data == stack.data && existing.extra == stack.extra) remaining -= grid.AddToIndex(index, remaining);
            }
            else if (grid.Place(origin.x, origin.y, origin.rotated, stack))
            {
                remaining = 0;
            }
            if (remaining > 0) remaining = grid.Insert(stack.WithAmount(remaining));
            if (remaining > 0 && origin.kind == LocationKind.Page) remaining = Add(stack.WithAmount(remaining), false);
            return remaining <= 0;
        }

        bool PlaceDisplaced(ItemStack displaced, Origin origin, Grid containerGrid)
        {
            if (origin.kind == LocationKind.Equipment)
            {
                if (equipment[origin.slot].isEmpty && CanEquip(Definition(displaced.item), (EquipSlot)origin.slot))
                {
                    equipment[origin.slot] = displaced;
                    TouchStructure();
                    RefreshDerived();
                    return true;
                }
                return Add(displaced, false) <= 0;
            }
            Grid grid = origin.kind == LocationKind.Container ? containerGrid : origin.page < pageCount ? pages[origin.page] : null;
            if (grid != null)
            {
                if (grid.Place(origin.x, origin.y, false, displaced) || grid.Place(origin.x, origin.y, true, displaced)) return true;
                int rest = grid.Insert(displaced);
                if (rest <= 0) return true;
                displaced = displaced.WithAmount(rest);
            }
            return Add(displaced, false) <= 0;
        }

        bool PlaceNew(ItemStack stack, int preferredPage)
        {
            if (preferredPage >= 0 && preferredPage < pageCount && pages[preferredPage].PlaceAnywhere(stack)) return true;
            for (int p = 0; p < pageCount; p++)
            {
                if (p != preferredPage && pages[p].PlaceAnywhere(stack)) return true;
            }
            return false;
        }

        bool TryAutoSlot(ItemDefinition definition, out EquipSlot slot)
        {
            slot = EquipSlot.Hat;
            if (definition.isClothing)
            {
                slot = ItemRules.SlotFor(definition.clothingSlot);
                return equipment[(int)slot].isEmpty;
            }
            if (definition.category == ItemCategory.Mod)
            {
                for (int s = (int)EquipSlot.Mod1; s <= (int)EquipSlot.Mod3; s++)
                {
                    if (!equipment[s].isEmpty) continue;
                    slot = (EquipSlot)s;
                    return true;
                }
                return false;
            }
            if (definition.category == ItemCategory.Relic)
            {
                slot = EquipSlot.Relic;
                return equipment[(int)slot].isEmpty;
            }
            if (!IsEquippableWeapon(definition)) return false;
            slot = IsSecondaryItem(definition) ? EquipSlot.Secondary : EquipSlot.Primary;
            return equipment[(int)slot].isEmpty;
        }

        void AutoBind(ushort item, ItemDefinition definition)
        {
            if (!IsQuickItem(definition)) return;
            int first = firstBindableSlot - 1;
            for (int i = first; i < hotbarSize; i++)
            {
                if (hotbar[i] == item) return;
            }
            for (int i = first; i < hotbarSize; i++)
            {
                if (hotbar[i] != 0) continue;
                hotbar[i] = item;
                TouchStructure();
                return;
            }
            for (int i = first; i < hotbarSize; i++)
            {
                if (Count(hotbar[i]) > 0) continue;
                hotbar[i] = item;
                TouchStructure();
                return;
            }
        }

        bool EquipmentRemovable(EquipSlot slot)
        {
            if (!ItemRules.PageFromSlot(slot, out InventoryPage page) || pages[(int)page].isEmpty) return true;
            return Fail(EmptyFirstText(page));
        }

        int CountRemovable(ushort item)
        {
            int total = CountInPages(item);
            for (int slot = 0; slot < equipmentCount; slot++)
            {
                if (equipment[slot].item != item || equipment[slot].isEmpty) continue;
                if (!ItemRules.PageFromSlot((EquipSlot)slot, out InventoryPage page) || pages[(int)page].isEmpty) total += equipment[slot].amount;
            }
            return total;
        }

        bool TryEquipped(EquipSlot slot, out ItemLocation location, out ItemStack stack)
        {
            stack = equipment[(int)slot];
            location = stack.isEmpty ? ItemLocation.none : ItemLocation.AtEquip(slot);
            return !stack.isEmpty;
        }

        bool IsNoOp(ItemLocation from, ItemLocation to, Grid fromGrid, Grid toGrid, bool whole)
        {
            if (to.isAuto) return false;
            if (from.kind == LocationKind.Equipment || to.kind == LocationKind.Equipment) return from.kind == to.kind && from.index == to.index;
            Grid source = GridFor(from, fromGrid);
            if (source == null || source != GridFor(to, toGrid) || !whole) return false;
            if (!source.TryGetAt(from.x, from.y, out GridItem item)) return false;
            return item.x == to.x && item.y == to.y && source.NormalizeRotation(item.stack.item, to.isRotated) == item.rotated;
        }

        Grid GridFor(ItemLocation location, Grid containerGrid)
        {
            if (location.kind == LocationKind.Container) return containerGrid;
            if (location.kind == LocationKind.Page && location.page < pageCount) return pages[location.page];
            return null;
        }

        int ReservedOf(int page)
        {
            ItemDefinition definition = Definition(equipment[(int)SlotForPage((InventoryPage)page)].item);
            return definition != null && definition.hasStorage ? definition.reservedCells : 0;
        }

        void RefreshDerived()
        {
            pages[(int)InventoryPage.Hands].Resize(ItemRules.handsSize.x, ItemRules.handsSize.y);
            for (int p = (int)InventoryPage.Shirt; p < pageCount; p++)
            {
                ItemDefinition definition = Definition(equipment[(int)SlotForPage((InventoryPage)p)].item);
                bool storage = definition != null && definition.hasStorage;
                pages[p].Resize(storage ? definition.storageWidth : 0, storage ? definition.storageHeight : 0);
                pages[p].Reserve(ReservedOf(p));
            }
            ushort primary = equipment[(int)EquipSlot.Primary].isEmpty ? (ushort)0 : equipment[(int)EquipSlot.Primary].item;
            ushort secondary = equipment[(int)EquipSlot.Secondary].isEmpty ? (ushort)0 : equipment[(int)EquipSlot.Secondary].item;
            if (hotbar[0] == primary && hotbar[1] == secondary) return;
            hotbar[0] = primary;
            hotbar[1] = secondary;
            TouchStructure();
        }

        void SaveState(Grid fromGrid, Grid toGrid)
        {
            for (int p = 0; p < pageCount; p++) savedPages[p].CopyFrom(pages[p], true);
            Array.Copy(equipment, savedEquipment, equipmentCount);
            Array.Copy(hotbar, savedHotbar, hotbarSize);
            savedOwnVersion = ownVersion;
            savedOwnStructureVersion = ownStructureVersion;
            if (fromGrid != null) savedFrom.CopyFrom(fromGrid, true);
            if (toGrid != null && toGrid != fromGrid) savedTo.CopyFrom(toGrid, true);
        }

        void RestoreState(Grid fromGrid, Grid toGrid)
        {
            for (int p = 0; p < pageCount; p++) pages[p].CopyFrom(savedPages[p], true);
            Array.Copy(savedEquipment, equipment, equipmentCount);
            Array.Copy(savedHotbar, hotbar, hotbarSize);
            ownVersion = savedOwnVersion;
            ownStructureVersion = savedOwnStructureVersion;
            if (fromGrid != null) fromGrid.CopyFrom(savedFrom, true);
            if (toGrid != null && toGrid != fromGrid) toGrid.CopyFrom(savedTo, true);
        }

        void TouchStructure()
        {
            ownVersion++;
            ownStructureVersion++;
        }

        bool Fail(string message)
        {
            lastError = message;
            return false;
        }
    }
}
