using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class PlayerStats : MonoBehaviour
    {
        static readonly int statCount = Enum.GetValues(typeof(StatId)).Length;

        readonly float[] values = new float[statCount];
        readonly float[] pending = new float[statCount];
        readonly List<ModEffect> effects = new List<ModEffect>();

        bool steadyPending;
        PlayerVitals vitals;

        public event Action changed;

        public bool steadyMagnet { get; private set; }

        public float armor => Get(StatId.DamageReductionPercent);

        public float Get(StatId stat)
        {
            int index = (int)stat;
            float value = index < values.Length ? values[index] : 0f;
            if (vitals == null && !TryGetComponent(out vitals)) return value;
            return value + vitals.MealBonus(stat);
        }

        public int GetInt(StatId stat) => Mathf.RoundToInt(Get(stat));

        public float Multiplier(StatId stat) => Mathf.Max(0f, 1f + Get(stat) / 100f);

        public float Reduction(StatId stat, float minimum) => Mathf.Max(minimum, 1f - Get(stat) / 100f);

        public bool Has(StatId stat) => Get(stat) > 0.0001f;

        public void Recalculate(InventoryModel model)
        {
            Array.Clear(pending, 0, pending.Length);
            steadyPending = false;
            ItemStack[] equipment = model != null ? model.equipment : null;
            if (equipment != null)
            {
                for (int slot = 0; slot < equipment.Length; slot++) Accumulate(slot, equipment[slot]);
                ClothingSets.Accumulate(equipment, pending);
            }
            Commit();
        }

        public void Clear()
        {
            Array.Clear(pending, 0, pending.Length);
            steadyPending = false;
            Commit();
        }

        void Accumulate(int slot, ItemStack stack)
        {
            if (stack.isEmpty) return;
            ItemDefinition item = stack.definition;
            if (item == null) return;
            if (slot <= (int)EquipSlot.Pants)
            {
                if (!item.isClothing) return;
                pending[(int)StatId.DamageReductionPercent] += Mathf.Max(0f, item.armor);
                for (int i = 0; item.effects != null && i < item.effects.Length; i++) pending[(int)item.effects[i].stat] += item.effects[i].value;
                return;
            }
            if (slot < (int)EquipSlot.Mod1 || slot > (int)EquipSlot.Relic || !item.isUpgrade || item.effects == null) return;
            ItemLevels.Collect(item, ItemLevels.Level(item, stack), effects);
            for (int i = 0; i < effects.Count; i++)
            {
                int stat = (int)effects[i].stat;
                if (stat >= pending.Length) continue;
                if (item.category == ItemCategory.Relic && effects[i].stat == StatId.MagneticStrength && effects[i].value > 0f) steadyPending = true;
                if (effects[i].stat == StatId.DoubleShotEvery && pending[stat] > 0f) pending[stat] = Mathf.Min(pending[stat], effects[i].value);
                else pending[stat] += effects[i].value;
            }
        }

        void Commit()
        {
            bool different = steadyMagnet != steadyPending;
            steadyMagnet = steadyPending;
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
