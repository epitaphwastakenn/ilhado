using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public sealed class KitchenRecipe
    {
        public string id;
        public string result;
        public int amount = 1;
        public CraftingStationKind station;
        public float seconds;
        public bool burns;
        public string pan;
        public (string id, int amount)[] ingredients;
    }

    public static class KitchenBook
    {
        const CraftingStationKind stove = CraftingStationKind.Campfire;
        const CraftingStationKind oven = CraftingStationKind.Oven;
        const CraftingStationKind board = CraftingStationKind.PrepTable;
        const CraftingStationKind mill = CraftingStationKind.Mill;
        const CraftingStationKind churn = CraftingStationKind.Churn;
        const float basicMargin = 1.12f;
        const float dishMargin = 1.4f;

        static readonly HashSet<string> basics = new HashSet<string> { "farinha", "acucar", "oleo", "massa", "molho_tomate", "manteiga", "queijo" };

        static readonly Dictionary<string, int> rawPrices = new Dictionary<string, int> { { "agua", 15 }, { "carne_crua", 10 }, { "carne_assada", 18 }, { "peixe", 20 }, { "cogumelo", 8 }, { "frutinhas", 8 }, { "coco", 14 }, { "pao", 14 }, { "leite", 12 }, { "ovo", 8 }, { "trufa", 60 }, { "mel", 24 }, { "gordura", 10 }, { "carne_caranguejo", 18 }, { "madeira", 4 }, { "chocolate", 22 }, { "maca", 10 }, { "banana", 12 } };

        static List<KitchenRecipe> cached;

        static ItemSpec Food(string id, string name, Rarity rarity, string text, float food, float water, float health, float stamina) => Make(id, name, ItemCategory.Food, rarity, text, food, water, health, stamina).Stack(5, 10).Use(2f).View(32f, -28f).Grip(0.17f, 0f, 0.04f, 0.03f, 0f, 0f, 0f);

        static ItemSpec Cup(string id, string name, Rarity rarity, string text, float food, float water, float health, float stamina) => Make(id, name, ItemCategory.Drink, rarity, text, food, water, health, stamina).Stack(5, 10).Use(1.5f).View(20f, -30f).Grip(0.13f, 0f, 0.06f, 0.02f, -8f, 180f, 0f);

        static ItemSpec Large(string id, string name, Rarity rarity, string text, float food, float water, float health, float stamina) => Make(id, name, ItemCategory.Food, rarity, text, food, water, health, stamina).Size(2, 2).Stack(1, 10).Use(2f).View(40f, -28f).Grip(0.34f, 0f, 0.02f, 0.06f, 0f, 0f, 0f).Serves(4);

        static ItemSpec Basic(string id, string name, string text, float food) => Make(id, name, ItemCategory.Food, Rarity.Common, text, food, 0f, 0f, 0f).Stack(10, 10).Use(2f).View(26f, -30f).Grip(0.15f, 0f, 0.05f, 0.02f, 0f, 0f, 0f);

        static ItemSpec Make(string id, string name, ItemCategory category, Rarity rarity, string text, float food, float water, float health, float stamina) => ItemSpecs.Spec(id, name, category, rarity, text).Eat(food, water, health, stamina);

        public static IEnumerable<ItemSpec> Specs()
        {
            foreach (ItemSpec spec in Dishes())
            {
                spec.price = spec.id == Meals.burntId ? 1 : Price(spec.id);
                yield return spec;
            }
        }

        static IEnumerable<ItemSpec> Dishes()
        {
            const MealEffect vigor = MealEffect.Vigor;
            const MealEffect warm = MealEffect.Warmth;
            const MealEffect fresh = MealEffect.Fresh;
            const MealEffect mending = MealEffect.Mending;
            const MealEffect swift = MealEffect.Swift;
            const MealEffect hearty = MealEffect.Hearty;
            const Rarity common = Rarity.Common;
            const Rarity good = Rarity.Uncommon;
            const Rarity rare = Rarity.Rare;

            yield return Basic("farinha", "Farinha de Trigo", "Trigo que passou pelo moinho. Comer pura é possível. Espirrar depois também.", 3f);
            yield return Basic("acucar", "Açúcar", "Sai da cana ou da beterraba. Metade some no caminho da cozinha, ninguém sabe como.", 4f);
            yield return Basic("oleo", "Óleo de Girassol", "Sol engarrafado. Sem ele não existe batata frita, e sem batata frita, para quê?", 2f);
            yield return Basic("massa", "Massa Fresca", "Farinha e água, sovadas com raiva. Vira pão, pizza ou macarrão. Crua, vira dor de barriga.", 5f);
            yield return Basic("molho_tomate", "Molho de Tomate", "Tomate e cebola apurados sem pressa. Mancha camisa branca a três metros de distância.", 8f);
            yield return Basic("manteiga", "Manteiga", "Leite que apanhou até ficar bom. Melhora qualquer coisa em que encosta.", 8f);
            yield return Basic("queijo", "Queijo", "Meia cura, feito em casa. O buraco não é defeito: é tempero.", 16f);

            yield return Food("pao_com_queijo", "Pão com Queijo", common, "Dois ingredientes, zero arrependimento.", 42f, 0f, 0f, 10f).Gives(hearty, 180f);
            yield return Food("pao_com_carne", "Pão com Carne", good, "Carne assada, pão quentinho e molho escorrendo pelo braço. Jantar de gente séria.", 62f, 0f, 8f, 15f).Gives(hearty, 360f);
            yield return Food("pao_na_chapa", "Pão na Chapa", common, "Manteiga dourada dos dois lados. Cheiro de padaria às seis da manhã.", 38f, 0f, 0f, 15f).Gives(vigor, 180f);
            yield return Food("pao_de_queijo", "Pão de Queijo", good, "Ninguém come um só. Está provado, pode tentar.", 22f, 0f, 0f, 10f).Gives(vigor, 180f);
            yield return Food("torrada_geleia", "Torrada com Geleia", common, "Sempre cai com a geleia para baixo. A ilha também obedece à física.", 36f, 3f, 0f, 20f).Gives(swift, 150f);
            yield return Food("pao_com_mel", "Pão com Mel", good, "As abelhas trabalharam o dia inteiro. Você, três segundos.", 38f, 2f, 5f, 30f).Gives(mending, 180f);
            yield return Food("sanduiche", "Sanduíche Completo", good, "Alface, tomate, queijo, carne e um palito para segurar a ambição.", 72f, 8f, 8f, 15f).Gives(hearty, 480f);
            yield return Food("hamburguer", "Hambúrguer", good, "Carne na brasa e queijo derretido. Precisa de duas mãos e de nenhuma educação.", 75f, 0f, 8f, 20f).Gives(vigor, 420f);

            yield return Large("pizza_queijo", "Pizza de Queijo", good, "Quatro fatias e uma discussão sobre quem pega a maior.", 32f, 0f, 3f, 10f).Gives(vigor, 240f);
            yield return Large("pizza_carne", "Pizza de Carne", good, "Para quem acha que salada é o que a comida come.", 40f, 0f, 5f, 10f).Gives(hearty, 360f);
            yield return Large("pizza_peixe", "Pizza de Peixe", good, "Divide opiniões e serve quatro. Sobra sempre para quem gosta.", 36f, 0f, 8f, 0f).Gives(mending, 180f);
            yield return Large("pizza_cogumelo", "Pizza de Cogumelo", good, "Cogumelo da mata, daqueles que fazem bem. Quase certeza.", 34f, 2f, 5f, 10f).Gives(mending, 180f);
            yield return Large("pizza_legumes", "Pizza da Horta", good, "Tem tomate, pimenta e cebola, então conta como saudável.", 33f, 6f, 5f, 15f).Gives(swift, 240f);
            yield return Large("pizza_casa", "Pizza da Casa", rare, "Tudo o que havia na cozinha, em cima de uma massa. O cozinheiro chama de receita de família.", 50f, 5f, 12f, 30f).Gives(vigor, 600f);

            yield return Large("bolo_cenoura", "Bolo de Cenoura", good, "Com cobertura de chocolate, como manda a lei.", 30f, 0f, 3f, 30f).Gives(vigor, 300f);
            yield return Large("bolo_chocolate", "Bolo de Chocolate", rare, "Serve para aniversário, trégua e pedido de desculpas.", 32f, 0f, 5f, 50f).Gives(vigor, 420f);
            yield return Large("torta_maca", "Torta de Maçã", good, "Esfriando na janela ela atrai vizinho, parente e possivelmente urso.", 30f, 5f, 4f, 20f).Gives(warm, 360f);
            yield return Large("torta_abobora", "Torta de Abóbora", good, "A abóbora entrou assustadora e saiu doce. Há esperança para todos.", 32f, 4f, 4f, 15f).Gives(warm, 360f);
            yield return Large("torta_mirtilo", "Torta de Mirtilo", good, "Deixa a língua azul. Serve de prova do crime.", 30f, 6f, 6f, 25f).Gives(swift, 300f);
            yield return Food("biscoito", "Biscoito Amanteigado", common, "Ou bolacha. Já houve guerra por menos.", 16f, 0f, 0f, 15f).Gives(vigor, 120f);
            yield return Food("brigadeiro", "Brigadeiro", good, "A festa pode acabar. O brigadeiro acabou antes.", 14f, 0f, 0f, 40f).Gives(vigor, 180f);

            yield return Food("panqueca", "Panquecas", common, "Uma pilha alta com manteiga derretendo no topo. Arquitetura comestível.", 44f, 0f, 3f, 20f).Gives(vigor, 240f);
            yield return Food("omelete", "Omelete", common, "Era para ser ovo frito, mas quebrou. Ficou melhor.", 40f, 0f, 5f, 10f).Gives(mending, 120f);
            yield return Food("ovo_frito", "Ovo Frito", common, "Gema mole, borda crocante. Metade da cozinha mundial começa aqui.", 24f, 0f, 2f, 5f).Gives(vigor, 90f);
            yield return Food("batata_frita", "Batata Frita", common, "Você vai dizer que é para dividir. Vai mentir.", 38f, 0f, 0f, 20f).Gives(swift, 180f);
            yield return Food("pure", "Purê de Batata", common, "Batata que desistiu de resistir. Macio e com manteiga no meio.", 40f, 4f, 3f, 0f).Gives(hearty, 240f);
            yield return Food("batata_assada", "Batata Assada", common, "Recheada de queijo. A casca também se come, covarde.", 42f, 0f, 3f, 0f).Gives(warm, 240f);
            yield return Food("pipoca", "Pipoca", common, "Perfeita para assistir aos amigos lutando com o chefe.", 20f, 0f, 0f, 15f).Gives(vigor, 120f);
            yield return Food("tapioca", "Tapioca", common, "Nasceu na frigideira e dobrou no meio. Café da manhã oficial do litoral.", 38f, 2f, 3f, 15f).Gives(swift, 210f);

            yield return Food("sopa_legumes", "Sopa de Legumes", good, "Tudo o que a horta tinha para dizer, em voz baixa e bem quente.", 48f, 28f, 8f, 0f).Gives(warm, 480f).Size(2, 1);
            yield return Food("sopa_abobora", "Sopa de Abóbora", good, "Cremosa, laranja e quente como um abraço de avó.", 50f, 25f, 8f, 0f).Gives(warm, 540f).Size(2, 1);
            yield return Food("sopa_beterraba", "Sopa de Beterraba", good, "Vermelho alarmante, sabor excelente. Receita de quem entende de neve.", 48f, 28f, 10f, 5f).Gives(warm, 600f).Size(2, 1);
            yield return Food("sopa_lume", "Sopa de Lume", rare, "Brilha na tigela e um pouco em você. Os médicos do Abismo recomendam. Não há médicos no Abismo.", 45f, 30f, 20f, 0f).Gives(mending, 360f).Size(2, 1);
            yield return Large("ensopado_peixe", "Ensopado de Peixe", good, "Panela funda, colher comprida e silêncio na mesa.", 38f, 15f, 6f, 0f).Gives(warm, 420f);
            yield return Large("moqueca", "Moqueca", rare, "Peixe, coco, tomate e pimenta borbulhando no barro. O mar pediu a receita.", 46f, 14f, 10f, 15f).Gives(mending, 360f);
            yield return Food("macarrao", "Macarrão ao Sugo", good, "Enrola no garfo, respinga na roupa. Se não sujou, não valeu.", 58f, 5f, 5f, 20f).Gives(vigor, 420f).Size(2, 1);
            yield return Large("carreteiro", "Arroz de Carreteiro", good, "Arroz, carne e estrada. Alimenta uma tropa ou você, depende do dia.", 44f, 4f, 5f, 15f).Gives(hearty, 600f);
            yield return Food("risoto_trufa", "Risoto de Trufa", rare, "Um porco achou, você cozinhou, e agora os dois se acham chefes de cozinha.", 68f, 10f, 15f, 30f).Gives(mending, 480f).Size(2, 1);
            yield return Large("caranguejada", "Caranguejada", good, "Comida com martelinho. Metade da graça é quebrar coisas.", 36f, 8f, 6f, 10f).Gives(swift, 360f);
            yield return Large("moranga", "Carne na Moranga", rare, "A panela é a abóbora. Lavar a louça virou sobremesa.", 48f, 6f, 8f, 10f).Gives(hearty, 720f);
            yield return Large("assado_domingo", "Assado de Domingo", rare, "Serve seis, com batata e cebola. Todo mundo elogia e ninguém lava a travessa.", 46f, 0f, 10f, 15f).Gives(hearty, 720f).Serves(6);
            yield return Food("churrasco", "Espeto de Churrasco", good, "Carne, cebola e pimenta no espeto. O assador não aceita palpite.", 52f, 0f, 6f, 15f).Gives(vigor, 300f).Size(2, 1);
            yield return Food("charuto_repolho", "Charuto de Repolho", good, "Arroz e carne embrulhados em repolho. Não acenda.", 50f, 6f, 6f, 0f).Gives(warm, 420f);

            yield return Food("salada", "Salada da Horta", common, "Crocante e colorida. Seu corpo agradece, sua cara nem tanto.", 28f, 20f, 8f, 10f).Gives(fresh, 300f).Size(2, 1);
            yield return Food("salada_frutas", "Salada de Frutas", good, "A única salada que acaba primeiro que a carne.", 30f, 24f, 6f, 30f).Gives(fresh, 360f);
            yield return Food("geleia", "Geleia de Morango", common, "Verão em conserva. A tampa só abre para quem merece.", 16f, 4f, 0f, 20f).Gives(vigor, 90f);
            yield return Food("iogurte", "Iogurte", common, "Leite que foi dormir fora e voltou mais interessante.", 26f, 18f, 5f, 10f).Gives(fresh, 240f);
            yield return Food("sorvete", "Sorvete", good, "Derrete se você demorar lendo isto.", 22f, 14f, 0f, 40f).Gives(fresh, 480f);
            yield return Food("cocada", "Cocada", common, "Coco e açúcar. O dentista mandou lembranças.", 20f, 2f, 0f, 35f).Gives(swift, 150f);
            yield return Food("doce_tamara", "Doce de Tâmara", good, "Energia de caravana, embrulhada com capricho. Camelo não aceita devolução.", 24f, 2f, 0f, 35f).Gives(fresh, 300f);
            yield return Food("caramelo_cristal", "Caramelo de Cristal", rare, "Raiz do Abismo caramelizada. Tilinta nos dentes e coloca pressa nas pernas.", 15f, 5f, 5f, 70f).Gives(swift, 480f);

            yield return Cup("cafe_quente", "Café", common, "Ninguém fala com você antes disto. Nem você.", 2f, 16f, 0f, 60f).Gives(swift, 300f);
            yield return Cup("cafe_com_leite", "Café com Leite", common, "Para quem quer acordar, mas com carinho.", 14f, 24f, 2f, 45f).Gives(vigor, 420f);
            yield return Cup("chocolate_quente", "Chocolate Quente", good, "Espuma no bigode inclusa, mesmo para quem não tem bigode.", 18f, 24f, 5f, 40f).Gives(warm, 600f);
            yield return Cup("suco_laranja", "Laranjada", common, "Espremida na hora. O gomo que voou no seu olho é cortesia.", 6f, 42f, 2f, 25f).Gives(fresh, 300f);
            yield return Cup("suco_melancia", "Suco de Melancia", common, "É basicamente água fantasiada de festa.", 6f, 55f, 0f, 15f).Gives(fresh, 420f);
            yield return Cup("suco_abacaxi", "Suco de Abacaxi", common, "Descascar foi a parte difícil. Agora é só alegria.", 7f, 45f, 2f, 25f).Gives(fresh, 360f);
            yield return Cup("suco_cacto", "Refresco de Cacto", common, "Rosa-choque e gelado. Os espinhos ficaram de fora, na maioria.", 5f, 50f, 2f, 15f).Gives(fresh, 600f);
            yield return Cup("vitamina", "Vitamina de Banana", good, "Leite, banana e morango no copo. Sua tia estava certa: dá sustância.", 34f, 30f, 8f, 40f).Gives(vigor, 480f);
            yield return Cup("limonada", "Limonada", common, "Feita de laranja colhida cedo demais. Azeda igual, ninguém vai notar.", 4f, 46f, 0f, 30f).Gives(fresh, 420f);

            yield return Food("gororoba", "Gororoba", common, "Cogumelo, frutinha e peixe na mesma panela. Mata a fome e a vontade de viver.", 30f, 6f, -4f, 0f).Size(2, 1);
            yield return Food(Meals.burntId, "Prato Queimado", common, "Já foi comida. Crocante por fora, crocante por dentro, crocante na alma.", 6f, -5f, -3f, 0f);
        }

        public static List<KitchenRecipe> Recipes()
        {
            if (cached == null) cached = Pages().ToList();
            return cached;
        }

        static IEnumerable<KitchenRecipe> Pages()
        {
            yield return Make(mill, 6f, "farinha", 2, ("trigo", 2));
            yield return Make(mill, 6f, "acucar", 2, ("cana", 1));
            yield return Named("acucar_beterraba", Make(mill, 6f, "acucar", 2, ("beterraba", 1)));
            yield return Make(mill, 6f, "oleo", 2, ("girassol", 1));
            yield return Named("oleo_gordura", Fry("panela_dourada", 8f, "oleo", 1, ("gordura", 1)));
            yield return Make(board, 3f, "massa", 3, ("farinha", 3), ("agua", 1));
            yield return Make(churn, 8f, "manteiga", 2, ("leite", 1));
            yield return Fry("panela_creme", 10f, "queijo", 1, ("leite", 1));
            yield return Fry("panela_vermelha", 8f, "molho_tomate", 2, ("tomate", 2), ("cebola", 1));

            yield return Bake(12f, "pao", 2, ("massa", 1));
            yield return Make(board, 2f, "pao_com_queijo", 1, ("pao", 1), ("queijo", 1));
            yield return Make(board, 2f, "pao_com_carne", 1, ("pao", 1), ("carne_assada", 1));
            yield return Named("pao_com_carne_peixe", Make(board, 2f, "pao_com_carne", 1, ("pao", 1), ("peixe_assado", 1)));
            yield return Grill(6f, "pao_na_chapa", 1, ("pao", 1), ("manteiga", 1));
            yield return Bake(12f, "pao_de_queijo", 4, ("queijo", 1), ("mandioca", 1), ("ovo", 1));
            yield return Named("pao_de_queijo_trigo", Bake(12f, "pao_de_queijo", 4, ("queijo", 1), ("farinha", 1), ("ovo", 1)));
            yield return Make(board, 2f, "torrada_geleia", 2, ("pao", 2), ("geleia", 1));
            yield return Make(board, 2f, "pao_com_mel", 2, ("pao", 2), ("mel", 1));
            yield return Make(board, 3f, "sanduiche", 1, ("pao", 1), ("carne_assada", 1), ("queijo", 1), ("alface", 1), ("tomate", 1));
            yield return Grill(12f, "hamburguer", 1, ("pao", 1), ("carne_crua", 1), ("queijo", 1), ("cebola", 1), ("alface", 1));

            yield return Bake(16f, "pizza_queijo", 1, ("massa", 1), ("molho_tomate", 1), ("queijo", 2));
            yield return Bake(18f, "pizza_carne", 1, ("massa", 1), ("molho_tomate", 1), ("queijo", 1), ("carne_crua", 2));
            yield return Bake(18f, "pizza_peixe", 1, ("massa", 1), ("molho_tomate", 1), ("queijo", 1), ("peixe", 1), ("cebola", 1));
            yield return Bake(18f, "pizza_cogumelo", 1, ("massa", 1), ("molho_tomate", 1), ("queijo", 1), ("cogumelo", 3));
            yield return Bake(18f, "pizza_legumes", 1, ("massa", 1), ("molho_tomate", 1), ("queijo", 1), ("tomate", 1), ("pimenta", 1), ("cebola", 1));
            yield return Bake(20f, "pizza_casa", 1, ("massa", 1), ("molho_tomate", 1), ("queijo", 2), ("carne_crua", 1), ("cogumelo", 1), ("pimenta", 1), ("ovo", 1));

            yield return Bake(18f, "bolo_cenoura", 1, ("farinha", 2), ("cenoura", 2), ("ovo", 2), ("acucar", 1), ("chocolate", 1));
            yield return Named("bolo_cenoura_cacau", Bake(18f, "bolo_cenoura", 1, ("farinha", 2), ("cenoura", 2), ("ovo", 2), ("acucar", 2), ("cacau", 1)));
            yield return Bake(18f, "bolo_chocolate", 1, ("farinha", 2), ("cacau", 2), ("ovo", 2), ("acucar", 2), ("manteiga", 1));
            yield return Named("bolo_chocolate_barra", Bake(18f, "bolo_chocolate", 1, ("farinha", 2), ("chocolate", 2), ("ovo", 2), ("manteiga", 1)));
            yield return Bake(18f, "torta_maca", 1, ("massa", 1), ("maca", 3), ("acucar", 1), ("manteiga", 1));
            yield return Bake(18f, "torta_abobora", 1, ("massa", 1), ("abobora", 1), ("acucar", 1), ("ovo", 1));
            yield return Bake(18f, "torta_mirtilo", 1, ("massa", 1), ("mirtilo", 3), ("acucar", 1), ("manteiga", 1));
            yield return Bake(10f, "biscoito", 4, ("farinha", 1), ("manteiga", 1), ("acucar", 1));
            yield return Fry("panela_escura", 10f, "brigadeiro", 4, ("leite", 1), ("cacau", 1), ("acucar", 1), ("manteiga", 1));
            yield return Named("brigadeiro_barra", Fry("panela_escura", 10f, "brigadeiro", 4, ("leite", 1), ("chocolate", 1), ("manteiga", 1)));

            yield return Grill(8f, "panqueca", 2, ("farinha", 1), ("ovo", 1), ("leite", 1));
            yield return Fry("frigideira_ovo", 7f, "omelete", 1, ("ovo", 2), ("queijo", 1));
            yield return Fry("frigideira_ovo", 5f, "ovo_frito", 1, ("ovo", 1));
            yield return Fry("panela_dourada", 9f, "batata_frita", 2, ("batata", 2), ("oleo", 1));
            yield return Fry("panela_creme", 10f, "pure", 2, ("batata", 3), ("manteiga", 1));
            yield return Bake(14f, "batata_assada", 2, ("batata", 2), ("queijo", 1));
            yield return Fry("panela_dourada", 7f, "pipoca", 3, ("milho", 1), ("manteiga", 1));
            yield return Grill(7f, "tapioca", 2, ("mandioca", 1), ("manteiga", 1));

            yield return Fry("panela_dourada", 14f, "sopa_legumes", 2, ("cenoura", 1), ("batata", 1), ("cebola", 1), ("agua", 1));
            yield return Fry("panela_dourada", 14f, "sopa_abobora", 3, ("abobora", 1), ("cebola", 1), ("leite", 1));
            yield return Fry("panela_vermelha", 14f, "sopa_beterraba", 2, ("beterraba", 2), ("repolho", 1), ("agua", 1));
            yield return Fry("panela_lume", 14f, "sopa_lume", 2, ("cogumelo_lume", 2), ("agua", 1));
            yield return Fry("panela_dourada", 18f, "ensopado_peixe", 1, ("peixe", 2), ("batata", 1), ("tomate", 1), ("agua", 1));
            yield return Fry("panela_vermelha", 20f, "moqueca", 1, ("peixe", 2), ("coco", 1), ("tomate", 1), ("pimenta", 1), ("cebola", 1));
            yield return Fry("panela_creme", 12f, "macarrao", 2, ("massa", 1), ("molho_tomate", 1), ("queijo", 1));
            yield return Fry("panela_creme", 18f, "carreteiro", 1, ("arroz", 3), ("carne_crua", 2), ("cebola", 1), ("agua", 1));
            yield return Fry("panela_creme", 16f, "risoto_trufa", 2, ("arroz", 2), ("trufa", 1), ("manteiga", 1), ("queijo", 1));
            yield return Fry("panela_vermelha", 16f, "caranguejada", 1, ("carne_caranguejo", 3), ("tomate", 1), ("pimenta", 1));
            yield return Bake(20f, "moranga", 1, ("abobora", 1), ("carne_crua", 2), ("queijo", 1), ("cebola", 1));
            yield return Bake(20f, "assado_domingo", 1, ("carne_crua", 4), ("batata", 2), ("cebola", 1), ("manteiga", 1));
            yield return Grill(10f, "churrasco", 1, ("carne_crua", 2), ("cebola", 1), ("pimenta", 1));
            yield return Fry("panela_dourada", 14f, "charuto_repolho", 2, ("repolho", 1), ("arroz", 1), ("carne_crua", 1));

            yield return Make(board, 2f, "salada", 1, ("alface", 1), ("tomate", 1), ("cenoura", 1));
            yield return Make(board, 2f, "salada_frutas", 2, ("maca", 1), ("banana", 1), ("laranja", 1), ("morango", 1));
            yield return Fry("panela_vermelha", 10f, "geleia", 2, ("morango", 2), ("acucar", 1));
            yield return Named("geleia_mirtilo", Fry("panela_vermelha", 10f, "geleia", 2, ("mirtilo", 2), ("acucar", 1)));
            yield return Make(churn, 8f, "iogurte", 2, ("leite", 1), ("morango", 1));
            yield return Make(churn, 10f, "sorvete", 3, ("leite", 2), ("acucar", 1), ("morango", 1));
            yield return Fry("panela_creme", 9f, "cocada", 3, ("coco", 1), ("acucar", 1));
            yield return Make(board, 2f, "doce_tamara", 2, ("tamara", 2), ("manteiga", 1));
            yield return Fry("panela_lume", 10f, "caramelo_cristal", 2, ("raiz_cristal", 1), ("acucar", 1));

            yield return Fry("panela_escura", 6f, "cafe_quente", 2, ("cafe", 1), ("agua", 1));
            yield return Fry("panela_creme", 7f, "cafe_com_leite", 2, ("cafe", 1), ("leite", 1));
            yield return Fry("panela_escura", 8f, "chocolate_quente", 2, ("leite", 1), ("cacau", 1), ("acucar", 1));
            yield return Named("chocolate_quente_barra", Fry("panela_escura", 8f, "chocolate_quente", 2, ("leite", 2), ("chocolate", 1)));
            yield return Make(board, 2f, "suco_laranja", 1, ("laranja", 2));
            yield return Make(board, 2f, "suco_melancia", 3, ("melancia", 1));
            yield return Make(board, 2f, "suco_abacaxi", 2, ("abacaxi", 1), ("agua", 1));
            yield return Make(board, 2f, "suco_cacto", 2, ("cacto_fruta", 2), ("agua", 1));
            yield return Make(board, 2f, "vitamina", 2, ("leite", 1), ("banana", 1), ("morango", 1));
            yield return Make(board, 2f, "limonada", 2, ("laranja", 1), ("acucar", 1), ("agua", 1));
            yield return Fry("panela_escura", 8f, "gororoba", 1, ("cogumelo", 1), ("frutinhas", 1), ("peixe", 1));
        }

        static KitchenRecipe Make(CraftingStationKind station, float seconds, string result, int amount, params (string id, int amount)[] ingredients) => new KitchenRecipe { id = result, result = result, amount = amount, station = station, seconds = seconds, ingredients = ingredients };

        static KitchenRecipe Bake(float seconds, string result, int amount, params (string id, int amount)[] ingredients) => Burning(Make(oven, seconds, result, amount, ingredients), null);

        static KitchenRecipe Grill(float seconds, string result, int amount, params (string id, int amount)[] ingredients) => Burning(Make(stove, seconds, result, amount, ingredients), null);

        static KitchenRecipe Fry(string pan, float seconds, string result, int amount, params (string id, int amount)[] ingredients) => Burning(Make(stove, seconds, result, amount, ingredients), pan);

        static KitchenRecipe Burning(KitchenRecipe recipe, string pan)
        {
            recipe.burns = true;
            recipe.pan = pan;
            return recipe;
        }

        static KitchenRecipe Named(string id, KitchenRecipe recipe)
        {
            recipe.id = id;
            return recipe;
        }

        public static IEnumerable<string> Gathered()
        {
            var made = new HashSet<string>(Recipes().Select(recipe => recipe.result));
            return Recipes().SelectMany(recipe => recipe.ingredients).Select(ingredient => ingredient.id).Where(id => !made.Contains(id) && id != "carne_assada" && id != "peixe_assado").Distinct();
        }

        static int Price(string id)
        {
            if (rawPrices.TryGetValue(id, out int raw)) return raw;
            CropPlant plant = CropBook.all.FirstOrDefault(entry => entry.id == id);
            if (plant != null) return plant.price;
            KitchenRecipe recipe = Recipes().FirstOrDefault(entry => entry.result == id);
            if (recipe == null) return 10;
            float cost = recipe.ingredients.Sum(ingredient => Price(ingredient.id) * ingredient.amount) / (float)recipe.amount;
            return Mathf.Max(2, Mathf.CeilToInt(cost * (basics.Contains(id) ? basicMargin : dishMargin)));
        }

        public static bool Has(string id) => Recipes().Any(recipe => recipe.result == id && id != "pao") || id == Meals.burntId;
    }
}
