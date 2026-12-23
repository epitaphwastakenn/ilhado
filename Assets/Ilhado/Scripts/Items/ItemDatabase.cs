using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [CreateAssetMenu(menuName = "Ilhado/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        public ItemDefinition[] items = new ItemDefinition[1];

        Dictionary<string, ushort> byId;
        Dictionary<ItemDefinition, ushort> byDefinition;

        public int count => items != null ? items.Length : 0;

        void OnEnable() => byId = null;

        public ItemDefinition Get(int index)
        {
            if (items == null || index <= 0 || index >= items.Length) return null;
            return items[index];
        }

        public ItemDefinition Find(string id)
        {
            return Get(IndexOf(id));
        }

        public ushort IndexOf(string id)
        {
            if (string.IsNullOrEmpty(id)) return 0;
            EnsureMaps();
            return byId.TryGetValue(id, out ushort index) ? index : (ushort)0;
        }

        public ushort IndexOf(ItemDefinition definition)
        {
            if (definition == null) return 0;
            EnsureMaps();
            return byDefinition.TryGetValue(definition, out ushort index) ? index : (ushort)0;
        }

        public ItemStack Create(string id, int amount = 1, int data = 0, uint extra = 0)
        {
            ushort index = IndexOf(id);
            return index == 0 ? ItemStack.empty : new ItemStack(index, amount, data, extra);
        }

        public void Rebuild() => byId = null;

        void EnsureMaps()
        {
            if (byId != null) return;
            byId = new Dictionary<string, ushort>();
            byDefinition = new Dictionary<ItemDefinition, ushort>();
            if (items == null) return;
            for (int i = 1; i < items.Length; i++)
            {
                ItemDefinition definition = items[i];
                if (definition == null) continue;
                if (!string.IsNullOrEmpty(definition.id) && !byId.ContainsKey(definition.id)) byId.Add(definition.id, (ushort)i);
                if (!byDefinition.ContainsKey(definition)) byDefinition.Add(definition, (ushort)i);
            }
        }
    }
}
