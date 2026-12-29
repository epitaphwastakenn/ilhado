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
            public string[] pieces;
            public string[] names;
            public float near;
            public float far;
            public float high;
            public float sea;
            public string beside;
            public float besideDistance;
            public string apart;
            public float apartDistance;
            public int loot;
            public int crates;
            public float den;
        }

        public const int generation = 5;

        static readonly Place[] none = new Place[0];
        static readonly List<Place> trial = new List<Place>();

        static readonly Place[] island =
        {
            new Place { kind = PoiKind.Town, pieces = new[] { "porto" }, names = new[] { "Porto Coqueiro" }, loot = 298, crates = 14 },
            new Place { kind = PoiKind.Airfield, pieces = new[] { "aeroporto" }, names = new[] { "Aeroporto Coqueiro" }, beside = "porto", besideDistance = 260f, loot = 112, crates = 6 },
            new Place { kind = PoiKind.Military, pieces = new[] { "base_naval" }, names = new[] { "Base Naval" }, apart = "porto", apartDistance = 330f, loot = 116, crates = 7 },
            new Place { kind = PoiKind.Military, pieces = new[] { "quartel_norte" }, names = new[] { "Quartel do Norte" }, high = 0.45f, loot = 60, crates = 3 },
            new Place { kind = PoiKind.Village, pieces = new[] { "santa_luzia" }, names = new[] { "Santa Luzia" }, loot = 100, crates = 2 },
            new Place { kind = PoiKind.Village, pieces = new[] { "balneario" }, names = new[] { "Balneário São Bento" }, apart = "base_naval", apartDistance = 380f, loot = 100, crates = 2 },
            new Place { kind = PoiKind.Village, pieces = new[] { "vila_pescadores" }, names = new[] { "Vila dos Pescadores" }, loot = 100, crates = 2 },
            new Place { kind = PoiKind.Farm, pieces = new[] { "fazenda_palmeiral" }, names = new[] { "Fazenda Palmeiral" }, loot = 48, crates = 1 },
            new Place { kind = PoiKind.Farm, pieces = new[] { "sitio_boa_vista" }, names = new[] { "Sítio Boa Vista" }, loot = 42, crates = 1 },
            new Place { kind = PoiKind.Farm, pieces = new[] { "fazenda_morro" }, names = new[] { "Fazenda do Morro" }, high = 0.1f, loot = 42, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "serraria" }, names = new[] { "Serraria" }, loot = 26, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "torre_vigia_ilha" }, names = new[] { "Torre de Vigia" }, high = 0.4f, loot = 12, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "drive_in" }, names = new[] { "Cine Drive-in" }, beside = "porto", besideDistance = 230f, loot = 30, crates = 1 },
            new Place { kind = PoiKind.GasStation, pieces = new[] { "posto_mare_alta" }, names = new[] { "Posto Maré Alta" }, beside = "porto", besideDistance = 220f, loot = 26, crates = 1 },
            new Place { kind = PoiKind.GasStation, pieces = new[] { "posto_estrada" }, names = new[] { "Posto da Estrada" }, apart = "porto", apartDistance = 360f, loot = 26, crates = 1 },
            new Place { kind = PoiKind.Trader, pieces = new[] { "posto_ze" }, names = new[] { "Posto do Zé" }, beside = "porto", besideDistance = 300f, loot = 6, crates = 0 },
            new Place { kind = PoiKind.Landmark, pieces = new[] { "farol_ilha" }, names = new[] { "Farol" }, high = 0.4f, sea = 74f, loot = 20, crates = 1 },
            new Place { kind = PoiKind.FishingCamp, pieces = new[] { "pesqueiro_a", "pesqueiro_b", "pesqueiro_c" }, names = new[] { "Rancho do Pescador", "Ponta da Rede", "Pesqueiro da Barra" }, loot = 14, crates = 1 },
            new Place { kind = PoiKind.Camp, pieces = new[] { "ninho_a", "ninho_b", "ninho_c", "ninho_d" }, names = new[] { "Ninho Gosmento", "Toca das Pulgas", "Covil do Brutamonte", "Lamaçal" }, loot = 14, crates = 1 },
            new Place { kind = PoiKind.Camp, pieces = new[] { "ninho_e" }, names = new[] { "Gruta Verde" }, loot = 40, crates = 8, den = 11f },
            new Place { kind = PoiKind.SurvivorCamp, pieces = new[] { "abrigo_a", "abrigo_b", "abrigo_c", "abrigo_d", "abrigo_a" }, names = new[] { "Ônibus do Centro", "Refúgio da Mata", "Abrigo do Barco Virado", "Circo Estrela do Sul", "Acampamento da Trilha" }, loot = 14, crates = 1 },
            new Place { kind = PoiKind.Cabin, pieces = new[] { "cabana_a", "cabana_b", "cabana_c", "cabana_d", "cabana_e", "cabana_f", "cabana_a", "cabana_c" }, names = new[] { "Cabana do Caçador", "Casa da Colina", "Casa da Dona Ceiça", "Chalé Serenata", "Ateliê da Magnólia", "Parque da Ilha", "Cabana do Eremita", "Refúgio do Mangue" }, loot = 14, crates = 1 }
        };

        public static bool Fits(Biome biome) => biome == Biome.Island || biome == Biome.Tundra || biome == Biome.Desert;

        public static bool Released(Biome biome) => biome == Biome.Island;

        public static bool Open(Biome biome, int worldGeneration) => worldGeneration >= generation && Fits(biome) && (Released(biome) || trial.Count > 0);

        public static bool Themed(Biome biome, int worldGeneration) => worldGeneration >= generation && Released(biome) && trial.Count == 0;

        public static int NewestFor(int mapIndex)
        {
            Biome biome = Game.data != null && Game.data.maps != null && Game.data.maps.Length > 0 ? Game.data.Map(mapIndex).biome : Biome.Cavern;
            return Open(biome, generation) ? generation : SaveMigration.currentGeneration;
        }

        public static int newest => generation;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            trial.Clear();
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-lugaresNovos");
            if (at < 0 || at + 1 >= args.Length || args[at + 1].StartsWith("-")) return;
            foreach (string entry in args[at + 1].Split(','))
            {
                string[] fields = entry.Split(':');
                if (fields.Length < 2 || !System.Enum.TryParse(fields[0], out PoiKind kind)) continue;
                trial.Add(new Place { kind = kind, pieces = new[] { fields[1] }, names = new[] { fields.Length > 2 ? fields[2] : fields[1] }, near = fields.Length > 3 ? Share(fields[3]) : 0.1f, far = fields.Length > 4 ? Share(fields[4]) : 0.97f });
            }
        }

        static float Share(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

        static IReadOnlyList<Place> For(Biome biome)
        {
            if (trial.Count > 0) return trial;
            return biome == Biome.Island ? island : none;
        }

        public static PoiRule[] Refit(Biome biome, int worldGeneration, int seed, PoiRule[] rules)
        {
            if (!Open(biome, worldGeneration)) return rules;
            IReadOnlyList<Place> places = For(biome);
            var result = new List<PoiRule>(rules);
            for (int i = 0; i < places.Count; i++)
            {
                Place place = places[i];
                string[] order = Shuffled(place.pieces, WorldNoise.Combine(seed, 3301 + i * 17));
                for (int n = 0; n < place.names.Length; n++)
                {
                    string piece = place.names.Length == place.pieces.Length ? place.pieces[n] : order[n % order.Length];
                    AbismoSet set = AbismoLibrary.SetFor(piece);
                    if (set is null) continue;
                    int old = result.FindIndex(rule => rule != null && !rule.fitted && rule.kind == place.kind && rule.count > 0);
                    PoiRule spare = old >= 0 ? result[old] : null;
                    if (old >= 0) result[old] = Shorter(spare);
                    float reach = set.reach;
                    for (int c = 0; c < set.pieces.Length; c++)
                    {
                        AbismoSet inner = AbismoLibrary.SetFor(set.pieces[c].kind);
                        if (!(inner is null)) reach = Mathf.Max(reach, new Vector2(set.pieces[c].position.x, set.pieces[c].position.z).magnitude + inner.reach * 0.8f);
                    }
                    result.Add(new PoiRule { kind = place.kind, count = 1, minReach = place.near, maxReach = place.far > 0f ? place.far : 0.97f, names = new[] { place.names[n] }, layouts = new[] { piece }, footprint = Mathf.Ceil(OnLand(set, reach)) + 2f, fitted = true, spare = spare, wish = place });
                }
            }
            return result.ToArray();
        }

        static float OnLand(AbismoSet set, float reach) => set.shores.Length > 0 && set.seats.Length > 0 && set.seats[0].size.x > 8f ? Mathf.Clamp(set.seats[0].size.x, reach * 0.55f, reach) : reach;

        static string[] Shuffled(string[] pieces, int seed)
        {
            var order = (string[])pieces.Clone();
            var random = new System.Random(seed);
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
            return order;
        }

        static PoiRule Shorter(PoiRule rule)
        {
            string[] names = rule.names != null && rule.names.Length > 1 ? rule.names[1..] : rule.names;
            string[] layouts = rule.layouts != null && rule.layouts.Length > 1 ? rule.layouts[1..] : rule.layouts;
            return new PoiRule { kind = rule.kind, count = rule.count - 1, minReach = rule.minReach, maxReach = rule.maxReach, minSpacing = rule.minSpacing, names = names, layouts = layouts, footprint = rule.footprint };
        }
    }
}
