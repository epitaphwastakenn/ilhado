using System;

namespace Ilhado
{
    public sealed class ClothingSet
    {
        public string id;
        public string name;
        public string[] pieces;
        public ModEffect[] half;
        public ModEffect[] whole;
        public string halfNote;
        public string wholeNote;
    }

    public static class ClothingSets
    {
        public const int halfPieces = 2;

        public static readonly ClothingSet[] all =
        {
            new ClothingSet
            {
                id = "cavaleiro",
                name = "Cavaleiro de Candeia",
                pieces = new[] { "elmo_cavaleiro", "cota_cavaleiro", "peitoral_cavaleiro", "grevas_cavaleiro" },
                half = new[] { new ModEffect(StatId.ThornsPercent, 10f) },
                whole = new[] { new ModEffect(StatId.ThornsPercent, 10f), new ModEffect(StatId.MaxHealth, 20f) }
            },
            new ClothingSet
            {
                id = "arcanista",
                name = "Arcanista da Cidadela",
                pieces = new[] { "capuz_arcanista", "manto_arcanista", "cinto_arcanista", "calca_arcanista" },
                half = new[] { new ModEffect(StatId.MagicRegenPercent, 20f) },
                whole = new[] { new ModEffect(StatId.MagicDamagePercent, 12f), new ModEffect(StatId.MagicEnergyPercent, 20f) }
            },
            new ClothingSet
            {
                id = "artilheiro",
                name = "Artilheiro da Meridiano",
                pieces = new[] { "capacete_artilheiro", "camisa_artilheiro", "cartucheira_artilheiro", "calca_artilheiro" },
                half = new[] { new ModEffect(StatId.ReloadSpeedPercent, 8f) },
                whole = new[] { new ModEffect(StatId.MagazinePercent, 15f), new ModEffect(StatId.RecoilReductionPercent, 10f) }
            },
            new ClothingSet
            {
                id = "nadir",
                name = "Guardião do Nadir",
                pieces = new[] { "elmo_nadir", "manto_nadir", "couraca_nadir", "grevas_nadir" },
                half = new[] { new ModEffect(StatId.HealthRegen, 1f) },
                whole = new[] { new ModEffect(StatId.DamagePercent, 10f), new ModEffect(StatId.MagicDamagePercent, 10f), new ModEffect(StatId.MaxHealth, 40f) }
            },
            new ClothingSet
            {
                id = MafiaRules.setId,
                name = "Família Bellacorte",
                pieces = new[] { MafiaRules.hatId, MafiaRules.shirtId, MafiaRules.coatId, MafiaRules.pantsId },
                half = new ModEffect[0],
                whole = new ModEffect[0],
                halfNote = "Vende 15% mais caro em qualquer comerciante",
                wholeNote = "Matar jogador nunca tira reputação\nOs capangas acham que você é da Família\nA polícia vive no seu rastro"
            }
        };

        public static ClothingSet Find(string itemId)
        {
            for (int i = 0; i < all.Length; i++)
            {
                if (Array.IndexOf(all[i].pieces, itemId) >= 0) return all[i];
            }
            return null;
        }

        public static int Worn(ClothingSet set, ItemStack[] equipment)
        {
            int worn = 0;
            for (int slot = 0; slot <= (int)EquipSlot.Pants && slot < equipment.Length; slot++)
            {
                if (equipment[slot].isEmpty) continue;
                ItemDefinition item = equipment[slot].definition;
                if (item != null && Array.IndexOf(set.pieces, item.id) >= 0) worn++;
            }
            return worn;
        }

        public static void Accumulate(ItemStack[] equipment, float[] totals)
        {
            for (int i = 0; i < all.Length; i++)
            {
                int worn = Worn(all[i], equipment);
                if (worn >= halfPieces) Add(all[i].half, totals);
                if (worn >= all[i].pieces.Length) Add(all[i].whole, totals);
            }
        }

        static void Add(ModEffect[] effects, float[] totals)
        {
            for (int i = 0; i < effects.Length; i++) totals[(int)effects[i].stat] += effects[i].value;
        }
    }
}
