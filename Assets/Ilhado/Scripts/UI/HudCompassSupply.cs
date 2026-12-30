using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class HudCompass
    {
        readonly List<PoiMark> supplyMarks = new List<PoiMark>();

        void UpdateSupplyMarks(PlayerAgent local, float heading)
        {
            IReadOnlyList<SupplyMark> list = SupplyDropSystem.visible;
            int count = list != null ? list.Count : 0;
            while (supplyMarks.Count < count)
            {
                PoiMark created = CreatePoiMark();
                created.diamond.sprite = MarkStyle.Icon(2);
                created.diamond.rectTransform.localRotation = Quaternion.identity;
                created.diamond.rectTransform.sizeDelta = new Vector2(markIcon, markIcon);
                created.distance.rectTransform.anchoredPosition = new Vector2(5f, 0f);
                supplyMarks.Add(created);
            }
            float limit = stripWidth * 0.5f - 16f;
            for (int i = 0; i < supplyMarks.Count; i++)
            {
                PoiMark mark = supplyMarks[i];
                bool show = i < count;
                if (show)
                {
                    SupplyMark supply = list[i];
                    Vector3 offset = supply.position - local.transform.position;
                    float x = Mathf.Clamp(BearingTo(supply.position, local.transform.position, heading) * stripWidth / visibleDegrees, -limit, limit);
                    UiKit.Move(mark.rect, ref mark.place, new Vector2(x, -2f));
                    mark.diamond.color = supply.color;
                    Flip(mark, x > limit - markSpan);
                    bool covered = Touches(mark.flipped ? x - markSpan : x, markSpan);
                    if (mark.compact != covered)
                    {
                        mark.compact = covered;
                        mark.distance.enabled = !covered;
                    }
                    spans.Add(covered ? new Vector2(x - markSide, x + markSide) : mark.flipped ? new Vector2(x - markSpan, x + markSide) : new Vector2(x - markSide, x + markSpan));
                    int meters = Mathf.RoundToInt(new Vector2(offset.x, offset.z).magnitude);
                    if (meters != mark.shownMeters)
                    {
                        mark.shownMeters = meters;
                        mark.distance.SetText("{0}m", meters);
                    }
                }
                if (mark.shown == show) continue;
                mark.shown = show;
                mark.rect.gameObject.SetActive(show);
            }
        }
    }
}
