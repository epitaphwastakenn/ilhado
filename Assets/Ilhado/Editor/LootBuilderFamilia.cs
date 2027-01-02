using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        const string familyMap = "tundra";
        const string familyCrate = "crate_familia";

        static void Family(Draft t, MapLoot map)
        {
            t.rolls = new Vector2Int(4, 5);
            Add(t, MafiaRules.drumId, 1, 1, 5f);
            Add(t, MafiaRules.sawedId, 1, 1, 7f);
            Add(t, MafiaRules.revolverId, 1, 1, 4f);
            Add(t, MafiaRules.knuckleId, 1, 1, 7f);
            Add(t, "municao_45", 25, 60, 15f);
            Add(t, "cartucho_12", 6, 14, 11f);
            Add(t, "municao_44", 8, 20, 9f);
            Add(t, MafiaRules.hatId, 1, 1, 2.2f);
            Add(t, MafiaRules.shirtId, 1, 1, 2.2f);
            Add(t, MafiaRules.coatId, 1, 1, 1.6f);
            Add(t, MafiaRules.pantsId, 1, 1, 2.2f);
            Add(t, "coin", 40, 120, 18f);
            Add(t, "kit_medico", 1, 1, 6f);
            Add(t, "bandagem", 2, 4, 7f);
            Add(t, "chocolate", 1, 3, 5f);
            Group(t, 3.4f, rareMods, 1, 1);
            Group(t, 1.4f, epicMods, 1, 1);
        }
    }
}
