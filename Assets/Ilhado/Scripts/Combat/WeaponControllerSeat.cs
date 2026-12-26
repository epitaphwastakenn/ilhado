namespace Ilhado
{
    public partial class WeaponController
    {
        bool SeatBlocks()
        {
            PlayerSeat seat = player != null ? player.seat : null;
            if (seat == null || !seat.isPosed) return false;
            if (!seat.canShoot) return true;
            if (isGunHeld) return holdsMagic;
            return heldItem == null || !heldItem.isConsumable && heldItem.category != ItemCategory.Explosive;
        }
    }
}
