using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct InventorySnapshot : INetworkSerializable
    {
        public byte[] widths;
        public byte[] heights;
        public byte[] itemPages;
        public GridItem[] items;
        public ItemStack[] equipment;
        public ushort[] hotbar;

        public int itemCount => items != null ? items.Length : 0;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            SerializeBytes(serializer, ref widths);
            SerializeBytes(serializer, ref heights);
            int count = items != null ? items.Length : 0;
            serializer.SerializeValue(ref count);
            if (serializer.IsReader || items == null)
            {
                count = Mathf.Clamp(count, 0, 4096);
                items = new GridItem[count];
                itemPages = new byte[count];
            }
            for (int i = 0; i < count; i++)
            {
                byte page = itemPages != null && i < itemPages.Length ? itemPages[i] : (byte)0;
                serializer.SerializeValue(ref page);
                items[i].NetworkSerialize(serializer);
                if (serializer.IsReader) itemPages[i] = page;
            }
            int equipmentLength = equipment != null ? equipment.Length : 0;
            serializer.SerializeValue(ref equipmentLength);
            if (serializer.IsReader || equipment == null) equipment = new ItemStack[Mathf.Clamp(equipmentLength, 0, 64)];
            for (int i = 0; i < equipment.Length; i++) equipment[i].NetworkSerialize(serializer);
            int hotbarLength = hotbar != null ? hotbar.Length : 0;
            serializer.SerializeValue(ref hotbarLength);
            if (serializer.IsReader || hotbar == null) hotbar = new ushort[Mathf.Clamp(hotbarLength, 0, 64)];
            for (int i = 0; i < hotbar.Length; i++) serializer.SerializeValue(ref hotbar[i]);
        }

        static void SerializeBytes<T>(BufferSerializer<T> serializer, ref byte[] values) where T : IReaderWriter
        {
            int length = values != null ? values.Length : 0;
            serializer.SerializeValue(ref length);
            if (serializer.IsReader || values == null) values = new byte[Mathf.Clamp(length, 0, 64)];
            for (int i = 0; i < values.Length; i++) serializer.SerializeValue(ref values[i]);
        }
    }

    public struct ContainerSnapshot : INetworkSerializable
    {
        public byte width;
        public byte height;
        public GridItem[] items;

        public bool isEmpty => items == null || items.Length == 0;
        public int itemCount => items != null ? items.Length : 0;

        public static ContainerSnapshot From(InventoryModel.Grid grid)
        {
            if (grid == null) return new ContainerSnapshot { items = new GridItem[0] };
            var snapshot = new ContainerSnapshot
            {
                width = (byte)Mathf.Clamp(grid.width, 0, 254),
                height = (byte)Mathf.Clamp(grid.height, 0, 254),
                items = new GridItem[grid.items.Count]
            };
            grid.items.CopyTo(snapshot.items);
            return snapshot;
        }

        public void ApplyTo(InventoryModel.Grid grid)
        {
            if (grid == null) return;
            grid.Resize(width, height);
            grid.items.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if (!items[i].stack.isEmpty) grid.items.Add(items[i]);
                }
            }
            grid.Touch(true);
        }

        public InventoryModel.Grid ToGrid(ItemDatabase database)
        {
            var grid = new InventoryModel.Grid(width, height, database);
            ApplyTo(grid);
            return grid;
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref width);
            serializer.SerializeValue(ref height);
            int count = items != null ? items.Length : 0;
            serializer.SerializeValue(ref count);
            if (serializer.IsReader || items == null) items = new GridItem[Mathf.Clamp(count, 0, 4096)];
            for (int i = 0; i < items.Length; i++) items[i].NetworkSerialize(serializer);
        }
    }

    [Serializable]
    public struct EquipmentVisuals : INetworkSerializeByMemcpy, IEquatable<EquipmentVisuals>
    {
        public ushort hat;
        public ushort glasses;
        public ushort mask;
        public ushort maskWear;
        public ushort shirt;
        public ushort vest;
        public ushort backpack;
        public ushort pants;
        public ushort relic;
        public ushort held;
        public uint heldExtra;
        public ushort heldLevel;

        public static EquipmentVisuals From(InventoryModel model, ItemStack held)
        {
            var visuals = new EquipmentVisuals { held = held.item, heldExtra = held.extra, heldLevel = (ushort)(Meals.Shares(held.definition) ? held.data : FuelCan.Level(held)) };
            if (model == null) return visuals;
            visuals.hat = Item(model, EquipSlot.Hat);
            visuals.glasses = Item(model, EquipSlot.Glasses);
            visuals.mask = Item(model, EquipSlot.Mask);
            visuals.maskWear = (ushort)WearOf(model.equipment[(int)EquipSlot.Mask]);
            visuals.shirt = Item(model, EquipSlot.Shirt);
            visuals.vest = Item(model, EquipSlot.Vest);
            visuals.backpack = Item(model, EquipSlot.Backpack);
            visuals.pants = Item(model, EquipSlot.Pants);
            visuals.relic = Item(model, EquipSlot.Relic);
            return visuals;
        }

        public ushort Get(EquipSlot slot)
        {
            switch (slot)
            {
                case EquipSlot.Hat: return hat;
                case EquipSlot.Glasses: return glasses;
                case EquipSlot.Mask: return mask;
                case EquipSlot.Shirt: return shirt;
                case EquipSlot.Vest: return vest;
                case EquipSlot.Backpack: return backpack;
                case EquipSlot.Pants: return pants;
                case EquipSlot.Relic: return relic;
                default: return 0;
            }
        }

        public bool Equals(EquipmentVisuals other)
        {
            return hat == other.hat && glasses == other.glasses && mask == other.mask && maskWear == other.maskWear && shirt == other.shirt && vest == other.vest && backpack == other.backpack && pants == other.pants && relic == other.relic && held == other.held && heldExtra == other.heldExtra && heldLevel == other.heldLevel;
        }

        public override bool Equals(object obj) => obj is EquipmentVisuals other && Equals(other);

        public override int GetHashCode() => hat ^ glasses << 2 ^ mask << 4 ^ maskWear << 5 ^ shirt << 6 ^ vest << 8 ^ backpack << 10 ^ pants << 12 ^ relic << 14 ^ held << 16;

        static int WearOf(ItemStack mask) => GasMask.Is(mask) ? GasMask.Stage(GasMask.Left(mask)) : 0;

        static ushort Item(InventoryModel model, EquipSlot slot)
        {
            ItemStack stack = model.equipment[(int)slot];
            return stack.isEmpty ? (ushort)0 : stack.item;
        }
    }
}
