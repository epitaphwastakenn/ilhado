using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class DenLoot
    {
        public const string chest = "crate_tesouro";
        public const string hoard = "crate_tesouro_final";
        public const string vaultGold = "crate_cofre_ouro";
        public const string vaultArms = "crate_cofre_armas";
        public const float vaultRefillMinutes = 180f;
        static readonly string[] collection = { "montante_geodo", "foice_lume" };
        const string coin = "coin";
        static readonly Vector2Int heap = new Vector2Int(8, 16);
        static readonly Vector2Int chestCoins = new Vector2Int(22, 34);
        static readonly Vector2Int hoardCoins = new Vector2Int(70, 110);
        static readonly Dictionary<string, LootTable> made = new Dictionary<string, LootTable>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => made.Clear();

        static readonly string goldTail = GroundLoot.TableId(string.Empty, LootTag.Gold);

        public static bool IsGold(string id) => id != null && id.EndsWith(goldTail);

        public static bool IsVault(string table) => table == vaultGold || table == vaultArms;

        public static bool Treasure(string table) => table != null && (table == chest || table == hoard || IsVault(table));

        public static LootTable Table(GameDatabase data, string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (made.TryGetValue(id, out LootTable known) && known != null) return known;
            int cut = id.IndexOf('_');
            string map = cut > 0 ? id.Substring(0, cut) : id;
            LootTable table = null;
            if (id == GroundLoot.TableId(map, LootTag.Gold)) table = Fill(data, id, null, Vector2Int.zero, heap);
            else if (id == map + "_" + chest) table = Fill(data, id, PieceLocals.Civil(data, map + "_crate_police" + PieceLocals.civilMark), new Vector2Int(2, 3), chestCoins);
            else if (id == map + "_" + hoard) table = Fill(data, id, PieceLocals.Civil(data, map + "_crate_armory" + PieceLocals.civilMark), new Vector2Int(4, 5), hoardCoins);
            else if (id == map + "_" + vaultGold)
            {
                table = Fill(data, id, PieceLocals.Civil(data, map + "_crate_armory" + PieceLocals.civilMark), new Vector2Int(2, 3), new Vector2Int(450, 650));
                Sure(data, table, ("peixe_ouro", 1, 1));
            }
            else if (id == map + "_" + vaultArms)
            {
                table = Fill(data, id, null, Vector2Int.zero, new Vector2Int(180, 260));
                int seed = Game.terrain != null ? Game.terrain.seed : 0;
                Sure(data, table, (collection[(seed & 0x7fffffff) % collection.Length], 1, 1), (MafiaRules.drumId, 1, 1), ("municao_45", 90, 120), ("c4", 2, 2), ("kit_medico", 2, 2));
            }
            if (table != null) made[id] = table;
            return table;
        }

        static void Sure(GameDatabase data, LootTable table, params (string id, int min, int max)[] gifts)
        {
            if (table == null || data.items == null) return;
            var all = new List<LootEntry>();
            for (int i = 0; i < gifts.Length; i++)
            {
                ItemDefinition item = data.items.Find(gifts[i].id);
                if (item != null) all.Add(new LootEntry { item = item, min = gifts[i].min, max = gifts[i].max, weight = 1f });
            }
            if (table.sure != null) all.AddRange(table.sure);
            table.sure = all.ToArray();
        }

        static LootTable Fill(GameDatabase data, string id, LootTable from, Vector2Int rolls, Vector2Int coins)
        {
            ItemDefinition gold = data.items != null ? data.items.Find(coin) : null;
            if (gold == null) return null;
            var table = ScriptableObject.CreateInstance<LootTable>();
            table.id = id;
            table.name = id;
            table.rolls = from != null ? rolls : Vector2Int.one;
            table.entries = from != null ? System.Array.FindAll(from.entries, entry => entry.item != gold) : new[] { new LootEntry { item = gold, min = coins.x, max = coins.y, weight = 1f } };
            if (from != null) table.sure = new[] { new LootEntry { item = gold, min = coins.x, max = coins.y, weight = 1f } };
            return table;
        }
    }
}
