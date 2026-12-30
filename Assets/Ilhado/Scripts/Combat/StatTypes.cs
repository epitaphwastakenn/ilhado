using System;

namespace Ilhado
{
    public enum StatId : byte
    {
        DamagePercent,
        FireRatePercent,
        MagazinePercent,
        ReloadSpeedPercent,
        RecoilReductionPercent,
        SpreadReductionPercent,
        ProjectileSpeedPercent,
        HeadshotDamagePercent,
        StructureDamagePercent,
        ExtraPellets,
        Pierce,
        Ricochet,
        BouncyBullets,
        ExplosionRadius,
        ExplosionDamagePercent,
        MagneticStrength,
        MagneticRange,
        Boomerang,
        SeedBulletChance,
        RecoilRocket,
        GooSlowPercent,
        DoubleShotEvery,
        FreeAmmoChance,
        SplitShot,
        PoisonDps,
        FrostSlowPercent,
        ChainLightning,
        AutoFire,
        LifeOnHit,
        LifeOnKill,
        MaxHealth,
        HealthRegen,
        DamageReductionPercent,
        MoveSpeedPercent,
        JumpHeightPercent,
        ExtraJumps,
        Glide,
        HungerReductionPercent,
        ThirstReductionPercent,
        StaminaPercent,
        CoinLuckPercent,
        LootLuckPercent,
        XRayRange,
        ThornsPercent,
        NoFallDamage,
        GatherPercent,
        ElectricBullets,
        FireBullets,
        HollowGuard,
        GhostCannon,
        EchoShot,
        GeodeBurst,
        JellyFloat,
        BellToll,
        MagicDamagePercent,
        MagicEnergyPercent,
        MagicRegenPercent
    }

    [Serializable]
    public struct ModEffect
    {
        public StatId stat;
        public float value;

        public ModEffect(StatId stat, float value)
        {
            this.stat = stat;
            this.value = value;
        }
    }
}
