using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class InventoryRules
    {
        public const int firstBindableKey = 3;
        public const int lastBindableKey = 9;

        public static readonly InventoryPage[] pageOrder = { InventoryPage.Hands, InventoryPage.Shirt, InventoryPage.Pants, InventoryPage.Vest, InventoryPage.Backpack };
        public static readonly EquipSlot[] clothingSlots = { EquipSlot.Hat, EquipSlot.Glasses, EquipSlot.Mask, EquipSlot.Shirt, EquipSlot.Vest, EquipSlot.Backpack, EquipSlot.Pants };
        public static readonly EquipSlot[] modSlots = { EquipSlot.Mod1, EquipSlot.Mod2, EquipSlot.Mod3 };

        public static bool IsPrimaryClass(WeaponClass weaponClass)
        {
            return weaponClass == WeaponClass.Rifle || weaponClass == WeaponClass.Shotgun || weaponClass == WeaponClass.Sniper || weaponClass == WeaponClass.Lmg || weaponClass == WeaponClass.Bow || weaponClass == WeaponClass.Cannon || weaponClass == WeaponClass.Magic;
        }

        public static bool IsSecondaryClass(WeaponClass weaponClass)
        {
            return weaponClass == WeaponClass.Pistol || weaponClass == WeaponClass.Smg || weaponClass == WeaponClass.Melee || weaponClass == WeaponClass.Tool;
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
            return IsSecondaryClass(definition.weapon.weaponClass);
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

        public static bool CanEquip(ItemDefinition definition, EquipSlot slot)
        {
            if (definition == null) return false;
            switch (slot)
            {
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
                    return definition.isClothing && ItemRules.SlotFor(definition.clothingSlot) == slot;
            }
        }

        public static bool IsEquippable(ItemDefinition definition)
        {
            if (definition == null) return false;
            return definition.isClothing || definition.isUpgrade || IsEquippableWeapon(definition);
        }

        public static bool IsGun(ItemDefinition definition) => definition != null && definition.weapon != null && definition.weapon.isGun;

        public static bool IsClothingSlot(EquipSlot slot) => slot <= EquipSlot.Pants;

        public static int MaxStack(ItemStack stack)
        {
            ItemDefinition definition = stack.definition;
            return definition != null ? Mathf.Max(1, definition.maxStack) : 1;
        }

        public static bool CanMerge(ItemStack target, ItemStack incoming)
        {
            if (target.isEmpty || incoming.isEmpty || target.item != incoming.item || target.data != incoming.data || target.extra != incoming.extra) return false;
            int max = MaxStack(target);
            return max > 1 && target.amount < max;
        }

        public static bool CanCombine(ItemStack target, ItemStack incoming) => CanMerge(target, incoming) || ItemLevels.CanFuse(target, incoming);

        public static Vector2Int Footprint(ItemStack stack, bool rotated)
        {
            ItemDefinition definition = stack.definition;
            if (definition == null) return Vector2Int.one;
            Vector2Int size = definition.Size(rotated);
            return new Vector2Int(Mathf.Max(1, size.x), Mathf.Max(1, size.y));
        }

        public static bool IsBindableKey(int key) => key >= firstBindableKey && key <= lastBindableKey;
    }
}
