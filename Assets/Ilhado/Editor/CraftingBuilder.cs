using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CraftingBuilder
    {
        class RecipeDraft
        {
            public string id;
            public string result;
            public int amount;
            public string category;
            public CraftingStationKind station;
            public (string id, int amount)[] ingredients;
            public float seconds;
            public bool burns;
            public string pan;
        }

        public static void Run()
        {
            Dictionary<string, ItemDefinition> index = LootBuilder.IndexItems();
            var missing = new HashSet<string>();
            var recipes = new List<CraftingRecipe>();
            RecipeDraft[] drafts = Drafts().ToArray();
            VerifyReachable(drafts);
            foreach (RecipeDraft draft in drafts)
            {
                CraftingRecipe recipe = Build(draft, index, missing);
                if (recipe != null) recipes.Add(recipe);
            }
            if (missing.Count > 0) Debug.LogWarning("[Builder] Fabricação: receitas sem os itens " + string.Join(", ", missing.OrderBy(id => id)) + " foram ignoradas.");
            var database = ScriptableObject.CreateInstance<CraftingDatabase>();
            database.name = "Crafting";
            database.recipes = recipes.ToArray();
            BuildKit.SaveAsset(database, AssetPaths.craftingDatabase);
            AssetDatabase.SaveAssets();
        }

        static CraftingRecipe Build(RecipeDraft draft, Dictionary<string, ItemDefinition> index, HashSet<string> missing)
        {
            bool complete = true;
            if (!index.TryGetValue(draft.result, out ItemDefinition result))
            {
                missing.Add(draft.result);
                complete = false;
            }
            var ingredients = new List<Ingredient>();
            foreach ((string id, int amount) in draft.ingredients)
            {
                if (!index.TryGetValue(id, out ItemDefinition item))
                {
                    missing.Add(id);
                    complete = false;
                    continue;
                }
                ingredients.Add(new Ingredient(item, amount));
            }
            if (!complete) return null;
            return new CraftingRecipe { id = draft.id, result = result, amount = draft.amount, category = draft.category, station = draft.station, ingredients = ingredients.ToArray(), seconds = draft.seconds, burns = draft.burns, pan = KitchenStations.Pan(draft.pan) };
        }

        static void VerifyReachable(RecipeDraft[] drafts)
        {
            string[] duplicated = drafts.GroupBy(draft => draft.id).Where(group => group.Count() > 1).Select(group => group.Key).ToArray();
            if (duplicated.Length > 0) throw new System.InvalidOperationException("[Builder] Fabricação: receitas repetidas " + string.Join(", ", duplicated));
            var log = new System.Text.StringBuilder();
            HashSet<string> bare = Closure(drafts, new[] { "madeira", "pedra" }, log);
            foreach (string id in new[] { "bancada", "fogueira", "picareta", "machado", "metal", "bigorna", "bancada_armas", "martelo", "caixa_madeira" })
            {
                if (!bare.Contains(id)) throw new System.InvalidOperationException("[Builder] Fabricação: um jogador pelado não consegue chegar em " + id);
            }
            HashSet<string> looted = Closure(drafts, new[] { "madeira", "pedra", "pano", "polvora", "carne_crua", "camiseta", "peixe", "milho", "cogumelo", "cenoura", "agua", "galao_gasolina", "supressor", VolcanoDeposit.itemId }.Concat(fishDishes.Select(dish => dish.id)).Concat(KitchenBook.Gathered()).Concat(AnimalGoods()).Concat(new[] { "forno_barro", "moinho_mao", "mesa_preparo", "batedeira" }).Concat(SuperRelicBuilder.Pieces()).ToArray(), null);
            string[] stuck = drafts.Where(draft => !looted.Contains(draft.result) || !Usable(draft, looted)).Select(draft => draft.id).ToArray();
            if (stuck.Length > 0) throw new System.InvalidOperationException("[Builder] Fabricação: receitas inalcançáveis " + string.Join(", ", stuck));
            Debug.Log("[Check] Fabricação: só com madeira e pedra do mapa" + log + "; com pano, pólvora e carne achados, todas as " + drafts.Length + " receitas são alcançáveis");
        }

        static IEnumerable<string> AnimalGoods() => AnimalBook.all.SelectMany(kind => new[] { kind.product, kind.extra, AnimalBook.hideId, CropBook.hay }).Where(id => !string.IsNullOrEmpty(id)).Distinct();

        static HashSet<string> Closure(RecipeDraft[] drafts, string[] start, System.Text.StringBuilder log)
        {
            var known = new HashSet<string>(start);
            bool grew = true;
            while (grew)
            {
                grew = (known.Contains("picareta_pedra") || known.Contains("picareta")) && known.Add("metal");
                if (grew) log?.Append(" > metal (minério com picareta)");
                foreach (RecipeDraft draft in drafts)
                {
                    if (known.Contains(draft.result) || !Usable(draft, known)) continue;
                    known.Add(draft.result);
                    log?.Append(" > ").Append(draft.result);
                    grew = true;
                }
            }
            return known;
        }

        static bool Usable(RecipeDraft draft, HashSet<string> known)
        {
            string station = CraftingStation.ItemIdOf(draft.station);
            return (station == null || known.Contains(station)) && draft.ingredients.All(ingredient => known.Contains(ingredient.id));
        }

        public static float MaterialCost(string itemId, System.Func<string, float> price) => MaterialCost(Drafts().ToArray(), itemId, price, 0);

        static float MaterialCost(RecipeDraft[] drafts, string itemId, System.Func<string, float> price, int depth)
        {
            float cheapest = 0f;
            foreach (RecipeDraft draft in drafts)
            {
                if (draft.result != itemId || depth > 4) continue;
                float total = 0f;
                bool known = true;
                foreach ((string id, int amount) in draft.ingredients)
                {
                    float bought = price(id);
                    float made = MaterialCost(drafts, id, price, depth + 1);
                    float unit = bought > 0f && made > 0f ? Mathf.Min(bought, made) : Mathf.Max(bought, made);
                    known &= unit > 0f;
                    total += unit * amount;
                }
                float each = total / Mathf.Max(1, draft.amount);
                if (known && (cheapest <= 0f || each < cheapest)) cheapest = each;
            }
            return cheapest;
        }

        static readonly (string id, int used, int made)[] fishDishes = { ("sardinha", 2, 1), ("tilapia", 1, 1), ("truta", 1, 1), ("bagre_cego", 1, 1), ("robalo", 1, 2), ("tucunare", 1, 2), ("salmao", 1, 2), ("atum", 1, 4) };

        static IEnumerable<RecipeDraft> Drafts()
        {
            const CraftingStationKind hand = CraftingStationKind.Hand;
            const CraftingStationKind bench = CraftingStationKind.Bench;
            const CraftingStationKind weapons = CraftingStationKind.WeaponBench;
            const CraftingStationKind anvil = CraftingStationKind.Anvil;
            yield return Recipe(hand, "bandagem", 1, "Médico", ("pano", 2));
            yield return Recipe(hand, "pano", 3, "Materiais", ("camiseta", 1));
            yield return Recipe(hand, "corda", 1, "Materiais", ("pano", 3));
            yield return Recipe(hand, "bancada", 1, "Construção", ("madeira", 25), ("pedra", 5));
            yield return Recipe(hand, "fogueira", 1, "Construção", ("madeira", 8), ("pedra", 3));
            yield return Recipe(hand, "taco", 1, "Armas", ("madeira", 10));
            yield return Recipe(hand, "tocha_parede", 2, "Construção", ("madeira", 6));
            yield return Recipe(hand, "tocha_chao", 1, "Construção", ("madeira", 8));
            yield return Recipe(bench, "picareta_pedra", 1, "Ferramentas", ("madeira", 12), ("pedra", 15));
            yield return Recipe(bench, "machado_pedra", 1, "Ferramentas", ("madeira", 12), ("pedra", 12));
            yield return Recipe(bench, "bigorna", 1, "Construção", ("metal", 15), ("madeira", 15), ("pedra", 10));
            yield return Recipe(bench, "bancada_armas", 1, "Construção", ("madeira", 25), ("metal", 15));
            yield return Recipe(bench, "caixa_madeira", 1, "Construção", ("madeira", 20));
            yield return Recipe(bench, "caixa_metal", 1, "Construção", ("metal", 25));
            yield return Recipe(bench, "cama", 1, "Construção", ("pano", 15), ("madeira", 10));
            yield return Recipe(bench, "bandeira", 1, "Construção", ("madeira", 10), ("pano", 5), ("metal", 5));
            yield return Recipe(bench, "cadeado", 1, "Construção", ("metal", 6));
            yield return Recipe(bench, "teclado", 1, "Construção", ("metal", 12));
            yield return Recipe(bench, FishBook.rodId, 1, "Ferramentas", ("madeira", 8), ("corda", 2), ("metal", 1));
            yield return Recipe(bench, "kit_reparo", 1, "Ferramentas", ("metal", 10), ("pano", 2), ("corda", 1));
            yield return Recipe(bench, BoatBook.rowItem, 1, "Ferramentas", ("madeira", 45), ("corda", 4), ("pano", 4), ("metal", 4));
            yield return Recipe(bench, BoatBook.motorItem, 1, "Ferramentas", ("metal", 40), ("corda", 1), ("pano", 2));
            yield return Recipe(bench, "mochila_pequena", 1, "Roupas", ("pano", 12), ("corda", 2));
            yield return Recipe(bench, "armario_madeira", 1, "Construção", ("madeira", 40));
            yield return Recipe(bench, "armario_metal", 1, "Construção", ("metal", 45));
            yield return Recipe(bench, "lampiao_mesa", 1, "Construção", ("metal", 4), ("pano", 1));
            yield return Recipe(bench, "lampiao_teto", 1, "Construção", ("metal", 6), ("pano", 1));
            yield return Recipe(bench, "poste_madeira", 1, "Construção", ("madeira", 18), ("metal", 4), ("pano", 1));
            yield return Recipe(weapons, "municao_22", 15, "Munição", ("metal", 1), ("polvora", 1));
            yield return Recipe(weapons, "municao_9mm", 10, "Munição", ("metal", 2), ("polvora", 1));
            yield return Recipe(weapons, "municao_45", 10, "Munição", ("metal", 3), ("polvora", 1));
            yield return Recipe(weapons, "municao_44", 8, "Munição", ("metal", 2), ("polvora", 2));
            yield return Recipe(weapons, "cartucho_12", 6, "Munição", ("metal", 2), ("polvora", 2));
            yield return Recipe(weapons, "municao_556", 10, "Munição", ("metal", 3), ("polvora", 2));
            yield return Recipe(weapons, "municao_762", 10, "Munição", ("metal", 3), ("polvora", 2));
            yield return Recipe(weapons, "municao_308", 5, "Munição", ("metal", 3), ("polvora", 2));
            yield return Recipe(weapons, "municao_50", 2, "Munição", ("metal", 5), ("polvora", 5));
            yield return Recipe(weapons, "virote", 5, "Munição", ("madeira", 2), ("metal", 1));
            yield return Recipe(weapons, "virote_lume", 4, "Munição", ("virote", 4), ("polvora", 3), ("cogumelo", 1));
            yield return Recipe(weapons, "estilhaco_geodo", 6, "Munição", ("pedra", 8), ("metal", 1), ("polvora", 2));
            yield return Recipe(weapons, "granada", 1, "Explosivos", ("metal", 4), ("polvora", 3));
            RecipeDraft shards = Recipe(weapons, "granada", 2, "Explosivos", (VolcanoDeposit.itemId, 2), ("metal", 2), ("polvora", 3));
            shards.id = "granada_obsidiana";
            yield return shards;
            yield return Recipe(weapons, Obsidian.boltId, 4, "Munição", (VolcanoDeposit.itemId, 1), ("madeira", 2));
            yield return Recipe(weapons, Obsidian.daggerId, 1, "Armas", (VolcanoDeposit.itemId, 6), ("madeira", 4), ("corda", 1));
            yield return Recipe(weapons, "c4", 1, "Explosivos", ("metal", 8), ("polvora", 10), ("corda", 2));
            yield return Recipe(anvil, "martelo", 1, "Ferramentas", ("madeira", 2), ("metal", 2));
            yield return Recipe(anvil, "machado", 1, "Ferramentas", ("madeira", 3), ("metal", 2));
            yield return Recipe(anvil, "picareta", 1, "Ferramentas", ("madeira", 3), ("metal", 3));
            yield return Recipe(anvil, "faca", 1, "Armas", ("metal", 2));
            yield return Recipe(anvil, "facao", 1, "Armas", ("metal", 4), ("pano", 1));
            yield return Recipe(anvil, "pe_de_cabra", 1, "Armas", ("metal", 6), ("pano", 1));
            yield return Recipe(anvil, "cofre_metal", 1, "Construção", ("metal", 70), ("cadeado", 1));
            yield return Recipe(anvil, "cofre_reforcado", 1, "Construção", ("metal", 120), ("teclado", 1));
            yield return Recipe(anvil, "armario_reforcado", 1, "Construção", ("metal", 110), ("teclado", 1));
            yield return Recipe(anvil, FuelCan.largeId, 1, "Ferramentas", (FuelCan.smallId, 4));
            yield return Recipe(anvil, "braseiro", 1, "Construção", ("metal", 14), ("madeira", 6));
            yield return Slow(Recipe(CraftingStationKind.Campfire, "carne_assada", 1, "Comida", ("carne_crua", 1)), 5f, null);
            yield return Slow(Recipe(CraftingStationKind.Campfire, "peixe_assado", 1, "Comida", ("peixe", 1)), 6f, null);
            foreach ((string id, int used, int made) in fishDishes)
            {
                RecipeDraft dish = Slow(Recipe(CraftingStationKind.Campfire, "peixe_assado", made, "Comida", (id, used)), 6f, null);
                dish.id = "peixe_assado_" + id;
                yield return dish;
            }
            yield return Slow(Recipe(CraftingStationKind.Campfire, "milho_assado", 1, "Comida", ("milho", 1)), 5f, null);
            yield return Slow(Recipe(CraftingStationKind.Campfire, "cogumelo_assado", 1, "Comida", ("cogumelo", 2)), 5f, null);
            yield return Slow(Recipe(CraftingStationKind.Campfire, "ensopado", 1, "Comida", ("carne_crua", 1), ("cenoura", 1), ("cogumelo", 1), ("agua", 1)), 12f, "panela_dourada");
            foreach (RecipeDraft draft in DecorDrafts()) yield return draft;
            foreach (KitchenRecipe dish in KitchenBook.Recipes()) yield return new RecipeDraft { id = dish.id, result = dish.result, amount = dish.amount, category = "Comida", station = dish.station, ingredients = dish.ingredients, seconds = dish.seconds, burns = dish.burns, pan = dish.pan };
            foreach (RecipeDraft draft in FarmDrafts()) yield return draft;
            const string defense = "Defesa";
            yield return Recipe(bench, "arame_farpado", 2, defense, ("metal", 8), ("madeira", 6));
            yield return Recipe(bench, "armadilha_escopeta", 1, defense, ("madeira", 20), ("metal", 22), ("corda", 2));
            yield return Recipe(anvil, "gerador", 1, defense, ("metal", 55), ("corda", 3), ("galao_gasolina", 1));
            yield return Recipe(anvil, "gerador_silencioso", 1, defense, ("gerador", 1), ("supressor", 1));
            yield return Recipe(anvil, "gerador_industrial", 1, defense, ("gerador", 4));
            yield return Recipe(anvil, "gerador_industrial_silencioso", 1, defense, ("gerador_industrial", 1), ("supressor", 1));
            RecipeDraft four = Recipe(anvil, "gerador_industrial_silencioso", 1, defense, ("gerador_silencioso", 4));
            four.id = "gerador_industrial_silencioso_4";
            yield return four;
            yield return Recipe(anvil, "sentinela", 1, defense, ("metal", 90), ("corda", 4), ("polvora", 10));
            foreach (SuperRelicBuilder.Design design in SuperRelicBuilder.designs) yield return Recipe(bench, design.id, 1, "Relíquias", design.bosses.Select(boss => ("reliquia_" + boss, 1)).ToArray());
        }

        static RecipeDraft Named(string id, RecipeDraft draft)
        {
            draft.id = id;
            return draft;
        }

        static IEnumerable<RecipeDraft> FarmDrafts()
        {
            const CraftingStationKind hand = CraftingStationKind.Hand;
            const CraftingStationKind bench = CraftingStationKind.Bench;
            const string tools = "Ferramentas";
            const string seeds = "Sementes";
            yield return Recipe(hand, CropBook.hoe, 1, tools, ("madeira", 6), ("pedra", 5));
            yield return Recipe(hand, CropBook.lasso, 1, tools, ("corda", 3));
            yield return Recipe(hand, FarmRules.manure, 3, "Materiais", (CropBook.hay, 2), ("madeira", 2));
            yield return Recipe(bench, CropBook.wateringCan, 1, tools, ("metal", 5));
            yield return Recipe(bench, CropBook.bucket, 1, tools, ("madeira", 6), ("metal", 1));
            yield return Recipe(bench, CropBook.shears, 1, tools, ("metal", 5));
            yield return Recipe(bench, CropBook.saddle, 1, tools, (CropBook.leather, 6), ("pano", 4), ("metal", 2));
            yield return Named("pano_de_la", Recipe(hand, "pano", 4, "Materiais", (CropBook.wool, 1)));
            yield return Named("mochila_de_couro", Recipe(bench, "mochila_pequena", 1, "Roupas", (CropBook.leather, 4), ("corda", 1)));
            yield return Named("virote_de_pena", Recipe(bench, "virote", 6, "Munição", (CropBook.feather, 2), ("madeira", 3)));
            yield return Named("tocha_de_gordura", Recipe(hand, "tocha_chao", 2, "Construção", (CropBook.fat, 1), ("madeira", 4)));
            yield return Named("faca_de_dente", Recipe(bench, "faca", 1, "Armas", (CropBook.sharkTooth, 2), ("madeira", 3), ("corda", 1)));
            yield return Named("lampiao_de_lume", Recipe(bench, "lampiao_mesa", 1, "Construção", (CropBook.glowGoo, 1), ("metal", 1)));
            foreach (CropPlant plant in CropBook.all) yield return Recipe(hand, plant.seed, plant.tree ? 1 : 2, seeds, (plant.id, plant.tree ? 4 : 1));
        }

        static IEnumerable<RecipeDraft> DecorDrafts()
        {
            const CraftingStationKind bench = CraftingStationKind.Bench;
            const string decor = "Decoração";
            yield return Recipe(bench, "cadeira_madeira", 1, decor, ("madeira", 8), ("pano", 1));
            yield return Recipe(bench, "banqueta", 1, decor, ("madeira", 6), ("pano", 1));
            yield return Recipe(bench, "banco_madeira", 1, decor, ("madeira", 12));
            yield return Recipe(bench, "poltrona", 1, decor, ("madeira", 12), ("pano", 6));
            yield return Recipe(bench, "sofa", 1, decor, ("madeira", 20), ("pano", 10));
            yield return Recipe(bench, "mesa_madeira", 1, decor, ("madeira", 22));
            yield return Recipe(bench, "mesa_redonda", 1, decor, ("madeira", 18));
            yield return Recipe(bench, "mesa_centro", 1, decor, ("madeira", 14));
            yield return Recipe(bench, "escrivaninha", 1, decor, ("madeira", 24), ("metal", 2));
            yield return Recipe(bench, "criado_mudo", 1, decor, ("madeira", 12), ("metal", 1));
            yield return Recipe(bench, "estante_livros", 1, decor, ("madeira", 30), ("pano", 2));
            yield return Recipe(bench, "prateleira_parede", 1, decor, ("madeira", 6), ("metal", 1));
            yield return Recipe(bench, "balcao_cozinha", 1, decor, ("madeira", 20), ("pedra", 10), ("metal", 2));
            yield return Recipe(bench, "pia_cozinha", 1, decor, ("madeira", 16), ("pedra", 10), ("metal", 6));
            yield return Recipe(bench, "fogao", 1, decor, ("metal", 22));
            yield return Recipe(bench, "geladeira", 1, decor, ("metal", 28));
            yield return Recipe(bench, "guarda_louca", 1, decor, ("madeira", 34), ("metal", 3));
            yield return Recipe(bench, "tapete_grande", 1, decor, ("pano", 8));
            yield return Recipe(bench, "tapete_redondo", 1, decor, ("pano", 6));
            yield return Recipe(bench, "cortina", 1, decor, ("pano", 6), ("metal", 1));
            yield return Recipe(bench, "quadro_grande", 1, decor, ("madeira", 6), ("pano", 2));
            yield return Recipe(bench, "quadro_pequeno", 1, decor, ("madeira", 4), ("pano", 1));
            yield return Recipe(bench, "relogio_parede", 1, decor, ("madeira", 8), ("metal", 4));
            yield return Recipe(bench, "trofeu_cervo", 1, decor, ("madeira", 10), ("pano", 4));
            yield return Recipe(bench, "planta_vaso", 1, decor, ("pedra", 8), ("madeira", 4));
            yield return Recipe(bench, "vaso_flores", 1, decor, ("pedra", 5), ("madeira", 2));
            yield return Recipe(bench, "abajur", 1, decor, ("madeira", 4), ("metal", 3), ("pano", 2));
            yield return Recipe(bench, "luminaria_pe", 1, decor, ("madeira", 8), ("metal", 3), ("pano", 3));
            yield return Recipe(bench, "lustre", 1, decor, ("madeira", 12), ("metal", 8), ("corda", 1));
        }

        static RecipeDraft Slow(RecipeDraft draft, float seconds, string pan)
        {
            draft.seconds = seconds;
            draft.burns = true;
            draft.pan = pan;
            return draft;
        }

        static RecipeDraft Recipe(CraftingStationKind station, string result, int amount, string category, params (string id, int amount)[] ingredients)
        {
            return new RecipeDraft { id = result, result = result, amount = amount, category = category, station = station, ingredients = ingredients };
        }
    }
}
