using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class ItemLevels
    {
        public const int highest = 5;
        const float growth = 1f / 3f;
        const float spareDamage = 5f;

        public static bool HasLevels(ItemDefinition item) => item != null && item.category == ItemCategory.Mod && item.effects != null && item.effects.Length > 0;

        public static int Level(ItemStack stack) => Level(stack.definition, stack);

        public static int Level(ItemDefinition item, ItemStack stack) => HasLevels(item) ? Mathf.Clamp(stack.data + 1, 1, MaxLevel(item)) : 1;

        public static int MaxLevel(ItemDefinition item)
        {
            if (!HasLevels(item)) return 1;
            int level = 1;
            while (level < highest && Improves(item, level)) level++;
            return level;
        }

        public static bool SameMod(ItemDefinition item, ItemStack target, ItemStack incoming) => !target.isEmpty && !incoming.isEmpty && target.item == incoming.item && HasLevels(item);

        public static bool CanFuse(ItemStack target, ItemStack incoming) => CanFuse(target.definition, target, incoming);

        public static bool CanFuse(ItemDefinition item, ItemStack target, ItemStack incoming)
        {
            if (!SameMod(item, target, incoming) || target.amount != 1) return false;
            int level = Level(item, target);
            return level == Level(item, incoming) && level < MaxLevel(item);
        }

        public static string Refusal(ItemDefinition item, ItemStack target, ItemStack incoming)
        {
            return Level(item, target) == Level(item, incoming) ? item.displayName + " já está no nível máximo." : "Só dá para juntar melhorias do mesmo nível.";
        }

        public static ItemStack Fused(ItemStack target) => new ItemStack(target.item, 1, Level(target.definition, target));

        public static int Copies(ItemDefinition item, ItemStack stack) => 1 << (Level(item, stack) - 1);

        public static float Value(ModEffect effect, int level)
        {
            int steps = Mathf.Max(0, level - 1);
            if (steps == 0) return effect.value;
            switch (effect.stat)
            {
                case StatId.NoFallDamage:
                case StatId.Boomerang:
                case StatId.AutoFire:
                case StatId.Glide:
                case StatId.JellyFloat:
                case StatId.ElectricBullets:
                    return effect.value;
                case StatId.ExtraPellets:
                case StatId.Pierce:
                case StatId.Ricochet:
                case StatId.BouncyBullets:
                case StatId.ChainLightning:
                case StatId.SplitShot:
                    return effect.value + steps;
                case StatId.ExtraJumps:
                    return Mathf.Max(effect.value, Mathf.Min(3f, effect.value + steps));
                case StatId.DoubleShotEvery:
                    return Mathf.Max(Mathf.Min(2f, effect.value), effect.value - steps);
                default:
                    float scaled = effect.value * (1f + steps * growth);
                    scaled = Mathf.Abs(scaled) >= 10f ? Mathf.Round(scaled) : Mathf.Round(scaled * 10f) / 10f;
                    return Mathf.Max(effect.value, Mathf.Min(Ceiling(effect.stat), scaled));
            }
        }

        public static void Collect(ItemDefinition item, int level, List<ModEffect> results)
        {
            results.Clear();
            if (item == null || item.effects == null) return;
            bool spare = level > 1;
            for (int i = 0; i < item.effects.Length; i++)
            {
                ModEffect effect = item.effects[i];
                results.Add(new ModEffect(effect.stat, Value(effect, level)));
                if (!HasSpare(effect.stat)) spare = false;
            }
            int steps = spare ? SpareSteps(item, level) : 0;
            if (steps > 0) results.Add(new ModEffect(StatId.DamagePercent, spareDamage * steps));
        }

        static int SpareSteps(ItemDefinition item, int level)
        {
            int steps = level - 1;
            for (int i = 0; i < item.effects.Length; i++)
            {
                if (item.effects[i].stat == StatId.DoubleShotEvery) steps -= Mathf.RoundToInt(item.effects[i].value - Value(item.effects[i], level));
            }
            return Mathf.Max(0, steps);
        }

        static bool HasSpare(StatId stat) => stat == StatId.Boomerang || stat == StatId.ElectricBullets || stat == StatId.DoubleShotEvery;

        static bool Improves(ItemDefinition item, int level)
        {
            for (int i = 0; i < item.effects.Length; i++)
            {
                ModEffect effect = item.effects[i];
                if (HasSpare(effect.stat) || !Mathf.Approximately(Value(effect, level), Value(effect, level + 1))) return true;
            }
            return false;
        }

        static float Ceiling(StatId stat)
        {
            switch (stat)
            {
                case StatId.GooSlowPercent:
                case StatId.FrostSlowPercent: return 90f;
                case StatId.HungerReductionPercent:
                case StatId.ThirstReductionPercent: return 80f;
                case StatId.RecoilReductionPercent:
                case StatId.SpreadReductionPercent: return 75f;
                case StatId.FreeAmmoChance:
                case StatId.SeedBulletChance: return 100f;
                case StatId.FireBullets: return 50f;
                default: return float.MaxValue;
            }
        }
    }
}
