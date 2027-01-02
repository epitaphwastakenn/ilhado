using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum AnimalMood : byte
    {
        Calm,
        Alert,
        Hurt,
        Attack,
        Death
    }

    public sealed class AnimalVoiceSet
    {
        public SfxId? calm;
        public SfxId? alert;
        public SfxId? hurt;
        public SfxId? attack;
        public SfxId? step;
        public SfxId? runStep;
        public SfxId? youngCalm;
        public Vector2 gap = new Vector2(14f, 34f);
        public float tone = 1f;
        public float youngTone = 1.45f;
        public float stepTone = 1f;
        public float stepVolume = 1f;
    }

    [NoAutoStaticsCleanup]
    public static class AnimalVoice
    {
        static readonly Dictionary<string, AnimalVoiceSet> sets = new Dictionary<string, AnimalVoiceSet>
        {
            { "vaca", new AnimalVoiceSet { calm = SfxId.CowCalm, alert = SfxId.CowAlert, hurt = SfxId.CowHurt, step = SfxId.StepHoof, runStep = SfxId.StepHoofGallop, stepTone = 0.85f, gap = new Vector2(18f, 48f), youngTone = 1.4f } },
            { "porco", new AnimalVoiceSet { calm = SfxId.PigCalm, alert = SfxId.PigAlert, hurt = SfxId.PigHurt, step = SfxId.StepHoofSmall, gap = new Vector2(9f, 26f), youngTone = 1.5f } },
            { "ovelha", new AnimalVoiceSet { calm = SfxId.SheepCalm, alert = SfxId.SheepAlert, hurt = SfxId.SheepHurt, youngCalm = SfxId.LambCalm, step = SfxId.StepHoofSmall, gap = new Vector2(14f, 40f), youngTone = 1.3f } },
            { "galinha", new AnimalVoiceSet { calm = SfxId.HenCalm, alert = SfxId.HenAlert, hurt = SfxId.HenHurt, youngCalm = SfxId.ChickPeep, step = SfxId.StepBird, gap = new Vector2(7f, 22f), youngTone = 1.7f } },
            { "galo", new AnimalVoiceSet { calm = SfxId.HenCalm, alert = SfxId.RoosterAttack, hurt = SfxId.HenHurt, attack = SfxId.RoosterAttack, youngCalm = SfxId.ChickPeep, step = SfxId.StepBird, tone = 0.86f, gap = new Vector2(12f, 34f) } },
            { "cavalo", new AnimalVoiceSet { calm = SfxId.HorseCalm, alert = SfxId.HorseAlert, hurt = SfxId.HorseHurt, attack = SfxId.HorseNeigh, step = SfxId.StepHoof, runStep = SfxId.StepHoofGallop, gap = new Vector2(16f, 44f), youngTone = 1.3f } },
            { "papagaio", new AnimalVoiceSet { calm = SfxId.ParrotCalm, alert = SfxId.ParrotAlert, hurt = SfxId.ParrotHurt, gap = new Vector2(10f, 32f) } },

            { "onca", new AnimalVoiceSet { calm = SfxId.JaguarCalm, alert = SfxId.JaguarAlert, hurt = SfxId.JaguarHurt, attack = SfxId.JaguarAttack, step = SfxId.StepPaw, stepVolume = 0.6f, stepTone = 0.9f, gap = new Vector2(26f, 70f) } },
            { "capivara", new AnimalVoiceSet { calm = SfxId.CapybaraCalm, alert = SfxId.CapybaraAlert, hurt = SfxId.CapybaraHurt, step = SfxId.StepPaw, stepVolume = 0.7f, gap = new Vector2(12f, 34f) } },
            { "macaco", new AnimalVoiceSet { calm = SfxId.MonkeyCalm, alert = SfxId.MonkeyAlert, hurt = SfxId.MonkeyHurt, step = SfxId.StepPaw, stepVolume = 0.45f, stepTone = 1.3f, gap = new Vector2(12f, 36f) } },
            { "tatu", new AnimalVoiceSet { calm = SfxId.ArmadilloCalm, alert = SfxId.ArmadilloAlert, hurt = SfxId.ArmadilloHurt, step = SfxId.StepBird, stepTone = 0.8f, gap = new Vector2(9f, 24f) } },
            { "jacare", new AnimalVoiceSet { calm = SfxId.CaimanCalm, alert = SfxId.CaimanAlert, hurt = SfxId.CaimanHurt, attack = SfxId.CaimanAttack, step = SfxId.StepFlipper, gap = new Vector2(30f, 80f) } },
            { "tucano", new AnimalVoiceSet { calm = SfxId.ToucanCalm, alert = SfxId.ToucanAlert, hurt = SfxId.ToucanAlert, gap = new Vector2(16f, 46f) } },
            { "javali", new AnimalVoiceSet { calm = SfxId.BoarCalm, alert = SfxId.BoarAlert, hurt = SfxId.BoarHurt, attack = SfxId.BoarAttack, step = SfxId.StepHoofSmall, stepTone = 0.85f, gap = new Vector2(10f, 30f) } },
            { "tamandua", new AnimalVoiceSet { calm = SfxId.AnteaterCalm, alert = SfxId.AnteaterAlert, hurt = SfxId.AnteaterAlert, attack = SfxId.AnteaterAlert, step = SfxId.StepPaw, stepVolume = 0.6f, stepTone = 0.9f, gap = new Vector2(12f, 34f) } },
            { "lobo_guara", new AnimalVoiceSet { calm = SfxId.ManedWolfCalm, alert = SfxId.ManedWolfAlert, hurt = SfxId.ManedWolfHurt, step = SfxId.StepPaw, stepVolume = 0.5f, stepTone = 1.1f, gap = new Vector2(34f, 90f) } },
            { "caranguejo", new AnimalVoiceSet { calm = SfxId.CrabCalm, alert = SfxId.CrabAlert, hurt = SfxId.CrabAlert, step = SfxId.StepCrab, gap = new Vector2(14f, 40f) } },

            { "urso_pardo", new AnimalVoiceSet { calm = SfxId.BrownBearCalm, alert = SfxId.BrownBearAlert, hurt = SfxId.BrownBearHurt, attack = SfxId.BrownBearAttack, step = SfxId.BearStep, stepVolume = 0.6f, stepTone = 1.15f, gap = new Vector2(16f, 42f) } },
            { "urso_polar", new AnimalVoiceSet { calm = SfxId.PolarBearCalm, alert = SfxId.PolarBearAlert, hurt = SfxId.PolarBearHurt, attack = SfxId.PolarBearAttack, step = SfxId.BearStep, stepVolume = 0.65f, stepTone = 1.05f, gap = new Vector2(18f, 48f) } },
            { "rena", new AnimalVoiceSet { calm = SfxId.ReindeerCalm, alert = SfxId.ReindeerAlert, hurt = SfxId.ReindeerHurt, step = SfxId.StepHoof, runStep = SfxId.StepHoofGallop, stepTone = 1.15f, stepVolume = 0.8f, gap = new Vector2(16f, 46f) } },
            { "raposa_artica", new AnimalVoiceSet { calm = SfxId.ArcticFoxCalm, alert = SfxId.ArcticFoxAlert, hurt = SfxId.ArcticFoxHurt, step = SfxId.StepPaw, stepVolume = 0.35f, stepTone = 1.35f, gap = new Vector2(24f, 70f) } },
            { "lebre_artica", new AnimalVoiceSet { alert = SfxId.HareAlert, hurt = SfxId.HareHurt, step = SfxId.StepPaw, stepVolume = 0.3f, stepTone = 1.5f } },
            { "coruja_neve", new AnimalVoiceSet { calm = SfxId.SnowOwlCalm, alert = SfxId.SnowOwlAlert, hurt = SfxId.SnowOwlAlert, gap = new Vector2(24f, 70f) } },
            { "foca", new AnimalVoiceSet { calm = SfxId.SealCalm, alert = SfxId.SealAlert, hurt = SfxId.SealHurt, step = SfxId.StepFlipper, stepTone = 1.15f, gap = new Vector2(14f, 40f) } },
            { "leao_marinho", new AnimalVoiceSet { calm = SfxId.SeaLionCalm, alert = SfxId.SeaLionAlert, hurt = SfxId.SeaLionHurt, attack = SfxId.SeaLionAttack, step = SfxId.StepFlipper, stepTone = 0.85f, gap = new Vector2(12f, 36f) } },
            { "pinguim", new AnimalVoiceSet { calm = SfxId.PenguinCalm, alert = SfxId.PenguinAlert, hurt = SfxId.PenguinHurt, step = SfxId.StepBird, gap = new Vector2(16f, 50f) } },

            { "camelo", new AnimalVoiceSet { calm = SfxId.CamelCalm, alert = SfxId.CamelAlert, hurt = SfxId.CamelHurt, step = SfxId.StepHoof, stepTone = 0.75f, stepVolume = 0.65f, gap = new Vector2(16f, 46f), youngTone = 1.35f } },
            { "feneco", new AnimalVoiceSet { calm = SfxId.FennecCalm, alert = SfxId.FennecAlert, hurt = SfxId.FennecHurt, step = SfxId.StepPaw, stepVolume = 0.28f, stepTone = 1.5f, gap = new Vector2(18f, 54f) } },
            { "orix", new AnimalVoiceSet { calm = SfxId.OryxCalm, alert = SfxId.OryxAlert, hurt = SfxId.OryxHurt, attack = SfxId.OryxAttack, step = SfxId.StepHoof, runStep = SfxId.StepHoofGallop, stepTone = 1.1f, stepVolume = 0.85f, gap = new Vector2(20f, 56f) } },
            { "suricato", new AnimalVoiceSet { calm = SfxId.MeerkatCalm, alert = SfxId.MeerkatAlert, hurt = SfxId.MeerkatHurt, step = SfxId.StepPaw, stepVolume = 0.25f, stepTone = 1.6f, gap = new Vector2(10f, 30f) } },
            { "hiena", new AnimalVoiceSet { calm = SfxId.HyenaCalm, alert = SfxId.HyenaAlert, hurt = SfxId.HyenaHurt, attack = SfxId.HyenaAttack, step = SfxId.StepPaw, stepVolume = 0.6f, gap = new Vector2(30f, 80f) } },
            { "cascavel", new AnimalVoiceSet { alert = SfxId.RattlesnakeWarn, hurt = SfxId.RattlesnakeHurt, attack = SfxId.RattlesnakeStrike } },
            { "abutre", new AnimalVoiceSet { calm = SfxId.VultureCalm, alert = SfxId.VultureAlert, hurt = SfxId.VultureAlert, gap = new Vector2(20f, 60f) } },
            { "lagarto_sol", new AnimalVoiceSet { calm = SfxId.SunLizardCalm, alert = SfxId.SunLizardAlert, hurt = SfxId.SunLizardAlert, step = SfxId.StepBird, gap = new Vector2(24f, 70f) } },

            { "axolote_lume", new AnimalVoiceSet { calm = SfxId.AxolotlCalm, alert = SfxId.AxolotlAlert, hurt = SfxId.AxolotlAlert, gap = new Vector2(14f, 40f) } },
            { "besouro_geodo", new AnimalVoiceSet { calm = SfxId.GeodeBeetleCalm, alert = SfxId.GeodeBeetleAlert, hurt = SfxId.GeodeBeetleAlert, step = SfxId.StepCrab, stepTone = 0.8f, gap = new Vector2(12f, 34f) } },
            { "caracol_musgo", new AnimalVoiceSet { calm = SfxId.MossSnailCalm, alert = SfxId.MossSnailAlert, hurt = SfxId.MossSnailAlert, gap = new Vector2(16f, 46f) } },

            { "golfinho", new AnimalVoiceSet { calm = SfxId.DolphinCalm, alert = SfxId.DolphinAlert, hurt = SfxId.DolphinAlert, gap = new Vector2(12f, 34f) } },
            { "tartaruga_marinha", new AnimalVoiceSet { calm = SfxId.TurtleBreath, hurt = SfxId.SeaHurt, step = SfxId.StepFlipper, stepTone = 0.8f, gap = new Vector2(26f, 70f) } },
            { "tubarao_tigre", new AnimalVoiceSet { alert = SfxId.SharkPass, hurt = SfxId.SeaHurt, attack = SfxId.SharkAttack } },
            { "baleia_jubarte", new AnimalVoiceSet { calm = SfxId.WhaleSong, alert = SfxId.WhaleCall, hurt = SfxId.WhaleCall, gap = new Vector2(26f, 60f) } },
            { "arraia", new AnimalVoiceSet { alert = SfxId.RaySweep, hurt = SfxId.SeaHurt, attack = SfxId.JellySting } },
            { "agua_viva", new AnimalVoiceSet { attack = SfxId.JellySting } },
            { "polvo", new AnimalVoiceSet { alert = SfxId.OctopusInk, hurt = SfxId.SeaHurt } },
            { "orca", new AnimalVoiceSet { calm = SfxId.OrcaCall, alert = SfxId.OrcaAlert, hurt = SfxId.OrcaAlert, attack = SfxId.SharkAttack, gap = new Vector2(18f, 48f) } },
            { "narval", new AnimalVoiceSet { calm = SfxId.NarwhalCall, alert = SfxId.NarwhalCall, hurt = SfxId.SeaHurt, gap = new Vector2(18f, 50f) } },
            { "tubarao_martelo", new AnimalVoiceSet { alert = SfxId.SharkPass, hurt = SfxId.SeaHurt, attack = SfxId.SharkAttack, tone = 1.1f } },
            { "peixe_lua", new AnimalVoiceSet { alert = SfxId.RaySweep, hurt = SfxId.SeaHurt, tone = 0.8f } },
            { "jamanta", new AnimalVoiceSet { alert = SfxId.RaySweep, hurt = SfxId.SeaHurt, tone = 0.75f } },
            { "peixe_boi", new AnimalVoiceSet { calm = SfxId.ManateeCall, alert = SfxId.ManateeCall, hurt = SfxId.SeaHurt, gap = new Vector2(16f, 46f) } },
            { "enguia_lume", new AnimalVoiceSet { calm = SfxId.LumeEelCalm, alert = SfxId.LumeEelCalm, hurt = SfxId.LumeEelAttack, attack = SfxId.LumeEelAttack, gap = new Vector2(18f, 50f) } }
        };

        public static IEnumerable<string> names => sets.Keys;

        public static AnimalVoiceSet Find(string animal)
        {
            if (string.IsNullOrEmpty(animal)) return null;
            if (sets.TryGetValue(animal, out AnimalVoiceSet found)) return found;
            IReadOnlyList<AnimalKind> kinds = AnimalBook.all;
            for (int i = 0; i < kinds.Count; i++) if (kinds[i].young == animal && sets.TryGetValue(kinds[i].id, out found)) return found;
            return null;
        }

        public static SfxId? SoundOf(string animal, AnimalMood mood, bool young = false)
        {
            AnimalVoiceSet set = Find(animal);
            if (set == null) return null;
            switch (mood)
            {
                case AnimalMood.Calm: return young && set.youngCalm.HasValue ? set.youngCalm : set.calm;
                case AnimalMood.Alert: return set.alert;
                case AnimalMood.Attack: return set.attack ?? set.alert;
                default: return set.hurt;
            }
        }

        public static bool Play(string animal, AnimalMood mood, Vector3 position, bool young = false, float volume = 1f)
        {
            AnimalVoiceSet set = Find(animal);
            SfxId? sound = SoundOf(animal, mood, young);
            if (!sound.HasValue) return false;
            bool recorded = young && mood == AnimalMood.Calm && set.youngCalm.HasValue;
            float tone = set.tone * (young && !recorded ? set.youngTone : 1f) * (mood == AnimalMood.Death ? 0.82f : 1f);
            Sfx.PlayAt(sound.Value, position, volume * (young ? 0.75f : 1f), tone);
            return true;
        }

        public static void Step(string animal, Vector3 position, bool running = false, bool young = false)
        {
            AnimalVoiceSet set = Find(animal);
            SfxId? sound = set == null ? null : running && set.runStep.HasValue ? set.runStep : set.step;
            if (sound.HasValue) Sfx.PlayAt(sound.Value, position, set.stepVolume * (young ? 0.55f : 1f), set.stepTone * (young ? 1.3f : 1f));
        }

        public static float NextCall(string animal)
        {
            AnimalVoiceSet set = Find(animal);
            return set == null ? 60f : Random.Range(set.gap.x, set.gap.y);
        }
    }
}
