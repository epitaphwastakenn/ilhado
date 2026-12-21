namespace Ilhado
{
    public static class PvpDamage
    {
        public const float multiplier = 0.5f;

        public static float Scale(DamageInfo info, PlayerAgent victim)
        {
            if (!info.fromPlayer || victim == null || victim.OwnerClientId == info.attackerClientId) return 1f;
            ItemDefinition item = Game.items != null ? Game.items.Get(info.weaponItem) : null;
            WeaponDefinition weapon = item != null ? item.weapon : null;
            return multiplier * (weapon != null ? weapon.pvpScale : 1f);
        }

        public static float BodyDamage(WeaponDefinition weapon) => weapon.damage * UnityEngine.Mathf.Max(1, weapon.pellets) * multiplier * weapon.pvpScale;
    }
}
