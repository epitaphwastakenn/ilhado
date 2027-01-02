using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class LootBuilder
    {
        static readonly string[] kinds = { "town", "cabin", "military", "camp", "trader", "bossarena", "landmark", "church", "village", "farm", "fishing", "survivor", "outpost", "gasstation", "crate_pharmacy", "crate_market", "crate_clothing", "crate_police", "crate_tools", "crate_deadzone", "crate_core", "crate_district", "crate_armory", "crate_secreto_azul", "crate_secreto_amarelo", "crate_secreto_vermelho" };
        static readonly string[] cavernKinds = { "castle", "crate_castelo", "crate_nobre", "crate_mina", "crate_vila" };
        static readonly string[] uncommonMods = { "mod_bala_semente", "mod_bala_saltitante", "mod_gatilho_leve", "mod_calibre", "mod_mira_firme", "mod_botas_mola", "mod_pes_ligeiros", "mod_estomago" };
        static readonly string[] rareMods = { "mod_ricochete", "mod_perfurante", "mod_chumbo_grosso", "mod_recuo_foguete", "mod_bala_gosma", "mod_bala_fogo", "mod_pente_sortudo", "mod_vampiro", "mod_sorte", "mod_espinhos", "mod_coracao" };
        static readonly string[] epicMods = { "mod_balas_magneticas", "mod_bala_explosiva", "mod_bala_eletrica", "mod_bumerangue", "mod_tiro_duplo", "mod_pulo_duplo" };

        class MapLoot
        {
            public string id;
            public string[] favorites;
            public string[] pantry;
            public string[] drinks;
            public string[] harvest;
            public string[] clothing;
            public string[] rareClothing;
        }

        class GunPool
        {
            public string[] ids;
            public float[] weights;
        }

        static readonly GunPool fittings = new GunPool { ids = new[] { "mira_holografica", "mira_2x", "luneta", "supressor", "freio_de_boca", "compensador", "quebra_chamas", "empunhadura_vertical", "empunhadura_angular", "bipe", "mira_laser" }, weights = new[] { 2f, 1.6f, 1f, 1f, 1.5f, 1.5f, 1.8f, 1.8f, 1.8f, 1.4f, 1.6f } };
        static readonly GunPool civilian = new GunPool { ids = new[] { "pistola_22", "revolver", "carabina_22", "pistola_45", "escopeta_simples" }, weights = new[] { 3f, 1.8f, 2.4f, 1.8f, 1.5f } };
        static readonly GunPool hunter = new GunPool { ids = new[] { "escopeta_dupla", "besta", "rifle_alavanca", "rifle_caca", "carabina_sks" }, weights = new[] { 2.4f, 2.6f, 2f, 1.5f, 1.1f } };
        static readonly GunPool police = new GunPool { ids = new[] { "pistola", "carabina_9mm", "escopeta_pump", "smg", "rifle_patrulha", "awp" }, weights = new[] { 4f, 1.6f, 1.6f, 1.1f, 0.8f, 0.3f } };
        static readonly GunPool military = new GunPool { ids = new[] { "smg_militar", "fuzil_ak", "fuzil_m4", "fuzil_dmr", "metralhadora", "sniper_50", "lanca_chamas", "bazuca_quadrupla", "minigun", "railgun" }, weights = new[] { 2.4f, 2f, 2f, 1f, 0.7f, 0.45f, 0.07f, 0.045f, 0.05f, 0.03f } };
        static readonly GunPool barracks = new GunPool { ids = new[] { "smg_militar", "fuzil_ak", "fuzil_m4", "fuzil_dmr", "metralhadora" }, weights = new[] { 2.4f, 2f, 2f, 1f, 0.7f } };
        static readonly GunPool armory = new GunPool { ids = new[] { "escopeta_pump", "smg", "rifle_patrulha", "carabina_9mm", "pistola", "awp" }, weights = new[] { 2.3f, 2.1f, 2f, 1.7f, 1.3f, 0.5f } };
        static readonly GunPool forbidden = new GunPool { ids = new[] { "railgun", "minigun", "lanca_chamas", "bazuca_quadrupla" }, weights = new[] { 1f, 1f, 1.3f, 0.8f } };
        static readonly GunPool heavy = new GunPool { ids = new[] { "sniper_50", "metralhadora", "fuzil_dmr", "awp" }, weights = new[] { 1f, 1.2f, 1f, 0.8f } };

        class Context
        {
            public Dictionary<string, ItemDefinition> index;
            public readonly HashSet<string> missing = new HashSet<string>();
        }

        class Draft
        {
            public string id;
            public Vector2Int rolls;
            public Context context;
            public readonly List<LootEntry> entries = new List<LootEntry>();
        }

        public static void Run()
        {
            var context = new Context { index = IndexItems() };
            foreach (MapLoot map in Maps())
            {
                foreach (LootTag tag in System.Enum.GetValues(typeof(LootTag))) Save(WithClothes(Themed(map, tag, context), map, tag));
                foreach (string kind in kinds) Save(WithClothes(Crate(map, kind, context), map, kind));
                if (map.id == familyMap) Save(WithClothes(Crate(map, familyCrate, context), map, familyCrate));
                if (map.id == CavernMap.id) foreach (string kind in cavernKinds) Save(WithClothes(Crate(map, kind, context), map, kind));
                Save(Enemy(map, context));
            }
            foreach (Draft prize in ChampionPrizes(context)) Save(prize);
            if (context.missing.Count > 0) Debug.LogWarning("[Builder] Loot: itens ausentes ignorados: " + string.Join(", ", context.missing.OrderBy(id => id)));
            AssetDatabase.SaveAssets();
        }

        public static void Configure(GroundLoot loot)
        {
            loot.viewPrefab = BuildKit.Load<GameObject>(AssetPaths.groundLootPrefab);
        }

        public static LootTable[] AllTables()
        {
            if (!AssetDatabase.IsValidFolder(AssetPaths.lootFolder)) return new LootTable[0];
            return AssetDatabase.FindAssets("t:LootTable", new[] { AssetPaths.lootFolder }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<LootTable>).Where(table => table != null).OrderBy(table => table.id, System.StringComparer.Ordinal).ToArray();
        }

        public static Dictionary<string, ItemDefinition> IndexItems()
        {
            var result = new Dictionary<string, ItemDefinition>();
            if (!AssetDatabase.IsValidFolder(AssetPaths.itemsFolder)) return result;
            foreach (string guid in AssetDatabase.FindAssets("t:ItemDefinition", new[] { AssetPaths.itemsFolder }))
            {
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (item != null && !string.IsNullOrEmpty(item.id) && !result.ContainsKey(item.id)) result.Add(item.id, item);
            }
            return result;
        }

        static IEnumerable<MapLoot> Maps()
        {
            yield return new MapLoot
            {
                id = "ilha",
                favorites = new[] { "revolver", "escopeta_dupla", "smg", "fuzil_ak" },
                pantry = new[] { "enlatado", "barra_cereal", "frutinhas", "pao", "banana", "maca", "coco", "chocolate" },
                drinks = new[] { "agua", "refrigerante", "suco" },
                harvest = new[] { "milho", "cenoura", "banana", "coco" },
                clothing = new[] { "camiseta", "bermuda", "bone", "oculos_sol", "bandana", "calca_jeans", "moletom" },
                rareClothing = new[] { "calca_cargo", "jaqueta" }
            };
            yield return new MapLoot
            {
                id = "tundra",
                favorites = new[] { "carabina_22", "rifle_caca", "besta", "carabina_sks", "carabina_9mm", "fuzil_dmr" },
                pantry = new[] { "enlatado", "barra_cereal", "carne_assada", "pao", "chocolate", "maca", "cogumelo" },
                drinks = new[] { "agua", "refrigerante", "suco" },
                harvest = new[] { "cenoura", "cogumelo", "maca" },
                clothing = new[] { "moletom", "gorro", "calca_jeans", "ushanka", "camiseta" },
                rareClothing = new[] { "jaqueta", "calca_cargo" }
            };
            yield return new MapLoot
            {
                id = "deserto",
                favorites = new[] { "pistola_45", "escopeta_simples", "rifle_alavanca", "escopeta_pump", "metralhadora", "sniper_50" },
                pantry = new[] { "enlatado", "barra_cereal", "carne_assada", "pao", "milho", "chocolate", "maca" },
                drinks = new[] { "agua", "refrigerante", "suco" },
                harvest = new[] { "milho", "cenoura", "maca" },
                clothing = new[] { "camiseta", "bandana", "oculos_sol", "calca_jeans", "bermuda", "chapeu_cowboy" },
                rareClothing = new[] { "calca_cargo", "jaqueta" }
            };
            yield return new MapLoot
            {
                id = CavernMap.id,
                favorites = new[] { "besta", "escopeta_dupla", "carabina_sks", "escopeta_pump", "fuzil_dmr" },
                pantry = new[] { "cogumelo", "pao", "carne_assada", "enlatado", "maca", "barra_cereal" },
                drinks = new[] { "agua", "suco", "refrigerante" },
                harvest = new[] { "cogumelo", "cenoura", "maca" },
                clothing = new[] { "moletom", "gorro", "bandana", "calca_jeans", "camiseta" },
                rareClothing = new[] { "jaqueta", "calca_cargo" }
            };
        }

        static Draft Themed(MapLoot map, LootTag tag, Context context)
        {
            var t = new Draft { id = GroundLoot.TableId(map.id, tag), rolls = Vector2Int.one, context = context };
            switch (tag)
            {
                case LootTag.Kitchen:
                    Group(t, 46f, map.pantry, 1, 2);
                    Group(t, 28f, map.drinks, 1, 2);
                    if (map.id == "ilha") Group(t, 3f, new[] { "peixe" }, 1, 1);
                    Add(t, "faca", 1, 1, 8f);
                    Add(t, "pano", 1, 4, 7f);
                    Add(t, "coin", 3, 12, 5f);
                    Add(t, "bandagem", 1, 1, 2f);
                    Add(t, "mod_estomago", 1, 1, 0.5f);
                    Add(t, "farinha", 1, 3, 4f);
                    Add(t, "acucar", 1, 2, 3f);
                    Add(t, "queijo", 1, 1, 2.5f);
                    Add(t, "biscoito", 1, 3, 2.5f);
                    Add(t, "geleia", 1, 1, 2f);
                    Add(t, "oleo", 1, 1, 2f);
                    break;
                case LootTag.Bedroom:
                    Group(t, 42f, map.clothing, 1, 1);
                    Group(t, 4f, map.rareClothing, 1, 1);
                    Add(t, "mochila_pequena", 1, 1, 3f);
                    Add(t, "pano", 2, 5, 13f);
                    Add(t, "coin", 5, 20, 14f);
                    Add(t, "taco", 1, 1, 5f);
                    Add(t, "faca", 1, 1, 3f);
                    Add(t, "barra_cereal", 1, 1, 4f);
                    Add(t, "agua", 1, 1, 4f);
                    Add(t, "bandagem", 1, 1, 3f);
                    Add(t, "analgesico", 1, 1, 2f);
                    Guns(t, 0.25f, civilian, map);
                    Ammo(t, 1.8f, 0.12f, 0.3f, civilian);
                    Group(t, 0.8f, uncommonMods, 1, 1);
                    break;
                case LootTag.Living:
                    Add(t, "coin", 5, 20, 17f);
                    Group(t, 18f, map.drinks, 1, 1);
                    Add(t, "barra_cereal", 1, 2, 11f);
                    Add(t, "enlatado", 1, 1, 4f);
                    Add(t, "pano", 2, 5, 12f);
                    Group(t, 14f, map.clothing, 1, 1);
                    Add(t, "taco", 1, 1, 6f);
                    Add(t, "faca", 1, 1, 3f);
                    Add(t, "martelo", 1, 1, 4f);
                    Add(t, "bandagem", 1, 2, 3f);
                    Add(t, "corda", 1, 1, 3f);
                    Add(t, "mochila_pequena", 1, 1, 1.5f);
                    Guns(t, 0.22f, civilian, map);
                    Ammo(t, 1.8f, 0.12f, 0.3f, civilian);
                    Group(t, 0.8f, uncommonMods, 1, 1);
                    Group(t, 0.2f, rareMods, 1, 1);
                    break;
                case LootTag.Bathroom:
                    Add(t, "bandagem", 1, 2, 40f);
                    Add(t, "analgesico", 1, 2, 30f);
                    Add(t, "pano", 2, 5, 27f);
                    Add(t, "kit_medico", 1, 1, 3f);
                    break;
                case LootTag.Pharmacy:
                    Add(t, "bandagem", 1, 3, 45f);
                    Add(t, "analgesico", 1, 2, 28f);
                    Add(t, "kit_medico", 1, 1, 11f);
                    Add(t, "pano", 2, 5, 14f);
                    Add(t, "molotov", 1, 1, 2f);
                    break;
                case LootTag.Market:
                    Group(t, 48f, map.pantry, 1, 3);
                    Group(t, 32f, map.drinks, 1, 3);
                    Add(t, "coin", 5, 20, 9f);
                    Add(t, "pano", 1, 4, 5f);
                    Add(t, "faca", 1, 1, 2f);
                    Add(t, "corda", 1, 2, 2f);
                    Add(t, "mochila_pequena", 1, 1, 1f);
                    break;
                case LootTag.Clothing:
                    Group(t, 62f, map.clothing, 1, 1);
                    Group(t, 9f, map.rareClothing, 1, 1);
                    Add(t, "mochila_pequena", 1, 1, 5f);
                    Add(t, "mochila_viagem", 1, 1, 0.5f);
                    Add(t, "pano", 2, 6, 17f);
                    Add(t, "coin", 5, 20, 6.5f);
                    break;
                case LootTag.Armory:
                    Guns(t, 34f, armory, map);
                    Ammo(t, 34f, 0.3f, 0.6f, armory);
                    Add(t, "colete_policia", 1, 1, 9f);
                    Add(t, "granada", 1, 1, 3f);
                    Add(t, "polvora", 2, 5, 5f);
                    Add(t, "kit_medico", 1, 1, 4f);
                    Add(t, "bandagem", 1, 3, 5f);
                    Group(t, 1.6f, uncommonMods, 1, 1);
                    Group(t, 0.4f, rareMods, 1, 1);
                    Add(t, "mira_holografica", 1, 1, 3f);
                    break;
                case LootTag.Police:
                    Guns(t, 12f, police, map);
                    Ammo(t, 17f, 0.2f, 0.45f, police);
                    Add(t, "colete_policia", 1, 1, 4f);
                    Add(t, "bandagem", 1, 2, 13f);
                    Add(t, "analgesico", 1, 1, 7f);
                    Add(t, "kit_medico", 1, 1, 2.5f);
                    Add(t, "taco", 1, 1, 9f);
                    Add(t, "pe_de_cabra", 1, 1, 6f);
                    Add(t, "bone", 1, 1, 5f);
                    Add(t, "oculos_sol", 1, 1, 4f);
                    Add(t, "coin", 5, 20, 12f);
                    Add(t, "barra_cereal", 1, 2, 9f);
                    Group(t, 11f, map.drinks, 1, 1);
                    Add(t, "polvora", 1, 3, 2f);
                    Group(t, 0.6f, uncommonMods, 1, 1);
                    Add(t, "mira_holografica", 1, 1, 2f);
                    break;
                case LootTag.Military:
                    Guns(t, 0.7f, barracks, map);
                    Ammo(t, 25f, 0.3f, 0.65f, military);
                    Add(t, "granada", 1, 1, 3.5f);
                    Add(t, "c4", 1, 1, 0.3f);
                    Add(t, "colete_tatico", 1, 1, 3f);
                    Add(t, "capacete", 1, 1, 4f);
                    Add(t, "mochila_militar", 1, 1, 2.2f);
                    Add(t, "calca_cargo", 1, 1, 6f);
                    Add(t, "kit_medico", 1, 1, 4f);
                    Add(t, "bandagem", 1, 3, 9f);
                    Add(t, "analgesico", 1, 2, 6f);
                    Add(t, "polvora", 2, 6, 7f);
                    Add(t, "metal", 2, 6, 7f);
                    Add(t, "enlatado", 1, 2, 8f);
                    Add(t, "cantil", 1, 1, 5f);
                    Add(t, "faca", 1, 1, 4f);
                    Group(t, 1f, uncommonMods, 1, 1);
                    Group(t, 0.7f, rareMods, 1, 1);
                    Group(t, 0.1f, epicMods, 1, 1);
                    VehicleAmmo(t, 0.8f);
                    Fittings(t, 5f, 0.05f);
                    Add(t, "mochila_paraquedas", 1, 1, 1.1f);
                    break;
                case LootTag.Hunting:
                    Guns(t, 3.2f, hunter, map);
                    Ammo(t, 12f, 0.2f, 0.4f, hunter);
                    Add(t, "faca", 1, 1, 8f);
                    Add(t, "facao", 1, 1, 6f);
                    Add(t, "machado", 1, 1, 6f);
                    Add(t, "carne_crua", 1, 2, 9f);
                    Add(t, "carne_assada", 1, 2, 5f);
                    Add(t, "cogumelo", 1, 3, 5f);
                    Add(t, "enlatado", 1, 2, 7f);
                    Add(t, "agua", 1, 1, 5f);
                    Add(t, "cantil", 1, 1, 2f);
                    Add(t, "corda", 1, 3, 8f);
                    Add(t, "pano", 1, 4, 6f);
                    Add(t, "madeira", 2, 6, 6f);
                    Add(t, "polvora", 1, 3, 4f);
                    Add(t, "bandagem", 1, 2, 5f);
                    Group(t, 3f, map.rareClothing, 1, 1);
                    Add(t, map.id == "deserto" ? "chapeu_cowboy" : map.id == "tundra" ? "ushanka" : "bone", 1, 1, 3f);
                    Add(t, "mod_lenhador", 1, 1, 0.6f);
                    Group(t, 0.4f, uncommonMods, 1, 1);
                    Add(t, "espada_curta", 1, 1, 1f);
                    Add(t, "alabarda", 1, 1, 0.5f);
                    break;
                case LootTag.Tools:
                    Add(t, "martelo", 1, 1, 12f);
                    Add(t, "pe_de_cabra", 1, 1, 9f);
                    Add(t, "machado", 1, 1, 9f);
                    Add(t, "picareta", 1, 1, 8f);
                    Add(t, "facao", 1, 1, 4f);
                    Add(t, "metal", 2, 5, 21f);
                    Add(t, "corda", 1, 3, 13f);
                    Add(t, "madeira", 3, 8, 13f);
                    Add(t, "pano", 1, 4, 8f);
                    Add(t, "pedra", 2, 6, 4f);
                    Add(t, "polvora", 1, 3, 3f);
                    Add(t, "coin", 3, 12, 4f);
                    Add(t, "mod_lenhador", 1, 1, 1f);
                    Add(t, "kit_reparo", 1, 1, 7f);
                    Add(t, "galao_gasolina", 1, 1, 5f);
                    Add(t, "martelo_guerra", 1, 1, 0.5f);
                    break;
                case LootTag.Garage:
                    Add(t, "metal", 2, 6, 27f);
                    Add(t, "martelo", 1, 1, 10f);
                    Add(t, "picareta", 1, 1, 5f);
                    Add(t, "machado", 1, 1, 4f);
                    Add(t, "taco", 1, 1, 4f);
                    Add(t, "pe_de_cabra", 1, 1, 8f);
                    Add(t, "corda", 1, 3, 10f);
                    Add(t, "pano", 2, 5, 11f);
                    Add(t, "madeira", 3, 8, 9f);
                    Add(t, "polvora", 1, 4, 4f);
                    Add(t, "molotov", 1, 1, 2.5f);
                    Group(t, 6f, map.drinks, 1, 1);
                    Add(t, "coin", 3, 12, 5f);
                    Add(t, "bandagem", 1, 1, 2f);
                    Group(t, 0.5f, uncommonMods, 1, 1);
                    Add(t, "kit_reparo", 1, 1, 10f);
                    Add(t, "galao_gasolina", 1, 1, 13f);
                    break;
                case LootTag.Office:
                    Add(t, "coin", 5, 25, 24f);
                    Group(t, 20f, map.drinks, 1, 1);
                    Add(t, "barra_cereal", 1, 2, 13f);
                    Add(t, "chocolate", 1, 1, 5f);
                    Add(t, "pano", 1, 3, 9f);
                    Group(t, 10f, map.clothing, 1, 1);
                    Add(t, "bandagem", 1, 2, 7f);
                    Add(t, "analgesico", 1, 1, 6f);
                    Add(t, "mochila_pequena", 1, 1, 3f);
                    Add(t, "faca", 1, 1, 2f);
                    Guns(t, 0.25f, civilian, map);
                    Ammo(t, 0.9f, 0.12f, 0.3f, civilian);
                    Group(t, 0.7f, uncommonMods, 1, 1);
                    break;
                case LootTag.Farm:
                    Add(t, "frutinhas", 2, 4, 10f);
                    Group(t, 16f, map.harvest, 1, 3);
                    Group(t, 24f, FarmBuilder.CropsFor(FarmBuilder.MapOf(map.id)), 2, 5);
                    Group(t, 30f, FarmBuilder.SeedsFor(FarmBuilder.MapOf(map.id), false), 2, 5);
                    Group(t, 5f, FarmBuilder.SeedsFor(FarmBuilder.MapOf(map.id), true), 1, 1);
                    Group(t, 9f, new[] { CropBook.hoe, CropBook.wateringCan, CropBook.shears, CropBook.bucket, CropBook.lasso }, 1, 1);
                    Add(t, FarmRules.manure, 2, 5, 6f);
                    Add(t, CropBook.hay, 3, 8, 6f);
                    Add(t, "carne_crua", 1, 2, 9f);
                    Add(t, "machado", 1, 1, 7f);
                    Add(t, "picareta", 1, 1, 4f);
                    Add(t, "martelo", 1, 1, 6f);
                    Add(t, "facao", 1, 1, 8f);
                    Add(t, "madeira", 3, 8, 12f);
                    Add(t, "corda", 1, 3, 12f);
                    Add(t, "pano", 1, 4, 9f);
                    Add(t, "agua", 1, 2, 6f);
                    Add(t, "pedra", 2, 6, 3f);
                    Add(t, "metal", 1, 3, 4f);
                    Add(t, "polvora", 1, 2, 1.5f);
                    Guns(t, 0.7f, new GunPool { ids = new[] { "escopeta_simples", "carabina_22" }, weights = new[] { 1f, 1f } }, map);
                    Ammo(t, 2f, 0.12f, 0.3f, new GunPool { ids = new[] { "escopeta_simples", "carabina_22" }, weights = new[] { 1f, 1f } });
                    Add(t, "mod_lenhador", 1, 1, 0.8f);
                    Add(t, "galao_gasolina", 1, 1, 5f);
                    break;
                case LootTag.Fishing:
                    Add(t, "peixe", 1, 3, 34f);
                    Add(t, FishBook.rodId, 1, 1, 9f);
                    Add(t, "corda", 1, 3, 17f);
                    Add(t, "pano", 1, 4, 10f);
                    Add(t, "faca", 1, 1, 10f);
                    Add(t, "facao", 1, 1, 4f);
                    Add(t, "agua", 1, 2, 8f);
                    Add(t, "enlatado", 1, 1, 5f);
                    Add(t, "madeira", 2, 6, 7f);
                    Add(t, "bandagem", 1, 1, 3f);
                    Add(t, map.id == "tundra" ? "gorro" : "bone", 1, 1, 2f);
                    break;
                case LootTag.Bar:
                    Group(t, 52f, map.drinks, 1, 3);
                    Add(t, "barra_cereal", 1, 2, 10f);
                    Add(t, "enlatado", 1, 1, 4f);
                    Add(t, "coin", 5, 25, 17f);
                    Add(t, "faca", 1, 1, 4f);
                    Add(t, "taco", 1, 1, 4f);
                    Add(t, "pano", 1, 3, 4.5f);
                    Add(t, "molotov", 1, 1, 2.5f);
                    Guns(t, 0.5f, civilian, map);
                    Ammo(t, 1.3f, 0.12f, 0.3f, civilian);
                    break;
                case LootTag.Church:
                    Add(t, "pano", 1, 4, 30f);
                    Add(t, "coin", 5, 20, 32f);
                    Add(t, "agua", 1, 1, 16f);
                    Add(t, "bandagem", 1, 2, 16f);
                    Add(t, "analgesico", 1, 1, 6f);
                    Add(t, "espada_curta", 1, 1, 6f);
                    Add(t, "espada_longa", 1, 1, 4f);
                    Add(t, "alabarda", 1, 1, 1.4f);
                    Add(t, "martelo_guerra", 1, 1, 1.4f);
                    Add(t, "montante", 1, 1, 1.4f);
                    Add(t, "espada_do_heroi", 1, 1, 0.12f);
                    break;
                case LootTag.Camp:
                    Add(t, "coin", 5, 25, 14f);
                    Add(t, "enlatado", 1, 2, 10f);
                    Add(t, "carne_assada", 1, 2, 6f);
                    Group(t, 9f, map.drinks, 1, 2);
                    Add(t, "bandagem", 1, 2, 10f);
                    Add(t, "pano", 1, 4, 8f);
                    Add(t, "corda", 1, 2, 6f);
                    Add(t, "madeira", 2, 6, 6f);
                    Add(t, "metal", 1, 4, 5f);
                    Add(t, "polvora", 1, 4, 5f);
                    Add(t, "faca", 1, 1, 4f);
                    Add(t, "facao", 1, 1, 3f);
                    Add(t, "machado", 1, 1, 2f);
                    Add(t, "molotov", 1, 1, 2f);
                    Ammo(t, 4f, 0.2f, 0.4f, military);
                    Ammo(t, 3f, 0.15f, 0.35f, civilian);
                    Guns(t, 0.8f, civilian, map);
                    Add(t, "mochila_pequena", 1, 1, 1f);
                    Group(t, 1f, uncommonMods, 1, 1);
                    Group(t, 0.2f, rareMods, 1, 1);
                    Add(t, "espada_curta", 1, 1, 1.4f);
                    break;
                case LootTag.Outdoor:
                    Add(t, "coin", 3, 15, 15f);
                    Group(t, 14f, map.drinks, 1, 1);
                    Add(t, "barra_cereal", 1, 1, 8f);
                    Add(t, "enlatado", 1, 1, 5f);
                    Add(t, "pano", 1, 4, 12f);
                    Add(t, "madeira", 2, 6, 11f);
                    Add(t, "pedra", 2, 6, 7f);
                    Add(t, "metal", 1, 4, 8f);
                    Add(t, "corda", 1, 2, 4f);
                    Group(t, 7f, map.clothing, 1, 1);
                    Add(t, "taco", 1, 1, 3f);
                    Add(t, "faca", 1, 1, 2f);
                    Add(t, "bandagem", 1, 1, 3f);
                    Ammo(t, 0.8f, 0.1f, 0.25f, civilian);
                    Guns(t, 0.1f, civilian, map);
                    break;
                case LootTag.Deadzone:
                    Guns(t, 0.6f, forbidden, map);
                    Ammo(t, 7f, 0.25f, 0.5f, forbidden);
                    Guns(t, 1.1f, heavy, map);
                    Guns(t, 1.4f, military, map);
                    Ammo(t, 24f, 0.35f, 0.75f, military);
                    Add(t, "kit_medico", 1, 1, 8f);
                    Add(t, "analgesico", 1, 3, 8f);
                    Add(t, "bandagem", 1, 3, 8f);
                    Add(t, "polvora", 4, 10, 8f);
                    Add(t, "metal", 4, 10, 8f);
                    Add(t, "granada", 1, 2, 5f);
                    Add(t, "c4", 1, 1, 1.2f);
                    Add(t, "pe_de_cabra", 1, 1, 3f);
                    Add(t, "colete_tatico", 1, 1, 2.4f);
                    Add(t, "capacete", 1, 1, 2.4f);
                    Add(t, "mochila_viagem", 1, 1, 1f);
                    Group(t, 2.4f, rareMods, 1, 1);
                    Group(t, 0.8f, epicMods, 1, 1);
                    Add(t, "lamina_azul", 1, 1, 0.12f);
                    Add(t, "lamina_verde", 1, 1, 0.12f);
                    Add(t, "lamina_vermelha", 1, 1, 0.12f);
                    Add(t, "presa_venenosa", 1, 1, 0.3f);
                    VehicleAmmo(t, 1.6f);
                    Fittings(t, 4f, 0.35f);
                    break;
                default:
                    Add(t, "coin", 5, 15, 22f);
                    Group(t, 20f, map.drinks, 1, 1);
                    Group(t, 20f, map.pantry, 1, 1);
                    Add(t, "pano", 1, 4, 16f);
                    Group(t, 12f, map.clothing, 1, 1);
                    Add(t, "corda", 1, 2, 5f);
                    Add(t, "bandagem", 1, 1, 5f);
                    break;
            }
            if (map.id == CavernMap.id) CavernFloor(t, map, tag);
            return t;
        }

        static Draft Crate(MapLoot map, string kind, Context context)
        {
            var t = new Draft { id = map.id + "_" + kind, rolls = new Vector2Int(3, 4), context = context };
            switch (kind)
            {
                case "church":
                    t.rolls = Vector2Int.one;
                    Group(t, 100f, epicMods, 1, 1);
                    break;
                case familyCrate:
                    Family(t, map);
                    break;
                case "crate_pharmacy":
                    Add(t, "bandagem", 2, 4, 40f);
                    Add(t, "analgesico", 1, 3, 28f);
                    Add(t, "kit_medico", 1, 2, 20f);
                    Add(t, "pano", 3, 6, 10f);
                    Add(t, "molotov", 1, 1, 2f);
                    break;
                case "crate_market":
                    Group(t, 44f, map.pantry, 2, 4);
                    Group(t, 30f, map.drinks, 2, 4);
                    Add(t, "coin", 15, 40, 12f);
                    Add(t, "mochila_pequena", 1, 1, 4f);
                    Add(t, "pano", 2, 5, 4f);
                    Add(t, "corda", 1, 3, 3f);
                    Add(t, "faca", 1, 1, 2f);
                    Add(t, "mod_estomago", 1, 1, 1f);
                    Add(t, "espada_curta", 1, 1, 2f);
                    Add(t, "espada_longa", 1, 1, 1f);
                    break;
                case "crate_clothing":
                    Group(t, 44f, map.clothing, 1, 1);
                    Group(t, 22f, map.rareClothing, 1, 1);
                    Add(t, "mochila_pequena", 1, 1, 11f);
                    Add(t, "mochila_viagem", 1, 1, 3f);
                    Add(t, "pano", 3, 7, 12f);
                    Add(t, "coin", 15, 40, 8f);
                    break;
                case "crate_armory":
                    Guns(t, 36f, armory, map);
                    Ammo(t, 32f, 0.4f, 0.8f, armory);
                    Add(t, "colete_policia", 1, 1, 10f);
                    Add(t, "granada", 1, 2, 6f);
                    Add(t, "polvora", 3, 8, 5f);
                    Add(t, "kit_medico", 1, 1, 6f);
                    Group(t, 4f, uncommonMods, 1, 1);
                    Group(t, 2f, rareMods, 1, 1);
                    Add(t, "mira_holografica", 1, 1, 6f);
                    Add(t, SupplyDropSystem.itemId, 1, 1, 0.5f);
                    break;
                case "crate_police":
                    Guns(t, 20f, police, map);
                    Ammo(t, 22f, 0.3f, 0.6f, police);
                    Add(t, "colete_policia", 1, 1, 9f);
                    Add(t, "taco", 1, 1, 9f);
                    Add(t, "pe_de_cabra", 1, 1, 6f);
                    Add(t, "bandagem", 2, 4, 15f);
                    Add(t, "analgesico", 1, 2, 9f);
                    Add(t, "kit_medico", 1, 1, 7f);
                    Add(t, "coin", 15, 40, 14f);
                    Group(t, 4f, uncommonMods, 1, 1);
                    Group(t, 1f, rareMods, 1, 1);
                    Add(t, "mira_holografica", 1, 1, 5f);
                    break;
                case "crate_core":
                    t.rolls = new Vector2Int(4, 6);
                    Guns(t, 13f, forbidden, map);
                    Ammo(t, 15f, 0.5f, 1f, forbidden);
                    Guns(t, 7f, heavy, map);
                    Ammo(t, 12f, 0.6f, 1f, heavy);
                    Add(t, "c4", 1, 2, 7f);
                    Add(t, "kit_medico", 1, 2, 10f);
                    Add(t, "mochila_viagem", 1, 1, 4f);
                    Add(t, "coin", 120, 320, 8f);
                    Group(t, 10f, rareMods, 1, 1);
                    Group(t, 9f, epicMods, 1, 1);
                    Add(t, "lamina_azul", 1, 1, 1.1f);
                    Add(t, "lamina_verde", 1, 1, 1.1f);
                    Add(t, "lamina_vermelha", 1, 1, 1.1f);
                    Add(t, "presa_venenosa", 1, 1, 2f);
                    Add(t, "espada_do_heroi", 1, 1, 0.6f);
                    VehicleAmmo(t, 4f);
                    Fittings(t, 6f, 2f);
                    Add(t, SupplyDropSystem.itemId, 1, 1, 1.2f);
                    break;
                case "crate_secreto_azul":
                    t.rolls = new Vector2Int(5, 6);
                    Guns(t, 18f, forbidden, map);
                    Guns(t, 16f, heavy, map);
                    Ammo(t, 13f, 0.7f, 1f, forbidden, heavy);
                    Add(t, "c4", 1, 3, 13f);
                    Add(t, "kit_medico", 2, 3, 7f);
                    Add(t, "coin", 220, 420, 8f);
                    Group(t, 11f, rareMods, 1, 1);
                    Group(t, 13f, epicMods, 1, 1);
                    Blades(t, 5f, 1.2f);
                    VehicleAmmo(t, 3f);
                    Fittings(t, 6f, 3f);
                    break;
                case "crate_secreto_amarelo":
                    t.rolls = new Vector2Int(6, 7);
                    Guns(t, 24f, forbidden, map);
                    Guns(t, 10f, heavy, map);
                    Ammo(t, 12f, 0.8f, 1f, forbidden, heavy);
                    Add(t, "c4", 2, 4, 11f);
                    Add(t, "kit_medico", 2, 3, 5f);
                    Add(t, "coin", 420, 760, 8f);
                    Add(t, "radio_aereo", 1, 1, 12f);
                    Add(t, "toupeira", 1, 1, 7f);
                    Group(t, 5f, rareMods, 1, 1);
                    Group(t, 19f, epicMods, 1, 1);
                    Blades(t, 10f, 2.6f);
                    VehicleAmmo(t, 3f);
                    Fittings(t, 3f, 3f);
                    break;
                case "crate_secreto_vermelho":
                    t.rolls = new Vector2Int(7, 8);
                    Guns(t, 25f, forbidden, map);
                    Guns(t, 5f, heavy, map);
                    Ammo(t, 10f, 0.9f, 1f, forbidden);
                    Add(t, "c4", 3, 5, 8f);
                    Add(t, "coin", 700, 999, 8f);
                    Add(t, "radio_aereo", 1, 1, 13f);
                    Add(t, "toupeira", 1, 1, 9f);
                    Add(t, "canhao_orbital", 1, 1, 11f);
                    Group(t, 24f, epicMods, 1, 1);
                    Blades(t, 15f, 5f);
                    VehicleAmmo(t, 2f);
                    break;
                case "crate_deadzone":
                    t.rolls = new Vector2Int(3, 5);
                    Guns(t, 2.6f, forbidden, map);
                    Ammo(t, 9f, 0.35f, 0.7f, forbidden);
                    Guns(t, 4f, heavy, map);
                    Guns(t, 6f, military, map);
                    Ammo(t, 24f, 0.5f, 0.9f, military);
                    Add(t, "kit_medico", 1, 2, 11f);
                    Add(t, "analgesico", 2, 4, 6f);
                    Add(t, "granada", 1, 3, 8f);
                    Add(t, "c4", 1, 1, 3f);
                    Add(t, "colete_tatico", 1, 1, 4f);
                    Add(t, "mochila_militar", 1, 1, 4f);
                    Add(t, "polvora", 6, 14, 5f);
                    Group(t, 6f, rareMods, 1, 1);
                    Group(t, 2.4f, epicMods, 1, 1);
                    Add(t, "lamina_azul", 1, 1, 0.35f);
                    Add(t, "lamina_verde", 1, 1, 0.35f);
                    Add(t, "lamina_vermelha", 1, 1, 0.35f);
                    Add(t, "presa_venenosa", 1, 1, 0.8f);
                    VehicleAmmo(t, 2.6f);
                    Fittings(t, 8f, 0.9f);
                    Add(t, "mochila_paraquedas", 1, 1, 2.5f);
                    Add(t, SupplyDropSystem.itemId, 1, 1, 0.4f);
                    break;
                case "crate_district":
                    t.rolls = new Vector2Int(2, 4);
                    Guns(t, 0.5f, forbidden, map);
                    Guns(t, 1.6f, heavy, map);
                    Guns(t, 5f, military, map);
                    Guns(t, 6f, police, map);
                    Ammo(t, 26f, 0.35f, 0.7f, military);
                    Ammo(t, 14f, 0.35f, 0.7f, police);
                    Add(t, "kit_medico", 1, 1, 8f);
                    Add(t, "bandagem", 2, 5, 11f);
                    Add(t, "analgesico", 1, 3, 7f);
                    Add(t, "granada", 1, 2, 6f);
                    Add(t, "polvora", 4, 10, 6f);
                    Add(t, "metal", 5, 12, 8f);
                    Add(t, "coin", 25, 70, 8f);
                    Add(t, "capacete", 1, 1, 3f);
                    Add(t, "galao_gasolina", 1, 1, 4f);
                    Add(t, "kit_reparo", 1, 1, 4f);
                    Group(t, 5f, uncommonMods, 1, 1);
                    Group(t, 2.4f, rareMods, 1, 1);
                    Fittings(t, 4f, 0.3f);
                    break;
                case "castle":
                case "crate_castelo":
                    t.rolls = new Vector2Int(3, 5);
                    Add(t, "espada_curta", 1, 1, 8f);
                    Add(t, "espada_longa", 1, 1, 8f);
                    Add(t, "alabarda", 1, 1, 5f);
                    Add(t, "montante", 1, 1, 4f);
                    Add(t, "martelo_guerra", 1, 1, 4f);
                    Add(t, "besta", 1, 1, 5f);
                    Add(t, "virote", 8, 20, 10f);
                    Add(t, "coin", 20, 60, 15f);
                    Add(t, "bandagem", 2, 4, 9f);
                    Add(t, "kit_medico", 1, 1, 7f);
                    Add(t, "pano", 3, 7, 5f);
                    Add(t, "metal", 4, 10, 6f);
                    Ammo(t, 8f, 0.3f, 0.6f, military, hunter);
                    Group(t, 6f, uncommonMods, 1, 1);
                    Group(t, 4f, rareMods, 1, 1);
                    Group(t, 0.6f, epicMods, 1, 1);
                    Guns(t, 1.6f, barracks, map);
                    Add(t, "mochila_paraquedas", 1, 1, 4f);
                    break;
                case "crate_nobre":
                    t.rolls = new Vector2Int(4, 6);
                    Add(t, "espada_longa", 1, 1, 7f);
                    Add(t, "montante", 1, 1, 7f);
                    Add(t, "alabarda", 1, 1, 7f);
                    Blades(t, 3f, 0.5f);
                    Guns(t, 6f, barracks, map);
                    Guns(t, 1.2f, heavy, map);
                    Ammo(t, 11f, 0.5f, 0.9f, heavy, military);
                    Add(t, "coin", 50, 130, 15f);
                    Add(t, "kit_medico", 1, 2, 9f);
                    Group(t, 13f, rareMods, 1, 1);
                    Group(t, 5f, epicMods, 1, 1);
                    Add(t, "mochila_paraquedas", 1, 1, 6f);
                    Add(t, "mochila_viagem", 1, 1, 4f);
                    break;
                case "crate_mina":
                    Add(t, "metal", 6, 16, 26f);
                    Add(t, "polvora", 4, 10, 14f);
                    Add(t, "picareta", 1, 1, 12f);
                    Add(t, "corda", 2, 5, 10f);
                    Add(t, "granada", 1, 1, 2f);
                    Add(t, "bandagem", 2, 4, 10f);
                    Add(t, "coin", 8, 24, 12f);
                    Group(t, 4f, uncommonMods, 1, 1);
                    Group(t, 1f, rareMods, 1, 1);
                    break;
                case "crate_vila":
                    Group(t, 26f, map.pantry, 2, 4);
                    Group(t, 12f, map.drinks, 1, 3);
                    Add(t, "pano", 3, 7, 12f);
                    Add(t, "coin", 8, 24, 16f);
                    Add(t, "bandagem", 1, 3, 10f);
                    Add(t, "corda", 1, 3, 6f);
                    Add(t, "espada_curta", 1, 1, 4f);
                    Add(t, "faca", 1, 1, 5f);
                    Group(t, 5f, map.rareClothing, 1, 1);
                    Group(t, 3f, uncommonMods, 1, 1);
                    break;
                case "crate_tools":
                    if (map.id == "ilha") Add(t, TreasureSystem.itemId, 1, 1, 0.7f);
                    Add(t, "metal", 4, 10, 24f);
                    Add(t, "corda", 2, 5, 14f);
                    Add(t, "madeira", 5, 12, 12f);
                    Add(t, "martelo", 1, 1, 10f);
                    Add(t, "pe_de_cabra", 1, 1, 9f);
                    Add(t, "machado", 1, 1, 9f);
                    Add(t, "picareta", 1, 1, 9f);
                    Add(t, "facao", 1, 1, 4f);
                    Add(t, "pano", 3, 7, 8f);
                    Add(t, "coin", 15, 40, 5f);
                    Add(t, "mod_lenhador", 1, 1, 3f);
                    Group(t, 2f, uncommonMods, 1, 1);
                    Add(t, "kit_reparo", 1, 1, 8f);
                    Add(t, "galao_gasolina", 1, 1, 6f);
                    break;
                case "military":
                case "bossarena":
                    bool arena = kind == "bossarena";
                    t.rolls = arena ? new Vector2Int(4, 6) : new Vector2Int(3, 5);
                    Guns(t, arena ? 6f : 3.2f, arena ? military : barracks, map);
                    Ammo(t, 28f, 0.4f, 0.85f, military);
                    Add(t, "granada", 1, 2, 10f);
                    Add(t, "c4", 1, 1, arena ? 3f : 1.2f);
                    Add(t, "colete_tatico", 1, 1, 7f);
                    Add(t, "capacete", 1, 1, 7f);
                    Add(t, "mochila_militar", 1, 1, 5f);
                    Add(t, "kit_medico", 1, 1, 10f);
                    Add(t, "bandagem", 2, 4, 8f);
                    Add(t, "polvora", 4, 10, 7f);
                    Add(t, "metal", 4, 10, 6f);
                    Group(t, arena ? 5f : 2f, uncommonMods, 1, 1);
                    Group(t, arena ? 6f : 2.4f, rareMods, 1, 1);
                    Group(t, arena ? 3f : 0.6f, epicMods, 1, 1);
                    Add(t, "galao_gasolina", 1, 1, 4f);
                    Add(t, "kit_reparo", 1, 1, 4f);
                    if (arena) Add(t, "montante", 1, 1, 3f);
                    if (arena) Add(t, "alabarda", 1, 1, 3f);
                    if (arena) Add(t, "martelo_guerra", 1, 1, 3f);
                    if (arena) Add(t, "presa_venenosa", 1, 1, 1.2f);
                    if (arena) Add(t, "espada_do_heroi", 1, 1, 0.7f);
                    if (!arena) VehicleAmmo(t, 2.2f);
                    Fittings(t, arena ? 8f : 13f, arena ? 0.5f : 0.25f);
                    Add(t, "mochila_paraquedas", 1, 1, 3f);
                    Add(t, SupplyDropSystem.itemId, 1, 1, 0.6f);
                    break;
                case "farm":
                case "fishing":
                case "gasstation":
                    if (kind == "fishing") Add(t, "peixe", 2, 3, 26f);
                    if (kind == "fishing") Add(t, FishBook.rodId, 1, 1, 16f);
                    if (kind == "fishing" && map.id == "ilha") Add(t, TreasureSystem.itemId, 1, 1, 1.4f);
                    if (kind == "farm") Add(t, "carne_assada", 2, 4, 14f);
                    if (kind == "farm") Group(t, 16f, map.harvest, 2, 4);
                    if (kind == "gasstation") Add(t, "chocolate", 1, 2, 7f);
                    if (kind == "gasstation") Add(t, "molotov", 1, 2, 10f);
                    if (kind == "gasstation") Add(t, "galao_gasolina", 1, 1, 24f);
                    if (kind == "gasstation") Add(t, "kit_reparo", 1, 1, 12f);
                    if (kind == "gasstation") Add(t, "pe_de_cabra", 1, 1, 12f);
                    if (kind == "farm") Add(t, "galao_gasolina", 1, 1, 7f);
                    Add(t, "machado", 1, 1, 9f);
                    Add(t, "picareta", 1, 1, 8f);
                    Add(t, "corda", 2, 5, 14f);
                    Add(t, "metal", 4, 10, 16f);
                    Add(t, "pano", 3, 7, 10f);
                    Add(t, "coin", 15, 40, 10f);
                    Add(t, "bandagem", 1, 3, 9f);
                    Add(t, "mochila_pequena", 1, 1, 5f);
                    Guns(t, 1.6f, civilian, map);
                    Ammo(t, 3f, 0.2f, 0.4f, civilian);
                    Add(t, "mod_lenhador", 1, 1, 3f);
                    Group(t, 3f, uncommonMods, 1, 1);
                    break;
                case "cabin":
                case "outpost":
                    Guns(t, 5f, hunter, map);
                    Ammo(t, 20f, 0.3f, 0.6f, hunter);
                    Add(t, "carne_assada", 2, 4, 9f);
                    Add(t, "cogumelo", 2, 4, 5f);
                    Add(t, "cantil", 1, 1, 7f);
                    Add(t, "machado", 1, 1, 7f);
                    Add(t, "facao", 1, 1, 7f);
                    Add(t, "corda", 2, 4, 9f);
                    Add(t, "polvora", 2, 6, 8f);
                    Add(t, "bandagem", 1, 3, 9f);
                    Add(t, "kit_medico", 1, 1, 4f);
                    Group(t, 5f, map.rareClothing, 1, 1);
                    Add(t, "mochila_viagem", 1, 1, 1f);
                    Group(t, 4f, uncommonMods, 1, 1);
                    Group(t, 1f, rareMods, 1, 1);
                    Add(t, "espada_curta", 1, 1, 2f);
                    Add(t, "alabarda", 1, 1, 0.8f);
                    break;
                default:
                    Add(t, "coin", 15, 45, 17f);
                    Add(t, "bandagem", 2, 4, 12f);
                    Add(t, "analgesico", 1, 3, 8f);
                    Add(t, "kit_medico", 1, 1, 6f);
                    Add(t, "metal", 4, 10, 10f);
                    Add(t, "polvora", 2, 6, 7f);
                    Add(t, "corda", 2, 4, 5f);
                    Add(t, "molotov", 1, 2, 5f);
                    Add(t, "mochila_pequena", 1, 1, 6f);
                    Group(t, 5f, map.rareClothing, 1, 1);
                    Guns(t, 1.1f, civilian, map);
                    Ammo(t, 5f, 0.25f, 0.5f, civilian);
                    Ammo(t, kind == "camp" ? 8f : 2f, 0.3f, 0.6f, military);
                    Group(t, 5f, uncommonMods, 1, 1);
                    Group(t, 1.6f, rareMods, 1, 1);
                    if (kind == "landmark") Group(t, 0.6f, epicMods, 1, 1);
                    Add(t, "espada_curta", 1, 1, kind == "landmark" ? 5f : 1.6f);
                    Add(t, "espada_longa", 1, 1, kind == "landmark" ? 5f : 1f);
                    Add(t, "montante", 1, 1, kind == "landmark" ? 2.4f : 0.3f);
                    Add(t, "alabarda", 1, 1, kind == "landmark" ? 2.4f : 0.3f);
                    Add(t, "martelo_guerra", 1, 1, kind == "landmark" ? 2.4f : 0.3f);
                    if (kind == "landmark") Add(t, "espada_do_heroi", 1, 1, 0.25f);
                    break;
            }
            if (map.id == CavernMap.id) CavernCrate(t, map, kind);
            return t;
        }

        static Draft Enemy(MapLoot map, Context context)
        {
            var t = new Draft { id = "enemy_" + map.id, rolls = new Vector2Int(1, 1), context = context };
            t.entries.Add(new LootEntry { item = null, min = 0, max = 0, weight = 62f });
            Ammo(t, 5f, 0.08f, 0.2f, military);
            Ammo(t, 6f, 0.1f, 0.25f, civilian, police);
            Group(t, 6f, map.pantry, 1, 1);
            Add(t, "bandagem", 1, 1, 5f);
            Add(t, "pano", 1, 3, 6f);
            Add(t, "metal", 1, 3, 5f);
            Add(t, "polvora", 1, 2, 3.5f);
            Group(t, 1.2f, uncommonMods, 1, 1);
            Group(t, 0.3f, rareMods, 1, 1);
            if (map.id == CavernMap.id) Candeia(t, map, 0f, 3f);
            if (map.id == CavernMap.id) Add(t, "mochila_paraquedas", 1, 1, 0.7f);
            return t;
        }

        static void Group(Draft t, float share, string[] ids, int min, int max)
        {
            string[] present = ids.Where(id => Known(t, id)).ToArray();
            foreach (string id in present) Add(t, id, min, max, share / present.Length);
        }

        static void Blades(Draft t, float share, float hero)
        {
            Group(t, share, new[] { "lamina_azul", "lamina_verde", "lamina_vermelha" }, 1, 1);
            Add(t, "espada_do_heroi", 1, 1, hero);
        }

        static void Fittings(Draft t, float share, float launcher)
        {
            float total = fittings.weights.Sum();
            for (int i = 0; i < fittings.ids.Length; i++) Add(t, fittings.ids[i], 1, 1, share * fittings.weights[i] / total);
            Add(t, "lanca_granadas", 1, 1, launcher);
        }

        static void Guns(Draft t, float share, GunPool pool, MapLoot map)
        {
            float total = 0f;
            var weights = new float[pool.ids.Length];
            for (int i = 0; i < pool.ids.Length; i++)
            {
                if (!Known(t, pool.ids[i])) continue;
                weights[i] = pool.weights[i] * (map.favorites.Contains(pool.ids[i]) ? 1.6f : 1f);
                total += weights[i];
            }
            for (int i = 0; i < weights.Length; i++)
            {
                if (weights[i] > 0f) Add(t, pool.ids[i], 1, 1, share * weights[i] / total);
            }
        }

        static void Ammo(Draft t, float share, float low, float high, params GunPool[] pools)
        {
            var weights = new Dictionary<string, float>();
            foreach (GunPool pool in pools)
            {
                for (int i = 0; i < pool.ids.Length; i++)
                {
                    if (!Known(t, pool.ids[i])) continue;
                    WeaponDefinition weapon = t.context.index[pool.ids[i]].weapon;
                    if (weapon == null || weapon.ammoItem == null) continue;
                    weights.TryGetValue(weapon.ammoItem.id, out float current);
                    weights[weapon.ammoItem.id] = current + pool.weights[i];
                }
            }
            float total = weights.Values.Sum();
            foreach (KeyValuePair<string, float> pair in weights)
            {
                int stack = t.context.index[pair.Key].maxStack;
                Add(t, pair.Key, Mathf.Max(1, Mathf.RoundToInt(stack * low)), Mathf.Max(1, Mathf.RoundToInt(stack * high)), share * pair.Value / total);
            }
        }

        static bool Known(Draft t, string id)
        {
            if (t.context.index.ContainsKey(id)) return true;
            t.context.missing.Add(id);
            return false;
        }

        static void Add(Draft t, string id, int min, int max, float weight)
        {
            if (!t.context.index.TryGetValue(id, out ItemDefinition item))
            {
                t.context.missing.Add(id);
                return;
            }
            foreach (LootEntry entry in t.entries)
            {
                if (entry.item != item) continue;
                entry.weight += weight;
                entry.min = Mathf.Min(entry.min, Mathf.Max(1, min));
                entry.max = Mathf.Max(entry.max, Mathf.Min(max, Mathf.Max(1, item.maxStack)));
                return;
            }
            int stack = Mathf.Max(1, item.maxStack);
            int low = Mathf.Clamp(min, 1, stack);
            t.entries.Add(new LootEntry { item = item, min = low, max = Mathf.Clamp(max, low, stack), weight = weight });
        }

        static void Save(Draft draft)
        {
            ShareHeadgear(draft);
            var table = ScriptableObject.CreateInstance<LootTable>();
            table.name = draft.id;
            table.id = draft.id;
            table.rolls = draft.rolls;
            table.entries = draft.entries.ToArray();
            BuildKit.SaveAsset(table, AssetPaths.lootFolder + "/" + draft.id + ".asset");
        }
    }
}
