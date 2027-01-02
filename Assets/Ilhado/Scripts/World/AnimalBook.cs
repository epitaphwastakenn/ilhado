using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum AnimalHome : byte
    {
        Farm,
        Forest,
        Field,
        Beach,
        Fresh,
        Ice,
        Mountain,
        Dunes,
        Cave,
        Shallows,
        OpenSea,
        Deep,
        Air
    }

    public enum AnimalTemper : byte
    {
        Shy,
        Calm,
        Guard,
        Hunter
    }

    public enum AnimalHours : byte
    {
        Any,
        Day,
        Night
    }

    public sealed class AnimalKind
    {
        public string id;
        public string name;
        public int map;
        public AnimalHome home;
        public AnimalHome second;
        public AnimalTemper temper;
        public AnimalHours hours;
        public Vector2Int herd = Vector2Int.one;
        public float share = 1f;
        public float health = 60f;
        public float damage;
        public float walk = 1.4f;
        public float run = 6f;
        public float height = 1f;
        public float length = 1.2f;
        public float alert = 16f;
        public int meat = 1;
        public int hide;
        public string extra;
        public string[] food = new string[0];
        public string product;
        public float productDays = 1f;
        public string young;
        public float grownDays = 3f;
        public bool rides;
        public bool swims;
        public bool flies;

        public bool farmed => food.Length > 0;
    }

    [NoAutoStaticsCleanup]
    public static class AnimalBook
    {
        public const int everywhere = -1;
        public const int islandMap = 0;
        public const int tundraMap = 1;
        public const int desertMap = 2;
        public const int caveMap = 3;
        public const string meatId = "carne_crua";
        public const string hideId = "couro";

        static readonly string[] grass = { "trigo", "feno", "cenoura", "maca", "milho" };
        static readonly string[] grain = { "trigo", "milho", "semente_trigo", "semente_milho" };
        static readonly string[] scraps = { "batata", "cenoura", "milho", "abobora", "maca", "pao" };
        static readonly string[] fruit = { "banana", "frutinhas", "maca", "milho" };

        static readonly AnimalKind[] kinds =
        {
            new AnimalKind { id = "vaca", name = "Vaca", map = everywhere, home = AnimalHome.Farm, temper = AnimalTemper.Calm, herd = new Vector2Int(2, 4), health = 120f, walk = 1.1f, run = 5.5f, height = 1.45f, length = 2.3f, meat = 5, hide = 3, food = grass, product = "leite", young = "bezerro" },
            new AnimalKind { id = "porco", name = "Porco", map = everywhere, home = AnimalHome.Farm, temper = AnimalTemper.Calm, herd = new Vector2Int(2, 4), health = 80f, walk = 1.1f, run = 5f, height = 0.8f, length = 1.4f, meat = 4, hide = 1, food = scraps, product = "trufa", productDays = 2f, young = "leitao", grownDays = 2f },
            new AnimalKind { id = "ovelha", name = "Ovelha", map = everywhere, home = AnimalHome.Farm, temper = AnimalTemper.Shy, herd = new Vector2Int(3, 5), health = 70f, walk = 1.1f, run = 5.5f, height = 1f, length = 1.3f, meat = 3, hide = 1, food = grass, product = "la", productDays = 2f, young = "cordeiro" },
            new AnimalKind { id = "galinha", name = "Galinha", map = everywhere, home = AnimalHome.Farm, temper = AnimalTemper.Shy, herd = new Vector2Int(3, 6), health = 18f, walk = 0.9f, run = 4f, height = 0.45f, length = 0.45f, meat = 1, extra = "pena", food = grain, product = "ovo", young = "pintinho", grownDays = 1.5f },
            new AnimalKind { id = "galo", name = "Galo", map = everywhere, home = AnimalHome.Farm, temper = AnimalTemper.Guard, health = 24f, damage = 4f, walk = 1f, run = 4.5f, height = 0.6f, length = 0.55f, extra = "pena", food = grain, young = "pintinho", grownDays = 1.5f },
            new AnimalKind { id = "cavalo", name = "Cavalo", map = everywhere, home = AnimalHome.Farm, second = AnimalHome.Field, temper = AnimalTemper.Shy, herd = new Vector2Int(2, 3), health = 180f, walk = 1.7f, run = 13f, height = 1.65f, length = 2.4f, alert = 20f, meat = 4, hide = 3, food = grass, young = "potro", grownDays = 4f, rides = true },
            new AnimalKind { id = "papagaio", name = "Papagaio", map = islandMap, home = AnimalHome.Forest, temper = AnimalTemper.Shy, hours = AnimalHours.Day, herd = new Vector2Int(2, 4), health = 14f, walk = 0.6f, run = 8f, height = 0.38f, length = 0.5f, meat = 0, extra = "pena", food = fruit, flies = true },

            new AnimalKind { id = "onca", name = "Onça-Pintada", map = islandMap, home = AnimalHome.Forest, temper = AnimalTemper.Hunter, hours = AnimalHours.Night, share = 0.5f, health = 190f, damage = 26f, walk = 1.6f, run = 9f, height = 0.85f, length = 1.9f, alert = 28f, meat = 3, hide = 3 },
            new AnimalKind { id = "capivara", name = "Capivara", map = islandMap, home = AnimalHome.Fresh, temper = AnimalTemper.Calm, herd = new Vector2Int(3, 6), health = 70f, walk = 1f, run = 5.5f, height = 0.65f, length = 1.2f, alert = 6f, meat = 3, hide = 1, swims = true },
            new AnimalKind { id = "macaco", name = "Macaco-Prego", map = islandMap, home = AnimalHome.Forest, temper = AnimalTemper.Shy, hours = AnimalHours.Day, herd = new Vector2Int(3, 5), health = 36f, walk = 1.4f, run = 6.5f, height = 0.55f, length = 0.6f },
            new AnimalKind { id = "tatu", name = "Tatu", map = islandMap, home = AnimalHome.Field, temper = AnimalTemper.Shy, hours = AnimalHours.Night, health = 46f, walk = 0.8f, run = 3.4f, height = 0.32f, length = 0.7f, alert = 8f },
            new AnimalKind { id = "jacare", name = "Jacaré", map = islandMap, home = AnimalHome.Fresh, temper = AnimalTemper.Hunter, health = 210f, damage = 32f, walk = 0.9f, run = 5.5f, height = 0.45f, length = 2.8f, alert = 11f, meat = 4, hide = 4, swims = true },
            new AnimalKind { id = "tucano", name = "Tucano", map = islandMap, home = AnimalHome.Forest, temper = AnimalTemper.Shy, hours = AnimalHours.Day, herd = new Vector2Int(1, 3), health = 14f, walk = 0.6f, run = 8f, height = 0.42f, length = 0.6f, meat = 0, extra = "pena", flies = true },
            new AnimalKind { id = "javali", name = "Javali", map = islandMap, home = AnimalHome.Forest, temper = AnimalTemper.Guard, herd = new Vector2Int(2, 4), health = 110f, damage = 16f, walk = 1.2f, run = 7f, height = 0.85f, length = 1.4f, alert = 10f, meat = 4, hide = 2 },
            new AnimalKind { id = "caranguejo", name = "Caranguejo", map = islandMap, home = AnimalHome.Beach, temper = AnimalTemper.Shy, herd = new Vector2Int(4, 8), health = 10f, walk = 0.7f, run = 2.6f, height = 0.14f, length = 0.34f, alert = 4f, meat = 0, extra = "carne_caranguejo" },

            new AnimalKind { id = "tamandua", name = "Tamanduá-Bandeira", map = islandMap, home = AnimalHome.Field, second = AnimalHome.Forest, temper = AnimalTemper.Guard, share = 0.7f, health = 130f, damage = 20f, walk = 1f, run = 5f, height = 0.65f, length = 2f, alert = 6f, meat = 3, hide = 2 },
            new AnimalKind { id = "lobo_guara", name = "Lobo-Guará", map = islandMap, home = AnimalHome.Field, temper = AnimalTemper.Shy, hours = AnimalHours.Night, herd = new Vector2Int(1, 2), share = 0.7f, health = 70f, walk = 1.5f, run = 9.5f, height = 1.15f, length = 1.2f, alert = 22f, meat = 1, hide = 2 },

            new AnimalKind { id = "urso_pardo", name = "Urso-Pardo", map = tundraMap, home = AnimalHome.Forest, temper = AnimalTemper.Guard, share = 0.6f, health = 340f, damage = 38f, walk = 1.3f, run = 8f, height = 1.35f, length = 2.3f, alert = 15f, meat = 6, hide = 5 },
            new AnimalKind { id = "urso_polar", name = "Urso-Polar", map = tundraMap, home = AnimalHome.Ice, second = AnimalHome.Beach, temper = AnimalTemper.Hunter, share = 0.5f, health = 400f, damage = 42f, walk = 1.4f, run = 8.2f, height = 1.5f, length = 2.6f, alert = 30f, meat = 6, hide = 6, swims = true },
            new AnimalKind { id = "rena", name = "Rena", map = tundraMap, home = AnimalHome.Field, second = AnimalHome.Forest, temper = AnimalTemper.Shy, herd = new Vector2Int(4, 8), health = 120f, walk = 1.5f, run = 10f, height = 1.3f, length = 2f, alert = 24f, meat = 5, hide = 3 },
            new AnimalKind { id = "raposa_artica", name = "Raposa-do-Ártico", map = tundraMap, home = AnimalHome.Field, temper = AnimalTemper.Shy, herd = new Vector2Int(1, 2), health = 40f, walk = 1.5f, run = 8f, height = 0.45f, length = 0.9f, alert = 18f, hide = 2 },
            new AnimalKind { id = "lebre_artica", name = "Lebre-do-Ártico", map = tundraMap, home = AnimalHome.Field, temper = AnimalTemper.Shy, herd = new Vector2Int(2, 4), health = 16f, walk = 1.2f, run = 8.5f, height = 0.4f, length = 0.5f, alert = 14f, hide = 1 },
            new AnimalKind { id = "coruja_neve", name = "Coruja-das-Neves", map = tundraMap, home = AnimalHome.Forest, temper = AnimalTemper.Shy, hours = AnimalHours.Night, health = 20f, walk = 0.5f, run = 8f, height = 0.55f, length = 0.6f, meat = 0, extra = "pena", flies = true },
            new AnimalKind { id = "foca", name = "Foca", map = tundraMap, home = AnimalHome.Beach, second = AnimalHome.Ice, temper = AnimalTemper.Shy, herd = new Vector2Int(4, 8), health = 80f, walk = 0.7f, run = 2.8f, height = 0.5f, length = 1.6f, alert = 9f, meat = 3, hide = 2, extra = "gordura", swims = true },
            new AnimalKind { id = "leao_marinho", name = "Leão-Marinho", map = tundraMap, home = AnimalHome.Beach, temper = AnimalTemper.Guard, herd = new Vector2Int(3, 6), health = 190f, damage = 20f, walk = 0.9f, run = 4f, height = 1.1f, length = 2.4f, alert = 8f, meat = 5, hide = 3, extra = "gordura", swims = true },
            new AnimalKind { id = "pinguim", name = "Pinguim", map = tundraMap, home = AnimalHome.Ice, second = AnimalHome.Beach, temper = AnimalTemper.Calm, herd = new Vector2Int(6, 12), health = 24f, walk = 0.6f, run = 2.4f, height = 0.7f, length = 0.4f, alert = 4f, extra = "pena", swims = true },

            new AnimalKind { id = "camelo", name = "Camelo", map = desertMap, home = AnimalHome.Dunes, second = AnimalHome.Field, temper = AnimalTemper.Calm, herd = new Vector2Int(2, 4), health = 200f, walk = 1.5f, run = 10f, height = 2f, length = 2.7f, alert = 10f, meat = 5, hide = 3, food = grass, product = "leite", productDays = 2f, young = "camelinho", grownDays = 4f, rides = true },
            new AnimalKind { id = "feneco", name = "Feneco", map = desertMap, home = AnimalHome.Dunes, temper = AnimalTemper.Shy, hours = AnimalHours.Night, herd = new Vector2Int(1, 3), health = 26f, walk = 1.3f, run = 7.5f, height = 0.35f, length = 0.6f, alert = 15f, hide = 1 },
            new AnimalKind { id = "orix", name = "Órix", map = desertMap, home = AnimalHome.Field, second = AnimalHome.Dunes, temper = AnimalTemper.Guard, herd = new Vector2Int(3, 6), health = 140f, damage = 22f, walk = 1.5f, run = 10f, height = 1.25f, length = 1.9f, alert = 20f, meat = 5, hide = 3 },
            new AnimalKind { id = "suricato", name = "Suricato", map = desertMap, home = AnimalHome.Field, temper = AnimalTemper.Shy, hours = AnimalHours.Day, herd = new Vector2Int(4, 8), health = 16f, walk = 1f, run = 5f, height = 0.34f, length = 0.4f, alert = 14f },
            new AnimalKind { id = "hiena", name = "Hiena", map = desertMap, home = AnimalHome.Field, temper = AnimalTemper.Hunter, hours = AnimalHours.Night, herd = new Vector2Int(3, 4), share = 0.5f, health = 90f, damage = 15f, walk = 1.5f, run = 7.8f, height = 0.85f, length = 1.4f, alert = 26f, meat = 2, hide = 2 },
            new AnimalKind { id = "cascavel", name = "Cascavel", map = desertMap, home = AnimalHome.Mountain, second = AnimalHome.Dunes, temper = AnimalTemper.Guard, health = 22f, damage = 12f, walk = 0.6f, run = 2.4f, height = 0.18f, length = 1.3f, alert = 5f, hide = 1, extra = "veneno" },
            new AnimalKind { id = "abutre", name = "Abutre", map = desertMap, home = AnimalHome.Air, temper = AnimalTemper.Shy, hours = AnimalHours.Day, herd = new Vector2Int(2, 4), health = 30f, walk = 0.8f, run = 9f, height = 0.8f, length = 0.9f, extra = "pena", flies = true },
            new AnimalKind { id = "lagarto_sol", name = "Lagarto-do-Sol", map = desertMap, home = AnimalHome.Mountain, temper = AnimalTemper.Shy, hours = AnimalHours.Day, herd = new Vector2Int(1, 3), health = 20f, walk = 0.9f, run = 5f, height = 0.16f, length = 0.7f, alert = 7f, hide = 1 },

            new AnimalKind { id = "axolote_lume", name = "Axolote-Lume", map = caveMap, home = AnimalHome.Fresh, temper = AnimalTemper.Calm, herd = new Vector2Int(2, 5), health = 22f, walk = 0.6f, run = 2.6f, height = 0.25f, length = 0.7f, alert = 4f, extra = "gosma_lume", swims = true },
            new AnimalKind { id = "besouro_geodo", name = "Besouro-Geodo", map = caveMap, home = AnimalHome.Cave, temper = AnimalTemper.Calm, herd = new Vector2Int(2, 4), health = 70f, walk = 0.7f, run = 2.4f, height = 0.5f, length = 0.9f, alert = 4f, meat = 0, extra = "casca_geodo" },
            new AnimalKind { id = "caracol_musgo", name = "Caracol-Musgo", map = caveMap, home = AnimalHome.Cave, temper = AnimalTemper.Calm, herd = new Vector2Int(1, 3), health = 60f, walk = 0.25f, run = 0.4f, height = 1.1f, length = 1.4f, alert = 3f, extra = "cogumelo" },

            new AnimalKind { id = "golfinho", name = "Golfinho", map = islandMap, home = AnimalHome.OpenSea, temper = AnimalTemper.Calm, herd = new Vector2Int(3, 6), health = 120f, walk = 4f, run = 13f, height = 0.7f, length = 2.4f, meat = 0, swims = true },
            new AnimalKind { id = "tartaruga_marinha", name = "Tartaruga-Marinha", map = islandMap, home = AnimalHome.Shallows, second = AnimalHome.Beach, temper = AnimalTemper.Calm, herd = new Vector2Int(1, 3), health = 120f, walk = 1f, run = 3f, height = 0.45f, length = 1.2f, meat = 0, swims = true },
            new AnimalKind { id = "tubarao_tigre", name = "Tubarão-Tigre", map = islandMap, home = AnimalHome.OpenSea, second = AnimalHome.Deep, temper = AnimalTemper.Hunter, health = 320f, damage = 36f, walk = 3f, run = 9f, height = 1f, length = 3.8f, alert = 26f, meat = 6, hide = 3, extra = "dente_tubarao", swims = true },
            new AnimalKind { id = "baleia_jubarte", name = "Baleia-Jubarte", map = islandMap, home = AnimalHome.Deep, temper = AnimalTemper.Calm, herd = new Vector2Int(1, 2), share = 0.4f, health = 2400f, walk = 2.4f, run = 6f, height = 3.2f, length = 13f, meat = 0, swims = true },
            new AnimalKind { id = "arraia", name = "Arraia", map = islandMap, home = AnimalHome.Shallows, temper = AnimalTemper.Guard, herd = new Vector2Int(1, 3), health = 50f, damage = 12f, walk = 1.4f, run = 5f, height = 0.25f, length = 1.5f, alert = 3f, swims = true },
            new AnimalKind { id = "agua_viva", name = "Água-Viva", map = everywhere, home = AnimalHome.OpenSea, temper = AnimalTemper.Calm, herd = new Vector2Int(6, 12), health = 8f, damage = 6f, walk = 0.3f, run = 0.3f, height = 0.5f, length = 0.4f, meat = 0, swims = true },
            new AnimalKind { id = "polvo", name = "Polvo", map = islandMap, home = AnimalHome.Deep, second = AnimalHome.Shallows, temper = AnimalTemper.Shy, health = 60f, walk = 1f, run = 6f, height = 0.5f, length = 1.4f, alert = 7f, meat = 2, swims = true },
            new AnimalKind { id = "orca", name = "Orca", map = tundraMap, home = AnimalHome.OpenSea, second = AnimalHome.Deep, temper = AnimalTemper.Calm, herd = new Vector2Int(2, 4), health = 900f, damage = 50f, walk = 3.5f, run = 12f, height = 2f, length = 6.5f, meat = 0, swims = true },
            new AnimalKind { id = "narval", name = "Narval", map = tundraMap, home = AnimalHome.Deep, second = AnimalHome.OpenSea, temper = AnimalTemper.Shy, herd = new Vector2Int(2, 4), health = 300f, walk = 2.4f, run = 7f, height = 1.1f, length = 4.2f, meat = 0, swims = true },
            new AnimalKind { id = "tubarao_martelo", name = "Tubarão-Martelo", map = desertMap, home = AnimalHome.OpenSea, second = AnimalHome.Deep, temper = AnimalTemper.Hunter, herd = new Vector2Int(1, 3), health = 260f, damage = 30f, walk = 3f, run = 9f, height = 0.9f, length = 3.4f, alert = 24f, meat = 5, hide = 3, extra = "dente_tubarao", swims = true },
            new AnimalKind { id = "jamanta", name = "Jamanta", map = desertMap, home = AnimalHome.OpenSea, temper = AnimalTemper.Calm, herd = new Vector2Int(1, 3), health = 260f, walk = 2.2f, run = 6f, height = 0.6f, length = 4f, meat = 0, swims = true },
            new AnimalKind { id = "peixe_boi", name = "Peixe-Boi", map = desertMap, home = AnimalHome.Shallows, temper = AnimalTemper.Calm, herd = new Vector2Int(1, 3), health = 260f, walk = 0.9f, run = 3f, height = 1f, length = 2.9f, alert = 3f, meat = 0, swims = true },
            new AnimalKind { id = "peixe_lua", name = "Peixe-Lua", map = islandMap, home = AnimalHome.OpenSea, second = AnimalHome.Deep, temper = AnimalTemper.Calm, herd = new Vector2Int(1, 2), share = 0.5f, health = 160f, walk = 0.5f, run = 1.4f, height = 2.6f, length = 2.2f, meat = 0, swims = true },
            new AnimalKind { id = "enguia_lume", name = "Enguia-Lume", map = caveMap, home = AnimalHome.Deep, temper = AnimalTemper.Guard, herd = new Vector2Int(1, 2), health = 140f, damage = 22f, walk = 1.6f, run = 6f, height = 0.4f, length = 3.6f, alert = 6f, extra = "gosma_lume", swims = true }
        };

        static readonly Dictionary<string, AnimalKind> byId = new Dictionary<string, AnimalKind>();

        public static IReadOnlyList<AnimalKind> all => kinds;

        public static AnimalKind Find(string id)
        {
            if (byId.Count == 0) for (int i = 0; i < kinds.Length; i++) byId[kinds[i].id] = kinds[i];
            return !string.IsNullOrEmpty(id) && byId.TryGetValue(id, out AnimalKind kind) ? kind : null;
        }

        public static bool LivesIn(AnimalKind kind, int map) => kind.map == map || kind.map == everywhere && map != caveMap;

        public static void Collect(int map, AnimalHome home, List<AnimalKind> into)
        {
            for (int i = 0; i < kinds.Length; i++)
            {
                AnimalKind kind = kinds[i];
                if (!LivesIn(kind, map) || kind.home == AnimalHome.Farm && home != AnimalHome.Farm && kind.second != home) continue;
                if (kind.home == home || kind.second == home && kind.second != AnimalHome.Farm) into.Add(kind);
            }
        }
    }
}
