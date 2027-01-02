using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public class ItemSpec
    {
        public string id;
        public string name;
        public string description;
        public ItemCategory category;
        public Rarity rarity;
        public int width = 1;
        public int height = 1;
        public int stack = 1;
        public int price;
        public Vector3 iconEuler = new Vector3(24f, -30f, 0f);
        public ClothingSlot slot;
        public int storageWidth;
        public int storageHeight;
        public int reservedCells;
        public float armor;
        public Swatch tint = Swatch.White;
        public int wornStyle;
        public float food;
        public float water;
        public float health;
        public float stamina;
        public float useTime = 1f;
        public float temporaryHealth;
        public float numbSeconds;
        public MealEffect meal;
        public float mealSeconds;
        public int portions = 1;
        public float gripSize;
        public Vector3 gripOffset;
        public Vector3 gripEuler;
        public ModEffect[] effects = new ModEffect[0];

        public string folder => category.ToString();

        public ItemSpec Size(int w, int h)
        {
            width = w;
            height = h;
            return this;
        }

        public ItemSpec Stack(int amount, int value)
        {
            stack = amount;
            price = value;
            return this;
        }

        public ItemSpec View(float pitch, float yaw)
        {
            iconEuler = new Vector3(pitch, yaw, 0f);
            return this;
        }

        public ItemSpec Eat(float foodValue, float waterValue, float healthValue, float staminaValue)
        {
            food = foodValue;
            water = waterValue;
            health = healthValue;
            stamina = staminaValue;
            return this;
        }

        public ItemSpec Grip(float size, float x, float y, float z, float pitch, float yaw, float roll)
        {
            gripSize = size;
            gripOffset = new Vector3(x, y, z);
            gripEuler = new Vector3(pitch, yaw, roll);
            return this;
        }

        public ItemSpec Numb(float extraHealth, float seconds)
        {
            temporaryHealth = extraHealth;
            numbSeconds = seconds;
            return this;
        }

        public ItemSpec Gives(MealEffect effect, float seconds)
        {
            meal = effect;
            mealSeconds = seconds;
            return this;
        }

        public ItemSpec Serves(int amount)
        {
            portions = amount;
            return this;
        }

        public ItemSpec Use(float seconds)
        {
            useTime = seconds;
            return this;
        }

        public ItemSpec Wear(ClothingSlot clothing, int w, int h, float protection)
        {
            slot = clothing;
            storageWidth = w;
            storageHeight = h;
            armor = protection;
            return this;
        }

        public ItemSpec Reserve(int cells)
        {
            reservedCells = cells;
            return this;
        }

        public ItemSpec Burden(float percent)
        {
            effects = new[] { new ModEffect(StatId.MoveSpeedPercent, -percent) };
            return this;
        }

        public ItemSpec Boost(StatId stat, float value)
        {
            var grown = new ModEffect[effects.Length + 1];
            effects.CopyTo(grown, 0);
            grown[effects.Length] = new ModEffect(stat, value);
            effects = grown;
            return this;
        }

        public ItemSpec Look(Swatch color, int style)
        {
            tint = color;
            wornStyle = style;
            return this;
        }
    }

    public static class ItemSpecs
    {
        public static List<ItemSpec> All()
        {
            List<ItemSpec> all = Base();
            all.AddRange(CastSpecs.All());
            all.AddRange(FamilySpecs.All());
            all.AddRange(KitchenBook.Specs());
            all.AddRange(FarmSpecs.All());
            return all;
        }

        static List<ItemSpec> Base()
        {
            return new List<ItemSpec>
            {
                Spec("coin", "Moeda", ItemCategory.Currency, Rarity.Common, "Moeda de ouro do arquipélago. Os comerciantes aceitam sem perguntar de onde veio.").Stack(999, 1).View(40f, -30f),
                Spec("madeira", "Madeira", ItemCategory.Material, Rarity.Common, "Toras firmes, base de qualquer construção que se preze.").Stack(100, 5).View(30f, -35f),
                Spec("pedra", "Pedra", ItemCategory.Material, Rarity.Common, "Pedra bruta para fundações, fogueiras e paredes grossas.").Stack(100, 5).View(26f, -30f),
                Spec("metal", "Sucata de Metal", ItemCategory.Material, Rarity.Common, "Canos, chapas e engrenagens. Vale ouro na hora de construir.").Stack(100, 12).View(40f, -30f),
                Spec("pano", "Pano", ItemCategory.Material, Rarity.Common, "Retalhos de tecido. Vira bandagem, corda ou mochila.").Stack(100, 6).View(40f, -30f),
                Spec(VolcanoDeposit.itemId, "Obsidiana", ItemCategory.Material, Rarity.Rare, "Lava que esfriou rápido demais e virou vidro. Corta só de olhar. O comerciante paga bem, e uma granada recheada com isso rende o dobro.").Stack(30, 60).View(22f, -30f),
                Spec("polvora", "Pólvora", ItemCategory.Material, Rarity.Uncommon, "Pó preto e perigoso. Munição, granadas e C4 começam aqui.").Stack(100, 15).View(22f, -30f),
                Spec("corda", "Corda", ItemCategory.Material, Rarity.Common, "Corda trançada e firme. Usada em mochilas e explosivos.").Stack(100, 8).View(45f, -25f),
                Spec("mel", "Pote de Mel", ItemCategory.Food, Rarity.Uncommon, "Mel da sua colmeia. Doce, cura um pouco e nunca estraga.").Stack(6, 26).Eat(18f, 2f, 10f, 0f).Use(1.4f).View(20f, -24f).Grip(0.15f, 0f, 0.050f, 0.02f, 0f, 0f, 0f),
                Spec("frutinhas", "Frutinhas", ItemCategory.Food, Rarity.Common, "Frutinhas silvestres. Matam a fome e um pouco da sede.").Stack(10, 8).Eat(12f, 6f, 0f, 0f).Use(1f).View(36f, -30f).Grip(0.12f, 0f, 0.050f, 0.02f, 0f, 0f, 0f),
                Spec("carne_crua", "Carne Crua", ItemCategory.Food, Rarity.Common, "Dá para comer assim... mas faz mal. Melhor assar na fogueira.").Stack(5, 10).Eat(10f, 0f, -5f, 0f).Use(2f).View(50f, -25f).Grip(0.16f, 0f, 0.025f, 0.03f, -20f, 40f, 0f),
                Spec("carne_assada", "Carne Assada", ItemCategory.Food, Rarity.Common, "Carne assada no ponto. Enche a barriga e recupera um pouco de vida.").Stack(5, 18).Eat(35f, 0f, 5f, 0f).Use(2.5f).View(32f, -25f).Grip(0.17f, -0.02f, 0.032f, 0.03f, -20f, 60f, 0f),
                Spec("enlatado", "Enlatado", ItemCategory.Food, Rarity.Common, "Comida em lata. Dura para sempre e sustenta bem.").Stack(5, 25).Eat(40f, 5f, 0f, 0f).Use(3f).View(22f, -30f).Grip(0.11f, 0f, 0.055f, 0.02f, -8f, 180f, 0f),
                Spec("barra_cereal", "Barra de Cereal", ItemCategory.Food, Rarity.Common, "Lanche crocante para comer correndo.").Stack(5, 15).Eat(20f, 0f, 0f, 0f).Use(1.5f).View(50f, -20f).Grip(0.14f, 0f, 0.022f, 0.04f, -20f, 60f, 0f),
                Spec("peixe", "Peixe", ItemCategory.Food, Rarity.Common, "Peixe fresco do mar. Sobrevivente não tem frescura: come cru mesmo.").Size(2, 1).Stack(3, 20).Eat(25f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.24f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("agua", "Garrafa d'Água", ItemCategory.Drink, Rarity.Common, "Água limpa. Hidratação é sobrevivência.").Size(1, 2).Stack(3, 15).Eat(0f, 40f, 0f, 0f).Use(2f).View(14f, -28f).Grip(0.2f, 0f, 0.06f, 0.02f, -8f, 180f, 0f),
                Spec("refrigerante", "Refrigerante", ItemCategory.Drink, Rarity.Common, "Bem gelado. Mata a sede e dá um gás na estamina.").Stack(5, 18).Eat(5f, 25f, 0f, 30f).Use(1.5f).View(22f, -30f).Grip(0.11f, 0f, 0.06f, 0.02f, -8f, 180f, 0f),
                Spec("cantil", "Cantil", ItemCategory.Drink, Rarity.Uncommon, "Cantil militar cheio até a boca. Muita água num gole só.").Size(2, 2).Stack(1, 60).Eat(0f, 70f, 0f, 0f).Use(2.5f).View(16f, -24f).Grip(0.17f, 0f, 0.08f, 0.02f, 0f, 180f, 0f),
                Spec("maca", "Maçã", ItemCategory.Food, Rarity.Common, "Maçã vermelha e crocante. Mata a fome e refresca.").Stack(20, 10).Eat(14f, 8f, 0f, 0f).Use(1.2f).View(20f, -30f).Grip(0.095f, 0f, 0.040f, 0.02f, 0f, -20f, 8f),
                Spec("banana", "Banana", ItemCategory.Food, Rarity.Common, "Uma penca no ponto. Energia rápida para continuar correndo.").Stack(20, 12).Eat(18f, 2f, 0f, 15f).Use(1.2f).View(34f, -30f).Grip(0.17f, 0f, 0.030f, 0.03f, -10f, 30f, 0f),
                Spec("coco", "Coco Gelado", ItemCategory.Food, Rarity.Common, "Água de coco de canudinho e a polpa de sobremesa. Mata mais a sede do que a fome.").Stack(3, 14).Eat(12f, 32f, 0f, 0f).Use(2f).View(30f, -30f).Grip(0.17f, 0.02f, 0.055f, 0.02f, 0f, -25f, 0f),
                Spec("cenoura", "Cenoura", ItemCategory.Food, Rarity.Common, "Cenoura fresca da horta. Vai bem crua, melhor ainda no ensopado.").Stack(20, 8).Eat(12f, 4f, 0f, 0f).Use(1.2f).View(44f, -30f).Grip(0.18f, 0f, 0.022f, 0.03f, -15f, 100f, 0f),
                Spec("milho", "Milho", ItemCategory.Food, Rarity.Common, "Espiga ainda na palha. Crua é dura; na fogueira fica uma beleza.").Stack(20, 9).Eat(10f, 2f, 0f, 0f).Use(2f).View(40f, -30f).Grip(0.17f, 0f, 0.055f, 0.04f, -35f, 20f, 0f),
                Spec("milho_assado", "Milho Assado", ItemCategory.Food, Rarity.Common, "Milho tostado na brasa com manteiga derretendo. Sustenta e dá disposição.").Stack(5, 18).Eat(32f, 0f, 0f, 15f).Use(2f).View(40f, -34f).Grip(0.19f, 0f, 0.080f, 0.03f, -75f, 0f, 0f),
                Spec("peixe_assado", "Peixe Assado", ItemCategory.Food, Rarity.Common, "Peixe no espeto, dourado na fogueira. Bem melhor do que cru, e recupera um pouco de vida.").Size(2, 1).Stack(3, 32).Eat(42f, 0f, 8f, 0f).Use(2.5f).View(30f, -14f).Grip(0.25f, 0f, 0.030f, 0.04f, -10f, 70f, 0f),
                Spec("cogumelo", "Cogumelo", ItemCategory.Food, Rarity.Common, "Cogumelo da mata, dos que não fazem mal. Rende mais no espeto ou no ensopado.").Stack(5, 8).Eat(8f, 2f, 0f, 0f).Use(1.2f).View(20f, -30f).Grip(0.13f, 0f, 0.042f, 0.02f, 0f, 20f, 0f),
                Spec("cogumelo_assado", "Espeto de Cogumelo", ItemCategory.Food, Rarity.Common, "Cogumelos tostados no espeto. Leve, gostoso e faz bem.").Size(2, 1).Stack(3, 18).Eat(26f, 0f, 5f, 0f).Use(1.8f).View(26f, -14f).Grip(0.24f, 0f, 0.026f, 0.04f, -10f, 80f, 0f),
                Spec("pao", "Pão Francês", ItemCategory.Food, Rarity.Common, "Casquinha crocante, miolo macio. Ainda parece de hoje.").Stack(5, 14).Eat(28f, 0f, 0f, 0f).Use(1.8f).View(34f, -28f).Grip(0.17f, 0f, 0.026f, 0.03f, -10f, 60f, 0f),
                Spec("chocolate", "Chocolate", ItemCategory.Food, Rarity.Uncommon, "Barra ao leite. Enche pouco, mas devolve quase todo o fôlego.").Stack(5, 22).Eat(16f, 0f, 0f, 60f).Use(1.2f).View(52f, -24f).Grip(0.15f, 0f, 0.060f, 0.03f, -55f, 0f, 0f),
                Spec("ensopado", "Ensopado", ItemCategory.Food, Rarity.Uncommon, "Carne, cenoura e cogumelo em caldo quente. A melhor refeição que uma fogueira faz.").Size(2, 2).Stack(2, 60).Eat(70f, 25f, 15f, 20f).Use(3.5f).View(32f, -30f).Grip(0.18f, 0f, 0.058f, 0.03f, 0f, 200f, 0f),
                Spec("suco", "Suco de Laranja", ItemCategory.Drink, Rarity.Common, "Caixinha com canudo. Mata a sede e dá um pouco de energia.").Stack(5, 18).Eat(4f, 32f, 0f, 20f).Use(1.5f).View(20f, -30f).Grip(0.15f, 0f, 0.07f, 0.02f, -8f, 200f, 0f),
                Spec("bandagem", "Bandagem", ItemCategory.Medical, Rarity.Common, "Faixa limpa para estancar sangramentos. Cura 50% da vida em 2 segundos e dá para usar correndo.").Stack(5, 20).Eat(0f, 0f, 50f, 0f).Use(2f).View(36f, -30f).Grip(0.10f, 0f, 0.032f, 0.02f, 0f, 30f, 0f),
                Spec("kit_medico", "Kit Médico", ItemCategory.Medical, Rarity.Uncommon, "Kit de primeiros socorros completo. Cura 100% da vida e conserta perna quebrada em 2 segundos. Dá para usar correndo.").Size(2, 2).Stack(2, 90).Eat(0f, 0f, 100f, 0f).Use(2f).View(36f, -30f).Grip(0.17f, 0f, 0.048f, 0.03f, 0f, 180f, 0f),
                Spec("analgesico", "Analgésico", ItemCategory.Medical, Rarity.Uncommon, "Comprimidos fortes. Não curam: dão vida temporária, que some em um minuto, e 15 segundos sem sentir a perna quebrada.").Stack(5, 35).Numb(40f, 15f).Use(1.5f).View(28f, -30f).Grip(0.10f, 0f, 0.040f, 0.02f, -8f, 180f, 0f),
                Spec("camiseta", "Camiseta", ItemCategory.Clothing, Rarity.Common, "Camiseta amarela da seleção. Bolsos pequenos, coração grande.").Size(2, 2).Stack(1, 40).Wear(ClothingSlot.Shirt, 3, 2, 0f).Look(Swatch.ClothYellow, 0).View(8f, -24f),
                Spec("jaqueta", "Jaqueta", ItemCategory.Clothing, Rarity.Uncommon, "Jaqueta de couro grossa. Protege um pouco e tem bons bolsos.").Size(2, 2).Stack(1, 120).Wear(ClothingSlot.Shirt, 4, 3, 5f).Look(Swatch.Leather, 1).View(8f, -24f),
                Spec("moletom", "Moletom", ItemCategory.Clothing, Rarity.Common, "Moletom confortável com bolso canguru.").Size(2, 2).Stack(1, 80).Wear(ClothingSlot.Shirt, 4, 2, 0f).Look(Swatch.ClothGray, 2).View(8f, -24f),
                Spec("calca_jeans", "Calça Jeans", ItemCategory.Clothing, Rarity.Common, "Calça jeans resistente com bolsos de verdade.").Size(2, 2).Stack(1, 50).Wear(ClothingSlot.Pants, 3, 2, 0f).Look(Swatch.Denim, 0).View(8f, -24f),
                Spec("bermuda", "Bermuda", ItemCategory.Clothing, Rarity.Common, "Bermuda de praia. Fresquinha, mas guarda pouca coisa.").Size(2, 2).Stack(1, 30).Wear(ClothingSlot.Pants, 2, 2, 0f).Look(Swatch.ClothBlue, 1).View(8f, -24f),
                Spec("calca_cargo", "Calça Cargo", ItemCategory.Clothing, Rarity.Uncommon, "Calça cheia de bolsos laterais. Cabe muita tralha.").Size(2, 2).Stack(1, 140).Wear(ClothingSlot.Pants, 4, 3, 0f).Look(Swatch.ClothKhaki, 2).View(8f, -24f),
                Spec("colete_tatico", "Colete Tático", ItemCategory.Clothing, Rarity.Rare, "Colete com placas e porta-carregadores. 20% de proteção.").Size(2, 2).Stack(1, 400).Wear(ClothingSlot.Vest, 4, 3, 20f).Look(Swatch.ClothOlive, 0).View(8f, -24f),
                Spec("colete_policia", "Colete da Polícia", ItemCategory.Clothing, Rarity.Rare, "Colete à prova de balas. 30% de proteção, poucos bolsos.").Size(2, 2).Stack(1, 450).Wear(ClothingSlot.Vest, 3, 2, 30f).Look(Swatch.ClothNavy, 1).View(8f, -24f),
                Spec("mochila_pequena", "Mochila Pequena", ItemCategory.Clothing, Rarity.Uncommon, "Pequena e valente. Melhor que andar com tudo nas mãos.").Size(3, 2).Stack(1, 150).Wear(ClothingSlot.Backpack, 5, 4, 0f).Look(Swatch.ClothRed, 0).View(16f, -32f),
                Spec("mochila_militar", "Mochila Militar", ItemCategory.Clothing, Rarity.Rare, "Mochila do exército, robusta e espaçosa.").Size(3, 3).Stack(1, 500).Wear(ClothingSlot.Backpack, 6, 6, 0f).Look(Swatch.ClothOlive, 1).View(16f, -32f),
                Spec("mochila_viagem", "Mochila de Viagem", ItemCategory.Clothing, Rarity.Epic, "Mochila de trilha gigante. Cabe a casa inteira.").Size(3, 3).Stack(1, 700).Wear(ClothingSlot.Backpack, 8, 6, 0f).Look(Swatch.ClothOrange, 2).View(12f, -32f),
                Spec("bone", "Boné", ItemCategory.Clothing, Rarity.Common, "Protege do sol. De bala, nem tanto.").Stack(1, 25).Wear(ClothingSlot.Hat, 0, 0, 0f).Look(Swatch.ClothBlue, 0).View(34f, -24f),
                Spec("gorro", "Gorro", ItemCategory.Clothing, Rarity.Common, "Gorro de lã quentinho. 2% de proteção.").Stack(1, 30).Wear(ClothingSlot.Hat, 0, 0, 2f).Look(Swatch.ClothNavy, 1).View(34f, -24f),
                Spec("capacete", "Capacete Militar", ItemCategory.Clothing, Rarity.Rare, "Capacete de combate. 15% de proteção para a cabeça.").Size(2, 2).Stack(1, 350).Wear(ClothingSlot.Hat, 0, 0, 15f).Look(Swatch.ClothOlive, 2).View(34f, -24f),
                Spec("chapeu_cowboy", "Chapéu de Cowboy", ItemCategory.Clothing, Rarity.Uncommon, "Estilo de faroeste para o calor do deserto.").Size(2, 1).Stack(1, 60).Wear(ClothingSlot.Hat, 0, 0, 0f).Look(Swatch.Leather, 3).View(28f, -14f),
                Spec("ushanka", "Ushanka", ItemCategory.Clothing, Rarity.Uncommon, "Gorro de pele com estrela vermelha. 3% de proteção e orelhas quentes.").Size(2, 1).Stack(1, 70).Wear(ClothingSlot.Hat, 0, 0, 3f).Look(Swatch.ClothBrown, 4).View(24f, -20f),
                Spec("oculos_sol", "Óculos de Sol", ItemCategory.Clothing, Rarity.Common, "Óculos estilo aviador. Puro estilo.").Stack(1, 40).Wear(ClothingSlot.Glasses, 0, 0, 0f).Look(Swatch.ClothBlack, 0).View(18f, -24f),
                Spec("bandana", "Bandana", ItemCategory.Clothing, Rarity.Common, "Bandana vermelha para cobrir o rosto e esconder a identidade.").Stack(1, 20).Wear(ClothingSlot.Mask, 0, 0, 0f).Look(Swatch.ClothRed, 0).View(58f, -28f),
                Spec("mascara_gas", "Máscara de Gás", ItemCategory.Clothing, Rarity.Rare, "Filtra o ar da Zona Morta por 3 minutos. Depois o visor quebra e ela sai do rosto. 5% de proteção.").Size(2, 1).Stack(1, 200).Wear(ClothingSlot.Mask, 0, 0, 5f).Look(Swatch.ClothOlive, 1).View(14f, -28f),
                Spec("capacete_tatico", "Capacete de Forças Especiais", ItemCategory.Clothing, Rarity.Epic, "Abafador, trilho e cara de poucos amigos. 17% de proteção.").Size(2, 2).Stack(1, 900).Wear(ClothingSlot.Hat, 0, 0, 17f).Look(Swatch.LeadGray, 5).View(24f, -28f),
                Spec("touca_ladrao", "Touca de Ladrão", ItemCategory.Clothing, Rarity.Common, "Discreta como quem entra pela janela. Zero proteção, muita má intenção.").Stack(1, 30).Wear(ClothingSlot.Hat, 0, 0, 0f).Look(Swatch.ClothBlack, 6).View(34f, -24f),
                Spec("capacete_obra", "Capacete de Obra", ItemCategory.Clothing, Rarity.Uncommon, "Segura tijolo, coco e bronca do mestre de obras. 8% de proteção.").Size(2, 2).Stack(1, 100).Wear(ClothingSlot.Hat, 0, 0, 8f).Look(Swatch.MechaYellow, 7).View(34f, -24f),
                Spec("chapeu_palha", "Chapéu de Palha", ItemCategory.Clothing, Rarity.Common, "Sombra de sobra e cheiro de roça. As abelhas adoram.").Size(2, 1).Stack(1, 40).Wear(ClothingSlot.Hat, 0, 0, 0f).Look(Swatch.Hay, 8).View(28f, -14f),
                Spec("boina", "Boina", ItemCategory.Clothing, Rarity.Uncommon, "Torta de propósito. Ninguém discute com quem usa boina.").Stack(1, 60).Wear(ClothingSlot.Hat, 0, 0, 0f).Look(Swatch.TimberRed, 9).View(30f, 24f),
                Spec("bandana_cabeca", "Bandana de Cabeça", ItemCategory.Clothing, Rarity.Common, "Segura o cabelo e a pose de roqueiro.").Stack(1, 25).Wear(ClothingSlot.Hat, 0, 0, 0f).Look(Swatch.AirlinerTeal, 10).View(34f, -24f),
                Spec("capacete_moto", "Capacete de Moto", ItemCategory.Clothing, Rarity.Rare, "Deixa qualquer um mais rápido, na opinião de quem usa. 12% de proteção.").Size(2, 2).Stack(1, 300).Wear(ClothingSlot.Hat, 0, 0, 12f).Look(Swatch.HullRed, 11).View(16f, -28f),
                Spec("oculos_aviador", "Óculos de Aviador Antigo", ItemCategory.Clothing, Rarity.Uncommon, "Couro, latão e nenhuma hora de voo.").Stack(1, 90).Wear(ClothingSlot.Glasses, 0, 0, 0f).Look(Swatch.Leather, 1).View(24f, -20f),
                Spec("oculos_taticos", "Óculos Táticos", ItemCategory.Clothing, Rarity.Rare, "Poeira não entra. Bom senso também não. Combina com o capacete das forças especiais.").Stack(1, 160).Wear(ClothingSlot.Glasses, 0, 0, 0f).Look(Swatch.LeadGray, 2).View(24f, -20f),
                Spec("oculos_redondos", "Óculos Redondos", ItemCategory.Clothing, Rarity.Common, "Não melhora a mira, mas melhora o argumento.").Stack(1, 45).Wear(ClothingSlot.Glasses, 0, 0, 0f).Look(Swatch.ClothBrown, 3).View(18f, -24f),
                Spec("balaclava", "Balaclava", ItemCategory.Clothing, Rarity.Uncommon, "Só os olhos de fora. Esquenta o rosto e esfria a conversa. 1% de proteção.").Stack(1, 80).Wear(ClothingSlot.Mask, 0, 0, 1f).Look(Swatch.ClothBlack, 7).View(14f, -28f),
                Spec("mascara_ladrao", "Máscara de Ladrão", ItemCategory.Clothing, Rarity.Common, "Disfarce clássico: ninguém reconhece, todo mundo desconfia.").Stack(1, 35).Wear(ClothingSlot.Mask, 0, 0, 0f).Look(Swatch.ClothBlack, 8).View(24f, -20f),
                Spec("mascara_solda", "Máscara de Solda", ItemCategory.Clothing, Rarity.Rare, "Segura faísca, estilhaço e papo furado. 3% de proteção.").Size(2, 1).Stack(1, 220).Wear(ClothingSlot.Mask, 0, 0, 3f).Look(Swatch.LeadGray, 9).View(14f, -28f),
                Spec("mochila_assalto", "Mochila de Assalto", ItemCategory.Clothing, Rarity.Rare, "Compacta e com placa nas costas. Pouco espaço, 2% de proteção.").Size(2, 3).Stack(1, 420).Wear(ClothingSlot.Backpack, 4, 4, 2f).Look(Swatch.LeadGray, 4).View(16f, -32f),
                Spec("saco_ladrao", "Saco de Ladrão", ItemCategory.Clothing, Rarity.Epic, "Cabe a casa inteira e a do vizinho. Zero proteção, e o peso atrasa a fuga.").Size(3, 3).Stack(1, 900).Wear(ClothingSlot.Backpack, 8, 7, 0f).Burden(6f).Look(Swatch.ClothBlack, 5).View(16f, -32f),
                Spec("mochila_escolar", "Mochila Escolar", ItemCategory.Clothing, Rarity.Common, "Lanche, caderno e munição. O bolso sorri por você.").Size(2, 2).Stack(1, 100).Wear(ClothingSlot.Backpack, 4, 4, 0f).Look(Swatch.ClothBlue, 6).View(16f, -32f),
                Spec("cesto_vime", "Cesto de Vime", ItemCategory.Clothing, Rarity.Uncommon, "Feito para levar pão. Aceita granada sem reclamar.").Size(3, 3).Stack(1, 200).Wear(ClothingSlot.Backpack, 5, 5, 0f).Look(Swatch.LogLight, 7).View(22f, -32f),
                Spec("bolsa_tiracolo", "Bolsa a Tiracolo", ItemCategory.Clothing, Rarity.Common, "De couro, atravessada no peito. Pequena, mas cheia de charme.").Size(2, 2).Stack(1, 70).Wear(ClothingSlot.Backpack, 4, 3, 0f).Look(Swatch.Leather, 8).View(20f, -28f),
                Spec("cartao_azul", "Cartão Azul", ItemCategory.Misc, Rarity.Rare, "Crachá de acesso. Abre uma porta azul e fica preso no leitor. Lá dentro: armas pesadas e C4.").Stack(1, 0).View(64f, -24f),
                Spec("cartao_amarelo", "Cartão Amarelo", ItemCategory.Misc, Rarity.Epic, "Crachá de acesso. Abre uma porta amarela e fica preso no leitor. Lá dentro: armas melhores, C4, rádio de ataque aéreo e Toupeira.").Stack(1, 0).View(64f, -24f),
                Spec("cartao_vermelho", "Cartão Vermelho", ItemCategory.Misc, Rarity.Legendary, "Crachá de acesso. Abre uma porta vermelha e fica preso no leitor. Lá dentro fica o melhor da zona, e é a única sala com Canhão Orbital.").Stack(1, 0).View(64f, -24f),
                Spec("chave_cofre", "Chave do Cofre", ItemCategory.Misc, Rarity.Legendary, "Dourada, pesada e com um rubi no olho. O Dom Bellacorte dormia com ela debaixo do travesseiro. Abre o cofre da Villa.").Stack(1, 0).View(20f, -28f),
                Spec("radio_aereo", "Rádio de Ataque Aéreo", ItemCategory.Explosive, Rarity.Epic, "Mire no chão e clique: três aviões cruzam o céu e despejam um tapete de bombas dentro do círculo. Serve uma vez só.").Size(1, 2).Stack(1, 3500).Use(1.3f).View(14f, -26f),
                Spec("galao_gasolina", "Galão de Gasolina", ItemCategory.Material, Rarity.Uncommon, "Galão resistente de 30 litros. Despeje em um veículo ou gerador e encha de novo na bomba de um posto: ele não se gasta.").Size(2, 3).Stack(1, 60).View(14f, 28f).Grip(0.44f, 0f, -0.1f, 0.17f, 0f, 90f, -60f),
                Spec("galao_industrial", "Galão Industrial", ItemCategory.Material, Rarity.Rare, "Tambor de aço de 120 litros com alças, para carregar com as duas mãos. Enche na bomba e despeja como o galão comum, só que quatro vezes mais.").Size(3, 4).Stack(1, 320).View(14f, 28f).Grip(0.5f, 0f, -0.1f, 0.17f, 0f, 0f, 0f),
                Spec("kit_reparo", "Kit de Reparo", ItemCategory.Material, Rarity.Uncommon, "Caixa de ferramentas com peças e remendos. Segure o kit e interaja com um veículo para consertar 30% da lataria.").Size(2, 2).Stack(2, 110).View(26f, -30f).Grip(0.42f, 0f, -0.08f, 0.1f, 0f, 90f, -45f),
                Spec("canhao_orbital", "Canhão Orbital", ItemCategory.Explosive, Rarity.Legendary, "Mire no chão e clique: um satélite trava no alvo e, seis segundos depois, derrete o que estiver dentro do círculo. Só metal nível 3 inteiro aguenta, por um fio: depois bastam dois C4. Serve uma vez só.").Size(2, 2).Stack(1, 9000).Use(1.3f).View(12f, -28f),
                Spec("toupeira", "Toupeira", ItemCategory.Explosive, Rarity.Legendary, "Só funciona debaixo da terra. Marque um ponto dentro da caverna: em 20 segundos uma perfuratriz gigante atravessa a montanha, mói a base no caminho e explode. Bate 50% mais forte que o ataque aéreo: metal nível 1 cai, níveis 2 e 3 ficam danificados. Dá para destruí-la a tiros. Serve uma vez só.").Size(1, 2).Stack(1, 6500).Use(1.3f).View(10f, -28f),
                Spec("municao_30mm", "Munição 30 mm", ItemCategory.Material, Rarity.Rare, "Fita de projéteis explosivos para o canhão do blindado e do helicóptero militar. Chegue perto do veículo e interaja para carregar.").Size(2, 1).Stack(30, 40).View(24f, -32f),
                Spec("obus_tanque", "Obus de Tanque", ItemCategory.Material, Rarity.Epic, "Um tiro de canhão de tanque, pesado e barulhento. Chegue perto do tanque e interaja para carregar.").Size(3, 1).Stack(2, 260).View(16f, -28f),
                Spec("missil_tatico", "Míssil Tático", ItemCategory.Material, Rarity.Legendary, "Míssil de longo alcance para o caminhão lançador. Atravessa o mapa e abre um buraco em qualquer base.").Size(5, 2).Stack(1, 2400).View(14f, -30f),
                Spec("municao_20mm", "Munição 20 mm", ItemCategory.Material, Rarity.Rare, "Caixa de projéteis para o canhão dos caças. Chegue perto do avião e interaja para carregar.").Size(2, 1).Stack(60, 45).View(24f, -32f),
                Spec("missil_guiado", "Míssil Guiado", ItemCategory.Material, Rarity.Epic, "Persegue o alvo travado. Serve nos caças e no helicóptero militar: chegue perto e interaja para carregar.").Size(3, 1).Stack(1, 420).View(14f, -68f),
                Spec("bomba_aerea", "Bomba Aérea", ItemCategory.Material, Rarity.Epic, "Cai em linha reta e abre um buraco enorme. Serve nos aviões: chegue perto e interaja para carregar.").Size(3, 2).Stack(1, 480).View(16f, -62f),
                Spec("mochila_paraquedas", "Mochila com Paraquedas", ItemCategory.Clothing, Rarity.Epic, "Mochila do exército com um paraquedas dobrado em cima, que ocupa cinco casas. Caindo de muito alto, é só abrir e planar. Ele se dobra sozinho no pouso.").Size(3, 3).Stack(1, 850).Wear(ClothingSlot.Backpack, 6, 6, 0f).Reserve(5).Look(Swatch.ClothOlive, 3).View(16f, -32f),
                Spec("blusa_combate", "Blusa de Combate", ItemCategory.Clothing, Rarity.Rare, "Tecido grosso e cotoveleira. 4% de proteção e quase nenhum bolso: quem veste não veio fazer compras.").Size(2, 2).Stack(1, 260).Wear(ClothingSlot.Shirt, 2, 1, 4f).Look(Swatch.OliveDark, 3).View(8f, -24f),
                Spec("calca_combate", "Calça de Combate", ItemCategory.Clothing, Rarity.Rare, "Camuflada, com joelheira dura e coldre na coxa. 2% de proteção. Ajoelhar no cascalho virou passeio.").Size(2, 2).Stack(1, 260).Wear(ClothingSlot.Pants, 2, 2, 2f).Look(Swatch.OliveDark, 3).View(8f, -24f),
                Spec("colete_pesado", "Colete Pesado", ItemCategory.Clothing, Rarity.Epic, "Placa na frente, placa atrás e placa onde ninguém pensou. 32% de proteção e lugar para um chiclete.").Size(2, 2).Stack(1, 900).Wear(ClothingSlot.Vest, 2, 1, 32f).Look(Swatch.ClothBlack, 2).View(8f, -24f),
                Spec("casaco_ladrao", "Casaco Suspeito", ItemCategory.Clothing, Rarity.Uncommon, "Preto, comprido e cheio de bolsos por dentro. O relógio já veio com ele, juro.").Size(2, 2).Stack(1, 320).Wear(ClothingSlot.Shirt, 5, 4, 0f).Look(Swatch.ClothBlack, 4).View(8f, -24f),
                Spec("calca_larga", "Calça de Muambeiro", ItemCategory.Clothing, Rarity.Uncommon, "Larga e com bolso em cima de bolso. Se alguém perguntar, sempre foi tudo seu.").Size(2, 2).Stack(1, 240).Wear(ClothingSlot.Pants, 5, 3, 0f).Look(Swatch.SteelGrayDark, 4).View(8f, -24f),
                Spec("bolsa_ladrao", "Colete de Gatuno", ItemCategory.Clothing, Rarity.Rare, "Bolsos na frente, sacola atrás e um pé de cabra de brinde. Carrega muito e não protege nada.").Size(2, 2).Stack(1, 380).Wear(ClothingSlot.Vest, 6, 3, 0f).Look(Swatch.ClothBrown, 3).View(8f, -24f),
                Spec("camisa_xadrez", "Camisa Xadrez", ItemCategory.Clothing, Rarity.Common, "Flanela de lenhador, quentinha e amaciada. Barba não inclusa.").Size(2, 2).Stack(1, 70).Wear(ClothingSlot.Shirt, 4, 2, 0f).Look(Swatch.ClothRed, 5).View(8f, -24f),
                Spec("camisa_florida", "Camisa Florida", ItemCategory.Clothing, Rarity.Common, "Para quem naufragou, mas decidiu chamar de férias.").Size(2, 2).Stack(1, 55).Wear(ClothingSlot.Shirt, 3, 2, 0f).Look(Swatch.AirlinerTeal, 6).View(8f, -24f),
                Spec("regata", "Regata", ItemCategory.Clothing, Rarity.Common, "Ventilação máxima, bolso mínimo. O protetor solar fica por sua conta.").Size(2, 2).Stack(1, 25).Wear(ClothingSlot.Shirt, 2, 2, 0f).Look(Swatch.ClothWhite, 7).View(8f, -24f),
                Spec("terno", "Terno com Gravata", ItemCategory.Clothing, Rarity.Uncommon, "Reunião às nove, tiroteio às dez. O lenço continua dobrado até depois da explosão.").Size(2, 2).Stack(1, 220).Wear(ClothingSlot.Shirt, 3, 3, 0f).Look(Swatch.SteelGrayDark, 8).View(8f, -24f),
                Spec("macacao", "Blusa de Mecânico", ItemCategory.Clothing, Rarity.Common, "Cheira a óleo e a serviço bem feito. Com a Calça de Mecânico, vira um macacão completo.").Size(2, 2).Stack(1, 90).Wear(ClothingSlot.Shirt, 4, 2, 0f).Look(Swatch.RoofBlue, 9).View(8f, -24f),
                Spec("casaco_inverno", "Casacão de Inverno", ItemCategory.Clothing, Rarity.Uncommon, "Tão estofado que até tombo dói menos. 3% de proteção e capuz com pelinho.").Size(2, 2).Stack(1, 180).Wear(ClothingSlot.Shirt, 4, 3, 3f).Look(Swatch.HullRed, 10).View(8f, -24f),
                Spec("poncho", "Poncho", ItemCategory.Clothing, Rarity.Common, "Um cobertor com furo para a cabeça. Estilo, sombra e um certo mistério.").Size(2, 2).Stack(1, 75).Wear(ClothingSlot.Shirt, 3, 3, 0f).Look(Swatch.ClothBrown, 11).View(8f, -24f),
                Spec("calca_social", "Calça Social", ItemCategory.Clothing, Rarity.Common, "Vinco perfeito até no fim do mundo. Boa para casamento, enterro e fuga.").Size(2, 2).Stack(1, 60).Wear(ClothingSlot.Pants, 2, 2, 0f).Look(Swatch.SteelGrayDark, 5).View(8f, -24f),
                Spec("calca_macacao", "Calça de Mecânico", ItemCategory.Clothing, Rarity.Common, "Chave no bolso, estopa pendurada e remendo no joelho. Completa a Blusa de Mecânico.").Size(2, 2).Stack(1, 90).Wear(ClothingSlot.Pants, 4, 2, 0f).Look(Swatch.RoofBlue, 6).View(8f, -24f),
                Spec("calca_moletom", "Calça de Moletom", ItemCategory.Clothing, Rarity.Common, "No papel, é para treinar. Na prática, é para o sofá.").Size(2, 2).Stack(1, 45).Wear(ClothingSlot.Pants, 3, 2, 0f).Look(Swatch.ClothGray, 7).View(8f, -24f),
                Spec("kilt", "Kilt", ItemCategory.Clothing, Rarity.Uncommon, "Não é saia. Em dia de vento, boa sorte.").Size(2, 2).Stack(1, 95).Wear(ClothingSlot.Pants, 3, 2, 0f).Look(Swatch.ClothRed, 8).View(8f, -24f),
                Spec("colete_cacador", "Colete de Caçador", ItemCategory.Clothing, Rarity.Uncommon, "Cartuchos no peito e um bolsão nas costas. 6% de proteção e cara de quem conhece a mata.").Size(2, 2).Stack(1, 220).Wear(ClothingSlot.Vest, 5, 2, 6f).Look(Swatch.ClothKhaki, 4).View(8f, -24f),
                Spec("colete_salva_vidas", "Colete Salva-Vidas", ItemCategory.Clothing, Rarity.Uncommon, "Laranja para ser visto de longe, inclusive por quem atira. 8% de proteção, porque espuma também é placa.").Size(2, 2).Stack(1, 130).Wear(ClothingSlot.Vest, 2, 2, 8f).Look(Swatch.ClothOrange, 5).View(8f, -24f),
                Spec("sinalizador_carga", "Sinalizador de Carga", ItemCategory.Explosive, Rarity.Epic, "Acenda a céu aberto e um cargueiro despeja um caixote bem em cima de você. O problema é que todo mundo vê a fumaça. Serve uma vez só.").Size(1, 2).Stack(1, 2600).Use(1.3f).View(16f, -24f),
                Spec("elmo_cavaleiro", "Elmo de Candeia", ItemCategory.Clothing, Rarity.Rare, "Viseira, friso dourado e penacho de gala. 18% de proteção e uma fresta de dois dedos para enxergar o fim do mundo.").Size(2, 2).Stack(1, 520).Wear(ClothingSlot.Hat, 0, 0, 18f).Look(Swatch.DrillSteel, 12).View(8f, -38f),
                Spec("cota_cavaleiro", "Cota de Malha", ItemCategory.Clothing, Rarity.Rare, "Vinte mil argolas fechadas a mão, com ombreiras e braçal de aço. 7% de proteção. Coçar as costas virou lembrança.").Size(2, 2).Stack(1, 460).Wear(ClothingSlot.Shirt, 2, 1, 7f).Look(Swatch.RoofSlate, 12).View(8f, -24f),
                Spec("peitoral_cavaleiro", "Peitoral da Cidadela", ItemCategory.Clothing, Rarity.Epic, "Aço batido, faldas e o tabardo com a chama da Cidadela. 30% de proteção e 3% mais devagar: honra pesa.").Size(2, 2).Stack(1, 1300).Wear(ClothingSlot.Vest, 2, 1, 30f).Look(Swatch.DrillSteel, 6).View(8f, -24f).Boost(StatId.MoveSpeedPercent, -3f),
                Spec("grevas_cavaleiro", "Grevas de Candeia", ItemCategory.Clothing, Rarity.Rare, "Coxote, joelheira e escarpe, tudo no lugar. 8% de proteção e 2% mais devagar. Chegar de fininho saiu de moda.").Size(2, 2).Stack(1, 460).Wear(ClothingSlot.Pants, 2, 1, 8f).Look(Swatch.DrillIron, 9).View(8f, -24f).Boost(StatId.MoveSpeedPercent, -2f),
                Spec("elmo_nadir", "Coroa do Nadir", ItemCategory.Clothing, Rarity.Legendary, "Rocha do fundo, chifres e um par de olhos que não são os seus. 20% de proteção e 15% mais dano mágico. De noite, os bichos desviam o olhar primeiro.").Size(2, 2).Stack(1, 5200).Wear(ClothingSlot.Hat, 0, 0, 20f).Look(Swatch.DrillIron, 13).View(6f, -30f).Boost(StatId.MagicDamagePercent, 15f),
                Spec("manto_nadir", "Manto do Nadir", ItemCategory.Clothing, Rarity.Legendary, "A capa já veio rasgada, e ninguém quis perguntar por quem. 8% de proteção e recarga 12% mais rápida. Os cristais do ombro não são enfeite.").Size(2, 2).Stack(1, 4200).Wear(ClothingSlot.Shirt, 3, 2, 8f).Look(Swatch.DrillIron, 13).View(8f, -24f).Boost(StatId.ReloadSpeedPercent, 12f),
                Spec("couraca_nadir", "Couraça do Nadir", ItemCategory.Clothing, Rarity.Legendary, "Um geodo bate no lugar do peito. 34% de proteção, 15% mais energia mágica e oito lascas que flutuam atrás de você sem dar explicação.").Size(2, 2).Stack(1, 6800).Wear(ClothingSlot.Vest, 3, 1, 34f).Look(Swatch.DrillIron, 7).View(8f, -24f).Boost(StatId.MagicEnergyPercent, 15f),
                Spec("grevas_nadir", "Grevas do Nadir", ItemCategory.Clothing, Rarity.Legendary, "Pedra que anda mais rápido que gente. 10% de proteção e 5% mais velocidade. A gravidade desistiu de discutir.").Size(2, 2).Stack(1, 4200).Wear(ClothingSlot.Pants, 3, 2, 10f).Look(Swatch.DrillIron, 10).View(8f, -24f).Boost(StatId.MoveSpeedPercent, 5f),
                Spec("mapa_tesouro", "Mapa do Tesouro", ItemCategory.Misc, Rarity.Rare, "Veio numa garrafa, cheirando a rum. Abra para ver onde fica o X, vá até lá e segure o botão de interagir para cavar. O antigo dono não vai reclamar. Provavelmente.").Size(2, 1).Stack(1, 260).View(58f, -20f).Grip(0.34f, 0f, 0.02f, 0.02f, -52f, 0f, 0f),
                Spec(MafiaRules.packageId, "Pacote Lacrado", ItemCategory.Misc, Rarity.Rare, "Selo da Família Bellacorte e nenhum remetente. Leve até a entrega marcada no mapa antes do prazo. Não abra, não chacoalhe e não mostre para a polícia.").Size(2, 2).Stack(1, 60).View(34f, -28f).Grip(0.36f, 0f, 0.02f, 0.02f, -10f, 0f, 0f),
                Spec("vara_pesca", "Vara de Pesca", ItemCategory.Misc, Rarity.Common, "Olhe para a água, clique para lançar e espere a boia afundar. Depois é manter a linha na zona verde e soltar quando o bicho correr. Paciência não acompanha.").Size(3, 1).Stack(1, 90).View(8f, -6f).Grip(1.92f, 0f, 0f, 0f, 62f, 0f, 0f),
                Spec("sardinha", "Sardinha", ItemCategory.Food, Rarity.Common, "Pequena, prateada e sempre andando em turma. Duas na fogueira dão um prato.").Size(1, 1).Stack(5, 12).Eat(10f, 0f, 0f, 0f).Use(1.5f).View(62f, -12f).Grip(0.18f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("tilapia", "Tilápia", ItemCategory.Food, Rarity.Common, "Peixe de lagoa, calmo e gordinho. O arroz com feijão da pescaria.").Size(2, 1).Stack(3, 30).Eat(22f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.25f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("truta", "Truta", ItemCategory.Food, Rarity.Common, "Gosta de água gelada e de fazer você passar frio atrás dela.").Size(2, 1).Stack(3, 34).Eat(24f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.27f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("robalo", "Robalo", ItemCategory.Food, Rarity.Uncommon, "Listra preta, cara de poucos amigos e um puxão respeitável. O comerciante paga bem.").Size(2, 1).Stack(2, 85).Eat(34f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.32f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("tucunare", "Tucunaré", ItemCategory.Food, Rarity.Uncommon, "O valentão da lagoa. Tem um olho desenhado no rabo para confundir quem vem atrás.").Size(2, 1).Stack(2, 85).Eat(34f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.3f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("salmao", "Salmão", ItemCategory.Food, Rarity.Uncommon, "Nadou contra a corrente a vida inteira e perdeu para você. Rende duas porções na fogueira.").Size(2, 1).Stack(2, 95).Eat(38f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.34f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("baiacu", "Baiacu", ItemCategory.Food, Rarity.Uncommon, "Parece uma bola e é veneno puro. Comer dói bastante. Vender é bem mais saudável.").Size(2, 2).Stack(1, 80).Eat(8f, 0f, -45f, 0f).Use(3f).View(62f, -12f).Grip(0.24f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("atum", "Atum", ItemCategory.Food, Rarity.Rare, "Quase do seu tamanho e com o triplo da força. Só aparece no fundo. Rende quatro porções na fogueira.").Size(4, 2).Stack(1, 260).Eat(60f, 0f, 0f, 0f).Use(5f).View(62f, -12f).Grip(0.36f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("bagre_cego", "Bagre Cego", ItemCategory.Food, Rarity.Common, "Nunca viu a luz e não faz questão. Encontra tudo pelo bigode, inclusive o anzol.").Size(2, 1).Stack(3, 38).Eat(26f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.3f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("peixe_lume", "Peixe-Lume", ItemCategory.Food, Rarity.Rare, "Carrega a própria lâmpada na testa. Depois de comer, o cansaço passa. O brilho na barriga também, uma hora.").Size(2, 1).Stack(1, 280).Eat(30f, 10f, 15f, 100f).Use(3f).View(62f, -12f).Grip(0.27f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("peixe_ouro", "Peixe de Ouro", ItemCategory.Food, Rarity.Legendary, "Dizem que realiza desejos. Este só realizou o seu de ficar rico: o comerciante paga uma fortuna. Dá para comer, mas seria um crime.").Size(2, 1).Stack(1, 3000).Eat(50f, 50f, 100f, 100f).Use(4f).View(62f, -12f).Grip(0.28f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec(BoatBook.rowItem, "Bote Desmontado", ItemCategory.Material, Rarity.Uncommon, "Tábuas numeradas, corda e otimismo. Segure, olhe para a água e monte em segundos. Cabem três, se ninguém sambar.").Size(4, 2).Stack(1, 420).View(26f, -30f).Grip(0.42f, 0f, -0.08f, 0.1f, 0f, 90f, -45f),
                Spec(BoatBook.motorItem, "Motor de Popa", ItemCategory.Material, Rarity.Rare, "Aposenta os remos. Segure e interaja com um bote para encaixar. Bebe gasolina do galão, como todo mundo.").Size(2, 3).Stack(1, 650).View(20f, -40f).Grip(0.42f, 0f, -0.08f, 0.1f, 0f, 90f, -45f),
                Spec("vale_" + BoatBook.ski, "Vale: Moto Aquática", ItemCategory.Material, Rarity.Rare, "Documento quitado. Segure, olhe para a água e a moto aparece. Não pergunte de onde.").Size(1, 1).Stack(1, 2600).View(30f, -30f),
                Spec("vale_" + BoatBook.speed, "Vale: Lancha", ItemCategory.Material, Rarity.Epic, "Documento quitado de uma lancha. Segure e olhe para a água funda. O vendedor garante que ela flutua.").Size(1, 1).Stack(1, 4200).View(30f, -30f),
                Spec("vale_" + BoatBook.sail, "Vale: Veleiro", ItemCategory.Material, Rarity.Epic, "Documento quitado de um veleiro. Não gasta gasolina, só paciência. Segure e olhe para a água funda.").Size(1, 1).Stack(1, 3200).View(30f, -30f),
                Spec("vale_" + BoatBook.trawler, "Vale: Traineira", ItemCategory.Material, Rarity.Legendary, "Documento quitado de uma traineira: cabine, cama, porão e uma rede que trabalha por você. Segure e olhe para a água funda.").Size(1, 1).Stack(1, 7800).View(30f, -30f),
                Spec("bota_velha", "Bota Velha", ItemCategory.Misc, Rarity.Common, "Pé esquerdo, tamanho 42, com alga de brinde. Em algum lugar do mar existe a direita.").Size(2, 2).Stack(1, 6).View(14f, -62f)
            };
        }

        internal static ItemSpec Spec(string id, string name, ItemCategory category, Rarity rarity, string description)
        {
            return new ItemSpec { id = id, name = name, category = category, rarity = rarity, description = description };
        }
    }
}
