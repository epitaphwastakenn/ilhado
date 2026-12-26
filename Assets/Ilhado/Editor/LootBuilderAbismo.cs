using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static readonly GunPool siege = new GunPool { ids = new[] { "besta_pesada", "arcabuz_cristal" }, weights = new[] { 1.2f, 1f } };
        static readonly GunPool shard = new GunPool { ids = new[] { "arcabuz_cristal" }, weights = new[] { 1f } };
        static readonly GunPool steel = new GunPool { ids = new[] { "sabre_sineiro", "lamina_juramento", "foice_lume", "montante_geodo" }, weights = new[] { 1f, 1f, 0.55f, 0.55f } };
        static readonly GunPool spells = new GunPool { ids = new[] { "cajado_lume", "grimorio_queda", "cetro_vazio" }, weights = new[] { 1.1f, 0.9f, 0.8f } };

        static bool Roofed(Draft t) => t.id.StartsWith(CavernMap.id + "_", StringComparison.Ordinal);

        static void Candeia(Draft t, MapLoot map, float blades, float magic, float guns, float rounds)
        {
            if (blades > 0f) Guns(t, blades, steel, map);
            if (magic > 0f) Guns(t, magic, spells, map);
            if (guns > 0f) Guns(t, guns, siege, map);
            if (rounds > 0f) Ammo(t, rounds, 0.25f, 0.5f, siege);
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
                    Candeia(t, map, 2.4f, 0.8f, 5f, 11f);
                    break;
                case LootTag.Church:
                    Candeia(t, map, 1.4f, 1f, 1.4f, 5f);
                    break;
                case LootTag.Office:
                    Add(t, "mochila_paraquedas", 1, 1, 1f);
                    Candeia(t, map, 0f, 0.7f, 0f, 1.5f);
                    break;
                case LootTag.Deadzone:
                    Add(t, "mochila_paraquedas", 1, 1, 1f);
                    Candeia(t, map, 1f, 1.1f, 1.5f, 6f);
                    break;
                case LootTag.Police:
                    Add(t, "espada_curta", 1, 1, 4f);
                    Candeia(t, map, 0f, 0f, 1.6f, 5f);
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
                    Candeia(t, map, 0f, 0f, 0.7f, 4f);
                    Add(t, "mochila_paraquedas", 1, 1, 2f);
                    break;
                case LootTag.Market:
                    Candeia(t, map, 0f, 0f, 0.4f, 3f);
                    Add(t, "mochila_paraquedas", 1, 1, 1.6f);
                    break;
                case LootTag.Garage:
                case LootTag.Outdoor:
                case LootTag.Clothing:
                    Add(t, "mochila_paraquedas", 1, 1, 2.2f);
                    break;
                case LootTag.General:
                    Candeia(t, map, 0.35f, 0.25f, 0.6f, 4f);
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
                    Candeia(t, map, 3f, 1.8f, 4.5f, 8f);
                    break;
                case "crate_nobre":
                    Candeia(t, map, 8f, 7f, 5f, 6f);
                    break;
                case "crate_mina":
                    Guns(t, 3f, shard, map);
                    Ammo(t, 9f, 0.35f, 0.8f, shard);
                    Add(t, "pe_de_cabra", 1, 1, 5f);
                    Add(t, "capacete_obra", 1, 1, 3f);
                    Add(t, "galao_gasolina", 1, 1, 3f);
                    break;
                case "crate_vila":
                    Candeia(t, map, 0f, 0f, 2.4f, 7f);
                    Add(t, "mochila_paraquedas", 1, 1, 2f);
                    break;
                case "military":
                    Candeia(t, map, 0f, 0f, 1.2f, 3f);
                    Add(t, "mochila_paraquedas", 1, 1, 4f);
                    break;
                case "bossarena":
                    Candeia(t, map, 4f, 3.4f, 2.4f, 5f);
                    break;
                case "crate_deadzone":
                    Candeia(t, map, 2.2f, 2.4f, 3f, 6f);
                    break;
                case "crate_core":
                    Candeia(t, map, 5f, 6f, 2f, 5f);
                    break;
                case "crate_secreto_azul":
                    Candeia(t, map, 5f, 5f, 3f, 4f);
                    break;
                case "crate_secreto_amarelo":
                    Candeia(t, map, 7f, 8f, 0f, 3f);
                    break;
                case "crate_secreto_vermelho":
                    Candeia(t, map, 9f, 10f, 0f, 0f);
                    break;
                case "landmark":
                case "outpost":
                case "survivor":
                case "camp":
                case "cabin":
                    Candeia(t, map, kind == "landmark" ? 1.6f : 0f, kind == "landmark" ? 1f : 0f, 2f, 5f);
                    Add(t, "mochila_paraquedas", 1, 1, 4f);
                    break;
            }
        }

        static void CavernPrize(Draft t, MapLoot map)
        {
            Candeia(t, map, 4f, 3f, 5f, 8f);
            Add(t, "mochila_paraquedas", 1, 1, 3f);
        }
    }
}
