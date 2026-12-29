using UnityEngine;

namespace Ilhado
{
    public static class PieceLocals
    {
        const int fewest = 2;
        const int most = 10;

        public static string Enemy(MapDefinition map, string kind, int order)
        {
            if (map == null) return kind;
            switch (kind)
            {
                case "guarda": return One(map.militaryEnemies, order, kind);
                case "bicho": return One(map.campEnemies, order, kind);
                case "convidado": return One(map.campGuests, order, kind);
                default: return kind;
            }
        }

        static string One(string[] pool, int order, string fallback) => pool == null || pool.Length == 0 ? fallback : pool[order % pool.Length];

        public static string Table(MapDefinition map, string kind)
        {
            string table = PoiAbismo.TableOf(kind);
            if (map == null || map.biome == Biome.Cavern) return table;
            switch (table)
            {
                case "crate_nobre": return "crate_armory";
                case "crate_castelo": return "crate_police";
                case "crate_mina": return "crate_tools";
                case "crate_vila": return "crate_market";
                default: return table;
            }
        }

        public static int Officers(AbismoSet set) => Mathf.Clamp(set.beats.Length / 2, fewest, most);

        public static void Bring(PoiBuild b, PoiGenerator owner, AbismoSet set)
        {
            for (int i = 0; i < set.pumps.Length; i++)
            {
                AbismoSet.Spot pump = set.pumps[i];
                owner.AddFuelPump(b.root, b.World(pump.position), b.rotation * Quaternion.Euler(0f, pump.yaw, 0f), pump.size);
            }
            for (int i = 0; i < set.strips.Length; i++)
            {
                AbismoSet.Spot strip = set.strips[i];
                Vector3 reach = Quaternion.Euler(0f, strip.yaw, 0f) * Vector3.forward * (strip.size.x * 0.5f);
                AirStrip.Add(b.World(strip.position - reach), b.World(strip.position + reach), strip.size.z);
            }
        }
    }
}
