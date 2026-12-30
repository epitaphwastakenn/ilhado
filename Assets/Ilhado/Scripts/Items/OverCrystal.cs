using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class OverCrystal
    {
        public const string itemId = "cristal_sobrecarga";
        public const string deadId = "cristal_apagado";
        public const string shardId = "estilhaco_geodo";
        public const int spent = 31;
        public const int fullRepair = 8;
        public const float damageGain = 1.12f;
        public const float riseGain = 1.55f;
        public const float swayGain = 1.3f;
        public const float reachGain = 1.6f;
        const int muzzleShift = (int)AttachSlot.Muzzle * 8;
        const int wearShift = muzzleShift + 3;
        const uint wearMask = (uint)spent << wearShift;
        const float mostShots = 240f;
        const float leastShots = 60f;
        const float softHit = 30f;
        const float leastWorth = 0.25f;

        public static readonly Color glow = new Color(1f, 0.6f, 0.88f, 1f);
        static readonly Color low = new Color(1f, 0.3f, 0.42f, 1f);
        static readonly Color dead = new Color(0.55f, 0.56f, 0.6f, 1f);

        public static bool Is(ItemDefinition item) => item != null && item.id == itemId;

        public static bool IsMounted(uint extra) => Attachments.Code(extra, AttachSlot.Muzzle) == Attachments.overcharge;

        public static bool IsLit(uint extra) => IsMounted(extra) && WearOf(extra) < spent;

        public static int WearOf(uint extra) => (int)(extra >> wearShift) & spent;

        public static int WearOf(ItemStack loose) => Mathf.Min(loose.data, spent);

        public static uint WithWear(uint extra, int wear) => extra & ~wearMask | (uint)Mathf.Clamp(wear, 0, spent) << wearShift;

        public static uint Shape(uint extra) => extra & ~wearMask;

        public static uint Canonical(uint extra) => IsMounted(extra) && WearOf(extra) >= spent ? extra | wearMask : Shape(extra);

        public static bool SameShape(uint a, uint b) => Shape(a) == Shape(b);

        public static float Left01(int wear) => 1f - Mathf.Clamp(wear, 0, spent) / (float)spent;

        public static float Left01(uint extra) => Left01(WearOf(extra));

        public static int Percent(int wear) => wear >= spent ? 0 : Mathf.Max(1, Mathf.RoundToInt(Left01(wear) * 100f));

        public static float Worth(int wear) => Mathf.Lerp(leastWorth, 1f, Left01(wear));

        public static float Worth(ItemDefinition item, ItemStack stack) => Is(item) && !stack.isEmpty ? Worth(WearOf(stack)) : 1f;

        public static float ShotsOf(WeaponDefinition weapon)
        {
            WeaponDefinition plain = weapon.original;
            return Mathf.Clamp(mostShots * softHit / Mathf.Max(1f, plain.damage * Mathf.Max(1, plain.pellets)), leastShots, mostShots);
        }

        public static float WearPerShot(WeaponDefinition weapon) => spent / ShotsOf(weapon);

        public static uint Spend(uint extra, WeaponDefinition weapon, ref float pending)
        {
            if (!IsLit(extra)) return extra;
            pending += WearPerShot(weapon);
            int steps = Mathf.FloorToInt(pending + 0.0001f);
            if (steps <= 0) return extra;
            pending = Mathf.Max(0f, pending - steps);
            return WithWear(extra, WearOf(extra) + steps);
        }

        public static int ShardsFor(int wear) => Mathf.CeilToInt(wear * fullRepair / (float)spent);

        public static int Mended(int wear, int shards) => shards >= ShardsFor(wear) ? 0 : Mathf.Max(0, wear - Mathf.CeilToInt(shards * spent / (float)fullRepair));

        public static Color Tone(int wear) => wear >= spent ? dead : Color.Lerp(low, glow, Mathf.InverseLerp(0.08f, 0.4f, Left01(wear)));

        public static bool TryBest(InventoryModel model, ushort item, out ItemLocation at, out ItemStack best)
        {
            at = ItemLocation.none;
            best = ItemStack.empty;
            if (model == null || item == 0) return false;
            for (int p = 0; p < InventoryModel.pageCount; p++)
            {
                List<GridItem> items = model.Page((InventoryPage)p).items;
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].stack.item != item || !best.isEmpty && items[i].stack.data >= best.data) continue;
                    best = items[i].stack;
                    at = ItemLocation.AtPage((InventoryPage)p, items[i].x, items[i].y, items[i].rotated);
                }
            }
            return !best.isEmpty;
        }
    }
}
