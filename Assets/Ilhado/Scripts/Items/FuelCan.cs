using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class FuelCanShape
    {
        public Vector3 spout;
        public Vector3 windowTop;
        public Vector3 windowSize;
        public Vector3 grip;
        public Swatch fluid;
        public float bodyScale;
        public bool twoHands;
        public bool facing;
    }

    public static class FuelCan
    {
        public const string smallId = "galao_gasolina";
        public const string largeId = "galao_industrial";
        public const float smallLiters = 30f;
        public const float largeLiters = 120f;
        public const int levels = 24;
        const float unitsPerLiter = 10f;
        const float emptyWorth = 0.45f;

        static readonly FuelCanShape smallShape = new FuelCanShape { spout = new Vector3(-0.163f, 0.468f, 0f), windowTop = new Vector3(-0.12f, 0.345f, 0.1062f), windowSize = new Vector3(0.0265f, 0.27f, 0.0022f), grip = new Vector3(0.034f, 0.485f, 0f), fluid = Swatch.ScorpionAmber, bodyScale = 0.92f };
        static readonly FuelCanShape largeShape = new FuelCanShape { spout = new Vector3(-0.142f, 0.825f, -0.012f), windowTop = new Vector3(-0.118f, 0.69f, 0.1902f), windowSize = new Vector3(0.0345f, 0.59f, 0.0022f), grip = new Vector3(0.33f, 0.46f, 0f), fluid = Swatch.HullRed, bodyScale = 0.82f, twoHands = true, facing = true };

        public static bool Is(string id) => id == smallId || id == largeId;

        public static bool Is(ItemDefinition item) => item != null && Is(item.id);

        public static bool Is(ItemStack stack) => !stack.isEmpty && Is(stack.definition);

        public static FuelCanShape ShapeOf(ItemDefinition item) => item != null && item.id == largeId ? largeShape : smallShape;

        public static float Capacity(ItemDefinition item) => !Is(item) ? 0f : item.id == largeId ? largeLiters : smallLiters;

        public static float PourRate(ItemDefinition item) => item != null && item.id == largeId ? 30f : 10f;

        public static float FillRate(ItemDefinition item) => item != null && item.id == largeId ? 20f : 7.5f;

        public static float Left(ItemDefinition item, ItemStack stack) => Mathf.Max(0f, Capacity(item) - stack.data / unitsPerLiter);

        public static float Left(ItemStack stack) => stack.isEmpty ? 0f : Left(stack.definition, stack);

        public static float Room(ItemDefinition item, ItemStack stack) => Mathf.Min(Capacity(item), stack.data / unitsPerLiter);

        public static float Left01(ItemDefinition item, ItemStack stack)
        {
            float capacity = Capacity(item);
            return capacity > 0f ? Mathf.Clamp01(Left(item, stack) / capacity) : 0f;
        }

        public static ushort Used(ItemDefinition item, float left)
        {
            float capacity = Capacity(item);
            return (ushort)Mathf.Clamp(Mathf.RoundToInt((capacity - Mathf.Clamp(left, 0f, capacity)) * unitsPerLiter), 0, Mathf.RoundToInt(capacity * unitsPerLiter));
        }

        public static int Level(ItemStack stack)
        {
            ItemDefinition item = stack.isEmpty ? null : stack.definition;
            if (!Is(item)) return 0;
            float left = Left01(item, stack);
            return left <= 0f ? 0 : Mathf.Clamp(Mathf.CeilToInt(left * levels), 1, levels);
        }

        public static float Worth(ItemDefinition item, ItemStack stack) => Is(item) ? Mathf.Lerp(emptyWorth, 1f, Left01(item, stack)) : 1f;

        public static string Amount(ItemDefinition item, ItemStack stack) => Whole(Left(item, stack)) + " de " + Mathf.RoundToInt(Capacity(item)) + " L";

        public static int Whole(float liters) => liters <= 0f ? 0 : Mathf.Max(1, Mathf.FloorToInt(liters + 0.05f));

        public static string Tag(ItemDefinition item, ItemStack stack) => !Is(item) ? string.Empty : Left(item, stack) <= 0f ? " (vazio)" : " (" + Amount(item, stack) + ")";

        public static Color Tone(float left01) => left01 > 0.5f ? Color.Lerp(UiTheme.accent, UiTheme.good, (left01 - 0.5f) * 2f) : Color.Lerp(UiTheme.bad, UiTheme.accent, left01 * 2f);

        public static int LootData(ItemDefinition item) => Is(item) ? Used(item, Mathf.Round(Capacity(item) * Random.Range(0.4f, 1f))) : 0;

        public static bool TryBest(InventoryModel model, bool forPouring, out ItemLocation location, out ItemStack stack)
        {
            location = ItemLocation.none;
            stack = ItemStack.empty;
            if (model == null || Game.items == null) return false;
            float best = 0f;
            Seek(model, Game.items.IndexOf(smallId), forPouring, ref best, ref location, ref stack);
            Seek(model, Game.items.IndexOf(largeId), forPouring, ref best, ref location, ref stack);
            return !location.isNone;
        }

        public static bool TryBest(InventoryModel model, ushort item, bool forPouring, out ItemLocation location, out ItemStack stack)
        {
            location = ItemLocation.none;
            stack = ItemStack.empty;
            float best = 0f;
            if (model != null) Seek(model, item, forPouring, ref best, ref location, ref stack);
            return !location.isNone;
        }

        public static bool RunsDry(InventoryModel model, ItemStack stack)
        {
            ItemDefinition item = stack.isEmpty ? null : stack.definition;
            return Is(item) && Left(item, stack) <= 0f && TryBest(model, stack.item, true, out _, out _);
        }

        static void Seek(InventoryModel model, ushort item, bool forPouring, ref float best, ref ItemLocation location, ref ItemStack stack)
        {
            ItemDefinition definition = item != 0 && Game.items != null ? Game.items.Get(item) : null;
            if (!Is(definition)) return;
            for (int p = 0; p < InventoryModel.pageCount; p++)
            {
                List<GridItem> items = model.pages[p].items;
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].stack.item != item) continue;
                    float amount = forPouring ? Left(definition, items[i].stack) : Room(definition, items[i].stack);
                    if (amount <= best) continue;
                    best = amount;
                    location = ItemLocation.AtPage((InventoryPage)p, items[i].x, items[i].y, items[i].rotated);
                    stack = items[i].stack;
                }
            }
        }

        public static bool ServerSpend(InventoryModel model, ushort item, int amount, bool fullestFirst, out float liters)
        {
            liters = 0f;
            if (model.CountInPages(item) < amount) return false;
            ItemDefinition definition = Game.items.Get(item);
            for (int n = 0; n < amount; n++)
            {
                bool found = TryBest(model, item, fullestFirst, out ItemLocation location, out ItemStack stack);
                if (!found && !model.TryFind(item, out location, out stack)) return false;
                if (!model.Take(location, 1, out ItemStack taken)) return false;
                liters += Left(definition, taken);
            }
            return true;
        }

        public static float ServerStore(PlayerInventory inventory, float liters)
        {
            float rest = liters;
            int guard = 64;
            while (rest > 0.05f && guard-- > 0 && TryBest(inventory.model, false, out ItemLocation location, out ItemStack stack))
            {
                ItemDefinition item = stack.definition;
                float poured = Mathf.Min(rest, Room(item, stack));
                inventory.ServerSetFuel(location, item, Left(item, stack) + poured);
                rest -= poured;
            }
            return liters - Mathf.Max(0f, rest);
        }
    }
}
