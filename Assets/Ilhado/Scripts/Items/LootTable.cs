using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class LootEntry
    {
        public ItemDefinition item;
        public int min = 1;
        public int max = 1;
        public float weight = 1f;
    }

    [CreateAssetMenu(menuName = "Ilhado/Loot Table")]
    public class LootTable : ScriptableObject
    {
        public string id;
        public Vector2Int rolls = new Vector2Int(2, 4);
        public LootEntry[] entries = new LootEntry[0];
        [NonSerialized] public LootEntry[] sure;

        public void Roll(List<ItemStack> results, float luckPercent) => Roll(results, luckPercent, Game.items);

        public void Roll(List<ItemStack> results, float luckPercent, ItemDatabase database)
        {
            if (results == null || entries == null || entries.Length == 0 || database == null) return;
            for (int i = 0; sure != null && i < sure.Length; i++) results.Add(new ItemStack(database.IndexOf(sure[i].item), UnityEngine.Random.Range(sure[i].min, sure[i].max + 1), 0));
            float luck = Mathf.Max(0f, luckPercent) / 100f;
            float total = 0f;
            for (int i = 0; i < entries.Length; i++) total += Weight(entries[i], luck);
            if (total <= 0f) return;
            int minimum = Mathf.Max(0, rolls.x);
            int count = UnityEngine.Random.Range(minimum, Mathf.Max(minimum, rolls.y) + 1);
            if (luck > 0f)
            {
                count += Mathf.FloorToInt(luck);
                if (UnityEngine.Random.value < luck - Mathf.Floor(luck)) count++;
            }
            for (int r = 0; r < count; r++)
            {
                LootEntry entry = Pick(total, luck);
                if (entry == null || entry.item == null) continue;
                ushort index = database.IndexOf(entry.item);
                if (index == 0) continue;
                int low = Mathf.Max(1, entry.min);
                int amount = UnityEngine.Random.Range(low, Mathf.Max(low, entry.max) + 1);
                int data = 0;
                WeaponDefinition weapon = entry.item.weapon;
                if (weapon != null && weapon.isGun && weapon.magazineSize > 0) data = Mathf.Clamp(Mathf.RoundToInt(weapon.magazineSize * UnityEngine.Random.Range(0.15f, 0.7f)), 1, Mathf.Max(1, weapon.magazineSize));
                else if (FuelCan.Is(entry.item)) data = FuelCan.LootData(entry.item);
                int perStack = entry.item.maxStack > 1 ? amount : 1;
                int stacks = entry.item.maxStack > 1 ? 1 : amount;
                for (int s = 0; s < stacks; s++) results.Add(new ItemStack(index, perStack, data));
                if (weapon != null && weapon.isGun) AddAmmo(results, weapon, database);
            }
        }

        static void AddAmmo(List<ItemStack> results, WeaponDefinition weapon, ItemDatabase database)
        {
            ushort ammo = database.IndexOf(weapon.ammoItem);
            if (ammo == 0) return;
            int piles = UnityEngine.Random.value < 0.4f ? 2 : 1;
            int stack = Mathf.Max(1, weapon.ammoItem.maxStack);
            for (int i = 0; i < piles; i++) results.Add(new ItemStack(ammo, Mathf.Max(1, Mathf.RoundToInt(stack * UnityEngine.Random.Range(0.22f, 0.5f)))));
        }

        LootEntry Pick(float total, float luck)
        {
            float roll = UnityEngine.Random.value * total;
            for (int i = 0; i < entries.Length; i++)
            {
                float weight = Weight(entries[i], luck);
                if (weight <= 0f) continue;
                if (roll < weight) return entries[i];
                roll -= weight;
            }
            for (int i = entries.Length - 1; i >= 0; i--)
            {
                if (Weight(entries[i], luck) > 0f) return entries[i];
            }
            return null;
        }

        static float Weight(LootEntry entry, float luck)
        {
            if (entry == null || entry.weight <= 0f) return 0f;
            if (entry.item == null) return entry.weight / (1f + luck);
            return entry.weight * (1f + luck * (int)entry.item.rarity);
        }
    }
}
