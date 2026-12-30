using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class MapScreen
    {
        readonly List<Marker> supplyMarkers = new List<Marker>();

        void UpdateSupplies(TerrainGenerator terrain, float time)
        {
            IReadOnlyList<SupplyMark> list = SupplyDropSystem.visible;
            int count = list != null ? list.Count : 0;
            for (int i = 0; i < count; i++)
            {
                if (i >= supplyMarkers.Count)
                {
                    Marker created = CreateMarker(dynamicLayer, MarkStyle.Icon(2), 32f, Color.white, string.Empty, "Carga");
                    created.clamp = true;
                    created.halo = CreateHalo(created, new Color(1f, 0.66f, 0.24f, 1f));
                    supplyMarkers.Add(created);
                }
                Marker marker = supplyMarkers[i];
                marker.icon.color = list[i].color;
                SetMarkerLabel(marker, list[i].label);
                marker.world = list[i].position;
                Place(marker, terrain);
                Pulse(marker, time, 1.6f);
            }
            for (int i = count; i < supplyMarkers.Count; i++) Hide(supplyMarkers[i]);
        }
    }
}
