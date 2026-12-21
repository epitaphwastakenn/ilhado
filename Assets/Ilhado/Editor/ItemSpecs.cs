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
        public float armor;
        public Swatch tint = Swatch.White;
        public int wornStyle;
        public float food;
        public float water;
        public float health;
        public float stamina;
        public float useTime = 1f;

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
                Spec("frutinhas", "Frutinhas", ItemCategory.Food, Rarity.Common, "Frutinhas silvestres. Matam a fome e um pouco da sede.").Stack(10, 8).Eat(12f, 6f, 0f, 0f).Use(1f).View(36f, -30f),
                Spec("carne_crua", "Carne Crua", ItemCategory.Food, Rarity.Common, "Dá para comer assim... mas faz mal. Melhor assar na fogueira.").Stack(5, 10).Eat(10f, 0f, -5f, 0f).Use(2f).View(50f, -25f),
                Spec("carne_assada", "Carne Assada", ItemCategory.Food, Rarity.Common, "Carne assada no ponto. Enche a barriga e recupera um pouco de vida.").Stack(5, 18).Eat(35f, 0f, 5f, 0f).Use(2.5f).View(32f, -25f),
                Spec("enlatado", "Enlatado", ItemCategory.Food, Rarity.Common, "Comida em lata. Dura para sempre e sustenta bem.").Stack(5, 25).Eat(40f, 5f, 0f, 0f).Use(3f).View(22f, -30f),
                Spec("barra_cereal", "Barra de Cereal", ItemCategory.Food, Rarity.Common, "Lanche crocante para comer correndo.").Stack(5, 15).Eat(20f, 0f, 0f, 0f).Use(1.5f).View(50f, -20f),
                Spec("peixe", "Peixe", ItemCategory.Food, Rarity.Common, "Peixe fresco do mar. Sobrevivente não tem frescura: come cru mesmo.").Size(2, 1).Stack(3, 20).Eat(25f, 0f, 0f, 0f).Use(3f).View(62f, -12f),
                Spec("agua", "Garrafa d'Água", ItemCategory.Drink, Rarity.Common, "Água limpa. Hidratação é sobrevivência.").Size(1, 2).Stack(3, 15).Eat(0f, 40f, 0f, 0f).Use(2f).View(14f, -28f),
                Spec("refrigerante", "Refrigerante", ItemCategory.Drink, Rarity.Common, "Bem gelado. Mata a sede e dá um gás na estamina.").Stack(5, 18).Eat(5f, 25f, 0f, 30f).Use(1.5f).View(22f, -30f),
                Spec("cantil", "Cantil", ItemCategory.Drink, Rarity.Uncommon, "Cantil militar cheio até a boca. Muita água num gole só.").Size(2, 2).Stack(1, 60).Eat(0f, 70f, 0f, 0f).Use(2.5f).View(16f, -24f),
                Spec("bandagem", "Bandagem", ItemCategory.Medical, Rarity.Common, "Faixa limpa para estancar sangramentos. Cura 50% da vida em 2 segundos e dá para usar correndo.").Stack(5, 20).Eat(0f, 0f, 50f, 0f).Use(2f).View(36f, -30f),
                Spec("kit_medico", "Kit Médico", ItemCategory.Medical, Rarity.Uncommon, "Kit de primeiros socorros completo. Cura 100% da vida e conserta perna quebrada em 2 segundos. Dá para usar correndo.").Size(2, 2).Stack(2, 90).Eat(0f, 0f, 100f, 0f).Use(2f).View(36f, -30f),
                Spec("analgesico", "Analgésico", ItemCategory.Medical, Rarity.Uncommon, "Comprimidos fortes. Cura 35% da vida e dá para usar correndo.").Stack(5, 35).Eat(0f, 0f, 35f, 0f).Use(1.5f).View(28f, -30f),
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
                Spec("mascara_gas", "Máscara de Gás", ItemCategory.Clothing, Rarity.Rare, "Protege o rosto e assusta qualquer um. 5% de proteção.").Size(2, 1).Stack(1, 200).Wear(ClothingSlot.Mask, 0, 0, 5f).Look(Swatch.ClothOlive, 1).View(14f, -28f),
                Spec("radio_aereo", "Rádio de Ataque Aéreo", ItemCategory.Explosive, Rarity.Epic, "Mire no chão e clique: três aviões cruzam o céu e despejam um tapete de bombas dentro do círculo. Serve uma vez só.").Size(1, 2).Stack(1, 3500).Use(1.3f).View(16f, 156f),
            };
        }

        static ItemSpec Spec(string id, string name, ItemCategory category, Rarity rarity, string description)
        {
            return new ItemSpec { id = id, name = name, category = category, rarity = rarity, description = description };
        }
    }
}
