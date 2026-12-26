using System.Collections.Generic;
using UnityEditor;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        public static void RefreshShops()
        {
            BuildKit.EnsureFolder(outfitFolder);
            BuildKit.EnsureFolder(AssetPaths.shopsFolder);
            ScanItems();
            BuildShops();
            AssetDatabase.SaveAssets();
        }

        static void Garments(List<ShopEntry> stock, string map)
        {
            switch (map)
            {
                case "ilha":
                    Sell(stock, "camisa_florida", 1, 60);
                    Sell(stock, "colete_salva_vidas", 1, 140);
                    Sell(stock, "bolsa_ladrao", 1, 420);
                    break;
                case "tundra":
                    Sell(stock, "casaco_inverno", 1, 200);
                    Sell(stock, "camisa_xadrez", 1, 75);
                    Sell(stock, "colete_cacador", 1, 240);
                    break;
                case CavernMap.id:
                    Sell(stock, "poncho", 1, 80);
                    Sell(stock, "casaco_inverno", 1, 200);
                    Sell(stock, "macacao", 1, 120);
                    break;
                default:
                    Sell(stock, "poncho", 1, 80);
                    Sell(stock, "terno", 1, 240);
                    Sell(stock, "casaco_ladrao", 1, 350);
                    break;
            }
        }
    }
}
