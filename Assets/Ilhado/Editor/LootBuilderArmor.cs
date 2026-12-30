namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        const float abyssFavor = 3f;

        static void Armors(Draft t, string map, string kind)
        {
            bool abyss = map == CavernMap.id;
            switch (kind)
            {
                case "castle":
                case "crate_castelo":
                    if (abyss) Knight(t, 1f);
                    break;
                case "crate_nobre":
                    if (abyss) Knight(t, 1.8f);
                    break;
                case "church":
                    if (abyss) Knight(t, 2.4f);
                    break;
                case "crate_core":
                    Nadir(t, abyss ? 0.15f * abyssFavor : 0.15f);
                    break;
                case "crate_deadzone":
                    Nadir(t, abyss ? 0.05f * abyssFavor : 0.05f);
                    break;
            }
        }

        static void Knight(Draft t, float weight)
        {
            Add(t, "cota_cavaleiro", 1, 1, 0.7f * weight);
            Add(t, "grevas_cavaleiro", 1, 1, 0.7f * weight);
            Add(t, "elmo_cavaleiro", 1, 1, 0.6f * weight);
            Add(t, "peitoral_cavaleiro", 1, 1, 0.35f * weight);
        }

        static void Nadir(Draft t, float weight)
        {
            Add(t, "manto_nadir", 1, 1, weight);
            Add(t, "grevas_nadir", 1, 1, weight);
            Add(t, "elmo_nadir", 1, 1, weight);
            Add(t, "couraca_nadir", 1, 1, weight * 0.7f);
        }
    }
}
