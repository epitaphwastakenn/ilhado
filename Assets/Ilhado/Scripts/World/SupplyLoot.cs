using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SupplyLoot
    {
        public const string crystal = "cristal_sobrecarga";
        public const int width = 9;
        public const int height = 7;
        const float secondGun = 0.35f;
        const float secondWear = 0.4f;
        const float prize = 0.1f;

        sealed class Pool
        {
            public readonly string[] ids;
            public readonly float[] weights;

            public Pool(params (string id, float weight)[] entries)
            {
                ids = new string[entries.Length];
                weights = new float[entries.Length];
                for (int i = 0; i < entries.Length; i++) (ids[i], weights[i]) = entries[i];
            }
        }

        static readonly Pool[] guns =
        {
            new Pool(("escopeta_pump", 17f), ("smg", 18f), ("rifle_patrulha", 18f), ("smg_militar", 11f), ("fuzil_ak", 11f), ("fuzil_m4", 11f), ("metralhadora", 4f), ("awp", 2.5f), ("minigun", 1f), ("bazuca_quadrupla", 0.8f)),
            new Pool(("rifle_caca", 22f), ("rifle_patrulha", 20f), ("smg", 10f), ("fuzil_dmr", 14f), ("fuzil_m4", 11f), ("smg_militar", 7f), ("awp", 3.5f), ("railgun", 1.2f)),
            new Pool(("escopeta_pump", 21f), ("rifle_patrulha", 15f), ("rifle_caca", 13f), ("metralhadora", 13f), ("fuzil_ak", 13f), ("smg_militar", 6f), ("sniper_50", 3f), ("lanca_chamas", 1.8f), ("minigun", 1f)),
            new Pool(("besta_pesada", 22f), ("arcabuz_cristal", 22f), ("montante", 9f), ("martelo_guerra", 9f), ("cajado_lume", 7f), ("cetro_vazio", 5f), ("grimorio_queda", 5f), ("sabre_sineiro", 5f), ("lamina_juramento", 5f), ("foice_lume", 1.5f), ("montante_geodo", 1.5f))
        };

        static readonly Pool[] wear =
        {
            new Pool(("colete_tatico", 14f), ("capacete", 14f), ("colete_policia", 12f), ("mochila_assalto", 12f), ("calca_combate", 9f), ("capacete_tatico", 7f), ("colete_pesado", 5f), ("mochila_viagem", 6f), ("mochila_paraquedas", 5f), ("camisa_artilheiro", 6f), ("calca_artilheiro", 6f), ("capacete_artilheiro", 3f), ("cartucheira_artilheiro", 3f)),
            new Pool(("colete_tatico", 16f), ("capacete", 12f), ("blusa_combate", 12f), ("calca_combate", 12f), ("mochila_militar", 12f), ("capacete_tatico", 9f), ("colete_pesado", 8f), ("mochila_viagem", 6f), ("camisa_artilheiro", 5f), ("calca_artilheiro", 5f), ("capacete_artilheiro", 2.5f), ("cartucheira_artilheiro", 2.5f)),
            new Pool(("colete_tatico", 13f), ("capacete", 13f), ("oculos_taticos", 10f), ("mochila_assalto", 11f), ("calca_combate", 9f), ("saco_ladrao", 6f), ("colete_pesado", 6f), ("camisa_artilheiro", 10f), ("calca_artilheiro", 10f), ("capacete_artilheiro", 5f), ("cartucheira_artilheiro", 5f)),
            new Pool(("elmo_cavaleiro", 13f), ("cota_cavaleiro", 13f), ("grevas_cavaleiro", 13f), ("peitoral_cavaleiro", 6f), ("calca_arcanista", 11f), ("manto_arcanista", 8f), ("capuz_arcanista", 5f), ("cinto_arcanista", 5f), ("mochila_paraquedas", 9f), ("mascara_gas", 9f))
        };

        static readonly Pool[] fittings =
        {
            new Pool(("mira_holografica", 16f), ("mira_2x", 15f), ("freio_de_boca", 14f), ("compensador", 14f), ("bipe", 12f), ("mira_laser", 14f), ("luneta", 6f), ("supressor", 6f), ("lanca_granadas", 1.5f)),
            new Pool(("mira_holografica", 16f), ("mira_2x", 15f), ("freio_de_boca", 14f), ("compensador", 14f), ("bipe", 12f), ("mira_laser", 14f), ("luneta", 6f), ("supressor", 6f), ("lanca_granadas", 1.5f), (crystal, 6f))
        };

        static readonly Pool[] relics =
        {
            new Pool(("reliquia_arvore_ancia", 1f), ("reliquia_caranguejo_colossal", 1f), ("reliquia_rei_gosma", 1f), ("reliquia_galeao_maldito", 1f)),
            new Pool(("reliquia_yeti_tita", 1f), ("reliquia_lobo_alfa", 1f), ("reliquia_golem_gelo", 1f), ("reliquia_cervo_boreal", 1f)),
            new Pool(("reliquia_escorpiao_imperador", 1f), ("reliquia_verme_areia", 1f), ("reliquia_mecha_bandido", 1f), ("reliquia_farao_lich", 1f)),
            new Pool(("reliquia_medusa_lume", 1f), ("reliquia_rei_oco", 1f), ("reliquia_dragao_geodo", 1f))
        };

        static readonly Pool[] prizes =
        {
            new Pool(("relic", 25f), ("radio_aereo", 40f), ("toupeira", 15f), ("lamina_azul", 7f), ("lamina_verde", 7f), ("lamina_vermelha", 7f)),
            new Pool(("relic", 25f), (crystal, 25f), ("cajado_lume", 16f), ("grimorio_queda", 12f), ("cetro_vazio", 12f), ("toupeira", 10f))
        };

        static readonly Pool heals = new Pool(("kit_medico", 7f), ("analgesico", 3f));
        static readonly Pool blasts = new Pool(("granada", 62f), ("molotov", 26f), ("c4", 12f));
        static readonly Pool mods = new Pool(("mod_ricochete", 7f), ("mod_perfurante", 7f), ("mod_chumbo_grosso", 7f), ("mod_recuo_foguete", 7f), ("mod_bala_gosma", 7f), ("mod_bala_fogo", 7f), ("mod_pente_sortudo", 7f), ("mod_vampiro", 7f), ("mod_sorte", 7f), ("mod_espinhos", 7f), ("mod_coracao", 7f), ("mod_balas_magneticas", 3f), ("mod_bala_explosiva", 3f), ("mod_bala_eletrica", 3f), ("mod_bumerangue", 3f), ("mod_tiro_duplo", 3f), ("mod_pulo_duplo", 3f));

        public static int originCount => guns.Length;

        public static string OriginName(int origin)
        {
            switch (origin)
            {
                case 0: return "Ilha";
                case 1: return "Tundra";
                case 2: return "Deserto";
                default: return "Abismo";
            }
        }

        public static string OriginOf(int origin) => origin == 0 || origin == 1 ? "da " + OriginName(origin) : "do " + OriginName(origin);

        public static bool Allowed(string id) => !id.EndsWith("_nadir") && !id.StartsWith("super_reliquia") && !id.StartsWith("cartao_");

        public static void Roll(int origin, List<ItemStack> results)
        {
            origin = Mathf.Clamp(origin, 0, originCount - 1);
            int deep = origin == originCount - 1 ? 1 : 0;
            results.Clear();
            string gun = Gun(guns[origin], results, null);
            if (Random.value < secondGun) Gun(guns[origin], results, gun);
            string dressed = Put(wear[origin], results, 1, 1, null);
            bool lucky = Random.value < prize;
            if (!lucky && Random.value < secondWear) Put(wear[origin], results, 1, 1, dressed);
            Put(fittings[deep], results, 1, 1, null);
            Put(heals, results, 2, 3, null);
            Put(blasts, results, 2, 3, null);
            Put(mods, results, 1, 1, null);
            Add("coin", Random.Range(140, 321), results);
            if (!lucky) return;
            string won = Pick(prizes[deep], gun);
            if (won == "relic") won = Pick(relics[origin], null);
            Add(won, 1, results);
        }

        static string Gun(Pool pool, List<ItemStack> results, string except)
        {
            string id = Pick(pool, except);
            ItemDefinition item = Find(id);
            if (item == null) return except;
            WeaponDefinition weapon = item.weapon;
            bool loaded = weapon != null && weapon.usesAmmo && weapon.magazineSize > 0;
            results.Add(new ItemStack(Game.items.IndexOf(item), 1, loaded ? weapon.magazineSize : 0));
            ushort ammo = loaded && weapon.ammoItem != null ? Game.items.IndexOf(weapon.ammoItem) : (ushort)0;
            if (ammo == 0) return id;
            int full = Mathf.Max(1, weapon.ammoItem.maxStack);
            results.Add(new ItemStack(ammo, full));
            results.Add(new ItemStack(ammo, Mathf.Max(1, Mathf.RoundToInt(full * Random.Range(0.4f, 1f)))));
            return id;
        }

        static string Put(Pool pool, List<ItemStack> results, int low, int high, string except)
        {
            string id = Pick(pool, except);
            Add(id, Random.Range(low, high + 1), results);
            return id;
        }

        static void Add(string id, int amount, List<ItemStack> results)
        {
            ItemDefinition item = Find(id);
            if (item != null) results.Add(new ItemStack(Game.items.IndexOf(item), Mathf.Clamp(amount, 1, Mathf.Max(1, item.maxStack))));
        }

        static ItemDefinition Find(string id)
        {
            if (string.IsNullOrEmpty(id) || !Allowed(id) || Game.items == null) return null;
            ushort index = Game.items.IndexOf(id);
            return index == 0 ? null : Game.items.Get(index);
        }

        static string Pick(Pool pool, string except)
        {
            float total = 0f;
            for (int i = 0; i < pool.ids.Length; i++) total += Weight(pool, i, except);
            float roll = Random.value * total;
            for (int i = 0; i < pool.ids.Length; i++)
            {
                float weight = Weight(pool, i, except);
                if (weight <= 0f) continue;
                if (roll <= weight) return pool.ids[i];
                roll -= weight;
            }
            return null;
        }

        static float Weight(Pool pool, int index, string except) => pool.ids[index] == except || pool.ids[index] != "relic" && Find(pool.ids[index]) == null ? 0f : pool.weights[index];
    }
}
