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
        public float gripSize;
        public Vector3 gripOffset;
        public Vector3 gripEuler;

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
            return new List<ItemSpec>
            {
                Spec("coin", "Moeda", ItemCategory.Currency, Rarity.Common, "Moeda de ouro do arquipélago. Os comerciantes aceitam sem perguntar de onde veio.").Stack(999, 1).View(40f, -30f),
                Spec("madeira", "Madeira", ItemCategory.Material, Rarity.Common, "Toras firmes, base de qualquer construção que se preze.").Stack(100, 5).View(30f, -35f),
                Spec("pedra", "Pedra", ItemCategory.Material, Rarity.Common, "Pedra bruta para fundações, fogueiras e paredes grossas.").Stack(100, 5).View(26f, -30f),
                Spec("metal", "Sucata de Metal", ItemCategory.Material, Rarity.Common, "Canos, chapas e engrenagens. Vale ouro na hora de construir.").Stack(100, 12).View(40f, -30f),
                Spec("pano", "Pano", ItemCategory.Material, Rarity.Common, "Retalhos de tecido. Vira bandagem, corda ou mochila.").Stack(100, 6).View(40f, -30f),
                Spec("polvora", "Pólvora", ItemCategory.Material, Rarity.Uncommon, "Pó preto e perigoso. Munição, granadas e C4 começam aqui.").Stack(100, 15).View(22f, -30f),
                Spec("corda", "Corda", ItemCategory.Material, Rarity.Common, "Corda trançada e firme. Usada em mochilas e explosivos.").Stack(100, 8).View(45f, -25f),
                Spec("frutinhas", "Frutinhas", ItemCategory.Food, Rarity.Common, "Frutinhas silvestres. Matam a fome e um pouco da sede.").Stack(10, 8).Eat(12f, 6f, 0f, 0f).Use(1f).View(36f, -30f).Grip(0.12f, 0f, 0.050f, 0.02f, 0f, 0f, 0f),
                Spec("carne_crua", "Carne Crua", ItemCategory.Food, Rarity.Common, "Dá para comer assim... mas faz mal. Melhor assar na fogueira.").Stack(5, 10).Eat(10f, 0f, -5f, 0f).Use(2f).View(50f, -25f).Grip(0.16f, 0f, 0.025f, 0.03f, -20f, 40f, 0f),
                Spec("carne_assada", "Carne Assada", ItemCategory.Food, Rarity.Common, "Carne assada no ponto. Enche a barriga e recupera um pouco de vida.").Stack(5, 18).Eat(35f, 0f, 5f, 0f).Use(2.5f).View(32f, -25f).Grip(0.17f, -0.02f, 0.032f, 0.03f, -20f, 60f, 0f),
                Spec("enlatado", "Enlatado", ItemCategory.Food, Rarity.Common, "Comida em lata. Dura para sempre e sustenta bem.").Stack(5, 25).Eat(40f, 5f, 0f, 0f).Use(3f).View(22f, -30f).Grip(0.11f, 0f, 0.055f, 0.02f, -8f, 180f, 0f),
                Spec("barra_cereal", "Barra de Cereal", ItemCategory.Food, Rarity.Common, "Lanche crocante para comer correndo.").Stack(5, 15).Eat(20f, 0f, 0f, 0f).Use(1.5f).View(50f, -20f).Grip(0.14f, 0f, 0.022f, 0.04f, -20f, 60f, 0f),
                Spec("peixe", "Peixe", ItemCategory.Food, Rarity.Common, "Peixe fresco do mar. Sobrevivente não tem frescura: come cru mesmo.").Size(2, 1).Stack(3, 20).Eat(25f, 0f, 0f, 0f).Use(3f).View(62f, -12f).Grip(0.24f, 0f, 0.022f, 0.03f, -10f, 60f, 0f),
                Spec("agua", "Garrafa d'Água", ItemCategory.Drink, Rarity.Common, "Água limpa. Hidratação é sobrevivência.").Size(1, 2).Stack(3, 15).Eat(0f, 40f, 0f, 0f).Use(2f).View(14f, -28f).Grip(0.2f, 0f, 0.06f, 0.02f, -8f, 180f, 0f),
                Spec("refrigerante", "Refrigerante", ItemCategory.Drink, Rarity.Common, "Bem gelado. Mata a sede e dá um gás na estamina.").Stack(5, 18).Eat(5f, 25f, 0f, 30f).Use(1.5f).View(22f, -30f).Grip(0.11f, 0f, 0.06f, 0.02f, -8f, 180f, 0f),
                Spec("cantil", "Cantil", ItemCategory.Drink, Rarity.Uncommon, "Cantil militar cheio até a boca. Muita água num gole só.").Size(2, 2).Stack(1, 60).Eat(0f, 70f, 0f, 0f).Use(2.5f).View(16f, -24f).Grip(0.17f, 0f, 0.08f, 0.02f, 0f, 180f, 0f),
                Spec("maca", "Maçã", ItemCategory.Food, Rarity.Common, "Maçã vermelha e crocante. Mata a fome e refresca.").Stack(5, 10).Eat(14f, 8f, 0f, 0f).Use(1.2f).View(20f, -30f).Grip(0.095f, 0f, 0.040f, 0.02f, 0f, -20f, 8f),
                Spec("banana", "Banana", ItemCategory.Food, Rarity.Common, "Uma penca no ponto. Energia rápida para continuar correndo.").Stack(5, 12).Eat(18f, 2f, 0f, 15f).Use(1.2f).View(34f, -30f).Grip(0.17f, 0f, 0.030f, 0.03f, -10f, 30f, 0f),
                Spec("coco", "Coco Gelado", ItemCategory.Food, Rarity.Common, "Água de coco de canudinho e a polpa de sobremesa. Mata mais a sede do que a fome.").Stack(3, 14).Eat(12f, 32f, 0f, 0f).Use(2f).View(30f, -30f).Grip(0.17f, 0.02f, 0.055f, 0.02f, 0f, -25f, 0f),
                Spec("cenoura", "Cenoura", ItemCategory.Food, Rarity.Common, "Cenoura fresca da horta. Vai bem crua, melhor ainda no ensopado.").Stack(5, 8).Eat(12f, 4f, 0f, 0f).Use(1.2f).View(44f, -30f).Grip(0.18f, 0f, 0.022f, 0.03f, -15f, 100f, 0f),
                Spec("milho", "Milho", ItemCategory.Food, Rarity.Common, "Espiga ainda na palha. Crua é dura; na fogueira fica uma beleza.").Stack(5, 9).Eat(10f, 2f, 0f, 0f).Use(2f).View(40f, -30f).Grip(0.17f, 0f, 0.055f, 0.04f, -35f, 20f, 0f),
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
                Spec("camiseta", "Camiseta", ItemCategory.Clothing, Rarity.Common, "Camiseta amarela da seleção. Bolsos pequenos, coração grande.").Size(2, 2).Stack(1, 40).Wear(ClothingSlot.Shirt, 3, 2, 0f).Look(Swatch.ClothYellow, 0).View(58f, -28f),
                Spec("jaqueta", "Jaqueta", ItemCategory.Clothing, Rarity.Uncommon, "Jaqueta de couro grossa. Protege um pouco e tem bons bolsos.").Size(2, 2).Stack(1, 120).Wear(ClothingSlot.Shirt, 4, 3, 5f).Look(Swatch.Leather, 1).View(58f, -28f),
                Spec("moletom", "Moletom", ItemCategory.Clothing, Rarity.Common, "Moletom confortável com bolso canguru.").Size(2, 2).Stack(1, 80).Wear(ClothingSlot.Shirt, 4, 2, 0f).Look(Swatch.ClothGray, 2).View(58f, -28f),
                Spec("calca_jeans", "Calça Jeans", ItemCategory.Clothing, Rarity.Common, "Calça jeans resistente com bolsos de verdade.").Size(2, 2).Stack(1, 50).Wear(ClothingSlot.Pants, 3, 2, 0f).Look(Swatch.Denim, 0).View(58f, -28f),
                Spec("bermuda", "Bermuda", ItemCategory.Clothing, Rarity.Common, "Bermuda de praia. Fresquinha, mas guarda pouca coisa.").Size(2, 2).Stack(1, 30).Wear(ClothingSlot.Pants, 2, 2, 0f).Look(Swatch.ClothBlue, 1).View(58f, -28f),
                Spec("calca_cargo", "Calça Cargo", ItemCategory.Clothing, Rarity.Uncommon, "Calça cheia de bolsos laterais. Cabe muita tralha.").Size(2, 2).Stack(1, 140).Wear(ClothingSlot.Pants, 4, 3, 0f).Look(Swatch.ClothKhaki, 2).View(58f, -28f),
                Spec("colete_tatico", "Colete Tático", ItemCategory.Clothing, Rarity.Rare, "Colete com placas e porta-carregadores. 20% de proteção.").Size(2, 2).Stack(1, 400).Wear(ClothingSlot.Vest, 4, 3, 20f).Look(Swatch.ClothOlive, 0).View(58f, -28f),
                Spec("colete_policia", "Colete da Polícia", ItemCategory.Clothing, Rarity.Rare, "Colete à prova de balas. 30% de proteção, poucos bolsos.").Size(2, 2).Stack(1, 450).Wear(ClothingSlot.Vest, 3, 2, 30f).Look(Swatch.ClothNavy, 1).View(58f, -28f),
                Spec("mochila_pequena", "Mochila Pequena", ItemCategory.Clothing, Rarity.Uncommon, "Mochila escolar. Melhor que andar com tudo nas mãos.").Size(3, 2).Stack(1, 150).Wear(ClothingSlot.Backpack, 5, 4, 0f).Look(Swatch.ClothRed, 0).View(16f, -32f),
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
                Spec("cartao_azul", "Cartão Azul", ItemCategory.Misc, Rarity.Rare, "Crachá de acesso. Abre uma porta azul e fica preso no leitor.").Stack(1, 0).View(64f, -24f),
                Spec("cartao_amarelo", "Cartão Amarelo", ItemCategory.Misc, Rarity.Epic, "Crachá de acesso. Abre uma porta amarela e fica preso no leitor.").Stack(1, 0).View(64f, -24f),
                Spec("cartao_vermelho", "Cartão Vermelho", ItemCategory.Misc, Rarity.Legendary, "Crachá de acesso. Abre uma porta vermelha e fica preso no leitor.").Stack(1, 0).View(64f, -24f),
                Spec("radio_aereo", "Rádio de Ataque Aéreo", ItemCategory.Explosive, Rarity.Epic, "Mire no chão e clique: três aviões cruzam o céu e despejam um tapete de bombas dentro do círculo. Serve uma vez só.").Size(1, 2).Stack(1, 3500).Use(1.3f).View(14f, -26f),
                Spec("galao_gasolina", "Galão de Gasolina", ItemCategory.Material, Rarity.Uncommon, "Vinte litros de gasolina. Segure o galão e interaja com um veículo ou um gerador para encher o tanque.").Size(2, 3).Stack(1, 60).View(16f, -28f).Grip(0.44f, 0f, -0.1f, 0.17f, 0f, 90f, -60f),
                Spec("kit_reparo", "Kit de Reparo", ItemCategory.Material, Rarity.Uncommon, "Caixa de ferramentas com peças e remendos. Segure o kit e interaja com um veículo para consertar 30% da lataria.").Size(2, 2).Stack(2, 110).View(26f, -30f).Grip(0.42f, 0f, -0.08f, 0.1f, 0f, 90f, -45f),
                Spec("canhao_orbital", "Canhão Orbital", ItemCategory.Explosive, Rarity.Legendary, "Mire no chão e clique: um satélite trava no alvo e, seis segundos depois, derrete tudo o que estiver dentro do círculo, até base de metal. Serve uma vez só.").Size(2, 2).Stack(1, 9000).Use(1.3f).View(12f, -28f),
                Spec("toupeira", "Toupeira", ItemCategory.Explosive, Rarity.Legendary, "Só funciona debaixo da terra. Marque um ponto dentro da caverna: em 20 segundos uma perfuratriz gigante atravessa a montanha, fura a parede, esmaga a base e explode. Dá para destruí-la a tiros. Serve uma vez só.").Size(1, 2).Stack(1, 6500).Use(1.3f).View(10f, -28f),
                Spec("municao_30mm", "Munição 30 mm", ItemCategory.Material, Rarity.Rare, "Fita de projéteis explosivos para o canhão do blindado e do helicóptero militar. Chegue perto do veículo e interaja para carregar.").Size(2, 1).Stack(30, 40).View(24f, -32f),
                Spec("obus_tanque", "Obus de Tanque", ItemCategory.Material, Rarity.Epic, "Um tiro de canhão de tanque, pesado e barulhento. Chegue perto do tanque e interaja para carregar.").Size(3, 1).Stack(2, 260).View(16f, -28f),
                Spec("missil_tatico", "Míssil Tático", ItemCategory.Material, Rarity.Legendary, "Míssil de longo alcance para o caminhão lançador. Atravessa o mapa e abre um buraco em qualquer base.").Size(5, 2).Stack(1, 2400).View(14f, -30f),
                Spec("municao_20mm", "Munição 20 mm", ItemCategory.Material, Rarity.Rare, "Caixa de projéteis para o canhão dos caças. Chegue perto do avião e interaja para carregar.").Size(2, 1).Stack(60, 45).View(24f, -32f),
                Spec("missil_guiado", "Míssil Guiado", ItemCategory.Material, Rarity.Epic, "Persegue o alvo travado. Serve nos caças e no helicóptero militar: chegue perto e interaja para carregar.").Size(3, 1).Stack(1, 420).View(14f, -68f),
                Spec("bomba_aerea", "Bomba Aérea", ItemCategory.Material, Rarity.Epic, "Cai em linha reta e abre um buraco enorme. Serve nos aviões: chegue perto e interaja para carregar.").Size(3, 2).Stack(1, 480).View(16f, -62f),
                Spec("mochila_paraquedas", "Mochila com Paraquedas", ItemCategory.Clothing, Rarity.Epic, "Mochila do exército com um paraquedas dobrado em cima, que ocupa cinco casas. Caindo de muito alto, é só abrir e planar. Ele se dobra sozinho no pouso.").Size(3, 3).Stack(1, 850).Wear(ClothingSlot.Backpack, 6, 6, 0f).Reserve(5).Look(Swatch.ClothOlive, 3).View(16f, -32f),
            };
        }

        static ItemSpec Spec(string id, string name, ItemCategory category, Rarity rarity, string description)
        {
            return new ItemSpec { id = id, name = name, category = category, rarity = rarity, description = description };
        }
    }
}
