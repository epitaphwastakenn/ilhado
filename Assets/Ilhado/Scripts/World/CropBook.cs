using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum CropClimate : byte
    {
        Any,
        Warm,
        Cold,
        Dry,
        Wet,
        Glow
    }

    public sealed class CropPlant
    {
        public string id;
        public string name;
        public string seed;
        public string seedName;
        public int map = CropBook.everywhere;
        public CropClimate climate;
        public float days = 1f;
        public float again;
        public float thirst = 0.5f;
        public int perTile = 4;
        public Vector2Int yield = new Vector2Int(4, 6);
        public Vector2Int seeds = new Vector2Int(1, 2);
        public int price = 8;
        public int seedPrice = 4;
        public float food;
        public float water;
        public float stamina;
        public bool tree;

        public bool regrows => again > 0f;
        public bool eaten => food > 0f || water > 0f;
    }

    [NoAutoStaticsCleanup]
    public static class CropBook
    {
        public const int everywhere = -1;
        public const int islandMap = 0;
        public const int tundraMap = 1;
        public const int desertMap = 2;
        public const int caveMap = 3;
        public const int stages = 4;
        public const float tileSize = 1.5f;

        public const string wheat = "trigo";
        public const string carrot = "cenoura";
        public const string potato = "batata";
        public const string tomato = "tomate";
        public const string corn = "milho";
        public const string pumpkin = "abobora";
        public const string onion = "cebola";
        public const string lettuce = "alface";
        public const string strawberry = "morango";
        public const string pepper = "pimenta";
        public const string sunflower = "girassol";
        public const string rice = "arroz";
        public const string cassava = "mandioca";
        public const string cane = "cana";
        public const string cocoa = "cacau";
        public const string coffee = "cafe";
        public const string pineapple = "abacaxi";
        public const string beet = "beterraba";
        public const string blueberry = "mirtilo";
        public const string cabbage = "repolho";
        public const string date = "tamara";
        public const string watermelon = "melancia";
        public const string cactusFruit = "cacto_fruta";
        public const string glowMushroom = "cogumelo_lume";
        public const string crystalRoot = "raiz_cristal";
        public const string apple = "maca";
        public const string orange = "laranja";
        public const string banana = "banana";

        public const string leather = "couro";
        public const string wool = "la";
        public const string feather = "pena";
        public const string milk = "leite";
        public const string egg = "ovo";
        public const string truffle = "trufa";
        public const string fat = "gordura";
        public const string venom = "veneno";
        public const string sharkTooth = "dente_tubarao";
        public const string crabMeat = "carne_caranguejo";
        public const string glowGoo = "gosma_lume";
        public const string geodeShell = "casca_geodo";
        public const string hay = "feno";

        public const string hoe = "enxada";
        public const string wateringCan = "regador";
        public const string shears = "tesoura_tosa";
        public const string bucket = "balde";
        public const string lasso = "laco";
        public const string saddle = "sela";

        public static readonly string[] products = { leather, wool, feather, milk, egg, truffle, fat, venom, sharkTooth, crabMeat, glowGoo, geodeShell, hay };
        public static readonly string[] tools = { hoe, wateringCan, shears, bucket, lasso, saddle };

        static readonly CropPlant[] plants =
        {
            new CropPlant { id = wheat, name = "Trigo", seed = "semente_trigo", seedName = "Sementes de Trigo", days = 0.6f, yield = new Vector2Int(5, 7), seeds = new Vector2Int(1, 3), price = 6, seedPrice = 3 },
            new CropPlant { id = carrot, name = "Cenoura", seed = "semente_cenoura", seedName = "Sementes de Cenoura", days = 0.5f, yield = new Vector2Int(4, 5), price = 8, seedPrice = 4, food = 12f, water = 4f },
            new CropPlant { id = potato, name = "Batata", seed = "batata_semente", seedName = "Batata-Semente", climate = CropClimate.Cold, days = 0.7f, yield = new Vector2Int(4, 7), price = 8, seedPrice = 4, food = 6f },
            new CropPlant { id = tomato, name = "Tomate", seed = "semente_tomate", seedName = "Sementes de Tomate", climate = CropClimate.Warm, days = 0.8f, again = 0.35f, thirst = 0.4f, yield = new Vector2Int(3, 5), price = 9, seedPrice = 8, food = 9f, water = 9f },
            new CropPlant { id = corn, name = "Milho", seed = "semente_milho", seedName = "Sementes de Milho", climate = CropClimate.Warm, days = 0.9f, yield = new Vector2Int(5, 7), price = 9, seedPrice = 5, food = 10f, water = 2f },
            new CropPlant { id = pumpkin, name = "Abóbora", seed = "semente_abobora", seedName = "Sementes de Abóbora", days = 1.2f, perTile = 1, yield = new Vector2Int(2, 3), price = 28, seedPrice = 12, food = 14f, water = 4f },
            new CropPlant { id = onion, name = "Cebola", seed = "semente_cebola", seedName = "Sementes de Cebola", days = 0.5f, yield = new Vector2Int(4, 5), price = 7, seedPrice = 4, food = 5f },
            new CropPlant { id = lettuce, name = "Alface", seed = "semente_alface", seedName = "Sementes de Alface", climate = CropClimate.Wet, days = 0.35f, thirst = 0.3f, yield = new Vector2Int(3, 4), price = 7, seedPrice = 4, food = 6f, water = 8f },
            new CropPlant { id = strawberry, name = "Morango", seed = "semente_morango", seedName = "Mudas de Morango", days = 0.7f, again = 0.3f, thirst = 0.4f, yield = new Vector2Int(4, 6), price = 10, seedPrice = 12, food = 8f, water = 7f },
            new CropPlant { id = pepper, name = "Pimenta", seed = "semente_pimenta", seedName = "Sementes de Pimenta", climate = CropClimate.Warm, days = 0.8f, again = 0.4f, yield = new Vector2Int(3, 5), price = 12, seedPrice = 10, food = 2f, stamina = 20f },
            new CropPlant { id = sunflower, name = "Girassol", seed = "semente_girassol", seedName = "Sementes de Girassol", climate = CropClimate.Warm, days = 0.9f, yield = new Vector2Int(3, 4), seeds = new Vector2Int(2, 4), price = 14, seedPrice = 6, food = 5f },
            new CropPlant { id = rice, name = "Arroz", seed = "semente_arroz", seedName = "Sementes de Arroz", climate = CropClimate.Wet, days = 0.8f, thirst = 0.3f, yield = new Vector2Int(6, 8), price = 6, seedPrice = 3 },

            new CropPlant { id = cassava, name = "Mandioca", seed = "semente_mandioca", seedName = "Manivas de Mandioca", map = islandMap, climate = CropClimate.Warm, days = 1.1f, thirst = 0.9f, yield = new Vector2Int(5, 8), price = 9, seedPrice = 5 },
            new CropPlant { id = cane, name = "Cana-de-Açúcar", seed = "semente_cana", seedName = "Mudas de Cana", map = islandMap, climate = CropClimate.Wet, days = 1f, again = 0.6f, yield = new Vector2Int(5, 7), price = 9, seedPrice = 8, food = 4f, water = 10f, stamina = 10f },
            new CropPlant { id = cocoa, name = "Cacau", seed = "semente_cacau", seedName = "Muda de Cacaueiro", map = islandMap, climate = CropClimate.Wet, days = 1.8f, again = 0.7f, perTile = 1, yield = new Vector2Int(3, 5), price = 26, seedPrice = 40 },
            new CropPlant { id = coffee, name = "Café", seed = "semente_cafe", seedName = "Mudas de Café", map = islandMap, climate = CropClimate.Warm, days = 1.4f, again = 0.6f, perTile = 2, yield = new Vector2Int(5, 8), price = 14, seedPrice = 24 },
            new CropPlant { id = pineapple, name = "Abacaxi", seed = "semente_abacaxi", seedName = "Coroas de Abacaxi", map = islandMap, climate = CropClimate.Warm, days = 1.2f, thirst = 0.9f, yield = new Vector2Int(3, 4), price = 20, seedPrice = 10, food = 16f, water = 16f },

            new CropPlant { id = beet, name = "Beterraba", seed = "semente_beterraba", seedName = "Sementes de Beterraba", map = tundraMap, climate = CropClimate.Cold, days = 0.6f, yield = new Vector2Int(4, 6), price = 11, seedPrice = 5, food = 9f, water = 3f },
            new CropPlant { id = blueberry, name = "Mirtilo", seed = "semente_mirtilo", seedName = "Mudas de Mirtilo", map = tundraMap, climate = CropClimate.Cold, days = 1.1f, again = 0.45f, perTile = 2, yield = new Vector2Int(6, 9), price = 11, seedPrice = 20, food = 7f, water = 6f },
            new CropPlant { id = cabbage, name = "Repolho", seed = "semente_repolho", seedName = "Sementes de Repolho", map = tundraMap, climate = CropClimate.Cold, days = 0.8f, yield = new Vector2Int(3, 4), price = 15, seedPrice = 6, food = 10f, water = 6f },

            new CropPlant { id = date, name = "Tâmara", seed = "semente_tamara", seedName = "Muda de Tamareira", map = desertMap, climate = CropClimate.Dry, days = 2.5f, again = 0.8f, thirst = 1.5f, perTile = 1, yield = new Vector2Int(8, 12), price = 12, seedPrice = 60, food = 10f, stamina = 15f, tree = true },
            new CropPlant { id = watermelon, name = "Melancia", seed = "semente_melancia", seedName = "Sementes de Melancia", map = desertMap, climate = CropClimate.Warm, days = 1.1f, perTile = 1, yield = new Vector2Int(2, 3), price = 30, seedPrice = 12, food = 14f, water = 40f },
            new CropPlant { id = cactusFruit, name = "Figo-da-Índia", seed = "semente_cacto_fruta", seedName = "Palma de Cacto", map = desertMap, climate = CropClimate.Dry, days = 1.1f, again = 0.5f, thirst = 2f, perTile = 2, yield = new Vector2Int(4, 6), price = 12, seedPrice = 14, food = 8f, water = 18f },

            new CropPlant { id = glowMushroom, name = "Cogumelo-Lume", seed = "semente_cogumelo_lume", seedName = "Esporos de Cogumelo-Lume", map = caveMap, climate = CropClimate.Glow, days = 0.7f, again = 0.45f, yield = new Vector2Int(3, 5), price = 16, seedPrice = 14, food = 9f, stamina = 15f },
            new CropPlant { id = crystalRoot, name = "Raiz de Cristal", seed = "semente_raiz_cristal", seedName = "Lasca de Raiz de Cristal", map = caveMap, climate = CropClimate.Glow, days = 1.5f, perTile = 2, yield = new Vector2Int(2, 3), price = 45, seedPrice = 30, food = 6f, water = 6f, stamina = 40f },

            new CropPlant { id = apple, name = "Maçã", seed = "semente_maca", seedName = "Muda de Macieira", climate = CropClimate.Cold, days = 2.2f, again = 0.7f, thirst = 1f, perTile = 1, yield = new Vector2Int(6, 9), price = 10, seedPrice = 50, food = 14f, water = 8f, tree = true },
            new CropPlant { id = orange, name = "Laranja", seed = "semente_laranja", seedName = "Muda de Laranjeira", climate = CropClimate.Warm, days = 2.2f, again = 0.7f, thirst = 1f, perTile = 1, yield = new Vector2Int(6, 9), price = 10, seedPrice = 50, food = 12f, water = 14f, tree = true },
            new CropPlant { id = banana, name = "Banana", seed = "semente_banana", seedName = "Muda de Bananeira", climate = CropClimate.Warm, days = 1.8f, again = 0.7f, thirst = 0.8f, perTile = 1, yield = new Vector2Int(6, 9), price = 12, seedPrice = 50, food = 18f, water = 2f, stamina = 15f, tree = true }
        };

        static readonly Dictionary<string, CropPlant> byId = new Dictionary<string, CropPlant>();
        static readonly Dictionary<string, CropPlant> bySeed = new Dictionary<string, CropPlant>();

        public static IReadOnlyList<CropPlant> all => plants;

        public static CropPlant Find(string id)
        {
            Index();
            return !string.IsNullOrEmpty(id) && byId.TryGetValue(id, out CropPlant plant) ? plant : null;
        }

        public static CropPlant FromSeed(string id)
        {
            Index();
            return !string.IsNullOrEmpty(id) && bySeed.TryGetValue(id, out CropPlant plant) ? plant : null;
        }

        public static bool GrowsIn(CropPlant plant, int map, bool greenhouse) => greenhouse || plant.map == everywhere || plant.map == map;

        public static float Comfort(CropPlant plant, int map, bool greenhouse)
        {
            if (greenhouse) return 1.15f;
            switch (plant.climate)
            {
                case CropClimate.Warm: return map == tundraMap ? 0.6f : map == caveMap ? 0.75f : 1.15f;
                case CropClimate.Cold: return map == tundraMap ? 1.2f : map == desertMap ? 0.7f : 1f;
                case CropClimate.Dry: return map == desertMap ? 1.2f : map == tundraMap ? 0.6f : 0.85f;
                case CropClimate.Wet: return map == islandMap ? 1.2f : map == desertMap ? 0.7f : 0.9f;
                case CropClimate.Glow: return map == caveMap ? 1.2f : 0.7f;
                default: return map == islandMap ? 1.1f : 1f;
            }
        }

        static void Index()
        {
            if (byId.Count > 0) return;
            for (int i = 0; i < plants.Length; i++)
            {
                byId[plants[i].id] = plants[i];
                bySeed[plants[i].seed] = plants[i];
            }
        }
    }
}
