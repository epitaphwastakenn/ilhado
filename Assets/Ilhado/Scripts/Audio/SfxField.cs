using UnityEngine;

namespace Ilhado
{
    public static class SfxField
    {
        public static SfxSettings SettingsOf(SfxId id)
        {
            switch (id)
            {
                case SfxId.TreeFall: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 60f };
                case SfxId.RockBreak: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 40f };
                case SfxId.BreakStone:
                case SfxId.BreakMetal: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 55f };
                case SfxId.UpgradeMetal: return new SfxSettings { volume = 0.7f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 2, priority = 3, maxDistance = 35f };
                case SfxId.StepHeavy: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.05f, maxVoices = 4, priority = 3, maxDistance = 32f };
                case SfxId.StepHop: return new SfxSettings { volume = 0.5f, pitchVariance = 0.07f, minInterval = 0.05f, maxVoices = 4, priority = 2, maxDistance = 18f };
                case SfxId.KillFlesh:
                case SfxId.KillGoo:
                case SfxId.KillBug: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.04f, maxVoices = 4, priority = 3, maxDistance = 32f };
                case SfxId.KillTick: return new SfxSettings { volume = 0.4f, pitchVariance = 0.02f, minInterval = 0.05f, maxVoices = 3, priority = 5 };
                case SfxId.MagOut:
                case SfxId.MagIn:
                case SfxId.SlideRack:
                case SfxId.ShellInsert:
                case SfxId.CylinderOpen:
                case SfxId.CylinderClose:
                case SfxId.CoverOpen:
                case SfxId.CoverClose:
                case SfxId.BeltPull:
                case SfxId.RocketLoad: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.05f, maxVoices = 3, priority = 3, maxDistance = 14f };
                case SfxId.GunFoley: return new SfxSettings { volume = 0.4f, pitchVariance = 0.06f, minInterval = 0.05f, maxVoices = 2, priority = 2, maxDistance = 8f };
                case SfxId.RailCharge: return new SfxSettings { volume = 0.6f, minInterval = 0.1f, maxVoices = 2, priority = 5, maxDistance = 60f };
                case SfxId.RailShot: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, minInterval = 0.05f, maxVoices = 3, priority = 6, maxDistance = 450f };
                case SfxId.FlamerStart:
                case SfxId.FlamerStop: return new SfxSettings { volume = 0.65f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 45f };
                case SfxId.FlamerLoop: return new SfxSettings { volume = 0.6f, priority = 5, maxDistance = 60f };
                case SfxId.MinigunSpinUp:
                case SfxId.MinigunSpinDown:
                case SfxId.MinigunSpinLoop: return new SfxSettings { volume = 0.55f, minInterval = 0.05f, maxVoices = 2, priority = 5, maxDistance = 45f };
                case SfxId.MinigunShot: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, maxVoices = 4, priority = 5, maxDistance = 500f };
                case SfxId.MinigunFireLoop: return new SfxSettings { volume = 0.75f, priority = 6, maxDistance = 500f };
                case SfxId.RocketLaunch: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.03f, maxVoices = 4, priority = 6, maxDistance = 260f };
                case SfxId.GunSuppressedClose:
                case SfxId.GunSuppressedNear: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, maxVoices = 4, priority = 5, maxDistance = 75f };
                case SfxId.LauncherShot: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 6, maxDistance = 160f };
                case SfxId.LauncherLoad:
                case SfxId.AttachOn:
                case SfxId.AttachOff: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.05f, maxVoices = 2, priority = 3, maxDistance = 14f };
                case SfxId.RocketFly: return new SfxSettings { volume = 0.5f, priority = 5, maxDistance = 90f };
                case SfxId.BeamStart:
                case SfxId.BeamStop: return new SfxSettings { volume = 0.7f, minInterval = 0.05f, maxVoices = 2, priority = 5, maxDistance = 80f };
                case SfxId.BeamLoop: return new SfxSettings { volume = 0.58f, priority = 6, maxDistance = 110f };
                case SfxId.BeamHit: return new SfxSettings { volume = 0.55f, priority = 4, maxDistance = 45f };
                case SfxId.OrbitalAlarm: return new SfxSettings { volume = 0.7f, minInterval = 0.3f, maxVoices = 2, priority = 6, maxDistance = 220f };
                case SfxId.OrbitalCharge: return new SfxSettings { volume = 0.9f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 900f };
                case SfxId.OrbitalBeam: return new SfxSettings { volume = 1f, priority = 7, maxDistance = 1200f };
                case SfxId.OrbitalImpact: return new SfxSettings { volume = 1f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 2000f };
                case SfxId.EngineStart:
                case SfxId.EngineStop: return new SfxSettings { volume = 0.7f, minInterval = 0.2f, maxVoices = 3, priority = 4, maxDistance = 45f };
                case SfxId.EngineIdle: return new SfxSettings { volume = 0.36f, priority = 4, maxDistance = 45f };
                case SfxId.EngineDrive: return new SfxSettings { volume = 0.45f, priority = 5, maxDistance = 130f };
                case SfxId.TireSkid: return new SfxSettings { volume = 0.4f, priority = 4, maxDistance = 70f };
                case SfxId.CarHorn: return new SfxSettings { volume = 0.8f, minInterval = 0.2f, maxVoices = 2, priority = 5, maxDistance = 160f };
                case SfxId.CarDoor: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.CarCrash: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.15f, maxVoices = 3, priority = 5, maxDistance = 100f };
                case SfxId.FuelPour:
                case SfxId.WrenchFix: return new SfxSettings { volume = 0.55f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 2, priority = 3, maxDistance = 20f };
                case SfxId.RotorStart:
                case SfxId.RotorStop: return new SfxSettings { volume = 0.7f, minInterval = 0.5f, maxVoices = 2, priority = 5, maxDistance = 200f };
                case SfxId.RotorLoop: return new SfxSettings { volume = 0.6f, priority = 6, maxDistance = 420f };
                case SfxId.RainLoop:
                case SfxId.RainRoof:
                case SfxId.StormWind:
                case SfxId.BlizzardLoop:
                case SfxId.SandstormLoop: return new SfxSettings { volume = 0.6f, priority = 7, spatialBlend = 0f };
                case SfxId.ThunderNear: return new SfxSettings { volume = 1f, pitchVariance = 0.05f, minInterval = 0.4f, maxVoices = 3, priority = 6, maxDistance = 900f };
                case SfxId.ThunderFar: return new SfxSettings { volume = 0.8f, pitchVariance = 0.08f, minInterval = 0.4f, maxVoices = 3, priority = 5, maxDistance = 3500f };
                case SfxId.GeigerTick: return new SfxSettings { volume = 0.35f, pitchVariance = 0.05f, maxVoices = 6, priority = 4, maxDistance = 8f };
                case SfxId.DeadzoneDrone: return new SfxSettings { volume = 0.45f, priority = 6, maxDistance = 160f };
                case SfxId.WellSkyWind: return new SfxSettings { volume = 0.6f, priority = 6, maxDistance = 14f };
                case SfxId.WellDeep:
                case SfxId.BlackWaterHall:
                case SfxId.PumpHall: return new SfxSettings { volume = 0.6f, priority = 5, maxDistance = 30f };
                case SfxId.DerrickGroan: return new SfxSettings { volume = 0.6f, priority = 5, maxDistance = 45f };
                case SfxId.AuroraReactor:
                case SfxId.RoofWind:
                case SfxId.PoolEcho:
                case SfxId.TowerWind:
                case SfxId.OldPump:
                case SfxId.ContourModel:
                case SfxId.SteelCreak: return new SfxSettings { volume = 0.7f, priority = 4, maxDistance = 40f };
                case SfxId.GatewayRoom:
                case SfxId.AlienGrowth:
                case SfxId.ServerRoom:
                case SfxId.OldVent:
                case SfxId.SandWind:
                case SfxId.RailCreak: return new SfxSettings { volume = 0.7f, priority = 4, maxDistance = 40f };
                case SfxId.Siren: return new SfxSettings { volume = 0.6f, minInterval = 2f, maxVoices = 1, priority = 5, maxDistance = 450f };
                case SfxId.MaskOn:
                case SfxId.MaskOff: return new SfxSettings { volume = 0.6f, minInterval = 0.2f, maxVoices = 1, priority = 4, maxDistance = 10f };
                case SfxId.MaskCrack: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 2, priority = 6, maxDistance = 8f };
                case SfxId.MaskBreak: return new SfxSettings { volume = 0.85f, pitchVariance = 0.03f, minInterval = 0.2f, maxVoices = 3, priority = 7, maxDistance = 30f };
                case SfxId.MaskWarning: return new SfxSettings { volume = 0.55f, minInterval = 1f, maxVoices = 1, priority = 6, maxDistance = 8f };
                case SfxId.MaskBreathHard:
                case SfxId.MaskBreath: return new SfxSettings { volume = 0.4f, priority = 5, maxDistance = 7f };
                case SfxId.ZombieIdle: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.15f, maxVoices = 4, priority = 2, maxDistance = 26f };
                case SfxId.ZombieAggro: return new SfxSettings { volume = 0.72f, pitchVariance = 0.06f, minInterval = 0.12f, maxVoices = 4, priority = 4, maxDistance = 48f };
                case SfxId.ZombieAttack: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 4, priority = 3, maxDistance = 30f };
                case SfxId.ZombieHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.ZombieDeath: return new SfxSettings { volume = 0.75f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 4, priority = 3, maxDistance = 34f };
                case SfxId.MutantRoar: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.4f, maxVoices = 2, priority = 5, maxDistance = 110f };
                case SfxId.TwinGrowl: return new SfxSettings { volume = 0.62f, pitchVariance = 0.06f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 34f };
                case SfxId.TwinBite: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.06f, maxVoices = 4, priority = 4, maxDistance = 28f };
                case SfxId.TwinHowl: return new SfxSettings { volume = 0.8f, pitchVariance = 0.03f, minInterval = 0.8f, maxVoices = 2, priority = 5, maxDistance = 130f };
                case SfxId.TwinYelp: return new SfxSettings { volume = 0.62f, pitchVariance = 0.06f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 38f };
                case SfxId.ElkBellow: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 6, maxDistance = 130f };
                case SfxId.ElkSnort: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.15f, maxVoices = 3, priority = 4, maxDistance = 42f };
                case SfxId.CrowCaw: return new SfxSettings { volume = 0.6f, pitchVariance = 0.08f, minInterval = 0.07f, maxVoices = 5, priority = 3, maxDistance = 55f };
                case SfxId.CrowFlurry: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 4, maxDistance = 45f };
                case SfxId.SuitBreath: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 22f };
                case SfxId.TankHiss: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 3, priority = 4, maxDistance = 34f };
                case SfxId.TankSpray: return new SfxSettings { volume = 0.72f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 3, priority = 4, maxDistance = 34f };
                case SfxId.TankRupture: return new SfxSettings { volume = 0.9f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 60f };
                case SfxId.TankBurst: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 7, maxDistance = 190f };
                case SfxId.BearRoar: return new SfxSettings { volume = 1f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 150f };
                case SfxId.BearHuff: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 5, maxDistance = 48f };
                case SfxId.BearStep: return new SfxSettings { volume = 0.8f, pitchVariance = 0.06f, minInterval = 0.06f, maxVoices = 4, priority = 4, maxDistance = 48f };
                case SfxId.MutantStep: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 42f };
                case SfxId.AltarStart:
                case SfxId.AltarWin: return new SfxSettings { volume = 0.75f, minInterval = 0.5f, maxVoices = 2, priority = 6, maxDistance = 130f };
                case SfxId.ModMerge: return new SfxSettings { volume = 0.5f, minInterval = 0.2f, maxVoices = 1, priority = 6, unscaled = true };
                case SfxId.TorchLight: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 16f };
                case SfxId.LampSwitch: return new SfxSettings { volume = 0.45f, pitchVariance = 0.03f, minInterval = 0.05f, maxVoices = 2, priority = 3, maxDistance = 14f };
                case SfxId.HornLoop: return new SfxSettings { volume = 0.7f, priority = 5, maxDistance = 160f };
                case SfxId.TractorIdle: return new SfxSettings { volume = 0.42f, priority = 4, maxDistance = 55f };
                case SfxId.TractorDrive: return new SfxSettings { volume = 0.48f, priority = 5, maxDistance = 130f };
                case SfxId.HarvesterStart: return new SfxSettings { volume = 0.75f, minInterval = 0.3f, maxVoices = 2, priority = 6, maxDistance = 90f };
                case SfxId.HarvesterBlades: return new SfxSettings { volume = 0.62f, priority = 6, maxDistance = 95f };
                case SfxId.HarvesterGrind: return new SfxSettings { volume = 0.95f, pitchVariance = 0.05f, minInterval = 0.05f, maxVoices = 4, priority = 6, maxDistance = 90f };
                case SfxId.ParachuteOpen: return new SfxSettings { volume = 0.9f, pitchVariance = 0.03f, minInterval = 0.2f, maxVoices = 4, priority = 6, maxDistance = 140f };
                case SfxId.ParachuteFold: return new SfxSettings { volume = 0.55f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 25f };
                case SfxId.ParachuteTear: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 3, priority = 6, maxDistance = 120f };
                case SfxId.ParachuteWind: return new SfxSettings { volume = 0.55f, priority = 5, maxDistance = 45f };
                case SfxId.BurnStart:
                case SfxId.BurnStop:
                case SfxId.BurnWater: return new SfxSettings { volume = 0.65f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 2, priority = 6, maxDistance = 20f };
                case SfxId.BurnPulse: return new SfxSettings { volume = 0.9f, minInterval = 0.2f, maxVoices = 2, priority = 6, maxDistance = 10f };
                case SfxId.BurnLoop: return new SfxSettings { volume = 0.6f, priority = 6, maxDistance = 20f };
                case SfxId.FireCrackle: return new SfxSettings { volume = 0.6f, priority = 3, maxDistance = 18f };
                case SfxId.SwordSwing: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.04f, maxVoices = 4, priority = 3, maxDistance = 20f };
                case SfxId.SwordHeavy: return new SfxSettings { volume = 0.62f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 28f };
                case SfxId.SwordReady: return new SfxSettings { volume = 0.45f, pitchVariance = 0.03f, minInterval = 0.08f, maxVoices = 2, priority = 3, maxDistance = 14f };
                case SfxId.SwordHit:
                case SfxId.VenomBite: return new SfxSettings { volume = 0.68f, pitchVariance = 0.05f, minInterval = 0.03f, maxVoices = 5, priority = 4, maxDistance = 30f };
                case SfxId.HammerBlow: return new SfxSettings { volume = 0.78f, pitchVariance = 0.05f, minInterval = 0.03f, maxVoices = 4, priority = 4, maxDistance = 40f };
                case SfxId.GuardBlock: return new SfxSettings { volume = 0.62f, pitchVariance = 0.06f, minInterval = 0.04f, maxVoices = 4, priority = 4, maxDistance = 36f };
                case SfxId.ParryClang: return new SfxSettings { volume = 0.85f, pitchVariance = 0.03f, minInterval = 0.05f, maxVoices = 3, priority = 5, maxDistance = 55f };
                case SfxId.SlamGround: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 5, maxDistance = 60f };
                case SfxId.LightOn: return new SfxSettings { volume = 0.6f, pitchVariance = 0.02f, minInterval = 0.1f, maxVoices = 3, priority = 4, maxDistance = 28f };
                case SfxId.LightHum: return new SfxSettings { volume = 0.2f, priority = 3, maxDistance = 16f };
                case SfxId.LightSwing: return new SfxSettings { volume = 0.58f, pitchVariance = 0.04f, minInterval = 0.04f, maxVoices = 4, priority = 4, maxDistance = 30f };
                case SfxId.LightHit: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, minInterval = 0.03f, maxVoices = 4, priority = 4, maxDistance = 34f };
                case SfxId.LightDeflect: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.02f, maxVoices = 5, priority = 5, maxDistance = 55f };
                case SfxId.VenomBurst: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 45f };
                case SfxId.HeroBeam: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.05f, maxVoices = 4, priority = 5, maxDistance = 60f };
                case SfxId.TornadoRoar: return new SfxSettings { volume = 0.95f, priority = 7, maxDistance = 1100f };
                case SfxId.TornadoHowl: return new SfxSettings { volume = 0.9f, priority = 7, maxDistance = 170f };
                case SfxId.TornadoAlarm: return new SfxSettings { volume = 0.7f, minInterval = 4f, maxVoices = 2, priority = 6, maxDistance = 1300f };
                case SfxId.HeroCharge: return new SfxSettings { volume = 0.6f, minInterval = 0.1f, maxVoices = 2, priority = 4, maxDistance = 25f };
                case SfxId.TrackLoop: return new SfxSettings { volume = 0.5f, priority = 5, maxDistance = 130f };
                case SfxId.TankShot: return new SfxSettings { volume = 1f, pitchVariance = 0.03f, minInterval = 0.05f, maxVoices = 3, priority = 7, maxDistance = 1100f };
                case SfxId.AutocannonShot: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, maxVoices = 5, priority = 6, maxDistance = 900f };
                case SfxId.TurretLoop: return new SfxSettings { volume = 0.35f, priority = 4, maxDistance = 30f };
                case SfxId.ShellLoad: return new SfxSettings { volume = 0.7f, pitchVariance = 0.03f, minInterval = 0.2f, maxVoices = 2, priority = 4, maxDistance = 30f };
                case SfxId.MissileRise: return new SfxSettings { volume = 0.55f, priority = 5, maxDistance = 70f };
                case SfxId.MissileLaunch: return new SfxSettings { volume = 1f, minInterval = 0.2f, maxVoices = 2, priority = 7, maxDistance = 1400f };
                case SfxId.MissileAlarm: return new SfxSettings { volume = 0.7f, minInterval = 1f, maxVoices = 1, priority = 6, maxDistance = 200f };
                case SfxId.SentryAlert: return new SfxSettings { volume = 0.75f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 60f };
                case SfxId.SentryOn: return new SfxSettings { volume = 0.55f, minInterval = 0.08f, maxVoices = 4, priority = 4, maxDistance = 26f };
                case SfxId.GeneratorStart: return new SfxSettings { volume = 0.7f, minInterval = 0.1f, maxVoices = 2, priority = 5, maxDistance = 45f };
                case SfxId.GeneratorLoop: return new SfxSettings { volume = 0.42f, priority = 4, maxDistance = 42f };
                case SfxId.GeneratorStop: return new SfxSettings { volume = 0.6f, minInterval = 0.1f, maxVoices = 2, priority = 4, maxDistance = 38f };
                case SfxId.WireSnag: return new SfxSettings { volume = 0.6f, pitchVariance = 0.06f, minInterval = 0.06f, maxVoices = 4, priority = 4, maxDistance = 28f };
                case SfxId.VaultOpen:
                case SfxId.VaultClose: return new SfxSettings { volume = 0.95f, minInterval = 0.2f, maxVoices = 2, priority = 6, maxDistance = 60f };
                case SfxId.CardDeny: return new SfxSettings { volume = 0.6f, minInterval = 0.25f, maxVoices = 2, priority = 5, maxDistance = 22f };
                case SfxId.PaperOpen:
                case SfxId.PaperClose: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.05f, maxVoices = 2, priority = 5, unscaled = true };
                case SfxId.PaperFound: return new SfxSettings { volume = 0.5f, minInterval = 0.5f, maxVoices = 1, priority = 6, unscaled = true };
                case SfxId.DrownedIdle: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.15f, priority = 2, maxDistance = 24f };
                case SfxId.DrownedRise: return new SfxSettings { volume = 0.8f, pitchVariance = 0.05f, minInterval = 0.1f, priority = 5, maxDistance = 36f };
                case SfxId.DrownedAttack: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.08f, priority = 3, maxDistance = 28f };
                case SfxId.DrownedSpit: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.1f, priority = 4, maxDistance = 34f };
                case SfxId.DrownedDeath: return new SfxSettings { volume = 0.75f, pitchVariance = 0.06f, minInterval = 0.08f, priority = 3, maxDistance = 32f };
                case SfxId.LureHum: return new SfxSettings { volume = 0.6f, pitchVariance = 0.02f, minInterval = 1f, maxVoices = 2, priority = 4, maxDistance = 46f };
                case SfxId.LureOut: return new SfxSettings { volume = 0.8f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 3, priority = 5, maxDistance = 40f };
                case SfxId.LureScream: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 3, priority = 6, maxDistance = 60f };
                case SfxId.LureDeath: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 2, priority = 4, maxDistance = 44f };
                case SfxId.DrillSpin: return new SfxSettings { volume = 0.75f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 3, priority = 5, maxDistance = 48f };
                case SfxId.DrillGrind: return new SfxSettings { volume = 0.6f, priority = 5, maxDistance = 34f };
                case SfxId.DrillBurst: return new SfxSettings { volume = 0.95f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 70f };
                case SfxId.CrabVoice: return new SfxSettings { volume = 0.65f, pitchVariance = 0.07f, minInterval = 0.15f, maxVoices = 3, priority = 3, maxDistance = 32f };
                case SfxId.CrabDeath: return new SfxSettings { volume = 0.9f, pitchVariance = 0.03f, minInterval = 0.2f, maxVoices = 2, priority = 5, maxDistance = 60f };
                case SfxId.DiverBreath: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.4f, maxVoices = 2, priority = 4, maxDistance = 26f };
                case SfxId.DiverStep: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 4, maxDistance = 38f };
                case SfxId.DiverRoar: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.4f, maxVoices = 2, priority = 6, maxDistance = 75f };
                case SfxId.AnchorSwing: return new SfxSettings { volume = 0.8f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 3, priority = 5, maxDistance = 34f };
                case SfxId.AnchorSlam: return new SfxSettings { volume = 0.95f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 75f };
                case SfxId.ChainRattle: return new SfxSettings { volume = 0.65f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 3, priority = 4, maxDistance = 36f };
                case SfxId.PortholeCrack: return new SfxSettings { volume = 0.8f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 5, maxDistance = 36f };
                case SfxId.PortholeBreak: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, minInterval = 0.2f, maxVoices = 2, priority = 6, maxDistance = 60f };
                case SfxId.ParasiteIdle: return new SfxSettings { volume = 0.55f, pitchVariance = 0.06f, minInterval = 0.15f, maxVoices = 4, priority = 2, maxDistance = 24f };
                case SfxId.ParasiteCall: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 4, maxDistance = 40f };
                case SfxId.ParasiteLeap: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 4, priority = 4, maxDistance = 34f };
                case SfxId.ParasiteLatch: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 24f };
                case SfxId.ParasiteDrain: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 3, priority = 5, maxDistance = 18f };
                case SfxId.ParasiteTear: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 28f };
                case SfxId.ParasiteHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.08f, maxVoices = 4, priority = 3, maxDistance = 28f };
                case SfxId.ParasiteDeath: return new SfxSettings { volume = 0.75f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 4, priority = 3, maxDistance = 34f };
                case SfxId.HostMoan: return new SfxSettings { volume = 0.6f, pitchVariance = 0.06f, minInterval = 0.2f, maxVoices = 4, priority = 2, maxDistance = 28f };
                case SfxId.HostAggro: return new SfxSettings { volume = 0.72f, pitchVariance = 0.05f, minInterval = 0.15f, maxVoices = 4, priority = 4, maxDistance = 46f };
                case SfxId.HostLash: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.08f, maxVoices = 4, priority = 4, maxDistance = 32f };
                case SfxId.HostHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.HostDeath: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 4, priority = 3, maxDistance = 34f };
                case SfxId.HostBirth: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 3, priority = 5, maxDistance = 34f };
                case SfxId.SeerVoice: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.3f, maxVoices = 3, priority = 3, maxDistance = 34f };
                case SfxId.SeerCharge: return new SfxSettings { volume = 0.75f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 55f };
                case SfxId.SeerCast: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 6, maxDistance = 70f };
                case SfxId.SeerBurst: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.04f, maxVoices = 5, priority = 5, maxDistance = 60f };
                case SfxId.SeerBlink: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 6, maxDistance = 48f };
                case SfxId.SeerHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 3, priority = 3, maxDistance = 32f };
                case SfxId.SeerDeath: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 2, priority = 5, maxDistance = 60f };
                case SfxId.BulwarkVoice: return new SfxSettings { volume = 0.65f, pitchVariance = 0.04f, minInterval = 0.4f, maxVoices = 3, priority = 3, maxDistance = 42f };
                case SfxId.BulwarkRoar: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 6, maxDistance = 110f };
                case SfxId.BulwarkStep: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 40f };
                case SfxId.BulwarkClang: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.04f, maxVoices = 5, priority = 4, maxDistance = 48f };
                case SfxId.BulwarkSlam: return new SfxSettings { volume = 0.95f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 80f };
                case SfxId.BulwarkSac: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 3, priority = 6, maxDistance = 60f };
                case SfxId.BulwarkHurt: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 44f };
                case SfxId.BulwarkDeath: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 6, maxDistance = 110f };
                case SfxId.MoleRumble: return new SfxSettings { volume = 0.9f, priority = 7, maxDistance = 160f };
                case SfxId.MoleBore: return new SfxSettings { volume = 0.95f, priority = 7, maxDistance = 90f };
                case SfxId.MoleEngine: return new SfxSettings { volume = 0.85f, priority = 7, maxDistance = 90f };
                case SfxId.MoleCrush: return new SfxSettings { volume = 0.85f, priority = 6, maxDistance = 80f };
                case SfxId.MoleAlarm: return new SfxSettings { volume = 0.8f, priority = 7, maxDistance = 120f };
                case SfxId.MoleCrack: return new SfxSettings { volume = 0.85f, pitchVariance = 0.06f, minInterval = 0.05f, maxVoices = 4, priority = 6, maxDistance = 70f };
                case SfxId.MoleBreach: return new SfxSettings { volume = 1f, pitchVariance = 0.02f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 220f };
                case SfxId.MoleClaw: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 4, priority = 6, maxDistance = 70f };
                case SfxId.MoleStress: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.4f, maxVoices = 2, priority = 5, maxDistance = 60f };
                case SfxId.MoleClang: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.04f, maxVoices = 5, priority = 4, maxDistance = 60f };
                case SfxId.MoleSteam: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 4, priority = 5, maxDistance = 50f };
                case SfxId.MoleOverload: return new SfxSettings { volume = 1f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 160f };
                case SfxId.MoleBlast: return new SfxSettings { volume = 1f, pitchVariance = 0.02f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 260f };
                case SfxId.MoleBlastFar: return new SfxSettings { volume = 0.9f, pitchVariance = 0.02f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 1200f };
                case SfxId.MoleDebris: return new SfxSettings { volume = 0.8f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 5, maxDistance = 70f };
                case SfxId.MoleCrumble: return new SfxSettings { volume = 0.5f, pitchVariance = 0.08f, minInterval = 0.06f, maxVoices = 5, priority = 3, maxDistance = 26f };
                case SfxId.MoleStop: return new SfxSettings { volume = 0.9f, minInterval = 0.5f, maxVoices = 2, priority = 7, maxDistance = 100f };
                case SfxId.ZombieRise: return new SfxSettings { volume = 0.8f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 4, priority = 4, maxDistance = 34f, standIn = SfxId.ZombieAggro, standInPitch = 0.85f };
                case SfxId.ZombieMutate: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 4, priority = 5, maxDistance = 60f, standIn = SfxId.MutantRoar, standInPitch = 1.38f };
                case SfxId.RipperIdle: return new SfxSettings { volume = 0.6f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 4, priority = 2, maxDistance = 26f, standIn = SfxId.ZombieIdle, standInPitch = 1.32f };
                case SfxId.RipperShriek: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 5, maxDistance = 55f, standIn = SfxId.ZombieAggro, standInPitch = 1.5f };
                case SfxId.RipperAttack: return new SfxSettings { volume = 0.72f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 4, priority = 3, maxDistance = 30f, standIn = SfxId.ZombieAttack, standInPitch = 1.33f };
                case SfxId.RipperHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.1f, maxVoices = 4, priority = 3, maxDistance = 28f, standIn = SfxId.ZombieHurt, standInPitch = 1.35f };
                case SfxId.RipperDeath: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 3, maxDistance = 34f, standIn = SfxId.ZombieDeath, standInPitch = 1.32f };
                case SfxId.BloaterIdle: return new SfxSettings { volume = 0.62f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 4, priority = 2, maxDistance = 28f, standIn = SfxId.ZombieIdle, standInPitch = 0.62f };
                case SfxId.BloaterAggro: return new SfxSettings { volume = 0.72f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 4, maxDistance = 44f, standIn = SfxId.ZombieAggro, standInPitch = 0.62f };
                case SfxId.BloaterAttack: return new SfxSettings { volume = 0.72f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 3, maxDistance = 30f, standIn = SfxId.ZombieAttack, standInPitch = 0.62f };
                case SfxId.BloaterPuff: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 4, priority = 5, maxDistance = 44f, standIn = SfxId.ZombieAggro, standInPitch = 0.62f };
                case SfxId.BloaterSpit: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 4, maxDistance = 44f, standIn = SfxId.Spit, standInPitch = 0.6f };
                case SfxId.AcidSplat: return new SfxSettings { volume = 0.75f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 4, priority = 4, maxDistance = 40f, standIn = SfxId.KillGoo, standInPitch = 1.1f };
                case SfxId.BloaterSwell: return new SfxSettings { volume = 0.85f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 2, priority = 6, maxDistance = 48f, standIn = SfxId.MutantRoar, standInPitch = 1.55f };
                case SfxId.BloaterBurst: return new SfxSettings { volume = 0.95f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 2, priority = 6, maxDistance = 70f, standIn = SfxId.KillGoo, standInPitch = 0.6f };
                case SfxId.BloaterHurt: return new SfxSettings { volume = 0.65f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 4, priority = 3, maxDistance = 30f, standIn = SfxId.ZombieHurt, standInPitch = 0.65f };
                case SfxId.BruteVoice: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 3, maxDistance = 40f, standIn = SfxId.ZombieIdle, standInPitch = 0.5f };
                case SfxId.BruteAttack: return new SfxSettings { volume = 0.8f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 4, maxDistance = 42f, standIn = SfxId.ZombieAttack, standInPitch = 0.6f };
                case SfxId.BruteWindup: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 4, priority = 5, maxDistance = 55f, standIn = SfxId.MutantRoar, standInPitch = 1.15f };
                case SfxId.BruteSlam: return new SfxSettings { volume = 0.95f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 2, priority = 6, maxDistance = 90f, standIn = SfxId.RockBreak, standInPitch = 0.72f };
                case SfxId.BruteCrash: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.1f, maxVoices = 2, priority = 6, maxDistance = 70f, standIn = SfxId.RockBreak, standInPitch = 0.6f };
                case SfxId.BruteChange: return new SfxSettings { volume = 0.95f, pitchVariance = 0.02f, minInterval = 0.1f, maxVoices = 2, priority = 6, maxDistance = 110f, standIn = SfxId.MutantRoar, standInPitch = 0.72f };
                case SfxId.BruteLash: return new SfxSettings { volume = 0.8f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 5, maxDistance = 40f, standIn = SfxId.Whoosh, standInPitch = 0.6f };
                case SfxId.BruteHurt: return new SfxSettings { volume = 0.75f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 4, priority = 3, maxDistance = 44f, standIn = SfxId.ZombieHurt, standInPitch = 0.54f };
                case SfxId.BruteDeath: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 2, priority = 6, maxDistance = 90f, standIn = SfxId.ZombieDeath, standInPitch = 0.6f };
                case SfxId.GalleonRoar: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 160f, standIn = SfxId.MutantRoar, standInPitch = 0.55f };
                case SfxId.GalleonCannon: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 170f, standIn = SfxId.TankShot, standInPitch = 0.8f };
                case SfxId.GalleonChain: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 70f, standIn = SfxId.ChainRattle, standInPitch = 0.7f };
                case SfxId.GalleonBell: return new SfxSettings { volume = 0.95f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 160f, standIn = SfxId.WarHorn, standInPitch = 0.5f };
                case SfxId.GalleonCreak: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 60f, standIn = SfxId.SteelCreak, standInPitch = 0.8f };
                case SfxId.StagCall: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 170f, standIn = SfxId.ElkBellow, standInPitch = 0.7f };
                case SfxId.StagDash: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 70f, standIn = SfxId.Whoosh, standInPitch = 0.6f };
                case SfxId.StagEcho: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 60f, standIn = SfxId.GhostWail, standInPitch = 1.2f };
                case SfxId.StagAurora: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 90f, standIn = SfxId.BeamLoop, standInPitch = 1.3f };
                case SfxId.KingRoar: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 170f, standIn = SfxId.BruteVoice, standInPitch = 0.5f };
                case SfxId.KingBlade: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 80f, standIn = SfxId.SwordHeavy, standInPitch = 0.6f };
                case SfxId.KingChain: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 80f, standIn = SfxId.ChainRattle, standInPitch = 0.6f };
                case SfxId.KingStep: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 70f, standIn = SfxId.BulwarkStep, standInPitch = 0.7f };
                case SfxId.DragonRoar: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 190f, standIn = SfxId.BearRoar, standInPitch = 0.5f };
                case SfxId.DragonWing: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 90f, standIn = SfxId.Whoosh, standInPitch = 0.4f };
                case SfxId.DragonBreath: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 90f, standIn = SfxId.FlamerLoop, standInPitch = 0.7f };
                case SfxId.DragonCrystal: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 80f, standIn = SfxId.IceCrack, standInPitch = 0.7f };
                case SfxId.MedusaCall: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 180f, standIn = SfxId.GhostWail, standInPitch = 0.5f };
                case SfxId.MedusaPulse: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 90f, standIn = SfxId.OrbitalCharge, standInPitch = 1.4f };
                case SfxId.MedusaBolt: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 90f, standIn = SfxId.ElectricArc, standInPitch = 0.7f };
                case SfxId.MedusaFloat: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 50f, standIn = SfxId.Bubbles, standInPitch = 0.5f };
                case SfxId.FortressRoar: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 190f, standIn = SfxId.MoleBreach, standInPitch = 0.7f };
                case SfxId.FortressBell: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 190f, standIn = SfxId.HornLoop, standInPitch = 0.5f };
                case SfxId.FortressBallista: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 100f, standIn = SfxId.LauncherShot, standInPitch = 0.6f };
                case SfxId.FortressStep: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 110f, standIn = SfxId.BearStep, standInPitch = 0.5f };
                case SfxId.HollowStep: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 24f, standIn = SfxId.StepMetal, standInPitch = 0.8f };
                case SfxId.HollowSwing: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 28f, standIn = SfxId.SwordSwing, standInPitch = 0.85f };
                case SfxId.HollowShield: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 36f, standIn = SfxId.GuardBlock, standInPitch = 0.9f };
                case SfxId.HollowFall: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 40f, standIn = SfxId.BulwarkClang, standInPitch = 1.2f };
                case SfxId.HollowCall: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 80f, standIn = SfxId.WarHorn, standInPitch = 0.8f };
                case SfxId.BowDraw: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 20f, standIn = SfxId.BeltPull, standInPitch = 0.7f };
                case SfxId.BowShot: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 45f, standIn = SfxId.ShootBow, standInPitch = 1f };
                case SfxId.BatSwarm: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 40f, standIn = SfxId.BatScreech, standInPitch = 1.2f };
                case SfxId.BatDrop: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 24f, standIn = SfxId.Whoosh, standInPitch = 1.3f };
                case SfxId.CrystalCrawl: return new SfxSettings { volume = 0.55f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 24f, standIn = SfxId.BugChitter, standInPitch = 0.8f };
                case SfxId.CrystalBreak: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 45f, standIn = SfxId.IceCrack, standInPitch = 1.2f };
                case SfxId.CrystalCharge: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 40f, standIn = SfxId.OrbitalCharge, standInPitch = 1.8f };
                case SfxId.FungusPuff: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 30f, standIn = SfxId.BloaterPuff, standInPitch = 0.8f };
                case SfxId.FungusGrunt: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 32f, standIn = SfxId.FrogCroak, standInPitch = 0.5f };
                case SfxId.FungusHeal: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 30f, standIn = SfxId.LureHum, standInPitch = 1.4f };
                case SfxId.SpiderHiss: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 32f, standIn = SfxId.BugChitter, standInPitch = 0.6f };
                case SfxId.SpiderWeb: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 32f, standIn = SfxId.Spit, standInPitch = 0.8f };
                case SfxId.MinerMoan: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 34f, standIn = SfxId.HostMoan, standInPitch = 0.8f };
                case SfxId.MinerPick: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 40f, standIn = SfxId.MineRock, standInPitch = 0.8f };
                case SfxId.NadirEcho: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 45f, standIn = SfxId.GhostWail, standInPitch = 0.8f };
                case SfxId.NadirPulse: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 50f, standIn = SfxId.SeerCharge, standInPitch = 0.8f };
                case SfxId.ForemanRoar: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 90f, standIn = SfxId.BruteVoice, standInPitch = 0.8f };
                case SfxId.ForemanSlam: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 80f, standIn = SfxId.BruteSlam, standInPitch = 0.9f };
                case SfxId.LumeCast: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 60f, standIn = SfxId.SeerCast, standInPitch = 1.3f };
                case SfxId.LumeHit: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 50f, standIn = SfxId.SeerBurst, standInPitch = 1.4f };
                case SfxId.TomeOpen: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 16f, standIn = SfxId.PaperOpen, standInPitch = 0.8f };
                case SfxId.TomeFall: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 90f, standIn = SfxId.Missile, standInPitch = 0.8f };
                case SfxId.VoidCast: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 60f, standIn = SfxId.SeerCharge, standInPitch = 0.6f };
                case SfxId.VoidPull: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 50f, standIn = SfxId.BeamLoop, standInPitch = 0.5f };
                case SfxId.VoidBurst: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 80f, standIn = SfxId.PlasmaBlast, standInPitch = 0.6f };
                case SfxId.CrossbowShot: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 60f, standIn = SfxId.ShootBow, standInPitch = 0.7f };
                case SfxId.CrossbowLoad: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 14f, standIn = SfxId.CoverClose, standInPitch = 0.8f };
                case SfxId.ShardShot: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 110f, standIn = SfxId.ShootShotgun, standInPitch = 1.2f };
                case SfxId.ShardLoad: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 14f, standIn = SfxId.ShellInsert, standInPitch = 1.3f };
                case SfxId.GeodeSwing: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 30f, standIn = SfxId.SwordSwing, standInPitch = 0.75f };
                case SfxId.GeodeHit: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 40f, standIn = SfxId.IceCrack, standInPitch = 1.4f };
                case SfxId.BellHit: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 60f, standIn = SfxId.ParryClang, standInPitch = 0.5f };
                case SfxId.CrowbarSwing: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 20f, standIn = SfxId.Swing, standInPitch = 1f };
                case SfxId.CrowbarHit: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 34f, standIn = SfxId.BulwarkClang, standInPitch = 1.6f };
                case SfxId.LumeDraft: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 34f, standIn = SfxId.RoofWind, standInPitch = 1f };
                case SfxId.Waterfall: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 70f, standIn = SfxId.RainLoop, standInPitch = 0.7f };
                case SfxId.CrystalHum: return new SfxSettings { volume = 0.4f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 22f, standIn = SfxId.LightHum, standInPitch = 0.7f };
                case SfxId.DrawbridgeMove: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 60f, standIn = SfxId.ChainRattle, standInPitch = 0.8f };
                case SfxId.CastleBell: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, maxDistance = 140f, standIn = SfxId.HornLoop, standInPitch = 0.6f };
                case SfxId.StalactiteFall: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 4, priority = 4, maxDistance = 110f, standIn = SfxId.RockBreak, standInPitch = 0.7f };
                case SfxId.LiftMotor: return new SfxSettings { volume = 0.7f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 40f, standIn = SfxId.GeneratorLoop, standInPitch = 0.9f };
                case SfxId.RelicEcho: return new SfxSettings { volume = 0.4f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 30f, standIn = SfxId.GhostWail, standInPitch = 1.7f };
                case SfxId.RelicGuard: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 24f, standIn = SfxId.OrbitalCharge, standInPitch = 2f };
                case SfxId.RelicBell: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 60f, standIn = SfxId.ParryClang, standInPitch = 0.4f };
                case SfxId.GeneratorBigLoop: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 55f, standIn = SfxId.GeneratorLoop, standInPitch = 0.7f };
                case SfxId.GeneratorQuietLoop: return new SfxSettings { volume = 0.22f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 10f, standIn = SfxId.GeneratorLoop, standInPitch = 0.8f };
                case SfxId.FuelFill: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, maxDistance = 16f, standIn = SfxId.FuelPour, standInPitch = 0.8f };
                case SfxId.MapMark: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, standIn = SfxId.UiConfirm, standInPitch = 1.2f };
                case SfxId.WorldBreak: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 2, priority = 4, standIn = SfxId.MoleCrack, standInPitch = 0.5f };
                case SfxId.WorldGone: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, standIn = SfxId.GhostWail, standInPitch = 0.4f };
                case SfxId.WhiteDoorOpen: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, standIn = SfxId.LightOn, standInPitch = 0.5f };
                case SfxId.WhiteDoorClose: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 1, priority = 4, standIn = SfxId.VaultClose, standInPitch = 0.8f };
                default: return new SfxSettings();
            }
        }

        public static SfxRecipe Placeholder(SfxId id)
        {
            var thump = new SfxLayer { wave = SfxWave.Sine, frequency = 160f, slide = -4f, minFrequency = 50f, sustain = 0.02f, decay = 0.14f, decayPower = 2, gain = 0.7f };
            var air = new SfxLayer { wave = SfxWave.Noise, frequency = 44100f, sustain = 0.01f, decay = 0.1f, decayPower = 2, lowPass = 2600f, highPass = 200f, gain = 0.5f, seed = 1301 + (int)id };
            return new SfxRecipe { layers = new[] { thump, air }, peak = 0.5f };
        }
    }
}
