namespace Ilhado.EditorTools
{
    public static partial class LootBuilder
    {
        static void VehicleAmmo(Draft t, float share)
        {
            Add(t, "municao_30mm", 6, 14, 1.5f * share);
            Add(t, "obus_tanque", 1, 2, 1f * share);
            Add(t, "missil_guiado", 1, 1, 0.8f * share);
            if (Roofed(t)) return;
            Add(t, "missil_tatico", 1, 1, 0.3f * share);
            Add(t, "municao_20mm", 15, 40, 1.4f * share);
            Add(t, "bomba_aerea", 1, 1, 0.7f * share);
        }
    }
}
