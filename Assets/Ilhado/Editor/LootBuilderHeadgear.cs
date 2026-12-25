using System;
using System.Linq;

namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static void ShareHeadgear(Draft t)
        {
            bool cold = t.id.StartsWith("tundra", StringComparison.Ordinal);
            Split(t, "capacete", 0.36f, "capacete_tatico");
            Split(t, "mochila_militar", 0.3f, "mochila_assalto");
            Split(t, "mochila_viagem", 0.3f, "saco_ladrao");
            Split(t, "mochila_pequena", 0.45f, "mochila_escolar", "bolsa_tiracolo");
            Split(t, "oculos_sol", 0.45f, "oculos_redondos", "oculos_aviador");
            Split(t, "bone", 0.45f, "boina", "bandana_cabeca", "chapeu_palha");
            Split(t, "gorro", 0.36f, "touca_ladrao", "balaclava");
            Split(t, "ushanka", 0.2f, "oculos_aviador");
            Split(t, "bandana", 0.4f, "bandana_cabeca", "mascara_ladrao");
            Split(t, "chapeu_cowboy", 0.3f, "chapeu_palha");
            if (Is(t, "military") || Is(t, "deadzone") || Is(t, "district")) Split(t, "bandagem", 0.14f, "balaclava", "oculos_taticos");
            if (Is(t, "police")) Split(t, "taco", 0.35f, "touca_ladrao", "mascara_ladrao", "balaclava");
            if (Is(t, "bar") || Is(t, "camp")) Split(t, "coin", 0.1f, "touca_ladrao", "mascara_ladrao");
            if (Is(t, "farm")) Split(t, "corda", 0.22f, cold ? "cesto_vime" : "chapeu_palha", "cesto_vime");
            if (Is(t, "fishing")) Split(t, "pano", 0.15f, "cesto_vime");
            if (Is(t, "tools")) Split(t, "metal", 0.12f, "capacete_obra", "mascara_solda");
            if (Is(t, "garage") || Is(t, "gasstation")) Split(t, "metal", 0.14f, "capacete_moto", "mascara_solda", "capacete_obra");
        }

        static bool Is(Draft t, string place) => t.id.IndexOf(place, StringComparison.OrdinalIgnoreCase) >= 0;

        static void Split(Draft t, string source, float share, params string[] ids)
        {
            LootEntry entry = t.entries.Find(candidate => candidate.item != null && candidate.item.id == source);
            string[] present = ids.Where(id => Known(t, id)).ToArray();
            if (entry == null || present.Length == 0) return;
            float moved = entry.weight * share;
            entry.weight -= moved;
            foreach (string id in present) Add(t, id, 1, 1, moved / present.Length);
        }
    }
}
