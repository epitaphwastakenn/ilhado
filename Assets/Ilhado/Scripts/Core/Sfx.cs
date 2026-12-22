using UnityEngine;

namespace Ilhado
{
    public enum SfxId
    {
        Shoot,
        DryFire,
        ReloadStart,
        ReloadEnd,
        Hit,
        Headshot,
        Kill,
        Ricochet,
        Explosion,
        EnemyAttack,
        PlayerHurt,
        PlayerDeath,
        Pickup,
        Eat,
        LevelUp,
        UiMove,
        UiConfirm,
        Jump,
        Land,
        Footstep,
        NightStart,
        DayStart,
        BossRoar,
        BossSlam,
        Victory,
        ShootPistol,
        ShootSmg,
        ShootRifle,
        ShootShotgun,
        ShootSniper,
        ShootLmg,
        ShootBow,
        BoltCycle,
        Swing,
        MeleeHit,
        ChopWood,
        MineRock,
        HammerHit,
        BuildPlace,
        BuildBreak,
        DoorOpen,
        DoorClose,
        DoorLocked,
        Throw,
        C4Beep,
        Coin,
        Drink,
        Bandage,
        UiOpen,
        UiClose,
        UiError,
        InventoryMove,
        Splash,
        BossWarning,
        BossDeath,
        ChestOpen,
        RelicPickup,
        Laser,
        Missile,
        IceCrack,
        Spit,
        Notify,
        Buy,
        Whoosh,
        EnemyGrowl,
        WolfHowl,
        Zap,
        Sting,
        Burrow,
        Thunder,
        StepWood,
        StepMetal,
        StepGravel,
        StepHard,
        StepWater,
        StepPaw,
        BladeSwing,
        BladeHit,
        PunchHit,
        GunPistolClose,
        GunPistolNear,
        GunPistolFar,
        GunRevolverClose,
        GunRevolverNear,
        GunRevolverFar,
        GunSmgClose,
        GunSmgNear,
        GunSmgFar,
        GunRifleClose,
        GunRifleNear,
        GunRifleFar,
        GunLeverClose,
        GunLeverNear,
        GunLeverFar,
        GunHuntingClose,
        GunHuntingNear,
        GunHuntingFar,
        GunFiftyClose,
        GunFiftyNear,
        GunFiftyFar,
        GunShotgunClose,
        GunShotgunNear,
        GunShotgunFar,
        GunLmgClose,
        GunLmgNear,
        GunLmgFar,
        GunTailSmall,
        GunTailMedium,
        GunTailLarge,
        GunTailFar,
        BulletCrack,
        BulletWhiz,
        ImpactDirt,
        ImpactWood,
        ImpactStone,
        ImpactMetal,
        ImpactFlesh,
        ImpactCreature,
        ShellBrass,
        ShellHull,
        ExplosionFar,
        Slide,
        BoneBreak,
        BoltOpen,
        BoltClose,
        ElectricArc,
        FireHit,
        PlasmaShot,
        PlasmaBlast,
        PlasmaHit,
        PlasmaHum,
        PlasmaVent,
        BombHiss,
        BatScreech,
        FrogCroak,
        WarHorn,
        GhostWail,
        BugChitter,
        JarBreak,
        FoxYelp,
        NightOmen,
        SplashBig,
        SwimStroke,
        DiveStroke,
        DiveIn,
        WaterExit,
        Bubbles,
        WaveBreak,
        SlideWind,
        TreeFall,
        RockBreak,
        BreakStone,
        BreakMetal,
        UpgradeMetal,
        StepHeavy,
        StepHop,
        KillFlesh,
        KillGoo,
        KillBug,
        KillTick,
        MagOut,
        MagIn,
        SlideRack,
        ShellInsert,
        CylinderOpen,
        CylinderClose,
        CoverOpen,
        CoverClose,
        BeltPull,
        RocketLoad,
        GunFoley,
        RailCharge,
        RailShot,
        FlamerStart,
        FlamerLoop,
        FlamerStop,
        MinigunSpinUp,
        MinigunSpinLoop,
        MinigunSpinDown,
        MinigunShot,
        MinigunFireLoop,
        RocketLaunch,
        RocketFly,
        BeamStart,
        BeamLoop,
        BeamStop,
        BeamHit,
        OrbitalAlarm,
        OrbitalCharge,
        OrbitalBeam,
        OrbitalImpact,
        EngineStart,
        EngineIdle,
        EngineDrive,
        EngineStop,
        TireSkid,
        CarHorn,
        CarDoor,
        CarCrash,
        FuelPour,
        WrenchFix,
        RotorStart,
        RotorLoop,
        RotorStop,
        RainLoop,
        RainRoof,
        StormWind,
        BlizzardLoop,
        SandstormLoop,
        ThunderNear,
        ThunderFar,
        GeigerTick,
        DeadzoneDrone,
        Siren,
        MaskOn,
        MaskOff,
        MaskBreath,
        ZombieIdle,
        ZombieAggro,
        ZombieAttack,
        ZombieHurt,
        ZombieDeath,
        MutantRoar,
        MutantStep,
        AltarStart,
        AltarWin,
        ModMerge,
        TorchLight,
        LampSwitch,
        FireCrackle,
        HornLoop
    }

    public static class Sfx
    {
        public static SfxId Footing(Vector3 feet)
        {
            if (Physics.Raycast(feet + Vector3.up * .32f, Vector3.down, out RaycastHit hit, .8f, Layers.groundMask, QueryTriggerInteraction.Ignore))
            {
                var piece = hit.collider.GetComponentInParent<StructurePiece>();
                if (piece != null) return piece.tier == BuildTier.Wood ? SfxId.StepWood :
                    piece.tier == BuildTier.Metal ? SfxId.StepMetal : SfxId.StepHard;
                if (Game.worldReady && hit.point.y > Game.terrain.GetHeight(feet.x, feet.z) + .14f)
                    return SfxId.StepHard;
            }
            if (!Game.worldReady) return SfxId.StepHard;
            if (feet.y < Game.terrain.seaLevel - .05f) return SfxId.StepWater;
            if (Game.terrain.TrySwatchAt(feet.x, feet.z, out Swatch ground))
            {
                switch (ground)
                {
                    case Swatch.GrassDark:
                    case Swatch.GrassMid:
                    case Swatch.GrassLight: return SfxId.Footstep;
                    case Swatch.Asphalt:
                    case Swatch.RockLight:
                    case Swatch.RockDark:
                    case Swatch.RockMid:
                    case Swatch.TundraRock:
                    case Swatch.IceDark: return SfxId.StepHard;
                }
            }
            return SfxId.StepGravel;
        }

        public static void Play(SfxId id, float volume = 1f, float pitch = 1f)
        {
            if (SfxPlayer.instance != null) SfxPlayer.instance.Play(id, volume, pitch);
        }

        public static void PlayAt(SfxId id, Vector3 position, float volume = 1f, float pitch = 1f)
        {
            if (SfxPlayer.instance != null) SfxPlayer.instance.PlayAt(id, position, volume, pitch, 0f);
        }

        public static void PlayAt(SfxId id, Vector3 position, float volume, float pitch, float range)
        {
            if (SfxPlayer.instance != null) SfxPlayer.instance.PlayAt(id, position, volume, pitch, range);
        }
    }
}
