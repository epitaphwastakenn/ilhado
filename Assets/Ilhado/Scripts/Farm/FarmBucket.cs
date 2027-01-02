namespace Ilhado
{
    public static class FarmBucket
    {
        public const ushort full = 1;

        public static bool IsHeldFull(PlayerAgent player) => IsHeld(player) && player.inventory.heldStack.data == full;

        public static bool IsHeld(PlayerAgent player)
        {
            if (player == null || player.inventory == null) return false;
            ItemStack held = player.inventory.heldStack;
            return !held.isEmpty && held.definition != null && held.definition.id == CropBook.bucket;
        }

        public static bool ServerEmpty(PlayerAgent player) => ServerSet(player, full, 0);

        public static bool ServerFill(PlayerAgent player) => ServerSet(player, 0, full);

        static bool ServerSet(PlayerAgent player, ushort from, ushort to)
        {
            if (!IsHeld(player) || player.inventory.heldStack.data != from) return false;
            player.inventory.ServerSetHeldData(to);
            return true;
        }
    }
}
