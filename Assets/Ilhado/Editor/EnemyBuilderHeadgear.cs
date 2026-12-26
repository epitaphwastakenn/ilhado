using System.Collections.Generic;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        static void SellHeadgear(string shop, List<ShopEntry> stock)
        {
            switch (shop)
            {
                case "shop_tundra":
                    Sell(stock, "balaclava", 1, 110);
                    Sell(stock, "oculos_aviador", 1, 130);
                    Sell(stock, "oculos_taticos", 1, 220);
                    Sell(stock, "mochila_assalto", 1, 520);
                    Sell(stock, "capacete_tatico", 1, 1100);
                    break;
                case "shop_abismo":
                    Sell(stock, "capacete_obra", 1, 130);
                    Sell(stock, "bandana_cabeca", 1, 30);
                    Sell(stock, "mascara_solda", 1, 280);
                    Sell(stock, "cesto_vime", 1, 90);
                    Sell(stock, "mochila_escolar", 1, 130);
                    break;
                case "shop_deserto":
                    Sell(stock, "chapeu_palha", 1, 50);
                    Sell(stock, "capacete_obra", 1, 130);
                    Sell(stock, "mascara_solda", 1, 280);
                    Sell(stock, "touca_ladrao", 1, 40);
                    Sell(stock, "mascara_ladrao", 1, 45);
                    Sell(stock, "saco_ladrao", 1, 1100);
                    break;
                default:
                    Sell(stock, "chapeu_palha", 1, 50);
                    Sell(stock, "bandana_cabeca", 1, 30);
                    Sell(stock, "oculos_redondos", 1, 55);
                    Sell(stock, "bolsa_tiracolo", 1, 90);
                    Sell(stock, "mochila_escolar", 1, 130);
                    Sell(stock, "capacete_moto", 1, 380);
                    break;
            }
        }
    }
}
