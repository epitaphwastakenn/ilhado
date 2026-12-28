using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class ShopEntry
    {
        public ItemDefinition item;
        public int amount = 1;
        public int price = 10;
        public float resaleCap;

        public float unitPrice => amount > 0 ? price / (float)amount : price;

        public float ResaleUnit(float ratio)
        {
            float unit = unitPrice * Mathf.Clamp01(ratio);
            return resaleCap > 0f ? Mathf.Min(unit, resaleCap) : unit;
        }
    }

    [CreateAssetMenu(menuName = "Ilhado/Shop")]
    public class ShopCatalog : ScriptableObject
    {
        public string id;
        public string traderName = "Mercador";
        [TextArea] public string greeting;
        public ShopEntry[] entries = new ShopEntry[0];
        public ShopEntry[] wanted = new ShopEntry[0];
        public CharacterProfile traderProfile = CharacterProfile.Default();
        public ItemDefinition[] traderOutfit = new ItemDefinition[0];
        public ItemDefinition traderHeldItem;

        public int count => entries != null ? entries.Length : 0;

        public ShopEntry Get(int index)
        {
            if (entries == null || index < 0 || index >= entries.Length) return null;
            ShopEntry entry = entries[index];
            return entry != null && entry.item != null && entry.amount > 0 && entry.price >= 0 ? entry : null;
        }

        public int IndexOf(ItemDefinition item)
        {
            if (item == null || entries == null) return -1;
            for (int i = 0; i < entries.Length; i++)
            {
                ShopEntry entry = Get(i);
                if (entry != null && entry.item == item) return i;
            }
            return -1;
        }

        public bool Sells(ItemDefinition item) => IndexOf(item) >= 0;

        public bool Buys(ItemDefinition item) => Offer(item) != null;

        ShopEntry Offer(ItemDefinition item)
        {
            ShopEntry sold = Get(IndexOf(item));
            if (sold != null || item == null || wanted == null) return sold;
            for (int i = 0; i < wanted.Length; i++)
            {
                if (wanted[i] != null && wanted[i].item == item) return wanted[i];
            }
            return null;
        }

        public int BuyPrice(int index, int quantity)
        {
            ShopEntry entry = Get(index);
            if (entry == null || quantity <= 0) return 0;
            long total = (long)entry.price * quantity;
            return total > int.MaxValue ? int.MaxValue : (int)total;
        }

        public int SellValue(ItemDefinition item, int amount, float ratio)
        {
            if (amount <= 0) return 0;
            ShopEntry entry = Offer(item);
            if (entry == null) return 0;
            float value = entry.ResaleUnit(ratio) * amount;
            return value >= int.MaxValue ? int.MaxValue : Mathf.Max(0, Mathf.FloorToInt(value));
        }
    }
}
