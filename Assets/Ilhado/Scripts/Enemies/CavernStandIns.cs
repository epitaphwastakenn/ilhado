using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class CavernStandIns
    {
        static readonly string[] creatures =
        {
            "armadura_oca", "mumia",
            "lanceiro_oco", "mumia",
            "arqueiro_oco", "cacador",
            "capitao_oco", "brutamonte",
            "morcego_lume", "morcegao",
            "cristalino", "gosma_gelo",
            "cogumelao", "brutamonte",
            "fungo_curandeiro", "sapo_cuspidor",
            "aranha_geodo", "aranha_gelo",
            "escavador", "bandido",
            "mineiro_cristal", "zumbi",
            "eco_nadir", "zumbi_corredor",
            "verme_lume", "zumbi_inchado",
            "capataz", "mutante_brutal"
        };

        static readonly string[] bosses =
        {
            "rei_oco", "golem_gelo",
            "dragao_geodo", "farao_lich",
            "medusa_lume", "arvore_ancia",
            "fortaleza_viva", "mecha_bandido"
        };

        public static void Fill(Dictionary<string, GameObject> prefabs)
        {
            for (int i = 0; i + 1 < creatures.Length; i += 2)
            {
                if (!prefabs.ContainsKey(creatures[i]) && prefabs.TryGetValue(creatures[i + 1], out GameObject other)) prefabs.Add(creatures[i], other);
            }
        }

        public static string BossFor(string id)
        {
            for (int i = 0; i + 1 < bosses.Length; i += 2)
            {
                if (bosses[i] == id) return bosses[i + 1];
            }
            return null;
        }
    }
}
