using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AnimalActs
    {
        static readonly Dictionary<AnimalState, string> common = new Dictionary<AnimalState, string>
        {
            { AnimalState.Graze, "comer" },
            { AnimalState.Feed, "comer" },
            { AnimalState.Drink, "beber;comer" },
            { AnimalState.Rest, "descansar" },
            { AnimalState.Sleep, "dormir;descansar" },
            { AnimalState.Watch, "vigiar;alerta" },
            { AnimalState.Alert, "alerta" },
            { AnimalState.Warn, "avisar;atacar" },
            { AnimalState.Ball, "bola;descansar" }
        };

        static readonly Dictionary<string, string> special = new Dictionary<string, string>
        {
            { "capivara.Rest", "descansar,senta" },
            { "capivara.Idle", ",,senta" },
            { "macaco.Rest", "senta,senta,descansar" },
            { "macaco.Idle", ",senta" },
            { "macaco.Perch", "senta,senta,comer,descansar,avisar" },
            { "macaco.Alert", ",avisar" },
            { "urso_pardo.Warn", "rugir,rugir,levantar" },
            { "urso_polar.Warn", "rugir" },
            { "urso_pardo.Alert", "levantar" },
            { "urso_polar.Alert", "farejar,levantar" },
            { "urso_pardo.Idle", ",farejar" },
            { "urso_polar.Idle", ",farejar" },
            { "raposa_artica.Graze", "farejar,farejar,comer,mergulhar" },
            { "raposa_artica.Idle", ",farejar" },
            { "rena.Graze", "comer,comer,cavar" },
            { "coruja_neve.Perch", ",girar" },
            { "coruja_neve.Idle", ",girar" },
            { "feneco.Graze", "comer,cavar" },
            { "feneco.Alert", "escutar" },
            { "feneco.Idle", ",escutar" },
            { "hiena.Idle", ",risada" },
            { "hiena.Alert", "avisar,risada" },
            { "orix.Warn", "raspar" },
            { "suricato.Watch", "levantar>vigiar,levantar>sentinela" },
            { "suricato.Alert", "avisar,levantar>vigiar" },
            { "suricato.Graze", "comer,cavar" },
            { "cascavel.Warn", "enrolar>enrolado" },
            { "cascavel.Alert", "enrolar>enrolado" },
            { "abutre.Idle", ",tomar_sol,abrir_asa" },
            { "abutre.Perch", ",tomar_sol,abrir_asa" },
            { "camelo.Rest", "ajoelhar>descansar" },
            { "camelo.Sleep", "ajoelhar>descansar" },
            { "lagarto_sol.Idle", "flexao," },
            { "caracol_musgo.Curious", "encolher" },
            { "caracol_musgo.Alert", "encolher" },
            { "besouro_geodo.Idle", ",brilhar" },
            { "besouro_geodo.Curious", "brilhar" },
            { "axolote_lume.Idle", ",bocejar" },
            { "axolote_lume.Curious", ",bocejar" },
            { "galo.Idle", ",,cantar" },
            { "caranguejo.Idle", ",pinca" },
            { "caranguejo.Alert", "avisar" },
            { "tucano.Idle", ",avisar" },
            { "tucano.Perch", ",,avisar" },
            { "jacare.Alert", "avisar" },
            { "tatu.Ball", "susto>bola" },
            { "foca.Alert", "levantar" },
            { "foca.Idle", ",abanar,latir" },
            { "leao_marinho.Idle", ",latir,levantar" },
            { "pinguim.Idle", ",cantar" },
            { "lobo_guara.Idle", ",,pinote" },
            { "lobo_guara.Alert", ",avisar" },
            { "cavalo.Alert", "" }
        };

        static readonly Dictionary<string, string[]> cache = new Dictionary<string, string[]>();
        static readonly string[] nothing = { string.Empty };

        public static string Pick(string animal, AnimalState state, BeastBody body)
        {
            string key = animal + "." + state;
            if (!cache.TryGetValue(key, out string[] options)) cache[key] = options = Read(key, state);
            string choice = options[Random.Range(0, options.Length)];
            foreach (string wish in choice.Split(';')) if (Plays(wish, body)) return wish;
            if (choice.Length > 0 && common.TryGetValue(state, out string usual)) foreach (string wish in usual.Split(';')) if (Plays(wish, body)) return wish;
            return string.Empty;
        }

        static bool Plays(string chain, BeastBody body)
        {
            if (chain.Length == 0) return false;
            foreach (string clip in chain.Split('>')) if (!body.Has(clip)) return false;
            return true;
        }

        static string[] Read(string key, AnimalState state)
        {
            if (special.TryGetValue(key, out string own)) return own.Split(',');
            return common.TryGetValue(state, out string usual) ? new[] { usual } : nothing;
        }

        public static float StrikeMark(string animal)
        {
            switch (animal)
            {
                case "onca": return 0.62f;
                case "javali": return 0.57f;
                case "jacare": return 0.45f;
                case "leao_marinho": return 0.49f;
                case "orix": return 0.52f;
                case "cascavel": return 0.4f;
                case "tamandua": return 0.38f;
                default: return 0.47f;
            }
        }
    }
}
