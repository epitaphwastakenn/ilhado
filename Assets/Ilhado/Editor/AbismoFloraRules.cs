using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class AbismoFlora
    {
        static readonly Vector2 whole = new Vector2(0f, 1f);

        public static ScatterRule[] Rules()
        {
            var rules = new List<ScatterRule>
            {
                Anchor(Grown("Cogumelos Gigantes", 330, ScatterZone.Grove, 0.74f, 24f, Of("guarda_a", 3f, 0.82f, 1.2f), Of("guarda_b", 1.6f, 0.85f, 1.08f), Of("guarda_c", 2.4f, 0.85f, 1.25f), Of("pagode_a", 1.7f, 0.85f, 1.15f), Of("pagode_b", 1.4f, 0.85f, 1.2f), Of("sino_b", 1.5f, 0.85f, 1.2f))),
                Anchor(Grown("Estalagmites Mestras", 30, ScatterZone.Wilds, 1.1f, 16f, Of("estalagmite_d", 1f, 0.8f, 1.35f))),
                Anchor(Grown("Cristais Gigantes", 50, ScatterZone.Geodes, 0.95f, 24f, Of("cristal_g_rosa", 2f, 0.75f, 1.25f), Of("cristal_g_violeta", 2f, 0.75f, 1.25f), Of("cristal_g_ciano", 1f, 0.7f, 1.1f))),
                Anchor(Grown("Cristais Perdidos", 30, ScatterZone.Wilds, 1.2f, 22f, Of("cristal_g_ciano", 2f, 0.7f, 1.1f), Of("cristal_g_gelo", 2f, 0.7f, 1.15f), Of("cristal_g_violeta", 1f, 0.6f, 0.95f))),
                Anchor(Clump(Grown("Gigantes do Ermo", 250, ScatterZone.Wilds, 0.8f, 22f, Of("guarda_a", 2f, 0.7f, 1.02f), Of("guarda_c", 2.4f, 0.75f, 1.1f), Of("pagode_b", 1.6f, 0.8f, 1.1f), Of("sino_a", 1.4f, 0.85f, 1.15f)), 0.0105f, 0.52f)),
                Anchor(Grown("Salgueiros do Lago", 118, ScatterZone.LakeSide, 1.25f, 22f, Of("salgueiro_a", 3f, 0.85f, 1.2f), Of("salgueiro_b", 1.5f, 0.85f, 1.1f), Of("salgueiro_c", 2f, 0.8f, 1.2f))),
                Clump(Grown("Salgueiros dos Patamares", 96, ScatterZone.Terraces, 1f, 22f, Of("salgueiro_a", 2f, 0.8f, 1.1f), Of("salgueiro_c", 2f, 0.8f, 1.25f)), 0.0125f, 0.5f),
                Anchor(Grown("Candeias", 150, ScatterZone.Settled, 0.95f, 20f, Of("candeia_a", 3f, 0.85f, 1.2f), Of("candeia_b", 1.2f, 0.85f, 1.1f), Of("candeia_c", 2f, 0.85f, 1.2f))),
                Clump(Grown("Candeias dos Patamares", 90, ScatterZone.Terraces, 1f, 20f, Of("candeia_a", 2f, 0.85f, 1.15f), Of("candeia_c", 2f, 0.85f, 1.2f)), 0.014f, 0.56f),
                Grown("Arvores Queimadas de Nadir", 120, ScatterZone.Scorched, 0.9f, 26f, Of("seca_a", 3f, 0.8f, 1.25f), Of("seca_b", 1.4f, 0.85f, 1.15f)),
                Clump(Grown("Arvores Secas do Ermo", 130, ScatterZone.Wilds, 1f, 24f, Of("seca_a", 3f, 0.75f, 1.15f), Of("seca_b", 1f, 0.8f, 1.05f)), 0.012f, 0.58f),
                Grown("Cogumelos do Bosque", 460, ScatterZone.Grove, 0.52f, 25f, Of("sino_a", 2f, 0.7f, 1.1f), Wide(Of("veu_a", 1.5f, 0.85f, 1.15f)), Wide(Of("veu_b", 1.7f, 0.85f, 1.2f)), Of("trombeta_a", 2f, 0.85f, 1.3f), Of("trombeta_b", 1.4f, 0.85f, 1.2f), Of("cacho_a", 2.2f, 0.8f, 1.3f), Of("cacho_b", 1.8f, 0.85f, 1.3f)),
                Around(Grown("Cogumelos Jovens", 620, ScatterZone.Inland, 0.4f, 27f, Of("jovem_a", 3f, 0.8f, 1.4f), Of("jovem_b", 2f, 0.8f, 1.25f), Of("jovem_c", 2.2f, 0.8f, 1.4f), Of("cacho_b", 1f, 0.7f, 1f)), 1.6f, 8f),
                Clump(Grown("Cogumelos do Ermo", 820, ScatterZone.Wilds, 0.7f, 25f, Of("cacho_a", 2f, 0.75f, 1.15f), Of("cacho_b", 2f, 0.8f, 1.2f), Of("jovem_b", 2f, 0.9f, 1.5f), Of("trombeta_a", 1.6f, 0.8f, 1.15f), Of("trombeta_b", 1f, 0.75f, 1f), Of("sino_a", 0.8f, 0.6f, 0.85f)), 0.0165f, 0.44f),
                Stones("Pedras", 940, 7f, Of("pedra_a", 3f, 0.75f, 1.45f), Of("pedra_b", 2f, 0.8f, 1.4f)),
                Stones("Rochas com Metal", 350, 14f, Of("metal_a", 3f, 0.85f, 1.25f), Of("metal_b", 2f, 0.85f, 1.2f)),
                Bush("Amoras de Lume", 470),
                Boulders("Rochedos", 230, 25f, 0f, 30f, Of("rochedo_a", 2.4f, 0.75f, 1.5f), Of("rochedo_b", 2f, 0.8f, 1.5f), Of("rochedo_c", 1.4f, 0.8f, 1.35f), Of("laje_a", 1.8f, 0.8f, 1.4f), Of("laje_b", 1f, 0.85f, 1.3f)),
                Boulders("Rochedos da Encosta", 330, 13f, 17f, 52f, Of("rochedo_a", 2f, 0.8f, 1.7f), Of("rochedo_b", 2f, 0.8f, 1.6f), Of("rochedo_d", 1.6f, 0.75f, 1.4f), Of("laje_a", 1.4f, 0.9f, 1.6f)),
                Clump(Grown("Estalagmites", 430, ScatterZone.Wilds, 0.85f, 26f, Of("estalagmite_a", 3f, 0.8f, 1.5f), Of("estalagmite_b", 1.4f, 0.75f, 1.25f), Of("estalagmite_c", 2.4f, 0.8f, 1.6f)), 0.014f, 0.5f),
                Grown("Cristais do Campo", 230, ScatterZone.Geodes, 0.7f, 30f, Of("cristal_m_rosa", 2f, 0.7f, 1.5f), Of("cristal_m_violeta", 2f, 0.7f, 1.5f), Of("cristal_m_ciano", 1.2f, 0.7f, 1.4f), Of("cristal_l_rosa", 1f, 0.8f, 1.3f), Of("cristal_l_ciano", 0.7f, 0.8f, 1.2f)),
                Clump(Grown("Cristais do Ermo", 190, ScatterZone.Wilds, 1f, 30f, Of("cristal_m_ciano", 2.4f, 0.65f, 1.35f), Of("cristal_m_gelo", 2f, 0.65f, 1.35f), Of("cristal_m_violeta", 1.2f, 0.65f, 1.2f), Of("cristal_l_ciano", 0.6f, 0.75f, 1.1f)), 0.013f, 0.5f),
                Grown("Geodos Pequenos", 74, ScatterZone.Geodes, 0.9f, 24f, Of("geodo_p_rosa", 2f, 0.8f, 1.6f), Of("geodo_p_violeta", 2f, 0.8f, 1.5f), Of("geodo_p_ciano", 1.4f, 0.8f, 1.7f)),
                Grown("Geodos Perdidos", 34, ScatterZone.Wilds, 1.2f, 24f, Of("geodo_p_ciano", 2f, 0.9f, 1.8f), Of("geodo_p_violeta", 1f, 0.8f, 1.2f)),
                Grown("Ruinas do Reino", 54, ScatterZone.Settled, 1f, 13f, Of("coluna_a", 2f, 0.9f, 1.1f), Of("coluna_b", 2.4f, 0.9f, 1.2f), Of("ruina_a", 1.5f, 0.9f, 1.1f), Of("ruina_b", 1f, 0.9f, 1.05f), Of("elmo_a", 1f, 0.9f, 1.4f)),
                Grown("Ruinas Perdidas", 34, ScatterZone.Wilds, 1.3f, 13f, Of("coluna_a", 2f, 0.9f, 1.1f), Of("coluna_b", 2f, 0.9f, 1.25f), Of("ruina_a", 1.4f, 0.9f, 1.15f), Of("elmo_a", 1.4f, 1f, 1.9f)),
                Grown("Bufas", 190, ScatterZone.Grove, 0.6f, 24f, Of("bufa_a", 2f, 0.8f, 1.4f), Of("bufa_b", 1.4f, 0.8f, 1.2f)),
                Clump(Grown("Bufas do Ermo", 90, ScatterZone.Wilds, 0.9f, 24f, Of("bufa_a", 2f, 0.7f, 1.2f), Of("bufa_b", 1f, 0.7f, 1f)), 0.014f, 0.5f),
                Lilies("Vitorias de Lume", 210, Of("ninfeia_a", 3f, 0.8f, 1.3f), Of("ninfeia_b", 1.4f, 0.85f, 1.15f), Of("ninfeia_c", 2.6f, 0.8f, 1.4f)),
                Close(Low("miudo_a", 1500, ScatterZone.Inland, 75f, 0.8f, 1.6f), 0.5f, 6.5f),
                Close(Low("miudo_b", 1300, ScatterZone.Inland, 75f, 0.8f, 1.6f), 0.5f, 6.5f),
                Close(Low("miudo_c", 900, ScatterZone.Inland, 70f, 0.8f, 1.7f), 0.5f, 7.5f),
                Low("miudo_d", 1500, ScatterZone.Grove, 65f, 0.8f, 1.8f),
                Patchy(Low("miudo_a", 700, ScatterZone.Wilds, 70f, 0.7f, 1.3f), 0.03f, 0.56f),
                Low("samambaia_a", 1500, ScatterZone.Grove, 85f, 0.7f, 1.2f),
                Low("samambaia_b", 650, ScatterZone.Grove, 100f, 0.5f, 0.8f),
                Patchy(Low("samambaia_a", 1200, ScatterZone.Wilds, 85f, 0.65f, 1.15f), 0.021f, 0.54f),
                Low("samambaia_c", 520, ScatterZone.Geodes, 80f, 0.8f, 1.7f),
                Low("musgo_a", 900, ScatterZone.Grove, 80f, 0.8f, 1.7f),
                Low("musgo_b", 420, ScatterZone.LakeSide, 90f, 0.7f, 1.4f),
                Patchy(Low("musgo_a", 700, ScatterZone.Wilds, 80f, 0.8f, 1.6f), 0.019f, 0.5f),
                Loose(Patchy(Low("capim_a", 3400, ScatterZone.Wilds, 70f, 0.8f, 1.6f), 0.026f, 0.47f)),
                Loose(Low("capim_b", 1100, ScatterZone.LakeSide, 85f, 0.6f, 1.05f)),
                Loose(Low("capim_a", 800, ScatterZone.Grove, 70f, 0.8f, 1.5f)),
                Shallows(Low("junco_a", 900, ScatterZone.LakeSide, 105f, 0.7f, 1.1f)),
                Shallows(Low("junco_b", 420, ScatterZone.LakeSide, 120f, 0.62f, 0.95f)),
                Shore(Low("junco_a", 260, ScatterZone.Pondside, 105f, 0.75f, 1.2f)),
                Loose(Low("florsino_b", 760, ScatterZone.Settled, 70f, 0.8f, 1.5f)),
                Loose(Patchy(Low("florsino_a", 1300, ScatterZone.Terraces, 70f, 0.8f, 1.5f), 0.024f, 0.46f)),
                Loose(Patchy(Low("florsino_c", 620, ScatterZone.Terraces, 70f, 0.8f, 1.4f), 0.031f, 0.52f)),
                Loose(Low("cascalho_a", 1700, ScatterZone.Anywhere, 60f, 0.7f, 1.7f)),
                Loose(Low("cascalho_b", 700, ScatterZone.Anywhere, 65f, 0.8f, 1.6f)),
                Low("cristal_p_rosa", 520, ScatterZone.Geodes, 110f, 0.6f, 1.5f),
                Low("cristal_p_violeta", 520, ScatterZone.Geodes, 110f, 0.6f, 1.5f),
                Low("cristal_p_ciano", 520, ScatterZone.Wilds, 110f, 0.55f, 1.35f),
                Low("cristal_p_gelo", 380, ScatterZone.LakeSide, 110f, 0.55f, 1.3f),
                Low("ossinhos_a", 130, ScatterZone.Wilds, 60f, 0.8f, 1.5f)
            };
            rules.RemoveAll(rule => rule.prefab == null);
            return rules.ToArray();
        }

        static ScatterVariant Of(string id, float weight, float small, float big)
        {
            FloraPrefab flora = Of(id);
            lengths.TryGetValue(id, out float length);
            return new ScatterVariant { prefab = flora.prefab, weight = weight, minScale = small, maxScale = big, trunkRadius = flora.info.trunk, crownRadius = flora.info.crown, length = length, forestMin = 0f, forestMax = 1f, farMesh = flora.far };
        }

        static ScatterVariant Wide(ScatterVariant variant)
        {
            variant.trunkRadius = Mathf.Max(variant.trunkRadius, variant.crownRadius * 0.8f);
            return variant;
        }

        static ScatterRule Grown(string name, int count, ScatterZone zone, float crownSpacing, float maxSlope, params ScatterVariant[] variants)
        {
            return new ScatterRule
            {
                name = name,
                prefab = variants[0].prefab,
                variants = variants,
                count = count,
                zone = zone,
                minHeight = 1.5f,
                maxHeight = 140f,
                maxSlope = maxSlope,
                minSpacing = 0f,
                crownSpacing = crownSpacing,
                crownClearance = 0.45f,
                poiClearance = 3f,
                heightJitter = 0.08f,
                tilt = 2f,
                sink = 0.06f,
                attempts = 60
            };
        }

        static ScatterRule Anchor(ScatterRule rule)
        {
            rule.anchor = true;
            return rule;
        }

        static ScatterRule Around(ScatterRule rule, float near, float far)
        {
            rule.companion = new Vector2(near, far);
            rule.attempts = 40;
            return rule;
        }

        static ScatterRule Close(ScatterRule rule, float near, float far)
        {
            rule.companion = new Vector2(near, far);
            rule.attempts = 24;
            return rule;
        }

        static ScatterRule Clump(ScatterRule rule, float scale, float threshold)
        {
            rule.clusterScale = scale;
            rule.clusterThreshold = threshold;
            return rule;
        }

        static ScatterRule Patchy(ScatterRule rule, float scale, float threshold) => Clump(rule, scale, threshold);

        static ScatterRule Stones(string name, int count, float spacing, params ScatterVariant[] variants)
        {
            return new ScatterRule
            {
                name = name,
                prefab = variants[0].prefab,
                variants = variants,
                count = count,
                zone = ScatterZone.Anywhere,
                minHeight = 0.6f,
                maxHeight = 140f,
                maxSlope = 34f,
                minSpacing = spacing,
                alignToNormal = true,
                poiClearance = 3f,
                sink = 0.08f,
                attempts = 40
            };
        }

        static ScatterRule Boulders(
            string name,
            int count,
            float spacing,
            float minSlope,
            float maxSlope,
            params ScatterVariant[] variants
        )
        {
            ScatterRule rule = Stones(name, count, spacing, variants);
            rule.minHeight = 1f;
            rule.minSlope = minSlope;
            rule.maxSlope = maxSlope;
            rule.alignToNormal = minSlope > 0f;
            rule.poiClearance = 6f;
            rule.sink = 0.25f;
            rule.attempts = 60;
            return rule;
        }

        static ScatterRule Bush(string name, int count)
        {
            FloraPrefab bush = Of("amora_a");
            return new ScatterRule
            {
                name = name,
                prefab = bush.prefab,
                count = count,
                zone = ScatterZone.Inland,
                minHeight = 1.6f,
                maxHeight = 140f,
                maxSlope = 26f,
                minSpacing = 9f,
                minScale = 0.85f,
                maxScale = 1.25f,
                obstacleRadius = 0.55f,
                clearance = 1f,
                poiClearance = 2f,
                attempts = 40
            };
        }

        static ScatterRule Lilies(string name, int count, params ScatterVariant[] variants)
        {
            ScatterRule rule = Grown(name, count, ScatterZone.Afloat, 0f, 60f, variants);
            rule.minHeight = -3.6f;
            rule.maxHeight = -0.5f;
            rule.poiClearance = 4f;
            rule.clusterScale = 0.021f;
            rule.clusterThreshold = 0.42f;
            rule.attempts = 80;
            return rule;
        }

        static ScatterRule Low(string id, int count, ScatterZone zone, float cull, float small, float big)
        {
            FloraPrefab flora = Of(id);
            return new ScatterRule
            {
                name = flora.prefab != null ? flora.prefab.name : id,
                prefab = flora.prefab,
                count = count,
                zone = zone,
                minHeight = 1.35f,
                maxHeight = 140f,
                maxSlope = 34f,
                minSpacing = 0f,
                minScale = small,
                maxScale = big,
                obstacleRadius = 0f,
                clearance = 0.2f,
                poiClearance = 1f,
                combine = true,
                castShadows = false,
                sway = true,
                sink = 0.02f,
                cullDistance = cull,
                attempts = 24
            };
        }

        static ScatterRule Loose(ScatterRule rule)
        {
            rule.loose = true;
            return rule;
        }

        static ScatterRule Shallows(ScatterRule rule)
        {
            rule.minHeight = -0.45f;
            rule.maxHeight = 1.5f;
            rule.attempts = 60;
            return rule;
        }

        static ScatterRule Shore(ScatterRule rule)
        {
            rule.minHeight = -0.5f;
            rule.maxHeight = 40f;
            rule.attempts = 200;
            return rule;
        }
    }
}
