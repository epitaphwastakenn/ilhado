using UnityEngine;

namespace Ilhado
{
    public static class SfxFauna
    {
        public static SfxSettings SettingsOf(SfxId id)
        {
            switch (id)
            {
                case SfxId.CowCalm:
                case SfxId.CowAlert:
                case SfxId.CowHurt: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 75f };
                case SfxId.PigCalm:
                case SfxId.SheepCalm:
                case SfxId.LambCalm: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 42f };
                case SfxId.PigAlert:
                case SfxId.PigHurt:
                case SfxId.SheepAlert:
                case SfxId.SheepHurt: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 60f };
                case SfxId.HenCalm:
                case SfxId.ChickPeep: return new SfxSettings { volume = 0.4f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.HenAlert:
                case SfxId.HenHurt:
                case SfxId.RoosterAttack: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 45f };
                case SfxId.RoosterCrow: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 3, maxDistance = 120f };
                case SfxId.HorseCalm: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 38f };
                case SfxId.HorseAlert:
                case SfxId.HorseHurt: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 70f };
                case SfxId.HorseNeigh: return new SfxSettings { volume = 0.68f, pitchVariance = 0.04f, minInterval = 0.4f, maxVoices = 2, priority = 4, maxDistance = 110f };
                case SfxId.ParrotCalm: return new SfxSettings { volume = 0.42f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 34f };
                case SfxId.ParrotAlert:
                case SfxId.ParrotHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 85f };
                case SfxId.JaguarCalm: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 60f };
                case SfxId.JaguarAlert:
                case SfxId.JaguarHurt: return new SfxSettings { volume = 0.72f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 75f };
                case SfxId.JaguarAttack: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 2, priority = 5, maxDistance = 120f };
                case SfxId.CapybaraCalm: return new SfxSettings { volume = 0.4f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 26f };
                case SfxId.CapybaraAlert:
                case SfxId.CapybaraHurt: return new SfxSettings { volume = 0.58f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 50f };
                case SfxId.MonkeyCalm: return new SfxSettings { volume = 0.42f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 40f };
                case SfxId.MonkeyAlert:
                case SfxId.MonkeyHurt: return new SfxSettings { volume = 0.58f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 70f };
                case SfxId.ArmadilloCalm: return new SfxSettings { volume = 0.34f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 14f };
                case SfxId.ArmadilloAlert:
                case SfxId.ArmadilloHurt: return new SfxSettings { volume = 0.45f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 24f };
                case SfxId.CaimanCalm: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 65f };
                case SfxId.CaimanAlert:
                case SfxId.CaimanHurt: return new SfxSettings { volume = 0.66f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 50f };
                case SfxId.CaimanAttack: return new SfxSettings { volume = 0.82f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 2, priority = 5, maxDistance = 60f };
                case SfxId.ToucanCalm: return new SfxSettings { volume = 0.45f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 80f };
                case SfxId.ToucanAlert: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 80f };
                case SfxId.BoarCalm: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 40f };
                case SfxId.BoarAlert:
                case SfxId.BoarHurt:
                case SfxId.BoarAttack: return new SfxSettings { volume = 0.68f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 65f };
                case SfxId.CrabCalm:
                case SfxId.CrabAlert: return new SfxSettings { volume = 0.34f, pitchVariance = 0.08f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 12f };
                case SfxId.BrownBearCalm:
                case SfxId.PolarBearCalm: return new SfxSettings { volume = 0.56f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 45f };
                case SfxId.BrownBearAlert:
                case SfxId.BrownBearHurt:
                case SfxId.PolarBearAlert:
                case SfxId.PolarBearHurt: return new SfxSettings { volume = 0.76f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 85f };
                case SfxId.BrownBearAttack:
                case SfxId.PolarBearAttack: return new SfxSettings { volume = 0.9f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 2, priority = 5, maxDistance = 130f };
                case SfxId.ReindeerCalm: return new SfxSettings { volume = 0.46f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 45f };
                case SfxId.ReindeerAlert:
                case SfxId.ReindeerHurt: return new SfxSettings { volume = 0.58f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 65f };
                case SfxId.ArcticFoxCalm:
                case SfxId.FennecCalm: return new SfxSettings { volume = 0.4f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 34f };
                case SfxId.ArcticFoxAlert:
                case SfxId.ArcticFoxHurt:
                case SfxId.FennecAlert:
                case SfxId.FennecHurt: return new SfxSettings { volume = 0.56f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 60f };
                case SfxId.HareAlert: return new SfxSettings { volume = 0.4f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 20f };
                case SfxId.HareHurt: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 40f };
                case SfxId.SnowOwlCalm: return new SfxSettings { volume = 0.5f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 3, maxDistance = 110f };
                case SfxId.SnowOwlAlert: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 60f };
                case SfxId.SealCalm: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 55f };
                case SfxId.SealAlert:
                case SfxId.SealHurt: return new SfxSettings { volume = 0.6f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 70f };
                case SfxId.SeaLionCalm: return new SfxSettings { volume = 0.58f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 95f };
                case SfxId.SeaLionAlert:
                case SfxId.SeaLionHurt: return new SfxSettings { volume = 0.68f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 110f };
                case SfxId.SeaLionAttack: return new SfxSettings { volume = 0.82f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 2, priority = 5, maxDistance = 110f };
                case SfxId.PenguinCalm: return new SfxSettings { volume = 0.46f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 50f };
                case SfxId.PenguinAlert:
                case SfxId.PenguinHurt: return new SfxSettings { volume = 0.56f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 70f };
                case SfxId.CamelCalm: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 45f };
                case SfxId.CamelAlert:
                case SfxId.CamelHurt: return new SfxSettings { volume = 0.66f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 75f };
                case SfxId.OryxCalm: return new SfxSettings { volume = 0.44f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 36f };
                case SfxId.OryxAlert:
                case SfxId.OryxHurt:
                case SfxId.OryxAttack: return new SfxSettings { volume = 0.58f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 60f };
                case SfxId.MeerkatCalm: return new SfxSettings { volume = 0.36f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 24f };
                case SfxId.MeerkatAlert:
                case SfxId.MeerkatHurt: return new SfxSettings { volume = 0.52f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 70f };
                case SfxId.HyenaCalm: return new SfxSettings { volume = 0.6f, pitchVariance = 0.04f, minInterval = 0.5f, maxVoices = 2, priority = 3, maxDistance = 160f };
                case SfxId.HyenaAlert:
                case SfxId.HyenaHurt:
                case SfxId.HyenaAttack: return new SfxSettings { volume = 0.66f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 80f };
                case SfxId.RattlesnakeWarn: return new SfxSettings { volume = 0.68f, pitchVariance = 0.03f, minInterval = 0.4f, maxVoices = 2, priority = 5, maxDistance = 30f };
                case SfxId.RattlesnakeStrike:
                case SfxId.RattlesnakeHurt: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 28f };
                case SfxId.VultureCalm: return new SfxSettings { volume = 0.42f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 40f };
                case SfxId.VultureAlert: return new SfxSettings { volume = 0.52f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 55f };
                case SfxId.SunLizardCalm: return new SfxSettings { volume = 0.36f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 22f };
                case SfxId.SunLizardAlert: return new SfxSettings { volume = 0.44f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.AxolotlCalm: return new SfxSettings { volume = 0.36f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 18f };
                case SfxId.AxolotlAlert: return new SfxSettings { volume = 0.46f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 26f };
                case SfxId.GeodeBeetleCalm: return new SfxSettings { volume = 0.38f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 20f };
                case SfxId.GeodeBeetleAlert: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 32f };
                case SfxId.MossSnailCalm: return new SfxSettings { volume = 0.36f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 18f };
                case SfxId.MossSnailAlert: return new SfxSettings { volume = 0.46f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 26f };
                case SfxId.LumeEelCalm: return new SfxSettings { volume = 0.45f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 35f };
                case SfxId.LumeEelAttack: return new SfxSettings { volume = 0.7f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 45f };
                case SfxId.DolphinCalm:
                case SfxId.DolphinAlert: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 75f };
                case SfxId.DolphinBlow: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 55f };
                case SfxId.TurtleBreath: return new SfxSettings { volume = 0.4f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 24f };
                case SfxId.SharkPass: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 24f };
                case SfxId.SharkAttack: return new SfxSettings { volume = 0.85f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 2, priority = 5, maxDistance = 45f };
                case SfxId.WhaleSong: return new SfxSettings { volume = 0.62f, pitchVariance = 0.03f, minInterval = 2f, maxVoices = 2, priority = 3, maxDistance = 260f };
                case SfxId.WhaleCall: return new SfxSettings { volume = 0.68f, pitchVariance = 0.04f, minInterval = 0.6f, maxVoices = 2, priority = 4, maxDistance = 200f };
                case SfxId.WhaleBlow: return new SfxSettings { volume = 0.8f, pitchVariance = 0.04f, minInterval = 0.6f, maxVoices = 2, priority = 4, maxDistance = 190f };
                case SfxId.WhaleSlap: return new SfxSettings { volume = 0.9f, pitchVariance = 0.04f, minInterval = 0.4f, maxVoices = 2, priority = 5, maxDistance = 220f };
                case SfxId.OrcaCall:
                case SfxId.OrcaAlert: return new SfxSettings { volume = 0.58f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 140f };
                case SfxId.NarwhalCall:
                case SfxId.ManateeCall: return new SfxSettings { volume = 0.44f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 60f };
                case SfxId.RaySweep: return new SfxSettings { volume = 0.4f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 22f };
                case SfxId.JellySting:
                case SfxId.OctopusInk: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 24f };
                case SfxId.SeaHurt: return new SfxSettings { volume = 0.55f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 40f };
                case SfxId.WingFlap: return new SfxSettings { volume = 0.4f, pitchVariance = 0.08f, minInterval = 0.08f, maxVoices = 4, priority = 2, maxDistance = 30f };
                case SfxId.WingBurst: return new SfxSettings { volume = 0.55f, pitchVariance = 0.06f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 45f };
                case SfxId.GrazeChew: return new SfxSettings { volume = 0.34f, pitchVariance = 0.06f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 14f };
                case SfxId.BeastChew: return new SfxSettings { volume = 0.46f, pitchVariance = 0.06f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 22f };
                case SfxId.BeastDrink: return new SfxSettings { volume = 0.38f, pitchVariance = 0.06f, minInterval = 0.3f, maxVoices = 3, priority = 3, maxDistance = 16f };
                case SfxId.StepHoof:
                case SfxId.StepHoofGallop: return new SfxSettings { volume = 0.46f, pitchVariance = 0.06f, minInterval = 0.04f, maxVoices = 6, priority = 2, maxDistance = 38f };
                case SfxId.StepHoofSmall: return new SfxSettings { volume = 0.32f, pitchVariance = 0.06f, minInterval = 0.04f, maxVoices = 5, priority = 2, maxDistance = 20f };
                case SfxId.StepBird:
                case SfxId.StepCrab: return new SfxSettings { volume = 0.22f, pitchVariance = 0.08f, minInterval = 0.04f, maxVoices = 4, priority = 1, maxDistance = 10f };
                case SfxId.StepFlipper: return new SfxSettings { volume = 0.42f, pitchVariance = 0.07f, minInterval = 0.1f, maxVoices = 4, priority = 2, maxDistance = 22f };
                case SfxId.GateOpen:
                case SfxId.GateClose: return new SfxSettings { volume = 0.55f, pitchVariance = 0.04f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 32f };
                case SfxId.BucketFill:
                case SfxId.BucketSet:
                case SfxId.TroughPour: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 22f };
                case SfxId.MilkSquirt: return new SfxSettings { volume = 0.45f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 14f };
                case SfxId.ShearsSnip: return new SfxSettings { volume = 0.48f, pitchVariance = 0.05f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 18f };
                case SfxId.LassoThrow:
                case SfxId.SaddleOn: return new SfxSettings { volume = 0.5f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 24f };
                case SfxId.HoeDig: return new SfxSettings { volume = 0.55f, pitchVariance = 0.06f, minInterval = 0.1f, maxVoices = 3, priority = 3, maxDistance = 26f };
                case SfxId.SeedPlant:
                case SfxId.HarvestPull: return new SfxSettings { volume = 0.45f, pitchVariance = 0.07f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 16f };
                case SfxId.WaterPlants: return new SfxSettings { volume = 0.42f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 18f };
                case SfxId.MillLoop: return new SfxSettings { volume = 0.42f, maxVoices = 2, priority = 2, maxDistance = 28f };
                case SfxId.OvenDoor: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 24f };
                case SfxId.OvenLoop: return new SfxSettings { volume = 0.42f, maxVoices = 2, priority = 2, maxDistance = 18f };
                case SfxId.FryLoop:
                case SfxId.BoilLoop: return new SfxSettings { volume = 0.38f, maxVoices = 2, priority = 2, maxDistance = 16f };
                case SfxId.CookSteam: return new SfxSettings { volume = 0.45f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 18f };
                case SfxId.KnifeChop: return new SfxSettings { volume = 0.45f, pitchVariance = 0.06f, minInterval = 0.08f, maxVoices = 3, priority = 3, maxDistance = 16f };
                case SfxId.DoughKnead: return new SfxSettings { volume = 0.4f, pitchVariance = 0.07f, minInterval = 0.15f, maxVoices = 3, priority = 3, maxDistance = 14f };
                case SfxId.BiteCrunch:
                case SfxId.BiteSoft: return new SfxSettings { volume = 0.5f, pitchVariance = 0.06f, minInterval = 0.15f, maxVoices = 3, priority = 3, maxDistance = 16f };
                case SfxId.CookDing: return new SfxSettings { volume = 0.5f, pitchVariance = 0.02f, minInterval = 0.5f, maxVoices = 2, priority = 4, maxDistance = 26f };
                case SfxId.KettleWhistle: return new SfxSettings { volume = 0.4f, pitchVariance = 0.02f, minInterval = 1f, maxVoices = 1, priority = 4, maxDistance = 24f };
                case SfxId.CookBurnt: return new SfxSettings { volume = 0.5f, pitchVariance = 0.04f, minInterval = 0.5f, maxVoices = 3, priority = 3, maxDistance = 18f };
                case SfxId.OarStroke: return new SfxSettings { volume = 0.5f, pitchVariance = 0.07f, minInterval = 0.15f, maxVoices = 3, priority = 3, maxDistance = 34f };
                case SfxId.OutboardStart:
                case SfxId.TrawlerStart:
                case SfxId.JetSkiStart:
                case SfxId.BoatStop: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.3f, maxVoices = 2, priority = 4, maxDistance = 70f };
                case SfxId.OutboardLoop:
                case SfxId.SpeedboatLoop:
                case SfxId.TrawlerLoop:
                case SfxId.JetSkiLoop: return new SfxSettings { volume = 0.58f, maxVoices = 3, priority = 4, maxDistance = 150f };
                case SfxId.WakeLoop:
                case SfxId.SailWind: return new SfxSettings { volume = 0.45f, maxVoices = 3, priority = 3, maxDistance = 45f };
                case SfxId.SailFlap:
                case SfxId.SailHoist:
                case SfxId.RopeCreak:
                case SfxId.HullCreak: return new SfxSettings { volume = 0.45f, pitchVariance = 0.05f, minInterval = 0.2f, maxVoices = 3, priority = 3, maxDistance = 35f };
                case SfxId.HullSlap: return new SfxSettings { volume = 0.42f, pitchVariance = 0.07f, minInterval = 0.25f, maxVoices = 3, priority = 3, maxDistance = 28f };
                case SfxId.HullBump: return new SfxSettings { volume = 0.7f, pitchVariance = 0.06f, minInterval = 0.2f, maxVoices = 3, priority = 4, maxDistance = 55f };
                case SfxId.BoatHornSmall: return new SfxSettings { volume = 0.7f, pitchVariance = 0.02f, minInterval = 0.6f, maxVoices = 2, priority = 5, maxDistance = 260f };
                case SfxId.BoatHornBig: return new SfxSettings { volume = 0.85f, pitchVariance = 0.02f, minInterval = 1f, maxVoices = 2, priority = 6, maxDistance = 480f };
                case SfxId.AnchorDrop:
                case SfxId.AnchorRaise: return new SfxSettings { volume = 0.62f, pitchVariance = 0.04f, minInterval = 0.5f, maxVoices = 2, priority = 4, maxDistance = 60f };
                case SfxId.SeagullCry: return new SfxSettings { volume = 0.45f, pitchVariance = 0.05f, minInterval = 0.4f, maxVoices = 3, priority = 3, maxDistance = 90f };
                case SfxId.WavesFar: return new SfxSettings { volume = 0.4f, maxVoices = 2, priority = 1, maxDistance = 120f };
                case SfxId.BuoyBell: return new SfxSettings { volume = 0.5f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 3, maxDistance = 110f };
                case SfxId.UnderwaterNear:
                case SfxId.UnderwaterDeep: return new SfxSettings { volume = 0.5f, maxVoices = 1, priority = 2, spatialBlend = 0f };
                case SfxId.CallWhistle: return new SfxSettings { volume = 0.6f, pitchVariance = 0.03f, minInterval = 0.5f, maxVoices = 2, priority = 4, maxDistance = 90f };
                case SfxId.AnteaterCalm: return new SfxSettings { volume = 0.38f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 3, maxDistance = 20f };
                case SfxId.ManedWolfCalm: return new SfxSettings { volume = 0.55f, pitchVariance = 0.04f, minInterval = 0.5f, maxVoices = 2, priority = 3, maxDistance = 130f };
                case SfxId.AnteaterAlert:
                case SfxId.ManedWolfAlert:
                case SfxId.ManedWolfHurt: return new SfxSettings { volume = 0.62f, pitchVariance = 0.05f, minInterval = 0.12f, maxVoices = 3, priority = 4, maxDistance = 65f };
                default: return new SfxSettings();
            }
        }
    }
}
