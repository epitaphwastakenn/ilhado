using System;
using UnityEngine;

namespace Ilhado
{
    public class PlayerStats : MonoBehaviour
    {
        static readonly int statCount = Enum.GetValues(typeof(StatId)).Length;

        readonly float[] values = new float[statCount];
        readonly float[] pending = new float[statCount];

        public event Action changed;

        public float armor => Get(StatId.DamageReductionPercent);

        public float Get(StatId stat)
        {
            int index = (int)stat;
            return index < values.Length ? values[index] : 0f;
        }

        public int GetInt(StatId stat) => Mathf.RoundToInt(Get(stat));

        public float Multiplier(StatId stat) => Mathf.Max(0f, 1f + Get(stat) / 100f);

        public float Reduction(StatId stat, float minimum) => Mathf.Max(minimum, 1f - Get(stat) / 100f);

        public bool Has(StatId stat) => Get(stat) > 0.0001f;

        public void Recalculate(InventoryModel model)
        {
            Array.Clear(pending, 0, pending.Length);
            ItemStack[] equipment = model != null ? model.equipment : null;
            if (equipment != null)
            {
                for (int slot = 0; slot < equipment.Length; slot++) Accumulate(slot, equipment[slot]);
            }
            Commit();
        }

        public void Clear()
        {
            Array.Clear(pending, 0, pending.Length);
            Commit();
        }

        void Accumulate(int slot, ItemStack stack)
        {
            if (stack.isEmpty) return;
            ItemDefinition item = stack.definition;
            if (item == null) return;
            if (slot <= (int)EquipSlot.Pants)
            {
                if (item.isClothing) pending[(int)StatId.DamageReductionPercent] += Mathf.Max(0f, item.armor);
                return;
            }
            if (slot < (int)EquipSlot.Mod1 || slot > (int)EquipSlot.Relic || !item.isUpgrade || item.effects == null) return;
            for (int i = 0; i < item.effects.Length; i++)
            {
                int stat = (int)item.effects[i].stat;
                if (stat < pending.Length) pending[stat] += item.effects[i].value;
            }
        }

        void Commit()
        {
            bool different = false;
            for (int i = 0; i < values.Length; i++)
            {
                if (Mathf.Approximately(values[i], pending[i])) continue;
                values[i] = pending[i];
                different = true;
            }
            if (different) changed?.Invoke();
        }
    }
}
