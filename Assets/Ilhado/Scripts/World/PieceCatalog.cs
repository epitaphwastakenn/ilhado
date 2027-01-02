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
            public float lake;
            public float inland;
            public float cut;
            public float first;
            public float north;
            public string group;
            public float groupDistance;
            public bool family;
        }

        public const int generation = 5;
        public const int tundraGeneration = 6;
        public const int oceanGeneration = 7;

        const float skirt = 4f;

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

        static readonly Place[] tundra =
        {
            new Place { kind = PoiKind.Landmark, pieces = new[] { "rede_aurora" }, names = new[] { "Rede Aurora" }, high = 1.8f, cut = 0.7f, first = 150f, loot = 40, crates = 2 },
            new Place { kind = PoiKind.Town, pieces = new[] { "pedra_fria" }, names = new[] { "Pedra Fria" }, inland = 30f, first = 90f, loot = 230, crates = 9 },
            new Place { kind = PoiKind.Military, pieces = new[] { "mansao" }, names = new[] { "Villa Bellacorte" }, high = 1f, cut = 0.3f, apart = "pedra_fria", apartDistance = 430f, family = true, loot = 150, crates = 16 },
            new Place { kind = PoiKind.Airfield, pieces = new[] { "estacao_polar" }, names = new[] { "Estação Polar" }, loot = 100, crates = 5 },
            new Place { kind = PoiKind.Military, pieces = new[] { "bunker_boreal" }, names = new[] { "Bunker Boreal" }, loot = 85, crates = 5 },
            new Place { kind = PoiKind.Village, pieces = new[] { "vila_geada" }, names = new[] { "Vila Geada" }, loot = 80, crates = 2 },
            new Place { kind = PoiKind.Village, pieces = new[] { "vale_branco" }, names = new[] { "Vale Branco" }, high = 0.1f, loot = 80, crates = 2 },
            new Place { kind = PoiKind.Village, pieces = new[] { "sao_nicolau" }, names = new[] { "São Nicolau" }, loot = 80, crates = 2 },
            new Place { kind = PoiKind.Farm, pieces = new[] { "fazenda_geada" }, names = new[] { "Fazenda Geada" }, loot = 42, crates = 1 },
            new Place { kind = PoiKind.Farm, pieces = new[] { "sitio_do_alce" }, names = new[] { "Sítio do Alce" }, loot = 42, crates = 1 },
            new Place { kind = PoiKind.Farm, pieces = new[] { "fazenda_boreal" }, names = new[] { "Fazenda Boreal" }, loot = 42, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "serraria_neve" }, names = new[] { "Serraria" }, loot = 26, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "torre_vigia_neve" }, names = new[] { "Torre de Vigia" }, high = 0.4f, loot = 12, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "mercado_neve" }, names = new[] { "Mercado Abandonado" }, beside = "pedra_fria", besideDistance = 260f, loot = 30, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "retransmissor_a" }, names = new[] { "Retransmissor Norte" }, high = 0.1f, north = 0.08f, group = "rele", groupDistance = 330f, loot = 8, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "retransmissor_b" }, names = new[] { "Retransmissor do Lago" }, lake = 60f, group = "rele", groupDistance = 330f, loot = 8, crates = 1 },
            new Place { kind = PoiKind.Outpost, pieces = new[] { "retransmissor_c" }, names = new[] { "Retransmissor da Serra" }, high = 0.8f, group = "rele", groupDistance = 330f, loot = 8, crates = 1 },
            new Place { kind = PoiKind.GasStation, pieces = new[] { "posto_aurora" }, names = new[] { "Posto Aurora" }, beside = "pedra_fria", besideDistance = 230f, loot = 26, crates = 1 },
            new Place { kind = PoiKind.GasStation, pieces = new[] { "posto_fim" }, names = new[] { "Posto do Fim da Estrada" }, apart = "pedra_fria", apartDistance = 380f, loot = 26, crates = 1 },
            new Place { kind = PoiKind.Trader, pieces = new[] { "cabana_nina" }, names = new[] { "Cabana da Nina" }, beside = "pedra_fria", besideDistance = 300f, loot = 6, crates = 0 },
            new Place { kind = PoiKind.FishingCamp, pieces = new[] { "pesca_gelo_a", "pesca_gelo_b", "pesca_gelo_c" }, names = new[] { "Pesca no Gelo", "Rancho do Fiorde", "Porto das Focas" }, lake = 26f, loot = 14, crates = 1 },
            new Place { kind = PoiKind.Camp, pieces = new[] { "ninho_neve_a", "ninho_neve_b", "ninho_neve_c", "ninho_neve_d", "ninho_neve_e" }, names = new[] { "Toca dos Lobos", "Caverna do Yeti", "Poça Congelada", "Vigília Branca", "Ninho de Gelo" }, loot = 14, crates = 1 },
            new Place { kind = PoiKind.SurvivorCamp, pieces = new[] { "abrigo_neve_a", "abrigo_neve_b", "abrigo_neve_c", "abrigo_neve_d" }, names = new[] { "Acampamento Gelado", "Abrigo da Nevasca", "Refúgio do Caçador", "Barracas da Encosta" }, loot = 14, crates = 1 },
            new Place { kind = PoiKind.Cabin, pieces = new[] { "chale_a", "chale_b", "chale_c", "chale_d", "chale_e", "chale_f" }, names = new[] { "Cabana do Lenhador", "Abrigo do Caçador", "Cabana do Lago", "Refúgio Nevado", "Chalé do Pinheiral", "Casa da Neve" }, loot = 14, crates = 1 }
        };

        public static bool Fits(Biome biome) => biome == Biome.Island || biome == Biome.Tundra || biome == Biome.Desert;

        public static bool Released(Biome biome) => biome == Biome.Island || biome == Biome.Tundra;

        public static int First(Biome biome) => biome == Biome.Tundra ? tundraGeneration : generation;

        public static bool Open(Biome biome, int worldGeneration) => worldGeneration >= First(biome) && Fits(biome) && (Released(biome) || trial.Count > 0);

        public static bool Themed(Biome biome, int worldGeneration) => worldGeneration >= First(biome) && Released(biome) && trial.Count == 0;

        public static int NewestFor(int mapIndex)
        {
            Biome biome = Game.data != null && Game.data.maps != null && Game.data.maps.Length > 0 ? Game.data.Map(mapIndex).biome : Biome.Cavern;
            return Fits(biome) ? oceanGeneration : SaveMigration.currentGeneration;
        }

        public static int newest => oceanGeneration;

        public static bool Wide(Biome biome, int worldGeneration) => worldGeneration >= oceanGeneration && Fits(biome);

        public static int LandGeneration(Biome biome, int worldGeneration) => !Wide(biome, worldGeneration) ? worldGeneration : Open(biome, First(biome)) ? First(biome) : SaveMigration.currentGeneration;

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
            return biome == Biome.Island ? island : biome == Biome.Tundra ? tundra : none;
        }

        public static PoiRule[] Refit(Biome biome, int worldGeneration, int seed, PoiRule[] rules)
        {
            if (!Open(biome, worldGeneration)) return rules;
            IReadOnlyList<Place> places = For(biome);
            var result = new List<PoiRule>(rules);
            var absent = new Dictionary<PoiKind, int>();
            for (int i = 0; i < places.Count; i++)
            {
                Place place = places[i];
                string[] order = Shuffled(place.pieces, WorldNoise.Combine(seed, 3301 + i * 17));
                for (int n = 0; n < place.names.Length; n++)
                {
                    string piece = place.names.Length == place.pieces.Length ? place.pieces[n] : order[n % order.Length];
                    AbismoSet set = AbismoLibrary.SetFor(piece);
                    absent.TryGetValue(place.kind, out int gone);
                    absent[place.kind] = set is null ? gone + 1 : gone;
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
                    result.Add(new PoiRule { kind = place.kind, count = 1, minReach = place.near, maxReach = place.far > 0f ? place.far : 0.97f, names = new[] { place.names[n] }, layouts = new[] { piece }, footprint = Mathf.Ceil(OnLand(set, biome == Biome.Tundra ? Trimmed(set, reach) : reach)) + 2f, fitted = true, spare = spare, wish = place });
                }
            }
            if (biome == Biome.Tundra && Themed(biome, worldGeneration)) Retire(result, absent);
            return result.ToArray();
        }

        static void Retire(List<PoiRule> rules, Dictionary<PoiKind, int> absent)
        {
            for (int i = 0; i < rules.Count; i++)
            {
                PoiRule rule = rules[i];
                if (rule == null || rule.fitted || !absent.TryGetValue(rule.kind, out int left)) continue;
                int kept = Mathf.Min(rule.count, left);
                absent[rule.kind] = left - kept;
                while (rule.count > kept) rule = Shorter(rule);
                rules[i] = rule;
            }
        }

        static float Trimmed(AbismoSet set, float reach) => set.seats.Length > 0 && !set.follows && set.seats[0].size.x > 12f ? Mathf.Min(reach, set.seats[0].size.x + skirt) : reach;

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
