using System.Linq;

namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static string[] CommonClothes(string map)
        {
            switch (map)
            {
                case "tundra": return new[] { "camisa_xadrez", "calca_moletom", "camisa_xadrez", "macacao" };
                case "deserto": return new[] { "regata", "poncho", "camisa_xadrez", "calca_social" };
                case CavernMap.id: return new[] { "macacao", "calca_moletom", "poncho", "regata" };
                default: return new[] { "camisa_florida", "regata", "calca_moletom", "camisa_xadrez" };
            }
        }

        static string[] RareClothes(string map)
        {
            switch (map)
            {
                case "tundra": return new[] { "casaco_inverno", "casaco_inverno", "colete_cacador", "casaco_ladrao", "kilt" };
                case "deserto": return new[] { "casaco_ladrao", "calca_larga", "terno", "colete_cacador", "calca_macacao" };
                case CavernMap.id: return new[] { "casaco_inverno", "calca_macacao", "colete_cacador", "casaco_ladrao", "kilt" };
                default: return new[] { "colete_salva_vidas", "terno", "casaco_ladrao", "calca_larga", "kilt" };
            }
        }

        static Draft WithClothes(Draft t, MapLoot map, LootTag tag)
        {
            if (Holds(t, map.clothing)) Blend(t, map.clothing, CommonClothes(map.id), 0.45f);
            if (Holds(t, map.rareClothing)) Blend(t, map.rareClothing, RareClothes(map.id), 0.6f);
            switch (tag)
            {
                case LootTag.Bedroom:
                case LootTag.Living:
                    Split(t, "mochila_pequena", 0.15f, "bolsa_ladrao");
                    Split(t, "pano", 0.06f, "casaco_ladrao", "calca_larga");
                    break;
                case LootTag.Office:
                    Split(t, "coin", 0.09f, "terno", "calca_social");
                    break;
                case LootTag.Police:
                    Split(t, "taco", 0.35f, "bolsa_ladrao", "casaco_ladrao", "calca_larga");
                    break;
                case LootTag.Military:
                    Split(t, "colete_tatico", 0.2f, "colete_pesado");
                    Split(t, "calca_cargo", 0.55f, "calca_combate", "blusa_combate");
                    break;
                case LootTag.Deadzone:
                    Split(t, "colete_tatico", 0.35f, "colete_pesado");
                    Split(t, "metal", 0.12f, "calca_combate", "blusa_combate");
                    break;
                case LootTag.Hunting:
                    Split(t, "corda", 0.3f, "colete_cacador", "camisa_xadrez");
                    break;
                case LootTag.Tools:
                case LootTag.Garage:
                    Split(t, "pano", 0.2f, "macacao", "calca_macacao");
                    break;
                case LootTag.Fishing:
                    Split(t, "corda", 0.12f, "colete_salva_vidas");
                    break;
                case LootTag.Camp:
                    Split(t, "pano", 0.2f, map.id == "deserto" ? "poncho" : map.id == "tundra" ? "casaco_inverno" : "regata");
                    break;
            }
            return t;
        }

        static Draft WithClothes(Draft t, MapLoot map, string kind)
        {
            if (Holds(t, map.clothing)) Blend(t, map.clothing, CommonClothes(map.id), 0.45f);
            if (Holds(t, map.rareClothing)) Blend(t, map.rareClothing, RareClothes(map.id), 0.6f);
            switch (kind)
            {
                case "crate_police":
                    Split(t, "taco", 0.4f, "bolsa_ladrao", "casaco_ladrao", "calca_larga");
                    break;
                case "crate_deadzone":
                case "military":
                case "bossarena":
                    Split(t, "colete_tatico", 0.35f, "colete_pesado");
                    Split(t, kind == "crate_deadzone" ? "polvora" : "metal", 0.3f, "calca_combate", "blusa_combate");
                    break;
                case "crate_district":
                    Split(t, "metal", 0.2f, "calca_combate", "blusa_combate");
                    break;
                case "crate_tools":
                case "gasstation":
                    Split(t, "pano", 0.25f, "macacao", "calca_macacao");
                    break;
                case "fishing":
                    Split(t, "corda", 0.15f, "colete_salva_vidas");
                    break;
                case "cabin":
                case "outpost":
                    Split(t, "corda", 0.25f, "colete_cacador", "camisa_xadrez");
                    break;
            }
            Armors(t, map.id, kind);
            FamilyWardrobe(t, map.id, kind);
            return t;
        }

        static Draft WithClothes(Draft t, string enemyId)
        {
            Split(t, "colete_tatico", 0.35f, "colete_pesado");
            if (enemyId == "cacador") Split(t, "jaqueta", 0.7f, "casaco_inverno", "colete_cacador");
            return t;
        }

        static bool Holds(Draft t, string[] ids) => ids.All(id => t.entries.Any(entry => entry.item != null && entry.item.id == id));

        static void Blend(Draft t, string[] donors, string[] fresh, float share)
        {
            float moved = 0f;
            foreach (LootEntry entry in t.entries)
            {
                if (entry.item == null || !donors.Contains(entry.item.id)) continue;
                moved += entry.weight * share;
                entry.weight *= 1f - share;
            }
            Share(t, moved, fresh);
        }

        static void Share(Draft t, float weight, string[] ids)
        {
            string[] present = ids.Where(id => Known(t, id)).ToArray();
            foreach (string id in present) Add(t, id, 1, 1, weight / present.Length);
        }
    }
}
