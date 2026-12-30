using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class HudMinimap
    {
        readonly List<Blip> supplies = new List<Blip>();

        void UpdateSupplies()
        {
            IReadOnlyList<SupplyMark> list = SupplyDropSystem.visible;
            int count = list != null ? list.Count : 0;
            for (int i = 0; i < count; i++)
            {
                Blip blip = BlipAt(supplies, i, MarkStyle.Icon(2), 24f, list[i].color, string.Empty);
                Style(blip, list[i].color, string.Empty);
                Track(blip, list[i].position);
                blip.icon.rectTransform.localScale = Vector3.one * (1f + 0.1f * Mathf.Sin(clock * 4f));
            }
            HideFrom(supplies, count);
        }
    }
}
