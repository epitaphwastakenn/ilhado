using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum AnimalState : byte
    {
        Idle,
        Roam,
        Graze,
        Drink,
        Rest,
        Sleep,
        Watch,
        Curious,
        Alert,
        Flee,
        Warn,
        Attack,
        Stalk,
        Chase,
        Feed,
        Steal,
        Ball,
        Swim,
        Fly,
        Perch,
        Led,
        Ridden
    }

    [NoAutoStaticsCleanup]
    public static class AnimalRoster
    {
        static readonly Dictionary<string, string[]> preyOf = new Dictionary<string, string[]>
        {
            { "onca", new[] { "capivara", "tatu", "macaco", "javali", "tamandua" } },
            { "jacare", new[] { "capivara" } },
            { "urso_polar", new[] { "foca", "pinguim" } },
            { "raposa_artica", new[] { "lebre_artica" } },
            { "coruja_neve", new[] { "lebre_artica" } },
            { "hiena", new[] { "orix", "suricato", "feneco" } },
            { "feneco", new[] { "lagarto_sol" } }
        };

        static readonly Dictionary<string, string> looks = new Dictionary<string, string>
        {
            { "rena_femea", "rena" },
            { "leao_marinho_macho", "leao_marinho" },
            { "foca_filhote", "foca" },
            { "pinguim_filhote", "pinguim" }
        };

        static readonly string[] none = new string[0];

        public static IEnumerable<KeyValuePair<string, string>> variants => looks;

        public static string[] PreyOf(string id) => id != null && preyOf.TryGetValue(id, out string[] prey) ? prey : none;

        public static bool Hunts(string hunter, string prey) => Array.IndexOf(PreyOf(hunter), prey) >= 0;

        public static float WaterlineOf(AnimalKind kind, float height)
        {
            switch (kind.id)
            {
                case "capivara": return 0.43f;
                case "jacare": return 0.262f;
                case "urso_polar": return 1f;
                default: return height * 0.72f;
            }
        }

        public static bool Scavenges(string id) => id == "hiena" || id == "raposa_artica" || id == "urso_pardo" || id == "urso_polar";

        public static bool IsSea(AnimalKind kind) => kind.home == AnimalHome.OpenSea || kind.home == AnimalHome.Deep || kind.home == AnimalHome.Shallows;

        public static Type TypeOf(AnimalKind kind)
        {
            if (kind.flies) return typeof(AnimalFlyer);
            if (IsSea(kind)) return typeof(AnimalSwimmer);
            switch (kind.id)
            {
                case "foca":
                case "leao_marinho":
                case "pinguim": return typeof(AnimalShore);
                case "macaco": return typeof(AnimalThief);
                default: return typeof(AnimalBehaviour);
            }
        }

        public static AnimalKind KindOf(string id, out bool young)
        {
            young = false;
            AnimalKind kind = AnimalBook.Find(id);
            if (kind != null || string.IsNullOrEmpty(id)) return kind;
            if (looks.TryGetValue(id, out string main))
            {
                young = id.EndsWith("_filhote");
                return AnimalBook.Find(main);
            }
            IReadOnlyList<AnimalKind> all = AnimalBook.all;
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].young != id) continue;
                young = true;
                return all[i];
            }
            return null;
        }

        public static string NameOf(string id)
        {
            switch (id)
            {
                case "bezerro": return "Bezerro";
                case "leitao": return "Leitão";
                case "cordeiro": return "Cordeiro";
                case "pintinho": return "Pintinho";
                case "potro": return "Potro";
                case "camelinho": return "Camelinho";
                case "rena_femea": return "Rena";
                case "leao_marinho_macho": return "Leão-Marinho";
                case "foca_filhote": return "Filhote de Foca";
                case "pinguim_filhote": return "Filhote de Pinguim";
                default: return AnimalBook.Find(id)?.name ?? id;
            }
        }

        public static string MemberOf(AnimalKind kind, int index, int size)
        {
            string id = kind.id;
            switch (kind.id)
            {
                case "rena": id = index % 4 == 0 ? "rena" : "rena_femea"; break;
                case "leao_marinho": id = index == 0 ? "leao_marinho_macho" : kind.id; break;
                case "foca":
                case "pinguim": id = index > 1 && index % 4 == 3 ? kind.id + "_filhote" : kind.id; break;
                default: if (!string.IsNullOrEmpty(kind.young) && size > 1 && index == size - 1 && UnityEngine.Random.value < 0.4f) id = kind.young; break;
            }
            return id == kind.id || AnimalSystem.Exists(id) ? id : kind.id;
        }

        public static bool IsActive(AnimalKind kind, bool night) => kind.hours == AnimalHours.Any || kind.hours == AnimalHours.Night == night;
    }
}
