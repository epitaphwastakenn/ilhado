using System.Text;

namespace Ilhado
{
    public static partial class InventoryText
    {
        static string CrystalState(int wear) => wear >= OverCrystal.spent ? "apagado" : OverCrystal.Percent(wear) + "% de carga";

        static void AppendCrystal(StringBuilder sb, ItemStack stack)
        {
            int wear = stack.isEmpty ? 0 : OverCrystal.WearOf(stack);
            Line(sb, "Carga", "<color=" + InventoryUi.Hex(OverCrystal.Tone(wear)) + "><b>" + (wear >= OverCrystal.spent ? "Apagado" : OverCrystal.Percent(wear) + "%") + "</b></color>");
            Line(sb, "Dano", "+12%, sem perder força até bem longe");
            Line(sb, "Reparo", "Montado, na bancada de armas: " + OverCrystal.fullRepair + " Estilhaços de Geodo do zero");
        }
    }
}
