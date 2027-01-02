using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    public enum SeaSeat : byte
    {
        Bottom,
        Afloat
    }

    [NoAutoStaticsCleanup]
    public static class SeaCatalog
    {
        public sealed class Place
        {
            public string piece;
            public string name;
            public SeaSeat seat;
            public float radius = 20f;
            public float water = 10f;
            public int biomes = all;
            public int loot = 14;
            public int crates = 2;
        }

        const int island = 1;
        const int tundra = 2;
        const int desert = 4;
        const int all = island | tundra | desert;

        static readonly Place[] places =
        {
            new Place { piece = "plataforma", name = "Plataforma Abandonada", seat = SeaSeat.Afloat, radius = 36f, water = 14f, loot = 34, crates = 3 },
            new Place { piece = "naufragio", name = "Naufrágio", radius = 62f, water = 20f, loot = 34, crates = 3 },
            new Place { piece = "ilhota_farol", name = "Farol da Ilhota", seat = SeaSeat.Afloat, radius = 36f, water = 8f, loot = 22 },
            new Place { piece = "aviao_afundado", name = "Avião Afundado", radius = 32f, water = 11f, loot = 20 },
            new Place { piece = "ossada", name = "Ossada de Baleia", radius = 34f, water = 13f, loot = 16 },
            new Place { piece = "posto_flutuante", name = "Posto Flutuante", seat = SeaSeat.Afloat, radius = 30f, water = 7f, loot = 20 },
            new Place { piece = "templo_raso", name = "Templo Raso", seat = SeaSeat.Afloat, radius = 32f, water = 6f, biomes = desert, loot = 24 },
            new Place { piece = "baleeiro_gelo", name = "Baleeiro Preso no Gelo", seat = SeaSeat.Afloat, radius = 36f, water = 6f, biomes = tundra, loot = 28 }
        };

        public static List<Place> For(Biome biome)
        {
            var result = new List<Place>();
            foreach (Place place in places) if ((place.biomes & 1 << (int)biome) != 0) result.Add(place);
            return result;
        }
    }
}
