namespace Ilhado
{
    public partial class WeaponController
    {
        bool SeatBlocks()
        {
            PlayerSeat seat = player != null ? player.seat : null;
            if (seat == null || !seat.isPosed) return false;
            if (!seat.canShoot) return true;
            if (FishingRod.Holds(heldItem)) return !VehicleBoat.Angler(player);
            if (isGunHeld) return holdsMagic || seat.isMounted && heldItem.weapon.weaponClass != WeaponClass.Pistol;
            return heldItem == null || !heldItem.isConsumable && heldItem.category != ItemCategory.Explosive;
        }
    }
}
