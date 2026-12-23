using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum ItemCategory : byte
    {
        Misc,
        Weapon,
        Ammo,
        Melee,
        Tool,
        Clothing,
        Food,
        Drink,
        Medical,
        Material,
        Placeable,
        Explosive,
        Mod,
        Relic,
        Currency,
        Attachment
    }

    public enum ClothingSlot : byte
    {
        None,
        Hat,
        Glasses,
        Mask,
        Shirt,
        Vest,
        Backpack,
        Pants
    }

    public enum Rarity : byte
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Relic
    }

    public enum EquipSlot : byte
    {
        Hat,
        Glasses,
        Mask,
        Shirt,
        Vest,
        Backpack,
        Pants,
        Primary,
        Secondary,
        Mod1,
        Mod2,
        Mod3,
        Relic
    }

    public enum InventoryPage : byte
    {
        Hands,
        Shirt,
        Pants,
        Vest,
        Backpack
    }

    [Serializable]
    public struct ItemStack : INetworkSerializable, IEquatable<ItemStack>
    {
        public ushort item;
        public ushort amount;
        public ushort data;
        public uint extra;

        public static readonly ItemStack empty = default;

        public ItemStack(ushort item, int amount, int data = 0, uint extra = 0)
        {
            this.item = item;
            this.amount = (ushort)Mathf.Clamp(amount, 0, ushort.MaxValue);
            this.data = (ushort)Mathf.Clamp(data, 0, ushort.MaxValue);
            this.extra = extra;
        }

        public bool isEmpty => item == 0 || amount == 0;

        public ItemDefinition definition => Game.items != null ? Game.items.Get(item) : null;

        public ItemStack WithAmount(int value) => new ItemStack(item, value, data, extra);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref item);
            serializer.SerializeValue(ref amount);
            serializer.SerializeValue(ref data);
            serializer.SerializeValue(ref extra);
        }

        public bool Equals(ItemStack other) => item == other.item && amount == other.amount && data == other.data && extra == other.extra;

        public override bool Equals(object obj) => obj is ItemStack other && Equals(other);

        public override int GetHashCode() => item | amount << 16 ^ data << 8 ^ (int)(extra * 397);
    }

    public static class ItemRules
    {
        public static readonly Vector2Int handsSize = new Vector2Int(5, 3);

        public static EquipSlot SlotFor(ClothingSlot slot)
        {
            switch (slot)
            {
                case ClothingSlot.Hat: return EquipSlot.Hat;
                case ClothingSlot.Glasses: return EquipSlot.Glasses;
                case ClothingSlot.Mask: return EquipSlot.Mask;
                case ClothingSlot.Shirt: return EquipSlot.Shirt;
                case ClothingSlot.Vest: return EquipSlot.Vest;
                case ClothingSlot.Backpack: return EquipSlot.Backpack;
                default: return EquipSlot.Pants;
            }
        }

        public static bool PageFromSlot(EquipSlot slot, out InventoryPage page)
        {
            switch (slot)
            {
                case EquipSlot.Shirt: page = InventoryPage.Shirt; return true;
                case EquipSlot.Pants: page = InventoryPage.Pants; return true;
                case EquipSlot.Vest: page = InventoryPage.Vest; return true;
                case EquipSlot.Backpack: page = InventoryPage.Backpack; return true;
                default: page = InventoryPage.Hands; return false;
            }
        }

        public static Color RarityColor(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return new Color32(110, 200, 90, 255);
                case Rarity.Rare: return new Color32(80, 150, 240, 255);
                case Rarity.Epic: return new Color32(176, 96, 240, 255);
                case Rarity.Legendary: return new Color32(250, 190, 50, 255);
                case Rarity.Relic: return new Color32(255, 80, 60, 255);
                default: return new Color32(200, 200, 200, 255);
            }
        }

        public static string RarityName(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return "Incomum";
                case Rarity.Rare: return "Raro";
                case Rarity.Epic: return "Épico";
                case Rarity.Legendary: return "Lendário";
                case Rarity.Relic: return "Relíquia";
                default: return "Comum";
            }
        }
    }
}
