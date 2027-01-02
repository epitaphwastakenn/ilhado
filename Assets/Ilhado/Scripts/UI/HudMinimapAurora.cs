using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class HudMinimap
    {
        readonly List<Blip> squads = new List<Blip>();
        readonly List<Blip> forecasts = new List<Blip>();

        void UpdateAurora()
        {
            AuroraNet net = AuroraNet.instance;
            bool on = net != null && net.isOn;
            bool drop = on && net.intel.Value.hasDrop;
            if (drop) Track(BlipAt(forecasts, 0, MarkStyle.Icon(2), 22f, AuroraNet.tint, string.Empty), net.intel.Value.drop);
            HideFrom(forecasts, drop ? 1 : 0);
            int count = on ? net.patrols.Count : 0;
            for (int i = 0; i < count; i++) Place(BlipAt(squads, i, MapIcons.diamondSprite, 18f, AuroraNet.patrolColor, "P"), net.patrols[i].position, false, out _);
            HideFrom(squads, count);
        }
    }
}
