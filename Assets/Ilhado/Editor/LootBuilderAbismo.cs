using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static readonly GunPool siege = new GunPool { ids = new[] { "besta_pesada", "arcabuz_cristal" }, weights = new[] { 1.2f, 1f } };
        static readonly GunPool shard = new GunPool { ids = new[] { "arcabuz_cristal" }, weights = new[] { 1f } };
        static readonly string[] guardedKinds = { "castle", "crate_castelo", "crate_nobre", "church", "military", "bossarena", "crate_armory", "crate_police", "crate_deadzone", "crate_core", "crate_district", "crate_secreto_azul", "crate_secreto_amarelo", "crate_secreto_vermelho" };
        const int plainCoinMin = 8;
        const int plainCoinMax = 24;

        static bool Roofed(Draft t) => t.id.StartsWith(CavernMap.id + "_", StringComparison.Ordinal);

        static void Candeia(Draft t, MapLoot map, float guns, float rounds)
        {
            if (guns > 0f) Guns(t, guns, siege, map);
            if (rounds > 0f) Ammo(t, rounds, 0.25f, 0.5f, siege);
        }

        static void Plain(Draft t)
        {
            t.entries.RemoveAll(entry => entry.item.rarity >= Rarity.Epic);
            foreach (LootEntry entry in t.entries)
            {
                if (entry.item.id != "coin") continue;
                entry.min = plainCoinMin;
                entry.max = plainCoinMax;
            }
        }

        static void CavernFloor(Draft t, MapLoot map, LootTag tag)
        {
            switch (tag)
            {
                case LootTag.Armory:
                    t.entries.RemoveAll(entry => entry.item.id == "colete_policia");
                    foreach (LootEntry entry in t.entries) entry.weight *= 0.4f;
                    Add(t, "espada_curta", 1, 1, 9f);
                    Add(t, "espada_longa", 1, 1, 8f);
                    Add(t, "alabarda", 1, 1, 6f);
                    Add(t, "montante", 1, 1, 4f);
                    Add(t, "martelo_guerra", 1, 1, 4f);
                    Add(t, "besta", 1, 1, 7f);
                    Add(t, "virote", 5, 12, 12f);
                    Add(t, "metal", 2, 6, 6f);
                    Add(t, "mochila_paraquedas", 1, 1, 3f);
                    Candeia(t, map, 5f, 11f);
                    break;
                case LootTag.Church:
                    Candeia(t, map, 1.4f, 5f);
                    break;
                case LootTag.Office:
                    Add(t, "mochila_paraquedas", 1, 1, 1f);
                    Candeia(t, map, 0f, 1.5f);
                    break;
                case LootTag.Deadzone:
                    Add(t, "mochila_paraquedas", 1, 1, 1f);
                    Candeia(t, map, 1.5f, 6f);
                    break;
                case LootTag.Police:
                    Add(t, "espada_curta", 1, 1, 4f);
                    Candeia(t, map, 1.6f, 5f);
                    break;
                case LootTag.Military:
                    Add(t, "mochila_paraquedas", 1, 1, 2f);
                    break;
                case LootTag.Tools:
                case LootTag.Camp:
                    Guns(t, 0.7f, shard, map);
                    Ammo(t, 4f, 0.2f, 0.45f, shard);
                    Add(t, "mochila_paraquedas", 1, 1, 3f);
                    break;
                case LootTag.Hunting:
                    Candeia(t, map, 0.7f, 4f);
                    Add(t, "mochila_paraquedas", 1, 1, 2f);
                    break;
                case LootTag.Market:
                    Candeia(t, map, 0.4f, 3f);
                    Add(t, "mochila_paraquedas", 1, 1, 1.6f);
                    break;
                case LootTag.Garage:
                case LootTag.Outdoor:
                case LootTag.Clothing:
                    Add(t, "mochila_paraquedas", 1, 1, 2.2f);
                    break;
                case LootTag.General:
                    Candeia(t, map, 0.6f, 4f);
                    Add(t, "mochila_paraquedas", 1, 1, 2.4f);
                    break;
            }
        }

        static void CavernCrate(Draft t, MapLoot map, string kind)
        {
            switch (kind)
            {
                case "castle":
                case "crate_castelo":
                    Candeia(t, map, 4.5f, 8f);
                    break;
                case "crate_nobre":
                    Candeia(t, map, 7f, 8f);
                    break;
                case "crate_mina":
                    Guns(t, 1f, shard, map);
                    Ammo(t, 7f, 0.25f, 0.5f, shard);
                    Add(t, "pe_de_cabra", 1, 1, 5f);
                    Add(t, "capacete_obra", 1, 1, 3f);
                    Add(t, "galao_gasolina", 1, 1, 3f);
                    break;
                case "crate_vila":
                    Candeia(t, map, 0.8f, 5f);
                    break;
                case "military":
                    Candeia(t, map, 1.2f, 3f);
                    Add(t, "mochila_paraquedas", 1, 1, 4f);
                    break;
                case "bossarena":
                    Candeia(t, map, 2.4f, 5f);
                    break;
                case "crate_deadzone":
                    Candeia(t, map, 3f, 6f);
                    break;
                case "crate_core":
                    Candeia(t, map, 2f, 5f);
                    break;
                case "crate_secreto_azul":
                    Candeia(t, map, 3f, 4f);
                    break;
                case "landmark":
                    foreach (LootEntry entry in t.entries) if (entry.item.weapon != null && entry.item.rarity >= Rarity.Rare) entry.weight *= 0.4f;
                    Candeia(t, map, 0.8f, 5f);
                    break;
                case "outpost":
                case "survivor":
                case "camp":
                case "cabin":
                    Candeia(t, map, 0.8f, 5f);
                    break;
            }
            if (Array.IndexOf(guardedKinds, kind) < 0) Plain(t);
            CastClothes(t, kind);
            Overcharge(t, kind);
        }

        static void CavernPrize(Draft t, MapLoot map)
        {
            Candeia(t, map, 5f, 8f);
            Add(t, "mochila_paraquedas", 1, 1, 3f);
        }
    }
}
