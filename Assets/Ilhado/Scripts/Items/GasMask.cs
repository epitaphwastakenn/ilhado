using UnityEngine;

namespace Ilhado
{
    public static class GasMask
    {
        public const float life = 180f;
        public const float warning = 30f;
        public const int full = 1800;
        public const int stages = 3;
        const float stepsPerSecond = 10f;

        public static bool Is(ItemDefinition item) => item != null && item.id == Deadzone.maskId;

        public static bool Is(ItemStack stack) => !stack.isEmpty && Is(stack.definition);

        public static float Left(ItemStack stack) => Mathf.Max(0f, (full - stack.data) / stepsPerSecond);

        public static float Left01(ItemStack stack) => Mathf.Clamp01(1f - stack.data / (float)full);

        public static ItemStack Used(ushort item, float left01) => new ItemStack(item, 1, Mathf.Clamp(Mathf.RoundToInt(full * (1f - left01)), 0, full - 1));

        public static int Steps(float seconds) => Mathf.FloorToInt(seconds * stepsPerSecond);

        public static float Seconds(int steps) => steps / stepsPerSecond;

        public static int Stage(float left) => left <= warning ? 3 : left <= 60f ? 2 : left <= 105f ? 1 : 0;

        public static float Worth(ItemDefinition item, ItemStack stack) => Is(item) ? Left01(stack) : 1f;

        public static string Clock(float seconds)
        {
            int whole = Mathf.CeilToInt(Mathf.Max(0f, seconds) - 0.05f);
            return whole / 60 + ":" + (whole % 60).ToString("00");
        }

        public static string Tag(ItemDefinition item, ItemStack stack) => Is(item) && stack.data > 0 ? " (" + Clock(Left(stack)) + ")" : string.Empty;

        public static Color Tone(float left01) => left01 > 0.5f ? Color.Lerp(UiTheme.accent, UiTheme.good, (left01 - 0.5f) * 2f) : Color.Lerp(UiTheme.bad, UiTheme.accent, left01 * 2f);

        public static bool TryWorn(PlayerAgent player, out ItemStack mask)
        {
            mask = ItemStack.empty;
            if (player == null || player.inventory == null || player.inventory.model == null || Game.items == null) return false;
            ItemStack worn = player.inventory.model.Equipped(EquipSlot.Mask);
            if (worn.isEmpty || worn.item != Game.items.IndexOf(Deadzone.maskId)) return false;
            mask = worn;
            return true;
        }

        public static bool TrySpare(PlayerAgent player, out ItemLocation location)
        {
            location = ItemLocation.none;
            if (player == null || player.inventory == null || player.inventory.model == null || Game.items == null) return false;
            return player.inventory.model.TryFind(Game.items.IndexOf(Deadzone.maskId), out location, out _);
        }
    }
}
