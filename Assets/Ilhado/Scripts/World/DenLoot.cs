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
        const string coin = "coin";
        static readonly Vector2Int heap = new Vector2Int(8, 16);
        static readonly Vector2Int chestCoins = new Vector2Int(22, 34);
        static readonly Vector2Int hoardCoins = new Vector2Int(70, 110);
        static readonly Dictionary<string, LootTable> made = new Dictionary<string, LootTable>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => made.Clear();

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
            if (table != null) made[id] = table;
            return table;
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
