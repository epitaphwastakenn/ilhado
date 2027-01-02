using System.Collections.Generic;

namespace Ilhado
{
    public static class PieceLoot
    {
        const float wanted = 1.5f;
        const float richest = 2.5f;
        const int mostArmories = 3;
        const int mostMilitary = 12;
        static readonly string[] prized = { "crate_familia", "crate_armory", "military", "crate_police", "crate_pharmacy" };

        static readonly HashSet<string> sea = new HashSet<string> { "naufragio", "aviao_afundado", "ossada", "ilhota_farol", "plataforma", "posto_flutuante", "templo_raso", "baleeiro_gelo" };

        static bool Limited(IReadOnlyList<PoiSite> sites, int poi) => poi >= 0 && poi < sites.Count && sites[poi].piece.Length > 0 && !sea.Contains(sites[poi].piece) && sites[poi].rule.wish.loot > 0;

        public static void Fill(List<PoiLootRoom> rooms, IReadOnlyList<PoiSite> sites)
        {
            var total = new Dictionary<int, int>();
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].outdoor || !Limited(sites, rooms[i].poiIndex)) continue;
                total.TryGetValue(rooms[i].poiIndex, out int sum);
                total[rooms[i].poiIndex] = sum + rooms[i].spots;
            }
            for (int i = 0; i < rooms.Count; i++)
            {
                PoiLootRoom room = rooms[i];
                if (room.outdoor || !total.TryGetValue(room.poiIndex, out int sum) || sum <= 0) continue;
                float share = sites[room.poiIndex].rule.wish.loot * wanted / sum;
                if (share <= 1f) continue;
                room.spots = UnityEngine.Mathf.CeilToInt(room.spots * UnityEngine.Mathf.Min(share, richest));
                rooms[i] = room;
            }
        }

        static int Prize(PoiCrateSpot crate)
        {
            for (int i = 0; i < prized.Length; i++) if (crate.table != null && crate.table.StartsWith(prized[i])) return i;
            return prized.Length;
        }

        public static void Trim(List<PoiCrateSpot> crates, IReadOnlyList<PoiSite> sites, int seed)
        {
            var order = new List<int>();
            for (int i = 0; i < crates.Count; i++) if (Limited(sites, crates[i].poiIndex) && !DenLoot.Treasure(crates[i].table)) order.Add(i);
            order.Sort((a, b) =>
            {
                int value = Prize(crates[a]).CompareTo(Prize(crates[b]));
                if (value != 0) return value;
                value = WorldNoise.Combine(seed, PoiLoot.Hash(crates[a].position)).CompareTo(WorldNoise.Combine(seed, PoiLoot.Hash(crates[b].position)));
                return value != 0 ? value : a.CompareTo(b);
            });
            var kept = new Dictionary<int, int>();
            var drop = new HashSet<int>();
            for (int i = 0; i < order.Count; i++)
            {
                int poi = crates[order[i]].poiIndex;
                kept.TryGetValue(poi, out int count);
                if (count >= sites[poi].rule.wish.crates) drop.Add(order[i]);
                else kept[poi] = count + 1;
            }
            int write = 0;
            for (int i = 0; i < crates.Count; i++) if (!drop.Contains(i)) crates[write++] = crates[i];
            crates.RemoveRange(write, crates.Count - write);
            Soften(crates, sites, seed, "crate_armory", mostArmories);
            Soften(crates, sites, seed, "military", mostMilitary);
        }

        static void Soften(List<PoiCrateSpot> crates, IReadOnlyList<PoiSite> sites, int seed, string table, int most)
        {
            var order = new List<int>();
            for (int i = 0; i < crates.Count; i++)
            {
                if (!Limited(sites, crates[i].poiIndex)) continue;
                PoiKind kind = sites[crates[i].poiIndex].info.kind;
                bool plain = string.IsNullOrEmpty(crates[i].table) && (crates[i].military || kind == PoiKind.Military || kind == PoiKind.Airfield);
                if (crates[i].table == table || plain && table == "military") order.Add(i);
            }
            order.Sort((a, b) =>
            {
                int value = WorldNoise.Combine(seed, PoiLoot.Hash(crates[a].position)).CompareTo(WorldNoise.Combine(seed, PoiLoot.Hash(crates[b].position)));
                return value != 0 ? value : a.CompareTo(b);
            });
            for (int i = most; i < order.Count; i++)
            {
                PoiCrateSpot crate = crates[order[i]];
                crate.table = "crate_armory" + PieceLocals.civilMark;
                crates[order[i]] = crate;
            }
        }

        public static void Trim(List<LootSpot> spots, IReadOnlyList<PoiSite> sites, int seed, bool keepGold)
        {
            var order = new List<int>();
            for (int i = 0; i < spots.Count; i++) if (Limited(sites, spots[i].poiIndex) && !(keepGold && spots[i].tag == LootTag.Gold)) order.Add(i);
            order.Sort((a, b) =>
            {
                int value = WorldNoise.Combine(seed, PoiLoot.Hash(spots[a].position)).CompareTo(WorldNoise.Combine(seed, PoiLoot.Hash(spots[b].position)));
                return value != 0 ? value : a.CompareTo(b);
            });
            var kept = new Dictionary<int, int>();
            var drop = new HashSet<int>();
            for (int i = 0; i < order.Count; i++)
            {
                int poi = spots[order[i]].poiIndex;
                kept.TryGetValue(poi, out int count);
                if (count >= sites[poi].rule.wish.loot) drop.Add(order[i]);
                else kept[poi] = count + 1;
            }
            int write = 0;
            for (int i = 0; i < spots.Count; i++) if (!drop.Contains(i)) spots[write++] = spots[i];
            spots.RemoveRange(write, spots.Count - write);
        }
    }
}
