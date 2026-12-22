namespace Ilhado
{
    public partial class WeaponController
    {
        bool SeatBlocks()
        {
            PlayerSeat seat = player != null ? player.seat : null;
            if (seat == null || !seat.isSeated) return false;
            if (!seat.canShoot) return true;
            if (isGunHeld) return false;
            return heldItem == null || !heldItem.isConsumable && heldItem.category != ItemCategory.Explosive;
        }
    }
}
