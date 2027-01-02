using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class SfxSettings
    {
        public float volume = 1f;
        public float pitchVariance;
        public float minInterval;
        public int maxVoices = 4;
        public int priority = 1;
        public float spatialBlend = 1f;
        public bool unscaled;
        public int variants = 1;
        public float maxDistance = 60f;
        public float throttleRadius = 2.5f;
        public SfxId standIn;
        public float standInPitch;
        public float span;
        public float tone = 1f;
    }

    public static class SfxLibrary
    {
        const float g2 = 98f;
        const float c3 = 130.81f;
        const float g3 = 196f;
        const float g4 = 392f;
        const float c5 = 523.25f;
        const float e5 = 659.26f;
        const float g5 = 783.99f;
        const float c6 = 1046.5f;
        const float e2 = 82.41f;
        const float a5 = 880f;
        const float b5 = 987.77f;
        const float e6 = 1318.51f;
        const float g6 = 1567.98f;
        const float c7 = 2093f;
        const float white = 44100f;

        static readonly float[] variantOffsets = { 0f, -1f, 1f, -0.5f, 0.5f };

        public static SfxSettings SettingsOf(SfxId id)
        {
            switch (id)
            {
                case SfxId.Shoot: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.025f, maxVoices = 4, priority = 4, variants = 3 };
                case SfxId.DryFire: return new SfxSettings { volume = 0.35f, pitchVariance = 0.03f, minInterval = 0.08f, maxVoices = 1, priority = 3 };
                case SfxId.ReloadStart: return new SfxSettings { volume = 0.45f, pitchVariance = 0.02f, minInterval = 0.1f, maxVoices = 1, priority = 3, maxDistance = 14f };
                case SfxId.ReloadEnd: return new SfxSettings { volume = 0.7f, pitchVariance = 0.02f, minInterval = 0.1f, maxVoices = 1, priority = 3, maxDistance = 14f };
                case SfxId.Hit: return new SfxSettings { volume = 0.45f, pitchVariance = 0.1f, minInterval = 0.03f, maxVoices = 5, priority = 2, spatialBlend = 0.35f, variants = 3, maxDistance = 25f };
                case SfxId.Headshot: return new SfxSettings { volume = 0.35f, pitchVariance = 0.04f, minInterval = 0.04f, maxVoices = 3, priority = 3, spatialBlend = 0.35f, maxDistance = 28f };
                case SfxId.Kill: return new SfxSettings { volume = 0.65f, pitchVariance = 0.08f, minInterval = 0.03f, maxVoices = 5, priority = 3, spatialBlend = 0.5f, variants = 2, maxDistance = 32f };
                case SfxId.Ricochet: return new SfxSettings { volume = 0.24f, pitchVariance = 0.08f, minInterval = 0.04f, maxVoices = 4, priority = 2, spatialBlend = 0.7f, maxDistance = 45f };
                case SfxId.Explosion: return new SfxSettings { volume = 0.85f, pitchVariance = 0.06f, minInterval = 0.05f, maxVoices = 4, priority = 5, spatialBlend = 0.8f, variants = 3, maxDistance = 90f };
                case SfxId.EnemyAttack: return new SfxSettings { volume = 0.6f, pitchVariance = 0.08f, minInterval = 0.06f, maxVoices = 4, priority = 2, variants = 2, maxDistance = 32f };
                case SfxId.PlayerHurt: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 2, priority = 5, maxDistance = 40f };
                case SfxId.PlayerDeath: return new SfxSettings { volume = 0.67f, minInterval = 0.5f, maxVoices = 1, priority = 6, maxDistance = 45f };
                case SfxId.Pickup: return new SfxSettings { volume = 0.18f, pitchVariance = 0.02f, minInterval = 0.02f, maxVoices = 4, priority = 2, maxDistance = 10f };
                case SfxId.Eat: return new SfxSettings { volume = 0.46f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 1, priority = 3, maxDistance = 10f };
                case SfxId.LevelUp: return new SfxSettings { volume = 0.35f, minInterval = 0.15f, maxVoices = 2, priority = 6, unscaled = true };
                case SfxId.UiMove: return new SfxSettings { volume = 0.22f, pitchVariance = 0.03f, minInterval = 0.03f, maxVoices = 2, priority = 5, unscaled = true };
                case SfxId.UiConfirm: return new SfxSettings { volume = 0.24f, minInterval = 0.05f, maxVoices = 2, priority = 5, unscaled = true };
                case SfxId.Jump: return new SfxSettings { volume = 0.56f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 1, priority = 2, maxDistance = 10f };
                case SfxId.Land: return new SfxSettings { volume = 0.55f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 1, priority = 2, variants = 2, maxDistance = 20f };
                case SfxId.StepWood:
                case SfxId.StepMetal:
                case SfxId.StepGravel:
                case SfxId.StepWater:
                case SfxId.StepHard:
                case SfxId.StepPaw:
                case SfxId.Footstep: return new SfxSettings { volume = .67f, pitchVariance = .045f, minInterval = .035f, maxVoices = 5, priority = 2, maxDistance = 16f };
                case SfxId.BladeSwing: return new SfxSettings { volume = .53f, pitchVariance = .04f, minInterval = .05f, maxVoices = 3, priority = 3, maxDistance = 16f };
                case SfxId.BladeHit:
                case SfxId.PunchHit: return new SfxSettings { volume = .81f, pitchVariance = .045f, minInterval = .04f, maxVoices = 4, priority = 3, maxDistance = 28f };
                case SfxId.NightStart: return new SfxSettings { volume = 1f, minInterval = 1f, maxVoices = 1, priority = 6 };
                case SfxId.DayStart: return new SfxSettings { volume = 0.36f, minInterval = 1f, maxVoices = 1, priority = 6 };
                case SfxId.BossRoar: return new SfxSettings { volume = 1f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 6, spatialBlend = 0.5f, maxDistance = 120f };
                case SfxId.BossSlam: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 2, priority = 5, spatialBlend = 0.7f, maxDistance = 100f };
                case SfxId.Victory: return new SfxSettings { volume = 0.55f, minInterval = 1f, maxVoices = 1, priority = 7, unscaled = true };
                case SfxId.ShootPistol: return new SfxSettings { volume = 0.74f, pitchVariance = 0.04f, minInterval = 0.03f, maxVoices = 4, priority = 4, variants = 3 };
                case SfxId.ShootSmg: return new SfxSettings { volume = 0.69f, pitchVariance = 0.04f, minInterval = 0.02f, maxVoices = 6, priority = 4, variants = 3 };
                case SfxId.ShootRifle: return new SfxSettings { volume = 0.78f, pitchVariance = 0.04f, minInterval = 0.025f, maxVoices = 5, priority = 4, variants = 3 };
                case SfxId.ShootShotgun: return new SfxSettings { volume = 0.71f, pitchVariance = 0.05f, minInterval = 0.05f, maxVoices = 3, priority = 4, variants = 2 };
                case SfxId.ShootSniper: return new SfxSettings { volume = 0.8f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 3, priority = 5, spatialBlend = 0.85f, variants = 2 };
                case SfxId.ShootLmg: return new SfxSettings { volume = 0.77f, pitchVariance = 0.04f, minInterval = 0.025f, maxVoices = 6, priority = 4, variants = 3 };
                case SfxId.ShootBow: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 3, variants = 2, maxDistance = 30f };
                case SfxId.BoltCycle: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.1f, maxVoices = 2, priority = 3, maxDistance = 16f };
                case SfxId.Swing: return new SfxSettings { volume = 0.29f, pitchVariance = 0.06f, minInterval = 0.06f, maxVoices = 3, priority = 2, variants = 2, maxDistance = 14f };
                case SfxId.MeleeHit: return new SfxSettings { volume = 0.76f, pitchVariance = 0.08f, minInterval = 0.04f, maxVoices = 4, priority = 3, variants = 2, maxDistance = 28f };
                case SfxId.ChopWood: return new SfxSettings { volume = 0.63f, pitchVariance = 0.06f, minInterval = 0.06f, maxVoices = 3, priority = 2, variants = 2, maxDistance = 45f };
                case SfxId.MineRock: return new SfxSettings { volume = 0.49f, pitchVariance = 0.06f, minInterval = 0.06f, maxVoices = 3, priority = 2, variants = 2, maxDistance = 45f };
                case SfxId.HammerHit: return new SfxSettings { volume = 0.49f, pitchVariance = 0.05f, minInterval = 0.06f, maxVoices = 3, priority = 2, variants = 2, maxDistance = 45f };
                case SfxId.BuildPlace: return new SfxSettings { volume = 0.94f, pitchVariance = 0.04f, minInterval = 0.06f, maxVoices = 3, priority = 3, maxDistance = 30f };
                case SfxId.BuildBreak: return new SfxSettings { volume = 0.64f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 3, priority = 3, spatialBlend = 0.9f, maxDistance = 50f };
                case SfxId.DoorOpen: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.15f, maxVoices = 2, priority = 3, maxDistance = 26f };
                case SfxId.DoorClose: return new SfxSettings { volume = 0.65f, pitchVariance = 0.04f, minInterval = 0.15f, maxVoices = 2, priority = 3, maxDistance = 26f };
                case SfxId.DoorLocked: return new SfxSettings { volume = 0.5f, pitchVariance = 0.03f, minInterval = 0.25f, maxVoices = 1, priority = 3, maxDistance = 20f };
                case SfxId.Throw: return new SfxSettings { volume = 0.33f, pitchVariance = 0.05f, minInterval = 0.1f, maxVoices = 2, priority = 2, maxDistance = 14f };
                case SfxId.C4Beep: return new SfxSettings { volume = 0.12f, minInterval = 0.05f, maxVoices = 3, priority = 4, maxDistance = 28f };
                case SfxId.Coin: return new SfxSettings { volume = 0.14f, pitchVariance = 0.02f, minInterval = 0.04f, maxVoices = 2, priority = 4, unscaled = true };
                case SfxId.Drink: return new SfxSettings { volume = 0.61f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 1, priority = 3, maxDistance = 10f };
                case SfxId.Bandage: return new SfxSettings { volume = 0.39f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 1, priority = 3, maxDistance = 10f };
                case SfxId.UiOpen: return new SfxSettings { volume = 0.2f, minInterval = 0.05f, maxVoices = 2, priority = 5, unscaled = true };
                case SfxId.UiClose: return new SfxSettings { volume = 0.18f, minInterval = 0.05f, maxVoices = 2, priority = 5, unscaled = true };
                case SfxId.UiError: return new SfxSettings { volume = 0.32f, minInterval = 0.12f, maxVoices = 1, priority = 5, unscaled = true };
                case SfxId.InventoryMove: return new SfxSettings { volume = 0.34f, pitchVariance = 0.06f, minInterval = 0.03f, maxVoices = 2, priority = 4, unscaled = true, variants = 2, maxDistance = 8f };
                case SfxId.Splash: return new SfxSettings { volume = 0.68f, pitchVariance = 0.08f, minInterval = 0.08f, maxVoices = 3, priority = 2, variants = 2, maxDistance = 35f };
                case SfxId.BossWarning: return new SfxSettings { volume = 0.84f, minInterval = 2f, maxVoices = 1, priority = 7, spatialBlend = 0.3f };
                case SfxId.BossDeath: return new SfxSettings { volume = 0.7f, minInterval = 1f, maxVoices = 1, priority = 7, spatialBlend = 0.4f, maxDistance = 140f };
                case SfxId.ChestOpen: return new SfxSettings { volume = 0.71f, pitchVariance = 0.03f, minInterval = 0.2f, maxVoices = 2, priority = 4, maxDistance = 22f };
                case SfxId.RelicPickup: return new SfxSettings { volume = 0.46f, minInterval = 0.5f, maxVoices = 1, priority = 6, unscaled = true };
                case SfxId.Laser: return new SfxSettings { volume = 0.35f, pitchVariance = 0.04f, minInterval = 0.05f, maxVoices = 3, priority = 5, spatialBlend = 0.6f, maxDistance = 80f };
                case SfxId.Missile: return new SfxSettings { volume = 0.45f, pitchVariance = 0.06f, minInterval = 0.04f, maxVoices = 4, priority = 5, spatialBlend = 0.7f, maxDistance = 90f };
                case SfxId.IceCrack: return new SfxSettings { volume = 0.55f, pitchVariance = 0.06f, minInterval = 0.05f, maxVoices = 3, priority = 3, spatialBlend = 0.8f, variants = 2, maxDistance = 45f };
                case SfxId.Spit: return new SfxSettings { volume = 0.38f, pitchVariance = 0.08f, minInterval = 0.08f, maxVoices = 3, priority = 2, maxDistance = 28f };
                case SfxId.Notify: return new SfxSettings { volume = 0.25f, minInterval = 0.3f, maxVoices = 1, priority = 5, unscaled = true };
                case SfxId.Buy: return new SfxSettings { volume = 0.3f, minInterval = 0.08f, maxVoices = 2, priority = 5, unscaled = true };
                case SfxId.Whoosh: return new SfxSettings { volume = 0.28f, pitchVariance = 0.08f, minInterval = 0.04f, maxVoices = 4, priority = 2, variants = 2, maxDistance = 30f };
                case SfxId.EnemyGrowl: return new SfxSettings { volume = 0.58f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 4, priority = 2, variants = 2, maxDistance = 40f };
                case SfxId.WolfHowl: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.6f, maxVoices = 2, priority = 3, spatialBlend = 0.8f, maxDistance = 120f };
                case SfxId.Zap: return new SfxSettings { volume = 0.38f, pitchVariance = 0.08f, minInterval = 0.05f, maxVoices = 3, priority = 4, spatialBlend = 0.8f, variants = 2, maxDistance = 45f };
                case SfxId.Sting: return new SfxSettings { volume = 0.84f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 3, priority = 2, maxDistance = 28f };
                case SfxId.Burrow: return new SfxSettings { volume = 0.63f, pitchVariance = 0.05f, minInterval = 0.3f, maxVoices = 2, priority = 5, spatialBlend = 0.7f, maxDistance = 45f };
                case SfxId.Thunder: return new SfxSettings { volume = 1f, pitchVariance = 0.08f, minInterval = 1f, maxVoices = 2, priority = 6, spatialBlend = 0.3f, maxDistance = 350f };
                case SfxId.GunPistolClose:
                case SfxId.GunRevolverClose:
                case SfxId.GunSmgClose:
                case SfxId.GunRifleClose:
                case SfxId.GunLeverClose:
                case SfxId.GunHuntingClose:
                case SfxId.GunFiftyClose:
                case SfxId.GunShotgunClose:
                case SfxId.GunLmgClose: return new SfxSettings { volume = 0.9f, pitchVariance = 0.025f, maxVoices = 4, priority = 6, spatialBlend = 0f, variants = 3 };
                case SfxId.GunPistolNear:
                case SfxId.GunRevolverNear:
                case SfxId.GunSmgNear:
                case SfxId.GunRifleNear:
                case SfxId.GunLeverNear:
                case SfxId.GunHuntingNear:
                case SfxId.GunFiftyNear:
                case SfxId.GunShotgunNear:
                case SfxId.GunLmgNear: return new SfxSettings { volume = 0.95f, pitchVariance = 0.03f, maxVoices = 4, priority = 5, variants = 3, maxDistance = 1000f };
                case SfxId.GunPistolFar:
                case SfxId.GunRevolverFar:
                case SfxId.GunSmgFar:
                case SfxId.GunRifleFar:
                case SfxId.GunLeverFar:
                case SfxId.GunHuntingFar:
                case SfxId.GunFiftyFar:
                case SfxId.GunShotgunFar:
                case SfxId.GunLmgFar: return new SfxSettings { volume = 1f, pitchVariance = 0.04f, maxVoices = 3, priority = 4, variants = 2, maxDistance = 1000f };
                case SfxId.GunTailSmall:
                case SfxId.GunTailMedium:
                case SfxId.GunTailLarge: return new SfxSettings { volume = 0.55f, pitchVariance = 0.03f, maxVoices = 3, priority = 3, variants = 2, maxDistance = 1000f };
                case SfxId.GunTailFar: return new SfxSettings { volume = 0.8f, pitchVariance = 0.05f, maxVoices = 3, priority = 3, variants = 2, maxDistance = 1000f };
                case SfxId.BulletCrack: return new SfxSettings { volume = 0.95f, pitchVariance = 0.06f, minInterval = 0.05f, maxVoices = 3, priority = 5, variants = 3, maxDistance = 30f };
                case SfxId.BulletWhiz: return new SfxSettings { volume = 0.6f, pitchVariance = 0.08f, minInterval = 0.05f, maxVoices = 3, priority = 4, variants = 3, maxDistance = 25f };
                case SfxId.ImpactDirt:
                case SfxId.ImpactWood:
                case SfxId.ImpactStone: return new SfxSettings { volume = 0.62f, pitchVariance = 0.08f, minInterval = 0.04f, maxVoices = 5, priority = 3, variants = 4, maxDistance = 55f };
                case SfxId.ImpactMetal: return new SfxSettings { volume = 0.5f, pitchVariance = 0.08f, minInterval = 0.04f, maxVoices = 4, priority = 3, variants = 4, maxDistance = 60f };
                case SfxId.ImpactFlesh:
                case SfxId.ImpactCreature: return new SfxSettings { volume = 0.62f, pitchVariance = 0.08f, minInterval = 0.035f, maxVoices = 4, priority = 4, variants = 3, maxDistance = 45f };
                case SfxId.ShellBrass: return new SfxSettings { volume = 0.32f, pitchVariance = 0.07f, minInterval = 0.03f, maxVoices = 4, priority = 1, variants = 4, maxDistance = 18f, throttleRadius = 0.6f };
                case SfxId.ShellHull: return new SfxSettings { volume = 0.36f, pitchVariance = 0.07f, minInterval = 0.05f, maxVoices = 2, priority = 1, variants = 2, maxDistance = 18f, throttleRadius = 0.6f };
                case SfxId.ExplosionFar: return new SfxSettings { volume = 1f, pitchVariance = 0.05f, maxVoices = 3, priority = 5, variants = 2, maxDistance = 1000f };
                case SfxId.Slide: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.15f, maxVoices = 3, priority = 3, variants = 2, maxDistance = 30f };
                case SfxId.BoneBreak: return new SfxSettings { volume = 0.8f, minInterval = 0.2f, maxVoices = 2, priority = 5, maxDistance = 25f };
                case SfxId.BoltOpen:
                case SfxId.BoltClose: return new SfxSettings { volume = 0.62f, pitchVariance = 0.03f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.ElectricArc: return new SfxSettings { volume = 0.5f, pitchVariance = 0.09f, minInterval = 0.035f, maxVoices = 4, priority = 4, maxDistance = 45f };
                case SfxId.FireHit: return new SfxSettings { volume = 0.46f, pitchVariance = 0.08f, minInterval = 0.07f, maxVoices = 3, priority = 3, maxDistance = 45f };
                case SfxId.PlasmaShot: return new SfxSettings { volume = 0.52f, pitchVariance = 0.04f, minInterval = 0.04f, maxVoices = 4, priority = 5, maxDistance = 110f };
                case SfxId.PlasmaBlast: return new SfxSettings { volume = 0.85f, pitchVariance = 0.03f, minInterval = 0.08f, maxVoices = 3, priority = 6, maxDistance = 220f };
                case SfxId.PlasmaHit: return new SfxSettings { volume = 0.55f, pitchVariance = 0.07f, minInterval = 0.04f, maxVoices = 4, priority = 3, maxDistance = 70f };
                case SfxId.PlasmaHum: return new SfxSettings { volume = 0.5f, maxVoices = 2, priority = 4, maxDistance = 30f };
                case SfxId.PlasmaVent: return new SfxSettings { volume = 0.55f, pitchVariance = 0.03f, minInterval = 0.3f, maxVoices = 2, priority = 4, maxDistance = 35f };
                case SfxId.BombHiss:
                case SfxId.BatScreech:
                case SfxId.FrogCroak:
                case SfxId.WarHorn:
                case SfxId.GhostWail:
                case SfxId.BugChitter:
                case SfxId.JarBreak:
                case SfxId.FoxYelp:
                case SfxId.NightOmen: return SfxCreatures.SettingsOf(id);
                case SfxId.SplashBig: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, variants = 2, maxDistance = 55f };
                case SfxId.SwimStroke: return new SfxSettings { volume = 0.5f, pitchVariance = 0.07f, minInterval = 0.12f, maxVoices = 4, priority = 2, variants = 3, maxDistance = 26f };
                case SfxId.DiveStroke: return new SfxSettings { volume = 0.55f, pitchVariance = 0.07f, minInterval = 0.12f, maxVoices = 4, priority = 2, variants = 3, maxDistance = 16f };
                case SfxId.DiveIn: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 2, priority = 3, maxDistance = 28f };
                case SfxId.WaterExit: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 2, priority = 3, maxDistance = 28f };
                case SfxId.Bubbles: return new SfxSettings { volume = 0.42f, pitchVariance = 0.08f, minInterval = 0.3f, maxVoices = 3, priority = 2, variants = 3, maxDistance = 14f };
                case SfxId.WaveBreak: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.8f, maxVoices = 3, priority = 1, variants = 3, maxDistance = 70f };
                case SfxId.SlideWind: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.2f, maxVoices = 2, priority = 3, maxDistance = 20f };
                case SfxId.PoliceSiren: return new SfxSettings { volume = 0.75f, pitchVariance = 0.02f, minInterval = 2f, maxVoices = 2, priority = 6, maxDistance = 420f };
                default: return SfxField.SettingsOf(id);
            }
        }

        public static SfxRecipe RecipeOf(SfxId id, int variant)
        {
            variant = Mathf.Max(0, variant);
            SfxRecipe recipe = Build(id, variant);
            recipe.name = variant > 0 ? "Sfx" + id + variant : "Sfx" + id;
            return recipe;
        }

        static SfxRecipe Build(SfxId id, int variant)
        {
            switch (id)
            {
                case SfxId.PoliceSiren: return PoliceSiren();
                case SfxId.Slide: return SfxMovement.Slide(variant);
                case SfxId.BoneBreak: return SfxMovement.BoneBreak();
                case SfxId.SplashBig: return SfxWater.SplashBig(variant);
                case SfxId.SwimStroke: return SfxWater.Stroke(variant);
                case SfxId.DiveStroke: return SfxWater.DiveStroke(variant);
                case SfxId.DiveIn: return SfxWater.DiveIn();
                case SfxId.WaterExit: return SfxWater.WaterExit();
                case SfxId.Bubbles: return SfxWater.Bubbles(variant);
                case SfxId.WaveBreak: return SfxWater.WaveBreak(variant);
                case SfxId.SlideWind: return SfxMovement.SlideWind();
                case SfxId.Shoot: return Shoot(variant);
                case SfxId.Kill: return Kill(variant);
                case SfxId.Ricochet: return Ricochet();
                case SfxId.EnemyAttack: return EnemyAttack(variant);
                case SfxId.PlayerHurt: return PlayerHurt();
                case SfxId.PlayerDeath: return PlayerDeath();
                case SfxId.Pickup: return Pickup();
                case SfxId.Eat: return Eat();
                case SfxId.LevelUp: return LevelUp();
                case SfxId.UiMove: return UiMove();
                case SfxId.UiConfirm: return UiConfirm();
                case SfxId.NightStart: return NightStart();
                case SfxId.DayStart: return DayStart();
                case SfxId.BossRoar: return BossRoar();
                case SfxId.BossSlam: return BossSlam();
                case SfxId.Victory: return Victory();
                case SfxId.ShootPistol: return ShootPistol(variant);
                case SfxId.ShootSmg: return ShootSmg(variant);
                case SfxId.ShootRifle: return ShootRifle(variant);
                case SfxId.ShootShotgun: return ShootShotgun(variant);
                case SfxId.ShootSniper: return ShootSniper(variant);
                case SfxId.ShootLmg: return ShootLmg(variant);
                case SfxId.ShootBow: return ShootBow(variant);
                case SfxId.Swing: return Swing(variant);
                case SfxId.BuildPlace: return BuildPlace();
                case SfxId.DoorOpen: return DoorOpen();
                case SfxId.DoorLocked: return DoorLocked();
                case SfxId.C4Beep: return C4Beep();
                case SfxId.Coin: return Coin();
                case SfxId.Drink: return Drink();
                case SfxId.Bandage: return Bandage();
                case SfxId.UiOpen: return UiOpen();
                case SfxId.UiClose: return UiClose();
                case SfxId.UiError: return UiError();
                case SfxId.InventoryMove: return InventoryMove(variant);
                case SfxId.BossWarning: return BossWarning();
                case SfxId.BossDeath: return BossDeath();
                case SfxId.ChestOpen: return ChestOpen();
                case SfxId.RelicPickup: return RelicPickup();
                case SfxId.Laser: return Laser();
                case SfxId.Missile: return Missile();
                case SfxId.IceCrack: return IceCrack(variant);
                case SfxId.Spit: return Spit();
                case SfxId.Notify: return Notify();
                case SfxId.Buy: return Buy();
                case SfxId.Whoosh: return Whoosh(variant);
                case SfxId.EnemyGrowl: return EnemyGrowl(variant);
                case SfxId.WolfHowl: return WolfHowl();
                case SfxId.Zap: return Zap(variant);
                case SfxId.Sting: return Sting();
                case SfxId.Burrow: return Burrow();
                case SfxId.Thunder: return Thunder();
                case SfxId.BombHiss:
                case SfxId.BatScreech:
                case SfxId.FrogCroak:
                case SfxId.WarHorn:
                case SfxId.GhostWail:
                case SfxId.BugChitter:
                case SfxId.JarBreak:
                case SfxId.FoxYelp:
                case SfxId.NightOmen: return SfxCreatures.Build(id, variant);
                default:
                    if (id > SfxId.SlideWind) return SfxField.Placeholder(id);
                    throw new System.InvalidOperationException("Gravação ausente em FieldAudio/" + id);
            }
        }

        static SfxRecipe Shoot(int variant)
        {
            float tune = Vary(variant, 0.035f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.004f,
                decay = 0.035f,
                decayPower = 2,
                punch = 0.8f,
                highPass = 2200f,
                lowPass = 14000f,
                lowPassSweep = -10f,
                gain = 0.5f,
                seed = 11 + variant,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 7500f * tune,
                slide = -9f,
                sustain = 0.012f,
                decay = 0.11f,
                decayPower = 2,
                punch = 0.6f,
                lowPass = 5200f,
                lowPassSweep = -14f,
                resonance = 0.25f,
                highPass = 90f,
                drive = 0.7f,
                crushRate = 22050f,
                gain = 0.95f,
                seed = 23 + variant * 7,
            };
            var thump = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 230f * tune,
                slide = -24f,
                minFrequency = 55f,
                sustain = 0.008f,
                decay = 0.075f,
                decayPower = 2,
                punch = 0.5f,
                lowPass = 1600f,
                lowPassSweep = -10f,
                gain = 0.75f,
            };
            return Recipe(crack, body, thump);
        }

        static SfxRecipe Kill(int variant)
        {
            float tune = Vary(variant, 0.07f);
            var pop = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 480f * tune,
                slide = 28f,
                sustain = 0.004f,
                decay = 0.045f,
                decayPower = 2,
                gain = 0.75f,
            };
            var squelch = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 150f * tune,
                slide = -3f,
                vibratoDepth = 0.18f,
                vibratoSpeed = 26f,
                delay = 0.012f,
                sustain = 0.02f,
                decay = 0.15f,
                decayPower = 2,
                lowPass = 2600f,
                lowPassSweep = -15f,
                resonance = 0.7f,
                drive = 0.6f,
                gain = 0.85f,
            };
            var splat = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 5000f * tune,
                slide = -10f,
                sustain = 0.006f,
                decay = 0.11f,
                decayPower = 2,
                lowPass = 2400f,
                lowPassSweep = -9f,
                highPass = 120f,
                gain = 0.55f,
                seed = 61 + variant * 3,
            };
            return Recipe(pop, squelch, splat);
        }

        static SfxRecipe Ricochet()
        {
            var zing = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 2500f,
                slide = -3.2f,
                duty = 0.2f,
                dutySweep = 1f,
                vibratoDepth = 0.02f,
                vibratoSpeed = 40f,
                attack = 0.003f,
                sustain = 0.05f,
                decay = 0.24f,
                decayPower = 2,
                lowPass = 9000f,
                highPass = 500f,
                gain = 0.4f,
            };
            var shimmer = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 3700f,
                slide = -3.6f,
                vibratoDepth = 0.015f,
                vibratoSpeed = 33f,
                attack = 0.003f,
                sustain = 0.05f,
                decay = 0.24f,
                decayPower = 2,
                gain = 0.32f,
            };
            var tick = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.002f,
                decay = 0.018f,
                decayPower = 2,
                highPass = 3500f,
                gain = 0.45f,
                seed = 71,
            };
            return Recipe(zing, shimmer, tick);
        }

        static SfxRecipe EnemyAttack(int variant)
        {
            float tune = Vary(variant, 0.08f);
            var growl = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 92f * tune,
                slide = 1.2f,
                vibratoDepth = 0.12f,
                vibratoSpeed = 21f,
                attack = 0.03f,
                sustain = 0.07f,
                decay = 0.06f,
                lowPass = 950f,
                lowPassSweep = 3f,
                resonance = 0.5f,
                drive = 1.2f,
                gain = 0.6f,
            };
            var bite = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 8500f * tune,
                slide = -14f,
                delay = 0.13f,
                sustain = 0.006f,
                decay = 0.075f,
                decayPower = 2,
                punch = 0.8f,
                lowPass = 4200f,
                lowPassSweep = -12f,
                highPass = 150f,
                gain = 0.8f,
                seed = 91 + variant * 7,
            };
            var jaw = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 320f * tune,
                slide = -26f,
                delay = 0.13f,
                sustain = 0.005f,
                decay = 0.06f,
                decayPower = 2,
                lowPass = 1600f,
                gain = 0.6f,
            };
            return Recipe(growl, bite, jaw);
        }

        static SfxRecipe PlayerHurt()
        {
            var crunch = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 3600f,
                slide = -6f,
                sustain = 0.02f,
                decay = 0.16f,
                decayPower = 2,
                punch = 0.8f,
                lowPass = 2600f,
                lowPassSweep = -6f,
                drive = 1.5f,
                crushRate = 8000f,
                crushBits = 6,
                gain = 0.9f,
                seed = 101,
            };
            var thud = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 230f,
                slide = -10f,
                minFrequency = 50f,
                duty = 0.45f,
                sustain = 0.02f,
                decay = 0.16f,
                decayPower = 2,
                lowPass = 1300f,
                gain = 0.7f,
            };
            var grunt = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 165f,
                slide = -2f,
                vibratoDepth = 0.1f,
                vibratoSpeed = 33f,
                attack = 0.005f,
                sustain = 0.03f,
                decay = 0.11f,
                lowPass = 900f,
                resonance = 0.3f,
                gain = 0.35f,
            };
            return Recipe(crunch, thud, grunt);
        }

        static SfxRecipe PlayerDeath()
        {
            var lead = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = c5,
                slide = -1.6f,
                duty = 0.5f,
                dutySweep = -0.35f,
                vibratoDepth = 0.035f,
                vibratoSpeed = 7f,
                attack = 0.01f,
                sustain = 0.35f,
                decay = 0.5f,
                lowPass = 4200f,
                lowPassSweep = -1.8f,
                gain = 0.55f,
            };
            SfxLayer low = lead.Clone();
            low.wave = SfxWave.Triangle;
            low.frequency = c5 * 0.5f;
            low.lowPass = 0f;
            low.gain = 0.7f;
            var impact = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 3200f,
                slide = -3f,
                sustain = 0.03f,
                decay = 0.25f,
                decayPower = 2,
                lowPass = 1600f,
                crushBits = 6,
                gain = 0.45f,
                seed = 111,
            };
            return Echo(Recipe(lead, low, impact), 0.13f, 0.3f, 0.5f, 0.3f);
        }

        static SfxRecipe Pickup()
        {
            var blip = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 1050f,
                slide = 4f,
                duty = 0.25f,
                arpeggioTime = 0.026f,
                arpeggioMultiplier = 1.5f,
                sustain = 0.026f,
                decay = 0.04f,
                decayPower = 2,
                lowPass = 9000f,
                gain = 0.5f,
            };
            SfxLayer sparkle = blip.Clone();
            sparkle.wave = SfxWave.Sine;
            sparkle.frequency = 2100f;
            sparkle.decay = 0.045f;
            sparkle.lowPass = 0f;
            sparkle.gain = 0.35f;
            return Recipe(blip, sparkle);
        }

        static SfxRecipe Eat()
        {
            var layers = new List<SfxLayer>();
            AddCrunch(layers, 0f, 1f, 121);
            AddCrunch(layers, 0.17f, 0.85f, 122);
            return Recipe(layers);
        }

        static SfxRecipe LevelUp()
        {
            var lead = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.375f,
                attack = 0.003f,
                sustain = 0.035f,
                decay = 0.11f,
                decayPower = 2,
                lowPass = 8000f,
                gain = 0.45f,
            };
            var sparkle = new SfxLayer
            {
                wave = SfxWave.Sine,
                attack = 0.003f,
                sustain = 0.035f,
                decay = 0.12f,
                decayPower = 2,
                gain = 0.22f,
            };
            float[] notes = { c5, e5, g5, c6 };
            var layers = new List<SfxLayer>();
            for (int i = 0; i < notes.Length; i++)
            {
                SfxLayer note = Note(lead, notes[i], i * 0.07f);
                SfxLayer shine = Note(sparkle, notes[i] * 2f, i * 0.07f);
                if (i == notes.Length - 1)
                {
                    note.sustain = 0.08f;
                    note.decay = 0.28f;
                    note.vibratoDepth = 0.018f;
                    note.vibratoSpeed = 7f;
                    shine.sustain = 0.08f;
                    shine.decay = 0.3f;
                }
                layers.Add(note);
                layers.Add(shine);
            }
            return Echo(Recipe(layers), 0.09f, 0.25f, 0.5f, 0.25f);
        }

        static SfxRecipe UiMove()
        {
            var tick = new SfxLayer
            {
                wave = SfxWave.Triangle,
                frequency = 1250f,
                sustain = 0.004f,
                decay = 0.03f,
                decayPower = 2,
                gain = 0.7f,
            };
            var click = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.001f,
                decay = 0.006f,
                highPass = 4000f,
                gain = 0.2f,
                seed = 131,
            };
            return Recipe(tick, click);
        }

        static SfxRecipe UiConfirm()
        {
            var lead = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.25f,
                attack = 0.002f,
                sustain = 0.03f,
                decay = 0.08f,
                decayPower = 2,
                lowPass = 7000f,
                gain = 0.45f,
            };
            var shine = new SfxLayer
            {
                wave = SfxWave.Sine,
                attack = 0.002f,
                sustain = 0.03f,
                decay = 0.08f,
                decayPower = 2,
                gain = 0.2f,
            };
            SfxLayer second = Note(lead, c6, 0.075f);
            second.sustain = 0.05f;
            second.decay = 0.16f;
            SfxLayer secondShine = Note(shine, c6 * 2f, 0.075f);
            secondShine.sustain = 0.05f;
            secondShine.decay = 0.16f;
            return Recipe(Note(lead, g5, 0f), Note(shine, g5 * 2f, 0f), second, secondShine);
        }

        static SfxRecipe NightStart()
        {
            var horn = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = g2,
                slide = -0.1f,
                vibratoDepth = 0.012f,
                vibratoSpeed = 5f,
                attack = 0.14f,
                sustain = 0.5f,
                decay = 0.45f,
                lowPass = 560f,
                lowPassSweep = 1.2f,
                resonance = 0.35f,
                drive = 0.8f,
                gain = 0.55f,
            };
            SfxLayer detuned = horn.Clone();
            detuned.frequency = g2 * 1.0116f;
            detuned.vibratoSpeed = 4.3f;
            detuned.gain = 0.5f;
            SfxLayer fifth = horn.Clone();
            fifth.frequency = g2 * 1.4983f;
            fifth.attack = 0.2f;
            fifth.lowPass = 500f;
            fifth.gain = 0.3f;
            SfxLayer third = horn.Clone();
            third.frequency = g2 * 1.1892f;
            third.delay = 0.3f;
            third.attack = 0.15f;
            third.sustain = 0.3f;
            third.lowPass = 650f;
            third.gain = 0.22f;
            var sub = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = g2 * 0.5f,
                attack = 0.12f,
                sustain = 0.5f,
                decay = 0.45f,
                lowPass = 260f,
                gain = 0.3f,
            };
            SfxRecipe recipe = Echo(Recipe(horn, detuned, fifth, third, sub), 0.19f, 0.3f, 0.55f, 0.55f);
            recipe.drive = 0.6f;
            return recipe;
        }

        static SfxRecipe DayStart()
        {
            var voice = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.3f,
                attack = 0.004f,
                sustain = 0.045f,
                decay = 0.04f,
                lowPass = 9000f,
                gain = 0.45f,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Triangle,
                attack = 0.004f,
                sustain = 0.045f,
                decay = 0.04f,
                gain = 0.35f,
            };
            float[] pitches = { 660f, 880f, 1108f };
            float[] slides = { 2.5f, 1.5f, 1f };
            var layers = new List<SfxLayer>();
            for (int i = 0; i < pitches.Length; i++)
            {
                SfxLayer syllable = Note(voice, pitches[i], i * 0.1f);
                syllable.slide = slides[i];
                SfxLayer under = Note(body, pitches[i] * 0.5f, i * 0.1f);
                under.slide = slides[i];
                layers.Add(syllable);
                layers.Add(under);
            }
            SfxLayer crow = Note(voice, 1245f, 0.32f);
            crow.slide = -1f;
            crow.slideAccel = -1.5f;
            crow.dutySweep = -0.3f;
            crow.vibratoDepth = 0.028f;
            crow.vibratoSpeed = 9f;
            crow.attack = 0.01f;
            crow.sustain = 0.24f;
            crow.decay = 0.22f;
            SfxLayer crowBody = crow.Clone();
            crowBody.wave = SfxWave.Triangle;
            crowBody.frequency = 1245f * 0.5f;
            crowBody.lowPass = 0f;
            crowBody.gain = 0.35f;
            layers.Add(crow);
            layers.Add(crowBody);
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 2490f,
                delay = 0.32f,
                attack = 0.002f,
                sustain = 0.02f,
                decay = 0.4f,
                decayPower = 2,
                gain = 0.15f,
            });
            return Echo(Recipe(layers), 0.11f, 0.25f, 0.4f, 0.3f);
        }

        static SfxRecipe BossRoar()
        {
            var roar = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 72f,
                slide = 1.6f,
                slideAccel = -3.2f,
                vibratoDepth = 0.07f,
                vibratoSpeed = 13f,
                attack = 0.08f,
                sustain = 0.6f,
                decay = 0.55f,
                lowPass = 2200f,
                lowPassSweep = -0.6f,
                resonance = 0.4f,
                drive = 2.5f,
                crushBits = 7,
                gain = 0.8f,
            };
            SfxLayer sub = roar.Clone();
            sub.wave = SfxWave.Square;
            sub.frequency = 36f;
            sub.minFrequency = 25f;
            sub.duty = 0.3f;
            sub.drive = 1.5f;
            sub.lowPass = 450f;
            sub.lowPassSweep = 0f;
            sub.resonance = 0f;
            sub.crushBits = 0;
            sub.gain = 0.4f;
            var breath = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 2800f,
                slide = 1.6f,
                slideAccel = -3.2f,
                attack = 0.12f,
                sustain = 0.55f,
                decay = 0.55f,
                lowPass = 2200f,
                highPass = 200f,
                crushRate = 7000f,
                gain = 0.5f,
                seed = 171,
            };
            SfxRecipe recipe = Echo(Recipe(roar, sub, breath), 0.21f, 0.25f, 0.5f, 0.5f);
            recipe.drive = 0.4f;
            return recipe;
        }

        static SfxRecipe BossSlam()
        {
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.006f,
                decay = 0.07f,
                decayPower = 2,
                punch = 0.7f,
                highPass = 900f,
                gain = 0.5f,
                seed = 181,
            };
            var sub = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 85f,
                slide = -2.4f,
                minFrequency = 30f,
                sustain = 0.06f,
                decay = 0.62f,
                decayPower = 2,
                drive = 1.2f,
                gain = 1f,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 2600f,
                slide = -2f,
                sustain = 0.05f,
                decay = 0.6f,
                decayPower = 2,
                punch = 0.8f,
                lowPass = 2400f,
                lowPassSweep = -5f,
                drive = 1f,
                crushRate = 8000f,
                crushBits = 7,
                gain = 0.8f,
                seed = 182,
            };
            var debris = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 5500f,
                slide = -10f,
                repeatTime = 0.045f,
                delay = 0.06f,
                attack = 0.02f,
                sustain = 0.08f,
                decay = 0.4f,
                lowPass = 3500f,
                highPass = 600f,
                gain = 0.22f,
                seed = 183,
            };
            return Echo(Recipe(crack, sub, body, debris), 0.15f, 0.35f, 0.55f, 0.4f);
        }

        static SfxRecipe Victory()
        {
            var lead = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.4f,
                attack = 0.004f,
                sustain = 0.06f,
                decay = 0.06f,
                decayPower = 2,
                lowPass = 7500f,
                gain = 0.45f,
            };
            var bass = new SfxLayer
            {
                wave = SfxWave.Triangle,
                attack = 0.005f,
                sustain = 0.25f,
                decay = 0.1f,
                gain = 0.5f,
            };
            var layers = new List<SfxLayer>
            {
                Note(lead, g4, 0f),
                Note(lead, c5, 0.12f),
                Note(lead, e5, 0.24f),
                Note(lead, g5, 0.36f),
                Note(lead, e5, 0.52f),
                Note(lead, g5, 0.62f),
                Note(bass, c3, 0f),
                Note(bass, g3, 0.36f),
            };
            layers[3].sustain = 0.1f;
            SfxLayer finale = Note(lead, c6, 0.72f);
            finale.sustain = 0.32f;
            finale.decay = 0.38f;
            finale.decayPower = 1;
            finale.vibratoDepth = 0.02f;
            finale.vibratoSpeed = 6.5f;
            finale.dutySweep = -0.25f;
            SfxLayer harmony = finale.Clone();
            harmony.frequency = e5;
            harmony.duty = 0.25f;
            harmony.gain = 0.3f;
            SfxLayer sparkle = finale.Clone();
            sparkle.wave = SfxWave.Sine;
            sparkle.frequency = c6 * 2f;
            sparkle.lowPass = 0f;
            sparkle.gain = 0.18f;
            SfxLayer root = Note(bass, c3, 0.72f);
            root.sustain = 0.35f;
            root.decay = 0.35f;
            layers.Add(finale);
            layers.Add(harmony);
            layers.Add(sparkle);
            layers.Add(root);
            return Echo(Recipe(layers), 0.12f, 0.28f, 0.45f, 0.3f);
        }

        static SfxRecipe ShootPistol(int variant)
        {
            float tune = Vary(variant, 0.04f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.003f,
                decay = 0.03f,
                decayPower = 2,
                punch = 1f,
                highPass = 3000f,
                gain = 0.6f,
                seed = 201 + variant,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 9000f * tune,
                slide = -12f,
                sustain = 0.008f,
                decay = 0.07f,
                decayPower = 2,
                punch = 0.6f,
                lowPass = 6500f,
                lowPassSweep = -16f,
                resonance = 0.3f,
                highPass = 150f,
                drive = 0.6f,
                gain = 0.85f,
                seed = 211 + variant * 7,
            };
            var snap = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 420f * tune,
                slide = -30f,
                minFrequency = 90f,
                duty = 0.4f,
                sustain = 0.004f,
                decay = 0.05f,
                decayPower = 2,
                punch = 0.5f,
                lowPass = 2600f,
                lowPassSweep = -12f,
                gain = 0.6f,
            };
            return Echo(Recipe(crack, body, snap), 0.045f, 0.18f, 0.6f, 0.06f);
        }

        static SfxRecipe ShootSmg(int variant)
        {
            float tune = Vary(variant, 0.05f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.002f,
                decay = 0.022f,
                decayPower = 2,
                punch = 0.8f,
                highPass = 3500f,
                gain = 0.5f,
                seed = 221 + variant,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 11000f * tune,
                slide = -14f,
                sustain = 0.005f,
                decay = 0.05f,
                decayPower = 2,
                punch = 0.5f,
                lowPass = 5000f,
                lowPassSweep = -18f,
                highPass = 250f,
                drive = 0.5f,
                crushRate = 18000f,
                gain = 0.8f,
                seed = 231 + variant * 5,
            };
            var tick = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 620f * tune,
                slide = -26f,
                duty = 0.3f,
                sustain = 0.003f,
                decay = 0.035f,
                decayPower = 2,
                lowPass = 3000f,
                gain = 0.5f,
            };
            var rattle = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                delay = 0.03f,
                sustain = 0.001f,
                decay = 0.012f,
                decayPower = 2,
                highPass = 4500f,
                gain = 0.18f,
                seed = 237 + variant,
            };
            return Recipe(crack, body, tick, rattle);
        }

        static SfxRecipe ShootRifle(int variant)
        {
            float tune = Vary(variant, 0.035f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.004f,
                decay = 0.04f,
                decayPower = 2,
                punch = 1f,
                highPass = 2500f,
                lowPass = 15000f,
                lowPassSweep = -8f,
                gain = 0.6f,
                seed = 241 + variant,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 7000f * tune,
                slide = -8f,
                sustain = 0.012f,
                decay = 0.12f,
                decayPower = 2,
                punch = 0.7f,
                lowPass = 5000f,
                lowPassSweep = -12f,
                resonance = 0.25f,
                highPass = 100f,
                drive = 0.8f,
                crushRate = 22050f,
                gain = 1f,
                seed = 251 + variant * 7,
            };
            var thump = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 200f * tune,
                slide = -22f,
                minFrequency = 50f,
                sustain = 0.01f,
                decay = 0.085f,
                decayPower = 2,
                punch = 0.5f,
                lowPass = 1400f,
                lowPassSweep = -10f,
                gain = 0.8f,
            };
            var crackle = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 3000f,
                delay = 0.02f,
                sustain = 0.01f,
                decay = 0.08f,
                decayPower = 2,
                lowPass = 2000f,
                highPass = 300f,
                gain = 0.2f,
                seed = 259 + variant,
            };
            return Echo(Recipe(crack, body, thump, crackle), 0.06f, 0.22f, 0.55f, 0.12f);
        }

        static SfxRecipe ShootShotgun(int variant)
        {
            float tune = Vary(variant, 0.04f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.006f,
                decay = 0.05f,
                decayPower = 2,
                punch = 0.8f,
                highPass = 1500f,
                gain = 0.55f,
                seed = 261 + variant,
            };
            var blast = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 5000f * tune,
                slide = -4f,
                attack = 0.001f,
                sustain = 0.03f,
                decay = 0.26f,
                decayPower = 2,
                punch = 0.8f,
                lowPass = 4200f,
                lowPassSweep = -6f,
                resonance = 0.2f,
                highPass = 60f,
                drive = 1f,
                crushRate = 14000f,
                gain = 1f,
                seed = 263 + variant * 5,
            };
            var boom = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 110f * tune,
                slide = -5f,
                minFrequency = 40f,
                sustain = 0.02f,
                decay = 0.22f,
                decayPower = 2,
                drive = 0.8f,
                gain = 1f,
            };
            var pellets = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 9000f,
                slide = -10f,
                repeatTime = 0.018f,
                delay = 0.004f,
                sustain = 0.02f,
                decay = 0.08f,
                highPass = 1800f,
                lowPass = 7000f,
                gain = 0.25f,
                seed = 267 + variant,
            };
            return Echo(Recipe(crack, blast, boom, pellets), 0.08f, 0.25f, 0.6f, 0.2f);
        }

        static SfxRecipe ShootSniper(int variant)
        {
            float tune = Vary(variant, 0.03f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.005f,
                decay = 0.05f,
                decayPower = 2,
                punch = 1.2f,
                highPass = 2000f,
                gain = 0.7f,
                seed = 271 + variant,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 6000f * tune,
                slide = -5f,
                sustain = 0.02f,
                decay = 0.2f,
                decayPower = 2,
                punch = 0.8f,
                lowPass = 5500f,
                lowPassSweep = -9f,
                resonance = 0.2f,
                highPass = 70f,
                drive = 1f,
                crushRate = 20000f,
                gain = 1f,
                seed = 273 + variant * 7,
            };
            var boom = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 95f * tune,
                slide = -3.5f,
                minFrequency = 35f,
                sustain = 0.03f,
                decay = 0.3f,
                decayPower = 2,
                drive = 0.7f,
                gain = 0.9f,
            };
            var roll = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 1500f,
                slide = -1f,
                delay = 0.05f,
                attack = 0.04f,
                sustain = 0.1f,
                decay = 0.55f,
                lowPass = 900f,
                lowPassSweep = -2f,
                highPass = 60f,
                gain = 0.4f,
                seed = 277 + variant,
            };
            return Echo(Recipe(crack, body, boom, roll), 0.14f, 0.35f, 0.6f, 0.35f);
        }

        static SfxRecipe ShootLmg(int variant)
        {
            float tune = Vary(variant, 0.04f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.004f,
                decay = 0.032f,
                decayPower = 2,
                punch = 0.8f,
                highPass = 2200f,
                gain = 0.5f,
                seed = 281 + variant,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 5500f * tune,
                slide = -9f,
                sustain = 0.012f,
                decay = 0.1f,
                decayPower = 2,
                punch = 0.7f,
                lowPass = 4000f,
                lowPassSweep = -12f,
                resonance = 0.3f,
                highPass = 80f,
                drive = 1f,
                crushRate = 16000f,
                gain = 1f,
                seed = 283 + variant * 7,
            };
            var thump = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 160f * tune,
                slide = -18f,
                minFrequency = 45f,
                duty = 0.45f,
                sustain = 0.012f,
                decay = 0.09f,
                decayPower = 2,
                punch = 0.6f,
                lowPass = 1100f,
                gain = 0.9f,
            };
            var link = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 1400f * tune,
                slide = -6f,
                duty = 0.25f,
                delay = 0.018f,
                sustain = 0.002f,
                decay = 0.03f,
                decayPower = 2,
                lowPass = 5000f,
                highPass = 800f,
                gain = 0.2f,
            };
            return Echo(Recipe(crack, body, thump, link), 0.05f, 0.18f, 0.6f, 0.07f);
        }

        static SfxRecipe ShootBow(int variant)
        {
            float tune = Vary(variant, 0.05f);
            var stringTone = new SfxLayer
            {
                wave = SfxWave.Triangle,
                frequency = 220f * tune,
                slide = -0.6f,
                vibratoDepth = 0.025f,
                vibratoSpeed = 28f,
                attack = 0.001f,
                sustain = 0.01f,
                decay = 0.3f,
                decayPower = 2,
                gain = 0.8f,
            };
            var harmonic = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 440f * tune,
                slide = -0.6f,
                attack = 0.001f,
                sustain = 0.005f,
                decay = 0.14f,
                decayPower = 2,
                lowPass = 2500f,
                lowPassSweep = -6f,
                resonance = 0.5f,
                gain = 0.35f,
            };
            var pluck = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.002f,
                decay = 0.012f,
                highPass = 2000f,
                gain = 0.35f,
                seed = 291 + variant,
            };
            var air = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 9000f,
                delay = 0.02f,
                attack = 0.03f,
                sustain = 0.01f,
                decay = 0.1f,
                highPass = 1800f,
                lowPass = 5000f,
                lowPassSweep = -6f,
                gain = 0.2f,
                seed = 293 + variant,
            };
            return Recipe(stringTone, harmonic, pluck, air);
        }

        static SfxRecipe Swing(int variant)
        {
            float tune = Vary(variant, 0.1f);
            var rise = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                attack = 0.07f,
                sustain = 0.02f,
                decay = 0.1f,
                lowPass = 800f * tune,
                lowPassSweep = 10f,
                resonance = 0.45f,
                highPass = 300f,
                gain = 0.9f,
                seed = 311 + variant,
            };
            var fall = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                delay = 0.08f,
                attack = 0.01f,
                sustain = 0.02f,
                decay = 0.1f,
                decayPower = 2,
                lowPass = 2600f * tune,
                lowPassSweep = -10f,
                resonance = 0.45f,
                highPass = 400f,
                gain = 0.7f,
                seed = 313 + variant,
            };
            return Recipe(rise, fall);
        }

        static SfxRecipe BuildPlace()
        {
            var layers = new List<SfxLayer>
            {
                new SfxLayer
                {
                    wave = SfxWave.Sine,
                    frequency = 140f,
                    slide = -6f,
                    minFrequency = 55f,
                    sustain = 0.01f,
                    decay = 0.12f,
                    decayPower = 2,
                    drive = 0.6f,
                    gain = 1f,
                },
                new SfxLayer
                {
                    wave = SfxWave.Square,
                    frequency = 300f,
                    slide = -8f,
                    sustain = 0.005f,
                    decay = 0.07f,
                    decayPower = 2,
                    lowPass = 1000f,
                    resonance = 0.5f,
                    gain = 0.6f,
                },
                new SfxLayer
                {
                    wave = SfxWave.Noise,
                    frequency = 4000f,
                    slide = -4f,
                    sustain = 0.01f,
                    decay = 0.09f,
                    decayPower = 2,
                    lowPass = 2200f,
                    highPass = 150f,
                    gain = 0.45f,
                    seed = 361,
                },
            };
            AddClick(layers, 0.07f, 0.7f, 362, 0.5f);
            AddClick(layers, 0.12f, 0.9f, 363, 0.35f);
            return Recipe(layers);
        }

        static SfxRecipe DoorOpen()
        {
            var layers = new List<SfxLayer>();
            AddClick(layers, 0f, 0.9f, 381, 0.8f);
            layers.Add(Creak(0.04f, 55f, 0.8f, 0.22f, 0.8f));
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 380f,
                slide = 0.7f,
                vibratoDepth = 0.03f,
                vibratoSpeed = 11f,
                delay = 0.04f,
                attack = 0.04f,
                sustain = 0.22f,
                decay = 0.1f,
                lowPass = 1600f,
                resonance = 0.6f,
                gain = 0.25f,
            });
            return Recipe(layers);
        }

        static SfxRecipe DoorLocked()
        {
            var layers = new List<SfxLayer>();
            float[] times = { 0f, 0.07f, 0.14f };
            float[] pitches = { 1.1f, 0.95f, 1.05f };
            for (int i = 0; i < times.Length; i++)
            {
                AddClick(layers, times[i], pitches[i], 401 + i, i == 1 ? 0.8f : 1f);
                layers.Add(new SfxLayer
                {
                    wave = SfxWave.Square,
                    frequency = 180f * pitches[i],
                    slide = -10f,
                    delay = times[i],
                    sustain = 0.004f,
                    decay = 0.05f,
                    decayPower = 2,
                    lowPass = 900f,
                    gain = 0.5f,
                });
            }
            return Recipe(layers);
        }

        static SfxRecipe C4Beep()
        {
            var beep = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = c7,
                attack = 0.001f,
                sustain = 0.05f,
                decay = 0.02f,
                lowPass = 7000f,
                gain = 0.5f,
            };
            var shine = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = c7 * 2f,
                attack = 0.001f,
                sustain = 0.04f,
                decay = 0.02f,
                gain = 0.2f,
            };
            return Recipe(beep, shine);
        }

        static SfxRecipe Coin()
        {
            var blip = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = b5,
                arpeggioTime = 0.06f,
                arpeggioMultiplier = e6 / b5,
                attack = 0.001f,
                sustain = 0.07f,
                decay = 0.25f,
                decayPower = 2,
                lowPass = 9000f,
                gain = 0.5f,
            };
            SfxLayer shine = blip.Clone();
            shine.wave = SfxWave.Sine;
            shine.frequency = b5 * 2f;
            shine.lowPass = 0f;
            shine.gain = 0.25f;
            return Recipe(blip, shine);
        }

        static SfxRecipe Drink()
        {
            var layers = new List<SfxLayer>();
            float[] pitches = { 1f, 0.9f, 0.95f };
            for (int i = 0; i < pitches.Length; i++)
            {
                float delay = i * 0.16f;
                layers.Add(new SfxLayer
                {
                    wave = SfxWave.Sine,
                    frequency = 300f * pitches[i],
                    slide = 14f,
                    delay = delay,
                    sustain = 0.01f,
                    decay = 0.05f,
                    decayPower = 2,
                    gain = 0.8f,
                });
                layers.Add(new SfxLayer
                {
                    wave = SfxWave.Noise,
                    frequency = 1500f,
                    delay = delay,
                    sustain = 0.01f,
                    decay = 0.04f,
                    lowPass = 900f * pitches[i],
                    resonance = 0.6f,
                    gain = 0.3f,
                    seed = 421 + i,
                });
            }
            return Recipe(layers);
        }

        static SfxRecipe Bandage()
        {
            var rip = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 12000f,
                slide = -200f,
                minFrequency = 800f,
                repeatTime = 0.014f,
                attack = 0.02f,
                sustain = 0.14f,
                decay = 0.04f,
                highPass = 2500f,
                lowPass = 8000f,
                gain = 0.8f,
                seed = 431,
            };
            SfxLayer second = rip.Clone();
            second.delay = 0.28f;
            second.repeatTime = 0.011f;
            second.sustain = 0.08f;
            second.gain = 0.65f;
            second.seed = 432;
            var pat = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 3000f,
                delay = 0.45f,
                sustain = 0.005f,
                decay = 0.05f,
                decayPower = 2,
                lowPass = 1200f,
                gain = 0.6f,
                seed = 433,
            };
            return Recipe(rip, second, pat);
        }

        static SfxRecipe UiOpen()
        {
            var lead = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.25f,
                attack = 0.002f,
                sustain = 0.02f,
                decay = 0.06f,
                decayPower = 2,
                lowPass = 6000f,
                gain = 0.4f,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Triangle,
                attack = 0.002f,
                sustain = 0.02f,
                decay = 0.06f,
                decayPower = 2,
                gain = 0.45f,
            };
            return Recipe(Note(lead, e5, 0f), Note(body, e5, 0f), Note(lead, a5, 0.05f), Note(body, a5, 0.05f));
        }

        static SfxRecipe UiClose()
        {
            var lead = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.25f,
                attack = 0.002f,
                sustain = 0.02f,
                decay = 0.06f,
                decayPower = 2,
                lowPass = 5000f,
                gain = 0.4f,
            };
            var body = new SfxLayer
            {
                wave = SfxWave.Triangle,
                attack = 0.002f,
                sustain = 0.02f,
                decay = 0.06f,
                decayPower = 2,
                gain = 0.45f,
            };
            return Recipe(Note(lead, a5, 0f), Note(body, a5, 0f), Note(lead, e5, 0.05f), Note(body, e5, 0.05f));
        }

        static SfxRecipe UiError()
        {
            var buzz = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.35f,
                attack = 0.002f,
                sustain = 0.05f,
                decay = 0.05f,
                lowPass = 1800f,
                gain = 0.5f,
            };
            var under = new SfxLayer
            {
                wave = SfxWave.Saw,
                attack = 0.002f,
                sustain = 0.05f,
                decay = 0.05f,
                lowPass = 900f,
                gain = 0.3f,
            };
            return Recipe(Note(buzz, 220f, 0f), Note(under, 110f, 0f), Note(buzz, 165f, 0.09f), Note(under, 82.5f, 0.09f));
        }

        static SfxRecipe InventoryMove(int variant)
        {
            float tune = Vary(variant, 0.08f);
            var cloth = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 3000f * tune,
                slide = -6f,
                sustain = 0.004f,
                decay = 0.04f,
                decayPower = 2,
                lowPass = 1800f,
                highPass = 150f,
                gain = 0.8f,
                seed = 441 + variant,
            };
            var tick = new SfxLayer
            {
                wave = SfxWave.Triangle,
                frequency = 700f * tune,
                slide = -10f,
                sustain = 0.003f,
                decay = 0.03f,
                decayPower = 2,
                gain = 0.4f,
            };
            return Recipe(cloth, tick);
        }

        static SfxRecipe PoliceSiren()
        {
            var wail = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 760f,
                vibratoDepth = 0.36f,
                vibratoSpeed = 0.42f,
                attack = 0.7f,
                sustain = 4.4f,
                decay = 1.6f,
                lowPass = 1500f,
                resonance = 0.25f,
                gain = 0.42f
            };
            SfxLayer body = wail.Clone();
            body.wave = SfxWave.Triangle;
            body.frequency = 757f;
            body.gain = 0.5f;
            SfxLayer high = wail.Clone();
            high.wave = SfxWave.Sine;
            high.frequency = 1520f;
            high.gain = 0.12f;
            return Echo(Recipe(wail, body, high), 0.31f, 0.38f, 0.6f, 1.2f);
        }

        static SfxRecipe BossWarning()
        {
            var horn = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = e2,
                vibratoDepth = 0.015f,
                vibratoSpeed = 4.5f,
                attack = 0.25f,
                sustain = 0.6f,
                decay = 0.5f,
                lowPass = 700f,
                lowPassSweep = 1.5f,
                resonance = 0.4f,
                drive = 0.8f,
                gain = 0.6f,
            };
            SfxLayer detuned = horn.Clone();
            detuned.frequency = e2 * 1.012f;
            detuned.vibratoSpeed = 3.7f;
            detuned.gain = 0.5f;
            SfxLayer fifth = horn.Clone();
            fifth.frequency = e2 * 1.4983f;
            fifth.attack = 0.3f;
            fifth.gain = 0.3f;
            var siren = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 220f,
                slide = 0.8f,
                vibratoDepth = 0.02f,
                vibratoSpeed = 6f,
                delay = 0.2f,
                attack = 0.3f,
                sustain = 0.5f,
                decay = 0.4f,
                lowPass = 1200f,
                resonance = 0.3f,
                gain = 0.22f,
            };
            var drum = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 90f,
                slide = -3f,
                minFrequency = 35f,
                sustain = 0.04f,
                decay = 0.5f,
                decayPower = 2,
                drive = 1f,
                gain = 0.6f,
            };
            SfxRecipe recipe = Echo(Recipe(horn, detuned, fifth, siren, drum), 0.2f, 0.35f, 0.55f, 0.5f);
            recipe.drive = 0.8f;
            return recipe;
        }

        static SfxRecipe BossDeath()
        {
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.01f,
                decay = 0.1f,
                decayPower = 2,
                punch = 0.8f,
                highPass = 900f,
                gain = 0.5f,
                seed = 461,
            };
            var blast = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 3500f,
                slide = -1.5f,
                attack = 0.003f,
                sustain = 0.15f,
                decay = 0.9f,
                decayPower = 2,
                punch = 0.7f,
                lowPass = 4500f,
                lowPassSweep = -2.5f,
                resonance = 0.2f,
                drive = 1f,
                crushRate = 12000f,
                crushBits = 8,
                gain = 1f,
                seed = 462,
            };
            var roar = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 140f,
                slide = -1.2f,
                vibratoDepth = 0.08f,
                vibratoSpeed = 11f,
                delay = 0.05f,
                attack = 0.05f,
                sustain = 0.5f,
                decay = 0.8f,
                lowPass = 1800f,
                lowPassSweep = -1f,
                resonance = 0.4f,
                drive = 2.5f,
                gain = 0.55f,
            };
            var sub = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 70f,
                slide = -1f,
                minFrequency = 28f,
                sustain = 0.2f,
                decay = 1f,
                decayPower = 2,
                drive = 0.8f,
                gain = 0.9f,
            };
            var debris = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 6000f,
                slide = -10f,
                repeatTime = 0.06f,
                delay = 0.2f,
                attack = 0.05f,
                sustain = 0.4f,
                decay = 0.6f,
                lowPass = 3500f,
                highPass = 500f,
                gain = 0.25f,
                seed = 463,
            };
            SfxRecipe recipe = Echo(Recipe(crack, blast, roar, sub, debris), 0.2f, 0.4f, 0.55f, 0.5f);
            recipe.drive = 0.4f;
            return recipe;
        }

        static SfxRecipe ChestOpen()
        {
            var layers = new List<SfxLayer>();
            AddClick(layers, 0f, 0.8f, 471, 1f);
            layers.Add(Creak(0.05f, 60f, 1f, 0.15f, 0.7f));
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 130f,
                slide = -6f,
                delay = 0.25f,
                sustain = 0.008f,
                decay = 0.1f,
                decayPower = 2,
                gain = 0.7f,
            });
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = g6,
                arpeggioTime = 0.04f,
                arpeggioMultiplier = 1.26f,
                delay = 0.27f,
                sustain = 0.04f,
                decay = 0.2f,
                decayPower = 2,
                gain = 0.18f,
            });
            return Recipe(layers);
        }

        static SfxRecipe RelicPickup()
        {
            var lead = new SfxLayer
            {
                wave = SfxWave.Square,
                duty = 0.25f,
                attack = 0.002f,
                sustain = 0.03f,
                decay = 0.1f,
                decayPower = 2,
                lowPass = 7000f,
                gain = 0.35f,
            };
            var shine = new SfxLayer
            {
                wave = SfxWave.Sine,
                attack = 0.002f,
                sustain = 0.03f,
                decay = 0.12f,
                decayPower = 2,
                gain = 0.22f,
            };
            float[] notes = { c5, e5, g5, c6, e6 };
            var layers = new List<SfxLayer>();
            for (int i = 0; i < notes.Length; i++)
            {
                layers.Add(Note(lead, notes[i], i * 0.05f));
                layers.Add(Note(shine, notes[i] * 2f, i * 0.05f));
            }
            var pad = new SfxLayer
            {
                wave = SfxWave.Triangle,
                vibratoDepth = 0.012f,
                vibratoSpeed = 5.5f,
                attack = 0.08f,
                sustain = 0.35f,
                decay = 0.45f,
                gain = 0.3f,
            };
            float[] chord = { c5, e5, g5, c6 };
            foreach (float note in chord) layers.Add(Note(pad, note, 0.25f));
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                delay = 0.2f,
                attack = 0.1f,
                sustain = 0.25f,
                decay = 0.4f,
                highPass = 7000f,
                gain = 0.08f,
                seed = 481,
            });
            return Echo(Recipe(layers), 0.1f, 0.35f, 0.45f, 0.35f);
        }

        static SfxRecipe Laser()
        {
            var beam = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 1800f,
                slide = -2.5f,
                vibratoDepth = 0.04f,
                vibratoSpeed = 45f,
                attack = 0.005f,
                sustain = 0.25f,
                decay = 0.2f,
                lowPass = 6000f,
                resonance = 0.3f,
                gain = 0.55f,
            };
            var edge = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 900f,
                slide = -2f,
                duty = 0.2f,
                dutySweep = 0.8f,
                attack = 0.005f,
                sustain = 0.25f,
                decay = 0.2f,
                lowPass = 5000f,
                gain = 0.4f,
            };
            var hiss = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 16000f,
                attack = 0.01f,
                sustain = 0.25f,
                decay = 0.2f,
                highPass = 3000f,
                crushBits = 5,
                gain = 0.15f,
                seed = 491,
            };
            return Recipe(beam, edge, hiss);
        }

        static SfxRecipe Missile()
        {
            var pop = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.004f,
                decay = 0.05f,
                decayPower = 2,
                punch = 0.8f,
                highPass = 800f,
                gain = 0.4f,
                seed = 501,
            };
            var thump = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 140f,
                slide = -6f,
                sustain = 0.01f,
                decay = 0.1f,
                decayPower = 2,
                gain = 0.5f,
            };
            var hiss = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                attack = 0.03f,
                sustain = 0.3f,
                decay = 0.3f,
                lowPass = 2200f,
                lowPassSweep = 2.5f,
                resonance = 0.4f,
                highPass = 400f,
                crushRate = 12000f,
                gain = 1f,
                seed = 502,
            };
            var whine = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 500f,
                slide = 1.5f,
                vibratoDepth = 0.01f,
                vibratoSpeed = 30f,
                attack = 0.05f,
                sustain = 0.3f,
                decay = 0.3f,
                lowPass = 2500f,
                gain = 0.15f,
            };
            SfxRecipe recipe = Recipe(pop, thump, hiss, whine);
            recipe.drive = 0.4f;
            return recipe;
        }

        static SfxRecipe IceCrack(int variant)
        {
            float tune = Vary(variant, 0.07f);
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.003f,
                decay = 0.04f,
                decayPower = 2,
                punch = 1.2f,
                highPass = 2500f,
                gain = 0.7f,
                seed = 511 + variant,
            };
            var crackle = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 15000f,
                slide = -20f,
                minFrequency = 2000f,
                repeatTime = 0.02f,
                delay = 0.01f,
                sustain = 0.04f,
                decay = 0.12f,
                decayPower = 2,
                highPass = 3000f,
                gain = 0.4f,
                seed = 513 + variant * 3,
            };
            var tink = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 3136f * tune,
                delay = 0.02f,
                sustain = 0.002f,
                decay = 0.25f,
                decayPower = 2,
                gain = 0.25f,
            };
            SfxLayer tinkHigh = tink.Clone();
            tinkHigh.frequency = 4699f * tune;
            tinkHigh.delay = 0.07f;
            tinkHigh.decay = 0.2f;
            tinkHigh.gain = 0.18f;
            var shard = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 2489f * tune,
                duty = 0.15f,
                delay = 0.12f,
                sustain = 0.002f,
                decay = 0.15f,
                decayPower = 2,
                lowPass = 8000f,
                gain = 0.1f,
            };
            var thud = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 180f * tune,
                slide = -8f,
                sustain = 0.005f,
                decay = 0.07f,
                decayPower = 2,
                gain = 0.5f,
            };
            return Recipe(crack, crackle, tink, tinkHigh, shard, thud);
        }

        static SfxRecipe Spit()
        {
            var gurgle = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 150f,
                vibratoDepth = 0.3f,
                vibratoSpeed = 40f,
                sustain = 0.03f,
                decay = 0.06f,
                lowPass = 800f,
                resonance = 0.6f,
                gain = 0.4f,
            };
            var pop = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 250f,
                slide = 12f,
                delay = 0.05f,
                sustain = 0.005f,
                decay = 0.04f,
                decayPower = 2,
                gain = 0.7f,
            };
            var spray = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 3000f,
                slide = -6f,
                delay = 0.05f,
                sustain = 0.02f,
                decay = 0.12f,
                decayPower = 2,
                lowPass = 2000f,
                resonance = 0.5f,
                highPass = 300f,
                drive = 0.5f,
                gain = 0.8f,
                seed = 521,
            };
            return Recipe(gurgle, pop, spray);
        }

        static SfxRecipe Notify()
        {
            var bell = new SfxLayer
            {
                wave = SfxWave.Triangle,
                attack = 0.002f,
                sustain = 0.03f,
                decay = 0.3f,
                decayPower = 2,
                gain = 0.6f,
            };
            var shine = new SfxLayer
            {
                wave = SfxWave.Sine,
                attack = 0.002f,
                sustain = 0.03f,
                decay = 0.25f,
                decayPower = 2,
                gain = 0.25f,
            };
            return Echo(Recipe(Note(bell, e5, 0f), Note(shine, e5 * 2f, 0f), Note(bell, b5, 0.09f), Note(shine, b5 * 2f, 0.09f)), 0.1f, 0.2f, 0.5f, 0.15f);
        }

        static SfxRecipe Buy()
        {
            var layers = new List<SfxLayer>();
            for (int i = 0; i < 2; i++)
            {
                layers.Add(new SfxLayer
                {
                    wave = SfxWave.Noise,
                    frequency = white,
                    delay = i * 0.08f,
                    sustain = 0.002f,
                    decay = 0.03f,
                    decayPower = 2,
                    highPass = 5000f,
                    gain = 0.4f,
                    seed = 531 + i,
                });
            }
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = e6,
                duty = 0.25f,
                arpeggioTime = 0.04f,
                arpeggioMultiplier = 1.5f,
                sustain = 0.04f,
                decay = 0.06f,
                decayPower = 2,
                lowPass = 9000f,
                gain = 0.3f,
            });
            var bell = new SfxLayer
            {
                wave = SfxWave.Sine,
                attack = 0.002f,
                sustain = 0.03f,
                decay = 0.4f,
                decayPower = 2,
                gain = 0.4f,
            };
            layers.Add(Note(bell, g6, 0.08f));
            layers.Add(Note(bell, g6 * 1.4983f, 0.08f));
            SfxLayer body = Note(bell, c6, 0.08f);
            body.wave = SfxWave.Square;
            body.duty = 0.25f;
            body.lowPass = 6000f;
            body.gain = 0.2f;
            layers.Add(body);
            return Recipe(layers);
        }

        static SfxRecipe Whoosh(int variant)
        {
            float tune = Vary(variant, 0.1f);
            var air = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                attack = 0.05f,
                sustain = 0.04f,
                decay = 0.14f,
                decayPower = 2,
                lowPass = 1500f * tune,
                lowPassSweep = -3f,
                resonance = 0.6f,
                highPass = 500f,
                gain = 1f,
                seed = 541 + variant,
            };
            return Recipe(air);
        }

        static SfxRecipe EnemyGrowl(int variant)
        {
            float tune = Vary(variant, 0.08f);
            var growl = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 110f * tune,
                slide = 0.5f,
                slideAccel = -2f,
                vibratoDepth = 0.14f,
                vibratoSpeed = 18f,
                attack = 0.05f,
                sustain = 0.25f,
                decay = 0.2f,
                lowPass = 900f,
                lowPassSweep = 1f,
                resonance = 0.55f,
                drive = 1.3f,
                gain = 0.7f,
            };
            var breath = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 1800f,
                attack = 0.06f,
                sustain = 0.2f,
                decay = 0.2f,
                lowPass = 1500f,
                highPass = 250f,
                crushRate = 6000f,
                gain = 0.35f,
                seed = 551 + variant,
            };
            var sub = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 55f * tune,
                duty = 0.3f,
                attack = 0.05f,
                sustain = 0.25f,
                decay = 0.2f,
                lowPass = 300f,
                gain = 0.3f,
            };
            return Recipe(growl, breath, sub);
        }

        static SfxRecipe WolfHowl()
        {
            var voice = new SfxLayer
            {
                wave = SfxWave.Triangle,
                frequency = 260f,
                slide = 3f,
                slideAccel = -3.5f,
                vibratoDepth = 0.02f,
                vibratoSpeed = 5.5f,
                attack = 0.15f,
                sustain = 0.8f,
                decay = 0.5f,
                gain = 0.7f,
            };
            SfxLayer octave = voice.Clone();
            octave.wave = SfxWave.Sine;
            octave.frequency = 520f;
            octave.gain = 0.2f;
            SfxLayer throat = voice.Clone();
            throat.wave = SfxWave.Saw;
            throat.lowPass = 1500f;
            throat.resonance = 0.3f;
            throat.gain = 0.25f;
            var breath = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                attack = 0.15f,
                sustain = 0.8f,
                decay = 0.5f,
                highPass = 1000f,
                lowPass = 3000f,
                gain = 0.1f,
                seed = 561,
            };
            return Echo(Recipe(voice, octave, throat, breath), 0.25f, 0.35f, 0.5f, 0.6f);
        }

        static SfxRecipe Zap(int variant)
        {
            var crackle = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 2000f,
                sustain = 0.1f,
                decay = 0.1f,
                highPass = 800f,
                crushRate = 4000f,
                crushBits = 4,
                gain = 0.6f,
                seed = 571 + variant * 3,
            };
            var zip = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 3200f * Vary(variant, 0.1f),
                slide = -8f,
                repeatTime = variant == 0 ? 0.03f : 0.037f,
                sustain = 0.12f,
                decay = 0.08f,
                lowPass = 9000f,
                gain = 0.35f,
            };
            var buzz = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 60f,
                duty = 0.1f,
                sustain = 0.12f,
                decay = 0.08f,
                highPass = 1000f,
                gain = 0.3f,
            };
            return Recipe(crackle, zip, buzz);
        }

        static SfxRecipe Sting()
        {
            var buzz = new SfxLayer
            {
                wave = SfxWave.Saw,
                frequency = 260f,
                vibratoDepth = 0.08f,
                vibratoSpeed = 70f,
                attack = 0.02f,
                sustain = 0.08f,
                decay = 0.05f,
                lowPass = 3000f,
                resonance = 0.4f,
                gain = 0.5f,
            };
            var stab = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                delay = 0.1f,
                sustain = 0.002f,
                decay = 0.03f,
                decayPower = 2,
                punch = 1f,
                highPass = 2500f,
                gain = 0.6f,
                seed = 581,
            };
            var tip = new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 1600f,
                slide = -20f,
                duty = 0.2f,
                delay = 0.1f,
                sustain = 0.002f,
                decay = 0.04f,
                decayPower = 2,
                gain = 0.3f,
            };
            return Recipe(buzz, stab, tip);
        }

        static SfxRecipe Burrow()
        {
            var rumble = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 1200f,
                attack = 0.08f,
                sustain = 0.4f,
                decay = 0.3f,
                lowPass = 700f,
                resonance = 0.3f,
                drive = 0.5f,
                gain = 0.8f,
                seed = 591,
            };
            var grains = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 5000f,
                slide = -30f,
                minFrequency = 600f,
                repeatTime = 0.035f,
                attack = 0.05f,
                sustain = 0.4f,
                decay = 0.3f,
                lowPass = 3000f,
                highPass = 400f,
                crushRate = 8000f,
                gain = 0.4f,
                seed = 592,
            };
            var sub = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 55f,
                vibratoDepth = 0.2f,
                vibratoSpeed = 9f,
                attack = 0.1f,
                sustain = 0.4f,
                decay = 0.3f,
                gain = 0.5f,
            };
            return Recipe(rumble, grains, sub);
        }

        static SfxRecipe Thunder()
        {
            var crack = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                sustain = 0.02f,
                decay = 0.25f,
                decayPower = 2,
                punch = 0.6f,
                highPass = 900f,
                lowPass = 9000f,
                lowPassSweep = -4f,
                crushRate = 20000f,
                gain = 0.6f,
                seed = 601,
            };
            var rumble = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 600f,
                slide = -0.3f,
                attack = 0.05f,
                sustain = 0.5f,
                decay = 1.6f,
                decayPower = 2,
                lowPass = 650f,
                lowPassSweep = -0.5f,
                resonance = 0.3f,
                drive = 0.8f,
                gain = 1f,
                seed = 602,
            };
            var roll = new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 2500f,
                slide = -1f,
                repeatTime = 0.21f,
                delay = 0.25f,
                attack = 0.1f,
                sustain = 0.3f,
                decay = 1f,
                lowPass = 1200f,
                highPass = 80f,
                gain = 0.5f,
                seed = 603,
            };
            var sub = new SfxLayer
            {
                wave = SfxWave.Sine,
                frequency = 50f,
                slide = -0.3f,
                minFrequency = 30f,
                attack = 0.02f,
                sustain = 0.3f,
                decay = 1.2f,
                decayPower = 2,
                gain = 0.6f,
            };
            SfxRecipe recipe = Echo(Recipe(crack, rumble, roll, sub), 0.23f, 0.4f, 0.6f, 0.5f);
            recipe.drive = 0.7f;
            return recipe;
        }

        static SfxLayer Creak(float delay, float frequency, float slide, float sustain, float gain)
        {
            return new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = frequency,
                slide = slide,
                duty = 0.08f,
                vibratoDepth = 0.15f,
                vibratoSpeed = 7f,
                delay = delay,
                attack = 0.04f,
                sustain = sustain,
                decay = 0.1f,
                lowPass = 1100f,
                resonance = 0.85f,
                highPass = 300f,
                gain = gain,
            };
        }

        static void AddClick(List<SfxLayer> layers, float delay, float pitch, int seed, float gain)
        {
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = white,
                delay = delay,
                sustain = 0.002f,
                decay = 0.028f,
                decayPower = 2,
                punch = 0.6f,
                highPass = 1500f * pitch,
                lowPass = 9000f,
                gain = 0.6f * gain,
                seed = seed,
            });
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 900f * pitch,
                slide = -14f,
                duty = 0.35f,
                delay = delay,
                sustain = 0.003f,
                decay = 0.04f,
                decayPower = 2,
                lowPass = 3200f * pitch,
                gain = 0.45f * gain,
            });
        }

        static void AddCrunch(List<SfxLayer> layers, float delay, float pitch, int seed)
        {
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Noise,
                frequency = 7000f * pitch,
                slide = -14f,
                repeatTime = 0.03f,
                delay = delay,
                sustain = 0.012f,
                decay = 0.095f,
                decayPower = 2,
                punch = 0.6f,
                lowPass = 5000f * pitch,
                lowPassSweep = -7f,
                highPass = 350f,
                drive = 0.8f,
                crushRate = 9000f,
                crushBits = 6,
                gain = 0.9f,
                seed = seed,
            });
            layers.Add(new SfxLayer
            {
                wave = SfxWave.Square,
                frequency = 190f * pitch,
                slide = -9f,
                delay = delay,
                sustain = 0.006f,
                decay = 0.07f,
                decayPower = 2,
                lowPass = 950f,
                gain = 0.4f,
            });
        }

        static SfxRecipe Recipe(params SfxLayer[] layers) => new SfxRecipe { layers = layers };

        static SfxRecipe Recipe(List<SfxLayer> layers) => new SfxRecipe { layers = layers.ToArray() };

        static SfxRecipe Echo(SfxRecipe recipe, float delay, float feedback, float damping, float tail)
        {
            recipe.echoDelay = delay;
            recipe.echoFeedback = feedback;
            recipe.echoDamping = damping;
            recipe.tail = tail;
            return recipe;
        }

        static SfxLayer Note(SfxLayer template, float frequency, float delay)
        {
            SfxLayer note = template.Clone();
            note.frequency = frequency;
            note.delay = delay;
            return note;
        }

        static float Vary(int variant, float amount) => 1f + amount * variantOffsets[variant % variantOffsets.Length];
    }
}
