using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PieceLocals
    {
        const int fewest = 2;
        const int most = 10;
        public const string civilMark = "_civil";

        static readonly Dictionary<string, LootTable> civil = new Dictionary<string, LootTable>();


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
            if (kind == "policia" || kind == "arsenal") return table + civilMark;
            switch (table)
            {
                case "crate_nobre": return "crate_armory";
                case "crate_castelo": return "crate_police";
                case "crate_mina": return "crate_tools";
                case "crate_vila": return "crate_market";
                default: return table;
            }
        }

        public static bool Sow(PoiBuild b, AbismoSet.Spot field)
        {
            if (!field.kind.StartsWith("lavoura")) return false;
            PoiFarm.Field(b, field.position, field.yaw, field.size.x, field.size.z, Crop(field.kind), field.position.y);
            return true;
        }

        static CropKind Crop(string kind)
        {
            switch (kind.Substring(kind.IndexOf('_') + 1))
            {
                case "trigo": return CropKind.Wheat;
                case "repolho": return CropKind.Cabbage;
                case "abobora": return CropKind.Pumpkin;
                case "cana": return CropKind.Cane;
                case "cafe": return CropKind.Coffee;
                default: return CropKind.Corn;
            }
        }

        static bool Heavy(ItemDefinition item) => item != null && (item.rarity >= Rarity.Legendary || item.id == "c4");

        public static bool Barred(LootSpot spot, List<ItemStack> rolled)
        {
            if (spot.tag != LootTag.Police && spot.tag != LootTag.Armory || Game.pois == null || spot.poiIndex < 0 || spot.poiIndex >= Game.pois.siteList.Count || Game.pois.siteList[spot.poiIndex].piece.Length == 0) return false;
            for (int i = 0; i < rolled.Count; i++) if (Heavy(rolled[i].definition)) return true;
            return false;
        }

        public static LootTable Civil(GameDatabase data, string id)
        {
            if (id == null || !id.EndsWith(civilMark)) return null;
            if (civil.TryGetValue(id, out LootTable made) && made != null) return made;
            LootTable full = data.FindLoot(id.Substring(0, id.Length - civilMark.Length));
            if (full == null) return null;
            made = ScriptableObject.CreateInstance<LootTable>();
            made.id = id;
            made.name = id;
            made.rolls = full.rolls;
            made.entries = System.Array.FindAll(full.entries, entry => !Heavy(entry.item));
            civil[id] = made;
            return made;
        }

        public static int Officers(AbismoSet set) => Mathf.Clamp(set.beats.Length / 2, fewest, most);

        public static void Bring(PoiBuild b, PoiGenerator owner, AbismoSet set, GameObject piece)
        {
            for (int i = 0; i < set.pumps.Length; i++)
            {
                AbismoSet.Spot pump = set.pumps[i];
                owner.AddFuelPump(b.root, b.World(pump.position), b.rotation * Quaternion.Euler(0f, pump.yaw, 0f), pump.size);
            }
            CinemaShow.Raise(b, set, piece);
            for (int i = 0; i < set.strips.Length; i++)
            {
                AbismoSet.Spot strip = set.strips[i];
                if (PieceHooks.Add(strip, b.World(strip.position), (b.rotation * Quaternion.Euler(0f, strip.yaw, 0f)).eulerAngles.y, b.poiIndex)) continue;
                if (strip.kind == AbismoSet.lens || strip.kind == AbismoSet.screen) continue;
                if (strip.kind == AbismoSet.beam)
                {
                    if (owner.beaconPrefab != null) LighthouseBeam.Raise(b.Place(owner.beaconPrefab, strip.position, strip.yaw), piece, strip.size.x, strip.size.y);
                    continue;
                }
                Vector3 reach = Quaternion.Euler(0f, strip.yaw, 0f) * Vector3.forward * (strip.size.x * 0.5f);
                AirStrip.Add(b.World(strip.position - reach), b.World(strip.position + reach), strip.size.z);
            }
        }
    }
}
