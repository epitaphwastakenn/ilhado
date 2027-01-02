using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static partial class InventoryText
    {
        static readonly string fadedHex = InventoryUi.Hex(Color.Lerp(UiTheme.textDim, UiTheme.barBackground, 0.4f));

        static ItemStack[] Wearing() => Game.localPlayer != null && Game.localPlayer.inventory != null && Game.localPlayer.inventory.model != null ? Game.localPlayer.inventory.model.equipment : null;

        static void AppendSet(StringBuilder sb, ItemDefinition definition)
        {
            ClothingSet set = ClothingSets.Find(definition.id);
            if (set == null) return;
            sb.Append("<size=8>\n</size>");
            AppendSet(sb, set, Wearing());
        }

        static void AppendSet(StringBuilder sb, ClothingSet set, ItemStack[] equipment)
        {
            int worn = equipment != null ? ClothingSets.Worn(set, equipment) : 0;
            sb.Append("<b><color=").Append(accentHex).Append(">Conjunto: ").Append(set.name).Append("</color></b>\n");
            sb.Append("<color=").Append(worn > 0 ? goodHex : dimHex).Append('>').Append(worn).Append(" de ").Append(set.pieces.Length).Append(worn == 1 ? " peça vestida" : " peças vestidas").Append("</color>\n");
            AppendBonus(sb, set.half, set.halfNote, ClothingSets.halfPieces, worn);
            AppendBonus(sb, set.whole, set.wholeNote, set.pieces.Length, worn);
        }

        static void AppendBonus(StringBuilder sb, ModEffect[] bonus, string note, int needed, int worn)
        {
            bool active = worn >= needed;
            sb.Append("<color=").Append(active ? goodHex : fadedHex).Append('>').Append(active ? "<b>" : string.Empty).Append("Com ").Append(needed).Append(" peças").Append(active ? "</b>" : string.Empty).Append("<indent=30%>");
            for (int i = 0; i < bonus.Length; i++) sb.Append(i > 0 ? "\n" : string.Empty).Append(Effect(bonus[i]));
            if (!string.IsNullOrEmpty(note)) sb.Append(bonus.Length > 0 ? "\n" : string.Empty).Append(note);
            sb.Append("</indent></color>\n");
        }

        public static string SetTip(ClothingSet set, ItemStack[] equipment)
        {
            StringBuilder sb = builder;
            sb.Clear();
            AppendSet(sb, set, equipment);
            return sb.ToString().TrimEnd('\n');
        }
    }
}
