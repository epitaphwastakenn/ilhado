using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static IEnumerable<Draft> ChampionPrizes(Context context)
        {
            MapLoot[] maps = Maps().ToArray();
            foreach (MapLoot map in maps)
            {
                Biome biome = map.id == "tundra" ? Biome.Tundra : map.id == "deserto" ? Biome.Desert : map.id == CavernMap.id ? Biome.Cavern : Biome.Island;
                foreach (string enemyId in AltarSystem.GuardiansOf(biome)) yield return WithClothes(Champion(enemyId, map, context), enemyId);
            }
        }

        static Draft Champion(string enemyId, MapLoot map, Context context)
        {
            var t = new Draft { id = "champion_" + enemyId, rolls = new Vector2Int(2, 3), context = context };
            switch (enemyId)
            {
                case "pirata":
                    Trophies(t, 1.3f, 1.8f, 9f);
                    Add(t, "revolver", 1, 1, 6f);
                    Add(t, "escopeta_dupla", 1, 1, 7f);
                    Add(t, "smg", 1, 1, 6f);
                    Ammo(t, 30f, 0.4f, 0.8f, civilian, military);
                    Add(t, "granada", 1, 2, 10f);
                    Add(t, "coin", 60, 140, 14f);
                    Add(t, "polvora", 5, 12, 8f);
                    Add(t, "kit_medico", 1, 2, 9f);
                    break;
                case "cacador":
                    Trophies(t, 1.8f, 1.1f, 6f);
                    Add(t, "rifle_caca", 1, 1, 8f);
                    Add(t, "carabina_sks", 1, 1, 6f);
                    Add(t, "besta", 1, 1, 6f);
                    Ammo(t, 32f, 0.4f, 0.8f, hunter, military);
                    Add(t, "carne_assada", 3, 5, 9f);
                    Add(t, "mochila_viagem", 1, 1, 5f);
                    Add(t, "jaqueta", 1, 1, 6f);
                    Add(t, "kit_medico", 1, 2, 9f);
                    break;
                case "bandido":
                case "escavador":
                    Trophies(t, 1.3f, 1.8f, 9f);
                    Add(t, "rifle_alavanca", 1, 1, 7f);
                    Add(t, "escopeta_pump", 1, 1, 7f);
                    Add(t, "pistola_45", 1, 1, 5f);
                    Ammo(t, 30f, 0.4f, 0.8f, civilian, military);
                    if (enemyId == "escavador") Add(t, "c4", 1, 1, 6f);
                    else Add(t, "molotov", 1, 3, 9f);
                    Add(t, "coin", 60, 140, 14f);
                    Add(t, "polvora", 5, 12, 8f);
                    Add(t, "kit_medico", 1, 2, 9f);
                    break;
                case "brutamonte":
                case "yeti_jovem":
                case "mumia":
                case "cogumelao":
                case "armadura_oca":
                    Trophies(t, 1.4f, 2f, 7f);
                    Add(t, "colete_tatico", 1, 1, 12f);
                    Add(t, "capacete", 1, 1, 12f);
                    Add(t, "mochila_militar", 1, 1, 8f);
                    Ammo(t, 24f, 0.4f, 0.85f, military);
                    Add(t, "c4", 1, 1, 5f);
                    Add(t, "granada", 1, 2, 8f);
                    Add(t, "metal", 10, 20, 10f);
                    if (enemyId == "mumia") Add(t, "coin", 90, 200, 14f);
                    else Add(t, "kit_medico", 1, 2, 10f);
                    break;
                case "gosma":
                case "gosma_gelo":
                case "sapo_cuspidor":
                    Trophies(t, 0.5f, 0.7f, 3f);
                    Add(t, "mod_bala_gosma", 1, 1, 7f);
                    if (enemyId == "sapo_cuspidor") Add(t, "mod_pulo_duplo", 1, 1, 3f);
                    Beast(t, map, 26f);
                    Add(t, "polvora", 6, 14, 14f);
                    Ammo(t, 20f, 0.35f, 0.7f, police, military);
                    Add(t, "coin", 40, 90, 16f);
                    break;
                case "caranguejo_escudeiro":
                case "escorpiao":
                case "formiga_leao":
                case "cristalino":
                    Trophies(t, 0.5f, 0.7f, 3f);
                    Add(t, "mod_espinhos", 1, 1, 6f);
                    Add(t, "mod_perfurante", 1, 1, 4f);
                    Add(t, "metal", 10, 22, 22f);
                    Beast(t, map, 18f);
                    Ammo(t, 20f, 0.35f, 0.7f, police, military);
                    Add(t, "colete_tatico", 1, 1, 6f);
                    Add(t, "coin", 40, 90, 14f);
                    break;
                case "assombracao":
                case "jarro_maldito":
                    Trophies(t, 0.7f, 0.9f, 3f);
                    Group(t, 5f, epicMods, 1, 1);
                    Group(t, 12f, rareMods, 1, 1);
                    Add(t, "coin", 70, 160, 26f);
                    Ammo(t, 20f, 0.35f, 0.7f, police, military);
                    Add(t, "kit_medico", 1, 2, 10f);
                    break;
                default:
                    Trophies(t, 0.5f, 0.7f, 3f);
                    Beast(t, map, 34f);
                    Add(t, enemyId == "pulga" ? "mod_botas_mola" : enemyId == "morcegao" || enemyId == "morcego_lume" ? "mod_vampiro" : "mod_pes_ligeiros", 1, 1, 7f);
                    Add(t, "pano", 5, 12, 10f);
                    Ammo(t, 20f, 0.35f, 0.7f, police, military);
                    Add(t, "coin", 40, 90, 14f);
                    break;
            }
            Group(t, 7f, uncommonMods, 1, 1);
            Group(t, 4f, rareMods, 1, 1);
            Group(t, 1.2f, epicMods, 1, 1);
            if (map.id == CavernMap.id) CavernPrize(t, map);
            return t;
        }

        static void Trophies(Draft t, float sniper, float heavy, float rifles)
        {
            Add(t, "sniper_50", 1, 1, sniper);
            Add(t, "metralhadora", 1, 1, heavy);
            Add(t, "awp", 1, 1, sniper * 0.9f);
            Add(t, "fuzil_dmr", 1, 1, rifles * 0.25f);
            Add(t, "fuzil_ak", 1, 1, rifles * 0.4f);
            Add(t, "fuzil_m4", 1, 1, rifles * 0.35f);
        }

        static void Beast(Draft t, MapLoot map, float share)
        {
            Add(t, "carne_crua", 3, 6, share * 0.4f);
            Add(t, "corda", 3, 6, share * 0.2f);
            Add(t, "kit_medico", 1, 2, share * 0.25f);
            Group(t, share * 0.15f, map.rareClothing, 1, 1);
        }
    }
}
