using System;
using UnityEngine;

namespace Ilhado
{
    public enum InventoryArea : byte
    {
        Page,
        Equipment,
        Container,
        Ground
    }

    public struct InventoryRef : IEquatable<InventoryRef>
    {
        public InventoryArea area;
        public InventoryPage page;
        public EquipSlot slot;
        public int x;
        public int y;

        public static InventoryRef AtPage(InventoryPage page, int x, int y) => new InventoryRef { area = InventoryArea.Page, page = page, x = x, y = y };

        public static InventoryRef AtEquip(EquipSlot slot) => new InventoryRef { area = InventoryArea.Equipment, slot = slot };

        public static InventoryRef AtContainer(int x, int y) => new InventoryRef { area = InventoryArea.Container, x = x, y = y };

        public static InventoryRef AtGround(int x, int y) => new InventoryRef { area = InventoryArea.Ground, x = x, y = y };

        public bool Equals(InventoryRef other)
        {
            if (area != other.area) return false;
            if (area == InventoryArea.Equipment) return slot == other.slot;
            if (area == InventoryArea.Page && page != other.page) return false;
            return x == other.x && y == other.y;
        }

        public override bool Equals(object obj) => obj is InventoryRef other && Equals(other);

        public override int GetHashCode() => (int)area | (int)page << 3 | (int)slot << 6 | x << 12 | y << 20;
    }

    public static class InventoryBridge
    {
        public static bool Missing<T>(T value) => value == null;

