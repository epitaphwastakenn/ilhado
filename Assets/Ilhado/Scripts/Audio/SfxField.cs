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
                case SfxId.Siren: return new SfxSettings { volume = 0.6f, minInterval = 2f, maxVoices = 1, priority = 5, maxDistance = 450f };
                case SfxId.MaskOn:
                case SfxId.MaskOff: return new SfxSettings { volume = 0.6f, minInterval = 0.2f, maxVoices = 1, priority = 4, maxDistance = 10f };
                case SfxId.MaskBreath: return new SfxSettings { volume = 0.4f, priority = 5, maxDistance = 7f };
                case SfxId.ZombieIdle: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.15f, maxVoices = 4, priority = 2, maxDistance = 26f };
                case SfxId.ZombieAggro: return new SfxSettings { volume = 0.72f, pitchVariance = 0.06f, minInterval = 0.12f, maxVoices = 4, priority = 4, maxDistance = 48f };
                case SfxId.ZombieAttack: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 4, priority = 3, maxDistance = 30f };
                case SfxId.ZombieHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.07f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.ZombieDeath: return new SfxSettings { volume = 0.75f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 4, priority = 3, maxDistance = 34f };
                case SfxId.MutantRoar: return new SfxSettings { volume = 0.85f, pitchVariance = 0.04f, minInterval = 0.4f, maxVoices = 2, priority = 5, maxDistance = 110f };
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
