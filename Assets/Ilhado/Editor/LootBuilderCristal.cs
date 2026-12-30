namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static void Overcharge(Draft t, string kind)
        {
            float weight = kind == "crate_core" ? 3.2f : kind == "crate_deadzone" ? 2.2f : kind == "crate_nobre" ? 2.4f : kind == "crate_castelo" ? 1f : kind == "crate_mina" ? 0.5f : 0f;
            if (weight > 0f) Add(t, OverCrystal.itemId, 1, 1, weight);
        }
    }
}