        public static PlayerInventory LocalInventory()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.IsSpawned) return null;
            PlayerInventory inventory = player.inventory;
            if (inventory == null || !inventory.IsSpawned) return null;
            return inventory;
        }

        public static bool ReadPage(PlayerInventory inventory, InventoryPage page, InventoryGridData target)
        {
            target.Reset(0, 0);
            if (inventory == null || inventory.model == null) return false;
            var grid = inventory.model.Page(page);
            if (grid == null) return false;
            target.Reset(grid.width, grid.height, grid.reserved);
            var items = grid.items;
            if (items == null) return true;
            foreach (var item in items) target.Add(item.x, item.y, item.rotated, item.stack);
            return true;
        }

        public static void ReadEquipment(PlayerInventory inventory, ItemStack[] target)
        {
            for (int i = 0; i < target.Length; i++) target[i] = ItemStack.empty;
            if (inventory == null || inventory.model == null) return;
            ItemStack[] equipment = inventory.model.equipment;
            if (equipment == null) return;
            int count = Mathf.Min(equipment.Length, target.Length);
            for (int i = 0; i < count; i++) target[i] = equipment[i];
        }

        public static bool ReadContainer(ContainerBase container, InventoryGridData target)
        {
            target.Reset(0, 0);
            if (container == null) return false;
            target.Reset(container.width, container.height);
            var snapshot = container.localSnapshot;
            if (Missing(snapshot)) return true;
            var items = snapshot.items;
            if (items == null) return true;
            foreach (var item in items) target.Add(item.x, item.y, item.rotated, item.stack);
            return true;
        }

        public static object ContainerToken(ContainerBase container)
        {
            if (container == null) return null;
            var snapshot = container.localSnapshot;
            if (Missing(snapshot)) return null;
            return snapshot.items;
        }

        public static int Count(PlayerInventory inventory, ushort item)
        {
            if (inventory == null || inventory.model == null || item == 0) return 0;
            return inventory.model.Count(item);
        }

        public static int LocalCount(ItemDefinition definition)
        {
            if (definition == null || Game.items == null) return 0;
            return Count(LocalInventory(), Game.items.IndexOf(definition));
        }

        public static ushort Binding(PlayerInventory inventory, int key)
        {
            if (inventory == null || inventory.hotbar == null) return 0;
            int index = key - 1;
            if (index < 0 || index >= inventory.hotbar.Length) return 0;
            return inventory.hotbar[index];
        }

        public static int HeldKey(PlayerInventory inventory)
        {
            if (inventory == null || !inventory.IsSpawned) return 0;
            return inventory.heldSlot.Value;
        }

        public static bool TryGetHeld(PlayerInventory inventory, out InventoryRef held)
        {
            held = default;
            if (HeldKey(inventory) == 0) return false;
            ItemLocation location = inventory.heldLocation;
            switch (location.kind)
            {
                case LocationKind.Page:
                    held = InventoryRef.AtPage((InventoryPage)location.page, location.x, location.y);
                    return true;
                case LocationKind.Equipment:
                    held = InventoryRef.AtEquip((EquipSlot)location.index);
                    return true;
                default:
                    return false;
            }
        }

        public static CharacterProfile LocalProfile()
        {
            PlayerAgent player = Game.localPlayer;
            if (player != null && player.IsSpawned) return player.profile.Value;
            return GameSettings.profile;
        }

        public static bool TryLocation(InventoryRef reference, bool rotated, ContainerBase container, out ItemLocation location)
        {
            switch (reference.area)
            {
                case InventoryArea.Page:
                    location = ItemLocation.AtPage(reference.page, reference.x, reference.y);
                    location.index = rotated ? (byte)1 : (byte)0;
                    return true;
                case InventoryArea.Equipment:
                    location = ItemLocation.AtEquip(reference.slot);
                    return true;
                case InventoryArea.Container:
                    if (container == null || !container.IsSpawned) break;
                    location = ItemLocation.AtContainer(container, reference.x, reference.y);
                    location.index = rotated ? (byte)1 : (byte)0;
                    return true;
            }
            location = default;
            return false;
        }

        public static bool Move(InventoryRef from, InventoryRef to, bool rotated, int amount, ContainerBase container)
        {
            PlayerInventory inventory = LocalInventory();
            if (inventory == null || amount <= 0) return false;
            if (!TryLocation(from, false, container, out ItemLocation source)) return false;
            if (!TryLocation(to, rotated, container, out ItemLocation target)) return false;
            inventory.RequestMoveRpc(source, target, (ushort)Mathf.Clamp(amount, 1, ushort.MaxValue));
            return true;
        }

        public static bool Drop(InventoryRef from, int amount, ContainerBase container)
        {
            PlayerInventory inventory = LocalInventory();
            if (inventory == null || amount <= 0) return false;
            if (!TryLocation(from, false, container, out ItemLocation source)) return false;
            inventory.RequestDropRpc(source, (ushort)Mathf.Clamp(amount, 1, ushort.MaxValue));
            return true;
        }

        public static bool TakeGround(GroundItemRef from, InventoryRef to, bool rotated, int amount, ContainerBase container)
        {
            if (!TryLocation(to, rotated, container, out ItemLocation target)) return false;
            return TakeGround(from, target, amount);
        }

        public static bool TakeGround(GroundItemRef from, ItemLocation to, int amount)
        {
            PlayerInventory inventory = LocalInventory();
            if (inventory == null || amount <= 0) return false;
            inventory.RequestTakeGroundRpc(from, to, (ushort)Mathf.Clamp(amount, 1, ushort.MaxValue));
            return true;
        }

        public static bool Use(InventoryRef at, ContainerBase container)
        {
            PlayerInventory inventory = LocalInventory();
            if (inventory == null) return false;
            if (!TryLocation(at, false, container, out ItemLocation location)) return false;
            inventory.RequestUseRpc(location);
            return true;
        }

        public static bool BindHotbar(int key, ushort item)
        {
            PlayerInventory inventory = LocalInventory();
            if (inventory == null || !InventoryRules.IsBindableKey(key)) return false;
            inventory.RequestBindHotbarRpc((byte)key, item);
            return true;
        }

        public static bool Craft(int recipeIndex, int count)
        {
            PlayerInventory inventory = LocalInventory();
            if (inventory == null || recipeIndex < 0 || recipeIndex > ushort.MaxValue || count <= 0) return false;
            inventory.RequestCraftRpc((ushort)recipeIndex, (byte)Mathf.Clamp(count, 1, 255));
            return true;
        }

        public static void CloseContainer(ContainerBase container)
        {
            if (container == null || !container.IsSpawned) return;
            container.RequestCloseRpc();
        }

        public static bool Sell(Trader trader, InventoryRef at)
        {
            if (trader == null || !trader.IsSpawned || LocalInventory() == null) return false;
            if (!TryLocation(at, false, null, out ItemLocation location)) return false;
            trader.RequestSellRpc(location);
            return true;
        }

        public static bool Buy(Trader trader, int entryIndex, int quantity)
        {
            if (trader == null || !trader.IsSpawned || LocalInventory() == null || entryIndex < 0 || quantity <= 0) return false;
            trader.RequestBuyRpc(entryIndex, quantity);
            return true;
        }

        public static ShopCatalog CatalogOf(Trader trader)
        {
            if (trader == null) return null;
            ShopCatalog catalog = trader.catalog;
            if (catalog != null) return catalog;
            if (Game.data == null) return null;
            if (!string.IsNullOrEmpty(trader.shopId))
            {
                catalog = Game.data.FindShop(trader.shopId);
                if (catalog != null) return catalog;
            }
            WorldState world = Game.world;
            if (world == null || !world.IsSpawned) return null;
            MapDefinition map = world.map;
            return map != null ? Game.data.FindShop(map.shopId) : null;
        }

        public static string ContainerTitle(ContainerBase container)
        {
            if (container == null) return "";
            string value = container.displayTitle;
            if (string.IsNullOrEmpty(value)) value = container.title;
            return string.IsNullOrEmpty(value) ? "Recipiente" : value;
        }

        public static ushort ItemIndex(ItemDefinition definition)
        {
            if (definition == null || Game.items == null) return 0;
            return Game.items.IndexOf(definition);
        }
    }
}
