using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PieceCatalog
    {
        public struct Place
        {
            public PoiKind kind;
            public string piece;
            public string name;
            public float near;
            public float far;
        }

        public const int generation = 5;
        const bool released = false;

        static readonly Place[] none = new Place[0];
        static readonly List<Place> trial = new List<Place>();

        public static bool open { get; private set; }

        public static bool Fits(Biome biome) => biome == Biome.Island || biome == Biome.Tundra || biome == Biome.Desert;

        public static int NewestFor(int mapIndex) => open && mapIndex != CavernMap.index ? generation : SaveMigration.currentGeneration;

        public static int newest => open ? generation : SaveMigration.currentGeneration;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            trial.Clear();
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-lugaresNovos");
            open = released || at >= 0;
            if (at < 0 || at + 1 >= args.Length || args[at + 1].StartsWith("-")) return;
            foreach (string entry in args[at + 1].Split(','))
            {
                string[] fields = entry.Split(':');
                if (fields.Length < 2 || !System.Enum.TryParse(fields[0], out PoiKind kind)) continue;
                trial.Add(new Place { kind = kind, piece = fields[1], name = fields.Length > 2 ? fields[2] : fields[1], near = fields.Length > 3 ? Share(fields[3]) : 0.1f, far = fields.Length > 4 ? Share(fields[4]) : 0.97f });
            }
        }

        static float Share(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

        static IReadOnlyList<Place> For(Biome biome)
        {
            if (trial.Count > 0) return trial;
            switch (biome)
            {
                case Biome.Island: return none;
                case Biome.Tundra: return none;
                case Biome.Desert: return none;
                default: return none;
            }
        }

        public static PoiRule[] Refit(Biome biome, int worldGeneration, PoiRule[] rules)
        {
            if (worldGeneration < generation || !Fits(biome)) return rules;
            IReadOnlyList<Place> places = For(biome);
            if (places.Count == 0) return rules;
            var result = new List<PoiRule>(rules);
            for (int i = 0; i < places.Count; i++)
            {
                Place place = places[i];
                AbismoSet set = AbismoLibrary.SetFor(place.piece);
                if (set is null) continue;
                int old = result.FindIndex(rule => rule != null && !rule.fitted && rule.kind == place.kind && rule.count > 0);
                PoiRule spare = old >= 0 ? result[old] : null;
                if (old >= 0) result[old] = Shorter(spare);
                result.Add(new PoiRule { kind = place.kind, count = 1, minReach = place.near, maxReach = place.far, names = new[] { place.name }, layouts = new[] { place.piece }, footprint = Mathf.Ceil(set.reach) + 2f, fitted = true, spare = spare });
            }
            return result.ToArray();
        }

        static PoiRule Shorter(PoiRule rule)
        {
            string[] names = rule.names != null && rule.names.Length > 1 ? rule.names[1..] : rule.names;
            string[] layouts = rule.layouts != null && rule.layouts.Length > 1 ? rule.layouts[1..] : rule.layouts;
            return new PoiRule { kind = rule.kind, count = rule.count - 1, minReach = rule.minReach, maxReach = rule.maxReach, minSpacing = rule.minSpacing, names = names, layouts = layouts, footprint = rule.footprint };
        }
    }
}
